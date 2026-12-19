using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Support.Shared.Class;
using System.ComponentModel;



namespace Nikki.Support.Underground1.Parts.SubtitleParts
{
	/// <summary>
	/// A line of the subtitles of a movie.
	/// </summary>
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public class SubtitleLine : SubPart
	{
		/// <summary>
		/// Second of the movie the line shows at. It stays until the next line's second; the last one until the
		/// movie ends.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Second of the movie the line shows at. It stays until the next line's second; the last one until the movie ends.")]
		public int Time { get; set; }

		/// <summary>
		/// Language string label of the line's text.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Language string label of the line's text.")]
		public string Text
		{
			get => RecordFields.HashToString(this.Key);
			set => this.Key = RecordFields.StringToHash(value);
		}

		/// <summary>
		/// Key of the line's text.
		/// </summary>
		[Browsable(false)]
		public uint Key { get; set; }

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new SubtitleLine();
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Clones values of another <see cref="SubPart"/>.
		/// </summary>
		/// <param name="other"><see cref="SubPart"/> to clone.</param>
		public override void CloneValuesFrom(SubPart other)
		{
			if (other is SubtitleLine part && !ReferenceEquals(this, other))
			{
				this.Time = part.Time;
				this.Key = part.Key;
			}
		}

		/// <summary>
		/// Returns the time and text of the line.
		/// </summary>
		public override string ToString() => $"{this.Time}: {this.Text}";
	}
}
