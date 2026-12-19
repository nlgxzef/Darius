using CoreExtensions.Conversions;
using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Support.Shared.Parts.CollisionParts;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;



namespace Nikki.Support.Shared.Class
{
	/// <summary>
	/// <see cref="CollisionVolume"/> (CV) is the convex hull (GJKPolytope) a car collides with, found by the hash
	/// of its name: the car's name with "_CV" after it, or the CV attribute of the car's body kit.
	/// </summary>
	public abstract class CollisionVolume : Collectable
	{
		#region Constants

		/// <summary>
		/// ID of the chunk that holds the collision volumes (BCHUNK_SPEED_PIPELINE_POLYHEDRON_CHUNKS).
		/// </summary>
		public const uint MainID = 0x80034020;

		/// <summary>
		/// ID of the chunk with the header of a volume.
		/// </summary>
		public const uint HeaderID = 0x00039200;

		/// <summary>
		/// ID of the chunk with the vertices of a volume.
		/// </summary>
		public const uint VertexID = 0x00039201;

		/// <summary>
		/// ID of the chunk with the neighbour table of a volume.
		/// </summary>
		public const uint NeighbourID = 0x00039202;

		/// <summary>
		/// Size of the header (GJKPolytope) of a volume.
		/// </summary>
		public const int HeaderSize = 0x58;

		/// <summary>
		/// Longest name a volume can have.
		/// </summary>
		public const int MaxCNameLength = 0x1F;

		private const int HeaderNumVertices = 0x14;
		private const int HeaderKey = 0x18;
		private const int HeaderName = 0x1C;
		private const int HeaderNumNeighbours = 0x3C;

		#endregion

		#region Fields

		private byte[] _header = new byte[HeaderSize];
		private ushort[] _neighbours = Array.Empty<ushort>();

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
		public override GameINT GameINT => GameINT.None;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override string GameSTR => GameINT.None.ToString();

		/// <summary>
		/// Name of the manager the volume belongs to.
		/// </summary>
		[Browsable(false)]
		protected abstract string ManagerName { get; }

		/// <summary>
		/// Hash the game finds the volume by: the bin hash of its name.
		/// </summary>
		[Category("Main")]
		[TypeConverter(typeof(HexConverter))]
		public uint BinKey => this.KeptAsLoaded ? this._loaded_key : this.CollectionName.BinHash();

		#endregion

		#region Properties

		/// <summary>
		/// Number of vertices of the volume.
		/// </summary>
		[ReadOnly(true)]
		[Category("Primary")]
		public int NumberOfVertices => this.Vertices.Count;

		/// <summary>
		/// Number of entries in the neighbour table of the volume.
		/// </summary>
		[ReadOnly(true)]
		[Category("Primary")]
		public int NumberOfNeighbours => this._neighbours.Length;

		/// <summary>
		/// Lowest corner of the volume.
		/// </summary>
		[ReadOnly(true)]
		[Category("Primary")]
		public ValueList BoundsMin => this.Vertices.Count == 0 ? ValueList.ReadOnly(Array.Empty<float>())
			: ValueList.ReadOnly(new[] { this.Vertices.Min(_ => _.X), this.Vertices.Min(_ => _.Y), this.Vertices.Min(_ => _.Z) }, ValueList.Vector);

		/// <summary>
		/// Highest corner of the volume.
		/// </summary>
		[ReadOnly(true)]
		[Category("Primary")]
		public ValueList BoundsMax => this.Vertices.Count == 0 ? ValueList.ReadOnly(Array.Empty<float>())
			: ValueList.ReadOnly(new[] { this.Vertices.Max(_ => _.X), this.Vertices.Max(_ => _.Y), this.Vertices.Max(_ => _.Z) }, ValueList.Vector);

		/// <summary>
		/// The vertices of the volume. Their positions can be changed; how many there are and how they are joined
		/// cannot.
		/// </summary>
		[Category("Secondary")]
		[TypeConverter(typeof(ExpandableListConverter<CollisionVertex>))]
		public List<CollisionVertex> Vertices { get; private set; } = new List<CollisionVertex>();

		private bool KeptAsLoaded => this._loaded_shown_name != null && this.CollectionName == this._loaded_shown_name;

		#endregion

		#region Methods

		/// <summary>
		/// Makes the volume a box 2 by 2 by 2 around the centre, which a new volume starts as.
		/// </summary>
		protected void MakeBox()
		{
			this._header = new byte[HeaderSize];
			BitConverter.GetBytes(3).CopyTo(this._header, 0x00);
			BitConverter.GetBytes(3).CopyTo(this._header, 0x04);
			BitConverter.GetBytes(1).CopyTo(this._header, 0x10);

			this.Vertices = new List<CollisionVertex>(8);
			this._neighbours = new ushort[24];

			for (int loop = 0; loop < 8; ++loop)
			{
				var data = new byte[CollisionVertex.BaseClassSize];
				BitConverter.GetBytes(3).CopyTo(data, 0x00);
				BitConverter.GetBytes(3).CopyTo(data, 0x04);
				BitConverter.GetBytes((short)3).CopyTo(data, 0x08);
				BitConverter.GetBytes((short)(loop * 3)).CopyTo(data, 0x0A);
				BitConverter.GetBytes((short)loop).CopyTo(data, 0x0C);

				this.Vertices.Add(new CollisionVertex(data)
				{
					X = (loop & 1) != 0 ? 1f : -1f,
					Y = (loop & 2) != 0 ? 1f : -1f,
					Z = (loop & 4) != 0 ? 1f : -1f,
				});

				// each corner is joined to the three corners one side away
				this._neighbours[loop * 3 + 0] = (ushort)(loop ^ 1);
				this._neighbours[loop * 3 + 1] = (ushort)(loop ^ 2);
				this._neighbours[loop * 3 + 2] = (ushort)(loop ^ 4);
			}

			this.SetNeighbours();
			this._loaded_shown_name = null;
		}

