using CoreExtensions.Conversions;
using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Support.Undercover.Framework;
using Nikki.Support.Undercover.Parts.BoundParts;
using Nikki.Utils;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System;



namespace Nikki.Support.Undercover.Class
{
	/// <summary>
	/// <see cref="Collision"/> is a collection of settings related to a car's bounds.
	/// </summary>
	public class Collision : Shared.Class.Collision
	{
		#region Fields

		private string _collection_name;
		private int _start;
		private int _localFixUpsOffset;
		private int _virtualFixUpsOffset;
		private int _endOffset;
		private string _readName;  // name as read or last written
		private byte[] _padding;   // bytes up to the packfile header
		private byte[] _header;    // packfile header
		private byte[] _data;      // packfile data, as read; values are written over it
		private byte[] _tail;      // bytes after the fixups
		private byte[] _raw;       // a chunk kept as it was read (big-endian)
		private List<object> _layout = new List<object>(); // objects and array sizes as read or last written

		// objects of an older export, before they are laid out and read back as a tree
		private readonly List<CollisionBound> _bounds = new List<CollisionBound>();
		private readonly List<ConvexVerticesShape> _vertices = new List<ConvexVerticesShape>();
		private readonly List<ConvexTranslateShape> _translates = new List<ConvexTranslateShape>();
		private readonly List<ConvexTransformShape> _transforms = new List<ConvexTransformShape>();
		private readonly List<BoxShape> _boxes = new List<BoxShape>();
		private readonly List<SphereShape> _spheres = new List<SphereShape>();

		#endregion

		#region Properties

		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override GameINT GameINT => GameINT.Undercover;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override string GameSTR => GameINT.Undercover.ToString();

		/// <summary>
		/// Magic of the collision header.
		/// </summary>
		[Browsable(false)]
		public byte[] Magic = { 0x67, 0xE0, 0xE0, 0x67, 0x20, 0xC0, 0xC0, 0x20 };

		/// <summary>
		/// Version of the collision header.
		/// </summary>
		[Browsable(false)]
		public int Version = 16;

		/// <summary>
		/// Layout rules of the collision header.
		/// </summary>
		[Browsable(false)]
		public byte[] LayoutRules = { 0x04, 0x01, 0x00, 0x01 };

		/// <summary>
		/// Class name hash for the content of the collision header.
		/// </summary>
		[Browsable(false)]
		public uint ContentsClassNameCRC = (uint)CollisionClass.scgHeader;

		/// <summary>
		/// Version of the contents of the collision header.
		/// </summary>
		[Browsable(false)]
		public byte[] ContentsVersion = { 0x00, 0x05, 0x05, 0x00 };

		/// <summary>
		/// Manager to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public CollisionManager Manager { get; set; }

		/// <summary>
		/// Collection name of the variable.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		public override string CollectionName
		{
			get => this._collection_name;
			set
			{
				this.Manager?.CreationCheck(value);
				this._collection_name = value;
			}
		}

		/// <summary>
		/// Binary memory hash of the collection name.
		/// </summary>
		[Category("Main")]
		[TypeConverter(typeof(HexConverter))]
		public override uint BinKey => this._collection_name.BinHash();

		/// <summary>
		/// Vault memory hash of the collection name.
		/// </summary>
		[Category("Main")]
		[TypeConverter(typeof(HexConverter))]
		public override uint VltKey => this._collection_name.VltHash();

		/// <summary>
		/// Root of the tree of bounds: every other bound is one of its <see cref="CollisionBound.Children"/>, or
		/// under one of them. Adding, removing or moving bounds and shapes in the tree changes the collision.
		/// </summary>
		[Category("Secondary")]
		public CollisionBound Root { get; set; }

		/// <summary>
		/// List of collision bounds, in the order the file has them.
		/// </summary>
		[Category("Secondary")]
		public List<CollisionBound> CollisionBounds => this.Root is null ? this._bounds : this.Root.GetAllBounds();

		/// <summary>
		/// List of convex vertices shapes.
		/// </summary>
		[Category("Secondary")]
		public List<ConvexVerticesShape> ConvexVerticesShapes => this.GetShapes(this._vertices);

		/// <summary>
		/// List of convex translate shapes.
		/// </summary>
		[Category("Secondary")]
		public List<ConvexTranslateShape> ConvexTranslateShapes => this.GetShapes(this._translates);

		/// <summary>
		/// List of convex transform shapes.
		/// </summary>
		[Category("Secondary")]
		public List<ConvexTransformShape> ConvexTransformShapes => this.GetShapes(this._transforms);

		/// <summary>
		/// List of box shapes.
		/// </summary>
		[Category("Secondary")]
		public List<BoxShape> BoxShapes => this.GetShapes(this._boxes);

		/// <summary>
		/// List of sphere shapes.
		/// </summary>
		[Category("Secondary")]
		public List<SphereShape> SphereShapes => this.GetShapes(this._spheres);

		/// <summary>
		/// List of cylinder shapes.
		/// </summary>
		[Category("Secondary")]
		public List<CylinderShape> CylinderShapes => this.GetShapes(new List<CylinderShape>());

		/// <summary>
		/// List of local FixUps.
		/// </summary>
		[Browsable(false)]
		[Category("Secondary")]
		public List<LocalFixUp> LocalFixUps { get; }

		/// <summary>
		/// List of virtual FixUps.
		/// </summary>
		[Browsable(false)]
		[Category("Secondary")]
		public List<VirtualFixUp> VirtualFixUps { get; }

		/// <summary>
		/// X of the pivot-to-root vector of the first render node (scgRenderNode.m_vecPivotToRootRenderSpace).
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		public float RenderPivotX { get; set; }

		/// <summary>
		/// Y of the pivot-to-root vector of the first render node (scgRenderNode.m_vecPivotToRootRenderSpace).
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		public float RenderPivotY { get; set; }

		/// <summary>
		/// Z of the pivot-to-root vector of the first render node (scgRenderNode.m_vecPivotToRootRenderSpace).
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		public float RenderPivotZ { get; set; }

		/// <summary>
		/// W of the pivot-to-root vector of the first render node (scgRenderNode.m_vecPivotToRootRenderSpace).
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		public float RenderPivotW { get; set; }

