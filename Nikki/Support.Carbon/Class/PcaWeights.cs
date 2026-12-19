using CoreExtensions.Conversions;
using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Support.Carbon.Framework;
using Nikki.Support.Shared.Parts.PcaParts;
using Nikki.Support.Shared.Class;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;



namespace Nikki.Support.Carbon.Class
{
	/// <summary>
	/// Weights of a texture animated by principal components (ePcaWeights), chunk 0x30300300 (PCAWater0): frames of
	/// weights that the shader blends the texture's components by, such as the water of PCAWATER0. The game gives
	/// them to the texture of the same name.
	/// </summary>
	public class PcaWeights : Collectable
	{
		#region Constants

		internal const int HeaderSize = 0xB0;
		private const int NameSize = 0x20;
		private const int MaxChannels = 9;

		#endregion

		#region Fields

		private string _collection_name;

		// struct ePcaWeights as stored; the channels and counts are written from the fields
		private byte[] _header = new byte[HeaderSize];

		// bytes after the frames, kept as read
		private byte[] _trail = Array.Empty<byte>();

		#endregion

		#region Main Properties

		/// <summary>
		/// Manager to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public PcaWeightsManager Manager { get; set; }

		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override GameINT GameINT => GameINT.Carbon;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override string GameSTR => GameINT.Carbon.ToString();

		/// <summary>
		/// Name of the weights: the name of the texture the game gives them to.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Name of the weights: the name of the texture the game gives them to.")]
		public override string CollectionName
		{
			get => this._collection_name;
			set
			{
				this.Manager?.CheckName(value);
				this._collection_name = value;
			}
		}

		/// <summary>
		/// Hash of the name, which the game finds the texture by.
		/// </summary>
		[Category("Main")]
		[Description("Hash of the name, which the game finds the texture by.")]
		[TypeConverter(typeof(HexConverter))]
		public uint BinKey => this._collection_name.BinHash();

		#endregion

		#region Weights Properties

		/// <summary>
		/// Mean of the components.
		/// </summary>
		[Category("Weights")]
		[Description("Mean of the components.")]
		public ValueList Mean => RecordFields.Floats(this._header, 0x20, 4, ValueList.Vector);

		/// <summary>
		/// Number of weights in each frame.
		/// </summary>
		[AccessModifiable()]
		[Category("Weights")]
		[Description("Number of weights in each frame; new ones are 0.")]
		public ushort WeightsPerFrame
		{
			get => BitConverter.ToUInt16(this._header, 0x32);
			set
			{
				BitConverter.GetBytes(value).CopyTo(this._header, 0x32);
				foreach (var frame in this.Frames) frame.Count = value;
			}
		}

		/// <summary>
		/// Channels: which weights of a frame each shader parameter takes.
		/// </summary>
		[Category("Weights")]
		[Description("Channels: which weights of a frame each shader parameter takes.")]
		[TypeConverter(typeof(ExpandableListConverter<PcaChannel>))]
		public List<PcaChannel> Channels { get; } = new List<PcaChannel>();

		/// <summary>
		/// Number of channels, up to 9.
		/// </summary>
		[AccessModifiable()]
		[Category("Weights")]
		[Description("Number of channels, up to 9.")]
		public int NumberOfChannels
		{
			get => this.Channels.Count;
			set
			{
				if (value < 0 || value > MaxChannels) throw new ArgumentOutOfRangeException(nameof(value), $"Weights can have 0 to {MaxChannels} channels");
				this.Channels.Resize(value);
			}
		}

		/// <summary>
		/// Frames of the animation, each with a weight for each component.
		/// </summary>
		[Category("Frames")]
		[Description("Frames of the animation, each with a weight for each component.")]
		[TypeConverter(typeof(ExpandableListConverter<PcaFrame>))]
		public List<PcaFrame> Frames { get; } = new List<PcaFrame>();

