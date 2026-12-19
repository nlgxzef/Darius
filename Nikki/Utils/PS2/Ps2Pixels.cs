using System;
using System.IO;



namespace Nikki.Utils.PS2
{
	/// <summary>
	/// PlayStation 2 texture pixels: GS pixel storage modes (PSMCT32/24/16, PSMT8, PSMT4) to RGBA8 and back, and the
	/// .dds files they are shown and imported as. The decoding follows FEngTextures' Ps2Decoder. Palettes and PSMCT32
	/// pixels keep alpha in the GS range 0..0x80.
	/// </summary>
	public static class Ps2Pixels
	{
		/// <summary>PSMCT32: 32-bit RGBA.</summary>
		public const byte PSMCT32 = 0;

		/// <summary>PSMCT24: 24-bit RGB.</summary>
		public const byte PSMCT24 = 1;

		/// <summary>PSMCT16: 16-bit RGBA 5551.</summary>
		public const byte PSMCT16 = 2;

		/// <summary>PSMT8: 8-bit indices into a 256 colour palette.</summary>
		public const byte PSMT8 = 3;

		/// <summary>PSMT4: 4-bit indices into a 16 colour palette.</summary>
		public const byte PSMT4 = 4;

		private const int MaxShift = 12;

		/// <summary>
		/// The GS name of a pixel storage mode.
		/// </summary>
		public static string FormatName(byte mode) => (mode & 7) switch
		{
			PSMCT32 => "PSMCT32",
			PSMCT24 => "PSMCT24",
			PSMCT16 => "PSMCT16",
			PSMT8 => "PSMT8",
			PSMT4 => "PSMT4",
			_ => $"0x{mode:X2}",
		};

		/// <summary>
		/// True if the pixel storage mode can be decoded.
		/// </summary>
		public static bool IsSupported(byte mode) => (mode & 7) <= PSMT4;

		/// <summary>
		/// Size in bytes of an image of the mode given.
		/// </summary>
		public static int ImageSize(byte mode, int width, int height)
		{
			var pixels = width * height;
			return (mode & 7) switch
			{
				PSMCT32 => pixels * 4,
				PSMCT24 => pixels * 3,
				PSMCT16 => pixels * 2,
				PSMT8 => pixels,
				_ => (pixels + 1) / 2,
			};
		}

		/// <summary>
		/// Decodes an image to RGBA8 (row 0 at the top). Missing pixels and palette entries stay transparent black.
		/// </summary>
		/// <param name="mode">Pixel storage mode.</param>
		/// <param name="swizzled">True if the image is swizzled.</param>
		/// <param name="width">Width of the image.</param>
		/// <param name="height">Height of the image.</param>
		/// <param name="shiftWidth">Log2 of the width of the buffer the image was swizzled in.</param>
		/// <param name="shiftHeight">Log2 of the height of the buffer the image was swizzled in.</param>
		/// <param name="image">Image bytes.</param>
		/// <param name="palette">Palette bytes (RGBA, GS alpha); null if none.</param>
		/// <returns>RGBA8 pixels.</returns>
		public static byte[] ToRgba(byte mode, bool swizzled, int width, int height, int shiftWidth, int shiftHeight,
			byte[] image, byte[] palette)
		{
			var type = mode & 7;
			var pixels = width * height;
			var rgba = new byte[pixels * 4];
			if (width <= 0 || height <= 0 || image is null) return rgba;

			if (type <= PSMCT16)
			{
				Direct(rgba, type, pixels, image);
				return rgba;
			}

			var colours = ReadPalette(palette, type);
			var indices = type == PSMT4 && swizzled
				? PagedPsmt4Indices(width, height, image)
				: Indices(type == PSMT4, swizzled, width, height, shiftWidth, shiftHeight, image);

			for (int i = 0; i < pixels; ++i)
			{
				var entry = indices[i] * 4;
				rgba[i * 4] = colours[entry];
				rgba[i * 4 + 1] = colours[entry + 1];
				rgba[i * 4 + 2] = colours[entry + 2];
				rgba[i * 4 + 3] = colours[entry + 3];
			}

			return rgba;
		}

