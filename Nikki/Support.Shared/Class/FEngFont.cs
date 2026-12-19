using CoreExtensions.Conversions;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Support.Shared.Parts.FontParts;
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
	/// <see cref="FEngFont"/> is a font of the menus and the HUD (BCHUNK_FENG_FONT): the name of its texture, its
	/// characters and their kerning. The game finds it by the hash of its name in upper case.
	/// </summary>
	public abstract class FEngFont : FontBase
	{
		#region Constants

		/// <summary>
		/// Size of the field of a name, with the zero after it.
		/// </summary>
		public const int NameLength = 0x100;

		private const int HeaderSize = 0x280; // both names, then the header of the font (RealFontOld::Font)
		private const int FontStart = 0x200;
		private const int GlyphSize = 0x10;
		private const int KerningSize = 4;

		private const int FontSize = FontStart + 0x04;
		private const int FontVersion = FontStart + 0x08;
		private const int FontGlyphCount = FontStart + 0x0A;
		private const int FontFlags = FontStart + 0x0C;
		private const int FontCenterX = FontStart + 0x10;
		private const int FontCenterY = FontStart + 0x11;
		private const int FontAscent = FontStart + 0x12;
		private const int FontDescent = FontStart + 0x13;
		private const int FontGlyphs = FontStart + 0x14;
		private const int FontKernings = FontStart + 0x18;
		private const int FontShape = FontStart + 0x1C;
		private const int FontHeight = FontStart + 0x24;
		private const int FontShapeHeader = FontStart + 0x30;
		private const int FontPixelWidth = FontStart + 0x40;
		private const int FontPixelHeight = FontStart + 0x44;

		// the header of the texture that was in the font file, at the end of the chunk
		private const int ShapeHeaderSize = 0x20;

		// glyphs of 0x10 bytes that point to their kerning entries; every font of the games has it
		private const int LongGlyphsFlag = 0x40000;

		#endregion

		#region Fields

		private byte[] _header = new byte[HeaderSize];

		// everything after the header, for a font whose glyphs cannot be read; otherwise null
		private byte[] _raw;

		// what is after the glyphs and the kerning: a text of the font tool, and the texture header if the font has one
		private byte[] _text = Array.Empty<byte>();
		private byte[] _shape_header = Array.Empty<byte>();

		#endregion

		#region Properties

		/// <summary>
		/// ID of the chunk of the font.
		/// </summary>
		[Browsable(false)]
		public override BinBlockID ChunkID => BinBlockID.FEngFont;

		/// <summary>
		/// Hash the game finds the font by: the bin hash of its name in upper case.
		/// </summary>
		[Category("Main")]
		[TypeConverter(typeof(HexConverter))]
		public uint BinKey => this.CollectionName?.ToUpperInvariant().BinHash() ?? 0;

		/// <summary>
		/// Name of the texture that has the characters.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Name of the texture that has the characters.")]
		public string TextureName
		{
			get => RecordFields.GetString(this._header, NameLength, NameLength);
			set
			{
				if (value != this.TextureName) RecordFields.SetString(this._header, NameLength, NameLength, value);
			}
		}

		/// <summary>
		/// Version of the font format.
		/// </summary>
		[ReadOnly(true)]
		[Category("Primary")]
		[TypeConverter(typeof(HexConverter))]
		public uint Version => BitConverter.ToUInt16(this._header, FontVersion);

		/// <summary>
		/// Flags of the font format.
		/// </summary>
		[ReadOnly(true)]
		[Category("Primary")]
		[TypeConverter(typeof(HexConverter))]
		public uint Flags => BitConverter.ToUInt32(this._header, FontFlags);

		/// <summary>
		/// Height of a line of text, in pixels.
		/// </summary>
		[AccessModifiable()]
		[Category("Size")]
		[Description("Height of a line of text, in pixels.")]
		public int Height { get => BitConverter.ToInt32(this._header, FontHeight); set => this.SetHeader(FontHeight, BitConverter.GetBytes(value)); }

		/// <summary>
		/// Pixels above the baseline.
		/// </summary>
		[AccessModifiable()]
		[Category("Size")]
		[Description("Pixels above the baseline.")]
		public byte Ascent { get => this._header[FontAscent]; set => this._header[FontAscent] = value; }

		/// <summary>
		/// Pixels below the baseline.
		/// </summary>
		[AccessModifiable()]
		[Category("Size")]
		[Description("Pixels below the baseline.")]
		public byte Descent { get => this._header[FontDescent]; set => this._header[FontDescent] = value; }

		/// <summary>
		/// Horizontal center of the font.
		/// </summary>
		[AccessModifiable()]
		[Category("Size")]
		[Description("Horizontal center of the font.")]
		public sbyte CenterX { get => (sbyte)this._header[FontCenterX]; set => this._header[FontCenterX] = (byte)value; }

		/// <summary>
		/// Vertical center of the font.
		/// </summary>
		[AccessModifiable()]
		[Category("Size")]
		[Description("Vertical center of the font.")]
		public sbyte CenterY { get => (sbyte)this._header[FontCenterY]; set => this._header[FontCenterY] = (byte)value; }

		/// <summary>
		/// Width of the texture the font was made for, in pixels.
		/// </summary>
		[AccessModifiable()]
		[Category("Size")]
		[Description("Width of the texture the font was made for, in pixels.")]
		public int TextureWidth { get => this.GetPixels(FontPixelWidth); set => this.SetPixels(FontPixelWidth, value); }

		/// <summary>
		/// Height of the texture the font was made for, in pixels.
		/// </summary>
		[AccessModifiable()]
		[Category("Size")]
		[Description("Height of the texture the font was made for, in pixels.")]
		public int TextureHeight { get => this.GetPixels(FontPixelHeight); set => this.SetPixels(FontPixelHeight, value); }

		/// <summary>
		/// Characters of the font. They are sorted by their code when the font is written.
		/// </summary>
		[Category("Characters")]
		[Description("Characters of the font. They are sorted by their code when the font is written.")]
		[TypeConverter(typeof(ExpandableListConverter<FontGlyph>))]
		public List<FontGlyph> Glyphs { get; } = new List<FontGlyph>();

		/// <summary>
		/// Number of characters.
		/// </summary>
		[AccessModifiable()]
		[Category("Characters")]
		[Description("Number of characters.")]
		public int NumberOfGlyphs
		{
			get => this.Glyphs.Count;
			set
			{
				if (value < 0 || value > UInt16.MaxValue) throw new ArgumentOutOfRangeException(nameof(value), $"A font can have 0 to {UInt16.MaxValue} characters");
				this.Glyphs.Resize(value);
			}
		}

		#endregion

		#region Methods

		private void SetHeader(int offset, byte[] value) => value.CopyTo(this._header, offset);

		// the header has the size of a pixel as a part of the texture
		private int GetPixels(int offset)
		{
			var value = BitConverter.ToSingle(this._header, offset);
			return value > 0f && value <= 1f ? (int)Math.Round(1.0 / value) : 0;
		}

		private void SetPixels(int offset, int value)
		{
			if (value == this.GetPixels(offset)) return;
			if (value <= 0) throw new ArgumentOutOfRangeException(nameof(value), "The size of a texture has to be above 0");
			this.SetHeader(offset, BitConverter.GetBytes(1f / value));
		}

		/// <inheritdoc/>
		internal override string NameFromData() => RecordFields.GetString(this._header, 0, NameLength);

		/// <inheritdoc/>
		protected override bool Parse(byte[] data)
		{
			if (data.Length < HeaderSize) return false;

			this._header = data[..HeaderSize];
			this._raw = null;
			this.Glyphs.Clear();
			this._text = this._shape_header = Array.Empty<byte>();

			if (!this.ParseGlyphs(data))
			{
				this.Glyphs.Clear();
				this._raw = data[HeaderSize..];
			}

			return true;
		}

		private bool ParseGlyphs(byte[] data)
		{
			int count = BitConverter.ToUInt16(data, FontGlyphCount);
			var glyphs = BitConverter.ToInt32(data, FontGlyphs);
			var kernings = BitConverter.ToInt32(data, FontKernings);
			var end = HeaderSize + count * GlyphSize;

			if ((this.Flags & LongGlyphsFlag) == 0 || glyphs != HeaderSize - FontStart || end > data.Length) return false;

			var table = 0;
			var total = 0;

			if (kernings != 0)
			{
				if (kernings != end - FontStart || end + 4 > data.Length) return false;
				total = BitConverter.ToInt32(data, end);
				table = end + 4;
				if (total < 0 || total > (data.Length - table) / KerningSize) return false;
				end = table + total * KerningSize;
			}

			for (int loop = 0; loop < count; ++loop)
			{
				var offset = HeaderSize + loop * GlyphSize;
				var glyph = new FontGlyph()
				{
					Character = BitConverter.ToUInt16(data, offset),
					Width = data[offset + 0x02],
					Height = data[offset + 0x03],
					U = BitConverter.ToUInt16(data, offset + 0x04),
					V = BitConverter.ToUInt16(data, offset + 0x06),
					AdvanceY = (sbyte)data[offset + 0x08],
					OffsetX = (sbyte)data[offset + 0x09],
					OffsetY = (sbyte)data[offset + 0x0A],
					AdvanceX = BitConverter.ToInt16(data, offset + 0x0E),
				};

				int number = data[offset + 0x0B];
				int first = BitConverter.ToUInt16(data, offset + 0x0C);
				if (number > 0 && first + number > total) return false;

				for (int i = first; i < first + number; ++i)
				{
					glyph.Kernings.Add(new FontKerning()
					{
						PreviousCharacter = BitConverter.ToUInt16(data, table + i * KerningSize),
						Value = (sbyte)data[table + i * KerningSize + 2],
					});
				}

				this.Glyphs.Add(glyph);
			}

			// the texture header is at the end of the chunk, with its offset in the font header
			var shape = data.Length - ShapeHeaderSize;
			if (shape < end || BitConverter.ToInt32(data, FontShapeHeader) != shape - FontStart) shape = data.Length;

			var last = shape;
			while (last > end && data[last - 1] == 0) --last;
			this._text = data[end..last];
			this._shape_header = data[shape..];
			return true;
		}

		/// <inheritdoc/>
		protected override byte[] Build()
		{
			var header = (byte[])this._header.Clone();
			if (!this.KeepsLoadedName) RecordFields.SetString(header, 0, NameLength, this.CollectionName);

			if (this._raw != null)
			{
				if (this.Glyphs.Count > 0) throw new InvalidDataException($"The characters of the font {this.CollectionName} are in a format that cannot be changed");
				return header.Concat(this._raw).ToArray();
			}

			var glyphs = this.Glyphs.OrderBy(_ => _.Character).ToList();
			var total = glyphs.Sum(_ => _.Kernings.Count);

			if (glyphs.Count > UInt16.MaxValue) throw new InvalidDataException($"The font {this.CollectionName} has {glyphs.Count} characters; it can have {UInt16.MaxValue} at most");
			if (total > UInt16.MaxValue) throw new InvalidDataException($"The font {this.CollectionName} has {total} kerning entries; it can have {UInt16.MaxValue} at most");

			using var ms = new MemoryStream();
			using var bw = new BinaryWriter(ms);
			bw.Write(header);
			var first = 0;

			foreach (var glyph in glyphs)
			{
				var number = glyph.Kernings.Count;
				if (number > Byte.MaxValue) throw new InvalidDataException($"The character {glyph} of the font {this.CollectionName} has {number} kerning entries; it can have {Byte.MaxValue} at most");

				bw.Write(glyph.Character);
				bw.Write(glyph.Width);
				bw.Write(glyph.Height);
				bw.Write(glyph.U);
				bw.Write(glyph.V);
				bw.Write(glyph.AdvanceY);
				bw.Write(glyph.OffsetX);
				bw.Write(glyph.OffsetY);
				bw.Write((byte)number);
				bw.Write((ushort)(number == 0 ? 0 : first));
				bw.Write(glyph.AdvanceX);
				first += number;
			}

			var kernings = 0;

			if (total > 0)
			{
				kernings = (int)ms.Position - FontStart;
				bw.Write(total);

				foreach (var glyph in glyphs)
				{
					foreach (var kerning in glyph.Kernings)
					{
						bw.Write(kerning.PreviousCharacter);
						bw.Write(kerning.Value);
						bw.Write((byte)glyph.Character);
					}
				}
			}

			bw.Write(this._text);
			while (ms.Position % 0x10 != 0) bw.Write((byte)0);
			var shape = (int)ms.Position - FontStart;
			bw.Write(this._shape_header);

			var data = ms.ToArray();
			var length = data.Length - FontStart;
			var old = BitConverter.ToInt32(header, FontShape);

			// the size of the font file the font was made from, which also has the texture after this data
			BitConverter.GetBytes(BitConverter.ToInt32(header, FontSize) + length - old).CopyTo(data, FontSize);
			BitConverter.GetBytes((ushort)glyphs.Count).CopyTo(data, FontGlyphCount);
			BitConverter.GetBytes(kernings).CopyTo(data, FontKernings);
			BitConverter.GetBytes(length).CopyTo(data, FontShape);
			if (this._shape_header.Length > 0) BitConverter.GetBytes(shape).CopyTo(data, FontShapeHeader);
			return data;
		}

		/// <inheritdoc/>
		protected override void SetDefaults()
		{
			this._header = new byte[HeaderSize];
			Encoding.ASCII.GetBytes("FNTF").CopyTo(this._header, FontStart);
			this.SetHeader(FontSize, BitConverter.GetBytes(HeaderSize - FontStart));
			this.SetHeader(FontVersion, BitConverter.GetBytes((ushort)0x16E));
			this.SetHeader(FontFlags, BitConverter.GetBytes(0xC0009));
			this.SetHeader(FontGlyphs, BitConverter.GetBytes(HeaderSize - FontStart));
			this.SetHeader(FontShape, BitConverter.GetBytes(HeaderSize - FontStart));
			this.SetHeader(FontStart + 0x20, BitConverter.GetBytes(-1));
			this.SetHeader(FontStart + 0x2C, BitConverter.GetBytes(1f));
			this.SetHeader(FontStart + 0x30, BitConverter.GetBytes(0.5f));
			this.SetHeader(FontStart + 0x34, BitConverter.GetBytes(0.5f));
			this.SetHeader(FontStart + 0x38, BitConverter.GetBytes(1f));
			this.SetHeader(FontStart + 0x3C, BitConverter.GetBytes(1f));
			this.SetHeader(FontStart + 0x48, BitConverter.GetBytes(1));
			this.TextureWidth = 256;
			this.TextureHeight = 256;
			this.Height = 19;
			this.Ascent = 15;
			this.Descent = 4;
		}

		#endregion
	}
}
