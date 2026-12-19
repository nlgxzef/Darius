using CoreExtensions.Conversions;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Interface;
using Nikki.Support.Shared.Parts.FNGParts;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;



namespace Nikki.Support.Shared.Class
{
    /// <summary>
    /// <see cref="FNGroup"/> is a collection of frontend group elements and scripts.
    /// </summary>
    public abstract class FNGroup : Collectable, IAssembly
    {
        #region Main Properties

        /// <summary>
        /// Collection Name of the class.
        /// </summary>
        [ReadOnly(true)]
        [Category("Main")]
        public override string CollectionName { get; set; }

        /// <summary>
        /// Game to which the class belongs to.
        /// </summary>
        public override GameINT GameINT => GameINT.None;

        /// <summary>
        /// Game string to which the class belongs to.
        /// </summary>
        public override string GameSTR => GameINT.None.ToString();

        /// <summary>
        /// Binary memory hash of the Collection Name.
        /// </summary>
        [Category("Main")]
        [TypeConverter(typeof(HexConverter))]
        public virtual uint BinKey => this.CollectionName.BinHash();

        /// <summary>
        /// Vault memory hash of the Collection Name.
        /// </summary>
        [Category("Main")]
        [TypeConverter(typeof(HexConverter))]
        public virtual uint VltKey => this.CollectionName.VltHash();

        /// <summary>
        /// List of all <see cref="FEngColor"/> that <see cref="FNGroup"/> contains.
        /// </summary>
        protected List<FEngColor> _colorinfo = new List<FEngColor>();

        /// <summary>
        /// Length of the color information array.
        /// </summary>
        [Browsable(false)]
        public int FEngColorCount => this._colorinfo.Count;

        /// <summary>
        /// Data of the package, as the FEngFiles chunk holds it.
        /// </summary>
        [Browsable(false)]
        public abstract byte[] Data { get; }

        /// <summary>
        /// Name of the package, as its header states it.
        /// </summary>
        [Category("Package")]
        [Description("Name of the package, as its header states it.")]
        public string PackageName => this.Info.Name;

        /// <summary>
        /// File name the package was built from, as its header states it.
        /// </summary>
        [Category("Package")]
        [Description("File name the package was built from, as its header states it.")]
        public string InternalName => this.Info.Filename;

        /// <summary>
        /// Number of objects in the package.
        /// </summary>
        [Category("Package")]
        [Description("Number of objects in the package, groups and the objects in them included.")]
        public int Objects => this.Info.Objects;

        /// <summary>
        /// Number of messages the package itself responds to.
        /// </summary>
        [Category("Package")]
        [Description("Number of messages the package itself responds to; the responses of its objects are not counted.")]
        public int MessageResponses => this.Info.Responses;

        /// <summary>
        /// Number of resources (textures, fonts, packages and so on) the package requests.
        /// </summary>
        [Category("Package")]
        [Description("Number of resources (textures, fonts, packages and so on) the package requests.")]
        public int ResourceRequests => this.Info.Requests;

        private sealed class PackageInfo
        {
            public byte[] Source;
            public string Name = String.Empty;
            public string Filename = String.Empty;
            public int Objects;
            public int Responses;
            public int Requests;
        }

        private PackageInfo _info;

        // Read from the data again only when it is replaced
        private PackageInfo Info
        {
            get
            {
                var data = this.Data;
                if (this._info is null || !ReferenceEquals(this._info.Source, data)) this._info = ReadPackage(data);
                return this._info;
            }
        }

