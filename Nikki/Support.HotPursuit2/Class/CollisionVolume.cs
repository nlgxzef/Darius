using CoreExtensions.Conversions;
using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Support.HotPursuit2.Framework;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;



namespace Nikki.Support.HotPursuit2.Class
{
	/// <summary>
	/// <see cref="CollisionVolume"/> is a pipeline polyhedron of Hot Pursuit 2: the convex shape a smokeable collides
	/// with, found by the hash of its name (LoaderCollisionVolumes, FindPipelinePolyhedron). Its shape is kept as the
	/// file has it: the vertices, edges, faces and Voronoi planes depend on each other, so they are shown, not edited.
	/// </summary>
	public class CollisionVolume : Collectable
	{
		#region Constants

		/// <summary>
		/// Chunk of the volumes.
		/// </summary>
		public const uint MainID = 0x80034020;

		/// <summary>
		/// Chunk of the header of a volume, which starts it.
		/// </summary>
		public const uint HeaderID = 0x00034021;

		/// <summary>
		/// Chunk of the faces of a volume, 0x18 bytes each.
		/// </summary>
		public const uint FaceID = 0x00034022;

		/// <summary>
		/// Chunk of the edges of a volume, 0x0C bytes each.
		/// </summary>
		public const uint EdgeID = 0x00034023;

		/// <summary>
		/// Chunk of the vertices of a volume, 0x14 bytes each.
		/// </summary>
		public const uint VertexID = 0x00034024;

		/// <summary>
		/// Chunk of the Voronoi planes of a volume, 0x18 bytes each.
		/// </summary>
		public const uint VoronoiPlaneID = 0x00034025;

		/// <summary>
		/// Size of the header of a volume.
		/// </summary>
		public const int HeaderSize = 0x60;

		/// <summary>
		/// Maximum length of the name of a volume.
		/// </summary>
		public const int MaxCNameLength = 0x1F;

		private const int HeaderKey = 0x30;
		private const int HeaderName = 0x34;
		private const int VertexSize = 0x14;
		private const int EdgeSize = 0x0C;
		private const int FaceSize = 0x18;
		private const int PlaneSize = 0x18;

		#endregion

		#region Fields

		private string _collection_name;
		private byte[] _header = new byte[HeaderSize];

		// the chunks after the header, in the order the file has them
		private List<(uint ID, byte[] Data)> _parts = new List<(uint ID, byte[] Data)>();

		// the name and hash as the file has them, kept while the volume keeps the name it was shown under
		private string _loaded_shown_name;
		private string _loaded_name;
		private uint _loaded_key;

		#endregion

		#region Main Properties

		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override GameINT GameINT => GameINT.HotPursuit2;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override string GameSTR => GameINT.HotPursuit2.ToString();

		/// <summary>
		/// Manager to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public CollisionVolumeManager Manager { get; set; }

		/// <summary>
		/// Collection name of the variable: the name of the smokeable that uses the volume.
		/// </summary>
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
		/// Hash of the name, by which the game finds the volume.
		/// </summary>
		[Category("Main")]
		[TypeConverter(typeof(HexConverter))]
		public uint BinKey => this.KeptAsLoaded ? this._loaded_key : this.CollectionName.BinHash();

		#endregion

		#region Properties

		/// <summary>
		/// Number of vertices of the shape.
		/// </summary>
		[ReadOnly(true)]
		[Category("Primary")]
		public int NumberOfVertices => this.PartLength(VertexID) / VertexSize;

		/// <summary>
		/// Number of edges of the shape.
		/// </summary>
		[ReadOnly(true)]
		[Category("Primary")]
		public int NumberOfEdges => this.PartLength(EdgeID) / EdgeSize;

		/// <summary>
		/// Number of faces of the shape.
		/// </summary>
		[ReadOnly(true)]
		[Category("Primary")]
		public int NumberOfFaces => this.PartLength(FaceID) / FaceSize;

