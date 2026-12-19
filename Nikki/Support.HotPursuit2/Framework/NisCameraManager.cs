using Nikki.Reflection.Enum;
using Nikki.Support.HotPursuit2.Class;
using Nikki.Utils;
using System;



namespace Nikki.Support.HotPursuit2.Framework
{
	/// <summary>
	/// <see cref="CameraSetManager"/> of the cameras of the in-game cinematics (0x80034420, cameras 0x00034480).
	/// </summary>
	public class NisCameraManager : CameraSetManager
	{
		/// <summary>
		/// Initializes new instance of <see cref="NisCameraManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public NisCameraManager(Datamap db) : base(db) { }

		/// <summary>
		/// Name of this manager.
		/// </summary>
		public override string Name => "NisCameras";

		/// <inheritdoc/>
		public override BinBlockID ChunkID => (BinBlockID)0x80034420;

		/// <inheritdoc/>
		protected override uint ItemID => 0x00034480;

		/// <summary>
		/// The cameras of the in-game cinematics start with their name and have no type.
		/// </summary>
		protected override int NameOffset => 0x00;
	}
}
