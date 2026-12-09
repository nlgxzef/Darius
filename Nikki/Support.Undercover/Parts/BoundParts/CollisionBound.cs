using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Support.Undercover.Class;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.ComponentModel;



namespace Nikki.Support.Undercover.Parts.BoundParts
{
	/// <summary>
	/// <see cref="CollisionBound"/> is a unit bound for <see cref="Collision"/>. Bounds make a tree: each one
	/// has its <see cref="Children"/> and the <see cref="HavokShape"/> it collides with.
	/// </summary>
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public class CollisionBound : SubPart
	{
		private BoundShape _shape = BoundShape.kShape_Box;
		private bool _live = true;   // false while read, so that reading the shape type does not replace the shape
		internal int ReadChildren;   // number of children as read, before they are linked

		/// <summary>
		/// What wraps the shape of a bound.
		/// </summary>
		public enum ShapeTransformType
		{
			/// <summary>
			/// The shape is used as it is.
			/// </summary>
			None = 0,

			/// <summary>
			/// A <see cref="ConvexTranslateShape"/> moves the shape.
			/// </summary>
			Translate = 1,

			/// <summary>
			/// A <see cref="ConvexTransformShape"/> turns and moves the shape.
			/// </summary>
			Transform = 2,
		}

		/// <summary>
		/// Enum of Bound flags that are used for <see cref="CollisionBound"/>.
		/// </summary>
		[Flags()]
		public enum BoundFlags : byte
		{
			kFlag_None = 0,
			kFlag_Disabled = 1,
			kFlag_Internal = 2,
			kFlag_Joint_Invert = 4,
			kFlag_NoCollision_Ground = 32,
			kFlag_NoCollision_Barrier = 64,
			kFlag_NoCollision_Object = 128,
			kFlag_NoCollision_MASK = 224,
		}

		public enum BoundType : byte
		{
			kBounds_Invalid = 0,
			kBounds_Node = 1,
			kBounds_Geometry = 2,
			kBounds_Joint = 3,
			kBounds_Constraint = 4,
			kBounds_Emitter = 5,
			kBounds_Type_Count = 6,
		}

		public enum BoundShape : byte
		{
			kShape_Invalid = 0,
			kShape_Box = 1,
			kShape_Sphere = 2,
			kShape_Cylinder = 3,
			kShape_Mesh = 4,
			kShape_Type_Count = 5,
		}

		public enum BoundJointType : byte
		{
			kBounds_Joint_Invalid = 0,
			kBounds_Constraint_Conical = 1,
			kBounds_Constraint_Prismatic = 2,
			kBounds_Joint_Female = 3,
			kBounds_Joint_Male = 4,
			kBounds_Male_Post = 5,
			kBounds_Joint_Subtype_Count = 6,
		}

		public enum BoundNodeType : byte
		{
			kBounds_Node_Invalid = 0,
			kBounds_Node_Heirarchy = 1,
			kBounds_Node_Fragment = 2,
			kBounds_Node_Subtype_Count = 3,
		}

		public enum BoundConstraintType : byte
		{
			kBounds_Constraint_Invalid = 0,
			kBounds_Constraint_Hinge = 1,
			kBounds_Constraint_BallSocket = 2,
			kBounds_Constraint_Subtype_Count = 3,
		}

		/// <summary>
		/// X value of the orientation of this <see cref="CollisionBound"/>.
		/// </summary>
		[AccessModifiable()]
		public float OrientationX { get; set; }

		/// <summary>
		/// Y value of the orientation of this <see cref="CollisionBound"/>.
		/// </summary>
		[AccessModifiable()]
		public float OrientationY { get; set; }

		/// <summary>
		/// Z value of the orientation of this <see cref="CollisionBound"/>.
		/// </summary>
		[AccessModifiable()]
		public float OrientationZ { get; set; }

		/// <summary>
		/// W value of the orientation quaternion of this <see cref="CollisionBound"/>.
		/// </summary>
		[AccessModifiable()]
		public float OrientationW { get; set; }

		/// <summary>
		/// X value of the position of this <see cref="CollisionBound"/>.
		/// </summary>
		[AccessModifiable()]
		public float PositionX { get; set; }

		/// <summary>
		/// Y value of the position of this <see cref="CollisionBound"/>.
		/// </summary>
		[AccessModifiable()]
		public float PositionY { get; set; }

		/// <summary>
		/// Z value of the position of this <see cref="CollisionBound"/>.
		/// </summary>
		[AccessModifiable()]
		public float PositionZ { get; set; }

		/// <summary>
		/// Type of the bound.
		/// </summary>
		[AccessModifiable()]
		public BoundType Type { get; set; } = BoundType.kBounds_Geometry;

		/// <summary>
		/// Node type of the bound if it's set as a node.
		/// </summary>
		[AccessModifiable()]
		public BoundNodeType NodeType { get; set; } = BoundNodeType.kBounds_Node_Invalid;

		/// <summary>
		/// Shape of the bound if it's set as a geometry.
		/// </summary>
		/// <remarks>Setting another shape type replaces <see cref="HavokShape"/> with a new shape of that type,
		/// keeping the shape that moves or turns it.</remarks>
		[AccessModifiable()]
		public BoundShape Shape
		{
			get => this._shape;
			set
			{
				this._shape = value;
				if (this._live) this.MatchShape();
			}
		}

		/// <summary>
		/// Joint type of the bound if it's set as a joint.
		/// </summary>
		[AccessModifiable()]
		public BoundJointType JointType { get; set; } = BoundJointType.kBounds_Joint_Invalid;

		/// <summary>
		/// Constraint type of the bound if it's set as a constraint.
		/// </summary>
		[AccessModifiable()]
		public BoundConstraintType ConstraintType { get; set; } = BoundConstraintType.kBounds_Constraint_Invalid;

		/// <summary>
		/// Flags of the bound.
		/// </summary>
		[AccessModifiable()]
		public BoundFlags Flags { get; set; } = BoundFlags.kFlag_None;

		/// <summary>
		/// Flags of the children of the bound.
		/// </summary>
		[AccessModifiable()]
		public BoundFlags ChildrenFlags { get; set; } = (BoundFlags)0xC0;


		/// <summary>
		/// X value of the half dimension of this <see cref="CollisionBound"/>.
		/// </summary>
		[AccessModifiable()]
		public float HalfDimensionX { get; set; }

		/// <summary>
		/// Y value of the half dimension of this <see cref="CollisionBound"/>.
		/// </summary>
		[AccessModifiable()]
		public float HalfDimensionY { get; set; }

		/// <summary>
		/// Z value of the half dimension of this <see cref="CollisionBound"/>.
		/// </summary>
		[AccessModifiable()]
		public float HalfDimensionZ { get; set; }

		/// <summary>
		/// Indicates number of children <see cref="CollisionBound"/>.
		/// </summary>
		[ReadOnly(true)]
		public int NumberOfChildren => this.Children.Count;

		/// <summary>
		/// Bounds under this <see cref="CollisionBound"/>. Adding or removing bounds here adds or removes them
		/// from the collision.
		/// </summary>
		[Category("Children")]
		[TypeConverter(typeof(ExpandableListConverter<CollisionBound>))]
		public List<CollisionBound> Children { get; } = new List<CollisionBound>();

		/// <summary>
		/// Havok shape this <see cref="CollisionBound"/> collides with, or null. A
		/// <see cref="ConvexTranslateShape"/> or <see cref="ConvexTransformShape"/> holds the shape it moves or
		/// turns in its <see cref="ConvexTranslateShape.ChildShape"/>.
		/// </summary>
		[Category("Shape")]
		public CollisionShape HavokShape { get; set; }

		/// <summary>
		/// What moves or turns the shape of this <see cref="CollisionBound"/>. Changing it adds or removes a
		/// <see cref="ConvexTranslateShape"/> or <see cref="ConvexTransformShape"/> around the shape.
		/// </summary>
		[Category("Shape")]
		public ShapeTransformType ShapeTransform
		{
			get => this.HavokShape switch
			{
				ConvexTranslateShape _ => ShapeTransformType.Translate,
				ConvexTransformShape _ => ShapeTransformType.Transform,
				_ => ShapeTransformType.None,
			};
			set
			{
				if (value == this.ShapeTransform) return;
				var inner = this.InnerShape;

				this.HavokShape = value switch
				{
					ShapeTransformType.Translate => new ConvexTranslateShape()
					{
						Radius = 0.05f,
						TranslationX = this.PositionX,
						TranslationY = this.PositionY,
						TranslationZ = this.PositionZ,
						ChildShape = inner,
					},
					ShapeTransformType.Transform => new ConvexTransformShape()
					{
						Radius = 0.05f,
						XRotationX = 1f,
						YRotationY = 1f,
						ZRotationZ = 1f,
						TranslationX = this.PositionX,
						TranslationY = this.PositionY,
						TranslationZ = this.PositionZ,
						ChildShape = inner,
					},
					_ => inner,
				};
			}
		}

		/// <summary>
		/// The shape this bound collides with, under whatever moves or turns it.
		/// </summary>
		[Browsable(false)]
		public CollisionShape InnerShape
		{
			get
			{
				var shape = this.HavokShape;
				for (int depth = 0; shape?.Inner != null && depth < 16; ++depth) shape = shape.Inner;
				return shape;
			}
		}

		/// <summary>
		/// Bytes of this bound as it was read, kept under the values a rebuilt collision writes.
		/// </summary>
		internal byte[] Template { get; set; }

		/// <summary>
		/// Initializes new instance of <see cref="CollisionBound"/>: a geometry bound with a box.
		/// </summary>
		public CollisionBound()
		{
			this.OrientationW = 1f;
			this.HalfDimensionX = 0.15f;
			this.HalfDimensionY = 0.15f;
			this.HalfDimensionZ = 0.15f;
			this.BoneIndex = -1;
			this.RenderHeirarchyIndex = -1;
			this.AttributeName = String.Empty;
			this.SurfaceName = String.Empty;
			this.NameHash = String.Empty;
			this.HavokShape = NewShape(BoundShape.kShape_Box);
		}

		/// <summary>
		/// Makes a new shape of the type given, with the sizes a new <see cref="CollisionBound"/> has.
		/// </summary>
		/// <param name="shape">Type of the shape.</param>
		/// <returns>The new shape; null for <see cref="BoundShape.kShape_Invalid"/>.</returns>
		public static CollisionShape NewShape(BoundShape shape) => shape switch
		{
			BoundShape.kShape_Box => new BoxShape()
			{
				Radius = 0.05f,
				HalfExtentsX = 0.1f,
				HalfExtentsY = 0.1f,
				HalfExtentsZ = 0.1f,
				HalfExtentsW = 0.05f,
			},
			BoundShape.kShape_Sphere => new SphereShape() { Radius = 0.15f },
			BoundShape.kShape_Cylinder => new CylinderShape(),
			BoundShape.kShape_Mesh => NewMesh(),
			_ => null,
		};

		// a 0.3 m cube as a hull: 8 vertices in 2 blocks of 4 (x x x x, y y y y, z z z z), 6 planes
		private static ConvexVerticesShape NewMesh()
		{
			const float h = 0.1f;
			var mesh = new ConvexVerticesShape()
			{
				Radius = 0.05f,
				HalfExtentsX = h,
				HalfExtentsY = h,
				HalfExtentsZ = h,
				NumVertices = 8,
				NumberOfRotatedVertices = 2,
				NumberOfPlaneEquations = 6,
			};

			var blocks = new[]
			{
				new[] { -h, h, -h, h, -h, -h, h, h, -h, -h, -h, -h },
				new[] { -h, h, -h, h, -h, -h, h, h, h, h, h, h },
			};

			for (int loop = 0; loop < 2; ++loop)
			{

				var b = blocks[loop];
				var v = mesh.RotatedVertices[loop];
				v.XRotationX = b[0]; v.XRotationY = b[1]; v.XRotationZ = b[2]; v.XRotationW = b[3];
				v.YRotationX = b[4]; v.YRotationY = b[5]; v.YRotationZ = b[6]; v.YRotationW = b[7];
				v.ZRotationX = b[8]; v.ZRotationY = b[9]; v.ZRotationZ = b[10]; v.ZRotationW = b[11];

			}

			var planes = new[] { (1f, 0f, 0f), (-1f, 0f, 0f), (0f, 1f, 0f), (0f, -1f, 0f), (0f, 0f, 1f), (0f, 0f, -1f) };

			for (int loop = 0; loop < planes.Length; ++loop)
			{

				var p = mesh.PlaneEquations[loop];
				(p.X, p.Y, p.Z) = planes[loop];
				p.W = -h;

			}

			return mesh;
		}

		// Replaces the shape with a new one when it is not of the type the bound says
		private void MatchShape()
		{
			var inner = this.InnerShape;

			var matches = this._shape switch
			{
				BoundShape.kShape_Box => inner is BoxShape,
				BoundShape.kShape_Sphere => inner is SphereShape,
				BoundShape.kShape_Cylinder => inner is CylinderShape,
				BoundShape.kShape_Mesh => inner is ConvexVerticesShape,
				_ => inner is null,
			};

			if (matches) return;
			var shape = NewShape(this._shape);
			var outer = this.HavokShape;

			if (outer == inner || outer is null) this.HavokShape = shape;
			else
			{

				while (outer.Inner != inner) outer = outer.Inner;
				outer.Inner = shape;

			}
		}

		/// <summary>
		/// Returns all bounds of the tree under this <see cref="CollisionBound"/>, this one first, in the order
		/// the file has them.
		/// </summary>
		/// <returns>The bounds.</returns>
		public List<CollisionBound> GetAllBounds()
		{
			var list = new List<CollisionBound>();
			this.GetAllBounds(list, 0);
			return list;
		}

		private void GetAllBounds(List<CollisionBound> list, int depth)
		{
			list.Add(this);
			if (depth > 64) return; // a bound in its own tree
			foreach (var child in this.Children) child?.GetAllBounds(list, depth + 1);
		}

		/// <summary>
		/// Returns the shapes of this <see cref="CollisionBound"/>, outer first.
		/// </summary>
		/// <returns>The shapes.</returns>
		public List<CollisionShape> GetShapes()
		{
			var list = new List<CollisionShape>();
			for (var shape = this.HavokShape; shape != null && list.Count < 16; shape = shape.Inner) list.Add(shape);
			return list;
		}

		/// <summary>
		/// X value of pivot of this <see cref="CollisionBound"/>.
		/// </summary>
		[AccessModifiable()]
		public float PivotX { get; set; }

		/// <summary>
		/// Y value of pivot of this <see cref="CollisionBound"/>.
		/// </summary>
		[AccessModifiable()]
		public float PivotY { get; set; }

		/// <summary>
		/// Z value of pivot of this <see cref="CollisionBound"/>.
		/// </summary>
		[AccessModifiable()]
		public float PivotZ { get; set; }

		/// <summary>
		/// X value of bone offset of this <see cref="CollisionBound"/>.
		/// </summary>
		[AccessModifiable()]
		public float BoneOffsetX { get; set; }

		/// <summary>
		/// Y value of bone offset of this <see cref="CollisionBound"/>.
		/// </summary>
		[AccessModifiable()]
		public float BoneOffsetY { get; set; }

		/// <summary>
		/// Z value of bone offset of this <see cref="CollisionBound"/>.
		/// </summary>
		[AccessModifiable()]
		public float BoneOffsetZ { get; set; }

		/// <summary>
		/// Indicates bone index of this <see cref="CollisionBound"/>.
		/// </summary>
		[AccessModifiable()]
		public short BoneIndex { get; set; }

		/// <summary>
		/// Indicates render heirarchy index of this <see cref="CollisionBound"/>.
		/// </summary>
		[AccessModifiable()]
		public short RenderHeirarchyIndex { get; set; }

		/// <summary>
		/// Vlt hash of attribute name.
		/// </summary>
		[AccessModifiable()]
		public string AttributeName { get; set; }

		/// <summary>
		/// Vlt hash of surface name.
		/// </summary>
		[AccessModifiable()]
		public string SurfaceName { get; set; }

		/// <summary>
		/// Vlt hash of bound name.
		/// </summary>
		[AccessModifiable()]
		public string NameHash { get; set; }

		/// <summary>
		/// Offset of this bound in the data of its collision; -1 when it was not read from one.
		/// </summary>
		[Browsable(false)]
		public int Offset { get; set; } = -1;

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new CollisionBound() { _live = false, HavokShape = null };
			result.CloneValuesFrom(this);
			result._live = true;
			result.Template = (byte[])this.Template?.Clone();
			result.HavokShape = (CollisionShape)this.HavokShape?.PlainCopy();
			foreach (var child in this.Children) result.Children.Add((CollisionBound)child.PlainCopy());
			return result;
		}

