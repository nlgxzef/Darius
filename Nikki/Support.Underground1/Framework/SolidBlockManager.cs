using Nikki.Core;
using Nikki.Support.Underground1.Class;
using Nikki.Support.Shared.Framework;



namespace Nikki.Support.Underground1.Framework
{
	/// <summary>
	/// <see cref="Core.Manager{T}"/> of the solid lists (GeometryPack) of NFS Underground. Read only.
	/// </summary>
	public class SolidBlockManager : SolidBlockManagerBase<SolidBlock>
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
		/// Initializes new instance of <see cref="SolidBlockManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public SolidBlockManager(Datamap db) : base(db) { }

		/// <summary>
		/// Creates a solid list of NFS Underground.
		/// </summary>
		protected override SolidBlock CreateBlock() => new SolidBlock() { Manager = this };
	}
}
