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



namespace Nikki.Support.Underground1.Parts.TableParts
{
	/// <summary>
	/// A magazine setup: the mastheads, headlines, models, backgrounds and cameras a cover picks from, by their index in their lists.
	/// </summary>
	public class MagazineSetup : RecordView
	{
		/// <summary>
		/// Size of the view in bytes.
		/// </summary>
		[Browsable(false)]
		public override int ViewSize => 0x168;

		/// <summary>
		/// Hash of the setup name, for example IMPORT_TUNER_1.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Hash of the setup name, for example IMPORT_TUNER_1.")]
		public string Setup { get => this.GetHash(0x8); set => this.SetHash(0x8, value); }

		/// <summary>
		/// 0 or 1 in vanilla; meaning unknown.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("0 or 1 in vanilla; meaning unknown.")]
		[TypeConverter(typeof(HexConverter))]
		public uint SetupFlags { get => this.GetU32(0xC); set => this.SetU32(0xC, value); }

		/// <summary>
		/// Number of mastheads used from PossibleMastheads.
		/// </summary>
		[AccessModifiable()]
		[Category("Choices")]
		[Description("Number of mastheads used from PossibleMastheads.")]
		public int NumMastheads { get => this.GetS32(0x10); set => this.SetS32(0x10, value); }

		/// <summary>
		/// Indices in Names.
		/// </summary>
		[Category("Choices")]
		[Description("Indices in Names.")]
		public ValueList PossibleMastheads => this.Ints(0x28, 16);

		/// <summary>
		/// Number of headlines used from PossibleHeadlines.
		/// </summary>
		[AccessModifiable()]
		[Category("Choices")]
		[Description("Number of headlines used from PossibleHeadlines.")]
		public int NumHeadlines { get => this.GetS32(0x14); set => this.SetS32(0x14, value); }

		/// <summary>
		/// Indices in Headlines.
		/// </summary>
		[Category("Choices")]
		[Description("Indices in Headlines.")]
		public ValueList PossibleHeadlines => this.Ints(0x68, 16);

		/// <summary>
		/// Number of models used from PossibleGirls.
		/// </summary>
		[AccessModifiable()]
		[Category("Choices")]
		[Description("Number of models used from PossibleGirls.")]
		public int NumGirls { get => this.GetS32(0x18); set => this.SetS32(0x18, value); }

		/// <summary>
		/// Indices in Females; -1 for no model.
		/// </summary>
		[Category("Choices")]
		[Description("Indices in Females; -1 for no model.")]
		public ValueList PossibleGirls => this.Ints(0xA8, 16);

		/// <summary>
		/// Number of backgrounds used from PossibleBackgrounds.
		/// </summary>
		[AccessModifiable()]
		[Category("Choices")]
		[Description("Number of backgrounds used from PossibleBackgrounds.")]
		public int NumBackgrounds { get => this.GetS32(0x1C); set => this.SetS32(0x1C, value); }

		/// <summary>
		/// Indices in Backgrounds.
		/// </summary>
		[Category("Choices")]
		[Description("Indices in Backgrounds.")]
		public ValueList PossibleBackgrounds => this.Ints(0xE8, 16);

		/// <summary>
		/// Number of cameras used from PossibleCameraAngles.
		/// </summary>
		[AccessModifiable()]
		[Category("Choices")]
		[Description("Number of cameras used from PossibleCameraAngles.")]
		public int NumCameraAngles { get => this.GetS32(0x20); set => this.SetS32(0x20, value); }

		/// <summary>
		/// Indices in Cameras.
		/// </summary>
		[Category("Choices")]
		[Description("Indices in Cameras.")]
		public ValueList PossibleCameraAngles => this.Ints(0x128, 16);

		/// <summary>
		/// Returns the view as a string value.
		/// </summary>
		public override string ToString() => this.Label;
	}
}
