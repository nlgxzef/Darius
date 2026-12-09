using CoreExtensions.IO;
using CoreExtensions.Management;
using Nikki.Core;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Support.World.Framework;
using Nikki.Support.Shared.Parts.TPKParts;
using Nikki.Utils;
using Nikki.Utils.EA;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;



namespace Nikki.Support.World.Class
{
	/// <summary>
	/// <see cref="TPKBlock"/> is a collection of <see cref="Texture"/>. NFS World's packs are version 9. A pack is kept
	/// either as it is (as in GlobalB) or with each texture compressed in parts (as in the texture files), which saving
	/// keeps: the parts are the blocks of a file compressed in place, with a slot of 0x24 bytes for each texture.
	/// </summary>
	public class TPKBlock : Shared.Class.TPKBlock
	{
		#region Fields

		private const uint DataPart0 = 0x33330001;
		private const int SlotSize = 0x24;

		private string _collection_name;
		private string _filename;
		private string _readName;
		private uint _readHash;
		private List<TexturePage> _texturePages;
		private List<Shared.Class.Texture> _textures;
		private const long max = 0x7FFFFFFF;

		// parts of the data block the game does not need Nikki to know, kept as they were read
		private byte[] _dataPart0 = new byte[4];
		private byte[] _dataPart1 = new byte[0x50];

		// what follows the sizes in the slot of each compressed texture, by key
		private readonly Dictionary<uint, byte[]> _slotExtras = new Dictionary<uint, byte[]>();

		#endregion

		#region Properties

		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override GameINT GameINT => GameINT.World;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override string GameSTR => GameINT.World.ToString();

		/// <summary>
		/// Manager to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public TPKBlockManager Manager { get; set; }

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
		/// Version of this <see cref="TPKBlock"/>.
		/// </summary>
		[Browsable(false)]
		public override TPKVersion Version => TPKVersion.Undercover;

		/// <summary>
		/// Filename stated in this <see cref="TPKBlock"/>: the pack's xml as NFS World's tools named it.
		/// </summary>
		[Browsable(false)]
		public override string Filename => this._filename ?? $"{this.CollectionName}.xml";

		/// <summary>
		/// Hash NFS World keeps with the filename, which is the BinKey of the CollectionName; the name is cut to 27
		/// characters, so the hash of a pack whose name is unchanged is kept as it was read.
		/// </summary>
		[Browsable(false)]
		public override uint FilenameHash => this._readHash != 0 && this._collection_name == this._readName
			? this._readHash : this.CollectionName.BinHash();

		/// <summary>
		/// Represents all <see cref="TexturePage"/> of this <see cref="TPKBlock"/>.
		/// </summary>
		[Category("Primary")]
		public override List<TexturePage> TexturePages => this._texturePages;

		/// <summary>
		/// List of <see cref="Texture"/> in this <see cref="TPKBlock"/>.
		/// </summary>
		[Browsable(false)]
		public override List<Shared.Class.Texture> Textures => this._textures;

		/// <summary>
		/// Number of <see cref="Texture"/> in this <see cref="TPKBlock"/>.
		/// </summary>
		[Category("Primary")]
		public override int TextureCount => this.Textures.Count;

		/// <summary>
		/// Size of the header and format record at the end of the data of a compressed texture.
		/// </summary>
		protected override int CompTexHeaderSize => Texture.CompressedHeaderSize;

		#endregion

		#region Main

		/// <summary>
		/// Initializes new instance of <see cref="TPKBlock"/>.
		/// </summary>
		public TPKBlock() : base()
		{
			this._texturePages = new List<TexturePage>();
			this._textures = new List<Shared.Class.Texture>();
			this.CompressionType = TPKCompressionType.CompressedByParts;
		}

		/// <summary>
		/// Initializes new instance of <see cref="TPKBlock"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="TPKBlockManager"/> to which this instance belongs to.</param>
		public TPKBlock(string CName, TPKBlockManager manager) : this()
		{
			this.Manager = manager;
			this.CollectionName = CName;
			CName.BinHash();
		}

		/// <summary>
		/// Initializes new instance of <see cref="TPKBlock"/>.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		/// <param name="manager"><see cref="TPKBlockManager"/> to which this instance belongs to.</param>
		public TPKBlock(BinaryReader br, TPKBlockManager manager) : this()
		{
			this.Manager = manager;
			this.Disassemble(br);
		}

		#endregion

