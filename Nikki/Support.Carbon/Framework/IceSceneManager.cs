using Nikki.Core;
using Nikki.Reflection.Enum.IcePart;
using Nikki.Support.Carbon.Class;
using Nikki.Support.Shared.Framework;



namespace Nikki.Support.Carbon.Framework
{
	/// <summary>
	/// A <see cref="Manager{T}"/> for <see cref="IceScene"/> collections: the scenes of the ICE
	/// camera chunks of NFS Carbon (PC and Arcade).
	/// </summary>
	public class IceSceneManager : IceSceneManagerBase<IceScene>
	{
		/// <summary>
		/// Parts of NFS Carbon in the order of InGameB.bun, with the scene limits of the game
		/// (CarbonRelease.exe 0x9C19C8 on the arcade build).
		/// </summary>
		public static readonly IcePartInfo[] PartInfos = new IcePartInfo[]
		{
			new IcePartInfo((int)IcePartCarbon.ShakeData, nameof(IcePartCarbon.ShakeData), 10),
			new IcePartInfo((int)IcePartCarbon.NIS, nameof(IcePartCarbon.NIS), 256),
			new IcePartInfo((int)IcePartCarbon.FMV, nameof(IcePartCarbon.FMV), 40),
			new IcePartInfo((int)IcePartCarbon.MKR, nameof(IcePartCarbon.MKR), 20),
			new IcePartInfo((int)IcePartCarbon.Replay, nameof(IcePartCarbon.Replay), 20),
			new IcePartInfo((int)IcePartCarbon.Generic, nameof(IcePartCarbon.Generic), 40),
		};

		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		public override GameINT GameINT => GameINT.Carbon;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		public override string GameSTR => GameINT.Carbon.ToString();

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
