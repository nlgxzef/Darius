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
	/// What a <see cref="CubeMap"/> needs of its manager.
	/// </summary>
	public interface ICubeMapManager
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
		/// Throws if a cube map cannot be named so.
		/// </summary>
		void CheckName(string cname);
	}

	/// <summary>
	/// <see cref="Manager{T}"/> of the reflection cube maps of car glass (chunk 0x30300201, "ColorCube"). The game keeps
	/// up to <see cref="MaxCount"/> in the order of the file, and the world picks one by its place in that order (the
	/// first one if there is no such place). They cannot be added or copied, only imported from a .dds cube map (over one
	/// of the same name, or as a new one while there are fewer than <see cref="MaxCount"/>) and removed. They are written
	/// where the file had them.
	/// </summary>
	/// <typeparam name="TMap">Cube map class of the game.</typeparam>
	public abstract class CubeMapManagerBase<TMap> : Manager<TMap>, ICubeMapManager where TMap : CubeMap, new()
	{
		/// <summary>
		/// Name of this manager.
		/// </summary>
		public override string Name => "CubeMaps";

		/// <summary>
		/// Most cube maps the game keeps.
		/// </summary>
		public const int MaxCount = 5;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		public override string GameSTR => this.GameINT.ToString();

		/// <summary>
		/// A plain export is the .dds file.
		/// </summary>
		public override bool AllowsNoSerialization => true;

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
		public override Type CollectionType => typeof(TMap);

		/// <summary>
		/// Initializes new instance of <see cref="CubeMapManagerBase{TMap}"/>.
		/// </summary>
		/// <param name="db"><see cref="FileBase"/> to which this manager belongs to.</param>
		protected CubeMapManagerBase(FileBase db) : base(db)
		{
			this.Extender = 1;
			this.Alignment = new Alignment(0x80, Alignment.AlignmentType.Modular);
		}

		/// <inheritdoc/>
		public void CheckName(string cname)
		{
			if (String.IsNullOrWhiteSpace(cname))
			{
				throw new ArgumentNullException("CollectionName cannot be null, empty or whitespace");
			}

			if (cname.Any(Char.IsWhiteSpace))
			{
				throw new ArgumentException("CollectionName cannot contain whitespace");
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
		/// Cube maps cannot be added or copied: they are imported from .dds cube maps.
		/// </summary>
		/// <param name="cname">CollectionName to check.</param>
		internal override void CreationCheck(string cname)
		{
			throw new NotSupportedException("Cube maps are imported from .dds cube maps instead of being added or copied");
		}

		/// <summary>
		/// Writes every cube map.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		internal override void Assemble(BinaryWriter bw)
		{
			var written = 0;
			this.AssembleRest(bw, ref written);
		}

		/// <summary>
		/// Writes the next cube map where the file had one; nothing if every one is written.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		/// <param name="offset">Where the file had the chunk.</param>
		/// <param name="written">How many were written so far.</param>
		internal void AssembleNext(BinaryWriter bw, long offset, ref int written)
		{
			if (written >= this.Count) return;
			if (bw.BaseStream.Position != offset) bw.GeneratePadding(this.Alignment);
			this[written++].Assemble(bw);
		}

		/// <summary>
		/// Writes the cube maps the file had no chunks for.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		/// <param name="written">How many were written so far.</param>
		internal void AssembleRest(BinaryWriter bw, ref int written)
		{
			while (written < this.Count)
			{
				bw.GeneratePadding(this.Alignment);
				this[written++].Assemble(bw);
			}
		}

		/// <summary>
		/// Disassembles data into separate collections in this manager.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		/// <param name="block"><see cref="Block"/> with offsets.</param>
		internal override void Disassemble(BinaryReader br, Block block)
		{
			if (Block.IsNullOrEmpty(block)) return;
			if (block.BlockID != BinBlockID.ColorCube) return;

			foreach (var offset in block.Offsets)
			{
				br.BaseStream.Position = offset + 4;
				var map = new TMap() { Manager = this };
				map.Load(br.ReadBytes(br.ReadInt32()));

				// named by their place, which is what the game picks them by
				var name = $"{CubeMap.DefaultName}_{this.Count}";
				for (int number = this.Count + 1; this.Find(name) != null; ++number) name = $"{CubeMap.DefaultName}_{number}";
				map.CollectionName = name;

				this.Add(map);
			}
		}

		/// <summary>
		/// Exports collection with CollectionName specified to a filename provided. A plain export is the .dds file.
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

			if (serialized) this[index].Serialize(bw);
			else bw.Write(this[index].GetData());
		}

		/// <summary>
		/// Imports a cube map from a .dds cube map, the chunk of one or a serialized one. A .dds file or a chunk
		/// replaces the cube map there is (it has no name of its own); a serialized one replaces the one of its name.
		/// </summary>
		/// <param name="type">Type of serialization of a collection.</param>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public override void Import(SerializeType type, BinaryReader br)
		{
			var position = br.BaseStream.Position;
			var header = new SerializationHeader();
			header.Read(br);

			var collection = new TMap() { Manager = this };

			if (header.ID != BinBlockID.Nikki)
			{
				br.BaseStream.Position = position;
				var data = br.ReadBytes((int)(br.BaseStream.Length - position));

				// the chunk of a cube map, as a game file has it
				if (data.Length >= 8 && BitConverter.ToUInt32(data, 0) == (uint)BinBlockID.ColorCube)
				{
					var size = BitConverter.ToInt32(data, 4);
					if (size < 0 || size > data.Length - 8) throw new InvalidDataException("The chunk of the cube map is cut short");
					data = data.AsSpan(8, size).ToArray();
				}

				collection.SetData(data);

				// the file has no name: the one of the file imported, as an export names it, or the next free place
				var file = (br.BaseStream as FileStream)?.Name;
				var name = file is null ? null : Path.GetFileNameWithoutExtension(file).ToUpperInvariant();
				if (String.IsNullOrEmpty(name) || this.Find(name) is null) name = $"{CubeMap.DefaultName}_{this.Count}";
				collection.SetName(name);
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

			if (index == -1)
			{
				if (this.Count >= MaxCount) throw new NotSupportedException($"The game keeps {MaxCount} cube maps: import over one of them, with the name of its file");
				this.Add(collection);
			}
			else if (type != SerializeType.Negate) this.Replace(collection, index);
		}
	}
}
