using CoreExtensions.Conversions;
using CoreExtensions.IO;
using CoreExtensions.Text;
using Nikki.Core;
using Nikki.Reflection;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Exception;
using Nikki.Support.HotPursuit2.Framework;
using Nikki.Support.Shared.Parts.STRParts;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;



namespace Nikki.Support.HotPursuit2.Class
{
	/// <summary>
	/// <see cref="STRBlock"/> is the text of one language of Hot Pursuit 2 (LANGUAGES\FE_*.BIN, chunk 0x00039000).
	/// Each string has an ID, by which the game shows almost all of them, and the hash of its English text, by which
	/// the game finds the translation of an English text (LanguageManager::GetString). Here the Key of a string is its
	/// ID and its Label is the same ID in decimal, as the game's code writes it. The hash stays with its string, even
	/// when the ID changes; a new string takes the hash of its own text.
	/// </summary>
	public class STRBlock : Shared.Class.STRBlock
	{
		#region Fields

		private string _collection_name;
		private List<StringRecord> _stringinfo = new List<StringRecord>();

		// the hash each string had in the file, kept with the string itself so that it stays when the ID changes
		private readonly Dictionary<StringRecord, uint> _hashes = new Dictionary<StringRecord, uint>(ReferenceEqualityComparer.Instance);

		// the header of the chunk as the file has it: runtime values the game overwrites, the path the file was built
		// from, the counts and the size of the text
		private byte[] _header = NewHeader();

		// Hot Pursuit 2 writes text in Latin-1: an empty character set reads and writes each byte as it is
		private static readonly Charset Latin1 = new Charset() { Name = "Latin-1" };

		/// <summary>
		/// Size of the header of the chunk.
		/// </summary>
		public const int HeaderSize = 0x64;

		/// <summary>
		/// Where the path the file was built from is, in the header.
		/// </summary>
		public const int PathOffset = 0x08;

		/// <summary>
		/// Longest path the header can hold, without its null.
		/// </summary>
		public const int MaxPathLength = 0x43;

		/// <summary>
		/// Maximum length of the CollectionName.
		/// </summary>
		public const int MaxCNameLength = 0x1F;

		private const string DefaultFolder = @"..\PSX2\CD\Languages\";

		#endregion

		#region Properties

		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override GameINT GameINT => GameINT.HotPursuit2;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override string GameSTR => GameINT.HotPursuit2.ToString();

		/// <summary>
		/// Manager to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public STRBlockManager Manager { get; set; }

