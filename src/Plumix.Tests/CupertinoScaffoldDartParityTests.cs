// Dart parity source: cupertino_ui/test/scaffold_test.dart and bottom_tab_bar_test.dart (cupertino_ui 1.1.7).
// CupertinoPageScaffoldTests, CupertinoTabBarTests and CupertinoTabScaffoldTests cover the rest.

using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoScaffoldDartParityTests : CupertinoDartTestBase
{
    private static IReadOnlyList<BottomNavigationBarItem> TwoItems =>
    [
        new BottomNavigationBarItem(icon: new Icon(CupertinoIcons.Search), label: "Tab 1"),
        new BottomNavigationBarItem(icon: new Icon(CupertinoIcons.Settings), label: "Tab 2"),
    ];

    private static Widget WithMediaQuery(MediaQueryData data, Widget child) => new Directionality(
        textDirection: TextDirection.Ltr,
        child: new MediaQuery(data: data, child: child));

    private void PumpWithBoilerplate(Widget widget, MediaQueryData? data = null) =>
        Tester.PumpWidget(new Localizations(
            locale: new Locale("en", "US"),
            delegates: [DefaultWidgetsLocalizations.Delegate, DefaultCupertinoLocalizations.Delegate],
            child: WithMediaQuery(data ?? new MediaQueryData(), widget)));

    private static CupertinoNavigationBar OpaqueBar() =>
        new(middle: new Text("Opaque"), backgroundColor: new Color(0xFFF8F8F8));

    [Fact(DisplayName = "Contents are behind translucent bar")]
    public void ContentsAreBehindTranslucentBar()
    {
        Tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(
            // Default nav bar is translucent.
            navigationBar: new CupertinoNavigationBar(middle: new Text("Title")),
            child: new Center())));
        Assert.Equal(default, Tester.GetTopLeft(Find.ByType<Center>()));
    }

    [Fact(DisplayName = "Opaque bar pushes contents down")]
    public void OpaqueBarPushesContentsDown()
    {
        BuildContext? childContext = null;
        Tester.PumpWidget(WithMediaQuery(
            new MediaQueryData(ViewInsets: EdgeInsets.Only(top: 20)),
            new CupertinoPageScaffold(
                navigationBar: OpaqueBar(),
                child: new Builder(builder: context =>
                {
                    childContext = context;
                    return new Container();
                }))));
        Assert.Equal(0, MediaQuery.Of(childContext!).Padding.Top);
        // The top of the [Container] is 44 px from the top of the screen because it's pushed down by the opaque
        // navigation bar whose height is 44 px, and the 20 px [MediaQuery] top padding is fully absorbed by the bar.
        Assert.Equal(Rect.FromLTRB(0, 44, 800, 600), Tester.GetRect(Find.ByType<Container>()));
    }

    [Fact(DisplayName = "dark mode and obstruction work")]
    public void DarkModeAndObstructionWork()
    {
        CupertinoDynamicColor barColor = CupertinoDynamicColor.WithBrightness(
            color: new Color(0xFFF8F8F8),
            darkColor: new Color(0xEE333333));
        CupertinoDynamicColor backgroundColor = CupertinoDynamicColor.WithBrightness(
            color: new Color(0xFFFFFFFF),
            darkColor: new Color(0xFF000000));
        BuildContext? childContext = null;
        Widget ScaffoldWithBrightness(Brightness brightness) => WithMediaQuery(
            new MediaQueryData(PlatformBrightness: brightness, ViewInsets: EdgeInsets.Only(top: 20)),
            new CupertinoPageScaffold(
                backgroundColor: backgroundColor,
                navigationBar: new CupertinoNavigationBar(middle: new Text("Title"), backgroundColor: barColor),
                child: new Builder(builder: context =>
                {
                    childContext = context;
                    return new Container();
                })));

        Tester.PumpWidget(ScaffoldWithBrightness(Brightness.Light));
        Assert.Equal(0, MediaQuery.Of(childContext!).Padding.Top);
        PaintAssert.Paints(
            Find.ByType<CupertinoPageScaffold>(),
            PaintPattern.Paints.Rect(color: backgroundColor.Color));

        Tester.PumpWidget(ScaffoldWithBrightness(Brightness.Dark));
        Assert.True(MediaQuery.Of(childContext!).Padding.Top > 0);
        PaintAssert.Paints(
            Find.ByType<CupertinoPageScaffold>(),
            PaintPattern.Paints.Rect(color: backgroundColor.DarkColor));
    }

    [Fact(DisplayName = "Contents padding from viewInsets")]
    public void ContentsPaddingFromViewInsets()
    {
        var data = new MediaQueryData(ViewInsets: EdgeInsets.Only(bottom: 100.0));
        Tester.PumpWidget(WithMediaQuery(data, new CupertinoPageScaffold(
            navigationBar: OpaqueBar(),
            child: new Container())));
        Assert.Equal(600.0 - 44.0 - 100.0, Tester.GetSize(Find.ByType<Container>()).Height);

        BuildContext? childContext = null;
        Tester.PumpWidget(WithMediaQuery(data, new CupertinoPageScaffold(
            navigationBar: new CupertinoNavigationBar(middle: new Text("Transparent")),
            child: new Builder(builder: context =>
            {
                childContext = context;
                return new Container();
            }))));
        Assert.Equal(600.0 - 100.0, Tester.GetSize(Find.ByType<Container>()).Height);
        // The shouldn't see a media query view inset because it was consumed by the scaffold.
        Assert.Equal(0, MediaQuery.Of(childContext!).ViewInsets.Bottom);

        Tester.PumpWidget(WithMediaQuery(data, new CupertinoPageScaffold(
            navigationBar: new CupertinoNavigationBar(middle: new Text("Title")),
            resizeToAvoidBottomInset: false,
            child: new Container())));
        Assert.Equal(600.0, Tester.GetSize(Find.ByType<Container>()).Height);
    }

    [Fact(DisplayName = "Contents bottom padding are not consumed by viewInsets when resizeToAvoidBottomInset overridden")]
    public void ContentsBottomPaddingIsNotConsumedByViewInsets()
    {
        Widget Child() => new CupertinoPageScaffold(
            resizeToAvoidBottomInset: false,
            navigationBar: OpaqueBar(),
            child: new Placeholder());
        Tester.PumpWidget(WithMediaQuery(new MediaQueryData(ViewInsets: EdgeInsets.Only(bottom: 20.0)), Child()));
        Offset initialPoint = Tester.GetCenter(Find.ByType<Placeholder>());
        // Consume bottom padding - as if by the keyboard opening.
        Tester.PumpWidget(WithMediaQuery(
            new MediaQueryData(ViewPadding: EdgeInsets.Only(bottom: 20), ViewInsets: EdgeInsets.Only(bottom: 300)),
            Child()));
        Assert.Equal(initialPoint, Tester.GetCenter(Find.ByType<Placeholder>()));
    }

    [Fact(DisplayName = "Contents are between opaque bars")]
    public void ContentsAreBetweenOpaqueBars()
    {
        var page1Center = new Center();
        Tester.PumpWidget(new CupertinoApp(home: new CupertinoTabScaffold(
            tabBar: new CupertinoTabBar(backgroundColor: CupertinoColors.White, items: TwoItems),
            tabBuilder: (_, index) => index == 0
                ? new CupertinoPageScaffold(
                    navigationBar: new CupertinoNavigationBar(
                        backgroundColor: CupertinoColors.White,
                        middle: new Text("Title")),
                    child: page1Center)
                : new Stack())));
        Assert.Equal(600.0 - 44.0 - 50.0, Tester.GetSize(Find.ByWidget(page1Center)).Height);
    }

    [Fact(DisplayName = "Contents have automatic sliver padding between translucent bars")]
    public void ContentsHaveAutomaticSliverPaddingBetweenTranslucentBars()
    {
        var content = new SizedBox(height: 600.0, width: 600.0);
        Tester.PumpWidget(new CupertinoApp(home: new MediaQuery(
            data: new MediaQueryData(Padding: EdgeInsets.Symmetric(vertical: 20.0)),
            child: new CupertinoTabScaffold(
                tabBar: new CupertinoTabBar(items: TwoItems),
                tabBuilder: (_, index) => index == 0
                    ? new CupertinoPageScaffold(
                        navigationBar: new CupertinoNavigationBar(middle: new Text("Title")),
                        child: new ListView(children: [content]))
                    : new Stack()))));
        // List content automatically padded by nav bar and top media query padding.
        Close(20.0 + 44.0, Tester.GetTopLeft(Find.ByWidget(content)).Dy);

        // Overscroll to the bottom.
        Tester.Drag(Find.ByWidget(content), new Offset(0.0, -400.0));
        // Let it bounce back.
        Tester.Pump();
        Tester.Pump(Seconds(1));
        // List content automatically padded by tab bar and bottom media query padding.
        Close(600 - 20.0 - 50.0, Tester.GetRect(Find.ByWidget(content)).Bottom, 1e-3);
    }

    [Fact(DisplayName = "iOS independent tab navigation")]
    public void IosIndependentTabNavigation()
    {
        Tester.PumpWidget(new CupertinoApp(home: new CupertinoTabScaffold(
            tabBar: new CupertinoTabBar(items: TwoItems),
            // For 1-indexed readability.
            tabBuilder: (_, index) => new CupertinoTabView(builder: context => new CupertinoPageScaffold(
                navigationBar: new CupertinoNavigationBar(middle: new Text($"Page 1 of tab {index + 1}")),
                child: new Center(child: new CupertinoButton(
                    child: new Text("Next"),
                    onPressed: () => Navigator.Push(context, new CupertinoPageRoute<object?>(
                        builder: _ => new CupertinoPageScaffold(
                            navigationBar: new CupertinoNavigationBar(middle: new Text($"Page 2 of tab {index + 1}")),
                            child: new Center(child: new CupertinoButton(
                                child: new Text("Back"),
                                onPressed: () => Navigator.Pop(context)))))))))))));
        void Expect(string onstage, string offstage)
        {
            Finds.OneWidget(Find.Text(onstage));
            Finds.Nothing(Find.Text(offstage));
            Finds.OneWidget(Find.Text(offstage, skipOffstage: false));
        }

        void TapAndWait(string text, double milliseconds = 0)
        {
            TapText(text);
            Tester.Pump();
            Tester.Pump(Ms(milliseconds));
        }

        Finds.OneWidget(Find.Text("Page 1 of tab 1"));
        // Lazy building.
        Finds.Nothing(Find.Text("Page 1 of tab 2", skipOffstage: false));
        TapAndWait("Tab 2");
        Expect(onstage: "Page 1 of tab 2", offstage: "Page 1 of tab 1");
        // Navigate in tab 2.
        TapAndWait("Next", 600);
        Expect(onstage: "Page 2 of tab 2", offstage: "Page 1 of tab 1");
        TapAndWait("Tab 1");
        // Independent navigation: tab 1 is still on its first page.
        Expect(onstage: "Page 1 of tab 1", offstage: "Page 2 of tab 2");
        TapAndWait("Next", 600);
        Expect(onstage: "Page 2 of tab 1", offstage: "Page 2 of tab 2");
        TapAndWait("Tab 2");
        Expect(onstage: "Page 2 of tab 2", offstage: "Page 2 of tab 1");
        TapAndWait("Back", 600);
        Expect(onstage: "Page 1 of tab 2", offstage: "Page 2 of tab 1");
    }

    [Theory(DisplayName = "Decorated with white background by default / Overrides background color")]
    [InlineData(null)]
    [InlineData(0xFF010203u)]
    public void PageScaffoldBackground(uint? background)
    {
        Tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(
            backgroundColor: background is { } value ? new Color(value) : null,
            child: new Center())));
        DecoratedBox decoratedBox = Tester.WidgetList<DecoratedBox>(Find.ByType<DecoratedBox>()).ElementAt(1);
        BoxDecoration decoration = Assert.IsType<BoxDecoration>(decoratedBox.Decoration);
        ColorMatchers.AssertSameColorAs(new Color(background ?? 0xFFFFFFFF), decoration.Color!);
    }

    [Fact(DisplayName = "resizeToAvoidBottomInset is supported even when no navigationBar")]
    public void ResizeToAvoidBottomInsetIsSupportedWithoutNavigationBar()
    {
        Widget BuildFrame(bool showNavigationBar, bool showKeyboard) => new CupertinoApp(home: new MediaQuery(
            data: new MediaQueryData(
                ViewPadding: EdgeInsets.Only(bottom: 20),
                ViewInsets: EdgeInsets.Only(bottom: showKeyboard ? 300 : 20)),
            child: new CupertinoPageScaffold(
                navigationBar: showNavigationBar ? new CupertinoNavigationBar(middle: new Text("Title")) : null,
                child: new Builder(builder: context => new Center(child: new CupertinoTextField(
                    placeholder: MediaQuery.ViewInsetsOf(context).ToString()))))));
        Offset PumpAndLocate(bool showNavigationBar, bool showKeyboard)
        {
            Tester.PumpWidget(BuildFrame(showNavigationBar, showKeyboard));
            Tester.PumpAndSettle();
            Assert.Equal(
                EdgeInsets.Zero.ToString(),
                Tester.Widget<CupertinoTextField>(Find.ByType<CupertinoTextField>()).Placeholder);
            return Tester.GetTopLeft(Find.ByType<CupertinoTextField>());
        }

        Offset noInsetWithNavBar = PumpAndLocate(true, false);
        Offset insetWithNavBar = PumpAndLocate(true, true);
        Assert.True(insetWithNavBar.Dy < noInsetWithNavBar.Dy);
        Assert.Equal(noInsetWithNavBar, PumpAndLocate(false, false));
        Assert.Equal(insetWithNavBar, PumpAndLocate(false, true));
    }

    [Fact(DisplayName = "textScaleFactor is set to 1.0")]
    public void TextScaleFactorIsSetToOne()
    {
        Tester.PumpWidget(new CupertinoApp(home: new Builder(builder: _ => MediaQuery.WithClampedTextScaling(
            minScaleFactor: 99,
            maxScaleFactor: 99,
            child: new CupertinoPageScaffold(
                navigationBar: new CupertinoNavigationBar(
                    middle: new Text("middle"),
                    leading: new Text("leading"),
                    trailing: new Text("trailing")),
                child: new Text("content"))))));
        List<RichText> richTexts = Tester.WidgetList<RichText>(Find.Descendant(
            of: Find.ByType<CupertinoNavigationBar>(),
            matching: Find.ByType<RichText>())).ToList();
        Assert.NotEmpty(richTexts);
        Assert.All(richTexts, text => Assert.Equal(1.0, text.TextScaler.Scale(1.0)));
        Assert.Equal(
            99.0,
            Tester.Widget<RichText>(Find.Descendant(of: Find.Text("content"), matching: Find.ByType<RichText>()))
                .TextScaler.Scale(1.0));
    }

    [Fact(DisplayName = "status bar tap only scrolls the foregrounded primary controller")]
    public void StatusBarTapOnlyScrollsTheForegroundedPrimaryController()
    {
        List<ScrollController> controllers = [];
        CupertinoPageRoute<object?> NewRoute()
        {
            ScrollController controller =
                Track(new ScrollController(initialScrollOffset: 1000), value => value.Dispose());
            controllers.Add(controller);
            return new CupertinoPageRoute<object?>(builder: _ => new MediaQuery(
                data: new MediaQueryData(Padding: EdgeInsets.Only(top: 25.0)),
                child: new PrimaryScrollController(
                    controller: controller,
                    child: new CupertinoPageScaffold(child: new SingleChildScrollView(
                        primary: true,
                        child: new SizedBox(height: 2000))))));
        }

        Tester.PumpWidget(new CupertinoApp(
            initialRoute: "a",
            onGenerateInitialRoutes: _ => [NewRoute(), NewRoute()],
            onGenerateRoute: _ => throw new NotSupportedException()));
        Assert.Equal([1000.0, 1000.0], controllers.Select(controller => controller.Offset));
        WidgetsBinding.Instance.HandleStatusBarTap();
        Tester.PumpAndSettle();
        Assert.Equal([1000.0, 0.0], controllers.Select(controller => controller.Offset));
    }

    [Fact(DisplayName = "CupertinoPageScaffold and CupertinoTabBar do not crash at zero area")]
    public void DoesNotCrashAtZeroArea()
    {
        void ExpectEmpty<T>(T widget) where T : Widget
        {
            Tester.PumpWidget(new CupertinoApp(home: new Center(child: SizedBox.Shrink(child: widget))));
            Assert.Equal(default, Tester.GetSize(Find.ByType<T>()));
        }

        ExpectEmpty(new CupertinoPageScaffold(child: new Text("X")));
        ExpectEmpty(new CupertinoTabBar(items: TwoItems));
    }

    // ------------------------------------------------------------------------------------ bottom_tab_bar_test.dart

    [DebugOnlyFact(DisplayName = "CupertinoTabBar requires at least one item")]
    public void TabBarRequiresAtLeastOneItem()
    {
        AssertionError error = Assert.Throws<AssertionError>(() => new CupertinoTabBar(items: []));
        Assert.Contains("CupertinoTabBar requires at least one tab.", error.ToString());
        PumpWithBoilerplate(new CupertinoTabBar(items: [TwoItems[0]]));
        Finds.OneWidget(Find.ByType<CupertinoTabBar>());
    }

    [Fact(DisplayName = "Active and inactive colors dark mode")]
    public void ActiveAndInactiveColorsDarkMode()
    {
        CupertinoDynamicColor active = CupertinoDynamicColor.WithBrightness(
            color: new Color(0xFF000000),
            darkColor: new Color(0xFF000001));
        CupertinoDynamicColor inactive = CupertinoDynamicColor.WithBrightness(
            color: new Color(0xFF000002),
            darkColor: new Color(0xFF000003));
        void Expect(Brightness brightness, uint expectedInactive, uint expectedActive, uint expectedBorder)
        {
            PumpWithBoilerplate(
                new CupertinoTabBar(
                    items: TwoItems,
                    currentIndex: 1,
                    activeColor: active,
                    inactiveColor: inactive),
                new MediaQueryData(PlatformBrightness: brightness));
            Assert.Equal(expectedInactive, TextColor("Tab 1").Value);
            Assert.Equal(expectedActive, TextColor("Tab 2").Value);
            DecoratedBox box = Tester.Widget<DecoratedBox>(Find.Descendant(
                of: Find.ByType<BackdropFilter>(),
                matching: Find.ByType<DecoratedBox>()));
            Assert.Equal(expectedBorder, ((BoxDecoration)box.Decoration).Border!.Top.Color.Value);
        }

        Expect(Brightness.Light, 0xFF000002, 0xFF000000, 0x4D000000);
        Expect(Brightness.Dark, 0xFF000003, 0xFF000001, 0x29000000);
    }

    private Color TextColor(string text) => Tester.Widget<RichText>(Find.Descendant(
        of: Find.Text(text),
        matching: Find.ByType<RichText>())).Text.Style!.Color!;

    [Fact(DisplayName = "Tabs respects themes")]
    public void TabsRespectsThemes()
    {
        Tester.PumpWidget(new CupertinoApp(home: new CupertinoTabBar(items: TwoItems, currentIndex: 1)));
        Assert.Equal(0xFF999999u, TextColor("Tab 1").Value);
        ColorMatchers.AssertSameColorAs(CupertinoColors.ActiveBlue, TextColor("Tab 2"));

        Tester.PumpWidget(new CupertinoApp(
            theme: new CupertinoThemeData(brightness: Brightness.Dark),
            home: new CupertinoTabBar(items: TwoItems, currentIndex: 1)));
        Assert.Equal(0xFF757575u, TextColor("Tab 1").Value);
        ColorMatchers.AssertSameColorAs(CupertinoColors.ActiveBlue.DarkColor, TextColor("Tab 2"));
    }

    [Fact(DisplayName = "Use active icon")]
    public void UseActiveIcon()
    {
        PumpWithBoilerplate(new CupertinoTabBar(
            items:
            [
                new BottomNavigationBarItem(icon: new Icon(CupertinoIcons.Search), label: "Tab 1"),
                new BottomNavigationBarItem(
                    icon: new Icon(CupertinoIcons.Heart),
                    activeIcon: new Icon(CupertinoIcons.HeartFill),
                    label: "Tab 2"),
            ],
            currentIndex: 1,
            activeColor: new Color(0xFF123456),
            inactiveColor: new Color(0xFF654321)));
        Finds.OneWidget(Find.ByIcon(CupertinoIcons.HeartFill));
        Finds.Nothing(Find.ByIcon(CupertinoIcons.Heart));
        Assert.Equal(
            new Color(0xFF123456),
            IconTheme.Of(Tester.Element(Find.ByIcon(CupertinoIcons.HeartFill))).Color);
    }

    [Fact(DisplayName = "Adjusts height to account for bottom padding / Set custom height / Ensure bar height will not "
        + "change when toggle keyboard")]
    public void TabBarHeight()
    {
        void Expect(double expected, double? height, double viewPadding, double padding = 0, double inset = 0)
        {
            PumpWithBoilerplate(
                new CupertinoTabScaffold(
                    tabBar: height is { } custom
                        ? new CupertinoTabBar(height: custom, items: TwoItems)
                        : new CupertinoTabBar(items: TwoItems),
                    tabBuilder: (_, _) => new Placeholder()),
                new MediaQueryData(
                    Padding: EdgeInsets.Only(bottom: padding),
                    ViewPadding: EdgeInsets.Only(bottom: viewPadding),
                    ViewInsets: EdgeInsets.Only(bottom: inset)));
            Assert.Equal(expected, Tester.GetSize(Find.ByType<CupertinoTabBar>()).Height);
        }

        Expect(50.0, null, viewPadding: 0);
        Expect(90.0, null, viewPadding: 40.0);
        Expect(56.0, 56.0, viewPadding: 0);
        Expect(96.0, 56.0, viewPadding: 40.0);
        // The keyboard consumes the padding, not the view padding.
        Expect(90.0, 56.0, viewPadding: 34.0, padding: 34.0);
        Expect(90.0, 56.0, viewPadding: 34.0, inset: 336.0);
    }

    [Fact(DisplayName = "Opaque background does not add blur effects / Hide border hides the top border of the tabBar")]
    public void OpaqueBackgroundAndNoBorder()
    {
        PumpWithBoilerplate(new CupertinoTabBar(items: TwoItems));
        Finds.OneWidget(Find.ByType<BackdropFilter>());
        BoxDecoration Decoration() =>
            (BoxDecoration)Tester.Widget<DecoratedBox>(Find.ByType<DecoratedBox>()).Decoration;
        Assert.NotNull(Decoration().Border);

        PumpWithBoilerplate(new CupertinoTabBar(
            items: TwoItems,
            backgroundColor: new Color(0xFFFFFFFF),
            border: null));
        Finds.Nothing(Find.ByType<BackdropFilter>());
        Assert.Null(Decoration().Border);
    }

    [Fact(DisplayName = "Tap callback / Label of items should be nullable")]
    public void TapCallback()
    {
        List<int> tapped = [];
        PumpWithBoilerplate(new CupertinoTabBar(
            items: [.. TwoItems, new BottomNavigationBarItem(icon: new Icon(CupertinoIcons.Circle))],
            currentIndex: 1,
            onTap: tapped.Add));
        TapText("Tab 1");
        TapText("Tab 2");
        Tester.Tap(Find.ByIcon(CupertinoIcons.Circle));
        Assert.Equal([0, 1, 2], tapped);
    }

    [Fact(DisplayName = "tabs announce semantics / CupertinoTabBar item semanticsLabel overrides label for accessibility")]
    public void TabsAnnounceSemantics()
    {
        using var semantics = new SemanticsTester(Tester);
        PumpWithBoilerplate(new CupertinoTabBar(items:
        [
            new BottomNavigationBarItem(
                icon: new Icon(CupertinoIcons.Search),
                label: "A",
                semanticsLabel: "Custom A label"),
            new BottomNavigationBarItem(icon: new Icon(CupertinoIcons.Settings), label: "B"),
        ]));
        SemanticsMatchers.ExpectSemantics(Find.Text("A"), SemanticsMatchers.ContainsSemantics(
            label: "Custom A label",
            hint: "Tab 1 of 2",
            isSelected: true,
            hasSelectedState: true,
            textDirection: TextDirection.Ltr));
        SemanticsMatchers.ExpectSemantics(Find.Text("B"), SemanticsMatchers.ContainsSemantics(
            label: "B",
            hint: "Tab 2 of 2",
            isSelected: false,
            hasSelectedState: true,
            textDirection: TextDirection.Ltr));
    }

    [Fact(DisplayName = "Hovering over tab bar item updates cursor to clickable on Web")]
    public void HoveringOverTabBarItemKeepsTheBasicCursor()
    {
        PumpWithBoilerplate(new Center(child: new CupertinoTabBar(items: TwoItems)));
        TestGesture gesture = AddMouse();
        Assert.Same(SystemMouseCursors.Basic, ActiveCursor(gesture));
        gesture.MoveTo(Tester.GetCenter(Find.Text("Tab 1")));
        Tester.PumpAndSettle();
        Assert.Same(SystemMouseCursors.Basic, ActiveCursor(gesture));
    }
}
