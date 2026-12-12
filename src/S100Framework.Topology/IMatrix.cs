using NetTopologySuite.Geometries;
using NetTopologySuite.Precision;
using System.Text;

namespace S100FC.Topology
{
    public interface ITopologyBuilder
    {
        ITopologyBuilder AddTopologyFeatures(IList<S100FC.Topology.Point> points);

        ITopologyBuilder AddTopologyFeatures(IList<S100FC.Topology.Polygon> surfaces, IList<S100FC.Topology.Polyline> curves);

        ITopologyBuilder AddSingletonFeatures(IList<S100FC.Topology.Polyline> curves);

        GeometryPrecisionReducer Reducer { get; }

        IMatrix BuildTopology();
    }

    public interface IMatrix
    {
        IEnumerable<PointFeature> Points { get; }

        IEnumerable<CurveFeature> Curves { get; }

        IEnumerable<CompositeCurveFeature> CompositeCurves { get; }

        IEnumerable<SurfaceFeature> Surfaces { get; }

        IDictionary<string, string[]> MappingFOID { get; }

        ICollection<string> Collapse { get; }

        bool IsCollapsed(string uid) => Collapse.Contains(uid);

        string[] NetworkTopology { get; }


        const string DE9IM_Contains = "T*****FF*";

        const string DE9IM_Crosses = "T*T***T**";

        const string DE9IM_Equals = "T*F**FFF*";
    }
}

namespace S100FC.Topology
{
    public class FeatureRef
    {
        public UInt64 Id { get; init; }
        public bool Reverse { get; init; } = false;
    }

    public abstract class FeatureType
    {
        private static UInt64 counter = 1;

        public UInt64 Id { get; init; } = Interlocked.Increment(ref FeatureType.counter);
    }

    public class PointFeature : FeatureType
    {
        public PointFeature(NetTopologySuite.Geometries.Point point, UInt64 hash) {
            this.Point = point;
            base.Id = hash;
        }

        public PointFeature(NetTopologySuite.Geometries.Point point) : this(point, System.IO.Hashing.XxHash64.HashToUInt64(point.ToBinary())) {
        }

        public NetTopologySuite.Geometries.Point Point { get; set; }

        public override int GetHashCode() {
            return (int)System.IO.Hashing.XxHash64.HashToUInt64(this.Point.ToBinary());
        }
    }

    public class CurveFeature : FeatureType
    {
        public CurveFeature(LineString lineString, UInt64 hash) {
            this.LineString = lineString;
            this.LineStringReverse = lineString.Factory.CreateLineString([.. lineString.Coordinates.Reverse()]);

            this.LineStringText = lineString.ToString();
            this.LineStringReverseText = this.LineStringReverse.ToString();
            base.Id = hash;

            //if (base.Id == 14887968679845058476 || base.Id == 1293010403767941132) System.Diagnostics.Debugger.Break();
            //if (base.Id == 5507670652314516459) System.Diagnostics.Debugger.Break();

        }

        public CurveFeature(LineString lineString) : this(lineString, System.IO.Hashing.XxHash64.HashToUInt64(lineString.ToBinary())) {
        }

        public LineString LineString { get; set; }

        public LineString LineStringReverse { get; set; }

        public string LineStringText { get; init; }
        public string LineStringReverseText { get; init; }

        public bool Equals(CurveFeature lineString) {
            if (lineString.LineStringText.Equals(this.LineStringText))
                return true;
            return false;
        }

        public bool Equals(LineString lineString) {
            if (lineString.ToString().Equals(this.LineStringText))
                return true;
            return false;
        }

        public override bool Equals(object? obj) {
            if (obj is CurveFeature curve)
                return (this.Equals(curve));
            if (obj is LineString lineString)
                return (this.Equals(lineString));
            return base.Equals(obj);
        }

        public override int GetHashCode() {
            return (int)System.IO.Hashing.XxHash64.HashToUInt64(this.LineString.ToBinary());
        }
    }

