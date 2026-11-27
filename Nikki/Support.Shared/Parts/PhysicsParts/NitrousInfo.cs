using CoreExtensions.IO;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.Shared.Parts.PhysicsParts
{
	/// <summary>
	/// Nitrous (NitrousInfo / NitrousUpgradeInfo, 0x10 bytes).
	/// </summary>
	public class NitrousInfo : SubPart
	{
		/// <summary>
		/// Size of this part in the data.
		/// </summary>
		public const int SizeOf = 0x10;

		/// <summary>
		/// Total nitrous.
		/// </summary>
		[AccessModifiable()]
		public float TotalNOS { get; set; }

		/// <summary>
		/// Number of bursts.
		/// </summary>
		[AccessModifiable()]
		public int NumBursts { get; set; }

		/// <summary>
		/// Recharge time.
		/// </summary>
		[AccessModifiable()]
		public float RechargeTime { get; set; }

		/// <summary>
		/// Torque added while nitrous is on.
		/// </summary>
		[AccessModifiable()]
		public float TorqueAdditive { get; set; }

		/// <summary>
		/// Initializes new instance of <see cref="NitrousInfo"/>.
		/// </summary>
		public NitrousInfo() { }

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new NitrousInfo();
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Reads data using <see cref="BinaryReader"/> provided.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public void Read(BinaryReader br)
		{
			this.TotalNOS = br.ReadSingle();
			this.NumBursts = br.ReadInt32();
			this.RechargeTime = br.ReadSingle();
			this.TorqueAdditive = br.ReadSingle();
		}

		/// <summary>
		/// Writes data using <see cref="BinaryWriter"/> provided.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Write(BinaryWriter bw)
		{
			bw.Write(this.TotalNOS);
			bw.Write(this.NumBursts);
			bw.Write(this.RechargeTime);
			bw.Write(this.TorqueAdditive);
		}
	}
}
