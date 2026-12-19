using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Exception;
using Nikki.Support.Underground2.Class;
using Nikki.Support.Underground2.Parts.PerformanceParts;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;



namespace Nikki.Support.Underground2.Framework
{
	/// <summary>
	/// A <see cref="Manager{T}"/> for <see cref="PerformanceConfig"/> collections: the opponent setups of each car in
	/// the PerformanceConfig chunk (BCHUNK_PERFORMANCE_CONFIG_TABLE). This manager writes the whole chunk, together
	/// with <see cref="PhysicsExtremaManager"/> and <see cref="ClassAccelerationCurveManager"/>.
	/// </summary>
	public class PerformanceConfigManager : Manager<PerformanceConfig>
	{
		/// <summary>
		/// What a car without a table of its own gets when the chunk is saved.
		/// </summary>
		public enum MissingTableMode : int
		{
			/// <summary>
			/// A copy of a random racer car's table.
			/// </summary>
			RandomCar = 0,

			/// <summary>
			/// A copy of the default car's table (<see cref="DefaultCar"/>).
			/// </summary>
			DefaultCar = 1,

			/// <summary>
			/// One setup with all stock parts, like any traffic car.
			/// </summary>
			Empty = 2,

			/// <summary>
			/// The racer cars' tables in turn, from the first racer onwards, starting over after the last one.
			/// </summary>
			RollOver = 3,

			/// <summary>
			/// Nothing: only the tables there are get saved, in car order. The game gives tables to cars by position,
			/// so a table can't be added while a car before its own has none.
			/// </summary>
			Ignore = 4,
		}

		/// <summary>
		/// The car whose table <see cref="MissingTableMode.DefaultCar"/> copies: the car the game falls back to.
		/// </summary>
		public const string DefaultCar = "FOCUS";

		/// <summary>
		/// What cars without a table of their own get when the chunk is saved. Ignore by default.
		/// </summary>
		public static MissingTableMode MissingTables { get; set; } = MissingTableMode.Ignore;

		/// <summary>
		/// What cars without a table of their own get when this manager's file is saved, in place of
		/// <see cref="MissingTables"/>; null to use that. It lasts as long as the file stays loaded.
		/// </summary>
		public MissingTableMode? SessionMissingTables { get; set; }

		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		public override GameINT GameINT => GameINT.Underground2;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		public override string GameSTR => GameINT.Underground2.ToString();

		/// <summary>
		/// Name of this <see cref="PerformanceConfigManager"/>.
		/// </summary>
		public override string Name => "PerformanceConfigs";

		/// <summary>
		/// If true, manager can export and import non-serialized collection; otherwise, false.
		/// </summary>
		public override bool AllowsNoSerialization => false;

		/// <summary>
		/// True if this <see cref="Manager{T}"/> is read-only; otherwise, false.
		/// </summary>
		public override bool IsReadOnly => false;

		/// <summary>
		/// Gets a value indicating the alignment of this <see cref="PerformanceConfigManager"/>.
		/// </summary>
		public override Alignment Alignment { get; }

		/// <summary>
		/// Gets a value indicating the type of the collections in this manager.
		/// </summary>
		public override Type CollectionType => typeof(PerformanceConfig);

		/// <summary>
		/// Problems found while assembling the last time, or null if there were none.
		/// </summary>
		internal string LastWarning { get; private set; }

		/// <summary>
		/// Initializes new instance of <see cref="PerformanceConfigManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public PerformanceConfigManager(Datamap db) : base(db)
		{
			this.Extender = 5;
			this.Alignment = new Alignment(0x80, Alignment.AlignmentType.Modular);
		}

