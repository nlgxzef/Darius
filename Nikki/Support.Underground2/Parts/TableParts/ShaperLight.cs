using Nikki.Reflection.Attributes;
using Nikki.Support.Shared.Class;
using Nikki.Utils;
using System.ComponentModel;



namespace Nikki.Support.Underground2.Parts.TableParts
{
	/// <summary>
	/// Space a shaper light is placed in.
	/// </summary>
	public enum ShaperLightMode : uint
	{
		/// <summary>
		/// The light stays still in the world.
		/// </summary>
		LIGHT_WORLD_SPACE = 0,

		/// <summary>
		/// The light turns with the camera.
		/// </summary>
		LIGHT_CAMERA_SPACE = 1,
	}

	/// <summary>
	/// A light of a shaper light rig (eShaperLight).
	/// </summary>
	public class ShaperLight : RecordView
	{
		/// <summary>
		/// Size of the view in bytes.
		/// </summary>
		[Browsable(false)]
		public override int ViewSize => 0x1C;

		/// <summary>
		/// Space the light is placed in; the game takes any value but 0 as camera space.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Space the light is placed in; the game takes any value but 0 as camera space.")]
		public ShaperLightMode Mode { get => (ShaperLightMode)this.GetU32(0x0); set => this.SetU32(0x0, (uint)value); }

		/// <summary>
		/// Horizontal angle of the light, in degrees.
		/// </summary>
		[AccessModifiable()]
		[Category("Direction")]
		[Description("Horizontal angle of the light, in degrees.")]
		public float Theta { get => this.GetF32(0x4); set => this.SetF32(0x4, value); }

		/// <summary>
		/// Vertical angle of the light, in degrees.
		/// </summary>
		[AccessModifiable()]
		[Category("Direction")]
		[Description("Vertical angle of the light, in degrees.")]
		public float Phi { get => this.GetF32(0x8); set => this.SetF32(0x8, value); }

		/// <summary>
		/// Colour of the light.
		/// </summary>
		[Category("Colour")]
		[Description("Colour of the light.")]
		public ValueList Colour => this.Floats(0xC, new[] { "Red", "Green", "Blue" });

		/// <summary>
		/// Brightness the colour is multiplied by.
		/// </summary>
		[AccessModifiable()]
		[Category("Colour")]
		[Description("Brightness the colour is multiplied by.")]
		public float Scale { get => this.GetF32(0x18); set => this.SetF32(0x18, value); }

		/// <summary>
		/// Returns the label of the view.
		/// </summary>
		public override string ToString() => this.Label;
	}
}
