using System;



namespace Nikki.Support.HotPursuit2.Parts.TableParts
{
	/// <summary>
	/// Colour of a skin that the cop speech names. One bit per skin.
	/// </summary>
	[Flags]
	public enum eSpeechColour : uint
	{
		/// <summary>No colour.</summary>
		None = 0,
		/// <summary>Black.</summary>
		Black = 0x1,
		/// <summary>Blue.</summary>
		Blue = 0x2,
		/// <summary>Red.</summary>
		Red = 0x4,
		/// <summary>Yellow.</summary>
		Yellow = 0x8,
		/// <summary>White.</summary>
		White = 0x10,
		/// <summary>Silver or grey.</summary>
		Silver = 0x20,
		/// <summary>Gold.</summary>
		Gold = 0x40,
		/// <summary>Purple or pearl.</summary>
		Purple = 0x80,
		/// <summary>Dark green.</summary>
		DarkGreen = 0x100,
		/// <summary>Not used by any skin.</summary>
		Unused200 = 0x200,
		/// <summary>Orange.</summary>
		Orange = 0x400,
		/// <summary>Light blue.</summary>
		LightBlue = 0x800,
		/// <summary>Bright green.</summary>
		Green = 0x1000,
		/// <summary>No colour to name: police cars and plain traffic.</summary>
		Police = 0x2000,
	}

	/// <summary>
	/// Time of day of a track.
	/// </summary>
	public enum eTrackTimeOfDay : short
	{
		/// <summary>Day.</summary>
		Day = 0,
		/// <summary>Overcast.</summary>
		Overcast = 1,
		/// <summary>Sunset or dawn; headlights on.</summary>
		Sunset = 2,
		/// <summary>Night; headlights on. No track uses it.</summary>
		Night = 3,
		/// <summary>Sunset, as the alpine tracks have it.</summary>
		AlpineSunset = 4,
	}

	/// <summary>
	/// Difficulty of a track shown in the track select screen.
	/// </summary>
	public enum eTrackDifficulty : int
	{
		/// <summary>Easy.</summary>
		Easy = 0,
		/// <summary>Medium.</summary>
		Medium = 1,
		/// <summary>Hard.</summary>
		Hard = 2,
	}
	/// <summary>
	/// Use of a car type.
	/// </summary>
	public enum eCarUsageType : int
	{
		/// <summary>Racer.</summary>
		Racer = 0,
		/// <summary>Cop.</summary>
		Cop = 1,
		/// <summary>Traffic.</summary>
		Traffic = 2,
	}

	/// <summary>
	/// Status a car type starts with.
	/// </summary>
	public enum eCarStatus : int
	{
		/// <summary>Available from the start.</summary>
		Available = 0,
		/// <summary>Locked.</summary>
		Locked = 1,
		/// <summary>Not seen in vanilla.</summary>
		Unknown2 = 2,
		/// <summary>Never offered: traffic cars, and cars that are not cops in cop mode.</summary>
		NotOffered = 3,
		/// <summary>Locked, as Hot Pursuit editions are.</summary>
		LockedHotPursuitEdition = 4,
	}

	/// <summary>
	/// Type of a camera view of a car type.
	/// </summary>
	public enum ePovType : int
	{
		/// <summary>Bumper.</summary>
		Bumper = 0,
		/// <summary>In the car, with the dashboard.</summary>
		InCar = 1,
		/// <summary>Chase.</summary>
		Chase = 2,
	}
}