		/// <summary>
		/// Encodes RGBA8 pixels as an unswizzled PSMCT32 image (alpha 0..0xFF to the GS range 0..0x80).
		/// </summary>
		public static byte[] ToPsmct32(byte[] rgba)
		{
			var result = new byte[rgba.Length];

			for (int i = 0; i < rgba.Length; i += 4)
			{
				result[i] = rgba[i];
				result[i + 1] = rgba[i + 1];
				result[i + 2] = rgba[i + 2];
				result[i + 3] = ToGsAlpha(rgba[i + 3]);
			}

			return result;
		}

		/// <summary>
		/// Encodes a palette of 256 RGBA8 colours as a PSMT8 palette: GS alpha, and every other group of 8 entries
		/// swapped with the next one, as the GS reads it.
		/// </summary>
		public static byte[] ToPsmt8Palette(byte[] rgbaColours)
		{
			var result = new byte[0x400];

			for (int i = 0; i < 256 && i * 4 + 3 < rgbaColours.Length; ++i)
			{
				var slot = (((i >> 3) ^ (i >> 4)) & 1) != 0 ? i ^ 0x18 : i;
				result[slot * 4] = rgbaColours[i * 4];
				result[slot * 4 + 1] = rgbaColours[i * 4 + 1];
				result[slot * 4 + 2] = rgbaColours[i * 4 + 2];
				result[slot * 4 + 3] = ToGsAlpha(rgbaColours[i * 4 + 3]);
			}

			return result;
		}

		/// <summary>
		/// GS alpha (0..0x80) of an alpha 0..0xFF.
		/// </summary>
		public static byte ToGsAlpha(byte alpha) => (byte)((alpha + 1) >> 1);

		/// <summary>
		/// Alpha 0..0xFF of a GS alpha (0..0x80), as the original tools scale it.
		/// </summary>
		public static byte FromGsAlpha(byte alpha)
		{
			var scaled = Math.Max((alpha << 1) - ((alpha ^ 1) & 1), 0);
			return scaled <= 0xFF ? (byte)scaled : alpha;
		}

		#region DDS

		/// <summary>
		/// A .dds file of RGBA8 pixels: A8R8G8B8, one level.
		/// </summary>
		public static byte[] ToDDS(byte[] rgba, int width, int height)
		{
			var result = new byte[0x80 + width * height * 4];

			using (var ms = new MemoryStream(result))
			using (var bw = new BinaryWriter(ms))
			{
				bw.Write(0x20534444u); // "DDS "
				bw.Write(0x7C);
				bw.Write(0x0000100Fu); // CAPS, HEIGHT, WIDTH, PITCH, PIXELFORMAT
				bw.Write(height);
				bw.Write(width);
				bw.Write(width * 4);
				bw.Write(0);
				bw.Write(1);
				bw.Write(new byte[0x2C]);
				bw.Write(0x20); // pixel format size
				bw.Write(0x41u); // RGB | ALPHAPIXELS
				bw.Write(0);
				bw.Write(32);
				bw.Write(0x00FF0000u);
				bw.Write(0x0000FF00u);
				bw.Write(0x000000FFu);
				bw.Write(0xFF000000u);
				bw.Write(0x1000u); // TEXTURE
				bw.Write(new byte[0x10]);
			}

			for (int i = 0, o = 0x80; i < rgba.Length; i += 4, o += 4)
			{
				result[o] = rgba[i + 2];
				result[o + 1] = rgba[i + 1];
				result[o + 2] = rgba[i];
				result[o + 3] = rgba[i + 3];
			}

			return result;
		}

