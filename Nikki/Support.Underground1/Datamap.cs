using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Interface;
using Nikki.Support.Underground1.Class;
using Nikki.Support.Underground1.Framework;
using System;
using System.IO;



namespace Nikki.Support.Underground1
{
	/// <summary>
	/// <see cref="Datamap"/> is an extension of <see cref="FileBase"/> for Carbon support.
	/// </summary>
	public class Datamap : FileBase
	{
		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		public override GameINT GameINT => GameINT.Underground1;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		public override string GameSTR => this.GameINT.ToString();

		/// <summary>
		/// Initializes new instance of <see cref="Datamap"/>.
		/// </summary>
		public Datamap() : base()
		{
			this.AddExperimental(new AcidEffectManager(this), BinBlockID.AcidEffects);
			this.AddExperimental(new AcidEmitterManager(this), BinBlockID.AcidEmitters);
			this.Managers.Add(new CarTypeInfoManager(this));
			this.Managers.Add(new DBModelPartManager(this));
			this.AddExperimental(new FEngFontManager(this), BinBlockID.FEngFont);
			this.Managers.Add(new FNGroupManager(this));
			this.Managers.Add(new GCareerRaceManager(this));
			this.Managers.Add(new MaterialManager(this));
			this.Managers.Add(new PresetRideManager(this));
			this.Managers.Add(new STRBlockManager(this));
			this.Managers.Add(new SunInfoManager(this));
			this.Managers.Add(new TPKBlockManager(this));
			this.Managers.Add(new TrackManager(this));
			this.AddExperimental(new SolidBlockManager(this), BinBlockID.GeometryPack);
			this.AddExperimental(new CollisionVolumeManager(this), BinBlockID.CollisionVolumes);
			this.AddExperimental(new MagazineManager(this));
			this.AddExperimental(new DifficultyInfoManager(this));
			this.AddExperimental(new StyleRewardManager(this));
			this.AddExperimental(new PerfUpgradeLevelManager(this));
			this.AddExperimental(new PerfUpgradePackageManager(this));
			this.AddExperimental(new StyleMomentManager(this));
			this.AddExperimental(new SmokeableManager(this));
			this.AddExperimental(new WideDecalManager(this));
			this.AddExperimental(new CameraShakeManager(this));
			this.AddExperimental(new SubtitleManager(this));
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="AcidEffect"/>.
		/// </summary>
		public AcidEffectManager AcidEffects
		{
			get
			{
				var manager = this.GetManager(typeof(AcidEffectManager));
				return manager == null ? null : manager as AcidEffectManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="AcidEmitter"/>.
		/// </summary>
		public AcidEmitterManager AcidEmitters
		{
			get
			{
				var manager = this.GetManager(typeof(AcidEmitterManager));
				return manager == null ? null : manager as AcidEmitterManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="CarTypeInfo"/>.
		/// </summary>
		public CarTypeInfoManager CarTypeInfos
		{
			get
			{
				var manager = this.GetManager(typeof(CarTypeInfoManager));
				return manager == null ? null : manager as CarTypeInfoManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="DBModelPart"/>.
		/// </summary>
		public DBModelPartManager DBModelParts
		{
			get
			{
				var manager = this.GetManager(typeof(DBModelPartManager));
				return manager == null ? null : manager as DBModelPartManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="FEngFont"/> (fonts).
		/// </summary>
		public FEngFontManager FEngFonts
		{
			get
			{
				var manager = this.GetManager(typeof(FEngFontManager));
				return manager == null ? null : manager as FEngFontManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="FNGroup"/>.
		/// </summary>
		public FNGroupManager FNGroups
		{
			get
			{
				var manager = this.GetManager(typeof(FNGroupManager));
				return manager == null ? null : manager as FNGroupManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="GCareerRace"/>.
		/// </summary>
		public GCareerRaceManager GCareerRaces
		{
			get
			{
				var manager = this.GetManager(typeof(GCareerRaceManager));
				return manager == null ? null : manager as GCareerRaceManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="Material"/>.
		/// </summary>
		public MaterialManager Materials
		{
			get
			{
				var manager = this.GetManager(typeof(MaterialManager));
				return manager == null ? null : manager as MaterialManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="PresetRide"/>.
		/// </summary>
		public PresetRideManager PresetRides
		{
			get
			{
				var manager = this.GetManager(typeof(PresetRideManager));
				return manager == null ? null : manager as PresetRideManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="STRBlock"/>.
		/// </summary>
		public STRBlockManager STRBlocks
		{
			get
			{
				var manager = this.GetManager(typeof(STRBlockManager));
				return manager == null ? null : manager as STRBlockManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="SunInfo"/>.
		/// </summary>
		public SunInfoManager SunInfos
		{
			get
			{
				var manager = this.GetManager(typeof(SunInfoManager));
				return manager == null ? null : manager as SunInfoManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="TPKBlock"/>.
		/// </summary>
		public TPKBlockManager TPKBlocks
		{
			get
			{
				var manager = this.GetManager(typeof(TPKBlockManager));
				return manager == null ? null : manager as TPKBlockManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="Track"/>.
		/// </summary>
		public TrackManager Tracks
		{
			get
			{
				var manager = this.GetManager(typeof(TrackManager));
				return manager == null ? null : manager as TrackManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="SolidBlock"/> (solid lists, read only).
		/// </summary>
		public SolidBlockManager SolidBlocks
		{
			get
			{
				var manager = this.GetManager(typeof(SolidBlockManager));
				return manager == null ? null : manager as SolidBlockManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="CollisionVolume"/> (collision volumes, CV).
		/// </summary>
		public CollisionVolumeManager CollisionVolumes
		{
			get
			{
				var manager = this.GetManager(typeof(CollisionVolumeManager));
				return manager == null ? null : manager as CollisionVolumeManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="MagazineDatabase"/> (magazine covers).
		/// </summary>
		public MagazineManager Magazines
		{
			get
			{
				var manager = this.GetManager(typeof(MagazineManager));
				return manager == null ? null : manager as MagazineManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="DifficultyInfo"/> (difficulty info).
		/// </summary>
		public DifficultyInfoManager DifficultyInfos
		{
			get
			{
				var manager = this.GetManager(typeof(DifficultyInfoManager));
				return manager == null ? null : manager as DifficultyInfoManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="StyleReward"/> (style rewards).
		/// </summary>
		public StyleRewardManager StyleRewards
		{
			get
			{
				var manager = this.GetManager(typeof(StyleRewardManager));
				return manager == null ? null : manager as StyleRewardManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="PerfUpgradeLevel"/> (brand package counts of the performance upgrades).
		/// </summary>
		public PerfUpgradeLevelManager PerfUpgradeLevels
		{
			get
			{
				var manager = this.GetManager(typeof(PerfUpgradeLevelManager));
				return manager == null ? null : manager as PerfUpgradeLevelManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="PerfUpgradePackage"/> (brand packages of the performance upgrades).
		/// </summary>
		public PerfUpgradePackageManager PerfUpgradePackages
		{
			get
			{
				var manager = this.GetManager(typeof(PerfUpgradePackageManager));
				return manager == null ? null : manager as PerfUpgradePackageManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="StyleMoment"/> (style moments).
		/// </summary>
		public StyleMomentManager StyleMoments
		{
			get
			{
				var manager = this.GetManager(typeof(StyleMomentManager));
				return manager == null ? null : manager as StyleMomentManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="Smokeable"/> (smokeables).
		/// </summary>
		public SmokeableManager Smokeables
		{
			get
			{
				var manager = this.GetManager(typeof(SmokeableManager));
				return manager == null ? null : manager as SmokeableManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="CameraShake"/> (camera shakes).
		/// </summary>
		public CameraShakeManager CameraShakes
		{
			get
			{
				var manager = this.GetManager(typeof(CameraShakeManager));
				return manager == null ? null : manager as CameraShakeManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="Subtitle"/>.
		/// </summary>
		public SubtitleManager Subtitles
		{
			get
			{
				var manager = this.GetManager(typeof(SubtitleManager));
				return manager == null ? null : manager as SubtitleManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="WideDecal"/> (widebody decal slots).
		/// </summary>
		public WideDecalManager WideDecals
		{
			get
			{
				var manager = this.GetManager(typeof(WideDecalManager));
				return manager == null ? null : manager as WideDecalManager;
			}
		}

		/// <summary>
		/// Loads all data in the database using options passed.
		/// </summary>
		/// <param name="options"><see cref="Options"/> that are used to load data.</param>
		public override void Load(Options options)
		{
			this.ReadFormat(options);
			using var loader = new DatabaseLoader(options, this);
			loader.Invoke();
		}

		/// <summary>
		/// Saves all data in the database using options passed.
		/// </summary>
		/// <param name="options"><see cref="Options"/> that are used to save data.</param>
		public override string Save(Options options)
		{
			using var saver = new DatabaseSaver(options, this);
			saver.Invoke();
            return this.WriteFormat(options, null);
        }

		/// <summary>
		/// Exports collection by writing its data to a <see cref="BinaryWriter"/> provided.
		/// </summary>
		/// <param name="manager">Name of <see cref="IManager"/> to which collection belongs to.</param>
		/// <param name="cname">CollectionName of collection to export.</param>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		/// <param name="serialized">True if collection should be serialized; false if plainly 
		/// exported.</param>
		public override void Export(string manager, string cname, BinaryWriter bw, bool serialized = true)
		{
			var root = this.GetManager(manager);

			if (manager == null)
			{

				throw new Exception($"Cannot find manager named {manager}");

			}

			root.Export(cname, bw, serialized);
		}

		/// <summary>
		/// Imports collection by reading its data from a <see cref="BinaryReader"/> provided.
		/// </summary>
		/// <param name="type"><see cref="SerializeType"/> type of importing collection.</param>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public override void Import(SerializeType type, BinaryReader br)
		{
			var position = br.BaseStream.Position;
			var header = new SerializationHeader();
			header.Read(br);

			if (header.ID != BinBlockID.Nikki)
			{

				throw new Exception($"Missing serialized header in the imported collection");

			}

			if (header.Game != this.GameINT)
			{

				throw new Exception($"Stated game inside collection is {header.Game}, while should be {this.GameINT}");

			}

			var manager = this.GetManager(header.Name);

			if (manager == null)
			{

				throw new Exception($"Cannot find manager named {header.Name}");

			}

			br.BaseStream.Position = position;
			manager.Import(type, br);
		}

		/// <summary>
		/// Imports collection by reading its data from a <see cref="BinaryReader"/> provided.
		/// </summary>
		/// <param name="type"><see cref="SerializeType"/> type of importing collection.</param>
		/// <param name="manager">Name of <see cref="IManager"/> to invoke for import.</param>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public override void Import(SerializeType type, string manager, BinaryReader br)
		{
			var root = this.GetManager(manager);

			if (manager == null)
			{

				throw new Exception($"Cannot find manager named {manager}");

			}

			root.Import(type, br);
		}

		/// <summary>
		/// Gets information about <see cref="Datamap"/> database.
		/// </summary>
		/// <returns>Info about this database as a string value.</returns>
		public override string GetDatabaseInfo() => throw new NotImplementedException();
	}
}