		/// <summary>
		/// Number of collision bounds.
		/// </summary>
		[ReadOnly(true)] // counted from the tree of bounds: add or remove bounds and shapes in Root
		[Category("Primary")]
		public override int NumberOfBounds
		{
			get => this.CollisionBounds.Count;
			set => this.CollisionBounds.Resize(value);
		}

		/// <summary>
		/// Number of convex vertices shapes.
		/// </summary>
		[ReadOnly(true)] // counted from the tree of bounds: add or remove bounds and shapes in Root
		[Category("Primary")]
		public int NumberOfConvexVerticesShapes
		{
			get => this.ConvexVerticesShapes.Count;
			set => this.ConvexVerticesShapes.Resize(value);
		}

		/// <summary>
		/// Number of convex translate shapes.
		/// </summary>
		[ReadOnly(true)] // counted from the tree of bounds: add or remove bounds and shapes in Root
		[Category("Primary")]
		public int NumberOfConvexTranslateShapes
		{
			get => this.ConvexTranslateShapes.Count;
			set => this.ConvexTranslateShapes.Resize(value);
		}

		/// <summary>
		/// Number of convex transform shapes.
		/// </summary>
		[ReadOnly(true)] // counted from the tree of bounds: add or remove bounds and shapes in Root
		[Category("Primary")]
		public int NumberOfConvexTransformShapes
		{
			get => this.ConvexTransformShapes.Count;
			set => this.ConvexTransformShapes.Resize(value);
		}

		/// <summary>
		/// Number of box shapes.
		/// </summary>
		[ReadOnly(true)] // counted from the tree of bounds: add or remove bounds and shapes in Root
		[Category("Primary")]
		public int NumberOfBoxShapes
		{
			get => this.BoxShapes.Count;
			set => this.BoxShapes.Resize(value);
		}

		/// <summary>
		/// Number of cylinder shapes.
		/// </summary>
		[ReadOnly(true)]
		[Category("Primary")]
		public int NumberOfCylinderShapes => this.CylinderShapes.Count;

		/// <summary>
		/// Number of sphere shapes.
		/// </summary>
		[ReadOnly(true)] // counted from the tree of bounds: add or remove bounds and shapes in Root
		[Category("Primary")]
		public int NumberOfSphereShapes
		{
			get => this.SphereShapes.Count;
			set => this.SphereShapes.Resize(value);
		}

		/// <summary>
		/// Number of local FixUps.
		/// </summary>
		[Browsable(false)]
		[Category("Primary")]
		public int NumberOfLocalFixUps
		{
			get => this.LocalFixUps.Count;
			set => this.LocalFixUps.Resize(value);
		}

		/// <summary>
		/// Number of virtual FixUps.
		/// </summary>
		[Browsable(false)]
		[Category("Primary")]
		public int NumberOfVirtualFixUps
		{
			get => this.VirtualFixUps.Count;
			set => this.VirtualFixUps.Resize(value);
		}

		/// <summary>
		/// True if this <see cref="Collision"/> is resolved; false otherwise.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Primary")]
		public override eBoolean IsResolved { get; set; }

		/// <summary>
		/// List of collision clouds (not used in Undercover).
		/// </summary>
		[Browsable(false)]
		public override int NumberOfClouds { get; set; } = 0;
        #endregion

        #region Main

        /// <summary>
        /// Initializes new instance of <see cref="Collision"/>.
        /// </summary>
        public Collision()
		{
			this.LocalFixUps = new List<LocalFixUp>();
			this.VirtualFixUps = new List<VirtualFixUp>();
		}

		/// <summary>
		/// Initializes new instance of <see cref="Collision"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="CollisionManager"/> to which this instance belongs to.</param>
		public Collision(string CName, CollisionManager manager) : this()
		{
			this.Manager = manager;
			this.CollectionName = CName;
			CName.BinHash();
			this.Root = NewRoot();
		}

		/// <summary>
		/// Initializes new instance of <see cref="Collision"/>.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		/// <param name="manager"><see cref="CollisionManager"/> to which this instance belongs to.</param>
		public Collision(BinaryReader br, CollisionManager manager) : this()
		{
			this.Manager = manager;
			this.Disassemble(br);
			this.CollectionName.BinHash();
		}

		#endregion

		#region Methods

		/// <summary>
		/// Assembles <see cref="Collision"/> into a byte array: the bytes it was read from, with the values it edits
		/// written over them, so a collision nothing changed in saves as it was read.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write <see cref="Collision"/> with.</param>
		public override void Assemble(BinaryWriter bw)
		{
			if (this._raw != null)
			{

				// a big-endian Xbox 360 collision: written back as it was read
				bw.Write(this._raw);
				return;

			}

			if (this._data == null && this.Root is null)
			{

				// an older export being read back: its objects, laid out the way older versions saved them
				this.AssembleLegacy(bw);
				return;

			}

			// created from scratch, or bounds or shapes added, removed or moved: the tree is laid out again
			if (this._data == null || this.LayoutChanged()) this.Rebuild();

			this.ApplyName();
			var data = (byte[])this._data.Clone();

			using (var ms = new MemoryStream(data))
			using (var writer = new BinaryWriter(ms))
			{

				var resolved = BitConverter.ToInt32(data, 8) != 0;

				if (resolved != (this.IsResolved == eBoolean.True))
				{

					writer.BaseStream.Position = 8;
					writer.Write(this.IsResolved == eBoolean.True ? 1 : 0);

				}

				var links = this.GetLinks();

				if (links.TryGetValue(0x24, out int renderNodes))
				{

					writer.BaseStream.Position = renderNodes + 0x10; // scgRenderNode.m_vecPivotToRootRenderSpace
					writer.Write(this.RenderPivotX);
					writer.Write(this.RenderPivotY);
					writer.Write(this.RenderPivotZ);
					writer.Write(this.RenderPivotW);

				}

				foreach (var bound in this.CollisionBounds)
				{

					bound.Patch(writer);
					foreach (var shape in bound.GetShapes()) shape.PatchValues(writer);

				}

			}

			var start = bw.BaseStream.Position;
			bw.WriteEnum(BinBlockID.Collision);
			bw.Write(-1); // size, written at the end

			// the game reads the packfile header at the next 16-byte boundary
			var header = (start + 8 + 0xF) & ~0xFL;
			var padding = (int)(header - start - 8);

			if (this._padding?.Length == padding) bw.Write(this._padding);
			else bw.WriteBytes(0x11, padding);

			var localOffset = data.Length;
			var virtualOffset = localOffset + this.LocalFixUps.Count * 8;
			var endOffset = virtualOffset + this.VirtualFixUps.Count * 8;

			var head = (byte[])this._header.Clone();
			BitConverter.GetBytes(head.Length).CopyTo(head, 0x20);
			BitConverter.GetBytes(localOffset).CopyTo(head, 0x24);
			BitConverter.GetBytes(virtualOffset).CopyTo(head, 0x28);
			BitConverter.GetBytes(endOffset).CopyTo(head, 0x2C);

			bw.Write(head);
			bw.Write(data);
			foreach (var fixup in this.LocalFixUps) fixup.Write(bw);
			foreach (var fixup in this.VirtualFixUps) fixup.Write(bw);
			bw.Write(this._tail);

			var end = bw.BaseStream.Position;
			bw.BaseStream.Position = start + 4;
			bw.Write((int)(end - start - 8));
			bw.BaseStream.Position = end;
		}

