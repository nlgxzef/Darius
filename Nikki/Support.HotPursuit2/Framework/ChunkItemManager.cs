using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Exception;
using Nikki.Support.HotPursuit2.Class;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;



namespace Nikki.Support.HotPursuit2.Framework
{
	/// <summary>
	/// <see cref="Manager{T}"/> of whole items of Hot Pursuit 2 that are kept as the file has them: either every chunk
	/// of an ID is an item, or every child chunk of an ID inside such chunks. Until something changes, the chunks are
	/// written back as they were.
	/// </summary>
	public abstract class ChunkItemManager : Manager<ChunkItem>
	{
		#region Fields

		// the other child chunks of the parent chunks (ID and data after its padding), written before the items
		private readonly List<(uint ID, byte[] Data)> _others = new List<(uint ID, byte[] Data)>();

		#endregion

		#region Properties

		/// <summary>
		/// ID of the chunks of the items, or of the chunks holding them.
		/// </summary>
		public abstract BinBlockID ChunkID { get; }

		/// <summary>
		/// ID of the child chunks that are the items; 0 if the chunks of <see cref="ChunkID"/> are the items.
		/// </summary>
		protected virtual uint ItemID => 0;

		/// <summary>
		/// Name of an item that has no name in its data, followed by its index.
		/// </summary>
		protected abstract string RecordPrefix { get; }

		/// <summary>
		/// Longest name an item can have.
		/// </summary>
		protected virtual int MaxNameLength => 0x1F;

		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		public override GameINT GameINT => GameINT.HotPursuit2;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		public override string GameSTR => GameINT.HotPursuit2.ToString();

		/// <summary>
		/// Items are exported serialized only.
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
		public override Type CollectionType => typeof(ChunkItem);

		#endregion

		#region Main

		/// <summary>
		/// Initializes new instance of <see cref="ChunkItemManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		protected ChunkItemManager(Datamap db) : base(db)
		{
			this.Extender = 8;
			this.Alignment = Alignment.Default;
		}

		#endregion

		#region Item Content

		/// <summary>
		/// The name of an item as its data has it, or null if it has none.
		/// </summary>
		protected virtual string ReadName(ChunkItem item) => null;

		/// <summary>
		/// Writes a name into the data of an item, where the game reads it.
		/// </summary>
		internal virtual void WriteName(ChunkItem item, string name) { }

		/// <summary>
		/// What an item is, as far as it is known.
		/// </summary>
		internal virtual string Describe(ChunkItem item) => String.Empty;

		/// <summary>
		/// Reads the ASCII text at an offset of the data, up to its first 0 or the length given.
		/// </summary>
		protected static string GetString(byte[] data, int offset, int length)
		{
			if (offset < 0 || offset >= data.Length) return String.Empty;
			var result = new StringBuilder();
			for (int loop = offset; loop < Math.Min(data.Length, offset + length) && data[loop] != 0; ++loop)
			{
				result.Append((char)data[loop]);
			}
			return result.ToString();
		}

		/// <summary>
		/// Writes ASCII text at an offset of the data, filling the rest of the length given with 0.
		/// </summary>
		protected static void SetString(byte[] data, int offset, int length, string text)
		{
			if (offset < 0 || offset + length > data.Length) return;
			Array.Clear(data, offset, length);
			var bytes = Encoding.ASCII.GetBytes(text);
			Array.Copy(bytes, 0, data, offset, Math.Min(bytes.Length, length - 1));
		}

		/// <summary>
		/// Where the data of the first child chunk of an ID starts in a whole item, or -1. When aligned is true, the
		/// data starts 16 bytes aligned in the file, past the padding, as the game reads it.
		/// </summary>
		protected static int FindChild(ChunkItem item, uint id, bool aligned, out int length)
		{
			length = 0;
			var data = item.Data;
			for (int at = 8; at + 8 <= data.Length;)
			{
				var cid = BitConverter.ToUInt32(data, at);
				var size = BitConverter.ToInt32(data, at + 4);
				if (size < 0 || at + 8 + size > data.Length) return -1;
				if (cid == id)
				{
					var start = at + 8;
					if (aligned) start = (((item.Phase + start) + 15) & ~15) - item.Phase;
					length = at + 8 + size - start;
					return start;
				}
				at += 8 + size;
			}
			return -1;
		}

		#endregion

		#region Reading and Writing

