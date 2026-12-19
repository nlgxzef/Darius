using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Support.HotPursuit2.Framework;
using Nikki.Support.Shared.Class;
using Nikki.Support.Shared.Parts.TPKParts;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;



namespace Nikki.Support.HotPursuit2.Class
{
	/// <summary>
	/// A texture pack of Hot Pursuit 2 (chunk 0xB0300001: header, TextureInfo records and pixels), with the texture
	/// animations of the chunk 0xB0300100 that follows it. Pixels are kept as the file has them until a texture is
	/// added, removed or replaced, and are then laid out again: palettes first, then images on 0x80 boundaries.
	/// </summary>
	public class TPKBlock : Shared.Class.TPKBlock
	{
		#region Constants

		/// <summary>
		/// Chunk of the texture pack.
		/// </summary>
		public const uint PackID = 0xB0300001;

		/// <summary>
		/// Chunk of the texture animations of a pack.
		/// </summary>
		public const uint AnimPackID = 0xB0300100;

		private const uint HeaderID = 0x30300002;
		private const uint TableID = 0x30300003;
		private const uint PixelsID = 0x30300004;
		private const uint AnimHeaderID = 0x30300101;
		private const uint AnimsID = 0x30300102;
		private const uint AnimEntriesID = 0x30300103;
		private const int HeaderSize = 0x54;
		private const int AnimSize = 0x34;
		private const int AnimEntrySize = 0x10;

		/// <summary>
		/// Most textures a streamed pack (a .bin file that starts with the pack) can have: the game reads its first
		/// 0x20000 bytes to find its records.
		/// </summary>
		public const int MaxStreamedTextures = 798;

		#endregion

		#region Fields

		private string _collection_name = String.Empty;
		private string _filename = String.Empty;
		private readonly List<Shared.Class.Texture> _textures = new List<Shared.Class.Texture>();
		private readonly List<TexturePage> _pages = new List<TexturePage>();

		// Pixels as read, and the textures they belong to, to write them back as they were
		private byte[] _pixels = Array.Empty<byte>();
		private Shared.Class.Texture[] _read_order = Array.Empty<Shared.Class.Texture>();

		/// <summary>
		/// Offset of the pack in the file it was read from or last saved to; -1 for a pack that is not in it.
		/// </summary>
		internal long FileOffset { get; set; } = -1;

		#endregion

		#region Properties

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
		public TPKBlockManager Manager { get; set; }

		/// <summary>
		/// Name of the pack (at most 15 characters), such as GLOBAL or TRACK.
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
		public override TPKVersion Version => TPKVersion.HotPursuit2;

		/// <summary>
		/// Not used by Hot Pursuit 2 packs.
		/// </summary>
		[Browsable(false)]
		public override TPKCompressionType CompressionType { get; set; }

		/// <summary>
		/// File name the pack states, such as Global\GlobalTextures.tpk.
		/// </summary>
		[Category("Main")]
		public override string Filename => this._filename;

		/// <summary>
		/// File name the pack states (at most 63 characters).
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		public string PackFilename
		{
			get => this._filename;
			set
			{
				if (value?.Length > 0x3F) throw new ArgumentException("The file name of a pack is at most 63 characters");
				this._filename = value ?? String.Empty;
			}
		}

		/// <summary>
		/// Binary hash of the file name.
		/// </summary>
		[Browsable(false)]
		public override uint FilenameHash => this._filename.BinHash();

		/// <summary>
		/// Hot Pursuit 2 packs have no texture pages.
		/// </summary>
		[Browsable(false)]
		public override List<TexturePage> TexturePages => this._pages;

		/// <summary>
		/// Textures of the pack.
		/// </summary>
		[Browsable(false)]
		public override List<Shared.Class.Texture> Textures => this._textures;

		/// <summary>
		/// Number of textures in the pack.
		/// </summary>
		[Category("Primary")]
		public override int TextureCount => this._textures.Count;

		/// <summary>
		/// Not used by Hot Pursuit 2 packs.
		/// </summary>
		[Browsable(false)]
		protected override int CompTexHeaderSize => 0;

		#endregion

		#region Main

