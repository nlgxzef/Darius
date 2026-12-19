using Nikki.Core;
using Nikki.Reflection.Enum;
using Nikki.Support.HotPursuit2.Class;
using Nikki.Support.Shared.Framework;



namespace Nikki.Support.HotPursuit2.Framework
{
	/// <summary>
	/// Manager of the light materials (chunk 0x0003401E): a 16-byte header with version 1 and the number of materials, then the materials.
	/// </summary>
	public class LightMaterialManager : TableManagerBase<LightMaterial>
	{
		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		public override GameINT GameINT => GameINT.HotPursuit2;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		public override string GameSTR => GameINT.HotPursuit2.ToString();

		/// <summary>
		/// Name of this manager.
		/// </summary>
		public override string Name => "LightMaterials";

		/// <summary>
		/// ID of the chunk of the table.
		/// </summary>
		public override BinBlockID ChunkID => BinBlockID.PS2LightMaterials;

		/// <inheritdoc/>
		protected override bool AlignHeader => true;

		/// <inheritdoc/>
		protected override int HeaderSize => 0x10;

		/// <inheritdoc/>
		protected override int CountOffset => 0x0C;

		/// <inheritdoc/>
		protected override string RecordPrefix => "MATERIAL";

		/// <summary>
		/// Checks whether CollectionName provided allows creation of a new collection.
		/// </summary>
		internal override void CreationCheck(string cname)
		{
			base.CreationCheck(cname);
			if (cname.Length > 0x13) throw new Nikki.Reflection.Exception.ArgumentLengthException(0x13);
		}

		/// <summary>
		/// Initializes new instance of <see cref="LightMaterialManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public LightMaterialManager(Datamap db) : base(db) { }
	}
}
