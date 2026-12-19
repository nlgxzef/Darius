using Nikki.Core;
using Nikki.Support.Underground2.Class;
using Nikki.Support.Shared.Framework;



namespace Nikki.Support.Underground2.Framework
{
	/// <summary>
	/// <see cref="Manager{T}"/> of the collision volumes (CV) of NFS Underground 2.
	/// </summary>
	public class CollisionVolumeManager : CollisionVolumeManagerBase<CollisionVolume>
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
		/// Initializes new instance of <see cref="CollisionVolumeManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public CollisionVolumeManager(Datamap db) : base(db) { }

		/// <summary>
		/// Creates a collision volume of NFS Underground 2.
		/// </summary>
		protected override CollisionVolume CreateVolume() => new CollisionVolume() { Manager = this };
	}
}
