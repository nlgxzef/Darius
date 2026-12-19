using Nikki.Reflection.Attributes;
using Nikki.Support.Shared.Class;
using Nikki.Support.Underground2.Framework;
using Nikki.Support.Underground2.Parts.TableParts;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;



namespace Nikki.Support.Underground2.Class
{
	/// <summary>
	/// Magazine shots of the showcase (SCMagazineDatabase): car setups, render setups and magazine setups, which refer
	/// to each other by name.
	/// </summary>
	public class ShowcaseMagazineDatabase : TableRecord
	{
		private const int CarSetupsAt = 0xC;
		private const int RenderSetupsAt = 0xB0C;
		private const int MagazineSetupsAt = 0xC8C;

		/// <summary>
		/// Size of the record in bytes.
		/// </summary>
		[Browsable(false)]
		public override int RecordSize => 0x138C;

		/// <summary>
		/// Initializes new instance of <see cref="ShowcaseMagazineDatabase"/>.
		/// </summary>
		public ShowcaseMagazineDatabase() { }

		/// <summary>
		/// Initializes new instance of <see cref="ShowcaseMagazineDatabase"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="ShowcaseMagazineManager"/> to which this instance belongs to.</param>
		public ShowcaseMagazineDatabase(string CName, ShowcaseMagazineManager manager)
		{
			this.Manager = manager;
			this.SetDefaults();
			this.CollectionName = CName;
		}

		/// <summary>
		/// Number of car setups used (up to 64).
		/// </summary>
		[AccessModifiable()]
		[Category("Counts")]
		[Description("Number of car setups used (up to 64).")]
		public uint NumCarSetups { get => this.GetU32(0x0); set => this.SetU32(0x0, Count(value, 64)); }

		/// <summary>
		/// Number of render setups used (up to 32).
		/// </summary>
		[AccessModifiable()]
		[Category("Counts")]
		[Description("Number of render setups used (up to 32).")]
		public uint NumRenderSetups { get => this.GetU32(0x4); set => this.SetU32(0x4, Count(value, 32)); }

		/// <summary>
		/// Number of magazine setups used (up to 32).
		/// </summary>
		[AccessModifiable()]
		[Category("Counts")]
		[Description("Number of magazine setups used (up to 32).")]
		public uint NumMagazineSetups { get => this.GetU32(0x8); set => this.SetU32(0x8, Count(value, 32)); }

		/// <summary>
		/// Where the camera is around the car, up to 64.
		/// </summary>
		[Category("Lists")]
		[Description("Where the camera is around the car, up to 64. Change the number in Counts to add or remove one.")]
		[TypeConverter(typeof(ExpandableListConverter<SCCarSetup>))]
		public List<SCCarSetup> CarSetups => this.Views<SCCarSetup>(CarSetupsAt, (int)Math.Min(this.GetU32(0), 64u), 0x2C, i => RecordFields.HashToString(BitConverter.ToUInt32(this.Data, CarSetupsAt + i * 0x2C)));

		/// <summary>
		/// Render setups, up to 32.
		/// </summary>
		[Category("Lists")]
		[Description("Render setups, up to 32. Change the number in Counts to add or remove one.")]
		[TypeConverter(typeof(ExpandableListConverter<SCRenderSetup>))]
		public List<SCRenderSetup> RenderSetups => this.Views<SCRenderSetup>(RenderSetupsAt, (int)Math.Min(this.GetU32(4), 32u), 0xC, i => RecordFields.HashToString(BitConverter.ToUInt32(this.Data, RenderSetupsAt + i * 0xC)));

		/// <summary>
		/// Magazine setups, up to 32.
		/// </summary>
		[Category("Lists")]
		[Description("Magazine setups, up to 32. Change the number in Counts to add or remove one.")]
		[TypeConverter(typeof(ExpandableListConverter<SCMagazineSetup>))]
		public List<SCMagazineSetup> MagazineSetups => this.Views<SCMagazineSetup>(MagazineSetupsAt, (int)Math.Min(this.GetU32(8), 32u), 0x38, i => RecordFields.HashToString(BitConverter.ToUInt32(this.Data, MagazineSetupsAt + i * 0x38)));

		private static uint Count(uint value, uint max)
		{
			if (value > max) throw new ArgumentOutOfRangeException(nameof(value), $"The game keeps at most {max}");
			return value;
		}

		/// <summary>
		/// Fills the car setups as the game's file has its unused ones: 3 away, 45 degrees of field of view.
		/// </summary>
		internal override void SetDefaults()
		{
			for (int loop = 0; loop < 64; ++loop)
			{
				this.SetF32(CarSetupsAt + loop * 0x2C + 0x10, 3.0f);
				this.SetF32(CarSetupsAt + loop * 0x2C + 0x20, 45.0f);
			}
		}

		internal override string NameFromData(int index) => "SHOWCASE_MAGAZINES";
	}
}
