using Footman;
using Nikki.Reflection.Enum;
using System;
using System.IO;



namespace Nikki.Utils
{
	/// <summary>
	/// Compression and decompression of the block formats (JDLZ, HUFF, RFPK, COMP, RAWW), through Footman.
	/// </summary>
	public static class Interop
	{
		/// <summary>
		/// Decompresses buffer based on its header.
		/// </summary>
		/// <param name="input">Array to decompress.</param>
		/// <returns>Decompressed data; the array itself if it is not a compressed block.</returns>
		/// <exception cref="InvalidDataException">The block is damaged.</exception>
		public static byte[] Decompress(byte[] input)
		{
			if (input == null || input.Length < 0x10) return null;

			var type = BitConverter.ToInt32(input, 0);
			if (!Enum.IsDefined(typeof(LZCompressionType), type)) return input;

			return Decompressor.Decompress(input, 0)
				?? throw new InvalidDataException($"The {(LZCompressionType)type} block is damaged and cannot be decompressed.");
		}

		/// <summary>
		/// Compresses buffer based on compression type passed.
		/// </summary>
		/// <param name="input">Array to compress.</param>
		/// <param name="type">Type of the compression.</param>
		/// <returns>Compressed data.</returns>
		public static byte[] Compress(byte[] input, LZCompressionType type)
		{
			if (input == null) return null;

			return Compressor.Compress(input, ToFootman(type));
		}

		/// <summary>
		/// Compresses buffer based on compression type passed.
		/// </summary>
		/// <param name="input">Array to compress.</param>
		/// <param name="start">Start index of compression.</param>
		/// <param name="count">Number of bytes to compress.</param>
		/// <param name="type">Type of the compression.</param>
		/// <returns>Compressed data.</returns>
		public static byte[] Compress(byte[] input, int start, int count, LZCompressionType type)
		{
			if (input == null) return null;
			if (start < 0 || count <= 0) return null;
			if (start + count > input.Length) return null;

			return Compressor.Compress(input, start, count, ToFootman(type));
		}

		// the values of both enums are the magic of each block; COMP has no compressor
		private static CompressionType ToFootman(LZCompressionType type) => type switch
		{
			LZCompressionType.RAWW => CompressionType.RAWW,
			LZCompressionType.JDLZ => CompressionType.JDLZ,
			LZCompressionType.HUFF => CompressionType.HUFF,
			LZCompressionType.RFPK => CompressionType.RFPK,
			LZCompressionType.BEST => CompressionType.BEST,
			_ => throw new ArgumentOutOfRangeException(nameof(type), type, "There is no compressor for this type."),
		};
	}
}
