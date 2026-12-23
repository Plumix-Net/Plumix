using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/app_overrides_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class AppOverridesUpstreamDartParityTests
{
    [Fact(DisplayName = "WidgetsApp control test")]
    public void WidgetsAppControlTest()
    {
        using var tester = new FrameworkDartTester();
        PumpApp(tester);
        Finds.OneWidget(Find.ByType<WidgetsApp>());
        Finds.OneWidget(Find.ByType<Navigator>());
        Finds.Nothing(Find.ByType<PerformanceOverlay>());
        Finds.OneWidget(Find.ByType<CheckedModeBanner>());
    }

    [Fact(DisplayName = "showPerformanceOverlayOverride true")]
    public void ShowPerformanceOverlayOverrideTrue()
    {
        using var tester = new FrameworkDartTester();
        Assert.False(WidgetsApp.ShowPerformanceOverlayOverride);
        WidgetsApp.ShowPerformanceOverlayOverride = true;
        PumpApp(tester);
        Finds.OneWidget(Find.ByType<WidgetsApp>());
        Finds.OneWidget(Find.ByType<Navigator>());
        Finds.OneWidget(Find.ByType<PerformanceOverlay>());
        Finds.OneWidget(Find.ByType<CheckedModeBanner>());
        WidgetsApp.ShowPerformanceOverlayOverride = false;
    }

    [Fact(DisplayName = "showPerformanceOverlayOverride false")]
    public void ShowPerformanceOverlayOverrideFalse()
    {
        using var tester = new FrameworkDartTester();
        WidgetsApp.ShowPerformanceOverlayOverride = true;
        Assert.True(WidgetsApp.ShowPerformanceOverlayOverride);
        WidgetsApp.ShowPerformanceOverlayOverride = false;
        PumpApp(tester);
        Finds.OneWidget(Find.ByType<WidgetsApp>());
        Finds.OneWidget(Find.ByType<Navigator>());
        Finds.Nothing(Find.ByType<PerformanceOverlay>());
        Finds.OneWidget(Find.ByType<CheckedModeBanner>());
    }

    [Fact(DisplayName = "debugAllowBannerOverride false")]
    public void DebugAllowBannerOverrideFalse()
    {
        using var tester = new FrameworkDartTester();
        Assert.False(WidgetsApp.ShowPerformanceOverlayOverride);
        Assert.True(WidgetsApp.DebugAllowBannerOverride);
        WidgetsApp.DebugAllowBannerOverride = false;
        PumpApp(tester);
        Finds.OneWidget(Find.ByType<WidgetsApp>());
        Finds.OneWidget(Find.ByType<Navigator>());
        Finds.Nothing(Find.ByType<PerformanceOverlay>());
        Finds.Nothing(Find.ByType<CheckedModeBanner>());
        WidgetsApp.DebugAllowBannerOverride = true;
    }

    [Fact(DisplayName = "debugAllowBannerOverride true")]
    public void DebugAllowBannerOverrideTrue()
    {
        using var tester = new FrameworkDartTester();
        WidgetsApp.DebugAllowBannerOverride = false;
        Assert.False(WidgetsApp.ShowPerformanceOverlayOverride);
        Assert.False(WidgetsApp.DebugAllowBannerOverride);
        WidgetsApp.DebugAllowBannerOverride = true;
        PumpApp(tester);
        Finds.OneWidget(Find.ByType<WidgetsApp>());
        Finds.OneWidget(Find.ByType<Navigator>());
        Finds.Nothing(Find.ByType<PerformanceOverlay>());
        Finds.OneWidget(Find.ByType<CheckedModeBanner>());
    }

    private static void PumpApp(FrameworkDartTester tester)
    {
        tester.PumpWidget(new WidgetsApp(
            color: new Color(0xFF333333),
            onGenerateRoute: settings => new TestRoute(settings: settings, child: new Container())));
    }
}
