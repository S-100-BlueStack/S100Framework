using NetTopologySuite.Algorithm;
using NetTopologySuite.Geometries;
using NetTopologySuite.IO;
using NetTopologySuite.Noding;
using NetTopologySuite.Operation.Valid;

namespace ArcGIS.Core.Geometry
{
    public static class PolylineExtensions
    {
        /// <summary>
        /// Converts the XY vertices of an empty or single-part, straight-segment polyline using WKT.
        /// </summary>
        public static LineString ToNetTopologySuite(this Polyline polyline) {
            ArgumentNullException.ThrowIfNull(polyline);

            if (!polyline.IsEmpty && polyline.PartCount != 1) {
                throw new ArgumentException(
                    "A multipart polyline requires a MultiLineString.",
                    nameof(polyline));
            }

            if (polyline.HasCurves) {
                throw new ArgumentException(
                    "Densify curved segments before converting to a LineString.",
                    nameof(polyline));
            }

            const WktExportFlags flags = WktExportFlags.WktExportLineString
                | WktExportFlags.WktExportStripZs
                | WktExportFlags.WktExportStripMs;

            // ArcGIS WKT export requires a non-empty geometry.
            var wkt = polyline.IsEmpty
                ? "LINESTRING EMPTY"
                : GeometryEngine.Instance.ExportToWKT(flags, polyline);

            var reader = new WKTReader { IsOldNtsCoordinateSyntaxAllowed = false };
            if (reader.Read(wkt) is not LineString lineString)
                throw new InvalidOperationException("The exported WKT did not contain a LineString.");

            // Geometry WKT does not carry the source spatial reference.
            lineString.SRID = polyline.SpatialReference?.Wkid ?? 0;
            return lineString;
        }

        /// <summary>
        /// Copies the XY vertices into an ArcGIS Pro polyline in the supplied spatial reference.
        /// </summary>
        public static Polyline ToEsriGeometry(this LineString lineString, SpatialReference? spatialReference) {
            ArgumentNullException.ThrowIfNull(lineString);

            if (lineString.IsEmpty)
                return new PolylineBuilderEx(spatialReference).ToGeometry();

            var coordinates = new Coordinate2D[lineString.NumPoints];

            for (int i = 0; i < coordinates.Length; i++) {
                var point = lineString.GetCoordinateN(i);
                coordinates[i] = new Coordinate2D(point.X, point.Y);
            }

            return PolylineBuilderEx.CreatePolyline(coordinates, spatialReference);
        }

        public static List<LineString> SplitAtIntersections(IReadOnlyList<LineString> lines) {
            ArgumentNullException.ThrowIfNull(lines);

            var pieces = new List<LineString>();
            foreach (LineString line in lines)
                pieces.AddRange(SplitAtSelfIntersections(line));

            return pieces;
        }

        public static List<LineString> SplitAtSelfIntersections(this LineString line) {
            ArgumentNullException.ThrowIfNull(line);

            if (line.IsEmpty)
                return [];

            if (!line.IsValid)
                throw new ArgumentException("Expected a valid LineString with at least two distinct XY points.", nameof(line));

            if (line.IsSimple)
                return [line];

            // Node one input at a time to preserve its traversal, including retraced edges.
            var noder = new MCIndexNoder(new IntersectionAdder(new RobustLineIntersector()));
            Coordinate[] coordinates = CoordinateArrays.RemoveRepeatedPoints(line.Coordinates);
            var segment = new NodedSegmentString(coordinates, line);
            noder.ComputeNodes(new ISegmentString[] { segment });

            var pieces = new List<LineString>();
            foreach (ISegmentString part in noder.GetNodedSubstrings()) {
                LineString piece = line.Factory.CreateLineString(part.Coordinates);
                if (!piece.IsValid || !piece.IsSimple)
                    throw new InvalidOperationException("Self-noding produced an invalid or non-simple LineString.");

                pieces.Add(piece);
            }

            return pieces;
        }
    }


    public static class PolygonExtensions
    {
        public sealed record IntersectionHit(int FirstRing, int FirstSegment, int SecondRing, int SecondSegment, Geometry Location);

