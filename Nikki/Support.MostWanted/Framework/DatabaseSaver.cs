using CoreExtensions.IO;
using CoreExtensions.Management;
using Nikki.Core;
using Nikki.Reflection.Enum;
using Nikki.Utils;
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Nikki.Support.Shared.Framework;



namespace Nikki.Support.MostWanted.Framework
{
	internal class DatabaseSaver : IDisposable
	{
		private readonly Options _options = Options.Default;
		private readonly Datamap _db;
		private readonly Logger _logger;
		private int _fonts_written;
		private bool _iceshakes_written;
		private readonly HashSet<BinBlockID> _tables_written = new HashSet<BinBlockID>();
		private readonly System.Collections.Generic.HashSet<Class.SoundStich.StichType> _soundstichs_written = new System.Collections.Generic.HashSet<Class.SoundStich.StichType>();

		public DatabaseSaver(Options options, Datamap db)
		{
			this._options = options;
			this._db = db;
			this._logger = new Logger("MainLog.txt", "Nikki.dll : MostWanted DatabaseSaver", true);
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
				var comp = this.NeedsDecompression();
				if (!comp && info.Length > (1 << 26)) this.WriteFromStream();
				else this.WriteFromBuffer(comp);

			}

			var parts = this._db.DBModelParts;
			var warning = parts.Count > 0 ? SaveWarnings.AttributeTables(parts.AttributeTablesSize) : null;
			warning = SaveWarnings.Combine(warning, this._db.IceScenes?.GetLimitWarning());

			if (warning != null) this._logger.WriteLine(warning);
			return warning;
		}

		private bool NeedsDecompression()
		{
			var array = new byte[4];
			using var fs = new FileStream(this._options.File, FileMode.Open, FileAccess.Read);
			fs.Read(array, 0, 4);
			var type = BitConverter.ToInt32(array, 0);
			return Enum.IsDefined(typeof(LZCompressionType), type);
		}

		private void WriteUnique()
		{
			SaveBuffer.Write(this._options.File, 0, this.AssembleUnique);
		}

		private void AssembleUnique(BinaryWriter bw)
		{

			this._db.STRBlocks.Assemble(bw);
			this._db.Materials.Assemble(bw);
			this._db.TPKBlocks.Assemble(bw);
            this._db.CarTypeInfos.Assemble(bw);
			this._db.SlotTypes.Assemble(bw);
			this._db.DBModelParts.Assemble(bw);
			this._db.Tracks.Assemble(bw);
			this._db.SunInfos.Assemble(bw);
			this._db.AnimDirectories.Assemble(bw);
			this._db.IceScenes?.Assemble(bw);
			this._db.Collisions.Assemble(bw);
			this._db.PresetRides.Assemble(bw);
			this._db.FNGroups.Assemble(bw);
			this._db.FEngFonts?.Assemble(bw);
			this._db.IceShakes?.Assemble(bw);
			this._db.SoundStichs?.Assemble(bw);
			foreach (var table in this._db.Managers.OfType<ITableChunk>()) if (table.HasData) { bw.GeneratePadding(Alignment.Default); table.Write(bw); }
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

		private void Assemble(BinaryWriter bw, BinaryReader br)
		{
			this._db.STRBlocks.Assemble(bw);
			this._db.Materials.Assemble(bw);
			this._db.TPKBlocks.Assemble(bw);
            this._db.CarTypeInfos.Assemble(bw);
			this._db.SlotTypes.Assemble(bw);
			this._db.DBModelParts.Assemble(bw);
			this._db.Tracks.Assemble(bw);
			this._db.SunInfos.Assemble(bw);
			this._db.AnimDirectories.Assemble(bw);
			this._db.IceScenes?.Assemble(bw);
			this._db.Collisions.Assemble(bw);
			this._db.PresetRides.Assemble(bw);
			this._db.FNGroups.Assemble(bw);
			this.WriteBlockOffsets(bw, br);
			this._db.FEngFonts?.AssembleRest(bw, ref this._fonts_written); // fonts the file had no chunks for
			this._db.IceShakes?.AssembleRest(bw, ref this._iceshakes_written); // shakes the file had no chunk for
			this._db.SoundStichs?.AssembleRest(bw, this._soundstichs_written); // stiches of kinds the file had no chunks for

			// tables a file did not have are written at its end
			foreach (var table in this._db.Managers.OfType<ITableChunk>())
			{
				if (this._tables_written.Contains(table.ChunkID) || !table.HasData) continue;
				bw.GeneratePadding(Alignment.Default);
				table.Write(bw);
			}
		}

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

				switch (this._db.IsUnhandled(id) ? Nikki.Reflection.Abstract.FileBase.UnhandledChunk : id) // chunks of experimental managers left out are kept as they are
				{
					case BinBlockID.Padding:
						if (next != BinBlockID.Nikki) goto default;
						else goto case BinBlockID.Nikki;

					// fonts are written where the file had fonts
					case BinBlockID.FEngFont:
						this._db.FEngFonts?.AssembleNext(bw, off, ref this._fonts_written);
						br.BaseStream.Position += size;
						break;

					// the shakes are written where the file had them
					case BinBlockID.ICECameras:
						if (this._db.IceShakes?.AssembleNext(bw, off, ref this._iceshakes_written) != true) goto default;
						br.BaseStream.Position += size;
						break;

					// the stiches of each kind are written where the file had their chunk
					case BinBlockID.SoundStichs:
						if (this._db.SoundStichs?.AssembleNext(bw, off, this._soundstichs_written) != true) goto default;
						br.BaseStream.Position += size;
						break;

					case BinBlockID.Nikki:
					case BinBlockID.Tracks:
					case BinBlockID.AnimDirectory:
					case BinBlockID.IceCameraPart0:
					case BinBlockID.IceCameraPart1:
					case BinBlockID.IceCameraPart2:
					case BinBlockID.IceCameraPart3:
					case BinBlockID.SunInfos:
					case BinBlockID.FEngFiles:
					case BinBlockID.Materials:
					case BinBlockID.SlotTypes:
					case BinBlockID.STRBlocks:
					case BinBlockID.TPKBlocks:
					case BinBlockID.OldAnimationPack:
					case BinBlockID.DBCarParts:
					case BinBlockID.DBCarBounds:
					case BinBlockID.FNGCompress:
					case BinBlockID.PresetRides:
					case BinBlockID.EmitterTexturePage:
					case BinBlockID.CarTypeInfos:
					case BinBlockID.CompTPKBlock:
					case BinBlockID.CarInfoAnimHideup:
					case BinBlockID.CarInfoAnimHookup:
						br.BaseStream.Position += size;
						break;

					default:
						// tables are written where their first chunk was, so the chunks after it do not move
						var table = this._db.Managers.OfType<ITableChunk>().FirstOrDefault(_ => _.ChunkID == id);
						if (table != null)
						{
							if (this._tables_written.Add(id))
							{
								bw.GenerateAlignment(off, id);
								table.Write(bw);
							}

							br.BaseStream.Position += size;
							break;
						}

						bw.GenerateAlignment(off, id);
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
