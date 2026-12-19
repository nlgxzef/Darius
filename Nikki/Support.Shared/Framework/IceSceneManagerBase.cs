using CoreExtensions.IO;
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
using System.Text;



namespace Nikki.Support.Shared.Framework
{
	/// <summary>
	/// A part of the ICE camera data of a game: its index (the last digit of its chunk ID), its
	/// name and how many scenes the game loads at most.
	/// </summary>
	/// <param name="Index">Index of the part: its chunk ID is 0x8003B200 + index.</param>
	/// <param name="Name">Name of the part.</param>
	/// <param name="Limit">How many scenes of the part the game loads at most.</param>
	public readonly record struct IcePartInfo(int Index, string Name, int Limit);

	/// <summary>
	/// A <see cref="Manager{T}"/> for <see cref="IceScene"/> collections: the scenes of the ICE
	/// camera chunks (0x8003B200 and on). Each part is written as one chunk, its scenes in the
	/// order of the manager, with the empty scenes of the file kept in place.
	/// </summary>
	/// <typeparam name="TScene">Scene type of the game.</typeparam>
	public abstract class IceSceneManagerBase<TScene> : Manager<TScene> where TScene : IceScene, new()
	{
		// Empty scenes after the last scene of each part, by part index
		private readonly Dictionary<int, int> _empty_scenes_after = new Dictionary<int, int>();

		/// <summary>
		/// Name of this manager.
		/// </summary>
		public override string Name => "IceScenes";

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
		public override Type CollectionType => typeof(TScene);

		/// <summary>
		/// Parts of the game in the order they are written, with their scene limits.
		/// </summary>
		public abstract IcePartInfo[] Parts { get; }

		/// <summary>
		/// Initializes new instance of the manager.
		/// </summary>
		/// <param name="db"><see cref="FileBase"/> to which this manager belongs to.</param>
		/// <param name="alignment">Alignment of the part chunks.</param>
		protected IceSceneManagerBase(FileBase db, Alignment alignment) : base(db)
		{
			this.Extender = 16;
			this.Alignment = alignment;
		}

		/// <summary>
		/// Returns true if the game has the part provided.
		/// </summary>
		/// <param name="part">Index of the part.</param>
		/// <returns>True if the game has the part; otherwise, false.</returns>
		public bool HasPart(int part) => this.Parts.Any(_ => _.Index == part);

		/// <summary>
		/// Returns true if the chunk ID provided is the ID of a part of the game.
		/// </summary>
		/// <param name="id">Chunk ID.</param>
		/// <returns>True if it is the ID of a part; otherwise, false.</returns>
		public bool IsPartID(uint id) => (id & ~0xFu) == IceScene.PartBaseID && this.HasPart((int)(id & 0xF));

		/// <summary>
		/// Creates a scene of the game.
		/// </summary>
		/// <returns>The new scene, with this manager set.</returns>
		protected abstract TScene CreateScene();

		/// <summary>
		/// Returns the key of the scene with the name provided, which the game looks it up by.
		/// </summary>
		/// <param name="cname">Name of the scene.</param>
		/// <returns>Key of the scene.</returns>
		protected virtual uint KeyFromName(string cname) => cname.BinHash();

		/// <summary>
		/// Assembles collection data into byte buffers.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		internal override void Assemble(BinaryWriter bw)
		{
			foreach (var info in this.Parts)
			{

				var scenes = this.Where(_ => _.PartIndex == info.Index).ToList();
				this._empty_scenes_after.TryGetValue(info.Index, out var after);
				if (scenes.Count == 0 && after == 0) continue;

				bw.GeneratePadding(this.Alignment);
				this.AssemblePart(bw, info.Index, scenes, after);

			}
		}

