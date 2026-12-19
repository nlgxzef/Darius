using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Exception;
using Nikki.Support.Shared.Parts.CarParts;
using Nikki.Support.Underground2.Attributes;
using Nikki.Support.Underground2.Class;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;



namespace Nikki.Support.Underground2.Framework
{
	/// <summary>
	/// A static manager to assemble and disassemble <see cref="DBModelPart"/> collections.
	/// </summary>
	public class DBModelPartManager : Manager<DBModelPart>
	{
		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		public override GameINT GameINT => GameINT.Underground2;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		public override string GameSTR => GameINT.Underground2.ToString();

		/// <summary>
		/// Name of this <see cref="DBModelPartManager"/>.
		/// </summary>
		public override string Name => "DBModelParts";

		/// <summary>
		/// If true, manager can export and import non-serialized collection; otherwise, false.
		/// </summary>
		public override bool AllowsNoSerialization => false;

		/// <summary>
		/// True if this <see cref="Manager{T}"/> is read-only; otherwise, false.
		/// </summary>
		public override bool IsReadOnly => false;

		/// <summary>
		/// Indicates required alighment when this <see cref="DBModelPartManager"/> is being serialized.
		/// </summary>
		public override Alignment Alignment { get; }

		/// <summary>
		/// Gets a collection and unit element type in this <see cref="DBModelPartManager"/>.
		/// </summary>
		public override Type CollectionType => typeof(DBModelPart);

		/// <summary>
		/// Size in WORDs of all unique attribute tables of the last save; -1 if not saved yet.
		/// Parts refer to them with a WORD, so above 65535 some parts may get saved incorrectly.
		/// </summary>
		public int _uniqueAttributesUsed = -1;

		/// <summary>
		/// Initializes new instance of <see cref="DBModelPartManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public DBModelPartManager(Datamap db) : base(db)
		{
			this.Extender = 5;
			this.Alignment = new Alignment(0x4, Alignment.AlignmentType.Actual);
		}

		/// <summary>
		/// Size in WORDs of all unique attribute tables of the last save.
		/// </summary>
		internal int AttributeTablesSize { get; private set; }

		#region Private Assemble

		private byte[] MakeHeader(int attribcount, int modelcount, int structcount, int partcount)
		{
			var result = new byte[0x3C];

			using var ms = new MemoryStream(result);
			using var bw = new BinaryWriter(ms);

			bw.BaseStream.Position = 0x08;
			bw.Write(6); // write MW version

			bw.BaseStream.Position = 0x20;
			bw.Write(attribcount); // write attribute count

			bw.BaseStream.Position = 0x28;
			bw.Write(modelcount); // write model count

			bw.BaseStream.Position = 0x30;
			bw.Write(structcount); // write struct count

			bw.BaseStream.Position = 0x38;
			bw.Write(partcount); // write part count

			return result;
		}

