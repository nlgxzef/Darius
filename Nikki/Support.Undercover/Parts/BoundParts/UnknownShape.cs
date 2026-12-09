using Nikki.Reflection.Abstract;
using Nikki.Reflection.Enum;
using Nikki.Support.Undercover.Class;
using System;
using System.ComponentModel;
using System.IO;

namespace Nikki.Support.Undercover.Parts.BoundParts
{
	/// <summary>
	/// <see cref="UnknownShape"/> is a shape of a <see cref="Collision"/> that Nikki does not read, such as one
	/// the file points to without naming its class. Its bytes are kept as they were read.
	/// </summary>
	public class UnknownShape : CollisionShape
	{
		private readonly CollisionClass _class;
		private readonly int _size;

		/// <summary>
		/// Havok class of this shape, as its virtual fixup names it; 0 when it has none.
		/// </summary>
		[ReadOnly(true)]
		public override CollisionClass ClassID => this._class;

		/// <summary>
		/// Size of this shape in the data of its collision.
		/// </summary>
		[ReadOnly(true)]
		public override int Size => this._size;

		/// <summary>
		/// Initializes new instance of <see cref="UnknownShape"/>.
		/// </summary>
		/// <param name="type">Havok class of the shape; 0 when it has none.</param>
		/// <param name="size">Size of the shape.</param>
		public UnknownShape(CollisionClass type, int size)
		{
			this._class = type;
			this._size = Math.Max(0, size);
		}

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy() => this.CopyTemplate(new UnknownShape(this._class, this._size));

		/// <summary>
		/// Keeps the bytes of this shape: it has no values to write.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> over the data of the collision.</param>
		internal override void PatchValues(BinaryWriter bw) { }

		/// <summary>
		/// Returns UnknownShape string value.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString() => $"UnknownShape (0x{(uint)this._class:X8})";
	}
}
