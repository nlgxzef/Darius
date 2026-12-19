using CoreExtensions.Conversions;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Support.Shared.Class;
using Nikki.Support.Shared.Framework;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;



namespace Nikki.Support.Underground1.Parts.TableParts
{
	/// <summary>
	/// A magazine headline.
	/// </summary>
	public class MagazineHeadline : RecordView
	{
		/// <summary>
		/// Size of the view in bytes.
		/// </summary>
		[Browsable(false)]
		public override int ViewSize => 0xA8;

		/// <summary>
		/// Headline text.
		/// </summary>
		[AccessModifiable()]
		[Category("Text")]
		[Description("Headline text.")]
		public string Headline { get => this.GetString(0x8, 64); set => this.SetString(0x8, 64, value); }

		/// <summary>
		/// Second part of the headline, after the car name, when IsTwoParts is true.
		/// </summary>
		[AccessModifiable()]
		[Category("Text")]
		[Description("Second part of the headline, after the car name, when IsTwoParts is true.")]
		public string HeadlineAfterCarName { get => this.GetString(0x48, 64); set => this.SetString(0x48, 64, value); }

		/// <summary>
		/// Hash of the headline (0xFFFFFFFF for an empty one).
		/// </summary>
		[AccessModifiable()]
		[Category("Text")]
		[Description("Hash of the headline (0xFFFFFFFF for an empty one).")]
		[TypeConverter(typeof(HexConverter))]
		public uint HeadlineHash { get => this.GetU32(0x88); set => this.SetU32(0x88, value); }

		/// <summary>
		/// True if the headline is for a specific car.
		/// </summary>
		[AccessModifiable()]
		[Category("Text")]
		[Description("True if the headline is for a specific car.")]
		public bool IsCarSpecific { get => this.GetU32(0x8C) != 0; set => this.SetU32(0x8C, value ? 1u : 0u); }

		/// <summary>
		/// True if the car name goes between the two parts.
		/// </summary>
		[AccessModifiable()]
		[Category("Text")]
		[Description("True if the car name goes between the two parts.")]
		public bool IsTwoParts { get => this.GetU32(0x90) != 0; set => this.SetU32(0x90, value ? 1u : 0u); }

		/// <summary>
		/// Horizontal position.
		/// </summary>
		[AccessModifiable()]
		[Category("Layout")]
		[Description("Horizontal position.")]
		public float PositionX { get => this.GetF32(0x94); set => this.SetF32(0x94, value); }

		/// <summary>
		/// Vertical position.
		/// </summary>
		[AccessModifiable()]
		[Category("Layout")]
		[Description("Vertical position.")]
		public float PositionY { get => this.GetF32(0x98); set => this.SetF32(0x98, value); }

		/// <summary>
		/// Horizontal scale.
		/// </summary>
		[AccessModifiable()]
		[Category("Layout")]
		[Description("Horizontal scale.")]
		public float ScaleX { get => this.GetF32(0x9C); set => this.SetF32(0x9C, value); }

		/// <summary>
		/// Vertical scale.
		/// </summary>
		[AccessModifiable()]
		[Category("Layout")]
		[Description("Vertical scale.")]
		public float ScaleY { get => this.GetF32(0xA0); set => this.SetF32(0xA0, value); }

		/// <summary>
		/// Red of the text color.
		/// </summary>
		[AccessModifiable()]
		[Category("Layout")]
		[Description("Red of the text color.")]
		public byte ColorRed { get => this.GetU8(0xA4); set => this.SetU8(0xA4, value); }

		/// <summary>
		/// Green of the text color.
		/// </summary>
		[AccessModifiable()]
		[Category("Layout")]
		[Description("Green of the text color.")]
		public byte ColorGreen { get => this.GetU8(0xA5); set => this.SetU8(0xA5, value); }

		/// <summary>
		/// Blue of the text color.
		/// </summary>
		[AccessModifiable()]
		[Category("Layout")]
		[Description("Blue of the text color.")]
		public byte ColorBlue { get => this.GetU8(0xA6); set => this.SetU8(0xA6, value); }

		/// <summary>
		/// Returns the view as a string value.
		/// </summary>
		public override string ToString() => this.Label;
	}
}
