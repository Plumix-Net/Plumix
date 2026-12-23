using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/transitions_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class TransitionsDartParityTests
{
    [Fact(DisplayName = "toString control test")]
    public void ToStringControlTest()
    {
        using var tester = new FrameworkDartTester();
        Widget widget = new FadeTransition(
            opacity: AnimationConstants.KAlwaysCompleteAnimation,
            child: new Text("Ready", textDirection: TextDirection.Ltr));
        _ = widget.ToString();
    }

    private readonly DecorationTween _decorationTween = new DecorationTween(
        begin: new BoxDecoration(
            Color: new Color(0xFFFFFFFF),
            Border: Border.All(width: 4.0),
            BorderRadius: BorderRadius.Zero,
            BoxShadow: [new BoxShadow(color: new Color(0x66000000), blurRadius: 10.0, spreadRadius: 4.0)]),
        end: new BoxDecoration(
            Color: new Color(0xFF000000),
            Border: Border.All(color: new Color(0xFF202020)),
            BorderRadius: BorderRadius.All(Radius.Circular(10.0))));

    private AnimationController _controller = null!;

    private void DecoratedBoxTransitionTestSetUp()
    {
        _controller = new AnimationController(vsync: new TestVSync());
    }

    [Fact(DisplayName = "DecoratedBoxTransition test decoration test")]
    public void DecorationTest()
    {
        using var tester = new FrameworkDartTester();
        DecoratedBoxTransitionTestSetUp();
        var transitionUnderTest = new DecoratedBoxTransition(
            decoration: _decorationTween.Animate(_controller),
            child: new Text("Doesn't matter", textDirection: TextDirection.Ltr));

        tester.PumpWidget(transitionUnderTest);
        RenderDecoratedBox actualBox = tester.RenderObject<RenderDecoratedBox>(Find.ByType<DecoratedBox>());
        var actualDecoration = (BoxDecoration)actualBox.Decoration;

        ColorMatchers.AssertSameColorAs(new Color(0xFFFFFFFF), actualDecoration.Color);
        Assert.Equal(10.0, actualDecoration.BoxShadow![0].BlurRadius);
        Assert.Equal(4.0, actualDecoration.BoxShadow![0].SpreadRadius);
        ColorMatchers.AssertSameColorAs(new Color(0x66000000), actualDecoration.BoxShadow![0].Color);

        _controller.SetValue(0.5);

        tester.Pump();
        actualBox = tester.RenderObject<RenderDecoratedBox>(Find.ByType<DecoratedBox>());
        actualDecoration = (BoxDecoration)actualBox.Decoration;

        ColorMatchers.AssertSameColorAs(new Color(0xFF7F7F7F), actualDecoration.Color);
        Assert.IsAssignableFrom<Border>(actualDecoration.Border);
        var border = (Border)actualDecoration.Border!;
        Assert.Equal(2.5, border.Left.Width);
        Assert.Equal(BorderStyle.Solid, border.Left.Style);
        ColorMatchers.AssertSameColorAs(new Color(0xFF101010), border.Left.Color);
        Assert.Equal(BorderRadius.All(Radius.Circular(5.0)), actualDecoration.BorderRadius);
        Assert.Equal(BoxShape.Rectangle, actualDecoration.Shape);
        Assert.Equal(5.0, actualDecoration.BoxShadow![0].BlurRadius);
        Assert.Equal(2.0, actualDecoration.BoxShadow![0].SpreadRadius);
        // Scaling a shadow doesn't change the color.
        ColorMatchers.AssertSameColorAs(new Color(0x66000000), actualDecoration.BoxShadow![0].Color);

        _controller.SetValue(1.0);

        tester.Pump();
        actualBox = tester.RenderObject<RenderDecoratedBox>(Find.ByType<DecoratedBox>());
        actualDecoration = (BoxDecoration)actualBox.Decoration;

        ColorMatchers.AssertSameColorAs(new Color(0xFF000000), actualDecoration.Color);
        Assert.Null(actualDecoration.BoxShadow);
    }

    [Fact(DisplayName = "DecoratedBoxTransition test animations work with curves test")]
    public void AnimationsWorkWithCurvesTest()
    {
        using var tester = new FrameworkDartTester();
        DecoratedBoxTransitionTestSetUp();
        var curvedAnimation = new CurvedAnimation(parent: _controller, curve: Curves.EaseOut);
        tester.AddTearDown(curvedAnimation.Dispose);
        Animation<Decoration> curvedDecorationAnimation = _decorationTween.Animate(curvedAnimation);

        var transitionUnderTest = new DecoratedBoxTransition(
            decoration: curvedDecorationAnimation,
            position: DecorationPosition.Foreground,
            child: new Text("Doesn't matter", textDirection: TextDirection.Ltr));

        tester.PumpWidget(transitionUnderTest);

        RenderDecoratedBox actualBox = tester.RenderObject<RenderDecoratedBox>(Find.ByType<DecoratedBox>());
        var actualDecoration = (BoxDecoration)actualBox.Decoration;

        ColorMatchers.AssertSameColorAs(new Color(0xFFFFFFFF), actualDecoration.Color);
        Assert.Equal(10.0, actualDecoration.BoxShadow![0].BlurRadius);
        Assert.Equal(4.0, actualDecoration.BoxShadow![0].SpreadRadius);
        ColorMatchers.AssertSameColorAs(new Color(0x66000000), actualDecoration.BoxShadow![0].Color);

        _controller.SetValue(0.5);

        tester.Pump();
        actualBox = tester.RenderObject<RenderDecoratedBox>(Find.ByType<DecoratedBox>());
        actualDecoration = (BoxDecoration)actualBox.Decoration;

        // Same as the test above but the values should be much closer to the
        // tween's end values given the easeOut curve.
        ColorMatchers.AssertSameColorAs(new Color(0xFF505050), actualDecoration.Color);
        Assert.IsAssignableFrom<Border>(actualDecoration.Border);
        var border = (Border)actualDecoration.Border!;
        Assert.Equal(1.9, border.Left.Width, 0.1);
        Assert.Equal(BorderStyle.Solid, border.Left.Style);
        ColorMatchers.AssertSameColorAs(new Color(0xFF151515), border.Left.Color);
        Assert.Equal(6.8, actualDecoration.BorderRadius!.Value.Resolve(TextDirection.Ltr).TopLeft.X, 0.1);
        Assert.Equal(BoxShape.Rectangle, actualDecoration.Shape);
        Assert.Equal(3.1, actualDecoration.BoxShadow![0].BlurRadius, 0.1);
        Assert.Equal(1.2, actualDecoration.BoxShadow![0].SpreadRadius, 0.1);
        // Scaling a shadow doesn't change the color.
        ColorMatchers.AssertSameColorAs(new Color(0x66000000), actualDecoration.BoxShadow![0].Color);
    }

    [Fact(DisplayName = "DecoratedBoxTransition test does not crash at zero area")]
    public void DoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        DecoratedBoxTransitionTestSetUp();
        tester.View.PhysicalSize = Size.Zero;
        var controller = new AnimationController(
            vsync: new TestVSync(),
            value: 1.0,
            duration: TimeSpan.FromSeconds(2));
        tester.AddTearDown(tester.View.Reset);
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new DecoratedBoxTransition(
                decoration: new DecorationTween(
                    begin: new BoxDecoration(Color: new Color(0xFF000000)),
                    end: new BoxDecoration(Color: new Color(0xFFFFFFFF))).Animate(controller),
                child: new Placeholder()))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<DecoratedBoxTransition>()));
    }

    [Fact(DisplayName = "AlignTransition animates")]
    public void Animates()
    {
        using var tester = new FrameworkDartTester();
        var controller = new AnimationController(vsync: new TestVSync());
        tester.AddTearDown(controller.Dispose);
        Animation<AlignmentGeometry> alignmentTween = new Tween<AlignmentGeometry>(
            begin: Alignment.CenterLeft,
            end: Alignment.BottomRight).Animate(controller);
        Widget widget = new AlignTransition(
            alignment: alignmentTween,
            child: new Text("Ready", textDirection: TextDirection.Ltr));

        tester.PumpWidget(widget);

        RenderPositionedBox actualPositionedBox = tester.RenderObject<RenderPositionedBox>(Find.ByType<Align>());

        AlignmentGeometry actualAlignment = actualPositionedBox.Alignment;
        Assert.Equal(Alignment.CenterLeft, actualAlignment);

        controller.SetValue(0.5);
        tester.Pump();
        actualAlignment = actualPositionedBox.Alignment;
        Assert.Equal(new Alignment(0.0, 0.5), actualAlignment);
    }

    [Fact(DisplayName = "AlignTransition keeps width and height factors")]
    public void KeepsWidthAndHeightFactors()
    {
        using var tester = new FrameworkDartTester();
        var controller = new AnimationController(vsync: new TestVSync());
        tester.AddTearDown(controller.Dispose);
        Animation<AlignmentGeometry> alignmentTween = new Tween<AlignmentGeometry>(
            begin: Alignment.CenterLeft,
            end: Alignment.BottomRight).Animate(controller);
        Widget widget = new AlignTransition(
            alignment: alignmentTween,
            widthFactor: 0.3,
            heightFactor: 0.4,
            child: new Text("Ready", textDirection: TextDirection.Ltr));

        tester.PumpWidget(widget);

        Align actualAlign = tester.Widget<Align>(Find.ByType<Align>());

        Assert.Equal(0.3, actualAlign.WidthFactor);
        Assert.Equal(0.4, actualAlign.HeightFactor);
    }

    [Fact(DisplayName = "AlignTransition does not crash at zero area")]
    public void AlignTransitionDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.View.PhysicalSize = Size.Zero;
        var controller = new AnimationController(
            vsync: new TestVSync(),
            value: 1.0,
            duration: TimeSpan.FromSeconds(2));
        var curvedAnimation = new CurvedAnimation(parent: controller, curve: Curves.FastOutSlowIn);
        tester.AddTearDown(tester.View.Reset);
        tester.AddTearDown(controller.Dispose);
        tester.AddTearDown(curvedAnimation.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new AlignTransition(
                alignment: new Tween<AlignmentGeometry>(begin: Alignment.BottomCenter, end: Alignment.BottomRight)
                    .Animate(
                    curvedAnimation),
                child: new Placeholder()))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<AlignTransition>()));
    }

    [Fact(DisplayName = "RelativePositionedTransition animates")]
    public void RelativePositionedTransitionAnimates()
    {
        using var tester = new FrameworkDartTester();
        var controller = new AnimationController(vsync: new TestVSync());
        tester.AddTearDown(controller.Dispose);
        Animation<Rect?> rectTween = new RectTween(
            begin: Rect.FromLTWH(0.0, 0.0, 30.0, 40.0),
            end: Rect.FromLTWH(100.0, 200.0, 100.0, 200.0)).Animate(controller);
        Widget widget = new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Stack(
                alignment: Alignment.CenterLeft,
                children:
                [
                    new RelativePositionedTransition(
                        size: new Size(200.0, 300.0),
                        rect: rectTween,
                        child: new Placeholder()),
                ]));

        tester.PumpWidget(widget);

        Positioned actualPositioned = tester.Widget<Positioned>(Find.ByType<Positioned>());
        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<Placeholder>());

        var actualRect = Rect.FromLTRB(
            actualPositioned.Left!.Value,
            actualPositioned.Top!.Value,
            actualPositioned.Right ?? 0.0,
            actualPositioned.Bottom ?? 0.0);
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 170.0, 260.0), actualRect);
        Assert.Equal(new Size(630.0, 340.0), renderBox.Size);

        controller.SetValue(0.5);
        tester.Pump();
        actualRect = Rect.FromLTRB(
            actualPositioned.Left!.Value,
            actualPositioned.Top!.Value,
            actualPositioned.Right ?? 0.0,
            actualPositioned.Bottom ?? 0.0);
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 170.0, 260.0), actualRect);
        Assert.Equal(new Size(665.0, 420.0), renderBox.Size);
    }

    [Fact(DisplayName = "SizeTransition clamps negative size factors - vertical axis")]
    public void ClampsNegativeSizeFactorsVerticalAxis()
    {
        using var tester = new FrameworkDartTester();
        var controller = new AnimationController(vsync: new TestVSync());
        tester.AddTearDown(controller.Dispose);
        Animation<double> animation = new Tween<double>(begin: -1.0, end: 1.0).Animate(controller);

        Widget widget = new Directionality(
            textDirection: TextDirection.Ltr,
            child: new SizeTransition(sizeFactor: animation, fixedCrossAxisSizeFactor: 2.0, child: new Text("Ready")));

        tester.PumpWidget(widget);

        RenderPositionedBox actualPositionedBox = tester.RenderObject<RenderPositionedBox>(Find.ByType<Align>());
        Assert.Equal(0.0, actualPositionedBox.HeightFactor);
        Assert.Equal(2.0, actualPositionedBox.WidthFactor);

        controller.SetValue(0.0);
        tester.Pump();
        Assert.Equal(0.0, actualPositionedBox.HeightFactor);
        Assert.Equal(2.0, actualPositionedBox.WidthFactor);

        controller.SetValue(0.75);
        tester.Pump();
        Assert.Equal(0.5, actualPositionedBox.HeightFactor);
        Assert.Equal(2.0, actualPositionedBox.WidthFactor);

        controller.SetValue(1.0);
        tester.Pump();
        Assert.Equal(1.0, actualPositionedBox.HeightFactor);
        Assert.Equal(2.0, actualPositionedBox.WidthFactor);
    }

    [Fact(DisplayName = "SizeTransition clamps negative size factors - horizontal axis")]
    public void ClampsNegativeSizeFactorsHorizontalAxis()
    {
        using var tester = new FrameworkDartTester();
        var controller = new AnimationController(vsync: new TestVSync());
        tester.AddTearDown(controller.Dispose);
        Animation<double> animation = new Tween<double>(begin: -1.0, end: 1.0).Animate(controller);

        Widget widget = new Directionality(
            textDirection: TextDirection.Ltr,
            child: new SizeTransition(
                axis: Axis.Horizontal,
                sizeFactor: animation,
                fixedCrossAxisSizeFactor: 1.0,
                child: new Text("Ready")));

        tester.PumpWidget(widget);

        RenderPositionedBox actualPositionedBox = tester.RenderObject<RenderPositionedBox>(Find.ByType<Align>());
        Assert.Equal(0.0, actualPositionedBox.WidthFactor);
        Assert.Equal(1.0, actualPositionedBox.HeightFactor);

        controller.SetValue(0.0);
        tester.Pump();
        Assert.Equal(0.0, actualPositionedBox.WidthFactor);
        Assert.Equal(1.0, actualPositionedBox.HeightFactor);

        controller.SetValue(0.75);
        tester.Pump();
        Assert.Equal(0.5, actualPositionedBox.WidthFactor);
        Assert.Equal(1.0, actualPositionedBox.HeightFactor);

        controller.SetValue(1.0);
        tester.Pump();
        Assert.Equal(1.0, actualPositionedBox.WidthFactor);
        Assert.Equal(1.0, actualPositionedBox.HeightFactor);
    }

    [Fact(DisplayName =
        "SizeTransition with fixedCrossAxisSizeFactor should size its cross axis from its children - vertical axis")]
    public void WithFixedCrossAxisSizeFactorShouldSizeItsCrossAxisFromItsChildrenVerticalAxis()
    {
        using var tester = new FrameworkDartTester();
        var controller = new AnimationController(vsync: new TestVSync());
        tester.AddTearDown(controller.Dispose);
        Animation<double> animation = new Tween<double>(begin: 0.0, end: 1.0).Animate(controller);

        var key = new ValueKey<string>("key");

        Widget widget = new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SizedBox(
                key: key,
                child: new SizeTransition(
                    sizeFactor: animation,
                    fixedCrossAxisSizeFactor: 1.0,
                    child: SizedBox.Square(dimension: 100.0)))));

        tester.PumpWidget(widget);

        RenderPositionedBox actualPositionedBox = tester.RenderObject<RenderPositionedBox>(Find.ByType<Align>());
        Assert.Equal(0.0, actualPositionedBox.HeightFactor);
        Assert.Equal(1.0, actualPositionedBox.WidthFactor);
        Assert.Equal(new Size(100.0, 0.0), tester.GetSize(Find.ByKey(key)));

        controller.SetValue(0.0);
        tester.Pump();
        Assert.Equal(0.0, actualPositionedBox.HeightFactor);
        Assert.Equal(1.0, actualPositionedBox.WidthFactor);
        Assert.Equal(new Size(100.0, 0.0), tester.GetSize(Find.ByKey(key)));

        controller.SetValue(0.5);
        tester.Pump();
        Assert.Equal(0.5, actualPositionedBox.HeightFactor);
        Assert.Equal(1.0, actualPositionedBox.WidthFactor);
        Assert.Equal(new Size(100.0, 50.0), tester.GetSize(Find.ByKey(key)));

        controller.SetValue(1.0);
        tester.Pump();
        Assert.Equal(1.0, actualPositionedBox.HeightFactor);
        Assert.Equal(1.0, actualPositionedBox.WidthFactor);
        Assert.Equal(Size.Square(100.0), tester.GetSize(Find.ByKey(key)));

        controller.SetValue(0.5);
        tester.Pump();
        Assert.Equal(0.5, actualPositionedBox.HeightFactor);
        Assert.Equal(1.0, actualPositionedBox.WidthFactor);
        Assert.Equal(new Size(100.0, 50.0), tester.GetSize(Find.ByKey(key)));

        controller.SetValue(0.0);
        tester.Pump();
        Assert.Equal(0.0, actualPositionedBox.HeightFactor);
        Assert.Equal(1.0, actualPositionedBox.WidthFactor);
        Assert.Equal(new Size(100.0, 0.0), tester.GetSize(Find.ByKey(key)));
    }

    [Fact(DisplayName =
        "SizeTransition with fixedCrossAxisSizeFactor should size its cross axis from its children - horizontal axis")]
    public void WithFixedCrossAxisSizeFactorShouldSizeItsCrossAxisFromItsChildrenHorizontalAxis()
    {
        using var tester = new FrameworkDartTester();
        var controller = new AnimationController(vsync: new TestVSync());
        tester.AddTearDown(controller.Dispose);
        Animation<double> animation = new Tween<double>(begin: 0.0, end: 1.0).Animate(controller);

        var key = new ValueKey<string>("key");

        Widget widget = new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SizedBox(
                key: key,
                child: new SizeTransition(
                    axis: Axis.Horizontal,
                    sizeFactor: animation,
                    fixedCrossAxisSizeFactor: 1.0,
                    child: SizedBox.Square(dimension: 100.0)))));

        tester.PumpWidget(widget);

        RenderPositionedBox actualPositionedBox = tester.RenderObject<RenderPositionedBox>(Find.ByType<Align>());
        Assert.Equal(1.0, actualPositionedBox.HeightFactor);
        Assert.Equal(0.0, actualPositionedBox.WidthFactor);
        Assert.Equal(new Size(0.0, 100.0), tester.GetSize(Find.ByKey(key)));

        controller.SetValue(0.0);
        tester.Pump();
        Assert.Equal(1.0, actualPositionedBox.HeightFactor);
        Assert.Equal(0.0, actualPositionedBox.WidthFactor);
        Assert.Equal(new Size(0.0, 100.0), tester.GetSize(Find.ByKey(key)));

        controller.SetValue(0.5);
        tester.Pump();
        Assert.Equal(1.0, actualPositionedBox.HeightFactor);
        Assert.Equal(0.5, actualPositionedBox.WidthFactor);
        Assert.Equal(new Size(50.0, 100.0), tester.GetSize(Find.ByKey(key)));

        controller.SetValue(1.0);
        tester.Pump();
        Assert.Equal(1.0, actualPositionedBox.HeightFactor);
        Assert.Equal(1.0, actualPositionedBox.WidthFactor);
        Assert.Equal(Size.Square(100.0), tester.GetSize(Find.ByKey(key)));

        controller.SetValue(0.5);
        tester.Pump();
        Assert.Equal(1.0, actualPositionedBox.HeightFactor);
        Assert.Equal(0.5, actualPositionedBox.WidthFactor);
        Assert.Equal(new Size(50.0, 100.0), tester.GetSize(Find.ByKey(key)));

        controller.SetValue(0.0);
        tester.Pump();
        Assert.Equal(1.0, actualPositionedBox.HeightFactor);
        Assert.Equal(0.0, actualPositionedBox.WidthFactor);
        Assert.Equal(new Size(0.0, 100.0), tester.GetSize(Find.ByKey(key)));
    }

    [Fact(DisplayName = "SizeTransition maintains chosen alignment during animation")]
    public void MaintainsChosenAlignmentDuringAnimation()
    {
        using var tester = new FrameworkDartTester();
        var controller = new AnimationController(vsync: new TestVSync());
        tester.AddTearDown(controller.Dispose);
        Animation<double> animation = new Tween<double>(begin: 0.0, end: 1.0).Animate(controller);

        Widget widget = new SizeTransition(
            sizeFactor: animation,
            alignment: Alignment.TopLeft,
            child: SizedBox.Shrink());

        tester.PumpWidget(widget);

        RenderPositionedBox actualPositionedBox = tester.RenderObject<RenderPositionedBox>(Find.ByType<Align>());
        AlignmentGeometry actualAlignment = actualPositionedBox.Alignment;
        Assert.Equal(Alignment.TopLeft, actualAlignment);

        controller.SetValue(0.0);
        tester.Pump();
        actualAlignment = actualPositionedBox.Alignment;
        Assert.Equal(Alignment.TopLeft, actualAlignment);

        controller.SetValue(1.0);
        tester.Pump();
        actualAlignment = actualPositionedBox.Alignment;
        Assert.Equal(Alignment.TopLeft, actualAlignment);
    }

    [Fact(DisplayName = "SizeTransition does not crash at zero area")]
    public void SizeTransitionDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.View.PhysicalSize = Size.Zero;
        var controller = new AnimationController(
            vsync: new TestVSync(),
            value: 1.0,
            duration: TimeSpan.FromSeconds(2));
        var curvedAnimation = new CurvedAnimation(parent: controller, curve: Curves.FastOutSlowIn);
        tester.AddTearDown(tester.View.Reset);
        tester.AddTearDown(controller.Dispose);
        tester.AddTearDown(curvedAnimation.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SizeTransition(
                sizeFactor: curvedAnimation,
                axis: Axis.Horizontal,
                alignment: Alignment.TopLeft,
                child: new Placeholder()))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<SizeTransition>()));
    }

    [Fact(DisplayName = "MatrixTransition animates")]
    public void MatrixTransitionAnimates()
    {
        using var tester = new FrameworkDartTester();
        var controller = new AnimationController(vsync: new TestVSync());
        tester.AddTearDown(controller.Dispose);
        Widget widget = new MatrixTransition(
            alignment: Alignment.TopRight,
            onTransform: value => Matrix4.TranslationValues(value, value, value),
            animation: controller,
            child: new Text("Matrix", textDirection: TextDirection.Ltr));

        tester.PumpWidget(widget);
        Transform actualTransformedBox = tester.Widget<Transform>(Find.ByType<Transform>());
        Matrix4 actualTransform = actualTransformedBox.Matrix;
        Assert.Equal(Matrix4.RotationZ(0.0), actualTransform);

        controller.SetValue(0.5);
        tester.Pump();
        actualTransformedBox = tester.Widget<Transform>(Find.ByType<Transform>());
        actualTransform = actualTransformedBox.Matrix;
        Assert.Equal(
            DartMatchers.Also(
                Matrix4.FromList([1.0, 0.0, 0.0, 0.5, 0.0, 1.0, 0.0, 0.5, 0.0, 0.0, 1.0, 0.5, 0.0, 0.0, 0.0, 1.0]),
                it =>
                {
                    it.Transpose();
                }),
            actualTransform);

        controller.SetValue(0.75);
        tester.Pump();
        actualTransformedBox = tester.Widget<Transform>(Find.ByType<Transform>());
        actualTransform = actualTransformedBox.Matrix;
        Assert.Equal(
            DartMatchers.Also(
                Matrix4.FromList([1.0, 0.0, 0.0, 0.75, 0.0, 1.0, 0.0, 0.75, 0.0, 0.0, 1.0, 0.75, 0.0, 0.0, 0.0, 1.0]),
                it =>
                {
                    it.Transpose();
                }),
            actualTransform);
    }

    [Fact(DisplayName = "MatrixTransition maintains chosen alignment during animation")]
    public void MatrixTransitionMaintainsChosenAlignmentDuringAnimation()
    {
        using var tester = new FrameworkDartTester();
        var controller = new AnimationController(vsync: new TestVSync());
        tester.AddTearDown(controller.Dispose);
        Widget widget = new MatrixTransition(
            alignment: Alignment.TopRight,
            onTransform: value => Matrix4.Identity(),
            animation: controller,
            child: new Text("Matrix", textDirection: TextDirection.Ltr));

        tester.PumpWidget(widget);
        MatrixTransition actualTransformedBox = tester.Widget<MatrixTransition>(Find.ByType<MatrixTransition>());
        Alignment actualAlignment = actualTransformedBox.Alignment;
        Assert.Equal(Alignment.TopRight, actualAlignment);

        controller.SetValue(0.5);
        tester.Pump();
        actualTransformedBox = tester.Widget<MatrixTransition>(Find.ByType<MatrixTransition>());
        actualAlignment = actualTransformedBox.Alignment;
        Assert.Equal(Alignment.TopRight, actualAlignment);
    }

    [Fact(DisplayName = "RotationTransition animates")]
    public void RotationTransitionAnimates()
    {
        using var tester = new FrameworkDartTester();
        var controller = new AnimationController(vsync: new TestVSync());
        tester.AddTearDown(controller.Dispose);
        Widget widget = new RotationTransition(
            alignment: Alignment.TopRight,
            turns: controller,
            child: new Text("Rotation", textDirection: TextDirection.Ltr));

        tester.PumpWidget(widget);
        Transform actualRotatedBox = tester.Widget<Transform>(Find.ByType<Transform>());
        Matrix4 actualTurns = actualRotatedBox.Matrix;
        Assert.Equal(Matrix4.RotationZ(0.0), actualTurns);

        controller.SetValue(0.5);
        tester.Pump();
        actualRotatedBox = tester.Widget<Transform>(Find.ByType<Transform>());
        actualTurns = actualRotatedBox.Matrix;
        DartMatchers.Near(
            DartMatchers.Also(
                Matrix4.FromList([-1.0, 0.0, 0.0, 0.0, 0.0, -1.0, 0.0, 0.0, 0.0, 0.0, 1.0, 0.0, 0.0, 0.0, 0.0, 1.0]),
                it =>
                {
                    it.Transpose();
                }),
            actualTurns);

        controller.SetValue(0.75);
        tester.Pump();
        actualRotatedBox = tester.Widget<Transform>(Find.ByType<Transform>());
        actualTurns = actualRotatedBox.Matrix;
        DartMatchers.Near(
            DartMatchers.Also(
                Matrix4.FromList([0.0, 1.0, 0.0, 0.0, -1.0, 0.0, 0.0, 0.0, 0.0, 0.0, 1.0, 0.0, 0.0, 0.0, 0.0, 1.0]),
                it =>
                {
                    it.Transpose();
                }),
            actualTurns);
    }

    [Fact(DisplayName = "RotationTransition maintains chosen alignment during animation")]
    public void RotationTransitionMaintainsChosenAlignmentDuringAnimation()
    {
        using var tester = new FrameworkDartTester();
        var controller = new AnimationController(vsync: new TestVSync());
        tester.AddTearDown(controller.Dispose);
        Widget widget = new RotationTransition(
            alignment: Alignment.TopRight,
            turns: controller,
            child: new Text("Rotation", textDirection: TextDirection.Ltr));

        tester.PumpWidget(widget);
        RotationTransition actualRotatedBox = tester.Widget<RotationTransition>(Find.ByType<RotationTransition>());
        Alignment actualAlignment = actualRotatedBox.Alignment;
        Assert.Equal(Alignment.TopRight, actualAlignment);

        controller.SetValue(0.5);
        tester.Pump();
        actualRotatedBox = tester.Widget<RotationTransition>(Find.ByType<RotationTransition>());
        actualAlignment = actualRotatedBox.Alignment;
        Assert.Equal(Alignment.TopRight, actualAlignment);
    }

    [Fact(DisplayName = "RotationTransition does not crash at zero area")]
    public void RotationTransitionDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.View.PhysicalSize = Size.Zero;
        var controller = new AnimationController(
            vsync: new TestVSync(),
            value: 1.0,
            duration: TimeSpan.FromSeconds(2));
        var curvedAnimation = new CurvedAnimation(parent: controller, curve: Curves.ElasticOut);
        tester.AddTearDown(tester.View.Reset);
        tester.AddTearDown(controller.Dispose);
        tester.AddTearDown(curvedAnimation.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new RotationTransition(turns: curvedAnimation, child: new Placeholder()))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<RotationTransition>()));
    }

    private static double GetOpacity(FrameworkDartTester tester, string textValue)
    {
        FadeTransition opacityWidget = tester.Widget<FadeTransition>(
            Find.Ancestor(of: Find.Text(textValue), matching: Find.ByType<FadeTransition>()).First);
        return opacityWidget.Opacity.Value;
    }

    [Fact(DisplayName = "FadeTransition animates")]
    public void FadeTransitionAnimates()
    {
        using var tester = new FrameworkDartTester();
        var controller = new AnimationController(vsync: new TestVSync());
        tester.AddTearDown(controller.Dispose);
        Animation<double> animation = new Tween<double>(begin: 0.0, end: 1.0).Animate(controller);
        Widget widget = new Directionality(
            textDirection: TextDirection.Ltr,
            child: new FadeTransition(opacity: animation, child: new Text("Fade In")));

        tester.PumpWidget(widget);

        Assert.Equal(0.0, GetOpacity(tester, "Fade In"));

        controller.SetValue(0.25);
        tester.Pump();
        Assert.Equal(0.25, GetOpacity(tester, "Fade In"));

        controller.SetValue(0.5);
        tester.Pump();
        Assert.Equal(0.5, GetOpacity(tester, "Fade In"));

        controller.SetValue(0.75);
        tester.Pump();
        Assert.Equal(0.75, GetOpacity(tester, "Fade In"));

        controller.SetValue(1.0);
        tester.Pump();
        Assert.Equal(1.0, GetOpacity(tester, "Fade In"));
    }

    private static double SliverFadeTransitionGetOpacity(FrameworkDartTester tester, string textValue)
    {
        SliverFadeTransition opacityWidget = tester.Widget<SliverFadeTransition>(
            Find.Ancestor(of: Find.Text(textValue), matching: Find.ByType<SliverFadeTransition>()).First);
        return opacityWidget.Opacity.Value;
    }

    [Fact(DisplayName = "SliverFadeTransition animates")]
    public void SliverFadeTransitionAnimates()
    {
        using var tester = new FrameworkDartTester();
        var controller = new AnimationController(vsync: new TestVSync());
        tester.AddTearDown(controller.Dispose);
        Animation<double> animation = new Tween<double>(begin: 0.0, end: 1.0).Animate(controller);
        Widget widget = new Localizations(
            locale: new Locale("en", "us"),
            delegates: [DefaultWidgetsLocalizations.Delegate],
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new CustomScrollView(
                        slivers:
                        [
                            new SliverFadeTransition(
                                opacity: animation,
                                sliver: new SliverToBoxAdapter(child: new Text("Fade In"))),
                        ]))));

        tester.PumpWidget(widget);

        Assert.Equal(0.0, SliverFadeTransitionGetOpacity(tester, "Fade In"));

        controller.SetValue(0.25);
        tester.Pump();
        Assert.Equal(0.25, SliverFadeTransitionGetOpacity(tester, "Fade In"));

        controller.SetValue(0.5);
        tester.Pump();
        Assert.Equal(0.5, SliverFadeTransitionGetOpacity(tester, "Fade In"));

        controller.SetValue(0.75);
        tester.Pump();
        Assert.Equal(0.75, SliverFadeTransitionGetOpacity(tester, "Fade In"));

        controller.SetValue(1.0);
        tester.Pump();
        Assert.Equal(1.0, SliverFadeTransitionGetOpacity(tester, "Fade In"));
    }

    [Fact(DisplayName = "MatrixTransition uses ImageFilter when provided with FilterQuality argument")]
    public void UsesImageFilterWhenProvidedWithFilterQualityArgument()
    {
        using var tester = new FrameworkDartTester();
        var controller = new AnimationController(vsync: new TestVSync());
        tester.AddTearDown(controller.Dispose);
        Animation<double> animation = new Tween<double>(begin: 0.0, end: 1.0).Animate(controller);
        Widget widget = new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MatrixTransition(
                animation: animation,
                onTransform: value => Matrix4.Identity(),
                filterQuality: FilterQuality.None,
                child: new Text("Matrix Transition")));

        tester.PumpWidget(widget);

        // Validate that expensive layer is not left in tree before animation has started.
        Assert.DoesNotContain(tester.Layers, layer => layer is ImageFilterLayer);

        controller.SetValue(0.25);
        tester.Pump();

        Assert.Contains(tester.Layers, IsMatrixFilterLayer);

        controller.SetValue(0.5);
        tester.Pump();

        Assert.Contains(tester.Layers, IsMatrixFilterLayer);

        controller.SetValue(0.75);
        tester.Pump();

        Assert.Contains(tester.Layers, IsMatrixFilterLayer);

        controller.SetValue(1.0);
        tester.Pump();

        // Validate that expensive layer is not left in tree after animation has finished.
        Assert.DoesNotContain(tester.Layers, layer => layer is ImageFilterLayer);
    }

    [Fact(DisplayName = "MatrixTransition does not crash at zero area")]
    public void MatrixTransitionDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.View.PhysicalSize = Size.Zero;
        var controller = new AnimationController(
            vsync: new TestVSync(),
            value: 1.0,
            duration: TimeSpan.FromSeconds(2));
        var curvedAnimation = new CurvedAnimation(parent: controller, curve: Curves.Linear);
        tester.AddTearDown(tester.View.Reset);
        tester.AddTearDown(controller.Dispose);
        tester.AddTearDown(curvedAnimation.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new MatrixTransition(
                animation: curvedAnimation,
                onTransform: _ => Matrix4.Identity(),
                child: new Placeholder()))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<MatrixTransition>()));
    }

    [Fact(DisplayName = "ScaleTransition uses ImageFilter when provided with FilterQuality argument")]
    public void ScaleTransitionUsesImageFilterWhenProvidedWithFilterQualityArgument()
    {
        using var tester = new FrameworkDartTester();
        var controller = new AnimationController(vsync: new TestVSync());
        tester.AddTearDown(controller.Dispose);
        Animation<double> animation = new Tween<double>(begin: 0.0, end: 1.0).Animate(controller);
        Widget widget = new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ScaleTransition(
                scale: animation,
                filterQuality: FilterQuality.None,
                child: new Text("Scale Transition")));

        tester.PumpWidget(widget);

        // Validate that expensive layer is not left in tree before animation has started.
        Assert.DoesNotContain(tester.Layers, layer => layer is ImageFilterLayer);

        controller.SetValue(0.25);
        tester.Pump();

        Assert.Contains(tester.Layers, IsMatrixFilterLayer);

        controller.SetValue(0.5);
        tester.Pump();

        Assert.Contains(tester.Layers, IsMatrixFilterLayer);

        controller.SetValue(0.75);
        tester.Pump();

        Assert.Contains(tester.Layers, IsMatrixFilterLayer);

        controller.SetValue(1.0);
        tester.Pump();

        // Validate that expensive layer is not left in tree after animation has finished.
        Assert.DoesNotContain(tester.Layers, layer => layer is ImageFilterLayer);
    }

    [Fact(DisplayName = "ScaleTransition does not crash at zero area")]
    public void ScaleTransitionDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.View.PhysicalSize = Size.Zero;
        var controller = new AnimationController(
            vsync: new TestVSync(),
            value: 1.0,
            duration: TimeSpan.FromSeconds(2));
        tester.AddTearDown(tester.View.Reset);
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new ScaleTransition(scale: controller, child: new Placeholder()))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<ScaleTransition>()));
    }

    [Fact(DisplayName = "RotationTransition uses ImageFilter when provided with FilterQuality argument")]
    public void RotationTransitionUsesImageFilterWhenProvidedWithFilterQualityArgument()
    {
        using var tester = new FrameworkDartTester();
        var controller = new AnimationController(vsync: new TestVSync());
        tester.AddTearDown(controller.Dispose);
        Animation<double> animation = new Tween<double>(begin: 0.0, end: 1.0).Animate(controller);
        Widget widget = new Directionality(
            textDirection: TextDirection.Ltr,
            child: new RotationTransition(
                turns: animation,
                filterQuality: FilterQuality.None,
                child: new Text("Scale Transition")));

        tester.PumpWidget(widget);

        // Validate that expensive layer is not left in tree before animation has started.
        Assert.DoesNotContain(tester.Layers, layer => layer is ImageFilterLayer);

        controller.SetValue(0.25);
        tester.Pump();

        Assert.Contains(tester.Layers, IsMatrixFilterLayer);

        controller.SetValue(0.5);
        tester.Pump();

        Assert.Contains(tester.Layers, IsMatrixFilterLayer);

        controller.SetValue(0.75);
        tester.Pump();

        Assert.Contains(tester.Layers, IsMatrixFilterLayer);

        controller.SetValue(1.0);
        tester.Pump();

        // Validate that expensive layer is not left in tree after animation has finished.
        Assert.DoesNotContain(tester.Layers, layer => layer is ImageFilterLayer);
    }

    [Fact(DisplayName = "Builders AnimatedBuilder rebuilds when changed")]
    public void RebuildsWhenChanged()
    {
        using var tester = new FrameworkDartTester();
        var redrawKey = new LabeledGlobalKey<RedrawCounterState>(null);
        var notifier = new ChangeNotifier();
        tester.AddTearDown(notifier.Dispose);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new AnimatedBuilder(
                animation: notifier,
                builder: (context, child) => new RedrawCounter(key: redrawKey, child: child))));

        Assert.Equal(1, redrawKey.CurrentState!.Redraws);
        tester.Pump();
        Assert.Equal(1, redrawKey.CurrentState!.Redraws);
        notifier.NotifyListeners();
        tester.Pump();
        Assert.Equal(2, redrawKey.CurrentState!.Redraws);

        // Pump a few more times to make sure that we don't rebuild unnecessarily.
        tester.Pump();
        tester.Pump();
        Assert.Equal(2, redrawKey.CurrentState!.Redraws);
    }

    [Fact(DisplayName = "Builders AnimatedBuilder doesn't rebuild the child")]
    public void DoesntRebuildTheChild()
    {
        using var tester = new FrameworkDartTester();
        var redrawKey = new LabeledGlobalKey<RedrawCounterState>(null);
        var redrawKeyChild = new LabeledGlobalKey<RedrawCounterState>(null);
        var notifier = new ChangeNotifier();
        tester.AddTearDown(notifier.Dispose);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new AnimatedBuilder(
                animation: notifier,
                builder: (context, child) => new RedrawCounter(key: redrawKey, child: child),
                child: new RedrawCounter(key: redrawKeyChild))));

        Assert.Equal(1, redrawKey.CurrentState!.Redraws);
        Assert.Equal(1, redrawKeyChild.CurrentState!.Redraws);
        tester.Pump();
        Assert.Equal(1, redrawKey.CurrentState!.Redraws);
        Assert.Equal(1, redrawKeyChild.CurrentState!.Redraws);
        notifier.NotifyListeners();
        tester.Pump();
        Assert.Equal(2, redrawKey.CurrentState!.Redraws);
        Assert.Equal(1, redrawKeyChild.CurrentState!.Redraws);

        // Pump a few more times to make sure that we don't rebuild unnecessarily.
        tester.Pump();
        tester.Pump();
        Assert.Equal(2, redrawKey.CurrentState!.Redraws);
        Assert.Equal(1, redrawKeyChild.CurrentState!.Redraws);
    }

    [Fact(DisplayName = "Builders AnimatedBuilder does not crash at zero area")]
    public void BuildersAnimatedBuilderDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.View.PhysicalSize = Size.Zero;
        var controller = new AnimationController(
            vsync: new TestVSync(),
            value: 1.0,
            duration: TimeSpan.FromSeconds(2));
        tester.AddTearDown(tester.View.Reset);
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new AnimatedBuilder(
                animation: controller,
                builder: (context, child) => new Text("X"),
                child: new Placeholder()))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<AnimatedBuilder>()));
    }

    [Fact(DisplayName = "Builders ListenableBuilder  rebuilds when changed")]
    public void BuildersListenableBuilderRebuildsWhenChanged()
    {
        using var tester = new FrameworkDartTester();
        var redrawKey = new LabeledGlobalKey<RedrawCounterState>(null);
        var notifier = new ChangeNotifier();
        tester.AddTearDown(notifier.Dispose);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListenableBuilder(
                listenable: notifier,
                builder: (context, child) => new RedrawCounter(key: redrawKey, child: child))));

        Assert.Equal(1, redrawKey.CurrentState!.Redraws);
        tester.Pump();
        Assert.Equal(1, redrawKey.CurrentState!.Redraws);
        notifier.NotifyListeners();
        tester.Pump();
        Assert.Equal(2, redrawKey.CurrentState!.Redraws);

        // Pump a few more times to make sure that we don't rebuild unnecessarily.
        tester.Pump();
        tester.Pump();
        Assert.Equal(2, redrawKey.CurrentState!.Redraws);
    }

    [Fact(DisplayName = "Builders ListenableBuilder doesn't rebuild the child")]
    public void BuildersListenableBuilderDoesntRebuildTheChild()
    {
        using var tester = new FrameworkDartTester();
        var redrawKey = new LabeledGlobalKey<RedrawCounterState>(null);
        var redrawKeyChild = new LabeledGlobalKey<RedrawCounterState>(null);
        var notifier = new ChangeNotifier();
        tester.AddTearDown(notifier.Dispose);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListenableBuilder(
                listenable: notifier,
                builder: (context, child) => new RedrawCounter(key: redrawKey, child: child),
                child: new RedrawCounter(key: redrawKeyChild))));

        Assert.Equal(1, redrawKey.CurrentState!.Redraws);
        Assert.Equal(1, redrawKeyChild.CurrentState!.Redraws);
        tester.Pump();
        Assert.Equal(1, redrawKey.CurrentState!.Redraws);
        Assert.Equal(1, redrawKeyChild.CurrentState!.Redraws);
        notifier.NotifyListeners();
        tester.Pump();
        Assert.Equal(2, redrawKey.CurrentState!.Redraws);
        Assert.Equal(1, redrawKeyChild.CurrentState!.Redraws);

        // Pump a few more times to make sure that we don't rebuild unnecessarily.
        tester.Pump();
        tester.Pump();
        Assert.Equal(2, redrawKey.CurrentState!.Redraws);
        Assert.Equal(1, redrawKeyChild.CurrentState!.Redraws);
    }

    [Fact(DisplayName = "Builders ListenableBuilder does not crash at zero area")]
    public void BuildersListenableBuilderDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.View.PhysicalSize = Size.Zero;
        var focusNode = new FocusNode();
        tester.AddTearDown(tester.View.Reset);
        tester.AddTearDown(focusNode.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new ListenableBuilder(
                listenable: focusNode,
                builder: (_, _) => new Placeholder()))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<ListenableBuilder>()));
    }

    [Fact(DisplayName = "DefaultTextStyleTransition does not crash at zero area")]
    public void DefaultTextStyleTransitionDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.View.PhysicalSize = Size.Zero;
        var controller = new AnimationController(
            vsync: new TestVSync(),
            value: 1.0,
            duration: TimeSpan.FromSeconds(2));
        tester.AddTearDown(tester.View.Reset);
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new DefaultTextStyleTransition(
                style: new TextStyleTween(begin: new TextStyle(FontSize: 20.0), end: new TextStyle(FontSize: 30.0))
                    .Animate(
                    controller),
                child: new Placeholder()))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<DefaultTextStyleTransition>()));
    }

    private sealed class RedrawCounter : StatefulWidget
    {
        public Widget? Child { get; }

        public RedrawCounter(Key? key = null, Widget? child = null) : base(key: key)
        {
            Child = child;
        }

        public override State CreateState() => new RedrawCounterState();
    }

    private sealed class RedrawCounterState : State<RedrawCounter>
    {
        public int Redraws { get; set; } = 0;

        public override Widget Build(BuildContext context)
        {
            Redraws += 1;
            return new SizedBox(child: Widget.Child);
        }
    }

    private static bool IsMatrixFilterLayer(Layer layer) =>
        layer is ImageFilterLayer { ImageFilter: { } filter }
        && filter.ToString()!.StartsWith("ImageFilter.matrix(", StringComparison.Ordinal);
}
