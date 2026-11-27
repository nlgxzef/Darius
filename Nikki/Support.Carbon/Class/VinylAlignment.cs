using CoreExtensions.Conversions;
using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Support.Carbon.Framework;
using Nikki.Utils;
using System;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.Carbon.Class
{
	/// <summary>
	/// <see cref="VinylAlignment"/> is a vinyl entry of VinylSystem::CarAlignmentDB (VinylSystem::CarAlignmentDB::VinylAlignment).
	/// It picks two alignment points for each axis: the game scales and moves the vinyl so that the distance between those
	/// points on the target car matches the base car. An index of -1 leaves that axis unchanged.
	/// Vinyls without an entry are not drawn on cars at all.
	/// </summary>
	public class VinylAlignment : Collectable
	{
		#region Fields

		private string _collection_name;
		private sbyte _u1 = -1;
		private sbyte _u2 = -1;
		private sbyte _v1 = -1;
		private sbyte _v2 = -1;

		/// <summary>
		/// Size of one entry in m_VinylAlignments.
		/// </summary>
		public const int BaseClassSize = 0x08;

		#endregion

		#region Properties

		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override GameINT GameINT => GameINT.Carbon;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override string GameSTR => GameINT.Carbon.ToString();

		/// <summary>
		/// Manager to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public VinylAlignmentManager Manager { get; set; }

		/// <summary>
		/// Vinyl part name of this <see cref="VinylAlignment"/> (vinyl).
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
		/// First alignment point index for the horizontal axis (0-14, or -1 for none).
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Primary")]
		public sbyte u1 { get => this._u1; set => this._u1 = CheckIndex(value); }

		/// <summary>
		/// Second alignment point index for the horizontal axis (0-14, or -1 for none).
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Primary")]
		public sbyte u2 { get => this._u2; set => this._u2 = CheckIndex(value); }

		/// <summary>
		/// First alignment point index for the vertical axis (0-14, or -1 for none).
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Primary")]
		public sbyte v1 { get => this._v1; set => this._v1 = CheckIndex(value); }

		/// <summary>
		/// Second alignment point index for the vertical axis (0-14, or -1 for none).
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Primary")]
		public sbyte v2 { get => this._v2; set => this._v2 = CheckIndex(value); }

		#endregion

		#region Main

		/// <summary>
		/// Initializes new instance of <see cref="VinylAlignment"/>.
		/// </summary>
		public VinylAlignment() { }

		/// <summary>
		/// Initializes new instance of <see cref="VinylAlignment"/>. New entries have all indices set to -1 (no stretching).
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="VinylAlignmentManager"/> to which this instance belongs to.</param>
		public VinylAlignment(string CName, VinylAlignmentManager manager) : this()
		{
			this.Manager = manager;
			this.CollectionName = CName;
			CName.BinHash();
		}

		/// <summary>
		/// Initializes new instance of <see cref="VinylAlignment"/> by reading data using <see cref="BinaryReader"/> provided.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		/// <param name="manager"><see cref="VinylAlignmentManager"/> to which this instance belongs to.</param>
		public VinylAlignment(BinaryReader br, VinylAlignmentManager manager) : this()
		{
			this.Manager = manager;
			this.Disassemble(br);
		}

		#endregion

		#region Methods

		private static sbyte CheckIndex(sbyte value)
		{
			if (value < -1 || value >= CarAlignment.NumPoints)
				throw new ArgumentOutOfRangeException(nameof(value), $"Alignment point index must be between -1 and {CarAlignment.NumPoints - 1}");

			return value;
		}

		/// <summary>
		/// Assembles <see cref="VinylAlignment"/> into a byte array.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write <see cref="VinylAlignment"/> with.</param>
		public void Assemble(BinaryWriter bw)
		{
			bw.Write(this.BinKey);
			bw.Write(this._u1);
			bw.Write(this._u2);
			bw.Write(this._v1);
			bw.Write(this._v2);
		}

		/// <summary>
		/// Disassembles array into <see cref="VinylAlignment"/> properties.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read <see cref="VinylAlignment"/> with.</param>
		public void Disassemble(BinaryReader br)
		{
			// Raw values are kept as stored, even if out of range
			this._collection_name = br.ReadUInt32().BinString(LookupReturn.EMPTY);
			this._u1 = br.ReadSByte();
			this._u2 = br.ReadSByte();
			this._v1 = br.ReadSByte();
			this._v2 = br.ReadSByte();
		}

		/// <summary>
		/// Casts all attributes from this object to another one.
		/// </summary>
		/// <param name="CName">CollectionName of the new created object.</param>
		/// <returns>Memory casted copy of the object.</returns>
		public override Collectable MemoryCast(string CName)
		{
			var result = new VinylAlignment(CName, this.Manager);
			base.MemoryCast(this, result);
			return result;
		}

		/// <summary>
		/// Returns CollectionName, BinKey and GameSTR of this <see cref="VinylAlignment"/> as a string value.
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
			using (var ms = new MemoryStream(0x10 + this._collection_name.Length))
			using (var writer = new BinaryWriter(ms))
			{
				writer.WriteNullTermUTF8(this._collection_name);
				writer.Write(this._u1);
				writer.Write(this._u2);
				writer.Write(this._v1);
				writer.Write(this._v2);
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

			this._collection_name = reader.ReadNullTermUTF8();
			this._u1 = reader.ReadSByte();
			this._u2 = reader.ReadSByte();
			this._v1 = reader.ReadSByte();
			this._v2 = reader.ReadSByte();
		}

		#endregion
	}
}
