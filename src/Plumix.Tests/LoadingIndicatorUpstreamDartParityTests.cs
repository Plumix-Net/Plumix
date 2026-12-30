using Plumix.Foundation;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.SemanticsMatchers;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/loading_indicator_test.dart (material_ui 1.14.0)

[Collection(SchedulerTestCollection.Name)]
public sealed class LoadingIndicatorUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly ThemeData AppTheme = new();

    private static Finder IndicatorFinder => Find.ByType<LoadingIndicator>();

    private static Widget BuildApp(Widget child) =>
        new MaterialApp(theme: AppTheme, home: new Center(child: child));

    private static CustomPainter PainterOf(FrameworkDartTester tester) => tester
        .Widget<CustomPaint>(Find.Descendant(of: IndicatorFinder, matching: Find.ByType<CustomPaint>()))
        .Painter!;

    /// <summary>The first <paramref name="method"/> call that the indicator paints.</summary>
    private static CanvasCall PaintedCall(string method, Finder? finder = null)
    {
        CanvasCall? result = null;
        PaintAssert.Paints(finder ?? IndicatorFinder, PaintPattern.Paints.Something(call =>
        {
            if (call.Method != method)
            {
                return false;
            }

            result = call;
            return true;
        }));
        return result!.Value;
    }

    /// <summary>The rotation of the canvas that the indicator paints its shape with.</summary>
    private static double PaintedRotation() => PaintedCall("rotate").Radius!.Value;

    /// <summary>The scale of the canvas that the indicator paints its shape with.</summary>
    private static double PaintedScale() => PaintedCall("scale").Dx!.Value;

    /// <summary>
    /// The bounds of the shape that the indicator paints, before the canvas is transformed to fit it to the indicator.
    /// </summary>
    private static Rect PaintedShapeBounds() => PaintedCall("drawPath").Path!.GetBounds();

    private static double PaintedAspectRatio()
    {
        Rect bounds = PaintedShapeBounds();
        return bounds.Width / bounds.Height;
    }

    private static ShapeDecoration? ContainerDecorationOf(FrameworkDartTester tester)
    {
        Finder finder = Find.Descendant(of: IndicatorFinder, matching: Find.ByType<DecoratedBox>());
        return finder.HasFound ? (ShapeDecoration)tester.Widget<DecoratedBox>(finder).Decoration : null;
    }

    private static void AssertNotNear(double unexpected, double actual) =>
        Assert.True(Math.Abs(unexpected - actual) > PrecisionErrorTolerance, $"{actual} is near {unexpected}");

    [Fact(DisplayName = "LoadingIndicator has the default size")]
    public void LoadingIndicatorHasTheDefaultSize()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildApp(new LoadingIndicator()));
        Assert.Equal(new Size(48, 48), tester.GetSize(IndicatorFinder));

        tester.PumpWidget(BuildApp(LoadingIndicator.Contained()));
        Assert.Equal(new Size(48, 48), tester.GetSize(IndicatorFinder));
    }

    [Fact(DisplayName = "LoadingIndicator fills tight constraints")]
    public void LoadingIndicatorFillsTightConstraints()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildApp(new SizedBox(width: 100, height: 100, child: LoadingIndicator.Contained())));
        double squareScale = PaintedScale();

        tester.PumpWidget(BuildApp(new SizedBox(width: 200, height: 100, child: LoadingIndicator.Contained())));
        Assert.Equal(new Size(200, 100), tester.GetSize(IndicatorFinder));

        // The shape is centered, and sized by the shortest side.
        CanvasCall translation = PaintedCall("translate");
        Assert.Equal(new Offset(100, 50), new Offset(translation.Dx!.Value, translation.Dy!.Value));
        Near(squareScale, PaintedScale());
    }

    [Fact(DisplayName = "LoadingIndicator respects constraints")]
    public void LoadingIndicatorRespectsConstraints()
    {
        using FrameworkDartTester tester = CreateTester();
        var constraints = BoxConstraints.TightFor(width: 24, height: 24);

        tester.PumpWidget(BuildApp(new LoadingIndicator(constraints: constraints)));
        Assert.Equal(new Size(24, 24), tester.GetSize(IndicatorFinder));

        tester.PumpWidget(BuildApp(LoadingIndicator.Contained(constraints: constraints)));
        Assert.Equal(new Size(24, 24), tester.GetSize(IndicatorFinder));
    }

    [Fact(DisplayName = "LoadingIndicator draws its shapes at the active indicator size")]
    public void LoadingIndicatorDrawsItsShapesAtTheActiveIndicatorSize()
    {
        using FrameworkDartTester tester = CreateTester();
        // A circle needs no extra room to rotate, so it fills the 38dp active indicator of a 48dp indicator.
        tester.PumpWidget(BuildApp(new LoadingIndicator(
            value: 0.0,
            polygons: [MaterialShapes.Circle, MaterialShapes.Circle])));
        Near(38.0, PaintedScale(), epsilon: 0.001);
    }

    [Fact(DisplayName = "LoadingIndicator does not crash at zero area")]
    public void LoadingIndicatorDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildApp(SizedBox.Shrink(child: new LoadingIndicator())));
        Assert.Equal(new Size(0, 0), tester.GetSize(IndicatorFinder));

        tester.PumpWidget(BuildApp(SizedBox.Shrink(child: LoadingIndicator.Contained())));
        Assert.Equal(new Size(0, 0), tester.GetSize(IndicatorFinder));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "LoadingIndicator has the default colors")]
    public void LoadingIndicatorHasTheDefaultColors()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildApp(new LoadingIndicator()));
        Assert.Null(ContainerDecorationOf(tester));
        PaintAssert.Paints(IndicatorFinder, PaintPattern.Paints.Path(color: AppTheme.ColorScheme.Primary));

        tester.PumpWidget(BuildApp(LoadingIndicator.Contained()));
        ShapeDecoration decoration = ContainerDecorationOf(tester)!;
        Assert.Equal(AppTheme.ColorScheme.PrimaryContainer, decoration.Color);
        Assert.Equal(new StadiumBorder(), decoration.Shape);
        PaintAssert.Paints(IndicatorFinder, PaintPattern.Paints.Path(color: AppTheme.ColorScheme.OnPrimaryContainer));
    }

    [Fact(DisplayName = "LoadingIndicator uses the given colors and shape")]
    public void LoadingIndicatorUsesTheGivenColorsAndShape()
    {
        using FrameworkDartTester tester = CreateTester();
        var color = new Color(0xfffffff0);
        var containerColor = new Color(0xfffffff1);
        var containerShape = new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(8)));

        tester.PumpWidget(BuildApp(new LoadingIndicator(color: color)));
        PaintAssert.Paints(IndicatorFinder, PaintPattern.Paints.Path(color: color));

        tester.PumpWidget(BuildApp(LoadingIndicator.Contained(
            color: color,
            containerColor: containerColor,
            containerShape: containerShape)));
        ShapeDecoration decoration = ContainerDecorationOf(tester)!;
        Assert.Equal(containerColor, decoration.Color);
        Assert.Equal(containerShape, decoration.Shape);
        PaintAssert.Paints(IndicatorFinder, PaintPattern.Paints.Path(color: color));
    }

    [Fact(DisplayName = "Indeterminate LoadingIndicator keeps animating")]
    public void IndeterminateLoadingIndicatorKeepsAnimating()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildApp(new LoadingIndicator()));
        Assert.True(tester.HasRunningAnimations);

        // Sample across several morphs to make sure the indicator keeps going after each one completes.
        for (int i = 0; i < 20; i++)
        {
            double rotation = PaintedRotation();
            tester.Pump(Ms(100));
            AssertNotNear(rotation, PaintedRotation());
        }

        Assert.True(tester.HasRunningAnimations);
    }

    [Fact(DisplayName = "Indeterminate LoadingIndicator rotates a quarter turn per morph")]
    public void IndeterminateLoadingIndicatorRotatesAQuarterTurnPerMorph()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildApp(new LoadingIndicator()));
        Near(0.0, PaintedRotation());

        // The spring overshoots, which turns the shape past its quarter turn.
        tester.Pump(Ms(280));
        Assert.True(PaintedRotation() > 2 * Math.PI * (280.0 / 4666 + 1.0 / 4));

        // Each 650ms morph adds a quarter turn to a constant rotation of one turn per 4666ms.
        tester.Pump(Ms(370));
        Near(2 * Math.PI * (650.0 / 4666 + 1.0 / 4), PaintedRotation());
    }

    [Fact(DisplayName = "Indeterminate LoadingIndicator loops back to its first polygon")]
    public void IndeterminateLoadingIndicatorLoopsBackToItsFirstPolygon()
    {
        using FrameworkDartTester tester = CreateTester();
        // Each rectangle has its own aspect ratio, which tells which one is drawn.
        tester.PumpWidget(BuildApp(new LoadingIndicator(polygons:
        [
            RoundedPolygon.Rectangle(width: 4, height: 1),
            RoundedPolygon.Rectangle(width: 1, height: 4),
        ])));
        Near(4.0, PaintedAspectRatio());

        // Each morph takes 650ms, after which the next one starts.
        tester.Pump(Ms(650));
        Near(0.25, PaintedAspectRatio());

        tester.Pump(Ms(650));
        Near(4.0, PaintedAspectRatio());
    }

    [Fact(DisplayName = "Indeterminate LoadingIndicator repaints without rebuilding")]
    public void IndeterminateLoadingIndicatorRepaintsWithoutRebuilding()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildApp(new LoadingIndicator()));
        CustomPainter painter = PainterOf(tester);
        double rotation = PaintedRotation();

        // The painter listens to the animation directly, so the same painter paints each frame.
        tester.Pump(Ms(100));
        Assert.Same(painter, PainterOf(tester));
        AssertNotNear(rotation, PaintedRotation());
    }

    [Fact(DisplayName = "Determinate LoadingIndicator does not animate")]
    public void DeterminateLoadingIndicatorDoesNotAnimate()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildApp(new LoadingIndicator(value: 0.5)));
        Assert.False(tester.HasRunningAnimations);

        CustomPainter painter = PainterOf(tester);
        tester.Pump(Ms(100));
        Assert.False(PainterOf(tester).ShouldRepaint(painter));
    }

    [Fact(DisplayName = "Determinate LoadingIndicator repaints when its value changes")]
    public void DeterminateLoadingIndicatorRepaintsWhenItsValueChanges()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildApp(new LoadingIndicator(value: 0.25)));
        CustomPainter painter = PainterOf(tester);

        tester.PumpWidget(BuildApp(new LoadingIndicator(value: 0.75)));
        Assert.True(PainterOf(tester).ShouldRepaint(painter));
    }

    [Theory(DisplayName = "Determinate LoadingIndicator rotates counterclockwise as its value grows")]
    [InlineData(0.0, 0.0)]
    [InlineData(0.5, -Math.PI / 2)]
    [InlineData(1.0, -Math.PI)]
    public void DeterminateLoadingIndicatorRotatesCounterclockwiseAsItsValueGrows(double value, double rotation)
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildApp(new LoadingIndicator(value: value)));
        Near(rotation, PaintedRotation());
    }

    [Theory(DisplayName = "LoadingIndicator clamps its value")]
    [InlineData(1.0, 2.0)]
    [InlineData(0.0, -1.0)]
    public void LoadingIndicatorClampsItsValue(double value, double outOfRangeValue)
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildApp(new LoadingIndicator(value: value)));
        CustomPainter painter = PainterOf(tester);

        tester.PumpWidget(BuildApp(new LoadingIndicator(value: outOfRangeValue)));
        Assert.False(PainterOf(tester).ShouldRepaint(painter));
    }

    [Fact(DisplayName = "LoadingIndicator clamps its semantics value")]
    public void LoadingIndicatorClampsItsSemanticsValue()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();

        tester.PumpWidget(BuildApp(new LoadingIndicator(value: 2.0)));
        Assert.Equal("100", tester.GetSemantics(IndicatorFinder).GetSemanticsData().Value);

        tester.PumpWidget(BuildApp(new LoadingIndicator(value: -1.0)));
        Assert.Equal("0", tester.GetSemantics(IndicatorFinder).GetSemanticsData().Value);
        handle.Dispose();
    }

    [Fact(DisplayName = "A complete determinate LoadingIndicator turns indeterminate without a seam")]
    public void ACompleteDeterminateLoadingIndicatorTurnsIndeterminateWithoutASeam()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildApp(LoadingIndicator.Contained(value: 1.0)));
        double determinateRotation = PaintedRotation();
        Rect determinateBounds = PaintedShapeBounds();

        tester.PumpWidget(BuildApp(LoadingIndicator.Contained()));
        Rect indeterminateBounds = PaintedShapeBounds();

        // The bounds include the curves' control points, which differ slightly as the same shape is split into curves
        // differently by each morph.
        Near(determinateRotation, PaintedRotation());
        Near(determinateBounds.Width, indeterminateBounds.Width, epsilon: 0.5);
        Near(determinateBounds.Height, indeterminateBounds.Height, epsilon: 0.5);
    }

    [Fact(DisplayName = "Default determinate and indeterminate shapes are drawn at the same size")]
    public void DefaultDeterminateAndIndeterminateShapesAreDrawnAtTheSameSize()
    {
        using FrameworkDartTester tester = CreateTester();
        // Both start from shapes that fill their bounds, a circle and a soft burst.
        tester.PumpWidget(BuildApp(new LoadingIndicator(value: 0.0)));
        Rect circle = PaintedShapeBounds();
        double determinateScale = PaintedScale();
        tester.PumpWidget(BuildApp(new LoadingIndicator()));
        Rect softBurst = PaintedShapeBounds();

        Near(softBurst.Width, circle.Width, epsilon: 1.0);
        Near(softBurst.Height, circle.Height, epsilon: 1.0);
        Near(determinateScale, PaintedScale());
    }

    [Fact(DisplayName = "LoadingIndicator switches between determinate and indeterminate")]
    public void LoadingIndicatorSwitchesBetweenDeterminateAndIndeterminate()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildApp(new LoadingIndicator()));
        Assert.True(tester.HasRunningAnimations);

        tester.PumpWidget(BuildApp(new LoadingIndicator(value: 0.5)));
        Assert.False(tester.HasRunningAnimations);

        tester.PumpWidget(BuildApp(new LoadingIndicator()));
        Assert.True(tester.HasRunningAnimations);
    }

    [Fact(DisplayName = "LoadingIndicator keeps its semantics node when switching modes")]
    public void LoadingIndicatorKeepsItsSemanticsNodeWhenSwitchingModes()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        tester.PumpWidget(BuildApp(new LoadingIndicator(value: 1.0)));
        int id = tester.GetSemantics(IndicatorFinder).Id;

        tester.PumpWidget(BuildApp(new LoadingIndicator()));
        Assert.Equal(id, tester.GetSemantics(IndicatorFinder).Id);

        tester.PumpWidget(BuildApp(new LoadingIndicator(value: 0.5)));
        Assert.Equal(id, tester.GetSemantics(IndicatorFinder).Id);
        handle.Dispose();
    }

    [Fact(DisplayName = "Indeterminate LoadingIndicator keeps its rotation when its polygons change")]
    public void IndeterminateLoadingIndicatorKeepsItsRotationWhenItsPolygonsChange()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildApp(new LoadingIndicator()));
        tester.Pump(Ms(1000));
        double rotation = PaintedRotation();

        tester.PumpWidget(BuildApp(new LoadingIndicator(polygons: [MaterialShapes.Square, MaterialShapes.Heart])));
        Near(rotation, PaintedRotation());
        Assert.True(tester.HasRunningAnimations);

        tester.Pump(Ms(100));
        AssertNotNear(rotation, PaintedRotation());
    }

    [Fact(DisplayName = "LoadingIndicator morphs between the given polygons")]
    public void LoadingIndicatorMorphsBetweenTheGivenPolygons()
    {
        using FrameworkDartTester tester = CreateTester();
        List<RoundedPolygon> polygons = [MaterialShapes.Square, MaterialShapes.Triangle];

        tester.PumpWidget(BuildApp(new LoadingIndicator(value: 0.0, polygons: polygons)));
        CustomPainter startPainter = PainterOf(tester);

        tester.PumpWidget(BuildApp(new LoadingIndicator(value: 1.0, polygons: polygons)));
        Assert.True(PainterOf(tester).ShouldRepaint(startPainter));

        // Equal polygons, even in a new list, keep the same morphs.
        CustomPainter endPainter = PainterOf(tester);
        tester.PumpWidget(BuildApp(new LoadingIndicator(value: 1.0, polygons: [.. polygons])));
        Assert.False(PainterOf(tester).ShouldRepaint(endPainter));

        tester.PumpWidget(BuildApp(new LoadingIndicator(
            value: 1.0,
            polygons: [MaterialShapes.Square, MaterialShapes.Heart])));
        Assert.True(PainterOf(tester).ShouldRepaint(endPainter));
    }

    [Theory(DisplayName = "Determinate LoadingIndicator morphs through each of its polygons")]
    [InlineData(0.0, 4.0)]
    [InlineData(0.5, 1.0)]
    [InlineData(1.0, 0.25)]
    public void DeterminateLoadingIndicatorMorphsThroughEachOfItsPolygons(double value, double aspectRatio)
    {
        using FrameworkDartTester tester = CreateTester();
        // Each rectangle has its own aspect ratio, which tells which one is drawn.
        tester.PumpWidget(BuildApp(new LoadingIndicator(
            value: value,
            polygons:
            [
                RoundedPolygon.Rectangle(width: 4, height: 1),
                RoundedPolygon.Rectangle(),
                RoundedPolygon.Rectangle(width: 1, height: 4),
            ])));
        Near(aspectRatio, PaintedAspectRatio());
    }

    [Fact(DisplayName = "LoadingIndicator updates when its polygons list is changed in place")]
    public void LoadingIndicatorUpdatesWhenItsPolygonsListIsChangedInPlace()
    {
        using FrameworkDartTester tester = CreateTester();
        List<RoundedPolygon> polygons = [MaterialShapes.Square, MaterialShapes.Triangle];

        tester.PumpWidget(BuildApp(new LoadingIndicator(value: 1.0, polygons: polygons)));
        CustomPainter painter = PainterOf(tester);

        polygons[1] = MaterialShapes.Heart;
        tester.PumpWidget(BuildApp(new LoadingIndicator(value: 1.0, polygons: polygons)));
        Assert.True(PainterOf(tester).ShouldRepaint(painter));
    }

    [Fact(DisplayName = "LoadingIndicator ignores collapsed polygons when scaling its shapes")]
    public void LoadingIndicatorIgnoresCollapsedPolygonsWhenScalingItsShapes()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildApp(new LoadingIndicator(
            value: 1.0,
            polygons: [MaterialShapes.Square, MaterialShapes.Square])));
        double expectedScale = PaintedScale();

        tester.PumpWidget(BuildApp(new LoadingIndicator(
            value: 1.0,
            polygons: [new RoundedPolygon(4, radius: 0), MaterialShapes.Square])));
        Near(expectedScale, PaintedScale());
    }

    [DebugOnlyFact(DisplayName = "LoadingIndicator asserts that it has at least two polygons")]
    public void LoadingIndicatorAssertsThatItHasAtLeastTwoPolygons()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildApp(new LoadingIndicator(polygons: [MaterialShapes.Circle])));
        Assert.Contains("at least two polygons", Assert.IsType<AssertionError>(tester.TakeException()).Message);
    }

    [Fact(DisplayName = "Indeterminate LoadingIndicator semantics")]
    public void IndeterminateLoadingIndicatorSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        tester.PumpWidget(BuildApp(new LoadingIndicator(semanticsLabel: "Loading")));

        ExpectSemantics(
            tester.GetSemantics(IndicatorFinder),
            MatchesSemantics(
                label: "Loading",
                textDirection: TextDirection.Ltr,
                role: SemanticsRole.LoadingSpinner));
        handle.Dispose();
    }

    [Fact(DisplayName = "LoadingIndicator has its own semantics node inside a button")]
    public void LoadingIndicatorHasItsOwnSemanticsNodeInsideAButton()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        tester.PumpWidget(BuildApp(new FilledButton(
            onPressed: () => { },
            child: new LoadingIndicator(value: 0.5, semanticsLabel: "Progress"))));

        SemanticsNode buttonNode = tester.GetSemantics(Find.ByType<FilledButton>());
        SemanticsNode indicatorNode = tester.GetSemantics(IndicatorFinder);
        Assert.NotEqual(buttonNode.Id, indicatorNode.Id);
        Assert.NotEqual(SemanticsRole.ProgressBar, buttonNode.GetSemanticsData().Role);
        ExpectSemantics(buttonNode, ContainsSemantics(isButton: true));
        ExpectSemantics(
            indicatorNode,
            ContainsSemantics(label: "Progress", value: "50", role: SemanticsRole.ProgressBar));
        handle.Dispose();
    }

    [Fact(DisplayName = "Determinate LoadingIndicator semantics")]
    public void DeterminateLoadingIndicatorSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        tester.PumpWidget(BuildApp(LoadingIndicator.Contained(value: 0.25, semanticsLabel: "Progress")));

        ExpectSemantics(
            tester.GetSemantics(IndicatorFinder),
            MatchesSemantics(
                label: "Progress",
                value: "25",
                minValue: "0",
                maxValue: "100",
                textDirection: TextDirection.Ltr,
                role: SemanticsRole.ProgressBar));
        handle.Dispose();
    }

    [Fact(DisplayName = "LoadingIndicator stops animating when tickers are disabled")]
    public void LoadingIndicatorStopsAnimatingWhenTickersAreDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildApp(new TickerMode(enabled: false, child: new LoadingIndicator())));
        Assert.False(tester.HasRunningAnimations);

        tester.PumpWidget(BuildApp(new TickerMode(enabled: true, child: new LoadingIndicator())));
        Assert.True(tester.HasRunningAnimations);
    }

    [DebugOnlyFact(DisplayName = "Default LoadingIndicator debugFillProperties")]
    public void DefaultLoadingIndicatorDebugFillProperties()
    {
        var builder = new DiagnosticPropertiesBuilder();
        new LoadingIndicator().DebugFillProperties(builder);
        Assert.Equal(["<indeterminate>"], DescriptionOf(builder));
    }

    [DebugOnlyFact(DisplayName = "LoadingIndicator implements debugFillProperties")]
    public void LoadingIndicatorImplementsDebugFillProperties()
    {
        var builder = new DiagnosticPropertiesBuilder();
        List<RoundedPolygon> polygons = [MaterialShapes.Square, MaterialShapes.Heart];
        LoadingIndicator.Contained(
            value: 0.5,
            color: new Color(0xfffffff0),
            containerColor: new Color(0xfffffff1),
            containerShape: new CircleBorder(),
            polygons: polygons,
            constraints: BoxConstraints.TightFor(width: 24, height: 24),
            semanticsLabel: "label").DebugFillProperties(builder);

        Assert.Equal(
            [
                "50.0%",
                $"color: {new Color(0xfffffff0)}",
                $"containerColor: {new Color(0xfffffff1)}",
                "containerShape: CircleBorder(BorderSide(width: 0.0, style: none))",
                $"polygons: {string.Join(", ", polygons)}",
                "constraints: BoxConstraints(w=24.0, h=24.0)",
                "semanticsLabel: \"label\"",
                "contained",
            ],
            DescriptionOf(builder));
    }

    // The repository has no golden infrastructure. The two upstream golden tests check the painted shape, its rotation
    // and its scale at the same values and times instead of comparing 'loading_indicator.determinate.*.png' and
    // 'loading_indicator.indeterminate.*.png'.

    [Theory(DisplayName = "Determinate LoadingIndicator golden")]
    [InlineData(0.0)]
    [InlineData(0.25)]
    [InlineData(0.5)]
    [InlineData(0.75)]
    [InlineData(1.0)]
    public void DeterminateLoadingIndicatorGolden(double value)
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildApp(new Row(
            mainAxisSize: MainAxisSize.Min,
            children:
            [
                new SizedBox(width: 100, height: 100, child: new LoadingIndicator(value: value)),
                new SizedBox(width: 100, height: 100, child: LoadingIndicator.Contained(value: value)),
            ])));

        var morph = new Morph(
            LoadingIndicator.DeterminatePolygons[0].Normalized(),
            LoadingIndicator.DeterminatePolygons[1].Normalized());
        AssertPaintedPose(morph.ToPath(value).GetBounds(), -value * Math.PI);
    }

    [Fact(DisplayName = "Indeterminate LoadingIndicator golden")]
    public void IndeterminateLoadingIndicatorGolden()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildApp(new Row(
            mainAxisSize: MainAxisSize.Min,
            children:
            [
                new SizedBox(width: 100, height: 100, child: new LoadingIndicator()),
                new SizedBox(width: 100, height: 100, child: LoadingIndicator.Contained()),
            ])));

        // Captures the start of a morph, the middle of its spring overshoot, and the hold after it settles, across a
        // few morphs.
        RoundedPolygon[] shapes =
        [
            MaterialShapes.SoftBurst,
            MaterialShapes.Cookie9Sided,
            MaterialShapes.Pentagon,
            MaterialShapes.Pill,
        ];
        int elapsedMs = 0;
        foreach (int ms in new[] { 0, 150, 500, 650, 800, 1150, 1300, 1450 })
        {
            tester.Pump(Ms(ms - elapsedMs));
            elapsedMs = ms;

            // The step response of an underdamped spring with a stiffness of 200 and a damping ratio of 0.6.
            double seconds = ms % 650 / 1000.0;
            double decay = 0.6 * Math.Sqrt(200);
            double frequency = 0.8 * Math.Sqrt(200);
            double progress = 1 - Math.Exp(-decay * seconds)
                * (Math.Cos(frequency * seconds) + decay / frequency * Math.Sin(frequency * seconds));
            int morphIndex = ms / 650;
            var morph = new Morph(shapes[morphIndex].Normalized(), shapes[morphIndex + 1].Normalized());
            AssertPaintedPose(
                morph.ToPath(progress).GetBounds(),
                2 * Math.PI * (ms / 4666.0 + (morphIndex + progress) / 4),
                epsilon: 0.005);
        }
    }

    /// <summary>Checks the default and the contained indicators, each in a 100 by 100 box.</summary>
    private static void AssertPaintedPose(Rect shapeBounds, double rotation, double epsilon = 1e-6)
    {
        foreach (Finder finder in new[] { IndicatorFinder.First, IndicatorFinder.Last })
        {
            Near(rotation, PaintedCall("rotate", finder).Radius!.Value, epsilon);
            Near(shapeBounds, PaintedCall("drawPath", finder).Path!.GetBounds(), epsilon);
            // Only the shape's own extra room for rotating makes it smaller than the active indicator.
            double scale = PaintedCall("scale", finder).Dx!.Value;
            Assert.InRange(scale, 60.0, 100.0 * 38.0 / 48.0);
        }
    }
}
