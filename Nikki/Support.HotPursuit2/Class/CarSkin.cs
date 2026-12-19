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
using Nikki.Support.HotPursuit2.Framework;
using Nikki.Support.HotPursuit2.Parts.TableParts;



namespace Nikki.Support.HotPursuit2.Class
{
	/// <summary>
	/// A skin of a car type: its colour name, paint and swatch. Named after the car type and skin number.
	/// </summary>
	public class CarSkin : TableRecord
	{
		/// <summary>
		/// Size of the record in bytes.
		/// </summary>
		[Browsable(false)]
		public override int RecordSize => 0x40;

		/// <summary>
		/// Initializes new instance of <see cref="CarSkin"/>.
		/// </summary>
		public CarSkin() { }

		/// <summary>
		/// Initializes new instance of <see cref="CarSkin"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="CarSkinManager"/> to which this instance belongs to.</param>
		public CarSkin(string CName, CarSkinManager manager)
		{
			this.Manager = manager;
			this.SetDefaults();
			this.CollectionName = CName;
		}

		/// <summary>
		/// Index of the car type (in the car type info table) the skin belongs to.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Index of the car type (in the car type info table) the skin belongs to.")]
		public int CarType { get => this.GetS32(0x0); set => this.SetS32(0x0, value); }

		/// <summary>
		/// Number of the skin, from 1. A car type lists the numbers it offers in its own record.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Number of the skin, from 1. A car type lists the numbers it offers in its own record.")]
		public int SkinNumber { get => this.GetS32(0x4); set => this.SetS32(0x4, value); }

		/// <summary>
		/// Name of the colour. The game does not read it.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Name of the colour. The game does not read it.")]
		public string ColourName { get => this.GetString(0x8, 0x20); set => this.SetString(0x8, 0x20, value); }

		/// <summary>
		/// Colour the cop speech names when chasing a car of this skin.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Colour the cop speech names when chasing a car of this skin.")]
		public eSpeechColour SpeechColour { get => (eSpeechColour)this.GetU32(0x28); set => this.SetU32(0x28, (uint)value); }

		/// <summary>
		/// Light material of the paint, such as REGPAINTRED or METPAINTSILVER.
		/// </summary>
		[AccessModifiable()]
		[Category("Paint")]
		[Description("Light material of the paint, such as REGPAINTRED or METPAINTSILVER.")]
		public string LightMaterial { get => this.GetHash(0x2C); set => this.SetHash(0x2C, value); }

		/// <summary>
		/// Texture of the colour swatch in the car select screen, such as COLORSWATCH_SILVER.
		/// </summary>
		[AccessModifiable()]
		[Category("Paint")]
		[Description("Texture of the colour swatch in the car select screen, such as COLORSWATCH_SILVER.")]
		public string SwatchTexture { get => this.GetHash(0x30); set => this.SetHash(0x30, value); }

		/// <summary>
		/// 0 in vanilla; the game does not read it.
		/// </summary>
		[Browsable(false)]
		[Category("Unused")]
		[Description("0 in vanilla; the game does not read it.")]
		public ValueList Padding34 => this.Ints(0x34, 3);


		/// <summary>
		/// Name of the car type the skin belongs to.
		/// </summary>
		[Category("Main")]
		[Description("Name of the car type the skin belongs to.")]
		public string CarTypeName => CarName(this.Manager as CarSkinManager, this.CarType);

		internal override string NameFromData(int index) => $"{CarName(this.Manager as CarSkinManager, this.CarType)}_SKIN{this.SkinNumber}";

		/// <summary>
		/// A name of the form CAR_SKINn sets the car type and skin number, as the name of a skin comes from them when
		/// the file is loaded again.
		/// </summary>
		protected override void OnRename(string name)
		{
			var index = name.LastIndexOf("_SKIN", StringComparison.Ordinal);
			if (index <= 0 || !Int32.TryParse(name.Substring(index + 5), out var skin)) return;

			var cars = ((this.Manager as CarSkinManager)?.Database as Datamap)?.CarTypeInfos;
			var type = cars?.IndexOf(name.Substring(0, index)) ?? -1;
			if (type < 0) return;

			this.SetS32(0x00, type);
			this.SetS32(0x04, skin);
		}

		private static string CarName(CarSkinManager manager, int type)
		{
			var cars = (manager?.Database as Datamap)?.CarTypeInfos;
			return type >= 0 && cars != null && type < cars.Count ? cars[type].CollectionName : $"CAR{type}";
		}

	}
}
