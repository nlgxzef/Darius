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
	/// Engine sound (0x90 bytes).
	/// </summary>
	public class EngineAudioInfo : RecordView
	{
		/// <summary>
		/// Size of the view in bytes.
		/// </summary>
		[Browsable(false)]
		public override int ViewSize => 0x90;

		/// <summary>
		/// Sound region of the engine sounds.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Sound region of the engine sounds.")]
		public string SoundRegionName { get => this.GetString(0x0, 0x20); set => this.SetString(0x0, 0x20, value); }

		/// <summary>
		/// No reader found.
		/// </summary>
		[AccessModifiable()]
		[Category("Unknown")]
		[Description("No reader found.")]
		public float Unknown20 { get => this.GetF32(0x20); set => this.SetF32(0x20, value); }

		/// <summary>
		/// Engine sample of AI cars: AIEngine0 plus this.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Engine sample of AI cars: AIEngine0 plus this.")]
		public ushort AIEngineSampleIndex { get => this.GetU16(0x24); set => this.SetU16(0x24, value); }

		/// <summary>
		/// Prefix of the engine and horn samples.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Prefix of the engine and horn samples.")]
		public string SamplePrefix { get => this.GetString(0x26, 8); set => this.SetString(0x26, 8, value); }

		/// <summary>
		/// RPM below the red line at which the red line sound starts.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("RPM below the red line at which the red line sound starts.")]
		public ushort RedlineSoundOffsetRPM { get => this.GetU16(0x2E); set => this.SetU16(0x2E, value); }

		/// <summary>
		/// Mix levels of the engine sound.
		/// </summary>
		[Category("Main")]
		[Description("Mix levels of the engine sound.")]
		public ValueList MixLevels => this.Bytes(0x30, 4);

		/// <summary>
		/// Range of the engine pitch in cents.
		/// </summary>
		[AccessModifiable()]
		[Category("Pitch")]
		[Description("Range of the engine pitch in cents.")]
		public short PitchRangeCents { get => this.GetS16(0x34); set => this.SetS16(0x34, value); }

		/// <summary>
		/// Offset of the engine pitch in cents.
		/// </summary>
		[AccessModifiable()]
		[Category("Pitch")]
		[Description("Offset of the engine pitch in cents.")]
		public short PitchOffsetCents { get => this.GetS16(0x36); set => this.SetS16(0x36, value); }

		/// <summary>
		/// Pitch offset of sample lelo in cents.
		/// </summary>
		[AccessModifiable()]
		[Category("Pitch")]
		[Description("Pitch offset of sample lelo in cents.")]
		public short PitchOffset_lelo { get => this.GetS16(0x38); set => this.SetS16(0x38, value); }

		/// <summary>
		/// Pitch offset of sample lemd in cents.
		/// </summary>
		[AccessModifiable()]
		[Category("Pitch")]
		[Description("Pitch offset of sample lemd in cents.")]
		public short PitchOffset_lemd { get => this.GetS16(0x3A); set => this.SetS16(0x3A, value); }

		/// <summary>
		/// Pitch offset of sample lehi in cents.
		/// </summary>
		[AccessModifiable()]
		[Category("Pitch")]
		[Description("Pitch offset of sample lehi in cents.")]
		public short PitchOffset_lehi { get => this.GetS16(0x3C); set => this.SetS16(0x3C, value); }

		/// <summary>
		/// Pitch offset of sample lxlo in cents.
		/// </summary>
		[AccessModifiable()]
		[Category("Pitch")]
		[Description("Pitch offset of sample lxlo in cents.")]
		public short PitchOffset_lxlo { get => this.GetS16(0x3E); set => this.SetS16(0x3E, value); }

		/// <summary>
		/// Pitch offset of sample lxmd in cents.
		/// </summary>
		[AccessModifiable()]
		[Category("Pitch")]
		[Description("Pitch offset of sample lxmd in cents.")]
		public short PitchOffset_lxmd { get => this.GetS16(0x40); set => this.SetS16(0x40, value); }

		/// <summary>
		/// Pitch offset of sample lxhi in cents.
		/// </summary>
		[AccessModifiable()]
		[Category("Pitch")]
		[Description("Pitch offset of sample lxhi in cents.")]
		public short PitchOffset_lxhi { get => this.GetS16(0x42); set => this.SetS16(0x42, value); }

		/// <summary>
		/// Pitch offset of sample ceid in cents.
		/// </summary>
		[AccessModifiable()]
		[Category("Pitch")]
		[Description("Pitch offset of sample ceid in cents.")]
		public short PitchOffset_ceid { get => this.GetS16(0x44); set => this.SetS16(0x44, value); }

		/// <summary>
		/// Pitch offset of sample cemd in cents.
		/// </summary>
		[AccessModifiable()]
		[Category("Pitch")]
		[Description("Pitch offset of sample cemd in cents.")]
		public short PitchOffset_cemd { get => this.GetS16(0x46); set => this.SetS16(0x46, value); }

		/// <summary>
		/// Pitch offset of sample cehi in cents.
		/// </summary>
		[AccessModifiable()]
		[Category("Pitch")]
		[Description("Pitch offset of sample cehi in cents.")]
		public short PitchOffset_cehi { get => this.GetS16(0x48); set => this.SetS16(0x48, value); }

		/// <summary>
		/// Pitch offset of sample cxid in cents.
		/// </summary>
		[AccessModifiable()]
		[Category("Pitch")]
		[Description("Pitch offset of sample cxid in cents.")]
		public short PitchOffset_cxid { get => this.GetS16(0x4A); set => this.SetS16(0x4A, value); }

		/// <summary>
		/// Pitch offset of sample cxmd in cents.
		/// </summary>
		[AccessModifiable()]
		[Category("Pitch")]
		[Description("Pitch offset of sample cxmd in cents.")]
		public short PitchOffset_cxmd { get => this.GetS16(0x4C); set => this.SetS16(0x4C, value); }

		/// <summary>
		/// Pitch offset of sample cxhi in cents.
		/// </summary>
		[AccessModifiable()]
		[Category("Pitch")]
		[Description("Pitch offset of sample cxhi in cents.")]
		public short PitchOffset_cxhi { get => this.GetS16(0x4E); set => this.SetS16(0x4E, value); }

		/// <summary>
		/// Volume of sample lelo.
		/// </summary>
		[AccessModifiable()]
		[Category("Volume")]
		[Description("Volume of sample lelo.")]
		public float Volume_lelo { get => this.GetF32(0x50); set => this.SetF32(0x50, value); }

		/// <summary>
		/// Volume of sample lemd.
		/// </summary>
		[AccessModifiable()]
		[Category("Volume")]
		[Description("Volume of sample lemd.")]
		public float Volume_lemd { get => this.GetF32(0x54); set => this.SetF32(0x54, value); }

		/// <summary>
		/// Volume of sample lehi.
		/// </summary>
		[AccessModifiable()]
		[Category("Volume")]
		[Description("Volume of sample lehi.")]
		public float Volume_lehi { get => this.GetF32(0x58); set => this.SetF32(0x58, value); }

		/// <summary>
		/// Volume of sample lxlo.
		/// </summary>
		[AccessModifiable()]
		[Category("Volume")]
		[Description("Volume of sample lxlo.")]
		public float Volume_lxlo { get => this.GetF32(0x5C); set => this.SetF32(0x5C, value); }

		/// <summary>
		/// Volume of sample lxmd.
		/// </summary>
		[AccessModifiable()]
		[Category("Volume")]
		[Description("Volume of sample lxmd.")]
		public float Volume_lxmd { get => this.GetF32(0x60); set => this.SetF32(0x60, value); }

		/// <summary>
		/// Volume of sample lxhi.
		/// </summary>
		[AccessModifiable()]
		[Category("Volume")]
		[Description("Volume of sample lxhi.")]
		public float Volume_lxhi { get => this.GetF32(0x64); set => this.SetF32(0x64, value); }

		/// <summary>
		/// Volume of sample ceid.
		/// </summary>
		[AccessModifiable()]
		[Category("Volume")]
		[Description("Volume of sample ceid.")]
		public float Volume_ceid { get => this.GetF32(0x68); set => this.SetF32(0x68, value); }

		/// <summary>
		/// Volume of sample cemd.
		/// </summary>
		[AccessModifiable()]
		[Category("Volume")]
		[Description("Volume of sample cemd.")]
		public float Volume_cemd { get => this.GetF32(0x6C); set => this.SetF32(0x6C, value); }

		/// <summary>
		/// Volume of sample cehi.
		/// </summary>
		[AccessModifiable()]
		[Category("Volume")]
		[Description("Volume of sample cehi.")]
		public float Volume_cehi { get => this.GetF32(0x70); set => this.SetF32(0x70, value); }

		/// <summary>
		/// Volume of sample cxid.
		/// </summary>
		[AccessModifiable()]
		[Category("Volume")]
		[Description("Volume of sample cxid.")]
		public float Volume_cxid { get => this.GetF32(0x74); set => this.SetF32(0x74, value); }

		/// <summary>
		/// Volume of sample cxmd.
		/// </summary>
		[AccessModifiable()]
		[Category("Volume")]
		[Description("Volume of sample cxmd.")]
		public float Volume_cxmd { get => this.GetF32(0x78); set => this.SetF32(0x78, value); }

		/// <summary>
		/// Volume of sample cxhi.
		/// </summary>
		[AccessModifiable()]
		[Category("Volume")]
		[Description("Volume of sample cxhi.")]
		public float Volume_cxhi { get => this.GetF32(0x7C); set => this.SetF32(0x7C, value); }

		/// <summary>
		/// RPM added to the red line to get the sound red line, which scales the engine sound against the shift point of the gear.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("RPM added to the red line to get the sound red line, which scales the engine sound against the shift point of the gear.")]
		public short ShiftSoundRedlineOffsetRpm { get => this.GetS16(0x80); set => this.SetS16(0x80, value); }

		/// <summary>
		/// RPM added to the engine sound in top gear (0, 250 or 500).
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("RPM added to the engine sound in top gear (0, 250 or 500).")]
		public short TopGearSoundRpmOffset { get => this.GetS16(0x82); set => this.SetS16(0x82, value); }

		/// <summary>
		/// 0 in vanilla.
		/// </summary>
		[Browsable(false)]
		[Category("Unused")]
		[Description("0 in vanilla.")]
		public ValueList Padding84 => this.Ints(0x84, 3);

		/// <summary>
		/// Returns the view as a string value.
		/// </summary>
		public override string ToString() => this.Label;
	}
}
