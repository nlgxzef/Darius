using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Support.Shared.Framework;
using Nikki.Utils;
using System;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.Shared.Class
{
	/// <summary>
	/// A font of a game, which is one chunk. A font that was not changed is written as the file had it.
	/// </summary>
	public abstract class FontBase : Collectable
	{
		#region Fields

		private string _collection_name;

		// the chunk data as the file has it, and what Build gave for it right after it was read
		private byte[] _loaded;
		private byte[] _snapshot;

		// the name the font was listed under when it was read; its own name may differ (a second font of the same name)
		private string _listed_name;

		#endregion

		#region Main Properties

		/// <summary>
		/// Manager to which the font belongs to.
		/// </summary>
		[Browsable(false)]
		public IFontManager Manager { get; set; }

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
		/// ID of the chunk of the font.
		/// </summary>
		[Browsable(false)]
		public abstract BinBlockID ChunkID { get; }

		/// <summary>
		/// Collection name of the variable: the name of the font.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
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
		/// True while the font has the name it was read with.
		/// </summary>
		protected bool KeepsLoadedName => this._listed_name != null && this._collection_name == this._listed_name;

		#endregion

		#region Methods

		/// <summary>
		/// Reads the fields of the font from the data of its chunk.
		/// </summary>
		/// <returns>False if the data is not a font.</returns>
		protected abstract bool Parse(byte[] data);

		/// <summary>
		/// Makes the data of the chunk of the font from its fields.
		/// </summary>
		protected abstract byte[] Build();

		/// <summary>
		/// Name the font has in its own data.
		/// </summary>
		internal abstract string NameFromData();

		/// <summary>
		/// Sets the fields of a font made from nothing.
		/// </summary>
		protected abstract void SetDefaults();

		internal void MakeNew(string name, IFontManager manager)
		{
			this.Manager = manager;
			this.SetDefaults();
			this.CollectionName = name;
		}

		/// <summary>
		/// Reads the font from the data of its chunk.
		/// </summary>
		/// <param name="data">Data of the chunk, after its ID and size.</param>
		/// <param name="listed">Gives the name to list the font under from the name it has; null to keep the name.</param>
		/// <returns>False if the data is not a font.</returns>
		internal bool Load(byte[] data, Func<string, string> listed = null)
		{
			if (!this.Parse(data)) return false;
			var name = this.NameFromData();
			this._collection_name = this._listed_name = listed?.Invoke(name) ?? name;
			this._loaded = data;
			this._snapshot = this.Build();
			return true;
		}

		/// <summary>
		/// Data of the chunk of the font, as it is written to the file.
		/// </summary>
		public byte[] GetData()
		{
			var data = this.Build();
			return this._loaded != null && data.AsSpan().SequenceEqual(this._snapshot) ? this._loaded : data;
		}

		/// <summary>
		/// Writes the chunk of the font.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Assemble(BinaryWriter bw)
		{
			var data = this.GetData();
			bw.WriteEnum(this.ChunkID);
			bw.Write(data.Length);
			bw.Write(data);
		}

		/// <summary>
		/// Casts all attributes from this object to another one.
		/// </summary>
		/// <param name="CName">CollectionName of the new created object.</param>
		/// <returns>Memory casted copy of the object.</returns>
		public override Collectable MemoryCast(string CName)
		{
			var result = (FontBase)Activator.CreateInstance(this.GetType());
			result.Manager = this.Manager;
			result.Load((byte[])this.GetData().Clone());
			result._listed_name = null;
			result.CollectionName = CName;
			return result;
		}

		/// <summary>
		/// A character and its code, as they are shown in lists.
		/// </summary>
		public static string DescribeCharacter(ushort code)
		{
			var c = (char)code;
			return Char.IsControl(c) || Char.IsWhiteSpace(c) || Char.IsSurrogate(c) ? $"0x{code:X2}" : $"{c} (0x{code:X2})";
		}

		/// <summary>
		/// The character of a code as text, or an empty string for a control character or half of a surrogate pair,
		/// which can't be shown on its own.
		/// </summary>
		/// <param name="code">Unicode code of the character.</param>
		/// <returns>The character as text.</returns>
		public static string ShowCharacter(ushort code)
		{
			var c = (char)code;
			return Char.IsControl(c) || Char.IsSurrogate(c) ? String.Empty : c.ToString();
		}

		/// <summary>
		/// The code of a character typed as text.
		/// </summary>
		/// <param name="text">Text of exactly one character.</param>
		/// <param name="max">Largest code the font can have.</param>
		/// <returns>The code of the character.</returns>
		/// <exception cref="ArgumentException">The text isn't one character, or its code is above <paramref name="max"/>.</exception>
		public static int ReadSymbol(string text, int max)
		{
			if (String.IsNullOrEmpty(text) || text.Length != 1)
			{

				throw new ArgumentException("Type exactly one character; set Character to give its code instead");

			}

			if (text[0] > max)
			{

				throw new ArgumentException($"The code of {text} is 0x{(int)text[0]:X4}, above 0x{max:X2}, the largest this font can have");

			}

			return text[0];
		}

		/// <summary>
		/// Returns CollectionName and GameINT of the font as a string value.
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
				var data = this.GetData();
				writer.WriteNullTermUTF8(this._collection_name);
				writer.Write(data.Length);
				writer.Write(data);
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
			if (!this.Load(reader.ReadBytes(reader.ReadInt32()), _ => name)) throw new InvalidDataException("The file does not have a font");
		}

		#endregion
	}
}
