using CoreExtensions.IO;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.Shared.Parts.PhysicsParts
{
	/// <summary>
	/// Brake upgrade (BrakeUpgradeInfo, 0x10 bytes).
	/// </summary>
	public class BrakeUpgradeInfo : SubPart
	{
		/// <summary>
		/// Size of this part in the data.
		/// </summary>
		public const int SizeOf = 0x10;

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
		/// Steering.
		/// </summary>
		[AccessModifiable()]
		public float Steering { get; set; }

		/// <summary>
		/// Initializes new instance of <see cref="BrakeUpgradeInfo"/>.
		/// </summary>
		public BrakeUpgradeInfo() { }

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new BrakeUpgradeInfo();
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Reads data using <see cref="BinaryReader"/> provided.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public void Read(BinaryReader br)
		{
			this.Brake = br.ReadSingle();
			this.EBrake = br.ReadSingle();
			this.BrakeBias = br.ReadSingle();
			this.Steering = br.ReadSingle();
		}

		/// <summary>
		/// Writes data using <see cref="BinaryWriter"/> provided.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Write(BinaryWriter bw)
		{
			bw.Write(this.Brake);
			bw.Write(this.EBrake);
			bw.Write(this.BrakeBias);
			bw.Write(this.Steering);
		}
	}
}
