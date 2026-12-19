using CoreExtensions.Conversions;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Enum;
using Nikki.Support.Shared.Parts.SolidParts;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text;



namespace Nikki.Support.Shared.Class
{
	/// <summary>
	/// <see cref="SolidBlock"/> is a solid list (GeometryPack, BCHUNK_SPEED_ESOLID_LIST_CHUNKS): the models of a file.
	/// It is read only: it shows the list's header and its solids, and the list stays in the file as it is.
	/// </summary>
	public abstract class SolidBlock : Collectable
	{
		#region Constants

		private const uint ListHeaderChunks = 0x80134001; // BCHUNK_SPEED_ESOLID_HEADER_CHUNKS
		private const uint ListHeader = 0x00134002;       // BCHUNK_SPEED_ESOLID_LIST_HEADER
		private const uint IndexTable = 0x00134004;       // where each solid is, and how big it is when packed and unpacked
		private const uint PackedBlock = 0x55441122;      // one block of a solid packed in blocks
		private const int PackedBlockHeaderSize = 0x18;
		private const uint SolidChunks = 0x80134010;      // BCHUNK_SPEED_ESOLID_CHUNKS
		private const uint Solid = 0x00134011;            // BCHUNK_SPEED_ESOLID
		private const uint TextureTable = 0x00134012;     // BCHUNK_SPEED_ESOLID_TEX_TABLE
		private const uint LightTable = 0x00134013;       // BCHUNK_SPEED_ESOLID_LIGHT_TABLE

		// eSolidListHeader, as stored in the file
		private const int HeaderVersion = 0x08;
		private const int HeaderNumSolids = 0x0C;
		private const int HeaderFilename = 0x10;
		private const int FilenameLength = 56;
		private const int HeaderGroupName = 0x48;
		private const int GroupNameLength = 32;

		#endregion

		#region Fields

		private string _collection_name;
		private byte[] _data;
		private int _headerOffset = -1;

		#endregion

		#region Layout

		/// <summary>
		/// Size of eSolidListHeader in the game.
		/// </summary>
		protected abstract int ListHeaderSize { get; }

		/// <summary>
		/// Where the name of a solid starts in eSolid.
		/// </summary>
		protected abstract int SolidNameOffset { get; }

		/// <summary>
		/// Where Volume is in eSolid, followed by Density; -1 when the game's eSolid has neither.
		/// </summary>
		protected virtual int SolidVolumeOffset => 0x98;

		/// <summary>
		/// Where the file name is in the list header, and how long it can be.
		/// </summary>
		protected virtual (int Offset, int Length) HeaderFilenameField => (HeaderFilename, FilenameLength);

		/// <summary>
		/// Where the group name is in the list header, and how long it can be; an offset of -1 when it has none.
		/// </summary>
		protected virtual (int Offset, int Length) HeaderGroupNameField => (HeaderGroupName, GroupNameLength);

		/// <summary>
		/// Where the version is in the list header; -1 when it has none.
		/// </summary>
		protected virtual int HeaderVersionOffset => HeaderVersion;

		/// <summary>
		/// Where the number of solids is in the list header; -1 when it has none, and the solids read are counted.
		/// </summary>
		protected virtual int HeaderNumSolidsOffset => HeaderNumSolids;

		/// <summary>
		/// The list as it was read, with its chunk header.
		/// </summary>
		protected byte[] Data => this._data;

		/// <summary>
		/// Where the data of the list header starts in <see cref="Data"/>; -1 if the list has no header.
		/// </summary>
		protected int HeaderOffset { get => this._headerOffset; set => this._headerOffset = value; }

		#endregion

		#region Properties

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
		/// Collection name of the variable: the file name stored in the list header. When a file has two lists with the
		/// same name, the second one has a number after it.
		/// </summary>
		[ReadOnly(true)]
		[Category("Main")]
		public override string CollectionName
		{
			get => this._collection_name;
			set => this._collection_name = value;
		}

