using CoreExtensions.Conversions;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Utils;
using System;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.World.Parts.VinylParts
{
	/// <summary>
	/// A layer of an NFS World <see cref="Class.Vinyl"/>: a texture of the vinyl's texture pack drawn with the effects
	/// the vector vinyls of Carbon have (fill, gradient, stroke, glow and shadows). The game keeps one 0xD0 byte record per
	/// layer; each effect starts with whether it is used and its color, which the game turns from RGBA into ARGB when it loads
	/// the vinyl. Effects are named after the Carbon effects they look like. Bytes not known are kept as they were read.
	/// </summary>
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public class VinylLayer : SubPart
	{
		/// <summary>
		/// Size of a layer record.
		/// </summary>
		public const int BaseClassSize = 0xD0;

		private readonly byte[] _data = new byte[BaseClassSize];

		/// <summary>
		/// Texture of the vinyl's texture pack the layer draws.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		public string TextureName { get; set; } = String.Empty;

		/// <summary>
		/// Not known; 0x80 in almost every layer.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		public int TextureUnknown { get; set; } = 0x80;

		/// <summary>
		/// Whether the drop shadow is drawn.
		/// </summary>
		[AccessModifiable()]
		[Category("DropShadow")]
		public eBoolean DropShadowExists { get; set; }

		/// <summary>
		/// Color of the drop shadow, as 0xRRGGBBAA.
		/// </summary>
		[AccessModifiable()]
		[Category("DropShadow")]
		[TypeConverter(typeof(HexConverter))]
		public uint DropShadowColor { get; set; }

		/// <summary>
		/// Horizontal offset of the drop shadow.
		/// </summary>
		[AccessModifiable()]
		[Category("DropShadow")]
		public float DropShadowDisperseU { get; set; }

		/// <summary>
		/// Vertical offset of the drop shadow.
		/// </summary>
		[AccessModifiable()]
		[Category("DropShadow")]
		public float DropShadowDisperseV { get; set; }

		/// <summary>
		/// Size of the drop shadow.
		/// </summary>
		[AccessModifiable()]
		[Category("DropShadow")]
		public float DropShadowSize { get; set; }

		/// <summary>
		/// Blur of the drop shadow.
		/// </summary>
		[AccessModifiable()]
		[Category("DropShadow")]
		public float DropShadowBlur { get; set; }

		/// <summary>
		/// Whether the layer is filled with a color.
		/// </summary>
		[AccessModifiable()]
		[Category("Fill")]
		public eBoolean FillExists { get; set; }

		/// <summary>
		/// Fill color, as 0xRRGGBBAA.
		/// </summary>
		[AccessModifiable()]
		[Category("Fill")]
		[TypeConverter(typeof(HexConverter))]
		public uint FillColor { get; set; }

		/// <summary>
		/// Whether the gradient is drawn.
		/// </summary>
		[AccessModifiable()]
		[Category("Gradient")]
		public eBoolean GradientExists { get; set; }

		/// <summary>
		/// First color of the gradient, as 0xRRGGBBAA.
		/// </summary>
		[AccessModifiable()]
		[Category("Gradient")]
		[TypeConverter(typeof(HexConverter))]
		public uint GradientColor1 { get; set; }

		/// <summary>
		/// Second color of the gradient, as 0xRRGGBBAA.
		/// </summary>
		[AccessModifiable()]
		[Category("Gradient")]
		[TypeConverter(typeof(HexConverter))]
		public uint GradientColor2 { get; set; }

		/// <summary>
		/// Length of the gradient.
		/// </summary>
		[AccessModifiable()]
		[Category("Gradient")]
		public float GradientLength { get; set; }

		/// <summary>
		/// X of the gradient's direction.
		/// </summary>
		[AccessModifiable()]
		[Category("Gradient")]
		public float GradientDirectionX { get; set; }

		/// <summary>
		/// Y of the gradient's direction.
		/// </summary>
		[AccessModifiable()]
		[Category("Gradient")]
		public float GradientDirectionY { get; set; }

		/// <summary>
		/// Horizontal offset of the gradient.
		/// </summary>
		[AccessModifiable()]
		[Category("Gradient")]
		public float GradientOffsetU { get; set; }

		/// <summary>
		/// Vertical offset of the gradient.
		/// </summary>
		[AccessModifiable()]
		[Category("Gradient")]
		public float GradientOffsetV { get; set; }

		/// <summary>
		/// Whether the inner glow is drawn.
		/// </summary>
		[AccessModifiable()]
		[Category("InnerGlow")]
		public eBoolean InnerGlowExists { get; set; }

		/// <summary>
		/// Color of the inner glow, as 0xRRGGBBAA.
		/// </summary>
		[AccessModifiable()]
		[Category("InnerGlow")]
		[TypeConverter(typeof(HexConverter))]
		public uint InnerGlowColor { get; set; }

		/// <summary>
		/// Edge value of the inner glow.
		/// </summary>
		[AccessModifiable()]
		[Category("InnerGlow")]
		public int InnerGlowEdge { get; set; }

		/// <summary>
		/// Size of the inner glow.
		/// </summary>
		[AccessModifiable()]
		[Category("InnerGlow")]
		public float InnerGlowSize { get; set; }

		/// <summary>
		/// Choke value of the inner glow.
		/// </summary>
		[AccessModifiable()]
		[Category("InnerGlow")]
		public float InnerGlowChoke { get; set; }

		/// <summary>
		/// Whether the inner shadow is drawn.
		/// </summary>
		[AccessModifiable()]
		[Category("InnerShadow")]
		public eBoolean InnerShadowExists { get; set; }

		/// <summary>
		/// Color of the inner shadow, as 0xRRGGBBAA.
		/// </summary>
		[AccessModifiable()]
		[Category("InnerShadow")]
		[TypeConverter(typeof(HexConverter))]
		public uint InnerShadowColor { get; set; }

		/// <summary>
		/// Horizontal offset of the inner shadow.
		/// </summary>
		[AccessModifiable()]
		[Category("InnerShadow")]
		public float InnerShadowDisperseU { get; set; }

		/// <summary>
		/// Vertical offset of the inner shadow.
		/// </summary>
		[AccessModifiable()]
		[Category("InnerShadow")]
		public float InnerShadowDisperseV { get; set; }

		/// <summary>
		/// Size of the inner shadow.
		/// </summary>
		[AccessModifiable()]
		[Category("InnerShadow")]
		public float InnerShadowSize { get; set; }

		/// <summary>
		/// Choke value of the inner shadow.
		/// </summary>
		[AccessModifiable()]
		[Category("InnerShadow")]
		public float InnerShadowChoke { get; set; }

		/// <summary>
		/// Whether the stroke is drawn.
		/// </summary>
		[AccessModifiable()]
		[Category("Stroke")]
		public eBoolean StrokeExists { get; set; }

		/// <summary>
		/// Color of the stroke, as 0xRRGGBBAA.
		/// </summary>
		[AccessModifiable()]
		[Category("Stroke")]
		[TypeConverter(typeof(HexConverter))]
		public uint StrokeColor { get; set; }

		/// <summary>
		/// Thickness of the stroke.
		/// </summary>
		[AccessModifiable()]
		[Category("Stroke")]
		public float StrokeThickness { get; set; }

		/// <summary>
		/// Not known.
		/// </summary>
		[AccessModifiable()]
		[Category("Unknown")]
		public int Unknown1 { get; set; }

		/// <summary>
		/// Not known.
		/// </summary>
		[AccessModifiable()]
		[Category("Unknown")]
		public float Unknown2 { get; set; }

		/// <summary>
		/// Not known.
		/// </summary>
		[AccessModifiable()]
		[Category("Unknown")]
		public float Unknown3 { get; set; }

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new VinylLayer();
			Array.Copy(this._data, result._data, BaseClassSize);
			result.CloneValuesFrom(this);
			return result;
		}

		// colors are kept in the file as R, G, B and A bytes
		private static uint ReadColor(BinaryReader br)
		{
			var bytes = br.ReadBytes(4);
			return (uint)(bytes[0] << 24 | bytes[1] << 16 | bytes[2] << 8 | bytes[3]);
		}

		private static void WriteColor(BinaryWriter bw, uint color)
		{
			bw.Write((byte)(color >> 24));
			bw.Write((byte)(color >> 16));
			bw.Write((byte)(color >> 8));
			bw.Write((byte)color);
		}

		private static eBoolean ReadBoolean(BinaryReader br) => br.ReadInt32() != 0 ? eBoolean.True : eBoolean.False;

		private static void WriteBoolean(BinaryWriter bw, eBoolean value) => bw.Write(value == eBoolean.True ? 1 : 0);

		/// <summary>
		/// Reads a layer record using <see cref="BinaryReader"/> provided.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public void Read(BinaryReader br)
		{
			var data = br.ReadBytes(BaseClassSize);
			if (data.Length != BaseClassSize) throw new EndOfStreamException("Vinyl layer is cut short");
			Array.Copy(data, this._data, BaseClassSize);

			using var ms = new MemoryStream(data);
			using var reader = new BinaryReader(ms);

			this.DropShadowExists = ReadBoolean(reader);
			this.DropShadowColor = ReadColor(reader);
			this.DropShadowDisperseU = reader.ReadSingle();
			this.DropShadowDisperseV = reader.ReadSingle();
			this.DropShadowSize = reader.ReadSingle();
			this.DropShadowBlur = reader.ReadSingle();

			reader.BaseStream.Position = 0x30;
			this.FillExists = ReadBoolean(reader);
			this.FillColor = ReadColor(reader);

			reader.BaseStream.Position = 0x40;
			this.GradientExists = ReadBoolean(reader);
			this.GradientColor1 = ReadColor(reader);
			this.GradientColor2 = ReadColor(reader);
			this.GradientLength = reader.ReadSingle();
			this.GradientDirectionX = reader.ReadSingle();
			this.GradientDirectionY = reader.ReadSingle();
			this.GradientOffsetU = reader.ReadSingle();
			this.GradientOffsetV = reader.ReadSingle();

			reader.BaseStream.Position = 0x60;
			this.InnerGlowExists = ReadBoolean(reader);
			this.InnerGlowColor = ReadColor(reader);
			this.InnerGlowEdge = reader.ReadInt32();
			this.InnerGlowSize = reader.ReadSingle();
			this.InnerGlowChoke = reader.ReadSingle();

			reader.BaseStream.Position = 0x80;
			this.InnerShadowExists = ReadBoolean(reader);
			this.InnerShadowColor = ReadColor(reader);
			this.InnerShadowDisperseU = reader.ReadSingle();
			this.InnerShadowDisperseV = reader.ReadSingle();
			this.InnerShadowSize = reader.ReadSingle();
			this.InnerShadowChoke = reader.ReadSingle();

			reader.BaseStream.Position = 0xA0;
			this.StrokeExists = ReadBoolean(reader);
			this.StrokeColor = ReadColor(reader);
			this.StrokeThickness = reader.ReadSingle();
			this.Unknown1 = reader.ReadInt32();
			this.Unknown2 = reader.ReadSingle();
			this.Unknown3 = reader.ReadSingle();

			reader.BaseStream.Position = 0xC0;
			this.TextureName = reader.ReadUInt32().BinString(LookupReturn.EMPTY);
			this.TextureUnknown = reader.ReadInt32();
		}

		/// <summary>
		/// Writes the layer record using <see cref="BinaryWriter"/> provided.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Write(BinaryWriter bw)
		{
			var data = (byte[])this._data.Clone();

			using (var ms = new MemoryStream(data))
			using (var writer = new BinaryWriter(ms))
			{

				WriteBoolean(writer, this.DropShadowExists);
				WriteColor(writer, this.DropShadowColor);
				writer.Write(this.DropShadowDisperseU);
				writer.Write(this.DropShadowDisperseV);
				writer.Write(this.DropShadowSize);
				writer.Write(this.DropShadowBlur);

				writer.BaseStream.Position = 0x30;
				WriteBoolean(writer, this.FillExists);
				WriteColor(writer, this.FillColor);

				writer.BaseStream.Position = 0x40;
				WriteBoolean(writer, this.GradientExists);
				WriteColor(writer, this.GradientColor1);
				WriteColor(writer, this.GradientColor2);
				writer.Write(this.GradientLength);
				writer.Write(this.GradientDirectionX);
				writer.Write(this.GradientDirectionY);
				writer.Write(this.GradientOffsetU);
				writer.Write(this.GradientOffsetV);

				writer.BaseStream.Position = 0x60;
				WriteBoolean(writer, this.InnerGlowExists);
				WriteColor(writer, this.InnerGlowColor);
				writer.Write(this.InnerGlowEdge);
				writer.Write(this.InnerGlowSize);
				writer.Write(this.InnerGlowChoke);

				writer.BaseStream.Position = 0x80;
				WriteBoolean(writer, this.InnerShadowExists);
				WriteColor(writer, this.InnerShadowColor);
				writer.Write(this.InnerShadowDisperseU);
				writer.Write(this.InnerShadowDisperseV);
				writer.Write(this.InnerShadowSize);
				writer.Write(this.InnerShadowChoke);

				writer.BaseStream.Position = 0xA0;
				WriteBoolean(writer, this.StrokeExists);
				WriteColor(writer, this.StrokeColor);
				writer.Write(this.StrokeThickness);
				writer.Write(this.Unknown1);
				writer.Write(this.Unknown2);
				writer.Write(this.Unknown3);

				writer.BaseStream.Position = 0xC0;
				writer.Write(this.TextureName.BinHash());
				writer.Write(this.TextureUnknown);

			}

			bw.Write(data);
		}

		/// <summary>
		/// Returns the texture of the layer as a string value.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString() => String.IsNullOrEmpty(this.TextureName) ? "VinylLayer" : this.TextureName;
	}
}
