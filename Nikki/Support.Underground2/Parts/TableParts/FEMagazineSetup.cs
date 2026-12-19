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



namespace Nikki.Support.Underground2.Parts.TableParts
{
	/// <summary>
	/// A magazine setup: the textures and setups a cover picks from.
	/// </summary>
	public class FEMagazineSetup : RecordView
	{
		/// <summary>
		/// Size of the view in bytes.
		/// </summary>
		[Browsable(false)]
		public override int ViewSize => 0x68;

		/// <summary>
		/// Hash of the setup name, for example MAGAZINE_SETUP_CAE.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Hash of the setup name, for example MAGAZINE_SETUP_CAE.")]
		public string Setup { get => this.GetHash(0x0); set => this.SetHash(0x0, value); }

		/// <summary>
		/// No reader found. 0 in vanilla.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("No reader found. 0 in vanilla.")]
		[TypeConverter(typeof(HexConverter))]
		public uint Unknown04 { get => this.GetU32(0x4); set => this.SetU32(0x4, value); }

		/// <summary>
		/// Number of backgrounds used (up to 3).
		/// </summary>
		[AccessModifiable()]
		[Category("Textures")]
		[Description("Number of backgrounds used (up to 3).")]
		public uint NumBackgrounds { get => this.GetU32(0x8); set => this.SetU32(0x8, value); }

		/// <summary>
		/// Background textures (MagazineBack).
		/// </summary>
		[Category("Textures")]
		[Description("Background textures (MagazineBack).")]
		public ValueList Backgrounds => this.Hashes(0x20, 3);

		/// <summary>
		/// Number of mastheads used (up to 2).
		/// </summary>
		[AccessModifiable()]
		[Category("Textures")]
		[Description("Number of mastheads used (up to 2).")]
		public uint NumMastheads { get => this.GetU32(0xC); set => this.SetU32(0xC, value); }

		/// <summary>
		/// Masthead textures (MagazineMast).
		/// </summary>
		[Category("Textures")]
		[Description("Masthead textures (MagazineMast).")]
		public ValueList Mastheads => this.Hashes(0x2C, 2);

		/// <summary>
		/// Number of models used (up to 5).
		/// </summary>
		[AccessModifiable()]
		[Category("Textures")]
		[Description("Number of models used (up to 5).")]
		public uint NumChicks { get => this.GetU32(0x10); set => this.SetU32(0x10, value); }

		/// <summary>
		/// Model textures (MagazineChick).
		/// </summary>
		[Category("Textures")]
		[Description("Model textures (MagazineChick).")]
		public ValueList Chicks => this.Hashes(0x34, 5);

		/// <summary>
		/// Number of extras used (up to 3).
		/// </summary>
		[AccessModifiable()]
		[Category("Textures")]
		[Description("Number of extras used (up to 3).")]
		public uint NumExtras { get => this.GetU32(0x14); set => this.SetU32(0x14, value); }

		/// <summary>
		/// Extra textures (MagazineExtra).
		/// </summary>
		[Category("Textures")]
		[Description("Extra textures (MagazineExtra).")]
		public ValueList Extras => this.Hashes(0x48, 3);

		/// <summary>
		/// Number of car setups used (up to 3).
		/// </summary>
		[AccessModifiable()]
		[Category("Setups")]
		[Description("Number of car setups used (up to 3).")]
		public uint NumCarSetups { get => this.GetU32(0x18); set => this.SetU32(0x18, value); }

		/// <summary>
		/// Car setups, by their names in CarSetups.
		/// </summary>
		[Category("Setups")]
		[Description("Car setups, by their names in CarSetups.")]
		public ValueList CarSetups => this.Hashes(0x54, 3);

		/// <summary>
		/// Number of render setups used (up to 2).
		/// </summary>
		[AccessModifiable()]
		[Category("Setups")]
		[Description("Number of render setups used (up to 2).")]
		public uint NumRenderSetups { get => this.GetU32(0x1C); set => this.SetU32(0x1C, value); }

		/// <summary>
		/// Render setups, by their names in RenderSetups.
		/// </summary>
		[Category("Setups")]
		[Description("Render setups, by their names in RenderSetups.")]
		public ValueList RenderSetups => this.Hashes(0x60, 2);

		/// <summary>
		/// Returns the view as a string value.
		/// </summary>
		public override string ToString() => this.Label;
	}
}
