using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Utils;
using System;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.Shared.Parts.AnimParts
{
	/// <summary>
	/// A unit <see cref="AnimScene"/> of an animation directory: an in-game movie (NIS) and the files it loads.
	/// </summary>
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public class AnimScene : SubPart
	{
		/// <summary>
		/// Separator of the file names in <see cref="SceneFiles"/> and <see cref="SharedFiles"/>.
		/// </summary>
		public const char FileSeparator = ';';

		/// <summary>
		/// Name of the scene, such as IntroNis01; the game finds the scene by its hash.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		public string SceneName { get; set; } = String.Empty;

		/// <summary>
		/// Files of the scene, such as NIS\Scene_IntroNis01_BundleB.bun, separated by ';'.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		public string SceneFiles { get; set; } = String.Empty;

		/// <summary>
		/// Files the scene shares with other scenes, separated by ';'.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		public string SharedFiles { get; set; } = String.Empty;

		/// <summary>
		/// Size of the game-specific values that follow the file indices in a scene entry.
		/// </summary>
		[Browsable(false)]
		public virtual int ExtraSize => 0;

		/// <summary>
		/// Reads the game-specific values of the scene entry.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public virtual void ReadExtra(BinaryReader br) { }

		/// <summary>
		/// Writes the game-specific values of the scene entry.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public virtual void WriteExtra(BinaryWriter bw) { }

		/// <summary>
		/// Splits a list of file names separated by ';'.
		/// </summary>
		/// <param name="files">File names separated by ';'.</param>
		/// <returns>The file names, without empty ones.</returns>
		public static string[] SplitFiles(string files) =>
			(files ?? String.Empty).Split(FileSeparator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = (AnimScene)Activator.CreateInstance(this.GetType());
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Returns the name of the scene.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString() => String.IsNullOrEmpty(this.SceneName) ? "AnimScene" : this.SceneName;
	}
}
