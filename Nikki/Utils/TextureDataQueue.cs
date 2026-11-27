using Nikki.Support.Shared.Class;
using System.Collections.Generic;
using System.Threading.Tasks;



namespace Nikki.Utils
{
	/// <summary>
	/// Gives textures their data in parallel. Setting <see cref="Texture.Data"/> compresses it in memory, which is
	/// most of the time it takes to load a texture file, and every texture compresses on its own, so the result is
	/// the same as setting the data one texture at a time.
	/// </summary>
	internal sealed class TextureDataQueue
	{
		// Data waiting to be set is held in memory, so it is set once this much is waiting
		private const long MaxPending = 32 << 20;

		private readonly List<(Texture Texture, byte[] Data)> _pending = new List<(Texture, byte[])>();
		private long _size;

		/// <summary>
		/// Queues data to be set to a texture.
		/// </summary>
		/// <param name="texture"><see cref="Texture"/> to set data of.</param>
		/// <param name="data">Data to set.</param>
		public void Add(Texture texture, byte[] data)
		{
			this._pending.Add((texture, data));
			this._size += data.Length;
			if (this._size >= MaxPending) this.Flush();
		}

		/// <summary>
		/// Sets data of every texture queued.
		/// </summary>
		public void Flush()
		{
			if (this._pending.Count == 1) this._pending[0].Texture.Data = this._pending[0].Data;
			else if (this._pending.Count > 1) Parallel.ForEach(this._pending, _ => _.Texture.Data = _.Data);

			this._pending.Clear();
			this._size = 0;
		}
	}
}
