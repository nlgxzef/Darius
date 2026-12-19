using CoreExtensions.Conversions;
using Nikki.Reflection.Abstract;
using Nikki.Utils;
using System;
using System.ComponentModel;



namespace Nikki.Support.Shared.Parts.SolidParts
{
	/// <summary>
	/// What a solid (a model) of a solid list holds, as read from its eSolid. Read only.
	/// </summary>
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public class SolidInfo : SubPart
	{
		/// <summary>
		/// Name of the solid.
		/// </summary>
		[ReadOnly(true)]
		[Category("Main")]
		public string Name { get; set; }

		/// <summary>
		/// Bin hash of the name, which the game finds the solid by.
		/// </summary>
		[ReadOnly(true)]
		[Category("Main")]
		[TypeConverter(typeof(HexConverter))]
		public uint NameHash { get; set; }

		/// <summary>
		/// Version of the solid structure.
		/// </summary>
		[ReadOnly(true)]
		[Category("Main")]
		public byte Version { get; set; }

		/// <summary>
		/// Flags of the solid.
		/// </summary>
		[ReadOnly(true)]
		[Category("Main")]
		[TypeConverter(typeof(HexConverter))]
		public ushort Flags { get; set; }

		/// <summary>
		/// Number of polygons.
		/// </summary>
		[ReadOnly(true)]
		[Category("Geometry")]
		public short NumPolys { get; set; }

		/// <summary>
		/// Number of vertices.
		/// </summary>
		[ReadOnly(true)]
		[Category("Geometry")]
		public short NumVerts { get; set; }

		/// <summary>
		/// Number of bones.
		/// </summary>
		[ReadOnly(true)]
		[Category("Geometry")]
		public sbyte NumBones { get; set; }

		/// <summary>
		/// Number of position markers.
		/// </summary>
		[ReadOnly(true)]
		[Category("Geometry")]
		public sbyte NumPositionMarkers { get; set; }

		/// <summary>
		/// Lowest X of the bounding box.
		/// </summary>
		[ReadOnly(true)]
		[Category("Bounds")]
		public float AABBMinX { get; set; }

		/// <summary>
		/// Lowest Y of the bounding box.
		/// </summary>
		[ReadOnly(true)]
		[Category("Bounds")]
		public float AABBMinY { get; set; }

		/// <summary>
		/// Lowest Z of the bounding box.
		/// </summary>
		[ReadOnly(true)]
		[Category("Bounds")]
		public float AABBMinZ { get; set; }

		/// <summary>
		/// Highest X of the bounding box.
		/// </summary>
		[ReadOnly(true)]
		[Category("Bounds")]
		public float AABBMaxX { get; set; }

		/// <summary>
		/// Highest Y of the bounding box.
		/// </summary>
		[ReadOnly(true)]
		[Category("Bounds")]
		public float AABBMaxY { get; set; }

		/// <summary>
		/// Highest Z of the bounding box.
		/// </summary>
		[ReadOnly(true)]
		[Category("Bounds")]
		public float AABBMaxZ { get; set; }

		/// <summary>
		/// Volume of the solid; NFS Underground solids have none.
		/// </summary>
		[ReadOnly(true)]
		[Category("Bounds")]
		public float Volume { get; set; }

		/// <summary>
		/// Density of the solid; NFS Underground solids have none.
		/// </summary>
		[ReadOnly(true)]
		[Category("Bounds")]
		public float Density { get; set; }

		/// <summary>
		/// Textures the solid uses, by name where known.
		/// </summary>
		[ReadOnly(true)]
		[Category("Tables")]
		public ValueList Textures { get; set; } = NoNames;

		/// <summary>
		/// Light materials the solid uses, by name where known.
		/// </summary>
		[ReadOnly(true)]
		[Category("Tables")]
		public ValueList LightMaterials { get; set; } = NoNames;

		internal static ValueList NoNames => ValueList.ReadOnly(Array.Empty<string>());

		/// <summary>
		/// Creates a plain copy of the objects that contains same values.
		/// </summary>
		/// <returns>Exact plain copy of the object.</returns>
		public override SubPart PlainCopy()
		{
			var result = new SolidInfo();
			result.CloneValuesFrom(this);
			return result;
		}

		/// <summary>
		/// Clones values of another <see cref="SubPart"/>.
		/// </summary>
		/// <param name="other"><see cref="SubPart"/> to clone.</param>
		public override void CloneValuesFrom(SubPart other)
		{
			if (other is SolidInfo info)
			{
				this.Name = info.Name;
				this.NameHash = info.NameHash;
				this.Version = info.Version;
				this.Flags = info.Flags;
				this.NumPolys = info.NumPolys;
				this.NumVerts = info.NumVerts;
				this.NumBones = info.NumBones;
				this.NumPositionMarkers = info.NumPositionMarkers;
				this.AABBMinX = info.AABBMinX;
				this.AABBMinY = info.AABBMinY;
				this.AABBMinZ = info.AABBMinZ;
				this.AABBMaxX = info.AABBMaxX;
				this.AABBMaxY = info.AABBMaxY;
				this.AABBMaxZ = info.AABBMaxZ;
				this.Volume = info.Volume;
				this.Density = info.Density;
				this.Textures = info.Textures;
				this.LightMaterials = info.LightMaterials;
			}
		}

		/// <summary>
		/// Returns the solid's name, or its hash when it has none.
		/// </summary>
		public override string ToString() => string.IsNullOrEmpty(this.Name) ? $"0x{this.NameHash:X8}" : this.Name;
	}
}
