using CoreExtensions.IO;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.Shared.Parts.PhysicsParts
{
	/// <summary>
	/// Tire grip (TireInfo, 0x20 bytes).
	/// </summary>
	public class TireInfo : SubPart
	{
		/// <summary>
		/// Size of this part in the data.
		/// </summary>
		public const int SizeOf = 0x20;

		/// <summary>
		/// Maximum slip angle.
		/// </summary>
		[AccessModifiable()]
		public float MaxSlipAngle { get; set; }

		/// <summary>
		/// Maximum load.
		/// </summary>
		[AccessModifiable()]
		public float MaxLoad { get; set; }

		/// <summary>
		/// Force scale.
		/// </summary>
		[AccessModifiable()]
		public float ForceScale { get; set; }

		/// <summary>
		/// Static friction coefficient.
		/// </summary>
		[AccessModifiable()]
		public float StaticFrictionCoefficient { get; set; }

		/// <summary>
		/// Dynamic friction coefficient.
		/// </summary>
		[AccessModifiable()]
		public float DynamicFrictionCoefficient { get; set; }

		/// <summary>
		/// Initializes new instance of <see cref="TireInfo"/>.
		/// </summary>
		public TireInfo() { }

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new TireInfo();
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Reads data using <see cref="BinaryReader"/> provided.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public void Read(BinaryReader br)
		{
			this.MaxSlipAngle = br.ReadSingle();
			this.MaxLoad = br.ReadSingle();
			this.ForceScale = br.ReadSingle();
			this.StaticFrictionCoefficient = br.ReadSingle();
			this.DynamicFrictionCoefficient = br.ReadSingle();
			br.BaseStream.Position += 12;
		}

		/// <summary>
		/// Writes data using <see cref="BinaryWriter"/> provided.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Write(BinaryWriter bw)
		{
			bw.Write(this.MaxSlipAngle);
			bw.Write(this.MaxLoad);
			bw.Write(this.ForceScale);
			bw.Write(this.StaticFrictionCoefficient);
			bw.Write(this.DynamicFrictionCoefficient);
			bw.WriteBytes(0, 12);
		}
	}
}
