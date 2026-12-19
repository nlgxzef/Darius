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
	/// The magazine setups an event can use.
	/// </summary>
	public class MagazineEventSetup : RecordView
	{
		/// <summary>
		/// Size of the view in bytes.
		/// </summary>
		[Browsable(false)]
		public override int ViewSize => 0x50;

		/// <summary>
		/// Hash of the event name, as in Events.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Hash of the event name, as in Events.")]
		public string Event { get => this.GetHash(0x8); set => this.SetHash(0x8, value); }

		/// <summary>
		/// Number of setups used from PossibleMagazineSetups.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Number of setups used from PossibleMagazineSetups.")]
		public int NumMagazineSetups { get => this.GetS32(0xC); set => this.SetS32(0xC, value); }

		/// <summary>
		/// Indices in MagazineSetups.
		/// </summary>
		[Category("Primary")]
		[Description("Indices in MagazineSetups.")]
		public ValueList PossibleMagazineSetups => this.Ints(0x10, 16);

		/// <summary>
		/// Returns the view as a string value.
		/// </summary>
		public override string ToString() => this.Label;
	}
}
