using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Exception;
using Nikki.Support.HotPursuit2.Class;
using Nikki.Utils;
using System;
using System.IO;



namespace Nikki.Support.HotPursuit2.Framework
{
	/// <summary>
	/// A <see cref="Manager{T}"/> for the <see cref="TPKBlock"/> texture packs of Hot Pursuit 2. Every pack is
	/// written where the file had it, so the chunks around it keep their order.
	/// </summary>
	public class TPKBlockManager : Manager<TPKBlock>
	{
		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		public override GameINT GameINT => GameINT.HotPursuit2;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		public override string GameSTR => GameINT.HotPursuit2.ToString();

		/// <summary>
		/// Name of this <see cref="TPKBlockManager"/>.
		/// </summary>
		public override string Name => "TPKBlocks";

		/// <summary>
		/// If true, manager can export and import non-serialized collection; otherwise, false.
		/// </summary>
		public override bool AllowsNoSerialization => true;

		/// <summary>
		/// True if this <see cref="Manager{T}"/> is read-only; otherwise, false.
		/// </summary>
		public override bool IsReadOnly => false;

		/// <summary>
		/// Indicates required alignment when this <see cref="TPKBlockManager"/> is being serialized.
		/// </summary>
		public override Alignment Alignment { get; }

		/// <summary>
		/// Gets a collection type of this <see cref="TPKBlockManager"/>.
		/// </summary>
		public override Type CollectionType => typeof(TPKBlock);

		/// <summary>
		/// Initializes new instance of <see cref="TPKBlockManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public TPKBlockManager(Datamap db) : base(db)
		{
			this.Extender = 1;
			this.Alignment = new Alignment(0x80, Alignment.AlignmentType.Modular);
		}

		/// <summary>
		/// Writes every pack, each one 0x80 aligned.
		/// </summary>
		internal override void Assemble(BinaryWriter bw)
		{
			foreach (var collection in this) this.Write(bw, collection, out _);
		}

		/// <summary>
		/// Writes one pack, 0x80 aligned, with a padding chunk before it if it needs one.
		/// </summary>
		internal void Write(BinaryWriter bw, TPKBlock collection, out long offset)
		{
			if ((bw.BaseStream.Position & 0x7F) != 0) bw.GeneratePadding(this.Alignment);
			offset = bw.BaseStream.Position;
			collection.Assemble(bw);
		}

		/// <summary>
		/// Reads the packs at the offsets of the block.
		/// </summary>
		internal override void Disassemble(BinaryReader br, Block block)
		{
			if (Block.IsNullOrEmpty(block)) return;

			this.Capacity = block.Offsets.Count;

			foreach (var offset in block.Offsets)
			{
				br.BaseStream.Position = offset;
				var collection = new TPKBlock(br, this);

				// Two packs of a file may have the same name; the second gets a number so both can be edited
				var name = collection.CollectionName;
				for (int i = 2; this.Find(collection.CollectionName) != null; ++i) collection.CollectionName = $"{name}_{i}";

				this.Add(collection);
			}
		}

		/// <summary>
		/// Checks whether CollectionName provided allows creation of a new collection.
		/// </summary>
		internal override void CreationCheck(string cname)
		{
			if (String.IsNullOrWhiteSpace(cname)) throw new ArgumentNullException("CollectionName cannot be null, empty or whitespace");
			if (cname.Contains(" ")) throw new ArgumentException("CollectionName cannot contain whitespace");
			if (cname.Length > 0x0F) throw new ArgumentLengthException(0x0F);
			if (this.Find(cname) != null) throw new CollectionExistenceException(cname);
		}

		/// <summary>
		/// Exports a pack: serialized, or as its chunks.
		/// </summary>
		public override void Export(string cname, BinaryWriter bw, bool serialized = true)
		{
			var collection = this.Find(cname) ?? throw new Exception($"Collection named {cname} does not exist");
			if (serialized) collection.Serialize(bw);
			else collection.Assemble(bw);
		}

		/// <summary>
		/// Imports a pack: serialized, or as chunks (the first 0xB0300001 found).
		/// </summary>
		public override void Import(SerializeType type, BinaryReader br)
		{
			var position = br.BaseStream.Position;
			var header = new SerializationHeader();
			header.Read(br);

			var collection = new TPKBlock() { Manager = this };

			if (header.ID != BinBlockID.Nikki)
			{
				br.BaseStream.Position = position;

				while (br.BaseStream.Position + 8 <= br.BaseStream.Length)
				{
					var offset = br.BaseStream.Position;
					var id = br.ReadUInt32();
					var size = br.ReadInt32();

					if (id == TPKBlock.PackID)
					{
						br.BaseStream.Position = offset;
						collection.Disassemble(br);
						break;
					}

					br.BaseStream.Position = offset + 8 + size;
				}

				foreach (Texture texture in collection.Textures) texture.PixelsChanged = true;
				collection.FileOffset = -1;
			}
			else
			{
				if (header.Game != this.GameINT) throw new Exception($"Stated game inside collection is {header.Game}, while should be {this.GameINT}");
				if (header.Name != this.Name) throw new Exception($"Imported collection is not a collection of type {this.Name}");
				collection.Deserialize(br);
			}

			var index = this.IndexOf(collection);

			if (index == -1)
			{
				this.Add(collection);
			}
			else
			{
				switch (type)
				{
					case SerializeType.Override:
						this.Replace(collection, index);
						break;

					case SerializeType.Synchronize:
						this[index].Synchronize(collection);
						break;

					default:
						break;
				}
			}
		}
	}
}
