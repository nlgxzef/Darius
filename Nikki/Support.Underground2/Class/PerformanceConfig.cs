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
	/// Opponent setups of one car (one 0x00034A31 table of the PerformanceConfig chunk). The CollectionName is the
	/// CarTypeInfo it belongs to; tables are saved in CarTypeInfos order, since the game indexes them by car type.
	/// </summary>
	public class PerformanceConfig : Collectable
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
		public PerformanceConfigManager Manager { get; set; }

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
		/// Maximum number of setups one table can hold in Darius.
		/// </summary>
		public const int MaxConfigs = 64;

		private int _num_configs = 1;

		/// <summary>
		/// Number of setups used, from CONFIG_01. The game expects them sorted by PerformanceMeasure, lowest
		/// first, and the first one to be the stock car.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Primary")]
		public int NumConfigs
		{
			get => this._num_configs;
			set
			{
				if (value < 1 || value > MaxConfigs)
					throw new ArgumentOutOfRangeException(nameof(value), $"NumConfigs must be between 1 and {MaxConfigs}");

				this._num_configs = value;
			}
		}

		/// <summary>
		/// Setup 1. Used and saved only when NumConfigs is 1 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_01 { get; }

		/// <summary>
		/// Setup 2. Used and saved only when NumConfigs is 2 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_02 { get; }

		/// <summary>
		/// Setup 3. Used and saved only when NumConfigs is 3 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_03 { get; }

		/// <summary>
		/// Setup 4. Used and saved only when NumConfigs is 4 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_04 { get; }

		/// <summary>
		/// Setup 5. Used and saved only when NumConfigs is 5 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_05 { get; }

		/// <summary>
		/// Setup 6. Used and saved only when NumConfigs is 6 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_06 { get; }

		/// <summary>
		/// Setup 7. Used and saved only when NumConfigs is 7 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_07 { get; }

		/// <summary>
		/// Setup 8. Used and saved only when NumConfigs is 8 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_08 { get; }

		/// <summary>
		/// Setup 9. Used and saved only when NumConfigs is 9 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_09 { get; }

		/// <summary>
		/// Setup 10. Used and saved only when NumConfigs is 10 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_10 { get; }

		/// <summary>
		/// Setup 11. Used and saved only when NumConfigs is 11 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_11 { get; }

		/// <summary>
		/// Setup 12. Used and saved only when NumConfigs is 12 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_12 { get; }

		/// <summary>
		/// Setup 13. Used and saved only when NumConfigs is 13 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_13 { get; }

		/// <summary>
		/// Setup 14. Used and saved only when NumConfigs is 14 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_14 { get; }

		/// <summary>
		/// Setup 15. Used and saved only when NumConfigs is 15 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_15 { get; }

		/// <summary>
		/// Setup 16. Used and saved only when NumConfigs is 16 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_16 { get; }

		/// <summary>
		/// Setup 17. Used and saved only when NumConfigs is 17 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_17 { get; }

		/// <summary>
		/// Setup 18. Used and saved only when NumConfigs is 18 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_18 { get; }

		/// <summary>
		/// Setup 19. Used and saved only when NumConfigs is 19 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_19 { get; }

		/// <summary>
		/// Setup 20. Used and saved only when NumConfigs is 20 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_20 { get; }

		/// <summary>
		/// Setup 21. Used and saved only when NumConfigs is 21 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_21 { get; }

		/// <summary>
		/// Setup 22. Used and saved only when NumConfigs is 22 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_22 { get; }

		/// <summary>
		/// Setup 23. Used and saved only when NumConfigs is 23 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_23 { get; }

		/// <summary>
		/// Setup 24. Used and saved only when NumConfigs is 24 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_24 { get; }

		/// <summary>
		/// Setup 25. Used and saved only when NumConfigs is 25 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_25 { get; }

		/// <summary>
		/// Setup 26. Used and saved only when NumConfigs is 26 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_26 { get; }

		/// <summary>
		/// Setup 27. Used and saved only when NumConfigs is 27 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_27 { get; }

		/// <summary>
		/// Setup 28. Used and saved only when NumConfigs is 28 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_28 { get; }

		/// <summary>
		/// Setup 29. Used and saved only when NumConfigs is 29 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_29 { get; }

		/// <summary>
		/// Setup 30. Used and saved only when NumConfigs is 30 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_30 { get; }

		/// <summary>
		/// Setup 31. Used and saved only when NumConfigs is 31 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_31 { get; }

		/// <summary>
		/// Setup 32. Used and saved only when NumConfigs is 32 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_32 { get; }

		/// <summary>
		/// Setup 33. Used and saved only when NumConfigs is 33 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_33 { get; }

		/// <summary>
		/// Setup 34. Used and saved only when NumConfigs is 34 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_34 { get; }

		/// <summary>
		/// Setup 35. Used and saved only when NumConfigs is 35 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_35 { get; }

		/// <summary>
		/// Setup 36. Used and saved only when NumConfigs is 36 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_36 { get; }

		/// <summary>
		/// Setup 37. Used and saved only when NumConfigs is 37 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_37 { get; }

		/// <summary>
		/// Setup 38. Used and saved only when NumConfigs is 38 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_38 { get; }

		/// <summary>
		/// Setup 39. Used and saved only when NumConfigs is 39 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_39 { get; }

		/// <summary>
		/// Setup 40. Used and saved only when NumConfigs is 40 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_40 { get; }

		/// <summary>
		/// Setup 41. Used and saved only when NumConfigs is 41 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_41 { get; }

		/// <summary>
		/// Setup 42. Used and saved only when NumConfigs is 42 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_42 { get; }

		/// <summary>
		/// Setup 43. Used and saved only when NumConfigs is 43 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_43 { get; }

		/// <summary>
		/// Setup 44. Used and saved only when NumConfigs is 44 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_44 { get; }

		/// <summary>
		/// Setup 45. Used and saved only when NumConfigs is 45 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_45 { get; }

		/// <summary>
		/// Setup 46. Used and saved only when NumConfigs is 46 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_46 { get; }

		/// <summary>
		/// Setup 47. Used and saved only when NumConfigs is 47 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_47 { get; }

		/// <summary>
		/// Setup 48. Used and saved only when NumConfigs is 48 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_48 { get; }

		/// <summary>
		/// Setup 49. Used and saved only when NumConfigs is 49 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_49 { get; }

		/// <summary>
		/// Setup 50. Used and saved only when NumConfigs is 50 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_50 { get; }

		/// <summary>
		/// Setup 51. Used and saved only when NumConfigs is 51 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_51 { get; }

		/// <summary>
		/// Setup 52. Used and saved only when NumConfigs is 52 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_52 { get; }

		/// <summary>
		/// Setup 53. Used and saved only when NumConfigs is 53 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_53 { get; }

		/// <summary>
		/// Setup 54. Used and saved only when NumConfigs is 54 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_54 { get; }

		/// <summary>
		/// Setup 55. Used and saved only when NumConfigs is 55 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_55 { get; }

		/// <summary>
		/// Setup 56. Used and saved only when NumConfigs is 56 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_56 { get; }

		/// <summary>
		/// Setup 57. Used and saved only when NumConfigs is 57 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_57 { get; }

		/// <summary>
		/// Setup 58. Used and saved only when NumConfigs is 58 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_58 { get; }

		/// <summary>
		/// Setup 59. Used and saved only when NumConfigs is 59 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_59 { get; }

		/// <summary>
		/// Setup 60. Used and saved only when NumConfigs is 60 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_60 { get; }

		/// <summary>
		/// Setup 61. Used and saved only when NumConfigs is 61 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_61 { get; }

		/// <summary>
		/// Setup 62. Used and saved only when NumConfigs is 62 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_62 { get; }

		/// <summary>
		/// Setup 63. Used and saved only when NumConfigs is 63 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_63 { get; }

		/// <summary>
		/// Setup 64. Used and saved only when NumConfigs is 64 or more.
		/// </summary>
		[Browsable(false)]
		[Expandable("Configs")]
		public PerformanceConfigEntry CONFIG_64 { get; }

		#endregion

		#region Main

		/// <summary>
		/// Initializes new instance of <see cref="PerformanceConfig"/>.
		/// </summary>
		public PerformanceConfig()
		{
			this.CONFIG_01 = new PerformanceConfigEntry();
			this.CONFIG_02 = new PerformanceConfigEntry();
			this.CONFIG_03 = new PerformanceConfigEntry();
			this.CONFIG_04 = new PerformanceConfigEntry();
			this.CONFIG_05 = new PerformanceConfigEntry();
			this.CONFIG_06 = new PerformanceConfigEntry();
			this.CONFIG_07 = new PerformanceConfigEntry();
			this.CONFIG_08 = new PerformanceConfigEntry();
			this.CONFIG_09 = new PerformanceConfigEntry();
			this.CONFIG_10 = new PerformanceConfigEntry();
			this.CONFIG_11 = new PerformanceConfigEntry();
			this.CONFIG_12 = new PerformanceConfigEntry();
			this.CONFIG_13 = new PerformanceConfigEntry();
			this.CONFIG_14 = new PerformanceConfigEntry();
			this.CONFIG_15 = new PerformanceConfigEntry();
			this.CONFIG_16 = new PerformanceConfigEntry();
			this.CONFIG_17 = new PerformanceConfigEntry();
			this.CONFIG_18 = new PerformanceConfigEntry();
			this.CONFIG_19 = new PerformanceConfigEntry();
			this.CONFIG_20 = new PerformanceConfigEntry();
			this.CONFIG_21 = new PerformanceConfigEntry();
			this.CONFIG_22 = new PerformanceConfigEntry();
			this.CONFIG_23 = new PerformanceConfigEntry();
			this.CONFIG_24 = new PerformanceConfigEntry();
			this.CONFIG_25 = new PerformanceConfigEntry();
			this.CONFIG_26 = new PerformanceConfigEntry();
			this.CONFIG_27 = new PerformanceConfigEntry();
			this.CONFIG_28 = new PerformanceConfigEntry();
			this.CONFIG_29 = new PerformanceConfigEntry();
			this.CONFIG_30 = new PerformanceConfigEntry();
			this.CONFIG_31 = new PerformanceConfigEntry();
			this.CONFIG_32 = new PerformanceConfigEntry();
			this.CONFIG_33 = new PerformanceConfigEntry();
			this.CONFIG_34 = new PerformanceConfigEntry();
			this.CONFIG_35 = new PerformanceConfigEntry();
			this.CONFIG_36 = new PerformanceConfigEntry();
			this.CONFIG_37 = new PerformanceConfigEntry();
			this.CONFIG_38 = new PerformanceConfigEntry();
			this.CONFIG_39 = new PerformanceConfigEntry();
			this.CONFIG_40 = new PerformanceConfigEntry();
			this.CONFIG_41 = new PerformanceConfigEntry();
			this.CONFIG_42 = new PerformanceConfigEntry();
			this.CONFIG_43 = new PerformanceConfigEntry();
			this.CONFIG_44 = new PerformanceConfigEntry();
			this.CONFIG_45 = new PerformanceConfigEntry();
			this.CONFIG_46 = new PerformanceConfigEntry();
			this.CONFIG_47 = new PerformanceConfigEntry();
			this.CONFIG_48 = new PerformanceConfigEntry();
			this.CONFIG_49 = new PerformanceConfigEntry();
			this.CONFIG_50 = new PerformanceConfigEntry();
			this.CONFIG_51 = new PerformanceConfigEntry();
			this.CONFIG_52 = new PerformanceConfigEntry();
			this.CONFIG_53 = new PerformanceConfigEntry();
			this.CONFIG_54 = new PerformanceConfigEntry();
			this.CONFIG_55 = new PerformanceConfigEntry();
			this.CONFIG_56 = new PerformanceConfigEntry();
			this.CONFIG_57 = new PerformanceConfigEntry();
			this.CONFIG_58 = new PerformanceConfigEntry();
			this.CONFIG_59 = new PerformanceConfigEntry();
			this.CONFIG_60 = new PerformanceConfigEntry();
			this.CONFIG_61 = new PerformanceConfigEntry();
			this.CONFIG_62 = new PerformanceConfigEntry();
			this.CONFIG_63 = new PerformanceConfigEntry();
			this.CONFIG_64 = new PerformanceConfigEntry();
		}

		/// <summary>
		/// Initializes new instance of <see cref="PerformanceConfig"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="PerformanceConfigManager"/> to which this instance belongs to.</param>
		public PerformanceConfig(string CName, PerformanceConfigManager manager) : this()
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
			bw.Write(this.NumConfigs);
			var configs = this.GetConfigs();
			for (int i = 0; i < this.NumConfigs; ++i) configs[i].Write(bw);
		}

		/// <summary>
		/// Reads the data of this collection, without a chunk header.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		/// <param name="size">Size of the data in bytes.</param>
		public void Disassemble(BinaryReader br, int size)
		{
			var count = br.ReadInt32();
			if (count < 1 || count > MaxConfigs || 4 + count * PerformanceConfigEntry.SizeOf > size)
				throw new InvalidDataException($"Performance config table {this._collection_name} has {count} setups; Darius supports 1 to {MaxConfigs}");

			this.NumConfigs = count;
			var configs = this.GetConfigs();
			for (int i = 0; i < count; ++i) configs[i].Read(br);
		}

		/// <summary>
		/// All 64 setup slots, in order.
		/// </summary>
		/// <returns>Array of setup slots.</returns>
		public PerformanceConfigEntry[] GetConfigs() => new[] { this.CONFIG_01, this.CONFIG_02, this.CONFIG_03, this.CONFIG_04, this.CONFIG_05, this.CONFIG_06, this.CONFIG_07, this.CONFIG_08, this.CONFIG_09, this.CONFIG_10, this.CONFIG_11, this.CONFIG_12, this.CONFIG_13, this.CONFIG_14, this.CONFIG_15, this.CONFIG_16, this.CONFIG_17, this.CONFIG_18, this.CONFIG_19, this.CONFIG_20, this.CONFIG_21, this.CONFIG_22, this.CONFIG_23, this.CONFIG_24, this.CONFIG_25, this.CONFIG_26, this.CONFIG_27, this.CONFIG_28, this.CONFIG_29, this.CONFIG_30, this.CONFIG_31, this.CONFIG_32, this.CONFIG_33, this.CONFIG_34, this.CONFIG_35, this.CONFIG_36, this.CONFIG_37, this.CONFIG_38, this.CONFIG_39, this.CONFIG_40, this.CONFIG_41, this.CONFIG_42, this.CONFIG_43, this.CONFIG_44, this.CONFIG_45, this.CONFIG_46, this.CONFIG_47, this.CONFIG_48, this.CONFIG_49, this.CONFIG_50, this.CONFIG_51, this.CONFIG_52, this.CONFIG_53, this.CONFIG_54, this.CONFIG_55, this.CONFIG_56, this.CONFIG_57, this.CONFIG_58, this.CONFIG_59, this.CONFIG_60, this.CONFIG_61, this.CONFIG_62, this.CONFIG_63, this.CONFIG_64 };

		/// <summary>
		/// Size of this table in the data.
		/// </summary>
		[Browsable(false)]
		public int Size => 4 + this.NumConfigs * PerformanceConfigEntry.SizeOf;

		/// <summary>
		/// Gets the nodes of this collection. Only setups CONFIG_01 to NumConfigs are listed, since the others are
		/// not saved; this also keeps scripts of the collection to the setups in use.
		/// </summary>
		/// <returns>Array of virtual nodes that can be used to build treeview.</returns>
		public override List<VirtualNode> GetAllNodes()
		{
			var node = new VirtualNode("Configs");
			for (int i = 1; i <= this.NumConfigs; ++i) node.SubNodes.Add(new VirtualNode($"CONFIG_{i:D2}"));
			return new List<VirtualNode>() { node };
		}

		/// <summary>
		/// Casts all attributes from this object to another one.
		/// </summary>
		/// <param name="CName">CollectionName of the new created object.</param>
		/// <returns>Memory casted copy of the object.</returns>
		public override Collectable MemoryCast(string CName)
		{
			var result = new PerformanceConfig(CName, this.Manager);
			base.MemoryCast(this, result);
			return result;
		}

		/// <summary>
		/// Returns CollectionName and GameSTR of this <see cref="PerformanceConfig"/> as a string value.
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
