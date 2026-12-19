using CoreExtensions.Conversions;
using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Support.Shared.Parts.CarParts;
using Nikki.Support.Shared.Parts.PhysicsParts;
using Nikki.Support.Underground2.Framework;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.Underground2.Class
{
    /// <summary>
    /// <see cref="CarTypeInfo"/> is a collection of settings related to a car's basic information.
    /// UG2 layout (0x890): names 0x000, CompleatCarPhysicsInfo 0x110 (base physics, Junkman, weight reduction, transmission x3, engine x3, then one level of every other upgrade), CarCameraInfo 0x720 (6 + 6 cameras), CarHudInfo 0x7F0, tail 0x840.
    /// </summary>
    public class CarTypeInfo : Shared.Class.CarTypeInfo
    {
        #region Fields

        private string _collection_name;

        /// <summary>
        /// Maximum length of the CollectionName.
        /// </summary>
        public const int MaxCNameLength = 0xD;

        /// <summary>
        /// Offset of the CollectionName in the data.
        /// </summary>
        public const int CNameOffsetAt = 0;

        /// <summary>
        /// Base size of a unit collection.
        /// </summary>
        public const int BaseClassSize = 0x890;

        #endregion

        #region Properties

        /// <summary>
        /// Game to which the class belongs to.
        /// </summary>
        [Browsable(false)]
        public override GameINT GameINT => GameINT.Underground2;

        /// <summary>
        /// Game string to which the class belongs to.
        /// </summary>
        [Browsable(false)]
        public override string GameSTR => GameINT.Underground2.ToString();

        /// <summary>
        /// Manager to which the class belongs to.
        /// </summary>
        [Browsable(false)]
        public CarTypeInfoManager Manager { get; set; }

        /// <summary>
        /// Collection name of the variable.
        /// </summary>
        [AccessModifiable()]
        [Category("Main")]
        public override string CollectionName
        {
            get => this._collection_name;
            set
            {
                this.Manager?.CreationCheck(value);
                this._collection_name = value;
            }
        }

        /// <summary>
        /// Binary memory hash of the collection name.
        /// </summary>
        [Category("Main")]
        [TypeConverter(typeof(HexConverter))]
        public override uint BinKey => this._collection_name.BinHash();

        /// <summary>
        /// Vault memory hash of the collection name.
        /// </summary>
        [Category("Main")]
        [TypeConverter(typeof(HexConverter))]
        public override uint VltKey => this._collection_name.VltHash();

        /// <summary>
        /// Type of the car: its place in the list, from 0. It is set when saving.
        /// </summary>
        [ReadOnly(true)]
        [Category("Primary")]
        [Description("Type of the car: its place in the list, from 0. It is set when saving.")]
        public int Type => this.Manager == null ? -1 : this.Manager.IndexOf(this);

        /// <summary>
        /// Manufacturer name of the <see cref="CarTypeInfo"/>.
        /// </summary>
        [AccessModifiable()]
        [MemoryCastable()]
        [Category("Primary")]
        public override string ManufacturerName { get; set; }

        /// <summary>
        /// Default base paint of the <see cref="CarTypeInfo"/>.
        /// </summary>
        [AccessModifiable()]
        [MemoryCastable()]
        [Category("Primary")]
        public override string DefaultBasePaint { get; set; } = String.Empty;

        /// <summary>
        /// MaxInstances, slot 1.
        /// </summary>
        [AccessModifiable()]
        [StaticModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public byte MaxInstances1 { get; set; }

        /// <summary>
        /// MaxInstances, slot 2.
        /// </summary>
        [AccessModifiable()]
        [StaticModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public byte MaxInstances2 { get; set; }

        /// <summary>
        /// MaxInstances, slot 3.
        /// </summary>
        [AccessModifiable()]
        [StaticModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public byte MaxInstances3 { get; set; }

        /// <summary>
        /// MaxInstances, slot 4.
        /// </summary>
        [AccessModifiable()]
        [StaticModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public byte MaxInstances4 { get; set; }

        /// <summary>
        /// MaxInstances, slot 5.
        /// </summary>
        [AccessModifiable()]
        [StaticModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public byte MaxInstances5 { get; set; }

        /// <summary>
        /// KeepLoaded, slot 1.
        /// </summary>
        [AccessModifiable()]
        [StaticModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public byte KeepLoaded1 { get; set; }

        /// <summary>
        /// KeepLoaded, slot 2.
        /// </summary>
        [AccessModifiable()]
        [StaticModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public byte KeepLoaded2 { get; set; }

        /// <summary>
        /// KeepLoaded, slot 3.
        /// </summary>
        [AccessModifiable()]
        [StaticModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public byte KeepLoaded3 { get; set; }

        /// <summary>
        /// KeepLoaded, slot 4.
        /// </summary>
        [AccessModifiable()]
        [StaticModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public byte KeepLoaded4 { get; set; }

        /// <summary>
        /// KeepLoaded, slot 5.
        /// </summary>
        [AccessModifiable()]
        [StaticModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public byte KeepLoaded5 { get; set; }

        /// <summary>
        /// Second default base paint of the <see cref="CarTypeInfo"/>.
        /// </summary>
        [AccessModifiable()]
        [MemoryCastable()]
        [Category("Primary")]
        public string DefaultBasePaint2 { get; set; } = String.Empty;

        /// <summary>
        /// Defines whether the car is an SUV.
        /// </summary>
        [AccessModifiable()]
        [MemoryCastable()]
        [Category("Primary")]
        public eBoolean IsSUV { get; set; }

        /// <summary>
        /// Cost of the car.
        /// </summary>
        [AccessModifiable()]
        [StaticModifiable()]
        [MemoryCastable()]
        [Category("Primary")]
        public int Cost { get; set; }

        /// <summary>
        /// Unlock requirement. 0 makes the car selectable without an unlock check; also the first key when sorting the car list.
        /// </summary>
        [AccessModifiable()]
        [StaticModifiable()]
        [MemoryCastable()]
        [Category("Primary")]
        public short UnlockRequired { get; set; }

        /// <summary>
        /// Unknown short at 0x84A, 0 in retail data. No code reads it.
        /// </summary>
        [AccessModifiable()]
        [StaticModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public short Unknown84A { get; set; }

        /// <summary>
        /// Unknown int at 0x878, 0 in retail data. No code reads it.
        /// </summary>
        [AccessModifiable()]
        [StaticModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public int Unknown878 { get; set; }

        /// <summary>
        /// Center of gravity, X (CarPhysicsInfo.CenterOfGravity).
        /// </summary>
        [AccessModifiable()]
        [StaticModifiable()]
        [MemoryCastable()]
        [Category("Physics")]
        public float CenterOfGravityX { get; set; }

        /// <summary>
        /// Center of gravity, Y (CarPhysicsInfo.CenterOfGravity).
        /// </summary>
        [AccessModifiable()]
        [StaticModifiable()]
        [MemoryCastable()]
        [Category("Physics")]
        public float CenterOfGravityY { get; set; }

        /// <summary>
        /// Center of gravity, Z (CarPhysicsInfo.CenterOfGravity).
        /// </summary>
        [AccessModifiable()]
        [StaticModifiable()]
        [MemoryCastable()]
        [Category("Physics")]
        public float CenterOfGravityZ { get; set; }

        /// <summary>
        /// Number of player cameras (CarCameraInfo.NumPlayerCameraInfos). Read-only: shown, but not editable or scriptable.
        /// </summary>
        [ReadOnly(true)]
        [MemoryCastable()]
        [Category("Secondary")]
        public int NumPlayerCameras { get; set; }

        /// <summary>
        /// Number of AI cameras (CarCameraInfo.NumAICameraInfos). Read-only: shown, but not editable or scriptable.
        /// </summary>
        [ReadOnly(true)]
        [MemoryCastable()]
        [Category("Secondary")]
        public int NumAICameras { get; set; }

        /// <summary>
        /// Car skin 1.
        /// </summary>
        [Browsable(false)]
        [Expandable("CarSkins")]
        public CarSkin CARSKIN01 { get; }

        /// <summary>
        /// Car skin 2.
        /// </summary>
        [Browsable(false)]
        [Expandable("CarSkins")]
        public CarSkin CARSKIN02 { get; }

        /// <summary>
        /// Car skin 3.
        /// </summary>
        [Browsable(false)]
        [Expandable("CarSkins")]
        public CarSkin CARSKIN03 { get; }

        /// <summary>
        /// Car skin 4.
        /// </summary>
        [Browsable(false)]
        [Expandable("CarSkins")]
        public CarSkin CARSKIN04 { get; }

        /// <summary>
        /// Car skin 5.
        /// </summary>
        [Browsable(false)]
        [Expandable("CarSkins")]
        public CarSkin CARSKIN05 { get; }

        /// <summary>
        /// Car skin 6.
        /// </summary>
        [Browsable(false)]
        [Expandable("CarSkins")]
        public CarSkin CARSKIN06 { get; }

        /// <summary>
        /// Car skin 7.
        /// </summary>
        [Browsable(false)]
        [Expandable("CarSkins")]
        public CarSkin CARSKIN07 { get; }

        /// <summary>
        /// Car skin 8.
        /// </summary>
        [Browsable(false)]
        [Expandable("CarSkins")]
        public CarSkin CARSKIN08 { get; }

        /// <summary>
        /// Car skin 9.
        /// </summary>
        [Browsable(false)]
        [Expandable("CarSkins")]
        public CarSkin CARSKIN09 { get; }

        /// <summary>
        /// Car skin 10.
        /// </summary>
        [Browsable(false)]
        [Expandable("CarSkins")]
        public CarSkin CARSKIN10 { get; }

        /// <summary>
        /// Front left wheel (CarPhysicsInfo.Wheels[0]).
        /// </summary>
        [Browsable(false)]
        [Expandable("Wheels")]
        public WheelInfo WHEEL_FRONT_LEFT { get; }

        /// <summary>
        /// Front right wheel (CarPhysicsInfo.Wheels[1]).
        /// </summary>
        [Browsable(false)]
        [Expandable("Wheels")]
        public WheelInfo WHEEL_FRONT_RIGHT { get; }

        /// <summary>
        /// Rear right wheel (CarPhysicsInfo.Wheels[2]).
        /// </summary>
        [Browsable(false)]
        [Expandable("Wheels")]
        public WheelInfo WHEEL_REAR_RIGHT { get; }

        /// <summary>
        /// Rear left wheel (CarPhysicsInfo.Wheels[3]).
        /// </summary>
        [Browsable(false)]
        [Expandable("Wheels")]
        public WheelInfo WHEEL_REAR_LEFT { get; }

        /// <summary>
        /// Front tires (CarPhysicsInfo.Tires[0]).
        /// </summary>
        [Browsable(false)]
        [Expandable("Tire")]
        public TireInfo TIRE_FRONT { get; }

        /// <summary>
        /// Rear tires (CarPhysicsInfo.Tires[1]).
        /// </summary>
        [Browsable(false)]
        [Expandable("Tire")]
        public TireInfo TIRE_REAR { get; }

        /// <summary>
        /// Mass, size and inertia (CarPhysicsInfo.Body).
        /// </summary>
        [Browsable(false)]
        [Expandable("Body")]
        public RigidBodyInfo BODY { get; }

        /// <summary>
        /// Front suspension (CarPhysicsInfo.Suspension[0]).
        /// </summary>
        [Browsable(false)]
        [Expandable("Suspension")]
        public SuspensionInfo SUSPENSION_FRONT { get; }

        /// <summary>
        /// Rear suspension (CarPhysicsInfo.Suspension[1]).
        /// </summary>
        [Browsable(false)]
        [Expandable("Suspension")]
        public SuspensionInfo SUSPENSION_REAR { get; }

        /// <summary>
        /// Gearbox and drivetrain (CarPhysicsInfo.DriveTrain).
        /// </summary>
        [Browsable(false)]
        [Expandable("Transmission")]
        public DriveTrainInfo TRANSMISSION { get; }

        /// <summary>
        /// Engine (CarPhysicsInfo.Engine).
        /// </summary>
        [Browsable(false)]
        [Expandable("Engine")]
        public EngineInfo ENGINE { get; }

        /// <summary>
        /// Aerodynamics (CarPhysicsInfo.Aero).
        /// </summary>
        [Browsable(false)]
        [Expandable("Aero")]
        public AeroInfo AERO { get; }

        /// <summary>
        /// Steering, brakes and stability (CarPhysicsInfo.Control).
        /// </summary>
        [Browsable(false)]
        [Expandable("Brake")]
        public ControlInfo BRAKE { get; }

        /// <summary>
        /// Nitrous (CarPhysicsInfo.Nitrous).
        /// </summary>
        [Browsable(false)]
        [Expandable("Nitrous")]
        public NitrousInfo NITROUS { get; }

        /// <summary>
        /// Junkman upgrade (CompleatCarPhysicsInfo.JunkmanUpgrades).
        /// </summary>
        [Browsable(false)]
        [Expandable("JunkmanUpgrade")]
        public JunkmanUpgradeInfo JUNKMAN_UPGRADE { get; }

        /// <summary>
        /// Weight reduction upgrade.
        /// </summary>
        [Browsable(false)]
        [Expandable("WeightReductionUpgrade")]
        public WeightReductionUpgradeInfo WEIGHT_REDUCTION_UPGRADE { get; }

        /// <summary>
        /// Transmission upgrade, street level.
        /// </summary>
        [Browsable(false)]
        [Expandable("TransmissionUpgrade")]
        public DriveTrainInfo TRANSMISSION_UPGRADE_STREET { get; }

        /// <summary>
        /// Transmission upgrade, pro level.
        /// </summary>
        [Browsable(false)]
        [Expandable("TransmissionUpgrade")]
        public DriveTrainInfo TRANSMISSION_UPGRADE_PRO { get; }

        /// <summary>
        /// Transmission upgrade, extreme level.
        /// </summary>
        [Browsable(false)]
        [Expandable("TransmissionUpgrade")]
        public DriveTrainInfo TRANSMISSION_UPGRADE_EXTREME { get; }

        /// <summary>
        /// Engine upgrade, street level.
        /// </summary>
        [Browsable(false)]
        [Expandable("EngineUpgrade")]
        public EngineUpgradeInfo ENGINE_UPGRADE_STREET { get; }

        /// <summary>
        /// Engine upgrade, pro level.
        /// </summary>
        [Browsable(false)]
        [Expandable("EngineUpgrade")]
        public EngineUpgradeInfo ENGINE_UPGRADE_PRO { get; }

        /// <summary>
        /// Engine upgrade, extreme level.
        /// </summary>
        [Browsable(false)]
        [Expandable("EngineUpgrade")]
        public EngineUpgradeInfo ENGINE_UPGRADE_EXTREME { get; }

        /// <summary>
        /// ECU upgrade.
        /// </summary>
        [Browsable(false)]
        [Expandable("ECUUpgrade")]
        public EngineUpgradeInfo ECU_UPGRADE { get; }

        /// <summary>
        /// Turbo upgrade.
        /// </summary>
        [Browsable(false)]
        [Expandable("TurboUpgrade")]
        public TurboUpgradeInfo TURBO_UPGRADE { get; }

        /// <summary>
        /// Tire upgrade, front tires.
        /// </summary>
        [Browsable(false)]
        [Expandable("TireUpgrade")]
        public TireInfo TIRE_UPGRADE_FRONT { get; }

        /// <summary>
        /// Tire upgrade, rear tires.
        /// </summary>
        [Browsable(false)]
        [Expandable("TireUpgrade")]
        public TireInfo TIRE_UPGRADE_REAR { get; }

        /// <summary>
        /// Nitrous upgrade.
        /// </summary>
        [Browsable(false)]
        [Expandable("NitrousUpgrade")]
        public NitrousInfo NITROUS_UPGRADE { get; }

        /// <summary>
        /// Spoiler upgrade.
        /// </summary>
        [Browsable(false)]
        [Expandable("SpoilerUpgrade")]
        public AeroUpgradeInfo SPOILER_UPGRADE { get; }

        /// <summary>
        /// Ground effects upgrade.
        /// </summary>
        [Browsable(false)]
        [Expandable("GroundEffectsUpgrade")]
        public AeroUpgradeInfo GROUND_EFFECTS_UPGRADE { get; }

        /// <summary>
        /// Brake upgrade.
        /// </summary>
        [Browsable(false)]
        [Expandable("BrakeUpgrade")]
        public BrakeUpgradeInfo BRAKE_UPGRADE { get; }

        /// <summary>
        /// Suspension upgrade, front.
        /// </summary>
        [Browsable(false)]
        [Expandable("SuspensionUpgrade")]
        public SuspensionInfo SUSPENSION_UPGRADE_FRONT { get; }

        /// <summary>
        /// Suspension upgrade, rear.
        /// </summary>
        [Browsable(false)]
        [Expandable("SuspensionUpgrade")]
        public SuspensionInfo SUSPENSION_UPGRADE_REAR { get; }

        /// <summary>
        /// Suspension upgrade, lowering.
        /// </summary>
        [Browsable(false)]
        [Expandable("SuspensionUpgrade")]
        public SuspensionLoweringInfo SUSPENSION_UPGRADE_LOWERING { get; }

        /// <summary>
        /// Player camera far.
        /// </summary>
        [Browsable(false)]
        [Expandable("PlayerCamera")]
        public Camera PLAYER_CAMERA_FAR { get; }

        /// <summary>
        /// Player camera close.
        /// </summary>
        [Browsable(false)]
        [Expandable("PlayerCamera")]
        public Camera PLAYER_CAMERA_CLOSE { get; }

        /// <summary>
        /// Player camera bumper.
        /// </summary>
        [Browsable(false)]
        [Expandable("PlayerCamera")]
        public Camera PLAYER_CAMERA_BUMPER { get; }

        /// <summary>
        /// Player camera driver.
        /// </summary>
        [Browsable(false)]
        [Expandable("PlayerCamera")]
        public Camera PLAYER_CAMERA_DRIVER { get; }

        /// <summary>
        /// Player camera hood.
        /// </summary>
        [Browsable(false)]
        [Expandable("PlayerCamera")]
        public Camera PLAYER_CAMERA_HOOD { get; }

        /// <summary>
        /// Player camera drift.
        /// </summary>
        [Browsable(false)]
        [Expandable("PlayerCamera")]
        public Camera PLAYER_CAMERA_DRIFT { get; }

        /// <summary>
        /// AI camera far.
        /// </summary>
        [Browsable(false)]
        [Expandable("AICamera")]
        public Camera AI_CAMERA_FAR { get; }

        /// <summary>
        /// AI camera close.
        /// </summary>
        [Browsable(false)]
        [Expandable("AICamera")]
        public Camera AI_CAMERA_CLOSE { get; }

        /// <summary>
        /// AI camera bumper.
        /// </summary>
        [Browsable(false)]
        [Expandable("AICamera")]
        public Camera AI_CAMERA_BUMPER { get; }

        /// <summary>
        /// AI camera driver.
        /// </summary>
        [Browsable(false)]
        [Expandable("AICamera")]
        public Camera AI_CAMERA_DRIVER { get; }

        /// <summary>
        /// AI camera hood.
        /// </summary>
        [Browsable(false)]
        [Expandable("AICamera")]
        public Camera AI_CAMERA_HOOD { get; }

        /// <summary>
        /// AI camera drift.
        /// </summary>
        [Browsable(false)]
        [Expandable("AICamera")]
        public Camera AI_CAMERA_DRIFT { get; }

        /// <summary>
        /// Tachometer layout (CarHudInfo).
        /// </summary>
        [Browsable(false)]
        [Expandable("HUD")]
        public CarHudInfo HUD_INFO { get; }

        #endregion

        #region Main

        /// <summary>
        /// Initializes new instance of <see cref="CarTypeInfo"/>.
        /// </summary>
        public CarTypeInfo()
        {
            this.CARSKIN01 = new CarSkin();
            this.CARSKIN02 = new CarSkin();
            this.CARSKIN03 = new CarSkin();
            this.CARSKIN04 = new CarSkin();
            this.CARSKIN05 = new CarSkin();
            this.CARSKIN06 = new CarSkin();
            this.CARSKIN07 = new CarSkin();
            this.CARSKIN08 = new CarSkin();
            this.CARSKIN09 = new CarSkin();
            this.CARSKIN10 = new CarSkin();
            this.WHEEL_FRONT_LEFT = new WheelInfo();
            this.WHEEL_FRONT_RIGHT = new WheelInfo();
            this.WHEEL_REAR_RIGHT = new WheelInfo();
            this.WHEEL_REAR_LEFT = new WheelInfo();
            this.TIRE_FRONT = new TireInfo();
            this.TIRE_REAR = new TireInfo();
            this.BODY = new RigidBodyInfo();
            this.SUSPENSION_FRONT = new SuspensionInfo();
            this.SUSPENSION_REAR = new SuspensionInfo();
            this.TRANSMISSION = new DriveTrainInfo();
            this.ENGINE = new EngineInfo();
            this.AERO = new AeroInfo();
            this.BRAKE = new ControlInfo();
            this.NITROUS = new NitrousInfo();
            this.JUNKMAN_UPGRADE = new JunkmanUpgradeInfo();
            this.WEIGHT_REDUCTION_UPGRADE = new WeightReductionUpgradeInfo();
            this.TRANSMISSION_UPGRADE_STREET = new DriveTrainInfo();
            this.TRANSMISSION_UPGRADE_PRO = new DriveTrainInfo();
            this.TRANSMISSION_UPGRADE_EXTREME = new DriveTrainInfo();
            this.ENGINE_UPGRADE_STREET = new EngineUpgradeInfo();
            this.ENGINE_UPGRADE_PRO = new EngineUpgradeInfo();
            this.ENGINE_UPGRADE_EXTREME = new EngineUpgradeInfo();
            this.ECU_UPGRADE = new EngineUpgradeInfo();
            this.TURBO_UPGRADE = new TurboUpgradeInfo();
            this.TIRE_UPGRADE_FRONT = new TireInfo();
            this.TIRE_UPGRADE_REAR = new TireInfo();
            this.NITROUS_UPGRADE = new NitrousInfo();
            this.SPOILER_UPGRADE = new AeroUpgradeInfo();
            this.GROUND_EFFECTS_UPGRADE = new AeroUpgradeInfo();
            this.BRAKE_UPGRADE = new BrakeUpgradeInfo();
            this.SUSPENSION_UPGRADE_FRONT = new SuspensionInfo();
            this.SUSPENSION_UPGRADE_REAR = new SuspensionInfo();
            this.SUSPENSION_UPGRADE_LOWERING = new SuspensionLoweringInfo();
            this.PLAYER_CAMERA_FAR = new Camera() { Type = Camera.CameraType.FAR };
            this.PLAYER_CAMERA_CLOSE = new Camera() { Type = Camera.CameraType.CLOSE };
            this.PLAYER_CAMERA_BUMPER = new Camera() { Type = Camera.CameraType.BUMPER };
            this.PLAYER_CAMERA_DRIVER = new Camera() { Type = Camera.CameraType.DRIVER };
            this.PLAYER_CAMERA_HOOD = new Camera() { Type = Camera.CameraType.HOOD };
            this.PLAYER_CAMERA_DRIFT = new Camera() { Type = Camera.CameraType.DRIFT };
            this.AI_CAMERA_FAR = new Camera() { Type = Camera.CameraType.FAR };
            this.AI_CAMERA_CLOSE = new Camera() { Type = Camera.CameraType.CLOSE };
            this.AI_CAMERA_BUMPER = new Camera() { Type = Camera.CameraType.BUMPER };
            this.AI_CAMERA_DRIVER = new Camera() { Type = Camera.CameraType.DRIVER };
            this.AI_CAMERA_HOOD = new Camera() { Type = Camera.CameraType.HOOD };
            this.AI_CAMERA_DRIFT = new Camera() { Type = Camera.CameraType.DRIFT };
            this.HUD_INFO = new CarHudInfo();
            this.WHEEL_FRONT_LEFT.WheelNumber = 0;
            this.WHEEL_FRONT_RIGHT.WheelNumber = 1;
            this.WHEEL_REAR_RIGHT.WheelNumber = 2;
            this.WHEEL_REAR_LEFT.WheelNumber = 3;
        }

        /// <summary>
        /// Initializes new instance of <see cref="CarTypeInfo"/>.
        /// </summary>
        /// <param name="CName">CollectionName of the new instance.</param>
        /// <param name="manager"><see cref="CarTypeInfoManager"/> to which this instance belongs to.</param>
        public CarTypeInfo(string CName, CarTypeInfoManager manager) : this()
        {
            this.Manager = manager;
            this.CollectionName = CName;
            this.ManufacturerName = "GENERIC";
            this.WhatGame = 2;
            this.WheelOuterRadius = 26;
            this.WheelInnerRadiusMin = 17;
            this.WheelInnerRadiusMax = 20;
            this.DefaultSkinNumber = 1;
            this.NumPlayerCameras = 6;
            this.NumAICameras = 6;
            this.IsSkinnable = eBoolean.True;
            this.HUD_INFO.NeedleStartAngle = 7;
            this.HUD_INFO.NeedleEndAngle = 275;
            this.HUD_INFO.NeedleStartAngleAlt = -43;
            this.HUD_INFO.NeedleEndAngleAlt = 43;
            this.HUD_INFO.Unknown18 = 7000;
            this.HUD_INFO.Unknown1C1 = 64;
            this.HUD_INFO.Unknown1C2 = 64;
            this.HUD_INFO.Unknown20_1 = 53;
            this.HUD_INFO.Unknown20_2 = 300;
            this.HUD_INFO.Unknown20_3 = 53;
            this.HUD_INFO.Unknown20_4 = 299;
            this.HUD_INFO.Unknown20_6 = 220;
            this.HUD_INFO.Unknown20_8 = 360;
            this.HUD_INFO.Unknown40_1 = 64;
            this.HUD_INFO.Unknown40_2 = 64;
            this.HUD_INFO.Unknown40_3 = 115;
            this.HUD_INFO.Unknown40_5 = 91;
            CName.BinHash();
        }

        /// <summary>
        /// Initializes new instance of <see cref="CarTypeInfo"/>.
        /// </summary>
        /// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
        /// <param name="manager"><see cref="CarTypeInfoManager"/> to which this instance belongs to.</param>
        public CarTypeInfo(BinaryReader br, CarTypeInfoManager manager) : this()
        {
            this.Manager = manager;
            this.Disassemble(br);
            this.CollectionName.BinHash();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Assembles <see cref="CarTypeInfo"/> into a byte array.
        /// </summary>
        /// <param name="bw"><see cref="BinaryWriter"/> to write <see cref="CarTypeInfo"/> with.</param>
        public override void Assemble(BinaryWriter bw)
        {
            // Names
            bw.WriteNullTermUTF8(this._collection_name, 0x20);
            bw.WriteNullTermUTF8(this._collection_name, 0x20);
            bw.WriteNullTermUTF8(this.GeometryFileName, 0x20);
            bw.WriteNullTermUTF8(this.GeometryLZCFileName, 0x20);
            bw.WriteBytes(0, 0x40);
            bw.WriteNullTermUTF8(this.ManufacturerName, 0x10);

            // 0x0D0
            bw.Write(this.BinKey);
            bw.Write(this.HeadlightFOV);
            bw.Write(this.PadHighPerformance);
            bw.Write(this.NumAvailableSkinNumbers);
            bw.Write(this.WhatGame);
            bw.Write(this.ConvertibleFlag);
            bw.Write(this.WheelOuterRadius);
            bw.Write(this.WheelInnerRadiusMin);
            bw.Write(this.WheelInnerRadiusMax);
            bw.Write((byte)0);

            // 0x0E0
            bw.Write(this.HeadlightPositionX);
            bw.Write(this.HeadlightPositionY);
            bw.Write(this.HeadlightPositionZ);
            bw.Write(this.HeadlightPositionW);
            bw.Write(this.DriverRenderingOffsetX);
            bw.Write(this.DriverRenderingOffsetY);
            bw.Write(this.DriverRenderingOffsetZ);
            bw.Write(this.DriverRenderingOffsetW);
            bw.Write(this.SteeringWheelRenderingX);
            bw.Write(this.SteeringWheelRenderingY);
            bw.Write(this.SteeringWheelRenderingZ);
            bw.Write(this.SteeringWheelRenderingW);

            // 0x110 CompleatCarPhysicsInfo
            bw.Write(this.CenterOfGravityX);
            bw.Write(this.CenterOfGravityY);
            bw.Write(this.CenterOfGravityZ);
            bw.Write(0);
            this.WHEEL_FRONT_LEFT.Write(bw); // 0x120
            this.WHEEL_FRONT_RIGHT.Write(bw); // 0x150
            this.WHEEL_REAR_RIGHT.Write(bw); // 0x180
            this.WHEEL_REAR_LEFT.Write(bw); // 0x1B0
            this.TIRE_FRONT.Write(bw); // 0x1E0
            this.TIRE_REAR.Write(bw); // 0x200
            this.BODY.Write(bw); // 0x220
            this.SUSPENSION_FRONT.Write(bw); // 0x280
            this.SUSPENSION_REAR.Write(bw); // 0x2A0
            this.TRANSMISSION.Write(bw); // 0x2C0
            this.ENGINE.Write(bw); // 0x300
            this.AERO.Write(bw); // 0x370
            this.BRAKE.Write(bw); // 0x380
            this.NITROUS.Write(bw); // 0x3B0
            this.JUNKMAN_UPGRADE.Write(bw); // 0x3C0
            this.WEIGHT_REDUCTION_UPGRADE.Write(bw); // 0x450
            this.TRANSMISSION_UPGRADE_STREET.Write(bw); // 0x460
            this.TRANSMISSION_UPGRADE_PRO.Write(bw); // 0x4A0
            this.TRANSMISSION_UPGRADE_EXTREME.Write(bw); // 0x4E0
            this.ENGINE_UPGRADE_STREET.Write(bw); // 0x520
            this.ENGINE_UPGRADE_PRO.Write(bw); // 0x560
            this.ENGINE_UPGRADE_EXTREME.Write(bw); // 0x5A0
            this.ECU_UPGRADE.Write(bw); // 0x5E0
            this.TURBO_UPGRADE.Write(bw); // 0x620
            this.TIRE_UPGRADE_FRONT.Write(bw); // 0x650
            this.TIRE_UPGRADE_REAR.Write(bw); // 0x670
            this.NITROUS_UPGRADE.Write(bw); // 0x690
            this.SPOILER_UPGRADE.Write(bw); // 0x6A0
            this.GROUND_EFFECTS_UPGRADE.Write(bw); // 0x6B0
            this.BRAKE_UPGRADE.Write(bw); // 0x6C0
            this.SUSPENSION_UPGRADE_FRONT.Write(bw); // 0x6D0
            this.SUSPENSION_UPGRADE_REAR.Write(bw); // 0x6F0
            this.SUSPENSION_UPGRADE_LOWERING.Write(bw); // 0x710

            // 0x720 CarCameraInfo
            bw.Write(this.NumPlayerCameras);
            bw.Write(this.NumAICameras);
            bw.Write((long)0);
            this.PLAYER_CAMERA_FAR.Type = Camera.CameraType.FAR;
            this.PLAYER_CAMERA_CLOSE.Type = Camera.CameraType.CLOSE;
            this.PLAYER_CAMERA_BUMPER.Type = Camera.CameraType.BUMPER;
            this.PLAYER_CAMERA_DRIVER.Type = Camera.CameraType.DRIVER;
            this.PLAYER_CAMERA_HOOD.Type = Camera.CameraType.HOOD;
            this.PLAYER_CAMERA_DRIFT.Type = Camera.CameraType.DRIFT;
            this.PLAYER_CAMERA_FAR.Write(bw);
            this.PLAYER_CAMERA_CLOSE.Write(bw);
            this.PLAYER_CAMERA_BUMPER.Write(bw);
            this.PLAYER_CAMERA_DRIVER.Write(bw);
            this.PLAYER_CAMERA_HOOD.Write(bw);
            this.PLAYER_CAMERA_DRIFT.Write(bw);
            this.AI_CAMERA_FAR.Type = Camera.CameraType.FAR;
            this.AI_CAMERA_CLOSE.Type = Camera.CameraType.CLOSE;
            this.AI_CAMERA_BUMPER.Type = Camera.CameraType.BUMPER;
            this.AI_CAMERA_DRIVER.Type = Camera.CameraType.DRIVER;
            this.AI_CAMERA_HOOD.Type = Camera.CameraType.HOOD;
            this.AI_CAMERA_DRIFT.Type = Camera.CameraType.DRIFT;
            this.AI_CAMERA_FAR.Write(bw);
            this.AI_CAMERA_CLOSE.Write(bw);
            this.AI_CAMERA_BUMPER.Write(bw);
            this.AI_CAMERA_DRIVER.Write(bw);
            this.AI_CAMERA_HOOD.Write(bw);
            this.AI_CAMERA_DRIFT.Write(bw);

            // 0x7F0 CarHudInfo
            this.HUD_INFO.Write(bw);

            // 0x840
            bw.Write(this.Index);
            bw.WriteEnum(this.UsageType);
            bw.Write(this.UnlockRequired);
            bw.Write(this.Unknown84A);
            bw.Write(this.DefaultBasePaint.BinHash());
            bw.Write(this.DefaultBasePaint2.BinHash());
            bw.Write(this.MaxInstances1);
            bw.Write(this.MaxInstances2);
            bw.Write(this.MaxInstances3);
            bw.Write(this.MaxInstances4);
            bw.Write(this.MaxInstances5);
            bw.Write(this.KeepLoaded1);
            bw.Write(this.KeepLoaded2);
            bw.Write(this.KeepLoaded3);
            bw.Write(this.KeepLoaded4);
            bw.Write(this.KeepLoaded5);
            bw.Write((short)0);
            bw.Write(this.MinTimeBetweenUses1);
            bw.Write(this.MinTimeBetweenUses2);
            bw.Write(this.MinTimeBetweenUses3);
            bw.Write(this.MinTimeBetweenUses4);
            bw.Write(this.MinTimeBetweenUses5);
            bw.Write((int)this.DefaultSkinNumber);
            bw.Write(this.Unknown878);
            bw.Write(this.Cost);
            bw.Write(this.AvailableSkinNumbers01);
            bw.Write(this.AvailableSkinNumbers02);
            bw.Write(this.AvailableSkinNumbers03);
            bw.Write(this.AvailableSkinNumbers04);
            bw.Write(this.AvailableSkinNumbers05);
            bw.Write(this.AvailableSkinNumbers06);
            bw.Write(this.AvailableSkinNumbers07);
            bw.Write(this.AvailableSkinNumbers08);
            bw.Write(this.AvailableSkinNumbers09);
            bw.Write(this.AvailableSkinNumbers10);
            bw.Write((short)this.IsSUV);
            bw.Write((int)this.IsSkinnable);
        }

        /// <summary>
        /// Disassembles array into <see cref="CarTypeInfo"/> properties.
        /// </summary>
        /// <param name="br"><see cref="BinaryReader"/> to read <see cref="CarTypeInfo"/> with.</param>
        public override void Disassemble(BinaryReader br)
        {
            // Names
            this._collection_name = br.ReadNullTermUTF8(0x20);
            br.BaseStream.Position += 0x20;
            this.SetReadGeometry(br.ReadNullTermUTF8(0x20), br.ReadNullTermUTF8(0x20));
            br.BaseStream.Position += 0x40;
            this.ManufacturerName = br.ReadNullTermUTF8(0x10);

            // 0x0D0
            br.BaseStream.Position += 4;
            this.HeadlightFOV = br.ReadSingle();
            this.PadHighPerformance = br.ReadByte();
            this.NumAvailableSkinNumbers = br.ReadByte();
            this.WhatGame = br.ReadByte();
            this.ConvertibleFlag = br.ReadByte();
            this.WheelOuterRadius = br.ReadByte();
            this.WheelInnerRadiusMin = br.ReadByte();
            this.WheelInnerRadiusMax = br.ReadByte();
            br.BaseStream.Position += 1;

            // 0x0E0
            this.HeadlightPositionX = br.ReadSingle();
            this.HeadlightPositionY = br.ReadSingle();
            this.HeadlightPositionZ = br.ReadSingle();
            this.HeadlightPositionW = br.ReadSingle();
            this.DriverRenderingOffsetX = br.ReadSingle();
            this.DriverRenderingOffsetY = br.ReadSingle();
            this.DriverRenderingOffsetZ = br.ReadSingle();
            this.DriverRenderingOffsetW = br.ReadSingle();
            this.SteeringWheelRenderingX = br.ReadSingle();
            this.SteeringWheelRenderingY = br.ReadSingle();
            this.SteeringWheelRenderingZ = br.ReadSingle();
            this.SteeringWheelRenderingW = br.ReadSingle();

            // 0x110 CompleatCarPhysicsInfo
            this.CenterOfGravityX = br.ReadSingle();
            this.CenterOfGravityY = br.ReadSingle();
            this.CenterOfGravityZ = br.ReadSingle();
            br.BaseStream.Position += 4;
            this.WHEEL_FRONT_LEFT.Read(br); // 0x120
            this.WHEEL_FRONT_RIGHT.Read(br); // 0x150
            this.WHEEL_REAR_RIGHT.Read(br); // 0x180
            this.WHEEL_REAR_LEFT.Read(br); // 0x1B0
            this.TIRE_FRONT.Read(br); // 0x1E0
            this.TIRE_REAR.Read(br); // 0x200
            this.BODY.Read(br); // 0x220
            this.SUSPENSION_FRONT.Read(br); // 0x280
            this.SUSPENSION_REAR.Read(br); // 0x2A0
            this.TRANSMISSION.Read(br); // 0x2C0
            this.ENGINE.Read(br); // 0x300
            this.AERO.Read(br); // 0x370
            this.BRAKE.Read(br); // 0x380
            this.NITROUS.Read(br); // 0x3B0
            this.JUNKMAN_UPGRADE.Read(br); // 0x3C0
            this.WEIGHT_REDUCTION_UPGRADE.Read(br); // 0x450
            this.TRANSMISSION_UPGRADE_STREET.Read(br); // 0x460
            this.TRANSMISSION_UPGRADE_PRO.Read(br); // 0x4A0
            this.TRANSMISSION_UPGRADE_EXTREME.Read(br); // 0x4E0
            this.ENGINE_UPGRADE_STREET.Read(br); // 0x520
            this.ENGINE_UPGRADE_PRO.Read(br); // 0x560
            this.ENGINE_UPGRADE_EXTREME.Read(br); // 0x5A0
            this.ECU_UPGRADE.Read(br); // 0x5E0
            this.TURBO_UPGRADE.Read(br); // 0x620
            this.TIRE_UPGRADE_FRONT.Read(br); // 0x650
            this.TIRE_UPGRADE_REAR.Read(br); // 0x670
            this.NITROUS_UPGRADE.Read(br); // 0x690
            this.SPOILER_UPGRADE.Read(br); // 0x6A0
            this.GROUND_EFFECTS_UPGRADE.Read(br); // 0x6B0
            this.BRAKE_UPGRADE.Read(br); // 0x6C0
            this.SUSPENSION_UPGRADE_FRONT.Read(br); // 0x6D0
            this.SUSPENSION_UPGRADE_REAR.Read(br); // 0x6F0
            this.SUSPENSION_UPGRADE_LOWERING.Read(br); // 0x710

            // 0x720 CarCameraInfo
            this.NumPlayerCameras = br.ReadInt32();
            this.NumAICameras = br.ReadInt32();
            br.BaseStream.Position += 8;

            for (int loop = 0; loop < 6; ++loop)
            {
                var camera = new Camera();
                camera.Read(br);

                switch (camera.Type)
                {
                    case Camera.CameraType.CLOSE: this.PLAYER_CAMERA_CLOSE.CloneValuesFrom(camera); break;
                    case Camera.CameraType.BUMPER: this.PLAYER_CAMERA_BUMPER.CloneValuesFrom(camera); break;
                    case Camera.CameraType.DRIVER: this.PLAYER_CAMERA_DRIVER.CloneValuesFrom(camera); break;
                    case Camera.CameraType.HOOD: this.PLAYER_CAMERA_HOOD.CloneValuesFrom(camera); break;
                    case Camera.CameraType.DRIFT: this.PLAYER_CAMERA_DRIFT.CloneValuesFrom(camera); break;
                    default: this.PLAYER_CAMERA_FAR.CloneValuesFrom(camera); break;
                }
            }

            for (int loop = 0; loop < 6; ++loop)
            {
                var camera = new Camera();
                camera.Read(br);

                switch (camera.Type)
                {
                    case Camera.CameraType.CLOSE: this.AI_CAMERA_CLOSE.CloneValuesFrom(camera); break;
                    case Camera.CameraType.BUMPER: this.AI_CAMERA_BUMPER.CloneValuesFrom(camera); break;
                    case Camera.CameraType.DRIVER: this.AI_CAMERA_DRIVER.CloneValuesFrom(camera); break;
                    case Camera.CameraType.HOOD: this.AI_CAMERA_HOOD.CloneValuesFrom(camera); break;
                    case Camera.CameraType.DRIFT: this.AI_CAMERA_DRIFT.CloneValuesFrom(camera); break;
                    default: this.AI_CAMERA_FAR.CloneValuesFrom(camera); break;
                }
            }

            // 0x7F0 CarHudInfo
            this.HUD_INFO.Read(br);

            // 0x840
            this.Index = br.ReadInt32();
            this.UsageType = br.ReadEnum<CarUsageType>();
            this.UnlockRequired = br.ReadInt16();
            this.Unknown84A = br.ReadInt16();
            this.DefaultBasePaint = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.DefaultBasePaint2 = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.MaxInstances1 = br.ReadByte();
            this.MaxInstances2 = br.ReadByte();
            this.MaxInstances3 = br.ReadByte();
            this.MaxInstances4 = br.ReadByte();
            this.MaxInstances5 = br.ReadByte();
            this.KeepLoaded1 = br.ReadByte();
            this.KeepLoaded2 = br.ReadByte();
            this.KeepLoaded3 = br.ReadByte();
            this.KeepLoaded4 = br.ReadByte();
            this.KeepLoaded5 = br.ReadByte();
            br.BaseStream.Position += 2;
            this.MinTimeBetweenUses1 = br.ReadSingle();
            this.MinTimeBetweenUses2 = br.ReadSingle();
            this.MinTimeBetweenUses3 = br.ReadSingle();
            this.MinTimeBetweenUses4 = br.ReadSingle();
            this.MinTimeBetweenUses5 = br.ReadSingle();
            this.DefaultSkinNumber = (byte)br.ReadInt32();
            this.Unknown878 = br.ReadInt32();
            this.Cost = br.ReadInt32();
            this.AvailableSkinNumbers01 = br.ReadByte();
            this.AvailableSkinNumbers02 = br.ReadByte();
            this.AvailableSkinNumbers03 = br.ReadByte();
            this.AvailableSkinNumbers04 = br.ReadByte();
            this.AvailableSkinNumbers05 = br.ReadByte();
            this.AvailableSkinNumbers06 = br.ReadByte();
            this.AvailableSkinNumbers07 = br.ReadByte();
            this.AvailableSkinNumbers08 = br.ReadByte();
            this.AvailableSkinNumbers09 = br.ReadByte();
            this.AvailableSkinNumbers10 = br.ReadByte();
            this.IsSUV = br.ReadInt16() == 0 ? eBoolean.False : eBoolean.True;
            this.IsSkinnable = br.ReadInt32() == 0 ? eBoolean.False : eBoolean.True;
        }

        /// <summary>
        /// Casts all attributes from this object to another one.
        /// </summary>
        /// <param name="CName">CollectionName of the new created object.</param>
        /// <returns>Memory casted copy of the object.</returns>
        public override Collectable MemoryCast(string CName)
        {
            var result = new CarTypeInfo(CName, this.Manager);
            base.MemoryCast(this, result);
            return result;
        }

        /// <summary>
        /// Writes all <see cref="CarSkin"/> using <see cref="BinaryWriter"/> provided.
        /// </summary>
        /// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
        public void GetCarSkins(BinaryWriter bw)
        {
            var skins = new[]
            {
                (this.AvailableSkinNumbers01, this.CARSKIN01), (this.AvailableSkinNumbers02, this.CARSKIN02),
                (this.AvailableSkinNumbers03, this.CARSKIN03), (this.AvailableSkinNumbers04, this.CARSKIN04),
                (this.AvailableSkinNumbers05, this.CARSKIN05), (this.AvailableSkinNumbers06, this.CARSKIN06),
                (this.AvailableSkinNumbers07, this.CARSKIN07), (this.AvailableSkinNumbers08, this.CARSKIN08),
                (this.AvailableSkinNumbers09, this.CARSKIN09), (this.AvailableSkinNumbers10, this.CARSKIN10),
            };

            for (int loop = 0; loop < skins.Length; ++loop)
            {
                if (skins[loop].Item1 > 0) skins[loop].Item2.Write(bw, this.Index, loop + 1);
            }
        }

        /// <summary>
        /// Reads a <see cref="CarSkin"/> using <see cref="BinaryReader"/> provided.
        /// </summary>
        /// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
        public void SetCarSkins(BinaryReader br)
        {
            var skin = new CarSkin();
            skin.Read(br, out int id, out int index);

            switch (index)
            {
                case 1: this.CARSKIN01.CloneValuesFrom(skin); break;
                case 2: this.CARSKIN02.CloneValuesFrom(skin); break;
                case 3: this.CARSKIN03.CloneValuesFrom(skin); break;
                case 4: this.CARSKIN04.CloneValuesFrom(skin); break;
                case 5: this.CARSKIN05.CloneValuesFrom(skin); break;
                case 6: this.CARSKIN06.CloneValuesFrom(skin); break;
                case 7: this.CARSKIN07.CloneValuesFrom(skin); break;
                case 8: this.CARSKIN08.CloneValuesFrom(skin); break;
                case 9: this.CARSKIN09.CloneValuesFrom(skin); break;
                case 10: this.CARSKIN10.CloneValuesFrom(skin); break;
                default: break;
            }
        }

        /// <summary>
        /// Takes the car skins of another car. A plain export has none, as the game keeps them in a chunk of their own.
        /// </summary>
        /// <param name="other">Car to take them from.</param>
        internal void CopyCarSkins(CarTypeInfo other)
        {
            this.CARSKIN01.CloneValuesFrom(other.CARSKIN01);
            this.CARSKIN02.CloneValuesFrom(other.CARSKIN02);
            this.CARSKIN03.CloneValuesFrom(other.CARSKIN03);
            this.CARSKIN04.CloneValuesFrom(other.CARSKIN04);
            this.CARSKIN05.CloneValuesFrom(other.CARSKIN05);
            this.CARSKIN06.CloneValuesFrom(other.CARSKIN06);
            this.CARSKIN07.CloneValuesFrom(other.CARSKIN07);
            this.CARSKIN08.CloneValuesFrom(other.CARSKIN08);
            this.CARSKIN09.CloneValuesFrom(other.CARSKIN09);
            this.CARSKIN10.CloneValuesFrom(other.CARSKIN10);
        }

        /// <summary>
        /// Returns CollectionName, BinKey and GameSTR of this <see cref="CarTypeInfo"/>
        /// as a string value.
        /// </summary>
        /// <returns>String value.</returns>
        public override string ToString()
        {
            return $"Collection Name: {this.CollectionName} | " +
                   $"BinKey: {this.BinKey:X8} | Game: {this.GameSTR}";
        }

        #endregion

        #region Serialization

        /// <summary>
        /// Serializes instance into a byte array and stores it in the file provided.
        /// The data is the same record the game uses, followed by the car skins.
        /// </summary>
        /// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
        public override void Serialize(BinaryWriter bw)
        {
            byte[] array;
            using (var ms = new MemoryStream(0x1000))
            using (var writer = new BinaryWriter(ms))
            {
                this.Assemble(writer);
                this.GetCarSkins(writer);
                array = ms.ToArray();
            }

            array = Interop.Compress(array, LZCompressionType.RAWW);

            var header = new SerializationHeader(array.Length, this.GameINT, this.Manager.Name);
            header.Write(bw);
            bw.Write(array.Length);
            bw.Write(array);
        }

        /// <summary>
        /// Deserializes byte array into an instance by loading data from the file provided.
        /// </summary>
        /// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
        public override void Deserialize(BinaryReader br)
        {
            var size = br.ReadInt32();
            var array = br.ReadBytes(size);

            array = Interop.Decompress(array);

            using var ms = new MemoryStream(array);
            using var reader = new BinaryReader(ms);

            this.Disassemble(reader);

            while (reader.BaseStream.Position < reader.BaseStream.Length)
            {
                this.SetCarSkins(reader);
            }
        }

        #endregion
    }
}
