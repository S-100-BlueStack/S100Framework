using System.Xml.Linq;

namespace S100FC
{

    /// <summary>The type hierarchies of one feature catalogue.</summary>
    /// <param name="Version">The catalogue version number.</param>
    /// <param name="FeatureTypes">The feature type hierarchy.</param>
    /// <param name="InformationTypes">The information type hierarchy.</param>
    public sealed record FeatureCatalogueHierarchy(
        string Version,
        TypeHierarchy FeatureTypes,
        TypeHierarchy InformationTypes);

    /// <summary>Reads S-100 feature catalogue XML files.</summary>
    public static class FeatureCatalogueLoader
    {
        /// <summary>Loads a catalogue and builds its hierarchies.</summary>
        /// <param name="path">Path to the XML file.</param>
        /// <param name="cancellationToken">Cancels the load.</param>
        /// <exception cref="InvalidDataException">The content is not a valid catalogue.</exception>
        public static FeatureCatalogueHierarchy Load(XDocument document,CancellationToken cancellationToken = default) {                        
            var root = document.Root;

            if (root?.Name.LocalName != "S100_FC_FeatureCatalogue") {
                throw new InvalidDataException("The file is not an S-100 feature catalogue.");
            }

            // Taken from the file, so another schema version still loads.
            var ns = root.Name.Namespace;

            return new FeatureCatalogueHierarchy(
                (string?)root.Element(ns + "versionNumber") ?? "unknown",
                ReadHierarchy(root, ns, "S100_FC_FeatureTypes", "S100_FC_FeatureType"),
                ReadHierarchy(root, ns, "S100_FC_InformationTypes", "S100_FC_InformationType"));
        }

        private static TypeHierarchy ReadHierarchy(
            XElement root,
            XNamespace ns,
            string containerName,
            string itemName) {
            var elements = root.Elements(ns + containerName).Elements(ns + itemName).ToList();
            var parents = new Dictionary<string, string>(StringComparer.Ordinal);

            // A link can be declared on the child (superType), the parent (subType) or both.
            foreach (var element in elements) {
                var code = ReadCode(element, ns);

                foreach (var superType in element.Elements(ns + "superType")) {
                    Link(parents, code, ReadReference(superType));
                }

                foreach (var subType in element.Elements(ns + "subType")) {
                    Link(parents, ReadReference(subType), code);
                }
            }

            var definitions = elements.Select(element => {
                var code = ReadCode(element, ns);

                return new TypeDefinition(
                    code,
                    (string?)element.Element(ns + "name") ?? code,
                    (bool?)element.Attribute("isAbstract") ?? false,
                    parents.GetValueOrDefault(code));
            }).ToList();

            var unknown = parents.Keys.Except(definitions.Select(d => d.Code)).FirstOrDefault();

            return unknown is null
                ? TypeHierarchy.Create(definitions)
                : throw new InvalidDataException($"Unknown sub type '{unknown}'.");
        }

        private static void Link(Dictionary<string, string> parents, string child, string parent) {
            if (!parents.TryAdd(child, parent) && parents[child] != parent) {
                throw new InvalidDataException($"'{child}' has more than one super type.");
            }
        }

        private static string ReadCode(XElement element, XNamespace ns) =>
            ((string?)element.Element(ns + "code"))?.Trim()
            ?? throw new InvalidDataException($"A {element.Name.LocalName} has no code.");

        private static string ReadReference(XElement element) =>
            ((string?)element.Attribute("ref") ?? element.Value).Trim();
    }

}

namespace S100FC
{
    /// <summary>Flat description of one catalogue type.</summary>
    /// <param name="Code">Unique type code.</param>
    /// <param name="Name">Readable name.</param>
    /// <param name="IsAbstract">Whether the type is abstract.</param>
    /// <param name="ParentCode">Code of the super type, or <c>null</c> for a root.</param>
    public sealed record TypeDefinition(string Code, string Name, bool IsAbstract, string? ParentCode = null);

