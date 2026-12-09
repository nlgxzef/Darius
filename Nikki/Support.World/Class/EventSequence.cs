using CoreExtensions.IO;
using CoreExtensions.Text;
using Nikki.Core;
using Nikki.Reflection.Enum;
using Nikki.Utils;
using Nikki.Support.Undercover.Class;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;



namespace Nikki.Support.World.Class
{
	/// <summary>
	/// <see cref="EventSequence"/> is one NFS World event sequence (a CARP script in a BCHUNK_CARP_EVENT_SEQUENCES block of
	/// GlobalB), read and written as Undercover's are. NFS World's exporter aligned the strings to 256 bytes and the other
	/// records to 16 from the script's start or 8 bytes past it, and padded each script to 32; both are kept. The bytes
	/// between the records it left as they were in its memory, which no record points at, so a sequence that is not changed
	/// is written back exactly as it was read.
	/// </summary>
	public class EventSequence : Undercover.Class.EventSequence
	{
		#region Fields

		private byte[] _original;
		private byte[] _assembled;
		private List<string> _names;
		private HashSet<string> _loadNames;

		#endregion

		#region Properties

		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override GameINT GameINT => GameINT.World;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override string GameSTR => GameINT.World.ToString();

		/// <summary>
		/// Place of the records, 0 or 8 bytes past the 16 byte boundaries counted from the script's start.
		/// </summary>
		[Browsable(false)]
		public int Phase { get; private set; }

		/// <summary>
		/// Event triggers no entry point leads to, which NFS World's sequences at times have; they are kept.
		/// </summary>
		[Category("Secondary - Lost")]
		[TypeConverter(typeof(ExpandableListConverter<CARP_EventTriggers>))]
		public List<CARP_EventTriggers> UnlinkedEventTriggers { get; } = new List<CARP_EventTriggers>();

		/// <summary>
		/// Event triggers no entry point leads to, which are written as well.
		/// </summary>
		protected override IEnumerable<CARP_EventTriggers> LostEventTriggers => this.UnlinkedEventTriggers;

		#endregion

		#region Main

		/// <summary>
		/// Initializes new instance of <see cref="EventSequence"/>.
		/// </summary>
		public EventSequence() : base() { }

		/// <summary>
		/// 
		/// </summary>
		/// <param name="CName"></param>
		/// <param name="manager"></param>
		public EventSequence(string CName, Manager<Undercover.Class.EventSequence> manager) : base(CName, manager) { }

		/// <summary>
		/// 
		/// </summary>
		/// <param name="br"></param>
		/// <param name="manager"></param>
		public EventSequence(BinaryReader br, Manager<Undercover.Class.EventSequence> manager) : base(br, manager) { }

		#endregion

		#region Methods

		/// <summary>
		/// Assembles <see cref="EventSequence"/> into a byte array: as it was read while nothing in it changed.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write <see cref="EventSequence"/> with.</param>
		public override void Assemble(BinaryWriter bw)
		{
			var data = this.AssembleScript();
			var unchanged = this._original != null && this._assembled != null && data.AsSpan().SequenceEqual(this._assembled);
			bw.Write(unchanged ? this._original : data);
		}

		/// <summary>
		/// Disassembles array into <see cref="EventSequence"/> properties.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read <see cref="EventSequence"/> with.</param>
		public override void Disassemble(BinaryReader br)
		{
			var reader = br as EndiannessAwareBinaryReader ?? new EndiannessAwareBinaryReader(br.BaseStream);
			var start = reader.BaseStream.Position;

			base.Disassemble(reader);
			this.FindLostEventTriggers();
			this._names = this.CARP?.Children?.Count > 0 && this.CARP.Children[0].InnerData is CARP_UnhasherStrings names ? new List<string>(names) : null;
			this._loadNames = null;

			var end = reader.BaseStream.Position;
			reader.BaseStream.Position = start;
			this._original = reader.ReadBytes((int)(end - start));
			reader.BaseStream.Position = end;

			this.Phase = ReadPhase(this._original);
			this._assembled = this.AssembleScript();
		}

