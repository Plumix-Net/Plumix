using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: cupertino_ui/test/checkbox_test.dart (cupertino_ui 1.1.7): the painted, keyboard and mouse
// cases; construction, semantics of each value and default colors are in CupertinoCheckboxTests.

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoCheckboxDartParityTests : CupertinoDartTestBase
{
    private static readonly Color CheckColor = new(0xFFFFFFFF);
    private static readonly Color ActiveFillColor = new(0xFF007AFF);
    private static readonly Color ActiveEnabledFillColor = new(0xFF000001);
    private static readonly Color ActiveDisabledFillColor = new(0xFF000002);

    private static Finder Checkbox => Find.ByType<CupertinoCheckbox>();

    private void ExpectPaints(PaintPattern pattern) => PaintAssert.Paints(Checkbox, pattern);

    private static PaintPattern DRRect(PaintPattern pattern, RRect? outer = null, Color? color = null) =>
        pattern.Something(call =>
        {
            if (call.Method != "drawDRRect")
            {
                return false;
            }

            if (outer is { } expected)
            {
                Assert.Equal(expected, call.RRect);
            }

            if (color is not null)
            {
                Assert.Equal(color, call.Color);
            }

            return true;
        });

    private static Widget App(Widget checkbox, Brightness? brightness = null) => new CupertinoApp(
        theme: brightness is null ? null : new CupertinoThemeData(brightness: brightness),
        home: new Center(child: checkbox));

    [Fact(DisplayName = "CupertinoCheckbox semantics: a disabled checkbox drops focusable one frame later")]
    public void SemanticsAfterDisabling()
    {
        Tester.PumpWidget(App(new CupertinoCheckbox(value: true, onChanged: _ => { })));
        Tester.PumpWidget(App(new CupertinoCheckbox(value: false, onChanged: null)));
        SemanticsMatchers.ExpectSemantics(Checkbox, SemanticsMatchers.MatchesSemantics(
            hasCheckedState: true,
            hasEnabledState: true,
            isFocusable: true,
            hasFocusAction: true));
        Tester.Pump();
        SemanticsMatchers.ExpectSemantics(
            Checkbox,
            SemanticsMatchers.MatchesSemantics(hasCheckedState: true, hasEnabledState: true));
        Tester.PumpWidget(App(new CupertinoCheckbox(value: null, tristate: true, onChanged: null)));
        SemanticsMatchers.ExpectSemantics(
            Checkbox,
            SemanticsMatchers.MatchesSemantics(
                hasCheckedState: true,
                hasEnabledState: true,
                isCheckStateMixed: true));
    }

    [Fact(DisplayName = "has semantic events")]
    public void SemanticEvents()
    {
        bool? value = false;
        List<SemanticsEvent> events = [];
        Action<SemanticsEvent> listener = events.Add;
        SemanticsService.SemanticsEventRequested += listener;
        AddTearDown(() => SemanticsService.SemanticsEventRequested -= listener);
        Tester.PumpWidget(new CupertinoApp(home: new StatefulBuilder((_, setState) => new CupertinoCheckbox(
            value: value,
            onChanged: newValue => setState(() => value = newValue)))));

        Tester.Tap(Checkbox);
        Assert.True(value);
        TapSemanticEvent tapEvent = Assert.IsType<TapSemanticEvent>(Assert.Single(events));
        SemanticsNode node = Tester.GetSemantics(Checkbox);
        Assert.Equal(node.Id, tapEvent.NodeId);
        Assert.True(node.GetSemanticsData().HasAction(SemanticsActions.Tap));
    }

    [Fact(DisplayName = "Checkbox can be toggled by keyboard shortcuts")]
    public void KeyboardShortcuts()
    {
        AlwaysShowFocusHighlights();
        bool? value = true;
        Tester.PumpWidget(App(new StatefulBuilder((_, setState) => new CupertinoCheckbox(
            value: value,
            onChanged: newValue => setState(() => value = newValue),
            autofocus: true))));
        Tester.PumpAndSettle();
        Tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        Tester.PumpAndSettle();
        Assert.False(value);
        Tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        Tester.PumpAndSettle();
        Assert.True(value);
        Tester.SendKeyEvent(LogicalKeyboardKey.Space);
        Tester.PumpAndSettle();
        Assert.False(value);
        Tester.SendKeyEvent(LogicalKeyboardKey.Space);
        Tester.PumpAndSettle();
        Assert.True(value);
    }

    [Theory(DisplayName = "Checkbox respects shape and side on mobile/desktop")]
    [InlineData(TargetPlatform.Android, 15.0)]
    [InlineData(TargetPlatform.IOS, 15.0)]
    [InlineData(TargetPlatform.Fuchsia, 15.0)]
    [InlineData(TargetPlatform.MacOS, 0.0)]
    [InlineData(TargetPlatform.Linux, 0.0)]
    [InlineData(TargetPlatform.Windows, 0.0)]
    public void ShapeAndSide(TargetPlatform platform, double origin)
    {
        SetPlatform(platform);
        var side = new BorderSide(new Color(0xFFF44336), 4);
        Tester.PumpWidget(App(new CupertinoCheckbox(
            value: false,
            onChanged: _ => { },
            shape: new RoundedRectangleBorder(borderRadius: BorderRadius.Circular(5)),
            side: side)));
        Tester.PumpAndSettle();
        ExpectPaints(DRRect(
            PaintPattern.Paints,
            RRect.FromLTRBR(origin, origin, origin + 14, origin + 14, Radius.Circular(5)),
            side.Color));
    }

    [Fact(DisplayName = "Checkbox respects tap target size")]
    public void TapTargetSize()
    {
        Tester.PumpWidget(App(new CupertinoCheckbox(
            value: false,
            onChanged: _ => { },
            tapTargetSize: new Size(20, 20))));
        Tester.PumpAndSettle();
        ExpectPaints(DRRect(
            PaintPattern.Paints,
            RRect.FromLTRBR(3, 3, 17, 17, Radius.Circular(4))));
    }

    [DebugOnlyFact(DisplayName = "Checkbox configures mouse cursor")]
    public void ConfiguresMouseCursor()
    {
        static Widget Build(MouseCursor? mouseCursor = null, bool enabled = true, bool value = true) =>
            App(new CupertinoCheckbox(
                value: value,
                onChanged: enabled ? _ => { } : null,
                mouseCursor: mouseCursor));

        Tester.PumpWidget(Build(value: false));
        TestGesture gesture = Tester.CreateGesture(PointerDeviceKind.Mouse);
        gesture.AddPointer(Tester.GetCenter(Checkbox));
        Tester.Pump();
        gesture.MoveTo(Tester.GetCenter(Checkbox));
        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor(gesture));

        Tester.PumpWidget(Build(enabled: false, value: false));
        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor(gesture));

        Tester.PumpWidget(Build(mouseCursor: SystemMouseCursors.Grab));
        Assert.Equal(SystemMouseCursors.Grab, ActiveCursor(gesture));
    }

    [DebugOnlyFact(DisplayName = "Mouse cursor resolves in selected/focused/disabled states")]
    public void MouseCursorStates()
    {
        AlwaysShowFocusHighlights();
        FocusNode focusNode = NewFocusNode();
        WidgetStateMouseCursor cursor = WidgetStateMouseCursor.ResolveWith(states =>
            states.Contains(WidgetState.Disabled) ? SystemMouseCursors.Forbidden
            : states.Contains(WidgetState.Focused) ? SystemMouseCursors.Grab
            : states.Contains(WidgetState.Selected) ? SystemMouseCursors.Click
            : SystemMouseCursors.Basic);

        Widget Build(bool value, bool enabled) => App(new CupertinoCheckbox(
            value: value,
            onChanged: enabled ? _ => { } : null,
            mouseCursor: cursor,
            focusNode: focusNode));

        Tester.PumpWidget(Build(value: false, enabled: true));
        TestGesture gesture = Tester.CreateGesture(PointerDeviceKind.Mouse);
        gesture.AddPointer(Tester.GetCenter(Checkbox));
        Tester.Pump();
        gesture.MoveTo(Tester.GetCenter(Checkbox));
        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor(gesture));

        Tester.PumpWidget(Build(value: true, enabled: true));
        Assert.Equal(SystemMouseCursors.Click, ActiveCursor(gesture));

        focusNode.RequestFocus();
        Tester.Pump();
        Assert.Equal(SystemMouseCursors.Grab, ActiveCursor(gesture));

        Tester.PumpWidget(Build(value: true, enabled: false));
        Assert.Equal(SystemMouseCursors.Forbidden, ActiveCursor(gesture));
    }

    [Theory(DisplayName = "Checkbox fill color resolves in enabled/disabled states and beats active/inactive colors")]
    [InlineData(false)]
    [InlineData(true)]
    public void FillColorEnabledDisabled(bool withColors)
    {
        WidgetStateColor fillColor = WidgetStateColor.ResolveWith(states =>
            states.Contains(WidgetState.Disabled) ? ActiveDisabledFillColor : ActiveEnabledFillColor);

        Widget Build(bool enabled) => new CupertinoApp(home: new CupertinoCheckbox(
            value: true,
            fillColor: fillColor,
            activeColor: withColors ? new Color(0xFF000003) : null,
            inactiveColor: withColors ? new Color(0xFF000004) : null,
            onChanged: enabled ? _ => { } : null));

        Tester.PumpWidget(Build(enabled: true));
        Tester.PumpAndSettle();
        ExpectPaints(PaintPattern.Paints.RRect(color: ActiveEnabledFillColor));
        Tester.PumpWidget(Build(enabled: false));
        Tester.PumpAndSettle();
        ExpectPaints(PaintPattern.Paints.RRect(color: ActiveDisabledFillColor));
    }

    [Fact(DisplayName = "Checkbox fill color resolves in hovered/focused states")]
    public void FillColorHoveredFocused()
    {
        FocusNode focusNode = NewFocusNode();
        AlwaysShowFocusHighlights();
        var hoveredFillColor = new Color(0xFF000001);
        var focusedFillColor = new Color(0xFF000002);
        Tester.PumpWidget(new CupertinoApp(home: new CupertinoCheckbox(
            focusNode: focusNode,
            value: true,
            fillColor: WidgetStateColor.ResolveWith(states =>
                states.Contains(WidgetState.Hovered) ? hoveredFillColor
                : states.Contains(WidgetState.Focused) ? focusedFillColor
                : new Color(0x00000000)),
            onChanged: _ => { })));
        focusNode.RequestFocus();
        Tester.PumpAndSettle();
        Assert.True(focusNode.HasPrimaryFocus);
        ExpectPaints(PaintPattern.Paints.RRect(color: focusedFillColor));

        TestGesture gesture = Tester.CreateGesture(PointerDeviceKind.Mouse);
        gesture.AddPointer(Offset.Zero);
        gesture.MoveTo(Tester.GetCenter(Checkbox));
        Tester.PumpAndSettle();
        ExpectPaints(PaintPattern.Paints.RRect(color: hoveredFillColor));
    }

    [Fact(DisplayName = "Checkbox configures focus color")]
    public void FocusColor()
    {
        Color defaultFocusColor = HSLColor
            .FromColor(CupertinoColors.ActiveBlue.WithOpacity(CupertinoConstants.CupertinoFocusColorOpacity))
            .WithLightness(CupertinoConstants.CupertinoFocusColorBrightness)
            .WithSaturation(CupertinoConstants.CupertinoFocusColorSaturation)
            .ToColor();
        var testFocusColor = new Color(0xFFAABBCC);
        AlwaysShowFocusHighlights();
        FocusNode node = NewFocusNode();

        Widget Build(Color? focusColor) => App(new CupertinoCheckbox(
            value: true,
            onChanged: _ => { },
            autofocus: true,
            focusNode: node,
            focusColor: focusColor));

        foreach (Color? focusColor in new[] { null, testFocusColor })
        {
            Tester.PumpWidget(Build(focusColor));
            Tester.Pump();
            Assert.True(node.HasPrimaryFocus);
            ExpectPaints(PaintPattern.Paints
                .RRect(color: ActiveFillColor)
                .RRect()
                .Path(color: CheckColor)
                .RRect(
                    color: focusColor ?? defaultFocusColor,
                    strokeWidth: 3.5,
                    style: PaintingStyle.Stroke));
        }
    }

    [Theory(DisplayName = "Checkbox is darkened/lightened when pressed in light/dark mode")]
    // A theme without a brightness paints the white overlay, as the upstream "light mode" test expects.
    [InlineData(null, 0xFFFFFFFF, 0xFF007AFF, 0xFFFFFFFF, 0x26FFFFFF)]
    [InlineData(Brightness.Light, 0xFFFFFFFF, 0xFF007AFF, 0xFFFFFFFF, 0x26000000)]
    [InlineData(Brightness.Dark, 0xFFDEE8F8, 0xFF3264D7, 0xFF000000, 0x26FFFFFF)]
    public void Pressed(Brightness? brightness, uint checkColor, uint activeFill, uint inactiveFill, uint overlay)
    {
        var pressedShadow = new Color(overlay);
        Tester.PumpWidget(App(new CupertinoCheckbox(value: false, onChanged: _ => { }), brightness));
        TestGesture gesture1 = StartGesture(Tester.GetCenter(Checkbox));
        Tester.Pump();
        ExpectPaints(DRRect(PaintPattern.Paints.RRect(color: new Color(inactiveFill))).RRect(color: pressedShadow));

        Tester.PumpWidget(App(new CupertinoCheckbox(value: true, onChanged: _ => { }), brightness));
        TestGesture gesture2 = StartGesture(Tester.GetCenter(Checkbox));
        Tester.Pump();
        ExpectPaints(PaintPattern.Paints
            .RRect(color: new Color(activeFill))
            .RRect()
            .Path(color: new Color(checkColor))
            .RRect(color: pressedShadow));

        // Finish gestures to release resources.
        gesture1.Up();
        gesture2.Up();
        Tester.Pump();
    }
}
