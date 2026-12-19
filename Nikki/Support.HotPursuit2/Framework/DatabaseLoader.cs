using CoreExtensions.IO;
using CoreExtensions.Management;
using Nikki.Core;
using Nikki.Reflection.Enum;
using Nikki.Support.HotPursuit2.Class;
using Nikki.Support.Shared.Framework;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;



namespace Nikki.Support.HotPursuit2.Framework
{
	/// <summary>
	/// Reads the tables of a Hot Pursuit 2 file. The chunks of the PS2 version are little-endian, as on PC. A .lzc
	/// file is decompressed (COMP) first.
	/// </summary>
	internal class DatabaseLoader : IDisposable
	{
		private readonly Options _options = Options.Default;
		private readonly Datamap _db;
		private readonly Logger _logger;
		private readonly Dictionary<BinBlockID, Block> _tables = new Dictionary<BinBlockID, Block>();
		private readonly Block _packs = new Block(BinBlockID.Padding);
		private readonly Block _fonts = new Block(BinBlockID.FontInfo);
		private readonly Dictionary<BinBlockID, Block> _owned = new Dictionary<BinBlockID, Block>();

		public DatabaseLoader(Options options, Datamap db)
		{
			this._options = options;
			this._db = db;
			this._logger = new Logger("MainLog.txt", "Nikki.dll : HotPursuit2 DatabaseLoader", true);
		}

		public void Invoke()
		{
			var info = new FileInfo(this._options.File);
			if (!info.Exists) return;

			var comp = this.NeedsDecompression();
			if (!comp && info.Length > (1 << 26)) this.ReadFromStream();
			else this.ReadFromBuffer(comp);
		}

		private bool NeedsDecompression()
		{
			var array = new byte[4];
			using var fs = new FileStream(this._options.File, FileMode.Open, FileAccess.Read);
			fs.Read(array, 0, 4);
			var type = BitConverter.ToInt32(array, 0);
			return Enum.IsDefined(typeof(LZCompressionType), type);
		}

		private void ReadFromStream()
		{
			using var br = new BinaryReader(File.Open(this._options.File, FileMode.Open, FileAccess.Read));
			this.Disassemble(br);
		}

		private void ReadFromBuffer(bool compressed)
		{
			var buffer = File.ReadAllBytes(this._options.File);
			if (compressed) buffer = Interop.Decompress(buffer);
			using var ms = new MemoryStream(buffer);
			using var br = new BinaryReader(ms);
			this.Disassemble(br);
		}

		public void Disassemble(BinaryReader br)
		{
			foreach (var table in this._db.Managers.OfType<ITableChunk>()) this._tables[table.ChunkID] = new Block(table.ChunkID);
			foreach (var owner in this._db.ChunkOwners) this._owned[owner.ID] = new Block(owner.ID);
			foreach (var owner in this._db.ChunkOwners) this._tables.Remove(owner.ID);
			this.ReadBlockOffsets(br);
			foreach (var owner in this._db.ChunkOwners) owner.Read(br, this._owned[owner.ID]);
			foreach (var table in this._db.Managers.OfType<ITableChunk>())
			{
				if (this._tables.TryGetValue(table.ChunkID, out var block)) table.Read(br, block);
			}
			this._db.TPKBlocks.Disassemble(br, this._packs);
			this._db.FontInfos.Disassemble(br, this._fonts); // after the textures, whose names the fonts have
		}

		private void ReadBlockOffsets(BinaryReader br)
		{
			while (br.BaseStream.Position < br.BaseStream.Length)
			{

				var off = br.BaseStream.Position;
				var id = br.ReadEnum<BinBlockID>();
				var size = br.ReadInt32();

				if (size < 0 || br.BaseStream.Position + size > br.BaseStream.Length)
				{

					throw new InvalidDataException($"The chunk 0x{(uint)id:X8} at 0x{off:X} goes past the end of the file");

				}

				if (this._tables.TryGetValue(id, out var table)) table.Offsets.Add(off);
				else if ((uint)id == TPKBlock.PackID) this._packs.Offsets.Add(off);
				else if (id == BinBlockID.FontInfo) this._fonts.Offsets.Add(off);
				else if (this._owned.TryGetValue(id, out var owned)) owned.Offsets.Add(off);
				br.BaseStream.Position += size;

			}
		}

		public void Dispose() => this._logger.Dispose();
	}
}