        public static IReadOnlyList<IntersectionHit> FindSelfIntersections(this Polygon polygon) {
            ArgumentNullException.ThrowIfNull(polygon);

            var edges = new List<(int Ring, int Index, int RingSize, Polyline Line)>();
            var rings = polygon.Parts;

            for (int ringIndex = 0; ringIndex < polygon.PartCount; ringIndex++) {
                var ring = rings[ringIndex];

                for (int segmentIndex = 0; segmentIndex < ring.Count; segmentIndex++) {
                    var segment = ring[segmentIndex];
                    if (segment is not LineSegment)
                        throw new NotSupportedException("Only straight polygon edges are supported.");

                    var line = PolylineBuilderEx.CreatePolyline(segment, polygon.SpatialReference);
                    edges.Add((ringIndex, segmentIndex, ring.Count, line));
                }
            }

            var engine = GeometryEngine.Instance;
            var hits = new List<IntersectionHit>();

            for (int i = 0; i < edges.Count; i++) {
                var first = edges[i];

                for (int j = i + 1; j < edges.Count; j++) {
                    var second = edges[j];
                    int indexGap = second.Index - first.Index;
                    bool adjacent = first.Ring == second.Ring &&
                        (indexGap == 1 || indexGap == first.RingSize - 1);

                    // Check overlaps first so adjacent edges that double back are reported.
                    var location = engine.Intersection(first.Line, second.Line, GeometryDimensionType.EsriGeometry1Dimension);

                    // Adjacent straight edges normally meet at their shared vertex.
                    if (location.IsEmpty && !adjacent)
                        location = engine.Intersection(first.Line, second.Line, GeometryDimensionType.EsriGeometry0Dimension);

                    if (!location.IsEmpty)
                        hits.Add(new IntersectionHit(first.Ring, first.Index, second.Ring, second.Index, location));
                }
            }

            return hits;
        }


        public sealed record ValidationResult(
            TopologyValidationErrors? ErrorType,
            string? ErrorMessage,
            MapPoint? ErrorLocation,
            IReadOnlyList<MapPoint> BoundaryIntersectionLocations)
        {
            public bool IsValid => this.ErrorType is null;

            public bool ReportsSelfIntersection =>
                this.ErrorType is TopologyValidationErrors.SelfIntersection
                    or TopologyValidationErrors.RingSelfIntersection;
        }

        public static ValidationResult ValidateWithNts(this Polygon polygon, bool findBoundaryIntersections = false) {
            ArgumentNullException.ThrowIfNull(polygon);

            if (polygon.IsEmpty)
                return new ValidationResult(null, null, null, Array.Empty<MapPoint>());

            if (polygon.HasCurves)
                throw new NotSupportedException("Polygon validation requires straight segments.");

            const WkbExportFlags flags = WkbExportFlags.WkbExportStripZs | WkbExportFlags.WkbExportStripMs;

            // Export without requiring simplicity so NTS can inspect the invalid polygon.
            byte[] wkb = GeometryEngine.Instance.ExportToWKB(flags, polygon);
            var ntsPolygon = new WKBReader().Read(wkb);
            var error = new IsValidOp(ntsPolygon).ValidationError;

            if (error is null)
                return new ValidationResult(null, null, null, Array.Empty<MapPoint>());

            var spatialReference = polygon.SpatialReference;
            var coordinate = error.Coordinate;
            MapPoint? errorLocation = coordinate is not null &&
                double.IsFinite(coordinate.X) && double.IsFinite(coordinate.Y)
                    ? MapPointBuilderEx.CreateMapPoint(coordinate.X, coordinate.Y, spatialReference)
                    : null;

            var boundaryLocations = new List<MapPoint>();

            if (findBoundaryIntersections && error.ErrorType != TopologyValidationErrors.InvalidCoordinate) {
                // Check the boundary as linework to find contacts between rings as well.
                var boundaryCheck = new IsSimpleOp(ntsPolygon.Boundary) { FindAllLocations = true };

                if (!boundaryCheck.IsSimple()) {
                    var seen = new HashSet<(double X, double Y)>();

                    foreach (var point in boundaryCheck.NonSimpleLocations) {
                        if (seen.Add((point.X, point.Y)))
                            boundaryLocations.Add(MapPointBuilderEx.CreateMapPoint(point.X, point.Y, spatialReference));
                    }
                }
            }

            return new ValidationResult(error.ErrorType, error.Message, errorLocation, boundaryLocations);
        }