		/// <summary>
		/// Initializes new instance of <see cref="TPKBlock"/>.
		/// </summary>
		public TPKBlock() { }

		/// <summary>
		/// Initializes new instance of <see cref="TPKBlock"/>.
		/// </summary>
		/// <param name="CName">Name of the pack.</param>
		/// <param name="manager">Manager of the pack.</param>
		public TPKBlock(string CName, TPKBlockManager manager)
		{
			this.Manager = manager;
			this.CollectionName = CName;
			this._filename = $"{CName}.tpk";
		}

		/// <summary>
		/// Initializes new instance of <see cref="TPKBlock"/> by reading it.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> at the pack chunk.</param>
		/// <param name="manager">Manager of the pack.</param>
		public TPKBlock(BinaryReader br, TPKBlockManager manager)
		{
			this.Manager = manager;
			this.Disassemble(br);
		}

		#endregion

		#region Reading

		/// <summary>
		/// Reads the pack at the position of the reader (its 0xB0300001 chunk), and the 0xB0300100 animations that
		/// follow it. Pixel data starts at the next 0x80 boundary counted from the start of the stream, as the game
		/// finds it in the file.
		/// </summary>
		public override void Disassemble(BinaryReader br)
		{
			var start = br.BaseStream.Position;
			var id = br.ReadUInt32();
			var size = br.ReadInt32();
			var end = start + 8 + size;
			this.FileOffset = start;

			if (id != PackID) throw new InvalidDataException($"No texture pack at 0x{start:X}");

			// The game takes the header, records and pixels one after another, whatever their IDs
			var (headerAt, headerSize) = ReadChunkHead(br, end, HeaderID);
			br.BaseStream.Position = headerAt;
			var header = br.ReadBytes(headerSize);
			this._collection_name = RecordFields.GetString(header, 0, 0x10);
			this._filename = header.Length >= 0x50 ? RecordFields.GetString(header, 0x10, 0x40) : String.Empty;

			br.BaseStream.Position = headerAt + headerSize;
			var (tableAt, tableSize) = ReadChunkHead(br, end, TableID);
			br.BaseStream.Position = tableAt + tableSize;
			var (pixelsAt, pixelsSize) = ReadChunkHead(br, end, PixelsID);

			var dataAt = (pixelsAt + 0x7F) & ~0x7FL;
			var dataSize = (int)Math.Max(0, pixelsAt + pixelsSize - dataAt);
			br.BaseStream.Position = dataAt;
			this._pixels = br.ReadBytes(dataSize);

			this._textures.Clear();
			br.BaseStream.Position = tableAt;

			for (int loop = 0; loop < tableSize / Texture.RecordSize; ++loop)
			{
				var texture = new Texture(br, this);
				texture.ReadPixels(this._pixels);
				this._textures.Add(texture);
			}

			this._read_order = this._textures.ToArray();

			br.BaseStream.Position = end;
			this.ReadAnimations(br);
		}

		private static (long At, int Size) ReadChunkHead(BinaryReader br, long end, uint expected)
		{
			var at = br.BaseStream.Position;
			if (at + 8 > end) throw new InvalidDataException($"Texture pack chunk 0x{expected:X8} is missing");
			br.ReadUInt32();
			var size = br.ReadInt32();
			if (size < 0 || at + 8 + size > end) throw new InvalidDataException($"Texture pack chunk 0x{expected:X8} at 0x{at:X} goes past the end of the pack");
			return (at + 8, size);
		}