		/// <summary>
		/// Number of Voronoi planes of the shape.
		/// </summary>
		[ReadOnly(true)]
		[Category("Primary")]
		public int NumberOfVoronoiPlanes => this.PartLength(VoronoiPlaneID) / PlaneSize;

		/// <summary>
		/// Smallest X, Y and Z of the vertices.
		/// </summary>
		[ReadOnly(true)]
		[Category("Primary")]
		public ValueList BoundsMin => this.Bounds(Math.Min);

		/// <summary>
		/// Largest X, Y and Z of the vertices.
		/// </summary>
		[ReadOnly(true)]
		[Category("Primary")]
		public ValueList BoundsMax => this.Bounds(Math.Max);

		private bool KeptAsLoaded => this._loaded_shown_name != null && this.CollectionName == this._loaded_shown_name;

		#endregion

		#region Main

		/// <summary>
		/// Initializes new instance of <see cref="CollisionVolume"/>.
		/// </summary>
		public CollisionVolume() { }

		/// <summary>
		/// New volumes cannot be made from nothing: the game needs a whole convex shape. Copy one instead.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="CollisionVolumeManager"/> to which this instance belongs to.</param>
		public CollisionVolume(string CName, CollisionVolumeManager manager)
		{
			throw new NotSupportedException("A Hot Pursuit 2 collision volume cannot be made from nothing; copy one instead");
		}

		#endregion

		#region Methods

		/// <summary>
		/// Writes the volume: its header, then the rest of its chunks.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Assemble(BinaryWriter bw)
		{
			var header = (byte[])this._header.Clone();
			var name = this.KeptAsLoaded ? this._loaded_name : this.CollectionName;
			Array.Clear(header, HeaderName, MaxCNameLength + 1);
			var bytes = Encoding.ASCII.GetBytes(name);
			Array.Copy(bytes, 0, header, HeaderName, Math.Min(bytes.Length, MaxCNameLength));
			BitConverter.GetBytes(this.BinKey).CopyTo(header, HeaderKey);

			WriteAligned(bw, HeaderID, header);
			foreach (var (id, data) in this._parts) WriteAligned(bw, id, data);
		}

		/// <summary>
		/// Reads a volume at the position of the reader: a header chunk and the chunks after it, up to the next header.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		/// <param name="end">Where the chunk of the volumes ends.</param>
		/// <returns>True if a volume was read.</returns>
		public bool Disassemble(BinaryReader br, long end)
		{
			if (!ReadAligned(br, end, out var id, out var header) || id != HeaderID || header.Length < HeaderSize) return false;

			var parts = new List<(uint ID, byte[] Data)>();

			while (br.BaseStream.Position + 8 <= end)
			{
				var position = br.BaseStream.Position;
				if (br.ReadUInt32() == HeaderID) { br.BaseStream.Position = position; break; }
				br.BaseStream.Position = position;
				if (!ReadAligned(br, end, out var pid, out var data)) return false;
				parts.Add((pid, data));
			}

			if (br.BaseStream.Position != end && br.BaseStream.Position + 8 > end) return false;

			this._header = header;
			this._parts = parts;

			var name = new StringBuilder();
			for (int loop = HeaderName; loop < HeaderName + MaxCNameLength + 1 && header[loop] != 0; ++loop)
			{
				name.Append((char)header[loop]);
			}

			this._loaded_name = name.ToString();
			this._loaded_key = BitConverter.ToUInt32(header, HeaderKey);
			this._collection_name = this._loaded_name;
			this._loaded_shown_name = this._loaded_name;
			return true;
		}

		/// <summary>
		/// Shows the volume under another name while keeping the name and hash the file has; used when a file
		/// has two volumes with the same name.
		/// </summary>
		/// <param name="name">Name to show the volume under.</param>
		internal void ShowAs(string name)
		{
			this._collection_name = name;
			this._loaded_shown_name = name;
		}

