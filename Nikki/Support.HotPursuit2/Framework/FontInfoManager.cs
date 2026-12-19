using Nikki.Core;
using Nikki.Reflection.Enum;
using Nikki.Support.HotPursuit2.Class;
using Nikki.Support.Shared.Framework;



namespace Nikki.Support.HotPursuit2.Framework
{
	/// <summary>
	/// A <see cref="Manager{T}"/> for <see cref="FontInfo"/> collections (chunks 0x00015010).
	/// </summary>
	public class FontInfoManager : FontManagerBase<FontInfo>
	{
		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		public override GameINT GameINT => GameINT.HotPursuit2;

		/// <summary>
		/// Name of this manager.
		/// </summary>
		public override string Name => "FontInfos";

		/// <summary>
		/// ID of the chunk of a font.
		/// </summary>
		public override BinBlockID ChunkID => BinBlockID.FontInfo;

		/// <summary>
		/// Initializes new instance of <see cref="FontInfoManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public FontInfoManager(Datamap db) : base(db) { }
	}
}