		#region Internal Methods

		/// <summary>
		/// Casts all attributes from this object to another one: its textures, texture pages and animations.
		/// </summary>
		/// <param name="CName">CollectionName of the new created object.</param>
		/// <returns>Memory casted copy of the object.</returns>
		public override Nikki.Reflection.Abstract.Collectable MemoryCast(string CName)
		{
			var result = new TPKBlock(CName, this.Manager);
			base.MemoryCast(this, result);

			// Data NFS World keeps as it was read; the filename and its hash follow the new name
			result._dataPart0 = (byte[])this._dataPart0.Clone();
			result._dataPart1 = (byte[])this._dataPart1.Clone();
			foreach (var pair in this._slotExtras) result._slotExtras[pair.Key] = (byte[])pair.Value.Clone();

			foreach (var slot in this.Animations)
			{

				var anim = (AnimSlot)slot.PlainCopy();
				anim.BinKey = slot.BinKey; // can differ from the hash of the name, when the name was cut short in the file
				result.Animations.Add(anim);

			}

			foreach (var page in this.TexturePages) result.TexturePages.Add((TexturePage)page.PlainCopy());

			foreach (Texture texture in this.Textures)
			{

				var copy = (Texture)texture.MemoryCast(texture.CollectionName);
				copy.TPK = result;
				result.Textures.Add(copy);

			}

			return result;
		}

		/// <summary>
		/// Assembles <see cref="TPKBlock"/> into a byte array.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write <see cref="TPKBlock"/> with.</param>
		public override void Assemble(BinaryWriter bw)
		{
			this.SortTexturesByType(false);

			if (this.CompressionType == TPKCompressionType.RawDecompressed) this.AssembleDecompressed(bw);
			else this.AssembleCompressed(bw);
		}

		private void AssembleDecompressed(BinaryWriter bw)
		{
			bw.WriteEnum(BinBlockID.TPKBlocks);
			bw.Write(-1);
			var position_0 = bw.BaseStream.Position;
			bw.Write((int)0);
			bw.Write(0x30);
			bw.WriteBytes(0, 0x30);

			bw.WriteEnum(BinBlockID.TPK_InfoBlock);
			bw.Write(-1);
			var position_1 = bw.BaseStream.Position;
			this.Get1Part1(bw);
			this.Get1Part2(bw);
			this.Get1Part4(bw);
			this.Get1Part5(bw);
			this.Get1PartAnim(bw);
			this.EndBlock(bw, position_1);

			bw.Write(Comp.GetPaddingArray((int)bw.BaseStream.Position, 0x80));

			bw.WriteEnum(BinBlockID.TPK_DataBlock);
			bw.Write(-1);
			var position_2 = bw.BaseStream.Position;
			this.Get2Part1(bw);
			this.Get2DecodedPart2World(bw);
			this.EndBlock(bw, position_2);

			this.EndBlock(bw, position_0);
		}

		private void AssembleCompressed(BinaryWriter bw)
		{
			var start = (int)bw.BaseStream.Position;

			bw.WriteEnum(BinBlockID.TPKBlocks);
			bw.Write(-1);
			var position_0 = bw.BaseStream.Position;
			bw.Write((int)0);
			bw.Write(0x30);
			bw.WriteBytes(0, 0x30);

			bw.WriteEnum(BinBlockID.TPK_InfoBlock);
			bw.Write(-1);
			var position_1 = bw.BaseStream.Position;
			this.Get1Part1(bw);
			this.Get1Part2(bw);

			// the slots are written once the data is
			var position_3 = bw.BaseStream.Position;
			bw.WriteBytes(0, 8 + this.Textures.Count * SlotSize);
			this.Get1PartAnim(bw);
			this.EndBlock(bw, position_1);

			bw.Write(Comp.GetPaddingArray((int)bw.BaseStream.Position, 0x80));

			bw.WriteEnum(BinBlockID.TPK_DataBlock);
			bw.Write(-1);
			var position_2 = bw.BaseStream.Position;
			this.Get2Part1(bw);
			var offslots = this.GetCompressedByParts(bw, start);
			this.EndBlock(bw, position_2);

			var end = bw.BaseStream.Position;
			bw.BaseStream.Position = position_3;
			this.Get1Part3(bw, offslots);
			bw.BaseStream.Position = end;

			this.EndBlock(bw, position_0);
		}

