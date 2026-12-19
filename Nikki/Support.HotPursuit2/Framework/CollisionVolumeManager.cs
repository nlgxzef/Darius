using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Exception;
using Nikki.Support.HotPursuit2.Class;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;



namespace Nikki.Support.HotPursuit2.Framework
{
	/// <summary>
	/// <see cref="Manager{T}"/> of the collision volumes of Hot Pursuit 2 (chunk 0x80034020). The volumes are written where their chunk was in the file,
	/// so the chunks after it (such as solid lists) stay where they were.
	/// </summary>
	public class CollisionVolumeManager : Manager<CollisionVolume>
	{
		// chunks whose volumes could not be read, written back as they are
		private readonly List<byte[]> _unread = new List<byte[]>();

		/// <summary>
		/// Name of this <see cref="CollisionVolumeManager"/>.
		/// </summary>
		public override string Name => "CollisionVolumes";

		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		public override GameINT GameINT => GameINT.HotPursuit2;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		public override string GameSTR => GameINT.HotPursuit2.ToString();

		/// <summary>
		/// True if this <see cref="Manager{T}"/> allows exporting collections without serialization.
		/// </summary>
		public override bool AllowsNoSerialization => true;

		/// <summary>
		/// True if this <see cref="Manager{T}"/> is read-only.
		/// </summary>
		public override bool IsReadOnly => false;

		/// <summary>
		/// Gets a collection of type <see cref="Alignment"/>.
		/// </summary>
		public override Alignment Alignment { get; }

		/// <summary>
		/// Gets a collection type of this <see cref="Manager{T}"/>.
		/// </summary>
		public override Type CollectionType => typeof(CollisionVolume);

		/// <summary>
		/// Initializes new instance of <see cref="CollisionVolumeManager"/>.
		/// </summary>
		/// <param name="db"><see cref="Datamap"/> to which this manager belongs to.</param>
		public CollisionVolumeManager(Datamap db) : base(db)
		{
			this.Extender = 8;
			this.Alignment = Alignment.Default;
		}

		/// <summary>
		/// Creates a collision volume of the game that belongs to this manager.
		/// </summary>
		protected CollisionVolume CreateVolume() => new CollisionVolume() { Manager = this };

		/// <summary>
		/// True if there is anything to write.
		/// </summary>
		internal bool HasData => this.Count > 0 || this._unread.Count > 0;

		/// <summary>
		/// Writes the chunk with every volume, and the chunks that could not be read as they were.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		internal override void Assemble(BinaryWriter bw)
		{
			if (this.Count > 0)
			{
				bw.Write(CollisionVolume.MainID);
				bw.Write(-1);
				var start = bw.BaseStream.Position;

				foreach (var volume in this) volume.Assemble(bw);

				var end = bw.BaseStream.Position;
				bw.BaseStream.Position = start - 4;
				bw.Write((int)(end - start));
				bw.BaseStream.Position = end;
			}

			foreach (var chunk in this._unread) bw.Write(chunk);
		}

		/// <summary>
		/// Reads every volume of the block given.
		/// </summary>
		internal override void Disassemble(BinaryReader br, Block block)
		{
			if (Block.IsNullOrEmpty(block)) return;
			if (block.BlockID != (BinBlockID)CollisionVolume.MainID) return;

			foreach (var offset in block.Offsets)
			{
				br.BaseStream.Position = offset;
				if (br.ReadUInt32() != CollisionVolume.MainID) continue;
				var size = br.ReadInt32();
				var end = br.BaseStream.Position + size;

				var volumes = ReadVolumes(br, end);

				if (volumes == null)
				{
					// keep what cannot be read as it is
					br.BaseStream.Position = offset;
					this._unread.Add(br.ReadBytes(size + 8));
					continue;
				}

				foreach (var volume in volumes)
				{
					// two volumes of one name are both kept; the second is shown with a number after it
					if (this.Find(volume.CollectionName) != null) volume.ShowAs(this.UniqueName(volume.CollectionName));
					this.Add(volume);
				}

				br.BaseStream.Position = end;
			}
		}

