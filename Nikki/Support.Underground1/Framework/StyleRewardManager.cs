using Nikki.Core;
using Nikki.Reflection.Enum;
using Nikki.Support.Underground1.Class;
using Nikki.Support.Shared.Framework;



namespace Nikki.Support.Underground1.Framework
{
	/// <summary>
	/// Manager of the style rewards (chunk 0x00034A08). The game uses at most 128.
	/// </summary>
	public class StyleRewardManager : TableManagerBase<StyleReward>
	{
		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		public override GameINT GameINT => GameINT.Underground1;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		public override string GameSTR => GameINT.Underground1.ToString();

		/// <summary>
		/// Name of this manager.
		/// </summary>
		public override string Name => "StyleRewards";

		/// <summary>
		/// ID of the chunk of the table.
		/// </summary>
		public override BinBlockID ChunkID => BinBlockID.StylePartitions;

		/// <inheritdoc/>
		protected override int MaxCount => 128;

		/// <inheritdoc/>
		protected override string RecordPrefix => "REWARD";

		/// <summary>
		/// Initializes new instance of <see cref="StyleRewardManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public StyleRewardManager(Datamap db) : base(db) { }
	}
}
