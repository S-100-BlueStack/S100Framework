//#define SKIN_OF_THE_EARTH_ONLY

using ArcGIS.Core.Data;
using ArcGIS.Core.Internal.CIM;
using Microsoft.Extensions.Logging;
using NetTopologySuite.Geometries;
using NetTopologySuite.IO;
using NetTopologySuite.Noding;
using NetTopologySuite.Noding.Snapround;
using NetTopologySuite.Operation.Buffer.Validate;
using NetTopologySuite.Operation.Linemerge;
using NetTopologySuite.Operation.Valid;
using NetTopologySuite.Simplify;
using S100FC.S101.FeatureTypes;
using S100FC.Topology;
using SpatialProcessing;
using System.Data;
using System.Globalization;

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
    }
}

namespace ArcGIS.Core.Geometry
{
    public static class GeometryExtensions
    {
        public static Geometry BuildGeometry(string type, string[][] coordinates, int wkid = 4326) {
            var spatialReference = SpatialReferenceBuilder.CreateSpatialReference(wkid);

            switch (type) {
                case "pointproperty": {
                        var coords = coordinates[0];
                        var point = coords.Length switch {
                            2 => MapPointBuilderEx.CreateMapPoint(
                                    double.Parse(coords[1], CultureInfo.InvariantCulture),
                                    double.Parse(coords[0], CultureInfo.InvariantCulture),
                                    spatialReference),
                            3 => MapPointBuilderEx.CreateMapPoint(
                                    double.Parse(coords[1], CultureInfo.InvariantCulture),
                                    double.Parse(coords[0], CultureInfo.InvariantCulture),
                                    double.Parse(coords[2], CultureInfo.InvariantCulture),
                                    spatialReference),
                            _ => throw new InvalidOperationException(),
                        };
                        return point;
                    }
                case "curveproperty": {
                        var coords = coordinates[0];

                        return CreateLinearRing(coords, spatialReference);
                    }
                case "surfaceproperty": {
                        // Populate exterior ring
                        var exteriorCoords = coordinates[0];
                        var exterior = CreateLinearRing(exteriorCoords, spatialReference);

                        var polygonBuilder = new PolygonBuilderEx(exterior);

                        // Populate interior rings. Skip the first (exterior)
                        foreach (var interiorRing in coordinates.Skip(1)) {
                            var interior = CreateLinearRing(interiorRing, spatialReference);
                            polygonBuilder.AddPart(interior.Parts.First());
                        }

                        return polygonBuilder.ToGeometry();
                    }
                default:
                    throw new InvalidOperationException($"Invalid geometry type detected: {type}");
            }
        }


        static readonly SpatialReference spatialReference = SpatialReferenceBuilder.CreateSpatialReference(4326);

        const double gridSizeMeters = 0.08;
        const double scale = 111320.0 / gridSizeMeters; // ≈ 1,391,500

        //static readonly PrecisionModel precisionModel = new PrecisionModel(100000);
        //static readonly PrecisionModel precisionModel = new PrecisionModel(scale);

        //static readonly PrecisionModel precisionModel = new PrecisionModel(1000000);

        //static readonly PrecisionModel precisionModel = new PrecisionModel(2000000);
        static readonly PrecisionModel precisionModel = new PrecisionModel(10000000);    //ENC

        //static readonly PrecisionModel precisionModel = new PrecisionModel(PrecisionModels.Floating);
        static readonly GeometryFactory factory = new GeometryFactory(precisionModel, srid: 4326); // Or PrecisionModels.Floating        

        //static readonly PrecisionModel precisionModel = new PrecisionModel(100000000);

        //private const string surfaceGROUP1 = "'DEPTHAREA','DREDGEDAREA','LANDAREA','UNSURVEYEDAREA','SHORELINECONSTRUCTION','DATACOVERAGE','VERTICALDATUMOFDATA','QUALITYOFBATHYMETRICDATA','SOUNDINGDATUM','NAVIGATIONALSYSTEMOFMARKS'";
        private const string surfaceTopologyFeatures = "'DEPTHAREA','DREDGEDAREA','LANDAREA','UNSURVEYEDAREA','SHORELINECONSTRUCTION'";
        private const string curveTopologyFeatures = "'COASTLINE','DEPTHCONTOUR','SHORELINECONSTRUCTION'";