		private void AssemblePart(BinaryWriter bw, int part, IEnumerable<TScene> scenes, int emptyAfter)
		{
			bw.Write(IceScene.PartBaseID + (uint)part);
			bw.Write(-1);
			var start = bw.BaseStream.Position;

			foreach (var scene in scenes)
			{

				WriteEmptyScenes(bw, scene.EmptyScenesBefore);
				scene.Assemble(bw);

			}

			WriteEmptyScenes(bw, emptyAfter);

			var end = bw.BaseStream.Position;
			bw.BaseStream.Position = start - 4;
			bw.Write((int)(end - start));
			bw.BaseStream.Position = end;
		}

		private static void WriteEmptyScenes(BinaryWriter bw, int count)
		{
			for (int loop = 0; loop < count; ++loop)
			{

				bw.Write(IceScene.SceneID);
				bw.Write(8);
				bw.Write(0L);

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

			foreach (var offset in block.Offsets)
			{

				br.BaseStream.Position = offset;
				var id = br.ReadUInt32();
				if (!this.IsPartID(id)) continue;

				var size = br.ReadInt32();
				var part = (int)(id & 0xF);
				var empty = this.ReadScenes(br, br.BaseStream.Position + size, part, true, out var scenes);

				foreach (var scene in scenes) this.AddFromFile(scene);

				// Empty scenes at the end of a chunk come before the scenes of the next chunk of the part
				if (empty > 0)
				{

					var next = this._empty_scenes_after.TryGetValue(part, out var after) ? after : 0;
					this._empty_scenes_after[part] = next + empty;

				}

			}
		}

		// Reads the scenes of a part chunk; returns the number of empty scenes after the last one
		private int ReadScenes(BinaryReader br, long end, int part, bool keepEmpty, out List<TScene> scenes)
		{
			scenes = new List<TScene>();
			var empty = 0;

			while (br.BaseStream.Position + 8 <= end)
			{

				var position = br.BaseStream.Position;
				var id = br.ReadUInt32();
				var size = br.ReadInt32();

				if (id != IceScene.SceneID || size < 8 || position + 8 + size > end)
				{

					throw new InvalidDataException($"ICE {this.PartName(part)} cameras at 0x{position:X} hold a chunk that is not a scene (0x{id:X8})");

				}

				if (size == 8 && br.ReadUInt64() == 0)
				{

					++empty;
					continue;

				}

				br.BaseStream.Position = position;
				var scene = this.CreateScene();
				scene.SetPartWithoutCheck(part);
				scene.Disassemble(br);
				scene.EmptyScenesBefore = keepEmpty ? empty : 0;
				scenes.Add(scene);
				empty = 0;

			}

			br.BaseStream.Position = end;
			return keepEmpty ? empty : 0;
		}

		private void AddFromFile(TScene scene)
		{
			var index = this.IndexOfKey(scene.BinKey);

			if (index == -1)
			{

				this.Add(scene);
				return;

			}

			// The game appends the cameras of a scene it already has in the part
			var existing = this[index];

			if (existing.PartIndex == scene.PartIndex &&  !existing.CamerasKeptRaw && !scene.CamerasKeptRaw)
			{

				foreach (var camera in scene.Cameras) existing.Cameras.Add(camera);

			}
		}

		/// <summary>
		/// Returns the name of the part with the index provided.
		/// </summary>
		/// <param name="part">Index of the part.</param>
		/// <returns>Name of the part.</returns>
		public string PartName(int part)
		{
			foreach (var info in this.Parts) if (info.Index == part) return info.Name;
			return part.ToString();
		}

		private int IndexOfKey(uint key)
		{
			for (int loop = 0; loop < this.Count; ++loop)
			{

				if (this[loop].BinKey == key) return loop;

			}

			return -1;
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

			if (cname.Contains(' '))
			{

				throw new ArgumentException("CollectionName cannot contain whitespace");

			}

			if (cname.Length > IceScene.MaxCNameLength)
			{

				throw new ArgumentLengthException(IceScene.MaxCNameLength);

			}

			if (this.Find(cname) != null)
			{

				throw new CollectionExistenceException(cname);

			}

			var key = this.KeyFromName(cname);

			if (key == 0)
			{

				throw new ArgumentException("The hash of the scene name cannot be 0: the game reads such scenes as empty");

			}

			if (this.IndexOfKey(key) != -1)
			{

				throw new ArgumentException($"A scene with the hash 0x{key:X8} already exists");

			}
		}

		/// <summary>
		/// Exports collection with CollectionName specified to a filename provided. A plain
		/// export is a part chunk that holds the scene alone, which the game can load as it is.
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

			var scene = this[index];

			if (serialized) scene.Serialize(bw);
			else this.AssemblePart(bw, scene.PartIndex, new[] { scene }, 0);
		}

