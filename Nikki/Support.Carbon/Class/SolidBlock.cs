using Nikki.Core;
using Nikki.Support.Carbon.Framework;
using System.ComponentModel;



namespace Nikki.Support.Carbon.Class
{
	/// <summary>
	/// <see cref="SolidBlock"/> is a solid list (GeometryPack) of NFS Carbon. Read only.
	/// </summary>
	public class SolidBlock : Shared.Class.SolidBlock
	{
		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override GameINT GameINT => GameINT.Carbon;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override string GameSTR => GameINT.Carbon.ToString();

		/// <summary>
		/// Manager to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public SolidBlockManager Manager { get; set; }

		/// <summary>
		/// Size of eSolidListHeader in NFS Carbon.
		/// </summary>
		protected override int ListHeaderSize => 0x90;

		/// <summary>
		/// Where the name of a solid starts in NFS Carbon's eSolid.
		/// </summary>
		protected override int SolidNameOffset => 0xA0;
	}
}
