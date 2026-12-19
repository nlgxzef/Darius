using System;



namespace Nikki.Support.Underground1.Parts.TableParts
{
	/// <summary>
	/// What a style reward unlocks.
	/// </summary>
	public enum eStyleRewardType : short
	{
		VinylGroup = 0,
		ByName = 1,
		SingleVinyl = 2,
		SponsorCar = 3,
	}

	/// <summary>
	/// Vinyl groups style rewards unlock levels of.
	/// </summary>
	public enum eVinylGroup : byte
	{
		TEAR = 0,
		TEARHOODS = 1,
		STRIPES = 2,
		STRIPESHOOD = 3,
		SPLASH = 4,
		MODERN = 5,
		MODERNHOOD = 6,
		FLAMES = 7,
		FLAMESHOOD = 8,
		LIGHTNING = 9,
		LIGHTNINGHOODS = 10,
		TRIBAL = 11,
		TRIBALHOOD = 12,
		WILD = 13,
		FLAGS = 14,
	}

	/// <summary>
	/// Performance upgrade categories.
	/// </summary>
	public enum ePhysicsUpgradePath : int
	{
		WEIGHT_REDUCTION = 0,
		SUSPENSION = 1,
		ENGINE_EXHAUST = 2,
		TURBO = 3,
		NITROUS = 4,
		ECU_FUEL = 5,
		TRANSMISSION = 6,
		TIRES = 7,
		BRAKES = 8,
	}

	/// <summary>
	/// Race modes a style moment can happen in.
	/// </summary>
	[Flags]
	public enum eStyleRaceMode : byte
	{
		None = 0,
		Default = 1,
		Drag = 2,
		Drift = 4,
		PointToPoint = 8,
	}
}
