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
using Nikki.Support.HotPursuit2.Parts.PhysicsParts;



namespace Nikki.Support.HotPursuit2.Class
{
	/// <summary>
	/// A light material: how a surface of a solid takes light, such as a car paint, glass or chrome. Solids find it by the hash of its name in capitals; the game falls back to Default. Each material has two lighting blocks; the game hands both to the renderer, which chooses between them. The field names follow what the game computes from them: its code has no names for them.
	/// </summary>
	public class LightMaterial : TableRecord
	{
		/// <summary>
		/// Size of the record in bytes.
		/// </summary>
		[Browsable(false)]
		public override int RecordSize => 0x140;

		/// <summary>
		/// Initializes new instance of <see cref="LightMaterial"/>.
		/// </summary>
		public LightMaterial() { }

		/// <summary>
		/// Initializes new instance of <see cref="LightMaterial"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="LightMaterialManager"/> to which this instance belongs to.</param>
		public LightMaterial(string CName, LightMaterialManager manager)
		{
			this.Manager = manager;
			this.SetDefaults();
			this.CollectionName = CName;
		}

		/// <summary>
		/// Hash of the name in capitals, by which solids find the material.
		/// </summary>
		[ReadOnly(true)]
		[Category("Main")]
		[Description("Hash of the name in capitals, by which solids find the material.")]
		[TypeConverter(typeof(HexConverter))]
		public uint NameHash => this.GetU32(0x8);

		/// <summary>
		/// Exponent of the first lighting curve; the game multiplies it by ExponentScale.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 1")]
		[Description("Exponent of the first lighting curve; the game multiplies it by ExponentScale.")]
		public float Exponent1 { get => this.GetF32(0x20); set => this.SetF32(0x20, value); }

		/// <summary>
		/// Level of the first lighting curve; the game multiplies it by LevelScale, and 0 turns the curve off.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 1")]
		[Description("Level of the first lighting curve; the game multiplies it by LevelScale, and 0 turns the curve off.")]
		public float Level1 { get => this.GetF32(0x24); set => this.SetF32(0x24, value); }

		/// <summary>
		/// Multiplier of Exponent; 1 in vanilla.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 1")]
		[Description("Multiplier of Exponent; 1 in vanilla.")]
		public float ExponentScale1 { get => this.GetF32(0x28); set => this.SetF32(0x28, value); }

		/// <summary>
		/// Multiplier of Level; 1 in vanilla.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 1")]
		[Description("Multiplier of Level; 1 in vanilla.")]
		public float LevelScale1 { get => this.GetF32(0x2C); set => this.SetF32(0x2C, value); }

		/// <summary>
		/// Red of the low end of the color range.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 1")]
		[Description("Red of the low end of the color range.")]
		public float MinRed1 { get => this.GetF32(0x30); set => this.SetF32(0x30, value); }

		/// <summary>
		/// Green of the low end of the color range.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 1")]
		[Description("Green of the low end of the color range.")]
		public float MinGreen1 { get => this.GetF32(0x34); set => this.SetF32(0x34, value); }

		/// <summary>
		/// Blue of the low end of the color range.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 1")]
		[Description("Blue of the low end of the color range.")]
		public float MinBlue1 { get => this.GetF32(0x38); set => this.SetF32(0x38, value); }

		/// <summary>
		/// Level of the low end of the color range.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 1")]
		[Description("Level of the low end of the color range.")]
		public float MinLevel1 { get => this.GetF32(0x3C); set => this.SetF32(0x3C, value); }

		/// <summary>
		/// Red of the high end of the color range.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 1")]
		[Description("Red of the high end of the color range.")]
		public float MaxRed1 { get => this.GetF32(0x40); set => this.SetF32(0x40, value); }

		/// <summary>
		/// Green of the high end of the color range.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 1")]
		[Description("Green of the high end of the color range.")]
		public float MaxGreen1 { get => this.GetF32(0x44); set => this.SetF32(0x44, value); }

		/// <summary>
		/// Blue of the high end of the color range.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 1")]
		[Description("Blue of the high end of the color range.")]
		public float MaxBlue1 { get => this.GetF32(0x48); set => this.SetF32(0x48, value); }

