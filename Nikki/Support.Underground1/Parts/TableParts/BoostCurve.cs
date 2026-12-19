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
	/// A catch-up curve of a difficulty info: boost by distance to the player car.
	/// </summary>
	public class BoostCurve : RecordView
	{
		/// <summary>
		/// Size of the view in bytes.
		/// </summary>
		[Browsable(false)]
		public override int ViewSize => 0x58;

		/// <summary>
		/// Distance to the player car in meters of each point, negative when behind it.
		/// </summary>
		[Category("Curve")]
		[Description("Distance to the player car in meters of each point, negative when behind it.")]
		public ValueList Distances => this.Floats(0x0, 11, 8);

		/// <summary>
		/// Boost added at each point.
		/// </summary>
		[Category("Curve")]
		[Description("Boost added at each point.")]
		public ValueList Boosts => this.Floats(0x4, 11, 8);

		/// <summary>
		/// Returns the view as a string value.
		/// </summary>
		public override string ToString() => this.Label;
	}
}
