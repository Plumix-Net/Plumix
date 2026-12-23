// Dart parity source: cupertino_ui/lib/src/radio.dart; ports the cases of cupertino-ui-src/test/radio_test.dart
// that CupertinoRadioTests does not cover (the goldens became paint patterns).

using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoRadioDartParityTests : IDisposable
{
    private const double InnerRadius = 2.975;
    private const double OuterRadius = 7.0;
    private static readonly Color ActiveInnerColor = new(0xFFFFFFFF);
    private static readonly Color ActiveOuterColor = new(0xFF007AFF);
    private static readonly Color InactiveBorderColor = new(0xFFD1D1D6);
    private static readonly Color DarkInactiveBorderColor = new(0x40000000);
    private static readonly Color PressedShadowColor = new(0x26FFFFFF);

    private readonly FrameworkDartTester _tester;

    public CupertinoRadioDartParityTests()
    {
        FocusManager.Instance.ResetForTests();
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.Android;
        _tester = new FrameworkDartTester();
    }

    public void Dispose()
    {
        _tester.Dispose();
        PlatformDefaults.DebugTargetPlatformOverride = null;
        FocusManager.Instance.ResetForTests();
    }

    private static Finder FindRadio() => Find.ByType<CupertinoRadio<int>>();

    private static Widget BuildRadio(
        int value,
        int groupValue,
        bool enabled = true,
        Brightness? brightness = null,
        bool useCheckmarkStyle = false,
        Color? activeColor = null,
        Color? fillColor = null,
        Color? inactiveColor = null,
        Color? focusColor = null,
        FocusNode? focusNode = null,
        Action<int>? onChanged = null)
    {
        return new CupertinoApp(
            theme: brightness is null ? null : new CupertinoThemeData(brightness: brightness),
            home: new Center(
                child: new CupertinoRadio<int>(
                    value: value,
                    groupValue: groupValue,
                    onChanged: enabled ? onChanged ?? (_ => { }) : null,
                    useCheckmarkStyle: useCheckmarkStyle,
                    activeColor: activeColor,
                    fillColor: fillColor,
                    inactiveColor: inactiveColor,
                    focusColor: focusColor,
                    focusNode: focusNode,
                    autofocus: focusNode is not null)));
    }

    private void ExpectPaints(PaintPattern pattern) => PaintAssert.Paints(_tester.RecordPaint(FindRadio()), pattern);

    [Theory]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void SelectedSemantics_ArePlatformAdaptive(TargetPlatform platform)
    {
        PlatformDefaults.DebugTargetPlatformOverride = platform;
        _tester.PumpWidget(BuildRadio(value: 1, groupValue: 1));

        bool isApple = platform is TargetPlatform.IOS or TargetPlatform.MacOS;
        SemanticsMatchers.ExpectSemantics(
            _tester.GetSemantics(FindRadio()),
            SemanticsMatchers.ContainsSemantics(
                isInMutuallyExclusiveGroup: true,
                hasCheckedState: true,
                hasEnabledState: true,
                isEnabled: true,
                isFocusable: true,
                isChecked: true,
                hasSelectedState: isApple ? true : null,
                isSelected: isApple ? true : null,
                hasTapAction: true,
                hasFocusAction: platform != TargetPlatform.IOS ? true : null));
    }

    [Fact]
    public void Tap_SendsASemanticEvent()
    {
        List<SemanticsEvent> events = [];
        Action<SemanticsEvent> listener = events.Add;
        SemanticsService.SemanticsEventRequested += listener;
        try
        {
            int radioValue = 2;
            _tester.PumpWidget(BuildRadio(value: 1, groupValue: radioValue, onChanged: value => radioValue = value));
            _tester.Tap(FindRadio());
            Assert.Equal(1, radioValue);
            TapSemanticEvent tapEvent = Assert.IsType<TapSemanticEvent>(Assert.Single(events));
            SemanticsNode node = _tester.GetSemantics(FindRadio());
            Assert.Equal(node.Id, tapEvent.NodeId);
            Assert.True(node.GetSemanticsData().HasAction(SemanticsActions.Tap));
        }
        finally
        {
            SemanticsService.SemanticsEventRequested -= listener;
        }
    }

    [Fact]
    public void DisappearingWhileThePointerIsDown_DoesNotCrash()
    {
        _tester.PumpWidget(BuildRadio(value: 1, groupValue: 2));
        TestGesture gesture = _tester.StartGesture(_tester.GetCenter(FindRadio()), PointerDeviceKind.Touch);
        _tester.Pump();
        _tester.PumpWidget(new CupertinoApp(home: new Center(child: new Container())));
        Finds.Nothing(FindRadio());
        gesture.Up();
        Assert.Null(_tester.TakeException());
    }

    [Fact]
    public void Checkmark_ShowsOnlyWhenSelected()
    {
        _tester.PumpWidget(BuildRadio(value: 1, groupValue: 2, useCheckmarkStyle: true));
        Assert.Empty(_tester.RecordPaint(FindRadio()).Where(call => call.Method is "drawCircle" or "drawPath"));

        _tester.PumpWidget(BuildRadio(value: 1, groupValue: 1, useCheckmarkStyle: true));
        ExpectPaints(new PaintPattern()
            .Path(style: PaintingStyle.Stroke, strokeWidth: 2.0, color: ActiveOuterColor)
            .Path(style: PaintingStyle.Stroke, strokeWidth: 2.0, color: ActiveOuterColor));
    }

    [Fact]
    public void DefaultColors_LightMode()
    {
        _tester.PumpWidget(BuildRadio(value: 1, groupValue: 1));
        ExpectPaints(new PaintPattern()
            .Circle(radius: OuterRadius, style: PaintingStyle.Fill, color: ActiveOuterColor)
            .Circle(radius: InnerRadius, style: PaintingStyle.Fill, color: ActiveInnerColor));

        _tester.PumpWidget(BuildRadio(value: 1, groupValue: 2));
        ExpectPaints(new PaintPattern()
            .Circle(radius: OuterRadius, style: PaintingStyle.Fill, color: CupertinoColors.White)
            .Circle(
                radius: OuterRadius,
                style: PaintingStyle.Stroke,
                strokeWidth: 0.3,
                color: InactiveBorderColor));
    }

    [Fact]
    public void DefaultColors_DarkMode()
    {
        _tester.PumpWidget(BuildRadio(value: 1, groupValue: 1, brightness: Brightness.Dark));
        ExpectPaints(new PaintPattern()
            .Circle(radius: OuterRadius, style: PaintingStyle.Fill, color: Color.FromARGB(255, 50, 100, 215))
            .Circle(radius: InnerRadius, style: PaintingStyle.Fill, color: Color.FromARGB(255, 222, 232, 248)));

        _tester.PumpWidget(BuildRadio(value: 1, groupValue: 2, brightness: Brightness.Dark));
        ExpectPaints(new PaintPattern()
            .Path()
            .Circle(radius: OuterRadius, style: PaintingStyle.Stroke, color: DarkInactiveBorderColor));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(Brightness.Dark)]
    public void DisabledColors(Brightness? brightness)
    {
        Color outer = CupertinoColors.White.WithOpacity(0.50);
        Color inner = brightness == Brightness.Dark
            ? Color.FromARGB(64, 255, 255, 255)
            : Color.FromARGB(64, 0, 0, 0);
        PaintPattern Fill() => brightness == Brightness.Dark
            ? new PaintPattern().Path()
            : new PaintPattern().Circle(radius: OuterRadius, style: PaintingStyle.Fill, color: outer);

        _tester.PumpWidget(BuildRadio(value: 1, groupValue: 1, enabled: false, brightness: brightness));
        ExpectPaints(Fill()
            .Circle(radius: InnerRadius, style: PaintingStyle.Fill, color: inner)
            .Circle(radius: OuterRadius, style: PaintingStyle.Stroke, color: DarkInactiveBorderColor));

        _tester.PumpWidget(BuildRadio(value: 1, groupValue: 2, enabled: false, brightness: brightness));
        ExpectPaints(Fill()
            .Circle(radius: OuterRadius, style: PaintingStyle.Stroke, color: DarkInactiveBorderColor));
    }

    [Fact]
    public void InactiveActiveAndFillColors_CanBeSet()
    {
        var activeColor = new Color(0x0000000A);
        var fillColor = new Color(0x0000000B);
        var inactiveColor = new Color(0x0000000C);
        Widget Build(int groupValue) => BuildRadio(
            value: 1,
            groupValue: groupValue,
            activeColor: activeColor,
            fillColor: fillColor,
            inactiveColor: inactiveColor);

        _tester.PumpWidget(Build(groupValue: 2));
        ExpectPaints(new PaintPattern()
            .Circle(radius: OuterRadius, style: PaintingStyle.Fill, color: inactiveColor)
            .Circle(radius: OuterRadius, style: PaintingStyle.Stroke, color: InactiveBorderColor));

        _tester.PumpWidget(Build(groupValue: 1));
        ExpectPaints(new PaintPattern()
            .Circle(radius: OuterRadius, style: PaintingStyle.Fill, color: activeColor)
            .Circle(radius: InnerRadius, style: PaintingStyle.Fill, color: fillColor));
    }

    // Upstream's "darkened in light mode" and "lightened in dark mode"; both apps use the white overlay unless
    // the theme's brightness is explicitly light.
    [Theory]
    [InlineData(null)]
    [InlineData(Brightness.Light)]
    [InlineData(Brightness.Dark)]
    public void Pressed_PaintsAnOverlay(Brightness? brightness)
    {
        Color overlay = brightness == Brightness.Light ? new Color(0x26000000) : PressedShadowColor;
        _tester.PumpWidget(BuildRadio(value: 1, groupValue: 2, brightness: brightness));
        TestGesture gesture1 = _tester.StartGesture(_tester.GetCenter(FindRadio()), PointerDeviceKind.Touch);
        _tester.Pump();
        PaintPattern unselected = brightness == Brightness.Dark
            ? new PaintPattern().Path()
            : new PaintPattern().Circle(
                radius: OuterRadius,
                style: PaintingStyle.Fill,
                color: CupertinoColors.White);
        ExpectPaints(unselected
            .Circle(radius: OuterRadius, style: PaintingStyle.Fill, color: overlay)
            .Circle(
                radius: OuterRadius,
                style: PaintingStyle.Stroke,
                color: brightness == Brightness.Dark ? DarkInactiveBorderColor : InactiveBorderColor));

        _tester.PumpWidget(BuildRadio(value: 2, groupValue: 2));
        TestGesture gesture2 = _tester.StartGesture(_tester.GetCenter(FindRadio()), PointerDeviceKind.Touch);
        _tester.Pump();
        ExpectPaints(new PaintPattern()
            .Circle(radius: OuterRadius, style: PaintingStyle.Fill, color: ActiveOuterColor)
            .Circle(radius: OuterRadius, style: PaintingStyle.Fill, color: PressedShadowColor)
            .Circle(radius: InnerRadius, style: PaintingStyle.Fill, color: ActiveInnerColor));

        gesture1.Up();
        gesture2.Up();
        _tester.Pump();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Focused_PaintsAnOutline(bool custom)
    {
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        Color defaultFocusColor = HSLColor
            .FromColor(CupertinoColors.ActiveBlue.WithOpacity(CupertinoConstants.CupertinoFocusColorOpacity))
            .WithLightness(CupertinoConstants.CupertinoFocusColorBrightness)
            .WithSaturation(CupertinoConstants.CupertinoFocusColorSaturation)
            .ToColor();
        Color? focusColor = custom ? new Color(0x0000000A) : null;
        using var node = new FocusNode();
        _tester.PumpWidget(BuildRadio(value: 1, groupValue: 1, focusColor: focusColor, focusNode: node));
        _tester.Pump();
        Assert.True(node.HasPrimaryFocus);
        ExpectPaints(new PaintPattern()
            .Circle(radius: OuterRadius, style: PaintingStyle.Fill, color: ActiveOuterColor)
            .Circle(radius: InnerRadius, style: PaintingStyle.Fill, color: ActiveInnerColor)
            .Circle(
                radius: OuterRadius + 1.5,
                strokeWidth: 3.0,
                style: PaintingStyle.Stroke,
                color: focusColor ?? defaultFocusColor));
        _tester.PumpWidget(new SizedBox());
    }

    // 'Radio can be controlled by keyboard shortcuts'.
    [Fact]
    public void KeyboardShortcuts_SelectTheFocusedRadio()
    {
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        int groupValue = 1;
        using var focusNode2 = new FocusNode();
        _tester.PumpWidget(new CupertinoApp(home: new Center(child: new StatefulBuilder((_, setState) =>
        {
            CupertinoRadio<int> Radio(int value, bool autofocus = false, FocusNode? focusNode = null) => new(
                value: value,
                groupValue: groupValue,
                onChanged: newValue => setState(() => groupValue = newValue),
                autofocus: autofocus,
                focusNode: focusNode);
            return new SizedBox(
                width: 200,
                height: 100,
                child: new Row(children: [Radio(0, autofocus: true), Radio(1), Radio(2, focusNode: focusNode2)]));
        }))));
        _tester.PumpAndSettle();
        _tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        _tester.PumpAndSettle();
        // On web, radios don't respond to the enter key.
        Assert.Equal(0, groupValue);

        focusNode2.RequestFocus();
        _tester.PumpAndSettle();
        _tester.SendKeyEvent(LogicalKeyboardKey.Space);
        _tester.PumpAndSettle();
        Assert.Equal(2, groupValue);
        _tester.PumpWidget(new SizedBox());
    }

    // 'Radio default mouse cursor', 'Radio configures mouse cursor' and 'Mouse cursor resolves in
    // disabled/hovered/focused states'.
    [DebugOnlyFact]
    public void MouseCursor_ResolvesUnderARealMouse()
    {
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        using var focusNode = new FocusNode();
        WidgetStateMouseCursor stateful = WidgetStateMouseCursor.ResolveWith(states =>
            states.Contains(WidgetState.Disabled) ? SystemMouseCursors.Forbidden
            : states.Contains(WidgetState.Focused) ? SystemMouseCursors.Basic
            : SystemMouseCursors.Click);

        void PumpRadio(MouseCursor? cursor, bool enabled = true) => _tester.PumpWidget(new CupertinoApp(
            home: new Center(child: new CupertinoRadio<int>(
                value: 1,
                groupValue: 1,
                onChanged: enabled ? _ => { } : null,
                mouseCursor: cursor,
                focusNode: enabled ? focusNode : null))));

        PumpRadio(null);
        TestGesture gesture = _tester.CreateGesture(PointerDeviceKind.Mouse);
        gesture.AddPointer(_tester.GetCenter(FindRadio()));
        _tester.Pump();
        MouseCursor? Active() => RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer);
        Assert.Equal(SystemMouseCursors.Basic, Active());

        PumpRadio(SystemMouseCursors.Forbidden);
        _tester.Pump();
        Assert.Equal(SystemMouseCursors.Forbidden, Active());

        PumpRadio(stateful);
        _tester.Pump();
        Assert.Equal(SystemMouseCursors.Click, Active());

        focusNode.RequestFocus();
        _tester.Pump();
        Assert.Equal(SystemMouseCursors.Basic, Active());

        PumpRadio(stateful, enabled: false);
        _tester.Pump();
        Assert.Equal(SystemMouseCursors.Forbidden, Active());
        gesture.RemovePointer();
        _tester.PumpWidget(new SizedBox());
    }
}
