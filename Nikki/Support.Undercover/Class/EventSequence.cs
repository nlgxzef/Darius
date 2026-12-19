using CoreExtensions.Conversions;
using CoreExtensions.IO;
using CoreExtensions.Text;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Interface;
using Nikki.Support.Undercover.Framework;
using Nikki.Utils;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;



namespace Nikki.Support.Undercover.Class {
    #region EventSequence BinBlock
    public class EventSequence : Collectable, IAssembly
    {

        #region Properties

        [Browsable(false)]
        public override GameINT GameINT => this.Manager == null ? GameINT.Undercover : this.Manager.GameINT;

        [Browsable(false)]
        public override string GameSTR => this.Manager == null ? GameINT.Undercover.ToString() : this.Manager.GameSTR;

        [Browsable(false)]
        public Manager<EventSequence> Manager { get; set; }

        private string _collection_name;
        [AccessModifiable()]
        [Category("Main")]
        public override string CollectionName {
            get => this._collection_name;
            set {
                this.Manager?.CreationCheck(value);
                this._collection_name = value;
            }
        }

        //[Category("Main")]
        //[TypeConverter(typeof(HexConverter))]
        //public uint BinKey => this._collection_name.BinHash();

        //[Category("Main")]
        //[TypeConverter(typeof(HexConverter))]
        //public uint VltKey => this._collection_name.VltHashRaw();


        [Category("Secondary - Raw CARP Data")]
        public virtual UDataHeader CARP { get; set; }

        [Category("Primary")]
        [TypeConverter(typeof(ExpandableListConverter<CARP_EntryPoint>))]
        public List<CARP_EntryPoint> EntryPoints {
            get {
                // events added while this script is shown or read are of its game
                CARP_EventsList.EventTypeEditorData.Game = this.GameINT;
                return this._entryPoints;
            }
            set => this._entryPoints = value;
        }

        private List<CARP_EntryPoint> _entryPoints = new List<CARP_EntryPoint>();

        [Category("Secondary - Lost")]
        [TypeConverter(typeof(ExpandableListConverter<CARP_Actions>))]
        public List<CARP_Actions> UnlinkedActions { get; set; } = new List<CARP_Actions>();

        [Category("Secondary - Lost")]
        [TypeConverter(typeof(ExpandableListConverter<CARP_EventsList>))]
        public List<CARP_EventsList> UnlinkedEventsLists { get; set; } = new List<CARP_EventsList>();

        /// <summary>
        /// Event triggers no entry point leads to; they are kept and written back.
        /// </summary>
        [Category("Secondary - Lost")]
        [TypeConverter(typeof(ExpandableListConverter<CARP_EventTriggers>))]
        public List<CARP_EventTriggers> UnlinkedEventTriggers { get; } = new List<CARP_EventTriggers>();

        /// <summary>
        /// Where the string table starts past a 256-byte boundary from the CARP header: 0 or 8, as the file had it.
        /// </summary>
        [Browsable(false)]
        public int Phase { get; protected set; }

        /// <summary>
        /// Whether reading keeps the file's bytes, names and string order so an unchanged script writes back as it was.
        /// NFS World keeps its own.
        /// </summary>
        protected virtual bool KeepsFileLayout => true;

        private byte[] _original;
        private byte[] _assembled;
        private List<string> _names;
        private HashSet<uint> _loadNames;
        private List<string> _singles;

        #endregion

        #region Main

        public EventSequence() {
            CARP = new UDataHeader(); //TODO should be UGroup
        }

        public EventSequence(string CName, Manager<EventSequence> manager) {
            this.Manager = manager;
            this.CollectionName = CName;
            CName.VltHashRaw();
            CARP = new UDataHeader(); //TODO should be UGroup
        }

        public EventSequence(BinaryReader br, Manager<EventSequence> manager) {
            this.Manager = manager;
            CARP = new UDataHeader(); //TODO should be UGroup
            this.Disassemble(br);
            this.CollectionName.BinHash();
        }

        #endregion

        #region Methods

        public virtual void Assemble(BinaryWriter bw) {
            var data = this.AssembleScript();
            var unchanged = this._original != null && this._assembled != null && data.AsSpan().SequenceEqual(this._assembled);
            bw.Write(unchanged ? this._original : data);
        }

        private static bool IsHexKey(string name) => name != null && name.Length == 10 && name.StartsWith("0x") && name.TryHexStringToUInt32(out _);

        // a name stands for its hash; a hash with no name known stands in as its hex value
        private static uint NameKey(string name) => IsHexKey(name) && name.TryHexStringToUInt32(out var key) ? key : name.VltHashRaw();

        // the strings come first after the record headers; where they start tells the place of all records
        private static int ReadPhase(byte[] data) {
            var position = 8;
            while (position + 4 <= data.Length && BitConverter.ToUInt32(data, position) == 0x11111111) position += 4;

            var carp = position + 0x10;
            if (carp + 0x20 > data.Length) return 0;

            var strings = carp + 0x10 + BitConverter.ToInt32(data, carp + 0x1C);
            return (strings - carp) % 0x10 == 8 ? 8 : 0;
        }

        /// <summary>
        /// Writes the script the way the game's files are laid out: the string table 0 or 8 bytes past a 256-byte boundary
        /// from the CARP header (as read), and the end padded to 32 bytes from it.
        /// </summary>
        private byte[] AssembleScript() {
            using var ms = new MemoryStream();
            using var bw = new BinaryWriter(ms);

            this.FlattenCARP();

            // the strings only name hashes for reading; the game's files list some names nothing uses and leave out some
            // that are used, so the names read are kept as they were, and only names of hashes added since come after them;
            // a hash not known stands in as its hex value, which is not a name
            if (this.CARP.Children.Count > 0 && this.CARP.Children[0].InnerData is CARP_UnhasherStrings names) {
                // names are told apart by hash: a hash read with no name known may get one from a script read later
                this._loadNames ??= new HashSet<uint>(names.Select(NameKey));

                if (this._names != null) {
                    var kept = new CARP_UnhasherStrings();
                    kept.AddRange(this._names);

                    foreach (var name in names) {
                        if (!this._loadNames.Contains(NameKey(name)) && !kept.Contains(name) && !IsHexKey(name)) kept.AddVltHashSorted(name);
                    }

                    this.CARP.Children[0].InnerData = kept;
                } else names.RemoveAll(IsHexKey);
            }

            bw.WriteEnum(BinBlockID.NISScript);
            bw.Write(-1);
            var start = bw.BaseStream.Position;
            bw.Write(0x11111111);
            bw.Write(0x11111111);
            bw.Write(-1);
            bw.Write(0);
            bw.Write(0);
            bw.Write(0);
            var carp = bw.BaseStream.Position;

            this.CARP.WriteRecursive(bw); //first time to get proper header length + store fOffsets
            bw.FastAlignWriter(0x100, carp + this.Phase); //Strings align
            this.CARP.WriteDataRecursive(bw); //write data + grab fSize, DataFlags, fCount, fPointer

            // the script ends padded to 32 bytes from its start
            var end = carp + (ms.Length - carp + 0x1F) / 0x20 * 0x20;
            ms.SetLength(end);

            bw.BaseStream.Position = carp;
            this.CARP.WriteRecursive(bw); //write headers a second time to put proper values

            bw.BaseStream.Position = start - 4;
            bw.Write((int)(end - start));
            bw.BaseStream.Position = start + 8;
            bw.Write((int)(end - carp));

            return ms.ToArray();
        }

        /// <summary>
        /// Finds the event triggers the entry points do not lead to.
        /// </summary>
        protected void FindLostEventTriggers() {
            this.UnlinkedEventTriggers.Clear();
            if (this.CARP?.Children == null) return;

            var linked = new HashSet<CARP_EventTriggers>(ReferenceEqualityComparer.Instance);

            foreach (var entry in this.EntryPoints) {
                foreach (var sequence in entry.EventSequences) {
                    if (sequence.Element == null) continue;
                    foreach (var trigger in sequence.Element.EventTriggers) if (trigger.Element != null) linked.Add(trigger.Element);
                }
            }

            foreach (var child in this.CARP.Children) {
                if (child.InnerData is CARP_EventTriggers triggers && !linked.Contains(triggers)) this.UnlinkedEventTriggers.Add(triggers);
            }
        }

        /// <summary>
        /// Event triggers no entry point leads to, which are written as well.
        /// </summary>
        protected virtual IEnumerable<CARP_EventTriggers> LostEventTriggers => this.UnlinkedEventTriggers;

        /// <summary>
        /// Collects the strings, actions, sequences, triggers and events of the entry points into <see cref="CARP"/>, sorted
        /// and indexed, ready to be written.
        /// </summary>
        protected void FlattenCARP() {
            // single strings keep the order they were read in, also the ones nothing uses; new ones are added to them
            var SingleStrings = this._singles == null ? new List<string>() : new List<string>(this._singles);
            var EntryNameStrings = new List<string>();
            var UnhasherStrings = new CARP_UnhasherStrings();

            var EntryPoints = new List<CARP_EntryPoint>();

            var Actions = new List<CARP_Actions>();
            var EventSequences = new List<CARP_EventSequences>();
            var EventTriggers = new List<CARP_EventTriggers>();
            var EventsLists = new List<CARP_EventsList>();

            //CARP_EntryPoint,
            //CARP_UnhasherStrings, CARP_SingleString, CARP_EntryName,
            //CARP_Actions, CARP_EventSequences, CARP_EventTriggers, CARP_EventsList
            foreach (var entry in this.EntryPoints) {
                entry.CollectDataRecursive(UnhasherStrings, SingleStrings, EntryNameStrings, Actions, EventSequences, EventTriggers, EventsLists);
                EntryPoints.AddCountSorted(entry);
                //for linking : use list size as index
            }

            
            foreach (var act in this.UnlinkedActions) {
                act.CollectDataRecursive(UnhasherStrings, SingleStrings, EntryNameStrings, Actions, EventSequences, EventTriggers, EventsLists);
                Actions.AddCountSorted(act);
            }
            foreach (var evt in this.UnlinkedEventsLists) {
                evt.CollectDataRecursive(UnhasherStrings, SingleStrings, EntryNameStrings, Actions, EventSequences, EventTriggers, EventsLists);
                EventsLists.AddCountSorted(evt);
            }
            foreach (var trg in this.LostEventTriggers) {
                trg.CollectDataRecursive(UnhasherStrings, SingleStrings, EntryNameStrings, Actions, EventSequences, EventTriggers, EventsLists);
                if (!EventTriggers.Contains(trg)) EventTriggers.AddCountSorted(trg);
            }


            foreach (var entry in this.EntryPoints) {
                //fix index
                entry.CollectDataRecursive(UnhasherStrings, SingleStrings, EntryNameStrings, Actions, EventSequences, EventTriggers, EventsLists);
            }
            foreach (var actions in UnlinkedActions) {
                //fix index
                actions.CollectDataRecursive(UnhasherStrings, SingleStrings, EntryNameStrings, Actions, EventSequences, EventTriggers, EventsLists);
            }
            foreach (var el in UnlinkedEventsLists) {
                //fix index
                el.CollectDataRecursive(UnhasherStrings, SingleStrings, EntryNameStrings, Actions, EventSequences, EventTriggers, EventsLists);
            }
            foreach (var trg in this.LostEventTriggers) {
                //fix index
                trg.CollectDataRecursive(UnhasherStrings, SingleStrings, EntryNameStrings, Actions, EventSequences, EventTriggers, EventsLists);
            }


            CARP.Children = new List<UDataHeader>();
            //already sorted if done this way
            //TODO actions, entrypoints, eventsequences,triggers and lists are sorted by hash (strings and entry names not, but strings start from 1)
            CARP.Children.Add(new UDataHeader(UnhasherStrings, (uint)(UDataHeader.stringToInt("Strs")))); //Strs
            foreach (var s in SingleStrings) {
                var cS = new CARP_SingleString {Name = s};
                CARP.Children.Add(new UDataHeader(cS, (uint)(UDataHeader.stringToInt("cS") | SingleStrings.IndexOf(s)+1)));
            }
            foreach (var eA in Actions) CARP.Children.Add(new UDataHeader(eA, (uint)(UDataHeader.stringToInt("eA") | Actions.IndexOf(eA))));
            foreach (var eE in EntryPoints) CARP.Children.Add(new UDataHeader(eE, (uint)(UDataHeader.stringToInt("eE") | EntryPoints.IndexOf(eE))));
            foreach (var eS in EventSequences) CARP.Children.Add(new UDataHeader(eS, (uint)(UDataHeader.stringToInt("eS") | EventSequences.IndexOf(eS))));
            foreach (var eT in EventTriggers) CARP.Children.Add(new UDataHeader(eT, (uint)(UDataHeader.stringToInt("eT") | EventTriggers.IndexOf(eT))));
            foreach (var el in EventsLists) CARP.Children.Add(new UDataHeader(el, (uint)(UDataHeader.stringToInt("el") | EventsLists.IndexOf(el))));
            foreach (var s in EntryNameStrings) {
                var iN = new CARP_EntryName {Name = s};
                CARP.Children.Add(new UDataHeader(iN, (uint)(UDataHeader.stringToInt("iN") | EntryNameStrings.IndexOf(s))));
            }
        }

