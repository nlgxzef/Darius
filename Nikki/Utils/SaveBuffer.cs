using System;
using System.IO;
using System.Text;



namespace Nikki.Utils
{
	/// <summary>
	/// Writes a saved file in memory first, then to disk in one go.
	/// </summary>
	internal static class SaveBuffer
	{
		// Same encoding a BinaryWriter uses when none is given
		private static readonly Encoding _encoding = new UTF8Encoding(false, true);

		/// <summary>
		/// Size of the buffer of a file that is written to disk as it is assembled.
		/// </summary>
		public const int FileBufferSize = 1 << 20;

		/// <summary>
		/// Assembles a file in memory and writes it to the path given. Writing straight to a file is slow because
		/// blocks seek back to write their sizes, and every seek writes out what was buffered so far. The file is
		/// only replaced once it was assembled without errors.
		/// </summary>
		/// <param name="path">File to write.</param>
		/// <param name="capacity">Expected size of the file, which saves growing the buffer.</param>
		/// <param name="assemble">Writes the file's contents.</param>
		public static void Write(string path, int capacity, Action<BinaryWriter> assemble)
		{
			using var ms = new MemoryStream(Math.Max(capacity, 0));

			using (var bw = new BinaryWriter(ms, _encoding, true))
			{

				assemble(bw);

			}

			using var fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None, 1 << 16);
			fs.Write(ms.GetBuffer(), 0, (int)ms.Length);
		}

		/// <summary>
		/// Assembles a file in memory, as <see cref="Write"/> does, and returns its contents.
		/// </summary>
		/// <param name="capacity">Expected size of the file, which saves growing the buffer.</param>
		/// <param name="assemble">Writes the file's contents.</param>
		/// <returns>The file's contents.</returns>
		public static byte[] Assemble(int capacity, Action<BinaryWriter> assemble)
		{
			using var ms = new MemoryStream(Math.Max(capacity, 0));

			using (var bw = new BinaryWriter(ms, _encoding, true))
			{

				assemble(bw);

			}

			return ms.ToArray();
		}
	}
}