		// writes the size of the block whose data starts at position, and goes to its end
		private void EndBlock(BinaryWriter bw, long position)
		{
			var end = bw.BaseStream.Position;
			bw.BaseStream.Position = position - 4;
			bw.Write((int)(end - position));
			bw.BaseStream.Position = end;
		}

		/// <summary>
		/// Disassembles tpk block array into separate properties.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public override void Disassemble(BinaryReader br)
		{
			var Start = br.BaseStream.Position;
			br.ReadUInt32();
			int size = br.ReadInt32();
			var Final = br.BaseStream.Position + size;

			var PartOffsets = this.FindOffsets(br);

			br.BaseStream.Position = PartOffsets[1];
			var TextureCount = this.GetTextureCount(br);

			br.BaseStream.Position = PartOffsets[0];
			this.GetHeaderInfo(br);

			br.BaseStream.Position = PartOffsets[3];
			var texture_list = this.GetTextureHeaders(br, TextureCount);

			br.BaseStream.Position = PartOffsets[2];
			var offslot_list = this.GetOffsetSlots(br).ToList();

			if (PartOffsets[5] != max)
			{

				br.BaseStream.Position = PartOffsets[5];
				this._dataPart1 = br.ReadBytes(br.ReadInt32());

			}

			if (PartOffsets[7] != max)
			{

				br.BaseStream.Position = PartOffsets[7];
				this._dataPart0 = br.ReadBytes(br.ReadInt32());

			}

			if (PartOffsets[2] != max)
			{

				br.BaseStream.Position = Start;
				this.ParseCompTextures(br, offslot_list);

				// the data of the textures was in an order of its own
				var order = offslot_list.OrderBy(_ => _.AbsoluteOffset).Select(_ => _.Key).ToList();

				foreach (Texture texture in this.Textures)
				{

					texture.TPK = this;
					texture.DataOrder = order.IndexOf(texture.BinKey);

				}

			}
			else
			{

				this.CompressionType = TPKCompressionType.RawDecompressed;

				for (int a1 = 0; a1 < TextureCount; ++a1)
				{

					br.BaseStream.Position = texture_list[a1];
					var tex = new Texture(br, this);
					this.Textures.Add(tex);

				}

				if (PartOffsets[4] != max)
				{

					br.BaseStream.Position = PartOffsets[4] + 4;
					foreach (Texture tex in this.Textures) tex.DisassembleFormat(br);

				}

				br.BaseStream.Position = PartOffsets[6];
				var dataEnd = PartOffsets[6] + 4 + br.ReadInt32();

				for (int a1 = 0; a1 < TextureCount; ++a1)
				{

					var texture = (Texture)this.Textures[a1];
					br.BaseStream.Position = PartOffsets[6] + 0x7C;
					texture.ReadData(br, false);

					// the last texture is not always padded: keep only what was in the block
					var room = dataEnd - (PartOffsets[6] + 0x7C + texture.Offset + texture.Size);
					if (texture.DataPadding != null && texture.DataPadding.Length > room)
					{

						texture.DataPadding = texture.DataPadding.Take((int)Math.Max(0, room)).ToArray();

					}

				}

			}

			if (PartOffsets[8] != max)
			{

				br.BaseStream.Position = PartOffsets[8];
				this.GetAnimations(br);

			}

			br.BaseStream.Position = Final;
		}

		/// <summary>
		/// Adds <see cref="Texture"/> to the <see cref="TPKBlock"/> data.
		/// </summary>
		/// <param name="CName">Collection Name of the new <see cref="Texture"/>.</param>
		/// <param name="filename">Path of the texture to be imported.</param>
		public override void AddTexture(string CName, string filename)
		{
			if (string.IsNullOrWhiteSpace(CName))
			{

				throw new ArgumentNullException($"Collection Name cannot be empty or whitespace");

			}

			if (this.FindTexture(CName.BinHash(), KeyType.BINKEY) != null)
			{

				throw new Exception($"Texture named {CName} already exists");

			}

			if (!Comp.IsDDSTexture(filename, out string error))
			{

				throw new ArgumentException(error);

			}

			var texture = new Texture(CName, filename, this);
			this.Textures.Add(texture);
		}

