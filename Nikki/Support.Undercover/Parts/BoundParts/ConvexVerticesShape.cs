using CoreExtensions.Conversions;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Support.Undercover.Class;
using System.Collections.Generic;
using System.ComponentModel;
using Nikki.Reflection.Enum;
using System.IO;

namespace Nikki.Support.Undercover.Parts.BoundParts
{
	/// <summary>
	/// <see cref="ConvexVerticesShape"/> is a unit vertex for <see cref="Collision"/>.
	/// </summary>
	public class ConvexVerticesShape : CollisionShape
	{
		/// <summary>
		/// X Half-extent value of this <see cref="ConvexVerticesShape"/>.
		/// </summary>
		[AccessModifiable()]
		public float HalfExtentsX { get; set; }

		/// <summary>
		/// Y Half-extent value of this <see cref="ConvexVerticesShape"/>.
		/// </summary>
		[AccessModifiable()]
		public float HalfExtentsY { get; set; }

		/// <summary>
		/// Z Half-extent value of this <see cref="ConvexVerticesShape"/>.
		/// </summary>
		[AccessModifiable()]
		public float HalfExtentsZ { get; set; }

		/// <summary>
		/// W Half-extent value of this <see cref="ConvexVerticesShape"/>.
		/// </summary>
		[AccessModifiable()]
		public float HalfExtentsW { get; set; }

		/// <summary>
		/// X Center value of this <see cref="ConvexVerticesShape"/>.
		/// </summary>
		[AccessModifiable()]
		public float CenterX { get; set; }

		/// <summary>
		/// Y Center value of this <see cref="ConvexVerticesShape"/>.
		/// </summary>
		[AccessModifiable()]
		public float CenterY { get; set; }

		/// <summary>
		/// Z Center value of this <see cref="ConvexVerticesShape"/>.
		/// </summary>
		[AccessModifiable()]
		public float CenterZ { get; set; }

		/// <summary>
		/// W Center value of this <see cref="ConvexVerticesShape"/>.
		/// </summary>
		[AccessModifiable()]
		public float CenterW { get; set; }

		/// <summary>
		/// Convex radius of the shape (hkpConvexShape::m_radius): 0.05, the Havok default, for boxes and hulls; the sphere radius for spheres.
		/// </summary>
		[AccessModifiable()]
		public float Radius { get; set; }

		/// <summary>
		/// Array definition for the rotated vertices in this <see cref="ConvexVerticesShape"/>.
		/// </summary>
		[Browsable(false)]
		public hkArray arrRotatedVertices { get; set; }

		/// <summary>
		/// Number of vertices in this <see cref="ConvexVerticesShape"/>.
		/// </summary>
		[AccessModifiable()]
		public int NumVertices { get; set; }

		/// <summary>
		/// Array definition for the plane equations in this <see cref="ConvexVerticesShape"/>.
		/// </summary>
		[Browsable(false)]
		public hkArray arrPlaneEquations { get; set; }

		/// <summary>
		/// List of rotated vertices.
		/// </summary>
		[Category("Secondary")]
		public List<RotatedVertice> RotatedVertices { get; }

		/// <summary>
		/// List of plane equations.
		/// </summary>
		[Category("Secondary")]
		public List<PlaneEquation> PlaneEquations { get; }

		/// <summary>
		/// Number of rotated vertices.
		/// </summary>
		public int NumberOfRotatedVertices
		{
			get => this.RotatedVertices.Count;
			set => this.RotatedVertices.Resize(value);
		}

		/// <summary>
		/// Number of rotated vertices.
		/// </summary>
		public int NumberOfPlaneEquations
		{
			get => this.PlaneEquations.Count;
			set => this.PlaneEquations.Resize(value);
		}

		/// <summary>
		/// Initializes new instance of <see cref="ConvexVerticesShape"/>.
		/// </summary>
		public ConvexVerticesShape()
		{
			this.arrRotatedVertices = new hkArray();
			this.arrPlaneEquations = new hkArray();
			this.RotatedVertices = new List<RotatedVertice>();
			this.PlaneEquations = new List<PlaneEquation>();
		}

		/// <summary>
		/// Havok class of this shape.
		/// </summary>
		[Browsable(false)]
		public override CollisionClass ClassID => CollisionClass.hkpConvexVerticesShape;

		/// <summary>
		/// Size of this shape in the data of its collision, without its arrays.
		/// </summary>
		[Browsable(false)]
		public override int Size => 0x60;

