using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Enum;
using System.IO;
using System.Buffers.Binary;
using System.Text;
using System;



namespace Nikki.Utils
{
	public static class BinaryUtils
	{
		public static void AlignReader(this BinaryReader br, int alignment, long absOffset = 0)
		{
			var offset = absOffset + br.BaseStream.Position;
			var diff = alignment - (offset % alignment);
			if (diff != alignment) br.BaseStream.Position += diff;
		}

		public static void AlignReaderPow2(this BinaryReader br, int alignment, long absOffset = 0)
		{
			var offset = absOffset + br.BaseStream.Position;
			var diff = alignment - (offset & (alignment - 1));
			if (diff != alignment) br.BaseStream.Position += diff;
		}

		public static void AlignWriter(this BinaryWriter bw, int alignment, long reference = 0, byte pattern = (byte)0x11)
		{
			var offset = bw.BaseStream.Position - reference;
			var diff = alignment - (offset % alignment);
			if (diff == alignment) diff = 0;
			for (int i = 0; i < diff; ++i) bw.Write(pattern);
		}

        public static void FastAlignWriter(this BinaryWriter bw, int alignment, long reference = 0) {
            var offset = bw.BaseStream.Position - reference;
            var diff = alignment - (offset % alignment);
            if (diff == alignment) return;
			bw.BaseStream.Position += diff;
        }

        public static void AlignWriterPow2(this BinaryWriter bw, int alignment, long reference = 0, byte pattern = (byte)0x11)
		{
			var offset = bw.BaseStream.Position - reference;
			var diff = alignment - (offset & (alignment - 1));
			if (diff == alignment) diff = 0;
			for (int i = 0; i < diff; ++i) bw.Write(pattern);
		}

		public static void GeneratePadding(this BinaryWriter bw, string mark, Alignment alignment)
		{
			if (bw.BaseStream.Position == 0) return;

			if (alignment.AlignType == Alignment.AlignmentType.Actual)
			{
				var start = bw.BaseStream.Position;
				var difference = 0x10 - start % 0x10;
				difference += alignment.Align;

				var size = difference + 0x50;

				var end = start + size;

				bw.Write((int)0); // write padding ID
				bw.Write((int)(size - 8));   // write size
				bw.WriteEnum(BinBlockID.Nikki); // write definition of a padding
				bw.Write((int)0); // write flags

				bw.WriteNullTermUTF8("Padding Block", 0x20); // write type of block
				bw.WriteNullTermUTF8(mark, 0x20); // write watermark passed

				while (bw.BaseStream.Position < end) bw.Write((byte)0); // write the rest

			}
			else
			{

				var start = bw.BaseStream.Position;
				var difference = alignment.Align - ((start + 0x50) % alignment.Align);

				if (difference == alignment.Align) difference = 0;

				var size = difference + 0x50;

				var end = start + size;

				bw.Write((int)0); // write padding ID
				bw.Write((int)(size - 8));   // write size
				bw.WriteEnum(BinBlockID.Nikki); // write definition of a padding
				bw.Write((int)0); // write flags

				bw.WriteNullTermUTF8("Padding Block", 0x20); // write type of block
				bw.WriteNullTermUTF8(mark, 0x20); // write watermark passed

				while (bw.BaseStream.Position < end) bw.Write((byte)0); // write the rest

			}
		}
	
		private static void MakeBigAlign(this BinaryWriter bw, string mark, int alignment)
		{
			if (bw.BaseStream.Position == 0) return;

			var start = bw.BaseStream.Position;
			alignment += 0x100;

			var difference = alignment - ((start + 0x50) % 0x100);
			if (difference == alignment) difference = 0;

			var size = difference + 0x50;

			var end = start + size;

			bw.Write((int)0); // write padding ID
			bw.Write((int)(size - 8));   // write size
			bw.WriteEnum(BinBlockID.Nikki); // write definition of a padding
			bw.Write((int)0); // write flags

			bw.WriteNullTermUTF8("Padding Block", 0x20); // write type of block
			bw.WriteNullTermUTF8(mark, 0x20); // write watermark passed

			while (bw.BaseStream.Position < end) bw.Write((byte)0); // write the rest
		}

		public static void GenerateAlignment(this BinaryWriter bw, string mark, long position, BinBlockID id)
		{
			int dif;

			switch (id)
			{
				// Padding is just padding, return
				case BinBlockID.Padding:
					return;

				// Those IDs require Actual alignment based on their previous one
				case BinBlockID.AcidEffects:
				case BinBlockID.AcidEmitters:
				case BinBlockID.EAGLSkeleton:
				case BinBlockID.EAGLAnimations:
				case BinBlockID.LightSourcePack:
				case BinBlockID.EmitterLibrary:
				case BinBlockID.EventTriggers:
				case BinBlockID.EventSequence:
				case BinBlockID.FEngFont:
				case BinBlockID.GeometryPack:
				case BinBlockID.GCareer_Styles:
				case BinBlockID.NISDescription:
				case BinBlockID.NISScript:
				case BinBlockID.PCAWater0:
				case BinBlockID.QuickSpline:
				case BinBlockID.ScenerySection:
				case BinBlockID.StyleMomentsInfo:
				case BinBlockID.TrackPosMarkers:
				case BinBlockID.WorldBounds:
				case BinBlockID.WCollisionPack:
				case BinBlockID.Weatherman:
				case BinBlockID.WWorld:
					dif = (int)(position % 0x100);
					MakeBigAlign(bw, mark, dif);
					return;

				case BinBlockID.WorldAnimHeader:
				case BinBlockID.WorldAnimMatrices:
				case BinBlockID.WorldAnimRTNode:
				case BinBlockID.WorldAnimNodeInfo:
				case BinBlockID.WorldAnimPointer:
					if ((byte)position == (byte)bw.BaseStream.Position) return;
					dif = (int)(position % 0x100);
					MakeBigAlign(bw, mark, dif);
					return;

				default:
					// If we encountered known ID, do the padding accordingly
					if (Map.BlockToAlignment.TryGetValue(id, out var align))
					{

						GeneratePadding(bw, mark, align);

					}

					// Else generate padding based on previous position
					else
					{

						dif = (int)(position % 0x10);
						align = new Alignment(dif, Alignment.AlignmentType.Actual);
						GeneratePadding(bw, mark, align);

					}

					return;

			}



		}
	}






