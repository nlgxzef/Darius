using CoreExtensions.IO;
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
	/// A <see cref="Manager{T}"/> for <see cref="EventSequence"/> collections, all kept in one BCHUNK_CARP_EVENT_SEQUENCES
	/// block (0x8003B810) of GlobalB, as in Undercover.
	/// </summary>
	public class EventSequenceManager : Manager<Undercover.Class.EventSequence>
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
		/// Name of this <see cref="EventSequenceManager"/>.
		/// </summary>
		public override string Name => "EventSequence";

		/// <summary>
		/// If true, manager can export and import non-serialized collection; otherwise, false.
		/// </summary>
		public override bool AllowsNoSerialization => true;

		/// <summary>
		/// True if this <see cref="Manager{T}"/> is read-only; otherwise, false.
		/// </summary>
		public override bool IsReadOnly => false;

		/// <summary>
		/// Indicates required alighment when this <see cref="EventSequenceManager"/> is being serialized.
		/// </summary>
		public override Alignment Alignment { get; }

		/// <summary>
		/// Gets a collection and unit element type in this <see cref="EventSequenceManager"/>.
		/// </summary>
		public override Type CollectionType => typeof(EventSequence);

		/// <summary>
		/// Initializes new instance of <see cref="EventSequenceManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public EventSequenceManager(Datamap db) : base(db)
		{
			this.Extender = 50;
			this.Alignment = Alignment.Default;
		}

		/// <summary>
		/// Assembles collection data into byte buffers.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		internal override void Assemble(BinaryWriter bw) => this.AssembleBlock(bw, 0);

		/// <summary>
		/// Writes all sequences in one block, starting where <paramref name="position"/> starts within 16 bytes, as NFS World's
		/// GlobalB has it; nothing when there are none.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		/// <param name="position">Where the block starts or started, of which only the place within 16 bytes counts.</param>
		internal void AssembleBlock(BinaryWriter bw, long position)
		{
			if (this.Count == 0) return;

			bw.AlignTo(position);
			bw.WriteEnum(BinBlockID.EventSequence);
			bw.Write(-1);
			var start = bw.BaseStream.Position;

			foreach (var collection in this) collection.Assemble(bw);

			var end = bw.BaseStream.Position;
			bw.BaseStream.Position = start - 4;
			bw.Write((int)(end - start));
			bw.BaseStream.Position = end;
		}

		/// <summary>
		/// Disassembles data into separate collections in this <see cref="EventSequenceManager"/>.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		/// <param name="block"><see cref="Block"/> with offsets.</param>
		internal override void Disassemble(BinaryReader br, Block block)
		{
			// the sequences learn the field types of each event in a table all games share, so one file at a time
			lock (Undercover.Framework.EventSequenceManager._type_learning)
			{

				this.Capacity = 0;
				if (Block.IsNullOrEmpty(block)) return;
				if (block.BlockID != BinBlockID.EventSequence) return;

				var reader = br as EndiannessAwareBinaryReader ?? new EndiannessAwareBinaryReader(br.BaseStream);

				for (int loop = 0; loop < block.Offsets.Count; ++loop)
				{

					reader.BaseStream.Position = block.Offsets[loop] + 4;
					var size = reader.ReadInt32();
					var start = reader.BaseStream.Position;

					while (reader.BaseStream.Position + 8 <= start + size)
					{

						this.Add(new EventSequence(reader, this));

					}

				}

				this.Capacity = this.Count;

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

			var collection = new EventSequence() { Manager = this };

			lock (Undercover.Framework.EventSequenceManager._type_learning)
			{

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
					case SerializeType.Negate:
						break;

					case SerializeType.Synchronize:
					case SerializeType.Override:
						this.Replace(collection, index);
						break;

					default:
						break;
				}

			}
		}
	}
}
