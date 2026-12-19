namespace Nikki.Reflection.Enum.IcePart
{
	/// <summary>
	/// Part of the NFS Most Wanted ICE camera data (ICEContext) a scene belongs to. The value is
	/// the last digit of the chunk ID of the part (0x8003B200 + value).
	/// </summary>
	public enum IcePartMostWanted : int
	{
		/// <summary>
		/// In-game movie (NIS) cameras, chunk 0x8003B200.
		/// </summary>
		NIS = 0,

		/// <summary>
		/// Movie (FMV) cameras, chunk 0x8003B201.
		/// </summary>
		FMV = 1,

		/// <summary>
		/// Replay cameras, chunk 0x8003B202: Jump, NOS, Speed, Corner, Burnout and PowerSlide.
		/// </summary>
		Replay = 2,

		/// <summary>
		/// Generic cameras, chunk 0x8003B203. The game picks a camera by the scene and camera names.
		/// </summary>
		Generic = 3,
	}
}
