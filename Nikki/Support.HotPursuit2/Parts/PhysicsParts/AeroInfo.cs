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
using Nikki.Support.HotPursuit2.Parts.PhysicsParts;
using Nikki.Support.HotPursuit2.Parts.TableParts;



namespace Nikki.Support.HotPursuit2.Parts.PhysicsParts
{
	/// <summary>
	/// Drag and downforce (AeroInfo, 0x10 bytes).
	/// </summary>
	public class AeroInfo : RecordView
	{
		/// <summary>
		/// Size of the view in bytes.
		/// </summary>
		[Browsable(false)]
		public override int ViewSize => 0x10;

		/// <summary>
		/// Drag coefficient.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Drag coefficient.")]
		public float Drag { get => this.GetF32(0x0); set => this.SetF32(0x0, value); }

		/// <summary>
		/// Front downforce.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Front downforce.")]
		public float FrontDownforce { get => this.GetF32(0x4); set => this.SetF32(0x4, value); }

		/// <summary>
		/// Rear downforce.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Rear downforce.")]
		public float RearDownforce { get => this.GetF32(0x8); set => this.SetF32(0x8, value); }

		/// <summary>
		/// Scale of the downforce when the suspension is calibrated.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Scale of the downforce when the suspension is calibrated.")]
		public float CalibrationDownforceScale { get => this.GetF32(0xC); set => this.SetF32(0xC, value); }

		/// <summary>
		/// Returns the view as a string value.
		/// </summary>
		public override string ToString() => this.Label;
	}
}
