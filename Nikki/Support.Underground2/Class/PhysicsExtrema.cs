using CoreExtensions.Conversions;
using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Support.Underground2.Framework;
using Nikki.Support.Underground2.Parts.PerformanceParts;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.Underground2.Class
{
	/// <summary>
	/// One minimum and maximum pair the game uses to scale car ratings to 0..1 (one 0x08 record of the 0x00034A32
	/// block of the PerformanceConfig chunk, copied into Extrema). There are 15 collections, named after the pairs
	/// in <see cref="Pairs"/> and saved in that order.
	/// </summary>
	public class PhysicsExtrema : Collectable
	{
		#region Fields

		private string _collection_name;

		#endregion

		#region Properties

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
		/// Manager to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public PhysicsExtremaManager Manager { get; set; }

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
		/// Names of the pairs, in the order of the data, with what each one rates.
		/// </summary>
		public static readonly (string Name, string Description)[] Pairs = new[]
		{
			("TOP_SPEED", "Top speed (GetTopSpeedRating)."),
			("ACCELERATION", "Acceleration (GetAccelRating)."),
			("MAX_TORQUE", "Maximum torque (GetMaxTorque)."),
			("MAX_HP", "Maximum horsepower (GetMaxHP)."),
			("NITROUS", "Nitrous torque x total nitrous (GetAccelRating, GetTopSpeedRating)."),
			("PERFORMANCE_MEASURE", "Performance score (CalculateCarClass, GetPerformanceMeasure, MatchPerformance)."),
			("SUSPENSION", "Suspension stiffness (GetHandlingRating)."),
			("TIRE_GRIP", "Tire grip per mass (GetHandlingRating)."),
			("BRAKES", "Brakes per mass (GetHandlingRating)."),
			("MASS", "Mass (GetHandlingRating)."),
			("CENTER_OF_GRAVITY_HEIGHT", "Center of gravity height (GetHandlingRating)."),
			("INERTIA_TENSOR_Z_EXTEND", "Inertia tensor Z extension (GetHandlingRating)."),
			("FRONT_DOWNFORCE", "Front downforce (GetHandlingRating)."),
			("REAR_DOWNFORCE", "Rear downforce (GetHandlingRating)."),
			("UNUSED_70", "Pair at 0x70. The game never reads it.")
		};

		/// <summary>
		/// What this pair is used for. Set by the CollectionName.
		/// </summary>
		[ReadOnly(true)]
		[Category("Main")]
		public string Description => Array.Find(Pairs, p => p.Name == this._collection_name).Description ?? String.Empty;

		/// <summary>
		/// Minimum value.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Primary")]
		public float Min { get; set; }

		/// <summary>
		/// Maximum value.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Primary")]
		public float Max { get; set; }

		#endregion

		#region Main

		/// <summary>
		/// Initializes new instance of <see cref="PhysicsExtrema"/>.
		/// </summary>
		public PhysicsExtrema()
		{

		}

		/// <summary>
		/// Initializes new instance of <see cref="PhysicsExtrema"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="PhysicsExtremaManager"/> to which this instance belongs to.</param>
		public PhysicsExtrema(string CName, PhysicsExtremaManager manager) : this()
		{
			this.Manager = manager;
			this.CollectionName = CName;
		}

		#endregion

		#region Methods

		/// <summary>
		/// Sets the CollectionName without checking the manager (used while loading).
		/// </summary>
		/// <param name="name">Name to set.</param>
		internal void SetName(string name) => this._collection_name = name;

		/// <summary>
		/// Writes the data of this collection, without a chunk header.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Assemble(BinaryWriter bw)
		{
			bw.Write(this.Min);
			bw.Write(this.Max);
		}

		/// <summary>
		/// Reads the data of this collection, without a chunk header.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		/// <param name="size">Size of the data in bytes.</param>
		public void Disassemble(BinaryReader br, int size)
		{
			this.Min = br.ReadSingle();
			this.Max = br.ReadSingle();
		}

		/// <summary>
		/// Size of one pair in the data.
		/// </summary>
		public const int BaseClassSize = 0x08;

		/// <summary>
		/// Casts all attributes from this object to another one.
		/// </summary>
		/// <param name="CName">CollectionName of the new created object.</param>
		/// <returns>Memory casted copy of the object.</returns>
		public override Collectable MemoryCast(string CName)
		{
			var result = new PhysicsExtrema(CName, this.Manager);
			base.MemoryCast(this, result);
			return result;
		}

		/// <summary>
		/// Returns CollectionName and GameSTR of this <see cref="PhysicsExtrema"/> as a string value.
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
			using (var ms = new MemoryStream(0x400))
			using (var writer = new BinaryWriter(ms))
			{
				writer.WriteNullTermUTF8(this._collection_name);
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
		public void Deserialize(BinaryReader br)
		{
			int size = br.ReadInt32();
			var array = br.ReadBytes(size);
			array = Interop.Decompress(array);

			using var ms = new MemoryStream(array);
			using var reader = new BinaryReader(ms);

			this._collection_name = reader.ReadNullTermUTF8();
			this.Disassemble(reader, (int)(ms.Length - ms.Position));
		}

		#endregion
	}
}