		/// <summary>
		/// Reads the first level of a .dds file: DXT1, DXT3 and DXT5, 8-bit palette, and 32, 24 and 16 bits per pixel
		/// with masks.
		/// </summary>
		/// <param name="dds">The .dds file.</param>
		/// <param name="width">Width of the image.</param>
		/// <param name="height">Height of the image.</param>
		/// <param name="indices">Palette indices, one per pixel, if the file has an 8-bit palette; null otherwise.</param>
		/// <param name="palette">Its 256 colours as RGBA8, if it has one; null otherwise.</param>
		/// <returns>RGBA8 pixels.</returns>
		/// <exception cref="InvalidDataException">The file is not a .dds file this can read.</exception>
		public static byte[] FromDDS(byte[] dds, out int width, out int height, out byte[] indices, out byte[] palette)
		{
			indices = null;
			palette = null;

			if (dds is null || dds.Length < 0x80 || BitConverter.ToUInt32(dds, 0) != 0x20534444u)
			{
				throw new InvalidDataException("The file is not a .dds file");
			}

			height = BitConverter.ToInt32(dds, 0x0C);
			width = BitConverter.ToInt32(dds, 0x10);
			var flags = BitConverter.ToUInt32(dds, 0x50);
			var fourcc = BitConverter.ToUInt32(dds, 0x54);
			var bits = BitConverter.ToInt32(dds, 0x58);
			var masks = new[] { BitConverter.ToUInt32(dds, 0x5C), BitConverter.ToUInt32(dds, 0x60), BitConverter.ToUInt32(dds, 0x64), BitConverter.ToUInt32(dds, 0x68) };
			var offset = 0x80;

			if (width <= 0 || height <= 0 || width > 4096 || height > 4096)
			{
				throw new InvalidDataException($"The .dds file has an invalid size {width}x{height}");
			}

			if ((flags & 0x4) != 0)
			{
				return fourcc switch
				{
					0x31545844u => DecodeDxt(dds, offset, width, height, 1), // DXT1
					0x32545844u or 0x33545844u => DecodeDxt(dds, offset, width, height, 3), // DXT2, DXT3
					0x34545844u or 0x35545844u => DecodeDxt(dds, offset, width, height, 5), // DXT4, DXT5
					_ => throw new InvalidDataException($"The .dds file has an unsupported compression 0x{fourcc:X8}"),
				};
			}

			var pixels = width * height;
			var rgba = new byte[pixels * 4];

			if ((flags & 0x20) != 0) // PALETTEINDEXED8
			{
				Need(dds, offset + 0x400 + pixels);
				palette = new byte[0x400];
				Array.Copy(dds, offset, palette, 0, 0x400);
				indices = new byte[pixels];
				Array.Copy(dds, offset + 0x400, indices, 0, pixels);

				for (int i = 0; i < pixels; ++i)
				{
					Array.Copy(palette, indices[i] * 4, rgba, i * 4, 4);
				}

				return rgba;
			}

			if (bits != 32 && bits != 24 && bits != 16)
			{
				throw new InvalidDataException($"The .dds file has an unsupported pixel format ({bits} bits per pixel)");
			}

			var step = bits / 8;
			var alpha = (flags & 0x1) != 0 ? masks[3] : 0;
			Need(dds, offset + pixels * step);

			for (int i = 0; i < pixels; ++i)
			{
				var at = offset + i * step;
				uint value = step switch
				{
					4 => BitConverter.ToUInt32(dds, at),
					3 => (uint)(dds[at] | dds[at + 1] << 8 | dds[at + 2] << 16),
					_ => BitConverter.ToUInt16(dds, at),
				};

				rgba[i * 4] = Channel(value, masks[0]);
				rgba[i * 4 + 1] = Channel(value, masks[1]);
				rgba[i * 4 + 2] = Channel(value, masks[2]);
				rgba[i * 4 + 3] = alpha == 0 ? (byte)0xFF : Channel(value, alpha);
			}

			return rgba;
		}

		private static void Need(byte[] data, int end)
		{
			if (end > data.Length) throw new InvalidDataException("The .dds file is cut short");
		}

		private static byte Channel(uint value, uint mask)
		{
			if (mask == 0) return 0;
			var shift = 0;
			while (((mask >> shift) & 1) == 0) ++shift;
			var max = mask >> shift;
			return (byte)(((value & mask) >> shift) * 255 / max);
		}

