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

// Dart parity source: flutter/packages/flutter/test/widgets/scroll_interaction_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ScrollInteractionUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Scroll flings twice in a row does not crash")]
    public void ScrollFlingsTwiceInARowDoesNotCrash()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(children: [new Container(height: 100000.0)])));

        ScrollableState scrollable = tester.State<ScrollableState>(Find.ByType<Scrollable>());

        Assert.Equal(0.0, scrollable.Position.Pixels);

        tester.FlingFrom(new Offset(200.0, 300.0), new Offset(0.0, -200.0), 500.0);
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(5));

        Assert.True(scrollable.Position.Pixels > 0.0);

        double oldOffset = scrollable.Position.Pixels;

        tester.FlingFrom(new Offset(200.0, 300.0), new Offset(0.0, -200.0), 500.0);
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(5));

        Assert.True(scrollable.Position.Pixels > oldOffset);
    }
}
