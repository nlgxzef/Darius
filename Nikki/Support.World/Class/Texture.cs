using CoreExtensions.Conversions;
using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Exception;
using Nikki.Utils;
using Nikki.Utils.DDS;
using Nikki.Utils.EA;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;



namespace Nikki.Support.World.Class
{
	/// <summary>
	/// <see cref="Texture"/> is a collection of dds image data used by NFS World. Its header has Carbon's settings with wider
	/// sizes and without palettes: 0x90 bytes, then the name, and a format record of 0x20 bytes (the FourCC and whether it is
	/// a cube map). The bytes whose meaning is not known are kept as they were read.
	/// </summary>
	public class Texture : Shared.Class.Texture
	{
		#region Fields

		/// <summary>
		/// Size of the header before the name.
		/// </summary>
		public const int HeaderSize = 0x90;

		/// <summary>
		/// Size of the format record of a texture.
		/// </summary>
		public const int FormatSize = 0x20;

		/// <summary>
		/// Longest name a texture header holds.
		/// </summary>
		public const int MaxNameLength = 0x22;

		/// <summary>
		/// Size of the header and format record at the end of the data of a compressed texture: the name has room for
		/// <see cref="MaxNameLength"/> characters there.
		/// </summary>
		public const int CompressedHeaderSize = HeaderSize + 1 + 0x23 + FormatSize;

		// written after the class key in every NFS World texture
		private const uint DefaultHeaderHash = 0x1883E244;

		private string _collection_name;
		private uint _binkey;

		[MemoryCastable()]
		private TextureCompressionType _compression = TextureCompressionType.TEXCOMP_32BIT;

		[MemoryCastable()]
		private int _area = 0;

		[MemoryCastable()]
		private byte _used_flag = 0;

		private byte[] _header = NewHeader();
		private byte[] _format = new byte[FormatSize];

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
		/// <see cref="TPKBlock"/> to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public TPKBlock TPK { get; set; }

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
				if (String.IsNullOrWhiteSpace(value))
				{

					throw new ArgumentNullException("This value cannot be left empty.");

				}

				if (value.Contains(" "))
				{

					throw new Exception("CollectionName cannot contain whitespace.");

				}

				var key = value.BinHash();
				var type = KeyType.BINKEY;

				if (this.TPK?.GetTextureIndex(key, type) != -1)
				{

					throw new CollectionExistenceException(value);

				}

