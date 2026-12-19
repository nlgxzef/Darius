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
	/// Steering, brakes, yaw and top speed (ControlInfo, 0x30 bytes).
	/// </summary>
	public class ControlInfo : RecordView
	{
		/// <summary>
		/// Size of the view in bytes.
		/// </summary>
		[Browsable(false)]
		public override int ViewSize => 0x30;

		/// <summary>
		/// Scale of the steering.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Scale of the steering.")]
		public float Steering { get => this.GetF32(0x0); set => this.SetF32(0x0, value); }

		/// <summary>
		/// Strength of the brakes.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Strength of the brakes.")]
		public float Brake { get => this.GetF32(0x4); set => this.SetF32(0x4, value); }

		/// <summary>
		/// Strength of the handbrake.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Strength of the handbrake.")]
		public float EBrake { get => this.GetF32(0x8); set => this.SetF32(0x8, value); }

		/// <summary>
		/// Share of the brakes on the front wheels (0.5, 0.6 or 0.65); the rear wheels get the rest. The game never calls the code that reads it.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Share of the brakes on the front wheels (0.5, 0.6 or 0.65); the rear wheels get the rest. The game never calls the code that reads it.")]
		public float FrontBrakeBias { get => this.GetF32(0xC); set => this.SetF32(0xC, value); }

		/// <summary>
		/// First yaw friction boost value.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("First yaw friction boost value.")]
		public float YawFrictionBoostA { get => this.GetF32(0x10); set => this.SetF32(0x10, value); }

		/// <summary>
		/// Second yaw friction boost value.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Second yaw friction boost value.")]
		public float YawFrictionBoostB { get => this.GetF32(0x14); set => this.SetF32(0x14, value); }

		/// <summary>
		/// Most yaw moment.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Most yaw moment.")]
		public float MaxZMoment { get => this.GetF32(0x18); set => this.SetF32(0x18, value); }

		/// <summary>
		/// Most yaw moment in the alternate state; 0 means 20.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Most yaw moment in the alternate state; 0 means 20.")]
		public float MaxZMomentAlt { get => this.GetF32(0x1C); set => this.SetF32(0x1C, value); }

		/// <summary>
		/// Top speed in mph: speed limiter and the car select screen.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Top speed in mph: speed limiter and the car select screen.")]
		public float TopSpeedMph { get => this.GetF32(0x20); set => this.SetF32(0x20, value); }

		/// <summary>
		/// 0 in vanilla.
		/// </summary>
		[Browsable(false)]
		[Category("Unused")]
		[Description("0 in vanilla.")]
		public ValueList Padding24 => this.Ints(0x24, 3);

		/// <summary>
		/// Returns the view as a string value.
		/// </summary>
		public override string ToString() => this.Label;
	}
}
