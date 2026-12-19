using Nikki.Core;
using Nikki.Reflection.Enum;
using Nikki.Support.HotPursuit2.Class;
using Nikki.Support.Shared.Framework;



namespace Nikki.Support.HotPursuit2.Framework
{
	/// <summary>
	/// Manager of the difficulty info (chunk 0x00034B00).
	/// </summary>
	public class DifficultyInfoManager : TableManagerBase<DifficultyInfo>
	{
		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		public override GameINT GameINT => GameINT.HotPursuit2;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		public override string GameSTR => GameINT.HotPursuit2.ToString();

		/// <summary>
		/// Name of this manager.
		/// </summary>
		public override string Name => "DifficultyInfos";

		/// <summary>
		/// ID of the chunk of the table.
		/// </summary>
		public override BinBlockID ChunkID => BinBlockID.DifficultyInfo;

		/// <inheritdoc/>
		protected override bool AlignRecords => false;

		/// <inheritdoc/>
		protected override bool FixedCount => true;

		/// <inheritdoc/>
		protected override string RecordPrefix => "DIFFICULTY";

		/// <summary>
		/// Initializes new instance of <see cref="DifficultyInfoManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public DifficultyInfoManager(Datamap db) : base(db) { }
	}
}
