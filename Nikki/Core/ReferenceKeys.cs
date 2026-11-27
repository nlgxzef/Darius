using System.Collections.Generic;
using System.Runtime.CompilerServices;



namespace Nikki.Core
{
	/// <summary>
	/// Compares objects by reference, for tables that map each object to its own value. Two different objects never
	/// share an entry, whatever their hash codes are.
	/// </summary>
	/// <typeparam name="T">Type of the keys.</typeparam>
	internal sealed class ReferenceKeys<T> : IEqualityComparer<T> where T : class
	{
		public static readonly ReferenceKeys<T> Instance = new ReferenceKeys<T>();

		public bool Equals(T x, T y) => ReferenceEquals(x, y);

		public int GetHashCode(T obj) => RuntimeHelpers.GetHashCode(obj);
	}
}
