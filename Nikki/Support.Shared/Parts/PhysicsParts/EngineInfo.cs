using CoreExtensions.IO;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.Shared.Parts.PhysicsParts
{
	/// <summary>
	/// Engine (EngineInfo, 0x70 bytes).
	/// </summary>
	public class EngineInfo : SubPart
	{
		/// <summary>
		/// Size of this part in the data.
		/// </summary>
		public const int SizeOf = 0x70;

		/// <summary>
		/// Idle RPM.
		/// </summary>
		[AccessModifiable()]
		public float IdleRPM { get; set; }

		/// <summary>
		/// Red line RPM.
		/// </summary>
		[AccessModifiable()]
		public float RedLineRPM { get; set; }

		/// <summary>
		/// Maximum RPM.
		/// </summary>
		[AccessModifiable()]
		public float MaxRPM { get; set; }

		/// <summary>
		/// Moment of inertia.
		/// </summary>
		[AccessModifiable()]
		public float MomentOfInertia { get; set; }

		/// <summary>
		/// Torque curve point (1 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TorqueCurve1 { get; set; }

		/// <summary>
		/// Torque curve point (2 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TorqueCurve2 { get; set; }

		/// <summary>
		/// Torque curve point (3 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TorqueCurve3 { get; set; }

		/// <summary>
		/// Torque curve point (4 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TorqueCurve4 { get; set; }

		/// <summary>
		/// Torque curve point (5 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TorqueCurve5 { get; set; }

		/// <summary>
		/// Torque curve point (6 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TorqueCurve6 { get; set; }

		/// <summary>
		/// Torque curve point (7 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TorqueCurve7 { get; set; }

		/// <summary>
		/// Torque curve point (8 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TorqueCurve8 { get; set; }

		/// <summary>
		/// Torque curve point (9 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TorqueCurve9 { get; set; }

		/// <summary>
		/// Turbo torque curve point (1 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TurboTorqueCurve1 { get; set; }

		/// <summary>
		/// Turbo torque curve point (2 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TurboTorqueCurve2 { get; set; }

		/// <summary>
		/// Turbo torque curve point (3 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TurboTorqueCurve3 { get; set; }

		/// <summary>
		/// Turbo torque curve point (4 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TurboTorqueCurve4 { get; set; }

		/// <summary>
		/// Turbo torque curve point (5 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TurboTorqueCurve5 { get; set; }

		/// <summary>
		/// Turbo torque curve point (6 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TurboTorqueCurve6 { get; set; }

		/// <summary>
		/// Turbo torque curve point (7 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TurboTorqueCurve7 { get; set; }

		/// <summary>
		/// Turbo torque curve point (8 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TurboTorqueCurve8 { get; set; }

		/// <summary>
		/// Turbo torque curve point (9 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TurboTorqueCurve9 { get; set; }

		/// <summary>
		/// Engine braking value (1 of 3).
		/// </summary>
		[AccessModifiable()]
		public float EngineBraking1 { get; set; }

		/// <summary>
		/// Engine braking value (2 of 3).
		/// </summary>
		[AccessModifiable()]
		public float EngineBraking2 { get; set; }

		/// <summary>
		/// Engine braking value (3 of 3).
		/// </summary>
		[AccessModifiable()]
		public float EngineBraking3 { get; set; }

		/// <summary>
		/// Initializes new instance of <see cref="EngineInfo"/>.
		/// </summary>
		public EngineInfo() { }

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new EngineInfo();
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Reads data using <see cref="BinaryReader"/> provided.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public void Read(BinaryReader br)
		{
			this.IdleRPM = br.ReadSingle();
			this.RedLineRPM = br.ReadSingle();
			this.MaxRPM = br.ReadSingle();
			this.MomentOfInertia = br.ReadSingle();
			this.TorqueCurve1 = br.ReadSingle();
			this.TorqueCurve2 = br.ReadSingle();
			this.TorqueCurve3 = br.ReadSingle();
			this.TorqueCurve4 = br.ReadSingle();
			this.TorqueCurve5 = br.ReadSingle();
			this.TorqueCurve6 = br.ReadSingle();
			this.TorqueCurve7 = br.ReadSingle();
			this.TorqueCurve8 = br.ReadSingle();
			this.TorqueCurve9 = br.ReadSingle();
			this.TurboTorqueCurve1 = br.ReadSingle();
			this.TurboTorqueCurve2 = br.ReadSingle();
			this.TurboTorqueCurve3 = br.ReadSingle();
			this.TurboTorqueCurve4 = br.ReadSingle();
			this.TurboTorqueCurve5 = br.ReadSingle();
			this.TurboTorqueCurve6 = br.ReadSingle();
			this.TurboTorqueCurve7 = br.ReadSingle();
			this.TurboTorqueCurve8 = br.ReadSingle();
			this.TurboTorqueCurve9 = br.ReadSingle();
			this.EngineBraking1 = br.ReadSingle();
			this.EngineBraking2 = br.ReadSingle();
			this.EngineBraking3 = br.ReadSingle();
			br.BaseStream.Position += 12;
		}

		/// <summary>
		/// Writes data using <see cref="BinaryWriter"/> provided.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Write(BinaryWriter bw)
		{
			bw.Write(this.IdleRPM);
			bw.Write(this.RedLineRPM);
			bw.Write(this.MaxRPM);
			bw.Write(this.MomentOfInertia);
			bw.Write(this.TorqueCurve1);
			bw.Write(this.TorqueCurve2);
			bw.Write(this.TorqueCurve3);
			bw.Write(this.TorqueCurve4);
			bw.Write(this.TorqueCurve5);
			bw.Write(this.TorqueCurve6);
			bw.Write(this.TorqueCurve7);
			bw.Write(this.TorqueCurve8);
			bw.Write(this.TorqueCurve9);
			bw.Write(this.TurboTorqueCurve1);
			bw.Write(this.TurboTorqueCurve2);
			bw.Write(this.TurboTorqueCurve3);
			bw.Write(this.TurboTorqueCurve4);
			bw.Write(this.TurboTorqueCurve5);
			bw.Write(this.TurboTorqueCurve6);
			bw.Write(this.TurboTorqueCurve7);
			bw.Write(this.TurboTorqueCurve8);
			bw.Write(this.TurboTorqueCurve9);
			bw.Write(this.EngineBraking1);
			bw.Write(this.EngineBraking2);
			bw.Write(this.EngineBraking3);
			bw.WriteBytes(0, 12);
		}
	}
}
