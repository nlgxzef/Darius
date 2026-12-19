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
	/// Tuning of AI cars of one skill level (0 to 9).
	/// </summary>
	public class AISkillLevel : RecordView
	{
		/// <summary>
		/// Size of the view in bytes.
		/// </summary>
		[Browsable(false)]
		public override int ViewSize => 0x54;

		/// <summary>
		/// Cumulative chances of choosing each branch at a signpost or shortcut.
		/// </summary>
		[Category("Route")]
		[Description("Cumulative chances of choosing each branch at a signpost or shortcut.")]
		public ValueList SignpostChances => this.Floats(0x0, 3);

		/// <summary>
		/// No reader found in UG1; UG2 uses this for avoiding obstacles.
		/// </summary>
		[AccessModifiable()]
		[Category("Route")]
		[Description("No reader found in UG1; UG2 uses this for avoiding obstacles.")]
		public float AvoidThreshold { get => this.GetF32(0xC); set => this.SetF32(0xC, value); }

		/// <summary>
		/// Cross traffic avoidance in drag races.
		/// </summary>
		[AccessModifiable()]
		[Category("Route")]
		[Description("Cross traffic avoidance in drag races.")]
		public float DragCrossTrafficAvoid { get => this.GetF32(0x10); set => this.SetF32(0x10, value); }

		/// <summary>
		/// Scale of the speed the AI car aims for.
		/// </summary>
		[AccessModifiable()]
		[Category("Speed")]
		[Description("Scale of the speed the AI car aims for.")]
		public float DesiredSpeedScale { get => this.GetF32(0x14); set => this.SetF32(0x14, value); }

		/// <summary>
		/// Lowest catch-up multiplier from the speed ratio.
		/// </summary>
		[AccessModifiable()]
		[Category("Speed")]
		[Description("Lowest catch-up multiplier from the speed ratio.")]
		public float CatchupMinFactor { get => this.GetF32(0x18); set => this.SetF32(0x18, value); }

		/// <summary>
		/// Seconds into the race before catch-up starts.
		/// </summary>
		[AccessModifiable()]
		[Category("Speed")]
		[Description("Seconds into the race before catch-up starts.")]
		public float CatchupStartTime { get => this.GetF32(0x4C); set => this.SetF32(0x4C, value); }

		/// <summary>
		/// Random lookahead or lane offset: up to this plus 1.
		/// </summary>
		[AccessModifiable()]
		[Category("Speed")]
		[Description("Random lookahead or lane offset: up to this plus 1.")]
		public byte LookaheadJitter { get => this.GetU8(0x50); set => this.SetU8(0x50, value); }

		/// <summary>
		/// Least start line reaction time, in seconds.
		/// </summary>
		[AccessModifiable()]
		[Category("Start")]
		[Description("Least start line reaction time, in seconds.")]
		public float StartReactionMin { get => this.GetF32(0x1C); set => this.SetF32(0x1C, value); }

		/// <summary>
		/// Most start line reaction time, in seconds.
		/// </summary>
		[AccessModifiable()]
		[Category("Start")]
		[Description("Most start line reaction time, in seconds.")]
		public float StartReactionMax { get => this.GetF32(0x20); set => this.SetF32(0x20, value); }

		/// <summary>
		/// No reader found. 0 in vanilla.
		/// </summary>
		[AccessModifiable()]
		[Category("Start")]
		[Description("No reader found. 0 in vanilla.")]
		public float Unknown24 { get => this.GetF32(0x24); set => this.SetF32(0x24, value); }

		/// <summary>
		/// No reader found. 0.01 in vanilla.
		/// </summary>
		[AccessModifiable()]
		[Category("Start")]
		[Description("No reader found. 0.01 in vanilla.")]
		public float Unknown28 { get => this.GetF32(0x28); set => this.SetF32(0x28, value); }

		/// <summary>
		/// Lower end of the start line and drag race RPM window.
		/// </summary>
		[AccessModifiable()]
		[Category("Start")]
		[Description("Lower end of the start line and drag race RPM window.")]
		public float StartRpmMin { get => this.GetF32(0x2C); set => this.SetF32(0x2C, value); }

		/// <summary>
		/// Upper end of the start line and drag race RPM window.
		/// </summary>
		[AccessModifiable()]
		[Category("Start")]
		[Description("Upper end of the start line and drag race RPM window.")]
		public float StartRpmMax { get => this.GetF32(0x30); set => this.SetF32(0x30, value); }

		/// <summary>
		/// Seconds between nitrous uses.
		/// </summary>
		[AccessModifiable()]
		[Category("Nitrous")]
		[Description("Seconds between nitrous uses.")]
		public float NitrousMinTimeBetweenUses { get => this.GetF32(0x34); set => this.SetF32(0x34, value); }

		/// <summary>
		/// Seconds between nitrous uses on the last lap.
		/// </summary>
		[AccessModifiable()]
		[Category("Nitrous")]
		[Description("Seconds between nitrous uses on the last lap.")]
		public float NitrousMinTimeBetweenUsesLastLap { get => this.GetF32(0x38); set => this.SetF32(0x38, value); }

		/// <summary>
		/// Least seconds nitrous stays on.
		/// </summary>
		[AccessModifiable()]
		[Category("Nitrous")]
		[Description("Least seconds nitrous stays on.")]
		public float NitrousMinOnTime { get => this.GetF32(0x3C); set => this.SetF32(0x3C, value); }

		/// <summary>
		/// Most seconds nitrous stays on.
		/// </summary>
		[AccessModifiable()]
		[Category("Nitrous")]
		[Description("Most seconds nitrous stays on.")]
		public float NitrousMaxOnTime { get => this.GetF32(0x40); set => this.SetF32(0x40, value); }

		/// <summary>
		/// Nitrous is used only above this gear plus 1.
		/// </summary>
		[AccessModifiable()]
		[Category("Nitrous")]
		[Description("Nitrous is used only above this gear plus 1.")]
		public byte NitrousGearThreshold { get => this.GetU8(0x51); set => this.SetU8(0x51, value); }

		/// <summary>
		/// True if the AI saves nitrous for the end of the last lap.
		/// </summary>
		[AccessModifiable()]
		[Category("Nitrous")]
		[Description("True if the AI saves nitrous for the end of the last lap.")]
		public bool NitrousConserve { get => this.GetU8(0x52) != 0; set => this.SetU8(0x52, (byte)(value ? 1 : 0)); }

		/// <summary>
		/// Least drift score of the AI.
		/// </summary>
		[AccessModifiable()]
		[Category("Drift")]
		[Description("Least drift score of the AI.")]
		public float DriftScoreMin { get => this.GetF32(0x44); set => this.SetF32(0x44, value); }

		/// <summary>
		/// Most drift score of the AI.
		/// </summary>
		[AccessModifiable()]
		[Category("Drift")]
		[Description("Most drift score of the AI.")]
		public float DriftScoreMax { get => this.GetF32(0x48); set => this.SetF32(0x48, value); }

		/// <summary>
		/// Returns the view as a string value.
		/// </summary>
		public override string ToString() => this.Label;
	}
}
