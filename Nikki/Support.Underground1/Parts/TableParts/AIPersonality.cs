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
	/// Blocking of an AI personality type.
	/// </summary>
	public class AIPersonality : RecordView
	{
		/// <summary>
		/// Size of the view in bytes.
		/// </summary>
		[Browsable(false)]
		public override int ViewSize => 0x8;

		/// <summary>
		/// Score of the block action.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Score of the block action.")]
		public int BlockScore { get => this.GetS32(0x0); set => this.SetS32(0x0, value); }

		/// <summary>
		/// True if AI cars of this personality block.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("True if AI cars of this personality block.")]
		public bool BlockEnabled { get => this.GetU8(0x4) != 0; set => this.SetU8(0x4, (byte)(value ? 1 : 0)); }

		/// <summary>
		/// Returns the view as a string value.
		/// </summary>
		public override string ToString() => this.Label;
	}
}
