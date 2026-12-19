using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using System;
using System.ComponentModel;
using System.Globalization;



namespace Nikki.Support.Shared.Parts.SplineParts
{
	/// <summary>
	/// A control point of a <see cref="Class.QuickSpline"/>: where it is, and how far along the spline.
	/// </summary>
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public class SplinePoint : SubPart
	{
		/// <summary>
		/// X coordinate of the point.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("X coordinate of the point.")]
		public float X { get; set; }

		/// <summary>
		/// Y coordinate of the point.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Y coordinate of the point.")]
		public float Y { get; set; }

		/// <summary>
		/// Z coordinate of the point.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Z coordinate of the point.")]
		public float Z { get; set; }

		/// <summary>
		/// Distance along the spline to the point; 0 at the first one and the spline's Length at the last one.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Distance along the spline to the point; 0 at the first one and the spline's Length at the last one.")]
		public float W { get; set; }

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new SplinePoint();
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Clones values of another <see cref="SubPart"/>.
		/// </summary>
		/// <param name="other"><see cref="SubPart"/> to clone.</param>
		public override void CloneValuesFrom(SubPart other)
		{
			if (other is SplinePoint part && !ReferenceEquals(this, other))
			{

				this.X = part.X;
				this.Y = part.Y;
				this.Z = part.Z;
				this.W = part.W;

			}
		}

		/// <summary>
		/// Returns the coordinates and distance of the point.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString() => String.Format(CultureInfo.InvariantCulture, "({0}, {1}, {2}) at {3}", this.X, this.Y, this.Z, this.W);
	}
}
