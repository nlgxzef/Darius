using CoreExtensions.Conversions;
using Nikki.Reflection.Attributes;
using Nikki.Support.Shared.Class;
using Nikki.Utils;
using System.ComponentModel;



namespace Nikki.Support.Underground2.Parts.TableParts
{
	/// <summary>
	/// A magazine setup of the showcase: the textures and setups a shot picks from at random (SCMagazineSetup).
	/// </summary>
	public class SCMagazineSetup : RecordView
	{
		/// <summary>
		/// Size of the view in bytes.
		/// </summary>
		[Browsable(false)]
		public override int ViewSize => 0x38;

		/// <summary>
		/// Hash of the setup name.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Hash of the setup name.")]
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
		/// Number of mastheads used (up to 2).
		/// </summary>
		[AccessModifiable()]
		[Category("Textures")]
		[Description("Number of mastheads used (up to 2).")]
		public uint NumMastheads { get => this.GetU32(0x8); set => this.SetU32(0x8, value); }

		/// <summary>
		/// Masthead textures.
		/// </summary>
		[Category("Textures")]
		[Description("Masthead textures.")]
		public ValueList Mastheads => this.Hashes(0x18, 2);

		/// <summary>
		/// Number of extras used (up to 1).
		/// </summary>
		[AccessModifiable()]
		[Category("Textures")]
		[Description("Number of extras used (up to 1).")]
		public uint NumExtras { get => this.GetU32(0xC); set => this.SetU32(0xC, value); }

		/// <summary>
		/// Extra textures.
		/// </summary>
		[Category("Textures")]
		[Description("Extra textures.")]
		public ValueList Extras => this.Hashes(0x20, 1);

		/// <summary>
		/// Number of car setups used (up to 3).
		/// </summary>
		[AccessModifiable()]
		[Category("Setups")]
		[Description("Number of car setups used (up to 3).")]
		public uint NumCarSetups { get => this.GetU32(0x10); set => this.SetU32(0x10, value); }

		/// <summary>
		/// Car setups, by their names in CarSetups.
		/// </summary>
		[Category("Setups")]
		[Description("Car setups, by their names in CarSetups.")]
		public ValueList CarSetups => this.Hashes(0x24, 3);

		/// <summary>
		/// Number of render setups used (up to 2).
		/// </summary>
		[AccessModifiable()]
		[Category("Setups")]
		[Description("Number of render setups used (up to 2).")]
		public uint NumRenderSetups { get => this.GetU32(0x14); set => this.SetU32(0x14, value); }

		/// <summary>
		/// Render setups, by their names in RenderSetups.
		/// </summary>
		[Category("Setups")]
		[Description("Render setups, by their names in RenderSetups.")]
		public ValueList RenderSetups => this.Hashes(0x30, 2);

		/// <summary>
		/// Returns the label of the view.
		/// </summary>
		public override string ToString() => this.Label;
	}
}
