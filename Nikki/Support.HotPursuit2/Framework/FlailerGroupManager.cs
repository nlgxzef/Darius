using Nikki.Core;
using Nikki.Reflection.Enum;
using Nikki.Support.HotPursuit2.Class;
using Nikki.Utils;
using System;
using System.IO;



namespace Nikki.Support.HotPursuit2.Framework
{
	/// <summary>
	/// <see cref="Manager{T}"/> of the screens of the Flailer project of a file (chunk 0x80010200): its header
	/// (0x00010213) and then its screens. Screens are only exported and imported, like FNGroups.
	/// </summary>
	public class FlailerGroupManager : Manager<FlailerGroup>
	{
		#region Constants

		/// <summary>
		/// ID of the chunk of the Flailer project.
		/// </summary>
		public const uint ProjectID = 0x80010200;

		/// <summary>
		/// ID of the header of the Flailer project.
		/// </summary>
		public const uint ProjectHeaderID = 0x00010213;

		#endregion

		#region Fields

		private bool _is_read_only = true;

		// the header of the project, kept as it is; null when the file has no Flailer project
		private byte[] _project_header;

		#endregion

		#region Properties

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
		public override string Name => "FlailerGroups";

		/// <summary>
		/// If true, manager can export and import non-serialized collection; otherwise, false.
		/// </summary>
		public override bool AllowsNoSerialization => true;

		/// <summary>
		/// True if this <see cref="Manager{T}"/> is read-only; otherwise, false.
		/// </summary>
		public override bool IsReadOnly => this._is_read_only;

		/// <summary>
		/// Gets a collection of type <see cref="Alignment"/>.
		/// </summary>
		public override Alignment Alignment { get; }

		/// <summary>
		/// Gets a collection type of this <see cref="Manager{T}"/>.
		/// </summary>
		public override Type CollectionType => typeof(FlailerGroup);

		/// <summary>
		/// ID of the chunk this manager reads and writes.
		/// </summary>
		public BinBlockID ChunkID => (BinBlockID)ProjectID;

		#endregion

		#region Main

		/// <summary>
		/// Initializes new instance of <see cref="FlailerGroupManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public FlailerGroupManager(Datamap db) : base(db)
		{
			this.Extender = 0;
			this.Alignment = Alignment.Default;
		}

		#endregion

		#region Methods

		/// <summary>
		/// Assembles collection data into byte buffers.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		internal override void Assemble(BinaryWriter bw)
		{
			if (this._project_header == null) return;

			bw.Write(ProjectID);
			bw.Write(-1);
			var start = bw.BaseStream.Position;

			bw.Write(this._project_header);
			foreach (var collection in this) collection.Assemble(bw);

			var end = bw.BaseStream.Position;
			bw.BaseStream.Position = start - 4;
			bw.Write((int)(end - start));
			bw.BaseStream.Position = end;
		}

		/// <summary>
		/// Disassembles data into separate collections in this <see cref="Manager{T}"/>.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		/// <param name="block"><see cref="Block"/> with offsets.</param>
		internal override void Disassemble(BinaryReader br, Block block)
		{
			if (Block.IsNullOrEmpty(block)) return;
			if ((uint)block.BlockID != ProjectID) return;

			this._is_read_only = false;

			// the game loads one project of a file; a second one would be its own list, so only the first is read
			br.BaseStream.Position = block.Offsets[0] + 4;
			var size = br.ReadInt32();
			var end = br.BaseStream.Position + size;
			var headerStart = br.BaseStream.Position;

			while (br.BaseStream.Position + 8 <= end)
			{
				var position = br.BaseStream.Position;
				var id = br.ReadUInt32();
				var csize = br.ReadInt32();
				if (csize < 0 || br.BaseStream.Position + csize > end) break;

				if (id == FlailerGroup.ScreenID)
				{
					if (this._project_header == null)
					{
						br.BaseStream.Position = headerStart;
						this._project_header = br.ReadBytes((int)(position - headerStart));
					}

					br.BaseStream.Position = position;
					var collection = new FlailerGroup(br, this);

					// two screens of one hash are both kept; the later one is shown with a number after it
					if (this.Find(collection.CollectionName) != null)
					{
						int number = 1;
						while (this.Find($"{collection.CollectionName}_{number}") != null) ++number;
						collection.CollectionName = $"{collection.CollectionName}_{number}";
					}

					++this.Capacity;
					this.Add(collection);
				}

				br.BaseStream.Position = position + 8 + csize;
			}

			if (this._project_header == null)
			{
				br.BaseStream.Position = headerStart;
				this._project_header = br.ReadBytes(size);
			}

			this._is_read_only = true;
		}

		/// <summary>
		/// Checks whether CollectionName provided allows creation of a new collection.
		/// </summary>
		/// <param name="cname">CollectionName to check.</param>
		internal override void CreationCheck(string cname)
		{
			if (String.IsNullOrWhiteSpace(cname))
			{
				throw new ArgumentNullException("CollectionName cannot be null, empty or whitespace");
			}

			if (this.Find(cname) != null)
			{
				throw new Reflection.Exception.CollectionExistenceException(cname);
			}
		}

		/// <summary>
		/// Exports collection with CollectionName specified to a filename provided.
		/// </summary>
		/// <param name="cname">CollectionName of a collection to export.</param>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		/// <param name="serialized">True if collection exported should be serialized; false otherwise.</param>
		public override void Export(string cname, BinaryWriter bw, bool serialized = true)
		{
			var index = this.IndexOf(cname);

			if (index == -1)
			{
				throw new Exception($"Collection named {cname} does not exist");
			}

			if (serialized) this[index].Serialize(bw);
			else this[index].Assemble(bw);
		}

		/// <summary>
		/// Imports collection from file provided and attempts to add it to the end of this <see cref="Manager{T}"/>.
		/// A screen of the same hash is replaced, unless the type of serialization says to keep it.
		/// </summary>
		/// <param name="type">Type of serialization of a collection.</param>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public override void Import(SerializeType type, BinaryReader br)
		{
			if (this._project_header == null)
			{
				throw new Exception("This file has no Flailer project to import a screen into");
			}

			var position = br.BaseStream.Position;
			var header = new SerializationHeader();
			header.Read(br);

			var collection = new FlailerGroup();

			if (header.ID != BinBlockID.Nikki)
			{
				br.BaseStream.Position = position;
				collection.Disassemble(br);
			}
			else
			{
				if (header.Game != this.GameINT)
				{
					throw new Exception($"Stated game inside collection is {header.Game}, while should be {this.GameINT}");
				}

				if (header.Name != this.Name)
				{
					throw new Exception($"Imported collection is not a collection of type {this.Name}");
				}

				collection.Deserialize(br);
			}

			collection.Manager = this;

			// the game finds a screen by its hash, so a screen of the same hash is the one to replace
			var index = -1;
			for (int loop = 0; loop < this.Count; ++loop)
			{
				if (this[loop].BinKey == collection.BinKey) { index = loop; break; }
			}

			if (index == -1)
			{
				collection.CollectionName = collection.NameFromKey();

				// Allow import of FlailerGroups because it is safe
				this._is_read_only = false;
				++this.Capacity;
				this.Add(collection);
				this._is_read_only = true;
			}
			else if (type != SerializeType.Negate)
			{
				collection.CollectionName = this[index].CollectionName;
				this._is_read_only = false;
				this.Replace(collection, index);
				this._is_read_only = true;
			}
		}

		#endregion
	}
}
