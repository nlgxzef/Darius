using CoreExtensions.Conversions;
using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Support.Carbon.Framework;
using Nikki.Support.Carbon.Parts.AlignmentParts;
using Nikki.Utils;
using System;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.Carbon.Class
{
	/// <summary>
	/// <see cref="CarAlignment"/> is a car entry of VinylSystem::CarAlignmentDB (BCHUNK_VS_ALIGNMENTDB):
	/// a car type name (m_Cars) and its vinyl alignment reference points (m_Points).
	/// Vinyls are authored for the base car (m_BaseCar) and stretched to other cars by comparing these points.
	/// </summary>
	public class CarAlignment : Collectable
	{
		#region Fields

		private string _collection_name;

		/// <summary>
		/// Number of alignment points per car (m_NumPoints).
		/// </summary>
		public const int NumPoints = 15;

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
		public CarAlignmentManager Manager { get; set; }

		/// <summary>
		/// Car type name of this <see cref="CarAlignment"/> (for example LANCEREVO9).
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		public override string CollectionName
		{
			get => this._collection_name;
			set
			{
				this.Manager?.CreationCheck(value);
				var wasBase = this.Manager != null && !String.IsNullOrEmpty(this._collection_name) && this.Manager.BaseCar == this.BinKey;
				this._collection_name = value;
				if (wasBase) this.Manager.BaseCar = this.BinKey; // keep the base car when it is renamed
			}
		}

		/// <summary>
		/// Binary memory hash of the collection name.
		/// </summary>
		[Category("Main")]
		[TypeConverter(typeof(HexConverter))]
		public uint BinKey => this._collection_name.BinHash();

		/// <summary>
		/// True if this car is the base car (m_BaseCar) that vinyls are authored for. Exactly one car is the base car;
		/// set another car to True to change it.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		public eBoolean IsBaseCar
		{
			get => this.Manager != null && this.Manager.BaseCar == this.BinKey ? eBoolean.True : eBoolean.False;
			set
			{
				if (this.Manager is null) return;

				if (value == eBoolean.True) this.Manager.BaseCar = this.BinKey;
				else if (this.Manager.BaseCar == this.BinKey)
					throw new InvalidOperationException("There must be a base car. Set IsBaseCar to True on another car instead.");
			}
		}

#pragma warning disable CS1591 // Alignment points 0-14
		[Expandable("Points")][Browsable(false)] public AlignmentPoint POINT00 { get; }
		[Expandable("Points")][Browsable(false)] public AlignmentPoint POINT01 { get; }
		[Expandable("Points")][Browsable(false)] public AlignmentPoint POINT02 { get; }
		[Expandable("Points")][Browsable(false)] public AlignmentPoint POINT03 { get; }
		[Expandable("Points")][Browsable(false)] public AlignmentPoint POINT04 { get; }
		[Expandable("Points")][Browsable(false)] public AlignmentPoint POINT05 { get; }
		[Expandable("Points")][Browsable(false)] public AlignmentPoint POINT06 { get; }
		[Expandable("Points")][Browsable(false)] public AlignmentPoint POINT07 { get; }
		[Expandable("Points")][Browsable(false)] public AlignmentPoint POINT08 { get; }
		[Expandable("Points")][Browsable(false)] public AlignmentPoint POINT09 { get; }
		[Expandable("Points")][Browsable(false)] public AlignmentPoint POINT10 { get; }
		[Expandable("Points")][Browsable(false)] public AlignmentPoint POINT11 { get; }
		[Expandable("Points")][Browsable(false)] public AlignmentPoint POINT12 { get; }
		[Expandable("Points")][Browsable(false)] public AlignmentPoint POINT13 { get; }
		[Expandable("Points")][Browsable(false)] public AlignmentPoint POINT14 { get; }
#pragma warning restore CS1591

		/// <summary>
		/// All alignment points in order (m_Points entries of this car).
		/// </summary>
		[Browsable(false)]
		public AlignmentPoint[] Points { get; }

		#endregion

		#region Main

		/// <summary>
		/// Initializes new instance of <see cref="CarAlignment"/>.
		/// </summary>
		public CarAlignment()
		{
			this.POINT00 = new AlignmentPoint(); this.POINT01 = new AlignmentPoint(); this.POINT02 = new AlignmentPoint();
			this.POINT03 = new AlignmentPoint(); this.POINT04 = new AlignmentPoint(); this.POINT05 = new AlignmentPoint();
			this.POINT06 = new AlignmentPoint(); this.POINT07 = new AlignmentPoint(); this.POINT08 = new AlignmentPoint();
			this.POINT09 = new AlignmentPoint(); this.POINT10 = new AlignmentPoint(); this.POINT11 = new AlignmentPoint();
			this.POINT12 = new AlignmentPoint(); this.POINT13 = new AlignmentPoint(); this.POINT14 = new AlignmentPoint();

			this.Points = new[]
			{
				this.POINT00, this.POINT01, this.POINT02, this.POINT03, this.POINT04,
				this.POINT05, this.POINT06, this.POINT07, this.POINT08, this.POINT09,
				this.POINT10, this.POINT11, this.POINT12, this.POINT13, this.POINT14,
			};
		}

		/// <summary>
		/// Initializes new instance of <see cref="CarAlignment"/>. New cars start with the base car's points,
		/// so vinyls are not distorted until the points are adjusted.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="CarAlignmentManager"/> to which this instance belongs to.</param>
		public CarAlignment(string CName, CarAlignmentManager manager) : this()
		{
			this.Manager = manager;
			this.CollectionName = CName;
			CName.BinHash();

			var baseCar = manager?.FindBaseCar();
			if (baseCar != null) for (int i = 0; i < NumPoints; ++i) this.Points[i].CloneValuesFrom(baseCar.Points[i]);
		}

		/// <summary>
		/// Initializes new instance of <see cref="CarAlignment"/> from the car hash read from m_Cars.
		/// </summary>
		/// <param name="key">Car type name hash.</param>
		/// <param name="manager"><see cref="CarAlignmentManager"/> to which this instance belongs to.</param>
		internal CarAlignment(uint key, CarAlignmentManager manager) : this()
		{
			this.Manager = manager;
			this._collection_name = key.BinString(LookupReturn.EMPTY);
		}

		#endregion

		#region Methods

		/// <summary>
		/// Reads this car's points from m_Points.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		internal void ReadPoints(BinaryReader br)
		{
			foreach (var point in this.Points) point.Read(br);
		}

		/// <summary>
		/// Writes this car's points to m_Points.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		internal void WritePoints(BinaryWriter bw)
		{
			foreach (var point in this.Points) point.Write(bw);
		}

		/// <summary>
		/// Casts all attributes from this object to another one.
		/// </summary>
		/// <param name="CName">CollectionName of the new created object.</param>
		/// <returns>Memory casted copy of the object.</returns>
		public override Collectable MemoryCast(string CName)
		{
			var result = new CarAlignment(CName, this.Manager);
			base.MemoryCast(this, result);
			return result;
		}

		/// <summary>
		/// Returns CollectionName, BinKey and GameSTR of this <see cref="CarAlignment"/> as a string value.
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
			using (var ms = new MemoryStream(0x80 + this._collection_name.Length))
			using (var writer = new BinaryWriter(ms))
			{
				writer.WriteNullTermUTF8(this._collection_name);
				this.WritePoints(writer);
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
			this.ReadPoints(reader);
		}

		#endregion
	}
}
