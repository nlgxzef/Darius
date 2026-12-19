using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Exception;
using Nikki.Support.Shared.Class;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;



namespace Nikki.Support.Shared.Framework
{
	/// <summary>
	/// <see cref="Manager{T}"/> of the splines of chunk 0x8003B000 (QuickSpline). Every spline is written in one pack,
	/// where the file had its first pack; a pack that is not as the game reads it is kept as it is.
	/// </summary>
	/// <typeparam name="TSpline">Spline class of the game.</typeparam>
	public abstract class QuickSplineManagerBase<TSpline> : Manager<TSpline>, IQuickSplineManager where TSpline : QuickSpline, new()
	{
		// packs that are kept as they are, by where they are in the file read
		private readonly HashSet<long> _kept = new HashSet<long>();

		/// <summary>
		/// Name of this manager.
		/// </summary>
		public override string Name => "QuickSplines";

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		public override string GameSTR => this.GameINT.ToString();

		/// <summary>
		/// Splines are always exported serialized.
		/// </summary>
		public override bool AllowsNoSerialization => false;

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
		public override Type CollectionType => typeof(TSpline);

		/// <summary>
		/// Initializes new instance of <see cref="QuickSplineManagerBase{TSpline}"/>.
		/// </summary>
		/// <param name="db"><see cref="FileBase"/> to which this manager belongs to.</param>
		protected QuickSplineManagerBase(FileBase db) : base(db)
		{
			this.Extender = 4;
			this.Alignment = new Alignment(0x10, Alignment.AlignmentType.Modular);
		}

		/// <inheritdoc/>
		public void CheckName(string cname, QuickSpline spline)
		{
			if (String.IsNullOrWhiteSpace(cname))
			{
				throw new ArgumentNullException("CollectionName cannot be null, empty or whitespace");
			}

			if (cname.Any(Char.IsWhiteSpace))
			{
				throw new ArgumentException("CollectionName cannot contain whitespace");
			}

			// the game finds splines by their key, so two cannot have the same one
			var key = RecordFields.StringToHash(cname);
			if (this.Any(_ => !ReferenceEquals(_, spline) && _.Key == key))
			{
				throw new CollectionExistenceException(cname);
			}
		}

		/// <summary>
		/// Checks whether CollectionName provided allows creation of a new collection.
		/// </summary>
		/// <param name="cname">CollectionName to check.</param>
		internal override void CreationCheck(string cname) => this.CheckName(cname, null);

		/// <summary>
		/// Writes every spline as one pack.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		internal override void Assemble(BinaryWriter bw)
		{
			var written = false;
			this.AssembleRest(bw, ref written);
		}

		/// <summary>
		/// Writes the pack where the file had one.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		/// <param name="offset">Where the file had the pack.</param>
		/// <param name="written">Whether the splines were written already.</param>
		/// <returns>False if the pack of the file is kept as it is; true if it is written or left out, its splines
		/// being in the one written.</returns>
		internal bool AssembleNext(BinaryWriter bw, long offset, ref bool written)
		{
			if (this._kept.Contains(offset)) return false;
			if (written) return true;

			written = true;
			if (this.Count > 0)
			{
				bw.GenerateAlignment(offset, BinBlockID.QuickSpline);
				this.WritePack(bw);
			}

			return true;
		}

		/// <summary>
		/// Writes the pack if the file had none.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		/// <param name="written">Whether the splines were written already.</param>
		internal void AssembleRest(BinaryWriter bw, ref bool written)
		{
			if (written || this.Count == 0) return;
			written = true;
			bw.GeneratePadding(this.Alignment);
			this.WritePack(bw);
		}

		private void WritePack(BinaryWriter bw)
		{
			var start = bw.BaseStream.Position;
			bw.WriteEnum(BinBlockID.QuickSpline);
			bw.Write(0);
			foreach (var spline in this) spline.Assemble(bw);

			var end = bw.BaseStream.Position;
			bw.BaseStream.Position = start + 4;
			bw.Write((int)(end - start - 8));
			bw.BaseStream.Position = end;
		}

		// the name the game knows a key by, or the key in hexadecimal
		private static string KeyName(uint key) => key == 0 ? "0x00000000" : RecordFields.HashToString(key);

		/// <summary>
		/// Disassembles data into separate collections in this manager.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		/// <param name="block"><see cref="Block"/> with offsets.</param>
		internal override void Disassemble(BinaryReader br, Block block)
		{
			this._kept.Clear();
			if (Block.IsNullOrEmpty(block)) return;
			if (block.BlockID != BinBlockID.QuickSpline) return;

			foreach (var offset in block.Offsets)
			{
				br.BaseStream.Position = offset + 4;
				var size = br.ReadInt32();
				var end = br.BaseStream.Position + size;
				var splines = new List<TSpline>();
				var good = true;

				while (good && br.BaseStream.Position + 8 <= end)
				{
					var id = br.ReadUInt32();
					var length = br.ReadInt32();
					var next = br.BaseStream.Position + length;
					var spline = new TSpline() { Manager = this };

					good = id == QuickSpline.SplineID && length >= 0 && next <= end && spline.Read(br, length);
					if (!good) break;

					spline.SetName(KeyName(spline.Key));
					splines.Add(spline);
					br.BaseStream.Position = next;
				}

				// a pack the game reads otherwise, or with a key another one has, is kept as it is
				good = good && br.BaseStream.Position == end && splines.Select(_ => _.Key).Distinct().Count() == splines.Count &&
					!splines.Any(_ => this.Any(old => old.Key == _.Key));

				if (good) foreach (var spline in splines) this.Add(spline);
				else this._kept.Add(offset);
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

			this[index].Serialize(bw);
		}

		/// <summary>
		/// Imports collection from file provided and attempts to add it to the end of this
		/// <see cref="Manager{T}"/> in case it does not exist.
		/// </summary>
		/// <param name="type">Type of serialization of a collection.</param>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public override void Import(SerializeType type, BinaryReader br)
		{
			var header = new SerializationHeader();
			header.Read(br);

			if (header.ID != BinBlockID.Nikki)
			{
				throw new Exception($"Missing serialized header in the imported collection");
			}

			if (header.Game != this.GameINT)
			{
				throw new Exception($"Stated game inside collection is {header.Game}, while should be {this.GameINT}");
			}

			if (header.Name != this.Name)
			{
				throw new Exception($"Imported collection is not a collection of type {this.Name}");
			}

			var collection = new TSpline() { Manager = this };
			collection.Deserialize(br);

			var index = this.IndexOf(collection);

			if (index == -1)
			{
				this.CheckName(collection.CollectionName, null);
				this.Add(collection);
			}
			else if (type != SerializeType.Negate) this.Replace(collection, index);
		}
	}
}
