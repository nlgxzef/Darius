using CoreExtensions.IO;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.Shared.Parts.PhysicsParts
{
	/// <summary>
	/// Weight reduction upgrade (WeightReductionUpgradeInfo, 0x10 bytes).
	/// </summary>
	public class WeightReductionUpgradeInfo : SubPart
	{
		/// <summary>
		/// Size of this part in the data.
		/// </summary>
		public const int SizeOf = 0x10;

		/// <summary>
		/// Fraction of the base weight.
		/// </summary>
		[AccessModifiable()]
		public float FractionOfBaseWeight { get; set; }

		/// <summary>
		/// Center of gravity moved forward.
		/// </summary>
		[AccessModifiable()]
		public float ForwardCOGAdjustment { get; set; }

		/// <summary>
		/// Inertia tensor Z extension.
		/// </summary>
		[AccessModifiable()]
		public float InertiaTensorZExtend { get; set; }

		/// <summary>
		/// Initializes new instance of <see cref="WeightReductionUpgradeInfo"/>.
		/// </summary>
		public WeightReductionUpgradeInfo() { }

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new WeightReductionUpgradeInfo();
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Reads data using <see cref="BinaryReader"/> provided.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public void Read(BinaryReader br)
		{
			this.FractionOfBaseWeight = br.ReadSingle();
			this.ForwardCOGAdjustment = br.ReadSingle();
			this.InertiaTensorZExtend = br.ReadSingle();
			br.BaseStream.Position += 4;
		}

		/// <summary>
		/// Writes data using <see cref="BinaryWriter"/> provided.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Write(BinaryWriter bw)
		{
			bw.Write(this.FractionOfBaseWeight);
			bw.Write(this.ForwardCOGAdjustment);
			bw.Write(this.InertiaTensorZExtend);
			bw.WriteBytes(0, 4);
		}
	}
}
