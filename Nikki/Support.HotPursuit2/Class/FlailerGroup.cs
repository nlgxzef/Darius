using CoreExtensions.Conversions;
using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Enum;
using Nikki.Support.HotPursuit2.Framework;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;



namespace Nikki.Support.HotPursuit2.Class
{
	/// <summary>
	/// <see cref="FlailerGroup"/> is a screen of Flailer, the frontend engine of Hot Pursuit 2 that FEng came from
	/// (chunk 0x80010201): a header, then its bitmap and text objects. The game finds a screen by the hash of its name
	/// (FindFlailerScreen). It is kept as the file has it: screens are only exported and imported, like FNGroups.
	/// </summary>
	public class FlailerGroup : Collectable
	{
		#region Constants

		/// <summary>
		/// ID of the chunk of a screen.
		/// </summary>
		public const uint ScreenID = 0x80010201;

		/// <summary>
		/// ID of the header of a screen.
		/// </summary>
		public const uint HeaderID = 0x00010203;

		/// <summary>
		/// ID of a bitmap object.
		/// </summary>
		public const uint BitmapID = 0x00010210;

		/// <summary>
		/// ID of a text object.
		/// </summary>
		public const uint TextID = 0x00010212;

		#endregion

		#region Fields

		private byte[] _data = Array.Empty<byte>();

		#endregion

		#region Main Properties

		/// <summary>
		/// The whole chunk of the screen, with its header.
		/// </summary>
		[Browsable(false)]
		public byte[] Data => this._data;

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
		public FlailerGroupManager Manager { get; set; }

		/// <summary>
		/// Collection name of the variable: the name of the screen, or its hash when the name is not known.
		/// </summary>
		[ReadOnly(true)]
		[Category("Main")]
		public override string CollectionName { get; set; }

		/// <summary>
		/// Hash of the name of the screen, by which the game finds it.
		/// </summary>
		[Category("Main")]
		[TypeConverter(typeof(HexConverter))]
		public uint BinKey => this.Header(0x08) is int at && at >= 0 ? BitConverter.ToUInt32(this._data, at) : 0;

		#endregion

		#region Properties

		/// <summary>
		/// Width of the screen.
		/// </summary>
		[Category("Primary")]
		public ushort Width => this.Header(0x18) is int at && at >= 0 ? BitConverter.ToUInt16(this._data, at) : (ushort)0;

		/// <summary>
		/// Height of the screen.
		/// </summary>
		[Category("Primary")]
		public ushort Height => this.Header(0x1A) is int at && at >= 0 ? BitConverter.ToUInt16(this._data, at) : (ushort)0;

		/// <summary>
		/// Number of bitmap objects of the screen.
		/// </summary>
		[Category("Primary")]
		public int BitmapCount => this.Children().Count(_ => _.ID == BitmapID);

		/// <summary>
		/// Number of text objects of the screen.
		/// </summary>
		[Category("Primary")]
		public int TextCount => this.Children().Count(_ => _.ID == TextID);

		/// <summary>
		/// Number of other objects of the screen.
		/// </summary>
		[Category("Primary")]
		public int OtherObjectCount => this.Children().Count(_ => _.ID != HeaderID && _.ID != BitmapID && _.ID != TextID);

		/// <summary>
		/// Textures the bitmap objects of the screen ask for; they have to be in a loaded texture pack.
		/// </summary>
		[Category("Primary")]
		public ValueList Textures
		{
			get
			{
				var textures = new List<string>();
				foreach (var (id, start, size) in this.Children())
				{
					if (id != BitmapID || size < 0x54) continue;
					var key = BitConverter.ToUInt32(this._data, start + 0x50);
					var name = key.BinString(LookupReturn.EMPTY);
					name = String.IsNullOrEmpty(name) ? $"0x{key:X8}" : name;
					if (!textures.Contains(name)) textures.Add(name);
				}
				return ValueList.ReadOnly(textures);
			}
		}

		#endregion

		#region Main

		/// <summary>
		/// Initializes new instance of <see cref="FlailerGroup"/>.
		/// </summary>
		public FlailerGroup() { }

