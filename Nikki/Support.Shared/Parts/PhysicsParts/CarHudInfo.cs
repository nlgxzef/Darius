using CoreExtensions.IO;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.Shared.Parts.PhysicsParts
{
	/// <summary>
	/// Tachometer layout (CarHudInfo, 0x50 bytes). Read by Tachometer::Update and CalcAngleForRPM.
	/// </summary>
	public class CarHudInfo : SubPart
	{
		/// <summary>
		/// Size of this part in the data.
		/// </summary>
		public const int SizeOf = 0x50;

		/// <summary>
		/// Tachometer style, 0 or 1.
		/// </summary>
		[AccessModifiable()]
		public int Style { get; set; }

		/// <summary>
		/// Needle start angle.
		/// </summary>
		[AccessModifiable()]
		public float NeedleStartAngle { get; set; }

		/// <summary>
		/// Needle end angle.
		/// </summary>
		[AccessModifiable()]
		public float NeedleEndAngle { get; set; }

		/// <summary>
		/// Alternative needle start angle.
		/// </summary>
		[AccessModifiable()]
		public float NeedleStartAngleAlt { get; set; }

		/// <summary>
		/// Alternative needle end angle.
		/// </summary>
		[AccessModifiable()]
		public float NeedleEndAngleAlt { get; set; }

		/// <summary>
		/// Unknown, 0 in retail data.
		/// </summary>
		[AccessModifiable()]
		public float Unknown14 { get; set; }

		/// <summary>
		/// Unknown, 7000 or 8000 in retail data (likely the top RPM of the gauge).
		/// </summary>
		[AccessModifiable()]
		public float Unknown18 { get; set; }

		/// <summary>
		/// Unknown short at 0x1C.
		/// </summary>
		[AccessModifiable()]
		public short Unknown1C1 { get; set; }

		/// <summary>
		/// Unknown short at 0x1E.
		/// </summary>
		[AccessModifiable()]
		public short Unknown1C2 { get; set; }

		/// <summary>
		/// Unknown float 1 of 8 at 0x20.
		/// </summary>
		[AccessModifiable()]
		public float Unknown20_1 { get; set; }

		/// <summary>
		/// Unknown float 2 of 8 at 0x20.
		/// </summary>
		[AccessModifiable()]
		public float Unknown20_2 { get; set; }

		/// <summary>
		/// Unknown float 3 of 8 at 0x20.
		/// </summary>
		[AccessModifiable()]
		public float Unknown20_3 { get; set; }

		/// <summary>
		/// Unknown float 4 of 8 at 0x20.
		/// </summary>
		[AccessModifiable()]
		public float Unknown20_4 { get; set; }

		/// <summary>
		/// Unknown float 5 of 8 at 0x20.
		/// </summary>
		[AccessModifiable()]
		public float Unknown20_5 { get; set; }

		/// <summary>
		/// Unknown float 6 of 8 at 0x20.
		/// </summary>
		[AccessModifiable()]
		public float Unknown20_6 { get; set; }

		/// <summary>
		/// Unknown float 7 of 8 at 0x20.
		/// </summary>
		[AccessModifiable()]
		public float Unknown20_7 { get; set; }

		/// <summary>
		/// Unknown float 8 of 8 at 0x20.
		/// </summary>
		[AccessModifiable()]
		public float Unknown20_8 { get; set; }

		/// <summary>
		/// Unknown short 1 of 6 at 0x40.
		/// </summary>
		[AccessModifiable()]
		public short Unknown40_1 { get; set; }

		/// <summary>
		/// Unknown short 2 of 6 at 0x40.
		/// </summary>
		[AccessModifiable()]
		public short Unknown40_2 { get; set; }

		/// <summary>
		/// Unknown short 3 of 6 at 0x40.
		/// </summary>
		[AccessModifiable()]
		public short Unknown40_3 { get; set; }

		/// <summary>
		/// Unknown short 4 of 6 at 0x40.
		/// </summary>
		[AccessModifiable()]
		public short Unknown40_4 { get; set; }

		/// <summary>
		/// Unknown short 5 of 6 at 0x40.
		/// </summary>
		[AccessModifiable()]
		public short Unknown40_5 { get; set; }

		/// <summary>
		/// Unknown short 6 of 6 at 0x40.
		/// </summary>
		[AccessModifiable()]
		public short Unknown40_6 { get; set; }

		/// <summary>
		/// Initializes new instance of <see cref="CarHudInfo"/>.
		/// </summary>
		public CarHudInfo() { }

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new CarHudInfo();
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Reads data using <see cref="BinaryReader"/> provided.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public void Read(BinaryReader br)
		{
			this.Style = br.ReadInt32();
			this.NeedleStartAngle = br.ReadSingle();
			this.NeedleEndAngle = br.ReadSingle();
			this.NeedleStartAngleAlt = br.ReadSingle();
			this.NeedleEndAngleAlt = br.ReadSingle();
			this.Unknown14 = br.ReadSingle();
			this.Unknown18 = br.ReadSingle();
			this.Unknown1C1 = br.ReadInt16();
			this.Unknown1C2 = br.ReadInt16();
			this.Unknown20_1 = br.ReadSingle();
			this.Unknown20_2 = br.ReadSingle();
			this.Unknown20_3 = br.ReadSingle();
			this.Unknown20_4 = br.ReadSingle();
			this.Unknown20_5 = br.ReadSingle();
			this.Unknown20_6 = br.ReadSingle();
			this.Unknown20_7 = br.ReadSingle();
			this.Unknown20_8 = br.ReadSingle();
			this.Unknown40_1 = br.ReadInt16();
			this.Unknown40_2 = br.ReadInt16();
			this.Unknown40_3 = br.ReadInt16();
			this.Unknown40_4 = br.ReadInt16();
			this.Unknown40_5 = br.ReadInt16();
			this.Unknown40_6 = br.ReadInt16();
			br.BaseStream.Position += 4;
		}

		/// <summary>
		/// Writes data using <see cref="BinaryWriter"/> provided.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Write(BinaryWriter bw)
		{
			bw.Write(this.Style);
			bw.Write(this.NeedleStartAngle);
			bw.Write(this.NeedleEndAngle);
			bw.Write(this.NeedleStartAngleAlt);
			bw.Write(this.NeedleEndAngleAlt);
			bw.Write(this.Unknown14);
			bw.Write(this.Unknown18);
			bw.Write(this.Unknown1C1);
			bw.Write(this.Unknown1C2);
			bw.Write(this.Unknown20_1);
			bw.Write(this.Unknown20_2);
			bw.Write(this.Unknown20_3);
			bw.Write(this.Unknown20_4);
			bw.Write(this.Unknown20_5);
			bw.Write(this.Unknown20_6);
			bw.Write(this.Unknown20_7);
			bw.Write(this.Unknown20_8);
			bw.Write(this.Unknown40_1);
			bw.Write(this.Unknown40_2);
			bw.Write(this.Unknown40_3);
			bw.Write(this.Unknown40_4);
			bw.Write(this.Unknown40_5);
			bw.Write(this.Unknown40_6);
			bw.WriteBytes(0, 4);
		}
	}
}
