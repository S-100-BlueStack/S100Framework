using NetTopologySuite.Geometries;
using NetTopologySuite.Index.Strtree;
using NetTopologySuite.IO;
using NetTopologySuite.Operation.Linemerge;
using NetTopologySuite.Operation.Union;
using System;
using System.Collections.Generic;
using System.Linq;
using NtsCoordinate = NetTopologySuite.Geometries.Coordinate;
using NtsEnvelope = NetTopologySuite.Geometries.Envelope;
using NtsGeometry = NetTopologySuite.Geometries.Geometry;

namespace ArcGIS.Core.Geometry
{
    public static class GeometryUnion
    {
        public static NetTopologySuite.Geometries.MultiPolygon UnionPolygon(IReadOnlyList<NetTopologySuite.Geometries.Polygon> polygons) {
            ArgumentNullException.ThrowIfNull(polygons);

            if (polygons.Count == 0)
                return GeometryFactory.Default.CreateMultiPolygon();

            GeometryFactory factory = polygons[0].Factory;
            var union = UnaryUnionOp.Union(polygons, factory);

            if (union.IsEmpty)
                return factory.CreateMultiPolygon();

            return union switch {
                NetTopologySuite.Geometries.MultiPolygon multiPolygon => multiPolygon,
                NetTopologySuite.Geometries.Polygon polygon => factory.CreateMultiPolygon(new[] { polygon }),
                _ => throw new InvalidOperationException($"Unexpected union result: {union.GeometryType}.")
            };
        }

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

        public static List<Polyline> UnionConnectedPolylines(IReadOnlyList<Polyline> polylines) =>
            UnionConnectedPolylines(polylines, endpointTolerance: 0);

        public static List<Polyline> UnionConnectedPolylines(IReadOnlyList<Polyline> polylines, double endpointTolerance) {
            ArgumentNullException.ThrowIfNull(polylines);
            ValidateEndpointTolerance(endpointTolerance);

            return UnionConnected(polylines.Count, i => polylines[i], nameof(polylines), endpointTolerance: endpointTolerance)
                .Select(group => group.Geometry)
                .ToList();
        }

        public static List<(Polyline Polyline, string[] Keys)> UnionConnectedPolylines(IReadOnlyList<(string Key, Polyline Polyline)> polylines) =>
            UnionConnectedPolylines(polylines, endpointTolerance: 0);

        public static List<(Polyline Polyline, string[] Keys)> UnionConnectedPolylines(IReadOnlyList<(string Key, Polyline Polyline)> polylines, double endpointTolerance) {
            ArgumentNullException.ThrowIfNull(polylines);
            ValidateEndpointTolerance(endpointTolerance);

            return UnionConnected(polylines.Count, i => polylines[i].Polyline, nameof(polylines), i => polylines[i].Key, endpointTolerance)
                .Select(group => (Polyline: group.Geometry, group.Keys))
                .ToList();
        }

        private static void ValidateEndpointTolerance(double endpointTolerance) {
            if (!double.IsFinite(endpointTolerance) || endpointTolerance < 0)
                throw new ArgumentOutOfRangeException(nameof(endpointTolerance), "The endpoint tolerance must be finite and non-negative.");
        }

