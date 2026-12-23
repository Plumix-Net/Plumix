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

// Dart parity source: flutter/packages/flutter/test/widgets/clamp_overscrolls_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ClampOverscrollsUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "ClampingScrollPhysics")]
    public void ClampingScrollPhysics()
    {
        using FrameworkDartTester tester = CreateTester();
        // Scroll the target text widget by offset and then return its origin
        // in global coordinates.
        Offset LocationAfterScroll(string target, Offset offset)
        {
            tester.DragFrom(tester.GetTopLeft(Find.Text(target)), offset);
            tester.Pump();
            RenderBox textBox = tester.RenderObject<RenderBox>(Find.Text(target));
            Offset widgetOrigin = textBox.LocalToGlobal(Offset.Zero);
            tester.Pump(TimeSpan.FromSeconds(1));
            // Allow overscroll to settle
            return widgetOrigin;
        }

        tester.PumpWidget(BuildFrame(new BouncingScrollPhysics()));
        Offset origin = LocationAfterScroll("top", new Offset(0.0, 400.0));
        Assert.True(origin.Dy > 0.0);
        origin = LocationAfterScroll("bottom", new Offset(0.0, -400.0));
        Assert.True(origin.Dy < 500.0);

        tester.PumpWidget(BuildFrame(new ClampingScrollPhysics()));
        origin = LocationAfterScroll("top", new Offset(0.0, 400.0));
        Assert.Equal(0.0, origin.Dy);
        origin = LocationAfterScroll("bottom", new Offset(0.0, -400.0));
        Assert.Equal(500.0, origin.Dy);
    }

    [Fact(DisplayName = "ClampingScrollPhysics affects ScrollPosition")]
    public void ClampingScrollPhysicsAffectsScrollPosition()
    {
        using FrameworkDartTester tester = CreateTester();
        // BouncingScrollPhysics
        tester.PumpWidget(BuildFrame(new BouncingScrollPhysics()));
        ScrollableState scrollable = tester.State<ScrollableState>(Find.ByType<Scrollable>());

        tester.DragFrom(tester.GetTopLeft(Find.Text("top")), new Offset(0.0, 400.0));
        tester.Pump();
        Assert.True(scrollable.Position.Pixels < 0.0);
        tester.Pump(TimeSpan.FromSeconds(1));
        // Allow overscroll to settle
        tester.DragFrom(tester.GetTopLeft(Find.Text("bottom")), new Offset(0.0, -400.0));
        tester.Pump();
        Assert.True(scrollable.Position.Pixels > 0.0);
        tester.Pump(TimeSpan.FromSeconds(1));
        // Allow overscroll to settle
        // ClampingScrollPhysics
        tester.PumpWidget(BuildFrame(new ClampingScrollPhysics()));
        scrollable = scrollable = tester.State<ScrollableState>(Find.ByType<Scrollable>());

        tester.DragFrom(tester.GetTopLeft(Find.Text("top")), new Offset(0.0, 400.0));
        tester.Pump();
        Assert.Equal(0.0, scrollable.Position.Pixels);
        tester.Pump(TimeSpan.FromSeconds(1));
        // Allow overscroll to settle
        tester.DragFrom(tester.GetTopLeft(Find.Text("bottom")), new Offset(0.0, -400.0));
        tester.Pump();
        Assert.Equal(50.0, scrollable.Position.Pixels);
    }

    [Fact(DisplayName = "ClampingScrollPhysics handles out of bounds ScrollPosition - initialScrollOffset")]
    public void ClampingScrollPhysicsHandlesOutOfBoundsScrollPositionInitialScrollOffset()
    {
        using FrameworkDartTester tester = CreateTester();
        void TestOutOfBounds(ScrollPhysics physics, double initialOffset, double expectedOffset)
        {
            var scrollController = new ScrollController(initialScrollOffset: initialOffset);
            tester.PumpWidget(BuildFrame(physics, scrollController: scrollController));
            ScrollableState scrollable = tester.State<ScrollableState>(Find.ByType<Scrollable>());

            // The initialScrollOffset will be corrected during the first frame.
            Assert.Equal(expectedOffset, scrollable.Position.Pixels);
        }

        TestOutOfBounds(new ClampingScrollPhysics(), -400.0, 0.0);
        TestOutOfBounds(new ClampingScrollPhysics(), 800.0, 50.0);
    }

    [Fact(DisplayName = "ClampingScrollPhysics handles out of bounds ScrollPosition - jumpTo")]
    public void ClampingScrollPhysicsHandlesOutOfBoundsScrollPositionJumpTo()
    {
        using FrameworkDartTester tester = CreateTester();
        void TestOutOfBounds(ScrollPhysics physics, double targetOffset, double endingOffset)
        {
            var scrollController = new ScrollController();
            tester.PumpWidget(BuildFrame(physics, scrollController: scrollController));
            ScrollableState scrollable = tester.State<ScrollableState>(Find.ByType<Scrollable>());

            Assert.Equal(0.0, scrollable.Position.Pixels);

            scrollController.JumpTo(targetOffset);
            tester.Pump();

            Assert.Equal(targetOffset, scrollable.Position.Pixels);

            tester.Pump(TimeSpan.FromSeconds(1));
            // Allow overscroll animation to settle
            Assert.Equal(endingOffset, scrollable.Position.Pixels);
        }

        TestOutOfBounds(new ClampingScrollPhysics(), -400.0, 0.0);
        TestOutOfBounds(new ClampingScrollPhysics(), 800.0, 50.0);
    }

    private static Widget BuildFrame(ScrollPhysics physics, ScrollController? scrollController = null)
    {
        return new SingleChildScrollView(
            key: new UniqueKey(),
            physics: physics,
            controller: scrollController,
            child: new SizedBox(
                height: 650.0,
                child: new Column(
                    crossAxisAlignment: CrossAxisAlignment.Start,
                    textDirection: TextDirection.Ltr,
                    children:
                    [
                        new SizedBox(height: 100.0, child: new Text("top", textDirection: TextDirection.Ltr)),
                        new Expanded(child: new Container()),
                        new SizedBox(height: 100.0, child: new Text("bottom", textDirection: TextDirection.Ltr)),
                    ])));
    }
}
