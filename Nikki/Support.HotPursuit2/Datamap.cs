using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Interface;
using Nikki.Support.HotPursuit2.Class;
using Nikki.Support.HotPursuit2.Framework;
using Nikki.Support.Shared.Framework;
using System;
using System.IO;



namespace Nikki.Support.HotPursuit2
{
	/// <summary>
	/// <see cref="Datamap"/> is an extension of <see cref="FileBase"/> for Hot Pursuit 2 support: the data of the
	/// PlayStation 2 version by EA Black Box. Its files are little-endian like the PC games, so they are read and
	/// written the same way; the layouts of the records are the PS2 version's own.
	/// </summary>
	public class Datamap : FileBase
	{
		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		public override GameINT GameINT => GameINT.HotPursuit2;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		public override string GameSTR => this.GameINT.ToString();

		/// <summary>
		/// Initializes new instance of <see cref="Datamap"/>.
		/// </summary>
		public Datamap() : base()
		{
			this.Managers.Add(new CarTypeInfoManager(this));
			this.Managers.Add(new CarSkinManager(this));
			this.Managers.Add(new TrackManager(this));
			this.Managers.Add(new DifficultyInfoManager(this));
			this.Managers.Add(new SmokeableManager(this));
			this.Managers.Add(new LightMaterialManager(this));
			this.Managers.Add(new TPKBlockManager(this));
			this.Managers.Add(new AcidEffectManager(this));
			this.Managers.Add(new AcidEmitterManager(this));
			this.Managers.Add(new SolidBlockManager(this));
			this.Managers.Add(new CollisionVolumeManager(this));
			this.Managers.Add(new CameraShakeManager(this));
			this.Managers.Add(new AnimationManager(this));
			this.Managers.Add(new CareerTreeManager(this));
			this.Managers.Add(new HighlightCameraManager(this));
			this.Managers.Add(new FlybyCameraManager(this));
			this.Managers.Add(new PreRaceCameraManager(this));
			this.Managers.Add(new PostRaceCameraManager(this));
			this.Managers.Add(new NisCameraManager(this));
			this.Managers.Add(new FlailerGroupManager(this));
			this.Managers.Add(new FontInfoManager(this));
			this.Managers.Add(new STRBlockManager(this));

			this.ChunkOwners = new ChunkOwner[]
			{
				new ChunkOwner(BinBlockID.AcidEffects, this.AcidEffects.Disassemble, this.AcidEffects.Assemble, true),
				new ChunkOwner(BinBlockID.AcidEmitters, this.AcidEmitters.Disassemble, this.AcidEmitters.Assemble, true),
				new ChunkOwner(SolidBlockManager.ListID, this.SolidBlocks.Disassemble, this.SolidBlocks.Assemble, false),
				new ChunkOwner((BinBlockID)CollisionVolume.MainID, this.CollisionVolumes.Disassemble, this.CollisionVolumes.Assemble, false),
				new ChunkOwner(this.Smokeables.ChunkID, ((ITableChunk)this.Smokeables).Read, ((ITableChunk)this.Smokeables).Write, false),
				new ChunkOwner(this.Animations.ChunkID, this.Animations.Disassemble, this.Animations.Assemble, true),
				new ChunkOwner(this.CareerTrees.ChunkID, this.CareerTrees.Disassemble, this.CareerTrees.Assemble, true),
				new ChunkOwner(this.HighlightCameras.ChunkID, this.HighlightCameras.Disassemble, this.HighlightCameras.Assemble, false),
				new ChunkOwner(this.FlybyCameras.ChunkID, this.FlybyCameras.Disassemble, this.FlybyCameras.Assemble, false),
				new ChunkOwner(this.PreRaceCameras.ChunkID, this.PreRaceCameras.Disassemble, this.PreRaceCameras.Assemble, false),
				new ChunkOwner(this.PostRaceCameras.ChunkID, this.PostRaceCameras.Disassemble, this.PostRaceCameras.Assemble, false),
				new ChunkOwner(this.NisCameras.ChunkID, this.NisCameras.Disassemble, this.NisCameras.Assemble, false),
				new ChunkOwner(this.FlailerGroups.ChunkID, this.FlailerGroups.Disassemble, this.FlailerGroups.Assemble, false),
				new ChunkOwner(this.STRBlocks.ChunkID, this.STRBlocks.Disassemble, this.STRBlocks.Assemble, false),
			};
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="CarTypeInfo"/> (car types).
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
		/// <see cref="Manager{T}"/> that manages <see cref="CarSkin"/> (car skins).
		/// </summary>
		public CarSkinManager CarSkins
		{
			get
			{
				var manager = this.GetManager(typeof(CarSkinManager));
				return manager == null ? null : manager as CarSkinManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="FontInfo"/> (fonts).
		/// </summary>
		public FontInfoManager FontInfos
		{
			get
			{
				var manager = this.GetManager(typeof(FontInfoManager));
				return manager == null ? null : manager as FontInfoManager;
			}
		}

		/// <summary>
		/// <see cref="Manager{T}"/> that manages <see cref="Track"/> (tracks).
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
		/// Managers of NFS Underground's kind, which read and write the chunks of one ID.
		/// </summary>
		internal ChunkOwner[] ChunkOwners { get; }

		/// <summary>
		/// <see cref="AcidEffectManager"/> of this <see cref="Datamap"/>.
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
		/// <see cref="AcidEmitterManager"/> of this <see cref="Datamap"/>.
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
		/// <see cref="SmokeableManager"/> of this <see cref="Datamap"/>.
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
		/// <see cref="SolidBlockManager"/> of this <see cref="Datamap"/>.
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
		/// <see cref="CollisionVolumeManager"/> of this <see cref="Datamap"/>.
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
		/// <see cref="LightMaterialManager"/> of this <see cref="Datamap"/>.
		/// </summary>
		public LightMaterialManager LightMaterials
		{
			get
			{
				var manager = this.GetManager(typeof(LightMaterialManager));
				return manager == null ? null : manager as LightMaterialManager;
			}
		}

		/// <summary>
		/// <see cref="CameraShakeManager"/> of this <see cref="Datamap"/>.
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
		/// <see cref="AnimationManager"/> of this <see cref="Datamap"/>.
		/// </summary>
		public AnimationManager Animations
		{
			get
			{
				var manager = this.GetManager(typeof(AnimationManager));
				return manager == null ? null : manager as AnimationManager;
			}
		}

		/// <summary>
		/// <see cref="CareerTreeManager"/> of this <see cref="Datamap"/>.
		/// </summary>
		public CareerTreeManager CareerTrees
		{
			get
			{
				var manager = this.GetManager(typeof(CareerTreeManager));
				return manager == null ? null : manager as CareerTreeManager;
			}
		}

		/// <summary>
		/// <see cref="HighlightCameraManager"/> of this <see cref="Datamap"/>.
		/// </summary>
		public HighlightCameraManager HighlightCameras
		{
			get
			{
				var manager = this.GetManager(typeof(HighlightCameraManager));
				return manager == null ? null : manager as HighlightCameraManager;
			}
		}

		/// <summary>
		/// <see cref="FlybyCameraManager"/> of this <see cref="Datamap"/>.
		/// </summary>
		public FlybyCameraManager FlybyCameras
		{
			get
			{
				var manager = this.GetManager(typeof(FlybyCameraManager));
				return manager == null ? null : manager as FlybyCameraManager;
			}
		}

		/// <summary>
		/// <see cref="PreRaceCameraManager"/> of this <see cref="Datamap"/>.
		/// </summary>
		public PreRaceCameraManager PreRaceCameras
		{
			get
			{
				var manager = this.GetManager(typeof(PreRaceCameraManager));
				return manager == null ? null : manager as PreRaceCameraManager;
			}
		}

		/// <summary>
		/// <see cref="PostRaceCameraManager"/> of this <see cref="Datamap"/>.
		/// </summary>
		public PostRaceCameraManager PostRaceCameras
		{
			get
			{
				var manager = this.GetManager(typeof(PostRaceCameraManager));
				return manager == null ? null : manager as PostRaceCameraManager;
			}
		}

		/// <summary>
		/// <see cref="NisCameraManager"/> of this <see cref="Datamap"/>.
		/// </summary>
		public NisCameraManager NisCameras
		{
			get
			{
				var manager = this.GetManager(typeof(NisCameraManager));
				return manager == null ? null : manager as NisCameraManager;
			}
		}

		/// <summary>
		/// <see cref="FlailerGroupManager"/> of this <see cref="Datamap"/>.
		/// </summary>
		public FlailerGroupManager FlailerGroups
		{
			get
			{
				var manager = this.GetManager(typeof(FlailerGroupManager));
				return manager == null ? null : manager as FlailerGroupManager;
			}
		}

		/// <summary>
		/// <see cref="STRBlockManager"/> of this <see cref="Datamap"/>.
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
		/// <see cref="TPKBlockManager"/> of this <see cref="Datamap"/>.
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
		/// Loads file into <see cref="Datamap"/>.
		/// </summary>
		/// <param name="options"><see cref="Options"/> that are used to load data.</param>
		public override void Load(Options options)
		{
			this.ReadFormat(options);
			using var loader = new DatabaseLoader(options, this);
			loader.Invoke();
		}

		/// <summary>
		/// Saves <see cref="Datamap"/> data to a file.
		/// </summary>
		/// <param name="options"><see cref="Options"/> that are used to save data.</param>
		/// <returns>Null, as nothing is left to report.</returns>
		public override string Save(Options options)
		{
			using var saver = new DatabaseSaver(options, this);
			saver.Invoke();
			return this.WriteFormat(options, null);
		}

		/// <summary>
		/// Exports collection with CollectionName specified to a filename provided.
		/// </summary>
		/// <param name="manager">Manager name of the collection.</param>
		/// <param name="cname">CollectionName of a collection to export.</param>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		/// <param name="serialized">True if collection exported should be serialized; false otherwise.</param>
		public override void Export(string manager, string cname, BinaryWriter bw, bool serialized = true)
		{
			var root = this.GetManager(manager) ?? throw new Exception($"Cannot find manager named {manager}");
			root.Export(cname, bw, serialized);
		}

		/// <summary>
		/// Imports collection from file provided and attempts to add it to the end of
		/// <see cref="Manager{T}"/> in case it does not exist.
		/// </summary>
		/// <param name="type">Type of serialization of a collection.</param>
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

			var manager = this.GetManager(header.Name) ?? throw new Exception($"Cannot find manager named {header.Name}");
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
			var root = this.GetManager(manager) ?? throw new Exception($"Cannot find manager named {manager}");
			root.Import(type, br);
		}

		/// <summary>
		/// Gets information about <see cref="Datamap"/> database.
		/// </summary>
		/// <returns>Info about this database as a string value.</returns>
		public override string GetDatabaseInfo() => throw new NotImplementedException();
	}
}
