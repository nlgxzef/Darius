using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum.IcePart;
using Nikki.Support.Underground2.Framework;
using Nikki.Utils;
using System;
using System.ComponentModel;
using System.Globalization;
using System.Text.RegularExpressions;
using Camera = Nikki.Support.Underground2.Parts.IceParts.IceCamera;



namespace Nikki.Support.Underground2.Class
{
	/// <summary>
	/// <see cref="IceScene"/> is a scene of the ICE camera data of NFS Underground 2 (a
	/// DragCameraGroup): the cameras of an in-game movie, a route or a generic moment.
	/// NIS and Generic scenes are named by the name the game hashes; Route scenes are named
	/// RouteNFwd or RouteNBwd, after the route number and direction the game keys them by.
	/// </summary>
	public class IceScene : Shared.Class.IceScene
	{
		#region Fields

		private string _collection_name;

		private static readonly Regex _route = new Regex(@"^Route(\d{1,5})(Fwd|Bwd)$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

		#endregion

		#region Properties

		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override GameINT GameINT => GameINT.Underground2;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override string GameSTR => GameINT.Underground2.ToString();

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
		/// Offset of the length of a camera.
		/// </summary>
		protected override int CameraLengthOffset => 0x0C;

		/// <summary>
		/// The game has no camera lists to choose from.
		/// </summary>
		protected override int CameraListSelectorOffset => -1;

		/// <summary>
		/// Collection name of the variable: the name of the scene, or RouteNFwd and RouteNBwd for routes.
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
		/// Key the game looks the scene up by: the hash of the name, or for a route its number
		/// and direction (number | backward &lt;&lt; 16).
		/// </summary>
		[Category("Main")]
		[TypeConverter(typeof(CoreExtensions.Conversions.HexConverter))]
		public override uint BinKey => KeyFromName(this._collection_name);

		/// <summary>
		/// Part of the ICE camera data the scene belongs to.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		public IcePartUnderground2 Part
		{
			get => (IcePartUnderground2)this.PartIndex;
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
			if (_route.IsMatch(CName)) this.SetPartWithoutCheck((int)IcePartUnderground2.Route);
			else this.SetPartWithoutCheck((int)IcePartUnderground2.NIS);
		}

		#endregion

		#region Methods

		/// <summary>
		/// Returns the key of the scene with the name provided: the route number and direction
		/// for RouteNFwd and RouteNBwd, else the hash of the name.
		/// </summary>
		/// <param name="name">Name of the scene.</param>
		/// <returns>Key of the scene.</returns>
		public static uint KeyFromName(string name)
		{
			var match = _route.Match(name ?? String.Empty);
			if (!match.Success) return name.BinHash();

			var number = UInt32.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);

			if (number > UInt16.MaxValue)
			{

				throw new ArgumentOutOfRangeException(nameof(name), $"Route number of {name} is over {UInt16.MaxValue}");

			}

			var backward = String.Equals(match.Groups[2].Value, "Bwd", StringComparison.OrdinalIgnoreCase);
			return number | (backward ? 0x10000u : 0u);
		}

		/// <summary>
		/// Returns the name of the scene with the key provided, in the part of this scene.
		/// </summary>
		/// <param name="key">Key of the scene.</param>
		/// <returns>Name of the scene.</returns>
		protected override string NameFromKey(uint key)
		{
			if (this.PartIndex == (int)IcePartUnderground2.Route && key <= 0x1FFFF)
			{

				return $"Route{key & 0xFFFF}{((key & 0x10000) != 0 ? "Bwd" : "Fwd")}";

			}

			return base.NameFromKey(key);
		}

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
