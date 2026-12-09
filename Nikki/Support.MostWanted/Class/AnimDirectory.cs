using CoreExtensions.Conversions;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Support.MostWanted.Framework;
using Nikki.Support.Shared.Parts.AnimParts;
using Nikki.Utils;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using Scene = Nikki.Support.Shared.Parts.AnimParts.AnimScene;



namespace Nikki.Support.MostWanted.Class
{
	/// <summary>
	/// <see cref="AnimDirectory"/> lists the in-game movies (NIS scenes) of the game, the files 
	/// they load, and when the game plays them.
	/// </summary>
	public class AnimDirectory : Shared.Class.AnimDirectory<Scene>
	{
		#region Fields

		private string _collection_name;

		/// <summary>
		/// Maximum length of the CollectionName.
		/// </summary>
		public const int MaxCNameLength = 0x40;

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
		public AnimDirectoryManager Manager { get; set; }

		/// <summary>
		/// Name of the manager written in serialized exports.
		/// </summary>
		protected override string ManagerName => this.Manager?.Name ?? "AnimDirectories";

		/// <summary>
		/// Collection name of the variable.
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
		/// Scenes of the directory.
		/// </summary>
		[Category("Scenes")]
		[TypeConverter(typeof(ExpandableListConverter<Scene>))]
		public override List<Scene> Scenes { get; } = new List<Scene>();

		/// <summary>
		/// Scenes the game plays for moments, such as arrests.
		/// </summary>
		[Category("Moments")]
		[TypeConverter(typeof(ExpandableListConverter<MomentAnim>))]
		public List<MomentAnim> Moments { get; } = new List<MomentAnim>();

		/// <summary>
		/// Number of moments.
		/// </summary>
		[AccessModifiable()]
		[Category("Moments")]
		public int NumberOfMoments
		{
			get => this.Moments.Count;
			set => this.Moments.Resize(value);
		}
		/// <summary>
		/// Scenes and the special car lists they use.
		/// </summary>
		[Category("Moments")]
		[TypeConverter(typeof(ExpandableListConverter<SpecialCarListAnim>))]
		public List<SpecialCarListAnim> SpecialCarListAnims { get; } = new List<SpecialCarListAnim>();

		/// <summary>
		/// Number of special car list scenes.
		/// </summary>
		[AccessModifiable()]
		[Category("Moments")]
		public int NumberOfSpecialCarListAnims
		{
			get => this.SpecialCarListAnims.Count;
			set => this.SpecialCarListAnims.Resize(value);
		}

		/// <summary>
		/// Candidate lists in the order of the data, with how many items each can hold.
		/// </summary>
		protected override (IList List, int Capacity)[] CandidateLists => new (IList, int)[]
		{
			(this.RaceStartCandidates, 8),
			(this.RaceEndCandidates, 8),
			(this.OnlineRaceStartCandidates, 8),
			(this.ForwardTrackMasks, 120),
			(this.ReverseTrackMasks, 120),
			(this.Moments, 64),
			(this.SpecialCarListAnims, 55)
		};

		#endregion

		#region Main

		/// <summary>
		/// Initializes new instance of <see cref="AnimDirectory"/>.
		/// </summary>
		public AnimDirectory() { }

		/// <summary>
		/// Initializes new instance of <see cref="AnimDirectory"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="AnimDirectoryManager"/> to which this instance belongs to.</param>
		public AnimDirectory(string CName, AnimDirectoryManager manager)
		{
			this.Manager = manager;
			this.CollectionName = CName;
		}

		/// <summary>
		/// Initializes new instance of <see cref="AnimDirectory"/>.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		/// <param name="manager"><see cref="AnimDirectoryManager"/> to which this instance belongs to.</param>
		public AnimDirectory(BinaryReader br, AnimDirectoryManager manager)
		{
			this.Manager = manager;
			this._collection_name = DefaultName;
			this.Disassemble(br);
		}

		#endregion

		#region Methods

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
			var result = new AnimDirectory(CName, this.Manager);
			this.CopyListsTo(result);
			return result;
		}

		#endregion
	}
}