        public virtual void Disassemble(BinaryReader eabr) {
            CARP_EventsList.EventTypeEditorData.Game = this.GameINT;

            var br = (EndiannessAwareBinaryReader)eabr;

            var chunkStart = br.BaseStream.Position;
            br.ReadUInt32(); //bChunk ID
            var chunkEnd = br.BaseStream.Position + 4 + br.ReadInt32(); //bChunk length
            
            while (br.ReadUInt32() == 0x11111111) { }
            br.BaseStream.Position -= 4; //skip alignment

            // inner data length (block length - 24)=544
            var CARPSize = br.ReadUInt32();
            br.ReadUInt32(); //0
            br.ReadUInt32(); //0
            br.ReadUInt32(); //0

            var CARPStart = br.BaseStream.Position;
            bool isBE = false;
            if (br.ReadUInt32() == 0x50524143) {
                //make read compatible with X360; saving not supported!
                isBE = true;
                br._endianness = Endianness.Big;
            }
            br.BaseStream.Position -= 4;

            CARP.Disassemble(br);
            if (!CARP.isType("CARP")) Console.Error.WriteLine("Not a CARP block !");
            CARP.readRecursive(br);
            CARP.readDataRecursive(br); //just to look cleaner, could be done in readRecursive with going back and forth
            if (isBE) br._endianness = Endianness.Little;

            CARP.RebuildFieldsRecursive(CARP); //rebuild tree, assign dependencies and strings directly

            if (CARP.GetEntry("iN", 0) != null) {
                _collection_name = ((CARP_EntryName)CARP.GetEntry("iN", 0)).Name;
                int i = 1;
                while (true) {
                    var curIn = CARP.GetEntry("iN", i++);
                    if (curIn == null) break;
                    _collection_name += ", " + ((CARP_EntryName)curIn).Name;
                }
            } else _collection_name = $"EventSequence #{this.Manager.Count}";

            { //get entry points, the main method of editing data
                int i = 0;
                while (true) {
                    var curIn = CARP.GetEntry("eE", i++);
                    if (curIn == null) break;
                    EntryPoints.Add((CARP_EntryPoint)curIn);
                }
            }


            //look for unlinked actions and events lists
            var Actions = new List<CARP_Actions>();
            var EventsLists = new List<CARP_EventsList>();

            foreach (var ep in this.EntryPoints) {
                ep.CheckForLostChildren(Actions, EventsLists);
            }


            foreach (var child in CARP.Children) if (child.InnerData != null) {
                    if (child.InnerData.GetType() == typeof(CARP_Actions)) {
                        //Console.WriteLine($"Checking action {child.InnerData.ToString()}");
                        bool found = false;
                        foreach (var act in Actions) {
                            if (child.InnerData.GetCount() == act.GetCount()) {
                                found = true;
                                break;
                            }
                        }
                        if (!found) {
                            //Console.WriteLine($"Unlinked action found : {child.InnerData.ToString()}");
                            UnlinkedActions.Add(((CARP_Actions)child.InnerData));
                        }
                    } else if (child.InnerData.GetType() == typeof(CARP_EventsList)) {
                        //Console.WriteLine($"Checking events list {child.InnerData.ToString()}");
                        bool found = false;
                        foreach (var act in EventsLists) {
                            if (child.InnerData.GetCount() == act.GetCount()) {
                                found = true;
                                break;
                            }
                        }
                        foreach (var act in UnlinkedActions) {
                            foreach (var evt in act.Actions) {
                                if (child.InnerData.GetCount() == evt.Element.GetCount()) {
                                    found = true;
                                    break;
                                }
                            }
                            foreach (var evt in act.TimedActions) {
                                if (child.InnerData.GetCount() == evt.Element.GetCount()) {
                                    found = true;
                                    break;
                                }
                            }
                        }
                        if (!found) {
                            //Console.WriteLine($"Unlinked events list found : {child.InnerData.ToString()}");
                            UnlinkedEventsLists.Add(((CARP_EventsList)child.InnerData));
                        }
                    }

                }



            //LOAD -> REBUILD TREE FOR BETTER EDITING (! : lost ones eg in AmberTraffic_seq)
            //SAVE -> REGENERATE INDICES, COLLECT STRINGS, UNHASHES AND FLATTEN TO CARP STRUCTURE + SORT BY ID





            br.BaseStream.Position = CARPStart + CARPSize;

            // keeps what the file had, so that a script nothing was changed in writes back byte for byte
            if (this.KeepsFileLayout && !isBE) {
                this.FindLostEventTriggers();
                this._names = this.CARP?.Children?.Count > 0 && this.CARP.Children[0].InnerData is CARP_UnhasherStrings names ? new List<string>(names) : null;
                this._singles = new List<string>();
                if (this.CARP?.Children != null) foreach (var child in this.CARP.Children) if (child.InnerData is CARP_SingleString single) this._singles.Add(single.Name);
                this._loadNames = null;

                var end = Math.Max(br.BaseStream.Position, chunkEnd);
                br.BaseStream.Position = chunkStart;
                this._original = br.ReadBytes((int)(end - chunkStart));
                br.BaseStream.Position = end;

                this.Phase = ReadPhase(this._original);
                this._assembled = this.AssembleScript();
            }
        }

        /// <summary>
        /// Casts all attributes from this object to another one.
        /// </summary>
        /// <param name="CName">CollectionName of the new created object.</param>
        /// <returns>Memory casted copy of the object.</returns>
        public override Collectable MemoryCast(string CName) {
            // An exact copy: written and read back the way saving and reloading does, as this game's own type
            byte[] data;
            using (var ms = new MemoryStream())
            using (var bw = new BinaryWriter(ms)) {
                this.Assemble(bw);
                data = ms.ToArray();
            }

            EventSequence result;
            using (var ms = new MemoryStream(data))
            using (var br = new EndiannessAwareBinaryReader(ms)) {
                result = (EventSequence)Activator.CreateInstance(this.GetType(), br, this.Manager);
            }

            result.RenameEntryPoints(CName);
            return result;
        }

        /// <summary>
        /// Renames the entry points, since the file keeps no collection name: a file names an event sequence after its
        /// entry points, listed by hash and joined with ", ".
        /// </summary>
        /// <param name="cname">New name; one name per entry point, separated by ", ".</param>
        private void RenameEntryPoints(string cname) {
            var names = new List<string>();
            foreach (var entry in this.EntryPoints) if (!names.Contains(entry.Name)) names.AddVltHashSorted(entry.Name);

            if (names.Count == 0) {
                throw new ArgumentException($"{this.CollectionName} has no entry points to carry the name {cname}");
            }

            var parts = names.Count == 1 ? new[] { cname } : cname.Split(", ");

            if (parts.Length != names.Count) {
                throw new ArgumentException($"{this.CollectionName} has {names.Count} entry points: give {names.Count} new names separated by \", \"");
            }

            var sorted = new List<string>();
            foreach (var part in parts) {
                if (String.IsNullOrWhiteSpace(part) || sorted.Contains(part)) throw new ArgumentException($"Entry point names in {cname} must be distinct and not empty");
                sorted.AddVltHashSorted(part);
            }

            if (String.Join(", ", sorted) != cname) {
                throw new ArgumentException($"Files list entry points by hash: name the copy {String.Join(", ", sorted)}");
            }

            // the n-th name by hash replaces the n-th one by hash
            foreach (var entry in this.EntryPoints) entry.Name = parts[names.IndexOf(entry.Name)];
            this._collection_name = cname;
        }

        public override string ToString()
        {
            return $"Collection Name: {this.CollectionName} | " +
                   //$"BinKey: {this.BinKey:X8} | " +
                   $"Game: {this.GameSTR}";
        }

        #endregion

        #region Serialization

