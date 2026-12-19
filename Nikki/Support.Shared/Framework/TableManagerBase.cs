using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Exception;
using Nikki.Support.Shared.Class;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;



namespace Nikki.Support.Shared.Framework
{
	/// <summary>
	/// A manager of the records of a table chunk, as its records see it.
	/// </summary>
	public interface ITableManager
	{
		/// <summary>
		/// Game to which the manager belongs to.
		/// </summary>
		GameINT GameINT { get; }

		/// <summary>
		/// Name of the manager.
		/// </summary>
		string Name { get; }

		/// <summary>
		/// Throws if a record cannot have the name given.
		/// </summary>
		void CheckName(string cname);
	}

	/// <summary>
	/// A table chunk the database loader and saver handle by its ID.
	/// </summary>
	internal interface ITableChunk
	{
		BinBlockID ChunkID { get; }
		bool HasData { get; }
		void Read(BinaryReader br, Block block);
		void Write(BinaryWriter bw);
	}

	/// <summary>
	/// A manager of a table chunk: optional header bytes, records 16 bytes aligned or not, and bytes after them.
	/// Everything it does not show is written back as the file had it.
	/// </summary>
	public abstract class TableManagerBase<TRecord> : Manager<TRecord>, ITableManager, ITableChunk where TRecord : TableRecord, new()
	{
		#region Fields

		// further chunks of this ID, written back as they are
		private readonly List<byte[]> _unread = new List<byte[]>();
		private byte[] _header;
		private byte[] _tail = Array.Empty<byte>();
		private bool _loaded;
		private bool _filling;

		#endregion

		#region Properties

		/// <summary>
		/// ID of the chunk of the table.
		/// </summary>
		public abstract BinBlockID ChunkID { get; }

		/// <summary>
		/// True if records start at the first 16 bytes aligned position after the header; the padding is filled with 0x11.
		/// </summary>
		protected virtual bool AlignRecords => true;

		/// <summary>
		/// True if the header starts at the first 16 bytes aligned position of the chunk; the padding is filled with 0x11.
		/// </summary>
		protected virtual bool AlignHeader => false;

		/// <summary>
		/// Number of bytes before the records.
		/// </summary>
		protected virtual int HeaderSize => 0;

		/// <summary>
		/// Offset of an int32 number of records in the header, or -1 if the size of the chunk gives the number.
		/// </summary>
		protected virtual int CountOffset => -1;

		/// <summary>
		/// True if the game expects exactly as many records as there are: none can be added or removed.
		/// </summary>
		protected virtual bool FixedCount => false;

		/// <summary>
		/// Most records the game can use.
		/// </summary>
		protected virtual int MaxCount => Int32.MaxValue;

		/// <summary>
		/// Name of a record read from the file that has no name in its data, followed by its index.
		/// </summary>
		protected abstract string RecordPrefix { get; }

		/// <summary>
		/// Whether this manager allows saving of collections without serialization.
		/// </summary>
		public override bool AllowsNoSerialization => true;

		/// <summary>
		/// True if this manager is read-only, otherwise false.
		/// </summary>
		public override bool IsReadOnly => this.FixedCount && !this._filling;

		/// <summary>
		/// Alignment of this manager.
		/// </summary>
		public override Alignment Alignment => Alignment.Default;

		/// <summary>
		/// Gets a collection type of this manager.
		/// </summary>
		public override Type CollectionType => typeof(TRecord);

		/// <summary>
		/// True if there is anything to write.
		/// </summary>
		public bool HasData => this._loaded || this.Count > 0 || this._unread.Count > 0;

		private int RecordSize => new TRecord().RecordSize;

		#endregion

		#region Main

		/// <summary>
		/// Initializes new instance of <see cref="TableManagerBase{TRecord}"/>.
		/// </summary>
		/// <param name="db"><see cref="FileBase"/> to which this manager belongs to.</param>
		protected TableManagerBase(FileBase db) : base(db)
		{
			this.Extender = 8;
		}

		#endregion

		#region Methods

		void ITableManager.CheckName(string cname) => this.CreationCheck(cname);

		void ITableChunk.Read(BinaryReader br, Block block) => this.Disassemble(br, block);

		void ITableChunk.Write(BinaryWriter bw) => this.Assemble(bw);

		/// <summary>
		/// Assembles collection data into byte buffers.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		internal override void Assemble(BinaryWriter bw)
		{
			if (this._loaded || this.Count > 0)
			{
				if (this.Count > this.MaxCount)
				{
					throw new InvalidDataException($"{this.Name} has {this.Count} records; the game can use at most {this.MaxCount}");
				}

				bw.Write((uint)this.ChunkID);
				bw.Write(-1);
				var start = bw.BaseStream.Position;

				if (this.AlignHeader) while (bw.BaseStream.Position % 0x10 != 0) bw.Write((byte)0x11);
				var header = this._header ?? new byte[this.HeaderSize];
				if (this.CountOffset >= 0)
				{
					header = (byte[])header.Clone();
					BitConverter.GetBytes(this.Count).CopyTo(header, this.CountOffset);
				}

				bw.Write(header);
				if (this.AlignRecords) while (bw.BaseStream.Position % 0x10 != 0) bw.Write((byte)0x11);
				foreach (var record in this) bw.Write(record.Data);
				bw.Write(this._tail);

				var end = bw.BaseStream.Position;
				bw.BaseStream.Position = start - 4;
				bw.Write((int)(end - start));
				bw.BaseStream.Position = end;
			}

			foreach (var chunk in this._unread) bw.Write(chunk);
		}

