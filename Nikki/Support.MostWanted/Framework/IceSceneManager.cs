using Nikki.Core;
using Nikki.Reflection.Enum.IcePart;
using Nikki.Support.MostWanted.Class;
using Nikki.Support.Shared.Framework;



namespace Nikki.Support.MostWanted.Framework
{
	/// <summary>
	/// A <see cref="Manager{T}"/> for <see cref="IceScene"/> collections: the scenes of the ICE
	/// camera chunks of NFS Most Wanted. The camera shakes (chunk 0x0003B211) stay in the file as they are.
	/// </summary>
	public class IceSceneManager : IceSceneManagerBase<IceScene>
	{
		/// <summary>
		/// Parts of NFS Most Wanted in the order of InGameB.bun, with the scene limits of the game
		/// (ICECameras AddCameraGroup and Init).
		/// </summary>
		public static readonly IcePartInfo[] PartInfos = new IcePartInfo[]
		{
			new IcePartInfo((int)IcePartMostWanted.NIS, nameof(IcePartMostWanted.NIS), 256),
			new IcePartInfo((int)IcePartMostWanted.FMV, nameof(IcePartMostWanted.FMV), 10),
			new IcePartInfo((int)IcePartMostWanted.Replay, nameof(IcePartMostWanted.Replay), 50),
			new IcePartInfo((int)IcePartMostWanted.Generic, nameof(IcePartMostWanted.Generic), 50),
		};

		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		public override GameINT GameINT => GameINT.MostWanted;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		public override string GameSTR => GameINT.MostWanted.ToString();

		/// <summary>
		/// Parts of the game in the order they are written, with their scene limits.
		/// </summary>
		public override IcePartInfo[] Parts => PartInfos;

		/// <summary>
		/// Initializes new instance of <see cref="IceSceneManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public IceSceneManager(Datamap db) : base(db, Alignment.Default) { }

		/// <summary>
		/// Creates a scene of the game.
		/// </summary>
		/// <returns>The new scene, with this manager set.</returns>
		protected override IceScene CreateScene() => new IceScene() { Manager = this };
	}
}
