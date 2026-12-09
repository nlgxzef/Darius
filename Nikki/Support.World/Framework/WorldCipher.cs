using Nikki.Reflection.Enum;
using System;



namespace Nikki.Support.World.Framework
{
	/// <summary>
	/// The cipher of NFS World's language files: each byte is XORed with the byte before it as stored, the first with
	/// 0x6B. The game leaves a file as it is when its text block is named GLOBAL at 0x14, so plain files load too.
	/// </summary>
	internal static class WorldCipher
	{
		private const byte Seed = 0x6B;

		/// <summary>
		/// True if the data starts with a block Nikki knows only once deciphered.
		/// </summary>
		/// <param name="data">Data of the file as stored.</param>
		public static bool IsEnciphered(byte[] data)
		{
			if (data == null || data.Length < 8) return false;
			if (Enum.IsDefined(typeof(BinBlockID), BitConverter.ToUInt32(data, 0))) return false;

			var head = new byte[4];
			head[0] = (byte)(data[0] ^ Seed);
			for (int i = 1; i < 4; ++i) head[i] = (byte)(data[i] ^ data[i - 1]);

			var id = BitConverter.ToUInt32(head, 0);
			return id == (uint)BinBlockID.STRBlocks || id == (uint)BinBlockID.TPKBlocks;
		}

		/// <summary>
		/// True if the game loads the plain data as it is: a string block named GLOBAL first, or a file the game does not
		/// load as a language file (as LanguageTextures).
		/// </summary>
		/// <param name="data">Plain data of the file.</param>
		public static bool LoadsPlain(byte[] data)
		{
			if (data.Length < 0x1A || BitConverter.ToUInt32(data, 0) != (uint)BinBlockID.STRBlocks) return true;
			return System.Text.Encoding.ASCII.GetString(data, 0x14, 6).Equals("GLOBAL", StringComparison.OrdinalIgnoreCase);
		}

		/// <summary>
		/// Deciphers the data in place.
		/// </summary>
		/// <param name="data">Data of the file as stored.</param>
		public static void Decipher(byte[] data)
		{
			for (int i = data.Length - 1; i > 0; --i) data[i] ^= data[i - 1];
			if (data.Length > 0) data[0] ^= Seed;
		}

		/// <summary>
		/// Enciphers the data in place.
		/// </summary>
		/// <param name="data">Plain data of the file.</param>
		public static void Encipher(byte[] data)
		{
			if (data.Length > 0) data[0] ^= Seed;
			for (int i = 1; i < data.Length; ++i) data[i] ^= data[i - 1];
		}
	}
}
