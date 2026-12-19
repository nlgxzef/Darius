using CoreExtensions.Conversions;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Support.Shared.Class;
using Nikki.Support.Shared.Framework;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using Nikki.Support.HotPursuit2.Framework;
using Nikki.Support.HotPursuit2.Parts.TableParts;



namespace Nikki.Support.HotPursuit2.Class
{
	/// <summary>
	/// A track: its names, map, elevation, difficulty and sound region. The track number is the place of the record, so the table has a fixed number of tracks; a record with an empty name is no track.
	/// </summary>
	public class Track : TableRecord
	{
		/// <summary>
		/// Size of the record in bytes.
		/// </summary>
		[Browsable(false)]
		public override int RecordSize => 0xA4;

		/// <summary>
		/// Initializes new instance of <see cref="Track"/>.
		/// </summary>
		public Track() { }

		/// <summary>
		/// Initializes new instance of <see cref="Track"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="TrackManager"/> to which this instance belongs to.</param>
		public Track(string CName, TrackManager manager)
		{
			this.Manager = manager;
			this.SetDefaults();
			this.CollectionName = CName;
		}

		/// <summary>
		/// Name of the track. An empty name makes the record no track.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Name of the track. An empty name makes the record no track.")]
		public string Name { get => this.GetString(0x0, 0x20); set => this.SetString(0x0, 0x20, value); }

		/// <summary>
		/// Second string of the track, such as "track, NFS". The game does not read it.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Second string of the track, such as \"track, NFS\". The game does not read it.")]
		public string Description { get => this.GetString(0x20, 0x20); set => this.SetString(0x20, 0x20, value); }

		/// <summary>
		/// True if the track has high score tables.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("True if the track has high score tables.")]
		public bool HasHighScores { get => this.GetU8(0x40) != 0; set => this.SetU8(0x40, (byte)(value ? 1 : 0)); }

		/// <summary>
		/// Number of the track, its place in the table plus 1.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Number of the track, its place in the table plus 1.")]
		public sbyte TrackNumber { get => this.GetS8(0x41); set => this.SetS8(0x41, value); }

		/// <summary>
		/// Track whose geometry, unlocking and logo this track uses; variants of a track share it.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Track whose geometry, unlocking and logo this track uses; variants of a track share it.")]
		public sbyte BaseTrackNumber { get => this.GetS8(0x42); set => this.SetS8(0x42, value); }

		/// <summary>
		/// True if the track is point to point: no laps.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("True if the track is point to point: no laps.")]
		public bool IsPointToPoint { get => this.GetU8(0x43) != 0; set => this.SetU8(0x43, (byte)(value ? 1 : 0)); }

		/// <summary>
		/// Time of day of the track.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Time of day of the track.")]
		public eTrackTimeOfDay TimeOfDay { get => (eTrackTimeOfDay)this.GetS16(0x44); set => this.SetS16(0x44, (short)value); }

		/// <summary>
		/// Index of the high score table; the game sets it when it starts.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Index of the high score table; the game sets it when it starts.")]
		public short HighScoreIndex { get => this.GetS16(0x46); set => this.SetS16(0x46, value); }

		/// <summary>
		/// Language string of the track name when driven forward.
		/// </summary>
		[AccessModifiable()]
		[Category("Text")]
		[Description("Language string of the track name when driven forward.")]
		[TypeConverter(typeof(HexConverter))]
		public uint ForwardNameLanguageID { get => this.GetU32(0x48); set => this.SetU32(0x48, value); }

		/// <summary>
		/// Language string of the track name when driven in reverse.
		/// </summary>
		[AccessModifiable()]
		[Category("Text")]
		[Description("Language string of the track name when driven in reverse.")]
		[TypeConverter(typeof(HexConverter))]
		public uint ReverseNameLanguageID { get => this.GetU32(0x4C); set => this.SetU32(0x4C, value); }

		/// <summary>
		/// Length of the track in miles, shown in the track select screen.
		/// </summary>
		[AccessModifiable()]
		[Category("Info")]
		[Description("Length of the track in miles, shown in the track select screen.")]
		public float LengthMiles { get => this.GetF32(0x50); set => this.SetF32(0x50, value); }

		/// <summary>
		/// Lowest elevation in feet, shown in the track select screen.
		/// </summary>
		[AccessModifiable()]
		[Category("Info")]
		[Description("Lowest elevation in feet, shown in the track select screen.")]
		public float MinElevationFeet { get => this.GetF32(0x70); set => this.SetF32(0x70, value); }

