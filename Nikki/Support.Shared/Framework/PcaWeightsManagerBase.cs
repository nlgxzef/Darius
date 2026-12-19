using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Exception;
using Nikki.Support.Shared.Class;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;



namespace Nikki.Support.Shared.Framework
{
	/// <summary>
	/// <see cref="Manager{T}"/> of the <see cref="PcaWeights"/> of ProStreet and Undercover (chunk 0xB0300300). Each is
	/// written where the file had one; a chunk that is not as the game reads it is kept as it is.
	/// </summary>
	/// <typeparam name="TWeights">Weights class of the game.</typeparam>
	public abstract class PcaWeightsManagerBase<TWeights> : Manager<TWeights>, IPcaWeightsManager where TWeights : PcaWeights, new()
	{
		// chunks that are kept as they are, by where they are in the file read
		private readonly HashSet<long> _kept = new HashSet<long>();

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		public override string GameSTR => this.GameINT.ToString();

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
		public override Type CollectionType => typeof(TWeights);

		/// <summary>
		/// Initializes new instance of <see cref="PcaWeightsManagerBase{TWeights}"/>.
		/// </summary>
		/// <param name="db"><see cref="FileBase"/> to which this manager belongs to.</param>
		protected PcaWeightsManagerBase(FileBase db) : base(db)
		{
			this.Extender = 1;
			this.Alignment = new Alignment(0x80, Alignment.AlignmentType.Modular);
		}

		/// <summary>
		/// Throws if weights cannot be named so.
		/// </summary>
		/// <param name="cname">CollectionName to check.</param>
		/// <param name="weights">Weights that are named, or null for new ones.</param>
		public void CheckName(string cname, PcaWeights weights)
		{
			if (String.IsNullOrWhiteSpace(cname))
			{
				throw new ArgumentNullException("CollectionName cannot be null, empty or whitespace");
			}

			if (cname.Any(Char.IsWhiteSpace))
			{
				throw new ArgumentException("CollectionName cannot contain whitespace");
			}

			// the game gives the weights to a texture by its key, so two cannot have the same one
			var key = RecordFields.StringToHash(cname);
			if (this.Any(_ => !ReferenceEquals(_, weights) && _.Key == key))
			{
				throw new CollectionExistenceException(cname);
			}
		}

		/// <summary>
		/// Checks whether CollectionName provided allows creation of a new collection.
		/// </summary>
		/// <param name="cname">CollectionName to check.</param>
		internal override void CreationCheck(string cname) => this.CheckName(cname, null);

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

			bw.GenerateAlignment(offset, BinBlockID.PCAWeights);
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
			if (block.BlockID != BinBlockID.PCAWeights) return;

			foreach (var offset in block.Offsets)
			{
				br.BaseStream.Position = offset + 4;
				var size = br.ReadInt32();
				var weights = new TWeights() { Manager = this };

				if (weights.Read(br, size) && !this.Any(_ => _.Key == weights.Key))
				{
					weights.SetName(weights.Key == 0 ? "0x00000000" : RecordFields.HashToString(weights.Key));
					this.Add(weights);
				}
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

			var collection = new TWeights() { Manager = this };
			collection.Deserialize(br);

			var index = this.IndexOf(collection);

			if (index == -1)
			{
				this.CheckName(collection.CollectionName, null);
				this.Add(collection);
			}
			else if (type != SerializeType.Negate) this.Replace(collection, index);
		}
	}
}
