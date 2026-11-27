using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Exception;
using Nikki.Support.Carbon.Class;
using Nikki.Utils;
using System;
using System.IO;



namespace Nikki.Support.Carbon.Framework
{
	/// <summary>
	/// A <see cref="Manager{T}"/> for <see cref="VinylAlignment"/> collections: the vinyls (m_VinylAlignments) of
	/// VinylSystem::CarAlignmentDB. This manager writes the whole CarAlignmentDB chunk, together with the cars
	/// of <see cref="CarAlignmentManager"/>.
	/// </summary>
	public class VinylAlignmentManager : Manager<VinylAlignment>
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
		/// Name of this <see cref="VinylAlignmentManager"/>.
		/// </summary>
		public override string Name => "VinylAlignment";

		/// <summary>
		/// If true, manager can export and import non-serialized collection; otherwise, false.
		/// </summary>
		public override bool AllowsNoSerialization => false;

		/// <summary>
		/// True if this <see cref="Manager{T}"/> is read-only; otherwise, false.
		/// </summary>
		public override bool IsReadOnly => false;

		/// <summary>
		/// Gets a value indicating the alignment of this <see cref="VinylAlignmentManager"/>.
		/// </summary>
		public override Alignment Alignment { get; }

		/// <summary>
		/// Gets a value indicating the type of the collections in this manager.
		/// </summary>
		public override Type CollectionType => typeof(VinylAlignment);

		/// <summary>
		/// Initializes new instance of <see cref="VinylAlignmentManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public VinylAlignmentManager(Datamap db) : base(db)
		{
			this.Extender = 5;
			this.Alignment = Alignment.Default;
		}

		/// <summary>
		/// Assembles the whole CarAlignmentDB chunk (BCHUNK_VS_ALIGNMENTDB): members, cars, points and vinyls.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		/// <param name="mark">Watermark to put in the padding blocks.</param>
		internal override void Assemble(BinaryWriter bw, string mark)
		{
			var cars = (this.Database as Datamap)?.CarAlignments;
			var carCount = cars?.Count ?? 0;

			if (this.Count == 0 && carCount == 0) return;

			if (cars is null || cars.FindBaseCar() is null)
			{
				throw new Exception("CarAlignmentDB has no base car. Set IsBaseCar to True on one of the CarAlignment collections.");
			}

			const int membersSize = 0x1C;
			var carsSize = carCount * 4;
			var pointsSize = carCount * CarAlignment.NumPoints * 8;
			var vinylsSize = this.Count * VinylAlignment.BaseClassSize;

			bw.GeneratePadding(mark, this.Alignment);

			// BCHUNK_VS_ALIGNMENTDB
			bw.WriteEnum(BinBlockID.Vinyl_AlignmentDB);
			bw.Write(8 + membersSize + 8 + carsSize + 8 + pointsSize + 8 + vinylsSize);

			// BCHUNK_VS_ALIGNMENTDB_MEMBERS: VinylSystem::CarAlignmentDB, pointers are fixed up by the game
			bw.WriteEnum(BinBlockID.Vinyl_AlignmentDBMembers);
			bw.Write(membersSize);
			bw.Write(CarAlignment.NumPoints); // m_NumPoints
			bw.Write(carCount);               // m_NumCars
			bw.Write(0);                      // m_Cars
			bw.Write(0);                      // m_Points
			bw.Write(cars.BaseCar);           // m_BaseCar
			bw.Write(this.Count);             // m_NumVinyls
			bw.Write(0);                      // m_VinylAlignments

			// BCHUNK_VS_ALIGNMENTDB_CARS
			bw.WriteEnum(BinBlockID.Vinyl_AlignmentDBCars);
			bw.Write(carsSize);
			foreach (var car in cars) bw.Write(car.BinKey);

			// BCHUNK_VS_ALIGNMENTDB_POINTS
			bw.WriteEnum(BinBlockID.Vinyl_AlignmentDBPoints);
			bw.Write(pointsSize);
			foreach (var car in cars) car.WritePoints(bw);

			// BCHUNK_VS_ALIGNMENTDB_VINYLS
			bw.WriteEnum(BinBlockID.Vinyl_AlignmentDBVinyls);
			bw.Write(vinylsSize);
			foreach (var vinyl in this) vinyl.Assemble(bw);
		}

		/// <summary>
		/// Disassembles the vinyls of CarAlignmentDB.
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

				this.Capacity += db.NumVinyls;
				br.BaseStream.Position = db.VinylsOffset;

				for (int i = 0; i < db.NumVinyls; ++i)
				{
					var collection = new VinylAlignment(br, this);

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

			foreach (var vinyl in this)
			{
				if (vinyl.BinKey == key || String.Equals(vinyl.CollectionName, cname, StringComparison.OrdinalIgnoreCase))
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

			var collection = new VinylAlignment();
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
}
