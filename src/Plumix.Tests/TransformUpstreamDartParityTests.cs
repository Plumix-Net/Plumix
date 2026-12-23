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

// Dart parity source: flutter/packages/flutter/test/widgets/transform_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class TransformUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Transform origin")]
    public void TransformOrigin()
    {
        using FrameworkDartTester tester = CreateTester();
        bool didReceiveTap = false;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Stack(
                children:
                [
                    new Positioned(
                        top: 100.0,
                        left: 100.0,
                        child: new Container(width: 100.0, height: 100.0, color: new Color(0xFF0000FF))),
                    new Positioned(
                        top: 100.0,
                        left: 100.0,
                        child: SizedBox.Square(
                            dimension: 100.0,
                            child: new Transform(
                                transform: Matrix4.Diagonal3Values(0.5, 0.5, 1.0),
                                origin: new Offset(100.0, 50.0),
                                child: new GestureDetector(
                                    onTap: () => didReceiveTap = true,
                                    child: new Container(color: new Color(0xFF00FFFF)))))),
                ])));

        Assert.False(didReceiveTap);
        tester.TapAt(new Offset(110.0, 110.0));
        Assert.False(didReceiveTap);
        tester.TapAt(new Offset(190.0, 150.0));
        Assert.True(didReceiveTap);
    }

    [Fact(DisplayName = "Transform.scale")]
    public void TransformScale()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(Transform.Scale(scale: 2.0, child: new RepaintBoundary(child: new Container())));

        List<Layer> layers = tester.Layers;
        layers.RemoveAll(layer => layer is not TransformLayer);
        Assert.Equal(2, layers.Count);
        // The first transform is from the render view.
        var layer = (TransformLayer)layers[1];
        Matrix4 transform = layer.Transform!;
        Assert.Equal(
            [2.0, 0.0, 0.0, 0.0, 0.0, 2.0, 0.0, 0.0, 0.0, 0.0, 1.0, 0.0, -400.0, -300.0, 0.0, 1.0],
            transform.Storage);
    }

    [Fact(DisplayName = "Transform with nan value short-circuits rendering")]
    public void TransformWithNanValueShortCircuitsRendering()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Transform(
            transform: DartMatchers.Also(
                Matrix4.Identity(),
                it =>
                {
                    it.Storage[0] = double.NaN;
                }),
            child: new RepaintBoundary(child: new Container())));

        Assert.Equal(1, tester.Layers.Count);
    }

    [Fact(DisplayName = "Transform with inf value short-circuits rendering")]
    public void TransformWithInfValueShortCircuitsRendering()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Transform(
            transform: DartMatchers.Also(
                Matrix4.Identity(),
                it =>
                {
                    it.Storage[0] = double.PositiveInfinity;
                }),
            child: new RepaintBoundary(child: new Container())));

        Assert.Equal(1, tester.Layers.Count);
    }

    [Fact(DisplayName = "Transform with -inf value short-circuits rendering")]
    public void TransformWithInfValueShortCircuitsRendering2()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Transform(
            transform: DartMatchers.Also(
                Matrix4.Identity(),
                it =>
                {
                    it.Storage[0] = double.NegativeInfinity;
                }),
            child: new RepaintBoundary(child: new Container())));

        Assert.Equal(1, tester.Layers.Count);
    }

    private static Widget GenerateTransform(bool needsCompositing, double angle)
    {
        Widget customPaint = new CustomPaint(painter: new TestRectPainter());
        return new Transform(
            transform: MatrixUtils.CreateCylindricalProjectionTransform(
                radius: 100.0,
                angle: angle,
                perspective: 0.003),
            child: needsCompositing ? new RepaintBoundary(child: customPaint) : customPaint);
    }

    [Fact(DisplayName = "3D transform renders the same with or without needsCompositing")]
    public void T3DTransformRendersTheSameWithOrWithoutNeedsCompositing()
    {
        using FrameworkDartTester tester = CreateTester();
        for (double angle = 0.0; angle <= Math.PI / 4.0; angle += 0.01)
        {
            tester.PumpWidget(new RepaintBoundary(child: GenerateTransform(true, angle)));
            RenderBox renderBox = tester.RenderView.Child!;
            var layer = (OffsetLayer)renderBox.DebugLayer!;
            RasterImage imageWithCompositing = Await(layer.ToImage(renderBox.PaintBounds));

            tester.PumpWidget(new RepaintBoundary(child: GenerateTransform(false, angle)));
            RasterImage actual =
                Await(((OffsetLayer)tester.RenderView.Child!.DebugLayer!).ToImage(renderBox.PaintBounds));
            Assert.Equal(PixelsOf(imageWithCompositing), PixelsOf(actual));
        }
    }

    [DebugOnlyFact(DisplayName =
        "Transform.scale() does not accept all three 'scale', 'scaleX' and 'scaleY' parameters to be non-null")]
    public void TransformScaleDoesNotAcceptAllThreeScaleScaleXAndScaleYParametersToBeNonNull()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.ThrowsAny<AssertionError>(() => tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: Transform.Scale(
                scale: 1.0,
                scaleX: 1.0,
                scaleY: 1.0,
                child: new SizedBox(height: 100.0, width: 100.0))))));
    }

    [DebugOnlyFact(DisplayName =
        "Transform.scale() needs at least one of 'scale', 'scaleX' and 'scaleY' to be non-null, otherwise "
        + "throws AssertionError")]
    public void TransformScaleNeedsAtLeastOneOfScaleScaleXAndScaleYToBeNonNullOtherwiseThrowsAss()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.ThrowsAny<AssertionError>(() => tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: Transform.Scale(child: new SizedBox(height: 100.0, width: 100.0))))));
    }

    [Fact(DisplayName = "Transform.scale() scales widget uniformly with 'scale' parameter")]
    public void TransformScaleScalesWidgetUniformlyWithScaleParameter()
    {
        using FrameworkDartTester tester = CreateTester();
        const double scale = 1.5;
        const double height = 100.0;
        const double width = 150.0;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: SizedBox.Square(
                dimension: 400.0,
                child: new Center(child: Transform.Scale(
                    scale: scale,
                    child: new Container(height: height, width: width, decoration: new BoxDecoration()))))));

        var target = new Size(width * scale, height * scale);

        Assert.Equal(
            target.BottomRight(tester.GetTopLeft(Find.ByType<Container>())),
            tester.GetBottomRight(Find.ByType<Container>()));
    }

    [Fact(DisplayName = "Transform.scale() scales widget according to 'scaleX' and 'scaleY'")]
    public void TransformScaleScalesWidgetAccordingToScaleXAndScaleY()
    {
        using FrameworkDartTester tester = CreateTester();
        const double scaleX = 1.5;
        const double scaleY = 1.2;
        const double height = 100.0;
        const double width = 150.0;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: SizedBox.Square(
                dimension: 400.0,
                child: new Center(child: Transform.Scale(
                    scaleX: scaleX,
                    scaleY: scaleY,
                    child: new Container(height: height, width: width, decoration: new BoxDecoration()))))));

        var target = new Size(width * scaleX, height * scaleY);

        Assert.Equal(
            target.BottomRight(tester.GetTopLeft(Find.ByType<Container>())),
            tester.GetBottomRight(Find.ByType<Container>()));
    }

    [Fact(DisplayName = "Transform.flip does flip child correctly")]
    public void TransformFlipDoesFlipChildCorrectly()
    {
        using FrameworkDartTester tester = CreateTester();
        var topRight = new Offset(60.0, 20.0);
        var bottomLeft = new Offset(20.0, 60.0);
        var bottomRight = new Offset(60.0, 60.0);

        bool tappedRed = false;

        Widget square = SizedBox.Square(dimension: 40.0);
        Widget child = new Column(
            mainAxisSize: MainAxisSize.Min,
            children:
            [
                new Row(
                    mainAxisSize: MainAxisSize.Min,
                    children:
                    [
                        new GestureDetector(
                            onTap: () => tappedRed = true,
                            child: new ColoredBox(color: new Color(0xffff0000), child: square)),
                        new ColoredBox(color: new Color(0xff00ff00), child: square),
                    ]),
                new Row(
                    mainAxisSize: MainAxisSize.Min,
                    children:
                    [
                        new ColoredBox(color: new Color(0xff0000ff), child: square),
                        new ColoredBox(color: new Color(0xffeeff00), child: square),
                    ]),
            ]);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Align(alignment: Alignment.TopLeft, child: Transform.Flip(flipX: true, child: child))));

        tester.PumpAndSettle();

        tester.TapAt(topRight);

        Assert.True(tappedRed, "Transform.flip cannot flipX");

        tappedRed = false;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Align(alignment: Alignment.TopLeft, child: Transform.Flip(flipY: true, child: child))));

        tester.PumpAndSettle();

        tester.TapAt(bottomLeft);

        Assert.True(tappedRed, "Transform.flip cannot flipY");

        tappedRed = false;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Align(
                alignment: Alignment.TopLeft,
                child: Transform.Flip(flipX: true, flipY: true, child: child))));

        tester.PumpAndSettle();

        tester.TapAt(bottomRight);

        Assert.True(tappedRed, "Transform.flip cannot flipX and flipY together");
    }

    private sealed class TestRectPainter : CustomPainter
    {
        public override void Paint(Canvas canvas, Size size)
        {
            canvas.DrawRect(
                new Offset(200.0, 200.0) & new Size(10.0, 10.0),
                new Paint() { Color = new Color(0xFFFF0000) });
        }

        public override bool ShouldRepaint(CustomPainter oldDelegate) => true;
    }
}