        /// <summary>
        /// Serializes instance into a byte array and stores it in the file provided.
        /// </summary>
        /// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
        public virtual void Serialize(BinaryWriter bw) {
            byte[] array;
            using (var ms = new MemoryStream(0x300))
            using (var writer = new BinaryWriter(ms)) {
                this.Assemble(writer);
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
        public virtual void Deserialize(BinaryReader br) {
            int size = br.ReadInt32();
            var array = br.ReadBytes(size);

            array = Interop.Decompress(array);

            using var ms = new MemoryStream(array);
            using var reader = new EndiannessAwareBinaryReader(ms);

            this.Disassemble(reader);
        }

        #endregion
    }
    #endregion


    #region UData Enums

    [Flags]
    public enum DataFlagsEnum : byte {
        //UData flags

        fNone = 0,

        /// <summary>
        /// If set, the UData uses 2-byte magic and an index "AA\0\i".
        /// </summary>
        fIndexed = 1 << 0,

        /// <summary>
        /// If set, uses a pointer relative to the header entry offset.
        /// </summary>
        fEmbedded = 1 << 1,

        /// <summary>
        /// Unknown.
        /// </summary>
        fAllocated = 1 << 2,

        /// <summary>
        /// Unknown.
        /// </summary>
        fAllocatedBE = 0x20,

        /// <summary>
        /// If set, uses a pointer relative to the header entry offset.
        /// </summary>
        fEmbeddedBE = 0x40,

        /// <summary>
        /// If set, the UData uses 2-byte magic and an index "AA\0\i".
        /// </summary>
        fIndexedBE = 0x80,

        /// <summary>
        /// Mask for the Section argument.
        /// </summary>
        fSection = 0x8F,

        //UGroup flags

        /// <summary>
        /// UGroup flag.
        /// </summary>
        fDataSorted = 1 << 3, //additional flags for UGroup

        /// <summary>
        /// UGroup flag.
        /// </summary>
        fGroupSorted = 1 << 4,

        /// <summary>
        /// UGroup flag.
        /// </summary>
        fGroupSortedBE = 0x08,

        /// <summary>
        /// UGroup flag.
        /// </summary>
        fDataSortedBE = 0x10
    }

    #endregion

    public static class CARP_Utils {
        public static string TagString(this uint fTag) {
            return (((fTag >> 8) & 0xff) == 0) ?
                    $"{(char)((fTag >> 24) & 0xff)}{(char)((fTag >> 16) & 0xff)} #{(fTag & 0xff)}"
                    :
                    $"{(char)((fTag >> 24) & 0xff)}{(char)((fTag >> 16) & 0xff)}{(char)((fTag >> 8) & 0xff)}{(char)(fTag & 0xff)}";
        }

        public static void AddCountSorted(this IList list, UData element) {
            var count = element.GetCount();
            int i = 0;
            for (i = 0; i < list.Count; i++) {
                var e = (UData)list[i];
                if (e.GetCount() > count) {
                    list.Insert(i, element);
                    return;
                }
            }
            list.Insert(i, element);
        }

        public static void AddVltHashSorted(this IList list, string element) {
            var hash = element.VltHashRaw();
            int i = 0;
            for (i = 0; i < list.Count; i++) {
                var e = (string)list[i];
                if (e.VltHashRaw() > hash) {
                    list.Insert(i, element);
                    return;
                }
            }
            list.Insert(i, element);
        }
    }



    [TypeConverter(typeof(ExpandableObjectConverter))]
    public interface UData {
        public void Disassemble(BinaryReader br, uint length);
        public uint Assemble(BinaryWriter bw);
        public uint GetCount();
        public bool IsIndexed();
        public void RebuildFields(UDataHeader CARP);
    }


    [TypeConverter(typeof(CARPHeaderConverter))]
    public class UDataHeader {

        /// <summary>
        /// UData tag: CARP, Strs, eA\0\i, etc.
        /// </summary>
        public uint fTag;

        /// <summary>
        /// UData flags.
        /// </summary>
        public DataFlagsEnum DataFlags;
        //CARP UGroup is    fEmbedded | fDataSorted | fGroupSorted
        //Strs UData is     fEmbedded
        //other UData are   fIndexed | fEmbedded

        /// <summary>
        /// UData size in bytes.
        /// </summary>
        public uint fSize;

        /// <summary>
        /// Number of entries in UGroup, number of strings in UData or unique hash.
        /// </summary>
        public uint fCount;

        //[TypeConverter(typeof(HexConverter))]
        //public uint UniqueHash { get => fCount; }
        //public string UniqueName { get => fCount.VltString(LookupReturn.EMPTY); }        

        /// <summary>
        /// UData read offset, relative to the header entry offset if fEmbedded.
        /// </summary>
        public uint fPointer;

        /// <summary>
        /// UData header entry offset.
        /// </summary>
        public uint fOffset;

        [Browsable(false)]
        public string Type { get => fTag.TagString(); }

        [TypeConverter(typeof(ExpandableListConverter<UDataHeader>))]
        public List<UDataHeader> Children { get; set; }
        public UData InnerData;

        public UDataHeader() {}

        public UDataHeader(UData data, uint tag) {
            this.InnerData = data;
            this.fTag = tag;
        }

        public override string ToString() {
            if (InnerData != null) return InnerData.ToString();
            return $"{Type} - Data is NULL";
        }

        public uint Assemble(BinaryWriter bw) {
            var startPos = bw.BaseStream.Position;
            bw.Write(fTag);
            if (isType("CARP")) {
                //write UGroup flags and size
                //if (bw._endianness == Endianness.Little) {
                    bw.Write((fSize << 5) | (byte)DataFlags);
                //} else {
                    //bw.Write((uint)((fSize & 0x7ffffff) | ((byte)DataFlags << 27)));
                //}
            } else {
                //write UData flags and size
                //if (bw._endianness == Endianness.Little) {
                    bw.Write((fSize << 8) | (byte)DataFlags);
                //} else {
                    //bw.Write((uint)((fSize & 0xffffff) | ((byte)DataFlags << 24)));
                //}
            }
            bw.Write(fCount);
            bw.Write(fPointer);
            return (uint)(bw.BaseStream.Position - startPos);
        }

        public void Disassemble(BinaryReader eabr) {
            var br = (EndiannessAwareBinaryReader) eabr;
            fOffset = (uint)br.BaseStream.Position;

            fTag = br.ReadUInt32();


            //DataFlags = br.ReadEnum<DataFlagsEnum>();
            //if (br._endianness == Endianness.Big) br.ReadByte();
            //fSize = br.ReadUInt16(); //shitty workaround i know
            //if (br._endianness == Endianness.Little) br.ReadByte();


            fSize = br.ReadUInt32();
            if (isType("CARP")) {
                //read UGroup flags and size
                if (br._endianness == Endianness.Little) {
                    DataFlags = (DataFlagsEnum)(fSize & 0x1f);
                    fSize >>= 5;
                } else {
                    DataFlags = (DataFlagsEnum)(fSize >> 27);
                    fSize = fSize & 0x7ffffff;
                }
            } else {
                //read UData flags and size
                if (br._endianness == Endianness.Little) {
                    DataFlags = (DataFlagsEnum)(fSize & 0xff);
                    fSize >>= 8;
                } else {
                    DataFlags = (DataFlagsEnum)(fSize >> 24);
                    fSize = fSize & 0xffffff;
                }
            }

            fCount = br.ReadUInt32(); //numEntries
            fPointer = br.ReadUInt32(); //dataOffset
        }

        public virtual UData readEntry(BinaryReader br) {
            br.BaseStream.Position = fOffset + fPointer;
            switch (fTag) {
                case 0x43415250: //CARP, UGroup so no associated data block
                    return null;
                case 0x53747273: //Strs
                    var srtS = new CARP_UnhasherStrings();
                    srtS.Disassemble(br, fSize);
                    return srtS;

                default:
                    switch (fTag & 0xffff0000) {
                        case 0x63530000: //cS, generic string
                            var cS = new CARP_SingleString();
                            cS.Disassemble(br, fSize);
                            return cS;
                        case 0x65410000: //eA
                            var eA = new CARP_Actions();
                            eA.Disassemble(br, fSize);
                            return eA;
                        case 0x65450000: //eE, root type of thing
                            var eE = new CARP_EntryPoint();
                            eE.Disassemble(br, fSize);
                            return eE;
                        case 0x65530000: //eS
                            var eS = new CARP_EventSequences(this.fCount);
                            eS.Disassemble(br, fSize);
                            return eS;
                        case 0x65540000: //eT
                            var eT = new CARP_EventTriggers(this.fCount);
                            eT.Disassemble(br, fSize);
                            return eT;
                        case 0x656C0000: //el
                            var el = new CARP_EventsList();
                            el.Disassemble(br, fSize);
                            return el;
                            //cS
                        case 0x694E0000: //iN, instance name ?
                            var iN = new CARP_EntryName();
                            iN.Disassemble(br, fSize);
                            return iN;
                        default:
                            Console.Error.WriteLine($"CARP : Unknown block type {fTag:X8} / {Type} at offset {fOffset:X8}");
                            return null;
                    }
            }
        }

        public UData GetEntry(String entryName, int entryNum = 0) {
            if (Children != null) {
                foreach (var chil in Children) {
                    var r = chil.GetEntry(entryName, entryNum);
                    if (r != null) return r;
                }
            }
            if (this.fTag == (stringToInt(entryName) | entryNum)) return this.InnerData;
            return null;
        }

        public UData GetEntry(uint tag) {
            if (Children != null) {
                foreach (var chil in Children) {
                    var r = chil.GetEntry(tag);
                    if (r != null) return r;
                }
            }
            if (this.fTag == tag) return this.InnerData;
            return null;
        }


        public virtual UDataHeader CreateChild() {
            return new UDataHeader();
        }

        public uint readRecursive(BinaryReader br, uint maxChildren = uint.MaxValue) {
            uint num = 0;

            if (fSize == 0) { //workaround to tell UGroup apart from UData
                /*
                 * ! Strings (Strs) has number of strings as fCount
                 */
                num = fCount;
                if (num > 0) {
                    Children = new List<UDataHeader>();
                    //Console.WriteLine($"Reading {num} children for {Type}");
                }
                //if (num > 1000) throw new Exception("thats not right");
                for (uint i = 0; i < num; i++) {
                    var child = this.CreateChild();
                    child.Disassemble(br);
                    Children.Add(child);
                    if (i >= maxChildren) {
#if DEBUG
                        Console.WriteLine($"Invalid CARP hierarchy at offset {br.BaseStream.Position}");
#endif
                        break;
                    }
                    //Console.WriteLine($"Child {i} is {child.Type}");
                    i += child.readRecursive(br, num - i - 1); //guardrail
                }
                //if (num > 0) Console.WriteLine($"End of {Type}");
            }
            return num;
        }

        public void readDataRecursive(EndiannessAwareBinaryReader br) {
            if ((DataFlags & (br._endianness == Endianness.Little ? DataFlagsEnum.fEmbedded : DataFlagsEnum.fEmbeddedBE)) != 0) {
                InnerData = readEntry(br);
            }
            if (Children != null) foreach (var child in Children) child.readDataRecursive(br);
        }

        public void WriteRecursive(BinaryWriter bw) {
            this.fOffset = (uint)bw.BaseStream.Position;
            this.Assemble(bw); //UDataHeader might be wrong on the first call since the parameters are set in WriteDataRecursive, used to get fOffset and write header length
            if (Children != null) foreach (var child in Children) child.WriteRecursive(bw);
        }

        public void WriteDataRecursive(BinaryWriter bw) {
            //Console.WriteLine($"Writing data for {this.fTag.TagString()}");
            var _dataStart = bw.BaseStream.Position;
            if (InnerData != null) {
                //UData
                DataFlags = DataFlagsEnum.fEmbedded;
                if (InnerData.IsIndexed()) DataFlags |= DataFlagsEnum.fIndexed;
                fSize = InnerData.Assemble(bw);
                fCount = InnerData.GetCount();
                fPointer = (uint)(_dataStart - this.fOffset);
            } else {
                //UGroup
                DataFlags = DataFlagsEnum.fEmbedded | DataFlagsEnum.fDataSorted | DataFlagsEnum.fGroupSorted;
                fSize = 0;
                fCount = Children == null ? 0 : (uint)Children.Count;
                fPointer = 1; //TODO always that ?
            }

            bw.FastAlignWriter(16, _dataStart);
            if (Children != null ) foreach (var child in Children) child.WriteDataRecursive(bw);
        }


        public void RebuildFieldsRecursive(UDataHeader CARP) {
            if (InnerData != null) InnerData.RebuildFields(CARP);
            if (Children != null) foreach (var child in Children) child.RebuildFieldsRecursive(CARP);
        }



        public bool isType(string type) {
            return this.fTag == stringToInt(type);
        }

        public static int stringToInt(string s) {
            var bytes = ASCIIEncoding.ASCII.GetBytes(s);
            int i = 0;
            if (s.Length > 0) i |= bytes[0] << 24;
            if (s.Length > 1) i |= bytes[1] << 16;
            if (s.Length > 2) i |= bytes[2] << 8;
            if (s.Length > 3) i |= bytes[3];
            return i;
        }
    }


    #region Data Block Helpers

    public interface Link<T> {
        public T Element { get; }
    }


    //[TypeConverter(typeof(LinkConverter<CARP_EventsList>))] //linkconverter is fucked
    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class ActionLink : Link<CARP_EventsList> {
        //UDataHeader CARP;
        //public ActionLink(UDataHeader carp) {
            //CARP = carp;
        //}

        public ActionLink() {
            this.Element = new CARP_EventsList();
        }

        public ActionLink(BinaryReader br) {
            _Hash = br.ReadUInt32();
        }

        public void Disassemble(BinaryReader br) {
            _RefElement = br.ReadUInt32();
            //Element = (CARP_EventsList)carp.GetEntry(_RefElement);
        }

        public string NameHash { get => _Hash.VltString(LookupReturn.EMPTY); set => _Hash = value.VltHashRaw(); }
        [Browsable(false)]
        public uint _Hash;  //{ get => Element._hash1; }

        public uint _RefElement;
        public CARP_EventsList Element { get; set; }

        public override string ToString() {

            return $"{NameHash} - {Element}";
        }
    }

    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class TimedAction {
        //UDataHeader CARP;
        //public TimedAction(UDataHeader carp) {
        //    CARP = carp;
        //}
        public TimedAction() {
            this.Element = new CARP_EventsList();
        }

        public TimedAction(BinaryReader br) {
            Time = br.ReadSingle();
        }
        public void Disassemble(BinaryReader br) {
            _RefElement = br.ReadUInt32();
            //Element = (CARP_EventsList)carp.GetEntry(_RefElement);
        }

        public float Time { get; set; }

        public uint _RefElement;
        public CARP_EventsList Element { get; set; }

        public override string ToString() {
            return $"{Time} - {Element}";
        }
    }

    //[TypeConverter(typeof(LinkConverter<CARP_EventSequences>))]
    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class EventSequenceLink : Link<CARP_EventSequences> {
        //UDataHeader CARP;
        //public EventSequenceLink(UDataHeader carp) {
        //    CARP = carp;
        //}

        public EventSequenceLink() {
            this.Element = new CARP_EventSequences();
        }

        public EventSequenceLink(BinaryReader br) {
            _readHash = br.ReadUInt32();
            _hasReadHash = true;
        }

        public void Disassemble(BinaryReader br) {
            _RefElement = br.ReadUInt32();
            //Element = (CARP_EventSequences)carp.GetEntry(_RefElement);
        }
        public string NameHash { get => _Hash.VltString(LookupReturn.EMPTY); } //set => _Hash = value.VltHashRaw();
        /// <summary>
        /// Hash the link was read with, kept while the link leads to the sequence it led to when read: NFS World's files
        /// at times name a sequence by another hash than its own.
        /// </summary>
        [Browsable(false)]
        public uint _Hash {
            get {
                if (_hasReadHash && _readElement == null && Element != null) _readElement = Element;
                return _hasReadHash && ReferenceEquals(Element, _readElement) ? _readHash : Element._nameHash;
            }
        }

        private readonly uint _readHash;
        private readonly bool _hasReadHash;
        private CARP_EventSequences _readElement;

        public uint _RefElement;
        public CARP_EventSequences Element { get; set; }

        public override string ToString() {
            //return $"{NameHash} - ref to {_RefElement.TagString()}: {Element}";
            return Element.ToString();
        }
    }

    //[TypeConverter(typeof(LinkConverter<CARP_EventTriggers>))]
    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class EventTriggerLink : Link<CARP_EventTriggers> {
        //UDataHeader CARP;
        //public EventTriggerLink(UDataHeader carp) {
        //    CARP = carp;
        //}
        public EventTriggerLink() {
            this.Element = new CARP_EventTriggers();
        }

        public EventTriggerLink(BinaryReader br) {
            _readHash = br.ReadUInt32();
            _hasReadHash = true;
        }
        public void Disassemble(BinaryReader br) {
            _RefElement = br.ReadUInt32();
            //Element = (CARP_EventTriggers)carp.GetEntry(_RefElement);
        }
        public string NameHash { get => Hash.VltString(LookupReturn.EMPTY); } //set => _Hash = value.VltHashRaw();
        //[Browsable(false)]
        /// <summary>
        /// Hash the link was read with, kept while the link leads to the trigger it led to when read: NFS World's files
        /// at times name a trigger by another hash than its own.
        /// </summary>
        [TypeConverter(typeof(HexConverter))]
        public uint Hash {
            get {
                if (_hasReadHash && _readElement == null && Element != null) _readElement = Element;
                return _hasReadHash && ReferenceEquals(Element, _readElement) ? _readHash : Element._uniqueHash;
            }
        }

        private readonly uint _readHash;
        private readonly bool _hasReadHash;
        private CARP_EventTriggers _readElement;

        public uint _RefElement;
        public CARP_EventTriggers Element { get; set; }

        public override string ToString() {
            //return $"{NameHash} - ref to {_RefElement.TagString()}: {Element}";
            return Element.ToString();
        }
    }

    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class EventTriggerData {
        //UDataHeader CARP;
        //public EventTriggerData(UDataHeader carp) {
        //    CARP = carp;
        //}
        public EventTriggerData() {
            this.Element = new CARP_Actions();
        }
        public EventTriggerData(BinaryReader br) {
            _trigger = br.ReadUInt32();
        }
        public void Disassemble(BinaryReader br) {
            _name = br.ReadUInt32();
            _actions = br.ReadUInt32();
            //Element = (CARP_Actions)carp.GetEntry(_actions);
        }
        public string Trigger { get => _trigger.VltString(LookupReturn.EMPTY); set => _trigger = value.VltHashRaw(); }
        public uint _trigger;
        public string NextState { get => _name.VltString(LookupReturn.EMPTY); set => _name = value.VltHashRaw(); }
        public uint _name;

        public uint _actions;
        public CARP_Actions Element { get; set; }

        public override string ToString() {

            return $"({Trigger} -> {NextState}) - {Element}";
        }
    }
    #endregion


    #region Data Blocks

    /// <summary>
    /// Strs - All strings required for unhashing -> must be auto generated
    /// </summary>
    [TypeConverter(typeof(ExpandableListConverter<string>))]
    public class CARP_UnhasherStrings : List<string>, UData {

        public override string ToString() {
            return $"UnhasherStrings[{this.Count}]";
        }

        public uint Assemble(BinaryWriter bw) {
            var startPos = bw.BaseStream.Position;
            foreach (var s in this) {
                bw.WriteNullTermUTF8(s);
            }
            return (uint)(bw.BaseStream.Position - startPos);
        }

        public void Disassemble(BinaryReader br, uint length) {
            var startPos = br.BaseStream.Position;
            while (br.BaseStream.Position < startPos + length) {
                var s = br.ReadNullTermUTF8();
                s.VltHashRaw();
                this.Add(s);
            }
        }

        public uint GetCount() => (uint)this.Count;
        public bool IsIndexed() => false;
        public void RebuildFields(UDataHeader CARP) {}
    }


    /// <summary>
    /// cS - Single string value -> auto generated too
    /// </summary>
    public class CARP_SingleString : UData {
        public string Name { get; set; }

        public override string ToString() {
            return $"SingleString: '{Name}'";
        }

        public uint Assemble(BinaryWriter bw) {
            var startPos = bw.BaseStream.Position;
            bw.WriteNullTermUTF8(Name);
            return (uint)(bw.BaseStream.Position - startPos);
        }

        public void Disassemble(BinaryReader br, uint length) {
            var startPos = br.BaseStream.Position;
            Name = br.ReadNullTermUTF8();
        }

        public uint GetCount() => Name.VltHashRaw();
        public bool IsIndexed() => true;
        public void RebuildFields(UDataHeader CARP) { }
    }


    /// <summary>
    /// eA - List of actions (EventsList) with a timeline (?)
    /// </summary>
    public class CARP_Actions : UData, IEquatable<CARP_Actions> {
        /* SAMPLE FROM boutiquesign_seq
         * DestroyTheRoof
         * 1
         * 9
         * 4.0f

         * start
         * 0.207f
         * 0.293f
         * 1.33f
         * 1.52f
         * 1.68f
         * 1.81f
         * 2.01f
         * 2.21f
         * 3.61f

         * el #4 - 'SpawnRoof'
         * el #1 - 'CameraNIS'
         * el #2 - 'PlayRoofSparksFx1'
         * el #2 - 'PlayRoofSparksFx1'
         * el #5 - 'PlayRoofSpakrsFx3'
         * el #5 - 'PlayRoofSpakrsFx3'
         * el #6 - 'PlayGrounDustFx1'
         * el #3 - 'PlayRoofSparksFx2'
         * el #7 - 'PlayGrounDustFx2'
         * el #0 - 'PLayGrounDustFx3'
         */

        //UDataHeader CARP;

        [TypeConverter(typeof(ExpandableListConverter<ActionLink>))]
        public List<ActionLink> Actions { get; set; }
        [TypeConverter(typeof(ExpandableListConverter<TimedAction>))]
        public List<TimedAction> TimedActions { get; set; }


        //public uint NumFloatData { get; set; }
        //public uint NumHashData { get; set; }
        public float Time { get; set; }

        public string Name { get => _NameHash.VltString(LookupReturn.EMPTY); set => _NameHash = value.VltHashRaw(); }
        public uint _NameHash;

        public CARP_Actions() {
            //CARP = carp;
            Actions = new List<ActionLink>();
            TimedActions = new List<TimedAction>();
        }

        public override string ToString() {
            return $"Actions '{Name}'";
        }

        public uint Assemble(BinaryWriter bw) {
            var startPos = bw.BaseStream.Position;
            bw.Write(_NameHash);
            bw.Write(Actions.Count);
            bw.Write(TimedActions.Count); 
            bw.Write(Time);
            Actions.Sort((t1, t2) => t1._Hash.CompareTo(t2._Hash));
            TimedActions.Sort((t1, t2) => t1.Time.CompareTo(t2.Time));
            foreach (var h in Actions) {
                bw.Write(h._Hash);
            }
            foreach (var f in TimedActions) {
                bw.Write(f.Time);
            }
            foreach (var h in Actions) {
                bw.Write(h._RefElement);
            }
            foreach (var f in TimedActions) {
                bw.Write(f._RefElement);
            }
            return (uint)(bw.BaseStream.Position - startPos);
        }

        public void Disassemble(BinaryReader br, uint length) {
            var startPos = br.BaseStream.Position;

            br.BaseStream.Position = startPos;
            _NameHash = br.ReadUInt32(); //unhash using the Strings
            var NumHashData = br.ReadUInt32();
            var NumFloatData = br.ReadUInt32();
            Time = br.ReadSingle();

            for (int i = 0; i < NumHashData; i++) {
                var h = new ActionLink(br); //CARP
                Actions.Add(h);
            }

            for (int i = 0; i<NumFloatData; i++) {
                var f = new TimedAction(br); //CARP
                TimedActions.Add(f);
            }

            for (int i = 0; i<NumHashData; i++) {
                Actions[i].Disassemble(br);
            }

            for (int i = 0; i<NumFloatData; i++) {
                TimedActions[i].Disassemble(br);
            }


            if (br.BaseStream.Position != startPos + length) Console.WriteLine($"CARP_eA : Disassembly length mismatch, expected {length} bytes, read {br.BaseStream.Position - startPos} bytes");
            br.BaseStream.Position = startPos + length;
        }

        public uint GetCount() => _NameHash;
        public bool IsIndexed() => true;
        public void RebuildFields(UDataHeader CARP) {
            foreach (var a in Actions) a.Element = (CARP_EventsList)CARP.GetEntry(a._RefElement);
            foreach (var t in TimedActions) t.Element = (CARP_EventsList)CARP.GetEntry(t._RefElement);
        }

        internal void CollectDataRecursive(CARP_UnhasherStrings unhasherStrings, List<string> singleStrings, List<string> entryNameStrings, List<CARP_Actions> actions, List<CARP_EventSequences> eventSequences, List<CARP_EventTriggers> eventTriggers, List<CARP_EventsList> eventsLists) {
            if (!unhasherStrings.Contains(Name)) unhasherStrings.AddVltHashSorted(Name);
            foreach (var a in Actions) {
                if (!unhasherStrings.Contains(a.NameHash)) unhasherStrings.AddVltHashSorted(a.NameHash);
                if (!eventsLists.Contains(a.Element)) eventsLists.AddCountSorted(a.Element);
                a._RefElement = (uint)(UDataHeader.stringToInt("el") | eventsLists.IndexOf(a.Element));
                a.Element.CollectDataRecursive(unhasherStrings, singleStrings, entryNameStrings, actions, eventSequences, eventTriggers, eventsLists);
            }
            foreach (var t in TimedActions) {
                if (!eventsLists.Contains(t.Element)) eventsLists.AddCountSorted(t.Element);
                t._RefElement = (uint)(UDataHeader.stringToInt("el") | eventsLists.IndexOf(t.Element));
                t.Element.CollectDataRecursive(unhasherStrings, singleStrings, entryNameStrings, actions, eventSequences, eventTriggers, eventsLists);
            }
        }

        internal void CheckForLostChildren(List<CARP_Actions> actions, List<CARP_EventsList> eventsLists) {
            actions.Add(this);
            foreach (var a in Actions) {
                a.Element.CheckForLostChildren(actions, eventsLists);
            }
            foreach (var t in TimedActions) {
                t.Element.CheckForLostChildren(actions, eventsLists);
            }
        }

        public bool Equals([AllowNull] CARP_Actions other) {
            if (other == null) return false;
            //if (this._NameHash != other._NameHash) return false;
            //if (this.Time != other.Time) return false;
            //if (this.Actions.Count != other.Actions.Count) return false;
            //if (this.TimedActions.Count != other.TimedActions.Count) return false;

            //for (int i = 0; i < this.Actions.Count; i++) {
            //    if (!this.Actions[i].Element.Equals(other.Actions[i].Element)) return false;
            //}
            //for (int i = 0; i < this.TimedActions.Count; i++) {
            //    if (!this.TimedActions[i].Element.Equals(other.TimedActions[i].Element)) return false;
            //}
            //return true;
            return other.GetCount() == this.GetCount();
        }
    }


    /// <summary>
/// eE - Entry point for an Event Sequence -> defines the default sequence
/// </summary>
    public class CARP_EntryPoint : UData, IEquatable<CARP_EntryPoint> {

        //UDataHeader CARP;

        public String Name { get; set; }
        public uint _instanceTag;

        public uint Unknown1 { get; set; }

        //public uint NumHashData { get; set; }

        [TypeConverter(typeof(ExpandableListConverter<EventSequenceLink>))]
        public List<EventSequenceLink> EventSequences { get; set; }

        public CARP_EntryPoint() {
            //CARP = carp;
            EventSequences = new List<EventSequenceLink>();
        }

        public override string ToString() {
            return $"Entry Point for '{Name}'";
        }

        public uint Assemble(BinaryWriter bw) {
            var startPos = bw.BaseStream.Position;
            bw.Write(_instanceTag);
            bw.Write(EventSequences.Count);
            bw.Write(Unknown1);
            EventSequences.Sort((t1, t2) => t1._Hash.CompareTo(t2._Hash));
            foreach (var h in EventSequences) {
                bw.Write(h._Hash);
            }
            foreach (var h in EventSequences) {
                bw.Write(h._RefElement);
            }
            return (uint)(bw.BaseStream.Position - startPos);
        }

        public void Disassemble(BinaryReader br, uint length) {
            var startPos = br.BaseStream.Position;
            _instanceTag = br.ReadUInt32();
            var NumHashData = br.ReadUInt32();
            Unknown1 = br.ReadUInt32();

            for (int i = 0; i < NumHashData; i++) {
                var h = new EventSequenceLink(br); //CARP
                EventSequences.Add(h);
            }
            for (int i = 0; i<NumHashData; i++) {
                EventSequences[i].Disassemble(br);
            }

            if (br.BaseStream.Position != startPos + length) Console.WriteLine($"CARP_eE : Disassembly length mismatch, expected {length} bytes, read {br.BaseStream.Position - startPos} bytes");
            br.BaseStream.Position = startPos + length;
        }

        public uint GetCount() => Name.VltHashRaw();
        public bool IsIndexed() => true;
        public void RebuildFields(UDataHeader CARP) {
            Name = CARP.GetEntry(_instanceTag).ToString();
            foreach (var e in EventSequences) e.Element = (CARP_EventSequences)CARP.GetEntry(e._RefElement);
        }

        internal void CollectDataRecursive(CARP_UnhasherStrings unhasherStrings, List<string> singleStrings, List<string> entryNameStrings, List<CARP_Actions> actions, List<CARP_EventSequences> eventSequences, List<CARP_EventTriggers> eventTriggers, List<CARP_EventsList> eventsLists) {
            if (!entryNameStrings.Contains(Name)) entryNameStrings.AddVltHashSorted(Name);
            _instanceTag = (uint)(UDataHeader.stringToInt("iN") | entryNameStrings.IndexOf(Name));
            foreach (var e in EventSequences) {
                if (!eventSequences.Contains(e.Element)) eventSequences.AddCountSorted(e.Element);
                e._RefElement = (uint)(UDataHeader.stringToInt("eS") | eventSequences.IndexOf(e.Element));
                e.Element.CollectDataRecursive(unhasherStrings, singleStrings, entryNameStrings, actions, eventSequences, eventTriggers, eventsLists);
            }
        }

        internal void CheckForLostChildren(List<CARP_Actions> actions, List<CARP_EventsList> eventsLists) {
            foreach (var e in EventSequences) {
                e.Element.CheckForLostChildren(actions, eventsLists);
            }
        }

        public bool Equals([AllowNull] CARP_EntryPoint other) {
            if (other == null) return false;
            //if (this.Name.Equals(other.Name)) return true;
            //return false;
            return other.GetCount() == this.GetCount();
        }
    }


    /// <summary>
    /// eS - One or several sequences
    /// </summary>
    public class CARP_EventSequences : UData, IEquatable<CARP_EventSequences> {
        //UDataHeader CARP;


        //public uint NumHashData { get; set; }
        [TypeConverter(typeof(ExpandableListConverter<EventTriggerLink>))]
        public List<EventTriggerLink> EventTriggers { get; set; }

        public string DefaultSequence { get => _defaultSeq.VltString(LookupReturn.EMPTY); set => _defaultSeq = value.VltHashRaw(); }
        public uint _defaultSeq;
        public string Name { get => _nameHash.VltString(LookupReturn.EMPTY); set => _nameHash = value.VltHashRaw(); }
        public uint _nameHash;


        public CARP_EventSequences(uint nh=0) {
            //CARP = carp;
            EventTriggers = new List<EventTriggerLink>();
            _nameHash = nh;
        }

        public override string ToString() {
            return $"EventSequences '{DefaultSequence}'";
        }

        public virtual uint Assemble(BinaryWriter bw) {
            var startPos = bw.BaseStream.Position;
            bw.Write(_defaultSeq);
            bw.Write(EventTriggers.Count);
            EventTriggers.Sort((t1, t2) => t1.Hash.CompareTo(t2.Hash));
            foreach (var h in EventTriggers) {
                bw.Write(h.Hash);
            }
            foreach (var h in EventTriggers) {
                bw.Write(h._RefElement);
            }
            return (uint)(bw.BaseStream.Position - startPos);
        }

        public virtual void Disassemble(BinaryReader br, uint length) {
            var startPos = br.BaseStream.Position;
            _defaultSeq = br.ReadUInt32();
            var NumHashData = br.ReadUInt32();
            for (int i = 0; i<NumHashData; i++) {
                var h = new EventTriggerLink(br);
                EventTriggers.Add(h);
            }
            for (int i = 0; i<NumHashData; i++) {
                EventTriggers[i].Disassemble(br);
            }

            if (br.BaseStream.Position != startPos + length) Console.WriteLine($"CARP_eS : Disassembly length mismatch, expected {length} bytes, read {br.BaseStream.Position - startPos} bytes");
            br.BaseStream.Position = startPos + length;
        }
        public uint GetCount() => _nameHash;
        public bool IsIndexed() => true;

        public void RebuildFields(UDataHeader CARP) {
            foreach (var e in EventTriggers) e.Element = (CARP_EventTriggers)CARP.GetEntry(e._RefElement);
        }

        internal virtual void CollectDataRecursive(CARP_UnhasherStrings unhasherStrings, List<string> singleStrings, List<string> entryNameStrings, List<CARP_Actions> actions, List<CARP_EventSequences> eventSequences, List<CARP_EventTriggers> eventTriggers, List<CARP_EventsList> eventsLists) {
            if (!unhasherStrings.Contains(DefaultSequence)) unhasherStrings.AddVltHashSorted(DefaultSequence);
            if (!unhasherStrings.Contains(Name)) unhasherStrings.AddVltHashSorted(Name);
            foreach (var e in EventTriggers) {
                if (!eventTriggers.Contains(e.Element)) eventTriggers.AddCountSorted(e.Element);
                e._RefElement = (uint)(UDataHeader.stringToInt("eT") | eventTriggers.IndexOf(e.Element));
                e.Element.CollectDataRecursive(unhasherStrings, singleStrings, entryNameStrings, actions, eventSequences, eventTriggers, eventsLists);
            }
        }

        internal void CheckForLostChildren(List<CARP_Actions> actions, List<CARP_EventsList> eventsLists) {
            foreach (var e in EventTriggers) {
                e.Element.CheckForLostChildren(actions, eventsLists);
            }
        }

        public bool Equals([AllowNull] CARP_EventSequences other) {
            if (other == null) return false;
            //if (this._nameHash != other._nameHash) return false;
            //if (this._defaultSeq != other._defaultSeq) return false;
            //if (this.EventTriggers.Count != other.EventTriggers.Count) return false;
            //for (int i = 0; i < this.EventTriggers.Count; i++) {
            //    if (!this.EventTriggers[i].Element.Equals(other.EventTriggers[i].Element)) return false;
            //}
            //return true;
            return other.GetCount() == this.GetCount();
        }
    }


    /// <summary>
    /// eT - Trigger for an event
    /// </summary>
    public class CARP_EventTriggers : UData, IEquatable<CARP_EventTriggers> {
        //UDataHeader CARP;

        [TypeConverter(typeof(ExpandableListConverter<EventTriggerData>))]
        public List<EventTriggerData> Triggers { get; set; }

        public string State { get => _uniqueHash.VltString(LookupReturn.EMPTY); set => _uniqueHash = value.VltHashRaw(); }

        public CARP_Actions InstantActions { get; set; }
        public uint _actionsTag;

        public uint _uniqueHash;

        /// <summary>
        /// mActionFlags of the trigger record (0 in every retail record).
        /// </summary>
        public uint ActionFlags { get; set; }

        public CARP_EventTriggers() {
            Triggers = new List<EventTriggerData>();
            InstantActions = new CARP_Actions();
        }

        public CARP_EventTriggers(uint uniqueHash) {
            //CARP = carp;
            Triggers = new List<EventTriggerData>();
            _uniqueHash = uniqueHash;
        }

        public override string ToString() {
            //if (_actionsTag != 0) return $"EventTriggers '{_uniqueHash.VltString(LookupReturn.EMPTY)}' for {InstantActions}";
            return $"EventTriggers '{_uniqueHash.VltString(LookupReturn.EMPTY)}'";
        }

        public virtual uint Assemble(BinaryWriter bw) {
            var startPos = bw.BaseStream.Position;
            bw.Write(Triggers.Count);
            bw.Write(_actionsTag);
            bw.Write(ActionFlags);
            Triggers.Sort((t1, t2) => t1._trigger.CompareTo(t2._trigger));
            foreach (var h in Triggers) {
                bw.Write(h._trigger);
            }
            foreach (var h in Triggers) {
                bw.Write(h._name);
                bw.Write(h._actions);
            }
            return (uint)(bw.BaseStream.Position - startPos);
        }

        public virtual void Disassemble(BinaryReader br, uint length) {
            var startPos = br.BaseStream.Position;
            var NumHashData = br.ReadUInt32();
            _actionsTag = br.ReadUInt32();
            ActionFlags = br.ReadUInt32();
            for (int i = 0; i<NumHashData; i++) {
                var h = new EventTriggerData(br);
                Triggers.Add(h);
            }
            for (int i = 0; i<NumHashData; i++) {
                Triggers[i].Disassemble(br);
                //Triggers[i]._name = br.ReadUInt32();
                //Triggers[i]._actions = br.ReadUInt32();
            }


            if (br.BaseStream.Position != startPos + length) Console.WriteLine($"CARP_eT : Disassembly length mismatch, expected {length} bytes, read {br.BaseStream.Position - startPos} bytes");
            br.BaseStream.Position = startPos + length;
        }

        public uint GetCount() => _uniqueHash;
        public bool IsIndexed() => true;
        public void RebuildFields(UDataHeader CARP) {
            foreach (var t in Triggers) t.Element = (CARP_Actions)CARP.GetEntry(t._actions);
            InstantActions = (CARP_Actions)CARP.GetEntry(_actionsTag);
        }

        internal void CollectDataRecursive(CARP_UnhasherStrings unhasherStrings, List<string> singleStrings, List<string> entryNameStrings, List<CARP_Actions> actions, List<CARP_EventSequences> eventSequences, List<CARP_EventTriggers> eventTriggers, List<CARP_EventsList> eventsLists) {
            if (this.InstantActions != null && this.InstantActions._NameHash != 0 && !actions.Contains(InstantActions)) actions.AddCountSorted(InstantActions);
            if (this.InstantActions != null && this.InstantActions._NameHash != 0) _actionsTag = (uint)(UDataHeader.stringToInt("eA") | actions.IndexOf(InstantActions));
            if (!unhasherStrings.Contains(State)) unhasherStrings.AddVltHashSorted(State);
            foreach (var t in Triggers) {
                if (!unhasherStrings.Contains(t.Trigger)) unhasherStrings.AddVltHashSorted(t.Trigger);
                if (!unhasherStrings.Contains(t.NextState)) unhasherStrings.AddVltHashSorted(t.NextState);
                if (!actions.Contains(t.Element)) actions.AddCountSorted(t.Element);
                t._actions = (uint)(UDataHeader.stringToInt("eA") | actions.IndexOf(t.Element));
                t.Element.CollectDataRecursive(unhasherStrings, singleStrings, entryNameStrings, actions, eventSequences, eventTriggers, eventsLists);
            }
            if (this.InstantActions != null && this.InstantActions._NameHash != 0) this.InstantActions.CollectDataRecursive(unhasherStrings, singleStrings, entryNameStrings, actions, eventSequences, eventTriggers, eventsLists);
        }

        internal void CheckForLostChildren(List<CARP_Actions> actions, List<CARP_EventsList> eventsLists) {
            foreach (var t in Triggers) {
                t.Element.CheckForLostChildren(actions, eventsLists);
            }
            if (this.InstantActions != null) this.InstantActions.CheckForLostChildren(actions, eventsLists);
        }

        public bool Equals([AllowNull] CARP_EventTriggers other) {
            if (other == null) return false;
            //if (this._uniqueHash != other._uniqueHash) return false;
            //return true;
            return other.GetCount() == this.GetCount();
        }
    }


    /// <summary>
    /// el - Events with their parameters set; invokes several of the many possible ingame EXxx
    /// </summary>
    public class CARP_EventsList : UData, IEquatable<CARP_EventsList> {
        //UDataHeader CARP;
        [TypeConverter(typeof(ExpandableListConverter<elData_generic>))]
        //[Editor(typeof(CallbackCollectionEditor<elData>), typeof(UITypeEditor))]
        public List<elData_generic> Events { get; set; } //using elData_generic for the collection editor

        public string Name { get => _hash1.VltString(LookupReturn.EMPTY); set => _hash1 = value.VltHashRaw(); }
        public uint _hash1;

        public CARP_EventsList() {
            //CARP = carp;
            Events = new List<elData_generic>();
        }

        public override string ToString() {
            return $"Events '{Name}'";
        }

        public uint Assemble(BinaryWriter bw) {
            var startPos = bw.BaseStream.Position;
            bw.Write(Events.Count);
            bw.Write(_hash1);
            bw.Write(0);
            bw.Write(0);
            var headersPos = bw.BaseStream.Position;
            var headers = new elData_header[Events.Count];
            bw.BaseStream.Position += Events.Count * 16; //skip headers for now
            for (var i=0; i<Events.Count; i++) {
                headers[i] = new elData_header();
                headers[i].ElementType = (uint)Events[i]._eventType;
                headers[i].fPointer = (uint)(bw.BaseStream.Position - headersPos - i*16);
                headers[i].fSize = Events[i].Assemble(bw); //TODO padding required ? (inner data seems to always be pre-padded)
            }
            var endPos = bw.BaseStream.Position;
            bw.BaseStream.Position = headersPos;
            foreach (var h in headers) {
                bw.Write(h.ElementType);
                bw.Write(h.fSize);
                bw.Write(h.fPointer);
                bw.Write(0);
            }

            bw.BaseStream.Position = endPos;
            return (uint)(bw.BaseStream.Position - startPos);
        }

        public void Disassemble(BinaryReader br, uint length) {
            var startPos = br.BaseStream.Position;
            uint numEntries = br.ReadUInt32();
            _hash1 = br.ReadUInt32();
            br.BaseStream.Position += 8; //zeroes

            var headers = new elData_header[numEntries];
            for (int i = 0; i<numEntries; i++) {
                var d = new elData_header();
                d.fOffset = (uint)br.BaseStream.Position;
                d.ElementType = br.ReadUInt32();
                d.fSize = br.ReadUInt32();
                d.fPointer = br.ReadUInt32();
                br.BaseStream.Position += 4;
                headers[i] = d;

                EventTypeEditorData.Types.TryAdd((EventTypeEditorData.Game, (EventType)d.ElementType), new EventTypeEditorData((int)d.fSize-4));

                //if (!typesLength.ContainsKey(_elementType)) {
                //    typesLength.Add(_elementType, RawData.Count);
                //} else {
                //    if (typesLength.TryGetValue(_elementType, out var len)) {
                //        if (len != RawData.Count) {
                //            typesLength.Remove(_elementType);
                //            typesLength.Add(_elementType, -1);
                //            Console.WriteLine($"CARP_el : Disassembly length mismatch for element type {ElementType}, expected {len} entries, read {RawData.Count} entries");
                //        }
                //    }
                //}



            }

            for (int i = 0; i<numEntries; i++) {
                br.BaseStream.Position = headers[i].fOffset + headers[i].fPointer;
                //headers[i].hash == data.ElementType
                elData_generic d; //elData
                switch ((EventType)headers[i].ElementType) {

                    default:
                        d = new elData_generic();
                        break;
                }
                d.Disassemble(br, headers[i].fSize);
                Events.Add(d);
            }


            if (br.BaseStream.Position != startPos + length) Console.WriteLine($"CARP_el : Disassembly length mismatch, expected {length} bytes, read {br.BaseStream.Position - startPos} bytes");
            br.BaseStream.Position = startPos + length;
        }

        public uint GetCount() =>_hash1;
        public bool IsIndexed() => true;

        public void RebuildFields(UDataHeader CARP) {
            foreach (var e in Events) e.RebuildFields(CARP);
        }

        internal void CollectDataRecursive(CARP_UnhasherStrings unhasherStrings, List<string> singleStrings, List<string> entryNameStrings, List<CARP_Actions> actions, List<CARP_EventSequences> eventSequences, List<CARP_EventTriggers> eventTriggers, List<CARP_EventsList> eventsLists) {
            if (!unhasherStrings.Contains(Name)) unhasherStrings.AddVltHashSorted(Name);
            foreach (var e in Events) {
                e.CollectDataRecursive(unhasherStrings, singleStrings, entryNameStrings, actions, eventSequences, eventTriggers, eventsLists);
            }
        }

        internal void CheckForLostChildren(List<CARP_Actions> actions, List<CARP_EventsList> eventsLists) {
            eventsLists.Add(this);
        }

        public bool Equals([AllowNull] CARP_EventsList other) {
            if (other == null) return false;
            //if (other.GetCount() != this.GetCount()) return false;
            //return true;
            return other.GetCount() == this.GetCount();
        }

        public class elData_header {
            public uint ElementType;
            public uint fSize;
            public uint fPointer;
            public uint fOffset;
        }

        public class EventTypeEditorData {
            /// <summary>
            /// What was learned about the values of each type of event from the scripts read. The same type can have
            /// more values in one game than in another, so each game has its own.
            /// </summary>
            public static ConcurrentDictionary<(GameINT, EventType), EventTypeEditorData> Types { get; } = new ConcurrentDictionary<(GameINT, EventType), EventTypeEditorData>();

            /// <summary>
            /// Game of the script being read or shown, which new events belong to.
            /// </summary>
            [ThreadStatic] // files load in parallel
            internal static GameINT Game;

            public int Length;
            public List<ValueType> ValueTypes;

            public EventTypeEditorData(int len) {
                Length = len;
                ValueTypes = new List<ValueType>();
                ValueTypes.Capacity = len/4;
                for (int i = 0; i< len/4; i++) {
                    ValueTypes.Add(new ValueType());
                }
            }

            public void update() {
                foreach (var v in ValueTypes) {
                    int mostCount = 0;
                    foreach (var kvp in v.numMatches) {
                        if (kvp.Value > mostCount) {
                            v.detected = kvp.Key;
                            mostCount = kvp.Value;
                        }
                    }
                }
            }

            public class ValueType {
                public Dictionary<eValueType, int> numMatches = new Dictionary<eValueType, int>() { { eValueType.INTEGER, 0 }, { eValueType.FLOAT, 0 }, { eValueType.STRING, 0 }, { eValueType.HASH, 0 } };
                public eValueType detected = eValueType.UNKNOWN;
            }
        }

        public enum eValueType {UNKNOWN, INTEGER, FLOAT, STRING, HASH}

        public enum EventType : uint {
            E911Call = 0x8BA7F63D,
            EAbandonRace = 0xA0A20AB8,
            EAccelerate = 0x148F983E,
            EAddSMS = 0x97EB86D4,
            EAIEngineRev = 0x6AD404FF,
            EAnimUpdate = 0x5F315D8C,
            EAudioRigidBodyTest = 0x0F803EFE,
            EAudioSmackableTest = 0x8E396A7D,
            EAudioWorldTest = 0xF2D10992,
            EAutoSave = 0x2EC2700D,
            EAwardStylePoints = 0x8504D768,
            EAwardUpgrade = 0x83ED76FE,
            EBailPursuit = 0x643BCCA0,
            EBecomeAiCar = 0x079E93AE,
            EBecomePlayerCar = 0xBBE323C4,
            EBecomePursuitCar = 0x3B6225C9,
            EBlockInput = 0x5D926583,
            EBountyPointsGained = 0x3AA59692,
            EBreakerStopCops = 0xDDA7829B,
            ECameraCopCam = 0x57931947,
            ECameraHeliCopCam = 0x07EE903B,
            ECameraKillICE = 0x838BE1E1,
            ECameraOpponentCopCam = 0xCD0EE3B8,
            ECameraPhotoFinish = 0x2096C371,
            ECameraShake = 0xDEDC722A,
            ECameraTrackCar = 0x54FDF28E,
            ECameraUpdate = 0x5BEB7570,
            ECellCall = 0x885F756E,
            EChangeGameMode = 0x2E53D6D0,
            EChangeState = 0x87DB3D2C,
            ECinematicMoment = 0x7D2B68BD,
            EClearOpponentWaypoints = 0x91BFBAD7,
            ECokeChallengeTrigger = 0xA58FC3E0,
            ECollision = 0x65012BC5,
            ECommitAudioAssets = 0x2D04B9E8,
            ECommitRenderAssets = 0x216AC2FA,
            ECrowdUpdate = 0x7E241BEB,
            EDamageLights = 0x4FD8F6DC,
            EDDayFlowDone = 0xE2D1FEF5,
            EDebugPrint = 0xF0D05F9A,
            EDebugScreenMessage = 0x10CCA629,
            EDebugStartNextRace = 0xE47D1E4D,
            EDeleteChildManager = 0x8447C1EE,
            EDespawnAIVehicle = 0x9339CBFF,
            EDestroyVehicle = 0xF650FA09,
            EDisablePursuitVehicle = 0x09A11738,
            EDisableTrigger = 0xFA777CFA,
            EDisengageGPS = 0x8FBD153B,
            EDismissAIFromRace = 0x0C7802BF,
            EDoCrashCam = 0x9DD49227,
            EDriveSafely = 0xF1717666,
            EDynamicRegion = 0xAA6E2CDB,
            EEnableAIPhysics = 0x8E8B60DE,
            EEnableCollisionGeometry = 0x4DEA0087,
            EEnableModeling = 0x2BA00F54,
            EEnableTrigger = 0x663056FD,
            EEndCarStop = 0x7C48A840,
            EEndMission = 0xF2D560D2,
            EEndSpeedBreaker = 0xB3CBA74F,
            EEngageGPS = 0x26F76F21,
            EEngineBlown = 0xB27B8608,
            EEnterCareerZone = 0xADD61363,
            EEnterEngagableTrigger = 0x1670C5CB,
            EEnterPreRaceMatchup = 0x1E5B4AB7,
            EExampleEvent = 0x1B753A95,
            EExitEngagableTrigger = 0xF82046BB,
            EFireEventTag = 0x70D14D50,
            EFireRandomTrigger = 0xF122FCB9,
            EFireTriggerSpeedCondition = 0x34E26D9E,
            EFlasherGeneric = 0x044CDBC8,
            EFlasherGenericDebug = 0x83CAFE03,
            EFlasherGenericExtended = 0xC4E8954F,
            EFlasherGenericInteger = 0x855799A4,
            EFlasherGenericWithSound = 0x7056EB77,
            EFlasherGenericWithTimer = 0x17461931,
            EFlashHeadlights = 0xF550B86F,
            EForceCarStop = 0x0181B5C6,
            EForcePursuitEnd = 0xE4944654,
            EForcePursuitStart = 0x07D66E8B,
            EGPSFinished = 0x6C3EC469,
            EGPSLost = 0x473C46C4,
            EGPSPathFound = 0xFA714BEA,
            EGPSPathRemoved = 0xEBCA325A,
            EGTriggerInternal = 0xC34649C0,
            EHideLoopingFlasherGeneric = 0xF5939E5B,
            EHideMinimapTarget = 0xFC30E977,
            EHideObject = 0x0713D2FA,
            EHidePart = 0xEFFECDD6,
            EHudFadeOff = 0xD66D0F86,
            EHudFadeOn = 0x202CDF1B,
            EHudFadeToBlackOff = 0x553C40A8,
            EHudFadeToBlackOn = 0x9052F1A0,
            EICECameraPause = 0xB9DDF0DE,
            EICECameraUnPause = 0x1BF8AC93,
            EICECarAttach = 0x36009AF6,
            EICEUpdate = 0xFA1C36AF,
            EJointDetached = 0x8610085F,
            EJumpToStrategyFlow = 0x8CE4705A,
            EKillJoint = 0x35F52C01,
            EKillObject = 0xBD2F6FF1,
            EKnockoutRacer = 0x4DD829EA,
            ELoadLost = 0xA629B821,
            ELoadMinimapResources = 0xB4BCAB0C,
            ELockMissionHeat = 0x0A6AB542,
            ELockoutNonScriptedCops = 0x77E07A60,
            EMagicBlackCurtain = 0xC206477C,
            EMagicBlackCurtainOff = 0x93E79E75,
            EMainAudio = 0xA5B4F639,
            EMainIO = 0x4914D796,
            EMainMinBoot = 0x5B29FA22,
            EMainOnline = 0x113A3C99,
            EMainRender = 0xACD2DF67,
            EMainService = 0x393647BD,
            EMainSimulation = 0xF04F1A3D,
            EMainStreamer = 0x0D802270,
            EMainUI = 0x2A8D74C8,
            EMessengerPause = 0x4F30E0BB,
            EMissionFlasher = 0x36F79B33,
            EMissionIsLoaded = 0x3D253873,
            EMissShift = 0xF6E5EBDA,
            ENISCarDamage = 0x00233126,
            ENISCarDamageReset = 0x991DD250,
            ENISCarHidePart = 0x7EAD4FD8,
            ENISCarSmokeKill = 0x6E1735A7,
            ENISCarSmokeOverride = 0x48EA6CE2,
            ENISCarWindowDamage = 0xA48780CB,
            ENISDetach = 0x257A10A8,
            ENISDetail = 0x74E96511,
            ENISFakeFar = 0x49D34FF1,
            ENISFlasherOn = 0x15C986AA,
            ENISHideCharacter = 0x534BEE88,
            ENISLastScene = 0xCA33F178,
            ENISLightRigs = 0x3432BF85,
            ENISLights = 0x5E565165,
            ENISNitro = 0xEB348F62,
            ENISNukeSmack = 0xA87E176D,
            ENISOverlayMessage = 0x37A3EE72,
            ENISOverlayOff = 0x322709A3,
            ENISOverlayOn = 0x8E7DAC4A,
            ENISPixelate = 0x86D368CB,
            ENISPlayEffect = 0x58AAE7A8,
            ENISRain = 0x6A465054,
            ENISReattach = 0xCF01B27E,
            ENISReleaseCarControl = 0xA99827FF,
            ENISScreenFlash = 0x9F79A4ED,
            ENISShowHud = 0x670E19CB,
            ENISSoundEvent = 0x3BC8D976,
            ENISSpotLight = 0x031B3C3C,
            ENISStopEffects = 0xC0582354,
            ENISTimeOfDay = 0xF699BF04,
            ENISWorldAnimTrigger = 0x62F10875,
            ENISWorldGeometry = 0xEA4C7C6F,
            EPause = 0xB680DFD9,
            EPerfectLaunch = 0x73A12483,
            EPerfectShift = 0x766C6A6E,
            EPipAnimateIn = 0xE436507B,
            EPipAnimateOut = 0xC893C34A,
            EPipFuzz = 0xDC85D805,
            EPlayAuditionBreakerMusic = 0x61ECB6B6,
            EPlayCustomMusic = 0x0FD950F8,
            EPlayerAirborne = 0x54E8FC2B,
            EPlayerShift = 0x45CFC754,
            EPlayerTriggeredNOS = 0x03419522,
            EPlayMissionFMV = 0x5D328B36,
            EPlayMissionNIS = 0x8B6F8CDD,
            EPlayMissionVoiceOver = 0x176AED32,
            EPlayMomentByKey = 0x15DAFF40,
            EPlayMomentByPosition = 0xCC50A4E8,
            EPlayNIS = 0xFFE6C68B,
            EPlayObjectEffect = 0xC1AF4FDD,
            EPlayRaceMovie = 0xF4A034F9,
            EPlayRaceMusic = 0x79976AF5,
            EProcessAreaStimulus = 0x762442F3,
            EProcessObjectStimulus = 0x0F2A78B8,
            EProcessResults = 0x5459796C,
            EProcessStimulus = 0xE3C86F4C,
            EPuddle = 0x67122C77,
            EQueueFEFlow = 0x519E08D8,
            EQueueMovie = 0x74820D71,
            EQuitDemo = 0x25C6F1CB,
            EQuitToFE = 0x919AA63F,
            ERandomExplosion = 0x0A6B1ABD,
            ERefreshHud = 0x7D6763D7,
            EReloadGame = 0x719CCA1D,
            EReloadHud = 0x42DFDB2F,
            ERenderUpdate = 0xB3165F80,
            EReportInfraction = 0xE2A5B82A,
            EReportMilestoneAtStake = 0x3223154C,
            EResetPlayerCar = 0x16A9A8DF,
            EResetProps = 0x8C424B17,
            EResetSequencer = 0xA20E0BF5,
            EResetSystem = 0x4DCA3442,
            ERestartDemo = 0x1F2EE85C,
            ERestartMission = 0x0E2C36D7,
            ERestartRace = 0x308383A4,
            ERollingCheck = 0x0B8958E4,
            ESelectEngagableTrigger = 0x6FFAA40F,
            EServiceTeleports = 0x7F6F0E17,
            ESetAIAvoidable = 0x2163F4CF,
            ESetAIPlayerOffset = 0xE7956F15,
            ESetAIVehicleDriverSubclass = 0x1CD7BE12,
            ESetCopAutoSpawnMode = 0x8212EEB0,
            ESetMissionDifficulty = 0x33292FA4,
            ESetMissionHeat = 0xA6DB6F42,
            ESetMissionHighwayTrafficParameters = 0x181A8515,
            ESetMissionLeg = 0x9FD423B6,
            ESetMissionThreat = 0x246CA505,
            ESetMissionTrafficDensity = 0xE092C2BF,
            ESetMissionTrafficPattern = 0xC2169489,
            ESetNoBrakesModifier = 0x3408506C,
            ESetNOSModifers = 0xA8C14A23,
            ESetOpponentGoal = 0x27B13DA7,
            ESetOpponentTargetMarker = 0xB957CECD,
            ESetOpponentTargetVehicle = 0x4DEBAA68,
            ESetOpponentWaypoints = 0x36D7E2B6,
            ESetPlayerCarReset = 0x05F022EE,
            ESetPlayerCollisionCache = 0x16AF830D,
            ESetShouldDeleteHuds = 0x4AE71ACC,
            ESetTrafficPattern = 0xED38AAF7,
            EShockObject = 0xD84AB50F,
            EShowCanyonInstructionFlashers = 0x97DB2949,
            EShowDemoTutorial = 0xF86052CE,
            EShowMessageScreen = 0xDE59505A,
            EShowMilestones = 0x6A15C6C7,
            EShowMinimapTarget = 0x9F8F4577,
            EShowMissionSelectionSet = 0x0300D2C7,
            EShowPostMission = 0x133489E6,
            EShowPostMissionFlow = 0x01354954,
            EShowRaceCountdown = 0x4C7A247A,
            EShowRaceOverMessage = 0x1CCA882C,
            EShowResults = 0x60B06742,
            EShowSMS = 0x86D32FBB,
            EShowTimeExtension = 0xD44ED7B5,
            EShowTotalledAnim = 0xA8DCCC2B,
            ESimFrameBegin = 0xE0F1C7F8,
            ESimFrameEnd = 0x3AE945E5,
            ESimLoop = 0x1957A759,
            ESimTask = 0x479DDF6A,
            ESimTick = 0xBA4AC652,
            ESndGameState = 0x75B0D22B,
            ESoundUpdate = 0x51B02BE2,
            ESpawnAIVehicle = 0xC5DE99B7,
            ESpawnCop = 0x01162BC7,
            ESpawnExplosion = 0x31BBBAE2,
            ESpawnFragment = 0x2554C48A,
            ESpawnRoadblock = 0xCA38EED4,
            ESpawnSmackable = 0xEB626F77,
            ESpawnWorldExplosion = 0x3D87CCDA,
            ESpeedBreaker = 0x48FAAA07,
            EStopCustomMusic = 0xCD305706,
            EStopObjectEffect = 0x3338EFB8,
            EStopObjectEffects = 0xC7389F39,
            ESurfaceEffect = 0x62209A76,
            ESyncSimTime = 0x9198CF22,
            ETelepoleLaunchCar = 0x05B6D185,
            ETerminateMusic = 0xAE37AF4A,
            EtGetNextJob = 0x11348765,
            ETips = 0x479BEC5C,
            ETireBlown = 0xE998FAA4,
            ETirePunctured = 0xB34E3015,
            EtNarrowPhase = 0x95CAF126,
            EtNarrowPhaseTOI = 0xCC1AD420,
            EToggleConstraint = 0x6D7A55E7,
            EToggleCopCam = 0xB345A522,
            EToggleHitpointDamage = 0xDA4C334A,
            EToggleHudCostToStatePoints = 0xA08C4360,
            EToggleHudDamage = 0x595B6F84,
            EToggleHudDistanceBar = 0x5499D7DC,
            EToggleHudDistanceToLocation = 0x556734C3,
            EToggleHudFlasherTimer = 0xE7FC5225,
            EToggleHudMinimap = 0xAAF91E95,
            EToggleHudOpponentIcon = 0xFFC54A0C,
            EToggleHudPursuitBar = 0x7EA969AC,
            EToggleHudRVM = 0xDD53E3AB,
            EToggleHudTimer = 0xAF61D09C,
            EToggleHudWorldDamage = 0x2B51B81B,
            ETogglePushButtonOverlay = 0x2BBB8DBE,
            EToggleSpeedbreakerImmunity = 0xC8B05CEF,
            ETuneVehicle = 0x0EE7940F,
            EUnBlockInput = 0x2FB043D2,
            EUnPause = 0x0F9F8F67,
            EUserSignedIn = 0x8228FD1B,
            EVehicleDestroyed = 0x08EEAA09,
            EVehicleReset = 0x25B87D1F,
            EVoiceOverMoment = 0xCFFE54BD,
            EVoipActivated = 0x70893B88,
            EVoipDeactivated = 0x4310A75F,
            EWaitForVehicleLoad = 0xF4121E40,
            EWakeObject = 0x8E60A642,
            EWorldMapOff = 0x49A7AFEF,
            EWorldMapOn = 0x8E73AD1A,
            EWorldMapOnInTrigger = 0x254028AB,
            EWorldUpdate = 0x9BA48706
        }

        public abstract class elData {
            [AccessModifiable()]
            //public virtual EventType EventType { get => _eventType; set => _eventType = value; }
            public EventType _eventType;

            public abstract uint Assemble(BinaryWriter bw);

            public virtual void Disassemble(BinaryReader br, uint length) {
                //var startPos = br.BaseStream.Position;
                //var _elementType = br.ReadUInt32();
                //var editorData = EventTypeEditorData.ElementTypeEditorHelper[(EventType)_elementType];
                //var i = 0;
                //while (br.BaseStream.Position < startPos + length) {
                //    var data = br.ReadUInt32();


                //    if (CARP.GetEntry(data) != null) editorData.ValueTypes[i].numMatches[eValueType.STRING] += 1;
                //    else if (data != 0) {
                //        if (data > 100000) editorData.ValueTypes[i].numMatches[eValueType.HASH] += 1;
                //        if (data < 100000) editorData.ValueTypes[i].numMatches[eValueType.INTEGER] += 1;
                //        float AsFloat = BitConverter.Int32BitsToSingle((int)data);
                //        if ((AsFloat > 0.0001f && AsFloat < 100000f) || (AsFloat < -0.0001f && AsFloat > -100000f) || (AsFloat == 0.0f)) editorData.ValueTypes[i].numMatches[eValueType.FLOAT] += 1;
                //    }

                //    i++;
                //}

                //editorData.update();

                //br.BaseStream.Position = startPos;
            }

            public abstract void RebuildFields(UDataHeader CARP);
            internal abstract void CollectDataRecursive(CARP_UnhasherStrings unhasherStrings, List<string> singleStrings, List<string> entryNameStrings, List<CARP_Actions> actions, List<CARP_EventSequences> eventSequences, List<CARP_EventTriggers> eventTriggers, List<CARP_EventsList> eventsLists);

            ///// <summary>
            ///// dictionary to set unknown data length, doubles as a reference for what's used in GlobalB
            ///// </summary>
            //public static Dictionary<EventType, uint> ElementTypeLength = new Dictionary<EventType, uint>() {
            //    { EventType.EHideObject, 3},
            //    { EventType.EPlayObjectEffect, 7},
            //    { EventType.ESpawnFragment, 11},
            //    { EventType.EPlayMissionVoiceOver, 3},
            //    { EventType.EMissionFlasher, 7},
            //    { EventType.EHideMinimapTarget, 3},
            //    { EventType.EToggleHudFlasherTimer, 3},
            //    { EventType.ESetMissionHeat, 3},
            //    { EventType.EDebugScreenMessage, 7},
            //    { EventType.EToggleHudTimer, 3},
            //    { EventType.EEngageGPS, 3},
            //    { EventType.EDisengageGPS, 3},
            //    { EventType.ELockoutNonScriptedCops, 3},
            //    { EventType.ERestartMission, 3},
            //    { EventType.ESetMissionLeg, 3},
            //    { EventType.EEndMission, 3},
            //    { EventType.EToggleHitpointDamage, 3},
            //    { EventType.ESetMissionThreat, 3},
            //    { EventType.EPlayMissionNIS, 7},
            //    { EventType.ESetMissionTrafficDensity, 3},
            //    { EventType.EShowMinimapTarget, 3},
            //    { EventType.EToggleHudMinimap, 3},
            //    { EventType.EToggleHudDamage, 3},
            //    { EventType.ESpawnCop, 7},
            //    { EventType.EProcessResults, 3},
            //    { EventType.EShowPostMissionFlow, 3},
            //    { EventType.EToggleHudPursuitBar, 3},
            //    { EventType.EForcePursuitStart, 3},
            //    { EventType.EToggleCopCam, 3},
            //    { EventType.ECameraHeliCopCam, 3},
            //    { EventType.EStopObjectEffect, 3},
            //    { EventType.EProcessAreaStimulus, 7},
            //    { EventType.ESpawnExplosion, 7},
            //    { EventType.EPlayNIS, 7},
            //    { EventType.EBreakerStopCops, 7},
            //    { EventType.EPlayMomentByKey, 3},
            //    { EventType.EMissionIsLoaded, 3},
            //    { EventType.EStopObjectEffects, 3},
            //    { EventType.EProcessStimulus, 3},
            //    { EventType.EDamageLights, 3},
            //    { EventType.EResetSequencer, 3},
            //    { EventType.EKillJoint, 3},
            //    { EventType.ECameraOpponentCopCam, 3},
            //    { EventType.ESpawnAIVehicle, 3},
            //    { EventType.ESetMissionDifficulty, 11},
            //    { EventType.EPlayCustomMusic, 3},
            //    { EventType.EToggleHudWorldDamage, 3},
            //    { EventType.EToggleConstraint, 3},
            //    { EventType.EToggleSpeedbreakerImmunity, 3},
            //    { EventType.ESetAIVehicleDriverSubclass, 3},
            //    { EventType.ESetOpponentGoal, 3},
            //    { EventType.ECameraTrackCar, 3},
            //    { EventType.ESetAIAvoidable, 3},
            //    { EventType.EDespawnAIVehicle, 3},
            //    { EventType.ESetNOSModifers, 3},
            //    { EventType.ESetMissionHighwayTrafficParameters, 3},
            //    { EventType.EWakeObject, 3},
            //    { EventType.ECameraShake, 3},
            //    { EventType.EDynamicRegion, 3},
            //    { EventType.ESpawnRoadblock, 3},
            //    { EventType.EToggleHudDistanceToLocation, 3},
            //    { EventType.EPlayRaceMusic, 3},
            //    { EventType.ESetOpponentWaypoints, 3},
            //    { EventType.EToggleHudCostToStatePoints, 3},
            //    { EventType.EQueueMovie, 3},
            //    { EventType.EStopCustomMusic, 3},
            //    { EventType.ESetOpponentTargetVehicle, 3},
            //    { EventType.ESetNoBrakesModifier, 3},
            //    { EventType.ELockMissionHeat, 3},
            //    { EventType.EForcePursuitEnd, 3},
            //    { EventType.EShowMissionSelectionSet, 3},
            //    { EventType.EPlayAuditionBreakerMusic, 3},
            //    { EventType.ETerminateMusic, 3},
            //    { EventType.EShockObject, 3},
            //    { EventType.ELoadLost, 3},
            //    { EventType.EEnableCollisionGeometry, 3}
            //};
        }

        //[TypeConverter(typeof(ExpandableListConverter<AnyData>))]
        [TypeConverter(typeof(ExpandableObjectConverter))]
        public class elData_generic : elData{
            //keep using this and figure out data types at runtime using a helper class

            public string EventType { get => _eventType.ToString(); set {
                    // As shown: its name, or its number when it has none; hexadecimal and other names are hashes
                    EventType type;
                    if (Enum.TryParse(value, out EventType parsed)) type = parsed;
                    else if (value.TryHexStringToUInt32(out var key)) type = (EventType)key;
                    else type = (EventType)value.VltHashRaw();
                    if (type == _eventType) return; // same type: keep the data
                    _eventType = type;
                    RawData.Clear();
                    foreach (var valueType in EventTypeEditorData.Types[(_game, _eventType)].ValueTypes)
                        RawData.Add(new AnyData(0, valueType));
                }
            }


            /* possible element types + try to unhash
            0x0713D2FA  EHideObject  3 ints
            0x10CCA629      "Setting Heat Level 4" 3.0f 0 0 0 0 0           (Set_HeatLevel)
                            "disable GPS" 3.0f 0 0 0 0 0           (Disable_GPS)
            0x176AED32      "driver_job_00_h" "11,12,13" 0
                            "driver_job_00_f" "15" 0
            0x2554C48A  ESpawnFragment  0x863C2522 0x863C2522 traffic_light_frag 0 1 0 0x01010000 0x01000000 0 0 0
            0x26F76F21      "temp_gps_marker" 0 0           (Engage_GPS_1)
            0x36F79B33      "MISSION_WARN_TIME_30SEC" 0 0 4 3 0 0           (flasher_30_sec_remaining)
                            "MISSION_OBJ_GARAGE_TIME" 0 1 3 3 0 0           (Flasher_GetToTheGarage)
                            "MISSION_WARN_DAMAGECAR" 0 1 4 3 0 0            (0x320F6915)
            0x77E07A60      1 0 0           (Lock_UnscriptedCops)
            0x8FBD153B      0 0 0           (Disable_GPS)
            0xA6DB6F42      4.0f 0 0            (Set_HeatLevel)
            0xAF61D09C      0 0 0           (HUD_HideTimer)
            0xC1AF4FDD  EPlayObjectEffect   bigchunk_hugeobject_hit_world  0 1.0f 0 0x00010000 0 0
                            env_trafficflare 0x3379882C 1.0f 0 0x00010001 0 0
            0xE7FC5225      "time_limit" "MISSION_WARN_HURRYUP" 2           (Flasher_HurryUp_disable)
            0xFC30E977      0 0 0           (HUD_Hide_MinimapMarker)
             */

            [TypeConverter(typeof(ExpandableListConverter<AnyData>))]
            public List<AnyData> RawData { get; set; }

            private readonly GameINT _game = EventTypeEditorData.Game;

            public elData_generic() {
                RawData = new List<AnyData>();
            }

#if DEBUG
            //public static List<uint> dumpedTypes = new List<uint>();
            //public static Dictionary<uint, int> typesLength = new Dictionary<uint,int>();
#endif
            public override uint Assemble(BinaryWriter bw) {
                bw.Write((uint)_eventType);
                foreach (var d in RawData) {
                    bw.Write(d.AsUInt);
                }
                return (uint)(4 + RawData.Count * 4);
            }

            public override void Disassemble(BinaryReader br, uint length) {
                base.Disassemble(br, length);

                var startPos = br.BaseStream.Position;
                _eventType = (EventType)br.ReadUInt32();
                var editorData = EventTypeEditorData.Types[(_game, _eventType)];
                int i = 0;
                while (br.BaseStream.Position < startPos + length) {
                    var data = br.ReadUInt32();
                    if (data == 16777216 && ((EndiannessAwareBinaryReader)br)._endianness == Endianness.Big) data = 1; //surely this band-aid fix won't cause any other issues.....
                    RawData.Add(new AnyData(data, editorData.ValueTypes[i]));
                    i++;
                }
#if DEBUG
                //if (!dumpedTypes.Contains(ElementType)) {
                //    Console.Write($"0x{ElementType:X8}\t");
                //    foreach (var d in RawData) Console.Write($"[{d}]\t");
                //    Console.WriteLine();
                //    dumpedTypes.Add(ElementType);
                //}

                //if (!typesLength.ContainsKey(_elementType)) {
                //    typesLength.Add(_elementType, RawData.Count);
                //} else {
                //    if (typesLength.TryGetValue(_elementType, out var len)) {
                //        if (len != RawData.Count) {
                //            typesLength.Remove(_elementType);
                //            typesLength.Add(_elementType, -1);
                //            Console.WriteLine($"CARP_el : Disassembly length mismatch for element type {ElementType}, expected {len} entries, read {RawData.Count} entries");
                //        }
                //    }
                //}
#endif
            }

            public override void RebuildFields(UDataHeader CARP) {
                var editorData = EventTypeEditorData.Types[(_game, _eventType)];
                for (int i = 0; i < RawData.Count; i++) {
                    var data = RawData[i].AsUInt;
                    if (CARP.GetEntry(data) != null) {
                        editorData.ValueTypes[i].numMatches[eValueType.STRING] += 1;
                        RawData[i].AsString = ((CARP_SingleString)CARP.GetEntry(data)).Name;
                    } else if (data != 0) {
                        if (data > 100000) {
                            editorData.ValueTypes[i].numMatches[eValueType.HASH] += 1;
                        }
                        if (data < 100000) {
                            editorData.ValueTypes[i].numMatches[eValueType.INTEGER] += 1;
                        }
                        float AsFloat = BitConverter.Int32BitsToSingle((int)data);
                        if ((AsFloat > 0.0001f && AsFloat < 100000f) || (AsFloat < -0.0001f && AsFloat > -100000f) || (AsFloat == 0.0f)) {
                            editorData.ValueTypes[i].numMatches[eValueType.FLOAT] += 1;
                        }
                    }
                }
                editorData.update();
            }

            public override string ToString() {
                return _eventType.ToString();
            }

            internal override void CollectDataRecursive(CARP_UnhasherStrings unhasherStrings, List<string> singleStrings, List<string> entryNameStrings, List<CARP_Actions> actions, List<CARP_EventSequences> eventSequences, List<CARP_EventTriggers> eventTriggers, List<CARP_EventsList> eventsLists) {
                foreach (var d in RawData) {
                    if (d.valueType.detected == CARP_EventsList.eValueType.STRING && d.AsString != null) {
                        if (!singleStrings.Contains(d.AsString)) singleStrings.AddVltHashSorted(d.AsString);
                        d.AsUInt = (uint)(UDataHeader.stringToInt("cS") | singleStrings.IndexOf(d.AsString)+1);
                    }
                    //else if (d.valueType.detected == CARP_EventsList.eValueType.HASH && d.AsUInt != 0) {
                    //    if (!unhasherStrings.Contains(d.AsUInt.VltString(LookupReturn.EMPTY))) unhasherStrings.Add(d.AsUInt.VltString(LookupReturn.EMPTY));
                    //}
                }
            }
        }
    }


    /// <summary>
    /// iN - Name for EventSequencer or Mission Leg (ref in EventTrigger or EntryPoint) -> auto generated too ?
    /// </summary>
    public class CARP_EntryName : UData {
        public string Name { get; set; }

        public override string ToString() {
            return $"{Name}";
        }

        public uint Assemble(BinaryWriter bw) {
            var startPos = bw.BaseStream.Position;
            bw.WriteNullTermUTF8(Name);
            return (uint)(bw.BaseStream.Position - startPos);
        }

        public void Disassemble(BinaryReader br, uint length) {
            var startPos = br.BaseStream.Position;
            Name = br.ReadNullTermUTF8();
        }
        public uint GetCount() => Name.VltHashRaw();
        public bool IsIndexed() => true;
        public void RebuildFields(UDataHeader CARP) { }
    }






    [TypeConverter(typeof(AnyDataConverter))]
    public class AnyData {
        //UDataHeader CARP;

        public uint AsUInt;
        public string AsString;
        public CARP_EventsList.EventTypeEditorData.ValueType valueType;

        public CARP_EventsList.eValueType ValueType { get => valueType.detected; set => valueType.detected = value; }
        public string Value { get => ToString(); 
            set {
                switch (valueType.detected) {
                    case CARP_EventsList.eValueType.HASH:
                    case CARP_EventsList.eValueType.UNKNOWN:
                        // As shown: empty for 0, hexadecimal for a hash without a name
                        if (String.IsNullOrEmpty(value)) AsUInt = 0;
                        else if (value.TryHexStringToUInt32(out var hash)) AsUInt = hash;
                        else AsUInt = value.VltHashRaw();
                        break;
                    case CARP_EventsList.eValueType.INTEGER:
                        if (value.TryHexStringToUInt32(out AsUInt)) break;
                        AsUInt = UInt32.Parse(value);
                        break;
                    case CARP_EventsList.eValueType.FLOAT:
                        AsUInt = (uint)BitConverter.SingleToInt32Bits(float.Parse(value));
                        break;
                    case CARP_EventsList.eValueType.STRING:
                        AsString = String.IsNullOrEmpty(value) && AsString is null ? null : value; // empty is shown for none
                        break;
                }
            }
        }

        public AnyData(uint data, CARP_EventsList.EventTypeEditorData.ValueType valueType) {
            //CARP = carp;
            AsUInt = data;
            this.valueType = valueType;
        }

        public override string ToString() {
            switch (valueType.detected) {
                case CARP_EventsList.eValueType.HASH:
                case CARP_EventsList.eValueType.UNKNOWN:
                    return $"{AsUInt.VltString(LookupReturn.EMPTY)}";
                case CARP_EventsList.eValueType.INTEGER:
                    return $"{AsUInt}";
                case CARP_EventsList.eValueType.FLOAT:
                    return $"{BitConverter.Int32BitsToSingle((int)AsUInt)}";
                case CARP_EventsList.eValueType.STRING:
                    if (AsString == null) return "";
                    return AsString;
                default:
                    return "INVALID VALUE TYPE";
            }


            //string s = "";

            //if (CARP.GetEntry(AsUInt) != null) s += $"ref to {AsUInt.TagString()}: {CARP.GetEntry(AsUInt)} ";
            ////if ((((AsUInt >> 8) & 0xff) == 0 && (((AsUInt >> 16) & 0x2020) != 0))) s += $"ref to '{(char)((AsUInt >> 24) & 0xff)}{(char)((AsUInt >> 16) & 0xff)} #{(AsUInt & 0xff)}' ";
            //if (AsUInt > 10000) s += AsUInt.VltString(LookupReturn.EMPTY) + " ";
            //if (AsUInt < 100000) s += AsUInt + " ";
            //float AsFloat = BitConverter.Int32BitsToSingle((int)AsUInt);
            //if ((AsFloat > 0.0001f && AsFloat < 100000f) || (AsFloat < -0.0001f && AsFloat > -100000f)) s += AsFloat + " ";
            //return s;
        }
    }

    #endregion



    public class CallbackList<T> : List<T> {

    }




    public class CARPHeaderConverter : ExpandableObjectConverter {
        public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes) {
            var entry = value as UDataHeader;
            var props = new List<PropertyDescriptor>();

            //if (entry.Children != null && entry.Children.Count > 0) 
            foreach (var item in base.GetProperties(context, value, attributes)) {
                if ((!((PropertyDescriptor)item).Name.Equals("Children")) || (entry.Children != null && entry.Children.Count > 0))
                    props.Add((PropertyDescriptor)item);
            }

            foreach (PropertyDescriptor prop in TypeDescriptor.GetProperties(entry.InnerData, attributes)) {
                props.Add(new NestedPropertyDescriptor<UDataHeader, object>(prop));
            }
            return new PropertyDescriptorCollection(props.ToArray());
        }
    }

