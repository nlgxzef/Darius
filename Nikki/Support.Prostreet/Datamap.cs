using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Interface;
using Nikki.Support.Prostreet.Class;
using Nikki.Support.Prostreet.Framework;
using System;
using System.IO;



namespace Nikki.Support.Prostreet
{
	/// <summary>
	/// <see cref="Datamap"/> is an extension of <see cref="FileBase"/> for Prostreet support.
	/// </summary>
	public class Datamap : FileBase
	{
		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		public override GameINT GameINT => GameINT.Prostreet;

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
			this.Managers.Add(new CollisionManager(this));
			this.Managers.Add(new DBModelPartManager(this));
			this.AddExperimental(new FEngFontManager(this), BinBlockID.FEngFont);
			this.Managers.Add(new FNGroupManager(this));
			this.Managers.Add(new MaterialManager(this));
			this.Managers.Add(new SlotOverrideManager(this));
			this.Managers.Add(new SlotTypeManager(this));
			this.Managers.Add(new STRBlockManager(this));
			this.Managers.Add(new SunInfoManager(this));
			this.Managers.Add(new AnimDirectoryManager(this));
			this.Managers.Add(new TPKBlockManager(this));
			this.Managers.Add(new TrackManager(this));
			this.Managers.Add(new VectorVinylManager(this));
            this.Managers.Add(new SkinRegionManager(this));
            this.Managers.Add(new VinylMetaDataManager(this));
            this.Managers.Add(new EventSequenceManager(this));
            this.AddExperimental(new VolumeMapManager(this), BinBlockID.DDSTexture);
            this.AddExperimental(new PcaWeightsManager(this), BinBlockID.PCAWeights);
            this.AddExperimental(new QuickSplineManager(this), BinBlockID.QuickSpline);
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

        public SkinRegionManager SkinRegions {
            get {
                var manager = this.GetManager(typeof(SkinRegionManager));
                return manager == null ? null : manager as SkinRegionManager;
            }
        }

        public VinylMetaDataManager VinylMetaData {
            get {
                var mgr = this.GetManager(typeof(VinylMetaDataManager));
                return mgr == null ? null : mgr as VinylMetaDataManager;
            }
        }
        public EventSequenceManager EventSequence {
            get {
                var mgr = this.GetManager(typeof(EventSequenceManager));
                return mgr == null ? null : mgr as EventSequenceManager;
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
