using Nikki.Core;
using Nikki.Support.World.Framework;
using System.ComponentModel;



namespace Nikki.Support.World.Class
{
	/// <summary>
	/// <see cref="SolidBlock"/> is a solid list (GeometryPack) of NFS World. Read only.
	/// </summary>
	public class SolidBlock : Shared.Class.SolidBlock
	{
		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override GameINT GameINT => GameINT.World;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override string GameSTR => GameINT.World.ToString();

		/// <summary>
		/// Manager to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public SolidBlockManager Manager { get; set; }

		/// <summary>
		/// Size of eSolidListHeader in NFS World.
		/// </summary>
		protected override int ListHeaderSize => 0x90;

		/// <summary>
		/// Where the name of a solid starts in NFS World's eSolid.
		/// </summary>
		protected override int SolidNameOffset => 0xA0;
	}
}
