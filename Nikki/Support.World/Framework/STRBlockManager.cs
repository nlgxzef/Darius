using Nikki.Core;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Exception;
using Nikki.Support.World.Class;
using Nikki.Utils;
using System;
using System.IO;



namespace Nikki.Support.World.Framework
{
	/// <summary>
	/// A <see cref="Manager{T}"/> for <see cref="STRBlock"/> collections.
	/// </summary>
	public class STRBlockManager : Manager<STRBlock>
	{
		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		public override GameINT GameINT => GameINT.World;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		public override string GameSTR => GameINT.World.ToString();

		/// <summary>
		/// Name of this <see cref="STRBlockManager"/>.
		/// </summary>
		public override string Name => "STRBlocks";

		/// <summary>
		/// If true, manager can export and import non-serialized collection; otherwise, false.
		/// </summary>
		public override bool AllowsNoSerialization => true;

		/// <summary>
		/// True if this <see cref="Manager{T}"/> is read-only; otherwise, false.
		/// </summary>
		public override bool IsReadOnly => false;

		/// <summary>
		/// Indicates required alighment when this <see cref="STRBlockManager"/> is being serialized.
		/// </summary>
		public override Alignment Alignment { get; }

		/// <summary>
		/// Gets a collection and unit element type in this <see cref="STRBlockManager"/>.
		/// </summary>
		public override Type CollectionType => typeof(STRBlock);

		/// <summary>
		/// Initializes new instance of <see cref="STRBlockManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public STRBlockManager(Datamap db) : base(db)
		{
			this.Extender = 5;
			this.Alignment = Alignment.Default;
		}

		/// <summary>
		/// Assembles collection data into byte buffers.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		internal override void Assemble(BinaryWriter bw)
		{
			if (this.Count == 0) return;

			foreach (var collection in this)
			{

				bw.GeneratePadding(this.Alignment);
				collection.Assemble(bw);

			}
		}

		/// <summary>
		/// Assembles the <see cref="STRBlock"/> at the index given where it was read, within 16 bytes.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		/// <param name="index">Index of the <see cref="STRBlock"/> to write.</param>
		/// <param name="position">Where the <see cref="STRBlock"/> was.</param>
		internal void AssembleSTR(BinaryWriter bw, int index, long position)
		{
			if (index >= this.Count) return;

			bw.AlignTo(position);
			this[index].Assemble(bw);
		}

		/// <summary>
		/// Disassembles data into separate collections in this <see cref="STRBlockManager"/>.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		/// <param name="block"><see cref="Block"/> with offsets.</param>
		internal override void Disassemble(BinaryReader br, Block block)
		{
			if (Block.IsNullOrEmpty(block)) return;
			if (block.BlockID != BinBlockID.STRBlocks) return;

			this.Capacity = block.Offsets.Count;

			for (int loop = 0; loop < block.Offsets.Count; ++loop)
			{

				br.BaseStream.Position = block.Offsets[loop];
				var collection = new STRBlock(br, this);

				try { this.Add(collection); }
				catch { } // skip if exists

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

			if (!cname.Equals(STRBlock.RequiredName, StringComparison.OrdinalIgnoreCase))
			{

				throw new ArgumentException($"String blocks of NFS World cannot be renamed: the game reads a language file as it is only while its block is named {STRBlock.RequiredName}");

			}

			if (cname.Contains(" "))
			{

				throw new ArgumentException("CollectionName cannot contain whitespace");

			}

			if (cname.Length > STRBlock.MaxCNameLength)
			{

				throw new ArgumentLengthException(STRBlock.MaxCNameLength);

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
		/// <param name="serialized">True if collection exported should be serialized; 
		/// false otherwise.</param>
		public override void Export(string cname, BinaryWriter bw, bool serialized = true)
		{
			var index = this.IndexOf(cname);

			if (index == -1)
			{

				throw new Exception($"Collection named {cname} does not exist");

			}
			else
			{

				if (serialized) this[index].Serialize(bw);
				else this[index].Assemble(bw);

			}
		}

		/// <summary>
		/// Imports collection from file provided and attempts to add it to the end of 
		/// this <see cref="Manager{T}"/> in case it does not exist.
		/// </summary>
		/// <param name="type">Type of serialization of a collection.</param>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public override void Import(SerializeType type, BinaryReader br)
		{
			var position = br.BaseStream.Position;
			var header = new SerializationHeader();
			header.Read(br);

			var collection = new STRBlock();

			if (header.ID != BinBlockID.Nikki)
			{

				br.BaseStream.Position = position;
				collection.Disassemble(br);

			}
			else
			{

				if (header.Game != this.GameINT)
				{

					throw new Exception($"Stated game inside collection is {header.Game}, while should be {this.GameINT}");

				}

				if (header.Name != this.Name)
				{

					throw new Exception($"Imported collection is not a collection of type {this.Name}");

				}

				collection.Deserialize(br);

			}

			if (!collection.CollectionName.Equals(STRBlock.RequiredName, StringComparison.OrdinalIgnoreCase))
			{

				throw new ArgumentException($"String blocks of NFS World must be named {STRBlock.RequiredName}, while the imported one is named {collection.CollectionName}");

			}

			var index = this.IndexOf(collection);

			if (index == -1)
			{

				collection.Manager = this;
				this.Add(collection);

			}
			else
			{

				switch (type)
				{
					case SerializeType.Negate:
						break;

					case SerializeType.Override:
						collection.Manager = this;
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