		/// <summary>
		/// Clones <see cref="Texture"/> specified in the <see cref="TPKBlock"/> data.
		/// </summary>
		/// <param name="newname">Collection Name of the new <see cref="Texture"/>.</param>
		/// <param name="key">Key of the Collection Name of the <see cref="Texture"/> to clone.</param>
		/// <param name="type">Type of the key passed.</param>
		public override void CloneTexture(string newname, uint key, KeyType type)
		{
			if (string.IsNullOrWhiteSpace(newname))
			{

				throw new ArgumentNullException($"Collection Name cannot be empty or whitespace");

			}

			if (this.FindTexture(newname.BinHash(), type) != null)
			{

				throw new Exception($"Texture named {newname} already exists");

			}

			var copyfrom = (Texture)this.FindTexture(key, type);

			if (copyfrom == null)
			{

				throw new Exception($"Texture with key 0x{key:X8} does not exist");

			}

			var texture = (Texture)copyfrom.MemoryCast(newname);
			this.Textures.Add(texture);
		}

		/// <summary>
		/// Returns CollectionName, BinKey and GameSTR of this <see cref="TPKBlock"/>
		/// as a string value.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString()
		{
			return $"Collection Name: {this.CollectionName} | " +
				   $"BinKey: {this.BinKey:X8} | Game: {this.GameSTR}";
		}

		#endregion

		#region Reading Methods

		/// <summary>
		/// Finds offsets of all partials and its parts in the <see cref="TPKBlock"/>: 0 to 4 the parts of the info block,
		/// 5 to 7 the first and second part of the data block and the part before them, 8 the animations.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read <see cref="TPKBlock"/> with.</param>
		/// <returns>Array of all offsets.</returns>
		protected override long[] FindOffsets(BinaryReader br)
		{
			var offsets = new long[9] { max, max, max, max, max, max, max, max, max };
			var ReaderID = BinBlockID.Padding;
			int InfoBlockSize = 0;
			int DataBlockSize = 0;

			while (ReaderID != BinBlockID.TPK_InfoBlock)
			{

				ReaderID = br.ReadEnum<BinBlockID>();
				InfoBlockSize = br.ReadInt32();
				if (ReaderID != BinBlockID.TPK_InfoBlock) br.BaseStream.Position += InfoBlockSize;

			}

			var ReaderOffset = br.BaseStream.Position;

			while (br.BaseStream.Position < ReaderOffset + InfoBlockSize)
			{

				ReaderID = br.ReadEnum<BinBlockID>();

				switch (ReaderID)
				{
					case BinBlockID.TPK_InfoPart1: offsets[0] = br.BaseStream.Position; break;
					case BinBlockID.TPK_InfoPart2: offsets[1] = br.BaseStream.Position; break;
					case BinBlockID.TPK_InfoPart3: offsets[2] = br.BaseStream.Position; break;
					case BinBlockID.TPK_InfoPart4: offsets[3] = br.BaseStream.Position; break;
					case BinBlockID.TPK_InfoPart5: offsets[4] = br.BaseStream.Position; break;
					case BinBlockID.TPK_BinData: offsets[8] = br.BaseStream.Position; break;
				}

				var skip = br.ReadInt32();
				br.BaseStream.Position += skip;

			}

			while (ReaderID != BinBlockID.TPK_DataBlock)
			{

				ReaderID = br.ReadEnum<BinBlockID>();
				DataBlockSize = br.ReadInt32();
				if (ReaderID != BinBlockID.TPK_DataBlock) br.BaseStream.Position += DataBlockSize;

			}

			ReaderOffset = br.BaseStream.Position;

			while (br.BaseStream.Position < ReaderOffset + DataBlockSize)
			{

				var id = br.ReadUInt32();

				switch (id)
				{
					case (uint)BinBlockID.TPK_DataPart1: offsets[5] = br.BaseStream.Position; break;
					case (uint)BinBlockID.TPK_DataPart2: offsets[6] = br.BaseStream.Position; break;
					case DataPart0: offsets[7] = br.BaseStream.Position; break;
				}

				var skip = br.ReadInt32();
				br.BaseStream.Position += skip;

			}

			return offsets;
		}

		/// <summary>
		/// Gets amount of textures in the <see cref="TPKBlock"/>.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read <see cref="TPKBlock"/> with.</param>
		/// <returns>Number of textures in the tpk block.</returns>
		protected override int GetTextureCount(BinaryReader br)
		{
			if (br.BaseStream.Position == max) return 0;
			return br.ReadInt32() / 8;
		}

