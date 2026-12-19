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
	/// A kerning entry (FontKern) of a character of a font: how far the character moves when it follows another one.
	/// </summary>
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public class FontKerning : SubPart
	{
		/// <summary>
		/// Code of the character before this one.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Code of the character before this one.")]
		public ushort PreviousCharacter { get; set; }

		/// <summary>
		/// Pixels added to the distance between the two characters.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Pixels added to the distance between the two characters.")]
		public sbyte Value { get; set; }

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new FontKerning();
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Clones values of another <see cref="SubPart"/>.
		/// </summary>
		/// <param name="other"><see cref="SubPart"/> to clone.</param>
		public override void CloneValuesFrom(SubPart other)
		{
			if (other is FontKerning part && !ReferenceEquals(this, other))
			{

				this.PreviousCharacter = part.PreviousCharacter;
				this.Value = part.Value;

			}
		}

		/// <summary>
		/// Returns the character before and the value of the entry.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString() => $"After {FontBase.DescribeCharacter(this.PreviousCharacter)}: {this.Value}";
	}
}
