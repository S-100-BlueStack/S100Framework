
using S100FC;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArcGIS.Core.Data
{
    public static class S100Extensions
    {
        public static IEnumerable<featureBinding> FeatureBindings(this Row feature) {
            var geodatabase = (Geodatabase)feature.GetTable().GetDatastore();

            using var featurebindings = geodatabase.OpenDataset<Table>(geodatabase.GetDefinitions<TableDefinition>().Single(e => e.GetName().EndsWith("featurebinding")).GetName());
            foreach (var featurebinding in featurebindings.FeatureBindings(feature.GetGlobalID()))
                yield return featurebinding;
            yield break;
        }

        public static IEnumerable<featureBinding> FeatureBindings(this Table featurebindings, Guid guid) {
            using (var search = featurebindings.Search(new QueryFilter {
                WhereClause = "refID = " + $"'{guid:B}'".ToUpperInvariant(),
            }, true)) {
                while (search.MoveNext()) {
                    var roleType = Convert.ToString(search.Current["roleType"])!;
                    var role = Convert.ToString(search.Current["role"])!;
                    var featureType = Convert.ToString(search.Current["featureType"]);
                    var featureId = Convert.ToString(search.Current["featureId"])!;
                    var attributebindings = Convert.ToString(search.Current["attributebindings"]);
                    var primitive = (Primitives)Convert.ToInt32(search.Current["primitive"]);
                    var featurebidning = AttributeFlattenExtensions.UnflattenFeatureBinding(roleType, role, featureType, featureId, attributebindings, primitive);

                    yield return featurebidning;
                }
            }
            yield break;
        }

        public static IEnumerable<informationBinding> InformationBindings(this Feature feature) {
            var geodatabase = (Geodatabase)feature.GetTable().GetDatastore();

            using var informationbindings = geodatabase.OpenDataset<Table>(geodatabase.GetDefinitions<TableDefinition>().Single(e => e.GetName().EndsWith("informationbinding")).GetName());
            foreach (var informationbinding in informationbindings.InformationBindings(feature.GetGlobalID()))
                yield return informationbinding;
            yield break;
        }

        public static IEnumerable<informationBinding> InformationBindings(this Table informationbindings, Guid guid) {
            using (var search = informationbindings.Search(new QueryFilter {
                WhereClause = "refID = " + $"'{guid:B}'".ToUpperInvariant(),
            }, true)) {
                while (search.MoveNext()) {
                    var roleType = Convert.ToString(search.Current["roleType"])!;
                    var role = Convert.ToString(search.Current["role"])!;
                    var informationType = Convert.ToString(search.Current["informationType"]);
                    var informationId = Convert.ToString(search.Current["informationId"])!;
                    var attributebindings = Convert.ToString(search.Current["attributebindings"]);                    
                    var informationbidning = AttributeFlattenExtensions.UnflattenInformationBinding(roleType, role, informationType, informationId, attributebindings);

                    yield return informationbidning;
                }
            }
            yield break;
        }
    }
}