		/// <summary>
		/// Disassembles array into <see cref="Collision"/> properties. The chunk is a Havok packfile
		/// (hkNFSBinaryPackfileReader): a 0x30-byte header at the next 16-byte boundary, the data, then the local
		/// fixups (pointer offset, target offset) and the virtual fixups (object offset, class hash), all relative to
		/// the data.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read <see cref="Collision"/> with.</param>
		public override void Disassemble(BinaryReader br)
		{
			var start = br.BaseStream.Position;
			br.ReadUInt32(); // ID
			var size = br.ReadInt32();
			var end = start + 8 + size;
			var header = (start + 8 + 0xF) & ~0xFL;

			this._raw = null;
			this.LocalFixUps.Clear();
			this.VirtualFixUps.Clear();

			br.BaseStream.Position = header + 0x20;
			var dataStart = br.ReadInt32();

			if ((uint)dataStart > 0x1000000)
			{

				// big-endian Xbox 360 collision: kept as it was read
				br.BaseStream.Position = header + 0x20;
				var bigStart = (int)System.Buffers.Binary.BinaryPrimitives.ReverseEndianness((uint)br.ReadInt32());
				br.BaseStream.Position = header + bigStart;
				var hash = System.Buffers.Binary.BinaryPrimitives.ReverseEndianness(br.ReadUInt32());
				var name = hash.VltString(LookupReturn.EMPTY);
				this._collection_name = String.IsNullOrEmpty(name) ? $"0x{hash:X8}" : name;
				this._readName = this._collection_name;

				br.BaseStream.Position = start;
				this._raw = br.ReadBytes((int)(end - start));
				return;

			}

			var localOffset = br.ReadInt32();
			var virtualOffset = br.ReadInt32();
			var endOffset = br.ReadInt32();

			br.BaseStream.Position = start + 8;
			this._padding = br.ReadBytes((int)(header - start - 8));
			this._header = br.ReadBytes(dataStart);
			this._data = br.ReadBytes(localOffset);

			for (int loop = 0; loop < (virtualOffset - localOffset) / 8; ++loop)
			{

				var fixup = new LocalFixUp();
				fixup.Read(br);
				this.LocalFixUps.Add(fixup);

			}

			for (int loop = 0; loop < (endOffset - virtualOffset) / 8; ++loop)
			{

				var fixup = new VirtualFixUp();
				fixup.Read(br);
				this.VirtualFixUps.Add(fixup);

			}

			this._tail = br.ReadBytes((int)Math.Max(0, end - br.BaseStream.Position));
			br.BaseStream.Position = end;

			this.ReadData();
		}

		// pointer offset -> target offset, from the local fixups
		private Dictionary<int, int> GetLinks()
		{
			var links = new Dictionary<int, int>();
			foreach (var fixup in this.LocalFixUps) if (fixup.fromOffset != -1) links.TryAdd(fixup.fromOffset, fixup.toOffset);
			return links;
		}

		private void ReadData()
		{
			this.Root = null;
			this._bounds.Clear();
			this._vertices.Clear();
			this._translates.Clear();
			this._transforms.Clear();
			this._boxes.Clear();
			this._spheres.Clear();

			var links = this.GetLinks();
			using var ms = new MemoryStream(this._data);
			using var br = new BinaryReader(ms);

			// scgHeader: fNameHash, fNumBounds, fIsResolved, fRigHash, fRoot, fDebugName, arrBones, arrRenderNodes
			var hash = BitConverter.ToUInt32(this._data, 0);
			this.IsResolved = BitConverter.ToInt32(this._data, 8) == 0 ? eBoolean.False : eBoolean.True;
			this._collection_name = hash.VltString(LookupReturn.EMPTY);

			if (String.IsNullOrEmpty(this._collection_name) && links.TryGetValue(0x14, out int debugName))
			{

				br.BaseStream.Position = debugName;
				this._collection_name = br.ReadNullTermUTF8();

			}

			if (String.IsNullOrEmpty(this._collection_name)) this._collection_name = $"0x{hash:X8}";
			this._readName = this._collection_name;

			if (links.TryGetValue(0x24, out int renderNodes))
			{

				br.BaseStream.Position = renderNodes + 0x10;
				this.RenderPivotX = br.ReadSingle();
				this.RenderPivotY = br.ReadSingle();
				this.RenderPivotZ = br.ReadSingle();
				this.RenderPivotW = br.ReadSingle();

			}

			// the tree, from the root bound the header points to
			var classes = new Dictionary<int, CollisionClass>();
			foreach (var fixup in this.VirtualFixUps) if (fixup.fromOffset != -1) classes.TryAdd(fixup.fromOffset, fixup.ClassID);
			var seen = new HashSet<int>();

			if (links.TryGetValue(0x10, out int root)) this.Root = this.ReadBound(br, root, links, classes, seen);
			this._layout = this.GetLayout();
		}

