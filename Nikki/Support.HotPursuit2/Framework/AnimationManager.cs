using Nikki.Reflection.Enum;
using Nikki.Support.HotPursuit2.Class;
using Nikki.Utils;
using System;



namespace Nikki.Support.HotPursuit2.Framework
{
	/// <summary>
	/// <see cref="ChunkItemManager"/> of the animations of solids (LoaderAnimations, chunk 0x80034008): each animation
	/// is a whole item, named by the name in its header (0x00034009), with its rotation and translation keys.
	/// </summary>
	public class AnimationManager : ChunkItemManager
	{
		private const uint HeaderID = 0x00034009;

		/// <summary>
		/// Initializes new instance of <see cref="AnimationManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public AnimationManager(Datamap db) : base(db) { }

		/// <summary>
		/// Name of this manager.
		/// </summary>
		public override string Name => "Animations";

		/// <inheritdoc/>
		public override BinBlockID ChunkID => (BinBlockID)0x80034008;

		/// <inheritdoc/>
		protected override string RecordPrefix => "ANIMATION";

		/// <inheritdoc/>
		protected override int MaxNameLength => 0x17;

		/// <inheritdoc/>
		protected override string ReadName(ChunkItem item)
		{
			var at = FindChild(item, HeaderID, true, out _);
			return at < 0 ? null : GetString(item.Data, at + 0x08, 0x18);
		}

		/// <inheritdoc/>
		internal override void WriteName(ChunkItem item, string name)
		{
			var at = FindChild(item, HeaderID, true, out var length);
			if (at >= 0 && length >= 0x20) SetString(item.Data, at + 0x08, 0x18, name);
		}

		/// <inheritdoc/>
		internal override string Describe(ChunkItem item)
		{
			// the game finds the solid the animation moves by the key at 0x40 of the header (eFindAnimationSolid)
			var at = FindChild(item, HeaderID, true, out var length);
			if (at < 0 || length < 0x44) return String.Empty;
			var key = BitConverter.ToUInt32(item.Data, at + 0x40);
			var known = key.BinString(LookupReturn.EMPTY);
			return $"Animates solid {(String.IsNullOrEmpty(known) ? $"0x{key:X8}" : known)}";
		}
	}
}
