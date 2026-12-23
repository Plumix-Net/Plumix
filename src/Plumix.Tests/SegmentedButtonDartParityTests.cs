using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/lib/src/segmented_button.dart
// Mirrors material-ui-src/test/segmented_button_test.dart
[Collection(SchedulerTestCollection.Name)]
public sealed class SegmentedButtonDartParityTests : IDisposable
{
    private static readonly Finder Button = Find.ByType<SegmentedButton<int>>();
    private static readonly IReadOnlySet<WidgetState> NoStates = new HashSet<WidgetState>();
    private static readonly IReadOnlySet<WidgetState> DisabledState =
        new HashSet<WidgetState> { WidgetState.Disabled };

    private static readonly IReadOnlySet<WidgetState> SelectedState =
        new HashSet<WidgetState> { WidgetState.Selected };

    private readonly FrameworkDartTester _tester;

    public SegmentedButtonDartParityTests()
    {
        FocusManager.Instance.ResetForTests();
        // flutter_test: defaultTargetPlatform == android.
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.Android;
        _tester = new FrameworkDartTester(fakeGestureTimers: true, semanticsEnabled: true);
    }

    public void Dispose()
    {
        _tester.Dispose();
        PlatformDefaults.DebugTargetPlatformOverride = null;
        FocusManager.Instance.ResetForTests();
    }

    private void PumpButton(Widget button, ThemeData? theme = null) => _tester.PumpWidget(new MaterialApp(
        theme: theme ?? new ThemeData(fontFamily: TestFonts.Ahem),
        home: new Scaffold(body: new Center(child: button))));

    private static ButtonSegment<int> Segment(
        int value,
        string? label = null,
        IconData? icon = null,
        string? tooltip = null,
        bool enabled = true) =>
        new(value,
            icon: icon is null ? null : new Icon(icon),
            label: label is null ? null : new Text(label),
            tooltip: tooltip,
            enabled: enabled);

    private static SegmentedButton<int> Segmented(
        ButtonSegment<int>[] segments,
        int[] selected,
        bool enabled = true,
        ButtonStyle? style = null,
        bool multi = false,
        bool allowEmpty = false,
        bool showSelectedIcon = true,
        Widget? selectedIcon = null,
        EdgeInsets? expandedInsets = null,
        Axis direction = Axis.Horizontal,
        Action<IReadOnlySet<int>>? onChanged = null) =>
        new(
            segments: segments,
            selected: selected.ToHashSet(),
            onSelectionChanged: enabled ? onChanged ?? (_ => { }) : null,
            style: style,
            multiSelectionEnabled: multi,
            emptySelectionAllowed: allowEmpty,
            showSelectedIcon: showSelectedIcon,
            selectedIcon: selectedIcon,
            expandedInsets: expandedInsets,
            direction: direction);

    private RenderObject Overlay() => _tester.AllRenderObjects.First(o => o is RenderInkFeatures);

