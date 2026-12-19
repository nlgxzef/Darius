using CoreExtensions.IO;
using CoreExtensions.Management;
using Nikki.Core;
using Nikki.Reflection.Enum;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.IO;



namespace Nikki.Support.World.Framework
{
	/// <summary>
	/// Reads NFS World's GlobalC (the car types, the collisions, the car parts, the presets, the data tables, the slot types
	/// with their overrides and the slots' animations) and GlobalB (the materials, the suns, the tracks, the event sequences and the texture packs with their pages), as well as the texture files, the vinyls (CARS\VINYLS\*.vyl) and the language files, which are enciphered (see
	/// <see cref="WorldCipher"/>). The saver copies
	/// the other blocks as they are.
	/// </summary>
	internal class DatabaseLoader : IDisposable
	{
		private readonly Options _options = Options.Default;
		private readonly Datamap _db;
		private readonly Logger _logger;

		#if DEBUG
		private Dictionary<uint, List<long>> _offsets = new Dictionary<uint, List<long>>();
		#endif

		private Block caranimations;
		private Block cartypeinfos;
		private Block collisions;
		private Block dbmodelparts;
		private Block presetrides;
		private Block presetskins;
		private Block datatables;
		private Block slottypes;
		private Block materials;
		private Block suninfos;
		private Block tracks;
		private Block tpkblocks;
		private Block strblocks;
		private Block histograms;
		private Block vinyls;
		private Block eventsequences;
		private Block volumemaps;
		private Block solidblocks;

		public DatabaseLoader(Options options, Datamap db)
		{
			this._options = options;
			this._db = db;
			this._logger = new Logger("MainLog.txt", "Nikki.dll : World DatabaseLoader", true);
			this.cartypeinfos = new Block(BinBlockID.CarTypeInfos);
			this.collisions = new Block(BinBlockID.DBCarBounds);
			this.dbmodelparts = new Block(BinBlockID.DBCarParts);
			this.presetrides = new Block(BinBlockID.PresetRides);
			this.presetskins = new Block(BinBlockID.PresetSkins);
			this.datatables = new Block(BinBlockID.DataTable);
			this.slottypes = new Block(BinBlockID.SlotTypes);
			this.caranimations = new Block(BinBlockID.CarInfoAnimHookup);
			this.materials = new Block(BinBlockID.Materials);
			this.suninfos = new Block(BinBlockID.SunInfos);
			this.tracks = new Block(BinBlockID.Tracks);
			this.tpkblocks = new Block(BinBlockID.TPKBlocks);
			this.strblocks = new Block(BinBlockID.STRBlocks);
			this.histograms = new Block(BinBlockID.LangFont);
			this.vinyls = new Block(BinBlockID.VinylSystem);
			this.eventsequences = new Block(BinBlockID.EventSequence);
			this.volumemaps = new Block(BinBlockID.DDSTexture);
			this.solidblocks = new Block(BinBlockID.GeometryPack);
		}

		public void Invoke()
		{
			var info = new FileInfo(this._options.File);
			if (!info.Exists) return;

			var comp = this.NeedsDecompression();
			if (!comp && info.Length > (1 << 26) && !this.IsEnciphered()) this.ReadFromStream();
			else this.ReadFromBuffer(comp);

			#if DEBUG
			foreach (var pair in this._offsets)
			{

				this._logger.WriteLine($"File: {this._options.File}");
				this._logger.Write($"0x{pair.Key:X8} | ");

				foreach (var off in pair.Value)
				{

					this._logger.Write($" ---> 0x{off:X8}");

				}

				this._logger.WriteLine(String.Empty);

			}
			#endif
		}

		// GlobalC is compressed in place (0x66113388); the block formats are read as in the other games
		private bool NeedsDecompression()
		{
			var array = new byte[4];
			using var fs = new FileStream(this._options.File, FileMode.Open, FileAccess.Read);
			fs.Read(array, 0, 4);
			var type = BitConverter.ToUInt32(array, 0);
			return type == Footman.InPlace.FileMagic || Enum.IsDefined(typeof(LZCompressionType), (int)type);
		}

		// the language files are enciphered
		private bool IsEnciphered()
		{
			var array = new byte[8];
			using var fs = new FileStream(this._options.File, FileMode.Open, FileAccess.Read);
			return fs.Read(array, 0, 8) == 8 && WorldCipher.IsEnciphered(array);
		}

		private void ReadFromStream()
		{
			using var br = new EndiannessAwareBinaryReader(File.Open(this._options.File, FileMode.Open, FileAccess.Read));
			this.Disassemble(br);
		}

		private void ReadFromBuffer(bool compressed)
		{
			var buffer = File.ReadAllBytes(this._options.File);

			if (compressed)
			{

				buffer = Interop.IsInPlace(buffer) ? Interop.DecompressInPlace(buffer) : Interop.Decompress(buffer);

			}
			else if (WorldCipher.IsEnciphered(buffer))
			{

				WorldCipher.Decipher(buffer);

			}

			using var ms = new MemoryStream(buffer);
			using var br = new EndiannessAwareBinaryReader(ms);
			this.Disassemble(br);
		}

