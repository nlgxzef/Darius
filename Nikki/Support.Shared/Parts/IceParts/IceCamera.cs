using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using System;
using System.ComponentModel;



namespace Nikki.Support.Shared.Parts.IceParts
{
	/// <summary>
	/// A camera of an ICE camera scene. The camera is kept as the raw bytes of the file;
	/// only a few of its values can be read and changed.
	/// </summary>
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public class IceCamera : SubPart
	{
		private byte[] _data = Array.Empty<byte>();

		/// <summary>
		/// Offset of the length of the camera, in seconds; -1 if the game has none.
		/// </summary>
		[Browsable(false)]
		public int LengthOffset { get; set; } = -1;

		/// <summary>
		/// Offset of the key count that chooses the list of the scene the camera goes into;
		/// -1 if the game has none.
		/// </summary>
		[Browsable(false)]
		public int ListSelectorOffset { get; set; } = -1;

		/// <summary>
		/// Raw bytes of the camera, as they are in the file (little-endian).
		/// </summary>
		[Browsable(false)]
		public byte[] Data
		{
			get => this._data;
			set => this._data = value ?? Array.Empty<byte>();
		}

		/// <summary>
		/// Size of the camera in bytes.
		/// </summary>
		[Category("Main")]
		public int Size => this._data.Length;

		/// <summary>
		/// Length of the camera in seconds. The picture-in-picture uses it as its play time.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		public float Length
		{
			get => this.HasLength ? BitConverter.ToSingle(this._data, this.LengthOffset) : 0f;
			set
			{
				if (!this.HasLength)
				{

					throw new InvalidOperationException("The length of this camera cannot be changed");

				}

				BitConverter.TryWriteBytes(new Span<byte>(this._data, this.LengthOffset, 4), value);
			}
		}

		/// <summary>
		/// True if the game puts the camera into the second list of the scene; false if into the first.
		/// </summary>
		[Category("Main")]
		public bool InSecondList => this.ListSelectorOffset >= 0 &&
			this.ListSelectorOffset + 2 <= this._data.Length &&
			BitConverter.ToUInt16(this._data, this.ListSelectorOffset) != 0;

		private bool HasLength => this.LengthOffset >= 0 && this.LengthOffset + 4 <= this._data.Length;

		/// <summary>
		/// Initializes new instance of <see cref="IceCamera"/>.
		/// </summary>
		public IceCamera() { }

		/// <summary>
		/// Initializes new instance of <see cref="IceCamera"/>.
		/// </summary>
		/// <param name="data">Raw bytes of the camera.</param>
		/// <param name="lengthOffset">Offset of the length of the camera; -1 if none.</param>
		/// <param name="listSelectorOffset">Offset of the key count that chooses the list; -1 if none.</param>
		public IceCamera(byte[] data, int lengthOffset, int listSelectorOffset)
		{
			this.Data = data;
			this.LengthOffset = lengthOffset;
			this.ListSelectorOffset = listSelectorOffset;
		}

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = (IceCamera)Activator.CreateInstance(this.GetType());
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Clones values of another <see cref="SubPart"/>.
		/// </summary>
		/// <param name="other"><see cref="SubPart"/> to clone.</param>
		public override void CloneValuesFrom(SubPart other)
		{
			if (other is IceCamera camera)
			{

				this.Data = (byte[])camera._data.Clone();
				this.LengthOffset = camera.LengthOffset;
				this.ListSelectorOffset = camera.ListSelectorOffset;

			}
		}

		/// <summary>
		/// Returns the length and size of the camera as a string value.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString() => this.HasLength
			? $"Camera ({this.Length:0.###} s, {this.Size} bytes)"
			: $"Camera ({this.Size} bytes)";
	}
}
