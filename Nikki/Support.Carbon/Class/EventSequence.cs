using System.IO;
using System.ComponentModel;
using Nikki.Core;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Abstract;



namespace Nikki.Support.Carbon.Class
{
	/// <summary>
	/// <see cref="EventSequence"/> is a collection of CARP event sequences (EventSequence block of GlobalB).
	/// Carbon's CARP layout is ProStreet's, so it reads and writes the same way.
	/// </summary>
	public class EventSequence : Nikki.Support.Prostreet.Class.EventSequence
	{
		#region Properties

		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override GameINT GameINT => this.Manager == null ? GameINT.Carbon : this.Manager.GameINT;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override string GameSTR => this.Manager == null ? GameINT.Carbon.ToString() : this.Manager.GameSTR;

		#endregion

		#region Main

		/// <summary>
		/// Initializes new instance of <see cref="EventSequence"/>.
		/// </summary>
		public EventSequence() : base() { }

		/// <summary>
		/// Initializes new instance of <see cref="EventSequence"/>.
		/// </summary>
		/// <param name="CName">CollectionName of the new instance.</param>
		/// <param name="manager"><see cref="Manager{T}"/> to which this instance belongs to.</param>
		public EventSequence(string CName, Manager<Nikki.Support.Undercover.Class.EventSequence> manager) : base(CName, manager) { }

		/// <summary>
		/// Initializes new instance of <see cref="EventSequence"/>.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		/// <param name="manager"><see cref="Manager{T}"/> to which this instance belongs to.</param>
		public EventSequence(BinaryReader br, Manager<Nikki.Support.Undercover.Class.EventSequence> manager) : base(br, manager) { }

		#endregion
	}
}