		/// <summary>
		/// Level of the high end of the color range.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 1")]
		[Description("Level of the high end of the color range.")]
		public float MaxLevel1 { get => this.GetF32(0x4C); set => this.SetF32(0x4C, value); }

		/// <summary>
		/// Exponent of the second lighting curve; the game multiplies it by SecondExponentScale.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 1")]
		[Description("Exponent of the second lighting curve; the game multiplies it by SecondExponentScale.")]
		public float SecondExponent1 { get => this.GetF32(0x50); set => this.SetF32(0x50, value); }

		/// <summary>
		/// Level of the second lighting curve; the game multiplies it by SecondLevelScale, and 0 turns the curve off.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 1")]
		[Description("Level of the second lighting curve; the game multiplies it by SecondLevelScale, and 0 turns the curve off.")]
		public float SecondLevel1 { get => this.GetF32(0x54); set => this.SetF32(0x54, value); }

		/// <summary>
		/// Multiplier of SecondExponent; 1 in vanilla.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 1")]
		[Description("Multiplier of SecondExponent; 1 in vanilla.")]
		public float SecondExponentScale1 { get => this.GetF32(0x58); set => this.SetF32(0x58, value); }

		/// <summary>
		/// Multiplier of SecondLevel; 1 in vanilla.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 1")]
		[Description("Multiplier of SecondLevel; 1 in vanilla.")]
		public float SecondLevelScale1 { get => this.GetF32(0x5C); set => this.SetF32(0x5C, value); }

		/// <summary>
		/// Start of a range the game passes on as start and length; 20 on most materials.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 1")]
		[Description("Start of a range the game passes on as start and length; 20 on most materials.")]
		public float RangeStart1 { get => this.GetF32(0x60); set => this.SetF32(0x60, value); }

		/// <summary>
		/// End of that range; 128 on most materials.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 1")]
		[Description("End of that range; 128 on most materials.")]
		public float RangeEnd1 { get => this.GetF32(0x64); set => this.SetF32(0x64, value); }

		/// <summary>
		/// The game divides it by 255; 1 on most materials.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 1")]
		[Description("The game divides it by 255; 1 on most materials.")]
		public float Intensity1 { get => this.GetF32(0x68); set => this.SetF32(0x68, value); }

		/// <summary>
		/// Exponent of the first lighting curve; the game multiplies it by ExponentScale.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 2")]
		[Description("Exponent of the first lighting curve; the game multiplies it by ExponentScale.")]
		public float Exponent2 { get => this.GetF32(0x70); set => this.SetF32(0x70, value); }

		/// <summary>
		/// Level of the first lighting curve; the game multiplies it by LevelScale, and 0 turns the curve off.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 2")]
		[Description("Level of the first lighting curve; the game multiplies it by LevelScale, and 0 turns the curve off.")]
		public float Level2 { get => this.GetF32(0x74); set => this.SetF32(0x74, value); }

		/// <summary>
		/// Multiplier of Exponent; 1 in vanilla.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 2")]
		[Description("Multiplier of Exponent; 1 in vanilla.")]
		public float ExponentScale2 { get => this.GetF32(0x78); set => this.SetF32(0x78, value); }

		/// <summary>
		/// Multiplier of Level; 1 in vanilla.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 2")]
		[Description("Multiplier of Level; 1 in vanilla.")]
		public float LevelScale2 { get => this.GetF32(0x7C); set => this.SetF32(0x7C, value); }

		/// <summary>
		/// Red of the low end of the color range.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 2")]
		[Description("Red of the low end of the color range.")]
		public float MinRed2 { get => this.GetF32(0x80); set => this.SetF32(0x80, value); }

		/// <summary>
		/// Green of the low end of the color range.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 2")]
		[Description("Green of the low end of the color range.")]
		public float MinGreen2 { get => this.GetF32(0x84); set => this.SetF32(0x84, value); }

		/// <summary>
		/// Blue of the low end of the color range.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 2")]
		[Description("Blue of the low end of the color range.")]
		public float MinBlue2 { get => this.GetF32(0x88); set => this.SetF32(0x88, value); }

		/// <summary>
		/// Level of the low end of the color range.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 2")]
		[Description("Level of the low end of the color range.")]
		public float MinLevel2 { get => this.GetF32(0x8C); set => this.SetF32(0x8C, value); }

