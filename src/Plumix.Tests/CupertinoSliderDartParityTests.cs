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
}
