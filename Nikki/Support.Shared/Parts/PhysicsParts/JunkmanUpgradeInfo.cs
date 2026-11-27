using CoreExtensions.IO;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.Shared.Parts.PhysicsParts
{
	/// <summary>
	/// Junkman upgrade (JunkmanUpgradeInfo, 0x90 bytes).
	/// </summary>
	public class JunkmanUpgradeInfo : SubPart
	{
		/// <summary>
		/// Size of this part in the data.
		/// </summary>
		public const int SizeOf = 0x90;

		/// <summary>
		/// Weight reduction.
		/// </summary>
		[AccessModifiable()]
		public float WeightReduction { get; set; }

		/// <summary>
		/// Drivetrain torque split.
		/// </summary>
		[AccessModifiable()]
		public float DriveTrainTorqueSplit { get; set; }

		/// <summary>
		/// Nitrous torque added.
		/// </summary>
		[AccessModifiable()]
		public float NOSTorqueAdditive { get; set; }

		/// <summary>
		/// Brake added.
		/// </summary>
		[AccessModifiable()]
		public float BrakeAdditive { get; set; }

		/// <summary>
		/// Static friction added (1 of 2).
		/// </summary>
		[AccessModifiable()]
		public float StaticFrictionAdditive1 { get; set; }

		/// <summary>
		/// Static friction added (2 of 2).
		/// </summary>
		[AccessModifiable()]
		public float StaticFrictionAdditive2 { get; set; }

		/// <summary>
		/// Dynamic friction added (1 of 2).
		/// </summary>
		[AccessModifiable()]
		public float DynamicFrictionAdditive1 { get; set; }

		/// <summary>
		/// Dynamic friction added (2 of 2).
		/// </summary>
		[AccessModifiable()]
		public float DynamicFrictionAdditive2 { get; set; }

		/// <summary>
		/// Engine torque added (1 of 9).
		/// </summary>
		[AccessModifiable()]
		public float EngineTorqueAdditive1 { get; set; }

		/// <summary>
		/// Engine torque added (2 of 9).
		/// </summary>
		[AccessModifiable()]
		public float EngineTorqueAdditive2 { get; set; }

		/// <summary>
		/// Engine torque added (3 of 9).
		/// </summary>
		[AccessModifiable()]
		public float EngineTorqueAdditive3 { get; set; }

		/// <summary>
		/// Engine torque added (4 of 9).
		/// </summary>
		[AccessModifiable()]
		public float EngineTorqueAdditive4 { get; set; }

		/// <summary>
		/// Engine torque added (5 of 9).
		/// </summary>
		[AccessModifiable()]
		public float EngineTorqueAdditive5 { get; set; }

		/// <summary>
		/// Engine torque added (6 of 9).
		/// </summary>
		[AccessModifiable()]
		public float EngineTorqueAdditive6 { get; set; }

		/// <summary>
		/// Engine torque added (7 of 9).
		/// </summary>
		[AccessModifiable()]
		public float EngineTorqueAdditive7 { get; set; }

		/// <summary>
		/// Engine torque added (8 of 9).
		/// </summary>
		[AccessModifiable()]
		public float EngineTorqueAdditive8 { get; set; }

		/// <summary>
		/// Engine torque added (9 of 9).
		/// </summary>
		[AccessModifiable()]
		public float EngineTorqueAdditive9 { get; set; }

		/// <summary>
		/// ECU torque added (1 of 9).
		/// </summary>
		[AccessModifiable()]
		public float ECUTorqueAdditive1 { get; set; }

		/// <summary>
		/// ECU torque added (2 of 9).
		/// </summary>
		[AccessModifiable()]
		public float ECUTorqueAdditive2 { get; set; }

		/// <summary>
		/// ECU torque added (3 of 9).
		/// </summary>
		[AccessModifiable()]
		public float ECUTorqueAdditive3 { get; set; }

		/// <summary>
		/// ECU torque added (4 of 9).
		/// </summary>
		[AccessModifiable()]
		public float ECUTorqueAdditive4 { get; set; }

		/// <summary>
		/// ECU torque added (5 of 9).
		/// </summary>
		[AccessModifiable()]
		public float ECUTorqueAdditive5 { get; set; }

		/// <summary>
		/// ECU torque added (6 of 9).
		/// </summary>
		[AccessModifiable()]
		public float ECUTorqueAdditive6 { get; set; }

		/// <summary>
		/// ECU torque added (7 of 9).
		/// </summary>
		[AccessModifiable()]
		public float ECUTorqueAdditive7 { get; set; }

		/// <summary>
		/// ECU torque added (8 of 9).
		/// </summary>
		[AccessModifiable()]
		public float ECUTorqueAdditive8 { get; set; }

		/// <summary>
		/// ECU torque added (9 of 9).
		/// </summary>
		[AccessModifiable()]
		public float ECUTorqueAdditive9 { get; set; }

		/// <summary>
		/// Turbo torque added (1 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TurboTorqueAdditive1 { get; set; }

		/// <summary>
		/// Turbo torque added (2 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TurboTorqueAdditive2 { get; set; }

		/// <summary>
		/// Turbo torque added (3 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TurboTorqueAdditive3 { get; set; }

		/// <summary>
		/// Turbo torque added (4 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TurboTorqueAdditive4 { get; set; }

		/// <summary>
		/// Turbo torque added (5 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TurboTorqueAdditive5 { get; set; }

		/// <summary>
		/// Turbo torque added (6 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TurboTorqueAdditive6 { get; set; }

		/// <summary>
		/// Turbo torque added (7 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TurboTorqueAdditive7 { get; set; }

		/// <summary>
		/// Turbo torque added (8 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TurboTorqueAdditive8 { get; set; }

		/// <summary>
		/// Turbo torque added (9 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TurboTorqueAdditive9 { get; set; }

		/// <summary>
		/// Initializes new instance of <see cref="JunkmanUpgradeInfo"/>.
		/// </summary>
		public JunkmanUpgradeInfo() { }

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new JunkmanUpgradeInfo();
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Reads data using <see cref="BinaryReader"/> provided.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public void Read(BinaryReader br)
		{
			this.WeightReduction = br.ReadSingle();
			this.DriveTrainTorqueSplit = br.ReadSingle();
			this.NOSTorqueAdditive = br.ReadSingle();
			this.BrakeAdditive = br.ReadSingle();
			this.StaticFrictionAdditive1 = br.ReadSingle();
			this.StaticFrictionAdditive2 = br.ReadSingle();
			this.DynamicFrictionAdditive1 = br.ReadSingle();
			this.DynamicFrictionAdditive2 = br.ReadSingle();
			this.EngineTorqueAdditive1 = br.ReadSingle();
			this.EngineTorqueAdditive2 = br.ReadSingle();
			this.EngineTorqueAdditive3 = br.ReadSingle();
			this.EngineTorqueAdditive4 = br.ReadSingle();
			this.EngineTorqueAdditive5 = br.ReadSingle();
			this.EngineTorqueAdditive6 = br.ReadSingle();
			this.EngineTorqueAdditive7 = br.ReadSingle();
			this.EngineTorqueAdditive8 = br.ReadSingle();
			this.EngineTorqueAdditive9 = br.ReadSingle();
			this.ECUTorqueAdditive1 = br.ReadSingle();
			this.ECUTorqueAdditive2 = br.ReadSingle();
			this.ECUTorqueAdditive3 = br.ReadSingle();
			this.ECUTorqueAdditive4 = br.ReadSingle();
			this.ECUTorqueAdditive5 = br.ReadSingle();
			this.ECUTorqueAdditive6 = br.ReadSingle();
			this.ECUTorqueAdditive7 = br.ReadSingle();
			this.ECUTorqueAdditive8 = br.ReadSingle();
			this.ECUTorqueAdditive9 = br.ReadSingle();
			this.TurboTorqueAdditive1 = br.ReadSingle();
			this.TurboTorqueAdditive2 = br.ReadSingle();
			this.TurboTorqueAdditive3 = br.ReadSingle();
			this.TurboTorqueAdditive4 = br.ReadSingle();
			this.TurboTorqueAdditive5 = br.ReadSingle();
			this.TurboTorqueAdditive6 = br.ReadSingle();
			this.TurboTorqueAdditive7 = br.ReadSingle();
			this.TurboTorqueAdditive8 = br.ReadSingle();
			this.TurboTorqueAdditive9 = br.ReadSingle();
			br.BaseStream.Position += 4;
		}

		/// <summary>
		/// Writes data using <see cref="BinaryWriter"/> provided.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Write(BinaryWriter bw)
		{
			bw.Write(this.WeightReduction);
			bw.Write(this.DriveTrainTorqueSplit);
			bw.Write(this.NOSTorqueAdditive);
			bw.Write(this.BrakeAdditive);
			bw.Write(this.StaticFrictionAdditive1);
			bw.Write(this.StaticFrictionAdditive2);
			bw.Write(this.DynamicFrictionAdditive1);
			bw.Write(this.DynamicFrictionAdditive2);
			bw.Write(this.EngineTorqueAdditive1);
			bw.Write(this.EngineTorqueAdditive2);
			bw.Write(this.EngineTorqueAdditive3);
			bw.Write(this.EngineTorqueAdditive4);
			bw.Write(this.EngineTorqueAdditive5);
			bw.Write(this.EngineTorqueAdditive6);
			bw.Write(this.EngineTorqueAdditive7);
			bw.Write(this.EngineTorqueAdditive8);
			bw.Write(this.EngineTorqueAdditive9);
			bw.Write(this.ECUTorqueAdditive1);
			bw.Write(this.ECUTorqueAdditive2);
			bw.Write(this.ECUTorqueAdditive3);
			bw.Write(this.ECUTorqueAdditive4);
			bw.Write(this.ECUTorqueAdditive5);
			bw.Write(this.ECUTorqueAdditive6);
			bw.Write(this.ECUTorqueAdditive7);
			bw.Write(this.ECUTorqueAdditive8);
			bw.Write(this.ECUTorqueAdditive9);
			bw.Write(this.TurboTorqueAdditive1);
			bw.Write(this.TurboTorqueAdditive2);
			bw.Write(this.TurboTorqueAdditive3);
			bw.Write(this.TurboTorqueAdditive4);
			bw.Write(this.TurboTorqueAdditive5);
			bw.Write(this.TurboTorqueAdditive6);
			bw.Write(this.TurboTorqueAdditive7);
			bw.Write(this.TurboTorqueAdditive8);
			bw.Write(this.TurboTorqueAdditive9);
			bw.WriteBytes(0, 4);
		}
	}
}
