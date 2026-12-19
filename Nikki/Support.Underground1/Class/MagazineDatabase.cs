using CoreExtensions.Conversions;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Support.Shared.Class;
using Nikki.Support.Shared.Framework;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using Nikki.Support.Underground1.Framework;
using Nikki.Support.Underground1.Parts.TableParts;



namespace Nikki.Support.Underground1.Class
{
	/// <summary>
	/// Magazine covers of the career: events, mastheads, headlines, models, backgrounds, cameras and the setups that pick from them by index. The number of each is fixed by the file.
	/// </summary>
	public class MagazineDatabase : TableRecord
	{
		/// <summary>
		/// Size of the record in bytes.
		/// </summary>
		[Browsable(false)]
		public override int RecordSize => 0x0;

		/// <summary>
		/// Initializes new instance of <see cref="MagazineDatabase"/>.
		/// </summary>
		public MagazineDatabase() { }

		/// <summary>
		/// Initializes new instance of <see cref="MagazineDatabase"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="MagazineManager"/> to which this instance belongs to.</param>
		public MagazineDatabase(string CName, MagazineManager manager)
		{
			this.Manager = manager;
			this.SetDefaults();
			this.CollectionName = CName;
		}

		/// <summary>
		/// Number of events.
		/// </summary>
		[ReadOnly(true)]
		[Category("Counts")]
		[Description("Number of events.")]
		public int NumEvents => this.GetS32(0x0);

		/// <summary>
		/// Number of mastheads.
		/// </summary>
		[ReadOnly(true)]
		[Category("Counts")]
		[Description("Number of mastheads.")]
		public int NumNames => this.GetS32(0x4);

		/// <summary>
		/// Number of headlines.
		/// </summary>
		[ReadOnly(true)]
		[Category("Counts")]
		[Description("Number of headlines.")]
		public int NumHeadlines => this.GetS32(0x8);

		/// <summary>
		/// Number of models.
		/// </summary>
		[ReadOnly(true)]
		[Category("Counts")]
		[Description("Number of models.")]
		public int NumFemales => this.GetS32(0xC);

		/// <summary>
		/// Number of backgrounds.
		/// </summary>
		[ReadOnly(true)]
		[Category("Counts")]
		[Description("Number of backgrounds.")]
		public int NumBackgrounds => this.GetS32(0x10);

		/// <summary>
		/// Number of camera angles.
		/// </summary>
		[ReadOnly(true)]
		[Category("Counts")]
		[Description("Number of camera angles.")]
		public int NumCameras => this.GetS32(0x14);

		/// <summary>
		/// Number of magazine setups.
		/// </summary>
		[ReadOnly(true)]
		[Category("Counts")]
		[Description("Number of magazine setups.")]
		public int NumMagazineSetups => this.GetS32(0x18);

		/// <summary>
		/// Number of event setups.
		/// </summary>
		[ReadOnly(true)]
		[Category("Counts")]
		[Description("Number of event setups.")]
		public int NumEventSetups => this.GetS32(0x1C);

		/// <summary>
		/// Events that can give a magazine cover.
		/// </summary>
		[Category("Lists")]
		[Description("Events that can give a magazine cover.")]
		[TypeConverter(typeof(ExpandableListConverter<MagazineEvent>))]
		public List<MagazineEvent> Events => this.Views<MagazineEvent>(this.ArrayOffset(0), this.GetS32(0), 0xC, i => $"{i} {RecordFields.HashToString(BitConverter.ToUInt32(this.Data, this.ArrayOffset(0) + i * 0xC + 8))}");

		/// <summary>
		/// Mastheads.
		/// </summary>
		[Category("Lists")]
		[Description("Mastheads.")]
		[TypeConverter(typeof(ExpandableListConverter<MagazineName>))]
		public List<MagazineName> Names => this.Views<MagazineName>(this.ArrayOffset(1), this.GetS32(4), 0x10, i => $"{i} {RecordFields.HashToString(BitConverter.ToUInt32(this.Data, this.ArrayOffset(1) + i * 0x10 + 8))}");

		/// <summary>
		/// Headlines.
		/// </summary>
		[Category("Lists")]
		[Description("Headlines.")]
		[TypeConverter(typeof(ExpandableListConverter<MagazineHeadline>))]
		public List<MagazineHeadline> Headlines => this.Views<MagazineHeadline>(this.ArrayOffset(2), this.GetS32(8), 0xA8, i => $"{i}");

		/// <summary>
		/// Cover models.
		/// </summary>
		[Category("Lists")]
		[Description("Cover models.")]
		[TypeConverter(typeof(ExpandableListConverter<MagazineFemale>))]
		public List<MagazineFemale> Females => this.Views<MagazineFemale>(this.ArrayOffset(3), this.GetS32(12), 0x10, i => $"{i} {RecordFields.HashToString(BitConverter.ToUInt32(this.Data, this.ArrayOffset(3) + i * 0x10 + 8))}");

		/// <summary>
		/// Backgrounds.
		/// </summary>
		[Category("Lists")]
		[Description("Backgrounds.")]
		[TypeConverter(typeof(ExpandableListConverter<MagazineBackground>))]
		public List<MagazineBackground> Backgrounds => this.Views<MagazineBackground>(this.ArrayOffset(4), this.GetS32(16), 0x14, i => $"{i} {RecordFields.HashToString(BitConverter.ToUInt32(this.Data, this.ArrayOffset(4) + i * 0x14 + 8))}");

		/// <summary>
		/// Camera angles.
		/// </summary>
		[Category("Lists")]
		[Description("Camera angles.")]
		[TypeConverter(typeof(ExpandableListConverter<MagazineCamera>))]
		public List<MagazineCamera> Cameras => this.Views<MagazineCamera>(this.ArrayOffset(5), this.GetS32(20), 0x38, i => $"{i} {RecordFields.HashToString(BitConverter.ToUInt32(this.Data, this.ArrayOffset(5) + i * 0x38 + 8))}");

		/// <summary>
		/// Magazine setups.
		/// </summary>
		[Category("Lists")]
		[Description("Magazine setups.")]
		[TypeConverter(typeof(ExpandableListConverter<MagazineSetup>))]
		public List<MagazineSetup> MagazineSetups => this.Views<MagazineSetup>(this.ArrayOffset(6), this.GetS32(24), 0x168, i => $"{i} {RecordFields.HashToString(BitConverter.ToUInt32(this.Data, this.ArrayOffset(6) + i * 0x168 + 8))}");

		/// <summary>
		/// Magazine setups of each event.
		/// </summary>
		[Category("Lists")]
		[Description("Magazine setups of each event.")]
		[TypeConverter(typeof(ExpandableListConverter<MagazineEventSetup>))]
		public List<MagazineEventSetup> EventSetups => this.Views<MagazineEventSetup>(this.ArrayOffset(7), this.GetS32(28), 0x50, i => $"{i} {RecordFields.HashToString(BitConverter.ToUInt32(this.Data, this.ArrayOffset(7) + i * 0x50 + 8))}");


		private static readonly int[] _sizes = { 0xC, 0x10, 0xA8, 0x10, 0x14, 0x38, 0x168, 0x50 };

		// offset of the array of a kind of record: they follow the 8 counts in order
		private int ArrayOffset(int kind)
		{
			int offset = 0x20;
			for (int loop = 0; loop < kind; ++loop) offset += this.GetS32(loop * 4) * _sizes[loop];
			return offset;
		}

		internal override string NameFromData(int index) => "MAGAZINES";

	}
}
