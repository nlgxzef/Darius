using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Exception;
using Nikki.Support.Shared.Class;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;



namespace Nikki.Support.Shared.Framework
{
	/// <summary>
	/// What a font needs from the manager it belongs to.
	/// </summary>
	public interface IFontManager
	{
		/// <summary>
		/// Game of the manager.
		/// </summary>
		GameINT GameINT { get; }

		/// <summary>
		/// Name of the manager.
		/// </summary>
		string Name { get; }

		/// <summary>
		/// Throws if a font cannot have the name given.
		/// </summary>
		void CheckName(string cname);
	}

	/// <summary>
	/// A <see cref="Manager{T}"/> of the fonts of a file, each of which is a chunk of its own. Fonts are written where
	/// the file had fonts, in the order of the manager, so that the chunks between them stay in place.
	/// </summary>
	/// <typeparam name="TFont">Font type of the game.</typeparam>
	public abstract class FontManagerBase<TFont> : Manager<TFont>, IFontManager where TFont : FontBase, new()
	{
		// chunks that could not be read as fonts, kept as they are
		private readonly List<byte[]> _unread = new List<byte[]>();

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		public override string GameSTR => this.GameINT.ToString();

		/// <summary>
		/// If true, manager can export and import non-serialized collection; otherwise, false.
		/// </summary>
		public override bool AllowsNoSerialization => true;

		/// <summary>
		/// True if this <see cref="Manager{T}"/> is read-only; otherwise, false.
		/// </summary>
		public override bool IsReadOnly => false;

		/// <summary>
		/// Indicates required alighment when this manager is being serialized.
		/// </summary>
		public override Alignment Alignment { get; }

		/// <summary>
		/// Gets a collection and unit element type in this manager.
		/// </summary>
		public override Type CollectionType => typeof(TFont);

		/// <summary>
		/// ID of the chunk of a font.
		/// </summary>
		public abstract BinBlockID ChunkID { get; }

		/// <summary>
		/// Initializes new instance of the manager.
		/// </summary>
		/// <param name="db"><see cref="FileBase"/> to which this manager belongs to.</param>
		protected FontManagerBase(FileBase db) : base(db)
		{
			this.Extender = 4;
			this.Alignment = new Alignment(0x80, Alignment.AlignmentType.Modular);
		}

		/// <inheritdoc/>
		public void CheckName(string cname) => this.CreationCheck(cname);

		/// <summary>
		/// Assembles collection data into byte buffers.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		internal override void Assemble(BinaryWriter bw)
		{
			var written = 0;
			this.AssembleRest(bw, ref written);
		}

		/// <summary>
		/// Writes the next font where the file had a font chunk; nothing if every font is written.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		/// <param name="offset">Where the file had the chunk.</param>
		/// <param name="written">How many fonts were written so far.</param>
		internal void AssembleNext(BinaryWriter bw, long offset, ref int written)
		{
			if (written >= this.Count + this._unread.Count) return;

			// a font that moves keeps its place within 0x100 bytes
			if (bw.BaseStream.Position != offset) bw.GenerateAlignment(offset, BinBlockID.FEngFont);
			this.AssembleFont(bw, written++);
		}

		/// <summary>
		/// Writes the fonts the file had no chunks for.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		/// <param name="written">How many fonts were written so far.</param>
		internal void AssembleRest(BinaryWriter bw, ref int written)
		{
			while (written < this.Count + this._unread.Count)
			{
				bw.GeneratePadding(this.Alignment);
				this.AssembleFont(bw, written++);
			}
		}

		private void AssembleFont(BinaryWriter bw, int index)
		{
			if (index < this.Count) this[index].Assemble(bw);
			else bw.Write(this._unread[index - this.Count]);
		}