		private static byte[] DecodeDxt(byte[] data, int offset, int width, int height, int kind)
		{
			var rgba = new byte[width * height * 4];
			var blockSize = kind == 1 ? 8 : 16;
			var bw = (width + 3) / 4;
			var bh = (height + 3) / 4;
			Need(data, offset + bw * bh * blockSize);
			var colours = new byte[16];
			var alphas = new byte[16];

			for (int by = 0; by < bh; ++by)
			{
				for (int bx = 0; bx < bw; ++bx)
				{
					var block = offset + (by * bw + bx) * blockSize;
					var colour = block + (kind == 1 ? 0 : 8);
					var c0 = BitConverter.ToUInt16(data, colour);
					var c1 = BitConverter.ToUInt16(data, colour + 2);
					Rgb565(c0, colours, 0);
					Rgb565(c1, colours, 4);
					colours[3] = colours[7] = 0xFF;

					if (c0 > c1 || kind != 1)
					{
						Mix(colours, 8, 2, 1);
						Mix(colours, 12, 1, 2);
						colours[11] = colours[15] = 0xFF;
					}
					else
					{
						Mix(colours, 8, 1, 1);
						colours[11] = 0xFF;
						colours[12] = colours[13] = colours[14] = colours[15] = 0;
					}

					if (kind == 3)
					{
						for (int i = 0; i < 16; ++i) alphas[i] = (byte)(((data[block + i / 2] >> ((i & 1) * 4)) & 0xF) * 17);
					}
					else if (kind == 5)
					{
						DxtAlpha(data, block, alphas);
					}

					var codes = BitConverter.ToUInt32(data, colour + 4);

					for (int i = 0; i < 16; ++i)
					{
						var x = bx * 4 + (i & 3);
						var y = by * 4 + (i >> 2);
						if (x >= width || y >= height) continue;
						var code = (int)((codes >> (i * 2)) & 3) * 4;
						var at = (x + y * width) * 4;
						rgba[at] = colours[code];
						rgba[at + 1] = colours[code + 1];
						rgba[at + 2] = colours[code + 2];
						rgba[at + 3] = kind == 1 ? colours[code + 3] : alphas[i];
					}
				}
			}

			return rgba;
		}

		private static void Rgb565(int v, byte[] into, int at)
		{
			into[at] = (byte)(((v >> 11) & 31) * 255 / 31);
			into[at + 1] = (byte)(((v >> 5) & 63) * 255 / 63);
			into[at + 2] = (byte)((v & 31) * 255 / 31);
		}

		private static void Mix(byte[] c, int at, int w0, int w1)
		{
			for (int k = 0; k < 3; ++k) c[at + k] = (byte)((c[k] * w0 + c[4 + k] * w1) / (w0 + w1));
		}

		private static void DxtAlpha(byte[] data, int block, byte[] alphas)
		{
			var a = new int[8];
			a[0] = data[block];
			a[1] = data[block + 1];

			if (a[0] > a[1])
			{
				for (int i = 1; i < 7; ++i) a[i + 1] = ((7 - i) * a[0] + i * a[1]) / 7;
			}
			else
			{
				for (int i = 1; i < 5; ++i) a[i + 1] = ((5 - i) * a[0] + i * a[1]) / 5;
				a[6] = 0;
				a[7] = 255;
			}

			ulong bits = 0;
			for (int i = 0; i < 6; ++i) bits |= (ulong)data[block + 2 + i] << (8 * i);
			for (int i = 0; i < 16; ++i) alphas[i] = (byte)a[(int)((bits >> (3 * i)) & 7)];
		}

		#endregion

		#region Decoding

		private static byte[] Indices(bool fourBit, bool swizzled, int width, int height, int shiftWidth, int shiftHeight, byte[] data)
		{
			var bufferWidth = Math.Max(1 << Math.Clamp(shiftWidth, 0, MaxShift), width);
			var bufferHeight = Math.Max(1 << Math.Clamp(shiftHeight, 0, MaxShift), height);

			// images a multiple of 16 wide but not a power of two are swizzled at their own width
			var ownWidth = swizzled && (width & 0xF) == 0 && !IsPowerOfTwo(width);
			if (ownWidth) bufferWidth = width;

			var unswizzle = swizzled && (ownWidth || IsPowerOfTwo(bufferWidth) && (width % 32 == 0 || width == bufferWidth || width == 16));
			var bufferSize = bufferWidth * bufferHeight;
			var indices = new byte[width * height];

			for (int y = 0; y < height; ++y)
			{
				for (int x = 0; x < width; ++x)
				{
					var source = unswizzle ? Psmt8Address(x, y, bufferWidth) : x + y * bufferWidth;
					if (source >= bufferSize) continue;

					var column = source % bufferWidth;
					var row = source / bufferWidth;
					if (column < width && row < height)
					{
						var i = column + row * width;
						var at = fourBit ? i >> 1 : i;
						if (at < data.Length) indices[x + y * width] = fourBit ? (byte)((data[at] >> ((i & 1) * 4)) & 0xF) : data[at];
					}
				}
			}

			return indices;
		}

