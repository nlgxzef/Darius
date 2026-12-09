using System;
using System.ComponentModel;
using System.Globalization;
using Nikki.Reflection.Enum.PartID;



namespace Nikki.Support.Carbon.Attributes
{
	/// <summary>
	/// Shows a <see cref="PartCarbon"/> ID by the name the build of its <see cref="PartIDAttribute"/> gives it
	/// (PLAYER_BEACON for ID 0x47 on Arcade), and takes the PC name or any build's name.
	/// </summary>
	public class PartIDConverter : EnumConverter
	{
		/// <summary>
		/// Initializes new instance of <see cref="PartIDConverter"/>.
		/// </summary>
		public PartIDConverter() : base(typeof(PartCarbon)) { }

		/// <inheritdoc/>
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(string) && value is PartCarbon id)
			{

				var build = (context?.Instance as PartIDAttribute)?.Build ?? CarbonBuild.PC;
				return build.PartName(id);

			}

			return base.ConvertTo(context, culture, value, destinationType);
		}

		/// <inheritdoc/>
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value is string name && CarbonBuild.TryParsePart(name, out var id)) return id;
			return base.ConvertFrom(context, culture, value);
		}
	}
}
