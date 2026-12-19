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
	/// Tires of an axle (TireInfo, 0x20 bytes).
	/// </summary>
	public class TireInfo : RecordView
	{
		/// <summary>
		/// Size of the view in bytes.
		/// </summary>
		[Browsable(false)]
		public override int ViewSize => 0x20;

		/// <summary>
		/// Slip angle in degrees at which the lateral force peaks.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Slip angle in degrees at which the lateral force peaks.")]
		public float MaxSlipAngle { get => this.GetF32(0x0); set => this.SetF32(0x0, value); }

		/// <summary>
		/// Divisor of the load in the lateral force.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Divisor of the load in the lateral force.")]
		public float LoadSensitivityDivisor { get => this.GetF32(0x4); set => this.SetF32(0x4, value); }

		/// <summary>
		/// Scale of the cornering stiffness.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Scale of the cornering stiffness.")]
		public float CorneringStiffnessScale { get => this.GetF32(0x8); set => this.SetF32(0x8, value); }

		/// <summary>
		/// Lateral grip.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Lateral grip.")]
		public float LateralGrip { get => this.GetF32(0xC); set => this.SetF32(0xC, value); }

		/// <summary>
		/// Longitudinal grip.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Longitudinal grip.")]
		public float LongitudinalGrip { get => this.GetF32(0x10); set => this.SetF32(0x10, value); }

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
