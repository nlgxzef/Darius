using CoreExtensions.Conversions;
using CoreExtensions.IO;
using CoreExtensions.Text;
using Nikki.Core;
using Nikki.Reflection;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Exception;
using Nikki.Support.World.Framework;
using Nikki.Support.Shared.Parts.STRParts;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;

namespace Nikki.Support.World.Class
{
	/// <summary>
	/// <see cref="STRBlock"/> is a collection of language strings, hashes and labels.
	/// </summary>
	public class STRBlock : Shared.Class.STRBlock
	{
		#region Fields

		private string _collection_name;
		private List<StringRecord> _stringinfo;

		// the texts in the order they were read, their length and what followed them in the block
		private List<StringRecord> _textOrder = new List<StringRecord>();
		private int _textLength = -1;
		private byte[] _tail;

		/// <summary>
		/// Size of the header of the block: the count, the two offsets and the name.
		/// </summary>
		public const int HeaderSize = 0x1C;

		/// <summary>
		/// The only name a <see cref="STRBlock"/> can have: NFS World loads a language file as it is only while its string
		/// block is named so, and deciphers it otherwise, so the block cannot be renamed.
		/// </summary>
		public const string RequiredName = "Global";

		/// <summary>
		/// Maximum length of the CollectionName.
		/// </summary>
		public const int MaxCNameLength = 0xF;

		/// <summary>
		/// Offset of the CollectionName in the data.
		/// </summary>
		public const int CNameOffsetAt = 0x14;

		/// <summary>
		/// Base size of a unit collection.
		/// </summary>
		public const int BaseClassSize = -1;

		#endregion

		#region Properties

		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override GameINT GameINT => GameINT.World;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override string GameSTR => GameINT.World.ToString();

		/// <summary>
		/// Manager to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public STRBlockManager Manager { get; set; }

		/// <summary>
		/// Collection name of the variable.
		/// </summary>
		[ReadOnly(true)]
		[Category("Main")]
		public override string CollectionName
		{
			get => this._collection_name;
			set
			{
				this.Manager?.CreationCheck(value);
				this._collection_name = value;
			}
		}

		/// <summary>
		/// Binary memory hash of the collection name.
		/// </summary>
		[Category("Main")]
		[TypeConverter(typeof(HexConverter))]
		public override uint BinKey => this._collection_name.BinHash();

		/// <summary>
		/// Vault memory hash of the collection name.
		/// </summary>
		[Category("Main")]
		[TypeConverter(typeof(HexConverter))]
		public override uint VltKey => this._collection_name.VltHash();

		/// <summary>
		/// Length of the string information array.
		/// </summary>
		[Category("Primary")]
		public override int StringRecordCount => this._stringinfo.Count;

		internal override Charset Charset => this.Manager?.Database?.Charset;

		#endregion

		#region Main

		/// <summary>
		/// Initializes new instance of <see cref="STRBlock"/>.
		/// </summary>
		public STRBlock() => this._stringinfo = new List<StringRecord>();

		/// <summary>
		/// Initializes new instance of <see cref="STRBlock"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="STRBlockManager"/> to which this instance belongs to.</param>
		public STRBlock(string CName, STRBlockManager manager) : this()
		{
			this.Manager = manager;
			this.CollectionName = CName;
			CName.BinHash();
		}

		/// <summary>
		/// Initializes new instance of <see cref="STRBlock"/>.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read text data with.</param>
		/// <param name="manager"><see cref="STRBlockManager"/> to which this instance belongs to.</param>
		public STRBlock(BinaryReader br, STRBlockManager manager) : this()
		{
			this.Manager = manager;
			this.Disassemble(br);
		}

		#endregion

		#region Methods

		/// <summary>
		/// Assembles <see cref="STRBlock"/> into a byte array: the records by key, then the texts in the order they were
		/// read, those added since after them, and the block padded to 4 bytes.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write <see cref="STRBlock"/> with.</param>
		public override void Assemble(BinaryWriter bw)
		{
			// records with the same key keep their order; records are told apart as objects, as they compare by key
			var records = this._stringinfo.Select((r, i) => (r, i)).OrderBy(_ => _.r.Key).ThenBy(_ => _.i).Select(_ => _.r).ToList();

			var present = new HashSet<StringRecord>(records, ReferenceEqualityComparer.Instance);
			var texts = this._textOrder.Where(present.Contains).ToList();
			var placed = new HashSet<StringRecord>(texts, ReferenceEqualityComparer.Instance);
			texts.AddRange(records.Where(_ => !placed.Contains(_)));

			var offsets = new Dictionary<StringRecord, int>(texts.Count, ReferenceEqualityComparer.Instance);
			int length = 0;

			foreach (var record in texts)
			{

				offsets[record] = length;
				length += record.NulledTextLength;

			}

			bw.WriteEnum(BinBlockID.STRBlocks);
			bw.Write(-1);
			var position = bw.BaseStream.Position;

			bw.Write(records.Count);
			bw.Write(HeaderSize);
			bw.Write(HeaderSize + records.Count * 8);
			bw.WriteNullTermUTF8(this._collection_name, 0x10);

			foreach (var record in records)
			{

				bw.Write(record.Key);
				bw.Write(offsets[record]);

			}

			foreach (var record in texts) record.WritePacked(bw);

			// what followed the texts is kept while they are as long as they were; else the block is padded to 4
			if (length == this._textLength && this._tail != null) bw.Write(this._tail);
			else bw.WriteBytes(0, (4 - (int)(bw.BaseStream.Position - position) % 4) % 4);

			var end = bw.BaseStream.Position;
			bw.BaseStream.Position = position - 4;
			bw.Write((int)(end - position));
			bw.BaseStream.Position = end;
		}