        private static (string tableName, SpatialRelationship SpatialRelationship, string SpatialRelationshipDescription)[] spatialRelationships = [
                ("surface", SpatialRelationship.Relation,"T********"),
                //("surface", SpatialRelationship.Relation,"TF*FT*FF*"),
                //("surface", SpatialRelationship.Relation,"T*F**F***"),
                ("surface", SpatialRelationship.Relation,Matrix.DE9IM_Contains),
                ("surface", SpatialRelationship.Relation,Matrix.DE9IM_Crosses),

                ("curve", SpatialRelationship.Relation,Matrix.DE9IM_Contains),
                ("curve", SpatialRelationship.Relation,Matrix.DE9IM_Crosses),

                ("point", SpatialRelationship.Relation,Matrix.DE9IM_Contains),

                ("pointset", SpatialRelationship.Relation,Matrix.DE9IM_Contains),
                ("pointset", SpatialRelationship.Relation,Matrix.DE9IM_Crosses),
            ];

        public delegate IEnumerable<(long objectid, string UID, string code, Geometry shape)> FeatureQuery(string tablename, string whereClause);

        public static IEnumerable<(DataCoverage dataCoverage, SpatialQueryFilter Filter)> S101_QueryDataCoverage(this Geodatabase geodatabase, Polygon product, long compilationscale) {
            var syntax = geodatabase.GetSQLSyntax();
            var definitionFeatures = geodatabase.GetDefinitions<FeatureClassDefinition>();

            using var surface = geodatabase.OpenDataset<FeatureClass>(definitionFeatures.Single(e => syntax.ParseTableName(e.GetName()).Item3.Equals("surface")).GetName());

            var whereClause = "upper(ps) = 'S-101'";

            using var datacoverageSearch = surface.Search(new SpatialQueryFilter {
                WhereClause = $"upper(ps) = 'S-101' AND code = 'DataCoverage' AND compilationscale = {compilationscale}",
                FilterGeometry = product,
                SpatialRelationship = SpatialRelationship.Contains,
                //SpatialRelationship = SpatialRelationship.Relation,
                //SpatialRelationshipDescription = "T*****FF*"
            }, true);

            while (datacoverageSearch.MoveNext()) {
                var f = (ArcGIS.Core.Data.Feature)datacoverageSearch.Current;

                var dataCoverage = S100FC.AttributeFlattenExtensions.UnflattenFeatureType<S100FC.S101.FeatureTypes.DataCoverage>(Convert.ToString(f["attributebindings"])!);

                var spatialQueryFilter = new SpatialQueryFilter {
                    WhereClause = whereClause + $" AND compilationscale = {dataCoverage.optimumDisplayScale}",
                    FilterGeometry = f.GetShape().Clone(),
                    SpatialRelationship = SpatialRelationship.Relation,
                    SpatialRelationshipDescription = string.Empty,
                    SubFields = "OBJECTID,GLOBALID,CODE,SHAPE",
                };
                yield return (dataCoverage, spatialQueryFilter);

                ////yield return (dataCoverage, new SpatialQueryFilter {
                ////    WhereClause = whereClause + $" AND (compilationscale = {compilationscale} OR compilationscale = {dataCoverage.optimumDisplayScale})",
                ////    FilterGeometry = f.GetShape().Clone(),
                ////    SpatialRelationship = SpatialRelationship.Relation,
                ////    SpatialRelationshipDescription = "T*F**FFF*",
                ////    SubFields = "OBJECTID,GLOBALID,CODE,SHAPE",
                ////});
            }

            yield break;
        }

