﻿using System.IO;



namespace Nikki.Support.World.Parts.CarParts
{
	/// <summary>
	/// Represents temporary car part that is used to build <see cref="RealCarPart"/>. NFS World's is 12 bytes: a padding byte,
	/// the index of the model, a padding byte, the offset of the attribute table in WORDs (-1 for none) and the hash of the
	/// part's name.
	/// </summary>
	public class TempPart
	{
		/// <summary>
		/// Size of a part in the parts table.
		/// </summary>
		public const int Size = 12;

		/// <summary>
		/// Padding byte
		/// </summary>
		public byte Padding { get; set; }

		/// <summary>
		/// Index of the model of the car.
		/// </summary>
		public ushort Index { get; set; }

		/// <summary>
		/// Padding byte after the index.
		/// </summary>
		public byte Padding2 { get; set; }

		/// <summary>
		/// Attribute offset of the part, in WORDs; -1 if it has no attributes.
		/// </summary>
		public int AttribOffset { get; set; }

		/// <summary>
		/// Hash of the part's name.
		/// </summary>
		public uint Hash { get; set; }

		/// <summary>
		/// Disassembles array of bytes into <see cref="TempPart"/>.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read with.</param>
		public void Disassemble(BinaryReader br)
		{
			this.Padding = br.ReadByte();
			this.Index = br.ReadUInt16();
			this.Padding2 = br.ReadByte();
			this.AttribOffset = br.ReadInt32();
			this.Hash = br.ReadUInt32();
		}
	}
}
