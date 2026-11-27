using Nikki.Reflection.Abstract;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Nikki.Support.Shared.Parts.STRParts
{
    public class Charset : SubPart
    {
        /// <summary>
		/// Number of entries in this <see cref="Charset"/>.
		/// </summary>
		public int NumEntries { get; set; }

        /// <summary>
        /// List of the entries in this <see cref="Charset"/>.
        /// </summary>
        public ushort[] EntryTable { get; set; }

        /// <summary>
		/// Constant string value "NumEntries".
		/// </summary>
		public const string numEntries = "NumEntries";

		/// <summary>
		/// Name of the language of this <see cref="Charset"/>, if known.
		/// </summary>
		internal string Name { get; set; }

		/// <summary>
		/// Initializes new instance of <see cref="Charset"/>.
		/// </summary>
		public Charset()
        {
            this.NumEntries = 0;
            this.EntryTable = new ushort[0xC00];
        }
        /*
        /// <summary>
		/// Determines whether this instance and a specified object, which must also be a
		/// <see cref="Charset"/> object, have the same value.
		/// </summary>
		/// <param name="obj">The <see cref="Charset"/> to compare to this instance.</param>
		/// <returns>True if obj is a <see cref="Charset"/> and its value is the same as 
		/// this instance; false otherwise. If obj is null, the method returns false.
		/// </returns>
		public override bool Equals(object obj) => obj is Charset set && this == set;

        /// <summary>
		/// Determines whether two specified <see cref="Charset"/> have the same value.
		/// </summary>
		/// <param name="s1">The first <see cref="Charset"/> to compare, or null.</param>
		/// <param name="s2">The second <see cref="Charset"/> to compare, or null.</param>
		/// <returns>True if the value of c1 is the same as the value of c2; false otherwise.</returns>
		public static bool operator ==(Charset s1, Charset s2)
        {
            if (s1 is null) return s2 is null;
            else if (s2 is null) return false;
            return s1.NumEntries == s2.NumEntries && s1.EntryTable == s2.EntryTable;
        }

        /// <summary>
        /// Determines whether two specified <see cref="Charset"/> have different values.
        /// </summary>
        /// <param name="s1">The first <see cref="Charset"/> to compare, or null.</param>
        /// <param name="s2">The second <see cref="Charset"/> to compare, or null.</param>
        /// <returns>True if the value of c1 is different from the value of c2; false otherwise.</returns>
        public static bool operator !=(Charset s1, Charset s2) => !(s1 == s2);
        */

        /// <summary>
		/// Returns number of entries of this <see cref="Charset"/> as a string.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString()
        {
            return $"{numEntries}: {this.NumEntries}";
        }

        /// <summary>
        /// Returns total length of this <see cref="Charset"/>.
        /// </summary>
        /// <returns>Length of charset.</returns>
        public int Size()
        {
            return (sizeof(int) + EntryTable.Length * sizeof(ushort));
        }

		/// <summary>
		/// Decodes packed bytes the way the games do.
		/// </summary>
		/// <param name="bytes">Packed bytes of a string, up to the first null.</param>
		/// <returns>Text of the string.</returns>
		public string Decode(byte[] bytes)
		{
			var bld = new StringBuilder(bytes.Length);
			var table = this.EntryTable;

			for (int i = 0; i < bytes.Length && bytes[i] != 0;)
			{

				int chr = bytes[i++];

				if (chr >= 0x80)
				{

					int entry = table[chr];

					if (entry >= 0x80)
					{

						chr = entry;

					}
					else if (entry != 0) // first of two bytes, the second one is used up either way
					{

						int index = -1;

						if (i < bytes.Length)
						{

							if (bytes[i] >= 0x80) index = (entry << 7) + bytes[i] - 0x80;
							++i;

						}

						chr = index >= 0 && index < table.Length && table[index] != 0 ? table[index] : '_';

					}

					// An empty entry is the byte itself

				}

				bld.Append((char)chr);

			}

			return bld.ToString();
		}

		/// <summary>
		/// Encodes text the way the games do.
		/// </summary>
		/// <param name="str">Text to encode.</param>
		/// <param name="invalid">Code points that cannot be written with this <see cref="Charset"/>. They are not
		/// in the result.</param>
		/// <returns>Packed bytes, without a null at the end.</returns>
		public byte[] Encode(string str, out List<int> invalid)
		{
			var bytes = new List<byte>();
			invalid = new List<int>();

			foreach (var point in CodePoints(str))
			{

				if (!this.TryEncode(point, bytes)) invalid.Add(point);

			}

			return bytes.ToArray();
		}

		/// <summary>
		/// Adds bytes of one character.
		/// </summary>
		internal bool TryEncode(int point, List<byte> bytes)
		{
			if (point == 0 || point > 0xFFFF) return false;

			// The games also add 0x100 from 0xFF80, for sign-extended bytes. In text that would turn U+FFFD into another
			// character without a word, and no retail set has such entries.
			var chr = point;

			if (chr < 0x80)
			{

				bytes.Add((byte)chr);
				return true;

			}

			var table = this.EntryTable;
			var count = Math.Min(this.NumEntries, table.Length);

			for (int index = 0x80; index < count; ++index)
			{

				if (table[index] != chr) continue;

				if (index < 0x100)
				{

					bytes.Add((byte)index);
					return true;

				}

				for (int lead = 0x80; lead < 0x100; ++lead)
				{

					if (table[lead] != index >> 7) continue;

					bytes.Add((byte)lead);
					bytes.Add((byte)((index & 0x7F) + 0x80));
					return true;

				}

				return false;

			}

			// An empty entry shows the byte itself
			if (chr >= 0x100 || table[chr] != 0) return false;

			bytes.Add((byte)chr);
			return true;
		}

		/// <summary>
		/// Whether another <see cref="Charset"/> has the same table.
		/// </summary>
		internal bool HasSameTable(Charset other) =>
			this.NumEntries == other.NumEntries && this.EntryTable.SequenceEqual(other.EntryTable);

		/// <summary>
		/// Reads a <see cref="Charset"/> as it is in the files.
		/// </summary>
		internal static Charset Read(BinaryReader br)
		{
			var result = new Charset() { NumEntries = br.ReadInt32() };

			for (int loop = 0; loop < result.EntryTable.Length; ++loop) result.EntryTable[loop] = br.ReadUInt16();

			return result;
		}

		/// <summary>
		/// Characters of a string, with a surrogate pair as one.
		/// </summary>
		internal static IEnumerable<int> CodePoints(string str)
		{
			if (str is null) yield break;

			for (int i = 0; i < str.Length; ++i)
			{

				if (i + 1 < str.Length && Char.IsSurrogatePair(str, i))
				{

					yield return Char.ConvertToUtf32(str, i);
					++i;

				}
				else
				{

					yield return str[i];

				}

			}
		}

        /// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
        {
            var result = new Charset()
            {
                NumEntries = this.NumEntries,
                EntryTable = (ushort[])this.EntryTable.Clone(),
                Name = this.Name
            };

            return result;
        }
    }
}
