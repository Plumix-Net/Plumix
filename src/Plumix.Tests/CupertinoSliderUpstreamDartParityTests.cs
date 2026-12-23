using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartMatchers;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: cupertino_ui/test/slider_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoSliderUpstreamDartParityTests : UpstreamDartTestBase
{

    [Fact(DisplayName = "Slider emits haptic feedback when hitting edge")]
    public void SliderEmitsHapticFeedbackWhenHittingEdge()
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.IOS);
        using FrameworkDartTester tester = CreateTester();
        List<MethodCall> hapticLog = [];
        var platformChannel = new MockMethodCallHandler(
            SystemChannels.Platform,
            methodCall =>
            {
                hapticLog.Add(methodCall);
                return null;
            });
        AddTearDown(platformChannel.Dispose);

        Key sliderKey = new UniqueKey();
        double value = 0.0;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new StatefulBuilder(builder: (_, setState) =>
            {
                return new Center(child: new CupertinoSlider(
                    key: sliderKey,
                    value: value,
                    onChanged: newValue =>
                    {
                        setState(() =>
                        {
                            value = newValue;
                        });
                    }));
            })));

        // No haptic feedback should be emitted when the slider is created.
        Assert.Equal(0, hapticLog.Count);

        double unit = CupertinoThumbPainter.Radius;
        Offset topLeft = tester.GetTopLeft(Find.ByKey(sliderKey));
        Offset thumbCenter = topLeft + new Offset(unit, unit);
        var delta = new Offset(50.0, 0.0);
        tester.DragFrom(thumbCenter, delta);
        tester.Pump();

        thumbCenter += delta;

        // No haptic feedback should be emitted when the slider is moved.
        Assert.Equal(0, hapticLog.Count);

        // Move the slider to the end quickly.
        tester.TimedDragFrom(thumbCenter, new Offset(1000.0, 0.0), Ms(100));

        // Medium haptic feedback should be emitted when the slider is quickly moved to the end.
        Assert.Equal(1, hapticLog.Count);
        ExpectMethodCall("HapticFeedback.vibrate", "HapticFeedbackType.mediumImpact", hapticLog.Last());

        // Move the slider to the start slowly.
        thumbCenter = tester.GetTopRight(Find.ByKey(sliderKey)) - new Offset(unit, -unit);
        tester.TimedDragFrom(thumbCenter, -new Offset(thumbCenter.Dx - topLeft.Dx - unit * 2, 0), Ms(1100));

        Assert.Equal(0.0, value);

        // Selection click should be emitted when the slider is slowly moved to the start.
        Assert.Equal(2, hapticLog.Count);
        ExpectMethodCall("HapticFeedback.vibrate", "HapticFeedbackType.selectionClick", hapticLog.Last());
    }

    [Theory(DisplayName = "Slider does not emit haptic feedback on non-iOS platforms")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void SliderDoesNotEmitHapticFeedbackOnNonIOSPlatforms(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        List<MethodCall> hapticLog = [];
        var platformChannel = new MockMethodCallHandler(
            SystemChannels.Platform,
            methodCall =>
            {
                hapticLog.Add(methodCall);
                return null;
            });
        AddTearDown(platformChannel.Dispose);

        Key sliderKey = new UniqueKey();
        double value = 0.0;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new StatefulBuilder(builder: (_, setState) =>
            {
                return new Center(child: new CupertinoSlider(
                    key: sliderKey,
                    value: value,
                    onChanged: newValue =>
                    {
                        setState(() =>
                        {
                            value = newValue;
                        });
                    }));
            })));

        double unit = CupertinoThumbPainter.Radius;
        Offset topLeft = tester.GetTopLeft(Find.ByKey(sliderKey));
        Offset thumbCenter = topLeft + new Offset(unit, unit);

        // Move the slider to the end.
        tester.DragFrom(thumbCenter, new Offset(1000.0, 0.0));

        Assert.Equal(1.0, value);
        Assert.Equal(0, hapticLog.Count);
    }

    [Fact(DisplayName = "Slider respects themes")]
    public void SliderRespectsThemes()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoSlider(
            onChanged: _ => { },
            value: 0.5))));
        PaintAssert.Paints(
            Find.ByType<CupertinoSlider>(),
            PaintPattern.Paints
                .RRect(color: CupertinoColors.SystemBlue.Color));

        tester.PumpWidget(new CupertinoApp(
            theme: new CupertinoThemeData(brightness: Brightness.Dark),
            home: new Center(child: new CupertinoSlider(onChanged: _ => { }, value: 0.5))));

        PaintAssert.Paints(
            Find.ByType<CupertinoSlider>(),
            PaintPattern.Paints
                .RRect(color: CupertinoColors.SystemBlue.DarkColor));
    }

    [Fact(DisplayName = "Themes can be overridden")]
    public void ThemesCanBeOverridden()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(
            theme: new CupertinoThemeData(brightness: Brightness.Dark),
            home: new Center(child: new CupertinoSlider(
                activeColor: CupertinoColors.ActiveGreen,
                onChanged: _ => { },
                value: 0.5))));
        PaintAssert.Paints(
            Find.ByType<CupertinoSlider>(),
            PaintPattern.Paints
                .RRect(color: CupertinoColors.SystemGreen.DarkColor));
    }

    [Fact(DisplayName = "Themes can be overridden by dynamic colors")]
    public void ThemesCanBeOverriddenByDynamicColors()
    {
        using FrameworkDartTester tester = CreateTester();
        var activeColor = new CupertinoDynamicColor(
            color: new Color(0x00000001),
            darkColor: new Color(0x00000002),
            elevatedColor: new Color(0x00000003),
            highContrastColor: new Color(0x00000004),
            darkElevatedColor: new Color(0x00000005),
            darkHighContrastColor: new Color(0x00000006),
            highContrastElevatedColor: new Color(0x00000007),
            darkHighContrastElevatedColor: new Color(0x00000008));

        Widget WithTraits(Brightness brightness, CupertinoUserInterfaceLevelData level, bool highContrast)
        {
            return new CupertinoTheme(
                data: new CupertinoThemeData(brightness: brightness),
                child: new CupertinoUserInterfaceLevel(
                    data: level,
                    child: new MediaQuery(
                        data: new MediaQueryData(HighContrast: highContrast),
                        child: new Center(child: new CupertinoSlider(
                            activeColor: activeColor,
                            onChanged: _ => { },
                            value: 0.5)))));
        }

        tester.PumpWidget(new CupertinoApp(home: WithTraits(
            Brightness.Light,
            CupertinoUserInterfaceLevelData.Base,
            false)));
        PaintAssert.Paints(Find.ByType<CupertinoSlider>(), PaintPattern.Paints.RRect(color: activeColor.Color));

        tester.PumpWidget(new CupertinoApp(home: WithTraits(
            Brightness.Dark,
            CupertinoUserInterfaceLevelData.Base,
            false)));
        PaintAssert.Paints(Find.ByType<CupertinoSlider>(), PaintPattern.Paints.RRect(color: activeColor.DarkColor));

        tester.PumpWidget(new CupertinoApp(home: WithTraits(
            Brightness.Dark,
            CupertinoUserInterfaceLevelData.Elevated,
            false)));
        PaintAssert.Paints(
            Find.ByType<CupertinoSlider>(),
            PaintPattern.Paints
                .RRect(color: activeColor.DarkElevatedColor));

        tester.PumpWidget(new CupertinoApp(home: WithTraits(
            Brightness.Dark,
            CupertinoUserInterfaceLevelData.Base,
            true)));
        PaintAssert.Paints(
            Find.ByType<CupertinoSlider>(),
            PaintPattern.Paints
                .RRect(color: activeColor.DarkHighContrastColor));

        tester.PumpWidget(new CupertinoApp(home: WithTraits(
            Brightness.Dark,
            CupertinoUserInterfaceLevelData.Elevated,
            true)));
        PaintAssert.Paints(
            Find.ByType<CupertinoSlider>(),
            PaintPattern.Paints
                .RRect(color: activeColor.DarkHighContrastElevatedColor));

        tester.PumpWidget(new CupertinoApp(home: WithTraits(
            Brightness.Light,
            CupertinoUserInterfaceLevelData.Base,
            true)));
        PaintAssert.Paints(
            Find.ByType<CupertinoSlider>(),
            PaintPattern.Paints
                .RRect(color: activeColor.HighContrastColor));

        tester.PumpWidget(new CupertinoApp(home: WithTraits(
            Brightness.Light,
            CupertinoUserInterfaceLevelData.Elevated,
            false)));
        PaintAssert.Paints(
            Find.ByType<CupertinoSlider>(),
            PaintPattern.Paints
                .RRect(color: activeColor.ElevatedColor));

        tester.PumpWidget(new CupertinoApp(home: WithTraits(
            Brightness.Light,
            CupertinoUserInterfaceLevelData.Elevated,
            true)));
        PaintAssert.Paints(
            Find.ByType<CupertinoSlider>(),
            PaintPattern.Paints
                .RRect(color: activeColor.HighContrastElevatedColor));
    }

    [Fact(DisplayName = "track color is dynamic")]
    public void TrackColorIsDynamic()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(
            theme: new CupertinoThemeData(brightness: Brightness.Light),
            home: new Center(child: new CupertinoSlider(
                activeColor: CupertinoColors.ActiveGreen,
                onChanged: _ => { },
                value: 0))));

        PaintAssert.Paints(Find.ByType<CupertinoSlider>(), PaintPattern.Paints.RRect(color: KSystemFill.Color));

        PaintAssert.DoesNotPaint(
            Find.ByType<CupertinoSlider>(),
            PaintPattern.Paints
                .RRect(color: KSystemFill.DarkColor));

        tester.PumpWidget(new CupertinoApp(
            theme: new CupertinoThemeData(brightness: Brightness.Dark),
            home: new Center(child: new CupertinoSlider(
                activeColor: CupertinoColors.ActiveGreen,
                onChanged: _ => { },
                value: 0))));

        PaintAssert.Paints(Find.ByType<CupertinoSlider>(), PaintPattern.Paints.RRect(color: KSystemFill.DarkColor));

        PaintAssert.DoesNotPaint(Find.ByType<CupertinoSlider>(), PaintPattern.Paints.RRect(color: KSystemFill.Color));
    }

    private static readonly CupertinoDynamicColor KSystemFill = new(
        color: Color.FromARGB(51, 120, 120, 128),
        darkColor: Color.FromARGB(91, 120, 120, 128),
        highContrastColor: Color.FromARGB(71, 120, 120, 128),
        darkHighContrastColor: Color.FromARGB(112, 120, 120, 128),
        elevatedColor: Color.FromARGB(51, 120, 120, 128),
        darkElevatedColor: Color.FromARGB(91, 120, 120, 128),
        highContrastElevatedColor: Color.FromARGB(71, 120, 120, 128),
        darkHighContrastElevatedColor: Color.FromARGB(112, 120, 120, 128));
}
