using Nikki.Support.Prostreet.Framework;



namespace Nikki.Support.Prostreet.Class
{
	/// <summary>
	/// A spline of chunk 0x8003B000, which the garage's light streaks follow.
	/// </summary>
	public class QuickSpline : Shared.Class.QuickSpline
	{
		/// <summary>
		/// Initializes new instance of <see cref="QuickSpline"/>.
		/// </summary>
		public QuickSpline() { }

		/// <summary>
		/// Initializes new instance of <see cref="QuickSpline"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="QuickSplineManager"/> to which this instance belongs to.</param>
		public QuickSpline(string CName, QuickSplineManager manager) => this.MakeNew(CName, manager);
	}
}
