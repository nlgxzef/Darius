using CoreExtensions.IO;
using CoreExtensions.Management;
using Nikki.Core;
using Nikki.Reflection.Enum;
using Nikki.Utils;
using System;
using System.IO;



namespace Nikki.Support.Underground2.Framework
{
	internal class DatabaseSaver : IDisposable
	{
		private readonly Options _options = Options.Default;
		private readonly Datamap _db;
		private readonly Logger _logger;

		public DatabaseSaver(Options options, Datamap db)
		{
			this._options = options;
			this._db = db;
			this._logger = new Logger("MainLog.txt", "Nikki.dll : Underground2 DatabaseSaver", true);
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

			var warning = this._db.PerformanceConfigs.LastWarning;
			var parts = this._db.DBModelParts;
			var tables = parts.Count > 0 ? SaveWarnings.AttributeTables(parts.AttributeTablesSize) : null;

			if (tables != null) warning = warning is null ? tables : warning + Environment.NewLine + tables;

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

			this._db.STRBlocks.Assemble(bw, this._options.Watermark);
			this._db.Materials.Assemble(bw, this._options.Watermark);
			this._db.TPKBlocks.Assemble(bw, this._options.Watermark);
			this._db.CarTypeInfos.Assemble(bw, this._options.Watermark);
			this._db.PerformanceConfigs.Assemble(bw, this._options.Watermark);
			this._db.SlotTypes.Assemble(bw, this._options.Watermark);
			this._db.DBModelParts.Assemble(bw, this._options.Watermark);
			this._db.Tracks.Assemble(bw, this._options.Watermark);
			this._db.SunInfos.Assemble(bw, this._options.Watermark);
			this._db.AcidEmitters.Assemble(bw, this._options.Watermark);
			this._db.AcidEffects.Assemble(bw, this._options.Watermark);
			this._db.GCareers.Assemble(bw, this._options.Watermark);
			this._db.PresetRides.Assemble(bw, this._options.Watermark);
			this._db.FNGroups.Assemble(bw, this._options.Watermark);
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
			this._db.STRBlocks.Assemble(bw, this._options.Watermark);
			this._db.Materials.Assemble(bw, this._options.Watermark);
			this._db.TPKBlocks.Assemble(bw, this._options.Watermark);
			this._db.CarTypeInfos.Assemble(bw, this._options.Watermark);
			this._db.PerformanceConfigs.Assemble(bw, this._options.Watermark);
			this._db.SlotTypes.Assemble(bw, this._options.Watermark);
			this._db.DBModelParts.Assemble(bw, this._options.Watermark);
			this._db.Tracks.Assemble(bw, this._options.Watermark);
			this._db.SunInfos.Assemble(bw, this._options.Watermark);
			this._db.AcidEmitters.Assemble(bw, this._options.Watermark);
			this._db.AcidEffects.Assemble(bw, this._options.Watermark);
			this._db.GCareers.Assemble(bw, this._options.Watermark);
			this._db.PresetRides.Assemble(bw, this._options.Watermark);
			this._db.FNGroups.Assemble(bw, this._options.Watermark);
			this.WriteBlockOffsets(bw, br);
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

				switch (id)
				{
					case BinBlockID.Padding:
						if (next != BinBlockID.Nikki) goto default;
						else goto case BinBlockID.Nikki;

					case BinBlockID.Nikki:
					case BinBlockID.Tracks:
					case BinBlockID.GCareer:
					case BinBlockID.CarSkins:
					case BinBlockID.SunInfos:
					case BinBlockID.FEngFiles:
					case BinBlockID.Materials:
					case BinBlockID.SlotTypes:
					case BinBlockID.STRBlocks:
					case BinBlockID.TPKBlocks:
					case BinBlockID.OldAnimationPack:
					case BinBlockID.DBCarParts:
					case BinBlockID.AcidEffects:
					case BinBlockID.FNGCompress:
					case BinBlockID.PresetRides:
					case BinBlockID.EmitterTexturePage:
					case BinBlockID.AcidEmitters:
					case BinBlockID.CarTypeInfos:
					case BinBlockID.CarInfoAnimHideup:
					case BinBlockID.CarInfoAnimHookup:
					case BinBlockID.PerformanceConfigs:
						br.BaseStream.Position += size;
						break;

					default:
						bw.GenerateAlignment(this._options.Watermark, off, id);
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
