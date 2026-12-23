using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/flexible_space_bar_collapse_mode_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class FlexibleSpaceBarCollapseModeUpstreamDartParityTests : UpstreamDartTestBase
{
    [Theory(DisplayName = "FlexibleSpaceBar collapse mode none")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void FlexibleSpaceBarCollapseModeNone(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(platform: PlatformDefaults.DebugTargetPlatformOverride),
            home: new Scaffold(body: new CustomScrollView(
                key: BlockKey,
                slivers: [
                    new SliverAppBar(
                        expandedHeight: ExpandedAppbarHeight,
                        pinned: true,
                        flexibleSpace: new FlexibleSpaceBar(
                            background: new Container(key: AppbarContainerKey),
                            collapseMode: CollapseMode.None)),
                    new SliverToBoxAdapter(child: new Container(height: 10000.0))
                ]))));

        Finder appbarContainer = Find.ByKey(AppbarContainerKey);
        Offset topBeforeScroll = tester.GetTopLeft(appbarContainer);
        SlowDrag(tester, BlockKey, new Offset(0.0, -100.0));
        Offset topAfterScroll = tester.GetTopLeft(appbarContainer);

        Assert.Equal(0.0, topBeforeScroll.Dy);
        Assert.Equal(0.0, topAfterScroll.Dy);
    }

    [Theory(DisplayName = "FlexibleSpaceBar collapse mode pin")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void FlexibleSpaceBarCollapseModePin(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(platform: PlatformDefaults.DebugTargetPlatformOverride),
            home: new Scaffold(body: new CustomScrollView(
                key: BlockKey,
                slivers: [
                    new SliverAppBar(
                        expandedHeight: ExpandedAppbarHeight,
                        pinned: true,
                        flexibleSpace: new FlexibleSpaceBar(
                            background: new Container(key: AppbarContainerKey),
                            collapseMode: CollapseMode.Pin)),
                    new SliverToBoxAdapter(child: new Container(height: 10000.0))
                ]))));

        Finder appbarContainer = Find.ByKey(AppbarContainerKey);
        Offset topBeforeScroll = tester.GetTopLeft(appbarContainer);
        SlowDrag(tester, BlockKey, new Offset(0.0, -100.0));
        Offset topAfterScroll = tester.GetTopLeft(appbarContainer);

        Assert.Equal(0.0, topBeforeScroll.Dy);
        Assert.Equal(-100.0, topAfterScroll.Dy);
    }

    [Theory(DisplayName = "FlexibleSpaceBar collapse mode parallax")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void FlexibleSpaceBarCollapseModeParallax(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(platform: PlatformDefaults.DebugTargetPlatformOverride),
            home: new Scaffold(body: new CustomScrollView(
                key: BlockKey,
                slivers: [
                    new SliverAppBar(
                        expandedHeight: ExpandedAppbarHeight,
                        pinned: true,
                        flexibleSpace: new FlexibleSpaceBar(background: new Container(key: AppbarContainerKey))),
                    new SliverToBoxAdapter(child: new Container(height: 10000.0))
                ]))));

        Finder appbarContainer = Find.ByKey(AppbarContainerKey);
        Offset topBeforeScroll = tester.GetTopLeft(appbarContainer);
        SlowDrag(tester, BlockKey, new Offset(0.0, -100.0));
        Offset topAfterScroll = tester.GetTopLeft(appbarContainer);

        Assert.Equal(0.0, topBeforeScroll.Dy);
        Assert.True(topAfterScroll.Dy < 10.0);
        Assert.True(topAfterScroll.Dy > -50.0);
    }

    private static readonly Key BlockKey = new UniqueKey();

    private static readonly double ExpandedAppbarHeight = 250.0;

    private static readonly Key AppbarContainerKey = new UniqueKey();

    private static void SlowDrag(FrameworkDartTester tester, Key widget, Offset offset)
    {
        Offset target = tester.GetCenter(Find.ByKey(widget));
        TestGesture gesture = tester.StartGesture(target, PointerDeviceKind.Touch);
        gesture.MoveBy(offset);
        tester.Pump(Ms(10));
        gesture.Up();
    }
}
