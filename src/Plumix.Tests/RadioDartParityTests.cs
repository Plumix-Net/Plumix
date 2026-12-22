using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/radio_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class RadioDartParityTests : IDisposable
{
    // The core RawRadio (Plumix/Widgets/RawRadio.cs) calls the BuildToggleableChild overload that adds Semantics of its
    // own, instead of the port of buildToggleableWithChild: a disabled radio has no enabled state and the focusable flag
    // is on another node. Radio itself adds no semantics, as in Flutter.
    private const string RawRadioSemantics = "Needs RawRadio to use the port of buildToggleableWithChild (core).";

    private static readonly Color Orange = new(0xFFFF9800);
    private static readonly Color Clear = new(0x00000000);
    private static readonly Finder TheRadio = Find.ByType<Radio<int>>();

    public void Dispose() => FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.Automatic;

    private static FrameworkDartTester TraditionalTester()
    {
        var tester = new FrameworkDartTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        return tester;
    }

    private static Widget App(Widget radio, ThemeData? theme = null) => new MaterialApp(
        theme: theme ?? new ThemeData(),
        home: new Material.Material(child: new Center(child: radio)));

    private static Widget Bare(Widget radio, ThemeData? theme = null) => new Theme(
        data: theme ?? new ThemeData(),
        child: new Material.Material(child: new Center(child: radio)));

    private static void ExpectCircles(FrameworkDartTester tester, params Color[] colors)
    {
        PaintPattern pattern = PaintPattern.Paints;
        foreach (Color color in colors)
        {
            pattern = pattern.Circle(color: color);
        }

        PaintAssert.Paints(TheRadio, pattern);
        Assert.Equal(
            colors.Length,
            tester.RecordPaint(TheRadio).Count(call => call.Method == "drawCircle"));
    }

    private static TestGesture Hover(FrameworkDartTester tester)
    {
        TestGesture gesture = tester.CreateGesture(PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(TheRadio));
        tester.PumpAndSettle();
        return gesture;
    }

    [Fact]
    public void ControlTest()
    {
        using var tester = new FrameworkDartTester();
        var log = new List<int>();

        void Expect(Radio<int> radio, params int[] expected)
        {
            log.Clear();
            tester.PumpWidget(Bare(radio));
            tester.Tap(TheRadio);
            Assert.Equal(expected, log);
        }

        Expect(new Radio<int>(value: 1, groupValue: 2, onChanged: log.Add), 1);
        Expect(new Radio<int>(value: 1, groupValue: 1, onChanged: log.Add, activeColor: Orange));
        Expect(new Radio<int>(value: 1, groupValue: 2));
        Expect(new Radio<int>(value: 1, groupValue: 2, enabled: false, onChanged: log.Add));
    }

    [Fact]
    public void CanBeToggledWhenToggleableIsSet()
    {
        using var tester = new FrameworkDartTester();
        var log = new List<int?>();

        void Expect(int? groupValue, int? expected)
        {
            log.Clear();
            tester.PumpWidget(Bare(new Radio<int?>(
                value: 1,
                groupValue: groupValue,
                onChanged: log.Add,
                toggleable: true)));
            tester.Tap(Find.ByType<Radio<int?>>());
            Assert.Equal([expected], log);
        }

        Expect(groupValue: 2, expected: 1);
        Expect(groupValue: 1, expected: null);
        Expect(groupValue: null, expected: 1);
    }

    [Theory]
    [InlineData(MaterialTapTargetSize.Padded, 48.0)]
    [InlineData(MaterialTapTargetSize.ShrinkWrap, 40.0)]
    public void SizeIsConfigurableByTheTapTargetSize(MaterialTapTargetSize tapTargetSize, double expected)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Bare(
            new Radio<int>(groupValue: 1, value: 1, onChanged: _ => { }),
            new ThemeData(materialTapTargetSize: tapTargetSize)));
        Assert.Equal(new Size(expected, expected), tester.GetSize(TheRadio));
    }

    [Theory(Skip = RawRadioSemantics)]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void SelectedSemantics(TargetPlatform platform)
    {
        using var scope = new PlatformScope(platform);
        using var tester = new FrameworkDartTester();
        SemanticsHandle semantics = tester.EnsureSemantics();
        tester.PumpWidget(Bare(new Radio<int>(value: 1, groupValue: 1, onChanged: _ => { })));
        SemanticsNode node = tester.GetSemantics(TheRadio);
        SemanticsFlags expected = SemanticsFlags.IsInMutuallyExclusiveGroup | SemanticsFlags.HasCheckedState
                                  | SemanticsFlags.HasEnabledState | SemanticsFlags.IsEnabled
                                  | SemanticsFlags.IsFocusable | SemanticsFlags.IsChecked;
        if (platform is TargetPlatform.IOS or TargetPlatform.MacOS)
        {
            expected |= SemanticsFlags.HasSelectedState | SemanticsFlags.IsSelected;
        }

        Assert.Equal(expected, node.Flags);
        Assert.Equal(
            platform == TargetPlatform.IOS
                ? SemanticsActions.Tap
                : SemanticsActions.Tap | SemanticsActions.Focus,
            node.Actions);
        semantics.Dispose();
    }

    [Theory(Skip = RawRadioSemantics)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    [InlineData(false, false)]
    [InlineData(false, true)]
    public void SemanticsOfTheRadio(bool enabled, bool selected)
    {
        using var tester = new FrameworkDartTester();
        SemanticsHandle semantics = tester.EnsureSemantics();
        tester.PumpWidget(Bare(new Radio<int>(
            value: 1,
            groupValue: selected ? 1 : 2,
            onChanged: enabled ? _ => { } : null)));
        SemanticsNode node = tester.GetSemantics(TheRadio);
        SemanticsFlags expected = SemanticsFlags.IsInMutuallyExclusiveGroup | SemanticsFlags.HasCheckedState
                                                                            | SemanticsFlags.HasEnabledState;
        if (enabled)
        {
            expected |= SemanticsFlags.IsEnabled | SemanticsFlags.IsFocusable;
        }

        if (selected)
        {
            expected |= SemanticsFlags.IsChecked;
        }

        Assert.Equal(expected, node.Flags);
        Assert.Equal(
            enabled ? SemanticsActions.Tap | SemanticsActions.Focus : SemanticsActions.None,
            node.Actions);
        semantics.Dispose();
    }

    [Fact]
    public void SplashRadius()
    {
        using FrameworkDartTester tester = TraditionalTester();
        tester.PumpWidget(App(new Radio<int>(
            value: 0,
            onChanged: _ => { },
            focusColor: Orange,
            autofocus: true,
            groupValue: 0,
            splashRadius: 30.0)));
        tester.PumpAndSettle();
        PaintAssert.Paints(TheRadio, PaintPattern.Paints.Circle(color: Orange, radius: 30.0));
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    public void FocusAndHoverColors(bool useMaterial3, bool focus)
    {
        var focusNode = new FocusNode(debugLabel: "Radio");
        using (FrameworkDartTester tester = TraditionalTester())
        {
            var theme = new ThemeData(useMaterial3: useMaterial3);

            void Pump(int groupValue, bool enabled = true)
            {
                tester.PumpWidget(App(
                    new Radio<int>(
                        value: 0,
                        onChanged: enabled ? _ => { } : null,
                        focusColor: focus ? Orange : null,
                        hoverColor: focus ? null : Orange,
                        autofocus: focus,
                        focusNode: focusNode,
                        groupValue: groupValue),
                    theme));
                tester.PumpAndSettle();
            }

            Color selected = useMaterial3 ? theme.ColorScheme.Primary : theme.ColorScheme.Secondary;
            Pump(groupValue: 0);
            if (focus)
            {
                Assert.True(focusNode.HasPrimaryFocus);
            }
            else
            {
                ExpectCircles(tester, Clear, selected, selected);
                _ = Hover(tester);
            }

            ExpectCircles(tester, Orange, Clear, selected, selected);

            Pump(groupValue: 1);
            ExpectCircles(
                tester,
                Orange,
                Clear,
                useMaterial3 ? theme.ColorScheme.OnSurface : theme.UnselectedWidgetColor);

            Pump(groupValue: 0, enabled: false);
            Assert.False(focusNode.HasPrimaryFocus);
            Color disabled = useMaterial3 ? theme.ColorScheme.OnSurface.WithOpacity(0.38) : theme.DisabledColor;
            ExpectCircles(tester, Clear, disabled, disabled);
        }

        focusNode.Dispose();
    }

    [Fact]
    public void CanBeControlledByKeyboardShortcuts()
    {
        var focusNode2 = new FocusNode(debugLabel: "radio2");
        using (FrameworkDartTester tester = TraditionalTester())
        {
            int groupValue = 1;
            tester.PumpWidget(App(new StatefulBuilder((_, setState) =>
            {
                Radio<int> Item(int value) => new(
                    value: value,
                    onChanged: newValue => setState(() => groupValue = newValue),
                    groupValue: groupValue,
                    autofocus: value == 0,
                    focusNode: value == 2 ? focusNode2 : null);
                return new Row(children: [Item(0), Item(1), Item(2)]);
            })));
            tester.PumpAndSettle();
            tester.SendKeyEvent(LogicalKeyboardKey.Enter);
            tester.PumpAndSettle();
            Assert.Equal(0, groupValue);
            focusNode2.RequestFocus();
            tester.PumpAndSettle();
            tester.SendKeyEvent(LogicalKeyboardKey.Space);
            tester.PumpAndSettle();
            Assert.Equal(2, groupValue);
        }

        focusNode2.Dispose();
    }

    [Fact]
    public void ChangesMouseCursorWhenHovered()
    {
        using var tester = new FrameworkDartTester();
        TestGesture? gesture = null;

        void Expect(Radio<int> radio, MouseCursor expected)
        {
            tester.PumpWidget(App(new MouseRegion(cursor: SystemMouseCursors.Forbidden, child: radio)));
            if (gesture is null)
            {
                gesture = tester.CreateGesture(PointerDeviceKind.Mouse);
                gesture.AddPointer(tester.GetCenter(TheRadio));
            }

            tester.Pump();
            Assert.Equal(
                expected,
                RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
        }

        Expect(
            new Radio<int>(mouseCursor: SystemMouseCursors.Text, value: 1, onChanged: _ => { }, groupValue: 2),
            SystemMouseCursors.Text);
        Expect(new Radio<int>(value: 1, onChanged: _ => { }, groupValue: 2), SystemMouseCursors.Basic);
        Expect(new Radio<int>(value: 1, groupValue: 2), SystemMouseCursors.Basic);
    }

    private static Color ByState(IReadOnlySet<WidgetState> states) => new(
        (states.Contains(WidgetState.Disabled), states.Contains(WidgetState.Selected)) switch
        {
            (false, true) => 0xFF000001,
            (true, true) => 0xFF000002,
            (false, false) => 0xFF000003,
            _ => 0xFF000004,
        });

    [Theory]
    [InlineData(true, true, 0xFF000001)]
    [InlineData(false, true, 0xFF000002)]
    [InlineData(true, false, 0xFF000003)]
    [InlineData(false, false, 0xFF000004)]
    public void ColorsAndSideResolveInEnabledAndDisabledStates(bool enabled, bool selected, uint value)
    {
        using var tester = new FrameworkDartTester();
        var color = new Color(value);
        double width = value & 0xF;

        Widget Group(Radio<int> radio) => App(new RadioGroup<int>(
            groupValue: selected ? 0 : 1,
            onChanged: _ => { },
            child: radio));

        // fillColor
        tester.PumpWidget(Group(new Radio<int>(
            value: 0,
            fillColor: WidgetStateColor.ResolveWith(ByState),
            enabled: enabled)));
        tester.PumpAndSettle();
        ExpectCircles(tester, selected ? [Clear, color, color] : [Clear, color]);
        PaintAssert.Paints(
            TheRadio,
            PaintPattern.Paints
                .Circle(color: Clear, radius: 8.0)
                .Circle(color: color, radius: 8.0, style: PaintingStyle.Stroke, strokeWidth: 2.0));

        // backgroundColor
        tester.PumpWidget(Group(new Radio<int>(
            value: 0,
            backgroundColor: WidgetStateColor.ResolveWith(ByState),
            enabled: enabled)));
        tester.PumpAndSettle();
        PaintAssert.Paints(TheRadio, PaintPattern.Paints.Circle(color: color));

        // side: its default stroke alignment is inside, so the circle shrinks by half of the width.
        tester.PumpWidget(Group(new Radio<int>(
            value: 0,
            side: WidgetStateBorderSide.ResolveWith(states =>
            {
                Color stateColor = ByState(states);
                return new BorderSide(stateColor, stateColor.Value & 0xF);
            }),
            enabled: enabled)));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            TheRadio,
            PaintPattern.Paints
                .Circle(color: Clear)
                .Circle(color: color, strokeWidth: width, radius: 8.0 - width / 2.0));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ValuesResolveInHoveredAndFocusedStates(bool useMaterial3)
    {
        var focusNode = new FocusNode(debugLabel: "radio");
        using (FrameworkDartTester tester = TraditionalTester())
        {
            var theme = new ThemeData(useMaterial3: useMaterial3);
            var hoveredColor = new Color(0xFF000001);
            var focusedColor = new Color(0xFF000002);

            Color? Resolve(IReadOnlySet<WidgetState> states) => states.Contains(WidgetState.Hovered)
                ? hoveredColor
                : states.Contains(WidgetState.Focused)
                    ? focusedColor
                    : null;

            tester.PumpWidget(App(
                new RadioGroup<int>(
                    groupValue: 0,
                    onChanged: _ => { },
                    child: new Radio<int>(
                        autofocus: true,
                        focusNode: focusNode,
                        value: 0,
                        fillColor: WidgetStateProperty<Color?>.ResolveWith(Resolve),
                        backgroundColor: WidgetStateProperty<Color?>.ResolveWith(Resolve),
                        side: WidgetStateBorderSide.ResolveWith(states => Resolve(states) is { } color
                            ? new BorderSide(color, color.Value & 0xF)
                            : null),
                        innerRadius: WidgetStateProperty<double?>.ResolveWith(states =>
                            Resolve(states) is { } color ? color.Value & 0xF : null))),
                theme));
            tester.PumpAndSettle();
            Assert.True(focusNode.HasPrimaryFocus);
            PaintAssert.Paints(
                TheRadio,
                PaintPattern.Paints
                    .Circle(color: useMaterial3 ? theme.ColorScheme.Primary.WithOpacity(0.1) : theme.FocusColor)
                    .Circle(color: focusedColor)
                    .Circle(color: focusedColor, strokeWidth: 2.0)
                    .Circle(color: focusedColor, radius: 2.0));

            _ = Hover(tester);
            PaintAssert.Paints(
                TheRadio,
                PaintPattern.Paints
                    .Circle(color: useMaterial3 ? theme.ColorScheme.Primary.WithOpacity(0.08) : theme.HoverColor)
                    .Circle(color: hoveredColor)
                    .Circle(color: hoveredColor, strokeWidth: 1.0)
                    .Circle(color: hoveredColor, radius: 1.0));
        }

        focusNode.Dispose();
    }

    [Theory]
    [InlineData(true, 1.0)]
    [InlineData(false, 2.0)]
    public void InnerRadiusResolvesInEnabledAndDisabledStates(bool enabled, double radius)
    {
        using var tester = new FrameworkDartTester();
        var theme = new ThemeData();
        tester.PumpWidget(App(
            new RadioGroup<int>(
                groupValue: 0,
                onChanged: _ => { },
                child: new Radio<int>(
                    value: 0,
                    innerRadius: WidgetStateProperty<double?>.ResolveWith(states =>
                        states.Contains(WidgetState.Disabled) ? 2.0 : 1.0),
                    enabled: enabled)),
            theme));
        tester.PumpAndSettle();
        Color color = enabled ? theme.ColorScheme.Primary : theme.ColorScheme.OnSurface.WithOpacity(0.38);
        PaintAssert.Paints(
            TheRadio,
            PaintPattern.Paints
                .Circle(color: Clear)
                .Circle(color: color)
                .Circle(radius: radius, color: color));
    }

    // C#-only: like Dart's cascades on the state sets, build resolves side and innerRadius with the pressed state too.
    [Fact]
    public void SideAndInnerRadiusAreResolvedWithThePressedState()
    {
        using var tester = new FrameworkDartTester();
        var pressed = new Color(0xFF000001);
        tester.PumpWidget(App(new Radio<int>(
            value: 0,
            groupValue: 0,
            onChanged: _ => { },
            side: WidgetStateBorderSide.ResolveWith(states =>
                states.Contains(WidgetState.Pressed) ? new BorderSide(pressed) : null),
            innerRadius: WidgetStateProperty<double?>.ResolveWith(states =>
                states.Contains(WidgetState.Pressed) ? 3.0 : null))));
        PaintAssert.Paints(
            TheRadio,
            PaintPattern.Paints.Circle(color: Clear).Circle(color: pressed).Circle(radius: 3.0));
    }

    [Theory]
    [InlineData(false, false, 0x1F000000)]
    [InlineData(true, false, 0x1F000000)]
    [InlineData(false, true, 0xFF000002)]
    [InlineData(true, true, 0xFF000001)]
    public void PressedOverlayColor(bool active, bool useOverlay, uint expected)
    {
        using FrameworkDartTester tester = TraditionalTester();
        tester.PumpWidget(App(OverlayRadio(active ? 1 : 0, useOverlay)));
        _ = tester.StartGesture(tester.GetCenter(TheRadio), PointerDeviceKind.Touch);
        tester.PumpAndSettle();
        PaintAssert.Paints(TheRadio, PaintPattern.Paints.Circle(color: new Color(expected), radius: 24.0));
    }

    [Fact]
    public void FocusedAndHoveredOverlayColor()
    {
        var focusNode = new FocusNode(debugLabel: "Radio");
        using (FrameworkDartTester tester = TraditionalTester())
        {
            tester.PumpWidget(App(OverlayRadio(value: 0, useOverlay: true, focusNode)));
            tester.PumpAndSettle();
            Assert.True(focusNode.HasPrimaryFocus);
            PaintAssert.Paints(TheRadio, PaintPattern.Paints.Circle(color: new Color(0xFF000004), radius: 24.0));
            _ = Hover(tester);
            PaintAssert.Paints(TheRadio, PaintPattern.Paints.Circle(color: new Color(0xFF000003), radius: 24.0));
        }

        focusNode.Dispose();
    }

    private static Radio<int> OverlayRadio(int value, bool useOverlay, FocusNode? focusNode = null) => new(
        focusNode: focusNode,
        autofocus: focusNode is not null,
        value: value,
        groupValue: 1,
        onChanged: _ => { },
        fillColor: WidgetStateProperty<Color?>.All(new Color(0xFF000000)),
        overlayColor: useOverlay
            ? WidgetStateProperty<Color?>.ResolveWith(states =>
                states.Contains(WidgetState.Pressed)
                    ? new Color(states.Contains(WidgetState.Selected) ? 0xFF000001 : 0xFF000002)
                    : states.Contains(WidgetState.Hovered)
                        ? new Color(0xFF000003)
                        : states.Contains(WidgetState.Focused)
                            ? new Color(0xFF000004)
                            : null)
            : null,
        hoverColor: new Color(0xFF000005),
        focusColor: new Color(0xFF000006),
        splashRadius: 24.0);

    [Fact]
    public void DoesNotCrashWhenItDisappearsWhileThePointerIsDown()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(App(new Radio<int>(value: 1, groupValue: 0, onChanged: _ => { })));
        TestGesture gesture = tester.StartGesture(tester.GetCenter(TheRadio), PointerDeviceKind.Touch);
        tester.Pump();
        tester.PumpWidget(App(new SizedBox()));
        Finds.Nothing(TheRadio);
        gesture.Up();
    }

    [Fact]
    public void DisabledRadioShowsTooltip()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(App(new Tooltip(message: "long press", child: new Radio<int>(value: 1, groupValue: 0))));
        tester.Tap(Find.ByType<Tooltip>());
        tester.Pump(TimeSpan.FromMilliseconds(10));
        Finds.Nothing(Find.Text("long press"));
        tester.LongPress(Find.ByType<Tooltip>());
        tester.Pump();
        Finds.OneWidget(Find.Text("long press"));

        tester.PumpWidget(App(new Tooltip(
            triggerMode: TooltipTriggerMode.Tap,
            message: "tap",
            child: new Radio<int>(value: 1, groupValue: 0))));
        tester.Pump(TimeSpan.FromDays(1));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("tap"));
        Finds.Nothing(Find.Text("long press"));
        tester.Tap(Find.ByType<Tooltip>());
        tester.Pump(TimeSpan.FromMilliseconds(10));
        Finds.OneWidget(Find.Text("tap"));
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    public void DefaultOverlayColorsInHoverFocusAndPressStates(bool useMaterial3, bool selected)
    {
        var theme = new ThemeData(useMaterial3: useMaterial3);
        ColorScheme colors = theme.ColorScheme;
        Color rest = useMaterial3
            ? selected ? colors.Primary : colors.OnSurfaceVariant
            : selected
                ? colors.Secondary
                : theme.UnselectedWidgetColor;
        Color interacted = useMaterial3 && !selected ? colors.OnSurface : rest;

        void Expect(FrameworkDartTester tester, Color? overlay, Color color)
        {
            List<Color> circles = overlay is null ? [Clear, color] : [overlay, Clear, color];
            if (selected)
            {
                circles.Add(color);
            }

            ExpectCircles(tester, [.. circles]);
        }

        var focusNode = new FocusNode(debugLabel: "Radio");
        using (FrameworkDartTester tester = TraditionalTester())
        {
            Radio<int> radio = new(
                focusNode: focusNode,
                value: 1,
                groupValue: selected ? 1 : 0,
                onChanged: _ => { });
            tester.PumpWidget(App(radio, theme));
            tester.PumpAndSettle();
            Expect(tester, null, rest);

            Offset center = tester.GetCenter(TheRadio);
            TestGesture touch = tester.StartGesture(center, PointerDeviceKind.Touch);
            tester.PumpAndSettle();
            Color pressedOverlay = useMaterial3
                ? (selected ? colors.OnSurface : colors.Primary).WithOpacity(0.1)
                : rest.WithAlpha(0x1F);
            Expect(tester, pressedOverlay, rest);
            touch.Up();
            tester.PumpAndSettle();

            TestGesture mouse = Hover(tester);
            Color hoverOverlay = useMaterial3
                ? (selected ? colors.Primary : colors.OnSurface).WithOpacity(0.08)
                : theme.HoverColor;
            Expect(tester, hoverOverlay, interacted);
            mouse.Down(center);
            tester.PumpAndSettle();
            Expect(tester, pressedOverlay, interacted);
            mouse.Up();
            mouse.MoveTo(new Offset(0, 50));
            tester.PumpAndSettle();

            focusNode.RequestFocus();
            tester.PumpAndSettle();
            Color focusOverlay = useMaterial3
                ? (selected ? colors.Primary : colors.OnSurface).WithOpacity(0.1)
                : theme.FocusColor;
            Expect(tester, focusOverlay, interacted);
        }

        focusNode.Dispose();
    }

    [Fact]
    public void AdaptiveShowsTheCorrectPlatformWidget()
    {
        using var tester = new FrameworkDartTester();
        foreach (TargetPlatform platform in Enum.GetValues<TargetPlatform>())
        {
            tester.PumpWidget(App(
                Radio<int>.Adaptive(value: 1, groupValue: 2, onChanged: _ => { }),
                new ThemeData(platform: platform)));
            tester.PumpAndSettle();
            Finds.NWidgets(
                Find.ByType<CupertinoRadio<int>>(),
                platform is TargetPlatform.IOS or TargetPlatform.MacOS ? 1 : 0);
        }
    }

    [Theory]
    [InlineData(TargetPlatform.Android, false)]
    [InlineData(TargetPlatform.IOS, false)]
    [InlineData(TargetPlatform.MacOS, false)]
    [InlineData(TargetPlatform.IOS, true)]
    [InlineData(TargetPlatform.Android, true)]
    public void UnselectedHintIsOnlyForApplePlatforms(TargetPlatform platform, bool selected)
    {
        using var scope = new PlatformScope(platform);
        using var tester = new FrameworkDartTester();
        SemanticsHandle semantics = tester.EnsureSemantics();
        tester.PumpWidget(App(new RadioGroup<int>(
            groupValue: selected ? 1 : 2,
            onChanged: _ => { },
            child: new Radio<int>(value: 1))));
        bool hasHint = !selected && platform != TargetPlatform.Android;
        Assert.Equal(
            hasHint ? new DefaultWidgetsLocalizations().RadioButtonUnselectedLabel : string.Empty,
            tester.GetSemantics(TheRadio).Hint ?? string.Empty);
        semantics.Dispose();
    }

    [DebugOnlyFact]
    public void DebugChecks()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(App(new Radio<int>(value: 1, enabled: true)));
        Assert.Contains(
            "Radio is enabled but has no Radio.onChange or registry above",
            Assert.IsType<AssertionError>(tester.TakeException()).ToString());
        tester.PumpWidget(new Theme(data: new ThemeData(), child: new Radio<int>(value: 1)));
        Assert.Contains("No Material widget found", tester.TakeException()!.ToString());
    }
}
