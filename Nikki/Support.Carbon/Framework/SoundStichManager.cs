using Nikki.Core;
using Nikki.Support.Carbon.Class;
using Nikki.Support.Shared.Framework;



namespace Nikki.Support.Carbon.Framework
{
	/// <summary>
	/// A <see cref="Manager{T}"/> for the <see cref="SoundStich"/> (chunk 0x8003B500), whose samples are 0x14 bytes.
	/// </summary>
	public class SoundStichManager : SoundStichManagerBase<SoundStich>
	{
		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		public override GameINT GameINT => GameINT.Carbon;

		/// <summary>
		/// Whose samples are 0x14 bytes.
		/// </summary>
		public override bool WideSamples => true;

		/// <summary>
		/// Initializes new instance of <see cref="SoundStichManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public SoundStichManager(Datamap db) : base(db) { }
	}
}
