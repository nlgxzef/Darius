namespace Nikki.Support.Underground2.Parts.PerformanceParts
{
	/// <summary>
	/// Performance parts of Underground 2, in the order of the game's PerfPartNames table. The value is the bit
	/// index in <see cref="PerformanceConfigEntry"/> and RidePhysicsInfo::mUpgrades.PerfPartInstalled.
	/// </summary>
	public enum ePhysicsPerformanceParts : int
	{
		/// <summary>
		/// No part.
		/// </summary>
		PERF_PART_UNSPECIFIED = -1,

		/// <summary>
		/// Performance part 0 (PERF_PART_WT_REMOVE_REAR_SEATS).
		/// </summary>
		PERF_PART_WT_REMOVE_REAR_SEATS = 0x00,

		/// <summary>
		/// Performance part 1 (PERF_PART_WT_REMOVE_INTERIOR_PANELS).
		/// </summary>
		PERF_PART_WT_REMOVE_INTERIOR_PANELS = 0x01,

		/// <summary>
		/// Performance part 2 (PERF_PART_WT_LIGHTWEIGHT_WINDOWS).
		/// </summary>
		PERF_PART_WT_LIGHTWEIGHT_WINDOWS = 0x02,

		/// <summary>
		/// Performance part 3 (PERF_PART_WT_LIGHTWEIGHT_SEATS).
		/// </summary>
		PERF_PART_WT_LIGHTWEIGHT_SEATS = 0x03,

		/// <summary>
		/// Performance part 4 (PERF_PART_WT_LIGHTWEIGHT_DOORS).
		/// </summary>
		PERF_PART_WT_LIGHTWEIGHT_DOORS = 0x04,

		/// <summary>
		/// Performance part 5 (PERF_PART_WT_FOAM_FILLED_INTERIOR).
		/// </summary>
		PERF_PART_WT_FOAM_FILLED_INTERIOR = 0x05,

		/// <summary>
		/// Performance part 6 (PERF_PART_TR_SHORT_THROW_SHIFT_KIT).
		/// </summary>
		PERF_PART_TR_SHORT_THROW_SHIFT_KIT = 0x06,

		/// <summary>
		/// Performance part 7 (PERF_PART_TR_LIGHT_FLYWHEEL).
		/// </summary>
		PERF_PART_TR_LIGHT_FLYWHEEL = 0x07,

		/// <summary>
		/// Performance part 8 (PERF_PART_TR_DIFFERENTIAL).
		/// </summary>
		PERF_PART_TR_DIFFERENTIAL = 0x08,

		/// <summary>
		/// Performance part 9 (PERF_PART_TR_LIMITED_SLIP_DIFFERENTIAL).
		/// </summary>
		PERF_PART_TR_LIMITED_SLIP_DIFFERENTIAL = 0x09,

		/// <summary>
		/// Performance part 10 (PERF_PART_TR_HIGH_PERFORMANCE_CLUTCH).
		/// </summary>
		PERF_PART_TR_HIGH_PERFORMANCE_CLUTCH = 0x0A,

		/// <summary>
		/// Performance part 11 (PERF_PART_TR_6_SPEED_TRANSMISSION).
		/// </summary>
		PERF_PART_TR_6_SPEED_TRANSMISSION = 0x0B,

		/// <summary>
		/// Performance part 12 (PERF_PART_NO_DRY_SHOT_OF_NITROUS).
		/// </summary>
		PERF_PART_NO_DRY_SHOT_OF_NITROUS = 0x0C,

		/// <summary>
		/// Performance part 13 (PERF_PART_NO_WET_SHOT_OF_NITROUS).
		/// </summary>
		PERF_PART_NO_WET_SHOT_OF_NITROUS = 0x0D,

		/// <summary>
		/// Performance part 14 (PERF_PART_NO_DIRECT_PORT_NITROUS_OXIDE).
		/// </summary>
		PERF_PART_NO_DIRECT_PORT_NITROUS_OXIDE = 0x0E,

		/// <summary>
		/// Performance part 15 (PERF_PART_EN_MUFFLER).
		/// </summary>
		PERF_PART_EN_MUFFLER = 0x0F,

		/// <summary>
		/// Performance part 16 (PERF_PART_EN_COLD_AIR_INTAKE_SYSTEM).
		/// </summary>
		PERF_PART_EN_COLD_AIR_INTAKE_SYSTEM = 0x10,

		/// <summary>
		/// Performance part 17 (PERF_PART_EN_REPLACE_HEADERS).
		/// </summary>
		PERF_PART_EN_REPLACE_HEADERS = 0x11,

		/// <summary>
		/// Performance part 18 (PERF_PART_EN_MILD_CAMSHAFT_AND_CAM_GEARS).
		/// </summary>
		PERF_PART_EN_MILD_CAMSHAFT_AND_CAM_GEARS = 0x12,

		/// <summary>
		/// Performance part 19 (PERF_PART_EN_CAT_BACK_EXHAUST_SYSTEM).
		/// </summary>
		PERF_PART_EN_CAT_BACK_EXHAUST_SYSTEM = 0x13,

		/// <summary>
		/// Performance part 20 (PERF_PART_EN_HIGH_FLOW_INTAKE_MANIFOLD).
		/// </summary>
		PERF_PART_EN_HIGH_FLOW_INTAKE_MANIFOLD = 0x14,

		/// <summary>
		/// Performance part 21 (PERF_PART_EN_LARGER_DIAMETER_DOWNPIPE).
		/// </summary>
		PERF_PART_EN_LARGER_DIAMETER_DOWNPIPE = 0x15,

		/// <summary>
		/// Performance part 22 (PERF_PART_EN_RACING_CAMSHAFT_AND_GEARS).
		/// </summary>
		PERF_PART_EN_RACING_CAMSHAFT_AND_GEARS = 0x16,

		/// <summary>
		/// Performance part 23 (PERF_PART_EN_PORT_AND_POLISH_HEADS).
		/// </summary>
		PERF_PART_EN_PORT_AND_POLISH_HEADS = 0x17,

		/// <summary>
		/// Performance part 24 (PERF_PART_EN_BLUEPRINT_THE_BLOCK).
		/// </summary>
		PERF_PART_EN_BLUEPRINT_THE_BLOCK = 0x18,

		/// <summary>
		/// Performance part 25 (PERF_PART_EN_HIGH_FLOW_HEADERS).
		/// </summary>
		PERF_PART_EN_HIGH_FLOW_HEADERS = 0x19,

		/// <summary>
		/// Performance part 26 (PERF_PART_TU_STAGE_1_TURBO_KIT).
		/// </summary>
		PERF_PART_TU_STAGE_1_TURBO_KIT = 0x1A,

		/// <summary>
		/// Performance part 27 (PERF_PART_TU_STAGE_2_TURBO_KIT).
		/// </summary>
		PERF_PART_TU_STAGE_2_TURBO_KIT = 0x1B,

		/// <summary>
		/// Performance part 28 (PERF_PART_TU_STAGE_3_TURBO_KIT).
		/// </summary>
		PERF_PART_TU_STAGE_3_TURBO_KIT = 0x1C,

		/// <summary>
		/// Performance part 29 (PERF_PART_SU_SPORT_SPRINGS_AND_SHOCKS).
		/// </summary>
		PERF_PART_SU_SPORT_SPRINGS_AND_SHOCKS = 0x1D,

		/// <summary>
		/// Performance part 30 (PERF_PART_SU_STRUT_TOWER_BAR).
		/// </summary>
		PERF_PART_SU_STRUT_TOWER_BAR = 0x1E,

		/// <summary>
		/// Performance part 31 (PERF_PART_SU_PERFORMANCE_SPRINGS_AND_SHOCKS).
		/// </summary>
		PERF_PART_SU_PERFORMANCE_SPRINGS_AND_SHOCKS = 0x1F,

		/// <summary>
		/// Performance part 32 (PERF_PART_SU_FRONT_AND_REAR_SWAY_BARS).
		/// </summary>
		PERF_PART_SU_FRONT_AND_REAR_SWAY_BARS = 0x20,

		/// <summary>
		/// Performance part 33 (PERF_PART_SU_FRONT_AND_REAR_TIE_BARS).
		/// </summary>
		PERF_PART_SU_FRONT_AND_REAR_TIE_BARS = 0x21,

		/// <summary>
		/// Performance part 34 (PERF_PART_SU_UPGRADE_BUSHINGS).
		/// </summary>
		PERF_PART_SU_UPGRADE_BUSHINGS = 0x22,

		/// <summary>
		/// Performance part 35 (PERF_PART_SU_COIL_OVER_SUSPENSION_SYSTEM).
		/// </summary>
		PERF_PART_SU_COIL_OVER_SUSPENSION_SYSTEM = 0x23,

		/// <summary>
		/// Performance part 36 (PERF_PART_SU_CAMBER_KIT).
		/// </summary>
		PERF_PART_SU_CAMBER_KIT = 0x24,

		/// <summary>
		/// Performance part 37 (PERF_PART_SU_LARGE_DIAMETER_SWAY_BARS).
		/// </summary>
		PERF_PART_SU_LARGE_DIAMETER_SWAY_BARS = 0x25,

		/// <summary>
		/// Performance part 38 (PERF_PART_BR_STREET_COMPOUND_BRAKE_PADS).
		/// </summary>
		PERF_PART_BR_STREET_COMPOUND_BRAKE_PADS = 0x26,

		/// <summary>
		/// Performance part 39 (PERF_PART_BR_STEEL_BRAIDED_BRAKE_LINES).
		/// </summary>
		PERF_PART_BR_STEEL_BRAIDED_BRAKE_LINES = 0x27,

		/// <summary>
		/// Performance part 40 (PERF_PART_BR_CROSS_DRILLED_ROTORS).
		/// </summary>
		PERF_PART_BR_CROSS_DRILLED_ROTORS = 0x28,

		/// <summary>
		/// Performance part 41 (PERF_PART_BR_LARGE_DIAMETER_ROTORS).
		/// </summary>
		PERF_PART_BR_LARGE_DIAMETER_ROTORS = 0x29,

		/// <summary>
		/// Performance part 42 (PERF_PART_BR_RACE_COMPOUND_BRAKE_PADS).
		/// </summary>
		PERF_PART_BR_RACE_COMPOUND_BRAKE_PADS = 0x2A,

		/// <summary>
		/// Performance part 43 (PERF_PART_BR_CROSS_DRILLED_AND_SLOTTED_ROTORS).
		/// </summary>
		PERF_PART_BR_CROSS_DRILLED_AND_SLOTTED_ROTORS = 0x2B,

		/// <summary>
		/// Performance part 44 (PERF_PART_BR_6_PISTON_RACING_CALIPERS).
		/// </summary>
		PERF_PART_BR_6_PISTON_RACING_CALIPERS = 0x2C,

		/// <summary>
		/// Performance part 45 (PERF_PART_EC_REMOVE_SPEED_LIMITER).
		/// </summary>
		PERF_PART_EC_REMOVE_SPEED_LIMITER = 0x2D,

		/// <summary>
		/// Performance part 46 (PERF_PART_EC_PERFORMANCE_CHIP).
		/// </summary>
		PERF_PART_EC_PERFORMANCE_CHIP = 0x2E,

		/// <summary>
		/// Performance part 47 (PERF_PART_EC_HIGH_FLOW_FUEL_PUMP).
		/// </summary>
		PERF_PART_EC_HIGH_FLOW_FUEL_PUMP = 0x2F,

		/// <summary>
		/// Performance part 48 (PERF_PART_EC_FUEL_PRESSURE_REGULATOR).
		/// </summary>
		PERF_PART_EC_FUEL_PRESSURE_REGULATOR = 0x30,

		/// <summary>
		/// Performance part 49 (PERF_PART_EC_FUEL_RAIL).
		/// </summary>
		PERF_PART_EC_FUEL_RAIL = 0x31,

		/// <summary>
		/// Performance part 50 (PERF_PART_EC_FUEL_FILTER).
		/// </summary>
		PERF_PART_EC_FUEL_FILTER = 0x32,

		/// <summary>
		/// Performance part 51 (PERF_PART_EC_ENGINE_MANAGEMENT_UNIT).
		/// </summary>
		PERF_PART_EC_ENGINE_MANAGEMENT_UNIT = 0x33,

		/// <summary>
		/// Performance part 52 (PERF_PART_EC_FUEL_INJECTORS).
		/// </summary>
		PERF_PART_EC_FUEL_INJECTORS = 0x34,

		/// <summary>
		/// Performance part 53 (PERF_PART_TI_STREET_PERFORMANCE_TIRES).
		/// </summary>
		PERF_PART_TI_STREET_PERFORMANCE_TIRES = 0x35,

		/// <summary>
		/// Performance part 54 (PERF_PART_TI_PRO_PERFORMANCE_TIRES).
		/// </summary>
		PERF_PART_TI_PRO_PERFORMANCE_TIRES = 0x36,

		/// <summary>
		/// Performance part 55 (PERF_PART_TI_EXTREME_PERFORMANCE_TIRES).
		/// </summary>
		PERF_PART_TI_EXTREME_PERFORMANCE_TIRES = 0x37,

		/// <summary>
		/// Performance part 56 (PERF_PART_AE_FRONT_BUMPER_L1).
		/// </summary>
		PERF_PART_AE_FRONT_BUMPER_L1 = 0x38,

		/// <summary>
		/// Performance part 57 (PERF_PART_AE_FRONT_BUMPER_L2).
		/// </summary>
		PERF_PART_AE_FRONT_BUMPER_L2 = 0x39,

		/// <summary>
		/// Performance part 58 (PERF_PART_AE_FRONT_BUMPER_L3).
		/// </summary>
		PERF_PART_AE_FRONT_BUMPER_L3 = 0x3A,

		/// <summary>
		/// Performance part 59 (PERF_PART_AE_SIDESKIRTS_L1).
		/// </summary>
		PERF_PART_AE_SIDESKIRTS_L1 = 0x3B,

		/// <summary>
		/// Performance part 60 (PERF_PART_AE_SIDESKIRTS_L2).
		/// </summary>
		PERF_PART_AE_SIDESKIRTS_L2 = 0x3C,

		/// <summary>
		/// Performance part 61 (PERF_PART_AE_SIDESKIRTS_L3).
		/// </summary>
		PERF_PART_AE_SIDESKIRTS_L3 = 0x3D,

		/// <summary>
		/// Performance part 62 (PERF_PART_AE_REAR_BUMPER_L1).
		/// </summary>
		PERF_PART_AE_REAR_BUMPER_L1 = 0x3E,

		/// <summary>
		/// Performance part 63 (PERF_PART_AE_REAR_BUMPER_L2).
		/// </summary>
		PERF_PART_AE_REAR_BUMPER_L2 = 0x3F,

		/// <summary>
		/// Performance part 64 (PERF_PART_AE_REAR_BUMPER_L3).
		/// </summary>
		PERF_PART_AE_REAR_BUMPER_L3 = 0x40,

		/// <summary>
		/// Performance part 65 (PERF_PART_AE_SPOILER_L1).
		/// </summary>
		PERF_PART_AE_SPOILER_L1 = 0x41,

		/// <summary>
		/// Performance part 66 (PERF_PART_AE_SPOILER_L2).
		/// </summary>
		PERF_PART_AE_SPOILER_L2 = 0x42,

		/// <summary>
		/// Performance part 67 (PERF_PART_AE_SPOILER_L3).
		/// </summary>
		PERF_PART_AE_SPOILER_L3 = 0x43,

		/// <summary>
		/// Number of performance parts.
		/// </summary>
		PERF_PART_NUM_PERF_PARTS = 0x44,
	}
}
