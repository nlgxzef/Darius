using CoreExtensions.Conversions;
using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Interface;
using Nikki.Support.World.Framework;
using Nikki.Support.World.Parts.VinylParts;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.World.Class
{
	/// <summary>
	/// <see cref="Vinyl"/> is an NFS World vinyl (BCHUNK_VS_VINYL), kept in CARS\VINYLS\*.vyl with the texture pack of
	/// its layers. Unlike Carbon's, its layers are textures rather than vector paths (see <see cref="VinylLayer"/>).
	/// </summary>
	public class Vinyl : Collectable, IAssembly
	{
		#region Fields

		private string _collection_name;
		private readonly byte[] _header = new byte[HeaderSize];
		private int _endPadding = -1;

		/// <summary>
		/// Size of the vinyl's header.
		/// </summary>
		public const int HeaderSize = 0x2C;

		/// <summary>
		/// Granularity at which the vinyl block ends, padded.
		/// </summary>
		public const int EndAlignment = 0x80;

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
		/// 
		/// </summary>
		[Browsable(false)]
		public VinylManager Manager { get; set; }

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
		public uint BinKey => this._collection_name.BinHash();

		/// <summary>
		/// Vault memory hash of the collection name.
		/// </summary>
		[Category("Main")]
		[TypeConverter(typeof(HexConverter))]
		public uint VltKey => this._collection_name.VltHash();

		/// <summary>
		/// Number of <see cref="VinylLayer"/> in this <see cref="Vinyl"/>.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		public int NumberOfLayers
		{
			get => this.Layers.Count;
			set => this.Layers.Resize(value);
		}

		/// <summary>
		/// Aspect ratio of this <see cref="Vinyl"/>.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Primary")]
		public float AspectRatio { get; set; } = 1.0f;

		/// <summary>
		/// Right edge of the vinyl's bounds, from 0 to 1.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Primary")]
		public float MaxX { get; set; } = 1.0f;

		/// <summary>
		/// Bottom edge of the vinyl's bounds, from 0 to 1.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Primary")]
		public float MaxY { get; set; } = 1.0f;

		/// <summary>
		/// Left edge of the vinyl's bounds, from 0 to 1.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Primary")]
		public float MinX { get; set; }

		/// <summary>
		/// Top edge of the vinyl's bounds, from 0 to 1.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Primary")]
		public float MinY { get; set; }

		/// <summary>
		/// Layers of this <see cref="Vinyl"/>, drawn in order.
		/// </summary>
		[Category("Secondary")]
		[TypeConverter(typeof(ExpandableListConverter<VinylLayer>))]
		public List<VinylLayer> Layers { get; }

		#endregion

		#region Main

		/// <summary>
		/// Initializes new instance of <see cref="Vinyl"/>.
		/// </summary>
		public Vinyl()
		{
			this.Layers = new List<VinylLayer>();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="CName"></param>
		/// <param name="manager"></param>
		public Vinyl(string CName, VinylManager manager) : this()
		{
			this.Manager = manager;
			this.CollectionName = CName;
			CName.BinHash();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="br"></param>
		/// <param name="manager"></param>
		public Vinyl(BinaryReader br, VinylManager manager) : this()
		{
			this.Manager = manager;
			this.Disassemble(br);
			this.CollectionName.BinHash();
		}

		#endregion

		#region Methods

		/// <summary>
		/// Assembles <see cref="Vinyl"/> into a byte array. The block has to start at 16 bytes, as the game finds the
		/// layers 16 bytes aligned past the header; it ends padded to 0x80.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write <see cref="Vinyl"/> with.</param>
		public void Assemble(BinaryWriter bw)
		{
			bw.WriteEnum(BinBlockID.VinylSystem);
			bw.Write(-1);
			var start = bw.BaseStream.Position;

			bw.WriteEnum(BinBlockID.Vinyl_Header);
			bw.Write(HeaderSize);
			bw.Write(this.AssembleHeader());

			// the layers start 16 bytes aligned; the game checks the block holds exactly NumberOfLayers of them
			bw.WriteEnum(BinBlockID.Vinyl_PointerTable);
			var align = (int)((0x10 - (bw.BaseStream.Position + 4) % 0x10) % 0x10);
			bw.Write(align + this.Layers.Count * VinylLayer.BaseClassSize);
			bw.Write(new byte[align]);
			foreach (var layer in this.Layers) layer.Write(bw);

			// a padding block ends the vinyl at 0x80; the game's files at times pad 0x80 more, which is kept
			var pad = (int)((EndAlignment - (bw.BaseStream.Position + 8) % EndAlignment) % EndAlignment);
			if (this._endPadding >= 0 && (bw.BaseStream.Position + 8 + this._endPadding) % EndAlignment == 0) pad = this._endPadding;
			bw.Write(0);
			bw.Write(pad);
			bw.Write(new byte[pad]);

			var end = bw.BaseStream.Position;
			bw.BaseStream.Position = start - 4;
			bw.Write((int)(end - start));
			bw.BaseStream.Position = end;
		}

		private byte[] AssembleHeader()
		{
			var data = (byte[])this._header.Clone();

			using (var ms = new MemoryStream(data))
			using (var writer = new BinaryWriter(ms))
			{

				writer.BaseStream.Position = 0x08;
				writer.Write(this.Layers.Count);
				writer.BaseStream.Position = 0x10;
				writer.Write(this.BinKey);
				writer.Write(this.AspectRatio);
				writer.BaseStream.Position = 0x1C;
				writer.Write(this.MaxX);
				writer.Write(this.MaxY);
				writer.Write(this.MinX);
				writer.Write(this.MinY);

			}

			return data;
		}

		private void DisassembleHeader(byte[] data)
		{
			Array.Copy(data, this._header, Math.Min(data.Length, HeaderSize));

			using var ms = new MemoryStream(this._header);
			using var reader = new BinaryReader(ms);

			reader.BaseStream.Position = 0x10;
			this._collection_name = reader.ReadUInt32().BinString(LookupReturn.EMPTY);
			this.AspectRatio = reader.ReadSingle();
			reader.BaseStream.Position = 0x1C;
			this.MaxX = reader.ReadSingle();
			this.MaxY = reader.ReadSingle();
			this.MinX = reader.ReadSingle();
			this.MinY = reader.ReadSingle();
		}

		/// <summary>
		/// Disassembles array into <see cref="Vinyl"/> properties.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read <see cref="Vinyl"/> with.</param>
		public void Disassemble(BinaryReader br)
		{
			br.BaseStream.Position += 4;
			var size = br.ReadInt32();
			var end = br.BaseStream.Position + size;
			var count = 0;

			while (br.BaseStream.Position + 8 <= end)
			{

				var id = br.ReadEnum<BinBlockID>();
				var len = br.ReadInt32();
				var cur = br.BaseStream.Position;

				switch (id)
				{
					case BinBlockID.Vinyl_Header:
						this.DisassembleHeader(br.ReadBytes(Math.Min(len, HeaderSize)));
						br.BaseStream.Position = cur + 8;
						count = br.ReadInt32();
						break;

					case BinBlockID.Vinyl_PointerTable:
						{

							// the layers start 16 bytes aligned, which the bytes before them make up
							var align = (int)((0x10 - cur % 0x10) % 0x10);
							var fits = (len - align) / VinylLayer.BaseClassSize;
							br.BaseStream.Position = cur + align;

							for (int i = 0; i < count && i < fits; ++i)
							{

								var layer = new VinylLayer();
								layer.Read(br);
								this.Layers.Add(layer);

							}

						}
						break;

					case BinBlockID.Padding:
						this._endPadding = len;
						break;

					default:
						break;

				}

				br.BaseStream.Position = cur + len;

			}

			br.BaseStream.Position = end;
		}

		/// <summary>
		/// Casts all attributes from this object to another one.
		/// </summary>
		/// <param name="CName">CollectionName of the new created object.</param>
		/// <returns>Memory casted copy of the object.</returns>
		public override Collectable MemoryCast(string CName)
		{
			var result = new Vinyl(CName, this.Manager);
			Array.Copy(this._header, result._header, HeaderSize);
			result._endPadding = this._endPadding;
			base.MemoryCast(this, result);

			foreach (var layer in this.Layers) result.Layers.Add((VinylLayer)layer.PlainCopy());

			return result;
		}

		/// <summary>
		/// Returns CollectionName, BinKey and GameSTR of this <see cref="Vinyl"/> 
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
		/// Serializes instance into a byte array and stores it in the file provided.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Serialize(BinaryWriter bw)
		{
			byte[] array;
			using (var ms = new MemoryStream(HeaderSize + 0x100 + this.Layers.Count * VinylLayer.BaseClassSize))
			using (var writer = new BinaryWriter(ms))
			{

				writer.WriteNullTermUTF8(this._collection_name);
				writer.Write(this.AssembleHeader());
				writer.Write(this.Layers.Count);
				foreach (var layer in this.Layers) layer.Write(writer);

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
		public void Deserialize(BinaryReader br)
		{
			int size = br.ReadInt32();
			var array = br.ReadBytes(size);

			array = Interop.Decompress(array);

			using var ms = new MemoryStream(array);
			using var reader = new BinaryReader(ms);

			var name = reader.ReadNullTermUTF8();
			this.DisassembleHeader(reader.ReadBytes(HeaderSize));
			this._collection_name = name;

			var count = reader.ReadInt32();
			this.Layers.Clear();

			for (int i = 0; i < count; ++i)
			{

				var layer = new VinylLayer();
				layer.Read(reader);
				this.Layers.Add(layer);

			}
		}

		#endregion
	}
}
