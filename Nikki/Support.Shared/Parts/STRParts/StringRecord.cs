using CoreExtensions.IO;
using CoreExtensions.Text;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Exception;
using Nikki.Support.Shared.Class;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;



namespace Nikki.Support.Shared.Parts.STRParts
{
	/// <summary>
	/// Represents unit string record, which consists of key, label and text.
	/// </summary>
	public class StringRecord : SubPart
	{
		/// <summary>
		/// Key of the label as a BinHash.
		/// </summary>
		public uint Key { get; set; }

		/// <summary>
		/// Label of this <see cref="StringRecord"/>.
		/// </summary>
		public string Label { get; set; }

		/// <summary>
		/// Text of this <see cref="StringRecord"/>, decoded from its packed bytes with the set of its block.
		/// Setting a text that can't be written throws and changes nothing.
		/// </summary>
		public string Text
		{
			get
			{

				var set = this.ThisSTRBlock?.Charset;

				if (this._text is null || !ReferenceEquals(set, this._decodedWith))
				{

					this._text = set is null ? ToRaw(this._packed) : set.Decode(this._packed);
					this._decodedWith = set;

				}

				return this._text;

			}
			set
			{

				var typed = value ?? String.Empty;

				// The same text keeps its bytes, also ones that don't decode
				if (typed == this.Text) return;

				var bytes = this.Encode(typed, out var refused);

				if (refused.Count > 0) throw new ArgumentException(this.Refusal(refused));

				this.SetPacked(bytes);

			}
		}

		// What is in the file. The text is only its reading, so an unedited string keeps its exact bytes.
		private byte[] _packed = Array.Empty<byte>();
		private string _text;
		private Charset _decodedWith;

		/// <summary>
		/// Length of the label with null-termination.
		/// </summary>
		public int NulledLabelLength => (this.Label == null) ? 0 : this.Label.Length + 1;

		/// <summary>
		/// Length of the packed text with null-termination.
		/// </summary>
		public int NulledTextLength => this._packed.Length + 1;

		/// <summary>
		/// Constant string value "Key".
		/// </summary>
		public const string key = "Key";

		/// <summary>
		/// Constant string value "Label".
		/// </summary>
		public const string label = "Label";

		/// <summary>
		/// Constant string value "Text".
		/// </summary>
		public const string text = "Text";

		/// <summary>
		/// <see cref="STRBlock"/> to which this <see cref="StringRecord"/> belongs to.
		/// </summary>
		public STRBlock ThisSTRBlock { get; set; }

		/// <summary>
		/// Initializes new instance of <see cref="StringRecord"/>.
		/// </summary>
		/// <param name="block"><see cref="STRBlock"/> to which this 
		/// <see cref="StringRecord"/> belongs to.</param>
		public StringRecord(STRBlock block)
		{
			this.Label = String.Empty;
			this.ThisSTRBlock = block;
		}

		/// <summary>
		/// Determines whether this instance and a specified object, which must also be a
		/// <see cref="StringRecord"/> object, have the same value.
		/// </summary>
		/// <param name="obj">The <see cref="StringRecord"/> to compare to this instance.</param>
		/// <returns>True if obj is a <see cref="StringRecord"/> and its value is the same as 
		/// this instance; false otherwise. If obj is null, the method returns false.
		/// </returns>
		public override bool Equals(object obj) => obj is StringRecord record && this == record;

		/// <summary>
		/// Returns the hash code for this <see cref="StringRecord"/>.
		/// </summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		public override int GetHashCode() =>
			Tuple.Create(this.Key, this.Label ?? string.Empty, this.Text ?? string.Empty).GetHashCode();

		/// <summary>
		/// Determines whether two specified <see cref="StringRecord"/> have the same value.
		/// </summary>
		/// <param name="s1">The first <see cref="StringRecord"/> to compare, or null.</param>
		/// <param name="s2">The second <see cref="StringRecord"/> to compare, or null.</param>
		/// <returns>True if the value of c1 is the same as the value of c2; false otherwise.</returns>
		public static bool operator== (StringRecord s1, StringRecord s2)
		{
			if (s1 is null) return s2 is null;
			else if (s2 is null) return false;
			return s1.Key == s2.Key;
		}

		/// <summary>
		/// Determines whether two specified <see cref="StringRecord"/> have different values.
		/// </summary>
		/// <param name="s1">The first <see cref="StringRecord"/> to compare, or null.</param>
		/// <param name="s2">The second <see cref="StringRecord"/> to compare, or null.</param>
		/// <returns>True if the value of c1 is different from the value of c2; false otherwise.</returns>
		public static bool operator!= (StringRecord s1, StringRecord s2) => !(s1 == s2);

		/// <summary>
		/// Returns key, label and text of this <see cref="StringRecord"/> as a string.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString()
		{
			return $"{key}: 0x{this.Key:X8} | {label}: {this.Label} | {text}: {this.Text}";
		}

