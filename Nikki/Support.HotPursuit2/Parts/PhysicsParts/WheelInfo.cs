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
	/// Placement and size of a wheel (WheelInfo, 0x20 bytes).
	/// </summary>
	public class WheelInfo : RecordView
	{
		/// <summary>
		/// Size of the view in bytes.
		/// </summary>
		[Browsable(false)]
		public override int ViewSize => 0x20;

		/// <summary>
		/// Position of the wheel, forward.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Position of the wheel, forward.")]
		public float PositionX { get => this.GetF32(0x0); set => this.SetF32(0x0, value); }

		/// <summary>
		/// Position of the wheel, lateral.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Position of the wheel, lateral.")]
		public float PositionY { get => this.GetF32(0x4); set => this.SetF32(0x4, value); }

		/// <summary>
		/// Position of the wheel, up.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Position of the wheel, up.")]
		public float PositionZ { get => this.GetF32(0x8); set => this.SetF32(0x8, value); }

		/// <summary>
		/// Radius of the wheel.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Radius of the wheel.")]
		public float Radius { get => this.GetF32(0xC); set => this.SetF32(0xC, value); }

		/// <summary>
		/// Width of the wheel, for its skid marks.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Width of the wheel, for its skid marks.")]
		public float Width { get => this.GetF32(0x10); set => this.SetF32(0x10, value); }

		/// <summary>
		/// Number of the wheel: 0 front left, 1 front right, 2 rear right, 3 rear left. 0 and 1 steer, 2 and 3 are driven.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Number of the wheel: 0 front left, 1 front right, 2 rear right, 3 rear left. 0 and 1 steer, 2 and 3 are driven.")]
		public int WheelNumber { get => this.GetS32(0x14); set => this.SetS32(0x14, value); }

		/// <summary>
		/// Mirrored between left and right wheels, such as -0.01 and 0.01. No reader found.
		/// </summary>
		[AccessModifiable()]
		[Category("Unknown")]
		[Description("Mirrored between left and right wheels, such as -0.01 and 0.01. No reader found.")]
		public float Unknown18 { get => this.GetF32(0x18); set => this.SetF32(0x18, value); }

		/// <summary>
		/// 0 in vanilla.
		/// </summary>
		[Browsable(false)]
		[Category("Unused")]
		[Description("0 in vanilla.")]
		public uint Padding1C { get => this.GetU32(0x1C); set => this.SetU32(0x1C, value); }

		/// <summary>
		/// Returns the view as a string value.
		/// </summary>
		public override string ToString() => this.Label;
	}
}
