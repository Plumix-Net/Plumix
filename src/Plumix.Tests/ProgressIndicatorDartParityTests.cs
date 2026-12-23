using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.SemanticsMatchers;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/progress_indicator_test.dart (material_ui 1.11.1). The golden-file tests
// are not ported; the 2024 track-gap ones are covered by the arc and rrect geometry checks here.

[Collection(SchedulerTestCollection.Name)]
public sealed class ProgressIndicatorDartParityTests
{
    private static readonly Color Green = new(0xFF00FF00);
    private static readonly Color Blue = new(0xFF0000FF);
    private static readonly Color Red = new(0xFFFF0000);

    private readonly ThemeData _theme = new();

    private ThemeData Themed(ProgressIndicatorThemeData data) => _theme with { ProgressIndicatorTheme = data };

    private static Finder Linear => Find.ByType<LinearProgressIndicator>();

    private static Finder Circular => Find.ByType<CircularProgressIndicator>();

    private static Finder Refresh => Find.ByType<RefreshProgressIndicator>();

    private static AlwaysStoppedAnimation<Color?> Stopped(Color? color) => new(color);

    private static Widget Sized(
        Widget child,
        ThemeData theme,
        TextDirection textDirection = TextDirection.Ltr,
        double width = 200.0,
        double? height = null) => new Theme(
        data: theme,
        child: new Directionality(
            textDirection: textDirection,
            child: new Center(child: new SizedBox(width: width, height: height, child: child))));

    private static Rect LTRB(double left, double top, double right, double bottom) =>
        Rect.FromLTRB(left, top, right, bottom);

    private static RRect Rounded(double left, double right, double radius = 2.0) =>
        RRect.FromLTRBR(left, 0.0, right, 4.0, Radius.Circular(radius));

    private static void AssertNoTransientCallbacks() =>
        Assert.Equal(0, SchedulerBinding.Instance.TransientCallbackCount);

    private static bool HasRunningAnimations => SchedulerBinding.Instance.TransientCallbackCount > 0;

    [Theory]
    [InlineData(0.0, TextDirection.Ltr)]
    [InlineData(null, TextDirection.Rtl)]
    public void LinearProgressIndicatorHasEmptySemanticsByDefault(double? value, TextDirection textDirection)
    {
        using var tester = new FrameworkDartTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        tester.PumpWidget(Sized(new LinearProgressIndicator(value: value), _theme, textDirection));
        SemanticsNode node = tester.GetSemantics(Linear);
        Assert.True(string.IsNullOrEmpty(node.Label));
        Assert.Equal(value is null ? SemanticsRole.LoadingSpinner : SemanticsRole.ProgressBar, node.Role);
        Assert.Equal(value is null ? "" : "0", node.Value);
        handle.Dispose();
    }

    [Fact]
    public void LinearProgressIndicatorCustomMinHeight()
    {
        using var tester = new FrameworkDartTester();
        PaintPattern pattern = PaintPattern.Paints
            .Rect(rect: LTRB(0.0, 0.0, 200.0, 2.0))
            .Rect(rect: LTRB(0.0, 0.0, 50.0, 2.0));
        tester.PumpWidget(Sized(new LinearProgressIndicator(value: 0.25, minHeight: 2.0), _theme));
        PaintAssert.Paints(Linear, pattern);

        // Same test, but using the theme.
        tester.PumpWidget(Sized(
            new LinearProgressIndicator(value: 0.25),
            Themed(new ProgressIndicatorThemeData(LinearMinHeight: 2.0))));
        PaintAssert.Paints(Linear, pattern);
    }

