using System;
using System.IO;
using System.ComponentModel;
using Nikki.Core;
using Nikki.Utils;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Support.Prostreet.Framework;
using CoreExtensions.IO;
using CoreExtensions.Conversions;
using Nikki.Reflection.Interface;
using Nikki.Support.Shared.Parts.CarParts;
using Nikki.Support.Undercover.Class;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;



namespace Nikki.Support.Prostreet.Class {
    public class EventSequence : Nikki.Support.Undercover.Class.EventSequence {

        #region Properties
        [Browsable(false)]
        public override GameINT GameINT => this.Manager == null ? GameINT.Prostreet : this.Manager.GameINT;

        [Browsable(false)]
        public override string GameSTR => this.Manager == null ? GameINT.Prostreet.ToString() : this.Manager.GameSTR;


        [Category("Secondary - Raw CARP Data")]
        public override Nikki.Support.Undercover.Class.UDataHeader CARP { get; set; }
        #endregion

        #region Main
        public EventSequence() {
            CARP = new UDataHeader(); //TODO should be UGroup
        }

        public EventSequence(string CName, Manager<Nikki.Support.Undercover.Class.EventSequence> manager) {
            this.Manager = manager;
            this.CollectionName = CName;
            CName.VltHashRaw();
            CARP = new UDataHeader(); //TODO should be UGroup
        }

        public EventSequence(BinaryReader br, Manager<Nikki.Support.Undercover.Class.EventSequence> manager) {
            this.Manager = manager;
            CARP = new UDataHeader(); //TODO should be UGroup
            this.Disassemble(br);
            this.CollectionName.BinHash();
        }
        #endregion

    }

    public class UDataHeader : Nikki.Support.Undercover.Class.UDataHeader {
        public UDataHeader() : base() { }
        public UDataHeader(UData data, uint tag) : base(data, tag) { }

        public override Nikki.Support.Undercover.Class.UDataHeader CreateChild() {
            return new UDataHeader();
        }

        public override UData readEntry(BinaryReader br) {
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
    }


    /// <summary>
    /// eS - One or several sequences
    /// </summary>
    public class CARP_EventSequences : Nikki.Support.Undercover.Class.CARP_EventSequences {
        public CARP_EventSequences(uint nh = 0) : base(nh) { }

        public string DefaultSequence2 { get => _defaultSeq2.VltString(LookupReturn.EMPTY); set => _defaultSeq2 = value.VltHashRaw(); }
        public uint _defaultSeq2;

        public override uint Assemble(BinaryWriter bw) {
            var startPos = bw.BaseStream.Position;
            bw.Write(_defaultSeq);
            bw.Write(_defaultSeq2);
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

        public override void Disassemble(BinaryReader br, uint length) {
            var startPos = br.BaseStream.Position;
            _defaultSeq = br.ReadUInt32();
            _defaultSeq2 = br.ReadUInt32();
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

        internal override void CollectDataRecursive(CARP_UnhasherStrings unhasherStrings, List<string> singleStrings, List<string> entryNameStrings, List<CARP_Actions> actions, List<Nikki.Support.Undercover.Class.CARP_EventSequences> eventSequences, List<Nikki.Support.Undercover.Class.CARP_EventTriggers> eventTriggers, List<CARP_EventsList> eventsLists) {
            if (!unhasherStrings.Contains(DefaultSequence2)) unhasherStrings.AddVltHashSorted(DefaultSequence2);
            base.CollectDataRecursive(unhasherStrings, singleStrings, entryNameStrings, actions, eventSequences, eventTriggers, eventsLists);
        }

    }
    

    /// <summary>
    /// eT - Trigger for an event
    /// </summary>
    public class CARP_EventTriggers : Nikki.Support.Undercover.Class.CARP_EventTriggers {

        /// <summary>
        /// mFilter of the trigger record; ProStreet's record is {mNumStimuli, mFilter, mActionSeq, mActionFlags}.
        /// </summary>
        public uint Filter { get; set; }

        public CARP_EventTriggers() : base() { }
        public CARP_EventTriggers(uint uH) : base(uH) { }

        public override uint Assemble(BinaryWriter bw) {
            var startPos = bw.BaseStream.Position;
            bw.Write(Triggers.Count);
            bw.Write(Filter);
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

        public override void Disassemble(BinaryReader br, uint length) {
            var startPos = br.BaseStream.Position;
            var NumHashData = br.ReadUInt32();
            Filter = br.ReadUInt32();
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
    }

}