		private Dictionary<string, int> MakeStringList(out byte[] string_buffer)
		{
			// Prepare stack
			var string_dict = new Dictionary<string, int>();
			string_buffer = null;
			int length = 0;

			// Initialize streams
			using var ms = new MemoryStream();
			using var bw = new BinaryWriter(ms);

			// Fill empty string in the beginning
			string_dict[String.Empty] = 1;
			length += 0x28;
			bw.Write(0);
			bw.Write(0);
			bw.WriteBytes(0, 0x20); // field the watermark of the saving tool was written in

			// Function to write strings to dictionary and return its length
			var Inject = new Func<string, int, int>((value, len) =>
			{
				
				var key = value ?? String.Empty; // null = String.Empty in this case
				
				if (!string_dict.ContainsKey(key)) // skip if string is in the dictionary
				{
					
					string_dict[key] = len >> 2; // write position to dictionary
					len += value.Length + 1;     // increase length
					int diff = 4 - len % 4;      // calculate padding
					if (diff != 4) len += diff;  // add padding
					bw.WriteNullTermUTF8(value); // write string value
					bw.FillBuffer(4);            // fill buffer to % 4
				
				}
				
				return len;
			
			});

			// Iterate through each model in the database
			foreach (var model in this)
			{
				
				// Iterate through each RealCarPart in a model
				foreach (Parts.CarParts.RealCarPart realpart in model.ModelCarParts)
				{
				
					// Write debug name
					length = Inject(realpart.DebugName, length);

					// Write struct geometry names if it is templated
					if (realpart.LodStruct.Exists == eBoolean.True && realpart.LodStruct.Templated == eBoolean.True)
					{
					
						var cpstr = realpart.LodStruct;
						length = Inject(cpstr.Concatenator, length);
						length = Inject(cpstr.Geometry0LodA, length);
						length = Inject(cpstr.Geometry0LodB, length);
						length = Inject(cpstr.Geometry0LodC, length);
						length = Inject(cpstr.Geometry0LodD, length);
						length = Inject(cpstr.Geometry1LodA, length);
						length = Inject(cpstr.Geometry1LodB, length);
						length = Inject(cpstr.Geometry1LodC, length);
						length = Inject(cpstr.Geometry1LodD, length);

					}

					// Iterate through attributes
					foreach (var attrib in realpart.Attributes)
					{
						// If attribute is a StringAttribute, write its value
						if (attrib is StringAttribute str_attrib)
						{

							length = Inject(str_attrib.Value, length);

						}

						// Else if attribute is CustomAttribute, write its strings
						else if (attrib is CustomAttribute cust_attrib)
						{

							switch (cust_attrib.Type)
							{

								case CarPartAttribType.String:
									length = Inject(cust_attrib.ValueString, length);
									break;

								case CarPartAttribType.TwoString:
									length = Inject(cust_attrib.ValueString1, length);
									length = Inject(cust_attrib.ValueString2, length);
									break;

								default:
									break;

							}

						}

					}

				}
			}

			// Return prepared dictionary
			var dif = 0x10 - ((int)ms.Length + 4) % 0x10;
			if (dif != 0x10) bw.WriteBytes(0, dif);

			string_buffer = ms.ToArray();
			return string_dict;
		}

		private Dictionary<Parts.CarParts.RealCarPart, int> MakeOffsetList(Dictionary<CPAttribute, int> attrib_dict, out byte[] offset_buffer)
		{
			// Initialize stack
			var offset_map = new Dictionary<CPOffset, int>(); // table to its offset: equal tables are written once
			var offset_dict = new Dictionary<Parts.CarParts.RealCarPart, int>(ReferenceKeys<Parts.CarParts.RealCarPart>.Instance); // each part to the offset of its table
			offset_buffer = null;
			int length = 0;

			// Initialize streams
			using var ms = new MemoryStream();
			using var bw = new BinaryWriter(ms);

			// Iterate through every model in the database
			foreach (var model in this)
			{
				
				// Iterate through every RealCarPart in a model
				foreach (Parts.CarParts.RealCarPart realpart in model.ModelCarParts)
				{
				
					// Skip if no attributes
					if (realpart.Attributes.Count == 0)
					{
					
						offset_dict[realpart] = -1;
						continue;
					
					}

					// Initialize new CPOffset and store all attribute offsets in it
					var offset = new CPOffset(realpart.Attributes.Count);
					
					foreach (var attrib in realpart.Attributes)
					{
					
						var index = attrib_dict[attrib]; // get index
						offset.AttribOffsets.Add((ushort)index);       // add to CPOffset
					
					}

					if (!offset_map.ContainsKey(offset)) // if CPOffset exists, skip
					{
					
						offset_map[offset] = length; // write length to map
						bw.Write((ushort)offset.AttribOffsets.Count); // write count

						foreach (var attrib in offset.AttribOffsets)  // write all attributes
						{

							bw.Write(attrib);

						}

						length += 1 + offset.AttribOffsets.Count; // increase length
					
					}

					offset_dict[realpart] = offset_map[offset]; // store to main map
				
				}
			
			}

			this.AttributeTablesSize = length;

			this._uniqueAttributesUsed = length; // size of all tables in WORDs

			// Return prepared dictionary
			var dif = 0x10 - ((int)ms.Length + 0xC) % 0x10;
			if (dif != 0x10) bw.WriteBytes(0, dif);

			offset_buffer = ms.ToArray();
			return offset_dict;
		}

