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

// Dart parity source: flutter/packages/flutter/test/widgets/shape_decoration_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ShapeDecorationUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly RasterImage RawImage = Await(ImageDecoding.DecodeImageFromList(KTransparentImage));

    private readonly ImageProvider<object> _image =
        new TestImageProvider(new OneFrameImageStreamCompleter(Task.FromResult(new ImageInfo(image: RawImage))));

    [Fact(DisplayName = "ShapeDecoration with BorderDirectional")]
    public void ShapeDecorationWithBorderDirectional()
    {
        var decoration = new ShapeDecoration(Shape: new BorderDirectional(start: new BorderSide(
            color: new Color(0xFFFF0000),
            width: 3.0)));

        Assert.Equal(EdgeInsetsDirectional.Only(start: 3.0), decoration.Padding);
    }

    [Fact(DisplayName = "TestBorder and Directionality - 1")]
    public void TestBorderAndDirectionality1()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> log = [];
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new DecoratedBox(decoration: new ShapeDecoration(
                Shape: new TestBorder(log.Add),
                Color: new Color(0xFF00FF00)))));
        Assert.Equal(
            (string[])
            [
                "getOuterPath Rect.fromLTRB(0.0, 0.0, 800.0, 600.0) TextDirection.ltr",
                "paint Rect.fromLTRB(0.0, 0.0, 800.0, 600.0) TextDirection.ltr",
            ],
            log);
    }

    [Fact(DisplayName = "TestBorder and Directionality - 2")]
    public void TestBorderAndDirectionality2()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> log = [];
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: new DecoratedBox(decoration: new ShapeDecoration(
                Shape: new TestBorder(log.Add),
                Image: new DecorationImage(image: _image)))));
        Assert.Equal(
            (string[])
            [
                "getInnerPath Rect.fromLTRB(0.0, 0.0, 800.0, 600.0) TextDirection.rtl",
                "paint Rect.fromLTRB(0.0, 0.0, 800.0, 600.0) TextDirection.rtl",
            ],
            log);
    }

    [Fact(DisplayName = "Does not crash with directional gradient")]
    public void DoesNotCrashWithDirectionalGradient()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/76967.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: new DecoratedBox(decoration: new ShapeDecoration(
                Gradient: new RadialGradient(
                    focal: AlignmentDirectional.BottomCenter,
                    focalRadius: 5.0,
                    radius: 2.0,
                    colors: [new Color(0xFFFF0000), new Color(0xFF000000)],
                    stops: [0.0, 0.4]),
                Shape: new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(8.0)))))));

        Assert.Null(tester.TakeException());
    }
}
