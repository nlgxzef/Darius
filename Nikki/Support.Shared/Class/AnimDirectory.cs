using CoreExtensions.Conversions;
using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Interface;
using Nikki.Support.Shared.Parts.AnimParts;
using Nikki.Utils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;



namespace Nikki.Support.Shared.Class
{
	/// <summary>
	/// <see cref="AnimDirectory{TScene}"/> lists the in-game movies (NIS scenes) of a game, the files
	/// they load, and when the game plays them (BCHUNK_SPEED_ANIM_DIRECTORY).
	/// </summary>
	/// <typeparam name="TScene">Scene entry type of the game.</typeparam>
	public abstract class AnimDirectory<TScene> : Collectable, IAssembly where TScene : AnimScene, new()
	{
		#region Fields

		/// <summary>
		/// Number of scene entries in the data.
		/// </summary>
		public const int MaxScenes = 256;

		/// <summary>
		/// Number of file names in the data.
		/// </summary>
		public const int MaxFiles = 256;

		/// <summary>
		/// Length of a file name in the data, with its null terminator.
		/// </summary>
		public const int FileNameLength = 0x40;

		/// <summary>
		/// ID of the scene load data (SCENE_LOAD_DATA).
		/// </summary>
		public const uint LoadDataID = 0x00037060;

		/// <summary>
		/// ID of the scene mapping data (SCENE_MAPPING_DATA).
		/// </summary>
		public const uint MappingDataID = 0x00037070;

		/// <summary>
		/// Default CollectionName of the directory of a file.
		/// </summary>
		public const string DefaultName = "ANIM_DIRECTORY";

		#endregion

		#region Main Properties

		/// <summary>
		/// Collection name of the variable.
		/// </summary>
		public override string CollectionName { get; set; }

		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		public override GameINT GameINT => GameINT.None;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		public override string GameSTR => GameINT.None.ToString();

		/// <summary>
		/// Name of the manager written in serialized exports.
		/// </summary>
		[Browsable(false)]
		protected abstract string ManagerName { get; }

		/// <summary>
		/// Candidate lists in the order of the data, with how many items each can hold.
		/// </summary>
		[Browsable(false)]
		protected abstract (IList List, int Capacity)[] CandidateLists { get; }

		#endregion

		#region AccessModifiable Properties

		/// <summary>
		/// Scenes of the directory.
		/// </summary>
		[Category("Scenes")]
		public abstract List<TScene> Scenes { get; }

		/// <summary>
		/// Number of scenes.
		/// </summary>
		[AccessModifiable()]
		[Category("Scenes")]
		public int NumberOfScenes
		{
			get => this.Scenes.Count;
			set => this.Scenes.Resize(value);
		}

		/// <summary>
		/// Scenes the game can play at the start of a race.
		/// </summary>
		[Category("Race")]
		[TypeConverter(typeof(ExpandableListConverter<RaceStartAnimCandidate>))]
		public List<RaceStartAnimCandidate> RaceStartCandidates { get; } = new List<RaceStartAnimCandidate>();

		/// <summary>
		/// Number of race start candidates.
		/// </summary>
		[AccessModifiable()]
		[Category("Race")]
		public int NumberOfRaceStartCandidates
		{
			get => this.RaceStartCandidates.Count;
			set => this.RaceStartCandidates.Resize(value);
		}

		/// <summary>
		/// Scenes the game can play at the end of a race.
		/// </summary>
		[Category("Race")]
		[TypeConverter(typeof(ExpandableListConverter<RaceEndAnimCandidate>))]
		public List<RaceEndAnimCandidate> RaceEndCandidates { get; } = new List<RaceEndAnimCandidate>();

		/// <summary>
		/// Number of race end candidates.
		/// </summary>
		[AccessModifiable()]
		[Category("Race")]
		public int NumberOfRaceEndCandidates
		{
			get => this.RaceEndCandidates.Count;
			set => this.RaceEndCandidates.Resize(value);
		}

