// Dart parity source: cupertino_ui/lib/src/slider.dart; ports the cases of cupertino-ui-src/test/slider_test.dart
// that CupertinoSliderTests does not cover.

using Plumix.Cupertino;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoSliderDartParityTests : IDisposable
{
    private readonly FrameworkDartTester _tester;

    public CupertinoSliderDartParityTests()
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

    private static Finder FindSlider() => Find.ByType<CupertinoSlider>();

    private static Finder FindSliderRenderWidget() => Find.ByType<CupertinoSliderRenderWidget>();

    [Theory]
    [InlineData(Brightness.Light)]
    [InlineData(Brightness.Dark)]
    public void DisabledSlider_DimsAndRestoresItsAppearance(Brightness brightness)
    {
        bool enabled = true;
        double value = 0.5;
        StateSetter? updateState = null;
        _tester.PumpWidget(new CupertinoApp(
            theme: new CupertinoThemeData(brightness: brightness),
            home: new StatefulBuilder((_, setState) =>
            {
                updateState = setState;
                return new Center(
                    child: new CupertinoSlider(
                        value: value,
                        activeColor: CupertinoColors.SystemPurple,
                        thumbColor: CupertinoColors.SystemOrange,
                        onChanged: enabled ? newValue => value = newValue : null));
            })));

        Finder opacity = Find.Descendant(of: FindSlider(), matching: Find.ByType<Opacity>());
        Assert.Equal(1.0, _tester.Widget<Opacity>(opacity).Value);
        Size enabledSize = _tester.GetSize(FindSlider());
        RenderObject renderObject = _tester.RenderObject<RenderObject>(FindSliderRenderWidget());

        updateState!(() => enabled = false);
        _tester.Pump();
        Assert.Equal(0.5, _tester.Widget<Opacity>(opacity).Value);
        Assert.Same(renderObject, _tester.RenderObject<RenderObject>(FindSliderRenderWidget()));
        Assert.Equal(enabledSize, _tester.GetSize(FindSlider()));
        CupertinoSlider slider = _tester.Widget<CupertinoSlider>(FindSlider());
        Assert.Equal(CupertinoColors.SystemPurple, slider.ActiveColor);
        Assert.Equal(CupertinoColors.SystemOrange, slider.ThumbColor);
        _tester.DragFrom(_tester.GetCenter(FindSlider()), new Offset(50.0, 0.0));
        Assert.Equal(0.5, value);

        updateState(() => enabled = true);
        _tester.Pump();
        Assert.Equal(1.0, _tester.Widget<Opacity>(opacity).Value);
        Assert.Same(renderObject, _tester.RenderObject<RenderObject>(FindSliderRenderWidget()));
        _tester.DragFrom(_tester.GetCenter(FindSlider()), new Offset(50.0, 0.0));
        Assert.True(value > 0.5);
    }

    [Fact]
    public void Semantics_FollowTheValueAndTheEnabledState()
    {
        Widget Build(double value, bool enabled = true) => new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new CupertinoSlider(value: value, onChanged: enabled ? _ => { } : null)));

        void Expect(string value, string increased, string decreased) => SemanticsMatchers.ExpectSemantics(
            _tester.GetSemantics(FindSliderRenderWidget()),
            SemanticsMatchers.MatchesSemantics(
                isSlider: true,
                hasIncreaseAction: true,
                hasDecreaseAction: true,
                value: value,
                increasedValue: increased,
                decreasedValue: decreased,
                textDirection: TextDirection.Ltr));

        _tester.PumpWidget(Build(0.5));
        Expect("50%", "60%", "40%");
        _tester.PumpWidget(Build(0.6));
        Expect("60%", "70%", "50%");
        _tester.PumpWidget(Build(0.5, enabled: false));
        SemanticsMatchers.ExpectSemantics(
            _tester.GetSemantics(FindSliderRenderWidget()),
            SemanticsMatchers.MatchesSemantics(isSlider: true));
    }

    // dart:ui's lerpDouble is exact at both ends, which the edge haptics and `onChanged` rely on.
    [Fact]
    public void DraggingToTheEnd_ReportsExactlyTheMaximum()
    {
        const double min = 0.1;
        const double max = 0.7;
        double value = min;
        _tester.PumpWidget(new CupertinoApp(
            home: new StatefulBuilder((_, setState) => new Center(
                child: new CupertinoSlider(
                    value: value,
                    min: min,
                    max: max,
                    onChanged: newValue => setState(() => value = newValue))))));
        _tester.DragFrom(
            _tester.GetTopLeft(FindSlider()) + new Offset(22.0, 22.0),
            new Offset(400.0, 0.0));
        _tester.PumpAndSettle();
        Assert.Equal(max, value);
        _tester.PumpWidget(new SizedBox());
    }

    // 'Slider does not move when tapped (LTR)/(RTL)', 'Slider moves when dragged (LTR)/(RTL)', 'Slider calls
    // onChangeStart/onChangeEnd once'.
    [Theory]
    [InlineData(TextDirection.Ltr)]
    [InlineData(TextDirection.Rtl)]
    public void TapDoesNotMoveIt_ADragDoes(TextDirection textDirection)
    {
        double value = 0.0;
        List<double> starts = [];
        List<double> ends = [];
        _tester.PumpWidget(new CupertinoApp(home: new Directionality(
            textDirection,
            new StatefulBuilder((_, setState) => new Center(child: new CupertinoSlider(
                value: value,
                onChanged: newValue => setState(() => value = newValue),
                onChangeStart: starts.Add,
                onChangeEnd: ends.Add))))));
        _tester.Tap(FindSlider());
        Assert.Equal(0.0, value);
        _tester.Pump();
        Assert.Equal(0, SchedulerBinding.Instance.TransientCallbackCount);
        starts.Clear();
        ends.Clear();

        const double unit = CupertinoThumbPainter.Radius;
        const double delta = 3.0 * unit;
        Rect rect = _tester.GetRect(FindSlider());
        if (textDirection == TextDirection.Ltr)
        {
            _tester.DragFrom(rect.TopLeft + new Offset(unit, unit), new Offset(delta, 0));
        }
        else
        {
            _tester.DragFrom(rect.BottomRight - new Offset(unit, unit), new Offset(-delta, 0));
        }

        double finalValue = delta / (rect.Width - 2.0 * (8.0 + unit));
        Assert.Equal(finalValue, value, 1e-10);
        Assert.Equal([0.0], starts);
        Assert.Equal([value], ends);
        _tester.Pump();
        // No animation should start.
        Assert.Equal(0, SchedulerBinding.Instance.TransientCallbackCount);
        _tester.PumpWidget(new SizedBox());
    }

    // 'Hovering over Cupertino slider thumb updates cursor to clickable on Web'.
    [DebugOnlyFact]
    public void HoveringTheThumb_KeepsTheBasicCursor()
    {
        _tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoSlider(
            value: 0.0,
            onChanged: _ => { }))));
        TestGesture gesture = _tester.CreateGesture(PointerDeviceKind.Mouse);
        gesture.AddPointer(new Offset(10, 10));
        _tester.PumpAndSettle();
        MouseCursor? Active() => RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer);
        Assert.Equal(SystemMouseCursors.Basic, Active());
        gesture.MoveTo(_tester.GetTopLeft(FindSlider()) + new Offset(15, 0));
        _tester.PumpAndSettle();
        Assert.Equal(SystemMouseCursors.Basic, Active());
        gesture.RemovePointer();
        _tester.PumpWidget(new SizedBox());
    }
}
