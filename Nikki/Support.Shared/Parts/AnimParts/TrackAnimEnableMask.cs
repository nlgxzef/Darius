using CoreExtensions.Conversions;
using Nikki.Reflection.Attributes;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.Shared.Parts.AnimParts
{
	/// <summary>
	/// Which race scenes a track can play (CTrackRaceAnimEnableMask). Each bit enables the candidate
	/// at the same position in its list, so the order of the candidate lists matters.
	/// </summary>
	public class TrackAnimEnableMask : AnimRecord
	{
		/// <summary>
		/// Size of the record in the data.
		/// </summary>
		public override int Size => 12;

		/// <summary>
		/// Number of the track.
		/// </summary>
		[AccessModifiable()]
		public ushort TrackNumber { get; set; }

		/// <summary>
		/// Bits of the online race start candidates the track can play.
		/// </summary>
		[AccessModifiable()]
		[TypeConverter(typeof(HexConverter))]
		public ushort OnlineRaceStartAnimEnable { get; set; }

		/// <summary>
		/// Bits of the race start candidates the track can play.
		/// </summary>
		[AccessModifiable()]
		[TypeConverter(typeof(HexConverter))]
		public uint RaceStartAnimEnable1 { get; set; }

		/// <summary>
		/// More bits of the race start candidates the track can play.
		/// </summary>
		[AccessModifiable()]
		[TypeConverter(typeof(HexConverter))]
		public ushort RaceStartAnimEnable2 { get; set; }

		/// <summary>
		/// Bits of the race end candidates the track can play.
		/// </summary>
		[AccessModifiable()]
		[TypeConverter(typeof(HexConverter))]
		public ushort RaceEndAnimEnable { get; set; }

		/// <summary>
		/// Reads the record.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public override void Read(BinaryReader br)
		{
			this.TrackNumber = br.ReadUInt16();
			this.OnlineRaceStartAnimEnable = br.ReadUInt16();
			this.RaceStartAnimEnable1 = br.ReadUInt32();
			this.RaceStartAnimEnable2 = br.ReadUInt16();
			this.RaceEndAnimEnable = br.ReadUInt16();
		}

		/// <summary>
		/// Writes the record.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public override void Write(BinaryWriter bw)
		{
			bw.Write(this.TrackNumber);
			bw.Write(this.OnlineRaceStartAnimEnable);
			bw.Write(this.RaceStartAnimEnable1);
			bw.Write(this.RaceStartAnimEnable2);
			bw.Write(this.RaceEndAnimEnable);
		}

		/// <summary>
		/// Returns the track number.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString() => $"Track {this.TrackNumber}";
	}
}
