using CoreExtensions.IO;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.Shared.Parts.PhysicsParts
{
	/// <summary>
	/// Spoiler or ground effects upgrade (SpoilerUpgradeInfo / GroundEffectsUpgradeInfo, 0x10 bytes).
	/// </summary>
	public class AeroUpgradeInfo : SubPart
	{
		/// <summary>
		/// Size of this part in the data.
		/// </summary>
		public const int SizeOf = 0x10;

		/// <summary>
		/// Front downforce adjustment.
		/// </summary>
		[AccessModifiable()]
		public float FrontDownforceAdjust { get; set; }

		/// <summary>
		/// Rear downforce adjustment.
		/// </summary>
		[AccessModifiable()]
		public float RearDownforceAdjust { get; set; }

		/// <summary>
		/// Automatic balance adjustment.
		/// </summary>
		[AccessModifiable()]
		public float AutoBalanceAdjust { get; set; }

		/// <summary>
		/// Initializes new instance of <see cref="AeroUpgradeInfo"/>.
		/// </summary>
		public AeroUpgradeInfo() { }

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new AeroUpgradeInfo();
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Reads data using <see cref="BinaryReader"/> provided.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public void Read(BinaryReader br)
		{
			this.FrontDownforceAdjust = br.ReadSingle();
			this.RearDownforceAdjust = br.ReadSingle();
			this.AutoBalanceAdjust = br.ReadSingle();
			br.BaseStream.Position += 4;
		}

		/// <summary>
		/// Writes data using <see cref="BinaryWriter"/> provided.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Write(BinaryWriter bw)
		{
			bw.Write(this.FrontDownforceAdjust);
			bw.Write(this.RearDownforceAdjust);
			bw.Write(this.AutoBalanceAdjust);
			bw.WriteBytes(0, 4);
		}
	}
}
