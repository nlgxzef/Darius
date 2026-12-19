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
	/// Writes the tables of a Hot Pursuit 2 file where their chunks were, and every other chunk as it is. A .lzc file
	/// is saved uncompressed, which the game loads too (it decompresses only data that starts with COMP).
	/// </summary>
	internal class DatabaseSaver : IDisposable
	{
		private readonly Options _options = Options.Default;
		private readonly Datamap _db;
		private readonly Logger _logger;
		private int _fonts_written;
		private readonly HashSet<BinBlockID> _tables_written = new HashSet<BinBlockID>();
		private readonly HashSet<TPKBlock> _packs_written = new HashSet<TPKBlock>();
		private readonly HashSet<BinBlockID> _owned_written = new HashSet<BinBlockID>();
		private Dictionary<BinBlockID, ChunkOwner> _changed;

		public DatabaseSaver(Options options, Datamap db)
		{
			this._options = options;
			this._db = db;
			this._logger = new Logger("MainLog.txt", "Nikki.dll : HotPursuit2 DatabaseSaver", true);
		}

		public void Invoke()
		{
			var info = new FileInfo(this._options.File);

			if (!info.Exists)
			{

				SaveBuffer.Write(this._options.File, 0, this.AssembleUnique);
				return;

			}

			info.IsReadOnly = false;
			var comp = this.NeedsDecompression();
			if (!comp && info.Length > (1 << 26)) this.WriteFromStream();
			else this.WriteFromBuffer(comp);
		}

		private bool NeedsDecompression()
		{
			var array = new byte[4];
			using var fs = new FileStream(this._options.File, FileMode.Open, FileAccess.Read);
			fs.Read(array, 0, 4);
			var type = BitConverter.ToInt32(array, 0);
			return Enum.IsDefined(typeof(LZCompressionType), type);
		}

		private void AssembleUnique(BinaryWriter bw)
		{
			foreach (var table in this._db.Managers.OfType<ITableChunk>())
			{

				if (!table.HasData || this._db.ChunkOwners.Any(_ => _.ID == table.ChunkID)) continue;
				bw.GeneratePadding(Alignment.Default);
				table.Write(bw);

			}

			foreach (var owner in this._db.ChunkOwners)
			{
				if (!owner.HasData()) continue;
				if (!owner.PadsItself) bw.GeneratePadding(Alignment.Default);
				owner.Write(bw);
				owner.Saved();
			}

			foreach (var pack in this._db.TPKBlocks) this.WritePack(bw, pack);
			this._db.FontInfos.Assemble(bw);
		}

		private void WriteFromStream()
		{
			// Next to the file being saved, which is in the temporary folder when saving to temporary files
			var filename = $"{this._options.File}.{Guid.NewGuid():N}.savetmp";

			try
			{

				using (var br = new BinaryReader(File.Open(this._options.File, FileMode.Open, FileAccess.Read)))
				using (var bw = new BinaryWriter(new FileStream(filename, FileMode.Create, FileAccess.Write, FileShare.None, SaveBuffer.FileBufferSize)))
				{

					this.Assemble(bw, br);

				}

				File.Move(filename, this._options.File, true);

			}
			finally
			{

				File.Delete(filename);

			}
		}

		private void WriteFromBuffer(bool compressed)
		{
			var buffer = File.ReadAllBytes(this._options.File);
			if (compressed) buffer = Interop.Decompress(buffer);
			using var ms = new MemoryStream(buffer);
			using var br = new BinaryReader(ms);
			SaveBuffer.Write(this._options.File, buffer.Length, bw => this.Assemble(bw, br));
		}

		// A chunk that is still where the file had it keeps the file's own alignment; only one that moved gets new padding
		private void Align(BinaryWriter bw, long offset, BinBlockID id)
		{
			if (bw.BaseStream.Position != offset) bw.GenerateAlignment(offset, id);
		}

		private void Assemble(BinaryWriter bw, BinaryReader br)
		{
			this._changed = this._db.ChunkOwners.Where(_ => _.Changed()).ToDictionary(_ => _.ID);
			var present = new HashSet<BinBlockID>();
			while (br.BaseStream.Position < br.BaseStream.Length)
			{

				var off = br.BaseStream.Position;
				var id = br.ReadEnum<BinBlockID>();
				var size = br.ReadInt32();
				present.Add(id);

				// a manager of the Underground kind that changed is written where its first chunk was, in place of all
				// of them; one that did not change keeps its chunks as they are
				if (this._changed.TryGetValue(id, out var owner))
				{
					if (this._owned_written.Add(id))
					{
						if (!owner.PadsItself) this.Align(bw, off, id);
						owner.Write(bw);
					}

					br.BaseStream.Position += size;
					continue;
				}

				// a texture pack is written where it was, with its animations; one that was removed is left out
				if ((uint)id == TPKBlock.PackID)
				{
					var pack = this._db.TPKBlocks.FirstOrDefault(_ => _.FileOffset == off);
					br.BaseStream.Position += size;
					this.SkipChunk(br, TPKBlock.AnimPackID);
					if (pack != null) this.WritePack(bw, pack);
					continue;
				}

				// fonts are written where the file had fonts
				if (id == BinBlockID.FontInfo)
				{
					this._db.FontInfos.AssembleNext(bw, off, ref this._fonts_written);
					br.BaseStream.Position += size;
					continue;
				}

				// a padding chunk before a pack that moved is made again for its new place
				if (id == BinBlockID.Padding && bw.BaseStream.Position != off && this.NextChunk(br, size) == TPKBlock.PackID)
				{
					br.BaseStream.Position += size;
					continue;
				}

				// tables are written where their first chunk was, so the chunks after it do not move; a table that a
				// manager of the Underground kind owns and that did not change keeps its chunks as they are
				var table = this._db.ChunkOwners.Any(_ => _.ID == id) ? null
					: this._db.Managers.OfType<ITableChunk>().FirstOrDefault(_ => _.ChunkID == id);

				if (table != null)
				{

					if (this._tables_written.Add(id))
					{

						this.Align(bw, off, id);
						table.Write(bw);

					}

					br.BaseStream.Position += size;
					continue;

				}

				this.Align(bw, off, id);
				bw.WriteEnum(id);
				bw.Write(size);
				bw.Write(br.ReadBytes(size));

			}

			// managers whose chunks the file did not have are written at its end
			foreach (var owner in this._db.ChunkOwners)
			{
				if (present.Contains(owner.ID) || !owner.HasData()) continue;
				if (!owner.PadsItself) bw.GeneratePadding(Alignment.Default);
				owner.Write(bw);
			}

			foreach (var owner in this._db.ChunkOwners) owner.Saved();

			// packs that were added are written at its end
			foreach (var pack in this._db.TPKBlocks.Where(_ => _.FileOffset == -1 || !this._packs_written.Contains(_)).ToList())
			{
				this.WritePack(bw, pack);
			}

			// fonts the file had no chunks for are written at its end
			this._db.FontInfos.AssembleRest(bw, ref this._fonts_written);

			// tables a file did not have are written at its end
			foreach (var table in this._db.Managers.OfType<ITableChunk>())
			{

				if (this._tables_written.Contains(table.ChunkID) || !table.HasData) continue;
				if (this._db.ChunkOwners.Any(_ => _.ID == table.ChunkID)) continue;
				bw.GeneratePadding(Alignment.Default);
				table.Write(bw);

			}
		}

		private void WritePack(BinaryWriter bw, TPKBlock pack)
		{
			this._db.TPKBlocks.Write(bw, pack, out var offset);
			pack.FileOffset = offset;
			this._packs_written.Add(pack);
		}

		// Skips the next chunk if it has the ID given
		private void SkipChunk(BinaryReader br, uint id)
		{
			var position = br.BaseStream.Position;
			if (position + 8 > br.BaseStream.Length) return;
			var next = br.ReadUInt32();
			var size = br.ReadInt32();
			br.BaseStream.Position = next == id ? position + 8 + size : position;
		}

		// ID of the chunk after the one whose data starts at the position of the reader
		private uint NextChunk(BinaryReader br, int size)
		{
			var position = br.BaseStream.Position;
			if (position + size + 4 > br.BaseStream.Length) return 0;
			br.BaseStream.Position = position + size;
			var id = br.ReadUInt32();
			br.BaseStream.Position = position;
			return id;
		}

		public void Dispose() => this._logger.Dispose();
	}
}