        public static NetTopologySuite.Geometries.Polygon ToNetTopologySuite(this Polygon polygon) {
            ArgumentNullException.ThrowIfNull(polygon);

            if (polygon.HasCurves) {
                throw new NotSupportedException(
                    "ArcGIS polygons with curved segments cannot be converted through WKT.");
            }

            // ArcGIS WKT export requires a non-empty geometry.
            string wkt = polygon.IsEmpty
                ? "POLYGON EMPTY"
                : GeometryEngine.Instance.ExportToWKT(WktExportFlags.WktExportDefaults, polygon);

            var geometry = new WKTReader().Read(wkt);
            var result = geometry switch {
                NetTopologySuite.Geometries.Polygon singlePolygon => singlePolygon,
                NetTopologySuite.Geometries.MultiPolygon multiPolygon when multiPolygon.NumGeometries == 1 =>
                    (NetTopologySuite.Geometries.Polygon)multiPolygon.GetGeometryN(0),
                NetTopologySuite.Geometries.MultiPolygon => throw new ArgumentException(
                    "The polygon has multiple exterior rings and requires an NTS MultiPolygon.", nameof(polygon)),
                _ => throw new InvalidOperationException($"Unexpected WKT geometry type: {geometry.GeometryType}.")
            };

            // ArcGIS supplies the spatial reference outside the geometry WKT.
            result.SRID = polygon.SpatialReference?.Wkid ?? 0;
            return result;
        }

        public static Polygon ToEsriPolygon(this NetTopologySuite.Geometries.Polygon polygon, SpatialReference spatialReference) {
            ArgumentNullException.ThrowIfNull(polygon);
            ArgumentNullException.ThrowIfNull(spatialReference);

            // The default WKT writer is XY only; include Z and M when present.
            var writer = new WKTWriter(4) {
                OutputOrdinates = NetTopologySuite.Geometries.Ordinates.XYZM
            };

            string wkt = writer.Write(polygon);
            var geometry = GeometryEngine.Instance.ImportFromWKT(
                WktImportFlags.WktImportDefaults,
                wkt,
                spatialReference);

            return geometry is Polygon esriPolygon
                ? esriPolygon
                : throw new InvalidOperationException($"Unexpected WKT geometry type: {geometry.GeometryType}.");
        }
    }

    public static class GeometryExtensions
    {
        public static NetTopologySuite.Geometries.Geometry ToNetTopologySuite(this Geometry geometry) {
            ArgumentNullException.ThrowIfNull(geometry);

            string emptyWkt = geometry switch {
                MapPoint => "POINT EMPTY",
                Multipoint => "MULTIPOINT EMPTY",
                Polyline => "LINESTRING EMPTY",
                Polygon => "POLYGON EMPTY",
                _ => throw new NotSupportedException(
                    $"Conversion of ArcGIS geometry type '{geometry.GetType().Name}' is not supported.")
            };

            if (geometry is Multipart multipart && multipart.HasCurves) {
                throw new NotSupportedException(
                    "ArcGIS geometries with curved segments cannot be converted through WKT.");
            }

            // ArcGIS WKT export requires a non-empty geometry.
            string wkt = geometry.IsEmpty
                ? emptyWkt
                : GeometryEngine.Instance.ExportToWKT(WktExportFlags.WktExportDefaults, geometry);

            NetTopologySuite.Geometries.Geometry result = new WKTReader().Read(wkt);

            // ArcGIS supplies the spatial reference outside the geometry WKT.
            result.SRID = geometry.SpatialReference?.Wkid ?? 0;
            return result;
        }
    }
}

namespace ArcGIS.Core.Data
{
    public static class DataExtensions
    {
        public static string UID(this Feature feature) => $"{feature.GetGlobalID():B}";

        public static string UID(this Row row) => $"{row.GetGlobalID():B}";

        public static Geodatabase? GetGeodatabase(this FeatureClass featureClass) => featureClass.GetDatastore() as Geodatabase;
    }
}