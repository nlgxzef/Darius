using CoreExtensions.Conversions;
using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Support.MostWanted.Framework;
using Nikki.Support.MostWanted.Parts.ShakeParts;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text;



namespace Nikki.Support.MostWanted.Class
{
	/// <summary>
	/// A camera shake track of chunk 0x0003B211 (ICECameras): the keys of a shake that ICE cameras play, such as Jog or
	/// WalkSlow. The game finds it by its name.
	/// </summary>
	public class IceShake : Collectable
	{
		#region Constants

		internal const int HeaderSize = 0x20;
		internal const int KeySize = 0x18;
		internal const int MaxKeys = 120;
		internal const int NameSize = 14;

		#endregion

		#region Fields

		private string _collection_name;

		// struct ICEShakeTrack before its keys, with the list links and group the game sets when it loads it
		private byte[] _header = new byte[HeaderSize];

		#endregion

		#region Main Properties

		/// <summary>
		/// Manager to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public IceShakeManager Manager { get; set; }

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
		/// Name of the shake, up to 13 characters; ICE cameras find it by it.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Name of the shake, up to 13 characters; ICE cameras find it by it.")]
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
		/// Keys of the shake, up to 120.
		/// </summary>
		[Category("Keys")]
		[Description("Keys of the shake, up to 120.")]
		[TypeConverter(typeof(ExpandableListConverter<ShakeKey>))]
		public List<ShakeKey> Keys { get; } = new List<ShakeKey>();

		/// <summary>
		/// Number of keys, up to 120.
		/// </summary>
		[AccessModifiable()]
		[Category("Keys")]
		[Description("Number of keys, up to 120.")]
		public int NumberOfKeys
		{
			get => this.Keys.Count;
			set
			{
				if (value < 0 || value > MaxKeys) throw new ArgumentOutOfRangeException(nameof(value), $"A shake can have 0 to {MaxKeys} keys");
				this.Keys.Resize(value);
			}
		}

		#endregion

		#region Main

		/// <summary>
		/// Initializes new instance of <see cref="IceShake"/>.
		/// </summary>
		public IceShake() { }

		/// <summary>
		/// Initializes new instance of <see cref="IceShake"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="IceShakeManager"/> to which this instance belongs to.</param>
		public IceShake(string CName, IceShakeManager manager)
		{
			this.Manager = manager;
			this.CollectionName = CName;
		}

		#endregion

		#region Methods

		/// <summary>
		/// Reads a shake track at the reader's position.
		/// </summary>
		/// <returns>False if it is not a track as the game reads it; the shake is not changed then.</returns>
		internal bool Read(BinaryReader br, long end)
		{
			if (br.BaseStream.Position + HeaderSize > end) return false;

			var header = br.ReadBytes(HeaderSize);
			var count = BitConverter.ToInt16(header, 0x0C);
			if (count < 0 || count > MaxKeys || br.BaseStream.Position + count * KeySize > end) return false;

			var zero = Array.IndexOf(header, (byte)0, 0x0F, NameSize);
			var name = Encoding.ASCII.GetString(header, 0x0F, (zero < 0 ? 0x0F + NameSize : zero) - 0x0F);
			if (name.Length == 0) return false;

			this._header = header;
			this._collection_name = name;
			this.Keys.Clear();

			for (int i = 0; i < count; ++i)
			{
				this.Keys.Add(new ShakeKey()
				{
					Q1 = br.ReadSingle(),
					Q2 = br.ReadSingle(),
					Q3 = br.ReadSingle(),
					P1 = br.ReadSingle(),
					P2 = br.ReadSingle(),
					P3 = br.ReadSingle(),
				});
			}

			return true;
		}

		/// <summary>
		/// Writes the shake track.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Assemble(BinaryWriter bw)
		{
			var header = (byte[])this._header.Clone();
			BitConverter.GetBytes((short)this.Keys.Count).CopyTo(header, 0x0C);

			// the name's bytes change only when it does, so an unchanged one keeps what followed its end
			var old = Array.IndexOf(header, (byte)0, 0x0F, NameSize);
			var stored = Encoding.ASCII.GetString(header, 0x0F, (old < 0 ? 0x0F + NameSize : old) - 0x0F);
			if (stored != this._collection_name)
			{
				Array.Clear(header, 0x0F, NameSize);
				Encoding.ASCII.GetBytes(this._collection_name).CopyTo(header, 0x0F);
			}

			bw.Write(header);

			foreach (var key in this.Keys)
			{
				bw.Write(key.Q1);
				bw.Write(key.Q2);
				bw.Write(key.Q3);
				bw.Write(key.P1);
				bw.Write(key.P2);
				bw.Write(key.P3);
			}
		}

		/// <summary>
		/// Casts all attributes from this object to another one.
		/// </summary>
		/// <param name="CName">CollectionName of the new created object.</param>
		/// <returns>Memory casted copy of the object.</returns>
		public override Collectable MemoryCast(string CName)
		{
			var result = new IceShake()
			{
				Manager = this.Manager,
				_collection_name = CName,
				_header = (byte[])this._header.Clone(),
			};

			foreach (var key in this.Keys) result.Keys.Add((ShakeKey)key.PlainCopy());
			return result;
		}

		/// <summary>
		/// Returns CollectionName and number of keys of this <see cref="IceShake"/> as a string value.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString() => $"Collection Name: {this.CollectionName} | Game: {this.GameSTR} | {this.Keys.Count} keys";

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
			if (!this.Read(reader, ms.Length)) throw new InvalidDataException("The shake is not as the game reads it");
			this._collection_name = name;
		}

		#endregion
	}
}