		/// <summary>
		/// Scenes the game can play at the start of an online race.
		/// </summary>
		[Category("Race")]
		[TypeConverter(typeof(ExpandableListConverter<OnlineRaceStartAnimCandidate>))]
		public List<OnlineRaceStartAnimCandidate> OnlineRaceStartCandidates { get; } = new List<OnlineRaceStartAnimCandidate>();

		/// <summary>
		/// Number of online race start candidates.
		/// </summary>
		[AccessModifiable()]
		[Category("Race")]
		public int NumberOfOnlineRaceStartCandidates
		{
			get => this.OnlineRaceStartCandidates.Count;
			set => this.OnlineRaceStartCandidates.Resize(value);
		}

		/// <summary>
		/// Race scenes each track can play when driven forward.
		/// </summary>
		[Category("Race")]
		[TypeConverter(typeof(ExpandableListConverter<TrackAnimEnableMask>))]
		public List<TrackAnimEnableMask> ForwardTrackMasks { get; } = new List<TrackAnimEnableMask>();

		/// <summary>
		/// Number of forward track masks.
		/// </summary>
		[AccessModifiable()]
		[Category("Race")]
		public int NumberOfForwardTrackMasks
		{
			get => this.ForwardTrackMasks.Count;
			set => this.ForwardTrackMasks.Resize(value);
		}

		/// <summary>
		/// Race scenes each track can play when driven in reverse.
		/// </summary>
		[Category("Race")]
		[TypeConverter(typeof(ExpandableListConverter<TrackAnimEnableMask>))]
		public List<TrackAnimEnableMask> ReverseTrackMasks { get; } = new List<TrackAnimEnableMask>();

		/// <summary>
		/// Number of reverse track masks.
		/// </summary>
		[AccessModifiable()]
		[Category("Race")]
		public int NumberOfReverseTrackMasks
		{
			get => this.ReverseTrackMasks.Count;
			set => this.ReverseTrackMasks.Resize(value);
		}

		#endregion

		#region Methods

		/// <summary>
		/// Assembles <see cref="AnimDirectory{TScene}"/> into a byte array.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Assemble(BinaryWriter bw)
		{
			var load = this.AssembleLoadData();
			var mapping = this.AssembleMappingData();

			bw.WriteEnum(BinBlockID.AnimDirectory);
			bw.Write(load.Length + mapping.Length + 0x10);
			bw.Write(LoadDataID);
			bw.Write(load.Length);
			bw.Write(load);
			bw.Write(MappingDataID);
			bw.Write(mapping.Length);
			bw.Write(mapping);
		}

		/// <summary>
		/// Disassembles array into <see cref="AnimDirectory{TScene}"/> properties.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with, at the start of the block.</param>
		public void Disassemble(BinaryReader br)
		{
			br.BaseStream.Position += 4;
			var size = br.ReadInt32();
			var end = br.BaseStream.Position + size;
			long load = -1, mapping = -1;

			while (br.BaseStream.Position + 8 <= end)
			{

				var id = br.ReadUInt32();
				var length = br.ReadInt32();

				if (id == LoadDataID) load = br.BaseStream.Position;
				else if (id == MappingDataID) mapping = br.BaseStream.Position;

				br.BaseStream.Position += length;

			}

			// Scenes first: the names they register are the names the candidates show
			if (load >= 0)
			{

				br.BaseStream.Position = load;
				this.DisassembleLoadData(br);

			}

			if (mapping >= 0)
			{

				br.BaseStream.Position = mapping;
				this.DisassembleMappingData(br);

			}

			br.BaseStream.Position = end;
		}

