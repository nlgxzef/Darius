using Nikki.Reflection.Abstract;
using Nikki.Utils;
using System;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.Shared.Parts.AnimParts
{
	/// <summary>
	/// A fixed-size record of the animation candidate data (SCENE_MAPPING_DATA).
	/// </summary>
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public abstract class AnimRecord : SubPart
	{
		/// <summary>
		/// Size of the record in the data.
		/// </summary>
		[Browsable(false)]
		public abstract int Size { get; }

		/// <summary>
		/// Reads the record.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public abstract void Read(BinaryReader br);

		/// <summary>
		/// Writes the record.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public abstract void Write(BinaryWriter bw);

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = (AnimRecord)Activator.CreateInstance(this.GetType());
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Reads a scene hash as a name.
		/// </summary>
		protected static string ReadScene(BinaryReader br) => br.ReadUInt32().BinString(LookupReturn.EMPTY);

		/// <summary>
		/// Writes a scene name as its hash.
		/// </summary>
		protected static void WriteScene(BinaryWriter bw, string name) => bw.Write(name.BinHash());
	}
}