		/// <summary>
		/// Gets <see cref="TPKBlock"/> header information.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read <see cref="TPKBlock"/> with.</param>
		protected override void GetHeaderInfo(BinaryReader br)
		{
			if (br.BaseStream.Position == max) return;
			if (br.ReadInt32() != 0x7C) return;

			br.BaseStream.Position += 4; // version

			var cname = br.ReadNullTermUTF8(0x1C);
			this._filename = br.ReadNullTermUTF8(0x40);

			this._collection_name = this.Manager is null || !this.Manager.Contains(cname)
				? cname : $"TPK{this.Manager.Count}";

			this._readName = this._collection_name;
			this._readHash = br.ReadUInt32();
			br.BaseStream.Position += 0x18;
		}

		/// <summary>
		/// Gets list of offset slots of the textures in the <see cref="TPKBlock"/>: the key, the place and sizes of the
		/// data, then 0x14 bytes kept as they are, of which the second byte after the header size tells the compression.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read <see cref="TPKBlock"/> with.</param>
		protected override IEnumerable<OffSlot> GetOffsetSlots(BinaryReader br)
		{
			if (br.BaseStream.Position == max) yield break;

			int ReaderSize = br.ReadInt32();
			var ReaderOffset = br.BaseStream.Position;

			while (br.BaseStream.Position + SlotSize <= ReaderOffset + ReaderSize)
			{

				var slot = new OffSlot
				{
					Key = br.ReadUInt32(),
					AbsoluteOffset = br.ReadInt32(),
					EncodedSize = br.ReadInt32(),
					DecodedSize = br.ReadInt32(),
				};

				var extras = br.ReadBytes(SlotSize - 0x10);
				this._slotExtras[slot.Key] = extras;

				// textures compressed in parts, as all of NFS World's are, have the second bit set
				slot.Flags = (byte)((extras[5] & 2) != 0 ? 2 : extras[5]);
				yield return slot;

			}
		}

		/// <summary>
		/// Gets list of offsets of the texture headers in the <see cref="TPKBlock"/>.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read <see cref="TPKBlock"/> with.</param>
		/// <param name="count">Number of textures to read.</param>
		/// <returns>Array of offsets of texture headers.</returns>
		protected override long[] GetTextureHeaders(BinaryReader br, int count)
		{
			if (br.BaseStream.Position == max) return null;

			int ReaderSize = br.ReadInt32();
			var ReaderOffset = br.BaseStream.Position;
			var result = new long[count];

			int len = 0;

			while (len < count && br.BaseStream.Position < ReaderOffset + ReaderSize)
			{

				result[len++] = br.BaseStream.Position;
				br.BaseStream.Position += Texture.HeaderSize;
				byte size = br.ReadByte();
				br.BaseStream.Position += size;

			}

			return result;
		}

		/// <summary>
		/// Gets list of compressions of the textures in the tpk block array.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read <see cref="TPKBlock"/> with.</param>
		protected override IEnumerable<CompSlot> GetCompressionList(BinaryReader br) =>
			throw new NotImplementedException();

		/// <summary>
		/// Creates new texture header from the end of the data of a compressed texture.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		/// <returns>A <see cref="Texture"/> got from read data.</returns>
		protected override Shared.Class.Texture CreateNewTexture(BinaryReader br)
		{
			var start = br.BaseStream.Position;
			var texture = new Texture(br, this);
			br.BaseStream.Position = start + Texture.CompressedHeaderSize - Texture.FormatSize;
			texture.DisassembleFormat(br);
			return texture;
		}

		#endregion

		#region Writing Methods

		/// <summary>
		/// Assembles partial 1 part1 of the tpk block.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		protected override void Get1Part1(BinaryWriter bw)
		{
			bw.WriteEnum(BinBlockID.TPK_InfoPart1);
			bw.Write(0x7C);
			bw.WriteEnum(this.Version);
			bw.WriteNullTermUTF8(this._collection_name, 0x1C);
			bw.WriteNullTermUTF8(this.Filename, 0x40);
			bw.Write(this.FilenameHash);
			bw.WriteBytes(0, 0x18);
		}

		/// <summary>
		/// Assembles partial 1 part2 of the tpk block.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		protected override void Get1Part2(BinaryWriter bw)
		{
			bw.WriteEnum(BinBlockID.TPK_InfoPart2);
			bw.Write(this.Textures.Count * 8);

			foreach (var texture in this.Textures)
			{

				bw.Write(texture.BinKey);
				bw.Write((int)0);

			}
		}

