using Nikki.Core;
using Nikki.Support.Carbon.Class;
using Nikki.Support.Shared.Framework;



namespace Nikki.Support.Carbon.Framework
{
	/// <summary>
	/// A <see cref="Manager{T}"/> for the <see cref="VolumeMap"/> (chunk 0x30300200).
	/// </summary>
	public class VolumeMapManager : VolumeMapManagerBase<VolumeMap>
	{
		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		public override GameINT GameINT => GameINT.Carbon;

		/// <summary>
		/// Initializes new instance of <see cref="VolumeMapManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public VolumeMapManager(Datamap db) : base(db) { }
	}
}
