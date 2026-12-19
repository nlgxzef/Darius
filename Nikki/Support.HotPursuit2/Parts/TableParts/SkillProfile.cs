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



namespace Nikki.Support.HotPursuit2.Parts.TableParts
{
	/// <summary>
	/// Driving of AI cars of one skill level (0 to 9).
	/// </summary>
	public class SkillProfile : RecordView
	{
		/// <summary>
		/// Size of the view in bytes.
		/// </summary>
		[Browsable(false)]
		public override int ViewSize => 0x1C;

		/// <summary>
		/// Cumulative chances of choosing each branch at a signpost.
		/// </summary>
		[Category("Route")]
		[Description("Cumulative chances of choosing each branch at a signpost.")]
		public ValueList SignpostChoiceChances => this.Floats(0x0, 3);

		/// <summary>
		/// Chance of avoiding another car.
		/// </summary>
		[AccessModifiable()]
		[Category("Route")]
		[Description("Chance of avoiding another car.")]
		public float AvoidCarChance { get => this.GetF32(0xC); set => this.SetF32(0xC, value); }

		/// <summary>
		/// Scale of the road speed the AI car aims for.
		/// </summary>
		[AccessModifiable()]
		[Category("Speed")]
		[Description("Scale of the road speed the AI car aims for.")]
		public float SpeedScale { get => this.GetF32(0x10); set => this.SetF32(0x10, value); }

		/// <summary>
		/// Catch-up is allowed only below this.
		/// </summary>
		[AccessModifiable()]
		[Category("Speed")]
		[Description("Catch-up is allowed only below this.")]
		public float CatchupSpeedLimit { get => this.GetF32(0x14); set => this.SetF32(0x14, value); }

		/// <summary>
		/// Random speed offset: up to twice this plus 1.
		/// </summary>
		[AccessModifiable()]
		[Category("Speed")]
		[Description("Random speed offset: up to twice this plus 1.")]
		public byte SpeedOffsetRange { get => this.GetU8(0x18); set => this.SetU8(0x18, value); }

		/// <summary>
		/// 0 in vanilla.
		/// </summary>
		[Browsable(false)]
		[Category("Unused")]
		[Description("0 in vanilla.")]
		public ValueList Padding19 => this.Bytes(0x19, 3);

		/// <summary>
		/// Returns the view as a string value.
		/// </summary>
		public override string ToString() => this.Label;
	}
}