		/// <summary>
		/// Casts all attributes from this object to another one.
		/// </summary>
		/// <param name="CName">CollectionName of the new created object.</param>
		/// <returns>Memory casted copy of the object.</returns>
		public override Collectable MemoryCast(string CName)
		{
			return new CollisionVolume()
			{
				Manager = this.Manager,
				_collection_name = CName,
				_header = (byte[])this._header.Clone(),
				_parts = this._parts.Select(_ => (_.ID, (byte[])_.Data.Clone())).ToList(),
			};
		}

		/// <summary>
		/// Serializes instance into a byte array and stores it in the file provided.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Serialize(BinaryWriter bw)
		{
			byte[] array;
			using (var ms = new MemoryStream())
			using (var writer = new BinaryWriter(ms))
			{
				writer.WriteNullTermUTF8(this.CollectionName);
				this.Assemble(writer);
				array = ms.ToArray();
			}

			array = Interop.Compress(array, LZCompressionType.RAWW);

			var header = new SerializationHeader(array.Length, this.GameINT, this.Manager?.Name ?? "CollisionVolumes");
			header.Write(bw);
			bw.Write(array.Length);
			bw.Write(array);
		}

		/// <summary>
		/// Deserializes byte array into an instance by loading data from the file provided.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public void Deserialize(BinaryReader br)
		{
			int size = br.ReadInt32();
			var array = Interop.Decompress(br.ReadBytes(size));

			using var ms = new MemoryStream(array);
			using var reader = new BinaryReader(ms);

			var name = reader.ReadNullTermUTF8();
			if (!this.Disassemble(reader, ms.Length)) throw new InvalidDataException("Collision volume data is not valid");
			this._collection_name = name;
			this._loaded_shown_name = null;
		}

		/// <summary>
		/// Returns CollectionName, BinKey and GameSTR of this <see cref="CollisionVolume"/> as a string value.
		/// </summary>
		public override string ToString() => $"Collection Name: {this.CollectionName} | BinKey: {this.BinKey:X8} | Game: {this.GameSTR}";

		private int PartLength(uint id) => this._parts.Where(_ => _.ID == id).Sum(_ => _.Data.Length);

		// A vertex is a word, then X, Y and Z, then the index of its first Voronoi plane
		private ValueList Bounds(Func<float, float, float> pick)
		{
			var data = this._parts.FirstOrDefault(_ => _.ID == VertexID).Data;
			if (data == null || data.Length < VertexSize) return ValueList.ReadOnly(Array.Empty<float>());

			var result = new float[3];
			for (int loop = 0; loop + VertexSize <= data.Length; loop += VertexSize)
			{
				for (int axis = 0; axis < 3; ++axis)
				{
					var value = BitConverter.ToSingle(data, loop + 4 + axis * 4);
					result[axis] = loop == 0 ? value : pick(result[axis], value);
				}
			}

			return ValueList.ReadOnly(result, ValueList.Vector);
		}

		// The game puts the data of a chunk 16 bytes aligned; the padding before it is part of the chunk
		private static void WriteAligned(BinaryWriter bw, uint id, byte[] data)
		{
			bw.Write(id);
			var start = bw.BaseStream.Position + 4;
			var padding = (int)(((start + 15) & ~15L) - start);
			bw.Write(padding + data.Length);
			for (int loop = 0; loop < padding; ++loop) bw.Write((byte)0x11); // the game's files fill it with 0x11
			bw.Write(data);
		}

		private static bool ReadAligned(BinaryReader br, long end, out uint id, out byte[] data)
		{
			id = 0;
			data = null;
			if (br.BaseStream.Position + 8 > end) return false;

			id = br.ReadUInt32();
			var size = br.ReadInt32();
			var start = br.BaseStream.Position;
			if (size < 0 || start + size > end) return false;

			var aligned = (start + 15) & ~15L;
			if (aligned > start + size) aligned = start + size;
			br.BaseStream.Position = aligned;
			data = br.ReadBytes((int)(start + size - aligned));
			br.BaseStream.Position = start + size;
			return true;
		}

		#endregion
	}
}
