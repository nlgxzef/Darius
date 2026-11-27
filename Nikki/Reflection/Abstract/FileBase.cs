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