		private CollisionBound ReadBound(BinaryReader br, int offset, Dictionary<int, int> links,
			Dictionary<int, CollisionClass> classes, HashSet<int> seen)
		{
			if (offset < 0 || offset + 0x90 > this._data.Length || !seen.Add(offset)) return null;

			var bound = new CollisionBound() { Offset = offset, HavokShape = null };
			br.BaseStream.Position = offset;
			bound.Read(br);
			bound.Template = this._data.AsSpan(offset, 0x90).ToArray();

			if (links.TryGetValue(offset + 0x70, out int shape)) bound.HavokShape = this.ReadShape(br, shape, links, classes, seen);

			var count = BitConverter.ToInt32(this._data, offset + 0x7C);

			if (count > 0 && links.TryGetValue(offset + 0x78, out int children))
			{

				for (int loop = 0; loop < count; ++loop)
				{

					if (!links.TryGetValue(children + loop * 4, out int child)) continue;
					var result = this.ReadBound(br, child, links, classes, seen);
					if (result != null) bound.Children.Add(result);

				}

			}

			return bound;
		}

		private CollisionShape ReadShape(BinaryReader br, int offset, Dictionary<int, int> links,
			Dictionary<int, CollisionClass> classes, HashSet<int> seen)
		{
			if (offset < 0 || offset >= this._data.Length || !seen.Add(offset)) return null;
			classes.TryGetValue(offset, out var type);

			CollisionShape shape = type switch
			{
				CollisionClass.hkpBoxShape => new BoxShape(),
				CollisionClass.hkpSphereShape => new SphereShape(),
				CollisionClass.hkpCylinderShape => new CylinderShape(),
				CollisionClass.hkpConvexTranslateShape => new ConvexTranslateShape(),
				CollisionClass.hkpConvexTransformShape => new ConvexTransformShape(),
				CollisionClass.hkpConvexVerticesShape => new ConvexVerticesShape()
				{
					RotatedVerticesOffset = links.TryGetValue(offset + 0x40, out int rotated) ? rotated : -1,
					PlaneEquationsOffset = links.TryGetValue(offset + 0x50, out int planes) ? planes : -1,
				},
				// a class Nikki does not read, or none: its bytes, up to the next object or array
				_ => new UnknownShape(type, this.NextStart(offset) - offset),
			};

			if (offset + shape.Size > this._data.Length) return null;

			shape.Offset = offset;
			shape.Template = this._data.AsSpan(offset, shape.Size).ToArray();
			br.BaseStream.Position = offset;

			switch (shape)
			{

				case BoxShape box: box.Read(br); break;
				case SphereShape sphere: sphere.Read(br); break;
				case CylinderShape cylinder: cylinder.Read(br); break;
				case ConvexTranslateShape translate: translate.Read(br); break;
				case ConvexTransformShape transform: transform.Read(br); break;
				case ConvexVerticesShape vertices: vertices.ReadAt(br); break;

			}

			if (links.TryGetValue(offset + 0x18, out int inner) && shape is ConvexTranslateShape or ConvexTransformShape)
			{

				shape.Inner = this.ReadShape(br, inner, links, classes, seen);

			}

			return shape;
		}

		// where the next object or array after an offset starts, or the end of the data
		private int NextStart(int offset)
		{
			var next = this._data.Length;
			foreach (var fixup in this.VirtualFixUps) if (fixup.fromOffset > offset && fixup.fromOffset < next) next = fixup.fromOffset;
			foreach (var fixup in this.LocalFixUps) if (fixup.toOffset > offset && fixup.toOffset < next) next = fixup.toOffset;
			return next;
		}

		// shapes of one type, in the order the file has them
		private List<T> GetShapes<T>(List<T> legacy) where T : CollisionShape
		{
			if (this.Root is null) return legacy;
			var list = new List<T>();
			foreach (var bound in this.Root.GetAllBounds()) list.AddRange(bound.GetShapes().OfType<T>());
			return list;
		}

		// what the packfile lays out: the objects of the tree and the sizes of their arrays
		private List<object> GetLayout()
		{
			var layout = new List<object>();
			if (this.Root is null) return layout;

			foreach (var bound in this.Root.GetAllBounds())
			{

				layout.Add(bound);
				layout.Add(bound.Children.Count);
				foreach (var child in bound.Children) layout.Add(child);

				foreach (var shape in bound.GetShapes())
				{

					layout.Add(shape);
					if (shape is not ConvexVerticesShape vertices) continue;
					layout.Add(vertices.NumberOfRotatedVertices);
					layout.Add(vertices.NumberOfPlaneEquations);

				}

				layout.Add(null); // end of the shapes of this bound

			}

			return layout;
		}

		// true if bounds or shapes were added, removed or moved since the collision was read or last written
		private bool LayoutChanged()
		{
			var layout = this.GetLayout();
			if (layout.Count != this._layout.Count) return true;

			for (int loop = 0; loop < layout.Count; ++loop)
			{

				var a = layout[loop];
				var b = this._layout[loop];
				if (a is int x ? !(b is int y && x == y) : !ReferenceEquals(a, b)) return true;

			}

			return false;
		}