		/// <summary>
		/// Offset of the rotated vertices in the data of the collision.
		/// </summary>
		[Browsable(false)]
		public int RotatedVerticesOffset { get; set; } = -1;

		/// <summary>
		/// Offset of the plane equations in the data of the collision.
		/// </summary>
		[Browsable(false)]
		public int PlaneEquationsOffset { get; set; } = -1;

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new ConvexVerticesShape()
			{
				HalfExtentsX = this.HalfExtentsX,
				HalfExtentsY = this.HalfExtentsY,
				HalfExtentsZ = this.HalfExtentsZ,
				HalfExtentsW = this.HalfExtentsW,
				CenterX = this.CenterX,
				CenterY = this.CenterY,
				CenterZ = this.CenterZ,
				CenterW = this.CenterW,
				NumVertices = this.NumVertices,
				Radius = this.Radius,
				NumberOfRotatedVertices = this.NumberOfRotatedVertices,
				NumberOfPlaneEquations = this.NumberOfPlaneEquations
			};

			result.arrRotatedVertices = (hkArray)this.arrRotatedVertices.PlainCopy();
			result.arrPlaneEquations = (hkArray)this.arrPlaneEquations.PlainCopy();

			for (int loop = 0; loop < NumberOfRotatedVertices; ++loop)
			{

				result.RotatedVertices[loop] = (RotatedVertice)this.RotatedVertices[loop].PlainCopy();

			}

			for (int loop = 0; loop < NumberOfPlaneEquations; ++loop)
			{

				result.PlaneEquations[loop] = (PlaneEquation)this.PlaneEquations[loop].PlainCopy();

			}

			return this.CopyTemplate(result);
		}

		/// <summary>
		/// Disassembles array into <see cref="ConvexVerticesShape"/> properties.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read <see cref="ConvexVerticesShape"/> with.</param>
		public void Read(BinaryReader br)
		{
			br.BaseStream.Position += 0x10;
			this.Radius = br.ReadSingle();
			br.BaseStream.Position += 0x0C;
			this.HalfExtentsX = br.ReadSingle();
			this.HalfExtentsY = br.ReadSingle();
			this.HalfExtentsZ = br.ReadSingle();
			this.HalfExtentsW = br.ReadSingle();
			this.CenterX = br.ReadSingle();
			this.CenterY = br.ReadSingle();
			this.CenterZ = br.ReadSingle();
			this.CenterW = br.ReadSingle();
			this.arrRotatedVertices.Read(br);
			this.NumVertices = br.ReadInt32();
			this.arrPlaneEquations.Read(br);
			br.BaseStream.Position += 0x4;

			// Get sizes for Rotated Vertices and Plane Equations arrays
			this.NumberOfRotatedVertices = arrRotatedVertices.Size;
			this.NumberOfPlaneEquations = arrPlaneEquations.Size;

			// Get Rotated Vertices
			for (int loop = 0; loop < this.NumberOfRotatedVertices; ++loop)
			{

				this.RotatedVertices[loop].Read(br);

			}

			// Get Plane Equations
			for (int loop = 0; loop < this.NumberOfPlaneEquations; ++loop)
			{

				this.PlaneEquations[loop].Read(br);

			}

		}

		/// <summary>
		/// Assembles <see cref="ConvexVerticesShape"/> into a byte array.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write <see cref="ConvexVerticesShape"/> with.</param>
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
			bw.Write(this.CenterX);
			bw.Write(this.CenterY);
			bw.Write(this.CenterZ);
			bw.Write(this.CenterW);
			this.arrRotatedVertices.Size = (short)this.NumberOfRotatedVertices;
			this.arrRotatedVertices.Capacity = (short)this.NumberOfRotatedVertices;
			this.arrRotatedVertices.Write(bw);
			bw.Write(this.NumVertices);
			this.arrPlaneEquations.Size = (short)this.NumberOfPlaneEquations;
			this.arrPlaneEquations.Capacity = (short)this.NumberOfPlaneEquations;
			this.arrPlaneEquations.Write(bw);
			bw.Write(0);

			// Write Rotated Vertices
			for (int loop = 0; loop < this.NumberOfRotatedVertices; ++loop)
			{

				this.RotatedVertices[loop].Write(bw);

			}

