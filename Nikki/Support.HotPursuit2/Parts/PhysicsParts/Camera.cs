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
using Nikki.Support.HotPursuit2.Parts.PhysicsParts;
using Nikki.Support.HotPursuit2.Parts.TableParts;



namespace Nikki.Support.HotPursuit2.Parts.PhysicsParts
{
	/// <summary>
	/// A camera view (0x20 bytes).
	/// </summary>
	public class Camera : RecordView
	{
		/// <summary>
		/// Size of the view in bytes.
		/// </summary>
		[Browsable(false)]
		public override int ViewSize => 0x20;

		/// <summary>
		/// Type of the view.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Type of the view.")]
		public ePovType Type { get => (ePovType)this.GetS32(0x0); set => this.SetS32(0x0, (int)value); }

		/// <summary>
		/// Distance behind the car; negative is forward.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Distance behind the car; negative is forward.")]
		public float Distance { get => this.GetF32(0x4); set => this.SetF32(0x4, value); }

		/// <summary>
		/// Height of the camera.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Height of the camera.")]
		public float Height { get => this.GetF32(0x8); set => this.SetF32(0x8, value); }

		/// <summary>
		/// Sideways offset, such as the driver seat.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Sideways offset, such as the driver seat.")]
		public float LateralOffset { get => this.GetF32(0xC); set => this.SetF32(0xC, value); }

		/// <summary>
		/// Pitch angle (65536 is a full turn).
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Pitch angle (65536 is a full turn).")]
		public ushort Angle { get => this.GetU16(0x10); set => this.SetU16(0x10, value); }

		/// <summary>
		/// Most angle (65536 is a full turn).
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Most angle (65536 is a full turn).")]
		public ushort MaxAngle { get => this.GetU16(0x12); set => this.SetU16(0x12, value); }

		/// <summary>
		/// 0 in vanilla.
		/// </summary>
		[Browsable(false)]
		[Category("Unused")]
		[Description("0 in vanilla.")]
		public ValueList Padding14 => this.Ints(0x14, 3);

		/// <summary>
		/// Returns the view as a string value.
		/// </summary>
		public override string ToString() => this.Label;
	}
}
