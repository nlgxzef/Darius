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
	/// Acceleration against speed for one car class (one record of the 0x00034A33 block of the PerformanceConfig
	/// chunk). The route planner uses it to limit how fast each class reaches the next road node. Collections are
	/// named CLASS_0 to CLASS_3, matching the car class returned by CalculateCarClass.
	/// </summary>
	public class ClassAccelerationCurve : Collectable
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
		public ClassAccelerationCurveManager Manager { get; set; }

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
		/// End of the speed range of the curve. Class 0 uses the top speed maximum of PHYSICS_EXTREMA.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Primary")]
		public float TopSpeed { get; set; }

		/// <summary>
		/// Float at 0x04. The game never reads it.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Secondary")]
		public float Unknown04 { get; set; }

		/// <summary>
		/// Float at 0x08. The game never reads it.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Secondary")]
		public float Unknown08 { get; set; }

		/// <summary>
		/// Acceleration at speed 0/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration01 { get; set; }

		/// <summary>
		/// Acceleration at speed 1/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration02 { get; set; }

		/// <summary>
		/// Acceleration at speed 2/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration03 { get; set; }

		/// <summary>
		/// Acceleration at speed 3/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration04 { get; set; }

		/// <summary>
		/// Acceleration at speed 4/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration05 { get; set; }

		/// <summary>
		/// Acceleration at speed 5/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration06 { get; set; }

		/// <summary>
		/// Acceleration at speed 6/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration07 { get; set; }

		/// <summary>
		/// Acceleration at speed 7/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration08 { get; set; }

		/// <summary>
		/// Acceleration at speed 8/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration09 { get; set; }

		/// <summary>
		/// Acceleration at speed 9/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration10 { get; set; }

		/// <summary>
		/// Acceleration at speed 10/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration11 { get; set; }

		/// <summary>
		/// Acceleration at speed 11/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration12 { get; set; }

		/// <summary>
		/// Acceleration at speed 12/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration13 { get; set; }

		/// <summary>
		/// Acceleration at speed 13/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration14 { get; set; }

		/// <summary>
		/// Acceleration at speed 14/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration15 { get; set; }

		/// <summary>
		/// Acceleration at speed 15/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration16 { get; set; }

		/// <summary>
		/// Acceleration at speed 16/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration17 { get; set; }

		/// <summary>
		/// Acceleration at speed 17/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration18 { get; set; }

		/// <summary>
		/// Acceleration at speed 18/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration19 { get; set; }

		/// <summary>
		/// Acceleration at speed 19/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration20 { get; set; }

		/// <summary>
		/// Acceleration at speed 20/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration21 { get; set; }

		/// <summary>
		/// Acceleration at speed 21/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration22 { get; set; }

		/// <summary>
		/// Acceleration at speed 22/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration23 { get; set; }

		/// <summary>
		/// Acceleration at speed 23/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration24 { get; set; }

		/// <summary>
		/// Acceleration at speed 24/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration25 { get; set; }

		/// <summary>
		/// Acceleration at speed 25/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration26 { get; set; }

		/// <summary>
		/// Acceleration at speed 26/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration27 { get; set; }

		/// <summary>
		/// Acceleration at speed 27/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration28 { get; set; }

		/// <summary>
		/// Acceleration at speed 28/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration29 { get; set; }

		/// <summary>
		/// Acceleration at speed 29/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration30 { get; set; }

		/// <summary>
		/// Acceleration at speed 30/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration31 { get; set; }

		/// <summary>
		/// Acceleration at speed 31/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration32 { get; set; }

		/// <summary>
		/// Acceleration at speed 32/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration33 { get; set; }

		/// <summary>
		/// Acceleration at speed 33/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration34 { get; set; }

		/// <summary>
		/// Acceleration at speed 34/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration35 { get; set; }

		/// <summary>
		/// Acceleration at speed 35/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration36 { get; set; }

		/// <summary>
		/// Acceleration at speed 36/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration37 { get; set; }

		/// <summary>
		/// Acceleration at speed 37/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration38 { get; set; }

		/// <summary>
		/// Acceleration at speed 38/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration39 { get; set; }

		/// <summary>
		/// Acceleration at speed 39/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration40 { get; set; }

		/// <summary>
		/// Acceleration at speed 40/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration41 { get; set; }

		/// <summary>
		/// Acceleration at speed 41/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration42 { get; set; }

		/// <summary>
		/// Acceleration at speed 42/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration43 { get; set; }

		/// <summary>
		/// Acceleration at speed 43/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration44 { get; set; }

		/// <summary>
		/// Acceleration at speed 44/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration45 { get; set; }

		/// <summary>
		/// Acceleration at speed 45/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration46 { get; set; }

		/// <summary>
		/// Acceleration at speed 46/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration47 { get; set; }

		/// <summary>
		/// Acceleration at speed 47/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration48 { get; set; }

		/// <summary>
		/// Acceleration at speed 48/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration49 { get; set; }

		/// <summary>
		/// Acceleration at speed 49/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration50 { get; set; }

		/// <summary>
		/// Acceleration at speed 50/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration51 { get; set; }

		/// <summary>
		/// Acceleration at speed 51/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration52 { get; set; }

		/// <summary>
		/// Acceleration at speed 52/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration53 { get; set; }

		/// <summary>
		/// Acceleration at speed 53/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration54 { get; set; }

		/// <summary>
		/// Acceleration at speed 54/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration55 { get; set; }

		/// <summary>
		/// Acceleration at speed 55/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration56 { get; set; }

		/// <summary>
		/// Acceleration at speed 56/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration57 { get; set; }

		/// <summary>
		/// Acceleration at speed 57/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration58 { get; set; }

		/// <summary>
		/// Acceleration at speed 58/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration59 { get; set; }

		/// <summary>
		/// Acceleration at speed 59/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration60 { get; set; }

		/// <summary>
		/// Acceleration at speed 60/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration61 { get; set; }

		/// <summary>
		/// Acceleration at speed 61/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration62 { get; set; }

		/// <summary>
		/// Acceleration at speed 62/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration63 { get; set; }

		/// <summary>
		/// Acceleration at speed 63/63 of TopSpeed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Curve")]
		public float Acceleration64 { get; set; }

		#endregion

		#region Main

		/// <summary>
		/// Initializes new instance of <see cref="ClassAccelerationCurve"/>.
		/// </summary>
		public ClassAccelerationCurve()
		{

		}

		/// <summary>
		/// Initializes new instance of <see cref="ClassAccelerationCurve"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="ClassAccelerationCurveManager"/> to which this instance belongs to.</param>
		public ClassAccelerationCurve(string CName, ClassAccelerationCurveManager manager) : this()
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
			bw.Write(this.TopSpeed);
			bw.Write(this.Unknown04);
			bw.Write(this.Unknown08);
			bw.Write(this.Acceleration01);
			bw.Write(this.Acceleration02);
			bw.Write(this.Acceleration03);
			bw.Write(this.Acceleration04);
			bw.Write(this.Acceleration05);
			bw.Write(this.Acceleration06);
			bw.Write(this.Acceleration07);
			bw.Write(this.Acceleration08);
			bw.Write(this.Acceleration09);
			bw.Write(this.Acceleration10);
			bw.Write(this.Acceleration11);
			bw.Write(this.Acceleration12);
			bw.Write(this.Acceleration13);
			bw.Write(this.Acceleration14);
			bw.Write(this.Acceleration15);
			bw.Write(this.Acceleration16);
			bw.Write(this.Acceleration17);
			bw.Write(this.Acceleration18);
			bw.Write(this.Acceleration19);
			bw.Write(this.Acceleration20);
			bw.Write(this.Acceleration21);
			bw.Write(this.Acceleration22);
			bw.Write(this.Acceleration23);
			bw.Write(this.Acceleration24);
			bw.Write(this.Acceleration25);
			bw.Write(this.Acceleration26);
			bw.Write(this.Acceleration27);
			bw.Write(this.Acceleration28);
			bw.Write(this.Acceleration29);
			bw.Write(this.Acceleration30);
			bw.Write(this.Acceleration31);
			bw.Write(this.Acceleration32);
			bw.Write(this.Acceleration33);
			bw.Write(this.Acceleration34);
			bw.Write(this.Acceleration35);
			bw.Write(this.Acceleration36);
			bw.Write(this.Acceleration37);
			bw.Write(this.Acceleration38);
			bw.Write(this.Acceleration39);
			bw.Write(this.Acceleration40);
			bw.Write(this.Acceleration41);
			bw.Write(this.Acceleration42);
			bw.Write(this.Acceleration43);
			bw.Write(this.Acceleration44);
			bw.Write(this.Acceleration45);
			bw.Write(this.Acceleration46);
			bw.Write(this.Acceleration47);
			bw.Write(this.Acceleration48);
			bw.Write(this.Acceleration49);
			bw.Write(this.Acceleration50);
			bw.Write(this.Acceleration51);
			bw.Write(this.Acceleration52);
			bw.Write(this.Acceleration53);
			bw.Write(this.Acceleration54);
			bw.Write(this.Acceleration55);
			bw.Write(this.Acceleration56);
			bw.Write(this.Acceleration57);
			bw.Write(this.Acceleration58);
			bw.Write(this.Acceleration59);
			bw.Write(this.Acceleration60);
			bw.Write(this.Acceleration61);
			bw.Write(this.Acceleration62);
			bw.Write(this.Acceleration63);
			bw.Write(this.Acceleration64);
		}

		/// <summary>
		/// Reads the data of this collection, without a chunk header.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		/// <param name="size">Size of the data in bytes.</param>
		public void Disassemble(BinaryReader br, int size)
		{
			this.TopSpeed = br.ReadSingle();
			this.Unknown04 = br.ReadSingle();
			this.Unknown08 = br.ReadSingle();
			this.Acceleration01 = br.ReadSingle();
			this.Acceleration02 = br.ReadSingle();
			this.Acceleration03 = br.ReadSingle();
			this.Acceleration04 = br.ReadSingle();
			this.Acceleration05 = br.ReadSingle();
			this.Acceleration06 = br.ReadSingle();
			this.Acceleration07 = br.ReadSingle();
			this.Acceleration08 = br.ReadSingle();
			this.Acceleration09 = br.ReadSingle();
			this.Acceleration10 = br.ReadSingle();
			this.Acceleration11 = br.ReadSingle();
			this.Acceleration12 = br.ReadSingle();
			this.Acceleration13 = br.ReadSingle();
			this.Acceleration14 = br.ReadSingle();
			this.Acceleration15 = br.ReadSingle();
			this.Acceleration16 = br.ReadSingle();
			this.Acceleration17 = br.ReadSingle();
			this.Acceleration18 = br.ReadSingle();
			this.Acceleration19 = br.ReadSingle();
			this.Acceleration20 = br.ReadSingle();
			this.Acceleration21 = br.ReadSingle();
			this.Acceleration22 = br.ReadSingle();
			this.Acceleration23 = br.ReadSingle();
			this.Acceleration24 = br.ReadSingle();
			this.Acceleration25 = br.ReadSingle();
			this.Acceleration26 = br.ReadSingle();
			this.Acceleration27 = br.ReadSingle();
			this.Acceleration28 = br.ReadSingle();
			this.Acceleration29 = br.ReadSingle();
			this.Acceleration30 = br.ReadSingle();
			this.Acceleration31 = br.ReadSingle();
			this.Acceleration32 = br.ReadSingle();
			this.Acceleration33 = br.ReadSingle();
			this.Acceleration34 = br.ReadSingle();
			this.Acceleration35 = br.ReadSingle();
			this.Acceleration36 = br.ReadSingle();
			this.Acceleration37 = br.ReadSingle();
			this.Acceleration38 = br.ReadSingle();
			this.Acceleration39 = br.ReadSingle();
			this.Acceleration40 = br.ReadSingle();
			this.Acceleration41 = br.ReadSingle();
			this.Acceleration42 = br.ReadSingle();
			this.Acceleration43 = br.ReadSingle();
			this.Acceleration44 = br.ReadSingle();
			this.Acceleration45 = br.ReadSingle();
			this.Acceleration46 = br.ReadSingle();
			this.Acceleration47 = br.ReadSingle();
			this.Acceleration48 = br.ReadSingle();
			this.Acceleration49 = br.ReadSingle();
			this.Acceleration50 = br.ReadSingle();
			this.Acceleration51 = br.ReadSingle();
			this.Acceleration52 = br.ReadSingle();
			this.Acceleration53 = br.ReadSingle();
			this.Acceleration54 = br.ReadSingle();
			this.Acceleration55 = br.ReadSingle();
			this.Acceleration56 = br.ReadSingle();
			this.Acceleration57 = br.ReadSingle();
			this.Acceleration58 = br.ReadSingle();
			this.Acceleration59 = br.ReadSingle();
			this.Acceleration60 = br.ReadSingle();
			this.Acceleration61 = br.ReadSingle();
			this.Acceleration62 = br.ReadSingle();
			this.Acceleration63 = br.ReadSingle();
			this.Acceleration64 = br.ReadSingle();
		}

		/// <summary>
		/// Size of one curve in the data.
		/// </summary>
		public const int BaseClassSize = 0x10C;

		/// <summary>
		/// Casts all attributes from this object to another one.
		/// </summary>
		/// <param name="CName">CollectionName of the new created object.</param>
		/// <returns>Memory casted copy of the object.</returns>
		public override Collectable MemoryCast(string CName)
		{
			var result = new ClassAccelerationCurve(CName, this.Manager);
			base.MemoryCast(this, result);
			return result;
		}

		/// <summary>
		/// Returns CollectionName and GameSTR of this <see cref="ClassAccelerationCurve"/> as a string value.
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
