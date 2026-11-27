using CoreExtensions.IO;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.Shared.Parts.PhysicsParts
{
	/// <summary>
	/// Lowering part of a suspension upgrade (end of SuspensionUpgradeInfo, 0x10 bytes).
	/// </summary>
	public class SuspensionLoweringInfo : SubPart
	{
		/// <summary>
		/// Size of this part in the data.
		/// </summary>
		public const int SizeOf = 0x10;

		/// <summary>
		/// Center of gravity lowering.
		/// </summary>
		[AccessModifiable()]
		public float COGLowering { get; set; }

		/// <summary>
		/// Front ride height lowering.
		/// </summary>
		[AccessModifiable()]
		public float FrontLowering { get; set; }

		/// <summary>
		/// Rear ride height lowering.
		/// </summary>
		[AccessModifiable()]
		public float RearLowering { get; set; }

		/// <summary>
		/// Initializes new instance of <see cref="SuspensionLoweringInfo"/>.
		/// </summary>
		public SuspensionLoweringInfo() { }

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new SuspensionLoweringInfo();
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Reads data using <see cref="BinaryReader"/> provided.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public void Read(BinaryReader br)
		{
			this.COGLowering = br.ReadSingle();
			this.FrontLowering = br.ReadSingle();
			this.RearLowering = br.ReadSingle();
			br.BaseStream.Position += 4;
		}

		/// <summary>
		/// Writes data using <see cref="BinaryWriter"/> provided.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Write(BinaryWriter bw)
		{
			bw.Write(this.COGLowering);
			bw.Write(this.FrontLowering);
			bw.Write(this.RearLowering);
			bw.WriteBytes(0, 4);
		}
	}
}
