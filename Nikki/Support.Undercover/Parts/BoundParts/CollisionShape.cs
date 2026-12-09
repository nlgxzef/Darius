using Nikki.Reflection.Abstract;
using Nikki.Reflection.Enum;
using Nikki.Support.Undercover.Class;
using System;
using System.ComponentModel;
using System.IO;

namespace Nikki.Support.Undercover.Parts.BoundParts
{
	/// <summary>
	/// <see cref="CollisionShape"/> is the Havok shape (hkpShape) a <see cref="CollisionBound"/> of a
	/// <see cref="Collision"/> collides with.
	/// </summary>
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public abstract class CollisionShape : SubPart
	{
		/// <summary>
		/// Offset of this shape in the data of its collision; -1 when it was not read from one.
		/// </summary>
		[Browsable(false)]
		public int Offset { get; set; } = -1;

		/// <summary>
		/// Havok class of this shape.
		/// </summary>
		[Browsable(false)]
		public abstract CollisionClass ClassID { get; }

		/// <summary>
		/// Size of this shape in the data of its collision, without the arrays it points to.
		/// </summary>
		[Browsable(false)]
		public abstract int Size { get; }

		/// <summary>
		/// Bytes of this shape as it was read, kept under the values a rebuilt collision writes.
		/// </summary>
		internal byte[] Template { get; set; }

		/// <summary>
		/// Shape that this shape moves or turns, for <see cref="ConvexTranslateShape"/> and
		/// <see cref="ConvexTransformShape"/>; null for the others.
		/// </summary>
		internal virtual CollisionShape Inner { get => null; set { } }

		/// <summary>
		/// Writes this shape the way a rebuilt collision lays it out: the bytes it was read from (zeros for a new
		/// shape) with its values written over them, and zeros where the file has pointers.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write with.</param>
		/// <param name="at">Offset in the data of the collision this shape is written at.</param>
		internal virtual void Build(BinaryWriter bw, int at)
		{
			var buffer = this.NewBuffer(this.Size);

			using (var ms = new MemoryStream(buffer))
			using (var writer = new BinaryWriter(ms))
			{

				this.Offset = 0;
				this.PatchValues(writer);

			}

			bw.Write(buffer);
			this.Offset = at;
		}

		/// <summary>
		/// Returns a buffer of the size given holding <see cref="Template"/>, or zeros for a new shape.
		/// </summary>
		/// <param name="size">Size of the buffer.</param>
		/// <returns>The buffer.</returns>
		protected byte[] NewBuffer(int size)
		{
			var buffer = new byte[size];
			if (this.Template != null) Array.Copy(this.Template, buffer, Math.Min(buffer.Length, this.Template.Length));
			return buffer;
		}

		/// <summary>
		/// Writes the values of this shape over its bytes at <see cref="Offset"/>.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> over the data of the collision.</param>
		internal abstract void PatchValues(BinaryWriter bw);

		/// <summary>
		/// Copies <see cref="Template"/> to another shape.
		/// </summary>
		/// <param name="result">Shape to copy to.</param>
		/// <returns>The shape copied to.</returns>
		protected CollisionShape CopyTemplate(CollisionShape result)
		{
			result.Template = (byte[])this.Template?.Clone();
			return result;
		}
	}
}
