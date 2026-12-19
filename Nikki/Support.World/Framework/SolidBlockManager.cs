using Nikki.Core;
using Nikki.Support.World.Class;
using Nikki.Support.Shared.Framework;



namespace Nikki.Support.World.Framework
{
	/// <summary>
	/// <see cref="Core.Manager{T}"/> of the solid lists (GeometryPack) of NFS World. Read only.
	/// </summary>
	public class SolidBlockManager : SolidBlockManagerBase<SolidBlock>
	{
		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		public override GameINT GameINT => GameINT.World;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		public override string GameSTR => GameINT.World.ToString();

		/// <summary>
		/// Initializes new instance of <see cref="SolidBlockManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public SolidBlockManager(Datamap db) : base(db) { }

		/// <summary>
		/// Creates a solid list of NFS World.
		/// </summary>
		protected override SolidBlock CreateBlock() => new SolidBlock() { Manager = this };
	}
}
