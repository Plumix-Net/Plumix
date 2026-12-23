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

// Dart parity source: flutter/packages/flutter/test/widgets/list_view_correction_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ListViewCorrectionUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "ListView can handle shrinking top elements")]
    public void ListViewCanHandleShrinkingTopElements()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(
                cacheExtent: 0.0,
                controller: controller,
                children:
                [
                    new SizedBox(height: 400.0, child: new Text("1")),
                    new SizedBox(height: 400.0, child: new Text("2")),
                    new SizedBox(height: 400.0, child: new Text("3")),
                    new SizedBox(height: 400.0, child: new Text("4")),
                    new SizedBox(height: 400.0, child: new Text("5")),
                    new SizedBox(height: 400.0, child: new Text("6")),
                ])));

        controller.JumpTo(1000.0);
        tester.Pump();

        Assert.Equal(200.0, tester.GetTopLeft(Find.Text("4")).Dy);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(
                cacheExtent: 0.0,
                controller: controller,
                children:
                [
                    new SizedBox(height: 200.0, child: new Text("1")),
                    new SizedBox(height: 400.0, child: new Text("2")),
                    new SizedBox(height: 400.0, child: new Text("3")),
                    new SizedBox(height: 400.0, child: new Text("4")),
                    new SizedBox(height: 400.0, child: new Text("5")),
                    new SizedBox(height: 400.0, child: new Text("6")),
                ])));

        Assert.Equal(1000.0, controller.Offset);
        Assert.Equal(200.0, tester.GetTopLeft(Find.Text("4")).Dy);

        controller.JumpTo(300.0);
        tester.Pump();

        Assert.Equal(300.0, controller.Offset);
        Assert.Equal(100.0, tester.GetTopLeft(Find.Text("2")).Dy);

        controller.JumpTo(50.0);
        tester.Pump();

        Assert.Equal(0.0, controller.Offset);
        Assert.Equal(200.0, tester.GetTopLeft(Find.Text("2")).Dy);
    }

    [Fact(DisplayName = "ListView can handle shrinking top elements with cache extent")]
    public void ListViewCanHandleShrinkingTopElementsWithCacheExtent()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(
                controller: controller,
                children:
                [
                    new SizedBox(height: 400.0, child: new Text("1")),
                    new SizedBox(height: 400.0, child: new Text("2")),
                    new SizedBox(height: 400.0, child: new Text("3")),
                    new SizedBox(height: 400.0, child: new Text("4")),
                    new SizedBox(height: 400.0, child: new Text("5")),
                    new SizedBox(height: 400.0, child: new Text("6")),
                ])));

        controller.JumpTo(1000.0);
        tester.Pump();

        Assert.Equal(200.0, tester.GetTopLeft(Find.Text("4")).Dy);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(
                controller: controller,
                children:
                [
                    new SizedBox(height: 200.0, child: new Text("1")),
                    new SizedBox(height: 400.0, child: new Text("2")),
                    new SizedBox(height: 400.0, child: new Text("3")),
                    new SizedBox(height: 400.0, child: new Text("4")),
                    new SizedBox(height: 400.0, child: new Text("5")),
                    new SizedBox(height: 400.0, child: new Text("6")),
                ])));

        Assert.Equal(1000.0, controller.Offset);
        Assert.Equal(200.0, tester.GetTopLeft(Find.Text("4")).Dy);

        controller.JumpTo(300.0);
        tester.Pump();

        Assert.Equal(250.0, controller.Offset);
        Assert.Equal(-50.0, tester.GetTopLeft(Find.Text("2")).Dy);

        controller.JumpTo(50.0);
        tester.Pump();

        Assert.Equal(50.0, controller.Offset);
        Assert.Equal(150.0, tester.GetTopLeft(Find.Text("2")).Dy);
    }

    [Fact(DisplayName = "ListView can handle inserts at 0")]
    public void ListViewCanHandleInsertsAt0()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(
                controller: controller,
                children:
                [
                    new SizedBox(height: 400.0, child: new Text("0")),
                    new SizedBox(height: 400.0, child: new Text("1")),
                    new SizedBox(height: 400.0, child: new Text("2")),
                    new SizedBox(height: 400.0, child: new Text("3")),
                ])));
        Finds.OneWidget(Find.Text("0"));
        Finds.OneWidget(Find.Text("1"));
        Finds.Nothing(Find.Text("2"));
        Finds.Nothing(Find.Text("3"));

        Finder findItemA = Find.Descendant(of: Find.ByType<SizedBox>(), matching: Find.Text("A"));
        Finder findItemB = Find.Descendant(of: Find.ByType<SizedBox>(), matching: Find.Text("B"));
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(
                controller: controller,
                children:
                [
                    new SizedBox(height: 10.0, child: new Text("A")),
                    new SizedBox(height: 10.0, child: new Text("B")),
                    new SizedBox(height: 400.0, child: new Text("0")),
                    new SizedBox(height: 400.0, child: new Text("1")),
                    new SizedBox(height: 400.0, child: new Text("2")),
                    new SizedBox(height: 400.0, child: new Text("3")),
                ])));
        Finds.OneWidget(Find.Text("A"));
        Finds.OneWidget(Find.Text("B"));
        Assert.Equal(0.0, tester.GetTopLeft(findItemA).Dy);
        Assert.Equal(10.0, tester.GetBottomRight(findItemA).Dy);
        Assert.Equal(10.0, tester.GetTopLeft(findItemB).Dy);
        Assert.Equal(20.0, tester.GetBottomRight(findItemB).Dy);

        controller.JumpTo(1200.0);
        tester.Pump();
        Finds.Nothing(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(
                controller: controller,
                children:
                [
                    new SizedBox(height: 200.0, child: new Text("A")),
                    new SizedBox(height: 200.0, child: new Text("B")),
                    new SizedBox(height: 400.0, child: new Text("0")),
                    new SizedBox(height: 400.0, child: new Text("1")),
                    new SizedBox(height: 400.0, child: new Text("2")),
                    new SizedBox(height: 400.0, child: new Text("3")),
                ])));
        Finds.Nothing(Find.Text("A"));
        Finds.Nothing(Find.Text("B"));

        // Scrolling to 0 causes items A and B to underflow (extend below
        // scrollOffset 0) because their heights have grown from 10 - 200.
        // RenderSliver list corrects the scroll offset in this case. Only item
        // B will become visible and item B's bottom edge will still appear
        // where it was when its height was 10.0.
        controller.JumpTo(0.0);
        tester.Pump();
        Finds.OneWidget(Find.Text("B"));
        Assert.True(controller.Offset > 0.0);
        // RenderSliverList corrected the offset.
        Assert.Equal(-180.0, tester.GetTopLeft(findItemB).Dy);
        Assert.Equal(20.0, tester.GetBottomRight(findItemB).Dy);

        controller.JumpTo(0.0);
        tester.Pump();
        Finds.OneWidget(Find.Text("A"));
        Finds.OneWidget(Find.Text("B"));
        Assert.Equal(0.0, tester.GetTopLeft(findItemA).Dy);
        Assert.Equal(200.0, tester.GetBottomRight(findItemA).Dy);
        Assert.Equal(200.0, tester.GetTopLeft(findItemB).Dy);
        Assert.Equal(400.0, tester.GetBottomRight(findItemB).Dy);
    }
}
