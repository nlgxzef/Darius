using ILWrapper.Enums;
using Nikki.Reflection.Enum;
using Nikki.Reflection;
using System;
using System.IO;



namespace Nikki.Utils.DDS
{
	/// <summary>
	/// Makes .dds textures of raw pixels, with mipmaps, in the formats a texture can be made from an image with.
	/// DXT compression is DevIL's.
	/// </summary>
	public static class DDSEncoder
	{
		/// <summary>
		/// Formats <see cref="Encode"/> makes: DXT1, DXT3, DXT5 and 32-bit A8R8G8B8.
		/// </summary>
		public static TextureCompressionType[] Compressions { get; } = new[]
		{
			TextureCompressionType.TEXCOMP_DXTC1,
			TextureCompressionType.TEXCOMP_DXTC3,
			TextureCompressionType.TEXCOMP_DXTC5,
			TextureCompressionType.TEXCOMP_32BIT,
		};

		/// <summary>
		/// True if a texture is this wide or high as most games need it to be. Some textures, such as a few of
		/// NFS Hot Pursuit 2 on PS2, are other sizes, so <see cref="Encode"/> makes any size.
		/// </summary>
		public static bool IsPowerOfTwo(int value) => value > 0 && (value & (value - 1)) == 0;

		/// <summary>
		/// Mipmaps a texture of this size can have: down to 1 x 1.
		/// </summary>
		public static int MaxMipmaps(int width, int height)
		{
			int count = 1;
			for (int size = Math.Max(width, height); size > 1; size >>= 1) ++count;
			return count;
		}

		/// <summary>
		/// The one of <see cref="Compressions"/> closest to a texture's format: its own, or 32-bit for the others.
		/// </summary>
		public static TextureCompressionType Closest(TextureCompressionType compression) =>
			Array.IndexOf(Compressions, compression) >= 0 ? compression : TextureCompressionType.TEXCOMP_32BIT;

		/// <summary>
		/// Makes a .dds file.
		/// </summary>
		/// <param name="bgra">Pixels top row first, 4 bytes each: blue, green, red, alpha.</param>
		/// <param name="width">Width in pixels.</param>
		/// <param name="height">Height in pixels.</param>
		/// <param name="compression">One of <see cref="Compressions"/>.</param>
		/// <param name="mipmaps">Mipmaps, 1 to <see cref="MaxMipmaps"/>; each is the average of the pixels it covers.</param>
		/// <returns>The .dds file.</returns>
		public static byte[] Encode(byte[] bgra, int width, int height, TextureCompressionType compression, int mipmaps)
		{
			if (bgra is null) throw new ArgumentNullException(nameof(bgra));

			if (bgra.Length < width * height * 4) throw new ArgumentException("Pixels do not match the size given");
			if (Array.IndexOf(Compressions, compression) < 0) throw new NotSupportedException($"Textures can't be made in {compression}");

			mipmaps = Math.Clamp(mipmaps, 1, MaxMipmaps(width, height));

			bool compressed = compression != TextureCompressionType.TEXCOMP_32BIT;
			int blockSize = compression == TextureCompressionType.TEXCOMP_DXTC1 ? 8 : 16;
			int topSize = compressed ? (width + 3) / 4 * ((height + 3) / 4) * blockSize : width * 4;

			using var ms = new MemoryStream();
			using var bw = new BinaryWriter(ms);

			var flags = DDS_HEADER_FLAGS.TEXTURE | DDS_HEADER_FLAGS.MIPMAP | (compressed ? DDS_HEADER_FLAGS.LINEARSIZE : DDS_HEADER_FLAGS.PITCH);

			bw.Write(DDS_MAIN.MAGIC);
			bw.Write(0x7C);
			bw.Write((uint)flags);
			bw.Write(height);
			bw.Write(width);
			bw.Write(topSize);
			bw.Write(0); // depth
			bw.Write(mipmaps);
			for (int i = 0; i < 11; ++i) bw.Write(0);

			// Pixel format
			bw.Write(0x20);

			if (compressed)
			{
				bw.Write((uint)DDS_TYPE.FOURCC);
				bw.Write(compression switch
				{
					TextureCompressionType.TEXCOMP_DXTC1 => EAComp.DXT1_32,
					TextureCompressionType.TEXCOMP_DXTC3 => EAComp.DXT3_32,
					_ => EAComp.DXT5_32,
				});
				for (int i = 0; i < 5; ++i) bw.Write(0);
			}
			else
			{
				bw.Write((uint)DDS_TYPE.RGBA);
				bw.Write(0);
				bw.Write(32);
				bw.Write(0x00FF0000);
				bw.Write(0x0000FF00);
				bw.Write(0x000000FF);
				bw.Write(0xFF000000);
			}

			bw.Write(mipmaps > 1 ? (uint)DDS_SURFACE.SURFACE_FLAGS_ALL : (uint)DDS_SURFACE.SURFACE_FLAGS_TEXTURE);
			for (int i = 0; i < 4; ++i) bw.Write(0);

			var pixels = bgra;
			int w = width, h = height;

			for (int level = 0; level < mipmaps; ++level)
			{
				if (level > 0) pixels = Halve(pixels, ref w, ref h);
				bw.Write(compressed ? Compress(pixels, w, h, compression) : pixels.AsSpan(0, w * h * 4).ToArray());
			}

			bw.Flush();
			return ms.ToArray();
		}

