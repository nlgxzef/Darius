using Nikki.Reflection.Attributes;
using System;
using System.IO;



namespace Nikki.Support.Shared.Parts.AnimParts
{
	/// <summary>
	/// A scene the game can play at the start of an online race (COnlineRaceStartAnimCandidate).
	/// </summary>
	public class OnlineRaceStartAnimCandidate : AnimRecord
	{
		/// <summary>
		/// Size of the record in the data.
		/// </summary>
		public override int Size => 20;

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
		/// Camera track of car 1.
		/// </summary>
		[AccessModifiable()]
		public byte CameraTrackCar1 { get; set; }

		/// <summary>
		/// Camera track of car 2.
		/// </summary>
		[AccessModifiable()]
		public byte CameraTrackCar2 { get; set; }

		/// <summary>
		/// Camera track of car 3.
		/// </summary>
		[AccessModifiable()]
		public byte CameraTrackCar3 { get; set; }

		/// <summary>
		/// Camera track of car 4.
		/// </summary>
		[AccessModifiable()]
		public byte CameraTrackCar4 { get; set; }

		/// <summary>
		/// Camera track of car 5.
		/// </summary>
		[AccessModifiable()]
		public byte CameraTrackCar5 { get; set; }

		/// <summary>
		/// Camera track of car 6.
		/// </summary>
		[AccessModifiable()]
		public byte CameraTrackCar6 { get; set; }

		/// <summary>
		/// Camera track of car 7.
		/// </summary>
		[AccessModifiable()]
		public byte CameraTrackCar7 { get; set; }

		/// <summary>
		/// Camera track of car 8.
		/// </summary>
		[AccessModifiable()]
		public byte CameraTrackCar8 { get; set; }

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
			this.CameraTrackCar1 = br.ReadByte();
			this.CameraTrackCar2 = br.ReadByte();
			this.CameraTrackCar3 = br.ReadByte();
			this.CameraTrackCar4 = br.ReadByte();
			this.CameraTrackCar5 = br.ReadByte();
			this.CameraTrackCar6 = br.ReadByte();
			this.CameraTrackCar7 = br.ReadByte();
			this.CameraTrackCar8 = br.ReadByte();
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
			bw.Write(this.CameraTrackCar1);
			bw.Write(this.CameraTrackCar2);
			bw.Write(this.CameraTrackCar3);
			bw.Write(this.CameraTrackCar4);
			bw.Write(this.CameraTrackCar5);
			bw.Write(this.CameraTrackCar6);
			bw.Write(this.CameraTrackCar7);
			bw.Write(this.CameraTrackCar8);
		}

		/// <summary>
		/// Returns the name of the scene.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString() => this.SceneName;
	}
}
