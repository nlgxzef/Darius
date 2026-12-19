using CoreExtensions.Conversions;
using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Support.Underground1.Framework;
using Nikki.Support.Underground1.Parts.SubtitleParts;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text;



namespace Nikki.Support.Underground1.Class
{
	/// <summary>
	/// Subtitles of a movie, which the front end shows while it plays the movie of the same name.
	/// </summary>
	public class Subtitle : Collectable
	{
		#region Fields

		private string _collection_name;

		#endregion

		#region Main Properties

		/// <summary>
		/// Manager to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public SubtitleManager Manager { get; set; }

		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override GameINT GameINT => GameINT.Underground1;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override string GameSTR => GameINT.Underground1.ToString();

		/// <summary>
		/// Name of the movie the subtitles are for.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Name of the movie the subtitles are for.")]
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
		/// Lines of the subtitles, in the order they show.
		/// </summary>
		[Category("Lines")]
		[Description("Lines of the subtitles, in the order they show.")]
		[TypeConverter(typeof(ExpandableListConverter<SubtitleLine>))]
		public List<SubtitleLine> Lines { get; } = new List<SubtitleLine>();

		/// <summary>
		/// Number of lines.
		/// </summary>
		[AccessModifiable()]
		[Category("Lines")]
		[Description("Number of lines.")]
		public int NumberOfLines
		{
			get => this.Lines.Count;
			set
			{
				if (value < 0) throw new ArgumentOutOfRangeException(nameof(value), "The number of lines cannot be negative");
				this.Lines.Resize(value);
			}
		}

		#endregion

		#region Main

		/// <summary>
		/// Initializes new instance of <see cref="Subtitle"/>.
		/// </summary>
		public Subtitle() { }

		/// <summary>
		/// Initializes new instance of <see cref="Subtitle"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="SubtitleManager"/> to which this instance belongs to.</param>
		public Subtitle(string CName, SubtitleManager manager)
		{
			this.Manager = manager;
			this.CollectionName = CName;
		}

		#endregion

		#region Methods

		/// <summary>
		/// Reads the subtitles of a movie as LoaderSubTitles does.
		/// </summary>
		/// <returns>False if they are not as the game reads them.</returns>
		internal bool Read(BinaryReader br, long end)
		{
			if (br.BaseStream.Position + 4 > end) return false;
			var count = br.ReadInt32();
			if (count < 0 || br.BaseStream.Position + 8L * count > end) return false;

			var times = new int[count];
			var keys = new uint[count];
			for (int i = 0; i < count; ++i) times[i] = br.ReadInt32();
			for (int i = 0; i < count; ++i) keys[i] = br.ReadUInt32();

			// the name ends with 1 to 4 zeros, up to the next 4 byte boundary from where it starts
			var bytes = new List<byte>();
			while (true)
			{
				if (br.BaseStream.Position >= end) return false;
				var b = br.ReadByte();
				if (b == 0) break;
				if (b > 0x7F || b <= 0x20) return false;
				bytes.Add(b);
			}

			if (bytes.Count == 0) return false;
			var pad = 3 - bytes.Count % 4;
			if (br.BaseStream.Position + pad > end) return false;
			for (int i = 0; i < pad; ++i) if (br.ReadByte() != 0) return false;

			this._collection_name = Encoding.ASCII.GetString(bytes.ToArray());
			this.Lines.Clear();
			for (int i = 0; i < count; ++i) this.Lines.Add(new SubtitleLine() { Time = times[i], Key = keys[i] });
			return true;
		}

		/// <summary>
		/// Writes the subtitles of the movie.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Assemble(BinaryWriter bw)
		{
			bw.Write(this.Lines.Count);
			foreach (var line in this.Lines) bw.Write(line.Time);
			foreach (var line in this.Lines) bw.Write(line.Key);
			var name = Encoding.ASCII.GetBytes(this._collection_name);
			bw.Write(name);
			bw.Write(new byte[4 - name.Length % 4]);
		}

		/// <summary>
		/// Casts all attributes from this object to another one.
		/// </summary>
		/// <param name="CName">CollectionName of the new created object.</param>
		/// <returns>Memory casted copy of the object.</returns>
		public override Collectable MemoryCast(string CName)
		{
			var result = new Subtitle()
			{
				Manager = this.Manager,
				_collection_name = CName,
			};

			foreach (var line in this.Lines) result.Lines.Add((SubtitleLine)line.PlainCopy());
			return result;
		}

		/// <summary>
		/// Returns CollectionName, game and number of lines as a string value.
		/// </summary>
		public override string ToString() => $"Collection Name: {this.CollectionName} | Game: {this.GameSTR} | {this.Lines.Count} lines";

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
			if (!this.Read(reader, ms.Length)) throw new InvalidDataException("The subtitles are not as the game reads them");
			this._collection_name = name;
		}

		#endregion
	}
}
