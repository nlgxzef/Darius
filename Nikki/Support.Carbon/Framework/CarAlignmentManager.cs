using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Exception;
using Nikki.Support.Carbon.Class;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.IO;



namespace Nikki.Support.Carbon.Framework
{
	/// <summary>
	/// A <see cref="Manager{T}"/> for <see cref="CarAlignment"/> collections: the cars (m_Cars, m_Points, m_BaseCar)
	/// of VinylSystem::CarAlignmentDB. The chunk is shared with <see cref="VinylAlignmentManager"/>, which writes it.
	/// </summary>
	public class CarAlignmentManager : Manager<CarAlignment>
	{
		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		public override GameINT GameINT => GameINT.Carbon;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		public override string GameSTR => GameINT.Carbon.ToString();

		/// <summary>
		/// Name of this <see cref="CarAlignmentManager"/>.
		/// </summary>
		public override string Name => "CarAlignment";

		/// <summary>
		/// If true, manager can export and import non-serialized collection; otherwise, false.
		/// </summary>
		public override bool AllowsNoSerialization => false;

		/// <summary>
		/// True if this <see cref="Manager{T}"/> is read-only; otherwise, false.
		/// </summary>
		public override bool IsReadOnly => false;

		/// <summary>
		/// Gets a value indicating the alignment of this <see cref="CarAlignmentManager"/>.
		/// </summary>
		public override Alignment Alignment { get; }

		/// <summary>
		/// Gets a value indicating the type of the collections in this manager.
		/// </summary>
		public override Type CollectionType => typeof(CarAlignment);

		/// <summary>
		/// Hash of the base car (m_BaseCar) that vinyls are authored for.
		/// </summary>
		public uint BaseCar { get; set; }

		/// <summary>
		/// Initializes new instance of <see cref="CarAlignmentManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public CarAlignmentManager(Datamap db) : base(db)
		{
			this.Extender = 5;
			this.Alignment = Alignment.Default;
		}

		/// <summary>
		/// Returns the base car, or null if no car matches m_BaseCar.
		/// </summary>
		public CarAlignment FindBaseCar()
		{
			foreach (var car in this) if (car.BinKey == this.BaseCar) return car;
			return null;
		}

		/// <summary>
		/// Nothing to write here: <see cref="VinylAlignmentManager"/> writes the whole CarAlignmentDB chunk,
		/// including the cars of this manager.
		/// </summary>
		internal override void Assemble(BinaryWriter bw, string mark) { }

		/// <summary>
		/// Disassembles the cars of CarAlignmentDB.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		/// <param name="block"><see cref="Block"/> with offsets.</param>
		internal override void Disassemble(BinaryReader br, Block block)
		{
			if (Block.IsNullOrEmpty(block)) return;
			if (block.BlockID != BinBlockID.Vinyl_AlignmentDB) return;

			for (int loop = 0; loop < block.Offsets.Count; ++loop)
			{
				var db = CarAlignmentDBReader.Read(br, block.Offsets[loop]);
				if (db is null) continue;

				if (db.NumPoints != CarAlignment.NumPoints)
				{
					throw new NotSupportedException($"CarAlignmentDB has {db.NumPoints} points per car; only {CarAlignment.NumPoints} are supported");
				}

				this.BaseCar = db.BaseCar;
				this.Capacity += db.NumCars;

				for (int i = 0; i < db.NumCars; ++i)
				{
					br.BaseStream.Position = db.CarsOffset + i * 4;
					var collection = new CarAlignment(br.ReadUInt32(), this);

					br.BaseStream.Position = db.PointsOffset + i * CarAlignment.NumPoints * 8;
					collection.ReadPoints(br);

					try { this.Add(collection); }
					catch { } // skip if exists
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

			var key = cname.BinHash();

			foreach (var car in this)
			{
				if (car.BinKey == key || String.Equals(car.CollectionName, cname, StringComparison.OrdinalIgnoreCase))
				{
					throw new CollectionExistenceException(cname);
				}
			}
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

			var collection = new CarAlignment();
			collection.Deserialize(br);

			var index = this.IndexOf(collection);

			if (index == -1)
			{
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

	/// <summary>
	/// Reads the layout of a VinylSystem::CarAlignmentDB chunk (BCHUNK_VS_ALIGNMENTDB) and its sub-chunks.
	/// </summary>
	internal class CarAlignmentDBReader
	{
		public int NumPoints;
		public int NumCars;
		public uint BaseCar;
		public int NumVinyls;
		public long CarsOffset = -1;
		public long PointsOffset = -1;
		public long VinylsOffset = -1;

		/// <summary>
		/// Reads chunk at <paramref name="offset"/>; returns null if it is not a complete CarAlignmentDB.
		/// </summary>
		public static CarAlignmentDBReader Read(BinaryReader br, long offset)
		{
			br.BaseStream.Position = offset;
			if (br.ReadEnum<BinBlockID>() != BinBlockID.Vinyl_AlignmentDB) return null;

			var end = br.BaseStream.Position + 4 + br.ReadInt32();
			var result = new CarAlignmentDBReader();
			var hasMembers = false;

			// Same walk as VinylSystem::CarAlignmentDB::Load
			while (br.BaseStream.Position + 8 <= end)
			{
				var id = br.ReadEnum<BinBlockID>();
				var size = br.ReadInt32();
				var data = br.BaseStream.Position;

				switch (id)
				{
					case BinBlockID.Vinyl_AlignmentDBMembers:
						result.NumPoints = br.ReadInt32();     // m_NumPoints
						result.NumCars = br.ReadInt32();       // m_NumCars
						br.BaseStream.Position += 8;           // m_Cars, m_Points (pointers)
						result.BaseCar = br.ReadUInt32();      // m_BaseCar
						result.NumVinyls = br.ReadInt32();     // m_NumVinyls
						hasMembers = true;
						break;

					case BinBlockID.Vinyl_AlignmentDBCars:
						result.CarsOffset = data;
						break;

					case BinBlockID.Vinyl_AlignmentDBPoints:
						result.PointsOffset = data;
						break;

					case BinBlockID.Vinyl_AlignmentDBVinyls:
						result.VinylsOffset = data;
						break;
				}

				br.BaseStream.Position = data + size;
			}

			if (!hasMembers || result.CarsOffset < 0 || result.PointsOffset < 0 || result.VinylsOffset < 0) return null;
			return result;
		}
	}
}
