using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Exception;
using Nikki.Support.Carbon.Class;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;



namespace Nikki.Support.Carbon.Framework
{
	/// <summary>
	/// A <see cref="Manager{T}"/> for the <see cref="PcaWeights"/> (chunk 0x30300300). Each is written where the file
	/// had one; a chunk that is not as the game reads it is kept as it is.
	/// </summary>
	public class PcaWeightsManager : Manager<PcaWeights>
	{
		// chunks that are kept as they are, by where they are in the file read
		private readonly HashSet<long> _kept = new HashSet<long>();

		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		public override GameINT GameINT => GameINT.Carbon;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		public override string GameSTR => GameINT.Carbon.ToString();

		/// <summary>
		/// Name of this manager.
		/// </summary>
		public override string Name => "PcaWeights";

		/// <summary>
		/// Weights are always exported serialized.
		/// </summary>
		public override bool AllowsNoSerialization => false;

		/// <summary>
		/// True if this <see cref="Manager{T}"/> is read-only.
		/// </summary>
		public override bool IsReadOnly => false;

		/// <summary>
		/// Gets a collection of type <see cref="Alignment"/>.
		/// </summary>
		public override Alignment Alignment { get; }

		/// <summary>
		/// Gets a collection type of this <see cref="Manager{T}"/>.
		/// </summary>
		public override Type CollectionType => typeof(PcaWeights);

		/// <summary>
		/// Initializes new instance of <see cref="PcaWeightsManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public PcaWeightsManager(Datamap db) : base(db)
		{
			this.Extender = 1;
			this.Alignment = new Alignment(0x80, Alignment.AlignmentType.Modular);
		}

		/// <summary>
		/// Throws if weights cannot be named so.
		/// </summary>
		/// <param name="cname">CollectionName to check.</param>
		public void CheckName(string cname)
		{
			if (String.IsNullOrWhiteSpace(cname))
			{
				throw new ArgumentNullException("CollectionName cannot be null, empty or whitespace");
			}

			if (cname.Length > 0x1F)
			{
				throw new ArgumentException("CollectionName cannot be longer than 31 characters");
			}

			if (cname.Any(_ => _ > 0x7F || Char.IsWhiteSpace(_)))
			{
				throw new ArgumentException("CollectionName can only have ASCII characters and no whitespace");
			}

			if (this.Find(cname) != null)
			{
				throw new CollectionExistenceException(cname);
			}
		}

		/// <summary>
		/// Checks whether CollectionName provided allows creation of a new collection.
		/// </summary>
		/// <param name="cname">CollectionName to check.</param>
		internal override void CreationCheck(string cname) => this.CheckName(cname);

		/// <summary>
		/// Writes every weights.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		internal override void Assemble(BinaryWriter bw)
		{
			var written = 0;
			this.AssembleRest(bw, ref written);
		}

		/// <summary>
		/// Writes the next weights where the file had a chunk of them.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		/// <param name="offset">Where the file had the chunk.</param>
		/// <param name="written">How many were written so far.</param>
		/// <returns>False if the chunk of the file is kept as it is.</returns>
		internal bool AssembleNext(BinaryWriter bw, long offset, ref int written)
		{
			if (this._kept.Contains(offset)) return false;
			if (written >= this.Count) return true;

			bw.GenerateAlignment(offset, BinBlockID.PCAWater0);
			this[written++].Assemble(bw);
			return true;
		}

		/// <summary>
		/// Writes the weights the file had no chunks for.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		/// <param name="written">How many were written so far.</param>
		internal void AssembleRest(BinaryWriter bw, ref int written)
		{
			while (written < this.Count)
			{
				bw.GeneratePadding(this.Alignment);
				this[written++].Assemble(bw);
			}
		}

		/// <summary>
		/// Disassembles data into separate collections in this manager.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		/// <param name="block"><see cref="Block"/> with offsets.</param>
		internal override void Disassemble(BinaryReader br, Block block)
		{
			this._kept.Clear();
			if (Block.IsNullOrEmpty(block)) return;
			if (block.BlockID != BinBlockID.PCAWater0) return;

			foreach (var offset in block.Offsets)
			{
				br.BaseStream.Position = offset + 4;
				var size = br.ReadInt32();
				var data = br.ReadBytes(size);

				// the game reads the weights at the next multiple of 16 bytes of the file
				var start = (int)(((offset + 8 + 15) & ~15L) - (offset + 8));
				var weights = new PcaWeights() { Manager = this };

				if (start <= data.Length && weights.Read(data[start..]) && this.Find(weights.CollectionName) is null) this.Add(weights);
				else this._kept.Add(offset);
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

			this[index].Serialize(bw);
		}

		/// <summary>
		/// Imports collection from file provided and attempts to add it to the end of this
		/// <see cref="Manager{T}"/> in case it does not exist.
		/// </summary>
		/// <param name="type">Type of serialization of a collection.</param>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public override void Import(SerializeType type, BinaryReader br)
		{
			var header = new SerializationHeader();
			header.Read(br);

			if (header.ID != BinBlockID.Nikki)
			{
				throw new Exception($"Missing serialized header in the imported collection");
			}

			if (header.Game != this.GameINT)
			{
				throw new Exception($"Stated game inside collection is {header.Game}, while should be {this.GameINT}");
			}

			if (header.Name != this.Name)
			{
				throw new Exception($"Imported collection is not a collection of type {this.Name}");
			}

			var collection = new PcaWeights() { Manager = this };
			collection.Deserialize(br);

			var index = this.IndexOf(collection);

			if (index == -1) this.Add(collection);
			else if (type != SerializeType.Negate) this.Replace(collection, index);
		}
	}
}
