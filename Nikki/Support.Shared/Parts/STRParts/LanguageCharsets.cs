using Nikki.Core;
using Nikki.Reflection.Enum;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;



namespace Nikki.Support.Shared.Parts.STRParts
{
	/// <summary>
	/// Finds the character set of a Carbon, ProStreet or Undercover language file. The games keep it in only some
	/// of each language's files, so the retail ones are built in.
	/// </summary>
	internal static class LanguageCharsets
	{
		// Deflate: byte games, per game: GameINT name, int count, per language: name, int table.
		// Then int tables and the tables as they are in the files.
		private const string Resource = "Nikki.LanguageCharsets.dat";

		private static readonly Lazy<Dictionary<(GameINT, string), Charset>> _baked =
			new Lazy<Dictionary<(GameINT, string), Charset>>(ReadBaked);

		// The longest first, for Chinese_Simp and the like
		private static readonly Lazy<string[]> _languages = new Lazy<string[]>(() => _baked.Value.Keys
			.Select(_ => _.Item2).Distinct().OrderByDescending(_ => _.Length).ToArray());

		/// <summary>
		/// Language a file name starts with, like English in ENGLISH_FRONTEND.BIN, or null.
		/// </summary>
		internal static string GetLanguage(string path)
		{
			var name = Path.GetFileName(path ?? String.Empty);

			return _languages.Value.FirstOrDefault(_ => name.StartsWith(_ + "_", StringComparison.OrdinalIgnoreCase));
		}

		/// <summary>
		/// Whether the game uses the histogram inside a file for that file's strings.
		/// </summary>
		internal static bool UsesOwn(GameINT game, string path) =>
			// Undercover loads Supplement's, but reads every string with the Global one
			game != GameINT.Undercover ||
			!Path.GetFileName(path ?? String.Empty).EndsWith("_Supplement.bin", StringComparison.OrdinalIgnoreCase);

		/// <summary>
		/// Set of a file without a histogram of its own: the one in the language's Global file next to it, then the
		/// built-in one.
		/// </summary>
		/// <param name="game">Game of the file.</param>
		/// <param name="path">Real path of the file.</param>
		/// <param name="readPath">Gives the path to read a file from, if not itself.</param>
		internal static Charset Find(GameINT game, string path, Func<string, string> readPath)
		{
			if (game != GameINT.Carbon && game != GameINT.Prostreet && game != GameINT.Undercover) return null;

			var language = GetLanguage(path);

			if (language is null) return null;

			var name = Path.GetFileName(path);
			var global = name.Substring(0, language.Length) + "_Global.bin";
			Charset result = null;

			if (!String.Equals(name, global, StringComparison.OrdinalIgnoreCase))
			{

				var sibling = Path.Combine(Path.GetDirectoryName(path) ?? String.Empty, global);
				result = ReadFromFile(readPath is null ? sibling : readPath(sibling));

			}

			if (result is null && _baked.Value.TryGetValue((game, language), out var baked))
			{

				result = baked.PlainCopy() as Charset;

			}

			if (result != null) result.Name = language;

			return result;
		}

		private static Charset ReadFromFile(string path)
		{
			try
			{

				if (!File.Exists(path)) return null;

				byte[] data;

				using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
				using (var copy = new MemoryStream())
				{

					fs.CopyTo(copy);
					data = copy.ToArray();

				}

				if (data.Length >= 4 && System.Enum.IsDefined(typeof(LZCompressionType), BitConverter.ToInt32(data, 0)))
				{

					data = Interop.Decompress(data);

				}

				using var br = new BinaryReader(new MemoryStream(data));
				var length = br.BaseStream.Length;

				while (br.BaseStream.Position + 8 <= length)
				{

					var id = br.ReadEnum();
					var size = br.ReadInt32();
					var next = br.BaseStream.Position + size;

					if (size < 0 || next > length) return null;
					if (id == BinBlockID.LangFont && size >= new Charset().Size()) return Charset.Read(br);

					br.BaseStream.Position = next;

				}

				return null;

			}
			catch (IOException) { return null; }
			catch (UnauthorizedAccessException) { return null; }
		}

		private static BinBlockID ReadEnum(this BinaryReader br) => (BinBlockID)br.ReadUInt32();

		private static Dictionary<(GameINT, string), Charset> ReadBaked()
		{
			using var stream = typeof(LanguageCharsets).Assembly.GetManifestResourceStream(Resource);
			using var inflate = new DeflateStream(stream, CompressionMode.Decompress);
			using var memory = new MemoryStream();

			inflate.CopyTo(memory);
			memory.Position = 0;

			using var br = new BinaryReader(memory);
			var found = new List<(GameINT, string, int)>();

			for (int games = br.ReadByte(); games > 0; --games)
			{

				var game = (GameINT)System.Enum.Parse(typeof(GameINT), br.ReadString());

				for (int count = br.ReadInt32(); count > 0; --count) found.Add((game, br.ReadString(), br.ReadInt32()));

			}

			var tables = new Charset[br.ReadInt32()];

			for (int loop = 0; loop < tables.Length; ++loop) tables[loop] = Charset.Read(br);

			return found.ToDictionary(_ => (_.Item1, _.Item2), _ => tables[_.Item3]);
		}
	}
}
