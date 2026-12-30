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

// Dart parity source: material_ui/test/sliver_app_bar_test.dart (material_ui 1.14.0)

[Collection(SchedulerTestCollection.Name)]
public sealed class SliverAppBarUpstreamDartParityTests : UpstreamDartTestBase
{
    private static void SlowDrag(FrameworkDartTester tester, Key widget, Offset offset)
    {
        Offset target = tester.GetCenter(Find.ByKey(widget));
        TestGesture gesture = tester.StartGesture(target, PointerDeviceKind.Touch);
        gesture.MoveBy(offset);
        tester.Pump(Ms(10));
        gesture.Up();
    }

    [Fact(DisplayName = "SliverAppBar - floating and pinned - correct elevation")]
    public void SliverAppBarFloatingAndPinnedCorrectElevation()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Localizations(
            locale: new Locale("en", "us"),
            delegates: [DefaultWidgetsLocalizations.Delegate, DefaultMaterialLocalizations.Delegate],
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new CustomScrollView(slivers: [
                        new SliverAppBar(
                            bottom: new PreferredSize(preferredSize: Size.FromHeight(28), child: new Text("Bottom")),
                            backgroundColor: MaterialColors.Green,
                            floating: true,
                            primary: false,
                            automaticallyImplyLeading: false),
                        new SliverToBoxAdapter(child: new Container(color: MaterialColors.Yellow, height: 50.0)),
                        new SliverToBoxAdapter(child: new Container(color: MaterialColors.Red, height: 50.0))
                    ])))));

        RenderPhysicalModel renderObject = tester.RenderObject<RenderPhysicalModel>(Find.ByType<PhysicalModel>());
        Assert.NotNull(renderObject);
        Assert.Equal(0.0, renderObject.Elevation);
    }

    [Fact(DisplayName = "SliverAppBar - floating and pinned - correct semantics")]
    public void SliverAppBarFloatingAndPinnedCorrectSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Localizations(
            locale: new Locale("en", "us"),
            delegates: [DefaultWidgetsLocalizations.Delegate, DefaultMaterialLocalizations.Delegate],
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new CustomScrollView(scrollCacheExtent: ScrollCacheExtent.Viewport(0.8), slivers: [
                        new SliverAppBar(
                            title: new Text("Hello"),
                            pinned: true,
                            floating: true,
                            expandedHeight: 200.0),
                        new SliverFixedExtentList(
                            itemExtent: 100.0,
                            @delegate: new SliverChildBuilderDelegate((_, index) =>
                            {
                                return new Container(
                                    height: 100.0,
                                    color: index % 2 == 0 ? MaterialColors.Red : MaterialColors.Yellow,
                                    child: new Text($"Tile {index}"));
                            }))
                    ])))));

        var semantics = new SemanticsTester(tester);

        var expectedSemantics = TestSemantics.Root(children: [
            TestSemantics.RootChild(
                textDirection: TextDirection.Ltr,
                children: [
                    new TestSemantics(children: [
                        new TestSemantics(children: [
                            new TestSemantics(
                                label: "Hello",
                                flags: SemanticsFlags.IsHeader | SemanticsFlags.NamesRoute,
                                textDirection: TextDirection.Ltr)
                        ]),
                        new TestSemantics(
                            actions: SemanticsActions.ScrollUp | SemanticsActions.ScrollToOffset,
                            flags: SemanticsFlags.HasImplicitScrolling,
                            scrollIndex: 0,
                            children: [
                                new TestSemantics(label: "Tile 0", textDirection: TextDirection.Ltr),
                                new TestSemantics(label: "Tile 1", textDirection: TextDirection.Ltr),
                                new TestSemantics(label: "Tile 2", textDirection: TextDirection.Ltr),
                                new TestSemantics(label: "Tile 3", textDirection: TextDirection.Ltr),
                                new TestSemantics(
                                    label: "Tile 4",
                                    textDirection: TextDirection.Ltr,
                                    flags: SemanticsFlags.IsHidden),
                                new TestSemantics(
                                    label: "Tile 5",
                                    textDirection: TextDirection.Ltr,
                                    flags: SemanticsFlags.IsHidden),
                                new TestSemantics(
                                    label: "Tile 6",
                                    textDirection: TextDirection.Ltr,
                                    flags: SemanticsFlags.IsHidden),
                                new TestSemantics(
                                    label: "Tile 7",
                                    textDirection: TextDirection.Ltr,
                                    flags: SemanticsFlags.IsHidden),
                                new TestSemantics(
                                    label: "Tile 8",
                                    textDirection: TextDirection.Ltr,
                                    flags: SemanticsFlags.IsHidden)
                            ])
                    ])
                ])
        ]);
        semantics.ExpectHasSemantics(expectedSemantics, ignoreTransform: true, ignoreId: true, ignoreRect: true);

        tester.Fling(Find.Text("Tile 2"), new Offset(0, -600.0), 2000);
        tester.PumpAndSettle();

        expectedSemantics = TestSemantics.Root(children: [
            TestSemantics.RootChild(
                textDirection: TextDirection.Ltr,
                children: [
                    new TestSemantics(children: [
                        new TestSemantics(children: [
                            new TestSemantics(
                                label: "Hello",
                                flags: SemanticsFlags.IsHeader | SemanticsFlags.NamesRoute,
                                textDirection: TextDirection.Ltr)
                        ]),
                        new TestSemantics(
                            actions: SemanticsActions.ScrollUp
                            | SemanticsActions.ScrollDown
                            | SemanticsActions.ScrollToOffset,
                            flags: SemanticsFlags.HasImplicitScrolling,
                            scrollIndex: 11,
                            children: [
                                new TestSemantics(
                                    label: "Tile 5",
                                    textDirection: TextDirection.Ltr,
                                    flags: SemanticsFlags.IsHidden),
                                new TestSemantics(
                                    label: "Tile 6",
                                    textDirection: TextDirection.Ltr,
                                    flags: SemanticsFlags.IsHidden),
                                new TestSemantics(
                                    label: "Tile 7",
                                    textDirection: TextDirection.Ltr,
                                    flags: SemanticsFlags.IsHidden),
                                new TestSemantics(
                                    label: "Tile 8",
                                    textDirection: TextDirection.Ltr,
                                    flags: SemanticsFlags.IsHidden),
                                new TestSemantics(
                                    label: "Tile 9",
                                    textDirection: TextDirection.Ltr,
                                    flags: SemanticsFlags.IsHidden),
                                new TestSemantics(
                                    label: "Tile 10",
                                    textDirection: TextDirection.Ltr,
                                    flags: SemanticsFlags.IsHidden),
                                new TestSemantics(label: "Tile 11", textDirection: TextDirection.Ltr),
                                new TestSemantics(label: "Tile 12", textDirection: TextDirection.Ltr),
                                new TestSemantics(label: "Tile 13", textDirection: TextDirection.Ltr),
                                new TestSemantics(label: "Tile 14", textDirection: TextDirection.Ltr),
                                new TestSemantics(label: "Tile 15", textDirection: TextDirection.Ltr),
                                new TestSemantics(label: "Tile 16", textDirection: TextDirection.Ltr),
                                new TestSemantics(
                                    label: "Tile 17",
                                    textDirection: TextDirection.Ltr,
                                    flags: SemanticsFlags.IsHidden),
                                new TestSemantics(
                                    label: "Tile 18",
                                    textDirection: TextDirection.Ltr,
                                    flags: SemanticsFlags.IsHidden),
                                new TestSemantics(
                                    label: "Tile 19",
                                    textDirection: TextDirection.Ltr,
                                    flags: SemanticsFlags.IsHidden),
                                new TestSemantics(
                                    label: "Tile 20",
                                    textDirection: TextDirection.Ltr,
                                    flags: SemanticsFlags.IsHidden),
                                new TestSemantics(
                                    label: "Tile 21",
                                    textDirection: TextDirection.Ltr,
                                    flags: SemanticsFlags.IsHidden)
                            ])
                    ])
                ])
        ]);
        semantics.ExpectHasSemantics(expectedSemantics, ignoreTransform: true, ignoreId: true, ignoreRect: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverAppBar - floating and pinned - second app bar stacks below")]
    public void SliverAppBarFloatingAndPinnedSecondAppBarStacksBelow()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        AddTearDown(controller.Dispose);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new CustomScrollView(
                controller: controller,
                slivers: [
                    new SliverAppBar(floating: true, pinned: true, expandedHeight: 200.0, title: new Text("A")),
                    new SliverAppBar(primary: false, pinned: true, title: new Text("B")),
                    SliverList.FromChildren(children: [
                        new Text("C"),
                        new Text("D"),
                        new SizedBox(height: 500.0),
                        new Text("E"),
                        new SizedBox(height: 500.0)
                    ])
                ])));
        var textPositionInAppBar = new Offset(16.0, 18.0);
        Assert.Equal(textPositionInAppBar, tester.GetTopLeft(Find.Text("A")));
        // top app bar is 200.0 high at this point
        Assert.Equal(new Offset(0.0, 200.0) + textPositionInAppBar, tester.GetTopLeft(Find.Text("B")));
        // second app bar is 56.0 high
        Assert.Equal(new Offset(0.0, 200.0 + 56.0), tester.GetTopLeft(Find.Text("C"))); // height of both appbars
        Size cSize = tester.GetSize(Find.Text("C"));
        controller.JumpTo(200.0 - 56.0);
        tester.Pump();
        Assert.Equal(textPositionInAppBar, tester.GetTopLeft(Find.Text("A")));
        // top app bar is now only 56.0 high, same as second
        Assert.Equal(new Offset(0.0, 56.0) + textPositionInAppBar, tester.GetTopLeft(Find.Text("B")));
        Assert.Equal(
            new Offset(0.0, 56.0 * 2.0),
            tester.GetTopLeft(Find.Text("C"))); // height of both collapsed appbars
        Finds.Nothing(Find.Text("E"));
        controller.JumpTo(600.0);
        tester.Pump();
        Assert.Equal(textPositionInAppBar, tester.GetTopLeft(Find.Text("A"))); // app bar is pinned at top
        Assert.Equal(
            new Offset(0.0, 56.0) + textPositionInAppBar,
            tester.GetTopLeft(Find.Text("B"))); // second one too
        Finds.Nothing(Find.Text("C")); // contents are scrolled off though
        Finds.Nothing(Find.Text("D"));
        // we have scrolled 600.0 pixels
        // initial position of E was 200 + 56 + cSize.height + cSize.height + 500
        // we've scrolled that up by 600.0, meaning it's at that minus 600 now:
        Assert.Equal(
            new Offset(0.0, 200.0 + 56.0 + cSize.Height * 2.0 + 500.0 - 600.0),
            tester.GetTopLeft(Find.Text("E")));
    }

    [Fact(DisplayName = "SliverAppBar does not crash when there is less than minExtent remainingPaintExtent")]
    public void SliverAppBarDoesNotCrashWhenThereIsLessThanMinExtentRemainingPaintExtent()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/21887.
        var controller = new ScrollController();
        AddTearDown(controller.Dispose);
        double availableHeight = 50.0;

        tester.PumpWidget(new MaterialApp(home: new Center(child: new Container(
            height: availableHeight,
            color: MaterialColors.Green,
            child: new CustomScrollView(
                controller: controller,
                slivers: [
                    new SliverAppBar(pinned: true, floating: true, expandedHeight: 120.0),
                    SliverList.Builder(
                        itemCount: 20,
                        itemBuilder: (_, index) =>
                        {
                            return new SizedBox(height: 100.0, child: new Text($"Tile {index}"));
                        })
                ])))));
        RenderSliverFloatingPinnedPersistentHeader render =
            tester.RenderObject<RenderSliverFloatingPinnedPersistentHeader>(Find.ByType<SliverAppBar>());
        Assert.True(render.MinExtent > availableHeight); // Precondition
        Assert.Equal(120.0, render.Geometry!.ScrollExtent);
        Assert.Equal(availableHeight, render.Geometry!.PaintExtent);
        Assert.Equal(availableHeight, render.Geometry!.LayoutExtent);

        controller.JumpTo(200.0);
        tester.PumpAndSettle();
        Assert.Equal(120.0, render.Geometry!.ScrollExtent);
        Assert.Equal(availableHeight, render.Geometry!.PaintExtent);
        Assert.Equal(0.0, render.Geometry!.LayoutExtent);
    }

    [Fact(DisplayName = "Pinned and floating SliverAppBar sticks to top the content is scroll down")]
    public void PinnedAndFloatingSliverAppBarSticksToTopTheContentIsScrollDown()
    {
        using FrameworkDartTester tester = CreateTester();
        var anchor = new ValueKey<string>("drag");
        tester.PumpWidget(new MaterialApp(home: new Center(child: new Container(
            height: 300,
            color: MaterialColors.Green,
            child: new CustomScrollView(
                physics: new BouncingScrollPhysics(),
                slivers: [
                    new SliverAppBar(pinned: true, floating: true, expandedHeight: 100.0),
                    new SliverToBoxAdapter(child: new Container(key: anchor, color: MaterialColors.Red, height: 100)),
                    new SliverToBoxAdapter(child: new Container(height: 600, color: MaterialColors.Green))
                ])))));
        RenderSliverFloatingPinnedPersistentHeader render =
            tester.RenderObject<RenderSliverFloatingPinnedPersistentHeader>(Find.ByType<SliverAppBar>());

        double scrollDistance = 40;
        TestGesture gesture = tester.StartGesture(tester.GetCenter(Find.ByKey(anchor)), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0, scrollDistance));
        tester.Pump();

        Assert.Equal(-scrollDistance, render.Geometry!.PaintOrigin);
    }

    [Fact(DisplayName = "Floating SliverAppBar sticks to top the content is scroll down")]
    public void FloatingSliverAppBarSticksToTopTheContentIsScrollDown()
    {
        using FrameworkDartTester tester = CreateTester();
        var anchor = new ValueKey<string>("drag");
        tester.PumpWidget(new MaterialApp(home: new Center(child: new Container(
            height: 300,
            color: MaterialColors.Green,
            child: new CustomScrollView(
                physics: new BouncingScrollPhysics(),
                slivers: [
                    new SliverAppBar(floating: true, expandedHeight: 100.0),
                    new SliverToBoxAdapter(child: new Container(key: anchor, color: MaterialColors.Red, height: 100)),
                    new SliverToBoxAdapter(child: new Container(height: 600, color: MaterialColors.Green))
                ])))));
        RenderSliverFloatingPersistentHeader render = tester.RenderObject<RenderSliverFloatingPersistentHeader>(
            Find.ByType<SliverAppBar>());

        double scrollDistance = 40;
        TestGesture gesture = tester.StartGesture(tester.GetCenter(Find.ByKey(anchor)), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0, scrollDistance));
        tester.Pump();

        Assert.Equal(-scrollDistance, render.Geometry!.PaintOrigin);
    }

    [Fact(DisplayName = "Pinned SliverAppBar sticks to top the content is scroll down")]
    public void PinnedSliverAppBarSticksToTopTheContentIsScrollDown()
    {
        using FrameworkDartTester tester = CreateTester();
        var anchor = new ValueKey<string>("drag");
        tester.PumpWidget(new MaterialApp(home: new Center(child: new Container(
            height: 300,
            color: MaterialColors.Green,
            child: new CustomScrollView(
                physics: new BouncingScrollPhysics(),
                slivers: [
                    new SliverAppBar(pinned: true, expandedHeight: 100.0),
                    new SliverToBoxAdapter(child: new Container(key: anchor, color: MaterialColors.Red, height: 100)),
                    new SliverToBoxAdapter(child: new Container(height: 600, color: MaterialColors.Green))
                ])))));
        RenderSliverPinnedPersistentHeader render = tester.RenderObject<RenderSliverPinnedPersistentHeader>(
            Find.ByType<SliverAppBar>());

        double scrollDistance = 40;
        TestGesture gesture = tester.StartGesture(tester.GetCenter(Find.ByKey(anchor)), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0, scrollDistance));
        tester.Pump();

        Assert.Equal(-scrollDistance, render.Geometry!.PaintOrigin);
    }

    [Fact(DisplayName = "Pointer scrolled floating and SliverAppBar")]
    public void PointerScrolledFloatingAndSliverAppBar()
    {
        using FrameworkDartTester tester = CreateTester();
        var appBarKey = new LabeledGlobalKey<State<StatefulWidget>>(null);
        tester.PumpWidget(new MaterialApp(home: new CustomScrollView(slivers: [
            new SliverAppBar(key: appBarKey, floating: true, title: new Text("Test Title")),
            new SliverFixedExtentList(
                itemExtent: 50.0,
                @delegate: new SliverChildBuilderDelegate((_, index) => new Text($"Item {index}"), childCount: 30))
        ])));

        Finds.OneWidget(Find.Text("Test Title"));
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(56.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifySliverGeometry(key: appBarKey, visible: true, paintExtent: 56.0);

        // Pointer scroll the app bar away, we will scroll back less to validate the
        // app bar floats back in.
        Offset point1 = tester.GetCenter(Find.Text("Item 5"));
        var testPointer = new TestPointer(tester, 1, PointerDeviceKind.Mouse);
        testPointer.Hover(point1);
        tester.SendEventToBinding(testPointer.Scroll(new Offset(0.0, 300.0)));
        tester.Pump();
        Finds.Nothing(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        VerifySliverGeometry(key: appBarKey, paintExtent: 0.0, visible: false);

        // Scroll back to float in appbar
        tester.SendEventToBinding(testPointer.Scroll(new Offset(0.0, -50.0)));
        tester.Pump();
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(56.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifySliverGeometry(key: appBarKey, paintExtent: 50.0, visible: true);

        // Float the rest of the way in.
        tester.SendEventToBinding(testPointer.Scroll(new Offset(0.0, -250.0)));
        tester.Pump();
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(56.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifySliverGeometry(key: appBarKey, paintExtent: 56.0, visible: true);
    }

    [Fact(DisplayName = "Pointer scrolled floating and snapping SliverAppBar")]
    public void PointerScrolledFloatingAndSnappingSliverAppBar()
    {
        using FrameworkDartTester tester = CreateTester();
        var appBarKey = new LabeledGlobalKey<State<StatefulWidget>>(null);
        tester.PumpWidget(new MaterialApp(home: new CustomScrollView(slivers: [
            new SliverAppBar(key: appBarKey, floating: true, snap: true, title: new Text("Test Title")),
            new SliverFixedExtentList(
                itemExtent: 50.0,
                @delegate: new SliverChildBuilderDelegate((_, index) => new Text($"Item {index}"), childCount: 30))
        ])));

        Finds.OneWidget(Find.Text("Test Title"));
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(56.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifySliverGeometry(key: appBarKey, visible: true, paintExtent: 56.0);

        // Pointer scroll the app bar away, we will scroll back less to validate the
        // app bar floats back in and then snaps to full size.
        Offset point1 = tester.GetCenter(Find.Text("Item 5"));
        var testPointer = new TestPointer(tester, 1, PointerDeviceKind.Mouse);
        testPointer.Hover(point1);
        tester.SendEventToBinding(testPointer.Scroll(new Offset(0.0, 300.0)));
        tester.Pump();
        Finds.Nothing(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        VerifySliverGeometry(key: appBarKey, paintExtent: 0.0, visible: false);

        // Scroll back to float in appbar
        tester.SendEventToBinding(testPointer.Scroll(new Offset(0.0, -30.0)));
        tester.Pump();
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(56.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifySliverGeometry(key: appBarKey, paintExtent: 30.0, visible: true);
        tester.PumpAndSettle();
        // The snap animation should have completed and the app bar should be
        // fully expanded.
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(56.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifySliverGeometry(key: appBarKey, paintExtent: 56.0, visible: true);

        // Float back out a bit and trigger snap close animation.
        tester.SendEventToBinding(testPointer.Scroll(new Offset(0.0, 50.0)));
        tester.Pump();
        Finds.OneWidget(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Assert.Equal(56.0, tester.RenderObject<RenderBox>(Find.ByType<AppBar>()).Size.Height);
        VerifySliverGeometry(key: appBarKey, paintExtent: 6.0, visible: true);
        tester.PumpAndSettle();
        // The snap animation should have completed and the app bar should no
        // longer be visible.
        Finds.Nothing(Find.Text("Test Title"));
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 5"));
        Finds.Nothing(Find.ByType<AppBar>());
        VerifySliverGeometry(key: appBarKey, paintExtent: 0.0, visible: false);
    }

    [Fact(DisplayName = "fills overscroll")]
    public void FillsOverscroll()
    {
        using FrameworkDartTester tester = CreateTester();
        var anchor = new ValueKey<string>("drag");
        tester.PumpWidget(new MaterialApp(home: new CustomScrollView(
            physics: new BouncingScrollPhysics(),
            slivers: [
                new SliverAppBar(stretch: true, expandedHeight: 100.0),
                new SliverToBoxAdapter(child: new Container(key: anchor, height: 800)),
                new SliverToBoxAdapter(child: new Container(height: 800))
            ])));

        RenderSliverScrollingPersistentHeader header = tester.RenderObject<RenderSliverScrollingPersistentHeader>(
            Find.ByType<SliverAppBar>());
        Assert.Equal(100.0, header.Child!.Size.Height);
        SlowDrag(tester, anchor, new Offset(0.0, 100));
        Assert.Equal(200.0, header.Child!.Size.Height);
    }

    [Fact(DisplayName = "fills overscroll after reverse direction input - scrolling header")]
    public void FillsOverscrollAfterReverseDirectionInputScrollingHeader()
    {
        using FrameworkDartTester tester = CreateTester();
        var anchor = new ValueKey<string>("drag");
        tester.PumpWidget(new MaterialApp(home: new CustomScrollView(
            physics: new BouncingScrollPhysics(),
            slivers: [
                new SliverAppBar(title: new Text("Test"), stretch: true, expandedHeight: 100.0),
                new SliverToBoxAdapter(child: new Container(key: anchor, height: 800)),
                new SliverToBoxAdapter(child: new Container(height: 800))
            ])));

        RenderSliverScrollingPersistentHeader header = tester.RenderObject<RenderSliverScrollingPersistentHeader>(
            Find.ByType<SliverAppBar>());
        Assert.Equal(100.0, header.Child!.Size.Height);
        Assert.Equal(28.0, tester.GetCenter(Find.Text("Test")).Dy);
        // First scroll the header away
        TestGesture gesture = tester.StartGesture(tester.GetCenter(Find.ByKey(anchor)), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -100.0));
        tester.Pump(Ms(10));
        Assert.Equal(56.0, header.Child!.Size.Height);
        Assert.Equal(-28.0, tester.GetCenter(Find.Text("Test", skipOffstage: false)).Dy);
        // With the same gesture, scroll back and into overscroll
        gesture.MoveBy(new Offset(0.0, 200.0));
        tester.Pump(Ms(10));
        // Header should stretch in overscroll
        Assert.Equal(200.0, header.Child!.Size.Height);
        Assert.Equal(28.0, tester.GetCenter(Find.Text("Test")).Dy);
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "fills overscroll after reverse direction input - floating header")]
    public void FillsOverscrollAfterReverseDirectionInputFloatingHeader()
    {
        using FrameworkDartTester tester = CreateTester();
        var anchor = new ValueKey<string>("drag");
        tester.PumpWidget(new MaterialApp(home: new CustomScrollView(
            physics: new BouncingScrollPhysics(),
            slivers: [
                new SliverAppBar(title: new Text("Test"), stretch: true, floating: true, expandedHeight: 100.0),
                new SliverToBoxAdapter(child: new Container(key: anchor, height: 800)),
                new SliverToBoxAdapter(child: new Container(height: 800))
            ])));

        RenderSliverFloatingPersistentHeader header = tester.RenderObject<RenderSliverFloatingPersistentHeader>(
            Find.ByType<SliverAppBar>());
        Assert.Equal(100.0, header.Child!.Size.Height);
        Assert.Equal(28.0, tester.GetCenter(Find.Text("Test")).Dy);
        // First scroll the header away
        TestGesture gesture = tester.StartGesture(tester.GetCenter(Find.ByKey(anchor)), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -100.0));
        tester.Pump(Ms(10));
        Assert.Equal(56.0, header.Child!.Size.Height);
        Assert.Equal(-28.0, tester.GetCenter(Find.Text("Test", skipOffstage: false)).Dy);
        // With the same gesture, scroll back and into overscroll
        gesture.MoveBy(new Offset(0.0, 200.0));
        tester.Pump(Ms(10));
        // Header should stretch in overscroll
        Assert.Equal(200.0, header.Child!.Size.Height);
        Assert.Equal(28.0, tester.GetCenter(Find.Text("Test")).Dy);
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "does not stretch without overscroll physics")]
    public void DoesNotStretchWithoutOverscrollPhysics()
    {
        using FrameworkDartTester tester = CreateTester();
        var anchor = new ValueKey<string>("drag");
        tester.PumpWidget(new MaterialApp(home: new CustomScrollView(
            physics: new ClampingScrollPhysics(),
            slivers: [
                new SliverAppBar(stretch: true, expandedHeight: 100.0),
                new SliverToBoxAdapter(child: new Container(key: anchor, height: 800)),
                new SliverToBoxAdapter(child: new Container(height: 800))
            ])));

        RenderSliverScrollingPersistentHeader header = tester.RenderObject<RenderSliverScrollingPersistentHeader>(
            Find.ByType<SliverAppBar>());
        Assert.Equal(100.0, header.Child!.Size.Height);
        SlowDrag(tester, anchor, new Offset(0.0, 100.0));
        Assert.Equal(100.0, header.Child!.Size.Height);
    }

    [Fact(DisplayName = "default trigger offset")]
    public void DefaultTriggerOffset()
    {
        using FrameworkDartTester tester = CreateTester();
        bool didTrigger = false;
        var anchor = new ValueKey<string>("drag");
        tester.PumpWidget(new MaterialApp(home: new CustomScrollView(
            physics: new BouncingScrollPhysics(),
            slivers: [
                new SliverAppBar(
                    stretch: true,
                    expandedHeight: 100.0,
                    onStretchTrigger: () =>
                    {
                        didTrigger = true;
                        return Task.CompletedTask;
                    }),
                new SliverToBoxAdapter(child: new Container(key: anchor, height: 800)),
                new SliverToBoxAdapter(child: new Container(height: 800))
            ])));

        SlowDrag(tester, anchor, new Offset(0.0, 50.0));
        Assert.False(didTrigger);
        tester.PumpAndSettle();
        SlowDrag(tester, anchor, new Offset(0.0, 150.0));
        Assert.True(didTrigger);
    }

    [Fact(DisplayName = "custom trigger offset")]
    public void CustomTriggerOffset()
    {
        using FrameworkDartTester tester = CreateTester();
        bool didTrigger = false;
        var anchor = new ValueKey<string>("drag");
        tester.PumpWidget(new MaterialApp(home: new CustomScrollView(
            physics: new BouncingScrollPhysics(),
            slivers: [
                new SliverAppBar(
                    stretch: true,
                    expandedHeight: 100.0,
                    stretchTriggerOffset: 150.0,
                    onStretchTrigger: () =>
                    {
                        didTrigger = true;
                        return Task.CompletedTask;
                    }),
                new SliverToBoxAdapter(child: new Container(key: anchor, height: 800)),
                new SliverToBoxAdapter(child: new Container(height: 800))
            ])));

        SlowDrag(tester, anchor, new Offset(0.0, 100.0));
        tester.PumpAndSettle();
        Assert.False(didTrigger);
        SlowDrag(tester, anchor, new Offset(0.0, 300.0));
        Assert.True(didTrigger);
    }

    [Fact(DisplayName = "stretch callback not triggered without overscroll physics")]
    public void StretchCallbackNotTriggeredWithoutOverscrollPhysics()
    {
        using FrameworkDartTester tester = CreateTester();
        bool didTrigger = false;
        var anchor = new ValueKey<string>("drag");
        tester.PumpWidget(new MaterialApp(home: new CustomScrollView(
            physics: new ClampingScrollPhysics(),
            slivers: [
                new SliverAppBar(
                    stretch: true,
                    expandedHeight: 100.0,
                    stretchTriggerOffset: 150.0,
                    onStretchTrigger: () =>
                    {
                        didTrigger = true;
                        return Task.CompletedTask;
                    }),
                new SliverToBoxAdapter(child: new Container(key: anchor, height: 800)),
                new SliverToBoxAdapter(child: new Container(height: 800))
            ])));

        SlowDrag(tester, anchor, new Offset(0.0, 100.0));
        tester.PumpAndSettle();
        Assert.False(didTrigger);
        SlowDrag(tester, anchor, new Offset(0.0, 300.0));
        Assert.False(didTrigger);
    }

    [DebugOnlyFact(DisplayName = "asserts reasonable trigger offset")]
    public void AssertsReasonableTriggerOffset()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.Throws<AssertionError>(() =>
        {
            return new MaterialApp(home: new CustomScrollView(
                physics: new ClampingScrollPhysics(),
                slivers: [
                    new SliverAppBar(stretch: true, expandedHeight: 100.0, stretchTriggerOffset: -150.0),
                    new SliverToBoxAdapter(child: new Container(height: 800)),
                    new SliverToBoxAdapter(child: new Container(height: 800))
                ]));
        });
    }

    [Fact(DisplayName = "fills overscroll")]
    public void FillsOverscroll2()
    {
        using FrameworkDartTester tester = CreateTester();
        var anchor = new ValueKey<string>("drag");
        tester.PumpWidget(new MaterialApp(home: new CustomScrollView(
            physics: new BouncingScrollPhysics(),
            slivers: [
                new SliverAppBar(pinned: true, stretch: true, expandedHeight: 100.0),
                new SliverToBoxAdapter(child: new Container(key: anchor, height: 800)),
                new SliverToBoxAdapter(child: new Container(height: 800))
            ])));
        RenderSliverPinnedPersistentHeader header = tester.RenderObject<RenderSliverPinnedPersistentHeader>(
            Find.ByType<SliverAppBar>());
        Assert.Equal(100.0, header.Child!.Size.Height);
        SlowDrag(tester, anchor, new Offset(0.0, 100));
        Assert.Equal(200.0, header.Child!.Size.Height);
    }

    [Fact(DisplayName = "does not stretch without overscroll physics")]
    public void DoesNotStretchWithoutOverscrollPhysics2()
    {
        using FrameworkDartTester tester = CreateTester();
        var anchor = new ValueKey<string>("drag");
        tester.PumpWidget(new MaterialApp(home: new CustomScrollView(
            physics: new ClampingScrollPhysics(),
            slivers: [
                new SliverAppBar(pinned: true, stretch: true, expandedHeight: 100.0),
                new SliverToBoxAdapter(child: new Container(key: anchor, height: 800)),
                new SliverToBoxAdapter(child: new Container(height: 800))
            ])));
        RenderSliverPinnedPersistentHeader header = tester.RenderObject<RenderSliverPinnedPersistentHeader>(
            Find.ByType<SliverAppBar>());
        Assert.Equal(100.0, header.Child!.Size.Height);
        SlowDrag(tester, anchor, new Offset(0.0, 100));
        Assert.Equal(100.0, header.Child!.Size.Height);
    }

    [Fact(DisplayName = "fills overscroll")]
    public void FillsOverscroll3()
    {
        using FrameworkDartTester tester = CreateTester();
        var anchor = new ValueKey<string>("drag");
        tester.PumpWidget(new MaterialApp(home: new CustomScrollView(
            physics: new BouncingScrollPhysics(),
            slivers: [
                new SliverAppBar(floating: true, stretch: true, expandedHeight: 100.0),
                new SliverToBoxAdapter(child: new Container(key: anchor, height: 800)),
                new SliverToBoxAdapter(child: new Container(height: 800))
            ])));
        RenderSliverFloatingPersistentHeader header = tester.RenderObject<RenderSliverFloatingPersistentHeader>(
            Find.ByType<SliverAppBar>());
        Assert.Equal(100.0, header.Child!.Size.Height);
        SlowDrag(tester, anchor, new Offset(0.0, 100));
        Assert.Equal(200.0, header.Child!.Size.Height);
    }

    [Fact(DisplayName = "does not fill overscroll without proper physics")]
    public void DoesNotFillOverscrollWithoutProperPhysics()
    {
        using FrameworkDartTester tester = CreateTester();
        var anchor = new ValueKey<string>("drag");
        tester.PumpWidget(new MaterialApp(home: new CustomScrollView(
            physics: new ClampingScrollPhysics(),
            slivers: [
                new SliverAppBar(floating: true, stretch: true, expandedHeight: 100.0),
                new SliverToBoxAdapter(child: new Container(key: anchor, height: 800)),
                new SliverToBoxAdapter(child: new Container(height: 800))
            ])));
        RenderSliverFloatingPersistentHeader header = tester.RenderObject<RenderSliverFloatingPersistentHeader>(
            Find.ByType<SliverAppBar>());
        Assert.Equal(100.0, header.Child!.Size.Height);
        SlowDrag(tester, anchor, new Offset(0.0, 100));
        Assert.Equal(100.0, header.Child!.Size.Height);
    }

    [Fact(DisplayName = "fills overscroll")]
    public void FillsOverscroll4()
    {
        using FrameworkDartTester tester = CreateTester();
        var anchor = new ValueKey<string>("drag");
        tester.PumpWidget(new MaterialApp(home: new CustomScrollView(
            physics: new BouncingScrollPhysics(),
            slivers: [
                new SliverAppBar(floating: true, pinned: true, stretch: true, expandedHeight: 100.0),
                new SliverToBoxAdapter(child: new Container(key: anchor, height: 800)),
                new SliverToBoxAdapter(child: new Container(height: 800))
            ])));
        RenderSliverFloatingPinnedPersistentHeader header =
            tester.RenderObject<RenderSliverFloatingPinnedPersistentHeader>(Find.ByType<SliverAppBar>());
        Assert.Equal(100.0, header.Child!.Size.Height);
        SlowDrag(tester, anchor, new Offset(0.0, 100));
        Assert.Equal(200.0, header.Child!.Size.Height);
    }

    [Fact(DisplayName = "does not fill overscroll without proper physics")]
    public void DoesNotFillOverscrollWithoutProperPhysics2()
    {
        using FrameworkDartTester tester = CreateTester();
        var anchor = new ValueKey<string>("drag");
        tester.PumpWidget(new MaterialApp(home: new CustomScrollView(
            physics: new ClampingScrollPhysics(),
            slivers: [
                new SliverAppBar(pinned: true, floating: true, stretch: true, expandedHeight: 100.0),
                new SliverToBoxAdapter(child: new Container(key: anchor, height: 800)),
                new SliverToBoxAdapter(child: new Container(height: 800))
            ])));
        RenderSliverFloatingPinnedPersistentHeader header =
            tester.RenderObject<RenderSliverFloatingPinnedPersistentHeader>(Find.ByType<SliverAppBar>());
        Assert.Equal(100.0, header.Child!.Size.Height);
        SlowDrag(tester, anchor, new Offset(0.0, 100));
        Assert.Equal(100.0, header.Child!.Size.Height);
    }

    private static void VerifySliverGeometry(GlobalKey<State<StatefulWidget>> key, bool visible, double paintExtent)
    {
        var target = ((RenderSliver)key.CurrentContext!.FindRenderObject()!);
        SliverGeometry geometry = target.Geometry!;
        Assert.Equal(visible, geometry.Visible);
        Assert.Equal(paintExtent, geometry.PaintExtent);
    }
}
