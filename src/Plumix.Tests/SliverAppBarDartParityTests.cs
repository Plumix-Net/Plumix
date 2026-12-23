using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.AppBarTestHelpers;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/app_bar_sliver_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class SliverAppBarDartParityTests
{
    private const double ToolbarHeight = 56.0;
    private const double TextTabBarHeight = 48.0;

    private static Widget Filler(double height = 1200) => new SliverToBoxAdapter(
        child: new Container(height: height, color: MaterialColors.Orange));

    private static Widget Scrolling(Widget bar) => new MaterialApp(
        home: new Scaffold(body: new CustomScrollView(primary: true, slivers: [bar, Filler()])));

    private static Widget BuildApp(
        bool floating = false,
        bool pinned = false,
        double? collapsedHeight = null,
        double? expandedHeight = null,
        bool snap = false,
        double toolbarHeight = ToolbarHeight) => new MaterialApp(
        home: new Scaffold(body: new DefaultTabController(
            length: 3,
            child: new CustomScrollView(
                primary: true,
                slivers:
                [
                    new SliverAppBar(
                        title: new Text("AppBar Title"),
                        floating: floating,
                        pinned: pinned,
                        collapsedHeight: collapsedHeight,
                        expandedHeight: expandedHeight,
                        toolbarHeight: toolbarHeight,
                        snap: snap,
                        bottom: new TabBar(
                            tabs: [new Tab(text: "TAB A"), new Tab(text: "TAB B"), new Tab(text: "TAB C")])),
                    Filler(),
                ]))));

    private static SliverAppBar Bar(
        bool large,
        Widget title,
        Widget? leading = null,
        bool automaticallyImplyLeading = true,
        IReadOnlyList<Widget>? actions = null,
        IPreferredSizeWidget? bottom = null,
        bool? centerTitle = null,
        double? titleSpacing = null) => large
        ? SliverAppBar.Large(
            title: title,
            leading: leading,
            automaticallyImplyLeading: automaticallyImplyLeading,
            actions: actions,
            bottom: bottom,
            centerTitle: centerTitle,
            titleSpacing: titleSpacing)
        : SliverAppBar.Medium(
            title: title,
            leading: leading,
            automaticallyImplyLeading: automaticallyImplyLeading,
            actions: actions,
            bottom: bottom,
            centerTitle: centerTitle,
            titleSpacing: titleSpacing);

    private static IconButton Button(IconData icon) => new(icon: new Icon(icon), onPressed: () => { });

    [Fact]
    public void LargeTitleRespectsAutomaticallyImplyLeading()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Builder(context => new Center(
            child: new FilledButton(
                onPressed: () => Navigator.Push(context, new MaterialPageRoute(
                    builder: _ => new Scaffold(body: new CustomScrollView(
                        primary: true,
                        slivers: [SliverAppBar.Large(title: new Text("AppBar Title")), Filler()])))),
                child: new Text("Go to page")))))));
        Assert.Empty(Find.ByType<BackButton>().Evaluate(tester));

        tester.Tap(Find.ByType<FilledButton>());
        tester.PumpAndSettle();
        Offset backButton = tester.GetTopRight(Find.Ancestor(
            of: Find.ByType<IconButton>(),
            matching: Find.ByType<Center>()));
        Assert.Equal(backButton.Dx + 16.0, tester.GetTopLeft(Find.Text("AppBar Title").Last).Dx);
    }

    [Theory]
    [InlineData(false, false, false)]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    public void MenuForTheEndDrawer(bool implyActions, bool explicitActions, bool menu)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            endDrawer: new Drawer(),
            body: new CustomScrollView(
                primary: true,
                slivers:
                [
                    new SliverAppBar(
                        automaticallyImplyActions: implyActions,
                        actions: explicitActions ? [new Icon(Icons.Settings)] : null),
                    Filler(),
                ]))));
        Finds.NWidgets(Find.ByIcon(Icons.Menu), menu ? 1 : 0);
        Finds.NWidgets(Find.ByIcon(Icons.Settings), explicitActions ? 1 : 0);
    }

    [Theory]
    [InlineData(false, 112.0, 160.0)]
    [InlineData(true, 152.0, 200.0)]
    public void MediumAndLargeWithBottomWidget(bool large, double expandedHeight, double scroll)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new DefaultTabController(
            length: 3,
            child: new Scaffold(body: new CustomScrollView(
                primary: true,
                slivers:
                [
                    Bar(
                        large,
                        title: new Text("App Bar"),
                        leading: Button(Icons.Menu),
                        bottom: new TabBar(
                            tabs: [new Tab(text: "Tab 1"), new Tab(text: "Tab 2"), new Tab(text: "Tab 3")])),
                    Filler(),
                ])))));
        Assert.Equal(expandedHeight + TextTabBarHeight, AppBarHeight(tester));
        Assert.Equal(
            tester.GetTopLeft(Find.ByType<TabBar>()).Dy,
            tester.GetBottomLeft(Find.Text("App Bar").First).Dy);

        PrimaryController(tester).JumpTo(scroll);
        tester.PumpAndSettle();
        Assert.Equal(64.0 + TextTabBarHeight, AppBarHeight(tester));
    }

    // 'expanded title has upper limit on text scaling' and 'title position is adjusted with textScaleFactor'
    [Theory]
    [InlineData(false, 1.0, 32.0, 96.0)]
    [InlineData(false, 2.0, 43.0, 107.0)]
    [InlineData(false, 3.0, 43.0, 107.0)]
    [InlineData(true, 1.0, 36.0, 124.0)]
    [InlineData(true, 2.0, 48.0, 124.0)]
    [InlineData(true, 3.0, 48.0, 124.0)]
    public void ExpandedTitleTextScaling(bool large, double scale, double height, double bottom)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: MediaQuery.WithClampedTextScaling(
            minScaleFactor: scale,
            maxScaleFactor: scale,
            child: new Material.Material(child: new CustomScrollView(
                slivers: [Bar(large, title: new Text("AppBar", maxLines: 1)), Filler()])))));
        Finder title = Find.Text("AppBar").First;
        Assert.Equal(height, tester.GetRect(title).Height, 0.5);
        Assert.Equal(bottom, tester.GetBottomLeft(title).Dy, 0.5);
        VerifyTextNotClipped(title, tester);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CollapsedTitleDoesNotOverlapLeadingOrActions(bool large)
    {
        using var tester = new FrameworkDartTester();
        const string title = "SliverAppBar Very Long Title";
        tester.PumpWidget(Scrolling(new SliverPadding(
            padding: EdgeInsets.Symmetric(horizontal: 200),
            sliver: Bar(
                large,
                title: new Text(title, maxLines: 1),
                leading: Button(Icons.Menu),
                centerTitle: true,
                actions: [new Icon(Icons.Search), new Icon(Icons.Sort), new Icon(Icons.MoreVert)]))));
        PrimaryController(tester).JumpTo(45);
        tester.PumpAndSettle();

        Assert.True(tester.GetTopLeft(Find.Text(title).Last).Dx > tester.GetTopRight(Find.ByIcon(Icons.Menu)).Dx);
        Assert.True(tester.GetTopRight(Find.Text(title).Last).Dx < tester.GetTopLeft(Find.ByIcon(Icons.Search)).Dx);
    }

    [Theory]
    [InlineData(false, null, null)]
    [InlineData(false, null, true)]
    [InlineData(false, 0.0, null)]
    [InlineData(false, 0.0, true)]
    [InlineData(true, null, null)]
    [InlineData(true, null, true)]
    [InlineData(true, 0.0, null)]
    [InlineData(true, 0.0, true)]
    public void MediumAndLargeRespectTitleSpacing(bool large, double? titleSpacing, bool? centerTitle)
    {
        using var tester = new FrameworkDartTester();
        const string title = "Medium SliverAppBar Very Long Title";
        tester.PumpWidget(Scrolling(new SliverPadding(
            padding: EdgeInsets.Symmetric(horizontal: 200),
            sliver: Bar(
                large,
                title: new Text(title, maxLines: 1),
                leading: Button(Icons.Menu),
                centerTitle: centerTitle,
                titleSpacing: titleSpacing,
                actions: [Button(Icons.Sort), Button(Icons.MoreVert)]))));
        PrimaryController(tester).JumpTo(large ? 160 : 120);
        tester.PumpAndSettle();

        Finder collapsedTitle = Find.Text(title).Last;
        double spacing = titleSpacing ?? 16.0;
        if (centerTitle == true)
        {
            Assert.Equal(
                tester.GetTopLeft(Find.WidgetWithIcon<IconButton>(Icons.Sort)).Dx - spacing,
                tester.GetTopRight(collapsedTitle).Dx);
        }
        else
        {
            // The leading slot is 56 wide.
            Assert.Equal(200.0 + 56.0 + spacing, tester.GetTopLeft(collapsedTitle).Dx);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void WithoutLeadingUpdatesCollapsedTitlePadding(bool large)
    {
        using var tester = new FrameworkDartTester();
        foreach (bool showLeading in (bool[])[true, false])
        {
            tester.PumpWidget(Scrolling(Bar(
                large,
                title: new Text("Title"),
                automaticallyImplyLeading: false,
                leading: showLeading ? Button(Icons.Menu) : null)));
            PrimaryController(tester).JumpTo(45);
            tester.PumpAndSettle();
            Assert.Equal(showLeading ? 72.0 : 16.0, tester.GetTopLeft(Find.Text("Title").Last).Dx);
        }
    }

    [Theory]
    [InlineData(false, false, 1200.0)]
    [InlineData(false, true, 1200.0)]
    [InlineData(true, false, 1200.0)]
    [InlineData(true, true, 1200.0)]
    [InlineData(true, false, 200.0)]
    [InlineData(true, true, 200.0)]
    public void ScrolledUnderBackgroundColor(bool reverse, bool flexibleSpace, double contentHeight)
    {
        const double expandedHeight = 200.0;
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new CustomScrollView(
            reverse: reverse,
            slivers:
            [
                new SliverAppBar(
                    elevation: 0,
                    backgroundColor: ScrolledUnderBackground(),
                    expandedHeight: expandedHeight,
                    pinned: true,
                    flexibleSpace: flexibleSpace ? new FlexibleSpaceBar(title: new Text("SliverAppBar")) : null),
                SliverList.FromChildren([new Container(height: contentHeight, color: MaterialColors.Teal)]),
            ]))));

        void Expect(bool scrolled)
        {
            Assert.Equal(scrolled ? ScrolledColor : DefaultColor, GetAppBarBackgroundColor(tester));
            Assert.Equal(
                scrolled ? ToolbarHeight : expandedHeight,
                tester.GetSize(FindAppBarMaterial()).Height);
        }

        void DragBy(Offset start, double dy)
        {
            TestGesture gesture = tester.StartGesture(start, PointerDeviceKind.Touch);
            gesture.MoveBy(new Offset(0.0, dy));
            gesture.Up();
            tester.PumpAndSettle();
        }

        Expect(scrolled: false);
        DragBy(new Offset(50.0, 400.0), reverse ? expandedHeight : -expandedHeight);
        Expect(scrolled: contentHeight > 600);
        DragBy(new Offset(50.0, 300.0), reverse ? -expandedHeight : expandedHeight);
        Expect(scrolled: false);
    }

    [Fact]
    public void DefaultConfiguration()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildApp());
        ScrollController controller = PrimaryController(tester);
        double appBarHeight = AppBarHeight(tester);
        double tabBarHeight = TabBarHeight(tester);
        foreach (double offset in (double[])[0.0, 50.0, 600.0, 0.0])
        {
            controller.JumpTo(offset);
            tester.Pump();
            Finds.NWidgets(Find.ByType<SliverAppBar>(), offset < 600.0 ? 1 : 0);
            Assert.Equal(appBarHeight, AppBarHeight(tester));
            Assert.Equal(tabBarHeight, TabBarHeight(tester));
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ExpandedHeightPinned(bool floating)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildApp(pinned: true, floating: floating, expandedHeight: 128.0));
        ScrollController controller = PrimaryController(tester);
        double tabBarHeight = TabBarHeight(tester);
        Assert.Equal(128.0, AppBarHeight(tester));

        controller.JumpTo(600.0);
        tester.Pump();
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(tabBarHeight, TabBarHeight(tester));
        Assert.Equal(floating ? tabBarHeight : tabBarHeight + ToolbarHeight, AppBarHeight(tester));

        controller.JumpTo(0.0);
        tester.Pump();
        Assert.Equal(128.0, AppBarHeight(tester));
        Assert.Equal(tabBarHeight, TabBarHeight(tester));
    }

    [Fact]
    public void FloatingWithSnap()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildApp(floating: true, snap: true, expandedHeight: 128.0));
        Assert.Equal(0.0, AppBarTop(tester));
        Assert.Equal(128.0, AppBarHeight(tester));

        tester.State<ScrollableState>(Find.ByType<Scrollable>()).Position.JumpTo(256.0);
        tester.PumpAndSettle();
        Finds.Nothing(Find.ByType<SliverAppBar>());
        Assert.True(AppBarTop(tester) <= -128.0);

        // Drag down: the app bar floats in; releasing after a downward move snaps it open.
        TestGesture gesture = tester.StartGesture(new Offset(50.0, 256.0), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, 128.0));
        tester.Pump();
        Assert.Equal(0.0, AppBarTop(tester));
        Assert.Equal(128.0, AppBarHeight(tester));
        gesture.MoveBy(new Offset(0.0, -50.0));
        tester.Pump();
        Assert.Equal(78.0, AppBarBottom(tester));
        gesture.MoveBy(new Offset(0.0, 10.0));
        gesture.Up();
        double bottom = 88.0;
        for (int step = 0; step < 2; step += 1)
        {
            tester.Pump();
            tester.Pump(TimeSpan.FromMilliseconds(50));
            Assert.True(AppBarBottom(tester) > bottom);
            bottom = AppBarBottom(tester);
        }

        tester.PumpAndSettle();
        Assert.Equal(128.0, AppBarHeight(tester));

        // Drag up: releasing after an upward move snaps it closed.
        gesture = tester.StartGesture(new Offset(50.0, 256.0), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -128.0));
        tester.Pump();
        Assert.Equal(0.0, AppBarBottom(tester));
        gesture.MoveBy(new Offset(0.0, 100.0));
        tester.Pump();
        Assert.Equal(100.0, AppBarBottom(tester));
        gesture.MoveBy(new Offset(0.0, -10.0));
        gesture.Up();
        bottom = 90.0;
        for (int step = 0; step < 2; step += 1)
        {
            tester.Pump();
            tester.Pump(TimeSpan.FromMilliseconds(50));
            Assert.True(AppBarBottom(tester) < bottom);
            bottom = AppBarBottom(tester);
        }

        tester.PumpAndSettle();
        Assert.True(AppBarTop(tester) <= 0.0);
        Assert.True(AppBarBottom(tester) <= 0.0);
    }

    [Fact]
    public void FloatingAndPinnedWithSnap()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildApp(floating: true, pinned: true, snap: true, expandedHeight: 128.0));
        Assert.Equal(128.0, AppBarBottom(tester));

        tester.State<ScrollableState>(Find.ByType<Scrollable>()).Position.JumpTo(256.0);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(0.0, AppBarTop(tester));
        Assert.Equal(TextTabBarHeight, AppBarHeight(tester));

        TestGesture gesture = tester.StartGesture(new Offset(50.0, 200.0), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, 100.0));
        tester.Pump();
        Assert.Equal(100.0, AppBarHeight(tester));
        gesture.MoveBy(new Offset(0.0, -25.0));
        tester.Pump();
        Assert.Equal(75.0, AppBarHeight(tester));
        gesture.MoveBy(new Offset(0.0, 10.0));
        gesture.Up();
        double height = 85.0;
        for (int step = 0; step < 2; step += 1)
        {
            tester.Pump();
            tester.Pump(TimeSpan.FromMilliseconds(50));
            Assert.True(AppBarHeight(tester) > height);
            height = AppBarHeight(tester);
            Assert.True(height < 128.0);
        }

        tester.PumpAndSettle();
        Assert.Equal(0.0, AppBarTop(tester));
        Assert.Equal(128.0, AppBarBottom(tester));

        gesture = tester.StartGesture(new Offset(50.0, 256.0), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -128.0));
        tester.Pump();
        Assert.Equal(TextTabBarHeight, AppBarBottom(tester));
        gesture.MoveBy(new Offset(0.0, 100.0));
        tester.Pump();
        Assert.Equal(100.0, AppBarBottom(tester));
        gesture.MoveBy(new Offset(0.0, -10.0));
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(TextTabBarHeight, AppBarBottom(tester));
    }

    [Fact]
    public void ExpandedAndCollapsedHeight()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildApp(collapsedHeight: 200.0, expandedHeight: 400.0));
        ScrollController controller = PrimaryController(tester);
        double tabBarHeight = TabBarHeight(tester);
        Assert.Equal(400.0, AppBarHeight(tester));

        controller.JumpTo(50.0);
        tester.Pump();
        Assert.Equal(350.0, AppBarHeight(tester));

        controller.JumpTo(600.0);
        tester.Pump();
        Finds.Nothing(Find.ByType<SliverAppBar>());
        Assert.Equal(200.0 + tabBarHeight, AppBarHeight(tester));

        controller.JumpTo(0.0);
        tester.Pump();
        Assert.Equal(400.0, AppBarHeight(tester));
        Assert.Equal(tabBarHeight, TabBarHeight(tester));
    }

    [Theory]
    [InlineData(100.0, null, 100.0)]
    [InlineData(100.0, 150.0, 150.0)]
    [InlineData(ToolbarHeight, 56.0, 56.0)]
    public void CollapsedHeightWithToolbarHeight(double toolbarHeight, double? collapsedHeight, double expected)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildApp(toolbarHeight: toolbarHeight, collapsedHeight: collapsedHeight));
        double tabBarHeight = TabBarHeight(tester);
        PrimaryController(tester).JumpTo(300.0);
        tester.Pump();
        Finds.Nothing(Find.ByType<SliverAppBar>());
        Assert.Equal(expected + tabBarHeight, AppBarHeight(tester));
    }

    [Theory]
    [InlineData(true, false, 112.0, 96.0)]
    [InlineData(true, true, 152.0, 124.0)]
    [InlineData(false, false, 112.0, 92.0)]
    [InlineData(false, true, 152.0, 124.0)]
    public void MediumAndLargeDefaults(bool useMaterial3, bool large, double expandedHeight, double titleBottom)
    {
        const double collapsedHeight = 64.0;
        var theme = new ThemeData(useMaterial3: useMaterial3);
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new CustomScrollView(
                primary: true,
                slivers: [Bar(large, title: new Text("AppBar Title")), Filler()]))));

        ScrollController controller = PrimaryController(tester);
        Finder expandedTitle = Find.Text("AppBar Title").First;
        Finder clip = Find.Ancestor(of: expandedTitle, matching: Find.ByType<ClipRect>()).First;
        Finder opacity = Find.Ancestor(
            of: Find.Text("AppBar Title").Last,
            matching: Find.ByType<AnimatedOpacity>());

        void Expect(double height, double collapsedOpacity)
        {
            Finds.OneWidget(Find.ByType<SliverAppBar>());
            Assert.Equal(height, AppBarHeight(tester));
            Assert.Equal(collapsedOpacity, tester.Widget<AnimatedOpacity>(opacity).Opacity);
            Assert.Equal(height - collapsedHeight, tester.GetSize(clip).Height);
        }

        Expect(expandedHeight, 0);
        Offset titleOffset = tester.GetBottomLeft(expandedTitle);
        Assert.Equal(16.0, titleOffset.Dx);
        Assert.Equal(titleBottom, titleOffset.Dy, 0.5);
        Assert.Equal(
            useMaterial3 ? theme.ColorScheme.OnSurface : theme.ColorScheme.OnPrimary,
            TitleStyle(tester, expandedTitle).Color);
        if (useMaterial3)
        {
            VerifyTextNotClipped(expandedTitle, tester);
        }

        controller.JumpTo(45);
        tester.Pump();
        Expect(expandedHeight - 45, 0);
        controller.JumpTo(600);
        tester.Pump();
        Expect(collapsedHeight, 1);
        controller.JumpTo(0);
        tester.PumpAndSettle();
        Expect(expandedHeight, 0);
    }

    [Theory]
    [InlineData(false, null, null, 0.0)]
    [InlineData(true, null, null, 3.0)]
    [InlineData(true, 8.0, null, 8.0)]
    [InlineData(false, null, 12.0, 0.0)]
    [InlineData(true, null, 12.0, 12.0)]
    [InlineData(true, 8.0, 12.0, 8.0)]
    public void Elevation(bool forceElevated, double? elevation, double? themeElevation, double expected)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(appBarTheme: new AppBarThemeData(
                Elevation: themeElevation,
                ScrolledUnderElevation: themeElevation)),
            home: new CustomScrollView(slivers:
            [
                new SliverAppBar(
                    title: new Text("Title"),
                    forceElevated: forceElevated,
                    elevation: elevation,
                    scrolledUnderElevation: elevation),
            ])));
        Assert.Equal(expected, tester.Widget<Material.Material>(Find.ByType<Material.Material>()).Elevation);
        if (elevation is null && forceElevated)
        {
            Assert.Null(tester.Widget<AppBar>(Find.ByType<AppBar>()).Elevation);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ForceMaterialTransparency(bool force)
    {
        const double height = 120;
        bool pressed = false;
        var controller = new ScrollController(initialScrollOffset: height);
        using (var tester = new FrameworkDartTester())
        {
            tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new CustomScrollView(
                controller: controller,
                slivers:
                [
                    new SliverAppBar(
                        collapsedHeight: height,
                        expandedHeight: height,
                        pinned: true,
                        elevation: 0,
                        backgroundColor: MaterialColors.Transparent,
                        forceMaterialTransparency: force,
                        title: new Text("AppBar")),
                    SliverList.Builder(
                        itemCount: 20,
                        itemBuilder: (_, index) => new SizedBox(
                            height: height,
                            child: index == 0
                                ? new Align(
                                    alignment: Alignment.TopCenter,
                                    child: new TextButton(
                                        onPressed: () => pressed = true,
                                        child: new Text("press")))
                                : new SizedBox())),
                ]))));
            Assert.Equal(force ? MaterialType.Transparency : MaterialType.Canvas, AppBarMaterial(tester).Type);
            tester.Tap(Find.ByType<TextButton>());
            tester.Pump();
            Assert.Equal(force, pressed);
        }

        controller.Dispose();
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(50.0)]
    public void LeadingAndTrailingWithPadding(double bottomPadding)
    {
        using var tester = new FrameworkDartTester();
        Key leadingKey = new UniqueKey();
        Key titleKey = new UniqueKey();
        Key trailingKey = new UniqueKey();
        tester.PumpWidget(PaddedFrame(
            new CustomScrollView(
                primary: true,
                slivers:
                [
                    new SliverAppBar(
                        leading: new Placeholder(key: leadingKey),
                        title: new Placeholder(key: titleKey, fallbackHeight: ToolbarHeight),
                        actions: [new Placeholder(key: trailingKey)]),
                ]),
            EdgeInsets.Only(top: 100.0, bottom: bottomPadding),
            TextDirection.Rtl));
        Assert.Equal(Rect.FromLTRB(0, 0, 800, 156), tester.GetRect(Find.ByType<AppBar>()));
        Assert.Equal(Rect.FromLTRB(744, 100, 800, 156), tester.GetRect(Find.ByKey(leadingKey)));
        Assert.Equal(Rect.FromLTRB(0, 100, 400, 156), tester.GetRect(Find.ByKey(trailingKey)));
        Assert.Equal(new Offset(416.0, 100.0), tester.GetTopLeft(Find.ByKey(titleKey)));
    }

    [Fact]
    public void ExcludesHeaderSemantics()
    {
        using var tester = new FrameworkDartTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new MaterialApp(home: new CustomScrollView(slivers:
        [
            new SliverAppBar(
                leading: new Text("Leading"),
                flexibleSpace: new ExcludeSemantics(child: new Text("Title")),
                actions: [new Text("Action 1")],
                excludeHeaderSemantics: true),
        ])));
        ExpectSliverSemantics(semantics, new TestSemantics());
        semantics.Dispose();
    }

    [Fact]
    public void FlexibleSpaceSemanticsOrder()
    {
        using var tester = new FrameworkDartTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new MaterialApp(home: new CustomScrollView(slivers:
        [
            new SliverAppBar(
                leading: new Text("Leading"),
                flexibleSpace: new Text("Flexible space"),
                actions: [new Text("Action 1")]),
        ])));
        ExpectSliverSemantics(semantics, new TestSemantics(children:
            [new TestSemantics(flags: SemanticsFlags.IsHeader, label: "Flexible space")]));
        semantics.Dispose();
    }

    private static void ExpectSliverSemantics(SemanticsTester semantics, TestSemantics flexibleSpace) =>
        semantics.ExpectHasSemantics(
            TestSemantics.Root(
            [
                new TestSemantics(children:
                [
                    new TestSemantics(children:
                    [
                        new TestSemantics(
                            flags: SemanticsFlags.ScopesRoute,
                            children:
                            [
                                new TestSemantics(children:
                                [
                                    new TestSemantics(children:
                                    [
                                        new TestSemantics(children:
                                        [
                                            new TestSemantics(label: "Leading"),
                                            new TestSemantics(label: "Action 1"),
                                        ]),
                                        flexibleSpace,
                                    ]),
                                    new TestSemantics(flags: SemanticsFlags.HasImplicitScrolling),
                                ]),
                            ]),
                    ]),
                ]),
            ]),
            ignoreRect: true,
            ignoreTransform: true,
            ignoreId: true);

    [Fact]
    public void ChangingSnapFromTrueToFalse()
    {
        using var tester = new FrameworkDartTester();
        bool snap = true;
        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder((_, setState) =>
            new Scaffold(body: new CustomScrollView(slivers:
            [
                new SliverAppBar(
                    expandedHeight: 256.0,
                    floating: true,
                    snap: snap,
                    actions:
                    [
                        new TextButton(
                            child: new Text("snap=false"),
                            onPressed: () => setState(() => snap = false)),
                    ],
                    flexibleSpace: new FlexibleSpaceBar(
                        background: new Container(height: 256.0, color: MaterialColors.Orange))),
                SliverList.FromChildren([new Container(height: 1200.0, color: MaterialColors.Teal)]),
            ])))));

        TestGesture gesture = tester.StartGesture(new Offset(50.0, 400.0), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -100.0));
        gesture.Up();
        tester.Tap(Find.Text("snap=false"));
        tester.PumpAndSettle();
        gesture = tester.StartGesture(new Offset(50.0, 400.0), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -100.0));
        gesture.Up();
        tester.Pump();
        Assert.False(snap);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Shape(bool withShape)
    {
        using var tester = new FrameworkDartTester();
        ShapeBorder? shape = withShape ? new RoundedRectangleBorder(borderRadius: BorderRadius.Circular(15.0)) : null;
        tester.PumpWidget(new MaterialApp(home: new CustomScrollView(slivers:
        [
            new SliverAppBar(
                leading: new Text("L"),
                title: new Text("No Scaffold"),
                actions: [new Text("A1"), new Text("A2")],
                shape: shape),
        ])));
        Assert.Same(shape, tester.Widget<SliverAppBar>(Find.ByType<SliverAppBar>()).Shape);
        Assert.Same(shape, tester.Widget<Material.Material>(Find.ByType<Material.Material>()).Shape);
    }

    [DebugOnlyTheory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void ConfiguresTheDelegate(bool pinned, bool snap)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new CustomScrollView(slivers:
            [new SliverAppBar(title: new Text("Jumbo"), pinned: pinned, floating: true, snap: snap)])));
        SliverPersistentHeaderDelegate header = tester
            .Widget<SliverPersistentHeader>(Find.ByType<SliverPersistentHeader>())
            .Delegate;
        Assert.NotNull(header.Vsync);
        Assert.Equal(snap, header.SnapConfiguration is not null);
        Assert.Equal(snap, header.ShowOnScreenConfiguration is not null);
        Assert.Equal(
            "SliverAppBarDelegate#00000(topPadding: 0.0, bottomHeight: 0.0, ...)",
            FrameworkDartTester.IgnoringHashCodes(header.ToString()!));
    }

    [Fact]
    public void LeadingWidthAndTitleSpacing()
    {
        using var tester = new FrameworkDartTester();
        var key = new ValueKey<string>("leading");
        tester.PumpWidget(new MaterialApp(home: new CustomScrollView(slivers:
            [new SliverAppBar(leading: new Placeholder(key: key), leadingWidth: 100, title: new Text("Title"))])));
        Assert.Equal(Rect.FromLTRB(0, 0, 100, 56), tester.GetRect(Find.ByKey(key)));
        Assert.Equal(16.0, tester.Widget<NavigationToolbar>(Find.ByType<NavigationToolbar>()).MiddleSpacing);
    }

    [Fact]
    public void UpdatesTabBarBeforeTabBarBuild()
    {
        using var tester = new FrameworkDartTester();
        List<Widget> tabs = [new Tab(text: "initial tab")];
        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder((_, setState) => new DefaultTabController(
            length: tabs.Count,
            child: new Scaffold(body: new CustomScrollView(slivers:
            [
                new SliverAppBar(
                    actions:
                    [
                        new TextButton(
                            child: new Text("Add Tab"),
                            onPressed: () => setState(() => tabs = [.. tabs, new Tab(text: $"Tab {tabs.Count}")])),
                    ],
                    bottom: new TabBar(tabs: tabs)),
            ]))))));
        Finds.OneWidget(Find.Text("initial tab"));
        Finds.Nothing(Find.Text("Tab 1"));

        tester.Tap(Find.Text("Add Tab"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Tab 1"));
        Finds.Nothing(Find.Text("Tab 2"));
    }

    // C#-only: the dry layout and baseline of Dart's private _RenderExpandedTitleBox.
    [Fact]
    public void ExpandedTitleBoxDryBaselineMatchesTheLayout()
    {
        var box = new RenderExpandedTitleBox(
            EdgeInsets.FromLTRB(16, 0, 16, 20),
            Alignment.BottomLeft,
            maxExtent: 48,
            child: new RenderConstrainedBox(BoxConstraints.TightFor(width: 40, height: 40)));
        var constraints = new BoxConstraints(MaxWidth: 200, MaxHeight: 48);
        Assert.Equal(new Size(200, 48), box.GetDryLayout(constraints));
        box.Layout(constraints);

        // 40 + 20 is 12 too tall for the 48 pixels available, so the title moves 12 down.
        Assert.Equal(new Offset(16, 0), ((BoxParentData)box.Child!.parentData!).offset);
        Assert.Equal(72.0, box.GetMinIntrinsicWidth(double.PositiveInfinity));
        Assert.Equal(60.0, box.GetMaxIntrinsicHeight(200));
        Assert.Null(box.GetDryBaseline(constraints, TextBaseline.Alphabetic));
    }
}
