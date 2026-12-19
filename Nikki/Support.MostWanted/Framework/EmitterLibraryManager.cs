using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Exception;
using Nikki.Support.Shared.Framework;
using Nikki.Support.MostWanted.Class;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;



namespace Nikki.Support.MostWanted.Framework
{
	/// <summary>
	/// A <see cref="Manager{T}"/> for the <see cref="EmitterLibrary"/> (chunk 0x0003BC00, in FRONTEND\PLATFORMS\*.BIN),
	/// which the EmitterSystem loader reads. Every library is written in one chunk, where the file had its first one; a
	/// chunk that is not as the game reads it is kept as it is, before it.
	/// </summary>
	public class EmitterLibraryManager : Manager<EmitterLibrary>, ITableChunk
	{
		// chunks that are kept as they are, with their headers
		private readonly List<byte[]> _kept = new List<byte[]>();

		// struct EmitterLibraryHeader of the chunk read, or as the front end platforms have it
		private byte[] _header = DefaultHeader();

		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		public override GameINT GameINT => GameINT.MostWanted;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		public override string GameSTR => GameINT.MostWanted.ToString();

		/// <summary>
		/// Name of this manager.
		/// </summary>
		public override string Name => "EmitterLibraries";

		/// <summary>
		/// Libraries are always exported serialized.
		/// </summary>
		public override bool AllowsNoSerialization => false;

		/// <summary>
		/// True if this <see cref="Manager{T}"/> is read-only.
		/// </summary>
		public override bool IsReadOnly => false;

		/// <summary>
		/// Gets a collection of type <see cref="Alignment"/>.
		/// </summary>
		public override Alignment Alignment { get; }

		/// <summary>
		/// Gets a collection type of this <see cref="Manager{T}"/>.
		/// </summary>
		public override Type CollectionType => typeof(EmitterLibrary);

		BinBlockID ITableChunk.ChunkID => BinBlockID.EmitterLibrary;

		bool ITableChunk.HasData => this.Count > 0 || this._kept.Count > 0;

		/// <summary>
		/// Initializes new instance of <see cref="EmitterLibraryManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public EmitterLibraryManager(Datamap db) : base(db)
		{
			this.Extender = 8;
			this.Alignment = Alignment.Default;
		}

		/// <summary>
		/// Throws if a library cannot be named so.
		/// </summary>
		/// <param name="cname">CollectionName to check.</param>
		public void CheckName(string cname)
		{
			if (String.IsNullOrWhiteSpace(cname))
			{
				throw new ArgumentNullException("CollectionName cannot be null, empty or whitespace");
			}

			if (cname.Any(_ => _ > 0x7F || Char.IsWhiteSpace(_)))
			{
				throw new ArgumentException("CollectionName can only have ASCII characters and no whitespace");
			}

			if (this.Find(cname) != null)
			{
				throw new CollectionExistenceException(cname);
			}
		}

		/// <summary>
		/// Checks whether CollectionName provided allows creation of a new collection.
		/// </summary>
		/// <param name="cname">CollectionName to check.</param>
		internal override void CreationCheck(string cname) => this.CheckName(cname);

		void ITableChunk.Read(BinaryReader br, Block block) => this.Disassemble(br, block);

		void ITableChunk.Write(BinaryWriter bw) => this.Assemble(bw);

		private static byte[] DefaultHeader()
		{
			var header = new byte[0x10];
			BitConverter.GetBytes(5).CopyTo(header, 0x4);
			BitConverter.GetBytes(2600).CopyTo(header, 0xC);
			return header;
		}