		private static bool IsHexKey(string name) => name != null && name.Length == 10 && name.StartsWith("0x") && name.TryHexStringToUInt32(out _);

		// the event triggers the entry points do not lead to
		private void FindLostEventTriggers()
		{
			this.UnlinkedEventTriggers.Clear();
			if (this.CARP?.Children == null) return;

			var linked = new HashSet<CARP_EventTriggers>(ReferenceEqualityComparer.Instance);

			foreach (var entry in this.EntryPoints)
			{

				foreach (var sequence in entry.EventSequences)
				{

					if (sequence.Element == null) continue;
					foreach (var trigger in sequence.Element.EventTriggers) if (trigger.Element != null) linked.Add(trigger.Element);

				}

			}

			foreach (var child in this.CARP.Children)
			{

				if (child.InnerData is CARP_EventTriggers triggers && !linked.Contains(triggers)) this.UnlinkedEventTriggers.Add(triggers);

			}
		}

		// the strings come first after the record headers; where they start tells the place of all records
		private static int ReadPhase(byte[] data)
		{
			var position = 8;
			while (position + 4 <= data.Length && BitConverter.ToUInt32(data, position) == 0x11111111) position += 4;

			var carp = position + 0x10;
			if (carp + 0x20 > data.Length) return 0;

			var strings = carp + 0x10 + BitConverter.ToInt32(data, carp + 0x1C);
			return (strings - carp) % 0x10 == 8 ? 8 : 0;
		}

		// the script as Undercover's, aligned and padded as NFS World's exporter did
		private byte[] AssembleScript()
		{
			using var ms = new MemoryStream();
			using var bw = new BinaryWriter(ms);

			this.FlattenCARP();

			// the strings only name hashes for reading; the game's files list some names nothing uses and leave out some
			// that are used, so the names read are kept as they were, and only names of hashes added since come after them;
			// a hash not known stands in as its hex value, which is not a name
			if (this.CARP.Children.Count > 0 && this.CARP.Children[0].InnerData is CARP_UnhasherStrings names)
			{

				this._loadNames ??= new HashSet<string>(names);

				if (this._names != null)
				{

					var kept = new CARP_UnhasherStrings();
					kept.AddRange(this._names);

					foreach (var name in names)
					{

						if (!this._loadNames.Contains(name) && !kept.Contains(name) && !IsHexKey(name)) kept.AddVltHashSorted(name);

					}

					this.CARP.Children[0].InnerData = kept;

				}
				else names.RemoveAll(IsHexKey);

			}

			bw.WriteEnum(BinBlockID.NISScript);
			bw.Write(-1);
			var start = bw.BaseStream.Position;
			bw.Write(0x11111111);
			bw.Write(0x11111111);
			bw.Write(-1);
			bw.Write(0);
			bw.Write(0);
			bw.Write(0);
			var carp = bw.BaseStream.Position;

			this.CARP.WriteRecursive(bw);
			bw.FastAlignWriter(0x100, carp + this.Phase);
			this.CARP.WriteDataRecursive(bw);

			// the script ends padded to 32 bytes from its start; the records' alignment may have stepped past the last of them
			var end = carp + (ms.Length - carp + 0x1F) / 0x20 * 0x20;
			ms.SetLength(end);

			bw.BaseStream.Position = carp;
			this.CARP.WriteRecursive(bw);

			bw.BaseStream.Position = start - 4;
			bw.Write((int)(end - start));
			bw.BaseStream.Position = start + 8;
			bw.Write((int)(end - carp));

			return ms.ToArray();
		}

		#endregion

		#region Serialization

		/// <summary>
		/// Serializes instance into a byte array and stores it in the file provided.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public override void Serialize(BinaryWriter bw)
		{
			byte[] array;
			using (var ms = new MemoryStream(0x1000))
			using (var writer = new BinaryWriter(ms))
			{

				this.Assemble(writer);
				array = ms.ToArray();

			}

			array = Interop.Compress(array, LZCompressionType.RAWW);

			var header = new SerializationHeader(array.Length, this.GameINT, this.Manager.Name);
			header.Write(bw);
			bw.Write(array.Length);
			bw.Write(array);
		}

		#endregion
	}
}
