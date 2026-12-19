using Nikki.Core;
using Nikki.Reflection.Enum.IcePart;
using Nikki.Support.Shared.Framework;
using Nikki.Support.Underground2.Class;



namespace Nikki.Support.Underground2.Framework
{
	/// <summary>
	/// A <see cref="Manager{T}"/> for <see cref="IceScene"/> collections: the scenes of the ICE
	/// camera chunks of NFS Underground 2 (its DragCamera sets).
	/// </summary>
	public class IceSceneManager : IceSceneManagerBase<IceScene>
	{
		/// <summary>
		/// Parts of NFS Underground 2 with the scene limits of the game (InitDragCameraManager).
		/// The game files have one part each.
		/// </summary>
		public static readonly IcePartInfo[] PartInfos = new IcePartInfo[]
		{
			new IcePartInfo((int)IcePartUnderground2.NIS, nameof(IcePartUnderground2.NIS), 256),
			new IcePartInfo((int)IcePartUnderground2.Route, nameof(IcePartUnderground2.Route), 3000),
			new IcePartInfo((int)IcePartUnderground2.Generic, nameof(IcePartUnderground2.Generic), 100),
		};

		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		public override GameINT GameINT => GameINT.Underground2;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		public override string GameSTR => GameINT.Underground2.ToString();

		/// <summary>
		/// Parts of the game in the order they are written, with their scene limits.
		/// </summary>
		public override IcePartInfo[] Parts => PartInfos;

		/// <summary>
		/// Initializes new instance of <see cref="IceSceneManager"/>. The part chunks of the
		/// game files start at 0x80 bytes.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public IceSceneManager(Datamap db) : base(db, new Alignment(0x80, Alignment.AlignmentType.Modular)) { }

		/// <summary>
		/// Creates a scene of the game.
		/// </summary>
		/// <returns>The new scene, with this manager set.</returns>
		protected override IceScene CreateScene() => new IceScene() { Manager = this };

		/// <summary>
		/// Returns the key of the scene with the name provided: the route number and direction
		/// for RouteNFwd and RouteNBwd, else the hash of the name.
		/// </summary>
		/// <param name="cname">Name of the scene.</param>
		/// <returns>Key of the scene.</returns>
		protected override uint KeyFromName(string cname) => IceScene.KeyFromName(cname);
	}
}
