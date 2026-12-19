using Nikki.Core;
using Nikki.Reflection.Enum;
using System;
using System.IO;
using System.Linq;



namespace Nikki.Support.HotPursuit2.Framework
{
	/// <summary>
	/// A manager that reads and writes the chunks of one ID, as the managers of NFS Underground do. The saver keeps the
	/// chunks of the file as they are while what the manager would write is what it wrote when the file was read, so
	/// that runtime values the manager writes as 0 do not change an unchanged file.
	/// </summary>
	internal sealed class ChunkOwner
	{
		private readonly Action<BinaryReader, Block> _read;
		private readonly Action<BinaryWriter> _write;
		private byte[] _snapshot = Array.Empty<byte>();

		/// <summary>
		/// ID of the chunks of the manager.
		/// </summary>
		public BinBlockID ID { get; }

		/// <summary>
		/// True if the manager writes its own padding before its chunk.
		/// </summary>
		public bool PadsItself { get; }

		public ChunkOwner(BinBlockID id, Action<BinaryReader, Block> read, Action<BinaryWriter> write, bool padsItself)
		{
			this.ID = id;
			this._read = read;
			this._write = write;
			this.PadsItself = padsItself;
		}

		/// <summary>
		/// Reads the chunks at the offsets of the block, and keeps what the manager would write for them.
		/// </summary>
		public void Read(BinaryReader br, Block block)
		{
			this._read(br, block);
			this._snapshot = this.Assemble();
		}

		/// <summary>
		/// True if what the manager would write differs from what it would have written when the file was read.
		/// </summary>
		public bool Changed() => !this.Assemble().AsSpan().SequenceEqual(this._snapshot);

		/// <summary>
		/// True if the manager writes anything.
		/// </summary>
		public bool HasData() => this.Assemble().Length > 0;

		/// <summary>
		/// Writes the chunk of the manager.
		/// </summary>
		public void Write(BinaryWriter bw) => this._write(bw);

		/// <summary>
		/// Called after the file is saved: what the manager writes now is what the file has.
		/// </summary>
		public void Saved() => this._snapshot = this.Assemble();

		// At the start of a stream, where no padding is written before it
		private byte[] Assemble()
		{
			using var ms = new MemoryStream();
			using var bw = new BinaryWriter(ms);
			this._write(bw);
			return ms.ToArray();
		}
	}
}
