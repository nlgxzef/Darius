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



namespace Nikki.Support.Underground2.Parts.TableParts
{
	/// <summary>
	/// How the car is shown on a magazine cover.
	/// </summary>
	public class FECarSetup : RecordView
	{
		/// <summary>
		/// Size of the view in bytes.
		/// </summary>
		[Browsable(false)]
		public override int ViewSize => 0x38;

		/// <summary>
		/// Hash of the setup name, for example CAR_SETUP_1.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Hash of the setup name, for example CAR_SETUP_1.")]
		public string Setup { get => this.GetHash(0x0); set => this.SetHash(0x0, value); }

		/// <summary>
		/// Car parts opened: 1 hood, 2 left door, 4 right door, 8 trunk.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Car parts opened: 1 hood, 2 left door, 4 right door, 8 trunk.")]
		[TypeConverter(typeof(HexConverter))]
		public uint OpenParts { get => this.GetU32(0x4); set => this.SetU32(0x4, value); }

		/// <summary>
		/// Car rotation, in degrees.
		/// </summary>
		[AccessModifiable()]
		[Category("Car")]
		[Description("Car rotation, in degrees.")]
		public float CarRotation { get => this.GetF32(0x8); set => this.SetF32(0x8, value); }

		/// <summary>
		/// Steering angle of the front tires.
		/// </summary>
		[AccessModifiable()]
		[Category("Car")]
		[Description("Steering angle of the front tires.")]
		public float TireSteerAngle { get => this.GetF32(0xC); set => this.SetF32(0xC, value); }

		/// <summary>
		/// Camera parameters given to the car select camera (the first may be the field of view or the orbit distance).
		/// </summary>
		[Category("Camera")]
		[Description("Camera parameters given to the car select camera (the first may be the field of view or the orbit distance).")]
		public ValueList CameraParameters => this.Floats(0x10, 9);

		/// <summary>
		/// Roll of the camera, in degrees.
		/// </summary>
		[AccessModifiable()]
		[Category("Camera")]
		[Description("Roll of the camera, in degrees.")]
		public float LookAtAxisRoll { get => this.GetF32(0x34); set => this.SetF32(0x34, value); }

		/// <summary>
		/// Returns the view as a string value.
		/// </summary>
		public override string ToString() => this.Label;
	}
}
