using Nikki.Reflection.Attributes;
using System;
using System.ComponentModel;
using System.Text;



namespace Nikki.Support.Underground2.Parts.IceParts
{
	/// <summary>
	/// A camera (DragCameraTrack) of an NFS Underground 2 ICE camera scene: a 32-byte header and
	/// 136 bytes for each of its keys. The camera is kept as the raw bytes of the file.
	/// </summary>
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public class IceCamera : Shared.Parts.IceParts.IceCamera
	{
		/// <summary>
		/// Size of the camera header.
		/// </summary>
		public const int HeaderSize = 0x20;

		/// <summary>
		/// Size of a key of the camera.
		/// </summary>
		public const int KeySize = 0x88;

		/// <summary>
		/// Offset of the key count.
		/// </summary>
		public const int KeyCountOffset = 0x10;

		/// <summary>
		/// Offset of the name of the camera.
		/// </summary>
		public const int NameOffset = 0x12;

		/// <summary>
		/// Size of the name of the camera, with its null terminator.
		/// </summary>
		public const int NameSize = 14;

		/// <summary>
		/// Number of keys of the camera.
		/// </summary>
		[Category("Main")]
		public int NumberOfKeys => this.Data.Length > KeyCountOffset ? (sbyte)this.Data[KeyCountOffset] : 0;

		/// <summary>
		/// Name of the camera (such as "Track 0").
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
		public IceCamera(byte[] data) : base(data, 0x0C, -1) { }

		/// <summary>
		/// Returns the size of the camera that starts at the offset provided (32 + 136 bytes
		/// for each key), or -1 if it does not fit in the data.
		/// </summary>
		/// <param name="data">Scene data.</param>
		/// <param name="offset">Offset of the camera in the data.</param>
		/// <returns>Size of the camera in bytes.</returns>
		public static int GetSize(byte[] data, int offset)
		{
			if (offset + HeaderSize > data.Length) return -1;
			var keys = (sbyte)data[offset + KeyCountOffset];
			return keys < 0 ? -1 : HeaderSize + KeySize * keys;
		}

		/// <summary>
		/// Returns the name, length and number of keys of the camera as a string value.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString() => $"{this.TrackName} ({this.Length:0.###}, {this.NumberOfKeys} keys)";
	}
}
