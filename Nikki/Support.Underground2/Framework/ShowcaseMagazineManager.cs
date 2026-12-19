using Nikki.Core;
using Nikki.Reflection.Enum;
using Nikki.Support.Underground2.Class;
using Nikki.Support.Shared.Framework;



namespace Nikki.Support.Underground2.Framework
{
	/// <summary>
	/// A <see cref="TableManagerBase{TRecord}"/> for the magazine shots of the showcase (chunk 0x00030231 in
	/// FRONTEND\MAGAZINES_SHOWCASE.BIN), which LoaderSCMagazines reads.
	/// </summary>
	public class ShowcaseMagazineManager : TableManagerBase<ShowcaseMagazineDatabase>
	{
		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		public override GameINT GameINT => GameINT.Underground2;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		public override string GameSTR => GameINT.Underground2.ToString();

		/// <summary>
		/// Name of this manager.
		/// </summary>
		public override string Name => "ShowcaseMagazines";

		/// <summary>
		/// ID of the chunk of the table.
		/// </summary>
		public override BinBlockID ChunkID => BinBlockID.MagazinesShowcase;

		/// <summary>
		/// The database follows the chunk header.
		/// </summary>
		protected override bool AlignRecords => false;

		/// <summary>
		/// There is one database.
		/// </summary>
		protected override bool FixedCount => true;

		/// <summary>
		/// Name of the database.
		/// </summary>
		protected override string RecordPrefix => "SHOWCASE_MAGAZINES";

		/// <summary>
		/// Initializes new instance of <see cref="ShowcaseMagazineManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public ShowcaseMagazineManager(Datamap db) : base(db) { }
	}
}
