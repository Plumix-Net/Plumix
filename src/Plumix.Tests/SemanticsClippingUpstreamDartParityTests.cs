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

// Dart parity source: flutter/packages/flutter/test/widgets/semantics_clipping_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SemanticsClippingUpstreamDartParityTests : UpstreamDartTestBase
{
    [DebugOnlyFact(DisplayName =
        "SemanticsNode is not removed if out of bounds and merged into something within bounds")]
    public void SemanticsNodeIsNotRemovedIfOutOfBoundsAndMergedIntoSomethingWithinBounds()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SizedBox(
                width: 100.0,
                child: new Flex(
                    clipBehavior: Clip.HardEdge,
                    direction: Axis.Horizontal,
                    children:
                    [
                        new SizedBox(width: 75.0, child: new Text("1")),
                        new MergeSemantics(child: new Flex(
                            direction: Axis.Horizontal,
                            children:
                            [
                                new SizedBox(width: 75.0, child: new Text("2")),
                                new SizedBox(width: 75.0, child: new Text("3")),
                            ])),
                    ])))));

        var exception = (FlutterError)tester.TakeException()!;
        Assert.IsAssignableFrom<FlutterError>(exception);
        // ignore: avoid_dynamic_calls
        Assert.Equal(DiagnosticLevel.Summary, exception.Diagnostics[0].Level);
        // ignore: avoid_dynamic_calls
        Assert.Contains("overflowed", exception.Diagnostics[0].ToString());

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    new TestSemantics(label: "1", rect: Rect.FromLTRB(0.0, 0.0, 75.0, 14.0)),
                    new TestSemantics(label: "2\n" + "3", rect: Rect.FromLTRB(0.0, 0.0, 25.0, 14.0)),
                ]),
            ignoreTransform: true,
            ignoreId: true);

        semantics.Dispose();
    }
}