        private static IEnumerable<(TGeometry Geometry, string[] Keys)> UnionConnected<TGeometry>(int count, Func<int, TGeometry> getGeometry, string parameterName, Func<int, string>? getKey = null, double endpointTolerance = 0)
            where TGeometry : Multipart {
            if (count == 0)
                yield break;

            var spatialReference = getGeometry(0)?.SpatialReference;
            var engine = GeometryEngine.Instance;
            var reader = new WKBReader();
            var writer = new WKBWriter();
            var geometries = new NtsGeometry[count];
            var index = new STRtree<int>();
            var endpoints = endpointTolerance > 0 ? new NtsCoordinate[count][] : null;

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
                if (endpoints is not null)
                    endpoints[i] = converted.Boundary.Coordinates;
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

                    var searchEnvelope = geometry.EnvelopeInternal;
                    if (endpoints is not null) {
                        searchEnvelope = new NtsEnvelope(searchEnvelope);
                        searchEnvelope.ExpandBy(endpointTolerance);
                    }

                    // Follow both exact intersections and permitted endpoint gaps.
                    foreach (int candidate in index.Query(searchEnvelope)) {
                        if (assigned[candidate])
                            continue;

                        if (!geometry.Intersects(geometries[candidate]) &&
                            (endpoints is null || !endpoints[current].Any(first =>
                                endpoints[candidate].Any(second => first.Distance(second) <= endpointTolerance)))) {
                            continue;
                        }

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

                var paths = MergePolylinePaths(merged, endpointTolerance);

                foreach (var path in paths) {
                    string[] pathKeys = keys;
                    if (paths.Count > 1 && getKey is not null) {
                        // Require shared linework. A point at a fork or crossing does not contribute a key.
                        pathKeys = group
                            .Where(i => path.Linework.Any(line => line.Relate(geometries[i], "1********")))
                            .Select(getKey)
                            .ToArray();
                    }

                    yield return (ImportGeometry(path.Geometry), pathKeys);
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

        private static List<(NtsGeometry Geometry, List<NtsGeometry> Linework)> MergePolylinePaths(NtsGeometry union, double endpointTolerance) {
            var lineMerger = new LineMerger();
            lineMerger.Add(union);
            var lines = lineMerger.GetMergedLineStrings();
            if (lines.Count == 0)
                return [];
            if (lines.Count == 1)
                return [(lines[0], [lines[0]])];

            var coordinates = lines.Select(line => line.Coordinates).ToArray();
            var endpoints = new (NtsCoordinate Position, double DirectionX, double DirectionY)[lines.Count * 2];
            var index = new STRtree<int>();

            for (int line = 0; line < coordinates.Length; line++) {
                NtsCoordinate[] vertices = coordinates[line];
                if (vertices[0].Equals2D(vertices[^1]))
                    continue;

                AddEndpoint(2 * line, vertices[0], vertices.First(point => !point.Equals2D(vertices[0])));
                AddEndpoint(2 * line + 1, vertices[^1], vertices.Last(point => !point.Equals2D(vertices[^1])));
            }

            var candidates = new List<(int First, int Second, double Gap, double DirectionDot)>();
            for (int first = 0; first < endpoints.Length; first++) {
                var endpoint = endpoints[first];
                if (endpoint.Position is null)
                    continue;

                var searchEnvelope = new NtsEnvelope(endpoint.Position);
                searchEnvelope.ExpandBy(endpointTolerance);
                foreach (int second in index.Query(searchEnvelope)) {
                    if (second <= first || first / 2 == second / 2)
                        continue;

                    var other = endpoints[second];
                    double gap = endpoint.Position.Distance(other.Position);
                    if (gap <= endpointTolerance) {
                        double dot = endpoint.DirectionX * other.DirectionX + endpoint.DirectionY * other.DirectionY;
                        candidates.Add((first, second, gap, dot));
                    }
                }
            }

            var connections = new int[endpoints.Length];
            Array.Fill(connections, -1);

            // Match exact endpoints first. At a fork, opposite outward tangents give the straightest continuation.
            foreach (var candidate in candidates.OrderBy(pair => pair.Gap).ThenBy(pair => pair.DirectionDot)
                         .ThenBy(pair => pair.First).ThenBy(pair => pair.Second)) {
                if (connections[candidate.First] >= 0 || connections[candidate.Second] >= 0)
                    continue;

                connections[candidate.First] = candidate.Second;
                connections[candidate.Second] = candidate.First;
            }

            var visited = new bool[lines.Count];
            var result = new List<(NtsGeometry Geometry, List<NtsGeometry> Linework)>();
            for (int endpoint = 0; endpoint < connections.Length; endpoint++) {
                if (connections[endpoint] < 0 && !visited[endpoint / 2])
                    result.Add(TracePath(endpoint));
            }

            // Any unvisited paths form closed chains with no free endpoint.
            for (int line = 0; line < visited.Length; line++) {
                if (!visited[line])
                    result.Add(TracePath(2 * line));
            }

            return result.OrderByDescending(path => path.Geometry.Length).ToList();

            void AddEndpoint(int id, NtsCoordinate position, NtsCoordinate adjacent) {
                double length = position.Distance(adjacent);
                endpoints[id] = (position, (adjacent.X - position.X) / length, (adjacent.Y - position.Y) / length);
                index.Insert(new NtsEnvelope(position), id);
            }

            (NtsGeometry Geometry, List<NtsGeometry> Linework) TracePath(int start) {
                var vertices = new List<NtsCoordinate>();
                var linework = new List<NtsGeometry>();
                int entry = start;

                while (entry >= 0 && !visited[entry / 2]) {
                    int line = entry / 2;
                    visited[line] = true;
                    // Keep the unioned linework separate from any synthetic gap connectors.
                    linework.Add(lines[line]);

                    IEnumerable<NtsCoordinate> ordered = entry % 2 == 0 ? coordinates[line] : coordinates[line].Reverse();
                    foreach (NtsCoordinate vertex in ordered) {
                        // A gap contributes a connector segment while preserving both input endpoints.
                        if (vertices.Count == 0 || !vertices[^1].Equals2D(vertex))
                            vertices.Add(vertex);
                    }

                    entry = connections[entry ^ 1];
                }

                if (entry == start && !vertices[^1].Equals2D(vertices[0]))
                    vertices.Add(vertices[0]);

                return (union.Factory.CreateLineString(vertices.ToArray()), linework);
            }
        }
    }
}