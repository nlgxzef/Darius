using CoreExtensions.Conversions;
using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Support.HotPursuit2.Framework;
using Nikki.Utils;
using System;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.HotPursuit2.Class
{
	/// <summary>
	/// <see cref="ChunkItem"/> is a whole item of Hot Pursuit 2 kept as the file has it, such as a camera, a career tree
	/// or an animation: it can be copied, renamed, removed, exported and imported, and its content is not edited.
	/// </summary>
	public class ChunkItem : Collectable
	{
		#region Fields

		private string _collection_name;

		#endregion

		#region Internal

		/// <summary>
		/// The item: a whole chunk with its header, or the data of a child chunk after its padding.
		/// </summary>
		internal byte[] Data { get; set; } = Array.Empty<byte>();

		/// <summary>
		/// ID of the chunk of the item.
		/// </summary>
		internal uint ID { get; set; }

		/// <summary>
		/// Where a whole chunk started, modulo 16: the game reads parts of it 16 bytes aligned, so it is written at the
		/// same place within 16 bytes.
		/// </summary>
		internal int Phase { get; set; }

		#endregion

		#region Main Properties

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
		public ChunkItemManager Manager { get; set; }

		/// <summary>
		/// Collection name of the variable.
		/// </summary>
		[Category("Main")]
		public override string CollectionName
		{
			get => this._collection_name;
			set
			{
				this.Manager?.CreationCheck(value);
				this.Manager?.WriteName(this, value);
				this._collection_name = value;
			}
		}

		#endregion

		#region Properties

		/// <summary>
		/// ID of the chunk of the item.
		/// </summary>
		[ReadOnly(true)]
		[Category("Primary")]
		[TypeConverter(typeof(HexConverter))]
		public uint ChunkID => this.ID;

		/// <summary>
		/// Size of the item in bytes.
		/// </summary>
		[ReadOnly(true)]
		[Category("Primary")]
		public int DataSize => this.Data.Length;

		/// <summary>
		/// What the item is, as far as it is known.
		/// </summary>
		[ReadOnly(true)]
		[Category("Primary")]
		public string Info => this.Manager?.Describe(this) ?? String.Empty;

		#endregion

		#region Main

		/// <summary>
		/// Initializes new instance of <see cref="ChunkItem"/>.
		/// </summary>
		public ChunkItem() { }

		/// <summary>
		/// Items cannot be made from nothing: copy one instead.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="ChunkItemManager"/> to which this instance belongs to.</param>
		public ChunkItem(string CName, ChunkItemManager manager)
		{
			throw new NotSupportedException($"{manager?.Name ?? "This item"} cannot be made from nothing; copy one instead");
		}

		#endregion

		#region Methods

		/// <summary>
		/// Sets the name without checking it or writing it into the data.
		/// </summary>
		internal void SetNameWithoutCheck(string name) => this._collection_name = name;

		/// <summary>
		/// Casts all attributes from this object to another one.
		/// </summary>
		/// <param name="CName">CollectionName of the new created object.</param>
		/// <returns>Memory casted copy of the object.</returns>
		public override Collectable MemoryCast(string CName)
		{
			var result = new ChunkItem()
			{
				Manager = this.Manager,
				Data = (byte[])this.Data.Clone(),
				ID = this.ID,
				Phase = this.Phase,
			};

			this.Manager?.WriteName(result, CName);
			result._collection_name = CName;
			return result;
		}

		/// <summary>
		/// Serializes instance into a byte array and stores it in the file provided.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Serialize(BinaryWriter bw)
		{
			byte[] array;
			using (var ms = new MemoryStream())
			using (var writer = new BinaryWriter(ms))
			{
				writer.WriteNullTermUTF8(this.CollectionName);
				writer.Write(this.ID);
				writer.Write(this.Phase);
				writer.Write(this.Data.Length);
				writer.Write(this.Data);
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

			this._collection_name = reader.ReadNullTermUTF8();
			this.ID = reader.ReadUInt32();
			this.Phase = reader.ReadInt32();
			this.Data = reader.ReadBytes(reader.ReadInt32());
		}

		/// <summary>
		/// Returns CollectionName, ChunkID and GameSTR of this <see cref="ChunkItem"/> as a string value.
		/// </summary>
		public override string ToString() => $"Collection Name: {this.CollectionName} | Chunk: {this.ID:X8} | Game: {this.GameSTR}";

		#endregion
	}
}
