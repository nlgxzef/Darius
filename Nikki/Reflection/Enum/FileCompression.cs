namespace Nikki.Reflection.Enum
{
	/// <summary>
	/// How a whole file of a game is compressed.
	/// </summary>
	public enum FileCompression
	{
		/// <summary>
		/// Not compressed.
		/// </summary>
		Uncompressed,

		/// <summary>
		/// One JDLZ block.
		/// </summary>
		JDLZ,

		/// <summary>
		/// One HUFF block.
		/// </summary>
		HUFF,

		/// <summary>
		/// One RAWW block, which is stored without compression.
		/// </summary>
		RAWW,

		/// <summary>
		/// One COMP block.
		/// </summary>
		COMP,

		/// <summary>
		/// One RefPack block.
		/// </summary>
		RFPK,

		/// <summary>
		/// JDLZ blocks of 32 KB that are decompressed in place, as NFS World's GlobalC.lzc.
		/// </summary>
		InPlace,
	}
}
