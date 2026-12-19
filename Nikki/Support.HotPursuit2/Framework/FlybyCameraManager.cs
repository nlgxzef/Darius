using Nikki.Reflection.Enum;
using Nikki.Support.HotPursuit2.Class;
using Nikki.Utils;
using System;



namespace Nikki.Support.HotPursuit2.Framework
{
	/// <summary>
	/// <see cref="CameraSetManager"/> of the flyby cameras of a track (0x80034425, cameras 0x00034490).
	/// </summary>
	public class FlybyCameraManager : CameraSetManager
	{
		/// <summary>
		/// Initializes new instance of <see cref="FlybyCameraManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public FlybyCameraManager(Datamap db) : base(db) { }

		/// <summary>
		/// Name of this manager.
		/// </summary>
		public override string Name => "FlybyCameras";

		/// <inheritdoc/>
		public override BinBlockID ChunkID => (BinBlockID)0x80034425;

		/// <inheritdoc/>
		protected override uint ItemID => 0x00034490;
	}
}
