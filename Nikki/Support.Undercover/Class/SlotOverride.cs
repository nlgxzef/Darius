using CoreExtensions.Conversions;
using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Enum.SlotID;
using Nikki.Support.Undercover.Framework;
using Nikki.Utils;
using System;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.Undercover.Class
{
    /// <summary>
    /// <see cref="SlotOverride"/> is a collection of settings related to car's slot overrides.
    /// </summary>
    public class SlotOverride : Shared.Class.SlotOverride
    {
        #region Fields

        private string _collection_name;

        /// <summary>
        /// Maximum length of the CollectionName.
        /// </summary>
        public const int MaxCNameLength = -1;

        /// <summary>
        /// Offset of the CollectionName in the data.
        /// </summary>
        public const int CNameOffsetAt = -1;

        /// <summary>
        /// Base size of a unit collection.
        /// </summary>
        public const int BaseClassSize = 0x88;

        #endregion

        #region Properties

        /// <summary>
        /// Game to which the class belongs to.
        /// </summary>
        [Browsable(false)]
        public override GameINT GameINT => GameINT.Undercover;

        /// <summary>
        /// Game string to which the class belongs to.
        /// </summary>
        [Browsable(false)]
        public override string GameSTR => GameINT.Undercover.ToString();

        /// <summary>
        /// Manager to which the class belongs to.
        /// </summary>
        [Browsable(false)]
        public SlotOverrideManager Manager { get; set; }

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
        /// Group 2 info override entry of this <see cref="SlotOverride"/>.
        /// </summary>
        [AccessModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public string InfoOverrideGroup2 { get; set; }

        /// <summary>
        /// Group 3 info override entry of this <see cref="SlotOverride"/>.
        /// </summary>
        [AccessModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public string InfoOverrideGroup3 { get; set; }

        /// <summary>
        /// Group 4 info override entry of this <see cref="SlotOverride"/>.
        /// </summary>
        [AccessModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public string InfoOverrideGroup4 { get; set; }

        /// <summary>
        /// Group 5 info override entry of this <see cref="SlotOverride"/>.
        /// </summary>
        [AccessModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public string InfoOverrideGroup5 { get; set; }

        /// <summary>
        /// Group 6 info override entry of this <see cref="SlotOverride"/>.
        /// </summary>
        [AccessModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public string InfoOverrideGroup6 { get; set; }

        /// <summary>
        /// Group 7 info override entry of this <see cref="SlotOverride"/>.
        /// </summary>
        [AccessModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public string InfoOverrideGroup7 { get; set; }

        /// <summary>
        /// Group 8 info override entry of this <see cref="SlotOverride"/>.
        /// </summary>
        [AccessModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public string InfoOverrideGroup8 { get; set; }

        /// <summary>
        /// Group 9 info override entry of this <see cref="SlotOverride"/>.
        /// </summary>
        [AccessModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public string InfoOverrideGroup9 { get; set; }

        /// <summary>
        /// Group 10 info override entry of this <see cref="SlotOverride"/>.
        /// </summary>
        [AccessModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public string InfoOverrideGroup10 { get; set; }

        /// <summary>
        /// Group 11 info override entry of this <see cref="SlotOverride"/>.
        /// </summary>
        [AccessModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public string InfoOverrideGroup11 { get; set; }

        /// <summary>
        /// Group 12 info override entry of this <see cref="SlotOverride"/>.
        /// </summary>
        [AccessModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public string InfoOverrideGroup12 { get; set; }

        /// <summary>
        /// Group 13 info override entry of this <see cref="SlotOverride"/>.
        /// </summary>
        [AccessModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public string InfoOverrideGroup13 { get; set; }

        /// <summary>
        /// Group 14 info override entry of this <see cref="SlotOverride"/>.
        /// </summary>
        [AccessModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public string InfoOverrideGroup14 { get; set; }

        /// <summary>
        /// Group 15 info override entry of this <see cref="SlotOverride"/>.
        /// </summary>
        [AccessModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public string InfoOverrideGroup15 { get; set; }

        /// <summary>
        /// Group 16 info override entry of this <see cref="SlotOverride"/> (LookupType[15]; the game reads all 32 entries).
        /// </summary>
        [AccessModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public string InfoOverrideGroup16 { get; set; }

        /// <summary>
        /// Group 17 info override entry of this <see cref="SlotOverride"/> (LookupType[16]; the game reads all 32 entries).
        /// </summary>
        [AccessModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public string InfoOverrideGroup17 { get; set; }

        /// <summary>
        /// Group 18 info override entry of this <see cref="SlotOverride"/> (LookupType[17]; the game reads all 32 entries).
        /// </summary>
        [AccessModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public string InfoOverrideGroup18 { get; set; }

        /// <summary>
        /// Group 19 info override entry of this <see cref="SlotOverride"/> (LookupType[18]; the game reads all 32 entries).
        /// </summary>
        [AccessModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public string InfoOverrideGroup19 { get; set; }

        /// <summary>
        /// Group 20 info override entry of this <see cref="SlotOverride"/> (LookupType[19]; the game reads all 32 entries).
        /// </summary>
        [AccessModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public string InfoOverrideGroup20 { get; set; }

        /// <summary>
        /// Group 21 info override entry of this <see cref="SlotOverride"/> (LookupType[20]; the game reads all 32 entries).
        /// </summary>
        [AccessModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public string InfoOverrideGroup21 { get; set; }

        /// <summary>
        /// Group 22 info override entry of this <see cref="SlotOverride"/> (LookupType[21]; the game reads all 32 entries).
        /// </summary>
        [AccessModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public string InfoOverrideGroup22 { get; set; }

        /// <summary>
        /// Group 23 info override entry of this <see cref="SlotOverride"/> (LookupType[22]; the game reads all 32 entries).
        /// </summary>
        [AccessModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public string InfoOverrideGroup23 { get; set; }

        /// <summary>
        /// Group 24 info override entry of this <see cref="SlotOverride"/> (LookupType[23]; the game reads all 32 entries).
        /// </summary>
        [AccessModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public string InfoOverrideGroup24 { get; set; }

        /// <summary>
        /// Group 25 info override entry of this <see cref="SlotOverride"/> (LookupType[24]; the game reads all 32 entries).
        /// </summary>
        [AccessModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public string InfoOverrideGroup25 { get; set; }

        /// <summary>
        /// Group 26 info override entry of this <see cref="SlotOverride"/> (LookupType[25]; the game reads all 32 entries).
        /// </summary>
        [AccessModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public string InfoOverrideGroup26 { get; set; }

        /// <summary>
        /// Group 27 info override entry of this <see cref="SlotOverride"/> (LookupType[26]; the game reads all 32 entries).
        /// </summary>
        [AccessModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public string InfoOverrideGroup27 { get; set; }

        /// <summary>
        /// Group 28 info override entry of this <see cref="SlotOverride"/> (LookupType[27]; the game reads all 32 entries).
        /// </summary>
        [AccessModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public string InfoOverrideGroup28 { get; set; }

        /// <summary>
        /// Group 29 info override entry of this <see cref="SlotOverride"/> (LookupType[28]; the game reads all 32 entries).
        /// </summary>
        [AccessModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public string InfoOverrideGroup29 { get; set; }

        /// <summary>
        /// Group 30 info override entry of this <see cref="SlotOverride"/> (LookupType[29]; the game reads all 32 entries).
        /// </summary>
        [AccessModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public string InfoOverrideGroup30 { get; set; }

        /// <summary>
        /// Group 31 info override entry of this <see cref="SlotOverride"/> (LookupType[30]; the game reads all 32 entries).
        /// </summary>
        [AccessModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public string InfoOverrideGroup31 { get; set; }

        /// <summary>
        /// Group 32 info override entry of this <see cref="SlotOverride"/> (LookupType[31]; the game reads all 32 entries).
        /// </summary>
        [AccessModifiable()]
        [MemoryCastable()]
        [Category("Secondary")]
        public string InfoOverrideGroup32 { get; set; }

        #endregion

        #region Main

        /// <summary>
        /// Initializes new instance of <see cref="SlotOverride"/>.
        /// </summary>
        public SlotOverride() { }

        /// <summary>
        /// Initializes new instance of <see cref="SlotOverride"/>.
        /// </summary>
        /// <param name="CName">CollectionName of the new instance.</param>
        /// <param name="manager"><see cref="SlotOverrideManager"/> to which this instance belongs to.</param>
        public SlotOverride(string CName, SlotOverrideManager manager)
        {
            this.Manager = manager;
            this.CollectionName = CName;
            CName.BinHash();
        }

        /// <summary>
        /// Initializes new instance of <see cref="SlotOverride"/>.
        /// </summary>
        /// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
        /// <param name="manager"><see cref="SlotOverrideManager"/> to which this instance belongs to.</param>
        public SlotOverride(BinaryReader br, SlotOverrideManager manager)
        {
            this.Manager = manager;
            this.Disassemble(br);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Assembles <see cref="SlotOverride"/> into a byte array.
        /// </summary>
        /// <param name="bw"><see cref="BinaryWriter"/> to write <see cref="SlotOverride"/> with.</param>
        public override void Assemble(BinaryWriter bw)
        {
            var keys = this._collection_name.Split("_PART_", 2, StringSplitOptions.None);
            var id = (SlotUndercover)Enum.Parse(typeof(SlotUndercover), keys[1]);

            bw.Write(keys[0].BinHash());
            bw.Write((int)id);
            bw.Write(this.InfoMainOverride.BinHash());
            bw.Write(this.InfoOverrideGroup2.BinHash());
            bw.Write(this.InfoOverrideGroup3.BinHash());
            bw.Write(this.InfoOverrideGroup4.BinHash());
            bw.Write(this.InfoOverrideGroup5.BinHash());
            bw.Write(this.InfoOverrideGroup6.BinHash());
            bw.Write(this.InfoOverrideGroup7.BinHash());
            bw.Write(this.InfoOverrideGroup8.BinHash());
            bw.Write(this.InfoOverrideGroup9.BinHash());
            bw.Write(this.InfoOverrideGroup10.BinHash());
            bw.Write(this.InfoOverrideGroup11.BinHash());
            bw.Write(this.InfoOverrideGroup12.BinHash());
            bw.Write(this.InfoOverrideGroup13.BinHash());
            bw.Write(this.InfoOverrideGroup14.BinHash());
            bw.Write(this.InfoOverrideGroup15.BinHash());
            bw.Write(this.InfoOverrideGroup16.BinHash());
            bw.Write(this.InfoOverrideGroup17.BinHash());
            bw.Write(this.InfoOverrideGroup18.BinHash());
            bw.Write(this.InfoOverrideGroup19.BinHash());
            bw.Write(this.InfoOverrideGroup20.BinHash());
            bw.Write(this.InfoOverrideGroup21.BinHash());
            bw.Write(this.InfoOverrideGroup22.BinHash());
            bw.Write(this.InfoOverrideGroup23.BinHash());
            bw.Write(this.InfoOverrideGroup24.BinHash());
            bw.Write(this.InfoOverrideGroup25.BinHash());
            bw.Write(this.InfoOverrideGroup26.BinHash());
            bw.Write(this.InfoOverrideGroup27.BinHash());
            bw.Write(this.InfoOverrideGroup28.BinHash());
            bw.Write(this.InfoOverrideGroup29.BinHash());
            bw.Write(this.InfoOverrideGroup30.BinHash());
            bw.Write(this.InfoOverrideGroup31.BinHash());
            bw.Write(this.InfoOverrideGroup32.BinHash());
        }

        /// <summary>
        /// Disassembles array into <see cref="SlotOverride"/> properties.
        /// </summary>
        /// <param name="br"><see cref="BinaryReader"/> to read <see cref="SlotOverride"/> with.</param>
        public override void Disassemble(BinaryReader br)
        {
            var key = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            var id = (SlotUndercover)br.ReadInt32();
            this._collection_name = $"{key}_PART_{id}";

            this.InfoMainOverride = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.InfoOverrideGroup2 = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.InfoOverrideGroup3 = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.InfoOverrideGroup4 = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.InfoOverrideGroup5 = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.InfoOverrideGroup6 = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.InfoOverrideGroup7 = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.InfoOverrideGroup8 = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.InfoOverrideGroup9 = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.InfoOverrideGroup10 = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.InfoOverrideGroup11 = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.InfoOverrideGroup12 = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.InfoOverrideGroup13 = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.InfoOverrideGroup14 = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.InfoOverrideGroup15 = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.InfoOverrideGroup16 = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.InfoOverrideGroup17 = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.InfoOverrideGroup18 = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.InfoOverrideGroup19 = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.InfoOverrideGroup20 = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.InfoOverrideGroup21 = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.InfoOverrideGroup22 = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.InfoOverrideGroup23 = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.InfoOverrideGroup24 = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.InfoOverrideGroup25 = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.InfoOverrideGroup26 = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.InfoOverrideGroup27 = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.InfoOverrideGroup28 = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.InfoOverrideGroup29 = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.InfoOverrideGroup30 = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.InfoOverrideGroup31 = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.InfoOverrideGroup32 = br.ReadUInt32().BinString(LookupReturn.EMPTY);
        }

        /// <summary>
        /// Casts all attributes from this object to another one.
        /// </summary>
        /// <param name="CName">CollectionName of the new created object.</param>
        /// <returns>Memory casted copy of the object.</returns>
        public override Collectable MemoryCast(string CName)
        {
            var result = new SlotOverride(CName, this.Manager);
            base.MemoryCast(this, result);
            return result;
        }

        /// <summary>
        /// Returns CollectionName, BinKey and GameSTR of this <see cref="SlotOverride"/> 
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
        /// </summary>
        /// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
        public override void Serialize(BinaryWriter bw)
        {
            byte[] array;
            using (var ms = new MemoryStream(0x90))
            using (var writer = new BinaryWriter(ms))
            {

                writer.WriteNullTermUTF8(this._collection_name);
                writer.WriteNullTermUTF8(this.InfoMainOverride);
                writer.WriteNullTermUTF8(this.InfoOverrideGroup2);
                writer.WriteNullTermUTF8(this.InfoOverrideGroup3);
                writer.WriteNullTermUTF8(this.InfoOverrideGroup4);
                writer.WriteNullTermUTF8(this.InfoOverrideGroup5);
                writer.WriteNullTermUTF8(this.InfoOverrideGroup6);
                writer.WriteNullTermUTF8(this.InfoOverrideGroup7);
                writer.WriteNullTermUTF8(this.InfoOverrideGroup8);
                writer.WriteNullTermUTF8(this.InfoOverrideGroup9);
                writer.WriteNullTermUTF8(this.InfoOverrideGroup10);
                writer.WriteNullTermUTF8(this.InfoOverrideGroup11);
                writer.WriteNullTermUTF8(this.InfoOverrideGroup12);
                writer.WriteNullTermUTF8(this.InfoOverrideGroup13);
                writer.WriteNullTermUTF8(this.InfoOverrideGroup14);
                writer.WriteNullTermUTF8(this.InfoOverrideGroup15);
                // Entries added in 2.12; older files end before them
                writer.WriteNullTermUTF8(this.InfoOverrideGroup16);
                writer.WriteNullTermUTF8(this.InfoOverrideGroup17);
                writer.WriteNullTermUTF8(this.InfoOverrideGroup18);
                writer.WriteNullTermUTF8(this.InfoOverrideGroup19);
                writer.WriteNullTermUTF8(this.InfoOverrideGroup20);
                writer.WriteNullTermUTF8(this.InfoOverrideGroup21);
                writer.WriteNullTermUTF8(this.InfoOverrideGroup22);
                writer.WriteNullTermUTF8(this.InfoOverrideGroup23);
                writer.WriteNullTermUTF8(this.InfoOverrideGroup24);
                writer.WriteNullTermUTF8(this.InfoOverrideGroup25);
                writer.WriteNullTermUTF8(this.InfoOverrideGroup26);
                writer.WriteNullTermUTF8(this.InfoOverrideGroup27);
                writer.WriteNullTermUTF8(this.InfoOverrideGroup28);
                writer.WriteNullTermUTF8(this.InfoOverrideGroup29);
                writer.WriteNullTermUTF8(this.InfoOverrideGroup30);
                writer.WriteNullTermUTF8(this.InfoOverrideGroup31);
                writer.WriteNullTermUTF8(this.InfoOverrideGroup32);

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
            int size = br.ReadInt32();
            var array = br.ReadBytes(size);

            array = Interop.Decompress(array);

            using var ms = new MemoryStream(array);
            using var reader = new BinaryReader(ms);

            this._collection_name = reader.ReadNullTermUTF8();
            this.InfoMainOverride = reader.ReadNullTermUTF8();
            this.InfoOverrideGroup2 = reader.ReadNullTermUTF8();
            this.InfoOverrideGroup3 = reader.ReadNullTermUTF8();
            this.InfoOverrideGroup4 = reader.ReadNullTermUTF8();
            this.InfoOverrideGroup5 = reader.ReadNullTermUTF8();
            this.InfoOverrideGroup6 = reader.ReadNullTermUTF8();
            this.InfoOverrideGroup7 = reader.ReadNullTermUTF8();
            this.InfoOverrideGroup8 = reader.ReadNullTermUTF8();
            this.InfoOverrideGroup9 = reader.ReadNullTermUTF8();
            this.InfoOverrideGroup10 = reader.ReadNullTermUTF8();
            this.InfoOverrideGroup11 = reader.ReadNullTermUTF8();
            this.InfoOverrideGroup12 = reader.ReadNullTermUTF8();
            this.InfoOverrideGroup13 = reader.ReadNullTermUTF8();
            this.InfoOverrideGroup14 = reader.ReadNullTermUTF8();
            this.InfoOverrideGroup15 = reader.ReadNullTermUTF8();

            // Entries added in 2.12, only in files saved by 2.12 and later
            if (ms.Position < ms.Length)
            {
                this.InfoOverrideGroup16 = reader.ReadNullTermUTF8();
                this.InfoOverrideGroup17 = reader.ReadNullTermUTF8();
                this.InfoOverrideGroup18 = reader.ReadNullTermUTF8();
                this.InfoOverrideGroup19 = reader.ReadNullTermUTF8();
                this.InfoOverrideGroup20 = reader.ReadNullTermUTF8();
                this.InfoOverrideGroup21 = reader.ReadNullTermUTF8();
                this.InfoOverrideGroup22 = reader.ReadNullTermUTF8();
                this.InfoOverrideGroup23 = reader.ReadNullTermUTF8();
                this.InfoOverrideGroup24 = reader.ReadNullTermUTF8();
                this.InfoOverrideGroup25 = reader.ReadNullTermUTF8();
                this.InfoOverrideGroup26 = reader.ReadNullTermUTF8();
                this.InfoOverrideGroup27 = reader.ReadNullTermUTF8();
                this.InfoOverrideGroup28 = reader.ReadNullTermUTF8();
                this.InfoOverrideGroup29 = reader.ReadNullTermUTF8();
                this.InfoOverrideGroup30 = reader.ReadNullTermUTF8();
                this.InfoOverrideGroup31 = reader.ReadNullTermUTF8();
                this.InfoOverrideGroup32 = reader.ReadNullTermUTF8();
            }
        }

        #endregion
    }
}
