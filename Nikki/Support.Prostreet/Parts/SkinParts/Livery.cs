using CoreExtensions.Conversions;
using CoreExtensions.IO;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text;

namespace Nikki.Support.Prostreet.Parts.SkinParts
{

    [TypeConverter(typeof(ExpandableObjectConverter))]
    [Serializable()]
    public class Livery : SubPart
    {

        [AccessModifiable()]
        [Category("Main")]
        public string LiveryName { get; set; } = String.Empty;

        [Category("Main")]
        [TypeConverter(typeof(HexConverter))]
        public uint LiveryKey => this.LiveryName.BinHash();


        [AccessModifiable()]
        [Category("Primary")]
        public string SkinName { get; set; } = String.Empty;

        [Category("Primary")]
        [TypeConverter(typeof(HexConverter))]
        public uint SkinKey => this.SkinName.BinHash();

        [AccessModifiable()]
        [Category("Primary")]
        public string VectorName { get; set; } = String.Empty;

        [Category("Primary")]
        [TypeConverter(typeof(HexConverter))]
        public uint VectorKey => this.VectorName.BinHash();

        /// <summary>
        /// First index of this livery's vinyl placements (VinylSystem::SkinRegionDatabase::LiveryTableEntry.placementStartIndex).
        /// </summary>
        [AccessModifiable()]
        [Category("Primary")]
        public uint PlacementStartIndex { get; set; }

        /// <summary>
        /// End index of this livery's vinyl placements (LiveryTableEntry.placementEndIndex).
        /// </summary>
        [AccessModifiable()]
        [Category("Primary")]
        public uint PlacementEndIndex { get; set; }

        public Livery() { }
        public Livery(BinaryReader br)
        {
            this.LiveryName = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.SkinName = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.VectorName = br.ReadUInt32().BinString(LookupReturn.EMPTY);
            this.PlacementStartIndex = br.ReadUInt32();
            this.PlacementEndIndex = br.ReadUInt32();
        }


        public override SubPart PlainCopy()
        {
            return new Livery()
            {
                LiveryName = this.LiveryName,
                SkinName = this.SkinName,
                VectorName = this.VectorName,
                PlacementStartIndex = this.PlacementStartIndex,
                PlacementEndIndex = this.PlacementEndIndex
            };
        }
        public SubPart PlainCopy(string toReplace, string replacement)
        {
            return new Livery()
            {
                LiveryName = this.LiveryName.Replace(toReplace, replacement),
                SkinName = this.SkinName.Replace(toReplace, replacement),
                VectorName = this.VectorName.Replace(toReplace, replacement),
                PlacementStartIndex = this.PlacementStartIndex,
                PlacementEndIndex = this.PlacementEndIndex
            };
        }

        public override string ToString()
        {
            return LiveryName;
        }

        internal void Write(BinaryWriter writer)
        {
            writer.WriteNullTermUTF8(this.LiveryName);
            writer.WriteNullTermUTF8(this.SkinName);
            writer.WriteNullTermUTF8(this.VectorName);
            writer.Write(this.PlacementStartIndex);
            writer.Write(this.PlacementEndIndex);
        }

        internal void Read(BinaryReader reader)
        {
            this.LiveryName = reader.ReadNullTermUTF8();
            this.SkinName = reader.ReadNullTermUTF8();
            this.VectorName = reader.ReadNullTermUTF8();
            this.PlacementStartIndex = reader.ReadUInt32();
            this.PlacementEndIndex = reader.ReadUInt32();
        }
    }
}
