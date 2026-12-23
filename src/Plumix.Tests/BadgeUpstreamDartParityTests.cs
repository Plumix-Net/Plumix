using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/badge_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class BadgeUpstreamDartParityTests : UpstreamDartTestBase
{
    [DebugOnlyFact(DisplayName = "Badge.count asserts on negative count")]
    public void BadgeCountAssertsOnNegativeCount()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(int count, int maxCount = 999)
        {
            return new MaterialApp(home: new Align(
                alignment: Alignment.TopLeft,
                child: Badge.Count(count: count, maxCount: maxCount, child: new Icon(Icons.Add))));
        }

        Assert.Throws<AssertionError>(() => BuildFrame(-1));
    }

    [DebugOnlyFact(DisplayName = "Badge.count asserts on non-positive maxCount")]
    public void BadgeCountAssertsOnNonPositiveMaxCount()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(int count, int maxCount = 999)
        {
            return new MaterialApp(home: new Align(
                alignment: Alignment.TopLeft,
                child: Badge.Count(count: count, maxCount: maxCount, child: new Icon(Icons.Add))));
        }

        Assert.Throws<AssertionError>(() => BuildFrame(5, 0));
    }

    [Fact(DisplayName = "Badge.count displays \"0\" when count is zero")]
    public void BadgeCountDisplays0WhenCountIsZero()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(int count, int maxCount = 999)
        {
            return new MaterialApp(home: new Align(
                alignment: Alignment.TopLeft,
                child: Badge.Count(count: count, maxCount: maxCount, child: new Icon(Icons.Add))));
        }

        tester.PumpWidget(BuildFrame(0, 5));
        Finds.OneWidget(Find.Text("0"));
    }
}
