using CoreExtensions.Conversions;
using CoreExtensions.IO;
using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Attributes;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Exception;
using Nikki.Support.Shared.Parts.SplineParts;
using Nikki.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;



namespace Nikki.Support.Shared.Class
{
	/// <summary>
	/// What a <see cref="QuickSpline"/> needs of its manager.
	/// </summary>
	public interface IQuickSplineManager
	{
		/// <summary>
		/// Game of the manager.
		/// </summary>
		GameINT GameINT { get; }

		/// <summary>
		/// Name of the manager.
		/// </summary>
		string Name { get; }

		/// <summary>
		/// Throws if a spline cannot be named so.
		/// </summary>
		void CheckName(string cname, QuickSpline spline);
	}

	/// <summary>
	/// A spline of chunk 0x8003B000 (QuickSpline, BCHUNK_SPEED_SPLINE_PACK): a path through control points, which the
	/// garage's light streaks follow. The game finds it by its key, the hash in its name.
	/// </summary>
	public abstract class QuickSpline : Collectable
	{
		#region Constants

		/// <summary>
		/// Chunk of one spline in the pack.
		/// </summary>
		internal const uint SplineID = 0x8003B001;

		/// <summary>
		/// Chunk of the header (struct QuickSpline) of a spline.
		/// </summary>
		internal const uint HeaderID = 0x0003B002;

		/// <summary>
		/// Chunk of the control points of a spline.
		/// </summary>
		internal const uint PointsID = 0x0003B003;

		internal const int HeaderSize = 0x2C;

		#endregion

		#region Enums

		/// <summary>
		/// How the spline goes on past its first and last control points.
		/// </summary>
		public enum SplineEndPointType : int
		{
			/// <summary>
			/// The spline closes: it goes from the last point back to the first one.
			/// </summary>
			QUICKSPLINE_LOOP = 0,

			/// <summary>
			/// The spline stops at the first and last points.
			/// </summary>
			QUICKSPLINE_LINE = 1,

			/// <summary>
			/// The spline goes on past the first and last points in the direction it has there.
			/// </summary>
			QUICKSPLINE_EXTRAPOLATED = 2,
		}

		#endregion

		#region Fields

		private string _collection_name;

		// struct QuickSpline as stored, with the pointers the game sets when it loads it
		private byte[] _header = new byte[HeaderSize];

		// the point after the one past the last, which the game sets only for looping splines
		private byte[] _tail = new byte[0x10];

		#endregion

		#region Main Properties

		/// <summary>
		/// Manager to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public IQuickSplineManager Manager { get; set; }

		/// <summary>
		/// Game to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override GameINT GameINT => this.Manager?.GameINT ?? GameINT.None;

		/// <summary>
		/// Game string to which the class belongs to.
		/// </summary>
		[Browsable(false)]
		public override string GameSTR => this.GameINT.ToString();

		/// <summary>
		/// Name of the spline: the hexadecimal key the game finds it by (0x87F7F734), or a name whose hash is that key.
		/// </summary>
		[AccessModifiable()]
		[Category("Main")]
		[Description("Name of the spline: the hexadecimal key the game finds it by (0x87F7F734), or a name whose hash is that key.")]
		public override string CollectionName
		{
			get => this._collection_name;
			set
			{
				this.Manager?.CheckName(value, this);
				this._collection_name = value;
				BitConverter.GetBytes(RecordFields.StringToHash(value)).CopyTo(this._header, 0x00);
			}
		}

		/// <summary>
		/// Key the game finds the spline by.
		/// </summary>
		[Category("Main")]
		[Description("Key the game finds the spline by.")]
		[TypeConverter(typeof(HexConverter))]
		public uint Key => BitConverter.ToUInt32(this._header, 0x00);

		#endregion

		#region Spline Properties

		/// <summary>
		/// How the spline goes on past its first and last control points.
		/// </summary>
		[AccessModifiable()]
		[Category("Spline")]
		[Description("How the spline goes on past its first and last control points.")]
		public SplineEndPointType EndPointType
		{
			get => (SplineEndPointType)BitConverter.ToInt32(this._header, 0x04);
			set => BitConverter.GetBytes((int)value).CopyTo(this._header, 0x04);
		}

