using CoreExtensions.IO;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.Shared.Parts.PhysicsParts
{
	/// <summary>
	/// Aerodynamics (AeroInfo, 0x10 bytes).
	/// </summary>
	public class AeroInfo : SubPart
	{
		/// <summary>
		/// Size of this part in the data.
		/// </summary>
		public const int SizeOf = 0x10;

		/// <summary>
		/// Drag.
		/// </summary>
		[AccessModifiable()]
		public float Drag { get; set; }

		/// <summary>
		/// Front downforce.
		/// </summary>
		[AccessModifiable()]
		public float FrontDownforce { get; set; }

		/// <summary>
		/// Rear downforce.
		/// </summary>
		[AccessModifiable()]
		public float RearDownforce { get; set; }

		/// <summary>
		/// Automatic downforce balance.
		/// </summary>
		[AccessModifiable()]
		public float AutoBalanceDownforce { get; set; }

		/// <summary>
		/// Initializes new instance of <see cref="AeroInfo"/>.
		/// </summary>
		public AeroInfo() { }

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new AeroInfo();
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Reads data using <see cref="BinaryReader"/> provided.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public void Read(BinaryReader br)
		{
			this.Drag = br.ReadSingle();
			this.FrontDownforce = br.ReadSingle();
			this.RearDownforce = br.ReadSingle();
			this.AutoBalanceDownforce = br.ReadSingle();
		}

		/// <summary>
		/// Writes data using <see cref="BinaryWriter"/> provided.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Write(BinaryWriter bw)
		{
			bw.Write(this.Drag);
			bw.Write(this.FrontDownforce);
			bw.Write(this.RearDownforce);
			bw.Write(this.AutoBalanceDownforce);
		}
	}
}
