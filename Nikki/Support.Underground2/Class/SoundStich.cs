using Nikki.Support.Underground2.Framework;



namespace Nikki.Support.Underground2.Class
{
	/// <summary>
	/// A sound stich of chunk 0x8003B500: a sound the game builds from samples of the sound banks.
	/// </summary>
	public class SoundStich : Shared.Class.SoundStich
	{
		/// <summary>
		/// Initializes new instance of <see cref="SoundStich"/>.
		/// </summary>
		public SoundStich() { }

		/// <summary>
		/// Initializes new instance of <see cref="SoundStich"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="SoundStichManager"/> to which this instance belongs to.</param>
		public SoundStich(string CName, SoundStichManager manager) => this.MakeNew(CName, manager);
	}
}
