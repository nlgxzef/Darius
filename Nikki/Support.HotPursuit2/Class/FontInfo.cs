using CoreExtensions.Conversions;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Support.HotPursuit2.Framework;
using Nikki.Support.HotPursuit2.Parts.FontParts;
using Nikki.Support.Shared.Class;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;



namespace Nikki.Support.HotPursuit2.Class
{
	/// <summary>
	/// <see cref="FontInfo"/> is a font of Hot Pursuit 2 (BCHUNK_FONTTHUG_INFO): its characters and their kerning.
	/// The font and its texture have the same name, and the file has only the hash of it.
	/// </summary>
	public class FontInfo : FontBase
	{
		#region Constants

		private const int HeaderSize = 0x14;
		private const int ChunkHeaderSize = 8; // the offsets in the header are from the start of the chunk
		private const int GlyphSize = 0x20;
		private const int KerningSize = 8;

		#endregion

		#region Fields

		private uint _key;

		#endregion

		#region Properties

		/// <summary>
		/// ID of the chunk of the font.
		/// </summary>
		[Browsable(false)]
		public override BinBlockID ChunkID => BinBlockID.FontInfo;

		/// <summary>
		/// Hash the game finds the font and its texture by: the bin hash of their name.
		/// </summary>
		[Category("Main")]
		[TypeConverter(typeof(HexConverter))]
		public uint BinKey => this.KeepsLoadedName ? this._key : RecordFields.StringToHash(this.CollectionName);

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
				if (value < 0 || value > 256) throw new ArgumentOutOfRangeException(nameof(value), "A font can have 0 to 256 characters");
				this.Glyphs.Resize(value);
			}
		}

		#endregion

		#region Main

		/// <summary>
		/// Initializes new instance of <see cref="FontInfo"/>.
		/// </summary>
		public FontInfo() { }

		/// <summary>
		/// Initializes new instance of <see cref="FontInfo"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="FontInfoManager"/> to which this instance belongs to.</param>
		public FontInfo(string CName, FontInfoManager manager) => this.MakeNew(CName, manager);

		#endregion

		#region Methods

		/// <inheritdoc/>
		internal override string NameFromData() => this._key == 0 ? "0x00000000" : RecordFields.HashToString(this._key);

		/// <inheritdoc/>
		protected override void SetDefaults() { }

		/// <inheritdoc/>
		protected override bool Parse(byte[] data)
		{
			if (data.Length < HeaderSize) return false;

			this.Glyphs.Clear();
			this._key = BitConverter.ToUInt32(data, 0x00);
			var count = BitConverter.ToInt32(data, 0x04);
			var total = BitConverter.ToInt32(data, 0x08);
			long glyphs = BitConverter.ToInt32(data, 0x0C) - ChunkHeaderSize;
			long kernings = BitConverter.ToInt32(data, 0x10) - ChunkHeaderSize;

			if (count < 0 || total < 0 || glyphs < HeaderSize || glyphs + (long)count * GlyphSize > data.Length) return false;
			if (total > 0 && (kernings < HeaderSize || kernings + (long)total * KerningSize > data.Length)) return false;

			for (int loop = 0; loop < count; ++loop)
			{
				var offset = (int)glyphs + loop * GlyphSize;
				var glyph = new FontGlyph()
				{
					Character = data[offset],
					U = BitConverter.ToSingle(data, offset + 0x04),
					V = BitConverter.ToSingle(data, offset + 0x08),
					Width = BitConverter.ToSingle(data, offset + 0x0C),
					Height = BitConverter.ToSingle(data, offset + 0x10),
					AdvanceX = BitConverter.ToSingle(data, offset + 0x14),
					OffsetX = BitConverter.ToSingle(data, offset + 0x18),
				};

				int number = BitConverter.ToInt16(data, offset + 0x02);
				var first = BitConverter.ToInt32(data, offset + 0x1C);
				if (number > 0 && (first < 0 || (long)first + number > total)) return false;

				for (int i = 0; i < number; ++i)
				{
					var position = (int)kernings + (first + i) * KerningSize;
					glyph.Kernings.Add(new FontKerning()
					{
						PreviousCharacter = data[position],
						Value = BitConverter.ToSingle(data, position + 4),
					});
				}

				this.Glyphs.Add(glyph);
			}

			return true;
		}

		/// <inheritdoc/>
		protected override byte[] Build()
		{
			var glyphs = this.Glyphs.OrderBy(_ => _.Character).ToList();

			using var ms = new MemoryStream();
			using var bw = new BinaryWriter(ms);
			bw.Write(this.BinKey);
			bw.Write(glyphs.Count);
			bw.Write(glyphs.Sum(_ => _.Kernings.Count));
			bw.Write(HeaderSize + ChunkHeaderSize);
			bw.Write(HeaderSize + ChunkHeaderSize + glyphs.Count * GlyphSize);
			var first = 0;

			foreach (var glyph in glyphs)
			{
				var number = glyph.Kernings.Count;
				if (number > Int16.MaxValue) throw new InvalidDataException($"The character {glyph} of the font {this.CollectionName} has {number} kerning entries; it can have {Int16.MaxValue} at most");

				bw.Write((short)glyph.Character);
				bw.Write((short)number);
				bw.Write(glyph.U);
				bw.Write(glyph.V);
				bw.Write(glyph.Width);
				bw.Write(glyph.Height);
				bw.Write(glyph.AdvanceX);
				bw.Write(glyph.OffsetX);
				bw.Write(number == 0 ? 0 : first);
				first += number;
			}

			foreach (var kerning in glyphs.SelectMany(_ => _.Kernings))
			{
				bw.Write((int)kerning.PreviousCharacter);
				bw.Write(kerning.Value);
			}

			return ms.ToArray();
		}

		#endregion
	}
}
