using Nikki.Reflection.Attributes;
using System;
using System.IO;



namespace Nikki.Support.Shared.Parts.AnimParts
{
	/// <summary>
	/// A scene played when entering or leaving a shop (Underground 2).
	/// </summary>
	public class ShopAnimCandidate : AnimRecord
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
		/// Camera track of the scene.
		/// </summary>
		[AccessModifiable()]
		public byte CameraTrack { get; set; }

		/// <summary>
		/// Flags of the candidate (0x40: enabled).
		/// </summary>
		[AccessModifiable()]
		public byte Flags { get; set; }

		/// <summary>
		/// When the scene plays: 1 entering the shop, 2 leaving it.
		/// </summary>
		[AccessModifiable()]
		public byte ShopDirection { get; set; }

		/// <summary>
		/// Unknown value at 0x07.
		/// </summary>
		[AccessModifiable()]
		public byte Unknown07 { get; set; }

		/// <summary>
		/// Reads the record.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public override void Read(BinaryReader br)
		{
			this.SceneName = ReadScene(br);
			this.CameraTrack = br.ReadByte();
			this.Flags = br.ReadByte();
			this.ShopDirection = br.ReadByte();
			this.Unknown07 = br.ReadByte();
		}

		/// <summary>
		/// Writes the record.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public override void Write(BinaryWriter bw)
		{
			WriteScene(bw, this.SceneName);
			bw.Write(this.CameraTrack);
			bw.Write(this.Flags);
			bw.Write(this.ShopDirection);
			bw.Write(this.Unknown07);
		}

		/// <summary>
		/// Returns the name of the scene.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString() => this.SceneName;
	}
}
