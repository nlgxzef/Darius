using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.Underground2.Parts.PerformanceParts
{
	/// <summary>
	/// One opponent setup of a car (PerformanceConfig, 0x10 bytes): a performance score and the performance
	/// parts installed when RidePhysicsInfo::MatchPerformance picks it.
	/// </summary>
	public class PerformanceConfigEntry : SubPart
	{
		private readonly byte[] _parts = new byte[9];

		// Padding at 0x0E. The game never reads it, but some retail entries have junk here, so it is kept as is.
		private ushort _padding0E;

		/// <summary>
		/// Size of one entry in the data.
		/// </summary>
		public const int SizeOf = 0x10;

		/// <summary>
		/// Performance score of this setup. Tables are sorted by this value, lowest first.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		public float PerformanceMeasure { get; set; }

		/// <summary>
		/// Byte at 0x04. The game never reads it; retail data has 0 or 1, and junk in the first entry.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		public byte Unknown04 { get; set; }


		/// <summary>
		/// Installs PERF_PART_WT_REMOVE_REAR_SEATS (bit 0).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean WT_REMOVE_REAR_SEATS { get => this.Get(0); set => this.Set(0, value); }

		/// <summary>
		/// Installs PERF_PART_WT_REMOVE_INTERIOR_PANELS (bit 1).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean WT_REMOVE_INTERIOR_PANELS { get => this.Get(1); set => this.Set(1, value); }

		/// <summary>
		/// Installs PERF_PART_WT_LIGHTWEIGHT_WINDOWS (bit 2).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean WT_LIGHTWEIGHT_WINDOWS { get => this.Get(2); set => this.Set(2, value); }

		/// <summary>
		/// Installs PERF_PART_WT_LIGHTWEIGHT_SEATS (bit 3).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean WT_LIGHTWEIGHT_SEATS { get => this.Get(3); set => this.Set(3, value); }

		/// <summary>
		/// Installs PERF_PART_WT_LIGHTWEIGHT_DOORS (bit 4).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean WT_LIGHTWEIGHT_DOORS { get => this.Get(4); set => this.Set(4, value); }

		/// <summary>
		/// Installs PERF_PART_WT_FOAM_FILLED_INTERIOR (bit 5).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean WT_FOAM_FILLED_INTERIOR { get => this.Get(5); set => this.Set(5, value); }

		/// <summary>
		/// Installs PERF_PART_TR_SHORT_THROW_SHIFT_KIT (bit 6).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean TR_SHORT_THROW_SHIFT_KIT { get => this.Get(6); set => this.Set(6, value); }

		/// <summary>
		/// Installs PERF_PART_TR_LIGHT_FLYWHEEL (bit 7).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean TR_LIGHT_FLYWHEEL { get => this.Get(7); set => this.Set(7, value); }

		/// <summary>
		/// Installs PERF_PART_TR_DIFFERENTIAL (bit 8).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean TR_DIFFERENTIAL { get => this.Get(8); set => this.Set(8, value); }

		/// <summary>
		/// Installs PERF_PART_TR_LIMITED_SLIP_DIFFERENTIAL (bit 9).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean TR_LIMITED_SLIP_DIFFERENTIAL { get => this.Get(9); set => this.Set(9, value); }

		/// <summary>
		/// Installs PERF_PART_TR_HIGH_PERFORMANCE_CLUTCH (bit 10).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean TR_HIGH_PERFORMANCE_CLUTCH { get => this.Get(10); set => this.Set(10, value); }

		/// <summary>
		/// Installs PERF_PART_TR_6_SPEED_TRANSMISSION (bit 11).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean TR_6_SPEED_TRANSMISSION { get => this.Get(11); set => this.Set(11, value); }

		/// <summary>
		/// Installs PERF_PART_NO_DRY_SHOT_OF_NITROUS (bit 12).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean NO_DRY_SHOT_OF_NITROUS { get => this.Get(12); set => this.Set(12, value); }

		/// <summary>
		/// Installs PERF_PART_NO_WET_SHOT_OF_NITROUS (bit 13).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean NO_WET_SHOT_OF_NITROUS { get => this.Get(13); set => this.Set(13, value); }

		/// <summary>
		/// Installs PERF_PART_NO_DIRECT_PORT_NITROUS_OXIDE (bit 14).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean NO_DIRECT_PORT_NITROUS_OXIDE { get => this.Get(14); set => this.Set(14, value); }

		/// <summary>
		/// Installs PERF_PART_EN_MUFFLER (bit 15).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean EN_MUFFLER { get => this.Get(15); set => this.Set(15, value); }

		/// <summary>
		/// Installs PERF_PART_EN_COLD_AIR_INTAKE_SYSTEM (bit 16).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean EN_COLD_AIR_INTAKE_SYSTEM { get => this.Get(16); set => this.Set(16, value); }

		/// <summary>
		/// Installs PERF_PART_EN_REPLACE_HEADERS (bit 17).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean EN_REPLACE_HEADERS { get => this.Get(17); set => this.Set(17, value); }

		/// <summary>
		/// Installs PERF_PART_EN_MILD_CAMSHAFT_AND_CAM_GEARS (bit 18).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean EN_MILD_CAMSHAFT_AND_CAM_GEARS { get => this.Get(18); set => this.Set(18, value); }

		/// <summary>
		/// Installs PERF_PART_EN_CAT_BACK_EXHAUST_SYSTEM (bit 19).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean EN_CAT_BACK_EXHAUST_SYSTEM { get => this.Get(19); set => this.Set(19, value); }

		/// <summary>
		/// Installs PERF_PART_EN_HIGH_FLOW_INTAKE_MANIFOLD (bit 20).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean EN_HIGH_FLOW_INTAKE_MANIFOLD { get => this.Get(20); set => this.Set(20, value); }

		/// <summary>
		/// Installs PERF_PART_EN_LARGER_DIAMETER_DOWNPIPE (bit 21).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean EN_LARGER_DIAMETER_DOWNPIPE { get => this.Get(21); set => this.Set(21, value); }

		/// <summary>
		/// Installs PERF_PART_EN_RACING_CAMSHAFT_AND_GEARS (bit 22).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean EN_RACING_CAMSHAFT_AND_GEARS { get => this.Get(22); set => this.Set(22, value); }

		/// <summary>
		/// Installs PERF_PART_EN_PORT_AND_POLISH_HEADS (bit 23).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean EN_PORT_AND_POLISH_HEADS { get => this.Get(23); set => this.Set(23, value); }

		/// <summary>
		/// Installs PERF_PART_EN_BLUEPRINT_THE_BLOCK (bit 24).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean EN_BLUEPRINT_THE_BLOCK { get => this.Get(24); set => this.Set(24, value); }

		/// <summary>
		/// Installs PERF_PART_EN_HIGH_FLOW_HEADERS (bit 25).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean EN_HIGH_FLOW_HEADERS { get => this.Get(25); set => this.Set(25, value); }

		/// <summary>
		/// Installs PERF_PART_TU_STAGE_1_TURBO_KIT (bit 26).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean TU_STAGE_1_TURBO_KIT { get => this.Get(26); set => this.Set(26, value); }

		/// <summary>
		/// Installs PERF_PART_TU_STAGE_2_TURBO_KIT (bit 27).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean TU_STAGE_2_TURBO_KIT { get => this.Get(27); set => this.Set(27, value); }

		/// <summary>
		/// Installs PERF_PART_TU_STAGE_3_TURBO_KIT (bit 28).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean TU_STAGE_3_TURBO_KIT { get => this.Get(28); set => this.Set(28, value); }

		/// <summary>
		/// Installs PERF_PART_SU_SPORT_SPRINGS_AND_SHOCKS (bit 29).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean SU_SPORT_SPRINGS_AND_SHOCKS { get => this.Get(29); set => this.Set(29, value); }

		/// <summary>
		/// Installs PERF_PART_SU_STRUT_TOWER_BAR (bit 30).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean SU_STRUT_TOWER_BAR { get => this.Get(30); set => this.Set(30, value); }

		/// <summary>
		/// Installs PERF_PART_SU_PERFORMANCE_SPRINGS_AND_SHOCKS (bit 31).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean SU_PERFORMANCE_SPRINGS_AND_SHOCKS { get => this.Get(31); set => this.Set(31, value); }

		/// <summary>
		/// Installs PERF_PART_SU_FRONT_AND_REAR_SWAY_BARS (bit 32).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean SU_FRONT_AND_REAR_SWAY_BARS { get => this.Get(32); set => this.Set(32, value); }

		/// <summary>
		/// Installs PERF_PART_SU_FRONT_AND_REAR_TIE_BARS (bit 33).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean SU_FRONT_AND_REAR_TIE_BARS { get => this.Get(33); set => this.Set(33, value); }

		/// <summary>
		/// Installs PERF_PART_SU_UPGRADE_BUSHINGS (bit 34).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean SU_UPGRADE_BUSHINGS { get => this.Get(34); set => this.Set(34, value); }

		/// <summary>
		/// Installs PERF_PART_SU_COIL_OVER_SUSPENSION_SYSTEM (bit 35).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean SU_COIL_OVER_SUSPENSION_SYSTEM { get => this.Get(35); set => this.Set(35, value); }

		/// <summary>
		/// Installs PERF_PART_SU_CAMBER_KIT (bit 36).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean SU_CAMBER_KIT { get => this.Get(36); set => this.Set(36, value); }

		/// <summary>
		/// Installs PERF_PART_SU_LARGE_DIAMETER_SWAY_BARS (bit 37).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean SU_LARGE_DIAMETER_SWAY_BARS { get => this.Get(37); set => this.Set(37, value); }

		/// <summary>
		/// Installs PERF_PART_BR_STREET_COMPOUND_BRAKE_PADS (bit 38).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean BR_STREET_COMPOUND_BRAKE_PADS { get => this.Get(38); set => this.Set(38, value); }

		/// <summary>
		/// Installs PERF_PART_BR_STEEL_BRAIDED_BRAKE_LINES (bit 39).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean BR_STEEL_BRAIDED_BRAKE_LINES { get => this.Get(39); set => this.Set(39, value); }

		/// <summary>
		/// Installs PERF_PART_BR_CROSS_DRILLED_ROTORS (bit 40).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean BR_CROSS_DRILLED_ROTORS { get => this.Get(40); set => this.Set(40, value); }

		/// <summary>
		/// Installs PERF_PART_BR_LARGE_DIAMETER_ROTORS (bit 41).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean BR_LARGE_DIAMETER_ROTORS { get => this.Get(41); set => this.Set(41, value); }

		/// <summary>
		/// Installs PERF_PART_BR_RACE_COMPOUND_BRAKE_PADS (bit 42).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean BR_RACE_COMPOUND_BRAKE_PADS { get => this.Get(42); set => this.Set(42, value); }

		/// <summary>
		/// Installs PERF_PART_BR_CROSS_DRILLED_AND_SLOTTED_ROTORS (bit 43).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean BR_CROSS_DRILLED_AND_SLOTTED_ROTORS { get => this.Get(43); set => this.Set(43, value); }

		/// <summary>
		/// Installs PERF_PART_BR_6_PISTON_RACING_CALIPERS (bit 44).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean BR_6_PISTON_RACING_CALIPERS { get => this.Get(44); set => this.Set(44, value); }

		/// <summary>
		/// Installs PERF_PART_EC_REMOVE_SPEED_LIMITER (bit 45).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean EC_REMOVE_SPEED_LIMITER { get => this.Get(45); set => this.Set(45, value); }

		/// <summary>
		/// Installs PERF_PART_EC_PERFORMANCE_CHIP (bit 46).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean EC_PERFORMANCE_CHIP { get => this.Get(46); set => this.Set(46, value); }

		/// <summary>
		/// Installs PERF_PART_EC_HIGH_FLOW_FUEL_PUMP (bit 47).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean EC_HIGH_FLOW_FUEL_PUMP { get => this.Get(47); set => this.Set(47, value); }

		/// <summary>
		/// Installs PERF_PART_EC_FUEL_PRESSURE_REGULATOR (bit 48).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean EC_FUEL_PRESSURE_REGULATOR { get => this.Get(48); set => this.Set(48, value); }

		/// <summary>
		/// Installs PERF_PART_EC_FUEL_RAIL (bit 49).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean EC_FUEL_RAIL { get => this.Get(49); set => this.Set(49, value); }

		/// <summary>
		/// Installs PERF_PART_EC_FUEL_FILTER (bit 50).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean EC_FUEL_FILTER { get => this.Get(50); set => this.Set(50, value); }

		/// <summary>
		/// Installs PERF_PART_EC_ENGINE_MANAGEMENT_UNIT (bit 51).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean EC_ENGINE_MANAGEMENT_UNIT { get => this.Get(51); set => this.Set(51, value); }

		/// <summary>
		/// Installs PERF_PART_EC_FUEL_INJECTORS (bit 52).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean EC_FUEL_INJECTORS { get => this.Get(52); set => this.Set(52, value); }

		/// <summary>
		/// Installs PERF_PART_TI_STREET_PERFORMANCE_TIRES (bit 53).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean TI_STREET_PERFORMANCE_TIRES { get => this.Get(53); set => this.Set(53, value); }

		/// <summary>
		/// Installs PERF_PART_TI_PRO_PERFORMANCE_TIRES (bit 54).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean TI_PRO_PERFORMANCE_TIRES { get => this.Get(54); set => this.Set(54, value); }

		/// <summary>
		/// Installs PERF_PART_TI_EXTREME_PERFORMANCE_TIRES (bit 55).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean TI_EXTREME_PERFORMANCE_TIRES { get => this.Get(55); set => this.Set(55, value); }

		/// <summary>
		/// Installs PERF_PART_AE_FRONT_BUMPER_L1 (bit 56).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean AE_FRONT_BUMPER_L1 { get => this.Get(56); set => this.Set(56, value); }

		/// <summary>
		/// Installs PERF_PART_AE_FRONT_BUMPER_L2 (bit 57).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean AE_FRONT_BUMPER_L2 { get => this.Get(57); set => this.Set(57, value); }

		/// <summary>
		/// Installs PERF_PART_AE_FRONT_BUMPER_L3 (bit 58).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean AE_FRONT_BUMPER_L3 { get => this.Get(58); set => this.Set(58, value); }

		/// <summary>
		/// Installs PERF_PART_AE_SIDESKIRTS_L1 (bit 59).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean AE_SIDESKIRTS_L1 { get => this.Get(59); set => this.Set(59, value); }

		/// <summary>
		/// Installs PERF_PART_AE_SIDESKIRTS_L2 (bit 60).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean AE_SIDESKIRTS_L2 { get => this.Get(60); set => this.Set(60, value); }

		/// <summary>
		/// Installs PERF_PART_AE_SIDESKIRTS_L3 (bit 61).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean AE_SIDESKIRTS_L3 { get => this.Get(61); set => this.Set(61, value); }

		/// <summary>
		/// Installs PERF_PART_AE_REAR_BUMPER_L1 (bit 62).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean AE_REAR_BUMPER_L1 { get => this.Get(62); set => this.Set(62, value); }

		/// <summary>
		/// Installs PERF_PART_AE_REAR_BUMPER_L2 (bit 63).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean AE_REAR_BUMPER_L2 { get => this.Get(63); set => this.Set(63, value); }

		/// <summary>
		/// Installs PERF_PART_AE_REAR_BUMPER_L3 (bit 64).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean AE_REAR_BUMPER_L3 { get => this.Get(64); set => this.Set(64, value); }

		/// <summary>
		/// Installs PERF_PART_AE_SPOILER_L1 (bit 65).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean AE_SPOILER_L1 { get => this.Get(65); set => this.Set(65, value); }

		/// <summary>
		/// Installs PERF_PART_AE_SPOILER_L2 (bit 66).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean AE_SPOILER_L2 { get => this.Get(66); set => this.Set(66, value); }

		/// <summary>
		/// Installs PERF_PART_AE_SPOILER_L3 (bit 67).
		/// </summary>
		[AccessModifiable()]
		[Category("Parts")]
		public eBoolean AE_SPOILER_L3 { get => this.Get(67); set => this.Set(67, value); }

		/// <summary>
		/// Initializes new instance of <see cref="PerformanceConfigEntry"/>.
		/// </summary>
		public PerformanceConfigEntry() { }

		/// <summary>
		/// Returns whether a performance part is installed.
		/// </summary>
		/// <param name="part">Part to check.</param>
		/// <returns>True if installed.</returns>
		public bool IsInstalled(ePhysicsPerformanceParts part) => this.Get((int)part) == eBoolean.True;

		private eBoolean Get(int bit) => ((this._parts[bit >> 3] >> (7 - (bit & 7))) & 1) != 0 ? eBoolean.True : eBoolean.False;

		private void Set(int bit, eBoolean value)
		{
			var mask = (byte)(0x80 >> (bit & 7));
			if (value == eBoolean.True) this._parts[bit >> 3] |= mask;
			else this._parts[bit >> 3] &= (byte)~mask;
		}

		/// <summary>
		/// Clones values of another <see cref="SubPart"/>.
		/// </summary>
		/// <param name="other"><see cref="SubPart"/> to clone.</param>
		public override void CloneValuesFrom(SubPart other)
		{
			if (other is PerformanceConfigEntry entry)
			{
				this.PerformanceMeasure = entry.PerformanceMeasure;
				this.Unknown04 = entry.Unknown04;
				this._padding0E = entry._padding0E;
				entry._parts.CopyTo(this._parts, 0);
			}
		}

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new PerformanceConfigEntry();
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Reads data using <see cref="BinaryReader"/> provided.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public void Read(BinaryReader br)
		{
			this.PerformanceMeasure = br.ReadSingle();
			this.Unknown04 = br.ReadByte();
			br.Read(this._parts, 0, this._parts.Length);
			this._padding0E = br.ReadUInt16();
		}

		/// <summary>
		/// Writes data using <see cref="BinaryWriter"/> provided.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Write(BinaryWriter bw)
		{
			bw.Write(this.PerformanceMeasure);
			bw.Write(this.Unknown04);
			bw.Write(this._parts);
			bw.Write(this._padding0E);
		}
	}
}
