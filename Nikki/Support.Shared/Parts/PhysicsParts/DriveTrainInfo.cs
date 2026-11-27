using CoreExtensions.IO;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.Shared.Parts.PhysicsParts
{
	/// <summary>
	/// Gearbox and drivetrain (DriveTrainInfo / TransmissionUpgradeInfo, 0x40 bytes).
	/// </summary>
	public class DriveTrainInfo : SubPart
	{
		/// <summary>
		/// Size of this part in the data.
		/// </summary>
		public const int SizeOf = 0x40;

		/// <summary>
		/// Shift up point.
		/// </summary>
		[AccessModifiable()]
		public float ShiftUpPoint { get; set; }

		/// <summary>
		/// Shift down RPM.
		/// </summary>
		[AccessModifiable()]
		public float ShiftDownRPM { get; set; }

		/// <summary>
		/// Final drive, first value.
		/// </summary>
		[AccessModifiable()]
		public float FinalDrive1 { get; set; }

		/// <summary>
		/// Final drive, second value.
		/// </summary>
		[AccessModifiable()]
		public float FinalDrive2 { get; set; }

		/// <summary>
		/// Front/rear torque split.
		/// </summary>
		[AccessModifiable()]
		public float TorqueSplit { get; set; }

		/// <summary>
		/// Clutch stiffness.
		/// </summary>
		[AccessModifiable()]
		public float ClutchStiffness { get; set; }

		/// <summary>
		/// Number of forward gears.
		/// </summary>
		[AccessModifiable()]
		public int NumGears { get; set; }

		/// <summary>
		/// Shift speed.
		/// </summary>
		[AccessModifiable()]
		public float ShiftSpeed { get; set; }

		/// <summary>
		/// Gear ratio, reverse.
		/// </summary>
		[AccessModifiable()]
		public float GearRatioR { get; set; }

		/// <summary>
		/// Gear ratio, neutral.
		/// </summary>
		[AccessModifiable()]
		public float GearRatioN { get; set; }

		/// <summary>
		/// Gear ratio, forward gear (1 of 6).
		/// </summary>
		[AccessModifiable()]
		public float GearRatio1 { get; set; }

		/// <summary>
		/// Gear ratio, forward gear (2 of 6).
		/// </summary>
		[AccessModifiable()]
		public float GearRatio2 { get; set; }

		/// <summary>
		/// Gear ratio, forward gear (3 of 6).
		/// </summary>
		[AccessModifiable()]
		public float GearRatio3 { get; set; }

		/// <summary>
		/// Gear ratio, forward gear (4 of 6).
		/// </summary>
		[AccessModifiable()]
		public float GearRatio4 { get; set; }

		/// <summary>
		/// Gear ratio, forward gear (5 of 6).
		/// </summary>
		[AccessModifiable()]
		public float GearRatio5 { get; set; }

		/// <summary>
		/// Gear ratio, forward gear (6 of 6).
		/// </summary>
		[AccessModifiable()]
		public float GearRatio6 { get; set; }

		/// <summary>
		/// Initializes new instance of <see cref="DriveTrainInfo"/>.
		/// </summary>
		public DriveTrainInfo() { }

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new DriveTrainInfo();
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Reads data using <see cref="BinaryReader"/> provided.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public void Read(BinaryReader br)
		{
			this.ShiftUpPoint = br.ReadSingle();
			this.ShiftDownRPM = br.ReadSingle();
			this.FinalDrive1 = br.ReadSingle();
			this.FinalDrive2 = br.ReadSingle();
			this.TorqueSplit = br.ReadSingle();
			this.ClutchStiffness = br.ReadSingle();
			this.NumGears = br.ReadInt32();
			this.ShiftSpeed = br.ReadSingle();
			this.GearRatioR = br.ReadSingle();
			this.GearRatioN = br.ReadSingle();
			this.GearRatio1 = br.ReadSingle();
			this.GearRatio2 = br.ReadSingle();
			this.GearRatio3 = br.ReadSingle();
			this.GearRatio4 = br.ReadSingle();
			this.GearRatio5 = br.ReadSingle();
			this.GearRatio6 = br.ReadSingle();
		}

		/// <summary>
		/// Writes data using <see cref="BinaryWriter"/> provided.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Write(BinaryWriter bw)
		{
			bw.Write(this.ShiftUpPoint);
			bw.Write(this.ShiftDownRPM);
			bw.Write(this.FinalDrive1);
			bw.Write(this.FinalDrive2);
			bw.Write(this.TorqueSplit);
			bw.Write(this.ClutchStiffness);
			bw.Write(this.NumGears);
			bw.Write(this.ShiftSpeed);
			bw.Write(this.GearRatioR);
			bw.Write(this.GearRatioN);
			bw.Write(this.GearRatio1);
			bw.Write(this.GearRatio2);
			bw.Write(this.GearRatio3);
			bw.Write(this.GearRatio4);
			bw.Write(this.GearRatio5);
			bw.Write(this.GearRatio6);
		}
	}
}
