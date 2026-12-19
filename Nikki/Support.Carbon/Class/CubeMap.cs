using Nikki.Support.Carbon.Framework;



namespace Nikki.Support.Carbon.Class
{
	/// <summary>
	/// A reflection cube map of car glass (chunk 0x30300201).
	/// </summary>
	public class CubeMap : Shared.Class.CubeMap
	{
		/// <summary>
		/// Initializes new instance of <see cref="CubeMap"/>.
		/// </summary>
		public CubeMap() { }

		/// <summary>
		/// Initializes new instance of <see cref="CubeMap"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="CubeMapManager"/> to which this instance belongs to.</param>
		public CubeMap(string CName, CubeMapManager manager) => this.MakeNew(CName, manager);
	}
}
