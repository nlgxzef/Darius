using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Nikki.Reflection.Enum.PartID;
using Nikki.Reflection.Enum.SlotID;



namespace Nikki.Support.Carbon
{
	/// <summary>
	/// A build of NFS Carbon and the data layouts that change from build to build.
	/// </summary>
	public sealed class CarbonBuild
	{
		/// <summary>
		/// Name of the build: PC, or Arcade for GlobalVR's arcade release (CarbonRelease.exe).
		/// </summary>
		public string Name { get; }

		/// <summary>
		/// True if the build stores a mirror flag after the vinyl hash of every preset ride vinyl layer and preset skin.
		/// </summary>
		public bool HasVinylMirror { get; }

		/// <summary>
		/// Size of a preset ride (BCHUNK_FE_CAR_PRESETS entry): 0x600 on PC, 0x650 on Arcade.
		/// </summary>
		public int PresetRideSize => this.HasVinylMirror ? 0x650 : 0x600;

		/// <summary>
		/// Size of a preset skin (BCHUNK_FE_SKIN_PRESETS entry): 0x68 on PC, 0x6C on Arcade.
		/// </summary>
		public int PresetSkinSize => this.HasVinylMirror ? 0x6C : 0x68;

		/// <summary>
		/// Slot and part names that differ from the PC names, by ID (CarSlotIDNames and CarPartIDNames of the build).
		/// </summary>
		private readonly Dictionary<int, string> _names;

		private CarbonBuild(string name, bool mirror, Dictionary<int, string> names)
		{
			this.Name = name;
			this.HasVinylMirror = mirror;
			this._names = names ?? new Dictionary<int, string>();
		}

		/// <summary>
		/// The PC build, the default one, whose layout exports keep unless another build is chosen.
		/// </summary>
		public static CarbonBuild PC { get; } = new CarbonBuild("PC", false, null);

		/// <summary>
		/// GlobalVR's arcade build: vinyl mirror flags, and slot/part 0x47 named PLAYER_BEACON instead of ATTACHMENT15.
		/// </summary>
		public static CarbonBuild Arcade { get; } = new CarbonBuild("Arcade", true, new Dictionary<int, string>()
		{
			{ (int)SlotCarbon.ATTACHMENT15, "PLAYER_BEACON" },
		});

		/// <summary>
		/// Builds of NFS Carbon that Nikki knows; the first one is the default.
		/// </summary>
		public static IReadOnlyList<CarbonBuild> Known { get; } = new[] { PC, Arcade };

		/// <summary>
		/// Finds a build by its name. Null, empty or whitespace names give the PC build.
		/// </summary>
		/// <param name="name">Name of the build.</param>
		/// <returns>The build.</returns>
		/// <exception cref="ArgumentException">Nikki does not know the build.</exception>
		public static CarbonBuild Find(string name)
		{
			if (String.IsNullOrWhiteSpace(name)) return PC;

			var build = Known.FirstOrDefault(b => String.Equals(b.Name, name.Trim(), StringComparison.OrdinalIgnoreCase));

			if (build == null)
			{

				var known = String.Join(", ", Known.Select(b => b.Name));
				throw new ArgumentException($"NFS Carbon build \"{name}\" is not supported; supported builds: {known}.", nameof(name));

			}

			return build;
		}

		/// <summary>
		/// Name of a car slot (and car part ID) in this build.
		/// </summary>
		/// <param name="id">Slot ID.</param>
		/// <returns>Name the build gives the slot.</returns>
		public string SlotName(SlotCarbon id)
		{
			return this._names.TryGetValue((int)id, out var name) ? name : id.ToString();
		}

		/// <summary>
		/// Parses the name of a car slot. Takes the PC name and the name of any known build, so names from another
		/// build's exports or scripts resolve to the same slot.
		/// </summary>
		/// <param name="name">Name of the slot.</param>
		/// <param name="id">Slot ID.</param>
		/// <returns>True if the name is a slot name; false otherwise.</returns>
		public static bool TryParseSlot(string name, out SlotCarbon id)
		{
			if (Enum.TryParse(name, out id) && Enum.IsDefined(typeof(SlotCarbon), id)) return true;

			foreach (var build in Known)
			{

				foreach (var pair in build._names)
				{

					if (pair.Value == name) { id = (SlotCarbon)pair.Key; return true; }

				}

			}

			id = SlotCarbon.INVALID;
			return false;
		}

