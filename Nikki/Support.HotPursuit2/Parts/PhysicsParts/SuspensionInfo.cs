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
	/// Suspension of an axle (SuspensionInfo, 0x20 bytes).
	/// </summary>
	public class SuspensionInfo : RecordView
	{
		/// <summary>
		/// Size of the view in bytes.
		/// </summary>
		[Browsable(false)]
		public override int ViewSize => 0x20;

		/// <summary>
		/// Progression of the spring.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Progression of the spring.")]
		public float Progression { get => this.GetF32(0x0); set => this.SetF32(0x0, value); }

		/// <summary>
		/// Stiffness of the spring.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Stiffness of the spring.")]
		public float Stiffness { get => this.GetF32(0x4); set => this.SetF32(0x4, value); }

		/// <summary>
		/// Damping when compressing.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Damping when compressing.")]
		public float CompressionDamping { get => this.GetF32(0x8); set => this.SetF32(0x8, value); }

		/// <summary>
		/// Damping when extending.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Damping when extending.")]
		public float ReboundDamping { get => this.GetF32(0xC); set => this.SetF32(0xC, value); }

		/// <summary>
		/// Stiffness of the sway bar.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Stiffness of the sway bar.")]
		public float SwayBarStiffness { get => this.GetF32(0x10); set => this.SetF32(0x10, value); }

		/// <summary>
		/// Most compression; the car bottoms out beyond it.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Most compression; the car bottoms out beyond it.")]
		public float MaxCompression { get => this.GetF32(0x14); set => this.SetF32(0x14, value); }

		/// <summary>
		/// Most extension.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Most extension.")]
		public float MaxExtension { get => this.GetF32(0x18); set => this.SetF32(0x18, value); }

		/// <summary>
		/// Offset added to the compression.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Offset added to the compression.")]
		public float CompressionHackOffset { get => this.GetF32(0x1C); set => this.SetF32(0x1C, value); }

		/// <summary>
		/// Returns the view as a string value.
		/// </summary>
		public override string ToString() => this.Label;
	}
}
