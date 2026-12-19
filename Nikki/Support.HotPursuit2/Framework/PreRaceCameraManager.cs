using Nikki.Reflection.Enum;
using Nikki.Support.HotPursuit2.Class;
using Nikki.Utils;
using System;



namespace Nikki.Support.HotPursuit2.Framework
{
	/// <summary>
	/// <see cref="CameraSetManager"/> of the pre-race cameras (0x80034410, cameras 0x00034460).
	/// </summary>
	public class PreRaceCameraManager : CameraSetManager
	{
		/// <summary>
		/// Initializes new instance of <see cref="PreRaceCameraManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public PreRaceCameraManager(Datamap db) : base(db) { }

		/// <summary>
		/// Name of this manager.
		/// </summary>
		public override string Name => "PreRaceCameras";

		/// <inheritdoc/>
		public override BinBlockID ChunkID => (BinBlockID)0x80034410;

		/// <inheritdoc/>
		protected override uint ItemID => 0x00034460;
	}
}