		/// <summary>
		/// Kind of curve through the points; the games know only 0, Overhauser (Catmull-Rom).
		/// </summary>
		[AccessModifiable()]
		[Category("Spline")]
		[Description("Kind of curve through the points; the games know only 0, Overhauser (Catmull-Rom).")]
		public int BasisType
		{
			get => BitConverter.ToInt32(this._header, 0x08);
			set => BitConverter.GetBytes(value).CopyTo(this._header, 0x08);
		}

		/// <summary>
		/// Largest parameter along the spline: the number of control points less one.
		/// </summary>
		[AccessModifiable()]
		[Category("Spline")]
		[Description("Largest parameter along the spline: the number of control points less one.")]
		public float MaxParam
		{
			get => BitConverter.ToSingle(this._header, 0x0C);
			set => BitConverter.GetBytes(value).CopyTo(this._header, 0x0C);
		}

		/// <summary>
		/// Smallest parameter along the spline.
		/// </summary>
		[AccessModifiable()]
		[Category("Spline")]
		[Description("Smallest parameter along the spline.")]
		public float MinParam
		{
			get => BitConverter.ToSingle(this._header, 0x10);
			set => BitConverter.GetBytes(value).CopyTo(this._header, 0x10);
		}

		/// <summary>
		/// Length of the spline: the distance (W) of its last control point.
		/// </summary>
		[AccessModifiable()]
		[Category("Spline")]
		[Description("Length of the spline: the distance (W) of its last control point.")]
		public float Length
		{
			get => BitConverter.ToSingle(this._header, 0x14);
			set => BitConverter.GetBytes(value).CopyTo(this._header, 0x14);
		}

		/// <summary>
		/// Fewest control points the spline can have.
		/// </summary>
		[AccessModifiable()]
		[Category("Spline")]
		[Description("Fewest control points the spline can have.")]
		public sbyte MinControlPoints
		{
			get => (sbyte)this._header[0x1A];
			set => this._header[0x1A] = (byte)value;
		}

		/// <summary>
		/// Control points of the spline, in order. The points before the first and after the last, which the game
		/// needs, are made from them when the spline is written.
		/// </summary>
		[Category("Points")]
		[Description("Control points of the spline, in order. The points before the first and after the last, which the game needs, are made from them when the spline is written.")]
		[TypeConverter(typeof(ExpandableListConverter<SplinePoint>))]
		public List<SplinePoint> ControlPoints { get; } = new List<SplinePoint>();

		/// <summary>
		/// Number of control points.
		/// </summary>
		[AccessModifiable()]
		[Category("Points")]
		[Description("Number of control points.")]
		public int NumberOfControlPoints
		{
			get => this.ControlPoints.Count;
			set
			{
				if (value < 0 || value > UInt16.MaxValue - 3) throw new ArgumentOutOfRangeException(nameof(value), $"A spline can have 0 to {UInt16.MaxValue - 3} control points");
				this.ControlPoints.Resize(value);
			}
		}

		#endregion

		#region Methods

		/// <summary>
		/// Makes a new spline for its manager.
		/// </summary>
		protected void MakeNew(string name, IQuickSplineManager manager)
		{
			this.Manager = manager;
			this.EndPointType = SplineEndPointType.QUICKSPLINE_LINE;
			this.MinControlPoints = 2;
			this.CollectionName = name;
		}

		// a name without the checks of CollectionName, for one read from a file
		internal void SetName(string name) => this._collection_name = name;

		// The data of a chunk past its padding: the game finds it at the next multiple of 16 bytes of the file
		private static int DataStart(long chunk, byte[] data)
		{
			var start = (int)(((chunk + 8 + 15) & ~15L) - (chunk + 8));
			return start <= data.Length ? start : data.Length;
		}

