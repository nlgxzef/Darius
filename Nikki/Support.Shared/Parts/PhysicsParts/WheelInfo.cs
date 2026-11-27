using CoreExtensions.IO;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.Shared.Parts.PhysicsParts
{
	/// <summary>
	/// Wheel placement and size (WheelInfo, 0x30 bytes).
	/// </summary>
	public class WheelInfo : SubPart
	{
		/// <summary>
		/// Size of this part in the data.
		/// </summary>
		public const int SizeOf = 0x30;

		/// <summary>
		/// Wheel position X (forward).
		/// </summary>
		[AccessModifiable()]
		public float PositionX { get; set; }

		/// <summary>
		/// Wheel position Y (left).
		/// </summary>
		[AccessModifiable()]
		public float PositionY { get; set; }

		/// <summary>
		/// Wheel position Z (up).
		/// </summary>
		[AccessModifiable()]
		public float PositionZ { get; set; }

		/// <summary>
		/// Wheel radius.
		/// </summary>
		[AccessModifiable()]
		public float Radius { get; set; }

		/// <summary>
		/// Wheel width.
		/// </summary>
		[AccessModifiable()]
		public float Width { get; set; }

		/// <summary>
		/// Wheel number: 0 front left, 1 front right, 2 rear right, 3 rear left. Set by the wheel position. Read-only: shown, but not editable or scriptable.
		/// </summary>
		[ReadOnly(true)]
		public int WheelNumber { get; set; }

		/// <summary>
		/// Rendering offset on Y.
		/// </summary>
		[AccessModifiable()]
		public float YRenderOffset { get; set; }

		/// <summary>
		/// Rendering offset on Y with a wide body kit.
		/// </summary>
		[AccessModifiable()]
		public float WideBodyYRenderOffset { get; set; }

		/// <summary>
		/// Initializes new instance of <see cref="WheelInfo"/>.
		/// </summary>
		public WheelInfo() { }

		/// <summary>
		/// Clones values of another <see cref="SubPart"/>, including read-only ones.
		/// </summary>
		/// <param name="other"><see cref="SubPart"/> to clone.</param>
		public override void CloneValuesFrom(SubPart other)
		{
			base.CloneValuesFrom(other);

			if (other is WheelInfo part)
			{
				this.WheelNumber = part.WheelNumber;
			}
		}

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new WheelInfo();
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Reads data using <see cref="BinaryReader"/> provided.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public void Read(BinaryReader br)
		{
			this.PositionX = br.ReadSingle();
			this.PositionY = br.ReadSingle();
			this.PositionZ = br.ReadSingle();
			br.BaseStream.Position += 4;
			this.Radius = br.ReadSingle();
			this.Width = br.ReadSingle();
			this.WheelNumber = br.ReadInt32();
			this.YRenderOffset = br.ReadSingle();
			this.WideBodyYRenderOffset = br.ReadSingle();
			br.BaseStream.Position += 12;
		}

		/// <summary>
		/// Writes data using <see cref="BinaryWriter"/> provided.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Write(BinaryWriter bw)
		{
			bw.Write(this.PositionX);
			bw.Write(this.PositionY);
			bw.Write(this.PositionZ);
			bw.WriteBytes(0, 4);
			bw.Write(this.Radius);
			bw.Write(this.Width);
			bw.Write(this.WheelNumber);
			bw.Write(this.YRenderOffset);
			bw.Write(this.WideBodyYRenderOffset);
			bw.WriteBytes(0, 12);
		}
	}
}
