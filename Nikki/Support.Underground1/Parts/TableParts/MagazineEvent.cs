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
	/// An event that can give a magazine cover.
	/// </summary>
	public class MagazineEvent : RecordView
	{
		/// <summary>
		/// Size of the view in bytes.
		/// </summary>
		[Browsable(false)]
		public override int ViewSize => 0xC;

		/// <summary>
		/// Hash of the event name, for example MAGAZINE_RACE_1.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Hash of the event name, for example MAGAZINE_RACE_1.")]
		public string Event { get => this.GetHash(0x8); set => this.SetHash(0x8, value); }

		/// <summary>
		/// Returns the view as a string value.
		/// </summary>
		public override string ToString() => this.Label;
	}
}