		/// <summary>
		/// Disassembles array into <see cref="STRBlock"/> properties.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read <see cref="STRBlock"/> with.</param>
		public override void Disassemble(BinaryReader br)
		{
			br.ReadUInt32();
			int BlockSize = br.ReadInt32();
			var broffset = br.BaseStream.Position;

			int numentries = br.ReadInt32();
			int hashoffset = br.ReadInt32();
			int textoffset = br.ReadInt32();

			// Read CollectionName
			this._collection_name = br.ReadNullTermUTF8(0x10);

			var read = new List<(StringRecord record, int offset)>(numentries);
			long textEnd = broffset + textoffset;

			// Begin reading through string records
			for (int a1 = 0; a1 < numentries; ++a1)
			{

				br.BaseStream.Position = broffset + hashoffset + a1 * 8;

				var info = new StringRecord(this)
				{
					Key = br.ReadUInt32()
				};

				var offset = br.ReadInt32();
				br.BaseStream.Position = broffset + textoffset + offset;
				info.ReadPacked(br);
				info.Label = info.Key.BinString(LookupReturn.EMPTY);
				this._stringinfo.Add(info);
				read.Add((info, offset));
				textEnd = Math.Max(textEnd, br.BaseStream.Position);

			}

			this._textOrder = read.OrderBy(_ => _.offset).Select(_ => _.record).ToList();
			this._textLength = (int)(textEnd - broffset - textoffset);

			var tail = broffset + BlockSize - textEnd;
			br.BaseStream.Position = textEnd;
			this._tail = tail >= 0 && tail < 0x10 ? br.ReadBytes((int)tail) : null;

			// Set position to end
			br.BaseStream.Position = broffset + BlockSize;
		}

		/// <summary>
		/// Casts all attributes from this object to another one.
		/// </summary>
		/// <param name="CName">CollectionName of the new created object.</param>
		/// <returns>Memory casted copy of the object.</returns>
		public override Collectable MemoryCast(string CName)
		{
			var result = new STRBlock(CName, this.Manager);

			foreach (var record in this._stringinfo)
			{

				var copy = record.PlainCopy() as StringRecord;
				copy.ThisSTRBlock = result;
				result._stringinfo.Add(copy);

			}

			return result;
		}

		/// <summary>
		/// Gets the <see cref="StringRecord"/> from the internal list.
		/// </summary>
		/// <param name="key">Key of the <see cref="StringRecord"/> to find.</param>
		/// <returns>StringRecord is it exists; otherwise null;</returns>
		public override StringRecord GetRecord(uint key) =>
			this._stringinfo.Find(_ => _.Key == key);

		/// <summary>
		/// Gets all <see cref="StringRecord"/> stored in <see cref="STRBlock"/>.
		/// </summary>
		/// <returns><see cref="IEnumerable{T}"/> of <see cref="StringRecord"/>.</returns>
		public override IEnumerable<StringRecord> GetRecords() => this._stringinfo;

		/// <summary>
		/// Gets text from the binary key of a label provided.
		/// </summary>
		/// <param name="key">Key of the string label.</param>
		/// <returns>Text of the label as a string.</returns>
		public override string GetText(uint key) => base.GetText(key);

		/// <summary>
		/// Adds <see cref="StringRecord"/> in the <see cref="STRBlock"/>.
		/// </summary>
		/// <param name="key">Key of the new <see cref="StringRecord"/></param>
		/// <param name="label">Label of the new <see cref="StringRecord"/></param>
		/// <param name="text">Text of the new <see cref="StringRecord"/></param>
		public override void AddRecord(string key, string label, string text)
		{
			uint hash = key == BaseArguments.AUTO
				? label.BinHash()
				: key.IsHexString()
					? Convert.ToUInt32(key, 16)
					: 0;
			
			if (hash == 0)
			{

				throw new ArgumentException("Unable to convert string to a hexadecimal key or it equals 0");

			}

			if (this.GetRecord(hash) != null)
			{

				throw new ArgumentException($"String record with key 0x{hash:X8} already exists");

			}

			this._stringinfo.Add(new StringRecord(this)
			{
				Key = hash,
				Label = label,
				Text = text
			});
		}