		// The animations are the chunk right after the pack, if it is there
		private void ReadAnimations(BinaryReader br)
		{
			this.Animations.Clear();
			var start = br.BaseStream.Position;
			if (start + 8 > br.BaseStream.Length) return;

			var id = br.ReadUInt32();
			var size = br.ReadInt32();
			if (id != AnimPackID || size < 0 || start + 8 + size > br.BaseStream.Length) { br.BaseStream.Position = start; return; }

			var end = start + 8 + size;
			var (headerAt, headerSize) = ReadChunkHead(br, end, AnimHeaderID);
			br.BaseStream.Position = headerAt + headerSize;
			var (animsAt, animsSize) = ReadChunkHead(br, end, AnimsID);
			br.BaseStream.Position = animsAt + animsSize;
			var (entriesAt, _) = ReadChunkHead(br, end, AnimEntriesID);

			var entry = entriesAt;

			for (int loop = 0; loop < animsSize / AnimSize; ++loop)
			{
				br.BaseStream.Position = animsAt + loop * AnimSize;
				var anim = new AnimSlot() { Name = br.ReadNullTermUTF8(0x18) };
				anim.BinKey = br.ReadUInt32();
				var frames = br.ReadInt32();
				anim.FramesPerSecond = (byte)Math.Clamp(br.ReadInt32(), 0, 0xFF);
				anim.TimeBase = (byte)Math.Clamp(br.ReadInt32(), 0, 0xFF);

				for (int i = 0; i < frames && entry + AnimEntrySize <= end; ++i, entry += AnimEntrySize)
				{
					br.BaseStream.Position = entry;
					anim.FrameTextures.Add(new FrameEntry() { Name = this.NameOfKey(br.ReadUInt32()) });
				}

				this.Animations.Add(anim);
			}

			br.BaseStream.Position = end;
		}

		private string NameOfKey(uint key)
		{
			var texture = this.FindTexture(key, KeyType.BINKEY);
			if (texture != null) return texture.CollectionName;
			var name = key.BinString(LookupReturn.EMPTY);
			return String.IsNullOrEmpty(name) ? $"0x{key:X8}" : name;
		}

		private uint KeyOfName(string name)
		{
			var texture = this._textures.Find(_ => _.CollectionName == name);
			if (texture != null) return texture.BinKey;

			if (name.StartsWith("0x", StringComparison.OrdinalIgnoreCase) &&
				UInt32.TryParse(name.Substring(2), System.Globalization.NumberStyles.HexNumber, null, out var key))
			{
				return key;
			}

			return name.BinHash();
		}

		#endregion

		#region Writing

		/// <summary>
		/// Writes the pack (0xB0300001) and its animations (0xB0300100). Pixel data starts at the next 0x80 boundary
		/// counted from the start of the stream, padded with 0x11 as the game's files are.
		/// </summary>
		public override void Assemble(BinaryWriter bw)
		{
			var start = bw.BaseStream.Position;

			if (start == 0 && this._textures.Count > MaxStreamedTextures)
			{
				throw new InvalidDataException($"Texture pack {this.CollectionName} starts its file, so the game streams it, " +
					$"and streamed packs have at most {MaxStreamedTextures} textures; it has {this._textures.Count}");
			}

			var textures = this._textures.Cast<Texture>().ToList();
			var pixels = this.LayOutPixels(textures);

			bw.Write(PackID);
			bw.Write(-1);

			bw.Write(HeaderID);
			bw.Write(HeaderSize);
			var header = new byte[HeaderSize];
			RecordFields.SetString(header, 0, 0x10, this._collection_name);
			RecordFields.SetString(header, 0x10, 0x40, this._filename);
			bw.Write(header);

			bw.Write(TableID);
			bw.Write(textures.Count * Texture.RecordSize);
			foreach (var texture in textures) texture.Assemble(bw);

			bw.Write(PixelsID);
			var sizeAt = bw.BaseStream.Position;
			bw.Write(-1);
			var body = bw.BaseStream.Position;
			while ((bw.BaseStream.Position & 0x7F) != 0) bw.Write((byte)0x11);
			bw.Write(pixels);
			var end = bw.BaseStream.Position;

			bw.BaseStream.Position = sizeAt;
			bw.Write((int)(end - body));
			bw.BaseStream.Position = start + 4;
			bw.Write((int)(end - start - 8));
			bw.BaseStream.Position = end;

			this.WriteAnimations(bw);
		}

