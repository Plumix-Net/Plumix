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

// Dart parity source: material_ui/test/flexible_space_bar_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class FlexibleSpaceBarUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "FlexibleSpaceBar centers title on iOS")]
    public void FlexibleSpaceBarCentersTitleOnIOS()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(platform: TargetPlatform.Android),
            home: new Scaffold(appBar: new AppBar(flexibleSpace: new FlexibleSpaceBar(title: new Text("X"))))));

        Finder title = Find.Text("X");
        Offset center = tester.GetCenter(title);
        Size size = tester.GetSize(title);
        Assert.True(center.Dx < 400.0 - size.Width / 2.0);

        foreach (var platform in ((TargetPlatform[])[TargetPlatform.IOS, TargetPlatform.MacOS]))
        {
            // Clear the widget tree to avoid animating between platforms.
            tester.PumpWidget(new Container(key: new UniqueKey()));

            tester.PumpWidget(new MaterialApp(
                theme: new ThemeData(platform: platform),
                home: new Scaffold(appBar: new AppBar(flexibleSpace: new FlexibleSpaceBar(title: new Text("X"))))));

            center = tester.GetCenter(title);
            size = tester.GetSize(title);
            Assert.True(center.Dx > 400.0 - size.Width / 2.0);
            Assert.True(center.Dx < 400.0 + size.Width / 2.0);
        }
    }

    [Fact(DisplayName = "Material3 - FlexibleSpaceBarSettings provides settings to a FlexibleSpaceBar")]
    public void Material3FlexibleSpaceBarSettingsProvidesSettingsToAFlexibleSpaceBar()
    {
        using FrameworkDartTester tester = CreateTester();
        double minExtent = 100.0;
        double initExtent = 200.0;
        double maxExtent = 300.0;
        double alpha = 0.5;

        var customSettings = ((FlexibleSpaceBarSettings)FlexibleSpaceBar.CreateSettings(
            currentExtent: initExtent,
            minExtent: minExtent,
            maxExtent: maxExtent,
            toolbarOpacity: alpha,
            child: new AppBar(flexibleSpace: new FlexibleSpaceBar(
                title: new Text("title"),
                background: new Text("X2"),
                collapseMode: CollapseMode.Pin))));

        var dragTarget = new ValueKey<string>("orange box");

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new CustomScrollView(
            key: dragTarget,
            primary: true,
            slivers: [
                new SliverPersistentHeader(
                    floating: true,
                    pinned: true,
                    @delegate: new TestDelegate(settings: customSettings)),
                new SliverToBoxAdapter(child: new Container(height: 1200.0, color: MaterialColors.Orange[400]))
            ]))));

        RenderBox clipRect = tester.RenderObject<RenderBox>(Find.ByType<ClipRect>().At(1));
        Transform transform = tester.FirstWidget<Transform>(Find.Descendant(
            of: Find.ByType<FlexibleSpaceBar>(),
            matching: Find.ByType<Transform>()));

        // The current (200) is half way between the min (100) and max (300) and the
        // lerp values used to calculate the scale are 1 and 1.5, so we check for 1.25.
        Assert.Equal(1.25, transform.Matrix.GetMaxScaleOnAxis());

        // The space bar rect always starts fully expanded.
        Assert.Equal(maxExtent, clipRect.Size.Height);

        Element actionTextBox = tester.Element(Find.Text("title"));
        var textWidget = ((Text)actionTextBox.Widget);
        DefaultTextStyle defaultTextStyle = DefaultTextStyle.Of(actionTextBox);

        TextStyle effectiveStyle = defaultTextStyle.Style.Merge(textWidget.Style);
        Assert.Equal(128, effectiveStyle.Color?.Alpha); // Which is alpha of .5

        // We drag up to fully collapse the space bar.
        tester.Drag(Find.ByKey(dragTarget), new Offset(0, -400.0));
        tester.PumpAndSettle();

        Assert.Equal(minExtent, clipRect.Size.Height);
    }

    [Fact(DisplayName = "Material2 - FlexibleSpaceBarSettings provides settings to a FlexibleSpaceBar")]
    public void Material2FlexibleSpaceBarSettingsProvidesSettingsToAFlexibleSpaceBar()
    {
        using FrameworkDartTester tester = CreateTester();
        double minExtent = 100.0;
        double initExtent = 200.0;
        double maxExtent = 300.0;
        double alpha = 0.5;

        var customSettings = ((FlexibleSpaceBarSettings)FlexibleSpaceBar.CreateSettings(
            currentExtent: initExtent,
            minExtent: minExtent,
            maxExtent: maxExtent,
            toolbarOpacity: alpha,
            child: new AppBar(flexibleSpace: new FlexibleSpaceBar(
                title: new Text("title"),
                background: new Text("X2"),
                collapseMode: CollapseMode.Pin))));

        var dragTarget = new ValueKey<string>("orange box");

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(body: new CustomScrollView(
                key: dragTarget,
                primary: true,
                slivers: [
                    new SliverPersistentHeader(
                        floating: true,
                        pinned: true,
                        @delegate: new TestDelegate(settings: customSettings)),
                    new SliverToBoxAdapter(child: new Container(height: 1200.0, color: MaterialColors.Orange[400]))
                ]))));

        RenderBox clipRect = tester.RenderObject<RenderBox>(Find.ByType<ClipRect>().First);
        Transform transform = tester.FirstWidget<Transform>(Find.Descendant(
            of: Find.ByType<FlexibleSpaceBar>(),
            matching: Find.ByType<Transform>()));

        // The current (200) is half way between the min (100) and max (300) and the
        // lerp values used to calculate the scale are 1 and 1.5, so we check for 1.25.
        Assert.Equal(1.25, transform.Matrix.GetMaxScaleOnAxis());

        // The space bar rect always starts fully expanded.
        Assert.Equal(maxExtent, clipRect.Size.Height);

        Element actionTextBox = tester.Element(Find.Text("title"));
        var textWidget = ((Text)actionTextBox.Widget);
        DefaultTextStyle defaultTextStyle = DefaultTextStyle.Of(actionTextBox);

        TextStyle effectiveStyle = defaultTextStyle.Style.Merge(textWidget.Style);
        Assert.Equal(128, effectiveStyle.Color?.Alpha); // Which is alpha of .5

        // We drag up to fully collapse the space bar.
        tester.Drag(Find.ByKey(dragTarget), new Offset(0, -400.0));
        tester.PumpAndSettle();

        Assert.Equal(minExtent, clipRect.Size.Height);
    }

    [Fact(DisplayName = "FlexibleSpaceBar.background is visible when using height other than kToolbarHeight")]
    public void FlexibleSpaceBarBackgroundIsVisibleWhenUsingHeightOtherThanKToolbarHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/80451
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            appBar: new AppBar(
                toolbarHeight: 300,
                flexibleSpace: new FlexibleSpaceBar(
                    title: new Text("Title"),
                    background: new Text("Background"),
                    collapseMode: CollapseMode.Pin)),
            body: new CustomScrollView(
                primary: true,
                slivers: [
                    new SliverToBoxAdapter(child: new Container(height: 1200.0, color: MaterialColors.Orange[400]))
                ]))));

        var backgroundOpacity = tester.FirstWidget<FlexibleSpaceHeaderOpacity>(
            Find.ByType<FlexibleSpaceHeaderOpacity>());
        Assert.Equal(1.0, backgroundOpacity.Opacity);
    }

    [Theory(DisplayName = "Material2/Material3 - Collapsed FlexibleSpaceBar has correct semantics")]
    [InlineData(true)]
    [InlineData(false)]
    public void CollapsedFlexibleSpaceBarHasCorrectSemantics(bool material3)
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        double expandedHeight = 200;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: material3),
            home: new Scaffold(body: new CustomScrollView(slivers: [
            new SliverAppBar(
                pinned: true,
                expandedHeight: expandedHeight,
                title: new Text("Title"),
                flexibleSpace: new FlexibleSpaceBar(background: new Text("Expanded title"))),
            SliverList.Builder(
                itemCount: 50,
                itemBuilder: (_, index) =>
                {
                    return new SizedBox(height: 200, child: new Center(child: new Text($"Item {index}")));
                })
        ]))));

        var expectedSemantics = TestSemantics.Root(children: [
            TestSemantics.RootChild(
                id: 1,
                rect: TestSemantics.FullScreen,
                children: [
                    new TestSemantics(
                        id: 2,
                        rect: TestSemantics.FullScreen,
                        children: [
                            new TestSemantics(
                                id: 3,
                                rect: TestSemantics.FullScreen,
                                flags: SemanticsFlags.ScopesRoute,
                                children: [
                                    new TestSemantics(
                                        id: 4,
                                        rect: TestSemantics.FullScreen,
                                        children: [
                                            new TestSemantics(
                                                id: 9,
                                                rect: Rect.FromLTRB(0.0, 0.0, 800.0, expandedHeight),
                                                children: [
                                                    new TestSemantics(
                                                        id: 12,
                                                        rect: Rect.FromLTRB(0.0, 0.0, 800.0, 200.0),
                                                        children: [
                                                            new TestSemantics(
                                                                id: 13,
                                                                rect: Rect.FromLTRB(
                                                                    0.0,
                                                                    0.0,
                                                                    (material3 ? 110.0 : 100.0),
                                                                    (material3 ? 28.0 : 20.0)),
                                                                flags: SemanticsFlags.IsHeader
                                                                | SemanticsFlags.NamesRoute,
                                                                label: "Title",
                                                                textDirection: TextDirection.Ltr)
                                                        ]),
                                                    new TestSemantics(
                                                        id: 10,
                                                        rect: Rect.FromLTRB(0.0, 0.0, 800.0, 200.0),
                                                        children: [
                                                            new TestSemantics(
                                                                id: 11,
                                                                rect: Rect.FromLTRB(0.0, 0.0, 800.0, expandedHeight),
                                                                label: "Expanded title",
                                                                textDirection: TextDirection.Ltr)
                                                        ])
                                                ]),
                                            new TestSemantics(
                                                id: 14,
                                                flags: SemanticsFlags.HasImplicitScrolling,
                                                rect: TestSemantics.FullScreen,
                                                actions: SemanticsActions.ScrollUp | SemanticsActions.ScrollToOffset,
                                                children: [
                                                    new TestSemantics(
                                                        id: 5,
                                                        rect: Rect.FromLTRB(0.0, 0.0, 800.0, 200.0),
                                                        label: "Item 0",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        id: 6,
                                                        rect: Rect.FromLTRB(0.0, 0.0, 800.0, 200.0),
                                                        label: "Item 1",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        id: 7,
                                                        rect: Rect.FromLTRB(0.0, 0.0, 800.0, 200.0),
                                                        flags: SemanticsFlags.IsHidden,
                                                        label: "Item 2",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        id: 8,
                                                        rect: Rect.FromLTRB(0.0, 0.0, 800.0, 50.0),
                                                        flags: SemanticsFlags.IsHidden,
                                                        label: "Item 3",
                                                        textDirection: TextDirection.Ltr)
                                                ])
                                        ])
                                ])
                        ])
                ])
        ]);

        semantics.ExpectHasSemantics(expectedSemantics, ignoreTransform: true);

        // We drag up to fully collapse the space bar.
        tester.Drag(Find.Text("Item 1"), new Offset(0, -600.0));
        tester.PumpAndSettle();

        expectedSemantics = TestSemantics.Root(children: [
            TestSemantics.RootChild(
                id: 1,
                rect: TestSemantics.FullScreen,
                children: [
                    new TestSemantics(
                        id: 2,
                        rect: TestSemantics.FullScreen,
                        children: [
                            new TestSemantics(
                                id: 3,
                                rect: TestSemantics.FullScreen,
                                flags: SemanticsFlags.ScopesRoute,
                                children: [
                                    new TestSemantics(
                                        id: 4,
                                        rect: TestSemantics.FullScreen,
                                        children: [
                                            new TestSemantics(
                                                id: 9,
                                                rect: Rect.FromLTRB(0.0, 0.0, 800.0, 56.0),
                                                children: [
                                                    new TestSemantics(
                                                        id: 12,
                                                        rect: Rect.FromLTRB(0.0, 0.0, 800.0, 56.0),
                                                        children: [
                                                            new TestSemantics(
                                                                id: 13,
                                                                rect: Rect.FromLTRB(
                                                                    0.0,
                                                                    0.0,
                                                                    (material3 ? 110.0 : 100.0),
                                                                    (material3 ? 28.0 : 20.0)),
                                                                flags: SemanticsFlags.IsHeader
                                                                | SemanticsFlags.NamesRoute,
                                                                label: "Title",
                                                                textDirection: TextDirection.Ltr)
                                                        ]),
                                                    new TestSemantics(
                                                        id: 10,
                                                        rect: Rect.FromLTRB(0.0, 0.0, 800.0, 56.0),
                                                        children: [
                                                            new TestSemantics(
                                                                id: 11,
                                                                rect: Rect.FromLTRB(0.0, 36.0, 800.0, 92.0),
                                                                label: "Expanded title",
                                                                textDirection: TextDirection.Ltr)
                                                        ])
                                                ]),
                                            new TestSemantics(
                                                id: 14,
                                                flags: SemanticsFlags.HasImplicitScrolling,
                                                rect: TestSemantics.FullScreen,
                                                actions: SemanticsActions.ScrollUp
                                                | SemanticsActions.ScrollDown
                                                | SemanticsActions.ScrollToOffset,
                                                children: [
                                                    new TestSemantics(
                                                        id: 5,
                                                        rect: Rect.FromLTRB(0.0, 150.0, 800.0, 200.0),
                                                        flags: SemanticsFlags.IsHidden,
                                                        label: "Item 0",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        id: 6,
                                                        rect: Rect.FromLTRB(0.0, 0.0, 800.0, 200.0),
                                                        flags: SemanticsFlags.IsHidden,
                                                        label: "Item 1",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        id: 7,
                                                        rect: Rect.FromLTRB(0.0, 56.0, 800.0, 200.0),
                                                        label: "Item 2",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        id: 8,
                                                        rect: Rect.FromLTRB(0.0, 0.0, 800.0, 200.0),
                                                        label: "Item 3",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        id: 15,
                                                        rect: Rect.FromLTRB(0.0, 0.0, 800.0, 200.0),
                                                        label: "Item 4",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        id: 16,
                                                        rect: Rect.FromLTRB(0.0, 0.0, 800.0, 200.0),
                                                        flags: SemanticsFlags.IsHidden,
                                                        label: "Item 5",
                                                        textDirection: TextDirection.Ltr),
                                                    new TestSemantics(
                                                        id: 17,
                                                        rect: Rect.FromLTRB(0.0, 0.0, 800.0, 50.0),
                                                        flags: SemanticsFlags.IsHidden,
                                                        label: "Item 6",
                                                        textDirection: TextDirection.Ltr)
                                                ])
                                        ])
                                ])
                        ])
                ])
        ]);

        semantics.ExpectHasSemantics(expectedSemantics, ignoreTransform: true);

        semantics.Dispose();
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/14227
    [Fact(DisplayName = "Material3 - FlexibleSpaceBar sets width constraints for the title")]
    public void Material3FlexibleSpaceBarSetsWidthConstraintsForTheTitle()
    {
        using FrameworkDartTester tester = CreateTester();
        double titleFontSize = 20.0;
        double height = 300.0;
        double width = default;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Builder(builder: context =>
        {
            width = MediaQuery.SizeOf(context).Width;
            return new CustomScrollView(slivers: [
                new SliverAppBar(
                    expandedHeight: height,
                    pinned: true,
                    stretch: true,
                    flexibleSpace: new FlexibleSpaceBar(
                        titlePadding: EdgeInsets.Zero,
                        title: new Text(
                            string.Concat(Enumerable.Repeat("X", 2000)),
                            maxLines: 1,
                            overflow: TextOverflow.Ellipsis,
                            style: new TextStyle(FontSize: titleFontSize, Height: 1.0)),
                        centerTitle: false))
            ]);
        }))));

        double textWidth = width;
        // The title is scaled and transformed to be 1.5 times bigger, when the
        // FlexibleSpaceBar is fully expanded, thus we expect the width to be
        // 1.5 times smaller than the full width. The height of the text is the same
        // as the font size, with 10 dps bottom margin.
        Near(
            Rect.FromLTRB(0, height - titleFontSize - 10, textWidth, height),
            tester.GetRect(Find.ByType<Text>()),
            0.0001);
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/14227
    [Fact(DisplayName = "Material2 - FlexibleSpaceBar sets width constraints for the title")]
    public void Material2FlexibleSpaceBarSetsWidthConstraintsForTheTitle()
    {
        using FrameworkDartTester tester = CreateTester();
        double titleFontSize = 20.0;
        double height = 300.0;
        double width = default;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(body: new Builder(builder: context =>
            {
                width = MediaQuery.SizeOf(context).Width;
                return new CustomScrollView(slivers: [
                    new SliverAppBar(
                        expandedHeight: height,
                        pinned: true,
                        stretch: true,
                        flexibleSpace: new FlexibleSpaceBar(
                            titlePadding: EdgeInsets.Zero,
                            title: new Text(
                                string.Concat(Enumerable.Repeat("X", 2000)),
                                maxLines: 1,
                                overflow: TextOverflow.Ellipsis,
                                style: new TextStyle(FontSize: titleFontSize)),
                            centerTitle: false))
                ]);
            }))));

        double textWidth = width;
        // The title is scaled and transformed to be 1.5 times bigger, when the
        // FlexibleSpaceBar is fully expanded, thus we expect the width to be
        // 1.5 times smaller than the full width. The height of the text is the same
        // as the font size, with 10 dps bottom margin.
        Near(
            Rect.FromLTRB(0, height - titleFontSize - 10, textWidth, height),
            tester.GetRect(Find.ByType<Text>()),
            0.0001);
    }

    [Fact(DisplayName = "Material3 - FlexibleSpaceBar sets constraints for the title - override expandedTitleScale")]
    public void Material3FlexibleSpaceBarSetsConstraintsForTheTitleOverrideExpandedTitleScale()
    {
        using FrameworkDartTester tester = CreateTester();
        double titleFontSize = 20.0;
        double height = 300.0;
        double expandedTitleScale = 3.0;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new CustomScrollView(slivers: [
            new SliverAppBar(
                expandedHeight: height,
                pinned: true,
                stretch: true,
                flexibleSpace: new FlexibleSpaceBar(
                    expandedTitleScale: expandedTitleScale,
                    titlePadding: EdgeInsets.Zero,
                    title: new Text(
                        string.Concat(Enumerable.Repeat("X", 41)),
                        maxLines: 1,
                        overflow: TextOverflow.Ellipsis,
                        style: new TextStyle(FontSize: titleFontSize, Height: 1.0)),
                    centerTitle: false)),
            SliverList.Builder(
                itemCount: 3,
                itemBuilder: (_, index) =>
                {
                    return new SizedBox(height: 200.0, child: new Center(child: new Text($"Item {index}")));
                })
        ]))));

        // We drag up to fully collapse the space bar.
        tester.Drag(Find.Text("Item 0"), new Offset(0, -600.0));
        tester.PumpAndSettle();

        Finder title = Find.ByType<Text>().First;
        double collapsedWidth = tester.GetRect(title).Width;

        // We drag down to fully expand the space bar.
        tester.Drag(Find.Text("Item 2"), new Offset(0, 600.0));
        tester.PumpAndSettle();

        // The title is shifted by this margin to maintain the position of the
        // bottom edge.
        double bottomMargin = titleFontSize * (expandedTitleScale - 1);

        double textWidth = collapsedWidth;
        // The title is scaled and transformed to be 3 times bigger, when the
        // FlexibleSpaceBar is fully expanded, thus we expect the width to be
        // 3 times smaller than the full width. The height of the text is the same
        // as the font size, with 40 dps bottom margin to maintain its bottom position.
        Near(
            Rect.FromLTRB(0, height - titleFontSize - bottomMargin, textWidth, height),
            tester.GetRect(title),
            0.0001);
    }

    [Fact(DisplayName = "Material2 - FlexibleSpaceBar sets constraints for the title - override expandedTitleScale")]
    public void Material2FlexibleSpaceBarSetsConstraintsForTheTitleOverrideExpandedTitleScale()
    {
        using FrameworkDartTester tester = CreateTester();
        double titleFontSize = 20.0;
        double height = 300.0;
        double expandedTitleScale = 3.0;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(body: new CustomScrollView(slivers: [
                new SliverAppBar(
                    expandedHeight: height,
                    pinned: true,
                    stretch: true,
                    flexibleSpace: new FlexibleSpaceBar(
                        expandedTitleScale: expandedTitleScale,
                        titlePadding: EdgeInsets.Zero,
                        title: new Text(
                            string.Concat(Enumerable.Repeat("X", 41)),
                            maxLines: 1,
                            overflow: TextOverflow.Ellipsis,
                            style: new TextStyle(FontSize: titleFontSize)),
                        centerTitle: false)),
                SliverList.Builder(
                    itemCount: 3,
                    itemBuilder: (_, index) =>
                    {
                        return new SizedBox(height: 200.0, child: new Center(child: new Text($"Item {index}")));
                    })
            ]))));

        // We drag up to fully collapse the space bar.
        tester.Drag(Find.Text("Item 0"), new Offset(0, -600.0));
        tester.PumpAndSettle();

        Finder title = Find.ByType<Text>().First;
        double collapsedWidth = tester.GetRect(title).Width;

        // We drag down to fully expand the space bar.
        tester.Drag(Find.Text("Item 2"), new Offset(0, 600.0));
        tester.PumpAndSettle();

        // The title is shifted by this margin to maintain the position of the
        // bottom edge.
        double bottomMargin = titleFontSize * (expandedTitleScale - 1);

        double textWidth = collapsedWidth;
        // The title is scaled and transformed to be 3 times bigger, when the
        // FlexibleSpaceBar is fully expanded, thus we expect the width to be
        // 3 times smaller than the full width. The height of the text is the same
        // as the font size, with 40 dps bottom margin to maintain its bottom position.
        Near(
            Rect.FromLTRB(0, height - titleFontSize - bottomMargin, textWidth, height),
            tester.GetRect(title),
            0.0001);
    }

    [Theory(DisplayName = "Material2/Material3 - FlexibleSpaceBar scaled title")]
    [InlineData(true)]
    [InlineData(false)]
    public void FlexibleSpaceBarScaledTitle(bool material3)
    {
        using FrameworkDartTester tester = CreateTester();
        double titleFontSize = 20.0;
        double height = 300.0;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: material3),
            home: new Scaffold(body: new CustomScrollView(slivers: [
            new SliverAppBar(
                expandedHeight: height,
                pinned: true,
                stretch: true,
                flexibleSpace: new RepaintBoundary(child: new FlexibleSpaceBar(
                    title: new Text("X", style: new TextStyle(FontSize: titleFontSize)),
                    centerTitle: false))),
            SliverList.Builder(
                itemCount: 3,
                itemBuilder: (_, index) =>
                {
                    return new SizedBox(height: 200.0, child: new Center(child: new Text($"Item {index}")));
                })
        ]))));

        // We drag up to fully collapse the space bar.
        tester.Drag(Find.Text("Item 0"), new Offset(0, -600.0));
        tester.PumpAndSettle();

        Finder flexibleSpaceBar = Find.Ancestor(
            of: Find.ByType<FlexibleSpaceBar>(),
            matching: Find.ByType<RepaintBoundary>().First);
        // golden: matchesGoldenFile('flexible_space_bar.m3.expanded_title_scale_default.collapsed.png')

        // We drag down to fully expand the space bar.
        tester.Drag(Find.Text("Item 2"), new Offset(0, 600.0));
        tester.PumpAndSettle();

        // golden: matchesGoldenFile('flexible_space_bar.m3.expanded_title_scale_default.expanded.png')
    }

    [Theory(DisplayName = "Material2/Material3 - FlexibleSpaceBar scaled title - override expandedTitleScale")]
    [InlineData(true)]
    [InlineData(false)]
    public void FlexibleSpaceBarScaledTitleOverrideExpandedTitleScale(bool material3)
    {
        using FrameworkDartTester tester = CreateTester();
        double titleFontSize = 20.0;
        double height = 300.0;
        double expandedTitleScale = 3.0;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: material3),
            home: new Scaffold(body: new CustomScrollView(slivers: [
            new SliverAppBar(
                expandedHeight: height,
                pinned: true,
                stretch: true,
                flexibleSpace: new RepaintBoundary(child: new FlexibleSpaceBar(
                    title: new Text("X", style: new TextStyle(FontSize: titleFontSize)),
                    centerTitle: false,
                    expandedTitleScale: expandedTitleScale))),
            SliverList.Builder(
                itemCount: 3,
                itemBuilder: (_, index) =>
                {
                    return new SizedBox(height: 200.0, child: new Center(child: new Text($"Item {index}")));
                })
        ]))));

        // We drag up to fully collapse the space bar.
        tester.Drag(Find.Text("Item 0"), new Offset(0, -600.0));
        tester.PumpAndSettle();

        Finder flexibleSpaceBar = Find.Ancestor(
            of: Find.ByType<FlexibleSpaceBar>(),
            matching: Find.ByType<RepaintBoundary>().First);
        // This should match the default behavior
        // golden: matchesGoldenFile('flexible_space_bar.m3.expanded_title_scale_default.collapsed.png')

        // We drag down to fully expand the space bar.
        tester.Drag(Find.Text("Item 2"), new Offset(0, 600.0));
        tester.PumpAndSettle();

        // golden: matchesGoldenFile('flexible_space_bar.m3.expanded_title_scale_override.expanded.png')
    }

    [Theory(DisplayName = "Material2/Material3 - FlexibleSpaceBar titlePadding defaults")]
    [InlineData(true)]
    [InlineData(false)]
    public void FlexibleSpaceBarTitlePaddingDefaults(bool material3)
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(TargetPlatform platform, bool? centerTitle)
        {
            return new MaterialApp(
                theme: new ThemeData(platform: platform, useMaterial3: material3),
                home: new Scaffold(appBar: new AppBar(flexibleSpace: new FlexibleSpaceBar(
                    centerTitle: centerTitle,
                    title: new Text("X")))));
        }

        Finder title = Find.Text("X");
        Finder flexibleSpaceBar = Find.ByType<FlexibleSpaceBar>();
        Offset GetTitleBottomLeft()
        {
            return new Offset(
                tester.GetTopLeft(title).Dx,
                tester.GetBottomRight(flexibleSpaceBar).Dy - tester.GetBottomRight(title).Dy);
        }

        tester.PumpWidget(BuildFrame(TargetPlatform.Android, null));
        Assert.Equal(new Offset(72.0, 16.0), GetTitleBottomLeft());

        tester.PumpWidget(BuildFrame(TargetPlatform.Android, true));
        Assert.Equal(new Offset((material3 ? 389.0 : 390.0), 16.0), GetTitleBottomLeft());

        // Clear the widget tree to avoid animating between Android and iOS.
        tester.PumpWidget(new Container(key: new UniqueKey()));

        tester.PumpWidget(BuildFrame(TargetPlatform.IOS, null));
        Assert.Equal(new Offset((material3 ? 389.0 : 390.0), 16.0), GetTitleBottomLeft());

        tester.PumpWidget(BuildFrame(TargetPlatform.IOS, false));
        Assert.Equal(new Offset(72.0, 16.0), GetTitleBottomLeft());

        // Clear the widget tree to avoid animating between iOS and macOS.
        tester.PumpWidget(new Container(key: new UniqueKey()));

        tester.PumpWidget(BuildFrame(TargetPlatform.MacOS, null));
        Assert.Equal(new Offset((material3 ? 389.0 : 390.0), 16.0), GetTitleBottomLeft());

        tester.PumpWidget(BuildFrame(TargetPlatform.MacOS, false));
        Assert.Equal(new Offset(72.0, 16.0), GetTitleBottomLeft());
    }

    [Theory(DisplayName = "Material2/Material3 - FlexibleSpaceBar titlePadding override")]
    [InlineData(true)]
    [InlineData(false)]
    public void FlexibleSpaceBarTitlePaddingOverride(bool material3)
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(TargetPlatform platform, bool? centerTitle)
        {
            return new MaterialApp(
                theme: new ThemeData(platform: platform, useMaterial3: material3),
                home: new Scaffold(appBar: new AppBar(flexibleSpace: new FlexibleSpaceBar(
                    titlePadding: EdgeInsets.Zero,
                    centerTitle: centerTitle,
                    title: new Text("X")))));
        }

        Finder title = Find.Text("X");
        Finder flexibleSpaceBar = Find.ByType<FlexibleSpaceBar>();
        Offset GetTitleBottomLeft()
        {
            return new Offset(
                tester.GetTopLeft(title).Dx,
                tester.GetBottomRight(flexibleSpaceBar).Dy - tester.GetBottomRight(title).Dy);
        }

        tester.PumpWidget(BuildFrame(TargetPlatform.Android, null));
        Assert.Equal(Offset.Zero, GetTitleBottomLeft());

        tester.PumpWidget(BuildFrame(TargetPlatform.Android, true));
        Assert.Equal(new Offset((material3 ? 389.0 : 390.0), 0.0), GetTitleBottomLeft());

        // Clear the widget tree to avoid animating between platforms.
        tester.PumpWidget(new Container(key: new UniqueKey()));

        tester.PumpWidget(BuildFrame(TargetPlatform.IOS, null));
        Assert.Equal(new Offset((material3 ? 389.0 : 390.0), 0.0), GetTitleBottomLeft());

        tester.PumpWidget(BuildFrame(TargetPlatform.IOS, false));
        Assert.Equal(Offset.Zero, GetTitleBottomLeft());

        // Clear the widget tree to avoid animating between platforms.
        tester.PumpWidget(new Container(key: new UniqueKey()));

        tester.PumpWidget(BuildFrame(TargetPlatform.MacOS, null));
        Assert.Equal(new Offset((material3 ? 389.0 : 390.0), 0.0), GetTitleBottomLeft());

        tester.PumpWidget(BuildFrame(TargetPlatform.MacOS, false));
        Assert.Equal(Offset.Zero, GetTitleBottomLeft());

        // Clear the widget tree to avoid animating between platforms.
        tester.PumpWidget(new Container(key: new UniqueKey()));

        tester.PumpWidget(BuildFrame(TargetPlatform.Windows, null));
        Assert.Equal(Offset.Zero, GetTitleBottomLeft());

        tester.PumpWidget(BuildFrame(TargetPlatform.Windows, true));
        Assert.Equal(new Offset((material3 ? 389.0 : 390.0), 0.0), GetTitleBottomLeft());

        // Clear the widget tree to avoid animating between platforms.
        tester.PumpWidget(new Container(key: new UniqueKey()));

        tester.PumpWidget(BuildFrame(TargetPlatform.Linux, null));
        Assert.Equal(Offset.Zero, GetTitleBottomLeft());

        tester.PumpWidget(BuildFrame(TargetPlatform.Linux, true));
        Assert.Equal(new Offset((material3 ? 389.0 : 390.0), 0.0), GetTitleBottomLeft());
    }

    [Fact(DisplayName = "FlexibleSpaceBar rebuilds when scrolling.")]
    public void FlexibleSpaceBarRebuildsWhenScrolling()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new SubCategoryScreenView(),
            theme: new ThemeData(pageTransitionsTheme: new PageTransitionsTheme(
                builders: new Dictionary<TargetPlatform, PageTransitionsBuilder>
                {
                    [TargetPlatform.Android] = new ZoomPageTransitionsBuilder(),
                }))));

        Assert.Equal(1, RenderRebuildTracker.Count);
        OpacityLayer value1 = Assert.IsAssignableFrom<OpacityLayer>(
            tester.Layers.Last(element => element is OpacityLayer));
        Assert.Equal(255, value1.Alpha);

        // We drag up to fully collapse the space bar.
        for (int i = 0; i < 9; i++)
        {
            tester.Drag(Find.ByKey(SubCategoryScreenView.ScrollKey), new Offset(0, -50.0));
            tester.PumpAndSettle();
        }

        OpacityLayer value2 = Assert.IsAssignableFrom<OpacityLayer>(
            tester.Layers.Last(element => element is OpacityLayer));
        Assert.True(value2.Alpha < 255);

        for (int i = 0; i < 11; i++)
        {
            tester.Drag(Find.ByKey(SubCategoryScreenView.ScrollKey), new Offset(0, -50.0));
            tester.PumpAndSettle();
        }

        Assert.True(RenderRebuildTracker.Count > 1);
        Assert.Empty(tester.Layers.OfType<OpacityLayer>());
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/132030.
    [Fact(DisplayName = "FlexibleSpaceBarSettings.hasLeading provides a gap between leading and title")]
    public void FlexibleSpaceBarSettingsHasLeadingProvidesAGapBetweenLeadingAndTitle()
    {
        using FrameworkDartTester tester = CreateTester();
        var customSettings = ((FlexibleSpaceBarSettings)FlexibleSpaceBar.CreateSettings(
            currentExtent: 200.0,
            hasLeading: true,
            child: new AppBar(
                leading: new Icon(Icons.Menu),
                flexibleSpace: new FlexibleSpaceBar(
                    title: new Text(string.Concat(Enumerable.Repeat("title ", 10))),
                    centerTitle: false))));

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new CustomScrollView(slivers: [
            new SliverPersistentHeader(
                floating: true,
                pinned: true,
                @delegate: new TestDelegate(settings: customSettings)),
            new SliverToBoxAdapter(child: new Container(height: 1200.0, color: MaterialColors.Orange[400]))
        ]))));

        tester.PumpAndSettle();
        Near(72.0, tester.GetTopLeft(Find.ByType<Text>()).Dx, 0.01);
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/135698.
    [Theory(DisplayName = "_FlexibleSpaceHeaderOpacity with near zero opacity avoids compositing")]
    [MemberData(nameof(TargetPlatformVariant.MobileData), MemberType = typeof(TargetPlatformVariant))]
    public void FlexibleSpaceHeaderOpacityWithNearZeroOpacityAvoidsCompositing(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new NestedScrollView(
            headerSliverBuilder: (context, _) =>
            {
                return [
                    new SliverOverlapAbsorber(
                        handle: NestedScrollView.SliverOverlapAbsorberHandleFor(context),
                        sliver: new SliverAppBar(
                            pinned: true,
                            expandedHeight: 200.0,
                            collapsedHeight: 56.0,
                            flexibleSpace: new FlexibleSpaceBar(background: new SizedBox())))
                ];
            },
            body: new SingleChildScrollView(child: new Column(children: [
                new Placeholder(fallbackHeight: 300.0)
            ]))))));

        // Drag the scroll view to the top to collapse the sliver app bar.
        // Ensure collapsed height - current extent is near zero for the
        // FlexibleSpaceBar to avoid compositing.
        tester.Drag(Find.ByType<SingleChildScrollView>(), new Offset(0, -(200.0 - 56.08787892026129)));
        tester.PumpAndSettle();

        Assert.Null(tester.TakeException());
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/138608.
    [Fact(DisplayName = "FlexibleSpaceBar centers title with a leading widget")]
    public void FlexibleSpaceBarCentersTitleWithALeadingWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new CustomScrollView(slivers: [
            new SliverAppBar(
                leading: new Icon(Icons.Menu),
                flexibleSpace: new FlexibleSpaceBar(centerTitle: true, title: new Text("X")))
        ]))));

        Offset appBarCenter = tester.GetCenter(Find.ByType<AppBar>());
        Offset titleCenter = tester.GetCenter(Find.Text("X"));
        Assert.Equal(titleCenter.Dx, appBarCenter.Dx);
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/138296.
    [Fact(DisplayName = "Material3 - Default title color")]
    public void Material3DefaultTitleColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(child: new CustomScrollView(slivers: [
                new SliverAppBar(flexibleSpace: new FlexibleSpaceBar(title: new Text("Title")))
            ]))));

        DefaultTextStyle textStyle = DefaultTextStyle.Of(tester.Element(Find.Text("Title")));
        Assert.Equal(theme.TextTheme.TitleLarge!.Color, textStyle.Style.Color);
    }

    [Fact(DisplayName = "FlexibleSpaceBar does not crash at zero area")]
    public void FlexibleSpaceBarDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Center(
                    child: SizedBox.Shrink(
                        child: new Scaffold(
                            appBar: new AppBar(flexibleSpace: new FlexibleSpaceBar(title: new Text("X"))))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<FlexibleSpaceBar>()));
    }

    private sealed class TestDelegate : SliverPersistentHeaderDelegate
    {
        public TestDelegate(FlexibleSpaceBarSettings settings)
        {
            Settings = settings;
        }

        public FlexibleSpaceBarSettings Settings { get; }

        public override double MaxExtent => Settings.MaxExtent;

        public override double MinExtent => Settings.MinExtent;

        public override Widget Build(BuildContext context, double shrinkOffset, bool overlapsContent)
        {
            return Settings;
        }

        public override bool ShouldRebuild(SliverPersistentHeaderDelegate oldDelegate) => false;
    }

    private sealed class RebuildTracker : SingleChildRenderObjectWidget
    {
        public RebuildTracker(Key? key = null) : base(key: key)
        {
        }

        public override RenderObject CreateRenderObject(BuildContext context)
        {
            return new RenderRebuildTracker();
        }
    }

    private sealed class RenderRebuildTracker : RenderProxyBox
    {
        public static int Count { get; set; } = 0;

        public override void Paint(PaintingContext context, Offset offset)
        {
            Count++;
            base.Paint(context, offset);
        }
    }

    private sealed class SubCategoryScreenView : StatefulWidget
    {
        public SubCategoryScreenView(Key? key = null) : base(key: key)
        {
        }

        public static Key ScrollKey { get; set; } = new ValueKey<string>("orange box");

        public override State<SubCategoryScreenView> CreateState() => new SubCategoryScreenViewState();
    }

    private sealed class SubCategoryScreenViewState : State<SubCategoryScreenView>
    {
        public override Widget Build(BuildContext context)
        {
            return new Scaffold(
                appBar: new AppBar(centerTitle: true, title: new Text("Test")),
                body: new CustomScrollView(
                    key: SubCategoryScreenView.ScrollKey,
                    slivers: [
                        new SliverAppBar(
                            leading: new SizedBox(),
                            expandedHeight: MediaQuery.WidthOf(context) / 1.7,
                            collapsedHeight: 0,
                            toolbarHeight: 0,
                            titleSpacing: 0,
                            leadingWidth: 0,
                            flexibleSpace: new FlexibleSpaceBar(background: new AspectRatio(
                                aspectRatio: 1.7,
                                child: new RebuildTracker()))),
                        new SliverToBoxAdapter(child: new SizedBox(height: 12)),
                        SliverGrid.Builder(
                            gridDelegate: new SliverGridDelegateWithFixedCrossAxisCount(crossAxisCount: 3),
                            itemCount: 300,
                            itemBuilder: (_, index) =>
                            {
                                return new Card(
                                    color: MaterialColors.Amber,
                                    child: new Center(child: new Text($"{index}")));
                            }),
                        new SliverToBoxAdapter(child: new SizedBox(height: 12))
                    ]));
        }
    }
}
