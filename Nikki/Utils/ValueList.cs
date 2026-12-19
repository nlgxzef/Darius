using Nikki.Support.Shared.Class;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;



namespace Nikki.Utils
{
	/// <summary>
	/// A fixed number of values of one type shown as one field that expands to its values, each with a name such as 1, 2
	/// or X, Y. It reads and writes the values where they are kept, so a change to one changes its owner.
	/// </summary>
	[TypeConverter(typeof(ValueListConverter))]
	public sealed class ValueList
	{
		private readonly string[] _names;
		private readonly Func<int, object> _get;
		private readonly Action<int, object> _set;

		/// <summary>
		/// Type of the values.
		/// </summary>
		[Browsable(false)]
		public Type ValueType { get; }

		/// <summary>
		/// Number of values.
		/// </summary>
		[Browsable(false)]
		public int Count => this._names.Length;

		/// <summary>
		/// True if the values cannot be changed.
		/// </summary>
		[Browsable(false)]
		public bool IsReadOnly => this._set == null;

		/// <summary>
		/// Names of the values, in their order.
		/// </summary>
		[Browsable(false)]
		public IReadOnlyList<string> Names => this._names;

		/// <summary>
		/// Gets or sets the value at an index.
		/// </summary>
		public object this[int index]
		{
			get => this._get(index);
			set
			{
				if (this.IsReadOnly) throw new InvalidOperationException("These values are read-only");
				this._set(index, value);
			}
		}

		private ValueList(Type type, string[] names, Func<int, object> get, Action<int, object> set)
		{
			this.ValueType = type;
			this._names = names;
			this._get = get;
			this._set = set;
		}

		/// <summary>
		/// Creates a list of values read and written by the functions given.
		/// </summary>
		public static ValueList Create<T>(string[] names, Func<int, T> get, Action<int, T> set) =>
			new ValueList(typeof(T), names, _ => get(_), (index, value) => set(index, (T)value));

		/// <summary>
		/// Creates a list of values that cannot be changed, named by their numbers or by the names given.
		/// </summary>
		public static ValueList ReadOnly<T>(IEnumerable<T> values, string[] names = null)
		{
			var array = values.ToArray();
			return new ValueList(typeof(T), names ?? Numbers(array.Length), _ => array[_], null);
		}

		/// <summary>
		/// Creates a list of hashes that cannot be changed, shown by name where known. The names are looked up when the list
		/// is read, so one that becomes known later, such as that of a texture in a file loaded after it, is shown as well.
		/// </summary>
		public static ValueList ReadOnlyHashes(uint[] keys) =>
			new ValueList(typeof(string), Numbers(keys.Length), _ => RecordFields.HashToString(keys[_]), null);

		/// <summary>
		/// Number of values, as the field shows itself when it is not expanded.
		/// </summary>
		public override string ToString() => this.Count == 1 ? "(1 value)" : $"({this.Count} values)";

		/// <summary>
		/// Names 1, 2, 3 and so on, with zeros before them where needed so that they keep their order when sorted.
		/// </summary>
		public static string[] Numbers(int count) => Numbered(String.Empty, 1, count);

		/// <summary>
		/// Names made of a word and a number, such as Skill0 to Skill9.
		/// </summary>
		public static string[] Numbered(string word, int first, int count)
		{
			var digits = (first + count - 1).ToString(CultureInfo.InvariantCulture).Length;
			return Enumerable.Range(first, Math.Max(0, count)).Select(_ => word + _.ToString(CultureInfo.InvariantCulture).PadLeft(digits, '0')).ToArray();
		}

		/// <summary>
		/// Names of the values of a table by rows: each row's name followed by each column's name.
		/// </summary>
		public static string[] Table(string[] rows, params string[] columns) =>
			rows.SelectMany(_ => columns, (row, column) => row + column).ToArray();

		/// <summary>
		/// Names of the values of a vector: X, Y and Z.
		/// </summary>
		public static string[] Vector => new[] { "X", "Y", "Z" };

		/// <summary>
		/// Names of the values of a 4x4 matrix by rows: 1X, 1Y, 1Z, 1W, 2X and so on.
		/// </summary>
		public static string[] Matrix => Table(Numbers(4), "X", "Y", "Z", "W");
	}

	/// <summary>
	/// Shows the values of a <see cref="ValueList"/> under it.
	/// </summary>
	public class ValueListConverter : ExpandableObjectConverter
	{
		/// <summary>
		/// True if the value has values to show under it.
		/// </summary>
		public override bool GetPropertiesSupported(ITypeDescriptorContext context) => true;

		/// <summary>
		/// Gets the values as properties.
		/// </summary>
		public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
		{
			if (value is not ValueList list) return PropertyDescriptorCollection.Empty;
			var result = new PropertyDescriptor[list.Count];
			for (int loop = 0; loop < result.Length; ++loop) result[loop] = new ValueListItemDescriptor(list, loop);
			return new ValueListItemCollection(result);
		}
	}

	/// <summary>
	/// The values of a <see cref="ValueList"/> as properties. They keep their order when the property grid sorts by name.
	/// </summary>
	public class ValueListItemCollection : PropertyDescriptorCollection
	{
		/// <summary>
		/// Initializes new instance of <see cref="ValueListItemCollection"/>.
		/// </summary>
		public ValueListItemCollection(PropertyDescriptor[] properties) : base(properties) { }

		/// <inheritdoc/>
		public override PropertyDescriptorCollection Sort() => this;

		/// <inheritdoc/>
		public override PropertyDescriptorCollection Sort(string[] names) => this;

		/// <inheritdoc/>
		public override PropertyDescriptorCollection Sort(string[] names, System.Collections.IComparer comparer) => this;

		/// <inheritdoc/>
		public override PropertyDescriptorCollection Sort(System.Collections.IComparer comparer) => this;
	}

	/// <summary>
	/// One value of a <see cref="ValueList"/>.
	/// </summary>
	public class ValueListItemDescriptor : PropertyDescriptor
	{
		private readonly ValueList _list;
		private readonly int _index;

		/// <summary>
		/// Initializes new instance of <see cref="ValueListItemDescriptor"/>.
		/// </summary>
		public ValueListItemDescriptor(ValueList list, int index) : base(list.Names[index], null)
		{
			this._list = list;
			this._index = index;
		}

		/// <inheritdoc/>
		public override Type ComponentType => typeof(ValueList);

		/// <inheritdoc/>
		public override bool IsReadOnly => this._list.IsReadOnly;

		/// <inheritdoc/>
		public override Type PropertyType => this._list.ValueType;

		/// <inheritdoc/>
		public override bool CanResetValue(object component) => false;

		/// <inheritdoc/>
		public override object GetValue(object component) => (component as ValueList ?? this._list)[this._index];

		/// <inheritdoc/>
		public override void ResetValue(object component) { }

		/// <inheritdoc/>
		public override void SetValue(object component, object value) => (component as ValueList ?? this._list)[this._index] = value;

		/// <inheritdoc/>
		public override bool ShouldSerializeValue(object component) => true;
	}
}