    public class AnyDataConverter : ExpandableObjectConverter {
        public override bool CanConvertFrom(
        ITypeDescriptorContext context, Type sourceType) {

            if (sourceType == typeof(string))
                return true;

            return base.CanConvertFrom(context, sourceType);
        }

        public override object ConvertFrom(
        ITypeDescriptorContext context,
        CultureInfo culture,
        object value) {

            if (value is string text &&
                context?.PropertyDescriptor != null) {

                var entry = context.PropertyDescriptor.GetValue(context.Instance)
                    as AnyData;

                if (entry != null) {
                    entry.Value = text;
                    return entry;
                }
            }

            return base.ConvertFrom(context, culture, value);
        }

    }

    //public class LinkConverter<T> : ExpandableObjectConverter {
    //    public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes) {
    //        var entry = value as Link<T>;
    //        var props = new List<PropertyDescriptor>();

    //        //foreach (var item in base.GetProperties(context, value, attributes)) {
    //        //    if ((!((PropertyDescriptor)item).Name.Equals("Children")) || (entry.Children != null && entry.Children.Count > 0))
    //        //        props.Add((PropertyDescriptor)item);
    //        //}

    //        if (entry != null && entry.Element != null) foreach (PropertyDescriptor prop in TypeDescriptor.GetProperties(entry.Element, attributes)) {
    //            props.Add(new NestedPropertyDescriptor<Link<T>,T>(prop));
    //        }
    //        return new PropertyDescriptorCollection(props.ToArray());
    //    }
    //}

