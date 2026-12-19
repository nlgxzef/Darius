using System;



namespace Nikki.Support.Underground2.Parts.TableParts
{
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
		StreetX = 16,
		CarShow = 32,
		URL = 64,
	}
}
