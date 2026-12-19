using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Exception;
using Nikki.Utils;
using System;
using System.Globalization;
using System.Linq;
using System.Text;



namespace Nikki.Support.Shared.Class
{
	/// <summary>
	/// Reads and writes fields of records kept as bytes.
	/// </summary>
	public static class RecordFields
	{
		/// <summary>
		/// Zero terminated ASCII string of a fixed size field.
		/// </summary>
		public static string GetString(byte[] data, int offset, int length)
		{
			int end = Array.IndexOf(data, (byte)0, offset, length);
			if (end < 0) end = offset + length;
			return Encoding.ASCII.GetString(data, offset, end - offset);
		}

		/// <summary>
		/// Writes a zero padded ASCII string into a fixed size field; it keeps a zero after the text.
		/// </summary>
		public static void SetString(byte[] data, int offset, int length, string value)
		{
			value ??= String.Empty;
			if (value.Length >= length) throw new ArgumentLengthException(length - 1);
			if (value.Any(_ => _ > 0x7F)) throw new ArgumentException("Value can only have ASCII characters");
			Array.Clear(data, offset, length);
			Encoding.ASCII.GetBytes(value).CopyTo(data, offset);
		}

		/// <summary>
		/// A hash as its name if known, otherwise as 0x and its hexadecimal value; empty for 0.
		/// </summary>
		public static string HashToString(uint key)
		{
			if (key == 0) return String.Empty;
			return Map.BinKeys.TryGetValue(key, out var name) ? name : $"0x{key:X8}";
		}

		/// <summary>
		/// Adds a name read with its hash to the known names, so that fields with that hash show it. A name stored cut off
		/// does not have the hash stored with it and is not added; one hashed in upper case is added in upper case.
		/// </summary>
		public static void LearnName(uint key, string name)
		{
			if (Hashing.PauseHashSave || key == 0 || String.IsNullOrWhiteSpace(name)) return;
			if (!IsHashOf(key, name))
			{
				name = name.ToUpperInvariant();
				if (!IsHashOf(key, name)) return;
			}
			Map.BinKeys.TryAdd(key, name);
		}

		private static bool IsHashOf(uint key, string name)
		{
			var result = UInt32.MaxValue;
			foreach (var c in name) result = unchecked(result * 0x21 + (byte)c);
			return result == key;
		}

		/// <summary>
		/// A hash from a name, from 0x and a hexadecimal value, or 0 from an empty string.
		/// </summary>
		public static uint StringToHash(string value)
		{
			if (String.IsNullOrEmpty(value)) return 0;
			if (value.Length > 2 && value.StartsWith("0x", StringComparison.OrdinalIgnoreCase) &&
				UInt32.TryParse(value.AsSpan(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var key))
			{
				return key;
			}
			return value.BinHash();
		}

		/// <summary>
		/// Several floats as a field that expands to them.
		/// </summary>
		/// <param name="data">Bytes that have the values; changes are written to them.</param>
		/// <param name="offset">Offset of the first value.</param>
		/// <param name="stride">Bytes from a value to the next one.</param>
		/// <param name="names">Name of each value.</param>
		public static ValueList Floats(byte[] data, int offset, int stride, string[] names) => ValueList.Create(names,
			_ => BitConverter.ToSingle(data, offset + _ * stride),
			(index, value) => BitConverter.GetBytes(value).CopyTo(data, offset + index * stride));

		/// <summary>
		/// Several int32 values as a field that expands to them.
		/// </summary>
		public static ValueList Ints(byte[] data, int offset, int stride, string[] names) => ValueList.Create(names,
			_ => BitConverter.ToInt32(data, offset + _ * stride),
			(index, value) => BitConverter.GetBytes(value).CopyTo(data, offset + index * stride));

		/// <summary>
		/// Several bytes as a field that expands to them.
		/// </summary>
		public static ValueList Bytes(byte[] data, int offset, int stride, string[] names) => ValueList.Create(names,
			_ => data[offset + _ * stride],
			(index, value) => data[offset + index * stride] = value);

		/// <summary>
		/// Several hashes as a field that expands to them: names where known, otherwise 0x and the hexadecimal value; empty for 0.
		/// </summary>
		public static ValueList Hashes(byte[] data, int offset, int stride, string[] names) => ValueList.Create(names,
			_ => HashToString(BitConverter.ToUInt32(data, offset + _ * stride)),
			(index, value) => BitConverter.GetBytes(StringToHash(value)).CopyTo(data, offset + index * stride));
	}