		private byte[] AssembleLoadData()
		{
			if (this.Scenes.Count > MaxScenes)
			{

				throw new InvalidDataException($"{this.CollectionName} has {this.Scenes.Count} scenes; the game reads {MaxScenes} at most");

			}

			var files = new List<string>();
			var entries = new List<(int SharedCount, int SharedStart, int SceneCount, int SceneStart)>();

			foreach (var scene in this.Scenes)
			{

				var shared = AnimScene.SplitFiles(scene.SharedFiles);
				var own = AnimScene.SplitFiles(scene.SceneFiles);
				entries.Add((shared.Length, AddFiles(files, shared), own.Length, AddFiles(files, own)));

			}

			if (files.Count > MaxFiles)
			{

				throw new InvalidDataException($"{this.CollectionName} lists {files.Count} files; the game reads {MaxFiles} at most");

			}

			var extra = new TScene().ExtraSize;

			using var ms = new MemoryStream();
			using var bw = new BinaryWriter(ms);

			bw.Write(this.Scenes.Count);

			for (int loop = 0; loop < this.Scenes.Count; ++loop)
			{

				var scene = this.Scenes[loop];
				var entry = entries[loop];

				bw.Write(scene.SceneName.BinHash());
				bw.Write(checked((byte)entry.SharedCount));
				bw.Write(checked((byte)entry.SharedStart));
				bw.Write(checked((byte)entry.SceneCount));
				bw.Write(checked((byte)entry.SceneStart));
				scene.WriteExtra(bw);

			}

			bw.WriteBytes(0, (MaxScenes - this.Scenes.Count) * (8 + extra));
			bw.Write(files.Count);

			foreach (var file in files)
			{

				if (file.Length >= FileNameLength)
				{

					throw new InvalidDataException($"File name {file} is longer than {FileNameLength - 1} characters");

				}

				bw.WriteNullTermUTF8(file, FileNameLength);

			}

			bw.WriteBytes(0, (MaxFiles - files.Count) * FileNameLength);
			return ms.ToArray();
		}

		// Returns where the files start in the file table, reusing a run that is already there
		private static int AddFiles(List<string> files, string[] names)
		{
			if (names.Length == 0) return 0;

			for (int start = 0; start + names.Length <= files.Count; ++start)
			{

				bool same = true;

				for (int i = 0; i < names.Length && same; ++i)
				{

					same = String.Equals(files[start + i], names[i], StringComparison.OrdinalIgnoreCase);

				}

				if (same) return start;

			}

			var result = files.Count;
			files.AddRange(names);
			return result;
		}

		private void DisassembleLoadData(BinaryReader br)
		{
			var count = Math.Min(br.ReadInt32(), MaxScenes);
			var extra = new TScene().ExtraSize;
			var start = br.BaseStream.Position;
			var entries = new List<(TScene Scene, uint Key, int SharedCount, int SharedStart, int SceneCount, int SceneStart)>();

			for (int loop = 0; loop < count; ++loop)
			{

				var scene = new TScene();
				var key = br.ReadUInt32();
				var sharedCount = br.ReadByte();
				var sharedStart = br.ReadByte();
				var sceneCount = br.ReadByte();
				var sceneStart = br.ReadByte();
				scene.ReadExtra(br);
				entries.Add((scene, key, sharedCount, sharedStart, sceneCount, sceneStart));

			}

			br.BaseStream.Position = start + MaxScenes * (8 + extra);
			var fileCount = Math.Min(br.ReadInt32(), MaxFiles);
			var files = new string[fileCount];

			for (int loop = 0; loop < fileCount; ++loop)
			{

				files[loop] = br.ReadNullTermUTF8(FileNameLength);

			}

			string Join(int first, int number) =>
				String.Join(AnimScene.FileSeparator, files.Skip(first).Take(Math.Min(number, Math.Max(0, fileCount - first))));

			this.Scenes.Clear();

			foreach (var (scene, key, sharedCount, sharedStart, sceneCount, sceneStart) in entries)
			{

				scene.SceneFiles = Join(sceneStart, sceneCount);
				scene.SharedFiles = Join(sharedStart, sharedCount);
				RegisterSceneName(key, AnimScene.SplitFiles(scene.SceneFiles));
				scene.SceneName = key.BinString(LookupReturn.EMPTY);
				this.Scenes.Add(scene);

			}
		}

		// A scene's hash is the hash of the name inside its file name: NIS\Scene_IntroNis01_BundleB.bun is IntroNis01
		private static void RegisterSceneName(uint key, string[] files)
		{
			foreach (var file in files)
			{

				var name = Path.GetFileNameWithoutExtension(file.Replace('\\', '/'));
				if (name.StartsWith("Scene_", StringComparison.OrdinalIgnoreCase)) name = name[6..];

				var bundle = name.LastIndexOf("_Bundle", StringComparison.OrdinalIgnoreCase);
				if (bundle > 0) name = name[..bundle];

				if (name.Length > 0 && name.BinHash(UInt32.MaxValue) == key)
				{

					name.BinHash(); // remembers the name
					return;

				}

			}
		}