        public static (S100FC.Topology.IMatrix matrix, IDictionary<string, string> mapper, IDictionary<string, HashSet<long>> selection) BuildTopology(this Geodatabase geodatabase, SpatialQueryFilter[] spatialFilters, Action<int, ICollection<(LineString lineString, string message)>, bool>? interceptor = default, ILoggerFactory? loggerFactory = default) {
            S100FC.Topology.Matrix.Factory = S100FC.Topology.Reloaded.Factory = factory;

            var syntax = geodatabase.GetSQLSyntax();
            var definitions = geodatabase.GetDefinitions<FeatureClassDefinition>();

            var dictionarySelect = new Dictionary<string, HashSet<long>>();

            IEnumerable<(long objectid, string UID, string code, ArcGIS.Core.Geometry.Geometry shape)> FeatureQuery(string tablename, string whereclause) {
                using var featureClass = geodatabase.OpenDataset<FeatureClass>(definitions.Single(e => syntax.ParseTableName(e.GetName()).Item3.Equals(tablename)).GetName());

                if (!dictionarySelect.ContainsKey(tablename.ToLowerInvariant()))
                    dictionarySelect.Add(tablename.ToLowerInvariant(), new HashSet<long>());

                HashSet<long> hits = [];

                var clipGeometry = GeometryEngine.Instance.Union(spatialFilters.Select(e => e.FilterGeometry));

                //if (tablename.Contains("point")) System.Diagnostics.Debugger.Break();

                var clip = (ArcGIS.Core.Geometry.Geometry g) => {
                    //if (g is ArcGIS.Core.Geometry.Polyline polyline) return polyline;

                    if (GeometryEngine.Instance.Disjoint(g, clipGeometry)) return g;

                    //if (GeometryEngine.Instance.Within(g, clipGeometry)) return g;

                    //var intersection = GeometryEngine.Instance.Intersection(g, clipGeometry);

                    var intersection = ArcGisPolygonClipper.Clip(g, clipGeometry);

                    //var jsonG = g.ToJson();
                    //var jsonclipGeometry = clipGeometry.ToJson();
                    //var jsondifference = intersection.ToJson();

                    if(g is MapPoint) {
                        if (intersection is ArcGIS.Core.Geometry.MapPoint mappoint)
                            return mappoint;
                    }
                    else if(g is Polyline) {
                        if(intersection is ArcGIS.Core.Geometry.Polyline polyline)
                            return polyline;
                        if (intersection is ArcGIS.Core.Geometry.Multipart)
                            System.Diagnostics.Debugger.Break();
                    }else if(g is ArcGIS.Core.Geometry.Polygon) {
                        if (intersection is ArcGIS.Core.Geometry.Polygon polygon) {
                            if (polygon.ExteriorRingCount > 1) {
                                ArcGIS.Core.Geometry.Polygon[] polygons = [];
                                ReadOnlySegmentCollection[] segments = [polygon.Parts[0]];
                                for (int i = 1; i < polygon.PartCount; i++) {
                                    var p = PolygonBuilderEx.CreatePolygon(polygon.Parts[i]);
                                    if (p.Area < 0)
                                        segments = [.. segments, polygon.Parts[i]];
                                    else {
                                        var _ = PolygonBuilderEx.CreatePolygon(segments);
                                        polygons = [.. polygons, _];
                                        segments = [polygon.Parts[i]];
                                    }
                                }
                                if (segments.Any()) {
                                    var _ = PolygonBuilderEx.CreatePolygon(segments);
                                    polygons = [.. polygons, _];
                                }
                                return g = PolygonBuilderEx.CreatePolygon(polygons);
                            }
                            else {
                                return polygon;
                            }
                        }

                    }                    

                    //System.Diagnostics.Debugger.Break();

                    return g switch {
                        ArcGIS.Core.Geometry.MapPoint => new MapPointBuilderEx().ToGeometry(),
                        ArcGIS.Core.Geometry.Polyline => new PolylineBuilderEx().ToGeometry(),
                        ArcGIS.Core.Geometry.Polygon => new PolygonBuilderEx().ToGeometry(),
                        _ => throw new NotImplementedException(),
                    };
                };

                foreach (var f in spatialFilters) {

                    var backupClause = (string)f.WhereClause.Clone();
                    var backupGeometry = f.FilterGeometry.Clone();

                    f.WhereClause = $"({f.WhereClause}) AND ({whereclause})";
                    f.FilterGeometry = f.FilterGeometry;

                    if (string.IsNullOrEmpty(f.SpatialRelationshipDescription)) {
                        foreach (var spatialRelationship in spatialRelationships.Where(e => e.tableName.Equals(tablename, StringComparison.InvariantCultureIgnoreCase))) {
                            //f.SpatialRelationshipDescription = de9im;
                            //f.SpatialRelationship = SpatialRelationship.Intersects;
                            //f.SpatialRelationshipDescription = string.Empty;
                            f.SpatialRelationship = spatialRelationship.SpatialRelationship;
                            f.SpatialRelationshipDescription = spatialRelationship.SpatialRelationshipDescription;

                            var lookup = hits.ToLookup(e => e);

                            using var cursor = featureClass.Search(f, true);
                            while (cursor.MoveNext()) {
                                var _ = (ArcGIS.Core.Data.Feature)cursor.Current;
                                var objectid = _.GetObjectID();
                                var code = Convert.ToString(_["code"])!;

                                //if ("DataCoverage".Equals(code, StringComparison.InvariantCultureIgnoreCase)) System.Diagnostics.Debugger.Break();
                                //if ("Coastline".Equals(code, StringComparison.InvariantCultureIgnoreCase)) System.Diagnostics.Debugger.Break();
                                if (lookup.Contains(objectid)) continue;

                                var shape = _.GetShape();
                                //if (code.Equals("DepthArea") && objectid == 360) {
                                //    using var fc = geodatabase.OpenDataset<FeatureClass>("main.surface");
                                //    using var buffer = fc.CreateRowBuffer();
                                //    buffer["ps"] = "TEST";
                                //    buffer["shape"] = clipGeometry;
                                //    fc.CreateRow(buffer);
                                //    System.Diagnostics.Debugger.Break();
                                //}

                                shape = clip(shape);
                                if (shape.IsEmpty) continue;

                                //if (code.Equals("DepthArea") && objectid == 360) {
                                //    using var fc = geodatabase.OpenDataset<FeatureClass>("main.surface");
                                //    using var buffer = fc.CreateRowBuffer();
                                //    buffer["ps"] = "TEST";
                                //    buffer["shape"] = shape.Clone();
                                //    fc.CreateRow(buffer);
                                //    System.Diagnostics.Debugger.Break();
                                //}

                                hits.Add(objectid);
                                yield return (objectid, _.UID(), code, shape);
                            }
                            f.SpatialRelationshipDescription = string.Empty;
                        }
                    }
                    else {
                        var lookup = hits.ToLookup(e => e);

                        using var cursor = featureClass.Search(f, true);
                        while (cursor.MoveNext()) {
                            var _ = (ArcGIS.Core.Data.Feature)cursor.Current;
                            var objectid = _.GetObjectID();
                            var code = Convert.ToString(_["code"])!;

                            //if ("DataCoverage".Equals(code, StringComparison.InvariantCultureIgnoreCase)) System.Diagnostics.Debugger.Break();
                            if (lookup.Contains(objectid)) continue;

                            var shape = _.GetShape();
                            shape = clip(shape);
                            if (shape.IsEmpty) continue;

                            hits.Add(objectid);
                            yield return (objectid, _.UID(), code, shape);
                        }
                    }
                    f.FilterGeometry = backupGeometry;
                    f.WhereClause = backupClause;
                }
                //if (tablename.StartsWith("point")) System.Diagnostics.Debugger.Break();
                dictionarySelect[tablename.ToLowerInvariant()] = [.. dictionarySelect[tablename.ToLowerInvariant()], .. hits];

                yield break;
            }

            var result = geodatabase.BuildTopology(FeatureQuery, interceptor, loggerFactory);


            //foreach (var feature in FeatureQuery("point", "1=1")) {
            //    var p = (ArcGIS.Core.Geometry.MapPoint)feature.shape;
            //}

            foreach (var feature in FeatureQuery("pointset", "1=1")) {
            }

            return (result.matrix, result.mapper, dictionarySelect);
        }

