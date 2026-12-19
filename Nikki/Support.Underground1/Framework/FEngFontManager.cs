using Nikki.Core;
using Nikki.Reflection.Enum;
using Nikki.Support.Underground1.Class;
using Nikki.Support.Shared.Framework;



namespace Nikki.Support.Underground1.Framework
{
	/// <summary>
	/// A <see cref="Manager{T}"/> for <see cref="FEngFont"/> collections (chunks 0x00030201).
	/// </summary>
	public class FEngFontManager : FontManagerBase<FEngFont>
	{
		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		public override GameINT GameINT => GameINT.Underground1;

		/// <summary>
		/// Name of this manager.
		/// </summary>
		public override string Name => "FEngFonts";

		/// <summary>
		/// ID of the chunk of a font.
		/// </summary>
		public override BinBlockID ChunkID => BinBlockID.FEngFont;

		/// <summary>
		/// Initializes new instance of <see cref="FEngFontManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public FEngFontManager(Datamap db) : base(db) { }
	}
}