    private TestGesture Hover(Offset location)
    {
        TestGesture gesture = _tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location);
        _tester.PumpAndSettle();
        return gesture;
    }

    private bool HasIconNextTo(string text, IconData icon) => _tester.Any(Find.Descendant(
        of: Find.Ancestor(of: Find.Text(text), matching: Find.ByType<Row>()),
        matching: Find.ByIcon(icon)));

    [Fact]
    public void DoesNotCrashWhenCompositing()
    {
        // Regression test for https://github.com/flutter/flutter/issues/135747
        PumpButton(new SegmentedButton<int>(
            segments:
            [
                new ButtonSegment<int>(
                    0,
                    label: new Opacity(opacity: 0.5, child: new Text("option")),
                    icon: new Opacity(opacity: 0.5, child: new Icon(Icons.Add))),
            ],
            selected: new HashSet<int> { 0 }));
        Assert.Null(_tester.TakeException());
        Assert.True(_tester.Any(Button));
    }

    [Fact]
    public void ReleasesStateControllersForDeletedSegments()
    {
        ButtonSegment<int> two = Segment(2, "2");
        PumpButton(Segmented([Segment(1, "1"), two], [2], enabled: false));
        PumpButton(Segmented([two, Segment(3, "3")], [2], enabled: false));
        Assert.Equal(
            [2, 3],
            _tester.State<SegmentedButtonState<int>>().StatesControllers.Keys.Select(segment => segment.Value));
    }

    [Fact]
    public void IsBuiltWithATransparencyMaterial()
    {
        PumpButton(Segmented([Segment(1, "1"), Segment(2, "2"), Segment(3, "3", enabled: false)], [2]));
        var material = _tester.Widget<global::Plumix.Material.Material>(Find.Descendant(
            of: Button,
            matching: Find.ByType<global::Plumix.Material.Material>()).First);
        Assert.Equal(MaterialType.Transparency, material.Type);
        Assert.Equal(0.0, material.Elevation);
    }

    [Theory]
    [InlineData(false, false, new[] { 2 }, "3", new[] { 3 })]
    [InlineData(false, false, new[] { 2 }, "2", null)] // the only selected segment stays selected
    [InlineData(true, false, new[] { 1 }, "2", new[] { 1, 2 })]
    [InlineData(true, false, new[] { 1, 2 }, "2", new[] { 1 })]
    [InlineData(true, false, new[] { 1 }, "1", null)]
    [InlineData(false, true, new[] { 1 }, "1", new int[0])]
    [InlineData(false, true, new int[0], "3", new[] { 3 })]
    [InlineData(false, true, new[] { 3 }, "2", new[] { 2 })]
    [InlineData(true, true, new[] { 1 }, "1", new int[0])]
    public void ReportsTheUpdatedSelection(bool multi, bool allowEmpty, int[] selected, string tap, int[]? expected)
    {
        IReadOnlySet<int>? reported = null;
        PumpButton(Segmented(
            [Segment(1, "1"), Segment(2, "2"), Segment(3, "3")],
            selected,
            multi: multi,
            allowEmpty: allowEmpty,
            onChanged: value => reported = value));
        _tester.Tap(Find.Text(tap));
        Assert.Equal(expected?.ToHashSet(), reported?.ToHashSet());
    }

    [Fact]
    public void AFocusedSegmentKeepsFocusWhenItsSelectionChanges()
    {
        ButtonSegment<int>[] segments = [Segment(1, "1"), Segment(2, "2")];
        PumpButton(Segmented(segments, [1], multi: true));
        PumpButton(Segmented(segments, [1, 2], multi: true));
        _tester.PumpAndSettle();
        FocusNode Node() => Focus.Of(_tester.Element(Find.Text("2")));

        Node().RequestFocus();
        _tester.PumpAndSettle();
        Assert.True(Node().HasFocus);

        PumpButton(Segmented(segments, [1], multi: true));
        _tester.PumpAndSettle();
        Assert.True(Node().HasFocus);
    }

    [Fact]
    public void ShowsACheckForTheSelectedSegment()
    {
        for (int selected = 1; selected <= 3; selected++)
        {
            PumpButton(Segmented([Segment(1, "1"), Segment(2, "2"), Segment(3, "3")], [selected]));
            Assert.True(HasIconNextTo($"{selected}", Icons.Check));
            Finds.OneWidget(Find.ByIcon(Icons.Check));
        }
    }

    [Fact]
    public void TheCheckReplacesTheIconOfALabelledSegment()
    {
        IconData[] icons = [Icons.Add, Icons.Remove, Icons.Alarm];
        for (int selected = 1; selected <= 3; selected++)
        {
            PumpButton(Segmented(
                [.. icons.Select((icon, index) => Segment(index + 1, $"{index + 1}", icon))],
                [selected]));
            for (int i = 1; i <= 3; i++)
            {
                Assert.Equal(i == selected, HasIconNextTo($"{i}", Icons.Check));
                Assert.Equal(i != selected, _tester.Any(Find.ByIcon(icons[i - 1])));
            }
        }
    }

    [Fact]
    public void TheCheckIsShownNextToAnIconWithoutLabel()
    {
        IconData[] icons = [Icons.Add, Icons.Remove, Icons.Alarm];
        for (int selected = 1; selected <= 3; selected++)
        {
            PumpButton(Segmented([.. icons.Select((icon, index) => Segment(index + 1, icon: icon))], [selected]));
            for (int i = 1; i <= 3; i++)
            {
                Assert.Equal(i == selected, _tester.Any(Find.Descendant(
                    of: Find.Ancestor(of: Find.ByIcon(icons[i - 1]), matching: Find.ByType<Row>()),
                    matching: Find.ByIcon(Icons.Check))));
            }
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void HasCorrectSemantics(bool multi)
    {
        PumpButton(Segmented(
            [Segment(1, "1"), Segment(2, "2"), Segment(3, "3", enabled: false)],
            multi ? [1, 3] : [2],
            multi: multi));
        SemanticsFlags common = SemanticsFlags.IsButton | SemanticsFlags.HasEnabledState
            | SemanticsFlags.HasSelectedState;
        if (!multi)
        {
            common |= SemanticsFlags.IsInMutuallyExclusiveGroup;
        }

        for (int i = 1; i <= 3; i++)
        {
            SemanticsData data = _tester.GetSemantics(Find.Text($"{i}")).GetSemanticsData();
            bool selected = multi ? i != 2 : i == 2;
            SemanticsFlags expected = common;
            if (selected)
            {
                expected |= SemanticsFlags.IsSelected;
            }

            if (i != 3)
            {
                expected |= SemanticsFlags.IsEnabled | SemanticsFlags.IsFocusable;
            }

            Assert.Equal($"{i}", data.Label);
            // This ensures `checked` is not announced next to `selected`.
            Assert.Equal(expected, data.Flags);
            Assert.Equal(
                i != 3 ? SemanticsActions.Tap | SemanticsActions.Focus : SemanticsActions.None,
                data.Actions);
        }
    }

    [Fact]
    public void DefaultOverlayAndForegroundResolveThePressedState()
    {
        var theme = new ThemeData(fontFamily: TestFonts.Ahem);
        PumpButton(Segmented([Segment(1, "1"), Segment(2, "2")], [1]), theme);
        Color onSurface = theme.ColorScheme.OnSurface;
        Color? TextColor() => _tester.Widget<global::Plumix.Material.Material>(Find.Descendant(
            of: Find.ByType<TextButton>().Last,
            matching: Find.ByType<global::Plumix.Material.Material>())).TextStyle?.Color;

        // Hovered.
        Offset center = _tester.GetCenter(Find.Text("2"));
        TestGesture gesture = Hover(center);
        PaintAssert.Paints(Overlay(), PaintPattern.Paints.Rect(color: onSurface.WithOpacity(0.08)));
        Assert.Equal(onSurface, TextColor());

        // Highlighted (pressed).
        gesture.Down(center);
        _tester.PumpAndSettle();
        PaintAssert.Paints(Overlay(), PaintPattern.Paints.Rect().Rect(color: onSurface.WithOpacity(0.1)));
        Assert.Equal(onSurface, TextColor());
        gesture.Up();
    }

    [Fact]
    public void TooltipsAreOptional()
    {
        PumpButton(Segmented([Segment(1, "1"), Segment(2, "2")], [2]));
        Finds.Nothing(Find.ByType<Tooltip>());

        PumpButton(Segmented(
            [Segment(1, "1"), Segment(2, "2", tooltip: "t2"), Segment(3, "3", tooltip: "t3", enabled: false)],
            [2]));
        Finds.NWidgets(Find.ByType<Tooltip>(), 2);
        Finds.OneWidget(Find.ByWidgetPredicate(widget => widget is Tooltip { Message: "t2" }));
        Finds.OneWidget(Find.ByWidgetPredicate(widget => widget is Tooltip { Message: "t3" }));
    }

    [Fact]
    public void StyleFromIsAppliedToTheSegmentsAndTheGroup()
    {
        var foreground = new Color(0xFFFFFFF0);
        var background = new Color(0xFFFFFFF1);
        var selectedBackground = new Color(0xFFFFFFF2);
        var selectedForeground = new Color(0xFFFFFFF3);
        var disabledBackground = new Color(0xFFFFFFF4);
        var disabledForeground = new Color(0xFFFFFFF5);
        ButtonStyle style = SegmentedButton<int>.StyleFrom(
            foregroundColor: foreground,
            backgroundColor: background,
            selectedForegroundColor: selectedForeground,
            selectedBackgroundColor: selectedBackground,
            disabledForegroundColor: disabledForeground,
            disabledBackgroundColor: disabledBackground,
            shadowColor: new Color(0xFFFFFFF6),
            surfaceTintColor: new Color(0xFFFFFFF7),
            elevation: 1.0,
            textStyle: new TextStyle(Color: new Color(0xFFFFFFF8)),
            padding: EdgeInsets.All(2.0),
            side: new BorderSide(new Color(0xFFFFFFF9)),
            shape: new RoundedRectangleBorder(borderRadius: BorderRadius.All(new Radius(3.0, 3.0))),
            enabledMouseCursor: SystemMouseCursors.Text,
            disabledMouseCursor: SystemMouseCursors.Grab,
            visualDensity: VisualDensity.Compact,
            tapTargetSize: MaterialTapTargetSize.ShrinkWrap,
            animationDuration: TimeSpan.FromMilliseconds(100),
            enableFeedback: true,
            alignment: Alignment.Center,
            splashFactory: NoSplash.SplashFactory);
        PumpButton(Segmented(
            [Segment(1, "1"), Segment(2, "2"), Segment(3, "3", enabled: false)],
            [2],
            style: style,
            selectedIcon: new Icon(Icons.Alarm)));

        ButtonStyle StyleAt(int index) => _tester.Widget<TextButton>(Find.ByType<TextButton>().At(index)).Style!;
        ButtonStyle first = StyleAt(0);
        Assert.Equal(foreground, first.ForegroundColor!.Resolve(NoStates));
        Assert.Equal(background, first.BackgroundColor!.Resolve(NoStates));
        Assert.Same(style.OverlayColor, first.OverlayColor);
        Assert.Same(style.SurfaceTintColor, first.SurfaceTintColor);
        Assert.Same(style.Elevation, first.Elevation);
        Assert.Same(style.TextStyle, first.TextStyle);
        Assert.Same(style.Padding, first.Padding);
        Assert.Equal(SystemMouseCursors.Text, first.MouseCursor!.Resolve(NoStates));
        Assert.Equal(style.VisualDensity, first.VisualDensity);
        Assert.Equal(style.TapTargetSize, first.TapTargetSize);
        Assert.Equal(style.AnimationDuration, first.AnimationDuration);
        Assert.Equal(style.EnableFeedback, first.EnableFeedback);
        Assert.Equal(style.Alignment, first.Alignment);
        Assert.Same(style.SplashFactory, first.SplashFactory);
        Assert.Equal(selectedForeground, StyleAt(1).ForegroundColor!.Resolve(SelectedState));
        Assert.Equal(selectedBackground, StyleAt(1).BackgroundColor!.Resolve(SelectedState));
        Assert.Equal(disabledForeground, StyleAt(2).ForegroundColor!.Resolve(DisabledState));
        Assert.Equal(disabledBackground, StyleAt(2).BackgroundColor!.Resolve(DisabledState));
        Assert.Equal(SystemMouseCursors.Grab, StyleAt(2).MouseCursor!.Resolve(DisabledState));

        var material = _tester.Widget<global::Plumix.Material.Material>(Find.Descendant(
            of: Button,
            matching: Find.ByType<global::Plumix.Material.Material>()).First);
        Assert.Equal(1.0, material.Elevation);
        Assert.Equal(new Color(0xFFFFFFF6), material.ShadowColor);
        Assert.Equal(new Color(0xFFFFFFF7), material.SurfaceTintColor);
        PaintAssert.Paints(Button, PaintPattern.Paints.Line(color: new Color(0xFFFFFFF9)));

        // The foreground color is applied to the overlay color.
        Hover(_tester.GetCenter(Find.Text("1")));
        PaintAssert.Paints(Overlay(), PaintPattern.Paints.Rect(color: foreground.WithOpacity(0.08)));
    }

    [Fact]
    public void ADisabledButtonKeepsItsStatesWhenRebuilt()
    {
        ButtonSegment<int>[] segments = [Segment(0, "foo")];
        for (int i = 0; i < 2; i++)
        {
            PumpButton(Segmented(segments, [0], enabled: false));
            Assert.Equal(
                new HashSet<WidgetState> { WidgetState.Selected, WidgetState.Disabled },
                _tester.State<SegmentedButtonState<int>>().StatesControllers.Values.First().Value.ToHashSet());
        }
    }

    [Fact]
    public void HitTargetIs48AndThePaintedButtonIs40High()
    {
        PumpButton(Segmented(
            [
                Segment(0, "Day", Icons.Add),
                Segment(1, "Week", Icons.Remove),
                Segment(2, "Month", Icons.Alarm),
                Segment(3, "Year", Icons.Check),
            ],
            [0]));
        Size size = _tester.GetSize(Button);
        Assert.Equal(48.0, size.Height);
        PaintAssert.Paints(Button, PaintPattern.Paints.RRect(
            style: PaintingStyle.Stroke,
            strokeWidth: 1.0,
            // Border height is bottom(43.5) - top(4.5) + stroke width(1) = 40.
            rrect: RRect.FromLTRBR(0.5, 4.5, size.Width - 0.5, 43.5, new Radius(19.5, 19.5))));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ExpandsOnlyWithExpandedInsets(bool expanded)
    {
        PumpButton(Segmented(
            [Segment(1, "Segment 1"), Segment(2, "Segment 2")],
            [1],
            enabled: false,
            expandedInsets: expanded ? EdgeInsets.Zero : null));
        double width = _tester.GetSize(Button).Width;
        Assert.Equal(expanded, width == 800.0);
        Assert.True(width <= 800.0);
    }

    [Theory]
    [InlineData(0xFFFF0000)]
    [InlineData(0x00000000)]
    public void StyleFromOverlayColorOverridesTheDefault(uint value)
    {
        var overlay = new Color(value);
        Color Expected(double opacity) => value == 0 ? overlay : overlay.WithOpacity(opacity);
        PumpButton(Segmented(
            [Segment(0, "Option 1"), Segment(1, "Option 2")],
            [1],
            style: IconButton.StyleFrom(overlayColor: overlay)));

        Offset unselected = _tester.GetCenter(Find.Text("Option 1"));
        Offset selected = _tester.GetCenter(Find.Text("Option 2"));
        TestGesture gesture = Hover(unselected);
        PaintAssert.Paints(Overlay(), PaintPattern.Paints.Rect(color: Expected(0.08)));
        gesture.MoveTo(selected);
        _tester.PumpAndSettle();
        PaintAssert.Paints(Overlay(), PaintPattern.Paints.Rect(color: Expected(0.08)));

        foreach (Offset center in (Offset[])[unselected, selected])
        {
            gesture.Down(center);
            _tester.PumpAndSettle();
            PaintAssert.Paints(
                Overlay(),
                PaintPattern.Paints.Rect(color: Expected(0.08)).Rect(color: Expected(0.1)));
            gesture.Up();
            _tester.PumpAndSettle();
            gesture.MoveTo(new Offset(0.0, 50.0));
            _tester.PumpAndSettle();
        }

        for (int i = 0; i < 2; i++)
        {
            _tester.SendKeyEvent(LogicalKeyboardKey.Tab);
            _tester.PumpAndSettle();
            PaintAssert.Paints(Overlay(), PaintPattern.Paints.Rect(color: Expected(0.1)));
        }
    }

    // Regression tests for https://github.com/flutter/flutter/issues/144990.
    [Fact]
    public void ClipsTheBorderPathWhenDrawingSegments()
    {
        PumpButton(Segmented([Segment(0, "Option 1"), Segment(1, "Option 2")], [0]));
        PaintAssert.Paints(Button, PaintPattern.Paints
            .Save()
            .ClipPath() // Clip the border.
            .Path(color: _tester.State<SegmentedButtonState<int>>() is { } state
                ? Theme.Of(state.Context).ColorScheme.SecondaryContainer
                : null) // Draw segment 0.
            .Save()
            .ClipPath() // Clip the border.
            .Path(color: new Color(0x00000000))); // Draw segment 1.
    }

    [Fact]
    public void DividersMatchTheBorderRectSize()
    {
        PumpButton(Segmented([Segment(0, "Option 1"), Segment(1, "Option 2")], [0]));
        double middle = _tester.GetSize(Button).Width / 2.0;
        PaintAssert.Paints(Button, PaintPattern.Paints.Line(
            p1: new Offset(middle, 4.0),
            p2: new Offset(middle, 44.0)));
    }

    [Fact]
    public void VerticalSegmentsAreStacked()
    {
        PumpButton(Segmented(
            [.. Enumerable.Range(0, 4).Select(i => Segment(i, $"Option {i}"))],
            [-1], // Prevent any segment from being selected.
            direction: Axis.Vertical));
        Rect? previous = null;
        for (int i = 0; i < 4; i++)
        {
            Rect current = _tester.GetRect(Find.ByType<TextButton>().At(i));
            if (previous is { } rect)
            {
                Assert.Equal(rect.Left, current.Left);
                Assert.Equal(rect.Right, current.Right);
                Assert.Equal(rect.Top + rect.Height, current.Top);
            }

            previous = current;
        }
    }

    // Regression test for https://github.com/flutter/flutter/issues/154798.
    [Fact]
    public void StyleFromCanCustomizeTheIcon()
    {
        var iconColor = new Color(0xFFF000FF);
        var disabledIconColor = new Color(0xFFFFF000);
        void Pump(bool enabled) => PumpButton(Segmented(
            [Segment(0, "Add", Icons.Add), Segment(1, "Subtract", Icons.Remove)],
            [0],
            enabled: enabled,
            showSelectedIcon: false,
            style: SegmentedButton<int>.StyleFrom(
                iconColor: iconColor,
                iconSize: 32.0,
                disabledIconColor: disabledIconColor)));
        Color? IconColor() => _tester.Widget<RichText>(Find.Descendant(
            of: Find.ByIcon(Icons.Add),
            matching: Find.ByType<RichText>())).Text.Style!.Color;

        Pump(enabled: true);
        Assert.Equal(new Size(32.0, 32.0), _tester.GetSize(Find.ByIcon(Icons.Add)));
        Assert.Equal(iconColor, IconColor());

        Pump(enabled: false);
        _tester.PumpAndSettle();
        Assert.Equal(disabledIconColor, IconColor());
    }

    private static readonly Color Hovered = new(0xFF0000FF);
    private static readonly Color Focused = new(0xFF00FF00);
    private static readonly Color HoveredSelected = new(0xFF32CD32);
    private static readonly Color FocusedSelected = new(0xFF0000CD);
    private static readonly Color Enabled = new(0xFFFF0000);
    private static readonly Color Disabled = new(0xFF999999);

    private static ButtonStyle SideStyle(params (WidgetStatesConstraint States, Color Color)[] sides) => new(
        Side: WidgetStateProperty<BorderSide?>.FromMap(
            [.. sides.Select(side => new KeyValuePair<WidgetStatesConstraint, BorderSide?>(
                side.States,
                new BorderSide(side.Color)))]));

    private void ExpectBorder(Color color) => PaintAssert.Paints(Button, PaintPattern.Paints.RRect(color: color));

    [Fact]
    public void BorderSidesRespectStates()
    {
        void Pump(ButtonStyle style, int[] selected, bool enabled = true)
        {
            PumpButton(Segmented(
                [Segment(0, "Add", Icons.Add), Segment(1, "Subtract", Icons.Remove)],
                selected,
                enabled: enabled,
                style: style,
                showSelectedIcon: false,
                allowEmpty: true));
            _tester.PumpAndSettle();
        }

        void ExpectHoverAndFocus(Color hovered, Color focused)
        {
            TestGesture gesture = Hover(_tester.GetCenter(Find.Text("Add")));
            ExpectBorder(hovered);
            gesture.RemovePointer();
            _tester.PumpAndSettle();
            _tester.SendKeyEvent(LogicalKeyboardKey.Tab);
            _tester.PumpAndSettle();
            ExpectBorder(focused);
        }

        Pump(
            SideStyle(
                (WidgetState.Hovered, Hovered),
                (WidgetState.Focused, Focused),
                (WidgetStatesConstraint.Any, Enabled)),
            []);
        ExpectBorder(Enabled);
        ExpectHoverAndFocus(Hovered, Focused);

        WidgetStatesConstraint selectedState = WidgetState.Selected;
        Pump(
            SideStyle(
                (selectedState & WidgetState.Hovered, HoveredSelected),
                (selectedState & WidgetState.Focused, FocusedSelected),
                (WidgetState.Hovered, Hovered),
                (WidgetState.Focused, Focused),
                (WidgetStatesConstraint.Any, Enabled)),
            [1]);
        ExpectHoverAndFocus(HoveredSelected, FocusedSelected);

        Pump(SideStyle((WidgetState.Disabled, Disabled), (WidgetStatesConstraint.Any, Enabled)), [], enabled: false);
        ExpectBorder(Disabled);

        Pump(SideStyle((WidgetState.Selected, Hovered), (WidgetStatesConstraint.Any, Enabled)), [1]);
        ExpectBorder(Hovered);
    }

    [Fact]
    public void BorderSidesRespectADisabledSegment()
    {
        PumpButton(Segmented(
            [Segment(0, "0"), Segment(1, "1", enabled: false)],
            [0],
            style: SideStyle((WidgetState.Disabled, Disabled), (WidgetStatesConstraint.Any, Enabled))));
        PaintAssert.Paints(
            Button,
            PaintPattern.Paints.RRect(color: Enabled).RRect(color: Disabled));
    }

    [DebugOnlyTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void MouseCursorOnHover(bool custom)
    {
        PumpButton(Segmented(
            [Segment(0, "0"), Segment(1, "1")],
            [0],
            style: custom
                ? new ButtonStyle(MouseCursor: WidgetStateProperty<MouseCursor?>.All(SystemMouseCursors.Grab))
                : null));
        TestGesture gesture = Hover(_tester.GetCenter(Find.Text("0")));
        Assert.Equal(
            custom ? SystemMouseCursors.Grab : SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
    }

    [Fact]
    public void DoesNotCrashAtZeroArea()
    {
        PumpButton(SizedBox.Shrink(child: Segmented([Segment(0, "X")], [0], enabled: false)));
        Assert.Equal(default, _tester.GetSize(Button));
        Assert.Null(_tester.TakeException());
    }

    [Fact]
    public void AVerticalButtonFillsATightWidth()
    {
        PumpButton(new SizedBox(
            width: double.PositiveInfinity,
            child: Segmented(
                [Segment(0, "All"), Segment(1, "Top free"), Segment(2, "Top paid")],
                [0],
                enabled: false,
                direction: Axis.Vertical)));
        Assert.Equal(800.0, _tester.GetSize(Button).Width);
        for (int i = 0; i < 3; i++)
        {
            Assert.Equal(800.0, _tester.GetSize(Find.ByType<TextButton>().At(i)).Width);
        }
    }

    // Not in upstream: a changed layout input reaches the render object (Flutter's updateRenderObject skips it).
    [Fact]
    public void ExpandedInsetsCanChangeAtRuntime()
    {
        ButtonSegment<int>[] segments = [Segment(1, "1"), Segment(2, "2")];
        PumpButton(Segmented(segments, [1]));
        Assert.True(_tester.GetSize(Button).Width < 800.0);
        PumpButton(Segmented(segments, [1], expandedInsets: EdgeInsets.Zero));
        Assert.Equal(800.0, _tester.GetSize(Button).Width);
    }
}
