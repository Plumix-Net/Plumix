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

// Dart parity source: material_ui/test/flexible_space_bar_stretch_mode_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class FlexibleSpaceBarStretchModeUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "FlexibleSpaceBar stretch mode default zoomBackground")]
    public void FlexibleSpaceBarStretchModeDefaultZoomBackground()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new CustomScrollView(
            physics: new BouncingScrollPhysics(),
            key: BlockKey,
            slivers: [
                new SliverAppBar(
                    expandedHeight: ExpandedAppbarHeight,
                    pinned: true,
                    stretch: true,
                    flexibleSpace: new FlexibleSpaceBar(background: new Container(key: FinderKey))),
                new SliverToBoxAdapter(child: new Container(height: 10000.0))
            ]))));

        // Scrolling up into the overscroll area causes the appBar to expand in size.
        // This overscroll effect enlarges the background in step with the appbar.
        Finder appbarContainer = Find.ByKey(FinderKey);
        Size sizeBeforeScroll = tester.GetSize(appbarContainer);
        SlowDrag(tester, BlockKey, new Offset(0.0, 100.0));
        Size sizeAfterScroll = tester.GetSize(appbarContainer);

        Assert.True(sizeBeforeScroll.Height < sizeAfterScroll.Height);
    }

    [Fact(DisplayName = "FlexibleSpaceBar stretch mode blurBackground")]
    public void FlexibleSpaceBarStretchModeBlurBackground()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(body: new CustomScrollView(
                physics: new BouncingScrollPhysics(),
                key: BlockKey,
                slivers: [
                    new SliverAppBar(
                        expandedHeight: ExpandedAppbarHeight,
                        pinned: true,
                        stretch: true,
                        flexibleSpace: new RepaintBoundary(child: new FlexibleSpaceBar(
                            stretchModes: [StretchMode.BlurBackground],
                            background: new Row(children: [
                                new Expanded(child: new Container(color: MaterialColors.Red)),
                                new Expanded(child: new Container(color: MaterialColors.Blue))
                            ])))),
                    new SliverToBoxAdapter(child: new Container(height: 10000.0))
                ]))));

        // Scrolling up into the overscroll area causes the background to blur.
        SlowDrag(tester, BlockKey, new Offset(0.0, 100.0));
        // golden: matchesGoldenFile('flexible_space_bar_stretch_mode.blur_background.png')
    }

    [Fact(DisplayName = "FlexibleSpaceBar stretch mode fadeTitle")]
    public void FlexibleSpaceBarStretchModeFadeTitle()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new CustomScrollView(
            physics: new BouncingScrollPhysics(),
            key: BlockKey,
            slivers: [
                new SliverAppBar(
                    expandedHeight: ExpandedAppbarHeight,
                    pinned: true,
                    stretch: true,
                    flexibleSpace: new FlexibleSpaceBar(
                        stretchModes: [StretchMode.FadeTitle],
                        title: new Text("Title", key: FinderKey))),
                new SliverToBoxAdapter(child: new Container(height: 10000.0))
            ]))));
        SlowDrag(tester, BlockKey, new Offset(0.0, 10.0));
        Opacity opacityWidget = tester.Widget<Opacity>(Find.Ancestor(
            of: Find.Text("Title"),
            matching: Find.ByType<Opacity>()).First);
        Assert.Equal(1, (int)Math.Round(opacityWidget.Value));
        SlowDrag(tester, BlockKey, new Offset(0.0, 100.0));
        opacityWidget = tester.Widget<Opacity>(Find.Ancestor(
            of: Find.Text("Title"),
            matching: Find.ByType<Opacity>()).First);
        Assert.Equal(0.0, opacityWidget.Value);
    }

    [Fact(DisplayName = "FlexibleSpaceBar stretch mode ignored for non-overscroll physics")]
    public void FlexibleSpaceBarStretchModeIgnoredForNonOverscrollPhysics()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new CustomScrollView(
            physics: new ClampingScrollPhysics(),
            key: BlockKey,
            slivers: [
                new SliverAppBar(
                    expandedHeight: ExpandedAppbarHeight,
                    stretch: true,
                    pinned: true,
                    flexibleSpace: new FlexibleSpaceBar(
                        stretchModes: [StretchMode.BlurBackground],
                        background: new Container(key: FinderKey))),
                new SliverToBoxAdapter(child: new Container(height: 10000.0))
            ]))));

        Finder appbarContainer = Find.ByKey(FinderKey);
        Size sizeBeforeScroll = tester.GetSize(appbarContainer);
        SlowDrag(tester, BlockKey, new Offset(0.0, 100.0));
        Size sizeAfterScroll = tester.GetSize(appbarContainer);

        Assert.Equal(sizeAfterScroll.Height, sizeBeforeScroll.Height);
    }

    private static readonly Key BlockKey = new UniqueKey();

    private static readonly double ExpandedAppbarHeight = 250.0;

    private static readonly Key FinderKey = new UniqueKey();

    private static void SlowDrag(FrameworkDartTester tester, Key widget, Offset offset)
    {
        Offset target = tester.GetCenter(Find.ByKey(widget));
        TestGesture gesture = tester.StartGesture(target, PointerDeviceKind.Touch);
        gesture.MoveBy(offset);
        tester.Pump(Ms(10));
        gesture.Up();
    }
}
