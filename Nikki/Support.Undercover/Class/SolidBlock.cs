using Nikki.Core;
using Nikki.Support.Undercover.Framework;
using System.ComponentModel;



namespace Nikki.Support.Undercover.Class
{
	/// <summary>
	/// <see cref="SolidBlock"/> is a solid list (GeometryPack) of NFS Undercover. Read only.
	/// </summary>
	public class SolidBlock : Shared.Class.SolidBlock
	{
		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override GameINT GameINT => GameINT.Undercover;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override string GameSTR => GameINT.Undercover.ToString();

		/// <summary>
		/// Manager to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public SolidBlockManager Manager { get; set; }

		/// <summary>
		/// Size of eSolidListHeader in NFS Undercover.
		/// </summary>
		protected override int ListHeaderSize => 0x90;

		/// <summary>
		/// Where the name of a solid starts in NFS Undercover's eSolid.
		/// </summary>
		protected override int SolidNameOffset => 0xC8;
	}
}
