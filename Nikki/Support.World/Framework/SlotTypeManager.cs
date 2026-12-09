using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Enum;
using Nikki.Support.World.Class;
using Nikki.Utils;
using System;
using System.IO;



namespace Nikki.Support.World.Framework
{
	/// <summary>
	/// A <see cref="Manager{T}"/> for <see cref="SlotType"/> collections.
	/// </summary>
	public class SlotTypeManager : Manager<SlotType>
	{
		private bool _is_read_only = true;

		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		public override GameINT GameINT => GameINT.World;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		public override string GameSTR => GameINT.World.ToString();

		/// <summary>
		/// Name of this <see cref="SlotTypeManager"/>.
		/// </summary>
		public override string Name => "SlotTypes";

		/// <summary>
		/// If true, manager can export and import non-serialized collection; otherwise, false.
		/// </summary>
		public override bool AllowsNoSerialization => false;

		/// <summary>
		/// True if this <see cref="Manager{T}"/> is read-only; otherwise, false.
		/// </summary>
		public override bool IsReadOnly => this._is_read_only;

		/// <summary>
		/// Indicates required alighment when this <see cref="SlotTypeManager"/> is being serialized.
		/// </summary>
		public override Alignment Alignment { get; }

		/// <summary>
		/// Gets a collection and unit element type in this <see cref="SlotTypeManager"/>.
		/// </summary>
		public override Type CollectionType => typeof(SlotType);

		/// <summary>
		/// Initializes new instance of <see cref="SlotTypeManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public SlotTypeManager(Datamap db) : base(db)
		{
			this.Extender = 0;
			this.Alignment = Alignment.Default;
		}

		/// <summary>
		/// Assembles collection data into byte buffers.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		internal override void Assemble(BinaryWriter bw)
		{
			if (this.Count == 0) return;

			// a new file gets the three blocks in the order GlobalC has them
			this.AssembleAnimHookup(bw, 0);
			this.AssembleAnimHide(bw);
			this.AssembleSlotTypes(bw, bw.BaseStream.Position);
		}

		/// <summary>
		/// Writes the animation of each slot (CarInfoAnimHookup), padded to 4 bytes, starting where <paramref name="position"/>
		/// starts within 16 bytes.
		/// </summary>
		internal void AssembleAnimHookup(BinaryWriter bw, long position)
		{
			if (this.Count == 0) return;

			bw.AlignTo(position);

			var dif = 4 - this.Count % 4;
			if (dif == 4) dif = 0;

			bw.WriteEnum(BinBlockID.CarInfoAnimHookup);
			bw.Write(this.Count + dif);

			foreach (var collection in this)
			{

				bw.WriteEnum(collection.PrimaryAnimation);

			}

			bw.WriteBytes(0, dif);
		}

		/// <summary>
		/// Writes the slots hidden by open and closed animations (CarInfoAnimHideup), none, as GlobalC has it; only a new file
		/// needs it, an existing one keeps its own.
		/// </summary>
		internal void AssembleAnimHide(BinaryWriter bw)
		{
			bw.WriteEnum(BinBlockID.CarInfoAnimHideup);
			bw.Write(0x100);
			for (int loop = 0; loop < 0x40; ++loop) bw.Write(0xFFFFFFFF);
		}

		/// <summary>
		/// Writes the slot types and the slot overrides (SlotTypes), starting where <paramref name="position"/> starts within
		/// 16 bytes.
		/// </summary>
		internal void AssembleSlotTypes(BinaryWriter bw, long position)
		{
			if (this.Count == 0) return;

			bw.AlignTo(position);

			// Precalculate size
			var manager = this.Database.GetManager(typeof(SlotOverrideManager)) as SlotOverrideManager;
			var size = this.Count * SlotType.BaseClassSize;
			size += manager.Count * SlotOverride.BaseClassSize;

			bw.WriteEnum(BinBlockID.SlotTypes);
			bw.Write(size);

			// Write SlotTypes
			foreach (var collection in this)
			{

				collection.Assemble(bw);

			}

			// Write CarSlotInfos
			foreach (var collection in manager)
			{

				collection.Assemble(bw);

			}
		}

		/// <summary>
		/// Disassembles data into separate collections in this <see cref="SlotTypeManager"/>.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		/// <param name="block"><see cref="Block"/> with offsets.</param>
		internal override void Disassemble(BinaryReader br, Block block)
		{
			if (Block.IsNullOrEmpty(block)) return;
			if (block.BlockID != BinBlockID.SlotTypes) return;

			this._is_read_only = false;

			for (int loop = 0; loop < block.Offsets.Count; ++loop)
			{

				br.BaseStream.Position = block.Offsets[loop] + 4;
				var size = br.ReadInt32();

				if (size < SlotType.NameTableSize)
				{

					throw new InvalidDataException("SlotTypes block is corrupted or has invalid data");

				}

				var count = SlotType.NameTableSize / SlotType.BaseClassSize;
				this.Capacity += count;
				SlotType.Index = 0; // reset

				for (int i = 0; i < count; ++i)
				{

					var collection = new SlotType(br, this);

					try { this.Add(collection); }
					catch { } // skip if exists

				}

			}

			this._is_read_only = true;
		}

		/// <summary>
		/// Checks whether CollectionName provided allows creation of a new collection.
		/// </summary>
		/// <param name="cname">CollectionName to check.</param>
		internal override void CreationCheck(string cname)
		{
			throw new ArgumentException("CollectionName of SlotTypes cannot be changed");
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
				else throw new NotSupportedException("Collection supports only serialization and no plain export");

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

			var collection = new SlotType();

			if (header.ID != BinBlockID.Nikki)
			{

				throw new Exception($"Missing serialized header in the imported collection");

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

			var index = this.IndexOf(collection);

			if (index == -1)
			{

				this._is_read_only = false;
				++this.Capacity;
				collection.Manager = this;
				this.Add(collection);
				this._is_read_only = true;

			}
			else
			{

				switch (type)
				{
					case SerializeType.Negate:
						break;

					case SerializeType.Override:
					case SerializeType.Synchronize:
						collection.Manager = this;
						this.Replace(collection, index);
						break;

					default:
						break;
				}

			}
		}
	}
}
