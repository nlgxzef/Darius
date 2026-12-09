using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Support.Undercover.Class;
using Nikki.Reflection.Enum;
using System.IO;
using System.ComponentModel;

namespace Nikki.Support.Undercover.Parts.BoundParts
{
	/// <summary>
	/// <see cref="ConvexTransformShape"/> is a unit vertex for <see cref="Collision"/>.
	/// </summary>
	public class ConvexTransformShape : CollisionShape
	{
		/// <summary>
		/// X rotation of the X value of this <see cref="ConvexTransformShape"/>.
		/// </summary>
		[AccessModifiable()]
		public float XRotationX { get; set; }

		/// <summary>
		/// Y rotation of the X value of this <see cref="ConvexTransformShape"/>.
		/// </summary>
		[AccessModifiable()]
		public float XRotationY { get; set; }

		/// <summary>
		/// Z rotation of the X value of this <see cref="ConvexTransformShape"/>.
		/// </summary>
		[AccessModifiable()]
		public float XRotationZ { get; set; }

		/// <summary>
		/// W rotation of the X value of this <see cref="ConvexTransformShape"/>.
		/// </summary>
		[AccessModifiable()]
		public float XRotationW { get; set; }

		/// <summary>
		/// X rotation of the Y value of this <see cref="ConvexTransformShape"/>.
		/// </summary>
		[AccessModifiable()]
		public float YRotationX { get; set; }

		/// <summary>
		/// Y rotation of the Y value of this <see cref="ConvexTransformShape"/>.
		/// </summary>
		[AccessModifiable()]
		public float YRotationY { get; set; }

		/// <summary>
		/// Z rotation of the Y value of this <see cref="ConvexTransformShape"/>.
		/// </summary>
		[AccessModifiable()]
		public float YRotationZ { get; set; }

		/// <summary>
		/// W rotation of the Y value of this <see cref="ConvexTransformShape"/>.
		/// </summary>
		[AccessModifiable()]
		public float YRotationW { get; set; }

		/// <summary>
		/// X rotation of the Z value of this <see cref="ConvexTransformShape"/>.
		/// </summary>
		[AccessModifiable()]
		public float ZRotationX { get; set; }

		/// <summary>
		/// Y rotation of the Z value of this <see cref="ConvexTransformShape"/>.
		/// </summary>
		[AccessModifiable()]
		public float ZRotationY { get; set; }

		/// <summary>
		/// Z rotation of the Z value of this <see cref="ConvexTransformShape"/>.
		/// </summary>
		[AccessModifiable()]
		public float ZRotationZ { get; set; }

		/// <summary>
		/// W rotation of the Z value of this <see cref="ConvexTransformShape"/>.
		/// </summary>
		[AccessModifiable()]
		public float ZRotationW { get; set; }

		/// <summary>
		/// X AABB Half-extent value of this <see cref="ConvexTransformShape"/>.
		/// </summary>
		[AccessModifiable()]
		public float TranslationX { get; set; }

		/// <summary>
		/// Y AABB Half-extent value of this <see cref="ConvexTransformShape"/>.
		/// </summary>
		[AccessModifiable()]
		public float TranslationY { get; set; }

		/// <summary>
		/// Z AABB Half-extent value of this <see cref="ConvexTransformShape"/>.
		/// </summary>
		[AccessModifiable()]
		public float TranslationZ { get; set; }

		/// <summary>
		/// W AABB Half-extent value of this <see cref="ConvexTransformShape"/>.
		/// </summary>
		[AccessModifiable()]
		public float TranslationW { get; set; }

		/// <summary>
		/// Number of vertices in this <see cref="ConvexTransformShape"/>.
		/// </summary>
		[AccessModifiable()]
		public int NumVertices { get; set; }

		/// <summary>
		/// Convex radius of the shape (hkpConvexShape::m_radius): 0.05, the Havok default, for boxes and hulls; the sphere radius for spheres.
		/// </summary>
		[AccessModifiable()]
		public float Radius { get; set; }

		/// <summary>
		/// Havok class of this shape.
		/// </summary>
		[Browsable(false)]
		public override CollisionClass ClassID => CollisionClass.hkpConvexTransformShape;

