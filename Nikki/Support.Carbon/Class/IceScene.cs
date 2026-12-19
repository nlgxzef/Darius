using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum.IcePart;
using Nikki.Support.Carbon.Framework;
using System;
using System.ComponentModel;



namespace Nikki.Support.Carbon.Class
{
	/// <summary>
	/// <see cref="IceScene"/> is a scene of the ICE camera data of NFS Carbon (PC and Arcade):
	/// the cameras of an in-game movie, a replay, a marker or a camera shake.
	/// </summary>
	public class IceScene : Shared.Class.IceScene
	{
		#region Fields

		private string _collection_name;

		// Channels of a camera as (key count group, bits per key) (CarbonRelease.exe 0x9C9E98)
		private static readonly (int Group, int Bits)[] _channels = new (int, int)[]
		{
			(0, 32), (0, 32), (0, 32), (0, 32), (0, 32), (0, 32), (0, 10), (0, 6), (0, 6), (0, 9),
			(1, 9), (1, 12), (1, 6), (2, 16), (2, 6), (2, 6), (3, 16), (3, 16), (3, 7), (3, 7),
			(3, 6), (4, 7), (4, 7), (5, 7), (8, 7), (9, 7), (11, 16), (11, 16), (11, 16), (11, 16),
			(11, 16), (11, 16), (0, 1), (0, 1), (0, 3), (0, 3), (0, 5), (0, 5), (0, 1), (0, 1),
			(0, 1), (0, 1), (0, 1), (1, 1), (1, 1), (2, 1), (3, 1), (3, 1), (4, 5), (6, 32),
			(7, 4), (9, 3), (10, 16), (10, 6), (10, 1),
		};

		// Channels from this one on take their key counts from the first word of a group
		private const int FirstWordChannel = 32;

		// Offset of the key counts: 12 groups of two words
		private const int KeyCountsOffset = 0x14;
		private const int KeyCountGroups = 12;

		#endregion

		#region Properties

		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override GameINT GameINT => GameINT.Carbon;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override string GameSTR => GameINT.Carbon.ToString();

		/// <summary>
		/// Manager to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public IceSceneManager Manager { get; set; }

		/// <summary>
		/// Name of the manager written in serialized exports.
		/// </summary>
		protected override string ManagerName => this.Manager?.Name ?? "IceScenes";

		/// <summary>
		/// Offset of the length of a camera, in seconds.
		/// </summary>
		protected override int CameraLengthOffset => 0x0C;

		/// <summary>
		/// Offset of the key count that chooses the list of the scene a camera goes into.
		/// </summary>
		protected override int CameraListSelectorOffset => 0x3C;

		/// <summary>
		/// Collection name of the variable: the name of the scene.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		public override string CollectionName
		{
			get => this._collection_name;
			set
			{
				this.Manager?.CreationCheck(value);
				this._collection_name = value;
			}
		}

		/// <summary>
		/// Part of the ICE camera data the scene belongs to.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		public IcePartCarbon Part
		{
			get => (IcePartCarbon)this.PartIndex;
			set => this.PartIndex = (int)value;
		}

		#endregion

		#region Main

		/// <summary>
		/// Initializes new instance of <see cref="IceScene"/>.
		/// </summary>
		public IceScene() { }

		/// <summary>
		/// Initializes new instance of <see cref="IceScene"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="IceSceneManager"/> to which this instance belongs to.</param>
		public IceScene(string CName, IceSceneManager manager)
		{
			this.Manager = manager;
			this.CollectionName = CName;
		}

		#endregion

		#region Methods

		/// <summary>
		/// Returns true if the game has the part provided.
		/// </summary>
		/// <param name="part">Index of the part.</param>
		/// <returns>True if the game has the part; otherwise, false.</returns>
		protected override bool IsPartAllowed(int part) => Array.Exists(IceSceneManager.PartInfos, _ => _.Index == part);

		/// <summary>
		/// Returns the size of the camera that starts at the offset provided (CarbonRelease.exe
		/// sub_45EBD0 on the arcade build), or -1 if it does not fit in the data.
		/// </summary>
		/// <param name="data">Scene data.</param>
		/// <param name="offset">Offset of the camera in the data.</param>
		/// <returns>Size of the camera in bytes.</returns>
		protected override int GetCameraSize(byte[] data, int offset)
		{
			if (offset + KeyCountsOffset + KeyCountGroups * 4 > data.Length) return -1;

			int Word(int index) => BitConverter.ToUInt16(data, offset + 2 * index);

			int v1 = 0, v2 = 0;

			for (int k = 0; k < KeyCountGroups; ++k)
			{

				var count = Word(10 + 2 * k);
				v1 += Math.Max(count - 2, 0);
				v2 += Math.Max(count - 1, 0);

			}

			var size = ((((2 * v1 + 69) & ~1) + 2 * v2 + 3) & ~3);

			for (int i = 0; i < _channels.Length; ++i)
			{

				var (group, bits) = _channels[i];
				var count = i >= FirstWordChannel ? Word(2 * group + 10) : Word(2 * group + 11);
				size += ((bits * count + 31) >> 3) & ~3;

			}

			return size;
		}

		/// <summary>
		/// Sets CollectionName without asking the manager.
		/// </summary>
		/// <param name="name">The name.</param>
		protected override void SetNameWithoutCheck(string name) => this._collection_name = name;

		/// <summary>
		/// Casts all attributes from this object to another one.
		/// </summary>
		/// <param name="CName">CollectionName of the new created object.</param>
		/// <returns>Memory casted copy of the object.</returns>
		public override Collectable MemoryCast(string CName)
		{
			var result = new IceScene(CName, this.Manager);
			this.CopyTo(result);
			return result;
		}

		#endregion
	}
}
