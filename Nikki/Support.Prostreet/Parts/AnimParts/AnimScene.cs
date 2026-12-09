using Nikki.Reflection.Attributes;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.Prostreet.Parts.AnimParts
{
	/// <summary>
	/// A unit <see cref="AnimScene"/> of the ProStreet animation directory.
	/// </summary>
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public class AnimScene : Shared.Parts.AnimParts.AnimScene
	{
		/// <summary>
		/// Type of the scene.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		public byte AnimType { get; set; }

		/// <summary>
		/// Flags of the scene.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		public byte SceneFlags { get; set; }

		/// <summary>
		/// ICE camera context of the scene.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		public short ICEContext { get; set; }

		/// <summary>
		/// Size of the game-specific values that follow the file indices in a scene entry.
		/// </summary>
		[Browsable(false)]
		public override int ExtraSize => 4;

		/// <summary>
		/// Reads the game-specific values of the scene entry.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public override void ReadExtra(BinaryReader br)
		{
			this.AnimType = br.ReadByte();
			this.SceneFlags = br.ReadByte();
			this.ICEContext = br.ReadInt16();
		}

		/// <summary>
		/// Writes the game-specific values of the scene entry.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public override void WriteExtra(BinaryWriter bw)
		{
			bw.Write(this.AnimType);
			bw.Write(this.SceneFlags);
			bw.Write(this.ICEContext);
		}
	}
}