		// Every volume of a chunk, or null if the chunk is not made of whole volumes
		private List<CollisionVolume> ReadVolumes(BinaryReader br, long end)
		{
			var result = new List<CollisionVolume>();

			while (br.BaseStream.Position < end)
			{
				var volume = this.CreateVolume();
				if (!volume.Disassemble(br, end)) return null;
				result.Add(volume);
			}

			return result;
		}

		private string UniqueName(string name)
		{
			int number = 1;
			while (this.Find($"{name}_{number}") != null) ++number;
			return $"{name}_{number}";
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

			if (cname.Contains(' '))
			{
				throw new ArgumentException("CollectionName cannot contain whitespace");
			}

			if (cname.Length > CollisionVolume.MaxCNameLength)
			{
				throw new ArgumentLengthException(CollisionVolume.MaxCNameLength);
			}

			if (cname.Any(_ => _ > 0x7F))
			{
				throw new ArgumentException("CollectionName can only have ASCII characters");
			}

			if (this.Find(cname) != null || this.Any(_ => _.BinKey == cname.BinHash()))
			{
				throw new CollectionExistenceException(cname);
			}
		}

		/// <summary>
		/// Exports collection with CollectionName specified to a filename provided.
		/// </summary>
		/// <param name="cname">CollectionName of a collection to export.</param>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		/// <param name="serialized">True if collection exported should be serialized; 
		/// false otherwise.</param>
		public override void Export(string cname, BinaryWriter bw, bool serialized = true)
		{
			var index = this.IndexOf(cname);

			if (index == -1)
			{
				throw new Exception($"Collection named {cname} does not exist");
			}

			var volume = this[index];

			if (serialized)
			{
				volume.Serialize(bw);
			}
			else
			{
				bw.Write(CollisionVolume.MainID);
				bw.Write(-1);
				var start = bw.BaseStream.Position;
				volume.Assemble(bw);
				var end = bw.BaseStream.Position;
				bw.BaseStream.Position = start - 4;
				bw.Write((int)(end - start));
				bw.BaseStream.Position = end;
			}
		}

		/// <summary>
		/// Imports collection from file provided and attempts to add it to the end of 
		/// this <see cref="Manager{T}"/> in case it does not exist.
		/// </summary>
		/// <param name="type">Type of serialization of a collection.</param>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public override void Import(SerializeType type, BinaryReader br)
		{
			var position = br.BaseStream.Position;
			var header = new SerializationHeader();
			header.Read(br);

			if (header.ID == BinBlockID.Nikki)
			{
				if (header.Game != this.GameINT)
				{
					throw new Exception($"Stated game inside collection is {header.Game}, while should be {this.GameINT}");
				}

				if (header.Name != this.Name)
				{
					throw new Exception($"Imported collection is not a collection of type {this.Name}");
				}

				var collection = this.CreateVolume();
				collection.Deserialize(br);
				this.ImportVolume(type, collection);
				return;
			}

			br.BaseStream.Position = position;
			if (br.ReadUInt32() != CollisionVolume.MainID)
			{
				throw new InvalidDataException("File is not a collision volume chunk (0x80034020)");
			}

			var size = br.ReadInt32();
			var volumes = ReadVolumes(br, br.BaseStream.Position + size);
			if (volumes == null) throw new InvalidDataException("Collision volume chunk is not valid");

			foreach (var volume in volumes)
			{
				volume.ShowAs(volume.CollectionName);
				this.ImportVolume(type, volume);
			}
		}

		private void ImportVolume(SerializeType type, CollisionVolume collection)
		{
			var index = this.IndexOf(collection.CollectionName);

			if (index == -1)
			{
				this.Add(collection);
			}
			else if (type != SerializeType.Negate)
			{
				this.Replace(collection, index);
			}
		}
	}
}