		/// <summary>
		/// Size of this shape in the data of its collision.
		/// </summary>
		[Browsable(false)]
		public override int Size => 0x60;

		/// <summary>
		/// Shape that this <see cref="ConvexTransformShape"/> turns and moves.
		/// </summary>
		[Category("Shape")]
		public CollisionShape ChildShape { get; set; }

		internal override CollisionShape Inner { get => this.ChildShape; set => this.ChildShape = value; }

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new ConvexTransformShape()
			{
				XRotationX = this.XRotationX,
				XRotationY = this.XRotationY,
				XRotationZ = this.XRotationZ,
				XRotationW = this.XRotationW,
				YRotationX = this.YRotationX,
				YRotationY = this.YRotationY,
				YRotationZ = this.YRotationZ,
				YRotationW = this.YRotationW,
				ZRotationX = this.ZRotationX,
				ZRotationY = this.ZRotationY,
				ZRotationZ = this.ZRotationZ,
				ZRotationW = this.ZRotationW,
				TranslationX = this.TranslationX,
				TranslationY = this.TranslationY,
				TranslationZ = this.TranslationZ,
				TranslationW = this.TranslationW,
				Radius = this.Radius
			};

			result.ChildShape = (CollisionShape)this.ChildShape?.PlainCopy();
			return this.CopyTemplate(result);
		}

		/// <summary>
		/// Disassembles array into <see cref="ConvexTransformShape"/> properties.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read <see cref="ConvexTransformShape"/> with.</param>
		public void Read(BinaryReader br)
		{
			br.BaseStream.Position += 0x10;
			this.Radius = br.ReadSingle();
			br.BaseStream.Position += 0x0C;
			this.XRotationX = br.ReadSingle();
			this.XRotationY = br.ReadSingle();
			this.XRotationZ = br.ReadSingle();
			this.XRotationW = br.ReadSingle();
			this.YRotationX = br.ReadSingle();
			this.YRotationY = br.ReadSingle();
			this.YRotationZ = br.ReadSingle();
			this.YRotationW = br.ReadSingle();
			this.ZRotationX = br.ReadSingle();
			this.ZRotationY = br.ReadSingle();
			this.ZRotationZ = br.ReadSingle();
			this.ZRotationW = br.ReadSingle();
			this.TranslationX = br.ReadSingle();
			this.TranslationY = br.ReadSingle();
			this.TranslationZ = br.ReadSingle();
			this.TranslationW = br.ReadSingle();
		}

		/// <summary>
		/// Assembles <see cref="ConvexTransformShape"/> into a byte array.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write <see cref="ConvexTransformShape"/> with.</param>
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
			bw.Write(this.XRotationX);
			bw.Write(this.XRotationY);
			bw.Write(this.XRotationZ);
			bw.Write(this.XRotationW);
			bw.Write(this.YRotationX);
			bw.Write(this.YRotationY);
			bw.Write(this.YRotationZ);
			bw.Write(this.YRotationW);
			bw.Write(this.ZRotationX);
			bw.Write(this.ZRotationY);
			bw.Write(this.ZRotationZ);
			bw.Write(this.ZRotationW);
			bw.Write(this.TranslationX);
			bw.Write(this.TranslationY);
			bw.Write(this.TranslationZ);
			bw.Write(this.TranslationW);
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
			bw.Write(this.XRotationX);
			bw.Write(this.XRotationY);
			bw.Write(this.XRotationZ);
			bw.Write(this.XRotationW);
			bw.Write(this.YRotationX);
			bw.Write(this.YRotationY);
			bw.Write(this.YRotationZ);
			bw.Write(this.YRotationW);
			bw.Write(this.ZRotationX);
			bw.Write(this.ZRotationY);
			bw.Write(this.ZRotationZ);
			bw.Write(this.ZRotationW);
			bw.Write(this.TranslationX);
			bw.Write(this.TranslationY);
			bw.Write(this.TranslationZ);
			bw.Write(this.TranslationW);
		}

		/// <summary>
		/// Writes the values of this shape over its bytes at <see cref="CollisionShape.Offset"/>.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> over the data of the collision.</param>
		internal override void PatchValues(BinaryWriter bw) => this.Patch(bw);

		/// <summary>
		/// Returns ConvexTransformShape string value.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString() => "ConvexTransformShape";
	}
}
