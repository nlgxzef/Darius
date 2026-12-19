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
	/// Number of brand packages of a performance upgrade category at each upgrade level. The game reads one for each category, by its index, so there are exactly 9.
	/// </summary>
	public class PerfUpgradeLevel : TableRecord
	{
		/// <summary>
		/// Size of the record in bytes.
		/// </summary>
		[Browsable(false)]
		public override int RecordSize => 0x10;

		/// <summary>
		/// Initializes new instance of <see cref="PerfUpgradeLevel"/>.
		/// </summary>
		public PerfUpgradeLevel() { }

		/// <summary>
		/// Initializes new instance of <see cref="PerfUpgradeLevel"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="PerfUpgradeLevelManager"/> to which this instance belongs to.</param>
		public PerfUpgradeLevel(string CName, PerfUpgradeLevelManager manager)
		{
			this.Manager = manager;
			this.SetDefaults();
			this.CollectionName = CName;
		}

		/// <summary>
		/// Upgrade category. It must be the same as the index of the record.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Upgrade category. It must be the same as the index of the record.")]
		public ePhysicsUpgradePath UpgradePath { get => (ePhysicsUpgradePath)this.GetS32(0x0); set => this.SetS32(0x0, (int)value); }

		/// <summary>
		/// Number of brand packages at level 1 (Street). Every package number up to it needs a PerfUpgradePackage.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Number of brand packages at level 1 (Street). Every package number up to it needs a PerfUpgradePackage.")]
		public uint NumPackagesStreet { get => this.GetU32(0x4); set => this.SetU32(0x4, value); }

		/// <summary>
		/// Number of brand packages at level 2 (Pro).
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Number of brand packages at level 2 (Pro).")]
		public uint NumPackagesPro { get => this.GetU32(0x8); set => this.SetU32(0x8, value); }

		/// <summary>
		/// Number of brand packages at level 3 (Extreme).
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Number of brand packages at level 3 (Extreme).")]
		public uint NumPackagesExtreme { get => this.GetU32(0xC); set => this.SetU32(0xC, value); }

		internal override string NameFromData(int index) => Enum.IsDefined(typeof(ePhysicsUpgradePath), index) ? ((ePhysicsUpgradePath)index).ToString() : String.Empty;

	}
}
