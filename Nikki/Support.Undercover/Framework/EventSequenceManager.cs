using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Exception;
using Nikki.Support.Undercover.Class;
using Nikki.Utils;
using System;
using System.IO;

namespace Nikki.Support.Undercover.Framework {

    public class EventSequenceManager : Manager<EventSequence>
    {
        public override GameINT GameINT => GameINT.Undercover;

        public override string GameSTR => GameINT.Undercover.ToString();

        public override string Name => "EventSequence";

        public override bool AllowsNoSerialization => true;

        internal bool _readonly = false;
        public override bool IsReadOnly => _readonly;

        public override Alignment Alignment { get; }

        public override Type CollectionType => typeof(EventSequence);

        public EventSequenceManager(FileBase db) : base(db) //Datamap
        {
            this.Extender = 50;
            this.Alignment = Alignment.Default;
        }


        internal override void Assemble(BinaryWriter bw, string mark) {
            if (this.Count == 0) return;

            //this.SortByKey();

            bw.GeneratePadding(mark, this.Alignment);

            bw.Write(0);
            bw.Write(0); //force additional padding block
            bw.WriteEnum(BinBlockID.EventSequence);
            bw.Write(-1);
            var start = bw.BaseStream.Position;

            foreach (var collection in this) {
                collection.Assemble(bw);
            }

            var end = bw.BaseStream.Position;
            bw.BaseStream.Position = start - 4;
            bw.Write((int)(end - start));
            bw.BaseStream.Position = end;
        }

        // EventSequence learns the field types of each event in a table all files share, so one file at a time
        private static readonly object _type_learning = new object();

        internal override void Disassemble(BinaryReader br, Block block) {
            lock (_type_learning) {
                this.Capacity = 0;
                if (Block.IsNullOrEmpty(block)) return;
                if (block.BlockID != BinBlockID.EventSequence) return;

                for (int loop = 0; loop < block.Offsets.Count; ++loop) {

                    br.BaseStream.Position = block.Offsets[loop] + 4;
                    var blockSize = br.ReadInt32();
                    var blockStart = br.BaseStream.Position;

                    while (br.BaseStream.Position < blockStart + blockSize) {
                        this.Add(new EventSequence(br, this)); 
                    }

                }
                this.Capacity = this.Count;
            }
        }

        internal override void CreationCheck(string cname) {
            if (String.IsNullOrWhiteSpace(cname)) throw new ArgumentNullException("CollectionName cannot be null, empty or whitespace");
            //if (cname.Contains(" ")) throw new ArgumentException("CollectionName cannot contain whitespace");
            if (this.Find(cname) != null) throw new CollectionExistenceException(cname);
        }

        public override void Export(string cname, BinaryWriter bw, bool serialized = true) {
            var index = this.IndexOf(cname);

            if (index == -1) {
                throw new Exception($"Collection named {cname} does not exist");
            } else {
                if (serialized) this[index].Serialize(bw);
                else this[index].Assemble(bw); 
            }
        }

        public override void Import(SerializeType type, BinaryReader br) {
            var position = br.BaseStream.Position;
            var header = new SerializationHeader();
            header.Read(br);

            var collection = new EventSequence();

            if (header.ID != BinBlockID.Nikki) {
                br.BaseStream.Position = position;
                collection.Disassemble(br);
            } else {
                if (header.Game != this.GameINT) {
                    throw new Exception($"Stated game inside collection is {header.Game}, while should be {this.GameINT}");
                }
                if (header.Name != this.Name) {
                    throw new Exception($"Imported collection is not a collection of type {this.Name}");
                }
                collection.Deserialize(br);

            }

            var index = this.IndexOf(collection);

            if (index == -1) {
                collection.Manager = this;
                this.Add(collection);

            } else {
                switch (type) {
                    case SerializeType.Negate:
                        break;

                    case SerializeType.Synchronize:
                    case SerializeType.Override:
                        collection.Manager = this;
                        this.Replace(collection, index);
                        break;

                    default:
                        break;
                }

            }


        }
    }
}