		/// <summary>
		/// Disassembles array into <see cref="CollisionBound"/> properties.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read <see cref="CollisionBound"/> with.</param>
		public void Read(BinaryReader br)
		{
			this.OrientationX = br.ReadSingle();
			this.OrientationY = br.ReadSingle();
			this.OrientationZ = br.ReadSingle();
			this.OrientationW = br.ReadSingle(); // the orientation is a quaternion (scgBounds::fOrientation)
			this.PositionX = br.ReadSingle();
			this.PositionY = br.ReadSingle();
			this.PositionZ = br.ReadSingle();
			br.BaseStream.Position += 4; // PositionW
			this.HalfDimensionX = br.ReadSingle();
			this.HalfDimensionY = br.ReadSingle();
			this.HalfDimensionZ = br.ReadSingle();
			br.BaseStream.Position += 4; // HalfDimensionW
			this.PivotX = br.ReadSingle();
			this.PivotY = br.ReadSingle();
			this.PivotZ = br.ReadSingle();
			br.BaseStream.Position += 4; // PivotW
			this.BoneOffsetX = br.ReadSingle();
			this.BoneOffsetY = br.ReadSingle();
			this.BoneOffsetZ = br.ReadSingle();
			br.BaseStream.Position += 4; // BoneOffsetW
			this.Type = (BoundType)br.ReadByte();
            this.JointType = (BoundJointType)br.ReadByte();
            this._shape = (BoundShape)br.ReadByte();
			this.Flags = (BoundFlags)br.ReadByte();
			this.AttributeName = br.ReadUInt32().VltStringAny(LookupReturn.EMPTY);
			this.SurfaceName = br.ReadUInt32().VltStringAny(LookupReturn.EMPTY);
			this.NameHash = br.ReadUInt32().VltStringAny(LookupReturn.EMPTY);
			this.BoneIndex = br.ReadInt16();
			this.RenderHeirarchyIndex = br.ReadInt16();
			br.BaseStream.Position += 24;
			this.ReadChildren = br.ReadByte();
			br.BaseStream.Position += 6;
			this.ChildrenFlags = (BoundFlags)br.ReadByte();
			br.BaseStream.Position += 12;
		}

