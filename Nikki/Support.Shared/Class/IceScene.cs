using CoreExtensions.Conversions;
using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Interface;
using Nikki.Support.Shared.Parts.IceParts;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.Shared.Class
{
	/// <summary>
	/// <see cref="IceScene"/> is a scene of the ICE camera data: the cameras of an in-game movie,
	/// a replay, a marker or a camera shake. The name of the scene is the name the game looks it up by.
	/// </summary>
	public abstract class IceScene : Collectable, IAssembly
	{
		#region Fields

		private int _part_index;
		private int _empty_scenes_before;

		// Camera data whose sizes did not add up to the scene, kept as it is
		private byte[] _raw_cameras;
		private int _raw_camera_count;

		/// <summary>
		/// ID of the scene sub chunk.
		/// </summary>
		public const uint SceneID = 0x0003B210;

		/// <summary>
		/// ID of the chunk of the first part; the ID of a part is this plus its index.
		/// </summary>
		public const uint PartBaseID = 0x8003B200;

		/// <summary>
		/// Size of an empty scene sub chunk, with its header.
		/// </summary>
		public const int EmptySceneSize = 0x10;

		/// <summary>
		/// Maximum length of the CollectionName.
		/// </summary>
		public const int MaxCNameLength = 0x7F;

		#endregion

		#region Main Properties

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
		/// Offset of the length of a camera, in seconds; -1 if the game has none.
		/// </summary>
		[Browsable(false)]
		protected abstract int CameraLengthOffset { get; }

		/// <summary>
		/// Offset of the key count that chooses the list of the scene a camera goes into; -1 if none.
		/// </summary>
		[Browsable(false)]
		protected abstract int CameraListSelectorOffset { get; }

		/// <summary>
		/// Bin key of the scene name, which the game looks the scene up by.
		/// </summary>
		[Category("Main")]
		[TypeConverter(typeof(HexConverter))]
		public virtual uint BinKey => this.CollectionName.BinHash();

		/// <summary>
		/// True if the cameras of the scene could not be told apart and are kept as one block.
		/// </summary>
		[Category("Cameras")]
		public bool CamerasKeptRaw => this._raw_cameras != null;

		#endregion

		#region Properties

		/// <summary>
		/// Index of the part of the ICE camera data the scene belongs to: the last digit of
		/// the chunk ID of the part (0x8003B200 + index). Each game names its parts in its Part property.
		/// </summary>
		[Browsable(false)]
		public int PartIndex
		{
			get => this._part_index;
			set
			{
				if (!this.IsPartAllowed(value))
				{

					throw new ArgumentException($"{this.GameSTR} has no ICE camera part {value}");

				}

				this._part_index = value;
			}
		}

		/// <summary>
		/// Number of empty scenes the file has right before this scene. The game loads an
		/// entry with hash 0 for them; they are kept so that files write back as they were.
		/// They belong to the file, not to the scene: exports leave them out, and a replaced
		/// scene keeps the ones of the scene it replaces.
		/// </summary>
		[Category("Main")]
		public int EmptyScenesBefore
		{
			get => this._empty_scenes_before;
			internal set
			{
				if (value < 0) throw new ArgumentOutOfRangeException(nameof(value), "Number of empty scenes cannot be negative");
				this._empty_scenes_before = value;
			}
		}

		/// <summary>
		/// Cameras of the scene, in the order of the file.
		/// </summary>
		[Category("Cameras")]
		[TypeConverter(typeof(ExpandableListConverter<IceCamera>))]
		public List<IceCamera> Cameras { get; } = new List<IceCamera>();

		/// <summary>
		/// Number of cameras of the scene.
		/// </summary>
		[Category("Cameras")]
		public int NumberOfCameras => this._raw_cameras != null ? this._raw_camera_count : this.Cameras.Count;

		/// <summary>
		/// Size of the scene data in bytes, without its chunk header.
		/// </summary>
		[Category("Cameras")]
		public int DataSize => 8 + this.GetCameraDataSize();

		#endregion

		#region Methods

		/// <summary>
		/// Returns true if the game has the part provided.
		/// </summary>
		/// <param name="part">The part.</param>
		/// <returns>True if the game has the part; otherwise, false.</returns>
		protected abstract bool IsPartAllowed(int part);

		/// <summary>
		/// Returns the size of the camera that starts at the offset provided, or -1 if it
		/// cannot be worked out.
		/// </summary>
		/// <param name="data">Scene data.</param>
		/// <param name="offset">Offset of the camera in the data.</param>
		/// <returns>Size of the camera in bytes.</returns>
		protected abstract int GetCameraSize(byte[] data, int offset);

		/// <summary>
		/// Sets CollectionName without asking the manager.
		/// </summary>
		/// <param name="name">The name.</param>
		protected abstract void SetNameWithoutCheck(string name);

		/// <summary>
		/// Sets the part without checking it.
		/// </summary>
		/// <param name="part">Index of the part.</param>
		internal void SetPartWithoutCheck(int part) => this._part_index = part;

		/// <summary>
		/// Returns the name of the scene with the key provided, in the part of this scene.
		/// </summary>
		/// <param name="key">Key of the scene.</param>
		/// <returns>Name of the scene.</returns>
		protected virtual string NameFromKey(uint key) => key == 0 ? "0x00000000" : key.BinString(LookupReturn.EMPTY);

		/// <summary>
		/// Creates a camera of the game from its raw bytes.
		/// </summary>
		/// <param name="data">Raw bytes of the camera.</param>
		/// <returns>The camera.</returns>
		protected virtual IceCamera CreateCamera(byte[] data) =>
			new IceCamera(data, this.CameraLengthOffset, this.CameraListSelectorOffset);

		private int GetCameraDataSize()
		{
			if (this._raw_cameras != null) return this._raw_cameras.Length;

			var size = 0;
			foreach (var camera in this.Cameras) size += camera.Size;
			return size;
		}

		/// <summary>
		/// Assembles <see cref="IceScene"/> into a scene sub chunk.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Assemble(BinaryWriter bw)
		{
			bw.Write(SceneID);
			bw.Write(this.DataSize);
			bw.Write(this.BinKey);
			bw.Write(this.NumberOfCameras);

			if (this._raw_cameras != null)
			{

				bw.Write(this._raw_cameras);

			}
			else
			{

				foreach (var camera in this.Cameras) bw.Write(camera.Data);

			}
		}

		/// <summary>
		/// Disassembles a scene sub chunk into <see cref="IceScene"/> properties. The name
		/// is set from the key of the scene, so the part should be set first.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with, at the start of the sub chunk.</param>
		public void Disassemble(BinaryReader br)
		{
			var id = br.ReadUInt32();
			var size = br.ReadInt32();

			if (id != SceneID)
			{

				throw new InvalidDataException($"Expected an ICE scene (0x{SceneID:X8}), found 0x{id:X8}");

			}

			if (size < 8)
			{

				throw new InvalidDataException($"ICE scene is {size} bytes, less than its header");

			}

			var data = br.ReadBytes(size);
			var key = BitConverter.ToUInt32(data, 0);
			this.SetNameWithoutCheck(this.NameFromKey(key));
			this.ReadCameras(data);
		}

		private void ReadCameras(byte[] data)
		{
			var count = BitConverter.ToInt32(data, 4);
			var cameras = new List<IceCamera>(Math.Max(0, Math.Min(count, 0x1000)));
			var offset = 8;
			var fits = count >= 0;

			for (int loop = 0; fits && loop < count; ++loop)
			{

				var size = offset < data.Length ? this.GetCameraSize(data, offset) : -1;

				if (size <= 0 || offset + size > data.Length)
				{

					fits = false;
					break;

				}

				var camera = new byte[size];
				Array.Copy(data, offset, camera, 0, size);
				cameras.Add(this.CreateCamera(camera));
				offset += size;

			}

			this.Cameras.Clear();

			if (fits && offset == data.Length)
			{

				this.Cameras.AddRange(cameras);
				this._raw_cameras = null;
				this._raw_camera_count = 0;

			}
			else
			{

				// Keep data the camera sizes do not explain as it is
				this._raw_cameras = new byte[data.Length - 8];
				Array.Copy(data, 8, this._raw_cameras, 0, this._raw_cameras.Length);
				this._raw_camera_count = count;

			}
		}

		/// <summary>
		/// Copies the part and cameras of this scene to another one. Empty scenes before it
		/// belong to its place in the file, so the copy has none.
		/// </summary>
		/// <param name="result">Scene to copy to.</param>
		protected void CopyTo(IceScene result)
		{
			result._part_index = this._part_index;
			result._empty_scenes_before = 0;
			result._raw_cameras = (byte[])this._raw_cameras?.Clone();
			result._raw_camera_count = this._raw_camera_count;
			result.Cameras.Clear();

			foreach (var camera in this.Cameras)
			{

				result.Cameras.Add((IceCamera)camera.PlainCopy());

			}
		}

		/// <summary>
		/// Returns CollectionName, BinKey, part and number of cameras as a string value.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString()
		{
			return $"Collection Name: {this.CollectionName} | " +
				   $"BinKey: {this.BinKey:X8} | Part: {this.PartIndex} | " +
				   $"Cameras: {this.NumberOfCameras} | Game: {this.GameSTR}";
		}

		#endregion

		#region Serialization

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
				writer.Write(this._part_index);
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

			var name = reader.ReadNullTermUTF8();
			var part = reader.ReadInt32();

			if (!this.IsPartAllowed(part))
			{

				throw new InvalidDataException($"{this.GameSTR} has no ICE camera part {part}");

			}

			this._part_index = part;
			this.Disassemble(reader);
			this.SetNameWithoutCheck(name);
		}

		#endregion
	}
}
