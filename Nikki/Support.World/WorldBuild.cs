using System;
using System.Collections.Generic;
using System.Linq;



namespace Nikki.Support.World
{
	/// <summary>
	/// A build of NFS World and the values that change from build to build.
	/// </summary>
	public sealed class WorldBuild
	{
		/// <summary>
		/// Name of the build, as nfsw.exe reports it (such as 1613).
		/// </summary>
		public string Name { get; }

		/// <summary>
		/// Multiplier that makes a preset car's vehicle key from its physics profile hash:
		/// VehicleKey = ~PhysicsProfileHash * PresetKeyMultiplier.
		/// </summary>
		public uint PresetKeyMultiplier { get; }

		/// <summary>
		/// Inverse of <see cref="PresetKeyMultiplier"/>: PhysicsProfileHash = ~(VehicleKey * PresetKeyInverse).
		/// </summary>
		public uint PresetKeyInverse { get; }

		/// <summary>
		/// Value of the preset car field that follows the vehicle key.
		/// </summary>
		public uint PresetField { get; }

		private WorldBuild(string name, uint multiplier, uint inverse, uint field)
		{
			this.Name = name;
			this.PresetKeyMultiplier = multiplier;
			this.PresetKeyInverse = inverse;
			this.PresetField = field;
		}

		/// <summary>
		/// Builds of NFS World that Nikki knows.
		/// </summary>
		public static IReadOnlyList<WorldBuild> Known { get; } = new[]
		{
			new WorldBuild("1613", 0x57A5DEEB, 0xCF96D9C3, 0xA85A2115),
		};

		/// <summary>
		/// Finds a build by its name.
		/// </summary>
		/// <param name="name">Name of the build.</param>
		/// <returns>The build.</returns>
		/// <exception cref="ArgumentException">Nikki does not know the build.</exception>
		public static WorldBuild Find(string name)
		{
			var build = Known.FirstOrDefault(b => String.Equals(b.Name, name?.Trim(), StringComparison.OrdinalIgnoreCase));

			if (build == null)
			{

				var known = String.Join(", ", Known.Select(b => b.Name));
				throw new ArgumentException($"NFS World build \"{name}\" is not supported; supported builds: {known}.", nameof(name));

			}

			return build;
		}

		/// <inheritdoc/>
		public override string ToString() => this.Name;
	}
}