		/// <summary>
		/// File name stored in the solid list header.
		/// </summary>
		[ReadOnly(true)]
		[Category("Primary")]
		public string Filename => this.ReadHeaderString(this.HeaderFilenameField.Offset, this.HeaderFilenameField.Length);

		/// <summary>
		/// Group name stored in the solid list header.
		/// </summary>
		[ReadOnly(true)]
		[Category("Primary")]
		public string GroupName => this.HeaderGroupNameField.Offset < 0 ? String.Empty
			: this.ReadHeaderString(this.HeaderGroupNameField.Offset, this.HeaderGroupNameField.Length);

		/// <summary>
		/// Version of the solid list.
		/// </summary>
		[ReadOnly(true)]
		[Category("Primary")]
		public int Version => this._headerOffset < 0 || this.HeaderVersionOffset < 0 ? 0
			: BitConverter.ToInt32(this._data, this._headerOffset + this.HeaderVersionOffset);

		/// <summary>
		/// Number of solids the list header states.
		/// </summary>
		[ReadOnly(true)]
		[Category("Primary")]
		public int NumberOfSolids => this.HeaderNumSolidsOffset < 0 ? this.Solids.Count : this._headerOffset < 0 ? 0
			: BitConverter.ToInt32(this._data, this._headerOffset + this.HeaderNumSolidsOffset);

		/// <summary>
		/// Size of the list in bytes, with its chunk header.
		/// </summary>
		[ReadOnly(true)]
		[Category("Primary")]
		public int DataSize => this._data?.Length ?? 0;

		/// <summary>
		/// Where the list starts in the file.
		/// </summary>
		[ReadOnly(true)]
		[Category("Primary")]
		[TypeConverter(typeof(HexConverter))]
		public long Offset { get; private set; }

		/// <summary>
		/// What could not be read of the list, if anything. The list is read only, so it stays in the file as it is.
		/// </summary>
		[ReadOnly(true)]
		[Category("Primary")]
		public string ReadError { get; private set; } = String.Empty;

		/// <summary>
		/// The solids of the list.
		/// </summary>
		[Category("Secondary")]
		[TypeConverter(typeof(ExpandableListConverter<SolidInfo>))]
		public List<SolidInfo> Solids { get; } = new List<SolidInfo>();

		#endregion

		#region Methods

		/// <summary>
		/// Writes the list as it was read.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Assemble(BinaryWriter bw) => bw.Write(this._data);

		/// <summary>
		/// Reads the list at the position of the reader.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public void Disassemble(BinaryReader br)
		{
			var offset = br.BaseStream.Position;
			br.BaseStream.Position += 4;
			var size = br.ReadInt32();
			br.BaseStream.Position = offset;

			var data = br.ReadBytes(size + 8);
			if (data.Length != size + 8) throw new EndOfStreamException("Solid list is cut off");

			this._data = data;
			this.Offset = offset;

			try
			{
				this.Parse();
			}
			catch (Exception e)
			{
				this.ReadError = $"The list could not be read: {e.Message}";
			}

			if (String.IsNullOrEmpty(this.ReadError))
			{
				if (this._headerOffset < 0) this.ReadError = "The list has no header";
				else if (this.Solids.Count != this.NumberOfSolids)
				{
					this.ReadError = $"{this.Solids.Count} of the {this.NumberOfSolids} solids the header states could be read";
				}
			}

			this._collection_name = this.Filename;
		}

		/// <summary>
		/// Casts all attributes from this object to another one.
		/// </summary>
		/// <param name="CName">CollectionName of the new created object.</param>
		/// <returns>Memory casted copy of the object.</returns>
		public override Collectable MemoryCast(string CName) => throw new NotSupportedException("Solid lists are read only");

		/// <summary>
		/// Returns CollectionName, number of solids and GameSTR of this <see cref="SolidBlock"/> as a string value.
		/// </summary>
		public override string ToString() => $"Collection Name: {this.CollectionName} | Solids: {this.Solids.Count} | Game: {this.GameSTR}";