		/// <summary>
		/// Number of frames; new ones have every weight 0.
		/// </summary>
		[AccessModifiable()]
		[Category("Frames")]
		[Description("Number of frames; new ones have every weight 0.")]
		public int NumberOfFrames
		{
			get => this.Frames.Count;
			set
			{
				if (value < 0 || value > UInt16.MaxValue) throw new ArgumentOutOfRangeException(nameof(value), $"Weights can have 0 to {UInt16.MaxValue} frames");
				this.Frames.Resize(value);
				foreach (var frame in this.Frames) frame.Count = this.WeightsPerFrame;
			}
		}

		#endregion

		#region Main

		/// <summary>
		/// Initializes new instance of <see cref="PcaWeights"/>.
		/// </summary>
		public PcaWeights() { }

		/// <summary>
		/// Initializes new instance of <see cref="PcaWeights"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="PcaWeightsManager"/> to which this instance belongs to.</param>
		public PcaWeights(string CName, PcaWeightsManager manager)
		{
			this.Manager = manager;
			this.CollectionName = CName;
		}

		#endregion

		#region Methods

		// a name without the checks of CollectionName, for one read from a file
		internal void SetName(string name) => this._collection_name = name;

		/// <summary>
		/// Reads the weights from the data of a chunk, past its padding.
		/// </summary>
		/// <returns>False if the data is not weights as the game reads them; the weights are not changed then.</returns>
		internal bool Read(byte[] data)
		{
			if (data.Length < HeaderSize) return false;

			var frames = BitConverter.ToUInt16(data, 0x30);
			var weights = BitConverter.ToUInt16(data, 0x32);
			var offset = BitConverter.ToUInt16(data, 0x34);
			var channels = BitConverter.ToUInt16(data, 0x36);
			var end = offset + frames * weights * 4;
			if (offset != HeaderSize || channels > MaxChannels || end > data.Length) return false;

			var name = System.Text.Encoding.ASCII.GetString(data, 0, NameSize);
			var zero = name.IndexOf('\0');
			if (zero <= 0) return false;

			this._collection_name = name[..zero];
			this._header = data[..HeaderSize];
			this._trail = data[end..];

			this.Channels.Clear();
			for (int i = 0; i < channels; ++i)
			{
				var at = 0x38 + i * 0x0C;
				this.Channels.Add(new PcaChannel()
				{
					Type = data[at],
					NumWeights = data[at + 1],
					VectorBufferOffset = BitConverter.ToUInt16(data, at + 2),
					WeightOffset = BitConverter.ToUInt16(data, at + 4),
					Padding = BitConverter.ToUInt16(data, at + 6),
					ParamHandle = BitConverter.ToUInt32(data, at + 8),
				});
			}

			this.Frames.Clear();
			for (int i = 0; i < frames; ++i)
			{
				var frame = new PcaFrame() { Count = weights };
				for (int k = 0; k < weights; ++k) frame.Values[k] = BitConverter.ToSingle(data, offset + (i * weights + k) * 4);
				this.Frames.Add(frame);
			}

			return true;
		}

