using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Support.Shared.Class;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;



namespace Nikki.Support.HotPursuit2.Parts.FontParts
{
	/// <summary>
	/// A character (tTTGlyph) of a font: where it is on the texture of the font and how it is placed.
	/// </summary>
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public class FontGlyph : SubPart
	{
		/// <summary>
		/// Code of the character.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Code of the character.")]
		public byte Character { get; set; }

		/// <summary>
		/// The character itself, as text; setting it sets <see cref="Character"/>.
		/// </summary>
		[Category("Main")]
		[Description("The character itself. Type another one to change the code above.")]
		public string Symbol
		{
			get => FontBase.ShowCharacter(this.Character);
			set => this.Character = (byte)FontBase.ReadSymbol(value, Byte.MaxValue);
		}

		/// <summary>
		/// Left edge of the character on the texture, in pixels.
		/// </summary>
		[AccessModifiable()]
		[Category("Texture")]
		[Description("Left edge of the character on the texture, in pixels.")]
		public float U { get; set; }

		/// <summary>
		/// Top edge of the character on the texture, in pixels.
		/// </summary>
		[AccessModifiable()]
		[Category("Texture")]
		[Description("Top edge of the character on the texture, in pixels.")]
		public float V { get; set; }

		/// <summary>
		/// Width of the character on the texture, in pixels.
		/// </summary>
		[AccessModifiable()]
		[Category("Texture")]
		[Description("Width of the character on the texture, in pixels.")]
		public float Width { get; set; }

		/// <summary>
		/// Height of the character on the texture, in pixels.
		/// </summary>
		[AccessModifiable()]
		[Category("Texture")]
		[Description("Height of the character on the texture, in pixels.")]
		public float Height { get; set; }

		/// <summary>
		/// Pixels from where the character starts to where the next one starts.
		/// </summary>
		[AccessModifiable()]
		[Category("Placement")]
		[Description("Pixels from where the character starts to where the next one starts.")]
		public float AdvanceX { get; set; }

		/// <summary>
		/// Space to the left of the character, in pixels. The text drawing code of the PS2 version does not read it.
		/// </summary>
		[AccessModifiable()]
		[Category("Placement")]
		[Description("Space to the left of the character, in pixels. The text drawing code of the PS2 version does not read it.")]
		public float OffsetX { get; set; }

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
				this.OffsetX = part.OffsetX;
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
