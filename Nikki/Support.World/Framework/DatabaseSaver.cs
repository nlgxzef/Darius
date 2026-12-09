using CoreExtensions.IO;
using CoreExtensions.Management;
using Nikki.Core;
using Nikki.Reflection.Enum;
using Nikki.Utils;
using System;
using System.IO;



namespace Nikki.Support.World.Framework
{
	/// <summary>
	/// Writes NFS World's GlobalC, GlobalB, texture files, vinyls and language files (deciphered, see <see cref="WorldCipher"/>). The blocks Nikki reads are written anew where they were; every other block is
	/// copied as it is, so nothing Nikki does not read yet is lost. Each block keeps its place within 16 bytes (see <see cref="WorldPadding"/>),
	/// and a file compressed in place is written back compressed in place.
	/// </summary>
	internal class DatabaseSaver : IDisposable
	{
		private readonly Options _options = Options.Default;
		private readonly Datamap _db;
		private readonly Logger _logger;

		public DatabaseSaver(Options options, Datamap db)
		{
			this._options = options;
			this._db = db;
			this._logger = new Logger("MainLog.txt", "Nikki.dll : World DatabaseSaver", true);
		}

		public string Invoke()
		{
			var info = new FileInfo(this._options.File);

			if (!info.Exists)
			{

				this.WriteUnique();

			}
			else
			{

				info.IsReadOnly = false;
				this.WriteFromBuffer();

			}

			return null;
		}

		private void WriteUnique()
		{
			SaveBuffer.Write(this._options.File, 0, this.AssembleUnique);
		}

		private void AssembleUnique(BinaryWriter bw)
		{
			this._db.CarTypeInfos.Assemble(bw);
			this._db.Collisions.Assemble(bw);
			this._db.SlotTypes.Assemble(bw);
			this._db.DBModelParts.Assemble(bw);
			this._db.PresetRides.Assemble(bw);
			this._db.PresetSkins.Assemble(bw);
			this._db.DataTables.Assemble(bw);
			this._db.Materials.Assemble(bw);
			this._db.SunInfos.Assemble(bw);
			this._db.Tracks.Assemble(bw);
			this._db.TPKBlocks.Assemble(bw);
			this._db.STRBlocks.Assemble(bw);
			this._db.Vinyls.Assemble(bw);
			this._db.EventSequence.Assemble(bw);
		}

		private void WriteFromBuffer()
		{
			var buffer = File.ReadAllBytes(this._options.File);
			var inPlace = Interop.IsInPlace(buffer);
			var enciphered = !inPlace && WorldCipher.IsEnciphered(buffer);

			if (inPlace) buffer = Interop.DecompressInPlace(buffer);
			else if (enciphered) WorldCipher.Decipher(buffer);
			else buffer = Interop.Decompress(buffer);

			using var ms = new MemoryStream(buffer);
			using var br = new BinaryReader(ms);

			if (inPlace)
			{

				var data = SaveBuffer.Assemble(buffer.Length, bw => this.Assemble(bw, br));
				var packed = Interop.CompressInPlace(data);
				using var fs = new FileStream(this._options.File, FileMode.Create, FileAccess.Write, FileShare.None, 1 << 16);
				fs.Write(packed, 0, packed.Length);

			}
			else if (enciphered)
			{

				// the language files are written back deciphered, which the game loads as they are while their
				// text block is named GLOBAL; else it deciphers them, so they are enciphered
				var data = SaveBuffer.Assemble(buffer.Length, bw => this.Assemble(bw, br));
				if (!WorldCipher.LoadsPlain(data)) WorldCipher.Encipher(data);
				using var fs = new FileStream(this._options.File, FileMode.Create, FileAccess.Write, FileShare.None, 1 << 16);
				fs.Write(data, 0, data.Length);

			}
			else
			{

				SaveBuffer.Write(this._options.File, buffer.Length, bw => this.Assemble(bw, br));

			}
		}