		private byte[] AssembleMappingData()
		{
			var lists = this.CandidateLists;

			using var ms = new MemoryStream();
			using var bw = new BinaryWriter(ms);

			foreach (var (list, capacity) in lists)
			{

				if (list.Count > capacity)
				{

					throw new InvalidDataException($"{this.CollectionName} has {list.Count} items in a list that holds {capacity} at most");

				}

				bw.Write(list.Count);

			}

			foreach (var (list, capacity) in lists)
			{

				var size = RecordSize(list);

				foreach (AnimRecord record in list) record.Write(bw);

				bw.WriteBytes(0, (capacity - list.Count) * size);

			}

			return ms.ToArray();
		}

		private void DisassembleMappingData(BinaryReader br)
		{
			var lists = this.CandidateLists;
			var counts = new int[lists.Length];

			for (int loop = 0; loop < lists.Length; ++loop)
			{

				counts[loop] = br.ReadInt32();

			}

			for (int loop = 0; loop < lists.Length; ++loop)
			{

				var (list, capacity) = lists[loop];
				var type = list.GetType().GetGenericArguments()[0];
				var size = RecordSize(list);
				var start = br.BaseStream.Position;
				list.Clear();

				for (int i = 0; i < Math.Min(counts[loop], capacity); ++i)
				{

					var record = (AnimRecord)Activator.CreateInstance(type);
					record.Read(br);
					list.Add(record);

				}

				br.BaseStream.Position = start + capacity * size;

			}
		}

		private static int RecordSize(IList list) =>
			((AnimRecord)Activator.CreateInstance(list.GetType().GetGenericArguments()[0])).Size;

		/// <summary>
		/// Copies scenes and candidates of this directory into another one.
		/// </summary>
		/// <param name="result">Directory to copy into.</param>
		protected void CopyListsTo(AnimDirectory<TScene> result)
		{
			result.Scenes.Clear();

			foreach (var scene in this.Scenes)
			{

				result.Scenes.Add((TScene)scene.PlainCopy());

			}

			var from = this.CandidateLists;
			var to = result.CandidateLists;

			for (int loop = 0; loop < from.Length; ++loop)
			{

				to[loop].List.Clear();

				foreach (AnimRecord record in from[loop].List)
				{

					to[loop].List.Add(record.PlainCopy());

				}

			}
		}

		/// <summary>
		/// Serializes instance into a byte array and stores it in the file provided.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Serialize(BinaryWriter bw)
		{
			byte[] array;
			using (var ms = new MemoryStream())
			using (var writer = new BinaryWriter(ms))
			{

				writer.WriteNullTermUTF8(this.CollectionName);
				this.Assemble(writer);
				array = ms.ToArray();

			}

			array = Interop.Compress(array, LZCompressionType.RAWW);

			var header = new SerializationHeader(array.Length, this.GameINT, this.ManagerName);
			header.Write(bw);
			bw.Write(array.Length);
			bw.Write(array);
		}

		/// <summary>
		/// Deserializes byte array into an instance by loading data from the file provided.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public void Deserialize(BinaryReader br)
		{
			int size = br.ReadInt32();
			var array = Interop.Decompress(br.ReadBytes(size));

			using var ms = new MemoryStream(array);
			using var reader = new BinaryReader(ms);

			this.SetNameWithoutCheck(reader.ReadNullTermUTF8());
			this.Disassemble(reader);
		}

		/// <summary>
		/// Sets CollectionName without asking the manager.
		/// </summary>
		/// <param name="name">The name.</param>
		protected abstract void SetNameWithoutCheck(string name);

		/// <summary>
		/// Returns CollectionName, BinKey and GameSTR of this collection as a string value.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString()
		{
			return $"Collection Name: {this.CollectionName} | " +
				   $"Scenes: {this.Scenes.Count} | Game: {this.GameSTR}";
		}

		#endregion
	}
}
