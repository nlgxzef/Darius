using CoreExtensions.Conversions;
using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Support.World.Framework;
using Nikki.Utils;
using System;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.World.Class
{
	/// <summary>
	/// <see cref="PresetSkin"/> is a preset skin of NFS World (0x70 bytes): a paint group and hue, its saturation and variance
	/// (<see cref="Shared.Class.PresetSkin.PaintSaturation"/> and <see cref="Shared.Class.PresetSkin.PaintBrightness"/>, from 0
	/// to 255) and a vinyl.
	/// </summary>
	public class PresetSkin : Shared.Class.PresetSkin
	{
		#region Fields

		private string _collection_name;

		// two bytes after the variance and the 0x38 bytes at the end, zero in the game's files, kept as they are
		private short _padding;
		private readonly byte[] _end = new byte[0x38];

		/// <summary>
		/// Maximum length of the CollectionName.
		/// </summary>
		public const int MaxCNameLength = 0x1F;

		/// <summary>
		/// Offset of the CollectionName in the data.
		/// </summary>
		public const int CNameOffsetAt = 0x8;

		/// <summary>
		/// Base size of a unit collection.
		/// </summary>
		public const int BaseClassSize = 0x70;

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
		/// Manager to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public PresetSkinManager Manager { get; set; }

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
				this.Manager?.CreationCheck(value);
				this._collection_name = value;
			}
		}

		/// <summary>
		/// Binary memory hash of the collection name.
		/// </summary>
		[Category("Main")]
		[TypeConverter(typeof(HexConverter))]
		public override uint BinKey => this._collection_name.BinHash();

		/// <summary>
		/// Vault memory hash of the collection name.
		/// </summary>
		[Category("Main")]
		[TypeConverter(typeof(HexConverter))]
		public override uint VltKey => this._collection_name.VltHash();

		/// <summary>
		/// Vinyl of the skin.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Primary")]
		public string Vinyl { get; set; } = String.Empty;

		#endregion

		#region Main

		/// <summary>
		/// Initializes new instance of <see cref="PresetSkin"/>.
		/// </summary>
		public PresetSkin() { }

		/// <summary>
		/// Initializes new instance of <see cref="PresetSkin"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="PresetSkinManager"/> to which this instance belongs to.</param>
		public PresetSkin(string CName, PresetSkinManager manager)
		{
			this.Manager = manager;
			this.CollectionName = CName;
			CName.BinHash();
		}

		/// <summary>
		/// Initializes new instance of <see cref="PresetSkin"/>.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		/// <param name="manager"><see cref="PresetSkinManager"/> to which this instance belongs to.</param>
		public PresetSkin(BinaryReader br, PresetSkinManager manager)
		{
			this.Manager = manager;
			this.Disassemble(br);
			this.CollectionName.BinHash();
		}

		#endregion

		#region Methods

		/// <summary>
		/// Assembles <see cref="PresetSkin"/> into a byte array.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write <see cref="PresetSkin"/> with.</param>
		public override void Assemble(BinaryWriter bw)
		{
			bw.Write((long)0);
			bw.WriteNullTermUTF8(this._collection_name, 0x20);
			bw.Write(this.PaintType.BinHash());
			bw.Write(this.PaintSwatch.BinHash());
			bw.Write(ToByte(this.PaintSaturation));
			bw.Write(ToByte(this.PaintBrightness));
			bw.Write(this._padding);
			bw.Write(String.IsNullOrEmpty(this.Vinyl) ? 0xFFFFFFFF : this.Vinyl.BinHash()); // no vinyl is 0xFFFFFFFF
			bw.Write(this._end);
		}

		/// <summary>
		/// Disassembles array into <see cref="PresetSkin"/> properties.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read <see cref="PresetSkin"/> with.</param>
		public override void Disassemble(BinaryReader br)
		{
			br.BaseStream.Position += 8;
			this._collection_name = br.ReadNullTermUTF8(0x20);
			this.PaintType = br.ReadUInt32().BinString(LookupReturn.EMPTY);
			this.PaintSwatch = br.ReadUInt32().BinString(LookupReturn.EMPTY);
			this.PaintSaturation = br.ReadByte();
			this.PaintBrightness = br.ReadByte();
			this._padding = br.ReadInt16();
			var vinyl = br.ReadUInt32();
			this.Vinyl = vinyl == 0xFFFFFFFF ? String.Empty : vinyl == 0 ? "0x00000000" : vinyl.BinString(LookupReturn.EMPTY);
			br.Read(this._end, 0, this._end.Length);
		}

		// the game stores saturation and variance as bytes
		private static byte ToByte(float value) => (byte)Math.Clamp(Math.Round(value), 0, 255);

		/// <summary>
		/// Casts all attributes from this object to another one.
		/// </summary>
		/// <param name="CName">CollectionName of the new created object.</param>
		/// <returns>Memory casted copy of the object.</returns>
		public override Collectable MemoryCast(string CName)
		{
			var result = new PresetSkin(CName, this.Manager)
			{
				PaintType = this.PaintType,
				PaintSwatch = this.PaintSwatch,
				PaintSaturation = this.PaintSaturation,
				PaintBrightness = this.PaintBrightness,
				Vinyl = this.Vinyl,
				_padding = this._padding,
			};

			this._end.CopyTo(result._end, 0);
			return result;
		}

		/// <summary>
		/// Returns CollectionName, BinKey and GameSTR of this <see cref="PresetSkin"/> as a string value.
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
		/// Serializes instance into a byte array and stores it in the file provided: the skin as the game has it.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public override void Serialize(BinaryWriter bw)
		{
			byte[] array;
			using (var ms = new MemoryStream(BaseClassSize))
			using (var writer = new BinaryWriter(ms))
			{

				this.Assemble(writer);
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
		public override void Deserialize(BinaryReader br)
		{
			int size = br.ReadInt32();
			var array = br.ReadBytes(size);

			array = Interop.Decompress(array);

			using var ms = new MemoryStream(array);
			using var reader = new BinaryReader(ms);

			this.Disassemble(reader);
		}

		#endregion
	}
}
