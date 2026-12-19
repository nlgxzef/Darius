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
	/// A smokeable: a world object that can be knocked loose, such as a barrel or a road block. Its name and hash are its collection name.
	/// </summary>
	public class Smokeable : TableRecord
	{
		/// <summary>
		/// Size of the record in bytes.
		/// </summary>
		[Browsable(false)]
		public override int RecordSize => 0x100;

		/// <summary>
		/// Initializes new instance of <see cref="Smokeable"/>.
		/// </summary>
		public Smokeable() { }

		/// <summary>
		/// Initializes new instance of <see cref="Smokeable"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="SmokeableManager"/> to which this instance belongs to.</param>
		public Smokeable(string CName, SmokeableManager manager)
		{
			this.Manager = manager;
			this.SetDefaults();
			this.CollectionName = CName;
		}

		/// <summary>
		/// Hash of the name, by which spawners, child pieces and the collision volume find the smokeable.
		/// </summary>
		[ReadOnly(true)]
		[Category("Main")]
		[Description("Hash of the name, by which spawners, child pieces and the collision volume find the smokeable.")]
		[TypeConverter(typeof(HexConverter))]
		public uint NameHash => this.GetU32(0x80);

		/// <summary>
		/// Mass.
		/// </summary>
		[AccessModifiable()]
		[Category("Rigid Body")]
		[Description("Mass.")]
		public float Mass { get => this.GetF32(0x20); set => this.SetF32(0x20, value); }

		/// <summary>
		/// Not read by the game. 1 in vanilla.
		/// </summary>
		[AccessModifiable()]
		[Category("Rigid Body")]
		[Description("Not read by the game. 1 in vanilla.")]
		public float RigidBodyUnknown04 { get => this.GetF32(0x24); set => this.SetF32(0x24, value); }

		/// <summary>
		/// Not read by the game. 1 in vanilla.
		/// </summary>
		[AccessModifiable()]
		[Category("Rigid Body")]
		[Description("Not read by the game. 1 in vanilla.")]
		public float RigidBodyUnknown08 { get => this.GetF32(0x28); set => this.SetF32(0x28, value); }

		/// <summary>
		/// Not read by the game. 1 in vanilla.
		/// </summary>
		[AccessModifiable()]
		[Category("Rigid Body")]
		[Description("Not read by the game. 1 in vanilla.")]
		public float RigidBodyUnknown0C { get => this.GetF32(0x2C); set => this.SetF32(0x2C, value); }

		/// <summary>
		/// Inertia tensor, a 4x4 matrix by rows.
		/// </summary>
		[Category("Rigid Body")]
		[Description("Inertia tensor, a 4x4 matrix by rows.")]
		public ValueList InertiaTensor => this.Floats(0x30, ValueList.Matrix);

		/// <summary>
		/// Scale of the Z part of the inertia tensor for the alternate tensor.
		/// </summary>
		[AccessModifiable()]
		[Category("Rigid Body")]
		[Description("Scale of the Z part of the inertia tensor for the alternate tensor.")]
		public float InertiaTensorZScale { get => this.GetF32(0x70); set => this.SetF32(0x70, value); }

		/// <summary>
		/// Emitter group started where the object stood when it is knocked loose.
		/// </summary>
		[AccessModifiable()]
		[Category("Effects")]
		[Description("Emitter group started where the object stood when it is knocked loose.")]
		public string AnchorEmitterGroup { get => this.GetHash(0x84); set => this.SetHash(0x84, value); }

		/// <summary>
		/// Emitter group that follows the object once it moves.
		/// </summary>
		[AccessModifiable()]
		[Category("Effects")]
		[Description("Emitter group that follows the object once it moves.")]
		public string MovingEmitterGroup { get => this.GetHash(0x88); set => this.SetHash(0x88, value); }

		/// <summary>
		/// Number of pieces it breaks into (0 to 4).
		/// </summary>
		[AccessModifiable()]
		[Category("Breaking")]
		[Description("Number of pieces it breaks into (0 to 4).")]
		public int NumChildren { get => this.GetS32(0x8C); set => this.SetS32(0x8C, value); }

		/// <summary>
		/// Smokeables it breaks into.
		/// </summary>
		[Category("Breaking")]
		[Description("Smokeables it breaks into.")]
		public ValueList Children => this.Hashes(0xA0, 4);

		/// <summary>
		/// Impulse strength it can take before it breaks into its children; 0 if it does not break.
		/// </summary>
		[AccessModifiable()]
		[Category("Breaking")]
		[Description("Impulse strength it can take before it breaks into its children; 0 if it does not break.")]
		public float BreakStrength { get => this.GetF32(0xC8); set => this.SetF32(0xC8, value); }

		/// <summary>
		/// Offset from the model origin to the center of mass.
		/// </summary>
		[AccessModifiable()]
		[Category("Physics")]
		[Description("Offset from the model origin to the center of mass.")]
		public float CenterOfMassX { get => this.GetF32(0xB0); set => this.SetF32(0xB0, value); }

		/// <summary>
		/// Offset from the model origin to the center of mass.
		/// </summary>
		[AccessModifiable()]
		[Category("Physics")]
		[Description("Offset from the model origin to the center of mass.")]
		public float CenterOfMassY { get => this.GetF32(0xB4); set => this.SetF32(0xB4, value); }

		/// <summary>
		/// Offset from the model origin to the center of mass.
		/// </summary>
		[AccessModifiable()]
		[Category("Physics")]
		[Description("Offset from the model origin to the center of mass.")]
		public float CenterOfMassZ { get => this.GetF32(0xB8); set => this.SetF32(0xB8, value); }

		/// <summary>
		/// Impulse that knocks the object loose; it stays anchored until then. 0 if it moves from the start.
		/// </summary>
		[AccessModifiable()]
		[Category("Physics")]
		[Description("Impulse that knocks the object loose; it stays anchored until then. 0 if it moves from the start.")]
		public float KnockLooseImpulse { get => this.GetF32(0xC4); set => this.SetF32(0xC4, value); }

		/// <summary>
		/// Bounciness.
		/// </summary>
		[AccessModifiable()]
		[Category("Physics")]
		[Description("Bounciness.")]
		public float Bounciness { get => this.GetF32(0xCC); set => this.SetF32(0xCC, value); }

		/// <summary>
		/// Friction.
		/// </summary>
		[AccessModifiable()]
		[Category("Physics")]
		[Description("Friction.")]
		public float Friction { get => this.GetF32(0xE0); set => this.SetF32(0xE0, value); }

		/// <summary>
		/// Terrain type name, for example SOLID_WALL.
		/// </summary>
		[AccessModifiable()]
		[Category("Physics")]
		[Description("Terrain type name, for example SOLID_WALL.")]
		public string TerrainType { get => this.GetHash(0xD4); set => this.SetHash(0xD4, value); }

		/// <summary>
		/// Smokeable category name, which picks the collision sounds; empty for none.
		/// </summary>
		[AccessModifiable()]
		[Category("Physics")]
		[Description("Smokeable category name, which picks the collision sounds; empty for none.")]
		public string Category { get => this.GetHash(0xDC); set => this.SetHash(0xDC, value); }

		/// <summary>
		/// Seconds after being knocked loose before it is removed; 0 for never.
		/// </summary>
		[AccessModifiable()]
		[Category("Physics")]
		[Description("Seconds after being knocked loose before it is removed; 0 for never.")]
		public float DespawnTime { get => this.GetF32(0xC0); set => this.SetF32(0xC0, value); }

		/// <summary>
		/// True if it is kept when the car is far away.
		/// </summary>
		[AccessModifiable()]
		[Category("Physics")]
		[Description("True if it is kept when the car is far away.")]
		public bool NeverDeleteWhenFar { get => this.GetU32(0xE4) != 0; set => this.SetU32(0xE4, value ? 1u : 0u); }

		internal override string NameFromData(int index) => this.GetString(0x08, 0x18);

		/// <summary>
		/// Writes the name and its hash.
		/// </summary>
		protected override void OnRename(string name)
		{
			this.SetString(0x08, 0x18, name);
			this.SetU32(0x80, name.BinHash());
		}

		internal override void SetDefaults()
		{
			this.SetF32(0x20, 1f);
			this.SetF32(0x24, 1f);
			this.SetF32(0x28, 1f);
			this.SetF32(0x2C, 1f);
			for (int loop = 0; loop < 4; ++loop) this.SetF32(0x30 + loop * 0x14, 1f);
			this.SetF32(0x70, 1f);
			this.SetF32(0xCC, 0.25f);
			this.SetF32(0xE0, 0.25f);
			this.SetU32(0xD4, "SOLID_WALL".BinHash());
		}

	}
}