		/// <summary>
		/// Lays out the packfile data from the tree of bounds, the way the game files have it: the header, its
		/// debug name, the render node, then every bound followed by the array of its children, its shapes and
		/// the bounds under it. The local fixups list the arrays first, then the pointers to objects backwards;
		/// the virtual fixups list every object.
		/// </summary>
		private void Rebuild()
		{
			this.Root ??= NewRoot();

			var arrays = new List<LocalFixUp>();
			var pointers = new List<LocalFixUp>();
			var objects = new List<VirtualFixUp>();
			var bounds = this.Root.GetAllBounds();

			void Link(List<LocalFixUp> list, long from, long to) => list.Add(new LocalFixUp() { fromOffset = (int)from, toOffset = (int)to });
			void Object(long offset, CollisionClass type) => objects.Add(new VirtualFixUp() { fromOffset = (int)offset, ClassID = type });

			byte[] renderNode = null;

			if (this._data != null && this.GetLinks().TryGetValue(0x24, out int oldNode) && oldNode + 0x20 <= this._data.Length)
			{

				renderNode = this._data.AsSpan(oldNode, 0x20).ToArray();

			}

			var rig = this._data?.Length >= 0x10 ? BitConverter.ToInt32(this._data, 0x0C) : 0;

			using var ms = new MemoryStream();
			using var bw = new BinaryWriter(ms);

			void Align()
			{
				while ((ms.Position & 0xF) != 0) bw.Write((byte)0);
			}

			void WriteShape(CollisionShape shape, int depth)
			{
				var at = (int)ms.Position;
				if (shape.ClassID != 0) Object(at, shape.ClassID);
				shape.Build(bw, at);

				if (shape is ConvexVerticesShape vertices)
				{

					if (vertices.RotatedVerticesOffset >= 0) Link(arrays, at + 0x40, vertices.RotatedVerticesOffset);
					if (vertices.PlaneEquationsOffset >= 0) Link(arrays, at + 0x50, vertices.PlaneEquationsOffset);

				}

				if (shape.Inner != null && depth < 16)
				{

					Link(pointers, at + 0x18, ms.Position);
					WriteShape(shape.Inner, depth + 1);

				}
			}

			void WriteBound(CollisionBound bound, int depth)
			{
				var at = (int)ms.Position;
				Object(at, CollisionClass.scgBounds);
				bound.Build(bw, at);
				var children = -1L;

				if (bound.Children.Count > 0)
				{

					children = ms.Position;
					Link(arrays, at + 0x78, children);
					for (int loop = 0; loop < bound.Children.Count; ++loop) bw.Write(0);
					Align();

				}

				if (bound.HavokShape != null)
				{

					Link(pointers, at + 0x70, ms.Position);
					WriteShape(bound.HavokShape, 0);

				}

				if (depth > 64) return; // a bound in its own tree

				for (int loop = 0; loop < bound.Children.Count; ++loop)
				{

					Link(pointers, children + loop * 4, ms.Position);
					WriteBound(bound.Children[loop], depth + 1);

				}
			}

			// scgHeader
			Object(0, CollisionClass.scgHeader);
			bw.Write(this._collection_name.VltHash());
			bw.Write(bounds.Count);
			bw.Write(this.IsResolved == eBoolean.True ? 1 : 0);
			bw.Write(rig);
			bw.Write(0); // fRoot
			bw.Write(0); // fDebugName
			bw.Write(0); // arrBones: data, size, capacity and flags
			bw.Write(0);
			bw.Write(0xC0000000);
			bw.Write(0); // arrRenderNodes
			bw.Write(1);
			bw.Write(0xC0000001);

			// debug name
			Link(arrays, 0x14, ms.Position);
			bw.WriteNullTermUTF8(this._collection_name);
			Align();

			// scgRenderNode: fBounds, then m_vecPivotToRootRenderSpace
			var node = ms.Position;
			Link(arrays, 0x24, node);
			bw.Write(renderNode ?? new byte[0x20]);
			ms.Position = node + 0x10;
			bw.Write(this.RenderPivotX);
			bw.Write(this.RenderPivotY);
			bw.Write(this.RenderPivotZ);
			bw.Write(this.RenderPivotW);
			ms.Position = node;
			bw.Write(0);
			ms.Position = node + 0x20;

			Link(pointers, 0x10, ms.Position);
			Link(pointers, node, ms.Position);
			WriteBound(this.Root, 0);
			Align();

			arrays.Sort((x, y) => x.fromOffset.CompareTo(y.fromOffset));
			pointers.Sort((x, y) => y.fromOffset.CompareTo(x.fromOffset));

			this.LocalFixUps.Clear();
			this.LocalFixUps.AddRange(arrays);
			this.LocalFixUps.AddRange(pointers);
			if ((this.LocalFixUps.Count & 1) != 0) this.LocalFixUps.Add(new LocalFixUp() { fromOffset = -1, toOffset = -1 });

			this.VirtualFixUps.Clear();
			this.VirtualFixUps.AddRange(objects);
			if ((this.VirtualFixUps.Count & 1) != 0) this.VirtualFixUps.Add(new VirtualFixUp() { fromOffset = -1, ClassID = (CollisionClass)0xFFFFFFFF });

			this._data = ms.ToArray();
			this._header ??= this.NewHeader();
			this._tail ??= Array.Empty<byte>();
			this._readName = this._collection_name;
			this._layout = this.GetLayout();
		}

		// the packfile header (hkPackfileHeader); Assemble writes the offsets of the fixups and of the end
		private byte[] NewHeader()
		{
			using var ms = new MemoryStream();
			using var bw = new BinaryWriter(ms);
			bw.Write(this.Magic);
			bw.Write(0); // m_userTag
			bw.Write(this.Version);
			bw.Write(this.LayoutRules);
			bw.Write(0); // m_contentsSectionOffset
			bw.Write(this.ContentsClassNameCRC);
			bw.Write(this.ContentsVersion);
			bw.Write(0x30); // data start
			bw.Write(-1); // local fixups
			bw.Write(-1); // virtual fixups
			bw.Write(-1); // end
			return ms.ToArray();
		}

		// the root bound of a new collision, as the game files have it
		private static CollisionBound NewRoot() => new CollisionBound()
		{
			Type = CollisionBound.BoundType.kBounds_Invalid,
			Shape = CollisionBound.BoundShape.kShape_Invalid,
			Flags = CollisionBound.BoundFlags.kFlag_NoCollision_MASK,
			HalfDimensionX = 0f,
			HalfDimensionY = 0f,
			HalfDimensionZ = 0f,
			RenderHeirarchyIndex = 0,
		};

		/// <summary>
		/// Returns the bound that has the bound given among its <see cref="CollisionBound.Children"/>.
		/// </summary>
		/// <param name="bound">Bound to find the parent of.</param>
		/// <returns>The parent; null for the root and for a bound that is not in this collision.</returns>
		public CollisionBound GetParent(CollisionBound bound)
		{
			if (this.Root is null) return null;
			foreach (var parent in this.Root.GetAllBounds()) if (parent.Children.Contains(bound)) return parent;
			return null;
		}

		/// <summary>
		/// Adds a new bound, a geometry bound with a box, to the bound given.
		/// </summary>
		/// <param name="parent">Bound to add to; null adds to <see cref="Root"/>.</param>
		/// <returns>The new bound.</returns>
		public CollisionBound AddBound(CollisionBound parent = null)
		{
			this.Root ??= NewRoot();
			var bound = new CollisionBound();
			(parent ?? this.Root).Children.Add(bound);
			return bound;
		}

