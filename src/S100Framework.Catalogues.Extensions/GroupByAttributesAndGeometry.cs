using ArcGIS.Core.Geometry;
using System;
using System.Collections.Generic;
using System.Text;

namespace S100Framework.Catalogues.Extensions
{
    public static class GroupByAttributes
    {
        public sealed record GeometryGroup<T>(Polygon Polygon, List<T> Items);

        public static IReadOnlyList<GeometryGroup<T>> GroupByAttributesAndGeometry<T, TKey>(
                    IEnumerable<T> items,
                    Func<T, TKey> getAttributeKey,
                    Func<T, Polygon> getPolygon) {
            ArgumentNullException.ThrowIfNull(items);
            ArgumentNullException.ThrowIfNull(getAttributeKey);
            ArgumentNullException.ThrowIfNull(getPolygon);

            var geometryEngine = GeometryEngine.Instance;
            var result = new List<GeometryGroup<T>>();

            foreach (var attributeGroup in items.GroupBy(getAttributeKey)) {
                var polygonGroups = new List<GeometryGroup<T>>();

                foreach (var item in attributeGroup) {
                    var polygon = getPolygon(item);

                    var matchingGroup = polygonGroups.Find(
                        group => geometryEngine.Equals(group.Polygon, polygon));

                    if (matchingGroup is null) {
                        polygonGroups.Add(new GeometryGroup<T>(polygon, new List<T> { item }));
                    }
                    else {
                        matchingGroup.Items.Add(item);
                    }
                }

                result.AddRange(polygonGroups);
            }

            return result;
        }
    }
}
