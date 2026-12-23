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

// Dart parity source: flutter/packages/flutter/test/widgets/box_sliver_mismatch_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class BoxSliverMismatchUpstreamDartParityTests : UpstreamDartTestBase
{
    [DebugOnlyFact(DisplayName = "Sliver in a box")]
    public void SliverInABox()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new DecoratedBox(
            decoration: new BoxDecoration(),
            child: SliverList.FromChildren(children: [])));

        Assert.IsAssignableFrom<FlutterError>(tester.TakeException());

        tester.PumpWidget(new Row(children: [SliverList.FromChildren(children: [])]));

        Assert.IsAssignableFrom<FlutterError>(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "Box in a sliver")]
    public void BoxInASliver()
    {
        using FrameworkDartTester tester = CreateTester();
        ViewportOffset offset1 = null!;
        AddTearDown(() => offset1.Dispose());
        tester.PumpWidget(new Viewport(
            crossAxisDirection: AxisDirection.Right,
            offset: offset1 = ViewportOffset.Zero(),
            slivers: [new SizedBox()]));

        Assert.IsAssignableFrom<FlutterError>(tester.TakeException());

        ViewportOffset offset2 = null!;
        AddTearDown(() => offset2.Dispose());
        tester.PumpWidget(new Viewport(
            crossAxisDirection: AxisDirection.Right,
            offset: offset2 = ViewportOffset.Zero(),
            slivers: [new SliverPadding(padding: EdgeInsets.Zero, sliver: new SizedBox())]));

        Assert.IsAssignableFrom<FlutterError>(tester.TakeException());
    }
}