		/// <summary>
		/// Assembles partial 1 part3 of the tpk block: the slots of the compressed textures, in the order of their keys.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		/// <param name="offslots">List of <see cref="OffSlot"/> to write.</param>
		private void Get1Part3(BinaryWriter bw, List<OffSlot> offslots)
		{
			bw.WriteEnum(BinBlockID.TPK_InfoPart3);
			bw.Write(offslots.Count * SlotSize);

			foreach (var offslot in offslots.OrderBy(_ => _.Key))
			{

				bw.Write(offslot.Key);
				bw.Write(offslot.AbsoluteOffset);
				bw.Write(offslot.EncodedSize);
				bw.Write(offslot.DecodedSize);

				if (!this._slotExtras.TryGetValue(offslot.Key, out var extras))
				{

					// as NFS World's own textures have it: the size of the header, then the compression in parts
					extras = new byte[SlotSize - 0x10];
					BitConverter.GetBytes(Texture.CompressedHeaderSize).CopyTo(extras, 0);
					extras[5] = 6;

				}

				bw.Write(extras);

			}
		}

		/// <summary>
		/// Assembles partial 1 part4 of the tpk block.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		protected override void Get1Part4(BinaryWriter bw)
		{
			using var ms = new MemoryStream();
			using var writer = new BinaryWriter(ms);

			int length = 0;

			foreach (var tex in this.Textures)
			{

				tex.Offset = length;
				tex.Assemble(writer);
				length += tex.Size;
				var pad = 0x80 - length % 0x80;
				if (pad != 0x80) length += pad;

			}

			var data = ms.ToArray();
			bw.WriteEnum(BinBlockID.TPK_InfoPart4);
			bw.Write(data.Length);
			bw.Write(data);
		}

		/// <summary>
		/// Assembles partial 1 part5 of the tpk block.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		protected override void Get1Part5(BinaryWriter bw)
		{
			bw.WriteEnum(BinBlockID.TPK_InfoPart5);
			bw.Write(this.Textures.Count * Texture.FormatSize);
			foreach (Texture texture in this.Textures) texture.AssembleFormat(bw);
		}

		/// <summary>
		/// Assembles partial 2 part1 of the tpk block, and the part before it, as they were read.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		protected override void Get2Part1(BinaryWriter bw)
		{
			bw.Write(DataPart0);
			bw.Write(this._dataPart0.Length);
			bw.Write(this._dataPart0);

			var part1 = (byte[])this._dataPart1.Clone();
			if (part1.Length >= 0x10)
			{

				BitConverter.GetBytes(2).CopyTo(part1, 8);
				BitConverter.GetBytes(this.FilenameHash).CopyTo(part1, 0x0C);

			}

			bw.WriteEnum(BinBlockID.TPK_DataPart1);
			bw.Write(part1.Length);
			bw.Write(part1);

			bw.Write(Comp.GetPaddingArray((int)bw.BaseStream.Position, 0x80));
		}

		// the data of the textures in the order of their keys, each padded to 0x80 as it was
		private void Get2DecodedPart2World(BinaryWriter bw)
		{
			bw.WriteEnum(BinBlockID.TPK_DataPart2);
			bw.Write(-1);
			var position = bw.BaseStream.Position;

			for (int loop = 0; loop < 30; ++loop) bw.Write(0x11111111);

			foreach (Texture texture in this.Textures)
			{

				bw.Write(texture.Data);
				int padding = (0x80 - texture.Size % 0x80) % 0x80;
				var kept = texture.DataPadding;

				// what was read, which the last texture may not have, else zeros
				if (kept != null && kept.Length <= padding && texture == this.Textures[^1]) bw.Write(kept);
				else if (kept != null && kept.Length == padding) bw.Write(kept);
				else bw.WriteBytes(0, padding);

			}

			this.EndBlock(bw, position);
		}

