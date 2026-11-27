using CoreExtensions.IO;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.Shared.Parts.PhysicsParts
{
	/// <summary>
	/// Steering, brakes and stability (ControlInfo, 0x30 bytes).
	/// </summary>
	public class ControlInfo : SubPart
	{
		/// <summary>
		/// Size of this part in the data.
		/// </summary>
		public const int SizeOf = 0x30;

		/// <summary>
		/// Steering.
		/// </summary>
		[AccessModifiable()]
		public float Steering { get; set; }

		/// <summary>
		/// Brake strength.
		/// </summary>
		[AccessModifiable()]
		public float Brake { get; set; }

		/// <summary>
		/// Hand brake strength.
		/// </summary>
		[AccessModifiable()]
		public float EBrake { get; set; }

		/// <summary>
		/// Brake bias.
		/// </summary>
		[AccessModifiable()]
		public float BrakeBias { get; set; }

		/// <summary>
		/// Yaw control.
		/// </summary>
		[AccessModifiable()]
		public float YawControl { get; set; }

		/// <summary>
		/// Arcade yaw control.
		/// </summary>
		[AccessModifiable()]
		public float YawControlNFS { get; set; }

		/// <summary>
		/// Maximum Z moment acceleration.
		/// </summary>
		[AccessModifiable()]
		public float MaxZMomentAcc { get; set; }

		/// <summary>
		/// Maximum Z moment acceleration, extreme handling.
		/// </summary>
		[AccessModifiable()]
		public float MaxZMomentAccExtreme { get; set; }

		/// <summary>
		/// Speed limiter.
		/// </summary>
		[AccessModifiable()]
		public float SpeedLimiter { get; set; }

		/// <summary>
		/// Initializes new instance of <see cref="ControlInfo"/>.
		/// </summary>
		public ControlInfo() { }

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new ControlInfo();
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Reads data using <see cref="BinaryReader"/> provided.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public void Read(BinaryReader br)
		{
			this.Steering = br.ReadSingle();
			this.Brake = br.ReadSingle();
			this.EBrake = br.ReadSingle();
			this.BrakeBias = br.ReadSingle();
			this.YawControl = br.ReadSingle();
			this.YawControlNFS = br.ReadSingle();
			this.MaxZMomentAcc = br.ReadSingle();
			this.MaxZMomentAccExtreme = br.ReadSingle();
			this.SpeedLimiter = br.ReadSingle();
			br.BaseStream.Position += 12;
		}

		/// <summary>
		/// Writes data using <see cref="BinaryWriter"/> provided.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Write(BinaryWriter bw)
		{
			bw.Write(this.Steering);
			bw.Write(this.Brake);
			bw.Write(this.EBrake);
			bw.Write(this.BrakeBias);
			bw.Write(this.YawControl);
			bw.Write(this.YawControlNFS);
			bw.Write(this.MaxZMomentAcc);
			bw.Write(this.MaxZMomentAccExtreme);
			bw.Write(this.SpeedLimiter);
			bw.WriteBytes(0, 12);
		}
	}
}
