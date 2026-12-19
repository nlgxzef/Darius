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
	/// A camera shake: a shaking the replay and demo cameras can pick at random among those of its type (FindRandomCameraShake). Its motion is kept as the file has it.
	/// </summary>
	public class CameraShake : TableRecord
	{
		/// <summary>
		/// Size of the record in bytes.
		/// </summary>
		[Browsable(false)]
		public override int RecordSize => 0x230;

		/// <summary>
		/// Initializes new instance of <see cref="CameraShake"/>.
		/// </summary>
		public CameraShake() { }

		/// <summary>
		/// Initializes new instance of <see cref="CameraShake"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="CameraShakeManager"/> to which this instance belongs to.</param>
		public CameraShake(string CName, CameraShakeManager manager)
		{
			this.Manager = manager;
			this.SetDefaults();
			this.CollectionName = CName;
		}

		/// <summary>
		/// Type of the shake; the game picks a shake at random among those of the type it asks for.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Type of the shake; the game picks a shake at random among those of the type it asks for.")]
		public int ShakeType { get => this.GetS32(0x20); set => this.SetS32(0x20, value); }


		internal override string NameFromData(int index) => this.GetString(0x00, 0x20);

		/// <inheritdoc/>
		protected override void OnRename(string name) => this.SetString(0x00, 0x20, name);

	}
}
