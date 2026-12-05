using System;
using System.Collections.Generic;
using ArcGIS.Core.Geometry;
using NetTopologySuite.Index.Strtree;
using NetTopologySuite.IO;
using NetTopologySuite.Operation.Union;

using NtsGeometry = NetTopologySuite.Geometries.Geometry;

namespace ArcGIS.Core.Geometry
{
    public static class PolygonUnion
    {
        public static List<Polygon> UnionConnectedPolygons(IReadOnlyList<Polygon> polygons) {
            ArgumentNullException.ThrowIfNull(polygons);

            var result = new List<Polygon>();
            if (polygons.Count == 0)
                return result;

            var spatialReference = polygons[0]?.SpatialReference;
            var engine = GeometryEngine.Instance;
            var reader = new WKBReader();
            var writer = new WKBWriter();
            var geometries = new NtsGeometry[polygons.Count];
            var index = new STRtree<int>();

            for (int i = 0; i < polygons.Count; i++) {
                Polygon polygon = polygons[i];
                if (polygon is null || polygon.IsEmpty)
                    throw new ArgumentException($"Polygon {i} is null or empty.", nameof(polygons));

                if (polygon.HasCurves || polygon.HasZ || polygon.HasM || polygon.HasID) {
                    throw new ArgumentException(
                        $"Polygon {i} must have straight segments and XY coordinates only.",
                        nameof(polygons));
                }

                var polygonReference = polygon.SpatialReference;
                bool sameReference = spatialReference is null
                    ? polygonReference is null
                    : polygonReference is not null && spatialReference.IsEqual(polygonReference);

                if (!sameReference) {
                    throw new ArgumentException(
                        $"Polygon {i} has a different spatial reference.",
                        nameof(polygons));
                }

                byte[] wkb = engine.ExportToWKB(WkbExportFlags.WkbExportDefaults, polygon);
                NtsGeometry geometry = reader.Read(wkb);

                if (!geometry.IsValid) {
                    throw new ArgumentException(
                        $"Polygon {i} is invalid in NetTopologySuite.",
                        nameof(polygons));
                }

                geometries[i] = geometry;
                index.Insert(geometry.EnvelopeInternal, i);
            }

            var assigned = new bool[polygons.Count];
            var pending = new Queue<int>();
            var group = new List<NtsGeometry>();

            for (int start = 0; start < polygons.Count; start++) {
                if (assigned[start])
                    continue;

                group.Clear();
                assigned[start] = true;
                pending.Enqueue(start);

                while (pending.TryDequeue(out int current)) {
                    NtsGeometry geometry = geometries[current];
                    group.Add(geometry);

                    // Follow connections through the original polygons before merging.
                    foreach (int candidate in index.Query(geometry.EnvelopeInternal)) {
                        if (assigned[candidate] || !geometry.Intersects(geometries[candidate]))
                            continue;

                        assigned[candidate] = true;
                        pending.Enqueue(candidate);
                    }
                }

                if (group.Count == 1) {
                    result.Add(polygons[start]);
                    continue;
                }

                NtsGeometry merged = UnaryUnionOp.Union(group);
                byte[] mergedWkb = writer.Write(merged);

                result.Add((Polygon)engine.ImportFromWKB(
                    WkbImportFlags.WkbImportDefaults,
                    mergedWkb,
                    spatialReference));
            }

            return result;
        }

        public static List<(Polygon Polygon, string[] Keys)> UnionConnectedPolygons(IReadOnlyList<(string Key, Polygon Polygon)> polygons) {
            ArgumentNullException.ThrowIfNull(polygons);

            var result = new List<(Polygon Polygon, string[] Keys)>();
            if (polygons.Count == 0)
                return result;

            var spatialReference = polygons[0].Polygon?.SpatialReference;
            var engine = GeometryEngine.Instance;
            var reader = new WKBReader();
            var writer = new WKBWriter();
            var geometries = new NtsGeometry[polygons.Count];
            var index = new STRtree<int>();

            for (int i = 0; i < polygons.Count; i++) {
                var (key, polygon) = polygons[i];

                if (polygon is null || polygon.IsEmpty) {
                    throw new ArgumentException(
                        $"Polygon {i} (key '{key}') is null or empty.",
                        nameof(polygons));
                }

                if (polygon.HasCurves || polygon.HasZ || polygon.HasM || polygon.HasID) {
                    throw new ArgumentException(
                        $"Polygon {i} (key '{key}') must have straight segments and XY coordinates only.",
                        nameof(polygons));
                }

                var polygonReference = polygon.SpatialReference;
                bool sameReference = spatialReference is null
                    ? polygonReference is null
                    : polygonReference is not null && spatialReference.IsEqual(polygonReference);

                if (!sameReference) {
                    throw new ArgumentException(
                        $"Polygon {i} (key '{key}') has a different spatial reference.",
                        nameof(polygons));
                }

                byte[] wkb = engine.ExportToWKB(WkbExportFlags.WkbExportDefaults, polygon);
                NtsGeometry geometry = reader.Read(wkb);

                if (!geometry.IsValid) {
                    throw new ArgumentException(
                        $"Polygon {i} (key '{key}') is invalid in NetTopologySuite.",
                        nameof(polygons));
                }

                geometries[i] = geometry;
                index.Insert(geometry.EnvelopeInternal, i);
            }

            var assigned = new bool[polygons.Count];
            var pending = new Queue<int>();
            var group = new List<int>();

            for (int start = 0; start < polygons.Count; start++) {
                if (assigned[start])
                    continue;

                group.Clear();
                assigned[start] = true;
                pending.Enqueue(start);

                while (pending.TryDequeue(out int current)) {
                    group.Add(current);
                    NtsGeometry geometry = geometries[current];

                    // Follow connections through the input polygons before merging.
                    foreach (int candidate in index.Query(geometry.EnvelopeInternal)) {
                        if (assigned[candidate] || !geometry.Intersects(geometries[candidate]))
                            continue;

                        assigned[candidate] = true;
                        pending.Enqueue(candidate);
                    }
                }

                // Spatial index results can arrive in a different order than the inputs.
                group.Sort();
                List<string> keys = group.Select(i => polygons[i].Key).ToList();

                if (group.Count == 1) {
                    result.Add((polygons[start].Polygon, [..keys]));
                    continue;
                }

                NtsGeometry merged = UnaryUnionOp.Union(group.Select(i => geometries[i]));
                var mergedPolygon = (Polygon)engine.ImportFromWKB(
                    WkbImportFlags.WkbImportDefaults,
                    writer.Write(merged),
                    spatialReference);

                result.Add((mergedPolygon, [..keys]));
            }

            return result;
        }
    }
}