		/// <summary>
		/// Removes <see cref="StringRecord"/> at the index specified.
		/// </summary>
		/// <param name="key">Key of the <see cref="StringRecord"/> to be removed.</param>
		public override void RemoveRecord(uint key)
		{
			var record = this.GetRecord(key);
			
			if (record == null)
			{

				throw new InfoAccessException($"0x{key:X8}");

			}
			else
			{

				this._stringinfo.Remove(record);

			}
		}

		/// <summary>
		/// Attempts to remove <see cref="StringRecord"/> with the key provided.
		/// </summary>
		/// <param name="key">Key of the <see cref="StringRecord"/> to be removed.</param>
		/// <returns>True if removing was successful; false otherwise.</returns>
		public override void RemoveRecord(string key)
		{
			if (!key.IsHexString())
			{

				throw new ArgumentException($"Value {key} is not a hexadecimal key");

			}
			else
			{

				this.RemoveRecord(Convert.ToUInt32(key, 16));

			}
		}

		/// <summary>
		/// Retrieves all <see cref="StringRecord"/> that have their texts containing text provided.
		/// </summary>
		/// <param name="text">Text that other <see cref="StringRecord"/> should match.</param>
		/// <returns>Enumerable of records containing text provided.</returns>
		public override IEnumerable<StringRecord> FindWithText(string text)
		{
			foreach (var record in this._stringinfo)
			{

				if (record.Text?.Contains(text) ?? false)
				{

					yield return record;

				}
			
			}
		}

		/// <summary>
		/// Returns CollectionName, BinKey and GameSTR of this <see cref="STRBlock"/> 
		/// as a string value.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString()
		{
			return $"Collection Name: {this.CollectionName} | " +
				   $"BinKey: {this.BinKey:X8} | Game: {this.GameSTR}";
		}

		/// <summary>
		/// Sorts all <see cref="StringRecord"/> by their BinKey value.
		/// </summary>
		public override void SortRecordsByKey() => this._stringinfo.Sort((x, y) => x.Key.CompareTo(y.Key));

		/// <summary>
		/// Sorts all <see cref="StringRecord"/> by their Label value.
		/// </summary>
		public override void SortRecordsByLabel() => this._stringinfo.Sort((x, y) => x.Label.CompareTo(y.Label));

		/// <summary>
		/// Sorts all <see cref="StringRecord"/> by their Text value.
		/// </summary>
		public override void SortRecordsByText() => this._stringinfo.Sort((x, y) => x.Text.CompareTo(y.Text));

		#endregion

		#region Serialization

		/// <summary>
		/// Serializes instance into a byte array and stores it in the file provided.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public override void Serialize(BinaryWriter bw)
		{
			byte[] array;
			using (var ms = new MemoryStream(this.StringRecordCount << 5))
			using (var writer = new BinaryWriter(ms))
			{

				writer.WriteNullTermUTF8(this._collection_name);
				writer.Write(this.StringRecordCount);

				for (int loop = 0; loop < this.StringRecordCount; ++loop)
				{

					writer.WriteNullTermUTF8(this.GetExportLabel(this._stringinfo[loop]));
					this._stringinfo[loop].WritePacked(writer);

				}

				array = ms.ToArray();

			}

			array = Interop.Compress(array, LZCompressionType.RAWW);

			var header = new SerializationHeader(array.Length, this.GameINT, this.Manager.Name);
			header.Write(bw);
			bw.Write(array.Length);
			bw.Write(array);
		}

		/// <summary>
		/// Deserializes byte array into an instance by loading data from the file provided.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public override void Deserialize(BinaryReader br)
		{
			int size = br.ReadInt32();
			var array = br.ReadBytes(size);

			array = Interop.Decompress(array);

			using var ms = new MemoryStream(array);
			using var reader = new BinaryReader(ms);

			this._collection_name = reader.ReadNullTermUTF8();
			var count = reader.ReadInt32();
			this._stringinfo.Capacity = count;

			for (int loop = 0; loop < count; ++loop)
			{

				var info = new StringRecord(this)
				{
					Label = reader.ReadNullTermUTF8()
				};

				info.ReadPacked(reader);
				info.Key = GetImportKey(info.Label);
				this._stringinfo.Add(info);

			}
		}

		/// <summary>
		/// Synchronizes all parts of this instance with another instance passed.
		/// </summary>
		/// <param name="other"><see cref="STRBlock"/> to synchronize with.</param>
		internal void Synchronize(STRBlock other)
		{
			var records = new List<StringRecord>(other._stringinfo);

			for (int i = 0; i < this.StringRecordCount; ++i)
			{

				bool found = false;

				for (int j = 0; j < other.StringRecordCount; ++j)
				{

					if (other._stringinfo[j].Key == this._stringinfo[i].Key)
					{

						found = true;
						break;

					}

				}

				if (!found) records.Add(this._stringinfo[i]);

			}

			foreach (var record in records) record.ThisSTRBlock = this;

			this._stringinfo = records;
		}

		#endregion
	}
}