		/// <summary>
		/// Assembles the whole PerformanceConfig chunk: one table per CarTypeInfo (in CarTypeInfos order), then
		/// PhysicsExtrema and the class acceleration curves.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		internal override void Assemble(BinaryWriter bw)
		{
			this.LastWarning = null;

			var db = this.Database as Datamap;
			var extrema = db?.PhysicsExtremas;
			var curves = db?.ClassAccelerationCurves;
			var cars = db?.CarTypeInfos;

			// Nothing loaded from this chunk and nothing added: keep the file as it was
			if (this.Count == 0 && (extrema?.Count ?? 0) == 0 && (curves?.Count ?? 0) == 0) return;

			var pairs = new List<PhysicsExtrema>();

			foreach (var (name, _) in PhysicsExtrema.Pairs)
			{
				var pair = extrema?.Find(name);
				if (pair is null) throw new Exception($"PerformanceConfig chunk needs PhysicsExtremas collection {name}.");
				pairs.Add(pair);
			}

			if (curves is null || curves.Count != ClassAccelerationCurveManager.NumClasses)
				throw new Exception($"PerformanceConfig chunk needs {ClassAccelerationCurveManager.NumClasses} ClassAccelerationCurve collections (CLASS_0 to CLASS_3).");

			var mode = this.SessionMissingTables ?? MissingTables;

			if (mode == MissingTableMode.Ignore)
			{
				this.AssembleAsIs(bw, cars, pairs, curves);
				return;
			}

			// One table per car, in car order; what a car without a table gets depends on MissingTables
			var tables = new List<PerformanceConfig>();
			var used = new HashSet<PerformanceConfig>();
			var copied = new List<string>();
			var stock = new List<string>();
			List<PerformanceConfig> donors = null;
			PerformanceConfig previous = null;
			PerformanceConfig fallback = mode == MissingTableMode.DefaultCar ? this.FindTable(DefaultCar) : null; // before any copy is added
			int rolled = 0;

			foreach (var car in cars)
			{
				var table = this.FindTable(car.CollectionName);

				if (table is null)
				{
					PerformanceConfig donor = null;

					switch (mode)
					{
						case MissingTableMode.DefaultCar:
							donor = fallback;
							break;

						case MissingTableMode.RollOver:
							// The racers' tables in car order, starting over after the last one, like the old
							// Unlimiter filling the empty slots of the table array from its start (racers only)
							donors ??= this.FindDonors(cars); // before any copy is added
							if (donors.Count > 0) donor = donors[rolled++ % donors.Count];
							break;

						case MissingTableMode.Empty:
							break;

						default:
							donors ??= this.FindDonors(cars); // before any copy is added
							if (donors.Count > 0) donor = donors[Random.Shared.Next(donors.Count)];
							break;
					}

					table = new PerformanceConfig() { Manager = this };
					table.SetName(car.CollectionName);

					if (donor != null)
					{
						CopyTable(donor, table);
						copied.Add($"{car.CollectionName} from {donor.CollectionName}");
					}
					else stock.Add(car.CollectionName);

					// A collection like the others, where it is after loading the saved file
					this.Insert(previous is null ? 0 : this.IndexOf(previous) + 1, table);
				}

				used.Add(table);
				tables.Add(table);
				previous = table;
			}

			// Put the tables in the order they are saved in, which is how loading the saved file lists them
			// (tables without a car stay after them)
			this.PutInOrder(tables);

			var warnings = new List<string>();
			var orphans = this.Where(t => !used.Contains(t)).Select(t => t.CollectionName).ToList();

			if (orphans.Count > 0)
				warnings.Add($"PerformanceConfigs: no CarTypeInfo named {Shorten(orphans)}, so these tables were not saved.");

			if (copied.Count > 0)
			{
				var how = mode switch
				{
					MissingTableMode.DefaultCar => "the default car's",
					MissingTableMode.RollOver => "the racer cars' in turn, rolling over from the first racer",
					_ => "a random racer car's",
				};

				warnings.Add($"PerformanceConfigs: cars without a table got a copy of {how}: {Shorten(copied)}.");
			}

			if (stock.Count > 0)
			{
				var why = mode switch
				{
					MissingTableMode.Empty => "as set",
					MissingTableMode.DefaultCar => $"as the default car {DefaultCar} has no table to copy",
					_ => "as no racer car has setups to copy",
				};

				warnings.Add($"PerformanceConfigs: {Shorten(stock)} had no table and got a single stock setup, {why}.");
			}

			if (warnings.Count > 0) this.LastWarning = String.Join(Environment.NewLine, warnings);

			this.Write(bw, tables, pairs, curves);
		}

		// Only the tables there are, in car order, then the ones without a car: none is added or dropped. The game
		// gives them to cars by position, so a car without a table moves the ones after it to the wrong cars
		private void AssembleAsIs(BinaryWriter bw, CarTypeInfoManager cars, List<PhysicsExtrema> pairs, ClassAccelerationCurveManager curves)
		{
			var tables = cars.Select(c => this.FindTable(c.CollectionName)).Where(t => t != null).Distinct().ToList();
			tables.AddRange(this.Except(tables).ToList());
			this.PutInOrder(tables);

			var shifted = Enumerable.Range(0, Math.Min(tables.Count, cars.Count))
				.Where(i => !String.Equals(tables[i].CollectionName, cars[i].CollectionName, StringComparison.OrdinalIgnoreCase))
				.Select(i => $"{tables[i].CollectionName}'s to {cars[i].CollectionName}").ToList();

			if (shifted.Count > 0)
			{
				var missing = cars.Take(tables.Count).Select(c => c.CollectionName).Where(c => this.FindTable(c) is null).ToList();

				this.LastWarning = $"PerformanceConfigs: {Shorten(missing)} had no table and stayed without one, as set to Ignore. The game " +
					$"gives tables to cars by position, so these go to the wrong cars: {Shorten(shifted)}.";
			}

			this.Write(bw, tables, pairs, curves);
		}

