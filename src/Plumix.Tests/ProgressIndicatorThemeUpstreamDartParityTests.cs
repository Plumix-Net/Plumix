using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/progress_indicator_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class ProgressIndicatorThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "ProgressIndicatorThemeData copyWith, ==, hashCode, basics")]
    public void ProgressIndicatorThemeDataCopyWithHashCodeBasics()
    {
        Assert.Equal(new ProgressIndicatorThemeData().CopyWith(), new ProgressIndicatorThemeData());
        Assert.Equal(
            new ProgressIndicatorThemeData().CopyWith().GetHashCode(),
            new ProgressIndicatorThemeData().GetHashCode());
    }

    [Fact(DisplayName = "ProgressIndicatorThemeData lerp special cases")]
    public void ProgressIndicatorThemeDataLerpSpecialCases()
    {
        Assert.Null(ProgressIndicatorThemeData.Lerp(null, null, 0));
        var data = new ProgressIndicatorThemeData();
        Assert.Same(data, ProgressIndicatorThemeData.Lerp(data, data, 0.5));
    }

    [DebugOnlyFact(DisplayName = "ProgressIndicatorThemeData implements debugFillProperties")]
    public void ProgressIndicatorThemeDataImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new ProgressIndicatorThemeData(
            Color: new Color(0XFF0000F1),
            LinearTrackColor: new Color(0XFF0000F2),
            LinearMinHeight: 25.0,
            CircularTrackColor: new Color(0XFF0000F3),
            RefreshBackgroundColor: new Color(0XFF0000F4),
            BorderRadius: BorderRadius.All(Radius.Circular(8.0)),
            StopIndicatorColor: new Color(0XFF0000F5),
            StopIndicatorRadius: 10.0,
            StrokeWidth: 8.0,
            StrokeAlign: BorderSide.StrokeAlignOutside,
            StrokeCap: StrokeCap.Butt,
            Constraints: BoxConstraints.TightFor(width: 80.0, height: 80.0),
            TrackGap: 16.0,
            CircularTrackPadding: EdgeInsets.All(12.0),
            Year2023: false).DebugFillProperties(
            builder);

        List<string> description = DescriptionOf(builder);

        Assert.Equal(
            [
                "color: Color(alpha: 1.0000, red: 0.0000, green: 0.0000, blue: 0.9451, colorSpace: ColorSpace.sRGB)",
                "linearTrackColor: Color(alpha: 1.0000, red: 0.0000, green: 0.0000, blue: 0.9490, colorSpace: "
                    + "ColorSpace.sRGB)",
                "linearMinHeight: 25.0",
                "circularTrackColor: Color(alpha: 1.0000, red: 0.0000, green: 0.0000, blue: 0.9529, colorSpace: "
                    + "ColorSpace.sRGB)",
                "refreshBackgroundColor: Color(alpha: 1.0000, red: 0.0000, green: 0.0000, blue: 0.9569, "
                    + "colorSpace: ColorSpace.sRGB)",
                "borderRadius: BorderRadius.circular(8.0)",
                "stopIndicatorColor: Color(alpha: 1.0000, red: 0.0000, green: 0.0000, blue: 0.9608, colorSpace: "
                    + "ColorSpace.sRGB)",
                "stopIndicatorRadius: 10.0",
                "strokeWidth: 8.0",
                "strokeAlign: 1.0",
                "strokeCap: StrokeCap.butt",
                "constraints: BoxConstraints(w=80.0, h=80.0)",
                "trackGap: 16.0",
                "circularTrackPadding: EdgeInsets.all(12.0)",
                "year2023: false",
            ],
            description.Select(FrameworkDartTester.IgnoringHashCodes).ToList());
    }

    [Fact(DisplayName = "Can theme LinearProgressIndicator using ProgressIndicatorTheme")]
    public void CanThemeLinearProgressIndicatorUsingProgressIndicatorTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var color = new Color(0XFF00FF00);
        var linearTrackColor = new Color(0XFFFF0000);
        const double linearMinHeight = 25.0;
        const double borderRadius = 8.0;
        var theme = new ThemeData(
            progressIndicatorTheme: new ProgressIndicatorThemeData(
                Color: color,
                LinearTrackColor: linearTrackColor,
                LinearMinHeight: linearMinHeight,
                BorderRadius: BorderRadius.All(Radius.Circular(borderRadius))));
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(
                body: new Center(
                    child: new SizedBox(width: 200.0, child: new LinearProgressIndicator(value: 0.5))))));

        PaintAssert.Paints(
            Find.ByType<LinearProgressIndicator>(),
            PaintPattern.Paints
                // Track.
                .RRect(
                    rrect: RRect.FromLTRBR(0.0, 0.0, 200.0, linearMinHeight, Radius.Circular(borderRadius)),
                    color: linearTrackColor)
                // Active indicator.
                .RRect(
                    rrect: RRect.FromLTRBR(0.0, 0.0, 100.0, linearMinHeight, Radius.Circular(borderRadius)),
                    color: color));
    }

    [Fact(DisplayName = "Can theme LinearProgressIndicator when year2023 to false")]
    public void CanThemeLinearProgressIndicatorWhenYear2023ToFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        var color = new Color(0XFF00FF00);
        var linearTrackColor = new Color(0XFFFF0000);
        const double linearMinHeight = 25.0;
        const double borderRadius = 8.0;
        var stopIndicatorColor = new Color(0XFF0000FF);
        const double stopIndicatorRadius = 10.0;
        const double trackGap = 16.0;
        var theme = new ThemeData(
            progressIndicatorTheme: new ProgressIndicatorThemeData(
                Color: color,
                LinearTrackColor: linearTrackColor,
                LinearMinHeight: linearMinHeight,
                BorderRadius: BorderRadius.All(Radius.Circular(borderRadius)),
                StopIndicatorColor: stopIndicatorColor,
                StopIndicatorRadius: stopIndicatorRadius,
                TrackGap: trackGap));
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(
                body: new Center(
                    child: new SizedBox(
                        width: 200.0,
                        child: new LinearProgressIndicator(year2023: false, value: 0.5))))));

        PaintAssert.Paints(
            Find.ByType<LinearProgressIndicator>(),
            PaintPattern.Paints
                // Track.
                .RRect(
                    rrect: RRect.FromLTRBR(
                        100.0 + trackGap,
                        0.0,
                        200.0,
                        linearMinHeight,
                        Radius.Circular(borderRadius)),
                    color: linearTrackColor)
                // Stop indicator.
                .Circle(x: 187.5, y: 12.5, radius: stopIndicatorRadius, color: stopIndicatorColor)
                // Active indicator.
                .RRect(
                    rrect: RRect.FromLTRBR(0.0, 0.0, 100.0, linearMinHeight, Radius.Circular(borderRadius)),
                    color: color));
    }

    [Fact(DisplayName = "Local ProgressIndicatorTheme takes precedence over inherited ProgressIndicatorTheme")]
    public void LocalProgressIndicatorThemeTakesPrecedenceOverInheritedProgressIndicatorTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var color = new Color(0XFFFF00FF);
        var linearTrackColor = new Color(0XFF00FFFF);
        const double linearMinHeight = 20.0;
        const double borderRadius = 6.0;
        var stopIndicatorColor = new Color(0XFFFFFF00);
        const double stopIndicatorRadius = 8.0;
        const double trackGap = 12.0;
        var theme = new ThemeData(
            progressIndicatorTheme: new ProgressIndicatorThemeData(
                Color: new Color(0XFF00FF00),
                LinearTrackColor: new Color(0XFFFF0000),
                LinearMinHeight: 25.0,
                BorderRadius: BorderRadius.All(Radius.Circular(8.0)),
                StopIndicatorColor: new Color(0XFF0000FF),
                StopIndicatorRadius: 10.0,
                TrackGap: 16.0));
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(
                body: new Center(
                    child: new ProgressIndicatorTheme(
                        data: new ProgressIndicatorThemeData(
                            Color: color,
                            LinearTrackColor: linearTrackColor,
                            LinearMinHeight: linearMinHeight,
                            BorderRadius: BorderRadius.All(Radius.Circular(borderRadius)),
                            StopIndicatorColor: stopIndicatorColor,
                            StopIndicatorRadius: stopIndicatorRadius,
                            TrackGap: trackGap),
                        child: new SizedBox(width: 200.0, child: new LinearProgressIndicator(value: 0.5)))))));

        PaintAssert.Paints(
            Find.ByType<LinearProgressIndicator>(),
            PaintPattern.Paints
                // Track.
                .RRect(
                    rrect: RRect.FromLTRBR(0.0, 0.0, 200.0, linearMinHeight, Radius.Circular(borderRadius)),
                    color: linearTrackColor)
                // Active indicator.
                .RRect(
                    rrect: RRect.FromLTRBR(0.0, 0.0, 100.0, linearMinHeight, Radius.Circular(borderRadius)),
                    color: color));
    }

    [Fact(DisplayName = "Can theme CircularProgressIndicator using ProgressIndicatorTheme")]
    public void CanThemeCircularProgressIndicatorUsingProgressIndicatorTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var color = new Color(0XFFFF0000);
        var circularTrackColor = new Color(0XFF0000FF);
        const double strokeWidth = 8.0;
        double strokeAlign = BorderSide.StrokeAlignOutside;
        StrokeCap strokeCap = StrokeCap.Butt;
        var constraints = BoxConstraints.TightFor(width: 80.0, height: 80.0);
        var padding = EdgeInsets.All(14.0);
        var theme = new ThemeData(
            progressIndicatorTheme: new ProgressIndicatorThemeData(
                Color: color,
                CircularTrackColor: circularTrackColor,
                StrokeWidth: strokeWidth,
                StrokeAlign: strokeAlign,
                StrokeCap: strokeCap,
                Constraints: constraints,
                CircularTrackPadding: padding));
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new Center(child: new CircularProgressIndicator(value: 0.5)))));

        Assert.Equal(
            new Size(constraints.MaxWidth + padding.Horizontal, constraints.MaxHeight + padding.Vertical),
            tester.GetSize(Find.ByType<CircularProgressIndicator>()));
        PaintAssert.Paints(
            Find.ByType<CircularProgressIndicator>(),
            PaintPattern.Paints
                // Track.
                .Arc(color: circularTrackColor, strokeWidth: strokeWidth, strokeCap: strokeCap)
                // Active indicator.
                .Arc(color: color, strokeWidth: strokeWidth, strokeCap: strokeCap));
    }

    [Fact(DisplayName = "Can theme CircularProgressIndicator when year2023 to false")]
    public void CanThemeCircularProgressIndicatorWhenYear2023ToFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        var color = new Color(0XFFFF0000);
        var circularTrackColor = new Color(0XFF0000FF);
        const double strokeWidth = 8.0;
        double strokeAlign = BorderSide.StrokeAlignOutside;
        StrokeCap strokeCap = StrokeCap.Butt;
        var constraints = BoxConstraints.TightFor(width: 80.0, height: 80.0);
        const double trackGap = 12.0;
        var padding = EdgeInsets.All(18.0);
        var theme = new ThemeData(
            progressIndicatorTheme: new ProgressIndicatorThemeData(
                Color: color,
                CircularTrackColor: circularTrackColor,
                StrokeWidth: strokeWidth,
                StrokeAlign: strokeAlign,
                StrokeCap: strokeCap,
                Constraints: constraints,
                TrackGap: trackGap,
                CircularTrackPadding: padding));
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(
                body: new Center(child: new CircularProgressIndicator(year2023: false, value: 0.5)))));

        Size indicatorBoxSize = tester.GetSize(Find.Descendant(
            of: Find.ByType<CircularProgressIndicator>(),
            matching: Find.ByType<ConstrainedBox>()));
        Assert.Equal(constraints.Biggest, indicatorBoxSize);
        Assert.Equal(
            new Size(indicatorBoxSize.Width + padding.Horizontal, indicatorBoxSize.Height + padding.Vertical),
            tester.GetSize(Find.ByType<CircularProgressIndicator>()));
        PaintAssert.Paints(
            Find.ByType<CircularProgressIndicator>(),
            PaintPattern.Paints
                // Track.
                .Arc(color: circularTrackColor, strokeWidth: strokeWidth, strokeCap: strokeCap)
                // Active indicator.
                .Arc(color: color, strokeWidth: strokeWidth, strokeCap: strokeCap));
    }

    [Fact(
        DisplayName = "CircularProgressIndicator.year2023 set to false and provided circularTrackColor does not "
            + "throw exception")]
    public void CircularProgressIndicatorYear2023SetToFalseAndProvidedCircularTrackColorDoesNotThrowException()
    {
        using FrameworkDartTester tester = CreateTester();
        var circularTrackColor = new Color(0XFF0000FF);
        var theme = new ThemeData(
            progressIndicatorTheme: new ProgressIndicatorThemeData(
                CircularTrackColor: circularTrackColor,
                Year2023: false));

        tester.PumpWidget(new Theme(data: theme, child: new Center(child: new CircularProgressIndicator())));

        Assert.Null(tester.TakeException());
    }

    [Fact(
        DisplayName = "Opt into 2024 CircularProgressIndicator appearance with "
            + "ProgressIndicatorThemeData.year2023")]
    public void OptInto2024CircularProgressIndicatorAppearanceWithProgressIndicatorThemeDataYear2023()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(progressIndicatorTheme: new ProgressIndicatorThemeData(Year2023: false));
        EdgeInsetsGeometry padding = EdgeInsets.All(4.0);
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new Center(child: new CircularProgressIndicator(value: 0.5)))));

        Size indicatorBoxSize = tester.GetSize(Find.Descendant(
            of: Find.ByType<CircularProgressIndicator>(),
            matching: Find.ByType<ConstrainedBox>()));
        Assert.Equal(
            new Size(indicatorBoxSize.Width + padding.Horizontal, indicatorBoxSize.Height + padding.Vertical),
            tester.GetSize(Find.ByType<CircularProgressIndicator>()));
        PaintAssert.Paints(
            Find.ByType<CircularProgressIndicator>(),
            PaintPattern.Paints
                // Track.
                .Arc(
                    rect: Rect.FromLTRB(2.0, 2.0, 38.0, 38.0),
                    color: theme.ColorScheme.SecondaryContainer,
                    strokeWidth: 4.0,
                    strokeCap: StrokeCap.Round,
                    style: PaintingStyle.Stroke)
                // Active indicator.
                .Arc(
                    rect: Rect.FromLTRB(2.0, 2.0, 38.0, 38.0),
                    color: theme.ColorScheme.Primary,
                    strokeWidth: 4.0,
                    strokeCap: StrokeCap.Round,
                    style: PaintingStyle.Stroke));
    }

    [Fact(DisplayName = "CircularProgressIndicator.year2023 overrides ProgressIndicatorThemeData.year2023")]
    public void CircularProgressIndicatorYear2023OverridesProgressIndicatorThemeDataYear2023()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(progressIndicatorTheme: new ProgressIndicatorThemeData(Year2023: false));
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(
                body: new Center(child: new CircularProgressIndicator(year2023: true, value: 0.5)))));

        Size indicatorBoxSize = tester.GetSize(Find.Descendant(
            of: Find.ByType<CircularProgressIndicator>(),
            matching: Find.ByType<ConstrainedBox>()));
        Assert.Equal(indicatorBoxSize, tester.GetSize(Find.ByType<CircularProgressIndicator>()));
        PaintAssert.Paints(
            Find.ByType<CircularProgressIndicator>(),
            PaintPattern.Paints
                // Active indicator.
                .Arc(
                    rect: Rect.FromLTRB(-0.0, -0.0, 36.0, 36.0),
                    color: theme.ColorScheme.Primary,
                    strokeWidth: 4.0,
                    style: PaintingStyle.Stroke));
    }

    [Fact(DisplayName = "Opt into 2024 LinearProgressIndicator appearance with ProgressIndicatorThemeData.year2023")]
    public void OptInto2024LinearProgressIndicatorAppearanceWithProgressIndicatorThemeDataYear2023()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(progressIndicatorTheme: new ProgressIndicatorThemeData(Year2023: false));
        const double defaultTrackGap = 4.0;
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new SizedBox(width: 200.0, child: new LinearProgressIndicator(value: 0.5)))));

        PaintAssert.Paints(
            Find.ByType<LinearProgressIndicator>(),
            PaintPattern.Paints
                // Track.
                .RRect(
                    rrect: RRect.FromLTRBR(100.0 + defaultTrackGap, 0.0, 200.0, 4.0, Radius.Circular(2.0)),
                    color: theme.ColorScheme.SecondaryContainer)
                // Stop indicator.
                .Circle(x: 198.0, y: 2.0, radius: 2.0, color: theme.ColorScheme.Primary)
                // Active track.
                .RRect(
                    rrect: RRect.FromLTRBR(0.0, 0.0, 100.0, 4.0, Radius.Circular(2.0)),
                    color: theme.ColorScheme.Primary));
    }

    [Fact(DisplayName = "LinearProgressIndicator.year2023 overrides ProgressIndicatorThemeData.year2023")]
    public void LinearProgressIndicatorYear2023OverridesProgressIndicatorThemeDataYear2023()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(progressIndicatorTheme: new ProgressIndicatorThemeData(Year2023: false));
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(
                body: new SizedBox(width: 200.0, child: new LinearProgressIndicator(year2023: true, value: 0.5)))));

        PaintAssert.Paints(
            Find.ByType<LinearProgressIndicator>(),
            PaintPattern.Paints
                // Track.
                .Rect(rect: Rect.FromLTRB(0.0, 0.0, 200.0, 4.0), color: theme.ColorScheme.SecondaryContainer)
                // Active track.
                .Rect(rect: Rect.FromLTRB(0.0, 0.0, 100.0, 4.0), color: theme.ColorScheme.Primary));
    }

    [Fact(DisplayName = "LinearProgressIndicator reflects the value of the theme controller")]
    public void LinearProgressIndicatorReflectsTheValueOfTheThemeController()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildApp(
            AnimationController? widgetController = null,
            AnimationController? indicatorThemeController = null,
            AnimationController? globalThemeController = null) => new MaterialApp(
            home: new Material.Material(
                child: new Center(
                    child: new Theme(
                        data: new ThemeData(
                            progressIndicatorTheme: new ProgressIndicatorThemeData(
                                Controller: globalThemeController)),
                        child: new ProgressIndicatorTheme(
                            data: new ProgressIndicatorThemeData(Controller: indicatorThemeController),
                            child: new SizedBox(
                                width: 200.0,
                                child: new LinearProgressIndicator(controller: widgetController)))))));

        void ExpectProgressAt(double left, double right)
        {
            PaintPattern expectedPaints = PaintPattern.Paints;
            if (right < 200)
            {
                // Right track
                expectedPaints.Rect(rect: Rect.FromLTRB(right, 0.0, 200, 4.0));
            }

            expectedPaints.Rect(rect: Rect.FromLTRB(left, 0.0, right, 4.0));
            if (left > 0)
            {
                // Left track
                expectedPaints.Rect(rect: Rect.FromLTRB(0, 0.0, left, 4.0));
            }

            PaintAssert.Paints(Find.ByType<LinearProgressIndicator>(), expectedPaints);
        }

        tester.PumpWidget(BuildApp());
        tester.Pump(TimeSpan.FromMilliseconds(500));
        ExpectProgressAt(left: 16.028758883476257, right: 141.07513427734375);

        var globalThemeController = new AnimationController(vsync: new TestVSync(), value: 0.1);
        AddTearDown(() => globalThemeController.Dispose());
        tester.PumpWidget(BuildApp(globalThemeController: globalThemeController));
        ExpectProgressAt(left: 0.0, right: 37.14974820613861);

        var indicatorThemeController = new AnimationController(vsync: new TestVSync(), value: 0.5);
        AddTearDown(() => indicatorThemeController.Dispose());
        tester.PumpWidget(BuildApp(
            globalThemeController: globalThemeController,
            indicatorThemeController: indicatorThemeController));
        ExpectProgressAt(left: 127.79541015625, right: 200.0);

        var widgetController = new AnimationController(vsync: new TestVSync(), value: 0.8);
        AddTearDown(() => widgetController.Dispose());
        tester.PumpWidget(BuildApp(
            globalThemeController: globalThemeController,
            indicatorThemeController: indicatorThemeController,
            widgetController: widgetController));
        ExpectProgressAt(left: 98.24226796627045, right: 181.18448555469513);
    }

    [Fact(DisplayName = "CircularProgressIndicator reflects the value of the theme controller")]
    public void CircularProgressIndicatorReflectsTheValueOfTheThemeController()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildApp(
            AnimationController? widgetController = null,
            AnimationController? indicatorThemeController = null,
            AnimationController? globalThemeController = null) => new MaterialApp(
            home: new Material.Material(
                child: new Center(
                    child: new Theme(
                        data: new ThemeData(
                            progressIndicatorTheme: new ProgressIndicatorThemeData(
                                Color: MaterialColors.Black,
                                LinearTrackColor: MaterialColors.Green,
                                Controller: globalThemeController)),
                        child: new ProgressIndicatorTheme(
                            data: new ProgressIndicatorThemeData(Controller: indicatorThemeController),
                            child: new SizedBox(
                                width: 200.0,
                                child: new CircularProgressIndicator(controller: widgetController)))))));

        void ExpectProgressAt(double start, double sweep)
        {
            PaintAssert.Paints(
                Find.ByType<CircularProgressIndicator>(),
                PaintPattern.Paints.Arc(startAngle: start, sweepAngle: sweep));
        }

        tester.PumpWidget(BuildApp());
        tester.Pump(TimeSpan.FromMilliseconds(500));
        ExpectProgressAt(start: 0.43225767465697107, sweep: 4.52182126629162);

        var globalThemeController = new AnimationController(vsync: new TestVSync(), value: 0.1);
        AddTearDown(() => globalThemeController.Dispose());
        tester.PumpWidget(BuildApp(globalThemeController: globalThemeController));
        ExpectProgressAt(start: 0.628318530718057, sweep: 2.8904563625380906);

        var indicatorThemeController = new AnimationController(vsync: new TestVSync(), value: 0.5);
        AddTearDown(() => indicatorThemeController.Dispose());
        tester.PumpWidget(BuildApp(
            globalThemeController: globalThemeController,
            indicatorThemeController: indicatorThemeController));
        ExpectProgressAt(start: 1.5707963267948966, sweep: 0.001);

        var widgetController = new AnimationController(vsync: new TestVSync(), value: 0.8);
        AddTearDown(() => widgetController.Dispose());
        tester.PumpWidget(BuildApp(
            globalThemeController: globalThemeController,
            indicatorThemeController: indicatorThemeController,
            widgetController: widgetController));
        ExpectProgressAt(start: 2.520489337828999, sweep: 4.076855234710353);
    }
}
