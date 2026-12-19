using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum.IcePart;
using Nikki.Support.MostWanted.Framework;
using System;
using System.ComponentModel;
using Camera = Nikki.Support.MostWanted.Parts.IceParts.IceCamera;



namespace Nikki.Support.MostWanted.Class
{
	/// <summary>
	/// <see cref="IceScene"/> is a scene of the ICE camera data of NFS Most Wanted: the cameras
	/// of an in-game movie, a movie, a replay moment or a generic one. The camera shakes
	/// (chunk 0x0003B211) are not scenes and stay in the file as they are.
	/// </summary>
	public class IceScene : Shared.Class.IceScene
	{
		#region Fields

		private string _collection_name;

		#endregion

		#region Properties

		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override GameINT GameINT => GameINT.MostWanted;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override string GameSTR => GameINT.MostWanted.ToString();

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
		protected override int CameraLengthOffset => 0x10;

		/// <summary>
		/// The game has no camera lists to choose from.
		/// </summary>
		protected override int CameraListSelectorOffset => -1;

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
		public IcePartMostWanted Part
		{
			get => (IcePartMostWanted)this.PartIndex;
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
		/// Returns the size of the camera that starts at the offset provided.
		/// </summary>
		/// <param name="data">Scene data.</param>
		/// <param name="offset">Offset of the camera in the data.</param>
		/// <returns>Size of the camera in bytes.</returns>
		protected override int GetCameraSize(byte[] data, int offset) => Camera.GetSize(data, offset);

		/// <summary>
		/// Creates a camera of the game from its raw bytes.
		/// </summary>
		/// <param name="data">Raw bytes of the camera.</param>
		/// <returns>The camera.</returns>
		protected override Shared.Parts.IceParts.IceCamera CreateCamera(byte[] data) => new Camera(data);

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
