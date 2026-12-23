using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/foundation/diagnostics_json_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class DiagnosticsJsonUpstreamDartParityTests : UpstreamDartTestBase
{
    private List<string> _defaultDiagnosticKeys = ["description"];

    private List<string> _essentialDiagnosticKeys = ["shouldIndent"];

    private List<string> _detailedDiagnosticKeys = ["type", "hasChildren", "allowWrap"];

    private readonly TestTree _testTree = new TestTree(
        properties:
        [
            new StringProperty("stringProperty1", "value1", quoted: false),
            new DoubleProperty("doubleProperty1", 42.5),
            new DoubleProperty("roundedProperty", 1.0 / 3.0),
            new StringProperty("DO_NOT_SHOW", "DO_NOT_SHOW", level: DiagnosticLevel.Hidden, quoted: false),
            new DiagnosticsProperty<object>("DO_NOT_SHOW_NULL", null, defaultValue: null),
            new DiagnosticsProperty<object>("nullProperty", null),
            new StringProperty("node_type", "<root node>", showName: false, quoted: false),
        ],
        children:
        [
            new TestTree(name: "node A"),
            new TestTree(
                name: "node B",
                properties:
                [
                    new StringProperty("p1", "v1", quoted: false),
                    new StringProperty("p2", "v2", quoted: false),
                ],
                children:
                [
                    new TestTree(name: "node B1"),
                    new TestTree(
                        name: "node B2",
                        properties: [new StringProperty("property1", "value1", quoted: false)]),
                    new TestTree(
                        name: "node B3",
                        properties:
                        [
                            new StringProperty("node_type", "<leaf node>", showName: false, quoted: false),
                            new IntProperty("foo", 42),
                        ]),
                ]),
            new TestTree(
                name: "node C",
                properties: [new StringProperty("foo", "multi\n" + "line\n" + "value!", quoted: false)]),
        ]);

    [DebugOnlyFact(DisplayName = "Serialization default")]
    public void Default()
    {
        Dictionary<string, object?> result = _testTree.ToDiagnosticsNode().ToJsonMap(
            new DefaultDiagnosticsSerializationDelegate());
        Assert.False(result.ContainsKey("properties"));
        Assert.False(result.ContainsKey("children"));

        foreach (string keyName in _defaultDiagnosticKeys)
        {
            Assert.True(result.ContainsKey(keyName), $"{keyName} is included.");
        }
        foreach (string keyName in _detailedDiagnosticKeys)
        {
            Assert.True(result.ContainsKey(keyName), $"{keyName} is included.");
        }
    }

    [DebugOnlyFact(DisplayName = "Serialization iterative implementation (without full details)")]
    public void IterativeImplementationWithoutFullDetails()
    {
        Dictionary<string, object?> result = _testTree.ToDiagnosticsNode().ToJsonMapIterative(
            new DefaultDiagnosticsSerializationDelegate());
        Assert.False(result.ContainsKey("properties"));
        Assert.False(result.ContainsKey("children"));
        foreach (string keyName in _defaultDiagnosticKeys)
        {
            Assert.True(result.ContainsKey(keyName), $"{keyName} is included.");
        }
        foreach (string keyName in _essentialDiagnosticKeys)
        {
            Assert.True(result.ContainsKey(keyName), $"{keyName} is included.");
        }
        foreach (string keyName in _detailedDiagnosticKeys)
        {
            Assert.False(result.ContainsKey(keyName), $"{keyName} is  not included.");
        }

        // The truncated value should not be included if it is false.
        Assert.True(result.GetValueOrDefault("truncated") == null || result.GetValueOrDefault("truncated") is true);
    }

    [DebugOnlyFact(DisplayName = "Serialization subtreeDepth 1")]
    public void SubtreeDepth1()
    {
        Dictionary<string, object?> result =
            _testTree.ToDiagnosticsNode().ToJsonMap(new DefaultDiagnosticsSerializationDelegate(
            subtreeDepth: 1));
        Assert.False(result.ContainsKey("properties"));
        List<Dictionary<string, object?>> children = JsonList(result, "children");
        Assert.False(children[0].ContainsKey("children"));
        Assert.False(children[1].ContainsKey("children"));
        Assert.False(children[2].ContainsKey("children"));
    }

    [DebugOnlyFact(DisplayName = "Serialization subtreeDepth 5")]
    public void SubtreeDepth5()
    {
        Dictionary<string, object?> result =
            _testTree.ToDiagnosticsNode().ToJsonMap(new DefaultDiagnosticsSerializationDelegate(
            subtreeDepth: 5));
        Assert.False(result.ContainsKey("properties"));
        List<Dictionary<string, object?>> children = JsonList(result, "children");
        Assert.Equal(0, JsonList(children[0], "children").Count);
        Assert.Equal(3, JsonList(children[1], "children").Count);
        Assert.Equal(0, JsonList(children[2], "children").Count);
    }

    [DebugOnlyFact(DisplayName = "Serialization includeProperties")]
    public void IncludeProperties()
    {
        Dictionary<string, object?> result =
            _testTree.ToDiagnosticsNode().ToJsonMap(new DefaultDiagnosticsSerializationDelegate(
            includeProperties: true));
        Assert.False(result.ContainsKey("children"));
        Assert.Equal(7, JsonList(result, "properties").Count);
    }

    [DebugOnlyFact(DisplayName = "Serialization includeProperties with subtreedepth 1")]
    public void IncludePropertiesWithSubtreedepth1()
    {
        Dictionary<string, object?> result =
            _testTree.ToDiagnosticsNode().ToJsonMap(new DefaultDiagnosticsSerializationDelegate(
            includeProperties: true,
            subtreeDepth: 1));
        Assert.Equal(7, JsonList(result, "properties").Count);
        List<Dictionary<string, object?>> children = JsonList(result, "children");
        Assert.Equal(3, children.Count);
        Assert.Equal(0, JsonList(children[0], "properties").Count);
        Assert.Equal(2, JsonList(children[1], "properties").Count);
        Assert.Equal(1, JsonList(children[2], "properties").Count);
    }

    [DebugOnlyFact(DisplayName = "Serialization additionalNodeProperties")]
    public void AdditionalNodeProperties()
    {
        Dictionary<string, object?> result =
            _testTree.ToDiagnosticsNode().ToJsonMap(new TestDiagnosticsSerializationDelegate(
            includeProperties: true,
            subtreeDepth: 1,
            additionalNodePropertiesMap: new Dictionary<string, object?>
            {
                ["foo"] = true,
            }));
        Assert.Equal(true, result.GetValueOrDefault("foo"));
        List<Dictionary<string, object?>> properties = JsonList(result, "properties");
        Assert.Equal(7, properties.Count);
        Assert.True(properties.All(property => property.GetValueOrDefault("foo") is true));

        List<Dictionary<string, object?>> children = JsonList(result, "children");
        Assert.Equal(3, children.Count);
        Assert.True(children.All(child => child.GetValueOrDefault("foo") is true));
    }

    [DebugOnlyFact(DisplayName = "Serialization filterProperties - sublist")]
    public void FilterPropertiesSublist()
    {
        Dictionary<string, object?> result =
            _testTree.ToDiagnosticsNode().ToJsonMap(new TestDiagnosticsSerializationDelegate(
            includeProperties: true,
            propertyFilter: (nodes, owner) => nodes.OfType<StringProperty>().ToList<DiagnosticsNode>()));
        List<Dictionary<string, object?>> properties = JsonList(result, "properties");
        Assert.Equal(3, properties.Count);
        Assert.True(properties.All(property => property.GetValueOrDefault("type") is "StringProperty"));
    }

    [DebugOnlyFact(DisplayName = "Serialization filterProperties - replace")]
    public void FilterPropertiesReplace()
    {
        bool replaced = false;
        Dictionary<string, object?> result =
            _testTree.ToDiagnosticsNode().ToJsonMap(new TestDiagnosticsSerializationDelegate(
            includeProperties: true,
            propertyFilter: (nodes, owner) =>
            {
                if (replaced)
                {
                    return nodes;
                }
                replaced = true;
                return [new StringProperty("foo", "bar")];
            }));
        List<Dictionary<string, object?>> properties = JsonList(result, "properties");
        Assert.Equal(1, properties.Count);
        Assert.Equal("foo", properties.Single().GetValueOrDefault("name"));
    }

    [DebugOnlyFact(DisplayName = "Serialization filterChildren - sublist")]
    public void FilterChildrenSublist()
    {
        Dictionary<string, object?> result =
            _testTree.ToDiagnosticsNode().ToJsonMap(new TestDiagnosticsSerializationDelegate(
            subtreeDepth: 1,
            childFilter: (nodes, owner) => nodes.Where(node => node.GetProperties().Count == 0).ToList()));
        List<Dictionary<string, object?>> children = JsonList(result, "children");
        Assert.Equal(1, children.Count);
    }

    [DebugOnlyFact(DisplayName = "Serialization filterChildren - replace")]
    public void FilterChildrenReplace()
    {
        Dictionary<string, object?> result =
            _testTree.ToDiagnosticsNode().ToJsonMap(new TestDiagnosticsSerializationDelegate(
            subtreeDepth: 1,
            childFilter: (nodes, owner) => nodes.SelectMany(node => node.GetChildren()).ToList()));
        List<Dictionary<string, object?>> children = JsonList(result, "children");
        Assert.Equal(3, children.Count);
        Assert.Equal("child node B1", children[0].GetValueOrDefault("name"));
    }

    [DebugOnlyFact(DisplayName = "Serialization nodeTruncator")]
    public void NodeTruncator()
    {
        Dictionary<string, object?> result =
            _testTree.ToDiagnosticsNode().ToJsonMap(new TestDiagnosticsSerializationDelegate(
            subtreeDepth: 5,
            includeProperties: true,
            nodeTruncator: (nodes, owner) => nodes.Take(2).ToList()));
        List<Dictionary<string, object?>> children = JsonList(result, "children");
        Assert.Equal(3, children.Count);
        Assert.Equal(true, children[^1].GetValueOrDefault("truncated"));

        List<Dictionary<string, object?>> properties = JsonList(result, "properties");
        Assert.Equal(3, properties.Count);
        Assert.Equal(true, properties[^1].GetValueOrDefault("truncated"));
    }

    [DebugOnlyFact(DisplayName = "Serialization delegateForAddingNodes")]
    public void DelegateForAddingNodes()
    {
        Dictionary<string, object?> result =
            _testTree.ToDiagnosticsNode().ToJsonMap(new TestDiagnosticsSerializationDelegate(
            subtreeDepth: 5,
            includeProperties: true,
            nodeDelegator: (node, @delegate) => @delegate.CopyWith(includeProperties: false)));
        List<Dictionary<string, object?>> properties = JsonList(result, "properties");
        Assert.Equal(7, properties.Count);
        Assert.True(properties.All(property => !property.ContainsKey("properties")));

        List<Dictionary<string, object?>> children = JsonList(result, "children");
        Assert.Equal(3, children.Count);
        Assert.True(children.All(child => !child.ContainsKey("properties")));
    }

    private static List<Dictionary<string, object?>> JsonList(Dictionary<string, object?> json, string key) =>
        Assert.IsType<List<Dictionary<string, object?>>>(json[key]);

    private sealed class TestTree : DiagnosticableTree
    {
        public string Name { get; }

        public List<TestTree> Children { get; }

        public List<DiagnosticsNode> Properties { get; }

        public DiagnosticsTreeStyle? Style { get; }

        public TestTree(
            string name = "",
            DiagnosticsTreeStyle? style = null,
            List<TestTree>? children = null,
            List<DiagnosticsNode>? properties = null)
        {
            children ??= [];
            properties ??= [];
            Name = name;
            Style = style;
            Children = children;
            Properties = properties;
        }

        public override List<DiagnosticsNode> DebugDescribeChildren() =>
        [
            .. Children.Select(child => child.ToDiagnosticsNode(name: $"child {child.Name}", style: child.Style)),
        ];

        public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
        {
            base.DebugFillProperties(properties);
            if (Style != null)
            {
                properties.DefaultDiagnosticsTreeStyle = Style.Value;
            }

            this.Properties.ForEach(properties.Add);
        }
    }

    private sealed class TestDiagnosticsSerializationDelegate : DiagnosticsSerializationDelegate
    {
        public Dictionary<string, object?> AdditionalNodePropertiesMap { get; }

        public Func<List<DiagnosticsNode>, DiagnosticsNode, List<DiagnosticsNode>>? ChildFilter { get; }

        public Func<List<DiagnosticsNode>, DiagnosticsNode, List<DiagnosticsNode>>? PropertyFilter { get; }

        public Func<List<DiagnosticsNode>, DiagnosticsNode?, List<DiagnosticsNode>>? NodeTruncator { get; }

        public Func<DiagnosticsNode, TestDiagnosticsSerializationDelegate,
            DiagnosticsSerializationDelegate>? NodeDelegator { get; }

        public override bool IncludeProperties { get; }

        public override int SubtreeDepth { get; }

        public TestDiagnosticsSerializationDelegate(
            bool includeProperties = false,
            int subtreeDepth = 0,
            Dictionary<string, object?>? additionalNodePropertiesMap = null,
            Func<List<DiagnosticsNode>, DiagnosticsNode, List<DiagnosticsNode>>? childFilter = null,
            Func<List<DiagnosticsNode>, DiagnosticsNode, List<DiagnosticsNode>>? propertyFilter = null,
            Func<List<DiagnosticsNode>, DiagnosticsNode?, List<DiagnosticsNode>>? nodeTruncator = null,
            Func<DiagnosticsNode, TestDiagnosticsSerializationDelegate,
                DiagnosticsSerializationDelegate>? nodeDelegator =
                null)
        {
            additionalNodePropertiesMap ??= [];
            IncludeProperties = includeProperties;
            SubtreeDepth = subtreeDepth;
            AdditionalNodePropertiesMap = additionalNodePropertiesMap;
            ChildFilter = childFilter;
            PropertyFilter = propertyFilter;
            NodeTruncator = nodeTruncator;
            NodeDelegator = nodeDelegator;
        }

        public override IReadOnlyDictionary<string, object?> AdditionalNodeProperties(
            DiagnosticsNode node,
            bool fullDetails = true)
        {
            return AdditionalNodePropertiesMap;
        }

        public override DiagnosticsSerializationDelegate DelegateForNode(DiagnosticsNode node)
        {
            if (NodeDelegator != null)
            {
                return NodeDelegator!(node, this);
            }
            return SubtreeDepth > 0 ? CopyWith(subtreeDepth: SubtreeDepth - 1) : this;
        }

        public override bool ExpandPropertyValues => false;

        public override List<DiagnosticsNode> FilterChildren(List<DiagnosticsNode> nodes, DiagnosticsNode owner)
        {
            return ChildFilter?.Invoke(nodes, owner) ?? nodes;
        }

        public override List<DiagnosticsNode> FilterProperties(List<DiagnosticsNode> nodes, DiagnosticsNode owner)
        {
            return PropertyFilter?.Invoke(nodes, owner) ?? nodes;
        }

        public override List<DiagnosticsNode> TruncateNodesList(List<DiagnosticsNode> nodes, DiagnosticsNode? owner)
        {
            return NodeTruncator?.Invoke(nodes, owner) ?? nodes;
        }

        public override DiagnosticsSerializationDelegate CopyWith(
            int? subtreeDepth = null,
            bool? includeProperties = null)
        {
            return new TestDiagnosticsSerializationDelegate(
                includeProperties: includeProperties ?? this.IncludeProperties,
                subtreeDepth: subtreeDepth ?? this.SubtreeDepth,
                additionalNodePropertiesMap: AdditionalNodePropertiesMap,
                childFilter: ChildFilter,
                propertyFilter: PropertyFilter,
                nodeTruncator: NodeTruncator,
                nodeDelegator: NodeDelegator);
        }
    }
}