    public class NestedPropertyDescriptor<T,t> : PropertyDescriptor {
        private readonly PropertyDescriptor _inner;

        public NestedPropertyDescriptor(PropertyDescriptor inner)
            : base(inner.Name, GetAttributes(inner)) {
            _inner = inner;
        }

        private static Attribute[] GetAttributes(PropertyDescriptor property) {
            var attributes = new List<Attribute>();

            foreach (Attribute attribute in property.Attributes)
                attributes.Add(attribute);

            return attributes.ToArray();
        }

        public override Type ComponentType =>
            typeof(T);

        public override Type PropertyType =>
            _inner.PropertyType;

        public override bool IsReadOnly =>
            _inner.IsReadOnly;

        public override bool CanResetValue(object component) =>
            _inner.CanResetValue(GetData(component));

        public override object GetValue(object component) =>
            _inner.GetValue(GetData(component));

        public override void SetValue(object component, object value) {
            _inner.SetValue(GetData(component), value);
        }

        public override void ResetValue(object component) {
            _inner.ResetValue(GetData(component));
        }

        public override bool ShouldSerializeValue(object component) =>
            _inner.ShouldSerializeValue(GetData(component));

        private static object GetData(object component) {
            if (typeof(T) == typeof(UDataHeader)) return ((UDataHeader)component).InnerData;
            if (typeof(T) == typeof(Link<t>)) return ((Link<t>)component).Element;
            return null;
        }
    }
}