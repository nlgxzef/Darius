using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using System;
using System.ComponentModel;
using System.Globalization;



namespace Nikki.Support.MostWanted.Parts.ShakeParts
{
	/// <summary>
	/// A key of a <see cref="Class.IceShake"/> (ICEShakeData): the shake of the camera at one moment.
	/// </summary>
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public class ShakeKey : SubPart
	{
		/// <summary>
		/// First value of q.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("First value of q.")]
		public float Q1 { get; set; }

		/// <summary>
		/// Second value of q.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Second value of q.")]
		public float Q2 { get; set; }

		/// <summary>
		/// Third value of q.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Third value of q.")]
		public float Q3 { get; set; }

		/// <summary>
		/// First value of p.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("First value of p.")]
		public float P1 { get; set; }

		/// <summary>
		/// Second value of p.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Second value of p.")]
		public float P2 { get; set; }

		/// <summary>
		/// Third value of p.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Third value of p.")]
		public float P3 { get; set; }

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new ShakeKey();
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Clones values of another <see cref="SubPart"/>.
		/// </summary>
		/// <param name="other"><see cref="SubPart"/> to clone.</param>
		public override void CloneValuesFrom(SubPart other)
		{
			if (other is ShakeKey part && !ReferenceEquals(this, other))
			{

				this.Q1 = part.Q1;
				this.Q2 = part.Q2;
				this.Q3 = part.Q3;
				this.P1 = part.P1;
				this.P2 = part.P2;
				this.P3 = part.P3;

			}
		}

		/// <summary>
		/// Returns the values of the key.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString() => String.Format(CultureInfo.InvariantCulture, "q ({0}, {1}, {2}), p ({3}, {4}, {5})", this.Q1, this.Q2, this.Q3, this.P1, this.P2, this.P3);
	}
}