		/// <summary>
		/// Red of the high end of the color range.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 2")]
		[Description("Red of the high end of the color range.")]
		public float MaxRed2 { get => this.GetF32(0x90); set => this.SetF32(0x90, value); }

		/// <summary>
		/// Green of the high end of the color range.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 2")]
		[Description("Green of the high end of the color range.")]
		public float MaxGreen2 { get => this.GetF32(0x94); set => this.SetF32(0x94, value); }

		/// <summary>
		/// Blue of the high end of the color range.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 2")]
		[Description("Blue of the high end of the color range.")]
		public float MaxBlue2 { get => this.GetF32(0x98); set => this.SetF32(0x98, value); }

		/// <summary>
		/// Level of the high end of the color range.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 2")]
		[Description("Level of the high end of the color range.")]
		public float MaxLevel2 { get => this.GetF32(0x9C); set => this.SetF32(0x9C, value); }

		/// <summary>
		/// Exponent of the second lighting curve; the game multiplies it by SecondExponentScale.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 2")]
		[Description("Exponent of the second lighting curve; the game multiplies it by SecondExponentScale.")]
		public float SecondExponent2 { get => this.GetF32(0xA0); set => this.SetF32(0xA0, value); }

		/// <summary>
		/// Level of the second lighting curve; the game multiplies it by SecondLevelScale, and 0 turns the curve off.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 2")]
		[Description("Level of the second lighting curve; the game multiplies it by SecondLevelScale, and 0 turns the curve off.")]
		public float SecondLevel2 { get => this.GetF32(0xA4); set => this.SetF32(0xA4, value); }

		/// <summary>
		/// Multiplier of SecondExponent; 1 in vanilla.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 2")]
		[Description("Multiplier of SecondExponent; 1 in vanilla.")]
		public float SecondExponentScale2 { get => this.GetF32(0xA8); set => this.SetF32(0xA8, value); }

		/// <summary>
		/// Multiplier of SecondLevel; 1 in vanilla.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 2")]
		[Description("Multiplier of SecondLevel; 1 in vanilla.")]
		public float SecondLevelScale2 { get => this.GetF32(0xAC); set => this.SetF32(0xAC, value); }

		/// <summary>
		/// Start of a range the game passes on as start and length; 20 on most materials.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 2")]
		[Description("Start of a range the game passes on as start and length; 20 on most materials.")]
		public float RangeStart2 { get => this.GetF32(0xB0); set => this.SetF32(0xB0, value); }

		/// <summary>
		/// End of that range; 128 on most materials.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 2")]
		[Description("End of that range; 128 on most materials.")]
		public float RangeEnd2 { get => this.GetF32(0xB4); set => this.SetF32(0xB4, value); }

		/// <summary>
		/// The game divides it by 255; 1 on most materials.
		/// </summary>
		[AccessModifiable()]
		[Category("Lighting 2")]
		[Description("The game divides it by 255; 1 on most materials.")]
		public float Intensity2 { get => this.GetF32(0xB8); set => this.SetF32(0xB8, value); }


		internal override string NameFromData(int index)
		{
			var name = this.GetString(0x0C, 0x14);
			RecordFields.LearnName(this.NameHash, name); // solids have the hash of their materials
			return name;
		}

		/// <summary>
		/// Writes the name and its hash.
		/// </summary>
		protected override void OnRename(string name)
		{
			this.SetString(0x0C, 0x14, name);
			this.SetU32(0x08, name.ToUpperInvariant().BinHash());
		}

		internal override void SetDefaults()
		{
			foreach (var block in new[] { 0x20, 0x70 })
			{
				this.SetF32(block + 0x00, 10.25f);
				this.SetF32(block + 0x04, 3f);
				for (int loop = 0x08; loop < 0x30; loop += 4) this.SetF32(block + loop, 1f);
				this.SetF32(block + 0x1C, 0.3f);
				this.SetF32(block + 0x2C, 0.4f);
				this.SetF32(block + 0x30, 8f);
				this.SetF32(block + 0x34, 1.6f);
				this.SetF32(block + 0x38, 1f);
				this.SetF32(block + 0x3C, 1f);
				this.SetF32(block + 0x40, 20f);
				this.SetF32(block + 0x44, 128f);
			}
		}

	}
}