		/// <summary>
		/// Assembles <see cref="CollisionBound"/> into a byte array.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write <see cref="CollisionBound"/> with.</param>
		public void Write(BinaryWriter bw)
		{
			bw.Write(this.OrientationX);
			bw.Write(this.OrientationY);
			bw.Write(this.OrientationZ);
			bw.Write(this.OrientationW);
			bw.Write(this.PositionX);
			bw.Write(this.PositionY);
			bw.Write(this.PositionZ);
			bw.Write(0); // PositionW
			bw.Write(this.HalfDimensionX);
			bw.Write(this.HalfDimensionY);
			bw.Write(this.HalfDimensionZ);
			bw.Write(0); // HalfDimensionW
			bw.Write(this.PivotX);
			bw.Write(this.PivotY);
			bw.Write(this.PivotZ);
			bw.Write(0); // PivotW
			bw.Write(this.BoneOffsetX);
			bw.Write(this.BoneOffsetY);
			bw.Write(this.BoneOffsetZ);
			bw.Write(0); // BoneOffsetW
			bw.Write((byte)this.Type);
            bw.Write((byte)this.JointType);
            bw.Write((byte)this.Shape);
			bw.Write((byte)this.Flags);
			bw.Write(this.AttributeName.VltHash());
			bw.Write(this.SurfaceName.VltHash());
			bw.Write(this.NameHash.VltHash());
			bw.Write(this.BoneIndex);
			bw.Write(this.RenderHeirarchyIndex);
			bw.Write(0); // Collection
			bw.Write(0); // ParentBounds
			bw.Write(0); // ConstraintInfo
			bw.Write(0); // Shape
			bw.Write(0); // DebugName
			bw.Write(0); // ChildrenData
			bw.Write(this.ReadChildren);
			bw.Write((short)this.ReadChildren); // CapacityAndFlags
			bw.Write((byte)0);
			bw.Write((byte)this.ChildrenFlags);
			bw.Write(0); // Padding
			bw.Write(0); // Padding
			bw.Write(0); // Padding
		}

