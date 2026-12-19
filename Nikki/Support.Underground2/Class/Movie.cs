using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Support.Underground2.Framework;
using Nikki.Utils;
using System;
using System.ComponentModel;
using System.IO;
using System.Text;



namespace Nikki.Support.Underground2.Class
{
	/// <summary>
	/// A movie of the movie catalog (fe_movie_entries): the name of a movie in the MOVIES folder the front end can play.
	/// </summary>
	public class Movie : Collectable
	{
		#region Constants

		/// <summary>
		/// Size of the stored name, with its end.
		/// </summary>
		internal const int NameSize = 0x20;

		#endregion

		#region Fields

		private string _collection_name;

		// the name as stored, so that what follows its end is written back as the file had it
		private byte[] _name = new byte[NameSize];

		#endregion

		#region Main Properties

		/// <summary>
		/// Manager to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public MovieManager Manager { get; set; }

		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override GameINT GameINT => GameINT.Underground2;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override string GameSTR => GameINT.Underground2.ToString();

		/// <summary>
		/// Name of the movie, up to 31 characters.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Name of the movie, up to 31 characters.")]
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
		/// Number the game gives the movie: its place in the catalog, from 0.
		/// </summary>
		[ReadOnly(true)]
		[Category("Main")]
		[Description("Number the game gives the movie: its place in the catalog, from 0.")]
		public int Index => this.Manager?.IndexOf(this) ?? -1;

		#endregion

		#region Main

		/// <summary>
		/// Initializes new instance of <see cref="Movie"/>.
		/// </summary>
		public Movie() { }

		/// <summary>
		/// Initializes new instance of <see cref="Movie"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="MovieManager"/> to which this instance belongs to.</param>
		public Movie(string CName, MovieManager manager)
		{
			this.Manager = manager;
			this.CollectionName = CName;
		}

		#endregion

		#region Methods

		/// <summary>
		/// Reads the stored name.
		/// </summary>
		/// <returns>False if it is not a name.</returns>
		internal bool Read(byte[] name)
		{
			if (name.Length != NameSize) return false;
			var end = Array.IndexOf(name, (byte)0);
			if (end <= 0) return false;
			for (int i = 0; i < end; ++i) if (name[i] > 0x7F || name[i] <= 0x20) return false;

			this._name = (byte[])name.Clone();
			this._collection_name = Encoding.ASCII.GetString(name, 0, end);
			return true;
		}

		/// <summary>
		/// The stored name; its bytes change only when the name does.
		/// </summary>
		internal byte[] Stored()
		{
			var name = (byte[])this._name.Clone();
			var end = Array.IndexOf(name, (byte)0);
			if (end < 0 || Encoding.ASCII.GetString(name, 0, end) != this._collection_name)
			{
				Array.Clear(name, 0, NameSize);
				Encoding.ASCII.GetBytes(this._collection_name).CopyTo(name, 0);
			}

			return name;
		}

		/// <summary>
		/// Casts all attributes from this object to another one.
		/// </summary>
		/// <param name="CName">CollectionName of the new created object.</param>
		/// <returns>Memory casted copy of the object.</returns>
		public override Collectable MemoryCast(string CName) => new Movie()
		{
			Manager = this.Manager,
			_collection_name = CName,
		};

		/// <summary>
		/// Returns CollectionName, game and index of the movie as a string value.
		/// </summary>
		public override string ToString() => $"Collection Name: {this.CollectionName} | Game: {this.GameSTR} | Index: {this.Index}";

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
				writer.Write(this.Stored());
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
			if (!this.Read(reader.ReadBytes(NameSize))) throw new InvalidDataException("The movie is not as the game reads it");
			this._collection_name = name;
		}

		#endregion
	}
}