		/// <summary>
		/// Compresses the data of every texture in parts of 0x8000 bytes, as NFS World's texture files have it: the parts
		/// after the first, the last of them ending with the header, then the first part. The data is padded to 0x80 before
		/// the header.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		/// <param name="thisOffset">Offset of this <see cref="TPKBlock"/> in the buffer.</param>
		/// <returns><see cref="List{T}"/> of <see cref="OffSlot"/> from textures written.</returns>
		protected override List<OffSlot> GetCompressedByParts(BinaryWriter bw, int thisOffset)
		{
			var result = new List<OffSlot>(this.Textures.Count);

			bw.WriteEnum(BinBlockID.TPK_DataPart2);
			bw.Write(0xFFFFFFFF);
			var start = bw.BaseStream.Position;

			for (int loop = 0; loop < 30; ++loop) bw.Write(0x11111111);

			const int headerSize = 0x18;
			const int maxBlockSize = 0x8000;
			int totalTexSize = 0;

			// the data keeps the order it had; new textures go last, by key
			var ordered = this.Textures.Cast<Texture>().Select((t, i) => (t, i))
				.OrderBy(_ => _.t.DataOrder).ThenBy(_ => _.i).Select(_ => _.t).ToList();

			foreach (var texture in ordered)
			{

				var textureData = texture.Data;
				int texOffset = 0;
				var numParts = textureData.Length / maxBlockSize + 1;
				var magiclist = new List<MagicHeader>(numParts);

				for (int loop = 0; loop < numParts; ++loop)
				{

					var magic = new MagicHeader();

					if (loop == numParts - 1)
					{

						var difference = textureData.Length - texOffset;
						var padded = (difference + 0x7F) & ~0x7F;
						var head = new byte[padded + this.CompTexHeaderSize];
						if (difference != 0) Array.Copy(textureData, texOffset, head, 0, difference);
						texOffset = textureData.Length;

						using (var strMemory = new MemoryStream(head))
						using (var strWriter = new BinaryWriter(strMemory))
						{

							strWriter.BaseStream.Position = padded;
							this.WriteDownTexture(texture, strWriter, totalTexSize);

						}

						totalTexSize += (textureData.Length + 0x7F) & ~0x7F;

						magic.Data = Interop.Compress(head, LZCompressionType.JDLZ);
						magic.DecodedSize = head.Length;

					}
					else
					{

						magic.Data = Interop.Compress(textureData, texOffset, maxBlockSize, LZCompressionType.JDLZ);
						texOffset += maxBlockSize;
						magic.DecodedSize = maxBlockSize;

					}

					magiclist.Add(magic);

				}

				var offslot = new OffSlot()
				{
					Key = texture.BinKey,
					AbsoluteOffset = (int)(bw.BaseStream.Position - thisOffset),
					Flags = 2,
				};

				int decodeOffset = magiclist[0].DecodedSize;
				int encodeOffset = 0;

				for (int loop = 1; loop < magiclist.Count; ++loop)
				{

					var magic = magiclist[loop];
					var size = (magic.Length + headerSize + 3) & ~3;

					magic.DecodedDataPosition = decodeOffset;
					decodeOffset += magic.DecodedSize;
					offslot.DecodedSize += magic.DecodedSize;

					magic.EncodedSize = size;
					magic.EncodedDataPosition = encodeOffset;
					encodeOffset += size;
					offslot.EncodedSize += size;

					magic.Write(bw);

				}

				{

					var magic = magiclist[0];
					var size = (magic.Length + headerSize + 3) & ~3;

					offslot.DecodedSize += magic.DecodedSize;
					magic.EncodedSize = size;
					magic.EncodedDataPosition = encodeOffset;
					offslot.EncodedSize += size;

					magic.Write(bw);

				}

				bw.FillBuffer(0x40);
				result.Add(offslot);

			}

			var final = bw.BaseStream.Position;
			bw.BaseStream.Position = start - 4;
			bw.Write((int)(final - start));
			bw.BaseStream.Position = final;

			return result;
		}