		/// <summary>
		/// Writes the values of this bound over its bytes at <see cref="Offset"/>, keeping the bytes it does not edit.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> over the data of the collision.</param>
		public void Patch(BinaryWriter bw)
		{
			bw.BaseStream.Position = this.Offset + 0x0;
			bw.Write(this.OrientationX);
			bw.Write(this.OrientationY);
			bw.Write(this.OrientationZ);
			bw.Write(this.OrientationW);
			bw.Write(this.PositionX);
			bw.Write(this.PositionY);
			bw.Write(this.PositionZ);
			bw.BaseStream.Position = this.Offset + 0x20;
			bw.Write(this.HalfDimensionX);
			bw.Write(this.HalfDimensionY);
			bw.Write(this.HalfDimensionZ);
			bw.BaseStream.Position = this.Offset + 0x30;
			bw.Write(this.PivotX);
			bw.Write(this.PivotY);
			bw.Write(this.PivotZ);
			bw.BaseStream.Position = this.Offset + 0x40;
			bw.Write(this.BoneOffsetX);
			bw.Write(this.BoneOffsetY);
			bw.Write(this.BoneOffsetZ);
			bw.BaseStream.Position = this.Offset + 0x50;
			bw.Write((byte)this.Type);
			bw.Write((byte)this.JointType);
			bw.Write((byte)this.Shape);
			bw.Write((byte)this.Flags);
			bw.Write(this.AttributeName.VltHash());
			bw.Write(this.SurfaceName.VltHash());
			bw.Write(this.NameHash.VltHash());
			bw.Write(this.BoneIndex);
			bw.Write(this.RenderHeirarchyIndex);
			bw.BaseStream.Position = this.Offset + 0x83;
			bw.Write((byte)this.ChildrenFlags);
		}

		/// <summary>
		/// Writes this bound the way a rebuilt collision lays it out: the bytes it was read from (zeros for a new
		/// bound) with its values written over them, zeros where the file has pointers, and its number of children.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write with.</param>
		/// <param name="at">Offset in the data of the collision this bound is written at.</param>
		internal void Build(BinaryWriter bw, int at)
		{
			var buffer = new byte[0x90];
			if (this.Template != null) Array.Copy(this.Template, buffer, Math.Min(buffer.Length, this.Template.Length));

			using (var ms = new MemoryStream(buffer))
			using (var writer = new BinaryWriter(ms))
			{

				this.Offset = 0;
				this.Patch(writer);
				writer.BaseStream.Position = 0x70;
				writer.Write(0); // fShape
				writer.Write(0); // fDebugName
				writer.Write(0); // children: data
				writer.Write(this.Children.Count); // size
				writer.Write((this.Children.Count & 0xFFFFFF) | ((byte)this.ChildrenFlags << 24)); // capacity and flags

			}

			bw.Write(buffer);
			this.Offset = at;
		}

		/// <summary>
		/// Returns CollisionBound string value.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString() => "CollisionBound";
	}
}
