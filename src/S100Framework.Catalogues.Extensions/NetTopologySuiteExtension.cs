using NetTopologySuite.Geometries;

namespace NetTopologySuite.Geometries
{
    static public class GeometriesExtension
    {
        public static bool PartlyCovers(Polygon cover, Geometry subject) {
            ArgumentNullException.ThrowIfNull(cover);
            ArgumentNullException.ThrowIfNull(subject);

            if (subject is not (LineString or MultiLineString or Polygon or MultiPolygon))
                throw new ArgumentException("Expected a line or polygon.", nameof(subject));

            var relation = subject.Relate(cover);

            return subject switch {
                LineString or MultiLineString =>
                    relation.Matches("1*1******") || relation.Matches("*11******"),
                _ => relation.Matches("2*2******")
            };
        }
    }
}