		// Placements of every texture, and the pixel data: as read if no texture changed, else laid out again
		private byte[] LayOutPixels(List<Texture> textures)
		{
			var same = textures.Count == this._read_order.Length && textures.All(_ => !_.PixelsChanged) &&
				textures.Zip(this._read_order, (a, b) => ReferenceEquals(a, b)).All(_ => _);

			if (same) return this._pixels;

			using var ms = new MemoryStream();
			using var bw = new BinaryWriter(ms);

			foreach (var texture in textures)
			{
				if (texture.PaletteBytes.Length == 0) { texture.PalettePlacement = 0; continue; }
				while ((ms.Position & 0xF) != 0) bw.Write((byte)0);
				texture.PalettePlacement = (int)ms.Position;
				bw.Write(texture.PaletteBytes);
			}

			var owners = new List<Texture>();

			foreach (var texture in textures)
			{
				var parent = texture.ImageParentKey == 0 ? null : textures.Find(_ => _.BinKey == texture.ImageParentKey && _.ImageParentKey == 0);
				if (parent == null) { texture.DetachImage(); owners.Add(texture); }
			}

			foreach (var texture in owners)
			{
				while ((ms.Position & 0x7F) != 0) bw.Write((byte)0);
				texture.ImagePlacement = (int)ms.Position;
				bw.Write(texture.ImageBytes);
			}

			foreach (var texture in textures)
			{
				if (texture.ImageParentKey == 0) continue;
				texture.ShareImageOf(textures.Find(_ => _.BinKey == texture.ImageParentKey));
			}

			this._pixels = ms.ToArray();
			this._read_order = textures.ToArray();
			foreach (var texture in textures) texture.PixelsChanged = false;
			return this._pixels;
		}

		private void WriteAnimations(BinaryWriter bw)
		{
			var start = bw.BaseStream.Position;
			bw.Write(AnimPackID);
			bw.Write(-1);

			bw.Write(AnimHeaderID);
			bw.Write(0x10);
			bw.Write(1); // HasAnimations: the game builds the animation pack only when it is 1
			bw.Write(0);
			bw.Write(0L);

			bw.Write(AnimsID);
			bw.Write(this.Animations.Count * AnimSize);

			foreach (var anim in this.Animations)
			{
				var name = new byte[0x18];
				RecordFields.SetString(name, 0, 0x18, anim.Name);
				bw.Write(name);
				bw.Write(anim.BinKey);
				bw.Write(anim.FrameTextures.Count);
				bw.Write((int)anim.FramesPerSecond);
				bw.Write((int)anim.TimeBase);
				bw.Write(new byte[0xC]);
			}

			var frames = this.Animations.Sum(_ => _.FrameTextures.Count);
			bw.Write(AnimEntriesID);
			bw.Write(frames * AnimEntrySize);

			foreach (var anim in this.Animations)
			{
				foreach (var frame in anim.FrameTextures)
				{
					bw.Write(this.KeyOfName(frame.Name));
					bw.Write(new byte[0xC]);
				}
			}

			var end = bw.BaseStream.Position;
			bw.BaseStream.Position = start + 4;
			bw.Write((int)(end - start - 8));
			bw.BaseStream.Position = end;
		}

		#endregion

		#region Textures

		/// <summary>
		/// Adds a texture from a .dds file: 8-bit palette files become PSMT8, every other one PSMCT32.
		/// </summary>
		public override void AddTexture(string CName, string filename)
		{
			if (String.IsNullOrWhiteSpace(CName)) throw new ArgumentNullException($"Collection Name cannot be empty or whitespace");
			if (this.FindTexture(CName.BinHash(), KeyType.BINKEY) != null) throw new Exception($"Texture named {CName} already exists");
			this._textures.Add(new Texture(CName, filename, this));
		}

		/// <summary>
		/// Copies a texture under a new name.
		/// </summary>
		public override void CloneTexture(string newname, uint key, KeyType type)
		{
			if (String.IsNullOrWhiteSpace(newname)) throw new ArgumentNullException($"Collection Name cannot be empty or whitespace");
			if (this.FindTexture(newname.BinHash(), KeyType.BINKEY) != null) throw new Exception($"Texture named {newname} already exists");
			var from = this.FindTexture(key, type) as Texture ?? throw new Exception($"Texture with key 0x{key:X8} does not exist");
			this._textures.Add((Texture)from.MemoryCast(newname));
		}