		/// <summary>
		/// Removes a bound, with the bounds under it, from this collision. The root bound stays.
		/// </summary>
		/// <param name="bound">Bound to remove.</param>
		/// <returns>True if the bound was removed; false otherwise.</returns>
		public bool RemoveBound(CollisionBound bound)
		{
			var parent = this.GetParent(bound);
			return parent != null && parent.Children.Remove(bound);
		}

		/// <summary>
		/// Adds a copy of a bound, with its shapes and the bounds under it, next to it. A copy of the root bound
		/// goes under the root.
		/// </summary>
		/// <param name="bound">Bound to copy.</param>
		/// <returns>The copy; null if the bound is not in this collision.</returns>
		public CollisionBound DuplicateBound(CollisionBound bound)
		{
			if (bound is null || this.Root is null) return null;
			var copy = (CollisionBound)bound.PlainCopy();

			if (bound == this.Root) this.Root.Children.Add(copy);
			else
			{

				var parent = this.GetParent(bound);
				if (parent is null) return null;
				parent.Children.Insert(parent.Children.IndexOf(bound) + 1, copy);

			}

			return copy;
		}

		// A new name goes in the name hash and the debug name; the debug name keeps a 16-byte aligned slot, so the data
		// after it moves when the slot has to grow or shrink.
		private void ApplyName()
		{
			if (this._collection_name == this._readName) return;

			BitConverter.GetBytes(this._collection_name.VltHash()).CopyTo(this._data, 0);
			var links = this.GetLinks();

			if (links.TryGetValue(0x14, out int debugName))
			{

				var slotEnd = this._data.Length;
				foreach (var fixup in this.LocalFixUps) if (fixup.toOffset > debugName && fixup.toOffset < slotEnd) slotEnd = fixup.toOffset;
				foreach (var fixup in this.VirtualFixUps) if (fixup.fromOffset > debugName && fixup.fromOffset < slotEnd) slotEnd = fixup.fromOffset;

				var name = System.Text.Encoding.UTF8.GetBytes(this._collection_name);
				var needed = (name.Length + 1 + 0xF) & ~0xF;
				var delta = needed - (slotEnd - debugName);
				if (delta != 0) this.Move(slotEnd, delta);

				Array.Clear(this._data, debugName, needed);
				name.CopyTo(this._data, debugName);

			}

			this._readName = this._collection_name;
		}

		// Inserts (delta > 0) or removes (delta < 0) bytes of the data at offset, moving everything after it
		private void Move(int offset, int delta)
		{
			var data = new byte[this._data.Length + delta];
			Array.Copy(this._data, 0, data, 0, Math.Min(offset, offset + delta));
			Array.Copy(this._data, offset, data, offset + delta, this._data.Length - offset);
			this._data = data;

			int Shift(int value) => value != -1 && value >= offset ? value + delta : value;

			foreach (var fixup in this.LocalFixUps)
			{

				fixup.fromOffset = Shift(fixup.fromOffset);
				fixup.toOffset = Shift(fixup.toOffset);

			}

			foreach (var fixup in this.VirtualFixUps) fixup.fromOffset = Shift(fixup.fromOffset);

			foreach (var bound in this.CollisionBounds)
			{

				bound.Offset = Shift(bound.Offset);

				foreach (var shape in bound.GetShapes())
				{

					shape.Offset = Shift(shape.Offset);
					if (shape is not ConvexVerticesShape part) continue;
					part.RotatedVerticesOffset = Shift(part.RotatedVerticesOffset);
					part.PlaneEquationsOffset = Shift(part.PlaneEquationsOffset);

				}

			}
		}

