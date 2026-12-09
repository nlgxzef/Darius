using Nikki.Reflection.Attributes;
using System;
using System.IO;



namespace Nikki.Support.Shared.Parts.AnimParts
{
	/// <summary>
	/// A scene and the special car list it uses (Most Wanted).
	/// </summary>
	public class SpecialCarListAnim : AnimRecord
	{
		/// <summary>
		/// Size of the record in the data.
		/// </summary>
		public override int Size => 8;

		/// <summary>
		/// Name of the scene.
		/// </summary>
		[AccessModifiable()]
		public string SceneName { get; set; } = String.Empty;

		/// <summary>
		/// Special car list of the scene.
		/// </summary>
		[AccessModifiable()]
		public uint SpecialCarList { get; set; }

		/// <summary>
		/// Reads the record.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public override void Read(BinaryReader br)
		{
			this.SceneName = ReadScene(br);
			this.SpecialCarList = br.ReadUInt32();
		}

		/// <summary>
		/// Writes the record.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public override void Write(BinaryWriter bw)
		{
			WriteScene(bw, this.SceneName);
			bw.Write(this.SpecialCarList);
		}

		/// <summary>
		/// Returns the name of the scene.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString() => this.SceneName;
	}
}
