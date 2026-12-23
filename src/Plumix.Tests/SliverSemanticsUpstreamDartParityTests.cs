using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/widgets/sliver_semantics_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SliverSemanticsUpstreamDartParityTests : UpstreamDartTestBase
{
    private void SetUp()
    {
        SemanticsNode.DebugResetSemanticsIdCounter();
    }

    [Fact(DisplayName = "excludeFromScrollable works correctly")]
    public void ExcludeFromScrollableWorksCorrectly()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        const double appBarExpandedHeight = 200.0;

        var scrollController = new ScrollController();
        var listChildren = Enumerable.Range(0, 30).Select<int, Widget>(i => new SizedBox(
            height: appBarExpandedHeight,
            child: new Text($"Item {i}"))).ToList();
        tester.PumpWidget(new Semantics(
            textDirection: TextDirection.Ltr,
            child: new Localizations(
                locale: new Locale("en", "us"),
                delegates: [DefaultWidgetsLocalizations.Delegate],
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new MediaQuery(
                        data: new MediaQueryData(),
                        child: new CustomScrollView(
                            controller: scrollController,
                            slivers:
                            [
                                new SliverPersistentHeader(
                                    pinned: true,
                                    @delegate: new TestSliverHeaderDelegate(
                                        label: "Semantics Test with Slivers",
                                        maxExtent: appBarExpandedHeight)),
                                SliverList.FromChildren(children: listChildren),
                            ]))))));

        // AppBar is child of node with semantic scroll actions.
        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    new TestSemantics(
                        textDirection: TextDirection.Ltr,
                        children:
                        [
                            new TestSemantics(
                                children:
                                [
                                    new TestSemantics(
                                        children:
                                        [
                                            new TestSemantics(
                                                children:
                                                [
                                                    new TestSemantics(
                                                        flags: SemanticsFlags.NamesRoute | SemanticsFlags.IsHeader,
                                                        label: "Semantics Test with Slivers",
                                                        textDirection: TextDirection.Ltr),
                                                ]),
                                            new TestSemantics(
                                                flags: SemanticsFlags.HasImplicitScrolling,
                                                actions: SemanticsActions.ScrollUp | SemanticsActions.ScrollToOffset,
                                                children:
                                                [
                                                    new TestSemantics(
                                                        label: "Item 0",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        label: "Item 1",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        flags: SemanticsFlags.IsHidden,
                                                        label: "Item 2",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        flags: SemanticsFlags.IsHidden,
                                                        label: "Item 3",
                                                        textDirection: TextDirection.Ltr),
                                                ]),
                                        ]),
                                ]),
                        ]),
                ]),
            ignoreRect: true,
            ignoreTransform: true,
            ignoreId: true);

        // Scroll down far enough to reach the pinned state of the app bar.
        scrollController.JumpTo(appBarExpandedHeight);
        tester.Pump();

        // App bar is NOT a child of node with semantic scroll actions.
        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    new TestSemantics(
                        textDirection: TextDirection.Ltr,
                        children:
                        [
                            new TestSemantics(
                                children:
                                [
                                    new TestSemantics(
                                        children:
                                        [
                                            new TestSemantics(
                                                tags: [RenderViewport.ExcludeFromScrolling],
                                                children:
                                                [
                                                    new TestSemantics(
                                                        flags: SemanticsFlags.NamesRoute | SemanticsFlags.IsHeader,
                                                        label: "Semantics Test with Slivers",
                                                        textDirection: TextDirection.Ltr),
                                                ]),
                                            new TestSemantics(
                                                actions: SemanticsActions.ScrollUp
                                                    | SemanticsActions.ScrollDown
                                                    | SemanticsActions.ScrollToOffset,
                                                flags: SemanticsFlags.HasImplicitScrolling,
                                                children:
                                                [
                                                    new TestSemantics(
                                                        label: "Item 0",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        label: "Item 1",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        label: "Item 2",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        flags: SemanticsFlags.IsHidden,
                                                        label: "Item 3",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        flags: SemanticsFlags.IsHidden,
                                                        label: "Item 4",
                                                        textDirection: TextDirection.Ltr),
                                                ]),
                                        ]),
                                ]),
                        ]),
                ]),
            ignoreRect: true,
            ignoreTransform: true,
            ignoreId: true);

        // Scroll halfway back to the top, app bar is no longer in pinned state.
        scrollController.JumpTo(appBarExpandedHeight / 2.0);
        tester.Pump();

        // AppBar is child of node with semantic scroll actions.
        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    new TestSemantics(
                        textDirection: TextDirection.Ltr,
                        children:
                        [
                            new TestSemantics(
                                children:
                                [
                                    new TestSemantics(
                                        children:
                                        [
                                            new TestSemantics(
                                                children:
                                                [
                                                    new TestSemantics(
                                                        flags: SemanticsFlags.NamesRoute | SemanticsFlags.IsHeader,
                                                        label: "Semantics Test with Slivers",
                                                        textDirection: TextDirection.Ltr),
                                                ]),
                                            new TestSemantics(
                                                flags: SemanticsFlags.HasImplicitScrolling,
                                                actions: SemanticsActions.ScrollUp
                                                    | SemanticsActions.ScrollDown
                                                    | SemanticsActions.ScrollToOffset,
                                                children:
                                                [
                                                    new TestSemantics(
                                                        label: "Item 0",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        label: "Item 1",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        label: "Item 2",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        flags: SemanticsFlags.IsHidden,
                                                        label: "Item 3",
                                                        textDirection: TextDirection.Ltr),
                                                ]),
                                        ]),
                                ]),
                        ]),
                ]),
            ignoreRect: true,
            ignoreTransform: true,
            ignoreId: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Offscreen sliver are hidden in semantics tree")]
    public void OffscreenSliverAreHiddenInSemanticsTree()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        const double containerHeight = 200.0;

        var scrollController = new ScrollController(initialScrollOffset: containerHeight * 1.5);
        var slivers = Enumerable.Range(0, 30).Select<int, Widget>(i => new SliverToBoxAdapter(child: new SizedBox(
            height: containerHeight,
            child: new Text($"Item {i}", textDirection: TextDirection.Ltr)))).ToList();
        tester.PumpWidget(new Semantics(
            textDirection: TextDirection.Ltr,
            child: new Localizations(
                locale: new Locale("en", "us"),
                delegates: [DefaultWidgetsLocalizations.Delegate],
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Center(child: new SizedBox(
                        height: containerHeight,
                        child: new CustomScrollView(controller: scrollController, slivers: slivers)))))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    new TestSemantics(
                        textDirection: TextDirection.Ltr,
                        children:
                        [
                            new TestSemantics(
                                children:
                                [
                                    new TestSemantics(
                                        children:
                                        [
                                            new TestSemantics(
                                                flags: SemanticsFlags.HasImplicitScrolling,
                                                actions: SemanticsActions.ScrollUp
                                                    | SemanticsActions.ScrollDown
                                                    | SemanticsActions.ScrollToOffset,
                                                children:
                                                [
                                                    new TestSemantics(
                                                        flags: SemanticsFlags.IsHidden,
                                                        label: "Item 0",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        label: "Item 1",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        label: "Item 2",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        flags: SemanticsFlags.IsHidden,
                                                        label: "Item 3",
                                                        textDirection: TextDirection.Ltr),
                                                ]),
                                        ]),
                                ]),
                        ]),
                ]),
            ignoreRect: true,
            ignoreTransform: true,
            ignoreId: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "SemanticsNodes of a sliver fully covered by another overlapping sliver are excluded")]
    public void SemanticsNodesOfASliverFullyCoveredByAnotherOverlappingSliverAreExcluded()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        var listChildren = Enumerable.Range(0, 10).Select<int, Widget>(i => new SizedBox(
            height: 200.0,
            child: new Text($"Item {i}", textDirection: TextDirection.Ltr))).ToList();
        var controller = new ScrollController(initialScrollOffset: 280.0);
        tester.PumpWidget(new Semantics(
            textDirection: TextDirection.Ltr,
            child: new Localizations(
                locale: new Locale("en", "us"),
                delegates: [DefaultWidgetsLocalizations.Delegate],
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new MediaQuery(
                        data: new MediaQueryData(),
                        child: new CustomScrollView(
                            slivers:
                            [
                                new SliverPersistentHeader(
                                    pinned: true,
                                    @delegate: new TestSliverHeaderDelegate(label: "AppBar")),
                                SliverList.FromChildren(children: listChildren),
                            ],
                            controller: controller))))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    new TestSemantics(
                        textDirection: TextDirection.Ltr,
                        children:
                        [
                            new TestSemantics(
                                children:
                                [
                                    new TestSemantics(
                                        children:
                                        [
                                            new TestSemantics(
                                                tags: [RenderViewport.ExcludeFromScrolling],
                                                children:
                                                [
                                                    new TestSemantics(
                                                        flags: SemanticsFlags.NamesRoute | SemanticsFlags.IsHeader,
                                                        label: "AppBar",
                                                        textDirection: TextDirection.Ltr),
                                                ]),
                                            new TestSemantics(
                                                actions: SemanticsActions.ScrollUp
                                                    | SemanticsActions.ScrollDown
                                                    | SemanticsActions.ScrollToOffset,
                                                flags: SemanticsFlags.HasImplicitScrolling,
                                                children:
                                                [
                                                    new TestSemantics(
                                                        flags: SemanticsFlags.IsHidden,
                                                        label: "Item 0",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        label: "Item 1",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        label: "Item 2",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        label: "Item 3",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        flags: SemanticsFlags.IsHidden,
                                                        label: "Item 4",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        flags: SemanticsFlags.IsHidden,
                                                        label: "Item 5",
                                                        textDirection: TextDirection.Ltr),
                                                ]),
                                        ]),
                                ]),
                        ]),
                ]),
            ignoreTransform: true,
            ignoreId: true,
            ignoreRect: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Slivers fully covered by another overlapping sliver are hidden")]
    public void SliversFullyCoveredByAnotherOverlappingSliverAreHidden()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        var controller = new ScrollController(initialScrollOffset: 280.0);
        var slivers = Enumerable.Range(0, 10).Select<int, Widget>(i => new SliverToBoxAdapter(child: new SizedBox(
            height: 200.0,
            child: new Text($"Item {i}", textDirection: TextDirection.Ltr)))).ToList();
        tester.PumpWidget(new Semantics(
            textDirection: TextDirection.Ltr,
            child: new Localizations(
                locale: new Locale("en", "us"),
                delegates: [DefaultWidgetsLocalizations.Delegate],
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new MediaQuery(
                        data: new MediaQueryData(),
                        child: new CustomScrollView(
                            controller: controller,
                            slivers:
                            [
                                new SliverPersistentHeader(
                                    pinned: true,
                                    @delegate: new TestSliverHeaderDelegate(label: "AppBar")),
                                .. slivers,
                            ]))))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    new TestSemantics(
                        textDirection: TextDirection.Ltr,
                        children:
                        [
                            new TestSemantics(
                                children:
                                [
                                    new TestSemantics(
                                        children:
                                        [
                                            new TestSemantics(
                                                tags: [RenderViewport.ExcludeFromScrolling],
                                                children:
                                                [
                                                    new TestSemantics(
                                                        flags: SemanticsFlags.NamesRoute | SemanticsFlags.IsHeader,
                                                        label: "AppBar",
                                                        textDirection: TextDirection.Ltr),
                                                ]),
                                            new TestSemantics(
                                                actions: SemanticsActions.ScrollUp
                                                    | SemanticsActions.ScrollDown
                                                    | SemanticsActions.ScrollToOffset,
                                                flags: SemanticsFlags.HasImplicitScrolling,
                                                children:
                                                [
                                                    new TestSemantics(
                                                        flags: SemanticsFlags.IsHidden,
                                                        label: "Item 0",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        label: "Item 1",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        label: "Item 2",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        label: "Item 3",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        flags: SemanticsFlags.IsHidden,
                                                        label: "Item 4",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        flags: SemanticsFlags.IsHidden,
                                                        label: "Item 5",
                                                        textDirection: TextDirection.Ltr),
                                                ]),
                                        ]),
                                ]),
                        ]),
                ]),
            ignoreTransform: true,
            ignoreRect: true,
            ignoreId: true);

        semantics.Dispose();
    }

    [Fact(DisplayName =
        "SemanticsNodes of a sliver fully covered by another overlapping sliver are excluded (reverse)")]
    public void SemanticsNodesOfASliverFullyCoveredByAnotherOverlappingSliverAreExcludedReverse()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        var listChildren = Enumerable.Range(0, 10).Select<int, Widget>(i => new SizedBox(
            height: 200.0,
            child: new Text($"Item {i}", textDirection: TextDirection.Ltr))).ToList();
        var controller = new ScrollController(initialScrollOffset: 280.0);
        tester.PumpWidget(new Semantics(
            textDirection: TextDirection.Ltr,
            child: new Localizations(
                locale: new Locale("en", "us"),
                delegates: [DefaultWidgetsLocalizations.Delegate],
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new MediaQuery(
                        data: new MediaQueryData(),
                        child: new CustomScrollView(
                            reverse: true,
                            slivers:
                            [
                                new SliverPersistentHeader(
                                    pinned: true,
                                    @delegate: new TestSliverHeaderDelegate(label: "AppBar")),
                                SliverList.FromChildren(children: listChildren),
                            ],
                            controller: controller))))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    new TestSemantics(
                        textDirection: TextDirection.Ltr,
                        children:
                        [
                            new TestSemantics(
                                children:
                                [
                                    new TestSemantics(
                                        children:
                                        [
                                            new TestSemantics(
                                                flags: SemanticsFlags.HasImplicitScrolling,
                                                actions: SemanticsActions.ScrollUp
                                                    | SemanticsActions.ScrollDown
                                                    | SemanticsActions.ScrollToOffset,
                                                children:
                                                [
                                                    new TestSemantics(
                                                        flags: SemanticsFlags.IsHidden,
                                                        label: "Item 5",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        flags: SemanticsFlags.IsHidden,
                                                        label: "Item 4",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        label: "Item 3",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        label: "Item 2",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        label: "Item 1",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        flags: SemanticsFlags.IsHidden,
                                                        label: "Item 0",
                                                        textDirection: TextDirection.Ltr),
                                                ]),
                                            new TestSemantics(
                                                tags: [RenderViewport.ExcludeFromScrolling],
                                                children:
                                                [
                                                    new TestSemantics(
                                                        flags: SemanticsFlags.NamesRoute | SemanticsFlags.IsHeader,
                                                        label: "AppBar",
                                                        textDirection: TextDirection.Ltr),
                                                ]),
                                        ]),
                                ]),
                        ]),
                ]),
            ignoreTransform: true,
            ignoreId: true,
            ignoreRect: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Slivers fully covered by another overlapping sliver are hidden (reverse)")]
    public void SliversFullyCoveredByAnotherOverlappingSliverAreHiddenReverse()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        var controller = new ScrollController(initialScrollOffset: 280.0);
        var slivers = Enumerable.Range(0, 10).Select<int, Widget>(i => new SliverToBoxAdapter(child: new SizedBox(
            height: 200.0,
            child: new Text($"Item {i}", textDirection: TextDirection.Ltr)))).ToList();
        tester.PumpWidget(new Semantics(
            textDirection: TextDirection.Ltr,
            child: new Localizations(
                locale: new Locale("en", "us"),
                delegates: [DefaultWidgetsLocalizations.Delegate],
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new MediaQuery(
                        data: new MediaQueryData(),
                        child: new CustomScrollView(
                            reverse: true,
                            controller: controller,
                            slivers:
                            [
                                new SliverPersistentHeader(
                                    pinned: true,
                                    @delegate: new TestSliverHeaderDelegate(label: "AppBar")),
                                .. slivers,
                            ]))))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    new TestSemantics(
                        textDirection: TextDirection.Ltr,
                        children:
                        [
                            new TestSemantics(
                                children:
                                [
                                    new TestSemantics(
                                        children:
                                        [
                                            new TestSemantics(
                                                flags: SemanticsFlags.HasImplicitScrolling,
                                                actions: SemanticsActions.ScrollUp
                                                    | SemanticsActions.ScrollDown
                                                    | SemanticsActions.ScrollToOffset,
                                                children:
                                                [
                                                    new TestSemantics(
                                                        flags: SemanticsFlags.IsHidden,
                                                        label: "Item 5",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        flags: SemanticsFlags.IsHidden,
                                                        label: "Item 4",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        label: "Item 3",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        label: "Item 2",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        label: "Item 1",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        flags: SemanticsFlags.IsHidden,
                                                        label: "Item 0",
                                                        textDirection: TextDirection.Ltr),
                                                ]),
                                            new TestSemantics(
                                                tags: [RenderViewport.ExcludeFromScrolling],
                                                children:
                                                [
                                                    new TestSemantics(
                                                        flags: SemanticsFlags.NamesRoute | SemanticsFlags.IsHeader,
                                                        label: "AppBar",
                                                        textDirection: TextDirection.Ltr),
                                                ]),
                                        ]),
                                ]),
                        ]),
                ]),
            ignoreTransform: true,
            ignoreId: true,
            ignoreRect: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Slivers fully covered by another overlapping sliver are hidden (with center sliver)")]
    public void SliversFullyCoveredByAnotherOverlappingSliverAreHiddenWithCenterSliver()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        var controller = new ScrollController(initialScrollOffset: 280.0);
        var forwardAppBarKey = new LabeledGlobalKey<State>("forward app bar");
        var forwardChildren = Enumerable.Range(0, 10).Select<int, Widget>(i => new SizedBox(
            height: 200.0,
            child: new Text($"Forward Item {i}", textDirection: TextDirection.Ltr))).ToList();
        var backwardChildren = Enumerable.Range(0, 10).Select<int, Widget>(i => new SizedBox(
            height: 200.0,
            child: new Text($"Backward Item {i}", textDirection: TextDirection.Ltr))).ToList();
        tester.PumpWidget(new Semantics(
            textDirection: TextDirection.Ltr,
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Localizations(
                    locale: new Locale("en", "us"),
                    delegates: [DefaultWidgetsLocalizations.Delegate],
                    child: new MediaQuery(
                        data: new MediaQueryData(),
                        child: new Scrollable(
                            controller: controller,
                            viewportBuilder: (context, offset) => new Viewport(
                                offset: offset,
                                center: forwardAppBarKey,
                                slivers:
                                [
                                    SliverList.FromChildren(children: backwardChildren),
                                    new SliverPersistentHeader(
                                        pinned: true,
                                        @delegate: new TestSliverHeaderDelegate(label: "Backward app bar")),
                                    new SliverPersistentHeader(
                                        key: forwardAppBarKey,
                                        pinned: true,
                                        @delegate: new TestSliverHeaderDelegate(label: "Forward app bar")),
                                    SliverList.FromChildren(children: forwardChildren),
                                ])))))));

        // 'Forward Item 0' is covered by app bar.
        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    new TestSemantics(
                        textDirection: TextDirection.Ltr,
                        children:
                        [
                            new TestSemantics(
                                children:
                                [
                                    new TestSemantics(
                                        children:
                                        [
                                            new TestSemantics(
                                                tags: [RenderViewport.ExcludeFromScrolling],
                                                children:
                                                [
                                                    new TestSemantics(
                                                        flags: SemanticsFlags.NamesRoute | SemanticsFlags.IsHeader,
                                                        label: "Forward app bar",
                                                        textDirection: TextDirection.Ltr),
                                                ]),
                                            new TestSemantics(
                                                actions: SemanticsActions.ScrollUp
                                                    | SemanticsActions.ScrollDown
                                                    | SemanticsActions.ScrollToOffset,
                                                flags: SemanticsFlags.HasImplicitScrolling,
                                                children:
                                                [
                                                    new TestSemantics(
                                                        flags: SemanticsFlags.IsHidden,
                                                        label: "Forward Item 0",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        label: "Forward Item 1",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        label: "Forward Item 2",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        label: "Forward Item 3",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        flags: SemanticsFlags.IsHidden,
                                                        label: "Forward Item 4",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        flags: SemanticsFlags.IsHidden,
                                                        label: "Forward Item 5",
                                                        textDirection: TextDirection.Ltr),
                                                ]),
                                        ]),
                                ]),
                        ]),
                ]),
            ignoreTransform: true,
            ignoreRect: true,
            ignoreId: true);

        controller.JumpTo(-880.0);
        tester.PumpAndSettle();

        // 'Backward Item 0' is covered by app bar.
        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    new TestSemantics(
                        textDirection: TextDirection.Ltr,
                        children:
                        [
                            new TestSemantics(
                                children:
                                [
                                    new TestSemantics(
                                        children:
                                        [
                                            new TestSemantics(
                                                flags: SemanticsFlags.HasImplicitScrolling,
                                                actions: SemanticsActions.ScrollUp
                                                    | SemanticsActions.ScrollDown
                                                    | SemanticsActions.ScrollToOffset,
                                                children:
                                                [
                                                    new TestSemantics(
                                                        flags: SemanticsFlags.IsHidden,
                                                        label: "Backward Item 5",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        flags: SemanticsFlags.IsHidden,
                                                        label: "Backward Item 4",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        label: "Backward Item 3",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        label: "Backward Item 2",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        label: "Backward Item 1",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        flags: SemanticsFlags.IsHidden,
                                                        label: "Backward Item 0",
                                                        textDirection: TextDirection.Ltr),
                                                ]),
                                            new TestSemantics(
                                                tags: [RenderViewport.ExcludeFromScrolling],
                                                children:
                                                [
                                                    new TestSemantics(
                                                        flags: SemanticsFlags.NamesRoute | SemanticsFlags.IsHeader,
                                                        label: "Backward app bar",
                                                        textDirection: TextDirection.Ltr),
                                                ]),
                                        ]),
                                ]),
                        ]),
                ]),
            ignoreTransform: true,
            ignoreRect: true,
            ignoreId: true);

        semantics.Dispose();
    }

    private sealed class TestSliverHeaderDelegate : SliverPersistentHeaderDelegate
    {
        public string Label { get; }

        public override double MaxExtent { get; }

        public TestSliverHeaderDelegate(string label, double maxExtent = 100.0)
        {
            Label = label;
            MaxExtent = maxExtent;
        }

        public override double MinExtent => 56.0;

        public override Widget Build(BuildContext context, double shrinkOffset, bool overlapsContent)
        {
            return SizedBox.Expand(child: new Align(child: new Semantics(
                container: true,
                explicitChildNodes: true,
                child: new Semantics(
                    namesRoute: true,
                    header: true,
                    child: new Text(Label, textDirection: TextDirection.Ltr)))));
        }

        public override bool ShouldRebuild(SliverPersistentHeaderDelegate oldDelegate) =>
            ((TestSliverHeaderDelegate)oldDelegate).Label != Label
            || ((TestSliverHeaderDelegate)oldDelegate).MaxExtent != MaxExtent;
    }
}
