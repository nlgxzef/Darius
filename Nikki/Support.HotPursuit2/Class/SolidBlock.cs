using Nikki.Core;
using Nikki.Support.HotPursuit2.Framework;
using Nikki.Support.Shared.Parts.SolidParts;
using Nikki.Utils;
using System;
using System.ComponentModel;



namespace Nikki.Support.HotPursuit2.Class
{
	/// <summary>
	/// <see cref="SolidBlock"/> is a solid list of Hot Pursuit 2 (chunk 0x80034000), the older form of the lists of the
	/// later games: a header with only the file name, then one nested chunk per solid. Read only.
	/// </summary>
	public class SolidBlock : Shared.Class.SolidBlock
	{
		private const uint ListHeader = 0x00034001;     // the file name
		private const uint SolidChunks = 0x80034002;    // one solid
		private const uint Solid = 0x00034003;          // eSolid
		private const uint TextureTable = 0x00034006;   // texture keys, 8 bytes each
		private const uint MarkerTable = 0x00034007;    // position markers, 0x60 bytes each
		private const uint LightTable = 0x0003401D;     // light material keys, 8 bytes each
		private const int MarkerSize = 0x60;

		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override GameINT GameINT => GameINT.HotPursuit2;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override string GameSTR => GameINT.HotPursuit2.ToString();

		/// <summary>
		/// Manager to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public SolidBlockManager Manager { get; set; }

		/// <summary>
		/// The header is the file name alone (0x34 bytes, a runtime pointer at its end).
		/// </summary>
		protected override int ListHeaderSize => 0x34;

		/// <summary>
		/// Where the name of a solid starts in Hot Pursuit 2's eSolid.
		/// </summary>
		protected override int SolidNameOffset => 0x10;

		/// <summary>
		/// Hot Pursuit 2's eSolid has no Volume or Density.
		/// </summary>
		protected override int SolidVolumeOffset => -1;

		/// <summary>
		/// The file name starts the header.
		/// </summary>
		protected override (int Offset, int Length) HeaderFilenameField => (0x00, 0x30);

		/// <summary>
		/// The header has no group name.
		/// </summary>
		protected override (int Offset, int Length) HeaderGroupNameField => (-1, 0);

		/// <summary>
		/// The header has no version.
		/// </summary>
		protected override int HeaderVersionOffset => -1;

		/// <summary>
		/// The header has no number of solids: the solids read are counted.
		/// </summary>
		protected override int HeaderNumSolidsOffset => -1;

		/// <summary>
		/// Reads the header and every solid of the list (LoaderSolidList).
		/// </summary>
		protected override void Parse()
		{
			this.HeaderOffset = -1;
			this.Solids.Clear();
			var data = this.Data;

			foreach (var (id, start, end) in Children(data, 8, data.Length))
			{
				if (id == ListHeader && end - start >= this.ListHeaderSize) this.HeaderOffset = start;
				else if (id == SolidChunks)
				{
					var info = this.ReadSolid(data, start, end);
					if (info != null) this.Solids.Add(info);
				}
			}
		}

		private SolidInfo ReadSolid(byte[] data, int start, int end)
		{
			SolidInfo info = null;
			int lights = 0;

			foreach (var (id, cstart, cend) in Children(data, start, end))
			{
				if (id == Solid)
				{
					// the game puts the solid at 16 bytes aligned in memory, past the padding before it
					var at = AlignedData(cstart, this.Offset);
					if (at + 0xB0 > cend) continue;

					info = new SolidInfo()
					{
						Version = data[at + 0x0C],
						Flags = BitConverter.ToUInt16(data, at + 0x30),
						NameHash = BitConverter.ToUInt32(data, at + 0x08),
						NumPolys = BitConverter.ToInt16(data, at + 0x36),
						NumVerts = BitConverter.ToInt16(data, at + 0x38),
						AABBMinX = BitConverter.ToSingle(data, at + 0x40),
						AABBMinY = BitConverter.ToSingle(data, at + 0x44),
						AABBMinZ = BitConverter.ToSingle(data, at + 0x48),
						AABBMaxX = BitConverter.ToSingle(data, at + 0x50),
						AABBMaxY = BitConverter.ToSingle(data, at + 0x54),
						AABBMaxZ = BitConverter.ToSingle(data, at + 0x58),
						Name = ReadString(data, at + this.SolidNameOffset, 0x18),
					};

					// the name field is short; a longer name is cut off, so a known name of the hash is shown
					if (info.Name.BinHash() != info.NameHash)
					{
						var known = info.NameHash.BinString(LookupReturn.EMPTY);
						if (!String.IsNullOrEmpty(known)) info.Name = known;
					}

					lights = BitConverter.ToInt16(data, at + 0xAE);
				}
				else if (info != null && id == TextureTable)
				{
					info.Textures = KeyList(data, cstart, cend, (cend - cstart) / 8);
				}
				else if (info != null && id == LightTable)
				{
					var at = AlignedData(cstart, this.Offset);
					info.LightMaterials = KeyList(data, at, Math.Min(cend, at + lights * 8), lights);
				}
				else if (info != null && id == MarkerTable)
				{
					var at = AlignedData(cstart, this.Offset);
					info.NumPositionMarkers = (sbyte)Math.Min(SByte.MaxValue, Math.Max(0, (cend - at) / MarkerSize));
				}
			}

			return info;
		}
	}
}
