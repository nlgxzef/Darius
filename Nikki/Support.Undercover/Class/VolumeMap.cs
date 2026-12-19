using Nikki.Support.Undercover.Framework;



namespace Nikki.Support.Undercover.Class
{
	/// <summary>
	/// The volume texture the game gives the shaders as VOLUMEMAP_TEXTURE (chunk 0x30300200).
	/// </summary>
	public class VolumeMap : Shared.Class.VolumeMap
	{
		/// <summary>
		/// Initializes new instance of <see cref="VolumeMap"/>.
		/// </summary>
		public VolumeMap() { }

		/// <summary>
		/// Initializes new instance of <see cref="VolumeMap"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="VolumeMapManager"/> to which this instance belongs to.</param>
		public VolumeMap(string CName, VolumeMapManager manager) => this.MakeNew(CName, manager);
	}
}