		/// <summary>
		/// Disassembles data into separate collections in this manager.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		/// <param name="block"><see cref="Block"/> with offsets.</param>
		internal override void Disassemble(BinaryReader br, Block block)
		{
			if (Block.IsNullOrEmpty(block)) return;
			if (block.BlockID != this.ChunkID) return;

			foreach (var offset in block.Offsets)
			{
				br.BaseStream.Position = offset + 4;
				var data = br.ReadBytes(br.ReadInt32());
				var font = new TFont() { Manager = this };

				if (font.Load(data, this.NameToList)) this.Add(font);
				else this._unread.Add(BitConverter.GetBytes((uint)this.ChunkID).Concat(BitConverter.GetBytes(data.Length)).Concat(data).ToArray());
			}
		}

		// a font without a name, or with the name of another one, is listed with a number after it
		private string NameToList(string name)
		{
			if (String.IsNullOrWhiteSpace(name)) name = "FONT";
			name = String.Concat(name.Select(_ => Char.IsWhiteSpace(_) ? '_' : _));
			if (this.Find(name) is null) return name;
			int number = 1;
			while (this.Find($"{name}_{number}") != null) ++number;
			return $"{name}_{number}";
		}

		/// <summary>
		/// Checks whether CollectionName provided allows creation of a new collection.
		/// </summary>
		/// <param name="cname">CollectionName to check.</param>
		internal override void CreationCheck(string cname)
		{
			if (String.IsNullOrWhiteSpace(cname))
			{
				throw new ArgumentNullException("CollectionName cannot be null, empty or whitespace");
			}

			if (cname.Any(Char.IsWhiteSpace))
			{
				throw new ArgumentException("CollectionName cannot contain whitespace");
			}

			if (cname.Length >= FEngFont.NameLength)
			{
				throw new ArgumentLengthException(FEngFont.NameLength - 1);
			}

			if (cname.Any(_ => _ > 0x7F))
			{
				throw new ArgumentException("CollectionName can only have ASCII characters");
			}

			if (this.Find(cname) != null)
			{
				throw new CollectionExistenceException(cname);
			}
		}

		/// <summary>
		/// Exports collection with CollectionName specified to a filename provided. A plain export is the chunk of the
		/// font, as a game file has it.
		/// </summary>
		/// <param name="cname">CollectionName of a collection to export.</param>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		/// <param name="serialized">True if collection exported should be serialized;
		/// false otherwise.</param>
		public override void Export(string cname, BinaryWriter bw, bool serialized = true)
		{
			var index = this.IndexOf(cname);

			if (index == -1)
			{
				throw new Exception($"Collection named {cname} does not exist");
			}

			if (serialized) this[index].Serialize(bw);
			else this[index].Assemble(bw);
		}

		/// <summary>
		/// Imports collection from file provided and attempts to add it to the end of
		/// this <see cref="Manager{T}"/> in case it does not exist.
		/// </summary>
		/// <param name="type">Type of serialization of a collection.</param>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public override void Import(SerializeType type, BinaryReader br)
		{
			var position = br.BaseStream.Position;
			var header = new SerializationHeader();
			header.Read(br);

			var collection = new TFont() { Manager = this };

			if (header.ID != BinBlockID.Nikki)
			{
				br.BaseStream.Position = position;
				var id = br.ReadUInt32();
				var size = br.ReadInt32();
				if (id != (uint)this.ChunkID || size < 0 || br.BaseStream.Position + size > br.BaseStream.Length || !collection.Load(br.ReadBytes(size)))
				{
					throw new InvalidDataException($"The file is not a font of {this.GameINT} (chunk 0x{(uint)this.ChunkID:X8})");
				}
			}
			else
			{
				if (header.Game != this.GameINT)
				{
					throw new Exception($"Stated game inside collection is {header.Game}, while should be {this.GameINT}");
				}

				if (header.Name != this.Name)
				{
					throw new Exception($"Imported collection is not a collection of type {this.Name}");
				}

				collection.Deserialize(br);
			}

			var index = this.IndexOf(collection);

			if (index == -1) this.Add(collection);
			else if (type != SerializeType.Negate) this.Replace(collection, index);
		}
	}
}
