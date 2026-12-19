using Nikki.Core;
using Nikki.Support.Undercover.Class;
using Nikki.Support.Shared.Framework;



namespace Nikki.Support.Undercover.Framework
{
	/// <summary>
	/// A <see cref="Manager{T}"/> for the <see cref="PcaWeights"/> (chunk 0xB0300300).
	/// </summary>
	public class PcaWeightsManager : PcaWeightsManagerBase<PcaWeights>
	{
		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		public override GameINT GameINT => GameINT.Undercover;

		/// <summary>
		/// Initializes new instance of <see cref="PcaWeightsManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public PcaWeightsManager(Datamap db) : base(db) { }
	}
}