	/// <summary>
	/// A sub-record shown inside a record: a view of bytes the record keeps, so edits change the record's bytes.
	/// </summary>
	[System.ComponentModel.TypeConverter(typeof(System.ComponentModel.ExpandableObjectConverter))]
	public abstract class RecordView : SubPart
	{
		/// <summary>
		/// Bytes the view reads and writes.
		/// </summary>
		protected byte[] Data { get; private set; }

		/// <summary>
		/// Offset of the view in <see cref="Data"/>.
		/// </summary>
		protected int Base { get; private set; }

		/// <summary>
		/// Index of the view in its list.
		/// </summary>
		[System.ComponentModel.Browsable(false)]
		public int Index { get; private set; }

		/// <summary>
		/// Name shown for the view in its list.
		/// </summary>
		[System.ComponentModel.Browsable(false)]
		public string Label { get; internal set; }

		internal void Attach(byte[] data, int offset, int index)
		{
			this.Data = data;
			this.Base = offset;
			this.Index = index;
		}

		protected byte GetU8(int offset) => this.Data[this.Base + offset];
		protected void SetU8(int offset, byte value) => this.Data[this.Base + offset] = value;
		protected sbyte GetS8(int offset) => (sbyte)this.Data[this.Base + offset];
		protected void SetS8(int offset, sbyte value) => this.Data[this.Base + offset] = (byte)value;
		protected ushort GetU16(int offset) => BitConverter.ToUInt16(this.Data, this.Base + offset);
		protected void SetU16(int offset, ushort value) => BitConverter.GetBytes(value).CopyTo(this.Data, this.Base + offset);
		protected short GetS16(int offset) => BitConverter.ToInt16(this.Data, this.Base + offset);
		protected void SetS16(int offset, short value) => BitConverter.GetBytes(value).CopyTo(this.Data, this.Base + offset);
		protected uint GetU32(int offset) => BitConverter.ToUInt32(this.Data, this.Base + offset);
		protected void SetU32(int offset, uint value) => BitConverter.GetBytes(value).CopyTo(this.Data, this.Base + offset);
		protected int GetS32(int offset) => BitConverter.ToInt32(this.Data, this.Base + offset);
		protected void SetS32(int offset, int value) => BitConverter.GetBytes(value).CopyTo(this.Data, this.Base + offset);
		protected float GetF32(int offset) => BitConverter.ToSingle(this.Data, this.Base + offset);
		protected void SetF32(int offset, float value) => BitConverter.GetBytes(value).CopyTo(this.Data, this.Base + offset);
		protected string GetString(int offset, int length) => RecordFields.GetString(this.Data, this.Base + offset, length);
		protected void SetString(int offset, int length, string value) => RecordFields.SetString(this.Data, this.Base + offset, length, value);
		protected string GetHash(int offset) => RecordFields.HashToString(this.GetU32(offset));
		protected void SetHash(int offset, string value) => this.SetU32(offset, RecordFields.StringToHash(value));
		protected ValueList Floats(int offset, int count, int stride = 4) => RecordFields.Floats(this.Data, this.Base + offset, stride, ValueList.Numbers(count));
		protected ValueList Floats(int offset, string[] names, int stride = 4) => RecordFields.Floats(this.Data, this.Base + offset, stride, names);
		protected ValueList Ints(int offset, int count, int stride = 4) => RecordFields.Ints(this.Data, this.Base + offset, stride, ValueList.Numbers(count));
		protected ValueList Bytes(int offset, int count, int stride = 1) => RecordFields.Bytes(this.Data, this.Base + offset, stride, ValueList.Numbers(count));
		protected ValueList Hashes(int offset, int count, int stride = 4) => RecordFields.Hashes(this.Data, this.Base + offset, stride, ValueList.Numbers(count));

		/// <summary>
		/// Size of the view in bytes.
		/// </summary>
		[System.ComponentModel.Browsable(false)]
		public abstract int ViewSize { get; }

		/// <summary>
		/// Creates a plain copy of the objects that contains same values: a detached copy of the bytes.
		/// </summary>
		public override SubPart PlainCopy()
		{
			var result = (RecordView)Activator.CreateInstance(this.GetType());
			var copy = new byte[this.ViewSize];
			Array.Copy(this.Data, this.Base, copy, 0, this.ViewSize);
			result.Attach(copy, 0, this.Index);
			return result;
		}

		/// <summary>
		/// Clones values of another <see cref="SubPart"/>.
		/// </summary>
		public override void CloneValuesFrom(SubPart other)
		{
			if (other is RecordView view && view.GetType() == this.GetType())
			{
				Array.Copy(view.Data, view.Base, this.Data, this.Base, this.ViewSize);
			}
		}
	}
}