		/// <summary>
		/// Disassembles data into separate collections in this <see cref="TableManagerBase{TRecord}"/>.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		/// <param name="block"><see cref="Block"/> with offsets.</param>
		internal override void Disassemble(BinaryReader br, Block block)
		{
			if (Block.IsNullOrEmpty(block)) return;
			if (block.BlockID != this.ChunkID) return;

			foreach (var offset in block.Offsets)
			{
				br.BaseStream.Position = offset + 4;
				var size = br.ReadInt32();

				if (this._loaded || !this.ReadTable(br, br.BaseStream.Position + size))
				{
					// a second chunk, or one that is not a table, is kept as it is
					br.BaseStream.Position = offset;
					this._unread.Add(br.ReadBytes(size + 8));
				}
			}
		}

		private bool ReadTable(BinaryReader br, long end)
		{
			if (end > br.BaseStream.Length) return false;

			var start = br.BaseStream.Position;
			if (this.AlignHeader) br.BaseStream.Position += (0x10 - br.BaseStream.Position % 0x10) % 0x10;
			if (br.BaseStream.Position + this.HeaderSize > end) return false;
			var header = br.ReadBytes(this.HeaderSize);

			if (this.AlignRecords) br.BaseStream.Position += (0x10 - br.BaseStream.Position % 0x10) % 0x10;
			if (br.BaseStream.Position > end) return false;

			// a record size of 0 means the whole chunk after the header is one record
			var size = this.RecordSize;
			if (size == 0) size = (int)(end - br.BaseStream.Position);
			long count = this.RecordSize == 0 ? 1 : this.CountOffset >= 0
				? BitConverter.ToInt32(header, this.CountOffset)
				: (end - br.BaseStream.Position) / size;

			if (count < 0 || br.BaseStream.Position + count * size > end) return false;

			var records = new List<TRecord>((int)count);
			for (int loop = 0; loop < count; ++loop)
			{
				var record = new TRecord() { Manager = this };
				record.Load(br.ReadBytes(size));
				records.Add(record);
			}

			this._header = header;
			this._tail = br.ReadBytes((int)(end - br.BaseStream.Position));
			this._loaded = true;

			this._filling = true;
			try
			{
				this.Capacity += records.Count;
				for (int loop = 0; loop < records.Count; ++loop)
				{
					var record = records[loop];
					var name = record.NameFromData(loop);
					if (String.IsNullOrWhiteSpace(name) || name.Any(Char.IsWhiteSpace)) name = $"{this.RecordPrefix}_{loop}";
					record.SetNameWithoutCheck(this.UniqueName(name));
					this.Add(record);
				}
			}
			finally
			{
				this._filling = false;
			}

			return true;
		}

		/// <summary>
		/// The name given if no record has it, otherwise the name with the first free number after it.
		/// </summary>
		protected string UniqueName(string name)
		{
			if (this.Find(name) is null) return name;
			int number = 1;
			while (this.Find($"{name}_{number}") != null) ++number;
			return $"{name}_{number}";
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

			if (cname.Any(Char.IsWhiteSpace))
			{
				throw new ArgumentException("CollectionName cannot contain whitespace");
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

			if (serialized) this[index].Serialize(bw);
			else bw.Write(this[index].Data);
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

			var collection = new TRecord();

			if (header.ID == BinBlockID.Nikki)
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
			else
			{
				// a record as the file has it, named from its own data
				br.BaseStream.Position = position;
				var data = collection.RecordSize == 0
					? br.ReadBytes((int)(br.BaseStream.Length - position))
					: br.ReadBytes(collection.RecordSize);
				if (collection.RecordSize > 0 && data.Length != collection.RecordSize) throw new InvalidDataException($"A record of {this.Name} has 0x{collection.RecordSize:X} bytes");
				collection.Load(data);

				var name = collection.NameFromData(this.Count);
				if (String.IsNullOrWhiteSpace(name) || name.Any(Char.IsWhiteSpace)) name = this.UniqueName($"{this.RecordPrefix}_{this.Count}");
				collection.SetNameWithoutCheck(name);
			}

			collection.Manager = this;
			var index = this.IndexOf(collection.CollectionName);

			if (index == -1)
			{
				if (this.FixedCount)
				{
					throw new Exception($"{this.Name} has a fixed number of records: {collection.CollectionName} can only replace a record of the same name");
				}

				this.Add(collection);
			}
			else if (type != SerializeType.Negate)
			{
				this.Replace(collection, index);
			}
		}

		#endregion
	}
}