		/// <summary>
		/// Lays out a collision from its values alone, as older versions saved every collision; now only for
		/// collisions that were not read from a file (created, or imported from an older export).
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write <see cref="Collision"/> with.</param>
		private void AssembleLegacy(BinaryWriter bw)
		{
			this._start = (int)bw.BaseStream.Position;
			bw.WriteEnum(BinBlockID.Collision);
			bw.Write(-1); // skip, will be calculated later
			bw.Write(0x11111111);
			bw.Write(0x11111111);
			bw.Write(this.Magic);
			bw.Write(0);
			bw.Write(this.Version);
			bw.Write(this.LayoutRules);
			bw.Write(0);
			bw.Write(this.ContentsClassNameCRC);
			bw.Write(this.ContentsVersion);
			bw.Write(48); // Absolute Data Start
			bw.Write(-1); // Local FixUps Offset
			bw.Write(-1); // Virtual FixUps Offset
			bw.Write(-1); // End Offset
			bw.Write(this.VltKey);
			bw.Write(this.NumberOfBounds);
			bw.Write(this.IsResolved == eBoolean.False ? (int)0 : (int)1);
			bw.Write(0); // RigHash
			bw.Write(0); // Root
			bw.Write(0); // DebugName
			bw.Write(0); // arrBones data
			bw.Write(0); // arrBones size
			bw.Write(0xC0000000); // arrBones cap and flags
			bw.Write(0); // arrRenderNodes data
			bw.Write(1); // arrRenderNodes size
			bw.Write(0xC0000001); // arrRenderNodes cap and flags
			bw.WriteNullTermUTF8(this._collection_name, 0x20);
			bw.Write(RenderPivotX);
			bw.Write(RenderPivotY);
			bw.Write(RenderPivotZ);
			bw.Write(RenderPivotW);

			// Create a new fixup table
			var NewVirtualFixUps = new List<VirtualFixUp>();

			// Write existing data according to old virtual FixUps
			int WrittenBounds = 0;
			int WrittenBoxShapes = 0;
			int WrittenConvexTransformShapes = 0;
			int WrittenConvexTranslateShapes = 0;
			int WrittenConvexVerticesShapes = 0;
			int WrittenSphereShapes = 0;

			for (int loop = 0; loop < this.NumberOfVirtualFixUps; ++loop)
			{
				if (this.VirtualFixUps[loop].fromOffset == -1) continue; // the entry that pads the list to 16 bytes
				var NewFixUp = new VirtualFixUp();
				bw.BaseStream.Position = this._start + this.VirtualFixUps[loop].fromOffset + 0x40;
				NewFixUp.fromOffset = (int)bw.BaseStream.Position - this._start - 0x40;
				switch (this.VirtualFixUps[loop].ClassID)
				{

					case CollisionClass.scgBounds:
						if (WrittenBounds < this.NumberOfBounds)
						{
							NewFixUp.ClassID = CollisionClass.scgBounds;
							this.CollisionBounds[WrittenBounds++].Write(bw);
							NewVirtualFixUps.Add(NewFixUp);
						}
						break;
					case CollisionClass.hkpBoxShape:
						if (WrittenBoxShapes < this.NumberOfBoxShapes)
                        {
							NewFixUp.ClassID = CollisionClass.hkpBoxShape;
							this.BoxShapes[WrittenBoxShapes++].Write(bw);
							NewVirtualFixUps.Add(NewFixUp);
						}
						break;
					case CollisionClass.hkpConvexTransformShape:
						if (WrittenConvexTransformShapes < this.NumberOfConvexTransformShapes)
                        {
							NewFixUp.ClassID = CollisionClass.hkpConvexTransformShape;
							this.ConvexTransformShapes[WrittenConvexTransformShapes++].Write(bw);
							NewVirtualFixUps.Add(NewFixUp);
						}
						break;
					case CollisionClass.hkpConvexTranslateShape:
						if (WrittenConvexTranslateShapes < this.NumberOfConvexTranslateShapes)
                        {
							NewFixUp.ClassID = CollisionClass.hkpConvexTranslateShape;
							this.ConvexTranslateShapes[WrittenConvexTranslateShapes++].Write(bw);
							NewVirtualFixUps.Add(NewFixUp);
						}
						break;
					case CollisionClass.hkpConvexVerticesShape:
						if (WrittenConvexVerticesShapes < this.NumberOfConvexVerticesShapes)
                        {
							NewFixUp.ClassID = CollisionClass.hkpConvexVerticesShape;
							this.ConvexVerticesShapes[WrittenConvexVerticesShapes++].Write(bw);
							NewVirtualFixUps.Add(NewFixUp);
						}
						break;
					case CollisionClass.hkpSphereShape:
						if (WrittenSphereShapes < this.NumberOfSphereShapes)
                        {
							NewFixUp.ClassID = CollisionClass.hkpSphereShape;
							this.SphereShapes[WrittenSphereShapes++].Write(bw);
							NewVirtualFixUps.Add(NewFixUp);
						}
						break;
					case CollisionClass.scgHeader:
						if (loop == 0)
                        {
							NewFixUp.fromOffset = 0;
							NewFixUp.ClassID = CollisionClass.scgHeader;
							NewVirtualFixUps.Add(NewFixUp);
						}
						break;
					default:
						break;
				}
			}

			// Write new ones

			// Write bounds
			for (int loop = WrittenBounds; loop < this.NumberOfBounds; ++loop)
			{
				var NewFixUp = new VirtualFixUp();
				NewFixUp.ClassID = CollisionClass.scgBounds;
				NewFixUp.fromOffset = (int)bw.BaseStream.Position - this._start - 0x40;
				this.CollisionBounds[loop].Write(bw);
				NewVirtualFixUps.Add(NewFixUp);
			}

			// Write box shapes
			for (int loop = WrittenBoxShapes; loop < this.NumberOfBoxShapes; ++loop)
			{
				var NewFixUp = new VirtualFixUp();
				NewFixUp.ClassID = CollisionClass.hkpBoxShape;
				NewFixUp.fromOffset = (int)bw.BaseStream.Position - this._start - 0x40;
				this.BoxShapes[loop].Write(bw);
				NewVirtualFixUps.Add(NewFixUp);
			}

			// Write convex transform shapes
			for (int loop = WrittenConvexTransformShapes; loop < this.NumberOfConvexTransformShapes; ++loop)
			{
				var NewFixUp = new VirtualFixUp();
				NewFixUp.ClassID = CollisionClass.hkpConvexTransformShape;
				NewFixUp.fromOffset = (int)bw.BaseStream.Position - this._start - 0x40;
				this.ConvexTransformShapes[loop].Write(bw);
				NewVirtualFixUps.Add(NewFixUp);
			}

			// Write convex translate shapes
			for (int loop = WrittenConvexTranslateShapes; loop < this.NumberOfConvexTranslateShapes; ++loop)
			{
				var NewFixUp = new VirtualFixUp();
				NewFixUp.ClassID = CollisionClass.hkpConvexTranslateShape;
				NewFixUp.fromOffset = (int)bw.BaseStream.Position - this._start - 0x40;
				this.ConvexTranslateShapes[loop].Write(bw);
				NewVirtualFixUps.Add(NewFixUp);
			}

			// Write convex vertices shapes
			for (int loop = WrittenConvexVerticesShapes; loop < this.NumberOfConvexVerticesShapes; ++loop)
			{
				var NewFixUp = new VirtualFixUp();
				NewFixUp.ClassID = CollisionClass.hkpConvexVerticesShape;
				NewFixUp.fromOffset = (int)bw.BaseStream.Position - this._start - 0x40;
				this.ConvexVerticesShapes[loop].Write(bw);
				NewVirtualFixUps.Add(NewFixUp);
			}

			// Write sphere shapes
			for (int loop = WrittenSphereShapes; loop < this.NumberOfSphereShapes; ++loop)
			{
				var NewFixUp = new VirtualFixUp();
				NewFixUp.ClassID = CollisionClass.hkpSphereShape;
				NewFixUp.fromOffset = (int)bw.BaseStream.Position - this._start - 0x40;
				this.SphereShapes[loop].Write(bw);
				NewVirtualFixUps.Add(NewFixUp);
			}

			// Write local fixups
			this._localFixUpsOffset = (int)bw.BaseStream.Position - this._start - 0x40;

			for (int loop = 0; loop < this.NumberOfLocalFixUps; ++loop)
			{

				this.LocalFixUps[loop].Write(bw);
			}
			// add alignment if needed
			if (this.NumberOfLocalFixUps % 2 != 0) bw.WriteBytes(0xFF, 8);

			// Write virtual fixups
			this._virtualFixUpsOffset = (int)bw.BaseStream.Position - this._start - 0x40;

			for (int loop = 0; loop < NewVirtualFixUps.Count; ++loop)
			{

				NewVirtualFixUps[loop].Write(bw);
			}
			// add alignment if needed
			if (NewVirtualFixUps.Count % 2 != 0) bw.WriteBytes(0xFF, 8);

			// Get file end
			this._endOffset = (int)bw.BaseStream.Position - this._start - 0x40;

			// Go back to write size and offsets
			bw.BaseStream.Position = this._start + 4;
			bw.Write(this._endOffset + 0x38); // size
			bw.BaseStream.Position = this._start + 0x34;
			bw.Write(this._localFixUpsOffset);
			bw.Write(this._virtualFixUpsOffset);
			bw.Write(this._endOffset);
			// Go to the end again
			bw.BaseStream.Position = this._start + this._endOffset + 0x40;
		}

