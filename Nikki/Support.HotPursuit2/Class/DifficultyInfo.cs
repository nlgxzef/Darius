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
using Nikki.Support.HotPursuit2.Framework;
using Nikki.Support.HotPursuit2.Parts.TableParts;



namespace Nikki.Support.HotPursuit2.Class
{
	/// <summary>
	/// Difficulty info: AI catch-up, skill profiles and opponent skills. The game reads one.
	/// </summary>
	public class DifficultyInfo : TableRecord
	{
		/// <summary>
		/// Size of the record in bytes.
		/// </summary>
		[Browsable(false)]
		public override int RecordSize => 0x3E0;

		/// <summary>
		/// Initializes new instance of <see cref="DifficultyInfo"/>.
		/// </summary>
		public DifficultyInfo() { }

		/// <summary>
		/// Initializes new instance of <see cref="DifficultyInfo"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="DifficultyInfoManager"/> to which this instance belongs to.</param>
		public DifficultyInfo(string CName, DifficultyInfoManager manager)
		{
			this.Manager = manager;
			this.SetDefaults();
			this.CollectionName = CName;
		}

		/// <summary>
		/// Boost by distance to the player car at skill 0: 7 points of distance and boost.
		/// </summary>
		[Category("Catch-up")]
		[Description("Boost by distance to the player car at skill 0: 7 points of distance and boost.")]
		public ValueList DistanceBoostGraphSkill0 => this.Floats(0x0, ValueList.Table(ValueList.Numbered("Point", 1, 7), "Distance", "Boost"));

		/// <summary>
		/// Boost by distance to the player car at skill 9: 7 points of distance and boost.
		/// </summary>
		[Category("Catch-up")]
		[Description("Boost by distance to the player car at skill 9: 7 points of distance and boost.")]
		public ValueList DistanceBoostGraphSkill9 => this.Floats(0x38, ValueList.Table(ValueList.Numbered("Point", 1, 7), "Distance", "Boost"));

		/// <summary>
		/// Position boost at skill 0, by places between the AI car and the player car (value number = difference + 9 when behind, + 8 otherwise).
		/// </summary>
		[Category("Catch-up")]
		[Description("Position boost at skill 0, by places between the AI car and the player car (value number = difference + 9 when behind, + 8 otherwise).")]
		public ValueList PositionBoostSkill0 => this.Floats(0x70, 16);

		/// <summary>
		/// Position boost at skill 9.
		/// </summary>
		[Category("Catch-up")]
		[Description("Position boost at skill 9.")]
		public ValueList PositionBoostSkill9 => this.Floats(0xB0, 16);

		/// <summary>
		/// Boost when the player is at least as fast, by AI position 1 to 8: skill 0 and skill 9 values.
		/// </summary>
		[Category("Catch-up")]
		[Description("Boost when the player is at least as fast, by AI position 1 to 8: skill 0 and skill 9 values.")]
		public ValueList SpeedRatioAboveBoost => this.Floats(0xF0, ValueList.Table(ValueList.Numbered("Position", 1, 8), "Skill0", "Skill9"));

		/// <summary>
		/// Boost when the player is slower, by AI position 1 to 8: skill 0 and skill 9 values.
		/// </summary>
		[Category("Catch-up")]
		[Description("Boost when the player is slower, by AI position 1 to 8: skill 0 and skill 9 values.")]
		public ValueList SpeedRatioBelowBoost => this.Floats(0x130, ValueList.Table(ValueList.Numbered("Position", 1, 8), "Skill0", "Skill9"));

		/// <summary>
		/// Scale of the position boost in easy races, by car class 0 to 4.
		/// </summary>
		[Category("Catch-up")]
		[Description("Scale of the position boost in easy races, by car class 0 to 4.")]
		public ValueList PositionBoostScaleEasy => this.Floats(0x288, ValueList.Numbered("Class", 0, 5));

		/// <summary>
		/// Scale of the position boost in medium races, by car class 0 to 4.
		/// </summary>
		[Category("Catch-up")]
		[Description("Scale of the position boost in medium races, by car class 0 to 4.")]
		public ValueList PositionBoostScaleMedium => this.Floats(0x29C, ValueList.Numbered("Class", 0, 5));