		/// <summary>
		/// Highest elevation in feet, shown in the track select screen.
		/// </summary>
		[AccessModifiable()]
		[Category("Info")]
		[Description("Highest elevation in feet, shown in the track select screen.")]
		public float MaxElevationFeet { get => this.GetF32(0x74); set => this.SetF32(0x74, value); }

		/// <summary>
		/// Difficulty shown in the track select screen.
		/// </summary>
		[AccessModifiable()]
		[Category("Info")]
		[Description("Difficulty shown in the track select screen.")]
		public eTrackDifficulty Difficulty { get => (eTrackDifficulty)this.GetS32(0x78); set => this.SetS32(0x78, (int)value); }

		/// <summary>
		/// Character of the cops, such as FatCop. Cop when empty.
		/// </summary>
		[AccessModifiable()]
		[Category("Race")]
		[Description("Character of the cops, such as FatCop. Cop when empty.")]
		public string CopCharacter { get => this.GetHash(0x54); set => this.SetHash(0x54, value); }

		/// <summary>
		/// Route of the racers in the track route manager; -1 for none.
		/// </summary>
		[AccessModifiable()]
		[Category("Race")]
		[Description("Route of the racers in the track route manager; -1 for none.")]
		public int RacerRouteIndex { get => this.GetS32(0x7C); set => this.SetS32(0x7C, value); }

		/// <summary>
		/// Seconds into the race after which AI cars may use road connections; -1 opens them when the grace period ends.
		/// </summary>
		[AccessModifiable()]
		[Category("Race")]
		[Description("Seconds into the race after which AI cars may use road connections; -1 opens them when the grace period ends.")]
		public int ConnectionActivationSeconds { get => this.GetS32(0x80); set => this.SetS32(0x80, value); }

		/// <summary>
		/// Sound region: ambience and tire sounds, such as Parkland or Alpine.
		/// </summary>
		[AccessModifiable()]
		[Category("Race")]
		[Description("Sound region: ambience and tire sounds, such as Parkland or Alpine.")]
		public string SoundRegion { get => this.GetString(0x84, 0x20); set => this.SetString(0x84, 0x20, value); }

		/// <summary>
		/// X of the origin of the track map.
		/// </summary>
		[AccessModifiable()]
		[Category("Map")]
		[Description("X of the origin of the track map.")]
		public float MapOriginX { get => this.GetF32(0x5C); set => this.SetF32(0x5C, value); }

		/// <summary>
		/// Y of the origin of the track map.
		/// </summary>
		[AccessModifiable()]
		[Category("Map")]
		[Description("Y of the origin of the track map.")]
		public float MapOriginY { get => this.GetF32(0x60); set => this.SetF32(0x60, value); }

		/// <summary>
		/// Scale of the track map.
		/// </summary>
		[AccessModifiable()]
		[Category("Map")]
		[Description("Scale of the track map.")]
		public float MapScale { get => this.GetF32(0x64); set => this.SetF32(0x64, value); }

		/// <summary>
		/// Rotation of the track map (65536 is a full turn).
		/// </summary>
		[AccessModifiable()]
		[Category("Map")]
		[Description("Rotation of the track map (65536 is a full turn).")]
		public ushort MapRotation { get => this.GetU16(0x68); set => this.SetU16(0x68, value); }

		/// <summary>
		/// Rotation of the start line icon on the map (65536 is a full turn).
		/// </summary>
		[AccessModifiable()]
		[Category("Map")]
		[Description("Rotation of the start line icon on the map (65536 is a full turn).")]
		public ushort StartLineRotation { get => this.GetU16(0x6A); set => this.SetU16(0x6A, value); }

		/// <summary>
		/// Rotation of the finish line icon on the map (65536 is a full turn).
		/// </summary>
		[AccessModifiable()]
		[Category("Map")]
		[Description("Rotation of the finish line icon on the map (65536 is a full turn).")]
		public ushort FinishLineRotation { get => this.GetU16(0x6C); set => this.SetU16(0x6C, value); }

		/// <summary>
		/// 0 in vanilla; the game does not read it.
		/// </summary>
		[Browsable(false)]
		[Category("Unused")]
		[Description("0 in vanilla; the game does not read it.")]
		public uint Padding58 { get => this.GetU32(0x58); set => this.SetU32(0x58, value); }

		/// <summary>
		/// 0 in vanilla; pads the angles up to the next float.
		/// </summary>
		[Browsable(false)]
		[Category("Unused")]
		[Description("0 in vanilla; pads the angles up to the next float.")]
		public ushort Padding6E { get => this.GetU16(0x6E); set => this.SetU16(0x6E, value); }


		internal override string NameFromData(int index) => $"T{index + 1}";

	}
}
