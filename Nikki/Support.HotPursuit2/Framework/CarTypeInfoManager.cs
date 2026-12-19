using Nikki.Core;
using Nikki.Reflection.Enum;
using Nikki.Support.HotPursuit2.Class;
using Nikki.Support.Shared.Framework;
using System.IO;



namespace Nikki.Support.HotPursuit2.Framework
{
	/// <summary>
	/// Manager of the car types (chunk 0x00034600). The game reads 64 of them, by their place.
	/// </summary>
	public class CarTypeInfoManager : TableManagerBase<CarTypeInfo>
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
		public override string Name => "CarTypeInfos";

		/// <summary>
		/// ID of the chunk of the table.
		/// </summary>
		public override BinBlockID ChunkID => BinBlockID.CarTypeInfos;

		/// <inheritdoc/>
		protected override bool FixedCount => true;

		/// <inheritdoc/>
		protected override string RecordPrefix => "CAR";

		/// <inheritdoc/>
		internal override void Assemble(BinaryWriter bw)
		{
			for (int loop = 0; loop < this.Count; ++loop) this[loop].StoreType(loop);
			base.Assemble(bw);
		}

		/// <summary>
		/// Checks whether CollectionName provided allows creation of a new collection.
		/// </summary>
		internal override void CreationCheck(string cname)
		{
			base.CreationCheck(cname);
			if (cname.Length > 0x1F) throw new Nikki.Reflection.Exception.ArgumentLengthException(0x1F);
		}

		/// <summary>
		/// Initializes new instance of <see cref="CarTypeInfoManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public CarTypeInfoManager(Datamap db) : base(db) { }
	}
}
