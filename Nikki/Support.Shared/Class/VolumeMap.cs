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
	/// The volume texture of chunk 0x30300200 (DDSTexture): a whole .dds file the game makes a volume texture of
	/// (D3DXCreateVolumeTextureFromFileInMemory) and gives the shaders as VOLUMEMAP_TEXTURE. The file does not name it;
	/// it is listed as VOLUMEMAP_TEXTURE. The game keeps one, so a file has at most one, and it is changed by importing
	/// a .dds volume texture over it.
	/// </summary>
	public abstract class VolumeMap : Collectable
	{
		#region Constants

		/// <summary>
		/// Name the volume map is listed under, the shader parameter it is given to.
		/// </summary>
		public const string DefaultName = "VOLUMEMAP_TEXTURE";

		private const uint DDSMagic = 0x20534444; // "DDS "
		private const int HeaderSize = 0x80;
		private const uint VolumeFlag = 0x200000; // DDSCAPS2_VOLUME

		#endregion

		#region Fields

		private string _collection_name = DefaultName;
		private byte[] _data = Array.Empty<byte>();

		#endregion

		#region Main Properties

		/// <summary>
		/// Manager to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public IVolumeMapManager Manager { get; set; }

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
		/// Collection name of the variable. The file does not keep it.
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

		#endregion

		#region Texture Properties

		/// <summary>
		/// Width of the volume texture in texels.
		/// </summary>
		[Category("Texture")]
		[Description("Width of the volume texture in texels.")]
		public int Width => this.HeaderInt(0x10);

		/// <summary>
		/// Height of the volume texture in texels.
		/// </summary>
		[Category("Texture")]
		[Description("Height of the volume texture in texels.")]
		public int Height => this.HeaderInt(0x0C);

		/// <summary>
		/// Depth of the volume texture in texels (slices).
		/// </summary>
		[Category("Texture")]
		[Description("Depth of the volume texture in texels (slices).")]
		public int Depth => this.HeaderInt(0x18);

		/// <summary>
		/// Number of mipmaps of the volume texture.
		/// </summary>
		[Category("Texture")]
		[Description("Number of mipmaps of the volume texture.")]
		public int Mipmaps => Math.Max(1, this.HeaderInt(0x1C));

		/// <summary>
		/// Pixel format of the volume texture.
		/// </summary>
		[Category("Texture")]
		[Description("Pixel format of the volume texture.")]
		public string Format => DescribeFormat(this._data);

		/// <summary>
		/// Size of the .dds file in bytes.
		/// </summary>
		[Category("Texture")]
		[Description("Size of the .dds file in bytes.")]
		public int FileSize => this._data.Length;

		#endregion

		#region Methods

		/// <summary>
		/// Sets the defaults of a new volume map; one is never made empty, it is imported.
		/// </summary>
		protected void MakeNew(string name, IVolumeMapManager manager)
		{
			this.Manager = manager;
			this.CollectionName = name;
		}

		private int HeaderInt(int offset) => this._data.Length >= offset + 4 ? BitConverter.ToInt32(this._data, offset) : 0;

		/// <summary>
		/// The .dds file of the volume map, as the file has it.
		/// </summary>
		public byte[] GetData() => this._data;

		/// <summary>
		/// Replaces the volume map with the .dds file given, which has to be a volume texture.
		/// </summary>
		/// <param name="dds">The .dds file.</param>
		public void SetData(byte[] dds)
		{
			var error = Check(dds);
			if (error != null) throw new InvalidDataException(error);
			this._data = dds;
		}

		internal void Load(byte[] dds) => this._data = dds;

		// a name without the checks of CollectionName, for one that takes the place of another
		internal void SetName(string name) => this._collection_name = name;

		/// <summary>
		/// Why the data given is not a .dds volume texture, or null if it is one.
		/// </summary>
		/// <param name="dds">The data to check.</param>
		public static string Check(byte[] dds)
		{
			if (dds is null || dds.Length < HeaderSize || BitConverter.ToUInt32(dds, 0) != DDSMagic)
			{
				return "The file is not a .dds file";
			}

			if ((BitConverter.ToUInt32(dds, 0x70) & VolumeFlag) == 0)
			{
				return "The .dds file is not a volume texture (it has no depth); the game makes a volume texture of it";
			}

			return null;
		}

		private static string DescribeFormat(byte[] dds)
		{
			if (dds.Length < HeaderSize) return String.Empty;

			var flags = BitConverter.ToUInt32(dds, 0x50);
			if ((flags & 0x4) != 0) // fourCC
			{
				var fourcc = System.Text.Encoding.ASCII.GetString(dds, 0x54, 4).TrimEnd('\0');
				return fourcc.Length > 0 ? fourcc : $"0x{BitConverter.ToUInt32(dds, 0x54):X8}";
			}

			var bits = BitConverter.ToInt32(dds, 0x58);
			var r = BitConverter.ToUInt32(dds, 0x5C);
			var g = BitConverter.ToUInt32(dds, 0x60);
			var b = BitConverter.ToUInt32(dds, 0x64);
			var a = (flags & 0x1) != 0 ? BitConverter.ToUInt32(dds, 0x68) : 0;

			if (bits == 32 && r == 0x00FF0000 && g == 0x0000FF00 && b == 0x000000FF) return a != 0 ? "A8R8G8B8" : "X8R8G8B8";
			if (bits == 32 && r == 0x000000FF && g == 0x0000FF00 && b == 0x00FF0000) return a != 0 ? "A8B8G8R8" : "X8B8G8R8";
			return $"{bits}-bit (R 0x{r:X}, G 0x{g:X}, B 0x{b:X}, A 0x{a:X})";
		}

		/// <summary>
		/// A slice of the largest mipmap as a .dds file of its own (a 2D texture), to show it.
		/// </summary>
		/// <param name="slice">Index of the slice, from 0 to <see cref="Depth"/> - 1.</param>
		/// <returns>The .dds file of the slice, or null if the format is not known or the data is cut short.</returns>
		public byte[] GetSlice(int slice)
		{
			if (Check(this._data) != null || slice < 0 || slice >= Math.Max(1, this.Depth)) return null;

			int width = Math.Max(1, this.Width);
			int height = Math.Max(1, this.Height);
			var flags = BitConverter.ToUInt32(this._data, 0x50);
			long size;

			if ((flags & 0x4) != 0) // fourCC: block compressed
			{
				var fourcc = System.Text.Encoding.ASCII.GetString(this._data, 0x54, 4);
				int block = fourcc switch { "DXT1" => 8, "DXT2" or "DXT3" or "DXT4" or "DXT5" => 16, _ => 0 };
				if (block == 0) return null;
				size = (long)((width + 3) / 4) * ((height + 3) / 4) * block;
			}
			else
			{
				var bits = BitConverter.ToInt32(this._data, 0x58);
				if (bits <= 0) return null;
				size = (long)((width * bits + 7) / 8) * height;
			}

			// the slices of the largest mipmap come first, one after another
			var start = HeaderSize + size * slice;
			if (start + size > this._data.Length) return null;

			var result = new byte[HeaderSize + size];
			Array.Copy(this._data, result, HeaderSize);
			Array.Copy(this._data, start, result, HeaderSize, size);

			// a 2D texture: no depth and one mipmap
			var headerflags = BitConverter.ToUInt32(result, 0x08) & ~0x800000u & ~0x20000u; // DDSD_DEPTH, DDSD_MIPMAPCOUNT
			BitConverter.GetBytes(headerflags).CopyTo(result, 0x08);
			BitConverter.GetBytes(0).CopyTo(result, 0x18); // depth
			BitConverter.GetBytes(0).CopyTo(result, 0x1C); // mipmaps
			BitConverter.GetBytes(0x1000u).CopyTo(result, 0x6C); // DDSCAPS_TEXTURE
			BitConverter.GetBytes(0u).CopyTo(result, 0x70); // no volume flag
			return result;
		}

		/// <summary>
		/// Writes the chunk of the volume map.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Assemble(BinaryWriter bw)
		{
			bw.WriteEnum(BinBlockID.DDSTexture);
			bw.Write(this._data.Length);
			bw.Write(this._data);
		}

		/// <summary>
		/// Casts all attributes from this object to another one.
		/// </summary>
		/// <param name="CName">CollectionName of the new created object.</param>
		/// <returns>Memory casted copy of the object.</returns>
		public override Collectable MemoryCast(string CName)
		{
			var result = (VolumeMap)Activator.CreateInstance(this.GetType());
			result.Manager = this.Manager;
			result._data = (byte[])this._data.Clone();
			result._collection_name = CName;
			return result;
		}

		/// <summary>
		/// Returns CollectionName, Width, Height, Depth and Format of the volume map as a string value.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString() => $"Collection Name: {this.CollectionName} | Game: {this.GameSTR} | {this.Width} x {this.Height} x {this.Depth} {this.Format}";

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
			this.SetData(reader.ReadBytes(reader.ReadInt32()));
		}

		#endregion
	}
}