    [Theory]
    [InlineData(TextDirection.Ltr, 0.0, 50.0)]
    [InlineData(TextDirection.Rtl, 150.0, 200.0)]
    public void LinearProgressIndicatorPaint(TextDirection textDirection, double left, double right)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Sized(new LinearProgressIndicator(value: 0.25), _theme, textDirection));
        PaintAssert.Paints(Linear, PaintPattern.Paints
            .Rect(rect: LTRB(0.0, 0.0, 200.0, 4.0))
            .Rect(rect: LTRB(left, 0.0, right, 4.0)));
        AssertNoTransientCallbacks();
    }

    [Theory]
    [InlineData(TextDirection.Ltr)]
    [InlineData(TextDirection.Rtl)]
    public void LinearProgressIndicatorIndeterminate(TextDirection textDirection)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Sized(new LinearProgressIndicator(), _theme, textDirection));
        tester.Pump(TimeSpan.FromMilliseconds(300));
        double head = new Interval(0.0, 750.0 / 1800.0, curve: new Cubic(0.2, 0.0, 0.8, 1.0))
            .Transform(300.0 / 1800.0) * 200.0;
        List<Rect> rects = [.. tester.RecordPaint(Linear)
            .Where(call => call.Method == "drawRect")
            .Select(call => call.Rect!.Value)];
        bool isLtr = textDirection == TextDirection.Ltr;
        AssertRect(isLtr ? LTRB(head, 0.0, 200.0, 4.0) : LTRB(0.0, 0.0, 200.0 - head, 4.0), rects[0]);
        AssertRect(isLtr ? LTRB(0.0, 0.0, head, 4.0) : LTRB(200.0 - head, 0.0, 200.0, 4.0), rects[1]);
        Assert.Equal(1, SchedulerBinding.Instance.TransientCallbackCount);
    }

    private static void AssertRect(Rect expected, Rect actual)
    {
        Assert.Equal(expected.Left, actual.Left, 0.001);
        Assert.Equal(expected.Top, actual.Top, 0.001);
        Assert.Equal(expected.Right, actual.Right, 0.001);
        Assert.Equal(expected.Bottom, actual.Bottom, 0.001);
    }

    [Fact]
    public void LinearProgressIndicatorWithColors()
    {
        using var tester = new FrameworkDartTester();
        Rect track = LTRB(0.0, 0.0, 200.0, 4.0);
        Rect value = LTRB(0.0, 0.0, 50.0, 4.0);

        // With default values.
        tester.PumpWidget(new MaterialApp(home: new Center(
            child: new SizedBox(width: 200.0, child: new LinearProgressIndicator(value: 0.25)))));
        PaintAssert.Paints(Linear, PaintPattern.Paints
            .Rect(rect: track, color: _theme.ColorScheme.SecondaryContainer)
            .Rect(rect: value, color: _theme.ColorScheme.Primary));

        void Check(LinearProgressIndicator indicator, ThemeData theme, Color color)
        {
            tester.PumpWidget(Sized(indicator, theme));
            PaintAssert.Paints(Linear, PaintPattern.Paints
                .Rect(rect: track, color: MaterialColors.Black)
                .Rect(rect: value, color: color));
        }

        // With valueColor and color provided.
        Check(
            new LinearProgressIndicator(
                value: 0.25,
                backgroundColor: MaterialColors.Black,
                color: MaterialColors.Blue,
                valueColor: Stopped(MaterialColors.White)),
            _theme,
            MaterialColors.White);

        // With just color provided.
        Check(
            new LinearProgressIndicator(
                value: 0.25,
                backgroundColor: MaterialColors.Black,
                color: MaterialColors.White12),
            _theme,
            MaterialColors.White12);

        // With no color provided.
        Check(
            new LinearProgressIndicator(value: 0.25, backgroundColor: MaterialColors.Black),
            _theme.CopyWith(colorScheme: _theme.ColorScheme.CopyWith(primary: Green)),
            Green);

        // With progressIndicatorTheme provided.
        Check(
            new LinearProgressIndicator(value: 0.25),
            Themed(new ProgressIndicatorThemeData(
                Color: Blue,
                LinearTrackColor: MaterialColors.Black)),
            Blue);

        // A valueColor animation holding null falls back to the default color.
        Check(
            new LinearProgressIndicator(
                value: 0.25,
                valueColor: Stopped(null),
                backgroundColor: MaterialColors.Black),
            _theme,
            _theme.ColorScheme.Primary);
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(null)]
    public void CircularProgressIndicatorSemanticsByDefault(double? value)
    {
        using var tester = new FrameworkDartTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        tester.PumpWidget(new Theme(
            data: _theme,
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new CircularProgressIndicator(value: value)))));
        SemanticsNode node = tester.GetSemantics(Circular);
        Assert.Equal(value is null ? "" : "0", node.Value);
        Assert.Equal(value is null ? null : "0", node.MinValue);
        Assert.Equal(value is null ? null : "100", node.MaxValue);
        handle.Dispose();
    }

    [Fact]
    public void LinearProgressIndicatorCausesARepaintWhenItChanges()
    {
        using var tester = new FrameworkDartTester();
        Widget Build(double value) => new Theme(
            data: _theme,
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new ListView(children: [new LinearProgressIndicator(value: value)])));

        tester.PumpWidget(Build(0.0));
        CustomPainter first = Painter(tester, Linear);
        tester.PumpWidget(Build(0.5));
        CustomPainter second = Painter(tester, Linear);
        Assert.True(second.ShouldRepaint(first));
        tester.PumpWidget(Build(0.5));
        Assert.False(Painter(tester, Linear).ShouldRepaint(second));
    }

    private static CustomPainter Painter(FrameworkDartTester tester, Finder indicator) =>
        tester.WidgetList<CustomPaint>(Find.Descendant(of: indicator, matching: Find.ByType<CustomPaint>()))
            .Select(paint => paint.Painter)
            .Single(painter => painter is LinearProgressIndicatorPainter or CircularProgressIndicatorPainter)!;

    [Fact]
    public void CircularProgressIndicatorStrokeWidth()
    {
        using var tester = new FrameworkDartTester();
        ThemeData themed = Themed(new ProgressIndicatorThemeData(StrokeWidth: 10.0));

        tester.PumpWidget(new Theme(data: _theme, child: new CircularProgressIndicator()));
        PaintAssert.Paints(Circular, PaintPattern.Paints.Arc(strokeWidth: 4.0));
        tester.PumpWidget(new Theme(data: _theme, child: new CircularProgressIndicator(strokeWidth: 16.0)));
        PaintAssert.Paints(Circular, PaintPattern.Paints.Arc(strokeWidth: 16.0));

        tester.PumpWidget(CircularProgressIndicator.Adaptive());
        PaintAssert.Paints(Circular, PaintPattern.Paints.Arc(strokeWidth: 4.0));
        tester.PumpWidget(new Theme(data: themed, child: CircularProgressIndicator.Adaptive()));
        PaintAssert.Paints(Circular, PaintPattern.Paints.Arc(strokeWidth: 10.0));
        tester.PumpWidget(new Theme(data: themed, child: CircularProgressIndicator.Adaptive(strokeWidth: 16.0)));
        PaintAssert.Paints(Circular, PaintPattern.Paints.Arc(strokeWidth: 16.0));
    }

    [Theory]
    [InlineData(null, 0.0)]
    [InlineData(CircularProgressIndicator.StrokeAlignInside, 2.0)]
    [InlineData(CircularProgressIndicator.StrokeAlignOutside, -2.0)]
    [InlineData(2.0, -4.0)]
    public void CircularProgressIndicatorStrokeAlign(double? strokeAlign, double inset)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Theme(data: _theme, child: new CircularProgressIndicator(strokeAlign: strokeAlign)));
        PaintAssert.Paints(
            Circular,
            PaintPattern.Paints.Arc(rect: LTRB(inset, inset, 800.0 - inset, 600.0 - inset)));
    }

    [Theory]
    [InlineData(null, null, StrokeCap.Square)] // Default indeterminate strokeCap is StrokeCap.square.
    [InlineData(0.5, null, StrokeCap.Butt)] // Default determinate strokeCap is StrokeCap.butt.
    [InlineData(null, StrokeCap.Butt, StrokeCap.Butt)]
    [InlineData(null, StrokeCap.Round, StrokeCap.Round)]
    public void CircularProgressIndicatorWithStrokeCap(double? value, StrokeCap? strokeCap, StrokeCap expected)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CircularProgressIndicator(value: value, strokeCap: strokeCap)));
        PaintAssert.Paints(Circular, PaintPattern.Paints.Arc(strokeCap: expected));
    }

    [Fact]
    public void LinearProgressIndicatorWithIndicatorBorderRadius()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Sized(
            new LinearProgressIndicator(value: 0.25, borderRadius: BorderRadius.Circular(10)),
            _theme,
            width: 100.0,
            height: 4.0));
        PaintAssert.Paints(Linear, PaintPattern.Paints
            .RRect(rrect: Rounded(0.0, 100.0, radius: 10.0))
            .RRect(rrect: Rounded(0.0, 25.0, radius: 10.0)));
        AssertNoTransientCallbacks();

        // Only an indeterminate indicator is clipped to its radius.
        Finds.Nothing(Find.ByType<ClipRRect>());
        tester.PumpWidget(Sized(new LinearProgressIndicator(borderRadius: BorderRadius.Circular(10)), _theme));
        Finds.OneWidget(Find.ByType<ClipRRect>());
    }

    [Fact]
    public void ProgressIndicatorsReflectControllerValue()
    {
        using var tester = new FrameworkDartTester();
        using var controller = new AnimationController(value: 0.5);
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(
            child: new SizedBox(width: 200, child: new LinearProgressIndicator(controller: controller))))));
        Rect track = tester.RecordPaint(Linear).First(call => call.Method == "drawRect").Rect!.Value;
        AssertRect(LTRB(127.79541015625, 0.0, 200.0, 4.0), track);

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(
            child: SizedBox.Square(dimension: 200.0, child: new CircularProgressIndicator(controller: controller))))));
        var painter = (CircularProgressIndicatorPainter)Painter(tester, Circular);
        Assert.Equal(1.5707963267948966, painter.ArcStart, 0.001);
        Assert.Equal(0.001, painter.ArcSweep, 0.0001);
    }

    [Fact]
    public void ProgressIndicatorThemeAndThemeControllersDriveTheAnimation()
    {
        using var tester = new FrameworkDartTester();
        using var themeController = new AnimationController(value: 0.25);
        using var localController = new AnimationController(value: 0.75);
        ThemeData theme = Themed(new ProgressIndicatorThemeData(Controller: themeController));

        tester.PumpWidget(Sized(new LinearProgressIndicator(), theme));
        Assert.Equal(0.25, ((LinearProgressIndicatorPainter)Painter(tester, Linear)).AnimationValue);

        tester.PumpWidget(Sized(
            new ProgressIndicatorTheme(
                data: new ProgressIndicatorThemeData(Controller: localController),
                child: new LinearProgressIndicator()),
            theme));
        Assert.Equal(0.75, ((LinearProgressIndicatorPainter)Painter(tester, Linear)).AnimationValue);
    }

    [DebugOnlyFact]
    public void ProgressIndicatorAssertions()
    {
        using var tester = new FrameworkDartTester();
        using var controller = new AnimationController(duration: TimeSpan.FromSeconds(1));
        Assert.Throws<AssertionError>(() => new LinearProgressIndicator(minHeight: 0));
        Assert.Throws<AssertionError>(() => new LinearProgressIndicator(minHeight: -1));
        AssertionError linear = Assert.Throws<AssertionError>(
            () => new LinearProgressIndicator(value: 0.5, controller: controller));
        Assert.Contains("cannot have both a value and a controller", linear.ToString());
        Assert.Throws<AssertionError>(() => new CircularProgressIndicator(value: 0.5, controller: controller));
        Assert.Throws<AssertionError>(() => CircularProgressIndicator.Adaptive(value: 0.5, controller: controller));
    }

    [Fact]
    public void CircularProgressIndicatorPaintColors()
    {
        using var tester = new FrameworkDartTester();
        void Check(ThemeData theme, CircularProgressIndicator indicator, params Color[] colors)
        {
            tester.PumpWidget(new Theme(data: theme, child: indicator));
            Assert.Equal(
                colors,
                tester.RecordPaint(Circular).Where(call => call.Method == "drawArc").Select(call => call.Color));
        }

        Check(_theme, new CircularProgressIndicator(color: Red, valueColor: Stopped(Blue)), Blue);
        Check(_theme, new CircularProgressIndicator(color: Red), Red);
        Check(
            _theme.CopyWith(colorScheme: _theme.ColorScheme.CopyWith(primary: Green)),
            new CircularProgressIndicator(),
            Green);
        Check(_theme, new CircularProgressIndicator(backgroundColor: Green, color: Blue), Green, Blue);
        Check(
            Themed(new ProgressIndicatorThemeData(
                Color: Green,
                CircularTrackColor: Blue)),
            new CircularProgressIndicator(),
            Blue,
            Green);
    }

    [Fact]
    public void RefreshProgressIndicatorPaintColors()
    {
        using var tester = new FrameworkDartTester();
        Material.Material Check(ThemeData theme, RefreshProgressIndicator indicator, Color color)
        {
            tester.PumpWidget(new Theme(data: theme, child: indicator));
            CanvasCall arc = Assert.Single(tester.RecordPaint(Refresh), call => call.Method == "drawArc");
            Assert.Equal(color, arc.Color);
            return tester.Widget<Material.Material>(Find.Descendant(
                of: Refresh,
                matching: Find.ByType<Material.Material>()));
        }

        Check(_theme, new RefreshProgressIndicator(color: Red, valueColor: Stopped(Blue)), Blue);
        Check(_theme, new RefreshProgressIndicator(color: Red), Red);
        Check(
            _theme.CopyWith(colorScheme: _theme.ColorScheme.CopyWith(primary: Green)),
            new RefreshProgressIndicator(),
            Green);

        Material.Material material = Check(
            _theme,
            new RefreshProgressIndicator(color: Blue, backgroundColor: Green),
            Blue);
        Assert.Equal(MaterialType.Circle, material.Type);
        Assert.Equal(Green, material.Color);

        material = Check(
            Themed(new ProgressIndicatorThemeData(
                Color: Green,
                RefreshBackgroundColor: Blue)),
            new RefreshProgressIndicator(),
            Green);
        Assert.Equal(MaterialType.Circle, material.Type);
        Assert.Equal(Blue, material.Color);
    }

    [Theory]
    [InlineData(null, StrokeCap.Square)] // Default indeterminate strokeCap is StrokeCap.square.
    [InlineData(StrokeCap.Round, StrokeCap.Round)]
    public void RefreshProgressIndicatorWithARoundIndicator(StrokeCap? strokeCap, StrokeCap expected)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Sized(new RefreshProgressIndicator(strokeCap: strokeCap), _theme));
        PaintAssert.Paints(Refresh, PaintPattern.Paints.Arc(strokeCap: expected));
    }

    [Fact]
    public void IndeterminateRefreshProgressIndicatorKeepsSpinningUntilEndOfTime()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Sized(new RefreshProgressIndicator(), _theme));
        Assert.True(HasRunningAnimations);
        foreach (TimeSpan step in new[]
        {
            TimeSpan.FromSeconds(5),
            TimeSpan.FromMilliseconds(1),
            TimeSpan.FromDays(9999),
        })
        {
            tester.Pump(step);
            Assert.True(HasRunningAnimations);
        }
    }

    [Fact]
    public void RefreshProgressIndicatorArrowGrowsAndTheAnimationStartsWhereTheArrowEnded()
    {
        using var tester = new FrameworkDartTester();
        RefreshProgressIndicatorPainter Pump(double? value)
        {
            tester.PumpWidget(new Theme(data: _theme, child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new RefreshProgressIndicator(value: value)))));
            return (RefreshProgressIndicatorPainter)Painter(tester, Refresh);
        }

        RefreshProgressIndicatorPainter painter = Pump(0.0);
        Assert.Null(painter.Value);
        Assert.Equal(0.0, painter.ArrowheadScale);
        Color primary = _theme.ColorScheme.Primary;
        PaintAssert.DoesNotPaint(Refresh, PaintPattern.Paints.Path(color: primary));

        painter = Pump(0.2);
        Assert.Equal((0.2 - 0.1) / (0.33 - 0.1), painter.ArrowheadScale, 0.0001);
        PaintAssert.Paints(Refresh, PaintPattern.Paints.Arc().Path(color: primary, style: PaintingStyle.Fill));

        // From 0.33 the head is fully grown: 1.05 * 1.5 * pi.
        painter = Pump(0.5);
        Assert.Equal(1.0, painter.ArrowheadScale);
        Assert.Equal(1.05 * 1.5 * Math.PI, painter.ArcSweep, 0.001);
        double sweep = painter.ArcSweep;

        painter = Pump(null);
        Assert.Equal(0.0, painter.ArrowheadScale);
        Assert.Equal(sweep, painter.ArcSweep, 0.001);
        Assert.True(HasRunningAnimations);
    }

    [Fact]
    public void DeterminateCircularProgressIndicatorStopsTheAnimator()
    {
        using var tester = new FrameworkDartTester();
        double? progressValue = null;
        StateSetter setState = null!;
        tester.PumpWidget(new Theme(
            data: _theme,
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new StatefulBuilder(builder: (_, setter) =>
                {
                    setState = setter;
                    return new CircularProgressIndicator(value: progressValue);
                })))));
        Assert.True(HasRunningAnimations);
        setState(() => progressValue = 1.0);
        tester.Pump(TimeSpan.FromMilliseconds(1));
        Assert.False(HasRunningAnimations);
        setState(() => progressValue = null);
        tester.Pump(TimeSpan.FromMilliseconds(1));
        Assert.True(HasRunningAnimations);
    }

    [Theory]
    [InlineData(12.0)]
    [InlineData(3.0)] // Less than the minimum.
    [InlineData(4.0)]
    public void LinearProgressIndicatorWithHeight(double height)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Sized(new LinearProgressIndicator(value: 0.25), _theme, width: 100.0, height: height));
        PaintAssert.Paints(Linear, PaintPattern.Paints
            .Rect(rect: LTRB(0.0, 0.0, 100.0, height))
            .Rect(rect: LTRB(0.0, 0.0, 25.0, height)));
        AssertNoTransientCallbacks();
    }

    [Theory]
    [InlineData("linear", 0.25, "Label", "25", "25")]
    [InlineData("linear", 0.25, "Label", null, "25")]
    [InlineData("linear", 0.5, null, "50%", "50%")] // A non-numeric semanticsValue does not crash.
    [InlineData("circular", 0.25, "Label", "25", "25")]
    [InlineData("circular", 0.5, null, "50%", "50%")]
    [InlineData("refresh", null, "Label", "25", "25")]
    [InlineData("linear", 1.5, null, null, "100")] // Clamps.
    [InlineData("linear", -0.5, null, null, "0")]
    [InlineData("circular", 1.5, null, null, "100")]
    [InlineData("circular", -0.5, null, null, "0")]
    [InlineData("refresh", 1.5, null, null, "100")]
    [InlineData("refresh", -0.5, null, null, "0")]
    [InlineData("linear", 0.125, null, null, "13")] // Dart rounds half away from zero.
    public void ProgressIndicatorsCanBeMadeAccessible(
        string kind,
        double? value,
        string? label,
        string? semanticsValue,
        string expected)
    {
        using var tester = new FrameworkDartTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        var key = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new Theme(
            data: _theme,
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: kind switch
                {
                    "linear" => new LinearProgressIndicator(
                        key: key, value: value, semanticsLabel: label, semanticsValue: semanticsValue),
                    "circular" => new CircularProgressIndicator(
                        key: key, value: value, semanticsLabel: label, semanticsValue: semanticsValue),
                    _ => new RefreshProgressIndicator(
                        key: key, value: value, semanticsLabel: label, semanticsValue: semanticsValue),
                }))));
        SemanticsNode node = tester.GetSemantics(Find.ByKey(key));
        Assert.Equal(label ?? "", node.Label ?? "");
        Assert.Equal(expected, node.Value);
        Assert.Equal(TextDirection.Ltr, node.TextDirection);
        handle.Dispose();
    }

    [Theory]
    [InlineData(TargetPlatform.IOS, true)]
    [InlineData(TargetPlatform.MacOS, true)]
    [InlineData(TargetPlatform.Android, false)]
    [InlineData(TargetPlatform.Fuchsia, false)]
    [InlineData(TargetPlatform.Windows, false)]
    [InlineData(TargetPlatform.Linux, false)]
    public void AdaptiveCircularProgressIndicatorDisplaysCupertinoActivityIndicator(
        TargetPlatform platform,
        bool cupertino)
    {
        using var scope = new PlatformScope(platform);
        using var tester = new FrameworkDartTester();
        var color = new Color(0xFF5D3FD3);
        void Pump(CircularProgressIndicator indicator) => tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(),
            home: new Scaffold(body: new Material.Material(child: indicator))));

        Finder activityIndicator = Find.ByType<CupertinoActivityIndicator>();
        Pump(CircularProgressIndicator.Adaptive());
        Finds.NWidgets(activityIndicator, cupertino ? 1 : 0);
        if (!cupertino)
        {
            return;
        }

        // The background color changes the tick color.
        Pump(CircularProgressIndicator.Adaptive(backgroundColor: color));
        PaintAssert.Paints(activityIndicator, PaintPattern.Paints.RRect(color: color.WithAlpha(47)));

        Pump(CircularProgressIndicator.Adaptive(value: 0.5));
        Assert.Equal(0.5, tester.Widget<CupertinoActivityIndicator>(activityIndicator).Progress);
    }

    [Theory]
    [InlineData(null, 36.0)]
    [InlineData(false, 48.0)]
    public void Material3DefaultSizeOfCircularProgressIndicator(bool? year2023, double size)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Material.Material(
            child: new CircularProgressIndicator(year2023: year2023)))));
        Assert.Equal(new Size(size, size), tester.GetSize(Circular));
    }

    [Theory]
    [InlineData(null, null, null)]
    [InlineData(1.0, 6.0, 10.0)]
    public void RefreshProgressIndicatorUsingFieldsCorrectly(double? elevation, double? margin, double? padding)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Theme(
            data: _theme,
            child: elevation is null
                ? new RefreshProgressIndicator()
                : new RefreshProgressIndicator(
                    elevation: elevation.Value,
                    indicatorMargin: EdgeInsets.All(margin!.Value),
                    indicatorPadding: EdgeInsets.All(padding!.Value))));
        Finder material = Find.Descendant(of: Refresh, matching: Find.ByType<Material.Material>());
        Assert.Equal(elevation ?? 2.0, tester.Widget<Material.Material>(material).Elevation);
        Assert.Equal(
            (EdgeInsetsGeometry)EdgeInsets.All(margin ?? 4.0),
            tester.Widget<Padding>(Find.Descendant(of: Refresh, matching: Find.ByType<Padding>()).First).Insets);
        Assert.Equal(
            (EdgeInsetsGeometry)EdgeInsets.All(padding ?? 12.0),
            tester.Widget<Padding>(Find.Descendant(of: material, matching: Find.ByType<Padding>()).Last).Insets);
    }

    private Widget Year2024(
        double? value = 0.5,
        TextDirection textDirection = TextDirection.Ltr,
        Color? stopIndicatorColor = null,
        double? stopIndicatorRadius = null,
        double? trackGap = null,
        double? minHeight = null) => Sized(
        new LinearProgressIndicator(
            year2023: false,
            value: value,
            stopIndicatorColor: stopIndicatorColor,
            stopIndicatorRadius: stopIndicatorRadius,
            trackGap: trackGap,
            minHeight: minHeight),
        _theme,
        textDirection);

    [Fact]
    public void LinearProgressIndicatorDefaultStopIndicatorWhenYear2023IsFalse()
    {
        using var tester = new FrameworkDartTester();
        Color primary = _theme.ColorScheme.Primary;
        PaintPattern ltr = PaintPattern.Paints.Circle(x: 198.0, y: 2.0, radius: 2.0, color: primary);
        tester.PumpWidget(Year2024());
        PaintAssert.Paints(Linear, ltr);
        tester.PumpWidget(Year2024(textDirection: TextDirection.Rtl));
        PaintAssert.Paints(Linear, PaintPattern.Paints.Circle(x: 2.0, y: 2.0, radius: 2.0, color: primary));

        // The indeterminate indicator has no stop indicator.
        tester.PumpWidget(Year2024(value: null));
        PaintAssert.DoesNotPaint(Linear, ltr);
    }

    [Fact]
    public void CanCustomiseLinearProgressIndicatorStopIndicatorWhenYear2023IsFalse()
    {
        using var tester = new FrameworkDartTester();
        Color primary = _theme.ColorScheme.Primary;
        tester.PumpWidget(Year2024(stopIndicatorColor: Green, stopIndicatorRadius: 5.0, minHeight: 20.0));
        PaintAssert.Paints(Linear, PaintPattern.Paints.Circle(x: 190.0, y: 10.0, radius: 5.0, color: Green));

        // Zero radius does not paint the stop indicator.
        tester.PumpWidget(Year2024(stopIndicatorRadius: 0, minHeight: 20.0));
        PaintAssert.DoesNotPaint(Linear, PaintPattern.Paints.Circle());

        // A transparent color does.
        tester.PumpWidget(Year2024(stopIndicatorColor: new Color(0x00000000), minHeight: 20.0));
        PaintAssert.Paints(Linear, PaintPattern.Paints.Circle(color: new Color(0x00000000)));

        // The stop indicator cannot be larger than the progress indicator.
        foreach (double radius in new[] { 10.0, 30.0 })
        {
            tester.PumpWidget(Year2024(stopIndicatorRadius: radius, minHeight: 20.0));
            PaintAssert.Paints(
                Linear,
                PaintPattern.Paints.Circle(x: 190.0, y: 10.0, radius: 10.0, color: primary));
        }
    }

    [Theory]
    [InlineData(null, 104.0)]
    [InlineData(12.0, 112.0)]
    [InlineData(0.0, 0.0)]
    public void LinearProgressIndicatorTrackGapWhenYear2023IsFalse(double? trackGap, double trackStart)
    {
        using var tester = new FrameworkDartTester();
        Color track = _theme.ColorScheme.SecondaryContainer;
        Color primary = _theme.ColorScheme.Primary;
        tester.PumpWidget(Year2024(trackGap: trackGap));
        PaintAssert.Paints(Linear, PaintPattern.Paints
            .RRect(rrect: Rounded(trackStart, 200.0), color: track)
            .Circle()
            .RRect(rrect: Rounded(0.0, 100.0), color: primary));
        tester.PumpWidget(Year2024(trackGap: trackGap, textDirection: TextDirection.Rtl));
        PaintAssert.Paints(Linear, PaintPattern.Paints
            .RRect(rrect: Rounded(0.0, 200.0 - trackStart), color: track)
            .Circle()
            .RRect(rrect: Rounded(100.0, 200.0), color: primary));
    }

    [Theory]
    [InlineData(0.5, null, StrokeCap.Round)]
    [InlineData(null, null, StrokeCap.Round)]
    [InlineData(0.5, StrokeCap.Square, StrokeCap.Square)]
    public void CircularProgressIndicatorWhenYear2023IsFalse(double? value, StrokeCap? strokeCap, StrokeCap expected)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            theme: _theme,
            home: new Center(child: new CircularProgressIndicator(
                year2023: false,
                value: value,
                strokeCap: strokeCap))));
        tester.Pump(TimeSpan.FromMilliseconds(200));
        Rect rect = LTRB(2.0, 2.0, 38.0, 38.0);
        PaintPattern pattern = PaintPattern.Paints;
        if (value is not null)
        {
            pattern = pattern.Arc(
                rect: rect,
                color: _theme.ColorScheme.SecondaryContainer,
                strokeWidth: 4.0,
                strokeCap: expected,
                style: PaintingStyle.Stroke);
        }

        // Paint offsets include the default 4 px padding.
        PaintAssert.Paints(
            Find.Descendant(of: Circular, matching: Find.ByType<CustomPaint>()),
            pattern.Arc(
                rect: rect,
                color: _theme.ColorScheme.Primary,
                strokeWidth: 4.0,
                strokeCap: expected,
                style: PaintingStyle.Stroke));
        int arcs = tester.RecordPaint(Circular).CountCalls("drawArc");
        Assert.Equal(value is null ? 1 : 2, arcs);
    }

    [Fact]
    public void CircularProgressIndicatorTrackGapFlipsTheCanvasForTheTrack()
    {
        using var tester = new FrameworkDartTester();
        Widget Build(double? trackGap) => new MaterialApp(home: new Center(
            child: new CircularProgressIndicator(year2023: false, trackGap: trackGap, value: 0.5)));

        PaintPattern flipped = PaintPattern.Paints
            .Save().Scale(-1.0, 1.0).Translate(-40.0, 0.0).Arc().Restore().Arc();
        Finder paint = Find.Descendant(of: Circular, matching: Find.ByType<CustomPaint>());
        tester.PumpWidget(Build(null));
        PaintAssert.Paints(paint, flipped);
        tester.PumpWidget(Build(12.0));
        PaintAssert.Paints(paint, flipped);
        tester.PumpWidget(Build(0.0));
        PaintAssert.DoesNotPaint(paint, PaintPattern.Paints.Scale(-1.0, 1.0));
    }

    [Fact]
    public void CircularProgressIndicatorConstraintsAndPadding()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: new CircularProgressIndicator(
            constraints: new BoxConstraints(MinWidth: 64, MinHeight: 64),
            value: 0.5))));
        Assert.Equal(new Size(64, 64), tester.GetSize(Circular));

        tester.PumpWidget(new MaterialApp(home: new Center(child: new CircularProgressIndicator(
            padding: EdgeInsets.All(12.0),
            year2023: false,
            value: 0.5))));
        Size box = tester.GetSize(Find.Descendant(of: Circular, matching: Find.ByType<ConstrainedBox>()));
        Assert.Equal(new Size(box.Width + 24.0, box.Height + 24.0), tester.GetSize(Circular));
    }

    [Fact]
    public void ProgressIndicatorsDoNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        foreach (Widget indicator in new Widget[]
        {
            new RefreshProgressIndicator(),
            new CircularProgressIndicator(),
            new LinearProgressIndicator(),
        })
        {
            tester.PumpWidget(new MaterialApp(home: new Center(child: SizedBox.Shrink(child: indicator))));
            Assert.Equal(
                default,
                tester.GetSize(Find.ByWidgetPredicate(widget => ReferenceEquals(widget, indicator))));
        }
    }

    [DebugOnlyTheory]
    [InlineData(null, "<indeterminate>")]
    [InlineData(0.5, "50.0%")]
    public void ProgressIndicatorDescribesItsValue(double? value, string expected)
    {
        var properties = new DiagnosticPropertiesBuilder();
        new LinearProgressIndicator(value: value).DebugFillProperties(properties);
        Assert.Contains(properties.Properties, property => property.ToString() == expected);
    }
}
