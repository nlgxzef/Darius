using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Interface;
using Nikki.Support.Shared.Class;
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;



namespace Nikki.Support.Shared.Framework
{
	/// <summary>
	/// <see cref="Manager{T}"/> of solid lists (GeometryPack). Read only: the lists are shown and stay in the file as
	/// they are; saving writes them where they were.
	/// </summary>
	/// <typeparam name="TBlock">Solid list class of the game.</typeparam>
	public abstract class SolidBlockManagerBase<TBlock> : Manager<TBlock>, ILoadWarning where TBlock : SolidBlock, new()
	{
		// lists that could not be read at all
		private readonly List<string> _unread = new List<string>();

		/// <summary>
		/// Solid lists that could not be read at all, so they have no collection of their own, or null when there
		/// are none. A list that was read only in part tells so in its own <see cref="SolidBlock.ReadError"/>.
		/// </summary>
		public string LoadWarning => this._unread.Count == 0 ? null : String.Join(Environment.NewLine, this._unread);

		/// <summary>
		/// Name of this <see cref="SolidBlockManagerBase{TBlock}"/>.
		/// </summary>
		public override string Name => "SolidBlocks";

		/// <summary>
		/// True if this <see cref="Manager{T}"/> allows exporting collections without serialization.
		/// </summary>
		public override bool AllowsNoSerialization => true;

		/// <summary>
		/// True if this <see cref="Manager{T}"/> is read-only.
		/// </summary>
		public override bool IsReadOnly => this._readonly;

		private bool _readonly = true;

		/// <summary>
		/// Gets a collection of type <see cref="Alignment"/>.
		/// </summary>
		public override Alignment Alignment { get; }

		/// <summary>
		/// Gets a collection type of this <see cref="Manager{T}"/>.
		/// </summary>
		public override Type CollectionType => typeof(TBlock);

		/// <summary>
		/// Initializes new instance of <see cref="SolidBlockManagerBase{TBlock}"/>.
		/// </summary>
		/// <param name="db"><see cref="FileBase"/> to which this manager belongs to.</param>
		protected SolidBlockManagerBase(FileBase db) : base(db)
		{
			this.Extender = 4;
			this.Alignment = Alignment.Default;
		}

		/// <summary>
		/// Creates a solid list of the game that belongs to this manager.
		/// </summary>
		protected abstract TBlock CreateBlock();

		/// <summary>
		/// ID of the solid list chunks of the game.
		/// </summary>
		protected virtual BinBlockID ChunkID => BinBlockID.GeometryPack;

		/// <summary>
		/// Writes nothing: the lists are written where they were in the file, as they are.
		/// </summary>
		internal override void Assemble(BinaryWriter bw) { }

		/// <summary>
		/// Reads every solid list of the block given.
		/// </summary>
		internal override void Disassemble(BinaryReader br, Block block)
		{
			if (Block.IsNullOrEmpty(block)) return;
			if (block.BlockID != this.ChunkID) return;

			// read only for everyone else; the lists of the file are added while it is read
			this._readonly = false;

			try
			{
				this.Capacity = block.Offsets.Count;
				this.AddBlocks(br, block);
			}
			finally
			{
				this._readonly = true;
			}
		}

		private void AddBlocks(BinaryReader br, Block block)
		{
			foreach (var offset in block.Offsets)
			{
				br.BaseStream.Position = offset;
				var collection = this.CreateBlock();

				try
				{
					collection.Disassemble(br);
				}
				catch (Exception e)
				{
					// the list stays in the file as it is: the manager never writes it
					this._unread.Add($"List at 0x{offset:X8}: {e.Message}");
					continue;
				}

				// lists may share a file name, or have none: each one is shown under a name of its own
				collection.CollectionName = this.UniqueName(collection.CollectionName);
				this.Add(collection);
			}
		}

		/// <summary>
		/// Solid lists are read only: none can be made.
		/// </summary>
		internal override void CreationCheck(string cname)
		{
			throw new NotSupportedException("Solid lists are read only");
		}

		/// <summary>
		/// Exports the solid list as it is in the file.
		/// </summary>
		public override void Export(string cname, BinaryWriter bw, bool serialized = true)
		{
			var index = this.IndexOf(cname);
			if (index == -1) throw new Exception($"Collection named {cname} does not exist");
			this[index].Assemble(bw);
		}

		/// <summary>
		/// Solid lists are read only: none can be imported.
		/// </summary>
		public override void Import(SerializeType type, BinaryReader br)
		{
			throw new NotSupportedException("Solid lists are read only and cannot be imported");
		}

		private string UniqueName(string name)
		{
			// a name is shown in the tree, whose paths are split at '|': keep to characters that are safe there
			name = String.IsNullOrWhiteSpace(name) ? "SolidList"
				: new string(name.Select(_ => _ < 0x21 || _ > 0x7E || _ == '|' || _ == '"' ? '_' : _).ToArray());
			if (this.Find(name) is null) return name;
			int number = 1;
			while (this.Find($"{name}_{number}") != null) ++number;
			return $"{name}_{number}";
		}
	}
}