        // The package is a chunk (FEn\xE7) of chunks: PkHd is its header, Res\xCC holds RsRq, the resource requests,
        // Obj\xCC holds one Obj\xEA for each object, and PkgR holds the tags of the package's message responses
        private static PackageInfo ReadPackage(byte[] data)
        {
            var info = new PackageInfo() { Source = data };
            if (data is null || data.Length < 8) return info;

            // big endian packages have their chunk IDs byte swapped
            bool big = BitConverter.ToUInt32(data, 0) == 0x46456EE7;
            if (!big && BitConverter.ToUInt32(data, 0) != 0xE76E4546) return info;

            uint U32(int at)
            {
                var value = BitConverter.ToUInt32(data, at);
                return big ? (value >> 24) | ((value >> 8) & 0xFF00) | ((value << 8) & 0xFF0000) | (value << 24) : value;
            }

            ushort U16(int at)
            {
                var value = BitConverter.ToUInt16(data, at);
                return big ? (ushort)((value >> 8) | (value << 8)) : value;
            }

            string Text(int at, int length)
            {
                if (length <= 0 || at + length > data.Length) return String.Empty;
                return System.Text.Encoding.ASCII.GetString(data, at, length).TrimEnd('\0');
            }

            void Walk(int start, int end, Action<uint, int, int> chunk)
            {
                for (int at = start; at + 8 <= end;)
                {

                    var id = U32(at);
                    var size = (int)U32(at + 4);
                    if (size < 0 || at + 8 + size > end) break;
                    chunk(id, at + 8, size);
                    at += 8 + size;

                }
            }

            try
            {

                var length = Math.Min(data.Length, 8 + (int)Math.Min(U32(4), Int32.MaxValue - 8));

                Walk(8, length, (id, at, size) =>
                {
                    switch (id)
                    {
                        case 0x64486B50: // PkHd
                            if (size < 0x18) break;
                            var nameLength = (int)U32(at + 0x10);
                            var fileLength = (int)U32(at + 0x14);
                            info.Name = Text(at + 0x18, nameLength);
                            info.Filename = Text(at + 0x18 + nameLength, fileLength);
                            break;

                        case 0xCC736552: // Res\xCC
                            Walk(at, at + size, (inner, from, _) =>
                            {
                                if (inner == 0x71527352) info.Requests = (int)U32(from); // RsRq
                            });
                            break;

                        case 0xCC6A624F: // Obj\xCC
                            Walk(at, at + size, (inner, _, _) =>
                            {
                                if (inner == 0xEA624F46) ++info.Objects; // Obj\xEA
                            });
                            break;

                        case 0x52676B50: // PkgR: tags of an ID and a size each, Mi starts a response
                            for (int tag = at; tag + 4 <= at + size;)
                            {

                                if (U16(tag) == 0x694D) ++info.Responses;
                                tag += 4 + U16(tag + 2);

                            }
                            break;
                    }
                });

            }
            catch (Exception)
            {
                // a package that is cut short shows what could be read
            }

            return info;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Casts all attributes from this object to another one.
        /// </summary>
        /// <param name="CName">CollectionName of the new created object.</param>
        /// <returns>Memory casted copy of the object.</returns>
        public override Collectable MemoryCast(string CName)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Assembles <see cref="FNGroup"/> into a byte array.
        /// </summary>
        /// <param name="bw"><see cref="BinaryWriter"/> to write <see cref="FNGroup"/> with.</param>
        public abstract void Assemble(BinaryWriter bw);

        /// <summary>
        /// Disassembles array into <see cref="FNGroup"/> properties.
        /// </summary>
        /// <param name="br"><see cref="BinaryReader"/> to read <see cref="FNGroup"/> with.</param>
        public abstract void Disassemble(BinaryReader br);

        /// <summary>
        /// Serializes instance into a byte array and stores it in the file provided.
        /// </summary>
        /// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
        public abstract void Serialize(BinaryWriter bw);

        /// <summary>
        /// Deserializes byte array into an instance by loading data from the file provided.
        /// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
        public abstract void Deserialize(BinaryReader br);

        /// <summary>
        /// Gets <see cref="FEngColor"/> from a specific index.
        /// </summary>
        /// <param name="index">Index of the color.</param>
        /// <returns><see cref="FEngColor"/> class.</returns>
        public virtual FEngColor GetColor(int index) =>
            index >= this.FEngColorCount ? null : this._colorinfo[index];

        /// <summary>
        /// Sets new <see cref="FEngColor"/> at specific color.
        /// </summary>
        /// <param name="index">Index of the color to set.</param>
        /// <param name="color">New <see cref="FEngColor"/> to set.</param>
        public virtual void SetOne(int index, FEngColor color)
        {
            var thiscolor = this.GetColor(index);

            if (thiscolor == null)
            {

                throw new ArgumentException($"Color with index {index} does not exist");

            }

            thiscolor.Alpha = color.Alpha;
            thiscolor.Red = color.Red;
            thiscolor.Green = color.Green;
            thiscolor.Blue = color.Blue;
        }

        /// <summary>
        /// Sets same <see cref="FEngColor"/> to a specific color.
        /// </summary>
        /// <param name="index">Index of the <see cref="FEngColor"/> to match.</param>
        /// <param name="newbase">New <see cref="FEngColor"/> to set.</param>
        /// <param name="keepalpha">True if alpha value should be kept; false otherwise.</param>
        public virtual void SetSame(int index, FEngColor newbase, bool keepalpha)
        {
            var excolor = this.GetColor(index);

            if (excolor == null)
            {

                throw new ArgumentException($"Color with index {index} does not exist.");

            }

            var sample = new FEngColor(null)
            {
                Alpha = excolor.Alpha,
                Red = excolor.Red,
                Green = excolor.Green,
                Blue = excolor.Blue
            };

            foreach (var color in this._colorinfo)
            {

                if (color == sample)
                {
                
                    color.Red = newbase.Red;
                    color.Green = newbase.Green;
                    color.Blue = newbase.Blue;
                    if (!keepalpha) color.Alpha = newbase.Alpha;
                
                }
            
            }
        }

        /// <summary>
        /// Sets all <see cref="FEngColor"/> to a specific color.
        /// </summary>
        /// <param name="color"><see cref="FEngColor"/> to set for all colors.</param>
        /// <param name="keepalpha">True if alpha value should be kept; false otherwise.</param>
        public virtual void TrySetAll(FEngColor color, bool keepalpha)
        {
            foreach (var thiscolor in this._colorinfo)
            {

                thiscolor.Red = color.Red;
                thiscolor.Green = color.Green;
                thiscolor.Blue = color.Blue;
                if (!keepalpha) thiscolor.Alpha = color.Alpha;
            
            }
        }

        #endregion
    }
}