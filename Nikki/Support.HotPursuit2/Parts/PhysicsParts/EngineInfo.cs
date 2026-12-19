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
	/// RPM, inertia and torque (EngineInfo, 0x40 bytes).
	/// </summary>
	public class EngineInfo : RecordView
	{
		/// <summary>
		/// Size of the view in bytes.
		/// </summary>
		[Browsable(false)]
		public override int ViewSize => 0x40;

		/// <summary>
		/// Idle RPM.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Idle RPM.")]
		public float IdleRPM { get => this.GetF32(0x0); set => this.SetF32(0x0, value); }

		/// <summary>
		/// Red line RPM.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Red line RPM.")]
		public float RedLineRPM { get => this.GetF32(0x4); set => this.SetF32(0x4, value); }

		/// <summary>
		/// Most RPM.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Most RPM.")]
		public float MaxRPM { get => this.GetF32(0x8); set => this.SetF32(0x8, value); }

		/// <summary>
		/// Inertia of the engine.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Inertia of the engine.")]
		public float MomentOfInertia { get => this.GetF32(0xC); set => this.SetF32(0xC, value); }

		/// <summary>
		/// Torque curve, point 1 of 9 from idle to the most RPM.
		/// </summary>
		[AccessModifiable()]
		[Category("Torque")]
		[Description("Torque curve, point 1 of 9 from idle to the most RPM.")]
		public float TorqueCurve1 { get => this.GetF32(0x10); set => this.SetF32(0x10, value); }

		/// <summary>
		/// Torque curve, point 2 of 9 from idle to the most RPM.
		/// </summary>
		[AccessModifiable()]
		[Category("Torque")]
		[Description("Torque curve, point 2 of 9 from idle to the most RPM.")]
		public float TorqueCurve2 { get => this.GetF32(0x14); set => this.SetF32(0x14, value); }

		/// <summary>
		/// Torque curve, point 3 of 9 from idle to the most RPM.
		/// </summary>
		[AccessModifiable()]
		[Category("Torque")]
		[Description("Torque curve, point 3 of 9 from idle to the most RPM.")]
		public float TorqueCurve3 { get => this.GetF32(0x18); set => this.SetF32(0x18, value); }

		/// <summary>
		/// Torque curve, point 4 of 9 from idle to the most RPM.
		/// </summary>
		[AccessModifiable()]
		[Category("Torque")]
		[Description("Torque curve, point 4 of 9 from idle to the most RPM.")]
		public float TorqueCurve4 { get => this.GetF32(0x1C); set => this.SetF32(0x1C, value); }

		/// <summary>
		/// Torque curve, point 5 of 9 from idle to the most RPM.
		/// </summary>
		[AccessModifiable()]
		[Category("Torque")]
		[Description("Torque curve, point 5 of 9 from idle to the most RPM.")]
		public float TorqueCurve5 { get => this.GetF32(0x20); set => this.SetF32(0x20, value); }

		/// <summary>
		/// Torque curve, point 6 of 9 from idle to the most RPM.
		/// </summary>
		[AccessModifiable()]
		[Category("Torque")]
		[Description("Torque curve, point 6 of 9 from idle to the most RPM.")]
		public float TorqueCurve6 { get => this.GetF32(0x24); set => this.SetF32(0x24, value); }

		/// <summary>
		/// Torque curve, point 7 of 9 from idle to the most RPM.
		/// </summary>
		[AccessModifiable()]
		[Category("Torque")]
		[Description("Torque curve, point 7 of 9 from idle to the most RPM.")]
		public float TorqueCurve7 { get => this.GetF32(0x28); set => this.SetF32(0x28, value); }

		/// <summary>
		/// Torque curve, point 8 of 9 from idle to the most RPM.
		/// </summary>
		[AccessModifiable()]
		[Category("Torque")]
		[Description("Torque curve, point 8 of 9 from idle to the most RPM.")]
		public float TorqueCurve8 { get => this.GetF32(0x2C); set => this.SetF32(0x2C, value); }

		/// <summary>
		/// Torque curve, point 9 of 9 from idle to the most RPM.
		/// </summary>
		[AccessModifiable()]
		[Category("Torque")]
		[Description("Torque curve, point 9 of 9 from idle to the most RPM.")]
		public float TorqueCurve9 { get => this.GetF32(0x30); set => this.SetF32(0x30, value); }

		/// <summary>
		/// Engine braking curve, point 1 of 3.
		/// </summary>
		[AccessModifiable()]
		[Category("Torque")]
		[Description("Engine braking curve, point 1 of 3.")]
		public float EngineBraking1 { get => this.GetF32(0x34); set => this.SetF32(0x34, value); }

		/// <summary>
		/// Engine braking curve, point 2 of 3.
		/// </summary>
		[AccessModifiable()]
		[Category("Torque")]
		[Description("Engine braking curve, point 2 of 3.")]
		public float EngineBraking2 { get => this.GetF32(0x38); set => this.SetF32(0x38, value); }

		/// <summary>
		/// Engine braking curve, point 3 of 3.
		/// </summary>
		[AccessModifiable()]
		[Category("Torque")]
		[Description("Engine braking curve, point 3 of 3.")]
		public float EngineBraking3 { get => this.GetF32(0x3C); set => this.SetF32(0x3C, value); }

		/// <summary>
		/// Returns the view as a string value.
		/// </summary>
		public override string ToString() => this.Label;
	}
}
