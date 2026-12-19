using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Exception;
using Nikki.Support.MostWanted.Class;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;



namespace Nikki.Support.MostWanted.Framework
{
	/// <summary>
	/// A <see cref="Manager{T}"/> for the <see cref="IceShake"/> (camera shake tracks, chunk 0x0003B211), which
	/// LoadCameraShakes reads. Every shake is written in one chunk, where the file had its first one; a chunk that is
	/// not as the game reads it is kept as it is.
	/// </summary>
	public class IceShakeManager : Manager<IceShake>
	{
		// chunks that are kept as they are, by where they are in the file read
		private readonly HashSet<long> _kept = new HashSet<long>();

		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		public override GameINT GameINT => GameINT.MostWanted;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		public override string GameSTR => GameINT.MostWanted.ToString();

		/// <summary>
		/// Name of this manager.
		/// </summary>
		public override string Name => "IceShakes";

		/// <summary>
		/// Shakes are always exported serialized.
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
		public override Type CollectionType => typeof(IceShake);

		/// <summary>
		/// Initializes new instance of <see cref="IceShakeManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public IceShakeManager(Datamap db) : base(db)
		{
			this.Extender = 4;
			this.Alignment = new Alignment(0x10, Alignment.AlignmentType.Modular);
		}

		/// <summary>
		/// Throws if a shake cannot be named so.
		/// </summary>
		/// <param name="cname">CollectionName to check.</param>
		public void CheckName(string cname)
		{
			if (String.IsNullOrWhiteSpace(cname))
			{
				throw new ArgumentNullException("CollectionName cannot be null, empty or whitespace");
			}

			if (cname.Length >= IceShake.NameSize)
			{
				throw new ArgumentException($"CollectionName cannot be longer than {IceShake.NameSize - 1} characters");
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
		/// Writes every shake in one chunk.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		internal override void Assemble(BinaryWriter bw)
		{
			var written = false;
			this.AssembleRest(bw, ref written);
		}

		/// <summary>
		/// Writes the shakes where the file had a chunk of them.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		/// <param name="offset">Where the file had the chunk.</param>
		/// <param name="written">Whether the shakes were written already.</param>
		/// <returns>False if the chunk of the file is kept as it is.</returns>
		internal bool AssembleNext(BinaryWriter bw, long offset, ref bool written)
		{
			if (this._kept.Contains(offset)) return false;
			if (written) return true;

			written = true;
			if (this.Count > 0)
			{
				bw.GenerateAlignment(offset, BinBlockID.ICECameras);
				this.WriteChunk(bw);
			}

			return true;
		}

		/// <summary>
		/// Writes the shakes if the file had no chunk of them.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		/// <param name="written">Whether the shakes were written already.</param>
		internal void AssembleRest(BinaryWriter bw, ref bool written)
		{
			if (written || this.Count == 0) return;
			written = true;
			bw.GeneratePadding(this.Alignment);
			this.WriteChunk(bw);
		}

		private void WriteChunk(BinaryWriter bw)
		{
			var start = bw.BaseStream.Position;
			bw.WriteEnum(BinBlockID.ICECameras);
			bw.Write(0);
			bw.Write(this.Count);
			foreach (var shake in this) shake.Assemble(bw);

			var end = bw.BaseStream.Position;
			bw.BaseStream.Position = start + 4;
			bw.Write((int)(end - start - 8));
			bw.BaseStream.Position = end;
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
			if (block.BlockID != BinBlockID.ICECameras) return;

			foreach (var offset in block.Offsets)
			{
				br.BaseStream.Position = offset + 4;
				var size = br.ReadInt32();
				var end = br.BaseStream.Position + size;
				var shakes = new List<IceShake>();
				var good = size >= 4;

				if (good)
				{
					var count = br.ReadInt32();
					for (int i = 0; good && i < count; ++i)
					{
						var shake = new IceShake() { Manager = this };
						good = shake.Read(br, end);
						if (good) shakes.Add(shake);
					}
				}

				// a chunk the game reads otherwise, or with a name another one has, is kept as it is
				good = good && br.BaseStream.Position == end && shakes.Select(_ => _.CollectionName).Distinct().Count() == shakes.Count &&
					!shakes.Any(_ => this.Find(_.CollectionName) != null);

				if (good) foreach (var shake in shakes) this.Add(shake);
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

			var collection = new IceShake() { Manager = this };
			collection.Deserialize(br);

			var index = this.IndexOf(collection);

			if (index == -1) this.Add(collection);
			else if (type != SerializeType.Negate) this.Replace(collection, index);
		}
	}
}