				this._collection_name = value;
				this._binkey = key;
			}
		}

		/// <summary>
		/// Binary memory hash of the collection name.
		/// </summary>
		[Category("Main")]
		[TypeConverter(typeof(HexConverter))]
		public override uint BinKey => this._binkey;

		/// <summary>
		/// Vault memory hash of the collection name.
		/// </summary>
		[Category("Main")]
		[TypeConverter(typeof(HexConverter))]
		public override uint VltKey => this._collection_name.VltHash();

		/// <summary>
		/// Compression type value of the texture.
		/// </summary>
		[Category("Primary")]
		public override TextureCompressionType Compression => this._compression;

		/// <summary>
		/// True if the texture is a cube map: six faces one after another.
		/// </summary>
		[Category("Primary")]
		public bool IsCubeMap => BitConverter.ToInt32(this._format, 0x10) != 0;

		/// <summary>
		/// Where the texture's data was in the file, among the other textures; new textures go last. Compressed packs keep
		/// their data in an order of their own, which saving keeps.
		/// </summary>
		[Browsable(false)]
		internal int DataOrder { get; set; } = Int32.MaxValue;

		/// <summary>
		/// Bytes padding the texture's data to 0x80 in a pack that is not compressed, as they were read; some packs have
		/// other bytes than zeros there.
		/// </summary>
		[Browsable(false)]
		internal byte[] DataPadding { get; set; }

		#endregion

		#region Main

		/// <summary>
		/// Initializes new instance of <see cref="Texture"/>.
		/// </summary>
		public Texture() { }

		/// <summary>
		/// Initializes new instance of <see cref="Texture"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="tpk"><see cref="TPKBlock"/> to which this instance belongs to.</param>
		public Texture(string CName, TPKBlock tpk)
		{
			this.TPK = tpk;
			this._collection_name = CName;
			this._binkey = CName.BinHash();
			this.PaletteOffset = -1;
		}

		/// <summary>
		/// Initializes new instance of <see cref="Texture"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="filename">Filename of the texture to import.</param>
		/// <param name="tpk"><see cref="TPKBlock"/> to which this instance belongs to.</param>
		public Texture(string CName, string filename, TPKBlock tpk)
		{
			this.TPK = tpk;
			this._collection_name = CName;
			this._binkey = CName.BinHash();
			this.PaletteOffset = -1;
			this.Initialize(filename);
		}

		/// <summary>
		/// Initializes new instance of <see cref="Texture"/>.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		/// <param name="tpk"><see cref="TPKBlock"/> to which this instance belongs to.</param>
		public Texture(BinaryReader br, TPKBlock tpk)
		{
			this.TPK = tpk;
			this.Disassemble(br);
		}

		#endregion

		#region Methods

		private static byte[] NewHeader()
		{
			var header = new byte[HeaderSize];
			BitConverter.GetBytes(DefaultHeaderHash).CopyTo(header, 0x14);
			return header;
		}

		/// <summary>
		/// Length of the name as written after the header: the name, its null and the bytes making the header end on 4 bytes.
		/// </summary>
		private int NameFieldLength(int length) => length + 1 + ((4 - (HeaderSize + 1 + length + 1) % 4) % 4);

		private static int Log2(int value)
		{
			int result = 0;
			while (value > 1) { value >>= 1; ++result; }
			return result;
		}

		/// <summary>
		/// Assembles <see cref="Texture"/> header into a byte array.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write <see cref="Texture"/> header with.</param>
		public override void Assemble(BinaryWriter bw)
		{
			bw.Write(this.GetHeader());

			int length = Math.Min(this._collection_name.Length, MaxNameLength);
			int field = this.NameFieldLength(length);
			bw.Write((byte)field);

			for (int i = 0; i < length; ++i) bw.Write((byte)this._collection_name[i]);
			for (int i = length; i < field; ++i) bw.Write((byte)0);
		}

		/// <summary>
		/// Assembles the header the way a compressed pack keeps it after the texture's data: the name in a field of its
		/// largest size, then the format record.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write with.</param>
		internal void AssembleCompressed(BinaryWriter bw)
		{
			bw.Write(this.GetHeader());

			int length = Math.Min(this._collection_name.Length, MaxNameLength);
			bw.Write((byte)this.NameFieldLength(length));

			var name = new byte[0x23];
			for (int i = 0; i < length; ++i) name[i] = (byte)this._collection_name[i];
			bw.Write(name);

			this.AssembleFormat(bw);
		}

		/// <summary>
		/// Writes the format record of the texture: as it was read, or as set when the texture was imported, since it can
		/// hold formats Nikki does not know (as ATI2 of the normal maps).
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write with.</param>
		internal void AssembleFormat(BinaryWriter bw) => bw.Write(this._format);

		/// <summary>
		/// Reads the format record of the texture.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read with.</param>
		internal void DisassembleFormat(BinaryReader br) => this._format = br.ReadBytes(FormatSize);

		private byte[] GetHeader()
		{
			var header = (byte[])this._header.Clone();
			using var ms = new MemoryStream(header);
			using var bw = new BinaryWriter(ms);

			bw.BaseStream.Position = 0x0C;
			bw.Write(this._binkey);
			bw.Write(this.ClassKey);
			bw.BaseStream.Position = 0x18;
			bw.Write(this.Size);
			bw.Write(this._area);
			bw.Write((int)this.Width);
			bw.Write((int)this.Height);
			bw.Write(Log2(this.Width));
			bw.Write(Log2(this.Height));
			bw.WriteEnum(this._compression);
			bw.Write(this.Mipmaps);
			bw.WriteEnum(this.TileableUV);
			bw.Write(this.BiasLevel);
			bw.Write(this.RenderingOrder);
			bw.WriteEnum(this.ScrollType);
			bw.Write(this._used_flag);
			bw.Write(this.ApplyAlphaSort);
			bw.WriteEnum(this.AlphaUsageType);
			bw.WriteEnum(this.AlphaBlendType);
			bw.Write(this.Flags);
			bw.WriteEnum(this.MipmapBiasType);
			bw.BaseStream.Position = 0x3E;
			bw.Write(this.ScrollTimestep);
			bw.Write(this.ScrollSpeedS);
			bw.Write(this.ScrollSpeedT);
			bw.Write(this.OffsetS);
			bw.Write(this.OffsetT);
			bw.Write(this.ScaleS);
			bw.Write(this.ScaleT);
			bw.Write(this.Size);
			bw.Write(this.Offset);

			return header;
		}

		/// <summary>
		/// Disassembles array into <see cref="Texture"/> header properties.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read <see cref="Texture"/> header with.</param>
		public override void Disassemble(BinaryReader br)
		{
			this._header = br.ReadBytes(HeaderSize);

			using (var ms = new MemoryStream(this._header))
			using (var reader = new BinaryReader(ms))
			{

				reader.BaseStream.Position = 0x0C;
				this._binkey = reader.ReadUInt32();
				this.ClassKey = reader.ReadUInt32();
				reader.BaseStream.Position = 0x18;
				this.Size = reader.ReadInt32();
				this._area = reader.ReadInt32();
				this.Width = (short)reader.ReadInt32();
				this.Height = (short)reader.ReadInt32();
				reader.BaseStream.Position += 8; // logs
				this._compression = reader.ReadEnum<TextureCompressionType>();
				this.Mipmaps = reader.ReadByte();
				this.TileableUV = reader.ReadEnum<TextureTileableType>();
				this.BiasLevel = reader.ReadByte();
				this.RenderingOrder = reader.ReadByte();
				this.ScrollType = reader.ReadEnum<TextureScrollType>();
				this._used_flag = reader.ReadByte();
				this.ApplyAlphaSort = reader.ReadByte();
				this.AlphaUsageType = reader.ReadEnum<TextureAlphaUsageType>();
				this.AlphaBlendType = reader.ReadEnum<TextureAlphaBlendType>();
				this.Flags = reader.ReadByte();
				this.MipmapBiasType = reader.ReadEnum<TextureMipmapBiasType>();
				reader.BaseStream.Position = 0x3E;
				this.ScrollTimestep = reader.ReadInt16();
				this.ScrollSpeedS = reader.ReadInt16();
				this.ScrollSpeedT = reader.ReadInt16();
				this.OffsetS = reader.ReadInt16();
				this.OffsetT = reader.ReadInt16();
				this.ScaleS = reader.ReadInt16();
				this.ScaleT = reader.ReadInt16();
				reader.BaseStream.Position += 4; // the size again
				this.Offset = reader.ReadInt32();

			}

			this.PaletteSize = 0;
			this.PaletteOffset = -1;

			// Get texture name
			int len = br.ReadByte();
			var cname = br.ReadNullTermUTF8(len);

			if (!Map.BinKeys.TryGetValue(this._binkey, out this._collection_name))
			{

				this._collection_name = cname;
				this._collection_name.BinHash();

			}
		}

		/// <summary>
		/// Gets .dds data along with the .dds header.
		/// </summary>
		/// <returns>.dds texture as a byte array.</returns>
		/// <param name="make_no_palette">True if palette should be decompressed into
		/// 32 bpp DDS; false otherwise.</param>
		public override byte[] GetDDSArray(bool make_no_palette)
		{
			var generator = new Generator(this, make_no_palette);
			return generator.GetDDSTexture();
		}

		/// <summary>
		/// Initializes all properties of the new <see cref="Texture"/>.
		/// </summary>
		/// <param name="filename">Filename of the .dds texture passed.</param>
		protected override void Initialize(string filename)
		{
			var data = File.ReadAllBytes(filename);

			var generator = new Generator(data, false);
			generator.GetDDSSettings();

			if (generator.PaletteSize != 0)
			{

				throw new NotSupportedException("NFS World does not use textures with palettes");

			}

			this.Size = generator.Size;
			this.PaletteSize = 0;
			this._area = generator.Area;
			this.Width = (short)generator.Width;
			this.Height = (short)generator.Height;
			this.Mipmaps = (byte)generator.MipMaps;
			this._compression = generator.Compression;
			this.Data = generator.Buffer;
			BitConverter.GetBytes(Comp.GetInt(this._compression)).CopyTo(this._format, 0x0C);

			// Default all other values
			this.ScrollTimestep = 0;
			this.ScrollSpeedS = 0;
			this.ScrollSpeedT = 0;
			this.OffsetS = 0;
			this.OffsetT = 0x100;
			this.ScaleS = 0x100;
			this.ScaleT = 0;
		}

		/// <summary>
		/// Reads .dds data from the <see cref="TPKBlock"/>.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		/// <param name="forced">If forced, ignores internal offset and reads data
		/// starting at the pointer passed.</param>
		public override void ReadData(BinaryReader br, bool forced)
		{
			if (forced)
			{

				this.Data = br.ReadBytes(this.Size);

			}
			else
			{

				var offset = br.BaseStream.Position;
				br.BaseStream.Position = offset + this.Offset;
				this.Data = br.ReadBytes(this.Size);

				// keep what pads the data to 0x80, which is not always zeros
				int padding = (0x80 - (this.Offset + this.Size) % 0x80) % 0x80;
				padding = (int)Math.Min(padding, br.BaseStream.Length - br.BaseStream.Position);
				this.DataPadding = br.ReadBytes(padding);
				br.BaseStream.Position = offset;

			}
		}

		/// <summary>
		/// Casts all attributes from this object to another one.
		/// </summary>
		/// <param name="CName">CollectionName of the new created object.</param>
		/// <returns>Memory casted copy of the object.</returns>
		public override Collectable MemoryCast(string CName)
		{
			var result = new Texture(CName, this.TPK);
			base.MemoryCast(this, result);
			// A copy under the same name, as in a copied texture pack, keeps the key: names cut short in the file
			// don't hash to it
			if (CName == this._collection_name) result._binkey = this._binkey;
			CopyMemory(this, result);
			result._header = (byte[])this._header.Clone();
			result._format = (byte[])this._format.Clone();
			result.Size = this.Size;
			result.Width = this.Width;
			result.Height = this.Height;
			result.Mipmaps = this.Mipmaps;
			return result;
		}

		/// <summary>
		/// Returns CollectionName, BinKey and GameSTR of this <see cref="Texture"/>
		/// as a string value.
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
		/// Serializes instance into a byte array and stores it in the file provided: the name, the header and the format
		/// record as the game has them, then the data in parts of 0x8000 bytes.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public override void Serialize(BinaryWriter bw)
		{
			byte[] array;
			var datalist = new List<byte[]>();

			var size = this.DataLength >> 15;
			var modulo = this.DataLength % 0x8000;

			using (var ms = new MemoryStream(0x100 + this._collection_name.Length))
			using (var writer = new BinaryWriter(ms))
			{

				writer.WriteNullTermUTF8(this._collection_name);
				writer.Write(this.GetHeader());
				this.AssembleFormat(writer);
				writer.Write(modulo == 0 ? size : size + 1);

				array = Interop.Compress(ms.ToArray(), LZCompressionType.RAWW);
				datalist.Add(array);

			}

			var data = this.Data;

			for (int loop = 0; loop <= size; ++loop)
			{

				var total = loop == size ? modulo : 0x8000;

				if (total == 0) break;

				var temp = new byte[total];
				Array.Copy(data, loop << 15, temp, 0, total);
				array = Interop.Compress(temp, LZCompressionType.RAWW);
				datalist.Add(array);

			}

			var sum = datalist.Aggregate(0, (res, arr) => res += arr.Length);
			sum += datalist.Count << 2;
			var header = new SerializationHeader(sum, this.GameINT, "TEXTURE");
			header.Write(bw);
			bw.Write(sum);

			foreach (var arr in datalist)
			{

				bw.Write(arr.Length);
				bw.Write(arr);

			}
		}

		/// <summary>
		/// Deserializes byte array into an instance by loading data from the file provided.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public override void Deserialize(BinaryReader br)
		{
			br.BaseStream.Position += 4;
			int size = br.ReadInt32();
			var array = br.ReadBytes(size);

			array = Interop.Decompress(array);

			using var ms = new MemoryStream(array);
			using var reader = new BinaryReader(ms);

			var cname = reader.ReadNullTermUTF8();

			// the header is read as the game has it, with a name field it does not use here
			var header = reader.ReadBytes(HeaderSize);
			using (var hs = new MemoryStream(header.Concat(new byte[] { 0 }).ToArray()))
			using (var hr = new BinaryReader(hs))
			{

				this.Disassemble(hr);

			}

			this._collection_name = cname;
			this._binkey = cname.BinHash();
			this.DisassembleFormat(reader);
			var count = reader.ReadInt32();

			var data = new byte[this.Size];

			for (int loop = 0; loop < count; ++loop)
			{

				var total = br.ReadInt32();
				var temp = br.ReadBytes(total);
				temp = Interop.Decompress(temp);
				Array.Copy(temp, 0, data, loop << 15, temp.Length);

			}

			this.Data = data;
		}

		#endregion
	}
}
