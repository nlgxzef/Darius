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
	/// Tachometer and speedometer of the HUD (0x50 bytes).
	/// </summary>
	public class CarHudInfo : RecordView
	{
		/// <summary>
		/// Size of the view in bytes.
		/// </summary>
		[Browsable(false)]
		public override int ViewSize => 0x50;

		/// <summary>
		/// True if the gauges use an overlay texture.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("True if the gauges use an overlay texture.")]
		public bool UseGaugeOverlay { get => this.GetU32(0x0) != 0; set => this.SetU32(0x0, value ? 1u : 0u); }

		/// <summary>
		/// Angle of the tachometer needle at 0 RPM.
		/// </summary>
		[AccessModifiable()]
		[Category("Tachometer")]
		[Description("Angle of the tachometer needle at 0 RPM.")]
		public float TachNeedleStartAngle { get => this.GetF32(0x4); set => this.SetF32(0x4, value); }

		/// <summary>
		/// Angle of the tachometer needle at the most RPM.
		/// </summary>
		[AccessModifiable()]
		[Category("Tachometer")]
		[Description("Angle of the tachometer needle at the most RPM.")]
		public float TachNeedleEndAngle { get => this.GetF32(0x8); set => this.SetF32(0x8, value); }

		/// <summary>
		/// 0 on every car.
		/// </summary>
		[AccessModifiable()]
		[Category("Unknown")]
		[Description("0 on every car.")]
		public float Unknown0C { get => this.GetF32(0xC); set => this.SetF32(0xC, value); }

		/// <summary>
		/// Most RPM of the tachometer texture.
		/// </summary>
		[AccessModifiable()]
		[Category("Tachometer")]
		[Description("Most RPM of the tachometer texture.")]
		public float TachMaxRPM { get => this.GetF32(0x10); set => this.SetF32(0x10, value); }

		/// <summary>
		/// X of the tachometer center.
		/// </summary>
		[AccessModifiable()]
		[Category("Tachometer")]
		[Description("X of the tachometer center.")]
		public short TachCenterX { get => this.GetS16(0x14); set => this.SetS16(0x14, value); }

		/// <summary>
		/// Y of the tachometer center.
		/// </summary>
		[AccessModifiable()]
		[Category("Tachometer")]
		[Description("Y of the tachometer center.")]
		public short TachCenterY { get => this.GetS16(0x16); set => this.SetS16(0x16, value); }

		/// <summary>
		/// Angle of the speedometer needle at the least speed, in mph.
		/// </summary>
		[AccessModifiable()]
		[Category("Speedometer")]
		[Description("Angle of the speedometer needle at the least speed, in mph.")]
		public float SpeedoNeedleStartAngleMph { get => this.GetF32(0x18); set => this.SetF32(0x18, value); }

		/// <summary>
		/// Angle of the speedometer needle at the most speed, in mph.
		/// </summary>
		[AccessModifiable()]
		[Category("Speedometer")]
		[Description("Angle of the speedometer needle at the most speed, in mph.")]
		public float SpeedoNeedleEndAngleMph { get => this.GetF32(0x1C); set => this.SetF32(0x1C, value); }

		/// <summary>
		/// Angle of the speedometer needle at the least speed, in km/h.
		/// </summary>
		[AccessModifiable()]
		[Category("Speedometer")]
		[Description("Angle of the speedometer needle at the least speed, in km/h.")]
		public float SpeedoNeedleStartAngleKmh { get => this.GetF32(0x20); set => this.SetF32(0x20, value); }

		/// <summary>
		/// Angle of the speedometer needle at the most speed, in km/h.
		/// </summary>
		[AccessModifiable()]
		[Category("Speedometer")]
		[Description("Angle of the speedometer needle at the most speed, in km/h.")]
		public float SpeedoNeedleEndAngleKmh { get => this.GetF32(0x24); set => this.SetF32(0x24, value); }

		/// <summary>
		/// Least speed of the speedometer in mph.
		/// </summary>
		[AccessModifiable()]
		[Category("Speedometer")]
		[Description("Least speed of the speedometer in mph.")]
		public float SpeedoMinMph { get => this.GetF32(0x28); set => this.SetF32(0x28, value); }

		/// <summary>
		/// Most speed of the speedometer in mph.
		/// </summary>
		[AccessModifiable()]
		[Category("Speedometer")]
		[Description("Most speed of the speedometer in mph.")]
		public float SpeedoMaxMph { get => this.GetF32(0x2C); set => this.SetF32(0x2C, value); }

		/// <summary>
		/// Least speed of the speedometer in km/h.
		/// </summary>
		[AccessModifiable()]
		[Category("Speedometer")]
		[Description("Least speed of the speedometer in km/h.")]
		public float SpeedoMinKmh { get => this.GetF32(0x30); set => this.SetF32(0x30, value); }

		/// <summary>
		/// Most speed of the speedometer in km/h.
		/// </summary>
		[AccessModifiable()]
		[Category("Speedometer")]
		[Description("Most speed of the speedometer in km/h.")]
		public float SpeedoMaxKmh { get => this.GetF32(0x34); set => this.SetF32(0x34, value); }

		/// <summary>
		/// X of the speedometer center.
		/// </summary>
		[AccessModifiable()]
		[Category("Speedometer")]
		[Description("X of the speedometer center.")]
		public short SpeedoCenterX { get => this.GetS16(0x38); set => this.SetS16(0x38, value); }

		/// <summary>
		/// Y of the speedometer center.
		/// </summary>
		[AccessModifiable()]
		[Category("Speedometer")]
		[Description("Y of the speedometer center.")]
		public short SpeedoCenterY { get => this.GetS16(0x3A); set => this.SetS16(0x3A, value); }

		/// <summary>
		/// X of the first digital readout.
		/// </summary>
		[AccessModifiable()]
		[Category("Readouts")]
		[Description("X of the first digital readout.")]
		public short ReadoutPosX { get => this.GetS16(0x3C); set => this.SetS16(0x3C, value); }

		/// <summary>
		/// Y of the first digital readout.
		/// </summary>
		[AccessModifiable()]
		[Category("Readouts")]
		[Description("Y of the first digital readout.")]
		public short ReadoutPosY { get => this.GetS16(0x3E); set => this.SetS16(0x3E, value); }

		/// <summary>
		/// X of the second digital readout.
		/// </summary>
		[AccessModifiable()]
		[Category("Readouts")]
		[Description("X of the second digital readout.")]
		public short Readout2PosX { get => this.GetS16(0x40); set => this.SetS16(0x40, value); }

		/// <summary>
		/// Y of the second digital readout.
		/// </summary>
		[AccessModifiable()]
		[Category("Readouts")]
		[Description("Y of the second digital readout.")]
		public short Readout2PosY { get => this.GetS16(0x42); set => this.SetS16(0x42, value); }

		/// <summary>
		/// 0 in vanilla.
		/// </summary>
		[Browsable(false)]
		[Category("Unused")]
		[Description("0 in vanilla.")]
		public ValueList Padding44 => this.Ints(0x44, 3);

		/// <summary>
		/// Returns the view as a string value.
		/// </summary>
		public override string ToString() => this.Label;
	}
}