    /// <summary>A catalogue type that is linked to its super type and sub types.</summary>
    public sealed class TypeNode
    {
        private readonly List<TypeNode> _children = [];

        internal TypeNode(TypeDefinition definition) {
            Code = definition.Code;
            Name = definition.Name;
            IsAbstract = definition.IsAbstract;
        }

        /// <summary>Gets the unique type code.</summary>
        public string Code { get; }

        /// <summary>Gets the readable name.</summary>
        public string Name { get; }

        /// <summary>Gets a value indicating whether the type is abstract.</summary>
        public bool IsAbstract { get; }

        /// <summary>Gets the super type, or <c>null</c> for a root.</summary>
        public TypeNode? Parent { get; private set; }

        /// <summary>Gets the direct sub types.</summary>
        public IReadOnlyList<TypeNode> Children => _children;

        /// <summary>Gets the other types with the same super type. Roots have none.</summary>
        public IEnumerable<TypeNode> Siblings =>
            Parent?.Children.Where(child => child != this) ?? [];

        /// <summary>Returns the super types, nearest first.</summary>
        public IEnumerable<TypeNode> Ancestors() {
            for (var node = Parent; node is not null; node = node.Parent) {
                yield return node;
            }
        }

        /// <summary>Returns all sub types at any depth.</summary>
        public IEnumerable<TypeNode> Descendants() {
            foreach (var child in _children) {
                yield return child;

                foreach (var descendant in child.Descendants()) {
                    yield return descendant;
                }
            }
        }

        internal void AddChild(TypeNode child) {
            child.Parent = this;
            _children.Add(child);
        }
    }

    /// <summary>An indexed set of linked types.</summary>
    public sealed class TypeHierarchy
    {
        private readonly Dictionary<string, TypeNode> _nodes;

        private TypeHierarchy(Dictionary<string, TypeNode> nodes) => _nodes = nodes;

        /// <summary>Gets all types.</summary>
        public IReadOnlyCollection<TypeNode> All => _nodes.Values;

        /// <summary>Gets the types without a super type.</summary>
        public IEnumerable<TypeNode> Roots => _nodes.Values.Where(node => node.Parent is null);

        /// <summary>Gets the type with the given code.</summary>
        /// <param name="code">The type code.</param>
        /// <exception cref="KeyNotFoundException">The code is unknown.</exception>
        public TypeNode this[string code] =>
            _nodes.TryGetValue(code, out var node)
                ? node
                : throw new KeyNotFoundException($"Unknown type '{code}'.");

        /// <summary>Returns every non-abstract type below the given type.</summary>
        /// <param name="code">The code of the starting type.</param>
        public IEnumerable<TypeNode> GetConcreteDescendants(string code) =>
            this[code].Descendants().Where(node => !node.IsAbstract);

        /// <summary>Builds a hierarchy from definitions given in any order.</summary>
        /// <param name="definitions">The types to link.</param>
        /// <exception cref="ArgumentException">A code occurs more than once.</exception>
        /// <exception cref="InvalidOperationException">A super type is missing or there is a cycle.</exception>
        public static TypeHierarchy Create(IEnumerable<TypeDefinition> definitions) {
            ArgumentNullException.ThrowIfNull(definitions);

            var items = definitions.ToList();
            var nodes = items.ToDictionary(
                item => item.Code,
                item => new TypeNode(item),
                StringComparer.Ordinal);

            foreach (var item in items) {
                if (item.ParentCode is null) {
                    continue;
                }

                if (!nodes.TryGetValue(item.ParentCode, out var parent)) {
                    throw new InvalidOperationException(
                        $"Super type '{item.ParentCode}' of '{item.Code}' does not exist.");
                }

                var child = nodes[item.Code];

                if (parent == child || parent.Ancestors().Contains(child)) {
                    throw new InvalidOperationException($"Cycle detected at '{item.Code}'.");
                }

                parent.AddChild(child);
            }

            return new TypeHierarchy(nodes);
        }
    }
}