		private void PutInOrder(List<PerformanceConfig> tables)
		{
			for (int i = 0; i < tables.Count; ++i)
			{
				int at = this.IndexOf(tables[i]);
				if (at != i) this.Switch(i, at);
			}
		}

		private static string Shorten(List<string> names)
		{
			const int max = 5;
			return String.Join(", ", names.Take(max)) + (names.Count > max ? $" and {names.Count - max} more" : String.Empty);
		}

		// While missing tables are ignored nothing fills the gap a table would leave before it
		private void SequenceCheck(string cname)
		{
			if ((this.SessionMissingTables ?? MissingTables) != MissingTableMode.Ignore) return;
			if (this.Database is not Datamap db || db.CarTypeInfos is null) return;

			var cars = db.CarTypeInfos.Select(c => c.CollectionName).ToList();
			var index = cars.FindIndex(c => String.Equals(c, cname, StringComparison.OrdinalIgnoreCase));
			if (index == -1) return;

			var missing = cars.Take(index).Where(c => this.FindTable(c) is null).ToList();
			if (missing.Count == 0) return;

			throw new InvalidOperationException($"It is not possible to add a non-sequential PerformanceConfig: {cname} comes after " +
				$"{Shorten(missing)} in CarTypeInfos, which have none. The game gives tables to cars by position, so it would go to " +
				$"{missing[0]}. Add a PerformanceConfig for the cars before {cname} first, or set Cars without PerformanceConfigs to " +
				"something other than Ignore.");
		}

		private void Write(BinaryWriter bw, List<PerformanceConfig> tables, List<PhysicsExtrema> pairs, ClassAccelerationCurveManager curves)
		{
			var size = tables.Sum(t => 8 + t.Size) + 8 + PhysicsExtremaManager.BlockSize + 8 + ClassAccelerationCurveManager.NumClasses * ClassAccelerationCurve.BaseClassSize;

			bw.GeneratePadding(this.Alignment);

			bw.WriteEnum(BinBlockID.PerformanceConfigs);
			bw.Write(size);

			foreach (var table in tables)
			{
				bw.WriteEnum(BinBlockID.PerformanceConfigTable);
				bw.Write(table.Size);
				table.Assemble(bw);
			}

			bw.WriteEnum(BinBlockID.PhysicsExtrema);
			bw.Write(PhysicsExtremaManager.BlockSize);
			foreach (var pair in pairs) pair.Assemble(bw);

			bw.WriteEnum(BinBlockID.ClassAccelerationCurves);
			bw.Write(ClassAccelerationCurveManager.NumClasses * ClassAccelerationCurve.BaseClassSize);
			foreach (var curve in curves.OrderBy(c => c.CollectionName, StringComparer.Ordinal)) curve.Assemble(bw);
		}

		private PerformanceConfig FindTable(string car)
		{
			return this.FirstOrDefault(t => String.Equals(t.CollectionName, car, StringComparison.OrdinalIgnoreCase));
		}

		// Racers with setups of their own. A table with only the empty stock setup has nothing to copy.
		private List<PerformanceConfig> FindDonors(CarTypeInfoManager cars)
		{
			var empty = GetBytes(new PerformanceConfig());
			var donors = new List<PerformanceConfig>();

			foreach (var car in cars)
			{
				if (car.UsageType != Shared.Class.CarTypeInfo.CarUsageType.Racer) continue;

				var table = this.FindTable(car.CollectionName);
				if (table != null && !GetBytes(table).SequenceEqual(empty)) donors.Add(table);
			}

			return donors;
		}

		private static byte[] GetBytes(PerformanceConfig table)
		{
			using var ms = new MemoryStream();
			using var writer = new BinaryWriter(ms);

			table.Assemble(writer);
			writer.Flush();
			return ms.ToArray();
		}

		private static void CopyTable(PerformanceConfig from, PerformanceConfig to)
		{
			var bytes = GetBytes(from);

			using var ms = new MemoryStream(bytes);
			using var reader = new BinaryReader(ms);

			to.Disassemble(reader, bytes.Length);
		}

