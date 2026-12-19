using CoreExtensions.Conversions;
using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Support.Shared.Parts.StichParts;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.Shared.Class
{
	/// <summary>
	/// What a <see cref="SoundStich"/> needs of its manager.
	/// </summary>
	public interface ISoundStichManager
	{
		/// <summary>
		/// Game of the manager.
		/// </summary>
		GameINT GameINT { get; }

		/// <summary>
		/// Name of the manager.
		/// </summary>
		string Name { get; }

		/// <summary>
		/// True if the game keeps the sample index in 4 bytes and the kind in 2 (0x14-byte samples, Carbon); false if
		/// it keeps a byte of each (0x10-byte samples, Most Wanted and Underground 2).
		/// </summary>
		bool WideSamples { get; }

		/// <summary>
		/// Throws if a stich cannot be named so.
		/// </summary>
		void CheckName(string cname, SoundStich stich);
	}

	/// <summary>
	/// A sound stich (SND_Stich) of chunk 0x8003B500 (SoundStichs): a sound the game builds from samples of the sound
	/// banks, such as that of a collision or a car whooshing past. The game finds it by its key, the hash in its name.
	/// </summary>
	public abstract class SoundStich : Collectable
	{
		#region Constants

		internal const uint HeaderID = 0x0003B502;
		internal const uint SamplesID = 0x0003B503;
		internal const int HeaderSize = 0x14;

		#endregion

		#region Enums

		/// <summary>
		/// Kind of a stich (STICH_TYPE); each kind is in a chunk of its own.
		/// </summary>
		public enum StichType : sbyte
		{
			/// <summary>
			/// Sounds of collisions.
			/// </summary>
			STICH_TYPE_COLLISION = 0,

			/// <summary>
			/// Sounds of things whooshing past.
			/// </summary>
			STICH_TYPE_WOOSH = 1,

			/// <summary>
			/// Other sounds.
			/// </summary>
			STICH_TYPE_STATIC = 2,
		}

		#endregion

		#region Fields

		private string _collection_name;

		private bool Wide => this.Manager?.WideSamples ?? true;

		private int SampleSize => this.Wide ? StichSample.WideSize : StichSample.NarrowSize;

		// struct SND_Stich as stored, with the pointer the game sets when it loads it
		private byte[] _header = new byte[HeaderSize];

		#endregion

		#region Main Properties

		/// <summary>
		/// Manager to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public ISoundStichManager Manager { get; set; }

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
		/// Name of the stich: the hexadecimal key the game finds it by (0xD2452312), or a name whose hash is that key.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Name of the stich: the hexadecimal key the game finds it by (0xD2452312), or a name whose hash is that key.")]
		public override string CollectionName
		{
			get => this._collection_name;
			set
			{
				this.Manager?.CheckName(value, this);
				this._collection_name = value;
				BitConverter.GetBytes(RecordFields.StringToHash(value)).CopyTo(this._header, 0x00);
			}
		}

		/// <summary>
		/// Key the game finds the stich by.
		/// </summary>
		[Category("Main")]
		[Description("Key the game finds the stich by.")]
		[TypeConverter(typeof(HexConverter))]
		public uint Key => BitConverter.ToUInt32(this._header, 0x00);

		/// <summary>
		/// Number of the stich among those of its kind; set when the stiches are written.
		/// </summary>
		[Category("Main")]
		[Description("Number of the stich among those of its kind; set when the stiches are written.")]
		public ushort StichIndex => BitConverter.ToUInt16(this._header, 0x06);

		#endregion

		#region Sound Properties

		/// <summary>
		/// Kind of the stich; each kind is in a chunk of its own.
		/// </summary>
		[AccessModifiable()]
		[Category("Sound")]
		[Description("Kind of the stich; each kind is in a chunk of its own.")]
		public StichType Type
		{
			get => (StichType)(sbyte)this._header[0x08];
			set => this._header[0x08] = (byte)value;
		}

		/// <summary>
		/// Volume of the stich, 0 to 32767.
		/// </summary>
		[AccessModifiable()]
		[Category("Sound")]
		[Description("Volume of the stich, 0 to 32767.")]
		public ushort Volume
		{
			get => BitConverter.ToUInt16(this._header, 0x04);
			set => BitConverter.GetBytes(value).CopyTo(this._header, 0x04);
		}

		/// <summary>
		/// Random change of the pitch.
		/// </summary>
		[AccessModifiable()]
		[Category("Sound")]
		[Description("Random change of the pitch.")]
		public short RandomPitch
		{
			get => BitConverter.ToInt16(this._header, 0x0A);
			set => BitConverter.GetBytes(value).CopyTo(this._header, 0x0A);
		}

		/// <summary>
		/// Random change of the volume.
		/// </summary>
		[AccessModifiable()]
		[Category("Sound")]
		[Description("Random change of the volume.")]
		public ushort RandomVolume
		{
			get => BitConverter.ToUInt16(this._header, 0x0C);
			set => BitConverter.GetBytes(value).CopyTo(this._header, 0x0C);
		}

		/// <summary>
		/// Samples the stich is made of.
		/// </summary>
		[Category("Samples")]
		[Description("Samples the stich is made of.")]
		[TypeConverter(typeof(ExpandableListConverter<StichSample>))]
		public List<StichSample> Samples { get; } = new List<StichSample>();

		/// <summary>
		/// Number of samples, up to 255.
		/// </summary>
		[AccessModifiable()]
		[Category("Samples")]
		[Description("Number of samples, up to 255.")]
		public int NumberOfSamples
		{
			get => this.Samples.Count;
			set
			{
				if (value < 0 || value > Byte.MaxValue) throw new ArgumentOutOfRangeException(nameof(value), $"A stich can have 0 to {Byte.MaxValue} samples");
				this.Samples.Resize(value);
			}
		}

		#endregion

		#region Main

		/// <summary>
		/// Makes a new stich for its manager.
		/// </summary>
		protected void MakeNew(string CName, ISoundStichManager manager)
		{
			this.Manager = manager;
			this.Volume = 0x7FFF;
			this._header[0x0E] = 0xCC;
			this._header[0x0F] = 0xCC;
			this.CollectionName = CName;
		}

		#endregion

		#region Methods

		// a name without the checks of CollectionName, for one read from a file
		internal void SetName(string name) => this._collection_name = name;

		internal void SetIndex(ushort index) => BitConverter.GetBytes(index).CopyTo(this._header, 0x06);

		/// <summary>
		/// Reads the stich from a header chunk and the samples chunk after it.
		/// </summary>
		/// <returns>False if the data is not a stich as the game reads it; the stich is not changed then.</returns>
		internal bool Read(byte[] header, byte[] samples)
		{
			if (header.Length != HeaderSize || samples.Length != header[0x09] * this.SampleSize) return false;

			this._header = header;
			this.Samples.Clear();
			for (int i = 0; i < header[0x09]; ++i) this.Samples.Add(StichSample.Read(samples, i * this.SampleSize, this.Wide));
			return true;
		}

		/// <summary>
		/// Writes the header chunk and the samples chunk of the stich.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Assemble(BinaryWriter bw)
		{
			this._header[0x09] = (byte)this.Samples.Count;
			bw.Write(HeaderID);
			bw.Write(HeaderSize);
			bw.Write(this._header);
			bw.Write(SamplesID);
			bw.Write(this.Samples.Count * this.SampleSize);
			foreach (var sample in this.Samples) sample.Write(bw, this.Wide);
		}

		/// <summary>
		/// Casts all attributes from this object to another one.
		/// </summary>
		/// <param name="CName">CollectionName of the new created object.</param>
		/// <returns>Memory casted copy of the object.</returns>
		public override Collectable MemoryCast(string CName)
		{
			var result = (SoundStich)Activator.CreateInstance(this.GetType());
			result.Manager = this.Manager;
			result._collection_name = CName;
			result._header = (byte[])this._header.Clone();

			BitConverter.GetBytes(RecordFields.StringToHash(CName)).CopyTo(result._header, 0x00);
			foreach (var sample in this.Samples) result.Samples.Add((StichSample)sample.PlainCopy());
			return result;
		}

		/// <summary>
		/// Returns CollectionName, kind and number of samples of this <see cref="SoundStich"/> as a string value.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString() => $"Collection Name: {this.CollectionName} | Game: {this.GameSTR} | {this.Type}, {this.Samples.Count} samples";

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
				writer.Write(this._header);
				writer.Write(this.Samples.Count);
				foreach (var sample in this.Samples) sample.Write(writer, this.Wide);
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
			this._header = reader.ReadBytes(HeaderSize);
			var count = reader.ReadInt32();
			var data = reader.ReadBytes(count * this.SampleSize);
			this.Samples.Clear();
			for (int i = 0; i < count; ++i) this.Samples.Add(StichSample.Read(data, i * this.SampleSize, this.Wide));
		}

		#endregion
	}
}
