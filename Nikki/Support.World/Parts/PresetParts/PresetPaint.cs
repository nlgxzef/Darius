using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Utils;
using System;
using System.IO;



namespace Nikki.Support.World.Parts.PresetParts
{
	/// <summary>
	/// A paint of a NFS World preset car: whether it is set, its group and hue, saturation and variance.
	/// </summary>
	public class PresetPaint : SubPart
	{
		/// <summary>
		/// Size of a paint in the preset car, without the flag that says whether it is set.
		/// </summary>
		public const int Size = 12;

		/// <summary>
		/// Whether the preset sets this paint.
		/// </summary>
		[AccessModifiable()]
		public eBoolean IsSet { get; set; }

		/// <summary>
		/// Paint group.
		/// </summary>
		[AccessModifiable()]
		public string Group { get; set; } = String.Empty;

		/// <summary>
		/// Paint hue.
		/// </summary>
		[AccessModifiable()]
		public string Hue { get; set; } = String.Empty;

		/// <summary>
		/// Paint saturation.
		/// </summary>
		[AccessModifiable()]
		public byte Saturation { get; set; }

		/// <summary>
		/// Paint variance.
		/// </summary>
		[AccessModifiable()]
		public byte Variance { get; set; }

		// two bytes after the variance, zero in the game's files
		private short _padding;

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new PresetPaint();
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Clones values of another <see cref="SubPart"/>.
		/// </summary>
		/// <param name="other"><see cref="SubPart"/> to clone.</param>
		public override void CloneValuesFrom(SubPart other)
		{
			if (other is PresetPaint paint)
			{

				this.IsSet = paint.IsSet;
				this.Group = paint.Group;
				this.Hue = paint.Hue;
				this.Saturation = paint.Saturation;
				this.Variance = paint.Variance;
				this._padding = paint._padding;

			}
		}

		/// <summary>
		/// Reads the paint (without its flag) with <see cref="BinaryReader"/> provided.
		/// </summary>
		public void Read(BinaryReader br)
		{
			this.Group = br.ReadUInt32().BinString(LookupReturn.EMPTY);
			this.Hue = br.ReadUInt32().BinString(LookupReturn.EMPTY);
			this.Saturation = br.ReadByte();
			this.Variance = br.ReadByte();
			this._padding = br.ReadInt16();
		}

		/// <summary>
		/// Writes the paint (without its flag) with <see cref="BinaryWriter"/> provided.
		/// </summary>
		public void Write(BinaryWriter bw)
		{
			bw.Write(this.Group.BinHash());
			bw.Write(this.Hue.BinHash());
			bw.Write(this.Saturation);
			bw.Write(this.Variance);
			bw.Write(this._padding);
		}

		/// <summary>
		/// Returns the paint's group and hue.
		/// </summary>
		public override string ToString() => $"{this.Group} {this.Hue}";
	}
}
