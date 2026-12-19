using Nikki.Reflection.Enum;
using Nikki.Support.HotPursuit2.Class;
using Nikki.Utils;
using System;



namespace Nikki.Support.HotPursuit2.Framework
{
	/// <summary>
	/// <see cref="ChunkItemManager"/> of a set of cameras (CameraLoader): each camera is a whole item with a type and a
	/// name, by which the game finds it (FindCameraData). Its splines are kept as the file has them.
	/// </summary>
	public abstract class CameraSetManager : ChunkItemManager
	{
		/// <summary>
		/// Initializes new instance of <see cref="CameraSetManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		protected CameraSetManager(Datamap db) : base(db) { }

		/// <inheritdoc/>
		protected override string RecordPrefix => "CAMERA";

		/// <summary>
		/// Where the name of a camera is; race cameras have their type before it.
		/// </summary>
		protected virtual int NameOffset => 0x04;

		/// <inheritdoc/>
		protected override string ReadName(ChunkItem item) => GetString(item.Data, this.NameOffset, 0x20);

		/// <inheritdoc/>
		internal override void WriteName(ChunkItem item, string name) => SetString(item.Data, this.NameOffset, 0x20, name);

		/// <inheritdoc/>
		internal override string Describe(ChunkItem item)
		{
			if (this.NameOffset == 0 || item.Data.Length < 4) return String.Empty;
			return $"Camera type {BitConverter.ToInt32(item.Data, 0)}";
		}
	}
}
