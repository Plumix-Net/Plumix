using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: cupertino_ui/test/sheet_test.dart

namespace Plumix.Tests;

/// <summary>
/// The sheet route itself: geometry, nested navigation, route settings, padding and the top gap. The gestures are in
/// <see cref="CupertinoSheetDartParityTests"/>.
/// </summary>
[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoSheetRouteDartParityTests
{
    private readonly LabeledGlobalKey<State> _homeKey = new("home");

    private static readonly Finder DragHandle = Find.ByWidgetPredicate(widget =>
        widget is DecoratedBox { Decoration: ShapeDecoration decoration }
        && ReferenceEquals(decoration.Color, CupertinoColors.TertiaryLabel));

    private Widget HomePage(
        Action<BuildContext> push,
        IObstructingPreferredSizeWidget? navigationBar = null,
        MainAxisAlignment mainAxisAlignment = MainAxisAlignment.Start) =>
        new CupertinoPageScaffold(
            key: _homeKey,
            navigationBar: navigationBar,
            child: new Center(child: new Column(mainAxisAlignment: mainAxisAlignment, children:
            [
                new Text("Page 1"),
                new CupertinoButton(
                    onPressed: () => push(_homeKey.CurrentContext!),
                    child: new Text("Push Page 2")),
            ])));

    private Widget App(Action<BuildContext> push) => new CupertinoApp(home: HomePage(push));

    private static void PushSheet(
        BuildContext context,
        WidgetBuilder builder,
        bool showDragHandle = false,
        double? topGap = null) => _ = Navigator.Of(context).Push(new CupertinoSheetRoute<object?>(
        builder: builder,
        showDragHandle: showDragHandle,
        topGap: topGap));

    private static void TapAndSettle(FrameworkDartTester tester, string text)
    {
        tester.Tap(Find.Text(text));
        tester.PumpAndSettle();
    }

    private static Offset PageTopLeft(FrameworkDartTester tester, string text) => tester.GetTopLeft(
        Find.Ancestor(of: Find.Text(text), matching: Find.ByType<CupertinoPageScaffold>()));

    private static CupertinoPageScaffold Page(params Widget[] children) => new(child: new Column(children: children));

    [Fact]
    public void SheetRouteDoesNotCoverTheWholeScreen_AndThePreviousRouteMovesDown()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(App(context => PushSheet(context, _ => Page(new Text("Page 2")))));
        Assert.Equal(0.0, PageTopLeft(tester, "Page 1").Dy);
        Finds.Nothing(Find.Text("Page 2"));

        TapAndSettle(tester, "Push Page 2");

        // Previous page is still visible behind the new sheet.
        Offset pageOne = PageTopLeft(tester, "Page 1");
        Assert.True(pageOne.Dy > 0.0);
        Assert.True(pageOne.Dx > 0.0);
        Assert.True(PageTopLeft(tester, "Page 2").Dy > pageOne.Dy);
        Finds.Nothing(DragHandle);
    }

    [Fact]
    public void ShowDragHandle_AddsAHandleAndThePaddingToRenderBelowIt()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(App(context => PushSheet(
            context,
            _ => new CupertinoPageScaffold(child: new SafeArea(child: new Text("Page 2"))),
            showDragHandle: true)));
        TapAndSettle(tester, "Push Page 2");

        Finds.OneWidget(DragHandle);
        Assert.True(tester.GetTopLeft(Find.Text("Page 2")).Dy > tester.GetTopLeft(DragHandle).Dy);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0.1)]
    public void ASheetThatCoversAnotherSheetMovesItUp_UnlessItHasACustomTopGap(double? topGap)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(App(context => PushSheet(context, _ => Page(
            new Text("Page 2"),
            new CupertinoButton(
                onPressed: () => PushSheet(context, _ => Page(new Text("Page 3")), topGap: topGap),
                child: new Text("Push Page 3"))))));

        TapAndSettle(tester, "Push Page 2");
        double before = PageTopLeft(tester, "Page 2").Dy;
        Assert.True(before > 0.0);

        TapAndSettle(tester, "Push Page 3");
        double after = PageTopLeft(tester, "Page 2").Dy;
        if (topGap is { } gap)
        {
            Assert.Equal(before, after);
            Assert.Equal(600.0 * gap, PageTopLeft(tester, "Page 3").Dy, precision: 9);
        }
        else
        {
            Finds.OneWidget(Find.Text("Page 3"));
            Assert.True(after < before);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void NestedNavigationIsOffByDefault(bool useNestedNavigation)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(App(context => CupertinoSheets.ShowCupertinoSheet<object?>(
            context,
            useNestedNavigation: useNestedNavigation,
            pageBuilder: sheetContext => Page(
                new Text("Page 2"),
                new CupertinoButton(
                    onPressed: () => Navigator.Of(sheetContext).Push(
                        new CupertinoPageRoute<object?>(_ => Page(new Text("Page 3")))),
                    child: new Text("Push Page 3"))))));

        TapAndSettle(tester, "Push Page 2");
        double pageTwo = PageTopLeft(tester, "Page 2").Dy;
        Assert.True(pageTwo > 0.0);

        TapAndSettle(tester, "Push Page 3");
        Finds.Nothing(Find.Text("Page 2"));
        // The new route covers the screen, or stays inside the sheet with nested navigation.
        Assert.Equal(useNestedNavigation ? pageTwo : 0.0, PageTopLeft(tester, "Page 3").Dy);
    }

    [Fact]
    public void UseNestedNavigation_HandlesProgrammaticPops()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(App(context => CupertinoSheets.ShowCupertinoSheet<object?>(
            context,
            useNestedNavigation: true,
            pageBuilder: sheetContext => Page(
                new Text("Page 2"),
                new CupertinoButton(
                    onPressed: () => Navigator.Of(sheetContext).MaybePop(),
                    child: new Text("Go Back"))))));

        TapAndSettle(tester, "Push Page 2");
        Finds.OneWidget(Find.Text("Page 2"));
        Assert.True(PageTopLeft(tester, "Page 1").Dy > 0.0);

        TapAndSettle(tester, "Go Back");
        Assert.Equal(0.0, PageTopLeft(tester, "Page 1").Dy);
        Finds.Nothing(Find.Text("Page 2"));
    }

    [Fact]
    public void UseNestedNavigation_HandlesSystemPopGestures()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(App(context => CupertinoSheets.ShowCupertinoSheet<object?>(
            context,
            useNestedNavigation: true,
            pageBuilder: sheetContext => Page(
                new Text("Page 2"),
                new CupertinoButton(
                    onPressed: () => Navigator.Of(sheetContext).Push(
                        new CupertinoPageRoute<object?>(_ => Page(new Text("Page 3")))),
                    child: new Text("Push Page 3"))))));

        TapAndSettle(tester, "Push Page 2");
        TapAndSettle(tester, "Push Page 3");
        Finds.OneWidget(Find.Text("Page 3"));

        // Go back to the first page within the sheet.
        PageTransitionTestHelpers.SystemPop();
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Page 2"));
        Finds.Nothing(Find.Text("Page 3"));
        Assert.True(PageTopLeft(tester, "Page 1").Dy > 0.0);

        // The first page would correctly transition back and sit at the top of the screen.
        PageTransitionTestHelpers.SystemPop();
        tester.PumpAndSettle();
        Assert.Equal(0.0, PageTopLeft(tester, "Page 1").Dy);
        Finds.Nothing(Find.Text("Page 2"));
    }

    [Fact]
    public void SheetHasRouteSettings()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new CupertinoApp(
            initialRoute: "/",
            onGenerateRoute: settings => settings.Name == "/"
                ? new PageRouteBuilder(
                    pageBuilder: (_, _, _) => new CupertinoPageScaffold(
                        navigationBar: new CupertinoNavigationBar(middle: new Text("Page 1")),
                        child: new Container()))
                : new CupertinoSheetRoute<object?>(builder: _ => new CupertinoPageScaffold(
                    navigationBar: new CupertinoNavigationBar(middle: new Text($"Page: {settings.Name}")),
                    child: new Container()))));
        Finds.OneWidget(Find.Text("Page 1"));

        _ = tester.State<NavigatorState>(Find.ByType<Navigator>()).PushNamed("/next");
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Page: /next"));
    }

    [Fact]
    public void SheetWithRouteSettings()
    {
        using var tester = new FrameworkDartTester();
        var observer = new TopRouteObserver();
        tester.PumpWidget(new CupertinoApp(
            navigatorObservers: [observer],
            home: HomePage(context => CupertinoSheets.ShowCupertinoSheet<object?>(
                context,
                settings: new RouteSettings(Name: "simpleroute"),
                pageBuilder: _ => Page(new Text("Hello"))))));
        Assert.Equal("/", observer.CurrentName);

        TapAndSettle(tester, "Push Page 2");
        Finds.OneWidget(Find.Text("Hello"));
        Assert.Equal("simpleroute", observer.CurrentName);

        Navigator.Of(_homeKey.CurrentContext!).Pop();
        tester.PumpAndSettle();
        Assert.Equal("/", observer.CurrentName);
    }

    [Fact]
    public void ContentDoesNotGoBelowTheBottomOfTheScreen()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(App(context => PushSheet(
            context,
            _ => new CupertinoPageScaffold(child: new Container()))));
        TapAndSettle(tester, "Push Page 2");

        Assert.Equal(600.0 - (600.0 * 0.08), tester.GetSize(Find.ByType<Container>()).Height, precision: 9);
    }

    [Fact]
    public void NestedNavbarsRemoveMediaQueryTopPadding()
    {
        using var tester = new FrameworkDartTester();
        var appBarKey = new ValueKey<string>("app bar");
        var sheetBarKey = new ValueKey<string>("sheet bar");
        tester.PumpWidget(new CupertinoApp(home: new MediaQuery(
            data: new MediaQueryData(Padding: EdgeInsets.FromLTRB(0.0, 20.0, 0.0, 0.0)),
            child: HomePage(
                context => PushSheet(context, _ => new CupertinoPageScaffold(
                    navigationBar: new CupertinoNavigationBar(key: sheetBarKey, middle: new Text("Navbar")),
                    child: new Container())),
                navigationBar: new CupertinoNavigationBar(
                    key: appBarKey,
                    middle: new Text("Navbar"),
                    backgroundColor: new Color(0xFFF8F8F8))))));
        double homeBarHeight = tester.GetSize(Find.ByKey(appBarKey)).Height;

        TapAndSettle(tester, "Push Page 2");
        Assert.True(tester.GetSize(Find.ByKey(sheetBarKey)).Height < homeBarHeight);
    }

    [Fact]
    public void PreviousRouteCornerRadiusGoesAwayWhenTheSheetIsPopped()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(App(context => PushSheet(context, sheetContext => new CupertinoPageScaffold(
            child: new GestureDetector(
                onTap: () => Navigator.Of(sheetContext).Pop(),
                child: new Icon(CupertinoIcons.Back))))));
        TapAndSettle(tester, "Push Page 2");
        Assert.True(PageTopLeft(tester, "Page 1").Dy > 0.0);
        Finds.Widgets(Find.ByType<ClipRSuperellipse>());

        // Pop Sheet Route
        tester.Tap(Find.ByType<Icon>());
        tester.PumpAndSettle();
        Finds.Nothing(Find.ByType<ClipRSuperellipse>());
        Finds.Nothing(Find.ByType<ClipRRect>());
    }

    [Fact]
    public void SheetTransitionDoesNotInterfereAfterPopping()
    {
        using var tester = new FrameworkDartTester(fakeGestureTimers: true);
        tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(
            key: _homeKey,
            child: new CupertinoListTile(
                onTap: () =>
                {
                    _ = CupertinoSheets.ShowCupertinoSheet<object?>(
                        _homeKey.CurrentContext!,
                        pageBuilder: _ => new CupertinoPageScaffold(child: new Center(child: new Text("Page 2"))));
                    return Task.CompletedTask;
                },
                title: new Text("ListItem 0"),
                trailing: new Builder(context => new CupertinoContextMenu(
                    actions:
                    [
                        new CupertinoContextMenuAction(
                            child: new Text("Item 0"),
                            onPressed: () => Navigator.Of(context).Pop()),
                    ],
                    child: new Text("Button")))))));

        TapAndSettle(tester, "ListItem 0");
        Finds.OneWidget(Find.Text("Page 2"));

        TestGesture gestureOne = tester.StartGesture(new Offset(100.0, 200.0), PointerDeviceKind.Touch);
        gestureOne.MoveBy(new Offset(0.0, 350.0));
        tester.Pump();
        gestureOne.Up();
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Page 2"));
        Finds.OneWidget(Find.Text("ListItem 0"));

        Offset contextMenuButton = tester.GetCenter(Find.Text("Button"));
        Finds.Nothing(Find.Text("Item 0"));
        TestGesture gestureTwo = tester.StartGesture(contextMenuButton, PointerDeviceKind.Touch);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Item 0"));
        Assert.Null(tester.TakeException());

        TapAndSettle(tester, "Item 0");
        gestureTwo.Up();
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Item 0"));
        Assert.Null(tester.TakeException());
    }

    [Fact]
    public void SheetCausesSystemUiOverlayStyleChanges()
    {
        using var tester = new FrameworkDartTester();
        void ExpectStyle(Brightness statusBar, Brightness icons)
        {
            Assert.Equal(statusBar, SystemChrome.LatestStyle!.StatusBarBrightness);
            Assert.Equal(icons, SystemChrome.LatestStyle!.StatusBarIconBrightness);
        }

        tester.PumpWidget(new CupertinoApp(home: HomePage(
            context => PushSheet(context, _ => Page(new Text("Page 2"))),
            navigationBar: new CupertinoNavigationBar(middle: new Text("SystemUiOverlayStyle")),
            mainAxisAlignment: MainAxisAlignment.Center)));
        ExpectStyle(Brightness.Light, Brightness.Dark);

        TapAndSettle(tester, "Push Page 2");
        ExpectStyle(Brightness.Dark, Brightness.Light);

        // Returning to the previous page reverts the system UI.
        Navigator.Of(_homeKey.CurrentContext!).Pop();
        tester.PumpAndSettle();
        ExpectStyle(Brightness.Light, Brightness.Dark);
    }

    [Fact]
    public void ContentInTheSafeAreaIsWithinItsBounds()
    {
        const double bottomPadding = 50.0;
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Builder(context => new MediaQuery(
            data: MediaQuery.Of(context).CopyWith(
                padding: EdgeInsets.FromLTRB(0.0, 20.0, 0.0, bottomPadding),
                viewPadding: EdgeInsets.FromLTRB(0.0, 20.0, 0.0, bottomPadding)),
            child: App(homeContext => CupertinoSheets.ShowCupertinoSheet<object?>(
                homeContext,
                pageBuilder: _ => new CupertinoPageScaffold(child: new SafeArea(child: new Column(
                    mainAxisAlignment: MainAxisAlignment.SpaceBetween,
                    children:
                    [
                        new SizedBox(width: double.PositiveInfinity, height: 80.0, child: new Text("Top container")),
                        new SizedBox(width: double.PositiveInfinity, height: 80.0, child: new Text("Bottom container")),
                    ]))))))));
        TapAndSettle(tester, "Push Page 2");

        double pageBottom = tester.GetRect(
            Find.Ancestor(of: Find.Text("Top container"), matching: Find.ByType<CupertinoPageScaffold>())).Bottom;
        double contentBottom = tester.GetBottomLeft(
            Find.Ancestor(of: Find.Text("Bottom container"), matching: Find.ByType<SizedBox>()).First).Dy;
        Assert.Equal(bottomPadding, pageBottom - contentBottom, precision: 9);
    }

    private sealed class TopRouteObserver : NavigatorObserver
    {
        public string? CurrentName { get; private set; }

        public override void DidPush(Route route, Route? previousRoute) => CurrentName = route.Settings.Name;

        public override void DidPop(Route route, Route? previousRoute) => CurrentName = previousRoute!.Settings.Name;
    }
}
