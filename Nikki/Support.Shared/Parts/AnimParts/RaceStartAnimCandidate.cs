using Nikki.Reflection.Attributes;
using System;
using System.IO;



namespace Nikki.Support.Shared.Parts.AnimParts
{
	/// <summary>
	/// A scene the game can play at the start of a race (CRaceStartAnimCandidate).
	/// </summary>
	public class RaceStartAnimCandidate : AnimRecord
	{
		/// <summary>
		/// Size of the record in the data.
		/// </summary>
		public override int Size => 12;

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
		/// Minimum number of cars in the race.
		/// </summary>
		[AccessModifiable()]
		public byte MinimumNumberOfCars { get; set; }

		/// <summary>
		/// Maximum number of cars in the race.
		/// </summary>
		[AccessModifiable()]
		public byte MaximumNumberOfCars { get; set; }

		/// <summary>
		/// Car configuration of the scene.
		/// </summary>
		[AccessModifiable()]
		public byte CarConfig { get; set; }

		/// <summary>
		/// Reads the record.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public override void Read(BinaryReader br)
		{
			this.SceneName = ReadScene(br);
			this.CameraTrack = br.ReadByte();
			this.Flags = br.ReadByte();
			this.MinimumNumberOfCars = br.ReadByte();
			this.MaximumNumberOfCars = br.ReadByte();
			this.CarConfig = br.ReadByte();
			br.BaseStream.Position += 3;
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
			bw.Write(this.MinimumNumberOfCars);
			bw.Write(this.MaximumNumberOfCars);
			bw.Write(this.CarConfig);
			bw.Write((byte)0);
			bw.Write((short)0);
		}

		/// <summary>
		/// Returns the name of the scene.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString() => this.SceneName;
	}
}
