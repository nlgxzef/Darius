using Nikki.Utils;
using System;
using System.IO;



namespace Nikki.Support.World.Parts.DataTableParts
{
	/// <summary>
	/// An entry of a NFS World data table: a vinyl or logo, the size of its file (CARS\VINYLS\%08X.vyl) and its aspect ratio.
	/// </summary>
	public class DataTableEntry
	{
		/// <summary>
		/// Size of an entry in the table.
		/// </summary>
		public const int Size = 12;

		/// <summary>
		/// Vinyl or logo the entry is for.
		/// </summary>
		public string Key { get; set; } = String.Empty;

		/// <summary>
		/// Size of the vinyl's file, which the game reads whole.
		/// </summary>
		public uint FileSize { get; set; }

		/// <summary>
		/// Aspect ratio of the vinyl, which scales it on the car.
		/// </summary>
		public float AspectRatio { get; set; } = 1f;

		/// <summary>
		/// Creates a copy of the entry.
		/// </summary>
		public DataTableEntry PlainCopy() => new() { Key = this.Key, FileSize = this.FileSize, AspectRatio = this.AspectRatio };

		/// <summary>
		/// Reads the entry with <see cref="BinaryReader"/> provided.
		/// </summary>
		public void Read(BinaryReader br)
		{
			this.Key = br.ReadUInt32().BinString(LookupReturn.EMPTY);
			this.FileSize = br.ReadUInt32();
			this.AspectRatio = br.ReadSingle();
		}

		/// <summary>
		/// Writes the entry with <see cref="BinaryWriter"/> provided.
		/// </summary>
		public void Write(BinaryWriter bw)
		{
			bw.Write(this.Key.BinHash());
			bw.Write(this.FileSize);
			bw.Write(this.AspectRatio);
		}

		/// <summary>
		/// Returns the vinyl or logo of the entry.
		/// </summary>
		public override string ToString() => this.Key;
	}
}
