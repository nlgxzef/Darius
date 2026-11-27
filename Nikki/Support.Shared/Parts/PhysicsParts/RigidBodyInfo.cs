using CoreExtensions.IO;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.Shared.Parts.PhysicsParts
{
	/// <summary>
	/// Mass, size and inertia (RigidBodyInfo, 0x60 bytes).
	/// </summary>
	public class RigidBodyInfo : SubPart
	{
		/// <summary>
		/// Size of this part in the data.
		/// </summary>
		public const int SizeOf = 0x60;

		/// <summary>
		/// Mass.
		/// </summary>
		[AccessModifiable()]
		public float Mass { get; set; }

		/// <summary>
		/// Size on X.
		/// </summary>
		[AccessModifiable()]
		public float Xdim { get; set; }

		/// <summary>
		/// Size on Y.
		/// </summary>
		[AccessModifiable()]
		public float Ydim { get; set; }

		/// <summary>
		/// Size on Z.
		/// </summary>
		[AccessModifiable()]
		public float Zdim { get; set; }

		/// <summary>
		/// Inertia tensor, vector 0 axis X.
		/// </summary>
		[AccessModifiable()]
		public float InertiaTensor0X { get; set; }

		/// <summary>
		/// Inertia tensor, vector 0 axis Y.
		/// </summary>
		[AccessModifiable()]
		public float InertiaTensor0Y { get; set; }

		/// <summary>
		/// Inertia tensor, vector 0 axis Z.
		/// </summary>
		[AccessModifiable()]
		public float InertiaTensor0Z { get; set; }

		/// <summary>
		/// Inertia tensor, vector 0 axis W.
		/// </summary>
		[AccessModifiable()]
		public float InertiaTensor0W { get; set; }

		/// <summary>
		/// Inertia tensor, vector 1 axis X.
		/// </summary>
		[AccessModifiable()]
		public float InertiaTensor1X { get; set; }

		/// <summary>
		/// Inertia tensor, vector 1 axis Y.
		/// </summary>
		[AccessModifiable()]
		public float InertiaTensor1Y { get; set; }

		/// <summary>
		/// Inertia tensor, vector 1 axis Z.
		/// </summary>
		[AccessModifiable()]
		public float InertiaTensor1Z { get; set; }

		/// <summary>
		/// Inertia tensor, vector 1 axis W.
		/// </summary>
		[AccessModifiable()]
		public float InertiaTensor1W { get; set; }

		/// <summary>
		/// Inertia tensor, vector 2 axis X.
		/// </summary>
		[AccessModifiable()]
		public float InertiaTensor2X { get; set; }

		/// <summary>
		/// Inertia tensor, vector 2 axis Y.
		/// </summary>
		[AccessModifiable()]
		public float InertiaTensor2Y { get; set; }

		/// <summary>
		/// Inertia tensor, vector 2 axis Z.
		/// </summary>
		[AccessModifiable()]
		public float InertiaTensor2Z { get; set; }

		/// <summary>
		/// Inertia tensor, vector 2 axis W.
		/// </summary>
		[AccessModifiable()]
		public float InertiaTensor2W { get; set; }

		/// <summary>
		/// Inertia tensor, vector 3 axis X.
		/// </summary>
		[AccessModifiable()]
		public float InertiaTensor3X { get; set; }

		/// <summary>
		/// Inertia tensor, vector 3 axis Y.
		/// </summary>
		[AccessModifiable()]
		public float InertiaTensor3Y { get; set; }

		/// <summary>
		/// Inertia tensor, vector 3 axis Z.
		/// </summary>
		[AccessModifiable()]
		public float InertiaTensor3Z { get; set; }

		/// <summary>
		/// Inertia tensor, vector 3 axis W.
		/// </summary>
		[AccessModifiable()]
		public float InertiaTensor3W { get; set; }

		/// <summary>
		/// Inertia tensor Z extension.
		/// </summary>
		[AccessModifiable()]
		public float InertiaTensorZExtend { get; set; }

		/// <summary>
		/// Initializes new instance of <see cref="RigidBodyInfo"/>.
		/// </summary>
		public RigidBodyInfo() { }

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new RigidBodyInfo();
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Reads data using <see cref="BinaryReader"/> provided.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public void Read(BinaryReader br)
		{
			this.Mass = br.ReadSingle();
			this.Xdim = br.ReadSingle();
			this.Ydim = br.ReadSingle();
			this.Zdim = br.ReadSingle();
			this.InertiaTensor0X = br.ReadSingle();
			this.InertiaTensor0Y = br.ReadSingle();
			this.InertiaTensor0Z = br.ReadSingle();
			this.InertiaTensor0W = br.ReadSingle();
			this.InertiaTensor1X = br.ReadSingle();
			this.InertiaTensor1Y = br.ReadSingle();
			this.InertiaTensor1Z = br.ReadSingle();
			this.InertiaTensor1W = br.ReadSingle();
			this.InertiaTensor2X = br.ReadSingle();
			this.InertiaTensor2Y = br.ReadSingle();
			this.InertiaTensor2Z = br.ReadSingle();
			this.InertiaTensor2W = br.ReadSingle();
			this.InertiaTensor3X = br.ReadSingle();
			this.InertiaTensor3Y = br.ReadSingle();
			this.InertiaTensor3Z = br.ReadSingle();
			this.InertiaTensor3W = br.ReadSingle();
			this.InertiaTensorZExtend = br.ReadSingle();
			br.BaseStream.Position += 12;
		}

		/// <summary>
		/// Writes data using <see cref="BinaryWriter"/> provided.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Write(BinaryWriter bw)
		{
			bw.Write(this.Mass);
			bw.Write(this.Xdim);
			bw.Write(this.Ydim);
			bw.Write(this.Zdim);
			bw.Write(this.InertiaTensor0X);
			bw.Write(this.InertiaTensor0Y);
			bw.Write(this.InertiaTensor0Z);
			bw.Write(this.InertiaTensor0W);
			bw.Write(this.InertiaTensor1X);
			bw.Write(this.InertiaTensor1Y);
			bw.Write(this.InertiaTensor1Z);
			bw.Write(this.InertiaTensor1W);
			bw.Write(this.InertiaTensor2X);
			bw.Write(this.InertiaTensor2Y);
			bw.Write(this.InertiaTensor2Z);
			bw.Write(this.InertiaTensor2W);
			bw.Write(this.InertiaTensor3X);
			bw.Write(this.InertiaTensor3Y);
			bw.Write(this.InertiaTensor3Z);
			bw.Write(this.InertiaTensor3W);
			bw.Write(this.InertiaTensorZExtend);
			bw.WriteBytes(0, 12);
		}
	}
}