        public static (S100FC.Topology.IMatrix matrix, IDictionary<string, string> mapper) BuildTopology(this Geodatabase geodatabase, FeatureQuery features, Action<int, ICollection<(LineString lineString, string message)>, bool>? interceptor = default, ILoggerFactory? loggerFactory = default) {
            S100FC.Topology.Matrix.Factory = S100FC.Topology.Reloaded.Factory = factory;

            var syntax = geodatabase.GetSQLSyntax();
            var definitions = geodatabase.GetDefinitions<FeatureClassDefinition>();

            var logger = loggerFactory?.CreateLogger<Reloaded>();

            var matrix = S100FC.Topology.Reloaded.CreateMatrix(interceptor, logger);

            S100FC.Topology.ITopologyBuilder? builder = default;

            var mapper = new Dictionary<string, string>();

            //  Skin of the Earth
            {
                var polygons = new List<S100FC.Topology.Polygon>();

                //string[] de9im = [Matrix.DE9IM_Contains, Matrix.DE9IM_Crosses];
                //for (int j = 0; j < de9im.Length; j++) 
                {
                    var lookup = polygons.ToLookup(e => e.ObjectId, e => e);

                    foreach (var f in features.Invoke("surface", $"(upper(code) IN ({surfaceTopologyFeatures}))")) {
                        if (lookup.Contains(f.objectid)) continue;

                        var shape = (ArcGIS.Core.Geometry.Polygon)f.shape;

                        var name = f.UID;   // Convert.ToString(f["UID"]);
                        if (string.IsNullOrEmpty(name))
                            name = string.Empty;

                        //shape = (Polygon)clipGeometry(shape);
                        //if (shape.IsEmpty) continue;

                        var exteriorRing = shape.GetExteriorRing(0);
                        var coordinates = exteriorRing.Parts[0].Select(segment => new NetTopologySuite.Geometries.Coordinate(segment.StartPoint.X, segment.StartPoint.Y)).ToArray();

                        var ex = factory.CreateLinearRing([.. coordinates, coordinates[0]]);

                        //if (name.Equals("{E38CB6BA-A5E9-4249-9D43-2B24344DC0E4}", StringComparison.CurrentCultureIgnoreCase)) {
                        //    interceptor?.Invoke(6000, [(ex, name)], false);
                        //}

                        var reduced = matrix.Reducer.Reduce(ex);
                        if (!(reduced is LinearRing linear)) continue;

                        ex = (LinearRing)reduced;

                        if (shape.PartCount > 1) {
                            var interiorRings = new List<LinearRing>();

                            foreach (var interiorRing in shape.Parts.Skip(1)) {
                                coordinates = interiorRing.Select(segment => new NetTopologySuite.Geometries.Coordinate(segment.StartPoint.X, segment.StartPoint.Y)).ToArray();

                                var linestring = factory.CreateLinearRing([.. coordinates, coordinates[0]]);
                                linestring = (LinearRing)matrix.Reducer.Reduce(linestring);
                                linestring = (LinearRing)TopologyPreservingSimplifier.Simplify(linestring, 0.0);

                                if (!linestring.IsSelfIntersections())
                                    interiorRings.Add(linestring);
                                else {
                                    foreach (var l in SplitAtSelfIntersections(linestring)) {
                                        if (l.IsRing)
                                            interiorRings.Add(l.Factory.CreateLinearRing(l.Coordinates));
                                        else //if(l.Coordinates.Length>3)
                                            System.Diagnostics.Debugger.Break();
                                    }
                                }
                            }

                            polygons.Add(new S100FC.Topology.Polygon(f.objectid, name, f.code, ex, interiorRings.ToArray()));
                        }
                        else {
                            polygons.Add(new S100FC.Topology.Polygon(f.objectid, name, f.code, ex, []));
                        }
                    }
                }

                var curves = new List<S100FC.Topology.Polyline>();

                //for (int j = 0; j < de9im.Length; j++)
                {
                    var lookup = curves.ToLookup(e => e.ObjectId, e => e);

                    foreach (var f in features.Invoke("curve", $"(upper(code) IN ({curveTopologyFeatures}))")) {
                        if (lookup.Contains(f.objectid)) continue;

                        var shape = (Polyline)f.shape;

                        //shape = (Polyline)clipGeometry(shape);
                        //if (shape.IsEmpty) continue;

                        var name = f.UID;
                        if (string.IsNullOrEmpty(name))
                            name = string.Empty;

                        LineString[] parts = [];
                        foreach (var part in shape.Parts) {
                            var p = PolylineBuilderEx.CreatePolyline(part);

                            var coordinates = p.Points.Select(segment => new NetTopologySuite.Geometries.Coordinate(segment.X, segment.Y)).ToArray();

                            var linestring = factory.CreateLineString([.. coordinates]);
                            linestring = (LineString)matrix.Reducer.Reduce(linestring);
                            linestring = (LineString)TopologyPreservingSimplifier.Simplify(linestring, 0.0);

                            if (!linestring.IsSelfIntersections())
                                parts = [.. parts, linestring];
                            else {
                                foreach (var l in SplitAtSelfIntersections(linestring))
                                    parts = [.. parts, l];
                            }
                        }
                        if (parts.Length == 1) {
                            curves.Add(new S100FC.Topology.Polyline(f.objectid, name, f.code, parts[0], name));
                        }
                        else {
                            for (int i = 0; i < parts.Length; i++) {
                                curves.Add(new S100FC.Topology.Polyline(f.objectid, $"{name}:{i}", f.code, parts[i], name));
                                mapper.Add($"{name}:{i}", name);
                            }
                        }
                    }
                }

                builder = matrix.AddTopologyFeatures(polygons, curves);
            }

            //  Navigational features
            {
                var polygons = new List<S100FC.Topology.Polygon>();

                string[] de9im = [Matrix.DE9IM_Contains, Matrix.DE9IM_Crosses];
                for (int j = 0; j < de9im.Length; j++) {
                    var lookup = polygons.ToLookup(e => e.ObjectId, e => e);

                    foreach (var f in features.Invoke("surface", $"(upper(code) NOT IN ({surfaceTopologyFeatures}))")) {
                        if (lookup.Contains(f.objectid)) continue;

#if SKIN_OF_THE_EARTH_ONLY
                            if (!testFeatures.Contains(Convert.ToString(f["code"]))) continue;
#endif
                        var shape = (ArcGIS.Core.Geometry.Polygon)f.shape;

                        var name = f.UID;
                        if (string.IsNullOrEmpty(name))
                            name = string.Empty;

                        //shape = (Polygon)clipGeometry(shape);
                        //if (shape.IsEmpty) continue;

                        var exteriorRing = shape.GetExteriorRing(0);
                        var coordinates = exteriorRing.Parts[0].Select(segment => new NetTopologySuite.Geometries.Coordinate(segment.StartPoint.X, segment.StartPoint.Y)).ToArray();

                        var ex = factory.CreateLinearRing([.. coordinates, coordinates[0]]);

                        var reduced = matrix.Reducer.Reduce(ex);
                        if (!(reduced is LinearRing linear)) continue;

                        ex = (LinearRing)reduced;

                        if (shape.PartCount > 1) {
                            var interiorRings = new List<LineString>();

                            var index = 1;
                            foreach (var interiorRing in shape.Parts.Skip(1)) {
                                coordinates = CoordinateArrays.RemoveRepeatedPoints(interiorRing.Select(segment => new NetTopologySuite.Geometries.Coordinate(segment.StartPoint.X, segment.StartPoint.Y)).ToArray());

                                var linestring = factory.CreateLinearRing([.. coordinates, coordinates[0]]);
                                linestring = (LinearRing)matrix.Reducer.Reduce(linestring);
                                linestring = (LinearRing)TopologyPreservingSimplifier.Simplify(linestring, 0.0);

                                if (!linestring.IsSelfIntersections())
                                    interiorRings.Add(linestring);
                                else {
                                    foreach (var l in SplitAtSelfIntersections(linestring)) {
                                        if (l.IsRing)
                                            interiorRings.Add(l.Factory.CreateLinearRing(l.Coordinates));
                                        else if (l.Count <= 3) {
                                            ;
                                        }
                                        else {//if(l.Coordinates.Length>3)
                                            System.Diagnostics.Debugger.Break();
                                            interceptor?.Invoke(100, [.. SplitAtSelfIntersections(linestring).Select(e => (e, name))], true);
                                        }
                                    }
                                }

                                //if (linestring.IsSelfIntersections()) {
                                //        interceptor?.Invoke(100, [((linestring, $"{name}::i{index}"))]);

                                //    System.Diagnostics.Debugger.Break();
                                //    //linestring = factory.CreateLinearRing(CoordinateArrays.RemoveRepeatedPoints(linestring.Coordinates));
                                //    var split = SplitAtSelfIntersections(linestring);

                                //    interceptor?.Invoke(100, [.. split.Select(l => (l, $"{name}::i{index}"))]);
                                //}

                                index += 1;
                            }
                            polygons.Add(new S100FC.Topology.Polygon(f.objectid, name, f.code, ex, interiorRings.ToArray()));
                        }
                        else {
                            polygons.Add(new S100FC.Topology.Polygon(f.objectid, name, f.code, ex, []));
                        }
                    }
                }

                var curves = new List<S100FC.Topology.Polyline>();
                var singletons = new List<S100FC.Topology.Polyline>();

                var singletonsFeatures = "''";// "'ROAD','RAILWAY'";  //'NAVIGATIONLINE','RECOMMENDEDTRACK'

                for (int j = 0; j < de9im.Length; j++) {
                    var lookup = curves.ToLookup(e => e.ObjectId, e => e);

                    foreach (var f in features.Invoke("curve", $"(upper(code) NOT IN ({curveTopologyFeatures})) AND (upper(code) NOT IN ({singletonsFeatures}))")) {

                        if (lookup.Contains(f.objectid)) continue;

#if SKIN_OF_THE_EARTH_ONLY
                            continue;
#endif

                        var shape = (Polyline)f.shape;

                        if (f.UID.Equals("{8C80F560-3AA2-4E4F-9805-5A70EEF6CD76}", StringComparison.CurrentCultureIgnoreCase)) System.Diagnostics.Debugger.Break();

                        //shape = (Polyline)clipGeometry(shape);
                        //if (shape.IsEmpty) continue;

                        var name = f.UID;
                        if (string.IsNullOrEmpty(name))
                            name = string.Empty;

                        var coordinates = shape.Points.Select(segment => new NetTopologySuite.Geometries.Coordinate(segment.X, segment.Y)).ToArray();

                        var linestring = factory.CreateLineString([.. coordinates]);
                        linestring = (LineString)matrix.Reducer.Reduce(linestring);
                        linestring = (LineString)TopologyPreservingSimplifier.Simplify(linestring, 0.0);
                        curves.Add(new S100FC.Topology.Polyline(f.objectid, name, f.code, linestring, name));

                        ////LineString[] parts = [];
                        ////foreach (var part in shape.Parts) {
                        ////    var p = PolylineBuilderEx.CreatePolyline(part);

                        ////    var coordinates = p.Points.Select(segment => new NetTopologySuite.Geometries.Coordinate(segment.X, segment.Y)).ToArray();

                        ////    var linestring = factory.CreateLineString([.. coordinates]);
                        ////    linestring = (LineString)matrix.Reducer.Reduce(linestring);
                        ////    linestring = (LineString)TopologyPreservingSimplifier.Simplify(linestring, 0.0);

                        ////    if (!linestring.IsSelfIntersections())
                        ////        parts = [.. parts, linestring];
                        ////    else {
                        ////        foreach (var l in SplitAtSelfIntersections(linestring))
                        ////            parts = [.. parts, l];
                        ////    }
                        ////}
                        ////if (parts.Length == 1) {
                        ////    curves.Add(new S100FC.Topology.Polyline(f.objectid, name, f.code, parts[0], name));
                        ////}
                        ////else {
                        ////    for (int i = 0; i < parts.Length; i++) {
                        ////        curves.Add(new S100FC.Topology.Polyline(f.objectid, $"{name}:{i}", f.code, parts[i], name));
                        ////        mapper.Add($"{name}:{i}", name);
                        ////    }
                        ////}
                    }
                }
#if Singletons
                    foreach (var filter in filters) {
                        filter.WhereClause = (!string.IsNullOrEmpty(whereClause) ? $"{whereClause} AND " : "") + $"(upper(code) IN ({singletonsFeatures}))";

                        using var cursor = curve.Search(filter);

                        var lookup = singletons.ToLookup(e => e.ObjectId, e => e);

                        while (cursor.MoveNext()) {
                            var f = (Feature)cursor.Current;

                            if (lookup.Contains(f.GetObjectID())) continue;

                            //if (f.GetObjectID() == 44) System.Diagnostics.Debugger.Break();

                            var shape = (Polyline)f.GetShape();

                            shape = (Polyline)clipGeometry(shape);

                            var name = Convert.ToString(f["UID"]);
                            if (string.IsNullOrEmpty(name))
                                name = string.Empty;

                            //var coordinates = shape.Points.Select(segment => new NetTopologySuite.Geometries.Coordinate(segment.X, segment.Y)).ToArray();

                            //var linestring = factory.CreateLineString([.. coordinates]);
                            //linestring = linestring.RemoveRepeatedVertices();

                            //singletons.Add(new S100FC.Topology.Polyline(f.GetObjectID(), name, Convert.ToString(f["code"])!, linestring));
                            for (int i = 0; i < shape.PartCount; i++) {
                                var p = PolylineBuilderEx.CreatePolyline(shape.Parts[i]);

                                var coordinates = p.Points.Select(segment => new NetTopologySuite.Geometries.Coordinate(segment.X, segment.Y)).ToArray();

                                var linestring = factory.CreateLineString([.. coordinates]);
                                linestring = linestring.RemoveRepeatedVertices();

                                singletons.Add(new S100FC.Topology.Polyline(f.GetObjectID(), $"{name}:p{i}", Convert.ToString(f["code"])!, linestring, name));                                
                            }
                        }
                    }
#endif


                builder = matrix.AddTopologyFeatures(polygons, curves).AddSingletonFeatures(singletons);
            }

            //  Point features
            {
                var points = new List<S100FC.Topology.Point>();

                var lookup = points.ToLookup(e => e.ObjectId, e => e);

                foreach (var f in features.Invoke("point", $"1=1")) {
                    if (lookup.Contains(f.objectid)) continue;

                    var shape = (ArcGIS.Core.Geometry.MapPoint)f.shape;

                    var name = f.UID;   // Convert.ToString(f["UID"]);

                    points.Add(new S100FC.Topology.Point(f.objectid, name, f.code, new NetTopologySuite.Geometries.Point(shape.X, shape.Y)));
                }

                builder = matrix.AddTopologyFeatures(points);
            }

            var result = builder.BuildTopology();

            //interceptor?.Invoke(6001, result.Curves.Select(e => (e.LineString, $"{e.Id}")).ToArray());

            return (result, mapper);
        }

