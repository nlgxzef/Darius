using Nikki.Core;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Exception;
using Nikki.Support.Underground2.Class;
using System;
using System.IO;



namespace Nikki.Support.Underground2.Framework
{
	/// <summary>
	/// A <see cref="Manager{T}"/> for the 15 <see cref="PhysicsExtrema"/> pairs of the PerformanceConfig chunk, one
	/// collection per pair (TOP_SPEED, ACCELERATION and so on).
	/// </summary>
	public class PhysicsExtremaManager : Manager<PhysicsExtrema>
	{
		/// <summary>
		/// Size of the PhysicsExtrema block in the data.
		/// </summary>
		public const int BlockSize = 0x78;

		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		public override GameINT GameINT => GameINT.Underground2;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		public override string GameSTR => GameINT.Underground2.ToString();

		/// <summary>
		/// Name of this <see cref="PhysicsExtremaManager"/>.
		/// </summary>
		public override string Name => "PhysicsExtremas";

		/// <summary>
		/// If true, manager can export and import non-serialized collection; otherwise, false.
		/// </summary>
		public override bool AllowsNoSerialization => false;

		/// <summary>
		/// True if this <see cref="Manager{T}"/> is read-only; otherwise, false.
		/// </summary>
		public override bool IsReadOnly => !this._filling; // fixed size, the game has a fixed list of them: no adding, copying or removing

		private bool _filling;

		/// <summary>
		/// Gets a value indicating the alignment of this <see cref="PhysicsExtremaManager"/>.
		/// </summary>
		public override Alignment Alignment { get; }

		/// <summary>
		/// Gets a value indicating the type of the collections in this manager.
		/// </summary>
		public override Type CollectionType => typeof(PhysicsExtrema);

		/// <summary>
		/// Initializes new instance of <see cref="PhysicsExtremaManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public PhysicsExtremaManager(Datamap db) : base(db)
		{
			this.Extender = 1;
			this.Alignment = Alignment.Default;
		}

		/// <summary>
		/// Does nothing: <see cref="PerformanceConfigManager"/> writes this data as part of the PerformanceConfig chunk.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		/// <param name="mark">Watermark to put in the padding blocks.</param>
		internal override void Assemble(BinaryWriter bw, string mark) { }

		/// <summary>
		/// Does nothing: <see cref="PerformanceConfigManager"/> reads this data as part of the PerformanceConfig chunk.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		/// <param name="block"><see cref="Block"/> with offsets.</param>
		internal override void Disassemble(BinaryReader br, Block block) { }

		/// <summary>
		/// Adds a collection of the fixed set while loading or importing.
		/// </summary>
		/// <param name="collection">Collection to add.</param>
		internal void Fill(PhysicsExtrema collection)
		{
			this._filling = true;

			try { this.Add(collection); }
			finally { this._filling = false; }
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

			if (Array.FindIndex(PhysicsExtrema.Pairs, p => p.Name == cname) < 0)
			{
				throw new ArgumentException($"PhysicsExtremas collections are named {String.Join(", ", Array.ConvertAll(PhysicsExtrema.Pairs, p => p.Name))}");
			}

			if (this.Find(cname) != null)
			{
				throw new CollectionExistenceException(cname);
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

			var collection = new PhysicsExtrema();
			collection.Deserialize(br);

			var index = this.IndexOf(collection);

			if (index == -1)
			{
				this.CreationCheck(collection.CollectionName);
				collection.Manager = this;
				this.Fill(collection); // only fills in one that the file lacks
			}
			else if (type == SerializeType.Synchronize || type == SerializeType.Override)
			{
				collection.Manager = this;
				this.Replace(collection, index);
			}
		}
	}
}
