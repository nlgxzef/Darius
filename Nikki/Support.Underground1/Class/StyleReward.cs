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
	/// A style reward: what reaching a number of career style points unlocks. The game keeps whether each reward is unlocked by its index in the save game, so moving or removing rewards changes which ones a save has unlocked.
	/// </summary>
	public class StyleReward : TableRecord
	{
		/// <summary>
		/// Size of the record in bytes.
		/// </summary>
		[Browsable(false)]
		public override int RecordSize => 0x20;

		/// <summary>
		/// Initializes new instance of <see cref="StyleReward"/>.
		/// </summary>
		public StyleReward() { }

		/// <summary>
		/// Initializes new instance of <see cref="StyleReward"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="StyleRewardManager"/> to which this instance belongs to.</param>
		public StyleReward(string CName, StyleRewardManager manager)
		{
			this.Manager = manager;
			this.SetDefaults();
			this.CollectionName = CName;
		}

		/// <summary>
		/// Career style points that unlock the reward.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Career style points that unlock the reward.")]
		public uint StylePointsRequired { get => this.GetU32(0x0); set => this.SetU32(0x0, value); }

		/// <summary>
		/// What the reward unlocks: a level of a vinyl group, a vinyl by name, a single vinyl or a sponsor car.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("What the reward unlocks: a level of a vinyl group, a vinyl by name, a single vinyl or a sponsor car.")]
		public eStyleRewardType RewardType { get => (eStyleRewardType)this.GetS16(0x4); set => this.SetS16(0x4, (short)value); }

		/// <summary>
		/// Vinyl group of a VinylGroup reward. Other rewards have 124 here, which the game does not read.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Vinyl group of a VinylGroup reward. Other rewards have 124 here, which the game does not read.")]
		public eVinylGroup VinylGroup { get => (eVinylGroup)this.GetU8(0x6); set => this.SetU8(0x6, (byte)value); }

		/// <summary>
		/// Level (1 to 3) of the vinyl group a VinylGroup reward unlocks; 0 for other rewards.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Level (1 to 3) of the vinyl group a VinylGroup reward unlocks; 0 for other rewards.")]
		public byte VinylGroupLevel { get => this.GetU8(0x7); set => this.SetU8(0x7, value); }

		/// <summary>
		/// Hash of what is unlocked: the vinyl group name with its level (for example TEAR1), a vinyl part name, or a sponsor car preset name (for example NISMO_PRESET).
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Hash of what is unlocked: the vinyl group name with its level (for example TEAR1), a vinyl part name, or a sponsor car preset name (for example NISMO_PRESET).")]
		public string Reward { get => this.GetHash(0x8); set => this.SetHash(0x8, value); }

		/// <summary>
		/// Name a ByName reward compares, ignoring case. No vanilla reward uses it.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Name a ByName reward compares, ignoring case. No vanilla reward uses it.")]
		public string RewardName { get => this.GetString(0xC, 16); set => this.SetString(0xC, 16, value); }

		/// <summary>
		/// Language string hash of the reward unlocked message.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Language string hash of the reward unlocked message.")]
		public string MessageLanguageHash { get => this.GetHash(0x1C); set => this.SetHash(0x1C, value); }

		internal override string NameFromData(int index)
		{
			var name = RecordFields.HashToString(this.GetU32(0x08));
			return name.StartsWith("0x") ? String.Empty : name;
		}

	}
}
