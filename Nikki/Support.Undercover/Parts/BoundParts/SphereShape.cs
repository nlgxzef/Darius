using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Support.Undercover.Class;
using Nikki.Reflection.Enum;
using System.IO;
using System.ComponentModel;

namespace Nikki.Support.Undercover.Parts.BoundParts
{
	/// <summary>
	/// <see cref="SphereShape"/> is a unit vertex for <see cref="Collision"/>.
	/// </summary>
	public class SphereShape : CollisionShape
	{
		/// <summary>
		/// Convex radius of the shape (hkpConvexShape::m_radius): 0.05, the Havok default, for boxes and hulls; the sphere radius for spheres.
		/// </summary>
		[AccessModifiable()]
		public float Radius { get; set; }

		/// <summary>
		/// Havok class of this shape.
		/// </summary>
		[Browsable(false)]
		public override CollisionClass ClassID => CollisionClass.hkpSphereShape;

		/// <summary>
		/// Size of this shape in the data of its collision.
		/// </summary>
		[Browsable(false)]
		public override int Size => 0x20;

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new SphereShape()
			{
				Radius = this.Radius
			};

			return this.CopyTemplate(result);
		}

		/// <summary>
		/// Disassembles array into <see cref="SphereShape"/> properties.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read <see cref="SphereShape"/> with.</param>
		public void Read(BinaryReader br)
		{
			br.BaseStream.Position += 0x10;
			this.Radius = br.ReadSingle();
			br.BaseStream.Position += 0x0C;
		}

		/// <summary>
		/// Assembles <see cref="SphereShape"/> into a byte array.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write <see cref="SphereShape"/> with.</param>
		public void Write(BinaryWriter bw)
		{
			bw.Write(0);
			bw.Write(0);
			bw.Write(0);
			bw.Write(0);
			bw.Write(this.Radius);
			bw.Write(0);
			bw.Write(0);
			bw.Write(0);
		}

		/// <summary>
		/// Writes the values of this shape over its bytes at <see cref="Offset"/>, keeping the bytes it does not edit.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> over the data of the collision.</param>
		public void Patch(BinaryWriter bw)
		{
			bw.BaseStream.Position = this.Offset + 0x10;
			bw.Write(this.Radius);
		}

		/// <summary>
		/// Writes the values of this shape over its bytes at <see cref="CollisionShape.Offset"/>.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> over the data of the collision.</param>
		internal override void PatchValues(BinaryWriter bw) => this.Patch(bw);

		/// <summary>
		/// Returns SphereShape string value.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString() => "SphereShape";
	}
}