    // Source - https://stackoverflow.com/a/65669848
    // Posted by Mahmoud Ali
    // Retrieved 2026-10-04, License - CC BY-SA 4.0

    public enum Endianness {
        Little,
        Big,
    }
    public class EndiannessAwareBinaryReader : BinaryReader {

        public Endianness _endianness = Endianness.Little;

        public EndiannessAwareBinaryReader(Stream input) : base(input) {
        }

        public EndiannessAwareBinaryReader(Stream input, Encoding encoding) : base(input, encoding) {
        }

        public EndiannessAwareBinaryReader(Stream input, Encoding encoding, bool leaveOpen) : base(
            input, encoding, leaveOpen) {
        }

        public EndiannessAwareBinaryReader(Stream input, Endianness endianness) : base(input) {
            _endianness = endianness;
        }

        public EndiannessAwareBinaryReader(Stream input, Encoding encoding, Endianness endianness) :
            base(input, encoding) {
            _endianness = endianness;
        }

        public EndiannessAwareBinaryReader(Stream input, Encoding encoding, bool leaveOpen,
            Endianness endianness) : base(input, encoding, leaveOpen) {
            _endianness = endianness;
        }

        public override short ReadInt16() => ReadInt16(_endianness);

        public override int ReadInt32() => ReadInt32(_endianness);

        public override long ReadInt64() => ReadInt64(_endianness);

        public override ushort ReadUInt16() => ReadUInt16(_endianness);

        public override uint ReadUInt32() => ReadUInt32(_endianness);

        public override ulong ReadUInt64() => ReadUInt64(_endianness);

        public override float ReadSingle() => BitConverter.Int32BitsToSingle(ReadInt32(_endianness));

        public override double ReadDouble() => BitConverter.Int64BitsToDouble(ReadInt64(_endianness));

        // Reads as many bytes as fit, or until the stream ends, the way ReadBytes does, without allocating an array
        private Span<byte> Fill(Span<byte> buffer)
        {
            int total = 0;

            while (total < buffer.Length)
            {
                int read = this.Read(buffer.Slice(total));
                if (read == 0) break;
                total += read;
            }

            return buffer.Slice(0, total);
        }

        public short ReadInt16(Endianness endianness)
        {
            Span<byte> buffer = stackalloc byte[sizeof(short)];
            var bytes = this.Fill(buffer);
            return endianness == Endianness.Little
                ? BinaryPrimitives.ReadInt16LittleEndian(bytes)
                : BinaryPrimitives.ReadInt16BigEndian(bytes);
        }

        public int ReadInt32(Endianness endianness)
        {
            Span<byte> buffer = stackalloc byte[sizeof(int)];
            var bytes = this.Fill(buffer);
            return endianness == Endianness.Little
                ? BinaryPrimitives.ReadInt32LittleEndian(bytes)
                : BinaryPrimitives.ReadInt32BigEndian(bytes);
        }

        public long ReadInt64(Endianness endianness)
        {
            Span<byte> buffer = stackalloc byte[sizeof(long)];
            var bytes = this.Fill(buffer);
            return endianness == Endianness.Little
                ? BinaryPrimitives.ReadInt64LittleEndian(bytes)
                : BinaryPrimitives.ReadInt64BigEndian(bytes);
        }

        public ushort ReadUInt16(Endianness endianness)
        {
            Span<byte> buffer = stackalloc byte[sizeof(ushort)];
            var bytes = this.Fill(buffer);
            return endianness == Endianness.Little
                ? BinaryPrimitives.ReadUInt16LittleEndian(bytes)
                : BinaryPrimitives.ReadUInt16BigEndian(bytes);
        }

        public uint ReadUInt32(Endianness endianness)
        {
            Span<byte> buffer = stackalloc byte[sizeof(uint)];
            var bytes = this.Fill(buffer);
            return endianness == Endianness.Little
                ? BinaryPrimitives.ReadUInt32LittleEndian(bytes)
                : BinaryPrimitives.ReadUInt32BigEndian(bytes);
        }

        public ulong ReadUInt64(Endianness endianness)
        {
            Span<byte> buffer = stackalloc byte[sizeof(ulong)];
            var bytes = this.Fill(buffer);
            return endianness == Endianness.Little
                ? BinaryPrimitives.ReadUInt64LittleEndian(bytes)
                : BinaryPrimitives.ReadUInt64BigEndian(bytes);
        }
    }

}
