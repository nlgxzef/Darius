using Nikki.Core;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Interface;
using Nikki.Support.Shared.Parts.STRParts;
using System;
using System.Collections.Generic;
using System.IO;



namespace Nikki.Reflection.Abstract
{
    /// <summary>
    /// Very base class of any database.
    /// </summary>
	public abstract class FileBase : IGameSelectable
	{
        /// <summary>
        /// Game to which the class belongs to.
        /// </summary>
        public abstract GameINT GameINT { get; }

        /// <summary>
        /// Game string to which the class belongs to.
        /// </summary>
        public abstract string GameSTR { get; }

        /// <summary>
        /// List of <see cref="IManager"/> types that are used by this <see cref="FileBase"/>.
        /// </summary>
        public List<IManager> Managers { get; }

        /// <summary>
        /// Initializes new instance of <see cref="FileBase"/>.
        /// </summary>
        public FileBase() => this.Managers = new List<IManager>();

        /// <summary>
        /// True to load the managers added in v2.13, and files of NFS Hot Pursuit 2. While false, those managers are
        /// left out of the files made from now on and their chunks are kept as unhandled data, as in v2.12.
        /// </summary>
        public static bool ExperimentalManagers { get; set; }

        /// <summary>
        /// ID no chunk has, that loaders and savers switch on in place of the ID of an unhandled chunk (see
        /// <see cref="IsUnhandled"/>), so that it goes the way of chunks no manager reads.
        /// </summary>
        public const BinBlockID UnhandledChunk = (BinBlockID)UInt32.MaxValue;

        private static readonly HashSet<Type> s_experimental = new HashSet<Type>();
        private readonly HashSet<BinBlockID> _unhandled = new HashSet<BinBlockID>();

        /// <summary>
        /// Adds a manager that is experimental: only while <see cref="ExperimentalManagers"/> is true. Otherwise
        /// the chunks it reads are kept as they are, as chunks no manager reads.
        /// </summary>
        /// <param name="manager">Manager to add.</param>
        /// <param name="chunks">Chunks the loader and saver handle for it, apart from the chunks of table
        /// managers, which are unhandled when their manager is not in the file.</param>
        protected void AddExperimental(IManager manager, params BinBlockID[] chunks)
        {
            lock (s_experimental) s_experimental.Add(manager.GetType());

            if (ExperimentalManagers) this.Managers.Add(manager);
            else foreach (var chunk in chunks) this._unhandled.Add(chunk);
        }

        /// <summary>
        /// True if the chunk belongs to an experimental manager this file was made without, so it is loaded and
        /// saved as it is.
        /// </summary>
        /// <param name="id">ID of the chunk.</param>
        public bool IsUnhandled(BinBlockID id) => this._unhandled.Contains(id);

        /// <summary>
        /// True if the manager is one of the experimental ones (see <see cref="ExperimentalManagers"/>).
        /// </summary>
        /// <param name="manager">Manager to check.</param>
        public static bool IsExperimental(IManager manager)
        {
            if (manager is null) return false;
            if (manager.GameINT == Core.GameINT.HotPursuit2) return true;
            lock (s_experimental) return s_experimental.Contains(manager.GetType());
        }

        private string _languageFile;

        /// <summary>
        /// Character set for the strings of this file, in the games that don't keep one inside each STRBlock.
        /// </summary>
        internal Charset Charset { get; private set; }

        /// <summary>
        /// Language of this file, or its name if it doesn't start with one.
        /// </summary>
        internal string Language { get; private set; }

        /// <summary>
        /// Chooses the character set by the file's real path. To call before loading, and for a new file. The set
        /// stays until this is called again or the file has a histogram of its own.
        /// </summary>
        /// <param name="path">Real path of the file, not a temporary one it is read from or saved to.</param>
        /// <param name="readPath">Gives the path to read another file of the game from, if not itself.</param>
        public void SetLanguageFile(string path, Func<string, string> readPath = null)
        {
            this._languageFile = path ?? String.Empty;
            this.Language = LanguageCharsets.GetLanguage(this._languageFile) ?? Path.GetFileNameWithoutExtension(this._languageFile);
            this.Charset = LanguageCharsets.Find(this.GameINT, this._languageFile, readPath);
        }

        /// <summary>
        /// Takes the histogram inside the file that is being loaded, where the game uses it.
        /// </summary>
        internal void LoadCharset(BinaryReader br, Options options, Block histograms)
        {
            if (this._languageFile is null) this.SetLanguageFile(options.File);
            if (Block.IsNullOrEmpty(histograms) || !LanguageCharsets.UsesOwn(this.GameINT, this._languageFile)) return;

            br.BaseStream.Position = histograms.Offsets[0] + 4;

            if (br.ReadInt32() < new Charset().Size()) return;

            var own = Charset.Read(br);
            own.Name = this.Language;
            this.Charset = own;
        }

        private FileCompression _saveCompression;
        private bool _saveEncrypted;
        private int _inPlaceField;

        /// <summary>
        /// Compression the file had when it was loaded.
        /// </summary>
        public FileCompression OriginalCompression { get; private set; }

        /// <summary>
        /// True if the file was encrypted when it was loaded, as NFS World's language files are.
        /// </summary>
        public bool OriginallyEncrypted { get; private set; }

        /// <summary>
        /// Compression the file is saved with unless another one is set: the one it had in NFS World, none in other games.
        /// </summary>
        public FileCompression DefaultCompression =>
            this.GameINT == GameINT.World && System.Linq.Enumerable.Contains(this.SaveCompressions, this.OriginalCompression)
                ? this.OriginalCompression
                : FileCompression.Uncompressed;

        /// <summary>
        /// True if the file is saved encrypted unless set otherwise: if it was encrypted, in NFS World.
        /// </summary>
        public bool DefaultEncrypted => this.CanBeEncrypted && this.OriginallyEncrypted;

