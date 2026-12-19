using Nikki.Core;
using Nikki.Reflection.Enum;
using Nikki.Support.HotPursuit2.Class;
using Nikki.Support.Shared.Framework;



namespace Nikki.Support.HotPursuit2.Framework
{
	/// <summary>
	/// <see cref="Manager{T}"/> of the solid lists of Hot Pursuit 2 (chunk 0x80034000). Read only.
	/// </summary>
	public class SolidBlockManager : SolidBlockManagerBase<SolidBlock>
	{
		/// <summary>
		/// Chunk of a solid list of Hot Pursuit 2.
		/// </summary>
		internal const BinBlockID ListID = (BinBlockID)0x80034000;

		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		public override GameINT GameINT => GameINT.HotPursuit2;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		public override string GameSTR => GameINT.HotPursuit2.ToString();

		/// <summary>
		/// Hot Pursuit 2 lists are 0x80034000 chunks.
		/// </summary>
		protected override BinBlockID ChunkID => ListID;

		/// <summary>
		/// Initializes new instance of <see cref="SolidBlockManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public SolidBlockManager(Datamap db) : base(db) { }

		/// <summary>
		/// Creates a solid list of Hot Pursuit 2.
		/// </summary>
		protected override SolidBlock CreateBlock() => new SolidBlock() { Manager = this };
	}
}