		/// <summary>
		/// Finds the header and reads the information of every solid
		/// </summary>
		protected virtual void Parse()
		{
			this._headerOffset = -1;
			this.Solids.Clear();
			int indexStart = -1, indexEnd = -1;

			foreach (var (id, start, end) in Children(this._data, 8, this._data.Length))
			{
				if (id == ListHeaderChunks)
				{
					foreach (var (child, cstart, cend) in Children(this._data, start, end))
					{
						if (child == ListHeader && cend - cstart >= this.ListHeaderSize) this._headerOffset = cstart;
						else if (child == IndexTable) { indexStart = cstart; indexEnd = cend; }
					}
				}
				else if (id == SolidChunks)
				{
					var info = ReadSolid(this._data, start, end, this.Offset);
					if (info != null) this.Solids.Add(info);
				}
			}

			if (indexStart >= 0) this.ReadPackedSolids(indexStart, indexEnd);
		}

		// Solids stored packed (compressed) are not in the chunk tree: the index table says where each one is
		private void ReadPackedSolids(int start, int end)
		{
			var count = this.NumberOfSolids;
			if (count <= 0 || end - start < count * 16) return;
			var stride = (end - start) / count;

			for (int loop = 0; loop < count; ++loop)
			{
				var entry = start + loop * stride;
				var offset = BitConverter.ToInt32(this._data, entry + 0x04);
				var packed = BitConverter.ToInt32(this._data, entry + 0x08);
				var unpacked = BitConverter.ToInt32(this._data, entry + 0x0C);

				// the offset is from the start of the file; a list read from the start of its file has the same offsets
				var at = offset - (int)this.Offset;
				if (at < 0 || packed <= 0 || unpacked <= 0 || at + packed > this._data.Length) at = offset;
				if (at < 0 || packed <= 0 || unpacked <= 0 || at + packed > this._data.Length) continue;

				var data = this.Unpack(at, packed, unpacked);
				if (data == null) continue;

				foreach (var (id, cstart, cend) in Children(data, 0, data.Length))
				{
					if (id != SolidChunks) continue;
					var info = ReadSolid(data, cstart, cend, 0);
					if (info != null) this.Solids.Add(info);
				}
			}
		}

		// One solid: either a single compressed block, or blocks that each say where their output goes
		private byte[] Unpack(int at, int packed, int unpacked)
		{
			if (Footman.Decompressor.IsCompressed(this._data, at))
			{
				return Footman.Decompressor.Decompress(this._data, at, at + packed, null);
			}

			if (BitConverter.ToUInt32(this._data, at) != PackedBlock) return null;

			var result = new byte[unpacked];
			var end = at + packed;

			while (at + PackedBlockHeaderSize <= end && BitConverter.ToUInt32(this._data, at) == PackedBlock)
			{
				var size = BitConverter.ToInt32(this._data, at + 0x04);   // unpacked size of the block
				var total = BitConverter.ToInt32(this._data, at + 0x08);  // packed size of the block, with this header
				var output = BitConverter.ToInt32(this._data, at + 0x0C); // where the block goes in the solid
				if (total <= PackedBlockHeaderSize || at + total > end || output < 0 || output + size > unpacked) return null;

				var block = Footman.Decompressor.Decompress(this._data, at + PackedBlockHeaderSize, at + total, null);
				if (block == null || block.Length != size) return null;

				Array.Copy(block, 0, result, output, size);
				at += total;
			}

			return result;
		}

