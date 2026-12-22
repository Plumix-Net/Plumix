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

// Dart parity source: material_ui/test/app_bar_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class AppBarDartParityTests
{
    private const double ToolbarHeight = 56.0;

    private static Widget App(
        IPreferredSizeWidget appBar,
        ThemeData? theme = null,
        Widget? drawer = null,
        Widget? endDrawer = null,
        Widget? body = null,
        TextDirection? direction = null)
    {
        var scaffold = new Scaffold(appBar: appBar, drawer: drawer, endDrawer: endDrawer, body: body);
        return new MaterialApp(
            theme: theme,
            home: direction is { } textDirection
                ? new Directionality(textDirection: textDirection, child: scaffold)
                : scaffold);
    }

    private static IconButton Button(IconData icon, Key? key = null) =>
        new(key: key, icon: new Icon(icon), onPressed: () => { });

    [Fact]
    public void CentersTitleOnApplePlatforms()
    {
        using var tester = new FrameworkDartTester();
        Finder title = Find.Text("X");

        bool IsCentered(TargetPlatform platform, int actionCount)
        {
            tester.PumpWidget(new Container(key: new UniqueKey()));
            tester.PumpWidget(App(
                new AppBar(
                    title: new Text("X"),
                    actions: [.. Enumerable.Range(0, actionCount).Select(_ => new Icon(Icons.ThumbUp))]),
                theme: new ThemeData(platform: platform)));
            double halfWidth = tester.GetSize(title).Width / 2.0;
            return Math.Abs(tester.GetCenter(title).Dx - 400) < halfWidth;
        }

        Assert.False(IsCentered(TargetPlatform.Android, 0));
        foreach (TargetPlatform platform in (TargetPlatform[])[TargetPlatform.IOS, TargetPlatform.MacOS])
        {
            Assert.True(IsCentered(platform, 0));
            Assert.True(IsCentered(platform, 1));
            Assert.False(IsCentered(platform, 2));
        }
    }

    [Theory]
    [InlineData(TextDirection.Ltr, null, 16.0)]
    [InlineData(TextDirection.Rtl, null, 16.0)]
    [InlineData(TextDirection.Ltr, 32.0, 32.0)]
    [InlineData(TextDirection.Rtl, 32.0, 32.0)]
    public void TitleStartEdge(TextDirection direction, double? titleSpacing, double expected)
    {
        using var tester = new FrameworkDartTester();
        var key = new ValueKey<string>("X");
        tester.PumpWidget(App(
            new AppBar(centerTitle: false, titleSpacing: titleSpacing, title: new Placeholder(key: key)),
            direction: direction));
        Assert.Equal(expected, tester.GetTopLeft(Find.ByKey(key)).Dx);
        Assert.Equal(800 - expected, tester.GetTopRight(Find.ByKey(key)).Dx);
    }

    [Theory]
    [InlineData(TextDirection.Ltr)]
    [InlineData(TextDirection.Rtl)]
    public void LeadingButtonTitleEdge(TextDirection direction)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(App(
            new AppBar(centerTitle: false, title: new Text("X")),
            drawer: new Drawer(),
            direction: direction));
        Assert.Equal(
            72.0,
            direction == TextDirection.Ltr
                ? tester.GetTopLeft(Find.Text("X")).Dx
                : 800 - tester.GetTopRight(Find.Text("X")).Dx);
    }

    [Fact]
    public void StartAlignedTitleOverflow()
    {
        using var tester = new FrameworkDartTester();
        Key titleKey = new UniqueKey();
        foreach (int actionCount in (int[])[0, 2])
        {
            tester.PumpWidget(App(new AppBar(
                leading: new Container(),
                centerTitle: false,
                title: new Container(key: titleKey, constraints: BoxConstraints.Loose(new Size(1000, 1000))),
                actions: [.. Enumerable.Range(0, actionCount).Select(_ => new SizedBox(width: 100.0))])));
            Assert.Equal(72.0, tester.GetTopLeft(Find.ByKey(titleKey)).Dx);
            Assert.Equal(712.0 - (actionCount * 100.0), tester.GetSize(Find.ByKey(titleKey)).Width);
        }
    }

    // Moves the title right with a leading widget and left with actions, by just enough to make room for them.
    [Theory]
    [InlineData(TextDirection.Ltr)]
    [InlineData(TextDirection.Rtl)]
    public void CenteredTitleOverflow(TextDirection direction)
    {
        using var tester = new FrameworkDartTester();
        Key titleKey = new UniqueKey();

        void Pump(double width, bool leading) => tester.PumpWidget(App(
            new AppBar(
                leading: leading ? new Container() : null,
                centerTitle: true,
                title: new Container(key: titleKey, constraints: BoxConstraints.Loose(new Size(width, 1000))),
                actions: leading ? [] : [new SizedBox(width: 48.0), new SizedBox(width: 48.0)]),
            direction: direction));

        double Start() => direction == TextDirection.Ltr
            ? tester.GetTopLeft(Find.ByKey(titleKey)).Dx
            : 800 - tester.GetTopRight(Find.ByKey(titleKey)).Dx;

        Pump(700.0, leading: true);
        Assert.Equal(72.0, Start());
        Assert.Equal(700.0, tester.GetSize(Find.ByKey(titleKey)).Width);

        Pump(620.0, leading: false);
        Assert.Equal(800.0 - 620 - 48 - 48 - 16, Start());
        Assert.Equal(620.0, tester.GetSize(Find.ByKey(titleKey)).Width);
    }

    [Fact]
    public void NoScaffold()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new SizedBox(
            height: ToolbarHeight,
            child: new AppBar(
                leading: new Text("L"),
                title: new Text("No Scaffold"),
                actions: [new Text("A1"), new Text("A2")]))));
        foreach (string text in (string[])["L", "No Scaffold", "A1", "A2"])
        {
            Finds.OneWidget(Find.Text(text));
        }
    }

    [Fact]
    public void RendersAtZeroSize()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Center(
            child: SizedBox.Shrink(child: new Scaffold(appBar: new AppBar(title: new Text("X")))))));
        Size size = tester.GetSize(Find.Text("X"));
        Assert.True(size.Width <= 0 || size.Height <= 0);
    }

    [Fact]
    public void ActionsAreVerticallyCentered()
    {
        using var tester = new FrameworkDartTester();
        Key[] keys = [.. Enumerable.Range(0, 5).Select(_ => new UniqueKey())];
        tester.PumpWidget(App(new AppBar(
            key: keys[0],
            leading: new SizedBox(key: keys[1], height: 50.0),
            title: new SizedBox(key: keys[2], height: 40.0),
            actions: [new SizedBox(key: keys[3], height: 20.0), new SizedBox(key: keys[4], height: 30.0)])));
        Assert.All(keys, key => Assert.Equal(28.0, tester.GetCenter(Find.ByKey(key)).Dy));
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    public void DrawerIcon(bool endDrawer, bool useMaterial3)
    {
        using var tester = new FrameworkDartTester();
        ThemeData theme = ThemeData.From(ColorScheme.Light(), useMaterial3: useMaterial3);

        void Pump(IconThemeData? iconTheme) => tester.PumpWidget(App(
            new AppBar(title: new Text("Howdy!"), iconTheme: iconTheme),
            theme: theme,
            drawer: endDrawer ? null : new Drawer(),
            endDrawer: endDrawer ? new Drawer() : null));

        Pump(null);
        Assert.Equal(new Size(24, 24), tester.GetSize(Find.ByIcon(Icons.Menu)));
        Assert.Equal(
            useMaterial3 ? theme.ColorScheme.OnSurfaceVariant : theme.ColorScheme.OnPrimary,
            IconStyle(tester, Icons.Menu).Color);

        Pump(new IconThemeData(Size: 30, Color: new Color(0xFF2196F3)));
        tester.PumpAndSettle();
        Assert.Equal(new Size(30, 30), tester.GetSize(Find.ByIcon(Icons.Menu)));
        Assert.Equal(new Color(0xFF2196F3), IconStyle(tester, Icons.Menu).Color);
    }

    [Theory]
    [InlineData(true, 4.0, 48.0)]
    [InlineData(false, 0.0, 56.0)]
    public void LeadingExtendsToEdgeAndIsSquare(bool useMaterial3, double buttonInset, double buttonSize)
    {
        using var tester = new FrameworkDartTester();
        var theme = new ThemeData(platform: TargetPlatform.Android, useMaterial3: useMaterial3);
        tester.PumpWidget(App(
            new AppBar(leading: Button(Icons.Menu), title: new Text("X")),
            theme: theme,
            drawer: new Column()));
        Assert.Equal(new Offset(buttonInset, buttonInset), tester.GetTopLeft(Find.ByType<IconButton>()));
        Assert.Equal(new Size(buttonSize, buttonSize), tester.GetSize(Find.ByType<IconButton>()));

        // Other widgets are not forced to be 48x48, but fill the leading slot.
        var key = new ValueKey<string>("leading");
        foreach (Widget leading in (Widget[])[
                     new Container(key: key),
                     new SizedBox(key: key, width: 36, height: 36)])
        {
            tester.PumpWidget(App(new AppBar(leading: leading, title: new Text("X")), theme: theme));
            Assert.Equal(Offset.Zero, tester.GetTopLeft(Find.ByKey(key)));
            Assert.Equal(new Size(56, 56), tester.GetSize(Find.ByKey(key)));
        }
    }

    [Theory]
    [InlineData(true, 48.0)]
    [InlineData(false, 56.0)]
    public void ActionMinimumSize(bool useMaterial3, double shareHeight)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(App(
            new AppBar(
                title: new Text("X"),
                actions:
                [
                    new IconButton(icon: new Icon(Icons.Share), onPressed: null, tooltip: "Share", iconSize: 20.0),
                    new IconButton(icon: new Icon(Icons.Add), onPressed: null, tooltip: "Add", iconSize: 60.0),
                ]),
            theme: new ThemeData(platform: TargetPlatform.Android, useMaterial3: useMaterial3)));
        Finder add = Find.WidgetWithIcon<IconButton>(Icons.Add);
        Assert.Equal(new Offset(800.0, 0.0), tester.GetTopRight(add));
        Assert.Equal(new Size(76.0, 56.0), tester.GetSize(add));
        Assert.Equal(new Size(48.0, shareHeight), tester.GetSize(Find.WidgetWithIcon<IconButton>(Icons.Share)));
    }

    [Theory]
    [InlineData(true, 0.0)]
    [InlineData(false, 4.0)]
    public void ElevationDefaults(bool useMaterial3, double expected)
    {
        using var tester = new FrameworkDartTester();
        var theme = new ThemeData(useMaterial3: useMaterial3);
        tester.PumpWidget(App(new AppBar(title: new Text("Title")), theme: theme));
        Assert.Equal(expected, AppBarMaterial(tester).Elevation);
        tester.PumpWidget(App(new AppBar(title: new Text("Title"), elevation: 8.0), theme: theme));
        Assert.Equal(8.0, AppBarMaterial(tester).Elevation);
    }

    [DebugOnlyFact]
    public void NegativeElevationAsserts() =>
        Assert.Throws<AssertionError>(() => new AppBar(elevation: -1.0));

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ScrolledUnderElevation(bool nested)
    {
        using var tester = new FrameworkDartTester();
        ListView items = ListView.Builder(
            itemCount: 100,
            itemBuilder: (_, index) => new ListTile(title: new Text($"Item {index}")));
        tester.PumpWidget(App(
            nested
                ? new AppBar(
                    title: new Text("Title"),
                    elevation: 2,
                    scrolledUnderElevation: 10,
                    notificationPredicate: notification => notification.Depth == 1)
                : new AppBar(title: new Text("Title"), elevation: 2, scrolledUnderElevation: 10),
            body: nested
                ? ListView.Builder(
                    scrollDirection: Axis.Horizontal,
                    itemCount: 4,
                    itemBuilder: (_, _) => new SizedBox(height: 600.0, width: 800.0, child: items))
                : items));
        Assert.Equal(2.0, AppBarMaterial(tester).Elevation);
        tester.Fling(Find.Text("Item 2"), new Offset(0.0, -600.0), 2000.0);
        tester.PumpAndSettle();
        Assert.Equal(10.0, AppBarMaterial(tester).Elevation);
    }

    [Theory]
    [InlineData(false, false, 56.0)]
    [InlineData(true, false, 156.0)]
    [InlineData(false, true, 256.0)]
    [InlineData(true, true, 356.0)]
    public void Dimensions(bool primary, bool bottom, double expected)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(PaddedFrame(
            new Scaffold(
                primary: primary,
                appBar: new AppBar(
                    title: new Text("title"),
                    bottom: bottom
                        ? new PreferredSize(PreferredSizeValue.FromHeight(200.0), new Container())
                        : null)),
            EdgeInsets.Only(top: 100.0),
            TextDirection.Ltr));
        Assert.Equal(0.0, AppBarTop(tester));
        Assert.Equal(expected, AppBarHeight(tester));
        if (primary)
        {
            Assert.True(tester.GetTopLeft(Find.Text("title")).Dy > 100.0);
        }
    }

    [Fact]
    public void AppBarOutsideTheScaffoldSlot()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(PaddedFrame(
            new AppBar(primary: false, title: new Text("title")),
            EdgeInsets.Only(top: 100.0),
            TextDirection.Ltr));
        Assert.True(tester.GetTopLeft(Find.Text("title")).Dy < 100.0);

        // In a body the bottom safe area is excluded.
        tester.PumpWidget(PaddedFrame(
            new Scaffold(body: new Column(children: [new AppBar(title: new Text("title"))])),
            EdgeInsets.Symmetric(vertical: 100.0),
            TextDirection.Ltr));
        Assert.Equal(0.0, AppBarTop(tester));
        Assert.Equal(156.0, AppBarHeight(tester));
    }

    [Fact]
    public void TitleSeesTheCorrectPaddingFromMediaQuery()
    {
        using var tester = new FrameworkDartTester();
        EdgeInsets? titlePadding = null;
        tester.PumpWidget(PaddedFrame(
            new Scaffold(appBar: new AppBar(title: new Builder(context =>
            {
                titlePadding = MediaQuery.PaddingOf(context);
                return new Text("heh");
            }))),
            EdgeInsets.FromLTRB(12, 34, 56, 78),
            TextDirection.Ltr));
        Assert.Equal(EdgeInsets.Zero, titlePadding);
    }

    [Fact]
    public void ImpliedDrawerButtons()
    {
        using var tester = new FrameworkDartTester();

        void Expect(Widget app, int menus)
        {
            tester.PumpWidget(app);
            Finds.NWidgets(Find.ByIcon(Icons.Menu), menus);
        }

        Expect(App(new AppBar()), 0);
        Expect(App(new AppBar(), drawer: new Drawer()), 1);
        Expect(App(new AppBar(automaticallyImplyLeading: false), drawer: new Drawer()), 0);
        Expect(App(new AppBar(automaticallyImplyActions: false), endDrawer: new Drawer()), 0);
        Expect(App(new AppBar(), endDrawer: new Drawer()), 1);
        Assert.Null(tester.Widget<NavigationToolbar>(Find.ByType<NavigationToolbar>()).Leading);
        Expect(App(new AppBar(actions: [new Icon(Icons.Settings)]), endDrawer: new Drawer()), 0);
        Finds.OneWidget(Find.ByIcon(Icons.Settings));
    }

    [Fact]
    public void LeadingIsNotUpdatedWhenARouteIsPopped()
    {
        using var tester = new FrameworkDartTester();
        var firstKey = new ValueKey<string>("1");
        var secondKey = new ValueKey<string>("2");
        var first = new MaterialPage<object?>(
            key: firstKey,
            child: new Scaffold(key: firstKey, appBar: new AppBar(), endDrawer: new Drawer()));
        var second = new MaterialPage<object?>(
            key: secondKey,
            child: new Scaffold(key: secondKey, appBar: new AppBar(), endDrawer: new Drawer()));

        void Pump(params Plumix.Widgets.Page[] pages) => tester.PumpWidget(new MaterialApp(
            home: new Navigator(pages: pages, onDidRemovePage: _ => { })));

        // Case 1: the only page is replaced.
        Pump(first);
        Finds.Nothing(Find.ByType<BackButton>());
        Pump(second);
        Finds.Nothing(Find.ByType<BackButton>());

        // Case 2: the second page keeps its back button while it leaves (and has one despite its end drawer).
        tester.PumpWidget(new Container());
        Pump(first, second);
        Finder backButton = Find.Descendant(of: Find.ByKey(secondKey), matching: Find.ByType<BackButton>());
        Finds.OneWidget(backButton);
        Pump(first);
        tester.Pump(TimeSpan.FromMilliseconds(10));
        Finds.OneWidget(backButton);
        tester.PumpAndSettle();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FullscreenDialogImpliesACloseButton(bool fullscreenDialog)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold()));
        _ = tester.State<NavigatorState>(Find.ByType<Navigator>()).Push(new MaterialPageRoute(
            builder: _ => new Scaffold(appBar: new AppBar()),
            fullscreenDialog: fullscreenDialog));
        tester.PumpAndSettle();
        Finds.NWidgets(Find.ByType<CloseButton>(), fullscreenDialog ? 1 : 0);
        Finds.NWidgets(Find.ByType<BackButton>(), fullscreenDialog ? 0 : 1);
    }

    [Fact]
    public void OnlyLocalEntriesThatImplyDismissalIntroduceABackButton()
    {
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<ScaffoldState>("scaffold");
        tester.PumpWidget(new MaterialApp(home: new Scaffold(key: key, appBar: new AppBar())));
        Finds.Nothing(Find.ByType<BackButton>());

        ModalRoute route = ModalRoute.Of(key.CurrentContext!)!;
        route.AddLocalHistoryEntry(new LocalHistoryEntry(onRemove: () => { }, impliesAppBarDismissal: false));
        tester.Pump();
        Finds.Nothing(Find.ByType<BackButton>());

        route.AddLocalHistoryEntry(new LocalHistoryEntry(onRemove: () => { }));
        tester.Pump();
        Finds.OneWidget(Find.ByType<BackButton>());
    }

    [Theory]
    [InlineData(true, 20.0, 20.0)]
    [InlineData(false, 24.0, 28.0)]
    public void InkSplashDrawsOnTheCorrectCanvas(bool useMaterial3, double x, double y)
    {
        using var tester = new FrameworkDartTester();
        Key key = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: useMaterial3, splashFactory: InkSplash.SplashFactory),
            home: new Center(child: new AppBar(
                title: new Text("Abc"),
                actions:
                [
                    new IconButton(
                        key: key,
                        icon: new Icon(Icons.AddCircle),
                        tooltip: "First button",
                        onPressed: () => { }),
                ],
                flexibleSpace: new DecoratedBox(decoration: new BoxDecoration(Color: new Color(0xFF2196F3)))))));
        RenderObject painter = tester.RenderObject<RenderObject>(Find.Descendant(
            of: Find.Descendant(of: Find.ByType<AppBar>(), matching: Find.ByType<Stack>()),
            matching: Find.ByType<Material.Material>()).Last);
        tester.Tap(Find.ByKey(key));
        PaintAssert.Paints(painter, PaintPattern.Paints.Circle(x: x, y: y));
        tester.PumpAndSettle();
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    [InlineData(false, true)]
    public void HandlesLooseChildren(bool flexibleSpace, bool bottom)
    {
        using var tester = new FrameworkDartTester();
        var key = new ValueKey<string>("leading");
        tester.PumpWidget(new MaterialApp(home: new Center(child: new AppBar(
            leading: new Placeholder(key: key),
            title: new Text("Abc"),
            actions: [new Placeholder(fallbackWidth: 10.0), new Placeholder(fallbackWidth: 10.0)],
            flexibleSpace: flexibleSpace
                ? new DecoratedBox(decoration: new BoxDecoration(Color: new Color(0xFF2196F3)))
                : null,
            bottom: bottom
                ? new PreferredSize(
                    new PreferredSizeValue(0.0, ToolbarHeight),
                    new Container(height: 50.0, padding: EdgeInsets.All(4.0), child: new Placeholder()))
                : null))));
        Assert.Equal(Rect.FromLTWH(0, 0, 56, 56), tester.GetRect(Find.ByKey(key)));
    }

    [Fact]
    public void LeadingAndTrailingWithTopPadding()
    {
        using var tester = new FrameworkDartTester();
        Key leadingKey = new UniqueKey();
        Key titleKey = new UniqueKey();
        Key trailingKey = new UniqueKey();
        tester.PumpWidget(PaddedFrame(
            new Scaffold(
                primary: false,
                appBar: new AppBar(
                    leading: new Placeholder(key: leadingKey),
                    title: new Placeholder(key: titleKey, fallbackHeight: ToolbarHeight),
                    actions: [new Placeholder(key: trailingKey, fallbackWidth: 10)])),
            EdgeInsets.Only(top: 100.0),
            TextDirection.Rtl));
        Assert.Equal(Offset.Zero, tester.GetTopLeft(Find.ByType<AppBar>()));
        Assert.Equal(new Offset(744.0, 100.0), tester.GetTopLeft(Find.ByKey(leadingKey)));
        Assert.Equal(new Offset(0.0, 100.0), tester.GetTopLeft(Find.ByKey(trailingKey)));

        // The toolbar is laid out bottom-aligned in the 56 high bar, so the title is centered in what is left.
        Assert.Equal(new Offset(10 + 16.0, 72.0), tester.GetTopLeft(Find.ByKey(titleKey)));
    }

    private static TestSemantics RouteSemantics(params TestSemantics[] children) => TestSemantics.Root(
    [
        new TestSemantics(children:
        [
            new TestSemantics(children:
            [
                new TestSemantics(
                    flags: SemanticsFlags.ScopesRoute,
                    children: [new TestSemantics(children: children)]),
            ]),
        ]),
    ]);

    private static void ExpectSemantics(Widget appBar, params TestSemantics[] children)
    {
        using var tester = new FrameworkDartTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new MaterialApp(home: appBar));
        semantics.ExpectHasSemantics(
            RouteSemantics(children),
            ignoreRect: true,
            ignoreTransform: true,
            ignoreId: true);
        semantics.Dispose();
    }

    private static TestSemantics Title(TextDirection? direction = null) => new(
        flags: SemanticsFlags.IsHeader | SemanticsFlags.NamesRoute,
        label: "Title",
        textDirection: direction);

    [Fact]
    public void SemanticsInLtr() => ExpectSemantics(
        new Center(child: new AppBar(
            leading: new Text("Leading"),
            title: new Text("Title"),
            actions: [new Text("Action 1"), new Text("Action 2"), new Text("Action 3")],
            bottom: new PreferredSize(new PreferredSizeValue(0.0, ToolbarHeight), new Text("Bottom")))),
        new TestSemantics(label: "Leading", textDirection: TextDirection.Ltr),
        Title(TextDirection.Ltr),
        new TestSemantics(label: "Action 1", textDirection: TextDirection.Ltr),
        new TestSemantics(label: "Action 2", textDirection: TextDirection.Ltr),
        new TestSemantics(label: "Action 3", textDirection: TextDirection.Ltr),
        new TestSemantics(label: "Bottom", textDirection: TextDirection.Ltr));

    [Fact]
    public void ExcludesHeaderSemantics() => ExpectSemantics(
        new Center(child: new AppBar(
            leading: new Text("Leading"),
            title: new ExcludeSemantics(child: new Text("Title")),
            excludeHeaderSemantics: true,
            actions: [new Text("Action 1")])),
        new TestSemantics(label: "Leading"),
        new TestSemantics(label: "Action 1"));

    private static Widget SortedAppBar(bool useDefaultSemanticsOrder) => new Center(child: new AppBar(
        leading: new Semantics(sortKey: new OrdinalSortKey(0), child: new Text("Leading")),
        title: new Semantics(sortKey: new OrdinalSortKey(2), child: new Text("Title")),
        flexibleSpace: new Semantics(sortKey: new OrdinalSortKey(1), child: new Text("Flexible Space")),
        useDefaultSemanticsOrder: useDefaultSemanticsOrder));

    [Fact]
    public void DefaultSemanticsOrder() => ExpectSemantics(
        SortedAppBar(useDefaultSemanticsOrder: true),
        new TestSemantics(children: [new TestSemantics(label: "Leading"), Title()]),
        new TestSemantics(children: [new TestSemantics(label: "Flexible Space")]));

    [Fact]
    public void CustomSortKeysForTheFlexibleSpace() => ExpectSemantics(
        SortedAppBar(useDefaultSemanticsOrder: false),
        new TestSemantics(label: "Leading"),
        new TestSemantics(label: "Flexible Space"),
        Title());

    [Theory]
    [InlineData(TargetPlatform.IOS, TargetPlatform.Android, false)]
    [InlineData(TargetPlatform.MacOS, TargetPlatform.Android, false)]
    [InlineData(TargetPlatform.Android, TargetPlatform.IOS, true)]
    [InlineData(TargetPlatform.Fuchsia, TargetPlatform.IOS, true)]
    [InlineData(TargetPlatform.Linux, TargetPlatform.IOS, true)]
    [InlineData(TargetPlatform.Windows, TargetPlatform.IOS, true)]
    public void TitleNamesRouteRegardlessOfThemePlatform(TargetPlatform platform, TargetPlatform theme, bool names)
    {
        using var scope = new PlatformScope(platform);
        using var tester = new FrameworkDartTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(platform: theme),
            home: new AppBar(title: new Text("Title"))));
        semantics.ExpectHasSemantics(
            RouteSemantics(new TestSemantics(
                flags: names ? SemanticsFlags.IsHeader | SemanticsFlags.NamesRoute : SemanticsFlags.IsHeader,
                label: "Title")),
            ignoreRect: true,
            ignoreTransform: true,
            ignoreId: true);
        semantics.Dispose();
    }

    [Fact]
    public void SystemOverlayStyleStylesTheSystemBars()
    {
        using var tester = new FrameworkDartTester();
        SystemUiOverlayStyle style = SystemUiOverlayStyle.Light.CopyWith(
            statusBarColor: new Color(0xFFFF0000),
            systemNavigationBarColor: new Color(0xFF00FF00));
        tester.PumpWidget(App(new AppBar(title: new Text("test"), systemOverlayStyle: style)));
        Assert.Same(style, tester.Widget<AnnotatedRegion<SystemUiOverlayStyle>>(Find.Descendant(
            of: Find.ByType<AppBar>(),
            matching: Find.ByType<AnnotatedRegion<SystemUiOverlayStyle>>())).Value);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Shape(bool withShape)
    {
        using var tester = new FrameworkDartTester();
        ShapeBorder? shape = withShape
            ? new RoundedRectangleBorder(borderRadius: BorderRadius.Circular(15.0))
            : null;
        tester.PumpWidget(new MaterialApp(home: new AppBar(title: new Text("No Scaffold"), shape: shape)));
        Assert.Same(shape, AppBarMaterial(tester).Shape);
    }

    [Theory]
    [InlineData(1.0, 18.0)]
    [InlineData(1.34, 24.0)]
    [InlineData(2.0, 24.0)]
    public void TitleHasAnUpperLimitOnTextScaling(double scale, double expected)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(textTheme: Typography.EnglishLike2014),
            home: MediaQuery.WithClampedTextScaling(
                minScaleFactor: scale,
                maxScaleFactor: scale,
                child: new Scaffold(appBar: new AppBar(
                    centerTitle: false,
                    title: new Text("Jumbo", style: new TextStyle(FontSize: 18)))))));
        Assert.Equal(expected, tester.GetRect(Find.Text("Jumbo")).Height, 0.5);
    }

    [Theory]
    [InlineData(1.0, TextDirection.Ltr, false, 16, 18, 116, 38)]
    [InlineData(3.0, TextDirection.Ltr, false, 16, -2, 316, 58)]
    [InlineData(3.5, TextDirection.Ltr, false, 16, -7, 366, 63)]
    [InlineData(4.0, TextDirection.Ltr, false, 16, -12, 416, 68)]
    [InlineData(4.0, TextDirection.Rtl, false, 384, -12, 784, 68)]
    [InlineData(4.0, TextDirection.Rtl, true, 200, -12, 600, 68)]
    public void JumboTitles(
        double scale,
        TextDirection direction,
        bool centerTitle,
        double left,
        double top,
        double right,
        double bottom)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(App(
            new AppBar(
                centerTitle: centerTitle,
                title: MediaQuery.WithClampedTextScaling(
                    minScaleFactor: scale,
                    maxScaleFactor: scale,
                    child: new Text("Jumbo"))),
            theme: new ThemeData(textTheme: Typography.EnglishLike2014),
            direction: direction));
        Assert.Equal(Rect.FromLTRB(left, top, right, bottom), tester.GetRect(Find.Text("Jumbo")));
        Assert.Equal(
            tester.GetCenter(Find.ByType<NavigationToolbar>()).Dy,
            tester.GetCenter(Find.Text("Jumbo")).Dy);
    }

    [Fact]
    public void ToolbarHeightLeadingWidthAndTitleSpacing()
    {
        using var tester = new FrameworkDartTester();
        var key = new ValueKey<string>("leading");
        tester.PumpWidget(App(new AppBar(
            leading: new Placeholder(key: key),
            leadingWidth: 100,
            toolbarHeight: 48,
            title: new Text("Title"))));
        Assert.Equal(48.0, AppBarHeight(tester));
        Assert.Equal(Rect.FromLTRB(0, 0, 100, 48), tester.GetRect(Find.ByKey(key)));
        Assert.Equal(16.0, tester.Widget<NavigationToolbar>(Find.ByType<NavigationToolbar>()).MiddleSpacing);
    }

    [Fact]
    public void ForegroundAndBackgroundColor()
    {
        using var tester = new FrameworkDartTester();
        var foreground = new Color(0xff00ff00);
        var background = new Color(0xff00ffff);
        tester.PumpWidget(App(new AppBar(
            foregroundColor: foreground,
            backgroundColor: background,
            leading: new Icon(Icons.AddCircle),
            title: new Text("title"),
            actions: [new Icon(Icons.AcUnit), new Text("action")])));
        Assert.Equal(background, GetAppBarBackgroundColor(tester));
        Assert.Equal(foreground, TitleStyle(tester, Find.Text("title")).Color);
        Assert.Equal(foreground, IconStyle(tester, Icons.AddCircle).Color);
        Assert.Equal(foreground, IconStyle(tester, Icons.AcUnit).Color);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void DefaultColors(bool useMaterial3)
    {
        using var tester = new FrameworkDartTester();
        var blue = new Color(0xFF0000FF);
        var red = new Color(0xFFFF0000);
        var yellow = new Color(0xFFFFFF00);
        tester.PumpWidget(App(
            new AppBar(leading: new Icon(Icons.AddCircle), title: new Text("title"), actions: [new Icon(Icons.AcUnit)]),
            theme: ThemeData.From(
                ColorScheme.Light(onPrimary: blue, onSurface: red, onSurfaceVariant: yellow),
                useMaterial3: useMaterial3)));
        Assert.Equal(useMaterial3 ? red : blue, TitleStyle(tester, Find.Text("title")).Color);
        Assert.Equal(useMaterial3 ? red : blue, IconStyle(tester, Icons.AddCircle).Color);
        Assert.Equal(useMaterial3 ? yellow : blue, IconStyle(tester, Icons.AcUnit).Color);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void IconsAreColoredByIconThemes(bool withIconTheme, bool withActionsIconTheme)
    {
        using var tester = new FrameworkDartTester();
        ThemeData theme = ThemeData.From(ColorScheme.Light());
        var iconColor = new Color(0xff00ff00);
        var actionsColor = new Color(0xff0000ff);
        tester.PumpWidget(App(
            new AppBar(
                iconTheme: withIconTheme ? new IconThemeData(Color: iconColor) : null,
                actionsIconTheme: withActionsIconTheme ? new IconThemeData(Color: actionsColor) : null,
                leading: new Icon(Icons.AddCircle),
                title: new Text("title"),
                actions: [new Icon(Icons.AcUnit), Button(Icons.Add)]),
            theme: theme));
        Color expectedAction = withActionsIconTheme ? actionsColor : iconColor;
        Assert.Equal(withIconTheme ? iconColor : theme.ColorScheme.OnSurface, IconStyle(tester, Icons.AddCircle).Color);
        Assert.Equal(expectedAction, IconStyle(tester, Icons.AcUnit).Color);
        Assert.Equal(expectedAction, IconStyle(tester, Icons.Add).Color);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void IconThemesOverrideTheIconButtonTheme(bool actionsOnly, bool backButton)
    {
        using var tester = new FrameworkDartTester();
        var red = new Color(0xFFFF0000);
        var yellow = new Color(0xFFFFFF00);
        var iconTheme = new IconThemeData(Color: yellow, Size: 30.0);
        IconData action = backButton ? Icons.ArrowBack : Icons.Add;
        tester.PumpWidget(App(
            new AppBar(
                iconTheme: actionsOnly ? null : iconTheme,
                actionsIconTheme: actionsOnly ? iconTheme : null,
                title: new Text("title"),
                leading: Button(Icons.Menu),
                actions: [backButton ? new BackButton(onPressed: () => { }) : Button(Icons.Add)]),
            theme: new ThemeData(iconButtonTheme: new IconButtonThemeData(
                IconButton.StyleFrom(foregroundColor: red, iconSize: 32.0)))));
        Assert.Equal(actionsOnly ? red : yellow, IconStyle(tester, Icons.Menu).Color);
        Assert.Equal(actionsOnly ? 32.0 : 30.0, IconStyle(tester, Icons.Menu).FontSize);
        Assert.Equal(yellow, IconStyle(tester, action).Color);
        Assert.Equal(30.0, IconStyle(tester, action).FontSize);
    }

    [Fact]
    public void ForegroundColorOverridesTheIconButtonTheme()
    {
        using var tester = new FrameworkDartTester();
        var purple = new Color(0xFF9C27B0);
        tester.PumpWidget(App(
            new AppBar(
                foregroundColor: purple,
                title: new Text("title"),
                leading: Button(Icons.Menu),
                actions: [Button(Icons.Add)]),
            theme: new ThemeData(iconButtonTheme: new IconButtonThemeData(
                IconButton.StyleFrom(foregroundColor: new Color(0xFFFF0000))))));
        Assert.Equal(purple, IconStyle(tester, Icons.Menu).Color);
        Assert.Equal(purple, IconStyle(tester, Icons.Add).Color);
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    public void ColorsAreAppliedInBothBrightnesses(bool dark, bool byIconTheme)
    {
        using var tester = new FrameworkDartTester();
        Color color = dark ? new Color(0xFFFFFFFF) : new Color(0xDD000000);
        ColorScheme scheme = dark ? ColorScheme.Dark() : ColorScheme.Light();
        tester.PumpWidget(App(
            new AppBar(
                iconTheme: byIconTheme ? new IconThemeData(Color: color) : null,
                foregroundColor: byIconTheme ? null : color,
                leading: Button(Icons.Menu),
                actions: [Button(Icons.Add)]),
            theme: new ThemeData(colorScheme: scheme with { OnSurfaceVariant = new Color(0xFFFF0000) })));
        Assert.Equal(color, IconStyle(tester, Icons.Menu).Color);
        Assert.Equal(color, IconStyle(tester, Icons.Add).Color);
    }

    private static Widget ScrolledUnderApp(
        double contentHeight,
        bool reverse = false,
        bool flexibleSpace = false,
        bool animateColor = false,
        double? scrolledUnderElevation = null) => App(
        new AppBar(
            elevation: 0,
            scrolledUnderElevation: scrolledUnderElevation,
            backgroundColor: ScrolledUnderBackground(),
            title: new Text("AppBar"),
            flexibleSpace: flexibleSpace ? new FlexibleSpaceBar(title: new Text("FlexibleSpace")) : null,
            animateColor: animateColor),
        body: new ListView(
            reverse: reverse,
            children: [new Container(height: contentHeight, color: MaterialColors.Teal)]));

    private static void DragBy(FrameworkDartTester tester, Offset start, Offset delta)
    {
        TestGesture gesture = tester.StartGesture(start, PointerDeviceKind.Touch);
        gesture.MoveBy(delta);
        gesture.Up();
    }

    [Theory]
    [InlineData(false, false, 1200.0, false, true, false)]
    [InlineData(false, true, 1200.0, false, true, false)]
    [InlineData(true, false, 1200.0, true, true, true)]
    [InlineData(true, true, 1200.0, true, true, true)]
    [InlineData(true, false, 200.0, false, false, false)]
    [InlineData(true, true, 200.0, false, false, false)]
    public void ScrolledUnderBackgroundColor(
        bool reverse,
        bool flexibleSpace,
        double contentHeight,
        bool initially,
        bool afterScroll,
        bool afterScrollBack)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(ScrolledUnderApp(contentHeight, reverse, flexibleSpace));
        tester.Pump();

        void Expect(bool scrolled)
        {
            Assert.Equal(scrolled ? ScrolledColor : DefaultColor, GetAppBarBackgroundColor(tester));
            Assert.Equal(ToolbarHeight, tester.GetSize(FindAppBarMaterial()).Height);
        }

        Expect(initially);
        double delta = reverse ? ToolbarHeight : -ToolbarHeight;
        DragBy(tester, new Offset(50.0, 400.0), new Offset(0.0, delta));
        tester.PumpAndSettle();
        Expect(afterScroll);
        DragBy(tester, new Offset(50.0, 300.0), new Offset(0.0, -delta));
        tester.PumpAndSettle();
        Expect(afterScrollBack);
    }

    [Fact]
    public void BackgroundColorAnimation()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(ScrolledUnderApp(1200.0, scrolledUnderElevation: 0, animateColor: true));
        Assert.Equal(DefaultColor, GetAppBarAnimatedBackgroundColor(tester));

        DragBy(tester, new Offset(50.0, 400.0), new Offset(0.0, -ToolbarHeight));
        tester.Pump();
        Assert.Equal(DefaultColor, GetAppBarAnimatedBackgroundColor(tester));
        tester.PumpAndSettle();
        Assert.Equal(ScrolledColor, GetAppBarAnimatedBackgroundColor(tester));

        DragBy(tester, new Offset(50.0, 300.0), new Offset(0.0, ToolbarHeight));
        tester.Pump();
        Assert.Equal(ScrolledColor, GetAppBarAnimatedBackgroundColor(tester));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        ColorMatchers.AssertSameColorAs(new Color(0xFF00C33C), GetAppBarAnimatedBackgroundColor(tester));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        ColorMatchers.AssertSameColorAs(new Color(0xFF0039C6), GetAppBarAnimatedBackgroundColor(tester));
        tester.PumpAndSettle();
        Assert.Equal(DefaultColor, GetAppBarAnimatedBackgroundColor(tester));
    }

    [Fact]
    public void ScrollNotificationSafelyCallsSetState()
    {
        var controller = new ScrollController(initialScrollOffset: 400);
        using (var tester = new FrameworkDartTester())
        {
            tester.PumpWidget(App(
                new AppBar(title: new Text("AppBar")),
                body: new Scrollbar(
                    thumbVisibility: true,
                    controller: controller,
                    child: new ListView(
                        controller: controller,
                        children: [new Container(height: 1200.0, color: MaterialColors.Teal)]))));
            Assert.Null(tester.TakeException());
        }

        controller.Dispose();
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData(null, 96.0)]
    [InlineData(64.0, null)]
    [InlineData(64.0, 96.0)]
    public void PreferredHeightFor(double? toolbarHeight, double? themeToolbarHeight)
    {
        using var tester = new FrameworkDartTester();
        double? preferredHeight = null;
        var appBar = new AppBar(toolbarHeight: toolbarHeight);
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(appBarTheme: new AppBarThemeData(ToolbarHeight: themeToolbarHeight)),
            home: new Builder(context =>
            {
                preferredHeight = AppBar.PreferredHeightFor(context, appBar.PreferredSize);
                return new Scaffold(appBar: appBar, body: new Placeholder());
            })));
        double expected = toolbarHeight ?? themeToolbarHeight ?? ToolbarHeight;
        Assert.Equal(expected, AppBarHeight(tester));
        Assert.Equal(expected, preferredHeight);
        Assert.Equal(toolbarHeight ?? ToolbarHeight, appBar.PreferredSize.Height);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void WideTitleWithActionsKeepsItsPosition(bool centerTitle)
    {
        using var tester = new FrameworkDartTester();
        Key titleKey = new UniqueKey();
        tester.PumpWidget(App(new AppBar(
            centerTitle: centerTitle,
            title: new Container(key: titleKey, constraints: BoxConstraints.Loose(new Size(1000, 1000))),
            actions: [new SizedBox(width: 48.0)])));
        Assert.Equal(16.0, tester.GetTopLeft(Find.ByKey(titleKey)).Dx);
    }

    [Fact]
    public void LeadingCanTakeUpArbitrarySpace()
    {
        using var tester = new FrameworkDartTester();
        Key leadingKey = new UniqueKey();
        tester.PumpWidget(App(new AppBar(
            leading: new Container(key: leadingKey, width: 400.0),
            leadingWidth: 400.0,
            title: new Text("Title"))));
        Assert.Equal(416.0, tester.GetTopLeft(Find.Text("Title")).Dx);
        Assert.Equal(400.0, tester.GetSize(Find.ByKey(leadingKey)).Width);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ForceMaterialTransparency(bool force)
    {
        using var tester = new FrameworkDartTester();
        bool pressed = false;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            extendBodyBehindAppBar: true,
            appBar: new AppBar(
                forceMaterialTransparency: force,
                elevation: 3,
                backgroundColor: new Color(0xFFFF0000),
                title: new Text("AppBar")),
            body: new Align(
                alignment: Alignment.TopCenter,
                child: new TextButton(onPressed: () => pressed = true, child: new Text("press me"))))));
        Assert.Equal(force ? MaterialType.Transparency : MaterialType.Canvas, AppBarMaterial(tester).Type);
        tester.Tap(Find.ByType<TextButton>());
        tester.Pump();
        Assert.Equal(force, pressed);
        tester.PumpAndSettle();
    }

    public static TheoryData<string> LeadingButtons => ["icon", "back", "close", "drawer"];

    [Theory]
    [MemberData(nameof(LeadingButtons))]
    public void LeadingSizeWithCustomButtons(string kind)
    {
        using var tester = new FrameworkDartTester();
        var key = new ValueKey<string>("leading");
        Widget leading = kind switch
        {
            "icon" => Button(Icons.Menu, key),
            "back" => new BackButton(key: key, onPressed: () => { }),
            "close" => new CloseButton(key: key, onPressed: () => { }),
            _ => new DrawerButton(key: key, onPressed: () => { }),
        };
        tester.PumpWidget(App(new AppBar(leading: leading, centerTitle: false, title: new Text("Title"))));
        Finder button = Find.ByKey(key);
        Assert.Equal(new Size(48.0, 48.0), tester.GetSize(button));

        TestGesture gesture = tester.CreateGesture(PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(button));
        tester.PumpAndSettle();
        PaintAssert.Paints(button, PaintPattern.Paints.Rect(
            rect: Rect.FromLTRB(0.0, 0.0, 40.0, 40.0),
            color: new ThemeData().ColorScheme.OnSurface.WithOpacity(0.08)));
        Assert.Equal(56.0 + 16.0, tester.GetTopLeft(Find.Text("Title")).Dx);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void BackButtonWithTapTooltipTrigger(bool useMaterial3)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                useMaterial3: useMaterial3,
                tooltipTheme: new TooltipThemeData(TriggerMode: TooltipTriggerMode.Tap)),
            home: new Scaffold(body: new Center(child: new Builder(context => new ElevatedButton(
                onPressed: () => Navigator.Push(context, new MaterialPageRoute(
                    builder: _ => new Scaffold(appBar: new AppBar(title: new Text("Second Screen"))))),
                child: new Text("Go to second screen")))))));
        Finds.Nothing(Find.Text("Second Screen"));
        tester.Tap(Find.Text("Go to second screen"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Second Screen"));
        tester.Tap(Find.ByType<BackButton>());
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Second Screen"));
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(8.0)]
    public void ActionsPadding(double padding)
    {
        using var tester = new FrameworkDartTester();
        Key actionKey = new UniqueKey();
        tester.PumpWidget(App(new AppBar(
            actions: [SizedBox.Square(key: actionKey, dimension: 40.0)],
            actionsPadding: padding > 0.0 ? EdgeInsets.Only(right: padding) : null)));
        Assert.Equal(800.0 - padding, tester.GetTopRight(Find.ByKey(actionKey)).Dx);
    }

    // C#-only: the dry baseline of Dart's private _RenderAppBarTitleBox follows its centered, overflowing child.
    [Fact]
    public void TitleBoxDryBaselineMatchesTheActualBaseline()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(App(new AppBar(toolbarHeight: 10, title: new Text("Title"))));
        RenderAppBarTitleBox box = tester.AllRenderObjects.OfType<RenderAppBarTitleBox>().Single();
        BoxConstraints constraints = box.Constraints;
        RenderBox child = box.Child!;
        double childBaseline = child.GetDryBaseline(
            constraints with { MaxHeight = double.PositiveInfinity },
            TextBaseline.Alphabetic)!.Value;
        Assert.Equal(
            childBaseline + ((BoxParentData)child.parentData!).offset.Dy,
            box.GetDryBaseline(constraints, TextBaseline.Alphabetic));
    }
}
