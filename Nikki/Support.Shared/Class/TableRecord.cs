using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Support.Shared.Framework;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;



namespace Nikki.Support.Shared.Class
{
	/// <summary>
	/// A record of a table chunk. It keeps all of its bytes as the file has them; its properties read and write
	/// the fields at their offsets, so bytes no property covers are written back unchanged.
	/// </summary>
	public abstract class TableRecord : Collectable
	{
		#region Fields

		private string _collection_name;
		private byte[] _data;

		#endregion

		#region Main Properties

		/// <summary>
		/// Manager to which the record belongs to.
		/// </summary>
		[Browsable(false)]
		public ITableManager Manager { get; set; }

		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override GameINT GameINT => this.Manager?.GameINT ?? GameINT.None;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override string GameSTR => this.GameINT.ToString();

		/// <summary>
		/// Collection name of the variable.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		public override string CollectionName
		{
			get => this._collection_name;
			set
			{
				this.Manager?.CheckName(value);
				this.OnRename(value);
				this._collection_name = value;
			}
		}

		/// <summary>
		/// Size of the record in bytes; 0 if the record is the whole chunk after its header.
		/// </summary>
		[Browsable(false)]
		public abstract int RecordSize { get; }

		#endregion

		#region Main

		/// <summary>
		/// Initializes new instance of <see cref="TableRecord"/>.
		/// </summary>
		protected TableRecord() => this._data = new byte[Math.Max(0, this.RecordSize)];

		#endregion

		#region Methods

		internal byte[] Data => this._data;

		internal void Load(byte[] data)
		{
			if (this.RecordSize > 0 && data.Length != this.RecordSize) throw new InvalidDataException($"A record has 0x{this.RecordSize:X} bytes, not 0x{data.Length:X}");
			this._data = (byte[])data.Clone();
			this.OnLoad();
		}

		/// <summary>
		/// Called after the bytes of the record are replaced.
		/// </summary>
		protected virtual void OnLoad() { }

		internal void SetNameWithoutCheck(string name) => this._collection_name = name;

		/// <summary>
		/// Name the record is listed under when it is read, from its own data; empty if it has none.
		/// </summary>
		internal virtual string NameFromData(int index) => String.Empty;

		/// <summary>
		/// Called when the record gets a new name, before the name changes; records whose key is their name hash update it here.
		/// </summary>
		protected virtual void OnRename(string name) { }

		/// <summary>
		/// Sets the fields of a record made from nothing.
		/// </summary>
		internal virtual void SetDefaults() { }

		protected byte GetU8(int offset) => this._data[offset];
		protected void SetU8(int offset, byte value) => this._data[offset] = value;
		protected sbyte GetS8(int offset) => (sbyte)this._data[offset];
		protected void SetS8(int offset, sbyte value) => this._data[offset] = (byte)value;
		protected ushort GetU16(int offset) => BitConverter.ToUInt16(this._data, offset);
		protected void SetU16(int offset, ushort value) => BitConverter.GetBytes(value).CopyTo(this._data, offset);
		protected short GetS16(int offset) => BitConverter.ToInt16(this._data, offset);
		protected void SetS16(int offset, short value) => BitConverter.GetBytes(value).CopyTo(this._data, offset);
		protected uint GetU32(int offset) => BitConverter.ToUInt32(this._data, offset);
		protected void SetU32(int offset, uint value) => BitConverter.GetBytes(value).CopyTo(this._data, offset);
		protected int GetS32(int offset) => BitConverter.ToInt32(this._data, offset);
		protected void SetS32(int offset, int value) => BitConverter.GetBytes(value).CopyTo(this._data, offset);
		protected float GetF32(int offset) => BitConverter.ToSingle(this._data, offset);
		protected void SetF32(int offset, float value) => BitConverter.GetBytes(value).CopyTo(this._data, offset);
		protected string GetString(int offset, int length) => RecordFields.GetString(this._data, offset, length);
		protected void SetString(int offset, int length, string value) => RecordFields.SetString(this._data, offset, length, value);
		protected string GetHash(int offset) => RecordFields.HashToString(this.GetU32(offset));
		protected void SetHash(int offset, string value) => this.SetU32(offset, RecordFields.StringToHash(value));
		protected ValueList Floats(int offset, int count, int stride = 4) => RecordFields.Floats(this._data, offset, stride, ValueList.Numbers(count));
		protected ValueList Floats(int offset, string[] names, int stride = 4) => RecordFields.Floats(this._data, offset, stride, names);
		protected ValueList Ints(int offset, int count, int stride = 4) => RecordFields.Ints(this._data, offset, stride, ValueList.Numbers(count));
		protected ValueList Bytes(int offset, int count, int stride = 1) => RecordFields.Bytes(this._data, offset, stride, ValueList.Numbers(count));
		protected ValueList Hashes(int offset, int count, int stride = 4) => RecordFields.Hashes(this._data, offset, stride, ValueList.Numbers(count));
		/// <summary>
		/// Views of sub-records of the record; edits to them change the record's bytes.
		/// </summary>
		protected List<T> Views<T>(int offset, int count, int stride, Func<int, string> label = null) where T : RecordView, new()
		{
			var result = new List<T>(count);
			for (int loop = 0; loop < count; ++loop)
			{
				var view = new T();
				view.Attach(this._data, offset + loop * stride, loop);
				view.Label = label?.Invoke(loop) ?? loop.ToString();
				result.Add(view);
			}
			return result;
		}

		/// <summary>
		/// View of one sub-record of the record, shown as a node of its own; edits to it change the record's bytes.
		/// </summary>
		protected T View<T>(int offset, string label = null) where T : RecordView, new()
		{
			var view = new T();
			view.Attach(this._data, offset, 0);
			view.Label = label ?? String.Empty;
			return view;
		}


		/// <summary>
		/// Casts all attributes from this object to another one.
		/// </summary>
		/// <param name="CName">CollectionName of the new created object.</param>
		/// <returns>Memory casted copy of the object.</returns>
		public override Collectable MemoryCast(string CName)
		{
			var result = (TableRecord)Activator.CreateInstance(this.GetType());
			result.Manager = this.Manager;
			result.Load(this._data);
			result.CollectionName = CName;
			return result;
		}

		/// <summary>
		/// Returns CollectionName and GameINT of the record as a string value.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString() => $"Collection Name: {this.CollectionName} | Game: {this.GameSTR}";

		#endregion

		#region Serialization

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
				writer.WriteNullTermUTF8(this._collection_name);
				writer.Write(this._data.Length);
				writer.Write(this._data);
				array = ms.ToArray();
			}

			array = Interop.Compress(array, LZCompressionType.RAWW);

			var header = new SerializationHeader(array.Length, this.GameINT, this.Manager?.Name);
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
			this.Load(reader.ReadBytes(reader.ReadInt32()));
		}

		#endregion
	}
}
