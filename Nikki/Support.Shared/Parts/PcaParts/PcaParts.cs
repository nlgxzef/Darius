using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Utils;
using System;
using System.ComponentModel;



namespace Nikki.Support.Shared.Parts.PcaParts
{
	/// <summary>
	/// A channel of PCA weights (ePcaChannelInfo): which weights of a frame a shader parameter takes.
	/// </summary>
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public class PcaChannel : SubPart
	{
		/// <summary>
		/// Kind of the channel.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Kind of the channel.")]
		public byte Type { get; set; }

		/// <summary>
		/// Number of weights the channel takes from each frame.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Number of weights the channel takes from each frame.")]
		public byte NumWeights { get; set; }

		/// <summary>
		/// Where the channel's vectors start in the vector buffer.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Where the channel's vectors start in the vector buffer.")]
		public ushort VectorBufferOffset { get; set; }

		/// <summary>
		/// Index of the channel's first weight in a frame.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Index of the channel's first weight in a frame.")]
		public ushort WeightOffset { get; set; }

		/// <summary>
		/// The two bytes after WeightOffset, kept as read.
		/// </summary>
		[Browsable(false)]
		public ushort Padding { get; set; }

		/// <summary>
		/// Handle of the shader parameter, which the game sets when it loads the weights; 0 in the files.
		/// </summary>
		[Browsable(false)]
		public uint ParamHandle { get; set; }

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new PcaChannel();
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Clones values of another <see cref="SubPart"/>.
		/// </summary>
		/// <param name="other"><see cref="SubPart"/> to clone.</param>
		public override void CloneValuesFrom(SubPart other)
		{
			if (other is PcaChannel part && !ReferenceEquals(this, other))
			{

				this.Type = part.Type;
				this.NumWeights = part.NumWeights;
				this.VectorBufferOffset = part.VectorBufferOffset;
				this.WeightOffset = part.WeightOffset;
				this.Padding = part.Padding;
				this.ParamHandle = part.ParamHandle;

			}
		}

		/// <summary>
		/// Returns the kind and weights of the channel.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString() => $"Type {this.Type}: {this.NumWeights} weights from {this.WeightOffset}";
	}

	/// <summary>
	/// A frame of PCA weights: one weight for each component, or one mean for each channel.
	/// </summary>
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public class PcaFrame : SubPart
	{
		private float[] _weights = Array.Empty<float>();

		/// <summary>
		/// Weights of the frame.
		/// </summary>
		[Category("Main")]
		[Description("Weights of the frame.")]
		public ValueList Weights => ValueList.Create(ValueList.Numbers(this._weights.Length),
			_ => this._weights[_], (index, value) => this._weights[index] = value);

		/// <summary>
		/// Weights of the frame, as an array that can be changed.
		/// </summary>
		[Browsable(false)]
		public float[] Values => this._weights;

		/// <summary>
		/// Number of weights of the frame; new ones are 0.
		/// </summary>
		[Browsable(false)]
		public int Count
		{
			get => this._weights.Length;
			set
			{
				if (value < 0) throw new ArgumentOutOfRangeException(nameof(value));
				Array.Resize(ref this._weights, value);
			}
		}

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new PcaFrame();
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Clones values of another <see cref="SubPart"/>.
		/// </summary>
		/// <param name="other"><see cref="SubPart"/> to clone.</param>
		public override void CloneValuesFrom(SubPart other)
		{
			if (other is PcaFrame part && !ReferenceEquals(this, other))
			{

				this._weights = (float[])part._weights.Clone();

			}
		}

		/// <summary>
		/// Returns the number of weights of the frame.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString() => $"{this._weights.Length} weights";
	}
}