		/// <summary>
		/// Imports collection from file provided and attempts to add it to the end of
		/// this <see cref="Manager{T}"/> in case it does not exist. A plain file can be a part
		/// chunk, whose scenes are all imported, or a single scene sub chunk, which goes into
		/// the first part of the game (the first in <see cref="Parts"/>). A replaced scene keeps its empty scenes before it.
		/// </summary>
		/// <param name="type">Type of serialization of a collection.</param>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public override void Import(SerializeType type, BinaryReader br)
		{
			var position = br.BaseStream.Position;
			var header = new SerializationHeader();
			header.Read(br);

			if (header.ID == BinBlockID.Nikki)
			{

				if (header.Game != this.GameINT)
				{

					throw new Exception($"Stated game inside collection is {header.Game}, while should be {this.GameINT}");

				}

				if (header.Name != this.Name)
				{

					throw new Exception($"Imported collection is not a collection of type {this.Name}");

				}

				var collection = this.CreateScene();
				collection.Deserialize(br);
				this.ImportScene(type, collection);
				return;

			}

			br.BaseStream.Position = position;
			var id = br.ReadUInt32();
			var size = br.ReadInt32();

			if (this.IsPartID(id))
			{

				var part = (int)(id & 0xF);
				this.ReadScenes(br, br.BaseStream.Position + size, part, false, out var scenes);
				foreach (var scene in scenes) this.ImportScene(type, scene);

			}
			else if (id == IceScene.SceneID)
			{

				br.BaseStream.Position = position;
				var scene = this.CreateScene();
				scene.SetPartWithoutCheck(this.Parts[0].Index);
				scene.Disassemble(br);
				this.ImportScene(type, scene);

			}
			else
			{

				throw new InvalidDataException($"File is not an ICE camera part chunk or scene (0x{id:X8})");

			}
		}

		private void ImportScene(SerializeType type, TScene collection)
		{
			var index = this.IndexOfKey(collection.BinKey);

			if (index == -1)
			{

				this.Add(collection);

			}
			else if (type != SerializeType.Negate)
			{

				collection.EmptyScenesBefore = this[index].EmptyScenesBefore;
				this.Replace(collection, index);

			}
		}

		/// <summary>
		/// Returns a warning for each part with more scenes than the game loads, or null if none has.
		/// </summary>
		/// <returns>The warning, or null.</returns>
		internal string GetLimitWarning()
		{
			var sb = new StringBuilder();

			foreach (var info in this.Parts)
			{

				// The game finds scenes by hash: all empty scenes share one entry (hash 0)
				this._empty_scenes_after.TryGetValue(info.Index, out var empty);
				var count = 0;

				foreach (var scene in this)
				{

					if (scene.PartIndex != info.Index) continue;
					empty += scene.EmptyScenesBefore;
					++count;

				}

				if (empty > 0) ++count;

				if (count > info.Limit)
				{

					if (sb.Length > 0) sb.AppendLine();
					sb.Append($"IceScenes: {info.Name} has {count} scenes, but the game loads {info.Limit} at most and skips the rest.");

				}

			}

			return sb.Length > 0 ? sb.ToString() : null;
		}
	}
}
