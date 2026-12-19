using Nikki.Support.Underground2.Framework;



namespace Nikki.Support.Underground2.Class
{
	/// <summary>
	/// <see cref="FEngFont"/> is a font of the menus and the HUD of the game.
	/// </summary>
	public class FEngFont : Shared.Class.FEngFont
	{
		/// <summary>
		/// Initializes new instance of <see cref="FEngFont"/>.
		/// </summary>
		public FEngFont() { }

		/// <summary>
		/// Initializes new instance of <see cref="FEngFont"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="FEngFontManager"/> to which this instance belongs to.</param>
		public FEngFont(string CName, FEngFontManager manager) => this.MakeNew(CName, manager);
	}
}