		private Dictionary<CPAttribute, int> MakeAttribList(Dictionary<string, int> string_dict, out byte[] attrib_buffer)
		{
			// Initialize stack
			var attrib_list = new Dictionary<CPAttribute, int>();
			attrib_buffer = null;
			int length = 0;

			// Initialize attrib stream
			using var ms = new MemoryStream();
			using var bw = new BinaryWriter(ms);

			// Iterate through each model in the database
			foreach (var model in this)
			{

				// Iterate through each RealCarPart in a model
				foreach (Parts.CarParts.RealCarPart realpart in model.ModelCarParts)
				{
				
					// If attribute count is 0, continue
					if (realpart.Attributes.Count == 0) continue;

					// Iterate through all attributes in RealCarPart
					foreach (var attribute in realpart.Attributes)
					{
					
						if (!attrib_list.ContainsKey(attribute)) // if it already exists, skip
						{
						
							attrib_list[attribute] = length++;
							attribute.Assemble(bw, string_dict);
						
						}
					
					}
				
				}
			
			}

			// Return prepared dictionary
			bw.FillBuffer(0x10);
			attrib_buffer = ms.ToArray();
			return attrib_list;
		}

		private Dictionary<CPStruct, int> MakeStructList(Dictionary<string, int> string_dict, out byte[] struct_buffer)
		{
			// Initialize stack
			var struct_dict = new Dictionary<CPStruct, int>();
			struct_buffer = null;
			int length = 0;

			// Initialize streams
			using var ms = new MemoryStream();
			using var bw = new BinaryWriter(ms);

			// Iterate through every model in the database
			foreach (var model in this)
			{
				
				// Iterate through every RealCarPart in a model
				foreach (Parts.CarParts.RealCarPart realpart in model.ModelCarParts)
				{
				
					// If Struct should not be written, skip
					if (realpart.LodStruct.Exists == eBoolean.False) continue;

					if (!struct_dict.ContainsKey(realpart.LodStruct))       // if it exists, skip
					{
					
						struct_dict[realpart.LodStruct] = length++; // add to dictionary
						realpart.LodStruct.Assemble(bw, string_dict);
					
					}
				
				}
			
			}

			// Return prepared dictionary
			bw.FillBuffer(0x10);
			struct_buffer = ms.ToArray();
			return struct_dict;
		}

		private int MakeModelsList(out byte[] models_buffer)
		{
			// Precalculate size; offset should be at 0xC
			var size = this.Count * 4;
			var dif = 0x10 - (size + 4) % 0x10;
			if (dif != 0x10) size += dif;
			models_buffer = new byte[size];

			// Initialize streams
			using var ms = new MemoryStream(models_buffer);
			using var bw = new BinaryWriter(ms);

			// Write all BinKeys of models
			for (int loop = 0; loop < this.Count; ++loop)
			{

				bw.Write(this[loop].BinKey);

			}

			// Return prepared list
			return this.Count;
		}

		private int MakeCPPartList(Dictionary<string, int> string_dict, Dictionary<Parts.CarParts.RealCarPart, int> offset_dict,
			Dictionary<CPStruct, int> struct_dict, out byte[] cppart_buffer)
		{
			// Initialize stack
			cppart_buffer = null;
			int length = 0;
			const ushort negative = 0xFFFF;

			// Initialize streams
			using var ms = new MemoryStream();
			using var bw = new BinaryWriter(ms);

			byte count = 0;
			// Iterate through every model in the database
			foreach (var model in this)
			{
				
				// Iterate through every RealCarPart in a model
				foreach (Parts.CarParts.RealCarPart realpart in model.ModelCarParts)
				{
				
					// Write main properties
					bw.Write(realpart.PartLabel.BinHash());
					bw.WriteEnum(realpart.CarPartGroupID);
					bw.Write(realpart.UpgradeGroupID);
					bw.Write(count);

					// Write offsets
					bw.Write((ushort)string_dict[realpart.DebugName ?? String.Empty]);

					if (realpart.Attributes.Count == 0) bw.Write(negative);
					else bw.Write((ushort)offset_dict[realpart]);
					
					if (realpart.LodStruct.Exists == eBoolean.False) bw.Write(negative);
					else bw.Write((ushort)struct_dict[realpart.LodStruct]);

					++length;
				
				}
				
				++count;
			
			}

			// Return number of parts and buffer
			var dif = 0x10 - ((int)ms.Length + 0xC) % 0x10;
			if (dif != 0x10) bw.WriteBytes(0, dif);

			cppart_buffer = ms.ToArray();
			return length;
		}