    public class CompositeCurveFeature : FeatureType
    {
        public CompositeCurveFeature(FeatureRef[] curves, ulong? id = null) {
            this.Curves = curves;

            base.Id = id.HasValue ? id.Value : System.IO.Hashing.XxHash64.HashToUInt64(Encoding.UTF8.GetBytes(string.Join(',', curves.Select(e => e.Reverse ? $"RC{e.Id}" : $"C{e.Id}"))));

            //base.Id = System.IO.Hashing.XxHash64.HashToUInt64(Encoding.UTF8.GetBytes(string.Join(',', curves.Select(e => e.Reverse ? $"RC{e.Id}" : $"C{e.Id}"))));

            this.Reverse = System.IO.Hashing.XxHash64.HashToUInt64(Encoding.UTF8.GetBytes(string.Join(',', curves.Reverse().Select(e => !e.Reverse ? $"RC{e.Id}" : $"C{e.Id}"))));

            //if (base.Id == "14887968679845058476" || base.Id == "1293010403767941132") System.Diagnostics.Debugger.Break();
        }

        public UInt64 Reverse { get; init; }

        public FeatureRef[] Curves { get; init; } = [];
    }

    public class SurfaceFeature : FeatureType
    {
        public required FeatureRef Exterior { get; init; }

        public FeatureRef[]? Interior { get; set; } = default;

        public string? Ref { get; init; } = default;

        public LineString? LineString { get; set; } = default;

        public ICollection<UInt64>? Masks1 { get; set; } = default;
        public ICollection<UInt64>? Masks2 { get; set; } = default;
    }

    public record Point(long ObjectId, string Name, string Code, NetTopologySuite.Geometries.Point Coordinate);

    public record Polyline(long ObjectId, string Name, string Code, NetTopologySuite.Geometries.LineString LineString, string UID);

    public record Polygon(long ObjectId, string Name, string Code, NetTopologySuite.Geometries.LineString ExteriorRing, NetTopologySuite.Geometries.LineString[] InteriorRings) : Polyline(ObjectId, Name, Code, ExteriorRing, Name);

    public class CompositeCurveContainer
    {
        private readonly Dictionary<UInt64, CompositeCurveFeature> _feature = [];
        private readonly Dictionary<string, (UInt64 Id, bool Reverse)> _keys = [];

        public ICollection<CompositeCurveFeature> CompositeCurveFeatures => this._feature.Values;

        public (UInt64 Id, bool Reverse) AddOrGet(IList<FeatureRef> sortedList) {
            var keyStraight = string.Join(',', sortedList.Select(e => e.Reverse ? $"RC{e.Id}" : $"C{e.Id}"));
            var keyReverse = string.Join(',', sortedList.Reverse().Select(e => !e.Reverse ? $"RC{e.Id}" : $"C{e.Id}"));

            var compositeCurve = new CompositeCurveFeature([.. sortedList]) {
            };

            lock (this) {
                if (this._keys.ContainsKey(keyStraight)) {
                    var value = this._keys[keyStraight];
                    return (value.Id, value.Reverse);
                }
                this._feature.Add(compositeCurve.Id, compositeCurve);
                this._keys.Add(keyStraight, (compositeCurve.Id, false));
                this._keys.Add(keyReverse, (compositeCurve.Id, true));

                return (compositeCurve.Id, false);
            }
        }
    }


    public static class GuidExtensions
    {
        //public static string ToNumericString(this Guid guid) {
        //    return $"{System.IO.Hashing.XxHash32.HashToUInt32(guid.ToByteArray())}";
        //}

        /// <summary>
        /// Returns a deterministic 64-bit hash of the GUID.
        /// Different GUIDs can produce the same result.
        /// </summary>
        public static UInt64 ToStableUInt64(this Guid guid) {
            return System.IO.Hashing.XxHash32.HashToUInt32(guid.ToByteArray());

            //Span<byte> guidBytes = stackalloc byte[16];
            //Span<byte> hashBytes = stackalloc byte[SHA256.HashSizeInBytes];

            //// Use a fixed byte order so the mapping is portable.
            //if (!guid.TryWriteBytes(guidBytes, bigEndian: true, out _)) {
            //    throw new InvalidOperationException(
            //        "The GUID could not be written to the buffer.");
            //}

            //SHA256.HashData(guidBytes, hashBytes);

            //// Keep this selection and byte order unchanged for persisted values.
            //return BinaryPrimitives.ReadInt64BigEndian(hashBytes[..8]);
        }
    }
}



