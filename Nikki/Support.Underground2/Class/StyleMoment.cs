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
using Nikki.Support.Underground2.Framework;
using Nikki.Support.Underground2.Parts.TableParts;



namespace Nikki.Support.Underground2.Class
{
	/// <summary>
	/// A style moment: how the game scores one kind of style. The game reads exactly 39, each by its index (the moment type), so none can be added, removed or moved.
	/// </summary>
	public class StyleMoment : TableRecord
	{
		/// <summary>
		/// Size of the record in bytes.
		/// </summary>
		[Browsable(false)]
		public override int RecordSize => 0x30;

		/// <summary>
		/// Initializes new instance of <see cref="StyleMoment"/>.
		/// </summary>
		public StyleMoment() { }

		/// <summary>
		/// Initializes new instance of <see cref="StyleMoment"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="StyleMomentManager"/> to which this instance belongs to.</param>
		public StyleMoment(string CName, StyleMomentManager manager)
		{
			this.Manager = manager;
			this.SetDefaults();
			this.CollectionName = CName;
		}

		/// <summary>
		/// Language string hash of the name shown for the moment.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Language string hash of the name shown for the moment.")]
		public string NameLanguageHash { get => this.GetHash(0x0); set => this.SetHash(0x0, value); }

		/// <summary>
		/// Same as the index of the moment in vanilla; no reader found.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Same as the index of the moment in vanilla; no reader found.")]
		public byte MomentType { get => this.GetU8(0x4); set => this.SetU8(0x4, value); }

		/// <summary>
		/// Usually the index of the moment; 0 for the King of Drift level moments. No reader found.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Usually the index of the moment; 0 for the King of Drift level moments. No reader found.")]
		public byte GroupType { get => this.GetU8(0x5); set => this.SetU8(0x5, value); }

		/// <summary>
		/// True if the moment accumulates points while it lasts; false if it gives its points at once.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("True if the moment accumulates points while it lasts; false if it gives its points at once.")]
		public bool IsContinuous { get => this.GetU8(0x6) != 0; set => this.SetU8(0x6, (byte)(value ? 1 : 0)); }

		/// <summary>
		/// Race modes the moment happens in.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Race modes the moment happens in.")]
		public eStyleRaceMode RaceModes { get => (eStyleRaceMode)this.GetU8(0x7); set => this.SetU8(0x7, (byte)value); }

		/// <summary>
		/// Seconds the moment must last to count. For the King of Drift level moments it is the drift points needed.
		/// </summary>
		[AccessModifiable()]
		[Category("Timing")]
		[Description("Seconds the moment must last to count. For the King of Drift level moments it is the drift points needed.")]
		public float MinActiveTime { get => this.GetF32(0x8); set => this.SetF32(0x8, value); }

		/// <summary>
		/// Seconds without a new trigger after which the moment ends.
		/// </summary>
		[AccessModifiable()]
		[Category("Timing")]
		[Description("Seconds without a new trigger after which the moment ends.")]
		public float Timeout { get => this.GetF32(0xC); set => this.SetF32(0xC, value); }

		/// <summary>
		/// Points after which the moment completes; 0 for none.
		/// </summary>
		[AccessModifiable()]
		[Category("Points")]
		[Description("Points after which the moment completes; 0 for none.")]
		public float PointsLimit { get => this.GetF32(0x10); set => this.SetF32(0x10, value); }

		/// <summary>
		/// Limit of the accumulated points: positive caps the most, negative the least, 0 for none.
		/// </summary>
		[AccessModifiable()]
		[Category("Points")]
		[Description("Limit of the accumulated points: positive caps the most, negative the least, 0 for none.")]
		public float PointsClamp { get => this.GetF32(0x14); set => this.SetF32(0x14, value); }

		/// <summary>
		/// Points per second for continuous moments, points per trigger for the others. Negative values are penalties.
		/// </summary>
		[AccessModifiable()]
		[Category("Points")]
		[Description("Points per second for continuous moments, points per trigger for the others. Negative values are penalties.")]
		public float PointsRate { get => this.GetF32(0x28); set => this.SetF32(0x28, value); }

		/// <summary>
		/// Multiplier grows while it is below this.
		/// </summary>
		[AccessModifiable()]
		[Category("Points")]
		[Description("Multiplier grows while it is below this.")]
		public float MaxMultiplier { get => this.GetF32(0x18); set => this.SetF32(0x18, value); }

		/// <summary>
		/// Added to the multiplier each time the moment completes.
		/// </summary>
		[AccessModifiable()]
		[Category("Points")]
		[Description("Added to the multiplier each time the moment completes.")]
		public float MultiplierIncrement { get => this.GetF32(0x1C); set => this.SetF32(0x1C, value); }

		/// <summary>
		/// Times the moment can happen in a race; -1 for no limit.
		/// </summary>
		[AccessModifiable()]
		[Category("Points")]
		[Description("Times the moment can happen in a race; -1 for no limit.")]
		public sbyte MaxTriggers { get => this.GetS8(0x2C); set => this.SetS8(0x2C, value); }

		/// <summary>
		/// No reader found. 0.5 for the first moment, 1 for the others in vanilla.
		/// </summary>
		[AccessModifiable()]
		[Category("Unknown")]
		[Description("No reader found. 0.5 for the first moment, 1 for the others in vanilla.")]
		public float Unknown20 { get => this.GetF32(0x20); set => this.SetF32(0x20, value); }

		/// <summary>
		/// No reader found. 0.5 for the first moment, 1 for the others in vanilla.
		/// </summary>
		[AccessModifiable()]
		[Category("Unknown")]
		[Description("No reader found. 0.5 for the first moment, 1 for the others in vanilla.")]
		public float Unknown24 { get => this.GetF32(0x24); set => this.SetF32(0x24, value); }

		/// <summary>
		/// No reader found. -1 in vanilla.
		/// </summary>
		[AccessModifiable()]
		[Category("Unknown")]
		[Description("No reader found. -1 in vanilla.")]
		public sbyte Unknown2D { get => this.GetS8(0x2D); set => this.SetS8(0x2D, value); }


	}
}