		/// <summary>
		/// Casts all attributes from this object to another one.
		/// </summary>
		public override Collectable MemoryCast(string CName)
		{
			using var ms = new MemoryStream();
			using var bw = new BinaryWriter(ms);
			this.Assemble(bw);
			ms.Position = 0;
			using var br = new BinaryReader(ms);
			var result = new TPKBlock() { Manager = this.Manager };
			result.Disassemble(br);
			result._collection_name = CName;
			result.FileOffset = -1;
			return result;
		}

		/// <summary>
		/// Takes the textures and animations of another pack, keeping the ones of this pack it does not have.
		/// </summary>
		internal void Synchronize(TPKBlock other)
		{
			var textures = new List<Shared.Class.Texture>(other.Textures);
			textures.AddRange(this._textures.Where(_ => !other.Textures.Any(o => o.BinKey == _.BinKey)));

			var animations = new List<AnimSlot>(other.Animations);
			animations.AddRange(this.Animations.Where(_ => !other.Animations.Any(o => o.BinKey == _.BinKey)));

			this._textures.Clear();
			foreach (Texture texture in textures)
			{
				texture.TPK = this;
				texture.PixelsChanged = true;
				this._textures.Add(texture);
			}

			this.Animations.Clear();
			this.Animations.AddRange(animations);
		}

		#endregion

		#region Serialization

		/// <summary>
		/// Writes the pack for an export: the pack and animation chunks, compressed.
		/// </summary>
		public override void Serialize(BinaryWriter bw)
		{
			byte[] array;

			using (var ms = new MemoryStream())
			using (var writer = new BinaryWriter(ms))
			{
				this.Assemble(writer);
				array = Interop.Compress(ms.ToArray(), LZCompressionType.RAWW);
			}

			var header = new SerializationHeader(array.Length + 4, this.GameINT, this.Manager?.Name ?? "TPKBlocks");
			header.Write(bw);
			bw.Write(array.Length + 4);
			bw.Write(array.Length);
			bw.Write(array);
		}

		/// <summary>
		/// Reads a pack written by <see cref="Serialize(BinaryWriter)"/>, after its serialization header.
		/// </summary>
		public override void Deserialize(BinaryReader br)
		{
			br.BaseStream.Position += 4;
			var array = Interop.Decompress(br.ReadBytes(br.ReadInt32()));
			using var ms = new MemoryStream(array);
			using var reader = new BinaryReader(ms);
			this.Disassemble(reader);
			this.FileOffset = -1;
			foreach (Texture texture in this._textures) texture.PixelsChanged = true;
		}

		/// <summary>
		/// Returns CollectionName, BinKey and GameSTR of this <see cref="TPKBlock"/> as a string value.
		/// </summary>
		public override string ToString() => $"Collection Name: {this.CollectionName} | BinKey: {this.BinKey:X8} | Game: {this.GameSTR}";

		#endregion

		#region Unused PC Methods

#pragma warning disable CS1591
		protected override long[] FindOffsets(BinaryReader br) => throw new NotSupportedException();
		protected override int GetTextureCount(BinaryReader br) => throw new NotSupportedException();
		protected override void GetHeaderInfo(BinaryReader br) => throw new NotSupportedException();
		protected override IEnumerable<OffSlot> GetOffsetSlots(BinaryReader br) => throw new NotSupportedException();
		protected override long[] GetTextureHeaders(BinaryReader br, int count) => throw new NotSupportedException();
		protected override IEnumerable<CompSlot> GetCompressionList(BinaryReader br) => throw new NotSupportedException();
		protected override Shared.Class.Texture CreateNewTexture(BinaryReader br) => new Texture(br, this);
		protected override void Get1Part1(BinaryWriter bw) => throw new NotSupportedException();
		protected override void Get1Part2(BinaryWriter bw) => throw new NotSupportedException();
		protected override void Get1Part4(BinaryWriter bw) => throw new NotSupportedException();
		protected override void Get1Part5(BinaryWriter bw) => throw new NotSupportedException();
		protected override void Get2Part1(BinaryWriter bw) => throw new NotSupportedException();
		protected override void WriteDownTexture(Shared.Class.Texture texture, BinaryWriter bw, int totalTexSize) => throw new NotSupportedException();
#pragma warning restore CS1591

		#endregion
	}
}
