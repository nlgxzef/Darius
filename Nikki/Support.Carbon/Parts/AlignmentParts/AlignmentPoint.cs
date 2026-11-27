using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using System.IO;



namespace Nikki.Support.Carbon.Parts.AlignmentParts
{
	/// <summary>
	/// A single vinyl alignment reference point of a car (bVector2 in VinylSystem::CarAlignmentDB::m_Points).
	/// </summary>
	public class AlignmentPoint : SubPart
	{
		/// <summary>
		/// Horizontal coordinate of the point.
		/// </summary>
		[AccessModifiable()]
		public float X { get; set; }

		/// <summary>
		/// Vertical coordinate of the point.
		/// </summary>
		[AccessModifiable()]
		public float Y { get; set; }

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new AlignmentPoint();
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Reads data using <see cref="BinaryReader"/> provided.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public void Read(BinaryReader br)
		{
			this.X = br.ReadSingle();
			this.Y = br.ReadSingle();
		}

		/// <summary>
		/// Writes data using <see cref="BinaryWriter"/> provided.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Write(BinaryWriter bw)
		{
			bw.Write(this.X);
			bw.Write(this.Y);
		}

		/// <summary>
		/// Returns formatted string of this point.
		/// </summary>
		public override string ToString() => $"{this.X}, {this.Y}";
	}
}