		/// <summary>
		/// Casts all attributes from this object to another one.
		/// </summary>
		/// <param name="CName">CollectionName of the new created object.</param>
		/// <returns>Memory casted copy of the object.</returns>
		public override Collectable MemoryCast(string CName)
		{
			// an exact copy: written and read back, then renamed
			var result = new Collision() { Manager = this.Manager };

			using (var ms = new MemoryStream())
			{

				using (var bw = new BinaryWriter(ms, System.Text.Encoding.UTF8, true)) this.Assemble(bw);
				ms.Position = 0;
				using var br = new BinaryReader(ms);
				result.Disassemble(br);

			}

			result._collection_name = CName;
			CName.VltHash();
			return result;
		}

		/// <summary>
		/// Returns CollectionName, BinKey and GameSTR of this <see cref="Collision"/> 
		/// as a string value.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString()
		{
			return $"Collection Name: {this.CollectionName} | " +
				   $"BinKey: {this.BinKey:X8} | Game: {this.GameSTR}";
		}

		#endregion

		#region Serialization

		/// <summary>
		/// Serializes instance into a byte array and stores it in the file provided.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public override void Serialize(BinaryWriter bw)
		{
			byte[] array;
			using (var ms = new MemoryStream(0x1000))
			using (var writer = new BinaryWriter(ms))
			{

				writer.WriteNullTermUTF8(this._collection_name);
				writer.Write(-1); // the whole chunk follows; older exports listed the objects here, starting with their count

				using (var chunk = new MemoryStream())
				{

					using (var cw = new BinaryWriter(chunk, System.Text.Encoding.UTF8, true)) this.Assemble(cw);
					writer.Write((int)chunk.Length);
					writer.Write(chunk.ToArray());

				}

				array = ms.ToArray();

			}

			array = Interop.Compress(array, LZCompressionType.RAWW);

			var header = new SerializationHeader(array.Length, this.GameINT, this.Manager.Name);
			header.Write(bw);
			bw.Write(array.Length);
			bw.Write(array);
		}

		/// <summary>
		/// Deserializes byte array into an instance by loading data from the file provided.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public override void Deserialize(BinaryReader br)
		{
			int size = br.ReadInt32();
			var array = br.ReadBytes(size);

			array = Interop.Decompress(array);

			using var ms = new MemoryStream(array);
			using var reader = new BinaryReader(ms);

			var name = reader.ReadNullTermUTF8();
			this._collection_name = name;
			var count = reader.ReadInt32();

			if (count == -1)
			{

				var chunk = reader.ReadBytes(reader.ReadInt32());
				using var cs = new MemoryStream(chunk);
				using var cr = new BinaryReader(cs);
				this.Disassemble(cr);
				this._collection_name = name;
				return;

			}

			// an older export: the objects, laid out the way older versions saved them, then read back
			this.Root = null;
			this._data = null;
			this.CollisionBounds.Clear();
			this.LocalFixUps.Clear();
			this.VirtualFixUps.Clear();
			this.NumberOfBounds = count;
			this.NumberOfBoxShapes = reader.ReadInt32();
			this.NumberOfConvexTransformShapes = reader.ReadInt32();
			this.NumberOfConvexTranslateShapes = reader.ReadInt32();
			this.NumberOfConvexVerticesShapes = reader.ReadInt32();
			this.NumberOfSphereShapes = reader.ReadInt32();
			this.NumberOfLocalFixUps = reader.ReadInt32();
			this.NumberOfVirtualFixUps = reader.ReadInt32();

			for (int loop = 0; loop < this.NumberOfBounds; ++loop)
			{

				this.CollisionBounds[loop].Read(reader);

			}

			for (int loop = 0; loop < this.NumberOfBoxShapes; ++loop)
			{

				this.BoxShapes[loop].Read(reader);

			}

			for (int loop = 0; loop < this.NumberOfConvexTransformShapes; ++loop)
			{

				this.ConvexTransformShapes[loop].Read(reader);

			}

			for (int loop = 0; loop < this.NumberOfConvexTranslateShapes; ++loop)
			{

				this.ConvexTranslateShapes[loop].Read(reader);

			}

			for (int loop = 0; loop < this.NumberOfConvexVerticesShapes; ++loop)
			{

				this.ConvexVerticesShapes[loop].Read(reader);

			}

			for (int loop = 0; loop < this.NumberOfSphereShapes; ++loop)
			{

				this.SphereShapes[loop].Read(reader);

			}

			for (int loop = 0; loop < this.NumberOfLocalFixUps; ++loop)
			{

				this.LocalFixUps[loop].Read(reader);

			}

			for (int loop = 0; loop < this.NumberOfVirtualFixUps; ++loop)
			{

				this.VirtualFixUps[loop].Read(reader);

			}

			this.IsResolved = reader.ReadEnum<eBoolean>();
			this.RenderPivotX = reader.ReadSingle();
			this.RenderPivotY = reader.ReadSingle();
			this.RenderPivotZ = reader.ReadSingle();
			this.RenderPivotW = reader.ReadSingle();
		
			this._data = null;
			using var legacy = new MemoryStream();
			using (var lw = new BinaryWriter(legacy, System.Text.Encoding.UTF8, true)) this.AssembleLegacy(lw);
			legacy.Position = 0;
			using var lr = new BinaryReader(legacy);
			this.Disassemble(lr);
			this._collection_name = name;
		}

		#endregion
	}
}
