using CoreExtensions.IO;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.Underground1.Parts.InfoParts
{
	/// <summary>
	/// Engine sound tuning for one engine upgrade level (0x64 bytes). Read by the EAX tuner car sound code.
	/// </summary>
	public class EngineAudioInfo : SubPart
	{
		/// <summary>
		/// Size of this part in the data.
		/// </summary>
		public const int SizeOf = 0x64;

		/// <summary>
		/// Turbo spool volume.
		/// </summary>
		[AccessModifiable()]
		public short Vol_TurboSpool { get; set; }

		/// <summary>
		/// Turbo blow-off volume, first variant.
		/// </summary>
		[AccessModifiable()]
		public short Vol_TurboBlowoff1 { get; set; }

		/// <summary>
		/// Turbo blow-off volume, second variant.
		/// </summary>
		[AccessModifiable()]
		public short Vol_TurboBlowoff2 { get; set; }

		/// <summary>
		/// Nitrous volume.
		/// </summary>
		[AccessModifiable()]
		public short Vol_Nitrous { get; set; }

		/// <summary>
		/// Gear shift sound volume.
		/// </summary>
		[AccessModifiable()]
		public short Vol_Shift { get; set; }

		/// <summary>
		/// Off-throttle engine volume.
		/// </summary>
		[AccessModifiable()]
		public short Vol_EngineDecel { get; set; }

		/// <summary>
		/// On-throttle engine volume.
		/// </summary>
		[AccessModifiable()]
		public short Vol_EngineAccel { get; set; }

		/// <summary>
		/// Maximum turbo charge.
		/// </summary>
		[AccessModifiable()]
		public float TurboMaxCharge { get; set; }

		/// <summary>
		/// Up shift: RPM drop while disengaging.
		/// </summary>
		[AccessModifiable()]
		public short Up_Disengage_Fall_RPM { get; set; }

		/// <summary>
		/// Up shift: time of the RPM drop (ms).
		/// </summary>
		[AccessModifiable()]
		public short Up_Disengage_Fall_T { get; set; }

		/// <summary>
		/// Up shift: RPM rise while engaging.
		/// </summary>
		[AccessModifiable()]
		public short Up_Engaging_Rise_RPM { get; set; }

		/// <summary>
		/// Up shift: time of the RPM rise (ms).
		/// </summary>
		[AccessModifiable()]
		public short Up_Engaging_Rise_T { get; set; }

		/// <summary>
		/// Up shift: volume attack time (ms).
		/// </summary>
		[AccessModifiable()]
		public short Up_Engaging_Attack_T { get; set; }

		/// <summary>
		/// Up shift: volume attack target.
		/// </summary>
		[AccessModifiable()]
		public float Up_Engaging_Attack_Vol { get; set; }

		/// <summary>
		/// Up shift: delay before the shift sound (seconds).
		/// </summary>
		[AccessModifiable()]
		public float Up_Shift_Sound_Delay { get; set; }

		/// <summary>
		/// Down shift: RPM drop while disengaging.
		/// </summary>
		[AccessModifiable()]
		public short Down_Disengage_Fall_RPM { get; set; }

		/// <summary>
		/// Down shift: time of the RPM drop (ms).
		/// </summary>
		[AccessModifiable()]
		public short Down_Disengage_Fall_T { get; set; }

		/// <summary>
		/// Down shift: RPM rise while engaging.
		/// </summary>
		[AccessModifiable()]
		public short Down_Engaging_Rise_RPM { get; set; }

		/// <summary>
		/// Down shift: time of the RPM rise (ms).
		/// </summary>
		[AccessModifiable()]
		public short Down_Engaging_Rise_T { get; set; }

		/// <summary>
		/// Down shift: RPM fall while engaging.
		/// </summary>
		[AccessModifiable()]
		public short Down_Engaging_Fall_RPM { get; set; }

		/// <summary>
		/// Down shift: time of the RPM fall (ms).
		/// </summary>
		[AccessModifiable()]
		public short Down_Engaging_Fall_T { get; set; }

		/// <summary>
		/// Down shift: reattach time scale.
		/// </summary>
		[AccessModifiable()]
		public float Down_Reattach_Scale { get; set; }

		/// <summary>
		/// Down shift: delay before the shift sound (seconds).
		/// </summary>
		[AccessModifiable()]
		public float Down_Shift_Sound_Delay { get; set; }

		/// <summary>
		/// Fixed accel/decel mix for AI cars (0..1024).
		/// </summary>
		[AccessModifiable()]
		public short AI_Throttle { get; set; }

		/// <summary>
		/// Fixed engine-sound rotation (0-1024) used while the camera POV type is 2 (EAXTunerCar::RotationUpdate).
		/// </summary>
		[AccessModifiable()]
		public short EngineRotationForPOV2 { get; set; }

		/// <summary>
		/// Turbo spool time, divided by the current gear ratio.
		/// </summary>
		[AccessModifiable()]
		public float TurboChargeTime { get; set; }

		/// <summary>
		/// Turbo charge lost when spooling restarts.
		/// </summary>
		[AccessModifiable()]
		public float TurboRespoolDrop { get; set; }

		/// <summary>
		/// Engine volume added at full turbo charge.
		/// </summary>
		[AccessModifiable()]
		public float Vol_TurboEngineBoost { get; set; }

		/// <summary>
		/// How much turbo charge blends the decel layer toward accel.
		/// </summary>
		[AccessModifiable()]
		public float TurboDecelVolMix { get; set; }

		/// <summary>
		/// Time for the turbo charge to leak away (ms at full charge).
		/// </summary>
		[AccessModifiable()]
		public short TurboLeakTime { get; set; }

		/// <summary>
		/// Engine pitch offset.
		/// </summary>
		[AccessModifiable()]
		public short PitchOffset { get; set; }

		/// <summary>
		/// Initializes new instance of <see cref="EngineAudioInfo"/>.
		/// </summary>
		public EngineAudioInfo() { }

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new EngineAudioInfo();
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Reads data using <see cref="BinaryReader"/> provided.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public void Read(BinaryReader br)
		{
			this.Vol_TurboSpool = br.ReadInt16();
			this.Vol_TurboBlowoff1 = br.ReadInt16();
			this.Vol_TurboBlowoff2 = br.ReadInt16();
			this.Vol_Nitrous = br.ReadInt16();
			this.Vol_Shift = br.ReadInt16();
			this.Vol_EngineDecel = br.ReadInt16();
			this.Vol_EngineAccel = br.ReadInt16();
			br.BaseStream.Position += 2;
			this.TurboMaxCharge = br.ReadSingle();
			this.Up_Disengage_Fall_RPM = br.ReadInt16();
			this.Up_Disengage_Fall_T = br.ReadInt16();
			this.Up_Engaging_Rise_RPM = br.ReadInt16();
			this.Up_Engaging_Rise_T = br.ReadInt16();
			this.Up_Engaging_Attack_T = br.ReadInt16();
			br.BaseStream.Position += 2;
			this.Up_Engaging_Attack_Vol = br.ReadSingle();
			this.Up_Shift_Sound_Delay = br.ReadSingle();
			this.Down_Disengage_Fall_RPM = br.ReadInt16();
			this.Down_Disengage_Fall_T = br.ReadInt16();
			this.Down_Engaging_Rise_RPM = br.ReadInt16();
			this.Down_Engaging_Rise_T = br.ReadInt16();
			this.Down_Engaging_Fall_RPM = br.ReadInt16();
			this.Down_Engaging_Fall_T = br.ReadInt16();
			this.Down_Reattach_Scale = br.ReadSingle();
			this.Down_Shift_Sound_Delay = br.ReadSingle();
			this.AI_Throttle = br.ReadInt16();
			this.EngineRotationForPOV2 = br.ReadInt16();
			this.TurboChargeTime = br.ReadSingle();
			this.TurboRespoolDrop = br.ReadSingle();
			this.Vol_TurboEngineBoost = br.ReadSingle();
			this.TurboDecelVolMix = br.ReadSingle();
			this.TurboLeakTime = br.ReadInt16();
			this.PitchOffset = br.ReadInt16();
			br.BaseStream.Position += 16;
		}

		/// <summary>
		/// Writes data using <see cref="BinaryWriter"/> provided.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Write(BinaryWriter bw)
		{
			bw.Write(this.Vol_TurboSpool);
			bw.Write(this.Vol_TurboBlowoff1);
			bw.Write(this.Vol_TurboBlowoff2);
			bw.Write(this.Vol_Nitrous);
			bw.Write(this.Vol_Shift);
			bw.Write(this.Vol_EngineDecel);
			bw.Write(this.Vol_EngineAccel);
			bw.WriteBytes(0, 2);
			bw.Write(this.TurboMaxCharge);
			bw.Write(this.Up_Disengage_Fall_RPM);
			bw.Write(this.Up_Disengage_Fall_T);
			bw.Write(this.Up_Engaging_Rise_RPM);
			bw.Write(this.Up_Engaging_Rise_T);
			bw.Write(this.Up_Engaging_Attack_T);
			bw.WriteBytes(0, 2);
			bw.Write(this.Up_Engaging_Attack_Vol);
			bw.Write(this.Up_Shift_Sound_Delay);
			bw.Write(this.Down_Disengage_Fall_RPM);
			bw.Write(this.Down_Disengage_Fall_T);
			bw.Write(this.Down_Engaging_Rise_RPM);
			bw.Write(this.Down_Engaging_Rise_T);
			bw.Write(this.Down_Engaging_Fall_RPM);
			bw.Write(this.Down_Engaging_Fall_T);
			bw.Write(this.Down_Reattach_Scale);
			bw.Write(this.Down_Shift_Sound_Delay);
			bw.Write(this.AI_Throttle);
			bw.Write(this.EngineRotationForPOV2);
			bw.Write(this.TurboChargeTime);
			bw.Write(this.TurboRespoolDrop);
			bw.Write(this.Vol_TurboEngineBoost);
			bw.Write(this.TurboDecelVolMix);
			bw.Write(this.TurboLeakTime);
			bw.Write(this.PitchOffset);
			bw.WriteBytes(0, 16);
		}
	}
}
