using Nikki.Core;
using Nikki.Reflection.Enum;
using Nikki.Support.Underground1.Class;
using Nikki.Support.Shared.Framework;



namespace Nikki.Support.Underground1.Framework
{
	/// <summary>
	/// Manager of the camera shakes (chunk 0x00034492).
	/// </summary>
	public class CameraShakeManager : TableManagerBase<CameraShake>
	{
		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		public override GameINT GameINT => GameINT.Underground1;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		public override string GameSTR => GameINT.Underground1.ToString();

		/// <summary>
		/// Name of this manager.
		/// </summary>
		public override string Name => "CameraShakes";

		/// <summary>
		/// ID of the chunk of the table.
		/// </summary>
		public override BinBlockID ChunkID => BinBlockID.CameraShakes;

		/// <inheritdoc/>
		protected override string RecordPrefix => "SHAKE";

		/// <summary>
		/// Checks whether CollectionName provided allows creation of a new collection.
		/// </summary>
		internal override void CreationCheck(string cname)
		{
			base.CreationCheck(cname);
			if (cname.Length > 0x1F) throw new Nikki.Reflection.Exception.ArgumentLengthException(0x1F);
		}

		/// <summary>
		/// Initializes new instance of <see cref="CameraShakeManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public CameraShakeManager(Datamap db) : base(db) { }
	}
}
