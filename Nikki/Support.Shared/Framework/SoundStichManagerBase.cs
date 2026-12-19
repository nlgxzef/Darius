using CoreExtensions.IO;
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
	/// <see cref="Manager{T}"/> of the <see cref="SoundStich"/> (chunk 0x8003B500). The stiches of each kind are
	/// written in a chunk of their own, where the file had the chunk of that kind; a chunk that is not as the game reads
	/// it is kept as it is.
	/// </summary>
	/// <typeparam name="TStich">Stich class of the game.</typeparam>
	public abstract class SoundStichManagerBase<TStich> : Manager<TStich>, ISoundStichManager where TStich : SoundStich, new()
	{
		// kind of the stiches of each chunk read, by where it is in the file; chunks kept as they are have none
		private readonly Dictionary<long, SoundStich.StichType> _kinds = new Dictionary<long, SoundStich.StichType>();

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		public override string GameSTR => this.GameINT.ToString();

		/// <inheritdoc/>
		public abstract bool WideSamples { get; }

		/// <summary>
		/// Name of this manager.
		/// </summary>
		public override string Name => "SoundStichs";

		/// <summary>
		/// Stiches are always exported serialized.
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
		public override Type CollectionType => typeof(TStich);

		/// <summary>
		/// Initializes new instance of <see cref="SoundStichManagerBase{TStich}"/>.
		/// </summary>
		/// <param name="db"><see cref="FileBase"/> to which this manager belongs to.</param>
		protected SoundStichManagerBase(FileBase db) : base(db)
		{
			this.Extender = 16;
			this.Alignment = new Alignment(0x10, Alignment.AlignmentType.Modular);
		}

		/// <summary>
		/// Throws if a stich cannot be named so.
		/// </summary>
		/// <param name="cname">CollectionName to check.</param>
		/// <param name="stich">Stich that is named, or null for a new one.</param>
		public void CheckName(string cname, SoundStich stich)
		{
			if (String.IsNullOrWhiteSpace(cname))
			{
				throw new ArgumentNullException("CollectionName cannot be null, empty or whitespace");
			}

			if (cname.Any(Char.IsWhiteSpace))
			{
				throw new ArgumentException("CollectionName cannot contain whitespace");
			}

			// the game finds stiches by their key, so two cannot have the same one
			var key = RecordFields.StringToHash(cname);
			if (this.Any(_ => !ReferenceEquals(_, stich) && _.Key == key))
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
		/// Writes every stich, a chunk for each kind.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		internal override void Assemble(BinaryWriter bw)
		{
			var written = new HashSet<SoundStich.StichType>();
			this.AssembleRest(bw, written);
		}

		/// <summary>
		/// Writes the stiches of the kind the file had in this chunk.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		/// <param name="offset">Where the file had the chunk.</param>
		/// <param name="written">Kinds written so far.</param>
		/// <returns>False if the chunk of the file is kept as it is.</returns>
		internal bool AssembleNext(BinaryWriter bw, long offset, HashSet<SoundStich.StichType> written)
		{
			if (!this._kinds.TryGetValue(offset, out var kind)) return false;
			if (!written.Add(kind)) return true;

			var stiches = this.Where(_ => _.Type == kind).ToList();
			if (stiches.Count > 0)
			{
				bw.GenerateAlignment(offset, BinBlockID.SoundStichs);
				WriteChunk(bw, stiches);
			}

			return true;
		}

		/// <summary>
		/// Writes the stiches of the kinds the file had no chunks for.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		/// <param name="written">Kinds written so far.</param>
		internal void AssembleRest(BinaryWriter bw, HashSet<SoundStich.StichType> written)
		{
			foreach (var kind in this.Select(_ => _.Type).Distinct().OrderBy(_ => _).ToList())
			{
				if (!written.Add(kind)) continue;
				bw.GeneratePadding(this.Alignment);
				WriteChunk(bw, this.Where(_ => _.Type == kind).ToList());
			}
		}

		private static void WriteChunk(BinaryWriter bw, List<TStich> stiches)
		{
			var start = bw.BaseStream.Position;
			bw.WriteEnum(BinBlockID.SoundStichs);
			bw.Write(0);

			for (int i = 0; i < stiches.Count; ++i)
			{
				stiches[i].SetIndex((ushort)i);
				stiches[i].Assemble(bw);
			}

			var end = bw.BaseStream.Position;
			bw.BaseStream.Position = start + 4;
			bw.Write((int)(end - start - 8));
			bw.BaseStream.Position = end;
		}

		// the name the game knows a key by, or the key in hexadecimal
		private static string KeyName(uint key) => key == 0 ? "0x00000000" : RecordFields.HashToString(key);

		/// <summary>
		/// Disassembles data into separate collections in this manager.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		/// <param name="block"><see cref="Block"/> with offsets.</param>
		internal override void Disassemble(BinaryReader br, Block block)
		{
			this._kinds.Clear();
			if (Block.IsNullOrEmpty(block)) return;
			if (block.BlockID != BinBlockID.SoundStichs) return;

			foreach (var offset in block.Offsets)
			{
				br.BaseStream.Position = offset + 4;
				var size = br.ReadInt32();
				var end = br.BaseStream.Position + size;
				var stiches = new List<TStich>();
				var good = true;

				while (good && br.BaseStream.Position + 16 <= end)
				{
					var id = br.ReadUInt32();
					var length = br.ReadInt32();
					if (id != SoundStich.HeaderID || length != SoundStich.HeaderSize || br.BaseStream.Position + length + 8 > end) { good = false; break; }
					var header = br.ReadBytes(length);

					id = br.ReadUInt32();
					length = br.ReadInt32();
					if (id != SoundStich.SamplesID || length < 0 || br.BaseStream.Position + length > end) { good = false; break; }
					var samples = br.ReadBytes(length);

					var stich = new TStich() { Manager = this };
					good = stich.Read(header, samples) && BitConverter.ToUInt16(header, 0x06) == stiches.Count;
					if (good) stiches.Add(stich);
				}

				// every stich of a chunk is of one kind, and a kind is in one chunk
				good = good && br.BaseStream.Position == end && stiches.Count > 0 && stiches.All(_ => _.Type == stiches[0].Type) &&
					!this._kinds.ContainsValue(stiches[0].Type) && stiches.Select(_ => _.Key).Distinct().Count() == stiches.Count &&
					!stiches.Any(_ => this.Any(old => old.Key == _.Key));

				if (!good) continue;

				this._kinds[offset] = stiches[0].Type;
				foreach (var stich in stiches)
				{
					stich.SetName(KeyName(stich.Key));
					this.Add(stich);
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

			var collection = new TStich() { Manager = this };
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
