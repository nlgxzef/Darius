using Nikki.Core;
using Nikki.Reflection.Enum;
using Nikki.Support.Underground1.Class;
using Nikki.Support.Shared.Framework;



namespace Nikki.Support.Underground1.Framework
{
	/// <summary>
	/// Manager of the widebody decal slots of the cars (chunk 0x00030240).
	/// </summary>
	public class WideDecalManager : TableManagerBase<WideDecal>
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
		public override string Name => "WideDecals";

		/// <summary>
		/// ID of the chunk of the table.
		/// </summary>
		public override BinBlockID ChunkID => BinBlockID.WideDecals;

		/// <inheritdoc/>
		protected override bool AlignRecords => false;

		/// <inheritdoc/>
		protected override int HeaderSize => 4;

		/// <inheritdoc/>
		protected override int CountOffset => 0;

		/// <inheritdoc/>
		protected override string RecordPrefix => "WIDEDECAL";

		/// <summary>
		/// Initializes new instance of <see cref="WideDecalManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public WideDecalManager(Datamap db) : base(db) { }
	}
}
