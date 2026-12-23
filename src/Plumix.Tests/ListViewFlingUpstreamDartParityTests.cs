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

// Dart parity source: flutter/packages/flutter/test/widgets/list_view_fling_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ListViewFlingUpstreamDartParityTests : UpstreamDartTestBase
{
    private const double KHeight = 10.0;

    private const double KFlingOffset = KHeight * 20.0;

    [Fact(DisplayName = "Flings don't stutter")]
    public void FlingsDontStutter()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: ListView.Builder(itemBuilder: (context, index) => new Container(height: KHeight))));

        double GetCurrentOffset()
        {
            return tester.State<ScrollableState>(Find.ByType<Scrollable>()).Position.Pixels;
        }

        tester.Fling(Find.ByType<ListView>(), new Offset(0.0, -KFlingOffset), 1000.0);
        Assert.Equal(KFlingOffset, GetCurrentOffset());
        tester.Pump();
        // process the up event
        while (tester.Binding.TransientCallbackCount > 0)
        {
            double lastOffset = GetCurrentOffset();
            tester.Pump(TimeSpan.FromMilliseconds(20));
            Assert.True(GetCurrentOffset() > lastOffset);
        }
    }
}
