using Nikki.Reflection.Enum;
using Nikki.Support.HotPursuit2.Class;
using Nikki.Utils;
using System;



namespace Nikki.Support.HotPursuit2.Framework
{
	/// <summary>
	/// <see cref="ChunkItemManager"/> of the career event trees (LoaderEventTree, chunk 0x80034A00): each tree is a whole
	/// item, named by its name chunk (0x00000001). The game keeps only the trees named Hot Pursuit and Championship
	/// (EventTree::SetName); a space of the name is shown as an underscore.
	/// </summary>
	public class CareerTreeManager : ChunkItemManager
	{
		private const uint NameID = 0x00000001;

		/// <summary>
		/// Initializes new instance of <see cref="CareerTreeManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public CareerTreeManager(Datamap db) : base(db) { }

		/// <summary>
		/// Name of this manager.
		/// </summary>
		public override string Name => "CareerTrees";

		/// <inheritdoc/>
		public override BinBlockID ChunkID => BinBlockID.GCareer_Old;

		/// <inheritdoc/>
		protected override string RecordPrefix => "TREE";

		/// <inheritdoc/>
		protected override string ReadName(ChunkItem item)
		{
			var at = FindChild(item, NameID, false, out var length);
			return at < 0 ? null : GetString(item.Data, at, length).Replace(' ', '_');
		}

		/// <inheritdoc/>
		internal override void WriteName(ChunkItem item, string name)
		{
			var at = FindChild(item, NameID, false, out var length);
			if (at >= 0) SetString(item.Data, at, length, name.Replace('_', ' '));
		}

		/// <inheritdoc/>
		internal override string Describe(ChunkItem item)
		{
			var at = FindChild(item, NameID, false, out var length);
			var name = at < 0 ? String.Empty : GetString(item.Data, at, length);
			return name.ToUpperInvariant() switch
			{
				"HOT PURSUIT" or "HOT PURSUIT E3" => "The Hot Pursuit career",
				"CHAMPIONSHIP" or "CHAMPIONSHIP E3" => "The Championship career",
				_ => "The game drops a tree not named Hot Pursuit or Championship",
			};
		}
	}
}