		/// <summary>
		/// Reads the spline of a chunk 0x8003B001.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> at the data of the chunk.</param>
		/// <param name="size">Size of the chunk.</param>
		/// <returns>False if the chunk is not a spline as the game reads it; the spline is not changed then.</returns>
		internal bool Read(BinaryReader br, int size)
		{
			var end = br.BaseStream.Position + size;
			byte[] header = null;
			byte[] points = null;

			while (br.BaseStream.Position + 8 <= end)
			{

				var position = br.BaseStream.Position;
				var id = br.ReadUInt32();
				var length = br.ReadInt32();
				if (length < 0 || br.BaseStream.Position + length > end) return false;

				var data = br.ReadBytes(length);
				var start = DataStart(position, data);

				if (id == HeaderID && header is null) header = data[start..];
				else if (id == PointsID && points is null) points = data[start..];
				else return false;

			}

			if (header is null || points is null || header.Length != HeaderSize || points.Length % 0x10 != 0) return false;

			// the points the game reads: one before the first, the control points and two after the last
			var count = BitConverter.ToUInt16(header, 0x1E);
			if (points.Length / 0x10 != count + 3 || BitConverter.ToUInt16(header, 0x1C) != count) return false;

			this._header = header;
			this._tail = points[^0x10..];
			this.ControlPoints.Clear();

			for (int i = 1; i <= count; ++i)
			{

				this.ControlPoints.Add(new SplinePoint()
				{
					X = BitConverter.ToSingle(points, i * 0x10),
					Y = BitConverter.ToSingle(points, i * 0x10 + 4),
					Z = BitConverter.ToSingle(points, i * 0x10 + 8),
					W = BitConverter.ToSingle(points, i * 0x10 + 12),
				});

			}

			return true;
		}

		// Writes a chunk whose data the game reads at the next multiple of 16 bytes of the file, padded with 0x11
		private static void WritePadded(BinaryWriter bw, uint id, byte[] data)
		{
			var position = bw.BaseStream.Position;
			var pad = (int)(((position + 8 + 15) & ~15L) - (position + 8));
			bw.Write(id);
			bw.Write(pad + data.Length);
			for (int i = 0; i < pad; ++i) bw.Write((byte)0x11);
			bw.Write(data);
		}

		/// <summary>
		/// The points the game reads, made as QuickSpline::FixupEndpoints makes them: one before the first control
		/// point, the control points, and two after the last.
		/// </summary>
		/// <returns>X, Y, Z and W of each point.</returns>
		public float[][] GetStoredPoints()
		{
			var count = this.ControlPoints.Count;
			var result = new float[count + 3][];
			for (int i = 0; i < count; ++i)
			{
				var point = this.ControlPoints[i];
				result[i + 1] = new[] { point.X, point.Y, point.Z, point.W };
			}

			result[0] = new float[4];
			result[count + 1] = new float[4];
			result[count + 2] = Enumerable.Range(0, 4).Select(_ => BitConverter.ToSingle(this._tail, _ * 4)).ToArray();
			if (count == 0) return result;

			var length = this.Length;
			float[] At(int i) => result[i + 1];

			switch (this.EndPointType)
			{
				case SplineEndPointType.QUICKSPLINE_LOOP:
					// the last point before the first and the first two after the last
					result[0] = (float[])At(count - 1).Clone();
					result[count + 1] = (float[])At(0).Clone();
					result[count + 2] = count > 1 ? (float[])At(1).Clone() : (float[])At(0).Clone();
					if (length != 0.0f)
					{
						result[0][3] = (float)((double)At(count - 1)[3] - length);
						result[count + 1][3] = (float)((double)length + At(0)[3]);
						result[count + 2][3] = (float)((double)result[count + 2][3] + length);
					}
					break;

				case SplineEndPointType.QUICKSPLINE_LINE:
					// the first and last points again, at distances past the ends
					result[0] = (float[])At(0).Clone();
					result[count + 1] = (float[])At(count - 1).Clone();
					if (length != 0.0f)
					{
						result[0][3] = count > 1 ? -At(1)[3] : 0.0f;
						result[count + 1][3] = (float)((double)length + length - At(count - 1)[3]);
					}
					break;

				case SplineEndPointType.QUICKSPLINE_EXTRAPOLATED:
					// one step back from the first point and one on from the last
					if (count > 1)
					{
						for (int k = 0; k < 4; ++k)
						{
							result[0][k] = (float)((double)At(0)[k] - ((double)At(1)[k] - At(0)[k]));
							result[count + 1][k] = (float)((double)At(count - 1)[k] + ((double)At(count - 1)[k] - At(count - 2)[k]));
						}
					}
					else
					{
						result[0] = (float[])At(0).Clone();
						result[count + 1] = (float[])At(0).Clone();
					}
					break;

				default:
					result[0] = (float[])At(0).Clone();
					result[count + 1] = (float[])At(count - 1).Clone();
					break;
			}

			return result;
		}

