using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Interface;
using Nikki.Support.Carbon.Class;
using Nikki.Support.Carbon.Framework;
using System;
using System.IO;



namespace Nikki.Support.Carbon
{
	/// <summary>
	/// <see cref="Datamap"/> is an extension of <see cref="FileBase"/> for Carbon support.
	/// </summary>
	public class Datamap : FileBase
	{
		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		public override GameINT GameINT => GameINT.Carbon;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		public override string GameSTR => this.GameINT.ToString();

		/// <summary>
		/// Build of NFS Carbon this database is for.
		/// </summary>
		public CarbonBuild Build { get; }

		/// <summary>
		/// Initializes new instance of <see cref="Datamap"/> for the PC build.
		/// </summary>
		public Datamap() : this(CarbonBuild.PC) { }

		/// <summary>
		/// Initializes new instance of <see cref="Datamap"/> for a build of NFS Carbon.
		/// </summary>
		/// <param name="build">Name of the build (PC or Arcade); null or empty means PC.</param>
		public Datamap(string build) : this(CarbonBuild.Find(build)) { }

		/// <summary>
		/// Initializes new instance of <see cref="Datamap"/> for a build of NFS Carbon.
		/// </summary>
		/// <param name="build">The build.</param>
		public Datamap(CarbonBuild build) : base()
		{
			this.Build = build ?? CarbonBuild.PC;

			this.Managers.Add(new CarTypeInfoManager(this));
			this.Managers.Add(new CollisionManager(this));
			this.Managers.Add(new DBModelPartManager(this));
			this.AddExperimental(new FEngFontManager(this), BinBlockID.FEngFont);
			this.Managers.Add(new FNGroupManager(this));
			this.Managers.Add(new MaterialManager(this));
			this.Managers.Add(new PresetRideManager(this));
			this.Managers.Add(new PresetSkinManager(this));
			this.Managers.Add(new SlotOverrideManager(this));
			this.Managers.Add(new SlotTypeManager(this));
			this.Managers.Add(new STRBlockManager(this));
			this.Managers.Add(new SunInfoManager(this));
			this.Managers.Add(new AnimDirectoryManager(this));
			this.AddExperimental(new IceSceneManager(this), BinBlockID.IceCameraPart0, BinBlockID.IceCameraPart1, BinBlockID.IceCameraPart2, BinBlockID.IceCameraPart3, BinBlockID.IceCameraPart4, BinBlockID.IceSettings);
			this.Managers.Add(new TPKBlockManager(this));
			this.Managers.Add(new TrackManager(this));
			this.Managers.Add(new VectorVinylManager(this));
			this.Managers.Add(new CarAlignmentManager(this));
			this.Managers.Add(new VinylAlignmentManager(this));
			this.AddExperimental(new EventSequenceManager(this), BinBlockID.EventSequence);
			this.AddExperimental(new VolumeMapManager(this), BinBlockID.DDSTexture);
			this.AddExperimental(new SoundStichManager(this), BinBlockID.SoundStichs);
			this.AddExperimental(new PcaWeightsManager(this), BinBlockID.PCAWater0);
			this.AddExperimental(new QuickSplineManager(this), BinBlockID.QuickSpline);
			this.AddExperimental(new CubeMapManager(this), BinBlockID.ColorCube);
			this.AddExperimental(new SolidBlockManager(this), BinBlockID.GeometryPack);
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
		/// <see cref="Manager{T}"/> that manages <see cref="Collision"/>.
		/// </summary>
		public CollisionManager Collisions
		{
			get
			{
				var manager = this.GetManager(typeof(CollisionManager));
				return manager == null ? null : manager as CollisionManager;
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
		/// <see cref="Manager{T}"/> that manages <see cref="PresetSkin"/>.
		/// </summary>
		public PresetSkinManager PresetSkins
		{
			get
			{
				var manager = this.GetManager(typeof(PresetSkinManager));
				return manager == null ? null : manager as PresetSkinManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="SlotOverride"/>.
		/// </summary>
		public SlotOverrideManager SlotOverrides
		{
			get
			{
				var manager = this.GetManager(typeof(SlotOverrideManager));
				return manager == null ? null : manager as SlotOverrideManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="SlotType"/>.
		/// </summary>
		public SlotTypeManager SlotTypes
		{
			get
			{
				var manager = this.GetManager(typeof(SlotTypeManager));
				return manager == null ? null : manager as SlotTypeManager;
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
		/// <see cref="Manager{T}"/> that manages <see cref="IceScene"/>.
		/// </summary>
		public IceSceneManager IceScenes
		{
			get
			{
				var manager = this.GetManager(typeof(IceSceneManager));
				return manager == null ? null : manager as IceSceneManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="AnimDirectory"/>.
		/// </summary>
		public AnimDirectoryManager AnimDirectories
		{
			get
			{
				var manager = this.GetManager(typeof(AnimDirectoryManager));
				return manager == null ? null : manager as AnimDirectoryManager;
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
		/// <see cref="Manager{T}"/> that manages <see cref="VectorVinyl"/>.
		/// </summary>
		public VectorVinylManager VectorVinyls
		{
			get
			{
				var manager = this.GetManager(typeof(VectorVinylManager));
				return manager == null ? null : manager as VectorVinylManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="CarAlignment"/> (cars of CarAlignmentDB).
		/// </summary>
		public CarAlignmentManager CarAlignments
		{
			get
			{
				var manager = this.GetManager(typeof(CarAlignmentManager));
				return manager == null ? null : manager as CarAlignmentManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="VinylAlignment"/> (vinyls of CarAlignmentDB).
		/// </summary>
		public VinylAlignmentManager VinylAlignments
		{
			get
			{
				var manager = this.GetManager(typeof(VinylAlignmentManager));
				return manager == null ? null : manager as VinylAlignmentManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="EventSequence"/> (CARP event sequences).
		/// </summary>
		public EventSequenceManager EventSequence
		{
			get
			{
				var manager = this.GetManager(typeof(EventSequenceManager));
				return manager == null ? null : manager as EventSequenceManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="VolumeMap"/> (the volume texture VOLUMEMAP_TEXTURE).
		/// </summary>
		public VolumeMapManager VolumeMaps
		{
			get
			{
				var manager = this.GetManager(typeof(VolumeMapManager));
				return manager == null ? null : manager as VolumeMapManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="Class.SoundStich"/> (sounds made of samples of the sound banks).
		/// </summary>
		public SoundStichManager SoundStichs
		{
			get
			{
				var manager = this.GetManager(typeof(SoundStichManager));
				return manager == null ? null : manager as SoundStichManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="Class.PcaWeights"/> (weights of textures animated by principal components).
		/// </summary>
		public PcaWeightsManager PcaWeights
		{
			get
			{
				var manager = this.GetManager(typeof(PcaWeightsManager));
				return manager == null ? null : manager as PcaWeightsManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="QuickSpline"/> (splines the garage's light streaks follow).
		/// </summary>
		public QuickSplineManager QuickSplines
		{
			get
			{
				var manager = this.GetManager(typeof(QuickSplineManager));
				return manager == null ? null : manager as QuickSplineManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="CubeMap"/> (the reflection cube maps of car glass).
		/// </summary>
		public CubeMapManager CubeMaps
		{
			get
			{
				var manager = this.GetManager(typeof(CubeMapManager));
				return manager == null ? null : manager as CubeMapManager;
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
			return this.WriteFormat(options, saver.Invoke());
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
