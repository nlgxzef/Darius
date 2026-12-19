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
	/// A camera angle of the cover car.
	/// </summary>
	public class MagazineCamera : RecordView
	{
		/// <summary>
		/// Size of the view in bytes.
		/// </summary>
		[Browsable(false)]
		public override int ViewSize => 0x38;

		/// <summary>
		/// Hash of the camera name, for example Angle_1 (case sensitive).
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Hash of the camera name, for example Angle_1 (case sensitive).")]
		public string Camera { get => this.GetHash(0x8); set => this.SetHash(0x8, value); }

		/// <summary>
		/// Horizontal orientation.
		/// </summary>
		[AccessModifiable()]
		[Category("Orientation")]
		[Description("Horizontal orientation.")]
		public float OrientationH { get => this.GetF32(0xC); set => this.SetF32(0xC, value); }

		/// <summary>
		/// Vertical orientation.
		/// </summary>
		[AccessModifiable()]
		[Category("Orientation")]
		[Description("Vertical orientation.")]
		public float OrientationV { get => this.GetF32(0x10); set => this.SetF32(0x10, value); }

		/// <summary>
		/// Z orientation.
		/// </summary>
		[AccessModifiable()]
		[Category("Orientation")]
		[Description("Z orientation.")]
		public float OrientationZ { get => this.GetF32(0x14); set => this.SetF32(0x14, value); }

		/// <summary>
		/// X offset.
		/// </summary>
		[AccessModifiable()]
		[Category("Offset")]
		[Description("X offset.")]
		public float OffsetX { get => this.GetF32(0x18); set => this.SetF32(0x18, value); }

		/// <summary>
		/// Y offset.
		/// </summary>
		[AccessModifiable()]
		[Category("Offset")]
		[Description("Y offset.")]
		public float OffsetY { get => this.GetF32(0x1C); set => this.SetF32(0x1C, value); }

		/// <summary>
		/// Z offset.
		/// </summary>
		[AccessModifiable()]
		[Category("Offset")]
		[Description("Z offset.")]
		public float OffsetZ { get => this.GetF32(0x20); set => this.SetF32(0x20, value); }

		/// <summary>
		/// Field of view.
		/// </summary>
		[AccessModifiable()]
		[Category("Orientation")]
		[Description("Field of view.")]
		public float FOV { get => this.GetF32(0x24); set => this.SetF32(0x24, value); }

		/// <summary>
		/// Roll angle.
		/// </summary>
		[AccessModifiable()]
		[Category("Orientation")]
		[Description("Roll angle.")]
		public float RollAngle { get => this.GetF32(0x28); set => this.SetF32(0x28, value); }

		/// <summary>
		/// X of the point looked at.
		/// </summary>
		[AccessModifiable()]
		[Category("Look At")]
		[Description("X of the point looked at.")]
		public float LookAtX { get => this.GetF32(0x2C); set => this.SetF32(0x2C, value); }

		/// <summary>
		/// Y of the point looked at.
		/// </summary>
		[AccessModifiable()]
		[Category("Look At")]
		[Description("Y of the point looked at.")]
		public float LookAtY { get => this.GetF32(0x30); set => this.SetF32(0x30, value); }

		/// <summary>
		/// Z of the point looked at.
		/// </summary>
		[AccessModifiable()]
		[Category("Look At")]
		[Description("Z of the point looked at.")]
		public float LookAtZ { get => this.GetF32(0x34); set => this.SetF32(0x34, value); }

		/// <summary>
		/// Returns the view as a string value.
		/// </summary>
		public override string ToString() => this.Label;
	}
}