        /// <summary>
        /// Compressions the file can be saved with.
        /// </summary>
        public IReadOnlyList<FileCompression> SaveCompressions => FileFormat.Of(this.GameINT);

        /// <summary>
        /// Compression to save the file with; <see cref="DefaultCompression"/> unless this is set.
        /// </summary>
        public FileCompression SaveCompression
        {
            get => this._saveCompression;
            set
            {
                if (!System.Linq.Enumerable.Contains(this.SaveCompressions, value))
                    throw new ArgumentException($"{this.GameSTR} files can't be saved as {value}; use {String.Join(", ", this.SaveCompressions)}.");

                if (value != FileCompression.Uncompressed && this._saveEncrypted) throw new ArgumentException(CompressedAndEncrypted);
                this._saveCompression = value;
            }
        }

        /// <summary>
        /// True if files of the game can be encrypted, which only NFS World's can.
        /// </summary>
        public bool CanBeEncrypted => this.GameINT == GameINT.World;

        /// <summary>
        /// True to save the file encrypted; <see cref="DefaultEncrypted"/> unless this is set.
        /// </summary>
        public bool SaveEncrypted
        {
            get => this._saveEncrypted;
            set
            {
                if (value && !this.CanBeEncrypted) throw new ArgumentException($"{this.GameSTR} files can't be encrypted.");
                if (value && this._saveCompression != FileCompression.Uncompressed) throw new ArgumentException(CompressedAndEncrypted);
                this._saveEncrypted = value;
            }
        }

        private const string CompressedAndEncrypted = "A file can't be saved both compressed and encrypted.";

        /// <summary>
        /// Reads how the file being loaded is stored, and sets how it is saved by default.
        /// </summary>
        internal void ReadFormat(Options options)
        {
            (this.OriginalCompression, this.OriginallyEncrypted, this._inPlaceField) = FileFormat.Read(this.GameINT, options.File);
            this._saveCompression = this.DefaultCompression;
            this._saveEncrypted = this.DefaultEncrypted;
        }

        /// <summary>
        /// Compresses or encrypts the file that was just saved plain, if set to.
        /// </summary>
        /// <param name="options">Options the file was saved with.</param>
        /// <param name="warning">Warning of the saver, or null.</param>
        /// <returns>All warnings, or null.</returns>
        internal string WriteFormat(Options options, string warning) =>
            SaveWarnings.Combine(warning, FileFormat.Write(this.GameINT, options.File, this._saveCompression, this._saveEncrypted, this._inPlaceField));

        /// <summary>
        /// Loads all data in the database using options passed.
        /// </summary>
        /// <param name="options"><see cref="Options"/> that are used to load data.</param>
        public abstract void Load(Options options);

        /// <summary>
        /// Saves all data in the database using options passed.
        /// </summary>
        /// <param name="options"><see cref="Options"/> that are used to save data.</param>
        public abstract string Save(Options options);

        /// <summary>
        /// Exports collection by writing its data to a <see cref="BinaryWriter"/> provided.
        /// </summary>
        /// <param name="manager">Name of <see cref="IManager"/> to which collection belongs to.</param>
        /// <param name="cname">CollectionName of collection to export.</param>
        /// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
        /// <param name="serialized">True if collection should be serialized; false if plainly 
        /// exported.</param>
        public abstract void Export(string manager, string cname, BinaryWriter bw, bool serialized = true);

        /// <summary>
        /// Imports collection by reading its data from a <see cref="BinaryReader"/> provided.
        /// </summary>
        /// <param name="type"><see cref="SerializeType"/> type of importing collection.</param>
        /// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
        public abstract void Import(SerializeType type, BinaryReader br);

        /// <summary>
        /// Imports collection by reading its data from a <see cref="BinaryReader"/> provided.
        /// </summary>
        /// <param name="type"><see cref="SerializeType"/> type of importing collection.</param>
        /// <param name="manager">Name of <see cref="IManager"/> to invoke for import.</param>
        /// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
        public abstract void Import(SerializeType type, string manager, BinaryReader br);

        /// <summary>
        /// Gets <see cref="IManager"/> with name specified.
        /// </summary>
        /// <param name="name">Name of <see cref="IManager"/> to get.</param>
        /// <returns><see cref="IManager"/>, if exists; null otherwise.</returns>
        public IManager this[string name] => this.Managers.Find(_ => _.Name == name);

        /// <summary>
        /// Gets <see cref="IManager"/> with type specified.
        /// </summary>
        /// <param name="type"><see cref="Type"/> of <see cref="IManager"/> to get.</param>
        /// <returns><see cref="IManager"/>, if exists; null otherwise.</returns>
        public IManager this[Type type] => this.GetManager(type);

        /// <summary>
        /// Gets <see cref="IManager"/> with name specified.
        /// </summary>
        /// <param name="name">Name of <see cref="IManager"/> to get.</param>
        /// <returns><see cref="IManager"/>, if exists; null otherwise.</returns>
        public IManager GetManager(string name) => this.Managers.Find(_ => _.Name == name);

        /// <summary>
        /// Gets <see cref="IManager"/> with type specified.
        /// </summary>
        /// <param name="type"><see cref="Type"/> of <see cref="IManager"/> to get.</param>
        /// <returns><see cref="IManager"/>, if exists; null otherwise.</returns>
        public IManager GetManager(Type type)
        {
            foreach (var manager in this.Managers)
            {

                if (manager.GetType() == type) return manager;

            }

            return null;
        }

        /// <summary>
        /// Gets information about <see cref="FileBase"/> database.
        /// </summary>
		/// <returns>Info about this database as a string value.</returns>
        public abstract string GetDatabaseInfo();
    }
}
