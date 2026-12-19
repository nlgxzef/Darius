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
	/// Difficulty info: AI tuning, catch-up, skill levels and traffic spacing. The game reads one.
	/// </summary>
	public class DifficultyInfo : TableRecord
	{
		/// <summary>
		/// Size of the record in bytes.
		/// </summary>
		[Browsable(false)]
		public override int RecordSize => 0xAE0;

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
		/// True if short track races use the position boost.
		/// </summary>
		[AccessModifiable()]
		[Category("Short Track")]
		[Description("True if short track races use the position boost.")]
		public bool ShortTrackUsePositionBoost { get => this.GetU8(0x420) != 0; set => this.SetU8(0x420, (byte)(value ? 1 : 0)); }

		/// <summary>
		/// True if short track races use the player car class scale.
		/// </summary>
		[AccessModifiable()]
		[Category("Short Track")]
		[Description("True if short track races use the player car class scale.")]
		public bool ShortTrackUseCarClassScale { get => this.GetU8(0x421) != 0; set => this.SetU8(0x421, (byte)(value ? 1 : 0)); }

		/// <summary>
		/// True if short track races use the speed ratio catch-up.
		/// </summary>
		[AccessModifiable()]
		[Category("Short Track")]
		[Description("True if short track races use the speed ratio catch-up.")]
		public bool ShortTrackUseSpeedRatioCatchup { get => this.GetU8(0x422) != 0; set => this.SetU8(0x422, (byte)(value ? 1 : 0)); }

		/// <summary>
		/// True if short track races use the short track boost curve.
		/// </summary>
		[AccessModifiable()]
		[Category("Short Track")]
		[Description("True if short track races use the short track boost curve.")]
		public bool ShortTrackUseBoostCurve { get => this.GetU8(0x423) != 0; set => this.SetU8(0x423, (byte)(value ? 1 : 0)); }

		/// <summary>
		/// Distances of the 4 points of the short track boost curve.
		/// </summary>
		[Category("Short Track")]
		[Description("Distances of the 4 points of the short track boost curve.")]
		public ValueList ShortTrackCurveDistances => this.Floats(0x504, 4, 8);

		/// <summary>
		/// Boosts of the 4 points of the short track boost curve.
		/// </summary>
		[Category("Short Track")]
		[Description("Boosts of the 4 points of the short track boost curve.")]
		public ValueList ShortTrackCurveBoosts => this.Floats(0x508, 4, 8);

		/// <summary>
		/// Position boost at skill 0, by places between the AI car and the player car.
		/// </summary>
		[Category("Catch-up")]
		[Description("Position boost at skill 0, by places between the AI car and the player car.")]
		public ValueList PositionBoostSkill0 => this.Floats(0x424, 16);

		/// <summary>
		/// Position boost at skill 9.
		/// </summary>
		[Category("Catch-up")]
		[Description("Position boost at skill 9.")]
		public ValueList PositionBoostSkill9 => this.Floats(0x464, 16);

		/// <summary>
		/// Speed ratio catch-up scale when the player is faster: skill 0 and skill 9 values for player positions 1 to 6.
		/// </summary>
		[Category("Catch-up")]
		[Description("Speed ratio catch-up scale when the player is faster: skill 0 and skill 9 values for player positions 1 to 6.")]
		public ValueList SpeedRatioScaleFast => this.Floats(0x4A4, ValueList.Table(ValueList.Numbered("Position", 1, 6), "Skill0", "Skill9"));

		/// <summary>
		/// Speed ratio catch-up scale when the player is slower: skill 0 and skill 9 values for player positions 1 to 6.
		/// </summary>
		[Category("Catch-up")]
		[Description("Speed ratio catch-up scale when the player is slower: skill 0 and skill 9 values for player positions 1 to 6.")]
		public ValueList SpeedRatioScaleSlow => this.Floats(0x4D4, ValueList.Table(ValueList.Numbered("Position", 1, 6), "Skill0", "Skill9"));

		/// <summary>
		/// Catch-up scale by race difficulty (3) and player car class (4), by rows.
		/// </summary>
		[Category("Catch-up")]
		[Description("Catch-up scale by race difficulty (3) and player car class (4), by rows.")]
		public ValueList PlayerCarClassScale => this.Floats(0x94C, ValueList.Table(ValueList.Numbered("Difficulty", 0, 3), ValueList.Numbered("Class", 0, 4)));

		/// <summary>
		/// Distances of the 4 points of the car catch-up multiplier curve.
		/// </summary>
		[Category("Catch-up")]
		[Description("Distances of the 4 points of the car catch-up multiplier curve.")]
		public ValueList CatchupCurveDistances => this.Floats(0xA6C, 4, 8);

		/// <summary>
		/// Multipliers of the 4 points of the car catch-up multiplier curve.
		/// </summary>
		[Category("Catch-up")]
		[Description("Multipliers of the 4 points of the car catch-up multiplier curve.")]
		public ValueList CatchupCurveMultipliers => this.Floats(0xA70, 4, 8);

		/// <summary>
		/// No boost when the distance to the player car is larger than this.
		/// </summary>
		[AccessModifiable()]
		[Category("Catch-up")]
		[Description("No boost when the distance to the player car is larger than this.")]
		public float MaxBoostDistance { get => this.GetF32(0xADC); set => this.SetF32(0xADC, value); }

		/// <summary>
		/// Seconds between boost recalculations.
		/// </summary>
		[AccessModifiable()]
		[Category("Catch-up")]
		[Description("Seconds between boost recalculations.")]
		public float BoostRecalcInterval { get => this.GetF32(0xAD8); set => this.SetF32(0xAD8, value); }

		/// <summary>
		/// Seconds between new random lookahead offsets.
		/// </summary>
		[AccessModifiable()]
		[Category("Catch-up")]
		[Description("Seconds between new random lookahead offsets.")]
		public float LookaheadJitterInterval { get => this.GetF32(0xAD4); set => this.SetF32(0xAD4, value); }

		/// <summary>
		/// Cumulative chance of each AI skill level 0 to 9 against weak opponents.
		/// </summary>
		[Category("Skill Levels")]
		[Description("Cumulative chance of each AI skill level 0 to 9 against weak opponents.")]
		public ValueList SkillLevelChancesWeak => this.Floats(0x9F4, ValueList.Numbered("Skill", 0, 10));

		/// <summary>
		/// Cumulative chance of each AI skill level 0 to 9 against medium opponents.
		/// </summary>
		[Category("Skill Levels")]
		[Description("Cumulative chance of each AI skill level 0 to 9 against medium opponents.")]
		public ValueList SkillLevelChancesMedium => this.Floats(0xA1C, ValueList.Numbered("Skill", 0, 10));

		/// <summary>
		/// Cumulative chance of each AI skill level 0 to 9 against strong opponents.
		/// </summary>
		[Category("Skill Levels")]
		[Description("Cumulative chance of each AI skill level 0 to 9 against strong opponents.")]
		public ValueList SkillLevelChancesStrong => this.Floats(0xA44, ValueList.Numbered("Skill", 0, 10));

		/// <summary>
		/// First set of skill level chances, which the game does not read.
		/// </summary>
		[Category("Unused")]
		[Description("First set of skill level chances, which the game does not read.")]
		public ValueList SkillLevelChancesUnused => this.Floats(0x97C, ValueList.Table(new[] { "Weak", "Medium", "Strong" }, ValueList.Numbered("Skill", 0, 10)));

		/// <summary>
		/// Least distance between traffic cars, by traffic density.
		/// </summary>
		[Category("Traffic")]
		[Description("Least distance between traffic cars, by traffic density.")]
		public ValueList TrafficMinDistances => this.Floats(0xA8C, 9, 8);

		/// <summary>
		/// Most distance between traffic cars, by traffic density.
		/// </summary>
		[Category("Traffic")]
		[Description("Most distance between traffic cars, by traffic density.")]
		public ValueList TrafficMaxDistances => this.Floats(0xA90, 9, 8);

		/// <summary>
		/// Boost by distance to the player car, at skill 0 and 9, by lap class (0 for races without laps) and race type group.
		/// </summary>
		[Category("Catch-up")]
		[Description("Boost by distance to the player car, at skill 0 and 9, by lap class (0 for races without laps) and race type group.")]
		[TypeConverter(typeof(ExpandableListConverter<BoostCurve>))]
		public List<BoostCurve> DistanceBoostCurves => this.Views<BoostCurve>(0x0, 8, 0x58, i => $"Skill{(i >> 2 == 0 ? 0 : 9)}_LapClass{(i >> 1) & 1}_RaceGroup{i & 1}");

		/// <summary>
		/// Boost by distance in short track races at skill 0 and 9, and two curves the game does not read.
		/// </summary>
		[Category("Short Track")]
		[Description("Boost by distance in short track races at skill 0 and 9, and two curves the game does not read.")]
		[TypeConverter(typeof(ExpandableListConverter<BoostCurve>))]
		public List<BoostCurve> ShortTrackCurves => this.Views<BoostCurve>(0x2C0, 4, 0x58, i => new[] { "ShortTrackSkill0", "ShortTrackSkill9", "Unused0", "Unused1" }[i]);

		/// <summary>
		/// Tuning of each AI skill level.
		/// </summary>
		[Category("Skill Levels")]
		[Description("Tuning of each AI skill level.")]
		[TypeConverter(typeof(ExpandableListConverter<AISkillLevel>))]
		public List<AISkillLevel> SkillLevels => this.Views<AISkillLevel>(0x524, 10, 0x68, i => $"Skill{i}");

		/// <summary>
		/// Blocking of each AI personality type.
		/// </summary>
		[Category("AI")]
		[Description("Blocking of each AI personality type.")]
		[TypeConverter(typeof(ExpandableListConverter<AIPersonality>))]
		public List<AIPersonality> Personalities => this.Views<AIPersonality>(0x934, 3, 0x8, i => $"Personality{i}");


		internal override string NameFromData(int index) => "DIFFICULTY_INFO";

	}
}