		private SolidInfo ReadSolid(byte[] data, int start, int end, long offset)
		{
			SolidInfo info = null;
			int textures = 0, lights = 0;

			foreach (var (id, cstart, cend) in Children(data, start, end))
			{
				if (id == Solid)
				{
					// the game puts the solid at 16 bytes aligned in memory, past the padding before it
					var at = AlignedData(cstart, offset);
					if (at + this.SolidNameOffset > cend) continue;

					info = new SolidInfo()
					{
						Version = data[at + 0x0C],
						Flags = BitConverter.ToUInt16(data, at + 0x0E),
						NameHash = BitConverter.ToUInt32(data, at + 0x10),
						NumPolys = BitConverter.ToInt16(data, at + 0x14),
						NumVerts = BitConverter.ToInt16(data, at + 0x16),
						NumBones = (sbyte)data[at + 0x18],
						NumPositionMarkers = (sbyte)data[at + 0x1B],
						AABBMinX = BitConverter.ToSingle(data, at + 0x20),
						AABBMinY = BitConverter.ToSingle(data, at + 0x24),
						AABBMinZ = BitConverter.ToSingle(data, at + 0x28),
						AABBMaxX = BitConverter.ToSingle(data, at + 0x30),
						AABBMaxY = BitConverter.ToSingle(data, at + 0x34),
						AABBMaxZ = BitConverter.ToSingle(data, at + 0x38),
						Name = ReadString(data, at + this.SolidNameOffset, cend - (at + this.SolidNameOffset)),
					};

					// the file keeps a short name field; a longer name is cut off, so a known name of the hash is shown
					if (info.Name.BinHash() != info.NameHash)
					{
						var known = info.NameHash.BinString(LookupReturn.EMPTY);
						if (!String.IsNullOrEmpty(known)) info.Name = known;
					}

					if (this.SolidVolumeOffset >= 0)
					{
						info.Volume = BitConverter.ToSingle(data, at + this.SolidVolumeOffset);
						info.Density = BitConverter.ToSingle(data, at + this.SolidVolumeOffset + 4);
					}

					textures = data[at + 0x19];
					lights = data[at + 0x1A];
				}
				else if (info != null && id == TextureTable)
				{
					info.Textures = KeyList(data, cstart, cend, textures);
				}
				else if (info != null && id == LightTable)
				{
					info.LightMaterials = KeyList(data, cstart, cend, lights);
				}
			}

			return info;
		}

		/// <summary>
		/// Where the game puts the data of a chunk whose data starts at the index given: 16 bytes aligned in memory
		/// </summary>
		protected static int AlignedData(int data, long offset)
		{
			var absolute = offset + data;
			return (int)(((absolute + 15) & ~15L) - offset);
		}

		private string ReadHeaderString(int offset, int length)
		{
			return this._headerOffset < 0 ? String.Empty : ReadString(this._data, this._headerOffset + offset, length);
		}

		/// <summary>
		/// The ASCII text at an offset, up to its first 0 or the length given
		/// </summary>
		protected static string ReadString(byte[] data, int offset, int length)
		{
			int end = offset;
			int max = Math.Min(data.Length, offset + Math.Max(length, 0));
			while (end < max && data[end] != 0) ++end;
			return Encoding.ASCII.GetString(data, offset, end - offset);
		}

		/// <summary>
		/// The keys of a table of the number of entries given, each starting with its key
		/// </summary>
		protected static ValueList KeyList(byte[] data, int start, int end, int count)
		{
			if (count <= 0 || end <= start) return SolidInfo.NoNames;
			var stride = (end - start) / count;
			if (stride < 4) return SolidInfo.NoNames;

			var keys = new uint[count];
			for (int loop = 0; loop < count; ++loop) keys[loop] = BitConverter.ToUInt32(data, start + loop * stride);
			return ValueList.ReadOnlyHashes(keys);
		}

		/// <summary>
		/// Child chunks inside a nested chunk: their ID, and where their data starts and ends
		/// </summary>
		protected static IEnumerable<(uint ID, int Start, int End)> Children(byte[] data, int start, int end)
		{
			var at = start;

			while (at + 8 <= end)
			{
				var id = BitConverter.ToUInt32(data, at);
				var size = BitConverter.ToInt32(data, at + 4);
				if (size < 0 || at + 8 + size > end) yield break;
				yield return (id, at + 8, at + 8 + size);
				at += 8 + size;
			}
		}

		#endregion
	}
}
