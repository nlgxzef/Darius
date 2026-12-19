using Nikki.Core;
using Nikki.Reflection.Enum;
using Nikki.Support.HotPursuit2.Class;
using Nikki.Support.Shared.Framework;



namespace Nikki.Support.HotPursuit2.Framework
{
	/// <summary>
	/// Manager of the car skins (chunk 0x00034601).
	/// </summary>
	public class CarSkinManager : TableManagerBase<CarSkin>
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
		public override string Name => "CarSkins";

		/// <summary>
		/// ID of the chunk of the table.
		/// </summary>
		public override BinBlockID ChunkID => BinBlockID.CarSkins;

		/// <inheritdoc/>
		protected override bool AlignRecords => false;

		/// <inheritdoc/>
		protected override string RecordPrefix => "SKIN";

		/// <summary>
		/// Initializes new instance of <see cref="CarSkinManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public CarSkinManager(Datamap db) : base(db) { }
	}
}
