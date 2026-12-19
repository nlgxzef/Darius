namespace Nikki.Reflection.Enum
{
    /// <summary>
    /// Enum of IDs related to all global blocks.
    /// </summary>
	public enum BinBlockID : uint
	{
        /// <summary>
        /// 0x00000000 BCHUNK_NULL
        /// </summary>
        Padding = 0x00000000, // none

        /// <summary>
        /// 0x00015010 BCHUNK_FONTTHUG_INFO
        /// </summary>
        FontInfo = 0x00015010, // fonts of Hot Pursuit 2

        /// <summary>
        /// 0x00030201 BCHUNK_FENG_FONT
        /// </summary>
        FEngFont = 0x00030201, // 0x10 Modular

        /// <summary>
        /// 0x00030203 BCHUNK_FENG_PACKAGE
        /// </summary>
        FEngFiles = 0x00030203, // 0x10 Modular

        /// <summary>
        /// 0x00030210 BCHUNK_FENG_COMPRESSED_PACKAGE
        /// </summary>
        FNGCompress = 0x00030210, // 0x10 Modular

        /// <summary>
        /// 0x00030220 BCHUNK_FE_CAR_PRESETS
        /// </summary>
        PresetRides = 0x00030220, // 0x10 Modular

        /// <summary>
        /// 0x00030230 
        /// </summary>
        MagazinesFrontend = 0x00030230, // 0x10 Modular

        /// <summary>
        /// 0x00030231
        /// </summary>
        MagazinesShowcase = 0x00030231, // 0x10 Modular

        /// <summary>
        /// 0x00030240
        /// </summary>
        WideDecals = 0x00030240, // 0x10 Modular

        /// <summary>
        /// 0x00030250
        /// </summary>
        PresetSkins = 0x00030250, // 0x08 Actual

        /// <summary>
        /// 0x00034492 BCHUNK_CAMERA_SHAKE_TABLE
        /// </summary>
        CameraShakes = 0x00034492, // 0x10 Modular

        /// <summary>
        /// 0x0003401E BCHUNK_SPEED_PS2_ELIGHT_MATERIALS
        /// </summary>
        PS2LightMaterials = 0x0003401E, // 0x10 Modular

        /// <summary>
        /// 0x00034026 BCHUNK_SPEED_SMOKEABLE_INFO
        /// </summary>
        Smokeables = 0x00034026, // 0x10 Modular

        /// <summary>
        /// 0x00034027 BCHUNK_SPEED_SMOKEABLE_SPAWNER
        /// </summary>
        WorldBounds = 0x00034027, // varies

        /// <summary>
        /// 0x00034107 BCHUNK_SPEED_SCENERY_PRECULLER_INFOS
        /// </summary>
        SceneryOverride = 0x00034107, // 0x10 Modular

        /// <summary>
        /// 0x00034108 BCHUNK_SPEED_SCENERY_OVERRIDE_INFOS, scenery groups is 0x00034109 in UC
        /// </summary>
        SceneryGroup = 0x00034108, // 0x10 Modular

        /// <summary>
        /// 0x00034110 BCHUNK_SPEED_TRACK_STREAMING_SECTION
        /// </summary>
        TrackStreamingSections = 0x00034110, // varies

        /// <summary>
        /// 0x00034146 BCHUNK_SPEED_TRACK_POSITION_MARKERS
        /// </summary>
        TrackPosMarkers = 0x00034146, // varies

        /// <summary>
        /// 0x00034201 BCHUNK_TRACK_INFO_TABLE
        /// </summary>
        Tracks = 0x00034201, // 0x10 Modular

        /// <summary>
        /// 0x00034202 BCHUNK_SUN_INFO
        /// </summary>
        SunInfos = 0x00034202, // varies

        /// <summary>
        /// 0x00034250 BCHUNK_SPEED_WEATHERMAN_PACK
        /// </summary>
        Weatherman = 0x00034250, // varies

        /// <summary>
        /// 0x00034600 BCHUNK_SPEED_CARTYPEINFO_TABLE
        /// </summary>
        CarTypeInfos = 0x00034600, // 0x10 Modular

        /// <summary>
        /// 0x0003CE14 NFS World data table (VINYLOFFSETTABLE, LOGOOFFSETTABLE)
        /// </summary>
        DataTable = 0x0003CE14, // 0x10 Actual

        /// <summary>
        /// 0x00034601 BCHUNK_SPEED_SKININFO_TABLE
        /// </summary>
        CarSkins = 0x00034601, // 0x10 Modular

        /// <summary>
        /// 0x00034603 BCHUNK_SPEED_CARPART_PACK
        /// </summary>
        DBCarParts_Header = 0x00034603, // varies

        /// <summary>
        /// 0x00034604 BCHUNK_SPEED_CARPART_PARTS_TABLE
        /// </summary>
        DBCarParts_Array = 0x00034604, // varies

        /// <summary>
        /// 0x00034605 BCHUNK_SPEED_CARPART_ATTRIBUTES_TABLE
        /// </summary>
        DBCarParts_Attribs = 0x00034605, // varies

        /// <summary>
        /// 0x00034606 BCHUNK_SPEED_CARPART_STRING_TABLE
        /// </summary>
        DBCarParts_Strings = 0x00034606, // varies

        /// <summary>
        /// 0x00034607 BCHUNK_SPEED_CARPART_TYPENAME_TABLE
        /// </summary>
        SlotTypes = 0x00034607, // varies

        /// <summary>
        /// 0x00034608 BCHUNK_SPEED_CARPART_ANIMHOOKUP_TABLE
        /// </summary>
        CarInfoAnimHookup = 0x00034608, // 0x10 Modular

        /// <summary>
        /// 0x00034609 BCHUNK_SPEED_CARPART_ANIMHIDE_TABLE
        /// </summary>
        CarInfoAnimHideup = 0x00034609, // varies

        /// <summary>
        /// 0x0003460A BCHUNK_SPEED_CARPART_MODELNAMEHASH_TABLE
        /// </summary>
        DBCarParts_Structs = 0x0003460A, // varies

        /// <summary>
        /// 0x0003460B BCHUNK_SPEED_CARPART_TYPENAMEHASH_TABLE
        /// </summary>
        DBCarParts_Models = 0x0003460B, // varies

        /// <summary>
        /// 0x0003460C BCHUNK_SPEED_CARPART_ATTRIBUTETABLE_TABLE
        /// </summary>
        DBCarParts_Offsets = 0x0003460C, // varies

        /// <summary>
        /// 0x0003460D
        /// </summary>
        DBCarParts_Custom = 0x0003460D, // varies

        /// <summary>
        /// 0x00034A01 BCHUNK_SPEED_CAREER_UPGRADE_INFO
        /// </summary>
        GCareer_Upgrade = 0x00034A01, // varies

        /// <summary>
        /// 0x00034A02 BCHUNK_SPEED_CAREER_EVENT_LIST
        /// </summary>
        GCareer_Races_Old = 0x00034A02, // 0x08 Actual

        /// <summary>
        /// 0x00034A07 BCHUNK_SPEED_STYLE_MOMENT_TABLE
        /// </summary>
        StyleMomentsInfo = 0x00034A07, // 0x80 Modular

        /// <summary>
        /// 0x00034A08 BCHUNK_SPEED_STYLE_REWARDS
        /// </summary>
        StylePartitions = 0x00034A08, // 0x80 Modular

        /// <summary>
        /// 0x00034A09 BCHUNK_SPEED_PERF_PACK_INFOS
        /// </summary>
        GCareer_Stars = 0x00034A09, // varies

        /// <summary>
        /// 0x00034A0A BCHUNK_SPEED_PERF_UPGRADE_PACKAGES
        /// </summary>
        GCareer_Styles = 0x00034A0A, // 0x10 Modular

        /// <summary>
        /// 0x00034A11 BCHUNK_UNDERGROUND_CAREER_EVENT_TABLE
        /// </summary>
        GCareer_Races = 0x00034A11, // varies

        /// <summary>
        /// 0x00034A12 BCHUNK_UNDERGROUND_CAREER_SHOP_LIST
        /// </summary>
        GCareer_Shops = 0x00034A12, // varies

        /// <summary>
        /// 0x00034A14 BCHUNK_UNDERGROUND_BRAND_LIST
        /// </summary>
        GCareer_Brands = 0x00034A14, // varies

        /// <summary>
        /// 0x00034A15
        /// </summary>
        GCareer_PartPerf = 0x00034A15, // varies

        /// <summary>
        /// 0x00034A16
        /// </summary>
        GCareer_Showcases = 0x00034A16, // varies

        /// <summary>
        /// 0x00034A17
        /// </summary>
        GCareer_Messages = 0x00034A17, // varies

        /// <summary>
        /// 0x00034A18
        /// </summary>
        GCareer_Stages = 0x00034A18, // varies

        /// <summary>
        /// 0x00034A19
        /// </summary>
        GCareer_Sponsors = 0x00034A19, // varies

        /// <summary>
        /// 0x00034A1A
        /// </summary>
        GCareer_PerfTun = 0x00034A1A, // varies

        /// <summary>
        /// 0x00034A1B
        /// </summary>
        GCareer_Challenges = 0x00034A1B, // varies

        /// <summary>
        /// 0x00034A1C
        /// </summary>
        GCareer_PartUnlock = 0x00034A1C, // varies

        /// <summary>
        /// 0x00034A1D
        /// </summary>
        GCareer_Strings = 0x00034A1D, // varies

        /// <summary>
        /// 0x00034A1E
        /// </summary>
        GCareer_BankTrigs = 0x00034A1E, // varies

        /// <summary>
        /// 0x00034A1F
        /// </summary>
        GCareer_CarUnlocks = 0x00034A1F, // varies

        /// <summary>
        /// 0x00034A31 one car's table inside BCHUNK_PERFORMANCE_CONFIG_TABLE
        /// </summary>
        PerformanceConfigTable = 0x00034A31, // none

        /// <summary>
        /// 0x00034A32 PhysicsExtrema inside BCHUNK_PERFORMANCE_CONFIG_TABLE
        /// </summary>
        PhysicsExtrema = 0x00034A32, // none

        /// <summary>
        /// 0x00034A33 class acceleration curves inside BCHUNK_PERFORMANCE_CONFIG_TABLE
        /// </summary>
        ClassAccelerationCurves = 0x00034A33, // none

        /// <summary>
        /// 0x00034B00 BCHUNK_SPEED_DIFFICULTY_INFO
        /// </summary>
        DifficultyInfo = 0x00034B00, // 0x80 Modular

        /// <summary>
        /// 0x00035020 BCHUNK_SPEED_ACIDFX_EMITTER2_PACK
        /// </summary>
        AcidEffects = 0x00035020, // 0x80 Modular

        /// <summary>
        /// 0x00035021 BCHUNK_SPEED_ACIDFX_EMITTERDATA_PACK
        /// </summary>
        AcidEmitters = 0x00035021, // 0x80 Modular

        /// <summary>
        /// 0x00037220 BCHUNK_SPEED_BBGANIM_BLOCKHEADER
        /// </summary>
        WorldAnimHeader = 0x00037220, // varies

        /// <summary>
        /// 0x00037240 BCHUNK_SPEED_BBGANIM_KEYFRAMES
        /// </summary>
        WorldAnimMatrices = 0x00037240, // varies

        /// <summary>
        /// 0x00037250 BCHUNK_SPEED_BBGANIM_INSTANCE_NODE
        /// </summary>
        WorldAnimRTNode = 0x00037250, // varies

        /// <summary>
        /// 0x00037260 BCHUNK_SPEED_BBGANIM_INSTANCE_TREE
        /// </summary>
        WorldAnimNodeInfo = 0x00037260, // varies

        /// <summary>
        /// 0x00037270 BCHUNK_SPEED_BBGANIM_ENDPACKHEADER
        /// </summary>
        WorldAnimPointer = 0x00037270, // varies

        /// <summary>
        /// 0x00039000 BCHUNK_LANGUAGE
        /// </summary>
        STRBlocks = 0x00039000, // 0x10 Modular

        /// <summary>
        /// 0x00039001
        /// </summary>
        LangFont = 0x00039001, // 0x10 Modular

        /// <summary>
        /// 0x00039010 BCHUNK_SUBTITLES
        /// </summary>
        Subtitles = 0x00039010, // 0x10 Modular

        /// <summary>
        /// 0x00039020
        /// </summary>
        MovieCatalog = 0x00039020, // 0x80 Modular

        /// <summary>
        /// 0x0003A100
        /// </summary>
        CompTPKBlock = 0x0003A100, // 0x10 Modular

        /// <summary>
        /// 0x0003B200 BCHUNK_ICE_CAMERAS
        /// </summary>
        ICECatalog = 0x0003B200, // 0x80 Modular

        /// <summary>
        /// 0x0003B211
        /// </summary>
        ICECameras = 0x0003B211, // unknown

        /// <summary>
        /// 0x0003B700
        /// </summary>
        ShaperLightRigs = 0x0003B700, // unknown

        /// <summary>
        /// 0x0003B800 BCHUNK_CARP_WGRID
        /// </summary>
        WWorld = 0x0003B800, // varies

        /// <summary>
        /// 0x0003B801 BCHUNK_CARP_WCOLLISIONPACK
        /// </summary>
        WCollisionPack = 0x0003B801, // varies

        /// <summary>
        /// 0x0003B802 BCHUNK_CARP_WGRID_ISLAND_DATA
        /// </summary>
        WCollisionRaww = 0x0003B802, // 0x800 Modular

        /// <summary>
        /// 0x0003B811 BCHUNK_CARP_EVENT_SEQUENCE
        /// </summary>
        NISScript = 0x0003B811, // varies

        /// <summary>
        /// 0x0003B901 BCHUNK_SPEED_BOUNDS
        /// </summary>
        Collision = 0x0003B901, // 0x10 Modular

        /// <summary>
        /// 0x0003BC00 BCHUNK_SPEED_EMITTER_LIBRARY
        /// </summary>
        EmitterLibrary = 0x0003BC00, // varies

        /// <summary>
        /// 0x0003BD00 BCHUNK_SPEED_XENON_TEXTURE_PAGE
        /// </summary>
        EmitterTexturePage = 0x0003BD00, // 0x80 Modular

        /// <summary>
        /// 0x0003CE01 BCHUNK_VS_VINYL_MEMBERS
        /// </summary>
        Vinyl_Header = 0x0003CE01, // 0x08 Actual

        /// <summary>
        /// 0x0003CE02 BCHUNK_VS_VINYL_PATHSETS
        /// </summary>
        Vinyl_PointerTable = 0x0003CE02, // 0x0C Actual

        /// <summary>
        /// 0x0003CE04 BCHUNK_VS_PATHSET_MEMBERS
        /// </summary>
        Vinyl_PathEntry = 0x0003CE04, // varies

        /// <summary>
        /// 0x0003CE05 BCHUNK_VS_PATHSET_PATHDATA
        /// </summary>
        Vinyl_PathData = 0x0003CE05, // varies

        /// <summary>
        /// 0x0003CE06 BCHUNK_VS_PATHSET_PATHVECTORS
        /// </summary>
        Vinyl_PathPoint = 0x0003CE06, // varies

        /// <summary>
        /// 0x0003CE07 BCHUNK_VS_PATHSET_FILLEFFECT
        /// </summary>
        Vinyl_FillEffect = 0x0003CE07, // varies

        /// <summary>
        /// 0x0003CE08 BCHUNK_VS_PATHSET_STROKEEFFECT
        /// </summary>
        Vinyl_StrokeEffect = 0x0003CE08, // varies

        /// <summary>
        /// 0x0003CE09 BCHUNK_VS_PATHSET_DROPSHADOWEFFECT
        /// </summary>
        Vinyl_DropShadow = 0x0003CE09, // varies

        /// <summary>
        /// 0x0003CE0A BCHUNK_VS_PATHSET_INNERGLOWEFFECT
        /// </summary>
        Vinyl_InnerGlow = 0x0003CE0A, // varies

        /// <summary>
        /// 0x0003CE0B BCHUNK_VS_PATHSET_INNERSHADOWEFFECT
        /// </summary>
        Vinyl_ShadowEffect = 0x0003CE0B, // varies

        /// <summary>
        /// 0x0003CE0C BCHUNK_VS_PATHSET_GRADIENTEFFECT
        /// </summary>
        Vinyl_Gradient = 0x0003CE0C, // varies

        /// <summary>
        /// 0x0003CE0E BCHUNK_VS_ALIGNMENTDB_MEMBERS
        /// </summary>
        Vinyl_AlignmentDBMembers = 0x0003CE0E, // 0x1C

        /// <summary>
        /// 0x0003CE0F BCHUNK_VS_ALIGNMENTDB_CARS
        /// </summary>
        Vinyl_AlignmentDBCars = 0x0003CE0F, // varies

        /// <summary>
        /// 0x0003CE10 BCHUNK_VS_ALIGNMENTDB_POINTS
        /// </summary>
        Vinyl_AlignmentDBPoints = 0x0003CE10, // varies

        /// <summary>
        /// 0x0003CE11 BCHUNK_VS_ALIGNMENTDB_VINYLS
        /// </summary>
        Vinyl_AlignmentDBVinyls = 0x0003CE11, // varies

        /// <summary>
        /// 0x0003CE12
        /// </summary>
        SkinRegionDB = 0x0003CE12, // 0x10 Modular

        /// <summary>
        /// 0x0003CE13
        /// </summary>
        VinylMetaData = 0x0003CE13, // 0x10 Modular

        /// <summary>
        /// 0x000B5846
        /// </summary>
        FX = 0x000B5846, // not supported

        /// <summary>
        /// 0x00135200 BCHUNK_SPEED_ELIGHTMATERIAL
        /// </summary>
        Materials = 0x00135200, // 0x10 Modular

        /// <summary>
        /// 0x00E34009 BCHUNK_SPEED_ANIMATION_SKELETON
        /// </summary>
        EAGLSkeleton = 0x00E34009, // varies

        /// <summary>
        /// 0x00E34010 BCHUNK_SPEED_ANIMATION_ANIMBANK
        /// </summary>
        EAGLAnimations = 0x00E34010, // varies

        /// <summary>
        /// 0x30300101
        /// </summary>
        OldAnimationPackPart1 = 0x30300101, // varies

        /// <summary>
        /// 0x30300102
        /// </summary>
        OldAnimationPackPart2 = 0x30300102, // varies

        /// <summary>
        /// 0x30300103
        /// </summary>
        OldAnimationPackPart3 = 0x30300103, // varies

        /// <summary>
        /// 0x30300200 BCHUNK_DDS_TEXTURE_DATA
        /// </summary>
        DDSTexture = 0x30300200, // 0x80 Modular

        /// <summary>
        /// 0x30300201 BCHUNK_DDS_CUBEMAPTEXTURE_DATA
        /// </summary>
        ColorCube = 0x30300201, // 0x10 Modular

        /// <summary>
        /// 0x30300300
        /// </summary>
        PCAWater0 = 0x30300300, // 0x80 Modular

        /// <summary>
        /// 0x33310001 BCHUNK_SPEED_TEXTURE_PACK_HEADER
        /// </summary>
        TPK_InfoPart1 = 0x33310001, // 0x08 Actual

        /// <summary>
        /// 0x33310002 BCHUNK_SPEED_TEXTURE_PACK_INDEX_TABLE
        /// </summary>
        TPK_InfoPart2 = 0x33310002, // 0x0C Actual

        /// <summary>
        /// 0x33310003 BCHUNK_SPEED_TEXTURE_PACK_STREAM_TABLE
        /// </summary>
        TPK_InfoPart3 = 0x33310003, // varies

        /// <summary>
        /// 0x33310004 BCHUNK_SPEED_TEXTURE_PACK_INFO_TABLE
        /// </summary>
        TPK_InfoPart4 = 0x33310004, // varies

        /// <summary>
        /// 0x33310005 BCHUNK_SPEED_TEXTURE_PACK_PLAT_INFO_TABLE
        /// </summary>
        TPK_InfoPart5 = 0x33310005, // varies

        /// <summary>
        /// 0x33312001 BCHUNK_SPEED_TEXTURE_ANIM
        /// </summary>
        TPK_AnimPart1 = 0x33312001, // varies

        /// <summary>
        /// 0x33312002 BCHUNK_SPEED_TEXTURE_ANIM_ENTRIES
        /// </summary>
        TPK_AnimPart2 = 0x33312002, // varies

        /// <summary>
        /// 0x33320001 BCHUNK_SPEED_TEXTURE_VRAM_DATA_HEADER
        /// </summary>
        TPK_DataPart1 = 0x33320001, // 0x08 Actual

        /// <summary>
        /// 0x33320002 BCHUNK_SPEED_TEXTURE_VRAM_DATA_TABLE
        /// </summary>
        TPK_DataPart2 = 0x33320002, // 0x80 Modular

        /// <summary>
        /// 0x33320003 BCHUNK_SPEED_TEXTURE_VRAM_DATA_TABLE_XENON
        /// </summary>
        TPK_DataPart3 = 0x33320003, // ????

        /// <summary>
        /// 0x42704D67
        /// </summary>
        Nikki = 0x42704D67, // varies

        /// <summary>
        /// 0x434B4241
        /// </summary>
        ABKC = 0x434B4241, // not supported

        /// <summary>
        /// 0x48434F4C
        /// </summary>
        LOCH = 0x48434F4C, // not supported

        /// <summary>
        /// 0x4B415056
        /// </summary>
        VPAK = 0x4B415056, // not supported

        /// <summary>
        /// 0x52494F4D
        /// </summary>
        MOIR = 0x52494F4D, // not supported

        /// <summary>
        /// 0x53219999
        /// </summary>
        MEMO = 0x53219999, // not supported

        /// <summary>
        /// 0x55441122
        /// </summary>
        LZCompressed = 0x55441122, // varies

        /// <summary>
        /// 0x6468564D
        /// </summary>
        MVhd = 0x6468564D, // not supported

        /// <summary>
        /// 0x75736E47
        /// </summary>
        Gnsu = 0x75736E47, // not supported

        /// <summary>
        /// 0x80034020 BCHUNK_SPEED_PIPELINE_POLYHEDRON_CHUNKS: collision volumes (CV)
        /// </summary>
        CollisionVolumes = 0x80034020, // in place

        /// <summary>
        /// 0x80034100 BCHUNK_SPEED_SCENERY_SECTION
        /// </summary>
        ScenerySection = 0x80034100, // varies

        /// <summary>
        /// 0x80034602 BCHUNK_SPEED_CARPART_PACK_HEADER
        /// </summary>
        DBCarParts = 0x80034602, // varies

        /// <summary>
        /// 0x80034A00 BCHUNK_SPEED_CAREER_INFO
        /// </summary>
        GCareer_Old = 0x80034A00, // 0x80 Modular

        /// <summary>
        /// 0x80034A10 BCHUNK_UNDERGROUND_CAREER_INFO
        /// </summary>
        GCareer = 0x80034A10, // 0x80 Modular

        /// <summary>
        /// 0x80034A30 BCHUNK_PERFORMANCE_CONFIG_TABLE
        /// </summary>
        PerformanceConfigs = 0x80034A30, // 0x80 Modular

        /// <summary>
        /// 0x80036000 BCHUNK_SPEED_EMTRIGGER_PACK
        /// </summary>
        EventTriggers = 0x80036000, // varies

        /// <summary>
        /// 0x80037020 BCHUNK_SPEED_ANIM_SCENE
        /// </summary>
        NISDescription = 0x80037020, // varies

        /// <summary>
        /// 0x80037050
        /// </summary>
        AnimDirectory = 0x80037050, // 0x10 Modular

        /// <summary>
        /// 0x8003B000 BCHUNK_SPEED_SPLINE_PACK
        /// </summary>
        QuickSpline = 0x8003B000, // varies

        /// <summary>
        /// 0x8003B200 ICE NIS cameras
        /// </summary>
        IceCameraPart0 = 0x8003B200, // 0x10 Modular

        /// <summary>
        /// 0x8003B201 ICE FMV cameras
        /// </summary>
        IceCameraPart1 = 0x8003B201, // 0x10 Modular

        /// <summary>
        /// 0x8003B202 ICE MKR (marker) cameras
        /// </summary>
        IceCameraPart2 = 0x8003B202, // 0x10 Modular

        /// <summary>
        /// 0x8003B203 ICE replay cameras
        /// </summary>
        IceCameraPart3 = 0x8003B203, // 0x10 Modular

        /// <summary>
        /// 0x8003B204 ICE generic cameras
        /// </summary>
        IceCameraPart4 = 0x8003B204, // 0x10 Modular

        /// <summary>
        /// 0x8003B209 ICE camera shakes (ShakeData)
        /// </summary>
        IceSettings = 0x8003B209, // 0x10 Modular

        /// <summary>
        /// 0x8003B500 BCHUNK_SND_STICHBUNDLE
        /// </summary>
        SoundStichs = 0x8003B500, // 0x10 Modular

        /// <summary>
        /// 0x8003B810 BCHUNK_CARP_EVENT_SEQUENCES
        /// </summary>
        EventSequence = 0x8003B810, // varies

        /// <summary>
        /// 0x8003B900 BCHUNK_SPEED_BOUNDS_PACK
        /// </summary>
        DBCarBounds = 0x8003B900, // 0x08 Actual

        /// <summary>
        /// 0x8003CE00 BCHUNK_VS_VINYL
        /// </summary>
        VinylSystem = 0x8003CE00, // 0x800 Modular

        /// <summary>
        /// 0x8003CE03 BCHUNK_VS_PATHSET
        /// </summary>
        Vinyl_PathSet = 0x8003CE03, // varies

        /// <summary>
        /// 0x8003CE0D BCHUNK_VS_ALIGNMENTDB
        /// </summary>
        Vinyl_AlignmentDB = 0x8003CE0D, // 0x10 Modular

        /// <summary>
        /// 0x80134000 BCHUNK_SPEED_ESOLID_LIST_CHUNKS
        /// </summary>
        GeometryPack = 0x80134000, // varies

        /// <summary>
        /// 0x80135000 BCHUNK_SPEED_ELIGHT_CHUNKS
        /// </summary>
        LightSourcePack = 0x80135000, // varies

        /// <summary>
        /// 0xB0300100 BCHUNK_PS2_TEXTURE_ANIM_PACK
        /// </summary>
        OldAnimationPack = 0xB0300100, // 0x80 Modular

        /// <summary>
        /// 0xB0300300 BCHUNK_PCA_TEXTURE_WEIGHTS
        /// </summary>
        PCAWeights = 0xB0300300, // 0x80 Modular

        /// <summary>
        /// 0xB3300000 BCHUNK_SPEED_TEXTURE_PACK_LIST_CHUNKS
        /// </summary>
        TPKBlocks = 0xB3300000, // 0x80 Modular

        /// <summary>
        /// 0xB3310000 BCHUNK_SPEED_TEXTURE_PACK_HEADER_CHUNKS
        /// </summary>
        TPK_InfoBlock = 0xB3310000, // 0x40 Modular

        /// <summary>
        /// 0xB3312000 BCHUNK_SPEED_TEXTURE_ANIM_CHUNKS
        /// </summary>
        TPK_BinData = 0xB3312000, // varies

        /// <summary>
        /// 0xB3312004 BCHUNK_SPEED_TEXTURE_ANIM_WRAPPER
        /// </summary>
        TPK_AnimBlock = 0xB3312004, // varies

        /// <summary>
        /// 0xB3320000 BCHUNK_SPEED_TEXTURE_VRAM_DATA_CHUNKS
        /// </summary>
        TPK_DataBlock = 0xB3320000, // 0x80 Modular
    }
}
