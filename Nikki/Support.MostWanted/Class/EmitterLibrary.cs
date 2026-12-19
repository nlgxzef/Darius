using CoreExtensions.Conversions;
using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Support.MostWanted.Framework;
using Nikki.Support.MostWanted.Parts.EmitterParts;
using Nikki.Support.Shared.Class;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.MostWanted.Class
{
	/// <summary>
	/// An emitter library: an emitter group placed in the world, with the triggers that start it (EmitterLibrary).
	/// Its name is not stored in the file.
	/// </summary>
	public class EmitterLibrary : Collectable
	{
		#region Constants

		/// <summary>
		/// Size of a library before its triggers.
		/// </summary>
		internal const int HeaderSize = 0x50;

		#endregion

		#region Fields

		private string _collection_name;

		// struct EmitterLibrary, with the group pointer the game sets when it loads it
		private byte[] _header = new byte[HeaderSize];

		#endregion

		#region Main Properties

		/// <summary>
		/// Manager to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public EmitterLibraryManager Manager { get; set; }

		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override GameINT GameINT => GameINT.MostWanted;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override string GameSTR => GameINT.MostWanted.ToString();

		/// <summary>
		/// Name of the library; the file does not store it.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Name of the library; the file does not store it.")]
		public override string CollectionName
		{
			get => this._collection_name;
			set
			{
				this.Manager?.CheckName(value);
				this._collection_name = value;
			}
		}

		/// <summary>
		/// Emitter group the library creates, by its attribute key.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Emitter group the library creates, by its attribute key.")]
		public string EmitterGroup
		{
			get => RecordFields.HashToString(BitConverter.ToUInt32(this._header, 0x0));
			set => BitConverter.GetBytes(RecordFields.StringToHash(value)).CopyTo(this._header, 0x0);
		}

		/// <summary>
		/// Track section the library belongs to; 2600 is the front end, where a library without triggers creates its
		/// group when it loads.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Track section the library belongs to; 2600 is the front end, where a library without triggers creates its group when it loads.")]
		public ushort SectionNumber
		{
			get => BitConverter.ToUInt16(this._header, 0x8);
			set => BitConverter.GetBytes(value).CopyTo(this._header, 0x8);
		}

		/// <summary>
		/// Where the emitter group is placed.
		/// </summary>
		[Category("Main")]
		[Description("Where the emitter group is placed.")]
		public ValueList LocalWorld => RecordFields.Floats(this._header, 0x10, 4, ValueList.Matrix);

		/// <summary>
		/// Triggers that start the effect when the player comes near.
		/// </summary>
		[Category("Triggers")]
		[Description("Triggers that start the effect when the player comes near.")]
		[TypeConverter(typeof(ExpandableListConverter<WorldFXTrigger>))]
		public List<WorldFXTrigger> Triggers { get; } = new List<WorldFXTrigger>();

		/// <summary>
		/// Number of triggers.
		/// </summary>
		[AccessModifiable()]
		[Category("Triggers")]
		[Description("Number of triggers.")]
		public int NumberOfTriggers
		{
			get => this.Triggers.Count;
			set
			{
				if (value < 0 || value > UInt16.MaxValue) throw new ArgumentOutOfRangeException(nameof(value), $"A library can have 0 to {UInt16.MaxValue} triggers");
				this.Triggers.Resize(value);
			}
		}

		#endregion

		#region Main

		/// <summary>
		/// Initializes new instance of <see cref="EmitterLibrary"/>.
		/// </summary>
		public EmitterLibrary() { }

		/// <summary>
		/// Initializes new instance of <see cref="EmitterLibrary"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="EmitterLibraryManager"/> to which this instance belongs to.</param>
		public EmitterLibrary(string CName, EmitterLibraryManager manager)
		{
			this.Manager = manager;
			this.CollectionName = CName;

			// placed at the origin, in the section the front end platforms use
			this.SectionNumber = 2600;
			for (int i = 0; i < 4; ++i) BitConverter.GetBytes(1.0f).CopyTo(this._header, 0x10 + i * 0x14);
		}

		#endregion

		#region Methods

		/// <summary>
		/// Reads a library as EmitterLibraryHeader::GetLibrary walks it.
		/// </summary>
		/// <returns>False if it is not as the game reads it.</returns>
		internal bool Read(BinaryReader br, long end)
		{
			if (br.BaseStream.Position + HeaderSize > end) return false;
			var header = br.ReadBytes(HeaderSize);
			var count = BitConverter.ToUInt16(header, 0xA);
			if (br.BaseStream.Position + count * WorldFXTrigger.Size > end) return false;

			this._header = header;
			this.Triggers.Clear();
			for (int i = 0; i < count; ++i) this.Triggers.Add(new WorldFXTrigger() { Data = br.ReadBytes(WorldFXTrigger.Size) });
			return true;
		}

		/// <summary>
		/// Writes the library and its triggers.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Assemble(BinaryWriter bw)
		{
			var header = (byte[])this._header.Clone();
			BitConverter.GetBytes((ushort)this.Triggers.Count).CopyTo(header, 0xA);
			bw.Write(header);
			foreach (var trigger in this.Triggers) bw.Write(trigger.Data);
		}

		/// <summary>
		/// Name of a library read from a file: the name of its emitter group.
		/// </summary>
		internal string NameFromData()
		{
			var key = BitConverter.ToUInt32(this._header, 0x0);
			return key == 0 ? "EMITTER" : RecordFields.HashToString(key);
		}

		internal void SetNameWithoutCheck(string name) => this._collection_name = name;

		/// <summary>
		/// Casts all attributes from this object to another one.
		/// </summary>
		/// <param name="CName">CollectionName of the new created object.</param>
		/// <returns>Memory casted copy of the object.</returns>
		public override Collectable MemoryCast(string CName)
		{
			var result = new EmitterLibrary()
			{
				Manager = this.Manager,
				_collection_name = CName,
				_header = (byte[])this._header.Clone(),
			};

			foreach (var trigger in this.Triggers) result.Triggers.Add((WorldFXTrigger)trigger.PlainCopy());
			return result;
		}

		/// <summary>
		/// Returns CollectionName, game and emitter group as a string value.
		/// </summary>
		public override string ToString() => $"Collection Name: {this.CollectionName} | Game: {this.GameSTR} | Group: {this.EmitterGroup}";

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
				this.Assemble(writer);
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

			var name = reader.ReadNullTermUTF8();
			if (!this.Read(reader, ms.Length) || reader.BaseStream.Position != ms.Length) throw new InvalidDataException("The library is not as the game reads it");
			this._collection_name = name;
		}

		#endregion
	}
}
