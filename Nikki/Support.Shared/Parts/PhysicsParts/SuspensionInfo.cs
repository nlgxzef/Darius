using CoreExtensions.IO;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.Shared.Parts.PhysicsParts
{
	/// <summary>
	/// Suspension of one axle (SuspensionInfo, 0x20 bytes).
	/// </summary>
	public class SuspensionInfo : SubPart
	{
		/// <summary>
		/// Size of this part in the data.
		/// </summary>
		public const int SizeOf = 0x20;

		/// <summary>
		/// Spring progression.
		/// </summary>
		[AccessModifiable()]
		public float Progression { get; set; }

		/// <summary>
		/// Spring stiffness.
		/// </summary>
		[AccessModifiable()]
		public float Stiffness { get; set; }

		/// <summary>
		/// Damping, first value.
		/// </summary>
		[AccessModifiable()]
		public float Damping1 { get; set; }

		/// <summary>
		/// Damping, second value.
		/// </summary>
		[AccessModifiable()]
		public float Damping2 { get; set; }

		/// <summary>
		/// Sway bar stiffness.
		/// </summary>
		[AccessModifiable()]
		public float SwayBarStiffness { get; set; }

		/// <summary>
		/// Bump stop, first value.
		/// </summary>
		[AccessModifiable()]
		public float BumpStop1 { get; set; }

		/// <summary>
		/// Bump stop, second value.
		/// </summary>
		[AccessModifiable()]
		public float BumpStop2 { get; set; }

		/// <summary>
		/// Maximum compression shown on the model.
		/// </summary>
		[AccessModifiable()]
		public float MaxRenderingCompression { get; set; }

		/// <summary>
		/// Initializes new instance of <see cref="SuspensionInfo"/>.
		/// </summary>
		public SuspensionInfo() { }

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new SuspensionInfo();
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Reads data using <see cref="BinaryReader"/> provided.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public void Read(BinaryReader br)
		{
			this.Progression = br.ReadSingle();
			this.Stiffness = br.ReadSingle();
			this.Damping1 = br.ReadSingle();
			this.Damping2 = br.ReadSingle();
			this.SwayBarStiffness = br.ReadSingle();
			this.BumpStop1 = br.ReadSingle();
			this.BumpStop2 = br.ReadSingle();
			this.MaxRenderingCompression = br.ReadSingle();
		}

		/// <summary>
		/// Writes data using <see cref="BinaryWriter"/> provided.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Write(BinaryWriter bw)
		{
			bw.Write(this.Progression);
			bw.Write(this.Stiffness);
			bw.Write(this.Damping1);
			bw.Write(this.Damping2);
			bw.Write(this.SwayBarStiffness);
			bw.Write(this.BumpStop1);
			bw.Write(this.BumpStop2);
			bw.Write(this.MaxRenderingCompression);
		}
	}
}