		/// <summary>
		/// Writes down a <see cref="Texture"/> header and format record after its data.
		/// </summary>
		/// <param name="texture"><see cref="Texture"/> to write down.</param>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		/// <param name="totalTexSize">Total texture size written to a buffer.</param>
		protected override void WriteDownTexture(Shared.Class.Texture texture, BinaryWriter bw, int totalTexSize)
		{
			texture.Offset = totalTexSize;
			((Texture)texture).AssembleCompressed(bw);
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

			var start = bw.BaseStream.Position;
			bw.WriteBytes(0, SerializationHeader.ThisSize + 4);

			using (var ms = new MemoryStream(0x8000))
			using (var writer = new BinaryWriter(ms))
			{

				writer.WriteNullTermUTF8(this._collection_name);
				writer.WriteEnum(this.CompressionType);
				writer.Write(this.Animations.Count);
				writer.Write(this.TexturePages.Count);
				writer.Write(this.Textures.Count);

				foreach (var anim in this.Animations)
				{

					writer.WriteNullTermUTF8(anim.Name);
					writer.Write(anim.BinKey);
					writer.Write(anim.FramesPerSecond);
					writer.Write(anim.TimeBase);
					writer.Write((byte)anim.FrameTextures.Count);
					foreach (var frame in anim.FrameTextures) writer.WriteNullTermUTF8(frame.Name);

				}

				foreach (var page in this.TexturePages)
				{

					writer.WriteNullTermUTF8(page.TextureName);
					writer.Write(page.U0);
					writer.Write(page.V0);
					writer.Write(page.U1);
					writer.Write(page.V1);
					writer.Write(page.Flags);

				}

				writer.WriteBytes(0, 0x40);

				array = ms.ToArray();
				array = Interop.Compress(array, LZCompressionType.RAWW);
				bw.Write(array.Length);
				bw.Write(array);

			}

			foreach (var texture in this.Textures) texture.Serialize(bw);

			var end = bw.BaseStream.Position;
			bw.BaseStream.Position = start;
			var size = (int)(end - start) - SerializationHeader.ThisSize - 4;
			var header = new SerializationHeader(size, this.GameINT, this.Manager.Name);
			header.Write(bw);
			bw.Write(size);
			bw.BaseStream.Position = end;
		}

		/// <summary>
		/// Deserializes byte array into an instance by loading data from the file provided.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public override void Deserialize(BinaryReader br)
		{
			br.BaseStream.Position += 4;
			int size = br.ReadInt32();
			var array = br.ReadBytes(size);

			array = Interop.Decompress(array);

			using var ms = new MemoryStream(array);
			using var reader = new BinaryReader(ms);

			this._collection_name = reader.ReadNullTermUTF8();
			this.CompressionType = reader.ReadEnum<TPKCompressionType>();
			int animcount = reader.ReadInt32();
			int pageCount = reader.ReadInt32();
			int textcount = reader.ReadInt32();

			for (int loop = 0; loop < animcount; ++loop)
			{

				var anim = new AnimSlot()
				{
					Name = reader.ReadNullTermUTF8(),
					BinKey = reader.ReadUInt32(),
					FramesPerSecond = reader.ReadByte(),
					TimeBase = reader.ReadByte(),
				};

				var count = reader.ReadByte();
				for (int i = 0; i < count; ++i) anim.FrameTextures.Add(new FrameEntry() { Name = reader.ReadNullTermUTF8() });
				this.Animations.Add(anim);

			}

			for (int loop = 0; loop < pageCount; ++loop)
			{

				this.TexturePages.Add(new TexturePage()
				{
					TextureName = reader.ReadNullTermUTF8(),
					U0 = reader.ReadSingle(),
					V0 = reader.ReadSingle(),
					U1 = reader.ReadSingle(),
					V1 = reader.ReadSingle(),
					Flags = reader.ReadUInt32(),
				});

			}

			for (int loop = 0; loop < textcount; ++loop)
			{

				var texture = new Texture() { TPK = this };

				var header = new SerializationHeader();
				header.Read(br);

				if (header.ID != BinBlockID.Nikki) break;
				if (header.Game != this.GameINT) break;
				if (header.Name != "TEXTURE") break;

				texture.Deserialize(br);
				this.Textures.Add(texture);

			}
		}

		/// <summary>
		/// Synchronizes all parts of this instance with another instance passed.
		/// </summary>
		/// <param name="other"><see cref="TPKBlock"/> to synchronize with.</param>
		internal void Synchronize(TPKBlock other)
		{
			var animations = new List<AnimSlot>(other.Animations);
			animations.AddRange(this.Animations.Where(a => !other.Animations.Any(o => o.BinKey == a.BinKey)));

			var texturePages = new List<TexturePage>(other.TexturePages);
			texturePages.AddRange(this.TexturePages.Where(p => !other.TexturePages.Any(o => o.TextureKey == p.TextureKey)));

			var textures = new List<Shared.Class.Texture>(other.Textures);
			textures.AddRange(this.Textures.Where(t => !other.Textures.Any(o => o.BinKey == t.BinKey)));

			foreach (Texture texture in textures) texture.TPK = this;

			this.Animations.Clear();
			this.Animations.AddRange(animations);
			this._texturePages = texturePages;
			this._textures = textures;
			this.CompressionType = other.CompressionType;
		}

		#endregion
	}
}
