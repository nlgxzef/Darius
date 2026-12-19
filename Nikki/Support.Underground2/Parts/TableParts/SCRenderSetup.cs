using Nikki.Reflection.Attributes;
using Nikki.Support.Shared.Class;
using System.ComponentModel;



namespace Nikki.Support.Underground2.Parts.TableParts
{
	/// <summary>
	/// A render setup of the showcase magazine shot (SCRenderSetup).
	/// </summary>
	public class SCRenderSetup : RecordView
	{
		/// <summary>
		/// Size of the view in bytes.
		/// </summary>
		[Browsable(false)]
		public override int ViewSize => 0xC;

		/// <summary>
		/// Hash of the setup name, which magazine setups use.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("Hash of the setup name, which magazine setups use.")]
		public string Setup { get => this.GetHash(0x0); set => this.SetHash(0x0, value); }

		/// <summary>
		/// A hash; no reader found.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("A hash; no reader found.")]
		public string Unknown04 { get => this.GetHash(0x4); set => this.SetHash(0x4, value); }

		/// <summary>
		/// A hash; no reader found.
		/// </summary>
		[AccessModifiable()]
		[Category("Primary")]
		[Description("A hash; no reader found.")]
		public string Unknown08 { get => this.GetHash(0x8); set => this.SetHash(0x8, value); }

		/// <summary>
		/// Returns the label of the view.
		/// </summary>
		public override string ToString() => this.Label;
	}
}
