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
	/// A magazine masthead.
	/// </summary>
	public class MagazineName : RecordView
	{
		/// <summary>
		/// Size of the view in bytes.
		/// </summary>
		[Browsable(false)]
		public override int ViewSize => 0x10;

		/// <summary>
		/// Hash of the masthead name, for example IMPORT_TUNER.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Hash of the masthead name, for example IMPORT_TUNER.")]
		public string Name { get => this.GetHash(0x8); set => this.SetHash(0x8, value); }

		/// <summary>
		/// Masthead texture.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Masthead texture.")]
		public string Texture { get => this.GetHash(0xC); set => this.SetHash(0xC, value); }

		/// <summary>
		/// Returns the view as a string value.
		/// </summary>
		public override string ToString() => this.Label;
	}
}
