using Nikki.Reflection.Attributes;
using System;
using System.IO;



namespace Nikki.Support.Shared.Parts.AnimParts
{
	/// <summary>
	/// A fly-by scene (Underground 2).
	/// </summary>
	public class FlyByAnimCandidate : AnimRecord
	{
		/// <summary>
		/// Size of the record in the data.
		/// </summary>
		public override int Size => 16;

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
		/// Context the game compares with the fly-by it asks for.
		/// </summary>
		[AccessModifiable()]
		public ushort Context { get; set; }

		/// <summary>
		/// Unknown value at 0x08.
		/// </summary>
		[AccessModifiable()]
		public uint Unknown08 { get; set; }

		/// <summary>
		/// Unknown value at 0x0C.
		/// </summary>
		[AccessModifiable()]
		public uint Unknown0C { get; set; }

		/// <summary>
		/// Reads the record.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public override void Read(BinaryReader br)
		{
			this.SceneName = ReadScene(br);
			this.CameraTrack = br.ReadByte();
			this.Flags = br.ReadByte();
			this.Context = br.ReadUInt16();
			this.Unknown08 = br.ReadUInt32();
			this.Unknown0C = br.ReadUInt32();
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
			bw.Write(this.Context);
			bw.Write(this.Unknown08);
			bw.Write(this.Unknown0C);
		}

		/// <summary>
		/// Returns the name of the scene.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString() => this.SceneName;
	}
}
