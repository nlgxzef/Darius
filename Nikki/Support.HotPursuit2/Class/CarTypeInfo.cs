using CoreExtensions.Conversions;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Exception;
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
	/// A car type: files, physics, engine sound, cameras, gauges and skins. The game reads 64 car types; the place of each is its car type index, which car skins and races use.
	/// </summary>
	public class CarTypeInfo : TableRecord
	{
		/// <summary>
		/// Size of the record in bytes.
		/// </summary>
		[Browsable(false)]
		public override int RecordSize => 0x560;

		/// <summary>
		/// Initializes new instance of <see cref="CarTypeInfo"/>.
		/// </summary>
		public CarTypeInfo() { }

		/// <summary>
		/// Initializes new instance of <see cref="CarTypeInfo"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="CarTypeInfoManager"/> to which this instance belongs to.</param>
		public CarTypeInfo(string CName, CarTypeInfoManager manager)
		{
			this.Manager = manager;
			this.SetDefaults();
			this.CollectionName = CName;
		}

		/// <summary>
		/// Model whose textures and parts the car uses (MODEL_SKIN1 and so on).
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Model whose textures and parts the car uses (MODEL_SKIN1 and so on). The geometry file names follow it.")]
		public string BaseModelName
		{
			get => this.GetString(0x20, 0x20);
			set
			{
				if (value?.Length > MaxModelLength) throw new ArgumentLengthException(MaxModelLength);
				this.SetString(0x20, 0x20, value);
				this.SetString(0x40, 0x20, ModelPath(value, "GEOMETRY.BIN"));
				this.SetString(0x60, 0x20, ModelPath(value, "GEOMETRY.LZC"));

				// Only some cars have a dashboard; without a model the names stay, to know that the car has one
				if (String.IsNullOrEmpty(value)) return;
				if (this.DashGeometryFileName.Length > 0) this.SetString(0x80, 0x20, ModelPath(value, "DASHGEOM.BIN"));
				if (this.DashGeometryLZCFileName.Length > 0) this.SetString(0xA0, 0x20, ModelPath(value, "DASHGEOM.LZC"));
			}
		}

		// Longest model name whose file names fit in their 0x20 bytes
		private const int MaxModelLength = 0x1F - 18;

		private static string ModelPath(string model, string file) => String.IsNullOrEmpty(model) ? String.Empty : $"CARS\\{model}\\{file}";

		/// <summary>
		/// Manufacturer, which the game translates.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Manufacturer, which the game translates.")]
		public string ManufacturerName { get => this.GetString(0xC0, 0x20); set => this.SetString(0xC0, 0x20, value); }

		/// <summary>
		/// Geometry file, which follows BaseModelName. A car type with an empty name is unused.
		/// </summary>
		[ReadOnly(true)]
		[Category("Main")]
		[Description("Geometry file, which follows BaseModelName. A car type with an empty name is unused.")]
		public string GeometryFileName => this.GetString(0x40, 0x20);

		/// <summary>
		/// Compressed geometry file the car loader loads, which follows BaseModelName.
		/// </summary>
		[ReadOnly(true)]
		[Category("Main")]
		[Description("Compressed geometry file the car loader loads, which follows BaseModelName.")]
		public string GeometryLZCFileName => this.GetString(0x60, 0x20);

		/// <summary>
		/// True if the car has a dashboard, for the in-car view. It fills or clears the dashboard file names, and is not saved itself. The car needs its DASHGEOM.LZC file, or the game crashes when it loads the car.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("True if the car has a dashboard, for the in-car view. It fills or clears the dashboard file names, and is not saved itself. The car needs its DASHGEOM.LZC file, or the game crashes when it loads the car.")]
		public bool HasDashboard
		{
			get => this.DashGeometryFileName.Length > 0;
			set
			{
				if (value == this.HasDashboard) return;
				if (value && this.BaseModelName.Length == 0) throw new InvalidOperationException("A car without a BaseModelName cannot have a dashboard");
				this.SetString(0x80, 0x20, value ? ModelPath(this.BaseModelName, "DASHGEOM.BIN") : String.Empty);
				this.SetString(0xA0, 0x20, value ? ModelPath(this.BaseModelName, "DASHGEOM.LZC") : String.Empty);
			}
		}

		/// <summary>
		/// Dashboard geometry file, which follows BaseModelName; with it, the car has an in-car view.
		/// </summary>
		[ReadOnly(true)]
		[Category("Main")]
		[Description("Dashboard geometry file, which follows BaseModelName; with it, the car has an in-car view.")]
		public string DashGeometryFileName => this.GetString(0x80, 0x20);

		/// <summary>
		/// Compressed dashboard geometry file the car loader loads, which follows BaseModelName.
		/// </summary>
		[ReadOnly(true)]
		[Category("Main")]
		[Description("Compressed dashboard geometry file the car loader loads, which follows BaseModelName.")]
		public string DashGeometryLZCFileName => this.GetString(0xA0, 0x20);

		/// <summary>
		/// Type of the car: its place in the list, from 0. It is set when saving.
		/// </summary>
		[ReadOnly(true)]
		[Category("Main")]
		[Description("Type of the car: its place in the list, from 0. It is set when saving.")]
		public int Type => this.Manager is CarTypeInfoManager manager ? manager.IndexOf(this) : this.GetS32(0x534);

		internal void StoreType(int type) => this.SetS32(0x534, type);

		/// <summary>
		/// Use of the car: racer, cop or traffic.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Use of the car: racer, cop or traffic.")]
		public eCarUsageType UsageType { get => (eCarUsageType)this.GetS32(0x538); set => this.SetS32(0x538, (int)value); }

		/// <summary>
		/// True for Hot Pursuit editions.
		/// </summary>
		[AccessModifiable()]
		[Category("Secondary")]
		[Description("True for Hot Pursuit editions.")]
		public bool IsHotPursuitEdition { get => this.GetU8(0xE4) != 0; set => this.SetU8(0xE4, (byte)(value ? 1 : 0)); }

		/// <summary>
		/// Class of the car, 0 (fastest) to 4; shown as 1 to 5.
		/// </summary>
		[AccessModifiable()]
		[Category("Secondary")]
		[Description("Class of the car, 0 (fastest) to 4; shown as 1 to 5.")]
		public sbyte CarClass { get => this.GetS8(0xE6); set => this.SetS8(0xE6, value); }

		/// <summary>
		/// True for open top cars.
		/// </summary>
		[AccessModifiable()]
		[Category("Secondary")]
		[Description("True for open top cars.")]
		public bool IsConvertible { get => this.GetU8(0xE7) != 0; set => this.SetU8(0xE7, (byte)(value ? 1 : 0)); }

		/// <summary>
		/// Status the car starts with.
		/// </summary>
		[AccessModifiable()]
		[Category("Secondary")]
		[Description("Status the car starts with.")]
		public eCarStatus DefaultStatus { get => (eCarStatus)this.GetS32(0x53C); set => this.SetS32(0x53C, (int)value); }

		/// <summary>
		/// Status the car starts with in Be The Cop.
		/// </summary>
		[AccessModifiable()]
		[Category("Secondary")]
		[Description("Status the car starts with in Be The Cop.")]
		public eCarStatus CopModeDefaultStatus { get => (eCarStatus)this.GetS32(0x540); set => this.SetS32(0x540, (int)value); }

		/// <summary>
		/// Weight of picking the car at random, by race location.
		/// </summary>
		[Category("Secondary")]
		[Description("Weight of picking the car at random, by race location.")]
		public ValueList RandomPickWeights => this.Floats(0x520, 5);

		/// <summary>
		/// Number of skins in the skin list.
		/// </summary>
		[AccessModifiable()]
		[Category("Secondary")]
		[Description("Number of skins in the skin list.")]
		public sbyte NumAvailableSkins { get => this.GetS8(0xE5); set => this.SetS8(0xE5, value); }

		/// <summary>
		/// Skin numbers the car offers, NumAvailableSkins of them.
		/// </summary>
		[Category("Secondary")]
		[Description("Skin numbers the car offers, NumAvailableSkins of them.")]
		public ValueList AvailableSkins => this.Bytes(0x544, 16);

		/// <summary>
		/// Skin number shown first.
		/// </summary>
		[AccessModifiable()]
		[Category("Secondary")]
		[Description("Skin number shown first.")]
		public int DefaultSkinNumber { get => this.GetS32(0x554); set => this.SetS32(0x554, value); }

		/// <summary>
		/// Number of camera views; 0 uses the first car type's views.
		/// </summary>
		[AccessModifiable()]
		[Category("Secondary")]
		[Description("Number of camera views; 0 uses the first car type's views.")]
		public int NumCameras { get => this.GetS32(0x3C0); set => this.SetS32(0x3C0, value); }

		/// <summary>
		/// Number of camera views in split screen.
		/// </summary>
		[AccessModifiable()]
		[Category("Secondary")]
		[Description("Number of camera views in split screen.")]
		public int NumSplitScreenCameras { get => this.GetS32(0x3C4); set => this.SetS32(0x3C4, value); }

		/// <summary>
		/// Center of gravity, X: front and rear weight split.
		/// </summary>
		[AccessModifiable()]
		[Category("Physics")]
		[Description("Center of gravity, X: front and rear weight split.")]
		public float CenterOfGravityX { get => this.GetF32(0x110); set => this.SetF32(0x110, value); }

		/// <summary>
		/// Center of gravity, Y.
		/// </summary>
		[AccessModifiable()]
		[Category("Physics")]
		[Description("Center of gravity, Y.")]
		public float CenterOfGravityY { get => this.GetF32(0x114); set => this.SetF32(0x114, value); }

		/// <summary>
		/// Center of gravity, Z.
		/// </summary>
		[AccessModifiable()]
		[Category("Physics")]
		[Description("Center of gravity, Z.")]
		public float CenterOfGravityZ { get => this.GetF32(0x118); set => this.SetF32(0x118, value); }

		/// <summary>
		/// Center of gravity, W; 1 on every car.
		/// </summary>
		[AccessModifiable()]
		[Category("Physics")]
		[Description("Center of gravity, W; 1 on every car.")]
		public float CenterOfGravityW { get => this.GetF32(0x11C); set => this.SetF32(0x11C, value); }

		/// <summary>
		/// Offset added to the car position in in-game cinematics, X.
		/// </summary>
		[AccessModifiable()]
		[Category("Physics")]
		[Description("Offset added to the car position in in-game cinematics, X.")]
		public float NisCarOffsetX { get => this.GetF32(0xF0); set => this.SetF32(0xF0, value); }

		/// <summary>
		/// Offset added to the car position in in-game cinematics, Y.
		/// </summary>
		[AccessModifiable()]
		[Category("Physics")]
		[Description("Offset added to the car position in in-game cinematics, Y.")]
		public float NisCarOffsetY { get => this.GetF32(0xF4); set => this.SetF32(0xF4, value); }

		/// <summary>
		/// Offset added to the car position in in-game cinematics, Z.
		/// </summary>
		[AccessModifiable()]
		[Category("Physics")]
		[Description("Offset added to the car position in in-game cinematics, Z.")]
		public float NisCarOffsetZ { get => this.GetF32(0xF8); set => this.SetF32(0xF8, value); }

		/// <summary>
		/// Offset added to the car position in in-game cinematics, W.
		/// </summary>
		[AccessModifiable()]
		[Category("Physics")]
		[Description("Offset added to the car position in in-game cinematics, W.")]
		public float NisCarOffsetW { get => this.GetF32(0xFC); set => this.SetF32(0xFC, value); }

		/// <summary>
		/// 0 on most cars; 1.92, 2.0 and 2.16 on a few. No reader found.
		/// </summary>
		[AccessModifiable()]
		[Category("Unknown")]
		[Description("0 on most cars; 1.92, 2.0 and 2.16 on a few. No reader found.")]
		public float Unknown0E0 { get => this.GetF32(0xE0); set => this.SetF32(0xE0, value); }

		/// <summary>
		/// No reader found.
		/// </summary>
		[Category("Unknown")]
		[Description("No reader found.")]
		public ValueList Unknown100 => this.Floats(0x100, 4);

		/// <summary>
		/// 0 in vanilla.
		/// </summary>
		[Browsable(false)]
		[Category("Unused")]
		[Description("0 in vanilla.")]
		public ValueList Padding0E8 => this.Bytes(0xE8, 8);

		/// <summary>
		/// 0 in vanilla.
		/// </summary>
		[Browsable(false)]
		[Category("Unused")]
		[Description("0 in vanilla.")]
		public ValueList Padding3C8 => this.Ints(0x3C8, 2);

		/// <summary>
		/// Filled in by the game at runtime; 0 in the file.
		/// </summary>
		[AccessModifiable()]
		[Category("Unused")]
		[Description("Filled in by the game at runtime; 0 in the file.")]
		public uint CarLanguageInfoPtr { get => this.GetU32(0x558); set => this.SetU32(0x558, value); }

		/// <summary>
		/// 0 in vanilla.
		/// </summary>
		[Browsable(false)]
		[Category("Unused")]
		[Description("0 in vanilla.")]
		public uint Padding55C { get => this.GetU32(0x55C); set => this.SetU32(0x55C, value); }

		/// <summary>
		/// Front left wheel.
		/// </summary>
		[Browsable(false)]
		[Expandable("Wheels")]
		public WheelInfo WHEEL_FRONT_LEFT => this.View<WheelInfo>(0x120, "WHEEL_FRONT_LEFT");

		/// <summary>
		/// Front right wheel.
		/// </summary>
		[Browsable(false)]
		[Expandable("Wheels")]
		public WheelInfo WHEEL_FRONT_RIGHT => this.View<WheelInfo>(0x140, "WHEEL_FRONT_RIGHT");

		/// <summary>
		/// Rear right wheel.
		/// </summary>
		[Browsable(false)]
		[Expandable("Wheels")]
		public WheelInfo WHEEL_REAR_RIGHT => this.View<WheelInfo>(0x160, "WHEEL_REAR_RIGHT");

		/// <summary>
		/// Rear left wheel.
		/// </summary>
		[Browsable(false)]
		[Expandable("Wheels")]
		public WheelInfo WHEEL_REAR_LEFT => this.View<WheelInfo>(0x180, "WHEEL_REAR_LEFT");

		/// <summary>
		/// Front tires.
		/// </summary>
		[Browsable(false)]
		[Expandable("Tire")]
		public TireInfo TIRE_FRONT => this.View<TireInfo>(0x1A0, "TIRE_FRONT");

		/// <summary>
		/// Rear tires.
		/// </summary>
		[Browsable(false)]
		[Expandable("Tire")]
		public TireInfo TIRE_REAR => this.View<TireInfo>(0x1C0, "TIRE_REAR");

		/// <summary>
		/// Mass, size and inertia.
		/// </summary>
		[Browsable(false)]
		[Expandable("Body")]
		public RigidBodyInfo BODY => this.View<RigidBodyInfo>(0x1E0, "BODY");

		/// <summary>
		/// Front suspension.
		/// </summary>
		[Browsable(false)]
		[Expandable("Suspension")]
		public SuspensionInfo SUSPENSION_FRONT => this.View<SuspensionInfo>(0x230, "SUSPENSION_FRONT");

		/// <summary>
		/// Rear suspension.
		/// </summary>
		[Browsable(false)]
		[Expandable("Suspension")]
		public SuspensionInfo SUSPENSION_REAR => this.View<SuspensionInfo>(0x250, "SUSPENSION_REAR");

		/// <summary>
		/// Clutch, final drives and gears.
		/// </summary>
		[Browsable(false)]
		[Expandable("Transmission")]
		public DriveTrainInfo TRANSMISSION => this.View<DriveTrainInfo>(0x270, "TRANSMISSION");

		/// <summary>
		/// RPM, inertia and torque.
		/// </summary>
		[Browsable(false)]
		[Expandable("Engine")]
		public EngineInfo ENGINE => this.View<EngineInfo>(0x2B0, "ENGINE");

		/// <summary>
		/// Drag and downforce.
		/// </summary>
		[Browsable(false)]
		[Expandable("Aero")]
		public AeroInfo AERO => this.View<AeroInfo>(0x2F0, "AERO");

		/// <summary>
		/// Steering, brakes, yaw and top speed.
		/// </summary>
		[Browsable(false)]
		[Expandable("Brake")]
		public ControlInfo BRAKE => this.View<ControlInfo>(0x300, "BRAKE");

		/// <summary>
		/// Engine sound.
		/// </summary>
		[Browsable(false)]
		[Expandable("EngineAudio")]
		public EngineAudioInfo ENGINE_AUDIO => this.View<EngineAudioInfo>(0x330, "ENGINE_AUDIO");

		/// <summary>
		/// Camera view 1; NumCameras of them are used.
		/// </summary>
		[Browsable(false)]
		[Expandable("Cameras")]
		public Camera CAMERA_1 => this.View<Camera>(0x3D0, "CAMERA_1");

		/// <summary>
		/// Camera view 2; NumCameras of them are used.
		/// </summary>
		[Browsable(false)]
		[Expandable("Cameras")]
		public Camera CAMERA_2 => this.View<Camera>(0x3F0, "CAMERA_2");

		/// <summary>
		/// Camera view 3; NumCameras of them are used.
		/// </summary>
		[Browsable(false)]
		[Expandable("Cameras")]
		public Camera CAMERA_3 => this.View<Camera>(0x410, "CAMERA_3");

		/// <summary>
		/// Camera view 4; NumCameras of them are used.
		/// </summary>
		[Browsable(false)]
		[Expandable("Cameras")]
		public Camera CAMERA_4 => this.View<Camera>(0x430, "CAMERA_4");

		/// <summary>
		/// Camera view 1 in split screen; NumSplitScreenCameras of them are used.
		/// </summary>
		[Browsable(false)]
		[Expandable("SplitScreenCameras")]
		public Camera SPLIT_SCREEN_CAMERA_1 => this.View<Camera>(0x450, "SPLIT_SCREEN_CAMERA_1");

		/// <summary>
		/// Camera view 2 in split screen; NumSplitScreenCameras of them are used.
		/// </summary>
		[Browsable(false)]
		[Expandable("SplitScreenCameras")]
		public Camera SPLIT_SCREEN_CAMERA_2 => this.View<Camera>(0x470, "SPLIT_SCREEN_CAMERA_2");

		/// <summary>
		/// Camera view 3 in split screen; NumSplitScreenCameras of them are used.
		/// </summary>
		[Browsable(false)]
		[Expandable("SplitScreenCameras")]
		public Camera SPLIT_SCREEN_CAMERA_3 => this.View<Camera>(0x490, "SPLIT_SCREEN_CAMERA_3");

		/// <summary>
		/// Camera view 4 in split screen; NumSplitScreenCameras of them are used.
		/// </summary>
		[Browsable(false)]
		[Expandable("SplitScreenCameras")]
		public Camera SPLIT_SCREEN_CAMERA_4 => this.View<Camera>(0x4B0, "SPLIT_SCREEN_CAMERA_4");

		/// <summary>
		/// Tachometer and speedometer of the HUD.
		/// </summary>
		[Browsable(false)]
		[Expandable("HUD")]
		public CarHudInfo HUD_INFO => this.View<CarHudInfo>(0x4D0, "HUD_INFO");


		internal override string NameFromData(int index) => this.GetString(0x00, 0x20);

		/// <inheritdoc/>
		protected override void OnRename(string name) => this.SetString(0x00, 0x20, name);

	}
}