		/// <summary>
		/// Assembles collection data into byte buffers.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		internal override void Assemble(BinaryWriter bw)
		{
			if (this.ItemID == 0)
			{
				foreach (var item in this)
				{
					// the game reads parts of the chunk 16 bytes aligned, so it keeps its place within 16 bytes
					WritePadding(bw, item.Phase);
					bw.Write(item.Data);
				}
				return;
			}

			if (this.Count == 0 && this._others.Count == 0) return;

			bw.Write((uint)this.ChunkID);
			bw.Write(-1);
			var start = bw.BaseStream.Position;
			foreach (var (id, data) in this._others) WriteAligned(bw, id, data);
			foreach (var item in this) WriteAligned(bw, item.ID, item.Data);
			var end = bw.BaseStream.Position;
			bw.BaseStream.Position = start - 4;
			bw.Write((int)(end - start));
			bw.BaseStream.Position = end;
		}

		/// <summary>
		/// Disassembles data into separate collections in this <see cref="ChunkItemManager"/>.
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
				var end = br.BaseStream.Position + size;

				if (this.ItemID == 0)
				{
					br.BaseStream.Position = offset;
					this.AddLoaded(new ChunkItem()
					{
						Manager = this,
						ID = (uint)this.ChunkID,
						Data = br.ReadBytes(size + 8),
						Phase = (int)(offset % 0x10),
					});
					continue;
				}

				while (br.BaseStream.Position + 8 <= end)
				{
					var id = br.ReadUInt32();
					var csize = br.ReadInt32();
					var cstart = br.BaseStream.Position;
					if (csize < 0 || cstart + csize > end) break;

					// the game reads the data of each child 16 bytes aligned, past the padding before it
					var aligned = Math.Min((cstart + 15) & ~15L, cstart + csize);
					br.BaseStream.Position = aligned;
					var data = br.ReadBytes((int)(cstart + csize - aligned));
					br.BaseStream.Position = cstart + csize;

					if (id == this.ItemID) this.AddLoaded(new ChunkItem() { Manager = this, ID = id, Data = data });
					else this._others.Add((id, data));
				}
			}
		}

		private void AddLoaded(ChunkItem item)
		{
			var name = this.ReadName(item);
			if (String.IsNullOrWhiteSpace(name) || name.Any(Char.IsWhiteSpace)) name = $"{this.RecordPrefix}_{this.Count}";

			// two items of one name are both kept; the later one is shown with a number after it
			if (this.Find(name) != null) name = this.UniqueName(name);
			item.SetNameWithoutCheck(name);
			this.Add(item);
		}

		private string UniqueName(string name)
		{
			int number = 1;
			while (this.Find($"{name}_{number}") != null) ++number;
			return $"{name}_{number}";
		}

		// A padding chunk that puts the next chunk at the place within 16 bytes given
		private static void WritePadding(BinaryWriter bw, int phase)
		{
			var gap = (int)((phase - bw.BaseStream.Position % 0x10 + 0x10) % 0x10);
			if (gap == 0) return;
			if (gap < 8) gap += 0x10;
			bw.Write(0u);
			bw.Write(gap - 8);
			bw.Write(new byte[gap - 8]);
		}

		// The game puts the data of a chunk 16 bytes aligned; the padding before it is part of the chunk
		private static void WriteAligned(BinaryWriter bw, uint id, byte[] data)
		{
			bw.Write(id);
			var start = bw.BaseStream.Position + 4;
			var padding = (int)(((start + 15) & ~15L) - start);
			bw.Write(padding + data.Length);
			for (int loop = 0; loop < padding; ++loop) bw.Write((byte)0x11); // the game's files fill it with 0x11
			bw.Write(data);
		}

		#endregion

		#region Collections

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

			if (cname.Contains(' '))
			{
				throw new ArgumentException("CollectionName cannot contain whitespace");
			}

			if (cname.Length > this.MaxNameLength)
			{
				throw new ArgumentLengthException(this.MaxNameLength);
			}

			if (cname.Any(_ => _ > 0x7F))
			{
				throw new ArgumentException("CollectionName can only have ASCII characters");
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
		/// <param name="serialized">Items are exported serialized only.</param>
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
		/// Imports collection from file provided and attempts to add it to the end of this <see cref="Manager{T}"/>.
		/// </summary>
		/// <param name="type">Type of serialization of a collection.</param>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public override void Import(SerializeType type, BinaryReader br)
		{
			var header = new SerializationHeader();
			header.Read(br);

			if (header.ID != BinBlockID.Nikki)
			{
				throw new Exception($"{this.Name} can only be imported from files Binarius exported");
			}

			if (header.Game != this.GameINT)
			{
				throw new Exception($"Stated game inside collection is {header.Game}, while should be {this.GameINT}");
			}

			if (header.Name != this.Name)
			{
				throw new Exception($"Imported collection is not a collection of type {this.Name}");
			}

			var collection = new ChunkItem() { Manager = this };
			collection.Deserialize(br);
			var index = this.IndexOf(collection.CollectionName);

			if (index == -1)
			{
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