		// the blocks Nikki writes take the place they had in the file, so an unchanged GlobalC is saved as it was
		private void Assemble(BinaryWriter bw, BinaryReader br)
		{
			this.WriteBlockOffsets(bw, br);
			if (!this._wroteCarTypeInfos) this._db.CarTypeInfos.Assemble(bw);
			if (!this._wroteCollisions) this._db.Collisions.Assemble(bw);
			if (!this._wroteAnimHookup) this._db.SlotTypes.AssembleAnimHookup(bw, bw.BaseStream.Position);
			if (!this._wroteSlotTypes) this._db.SlotTypes.AssembleSlotTypes(bw, bw.BaseStream.Position);
			if (!this._wrotePartIndex) this._db.DBModelParts.AssemblePartIndex(bw);
			if (!this._wroteParts) this._db.DBModelParts.AssemblePack(bw, 8);
			if (!this._wrotePresetRides) this._db.PresetRides.Assemble(bw, bw.BaseStream.Position);
			if (!this._wrotePresetSkins) this._db.PresetSkins.Assemble(bw, bw.BaseStream.Position);

			// tables added since, after the ones the file had
			for (; this._tablesWritten < this._db.DataTables.Count; ++this._tablesWritten)
			{

				this._db.DataTables.AssembleTable(bw, this._tablesWritten, bw.BaseStream.Position);

			}

			// materials added since, after the ones the file had
			for (; this._materialsWritten < this._db.Materials.Count; ++this._materialsWritten)
			{

				this._db.Materials.AssembleMaterial(bw, this._materialsWritten, bw.BaseStream.Position);

			}

			if (!this._wroteSunInfos) this._db.SunInfos.Assemble(bw);
			if (!this._wroteTracks) this._db.Tracks.Assemble(bw);
			if (!this._wroteEventSequences) this._db.EventSequence.AssembleBlock(bw, 0);

			// string blocks added since, after the ones the file had
			for (; this._strsWritten < this._db.STRBlocks.Count; ++this._strsWritten)
			{

				this._db.STRBlocks.AssembleSTR(bw, this._strsWritten, bw.BaseStream.Position);

			}

			// vinyls added since, after the ones the file had, each at 16 bytes
			for (; this._vinylsWritten < this._db.Vinyls.Count; ++this._vinylsWritten)
			{

				this._db.Vinyls.AssembleVinyl(bw, this._vinylsWritten, 0);

			}

			// texture packs added since, after the ones the file had, each at 0x80
			for (; this._tpksWritten < this._db.TPKBlocks.Count; ++this._tpksWritten)
			{

				this._db.TPKBlocks.AssembleTPK(bw, this._tpksWritten, -1, 0);

			}
		}

		private bool _wroteCarTypeInfos;
		private bool _wroteCollisions;
		private bool _wroteAnimHookup;
		private bool _wroteSlotTypes;
		private bool _wrotePartIndex;
		private bool _wroteParts;
		private bool _wrotePresetRides;
		private bool _wrotePresetSkins;
		private int _tablesWritten;
		private int _materialsWritten;
		private bool _wroteSunInfos;
		private bool _wroteTracks;
		private bool _wroteEventSequences;
		private int _tpksWritten;
		private int _strsWritten;
		private int _vinylsWritten;
		private long _pendingPages = -1;