		/// <summary>
		/// Sets value provided at the <see cref="StringRecord"/> property specified. 
		/// </summary>
		/// <param name="PropertyName">Property of the <see cref="StringRecord"/>. Range: 
		/// Key, Label, Text.</param>
		/// <param name="value">Value to set.</param>
		public void SetValue(string PropertyName, string value)
		{
			switch (PropertyName)
			{
				case key:
					if (!value.IsHexString())
					{

						throw new ArgumentException("Unable to convert key passed to a hex-hash, or it equals 0");

					}

					var hash = Convert.ToUInt32(value, 16);

					if (hash == this.Key) return;

					if (this.ThisSTRBlock.GetRecord(hash) != null)
					{

						throw new ArgumentException($"StringRecord with key {value} already exist");

					}

					this.Key = hash;
					return;

				case label:
					this.Label = value;
					return;

				case text:
					this.Text = value;
					return;

				default:
					throw new InfoAccessException(PropertyName);
			}
		}

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new StringRecord(this.ThisSTRBlock)
			{
				Key = this.Key,
				Label = this.Label
			};

			result.SetPacked(this._packed);
			return result;
		}

		#region Packed Text

		/// <summary>
		/// Tells why a text can't be written, without setting it.
		/// </summary>
		/// <param name="value">Text to check.</param>
		/// <returns>The reason, or null if the text can be written.</returns>
		public string CheckText(string value)
		{
			value ??= String.Empty;

			if (value == this.Text) return null;

			this.Encode(value, out var refused);

			return refused.Count == 0 ? null : this.Refusal(refused);
		}

		/// <summary>
		/// Gets the packed bytes as characters, which is how Binarius showed them before v2.11.
		/// </summary>
		/// <returns>One character per byte.</returns>
		public string GetRawText() => ToRaw(this._packed);

		/// <summary>
		/// Compares the text.
		/// </summary>
		/// <param name="value">Text to compare with.</param>
		/// <returns>True if it is the same.</returns>
		public bool MatchesText(string value) => value == this.Text;

		/// <summary>
		/// Takes the packed text of another record as it is, to undo an edit.
		/// </summary>
		/// <param name="other">Copy of the record to take the text of.</param>
		public void CopyTextFrom(StringRecord other) => this.SetPacked(other._packed);

		internal void SetPacked(byte[] bytes)
		{
			this._packed = bytes;
			this._text = null;
		}

		internal void ReadPacked(BinaryReader br) => this.SetPacked(br.ReadNullTermUTF8ByteArray());

		internal void WritePacked(BinaryWriter bw)
		{
			bw.Write(this._packed);
			bw.Write((byte)0);
		}

		private static string ToRaw(byte[] bytes)
		{
			var chars = new char[bytes.Length];

			for (int loop = 0; loop < chars.Length; ++loop) chars[loop] = (char)bytes[loop];

			return new string(chars);
		}

		private byte[] Encode(string value, out List<int> refused)
		{
			var set = this.ThisSTRBlock?.Charset;

			if (set != null) return set.Encode(value, out refused);

			var bytes = new List<byte>(value.Length);
			refused = new List<int>();

			// Without a set only ASCII is the same in every language
			foreach (var point in Charset.CodePoints(value))
			{

				if (point > 0 && point < 0x80) bytes.Add((byte)point);
				else refused.Add(point);

			}

			return bytes.ToArray();
		}

		private string Refusal(List<int> points) => this.Problem(points) + " Nothing was changed." + Hint(points);

		private string Problem(List<int> points)
		{
			var distinct = points.Distinct().ToList();
			var names = String.Join(", ", distinct.Take(10).Select(Name));

			if (distinct.Count > 10) names += $" and {distinct.Count - 10} more";

			var start = $"String 0x{this.Key:X8}: cannot encode {names}";
			var set = this.ThisSTRBlock?.Charset;

			if (set is null)
			{

				return start + ", as the character set of this file is not known. Only ASCII can be written unless the " +
					"file name starts with a language, like English_Frontend.bin, or the file has a character set.";

			}

			var language = this.ThisSTRBlock.Language;

			return start + (String.IsNullOrEmpty(language)
				? " with the character set of this language."
				: $" with the {language} character set.");
		}

		private static string Hint(List<int> points) => points.Contains(0xFFFD)
			? " U+FFFD usually means that the script was not saved as UTF-8."
			: String.Empty;

		private static string Name(int point)
		{
			var code = $"U+{point:X4}";

			if (point < 0x20 || (point >= 0x7F && point < 0xA0) || point == 0xFFFD || (point >= 0xD800 && point < 0xE000)) return code;

			return new StringBuilder(Char.ConvertFromUtf32(point)).Append(' ').Append(code).ToString();
		}

		#endregion
	}
}