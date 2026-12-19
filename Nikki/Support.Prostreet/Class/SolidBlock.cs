using Nikki.Core;
using Nikki.Support.Prostreet.Framework;
using System.ComponentModel;



namespace Nikki.Support.Prostreet.Class
{
	/// <summary>
	/// <see cref="SolidBlock"/> is a solid list (GeometryPack) of NFS ProStreet. Read only.
	/// </summary>
	public class SolidBlock : Shared.Class.SolidBlock
	{
		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override GameINT GameINT => GameINT.Prostreet;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override string GameSTR => GameINT.Prostreet.ToString();

		/// <summary>
		/// Manager to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public SolidBlockManager Manager { get; set; }

		/// <summary>
		/// Size of eSolidListHeader in NFS ProStreet.
		/// </summary>
		protected override int ListHeaderSize => 0x90;

		/// <summary>
		/// Where the name of a solid starts in NFS ProStreet's eSolid.
		/// </summary>
		protected override int SolidNameOffset => 0xB8;
	}
}