		/// <summary>
		/// Writes the volume: its header, vertex and neighbour chunks.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Assemble(BinaryWriter bw)
		{
			var header = (byte[])this._header.Clone();
			var name = this.KeptAsLoaded ? this._loaded_name : this.CollectionName;
			Array.Clear(header, HeaderName, MaxCNameLength + 1);
			var bytes = Encoding.ASCII.GetBytes(name);
			Array.Copy(bytes, 0, header, HeaderName, Math.Min(bytes.Length, MaxCNameLength));
			BitConverter.GetBytes(this.Vertices.Count).CopyTo(header, HeaderNumVertices);
			BitConverter.GetBytes(this.BinKey).CopyTo(header, HeaderKey);
			BitConverter.GetBytes((short)this._neighbours.Length).CopyTo(header, HeaderNumNeighbours);

			WriteAligned(bw, HeaderID, header);

			var vertices = new byte[this.Vertices.Count * CollisionVertex.BaseClassSize];
			for (int loop = 0; loop < this.Vertices.Count; ++loop)
			{
				this.Vertices[loop].ToBytes().CopyTo(vertices, loop * CollisionVertex.BaseClassSize);
			}

			WriteAligned(bw, VertexID, vertices);

			var neighbours = new byte[this._neighbours.Length * 2];
			Buffer.BlockCopy(this._neighbours, 0, neighbours, 0, neighbours.Length);
			WriteAligned(bw, NeighbourID, neighbours);
		}

		/// <summary>
		/// Reads a volume: its header, vertex and neighbour chunks, starting at the position of the reader.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		/// <param name="end">Where the chunk holding the volume ends.</param>
		/// <returns>True if a whole volume was read.</returns>
		public bool Disassemble(BinaryReader br, long end)
		{
			if (!ReadAligned(br, end, HeaderID, out var header) || header.Length < HeaderSize) return false;
			if (!ReadAligned(br, end, VertexID, out var vertices)) return false;
			if (!ReadAligned(br, end, NeighbourID, out var neighbours)) return false;

			var count = BitConverter.ToInt32(header, HeaderNumVertices);
			var links = BitConverter.ToInt16(header, HeaderNumNeighbours) & 0xFFFF;
			if (count < 0 || count * CollisionVertex.BaseClassSize != vertices.Length || links * 2 != neighbours.Length) return false;

			this._header = header.Take(HeaderSize).ToArray();
			this._neighbours = new ushort[links];
			Buffer.BlockCopy(neighbours, 0, this._neighbours, 0, neighbours.Length);

			this.Vertices = new List<CollisionVertex>(count);
			for (int loop = 0; loop < count; ++loop)
			{
				var data = new byte[CollisionVertex.BaseClassSize];
				Array.Copy(vertices, loop * CollisionVertex.BaseClassSize, data, 0, data.Length);
				this.Vertices.Add(new CollisionVertex(data));
			}

			this.SetNeighbours();

			var name = new StringBuilder();
			for (int loop = HeaderName; loop < HeaderName + MaxCNameLength + 1 && header[loop] != 0; ++loop)
			{
				name.Append((char)header[loop]);
			}

			this._loaded_name = name.ToString();
			this._loaded_key = BitConverter.ToUInt32(header, HeaderKey);
			this.SetNameWithoutCheck(this._loaded_name);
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
			this.SetNameWithoutCheck(name);
			this._loaded_shown_name = name;
		}

		/// <summary>
		/// Sets the name without checking it.
		/// </summary>
		/// <param name="name">Name to set.</param>
		protected abstract void SetNameWithoutCheck(string name);

		/// <summary>
		/// Copies everything of this volume to another one.
		/// </summary>
		/// <param name="other">Volume to copy to.</param>
		protected void CopyTo(CollisionVolume other)
		{
			other._header = (byte[])this._header.Clone();
			other._neighbours = (ushort[])this._neighbours.Clone();
			other.Vertices = this.Vertices.Select(_ => (CollisionVertex)_.PlainCopy()).ToList();
			other._loaded_shown_name = null;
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

			var header = new SerializationHeader(array.Length, this.GameINT, this.ManagerName);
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
			this.SetNameWithoutCheck(name);
			this._loaded_shown_name = null;
		}

		/// <summary>
		/// Returns CollectionName, BinKey and GameSTR of this <see cref="CollisionVolume"/> as a string value.
		/// </summary>
		public override string ToString() => $"Collection Name: {this.CollectionName} | BinKey: {this.BinKey:X8} | Game: {this.GameSTR}";

		private void SetNeighbours()
		{
			foreach (var vertex in this.Vertices)
			{
				var start = vertex.NeighbourStart;
				var count = vertex.NeighbourCount;
				if (start < 0 || count < 0 || start + count > this._neighbours.Length) { vertex.Neighbours = CollisionVertex.NoNeighbours; continue; }
				vertex.Neighbours = ValueList.ReadOnly(this._neighbours.Skip(start).Take(count));
			}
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

		private static bool ReadAligned(BinaryReader br, long end, uint id, out byte[] data)
		{
			data = null;
			if (br.BaseStream.Position + 8 > end) return false;
			if (br.ReadUInt32() != id) return false;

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