		/// <summary>
		/// Collection name of the variable: the name of the file the text was built from, such as FE_ENGLISH.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		public override string CollectionName
		{
			get => this._collection_name;
			set
			{
				this.Manager?.CreationCheck(value);
				this.SetPath(value);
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
		/// Number of strings in this <see cref="STRBlock"/>.
		/// </summary>
		[Category("Primary")]
		public override int StringRecordCount => this._stringinfo.Count;

		/// <summary>
		/// The path the file was built from, as its header has it.
		/// </summary>
		[Category("Primary")]
		public string BuildPath => Encoding.ASCII.GetString(this._header, PathOffset, MaxPathLength + 1).Split('\0')[0];

		internal override Charset Charset => Latin1;

		internal override string Language => Latin1.Name;

		#endregion

		#region Main

		/// <summary>
		/// Initializes new instance of <see cref="STRBlock"/>.
		/// </summary>
		public STRBlock() { }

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
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		/// <param name="manager"><see cref="STRBlockManager"/> to which this instance belongs to.</param>
		public STRBlock(BinaryReader br, STRBlockManager manager) : this()
		{
			this.Manager = manager;
			this.Disassemble(br);
		}

		#endregion

		#region Methods

		private static byte[] NewHeader()
		{
			var header = new byte[HeaderSize];
			var path = Encoding.ASCII.GetBytes(DefaultFolder + "FE_NEW.bin");
			Array.Copy(path, 0, header, PathOffset, path.Length);
			return header;
		}

		// Writes the name into the path of the header, keeping its folder
		private void SetPath(string name)
		{
			var path = this.BuildPath;
			var folder = path.Contains('\\') ? path.Substring(0, path.LastIndexOf('\\') + 1) : DefaultFolder;
			var extension = Path.GetExtension(path);
			if (String.IsNullOrEmpty(extension)) extension = ".bin";
			var bytes = Encoding.ASCII.GetBytes(folder + name + extension);
			if (bytes.Length > MaxPathLength) bytes = Encoding.ASCII.GetBytes(DefaultFolder + name + ".bin");
			if (bytes.Length > MaxPathLength) bytes = Encoding.ASCII.GetBytes(name + ".bin");
			Array.Clear(this._header, PathOffset, MaxPathLength + 1);
			Array.Copy(bytes, 0, this._header, PathOffset, Math.Min(bytes.Length, MaxPathLength));
		}

		// The name of a block: the name of the file its path ends with
		private string NameFromPath()
		{
			var path = this.BuildPath.Replace('/', '\\');
			var name = Path.GetFileNameWithoutExtension(path.Substring(path.LastIndexOf('\\') + 1)).ToUpperInvariant();
			return String.IsNullOrWhiteSpace(name) || name.Contains(' ') ? "LANGUAGE" : name;
		}

		/// <summary>
		/// The hash of a text the way the game makes it (bStringHash): every character as a byte, with nothing
		/// treated apart, unlike <see cref="Hashing.BinHash(string)"/>, which reads hexadecimal text as a number.
		/// </summary>
		/// <param name="text">Text to hash.</param>
		public static uint TextHash(string text)
		{
			var result = UInt32.MaxValue;
			foreach (var c in text ?? String.Empty) result = unchecked(result * 0x21 + (byte)c);
			return result;
		}

		/// <summary>
		/// The hash a string is found by: the one it had in the file, or for a new string the hash of its text.
		/// </summary>
		/// <param name="record"><see cref="StringRecord"/> to get the hash of.</param>
		public uint GetHash(StringRecord record) =>
			this._hashes.TryGetValue(record, out var hash) ? hash : TextHash(record.Text);

		// The label of a string: its ID in decimal
		private static string IDLabel(uint id) => id.ToString(System.Globalization.CultureInfo.InvariantCulture);

		/// <summary>
		/// The next ID no string has.
		/// </summary>
		public uint NextID() => this._stringinfo.Count == 0 ? 10000u : this._stringinfo.Max(_ => _.Key) + 1;

		/// <summary>
		/// Assembles <see cref="STRBlock"/> into a byte array.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write <see cref="STRBlock"/> with.</param>
		public override void Assemble(BinaryWriter bw)
		{
			var count = this._stringinfo.Count;
			var offsets = new int[count];

			// The label follows the ID, whatever was written in it
			foreach (var record in this._stringinfo) record.Label = IDLabel(record.Key);

			// The text, in the order of the strings
			using var text = new MemoryStream();
			using (var writer = new BinaryWriter(text, Encoding.ASCII, true))
			{
				for (int loop = 0; loop < count; ++loop)
				{
					offsets[loop] = (int)text.Length;
					this._stringinfo[loop].WritePacked(writer);
				}
			}

			var length = (int)text.Length;
			while (text.Length % 4 != 0) text.WriteByte(0);

			// The game finds strings by a binary search of signed values
			var byHash = Enumerable.Range(0, count)
				.Select(_ => (Key: unchecked((int)this.GetHash(this._stringinfo[_])), Offset: offsets[_]))
				.OrderBy(_ => _.Key).ToList();
			var byID = Enumerable.Range(0, count)
				.Select(_ => (Key: unchecked((int)this._stringinfo[_].Key), Offset: offsets[_]))
				.OrderBy(_ => _.Key).ToList();

			var header = (byte[])this._header.Clone();
			BitConverter.GetBytes(count).CopyTo(header, 0x4C);
			BitConverter.GetBytes(count).CopyTo(header, 0x50);
			BitConverter.GetBytes(length).CopyTo(header, 0x54);

			bw.WriteEnum(BinBlockID.STRBlocks);
			bw.Write(HeaderSize + count * 16 + (int)text.Length);
			bw.Write(header);
			foreach (var (key, offset) in byHash) { bw.Write(key); bw.Write(offset); }
			foreach (var (key, offset) in byID) { bw.Write(key); bw.Write(offset); }
			bw.Write(text.ToArray());
		}

		/// <summary>
		/// Disassembles array into <see cref="STRBlock"/> properties.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read <see cref="STRBlock"/> with.</param>
		public override void Disassemble(BinaryReader br)
		{
			br.ReadUInt32(); // ID
			var size = br.ReadInt32();
			var start = br.BaseStream.Position;

			this._header = br.ReadBytes(HeaderSize);
			var hashCount = BitConverter.ToInt32(this._header, 0x4C);
			var idCount = BitConverter.ToInt32(this._header, 0x50);
			var textStart = start + HeaderSize + (hashCount + idCount) * 8L;

			// The string of each offset: its hash, then its ID
			var hashes = new Dictionary<int, uint>();
			for (int loop = 0; loop < hashCount; ++loop)
			{
				var hash = br.ReadUInt32();
				hashes[br.ReadInt32()] = hash;
			}

			var ids = new List<(uint ID, int Offset)>(idCount);
			for (int loop = 0; loop < idCount; ++loop) ids.Add((br.ReadUInt32(), br.ReadInt32()));

			// The strings are kept in the order of their text
			foreach (var (id, offset) in ids.OrderBy(_ => _.Offset))
			{
				br.BaseStream.Position = textStart + offset;
				var record = new StringRecord(this) { Key = id };
				record.ReadPacked(br);

				this._hashes[record] = hashes.TryGetValue(offset, out var found) ? found : TextHash(record.Text);
				record.Label = IDLabel(id);
				this._stringinfo.Add(record);
			}

			this._collection_name = this.NameFromPath();
			br.BaseStream.Position = start + size;
		}

		/// <summary>
		/// Casts all attributes from this object to another one.
		/// </summary>
		/// <param name="CName">CollectionName of the new created object.</param>
		/// <returns>Memory casted copy of the object.</returns>
		public override Collectable MemoryCast(string CName)
		{
			var result = new STRBlock(CName, this.Manager);
			var name = result._header;
			result._header = (byte[])this._header.Clone();
			Array.Copy(name, PathOffset, result._header, PathOffset, MaxPathLength + 1);

			foreach (var record in this._stringinfo)
			{
				var copy = record.PlainCopy() as StringRecord;
				copy.ThisSTRBlock = result;
				result._stringinfo.Add(copy);
				if (this._hashes.TryGetValue(record, out var hash)) result._hashes[copy] = hash;
			}

			return result;
		}

		/// <summary>
		/// Gets <see cref="StringRecord"/> with the ID provided.
		/// </summary>
		/// <param name="key">ID of the string.</param>
		/// <returns>The <see cref="StringRecord"/>, or null.</returns>
		public override StringRecord GetRecord(uint key) => this._stringinfo.Find(_ => _.Key == key);

		/// <summary>
		/// Gets all <see cref="StringRecord"/> stored in <see cref="STRBlock"/>.
		/// </summary>
		/// <returns><see cref="IEnumerable{T}"/> of <see cref="StringRecord"/>.</returns>
		public override IEnumerable<StringRecord> GetRecords() => this._stringinfo;

		/// <summary>
		/// Gets text of the string with the ID provided.
		/// </summary>
		/// <param name="key">ID of the string.</param>
		/// <returns>Its text, or null.</returns>
		public override string GetText(uint key) => base.GetText(key);

		/// <summary>
		/// Adds a string. Its ID is the label when that is a decimal number; otherwise the key: a hexadecimal number,
		/// or AUTO for the next free ID. The new string's hash is that of its text.
		/// </summary>
		/// <param name="key">ID of the string in hexadecimal, or AUTO.</param>
		/// <param name="label">ID of the string in decimal, or empty.</param>
		/// <param name="text">Text of the string.</param>
		public override void AddRecord(string key, string label, string text)
		{
			uint id = UInt32.TryParse(label, System.Globalization.NumberStyles.None,
				System.Globalization.CultureInfo.InvariantCulture, out var number)
				? number
				: key == BaseArguments.AUTO
					? this.NextID()
					: key.IsHexString()
						? Convert.ToUInt32(key, 16)
						: 0;

			if (id == 0)
			{
				throw new ArgumentException("The ID is not a decimal label or a hexadecimal key, or it equals 0");
			}

			if (this.GetRecord(id) != null)
			{
				throw new ArgumentException($"String record with ID 0x{id:X8} ({id}) already exists");
			}

			var record = new StringRecord(this) { Key = id };
			record.Text = text ?? String.Empty;
			record.Label = IDLabel(id);
			this._stringinfo.Add(record);
		}

		/// <summary>
		/// Removes the string with the ID provided.
		/// </summary>
		/// <param name="key">ID of the string.</param>
		public override void RemoveRecord(uint key)
		{
			var record = this.GetRecord(key);

			if (record == null)
			{
				throw new InfoAccessException($"0x{key:X8}");
			}

			this._stringinfo.Remove(record);
			this._hashes.Remove(record);
		}

		/// <summary>
		/// Removes the string with the ID provided.
		/// </summary>
		/// <param name="key">ID of the string, in hexadecimal.</param>
		public override void RemoveRecord(string key)
		{
			if (!key.IsHexString())
			{
				throw new ArgumentException($"Value {key} is not a hexadecimal key");
			}

			this.RemoveRecord(Convert.ToUInt32(key, 16));
		}

		/// <summary>
		/// Finds the strings that contain the text provided.
		/// </summary>
		/// <param name="text">Text to find.</param>
		/// <returns>The strings found.</returns>
		public override IEnumerable<StringRecord> FindWithText(string text)
		{
			foreach (var record in this._stringinfo)
			{
				if (record.Text?.Contains(text) ?? false) yield return record;
			}
		}

		/// <summary>
		/// Returns CollectionName, BinKey and GameSTR of this <see cref="STRBlock"/> as a string value.
		/// </summary>
		public override string ToString()
		{
			return $"Collection Name: {this.CollectionName} | BinKey: {this.BinKey:X8} | Game: {this.GameSTR}";
		}

		/// <summary>
		/// Sorts the strings by ID.
		/// </summary>
		public override void SortRecordsByKey() => this._stringinfo.Sort((x, y) => x.Key.CompareTo(y.Key));

		/// <summary>
		/// Sorts the strings by their English text.
		/// </summary>
		public override void SortRecordsByLabel() =>
			this._stringinfo.Sort((x, y) => String.CompareOrdinal(x.Label ?? String.Empty, y.Label ?? String.Empty));

		/// <summary>
		/// Sorts the strings by their text.
		/// </summary>
		public override void SortRecordsByText() =>
			this._stringinfo.Sort((x, y) => String.CompareOrdinal(x.Text ?? String.Empty, y.Text ?? String.Empty));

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
				writer.Write(this._header);
				writer.Write(this.StringRecordCount);

				foreach (var record in this._stringinfo)
				{
					writer.Write(record.Key);
					writer.Write(this.GetHash(record));
					writer.WriteNullTermUTF8(record.Label ?? String.Empty);
					record.WritePacked(writer);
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
			var array = Interop.Decompress(br.ReadBytes(size));

			using var ms = new MemoryStream(array);
			using var reader = new BinaryReader(ms);

			this._collection_name = reader.ReadNullTermUTF8();
			this._header = reader.ReadBytes(HeaderSize);
			var count = reader.ReadInt32();
			this._stringinfo.Capacity = count;

			for (int loop = 0; loop < count; ++loop)
			{
				var record = new StringRecord(this) { Key = reader.ReadUInt32() };
				this._hashes[record] = reader.ReadUInt32();
				reader.ReadNullTermUTF8(); // the label, which is the ID
				record.Label = IDLabel(record.Key);
				record.ReadPacked(reader);
				this._stringinfo.Add(record);
			}
		}

		/// <summary>
		/// Takes the strings of another block: a string of the same ID is replaced, the others are added.
		/// </summary>
		/// <param name="other"><see cref="STRBlock"/> to take the strings of.</param>
		internal void Synchronize(STRBlock other)
		{
			foreach (var record in other._stringinfo)
			{
				var copy = record.PlainCopy() as StringRecord;
				copy.ThisSTRBlock = this;
				if (other._hashes.TryGetValue(record, out var hash)) this._hashes[copy] = hash;

				var index = this._stringinfo.FindIndex(_ => _.Key == record.Key);
				if (index == -1) this._stringinfo.Add(copy);
				else { this._hashes.Remove(this._stringinfo[index]); this._stringinfo[index] = copy; }
			}
		}

		#endregion
	}
}
