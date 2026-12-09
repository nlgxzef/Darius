using CoreExtensions.IO;
using Nikki.Reflection;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Utils;
using System;
using System.IO;



namespace Nikki.Support.Underground1.Parts.GameParts
{
	/// <summary>
	/// A unit <see cref="Opponent"/> that is used in career races.
	/// </summary>
	public class Opponent : SubPart
	{
		// Padding after PersonalityType; retail files hold leftover bytes there, kept as they are
		private uint _padding;

		/// <summary>
		/// Name of the opponent.
		/// </summary>
		[AccessModifiable()]
		public string Name { get; set; } = String.Empty;

		/// <summary>
		/// Preset ride of the opponent.
		/// </summary>
		[AccessModifiable()]
		public string PresetRide { get; set; } = BaseArguments.RANDOM;

		/// <summary>
		/// Easy skill of the opponent.
		/// </summary>
		[AccessModifiable()]
		public short SkillEasy { get; set; }

		/// <summary>
		/// Medium skill of the opponent.
		/// </summary>
		[AccessModifiable()]
		public short SkillMedium { get; set; }

		/// <summary>
		/// Hard skill of the opponent.
		/// </summary>
		[AccessModifiable()]
		public short SkillHard { get; set; }

		/// <summary>
		/// Performance rating the opponent car is matched to; -1 = match the performance of the player's car
		/// (RaceStarter::AddAIOpponentCars, RideInfo::MatchPerformance).
		/// </summary>
		[AccessModifiable()]
		public short PerformanceMatch { get; set; }

		/// <summary>
		/// AI personality type (0-2; the game treats values above 2 as 1). The 3 bytes after it are padding.
		/// </summary>
		[AccessModifiable()]
		public byte PersonalityType { get; set; }

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new Opponent();
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Reads data using <see cref="BinaryReader"/> provided.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public void Read(BinaryReader br)
		{
			this.Name = br.ReadNullTermUTF8(0xC);
			this.PresetRide = br.ReadUInt32().BinString(LookupReturn.EMPTY);
			this.SkillEasy = br.ReadInt16();
			this.SkillMedium = br.ReadInt16();
			this.SkillHard = br.ReadInt16();
			this.PerformanceMatch = br.ReadInt16();
			var personality = br.ReadUInt32();
			this.PersonalityType = (byte)personality;
			this._padding = personality >> 8;
		}

		/// <summary>
		/// Writes data using <see cref="BinaryWriter"/> provided.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to read data with.</param>
		public void Write(BinaryWriter bw)
		{
			bw.WriteNullTermUTF8(this.Name, 0xC);
			bw.Write(this.PresetRide.BinHash());
			bw.Write(this.SkillEasy);
			bw.Write(this.SkillMedium);
			bw.Write(this.SkillHard);
			bw.Write(this.PerformanceMatch);
			bw.Write(this.PersonalityType | (this._padding << 8));
		}

		/// <summary>
		/// Serializes instance into a byte array and stores it in the file provided.
		/// </summary>
		public void Serialize(BinaryWriter bw)
		{
			bw.WriteNullTermUTF8(this.Name);
			bw.WriteNullTermUTF8(this.PresetRide);
			bw.Write(this.SkillEasy);
			bw.Write(this.SkillMedium);
			bw.Write(this.SkillHard);
			bw.Write(this.PerformanceMatch);
			bw.Write(this.PersonalityType | (this._padding << 8));
		}

		/// <summary>
		/// Deserializes byte array into an instance by loading data from the file provided.
		/// </summary>
		public void Deserialize(BinaryReader br)
		{
			this.Name = br.ReadNullTermUTF8();
			this.PresetRide = br.ReadNullTermUTF8();
			this.SkillEasy = br.ReadInt16();
			this.SkillMedium = br.ReadInt16();
			this.SkillHard = br.ReadInt16();
			this.PerformanceMatch = br.ReadInt16();
			var personality = br.ReadUInt32();
			this.PersonalityType = (byte)personality;
			this._padding = personality >> 8;
		}
	}
}