		/// <summary>
		/// Disassembles the whole PerformanceConfig chunk into this manager, <see cref="PhysicsExtremaManager"/> and
		/// <see cref="ClassAccelerationCurveManager"/>. Tables are named after the CarTypeInfo with the same index,
		/// so CarTypeInfos have to be loaded first.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		/// <param name="block"><see cref="Block"/> with offsets.</param>
		internal override void Disassemble(BinaryReader br, Block block)
		{
			if (Block.IsNullOrEmpty(block)) return;
			if (block.BlockID != BinBlockID.PerformanceConfigs) return;

			var db = this.Database as Datamap;
			var cars = db.CarTypeInfos;

			for (int loop = 0; loop < block.Offsets.Count; ++loop)
			{
				br.BaseStream.Position = block.Offsets[loop] + 4;
				var end = br.ReadInt32() + br.BaseStream.Position;
				var index = 0;

				while (br.BaseStream.Position + 8 <= end)
				{
					var id = br.ReadEnum<BinBlockID>();
					var size = br.ReadInt32();
					var next = br.BaseStream.Position + size;

					switch (id)
					{
						case BinBlockID.PerformanceConfigTable:
							var name = index < cars.Count ? cars[index].CollectionName : $"TABLE_{index}";
							var table = new PerformanceConfig() { Manager = this };
							table.SetName(name);
							table.Disassemble(br, size);

							try { this.Add(table); }
							catch { } // skip if exists

							++index;
							break;

						case BinBlockID.PhysicsExtrema:
							for (int i = 0; i < PhysicsExtrema.Pairs.Length && (i + 1) * PhysicsExtrema.BaseClassSize <= size; ++i)
							{
								var pair = new PhysicsExtrema() { Manager = db.PhysicsExtremas };
								pair.SetName(PhysicsExtrema.Pairs[i].Name);
								pair.Disassemble(br, PhysicsExtrema.BaseClassSize);

								try { db.PhysicsExtremas.Fill(pair); }
								catch { } // skip if exists
							}
							break;

						case BinBlockID.ClassAccelerationCurves:
							for (int i = 0; i < size / ClassAccelerationCurve.BaseClassSize; ++i)
							{
								var curve = new ClassAccelerationCurve() { Manager = db.ClassAccelerationCurves };
								curve.SetName($"CLASS_{i}");
								curve.Disassemble(br, ClassAccelerationCurve.BaseClassSize);

								try { db.ClassAccelerationCurves.Fill(curve); }
								catch { } // skip if exists
							}
							break;

						default:
							break;
					}

					br.BaseStream.Position = next;
				}
			}
		}

		/// <summary>
		/// Checks whether CollectionName provided allows creation of a new collection.
		/// </summary>
		/// <param name="cname">CollectionName to check.</param>
		internal override void CreationCheck(string cname)
		{
			if (String.IsNullOrWhiteSpace(cname))
			{
				throw new ArgumentNullException("CollectionName cannot be null, empty or whitespace");
			}

			if (cname.Contains(" "))
			{
				throw new ArgumentException("CollectionName cannot contain whitespace");
			}

			if (this.Find(cname) != null)
			{
				throw new CollectionExistenceException(cname);
			}

			this.SequenceCheck(cname);
		}

		/// <summary>
		/// Exports collection with CollectionName specified to a filename provided.
		/// </summary>
		/// <param name="cname">CollectionName of a collection to export.</param>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		/// <param name="serialized">True if collection exported should be serialized; false otherwise.</param>
		public override void Export(string cname, BinaryWriter bw, bool serialized = true)
		{
			var index = this.IndexOf(cname);

			if (index == -1)
			{
				throw new Exception($"Collection named {cname} does not exist");
			}

			if (serialized) this[index].Serialize(bw);
			else throw new NotSupportedException("Collection supports only serialization and no plain export");
		}

		/// <summary>
		/// Imports collection from file provided and attempts to add it to the end of this <see cref="Manager{T}"/>
		/// in case it does not exist.
		/// </summary>
		/// <param name="type">Type of serialization of a collection.</param>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public override void Import(SerializeType type, BinaryReader br)
		{
			var header = new SerializationHeader();
			header.Read(br);

			if (header.ID != BinBlockID.Nikki) throw new Exception("Missing serialized header in the imported collection");
			if (header.Game != this.GameINT) throw new Exception($"Stated game inside collection is {header.Game}, while should be {this.GameINT}");
			if (header.Name != this.Name) throw new Exception($"Imported collection is not a collection of type {this.Name}");

			var collection = new PerformanceConfig();
			collection.Deserialize(br);

			var index = this.IndexOf(collection);

			if (index == -1)
			{
				this.SequenceCheck(collection.CollectionName);
				collection.Manager = this;
				this.Add(collection);
			}
			else if (type == SerializeType.Synchronize || type == SerializeType.Override)
			{
				collection.Manager = this;
				this.Replace(collection, index);
			}
		}
	}
}