		/// <summary>
		/// Writes the spline as a chunk 0x8003B001.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Assemble(BinaryWriter bw)
		{
			var count = (ushort)this.ControlPoints.Count;
			BitConverter.GetBytes(count).CopyTo(this._header, 0x1C);
			BitConverter.GetBytes(count).CopyTo(this._header, 0x1E);

			var points = new byte[(count + 3) * 0x10];
			var stored = this.GetStoredPoints();
			for (int i = 0; i < stored.Length; ++i)
			{
				for (int k = 0; k < 4; ++k) BitConverter.GetBytes(stored[i][k]).CopyTo(points, i * 0x10 + k * 4);
			}

			var start = bw.BaseStream.Position;
			bw.Write(SplineID);
			bw.Write(0);
			WritePadded(bw, HeaderID, this._header);
			WritePadded(bw, PointsID, points);

			var end = bw.BaseStream.Position;
			bw.BaseStream.Position = start + 4;
			bw.Write((int)(end - start - 8));
			bw.BaseStream.Position = end;
		}

		/// <summary>
		/// Casts all attributes from this object to another one.
		/// </summary>
		/// <param name="CName">CollectionName of the new created object.</param>
		/// <returns>Memory casted copy of the object.</returns>
		public override Collectable MemoryCast(string CName)
		{
			var result = (QuickSpline)Activator.CreateInstance(this.GetType());
			result.Manager = this.Manager;
			result._header = (byte[])this._header.Clone();
			result._tail = (byte[])this._tail.Clone();
			foreach (var point in this.ControlPoints) result.ControlPoints.Add((SplinePoint)point.PlainCopy());
			result.SetName(CName);
			BitConverter.GetBytes(RecordFields.StringToHash(CName)).CopyTo(result._header, 0x00);
			return result;
		}

		/// <summary>
		/// Returns CollectionName, number of control points and Length of the spline as a string value.
		/// </summary>
		/// <returns>String value.</returns>
		public override string ToString() => $"Collection Name: {this.CollectionName} | Game: {this.GameSTR} | {this.ControlPoints.Count} points, length {this.Length}";

		#endregion

		#region Serialization

		/// <summary>
		/// Serializes instance into a byte array and stores it in the file provided.
		/// </summary>
		/// <param name="bw"><see cref="BinaryWriter"/> to write data with.</param>
		public void Serialize(BinaryWriter bw)
		{
			byte[] array;
			using (var ms = new MemoryStream())
			using (var writer = new BinaryWriter(ms))
			{
				writer.WriteNullTermUTF8(this._collection_name);
				writer.Write(this._header);
				writer.Write(this._tail);
				writer.Write(this.ControlPoints.Count);

				foreach (var point in this.ControlPoints)
				{
					writer.Write(point.X);
					writer.Write(point.Y);
					writer.Write(point.Z);
					writer.Write(point.W);
				}

				array = ms.ToArray();
			}

			array = Interop.Compress(array, LZCompressionType.RAWW);

			var header = new SerializationHeader(array.Length, this.GameINT, this.Manager?.Name);
			header.Write(bw);
			bw.Write(array.Length);
			bw.Write(array);
		}

		/// <summary>
		/// Deserializes byte array into an instance by loading data from the file provided.
		/// </summary>
		/// <param name="br"><see cref="BinaryReader"/> to read data with.</param>
		public void Deserialize(BinaryReader br)
		{
			int size = br.ReadInt32();
			var array = Interop.Decompress(br.ReadBytes(size));

			using var ms = new MemoryStream(array);
			using var reader = new BinaryReader(ms);

			this._collection_name = reader.ReadNullTermUTF8();
			this._header = reader.ReadBytes(HeaderSize);
			this._tail = reader.ReadBytes(0x10);
			var count = reader.ReadInt32();
			this.ControlPoints.Clear();

			for (int i = 0; i < count; ++i)
			{
				this.ControlPoints.Add(new SplinePoint()
				{
					X = reader.ReadSingle(),
					Y = reader.ReadSingle(),
					Z = reader.ReadSingle(),
					W = reader.ReadSingle(),
				});
			}
		}

		#endregion
	}
}
