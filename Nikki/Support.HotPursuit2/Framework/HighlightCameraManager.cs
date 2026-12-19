using Nikki.Reflection.Enum;
using Nikki.Support.HotPursuit2.Class;
using Nikki.Utils;
using System;



namespace Nikki.Support.HotPursuit2.Framework
{
	/// <summary>
	/// <see cref="CameraSetManager"/> of the highlight cameras of a track (0x80034405, cameras 0x00034450); its car vortex chunk (0x00034440) is kept as it is.
	/// </summary>
	public class HighlightCameraManager : CameraSetManager
	{
		/// <summary>
		/// Initializes new instance of <see cref="HighlightCameraManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public HighlightCameraManager(Datamap db) : base(db) { }

		/// <summary>
		/// Name of this manager.
		/// </summary>
		public override string Name => "HighlightCameras";

		/// <inheritdoc/>
		public override BinBlockID ChunkID => (BinBlockID)0x80034405;

		/// <inheritdoc/>
		protected override uint ItemID => 0x00034450;
	}
}