		private void WriteBlockOffsets(BinaryWriter bw, BinaryReader br)
		{
			while (br.BaseStream.Position < br.BaseStream.Length)
			{

				var off = br.BaseStream.Position;
				var id = br.ReadEnum<BinBlockID>();
				var size = br.ReadInt32();
				var next = BinBlockID.Padding;

				if (br.BaseStream.Position + 4 < br.BaseStream.Length)
				{

					next = br.ReadEnum<BinBlockID>();
					br.BaseStream.Position -= 4;

				}
				else next = 0;

				switch (id)
				{
					case BinBlockID.Padding:
						// the padding between texture pages and their pack is made anew when the pack is written
						if (this._pendingPages >= 0 && next != BinBlockID.Nikki) { br.BaseStream.Position += size; break; }
						if (next != BinBlockID.Nikki) goto default;
						else goto case BinBlockID.Nikki;

					case BinBlockID.Nikki:
						br.BaseStream.Position += size;
						break;

					case BinBlockID.CarTypeInfos:
						if (!this._wroteCarTypeInfos) this._db.CarTypeInfos.Assemble(bw);
						this._wroteCarTypeInfos = true;
						br.BaseStream.Position += size;
						break;

					case BinBlockID.DBCarBounds:
						if (!this._wroteCollisions) this._db.Collisions.Assemble(bw);
						this._wroteCollisions = true;
						br.BaseStream.Position += size;
						break;

					case BinBlockID.CarInfoAnimHookup:
						if (!this._wroteAnimHookup) this._db.SlotTypes.AssembleAnimHookup(bw, off);
						this._wroteAnimHookup = true;
						br.BaseStream.Position += size;
						break;

					case BinBlockID.SlotTypes:
						if (!this._wroteSlotTypes) this._db.SlotTypes.AssembleSlotTypes(bw, off);
						this._wroteSlotTypes = true;
						br.BaseStream.Position += size;
						break;

					case (BinBlockID)DBModelPartManager.PartIndexID:
						if (!this._wrotePartIndex) this._db.DBModelParts.AssemblePartIndex(bw);
						this._wrotePartIndex = true;
						br.BaseStream.Position += size;
						break;

					case BinBlockID.DBCarParts:
						if (!this._wroteParts) this._db.DBModelParts.AssemblePack(bw, off);
						this._wroteParts = true;
						br.BaseStream.Position += size;
						break;

					case BinBlockID.PresetRides:
						if (!this._wrotePresetRides) this._db.PresetRides.Assemble(bw, off);
						this._wrotePresetRides = true;
						br.BaseStream.Position += size;
						break;

					case BinBlockID.PresetSkins:
						if (!this._wrotePresetSkins) this._db.PresetSkins.Assemble(bw, off);
						this._wrotePresetSkins = true;
						br.BaseStream.Position += size;
						break;

					// each table the file had takes the place of one of its blocks, in order; removed ones leave theirs out
					case BinBlockID.DataTable:
						this._db.DataTables.AssembleTable(bw, this._tablesWritten++, off);
						br.BaseStream.Position += size;
						break;

					// each material the file had takes the place of one of its blocks, in order; removed ones leave theirs out
					case BinBlockID.Materials:
						this._db.Materials.AssembleMaterial(bw, this._materialsWritten++, off);
						br.BaseStream.Position += size;
						break;

					case BinBlockID.SunInfos:
						if (!this._wroteSunInfos) this._db.SunInfos.Assemble(bw, off);
						this._wroteSunInfos = true;
						br.BaseStream.Position += size;
						break;

					case BinBlockID.Tracks:
						if (!this._wroteTracks) this._db.Tracks.Assemble(bw, off);
						this._wroteTracks = true;
						br.BaseStream.Position += size;
						break;

					// each string block the file had takes the place of one of its blocks, in order
					case BinBlockID.STRBlocks:
						this._db.STRBlocks.AssembleSTR(bw, this._strsWritten++, off);
						br.BaseStream.Position += size;
						break;

					// all sequences are written in the place of the first block of them
					case BinBlockID.EventSequence:
						if (!this._wroteEventSequences) this._db.EventSequence.AssembleBlock(bw, off);
						this._wroteEventSequences = true;
						br.BaseStream.Position += size;
						break;

					// each vinyl the file had takes the place of one of its blocks, in order; removed ones leave theirs out
					case BinBlockID.VinylSystem:
						this._db.Vinyls.AssembleVinyl(bw, this._vinylsWritten++, off);
						br.BaseStream.Position += size;
						break;

					// the pages of a texture pack are written with the pack after them
					case BinBlockID.EmitterTexturePage:
						this._pendingPages = off;
						br.BaseStream.Position += size;
						break;

					// each pack the file had takes the place of one of its packs, in order; removed ones leave theirs out
					case BinBlockID.TPKBlocks:
						this._db.TPKBlocks.AssembleTPK(bw, this._tpksWritten++, this._pendingPages, off);
						this._pendingPages = -1;
						br.BaseStream.Position += size;
						break;

					default:
						if (id != BinBlockID.Padding) bw.AlignTo(off);
						bw.WriteEnum(id);
						bw.Write(size);
						bw.Write(br.ReadBytes(size));
						break;

				}

			}
		}

		public void Dispose() => this._logger.Dispose();
	}
}
