namespace Nikki.Reflection.Enum.IcePart
{
	/// <summary>
	/// Part of the NFS Underground 2 ICE camera data (the DragCamera contexts) a scene belongs to.
	/// The value is the last digit of the chunk ID of the part (0x8003B200 + value).
	/// </summary>
	public enum IcePartUnderground2 : int
	{
		/// <summary>
		/// Route cameras, chunk 0x8003B200 (TRACKS\L4R*.BUN). A scene is a route and its direction.
		/// </summary>
		Route = 0,

		/// <summary>
		/// In-game movie (NIS) cameras, chunk 0x8003B201 (GLOBAL\InGame*.bun).
		/// </summary>
		NIS = 1,

		/// <summary>
		/// Generic cameras, chunk 0x8003B202 (GLOBAL\InGameCommon): NOS, Jump, Speed, Corner, Burnout and PowerSlide.
		/// </summary>
		Generic = 2,
	}
}