		private int MakeCustomAttrList(out byte[] custattr_buffer)
		{
			custattr_buffer = null;
			var map = new Dictionary<CustomAttribute, CustomAttribute>();
			using var ms = new MemoryStream();
			using var bw = new BinaryWriter(ms);

			bw.Write(-1); // total number of custom attributes
			int count = 0;

			foreach (var model in this)
			{

				foreach (var part in model.ModelCarParts)
				{

					foreach (var attrib in part.Attributes)
					{

						if (attrib.AttribType == CarPartAttribType.Custom)
						{

							var custom = attrib as CustomAttribute;
							if (!map.ContainsKey(custom)) map.Add(custom, custom);

						}

					}

				}

			}

			foreach (var custom in map.Values)
			{

				bw.WriteNullTermUTF8(custom.Name);
				bw.Write(custom.Key);
				bw.WriteEnum(custom.Type);
				++count;

			}

			// Return buffer and its length
			var dif = 0x10 - ((int)ms.Length + 8) % 0x10;
			if (dif != 0x10) bw.WriteBytes(0, dif);

			bw.BaseStream.Position = 0;
			bw.Write(count);
			custattr_buffer = ms.ToArray();
			return custattr_buffer.Length;
		}

		#endregion

		#region Private Disassemble

		private long[] FindOffsets(BinaryReader br, int size)
		{
			var result = new long[8];
			var offset = br.BaseStream.Position;
			result[7] = -1;

			while (br.BaseStream.Position < offset + size)
			{

				var id = br.ReadEnum<BinBlockID>();

				switch (id)
				{
					case BinBlockID.DBCarParts_Header:
						result[0] = br.BaseStream.Position;
						goto default;

					case BinBlockID.DBCarParts_Strings:
						result[1] = br.BaseStream.Position;
						goto default;

					case BinBlockID.DBCarParts_Offsets:
						result[2] = br.BaseStream.Position;
						goto default;

					case BinBlockID.DBCarParts_Attribs:
						result[3] = br.BaseStream.Position;
						goto default;

					case BinBlockID.DBCarParts_Structs:
						result[4] = br.BaseStream.Position;
						goto default;

					case BinBlockID.DBCarParts_Models:
						result[5] = br.BaseStream.Position;
						goto default;

					case BinBlockID.DBCarParts_Array:
						result[6] = br.BaseStream.Position;
						goto default;

					case BinBlockID.DBCarParts_Custom:
						result[7] = br.BaseStream.Position;
						goto default;

					default:
						var skip = br.ReadInt32();
						br.BaseStream.Position += skip;
						break;
				
				}
			
			}
			
			br.BaseStream.Position = offset;
			return result;
		}

		private Dictionary<int, CPOffset> ReadOffsets(BinaryReader br)
		{
			var size = br.ReadInt32();
			var offset = br.BaseStream.Position;
			var result = new Dictionary<int, CPOffset>(size >> 3); // set initial capacity

			while (br.BaseStream.Position < offset + size)
			{
				
				var position = (int)(br.BaseStream.Position - offset);
				var count = br.ReadUInt16();
				var cpoff = new CPOffset(count, position);
				for (int a1 = 0; a1 < count; ++a1)
				{

					cpoff.AttribOffsets.Add(br.ReadUInt16());

				}
			
				result[position >> 1] = cpoff;
			
			}
			
			return result;
		}

		private CPAttribute[] ReadAttribs(BinaryReader br, BinaryReader str, int maxlen, Dictionary<uint, CustomCP> cpmap)
		{
			var size = br.ReadInt32();
			var offset = br.BaseStream.Position;
			var result = new CPAttribute[size >> 3]; // set initial capacity

			int count = 0;
			
			while (count < maxlen && br.BaseStream.Position < offset + size)
			{

				var key = br.ReadUInt32();
				CustomCP cp = null;

				// If existing map does not have attribute key, it might be a custom key then
				if (!Map.CarPartKeys.TryGetValue(key, out var type))
				{

					type = CarPartAttribType.Custom;
					if (!cpmap.TryGetValue(key, out cp)) cp = new CustomCP(key);

				}

				result[count] = type switch
				{
					CarPartAttribType.Boolean => new BoolAttribute(br, key),
					CarPartAttribType.Floating => new FloatAttribute(br, key),
					CarPartAttribType.String => new StringAttribute(br, str, key),
					CarPartAttribType.Key => new KeyAttribute(br, key),
					CarPartAttribType.Custom => new CustomAttribute(br, str, cp),
					_ => new IntAttribute(br, key),
				};
				
				++count;
			
			}
			
			return result;
		}