		// Swizzled 4-bit images: a PSMCT32 rectangle read back as PSMT4, in 128x128 pages side by side
		private static byte[] PagedPsmt4Indices(int width, int height, byte[] data)
		{
			var indices = new byte[width * height];
			var rowWords = Math.Max(width / 2, 1);

			for (int y = 0; y < height; ++y)
			{
				for (int x = 0; x < width; ++x)
				{
					var inPage = Psmt4PageAddress(x & 127, y & 127, out var shift);
					var pageRow = inPage / 256;
					var position = ((long)((y >> 7) * 32 + pageRow) * rowWords + (x >> 7) * 64) * 4 + inPage % 256;
					if (position < data.Length) indices[x + y * width] = (byte)((data[position] >> shift) & 0xF);
				}
			}

			return indices;
		}

		private static int Psmt4PageAddress(int x, int y, out int shift)
		{
			var block = ((x & ~0x1F) >> 1) * 128 + (y & ~0xF) * 2;
			var swap = (((y + 2) >> 2) & 1) * 4;
			var row = (((y & ~3) >> 1) + (y & 1)) & 7;
			var column = row * 256 + ((x + swap) & 7) * 4;
			shift = ((y >> 1) & 1) * 4;
			return block + column + ((x >> 3) & 3);
		}

		private static int Psmt8Address(int x, int y, int width)
		{
			var block = (y & ~0xF) * width + (x & ~0xF) * 2;
			var swap = (((y + 2) >> 2) & 1) * 4;
			var row = (((y & ~3) >> 1) + (y & 1)) & 7;
			var column = row * width * 2 + ((x + swap) & 7) * 4;
			var byteInColumn = ((y >> 1) & 1) + ((x >> 2) & 2);
			return block + column + byteInColumn;
		}

		private static byte[] ReadPalette(byte[] data, int type)
		{
			var count = type == PSMT4 ? 16 : 256;
			var palette = new byte[count * 4];
			if (data is null) return palette;
			var stored = Math.Min(count, data.Length >> 2);

			for (int i = 0; i < stored; ++i)
			{
				var slot = type == PSMT8 && (((i >> 3) ^ (i >> 4)) & 1) != 0 ? i ^ 0x18 : i;
				if (slot * 4 + 4 > data.Length) continue;
				palette[i * 4] = data[slot * 4];
				palette[i * 4 + 1] = data[slot * 4 + 1];
				palette[i * 4 + 2] = data[slot * 4 + 2];
				palette[i * 4 + 3] = FromGsAlpha(data[slot * 4 + 3]);
			}

			return palette;
		}

		private static void Direct(byte[] rgba, int type, int pixels, byte[] data)
		{
			var step = type == PSMCT32 ? 4 : type == PSMCT24 ? 3 : 2;

			for (int i = 0; i < pixels && (i + 1) * step <= data.Length; ++i)
			{
				var o = i * 4;
				var s = i * step;

				switch (type)
				{
					case PSMCT32:
						rgba[o] = data[s];
						rgba[o + 1] = data[s + 1];
						rgba[o + 2] = data[s + 2];
						rgba[o + 3] = FromGsAlpha(data[s + 3]);
						break;

					case PSMCT24:
						rgba[o] = data[s];
						rgba[o + 1] = data[s + 1];
						rgba[o + 2] = data[s + 2];
						rgba[o + 3] = 0xFF;
						break;

					default:
						var v = data[s] | (data[s + 1] << 8);
						rgba[o] = (byte)((v & 31) * 255 / 31);
						rgba[o + 1] = (byte)(((v >> 5) & 31) * 255 / 31);
						rgba[o + 2] = (byte)(((v >> 10) & 31) * 255 / 31);
						rgba[o + 3] = (byte)((v & 0x8000) != 0 ? 0xFF : 0);
						break;
				}
			}
		}

		private static bool IsPowerOfTwo(int value) => (value & (value - 1)) == 0;

		#endregion
	}
}
