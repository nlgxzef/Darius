using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Support.Shared.Class;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;



namespace Nikki.Support.Shared.Parts.FontParts
{
	/// <summary>
	/// A character (RealFontOld::Glyph) of a font: where it is on the texture of the font and how it is placed.
	/// </summary>
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public class FontGlyph : SubPart
	{
		/// <summary>
		/// Unicode code of the character.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Unicode code of the character.")]
		public ushort Character { get; set; }

		/// <summary>
		/// The character itself, as text; setting it sets <see cref="Character"/>.
		/// </summary>
		[Category("Main")]
		[Description("The character itself. Type another one to change the code above.")]
		public string Symbol
		{
			get => FontBase.ShowCharacter(this.Character);
			set => this.Character = (ushort)FontBase.ReadSymbol(value, UInt16.MaxValue);
		}

		/// <summary>
		/// Left edge of the character on the texture, in pixels.
		/// </summary>
		[AccessModifiable()]
		[Category("Texture")]
		[Description("Left edge of the character on the texture, in pixels.")]
		public ushort U { get; set; }

		/// <summary>
		/// Top edge of the character on the texture, in pixels.
		/// </summary>
		[AccessModifiable()]
		[Category("Texture")]
		[Description("Top edge of the character on the texture, in pixels.")]
		public ushort V { get; set; }

		/// <summary>
		/// Width of the character on the texture, in pixels.
		/// </summary>
		[AccessModifiable()]
		[Category("Texture")]
		[Description("Width of the character on the texture, in pixels.")]
		public byte Width { get; set; }

		/// <summary>
		/// Height of the character on the texture, in pixels.
		/// </summary>
		[AccessModifiable()]
		[Category("Texture")]
		[Description("Height of the character on the texture, in pixels.")]
		public byte Height { get; set; }

		/// <summary>
		/// Pixels from where the character starts to where the next one starts.
		/// </summary>
		[AccessModifiable()]
		[Category("Placement")]
		[Description("Pixels from where the character starts to where the next one starts.")]
		public short AdvanceX { get; set; }

		/// <summary>
		/// Vertical advance of the character, in pixels.
		/// </summary>
		[AccessModifiable()]
		[Category("Placement")]
		[Description("Vertical advance of the character, in pixels.")]
		public sbyte AdvanceY { get; set; }

		/// <summary>
		/// Pixels the character is drawn to the right of where it starts.
		/// </summary>
		[AccessModifiable()]
		[Category("Placement")]
		[Description("Pixels the character is drawn to the right of where it starts.")]
		public sbyte OffsetX { get; set; }

		/// <summary>
		/// Pixels the character is drawn below the top of the line.
		/// </summary>
		[AccessModifiable()]
		[Category("Placement")]
		[Description("Pixels the character is drawn below the top of the line.")]
		public sbyte OffsetY { get; set; }

		/// <summary>
		/// Characters that move this one when they are before it.
		/// </summary>
		[Category("Placement")]
		[Description("Characters that move this one when they are before it.")]
		[TypeConverter(typeof(ExpandableListConverter<FontKerning>))]
		public List<FontKerning> Kernings { get; } = new List<FontKerning>();

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new FontGlyph();
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Clones values of another <see cref="SubPart"/>.
		/// </summary>
		/// <param name="other"><see cref="SubPart"/> to clone.</param>
		public override void CloneValuesFrom(SubPart other)
		{
			if (other is FontGlyph part && !ReferenceEquals(this, other))
			{

				this.Character = part.Character;
				this.U = part.U;
				this.V = part.V;
				this.Width = part.Width;
				this.Height = part.Height;
				this.AdvanceX = part.AdvanceX;
				this.AdvanceY = part.AdvanceY;
				this.OffsetX = part.OffsetX;
				this.OffsetY = part.OffsetY;
				this.Kernings.Clear();
				foreach (var kerning in part.Kernings) this.Kernings.Add((FontKerning)kerning.PlainCopy());

			}
		}

		/// <summary>
		/// Returns the character and its code.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString() => FontBase.DescribeCharacter(this.Character);
	}
}
