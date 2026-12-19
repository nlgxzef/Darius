using Nikki.Reflection.Enum;
using Nikki.Support.HotPursuit2.Class;
using Nikki.Utils;
using System;



namespace Nikki.Support.HotPursuit2.Framework
{
	/// <summary>
	/// <see cref="CameraSetManager"/> of the post-race cameras (0x80034415, cameras 0x00034470).
	/// </summary>
	public class PostRaceCameraManager : CameraSetManager
	{
		/// <summary>
		/// Initializes new instance of <see cref="PostRaceCameraManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public PostRaceCameraManager(Datamap db) : base(db) { }

		/// <summary>
		/// Name of this manager.
		/// </summary>
		public override string Name => "PostRaceCameras";

		/// <inheritdoc/>
		public override BinBlockID ChunkID => (BinBlockID)0x80034415;

		/// <inheritdoc/>
		protected override uint ItemID => 0x00034470;
	}
}
