using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using System;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.Shared.Parts.StichParts
{
	/// <summary>
	/// A sample of a <see cref="Class.SoundStich"/> (SND_SampleRef): which sample of the bank it plays, and how.
	/// </summary>
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public class StichSample : SubPart
	{
		// size of a sample in Carbon; Most Wanted and Underground 2 keep the index and the kind in a byte each
		internal const int WideSize = 0x14;
		internal const int NarrowSize = 0x10;

		/// <summary>
		/// Index of the sample in the sound bank; up to 255 in Most Wanted and Underground 2.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Index of the sample in the sound bank; up to 255 in Most Wanted and Underground 2.")]
		public uint SampleIndex { get; set; }

		/// <summary>
		/// Kind of the stich the sample is for; the same as that of the stich in the game's files.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Kind of the stich the sample is for; the same as that of the stich in the game's files.")]
		public short StichType { get; set; }

		/// <summary>
		/// Volume of the sample.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Volume of the sample.")]
		public ushort Volume { get; set; }

		/// <summary>
		/// Pitch of the sample.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Pitch of the sample.")]
		public ushort Pitch { get; set; }

		/// <summary>
		/// Offset of the sample.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Offset of the sample.")]
		public ushort Offset { get; set; }

		/// <summary>
		/// Azimuth of the sample (bAngle, 65536 for a full turn).
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Azimuth of the sample (bAngle, 65536 for a full turn).")]
		public ushort Azimuth { get; set; }

		/// <summary>
		/// Random change of the volume.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Random change of the volume.")]
		public ushort RandomVolume { get; set; }

		/// <summary>
		/// Random change of the pitch.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Random change of the pitch.")]
		public short RandomPitch { get; set; }

		/// <summary>
		/// Priority of the sample.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Priority of the sample.")]
		public byte Priority { get; set; }

		/// <summary>
		/// How the sample gets quieter with distance.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("How the sample gets quieter with distance.")]
		public byte RollOffType { get; set; }

		internal static StichSample Read(byte[] data, int at, bool wide)
		{
			var result = new StichSample()
			{
				SampleIndex = wide ? BitConverter.ToUInt32(data, at) : data[at],
				StichType = wide ? BitConverter.ToInt16(data, at + 0x04) : (sbyte)data[at + 0x01],
			};

			at += wide ? 0x06 : 0x02;
			result.Volume = BitConverter.ToUInt16(data, at);
			result.Pitch = BitConverter.ToUInt16(data, at + 0x02);
			result.Offset = BitConverter.ToUInt16(data, at + 0x04);
			result.Azimuth = BitConverter.ToUInt16(data, at + 0x06);
			result.RandomVolume = BitConverter.ToUInt16(data, at + 0x08);
			result.RandomPitch = BitConverter.ToInt16(data, at + 0x0A);
			result.Priority = data[at + 0x0C];
			result.RollOffType = data[at + 0x0D];
			return result;
		}

		internal void Write(BinaryWriter bw, bool wide)
		{
			if (wide)
			{

				bw.Write(this.SampleIndex);
				bw.Write(this.StichType);

			}
			else
			{

				if (this.SampleIndex > Byte.MaxValue) throw new InvalidDataException($"Sample index {this.SampleIndex} is more than {Byte.MaxValue}, the most this game keeps");
				if (this.StichType < SByte.MinValue || this.StichType > SByte.MaxValue) throw new InvalidDataException($"Stich kind {this.StichType} of a sample does not fit in a byte");
				bw.Write((byte)this.SampleIndex);
				bw.Write((sbyte)this.StichType);

			}

			bw.Write(this.Volume);
			bw.Write(this.Pitch);
			bw.Write(this.Offset);
			bw.Write(this.Azimuth);
			bw.Write(this.RandomVolume);
			bw.Write(this.RandomPitch);
			bw.Write(this.Priority);
			bw.Write(this.RollOffType);
		}

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new StichSample();
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Clones values of another <see cref="SubPart"/>.
		/// </summary>
		/// <param name="other"><see cref="SubPart"/> to clone.</param>
		public override void CloneValuesFrom(SubPart other)
		{
			if (other is StichSample part && !ReferenceEquals(this, other))
			{

				this.SampleIndex = part.SampleIndex;
				this.StichType = part.StichType;
				this.Volume = part.Volume;
				this.Pitch = part.Pitch;
				this.Offset = part.Offset;
				this.Azimuth = part.Azimuth;
				this.RandomVolume = part.RandomVolume;
				this.RandomPitch = part.RandomPitch;
				this.Priority = part.Priority;
				this.RollOffType = part.RollOffType;

			}
		}

		/// <summary>
		/// Returns the sample index of this part.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString() => $"Sample {this.SampleIndex}";
	}
}
