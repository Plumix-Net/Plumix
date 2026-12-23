using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/{slider,slider_theme,range_slider}_test.dart (material_ui 1.11.1): the tests
// the 1.0.0 -> 1.11.1 delta added.

[Collection(SchedulerTestCollection.Name)]
public sealed class SliderDeltaDartParityTests : IDisposable
{
    private static readonly Color OverlayColor = new(0xFF800080);

    public SliderDeltaDartParityTests()
    {
        FocusManager.Instance.ResetForTests();
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.Android;
    }

    public void Dispose()
    {
        PlatformDefaults.DebugTargetPlatformOverride = null;
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.Automatic;
        FocusManager.Instance.ResetForTests();
    }

    private static Widget App(Widget child, TextDirection textDirection = TextDirection.Ltr) => new MaterialApp(
        home: new Directionality(textDirection, new Material.Material(child: new Center(child: child))));

    private static RenderObject MaterialOf<T>(FrameworkDartTester tester) where T : Widget =>
        (RenderObject)Material.Material.Of(tester.Element(Find.ByType<T>()));

    [Fact]
    public void DiscreteSliderHasNoFloatingPointRoundingErrors()
    {
        using var tester = new FrameworkDartTester();
        var values = new List<double>();
        tester.PumpWidget(App(new SizedBox(
            width: 180.0,
            child: new Slider(max: 35.0, divisions: 35, value: 0.0, onChanged: values.Add))));

        Rect rect = tester.GetRect(Find.ByType<Slider>());
        Offset start = rect.TopLeft + new Offset(24.0, rect.Height / 2);
        TestGesture gesture = tester.StartGesture(start, PointerDeviceKind.Touch);
        gesture.MoveTo(start + new Offset((rect.Width - 48.0) * 29.0 / 35.0, 0.0));
        gesture.Up();

        Assert.Equal(29.0, values[^1]);
        Assert.All(values, value => Assert.Equal(Math.Round(value), value));
    }

    [Fact]
    public void DiscreteRangeSliderHasNoFloatingPointRoundingErrors()
    {
        using var tester = new FrameworkDartTester();
        var values = new List<RangeValues>();
        tester.PumpWidget(App(new SizedBox(
            width: 200.0,
            child: new RangeSlider(
                max: 35.0,
                divisions: 35,
                values: new RangeValues(0.0, 35.0),
                onChanged: values.Add))));

        Rect rect = tester.GetRect(Find.ByType<RangeSlider>());
        Offset start = rect.TopLeft + new Offset(24.0, rect.Height / 2);
        TestGesture gesture = tester.StartGesture(start, PointerDeviceKind.Touch);
        gesture.MoveTo(start + new Offset((rect.Width - 48.0) * 29.0 / 35.0, 0.0));
        gesture.Up();

        Assert.NotEmpty(values);
        Assert.All(values, value =>
        {
            Assert.Equal(Math.Round(value.Start), value.Start);
            Assert.Equal(Math.Round(value.End), value.End);
        });
    }

    [Fact]
    public void ActiveTrackIsPaintedOnTopOfTheInactiveTrackInRtl()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(App(
            new SliderTheme(
                data: new SliderThemeData(TrackShape: new RoundedRectSliderTrackShape()),
                child: new Slider(value: 0.5, onChanged: _ => { })),
            TextDirection.Rtl));

