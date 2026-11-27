using CoreExtensions.IO;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.Shared.Parts.PhysicsParts
{
	/// <summary>
	/// Turbo upgrade (TurboUpgradeInfo, 0x30 bytes).
	/// </summary>
	public class TurboUpgradeInfo : SubPart
	{
		/// <summary>
		/// Size of this part in the data.
		/// </summary>
		public const int SizeOf = 0x30;

		/// <summary>
		/// Torque added (1 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TorqueAdditive1 { get; set; }

		/// <summary>
		/// Torque added (2 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TorqueAdditive2 { get; set; }

		/// <summary>
		/// Torque added (3 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TorqueAdditive3 { get; set; }

		/// <summary>
		/// Torque added (4 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TorqueAdditive4 { get; set; }

		/// <summary>
		/// Torque added (5 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TorqueAdditive5 { get; set; }

		/// <summary>
		/// Torque added (6 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TorqueAdditive6 { get; set; }

		/// <summary>
		/// Torque added (7 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TorqueAdditive7 { get; set; }

		/// <summary>
		/// Torque added (8 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TorqueAdditive8 { get; set; }

		/// <summary>
		/// Torque added (9 of 9).
		/// </summary>
		[AccessModifiable()]
		public float TorqueAdditive9 { get; set; }

		/// <summary>
		/// Initializes new instance of <see cref="TurboUpgradeInfo"/>.
		/// </summary>
		public TurboUpgradeInfo() { }

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new TurboUpgradeInfo();
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Reads data using <see cref="BinaryReader"/> provided.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public void Read(BinaryReader br)
		{
			this.TorqueAdditive1 = br.ReadSingle();
			this.TorqueAdditive2 = br.ReadSingle();
			this.TorqueAdditive3 = br.ReadSingle();
			this.TorqueAdditive4 = br.ReadSingle();
			this.TorqueAdditive5 = br.ReadSingle();
			this.TorqueAdditive6 = br.ReadSingle();
			this.TorqueAdditive7 = br.ReadSingle();
			this.TorqueAdditive8 = br.ReadSingle();
			this.TorqueAdditive9 = br.ReadSingle();
			br.BaseStream.Position += 12;
		}

		/// <summary>
		/// Writes data using <see cref="BinaryWriter"/> provided.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Write(BinaryWriter bw)
		{
			bw.Write(this.TorqueAdditive1);
			bw.Write(this.TorqueAdditive2);
			bw.Write(this.TorqueAdditive3);
			bw.Write(this.TorqueAdditive4);
			bw.Write(this.TorqueAdditive5);
			bw.Write(this.TorqueAdditive6);
			bw.Write(this.TorqueAdditive7);
			bw.Write(this.TorqueAdditive8);
			bw.Write(this.TorqueAdditive9);
			bw.WriteBytes(0, 12);
		}
	}
}
