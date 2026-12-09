using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Support.Undercover.Class;
using Nikki.Reflection.Enum;
using System.IO;
using System.ComponentModel;

namespace Nikki.Support.Undercover.Parts.BoundParts
{
	/// <summary>
	/// <see cref="BoxShape"/> is a unit vertex for <see cref="Collision"/>.
	/// </summary>
	public class BoxShape : CollisionShape
	{
		/// <summary>
		/// X Half-extent value of this <see cref="BoxShape"/>.
		/// </summary>
		[AccessModifiable()]
		public float HalfExtentsX { get; set; }

		/// <summary>
		/// Y Half-extent value of this <see cref="BoxShape"/>.
		/// </summary>
		[AccessModifiable()]
		public float HalfExtentsY { get; set; }

		/// <summary>
		/// Z Half-extent value of this <see cref="BoxShape"/>.
		/// </summary>
		[AccessModifiable()]
		public float HalfExtentsZ { get; set; }

		/// <summary>
		/// W Half-extent value of this <see cref="BoxShape"/>.
		/// </summary>
		[AccessModifiable()]
		public float HalfExtentsW { get; set; }

		/// <summary>
		/// Convex radius of the shape (hkpConvexShape::m_radius): 0.05, the Havok default, for boxes and hulls; the sphere radius for spheres.
		/// </summary>
		[AccessModifiable()]
		public float Radius { get; set; }

		/// <summary>
		/// Havok class of this shape.
		/// </summary>
		[Browsable(false)]
		public override CollisionClass ClassID => CollisionClass.hkpBoxShape;

		/// <summary>
		/// Size of this shape in the data of its collision.
		/// </summary>
		[Browsable(false)]
		public override int Size => 0x30;

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new BoxShape()
			{
				HalfExtentsX = this.HalfExtentsX,
				HalfExtentsY = this.HalfExtentsY,
				HalfExtentsZ = this.HalfExtentsZ,
				HalfExtentsW = this.HalfExtentsW,
				Radius = this.Radius
			};

			return this.CopyTemplate(result);
		}

		/// <summary>
		/// Disassembles array into <see cref="BoxShape"/> properties.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read <see cref="BoxShape"/> with.</param>
		public void Read(BinaryReader br)
		{
			br.BaseStream.Position += 0x10;
			this.Radius = br.ReadSingle();
			br.BaseStream.Position += 0x0C;
			this.HalfExtentsX = br.ReadSingle();
			this.HalfExtentsY = br.ReadSingle();
			this.HalfExtentsZ = br.ReadSingle();
			this.HalfExtentsW = br.ReadSingle();
		}

		/// <summary>
		/// Assembles <see cref="BoxShape"/> into a byte array.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write <see cref="BoxShape"/> with.</param>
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
			bw.Write(this.HalfExtentsX);
			bw.Write(this.HalfExtentsY);
			bw.Write(this.HalfExtentsZ);
			bw.Write(this.HalfExtentsW);
		}

		/// <summary>
		/// Writes the values of this shape over its bytes at <see cref="Offset"/>, keeping the bytes it does not edit.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> over the data of the collision.</param>
		public void Patch(BinaryWriter bw)
		{
			bw.BaseStream.Position = this.Offset + 0x10;
			bw.Write(this.Radius);
			bw.BaseStream.Position = this.Offset + 0x20;
			bw.Write(this.HalfExtentsX);
			bw.Write(this.HalfExtentsY);
			bw.Write(this.HalfExtentsZ);
			bw.Write(this.HalfExtentsW);
		}

		/// <summary>
		/// Writes the values of this shape over its bytes at <see cref="CollisionShape.Offset"/>.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> over the data of the collision.</param>
		internal override void PatchValues(BinaryWriter bw) => this.Patch(bw);

		/// <summary>
		/// Returns BoxShape string value.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString() => "BoxShape";
	}
}
