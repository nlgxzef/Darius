using Nikki.Reflection.Enum;
using System;
using System.Collections.Generic;
using System.IO;



namespace Nikki.Support.Shared.Framework
{
	/// <summary>
	/// Sizes and counts of the chunks inside DBCarParts (0x80034602), as a DBModelPartManager would save them now.
	/// </summary>
	public class CarPartsChunkInfo
	{
		/// <summary>
		/// The largest value a 16-bit reference can hold.
		/// </summary>
		public const int WordLimit = UInt16.MaxValue;

		/// <summary>
		/// One chunk inside DBCarParts.
		/// </summary>
		public class Chunk
		{
			/// <summary>
			/// What the chunk holds.
			/// </summary>
			public string Name { get; internal set; }

			/// <summary>
			/// ID of the chunk.
			/// </summary>
			public BinBlockID ID { get; internal set; }

			/// <summary>
			/// Size of the chunk's data, without its 8-byte header.
			/// </summary>
			public int Size { get; internal set; }

			/// <summary>
			/// How many entries the chunk holds; -1 when it has no count.
			/// </summary>
			public int Count { get; internal set; } = -1;

			/// <summary>
			/// What one entry is called, such as "strings".
			/// </summary>
			public string Unit { get; internal set; }
		}

		/// <summary>
		/// The chunks in the order they are written.
		/// </summary>
		public List<Chunk> Chunks { get; } = new List<Chunk>();

		/// <summary>
		/// Size of the whole DBCarParts chunk, with its header.
		/// </summary>
		public int TotalSize { get; private set; }

		/// <summary>
		/// Size of all attribute tables in WORDs, which is the offset the last table would have; -1 if unknown.
		/// </summary>
		public int TableWords { get; private set; } = -1;

		/// <summary>
		/// True if parts refer to their attribute table with a 16-bit offset in WORDs, so that the tables can take
		/// at most <see cref="WordLimit"/> WORDs: past that, parts get the attributes of other parts.
		/// </summary>
		public bool TablesHave16BitOffsets { get; private set; }

		/// <summary>
		/// Reads the sizes and counts of a DBCarParts chunk.
		/// </summary>
		/// <param name="data">The chunk with its ID and size, little endian.</param>
		/// <param name="underground1">True for the NFS Underground header, which has only part and attribute counts.</param>
		/// <param name="tableWords">Size of the attribute tables in WORDs, or -1 to count them from the chunk.</param>
		/// <param name="sixteenBit">True if parts refer to their tables with 16-bit offsets.</param>
		public static CarPartsChunkInfo Read(byte[] data, bool underground1, int tableWords, bool sixteenBit)
		{
			var result = new CarPartsChunkInfo
			{
				TotalSize = data.Length,
				TableWords = tableWords,
				TablesHave16BitOffsets = sixteenBit,
			};

			using var ms = new MemoryStream(data);
			using var br = new BinaryReader(ms);

			br.BaseStream.Position = 8; // DBCarParts ID and size
			byte[] header = null;

			while (br.BaseStream.Position + 8 <= data.Length)
			{
				var id = (BinBlockID)br.ReadUInt32();
				var size = br.ReadInt32();
				var start = (int)br.BaseStream.Position;
				if (size < 0 || start + size > data.Length) size = data.Length - start;

				var chunk = new Chunk() { ID = id, Size = size };
				var body = new byte[size];
				Array.Copy(data, start, body, 0, size);

				switch (id)
				{
					case BinBlockID.DBCarParts_Header:
						chunk.Name = "Header";
						header = body;
						break;

					case BinBlockID.DBCarParts_Strings:
						chunk.Name = "Strings";
						chunk.Unit = "strings";
						chunk.Count = CountStrings(body);
						break;

					case BinBlockID.DBCarParts_Offsets:
						chunk.Name = "Attribute Tables";
						chunk.Unit = "tables";
						chunk.Count = result.CountTables(body);
						break;

					case BinBlockID.DBCarParts_Attribs:
						chunk.Name = "Attributes";
						chunk.Unit = "attributes";
						chunk.Count = HeaderCount(header, underground1 ? 0x18 : 0x20);
						break;

					case BinBlockID.DBCarParts_Structs:
						chunk.Name = "Model Tables";
						chunk.Unit = "tables";
						chunk.Count = HeaderCount(header, 0x30);
						break;

					case BinBlockID.DBCarParts_Models:
						chunk.Name = "Models";
						chunk.Unit = "models";
						chunk.Count = HeaderCount(header, 0x28);
						break;

					case BinBlockID.DBCarParts_Array:
						chunk.Name = "Parts";
						chunk.Unit = "parts";
						chunk.Count = HeaderCount(header, underground1 ? 0x10 : 0x38);
						break;

					case BinBlockID.DBCarParts_Custom:
						chunk.Name = "Custom Attributes";
						break;

					default:
						chunk.Name = $"0x{(uint)id:X8}";
						break;
				}

				result.Chunks.Add(chunk);
				br.BaseStream.Position = start + size;
			}

			return result;
		}

		private static int HeaderCount(byte[] header, int offset)
		{
			if (header is null || header.Length < offset + 4) return -1;
			return BitConverter.ToInt32(header, offset);
		}

		// Strings are written one after another, each ending with at least one zero, and the space before the first
		// one is zero too, so every run of bytes that are not zero is a string
		private static int CountStrings(byte[] body)
		{
			int count = 0;
			bool inside = false;

			foreach (var b in body)
			{
				if (b != 0 && !inside) ++count;
				inside = b != 0;
			}

			return count;
		}

		// Each table is a WORD count followed by that many WORD attribute indices
		private int CountTables(byte[] body)
		{
			int words = body.Length / 2;
			int end = this.TableWords >= 0 ? Math.Min(this.TableWords, words) : words;
			int position = 0;
			int count = 0;

			while (position < end)
			{
				int n = BitConverter.ToUInt16(body, position * 2);
				position += 1 + n;
				++count;
			}

			if (this.TableWords < 0) this.TableWords = position;
			return count;
		}
	}
}
