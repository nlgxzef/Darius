using CoreExtensions.Conversions;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Support.Shared.Class;
using Nikki.Utils;
using System;
using System.ComponentModel;



namespace Nikki.Support.MostWanted.Parts.EmitterParts
{
	/// <summary>
	/// A trigger of an emitter library: a place the effect starts at when the player comes near (WorldFXTrigger).
	/// </summary>
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public class WorldFXTrigger : SubPart
	{
		/// <summary>
		/// Size of a trigger in bytes.
		/// </summary>
		internal const int Size = 0x30;

		// the trigger as stored, with the list links and pointers the game sets when it loads it
		private byte[] _data = new byte[Size];

		/// <summary>
		/// Distance from the position the trigger starts the effect at.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Distance from the position the trigger starts the effect at.")]
		public float TriggerRadius { get => BitConverter.ToSingle(this._data, 0xC); set => BitConverter.GetBytes(value).CopyTo(this._data, 0xC); }

		/// <summary>
		/// Position of the trigger.
		/// </summary>
		[Category("Main")]
		[Description("Position of the trigger.")]
		public ValueList Position => RecordFields.Floats(this._data, 0x10, 4, ValueList.Vector);

		/// <summary>
		/// Time before the trigger can start the effect again.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Time before the trigger can start the effect again.")]
		public float ResetTime { get => BitConverter.ToSingle(this._data, 0x20); set => BitConverter.GetBytes(value).CopyTo(this._data, 0x20); }

		/// <summary>
		/// Chance of the trigger starting the effect.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Chance of the trigger starting the effect.")]
		public ushort Probability { get => BitConverter.ToUInt16(this._data, 0x24); set => BitConverter.GetBytes(value).CopyTo(this._data, 0x24); }

		/// <summary>
		/// State of the trigger, which the game sets while it runs.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("State of the trigger, which the game sets while it runs.")]
		public byte State { get => this._data[0x26]; set => this._data[0x26] = value; }

		/// <summary>
		/// Flags of the trigger.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Flags of the trigger.")]
		[TypeConverter(typeof(HexConverter))]
		public byte Flags { get => this._data[0x27]; set => this._data[0x27] = value; }

		/// <summary>
		/// When the effect the trigger started last ended, which the game sets while it runs.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("When the effect the trigger started last ended, which the game sets while it runs.")]
		public float LastEnd { get => BitConverter.ToSingle(this._data, 0x28); set => BitConverter.GetBytes(value).CopyTo(this._data, 0x28); }

		internal byte[] Data
		{
			get => this._data;
			set => this._data = (byte[])value.Clone();
		}

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new WorldFXTrigger();
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Clones values of another <see cref="SubPart"/>.
		/// </summary>
		/// <param name="other"><see cref="SubPart"/> to clone.</param>
		public override void CloneValuesFrom(SubPart other)
		{
			if (other is WorldFXTrigger part && !ReferenceEquals(this, other)) this.Data = part._data;
		}

		/// <summary>
		/// Returns the position of the trigger.
		/// </summary>
		public override string ToString() => "Trigger";
	}
}
