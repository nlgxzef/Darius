using CoreExtensions.Conversions;
using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Support.World.Framework;
using Nikki.Support.World.Parts.PresetParts;
using Nikki.Utils;
using System;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.World.Class
{
	/// <summary>
	/// <see cref="PresetRide"/> is a preset car of NFS World (FEPresetCar, 0xA18 bytes): the car, its physics profile, a part
	/// for each of the 123 slots, eight paints, seven performance parts, six skill mods and 31 vinyls.
	/// </summary>
	public class PresetRide : Shared.Class.PresetRide
	{
		#region Fields

		private string _collection_name;

		// the bytes the game's files keep zero, kept as they are: after the paints (0x64) and at the end (8)
		private readonly byte[] _blank = new byte[0x64];
		private readonly byte[] _end = new byte[8];
		private readonly byte[] _fixedPadding = new byte[2];

		/// <summary>
		/// Maximum length of the CollectionName.
		/// </summary>
		public const int MaxCNameLength = 0x1F;

		/// <summary>
		/// Offset of the CollectionName in the data.
		/// </summary>
		public const int CNameOffsetAt = 0x28;

		/// <summary>
		/// Base size of a unit collection.
		/// </summary>
		public const int BaseClassSize = 0xA18;

		/// <summary>
		/// Number of visual part slots.
		/// </summary>
		public const int SlotCount = 123;

		#endregion

		#region Properties

		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override GameINT GameINT => GameINT.World;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override string GameSTR => GameINT.World.ToString();

		/// <summary>
		/// Manager to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public PresetRideManager Manager { get; set; }

		/// <summary>
		/// Collection name of the variable: the name of the preset, as the game has it (its case is kept).
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		public override string CollectionName
		{
			get => this._collection_name;
			set
			{
				this.Manager?.CreationCheck(value);
				this._collection_name = value;
			}
		}

		/// <summary>
		/// Binary memory hash of the collection name.
		/// </summary>
		[Category("Main")]
		[TypeConverter(typeof(HexConverter))]
		public override uint BinKey => this._collection_name.BinHash();

		/// <summary>
		/// Vault memory hash of the collection name.
		/// </summary>
		[Category("Main")]
		[TypeConverter(typeof(HexConverter))]
		public override uint VltKey => this._collection_name.VltHash();

		/// <summary>
		/// Car (collection) that this <see cref="PresetRide"/> uses.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Primary")]
		public override string MODEL { get; set; } = String.Empty;

		/// <summary>
		/// Physics profile (pvehicle) of the preset. The game stores it as a key made with the build's constants
		/// (see <see cref="WorldBuild"/>).
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Primary")]
		public string PhysicsProfile { get; set; } = String.Empty;

		/// <summary>
		/// The value after the vehicle key, the same in every preset of a build (0xA85A2115 in 1613); shown, not edited.
		/// </summary>
		[MemoryCastable()]
		[ReadOnly(true)]
		[Category("Primary")]
		[TypeConverter(typeof(HexConverter))]
		public uint KeyCheck { get; set; }

		/// <summary>
		/// Number of skill mod slots of the preset.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Performance")]
		public int SkillModSlotCount { get; set; }

		/// <summary>
		/// Performance part 1.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Performance")]
		public string PerformancePart1 { get; set; } = String.Empty;

		/// <summary>
		/// Performance part 2.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Performance")]
		public string PerformancePart2 { get; set; } = String.Empty;

		/// <summary>
		/// Performance part 3.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Performance")]
		public string PerformancePart3 { get; set; } = String.Empty;

		/// <summary>
		/// Performance part 4.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Performance")]
		public string PerformancePart4 { get; set; } = String.Empty;

		/// <summary>
		/// Performance part 5.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Performance")]
		public string PerformancePart5 { get; set; } = String.Empty;

		/// <summary>
		/// Performance part 6.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Performance")]
		public string PerformancePart6 { get; set; } = String.Empty;

		/// <summary>
		/// Performance part 7.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Performance")]
		public string PerformancePart7 { get; set; } = String.Empty;

		/// <summary>
		/// Skill mod 1.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Performance")]
		public string SkillMod1 { get; set; } = String.Empty;

		/// <summary>
		/// Skill mod 2.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Performance")]
		public string SkillMod2 { get; set; } = String.Empty;

		/// <summary>
		/// Skill mod 3.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Performance")]
		public string SkillMod3 { get; set; } = String.Empty;

		/// <summary>
		/// Skill mod 4.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Performance")]
		public string SkillMod4 { get; set; } = String.Empty;

		/// <summary>
		/// Skill mod 5.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Performance")]
		public string SkillMod5 { get; set; } = String.Empty;

		/// <summary>
		/// Skill mod 6.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Performance")]
		public string SkillMod6 { get; set; } = String.Empty;

		/// <summary>
		/// Whether skill mod 1 is fixed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Performance")]
		public eBoolean SkillModFixed1 { get; set; }

		/// <summary>
		/// Whether skill mod 2 is fixed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Performance")]
		public eBoolean SkillModFixed2 { get; set; }

		/// <summary>
		/// Whether skill mod 3 is fixed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Performance")]
		public eBoolean SkillModFixed3 { get; set; }

		/// <summary>
		/// Whether skill mod 4 is fixed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Performance")]
		public eBoolean SkillModFixed4 { get; set; }

		/// <summary>
		/// Whether skill mod 5 is fixed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Performance")]
		public eBoolean SkillModFixed5 { get; set; }

		/// <summary>
		/// Whether skill mod 6 is fixed.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Performance")]
		public eBoolean SkillModFixed6 { get; set; }

		/// <summary>
		/// Part in the BASE slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Base { get; set; } = String.Empty;

		/// <summary>
		/// Part in the DAMAGE_FRONT_WINDOW slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string DamageFrontWindow { get; set; } = String.Empty;

		/// <summary>
		/// Part in the DAMAGE_BODY slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string DamageBody { get; set; } = String.Empty;

		/// <summary>
		/// Part in the DAMAGE_COP_LIGHTS slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string DamageCopLights { get; set; } = String.Empty;

		/// <summary>
		/// Part in the DAMAGE_COP_SPOILER slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string DamageCopSpoiler { get; set; } = String.Empty;

		/// <summary>
		/// Part in the DAMAGE_FRONT_WHEEL slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string DamageFrontWheel { get; set; } = String.Empty;

		/// <summary>
		/// Part in the DAMAGE_LEFT_BRAKELIGHT slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string DamageLeftBrakelight { get; set; } = String.Empty;

		/// <summary>
		/// Part in the DAMAGE_RIGHT_BRAKELIGHT slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string DamageRightBrakelight { get; set; } = String.Empty;

		/// <summary>
		/// Part in the DAMAGE_LEFT_HEADLIGHT slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string DamageLeftHeadlight { get; set; } = String.Empty;

		/// <summary>
		/// Part in the DAMAGE_RIGHT_HEADLIGHT slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string DamageRightHeadlight { get; set; } = String.Empty;

		/// <summary>
		/// Part in the DAMAGE_HOOD slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string DamageHood { get; set; } = String.Empty;

		/// <summary>
		/// Part in the DAMAGE_BUSHGUARD slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string DamageBushguard { get; set; } = String.Empty;

		/// <summary>
		/// Part in the DAMAGE_FRONT_BUMPER slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string DamageFrontBumper { get; set; } = String.Empty;

		/// <summary>
		/// Part in the DAMAGE_RIGHT_DOOR slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string DamageRightDoor { get; set; } = String.Empty;

		/// <summary>
		/// Part in the DAMAGE_RIGHT_REAR_DOOR slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string DamageRightRearDoor { get; set; } = String.Empty;

		/// <summary>
		/// Part in the DAMAGE_TRUNK slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string DamageTrunk { get; set; } = String.Empty;

		/// <summary>
		/// Part in the DAMAGE_REAR_BUMPER slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string DamageRearBumper { get; set; } = String.Empty;

		/// <summary>
		/// Part in the DAMAGE_REAR_LEFT_WINDOW slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string DamageRearLeftWindow { get; set; } = String.Empty;

		/// <summary>
		/// Part in the DAMAGE_FRONT_LEFT_WINDOW slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string DamageFrontLeftWindow { get; set; } = String.Empty;

		/// <summary>
		/// Part in the DAMAGE_FRONT_RIGHT_WINDOW slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string DamageFrontRightWindow { get; set; } = String.Empty;

		/// <summary>
		/// Part in the DAMAGE_REAR_RIGHT_WINDOW slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string DamageRearRightWindow { get; set; } = String.Empty;

		/// <summary>
		/// Part in the DAMAGE_LEFT_DOOR slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string DamageLeftDoor { get; set; } = String.Empty;

		/// <summary>
		/// Part in the DAMAGE_LEFT_REAR_DOOR slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string DamageLeftRearDoor { get; set; } = String.Empty;

		/// <summary>
		/// Part in the BODY slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Body { get; set; } = String.Empty;

		/// <summary>
		/// Part in the FRONT_BRAKE slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string FrontBrake { get; set; } = String.Empty;

		/// <summary>
		/// Part in the FRONT_BRAKE_RIGHT slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string FrontBrakeRight { get; set; } = String.Empty;

		/// <summary>
		/// Part in the FRONT_ROTOR slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string FrontRotor { get; set; } = String.Empty;

		/// <summary>
		/// Part in the FRONT_ROTOR_RIGHT slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string FrontRotorRight { get; set; } = String.Empty;

		/// <summary>
		/// Part in the FRONT_LEFT_WINDOW slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string FrontLeftWindow { get; set; } = String.Empty;

		/// <summary>
		/// Part in the FRONT_RIGHT_WINDOW slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string FrontRightWindow { get; set; } = String.Empty;

		/// <summary>
		/// Part in the FRONT_WINDOW slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string FrontWindow { get; set; } = String.Empty;

		/// <summary>
		/// Part in the INTERIOR slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Interior { get; set; } = String.Empty;

		/// <summary>
		/// Part in the LEFT_BRAKELIGHT slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string LeftBrakelight { get; set; } = String.Empty;

		/// <summary>
		/// Part in the LEFT_BRAKELIGHT_GLASS slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string LeftBrakelightGlass { get; set; } = String.Empty;

		/// <summary>
		/// Part in the LEFT_HEADLIGHT slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string LeftHeadlight { get; set; } = String.Empty;

		/// <summary>
		/// Part in the LEFT_HEADLIGHT_GLASS slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string LeftHeadlightGlass { get; set; } = String.Empty;

		/// <summary>
		/// Part in the LEFT_SIDE_MIRROR slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string LeftSideMirror { get; set; } = String.Empty;

		/// <summary>
		/// Part in the REAR_BRAKE slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string RearBrake { get; set; } = String.Empty;

		/// <summary>
		/// Part in the REAR_BRAKE_RIGHT slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string RearBrakeRight { get; set; } = String.Empty;

		/// <summary>
		/// Part in the REAR_ROTOR slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string RearRotor { get; set; } = String.Empty;

		/// <summary>
		/// Part in the REAR_ROTOR_RIGHT slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string RearRotorRight { get; set; } = String.Empty;

		/// <summary>
		/// Part in the REAR_LEFT_WINDOW slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string RearLeftWindow { get; set; } = String.Empty;

		/// <summary>
		/// Part in the REAR_RIGHT_WINDOW slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string RearRightWindow { get; set; } = String.Empty;

		/// <summary>
		/// Part in the REAR_WINDOW slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string RearWindow { get; set; } = String.Empty;

		/// <summary>
		/// Part in the RIGHT_BRAKELIGHT slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string RightBrakelight { get; set; } = String.Empty;

		/// <summary>
		/// Part in the RIGHT_BRAKELIGHT_GLASS slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string RightBrakelightGlass { get; set; } = String.Empty;

		/// <summary>
		/// Part in the RIGHT_HEADLIGHT slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string RightHeadlight { get; set; } = String.Empty;

		/// <summary>
		/// Part in the RIGHT_HEADLIGHT_GLASS slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string RightHeadlightGlass { get; set; } = String.Empty;

		/// <summary>
		/// Part in the RIGHT_SIDE_MIRROR slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string RightSideMirror { get; set; } = String.Empty;

		/// <summary>
		/// Part in the DRIVER slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Driver { get; set; } = String.Empty;

		/// <summary>
		/// Part in the STEERINGWHEEL slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Steeringwheel { get; set; } = String.Empty;

		/// <summary>
		/// Part in the EXHAUST slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Exhaust { get; set; } = String.Empty;

		/// <summary>
		/// Part in the SPECIAL_EFFECT slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string SpecialEffect { get; set; } = String.Empty;

		/// <summary>
		/// Part in the SPECIAL_EFFECT2 slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string SpecialEffect2 { get; set; } = String.Empty;

		/// <summary>
		/// Part in the SPECIAL_EFFECT3 slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string SpecialEffect3 { get; set; } = String.Empty;

		/// <summary>
		/// Part in the SPECIAL_EFFECT4 slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string SpecialEffect4 { get; set; } = String.Empty;

		/// <summary>
		/// Part in the SPECIAL_EFFECT5 slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string SpecialEffect5 { get; set; } = String.Empty;

		/// <summary>
		/// Part in the SPECIAL_EFFECT6 slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string SpecialEffect6 { get; set; } = String.Empty;

		/// <summary>
		/// Part in the GAMEPLAY_ENHANCER slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string GameplayEnhancer { get; set; } = String.Empty;

		/// <summary>
		/// Part in the GAMEPLAY_ENHANCER2 slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string GameplayEnhancer2 { get; set; } = String.Empty;

		/// <summary>
		/// Part in the SPOILER slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Spoiler { get; set; } = String.Empty;

		/// <summary>
		/// Part in the LOWERING_KIT slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string LoweringKit { get; set; } = String.Empty;

		/// <summary>
		/// Part in the UNIVERSAL_SPOILER_BASE slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string UniversalSpoilerBase { get; set; } = String.Empty;

		/// <summary>
		/// Part in the DAMAGE0_FRONT slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Damage0Front { get; set; } = String.Empty;

		/// <summary>
		/// Part in the DAMAGE0_FRONTLEFT slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Damage0Frontleft { get; set; } = String.Empty;

		/// <summary>
		/// Part in the DAMAGE0_FRONTRIGHT slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Damage0Frontright { get; set; } = String.Empty;

		/// <summary>
		/// Part in the DAMAGE0_REAR slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Damage0Rear { get; set; } = String.Empty;

		/// <summary>
		/// Part in the DAMAGE0_REARLEFT slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Damage0Rearleft { get; set; } = String.Empty;

		/// <summary>
		/// Part in the DAMAGE0_REARRIGHT slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Damage0Rearright { get; set; } = String.Empty;

		/// <summary>
		/// Part in the ATTACHMENT0 slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Attachment0 { get; set; } = String.Empty;

		/// <summary>
		/// Part in the ATTACHMENT1 slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Attachment1 { get; set; } = String.Empty;

		/// <summary>
		/// Part in the ATTACHMENT2 slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Attachment2 { get; set; } = String.Empty;

		/// <summary>
		/// Part in the ATTACHMENT3 slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Attachment3 { get; set; } = String.Empty;

		/// <summary>
		/// Part in the ATTACHMENT4 slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Attachment4 { get; set; } = String.Empty;

		/// <summary>
		/// Part in the ATTACHMENT5 slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Attachment5 { get; set; } = String.Empty;

		/// <summary>
		/// Part in the ATTACHMENT6 slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Attachment6 { get; set; } = String.Empty;

		/// <summary>
		/// Part in the ATTACHMENT7 slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Attachment7 { get; set; } = String.Empty;

		/// <summary>
		/// Part in the ATTACHMENT8 slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Attachment8 { get; set; } = String.Empty;

		/// <summary>
		/// Part in the ATTACHMENT9 slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Attachment9 { get; set; } = String.Empty;

		/// <summary>
		/// Part in the ATTACHMENT10 slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Attachment10 { get; set; } = String.Empty;

		/// <summary>
		/// Part in the ATTACHMENT11 slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Attachment11 { get; set; } = String.Empty;

		/// <summary>
		/// Part in the ATTACHMENT12 slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Attachment12 { get; set; } = String.Empty;

		/// <summary>
		/// Part in the ATTACHMENT13 slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Attachment13 { get; set; } = String.Empty;

		/// <summary>
		/// Part in the ATTACHMENT14 slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Attachment14 { get; set; } = String.Empty;

		/// <summary>
		/// Part in the ATTACHMENT15 slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Attachment15 { get; set; } = String.Empty;

		/// <summary>
		/// Part in the FRONT_BUMPER slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string FrontBumper { get; set; } = String.Empty;

		/// <summary>
		/// Part in the FRONT_BUMPER_BADGING_SET slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string FrontBumperBadgingSet { get; set; } = String.Empty;

		/// <summary>
		/// Part in the REAR_BUMPER slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string RearBumper { get; set; } = String.Empty;

		/// <summary>
		/// Part in the REAR_BUMPER_BADGING_SET slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string RearBumperBadgingSet { get; set; } = String.Empty;

		/// <summary>
		/// Part in the ROOF slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Roof { get; set; } = String.Empty;

		/// <summary>
		/// Part in the ROOF_SCOOP slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string RoofScoop { get; set; } = String.Empty;

		/// <summary>
		/// Part in the HOOD slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Hood { get; set; } = String.Empty;

		/// <summary>
		/// Part in the SKIRT slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Skirt { get; set; } = String.Empty;

		/// <summary>
		/// Part in the HEADLIGHT slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Headlight { get; set; } = String.Empty;

		/// <summary>
		/// Part in the BRAKELIGHT slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Brakelight { get; set; } = String.Empty;

		/// <summary>
		/// Part in the DOOR_LEFT slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string DoorLeft { get; set; } = String.Empty;

		/// <summary>
		/// Part in the DOOR_RIGHT slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string DoorRight { get; set; } = String.Empty;

		/// <summary>
		/// Part in the FRONT_WHEEL slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string FrontWheel { get; set; } = String.Empty;

		/// <summary>
		/// Part in the REAR_WHEEL slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string RearWheel { get; set; } = String.Empty;

		/// <summary>
		/// Part in the LICENSE_PLATE slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string LicensePlate { get; set; } = String.Empty;

		/// <summary>
		/// Part in the LICENSE_PLATE_TEXTURE slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string LicensePlateTexture { get; set; } = String.Empty;

		/// <summary>
		/// Part in the NEON slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Neon { get; set; } = String.Empty;

		/// <summary>
		/// Part in the BODY_DOORLINE slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string BodyDoorline { get; set; } = String.Empty;

		/// <summary>
		/// Part in the WINDOW_CARSKINUV slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string WindowCarskinuv { get; set; } = String.Empty;

		/// <summary>
		/// Part in the DECAL_FRONT_WINDOW slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string DecalFrontWindow { get; set; } = String.Empty;

		/// <summary>
		/// Part in the DECAL_REAR_WINDOW slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string DecalRearWindow { get; set; } = String.Empty;

		/// <summary>
		/// Part in the BASE_PAINT slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string BasePaint { get; set; } = String.Empty;

		/// <summary>
		/// Part in the BODY_PAINT_GROUP slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string BodyPaintGroup { get; set; } = String.Empty;

		/// <summary>
		/// Part in the BODY_PAINT_SWATCH slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string BodyPaintSwatch { get; set; } = String.Empty;

		/// <summary>
		/// Part in the VINYL_SPECIFIC slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string VinylSpecific { get; set; } = String.Empty;

		/// <summary>
		/// Part in the VINYL_GENERIC slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string VinylGeneric { get; set; } = String.Empty;

		/// <summary>
		/// Part in the VECTORVINYL slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Vectorvinyl { get; set; } = String.Empty;

		/// <summary>
		/// Part in the PAINT_RIM slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string PaintRim { get; set; } = String.Empty;

		/// <summary>
		/// Part in the WHEEL_PAINT_GROUP slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string WheelPaintGroup { get; set; } = String.Empty;

		/// <summary>
		/// Part in the WHEEL_PAINT_SWATCH slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string WheelPaintSwatch { get; set; } = String.Empty;

		/// <summary>
		/// Part in the VINYL_COLOUR slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string VinylColour { get; set; } = String.Empty;

		/// <summary>
		/// Part in the DECAL_FRONT_WINDOW_TEX0 slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string DecalFrontWindowTex0 { get; set; } = String.Empty;

		/// <summary>
		/// Part in the DECAL_REAR_WINDOW_TEX0 slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string DecalRearWindowTex0 { get; set; } = String.Empty;

		/// <summary>
		/// Part in the WINDOW_TINT slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string WindowTint { get; set; } = String.Empty;

		/// <summary>
		/// Part in the CUSTOM_HUD slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string CustomHud { get; set; } = String.Empty;

		/// <summary>
		/// Part in the CV slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Cv { get; set; } = String.Empty;

		/// <summary>
		/// Part in the MISC slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string Misc { get; set; } = String.Empty;

		/// <summary>
		/// Part in the INTEGRATED_KIT slot.
		/// </summary>
		[AccessModifiable()]
		[MemoryCastable()]
		[Category("Visual")]
		public string IntegratedKit { get; set; } = String.Empty;

		/// <summary>
		/// Paint 1.
		/// </summary>
		[Expandable("Paints")]
		[Browsable(false)]
		public PresetPaint PAINT1 { get; } = new PresetPaint();

		/// <summary>
		/// Paint 2.
		/// </summary>
		[Expandable("Paints")]
		[Browsable(false)]
		public PresetPaint PAINT2 { get; } = new PresetPaint();

		/// <summary>
		/// Paint 3.
		/// </summary>
		[Expandable("Paints")]
		[Browsable(false)]
		public PresetPaint PAINT3 { get; } = new PresetPaint();

		/// <summary>
		/// Paint 4.
		/// </summary>
		[Expandable("Paints")]
		[Browsable(false)]
		public PresetPaint PAINT4 { get; } = new PresetPaint();

		/// <summary>
		/// Paint 5.
		/// </summary>
		[Expandable("Paints")]
		[Browsable(false)]
		public PresetPaint PAINT5 { get; } = new PresetPaint();

		/// <summary>
		/// Paint 6.
		/// </summary>
		[Expandable("Paints")]
		[Browsable(false)]
		public PresetPaint PAINT6 { get; } = new PresetPaint();

		/// <summary>
		/// Paint 7.
		/// </summary>
		[Expandable("Paints")]
		[Browsable(false)]
		public PresetPaint PAINT7 { get; } = new PresetPaint();

		/// <summary>
		/// Paint 8.
		/// </summary>
		[Expandable("Paints")]
		[Browsable(false)]
		public PresetPaint PAINT8 { get; } = new PresetPaint();

		/// <summary>
		/// Vinyl 1.
		/// </summary>
		[Expandable("Vinyls")]
		[Browsable(false)]
		public PresetVinyl VINYL1 { get; } = new PresetVinyl();

		/// <summary>
		/// Vinyl 2.
		/// </summary>
		[Expandable("Vinyls")]
		[Browsable(false)]
		public PresetVinyl VINYL2 { get; } = new PresetVinyl();

		/// <summary>
		/// Vinyl 3.
		/// </summary>
		[Expandable("Vinyls")]
		[Browsable(false)]
		public PresetVinyl VINYL3 { get; } = new PresetVinyl();

		/// <summary>
		/// Vinyl 4.
		/// </summary>
		[Expandable("Vinyls")]
		[Browsable(false)]
		public PresetVinyl VINYL4 { get; } = new PresetVinyl();

		/// <summary>
		/// Vinyl 5.
		/// </summary>
		[Expandable("Vinyls")]
		[Browsable(false)]
		public PresetVinyl VINYL5 { get; } = new PresetVinyl();

		/// <summary>
		/// Vinyl 6.
		/// </summary>
		[Expandable("Vinyls")]
		[Browsable(false)]
		public PresetVinyl VINYL6 { get; } = new PresetVinyl();

		/// <summary>
		/// Vinyl 7.
		/// </summary>
		[Expandable("Vinyls")]
		[Browsable(false)]
		public PresetVinyl VINYL7 { get; } = new PresetVinyl();

		/// <summary>
		/// Vinyl 8.
		/// </summary>
		[Expandable("Vinyls")]
		[Browsable(false)]
		public PresetVinyl VINYL8 { get; } = new PresetVinyl();

		/// <summary>
		/// Vinyl 9.
		/// </summary>
		[Expandable("Vinyls")]
		[Browsable(false)]
		public PresetVinyl VINYL9 { get; } = new PresetVinyl();

		/// <summary>
		/// Vinyl 10.
		/// </summary>
		[Expandable("Vinyls")]
		[Browsable(false)]
		public PresetVinyl VINYL10 { get; } = new PresetVinyl();

		/// <summary>
		/// Vinyl 11.
		/// </summary>
		[Expandable("Vinyls")]
		[Browsable(false)]
		public PresetVinyl VINYL11 { get; } = new PresetVinyl();

		/// <summary>
		/// Vinyl 12.
		/// </summary>
		[Expandable("Vinyls")]
		[Browsable(false)]
		public PresetVinyl VINYL12 { get; } = new PresetVinyl();

		/// <summary>
		/// Vinyl 13.
		/// </summary>
		[Expandable("Vinyls")]
		[Browsable(false)]
		public PresetVinyl VINYL13 { get; } = new PresetVinyl();

		/// <summary>
		/// Vinyl 14.
		/// </summary>
		[Expandable("Vinyls")]
		[Browsable(false)]
		public PresetVinyl VINYL14 { get; } = new PresetVinyl();

		/// <summary>
		/// Vinyl 15.
		/// </summary>
		[Expandable("Vinyls")]
		[Browsable(false)]
		public PresetVinyl VINYL15 { get; } = new PresetVinyl();

		/// <summary>
		/// Vinyl 16.
		/// </summary>
		[Expandable("Vinyls")]
		[Browsable(false)]
		public PresetVinyl VINYL16 { get; } = new PresetVinyl();

		/// <summary>
		/// Vinyl 17.
		/// </summary>
		[Expandable("Vinyls")]
		[Browsable(false)]
		public PresetVinyl VINYL17 { get; } = new PresetVinyl();

		/// <summary>
		/// Vinyl 18.
		/// </summary>
		[Expandable("Vinyls")]
		[Browsable(false)]
		public PresetVinyl VINYL18 { get; } = new PresetVinyl();

		/// <summary>
		/// Vinyl 19.
		/// </summary>
		[Expandable("Vinyls")]
		[Browsable(false)]
		public PresetVinyl VINYL19 { get; } = new PresetVinyl();

		/// <summary>
		/// Vinyl 20.
		/// </summary>
		[Expandable("Vinyls")]
		[Browsable(false)]
		public PresetVinyl VINYL20 { get; } = new PresetVinyl();

		/// <summary>
		/// Vinyl 21.
		/// </summary>
		[Expandable("Vinyls")]
		[Browsable(false)]
		public PresetVinyl VINYL21 { get; } = new PresetVinyl();

		/// <summary>
		/// Vinyl 22.
		/// </summary>
		[Expandable("Vinyls")]
		[Browsable(false)]
		public PresetVinyl VINYL22 { get; } = new PresetVinyl();

		/// <summary>
		/// Vinyl 23.
		/// </summary>
		[Expandable("Vinyls")]
		[Browsable(false)]
		public PresetVinyl VINYL23 { get; } = new PresetVinyl();

		/// <summary>
		/// Vinyl 24.
		/// </summary>
		[Expandable("Vinyls")]
		[Browsable(false)]
		public PresetVinyl VINYL24 { get; } = new PresetVinyl();

		/// <summary>
		/// Vinyl 25.
		/// </summary>
		[Expandable("Vinyls")]
		[Browsable(false)]
		public PresetVinyl VINYL25 { get; } = new PresetVinyl();

		/// <summary>
		/// Vinyl 26.
		/// </summary>
		[Expandable("Vinyls")]
		[Browsable(false)]
		public PresetVinyl VINYL26 { get; } = new PresetVinyl();

		/// <summary>
		/// Vinyl 27.
		/// </summary>
		[Expandable("Vinyls")]
		[Browsable(false)]
		public PresetVinyl VINYL27 { get; } = new PresetVinyl();

		/// <summary>
		/// Vinyl 28.
		/// </summary>
		[Expandable("Vinyls")]
		[Browsable(false)]
		public PresetVinyl VINYL28 { get; } = new PresetVinyl();

		/// <summary>
		/// Vinyl 29.
		/// </summary>
		[Expandable("Vinyls")]
		[Browsable(false)]
		public PresetVinyl VINYL29 { get; } = new PresetVinyl();

		/// <summary>
		/// Vinyl 30.
		/// </summary>
		[Expandable("Vinyls")]
		[Browsable(false)]
		public PresetVinyl VINYL30 { get; } = new PresetVinyl();

		/// <summary>
		/// Vinyl 31.
		/// </summary>
		[Expandable("Vinyls")]
		[Browsable(false)]
		public PresetVinyl VINYL31 { get; } = new PresetVinyl();

		#endregion

		#region Main

		/// <summary>
		/// Initializes new instance of <see cref="PresetRide"/>.
		/// </summary>
		public PresetRide() { }

		/// <summary>
		/// Initializes new instance of <see cref="PresetRide"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="PresetRideManager"/> to which this instance belongs to.</param>
		public PresetRide(string CName, PresetRideManager manager)
		{
			this.Manager = manager;
			this.CollectionName = CName;
			this.KeyCheck = this.Build?.PresetField ?? 0;
			CName.BinHash();
		}

		/// <summary>
		/// Initializes new instance of <see cref="PresetRide"/>.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		/// <param name="manager"><see cref="PresetRideManager"/> to which this instance belongs to.</param>
		public PresetRide(BinaryReader br, PresetRideManager manager)
		{
			this.Manager = manager;
			this.Disassemble(br);
		}

		#endregion

		#region Methods

		private WorldBuild Build => (this.Manager?.Database as Datamap)?.Build;

		private PresetPaint[] Paints => new[] { this.PAINT1, this.PAINT2, this.PAINT3, this.PAINT4, this.PAINT5, this.PAINT6, this.PAINT7, this.PAINT8 };

		private PresetVinyl[] Vinyls => new[] { this.VINYL1, this.VINYL2, this.VINYL3, this.VINYL4, this.VINYL5, this.VINYL6, this.VINYL7, this.VINYL8, this.VINYL9, this.VINYL10, this.VINYL11, this.VINYL12, this.VINYL13, this.VINYL14, this.VINYL15, this.VINYL16, this.VINYL17, this.VINYL18, this.VINYL19, this.VINYL20, this.VINYL21, this.VINYL22, this.VINYL23, this.VINYL24, this.VINYL25, this.VINYL26, this.VINYL27, this.VINYL28, this.VINYL29, this.VINYL30, this.VINYL31 };

		/// <summary>
		/// Assembles <see cref="PresetRide"/> into a byte array.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write <see cref="PresetRide"/> with.</param>
		public override void Assemble(BinaryWriter bw)
		{
			var build = this.Build;

			bw.Write((long)0);
			bw.WriteNullTermUTF8(this.MODEL, 0x20);
			bw.WriteNullTermUTF8(this._collection_name, 0x20);

			// the vehicle key: the physics profile's hash, scrambled with the build's constants
			var profile = this.PhysicsProfile.VltHash();
			bw.Write(build is null ? profile : ~profile * build.PresetKeyMultiplier);
			bw.Write(this.KeyCheck);

			WriteSlot(bw, this.Base);
			WriteSlot(bw, this.DamageFrontWindow);
			WriteSlot(bw, this.DamageBody);
			WriteSlot(bw, this.DamageCopLights);
			WriteSlot(bw, this.DamageCopSpoiler);
			WriteSlot(bw, this.DamageFrontWheel);
			WriteSlot(bw, this.DamageLeftBrakelight);
			WriteSlot(bw, this.DamageRightBrakelight);
			WriteSlot(bw, this.DamageLeftHeadlight);
			WriteSlot(bw, this.DamageRightHeadlight);
			WriteSlot(bw, this.DamageHood);
			WriteSlot(bw, this.DamageBushguard);
			WriteSlot(bw, this.DamageFrontBumper);
			WriteSlot(bw, this.DamageRightDoor);
			WriteSlot(bw, this.DamageRightRearDoor);
			WriteSlot(bw, this.DamageTrunk);
			WriteSlot(bw, this.DamageRearBumper);
			WriteSlot(bw, this.DamageRearLeftWindow);
			WriteSlot(bw, this.DamageFrontLeftWindow);
			WriteSlot(bw, this.DamageFrontRightWindow);
			WriteSlot(bw, this.DamageRearRightWindow);
			WriteSlot(bw, this.DamageLeftDoor);
			WriteSlot(bw, this.DamageLeftRearDoor);
			WriteSlot(bw, this.Body);
			WriteSlot(bw, this.FrontBrake);
			WriteSlot(bw, this.FrontBrakeRight);
			WriteSlot(bw, this.FrontRotor);
			WriteSlot(bw, this.FrontRotorRight);
			WriteSlot(bw, this.FrontLeftWindow);
			WriteSlot(bw, this.FrontRightWindow);
			WriteSlot(bw, this.FrontWindow);
			WriteSlot(bw, this.Interior);
			WriteSlot(bw, this.LeftBrakelight);
			WriteSlot(bw, this.LeftBrakelightGlass);
			WriteSlot(bw, this.LeftHeadlight);
			WriteSlot(bw, this.LeftHeadlightGlass);
			WriteSlot(bw, this.LeftSideMirror);
			WriteSlot(bw, this.RearBrake);
			WriteSlot(bw, this.RearBrakeRight);
			WriteSlot(bw, this.RearRotor);
			WriteSlot(bw, this.RearRotorRight);
			WriteSlot(bw, this.RearLeftWindow);
			WriteSlot(bw, this.RearRightWindow);
			WriteSlot(bw, this.RearWindow);
			WriteSlot(bw, this.RightBrakelight);
			WriteSlot(bw, this.RightBrakelightGlass);
			WriteSlot(bw, this.RightHeadlight);
			WriteSlot(bw, this.RightHeadlightGlass);
			WriteSlot(bw, this.RightSideMirror);
			WriteSlot(bw, this.Driver);
			WriteSlot(bw, this.Steeringwheel);
			WriteSlot(bw, this.Exhaust);
			WriteSlot(bw, this.SpecialEffect);
			WriteSlot(bw, this.SpecialEffect2);
			WriteSlot(bw, this.SpecialEffect3);
			WriteSlot(bw, this.SpecialEffect4);
			WriteSlot(bw, this.SpecialEffect5);
			WriteSlot(bw, this.SpecialEffect6);
			WriteSlot(bw, this.GameplayEnhancer);
			WriteSlot(bw, this.GameplayEnhancer2);
			WriteSlot(bw, this.Spoiler);
			WriteSlot(bw, this.LoweringKit);
			WriteSlot(bw, this.UniversalSpoilerBase);
			WriteSlot(bw, this.Damage0Front);
			WriteSlot(bw, this.Damage0Frontleft);
			WriteSlot(bw, this.Damage0Frontright);
			WriteSlot(bw, this.Damage0Rear);
			WriteSlot(bw, this.Damage0Rearleft);
			WriteSlot(bw, this.Damage0Rearright);
			WriteSlot(bw, this.Attachment0);
			WriteSlot(bw, this.Attachment1);
			WriteSlot(bw, this.Attachment2);
			WriteSlot(bw, this.Attachment3);
			WriteSlot(bw, this.Attachment4);
			WriteSlot(bw, this.Attachment5);
			WriteSlot(bw, this.Attachment6);
			WriteSlot(bw, this.Attachment7);
			WriteSlot(bw, this.Attachment8);
			WriteSlot(bw, this.Attachment9);
			WriteSlot(bw, this.Attachment10);
			WriteSlot(bw, this.Attachment11);
			WriteSlot(bw, this.Attachment12);
			WriteSlot(bw, this.Attachment13);
			WriteSlot(bw, this.Attachment14);
			WriteSlot(bw, this.Attachment15);
			WriteSlot(bw, this.FrontBumper);
			WriteSlot(bw, this.FrontBumperBadgingSet);
			WriteSlot(bw, this.RearBumper);
			WriteSlot(bw, this.RearBumperBadgingSet);
			WriteSlot(bw, this.Roof);
			WriteSlot(bw, this.RoofScoop);
			WriteSlot(bw, this.Hood);
			WriteSlot(bw, this.Skirt);
			WriteSlot(bw, this.Headlight);
			WriteSlot(bw, this.Brakelight);
			WriteSlot(bw, this.DoorLeft);
			WriteSlot(bw, this.DoorRight);
			WriteSlot(bw, this.FrontWheel);
			WriteSlot(bw, this.RearWheel);
			WriteSlot(bw, this.LicensePlate);
			WriteSlot(bw, this.LicensePlateTexture);
			WriteSlot(bw, this.Neon);
			WriteSlot(bw, this.BodyDoorline);
			WriteSlot(bw, this.WindowCarskinuv);
			WriteSlot(bw, this.DecalFrontWindow);
			WriteSlot(bw, this.DecalRearWindow);
			WriteSlot(bw, this.BasePaint);
			WriteSlot(bw, this.BodyPaintGroup);
			WriteSlot(bw, this.BodyPaintSwatch);
			WriteSlot(bw, this.VinylSpecific);
			WriteSlot(bw, this.VinylGeneric);
			WriteSlot(bw, this.Vectorvinyl);
			WriteSlot(bw, this.PaintRim);
			WriteSlot(bw, this.WheelPaintGroup);
			WriteSlot(bw, this.WheelPaintSwatch);
			WriteSlot(bw, this.VinylColour);
			WriteSlot(bw, this.DecalFrontWindowTex0);
			WriteSlot(bw, this.DecalRearWindowTex0);
			WriteSlot(bw, this.WindowTint);
			WriteSlot(bw, this.CustomHud);
			WriteSlot(bw, this.Cv);
			WriteSlot(bw, this.Misc);
			WriteSlot(bw, this.IntegratedKit);

			foreach (var paint in this.Paints) bw.Write((byte)(paint.IsSet == eBoolean.True ? 1 : 0));
			foreach (var paint in this.Paints) paint.Write(bw);
			bw.Write(this._blank);

			bw.Write(this.PerformancePart1.VltHash());
			bw.Write(this.PerformancePart2.VltHash());
			bw.Write(this.PerformancePart3.VltHash());
			bw.Write(this.PerformancePart4.VltHash());
			bw.Write(this.PerformancePart5.VltHash());
			bw.Write(this.PerformancePart6.VltHash());
			bw.Write(this.PerformancePart7.VltHash());

			bw.Write(this.SkillModSlotCount);
			bw.Write(this.SkillMod1.VltHash());
			bw.Write(this.SkillMod2.VltHash());
			bw.Write(this.SkillMod3.VltHash());
			bw.Write(this.SkillMod4.VltHash());
			bw.Write(this.SkillMod5.VltHash());
			bw.Write(this.SkillMod6.VltHash());
			bw.Write((byte)this.SkillModFixed1);
			bw.Write((byte)this.SkillModFixed2);
			bw.Write((byte)this.SkillModFixed3);
			bw.Write((byte)this.SkillModFixed4);
			bw.Write((byte)this.SkillModFixed5);
			bw.Write((byte)this.SkillModFixed6);
			bw.Write(this._fixedPadding);

			foreach (var vinyl in this.Vinyls) vinyl.Write(bw);
			bw.Write(this._end);
		}

		/// <summary>
		/// Disassembles array into <see cref="PresetRide"/> properties.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read <see cref="PresetRide"/> with.</param>
		public override void Disassemble(BinaryReader br)
		{
			var build = this.Build;

			br.BaseStream.Position += 8;
			this.MODEL = br.ReadNullTermUTF8(0x20);
			this._collection_name = br.ReadNullTermUTF8(0x20);

			var key = br.ReadUInt32();
			var profile = build is null ? key : ~(key * build.PresetKeyInverse);
			this.PhysicsProfile = profile.VltString(LookupReturn.EMPTY);
			this.KeyCheck = br.ReadUInt32();

			this.Base = ReadSlot(br);
			this.DamageFrontWindow = ReadSlot(br);
			this.DamageBody = ReadSlot(br);
			this.DamageCopLights = ReadSlot(br);
			this.DamageCopSpoiler = ReadSlot(br);
			this.DamageFrontWheel = ReadSlot(br);
			this.DamageLeftBrakelight = ReadSlot(br);
			this.DamageRightBrakelight = ReadSlot(br);
			this.DamageLeftHeadlight = ReadSlot(br);
			this.DamageRightHeadlight = ReadSlot(br);
			this.DamageHood = ReadSlot(br);
			this.DamageBushguard = ReadSlot(br);
			this.DamageFrontBumper = ReadSlot(br);
			this.DamageRightDoor = ReadSlot(br);
			this.DamageRightRearDoor = ReadSlot(br);
			this.DamageTrunk = ReadSlot(br);
			this.DamageRearBumper = ReadSlot(br);
			this.DamageRearLeftWindow = ReadSlot(br);
			this.DamageFrontLeftWindow = ReadSlot(br);
			this.DamageFrontRightWindow = ReadSlot(br);
			this.DamageRearRightWindow = ReadSlot(br);
			this.DamageLeftDoor = ReadSlot(br);
			this.DamageLeftRearDoor = ReadSlot(br);
			this.Body = ReadSlot(br);
			this.FrontBrake = ReadSlot(br);
			this.FrontBrakeRight = ReadSlot(br);
			this.FrontRotor = ReadSlot(br);
			this.FrontRotorRight = ReadSlot(br);
			this.FrontLeftWindow = ReadSlot(br);
			this.FrontRightWindow = ReadSlot(br);
			this.FrontWindow = ReadSlot(br);
			this.Interior = ReadSlot(br);
			this.LeftBrakelight = ReadSlot(br);
			this.LeftBrakelightGlass = ReadSlot(br);
			this.LeftHeadlight = ReadSlot(br);
			this.LeftHeadlightGlass = ReadSlot(br);
			this.LeftSideMirror = ReadSlot(br);
			this.RearBrake = ReadSlot(br);
			this.RearBrakeRight = ReadSlot(br);
			this.RearRotor = ReadSlot(br);
			this.RearRotorRight = ReadSlot(br);
			this.RearLeftWindow = ReadSlot(br);
			this.RearRightWindow = ReadSlot(br);
			this.RearWindow = ReadSlot(br);
			this.RightBrakelight = ReadSlot(br);
			this.RightBrakelightGlass = ReadSlot(br);
			this.RightHeadlight = ReadSlot(br);
			this.RightHeadlightGlass = ReadSlot(br);
			this.RightSideMirror = ReadSlot(br);
			this.Driver = ReadSlot(br);
			this.Steeringwheel = ReadSlot(br);
			this.Exhaust = ReadSlot(br);
			this.SpecialEffect = ReadSlot(br);
			this.SpecialEffect2 = ReadSlot(br);
			this.SpecialEffect3 = ReadSlot(br);
			this.SpecialEffect4 = ReadSlot(br);
			this.SpecialEffect5 = ReadSlot(br);
			this.SpecialEffect6 = ReadSlot(br);
			this.GameplayEnhancer = ReadSlot(br);
			this.GameplayEnhancer2 = ReadSlot(br);
			this.Spoiler = ReadSlot(br);
			this.LoweringKit = ReadSlot(br);
			this.UniversalSpoilerBase = ReadSlot(br);
			this.Damage0Front = ReadSlot(br);
			this.Damage0Frontleft = ReadSlot(br);
			this.Damage0Frontright = ReadSlot(br);
			this.Damage0Rear = ReadSlot(br);
			this.Damage0Rearleft = ReadSlot(br);
			this.Damage0Rearright = ReadSlot(br);
			this.Attachment0 = ReadSlot(br);
			this.Attachment1 = ReadSlot(br);
			this.Attachment2 = ReadSlot(br);
			this.Attachment3 = ReadSlot(br);
			this.Attachment4 = ReadSlot(br);
			this.Attachment5 = ReadSlot(br);
			this.Attachment6 = ReadSlot(br);
			this.Attachment7 = ReadSlot(br);
			this.Attachment8 = ReadSlot(br);
			this.Attachment9 = ReadSlot(br);
			this.Attachment10 = ReadSlot(br);
			this.Attachment11 = ReadSlot(br);
			this.Attachment12 = ReadSlot(br);
			this.Attachment13 = ReadSlot(br);
			this.Attachment14 = ReadSlot(br);
			this.Attachment15 = ReadSlot(br);
			this.FrontBumper = ReadSlot(br);
			this.FrontBumperBadgingSet = ReadSlot(br);
			this.RearBumper = ReadSlot(br);
			this.RearBumperBadgingSet = ReadSlot(br);
			this.Roof = ReadSlot(br);
			this.RoofScoop = ReadSlot(br);
			this.Hood = ReadSlot(br);
			this.Skirt = ReadSlot(br);
			this.Headlight = ReadSlot(br);
			this.Brakelight = ReadSlot(br);
			this.DoorLeft = ReadSlot(br);
			this.DoorRight = ReadSlot(br);
			this.FrontWheel = ReadSlot(br);
			this.RearWheel = ReadSlot(br);
			this.LicensePlate = ReadSlot(br);
			this.LicensePlateTexture = ReadSlot(br);
			this.Neon = ReadSlot(br);
			this.BodyDoorline = ReadSlot(br);
			this.WindowCarskinuv = ReadSlot(br);
			this.DecalFrontWindow = ReadSlot(br);
			this.DecalRearWindow = ReadSlot(br);
			this.BasePaint = ReadSlot(br);
			this.BodyPaintGroup = ReadSlot(br);
			this.BodyPaintSwatch = ReadSlot(br);
			this.VinylSpecific = ReadSlot(br);
			this.VinylGeneric = ReadSlot(br);
			this.Vectorvinyl = ReadSlot(br);
			this.PaintRim = ReadSlot(br);
			this.WheelPaintGroup = ReadSlot(br);
			this.WheelPaintSwatch = ReadSlot(br);
			this.VinylColour = ReadSlot(br);
			this.DecalFrontWindowTex0 = ReadSlot(br);
			this.DecalRearWindowTex0 = ReadSlot(br);
			this.WindowTint = ReadSlot(br);
			this.CustomHud = ReadSlot(br);
			this.Cv = ReadSlot(br);
			this.Misc = ReadSlot(br);
			this.IntegratedKit = ReadSlot(br);

			foreach (var paint in this.Paints) paint.IsSet = br.ReadByte() != 0 ? eBoolean.True : eBoolean.False;
			foreach (var paint in this.Paints) paint.Read(br);
			br.Read(this._blank, 0, this._blank.Length);

			this.PerformancePart1 = br.ReadUInt32().VltString(LookupReturn.EMPTY);
			this.PerformancePart2 = br.ReadUInt32().VltString(LookupReturn.EMPTY);
			this.PerformancePart3 = br.ReadUInt32().VltString(LookupReturn.EMPTY);
			this.PerformancePart4 = br.ReadUInt32().VltString(LookupReturn.EMPTY);
			this.PerformancePart5 = br.ReadUInt32().VltString(LookupReturn.EMPTY);
			this.PerformancePart6 = br.ReadUInt32().VltString(LookupReturn.EMPTY);
			this.PerformancePart7 = br.ReadUInt32().VltString(LookupReturn.EMPTY);

			this.SkillModSlotCount = br.ReadInt32();
			this.SkillMod1 = br.ReadUInt32().VltString(LookupReturn.EMPTY);
			this.SkillMod2 = br.ReadUInt32().VltString(LookupReturn.EMPTY);
			this.SkillMod3 = br.ReadUInt32().VltString(LookupReturn.EMPTY);
			this.SkillMod4 = br.ReadUInt32().VltString(LookupReturn.EMPTY);
			this.SkillMod5 = br.ReadUInt32().VltString(LookupReturn.EMPTY);
			this.SkillMod6 = br.ReadUInt32().VltString(LookupReturn.EMPTY);
			this.SkillModFixed1 = (eBoolean)br.ReadByte();
			this.SkillModFixed2 = (eBoolean)br.ReadByte();
			this.SkillModFixed3 = (eBoolean)br.ReadByte();
			this.SkillModFixed4 = (eBoolean)br.ReadByte();
			this.SkillModFixed5 = (eBoolean)br.ReadByte();
			this.SkillModFixed6 = (eBoolean)br.ReadByte();
			br.Read(this._fixedPadding, 0, 2);

			foreach (var vinyl in this.Vinyls) vinyl.Read(br);
			br.Read(this._end, 0, this._end.Length);
		}

		// an empty slot is 0xFFFFFFFF in the game's files; 0 never is, and is kept as a hash if it shows up
		private static string ReadSlot(BinaryReader br)
		{
			var key = br.ReadUInt32();
			return key == 0xFFFFFFFF ? String.Empty : key == 0 ? "0x00000000" : key.BinString(LookupReturn.EMPTY);
		}

		private static void WriteSlot(BinaryWriter bw, string part) =>
			bw.Write(String.IsNullOrEmpty(part) ? 0xFFFFFFFF : part.BinHash());

		/// <summary>
		/// Casts all attributes from this object to another one.
		/// </summary>
		/// <param name="CName">CollectionName of the new created object.</param>
		/// <returns>Memory casted copy of the object.</returns>
		public override Collectable MemoryCast(string CName)
		{
			var result = new PresetRide(CName, this.Manager);
			base.MemoryCast(this, result);
			this._blank.CopyTo(result._blank, 0);
			this._end.CopyTo(result._end, 0);
			this._fixedPadding.CopyTo(result._fixedPadding, 0);
			return result;
		}

		/// <summary>
		/// Returns CollectionName, BinKey and GameSTR of this <see cref="PresetRide"/> as a string value.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString()
		{
			return $"Collection Name: {this.CollectionName} | " +
				   $"BinKey: {this.BinKey:X8} | Game: {this.GameSTR}";
		}

		#endregion

		#region Serialization

		/// <summary>
		/// Serializes instance into a byte array and stores it in the file provided: the preset as the game has it.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public override void Serialize(BinaryWriter bw)
		{
			byte[] array;
			using (var ms = new MemoryStream(BaseClassSize))
			using (var writer = new BinaryWriter(ms))
			{

				this.Assemble(writer);
				array = ms.ToArray();

			}

			array = Interop.Compress(array, LZCompressionType.RAWW);

			var header = new SerializationHeader(array.Length, this.GameINT, this.Manager.Name);
			header.Write(bw);
			bw.Write(array.Length);
			bw.Write(array);
		}

		/// <summary>
		/// Deserializes byte array into an instance by loading data from the file provided.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public override void Deserialize(BinaryReader br)
		{
			int size = br.ReadInt32();
			var array = br.ReadBytes(size);

			array = Interop.Decompress(array);

			using var ms = new MemoryStream(array);
			using var reader = new BinaryReader(ms);

			this.Disassemble(reader);
		}

		#endregion
	}
}
