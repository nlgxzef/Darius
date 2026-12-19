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
	/// A magazine background.
	/// </summary>
	public class MagazineBackground : RecordView
	{
		/// <summary>
		/// Size of the view in bytes.
		/// </summary>
		[Browsable(false)]
		public override int ViewSize => 0x14;

		/// <summary>
		/// Hash of the background name, for example IMPORT_RACER_1.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Hash of the background name, for example IMPORT_RACER_1.")]
		public string Background { get => this.GetHash(0x8); set => this.SetHash(0x8, value); }

		/// <summary>
		/// Background texture, for example IR_BACK2.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Background texture, for example IR_BACK2.")]
		public string Texture { get => this.GetHash(0xC); set => this.SetHash(0xC, value); }

		/// <summary>
		/// Style: 0 plain, 1 photo, 2 abstract.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Style: 0 plain, 1 photo, 2 abstract.")]
		public int BackgroundStyle { get => this.GetS32(0x10); set => this.SetS32(0x10, value); }

		/// <summary>
		/// Returns the view as a string value.
		/// </summary>
		public override string ToString() => this.Label;
	}
}
