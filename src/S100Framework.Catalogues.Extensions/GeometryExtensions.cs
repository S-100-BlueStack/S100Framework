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

namespace ArcGIS.Core.Data
{
    public static class DataExtensions
    {
        public static string UID(this Feature feature) => $"{feature.GetGlobalID():B}";

        public static string UID(this Row row) => $"{row.GetGlobalID():B}";
    }
}