		/// <summary>
		/// Initializes new instance of <see cref="FlailerGroup"/> by reading data using <see cref="BinaryReader"/> provided.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read with.</param>
		/// <param name="manager"><see cref="FlailerGroupManager"/> to which this instance belongs to.</param>
		public FlailerGroup(BinaryReader br, FlailerGroupManager manager)
		{
			this.Manager = manager;
			this.Disassemble(br);
		}

		#endregion

		#region Methods

		// The data of each child chunk of the screen: its ID, where its data starts and how long it is
		private IEnumerable<(uint ID, int Start, int Size)> Children()
		{
			for (int at = 8; at + 8 <= this._data.Length;)
			{
				var id = BitConverter.ToUInt32(this._data, at);
				var size = BitConverter.ToInt32(this._data, at + 4);
				if (size < 0 || at + 8 + size > this._data.Length) yield break;
				yield return (id, at + 8, size);
				at += 8 + size;
			}
		}

		// Where a value of the header is in the data, or -1
		private int Header(int offset)
		{
			foreach (var (id, start, size) in this.Children())
			{
				if (id == HeaderID) return offset + 4 <= size ? start + offset : -1;
			}
			return -1;
		}

		/// <summary>
		/// The name the screen is shown with: its name if the hash is known, or the hash.
		/// </summary>
		internal string NameFromKey()
		{
			var key = this.BinKey;
			var name = key.BinString(LookupReturn.EMPTY);
			return String.IsNullOrEmpty(name) ? $"0x{key:X8}" : name;
		}

		/// <summary>
		/// Assembles <see cref="FlailerGroup"/> into a byte array.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write <see cref="FlailerGroup"/> with.</param>
		public void Assemble(BinaryWriter bw) => bw.Write(this._data);

		/// <summary>
		/// Disassembles a screen chunk into a <see cref="FlailerGroup"/>.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read <see cref="FlailerGroup"/> with.</param>
		public void Disassemble(BinaryReader br)
		{
			var position = br.BaseStream.Position;
			var id = br.ReadUInt32();
			var size = br.ReadInt32();

			if (id != ScreenID)
			{
				throw new Exception($"Chunk 0x{id:X8} is not a Flailer screen (0x{ScreenID:X8})");
			}

			br.BaseStream.Position = position;
			this._data = br.ReadBytes(size + 8);
			this.CollectionName = this.NameFromKey();
		}

		/// <summary>
		/// Casts all attributes from this object to another one.
		/// </summary>
		/// <param name="CName">CollectionName of the new created object.</param>
		/// <returns>Memory casted copy of the object.</returns>
		public override Collectable MemoryCast(string CName)
		{
			throw new NotSupportedException("FlailerGroups cannot be copied; export and import them instead");
		}

		/// <summary>
		/// Returns CollectionName, BinKey and GameSTR of this <see cref="FlailerGroup"/> as a string value.
		/// </summary>
		public override string ToString()
		{
			return $"Collection Name: {this.CollectionName} | BinKey: {this.BinKey:X8} | Game: {this.GameSTR}";
		}

		#endregion

		#region Serialization

		/// <summary>
		/// Serializes instance into a byte array and stores it in the file provided.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Serialize(BinaryWriter bw)
		{
			byte[] array;
			using (var ms = new MemoryStream(this._data.Length + this.CollectionName.Length + 0x10))
			using (var writer = new BinaryWriter(ms))
			{
				writer.WriteNullTermUTF8(this.CollectionName);
				writer.Write(this._data.Length);
				writer.Write(this._data);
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
		public void Deserialize(BinaryReader br)
		{
			int size = br.ReadInt32();
			var array = Interop.Decompress(br.ReadBytes(size));

			using var ms = new MemoryStream(array);
			using var reader = new BinaryReader(ms);

			this.CollectionName = reader.ReadNullTermUTF8();
			this._data = reader.ReadBytes(reader.ReadInt32());

			if (this._data.Length < 8 || BitConverter.ToUInt32(this._data, 0) != ScreenID)
			{
				throw new Exception("Imported data is not a Flailer screen");
			}
		}

		#endregion
	}
}
