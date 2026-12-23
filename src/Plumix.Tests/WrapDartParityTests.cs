using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/wrap_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class WrapDartParityTests
{
    private Color _green = new Color(0xff00ff00);

    [Fact(DisplayName = "Basic Wrap test (LTR)")]
    public void BasicWrapTestLTR()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Wrap(
            textDirection: TextDirection.Ltr,
            children:
            [
                new SizedBox(width: 300.0, height: 100.0),
                new SizedBox(width: 300.0, height: 100.0),
                new SizedBox(width: 300.0, height: 100.0),
                new SizedBox(width: 300.0, height: 100.0),
            ]));
        Verify(tester, [Offset.Zero, new Offset(300.0, 0.0), new Offset(0.0, 100.0), new Offset(300.0, 100.0)]);

        tester.PumpWidget(new Wrap(
            alignment: WrapAlignment.Center,
            textDirection: TextDirection.Ltr,
            children:
            [
                new SizedBox(width: 300.0, height: 100.0),
                new SizedBox(width: 300.0, height: 100.0),
                new SizedBox(width: 300.0, height: 100.0),
                new SizedBox(width: 300.0, height: 100.0),
            ]));
        Verify(
            tester,
            [new Offset(100.0, 0.0), new Offset(400.0, 0.0), new Offset(100.0, 100.0), new Offset(400.0, 100.0)]);

        tester.PumpWidget(new Wrap(
            alignment: WrapAlignment.End,
            textDirection: TextDirection.Ltr,
            children:
            [
                new SizedBox(width: 300.0, height: 100.0),
                new SizedBox(width: 300.0, height: 100.0),
                new SizedBox(width: 300.0, height: 100.0),
                new SizedBox(width: 300.0, height: 100.0),
            ]));
        Verify(
            tester,
            [new Offset(200.0, 0.0), new Offset(500.0, 0.0), new Offset(200.0, 100.0), new Offset(500.0, 100.0)]);

        tester.PumpWidget(new Wrap(
            textDirection: TextDirection.Ltr,
            children:
            [
                new SizedBox(width: 300.0, height: 50.0),
                new SizedBox(width: 300.0, height: 100.0),
                new SizedBox(width: 300.0, height: 100.0),
                new SizedBox(width: 300.0, height: 50.0),
            ]));
        Verify(tester, [Offset.Zero, new Offset(300.0, 0.0), new Offset(0.0, 100.0), new Offset(300.0, 100.0)]);

        tester.PumpWidget(new Wrap(
            crossAxisAlignment: WrapCrossAlignment.Center,
            textDirection: TextDirection.Ltr,
            children:
            [
                new SizedBox(width: 300.0, height: 50.0),
                new SizedBox(width: 300.0, height: 100.0),
                new SizedBox(width: 300.0, height: 100.0),
                new SizedBox(width: 300.0, height: 50.0),
            ]));
        Verify(
            tester,
            [new Offset(0.0, 25.0), new Offset(300.0, 0.0), new Offset(0.0, 100.0), new Offset(300.0, 125.0)]);

        tester.PumpWidget(new Wrap(
            crossAxisAlignment: WrapCrossAlignment.End,
            textDirection: TextDirection.Ltr,
            children:
            [
                new SizedBox(width: 300.0, height: 50.0),
                new SizedBox(width: 300.0, height: 100.0),
                new SizedBox(width: 300.0, height: 100.0),
                new SizedBox(width: 300.0, height: 50.0),
            ]));
        Verify(
            tester,
            [new Offset(0.0, 50.0), new Offset(300.0, 0.0), new Offset(0.0, 100.0), new Offset(300.0, 150.0)]);
    }

    [Fact(DisplayName = "Basic Wrap test (RTL)")]
    public void BasicWrapTestRTL()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Wrap(
            textDirection: TextDirection.Rtl,
            children:
            [
                new SizedBox(width: 300.0, height: 100.0),
                new SizedBox(width: 300.0, height: 100.0),
                new SizedBox(width: 300.0, height: 100.0),
                new SizedBox(width: 300.0, height: 100.0),
            ]));
        Verify(
            tester,
            [new Offset(500.0, 0.0), new Offset(200.0, 0.0), new Offset(500.0, 100.0), new Offset(200.0, 100.0)]);

        tester.PumpWidget(new Wrap(
            alignment: WrapAlignment.Center,
            textDirection: TextDirection.Rtl,
            children:
            [
                new SizedBox(width: 300.0, height: 100.0),
                new SizedBox(width: 300.0, height: 100.0),
                new SizedBox(width: 300.0, height: 100.0),
                new SizedBox(width: 300.0, height: 100.0),
            ]));
        Verify(
            tester,
            [new Offset(400.0, 0.0), new Offset(100.0, 0.0), new Offset(400.0, 100.0), new Offset(100.0, 100.0)]);

        tester.PumpWidget(new Wrap(
            alignment: WrapAlignment.End,
            textDirection: TextDirection.Rtl,
            children:
            [
                new SizedBox(width: 300.0, height: 100.0),
                new SizedBox(width: 300.0, height: 100.0),
                new SizedBox(width: 300.0, height: 100.0),
                new SizedBox(width: 300.0, height: 100.0),
            ]));
        Verify(tester, [new Offset(300.0, 0.0), Offset.Zero, new Offset(300.0, 100.0), new Offset(0.0, 100.0)]);

        tester.PumpWidget(new Wrap(
            textDirection: TextDirection.Ltr,
            verticalDirection: VerticalDirection.Up,
            children:
            [
                new SizedBox(width: 300.0, height: 50.0),
                new SizedBox(width: 300.0, height: 100.0),
                new SizedBox(width: 300.0, height: 100.0),
                new SizedBox(width: 300.0, height: 50.0),
            ]));
        Verify(
            tester,
            [new Offset(0.0, 550.0), new Offset(300.0, 500.0), new Offset(0.0, 400.0), new Offset(300.0, 450.0)]);

        tester.PumpWidget(new Wrap(
            crossAxisAlignment: WrapCrossAlignment.Center,
            textDirection: TextDirection.Ltr,
            verticalDirection: VerticalDirection.Up,
            children:
            [
                new SizedBox(width: 300.0, height: 50.0),
                new SizedBox(width: 300.0, height: 100.0),
                new SizedBox(width: 300.0, height: 100.0),
                new SizedBox(width: 300.0, height: 50.0),
            ]));
        Verify(
            tester,
            [new Offset(0.0, 525.0), new Offset(300.0, 500.0), new Offset(0.0, 400.0), new Offset(300.0, 425.0)]);

        tester.PumpWidget(new Wrap(
            crossAxisAlignment: WrapCrossAlignment.End,
            textDirection: TextDirection.Ltr,
            verticalDirection: VerticalDirection.Up,
            children:
            [
                new SizedBox(width: 300.0, height: 50.0),
                new SizedBox(width: 300.0, height: 100.0),
                new SizedBox(width: 300.0, height: 100.0),
                new SizedBox(width: 300.0, height: 50.0),
            ]));
        Verify(
            tester,
            [new Offset(0.0, 500.0), new Offset(300.0, 500.0), new Offset(0.0, 400.0), new Offset(300.0, 400.0)]);
    }

    [Fact(DisplayName = "Empty wrap")]
    public void EmptyWrap()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Center(child: new Wrap(alignment: WrapAlignment.Center)));
        Assert.Equal(Size.Zero, tester.RenderObject<RenderBox>(Find.ByType<Wrap>()).Size);
    }

    [Fact(DisplayName = "Wrap alignment (LTR)")]
    public void WrapAlignmentLTR()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Wrap(
            alignment: WrapAlignment.Center,
            spacing: 5.0,
            textDirection: TextDirection.Ltr,
            children:
            [
                new SizedBox(width: 100.0, height: 10.0),
                new SizedBox(width: 200.0, height: 20.0),
                new SizedBox(width: 300.0, height: 30.0),
            ]));
        Assert.Equal(new Size(800.0, 600.0), tester.RenderObject<RenderBox>(Find.ByType<Wrap>()).Size);
        Verify(tester, [new Offset(95.0, 0.0), new Offset(200.0, 0.0), new Offset(405.0, 0.0)]);

        tester.PumpWidget(new Wrap(
            alignment: WrapAlignment.SpaceBetween,
            spacing: 5.0,
            textDirection: TextDirection.Ltr,
            children:
            [
                new SizedBox(width: 100.0, height: 10.0),
                new SizedBox(width: 200.0, height: 20.0),
                new SizedBox(width: 300.0, height: 30.0),
            ]));
        Assert.Equal(new Size(800.0, 600.0), tester.RenderObject<RenderBox>(Find.ByType<Wrap>()).Size);
        Verify(tester, [Offset.Zero, new Offset(200.0, 0.0), new Offset(500.0, 0.0)]);

        tester.PumpWidget(new Wrap(
            alignment: WrapAlignment.SpaceAround,
            spacing: 5.0,
            textDirection: TextDirection.Ltr,
            children:
            [
                new SizedBox(width: 100.0, height: 10.0),
                new SizedBox(width: 200.0, height: 20.0),
                new SizedBox(width: 310.0, height: 30.0),
            ]));
        Assert.Equal(new Size(800.0, 600.0), tester.RenderObject<RenderBox>(Find.ByType<Wrap>()).Size);
        Verify(tester, [new Offset(30.0, 0.0), new Offset(195.0, 0.0), new Offset(460.0, 0.0)]);

        tester.PumpWidget(new Wrap(
            alignment: WrapAlignment.SpaceEvenly,
            spacing: 5.0,
            textDirection: TextDirection.Ltr,
            children:
            [
                new SizedBox(width: 100.0, height: 10.0),
                new SizedBox(width: 200.0, height: 20.0),
                new SizedBox(width: 310.0, height: 30.0),
            ]));
        Assert.Equal(new Size(800.0, 600.0), tester.RenderObject<RenderBox>(Find.ByType<Wrap>()).Size);
        Verify(tester, [new Offset(45.0, 0.0), new Offset(195.0, 0.0), new Offset(445.0, 0.0)]);
    }

    [Fact(DisplayName = "Wrap alignment (RTL)")]
    public void WrapAlignmentRTL()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Wrap(
            alignment: WrapAlignment.Center,
            spacing: 5.0,
            textDirection: TextDirection.Rtl,
            children:
            [
                new SizedBox(width: 100.0, height: 10.0),
                new SizedBox(width: 200.0, height: 20.0),
                new SizedBox(width: 300.0, height: 30.0),
            ]));
        Assert.Equal(new Size(800.0, 600.0), tester.RenderObject<RenderBox>(Find.ByType<Wrap>()).Size);
        Verify(tester, [new Offset(605.0, 0.0), new Offset(400.0, 0.0), new Offset(95.0, 0.0)]);

        tester.PumpWidget(new Wrap(
            alignment: WrapAlignment.SpaceBetween,
            spacing: 5.0,
            textDirection: TextDirection.Rtl,
            children:
            [
                new SizedBox(width: 100.0, height: 10.0),
                new SizedBox(width: 200.0, height: 20.0),
                new SizedBox(width: 300.0, height: 30.0),
            ]));
        Assert.Equal(new Size(800.0, 600.0), tester.RenderObject<RenderBox>(Find.ByType<Wrap>()).Size);
        Verify(tester, [new Offset(700.0, 0.0), new Offset(400.0, 0.0), Offset.Zero]);

        tester.PumpWidget(new Wrap(
            alignment: WrapAlignment.SpaceAround,
            spacing: 5.0,
            textDirection: TextDirection.Rtl,
            children:
            [
                new SizedBox(width: 100.0, height: 10.0),
                new SizedBox(width: 200.0, height: 20.0),
                new SizedBox(width: 310.0, height: 30.0),
            ]));
        Assert.Equal(new Size(800.0, 600.0), tester.RenderObject<RenderBox>(Find.ByType<Wrap>()).Size);
        Verify(tester, [new Offset(670.0, 0.0), new Offset(405.0, 0.0), new Offset(30.0, 0.0)]);

        tester.PumpWidget(new Wrap(
            alignment: WrapAlignment.SpaceEvenly,
            spacing: 5.0,
            textDirection: TextDirection.Rtl,
            children:
            [
                new SizedBox(width: 100.0, height: 10.0),
                new SizedBox(width: 200.0, height: 20.0),
                new SizedBox(width: 310.0, height: 30.0),
            ]));
        Assert.Equal(new Size(800.0, 600.0), tester.RenderObject<RenderBox>(Find.ByType<Wrap>()).Size);
        Verify(tester, [new Offset(655.0, 0.0), new Offset(405.0, 0.0), new Offset(45.0, 0.0)]);
    }

    [Fact(DisplayName = "Wrap runAlignment (DOWN)")]
    public void WrapRunAlignmentDOWN()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Wrap(
            runAlignment: WrapAlignment.Center,
            runSpacing: 5.0,
            textDirection: TextDirection.Ltr,
            children:
            [
                new SizedBox(width: 100.0, height: 10.0),
                new SizedBox(width: 200.0, height: 20.0),
                new SizedBox(width: 300.0, height: 30.0),
                new SizedBox(width: 400.0, height: 40.0),
                new SizedBox(width: 500.0, height: 60.0),
            ]));
        Assert.Equal(new Size(800.0, 600.0), tester.RenderObject<RenderBox>(Find.ByType<Wrap>()).Size);
        Verify(
            tester,
            [
                new Offset(0.0, 230.0),
                new Offset(100.0, 230.0),
                new Offset(300.0, 230.0),
                new Offset(0.0, 265.0),
                new Offset(0.0, 310.0),
            ]);

        tester.PumpWidget(new Wrap(
            runAlignment: WrapAlignment.SpaceBetween,
            runSpacing: 5.0,
            textDirection: TextDirection.Ltr,
            children:
            [
                new SizedBox(width: 100.0, height: 10.0),
                new SizedBox(width: 200.0, height: 20.0),
                new SizedBox(width: 300.0, height: 30.0),
                new SizedBox(width: 400.0, height: 40.0),
                new SizedBox(width: 500.0, height: 60.0),
            ]));
        Assert.Equal(new Size(800.0, 600.0), tester.RenderObject<RenderBox>(Find.ByType<Wrap>()).Size);
        Verify(
            tester,
            [
                Offset.Zero,
                new Offset(100.0, 0.0),
                new Offset(300.0, 0.0),
                new Offset(0.0, 265.0),
                new Offset(0.0, 540.0),
            ]);

        tester.PumpWidget(new Wrap(
            runAlignment: WrapAlignment.SpaceAround,
            runSpacing: 5.0,
            textDirection: TextDirection.Ltr,
            children:
            [
                new SizedBox(width: 100.0, height: 10.0),
                new SizedBox(width: 200.0, height: 20.0),
                new SizedBox(width: 300.0, height: 30.0),
                new SizedBox(width: 400.0, height: 40.0),
                new SizedBox(width: 500.0, height: 70.0),
            ]));
        Assert.Equal(new Size(800.0, 600.0), tester.RenderObject<RenderBox>(Find.ByType<Wrap>()).Size);
        Verify(
            tester,
            [
                new Offset(0.0, 75.0),
                new Offset(100.0, 75.0),
                new Offset(300.0, 75.0),
                new Offset(0.0, 260.0),
                new Offset(0.0, 455.0),
            ]);

        tester.PumpWidget(new Wrap(
            runAlignment: WrapAlignment.SpaceEvenly,
            runSpacing: 5.0,
            textDirection: TextDirection.Ltr,
            children:
            [
                new SizedBox(width: 100.0, height: 10.0),
                new SizedBox(width: 200.0, height: 20.0),
                new SizedBox(width: 300.0, height: 30.0),
                new SizedBox(width: 400.0, height: 40.0),
                new SizedBox(width: 500.0, height: 60.0),
            ]));
        Assert.Equal(new Size(800.0, 600.0), tester.RenderObject<RenderBox>(Find.ByType<Wrap>()).Size);
        Verify(
            tester,
            [
                new Offset(0.0, 115.0),
                new Offset(100.0, 115.0),
                new Offset(300.0, 115.0),
                new Offset(0.0, 265.0),
                new Offset(0.0, 425.0),
            ]);
    }

    [Fact(DisplayName = "Wrap runAlignment (UP)")]
    public void WrapRunAlignmentUP()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Wrap(
            runAlignment: WrapAlignment.Center,
            runSpacing: 5.0,
            textDirection: TextDirection.Ltr,
            verticalDirection: VerticalDirection.Up,
            children:
            [
                new SizedBox(width: 100.0, height: 10.0),
                new SizedBox(width: 200.0, height: 20.0),
                new SizedBox(width: 300.0, height: 30.0),
                new SizedBox(width: 400.0, height: 40.0),
                new SizedBox(width: 500.0, height: 60.0),
            ]));
        Assert.Equal(new Size(800.0, 600.0), tester.RenderObject<RenderBox>(Find.ByType<Wrap>()).Size);
        Verify(
            tester,
            [
                new Offset(0.0, 360.0),
                new Offset(100.0, 350.0),
                new Offset(300.0, 340.0),
                new Offset(0.0, 295.0),
                new Offset(0.0, 230.0),
            ]);

        tester.PumpWidget(new Wrap(
            runAlignment: WrapAlignment.SpaceBetween,
            runSpacing: 5.0,
            textDirection: TextDirection.Ltr,
            verticalDirection: VerticalDirection.Up,
            children:
            [
                new SizedBox(width: 100.0, height: 10.0),
                new SizedBox(width: 200.0, height: 20.0),
                new SizedBox(width: 300.0, height: 30.0),
                new SizedBox(width: 400.0, height: 40.0),
                new SizedBox(width: 500.0, height: 60.0),
            ]));
        Assert.Equal(new Size(800.0, 600.0), tester.RenderObject<RenderBox>(Find.ByType<Wrap>()).Size);
        Verify(
            tester,
            [
                new Offset(0.0, 590.0),
                new Offset(100.0, 580.0),
                new Offset(300.0, 570.0),
                new Offset(0.0, 295.0),
                Offset.Zero,
            ]);

        tester.PumpWidget(new Wrap(
            runAlignment: WrapAlignment.SpaceAround,
            runSpacing: 5.0,
            textDirection: TextDirection.Ltr,
            verticalDirection: VerticalDirection.Up,
            children:
            [
                new SizedBox(width: 100.0, height: 10.0),
                new SizedBox(width: 200.0, height: 20.0),
                new SizedBox(width: 300.0, height: 30.0),
                new SizedBox(width: 400.0, height: 40.0),
                new SizedBox(width: 500.0, height: 70.0),
            ]));
        Assert.Equal(new Size(800.0, 600.0), tester.RenderObject<RenderBox>(Find.ByType<Wrap>()).Size);
        Verify(
            tester,
            [
                new Offset(0.0, 515.0),
                new Offset(100.0, 505.0),
                new Offset(300.0, 495.0),
                new Offset(0.0, 300.0),
                new Offset(0.0, 75.0),
            ]);

        tester.PumpWidget(new Wrap(
            runAlignment: WrapAlignment.SpaceEvenly,
            runSpacing: 5.0,
            textDirection: TextDirection.Ltr,
            verticalDirection: VerticalDirection.Up,
            children:
            [
                new SizedBox(width: 100.0, height: 10.0),
                new SizedBox(width: 200.0, height: 20.0),
                new SizedBox(width: 300.0, height: 30.0),
                new SizedBox(width: 400.0, height: 40.0),
                new SizedBox(width: 500.0, height: 60.0),
            ]));
        Assert.Equal(new Size(800.0, 600.0), tester.RenderObject<RenderBox>(Find.ByType<Wrap>()).Size);
        Verify(
            tester,
            [
                new Offset(0.0, 475.0),
                new Offset(100.0, 465.0),
                new Offset(300.0, 455.0),
                new Offset(0.0, 295.0),
                new Offset(0.0, 115.0),
            ]);
    }

    [Fact(DisplayName = "Shrink-wrapping Wrap test")]
    public void ShrinkWrappingWrapTest()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Align(
            alignment: Alignment.TopLeft,
            child: new Wrap(
                alignment: WrapAlignment.End,
                crossAxisAlignment: WrapCrossAlignment.End,
                textDirection: TextDirection.Ltr,
                children:
                [
                    new SizedBox(width: 100.0, height: 10.0),
                    new SizedBox(width: 200.0, height: 20.0),
                    new SizedBox(width: 300.0, height: 30.0),
                    new SizedBox(width: 400.0, height: 40.0),
                ])));
        Assert.Equal(new Size(600.0, 70.0), tester.RenderObject<RenderBox>(Find.ByType<Wrap>()).Size);
        Verify(
            tester,
            [new Offset(0.0, 20.0), new Offset(100.0, 10.0), new Offset(300.0, 0.0), new Offset(200.0, 30.0)]);

        tester.PumpWidget(new Align(
            alignment: Alignment.TopLeft,
            child: new Wrap(
                alignment: WrapAlignment.End,
                crossAxisAlignment: WrapCrossAlignment.End,
                textDirection: TextDirection.Ltr,
                children:
                [
                    new SizedBox(width: 400.0, height: 40.0),
                    new SizedBox(width: 300.0, height: 30.0),
                    new SizedBox(width: 200.0, height: 20.0),
                    new SizedBox(width: 100.0, height: 10.0),
                ])));
        Assert.Equal(new Size(700.0, 60.0), tester.RenderObject<RenderBox>(Find.ByType<Wrap>()).Size);
        Verify(tester, [Offset.Zero, new Offset(400.0, 10.0), new Offset(400.0, 40.0), new Offset(600.0, 50.0)]);
    }

    [Fact(DisplayName = "Wrap spacing test")]
    public void WrapSpacingTest()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Align(
            alignment: Alignment.TopLeft,
            child: new Wrap(
                runSpacing: 10.0,
                textDirection: TextDirection.Ltr,
                children:
                [
                    new SizedBox(width: 500.0, height: 10.0),
                    new SizedBox(width: 500.0, height: 20.0),
                    new SizedBox(width: 500.0, height: 30.0),
                    new SizedBox(width: 500.0, height: 40.0),
                ])));
        Assert.Equal(new Size(500.0, 130.0), tester.RenderObject<RenderBox>(Find.ByType<Wrap>()).Size);
        Verify(tester, [Offset.Zero, new Offset(0.0, 20.0), new Offset(0.0, 50.0), new Offset(0.0, 90.0)]);
    }

    [Fact(DisplayName = "Vertical Wrap test with spacing")]
    public void VerticalWrapTestWithSpacing()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Align(
            alignment: Alignment.TopLeft,
            child: new Wrap(
                direction: Axis.Vertical,
                spacing: 10.0,
                runSpacing: 15.0,
                textDirection: TextDirection.Ltr,
                children:
                [
                    new SizedBox(width: 10.0, height: 250.0),
                    new SizedBox(width: 20.0, height: 250.0),
                    new SizedBox(width: 30.0, height: 250.0),
                    new SizedBox(width: 40.0, height: 250.0),
                    new SizedBox(width: 50.0, height: 250.0),
                    new SizedBox(width: 60.0, height: 250.0),
                ])));
        Assert.Equal(new Size(150.0, 510.0), tester.RenderObject<RenderBox>(Find.ByType<Wrap>()).Size);
        Verify(
            tester,
            [
                Offset.Zero,
                new Offset(0.0, 260.0),
                new Offset(35.0, 0.0),
                new Offset(35.0, 260.0),
                new Offset(90.0, 0.0),
                new Offset(90.0, 260.0),
            ]);

        tester.PumpWidget(new Align(
            alignment: Alignment.TopLeft,
            child: new Wrap(
                spacing: 12.0,
                runSpacing: 8.0,
                textDirection: TextDirection.Ltr,
                children:
                [
                    new SizedBox(width: 10.0, height: 250.0),
                    new SizedBox(width: 20.0, height: 250.0),
                    new SizedBox(width: 30.0, height: 250.0),
                    new SizedBox(width: 40.0, height: 250.0),
                    new SizedBox(width: 50.0, height: 250.0),
                    new SizedBox(width: 60.0, height: 250.0),
                ])));
        Assert.Equal(new Size(270.0, 250.0), tester.RenderObject<RenderBox>(Find.ByType<Wrap>()).Size);
        Verify(
            tester,
            [
                Offset.Zero,
                new Offset(22.0, 0.0),
                new Offset(54.0, 0.0),
                new Offset(96.0, 0.0),
                new Offset(148.0, 0.0),
                new Offset(210.0, 0.0),
            ]);
    }

    [Fact(DisplayName = "Visual overflow generates a clip")]
    public void VisualOverflowGeneratesAClip()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Wrap(
            textDirection: TextDirection.Ltr,
            children: [new SizedBox(width: 500.0, height: 500.0)]));

        PaintAssert.DoesNotPaint(tester.RenderObject<RenderBox>(Find.ByType<Wrap>()), PaintPattern.Paints.ClipRect());

        tester.PumpWidget(new Wrap(
            textDirection: TextDirection.Ltr,
            clipBehavior: Clip.HardEdge,
            children: [new SizedBox(width: 500.0, height: 500.0), new SizedBox(width: 500.0, height: 500.0)]));

        PaintAssert.Paints(tester.RenderObject<RenderBox>(Find.ByType<Wrap>()), PaintPattern.Paints.ClipRect());
    }

    [Fact(DisplayName = "Hit test children in wrap")]
    public void HitTestChildrenInWrap()
    {
        using var tester = new FrameworkDartTester();
        List<string> log = [];

        tester.PumpWidget(new Wrap(
            spacing: 10.0,
            runSpacing: 15.0,
            textDirection: TextDirection.Ltr,
            children:
            [
                new SizedBox(width: 200.0, height: 300.0),
                new SizedBox(width: 200.0, height: 300.0),
                new SizedBox(width: 200.0, height: 300.0),
                new SizedBox(width: 200.0, height: 300.0),
                new SizedBox(
                    width: 200.0,
                    height: 300.0,
                    child: new GestureDetector(behavior: HitTestBehavior.Opaque, onTap: () => log.Add("hit"))),
            ]));

        tester.TapAt(new Offset(209.0, 314.0));
        Assert.Empty(log);

        tester.TapAt(new Offset(211.0, 314.0));
        Assert.Empty(log);

        tester.TapAt(new Offset(209.0, 316.0));
        Assert.Empty(log);

        tester.TapAt(new Offset(211.0, 316.0));
        Assert.Equal((string[])["hit"], log);
    }

    [DebugOnlyFact(DisplayName = "RenderWrap toStringShallow control test")]
    public void RenderWrapToStringShallowControlTest()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Wrap(alignment: WrapAlignment.Center));

        RenderBox wrap = tester.RenderObject<RenderBox>(Find.ByType<Wrap>());
        DartMatchers.HasOneLineDescription(wrap.ToStringShallow());
    }

    [Fact(DisplayName = "RenderWrap toString control test")]
    public void RenderWrapToStringControlTest()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Wrap(
            direction: Axis.Vertical,
            runSpacing: 7.0,
            textDirection: TextDirection.Ltr,
            children:
            [
                new SizedBox(width: 500.0, height: 400.0),
                new SizedBox(width: 500.0, height: 400.0),
                new SizedBox(width: 500.0, height: 400.0),
                new SizedBox(width: 500.0, height: 400.0),
            ]));

        RenderBox wrap = tester.RenderObject<RenderBox>(Find.ByType<Wrap>());
        double width = wrap.GetMinIntrinsicWidth(600.0);
        Assert.Equal(2021.0, width);
    }

    [Fact(DisplayName = "Wrap baseline control test")]
    public void WrapBaselineControlTest()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Center(child: new Baseline(
            baseline: 175.0,
            baselineType: TextBaseline.Alphabetic,
            child: new DefaultTextStyle(
                style: new TextStyle(FontFamily: "FlutterTest", FontSize: 100.0),
                child: new Wrap(
                    textDirection: TextDirection.Ltr,
                    children: [new Text("X", textDirection: TextDirection.Ltr)])))));
        Assert.Equal(new Size(100.0, 100.0), tester.RenderObject<RenderBox>(Find.Text("X")).Size);
        Assert.Equal(new Size(100.0, 200.0), tester.RenderObject<RenderBox>(Find.ByType<Baseline>()).Size);
    }

    [Fact(DisplayName = "Spacing with slight overflow")]
    public void SpacingWithSlightOverflow()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Wrap(
            textDirection: TextDirection.Ltr,
            spacing: 10.0,
            runSpacing: 10.0,
            children:
            [
                new SizedBox(width: 200.0, height: 10.0),
                new SizedBox(width: 200.0, height: 10.0),
                new SizedBox(width: 200.0, height: 10.0),
                new SizedBox(width: 171.0, height: 10.0),
            ]));

        Assert.Equal(new Size(800.0, 600.0), tester.RenderObject<RenderBox>(Find.ByType<Wrap>()).Size);
        Verify(tester, [Offset.Zero, new Offset(210.0, 0.0), new Offset(420.0, 0.0), new Offset(0.0, 20.0)]);
    }

    [Fact(DisplayName = "Object exactly matches container width")]
    public void ObjectExactlyMatchesContainerWidth()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Column(
            children:
            [
                new Wrap(
                    textDirection: TextDirection.Ltr,
                    spacing: 10.0,
                    runSpacing: 10.0,
                    children: [new SizedBox(width: 800.0, height: 10.0)]),
            ]));

        Assert.Equal(new Size(800.0, 10.0), tester.RenderObject<RenderBox>(Find.ByType<Wrap>()).Size);
        Verify(tester, [Offset.Zero]);

        tester.PumpWidget(new Column(
            children:
            [
                new Wrap(
                    textDirection: TextDirection.Ltr,
                    spacing: 10.0,
                    runSpacing: 10.0,
                    children: [new SizedBox(width: 800.0, height: 10.0), new SizedBox(width: 800.0, height: 10.0)]),
            ]));

        Assert.Equal(new Size(800.0, 30.0), tester.RenderObject<RenderBox>(Find.ByType<Wrap>()).Size);
        Verify(tester, [Offset.Zero, new Offset(0.0, 20.0)]);
    }

    [Fact(DisplayName = "Wrap can set and update clipBehavior")]
    public void WrapCanSetAndUpdateClipBehavior()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Wrap(textDirection: TextDirection.Ltr));
        RenderWrap renderObject = tester.AllRenderObjects.OfType<RenderWrap>().First();
        Assert.Equal(Clip.None, renderObject.ClipBehavior);

        tester.PumpWidget(new Wrap(textDirection: TextDirection.Ltr, clipBehavior: Clip.AntiAlias));
        Assert.Equal(Clip.AntiAlias, renderObject.ClipBehavior);
    }

    [Fact(DisplayName = "Horizontal wrap - IntrinsicsHeight")]
    public void HorizontalWrapIntrinsicsHeight()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/48679.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new IntrinsicHeight(child: new ColoredBox(
                color: _green,
                child: new Wrap(
                    children:
                    [
                        new Text("Start", style: new TextStyle(Height: 1.0, FontSize: 16.0)),
                        new Row(children: [new SizedBox(height: 40.0, width: 60.0)]),
                        new Text("End", style: new TextStyle(Height: 1.0, FontSize: 16.0)),
                    ]))))));

        // The row takes up the full width, therefore the "Start" and "End" text
        // are placed before and after it and the total height is the sum of the
        // individual heights.
        Assert.Equal(2 * 16 + 40, tester.GetSize(Find.ByType<IntrinsicHeight>()).Height);
    }

    [Fact(DisplayName = "Vertical wrap - IntrinsicsWidth")]
    public void VerticalWrapIntrinsicsWidth()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/48679.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new IntrinsicWidth(child: new ColoredBox(
                color: _green,
                child: new Wrap(
                    direction: Axis.Vertical,
                    children:
                    [
                        new Text("Start", style: new TextStyle(Height: 1.0, FontSize: 16.0)),
                        new Column(children: [new SizedBox(height: 40.0, width: 60.0)]),
                        new Text("End", style: new TextStyle(Height: 1.0, FontSize: 16.0)),
                    ]))))));

        // The column takes up the full height, therefore the "Start" and "End" text
        // are placed to the left and right of it and the total width is the sum of
        // the individual widths.
        Assert.Equal(5 * 16 + 60 + 3 * 16, tester.GetSize(Find.ByType<IntrinsicWidth>()).Width);
    }

    [Fact(DisplayName = "Wrap alignment flipped spaceInBetween")]
    public void WrapAlignmentFlippedSpaceInBetween()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Wrap(
            textDirection: TextDirection.Rtl,
            alignment: WrapAlignment.SpaceBetween,
            children: [new SizedBox(width: 100.0, height: 100.0)]));
        Assert.Equal(new Size(800.0, 600.0), tester.RenderObject<RenderBox>(Find.ByType<Wrap>()).Size);
        Verify(tester, [new Offset(700.0, 0.0)]);
    }

    private static void Verify(FrameworkDartTester tester, List<Offset> answerKey)
    {
        List<Offset> testAnswers =
            tester.RenderObjectList<RenderBox>(Find.ByType<SizedBox>()).Select(target => target.LocalToGlobal(
            Offset.Zero)).ToList();
        Assert.Equal(answerKey, testAnswers);
    }
}