		// DevIL takes red first, and compresses blocks that go past the edge wrong (such as of mipmaps under 4 x 4):
		// the image is made whole blocks, its last row and column repeated, which the blocks of the size given hold
		private static byte[] Compress(byte[] bgra, int width, int height, TextureCompressionType compression)
		{
			int w = (width + 3) & ~3, h = (height + 3) & ~3;
			var rgba = new byte[w * h * 4];

			for (int y = 0; y < h; ++y)
			{
				for (int x = 0; x < w; ++x)
				{
					int from = (Math.Min(y, height - 1) * width + Math.Min(x, width - 1)) * 4;
					int to = (y * w + x) * 4;
					rgba[to + 0] = bgra[from + 2];
					rgba[to + 1] = bgra[from + 1];
					rgba[to + 2] = bgra[from + 0];
					rgba[to + 3] = bgra[from + 3];
				}
			}

			var format = compression switch
			{
				TextureCompressionType.TEXCOMP_DXTC1 => CompressedDataFormat.DXT1A,
				TextureCompressionType.TEXCOMP_DXTC3 => CompressedDataFormat.DXT3,
				_ => CompressedDataFormat.DXT5,
			};

			return ILWrapper.DXTC.Compress(rgba, w, h, format);
		}

		// The next mipmap, half as wide and high rounded down: each pixel the average of the 2 x 2 (or 2 x 1) pixels
		// it covers. Of an odd size, the last row or column is left out.
		private static byte[] Halve(byte[] pixels, ref int width, ref int height)
		{
			int w = Math.Max(1, width / 2), h = Math.Max(1, height / 2);
			int sx = width > 1 ? 2 : 1, sy = height > 1 ? 2 : 1, count = sx * sy;
			var result = new byte[w * h * 4];

			for (int y = 0; y < h; ++y)
			{
				for (int x = 0; x < w; ++x)
				{
					for (int c = 0; c < 4; ++c)
					{
						int sum = 0;

						for (int dy = 0; dy < sy; ++dy)
						{
							for (int dx = 0; dx < sx; ++dx) sum += pixels[((y * sy + dy) * width + x * sx + dx) * 4 + c];
						}

						result[(y * w + x) * 4 + c] = (byte)((sum + count / 2) / count);
					}
				}
			}

			width = w;
			height = h;
			return result;
		}
	}
}