		private Dictionary<int, CPStruct> ReadStructs(BinaryReader br,
			BinaryReader str_reader, int maxlen)
		{
			var size = br.ReadInt32();
			var offset = br.BaseStream.Position;
			var result = new Dictionary<int, CPStruct>(size / 0x24); // set initial capacity

			int count = 0;
			
			while (count < maxlen && br.BaseStream.Position < offset + size)
			{
			
				var position = (int)(br.BaseStream.Position - offset);
				var cpstr = new Parts.CarParts.CPStruct(br, str_reader);
				result[position / 0x24] = cpstr;
			
			}
			
			return result;
		}

		private string[] ReadModels(BinaryReader br, int maxlen)
		{
			var size = br.ReadInt32();
			var offset = br.BaseStream.Position;
			var count = size >> 2;

			count = (count > maxlen) ? maxlen : count;

			var result = new string[count];

			for (int a1 = 0; a1 < count; ++a1)
			{
				
				var key = br.ReadUInt32();
				result[a1] = key.BinString(LookupReturn.EMPTY);

				//foreach (var part in Parts.CarParts.UsageType.PartName)
				//{
				//
				//	(result[a1] + part).BinHash();
				//
				//}
			
			}
			
			return result;
		}

		private List<Parts.CarParts.TempPart> ReadTempParts(BinaryReader br,
			BinaryReader str_reader, int maxlen)
		{
			// Remove padding at the very end
			int size = br.ReadInt32(); // read current size
			var offset = br.BaseStream.Position;
			var result = new List<Parts.CarParts.TempPart>(maxlen); // initialize

			int count = 0;
			
			while (count < maxlen && br.BaseStream.Position < offset + size)
			{
			
				var part = new Parts.CarParts.TempPart();
				part.Disassemble(br, str_reader);
				result.Add(part);
				++count;
			
			}
			
			return result;
		}

		private Dictionary<uint, CustomCP> ReadCustomCP(BinaryReader br, long offset)
		{
			if (offset != -1)
			{

				var map = new Dictionary<uint, CustomCP>();
				br.BaseStream.Position = offset;
				var len = br.ReadInt32();

				if (len > 0)
				{

					var count = br.ReadInt32();

					for (int i = 0; i < count; ++i)
					{

						var cp = new CustomCP();
						cp.Read(br);
						map[cp.Key] = cp;

					}

				}

				return map;

			}

			return null;
		}

		#endregion

		/// <summary>
		/// Assembles entire root of <see cref="DBModelPart"/> into a byte array and 
		/// writes it with <see cref="BinaryWriter"/> provided.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		private void Encode(BinaryWriter bw)
		{
			// Get string map
			var string_dict = this.MakeStringList(out var string_buffer);

			// Get struct map
			var struct_dict = this.MakeStructList(string_dict, out var struct_buffer);

			// Get attribute map
			var attrib_dict = this.MakeAttribList(string_dict, out var attrib_buffer);

			// Get offset map
			var offset_dict = this.MakeOffsetList(attrib_dict, out var offset_buffer);

			// Get models list
			var nummodels = this.MakeModelsList(out var models_buffer);

			// Get temppart list
			var numparts = this.MakeCPPartList(string_dict, offset_dict, struct_dict, out var cppart_buffer);

			// Get custom attribute list
			var custattrs = this.MakeCustomAttrList(out var custat_buffer);

			// Get header
			var header_buffer = this.MakeHeader(attrib_dict.Count, nummodels, struct_dict.Count, numparts);

			// Precalculate size
			int size = 0;
			size += header_buffer.Length + 8;
			size += string_buffer.Length + 8;
			size += offset_buffer.Length + 8;
			size += attrib_buffer.Length + 8;
			size += struct_buffer.Length + 8;
			size += models_buffer.Length + 8;
			size += cppart_buffer.Length + 8;
			size += custat_buffer.Length + 8;

			// Write ID and Size
			bw.WriteEnum(BinBlockID.DBCarParts);
			bw.Write(size);

			// Write header
			bw.WriteEnum(BinBlockID.DBCarParts_Header);
			bw.Write(header_buffer.Length);
			bw.Write(header_buffer);

			// Write strings
			bw.WriteEnum(BinBlockID.DBCarParts_Strings);
			bw.Write(string_buffer.Length);
			bw.Write(string_buffer);

			// Write offsets
			bw.WriteEnum(BinBlockID.DBCarParts_Offsets);
			bw.Write(offset_buffer.Length);
			bw.Write(offset_buffer);

			// Write attributes
			bw.WriteEnum(BinBlockID.DBCarParts_Attribs);
			bw.Write(attrib_buffer.Length);
			bw.Write(attrib_buffer);

			// Write structs
			bw.WriteEnum(BinBlockID.DBCarParts_Structs);
			bw.Write(struct_buffer.Length);
			bw.Write(struct_buffer);

			// Write models
			bw.WriteEnum(BinBlockID.DBCarParts_Models);
			bw.Write(models_buffer.Length);
			bw.Write(models_buffer);

			// Write cpparts
			bw.WriteEnum(BinBlockID.DBCarParts_Array);
			bw.Write(cppart_buffer.Length);
			bw.Write(cppart_buffer);

			// Write custom attributes
			bw.WriteEnum(BinBlockID.DBCarParts_Custom);
			bw.Write(custattrs);
			bw.Write(custat_buffer);
		}

