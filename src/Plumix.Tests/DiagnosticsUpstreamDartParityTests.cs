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

// Dart parity source: flutter/packages/flutter/test/foundation/diagnostics_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class DiagnosticsUpstreamDartParityTests : UpstreamDartTestBase
{
    [DebugOnlyFact(DisplayName = "TreeDiagnosticsMixin control test")]
    public void TreeDiagnosticsMixinControlTest()
    {
        void GoldenStyleTest(
            string description,
            DiagnosticsTreeStyle? style = null,
            DiagnosticsTreeStyle? lastChildStyle = null,
            string golden = "")
        {
            var tree = new TestTree(
                children:
                [
                    new TestTree(name: "node A", style: style),
                    new TestTree(
                        name: "node B",
                        children:
                        [
                            new TestTree(name: "node B1", style: style),
                            new TestTree(name: "node B2", style: style),
                            new TestTree(name: "node B3", style: lastChildStyle ?? style),
                        ],
                        style: style),
                    new TestTree(name: "node C", style: lastChildStyle ?? style),
                ],
                style: lastChildStyle);
            Assert.Equal(
                golden,
                FrameworkDartTester.IgnoringHashCodes(tree.ToDiagnosticsNode(style: style).ToStringDeep()));
            ValidateNodeJsonSerialization(tree.ToDiagnosticsNode());
        }

        GoldenStyleTest(
            "dense",
            style: DiagnosticsTreeStyle.Dense,
            golden: "TestTree#00000\n"
                + "├child node A: TestTree#00000\n"
                + "├child node B: TestTree#00000\n"
                + "│├child node B1: TestTree#00000\n"
                + "│├child node B2: TestTree#00000\n"
                + "│└child node B3: TestTree#00000\n"
                + "└child node C: TestTree#00000\n");

        GoldenStyleTest(
            "sparse",
            style: DiagnosticsTreeStyle.Sparse,
            golden: "TestTree#00000\n"
                + " ├─child node A: TestTree#00000\n"
                + " ├─child node B: TestTree#00000\n"
                + " │ ├─child node B1: TestTree#00000\n"
                + " │ ├─child node B2: TestTree#00000\n"
                + " │ └─child node B3: TestTree#00000\n"
                + " └─child node C: TestTree#00000\n");

        GoldenStyleTest(
            "dashed",
            style: DiagnosticsTreeStyle.Offstage,
            golden: "TestTree#00000\n"
                + " ╎╌child node A: TestTree#00000\n"
                + " ╎╌child node B: TestTree#00000\n"
                + " ╎ ╎╌child node B1: TestTree#00000\n"
                + " ╎ ╎╌child node B2: TestTree#00000\n"
                + " ╎ └╌child node B3: TestTree#00000\n"
                + " └╌child node C: TestTree#00000\n");

        GoldenStyleTest(
            "leaf children",
            style: DiagnosticsTreeStyle.Sparse,
            lastChildStyle: DiagnosticsTreeStyle.Transition,
            golden: "TestTree#00000\n"
                + " ├─child node A: TestTree#00000\n"
                + " ├─child node B: TestTree#00000\n"
                + " │ ├─child node B1: TestTree#00000\n"
                + " │ ├─child node B2: TestTree#00000\n"
                + " │ ╘═╦══ child node B3 ═══\n"
                + " │   ║ TestTree#00000\n"
                + " │   ╚═══════════\n"
                + " ╘═╦══ child node C ═══\n"
                + "   ║ TestTree#00000\n"
                + "   ╚═══════════\n");

        GoldenStyleTest(
            "error children",
            style: DiagnosticsTreeStyle.Sparse,
            lastChildStyle: DiagnosticsTreeStyle.Error,
            golden: "TestTree#00000\n"
                + " ├─child node A: TestTree#00000\n"
                + " ├─child node B: TestTree#00000\n"
                + " │ ├─child node B1: TestTree#00000\n"
                + " │ ├─child node B2: TestTree#00000\n"
                + " │ ╘═╦══╡ CHILD NODE B3: TESTTREE#00000 "
                + "╞══════════════════════════════"
                + "═\n"
                + " │   ╚════════════════════════════"
                + "═══════════════════════════════"
                + "═══════\n"
                + " ╘═╦══╡ CHILD NODE C: TESTTREE#00000 "
                + "╞══════════════════════════════"
                + "══\n"
                + "   ╚═════════════════════════════"
                + "═══════════════════════════════"
                + "══════\n");

        // You would never really want to make everything a transition child like
        // this but you can and still get a readable tree.
        // The joint between single and double lines here is a bit clunky
        // but we could correct that if there is any real use for this style.
        GoldenStyleTest(
            "transition",
            style: DiagnosticsTreeStyle.Transition,
            golden: "TestTree#00000:\n"
                + "  ╞═╦══ child node A ═══\n"
                + "  │ ║ TestTree#00000\n"
                + "  │ ╚═══════════\n"
                + "  ╞═╦══ child node B ═══\n"
                + "  │ ║ TestTree#00000:\n"
                + "  │ ║   ╞═╦══ child node B1 ═══\n"
                + "  │ ║   │ ║ TestTree#00000\n"
                + "  │ ║   │ ╚═══════════\n"
                + "  │ ║   ╞═╦══ child node B2 ═══\n"
                + "  │ ║   │ ║ TestTree#00000\n"
                + "  │ ║   │ ╚═══════════\n"
                + "  │ ║   ╘═╦══ child node B3 ═══\n"
                + "  │ ║     ║ TestTree#00000\n"
                + "  │ ║     ╚═══════════\n"
                + "  │ ╚═══════════\n"
                + "  ╘═╦══ child node C ═══\n"
                + "    ║ TestTree#00000\n"
                + "    ╚═══════════\n");

        GoldenStyleTest(
            "error",
            style: DiagnosticsTreeStyle.Error,
            golden: "══╡ TESTTREE#00000 ╞═══════════════════════"
                + "══════════════════════\n"
                + "╞═╦══╡ CHILD NODE A: TESTTREE#00000 "
                + "╞══════════════════════════════"
                + "══\n"
                + "│ ╚═════════════════════════════"
                + "═══════════════════════════════"
                + "══════\n"
                + "╞═╦══╡ CHILD NODE B: TESTTREE#00000 "
                + "╞══════════════════════════════"
                + "══\n"
                + "│ ║ ╞═╦══╡ CHILD NODE B1: TESTTREE#00000 "
                + "╞══════════════════════════════"
                + "═\n"
                + "│ ║ │ ╚══════════════════════════"
                + "═══════════════════════════════"
                + "═════════\n"
                + "│ ║ ╞═╦══╡ CHILD NODE B2: TESTTREE#00000 "
                + "╞══════════════════════════════"
                + "═\n"
                + "│ ║ │ ╚══════════════════════════"
                + "═══════════════════════════════"
                + "═════════\n"
                + "│ ║ ╘═╦══╡ CHILD NODE B3: TESTTREE#00000 "
                + "╞══════════════════════════════"
                + "═\n"
                + "│ ║   ╚═══════════════════════════"
                + "═══════════════════════════════"
                + "════════\n"
                + "│ ╚═════════════════════════════"
                + "═══════════════════════════════"
                + "══════\n"
                + "╘═╦══╡ CHILD NODE C: TESTTREE#00000 "
                + "╞══════════════════════════════"
                + "══\n"
                + "  ╚══════════════════════════════"
                + "═══════════════════════════════"
                + "═════\n"
                + "═══════════════════════════════"
                + "═══════════════════════════════"
                + "═══\n");

        GoldenStyleTest(
            "whitespace",
            style: DiagnosticsTreeStyle.Whitespace,
            golden: "TestTree#00000:\n"
                + "  child node A: TestTree#00000\n"
                + "  child node B: TestTree#00000:\n"
                + "    child node B1: TestTree#00000\n"
                + "    child node B2: TestTree#00000\n"
                + "    child node B3: TestTree#00000\n"
                + "  child node C: TestTree#00000\n");

        // Single line mode does not display children.
        GoldenStyleTest("single line", style: DiagnosticsTreeStyle.SingleLine, golden: "TestTree#00000");
    }

    [DebugOnlyFact(DisplayName = "TreeDiagnosticsMixin tree with properties test")]
    public void TreeDiagnosticsMixinTreeWithPropertiesTest()
    {
        void GoldenStyleTest(
            string description,
            string golden,
            string? name = null,
            DiagnosticsTreeStyle? style = null,
            DiagnosticsTreeStyle? lastChildStyle = null,
            DiagnosticsTreeStyle propertyStyle = DiagnosticsTreeStyle.SingleLine)
        {
            var tree = new TestTree(
                properties:
                [
                    new StringProperty("stringProperty1", "value1", quoted: false, style: propertyStyle),
                    new DoubleProperty("doubleProperty1", 42.5, style: propertyStyle),
                    new DoubleProperty("roundedProperty", 1.0 / 3.0, style: propertyStyle),
                    new StringProperty(
                        "DO_NOT_SHOW",
                        "DO_NOT_SHOW",
                        level: DiagnosticLevel.Hidden,
                        quoted: false,
                        style: propertyStyle),
                    new DiagnosticsProperty<object>("DO_NOT_SHOW_NULL", null,
                        defaultValue: DiagnosticsDefaults.NullValue, style: propertyStyle),
                    new DiagnosticsProperty<object>("nullProperty", null, style: propertyStyle),
                    new StringProperty(
                        "node_type",
                        "<root node>",
                        showName: false,
                        quoted: false,
                        style: propertyStyle),
                ],
                children:
                [
                    new TestTree(name: "node A", style: style),
                    new TestTree(
                        name: "node B",
                        properties:
                        [
                            new StringProperty("p1", "v1", quoted: false, style: propertyStyle),
                            new StringProperty("p2", "v2", quoted: false, style: propertyStyle),
                        ],
                        children:
                        [
                            new TestTree(name: "node B1", style: style),
                            new TestTree(
                                name: "node B2",
                                properties:
                                [
                                    new StringProperty("property1", "value1", quoted: false, style: propertyStyle),
                                ],
                                style: style),
                            new TestTree(
                                name: "node B3",
                                properties:
                                [
                                    new StringProperty(
                                        "node_type",
                                        "<leaf node>",
                                        showName: false,
                                        quoted: false,
                                        style: propertyStyle),
                                    new IntProperty("foo", 42, style: propertyStyle),
                                ],
                                style: lastChildStyle ?? style),
                        ],
                        style: style),
                    new TestTree(
                        name: "node C",
                        properties:
                        [
                            new StringProperty(
                                "foo",
                                "multi\n" + "line\n" + "value!",
                                quoted: false,
                                style: propertyStyle),
                        ],
                        style: lastChildStyle ?? style),
                ],
                style: lastChildStyle);

            Assert.Equal(
                golden,
                FrameworkDartTester.IgnoringHashCodes(
                    tree.ToDiagnosticsNode(name: name, style: style).ToStringDeep()));
            ValidateNodeJsonSerialization(tree.ToDiagnosticsNode());
        }

        GoldenStyleTest(
            "sparse",
            style: DiagnosticsTreeStyle.Sparse,
            golden: "TestTree#00000\n"
                + " │ stringProperty1: value1\n"
                + " │ doubleProperty1: 42.5\n"
                + " │ roundedProperty: 0.3\n"
                + " │ nullProperty: null\n"
                + " │ <root node>\n"
                + " │\n"
                + " ├─child node A: TestTree#00000\n"
                + " ├─child node B: TestTree#00000\n"
                + " │ │ p1: v1\n"
                + " │ │ p2: v2\n"
                + " │ │\n"
                + " │ ├─child node B1: TestTree#00000\n"
                + " │ ├─child node B2: TestTree#00000\n"
                + " │ │   property1: value1\n"
                + " │ │\n"
                + " │ └─child node B3: TestTree#00000\n"
                + " │     <leaf node>\n"
                + " │     foo: 42\n"
                + " │\n"
                + " └─child node C: TestTree#00000\n"
                + "     foo:\n"
                + "       multi\n"
                + "       line\n"
                + "       value!\n");

        GoldenStyleTest(
            "sparse with indented single line properties",
            style: DiagnosticsTreeStyle.Sparse,
            propertyStyle: DiagnosticsTreeStyle.ErrorProperty,
            golden: "TestTree#00000\n"
                + " │ stringProperty1:\n"
                + " │   value1\n"
                + " │ doubleProperty1:\n"
                + " │   42.5\n"
                + " │ roundedProperty:\n"
                + " │   0.3\n"
                + " │ nullProperty:\n"
                + " │   null\n"
                + " │ <root node>\n"
                + " │\n"
                + " ├─child node A: TestTree#00000\n"
                + " ├─child node B: TestTree#00000\n"
                + " │ │ p1:\n"
                + " │ │   v1\n"
                + " │ │ p2:\n"
                + " │ │   v2\n"
                + " │ │\n"
                + " │ ├─child node B1: TestTree#00000\n"
                + " │ ├─child node B2: TestTree#00000\n"
                + " │ │   property1:\n"
                + " │ │     value1\n"
                + " │ │\n"
                + " │ └─child node B3: TestTree#00000\n"
                + " │     <leaf node>\n"
                + " │     foo:\n"
                + " │       42\n"
                + " │\n"
                + " └─child node C: TestTree#00000\n"
                + "     foo:\n"
                + "       multi\n"
                + "       line\n"
                + "       value!\n");

        GoldenStyleTest(
            "dense",
            style: DiagnosticsTreeStyle.Dense,
            golden: "TestTree#00000(stringProperty1: value1, doubleProperty1: 42.5, roundedProperty: 0.3, "
                + "nullProperty: null, <root node>)\n"
                + "├child node A: TestTree#00000\n"
                + "├child node B: TestTree#00000(p1: v1, p2: v2)\n"
                + "│├child node B1: TestTree#00000\n"
                + "│├child node B2: TestTree#00000(property1: value1)\n"
                + "│└child node B3: TestTree#00000(<leaf node>, foo: 42)\n"
                + "└child node C: TestTree#00000(foo: multi\\nline\\nvalue!)\n");

        GoldenStyleTest(
            "dashed",
            style: DiagnosticsTreeStyle.Offstage,
            golden: "TestTree#00000\n"
                + " │ stringProperty1: value1\n"
                + " │ doubleProperty1: 42.5\n"
                + " │ roundedProperty: 0.3\n"
                + " │ nullProperty: null\n"
                + " │ <root node>\n"
                + " │\n"
                + " ╎╌child node A: TestTree#00000\n"
                + " ╎╌child node B: TestTree#00000\n"
                + " ╎ │ p1: v1\n"
                + " ╎ │ p2: v2\n"
                + " ╎ │\n"
                + " ╎ ╎╌child node B1: TestTree#00000\n"
                + " ╎ ╎╌child node B2: TestTree#00000\n"
                + " ╎ ╎   property1: value1\n"
                + " ╎ ╎\n"
                + " ╎ └╌child node B3: TestTree#00000\n"
                + " ╎     <leaf node>\n"
                + " ╎     foo: 42\n"
                + " ╎\n"
                + " └╌child node C: TestTree#00000\n"
                + "     foo:\n"
                + "       multi\n"
                + "       line\n"
                + "       value!\n");

        GoldenStyleTest(
            "transition children",
            style: DiagnosticsTreeStyle.Sparse,
            lastChildStyle: DiagnosticsTreeStyle.Transition,
            golden: "TestTree#00000\n"
                + " │ stringProperty1: value1\n"
                + " │ doubleProperty1: 42.5\n"
                + " │ roundedProperty: 0.3\n"
                + " │ nullProperty: null\n"
                + " │ <root node>\n"
                + " │\n"
                + " ├─child node A: TestTree#00000\n"
                + " ├─child node B: TestTree#00000\n"
                + " │ │ p1: v1\n"
                + " │ │ p2: v2\n"
                + " │ │\n"
                + " │ ├─child node B1: TestTree#00000\n"
                + " │ ├─child node B2: TestTree#00000\n"
                + " │ │   property1: value1\n"
                + " │ │\n"
                + " │ ╘═╦══ child node B3 ═══\n"
                + " │   ║ TestTree#00000:\n"
                + " │   ║   <leaf node>\n"
                + " │   ║   foo: 42\n"
                + " │   ╚═══════════\n"
                + " ╘═╦══ child node C ═══\n"
                + "   ║ TestTree#00000:\n"
                + "   ║   foo:\n"
                + "   ║     multi\n"
                + "   ║     line\n"
                + "   ║     value!\n"
                + "   ╚═══════════\n");

        GoldenStyleTest(
            "error children",
            style: DiagnosticsTreeStyle.Sparse,
            lastChildStyle: DiagnosticsTreeStyle.Error,
            golden: "TestTree#00000\n"
                + " │ stringProperty1: value1\n"
                + " │ doubleProperty1: 42.5\n"
                + " │ roundedProperty: 0.3\n"
                + " │ nullProperty: null\n"
                + " │ <root node>\n"
                + " │\n"
                + " ├─child node A: TestTree#00000\n"
                + " ├─child node B: TestTree#00000\n"
                + " │ │ p1: v1\n"
                + " │ │ p2: v2\n"
                + " │ │\n"
                + " │ ├─child node B1: TestTree#00000\n"
                + " │ ├─child node B2: TestTree#00000\n"
                + " │ │   property1: value1\n"
                + " │ │\n"
                + " │ ╘═╦══╡ CHILD NODE B3: TESTTREE#00000 "
                + "╞══════════════════════════════"
                + "═\n"
                + " │   ║ <leaf node>\n"
                + " │   ║ foo: 42\n"
                + " │   ╚════════════════════════════"
                + "═══════════════════════════════"
                + "═══════\n"
                + " ╘═╦══╡ CHILD NODE C: TESTTREE#00000 "
                + "╞══════════════════════════════"
                + "══\n"
                + "   ║ foo:\n"
                + "   ║   multi\n"
                + "   ║   line\n"
                + "   ║   value!\n"
                + "   ╚═════════════════════════════"
                + "═══════════════════════════════"
                + "══════\n");

        // You would never really want to make everything a transition child like
        // this but you can and still get a readable tree.
        GoldenStyleTest(
            "transition",
            style: DiagnosticsTreeStyle.Transition,
            golden: "TestTree#00000:\n"
                + "  stringProperty1: value1\n"
                + "  doubleProperty1: 42.5\n"
                + "  roundedProperty: 0.3\n"
                + "  nullProperty: null\n"
                + "  <root node>\n"
                + "  ╞═╦══ child node A ═══\n"
                + "  │ ║ TestTree#00000\n"
                + "  │ ╚═══════════\n"
                + "  ╞═╦══ child node B ═══\n"
                + "  │ ║ TestTree#00000:\n"
                + "  │ ║   p1: v1\n"
                + "  │ ║   p2: v2\n"
                + "  │ ║   ╞═╦══ child node B1 ═══\n"
                + "  │ ║   │ ║ TestTree#00000\n"
                + "  │ ║   │ ╚═══════════\n"
                + "  │ ║   ╞═╦══ child node B2 ═══\n"
                + "  │ ║   │ ║ TestTree#00000:\n"
                + "  │ ║   │ ║   property1: value1\n"
                + "  │ ║   │ ╚═══════════\n"
                + "  │ ║   ╘═╦══ child node B3 ═══\n"
                + "  │ ║     ║ TestTree#00000:\n"
                + "  │ ║     ║   <leaf node>\n"
                + "  │ ║     ║   foo: 42\n"
                + "  │ ║     ╚═══════════\n"
                + "  │ ╚═══════════\n"
                + "  ╘═╦══ child node C ═══\n"
                + "    ║ TestTree#00000:\n"
                + "    ║   foo:\n"
                + "    ║     multi\n"
                + "    ║     line\n"
                + "    ║     value!\n"
                + "    ╚═══════════\n");

        GoldenStyleTest(
            "whitespace",
            style: DiagnosticsTreeStyle.Whitespace,
            golden: "TestTree#00000:\n"
                + "  stringProperty1: value1\n"
                + "  doubleProperty1: 42.5\n"
                + "  roundedProperty: 0.3\n"
                + "  nullProperty: null\n"
                + "  <root node>\n"
                + "  child node A: TestTree#00000\n"
                + "  child node B: TestTree#00000:\n"
                + "    p1: v1\n"
                + "    p2: v2\n"
                + "    child node B1: TestTree#00000\n"
                + "    child node B2: TestTree#00000:\n"
                + "      property1: value1\n"
                + "    child node B3: TestTree#00000:\n"
                + "      <leaf node>\n"
                + "      foo: 42\n"
                + "  child node C: TestTree#00000:\n"
                + "    foo:\n"
                + "      multi\n"
                + "      line\n"
                + "      value!\n");

        GoldenStyleTest(
            "flat",
            style: DiagnosticsTreeStyle.Flat,
            golden: "TestTree#00000:\n"
                + "stringProperty1: value1\n"
                + "doubleProperty1: 42.5\n"
                + "roundedProperty: 0.3\n"
                + "nullProperty: null\n"
                + "<root node>\n"
                + "child node A: TestTree#00000\n"
                + "child node B: TestTree#00000:\n"
                + "p1: v1\n"
                + "p2: v2\n"
                + "child node B1: TestTree#00000\n"
                + "child node B2: TestTree#00000:\n"
                + "property1: value1\n"
                + "child node B3: TestTree#00000:\n"
                + "<leaf node>\n"
                + "foo: 42\n"
                + "child node C: TestTree#00000:\n"
                + "foo:\n"
                + "  multi\n"
                + "  line\n"
                + "  value!\n");
        // Single line mode does not display children.
        GoldenStyleTest(
            "single line",
            style: DiagnosticsTreeStyle.SingleLine,
            golden: "TestTree#00000(stringProperty1: value1, doubleProperty1: 42.5, roundedProperty: 0.3, "
                + "nullProperty: null, <root node>)");

        GoldenStyleTest(
            "single line",
            name: "some name",
            style: DiagnosticsTreeStyle.SingleLine,
            golden: "some name: TestTree#00000(stringProperty1: value1, doubleProperty1: 42.5, roundedProperty: 0.3, "
                + "nullProperty: null, <root node>)");

        // No name so we don't indent.
        GoldenStyleTest(
            "indented single line",
            style: DiagnosticsTreeStyle.ErrorProperty,
            golden: "TestTree#00000(stringProperty1: value1, doubleProperty1: 42.5, roundedProperty: 0.3, "
                + "nullProperty: null, <root node>)\n");

        GoldenStyleTest(
            "indented single line",
            name: "some name",
            style: DiagnosticsTreeStyle.ErrorProperty,
            golden: "some name:\n"
                + "  TestTree#00000(stringProperty1: value1, doubleProperty1: 42.5, roundedProperty: 0.3, "
                + "nullProperty: null, <root node>)\n");

        // TODO(jacobr): this is an ugly test case.
        // There isn't anything interesting for this case as the children look the
        // same with and without children. Only difference is the odd and
        // undesirable density of B3 being right next to node C.
        GoldenStyleTest(
            "single line last child",
            style: DiagnosticsTreeStyle.Sparse,
            lastChildStyle: DiagnosticsTreeStyle.SingleLine,
            golden: "TestTree#00000\n"
                + " │ stringProperty1: value1\n"
                + " │ doubleProperty1: 42.5\n"
                + " │ roundedProperty: 0.3\n"
                + " │ nullProperty: null\n"
                + " │ <root node>\n"
                + " │\n"
                + " ├─child node A: TestTree#00000\n"
                + " ├─child node B: TestTree#00000\n"
                + " │ │ p1: v1\n"
                + " │ │ p2: v2\n"
                + " │ │\n"
                + " │ ├─child node B1: TestTree#00000\n"
                + " │ ├─child node B2: TestTree#00000\n"
                + " │ │   property1: value1\n"
                + " │ │\n"
                + " │ └─child node B3: TestTree#00000(<leaf node>, foo: 42)\n"
                + " └─child node C: TestTree#00000(foo: multi\\nline\\nvalue!)\n");

        // TODO(jacobr): this is an ugly test case.
        // There isn't anything interesting for this case as the children look the
        // same with and without children. Only difference is the odd and
        // undesirable density of B3 being right next to node C.
        // Typically header lines should not be places as leaves in the tree and
        // should instead be places in front of other nodes that they
        // function as a header for.
        GoldenStyleTest(
            "indented single line last child",
            style: DiagnosticsTreeStyle.Sparse,
            lastChildStyle: DiagnosticsTreeStyle.ErrorProperty,
            golden: "TestTree#00000\n"
                + " │ stringProperty1: value1\n"
                + " │ doubleProperty1: 42.5\n"
                + " │ roundedProperty: 0.3\n"
                + " │ nullProperty: null\n"
                + " │ <root node>\n"
                + " │\n"
                + " ├─child node A: TestTree#00000\n"
                + " ├─child node B: TestTree#00000\n"
                + " │ │ p1: v1\n"
                + " │ │ p2: v2\n"
                + " │ │\n"
                + " │ ├─child node B1: TestTree#00000\n"
                + " │ ├─child node B2: TestTree#00000\n"
                + " │ │   property1: value1\n"
                + " │ │\n"
                + " │ └─child node B3:\n"
                + " │     TestTree#00000(<leaf node>, foo: 42)\n"
                + " └─child node C:\n"
                + "     TestTree#00000(foo: multi\\nline\\nvalue!)\n");
    }

    [DebugOnlyFact(DisplayName = "bool property test")]
    public void BoolPropertyTest()
    {
        var trueProperty = new DiagnosticsProperty<bool?>("name", true);
        var falseProperty = new DiagnosticsProperty<bool?>("name", false);
        Assert.Equal("name: true", trueProperty.ToString());
        Assert.False(trueProperty.IsFiltered(DiagnosticLevel.Info));
        Assert.Equal(true, trueProperty.Value);
        Assert.Equal("name: false", falseProperty.ToString());
        Assert.Equal(false, falseProperty.Value);
        Assert.False(falseProperty.IsFiltered(DiagnosticLevel.Info));
        ValidatePropertyJsonSerialization(trueProperty);
        ValidatePropertyJsonSerialization(falseProperty);
        var truthyProperty = new DiagnosticsProperty<bool?>("name", true, description: "truthy");
        Assert.Equal("name: truthy", truthyProperty.ToString());
        ValidatePropertyJsonSerialization(truthyProperty);
        Assert.Equal("true", new DiagnosticsProperty<bool?>("name", true, showName: false).ToString());

        Assert.False(new DiagnosticsProperty<bool?>("name", null).IsFiltered(DiagnosticLevel.Info));
        Assert.True(new DiagnosticsProperty<bool?>("name", true, level: DiagnosticLevel.Hidden).IsFiltered(
            DiagnosticLevel.Info));
        Assert.True(new DiagnosticsProperty<bool?>("name", null, defaultValue: DiagnosticsDefaults.NullValue)
            .IsFiltered(DiagnosticLevel.Info));
        var missingBool = new DiagnosticsProperty<bool?>("name", null, ifNull: "missing");
        Assert.Equal("name: missing", missingBool.ToString());
        ValidatePropertyJsonSerialization(missingBool);
    }

    [DebugOnlyFact(DisplayName = "property with tooltip test")]
    public void PropertyWithTooltipTest()
    {
        var withTooltip = new DiagnosticsProperty<string>("name", "value", tooltip: "tooltip");
        Assert.Equal("name: value (tooltip)", withTooltip.ToString());
        Assert.Equal("value", withTooltip.Value);
        Assert.False(withTooltip.IsFiltered(DiagnosticLevel.Fine));
        ValidatePropertyJsonSerialization(withTooltip);
    }

    [DebugOnlyFact(DisplayName = "double.infinity serialization test")]
    public void DoubleInfinitySerializationTest()
    {
        var infProperty1 = new DoubleProperty("double1", double.PositiveInfinity);
        ValidateDoublePropertyJsonSerialization(infProperty1);
        Assert.Equal("double1: Infinity", infProperty1.ToString());

        var infProperty2 = new DoubleProperty("double2", double.NegativeInfinity);
        ValidateDoublePropertyJsonSerialization(infProperty2);
        Assert.Equal("double2: -Infinity", infProperty2.ToString());
    }

    [DebugOnlyFact(DisplayName = "callback property test")]
    public void CallbackPropertyTest()
    {
        void OnClick()
        {
        }
        var present = new ObjectFlagProperty<Action>("onClick", OnClick, ifPresent: "clickable");
        var missing = new ObjectFlagProperty<Action>("onClick", null, ifPresent: "clickable");

        Assert.Equal("clickable", present.ToString());
        Assert.False(present.IsFiltered(DiagnosticLevel.Info));
        Assert.Equal((Action)OnClick, present.Value);
        ValidateObjectFlagPropertyJsonSerialization(present);
        Assert.Equal("onClick: null", missing.ToString());
        Assert.True(missing.IsFiltered(DiagnosticLevel.Fine));
        ValidateObjectFlagPropertyJsonSerialization(missing);
    }

    [DebugOnlyFact(DisplayName = "missing callback property test")]
    public void MissingCallbackPropertyTest()
    {
        void OnClick()
        {
        }

        var present = new ObjectFlagProperty<Action>("onClick", OnClick, ifNull: "disabled");
        var missing = new ObjectFlagProperty<Action>("onClick", null, ifNull: "disabled");

        // Dart describes the function as "Closure: () => void"; a C# delegate has no signature to print.
        Assert.Equal("onClick: Instance of 'Action'", present.ToString());
        Assert.True(present.IsFiltered(DiagnosticLevel.Fine));
        Assert.Equal((Action)OnClick, present.Value);
        Assert.Equal("disabled", missing.ToString());
        Assert.False(missing.IsFiltered(DiagnosticLevel.Info));
        ValidateObjectFlagPropertyJsonSerialization(present);
        ValidateObjectFlagPropertyJsonSerialization(missing);
    }

    [DebugOnlyFact(DisplayName = "describe bool property")]
    public void DescribeBoolProperty()
    {
        var yes = new FlagProperty("name", value: true, ifTrue: "YES", ifFalse: "NO", showName: true);
        var no = new FlagProperty("name", value: false, ifTrue: "YES", ifFalse: "NO", showName: true);
        Assert.Equal("name: YES", yes.ToString());
        Assert.Equal(DiagnosticLevel.Info, yes.Level);
        Assert.Equal(true, yes.Value);
        ValidateFlagPropertyJsonSerialization(yes);
        Assert.Equal("name: NO", no.ToString());
        Assert.Equal(DiagnosticLevel.Info, no.Level);
        Assert.Equal(false, no.Value);
        ValidateFlagPropertyJsonSerialization(no);

        Assert.Equal("YES", new FlagProperty("name", value: true, ifTrue: "YES", ifFalse: "NO").ToString());

        Assert.Equal("NO", new FlagProperty("name", value: false, ifTrue: "YES", ifFalse: "NO").ToString());

        Assert.Equal(
            DiagnosticLevel.Hidden,
            new FlagProperty(
                "name",
                value: true,
                ifTrue: "YES",
                ifFalse: "NO",
                level: DiagnosticLevel.Hidden,
                showName: true).Level);
    }

    [DebugOnlyFact(DisplayName = "color property test")]
    public void ColorPropertyTest()
    {
        // Add more tests if colorProperty becomes more than a wrapper around
        // objectProperty.
        var color = Color.FromARGB(255, 255, 255, 255);
        var simple = new DiagnosticsProperty<Color>("name", color);
        ValidatePropertyJsonSerialization(simple);
        Assert.False(simple.IsFiltered(DiagnosticLevel.Info));
        Assert.Equal(color, simple.Value);
        Assert.Equal(typeof(Color), simple.PropertyType);
        Assert.Equal($"name: {new Color(0xffffffff)}", simple.ToString());
        ValidatePropertyJsonSerialization(simple);
    }

    [DebugOnlyFact(DisplayName = "Stack trace test")]
    public void StackTraceTest()
    {
        string stack = "#0      someMethod  (file:///diagnostics_test.dart:42:19)\n"
            + "#1      someMethod2  (file:///diagnostics_test.dart:12:3)\n"
            + "#2      someMethod3  (file:///foo.dart:4:1)\n";

        Assert.Equal(
            "Stack trace:\n"
                + "#0      someMethod  (file:///diagnostics_test.dart:42:19)\n"
                + "#1      someMethod2  (file:///diagnostics_test.dart:12:3)\n"
                + "#2      someMethod3  (file:///foo.dart:4:1)\n",
            FrameworkDartTester.IgnoringHashCodes(new DiagnosticsStackTrace("Stack trace", stack).ToStringDeep()));

        Assert.Equal(
            "-- callback 2 --\n"
                + "#0      someMethod  (file:///diagnostics_test.dart:42:19)\n"
                + "#1      someMethod2  (file:///diagnostics_test.dart:12:3)\n"
                + "#2      someMethod3  (file:///foo.dart:4:1)\n",
            FrameworkDartTester.IgnoringHashCodes(
                new DiagnosticsStackTrace("-- callback 2 --", stack, showSeparator: false).ToStringDeep()));
    }

    [DebugOnlyFact(DisplayName = "error message style wrap test")]
    public void ErrorMessageStyleWrapTest()
    {
        // This tests wrapping of properties with styles typical for error messages.
        DiagnosticsNode CreateTreeWithWrappingNodes(
            DiagnosticsTreeStyle propertyStyle,
            DiagnosticsTreeStyle? rootStyle = null)
        {
            return new TestTree(
                name: "Test tree",
                properties:
                [
                    DiagnosticsNode.Message("--- example property at max length --", style: propertyStyle),
                    DiagnosticsNode.Message(
                        "This is a very long message that must wrap as it cannot fit on one line. "
                            + "This is a very long message that must wrap as it cannot fit on one line. "
                            + "This is a very long message that must wrap as it cannot fit on one line.",
                        style: propertyStyle),
                    DiagnosticsNode.Message("--- example property at max length --", style: propertyStyle),
                    new DiagnosticsProperty<string>(
                        null,
                        "Message that is not allowed to wrap even though it is very long. Message that is not "
                            + "allowed to wrap even though it is very long. Message that is not allowed to wrap "
                            + "even though it is very long. Message that is not allowed to wrap.",
                        allowWrap: false),
                    DiagnosticsNode.Message("--- example property at max length --", style: propertyStyle),
                    DiagnosticsNode.Message(
                        "This property has a very long property name that will be allowed to wrap unlike most "
                            + "property names. This property has a very long property name that will be allowed to "
                            + "wrap unlike most property names:\n"
                            + "  http://someverylongurl.com/that-might-be-tempting-to-wrap-even-though-it-is-a-ur"
                            + "l-so-should-not-wrap.html",
                        style: propertyStyle),
                    DiagnosticsNode.Message(
                        "This property has a very long property name that will be allowed to wrap unlike most "
                            + "property names. This property has a very long property name that will be allowed to "
                            + "wrap unlike most property names:\n"
                            + "  https://goo.gl/",
                        style: propertyStyle),
                    DiagnosticsNode.Message(
                        "Click on the following url:\n"
                            + "  http://someverylongurl.com/that-might-be-tempting-to-wrap-even-though-it-is-a-ur"
                            + "l-so-should-not-wrap.html",
                        style: propertyStyle),
                    DiagnosticsNode.Message("Click on the following url\n" + "  https://goo.gl/", style: propertyStyle),
                    DiagnosticsNode.Message("--- example property at max length --", style: propertyStyle),
                    new DiagnosticsProperty<string>(
                        "multi-line value",
                        "[1.0, 0.0, 0.0, 0.0]\n"
                            + "[1.0, 1.0, 0.0, 0.0]\n"
                            + "[1.0, 0.0, 1.0, 0.0]\n"
                            + "[1.0, 0.0, 0.0, 1.0]\n",
                        style: propertyStyle),
                    DiagnosticsNode.Message("--- example property at max length --", style: propertyStyle),
                    new DiagnosticsProperty<string>(
                        "This property has a very long property name that will be allowed to wrap unlike most "
                            + "property names. This property has a very long property name that will be allowed to "
                            + "wrap unlike most property names",
                        "This is a very long message that must wrap as it cannot fit on one line. "
                            + "This is a very long message that must wrap as it cannot fit on one line. "
                            + "This is a very long message that must wrap as it cannot fit on one line.",
                        style: propertyStyle),
                    DiagnosticsNode.Message("--- example property at max length --", style: propertyStyle),
                    new DiagnosticsProperty<string>(
                        "This property has a very long property name that will be allowed to wrap unlike most "
                            + "property names. This property has a very long property name that will be allowed to "
                            + "wrap unlike most property names",
                        "[1.0, 0.0, 0.0, 0.0]\n"
                            + "[1.0, 1.0, 0.0, 0.0]\n"
                            + "[1.0, 0.0, 1.0, 0.0]\n"
                            + "[1.0, 0.0, 0.0, 1.0]\n",
                        style: propertyStyle),
                    DiagnosticsNode.Message("--- example property at max length --", style: propertyStyle),
                    new MessageProperty(
                        "diagnosis",
                        "insufficient data to draw conclusion (less than five repaints)",
                        style: propertyStyle),
                ]).ToDiagnosticsNode(style: rootStyle);
        }

        var renderer = new TextTreeRenderer(wrapWidth: 40, wrapWidthProperties: 40);
        Assert.Equal(
            "══╡ TESTTREE#00000 ╞════════════════════\n"
                + "--- example property at max length --\n"
                + "This is a very long message that must\n"
                + "wrap as it cannot fit on one line. This\n"
                + "is a very long message that must wrap as\n"
                + "it cannot fit on one line. This is a\n"
                + "very long message that must wrap as it\n"
                + "cannot fit on one line.\n"
                + "--- example property at max length --\n"
                + "Message that is not allowed to wrap even though it is very long. Message that is not allowed to "
                + "wrap even though it is very long. Message that is not allowed to wrap even though it is very "
                + "long. Message that is not allowed to wrap.\n"
                + "--- example property at max length --\n"
                + "This property has a very long property\n"
                + "name that will be allowed to wrap unlike\n"
                + "most property names. This property has a\n"
                + "very long property name that will be\n"
                + "allowed to wrap unlike most property\n"
                + "names:\n"
                + "  http://someverylongurl.com/that-might-be-tempting-to-wrap-even-though-it-is-a-url-so-should-n"
                + "ot-wrap.html\n"
                + "This property has a very long property\n"
                + "name that will be allowed to wrap unlike\n"
                + "most property names. This property has a\n"
                + "very long property name that will be\n"
                + "allowed to wrap unlike most property\n"
                + "names:\n"
                + "  https://goo.gl/\n"
                + "Click on the following url:\n"
                + "  http://someverylongurl.com/that-might-be-tempting-to-wrap-even-though-it-is-a-url-so-should-n"
                + "ot-wrap.html\n"
                + "Click on the following url\n"
                + "  https://goo.gl/\n"
                + "--- example property at max length --\n"
                + "multi-line value:\n"
                + "  [1.0, 0.0, 0.0, 0.0]\n"
                + "  [1.0, 1.0, 0.0, 0.0]\n"
                + "  [1.0, 0.0, 1.0, 0.0]\n"
                + "  [1.0, 0.0, 0.0, 1.0]\n"
                + "--- example property at max length --\n"
                + "This property has a very long property\n"
                + "name that will be allowed to wrap unlike\n"
                + "most property names. This property has a\n"
                + "very long property name that will be\n"
                + "allowed to wrap unlike most property\n"
                + "names:\n"
                + "  This is a very long message that must\n"
                + "  wrap as it cannot fit on one line.\n"
                + "  This is a very long message that must\n"
                + "  wrap as it cannot fit on one line.\n"
                + "  This is a very long message that must\n"
                + "  wrap as it cannot fit on one line.\n"
                + "--- example property at max length --\n"
                + "This property has a very long property\n"
                + "name that will be allowed to wrap unlike\n"
                + "most property names. This property has a\n"
                + "very long property name that will be\n"
                + "allowed to wrap unlike most property\n"
                + "names:\n"
                + "  [1.0, 0.0, 0.0, 0.0]\n"
                + "  [1.0, 1.0, 0.0, 0.0]\n"
                + "  [1.0, 0.0, 1.0, 0.0]\n"
                + "  [1.0, 0.0, 0.0, 1.0]\n"
                + "--- example property at max length --\n"
                + "diagnosis: insufficient data to draw\n"
                + "  conclusion (less than five repaints)\n"
                + "═══════════════════════════════"
                + "═════════\n",
            FrameworkDartTester.IgnoringHashCodes(renderer.Render(CreateTreeWithWrappingNodes(
                rootStyle: DiagnosticsTreeStyle.Error,
                propertyStyle: DiagnosticsTreeStyle.SingleLine))));

        // This output looks ugly but verifies that no indentation on word wrap
        // leaks in if the style is flat.
        Assert.Equal(
            "TestTree#00000\n"
                + "   --- example property at max length --\n"
                + "   This is a very long message that must\n"
                + "   wrap as it cannot fit on one line. This\n"
                + "   is a very long message that must wrap as\n"
                + "   it cannot fit on one line. This is a\n"
                + "   very long message that must wrap as it\n"
                + "   cannot fit on one line.\n"
                + "   --- example property at max length --\n"
                + "   Message that is not allowed to wrap even though it is very long. Message that is not allowed "
                + "to wrap even though it is very long. Message that is not allowed to wrap even though it is very "
                + "long. Message that is not allowed to wrap.\n"
                + "   --- example property at max length --\n"
                + "   This property has a very long property\n"
                + "   name that will be allowed to wrap unlike\n"
                + "   most property names. This property has a\n"
                + "   very long property name that will be\n"
                + "   allowed to wrap unlike most property\n"
                + "   names:\n"
                + "     http://someverylongurl.com/that-might-be-tempting-to-wrap-even-though-it-is-a-url-so-shoul"
                + "d-not-wrap.html\n"
                + "   This property has a very long property\n"
                + "   name that will be allowed to wrap unlike\n"
                + "   most property names. This property has a\n"
                + "   very long property name that will be\n"
                + "   allowed to wrap unlike most property\n"
                + "   names:\n"
                + "     https://goo.gl/\n"
                + "   Click on the following url:\n"
                + "     http://someverylongurl.com/that-might-be-tempting-to-wrap-even-though-it-is-a-url-so-shoul"
                + "d-not-wrap.html\n"
                + "   Click on the following url\n"
                + "     https://goo.gl/\n"
                + "   --- example property at max length --\n"
                + "   multi-line value:\n"
                + "   [1.0, 0.0, 0.0, 0.0]\n"
                + "   [1.0, 1.0, 0.0, 0.0]\n"
                + "   [1.0, 0.0, 1.0, 0.0]\n"
                + "   [1.0, 0.0, 0.0, 1.0]\n"
                + "   --- example property at max length --\n"
                + "   This property has a very long property\n"
                + "   name that will be allowed to wrap unlike\n"
                + "   most property names. This property has a\n"
                + "   very long property name that will be\n"
                + "   allowed to wrap unlike most property\n"
                + "   names:\n"
                + "   This is a very long message that must\n"
                + "   wrap as it cannot fit on one line. This\n"
                + "   is a very long message that must wrap as\n"
                + "   it cannot fit on one line. This is a\n"
                + "   very long message that must wrap as it\n"
                + "   cannot fit on one line.\n"
                + "   --- example property at max length --\n"
                + "   This property has a very long property\n"
                + "   name that will be allowed to wrap unlike\n"
                + "   most property names. This property has a\n"
                + "   very long property name that will be\n"
                + "   allowed to wrap unlike most property\n"
                + "   names:\n"
                + "   [1.0, 0.0, 0.0, 0.0]\n"
                + "   [1.0, 1.0, 0.0, 0.0]\n"
                + "   [1.0, 0.0, 1.0, 0.0]\n"
                + "   [1.0, 0.0, 0.0, 1.0]\n"
                + "   --- example property at max length --\n"
                + "   diagnosis: insufficient data to draw\n"
                + "   conclusion (less than five repaints)\n",
            FrameworkDartTester.IgnoringHashCodes(renderer.Render(CreateTreeWithWrappingNodes(
                rootStyle: DiagnosticsTreeStyle.Sparse,
                propertyStyle: DiagnosticsTreeStyle.Flat))));

        // This case matches the styles that should generally be used for error
        // messages
        Assert.Equal(
            "══╡ TESTTREE#00000 ╞════════════════════\n"
                + "--- example property at max length --\n"
                + "This is a very long message that must\n"
                + "wrap as it cannot fit on one line. This\n"
                + "is a very long message that must wrap as\n"
                + "it cannot fit on one line. This is a\n"
                + "very long message that must wrap as it\n"
                + "cannot fit on one line.\n"
                + "--- example property at max length --\n"
                + "Message that is not allowed to wrap even though it is very long. Message that is not allowed to "
                + "wrap even though it is very long. Message that is not allowed to wrap even though it is very "
                + "long. Message that is not allowed to wrap.\n"
                + "--- example property at max length --\n"
                + "This property has a very long property\n"
                + "name that will be allowed to wrap unlike\n"
                + "most property names. This property has a\n"
                + "very long property name that will be\n"
                + "allowed to wrap unlike most property\n"
                + "names:\n"
                + "  http://someverylongurl.com/that-might-be-tempting-to-wrap-even-though-it-is-a-url-so-should-n"
                + "ot-wrap.html\n"
                + "This property has a very long property\n"
                + "name that will be allowed to wrap unlike\n"
                + "most property names. This property has a\n"
                + "very long property name that will be\n"
                + "allowed to wrap unlike most property\n"
                + "names:\n"
                + "  https://goo.gl/\n"
                + "Click on the following url:\n"
                + "  http://someverylongurl.com/that-might-be-tempting-to-wrap-even-though-it-is-a-url-so-should-n"
                + "ot-wrap.html\n"
                + "Click on the following url\n"
                + "  https://goo.gl/\n"
                + "--- example property at max length --\n"
                + "multi-line value:\n"
                + "  [1.0, 0.0, 0.0, 0.0]\n"
                + "  [1.0, 1.0, 0.0, 0.0]\n"
                + "  [1.0, 0.0, 1.0, 0.0]\n"
                + "  [1.0, 0.0, 0.0, 1.0]\n"
                + "--- example property at max length --\n"
                + "This property has a very long property\n"
                + "name that will be allowed to wrap unlike\n"
                + "most property names. This property has a\n"
                + "very long property name that will be\n"
                + "allowed to wrap unlike most property\n"
                + "names:\n"
                + "  This is a very long message that must\n"
                + "  wrap as it cannot fit on one line.\n"
                + "  This is a very long message that must\n"
                + "  wrap as it cannot fit on one line.\n"
                + "  This is a very long message that must\n"
                + "  wrap as it cannot fit on one line.\n"
                + "--- example property at max length --\n"
                + "This property has a very long property\n"
                + "name that will be allowed to wrap unlike\n"
                + "most property names. This property has a\n"
                + "very long property name that will be\n"
                + "allowed to wrap unlike most property\n"
                + "names:\n"
                + "  [1.0, 0.0, 0.0, 0.0]\n"
                + "  [1.0, 1.0, 0.0, 0.0]\n"
                + "  [1.0, 0.0, 1.0, 0.0]\n"
                + "  [1.0, 0.0, 0.0, 1.0]\n"
                + "--- example property at max length --\n"
                + "diagnosis:\n"
                + "  insufficient data to draw conclusion\n"
                + "  (less than five repaints)\n"
                + "═══════════════════════════════"
                + "═════════\n",
            FrameworkDartTester.IgnoringHashCodes(renderer.Render(CreateTreeWithWrappingNodes(
                rootStyle: DiagnosticsTreeStyle.Error,
                propertyStyle: DiagnosticsTreeStyle.ErrorProperty))));
    }

    [DebugOnlyFact(DisplayName = "DiagnosticsProperty for basic types has value in json")]
    public void DiagnosticsPropertyForBasicTypesHasValueInJson()
    {
        var intProperty = new DiagnosticsProperty<int?>("int1", 10);
        Dictionary<string, object?> json = SimulateJsonSerialization(intProperty);
        Assert.Equal("int1", json.GetValueOrDefault("name"));
        Assert.Equal(10, json.GetValueOrDefault("value"));

        intProperty = new IntProperty("int2", 20);
        json = SimulateJsonSerialization(intProperty);
        Assert.Equal("int2", json.GetValueOrDefault("name"));
        Assert.Equal(20, json.GetValueOrDefault("value"));

        var doubleProperty = new DiagnosticsProperty<double?>("double", 33.3);
        json = SimulateJsonSerialization(doubleProperty);
        Assert.Equal("double", json.GetValueOrDefault("name"));
        Assert.Equal(33.3, json.GetValueOrDefault("value"));

        doubleProperty = new DoubleProperty("double2", 33.3);
        json = SimulateJsonSerialization(doubleProperty);
        Assert.Equal("double2", json.GetValueOrDefault("name"));
        Assert.Equal(33.3, json.GetValueOrDefault("value"));

        var boolProperty = new DiagnosticsProperty<bool?>("bool", true);
        json = SimulateJsonSerialization(boolProperty);
        Assert.Equal("bool", json.GetValueOrDefault("name"));
        Assert.Equal(true, json.GetValueOrDefault("value"));

        var stringProperty = new DiagnosticsProperty<string>("string1", "hello");
        json = SimulateJsonSerialization(stringProperty);
        Assert.Equal("string1", json.GetValueOrDefault("name"));
        Assert.Equal("hello", json.GetValueOrDefault("value"));

        stringProperty = new StringProperty("string2", "world");
        json = SimulateJsonSerialization(stringProperty);
        Assert.Equal("string2", json.GetValueOrDefault("name"));
        Assert.Equal("world", json.GetValueOrDefault("value"));
    }

    [Fact(DisplayName = "IntProperty arguments passed to super")]
    public void IntPropertyArgumentsPassedToSuper()
    {
        DiagnosticsProperty<int?> property = new IntProperty(
            "Example",
            0,
            ifNull: "is null",
            showName: false,
            defaultValue: 1,
            style: DiagnosticsTreeStyle.None,
            level: DiagnosticLevel.Off);
        Assert.Equal(0, property.Value);
        Assert.Equal("is null", property.IfNull);
        Assert.False(property.ShowName);
        Assert.Equal(1, property.DefaultValue);
        Assert.Equal(DiagnosticsTreeStyle.None, property.Style);
        Assert.Equal(DiagnosticLevel.Off, property.Level);
    }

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

    private static Dictionary<string, object?> SimulateJsonSerialization(DiagnosticsNode node)
    {
        return (Dictionary<string, object?>)Json.Decode(Json.Encode(node.ToJsonMap(
            new DefaultDiagnosticsSerializationDelegate())))!;
    }

    private static void ValidateNodeJsonSerialization(DiagnosticsNode node)
    {
        ValidateNodeJsonSerializationHelper(SimulateJsonSerialization(node), node);
    }

    private static void ValidateNodeJsonSerializationHelper(Dictionary<string, object?> json, DiagnosticsNode node)
    {
        Assert.Equal(node.Name, json.GetValueOrDefault("name"));
        Assert.Equal(node.ShowSeparator, json.GetValueOrDefault("showSeparator") ?? true);
        Assert.Equal(node.ToDescription(), json.GetValueOrDefault("description"));
        Assert.Equal(Diagnostics.EnumName(node.Level), json.GetValueOrDefault("level")
            ?? Diagnostics.EnumName(DiagnosticLevel.Info));
        Assert.Equal(node.ShowName, json.GetValueOrDefault("showName") ?? true);
        Assert.Equal(node.EmptyBodyDescription, json.GetValueOrDefault("emptyBodyDescription"));
        Assert.Equal(Diagnostics.EnumName(node.Style!.Value), json.GetValueOrDefault("style")
            ?? Diagnostics.EnumName(DiagnosticsTreeStyle.Sparse));
        Assert.Equal(Diagnostics.DescribeType(node.GetType()), json.GetValueOrDefault("type"));
        Assert.Equal(node.GetChildren().Count > 0, json.GetValueOrDefault("hasChildren") ?? false);
    }

    private static void ValidatePropertyJsonSerialization<T>(DiagnosticsProperty<T> property)
    {
        ValidatePropertyJsonSerializationHelper(SimulateJsonSerialization(property), property);
    }

    private static void ValidateFlagPropertyJsonSerialization(FlagProperty property)
    {
        Dictionary<string, object?> json = SimulateJsonSerialization(property);
        Assert.Equal(property.IfTrue, json.GetValueOrDefault("ifTrue"));

        if (property.IfTrue != null)
        {
            Assert.Equal(property.IfTrue, json.GetValueOrDefault("ifTrue"));
        }
        else
        {
            Assert.False(json.ContainsKey("ifTrue"));
        }

        if (property.IfFalse != null)
        {
            Assert.Equal(property.IfFalse, json.GetValueOrDefault("ifFalse"));
        }
        else
        {
            Assert.False(json.ContainsKey("isFalse"));
        }
        ValidatePropertyJsonSerializationHelper(json, property);
    }

    private static void ValidateDoublePropertyJsonSerialization(DoubleProperty property)
    {
        Dictionary<string, object?> json = SimulateJsonSerialization(property);
        if (property.Unit != null)
        {
            Assert.Equal(property.Unit, json.GetValueOrDefault("unit"));
        }
        else
        {
            Assert.False(json.ContainsKey("unit"));
        }

        Assert.Equal(property.NumberToString(), json.GetValueOrDefault("numberToString"));

        ValidatePropertyJsonSerializationHelper(json, property);
    }

    private static void ValidateObjectFlagPropertyJsonSerialization<T>(ObjectFlagProperty<T> property)
    {
        Dictionary<string, object?> json = SimulateJsonSerialization(property);
        if (property.IfPresent != null)
        {
            Assert.Equal(property.IfPresent, json.GetValueOrDefault("ifPresent"));
        }
        else
        {
            Assert.False(json.ContainsKey("ifPresent"));
        }

        ValidatePropertyJsonSerializationHelper(json, property);
    }

    private static void ValidatePropertyJsonSerializationHelper<T>(
        Dictionary<string, object?> json,
        DiagnosticsProperty<T> property)
    {
        if (property.DefaultValue != DiagnosticsDefaults.NoDefaultValue)
        {
            Assert.Equal(Diagnostics.DescribeValue(property.DefaultValue), json.GetValueOrDefault("defaultValue"));
        }
        else
        {
            Assert.False(json.ContainsKey("defaultValue"));
        }

        if (property.IfEmpty != null)
        {
            Assert.Equal(property.IfEmpty, json.GetValueOrDefault("ifEmpty"));
        }
        else
        {
            Assert.False(json.ContainsKey("ifEmpty"));
        }
        if (property.IfNull != null)
        {
            Assert.Equal(property.IfNull, json.GetValueOrDefault("ifNull"));
        }
        else
        {
            Assert.False(json.ContainsKey("ifNull"));
        }

        if (property.Tooltip != null)
        {
            Assert.Equal(property.Tooltip, json.GetValueOrDefault("tooltip"));
        }
        else
        {
            Assert.False(json.ContainsKey("tooltip"));
        }

        Assert.Equal(property.MissingIfNull, json.GetValueOrDefault("missingIfNull"));
        if (property.Exception != null)
        {
            Assert.Equal(property.Exception!.ToString(), json.GetValueOrDefault("exception"));
        }
        else
        {
            Assert.False(json.ContainsKey("exception"));
        }
        Assert.Equal(Diagnostics.DescribeType(property.PropertyType), json.GetValueOrDefault("propertyType"));
        Assert.True(json.ContainsKey("defaultLevel"));
        if (property.Value is IDiagnosticable)
        {
            Assert.Equal(true, json.GetValueOrDefault("isDiagnosticableValue"));
        }
        else
        {
            Assert.False(json.ContainsKey("isDiagnosticableValue"));
        }
        ValidateNodeJsonSerializationHelper(json, property);
    }
}
