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



namespace Nikki.Support.Underground2.Parts.TableParts
{
	/// <summary>
	/// Lighting of a magazine cover.
	/// </summary>
	public class FERenderSetup : RecordView
	{
		/// <summary>
		/// Size of the view in bytes.
		/// </summary>
		[Browsable(false)]
		public override int ViewSize => 0x18;

		/// <summary>
		/// Hash of the setup name, for example RENDER_SETUP_1.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Hash of the setup name, for example RENDER_SETUP_1.")]
		public string Setup { get => this.GetHash(0x0); set => this.SetHash(0x0, value); }

		/// <summary>
		/// Light rig, for example SHOWROOM.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Light rig, for example SHOWROOM.")]
		public string ShaperLights { get => this.GetHash(0x4); set => this.SetHash(0x4, value); }

		/// <summary>
		/// Environment map loaded from FRONTEND\\ENVMAPS\\ and this name with .BIN.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Environment map loaded from FRONTEND\\\\ENVMAPS\\\\ and this name with .BIN.")]
		public string EnvMapName { get => this.GetString(0x8, 16); set => this.SetString(0x8, 16, value); }

		/// <summary>
		/// Returns the view as a string value.
		/// </summary>
		public override string ToString() => this.Label;
	}
}
