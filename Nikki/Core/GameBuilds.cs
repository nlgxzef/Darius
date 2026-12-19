using System;
using System.Collections.Generic;
using System.Linq;



namespace Nikki.Core
{
	/// <summary>
	/// Builds of each game that Nikki knows. A build is a release of a game whose data layout differs from the
	/// others (such as GlobalVR's NFS Carbon arcade release, or a build of NFS World).
	/// </summary>
	public static class GameBuilds
	{
		/// <summary>
		/// Name of the build of every PC game that has only one, and of NFS Carbon's default build.
		/// </summary>
		public const string PC = "PC";

		/// <summary>
		/// Name of the only build of NFS Hot Pursuit 2, whose data is the PlayStation 2 version's.
		/// </summary>
		public const string PS2 = "PS2";

		/// <summary>
		/// Builds of a game, default first.
		/// </summary>
		/// <param name="game">Game.</param>
		/// <returns>Names of the builds.</returns>
		public static IReadOnlyList<string> Of(GameINT game)
		{
			return game switch
			{
				GameINT.World => Nikki.Support.World.WorldBuild.Known.Select(b => b.Name).ToArray(),
				GameINT.Carbon => Nikki.Support.Carbon.CarbonBuild.Known.Select(b => b.Name).ToArray(),
				GameINT.HotPursuit2 => new[] { PS2 },
				_ => new[] { PC },
			};
		}

		/// <summary>
		/// The default build of a game: PC for most games, PS2 for NFS Hot Pursuit 2.
		/// </summary>
		/// <param name="game">Game.</param>
		/// <returns>Name of the build.</returns>
		public static string Default(GameINT game) => Of(game)[0];

		/// <summary>
		/// True if a game has more than one build.
		/// </summary>
		/// <param name="game">Game.</param>
		/// <returns>True if the game has builds to choose from; false otherwise.</returns>
		public static bool HasBuilds(GameINT game) => Of(game).Count > 1 || game == GameINT.World;

		/// <summary>
		/// The name a game gives one of its builds, matched ignoring case.
		/// </summary>
		/// <param name="game">Game.</param>
		/// <param name="build">Name of the build.</param>
		/// <returns>Name of the build as the game lists it; null if the game has no such build.</returns>
		public static string Find(GameINT game, string build)
		{
			return Of(game).FirstOrDefault(b => String.Equals(b, build?.Trim(), StringComparison.OrdinalIgnoreCase));
		}
	}
}
