using CoreExtensions.Conversions;
using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Exception;
using Nikki.Support.Shared.Class;
using Nikki.Utils;
using Nikki.Utils.PS2;
using System;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.HotPursuit2.Class
{
	/// <summary>
	/// A texture of a Hot Pursuit 2 texture pack: its TextureInfo record (0xA4 bytes), its image (every mip level)
	/// and its palette, as the PS2 GS takes them. Runtime fields of the record are written as 0.
	/// </summary>
	public class Texture : Shared.Class.Texture
	{
		#region Constants

		/// <summary>
		/// Size of a TextureInfo record.
		/// </summary>
		public const int RecordSize = 0xA4;

		/// <summary>
		/// Most characters the record keeps of a name; the hash is of the whole name.
		/// </summary>
		public const int MaxStoredName = 23;

		private const int ofsName = 0x08;
		private const int ofsHash = 0x20;
		private const int ofsWidth = 0x24;
		private const int ofsHeight = 0x26;
		private const int ofsBitDepth = 0x28;
		private const int ofsRenderOrder = 0x29;
		private const int ofsNumColours = 0x2A;
		private const int ofsPaletteBlocks = 0x2C;
		private const int ofsImageBlocks = 0x2E;
		private const int ofsImagePlacement = 0x30;
		private const int ofsPalettePlacement = 0x34;
		private const int ofsImageSize = 0x38;
		private const int ofsPaletteSize = 0x3C;
		private const int ofsParent = 0x40;
		private const int ofsLevel0Size = 0x44;
		private const int ofsTW = 0x48;
		private const int ofsTH = 0x49;
		private const int ofsPSM = 0x4A;
		private const int ofsCPSM = 0x4B;
		private const int ofsTile = 0x4C;
		private const int ofsIsAlpha = 0x4D;
		private const int ofsTFX = 0x4E;
		private const int ofsAlphaBlend = 0x4F;
		private const int ofsFlag50 = 0x50;
		private const int ofsMips = 0x52;
		private const int ofsMipLevels = 0x6E;
		private const int ofsMagFilter = 0x6F;
		private const int ofsMinFilter = 0x70;
		private const int ofsMipL = 0x71;
		private const int ofsMipK = 0x72;
		private const int ofsFlag74 = 0x74;
		private const int ofsMatrixPack = 0x75;
		private const int ofsBlendMode = 0x76;
		private const int ofsAlphaFix = 0x77;
		private const int ofsScrollType = 0x79;
		private const int ofsScrollS = 0x7C;
		private const int ofsScrollT = 0x80;
		private const int ofsScrollStep = 0x84;

		#endregion

		#region Fields

		private readonly byte[] _record = new byte[RecordSize];
		private byte[] _image = Array.Empty<byte>();
		private byte[] _palette = Array.Empty<byte>();
		private string _collection_name = String.Empty;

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
		/// <see cref="TPKBlock"/> to which this texture belongs to.
		/// </summary>
		[Browsable(false)]
		public TPKBlock TPK { get; set; }

		/// <summary>
		/// Name of the texture. The record keeps its first 23 characters, and the hash of the whole name.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		public override string CollectionName
		{
			get => this._collection_name;
			set
			{
				if (String.IsNullOrWhiteSpace(value)) throw new ArgumentNullException("This value cannot be left empty.");
				if (value.Contains(" ")) throw new Exception("CollectionName cannot contain whitespace.");

				var key = value.BinHash();
				if (key != this.BinKey && this.TPK != null && this.TPK.GetTextureIndex(key, KeyType.BINKEY) != -1) throw new CollectionExistenceException(value);

				this._collection_name = value;
				RecordFields.SetString(this._record, ofsName, MaxStoredName + 1, value.Length > MaxStoredName ? value.Substring(0, MaxStoredName) : value);
				this.SetU32(ofsHash, key);
			}
		}

		/// <summary>
		/// Hash the game finds the texture by: the hash of its whole name, as stored.
		/// </summary>
		[Category("Main")]
		[TypeConverter(typeof(HexConverter))]
		public override uint BinKey => BitConverter.ToUInt32(this._record, ofsHash);

		/// <summary>
		/// Vault memory hash of the collection name.
		/// </summary>
		[Browsable(false)]
		public override uint VltKey => this._collection_name.VltHash();

		/// <summary>
		/// Compression of the texture, from its pixel storage mode.
		/// </summary>
		[Category("Primary")]
		public override TextureCompressionType Compression => (this.PixelStorageMode & 7) switch
		{
			Ps2Pixels.PSMT4 => TextureCompressionType.TEXCOMP_4BIT,
			Ps2Pixels.PSMT8 => TextureCompressionType.TEXCOMP_8BIT,
			Ps2Pixels.PSMCT16 => TextureCompressionType.TEXCOMP_16BIT_1555,
			Ps2Pixels.PSMCT24 => TextureCompressionType.TEXCOMP_24BIT,
			_ => TextureCompressionType.TEXCOMP_32BIT,
		};

		/// <summary>
		/// GS pixel storage mode of the image (0x00 PSMCT32, 0x13 PSMT8, 0x14 PSMT4).
		/// </summary>
		[Category("Primary")]
		[TypeConverter(typeof(HexConverter))]
		public byte PixelStorageMode => this._record[ofsPSM];

		/// <summary>
		/// GS name of the pixel storage mode.
		/// </summary>
		[Category("Primary")]
		public string Format => Ps2Pixels.FormatName(this.PixelStorageMode);

		/// <summary>
		/// Bits per pixel: 4, 8 or 32.
		/// </summary>
		[Category("Primary")]
		public byte BitDepth => this._record[ofsBitDepth];

		/// <summary>
		/// Mip levels after the first one.
		/// </summary>
		[Category("Primary")]
		public byte MipLevels => this._record[ofsMipLevels];

		/// <summary>
		/// True if the first level is stored swizzled (as a PSMCT32 rectangle).
		/// </summary>
		[Category("Primary")]
		public bool Swizzled => this._record[ofsMips + 3] != 0;

		/// <summary>
		/// Number of colours the palette uses.
		/// </summary>
		[Category("Primary")]
		public short NumPaletteColours => BitConverter.ToInt16(this._record, ofsNumColours);

		/// <summary>
		/// Hash of the texture of the same pack whose image this one shares (only its palette is its own); 0 if none.
		/// </summary>
		[Category("Primary")]
		[TypeConverter(typeof(HexConverter))]
		public uint ImageParentKey => BitConverter.ToUInt32(this._record, ofsParent);

		/// <summary>
		/// Name of the texture whose image this one shares; empty if none.
		/// </summary>
		[Category("Primary")]
		public string ImageParent => this.ImageParentKey == 0 ? String.Empty : this.TPK?.FindTexture(this.ImageParentKey, KeyType.BINKEY)?.CollectionName ?? $"0x{this.ImageParentKey:X8}";

		/// <summary>
		/// GS ALPHA register of the texture: 0x0A opaque, 0x44 blend, 0x48 additive, 0x42 subtractive. Blending is on
		/// for every value but 0x0A.
		/// </summary>
		[AccessModifiable()]
		[Category("Secondary")]
		[TypeConverter(typeof(HexConverter))]
		public byte AlphaBlendMode
		{
			get => this._record[ofsBlendMode];
			set
			{
				this._record[ofsBlendMode] = value;
				this._record[ofsAlphaBlend] = (byte)(value != 0x0A ? 1 : 0);
			}
		}

		/// <summary>
		/// True if the texture is blended (set with <see cref="AlphaBlendMode"/>).
		/// </summary>
		[Category("Secondary")]
		public bool AlphaBlend => this._record[ofsAlphaBlend] != 0;

		/// <summary>
		/// 1 on opaque textures and some blended ones; car alpha overrides save and change it.
		/// </summary>
		[AccessModifiable()]
		[Category("Secondary")]
		public byte Flag50 { get => this._record[ofsFlag50]; set => this._record[ofsFlag50] = value; }

		/// <summary>
		/// 1 on car paint skins and some road textures: they get the second render pass (GS context 3).
		/// </summary>
		[AccessModifiable()]
		[Category("Secondary")]
		public byte Flag74 { get => this._record[ofsFlag74]; set => this._record[ofsFlag74] = value; }

		/// <summary>
		/// Matrix pack the texture is drawn with: 0, 1 (track shadows and decals) or 2.
		/// </summary>
		[AccessModifiable()]
		[Category("Secondary")]
		public byte MatrixPack { get => this._record[ofsMatrixPack]; set => this._record[ofsMatrixPack] = value; }

		/// <summary>
		/// GS TEX1 MMAG: magnification filter (1 linear).
		/// </summary>
		[AccessModifiable()]
		[Category("Secondary")]
		public byte MagFilter { get => this._record[ofsMagFilter]; set => this._record[ofsMagFilter] = value; }

		/// <summary>
		/// GS TEX1 MMIN: minification filter (3 vanilla default, 5 trilinear).
		/// </summary>
		[AccessModifiable()]
		[Category("Secondary")]
		public byte MinFilter { get => this._record[ofsMinFilter]; set => this._record[ofsMinFilter] = value; }

		/// <summary>
		/// GS TEX1 L: mip level selection.
		/// </summary>
		[AccessModifiable()]
		[Category("Secondary")]
		public byte MipL { get => this._record[ofsMipL]; set => this._record[ofsMipL] = value; }

		/// <summary>
		/// GS TEX1 K: mip level bias, 12-bit fixed point (16 is 1.0).
		/// </summary>
		[AccessModifiable()]
		[Category("Secondary")]
		public short MipK { get => BitConverter.ToInt16(this._record, ofsMipK); set => BitConverter.GetBytes(value).CopyTo(this._record, ofsMipK); }

		/// <summary>
		/// GS TEX0 TFX: texture function (0 modulate).
		/// </summary>
		[AccessModifiable()]
		[Category("Secondary")]
		public byte TextureFunction { get => this._record[ofsTFX]; set => this._record[ofsTFX] = value; }

		/// <summary>
		/// GS ALPHA FIX value.
		/// </summary>
		[AccessModifiable()]
		[Category("Secondary")]
		public byte AlphaFix { get => this._record[ofsAlphaFix]; set => this._record[ofsAlphaFix] = value; }

		/// <summary>
		/// Speed of the U scrolling.
		/// </summary>
		[AccessModifiable()]
		[Category("Secondary")]
		public float ScrollSpeedU { get => BitConverter.ToSingle(this._record, ofsScrollS); set => BitConverter.GetBytes(value).CopyTo(this._record, ofsScrollS); }

		/// <summary>
		/// Speed of the V scrolling.
		/// </summary>
		[AccessModifiable()]
		[Category("Secondary")]
		public float ScrollSpeedV { get => BitConverter.ToSingle(this._record, ofsScrollT); set => BitConverter.GetBytes(value).CopyTo(this._record, ofsScrollT); }

		/// <summary>
		/// Time step of the stepped scrolling.
		/// </summary>
		[AccessModifiable()]
		[Category("Secondary")]
		public float ScrollStep { get => BitConverter.ToSingle(this._record, ofsScrollStep); set => BitConverter.GetBytes(value).CopyTo(this._record, ofsScrollStep); }

		/// <summary>
		/// Size of the image (every mip level), shown in bytes.
		/// </summary>
		[Category("Primary")]
		public int ImageSize => this._image.Length;

		/// <summary>
		/// True if the image or palette changed since the pack was read, so the pack lays out its pixels again.
		/// </summary>
		[Browsable(false)]
		internal bool PixelsChanged { get; set; }

		#endregion

		#region Hidden PC Properties

#pragma warning disable CS1591
		[Browsable(false)] public new uint ClassKey { get => base.ClassKey; set => base.ClassKey = value; }
		[Browsable(false)] public new string ClassName { get => base.ClassName; set => base.ClassName = value; }
		[Browsable(false)] public new TextureMipmapBiasType MipmapBiasType { get => base.MipmapBiasType; set => base.MipmapBiasType = value; }
		[Browsable(false)] public new byte MipmapBiasInt { get => base.MipmapBiasInt; set => base.MipmapBiasInt = value; }
		[Browsable(false)] public new byte BiasLevel { get => base.BiasLevel; set => base.BiasLevel = value; }
		[Browsable(false)] public new TextureAlphaUsageType AlphaUsageType { get => base.AlphaUsageType; set => base.AlphaUsageType = value; }
		[Browsable(false)] public new TextureAlphaBlendType AlphaBlendType { get => base.AlphaBlendType; set => base.AlphaBlendType = value; }
		[Browsable(false)] public new short OffsetS { get => base.OffsetS; set => base.OffsetS = value; }
		[Browsable(false)] public new short OffsetT { get => base.OffsetT; set => base.OffsetT = value; }
		[Browsable(false)] public new short ScaleS { get => base.ScaleS; set => base.ScaleS = value; }
		[Browsable(false)] public new short ScaleT { get => base.ScaleT; set => base.ScaleT = value; }
		[Browsable(false)] public new short ScrollTimestep { get => base.ScrollTimestep; set => base.ScrollTimestep = value; }
		[Browsable(false)] public new short ScrollSpeedS { get => base.ScrollSpeedS; set => base.ScrollSpeedS = value; }
		[Browsable(false)] public new short ScrollSpeedT { get => base.ScrollSpeedT; set => base.ScrollSpeedT = value; }
		[Browsable(false)] public new byte Flags { get => base.Flags; set => base.Flags = value; }
#pragma warning restore CS1591

		#endregion

		#region Main

		/// <summary>
		/// Initializes new instance of <see cref="Texture"/>.
		/// </summary>
		public Texture() { }

		/// <summary>
		/// Initializes new instance of <see cref="Texture"/> from a .dds file.
		/// </summary>
		/// <param name="CName">Name of the texture.</param>
		/// <param name="filename">The .dds file.</param>
		/// <param name="tpk">Pack of the texture.</param>
		public Texture(string CName, string filename, TPKBlock tpk)
		{
			this.TPK = tpk;
			this.CollectionName = CName;
			this.SetDefaults();
			this.Initialize(filename);
		}

		/// <summary>
		/// Initializes new instance of <see cref="Texture"/> by reading its record.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> at the record.</param>
		/// <param name="tpk">Pack of the texture.</param>
		public Texture(BinaryReader br, TPKBlock tpk)
		{
			this.TPK = tpk;
			this.Disassemble(br);
		}

		#endregion

		#region Methods

		/// <summary>
		/// Writes the record, with runtime fields as 0.
		/// </summary>
		public override void Assemble(BinaryWriter bw)
		{
			this.SyncToRecord();
			bw.Write(this._record);
		}

		/// <summary>
		/// Reads the record.
		/// </summary>
		public override void Disassemble(BinaryReader br)
		{
			br.Read(this._record, 0, RecordSize);
			this.ClearRuntime();
			this._collection_name = RecordFields.GetString(this._record, ofsName, MaxStoredName + 1);
			RecordFields.LearnName(this.BinKey, this._collection_name);

			// A cut off name is shown whole if the hash of the whole name is known
			if (this._collection_name.Length == MaxStoredName && Map.BinKeys.TryGetValue(this.BinKey, out var whole) &&
				whole.StartsWith(this._collection_name, StringComparison.Ordinal) && !whole.Contains(" "))
			{
				this._collection_name = whole;
			}

			this.SyncFromRecord();
		}

		/// <summary>
		/// Takes the image and palette out of the pixel data of the pack.
		/// </summary>
		/// <param name="pixels">Pixel data of the pack, from its start.</param>
		internal void ReadPixels(byte[] pixels)
		{
			this._image = Slice(pixels, this.GetS32(ofsImagePlacement), this.GetS32(ofsImageSize));
			this._palette = Slice(pixels, this.GetS32(ofsPalettePlacement), this.GetS32(ofsPaletteSize));
			this.SyncFromRecord();
		}

		private static byte[] Slice(byte[] data, int offset, int size)
		{
			if (size <= 0) return Array.Empty<byte>();
			var result = new byte[size];
			if (offset >= 0 && offset < data.Length) Array.Copy(data, offset, result, 0, Math.Min(size, data.Length - offset));
			return result;
		}

		internal int ImagePlacement { get => this.GetS32(ofsImagePlacement); set => this.SetS32(ofsImagePlacement, value); }
		internal int PalettePlacement { get => this.GetS32(ofsPalettePlacement); set => this.SetS32(ofsPalettePlacement, value); }
		internal byte[] ImageBytes => this._image;
		internal byte[] PaletteBytes => this._palette;

		/// <summary>
		/// Makes this texture share the image of another one, as the file has it.
		/// </summary>
		internal void ShareImageOf(Texture parent)
		{
			this.SetS32(ofsImagePlacement, parent.ImagePlacement);
			this.SetS32(ofsImageSize, parent._image.Length);
			Array.Copy(parent._record, ofsImageBlocks, this._record, ofsImageBlocks, 2);
			Array.Copy(parent._record, ofsMips, this._record, ofsMips, ofsMipLevels + 1 - ofsMips);
		}

		/// <summary>
		/// Makes this texture keep an image of its own, no longer the one of the texture it shared it with.
		/// </summary>
		internal void DetachImage() => this.SetU32(ofsParent, 0);

		/// <summary>
		/// Returns .dds data of the first level of the texture, as 32 bits per pixel.
		/// </summary>
		public override byte[] GetDDSArray(bool make_no_palette)
		{
			var rgba = this.GetRgba();
			return Ps2Pixels.ToDDS(rgba, this.Width, this.Height);
		}

		/// <summary>
		/// RGBA8 pixels of the first level.
		/// </summary>
		public byte[] GetRgba()
		{
			var level0 = this.GetS32(ofsLevel0Size);
			var image = this._image;

			if (level0 > 0 && level0 < image.Length)
			{
				image = new byte[level0];
				Array.Copy(this._image, image, level0);
			}

			return Ps2Pixels.ToRgba(this.PixelStorageMode, this.Swizzled, this.Width, this.Height,
				this._record[ofsTW], this._record[ofsTH], image, this._palette);
		}

		/// <summary>
		/// Reads a .dds file into the texture: an 8-bit palette file becomes PSMT8, every other one PSMCT32, unswizzled
		/// and with no mip levels. Render settings are kept.
		/// </summary>
		/// <param name="filename">The .dds file.</param>
		protected override void Initialize(string filename)
		{
			var rgba = Ps2Pixels.FromDDS(File.ReadAllBytes(filename), out var width, out var height, out var indices, out var colours);

			if (width < 8 || height < 8 || width > 1024 || height > 1024 || (width & 7) != 0 || (height & 7) != 0)
			{
				throw new InvalidDataException($"Hot Pursuit 2 textures are 8 to 1024 pixels wide and high, in multiples of 8; this one is {width}x{height}");
			}

			var indexed = indices != null;
			var psm = indexed ? (byte)0x13 : Ps2Pixels.PSMCT32;
			var tbw = TBW(psm, width);

			this._image = indexed ? indices : Ps2Pixels.ToPsmct32(rgba);
			this._palette = indexed ? Ps2Pixels.ToPsmt8Palette(colours) : Array.Empty<byte>();

			this.SetS16(ofsWidth, (short)width);
			this.SetS16(ofsHeight, (short)height);
			this._record[ofsBitDepth] = (byte)(indexed ? 8 : 32);
			this.SetS16(ofsNumColours, (short)(indexed ? 256 : 0));
			this.SetS16(ofsPaletteBlocks, (short)(indexed ? 4 : 0));
			this.SetS16(ofsImageBlocks, (short)Footprint(psm, width, height, tbw));
			this.SetS32(ofsImagePlacement, 0);
			this.SetS32(ofsPalettePlacement, 0);
			this.SetS32(ofsImageSize, this._image.Length);
			this.SetS32(ofsPaletteSize, this._palette.Length);
			this.SetU32(ofsParent, 0);
			this.SetS32(ofsLevel0Size, this._image.Length);
			this._record[ofsTW] = Log2(width);
			this._record[ofsTH] = Log2(height);
			this._record[ofsPSM] = psm;
			this._record[ofsCPSM] = 0;
			Array.Clear(this._record, ofsMips, ofsMipLevels + 1 - ofsMips);
			this._record[ofsMips + 2] = (byte)tbw;

			this.PixelsChanged = true;
			this.SyncFromRecord();
		}

		/// <summary>
		/// Not used: the pack hands its textures their pixels.
		/// </summary>
		public override void ReadData(BinaryReader br, bool forced) => throw new NotSupportedException("Hot Pursuit 2 textures take their pixels from their pack");

		/// <summary>
		/// Casts all attributes from this object to another one.
		/// </summary>
		public override Collectable MemoryCast(string CName)
		{
			var result = new Texture() { TPK = this.TPK };
			this.SyncToRecord();
			Array.Copy(this._record, result._record, RecordSize);
			result._image = (byte[])this._image.Clone();
			result._palette = (byte[])this._palette.Clone();
			result._collection_name = this._collection_name;
			result.CollectionName = CName;
			result.PixelsChanged = true;
			result.SyncFromRecord();
			return result;
		}

		/// <summary>
		/// Writes the texture for an export: name, record, image and palette.
		/// </summary>
		public override void Serialize(BinaryWriter bw)
		{
			this.SyncToRecord();
			bw.WriteNullTermUTF8(this._collection_name);
			bw.Write(this._record);
			bw.Write(this._image.Length);
			bw.Write(this._image);
			bw.Write(this._palette.Length);
			bw.Write(this._palette);
		}

		/// <summary>
		/// Reads a texture written by <see cref="Serialize(BinaryWriter)"/>.
		/// </summary>
		public override void Deserialize(BinaryReader br)
		{
			this._collection_name = br.ReadNullTermUTF8();
			br.Read(this._record, 0, RecordSize);
			this._image = br.ReadBytes(br.ReadInt32());
			this._palette = br.ReadBytes(br.ReadInt32());
			this.PixelsChanged = true;
			this.SyncFromRecord();
		}

		/// <summary>
		/// Returns CollectionName, BinKey and GameSTR of this <see cref="Texture"/> as a string value.
		/// </summary>
		public override string ToString() => $"Collection Name: {this.CollectionName} | BinKey: {this.BinKey:X8} | Game: {this.GameSTR}";

		#endregion

		#region Record

		private void SetDefaults()
		{
			this._record[ofsRenderOrder] = 0;
			this._record[ofsTile] = 3;
			this._record[ofsFlag50] = 1;
			this._record[ofsBlendMode] = 0x0A;
			this._record[ofsMagFilter] = 1;
			this._record[ofsMinFilter] = 3;
			BitConverter.GetBytes(1.0f).CopyTo(this._record, ofsScrollStep);
		}

		// Fields of the base class the editor knows, kept in the record
		private void SyncFromRecord()
		{
			this.Width = BitConverter.ToInt16(this._record, ofsWidth);
			this.Height = BitConverter.ToInt16(this._record, ofsHeight);
			this.Mipmaps = (byte)(this._record[ofsMipLevels] + 1);
			this.RenderingOrder = this._record[ofsRenderOrder];
			this.TileableUV = (TextureTileableType)(this._record[ofsTile] & 3);
			this.ApplyAlphaSort = this._record[ofsIsAlpha];
			this.ScrollType = (TextureScrollType)this._record[ofsScrollType];
			// No palette for the shared code: exported .dds files are 32 bits, so palette fixes do nothing
			this.Size = this._image.Length;
			this.PaletteSize = 0;
		}

		private void SyncToRecord()
		{
			this._record[ofsRenderOrder] = this.RenderingOrder;
			this._record[ofsTile] = (byte)((this._record[ofsTile] & ~3) | ((byte)this.TileableUV & 3));
			this._record[ofsIsAlpha] = this.ApplyAlphaSort;
			this._record[ofsScrollType] = (byte)this.ScrollType;
			RecordFields.SetString(this._record, ofsName, MaxStoredName + 1,
				this._collection_name.Length > MaxStoredName ? this._collection_name.Substring(0, MaxStoredName) : this._collection_name);
			this.ClearRuntime();
		}

		private void ClearRuntime()
		{
			Array.Clear(this._record, 0x00, 8);
			this._record[0x78] = 0;
			Array.Clear(this._record, 0x88, RecordSize - 0x88);
		}

		private int GetS32(int offset) => BitConverter.ToInt32(this._record, offset);
		private void SetS32(int offset, int value) => BitConverter.GetBytes(value).CopyTo(this._record, offset);
		private void SetU32(int offset, uint value) => BitConverter.GetBytes(value).CopyTo(this._record, offset);
		private void SetS16(int offset, short value) => BitConverter.GetBytes(value).CopyTo(this._record, offset);

		private static byte Log2(int value)
		{
			byte result = 0;
			while ((1 << result) < value) ++result;
			return result;
		}

		#endregion

		#region GS Memory

		private static readonly int[,] Blocks32 =
		{
			{ 0, 1, 4, 5, 16, 17, 20, 21 },
			{ 2, 3, 6, 7, 18, 19, 22, 23 },
			{ 8, 9, 12, 13, 24, 25, 28, 29 },
			{ 10, 11, 14, 15, 26, 27, 30, 31 },
		};

		private static readonly int[,] Blocks4 =
		{
			{ 0, 2, 8, 10 }, { 1, 3, 9, 11 }, { 4, 6, 12, 14 }, { 5, 7, 13, 15 },
			{ 16, 18, 24, 26 }, { 17, 19, 25, 27 }, { 20, 22, 28, 30 }, { 21, 23, 29, 31 },
		};

		/// <summary>
		/// GS buffer width (in 64 pixels) of an image: even and at least 2 for indexed modes.
		/// </summary>
		internal static int TBW(byte psm, int width)
		{
			var tbw = (width + 63) / 64;
			if (psm == 0x13 || psm == 0x14) tbw = Math.Max(2, (tbw + 1) & ~1);
			return Math.Max(1, tbw);
		}

		/// <summary>
		/// VRAM blocks (256 bytes) an image takes: one more than the highest GS block its rectangle touches.
		/// </summary>
		internal static int Footprint(byte psm, int width, int height, int tbw)
		{
			int pw, ph, bw, bh;
			var four = psm == 0x14;
			if (psm == 0x13) { pw = 128; ph = 64; bw = 16; bh = 16; }
			else if (four) { pw = 128; ph = 128; bw = 32; bh = 16; }
			else { pw = 64; ph = 32; bw = 8; bh = 8; }

			var perRow = Math.Max(1, tbw * 64 / pw);
			var max = 0;

			for (int by = 0; by < height; by += bh)
			{
				for (int bx = 0; bx < width; bx += bw)
				{
					var page = (by / ph) * perRow + bx / pw;
					var row = (by % ph) / bh;
					var column = (bx % pw) / bw;
					var block = four ? Blocks4[row, column] : Blocks32[row, column];
					max = Math.Max(max, page * 32 + block);
				}
			}

			return max + 1;
		}

		#endregion
	}
}