		/// <summary>
		/// Disassembles entire car parts block using <see cref="BinaryReader"/> provided 
		/// into <see cref="DBModelPart"/> collections.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		/// <param name="size">Size of the car parts block.</param>
		private void Decode(BinaryReader br, int size)
		{
			long position = br.BaseStream.Position;
			var offsets = this.FindOffsets(br, size);

			// We need to read part0 as well
			br.BaseStream.Position = offsets[0] + 0x24;
			int maxattrib = br.ReadInt32();
			br.BaseStream.Position = offsets[0] + 0x2C;
			int maxmodels = br.ReadInt32();
			br.BaseStream.Position = offsets[0] + 0x34;
			int maxstruct = br.ReadInt32();
			br.BaseStream.Position = offsets[0] + 0x3C;
			int maxcparts = br.ReadInt32();

			// Get all custom attributes
			var cpmap = this.ReadCustomCP(br, offsets[7]);

			// Initialize stream over string block
			br.BaseStream.Position = offsets[1];
			var length = br.ReadInt32();
			var strarr = br.ReadBytes(length);
			using var StrStream = new MemoryStream(strarr);
			using var StrReader = new BinaryReader(StrStream);

			// Read all attribute offsets
			br.BaseStream.Position = offsets[2];
			var offset_dict = this.ReadOffsets(br);

			// Read all car part attributes
			br.BaseStream.Position = offsets[3];
			var attrib_list = this.ReadAttribs(br, StrReader, maxattrib, cpmap);

			// Read all models
			br.BaseStream.Position = offsets[5];
			var models_list = this.ReadModels(br, maxmodels);

			// Read all car part structs
			br.BaseStream.Position = offsets[4];
			var struct_dict = this.ReadStructs(br, StrReader, maxstruct);

			// Read all temporary parts
			br.BaseStream.Position = offsets[6];
			var temp_cparts = this.ReadTempParts(br, StrReader, maxcparts);

			// Increase capacity based on model count
			this.Capacity = models_list.Length;

			// Generate Model Collections
			for (int a1 = 0; a1 < models_list.Length; ++a1)
			{

				if (String.IsNullOrEmpty(models_list[a1])) continue;

				DBModelPart collection;

				try { collection = new DBModelPart(models_list[a1], this); }
				catch { continue; } // in case exists

				var tempparts = temp_cparts.FindAll(_ => _.Index == a1);

				foreach (var temppart in tempparts)
				{
				
					offset_dict.TryGetValue(temppart.AttribOffset, out var cpoff);
					struct_dict.TryGetValue(temppart.StructOffset, out var cpstr);
					var actual = (Parts.CarParts.CPStruct)((Parts.CarParts.CPStruct)cpstr)?.PlainCopy();
					
					var realpart = new Parts.CarParts.RealCarPart(collection, cpoff?.AttribOffsets.Count ?? 0)
					{
						PartLabel = temppart.PartNameHash.BinString(LookupReturn.EMPTY),
						DebugName = temppart.DebugName,
						CarPartGroupID = temppart.CarPartGroupID,
						UpgradeGroupID = temppart.UpgradeGroupID,
					};

					if (actual != null) realpart.LodStruct.CloneValuesFrom(actual);
					
					foreach (var attroff in cpoff?.AttribOffsets ?? Enumerable.Empty<ushort>())
					{
					
						if (attroff >= attrib_list.Length) continue;
						var addon = (CPAttribute)attrib_list[attroff].PlainCopy();
						realpart.Attributes.Add(addon);
					
					}
					
					collection.ModelCarParts.Add(realpart);
				
				}

				try { this.Add(collection); }
				catch { } // skip if exists

			}

			br.BaseStream.Position = position + size;
		}

