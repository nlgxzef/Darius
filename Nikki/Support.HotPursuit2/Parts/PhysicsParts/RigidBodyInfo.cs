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
	/// Mass, size and inertia (RigidBodyInfo, 0x50 bytes).
	/// </summary>
	public class RigidBodyInfo : RecordView
	{
		/// <summary>
		/// Size of the view in bytes.
		/// </summary>
		[Browsable(false)]
		public override int ViewSize => 0x50;

		/// <summary>
		/// Mass in tonnes.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Mass in tonnes.")]
		public float Mass { get => this.GetF32(0x0); set => this.SetF32(0x0, value); }

		/// <summary>
		/// Length, from which the inertia tensor was made.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Length, from which the inertia tensor was made.")]
		public float Length { get => this.GetF32(0x4); set => this.SetF32(0x4, value); }

		/// <summary>
		/// Width, from which the inertia tensor was made.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Width, from which the inertia tensor was made.")]
		public float Width { get => this.GetF32(0x8); set => this.SetF32(0x8, value); }

		/// <summary>
		/// Height, from which the inertia tensor was made.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Height, from which the inertia tensor was made.")]
		public float Height { get => this.GetF32(0xC); set => this.SetF32(0xC, value); }

		/// <summary>
		/// Inertia tensor, row 0, X.
		/// </summary>
		[AccessModifiable()]
		[Category("Inertia")]
		[Description("Inertia tensor, row 0, X.")]
		public float InertiaTensor0X { get => this.GetF32(0x10); set => this.SetF32(0x10, value); }

		/// <summary>
		/// Inertia tensor, row 0, Y.
		/// </summary>
		[AccessModifiable()]
		[Category("Inertia")]
		[Description("Inertia tensor, row 0, Y.")]
		public float InertiaTensor0Y { get => this.GetF32(0x14); set => this.SetF32(0x14, value); }

		/// <summary>
		/// Inertia tensor, row 0, Z.
		/// </summary>
		[AccessModifiable()]
		[Category("Inertia")]
		[Description("Inertia tensor, row 0, Z.")]
		public float InertiaTensor0Z { get => this.GetF32(0x18); set => this.SetF32(0x18, value); }

		/// <summary>
		/// Inertia tensor, row 0, W.
		/// </summary>
		[AccessModifiable()]
		[Category("Inertia")]
		[Description("Inertia tensor, row 0, W.")]
		public float InertiaTensor0W { get => this.GetF32(0x1C); set => this.SetF32(0x1C, value); }

		/// <summary>
		/// Inertia tensor, row 1, X.
		/// </summary>
		[AccessModifiable()]
		[Category("Inertia")]
		[Description("Inertia tensor, row 1, X.")]
		public float InertiaTensor1X { get => this.GetF32(0x20); set => this.SetF32(0x20, value); }

		/// <summary>
		/// Inertia tensor, row 1, Y.
		/// </summary>
		[AccessModifiable()]
		[Category("Inertia")]
		[Description("Inertia tensor, row 1, Y.")]
		public float InertiaTensor1Y { get => this.GetF32(0x24); set => this.SetF32(0x24, value); }

		/// <summary>
		/// Inertia tensor, row 1, Z.
		/// </summary>
		[AccessModifiable()]
		[Category("Inertia")]
		[Description("Inertia tensor, row 1, Z.")]
		public float InertiaTensor1Z { get => this.GetF32(0x28); set => this.SetF32(0x28, value); }

		/// <summary>
		/// Inertia tensor, row 1, W.
		/// </summary>
		[AccessModifiable()]
		[Category("Inertia")]
		[Description("Inertia tensor, row 1, W.")]
		public float InertiaTensor1W { get => this.GetF32(0x2C); set => this.SetF32(0x2C, value); }

		/// <summary>
		/// Inertia tensor, row 2, X.
		/// </summary>
		[AccessModifiable()]
		[Category("Inertia")]
		[Description("Inertia tensor, row 2, X.")]
		public float InertiaTensor2X { get => this.GetF32(0x30); set => this.SetF32(0x30, value); }

		/// <summary>
		/// Inertia tensor, row 2, Y.
		/// </summary>
		[AccessModifiable()]
		[Category("Inertia")]
		[Description("Inertia tensor, row 2, Y.")]
		public float InertiaTensor2Y { get => this.GetF32(0x34); set => this.SetF32(0x34, value); }

		/// <summary>
		/// Inertia tensor, row 2, Z.
		/// </summary>
		[AccessModifiable()]
		[Category("Inertia")]
		[Description("Inertia tensor, row 2, Z.")]
		public float InertiaTensor2Z { get => this.GetF32(0x38); set => this.SetF32(0x38, value); }

		/// <summary>
		/// Inertia tensor, row 2, W.
		/// </summary>
		[AccessModifiable()]
		[Category("Inertia")]
		[Description("Inertia tensor, row 2, W.")]
		public float InertiaTensor2W { get => this.GetF32(0x3C); set => this.SetF32(0x3C, value); }

		/// <summary>
		/// Inertia tensor, row 3, X.
		/// </summary>
		[AccessModifiable()]
		[Category("Inertia")]
		[Description("Inertia tensor, row 3, X.")]
		public float InertiaTensor3X { get => this.GetF32(0x40); set => this.SetF32(0x40, value); }

		/// <summary>
		/// Inertia tensor, row 3, Y.
		/// </summary>
		[AccessModifiable()]
		[Category("Inertia")]
		[Description("Inertia tensor, row 3, Y.")]
		public float InertiaTensor3Y { get => this.GetF32(0x44); set => this.SetF32(0x44, value); }

		/// <summary>
		/// Inertia tensor, row 3, Z.
		/// </summary>
		[AccessModifiable()]
		[Category("Inertia")]
		[Description("Inertia tensor, row 3, Z.")]
		public float InertiaTensor3Z { get => this.GetF32(0x48); set => this.SetF32(0x48, value); }

		/// <summary>
		/// Inertia tensor, row 3, W.
		/// </summary>
		[AccessModifiable()]
		[Category("Inertia")]
		[Description("Inertia tensor, row 3, W.")]
		public float InertiaTensor3W { get => this.GetF32(0x4C); set => this.SetF32(0x4C, value); }

		/// <summary>
		/// Returns the view as a string value.
		/// </summary>
		public override string ToString() => this.Label;
	}
}
