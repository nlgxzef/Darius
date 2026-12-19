namespace Nikki.Core
{
	/// <summary>
	/// Warnings given while saving.
	/// </summary>
	internal static class SaveWarnings
	{
		/// <summary>
		/// Most bytes the attribute tables of car parts can take: parts refer to them with a WORD, counted in WORDs.
		/// </summary>
		public const int MaxAttributeTablesSize = 65535 * 2;

		/// <summary>
		/// Checks the size of the attribute tables of car parts. They still get saved when too big, and offsets that
		/// don't fit a WORD keep their lower 16 bits.
		/// </summary>
		/// <param name="words">Size of all tables in WORDs, without the padding after them.</param>
		/// <returns>Warning, or null if they fit.</returns>
		public static string AttributeTables(int words)
		{
			var size = (long)words * 2;

			if (size <= MaxAttributeTablesSize) return null;

			return $"DBModelParts: There are too many unique attribute tables ({size} bytes, the limit is {MaxAttributeTablesSize} bytes). " +
				"Some parts may get saved incorrectly.";
		}

		/// <summary>
		/// Joins two warnings into one.
		/// </summary>
		/// <param name="first">First warning, or null.</param>
		/// <param name="second">Second warning, or null.</param>
		/// <returns>Both warnings on separate lines, the one that is not null, or null.</returns>
		public static string Combine(string first, string second)
		{
			if (first == null) return second;
			if (second == null) return first;
			return first + System.Environment.NewLine + second;
		}
	}
}
