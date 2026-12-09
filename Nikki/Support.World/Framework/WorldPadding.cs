using System.IO;



namespace Nikki.Support.World.Framework
{
	/// <summary>
	/// Padding as NFS World's GlobalC has it: plain padding blocks (ID 0) only where a block has to start at a set place
	/// within 16 bytes, which the 0x11 padding inside the blocks depends on. Nikki's own padding blocks (with a watermark)
	/// are not written, so an unchanged file is saved as it was.
	/// </summary>
	internal static class WorldPadding
	{
		/// <summary>
		/// Writes the smallest padding block that makes the next block start at <paramref name="position"/> modulo
		/// <paramref name="granularity"/>; nothing when it already does.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write the padding with.</param>
		/// <param name="position">Where the next block starts or started, of which only the place within the granularity counts.</param>
		/// <param name="granularity">Size, a multiple of 16, within which the place is kept.</param>
		public static void AlignTo(this BinaryWriter bw, long position, int granularity = 0x10)
		{
			var shift = (int)(((position - bw.BaseStream.Position) % granularity + granularity) % granularity);
			if (shift == 0) return;

			// a padding block is its 8 byte header and the bytes after it
			var size = ((shift - 8) % granularity + granularity) % granularity;
			bw.Write(0);
			bw.Write(size);
			bw.Write(new byte[size]);
		}
	}
}
