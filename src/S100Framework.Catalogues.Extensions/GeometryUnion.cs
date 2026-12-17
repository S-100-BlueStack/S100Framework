using System;
using System.Collections.Generic;
using System.Linq;
using NetTopologySuite.Index.Strtree;
using NetTopologySuite.IO;
using NetTopologySuite.Operation.Linemerge;
using NetTopologySuite.Operation.Union;

using NtsGeometry = NetTopologySuite.Geometries.Geometry;

namespace ArcGIS.Core.Geometry
{
    public static class GeometryUnion
    {
        public static List<Polygon> UnionConnectedPolygons(IReadOnlyList<Polygon> polygons) {
            ArgumentNullException.ThrowIfNull(polygons);

            return UnionConnected(polygons.Count, i => polygons[i], nameof(polygons))
                .Select(group => group.Geometry)
                .ToList();
        }

        public static List<(Polygon Polygon, string[] Keys)> UnionConnectedPolygons(IReadOnlyList<(string Key, Polygon Polygon)> polygons) {
            ArgumentNullException.ThrowIfNull(polygons);

            return UnionConnected(polygons.Count, i => polygons[i].Polygon, nameof(polygons), i => polygons[i].Key)
                .Select(group => (Polygon: group.Geometry, group.Keys))
                .ToList();
        }

        public static List<Polyline> UnionConnectedPolylines(IReadOnlyList<Polyline> polylines) {
            ArgumentNullException.ThrowIfNull(polylines);

            return UnionConnected(polylines.Count, i => polylines[i], nameof(polylines))
                .Select(group => group.Geometry)
                .ToList();
        }

        public static List<(Polyline Polyline, string[] Keys)> UnionConnectedPolylines(IReadOnlyList<(string Key, Polyline Polyline)> polylines) {
            ArgumentNullException.ThrowIfNull(polylines);

            return UnionConnected(polylines.Count, i => polylines[i].Polyline, nameof(polylines), i => polylines[i].Key)
                .Select(group => (Polyline: group.Geometry, group.Keys))
                .ToList();
        }

        private static IEnumerable<(TGeometry Geometry, string[] Keys)> UnionConnected<TGeometry>(int count, Func<int, TGeometry> getGeometry, string parameterName, Func<int, string>? getKey = null)
            where TGeometry : Multipart {
            if (count == 0)
                yield break;

            var spatialReference = getGeometry(0)?.SpatialReference;
            var engine = GeometryEngine.Instance;
            var reader = new WKBReader();
            var writer = new WKBWriter();
            var geometries = new NtsGeometry[count];
            var index = new STRtree<int>();

            for (int i = 0; i < count; i++) {
                TGeometry geometry = getGeometry(i);
                if (geometry is null || geometry.IsEmpty)
                    throw new ArgumentException($"{DescribeInput(i)} is null or empty.", parameterName);

                if (geometry.HasCurves || geometry.HasZ || geometry.HasM || geometry.HasID) {
                    throw new ArgumentException(
                        $"{DescribeInput(i)} must have straight segments and XY coordinates only.",
                        parameterName);
                }

                var geometryReference = geometry.SpatialReference;
                bool sameReference = spatialReference is null
                    ? geometryReference is null
                    : geometryReference is not null && spatialReference.IsEqual(geometryReference);

                if (!sameReference)
                    throw new ArgumentException($"{DescribeInput(i)} has a different spatial reference.", parameterName);

                byte[] wkb = engine.ExportToWKB(WkbExportFlags.WkbExportDefaults, geometry);
                NtsGeometry converted = reader.Read(wkb);
                if (!converted.IsValid)
                    throw new ArgumentException($"{DescribeInput(i)} is invalid in NetTopologySuite.", parameterName);

                geometries[i] = converted;
                index.Insert(converted.EnvelopeInternal, i);
            }

            var assigned = new bool[count];
            var pending = new Queue<int>();
            var group = new List<int>();

            for (int start = 0; start < count; start++) {
                if (assigned[start])
                    continue;

                group.Clear();
                assigned[start] = true;
                pending.Enqueue(start);

                while (pending.TryDequeue(out int current)) {
                    group.Add(current);
                    NtsGeometry geometry = geometries[current];

                    // Follow connections through the input geometries before merging.
                    foreach (int candidate in index.Query(geometry.EnvelopeInternal)) {
                        if (assigned[candidate] || !geometry.Intersects(geometries[candidate]))
                            continue;

                        assigned[candidate] = true;
                        pending.Enqueue(candidate);
                    }
                }

                string[] keys = [];
                if (getKey is not null) {
                    // The spatial index can return candidates out of input order.
                    group.Sort();
                    keys = group.Select(getKey).ToArray();
                }

                TGeometry firstGeometry = getGeometry(start);
                if (group.Count == 1 && (firstGeometry is not Polyline polyline || polyline.PartCount == 1)) {
                    yield return (firstGeometry, keys);
                    continue;
                }

                NtsGeometry merged = UnaryUnionOp.Union(group.Select(i => geometries[i]));
                if (firstGeometry is not Polyline) {
                    yield return (ImportGeometry(merged), keys);
                    continue;
                }

                // Merge through degree-two nodes and keep each branch as a continuous path.
                var lineMerger = new LineMerger();
                lineMerger.Add(merged);
                var paths = lineMerger.GetMergedLineStrings();

                foreach (NtsGeometry path in paths) {
                    // Each path belongs to the same connected input group.
                    string[] pathKeys = paths.Count > 1 && keys.Length > 0 ? (string[])keys.Clone() : keys;
                    yield return (ImportGeometry(path), pathKeys);
                }
            }

            TGeometry ImportGeometry(NtsGeometry geometry) => (TGeometry)engine.ImportFromWKB(
                WkbImportFlags.WkbImportDefaults,
                writer.Write(geometry),
                spatialReference);

            string DescribeInput(int index) => getKey is null
                ? $"{typeof(TGeometry).Name} {index}"
                : $"{typeof(TGeometry).Name} {index} (key '{getKey(index)}')";
        }
    }
}