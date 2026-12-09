using Nikki.Reflection.Attributes;
using System;
using System.IO;



namespace Nikki.Support.Shared.Parts.AnimParts
{
	/// <summary>
	/// A scene the game can play at the end of a race (CRaceEndAnimCandidate).
	/// </summary>
	public class RaceEndAnimCandidate : AnimRecord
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
		/// Flags of the candidate.
		/// </summary>
		[AccessModifiable()]
		public byte Flags { get; set; }

		/// <summary>
		/// Number of the winner's car in the scene.
		/// </summary>
		[AccessModifiable()]
		public byte WinnerCarNumber { get; set; }

		/// <summary>
		/// Number of the loser's car in the scene.
		/// </summary>
		[AccessModifiable()]
		public byte LoserCarNumber { get; set; }

		/// <summary>
		/// Reads the record.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public override void Read(BinaryReader br)
		{
			this.SceneName = ReadScene(br);
			this.CameraTrack = br.ReadByte();
			this.Flags = br.ReadByte();
			this.WinnerCarNumber = br.ReadByte();
			this.LoserCarNumber = br.ReadByte();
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
			bw.Write(this.WinnerCarNumber);
			bw.Write(this.LoserCarNumber);
		}

		/// <summary>
		/// Returns the name of the scene.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString() => this.SceneName;
	}
}
