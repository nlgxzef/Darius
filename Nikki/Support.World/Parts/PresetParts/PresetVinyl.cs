using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Utils;
using System;
using System.IO;



namespace Nikki.Support.World.Parts.PresetParts
{
	/// <summary>
	/// A vinyl of a NFS World preset car: the vinyl, where it is, and four colours.
	/// </summary>
	public class PresetVinyl : SubPart
	{
		/// <summary>
		/// Size of a vinyl in the preset car.
		/// </summary>
		public const int Size = 0x38;

		/// <summary>
		/// Vinyl.
		/// </summary>
		[AccessModifiable()]
		public string Vinyl { get; set; } = String.Empty;

		/// <summary>
		/// Translation on the X axis.
		/// </summary>
		[AccessModifiable()]
		public short TranslationX { get; set; }

		/// <summary>
		/// Translation on the Y axis.
		/// </summary>
		[AccessModifiable()]
		public short TranslationY { get; set; }

		/// <summary>
		/// Scale on the X axis.
		/// </summary>
		[AccessModifiable()]
		public short ScaleX { get; set; }

		/// <summary>
		/// Scale on the Y axis.
		/// </summary>
		[AccessModifiable()]
		public short ScaleY { get; set; }

		/// <summary>
		/// Rotation.
		/// </summary>
		[AccessModifiable()]
		public byte Rotation { get; set; }

		/// <summary>
		/// Shear.
		/// </summary>
		[AccessModifiable()]
		public byte Shear { get; set; }

		/// <summary>
		/// Hue of the first colour.
		/// </summary>
		[AccessModifiable()]
		public string Hue1 { get; set; } = String.Empty;

		/// <summary>
		/// Saturation of the first colour.
		/// </summary>
		[AccessModifiable()]
		public byte Saturation1 { get; set; }

		/// <summary>
		/// Variance of the first colour.
		/// </summary>
		[AccessModifiable()]
		public byte Variance1 { get; set; }

		/// <summary>
		/// Hue of the second colour.
		/// </summary>
		[AccessModifiable()]
		public string Hue2 { get; set; } = String.Empty;

		/// <summary>
		/// Saturation of the second colour.
		/// </summary>
		[AccessModifiable()]
		public byte Saturation2 { get; set; }

		/// <summary>
		/// Variance of the second colour.
		/// </summary>
		[AccessModifiable()]
		public byte Variance2 { get; set; }

		/// <summary>
		/// Hue of the third colour.
		/// </summary>
		[AccessModifiable()]
		public string Hue3 { get; set; } = String.Empty;

		/// <summary>
		/// Saturation of the third colour.
		/// </summary>
		[AccessModifiable()]
		public byte Saturation3 { get; set; }

		/// <summary>
		/// Variance of the third colour.
		/// </summary>
		[AccessModifiable()]
		public byte Variance3 { get; set; }

		/// <summary>
		/// Hue of the fourth colour.
		/// </summary>
		[AccessModifiable()]
		public string Hue4 { get; set; } = String.Empty;

		/// <summary>
		/// Saturation of the fourth colour.
		/// </summary>
		[AccessModifiable()]
		public byte Saturation4 { get; set; }

		/// <summary>
		/// Variance of the fourth colour.
		/// </summary>
		[AccessModifiable()]
		public byte Variance4 { get; set; }

		/// <summary>
		/// Whether the vinyl is mirrored.
		/// </summary>
		[AccessModifiable()]
		public eBoolean IsMirrored { get; set; }

