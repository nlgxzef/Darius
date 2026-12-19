using Nikki.Core;
using Nikki.Reflection.Enum;
using Nikki.Support.Underground1.Class;
using Nikki.Support.Shared.Framework;



namespace Nikki.Support.Underground1.Framework
{
	/// <summary>
	/// Manager of the brand packages of the performance upgrades (chunk 0x00034A0A).
	/// </summary>
	public class PerfUpgradePackageManager : TableManagerBase<PerfUpgradePackage>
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
		public override string Name => "PerfUpgradePackages";

		/// <summary>
		/// ID of the chunk of the table.
		/// </summary>
		public override BinBlockID ChunkID => BinBlockID.GCareer_Styles;

		/// <inheritdoc/>
		protected override string RecordPrefix => "PACKAGE";

		/// <summary>
		/// Initializes new instance of <see cref="PerfUpgradePackageManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public PerfUpgradePackageManager(Datamap db) : base(db) { }
	}
}
