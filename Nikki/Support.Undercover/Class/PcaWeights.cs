using Nikki.Support.Undercover.Framework;



namespace Nikki.Support.Undercover.Class
{
	/// <summary>
	/// Weights of a texture animated by principal components, chunk 0xB0300300.
	/// </summary>
	public class PcaWeights : Shared.Class.PcaWeights
	{
		/// <summary>
		/// Initializes new instance of <see cref="PcaWeights"/>.
		/// </summary>
		public PcaWeights() { }

		/// <summary>
		/// Initializes new instance of <see cref="PcaWeights"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="PcaWeightsManager"/> to which this instance belongs to.</param>
		public PcaWeights(string CName, PcaWeightsManager manager) => this.MakeNew(CName, manager);
	}
}
