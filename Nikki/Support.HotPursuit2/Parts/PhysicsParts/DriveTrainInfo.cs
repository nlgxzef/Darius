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
	/// Clutch, final drives and gears (DriveTrainInfo, 0x40 bytes).
	/// </summary>
	public class DriveTrainInfo : RecordView
	{
		/// <summary>
		/// Size of the view in bytes.
		/// </summary>
		[Browsable(false)]
		public override int ViewSize => 0x40;

		/// <summary>
		/// Shift point between idle and red line RPM.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Shift point between idle and red line RPM.")]
		public float ShiftPointBlend { get => this.GetF32(0x0); set => this.SetF32(0x0, value); }

		/// <summary>
		/// 500 on every car. No reader found.
		/// </summary>
		[AccessModifiable()]
		[Category("Unknown")]
		[Description("500 on every car. No reader found.")]
		public float Unknown04 { get => this.GetF32(0x4); set => this.SetF32(0x4, value); }

		/// <summary>
		/// Final drive ratio of the front wheels.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Final drive ratio of the front wheels.")]
		public float FinalDriveFront { get => this.GetF32(0x8); set => this.SetF32(0x8, value); }

		/// <summary>
		/// Final drive ratio of the rear wheels.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Final drive ratio of the rear wheels.")]
		public float FinalDriveRear { get => this.GetF32(0xC); set => this.SetF32(0xC, value); }

		/// <summary>
		/// Part of the torque going to the rear wheels: 1 is rear wheel drive, 0 front wheel drive.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Part of the torque going to the rear wheels: 1 is rear wheel drive, 0 front wheel drive.")]
		public float TorqueSplit { get => this.GetF32(0x10); set => this.SetF32(0x10, value); }

		/// <summary>
		/// Strength of the clutch.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Strength of the clutch.")]
		public float ClutchStrength { get => this.GetF32(0x14); set => this.SetF32(0x14, value); }

		/// <summary>
		/// Number of forward gears.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Number of forward gears.")]
		public int NumGears { get => this.GetS32(0x18); set => this.SetS32(0x18, value); }

		/// <summary>
		/// Speed of the clutch.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Speed of the clutch.")]
		public float ClutchRate { get => this.GetF32(0x1C); set => this.SetF32(0x1C, value); }

		/// <summary>
		/// Gear ratio of reverse.
		/// </summary>
		[AccessModifiable()]
		[Category("Gears")]
		[Description("Gear ratio of reverse.")]
		public float GearRatioR { get => this.GetF32(0x20); set => this.SetF32(0x20, value); }

		/// <summary>
		/// Gear ratio of neutral.
		/// </summary>
		[AccessModifiable()]
		[Category("Gears")]
		[Description("Gear ratio of neutral.")]
		public float GearRatioN { get => this.GetF32(0x24); set => this.SetF32(0x24, value); }

		/// <summary>
		/// Gear ratio of gear 1.
		/// </summary>
		[AccessModifiable()]
		[Category("Gears")]
		[Description("Gear ratio of gear 1.")]
		public float GearRatio1 { get => this.GetF32(0x28); set => this.SetF32(0x28, value); }

		/// <summary>
		/// Gear ratio of gear 2.
		/// </summary>
		[AccessModifiable()]
		[Category("Gears")]
		[Description("Gear ratio of gear 2.")]
		public float GearRatio2 { get => this.GetF32(0x2C); set => this.SetF32(0x2C, value); }

		/// <summary>
		/// Gear ratio of gear 3.
		/// </summary>
		[AccessModifiable()]
		[Category("Gears")]
		[Description("Gear ratio of gear 3.")]
		public float GearRatio3 { get => this.GetF32(0x30); set => this.SetF32(0x30, value); }

		/// <summary>
		/// Gear ratio of gear 4.
		/// </summary>
		[AccessModifiable()]
		[Category("Gears")]
		[Description("Gear ratio of gear 4.")]
		public float GearRatio4 { get => this.GetF32(0x34); set => this.SetF32(0x34, value); }

		/// <summary>
		/// Gear ratio of gear 5.
		/// </summary>
		[AccessModifiable()]
		[Category("Gears")]
		[Description("Gear ratio of gear 5.")]
		public float GearRatio5 { get => this.GetF32(0x38); set => this.SetF32(0x38, value); }

		/// <summary>
		/// Gear ratio of gear 6.
		/// </summary>
		[AccessModifiable()]
		[Category("Gears")]
		[Description("Gear ratio of gear 6.")]
		public float GearRatio6 { get => this.GetF32(0x3C); set => this.SetF32(0x3C, value); }

		/// <summary>
		/// Returns the view as a string value.
		/// </summary>
		public override string ToString() => this.Label;
	}
}
