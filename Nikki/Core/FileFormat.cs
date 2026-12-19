using System;
using System.Collections.Generic;
using System.IO;
using Nikki.Reflection.Enum;
using Nikki.Support.World.Framework;
using Nikki.Utils;



namespace Nikki.Core
{
	/// <summary>
	/// Reads and writes the compression and encryption of whole files.
	/// </summary>
	internal static class FileFormat
	{
		private static readonly FileCompression[] s_underground1 = { FileCompression.Uncompressed, FileCompression.JDLZ, FileCompression.COMP };
		private static readonly FileCompression[] s_undercover =
		{
			FileCompression.Uncompressed, FileCompression.JDLZ, FileCompression.HUFF, FileCompression.RAWW, FileCompression.COMP, FileCompression.RFPK,
		};
		private static readonly FileCompression[] s_world =
		{
			FileCompression.Uncompressed, FileCompression.InPlace, FileCompression.JDLZ, FileCompression.HUFF, FileCompression.RAWW, FileCompression.COMP,
		};
		private static readonly FileCompression[] s_hotpursuit2 = { FileCompression.Uncompressed, FileCompression.COMP };
		private static readonly FileCompression[] s_others =
		{
			FileCompression.Uncompressed, FileCompression.JDLZ, FileCompression.HUFF, FileCompression.RAWW, FileCompression.COMP,
		};

		/// <summary>
		/// Formats the decompressor of a game reads.
		/// </summary>
		public static IReadOnlyList<FileCompression> Of(GameINT game) => game switch
		{
			GameINT.HotPursuit2 => s_hotpursuit2,
			GameINT.Underground1 => s_underground1,
			GameINT.Undercover => s_undercover,
			GameINT.World => s_world,
			_ => s_others,
		};

		// Where the header of a file compressed in place has a field whose meaning is not known: 0 in NFS World's GlobalC
		// and 2 in its other files
		private const int InPlaceField = 12;

		/// <summary>
		/// Tells how a file is stored.
		/// </summary>
		public static (FileCompression Compression, bool Encrypted, int InPlaceField) Read(GameINT game, string path)
		{
			if (!File.Exists(path)) return default;

			var head = new byte[16];
			int read;

			using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)) read = fs.Read(head, 0, head.Length);

			if (read < 4) return default;
			if (game == GameINT.World && read == head.Length && Interop.IsInPlace(head)) return (FileCompression.InPlace, false, BitConverter.ToInt32(head, InPlaceField));

			var compression = (LZCompressionType)BitConverter.ToInt32(head, 0) switch
			{
				LZCompressionType.JDLZ => FileCompression.JDLZ,
				LZCompressionType.HUFF => FileCompression.HUFF,
				LZCompressionType.RAWW => FileCompression.RAWW,
				LZCompressionType.COMP => FileCompression.COMP,
				LZCompressionType.RFPK => FileCompression.RFPK,
				_ => FileCompression.Uncompressed,
			};

			return (compression, game == GameINT.World && compression == FileCompression.Uncompressed && WorldCipher.IsEnciphered(head), 0);
		}

		/// <summary>
		/// Compresses or encrypts a file that was saved plain.
		/// </summary>
		/// <param name="game">Game of the file.</param>
		/// <param name="path">File to compress or encrypt.</param>
		/// <param name="compression">Compression to use.</param>
		/// <param name="encrypted">True to encrypt it.</param>
		/// <param name="inPlaceField">Field to keep in the header of a file compressed in place.</param>
		/// <returns>Warning, or null.</returns>
		public static string Write(GameINT game, string path, FileCompression compression, bool encrypted, int inPlaceField)
		{
			if (compression == FileCompression.Uncompressed && !encrypted)
			{

				return game == GameINT.World && !WorldCipher.LoadsPlain(ReadHead(path, 0x1A))
					? "The game can't read this language file unencrypted, because its first string block isn't named GLOBAL. Set SaveEncrypted to True and save it again."
					: null;

			}

			var data = File.ReadAllBytes(path);
			if (data.Length == 0) return null;

			if (encrypted)
			{

				// The game, and Binarius, tell an encrypted file by what it starts with
				WorldCipher.Encipher(data);
				if (!WorldCipher.IsEnciphered(data)) return "The file was saved unencrypted: only files that start with strings or textures, such as the language files, can be encrypted.";

			}
			else
			{

				data = compression switch
				{
					FileCompression.InPlace => Interop.CompressInPlace(data),
					FileCompression.JDLZ => Interop.Compress(data, LZCompressionType.JDLZ),
					FileCompression.HUFF => Interop.Compress(data, LZCompressionType.HUFF),
					FileCompression.RAWW => Interop.Compress(data, LZCompressionType.RAWW),
					FileCompression.COMP => Interop.Compress(data, LZCompressionType.COMP),
					FileCompression.RFPK => Interop.Compress(data, LZCompressionType.RFPK),
					_ => throw new ArgumentOutOfRangeException(nameof(compression)),
				};

				if (data is null) throw new InvalidDataException($"The file could not be compressed as {compression}.");
				if (compression == FileCompression.InPlace) BitConverter.TryWriteBytes(data.AsSpan(InPlaceField), inPlaceField);

			}

			File.WriteAllBytes(path, data);
			return null;
		}

		private static byte[] ReadHead(string path, int size)
		{
			using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
			var head = new byte[(int)Math.Min(size, fs.Length)];
			fs.Read(head, 0, head.Length);
			return head;
		}
	}
}
