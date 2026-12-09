using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Support.Undercover.Class;
using System.ComponentModel;
using System.IO;

namespace Nikki.Support.Undercover.Parts.BoundParts
{
	/// <summary>
	/// <see cref="CylinderShape"/> is a Havok cylinder (hkpCylinderShape) of a <see cref="Collision"/>: the
	/// cylinder between two points, with a radius.
	/// </summary>
	public class CylinderShape : CollisionShape
	{
		/// <summary>
		/// Convex radius of the shape (hkpConvexShape::m_radius).
		/// </summary>
		[AccessModifiable()]
		public float Radius { get; set; } = 0.05f;

		/// <summary>
		/// Radius of the cylinder (hkpCylinderShape::m_cylRadius).
		/// </summary>
		[AccessModifiable()]
		public float CylinderRadius { get; set; } = 0.5f;

		/// <summary>
		/// Factor of the radius used against height fields (hkpCylinderShape::m_cylBaseRadiusFactorForHeightFieldCollisions).
		/// </summary>
		[AccessModifiable()]
		public float BaseRadiusFactor { get; set; } = 0.8f;

		/// <summary>
		/// X of the first point of the cylinder's axis.
		/// </summary>
		[AccessModifiable()]
		public float Vertex1X { get; set; }

		/// <summary>
		/// Y of the first point of the cylinder's axis.
		/// </summary>
		[AccessModifiable()]
		public float Vertex1Y { get; set; } = 0.5f;

		/// <summary>
		/// Z of the first point of the cylinder's axis.
		/// </summary>
		[AccessModifiable()]
		public float Vertex1Z { get; set; }

		/// <summary>
		/// W of the first point of the cylinder's axis.
		/// </summary>
		[AccessModifiable()]
		public float Vertex1W { get; set; }

		/// <summary>
		/// X of the second point of the cylinder's axis.
		/// </summary>
		[AccessModifiable()]
		public float Vertex2X { get; set; }

		/// <summary>
		/// Y of the second point of the cylinder's axis.
		/// </summary>
		[AccessModifiable()]
		public float Vertex2Y { get; set; } = -0.5f;

		/// <summary>
		/// Z of the second point of the cylinder's axis.
		/// </summary>
		[AccessModifiable()]
		public float Vertex2Z { get; set; }

		/// <summary>
		/// W of the second point of the cylinder's axis.
		/// </summary>
		[AccessModifiable()]
		public float Vertex2W { get; set; }

		/// <summary>
		/// X of the first vector perpendicular to the axis.
		/// </summary>
		[AccessModifiable()]
		public float Perpendicular1X { get; set; } = 1f;

		/// <summary>
		/// Y of the first vector perpendicular to the axis.
		/// </summary>
		[AccessModifiable()]
		public float Perpendicular1Y { get; set; }

		/// <summary>
		/// Z of the first vector perpendicular to the axis.
		/// </summary>
		[AccessModifiable()]
		public float Perpendicular1Z { get; set; }

		/// <summary>
		/// W of the first vector perpendicular to the axis.
		/// </summary>
		[AccessModifiable()]
		public float Perpendicular1W { get; set; }

		/// <summary>
		/// X of the second vector perpendicular to the axis.
		/// </summary>
		[AccessModifiable()]
		public float Perpendicular2X { get; set; }

		/// <summary>
		/// Y of the second vector perpendicular to the axis.
		/// </summary>
		[AccessModifiable()]
		public float Perpendicular2Y { get; set; }

		/// <summary>
		/// Z of the second vector perpendicular to the axis.
		/// </summary>
		[AccessModifiable()]
		public float Perpendicular2Z { get; set; } = 1f;

		/// <summary>
		/// W of the second vector perpendicular to the axis.
		/// </summary>
		[AccessModifiable()]
		public float Perpendicular2W { get; set; }

		/// <summary>
		/// Havok class of this shape.
		/// </summary>
		[Browsable(false)]
		public override CollisionClass ClassID => CollisionClass.hkpCylinderShape;

		/// <summary>
		/// Size of this shape in the data of its collision.
		/// </summary>
		[Browsable(false)]
		public override int Size => 0x60;

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new CylinderShape();
			result.CloneValuesFrom(this);
			return this.CopyTemplate(result);
		}

		/// <summary>
		/// Disassembles array into <see cref="CylinderShape"/> properties.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read <see cref="CylinderShape"/> with.</param>
		public void Read(BinaryReader br)
		{
			br.BaseStream.Position += 0x10;
			this.Radius = br.ReadSingle();
			this.CylinderRadius = br.ReadSingle();
			this.BaseRadiusFactor = br.ReadSingle();
			br.BaseStream.Position += 0x04;
			this.Vertex1X = br.ReadSingle();
			this.Vertex1Y = br.ReadSingle();
			this.Vertex1Z = br.ReadSingle();
			this.Vertex1W = br.ReadSingle();
			this.Vertex2X = br.ReadSingle();
			this.Vertex2Y = br.ReadSingle();
			this.Vertex2Z = br.ReadSingle();
			this.Vertex2W = br.ReadSingle();
			this.Perpendicular1X = br.ReadSingle();
			this.Perpendicular1Y = br.ReadSingle();
			this.Perpendicular1Z = br.ReadSingle();
			this.Perpendicular1W = br.ReadSingle();
			this.Perpendicular2X = br.ReadSingle();
			this.Perpendicular2Y = br.ReadSingle();
			this.Perpendicular2Z = br.ReadSingle();
			this.Perpendicular2W = br.ReadSingle();
		}

		/// <summary>
		/// Writes the values of this shape over its bytes at <see cref="CollisionShape.Offset"/>, keeping the
		/// bytes it does not edit.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> over the data of the collision.</param>
		public void Patch(BinaryWriter bw)
		{
			bw.BaseStream.Position = this.Offset + 0x10;
			bw.Write(this.Radius);
			bw.Write(this.CylinderRadius);
			bw.Write(this.BaseRadiusFactor);
			bw.BaseStream.Position = this.Offset + 0x20;
			bw.Write(this.Vertex1X);
			bw.Write(this.Vertex1Y);
			bw.Write(this.Vertex1Z);
			bw.Write(this.Vertex1W);
			bw.Write(this.Vertex2X);
			bw.Write(this.Vertex2Y);
			bw.Write(this.Vertex2Z);
			bw.Write(this.Vertex2W);
			bw.Write(this.Perpendicular1X);
			bw.Write(this.Perpendicular1Y);
			bw.Write(this.Perpendicular1Z);
			bw.Write(this.Perpendicular1W);
			bw.Write(this.Perpendicular2X);
			bw.Write(this.Perpendicular2Y);
			bw.Write(this.Perpendicular2Z);
			bw.Write(this.Perpendicular2W);
		}

		/// <summary>
		/// Writes the values of this shape over its bytes at <see cref="CollisionShape.Offset"/>.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> over the data of the collision.</param>
		internal override void PatchValues(BinaryWriter bw) => this.Patch(bw);

		/// <summary>
		/// Returns CylinderShape string value.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString() => "CylinderShape";
	}
}
