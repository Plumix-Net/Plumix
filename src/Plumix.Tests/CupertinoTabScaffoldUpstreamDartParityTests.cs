using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartMatchers;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: cupertino_ui/test/tab_scaffold_test.dart (cupertino_ui 1.1.8)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoTabScaffoldUpstreamDartParityTests : UpstreamDartTestBase
{
    /*TODO main stmt: _TabScaffoldWidgetInspectorService.runTests();*/

    private void SetUp1()
    {
        SelectedTabs = [];
    }

    [Fact(DisplayName = "Tabs are lazy built and moved offstage when inactive")]
    public void TabsAreLazyBuiltAndMovedOffstageWhenInactive()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        List<int> tabsBuilt = [];

        tester.PumpWidget(new CupertinoApp(home: new CupertinoTabScaffold(
            tabBar: BuildTabBar(),
            tabBuilder: (_, index) =>
            {
                tabsBuilt.Add(index);
                return new Text($"Page {index + 1}");
            })));

        Assert.Equal(new List<int> { 0 }, tabsBuilt);
        Finds.OneWidget(Find.Text("Page 1"));
        Finds.Nothing(Find.Text("Page 2"));

        tester.Tap(Find.Text("Tab 2"));
        tester.Pump();

        // Both tabs are built but only one is onstage.
        Assert.Equal(new List<int> { 0, 0, 1 }, tabsBuilt);
        ExpectOffstage(Find.Text("Page 1", skipOffstage: false));
        Finds.OneWidget(Find.Text("Page 2"));

        tester.Tap(Find.Text("Tab 1"));
        tester.Pump();

        Assert.Equal(new List<int> { 0, 0, 1, 0, 1 }, tabsBuilt);
        Finds.OneWidget(Find.Text("Page 1"));
        ExpectOffstage(Find.Text("Page 2", skipOffstage: false));
    }

    [Fact(DisplayName = "Last tab gets focus")]
    public void LastTabGetsFocus()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // 2 nodes for 2 tabs
        List<FocusNode> focusNodes = [new FocusNode(debugLabel: "Node 1"), new FocusNode(debugLabel: "Node 2")];
        foreach (var focusNode in focusNodes)
        {
            AddTearDown(() => focusNode.Dispose());
        }

        tester.PumpWidget(new CupertinoApp(home: new CupertinoTabScaffold(
            tabBar: BuildTabBar(),
            tabBuilder: (_, index) =>
            {
                return new CupertinoTextField(focusNode: focusNodes[index], autofocus: true);
            })));

        Assert.True(focusNodes[0].HasFocus);

        tester.Tap(Find.Text("Tab 2"));
        tester.Pump();

        Assert.False(focusNodes[0].HasFocus);
        Assert.True(focusNodes[1].HasFocus);

        tester.Tap(Find.Text("Tab 1"));
        tester.Pump();

        Assert.True(focusNodes[0].HasFocus);
        Assert.False(focusNodes[1].HasFocus);
    }

    [Fact(DisplayName = "Programmatic tab switching by changing the index of an existing controller")]
    public void ProgrammaticTabSwitchingByChangingTheIndexOfAnExistingController()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var controller = new CupertinoTabController(initialIndex: 1);
        AddTearDown(() => controller.Dispose());
        List<int> tabsPainted = [];

        tester.PumpWidget(new CupertinoApp(home: new CupertinoTabScaffold(
            tabBar: BuildTabBar(),
            controller: controller,
            tabBuilder: (_, index) =>
            {
                return new CustomPaint(
                    painter: new TestCallbackPainter(onPaint: () =>
                    {
                        tabsPainted.Add(index);
                    }),
                    child: new Text($"Page {index + 1}"));
            })));

        Assert.Equal(new List<int> { 1 }, tabsPainted);

        controller.Index = 0;
        tester.Pump();

        Assert.Equal(new List<int> { 1, 0 }, tabsPainted);
        // onTap is not called when changing tabs programmatically.
        Assert.Empty(SelectedTabs);

        // Can still tap out of the programmatically selected tab.
        tester.Tap(Find.Text("Tab 2"));
        tester.Pump();

        Assert.Equal(new List<int> { 1, 0, 1 }, tabsPainted);
        Assert.Equal(new List<int> { 1 }, SelectedTabs);
    }

    [Fact(DisplayName = "Programmatic tab switching by passing in a new controller")]
    public void ProgrammaticTabSwitchingByPassingInANewController()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        List<int> tabsPainted = [];

        tester.PumpWidget(new CupertinoApp(home: new CupertinoTabScaffold(
            tabBar: BuildTabBar(),
            tabBuilder: (_, index) =>
            {
                return new CustomPaint(
                    painter: new TestCallbackPainter(onPaint: () =>
                    {
                        tabsPainted.Add(index);
                    }),
                    child: new Text($"Page {index + 1}"));
            })));

        Assert.Equal(new List<int> { 0 }, tabsPainted);

        var controller = new CupertinoTabController(initialIndex: 1);
        AddTearDown(() => controller.Dispose());
        tester.PumpWidget(new CupertinoApp(home: new CupertinoTabScaffold(
            tabBar: BuildTabBar(),
            controller: controller,
            tabBuilder: (_, index) =>
            {
                return new CustomPaint(
                    painter: new TestCallbackPainter(onPaint: () =>
                    {
                        tabsPainted.Add(index);
                    }),
                    child: new Text($"Page {index + 1}"));
            })));

        Assert.Equal(new List<int> { 0, 1 }, tabsPainted);
        // onTap is not called when changing tabs programmatically.
        Assert.Empty(SelectedTabs);

        // Can still tap out of the programmatically selected tab.
        tester.Tap(Find.Text("Tab 1"));
        tester.Pump();

        Assert.Equal(new List<int> { 0, 1, 0 }, tabsPainted);
        Assert.Equal(new List<int> { 0 }, SelectedTabs);
    }

    [Fact(DisplayName = "Tab contents are padded when there are view insets")]
    public void TabContentsArePaddedWhenThereAreViewInsets()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        BuildContext innerContext = null!;

        tester.PumpWidget(new CupertinoApp(home: new MediaQuery(
            data: new MediaQueryData(ViewInsets: EdgeInsets.Only(bottom: 200)),
            child: new CupertinoTabScaffold(
                tabBar: BuildTabBar(),
                tabBuilder: (context, _) =>
                {
                    innerContext = context;
                    return new Placeholder();
                }))));

        Assert.Equal(Rect.FromLTWH(0, 0, 800, 400), tester.GetRect(Find.ByType<Placeholder>()));
        // Don't generate more media query padding from the translucent bottom
        // tab since the tab is behind the keyboard now.
        Assert.Equal(0.0, MediaQuery.Of(innerContext).Padding.Bottom);
    }

    [Fact(DisplayName = "Tab contents are not inset when resizeToAvoidBottomInset overridden")]
    public void TabContentsAreNotInsetWhenResizeToAvoidBottomInsetOverridden()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        BuildContext innerContext = null!;

        tester.PumpWidget(new CupertinoApp(home: new MediaQuery(
            data: new MediaQueryData(ViewInsets: EdgeInsets.Only(bottom: 200)),
            child: new CupertinoTabScaffold(
                resizeToAvoidBottomInset: false,
                tabBar: BuildTabBar(),
                tabBuilder: (context, _) =>
                {
                    innerContext = context;
                    return new Placeholder();
                }))));

        Assert.Equal(Rect.FromLTWH(0, 0, 800, 600), tester.GetRect(Find.ByType<Placeholder>()));
        // Media query padding shows up in the inner content because it wasn't masked
        // by the view inset.
        Assert.Equal(50.0, MediaQuery.Of(innerContext).Padding.Bottom);
    }

    [Fact(DisplayName =
        "Tab contents bottom padding are not consumed by viewInsets when resizeToAvoidBottomInset overridden")]
    public void TabContentsBottomPaddingAreNotConsumedByViewInsetsWhenResizeToAvoidBottomInsetOverridden()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        Widget child = new Localizations(
            locale: new Locale("en", "US"),
            delegates: [DefaultWidgetsLocalizations.Delegate, DefaultCupertinoLocalizations.Delegate],
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new CupertinoTabScaffold(
                    resizeToAvoidBottomInset: false,
                    tabBar: BuildTabBar(),
                    tabBuilder: (_, _) =>
                    {
                        return new Placeholder();
                    })));

        tester.PumpWidget(new CupertinoApp(home: new MediaQuery(
            data: new MediaQueryData(ViewInsets: EdgeInsets.Only(bottom: 20.0)),
            child: child)));

        Offset initialPoint = tester.GetCenter(Find.ByType<Placeholder>());

        // Consume bottom padding - as if by the keyboard opening
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(
                ViewPadding: EdgeInsets.Only(bottom: 20),
                ViewInsets: EdgeInsets.Only(bottom: 300)),
            child: child));

        Offset finalPoint = tester.GetCenter(Find.ByType<Placeholder>());

        Assert.Equal(finalPoint, initialPoint);
    }

    [Fact(DisplayName = "Opaque tab bar consumes bottom padding while non opaque tab bar does not")]
    public void OpaqueTabBarConsumesBottomPaddingWhileNonOpaqueTabBarDoesNot()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/43581.
        EdgeInsets GetContentPaddingWithTabBarColor(Color color)
        {
            EdgeInsets contentPadding = default;

            tester.PumpWidget(new CupertinoApp(home: new MediaQuery(
                data: new MediaQueryData(Padding: EdgeInsets.Only(bottom: 50)),
                child: new CupertinoTabScaffold(
                    tabBar: new CupertinoTabBar(
                        backgroundColor: color,
                        items: Enumerable.Range(0, 2)
                            .Select<int, BottomNavigationBarItem>(TabGenerator)
                            .ToList()),
                    tabBuilder: (context, _) =>
                    {
                        contentPadding = MediaQuery.PaddingOf(context);
                        return new Placeholder();
                    }))));
            return contentPadding;
        }

        Assert.NotEqual(EdgeInsets.Zero, GetContentPaddingWithTabBarColor(new Color(0xAAFFFFFF)));
        Assert.Equal(EdgeInsets.Zero, GetContentPaddingWithTabBarColor(new Color(0xFFFFFFFF)));
    }

    [Fact(DisplayName =
        "Scaffold background paints behind bottom view inset when resizeToAvoidBottomInset is true")]
    public void ScaffoldBackgroundPaintsBehindBottomViewInset()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var scaffoldColor = new Color(0xFF123456);
        var themeScaffoldColor = new Color(0xFF2468AC);
        var pageColor = new Color(0xFF654321);

        Widget BuildApp(Color? backgroundColor = null) => new CupertinoApp(
            theme: new CupertinoThemeData(scaffoldBackgroundColor: themeScaffoldColor),
            home: new MediaQuery(
                data: new MediaQueryData(ViewInsets: EdgeInsets.Only(bottom: 200.0)),
                child: new CupertinoTabScaffold(
                    backgroundColor: backgroundColor,
                    tabBar: BuildTabBar(),
                    tabBuilder: (_, _) => new CupertinoPageScaffold(
                        backgroundColor: pageColor,
                        child: new Placeholder()))));

        void ExpectPaints(Color color) => PaintAssert.Paints(
            Find.ByType<CupertinoTabScaffold>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTWH(0.0, 0.0, 800.0, 600.0), color: color)
                .Rect(rect: Rect.FromLTWH(0.0, 0.0, 800.0, 400.0), color: pageColor));

        tester.PumpWidget(BuildApp(backgroundColor: scaffoldColor));
        Assert.Equal(
            Rect.FromLTWH(0.0, 0.0, 800.0, 400.0),
            tester.GetRect(Find.ByType<CupertinoPageScaffold>()));
        ExpectPaints(scaffoldColor);

        tester.PumpWidget(BuildApp());
        ExpectPaints(themeScaffoldColor);
    }

    [Fact(DisplayName = "Deleting tabs after selecting them should switch to the last available tab")]
    public void DeletingTabsAfterSelectingThemShouldSwitchToTheLastAvailableTab()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        List<int> tabsBuilt = [];

        tester.PumpWidget(new CupertinoApp(home: new CupertinoTabScaffold(
            tabBar: new CupertinoTabBar(
                items: Enumerable.Range(0, 4)
                    .Select<int, BottomNavigationBarItem>(TabGenerator)
                    .ToList(),
                onTap: newTab => SelectedTabs.Add(newTab)),
            tabBuilder: (_, index) =>
            {
                tabsBuilt.Add(index);
                return new Text($"Page {index + 1}");
            })));

        Assert.Equal(new List<int> { 0 }, tabsBuilt);
        // selectedTabs list is appended to on onTap callbacks. We didn't tap
        // any tabs yet.
        Assert.Equal(new List<int>(), SelectedTabs);
        tabsBuilt.Clear();

        tester.Tap(Find.Text("Tab 4"));
        tester.Pump();

        // Tabs 1 and 4 are built but only one is onstage.
        Assert.Equal(new List<int> { 0, 3 }, tabsBuilt);
        Assert.Equal(new List<int> { 3 }, SelectedTabs);
        ExpectOffstage(Find.Text("Page 1", skipOffstage: false));
        Finds.OneWidget(Find.Text("Page 4"));
        tabsBuilt.Clear();

        // Delete 2 tabs while Page 4 is still selected.
        tester.PumpWidget(new CupertinoApp(home: new CupertinoTabScaffold(
            tabBar: new CupertinoTabBar(
                items: Enumerable.Range(0, 2)
                    .Select<int, BottomNavigationBarItem>(TabGenerator)
                    .ToList(),
                onTap: newTab => SelectedTabs.Add(newTab)),
            tabBuilder: (_, index) =>
            {
                tabsBuilt.Add(index);
                // Change the builder too.
                return new Text($"Different page {index + 1}");
            })));

        Assert.Equal(new List<int> { 0, 1 }, tabsBuilt);
        // We didn't tap on any additional tabs to invoke the onTap callback. We
        // just deleted a tab.
        Assert.Equal(new List<int> { 3 }, SelectedTabs);
        // Tab 1 was previously built so it's rebuilt again, albeit offstage.
        ExpectOffstage(Find.Text("Different page 1", skipOffstage: false));
        // Since all the tabs after tab 2 are deleted, tab 2 is now the last tab and
        // the actively shown tab.
        Finds.OneWidget(Find.Text("Different page 2"));
        // No more tab 4 since it's deleted.
        Finds.Nothing(Find.Text("Different page 4", skipOffstage: false));
        // We also changed the builder so no tabs should be built with the old
        // builder.
        Finds.Nothing(Find.Text("Page 1", skipOffstage: false));
        Finds.Nothing(Find.Text("Page 2", skipOffstage: false));
        Finds.Nothing(Find.Text("Page 4", skipOffstage: false));
    }

    // Regression test for https://github.com/flutter/flutter/issues/33455
    [Fact(DisplayName = "Adding new tabs does not crash the app")]
    public void AddingNewTabsDoesNotCrashTheApp()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        List<int> tabsPainted = [];
        var controller = new CupertinoTabController();
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new CupertinoApp(home: new CupertinoTabScaffold(
            tabBar: new CupertinoTabBar(items: Enumerable.Range(0, 10)
                .Select<int, BottomNavigationBarItem>(TabGenerator)
                .ToList()),
            controller: controller,
            tabBuilder: (_, index) =>
            {
                return new CustomPaint(
                    painter: new TestCallbackPainter(onPaint: () =>
                    {
                        tabsPainted.Add(index);
                    }),
                    child: new Text($"Page {index + 1}"));
            })));

        Assert.Equal(new List<int> { 0 }, tabsPainted);

        // Increase the num of tabs to 20.
        tester.PumpWidget(new CupertinoApp(home: new CupertinoTabScaffold(
            tabBar: new CupertinoTabBar(items: Enumerable.Range(0, 20)
                .Select<int, BottomNavigationBarItem>(TabGenerator)
                .ToList()),
            controller: controller,
            tabBuilder: (_, index) =>
            {
                return new CustomPaint(
                    painter: new TestCallbackPainter(onPaint: () =>
                    {
                        tabsPainted.Add(index);
                    }),
                    child: new Text($"Page {index + 1}"));
            })));

        Assert.Equal(new List<int> { 0, 0 }, tabsPainted);

        tester.Tap(Find.Text("Tab 19"));
        tester.Pump();

        // Tapping the tabs should still work.
        Assert.Equal(new List<int> { 0, 0, 18 }, tabsPainted);
    }

    [Fact(DisplayName =
        "If a controller is initially provided then the parent stops doing so for rebuilds, a new instance of "
        + "CupertinoTabController should be created and used by the widget, while preserving the previous "
        + "controller's tab index")]
    public void IfAControllerIsInitiallyProvidedThenTheParentStopsDoingSoForRebuildsANewInstanceOfCupertin()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        List<int> tabsPainted = [];
        var oldController = new CupertinoTabController();
        AddTearDown(() => oldController.Dispose());

        tester.PumpWidget(new CupertinoApp(home: new CupertinoTabScaffold(
            tabBar: new CupertinoTabBar(items: Enumerable.Range(0, 10)
                .Select<int, BottomNavigationBarItem>(TabGenerator)
                .ToList()),
            controller: oldController,
            tabBuilder: (_, index) =>
            {
                return new CustomPaint(
                    painter: new TestCallbackPainter(onPaint: () =>
                    {
                        tabsPainted.Add(index);
                    }),
                    child: new Text($"Page {index + 1}"));
            })));

        Assert.Equal(new List<int> { 0 }, tabsPainted);

        tester.PumpWidget(new CupertinoApp(home: new CupertinoTabScaffold(
            tabBar: new CupertinoTabBar(items: Enumerable.Range(0, 10)
                .Select<int, BottomNavigationBarItem>(TabGenerator)
                .ToList()),
            tabBuilder: (_, index) =>
            {
                return new CustomPaint(
                    painter: new TestCallbackPainter(onPaint: () =>
                    {
                        tabsPainted.Add(index);
                    }),
                    child: new Text($"Page {index + 1}"));
            })));

        Assert.Equal(new List<int> { 0, 0 }, tabsPainted);

        tester.Tap(Find.Text("Tab 2"));
        tester.Pump();

        // Tapping the tabs should still work.
        Assert.Equal(new List<int> { 0, 0, 1 }, tabsPainted);

        oldController.Index = 10;
        tester.Pump();

        // Changing [index] of the oldController should not work.
        Assert.Equal(new List<int> { 0, 0, 1 }, tabsPainted);
    }

    [Fact(DisplayName =
        "Do not call dispose on a controller that we do not own but do remove from its listeners when done "
        + "listening to it")]
    public void DoNotCallDisposeOnAControllerThatWeDoNotOwnButDoRemoveFromItsListenersWhenDoneListeningToI()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var mockController = new MockCupertinoTabController(initialIndex: 0);
        AddTearDown(() => mockController.Dispose());

        tester.PumpWidget(new CupertinoApp(home: new CupertinoTabScaffold(
            tabBar: new CupertinoTabBar(items: Enumerable.Range(0, 2)
                .Select<int, BottomNavigationBarItem>(TabGenerator)
                .ToList()),
            controller: mockController,
            tabBuilder: (_, _) => new Placeholder())));

        Assert.Equal(1, mockController.NumOfListeners);
        Assert.False(mockController.IsDisposed);

        tester.PumpWidget(new CupertinoApp(home: new CupertinoTabScaffold(
            tabBar: new CupertinoTabBar(items: Enumerable.Range(0, 2)
                .Select<int, BottomNavigationBarItem>(TabGenerator)
                .ToList()),
            tabBuilder: (_, _) => new Placeholder())));

        Assert.Equal(0, mockController.NumOfListeners);
        Assert.False(mockController.IsDisposed);
    }

    [Fact(DisplayName = "The owner can dispose the old controller")]
    public void TheOwnerCanDisposeTheOldController()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var controller = new CupertinoTabController(initialIndex: 2);

        tester.PumpWidget(new CupertinoApp(home: new CupertinoTabScaffold(
            tabBar: new CupertinoTabBar(items: Enumerable.Range(0, 3)
                .Select<int, BottomNavigationBarItem>(TabGenerator)
                .ToList()),
            controller: controller,
            tabBuilder: (_, _) => new Placeholder())));
        Finds.OneWidget(Find.Text("Tab 1"));
        Finds.OneWidget(Find.Text("Tab 2"));
        Finds.OneWidget(Find.Text("Tab 3"));

        controller.Dispose();
        controller = new CupertinoTabController();
        AddTearDown(() => controller.Dispose());
        tester.PumpWidget(new CupertinoApp(home: new CupertinoTabScaffold(
            tabBar: new CupertinoTabBar(items: Enumerable.Range(0, 2)
                .Select<int, BottomNavigationBarItem>(TabGenerator)
                .ToList()),
            controller: controller,
            tabBuilder: (_, _) => new Placeholder())));

        // Should not crash here.
        Finds.OneWidget(Find.Text("Tab 1"));
        Finds.OneWidget(Find.Text("Tab 2"));
        Finds.Nothing(Find.Text("Tab 3"));
    }

    [DebugOnlyFact(DisplayName = "Assert when current tab index >= number of tabs")]
    public void AssertWhenCurrentTabIndexNumberOfTabs()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var controller = new CupertinoTabController(initialIndex: 2);
        AddTearDown(() => controller.Dispose());

        try
        {
            tester.PumpWidget(new CupertinoApp(home: new CupertinoTabScaffold(
                tabBar: new CupertinoTabBar(items: Enumerable.Range(0, 2)
                    .Select<int, BottomNavigationBarItem>(TabGenerator)
                    .ToList()),
                controller: controller,
                tabBuilder: (_, index) => new Text($"Different page {index + 1}"))));
        }
        catch (AssertionError e)
        {
            Assert.Contains("is out of bounds for the tab bar with 2 tabs", e.ToString());
        }

        tester.PumpWidget(new CupertinoApp(home: new CupertinoTabScaffold(
            tabBar: new CupertinoTabBar(items: Enumerable.Range(0, 3)
                .Select<int, BottomNavigationBarItem>(TabGenerator)
                .ToList()),
            controller: controller,
            tabBuilder: (_, index) => new Text($"Different page {index + 1}"))));

        Assert.Null(tester.TakeException());

        controller.Index = 10;
        tester.Pump();

        string message = tester.TakeException()!.ToString()!;
        Assert.Contains($"current index {controller.Index}", message);
        Assert.Contains("with 3 tabs", message);
    }

    [Fact(DisplayName = "Don't replace focus nodes for existing tabs when changing tab count")]
    public void DonTReplaceFocusNodesForExistingTabsWhenChangingTabCount()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var controller = new CupertinoTabController(initialIndex: 2);
        AddTearDown(() => controller.Dispose());

        List<FocusScopeNode> scopes = [];
        for (int i = 0; i < 5; i++)
        {
            var scope = new FocusScopeNode();
            AddTearDown(() => scope.Dispose());
            scopes.Add(scope);
        }
        tester.PumpWidget(new CupertinoApp(home: new CupertinoTabScaffold(
            tabBar: new CupertinoTabBar(items: Enumerable.Range(0, 3)
                .Select<int, BottomNavigationBarItem>(TabGenerator)
                .ToList()),
            controller: controller,
            tabBuilder: (context, index) =>
            {
                scopes[index] = FocusScope.Of(context);
                return new Container();
            })));

        for (int i = 0; i < 3; i++)
        {
            controller.Index = i;
            tester.Pump();
        }
        tester.Pump();

        List<FocusScopeNode> newScopes = [];
        tester.PumpWidget(new CupertinoApp(home: new CupertinoTabScaffold(
            tabBar: new CupertinoTabBar(items: Enumerable.Range(0, 5)
                .Select<int, BottomNavigationBarItem>(TabGenerator)
                .ToList()),
            controller: controller,
            tabBuilder: (context, _) =>
            {
                newScopes.Add(FocusScope.Of(context));
                return new Container();
            })));
        for (int i = 0; i < 5; i++)
        {
            controller.Index = i;
            tester.Pump();
        }
        tester.Pump();

        Assert.Equal(newScopes.GetRange(0, 3), scopes.GetRange(0, 3));
    }

    [DebugOnlyFact(DisplayName = "Current tab index cannot go below zero or be null")]
    public void CurrentTabIndexCannotGoBelowZeroOrBeNull()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        void ExpectAssertionError(Action callback, string errorMessage)
        {
            try
            {
                callback();
            }
            catch (AssertionError e)
            {
                Assert.Contains(errorMessage, e.ToString());
            }
        }

        ExpectAssertionError(() => new CupertinoTabController(initialIndex: -1), ">= 0");

        var controller = new CupertinoTabController();
        AddTearDown(() => controller.Dispose());

        ExpectAssertionError(() => controller.Index = -1, ">= 0");
    }

    private bool? _lastFrameworkHandlesBack;

    private static void SendPopRoute() => ServicesBinding.Instance.DefaultBinaryMessenger.HandlePlatformMessage(
        SystemChannels.Navigation.Name,
        SystemChannels.Navigation.Codec.EncodeMethodCall(new MethodCall("popRoute")),
        _ => { });

    private void SetUp2()
    {
        _lastFrameworkHandlesBack = null;
        var platformChannel = new MockMethodCallHandler(
            SystemChannels.Platform,
            methodCall =>
            {
                if (methodCall.Method == "SystemNavigator.setFrameworkHandlesBack")
                {
                    Assert.IsAssignableFrom<bool>(methodCall.Arguments);
                    _lastFrameworkHandlesBack = (bool)methodCall.Arguments!;
                }
                return null;
            });
        AddTearDown(platformChannel.Dispose);
        ServicesBinding.Instance.DefaultBinaryMessenger.HandlePlatformMessage(
            "flutter/lifecycle",
            new StringCodec().EncodeMessage("AppLifecycleState.resumed"),
            _ => { });
    }

    // skip: kIsWeb
    [Fact(DisplayName = "System back navigation inside of tabs")]
    public void SystemBackNavigationInsideOfTabs()
    {
        SetUp1();
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.Android);
        using FrameworkDartTester tester = CreateTester();
        SetUp2();
        tester.PumpWidget(new CupertinoApp(home: new MediaQuery(
            data: new MediaQueryData(ViewInsets: EdgeInsets.Only(bottom: 200)),
            child: new CupertinoTabScaffold(
                tabBar: BuildTabBar(),
                tabBuilder: (_, index) =>
                {
                    return new CupertinoTabView(builder: context =>
                    {
                        return new CupertinoPageScaffold(
                            navigationBar: new CupertinoNavigationBar(middle: new Text($"Page 1 of tab {index + 1}")),
                            child: new Center(child: new CupertinoButton(
                                child: new Text("Next page"),
                                onPressed: () =>
                                {
                                    Navigator.Of(context).Push(new CupertinoPageRoute<object?>(builder: context =>
                                    {
                                        return new CupertinoPageScaffold(
                                            navigationBar: new CupertinoNavigationBar(
                                                middle: new Text($"Page 2 of tab {index + 1}")),
                                            child: new Center(child: new CupertinoButton(
                                                child: new Text("Back"),
                                                onPressed: () =>
                                                {
                                                    Navigator.Of(context).Pop();
                                                })));
                                    }));
                                })));
                    });
                }))));

        Finds.OneWidget(Find.Text("Page 1 of tab 1"));
        Finds.Nothing(Find.Text("Page 2 of tab 1"));
        Assert.False(_lastFrameworkHandlesBack);

        tester.Tap(Find.Text("Next page"));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Page 1 of tab 1"));
        Finds.OneWidget(Find.Text("Page 2 of tab 1"));
        Assert.True(_lastFrameworkHandlesBack);

        SendPopRoute();
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Page 1 of tab 1"));
        Finds.Nothing(Find.Text("Page 2 of tab 1"));
        Assert.False(_lastFrameworkHandlesBack);

        tester.Tap(Find.Text("Next page"));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Page 1 of tab 1"));
        Finds.OneWidget(Find.Text("Page 2 of tab 1"));
        Assert.True(_lastFrameworkHandlesBack);

        tester.Tap(Find.Text("Tab 2"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Page 1 of tab 2"));
        Finds.Nothing(Find.Text("Page 2 of tab 2"));
        Assert.False(_lastFrameworkHandlesBack);

        tester.Tap(Find.Text("Tab 1"));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Page 1 of tab 1"));
        Finds.OneWidget(Find.Text("Page 2 of tab 1"));
        Assert.True(_lastFrameworkHandlesBack);

        SendPopRoute();
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Page 1 of tab 1"));
        Finds.Nothing(Find.Text("Page 2 of tab 1"));
        Assert.False(_lastFrameworkHandlesBack);

        tester.Tap(Find.Text("Tab 2"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Page 1 of tab 2"));
        Finds.Nothing(Find.Text("Page 2 of tab 2"));
        Assert.False(_lastFrameworkHandlesBack);
    }

    [Fact(DisplayName = "CupertinoTabScaffold does not crash at zero area")]
    public void CupertinoTabScaffoldDoesNotCrashAtZeroArea()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: SizedBox.Shrink(child: new CupertinoTabScaffold(
            tabBar: BuildTabBar(),
            tabBuilder: (_, index) => new Text($"{index}"))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<CupertinoTabScaffold>()));
    }

    [Fact(DisplayName = "dark mode background color")]
    public void DarkModeBackgroundColor()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var backgroundColor = CupertinoDynamicColor.WithBrightness(
            color: new Color(0xFF123456),
            darkColor: new Color(0xFF654321));
        tester.PumpWidget(new CupertinoApp(
            theme: new CupertinoThemeData(brightness: Brightness.Light),
            home: new CupertinoTabScaffold(
                backgroundColor: backgroundColor,
                tabBar: BuildTabBar(),
                tabBuilder: (_, _) =>
                {
                    return new Placeholder();
                })));

        // The DecoratedBox with the smallest depth is the DecoratedBox of the
        // CupertinoTabScaffold.
        var tabDecoration = (BoxDecoration)tester.FirstWidget<DecoratedBox>(Find.Descendant(
            of: Find.ByType<CupertinoTabScaffold>(),
            matching: Find.ByType<DecoratedBox>())).Decoration;

        Assert.Equal(backgroundColor.Color.Value, tabDecoration.Color!.Value);

        // Dark mode
        tester.PumpWidget(new CupertinoApp(
            theme: new CupertinoThemeData(brightness: Brightness.Dark),
            home: new CupertinoTabScaffold(
                backgroundColor: backgroundColor,
                tabBar: BuildTabBar(),
                tabBuilder: (_, _) =>
                {
                    return new Placeholder();
                })));

        tabDecoration = (BoxDecoration)tester.FirstWidget<DecoratedBox>(Find.Descendant(
            of: Find.ByType<CupertinoTabScaffold>(),
            matching: Find.ByType<DecoratedBox>())).Decoration;

        Assert.Equal(backgroundColor.DarkColor.Value, tabDecoration.Color!.Value);
    }

    private static List<int> SelectedTabs = null!;

    private sealed class TestCallbackPainter : CustomPainter
    {
        public TestCallbackPainter(Action onPaint)
        {
            OnPaint = onPaint;
        }

        public Action OnPaint { get; }

        public override void Paint(Canvas canvas, Size size)
        {
            OnPaint();
        }

        public override bool ShouldRepaint(CustomPainter oldDelegate) => true;
    }

    private sealed class MockCupertinoTabController : CupertinoTabController
    {
        public MockCupertinoTabController(int initialIndex) : base(initialIndex: initialIndex)
        {
        }

        public new bool IsDisposed { get; private set; }

        public int NumOfListeners { get; set; } = 0;

        public override void AddListener(Action listener)
        {
            NumOfListeners++;
            base.AddListener(listener);
        }

        public override void RemoveListener(Action listener)
        {
            NumOfListeners--;
            base.RemoveListener(listener);
        }

        public override void Dispose()
        {
            IsDisposed = true;
            base.Dispose();
        }
    }

    private static BottomNavigationBarItem TabGenerator(int index)
    {
        return new BottomNavigationBarItem(icon: new Icon(CupertinoIcons.Map), label: $"Tab {index + 1}");
    }

    private static CupertinoTabBar BuildTabBar(int selectedTab = 0)
    {
        return new CupertinoTabBar(
            items: [TabGenerator(0), TabGenerator(1)],
            currentIndex: selectedTab,
            onTap: newTab => SelectedTabs.Add(newTab));
    }
}