        ColorScheme colors = Theme.Of(tester.Element(Find.ByType<Slider>())).ColorScheme;
        PaintAssert.Paints(
            MaterialOf<Slider>(tester),
            PaintPattern.Paints
                .RRect(
                    rrect: RRect.FromLTRBR(24.0, 298.0, 402.0, 302.0, Radius.Circular(2.0)),
                    color: colors.SurfaceContainerHighest)
                .RRect(
                    rrect: RRect.FromLTRBR(398.0, 297.0, 776.0, 303.0, Radius.Circular(3.0)),
                    color: colors.Primary));
    }

    [Fact]
    public void GappedSecondaryTrackIsMirroredInRtl()
    {
        using var tester = new FrameworkDartTester();
        Color secondary = new(0xFF010203);
        tester.PumpWidget(App(
            new SliderTheme(
                data: new SliderThemeData(SecondaryActiveTrackColor: secondary),
                child: new Slider(
#pragma warning disable CS0618 // The upstream test sets the deprecated flag.
                    year2023: false,
#pragma warning restore CS0618
                    value: 0.45,
                    secondaryTrackValue: 0.75,
                    onChanged: _ => { })),
            TextDirection.Rtl));

        // The secondary track stops a track gap before the thumb.
        PaintAssert.Paints(
            MaterialOf<Slider>(tester),
            PaintPattern.Paints.RRect().RRect().RRect(
                rrect: RRect.FromLTRBAndCorners(
                    212.0,
                    292.0,
                    431.6,
                    308.0,
                    topLeft: Radius.Circular(8.0),
                    bottomLeft: Radius.Circular(8.0),
                    topRight: Radius.Circular(2.0),
                    bottomRight: Radius.Circular(2.0)),
                color: secondary));
    }

    [Fact]
    public void SliderLabelRespectsTheHorizontalBuffer()
    {
        using var tester = new FrameworkDartTester();
        var widths = new List<double>();
        tester.PumpWidget(App(new SliderTheme(
            data: new SliderThemeData(
                ShowValueIndicator: ShowValueIndicator.AlwaysVisible,
                ValueIndicatorShape: new LoggingValueIndicatorShape(widths)),
            child: new Slider(
                value: 0.5,
                divisions: 10,
                label: string.Concat(Enumerable.Repeat("A very long label string ", 6)),
                onChanged: _ => { }))));

        TestGesture gesture = tester.StartGesture(tester.GetCenter(Find.ByType<Slider>()), PointerDeviceKind.Touch);
        tester.PumpAndSettle();
        Assert.NotEmpty(widths);
        Assert.InRange(widths[^1], 1.0, 800.0 - 64.0);
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact]
    public void RangeSliderLabelsRespectTheHorizontalBuffer()
    {
        using var tester = new FrameworkDartTester();
        var widths = new List<double>();
        string label = string.Concat(Enumerable.Repeat("A very long label string ", 6));
        tester.PumpWidget(App(new SliderTheme(
            data: new SliderThemeData(
                ShowValueIndicator: ShowValueIndicator.AlwaysVisible,
                RangeValueIndicatorShape: new LoggingRangeValueIndicatorShape(widths)),
            child: new RangeSlider(
                values: new RangeValues(0.2, 0.8),
                divisions: 10,
                labels: new RangeLabels(label, label),
                onChanged: _ => { }))));

        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<RangeSlider>()),
            PointerDeviceKind.Touch);
        tester.PumpAndSettle();
        Assert.NotEmpty(widths);
        Assert.InRange(widths[^1], 1.0, 800.0 - 64.0);
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Theory]
    [InlineData(TextDirection.Ltr, null)]
    [InlineData(TextDirection.Rtl, null)]
    [InlineData(TextDirection.Ltr, false)]
    [InlineData(TextDirection.Rtl, false)]
    public void DiscreteSliderSnapsAtTheVisualMidpointBetweenTicks(TextDirection textDirection, bool? year2023)
    {
        using var tester = new FrameworkDartTester();
        const int divisions = 10;
        var value = new ValueNotifier<double>(0);
        List<Offset> ticks = PumpDiscreteSlider(tester, value, divisions, textDirection, year2023);

        // Ticks are painted left to right in pixel space regardless of text direction.
        double ValueOfTick(int index) => textDirection == TextDirection.Ltr ? index : divisions - index;

        // Smaller than the smallest drift of the unpadded formula.
        const double midpointOffset = 0.05;
        for (int i = 0; i < divisions; i++)
        {
            double midpoint = (ticks[i].Dx + ticks[i + 1].Dx) / 2;
            tester.TapAt(new Offset(midpoint - midpointOffset, ticks[i].Dy));
            tester.Pump();
            Assert.Equal(ValueOfTick(i), value.Value);

            tester.TapAt(new Offset(midpoint + midpointOffset, ticks[i].Dy));
            tester.Pump();
            Assert.Equal(ValueOfTick(i + 1), value.Value);
        }

        for (int i = divisions; i >= 0; i--)
        {
            tester.TapAt(ticks[i]);
            tester.Pump();
            Assert.Equal(ValueOfTick(i), value.Value);
        }
    }

    [Fact]
    public void DiscreteSliderDragAfterATapUsesTheSameTrackCoordinates()
    {
        using var tester = new FrameworkDartTester();
        const int divisions = 100;
        var value = new ValueNotifier<double>(0);
        List<Offset> ticks = PumpDiscreteSlider(tester, value, divisions, TextDirection.Ltr, year2023: false);

        TestGesture gesture = tester.StartGesture(ticks[0], PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(36.0, 0));
        gesture.MoveTo(ticks[^1]);
        tester.Pump();
        Assert.Equal(divisions, value.Value);

        gesture.MoveTo(ticks[0]);
        tester.Pump();
        Assert.Equal(0.0, value.Value);
        gesture.Up();
    }

    [Fact]
    public void DiscreteRangeSliderSnapsAtTheVisualMidpointBetweenTicks()
    {
        using var tester = new FrameworkDartTester();
        const int divisions = 10;
        var centers = new List<Offset>();
        var values = new RangeValues(0, 10);
        tester.PumpWidget(App(new SliderTheme(
            data: new SliderThemeData(RangeTickMarkShape: new RecordingRangeTickMarkShape(centers)),
            child: new StatefulBuilder((_, setState) => new RangeSlider(
                values: values,
                max: 10,
                divisions: divisions,
                onChanged: next => setState(() => values = next))))));
        List<Offset> ticks = centers.Take(divisions + 1).ToList();
        Assert.Equal(divisions + 1, ticks.Count);

        void TapBeside(int i, double delta)
        {
            tester.TapAt(new Offset(((ticks[i].Dx + ticks[i + 1].Dx) / 2) + delta, ticks[i].Dy));
            tester.Pump();
        }

        // Taps in the lower half move the start thumb.
        for (int i = 0; i < 4; i++)
        {
            TapBeside(i, -0.05);
            Assert.Equal(i, values.Start);
            TapBeside(i, 0.05);
            Assert.Equal(i + 1, values.Start);
        }

        // Taps closer to the end thumb than to the start thumb (now at 4) move the end thumb.
        for (int i = divisions - 3; i < divisions; i++)
        {
            TapBeside(i, -0.05);
            Assert.Equal(i, values.End);
            TapBeside(i, 0.05);
            Assert.Equal(i + 1, values.End);
        }
    }

    [Fact]
    public void ArrowKeysMoveTheFocusWhenNotInEditingMode()
    {
        using var tester = new FrameworkDartTester();
        using var left = new FocusNode(debugLabel: "left neighbor");
        using var right = new FocusNode(debugLabel: "right neighbor");
        PumpRangeSlider(tester, NavigationMode.Directional, left, right);
        FocusNode start = StartFocusNodeOf(tester);
        start.RequestFocus();
        tester.PumpAndSettle();

        Press(tester, LogicalKeyboardKey.ArrowRight);
        Assert.Same(right, FocusManager.Instance.PrimaryFocus);
        Press(tester, LogicalKeyboardKey.ArrowLeft);
        Assert.Same(start, FocusManager.Instance.PrimaryFocus);
        Press(tester, LogicalKeyboardKey.ArrowLeft);
        Assert.Same(left, FocusManager.Instance.PrimaryFocus);
        Assert.Equal(new RangeValues(40, 80), ValuesOf(tester));
    }

    [Fact]
    public void EnterTogglesTheEditingModeOfDirectionalNavigation()
    {
        using var tester = new FrameworkDartTester();
        PumpRangeSlider(tester, NavigationMode.Directional);
        FocusNode start = StartFocusNodeOf(tester);
        start.RequestFocus();
        tester.PumpAndSettle();

        Press(tester, LogicalKeyboardKey.Enter);
        Press(tester, LogicalKeyboardKey.ArrowRight);
        double increased = ValuesOf(tester).Start;
        Assert.True(increased > 40);
        Press(tester, LogicalKeyboardKey.ArrowLeft);
        RangeValues values = ValuesOf(tester);
        Assert.True(values.Start < increased);
        Assert.Equal(80, values.End);

        Press(tester, LogicalKeyboardKey.Enter);
        Press(tester, LogicalKeyboardKey.ArrowRight);
        Assert.Equal(values, ValuesOf(tester));
    }

    [Fact]
    public void LosingFocusExitsTheEditingMode()
    {
        using var tester = new FrameworkDartTester();
        PumpRangeSlider(tester, NavigationMode.Directional);
        FocusNode start = StartFocusNodeOf(tester);
        start.RequestFocus();
        tester.PumpAndSettle();
        Press(tester, LogicalKeyboardKey.Enter);

        start.Unfocus();
        tester.PumpAndSettle();
        start.RequestFocus();
        tester.PumpAndSettle();
        Press(tester, LogicalKeyboardKey.ArrowRight);
        Assert.Equal(new RangeValues(40, 80), ValuesOf(tester));
    }

    [Fact]
    public void ArrowKeysChangeTheValueInTraditionalNavigation()
    {
        using var tester = new FrameworkDartTester();
        PumpRangeSlider(tester, NavigationMode.Traditional);
        StartFocusNodeOf(tester).RequestFocus();
        tester.PumpAndSettle();

        Press(tester, LogicalKeyboardKey.ArrowRight);
        Assert.True(ValuesOf(tester).Start > 40);
        Assert.Equal(80, ValuesOf(tester).End);
        Press(tester, LogicalKeyboardKey.ArrowLeft);
        Assert.Equal(40, ValuesOf(tester).Start, 6);
        Assert.Equal(80, ValuesOf(tester).End);
    }

    [Fact]
    public void RangeSliderKeepsTheDragOverlayWhenTheTouchMovesOutsideTheThumb()
    {
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTouch;
        using var tester = new FrameworkDartTester();
        PumpOverlaySlider(tester, new WidgetStatePropertyAll<Color?>(OverlayColor));
        Rect rect = tester.GetRect(Find.ByType<RangeSlider>());
        TestGesture gesture = tester.StartGesture(
            rect.TopLeft + new Offset(rect.Width * 0.3, rect.Height * 0.3),
            PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(40.0, -80.0));
        tester.PumpAndSettle();
        PaintAssert.Paints(MaterialOf<RangeSlider>(tester), PaintPattern.Paints.Circle(color: OverlayColor));

        gesture.Up();
        tester.PumpAndSettle();
        PaintAssert.DoesNotPaint(MaterialOf<RangeSlider>(tester), PaintPattern.Paints.Circle(color: OverlayColor));
        // Touch focus does not show a persistent overlay.
        Assert.True(StartFocusNodeOf(tester).HasFocus);
    }

    [Fact]
    public void RangeSliderKeyboardFocusShowsTheFocusedOverlay()
    {
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        using var tester = new FrameworkDartTester();
        PumpOverlaySlider(tester, WidgetStateProperty<Color?>.ResolveWith(
            states => states.Contains(WidgetState.Focused) ? OverlayColor : null));
        PaintAssert.DoesNotPaint(MaterialOf<RangeSlider>(tester), PaintPattern.Paints.Circle(color: OverlayColor));

        Press(tester, LogicalKeyboardKey.Tab);
        Assert.True(StartFocusNodeOf(tester).HasFocus);
        PaintAssert.Paints(MaterialOf<RangeSlider>(tester), PaintPattern.Paints.Circle(color: OverlayColor));
    }

    private static void Press(FrameworkDartTester tester, LogicalKeyboardKey key)
    {
        tester.SendKeyEvent(key);
        tester.PumpAndSettle();
    }

    private static RangeValues ValuesOf(FrameworkDartTester tester) =>
        tester.Widget<RangeSlider>(Find.ByType<RangeSlider>()).Values;

    private static FocusNode StartFocusNodeOf(FrameworkDartTester tester) =>
        ((RangeSlider.RangeSliderState)((StatefulElement)tester.Element(Find.ByType<RangeSlider>())).State)
        .StartFocusNode;

    private static void PumpOverlaySlider(FrameworkDartTester tester, WidgetStateProperty<Color?> overlayColor)
    {
        var values = new RangeValues(0.3, 0.7);
        tester.PumpWidget(App(new StatefulBuilder((_, setState) => new RangeSlider(
            values: values,
            overlayColor: overlayColor,
            onChanged: next => setState(() => values = next)))));
    }

    // Pumps a RangeSlider between two focusable neighbors, with the arrow keys bound to directional traversal.
    private static void PumpRangeSlider(
        FrameworkDartTester tester,
        NavigationMode navigationMode,
        FocusNode? left = null,
        FocusNode? right = null)
    {
        var shortcuts = new Dictionary<ShortcutActivator, Intent>
        {
            [new SingleActivator(LogicalKeyboardKey.ArrowLeft)] = new DirectionalFocusIntent(TraversalDirection.Left),
            [new SingleActivator(LogicalKeyboardKey.ArrowRight)] =
                new DirectionalFocusIntent(TraversalDirection.Right),
        };
        var values = new RangeValues(40, 80);
        tester.PumpWidget(new MaterialApp(home: new Shortcuts(
            shortcuts: shortcuts,
            child: new Material.Material(child: new StatefulBuilder((_, setState) => new MediaQuery(
                data: new MediaQueryData(NavigationMode: navigationMode),
                child: new Center(child: new Row(
                    mainAxisSize: MainAxisSize.Min,
                    children:
                    [
                        new Focus(focusNode: left, child: new SizedBox(width: 50, height: 200)),
                        new SizedBox(
                            width: 300,
                            child: new RangeSlider(
                                values: values,
                                max: 100,
                                onChanged: next => setState(() => values = next))),
                        new Focus(focusNode: right, child: new SizedBox(width: 50, height: 200)),
                    ]))))))));
    }

    // Records the painted tick centers, so that taps can be placed relative to the real tick marks.
    private static List<Offset> PumpDiscreteSlider(
        FrameworkDartTester tester,
        ValueNotifier<double> value,
        int divisions,
        TextDirection textDirection,
        bool? year2023)
    {
        var centers = new List<Offset>();
        tester.PumpWidget(App(
            new SliderTheme(
                data: new SliderThemeData(TickMarkShape: new RecordingTickMarkShape(centers)),
                child: new ValueListenableBuilder<double>(
                    valueListenable: value,
                    builder: (_, current, _) => new Slider(
#pragma warning disable CS0618 // The upstream test sets the deprecated flag.
                        year2023: year2023,
#pragma warning restore CS0618
                        max: divisions,
                        divisions: divisions,
                        value: current,
                        onChanged: next => value.Value = next))),
            textDirection));
        List<Offset> firstFrame = centers.Take(divisions + 1).ToList();
        Assert.Equal(divisions + 1, firstFrame.Count);
        return firstFrame;
    }

    private sealed class RecordingTickMarkShape(List<Offset> centers) : SliderTickMarkShape
    {
        public override Size GetPreferredSize(SliderThemeData sliderTheme, bool isEnabled) => Size.Zero;

        public override void Paint(
            PaintingContext context,
            Offset center,
            RenderBox parentBox,
            SliderThemeData sliderTheme,
            Animation<double> enableAnimation,
            Offset thumbCenter,
            bool isEnabled,
            TextDirection textDirection) => centers.Add(center);
    }

    private sealed class RecordingRangeTickMarkShape(List<Offset> centers) : RangeSliderTickMarkShape
    {
        public override Size GetPreferredSize(SliderThemeData sliderTheme, bool isEnabled = false) => Size.Zero;

        public override void Paint(
            PaintingContext context,
            Offset center,
            RenderBox parentBox,
            SliderThemeData sliderTheme,
            Animation<double> enableAnimation,
            Offset startThumbCenter,
            Offset endThumbCenter,
            TextDirection textDirection,
            bool isEnabled = false) => centers.Add(center);
    }

    private sealed class LoggingValueIndicatorShape(List<double> widths) : SliderComponentShape
    {
        public override Size GetPreferredSize(bool isEnabled, bool isDiscrete) => new(10.0, 10.0);

        public override void Paint(
            PaintingContext context,
            Offset center,
            Animation<double> activationAnimation,
            Animation<double> enableAnimation,
            bool isDiscrete,
            TextPainter labelPainter,
            RenderBox parentBox,
            SliderThemeData sliderTheme,
            TextDirection textDirection,
            double value,
            double textScaleFactor,
            Size sizeWithOverflow) => widths.Add(labelPainter.Width);
    }

    private sealed class LoggingRangeValueIndicatorShape(List<double> widths) : RangeSliderValueIndicatorShape
    {
        public override Size GetPreferredSize(
            bool isEnabled,
            bool isDiscrete,
            TextPainter labelPainter,
            double textScaleFactor) => new(10.0, 10.0);

        public override void Paint(
            PaintingContext context,
            Offset center,
            Animation<double> activationAnimation,
            Animation<double> enableAnimation,
            TextPainter labelPainter,
            RenderBox parentBox,
            SliderThemeData sliderTheme,
            bool? isDiscrete = null,
            bool? isOnTop = null,
            double? textScaleFactor = null,
            Size? sizeWithOverflow = null,
            TextDirection? textDirection = null,
            double? value = null,
            Thumb? thumb = null) => widths.Add(labelPainter.Width);
    }
}
