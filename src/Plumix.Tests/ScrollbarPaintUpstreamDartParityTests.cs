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

// Dart parity source: material_ui/test/scrollbar_paint_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class ScrollbarPaintUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Viewport basic test (LTR)")]
    public void ViewportBasicTestLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildSingleChildScrollViewWithScrollbar(child: new SizedBox(
            width: 4000.0,
            height: 4000.0)));
        PaintAssert.DoesNotPaint(Find.ByType<Scrollbar>(), PaintPattern.Paints.Rect());
        tester.Fling(Find.ByType<SingleChildScrollView>(), new Offset(0.0, -10.0), 10.0);
        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(796.0, 0.0, 800.0, 600.0), color: new Color(0x00000000))
                .Line(
                    p1: new Offset(796.0, 0.0),
                    p2: new Offset(796.0, 600.0),
                    strokeWidth: 1.0,
                    color: new Color(0x00000000))
                .Rect(rect: Rect.FromLTRB(796.0, 1.5, 800.0, 91.5), color: KAndroidThumbIdleColor));
    }

    [Fact(DisplayName = "Viewport basic test (RTL)")]
    public void ViewportBasicTestRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildSingleChildScrollViewWithScrollbar(
            textDirection: TextDirection.Rtl,
            child: new SizedBox(width: 4000.0, height: 4000.0)));
        PaintAssert.DoesNotPaint(Find.ByType<Scrollbar>(), PaintPattern.Paints.Rect());
        tester.Fling(Find.ByType<SingleChildScrollView>(), new Offset(0.0, -10.0), 10.0);
        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(0.0, 0.0, 4.0, 600.0), color: new Color(0x00000000))
                .Line(
                    p1: new Offset(4.0, 0.0),
                    p2: new Offset(4.0, 600.0),
                    strokeWidth: 1.0,
                    color: new Color(0x00000000))
                .Rect(rect: Rect.FromLTRB(0.0, 1.5, 4.0, 91.5), color: KAndroidThumbIdleColor));
    }

    [Fact(DisplayName = "works with MaterialApp and Scaffold")]
    public void WorksWithMaterialAppAndScaffold()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new MediaQuery(
            data: new MediaQueryData(Padding: EdgeInsets.FromLTRB(0, 20, 0, 34)),
            child: new Scaffold(
                appBar: new AppBar(title: new Text("Title")),
                body: new Scrollbar(child: new ListView(children: [new SizedBox(width: 4000, height: 4000)]))))));

        TestGesture gesture = tester.StartGesture(tester.GetCenter(Find.ByType<ListView>()), PointerDeviceKind.Touch);
        // On Android it should not overscroll.
        gesture.MoveBy(new Offset(0, 100));
        // Trigger fade in animation.
        tester.Pump();
        tester.Pump(Ms(500));

        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(796.0, 0.0, 800.0, 490.0), color: new Color(0x00000000))
                .Line(
                    p1: new Offset(796.0, 0.0),
                    p2: new Offset(796.0, 490.0),
                    strokeWidth: 1.0,
                    color: new Color(0x00000000))
                .Rect(
                    rect: Rect.FromLTWH(796.0, 0.0, 4.0, (600.0 - 56 - 34 - 20) / 4000 * (600 - 56 - 34 - 20)),
                    color: KAndroidThumbIdleColor));
    }

    [Fact(DisplayName = "should not paint when there isn't enough space")]
    public void ShouldNotPaintWhenThereIsnTEnoughSpace()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new MediaQuery(
            data: new MediaQueryData(Padding: EdgeInsets.FromLTRB(0, 20, 0, 34)),
            child: new Scaffold(
                appBar: new AppBar(title: new Text("Title")),
                body: new Scrollbar(child: new ListView(children: [new SizedBox(width: 40, height: 40)]))))));

        TestGesture gesture = tester.StartGesture(tester.GetCenter(Find.ByType<ListView>()), PointerDeviceKind.Touch);
        // On Android it should not overscroll.
        gesture.MoveBy(new Offset(0, 100));
        // Trigger fade in animation.
        tester.Pump();
        tester.Pump(Ms(500));

        PaintAssert.DoesNotPaint(Find.ByType<Scrollbar>(), PaintPattern.Paints.Rect());
    }

    private static readonly Color KAndroidThumbIdleColor = new(0xffbcbcbc);

    private static Widget BuildSingleChildScrollViewWithScrollbar(
        TextDirection textDirection = TextDirection.Ltr,
        EdgeInsets? padding = null,
        Widget? child = null)
    {
        EdgeInsets paddingValue = padding ?? EdgeInsets.Zero;
        return new Directionality(
            textDirection: textDirection,
            child: new MediaQuery(
                data: new MediaQueryData(Padding: paddingValue),
                child: new Scrollbar(child: new SingleChildScrollView(child: child))));
    }
}