		/// <summary>
		/// Name of a car part ID in this build. The part ID names are the slot names up to 0x47; the builds that
		/// rename one rename it in both tables.
		/// </summary>
		/// <param name="id">Part ID.</param>
		/// <returns>Name the build gives the part ID.</returns>
		public string PartName(PartCarbon id)
		{
			return this._names.TryGetValue((int)id, out var name) ? name : id.ToString();
		}

		/// <summary>
		/// Parses the name of a car part ID. Takes the PC name and the name of any known build.
		/// </summary>
		/// <param name="name">Name of the part ID.</param>
		/// <param name="id">Part ID.</param>
		/// <returns>True if the name is a part ID name; false otherwise.</returns>
		public static bool TryParsePart(string name, out PartCarbon id)
		{
			if (Enum.TryParse(name, out id) && Enum.IsDefined(typeof(PartCarbon), id)) return true;

			foreach (var build in Known)
			{

				foreach (var pair in build._names)
				{

					if (pair.Value == name) { id = (PartCarbon)pair.Key; return true; }

				}

			}

			id = PartCarbon.INVALID;
			return false;
		}

		/// <summary>
		/// Parses the name of a car slot, as <see cref="TryParseSlot(string, out SlotCarbon)"/> does.
		/// </summary>
		/// <param name="name">Name of the slot.</param>
		/// <returns>Slot ID.</returns>
		/// <exception cref="ArgumentException">The name is not a slot name.</exception>
		public static SlotCarbon ParseSlot(string name)
		{
			if (TryParseSlot(name, out var id)) return id;
			throw new ArgumentException($"{name} is not a car slot name.", nameof(name));
		}

		/// <summary>
		/// Renames a slot name to the name this build gives the same slot.
		/// </summary>
		/// <param name="name">Name of the slot in any build.</param>
		/// <returns>Name in this build, or the name unchanged if it is not a slot name.</returns>
		public string ToBuildSlotName(string name)
		{
			if (name is null) return null;
			return TryParseSlot(name, out var id) ? this.SlotName(id) : name;
		}

		/// <summary>
		/// Renames the slot in a slot override CollectionName (CARNAME_PART_SLOTTYPE) to the name this build
		/// gives the same slot.
		/// </summary>
		/// <param name="cname">CollectionName of the slot override.</param>
		/// <returns>CollectionName in this build, or <paramref name="cname"/> unchanged if it has no slot name.</returns>
		public string ToBuildOverrideName(string cname)
		{
			if (cname is null) return null;

			var keys = cname.Split("_PART_", 2, StringSplitOptions.None);
			return keys.Length == 2 ? keys[0] + "_PART_" + this.ToBuildSlotName(keys[1]) : cname;
		}

		/// <summary>
		/// Finds which build a plain (not serialized) preset export is for, from the size of its data.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> at the start of the data.</param>
		/// <param name="skin">True for a preset skin, false for a preset ride.</param>
		/// <param name="fallback">Build to use if the size matches no build.</param>
		/// <returns>The build whose entry size is the size of the data left in the stream.</returns>
		internal static CarbonBuild FromPlainSize(BinaryReader br, bool skin, CarbonBuild fallback)
		{
			var left = br.BaseStream.Length - br.BaseStream.Position;

			foreach (var build in Known)
			{

				if (left == (skin ? build.PresetSkinSize : build.PresetRideSize)) return build;

			}

			return fallback;
		}

		/// <summary>
		/// Build of a database: its own if it is a Carbon database, PC otherwise.
		/// </summary>
		/// <param name="db">Database.</param>
		/// <returns>The build.</returns>
		internal static CarbonBuild Of(Nikki.Reflection.Abstract.FileBase db) => (db as Datamap)?.Build ?? PC;

		/// <inheritdoc/>
		public override string ToString() => this.Name;
	}
}
