using Nikki.Core;
using Nikki.Support.MostWanted.Framework;
using System.ComponentModel;



namespace Nikki.Support.MostWanted.Class
{
	/// <summary>
	/// <see cref="SolidBlock"/> is a solid list (GeometryPack) of NFS Most Wanted. Read only.
	/// </summary>
	public class SolidBlock : Shared.Class.SolidBlock
	{
		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override GameINT GameINT => GameINT.MostWanted;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override string GameSTR => GameINT.MostWanted.ToString();

		/// <summary>
		/// Manager to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public SolidBlockManager Manager { get; set; }

		/// <summary>
		/// Size of eSolidListHeader in NFS Most Wanted.
		/// </summary>
		protected override int ListHeaderSize => 0x90;

		/// <summary>
		/// Where the name of a solid starts in NFS Most Wanted's eSolid.
		/// </summary>
		protected override int SolidNameOffset => 0xA0;
	}
}
