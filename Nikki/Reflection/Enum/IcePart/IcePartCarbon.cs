namespace Nikki.Reflection.Enum.IcePart
{
	/// <summary>
	/// Part of the NFS Carbon ICE camera data a scene belongs to. The value is the last digit
	/// of the chunk ID of the part (0x8003B200 + value).
	/// </summary>
	public enum IcePartCarbon : int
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
		/// Marker (MKR) cameras, chunk 0x8003B202.
		/// </summary>
		MKR = 2,

		/// <summary>
		/// Replay cameras, chunk 0x8003B203.
		/// </summary>
		Replay = 3,

		/// <summary>
		/// Generic cameras, chunk 0x8003B204.
		/// </summary>
		Generic = 4,

		/// <summary>
		/// Camera shakes, chunk 0x8003B209.
		/// </summary>
		ShakeData = 9,
	}
}
