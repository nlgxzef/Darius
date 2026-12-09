using Nikki.Reflection.Attributes;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.Carbon.Parts.AnimParts
{
	/// <summary>
	/// A unit <see cref="AnimScene"/> of the Carbon animation directory.
	/// </summary>
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public class AnimScene : Shared.Parts.AnimParts.AnimScene
	{
		/// <summary>
		/// Type of the scene, such as 2 for arrests and 5 for picture-in-picture scenes.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		public uint AnimType { get; set; }

		/// <summary>
		/// Size of the game-specific values that follow the file indices in a scene entry.
		/// </summary>
		[Browsable(false)]
		public override int ExtraSize => 4;

		/// <summary>
		/// Reads the game-specific values of the scene entry.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public override void ReadExtra(BinaryReader br) => this.AnimType = br.ReadUInt32();

		/// <summary>
		/// Writes the game-specific values of the scene entry.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public override void WriteExtra(BinaryWriter bw) => bw.Write(this.AnimType);
	}
}