		// struct ePcaWeights as the fields make it, then the frames and the bytes after them
		private byte[] MakeData()
		{
			var header = (byte[])this._header.Clone();
			var name = new byte[NameSize];
			System.Text.Encoding.ASCII.GetBytes(this._collection_name, 0, Math.Min(this._collection_name.Length, NameSize - 1), name, 0);

			// the name was 0x20 bytes before, with whatever followed its end: only its own bytes change
			var old = Array.IndexOf(header, (byte)0, 0, NameSize);
			if (old < 0 || System.Text.Encoding.ASCII.GetString(header, 0, old) != this._collection_name) name.CopyTo(header, 0);

			var weights = this.WeightsPerFrame;
			BitConverter.GetBytes((ushort)this.Frames.Count).CopyTo(header, 0x30);
			BitConverter.GetBytes((ushort)HeaderSize).CopyTo(header, 0x34);
			BitConverter.GetBytes((ushort)this.Channels.Count).CopyTo(header, 0x36);

			for (int i = 0; i < MaxChannels; ++i)
			{
				var at = 0x38 + i * 0x0C;
				if (i >= this.Channels.Count) { Array.Clear(header, at, 0x0C); continue; }

				var channel = this.Channels[i];
				header[at] = channel.Type;
				header[at + 1] = channel.NumWeights;
				BitConverter.GetBytes(channel.VectorBufferOffset).CopyTo(header, at + 2);
				BitConverter.GetBytes(channel.WeightOffset).CopyTo(header, at + 4);
				BitConverter.GetBytes(channel.Padding).CopyTo(header, at + 6);
				BitConverter.GetBytes(channel.ParamHandle).CopyTo(header, at + 8);
			}

			using var ms = new MemoryStream();
			using var bw = new BinaryWriter(ms);
			bw.Write(header);

			foreach (var frame in this.Frames)
			{
				for (int k = 0; k < weights; ++k) bw.Write(k < frame.Count ? frame.Values[k] : 0.0f);
			}

			bw.Write(this._trail);
			return ms.ToArray();
		}

		/// <summary>
		/// Writes the weights as a chunk 0x30300300, with their data at the next multiple of 16 bytes of the file, where
		/// the game reads it.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Assemble(BinaryWriter bw)
		{
			var data = this.MakeData();
			var position = bw.BaseStream.Position;
			var pad = (int)(((position + 8 + 15) & ~15L) - (position + 8));

			bw.WriteEnum(BinBlockID.PCAWater0);
			bw.Write(pad + data.Length);
			for (int i = 0; i < pad; ++i) bw.Write((byte)0x11);
			bw.Write(data);
		}

		/// <summary>
		/// Casts all attributes from this object to another one.
		/// </summary>
		/// <param name="CName">CollectionName of the new created object.</param>
		/// <returns>Memory casted copy of the object.</returns>
		public override Collectable MemoryCast(string CName)
		{
			var result = new PcaWeights()
			{
				Manager = this.Manager,
				_collection_name = CName,
				_header = (byte[])this._header.Clone(),
				_trail = (byte[])this._trail.Clone(),
			};

			foreach (var channel in this.Channels) result.Channels.Add((PcaChannel)channel.PlainCopy());
			foreach (var frame in this.Frames) result.Frames.Add((PcaFrame)frame.PlainCopy());
			return result;
		}

		/// <summary>
		/// Returns CollectionName, number of frames and weights of this <see cref="PcaWeights"/> as a string value.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString() => $"Collection Name: {this.CollectionName} | Game: {this.GameSTR} | {this.Frames.Count} frames of {this.WeightsPerFrame} weights";

		#endregion

		#region Serialization

		/// <summary>
		/// Serializes instance into a byte array and stores it in the file provided.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Serialize(BinaryWriter bw)
		{
			var data = this.MakeData();
			byte[] array;

			using (var ms = new MemoryStream())
			using (var writer = new BinaryWriter(ms))
			{
				writer.WriteNullTermUTF8(this._collection_name);
				writer.Write(data.Length);
				writer.Write(data);
				array = ms.ToArray();
			}

			array = Interop.Compress(array, LZCompressionType.RAWW);

			var header = new SerializationHeader(array.Length, this.GameINT, this.Manager?.Name);
			header.Write(bw);
			bw.Write(array.Length);
			bw.Write(array);
		}

		/// <summary>
		/// Deserializes byte array into an instance by loading data from the file provided.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public void Deserialize(BinaryReader br)
		{
			int size = br.ReadInt32();
			var array = Interop.Decompress(br.ReadBytes(size));

			using var ms = new MemoryStream(array);
			using var reader = new BinaryReader(ms);

			var name = reader.ReadNullTermUTF8();
			var data = reader.ReadBytes(reader.ReadInt32());
			if (!this.Read(data)) throw new InvalidDataException("The weights are not as the game reads them");
			this._collection_name = name;
		}

		#endregion
	}
}
