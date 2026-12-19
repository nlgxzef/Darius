using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Utils;
using System;
using System.ComponentModel;



namespace Nikki.Support.Shared.Parts.CollisionParts
{
	/// <summary>
	/// A vertex (GJKVertex) of a collision volume: its position and the vertices it is joined to.
	/// </summary>
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public class CollisionVertex : SubPart
	{
		/// <summary>
		/// Size of a vertex in the file.
		/// </summary>
		public const int BaseClassSize = 0x30;

		private byte[] _data = new byte[BaseClassSize];

		/// <summary>
		/// X position of the vertex. The volume has to stay convex: the game walks from vertex to vertex towards
		/// the farthest one.
		/// </summary>
		[AccessModifiable()]
		[Category("Position")]
		public float X { get; set; }

		/// <summary>
		/// Y position of the vertex.
		/// </summary>
		[AccessModifiable()]
		[Category("Position")]
		public float Y { get; set; }

		/// <summary>
		/// Z position of the vertex.
		/// </summary>
		[AccessModifiable()]
		[Category("Position")]
		public float Z { get; set; }

		/// <summary>
		/// Number of vertices this one is joined to.
		/// </summary>
		[ReadOnly(true)]
		[Category("Neighbours")]
		public short NeighbourCount => BitConverter.ToInt16(this._data, 0x08);

		/// <summary>
		/// Where the vertex's neighbours start in the neighbour table of the volume.
		/// </summary>
		[ReadOnly(true)]
		[Category("Neighbours")]
		public short NeighbourStart => BitConverter.ToInt16(this._data, 0x0A);

		/// <summary>
		/// Vertices this one is joined to.
		/// </summary>
		[ReadOnly(true)]
		[Category("Neighbours")]
		public ValueList Neighbours { get; internal set; } = NoNeighbours;

		internal static ValueList NoNeighbours => ValueList.ReadOnly(Array.Empty<int>());

		/// <summary>
		/// Initializes new instance of <see cref="CollisionVertex"/>.
		/// </summary>
		public CollisionVertex() { }

		/// <summary>
		/// Initializes new instance of <see cref="CollisionVertex"/> from its bytes in the file.
		/// </summary>
		/// <param name="data">The 0x30 bytes of the vertex.</param>
		public CollisionVertex(byte[] data)
		{
			this._data = (byte[])data.Clone();
			this.X = BitConverter.ToSingle(data, 0x10);
			this.Y = BitConverter.ToSingle(data, 0x14);
			this.Z = BitConverter.ToSingle(data, 0x18);
		}

		/// <summary>
		/// Gets the bytes of the vertex as they are written to the file.
		/// </summary>
		public byte[] ToBytes()
		{
			var result = (byte[])this._data.Clone();
			BitConverter.GetBytes(this.X).CopyTo(result, 0x10);
			BitConverter.GetBytes(this.Y).CopyTo(result, 0x14);
			BitConverter.GetBytes(this.Z).CopyTo(result, 0x18);
			return result;
		}

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new CollisionVertex(this.ToBytes()) { Neighbours = this.Neighbours };
			return result;
		}

		/// <summary>
		/// Clones values of another <see cref="SubPart"/>.
		/// </summary>
		/// <param name="other"><see cref="SubPart"/> to clone.</param>
		public override void CloneValuesFrom(SubPart other)
		{
			if (other is CollisionVertex vertex)
			{
				this._data = vertex.ToBytes();
				this.X = vertex.X;
				this.Y = vertex.Y;
				this.Z = vertex.Z;
				this.Neighbours = vertex.Neighbours;
			}
		}

		/// <summary>
		/// Returns the position of the vertex.
		/// </summary>
		public override string ToString() => $"{this.X}, {this.Y}, {this.Z}";
	}
}
