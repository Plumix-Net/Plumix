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

// Dart parity source: cupertino_ui/test/switch_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoSwitchUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Switch emits light haptic vibration on tap")]
    public void SwitchEmitsLightHapticVibrationOnTap()
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.IOS);
        using FrameworkDartTester tester = CreateTester();
        Key switchKey = new UniqueKey();
        bool value = false;

        List<MethodCall> log = [];

        var platformChannel = new MockMethodCallHandler(
            SystemChannels.Platform,
            methodCall =>
            {
                log.Add(methodCall);
                return null;
            });
        AddTearDown(platformChannel.Dispose);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new StatefulBuilder(builder: (_, setState) =>
            {
                return new Center(child: new CupertinoSwitch(
                    key: switchKey,
                    value: value,
                    dragStartBehavior: DragStartBehavior.Down,
                    onChanged: newValue =>
                    {
                        setState(() =>
                        {
                            value = newValue;
                        });
                    }));
            })));

        tester.Tap(Find.ByKey(switchKey));
        tester.Pump();

        Assert.Equal(1, log.Count);
        ExpectMethodCall("HapticFeedback.vibrate", "HapticFeedbackType.lightImpact", log.Single());
    }

    [Fact(DisplayName = "Switch renders correctly in dark mode")]
    public void SwitchRendersCorrectlyInDarkMode()
    {
        using FrameworkDartTester tester = CreateTester();
        Key switchKey = new UniqueKey();
        bool value = false;
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(PlatformBrightness: Brightness.Dark),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new StatefulBuilder(builder: (_, setState) =>
                {
                    return new Center(child: new RepaintBoundary(child: new CupertinoSwitch(
                        key: switchKey,
                        value: value,
                        dragStartBehavior: DragStartBehavior.Down,
                        onChanged: newValue =>
                        {
                            setState(() =>
                            {
                                value = newValue;
                            });
                        })));
                }))));

        tester.Tap(Find.ByKey(switchKey));
        Assert.True(value);

        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Switch can apply the ambient theme and be opted out")]
    public void SwitchCanApplyTheAmbientThemeAndBeOptedOut()
    {
        using FrameworkDartTester tester = CreateTester();
        Key switchKey = new UniqueKey();
        bool value = false;
        tester.PumpWidget(new CupertinoTheme(
            data: new CupertinoThemeData(primaryColor: new Color(0xFFFFC107), applyThemeToAll: true),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new StatefulBuilder(builder: (_, setState) =>
                {
                    return new Center(child: new RepaintBoundary(child: new Column(children: [
                        new CupertinoSwitch(
                            key: switchKey,
                            value: value,
                            dragStartBehavior: DragStartBehavior.Down,
                            applyTheme: true,
                            onChanged: newValue =>
                            {
                                setState(() =>
                                {
                                    value = newValue;
                                });
                            }),
                        new CupertinoSwitch(
                            value: value,
                            dragStartBehavior: DragStartBehavior.Down,
                            applyTheme: false,
                            onChanged: newValue =>
                            {
                                setState(() =>
                                {
                                    value = newValue;
                                });
                            })
                    ])));
                }))));

        tester.Tap(Find.ByKey(switchKey));
        Assert.True(value);

        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "CupertinoSwitch does not crash at zero area")]
    public void CupertinoSwitchDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: SizedBox.Shrink(child: new CupertinoSwitch(
            value: false,
            onChanged: _ => { })))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<CupertinoSwitch>()));
    }
}