		/// <summary>
		/// Sizes and counts of the chunks inside DBCarParts as they would be saved now. Null if there are no models.
		/// </summary>
		public Shared.Framework.CarPartsChunkInfo GetChunkInfo()
		{
			if (this.Count == 0) return null;

			using var ms = new MemoryStream();
			using var bw = new BinaryWriter(ms);
			this.Encode(bw);

			return Shared.Framework.CarPartsChunkInfo.Read(ms.ToArray(), false, this._uniqueAttributesUsed, true);
		}

		/// <summary>
		/// Assembles collection data into byte buffers.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		internal override void Assemble(BinaryWriter bw)
		{
			if (this.Count == 0) return;
			bw.GeneratePadding(this.Alignment);
			this.Encode(bw);
		}

		/// <summary>
		/// Disassembles data into separate collections in this <see cref="DBModelPartManager"/>.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		/// <param name="block"><see cref="Block"/> with offsets.</param>
		internal override void Disassemble(BinaryReader br, Block block)
		{
			if (Block.IsNullOrEmpty(block)) return;
			if (block.BlockID != BinBlockID.DBCarParts) return;

			for (int loop = 0; loop < block.Offsets.Count; ++loop)
			{

				br.BaseStream.Position = block.Offsets[loop] + 4;
				var size = br.ReadInt32();
				this.Decode(br, size);

			}
		}

		/// <summary>
		/// Checks whether CollectionName provided allows creation of a new collection.
		/// </summary>
		/// <param name="cname">CollectionName to check.</param>
		internal override void CreationCheck(string cname)
		{
			if (String.IsNullOrWhiteSpace(cname))
			{

				throw new ArgumentNullException("CollectionName cannot be null, empty or whitespace");

			}

			if (cname.Contains(" "))
			{

				throw new ArgumentException("CollectionName cannot contain whitespace");

			}

			if (this.Find(cname) != null)
			{

				throw new CollectionExistenceException(cname);

			}
		}

		/// <summary>
		/// Exports collection with CollectionName specified to a filename provided.
		/// </summary>
		/// <param name="cname">CollectionName of a collection to export.</param>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		/// <param name="serialized">True if collection exported should be serialized; 
		/// false otherwise.</param>
		public override void Export(string cname, BinaryWriter bw, bool serialized = true)
		{
			var index = this.IndexOf(cname);

			if (index == -1)
			{

				throw new Exception($"Collection named {cname} does not exist");

			}
			else
			{

				if (serialized) this[index].Serialize(bw);
				else throw new NotSupportedException("Collection supports only serialization and no plain export");

			}
		}

		/// <summary>
		/// Imports collection from file provided and attempts to add it to the end of 
		/// this <see cref="Manager{T}"/> in case it does not exist.
		/// </summary>
		/// <param name="type">Type of serialization of a collection.</param>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public override void Import(SerializeType type, BinaryReader br)
		{
			var position = br.BaseStream.Position;
			var header = new SerializationHeader();
			header.Read(br);

			var collection = new DBModelPart();

			if (header.ID != BinBlockID.Nikki)
			{

				throw new Exception($"Missing serialized header in the imported collection");

			}
			else
			{

				if (header.Game != this.GameINT)
				{

					throw new Exception($"Stated game inside collection is {header.Game}, while should be {this.GameINT}");

				}

				if (header.Name != this.Name)
				{

					throw new Exception($"Imported collection is not a collection of type {this.Name}");

				}

				collection.Deserialize(br);

			}

			var index = this.IndexOf(collection);

			if (index == -1)
			{

				collection.Manager = this;
				this.Add(collection);

			}
			else
			{

				switch (type)
				{
					case SerializeType.Negate:
						break;

					case SerializeType.Override:
						collection.Manager = this;
						this.Replace(collection, index);
						break;

					case SerializeType.Synchronize:
						this[index].Synchronize(collection);
						break;

					default:
						break;
				}

			}
		}
	}
}