		// the bytes the game's files keep zero: after the shear (2 and 4) and after each colour (2)
		private readonly byte[] _blanks = new byte[6 + 4 * 2];

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new PresetVinyl();
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Clones values of another <see cref="SubPart"/>.
		/// </summary>
		/// <param name="other"><see cref="SubPart"/> to clone.</param>
		public override void CloneValuesFrom(SubPart other)
		{
			if (other is PresetVinyl vinyl)
			{

				this.Vinyl = vinyl.Vinyl;
				this.TranslationX = vinyl.TranslationX;
				this.TranslationY = vinyl.TranslationY;
				this.ScaleX = vinyl.ScaleX;
				this.ScaleY = vinyl.ScaleY;
				this.Rotation = vinyl.Rotation;
				this.Shear = vinyl.Shear;
				this.Hue1 = vinyl.Hue1; this.Saturation1 = vinyl.Saturation1; this.Variance1 = vinyl.Variance1;
				this.Hue2 = vinyl.Hue2; this.Saturation2 = vinyl.Saturation2; this.Variance2 = vinyl.Variance2;
				this.Hue3 = vinyl.Hue3; this.Saturation3 = vinyl.Saturation3; this.Variance3 = vinyl.Variance3;
				this.Hue4 = vinyl.Hue4; this.Saturation4 = vinyl.Saturation4; this.Variance4 = vinyl.Variance4;
				this.IsMirrored = vinyl.IsMirrored;
				vinyl._blanks.CopyTo(this._blanks, 0);

			}
		}

		/// <summary>
		/// Reads the vinyl with <see cref="BinaryReader"/> provided.
		/// </summary>
		public void Read(BinaryReader br)
		{
			this.Vinyl = br.ReadUInt32().BinString(LookupReturn.EMPTY);
			this.TranslationX = br.ReadInt16();
			this.TranslationY = br.ReadInt16();
			this.ScaleX = br.ReadInt16();
			this.ScaleY = br.ReadInt16();
			this.Rotation = br.ReadByte();
			this.Shear = br.ReadByte();
			br.Read(this._blanks, 0, 6);
			(this.Hue1, this.Saturation1, this.Variance1) = this.ReadColour(br, 0);
			(this.Hue2, this.Saturation2, this.Variance2) = this.ReadColour(br, 1);
			(this.Hue3, this.Saturation3, this.Variance3) = this.ReadColour(br, 2);
			(this.Hue4, this.Saturation4, this.Variance4) = this.ReadColour(br, 3);
			this.IsMirrored = br.ReadInt32() != 0 ? eBoolean.True : eBoolean.False;
		}

		/// <summary>
		/// Writes the vinyl with <see cref="BinaryWriter"/> provided.
		/// </summary>
		public void Write(BinaryWriter bw)
		{
			bw.Write(this.Vinyl.BinHash());
			bw.Write(this.TranslationX);
			bw.Write(this.TranslationY);
			bw.Write(this.ScaleX);
			bw.Write(this.ScaleY);
			bw.Write(this.Rotation);
			bw.Write(this.Shear);
			bw.Write(this._blanks, 0, 6);
			this.WriteColour(bw, 0, this.Hue1, this.Saturation1, this.Variance1);
			this.WriteColour(bw, 1, this.Hue2, this.Saturation2, this.Variance2);
			this.WriteColour(bw, 2, this.Hue3, this.Saturation3, this.Variance3);
			this.WriteColour(bw, 3, this.Hue4, this.Saturation4, this.Variance4);
			bw.Write(this.IsMirrored == eBoolean.True ? 1 : 0);
		}

		private (string, byte, byte) ReadColour(BinaryReader br, int index)
		{
			var hue = br.ReadUInt32().BinString(LookupReturn.EMPTY);
			var saturation = br.ReadByte();
			var variance = br.ReadByte();
			br.Read(this._blanks, 6 + index * 2, 2);
			return (hue, saturation, variance);
		}

		private void WriteColour(BinaryWriter bw, int index, string hue, byte saturation, byte variance)
		{
			bw.Write(hue.BinHash());
			bw.Write(saturation);
			bw.Write(variance);
			bw.Write(this._blanks, 6 + index * 2, 2);
		}

		/// <summary>
		/// Returns the vinyl.
		/// </summary>
		public override string ToString() => this.Vinyl;
	}
}
