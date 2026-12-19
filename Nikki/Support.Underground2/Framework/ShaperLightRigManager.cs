using Nikki.Core;
using Nikki.Reflection.Enum;
using Nikki.Support.Underground2.Class;
using Nikki.Support.Shared.Framework;
using Nikki.Support.Shared.Class;



namespace Nikki.Support.Underground2.Framework
{
	/// <summary>
	/// A <see cref="TableManagerBase{TRecord}"/> for the <see cref="ShaperLightRig"/> (chunk 0x0003B700 in
	/// FRONTEND\FrontB.lzc), which LoaderShaperLightRigs reads.
	/// </summary>
	public class ShaperLightRigManager : TableManagerBase<ShaperLightRig>
	{
		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		public override GameINT GameINT => GameINT.Underground2;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		public override string GameSTR => GameINT.Underground2.ToString();

		/// <summary>
		/// Name of this manager.
		/// </summary>
		public override string Name => "ShaperLightRigs";

		/// <summary>
		/// ID of the chunk of the table.
		/// </summary>
		public override BinBlockID ChunkID => BinBlockID.ShaperLightRigs;

		/// <summary>
		/// The rigs follow the chunk header.
		/// </summary>
		protected override bool AlignRecords => false;

		/// <summary>
		/// Name of a rig whose key has no known name.
		/// </summary>
		protected override string RecordPrefix => "RIG";

		/// <summary>
		/// Initializes new instance of <see cref="ShaperLightRigManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public ShaperLightRigManager(Datamap db) : base(db) { }

		/// <summary>
		/// Checks whether CollectionName provided allows creation of a new collection; two rigs cannot have the
		/// same key.
		/// </summary>
		/// <param name="cname">CollectionName to check.</param>
		internal override void CreationCheck(string cname)
		{
			base.CreationCheck(cname);
			var key = RecordFields.StringToHash(cname);
			foreach (var rig in this)
			{
				if (RecordFields.StringToHash(rig.CollectionName) == key)
				{
					throw new System.ArgumentException($"Rig {rig.CollectionName} has the same key");
				}
			}
		}
	}
}
