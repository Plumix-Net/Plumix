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

// Dart parity source: flutter/packages/flutter/test/rendering/flex_overflow_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class FlexOverflowUpstreamDartParityTests : UpstreamDartTestBase
{
    [DebugOnlyFact(DisplayName = "Flex overflow indicator")]
    public void FlexOverflowIndicator()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Center(child: new Column(children: [new SizedBox(width: 200.0, height: 200.0)])));

        PaintAssert.DoesNotPaint(Find.ByType<Column>(), PaintPattern.Paints.Rect());

        tester.PumpWidget(new Center(child: new SizedBox(
            height: 100.0,
            child: new Column(children: [new SizedBox(width: 200.0, height: 200.0)]))));

        Assert.NotNull(tester.TakeException());

        PaintAssert.Paints(Find.ByType<Column>(), PaintPattern.Paints.Rect());

        tester.PumpWidget(new Center(child: new SizedBox(
            height: 0.0,
            child: new Column(children: [new SizedBox(width: 200.0, height: 200.0)]))));

        PaintAssert.DoesNotPaint(Find.ByType<Column>(), PaintPattern.Paints.Rect());
    }
}
