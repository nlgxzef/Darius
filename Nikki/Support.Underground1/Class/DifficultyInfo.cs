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
using Nikki.Support.Underground1.Framework;
using Nikki.Support.Underground1.Parts.TableParts;



namespace Nikki.Support.Underground1.Class
{
	/// <summary>
	/// Difficulty info: AI tuning, catch-up and skill levels. The game reads one.
	/// </summary>
	public class DifficultyInfo : TableRecord
	{
		/// <summary>
		/// Size of the record in bytes.
		/// </summary>
		[Browsable(false)]
		public override int RecordSize => 0x82C;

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
		/// Position boost at skill 0, by places between the AI car and the player car (value number = difference + 9 when behind, + 8 otherwise).
		/// </summary>
		[Category("Catch-up")]
		[Description("Position boost at skill 0, by places between the AI car and the player car (value number = difference + 9 when behind, + 8 otherwise).")]
		public ValueList PositionBoostSkill0 => this.Floats(0x2C0, 16);

		/// <summary>
		/// Position boost at skill 9.
		/// </summary>
		[Category("Catch-up")]
		[Description("Position boost at skill 9.")]
		public ValueList PositionBoostSkill9 => this.Floats(0x300, 16);

		/// <summary>
		/// Speed ratio catch-up scale when the player is faster: skill 0 and skill 9 values for player positions 1 to 4.
		/// </summary>
		[Category("Catch-up")]
		[Description("Speed ratio catch-up scale when the player is faster: skill 0 and skill 9 values for player positions 1 to 4.")]
		public ValueList SpeedRatioScaleFast => this.Floats(0x340, ValueList.Table(ValueList.Numbered("Position", 1, 4), "Skill0", "Skill9"));

		/// <summary>
		/// Speed ratio catch-up scale when the player is slower: skill 0 and skill 9 values for player positions 1 to 4.
		/// </summary>
		[Category("Catch-up")]
		[Description("Speed ratio catch-up scale when the player is slower: skill 0 and skill 9 values for player positions 1 to 4.")]
		public ValueList SpeedRatioScaleSlow => this.Floats(0x360, ValueList.Table(ValueList.Numbered("Position", 1, 4), "Skill0", "Skill9"));

		/// <summary>
		/// Distances of the 4 points of the car catch-up multiplier curve.
		/// </summary>
		[Category("Catch-up")]
		[Description("Distances of the 4 points of the car catch-up multiplier curve.")]
		public ValueList CatchupCurveDistances => this.Floats(0x800, 4, 8);

		/// <summary>
		/// Multipliers of the 4 points of the car catch-up multiplier curve.
		/// </summary>
		[Category("Catch-up")]
		[Description("Multipliers of the 4 points of the car catch-up multiplier curve.")]
		public ValueList CatchupCurveMultipliers => this.Floats(0x804, 4, 8);

		/// <summary>
		/// No boost when the distance to the player car is larger than this.
		/// </summary>
		[AccessModifiable()]
		[Category("Catch-up")]
		[Description("No boost when the distance to the player car is larger than this.")]
		public float MaxBoostDistance { get => this.GetF32(0x828); set => this.SetF32(0x828, value); }

		/// <summary>
		/// Seconds between boost recalculations.
		/// </summary>
		[AccessModifiable()]
		[Category("Catch-up")]
		[Description("Seconds between boost recalculations.")]
		public float BoostRecalcInterval { get => this.GetF32(0x824); set => this.SetF32(0x824, value); }

		/// <summary>
		/// Seconds between new random lookahead offsets.
		/// </summary>
		[AccessModifiable()]
		[Category("Catch-up")]
		[Description("Seconds between new random lookahead offsets.")]
		public float LookaheadJitterInterval { get => this.GetF32(0x820); set => this.SetF32(0x820, value); }

		/// <summary>
		/// No reader in UG1 (UG2 uses it per race difficulty and player car class).
		/// </summary>
		[Category("Unused")]
		[Description("No reader in UG1 (UG2 uses it per race difficulty and player car class).")]
		public ValueList PlayerCarClassScale => this.Floats(0x6E0, ValueList.Table(ValueList.Numbered("Difficulty", 0, 3), ValueList.Numbered("Class", 0, 4)));

		/// <summary>
		/// Cumulative chance of each AI skill level 0 to 9 against weak opponents.
		/// </summary>
		[Category("Skill Levels")]
		[Description("Cumulative chance of each AI skill level 0 to 9 against weak opponents.")]
		public ValueList SkillLevelChancesWeak => this.Floats(0x788, ValueList.Numbered("Skill", 0, 10));

		/// <summary>
		/// Cumulative chance of each AI skill level 0 to 9 against medium opponents.
		/// </summary>
		[Category("Skill Levels")]
		[Description("Cumulative chance of each AI skill level 0 to 9 against medium opponents.")]
		public ValueList SkillLevelChancesMedium => this.Floats(0x7B0, ValueList.Numbered("Skill", 0, 10));

		/// <summary>
		/// Cumulative chance of each AI skill level 0 to 9 against strong opponents.
		/// </summary>
		[Category("Skill Levels")]
		[Description("Cumulative chance of each AI skill level 0 to 9 against strong opponents.")]
		public ValueList SkillLevelChancesStrong => this.Floats(0x7D8, ValueList.Numbered("Skill", 0, 10));

		/// <summary>
		/// First set of skill level chances, which the game does not read.
		/// </summary>
		[Category("Unused")]
		[Description("First set of skill level chances, which the game does not read.")]
		public ValueList SkillLevelChancesUnused => this.Floats(0x710, ValueList.Table(new[] { "Weak", "Medium", "Strong" }, ValueList.Numbered("Skill", 0, 10)));

		/// <summary>
		/// Boost by distance to the player car, at skill 0 and 9, by lap class (0 for races without laps) and race type group.
		/// </summary>
		[Category("Catch-up")]
		[Description("Boost by distance to the player car, at skill 0 and 9, by lap class (0 for races without laps) and race type group.")]
		[TypeConverter(typeof(ExpandableListConverter<BoostCurve>))]
		public List<BoostCurve> DistanceBoostCurves => this.Views<BoostCurve>(0x0, 8, 0x58, i => $"Skill{(i >> 2 == 0 ? 0 : 9)}_LapClass{(i >> 1) & 1}_RaceGroup{i & 1}");

		/// <summary>
		/// Tuning of each AI skill level.
		/// </summary>
		[Category("Skill Levels")]
		[Description("Tuning of each AI skill level.")]
		[TypeConverter(typeof(ExpandableListConverter<AISkillLevel>))]
		public List<AISkillLevel> SkillLevels => this.Views<AISkillLevel>(0x380, 10, 0x54, i => $"Skill{i}");

		/// <summary>
		/// Blocking of each AI personality type.
		/// </summary>
		[Category("AI")]
		[Description("Blocking of each AI personality type.")]
		[TypeConverter(typeof(ExpandableListConverter<AIPersonality>))]
		public List<AIPersonality> Personalities => this.Views<AIPersonality>(0x6C8, 3, 0x8, i => $"Personality{i}");


		internal override string NameFromData(int index) => "DIFFICULTY_INFO";

	}
}
