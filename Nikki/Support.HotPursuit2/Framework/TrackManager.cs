using Nikki.Core;
using Nikki.Reflection.Enum;
using Nikki.Support.HotPursuit2.Class;
using Nikki.Support.Shared.Framework;



namespace Nikki.Support.HotPursuit2.Framework
{
	/// <summary>
	/// Manager of the tracks (chunk 0x00034201).
	/// </summary>
	public class TrackManager : TableManagerBase<Track>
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
		public override string Name => "Tracks";

		/// <summary>
		/// ID of the chunk of the table.
		/// </summary>
		public override BinBlockID ChunkID => BinBlockID.Tracks;

		/// <inheritdoc/>
		protected override bool AlignRecords => false;

		/// <inheritdoc/>
		protected override bool FixedCount => true;

		/// <inheritdoc/>
		protected override string RecordPrefix => "TRACK";

		/// <summary>
		/// Initializes new instance of <see cref="TrackManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public TrackManager(Datamap db) : base(db) { }
	}
}
