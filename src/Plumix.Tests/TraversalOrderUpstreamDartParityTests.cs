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

// Dart parity source: flutter/packages/flutter/test/semantics/traversal_order_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class TraversalOrderUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Traversal order handles touching elements")]
    public void TraversalOrderHandlesTouchingElements()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children: Enumerable.Range(0, 3).Select<int, Widget>(column => new Row(
                children: Enumerable.Range(0, 3).Select<int, Widget>(row => new Semantics(child: new SizedBox(
                    width: 50.0,
                    height: 50.0,
                    child: new Text($"{column} - {row}")))).ToList())).ToList())));

        var expected = TestSemantics.Root(
            children:
            [
                new TestSemantics(
                    id: 1,
                    textDirection: TextDirection.Ltr,
                    children:
                    [
                        new TestSemantics(
                            id: 2,
                            children:
                            [
                                new TestSemantics(id: 3, label: "0 - 0", textDirection: TextDirection.Ltr),
                                new TestSemantics(id: 4, label: "0 - 1", textDirection: TextDirection.Ltr),
                                new TestSemantics(id: 5, label: "0 - 2", textDirection: TextDirection.Ltr),
                                new TestSemantics(id: 6, label: "1 - 0", textDirection: TextDirection.Ltr),
                                new TestSemantics(id: 7, label: "1 - 1", textDirection: TextDirection.Ltr),
                                new TestSemantics(id: 8, label: "1 - 2", textDirection: TextDirection.Ltr),
                                new TestSemantics(id: 9, label: "2 - 0", textDirection: TextDirection.Ltr),
                                new TestSemantics(id: 10, label: "2 - 1", textDirection: TextDirection.Ltr),
                                new TestSemantics(id: 11, label: "2 - 2", textDirection: TextDirection.Ltr),
                            ]),
                    ]),
            ]);
        semantics.ExpectHasSemantics(expected, ignoreRect: true, ignoreTransform: true);
        semantics.Dispose();
    }
}