		/// <summary>
		/// Scale of the position boost in hard races, by car class 0 to 4.
		/// </summary>
		[Category("Catch-up")]
		[Description("Scale of the position boost in hard races, by car class 0 to 4.")]
		public ValueList PositionBoostScaleHard => this.Floats(0x2B0, ValueList.Numbered("Class", 0, 5));

		/// <summary>
		/// Two player catch-up: 4 points of distance and multiplier.
		/// </summary>
		[Category("Catch-up")]
		[Description("Two player catch-up: 4 points of distance and multiplier.")]
		public ValueList TwoPlayerCatchupGraph => this.Floats(0x3B4, ValueList.Table(ValueList.Numbered("Point", 1, 4), "Distance", "Multiplier"));

		/// <summary>
		/// Seconds between new random speed offsets.
		/// </summary>
		[AccessModifiable()]
		[Category("Catch-up")]
		[Description("Seconds between new random speed offsets.")]
		public float SpeedOffsetIntervalSeconds { get => this.GetF32(0x3D4); set => this.SetF32(0x3D4, value); }

		/// <summary>
		/// Seconds between boost recalculations.
		/// </summary>
		[AccessModifiable()]
		[Category("Catch-up")]
		[Description("Seconds between boost recalculations.")]
		public float BoostUpdateIntervalSeconds { get => this.GetF32(0x3D8); set => this.SetF32(0x3D8, value); }

		/// <summary>
		/// No boost when the distance to the player car is larger than this.
		/// </summary>
		[AccessModifiable()]
		[Category("Catch-up")]
		[Description("No boost when the distance to the player car is larger than this.")]
		public float MaxBoostDistance { get => this.GetF32(0x3DC); set => this.SetF32(0x3DC, value); }

		/// <summary>
		/// Cumulative chance of each AI skill 0 to 9 in easy races with cops.
		/// </summary>
		[Category("Opponents")]
		[Description("Cumulative chance of each AI skill 0 to 9 in easy races with cops.")]
		public ValueList OpponentSkillsCopsEasy => this.Floats(0x2C4, ValueList.Numbered("Skill", 0, 10));

		/// <summary>
		/// Cumulative chance of each AI skill 0 to 9 in medium races with cops.
		/// </summary>
		[Category("Opponents")]
		[Description("Cumulative chance of each AI skill 0 to 9 in medium races with cops.")]
		public ValueList OpponentSkillsCopsMedium => this.Floats(0x2EC, ValueList.Numbered("Skill", 0, 10));

		/// <summary>
		/// Cumulative chance of each AI skill 0 to 9 in hard races with cops.
		/// </summary>
		[Category("Opponents")]
		[Description("Cumulative chance of each AI skill 0 to 9 in hard races with cops.")]
		public ValueList OpponentSkillsCopsHard => this.Floats(0x314, ValueList.Numbered("Skill", 0, 10));

		/// <summary>
		/// Cumulative chance of each AI skill 0 to 9 in easy races without cops.
		/// </summary>
		[Category("Opponents")]
		[Description("Cumulative chance of each AI skill 0 to 9 in easy races without cops.")]
		public ValueList OpponentSkillsEasy => this.Floats(0x33C, ValueList.Numbered("Skill", 0, 10));

		/// <summary>
		/// Cumulative chance of each AI skill 0 to 9 in medium races without cops.
		/// </summary>
		[Category("Opponents")]
		[Description("Cumulative chance of each AI skill 0 to 9 in medium races without cops.")]
		public ValueList OpponentSkillsMedium => this.Floats(0x364, ValueList.Numbered("Skill", 0, 10));

		/// <summary>
		/// Cumulative chance of each AI skill 0 to 9 in hard races without cops.
		/// </summary>
		[Category("Opponents")]
		[Description("Cumulative chance of each AI skill 0 to 9 in hard races without cops.")]
		public ValueList OpponentSkillsHard => this.Floats(0x38C, ValueList.Numbered("Skill", 0, 10));

		/// <summary>
		/// Driving of each AI skill level.
		/// </summary>
		[Category("Skill Levels")]
		[Description("Driving of each AI skill level.")]
		[TypeConverter(typeof(ExpandableListConverter<SkillProfile>))]
		public List<SkillProfile> SkillProfiles => this.Views<SkillProfile>(0x170, 10, 0x1C, i => $"Skill{i}");


	}
}
