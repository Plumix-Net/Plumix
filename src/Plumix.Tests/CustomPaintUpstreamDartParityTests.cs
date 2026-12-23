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

// Dart parity source: flutter/packages/flutter/test/widgets/custom_paint_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class CustomPaintUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Control test for custom painting")]
    public void ControlTestForCustomPainting()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string?> log = [];
        tester.PumpWidget(new CustomPaint(
            painter: new TestCustomPainter(log: log, name: "background"),
            foregroundPainter: new TestCustomPainter(log: log, name: "foreground"),
            child: new CustomPaint(painter: new TestCustomPainter(log: log, name: "child"))));

        Assert.Equal((string[])["background", "child", "foreground"], log);
    }

    [DebugOnlyFact(DisplayName = "Throws FlutterError on custom painter incorrect restore/save calls")]
    public void ThrowsFlutterErrorOnCustomPainterIncorrectRestoreSaveCalls()
    {
        using FrameworkDartTester tester = CreateTester();
        var target = new LabeledGlobalKey<State>(null);
        List<string?> log = [];
        tester.PumpWidget(new CustomPaint(key: target, isComplex: true, painter: new TestCustomPainter(log: log)));
        var renderCustom = (RenderCustomPaint)target.CurrentContext!.FindRenderObject()!;
        var paintingContext = new MockPaintingContext();
        MockCanvas canvas = paintingContext.Canvas;

        FlutterError GetError()
        {
            FlutterError error = null!;
            try
            {
                renderCustom.Paint(paintingContext, Offset.Zero);
            }
            catch (FlutterError e)
            {
                error = e;
            }
            return error;
        }

        FlutterError error = GetError();
        Assert.Equal(
            "FlutterError\n"
                + "   The TestCustomPainter#00000() custom painter called canvas.save()\n"
                + "   or canvas.saveLayer() at least 1 more time than it called\n"
                + "   canvas.restore().\n"
                + "   This leaves the canvas in an inconsistent state and will probably\n"
                + "   result in a broken display.\n"
                + "   You must pair each call to save()/saveLayer() with a later\n"
                + "   matching call to restore().\n",
            FrameworkDartTester.IgnoringHashCodes(error.ToStringDeep()));

        canvas.SaveCountDelta = -1;
        error = GetError();
        Assert.Equal(
            "FlutterError\n"
                + "   The TestCustomPainter#00000() custom painter called\n"
                + "   canvas.restore() 1 more time than it called canvas.save() or\n"
                + "   canvas.saveLayer().\n"
                + "   This leaves the canvas in an inconsistent state and will result\n"
                + "   in a broken display.\n"
                + "   You should only call restore() if you first called save() or\n"
                + "   saveLayer().\n",
            FrameworkDartTester.IgnoringHashCodes(error.ToStringDeep()));

        canvas.SaveCountDelta = 2;
        error = GetError();
        Assert.Contains("2 more times", error.ToStringDeep());

        canvas.SaveCountDelta = -2;
        error = GetError();
        Assert.Contains("2 more times", error.ToStringDeep());
    }

    [Fact(DisplayName = "CustomPaint sizing")]
    public void CustomPaintSizing()
    {
        using FrameworkDartTester tester = CreateTester();
        var target = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(new Center(child: new CustomPaint(key: target)));
        Assert.Equal(Size.Zero, target.CurrentContext!.Size);

        tester.PumpWidget(new Center(child: new CustomPaint(key: target, child: new Container())));
        Assert.Equal(new Size(800.0, 600.0), target.CurrentContext!.Size);

        tester.PumpWidget(new Center(child: new CustomPaint(key: target, size: new Size(20.0, 20.0))));
        Assert.Equal(new Size(20.0, 20.0), target.CurrentContext!.Size);

        tester.PumpWidget(new Center(child: new CustomPaint(key: target, size: new Size(2000.0, 100.0))));
        Assert.Equal(new Size(800.0, 100.0), target.CurrentContext!.Size);

        tester.PumpWidget(new Center(child: new CustomPaint(key: target, child: new Container())));
        Assert.Equal(new Size(800.0, 600.0), target.CurrentContext!.Size);

        tester.PumpWidget(new Center(child: new CustomPaint(key: target, child: SizedBox.Shrink())));
        Assert.Equal(Size.Zero, target.CurrentContext!.Size);
    }

    [Fact(DisplayName = "Raster cache hints")]
    public void RasterCacheHints()
    {
        using FrameworkDartTester tester = CreateTester();
        var target = new LabeledGlobalKey<State>(null);

        List<string?> log = [];
        tester.PumpWidget(new CustomPaint(key: target, isComplex: true, painter: new TestCustomPainter(log: log)));
        var renderCustom = (RenderCustomPaint)target.CurrentContext!.FindRenderObject()!;
        Assert.True(renderCustom.IsComplex);
        Assert.False(renderCustom.WillChange);

        tester.PumpWidget(new CustomPaint(
            key: target,
            willChange: true,
            foregroundPainter: new TestCustomPainter(log: log)));
        renderCustom = (RenderCustomPaint)target.CurrentContext!.FindRenderObject()!;
        Assert.False(renderCustom.IsComplex);
        Assert.True(renderCustom.WillChange);
    }

    [DebugOnlyFact(DisplayName = "Raster cache hints cannot be set with null painters")]
    public void RasterCacheHintsCannotBeSetWithNullPainters()
    {
        Assert.ThrowsAny<AssertionError>(() => new CustomPaint(isComplex: true));
        Assert.ThrowsAny<AssertionError>(() => new CustomPaint(willChange: true));
    }

    [Fact(DisplayName = "RenderCustomPaint consults preferred size for intrinsics when it has no child")]
    public void RenderCustomPaintConsultsPreferredSizeForIntrinsicsWhenItHasNoChild()
    {
        var inner = new RenderCustomPaint(preferredSize: new Size(20.0, 30.0));
        Assert.Equal(20.0, inner.GetMinIntrinsicWidth(double.PositiveInfinity));
        Assert.Equal(20.0, inner.GetMaxIntrinsicWidth(double.PositiveInfinity));
        Assert.Equal(30.0, inner.GetMinIntrinsicHeight(double.PositiveInfinity));
        Assert.Equal(30.0, inner.GetMaxIntrinsicHeight(double.PositiveInfinity));
    }

    [Fact(DisplayName = "RenderCustomPaint does not return infinity for its intrinsics")]
    public void RenderCustomPaintDoesNotReturnInfinityForItsIntrinsics()
    {
        var inner = new RenderCustomPaint(preferredSize: Size.Infinite);
        Assert.Equal(0.0, inner.GetMinIntrinsicWidth(double.PositiveInfinity));
        Assert.Equal(0.0, inner.GetMaxIntrinsicWidth(double.PositiveInfinity));
        Assert.Equal(0.0, inner.GetMinIntrinsicHeight(double.PositiveInfinity));
        Assert.Equal(0.0, inner.GetMaxIntrinsicHeight(double.PositiveInfinity));
    }

    [Fact(DisplayName = "CustomPaint does not crash at zero area")]
    public void CustomPaintDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.View.PhysicalSize = Size.Zero;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new CustomPaint())));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<CustomPaint>()));
    }

    private sealed class TestCustomPainter : CustomPainter
    {
        public List<string?> Log { get; }

        public string? Name { get; }

        public TestCustomPainter(List<string?> log, string? name = null)
        {
            Log = log;
            Name = name;
        }

        public override void Paint(Canvas canvas, Size size)
        {
            Log.Add(Name);
        }

        public override bool ShouldRepaint(CustomPainter oldPainter) => true;
    }

    private sealed class MockCanvas() : Canvas(new PictureRecorder())
    {
        public int SaveCount { get; set; } = 0;

        public int SaveCountDelta { get; set; } = 1;

        public override int GetSaveCount()
        {
            return SaveCount += SaveCountDelta;
        }

        public override void Save()
        {
        }
    }

    private sealed class MockPaintingContext() : PaintingContext(new OffsetLayer(), default)
    {
        public override MockCanvas Canvas { get; } = new MockCanvas();
    }
}
