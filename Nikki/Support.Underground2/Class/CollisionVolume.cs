using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Support.Underground2.Framework;
using System.ComponentModel;



namespace Nikki.Support.Underground2.Class
{
	/// <summary>
	/// <see cref="CollisionVolume"/> (CV) is the convex hull a car of NFS Underground 2 collides with.
	/// </summary>
	public class CollisionVolume : Shared.Class.CollisionVolume
	{
		private string _collection_name;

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
		public CollisionVolumeManager Manager { get; set; }

		/// <summary>
		/// Name of the manager the volume belongs to.
		/// </summary>
		protected override string ManagerName => this.Manager?.Name ?? "CollisionVolumes";

		/// <summary>
		/// Collection name of the variable: the name the game finds the volume by, such as the car's name with
		/// "_CV" after it.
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
		/// Initializes new instance of <see cref="CollisionVolume"/>.
		/// </summary>
		public CollisionVolume() { }

		/// <summary>
		/// Initializes new instance of <see cref="CollisionVolume"/>: a box 2 by 2 by 2 around the centre.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="CollisionVolumeManager"/> to which this instance belongs to.</param>
		public CollisionVolume(string CName, CollisionVolumeManager manager)
		{
			this.Manager = manager;
			this.CollectionName = CName;
			this.MakeBox();
		}

		/// <summary>
		/// Sets the name without checking it.
		/// </summary>
		protected override void SetNameWithoutCheck(string name) => this._collection_name = name;

		/// <summary>
		/// Casts all attributes from this object to another one.
		/// </summary>
		/// <param name="CName">CollectionName of the new created object.</param>
		/// <returns>Memory casted copy of the object.</returns>
		public override Collectable MemoryCast(string CName)
		{
			var result = new CollisionVolume(CName, this.Manager);
			this.CopyTo(result);
			return result;
		}
	}
}
