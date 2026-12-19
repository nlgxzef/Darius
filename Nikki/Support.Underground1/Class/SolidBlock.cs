using Nikki.Core;
using Nikki.Support.Underground1.Framework;
using System.ComponentModel;



namespace Nikki.Support.Underground1.Class
{
	/// <summary>
	/// <see cref="SolidBlock"/> is a solid list (GeometryPack) of NFS Underground. Read only.
	/// </summary>
	public class SolidBlock : Shared.Class.SolidBlock
	{
		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override GameINT GameINT => GameINT.Underground1;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override string GameSTR => GameINT.Underground1.ToString();

		/// <summary>
		/// Manager to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public SolidBlockManager Manager { get; set; }

		/// <summary>
		/// Size of eSolidListHeader in NFS Underground.
		/// </summary>
		protected override int ListHeaderSize => 0x80;

		/// <summary>
		/// Where the name of a solid starts in NFS Underground's eSolid.
		/// </summary>
		protected override int SolidNameOffset => 0x94;

		/// <summary>
		/// NFS Underground's eSolid has no Volume or Density.
		/// </summary>
		protected override int SolidVolumeOffset => -1;
	}
}
