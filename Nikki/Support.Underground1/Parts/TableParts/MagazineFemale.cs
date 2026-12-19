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
	/// A cover model.
	/// </summary>
	public class MagazineFemale : RecordView
	{
		/// <summary>
		/// Size of the view in bytes.
		/// </summary>
		[Browsable(false)]
		public override int ViewSize => 0x10;

		/// <summary>
		/// Hash of the model name, for example HOT4S_MARIKO.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Hash of the model name, for example HOT4S_MARIKO.")]
		public string Girl { get => this.GetHash(0x8); set => this.SetHash(0x8, value); }

		/// <summary>
		/// Model texture, for example STUFF_MODEL1.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Model texture, for example STUFF_MODEL1.")]
		public string Texture { get => this.GetHash(0xC); set => this.SetHash(0xC, value); }

		/// <summary>
		/// Returns the view as a string value.
		/// </summary>
		public override string ToString() => this.Label;
	}
}
