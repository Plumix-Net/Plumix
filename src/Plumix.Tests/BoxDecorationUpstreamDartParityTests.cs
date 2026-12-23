using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using Path = Plumix.UI.Path;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/widgets/box_decoration_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class BoxDecorationUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "DecoratedBox handles loading images")]
    public void DecoratedBoxHandlesLoadingImages()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<State>(null);
        var completer = new TaskCompletionSource<object?>();
        tester.PumpWidget(new KeyedSubtree(
            key: key,
            child: new DecoratedBox(
                decoration: new BoxDecoration(Image: new DecorationImage(image: new TestImageProvider(
                completer.Task))))));
        Assert.False(tester.Binding.HasScheduledFrame);
        completer.SetResult(null);
        tester.Idle();
        Assert.True(tester.Binding.HasScheduledFrame);
        tester.Pump();
        Assert.False(tester.Binding.HasScheduledFrame);
    }

    [Fact(DisplayName = "Moving a DecoratedBox")]
    public void MovingADecoratedBox()
    {
        using FrameworkDartTester tester = CreateTester();
        var completer = new TaskCompletionSource<object?>();
        Widget subtree = new KeyedSubtree(
            key: new LabeledGlobalKey<State>(null),
            child: new RepaintBoundary(
                child: new DecoratedBox(
                    decoration: new BoxDecoration(Image: new DecorationImage(image: new TestImageProvider(
                completer.Task))))));
        tester.PumpWidget(subtree);
        tester.Idle();
        Assert.False(tester.Binding.HasScheduledFrame);
        tester.PumpWidget(new Container(child: subtree));
        tester.Idle();
        Assert.False(tester.Binding.HasScheduledFrame);
        completer.SetResult(null);
        // schedules microtask, does not run it
        Assert.False(tester.Binding.HasScheduledFrame);
        tester.Idle();
        // runs microtask
        Assert.True(tester.Binding.HasScheduledFrame);
        tester.Pump();
        tester.Idle();
        Assert.False(tester.Binding.HasScheduledFrame);
    }

    [Fact(DisplayName = "Circles can have uniform borders")]
    public void CirclesCanHaveUniformBorders()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Container(
            padding: EdgeInsets.All(50.0),
            decoration: new BoxDecoration(
                Shape: BoxShape.Circle,
                Border: Border.All(width: 10.0, color: new Color(0x80FF00FF)),
                Color: new Color(0xFF00897B))));
    }

    [Fact(DisplayName = "Bordered Container insets its child")]
    public void BorderedContainerInsetsItsChild()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new ValueKey<string>("outerContainer");
        tester.PumpWidget(new Center(child: new Container(
            key: key,
            decoration: new BoxDecoration(Border: Border.All(width: 10.0)),
            child: new SizedBox(width: 25.0, height: 25.0))));
        Assert.Equal(new Size(45.0, 45.0), tester.GetSize(Find.ByKey(key)));
    }

    [Fact(DisplayName = "BoxDecoration paints its border correctly")]
    public void BoxDecorationPaintsItsBorderCorrectly()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/7672
        var key = new ValueKey<string>("Container with BoxDecoration");
        Widget BuildFrame(Border border)
        {
            return new Center(child: new Container(
                key: key,
                width: 100.0,
                height: 50.0,
                decoration: new BoxDecoration(Border: border)));
        }

        var black = new Color(0xFF000000);

        tester.PumpWidget(BuildFrame(Border.All()));
        PaintAssert.Paints(
            Find.ByKey(key),
            PaintPattern.Paints.Rect(color: black, style: PaintingStyle.Stroke, strokeWidth: 1.0));

        tester.PumpWidget(BuildFrame(Border.All(width: 0.0)));
        PaintAssert.Paints(
            Find.ByKey(key),
            PaintPattern.Paints.Rect(color: black, style: PaintingStyle.Stroke, strokeWidth: 0.0));

        var green = new Color(0xFF00FF00);
        var greenSide = new BorderSide(color: green, width: 10.0);

        tester.PumpWidget(BuildFrame(new Border(top: greenSide)));
        PaintAssert.Paints(Find.ByKey(key), PaintPattern.Paints.Path(color: green, style: PaintingStyle.Fill));

        tester.PumpWidget(BuildFrame(new Border(left: greenSide)));
        PaintAssert.Paints(Find.ByKey(key), PaintPattern.Paints.Path(color: green, style: PaintingStyle.Fill));

        tester.PumpWidget(BuildFrame(new Border(right: greenSide)));
        PaintAssert.Paints(Find.ByKey(key), PaintPattern.Paints.Path(color: green, style: PaintingStyle.Fill));

        tester.PumpWidget(BuildFrame(new Border(bottom: greenSide)));
        PaintAssert.Paints(Find.ByKey(key), PaintPattern.Paints.Path(color: green, style: PaintingStyle.Fill));

        var blue = new Color(0xFF0000FF);
        var blueSide = new BorderSide(color: blue, width: 0.0);

        tester.PumpWidget(BuildFrame(new Border(top: blueSide, right: greenSide, bottom: greenSide)));
        PaintAssert.Paints(Find.ByKey(key), PaintPattern.Paints.Path().Path().Path());
    }

    [Fact(DisplayName = "BoxDecoration paints its border correctly")]
    public void BoxDecorationPaintsItsBorderCorrectly2()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/12165
        tester.PumpWidget(new Column(
            children:
            [
                new Container(
                    width: 100.0,
                    height: 100.0,
                    decoration: new BoxDecoration(Border: new Border(
                        top: new BorderSide(width: 10.0, color: new Color(0xFFEEEEEE)),
                        left: new BorderSide(width: 10.0, color: new Color(0xFFFFFFFF)),
                        right: new BorderSide(width: 10.0, color: new Color(0xFFFFFFFF)),
                        bottom: new BorderSide(width: 10.0, color: new Color(0xFFFFFFFF))))),
                new Container(
                    width: 100.0,
                    height: 100.0,
                    decoration: new BoxDecoration(Border: Border.All(width: 10.0, color: new Color(0xFFFFFFFF)))),
                new Container(
                    width: 100.0,
                    height: 100.0,
                    decoration: new BoxDecoration(
                        Border: Border.All(width: 10.0, color: new Color(0xFFFFFFFF)),
                        BorderRadius: BorderRadius.Only(topRight: Radius.Circular(10.0)))),
                new Container(
                    width: 100.0,
                    height: 100.0,
                    decoration: new BoxDecoration(
                        Border: Border.All(width: 10.0, color: new Color(0xFFFFFFFF)),
                        Shape: BoxShape.Circle)),
            ]));
        PaintAssert.Paints(
            Find.ByType<Column>(),
            PaintPattern.Paints
                .Path()
                .Path()
                .Path()
                .Path()
                .Rect(rect: Rect.FromLTRB(355.0, 105.0, 445.0, 195.0))
                .DRRect(
                    outer: RRect.FromLTRBAndCorners(350.0, 200.0, 450.0, 300.0, topRight: Radius.Circular(10.0)),
                    inner: RRect.FromLTRBAndCorners(360.0, 210.0, 440.0, 290.0))
                .Circle(x: 400.0, y: 350.0, radius: 45.0));
    }

    [Fact(DisplayName = "Can hit test on BoxDecoration")]
    public void CanHitTestOnBoxDecoration()
    {
        using FrameworkDartTester tester = CreateTester();
        List<int> itemsTapped = null!;

        var key = new ValueKey<string>("Container with BoxDecoration");
        Widget BuildFrame(Border border)
        {
            itemsTapped = [];
            return new Center(child: new GestureDetector(
                behavior: HitTestBehavior.DeferToChild,
                child: new Container(
                    key: key,
                    width: 100.0,
                    height: 50.0,
                    decoration: new BoxDecoration(Border: border)),
                onTap: () => itemsTapped.Add(1)));
        }

        tester.PumpWidget(BuildFrame(Border.All()));
        Assert.Empty(itemsTapped);

        tester.Tap(Find.ByKey(key));
        Assert.Equal((int[])[1], itemsTapped);

        tester.TapAt(new Offset(350.0, 275.0));
        Assert.Equal((int[])[1, 1], itemsTapped);

        tester.TapAt(new Offset(449.0, 324.0));
        Assert.Equal((int[])[1, 1, 1], itemsTapped);
    }

    [Fact(DisplayName = "Can hit test on BoxDecoration circle")]
    public void CanHitTestOnBoxDecorationCircle()
    {
        using FrameworkDartTester tester = CreateTester();
        List<int> itemsTapped = null!;

        var key = new ValueKey<string>("Container with BoxDecoration");
        Widget BuildFrame(Border border)
        {
            itemsTapped = [];
            return new Center(child: new GestureDetector(
                behavior: HitTestBehavior.DeferToChild,
                child: new Container(
                    key: key,
                    width: 100.0,
                    height: 50.0,
                    decoration: new BoxDecoration(Border: border, Shape: BoxShape.Circle)),
                onTap: () => itemsTapped.Add(1)));
        }

        tester.PumpWidget(BuildFrame(Border.All()));
        Assert.Empty(itemsTapped);

        tester.TapAt(Offset.Zero);
        Assert.Empty(itemsTapped);

        tester.TapAt(new Offset(350.0, 275.0));
        Assert.Empty(itemsTapped);

        tester.TapAt(new Offset(400.0, 300.0));
        Assert.Equal((int[])[1], itemsTapped);

        tester.Tap(Find.ByKey(key));
        Assert.Equal((int[])[1, 1], itemsTapped);
    }

    [Fact(DisplayName = "Can hit test on BoxDecoration border")]
    public void CanHitTestOnBoxDecorationBorder()
    {
        using FrameworkDartTester tester = CreateTester();
        List<int> itemsTapped = null!;
        var key = new ValueKey<string>("Container with BoxDecoration");
        Widget BuildFrame(Border border)
        {
            itemsTapped = [];
            return new Center(child: new GestureDetector(
                behavior: HitTestBehavior.DeferToChild,
                child: new Container(
                    key: key,
                    width: 100.0,
                    height: 50.0,
                    decoration: new BoxDecoration(
                        Border: border,
                        BorderRadius: BorderRadius.All(Radius.Circular(20.0)))),
                onTap: () => itemsTapped.Add(1)));
        }

        tester.PumpWidget(BuildFrame(Border.All()));

        Assert.Empty(itemsTapped);

        tester.TapAt(Offset.Zero);
        Assert.Empty(itemsTapped);

        tester.TapAt(new Offset(350.0, 275.0));
        Assert.Empty(itemsTapped);

        tester.TapAt(new Offset(400.0, 300.0));
        Assert.Equal((int[])[1], itemsTapped);

        tester.Tap(Find.ByKey(key));
        Assert.Equal((int[])[1, 1], itemsTapped);
    }

    [Fact(DisplayName = "BoxDecoration not tap outside rounded angles - Top Left")]
    public void BoxDecorationNotTapOutsideRoundedAnglesTopLeft()
    {
        using FrameworkDartTester tester = CreateTester();
        const double height = 50.0;
        const double width = 50.0;
        const double radius = 12.3;

        List<int> itemsTapped = null!;
        var key = new ValueKey<string>("Container with BoxDecoration");
        Widget BuildFrame(Border border)
        {
            itemsTapped = [];
            return new Align(
                alignment: Alignment.TopLeft,
                child: new GestureDetector(
                    behavior: HitTestBehavior.DeferToChild,
                    child: new Container(
                        key: key,
                        width: width,
                        height: height,
                        decoration: new BoxDecoration(
                            Border: border,
                            BorderRadius: BorderRadius.All(Radius.Circular(radius)))),
                    onTap: () => itemsTapped.Add(1)));
        }

        tester.PumpWidget(BuildFrame(Border.All()));

        Assert.Empty(itemsTapped);
        // x, y
        Offset topLeft = Offset.Zero;
        var borderTopTangent = new Offset(radius - 1.0, 0.0);
        var borderLeftTangent = new Offset(0.0, radius - 1.0);
        //the borderDiagonalOffset is the backslash line
        //\\######@@@
        //#\\###@####
        //##\\@######
        //##@########
        //@##########
        //@##########
        double borderDiagonalOffset = radius - radius * Math.Sqrt(0.5);
        var fartherBorderRadiusPoint = new Offset(borderDiagonalOffset, borderDiagonalOffset);

        tester.TapAt(topLeft);
        Assert.Empty(itemsTapped);

        tester.TapAt(borderTopTangent);
        Assert.Empty(itemsTapped);

        tester.TapAt(borderLeftTangent);
        Assert.Empty(itemsTapped);

        tester.TapAt(fartherBorderRadiusPoint);
        Assert.Empty(itemsTapped);

        tester.Tap(Find.ByKey(key));
        Assert.Equal((int[])[1], itemsTapped);
    }

    [Fact(DisplayName = "BoxDecoration tap inside rounded angles - Top Left")]
    public void BoxDecorationTapInsideRoundedAnglesTopLeft()
    {
        using FrameworkDartTester tester = CreateTester();
        const double height = 50.0;
        const double width = 50.0;
        const double radius = 12.3;

        List<int> itemsTapped = null!;
        var key = new ValueKey<string>("Container with BoxDecoration");
        Widget BuildFrame(Border border)
        {
            itemsTapped = [];
            return new Align(
                alignment: Alignment.TopLeft,
                child: new GestureDetector(
                    behavior: HitTestBehavior.DeferToChild,
                    child: new Container(
                        key: key,
                        width: width,
                        height: height,
                        decoration: new BoxDecoration(
                            Border: border,
                            BorderRadius: BorderRadius.All(Radius.Circular(radius)))),
                    onTap: () => itemsTapped.Add(1)));
        }

        tester.PumpWidget(BuildFrame(Border.All()));

        Assert.Empty(itemsTapped);
        // x, y
        var borderTopTangent = new Offset(radius, 0.0);
        var borderLeftTangent = new Offset(0.0, radius);
        double borderDiagonalOffset = radius - radius * Math.Sqrt(0.5);
        var fartherBorderRadiusPoint = new Offset(borderDiagonalOffset + 1.0, borderDiagonalOffset + 1.0);

        tester.TapAt(borderTopTangent);
        Assert.Equal((int[])[1], itemsTapped);

        tester.TapAt(borderLeftTangent);
        Assert.Equal((int[])[1, 1], itemsTapped);

        tester.TapAt(fartherBorderRadiusPoint);
        Assert.Equal((int[])[1, 1, 1], itemsTapped);

        tester.Tap(Find.ByKey(key));
        Assert.Equal((int[])[1, 1, 1, 1], itemsTapped);
    }

    [Fact(DisplayName = "BoxDecoration rounded angles other corner works")]
    public void BoxDecorationRoundedAnglesOtherCornerWorks()
    {
        using FrameworkDartTester tester = CreateTester();
        const double height = 50.0;
        const double width = 50.0;
        const double radius = 20.0;

        List<int> itemsTapped = null!;
        var key = new ValueKey<string>("Container with BoxDecoration");
        Widget BuildFrame(Border border)
        {
            itemsTapped = [];
            return new Align(
                alignment: Alignment.TopLeft,
                child: new GestureDetector(
                    behavior: HitTestBehavior.DeferToChild,
                    child: new Container(
                        key: key,
                        width: width,
                        height: height,
                        decoration: new BoxDecoration(
                            Border: border,
                            BorderRadius: BorderRadius.All(Radius.Circular(radius)))),
                    onTap: () => itemsTapped.Add(1)));
        }

        tester.PumpWidget(BuildFrame(Border.All()));

        Assert.Empty(itemsTapped);

        tester.Tap(Find.ByKey(key));
        Assert.Equal((int[])[1], itemsTapped);

        // x, y
        var topRightOutside = new Offset(width, 0.0);
        var topRightInside = new Offset(width - radius, radius);
        var bottomRightOutside = new Offset(width, height);
        var bottomRightInside = new Offset(width - radius, height - radius);
        var bottomLeftOutside = new Offset(0.0, height);
        var bottomLeftInside = new Offset(radius, height - radius);
        Offset topLeftOutside = Offset.Zero;
        var topLeftInside = new Offset(radius, radius);

        tester.TapAt(topRightInside);
        Assert.Equal((int[])[1, 1], itemsTapped);

        tester.TapAt(topRightOutside);
        Assert.Equal((int[])[1, 1], itemsTapped);

        tester.TapAt(bottomRightInside);
        Assert.Equal((int[])[1, 1, 1], itemsTapped);

        tester.TapAt(bottomRightOutside);
        Assert.Equal((int[])[1, 1, 1], itemsTapped);

        tester.TapAt(bottomLeftInside);
        Assert.Equal((int[])[1, 1, 1, 1], itemsTapped);

        tester.TapAt(bottomLeftOutside);
        Assert.Equal((int[])[1, 1, 1, 1], itemsTapped);

        tester.TapAt(topLeftInside);
        Assert.Equal((int[])[1, 1, 1, 1, 1], itemsTapped);

        tester.TapAt(topLeftOutside);
        Assert.Equal((int[])[1, 1, 1, 1, 1], itemsTapped);
    }

    [Fact(DisplayName = "BoxDecoration doesn't crash with BorderRadiusDirectional")]
    public void BoxDecorationDoesntCrashWithBorderRadiusDirectional()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/88039
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Container(decoration: new BoxDecoration(
                Border: Border.All(),
                BorderRadius: BorderRadiusDirectional.All(Radius.Circular(1.0))))));
    }

    private sealed class TestImageProvider : ImageProvider<TestImageProvider>
    {
        public Task Future { get; }

        public TestImageProvider(Task future)
        {
            Future = future;
        }

        public override ValueTask<TestImageProvider> ObtainKey(ImageConfiguration configuration)
        {
            return new ValueTask<TestImageProvider>(this);
        }

        protected override ImageStreamCompleter LoadImage(TestImageProvider key, ImageDecoderCallback decode)
        {
            async Task<ImageInfo> Load(RasterImage loaded)
            {
                await Future;
                return new ImageInfo(image: loaded);
            }

            RasterImage image = Await(ImageDecoding.DecodeImageFromList(KTransparentImage));

            return new OneFrameImageStreamCompleter(Load(image));
        }
    }
}
