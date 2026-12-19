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
	/// A brand package of a performance upgrade: the brands one package of a category and level gives. Every package number up to the count in PerfUpgradeLevels needs one, or the garage screen reads nothing.
	/// </summary>
	public class PerfUpgradePackage : TableRecord
	{
		/// <summary>
		/// Size of the record in bytes.
		/// </summary>
		[Browsable(false)]
		public override int RecordSize => 0x10;

		/// <summary>
		/// Initializes new instance of <see cref="PerfUpgradePackage"/>.
		/// </summary>
		public PerfUpgradePackage() { }

		/// <summary>
		/// Initializes new instance of <see cref="PerfUpgradePackage"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="PerfUpgradePackageManager"/> to which this instance belongs to.</param>
		public PerfUpgradePackage(string CName, PerfUpgradePackageManager manager)
		{
			this.Manager = manager;
			this.SetDefaults();
			this.CollectionName = CName;
		}

		/// <summary>
		/// Upgrade category.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Upgrade category.")]
		public ePhysicsUpgradePath UpgradePath { get => (ePhysicsUpgradePath)this.GetU16(0x0); set => this.SetU16(0x0, (ushort)value); }

		/// <summary>
		/// Upgrade level: 1 Street, 2 Pro, 3 Extreme.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Upgrade level: 1 Street, 2 Pro, 3 Extreme.")]
		public ushort UpgradeLevel { get => this.GetU16(0x2); set => this.SetU16(0x2, value); }

		/// <summary>
		/// Number of the package in its category and level, starting at 1.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Number of the package in its category and level, starting at 1.")]
		public ushort PackageNumber { get => this.GetU16(0x4); set => this.SetU16(0x4, value); }

		/// <summary>
		/// Number of brands in Brands the package uses (0 to 5).
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Number of brands in Brands the package uses (0 to 5).")]
		public byte NumBrands { get => this.GetU8(0x6); set => this.SetU8(0x6, value); }

		/// <summary>
		/// Brand IDs (eBRANDS); the name shown is the language label BRAND_ and the ID. Turbo brands 6, 20, 22, 46 and 50 also pick the turbo sound.
		/// </summary>
		[Category("Primary")]
		[Description("Brand IDs (eBRANDS); the name shown is the language label BRAND_ and the ID. Turbo brands 6, 20, 22, 46 and 50 also pick the turbo sound.")]
		public ValueList Brands => this.Bytes(0x7, 5);

		/// <summary>
		/// Not read by the game. 0 in vanilla.
		/// </summary>
		[AccessModifiable()]
		[Category("Secondary")]
		[Description("Not read by the game. 0 in vanilla.")]
		[TypeConverter(typeof(HexConverter))]
		public uint Unknown0C { get => this.GetU32(0xC); set => this.SetU32(0xC, value); }

		internal override string NameFromData(int index)
		{
			var path = this.GetU16(0x00);
			var name = Enum.IsDefined(typeof(ePhysicsUpgradePath), (int)path) ? ((ePhysicsUpgradePath)path).ToString() : path.ToString();
			return $"{name}_L{this.GetU16(0x02)}_P{this.GetU16(0x04)}";
		}

		internal override void SetDefaults()
		{
			this.SetU16(0x02, 1);
			this.SetU16(0x04, 1);
		}

	}
}
