using CoreExtensions.IO;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.Shared.Parts.PhysicsParts
{
	/// <summary>
	/// Engine or ECU upgrade (EngineUpgradeInfo, 0x40 bytes).
	/// </summary>
	public class EngineUpgradeInfo : SubPart
	{
		/// <summary>
		/// Size of this part in the data.
		/// </summary>
		public const int SizeOf = 0x40;

		/// <summary>
		/// Idle RPM adjustment.
		/// </summary>
		[AccessModifiable()]
		public float IdleRPMAdjust { get; set; }

		/// <summary>
		/// Red line RPM adjustment.
		/// </summary>
		[AccessModifiable()]
		public float RedLineRPMAdjust { get; set; }

		/// <summary>
		/// Maximum RPM adjustment.
		/// </summary>
		[AccessModifiable()]
		public float MaxRPMAdjust { get; set; }

		/// <summary>
		/// Moment of inertia adjustment.
		/// </summary>
		[AccessModifiable()]
		public float MomentOfInertiaAdjust { get; set; }

		/// <summary>
		/// Torque curve adjustment (1 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TorqueCurveAdjust1 { get; set; }

		/// <summary>
		/// Torque curve adjustment (2 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TorqueCurveAdjust2 { get; set; }

		/// <summary>
		/// Torque curve adjustment (3 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TorqueCurveAdjust3 { get; set; }

		/// <summary>
		/// Torque curve adjustment (4 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TorqueCurveAdjust4 { get; set; }

		/// <summary>
		/// Torque curve adjustment (5 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TorqueCurveAdjust5 { get; set; }

		/// <summary>
		/// Torque curve adjustment (6 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TorqueCurveAdjust6 { get; set; }

		/// <summary>
		/// Torque curve adjustment (7 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TorqueCurveAdjust7 { get; set; }

		/// <summary>
		/// Torque curve adjustment (8 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TorqueCurveAdjust8 { get; set; }

		/// <summary>
		/// Torque curve adjustment (9 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TorqueCurveAdjust9 { get; set; }

		/// <summary>
		/// Engine braking adjustment (1 of 3).
		/// </summary>
		[AccessModifiable()]
		public float EngineBrakingAdjust1 { get; set; }

		/// <summary>
		/// Engine braking adjustment (2 of 3).
		/// </summary>
		[AccessModifiable()]
		public float EngineBrakingAdjust2 { get; set; }

		/// <summary>
		/// Engine braking adjustment (3 of 3).
		/// </summary>
		[AccessModifiable()]
		public float EngineBrakingAdjust3 { get; set; }

		/// <summary>
		/// Initializes new instance of <see cref="EngineUpgradeInfo"/>.
		/// </summary>
		public EngineUpgradeInfo() { }

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new EngineUpgradeInfo();
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Reads data using <see cref="BinaryReader"/> provided.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public void Read(BinaryReader br)
		{
			this.IdleRPMAdjust = br.ReadSingle();
			this.RedLineRPMAdjust = br.ReadSingle();
			this.MaxRPMAdjust = br.ReadSingle();
			this.MomentOfInertiaAdjust = br.ReadSingle();
			this.TorqueCurveAdjust1 = br.ReadSingle();
			this.TorqueCurveAdjust2 = br.ReadSingle();
			this.TorqueCurveAdjust3 = br.ReadSingle();
			this.TorqueCurveAdjust4 = br.ReadSingle();
			this.TorqueCurveAdjust5 = br.ReadSingle();
			this.TorqueCurveAdjust6 = br.ReadSingle();
			this.TorqueCurveAdjust7 = br.ReadSingle();
			this.TorqueCurveAdjust8 = br.ReadSingle();
			this.TorqueCurveAdjust9 = br.ReadSingle();
			this.EngineBrakingAdjust1 = br.ReadSingle();
			this.EngineBrakingAdjust2 = br.ReadSingle();
			this.EngineBrakingAdjust3 = br.ReadSingle();
		}

		/// <summary>
		/// Writes data using <see cref="BinaryWriter"/> provided.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Write(BinaryWriter bw)
		{
			bw.Write(this.IdleRPMAdjust);
			bw.Write(this.RedLineRPMAdjust);
			bw.Write(this.MaxRPMAdjust);
			bw.Write(this.MomentOfInertiaAdjust);
			bw.Write(this.TorqueCurveAdjust1);
			bw.Write(this.TorqueCurveAdjust2);
			bw.Write(this.TorqueCurveAdjust3);
			bw.Write(this.TorqueCurveAdjust4);
			bw.Write(this.TorqueCurveAdjust5);
			bw.Write(this.TorqueCurveAdjust6);
			bw.Write(this.TorqueCurveAdjust7);
			bw.Write(this.TorqueCurveAdjust8);
			bw.Write(this.TorqueCurveAdjust9);
			bw.Write(this.EngineBrakingAdjust1);
			bw.Write(this.EngineBrakingAdjust2);
			bw.Write(this.EngineBrakingAdjust3);
		}
	}
}
