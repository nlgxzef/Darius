using Nikki.Core;
using Nikki.Reflection.Enum;
using Nikki.Support.Underground1.Class;
using Nikki.Support.Shared.Framework;



namespace Nikki.Support.Underground1.Framework
{
	/// <summary>
	/// Manager of the magazine covers of the career (chunk 0x00030230).
	/// </summary>
	public class MagazineManager : TableManagerBase<MagazineDatabase>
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
		public override string Name => "Magazines";

		/// <summary>
		/// ID of the chunk of the table.
		/// </summary>
		public override BinBlockID ChunkID => BinBlockID.MagazinesFrontend;

		/// <inheritdoc/>
		protected override bool AlignRecords => false;

		/// <inheritdoc/>
		protected override bool FixedCount => true;

		/// <inheritdoc/>
		protected override string RecordPrefix => "MAGAZINES";

		/// <summary>
		/// Initializes new instance of <see cref="MagazineManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public MagazineManager(Datamap db) : base(db) { }
	}
}
