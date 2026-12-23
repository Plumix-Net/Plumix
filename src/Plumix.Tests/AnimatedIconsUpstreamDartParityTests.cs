using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using Path = Plumix.UI.Path;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/animated_icons_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class AnimatedIconsUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "IconTheme color")]
    public void IconThemeColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new IconTheme(
                data: new IconThemeData(Color: new Color(0xFF666666)),
                child: new AnimatedIcon(
                    progress: new AlwaysStoppedAnimation<double>(0.0),
                    icon: AnimatedIcons.ArrowMenu))));
        CustomPaint customPaint = tester.Widget<CustomPaint>(Find.ByType<CustomPaint>());
        var canvas = new MockCanvas();
        customPaint.Painter!.Paint(canvas, new Size(48.0, 48.0));
        ExpectColor(0xFF666666, canvas.CapturedPaint);
    }

    [Fact(DisplayName = "IconTheme opacity")]
    public void IconThemeOpacity()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new IconTheme(
                data: new IconThemeData(Color: new Color(0xFF666666), Opacity: 0.5),
                child: new AnimatedIcon(
                    progress: new AlwaysStoppedAnimation<double>(0.0),
                    icon: AnimatedIcons.ArrowMenu))));
        CustomPaint customPaint = tester.Widget<CustomPaint>(Find.ByType<CustomPaint>());
        var canvas = new MockCanvas();
        customPaint.Painter!.Paint(canvas, new Size(48.0, 48.0));
        ExpectColor(0x80666666, canvas.CapturedPaint);
    }

    [Fact(DisplayName = "color overrides IconTheme color")]
    public void ColorOverridesIconThemeColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new IconTheme(
                data: new IconThemeData(Color: new Color(0xFF666666)),
                child: new AnimatedIcon(
                    progress: new AlwaysStoppedAnimation<double>(0.0),
                    icon: AnimatedIcons.ArrowMenu,
                    color: new Color(0xFF0000FF)))));
        CustomPaint customPaint = tester.Widget<CustomPaint>(Find.ByType<CustomPaint>());
        var canvas = new MockCanvas();
        customPaint.Painter!.Paint(canvas, new Size(48.0, 48.0));
        ExpectColor(0xFF0000FF, canvas.CapturedPaint);
    }

    [Fact(DisplayName = "IconTheme size")]
    public void IconThemeSize()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new IconTheme(
                data: new IconThemeData(Color: new Color(0xFF666666), Size: 12.0),
                child: new AnimatedIcon(
                    progress: new AlwaysStoppedAnimation<double>(0.0),
                    icon: AnimatedIcons.ArrowMenu))));
        CustomPaint customPaint = tester.Widget<CustomPaint>(Find.ByType<CustomPaint>());
        var canvas = new MockCanvas();
        customPaint.Painter!.Paint(canvas, new Size(12.0, 12.0));
        // arrow_menu default size is 48x48 so we expect it to be scaled by 0.25.
        Assert.Equal(0.25, canvas.CapturedSx);
        Assert.Equal(0.25, canvas.CapturedSy);
    }

    [Fact(DisplayName = "size overridesIconTheme size")]
    public void SizeOverridesIconThemeSize()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new IconTheme(
                data: new IconThemeData(Color: new Color(0xFF666666), Size: 12.0),
                child: new AnimatedIcon(
                    progress: new AlwaysStoppedAnimation<double>(0.0),
                    icon: AnimatedIcons.ArrowMenu,
                    size: 96.0))));
        CustomPaint customPaint = tester.Widget<CustomPaint>(Find.ByType<CustomPaint>());
        var canvas = new MockCanvas();
        customPaint.Painter!.Paint(canvas, new Size(12.0, 12.0));
        // arrow_menu default size is 48x48 so we expect it to be scaled by 2.
        Assert.Equal(2.0, canvas.CapturedSx);
        Assert.Equal(2.0, canvas.CapturedSy);
    }

    [Fact(DisplayName = "Semantic label")]
    public void SemanticLabel()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new AnimatedIcon(
                progress: new AlwaysStoppedAnimation<double>(0.0),
                icon: AnimatedIcons.ArrowMenu,
                size: 96.0,
                semanticLabel: "a label")));

        Assert.NotEmpty(semantics.NodesWith(label: "a label"));

        semantics.Dispose();
    }

    [Fact(DisplayName = "Inherited text direction rtl")]
    public void InheritedTextDirectionRtl()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: new IconTheme(
                data: new IconThemeData(Color: new Color(0xFF666666)),
                child: new RepaintBoundary(child: new AnimatedIcon(
                    progress: new AlwaysStoppedAnimation<double>(0.0),
                    icon: AnimatedIcons.ArrowMenu)))));
        CustomPaint customPaint = tester.Widget<CustomPaint>(Find.ByType<CustomPaint>());
        var canvas = new MockCanvas();
        customPaint.Painter!.Paint(canvas, new Size(48.0, 48.0));
        Assert.Equal(
            new List<RecordedCanvasCall> {
                new RecordedRotate(Math.PI),
                new RecordedTranslate(-48.0, -48.0),
                new RecordedScale(0.5, 0.5)
             },
            canvas.Invocations);
    }

    [Fact(DisplayName = "Inherited text direction ltr")]
    public void InheritedTextDirectionLtr()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new IconTheme(
                data: new IconThemeData(Color: new Color(0xFF666666)),
                child: new RepaintBoundary(child: new AnimatedIcon(
                    progress: new AlwaysStoppedAnimation<double>(0.0),
                    icon: AnimatedIcons.ArrowMenu)))));
        CustomPaint customPaint = tester.Widget<CustomPaint>(Find.ByType<CustomPaint>());
        var canvas = new MockCanvas();
        customPaint.Painter!.Paint(canvas, new Size(48.0, 48.0));
        Assert.Equal(new List<RecordedCanvasCall> { new RecordedScale(0.5, 0.5) }, canvas.Invocations);
    }

    [Fact(DisplayName = "Inherited text direction overridden")]
    public void InheritedTextDirectionOverridden()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new IconTheme(
                data: new IconThemeData(Color: new Color(0xFF666666)),
                child: new AnimatedIcon(
                    progress: new AlwaysStoppedAnimation<double>(0.0),
                    icon: AnimatedIcons.ArrowMenu,
                    textDirection: TextDirection.Rtl))));
        CustomPaint customPaint = tester.Widget<CustomPaint>(Find.ByType<CustomPaint>());
        var canvas = new MockCanvas();
        customPaint.Painter!.Paint(canvas, new Size(48.0, 48.0));
        Assert.Equal(
            new List<RecordedCanvasCall> {
                new RecordedRotate(Math.PI),
                new RecordedTranslate(-48.0, -48.0),
                new RecordedScale(0.5, 0.5)
             },
            canvas.Invocations);
    }

    [Fact(DisplayName = "Direction has no effect on position of widget")]
    public void DirectionHasNoEffectOnPositionOfWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        var icon = new AnimatedIcon(progress: new AlwaysStoppedAnimation<double>(0.0), icon: AnimatedIcons.ArrowMenu);
        tester.PumpWidget(new Directionality(textDirection: TextDirection.Rtl, child: icon));
        Rect rtlRect = tester.GetRect(Find.ByType<AnimatedIcon>());
        tester.PumpWidget(new Directionality(textDirection: TextDirection.Ltr, child: icon));
        Rect ltrRect = tester.GetRect(Find.ByType<AnimatedIcon>());
        Assert.Equal(ltrRect, rtlRect);
    }

    private sealed class MockCanvas() : Canvas(new PictureRecorder())
    {
        public Path CapturedPath { get; private set; } = null!;

        public Paint CapturedPaint { get; private set; } = null!;

        public double CapturedSx { get; private set; }

        public double CapturedSy { get; private set; }

        public List<RecordedCanvasCall> Invocations { get; } = [];

        public override void DrawPath(Path path, Paint paint)
        {
            CapturedPath = path;
            CapturedPaint = paint;
        }

        public override void Scale(double sx, double? sy = null)
        {
            CapturedSx = sx;
            CapturedSy = sy!.Value;
            Invocations.Add(new RecordedScale(sx, sy.Value));
        }

        public override void Rotate(double radians) => Invocations.Add(new RecordedRotate(radians));

        public override void Translate(double dx, double dy) => Invocations.Add(new RecordedTranslate(dx, dy));
    }

    private abstract record RecordedCanvasCall;

    private sealed record RecordedRotate(double Radians) : RecordedCanvasCall;

    private sealed record RecordedTranslate(double Dx, double Dy) : RecordedCanvasCall;

    private sealed record RecordedScale(double Sx, double Sy) : RecordedCanvasCall;

    private static void ExpectColor(uint color, Paint actual)
    {
        const double Threshold = 1 / 255.0;
        var expected = new Color(color);
        Assert.Equal(expected.ColorSpace, actual.Color.ColorSpace);
        Assert.Equal(expected.A, actual.Color.A, Threshold);
        Assert.Equal(expected.R, actual.Color.R, Threshold);
        Assert.Equal(expected.G, actual.Color.G, Threshold);
        Assert.Equal(expected.B, actual.Color.B, Threshold);
    }
}