			// Write Plane Equations
			for (int loop = 0; loop < this.NumberOfPlaneEquations; ++loop)
			{

				this.PlaneEquations[loop].Write(bw);

			}
		}

		/// <summary>
		/// Reads the shape at <see cref="Offset"/> and its arrays where the fixups of the collision point.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> over the data of the collision.</param>
		public void ReadAt(BinaryReader br)
		{
			br.BaseStream.Position = this.Offset + 0x10;
			this.Radius = br.ReadSingle();
			br.BaseStream.Position = this.Offset + 0x20;
			this.HalfExtentsX = br.ReadSingle();
			this.HalfExtentsY = br.ReadSingle();
			this.HalfExtentsZ = br.ReadSingle();
			this.HalfExtentsW = br.ReadSingle();
			this.CenterX = br.ReadSingle();
			this.CenterY = br.ReadSingle();
			this.CenterZ = br.ReadSingle();
			this.CenterW = br.ReadSingle();
			this.arrRotatedVertices.Read(br);
			this.NumVertices = br.ReadInt32();
			this.arrPlaneEquations.Read(br);

			this.RotatedVertices.Clear();
			this.PlaneEquations.Clear();

			if (this.RotatedVerticesOffset >= 0)
			{
				br.BaseStream.Position = this.RotatedVerticesOffset;
				this.NumberOfRotatedVertices = this.arrRotatedVertices.Size;
				for (int loop = 0; loop < this.NumberOfRotatedVertices; ++loop) this.RotatedVertices[loop].Read(br);
			}

			if (this.PlaneEquationsOffset >= 0)
			{
				br.BaseStream.Position = this.PlaneEquationsOffset;
				this.NumberOfPlaneEquations = this.arrPlaneEquations.Size;
				for (int loop = 0; loop < this.NumberOfPlaneEquations; ++loop) this.PlaneEquations[loop].Read(br);
			}
		}

		/// <summary>
		/// Writes the values of this shape and its arrays over their bytes, keeping the bytes it does not edit.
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
			bw.Write(this.CenterX);
			bw.Write(this.CenterY);
			bw.Write(this.CenterZ);
			bw.Write(this.CenterW);
			bw.BaseStream.Position = this.Offset + 0x4C;
			bw.Write(this.NumVertices);

			if (this.RotatedVerticesOffset >= 0)
			{
				bw.BaseStream.Position = this.RotatedVerticesOffset;
				for (int loop = 0; loop < this.NumberOfRotatedVertices; ++loop) this.RotatedVertices[loop].Write(bw);
			}

			if (this.PlaneEquationsOffset >= 0)
			{
				bw.BaseStream.Position = this.PlaneEquationsOffset;
				for (int loop = 0; loop < this.NumberOfPlaneEquations; ++loop) this.PlaneEquations[loop].Write(bw);
			}
		}

		/// <summary>
		/// Writes the values of this shape and its arrays over their bytes.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> over the data of the collision.</param>
		internal override void PatchValues(BinaryWriter bw) => this.Patch(bw);

		/// <summary>
		/// Writes this shape, then its rotated vertices and plane equations, the way a rebuilt collision lays
		/// them out.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write with.</param>
		/// <param name="at">Offset in the data of the collision this shape is written at.</param>
		internal override void Build(BinaryWriter bw, int at)
		{
			var vertices = this.Size;
			var planes = vertices + this.NumberOfRotatedVertices * 0x30;
			var buffer = this.NewBuffer(planes + this.NumberOfPlaneEquations * 0x10);

			using (var ms = new MemoryStream(buffer))
			using (var writer = new BinaryWriter(ms))
			{

				this.Offset = 0;
				this.RotatedVerticesOffset = this.NumberOfRotatedVertices > 0 ? vertices : -1;
				this.PlaneEquationsOffset = this.NumberOfPlaneEquations > 0 ? planes : -1;
				this.Patch(writer);

				// hkArray: data (a fixup), size, capacity and flags
				writer.BaseStream.Position = 0x40;
				writer.Write(0);
				writer.Write(this.NumberOfRotatedVertices);
				writer.Write((this.NumberOfRotatedVertices & 0xFFFFFF) | (this.arrRotatedVertices.Flags << 24));
				writer.BaseStream.Position = 0x50;
				writer.Write(0);
				writer.Write(this.NumberOfPlaneEquations);
				writer.Write((this.NumberOfPlaneEquations & 0xFFFFFF) | (this.arrPlaneEquations.Flags << 24));

			}

			bw.Write(buffer);
			this.Offset = at;
			if (this.RotatedVerticesOffset >= 0) this.RotatedVerticesOffset += at;
			if (this.PlaneEquationsOffset >= 0) this.PlaneEquationsOffset += at;
		}

		/// <summary>
		/// Returns ConvexVerticesShape string value.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString() => "ConvexVerticesShape";
	}
}