		/// <summary>
		/// Writes the chunks kept as they are, then one chunk with every library.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		internal override void Assemble(BinaryWriter bw)
		{
			foreach (var chunk in this._kept) bw.Write(chunk);
			if (this.Count == 0) return;

			var start = bw.BaseStream.Position;
			bw.WriteEnum(BinBlockID.EmitterLibrary);
			bw.Write(0);

			// the header starts at the first 16 byte boundary after the chunk header
			while (bw.BaseStream.Position % 0x10 != 0) bw.Write((byte)0x11);
			var header = (byte[])this._header.Clone();
			BitConverter.GetBytes(this.Count).CopyTo(header, 0x8);
			bw.Write(header);
			foreach (var library in this) library.Assemble(bw);

			var end = bw.BaseStream.Position;
			bw.BaseStream.Position = start + 4;
			bw.Write((int)(end - start - 8));
			bw.BaseStream.Position = end;
		}

		/// <summary>
		/// Disassembles data into separate collections in this manager.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		/// <param name="block"><see cref="Block"/> with offsets.</param>
		internal override void Disassemble(BinaryReader br, Block block)
		{
			this._kept.Clear();
			this._header = DefaultHeader();
			if (Block.IsNullOrEmpty(block)) return;
			if (block.BlockID != BinBlockID.EmitterLibrary) return;

			foreach (var offset in block.Offsets)
			{
				br.BaseStream.Position = offset + 4;
				var size = br.ReadInt32();
				var end = br.BaseStream.Position + size;
				var at = (br.BaseStream.Position + 0xF) & ~0xFL;
				var libraries = new List<EmitterLibrary>();
				byte[] header = null;

				// the first chunk the game reads is used; another is kept as it is
				var good = this.Count == 0 && at + 0x10 <= end && end <= br.BaseStream.Length;
				if (good)
				{
					br.BaseStream.Position = at;
					header = br.ReadBytes(0x10);
					var count = BitConverter.ToInt32(header, 0x8);
					good = count >= 0 && BitConverter.ToInt32(header, 0x0) == 0;
					for (int i = 0; good && i < count; ++i)
					{
						var library = new EmitterLibrary() { Manager = this };
						good = library.Read(br, end);
						if (good) libraries.Add(library);
					}
				}

				if (good && br.BaseStream.Position == end)
				{
					this._header = header;
					foreach (var library in libraries)
					{
						// libraries are named by their groups, which several can share
						var name = library.NameFromData();
						var unique = name;
						for (int number = 1; this.Find(unique) != null; ++number) unique = $"{name}_{number}";
						library.SetNameWithoutCheck(unique);
						this.Add(library);
					}
				}
				else
				{
					br.BaseStream.Position = offset;
					this._kept.Add(br.ReadBytes(size + 8));
				}
			}
		}

		/// <summary>
		/// Exports collection with CollectionName specified to a filename provided.
		/// </summary>
		/// <param name="cname">CollectionName of a collection to export.</param>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		/// <param name="serialized">True if collection exported should be serialized; false otherwise.</param>
		public override void Export(string cname, BinaryWriter bw, bool serialized = true)
		{
			var index = this.IndexOf(cname);

			if (index == -1)
			{
				throw new Exception($"Collection named {cname} does not exist");
			}

			this[index].Serialize(bw);
		}

		/// <summary>
		/// Imports collection from file provided and attempts to add it to the end of this
		/// <see cref="Manager{T}"/> in case it does not exist.
		/// </summary>
		/// <param name="type">Type of serialization of a collection.</param>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public override void Import(SerializeType type, BinaryReader br)
		{
			var header = new SerializationHeader();
			header.Read(br);

			if (header.ID != BinBlockID.Nikki)
			{
				throw new Exception($"Missing serialized header in the imported collection");
			}

			if (header.Game != this.GameINT)
			{
				throw new Exception($"Stated game inside collection is {header.Game}, while should be {this.GameINT}");
			}

			if (header.Name != this.Name)
			{
				throw new Exception($"Imported collection is not a collection of type {this.Name}");
			}

			var collection = new EmitterLibrary() { Manager = this };
			collection.Deserialize(br);

			var index = this.IndexOf(collection);

			if (index == -1) this.Add(collection);
			else if (type != SerializeType.Negate) this.Replace(collection, index);
		}
	}
}
