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
	/// Magazine covers: car setups, render setups and magazine setups, which refer to each other by name.
	/// </summary>
	public class MagazineDatabase : TableRecord
	{
		/// <summary>
		/// Size of the record in bytes.
		/// </summary>
		[Browsable(false)]
		public override int RecordSize => 0x1E0C;

		/// <summary>
		/// Initializes new instance of <see cref="MagazineDatabase"/>.
		/// </summary>
		public MagazineDatabase() { }

		/// <summary>
		/// Initializes new instance of <see cref="MagazineDatabase"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="MagazineManager"/> to which this instance belongs to.</param>
		public MagazineDatabase(string CName, MagazineManager manager)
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
		public uint NumCarSetups { get => this.GetU32(0x0); set => this.SetU32(0x0, value); }

		/// <summary>
		/// Number of render setups used (up to 32).
		/// </summary>
		[AccessModifiable()]
		[Category("Counts")]
		[Description("Number of render setups used (up to 32).")]
		public uint NumRenderSetups { get => this.GetU32(0x4); set => this.SetU32(0x4, value); }

		/// <summary>
		/// Number of magazine setups used (up to 32).
		/// </summary>
		[AccessModifiable()]
		[Category("Counts")]
		[Description("Number of magazine setups used (up to 32).")]
		public uint NumMagazineSetups { get => this.GetU32(0x8); set => this.SetU32(0x8, value); }

		/// <summary>
		/// How the car is shown, up to 64.
		/// </summary>
		[Category("Lists")]
		[Description("How the car is shown, up to 64. Change the number in Counts to add or remove one.")]
		[TypeConverter(typeof(ExpandableListConverter<FECarSetup>))]
		public List<FECarSetup> CarSetups => this.Views<FECarSetup>(0xC, (int)Math.Min(this.GetU32(0), 64u), 0x38, i => RecordFields.HashToString(BitConverter.ToUInt32(this.Data, 0xC + i * 0x38)));

		/// <summary>
		/// Lighting, up to 32.
		/// </summary>
		[Category("Lists")]
		[Description("Lighting, up to 32. Change the number in Counts to add or remove one.")]
		[TypeConverter(typeof(ExpandableListConverter<FERenderSetup>))]
		public List<FERenderSetup> RenderSetups => this.Views<FERenderSetup>(0xE0C, (int)Math.Min(this.GetU32(4), 32u), 0x18, i => RecordFields.HashToString(BitConverter.ToUInt32(this.Data, 0xE0C + i * 0x18)));

		/// <summary>
		/// Magazine setups, up to 32.
		/// </summary>
		[Category("Lists")]
		[Description("Magazine setups, up to 32. Change the number in Counts to add or remove one.")]
		[TypeConverter(typeof(ExpandableListConverter<FEMagazineSetup>))]
		public List<FEMagazineSetup> MagazineSetups => this.Views<FEMagazineSetup>(0x110C, (int)Math.Min(this.GetU32(8), 32u), 0x68, i => RecordFields.HashToString(BitConverter.ToUInt32(this.Data, 0x110C + i * 0x68)));


		internal override string NameFromData(int index) => "MAGAZINES";

	}
}