        private const double _snapTolerance = 0.000000001;

        private static Coordinate SnapToGrid(Coordinate c) {
            double inv = 1.0 / _snapTolerance;
            double x = Math.Round(c.X * inv) / inv;
            double y = Math.Round(c.Y * inv) / inv;

            // Preserve Z if present
            return double.IsNaN(c.Z)
                ? new Coordinate(x, y)
                : new CoordinateZ(x, y, c.Z);
        }

        private static Polyline CreateLinearRing(string[] coords, SpatialReference spatialReference) {
            var points = new MapPoint[coords.Length / 2];
            for (int i = 0; i < coords.Length; i += 2) {
                var p = MapPointBuilderEx.CreateMapPoint(
                    double.Parse(coords[i + 1], CultureInfo.InvariantCulture),
                    double.Parse(coords[i + 0], CultureInfo.InvariantCulture),
                    spatialReference);
                points[i / 2] = p;
            }
            return PolylineBuilderEx.CreatePolyline(points, spatialReference);
        }


        public static bool IsSelfIntersections(this LineString lineString) {
            var locations = new List<Coordinate>();

            // Use IsValidOp which reports exact error locations
            var validOp = new IsValidOp(lineString);

            if (!validOp.IsValid) {
                var error = validOp.ValidationError;
                if (error != null)
                    locations.Add(error.Coordinate);
            }

            // Also check IsSimple for non-simple (self-touching) cases
            bool isSelfIntersecting = !lineString.IsSimple || locations.Any();

            return isSelfIntersecting;
            //return (isSelfIntersecting, locations);
        }

