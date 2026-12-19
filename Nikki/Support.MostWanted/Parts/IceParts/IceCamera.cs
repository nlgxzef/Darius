using Nikki.Reflection.Attributes;
using System;
using System.ComponentModel;
using System.Text;



namespace Nikki.Support.MostWanted.Parts.IceParts
{
	/// <summary>
	/// A camera (ICETrack) of an NFS Most Wanted ICE camera scene: a 40-byte header and
	/// 132 bytes for each of its keys (ICEData). The camera is kept as the raw bytes of the file.
	/// </summary>
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public class IceCamera : Shared.Parts.IceParts.IceCamera
	{
		/// <summary>
		/// Size of the camera header.
		/// </summary>
		public const int HeaderSize = 0x28;

		/// <summary>
		/// Size of a key of the camera.
		/// </summary>
		public const int KeySize = 0x84;

		/// <summary>
		/// Offset of the key count.
		/// </summary>
		public const int KeyCountOffset = 0x14;

		/// <summary>
		/// Offset of the name of the camera.
		/// </summary>
		public const int NameOffset = 0x17;

		/// <summary>
		/// Size of the name of the camera, with its null terminator.
		/// </summary>
		public const int NameSize = 14;

		/// <summary>
		/// Number of keys of the camera.
		/// </summary>
		[Category("Main")]
		public int NumberOfKeys => this.Data.Length >= KeyCountOffset + 2 ? BitConverter.ToInt16(this.Data, KeyCountOffset) : 0;

		/// <summary>
		/// Name of the camera. The game picks a Generic camera by the name of its scene and the name of the camera.
		/// </summary>
		[Category("Main")]
		public string TrackName
		{
			get
			{
				if (this.Data.Length < NameOffset + NameSize) return String.Empty;
				var end = Array.IndexOf(this.Data, (byte)0, NameOffset, NameSize);
				if (end < 0) end = NameOffset + NameSize;
				return Encoding.ASCII.GetString(this.Data, NameOffset, end - NameOffset);
			}
		}

		/// <summary>
		/// Initializes new instance of <see cref="IceCamera"/>.
		/// </summary>
		public IceCamera() { }

		/// <summary>
		/// Initializes new instance of <see cref="IceCamera"/>.
		/// </summary>
		/// <param name="data">Raw bytes of the camera.</param>
		public IceCamera(byte[] data) : base(data, 0x10, -1) { }

		/// <summary>
		/// Returns the size of the camera that starts at the offset provided (40 + 132 bytes
		/// for each key), or -1 if it does not fit in the data.
		/// </summary>
		/// <param name="data">Scene data.</param>
		/// <param name="offset">Offset of the camera in the data.</param>
		/// <returns>Size of the camera in bytes.</returns>
		public static int GetSize(byte[] data, int offset)
		{
			if (offset + HeaderSize > data.Length) return -1;
			var keys = BitConverter.ToInt16(data, offset + KeyCountOffset);
			return keys < 0 ? -1 : HeaderSize + KeySize * keys;
		}

		/// <summary>
		/// Returns the name, length and number of keys of the camera as a string value.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString() => $"{this.TrackName} ({this.Length:0.###}, {this.NumberOfKeys} keys)";
	}
}