		private void Disassemble(BinaryReader br)
		{
			this.ReadBlockOffsets(br);

			this._db.CarTypeInfos.Disassemble(br, this.cartypeinfos);
			this._db.Collisions.Disassemble(br, this.collisions);
			this._db.DBModelParts.Disassemble(br, this.dbmodelparts);
			this._db.PresetRides.Disassemble(br, this.presetrides);
			this._db.PresetSkins.Disassemble(br, this.presetskins);
			this._db.DataTables.Disassemble(br, this.datatables);
			this._db.SlotTypes.Disassemble(br, this.slottypes);
			this._db.SlotOverrides.Disassemble(br, this.slottypes);
			this.ProcessCarAnimations(br);
			this._db.Materials.Disassemble(br, this.materials);
			this._db.SunInfos.Disassemble(br, this.suninfos);
			this._db.Tracks.Disassemble(br, this.tracks);
			this._db.TPKBlocks.Disassemble(br, this.tpkblocks);
			this._db.LoadCharset(br, this._options, this.histograms);
			this._db.STRBlocks.Disassemble(br, this.strblocks);
			this._db.Vinyls.Disassemble(br, this.vinyls);
			this._db.EventSequence.Disassemble(br, this.eventsequences);
			this._db.VolumeMaps?.Disassemble(br, this.volumemaps);
			this._db.SolidBlocks?.Disassemble(br, this.solidblocks);
		}

		private void ReadBlockOffsets(BinaryReader br)
		{
			while (br.BaseStream.Position < br.BaseStream.Length)
			{

				var off = br.BaseStream.Position;
				var id = br.ReadEnum<BinBlockID>();
				var size = br.ReadInt32();

				#if DEBUG
				if (!Enum.IsDefined(typeof(BinBlockID), (uint)id))
				{

					Console.WriteLine("Located unknown data block. Please send MainLog file to the developer!!!");

					if (this._offsets.TryGetValue((uint)id, out var list))
					{

						list.Add(off);

					}
					else
					{

						list = new List<long>() { off };
						this._offsets[(uint)id] = list;

					}

				}
				#endif

				switch (this._db.IsUnhandled(id) ? Nikki.Reflection.Abstract.FileBase.UnhandledChunk : id) // chunks of experimental managers left out are kept as they are
				{
					case BinBlockID.CarTypeInfos:
						this.cartypeinfos.Offsets.Add(off);
						goto default;

					case BinBlockID.DBCarBounds:
						this.collisions.Offsets.Add(off);
						goto default;

					case BinBlockID.SlotTypes:
						this.slottypes.Offsets.Add(off);
						goto default;

					case BinBlockID.DBCarParts:
						this.dbmodelparts.Offsets.Add(off);
						goto default;

					case BinBlockID.PresetRides:
						this.presetrides.Offsets.Add(off);
						goto default;

					case BinBlockID.PresetSkins:
						this.presetskins.Offsets.Add(off);
						goto default;

					case BinBlockID.DataTable:
						this.datatables.Offsets.Add(off);
						goto default;

					case BinBlockID.CarInfoAnimHookup:
						this.caranimations.Offsets.Add(off);
						goto default;

					case BinBlockID.Materials:
						this.materials.Offsets.Add(off);
						goto default;

					case BinBlockID.SunInfos:
						this.suninfos.Offsets.Add(off);
						goto default;

					case BinBlockID.Tracks:
						this.tracks.Offsets.Add(off);
						goto default;

					case BinBlockID.STRBlocks:
						this.strblocks.Offsets.Add(off);
						goto default;

					case BinBlockID.LangFont:
						this.histograms.Offsets.Add(off);
						goto default;

					case BinBlockID.VinylSystem:
						this.vinyls.Offsets.Add(off);
						goto default;

					case BinBlockID.DDSTexture:
						this.volumemaps.Offsets.Add(off);
						goto default;

					case BinBlockID.EventSequence:
						this.eventsequences.Offsets.Add(off);
						goto default;

					case BinBlockID.TPKBlocks:
					case BinBlockID.EmitterTexturePage:
						this.tpkblocks.Offsets.Add(off);
						goto default;

					case BinBlockID.GeometryPack:
						this.solidblocks.Offsets.Add(off);
						goto default;

					default:
						br.BaseStream.Position += size;
						break;

				}

			}
		}

		// the animation of each slot, one byte per slot type in their order
		private void ProcessCarAnimations(BinaryReader br)
		{
			var manager = this._db.SlotTypes;
			if (manager == null) return;

			for (int loop = 0; loop < this.caranimations.Offsets.Count; ++loop)
			{

				br.BaseStream.Position = this.caranimations.Offsets[loop] + 4;
				var size = br.ReadInt32();

				if (size < manager.Count)
				{

					throw new InvalidDataException("CarAnimHookup block has invalid or corrupted data");

				}

				for (int i = 0; i < manager.Count; ++i)
				{

					manager[i].PrimaryAnimation = br.ReadEnum<Shared.Class.SlotType.CarAnimLocation>();

				}

			}
		}

		public void Dispose() => this._logger.Dispose();
	}
}
