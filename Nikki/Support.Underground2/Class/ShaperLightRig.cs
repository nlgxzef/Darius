using Nikki.Utils;
using Nikki.Reflection.Attributes;
using Nikki.Support.Shared.Class;
using Nikki.Support.Underground2.Framework;
using Nikki.Support.Underground2.Parts.TableParts;
using System.Collections.Generic;
using System.ComponentModel;



namespace Nikki.Support.Underground2.Class
{
	/// <summary>
	/// Lights a car is shown with in the front end (eShaperLightRig). The car viewer picks the rig named as the
	/// platform, such as SHOWROOM or CARLOT01.
	/// </summary>
	public class ShaperLightRig : TableRecord
	{
		/// <summary>
		/// Size of the record in bytes.
		/// </summary>
		[Browsable(false)]
		public override int RecordSize => 0x74;

		/// <summary>
		/// Initializes new instance of <see cref="ShaperLightRig"/>.
		/// </summary>
		public ShaperLightRig() { }

		/// <summary>
		/// Initializes new instance of <see cref="ShaperLightRig"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="ShaperLightRigManager"/> to which this instance belongs to.</param>
		public ShaperLightRig(string CName, ShaperLightRigManager manager)
		{
			this.Manager = manager;
			this.SetDefaults();
			this.CollectionName = CName;
		}

		/// <summary>
		/// Binary key of the collection name, which the game finds the rig by.
		/// </summary>
		[ReadOnly(true)]
		[Category("Main")]
		[Description("Binary key of the collection name, which the game finds the rig by.")]
		public string BinKey => this.GetU32(0x0).ToString("X8");

		/// <summary>
		/// The four lights of the rig. Light 0 is unlit in every vanilla rig.
		/// </summary>
		[Category("Lights")]
		[Description("The four lights of the rig. Light 0 is unlit in every vanilla rig.")]
		[TypeConverter(typeof(ExpandableListConverter<ShaperLight>))]
		public List<ShaperLight> Lights => this.Views<ShaperLight>(0x4, 4, 0x1C, i => $"Light{i}");

		internal override string NameFromData(int index) => RecordFields.HashToString(this.GetU32(0x0));

		protected override void OnRename(string name) => this.SetHash(0x0, name);
	}
}
