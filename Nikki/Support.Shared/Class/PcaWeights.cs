using CoreExtensions.Conversions;
using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Support.Shared.Parts.PcaParts;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.Shared.Class
{
	/// <summary>
	/// What <see cref="PcaWeights"/> need of their manager.
	/// </summary>
	public interface IPcaWeightsManager
	{
		/// <summary>
		/// Game of the manager.
		/// </summary>
		GameINT GameINT { get; }

		/// <summary>
		/// Name of the manager.
		/// </summary>
		string Name { get; }

		/// <summary>
		/// Throws if weights cannot be named so.
		/// </summary>
		void CheckName(string cname, PcaWeights weights);
	}

	/// <summary>
	/// Weights of a texture animated by principal components (ePcaWeights) in chunk 0xB0300300 (PCAWeights, BCHUNK_PCA_TEXTURE_WEIGHTS)
	/// of ProStreet and Undercover: frames of weights that the shader blends the texture's components by, with a mean
	/// for each channel of each frame. The game gives them to the texture whose key is the hash in their name.
	/// </summary>
	public abstract class PcaWeights : Collectable
	{
		#region Constants

		/// <summary>
		/// Chunk of the header (struct ePcaWeights).
		/// </summary>
		internal const uint HeaderID = 0x30300301;

		/// <summary>
		/// Chunk of the means.
		/// </summary>
		internal const uint MeansID = 0x30300302;

		/// <summary>
		/// Chunk of the frames.
		/// </summary>
		internal const uint FramesID = 0x30300303;

		internal const int HeaderSize = 0x80;
		private const int MaxChannels = 9;

		#endregion

		#region Fields

		private string _collection_name;

		// struct ePcaWeights as stored, with the pointers the game sets when it loads it
		private byte[] _header = new byte[HeaderSize];

		#endregion

		#region Main Properties

		/// <summary>
		/// Manager to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public IPcaWeightsManager Manager { get; set; }

		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override GameINT GameINT => this.Manager?.GameINT ?? GameINT.None;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override string GameSTR => this.GameINT.ToString();

		/// <summary>
		/// Name of the weights: the name of the texture the game gives them to, or the hexadecimal key of it (0x93552AA6).
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Name of the weights: the name of the texture the game gives them to, or the hexadecimal key of it (0x93552AA6).")]
		public override string CollectionName
		{
			get => this._collection_name;
			set
			{
				this.Manager?.CheckName(value, this);
				this._collection_name = value;
				BitConverter.GetBytes(RecordFields.StringToHash(value)).CopyTo(this._header, 0x00);
			}
		}

		/// <summary>
		/// Key of the texture the game gives the weights to.
		/// </summary>
		[Category("Main")]
		[Description("Key of the texture the game gives the weights to.")]
		[TypeConverter(typeof(HexConverter))]
		public uint Key => BitConverter.ToUInt32(this._header, 0x00);

		#endregion

		#region Weights Properties

		/// <summary>
		/// Number of weights in each frame.
		/// </summary>
		[AccessModifiable()]
		[Category("Weights")]
		[Description("Number of weights in each frame; new ones are 0.")]
		public ushort WeightsPerFrame
		{
			get => BitConverter.ToUInt16(this._header, 0x06);
			set
			{
				BitConverter.GetBytes(value).CopyTo(this._header, 0x06);
				foreach (var frame in this.Frames) frame.Count = value;
			}
		}

		/// <summary>
		/// Number of samples; 0 in the games' files.
		/// </summary>
		[AccessModifiable()]
		[Category("Weights")]
		[Description("Number of samples; 0 in the games' files.")]
		public ushort NumSamples
		{
			get => BitConverter.ToUInt16(this._header, 0x08);
			set => BitConverter.GetBytes(value).CopyTo(this._header, 0x08);
		}

		/// <summary>
		/// Channels: which weights of a frame each shader parameter takes.
		/// </summary>
		[Category("Weights")]
		[Description("Channels: which weights of a frame each shader parameter takes.")]
		[TypeConverter(typeof(ExpandableListConverter<PcaChannel>))]
		public List<PcaChannel> Channels { get; } = new List<PcaChannel>();

		/// <summary>
		/// Number of channels, up to 9; each frame has a mean for each of them.
		/// </summary>
		[AccessModifiable()]
		[Category("Weights")]
		[Description("Number of channels, up to 9; each frame has a mean for each of them.")]
		public int NumberOfChannels
		{
			get => this.Channels.Count;
			set
			{
				if (value < 0 || value > MaxChannels) throw new ArgumentOutOfRangeException(nameof(value), $"Weights can have 0 to {MaxChannels} channels");
				this.Channels.Resize(value);
				foreach (var means in this.Means) means.Count = value;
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
		/// Means of each frame, one for each channel.
		/// </summary>
		[Category("Frames")]
		[Description("Means of each frame, one for each channel.")]
		[TypeConverter(typeof(ExpandableListConverter<PcaFrame>))]
		public List<PcaFrame> Means { get; } = new List<PcaFrame>();

		/// <summary>
		/// Number of frames; new ones have every weight and mean 0.
		/// </summary>
		[AccessModifiable()]
		[Category("Frames")]
		[Description("Number of frames; new ones have every weight and mean 0.")]
		public int NumberOfFrames
		{
			get => this.Frames.Count;
			set
			{
				if (value < 0 || value > UInt16.MaxValue) throw new ArgumentOutOfRangeException(nameof(value), $"Weights can have 0 to {UInt16.MaxValue} frames");
				this.Frames.Resize(value);
				this.Means.Resize(value);
				foreach (var frame in this.Frames) frame.Count = this.WeightsPerFrame;
				foreach (var means in this.Means) means.Count = this.Channels.Count;
			}
		}

		#endregion

		#region Methods

		/// <summary>
		/// Makes new weights for their manager.
		/// </summary>
		protected void MakeNew(string CName, IPcaWeightsManager manager)
		{
			this.Manager = manager;
			this.CollectionName = CName;
		}

		// a name without the checks of CollectionName, for one read from a file
		internal void SetName(string name) => this._collection_name = name;

		// The data of a chunk past its padding: the game reads it at the next multiple of 16 bytes of the file
		private static int DataStart(long chunk, int length)
		{
			var start = (int)(((chunk + 8 + 15) & ~15L) - (chunk + 8));
			return start <= length ? start : length;
		}

		/// <summary>
		/// Reads the weights of a chunk 0xB0300300.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> at the data of the chunk.</param>
		/// <param name="size">Size of the chunk.</param>
		/// <returns>False if the chunk is not weights as the game reads them; the weights are not changed then.</returns>
		internal bool Read(BinaryReader br, int size)
		{
			var end = br.BaseStream.Position + size;
			byte[] header = null, means = null, frames = null;

			while (br.BaseStream.Position + 8 <= end)
			{

				var position = br.BaseStream.Position;
				var id = br.ReadUInt32();
				var length = br.ReadInt32();
				if (length < 0 || br.BaseStream.Position + length > end) return false;

				var data = br.ReadBytes(length);
				data = data[DataStart(position, length)..];

				if (id == HeaderID && header is null) header = data;
				else if (id == MeansID && means is null) means = data;
				else if (id == FramesID && frames is null) frames = data;
				else return false;

			}

			if (br.BaseStream.Position != end || header is null || means is null || frames is null || header.Length != HeaderSize) return false;

			var count = BitConverter.ToUInt16(header, 0x04);
			var weights = BitConverter.ToUInt16(header, 0x06);
			var channels = BitConverter.ToUInt16(header, 0x0A);
			if (channels > MaxChannels || means.Length != count * channels * 4 || frames.Length != count * weights * 4) return false;

			this._header = header;
			this.Channels.Clear();
			for (int i = 0; i < channels; ++i)
			{
				var at = 0x0C + i * 0x0C;
				this.Channels.Add(new PcaChannel()
				{
					Type = header[at],
					NumWeights = header[at + 1],
					VectorBufferOffset = BitConverter.ToUInt16(header, at + 2),
					WeightOffset = BitConverter.ToUInt16(header, at + 4),
					Padding = BitConverter.ToUInt16(header, at + 6),
					ParamHandle = BitConverter.ToUInt32(header, at + 8),
				});
			}

			this.Frames.Clear();
			this.Means.Clear();
			for (int i = 0; i < count; ++i)
			{
				var frame = new PcaFrame() { Count = weights };
				for (int k = 0; k < weights; ++k) frame.Values[k] = BitConverter.ToSingle(frames, (i * weights + k) * 4);
				this.Frames.Add(frame);

				var mean = new PcaFrame() { Count = channels };
				for (int k = 0; k < channels; ++k) mean.Values[k] = BitConverter.ToSingle(means, (i * channels + k) * 4);
				this.Means.Add(mean);
			}

			return true;
		}

		// struct ePcaWeights as the fields make it
		private byte[] MakeHeader()
		{
			var header = (byte[])this._header.Clone();
			BitConverter.GetBytes((ushort)this.Frames.Count).CopyTo(header, 0x04);
			BitConverter.GetBytes((ushort)this.Channels.Count).CopyTo(header, 0x0A);

			for (int i = 0; i < MaxChannels; ++i)
			{
				var at = 0x0C + i * 0x0C;
				if (i >= this.Channels.Count) { Array.Clear(header, at, 0x0C); continue; }

				var channel = this.Channels[i];
				header[at] = channel.Type;
				header[at + 1] = channel.NumWeights;
				BitConverter.GetBytes(channel.VectorBufferOffset).CopyTo(header, at + 2);
				BitConverter.GetBytes(channel.WeightOffset).CopyTo(header, at + 4);
				BitConverter.GetBytes(channel.Padding).CopyTo(header, at + 6);
				BitConverter.GetBytes(channel.ParamHandle).CopyTo(header, at + 8);
			}

			return header;
		}

		private byte[] MakeFloats(List<PcaFrame> frames, int count)
		{
			using var ms = new MemoryStream();
			using var bw = new BinaryWriter(ms);

			for (int i = 0; i < this.Frames.Count; ++i)
			{
				var frame = i < frames.Count ? frames[i] : null;
				for (int k = 0; k < count; ++k) bw.Write(frame != null && k < frame.Count ? frame.Values[k] : 0.0f);
			}

			return ms.ToArray();
		}

		// Writes a chunk whose data the game reads at the next multiple of 16 bytes of the file, padded with 0x11
		private static void WritePadded(BinaryWriter bw, uint id, byte[] data)
		{
			var position = bw.BaseStream.Position;
			var pad = (int)(((position + 8 + 15) & ~15L) - (position + 8));
			bw.Write(id);
			bw.Write(pad + data.Length);
			for (int i = 0; i < pad; ++i) bw.Write((byte)0x11);
			bw.Write(data);
		}

		/// <summary>
		/// Writes the weights as a chunk 0xB0300300.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Assemble(BinaryWriter bw)
		{
			var start = bw.BaseStream.Position;
			bw.WriteEnum(BinBlockID.PCAWeights);
			bw.Write(0);
			WritePadded(bw, HeaderID, this.MakeHeader());
			WritePadded(bw, MeansID, this.MakeFloats(this.Means, this.Channels.Count));
			WritePadded(bw, FramesID, this.MakeFloats(this.Frames, this.WeightsPerFrame));

			var end = bw.BaseStream.Position;
			bw.BaseStream.Position = start + 4;
			bw.Write((int)(end - start - 8));
			bw.BaseStream.Position = end;
		}

		/// <summary>
		/// Casts all attributes from this object to another one.
		/// </summary>
		/// <param name="CName">CollectionName of the new created object.</param>
		/// <returns>Memory casted copy of the object.</returns>
		public override Collectable MemoryCast(string CName)
		{
			var result = (PcaWeights)Activator.CreateInstance(this.GetType());
			result.Manager = this.Manager;
			result._collection_name = CName;
			result._header = (byte[])this._header.Clone();
			BitConverter.GetBytes(RecordFields.StringToHash(CName)).CopyTo(result._header, 0x00);

			foreach (var channel in this.Channels) result.Channels.Add((PcaChannel)channel.PlainCopy());
			foreach (var frame in this.Frames) result.Frames.Add((PcaFrame)frame.PlainCopy());
			foreach (var means in this.Means) result.Means.Add((PcaFrame)means.PlainCopy());
			return result;
		}

		/// <summary>
		/// Returns CollectionName, number of frames and weights of these <see cref="PcaWeights"/> as a string value.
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
			byte[] array;
			using (var ms = new MemoryStream())
			using (var writer = new BinaryWriter(ms))
			{
				writer.WriteNullTermUTF8(this._collection_name);
				var chunk = new MemoryStream();
				using (var cw = new BinaryWriter(chunk)) this.Assemble(cw);
				var data = chunk.ToArray();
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

			// the chunk was written from the start of a stream, so its padding is as at the start of a file
			using var chunk = new BinaryReader(new MemoryStream(data));
			chunk.BaseStream.Position = 4;
			var length = chunk.ReadInt32();
			if (!this.Read(chunk, length)) throw new InvalidDataException("The weights are not as the game reads them");
			this._collection_name = name;
		}

		#endregion
	}
}
