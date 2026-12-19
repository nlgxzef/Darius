using CoreExtensions.Conversions;
using Nikki.Reflection.Attributes;
using Nikki.Support.Shared.Class;
using Nikki.Utils;
using System.ComponentModel;



namespace Nikki.Support.Underground2.Parts.TableParts
{
	/// <summary>
	/// A car setup of the showcase magazine shot: where the camera is around the car (SCCarSetup).
	/// </summary>
	public class SCCarSetup : RecordView
	{
		/// <summary>
		/// Size of the view in bytes.
		/// </summary>
		[Browsable(false)]
		public override int ViewSize => 0x2C;

		/// <summary>
		/// Hash of the setup name, which magazine setups use.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Hash of the setup name, which magazine setups use.")]
		public string Setup { get => this.GetHash(0x0); set => this.SetHash(0x0, value); }

		/// <summary>
		/// No reader found. 0 in vanilla.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("No reader found. 0 in vanilla.")]
		[TypeConverter(typeof(HexConverter))]
		public uint Unknown04 { get => this.GetU32(0x4); set => this.SetU32(0x4, value); }

		/// <summary>
		/// Angle of the camera around the car, in degrees.
		/// </summary>
		[AccessModifiable()]
		[Category("Camera")]
		[Description("Angle of the camera around the car, in degrees.")]
		public float Azimuth { get => this.GetF32(0x8); set => this.SetF32(0x8, value); }

		/// <summary>
		/// Angle of the camera above the car, in degrees.
		/// </summary>
		[AccessModifiable()]
		[Category("Camera")]
		[Description("Angle of the camera above the car, in degrees.")]
		public float Elevation { get => this.GetF32(0xC); set => this.SetF32(0xC, value); }

		/// <summary>
		/// Distance of the camera from the point it looks at.
		/// </summary>
		[AccessModifiable()]
		[Category("Camera")]
		[Description("Distance of the camera from the point it looks at.")]
		public float Distance { get => this.GetF32(0x10); set => this.SetF32(0x10, value); }

		/// <summary>
		/// Point the camera looks at, from the car, in the car's axes.
		/// </summary>
		[Category("Camera")]
		[Description("Point the camera looks at, from the car, in the car's axes.")]
		public ValueList TargetOffset => this.Floats(0x14, ValueList.Vector);

		/// <summary>
		/// Field of view, in degrees.
		/// </summary>
		[AccessModifiable()]
		[Category("Lens")]
		[Description("Field of view, in degrees.")]
		public float FieldOfView { get => this.GetF32(0x20); set => this.SetF32(0x20, value); }

		/// <summary>
		/// Focal distance of the camera.
		/// </summary>
		[AccessModifiable()]
		[Category("Lens")]
		[Description("Focal distance of the camera.")]
		public float FocalDistance { get => this.GetF32(0x24); set => this.SetF32(0x24, value); }

		/// <summary>
		/// Depth of field of the camera.
		/// </summary>
		[AccessModifiable()]
		[Category("Lens")]
		[Description("Depth of field of the camera.")]
		public float DepthOfField { get => this.GetF32(0x28); set => this.SetF32(0x28, value); }

		/// <summary>
		/// Returns the label of the view.
		/// </summary>
		public override string ToString() => this.Label;
	}
}
