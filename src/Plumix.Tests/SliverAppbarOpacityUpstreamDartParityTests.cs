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

// Dart parity source: material_ui/test/sliver_appbar_opacity_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class SliverAppbarOpacityUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "!pinned && !floating && !bottom ==> fade opacity")]
    public void PinnedFloatingBottomFadeOpacity()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        AddTearDown(controller.Dispose);
        tester.PumpWidget(new TestWidget(pinned: false, floating: false, bottom: false, controller: controller));

        RenderParagraph render = tester.RenderObject<RenderParagraph>(Find.Text("Hallo Welt!!1"));
        Assert.Equal(1.0, render.Text.Style!.Color!.Opacity);

        controller.JumpTo(200.0);
        tester.PumpAndSettle();
        Assert.Equal(0.0, render.Text.Style!.Color!.Opacity);
    }

    [Fact(DisplayName = "a11y mode ===> 1.0 opacity")]
    public void A11yMode10Opacity()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        AddTearDown(controller.Dispose);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(AccessibleNavigation: true),
            child: new TestWidget(pinned: false, floating: false, bottom: false, controller: controller)));

        RenderParagraph render = tester.RenderObject<RenderParagraph>(Find.Text("Hallo Welt!!1"));
        Assert.Equal(1.0, render.Text.Style!.Color!.Opacity);

        controller.JumpTo(100.0);
        tester.PumpAndSettle();
        Assert.Equal(1.0, render.Text.Style!.Color!.Opacity);
    }

    [Fact(DisplayName = "turn on/off a11y mode to change opacity")]
    public void TurnOnOffA11yModeToChangeOpacity()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        AddTearDown(controller.Dispose);

        With(tester.PlatformDispatcher, it =>
        {
            it.TextScaleFactorTestValue = 123;
            it.PlatformBrightnessTestValue = Brightness.Dark;
            it.AccessibilityFeaturesTestValue = new FakeAccessibilityFeatures();
        });

        tester.PumpWidget(new TestWidget(pinned: false, floating: false, bottom: false, controller: controller));

        // AccessibleNavigation is off
        RenderParagraph render = tester.RenderObject<RenderParagraph>(Find.Text("Hallo Welt!!1"));
        controller.JumpTo(100.0);
        tester.PumpAndSettle();
        Assert.True(render.Text.Style!.Color!.Opacity < 1.0);

        // Turn on accessibleNavigation
        tester.PlatformDispatcher.AccessibilityFeaturesTestValue = new FakeAccessibilityFeatures(
            accessibleNavigation: true);
        tester.PumpAndSettle();
        Assert.Equal(1.0, render.Text.Style!.Color!.Opacity);

        // Turn off accessibleNavigation
        tester.PlatformDispatcher.AccessibilityFeaturesTestValue = new FakeAccessibilityFeatures();
        tester.PumpAndSettle();
        Assert.True(render.Text.Style!.Color!.Opacity < 1.0);
    }

    [Fact(DisplayName = "!pinned && !floating && bottom ==> fade opacity")]
    public void PinnedFloatingBottomFadeOpacity2()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        AddTearDown(controller.Dispose);
        tester.PumpWidget(new TestWidget(pinned: false, floating: false, bottom: true, controller: controller));

        RenderParagraph render = tester.RenderObject<RenderParagraph>(Find.Text("Hallo Welt!!1"));
        Assert.Equal(1.0, render.Text.Style!.Color!.Opacity);

        controller.JumpTo(200.0);
        tester.PumpAndSettle();
        Assert.Equal(0.0, render.Text.Style!.Color!.Opacity);
    }

    [Fact(DisplayName = "!pinned && floating && !bottom ==> fade opacity")]
    public void PinnedFloatingBottomFadeOpacity3()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        AddTearDown(controller.Dispose);
        tester.PumpWidget(new TestWidget(pinned: false, floating: true, bottom: false, controller: controller));

        RenderParagraph render = tester.RenderObject<RenderParagraph>(Find.Text("Hallo Welt!!1"));
        Assert.Equal(1.0, render.Text.Style!.Color!.Opacity);

        controller.JumpTo(200.0);
        tester.PumpAndSettle();
        Assert.Equal(0.0, render.Text.Style!.Color!.Opacity);
    }

    [Fact(DisplayName = "!pinned && floating && bottom ==> fade opacity")]
    public void PinnedFloatingBottomFadeOpacity4()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        AddTearDown(controller.Dispose);
        tester.PumpWidget(new TestWidget(pinned: false, floating: true, bottom: true, controller: controller));

        RenderParagraph render = tester.RenderObject<RenderParagraph>(Find.Text("Hallo Welt!!1"));
        Assert.Equal(1.0, render.Text.Style!.Color!.Opacity);

        controller.JumpTo(200.0);
        tester.PumpAndSettle();
        Assert.Equal(0.0, render.Text.Style!.Color!.Opacity);
    }

    [Fact(DisplayName = "pinned && !floating && !bottom ==> 1.0 opacity")]
    public void PinnedFloatingBottom10Opacity()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        AddTearDown(controller.Dispose);
        tester.PumpWidget(new TestWidget(pinned: true, floating: false, bottom: false, controller: controller));

        RenderParagraph render = tester.RenderObject<RenderParagraph>(Find.Text("Hallo Welt!!1"));
        Assert.Equal(1.0, render.Text.Style!.Color!.Opacity);

        controller.JumpTo(200.0);
        tester.PumpAndSettle();
        Assert.Equal(1.0, render.Text.Style!.Color!.Opacity);
    }

    [Fact(DisplayName = "pinned && !floating && bottom ==> 1.0 opacity")]
    public void PinnedFloatingBottom10Opacity2()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        AddTearDown(controller.Dispose);
        tester.PumpWidget(new TestWidget(pinned: true, floating: false, bottom: true, controller: controller));

        RenderParagraph render = tester.RenderObject<RenderParagraph>(Find.Text("Hallo Welt!!1"));
        Assert.Equal(1.0, render.Text.Style!.Color!.Opacity);

        controller.JumpTo(200.0);
        tester.PumpAndSettle();
        Assert.Equal(1.0, render.Text.Style!.Color!.Opacity);
    }

    [Fact(DisplayName = "pinned && floating && !bottom ==> 1.0 opacity")]
    public void PinnedFloatingBottom10Opacity3()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/25000.
        var controller = new ScrollController();
        AddTearDown(controller.Dispose);
        tester.PumpWidget(new TestWidget(pinned: true, floating: true, bottom: false, controller: controller));

        RenderParagraph render = tester.RenderObject<RenderParagraph>(Find.Text("Hallo Welt!!1"));
        Assert.Equal(1.0, render.Text.Style!.Color!.Opacity);

        controller.JumpTo(200.0);
        tester.PumpAndSettle();
        Assert.Equal(1.0, render.Text.Style!.Color!.Opacity);
    }

    [Fact(DisplayName = "pinned && floating && bottom && extraToolbarHeight == 0.0 ==> fade opacity")]
    public void PinnedFloatingBottomExtraToolbarHeight00FadeOpacity()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/25993.
        var controller = new ScrollController();
        AddTearDown(controller.Dispose);
        tester.PumpWidget(new TestWidget(pinned: true, floating: true, bottom: true, controller: controller));

        RenderParagraph render = tester.RenderObject<RenderParagraph>(Find.Text("Hallo Welt!!1"));
        Assert.Equal(1.0, render.Text.Style!.Color!.Opacity);

        controller.JumpTo(200.0);
        tester.PumpAndSettle();
        Assert.Equal(0.0, render.Text.Style!.Color!.Opacity);
    }

    [Fact(DisplayName = "pinned && floating && bottom && extraToolbarHeight != 0.0 ==> 1.0 opacity")]
    public void PinnedFloatingBottomExtraToolbarHeight0010Opacity()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        AddTearDown(controller.Dispose);
        tester.PumpWidget(new TestWidget(
            pinned: true,
            floating: true,
            bottom: true,
            collapsedHeight: 100.0,
            controller: controller));

        RenderParagraph render = tester.RenderObject<RenderParagraph>(Find.Text("Hallo Welt!!1"));
        Assert.Equal(1.0, render.Text.Style!.Color!.Opacity);

        controller.JumpTo(200.0);
        tester.PumpAndSettle();
        Assert.Equal(1.0, render.Text.Style!.Color!.Opacity);
    }

    [Fact(DisplayName = "!pinned && !floating && !bottom && extraToolbarHeight != 0.0 ==> fade opacity")]
    public void PinnedFloatingBottomExtraToolbarHeight00FadeOpacity2()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        AddTearDown(controller.Dispose);
        double collapsedHeight = 100.0;
        tester.PumpWidget(new TestWidget(
            pinned: false,
            floating: false,
            bottom: false,
            controller: controller,
            collapsedHeight: collapsedHeight));

        RenderParagraph render = tester.RenderObject<RenderParagraph>(Find.Text("Hallo Welt!!1"));
        Assert.Equal(1.0, render.Text.Style!.Color!.Opacity);

        controller.JumpTo(collapsedHeight);
        tester.PumpAndSettle();
        Assert.Equal(0.0, render.Text.Style!.Color!.Opacity);
    }

    private sealed class TestWidget : StatelessWidget
    {
        public TestWidget(
            bool pinned,
            bool floating,
            bool bottom,
            ScrollController? controller = null,
            double? collapsedHeight = null)
        {
            Pinned = pinned;
            Floating = floating;
            Bottom = bottom;
            Controller = controller;
            CollapsedHeight = collapsedHeight;
        }

        public bool Pinned { get; }

        public bool Floating { get; }

        public bool Bottom { get; }

        public ScrollController? Controller { get; }

        public double? CollapsedHeight { get; }

        public override Widget Build(BuildContext context)
        {
            return new MaterialApp(home: new CustomScrollView(
                controller: Controller,
                slivers: [
                    new SliverAppBar(
                        pinned: Pinned,
                        floating: Floating,
                        expandedHeight: 120.0,
                        collapsedHeight: CollapsedHeight,
                        title: new Text("Hallo Welt!!1"),
                        bottom: !Bottom
                            ? null
                            : new PreferredSize(preferredSize: Size.FromHeight(35.0), child: new Container())),
                    SliverList.Builder(
                        itemCount: 20,
                        itemBuilder: (_, index) =>
                        {
                            return new SizedBox(height: 100.0, child: new Text($"Tile {index}"));
                        })
                ]));
        }
    }
}
