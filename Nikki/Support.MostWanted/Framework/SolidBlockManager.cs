using Nikki.Core;
using Nikki.Support.MostWanted.Class;
using Nikki.Support.Shared.Framework;



namespace Nikki.Support.MostWanted.Framework
{
	/// <summary>
	/// <see cref="Core.Manager{T}"/> of the solid lists (GeometryPack) of NFS Most Wanted. Read only.
	/// </summary>
	public class SolidBlockManager : SolidBlockManagerBase<SolidBlock>
	{
		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		public override GameINT GameINT => GameINT.MostWanted;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		public override string GameSTR => GameINT.MostWanted.ToString();

		/// <summary>
		/// Initializes new instance of <see cref="SolidBlockManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public SolidBlockManager(Datamap db) : base(db) { }

		/// <summary>
		/// Creates a solid list of NFS Most Wanted.
		/// </summary>
		protected override SolidBlock CreateBlock() => new SolidBlock() { Manager = this };
	}
}
