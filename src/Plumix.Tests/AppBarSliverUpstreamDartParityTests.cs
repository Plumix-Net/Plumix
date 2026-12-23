using System.Text.RegularExpressions;
using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.SemanticsMatchers;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/app_bar_sliver_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class AppBarSliverUpstreamDartParityTests : UpstreamDartTestBase
{
    private void SetUp1()
    {
        SemanticsNode.DebugResetSemanticsIdCounter();
    }

    [Fact(DisplayName =
        "SliverAppBar does not draw menu for end drawer if automaticallyImplyActions is false and actions is null")]
    public void SliverAppBarDoesNotDrawMenuForEndDrawerIfAutomaticallyImplyActionsIsFalseAndActionsIsNull()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            endDrawer: new Drawer(),
            body: new CustomScrollView(
                primary: true,
                slivers: [
                    new SliverAppBar(automaticallyImplyActions: false),
                    new SliverToBoxAdapter(child: new Container(height: 1200, color: MaterialColors.Orange[400]))
                ]))));
        Finds.Nothing(Find.ByIcon(Icons.Menu));
    }

    [Fact(DisplayName =
        "SliverAppBar draws menu for end drawer if automaticallyImplyActions is true (default) and actions is null")]
    public void SliverAppBarDrawsMenuForEndDrawerIfAutomaticallyImplyActionsIsTrueDefaultAndActionsIsNull()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            endDrawer: new Drawer(),
            body: new CustomScrollView(
                primary: true,
                slivers: [
                    new SliverAppBar(),
                    new SliverToBoxAdapter(child: new Container(height: 1200, color: MaterialColors.Orange[400]))
                ]))));
        Finds.OneWidget(Find.ByIcon(Icons.Menu));
    }

    [Fact(DisplayName =
        "SliverAppBar does not draw menu for end drawer if automaticallyImplyActions is true (default) but "
        + "actions are explicitly provided")]
    public void SliverAppBarDoesNotDrawMenuForEndDrawerIfAutomaticallyImplyActionsIsTrueDefaultButActionsA()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            endDrawer: new Drawer(),
            body: new CustomScrollView(
                primary: true,
                slivers: [
                    new SliverAppBar(actions: [new Icon(Icons.Settings)]),
                    new SliverToBoxAdapter(child: new Container(height: 1200, color: MaterialColors.Orange[400]))
                ]))));
        Finds.Nothing(Find.ByIcon(Icons.Menu));
        Finds.OneWidget(Find.ByIcon(Icons.Settings));
    }

    [Fact(DisplayName = "SliverAppBar.medium with bottom widget")]
    public void SliverAppBarMediumWithBottomWidget()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/115091
        double collapsedAppBarHeight = 64;
        double expandedAppBarHeight = 112;
        double bottomHeight = 48;
        string title = "Medium App Bar";

        Widget BuildWidget()
        {
            return new MaterialApp(home: new DefaultTabController(
                length: 3,
                child: new Scaffold(body: new CustomScrollView(
                    primary: true,
                    slivers: [
                        SliverAppBar.Medium(
                            leading: new IconButton(onPressed: () => { }, icon: new Icon(Icons.Menu)),
                            title: new Text(title),
                            bottom: new TabBar(tabs: [
                                new Tab(text: "Tab 1"),
                                new Tab(text: "Tab 2"),
                                new Tab(text: "Tab 3")
                            ])),
                        new SliverToBoxAdapter(child: new Container(height: 1200, color: MaterialColors.Orange[400]))
                    ]))));
        }

        tester.PumpWidget(BuildWidget());

        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(expandedAppBarHeight + bottomHeight, AppBarTestHelpers.AppBarHeight(tester));

        Finder expandedTitle = Find.Text(title).First;
        Offset expandedTitleOffset = tester.GetBottomLeft(expandedTitle);
        Offset tabOffset = tester.GetTopLeft(Find.ByType<TabBar>());
        Assert.Equal(tabOffset.Dy, expandedTitleOffset.Dy);

        // Scroll CustomScrollView to collapse SliverAppBar.
        ScrollController controller = AppBarTestHelpers.PrimaryController(tester);
        controller.JumpTo(160);
        tester.PumpAndSettle();

        Assert.Equal(collapsedAppBarHeight + bottomHeight, AppBarTestHelpers.AppBarHeight(tester));
    }

    [Fact(DisplayName = "SliverAppBar.large with bottom widget")]
    public void SliverAppBarLargeWithBottomWidget()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/115091
        double collapsedAppBarHeight = 64;
        double expandedAppBarHeight = 152;
        double bottomHeight = 48;
        string title = "Large App Bar";

        Widget BuildWidget()
        {
            return new MaterialApp(home: new DefaultTabController(
                length: 3,
                child: new Scaffold(body: new CustomScrollView(
                    primary: true,
                    slivers: [
                        SliverAppBar.Large(
                            leading: new IconButton(onPressed: () => { }, icon: new Icon(Icons.Menu)),
                            title: new Text(title),
                            bottom: new TabBar(tabs: [
                                new Tab(text: "Tab 1"),
                                new Tab(text: "Tab 2"),
                                new Tab(text: "Tab 3")
                            ])),
                        new SliverToBoxAdapter(child: new Container(height: 1200, color: MaterialColors.Orange[400]))
                    ]))));
        }

        tester.PumpWidget(BuildWidget());

        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(expandedAppBarHeight + bottomHeight, AppBarTestHelpers.AppBarHeight(tester));

        Finder expandedTitle = Find.Text(title).First;
        Offset expandedTitleOffset = tester.GetBottomLeft(expandedTitle);
        Offset tabOffset = tester.GetTopLeft(Find.ByType<TabBar>());
        Assert.Equal(tabOffset.Dy, expandedTitleOffset.Dy);

        // Scroll CustomScrollView to collapse SliverAppBar.
        ScrollController controller = AppBarTestHelpers.PrimaryController(tester);
        controller.JumpTo(200);
        tester.PumpAndSettle();

        Assert.Equal(collapsedAppBarHeight + bottomHeight, AppBarTestHelpers.AppBarHeight(tester));
    }

    [Fact(DisplayName = "SliverAppBar.medium expanded title has upper limit on text scaling")]
    public void SliverAppBarMediumExpandedTitleHasUpperLimitOnTextScaling()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        string title = "Medium AppBar";
        Widget BuildAppBar(double textScaleFactor = 1.0)
        {
            return new MaterialApp(home: MediaQuery.WithClampedTextScaling(
                minScaleFactor: textScaleFactor,
                maxScaleFactor: textScaleFactor,
                child: new Material.Material(child: new CustomScrollView(slivers: [
                    SliverAppBar.Medium(title: new Text(title)),
                    new SliverToBoxAdapter(child: new Container(height: 1200, color: MaterialColors.Orange[400]))
                ]))));
        }

        tester.PumpWidget(BuildAppBar());

        Finder expandedTitle = Find.Text(title).First;
        Assert.Equal(32.0, tester.GetRect(expandedTitle).Height);
        AppBarTestHelpers.VerifyTextNotClipped(expandedTitle, tester);

        tester.PumpWidget(BuildAppBar(textScaleFactor: 2.0));
        Assert.Equal(43.0, tester.GetRect(expandedTitle).Height);
        AppBarTestHelpers.VerifyTextNotClipped(expandedTitle, tester);

        tester.PumpWidget(BuildAppBar(textScaleFactor: 3.0));
        Assert.Equal(43.0, tester.GetRect(expandedTitle).Height);
        AppBarTestHelpers.VerifyTextNotClipped(expandedTitle, tester);
    }

    [Fact(DisplayName = "SliverAppBar.large expanded title has upper limit on text scaling")]
    public void SliverAppBarLargeExpandedTitleHasUpperLimitOnTextScaling()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        string title = "Large AppBar";
        Widget BuildAppBar(double textScaleFactor = 1.0)
        {
            return new MaterialApp(home: MediaQuery.WithClampedTextScaling(
                minScaleFactor: textScaleFactor,
                maxScaleFactor: textScaleFactor,
                child: new Material.Material(child: new CustomScrollView(slivers: [
                    SliverAppBar.Large(title: new Text(title, maxLines: 1)),
                    new SliverToBoxAdapter(child: new Container(height: 1200, color: MaterialColors.Orange[400]))
                ]))));
        }

        tester.PumpWidget(BuildAppBar());

        Finder expandedTitle = Find.Text(title).First;
        Assert.Equal(36.0, tester.GetRect(expandedTitle).Height);

        tester.PumpWidget(BuildAppBar(textScaleFactor: 2.0));
        Near(48.0, tester.GetRect(expandedTitle).Height, 0.1);

        tester.PumpWidget(BuildAppBar(textScaleFactor: 3.0));
        Near(48.0, tester.GetRect(expandedTitle).Height, 0.1);
    }

    [Fact(DisplayName = "SliverAppBar.medium expanded title position is adjusted with textScaleFactor")]
    public void SliverAppBarMediumExpandedTitlePositionIsAdjustedWithTextScaleFactor()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        string title = "Medium AppBar";
        Widget BuildAppBar(double textScaleFactor = 1.0)
        {
            return new MaterialApp(home: MediaQuery.WithClampedTextScaling(
                minScaleFactor: textScaleFactor,
                maxScaleFactor: textScaleFactor,
                child: new Material.Material(child: new CustomScrollView(slivers: [
                    SliverAppBar.Medium(title: new Text(title, maxLines: 1)),
                    new SliverToBoxAdapter(child: new Container(height: 1200, color: MaterialColors.Orange[400]))
                ]))));
        }

        tester.PumpWidget(BuildAppBar());

        Finder expandedTitle = Find.Text(title).First;
        Assert.Equal(96.0, tester.GetBottomLeft(expandedTitle).Dy);
        AppBarTestHelpers.VerifyTextNotClipped(expandedTitle, tester);

        tester.PumpWidget(BuildAppBar(textScaleFactor: 2.0));
        Assert.Equal(107.0, tester.GetBottomLeft(expandedTitle).Dy);
        AppBarTestHelpers.VerifyTextNotClipped(expandedTitle, tester);

        tester.PumpWidget(BuildAppBar(textScaleFactor: 3.0));
        Assert.Equal(107.0, tester.GetBottomLeft(expandedTitle).Dy);
        AppBarTestHelpers.VerifyTextNotClipped(expandedTitle, tester);
    }

    [Fact(DisplayName = "SliverAppBar.large expanded title position is adjusted with textScaleFactor")]
    public void SliverAppBarLargeExpandedTitlePositionIsAdjustedWithTextScaleFactor()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        string title = "Large AppBar";
        Widget BuildAppBar(double textScaleFactor = 1.0)
        {
            return new MaterialApp(home: MediaQuery.WithClampedTextScaling(
                minScaleFactor: textScaleFactor,
                maxScaleFactor: textScaleFactor,
                child: new Material.Material(child: new CustomScrollView(slivers: [
                    SliverAppBar.Large(title: new Text(title, maxLines: 1)),
                    new SliverToBoxAdapter(child: new Container(height: 1200, color: MaterialColors.Orange[400]))
                ]))));
        }

        tester.PumpWidget(BuildAppBar());
        Finder expandedTitle = Find.Text(title).First;
        RenderSliver renderSliverAppBar = tester.RenderObject<RenderSliver>(Find.ByType<SliverAppBar>());
        Assert.Equal(renderSliverAppBar.Geometry!.ScrollExtent - 28.0, tester.GetBottomLeft(expandedTitle).Dy);
        AppBarTestHelpers.VerifyTextNotClipped(expandedTitle, tester);

        tester.PumpWidget(BuildAppBar(textScaleFactor: 2.0));
        Assert.Equal(renderSliverAppBar.Geometry!.ScrollExtent - 28.0, tester.GetBottomLeft(expandedTitle).Dy);
        AppBarTestHelpers.VerifyTextNotClipped(expandedTitle, tester);

        // The bottom padding of the expanded title needs to be reduced for it to be
        // fully visible.
        tester.PumpWidget(BuildAppBar(textScaleFactor: 3.0));
        Assert.Equal(124.0, tester.GetBottomLeft(expandedTitle).Dy);
        AppBarTestHelpers.VerifyTextNotClipped(expandedTitle, tester);
    }

    [Fact(DisplayName = "SliverAppBar.medium collapsed title does not overlap with leading/actions widgets")]
    public void SliverAppBarMediumCollapsedTitleDoesNotOverlapWithLeadingActionsWidgets()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        string title = "Medium SliverAppBar Very Long Title";
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new CustomScrollView(
            primary: true,
            slivers: [
                new SliverPadding(
                    padding: EdgeInsets.Symmetric(horizontal: 200),
                    sliver: SliverAppBar.Medium(
                        leading: new IconButton(icon: new Icon(Icons.Menu), onPressed: () => { }),
                        title: new Text(title, maxLines: 1),
                        centerTitle: true,
                        actions: [new Icon(Icons.Search), new Icon(Icons.Sort), new Icon(Icons.MoreVert)])),
                new SliverToBoxAdapter(child: new Container(height: 1200, color: MaterialColors.Orange[400]))
            ]))));

        // Scroll to collapse the SliverAppBar.
        ScrollController controller = AppBarTestHelpers.PrimaryController(tester);
        controller.JumpTo(45);
        tester.PumpAndSettle();

        Offset leadingOffset = tester.GetTopRight(Find.ByIcon(Icons.Menu));
        Offset titleOffset = tester.GetTopLeft(Find.Text(title).Last);
        // The title widget should be to the right of the leading widget.
        Assert.True(titleOffset.Dx > leadingOffset.Dx);

        titleOffset = tester.GetTopRight(Find.Text(title).Last);
        Offset searchOffset = tester.GetTopLeft(Find.ByIcon(Icons.Search));
        // The title widget should be to the left of the search icon.
        Assert.True(titleOffset.Dx < searchOffset.Dx);
    }

    [Fact(DisplayName = "SliverAppBar.large collapsed title does not overlap with leading/actions widgets")]
    public void SliverAppBarLargeCollapsedTitleDoesNotOverlapWithLeadingActionsWidgets()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        string title = "Large SliverAppBar Very Long Title";
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new CustomScrollView(
            primary: true,
            slivers: [
                new SliverPadding(
                    padding: EdgeInsets.Symmetric(horizontal: 200),
                    sliver: SliverAppBar.Large(
                        leading: new IconButton(icon: new Icon(Icons.Menu), onPressed: () => { }),
                        title: new Text(title, maxLines: 1),
                        centerTitle: true,
                        actions: [new Icon(Icons.Search), new Icon(Icons.Sort), new Icon(Icons.MoreVert)])),
                new SliverToBoxAdapter(child: new Container(height: 1200, color: MaterialColors.Orange[400]))
            ]))));

        // Scroll to collapse the SliverAppBar.
        ScrollController controller = AppBarTestHelpers.PrimaryController(tester);
        controller.JumpTo(45);
        tester.PumpAndSettle();

        Offset leadingOffset = tester.GetTopRight(Find.ByIcon(Icons.Menu));
        Offset titleOffset = tester.GetTopLeft(Find.Text(title).Last);
        // The title widget should be to the right of the leading widget.
        Assert.True(titleOffset.Dx > leadingOffset.Dx);

        titleOffset = tester.GetTopRight(Find.Text(title).Last);
        Offset searchOffset = tester.GetTopLeft(Find.ByIcon(Icons.Search));
        // The title widget should be to the left of the search icon.
        Assert.True(titleOffset.Dx < searchOffset.Dx);
    }

    [Fact(DisplayName = "SliverAppBar.medium respects title spacing")]
    public void SliverAppBarMediumRespectsTitleSpacing()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        string title = "Medium SliverAppBar Very Long Title";
        double titleSpacing = 16.0;

        Widget BuildWidget(double? titleSpacing = null, bool? centerTitle = null)
        {
            return new MaterialApp(home: new Scaffold(body: new CustomScrollView(
                primary: true,
                slivers: [
                    new SliverPadding(
                        padding: EdgeInsets.Symmetric(horizontal: 200),
                        sliver: SliverAppBar.Medium(
                            leading: new IconButton(onPressed: () => { }, icon: new Icon(Icons.Menu)),
                            title: new Text(title, maxLines: 1),
                            centerTitle: centerTitle,
                            titleSpacing: titleSpacing,
                            actions: [
                                new IconButton(onPressed: () => { }, icon: new Icon(Icons.Sort)),
                                new IconButton(onPressed: () => { }, icon: new Icon(Icons.MoreVert))
                            ])),
                    new SliverToBoxAdapter(child: new Container(height: 1200, color: MaterialColors.Orange[400]))
                ])));
        }

        tester.PumpWidget(BuildWidget());

        Finder collapsedTitle = Find.Text(title).Last;

        // Scroll to collapse the SliverAppBar.
        ScrollController controller = AppBarTestHelpers.PrimaryController(tester);
        controller.JumpTo(120);
        tester.PumpAndSettle();

        // By default, title widget should be to the right of the
        // leading widget and title spacing should be respected.
        Offset titleOffset = tester.GetTopLeft(collapsedTitle);
        Offset iconButtonOffset = tester.GetTopRight(Find.Ancestor(
            of: Find.WidgetWithIcon<IconButton>(Icons.Menu),
            matching: Find.ByType<ConstrainedBox>()));
        Assert.Equal(iconButtonOffset.Dx + titleSpacing, titleOffset.Dx);

        tester.PumpWidget(BuildWidget(centerTitle: true));
        // Scroll to collapse the SliverAppBar.
        controller = AppBarTestHelpers.PrimaryController(tester);
        controller.JumpTo(120);
        tester.PumpAndSettle();

        // By default, title widget should be to the left of the first
        // trailing widget and title spacing should be respected.
        titleOffset = tester.GetTopRight(collapsedTitle);
        iconButtonOffset = tester.GetTopLeft(Find.WidgetWithIcon<IconButton>(Icons.Sort));
        Assert.Equal(iconButtonOffset.Dx - titleSpacing, titleOffset.Dx);

        // Test custom title spacing, set to 0.0.
        tester.PumpWidget(BuildWidget(titleSpacing: 0.0));
        // Scroll to collapse the SliverAppBar.
        controller = AppBarTestHelpers.PrimaryController(tester);
        controller.JumpTo(120);
        tester.PumpAndSettle();

        // The title widget should be to the right of the leading
        // widget with no spacing.
        titleOffset = tester.GetTopLeft(collapsedTitle);
        iconButtonOffset = tester.GetTopRight(Find.Ancestor(
            of: Find.WidgetWithIcon<IconButton>(Icons.Menu),
            matching: Find.ByType<ConstrainedBox>()));
        Assert.Equal(iconButtonOffset.Dx, titleOffset.Dx);

        // Set centerTitle to true so the end of the title can reach
        // the action widgets.
        tester.PumpWidget(BuildWidget(titleSpacing: 0.0, centerTitle: true));
        // Scroll to collapse the SliverAppBar.
        controller = AppBarTestHelpers.PrimaryController(tester);
        controller.JumpTo(120);
        tester.PumpAndSettle();

        // The title widget should be to the left of the first
        // leading widget with no spacing.
        titleOffset = tester.GetTopRight(collapsedTitle);
        iconButtonOffset = tester.GetTopLeft(Find.WidgetWithIcon<IconButton>(Icons.Sort));
        Assert.Equal(iconButtonOffset.Dx, titleOffset.Dx);
    }

    [Fact(DisplayName = "SliverAppBar.large respects title spacing")]
    public void SliverAppBarLargeRespectsTitleSpacing()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        string title = "Large SliverAppBar Very Long Title";
        double titleSpacing = 16.0;

        Widget BuildWidget(double? titleSpacing = null, bool? centerTitle = null)
        {
            return new MaterialApp(home: new Scaffold(body: new CustomScrollView(
                primary: true,
                slivers: [
                    new SliverPadding(
                        padding: EdgeInsets.Symmetric(horizontal: 200),
                        sliver: SliverAppBar.Large(
                            leading: new IconButton(onPressed: () => { }, icon: new Icon(Icons.Menu)),
                            title: new Text(title, maxLines: 1),
                            centerTitle: centerTitle,
                            titleSpacing: titleSpacing,
                            actions: [
                                new IconButton(onPressed: () => { }, icon: new Icon(Icons.Sort)),
                                new IconButton(onPressed: () => { }, icon: new Icon(Icons.MoreVert))
                            ])),
                    new SliverToBoxAdapter(child: new Container(height: 1200, color: MaterialColors.Orange[400]))
                ])));
        }

        tester.PumpWidget(BuildWidget());

        Finder collapsedTitle = Find.Text(title).Last;

        // Scroll to collapse the SliverAppBar.
        ScrollController controller = AppBarTestHelpers.PrimaryController(tester);
        controller.JumpTo(160);
        tester.PumpAndSettle();

        // By default, title widget should be to the right of the leading
        // widget and title spacing should be respected.
        Offset titleOffset = tester.GetTopLeft(collapsedTitle);
        Offset iconButtonOffset = tester.GetTopRight(Find.Ancestor(
            of: Find.WidgetWithIcon<IconButton>(Icons.Menu),
            matching: Find.ByType<ConstrainedBox>()));
        Assert.Equal(iconButtonOffset.Dx + titleSpacing, titleOffset.Dx);

        tester.PumpWidget(BuildWidget(centerTitle: true));
        // Scroll to collapse the SliverAppBar.
        controller = AppBarTestHelpers.PrimaryController(tester);
        controller.JumpTo(160);
        tester.PumpAndSettle();

        // By default, title widget should be to the left of the
        // leading widget and title spacing should be respected.
        titleOffset = tester.GetTopRight(collapsedTitle);
        iconButtonOffset = tester.GetTopLeft(Find.WidgetWithIcon<IconButton>(Icons.Sort));
        Assert.Equal(iconButtonOffset.Dx - titleSpacing, titleOffset.Dx);

        // Test custom title spacing, set to 0.0.
        tester.PumpWidget(BuildWidget(titleSpacing: 0.0));
        controller = AppBarTestHelpers.PrimaryController(tester);
        controller.JumpTo(160);
        tester.PumpAndSettle();

        // The title widget should be to the right of the leading
        // widget with no spacing.
        titleOffset = tester.GetTopLeft(collapsedTitle);
        iconButtonOffset = tester.GetTopRight(Find.Ancestor(
            of: Find.WidgetWithIcon<IconButton>(Icons.Menu),
            matching: Find.ByType<ConstrainedBox>()));
        Assert.Equal(iconButtonOffset.Dx, titleOffset.Dx);

        // Set centerTitle to true so the end of the title can reach
        // the action widgets.
        tester.PumpWidget(BuildWidget(titleSpacing: 0.0, centerTitle: true));
        // Scroll to collapse the SliverAppBar.
        controller = AppBarTestHelpers.PrimaryController(tester);
        controller.JumpTo(160);
        tester.PumpAndSettle();

        // The title widget should be to the left of the first
        // leading widget with no spacing.
        titleOffset = tester.GetTopRight(collapsedTitle);
        iconButtonOffset = tester.GetTopLeft(Find.WidgetWithIcon<IconButton>(Icons.Sort));
        Assert.Equal(iconButtonOffset.Dx, titleOffset.Dx);
    }

    [Fact(DisplayName = "SliverAppBar.medium without the leading widget updates collapsed title padding")]
    public void SliverAppBarMediumWithoutTheLeadingWidgetUpdatesCollapsedTitlePadding()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        string title = "Medium SliverAppBar Title";
        double leadingPadding = 56.0;
        double titleSpacing = 16.0;

        Widget BuildWidget(bool showLeading = true)
        {
            return new MaterialApp(home: new Scaffold(body: new CustomScrollView(
                primary: true,
                slivers: [
                    SliverAppBar.Medium(
                        automaticallyImplyLeading: false,
                        leading: showLeading
                            ? new IconButton(icon: new Icon(Icons.Menu), onPressed: () => { })
                            : null,
                        title: new Text(title)),
                    new SliverToBoxAdapter(child: new Container(height: 1200, color: MaterialColors.Orange[400]))
                ])));
        }

        tester.PumpWidget(BuildWidget());

        Finder collapsedTitle = Find.Text(title).Last;

        // Scroll to collapse the SliverAppBar.
        ScrollController controller = AppBarTestHelpers.PrimaryController(tester);
        controller.JumpTo(45);
        tester.PumpAndSettle();

        // If the leading widget is present, the title widget should be to the
        // right of the leading widget and title spacing should be respected.
        Offset titleOffset = tester.GetTopLeft(collapsedTitle);
        Assert.Equal(leadingPadding + titleSpacing, titleOffset.Dx);

        // Hide the leading widget.
        tester.PumpWidget(BuildWidget(showLeading: false));
        // Scroll to collapse the SliverAppBar.
        controller = AppBarTestHelpers.PrimaryController(tester);
        controller.JumpTo(45);
        tester.PumpAndSettle();

        // If the leading widget is not present, the title widget will
        // only have the default title spacing.
        titleOffset = tester.GetTopLeft(collapsedTitle);
        Assert.Equal(titleSpacing, titleOffset.Dx);
    }

    [Fact(DisplayName = "SliverAppBar.large without the leading widget updates collapsed title padding")]
    public void SliverAppBarLargeWithoutTheLeadingWidgetUpdatesCollapsedTitlePadding()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        string title = "Large SliverAppBar Title";
        double leadingPadding = 56.0;
        double titleSpacing = 16.0;

        Widget BuildWidget(bool showLeading = true)
        {
            return new MaterialApp(home: new Scaffold(body: new CustomScrollView(
                primary: true,
                slivers: [
                    SliverAppBar.Large(
                        automaticallyImplyLeading: false,
                        leading: showLeading
                            ? new IconButton(icon: new Icon(Icons.Menu), onPressed: () => { })
                            : null,
                        title: new Text(title)),
                    new SliverToBoxAdapter(child: new Container(height: 1200, color: MaterialColors.Orange[400]))
                ])));
        }

        tester.PumpWidget(BuildWidget());

        Finder collapsedTitle = Find.Text(title).Last;

        // Scroll CustomScrollView to collapse SliverAppBar.
        ScrollController controller = AppBarTestHelpers.PrimaryController(tester);
        controller.JumpTo(45);
        tester.PumpAndSettle();

        // If the leading widget is present, the title widget should be to the
        // right of the leading widget and title spacing should be respected.
        Offset titleOffset = tester.GetTopLeft(collapsedTitle);
        Assert.Equal(leadingPadding + titleSpacing, titleOffset.Dx);

        // Hide the leading widget.
        tester.PumpWidget(BuildWidget(showLeading: false));
        // Scroll to collapse the SliverAppBar.
        controller = AppBarTestHelpers.PrimaryController(tester);
        controller.JumpTo(45);
        tester.PumpAndSettle();

        // If the leading widget is not present, the title widget will
        // only have the default title spacing.
        titleOffset = tester.GetTopLeft(collapsedTitle);
        Assert.Equal(titleSpacing, titleOffset.Dx);
    }

    private static readonly double CollapsedHeight = MaterialConstants.ToolbarHeight;

    private static readonly double ExpandedHeight = 200.0;

    private static readonly Color ScrolledColor = new Color(0xff00ff00);

    private static readonly Color DefaultColor = new Color(0xff0000ff);

    private static Widget BuildSliverApp(
        double contentHeight,
        bool reverse = false,
        bool includeFlexibleSpace = false)
    {
        return new MaterialApp(home: new Scaffold(body: new CustomScrollView(
            reverse: reverse,
            slivers: [
                new SliverAppBar(
                    elevation: 0,
                    backgroundColor: WidgetStateColor.ResolveWith(states =>
                    {
                        return states.Contains(WidgetState.ScrolledUnder) ? ScrolledColor : DefaultColor;
                    }),
                    expandedHeight: ExpandedHeight,
                    pinned: true,
                    flexibleSpace: includeFlexibleSpace
                        ? new FlexibleSpaceBar(title: new Text("SliverAppBar"))
                        : null),
                SliverList.FromChildren(children: [new Container(height: contentHeight, color: MaterialColors.Teal)])
            ])));
    }

    [Fact(DisplayName = "backgroundColor with FlexibleSpace")]
    public void BackgroundColorWithFlexibleSpace()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildSliverApp(contentHeight: 1200.0, includeFlexibleSpace: true));

        Assert.Equal(DefaultColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));
        Assert.Equal(ExpandedHeight, tester.GetSize(AppBarTestHelpers.FindAppBarMaterial()).Height);

        TestGesture gesture = tester.StartGesture(new Offset(50.0, 400.0), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -ExpandedHeight));
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(ScrolledColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));
        Assert.Equal(CollapsedHeight, tester.GetSize(AppBarTestHelpers.FindAppBarMaterial()).Height);

        gesture = tester.StartGesture(new Offset(50.0, 300.0), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, ExpandedHeight));
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(DefaultColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));
        Assert.Equal(ExpandedHeight, tester.GetSize(AppBarTestHelpers.FindAppBarMaterial()).Height);
    }

    [Fact(DisplayName = "backgroundColor - reverse")]
    public void BackgroundColorReverse()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildSliverApp(contentHeight: 1200.0, reverse: true));

        Assert.Equal(DefaultColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));
        Assert.Equal(ExpandedHeight, tester.GetSize(AppBarTestHelpers.FindAppBarMaterial()).Height);

        TestGesture gesture = tester.StartGesture(new Offset(50.0, 400.0), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, ExpandedHeight));
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(ScrolledColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));
        Assert.Equal(CollapsedHeight, tester.GetSize(AppBarTestHelpers.FindAppBarMaterial()).Height);

        gesture = tester.StartGesture(new Offset(50.0, 300.0), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -ExpandedHeight));
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(DefaultColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));
        Assert.Equal(ExpandedHeight, tester.GetSize(AppBarTestHelpers.FindAppBarMaterial()).Height);
    }

    [Fact(DisplayName = "backgroundColor with FlexibleSpace - reverse")]
    public void BackgroundColorWithFlexibleSpaceReverse()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildSliverApp(contentHeight: 1200.0, reverse: true, includeFlexibleSpace: true));

        Assert.Equal(DefaultColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));
        Assert.Equal(ExpandedHeight, tester.GetSize(AppBarTestHelpers.FindAppBarMaterial()).Height);

        TestGesture gesture = tester.StartGesture(new Offset(50.0, 400.0), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, ExpandedHeight));
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(ScrolledColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));
        Assert.Equal(CollapsedHeight, tester.GetSize(AppBarTestHelpers.FindAppBarMaterial()).Height);

        gesture = tester.StartGesture(new Offset(50.0, 300.0), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -ExpandedHeight));
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(DefaultColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));
        Assert.Equal(ExpandedHeight, tester.GetSize(AppBarTestHelpers.FindAppBarMaterial()).Height);
    }

    [Fact(DisplayName = "backgroundColor - not triggered in reverse for short content")]
    public void BackgroundColorNotTriggeredInReverseForShortContent()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildSliverApp(contentHeight: 200, reverse: true));

        // In reverse, the content here is not long enough to scroll under the app
        // bar.
        Assert.Equal(DefaultColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));
        Assert.Equal(ExpandedHeight, tester.GetSize(AppBarTestHelpers.FindAppBarMaterial()).Height);

        TestGesture gesture = tester.StartGesture(new Offset(50.0, 400.0), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, ExpandedHeight));
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(DefaultColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));
        Assert.Equal(ExpandedHeight, tester.GetSize(AppBarTestHelpers.FindAppBarMaterial()).Height);
    }

    [Fact(DisplayName = "backgroundColor with FlexibleSpace - not triggered in reverse for short content")]
    public void BackgroundColorWithFlexibleSpaceNotTriggeredInReverseForShortContent()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildSliverApp(contentHeight: 200, reverse: true, includeFlexibleSpace: true));

        // In reverse, the content here is not long enough to scroll under the app
        // bar.
        Assert.Equal(DefaultColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));
        Assert.Equal(ExpandedHeight, tester.GetSize(AppBarTestHelpers.FindAppBarMaterial()).Height);

        TestGesture gesture = tester.StartGesture(new Offset(50.0, 400.0), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, ExpandedHeight));
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(DefaultColor, AppBarTestHelpers.GetAppBarBackgroundColor(tester));
        Assert.Equal(ExpandedHeight, tester.GetSize(AppBarTestHelpers.FindAppBarMaterial()).Height);
    }

    [Fact(DisplayName = "SliverAppBar default configuration")]
    public void SliverAppBarDefaultConfiguration()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildSliverAppBarApp());

        ScrollController controller = AppBarTestHelpers.PrimaryController(tester);
        Assert.Equal(0.0, controller.Offset);
        Finds.OneWidget(Find.ByType<SliverAppBar>());

        double initialAppBarHeight = AppBarTestHelpers.AppBarHeight(tester);
        double initialTabBarHeight = AppBarTestHelpers.TabBarHeight(tester);

        // Scroll the not-pinned appbar partially out of view
        controller.JumpTo(50.0);
        tester.Pump();
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(initialAppBarHeight, AppBarTestHelpers.AppBarHeight(tester));
        Assert.Equal(initialTabBarHeight, AppBarTestHelpers.TabBarHeight(tester));

        // Scroll the not-pinned appbar out of view
        controller.JumpTo(600.0);
        tester.Pump();
        Finds.Nothing(Find.ByType<SliverAppBar>());
        Assert.Equal(initialAppBarHeight, AppBarTestHelpers.AppBarHeight(tester));
        Assert.Equal(initialTabBarHeight, AppBarTestHelpers.TabBarHeight(tester));

        // Scroll the not-pinned appbar back into view
        controller.JumpTo(0.0);
        tester.Pump();
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(initialAppBarHeight, AppBarTestHelpers.AppBarHeight(tester));
        Assert.Equal(initialTabBarHeight, AppBarTestHelpers.TabBarHeight(tester));
    }

    [Fact(DisplayName = "SliverAppBar expandedHeight, pinned")]
    public void SliverAppBarExpandedHeightPinned()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildSliverAppBarApp(pinned: true, expandedHeight: 128.0));

        ScrollController controller = AppBarTestHelpers.PrimaryController(tester);
        Assert.Equal(0.0, controller.Offset);
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(128.0, AppBarTestHelpers.AppBarHeight(tester));

        double initialAppBarHeight = 128.0;
        double initialTabBarHeight = AppBarTestHelpers.TabBarHeight(tester);

        // Scroll the not-pinned appbar, collapsing the expanded height. At this
        // point both the toolbar and the tabbar are visible.
        controller.JumpTo(600.0);
        tester.Pump();
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(initialTabBarHeight, AppBarTestHelpers.TabBarHeight(tester));
        Assert.True(AppBarTestHelpers.AppBarHeight(tester) < initialAppBarHeight);
        Assert.True(AppBarTestHelpers.AppBarHeight(tester) > initialTabBarHeight);

        // Scroll the not-pinned appbar back into view
        controller.JumpTo(0.0);
        tester.Pump();
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(initialAppBarHeight, AppBarTestHelpers.AppBarHeight(tester));
        Assert.Equal(initialTabBarHeight, AppBarTestHelpers.TabBarHeight(tester));
    }

    [Fact(DisplayName = "SliverAppBar expandedHeight, pinned and floating")]
    public void SliverAppBarExpandedHeightPinnedAndFloating()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildSliverAppBarApp(floating: true, pinned: true, expandedHeight: 128.0));

        ScrollController controller = AppBarTestHelpers.PrimaryController(tester);
        Assert.Equal(0.0, controller.Offset);
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(128.0, AppBarTestHelpers.AppBarHeight(tester));

        double initialAppBarHeight = 128.0;
        double initialTabBarHeight = AppBarTestHelpers.TabBarHeight(tester);

        // Scroll the floating-pinned appbar, collapsing the expanded height. At this
        // point only the tabBar is visible.
        controller.JumpTo(600.0);
        tester.Pump();
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(initialTabBarHeight, AppBarTestHelpers.TabBarHeight(tester));
        Assert.True(AppBarTestHelpers.AppBarHeight(tester) < initialAppBarHeight);
        Assert.Equal(initialTabBarHeight, AppBarTestHelpers.AppBarHeight(tester));

        // Scroll the floating-pinned appbar back into view
        controller.JumpTo(0.0);
        tester.Pump();
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(initialAppBarHeight, AppBarTestHelpers.AppBarHeight(tester));
        Assert.Equal(initialTabBarHeight, AppBarTestHelpers.TabBarHeight(tester));
    }

    [Fact(DisplayName = "SliverAppBar expandedHeight, floating with snap:true")]
    public void SliverAppBarExpandedHeightFloatingWithSnapTrue()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildSliverAppBarApp(floating: true, snap: true, expandedHeight: 128.0));
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(0.0, AppBarTestHelpers.AppBarTop(tester));
        Assert.Equal(128.0, AppBarTestHelpers.AppBarHeight(tester));
        Assert.Equal(128.0, AppBarTestHelpers.AppBarBottom(tester));

        // Scroll to the middle of the list. The (floating) appbar is no longer visible.
        ScrollPosition position = tester.State<ScrollableState>(Find.ByType<Scrollable>()).Position;
        position.JumpTo(256.00);
        tester.PumpAndSettle();
        Finds.Nothing(Find.ByType<SliverAppBar>());
        Assert.True(AppBarTestHelpers.AppBarTop(tester) <= -128.0);

        // Drag the scrollable up and down. The app bar should not snap open, its
        // height should just track the drag offset.
        TestGesture gesture = tester.StartGesture(new Offset(50.0, 256.0), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, 128.0)); // drag the appbar all the way open
        tester.Pump();
        Assert.Equal(0.0, AppBarTestHelpers.AppBarTop(tester));
        Assert.Equal(128.0, AppBarTestHelpers.AppBarHeight(tester));

        gesture.MoveBy(new Offset(0.0, -50.0));
        tester.Pump();
        Assert.Equal(78.0, AppBarTestHelpers.AppBarBottom(tester)); // 78 == 128 - 50

        // Trigger the snap open animation: drag down and release
        gesture.MoveBy(new Offset(0.0, 10.0));
        gesture.Up();

        // Now verify that the appbar is animating open
        tester.Pump();
        tester.Pump(Ms(50));
        double bottom = AppBarTestHelpers.AppBarBottom(tester);
        Assert.True(bottom > 88.0); // 88 = 78 + 10

        tester.Pump();
        tester.Pump(Ms(50));
        Assert.True(AppBarTestHelpers.AppBarBottom(tester) > bottom);

        // The animation finishes when the appbar is full height.
        tester.PumpAndSettle();
        Assert.Equal(128.0, AppBarTestHelpers.AppBarHeight(tester));

        // Now that the app bar is open, perform the same drag scenario
        // in reverse: drag the appbar up and down and then trigger the
        // snap closed animation.
        gesture = tester.StartGesture(new Offset(50.0, 256.0), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -128.0)); // drag the appbar closed
        tester.Pump();
        Assert.Equal(0.0, AppBarTestHelpers.AppBarBottom(tester));

        gesture.MoveBy(new Offset(0.0, 100.0));
        tester.Pump();
        Assert.Equal(100.0, AppBarTestHelpers.AppBarBottom(tester));

        // Trigger the snap close animation: drag upwards and release
        gesture.MoveBy(new Offset(0.0, -10.0));
        gesture.Up();

        // Now verify that the appbar is animating closed
        tester.Pump();
        tester.Pump(Ms(50));
        bottom = AppBarTestHelpers.AppBarBottom(tester);
        Assert.True(bottom < 90.0);

        tester.Pump();
        tester.Pump(Ms(50));
        Assert.True(AppBarTestHelpers.AppBarBottom(tester) < bottom);

        // The animation finishes when the appbar is off screen.
        tester.PumpAndSettle();
        Assert.True(AppBarTestHelpers.AppBarTop(tester) <= 0.0);
        Assert.True(AppBarTestHelpers.AppBarBottom(tester) <= 0.0);
    }

    [Fact(DisplayName = "SliverAppBar expandedHeight, floating and pinned with snap:true")]
    public void SliverAppBarExpandedHeightFloatingAndPinnedWithSnapTrue()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildSliverAppBarApp(floating: true, pinned: true, snap: true, expandedHeight: 128.0));
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(0.0, AppBarTestHelpers.AppBarTop(tester));
        Assert.Equal(128.0, AppBarTestHelpers.AppBarHeight(tester));
        Assert.Equal(128.0, AppBarTestHelpers.AppBarBottom(tester));

        // Scroll to the middle of the list. The only the tab bar is visible
        // because this is a pinned appbar.
        ScrollPosition position = tester.State<ScrollableState>(Find.ByType<Scrollable>()).Position;
        position.JumpTo(256.0);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(0.0, AppBarTestHelpers.AppBarTop(tester));
        Assert.Equal(MaterialConstants.TextTabBarHeight, AppBarTestHelpers.AppBarHeight(tester));

        // Drag the scrollable up and down. The app bar should not snap open, the
        // bottom of the appbar should just track the drag offset.
        TestGesture gesture = tester.StartGesture(new Offset(50.0, 200.0), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, 100.0));
        tester.Pump();
        Assert.Equal(100.0, AppBarTestHelpers.AppBarHeight(tester));

        gesture.MoveBy(new Offset(0.0, -25.0));
        tester.Pump();
        Assert.Equal(75.0, AppBarTestHelpers.AppBarHeight(tester));

        // Trigger the snap animation: drag down and release
        gesture.MoveBy(new Offset(0.0, 10.0));
        gesture.Up();

        // Now verify that the appbar is animating open
        tester.Pump();
        tester.Pump(Ms(50));
        double height = AppBarTestHelpers.AppBarHeight(tester);
        Assert.True(height > 85.0);
        Assert.True(height < 128.0);

        tester.Pump();
        tester.Pump(Ms(50));
        Assert.True(AppBarTestHelpers.AppBarHeight(tester) > height);
        Assert.True(AppBarTestHelpers.AppBarHeight(tester) < 128.0);

        // The animation finishes when the appbar is fully expanded
        tester.PumpAndSettle();
        Assert.Equal(0.0, AppBarTestHelpers.AppBarTop(tester));
        Assert.Equal(128.0, AppBarTestHelpers.AppBarHeight(tester));
        Assert.Equal(128.0, AppBarTestHelpers.AppBarBottom(tester));

        // Now that the appbar is fully expanded, Perform the same drag
        // scenario in reverse: drag the appbar up and down and then trigger
        // the snap closed animation.
        gesture = tester.StartGesture(new Offset(50.0, 256.0), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -128.0));
        tester.Pump();
        Assert.Equal(MaterialConstants.TextTabBarHeight, AppBarTestHelpers.AppBarBottom(tester));

        gesture.MoveBy(new Offset(0.0, 100.0));
        tester.Pump();
        Assert.Equal(100.0, AppBarTestHelpers.AppBarBottom(tester));

        // Trigger the snap close animation: drag upwards and release
        gesture.MoveBy(new Offset(0.0, -10.0));
        gesture.Up();

        // Now verify that the appbar is animating closed
        tester.Pump();
        tester.Pump(Ms(50));
        double bottom = AppBarTestHelpers.AppBarBottom(tester);
        Assert.True(bottom < 90.0);

        tester.Pump();
        tester.Pump(Ms(50));
        Assert.True(AppBarTestHelpers.AppBarBottom(tester) < bottom);

        // The animation finishes when the appbar shrinks back to its pinned height
        tester.PumpAndSettle();
        Assert.True(AppBarTestHelpers.AppBarTop(tester) <= 0.0);
        Assert.Equal(MaterialConstants.TextTabBarHeight, AppBarTestHelpers.AppBarBottom(tester));
    }

    [Fact(DisplayName = "SliverAppBar expandedHeight, collapsedHeight")]
    public void SliverAppBarExpandedHeightCollapsedHeight()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        double expandedAppBarHeight = 400.0;
        double collapsedAppBarHeight = 200.0;

        tester.PumpWidget(BuildSliverAppBarApp(
            collapsedHeight: collapsedAppBarHeight,
            expandedHeight: expandedAppBarHeight));

        ScrollController controller = AppBarTestHelpers.PrimaryController(tester);
        Assert.Equal(0.0, controller.Offset);
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(expandedAppBarHeight, AppBarTestHelpers.AppBarHeight(tester));

        double initialTabBarHeight = AppBarTestHelpers.TabBarHeight(tester);

        // Scroll the not-pinned appbar partially out of view.
        controller.JumpTo(50.0);
        tester.Pump();
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(expandedAppBarHeight - 50.0, AppBarTestHelpers.AppBarHeight(tester));
        Assert.Equal(initialTabBarHeight, AppBarTestHelpers.TabBarHeight(tester));

        // Scroll the not-pinned appbar out of view, to its collapsed height.
        controller.JumpTo(600.0);
        tester.Pump();
        Finds.Nothing(Find.ByType<SliverAppBar>());
        Assert.Equal(collapsedAppBarHeight + initialTabBarHeight, AppBarTestHelpers.AppBarHeight(tester));
        Assert.Equal(initialTabBarHeight, AppBarTestHelpers.TabBarHeight(tester));

        // Scroll the not-pinned appbar back into view.
        controller.JumpTo(0.0);
        tester.Pump();
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(expandedAppBarHeight, AppBarTestHelpers.AppBarHeight(tester));
        Assert.Equal(initialTabBarHeight, AppBarTestHelpers.TabBarHeight(tester));
    }

    [Fact(DisplayName = "Material3 - SliverAppBar.medium defaults")]
    public void Material3SliverAppBarMediumDefaults()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        double collapsedAppBarHeight = 64;
        double expandedAppBarHeight = 112;

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new CustomScrollView(
                primary: true,
                slivers: [
                    SliverAppBar.Medium(title: new Text("AppBar Title")),
                    new SliverToBoxAdapter(child: new Container(height: 1200, color: MaterialColors.Orange[400]))
                ]))));

        ScrollController controller = AppBarTestHelpers.PrimaryController(tester);
        // There are two widgets for the title. The first title is a larger version
        // that is shown at the bottom when the app bar is expanded. It scrolls under
        // the main row until it is completely hidden and then the first title is
        // faded in. The last is the title on the mainrow with the icons. It is
        // transparent when the app bar is expanded, and opaque when it is collapsed.
        Finder expandedTitle = Find.Text("AppBar Title").First;
        Finder expandedTitleClip = Find.Ancestor(of: expandedTitle, matching: Find.ByType<ClipRect>()).First;
        Finder collapsedTitle = Find.Text("AppBar Title").Last;
        Finder collapsedTitleOpacity = Find.Ancestor(of: collapsedTitle, matching: Find.ByType<AnimatedOpacity>());

        // Default, fully expanded app bar.
        Assert.Equal(0.0, controller.Offset);
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(expandedAppBarHeight, AppBarTestHelpers.AppBarHeight(tester));
        Assert.Equal(0.0, tester.Widget<AnimatedOpacity>(collapsedTitleOpacity).Opacity);
        Assert.Equal(expandedAppBarHeight - collapsedAppBarHeight, tester.GetSize(expandedTitleClip).Height);

        // Test the expanded title is positioned correctly.
        Offset titleOffset = tester.GetBottomLeft(expandedTitle);
        Assert.Equal(16.0, titleOffset.Dx);
        Assert.Equal(96.0, titleOffset.Dy);

        AppBarTestHelpers.VerifyTextNotClipped(expandedTitle, tester);

        // Test the expanded title default color.
        Assert.Equal(
            theme.ColorScheme.OnSurface,
            tester.RenderObject<RenderParagraph>(expandedTitle).Text.Style!.Color);

        // Scroll the expanded app bar partially out of view.
        controller.JumpTo(45);
        tester.Pump();
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(expandedAppBarHeight - 45, AppBarTestHelpers.AppBarHeight(tester));
        Assert.Equal(0.0, tester.Widget<AnimatedOpacity>(collapsedTitleOpacity).Opacity);
        Assert.Equal(expandedAppBarHeight - collapsedAppBarHeight - 45, tester.GetSize(expandedTitleClip).Height);

        // Scroll so that it is completely collapsed.
        controller.JumpTo(600);
        tester.Pump();
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(collapsedAppBarHeight, AppBarTestHelpers.AppBarHeight(tester));
        Assert.Equal(1.0, tester.Widget<AnimatedOpacity>(collapsedTitleOpacity).Opacity);
        Assert.Equal(0.0, tester.GetSize(expandedTitleClip).Height);

        // Scroll back to fully expanded.
        controller.JumpTo(0);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(expandedAppBarHeight, AppBarTestHelpers.AppBarHeight(tester));
        Assert.Equal(0.0, tester.Widget<AnimatedOpacity>(collapsedTitleOpacity).Opacity);
        Assert.Equal(expandedAppBarHeight - collapsedAppBarHeight, tester.GetSize(expandedTitleClip).Height);
    }

    [Fact(DisplayName = "Material3 - SliverAppBar.large defaults")]
    public void Material3SliverAppBarLargeDefaults()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        double collapsedAppBarHeight = 64;
        double expandedAppBarHeight = 152;

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new CustomScrollView(
                primary: true,
                slivers: [
                    SliverAppBar.Large(title: new Text("AppBar Title")),
                    new SliverToBoxAdapter(child: new Container(height: 1200, color: MaterialColors.Orange[400]))
                ]))));

        ScrollController controller = AppBarTestHelpers.PrimaryController(tester);
        // There are two widgets for the title. The first title is a larger version
        // that is shown at the bottom when the app bar is expanded. It scrolls under
        // the main row until it is completely hidden and then the first title is
        // faded in. The last is the title on the mainrow with the icons. It is
        // transparent when the app bar is expanded, and opaque when it is collapsed.
        Finder expandedTitle = Find.Text("AppBar Title").First;
        Finder expandedTitleClip = Find.Ancestor(of: expandedTitle, matching: Find.ByType<ClipRect>()).First;
        Finder collapsedTitle = Find.Text("AppBar Title").Last;
        Finder collapsedTitleOpacity = Find.Ancestor(of: collapsedTitle, matching: Find.ByType<AnimatedOpacity>());

        // Default, fully expanded app bar.
        Assert.Equal(0.0, controller.Offset);
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(expandedAppBarHeight, AppBarTestHelpers.AppBarHeight(tester));
        Assert.Equal(0.0, tester.Widget<AnimatedOpacity>(collapsedTitleOpacity).Opacity);
        Assert.Equal(expandedAppBarHeight - collapsedAppBarHeight, tester.GetSize(expandedTitleClip).Height);

        // Test the expanded title is positioned correctly.
        Offset titleOffset = tester.GetBottomLeft(expandedTitle);
        Assert.Equal(16.0, titleOffset.Dx);
        RenderSliver renderSliverAppBar = tester.RenderObject<RenderSliver>(Find.ByType<SliverAppBar>());
        // The expanded title and the bottom padding fits in the flexible space.
        Assert.Equal(renderSliverAppBar.Geometry!.ScrollExtent - 28.0, titleOffset.Dy);
        AppBarTestHelpers.VerifyTextNotClipped(expandedTitle, tester);

        // Test the expanded title default color.
        Assert.Equal(
            theme.ColorScheme.OnSurface,
            tester.RenderObject<RenderParagraph>(expandedTitle).Text.Style!.Color);

        // Scroll the expanded app bar partially out of view.
        controller.JumpTo(45);
        tester.Pump();
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(expandedAppBarHeight - 45, AppBarTestHelpers.AppBarHeight(tester));
        Assert.Equal(0.0, tester.Widget<AnimatedOpacity>(collapsedTitleOpacity).Opacity);
        Assert.Equal(expandedAppBarHeight - collapsedAppBarHeight - 45, tester.GetSize(expandedTitleClip).Height);

        // Scroll so that it is completely collapsed.
        controller.JumpTo(600);
        tester.Pump();
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(collapsedAppBarHeight, AppBarTestHelpers.AppBarHeight(tester));
        Assert.Equal(1.0, tester.Widget<AnimatedOpacity>(collapsedTitleOpacity).Opacity);
        Assert.Equal(0.0, tester.GetSize(expandedTitleClip).Height);

        // Scroll back to fully expanded.
        controller.JumpTo(0);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(expandedAppBarHeight, AppBarTestHelpers.AppBarHeight(tester));
        Assert.Equal(0.0, tester.Widget<AnimatedOpacity>(collapsedTitleOpacity).Opacity);
        Assert.Equal(expandedAppBarHeight - collapsedAppBarHeight, tester.GetSize(expandedTitleClip).Height);
    }

    private static Widget BuildSliverAppBar(
        bool forceElevated,
        double? elevation = null,
        double? themeElevation = null)
    {
        return new MaterialApp(
            theme: new ThemeData(appBarTheme: new AppBarThemeData(
                Elevation: themeElevation,
                ScrolledUnderElevation: themeElevation)),
            home: new CustomScrollView(slivers: [
                new SliverAppBar(
                    title: new Text("Title"),
                    forceElevated: forceElevated,
                    elevation: elevation,
                    scrolledUnderElevation: elevation)
            ]));
    }

    [Fact(DisplayName = "Respects forceElevated parameter")]
    public void RespectsForceElevatedParameter()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/59158.
        AppBar GetAppBar() => tester.Widget<AppBar>(Find.ByType<AppBar>());
        Material.Material GetMaterial() => tester.Widget<Material.Material>(Find.ByType<Material.Material>());
        bool useMaterial3 = new ThemeData().UseMaterial3;

        // When forceElevated is off, SliverAppBar should not be elevated.
        tester.PumpWidget(BuildSliverAppBar(false));
        Assert.Equal(0.0, GetMaterial().Elevation);

        // Default elevation should be used by the material, but
        // the AppBar's elevation should not be specified by SliverAppBar.
        // When useMaterial3 is true, and forceElevated is true, the default elevation
        // should be the value of `scrolledUnderElevation` which is 3.0
        tester.PumpWidget(BuildSliverAppBar(true));
        Assert.Equal(useMaterial3 ? 3.0 : 4.0, GetMaterial().Elevation);
        Assert.Null(GetAppBar().Elevation);

        // SliverAppBar should use the specified elevation.
        tester.PumpWidget(BuildSliverAppBar(true, elevation: 8.0));
        Assert.Equal(8.0, GetMaterial().Elevation);
    }

    [Fact(DisplayName = "Uses elevation of AppBarTheme by default")]
    public void UsesElevationOfAppBarThemeByDefault()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/73525.
        Material.Material GetMaterial() => tester.Widget<Material.Material>(Find.ByType<Material.Material>());

        tester.PumpWidget(BuildSliverAppBar(false, themeElevation: 12.0));
        Assert.Equal(0.0, GetMaterial().Elevation);

        tester.PumpWidget(BuildSliverAppBar(true, themeElevation: 12.0));
        Assert.Equal(12.0, GetMaterial().Elevation);

        tester.PumpWidget(BuildSliverAppBar(true, elevation: 8.0, themeElevation: 12.0));
        Assert.Equal(8.0, GetMaterial().Elevation);
    }

    private static Material.Material GetSliverAppBarMaterial(FrameworkDartTester tester)
    {
        return tester.Widget<Material.Material>(Find.Descendant(
            of: Find.ByType<SliverAppBar>(),
            matching: Find.ByType<Material.Material>()).First);
    }

    private static (ScrollController, Widget) BuildWidget(bool forceMaterialTransparency, Action onPressed)
    {
        double appBarHeight = 120;
        var controller = new ScrollController(initialScrollOffset: appBarHeight);

        return (
            controller,
            new MaterialApp(home: new Scaffold(body: new CustomScrollView(
                controller: controller,
                slivers: [
                    new SliverAppBar(
                        collapsedHeight: appBarHeight,
                        expandedHeight: appBarHeight,
                        pinned: true,
                        elevation: 0,
                        backgroundColor: MaterialColors.Transparent,
                        forceMaterialTransparency: forceMaterialTransparency,
                        title: new Text("AppBar")),
                    SliverList.Builder(
                        itemCount: 20,
                        itemBuilder: (_, index) =>
                        {
                            return new SizedBox(
                                height: appBarHeight,
                                child: index == 0
                                    ? new Align(
                                        alignment: Alignment.TopCenter,
                                        child: new TextButton(onPressed: onPressed, child: new Text("press")))
                                    : new SizedBox());
                        })
                ]))));
    }

    [Fact(DisplayName = "forceMaterialTransparency == true allows gestures beneath the app bar")]
    public void ForceMaterialTransparencyTrueAllowsGesturesBeneathTheAppBar()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        bool buttonWasPressed = false;
        (ScrollController controller, Widget widget) = BuildWidget(
            forceMaterialTransparency: true,
            onPressed: () =>
            {
                buttonWasPressed = true;
            });
        tester.PumpWidget(widget);

        Material.Material material = GetSliverAppBarMaterial(tester);
        Assert.Equal(MaterialType.Transparency, material.Type);

        Finder buttonFinder = Find.ByType<TextButton>();
        tester.Tap(buttonFinder);
        tester.Pump();
        Assert.True(buttonWasPressed);

        controller.Dispose();
    }

    [Fact(DisplayName = "forceMaterialTransparency == false does not allow gestures beneath the app bar")]
    public void ForceMaterialTransparencyFalseDoesNotAllowGesturesBeneathTheAppBar()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // Set this, and tester.tap(warnIfMissed:false), to suppress
        // errors/warning that the button is not hittable (which is expected).
        bool buttonWasPressed = false;
        (ScrollController controller, Widget widget) = BuildWidget(
            forceMaterialTransparency: false,
            onPressed: () =>
            {
                buttonWasPressed = true;
            });
        tester.PumpWidget(widget);

        Material.Material material = GetSliverAppBarMaterial(tester);
        Assert.Equal(MaterialType.Canvas, material.Type);

        Finder buttonFinder = Find.ByType<TextButton>();
        tester.Tap(buttonFinder);
        tester.Pump();
        Assert.False(buttonWasPressed);

        controller.Dispose();
    }

    [Fact(DisplayName = "SliverAppBar positioning of leading and trailing widgets with top padding")]
    public void SliverAppBarPositioningOfLeadingAndTrailingWidgetsWithTopPadding()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var topPadding100 = new MediaQueryData(Padding: EdgeInsets.Only(top: 100.0));
        Key leadingKey = new UniqueKey();
        Key titleKey = new UniqueKey();
        Key trailingKey = new UniqueKey();

        tester.PumpWidget(new Localizations(
            locale: new Locale("en", "US"),
            delegates: [DefaultMaterialLocalizations.Delegate, DefaultWidgetsLocalizations.Delegate],
            child: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new MediaQuery(
                    data: topPadding100,
                    child: new CustomScrollView(
                        primary: true,
                        slivers: [
                            new SliverAppBar(
                                leading: new Placeholder(key: leadingKey),
                                title: new Placeholder(
                                    key: titleKey,
                                    fallbackHeight: MaterialConstants.ToolbarHeight),
                                actions: [new Placeholder(key: trailingKey)])
                        ])))));
        Assert.Equal(Offset.Zero, tester.GetTopLeft(Find.ByType<AppBar>()));
        Assert.Equal(new Offset(800.0 - 56.0, 100.0), tester.GetTopLeft(Find.ByKey(leadingKey)));
        Assert.Equal(new Offset(416.0, 100.0), tester.GetTopLeft(Find.ByKey(titleKey)));
        Assert.Equal(new Offset(0.0, 100.0), tester.GetTopLeft(Find.ByKey(trailingKey)));
    }

    [Fact(DisplayName = "SliverAppBar positioning of leading and trailing widgets with bottom padding")]
    public void SliverAppBarPositioningOfLeadingAndTrailingWidgetsWithBottomPadding()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var topPadding100 = new MediaQueryData(Padding: EdgeInsets.Only(top: 100.0, bottom: 50.0));
        Key leadingKey = new UniqueKey();
        Key titleKey = new UniqueKey();
        Key trailingKey = new UniqueKey();

        tester.PumpWidget(new Localizations(
            locale: new Locale("en", "US"),
            delegates: [DefaultMaterialLocalizations.Delegate, DefaultWidgetsLocalizations.Delegate],
            child: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new MediaQuery(
                    data: topPadding100,
                    child: new CustomScrollView(
                        primary: true,
                        slivers: [
                            new SliverAppBar(
                                leading: new Placeholder(key: leadingKey),
                                title: new Placeholder(key: titleKey),
                                actions: [new Placeholder(key: trailingKey)])
                        ])))));
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 800.00, 100.0 + 56.0), tester.GetRect(Find.ByType<AppBar>()));
        Assert.Equal(Rect.FromLTRB(800.0 - 56.0, 100.0, 800.0, 100.0 + 56.0), tester.GetRect(Find.ByKey(leadingKey)));
        Assert.Equal(Rect.FromLTRB(0.0, 100.0, 400.0, 100.0 + 56.0), tester.GetRect(Find.ByKey(trailingKey)));
    }

    [Fact(DisplayName = "SliverAppBar provides correct semantics in LTR")]
    public void SliverAppBarProvidesCorrectSemanticsInLTR()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new MaterialApp(home: new Center(child: new AppBar(
            leading: new Text("Leading"),
            title: new Text("Title"),
            actions: [new Text("Action 1"), new Text("Action 2"), new Text("Action 3")],
            bottom: new PreferredSize(
                preferredSize: new Size(0.0, MaterialConstants.ToolbarHeight),
                child: new Text("Bottom"))))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                new TestSemantics(children: [
                    new TestSemantics(children: [
                        new TestSemantics(
                            flags: SemanticsFlags.ScopesRoute,
                            children: [
                                new TestSemantics(children: [
                                    new TestSemantics(label: "Leading", textDirection: TextDirection.Ltr),
                                    new TestSemantics(
                                        flags: SemanticsFlags.NamesRoute | SemanticsFlags.IsHeader,
                                        label: "Title",
                                        textDirection: TextDirection.Ltr),
                                    new TestSemantics(label: "Action 1", textDirection: TextDirection.Ltr),
                                    new TestSemantics(label: "Action 2", textDirection: TextDirection.Ltr),
                                    new TestSemantics(label: "Action 3", textDirection: TextDirection.Ltr),
                                    new TestSemantics(label: "Bottom", textDirection: TextDirection.Ltr)
                                ])
                            ])
                    ])
                ])
            ]),
            ignoreRect: true,
            ignoreTransform: true,
            ignoreId: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverAppBar provides correct semantics in RTL")]
    public void SliverAppBarProvidesCorrectSemanticsInRTL()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new MaterialApp(home: new Semantics(
            textDirection: TextDirection.Rtl,
            child: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new Center(child: new AppBar(
                    leading: new Text("Leading"),
                    title: new Text("Title"),
                    actions: [new Text("Action 1"), new Text("Action 2"), new Text("Action 3")],
                    bottom: new PreferredSize(
                        preferredSize: new Size(0.0, MaterialConstants.ToolbarHeight),
                        child: new Text("Bottom"))))))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                new TestSemantics(children: [
                    new TestSemantics(children: [
                        new TestSemantics(
                            flags: SemanticsFlags.ScopesRoute,
                            children: [
                                new TestSemantics(
                                    textDirection: TextDirection.Rtl,
                                    children: [
                                        new TestSemantics(children: [
                                            new TestSemantics(label: "Leading", textDirection: TextDirection.Rtl),
                                            new TestSemantics(
                                                flags: SemanticsFlags.NamesRoute | SemanticsFlags.IsHeader,
                                                label: "Title",
                                                textDirection: TextDirection.Rtl),
                                            new TestSemantics(label: "Action 1", textDirection: TextDirection.Rtl),
                                            new TestSemantics(label: "Action 2", textDirection: TextDirection.Rtl),
                                            new TestSemantics(label: "Action 3", textDirection: TextDirection.Rtl),
                                            new TestSemantics(label: "Bottom", textDirection: TextDirection.Rtl)
                                        ])
                                    ])
                            ])
                    ])
                ])
            ]),
            ignoreRect: true,
            ignoreTransform: true,
            ignoreId: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverAppBar excludes header semantics correctly")]
    public void SliverAppBarExcludesHeaderSemanticsCorrectly()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new MaterialApp(home: new CustomScrollView(slivers: [
            new SliverAppBar(
                leading: new Text("Leading"),
                flexibleSpace: new ExcludeSemantics(child: new Text("Title")),
                actions: [new Text("Action 1")],
                excludeHeaderSemantics: true)
        ])));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                new TestSemantics(
                    textDirection: TextDirection.Ltr,
                    children: [
                        new TestSemantics(children: [
                            new TestSemantics(
                                flags: SemanticsFlags.ScopesRoute,
                                children: [
                                    new TestSemantics(children: [
                                        new TestSemantics(children: [
                                            new TestSemantics(children: [
                                                new TestSemantics(label: "Leading", textDirection: TextDirection.Ltr),
                                                new TestSemantics(label: "Action 1", textDirection: TextDirection.Ltr)
                                            ]),
                                            new TestSemantics()
                                        ]),
                                        new TestSemantics(flags: SemanticsFlags.HasImplicitScrolling)
                                    ])
                                ])
                        ])
                    ])
            ]),
            ignoreRect: true,
            ignoreTransform: true,
            ignoreId: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverAppBar with flexible space has correct semantics order")]
    public void SliverAppBarWithFlexibleSpaceHasCorrectSemanticsOrder()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/64922.
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new MaterialApp(home: new CustomScrollView(slivers: [
            new SliverAppBar(
                leading: new Text("Leading"),
                flexibleSpace: new Text("Flexible space"),
                actions: [new Text("Action 1")])
        ])));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                new TestSemantics(
                    textDirection: TextDirection.Ltr,
                    children: [
                        new TestSemantics(children: [
                            new TestSemantics(
                                flags: SemanticsFlags.ScopesRoute,
                                children: [
                                    new TestSemantics(children: [
                                        new TestSemantics(children: [
                                            new TestSemantics(children: [
                                                new TestSemantics(label: "Leading", textDirection: TextDirection.Ltr),
                                                new TestSemantics(label: "Action 1", textDirection: TextDirection.Ltr)
                                            ]),
                                            new TestSemantics(children: [
                                                new TestSemantics(
                                                    flags: SemanticsFlags.IsHeader,
                                                    label: "Flexible space",
                                                    textDirection: TextDirection.Ltr)
                                            ])
                                        ]),
                                        new TestSemantics(flags: SemanticsFlags.HasImplicitScrolling)
                                    ])
                                ])
                        ])
                    ])
            ]),
            ignoreRect: true,
            ignoreTransform: true,
            ignoreId: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Changing SliverAppBar snap from true to false")]
    public void ChangingSliverAppBarSnapFromTrueToFalse()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/17598
        double appBarHeight = 256.0;
        bool snap = true;

        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder(builder: (_, setState) =>
        {
            return new Scaffold(body: new CustomScrollView(slivers: [
                new SliverAppBar(
                    expandedHeight: appBarHeight,
                    floating: true,
                    snap: snap,
                    actions: [
                        new TextButton(
                            child: new Text("snap=false"),
                            onPressed: () =>
                            {
                                setState(() =>
                                {
                                    snap = false;
                                });
                            })
                    ],
                    flexibleSpace: new FlexibleSpaceBar(background: new Container(
                        height: appBarHeight,
                        color: MaterialColors.Orange))),
                SliverList.FromChildren(children: [new Container(height: 1200.0, color: MaterialColors.Teal)])
            ]));
        })));

        TestGesture gesture = tester.StartGesture(new Offset(50.0, 400.0), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -100.0));
        gesture.Up();

        tester.Tap(Find.Text("snap=false"));
        tester.PumpAndSettle();

        gesture = tester.StartGesture(new Offset(50.0, 400.0), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -100.0));
        gesture.Up();
        tester.Pump();
    }

    [Fact(DisplayName = "SliverAppBar shape default")]
    public void SliverAppBarShapeDefault()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new CustomScrollView(slivers: [
            new SliverAppBar(
                leading: new Text("L"),
                title: new Text("No Scaffold"),
                actions: [new Text("A1"), new Text("A2")])
        ])));

        Finder sliverAppBarFinder = Find.ByType<SliverAppBar>();
        SliverAppBar GetSliverAppBarWidget(Finder finder) => tester.Widget<SliverAppBar>(finder);
        Assert.Null(GetSliverAppBarWidget(sliverAppBarFinder).Shape);

        Finder materialFinder = Find.ByType<Material.Material>();
        Material.Material GetMaterialWidget(Finder finder) => tester.Widget<Material.Material>(finder);
        Assert.Null(GetMaterialWidget(materialFinder).Shape);
    }

    [Fact(DisplayName = "SliverAppBar with shape")]
    public void SliverAppBarWithShape()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var roundedRectangleBorder = new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(15.0)));
        tester.PumpWidget(new MaterialApp(home: new CustomScrollView(slivers: [
            new SliverAppBar(
                leading: new Text("L"),
                title: new Text("No Scaffold"),
                actions: [new Text("A1"), new Text("A2")],
                shape: roundedRectangleBorder)
        ])));

        Finder sliverAppBarFinder = Find.ByType<SliverAppBar>();
        SliverAppBar GetSliverAppBarWidget(Finder finder) => tester.Widget<SliverAppBar>(finder);
        Assert.Equal(roundedRectangleBorder, GetSliverAppBarWidget(sliverAppBarFinder).Shape);

        Finder materialFinder = Find.ByType<Material.Material>();
        Material.Material GetMaterialWidget(Finder finder) => tester.Widget<Material.Material>(finder);
        Assert.Equal(roundedRectangleBorder, GetMaterialWidget(materialFinder).Shape);
    }

    [Fact(DisplayName = "SliverAppBar configures the delegate properly")]
    public void SliverAppBarConfiguresTheDelegateProperly()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        void BuildAndVerifyDelegate(bool pinned, bool floating, bool snap)
        {
            tester.PumpWidget(new MaterialApp(home: new CustomScrollView(slivers: [
                new SliverAppBar(title: new Text("Jumbo"), pinned: pinned, floating: floating, snap: snap)
            ])));

            SliverPersistentHeaderDelegate @delegate = tester.Widget<SliverPersistentHeader>(
                Find.ByType<SliverPersistentHeader>()).Delegate;

            // Ensure we have a non-null vsync when it's needed.
            if (!floating || (@delegate.SnapConfiguration is null && @delegate.ShowOnScreenConfiguration is null))
            {
                Assert.NotNull(@delegate.Vsync);
            }

            Assert.Equal(snap && floating, @delegate.ShowOnScreenConfiguration is not null);
        }

        BuildAndVerifyDelegate(pinned: false, floating: true, snap: false);
        BuildAndVerifyDelegate(pinned: false, floating: true, snap: true);

        BuildAndVerifyDelegate(pinned: true, floating: true, snap: false);
        BuildAndVerifyDelegate(pinned: true, floating: true, snap: true);
    }

    [Fact(DisplayName = "SliverAppBar default collapsedHeight with respect to toolbarHeight")]
    public void SliverAppBarDefaultCollapsedHeightWithRespectToToolbarHeight()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        double toolbarHeight = 100.0;

        tester.PumpWidget(BuildSliverAppBarApp(toolbarHeight: toolbarHeight));

        ScrollController controller = AppBarTestHelpers.PrimaryController(tester);
        double initialTabBarHeight = AppBarTestHelpers.TabBarHeight(tester);

        // Scroll the not-pinned appbar out of view, to its collapsed height.
        controller.JumpTo(300.0);
        tester.Pump();
        Finds.Nothing(Find.ByType<SliverAppBar>());
        // By default, the collapsedHeight is toolbarHeight + bottom.preferredSize.height,
        // in this case initialTabBarHeight.
        Assert.Equal(toolbarHeight + initialTabBarHeight, AppBarTestHelpers.AppBarHeight(tester));
    }

    [Fact(DisplayName = "SliverAppBar collapsedHeight")]
    public void SliverAppBarCollapsedHeight()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        double collapsedHeight = 56.0;

        tester.PumpWidget(BuildSliverAppBarApp(collapsedHeight: collapsedHeight));

        ScrollController controller = AppBarTestHelpers.PrimaryController(tester);
        double initialTabBarHeight = AppBarTestHelpers.TabBarHeight(tester);

        // Scroll the not-pinned appbar out of view, to its collapsed height.
        controller.JumpTo(300.0);
        tester.Pump();
        Finds.Nothing(Find.ByType<SliverAppBar>());
        Assert.Equal(collapsedHeight + initialTabBarHeight, AppBarTestHelpers.AppBarHeight(tester));
    }

    [Fact(DisplayName = "SliverAppBar respects leadingWidth")]
    public void SliverAppBarRespectsLeadingWidth()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var key = new ValueKey<string>("leading");
        tester.PumpWidget(new MaterialApp(home: new CustomScrollView(slivers: [
            new SliverAppBar(leading: new Placeholder(key: key), leadingWidth: 100, title: new Text("Title"))
        ])));

        // By default toolbarHeight is 56.0.
        Assert.Equal(Rect.FromLTRB(0, 0, 100, 56), tester.GetRect(Find.ByKey(key)));
    }

    [Fact(DisplayName = "SliverAppBar.titleSpacing defaults to NavigationToolbar.kMiddleSpacing")]
    public void SliverAppBarTitleSpacingDefaultsToNavigationToolbarKMiddleSpacing()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildSliverAppBarApp());

        NavigationToolbar navToolBar = tester.Widget<NavigationToolbar>(Find.ByType<NavigationToolbar>());
        Assert.Equal(NavigationToolbar.KMiddleSpacing, navToolBar.MiddleSpacing);
    }

    // Regression test for https://github.com/flutter/flutter/issues/158158.
    [Fact(DisplayName = "SliverAppBar should update TabBar before TabBar build")]
    public void SliverAppBarShouldUpdateTabBarBeforeTabBarBuild()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        List<Tab> tabs = [new Tab(text: "initial tab")];

        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder(builder: (_, setState) =>
        {
            return new DefaultTabController(
                length: tabs.Count,
                child: new Scaffold(body: new CustomScrollView(slivers: [
                    new SliverAppBar(
                        actions: [
                            new TextButton(
                                child: new Text("Add Tab"),
                                onPressed: () =>
                                {
                                    setState(() =>
                                    {
                                        tabs.Add(new Tab(text: $"Tab {tabs.Count}"));
                                    });
                                })
                        ],
                        bottom: new TabBar(tabs: tabs))
                ])));
        })));

        // Initializes with only initial tabs.
        Finds.OneWidget(Find.Text("initial tab"));
        Finds.Nothing(Find.Text("Tab 1"));
        Finds.Nothing(Find.Text("Tab 2"));

        // No crash after tabs added.
        tester.Tap(Find.Text("Add Tab"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Tab 1"));
        Finds.Nothing(Find.Text("Tab 2"));
        Assert.Null(tester.TakeException());
    }

    // These tests are only relevant for Material 2. Once Material 2
    // support is deprecated and the APIs are removed, these tests
    // can be deleted.
    [Fact(DisplayName = "Material2 - SliverAppBar.medium defaults")]
    public void Material2SliverAppBarMediumDefaults()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(useMaterial3: false);
        double collapsedAppBarHeight = 64;
        double expandedAppBarHeight = 112;

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new CustomScrollView(
                primary: true,
                slivers: [
                    SliverAppBar.Medium(title: new Text("AppBar Title")),
                    new SliverToBoxAdapter(child: new Container(height: 1200, color: MaterialColors.Orange[400]))
                ]))));

        ScrollController controller = AppBarTestHelpers.PrimaryController(tester);
        // There are two widgets for the title. The first title is a larger version
        // that is shown at the bottom when the app bar is expanded. It scrolls under
        // the main row until it is completely hidden and then the first title is
        // faded in. The last is the title on the mainrow with the icons. It is
        // transparent when the app bar is expanded, and opaque when it is collapsed.
        Finder expandedTitle = Find.Text("AppBar Title").First;
        Finder expandedTitleClip = Find.Ancestor(of: expandedTitle, matching: Find.ByType<ClipRect>());
        Finder collapsedTitle = Find.Text("AppBar Title").Last;
        Finder collapsedTitleOpacity = Find.Ancestor(of: collapsedTitle, matching: Find.ByType<AnimatedOpacity>());

        // Default, fully expanded app bar.
        Assert.Equal(0.0, controller.Offset);
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(expandedAppBarHeight, AppBarTestHelpers.AppBarHeight(tester));
        Assert.Equal(0.0, tester.Widget<AnimatedOpacity>(collapsedTitleOpacity).Opacity);
        Assert.Equal(expandedAppBarHeight - collapsedAppBarHeight, tester.GetSize(expandedTitleClip).Height);

        // Test the expanded title is positioned correctly.
        Offset titleOffset = tester.GetBottomLeft(expandedTitle);
        Assert.Equal(new Offset(16.0, 92.0), titleOffset);

        // Test the expanded title default color.
        Assert.Equal(
            theme.ColorScheme.OnPrimary,
            tester.RenderObject<RenderParagraph>(expandedTitle).Text.Style!.Color);

        // Scroll the expanded app bar partially out of view.
        controller.JumpTo(45);
        tester.Pump();
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(expandedAppBarHeight - 45, AppBarTestHelpers.AppBarHeight(tester));
        Assert.Equal(0.0, tester.Widget<AnimatedOpacity>(collapsedTitleOpacity).Opacity);
        Assert.Equal(expandedAppBarHeight - collapsedAppBarHeight - 45, tester.GetSize(expandedTitleClip).Height);

        // Scroll so that it is completely collapsed.
        controller.JumpTo(600);
        tester.Pump();
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(collapsedAppBarHeight, AppBarTestHelpers.AppBarHeight(tester));
        Assert.Equal(1.0, tester.Widget<AnimatedOpacity>(collapsedTitleOpacity).Opacity);
        Assert.Equal(0.0, tester.GetSize(expandedTitleClip).Height);

        // Scroll back to fully expanded.
        controller.JumpTo(0);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(expandedAppBarHeight, AppBarTestHelpers.AppBarHeight(tester));
        Assert.Equal(0.0, tester.Widget<AnimatedOpacity>(collapsedTitleOpacity).Opacity);
        Assert.Equal(expandedAppBarHeight - collapsedAppBarHeight, tester.GetSize(expandedTitleClip).Height);
    }

    [Fact(DisplayName = "Material2 - SliverAppBar.large defaults")]
    public void Material2SliverAppBarLargeDefaults()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(useMaterial3: false);
        double collapsedAppBarHeight = 64;
        double expandedAppBarHeight = 152;

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new CustomScrollView(
                primary: true,
                slivers: [
                    SliverAppBar.Large(title: new Text("AppBar Title")),
                    new SliverToBoxAdapter(child: new Container(height: 1200, color: MaterialColors.Orange[400]))
                ]))));

        ScrollController controller = AppBarTestHelpers.PrimaryController(tester);
        // There are two widgets for the title. The first title is a larger version
        // that is shown at the bottom when the app bar is expanded. It scrolls under
        // the main row until it is completely hidden and then the first title is
        // faded in. The last is the title on the mainrow with the icons. It is
        // transparent when the app bar is expanded, and opaque when it is collapsed.
        Finder expandedTitle = Find.Text("AppBar Title").First;
        Finder expandedTitleClip = Find.Ancestor(of: expandedTitle, matching: Find.ByType<ClipRect>());
        Finder collapsedTitle = Find.Text("AppBar Title").Last;
        Finder collapsedTitleOpacity = Find.Ancestor(of: collapsedTitle, matching: Find.ByType<AnimatedOpacity>());

        // Default, fully expanded app bar.
        Assert.Equal(0.0, controller.Offset);
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(expandedAppBarHeight, AppBarTestHelpers.AppBarHeight(tester));
        Assert.Equal(0.0, tester.Widget<AnimatedOpacity>(collapsedTitleOpacity).Opacity);
        Assert.Equal(expandedAppBarHeight - collapsedAppBarHeight, tester.GetSize(expandedTitleClip).Height);

        // Test the expanded title is positioned correctly.
        Offset titleOffset = tester.GetBottomLeft(expandedTitle);
        Assert.Equal(new Offset(16.0, 124.0), titleOffset);

        // Test the expanded title default color.
        Assert.Equal(
            theme.ColorScheme.OnPrimary,
            tester.RenderObject<RenderParagraph>(expandedTitle).Text.Style!.Color);

        // Scroll the expanded app bar partially out of view.
        controller.JumpTo(45);
        tester.Pump();
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(expandedAppBarHeight - 45, AppBarTestHelpers.AppBarHeight(tester));
        Assert.Equal(0.0, tester.Widget<AnimatedOpacity>(collapsedTitleOpacity).Opacity);
        Assert.Equal(expandedAppBarHeight - collapsedAppBarHeight - 45, tester.GetSize(expandedTitleClip).Height);

        // Scroll so that it is completely collapsed.
        controller.JumpTo(600);
        tester.Pump();
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(collapsedAppBarHeight, AppBarTestHelpers.AppBarHeight(tester));
        Assert.Equal(1.0, tester.Widget<AnimatedOpacity>(collapsedTitleOpacity).Opacity);
        Assert.Equal(0.0, tester.GetSize(expandedTitleClip).Height);

        // Scroll back to fully expanded.
        controller.JumpTo(0);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByType<SliverAppBar>());
        Assert.Equal(expandedAppBarHeight, AppBarTestHelpers.AppBarHeight(tester));
        Assert.Equal(0.0, tester.Widget<AnimatedOpacity>(collapsedTitleOpacity).Opacity);
        Assert.Equal(expandedAppBarHeight - collapsedAppBarHeight, tester.GetSize(expandedTitleClip).Height);
    }

    private static Widget BuildSliverAppBarApp(
        bool floating = false,
        bool pinned = false,
        double? collapsedHeight = null,
        double? expandedHeight = null,
        bool snap = false,
        double? toolbarHeight = null)
    {
        double toolbarHeightValue = toolbarHeight ?? MaterialConstants.ToolbarHeight;
        return new MaterialApp(home: new Scaffold(body: new DefaultTabController(
            length: 3,
            child: new CustomScrollView(
                primary: true,
                slivers: [
                    new SliverAppBar(
                        title: new Text("AppBar Title"),
                        floating: floating,
                        pinned: pinned,
                        collapsedHeight: collapsedHeight,
                        expandedHeight: expandedHeight,
                        toolbarHeight: toolbarHeightValue,
                        snap: snap,
                        bottom: new TabBar(tabs: ((string[])[
                            "A",
                            "B",
                            "C"
                        ]).Select<string, Widget>(t => new Tab(text: $"TAB {t}")).ToList())),
                    new SliverToBoxAdapter(child: new Container(height: 1200.0, color: MaterialColors.Orange[400]))
                ]))));
    }
}
