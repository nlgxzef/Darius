using CoreExtensions.Conversions;
using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Support.World.Framework;
using Nikki.Support.World.Parts.DataTableParts;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.World.Class
{
	/// <summary>
	/// <see cref="DataTable"/> is a table of NFS World's GlobalC (0x3CE14) that the game finds by the hash of its name, such as
	/// VINYLOFFSETTABLE and LOGOOFFSETTABLE: an entry for each vinyl or logo with the size of its file and its aspect ratio.
	/// </summary>
	public class DataTable : Collectable
	{
		#region Fields

		private string _collection_name;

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
		public DataTableManager Manager { get; set; }

		/// <summary>
		/// Collection name of the variable: the name of the table, which the game finds it by.
		/// </summary>
		[AccessModifiable()]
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
		public uint BinKey => this._collection_name.BinHash();

		/// <summary>
		/// Entries of the table.
		/// </summary>
		[Category("Primary")]
		public List<DataTableEntry> Entries { get; } = new List<DataTableEntry>();

		#endregion

		#region Main

		/// <summary>
		/// Initializes new instance of <see cref="DataTable"/>.
		/// </summary>
		public DataTable() { }

		/// <summary>
		/// Initializes new instance of <see cref="DataTable"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="DataTableManager"/> to which this instance belongs to.</param>
		public DataTable(string CName, DataTableManager manager)
		{
			this.Manager = manager;
			this.CollectionName = CName;
			CName.BinHash();
		}

		#endregion

		#region Methods

		/// <summary>
		/// Reads the table from a block's data, which starts on a 16 byte boundary of the file as the game rounds it.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> positioned at the table's name.</param>
		/// <param name="end">Where the block ends.</param>
		public void Read(BinaryReader br, long end)
		{
			this._collection_name = br.ReadUInt32().BinString(LookupReturn.EMPTY);
			this.Entries.Clear();

			while (br.BaseStream.Position + DataTableEntry.Size <= end)
			{

				var entry = new DataTableEntry();
				entry.Read(br);
				this.Entries.Add(entry);

			}
		}

		/// <summary>
		/// Writes the table's name and its entries.
		/// </summary>
		public void Write(BinaryWriter bw)
		{
			bw.Write(this._collection_name.BinHash());
			foreach (var entry in this.Entries) entry.Write(bw);
		}

		/// <summary>
		/// Casts all attributes from this object to another one.
		/// </summary>
		/// <param name="CName">CollectionName of the new created object.</param>
		/// <returns>Memory casted copy of the object.</returns>
		public override Collectable MemoryCast(string CName)
		{
			var result = new DataTable(CName, this.Manager);
			foreach (var entry in this.Entries) result.Entries.Add(entry.PlainCopy());
			return result;
		}

		/// <summary>
		/// Returns CollectionName, BinKey and GameSTR of this <see cref="DataTable"/> as a string value.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString()
		{
			return $"Collection Name: {this.CollectionName} | " +
				   $"BinKey: {this.BinKey:X8} | Game: {this.GameSTR}";
		}

		#endregion

		#region Serialization

		/// <summary>
		/// Serializes instance into a byte array and stores it in the file provided: the table as the game has it.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Serialize(BinaryWriter bw)
		{
			byte[] array;
			using (var ms = new MemoryStream(4 + this.Entries.Count * DataTableEntry.Size))
			using (var writer = new BinaryWriter(ms))
			{

				this.Write(writer);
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
			var array = br.ReadBytes(size);

			array = Interop.Decompress(array);

			using var ms = new MemoryStream(array);
			using var reader = new BinaryReader(ms);

			this.Read(reader, array.Length);
		}

		#endregion
	}
}
