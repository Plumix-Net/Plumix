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

// Dart parity source: flutter/packages/flutter/test/widgets/slivers_block_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SliversBlockUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Viewport+SliverBlock basic test")]
    public void ViewportSliverBlockBasicTest()
    {
        using FrameworkDartTester tester = CreateTester();
        Test(tester, 0.0);
        Assert.Equal(new Size(800.0, 600.0), tester.RenderObject<RenderBox>(Find.ByType<Viewport>()).Size);
        Verify(tester, [Offset.Zero, new Offset(0.0, 400.0)], "ab");

        Test(tester, 200.0);
        Verify(tester, [new Offset(0.0, -200.0), new Offset(0.0, 200.0)], "ab");

        Test(tester, 600.0);
        Verify(tester, [new Offset(0.0, -200.0), new Offset(0.0, 200.0)], "bc");

        Test(tester, 900.0);
        Verify(tester, [new Offset(0.0, -100.0), new Offset(0.0, 300.0)], "cd");

        Test(tester, 200.0);
        Verify(tester, [new Offset(0.0, -200.0), new Offset(0.0, 200.0)], "ab");
    }

    [Fact(DisplayName = "Viewport+SliverBlock basic test with constant SliverChildListDelegate")]
    public void ViewportSliverBlockBasicTestWithConstantSliverChildListDelegate()
    {
        using FrameworkDartTester tester = CreateTester();
        TestWithConstChildDelegate(tester, 0.0);
        Assert.Equal(new Size(800.0, 600.0), tester.RenderObject<RenderBox>(Find.ByType<Viewport>()).Size);
        Verify(tester, [Offset.Zero, new Offset(0.0, 400.0)], "ab");

        TestWithConstChildDelegate(tester, 200.0);
        Verify(tester, [new Offset(0.0, -200.0), new Offset(0.0, 200.0)], "ab");

        TestWithConstChildDelegate(tester, 600.0);
        Verify(tester, [new Offset(0.0, -200.0), new Offset(0.0, 200.0)], "bc");

        TestWithConstChildDelegate(tester, 900.0);
        Verify(tester, [new Offset(0.0, -100.0), new Offset(0.0, 300.0)], "cd");

        TestWithConstChildDelegate(tester, 200.0);
        Verify(tester, [new Offset(0.0, -200.0), new Offset(0.0, 200.0)], "ab");
    }

    [Fact(DisplayName = "Viewport with GlobalKey reparenting")]
    public void ViewportWithGlobalKeyReparenting()
    {
        using FrameworkDartTester tester = CreateTester();
        Key key1 = new LabeledGlobalKey<State>(null);
        var offset = ViewportOffset.Zero();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Viewport(
                offset: offset,
                slivers:
                [
                    SliverList.FromChildren(
                        children:
                        [
                            new SizedBox(height: 251.0, child: new Text("a")),
                            new SizedBox(height: 252.0, child: new Text("b")),
                            new SizedBox(key: key1, height: 253.0, child: new Text("c")),
                        ]),
                ])));
        Verify(tester, [Offset.Zero, new Offset(0.0, 251.0), new Offset(0.0, 503.0)], "abc");
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Viewport(
                offset: offset,
                slivers:
                [
                    SliverList.FromChildren(
                        children:
                        [
                            new SizedBox(key: key1, height: 253.0, child: new Text("c")),
                            new SizedBox(height: 251.0, child: new Text("a")),
                            new SizedBox(height: 252.0, child: new Text("b")),
                        ]),
                ])));
        Verify(tester, [Offset.Zero, new Offset(0.0, 253.0), new Offset(0.0, 504.0)], "cab");
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Viewport(
                offset: offset,
                slivers:
                [
                    SliverList.FromChildren(
                        children:
                        [
                            new SizedBox(height: 251.0, child: new Text("a")),
                            new SizedBox(key: key1, height: 253.0, child: new Text("c")),
                            new SizedBox(height: 252.0, child: new Text("b")),
                        ]),
                ])));
        Verify(tester, [Offset.Zero, new Offset(0.0, 251.0), new Offset(0.0, 504.0)], "acb");
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Viewport(
                offset: offset,
                slivers:
                [
                    SliverList.FromChildren(
                        children:
                        [
                            new SizedBox(height: 251.0, child: new Text("a")),
                            new SizedBox(height: 252.0, child: new Text("b")),
                        ]),
                ])));
        Verify(tester, [Offset.Zero, new Offset(0.0, 251.0)], "ab");
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Viewport(
                offset: offset,
                slivers:
                [
                    SliverList.FromChildren(
                        children:
                        [
                            new SizedBox(height: 251.0, child: new Text("a")),
                            new SizedBox(key: key1, height: 253.0, child: new Text("c")),
                            new SizedBox(height: 252.0, child: new Text("b")),
                        ]),
                ])));
        Verify(tester, [Offset.Zero, new Offset(0.0, 251.0), new Offset(0.0, 504.0)], "acb");
    }

    [Fact(DisplayName = "Viewport overflow clipping of SliverToBoxAdapter")]
    public void ViewportOverflowClippingOfSliverToBoxAdapter()
    {
        using FrameworkDartTester tester = CreateTester();
        var offset1 = ViewportOffset.Zero();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Viewport(
                offset: offset1,
                slivers: [new SliverToBoxAdapter(child: new SizedBox(height: 400.0, child: new Text("a")))])));

        PaintAssert.DoesNotPaint(Find.ByType<Viewport>(), PaintPattern.Paints.ClipRect());

        var offset2 = ViewportOffset.Fixed(100.0);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Viewport(
                offset: offset2,
                slivers: [new SliverToBoxAdapter(child: new SizedBox(height: 400.0, child: new Text("a")))])));

        PaintAssert.Paints(Find.ByType<Viewport>(), PaintPattern.Paints.ClipRect());

        var offset3 = ViewportOffset.Fixed(100.0);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Viewport(
                offset: offset3,
                slivers: [new SliverToBoxAdapter(child: new SizedBox(height: 4000.0, child: new Text("a")))])));

        PaintAssert.Paints(Find.ByType<Viewport>(), PaintPattern.Paints.ClipRect());

        var offset4 = ViewportOffset.Zero();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Viewport(
                offset: offset4,
                slivers: [new SliverToBoxAdapter(child: new SizedBox(height: 4000.0, child: new Text("a")))])));

        PaintAssert.Paints(Find.ByType<Viewport>(), PaintPattern.Paints.ClipRect());
    }

    [Fact(DisplayName = "Viewport overflow clipping of SliverBlock")]
    public void ViewportOverflowClippingOfSliverBlock()
    {
        using FrameworkDartTester tester = CreateTester();
        var offset1 = ViewportOffset.Zero();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Viewport(
                offset: offset1,
                slivers: [SliverList.FromChildren(children: [new SizedBox(height: 400.0, child: new Text("a"))])])));

        PaintAssert.DoesNotPaint(Find.ByType<Viewport>(), PaintPattern.Paints.ClipRect());

        var offset2 = ViewportOffset.Fixed(100.0);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Viewport(
                offset: offset2,
                slivers: [SliverList.FromChildren(children: [new SizedBox(height: 400.0, child: new Text("a"))])])));

        PaintAssert.Paints(Find.ByType<Viewport>(), PaintPattern.Paints.ClipRect());

        var offset3 = ViewportOffset.Fixed(100.0);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Viewport(
                offset: offset3,
                slivers: [SliverList.FromChildren(children: [new SizedBox(height: 4000.0, child: new Text("a"))])])));

        PaintAssert.Paints(Find.ByType<Viewport>(), PaintPattern.Paints.ClipRect());

        var offset4 = ViewportOffset.Zero();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Viewport(
                offset: offset4,
                slivers: [SliverList.FromChildren(children: [new SizedBox(height: 4000.0, child: new Text("a"))])])));

        PaintAssert.Paints(Find.ByType<Viewport>(), PaintPattern.Paints.ClipRect());
    }

    private static void Test(FrameworkDartTester tester, double offset)
    {
        var viewportOffset = ViewportOffset.Fixed(offset);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Viewport(
                offset: viewportOffset,
                slivers:
                [
                    SliverList.FromChildren(
                        children:
                        [
                            new SizedBox(height: 400.0, child: new Text("a")),
                            new SizedBox(height: 400.0, child: new Text("b")),
                            new SizedBox(height: 400.0, child: new Text("c")),
                            new SizedBox(height: 400.0, child: new Text("d")),
                            new SizedBox(height: 400.0, child: new Text("e")),
                        ]),
                ])));
    }

    private static void TestWithConstChildDelegate(FrameworkDartTester tester, double offset)
    {
        var viewportOffset = ViewportOffset.Fixed(offset);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Viewport(
                offset: viewportOffset,
                slivers:
                [
                    new SliverList(@delegate: SliverChildListDelegate.Fixed(
                        [
                            new SizedBox(height: 400.0, child: new Text("a")),
                            new SizedBox(height: 400.0, child: new Text("b")),
                            new SizedBox(height: 400.0, child: new Text("c")),
                            new SizedBox(height: 400.0, child: new Text("d")),
                            new SizedBox(height: 400.0, child: new Text("e")),
                        ])),
                ])));
    }

    private static void Verify(FrameworkDartTester tester, List<Offset> answerKey, string text)
    {
        List<Offset> testAnswers =
            tester.RenderObjectList<RenderBox>(Find.ByType<SizedBox>()).Select(target => target.LocalToGlobal(
            Offset.Zero)).ToList();
        Assert.Equal(answerKey, testAnswers);
        string foundText = tester.WidgetList<Text>(Find.ByType<Text>()).Select(widget => widget.Data!).Aggregate(
            (value, element) => value + element);
        Assert.Equal(text, foundText);
    }
}