        public static List<LineString> SplitAtSelfIntersections(LineString lineString) {
            var pm = lineString.Factory.PrecisionModel;

            // 1. Node the linestring — inserts split points at every intersection
            var noder = new SnapRoundingNoder(pm);
            var nodedSegments = NodeLineString(lineString, noder);

            // 2. Reassemble noded segments into a geometry
            var lines = nodedSegments
                .Cast<NodedSegmentString>()
                .Select(s => lineString.Factory.CreateLineString(s.Coordinates))
                .ToArray();

            // 3. Use LineMerger to produce clean, non-overlapping LineStrings
            var merger = new LineMerger();
            merger.Add(lines);

            return merger.GetMergedLineStrings()
                .Cast<LineString>()
                .ToList();
        }

        private static IList<ISegmentString> NodeLineString(
            LineString lineString,
            INoder noder) {
            var segmentString = new NodedSegmentString(
                lineString.Coordinates, null);

            var segments = new List<ISegmentString> { segmentString };
            noder.ComputeNodes(segments);

            return noder.GetNodedSubstrings();
        }
    }
}

namespace ArcGIS.Core.Data
{
    public static class DataExtensions
    {
        public static string UID(this Feature feature) => $"{feature.GetGlobalID():B}";

        public static string UID(this Row row) => $"{row.GetGlobalID():B}";
    }
}