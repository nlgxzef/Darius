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
	/// Decal slots of the widebody kits of a car. The collection name is the car name, whose hash the game looks the record up by.
	/// </summary>
	public class WideDecal : TableRecord
	{
		/// <summary>
		/// Size of the record in bytes.
		/// </summary>
		[Browsable(false)]
		public override int RecordSize => 0x1C;

		/// <summary>
		/// Initializes new instance of <see cref="WideDecal"/>.
		/// </summary>
		public WideDecal() { }

		/// <summary>
		/// Initializes new instance of <see cref="WideDecal"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="WideDecalManager"/> to which this instance belongs to.</param>
		public WideDecal(string CName, WideDecalManager manager)
		{
			this.Manager = manager;
			this.SetDefaults();
			this.CollectionName = CName;
		}

		/// <summary>
		/// Hash of the car name.
		/// </summary>
		[ReadOnly(true)]
		[Category("Main")]
		[Description("Hash of the car name.")]
		[TypeConverter(typeof(HexConverter))]
		public uint CarTypeNameHash => this.GetU32(0x8);

		/// <summary>
		/// Number of door decal slots with widebody kit 1.
		/// </summary>
		[AccessModifiable()]
		[Category("Widebody 1")]
		[Description("Number of door decal slots with widebody kit 1.")]
		public byte NumDoorSlotsWidebody1 { get => this.GetU8(0xC); set => this.SetU8(0xC, value); }

		/// <summary>
		/// Icon of each door decal slot with widebody kit 1, starting at 1; 0 for none.
		/// </summary>
		[Category("Widebody 1")]
		[Description("Icon of each door decal slot with widebody kit 1, starting at 1; 0 for none.")]
		public ValueList DoorSlotIconsWidebody1 => this.Bytes(0x10, 6);

		/// <summary>
		/// Number of quarter panel decal slots with widebody kit 1.
		/// </summary>
		[AccessModifiable()]
		[Category("Widebody 1")]
		[Description("Number of quarter panel decal slots with widebody kit 1.")]
		public byte NumQuarterPanelSlotsWidebody1 { get => this.GetU8(0xE); set => this.SetU8(0xE, value); }

		/// <summary>
		/// Number of door decal slots with widebody kit 2.
		/// </summary>
		[AccessModifiable()]
		[Category("Widebody 2")]
		[Description("Number of door decal slots with widebody kit 2.")]
		public byte NumDoorSlotsWidebody2 { get => this.GetU8(0xD); set => this.SetU8(0xD, value); }

		/// <summary>
		/// Icon of each door decal slot with widebody kit 2, starting at 1; 0 for none.
		/// </summary>
		[Category("Widebody 2")]
		[Description("Icon of each door decal slot with widebody kit 2, starting at 1; 0 for none.")]
		public ValueList DoorSlotIconsWidebody2 => this.Bytes(0x16, 6);

		/// <summary>
		/// Number of quarter panel decal slots with widebody kit 2.
		/// </summary>
		[AccessModifiable()]
		[Category("Widebody 2")]
		[Description("Number of quarter panel decal slots with widebody kit 2.")]
		public byte NumQuarterPanelSlotsWidebody2 { get => this.GetU8(0xF); set => this.SetU8(0xF, value); }

		internal override string NameFromData(int index)
		{
			var name = RecordFields.HashToString(this.GetU32(0x08));
			return name.StartsWith("0x") ? String.Empty : name;
		}

		/// <summary>
		/// Writes the hash of the car name.
		/// </summary>
		protected override void OnRename(string name) => this.SetU32(0x08, name.BinHash());

		internal override void SetDefaults()
		{
			this.SetU8(0x0C, 6);
			this.SetU8(0x0D, 6);
			this.SetU8(0x0E, 1);
			for (int loop = 0; loop < 6; ++loop)
			{
				this.SetU8(0x10 + loop, (byte)(loop + 1));
				this.SetU8(0x16 + loop, (byte)(loop + 1));
			}
		}

	}
}
