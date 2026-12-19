using Nikki.Core;
using Nikki.Support.Prostreet.Class;
using Nikki.Support.Shared.Framework;



namespace Nikki.Support.Prostreet.Framework
{
	/// <summary>
	/// A <see cref="Manager{T}"/> for the <see cref="QuickSpline"/> (chunk 0x8003B000).
	/// </summary>
	public class QuickSplineManager : QuickSplineManagerBase<QuickSpline>
	{
		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		public override GameINT GameINT => GameINT.Prostreet;

		/// <summary>
		/// Initializes new instance of <see cref="QuickSplineManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public QuickSplineManager(Datamap db) : base(db) { }
	}
}
