using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/sliver_fill_remaining_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SliverFillRemainingDartParityTests
{
    [Theory(DisplayName = "SliverFillRemaining stretches over the whole overscroll")]
    [InlineData(true, 200.0)]
    [InlineData(false, 50.0)]
    public void FillOverscroll_StretchesOverTheWholeOverscroll(bool withSibling, double overscroll)
    {
        using IDisposable variant = TargetPlatformVariant.Override(TargetPlatform.IOS);
        using var tester = new FrameworkDartTester();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        Key key = new ValueKey<string>("fill");
        Widget fill = new SliverFillRemaining(
            hasScrollBody: false,
            fillOverscroll: true,
            child: SizedBox.Expand(child: new ColoredBox(key: key, color: DebugRed)));
        List<Widget> slivers = withSibling ? [sliverBox, fill] : [fill];
        double top = withSibling ? 150.0 : 0.0;

        tester.PumpWidget(Boilerplate(slivers, controller: controller));
        Assert.Equal(Rect.FromLTRB(0.0, top, 800.0, 600.0), tester.GetRect(Find.ByKey(key)));

        controller.JumpTo(overscroll);
        tester.Pump();
        Rect rect = tester.GetRect(Find.ByKey(key));
        Assert.Equal(600.0, rect.Bottom);
        Assert.Equal(650.0, rect.Height);

        controller.JumpTo(0.0);
        tester.Pump();
        Assert.Equal(Rect.FromLTRB(0.0, top, 800.0, 600.0), tester.GetRect(Find.ByKey(key)));
    }

    private static readonly Color DebugRed = new Color(0xFFFF0000);

    private readonly Widget sliverBox = new SliverToBoxAdapter(child: new Container(
        color: DebugRed,
        height: 150.0,
        width: 150.0));

    private static Widget Boilerplate(
        List<Widget> slivers,
        ScrollController? controller = null,
        Axis scrollDirection = Axis.Vertical)
    {
        return new TestWidgetsApp(home: new CustomScrollView(
            scrollDirection: scrollDirection,
            slivers: slivers,
            controller: controller));
    }

    [Fact(DisplayName = "SliverFillRemaining hasScrollBody: true, default no siblings")]
    public void NoSiblings()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                controller: controller,
                slivers: [new SliverFillRemaining(child: new Container())])));
        Assert.Equal(600.0, tester.RenderObject<RenderBox>(Find.ByType<Container>()).Size.Height);

        controller.JumpTo(50.0);
        tester.Pump();
        Assert.Equal(600.0, tester.RenderObject<RenderBox>(Find.ByType<Container>()).Size.Height);

        controller.JumpTo(-100.0);
        tester.Pump();
        Assert.Equal(600.0, tester.RenderObject<RenderBox>(Find.ByType<Container>()).Size.Height);

        controller.JumpTo(0.0);
        tester.Pump();
        Assert.Equal(600.0, tester.RenderObject<RenderBox>(Find.ByType<Container>()).Size.Height);
    }

    [Fact(DisplayName = "SliverFillRemaining hasScrollBody: true, default one sibling")]
    public void OneSibling()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                controller: controller,
                slivers:
                [
                    new SliverToBoxAdapter(child: new SizedBox(height: 100.0)),
                    new SliverFillRemaining(child: new Container()),
                ])));
        Assert.Equal(500.0, tester.RenderObject<RenderBox>(Find.ByType<Container>()).Size.Height);

        controller.JumpTo(50.0);
        tester.Pump();
        Assert.Equal(550.0, tester.RenderObject<RenderBox>(Find.ByType<Container>()).Size.Height);

        controller.JumpTo(-100.0);
        tester.Pump();
        Assert.Equal(400.0, tester.RenderObject<RenderBox>(Find.ByType<Container>()).Size.Height);

        controller.JumpTo(0.0);
        tester.Pump();
        Assert.Equal(500.0, tester.RenderObject<RenderBox>(Find.ByType<Container>()).Size.Height);
    }

    [Fact(DisplayName = "SliverFillRemaining hasScrollBody: true, default scrolls beyond viewportMainAxisExtent")]
    public void ScrollsBeyondViewportMainAxisExtent()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        Key fillKey = new ValueKey<string>("fill");
        List<Widget> slivers =
        [
            sliverBox,
            new SliverFillRemaining(child: new ColoredBox(key: fillKey, color: DebugRed)),
        ];
        tester.PumpWidget(Boilerplate(slivers, controller: controller));
        Assert.Equal(0.0, controller.Offset);
        Finds.OneWidget(Find.ByType<Container>());
        Finds.OneWidget(Find.ByKey(fillKey));
        controller.JumpTo(150.0);
        tester.PumpAndSettle();
        Assert.Equal(150.0, controller.Offset);
        Finds.Nothing(Find.ByType<Container>());
        Finds.OneWidget(Find.ByKey(fillKey));
    }

    [Fact(DisplayName = "SliverFillRemaining hasScrollBody: true, default has correct semantics when within viewport")]
    public void WithinViewport()
    {
        using var tester = new FrameworkDartTester();
        // Viewport is 800x600
        const double viewportHeight = 600.0;
        const double cacheExtent = 250.0;
        SemanticsHandle handle = tester.EnsureSemantics();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                cacheExtent: cacheExtent,
                slivers:
                [
                    new SliverToBoxAdapter(child: new Container(
                        color: DebugRed,
                        height: viewportHeight - 100.0,
                        width: 150.0)),
                    new SliverFillRemaining(child: new SizedBox(
                        height: 100.0,
                        child: new Text("Text in SliverFillRemaining"))),
                ])));

        // When SliverFillRemaining is within the viewport, semantic nodes for
        // it are created.
        SemanticsFinder textInSliverFillRemaining = Find.Semantics.ByLabel("Text in SliverFillRemaining");
        Finds.OneWidget(textInSliverFillRemaining);
        SemanticsMatchers.ExpectSemantics(
            textInSliverFillRemaining,
            SemanticsMatchers.ContainsSemantics(isHidden: false));
        handle.Dispose();
    }

    [Fact(DisplayName =
        "SliverFillRemaining hasScrollBody: true, default has correct semantics when outside of viewport "
        + "but within cache extent")]
    public void OutsideOfViewportButWithinCacheExtent()
    {
        using var tester = new FrameworkDartTester();
        // Viewport is 800x600
        const double viewportHeight = 600.0;
        const double cacheExtent = 250.0;
        SemanticsHandle handle = tester.EnsureSemantics();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                cacheExtent: cacheExtent,
                slivers:
                [
                    new SliverToBoxAdapter(child: new Container(color: DebugRed, height: viewportHeight, width: 150.0)),
                    new SliverFillRemaining(child: new SizedBox(
                        height: 100.0,
                        child: new Text("Text in SliverFillRemaining"))),
                ])));

        // When SliverFillRemaining is not in viewport, but is within
        // cacheExtent, hidden semantic nodes for it are created.
        SemanticsFinder textInSliverFillRemaining = Find.Semantics.ByLabel("Text in SliverFillRemaining");
        Finds.OneWidget(textInSliverFillRemaining);
        SemanticsMatchers.ExpectSemantics(
            textInSliverFillRemaining,
            SemanticsMatchers.ContainsSemantics(isHidden: true));
        handle.Dispose();
    }

    [Fact(DisplayName =
        "SliverFillRemaining hasScrollBody: true, default has correct semantics when outside of viewport "
        + "and not within cache extent")]
    public void OutsideOfViewportAndNotWithinCacheExtent()
    {
        using var tester = new FrameworkDartTester();
        // Viewport is 800x600
        const double viewportHeight = 600.0;
        const double cacheExtent = 250.0;
        SemanticsHandle handle = tester.EnsureSemantics();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                cacheExtent: cacheExtent,
                slivers:
                [
                    new SliverToBoxAdapter(child: new Container(
                        color: DebugRed,
                        height: viewportHeight + cacheExtent,
                        width: 150.0)),
                    new SliverFillRemaining(child: new SizedBox(
                        height: 100.0,
                        child: new Text("Text in SliverFillRemaining"))),
                ])));

        // When SliverFillRemaining is not in viewport and not within
        // cacheExtent, semantic nodes are not created.
        SemanticsFinder textInSliverFillRemaining = Find.Semantics.ByLabel("Text in SliverFillRemaining");
        Finds.Nothing(textInSliverFillRemaining);
        handle.Dispose();
    }

    [Fact(DisplayName = "SliverFillRemaining hasScrollBody: false does not extend past viewportMainAxisExtent")]
    public void DoesNotExtendPastViewportMainAxisExtent()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        Key fillKey = new ValueKey<string>("fill");
        List<Widget> slivers =
        [
            sliverBox,
            new SliverFillRemaining(hasScrollBody: false, child: new ColoredBox(key: fillKey, color: DebugRed)),
        ];

        tester.PumpWidget(Boilerplate(slivers, controller: controller));
        Assert.Equal(0.0, controller.Offset);
        Finds.OneWidget(Find.ByType<Container>());
        Finds.OneWidget(Find.ByKey(fillKey));
        controller.JumpTo(150.0);
        tester.PumpAndSettle();
        Assert.Equal(0.0, controller.Offset);
        Finds.OneWidget(Find.ByType<Container>());
        Finds.OneWidget(Find.ByKey(fillKey));
    }

    [Fact(DisplayName = "SliverFillRemaining hasScrollBody: false child without size is sized by extent")]
    public void ChildWithoutSizeIsSizedByExtent()
    {
        using var tester = new FrameworkDartTester();
        Key fillKey = new ValueKey<string>("fill");
        List<Widget> slivers =
        [
            sliverBox,
            new SliverFillRemaining(hasScrollBody: false, child: new ColoredBox(key: fillKey, color: DebugRed)),
        ];

        tester.PumpWidget(Boilerplate(slivers));
        RenderBox box = tester.RenderObject<RenderBox>(Find.ByKey(fillKey));
        Assert.Equal(450.0, box.Size.Height);

        tester.PumpWidget(Boilerplate(slivers, scrollDirection: Axis.Horizontal));
        box = tester.RenderObject<RenderBox>(Find.ByKey(fillKey));
        Assert.Equal(650.0, box.Size.Width);
    }

    [Fact(DisplayName = "SliverFillRemaining hasScrollBody: false child with smaller size is sized by extent")]
    public void ChildWithSmallerSizeIsSizedByExtent()
    {
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<State>(null);
        List<Widget> slivers =
        [
            sliverBox,
            new SliverFillRemaining(
                hasScrollBody: false,
                child: new ColoredBox(
                    key: key,
                    color: DebugRed,
                    child: new Align(
                        alignment: Alignment.BottomCenter,
                        child: SizedTestButton(child: new Text("bottomCenter button"), onPressed: () => { })))),
        ];
        tester.PumpWidget(Boilerplate(slivers));
        Assert.Equal(450.0, tester.RenderObject<RenderBox>(Find.ByKey(key)).Size.Height);

        // Also check that the button alignment is true to expectations
        Finder button = Find.ByType<TestButton>();
        Assert.Equal(600.0, tester.GetBottomLeft(button).Dy);
        Assert.Equal(400.0, tester.GetCenter(button).Dx);

        // Check Axis.horizontal
        tester.PumpWidget(Boilerplate(slivers, scrollDirection: Axis.Horizontal));
        Assert.Equal(650.0, tester.RenderObject<RenderBox>(Find.ByKey(key)).Size.Width);
    }

    [Fact(DisplayName = "SliverFillRemaining hasScrollBody: false extent is overridden by child with larger size")]
    public void ExtentIsOverriddenByChildWithLargerSize()
    {
        using var tester = new FrameworkDartTester();
        List<Widget> slivers =
        [
            sliverBox,
            new SliverFillRemaining(
                hasScrollBody: false,
                child: new Container(color: DebugRed, height: 600.0, width: 1000.0)),
        ];
        tester.PumpWidget(Boilerplate(slivers));
        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<Container>().Last);
        Assert.Equal(600.0, box.Size.Height);

        tester.PumpWidget(Boilerplate(slivers, scrollDirection: Axis.Horizontal));
        box = tester.RenderObject<RenderBox>(Find.ByType<Container>().Last);
        Assert.Equal(1000.0, box.Size.Width);
    }

    [Fact(DisplayName =
        "SliverFillRemaining hasScrollBody: false extent is overridden by child size if "
        + "precedingScrollExtent > viewportMainAxisExtent")]
    public void ExtentIsOverriddenByChildSizeIfPrecedingScrollExtentViewportMainAxisExtent()
    {
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<State>(null);
        List<Widget> slivers =
        [
            SliverFixedExtentList.Builder(
                itemExtent: 150.0,
                itemCount: 5,
                itemBuilder: (context, index) => new ColoredBox(color: DebugRed)),
            new SliverFillRemaining(
                hasScrollBody: false,
                child: new ColoredBox(
                    key: key,
                    color: DebugRed,
                    child: new Align(child: new Padding(
                        insets: EdgeInsets.All(50.0),
                        child: SizedTestButton(child: new Text("center button"), onPressed: () => { }))))),
        ];
        tester.PumpWidget(Boilerplate(slivers));
        tester.Drag(Find.ByType<Scrollable>(), new Offset(0.0, -750.0));
        tester.Pump();
        Assert.Equal(148.0, tester.RenderObject<RenderBox>(Find.ByKey(key)).Size.Height);

        // Also check that the button alignment is true to expectations
        Finder button = Find.ByType<TestButton>();
        Assert.Equal(550.0, tester.GetBottomLeft(button).Dy);
        Assert.Equal(400.0, tester.GetCenter(button).Dx);
    }

    [Theory(DisplayName = "SliverFillRemaining hasScrollBody: false alignment with a flexible works")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void AlignmentWithAFlexibleWorks(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<State>(null);
        List<Widget> slivers =
        [
            sliverBox,
            new SliverFillRemaining(
                hasScrollBody: false,
                child: new Column(
                    key: key,
                    mainAxisSize: MainAxisSize.Min,
                    children:
                    [
                        new Flexible(child: new Center(child: new FlutterLogo(size: 100.0))),
                        SizedTestButton(child: new Text("Bottom"), onPressed: () => { }),
                    ])),
        ];

        tester.PumpWidget(Boilerplate(slivers));
        Assert.Equal(450.0, tester.RenderObject<RenderBox>(Find.ByKey(key)).Size.Height);

        // Check that the logo alignment is true to expectations
        Finder logo = Find.ByType<FlutterLogo>();
        Assert.Equal(new Size(100.0, 100.0), tester.RenderObject<RenderBox>(logo).Size);
        TestVisualDensity density = TestVisualDensity.AdaptivePlatformDensity;
        Assert.Equal(new Offset(400.0, 351.0 - density.Vertical * 2.0), tester.GetCenter(logo));

        // Also check that the button alignment is true to expectations
        // Buttons do not decrease their horizontal padding per the VisualDensity.
        Finder button = Find.ByType<TestButton>();
        Assert.Equal(
            new Size(116.0 + Math.Max(0, density.Horizontal) * 8.0, 48.0 + density.Vertical * 4.0),
            tester.RenderObject<RenderBox>(button).Size);
        Assert.Equal(600.0, tester.GetBottomLeft(button).Dy);
        Assert.Equal(400.0, tester.GetCenter(button).Dx);

        // Overscroll and see that alignment and size is maintained
        tester.Drag(Find.ByType<Scrollable>(), new Offset(0.0, -50.0));
        tester.Pump();
        Assert.Equal(450.0, tester.RenderObject<RenderBox>(Find.ByKey(key)).Size.Height);
        Assert.Equal(new Size(100.0, 100.0), tester.RenderObject<RenderBox>(logo).Size);
        Assert.True(tester.GetCenter(logo).Dy < 351.0);
        Assert.Equal(
            new Size(116.0 + Math.Max(0, density.Horizontal) * 8.0, 48.0 + density.Vertical * 4.0),
            tester.RenderObject<RenderBox>(button).Size);
        Assert.True(tester.GetBottomLeft(button).Dy < 600.0);
        Assert.Equal(400.0, tester.GetCenter(button).Dx);
    }

    [Fact(DisplayName = "SliverFillRemaining hasScrollBody: false has correct semantics when within viewport")]
    public void SliverFillRemainingHasScrollBodyFalseHasCorrectSemanticsWhenWithinViewport()
    {
        using var tester = new FrameworkDartTester();
        // Viewport is 800x600
        const double viewportHeight = 600.0;
        const double cacheExtent = 250.0;
        SemanticsHandle handle = tester.EnsureSemantics();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                cacheExtent: cacheExtent,
                slivers:
                [
                    new SliverToBoxAdapter(child: new Container(
                        color: DebugRed,
                        height: viewportHeight - 100.0,
                        width: 150.0)),
                    new SliverFillRemaining(
                        hasScrollBody: false,
                        child: new SizedBox(height: 100.0, child: new Text("Text in SliverFillRemaining"))),
                ])));

        // When SliverFillRemaining is within the viewport, semantic nodes for
        // it are created.
        SemanticsFinder textInSliverFillRemaining = Find.Semantics.ByLabel("Text in SliverFillRemaining");
        Finds.OneWidget(textInSliverFillRemaining);
        SemanticsMatchers.ExpectSemantics(
            textInSliverFillRemaining,
            SemanticsMatchers.ContainsSemantics(isHidden: false));
        handle.Dispose();
    }

    [Fact(DisplayName =
        "SliverFillRemaining hasScrollBody: false has correct semantics when outside of viewport but within "
        + "cache extent")]
    public void SliverFillRemainingHasScrollBodyFalseHasCorrectSemanticsWhenOutsideOfViewportBut()
    {
        using var tester = new FrameworkDartTester();
        // Viewport is 800x600
        const double viewportHeight = 600.0;
        const double cacheExtent = 250.0;
        SemanticsHandle handle = tester.EnsureSemantics();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                cacheExtent: cacheExtent,
                slivers:
                [
                    new SliverToBoxAdapter(child: new Container(color: DebugRed, height: viewportHeight, width: 150.0)),
                    new SliverFillRemaining(
                        hasScrollBody: false,
                        child: new SizedBox(height: 100.0, child: new Text("Text in SliverFillRemaining"))),
                ])));

        // When SliverFillRemaining is not in viewport, but is within
        // cacheExtent, hidden semantic nodes for it are created.
        SemanticsFinder textInSliverFillRemaining = Find.Semantics.ByLabel("Text in SliverFillRemaining");
        Finds.OneWidget(textInSliverFillRemaining);
        SemanticsMatchers.ExpectSemantics(
            textInSliverFillRemaining,
            SemanticsMatchers.ContainsSemantics(isHidden: true));
        handle.Dispose();
    }

    [Fact(DisplayName =
        "SliverFillRemaining hasScrollBody: false has correct semantics when outside of viewport and not "
        + "within cache extent")]
    public void SliverFillRemainingHasScrollBodyFalseHasCorrectSemanticsWhenOutsideOfViewportAnd()
    {
        using var tester = new FrameworkDartTester();
        // Viewport is 800x600
        const double viewportHeight = 600.0;
        const double cacheExtent = 250.0;
        SemanticsHandle handle = tester.EnsureSemantics();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                cacheExtent: cacheExtent,
                slivers:
                [
                    new SliverToBoxAdapter(child: new Container(
                        color: DebugRed,
                        height: viewportHeight + cacheExtent,
                        width: 150.0)),
                    new SliverFillRemaining(
                        hasScrollBody: false,
                        child: new SizedBox(height: 100.0, child: new Text("Text in SliverFillRemaining"))),
                ])));

        // When SliverFillRemaining is not in viewport and not within
        // cacheExtent, semantic nodes are not created.
        SemanticsFinder textInSliverFillRemaining = Find.Semantics.ByLabel("Text in SliverFillRemaining");
        Finds.Nothing(textInSliverFillRemaining);
        handle.Dispose();
    }

    [Theory(DisplayName =
        "SliverFillRemaining hasScrollBody: false fillOverscroll: true, relevant platforms child without "
        + "size is sized by extent and overscroll")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void ChildWithoutSizeIsSizedByExtentAndOverscroll(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        List<Widget> slivers =
        [
            sliverBox,
            new SliverFillRemaining(
                hasScrollBody: false,
                fillOverscroll: true,
                child: SizedBox.Expand(child: new ColoredBox(key: new ValueKey<string>("fill"), color: DebugRed))),
        ];

        // Check size
        tester.PumpWidget(Boilerplate(slivers));
        RenderBox box1 = tester.RenderObject<RenderBox>(Find.ByKey(new ValueKey<string>("fill")));
        Assert.Equal(450.0, box1.Size.Height);

        // Overscroll and check size
        tester.Drag(Find.ByType<Scrollable>(), new Offset(0.0, -50.0));
        tester.Pump();
        RenderBox box2 = tester.RenderObject<RenderBox>(Find.ByKey(new ValueKey<string>("fill")));
        Assert.True(box2.Size.Height > 450);

        // Ensure overscroll retracts to original size after releasing gesture
        tester.PumpAndSettle();
        RenderBox box3 = tester.RenderObject<RenderBox>(Find.ByKey(new ValueKey<string>("fill")));
        Assert.Equal(450.0, box3.Size.Height);
    }

    [Theory(DisplayName =
        "SliverFillRemaining hasScrollBody: false fillOverscroll: true, relevant platforms child with "
        + "smaller size is overridden and sized by extent and overscroll")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void ChildWithSmallerSizeIsOverriddenAndSizedByExtentAndOverscroll(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<State>(null);
        List<Widget> slivers =
        [
            sliverBox,
            new SliverFillRemaining(
                hasScrollBody: false,
                fillOverscroll: true,
                child: new ColoredBox(
                    key: key,
                    color: DebugRed,
                    child: new Align(
                        alignment: Alignment.BottomCenter,
                        child: SizedTestButton(child: new Text("bottomCenter button"), onPressed: () => { })))),
        ];
        tester.PumpWidget(Boilerplate(slivers));
        Assert.Equal(450.0, tester.RenderObject<RenderBox>(Find.ByKey(key)).Size.Height);

        tester.Drag(Find.ByType<Scrollable>(), new Offset(0.0, -50.0));
        tester.Pump();
        Assert.True(tester.RenderObject<RenderBox>(Find.ByKey(key)).Size.Height > 450);

        // Also check that the button alignment is true to expectations, even with
        // child stretching to fill overscroll
        Finder button = Find.ByType<TestButton>();
        Assert.Equal(600.0, tester.GetBottomLeft(button).Dy);
        Assert.Equal(400.0, tester.GetCenter(button).Dx);

        // Ensure overscroll retracts to original size after releasing gesture
        tester.PumpAndSettle();
        Assert.Equal(450.0, tester.RenderObject<RenderBox>(Find.ByKey(key)).Size.Height);
    }

    [Theory(DisplayName =
        "SliverFillRemaining hasScrollBody: false fillOverscroll: true, relevant platforms extent is "
        + "overridden by child size and overscroll if precedingScrollExtent > viewportMainAxisExtent")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void ExtentIsOverriddenByChildSizeAndOverscrollIfPrecedingScrollExtentViewportMainAxi(
        TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<State>(null);
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        List<Widget> slivers =
        [
            SliverFixedExtentList.Builder(
                itemExtent: 150.0,
                itemCount: 5,
                itemBuilder: (context, index) => new ColoredBox(color: DebugRed)),
            new SliverFillRemaining(
                hasScrollBody: false,
                fillOverscroll: true,
                child: new ColoredBox(
                    key: key,
                    color: DebugRed,
                    child: new Align(child: new Padding(
                        insets: EdgeInsets.All(50.0),
                        child: SizedTestButton(child: new Text("center button"), onPressed: () => { }))))),
        ];
        tester.PumpWidget(Boilerplate(slivers, controller: controller));

        // Scroll to the end
        controller.JumpTo(controller.Position.MaxScrollExtent);
        tester.Pump();
        Assert.Equal(
            148.0 + TestVisualDensity.AdaptivePlatformDensity.Vertical * 4.0,
            tester.RenderObject<RenderBox>(Find.ByKey(key)).Size.Height);
        // Check that the button alignment is true to expectations
        Finder button = Find.ByType<TestButton>();
        Assert.Equal(550.0, tester.GetBottomLeft(button).Dy);
        Assert.Equal(400.0, tester.GetCenter(button).Dx);

        // Drag for overscroll
        tester.Drag(Find.ByType<Scrollable>(), new Offset(0.0, -50.0));
        tester.Pump();
        Assert.True(tester.RenderObject<RenderBox>(Find.ByKey(key)).Size.Height > 148.0);

        // Check that the button alignment is still centered in stretched child
        Assert.True(tester.GetBottomLeft(button).Dy < 550.0);
        Assert.Equal(400.0, tester.GetCenter(button).Dx);

        // Ensure overscroll retracts to original size after releasing gesture
        tester.PumpAndSettle();
        Assert.Equal(
            148.0 + TestVisualDensity.AdaptivePlatformDensity.Vertical * 4.0,
            tester.RenderObject<RenderBox>(Find.ByKey(key)).Size.Height);
    }

    [Theory(DisplayName =
        "SliverFillRemaining hasScrollBody: false fillOverscroll: true, relevant platforms fillOverscroll "
        + "works when child has no size and precedingScrollExtent > viewportMainAxisExtent")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void FillOverscrollWorksWhenChildHasNoSizeAndPrecedingScrollExtentViewportMainAxisExt(
        TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<State>(null);
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        List<Widget> slivers =
        [
            SliverFixedExtentList.Builder(
                itemExtent: 150.0,
                itemCount: 5,
                itemBuilder: (context, index) => new Semantics(
                    label: index.ToString(),
                    child: new ColoredBox(color: DebugRed))),
            new SliverFillRemaining(
                hasScrollBody: false,
                fillOverscroll: true,
                child: new ColoredBox(key: key, color: DebugRed)),
        ];

        tester.PumpWidget(Boilerplate(slivers, controller: controller));

        Finds.Nothing(Find.ByKey(key));
        Finds.Nothing(Find.BySemanticsLabel("4"));

        // Scroll to bottom
        controller.JumpTo(controller.Position.MaxScrollExtent);
        tester.Pump();

        // Check item at the end of the list
        Finds.Nothing(Find.ByKey(key));
        Finds.OneWidget(Find.BySemanticsLabel("4"));

        // Overscroll
        tester.Drag(Find.ByType<Scrollable>(), new Offset(0.0, -50.0));
        tester.Pump();

        // Check for new item at the end of the now overscrolled list
        Finds.OneWidget(Find.ByKey(key));
        Finds.OneWidget(Find.BySemanticsLabel("4"));

        // Ensure overscroll retracts to original size after releasing gesture
        tester.PumpAndSettle();
        Finds.Nothing(Find.ByKey(key));
        Finds.OneWidget(Find.BySemanticsLabel("4"));
    }

    [Theory(DisplayName =
        "SliverFillRemaining hasScrollBody: false fillOverscroll: true, relevant platforms alignment with a "
        + "flexible works with fillOverscroll")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void AlignmentWithAFlexibleWorksWithFillOverscroll(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<State>(null);
        List<Widget> slivers =
        [
            sliverBox,
            new SliverFillRemaining(
                hasScrollBody: false,
                fillOverscroll: true,
                child: new Column(
                    key: key,
                    mainAxisSize: MainAxisSize.Min,
                    children:
                    [
                        new Flexible(child: new Center(child: new FlutterLogo(size: 100.0))),
                        SizedTestButton(child: new Text("Bottom"), onPressed: () => { }),
                    ])),
        ];

        tester.PumpWidget(Boilerplate(slivers));
        Assert.Equal(450.0, tester.RenderObject<RenderBox>(Find.ByKey(key)).Size.Height);

        // Check that the logo alignment is true to expectations.
        Finder logo = Find.ByType<FlutterLogo>();
        Assert.Equal(new Size(100.0, 100.0), tester.RenderObject<RenderBox>(logo).Size);
        TestVisualDensity density = TestVisualDensity.AdaptivePlatformDensity;
        Assert.Equal(new Offset(400.0, 351.0 - density.Vertical * 2.0), tester.GetCenter(logo));

        // Also check that the button alignment is true to expectations.
        // Buttons do not decrease their horizontal padding per the VisualDensity.
        Finder button = Find.ByType<TestButton>();
        Assert.Equal(
            new Size(116.0 + Math.Max(0, density.Horizontal) * 8.0, 48.0 + density.Vertical * 4.0),
            tester.RenderObject<RenderBox>(button).Size);
        Assert.Equal(600.0, tester.GetBottomLeft(button).Dy);
        Assert.Equal(400.0, tester.GetCenter(button).Dx);

        // Overscroll and see that logo alignment shifts to maintain center as
        // container stretches with overscroll, button remains aligned at the
        // bottom.
        tester.Drag(Find.ByType<Scrollable>(), new Offset(0.0, -50.0));
        tester.Pump();
        Assert.True(tester.RenderObject<RenderBox>(Find.ByKey(key)).Size.Height > 450);
        Assert.Equal(new Size(100.0, 100.0), tester.RenderObject<RenderBox>(logo).Size);
        Assert.True(tester.GetCenter(logo).Dy < 351.0);
        Assert.Equal(
            new Size(116.0 + Math.Max(0, density.Horizontal) * 8.0, 48.0 + density.Vertical * 4.0),
            tester.RenderObject<RenderBox>(button).Size);
        Assert.Equal(600.0, tester.GetBottomLeft(button).Dy);
        Assert.Equal(400.0, tester.GetCenter(button).Dx);

        // Ensure overscroll retracts to original position when gesture is
        // released.
        tester.PumpAndSettle();
        Assert.Equal(450.0, tester.RenderObject<RenderBox>(Find.ByKey(key)).Size.Height);
        Assert.Equal(new Size(100.0, 100.0), tester.RenderObject<RenderBox>(logo).Size);
        Assert.Equal(new Offset(400.0, 351.0 - density.Vertical * 2.0), tester.GetCenter(logo));
        Assert.Equal(
            new Size(116.0 + Math.Max(0, density.Horizontal) * 8.0, 48.0 + density.Vertical * 4.0),
            tester.RenderObject<RenderBox>(button).Size);
        Assert.Equal(600.0, tester.GetBottomLeft(button).Dy);
        Assert.Equal(400.0, tester.GetCenter(button).Dx);
    }

    [Theory(DisplayName =
        "SliverFillRemaining hasScrollBody: false fillOverscroll: true, relevant platforms has correct "
        + "semantics when within viewport")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void SliverFillRemainingHasScrollBodyFalseFillOverscrollTrueRelevantPlatformsHasCorre(
        TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        // Viewport is 800x600
        const double viewportHeight = 600.0;
        const double cacheExtent = 250.0;
        SemanticsHandle handle = tester.EnsureSemantics();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                cacheExtent: cacheExtent,
                slivers:
                [
                    new SliverToBoxAdapter(child: new Container(
                        color: DebugRed,
                        height: viewportHeight - 100.0,
                        width: 150.0)),
                    new SliverFillRemaining(
                        hasScrollBody: false,
                        fillOverscroll: true,
                        child: new SizedBox(height: 100.0, child: new Text("Text in SliverFillRemaining"))),
                ])));

        // When SliverFillRemaining is within the viewport, semantic nodes for
        // it are created.
        SemanticsFinder textInSliverFillRemaining = Find.Semantics.ByLabel("Text in SliverFillRemaining");
        Finds.OneWidget(textInSliverFillRemaining);
        SemanticsMatchers.ExpectSemantics(
            textInSliverFillRemaining,
            SemanticsMatchers.ContainsSemantics(isHidden: false));
        handle.Dispose();
    }

    [Theory(DisplayName =
        "SliverFillRemaining hasScrollBody: false fillOverscroll: true, relevant platforms has correct "
        + "semantics when outside of viewport but within cache extent")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void SliverFillRemainingHasScrollBodyFalseFillOverscrollTrueRelevantPlatformsHasCorre2(
        TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        // Viewport is 800x600
        const double viewportHeight = 600.0;
        const double cacheExtent = 250.0;
        SemanticsHandle handle = tester.EnsureSemantics();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                cacheExtent: cacheExtent,
                slivers:
                [
                    new SliverToBoxAdapter(child: new Container(color: DebugRed, height: viewportHeight, width: 150.0)),
                    new SliverFillRemaining(
                        hasScrollBody: false,
                        fillOverscroll: true,
                        child: new SizedBox(height: 100.0, child: new Text("Text in SliverFillRemaining"))),
                ])));

        // When SliverFillRemaining is not in viewport, but is within
        // cacheExtent, hidden semantic nodes for it are created.
        SemanticsFinder textInSliverFillRemaining = Find.Semantics.ByLabel("Text in SliverFillRemaining");
        Finds.OneWidget(textInSliverFillRemaining);
        SemanticsMatchers.ExpectSemantics(
            textInSliverFillRemaining,
            SemanticsMatchers.ContainsSemantics(isHidden: true));
        handle.Dispose();
    }

    [Theory(DisplayName =
        "SliverFillRemaining hasScrollBody: false fillOverscroll: true, relevant platforms has correct "
        + "semantics when outside of viewport and not within cache extent")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void SliverFillRemainingHasScrollBodyFalseFillOverscrollTrueRelevantPlatformsHasCorre3(
        TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        // Viewport is 800x600
        const double viewportHeight = 600.0;
        const double cacheExtent = 250.0;
        SemanticsHandle handle = tester.EnsureSemantics();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                cacheExtent: cacheExtent,
                slivers:
                [
                    new SliverToBoxAdapter(child: new Container(
                        color: DebugRed,
                        height: viewportHeight + cacheExtent,
                        width: 150.0)),
                    new SliverFillRemaining(
                        hasScrollBody: false,
                        fillOverscroll: true,
                        child: new SizedBox(height: 100.0, child: new Text("Text in SliverFillRemaining"))),
                ])));

        // When SliverFillRemaining is not in viewport and not within
        // cacheExtent, semantic nodes are not created.
        SemanticsFinder textInSliverFillRemaining = Find.Semantics.ByLabel("Text in SliverFillRemaining");
        Finds.Nothing(textInSliverFillRemaining);
        handle.Dispose();
    }

    [Fact(DisplayName =
        "SliverFillRemaining hasScrollBody: false fillOverscroll: true, is ignored on irrelevant platforms "
        + "child without size is sized by extent")]
    public void SliverFillRemainingHasScrollBodyFalseFillOverscrollTrueIsIgnoredOnIrrelevantPlat()
    {
        using var tester = new FrameworkDartTester();
        List<Widget> slivers =
        [
            sliverBox,
            new SliverFillRemaining(
                hasScrollBody: false,
                fillOverscroll: true,
                child: new ColoredBox(key: new ValueKey<string>("fill"), color: DebugRed)),
        ];
        tester.PumpWidget(Boilerplate(slivers));
        RenderBox box1 = tester.RenderObject<RenderBox>(Find.ByKey(new ValueKey<string>("fill")));
        Assert.Equal(450.0, box1.Size.Height);

        tester.Drag(Find.ByType<Scrollable>(), new Offset(0.0, -50.0));
        tester.Pump();
        RenderBox box2 = tester.RenderObject<RenderBox>(Find.ByKey(new ValueKey<string>("fill")));
        Assert.Equal(450.0, box2.Size.Height);
    }

    [Fact(DisplayName =
        "SliverFillRemaining hasScrollBody: false fillOverscroll: true, is ignored on irrelevant platforms "
        + "child with size is overridden and sized by extent")]
    public void ChildWithSizeIsOverriddenAndSizedByExtent()
    {
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<State>(null);
        List<Widget> slivers =
        [
            sliverBox,
            new SliverFillRemaining(
                hasScrollBody: false,
                fillOverscroll: true,
                child: new ColoredBox(
                    key: key,
                    color: DebugRed,
                    child: new Align(
                        alignment: Alignment.BottomCenter,
                        child: SizedTestButton(child: new Text("bottomCenter button"), onPressed: () => { })))),
        ];
        tester.PumpWidget(Boilerplate(slivers));
        Assert.Equal(450.0, tester.RenderObject<RenderBox>(Find.ByKey(key)).Size.Height);

        tester.Drag(Find.ByType<Scrollable>(), new Offset(0.0, -50.0));
        tester.Pump();
        Assert.Equal(450.0, tester.RenderObject<RenderBox>(Find.ByKey(key)).Size.Height);

        // Also check that the button alignment is true to expectations
        Finder button = Find.ByType<TestButton>();
        Assert.Equal(600.0, tester.GetBottomLeft(button).Dy);
        Assert.Equal(400.0, tester.GetCenter(button).Dx);
    }

    [Fact(DisplayName =
        "SliverFillRemaining hasScrollBody: false fillOverscroll: true, is ignored on irrelevant platforms "
        + "extent is overridden by child size if precedingScrollExtent > viewportMainAxisExtent")]
    public void SliverFillRemainingHasScrollBodyFalseFillOverscrollTrueIsIgnoredOnIrrelevantPlat2()
    {
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<State>(null);
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        List<Widget> slivers =
        [
            SliverFixedExtentList.Builder(
                itemExtent: 150.0,
                itemCount: 5,
                itemBuilder: (context, index) => new ColoredBox(color: DebugRed)),
            new SliverFillRemaining(
                hasScrollBody: false,
                fillOverscroll: true,
                child: new ColoredBox(
                    key: key,
                    color: DebugRed,
                    child: new Align(child: new Padding(
                        insets: EdgeInsets.All(50.0),
                        child: SizedTestButton(child: new Text("center button"), onPressed: () => { }))))),
        ];
        tester.PumpWidget(Boilerplate(slivers, controller: controller));

        // Scroll to the end
        controller.JumpTo(controller.Position.MaxScrollExtent);
        tester.Pump();
        Assert.Equal(148.0, tester.RenderObject<RenderBox>(Find.ByKey(key)).Size.Height);

        // Check that the button alignment is true to expectations
        Finder button = Find.ByType<TestButton>();
        Assert.Equal(550.0, tester.GetBottomLeft(button).Dy);
        Assert.Equal(400.0, tester.GetCenter(button).Dx);

        tester.Drag(Find.ByType<Scrollable>(), new Offset(0.0, -50.0));
        tester.Pump();
        Assert.Equal(148.0, tester.RenderObject<RenderBox>(Find.ByKey(key)).Size.Height);

        // Check that the button alignment is still centered
        Assert.Equal(550.0, tester.GetBottomLeft(button).Dy);
        Assert.Equal(400.0, tester.GetCenter(button).Dx);
    }

    [Fact(DisplayName =
        "SliverFillRemaining hasScrollBody: false fillOverscroll: true, is ignored on irrelevant platforms "
        + "child has no size and precedingScrollExtent > viewportMainAxisExtent")]
    public void ChildHasNoSizeAndPrecedingScrollExtentViewportMainAxisExtent()
    {
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<State>(null);
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        List<Widget> slivers =
        [
            SliverFixedExtentList.Builder(
                itemExtent: 150.0,
                itemCount: 5,
                itemBuilder: (context, index) => new Semantics(
                    label: index.ToString(),
                    child: new ColoredBox(color: DebugRed))),
            new SliverFillRemaining(
                hasScrollBody: false,
                fillOverscroll: true,
                child: new ColoredBox(key: key, color: DebugRed)),
        ];

        tester.PumpWidget(Boilerplate(slivers, controller: controller));

        Finds.Nothing(Find.ByKey(key));
        Finds.Nothing(Find.BySemanticsLabel("4"));

        // Scroll to bottom
        controller.JumpTo(controller.Position.MaxScrollExtent);
        tester.Pump();

        // End of list
        Finds.Nothing(Find.ByKey(key));
        Finds.OneWidget(Find.BySemanticsLabel("4"));

        // Overscroll
        tester.Drag(Find.ByType<Scrollable>(), new Offset(0.0, -50.0));
        tester.Pump();

        Finds.Nothing(Find.ByKey(key));
        Finds.OneWidget(Find.BySemanticsLabel("4"));
    }

    private sealed record TestVisualDensity(double Horizontal, double Vertical)
    {
        private static readonly TestVisualDensity Standard = new(0.0, 0.0);

        private static readonly TestVisualDensity Compact = new(-2.0, -2.0);

        public static TestVisualDensity AdaptivePlatformDensity => PlatformDefaults.TargetPlatform switch
        {
            TargetPlatform.Android or TargetPlatform.IOS or TargetPlatform.Fuchsia => Standard,
            _ => Compact,
        };
    }

    private static Widget SizedTestButton(Widget child, Action onPressed)
    {
        TestVisualDensity density = TestVisualDensity.AdaptivePlatformDensity;
        return new SizedBox(
            width: 116.0 + Math.Max(0, density.Horizontal) * 8.0,
            height: 48.0 + density.Vertical * 4.0,
            child: new TestButton(onPressed: onPressed, child: new Center(child: child)));
    }
}
