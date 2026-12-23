// Dart parity source: cupertino_ui/lib/src/nav_bar.dart; ports
// cupertino-ui-src/test/nav_bar_transition_test.dart.

using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoNavigationBarTransitionDartParityTests : IDisposable
{
    private static readonly string BackGlyph = char.ConvertFromUtf32(CupertinoIcons.Back.CodePoint);

    private readonly FrameworkDartTester _tester;

    public CupertinoNavigationBarTransitionDartParityTests()
    {
        FocusManager.Instance.ResetForTests();
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.Android;
        _tester = new FrameworkDartTester();
    }

    public void Dispose()
    {
        _tester.Dispose();
        PlatformDefaults.DebugTargetPlatformOverride = null;
        FocusManager.Instance.ResetForTests();
    }

    private static TimeSpan Ms(double milliseconds) => TimeSpan.FromMilliseconds(milliseconds);

    private static CupertinoPageScaffold ScaffoldForNavBar(Widget? navBar) => navBar switch
    {
        null => new CupertinoPageScaffold(navigationBar: new CupertinoNavigationBar(), child: new Placeholder()),
        CupertinoNavigationBar bar => new CupertinoPageScaffold(navigationBar: bar, child: new Placeholder()),
        CupertinoSliverNavigationBar => new CupertinoPageScaffold(child: new CustomScrollView(slivers:
        [
            navBar,
            // Add filler so it's scrollable.
            new SliverToBoxAdapter(child: new Placeholder(fallbackHeight: 1000.0)),
        ])),
        _ => throw new ArgumentException($"Unexpected nav bar type {navBar.GetType()}"),
    };

    private static PreferredSize PlaceholderBottom() => new(
        preferredSize: Size.FromHeight(30.0),
        child: new Placeholder());

    private void Push(string? title, Widget? navBar = null, bool fullscreenDialog = false)
    {
        _ = _tester.State<NavigatorState>(Find.ByType<Navigator>()).Push(new CupertinoPageRoute<object?>(
            title: title,
            fullscreenDialog: fullscreenDialog,
            builder: _ => ScaffoldForNavBar(navBar)));
    }

    private void Pop() => _tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();

    private void StartTransitionBetween(
        Widget? from = null,
        Widget? to = null,
        string? fromTitle = null,
        string? toTitle = null,
        TextDirection textDirection = TextDirection.Ltr,
        CupertinoThemeData? theme = null,
        TextScaler? textScaler = null)
    {
        _tester.PumpWidget(new CupertinoApp(
            theme: theme,
            builder: (context, navigator) => new MediaQuery(
                MediaQuery.Of(context).CopyWith(textScaler: textScaler ?? TextScaler.NoScaling),
                new Directionality(textDirection, navigator!)),
            home: new Placeholder()));
        Push(fromTitle, from);
        _tester.Pump();
        _tester.Pump(Ms(600));
        Push(toTitle, to);
        _tester.Pump();
    }

    private void SetWindowToPortrait()
    {
        _tester.View.PhysicalSize = new Size(
            800.0 * _tester.View.DevicePixelRatio,
            1000.0 * _tester.View.DevicePixelRatio);
    }

    private static Finder Flying(Finder finder)
    {
        Finds.OneWidget(Find.ByType<NavigationBarTransition>());
        return Find.Descendant(of: Find.ByType<NavigationBarTransition>(), matching: finder);
    }

    private static void ExpectNothingFlying() => Finds.Nothing(Find.ByType<NavigationBarTransition>());

    private IReadOnlyList<Widget> FlyingComponents() =>
        _tester.Widget<Stack>(Flying(Find.ByType<Stack>())).Children;

    private double OpacityOf(Finder finder) => _tester.FirstRenderObject<RenderAnimatedOpacity>(
        Find.Ancestor(of: finder, matching: Find.ByType<FadeTransition>())).Opacity.Value;

    private void CheckOpacity(Finder finder, double opacity) => ExpectNear(opacity, OpacityOf(finder), 0.001);

    private static void ExpectNear(double expected, double actual, double epsilon = 0.01) =>
        Assert.True(Math.Abs(expected - actual) <= epsilon, $"Expected {expected}, got {actual}");

    private static void ExpectOffset(double dx, double dy, Offset actual)
    {
        ExpectNear(dx, actual.Dx);
        ExpectNear(dy, actual.Dy);
    }

    private void CheckBackgroundBoxOffset(int boxIndex, double dx)
    {
        Widget transitionBackgroundBox = FlyingComponents()[boxIndex];
        ExpectOffset(dx, 44.0, _tester.GetBottomRight(Find.Descendant(
            of: Find.ByWidget(transitionBackgroundBox),
            matching: Find.ByType<SizedBox>())));
    }

    private void CheckTextStyle(Finder finder, uint color, int weight, string family, double letterSpacing)
    {
        TextStyle style = _tester.RenderObject<RenderParagraph>(finder).Text.Style!;
        ColorMatchers.AssertSameColorAs(new Color(color), style.Color);
        Assert.Equal(new FontWeight(weight), style.FontWeight);
        Assert.Equal(family, style.FontFamily);
        Assert.Equal(letterSpacing, style.LetterSpacing!.Value, 1e-10);
    }

    // Flutter: 'Bottom middle moves between middle and back label' (and its RTL variant)
    [Theory]
    [InlineData(TextDirection.Ltr, 342.547737105096302912)]
    [InlineData(TextDirection.Rtl, 357.912261979376353338)]
    public void BottomMiddleMovesBetweenMiddleAndBackLabel(TextDirection direction, double left)
    {
        StartTransitionBetween(fromTitle: "Page 1", textDirection: direction);

        // Be mid-transition.
        _tester.Pump(Ms(50));

        // There's 2 of them. One from the top route's back label and one from the bottom route's middle.
        Finds.NWidgets(Flying(Find.Text("Page 1")), 2);
        ExpectOffset(left, 13.5, _tester.GetTopLeft(Flying(Find.Text("Page 1")).First));
        ExpectOffset(left, 13.5, _tester.GetTopLeft(Flying(Find.Text("Page 1")).Last));
    }

    // Flutter: 'Bottom middle never changes size during the animation'
    [Fact]
    public void BottomMiddleNeverChangesSizeDuringTheAnimation()
    {
        _tester.Binding.SetSurfaceSize(new Size(1080.0 / 2.75, 600.0));
        StartTransitionBetween(fromTitle: "Page 1");
        Size size = _tester.GetSize(Find.Text("Page 1"));
        for (int i = 0; i < 150; i += 1)
        {
            _tester.Pump(Ms(1));
            Finds.NWidgets(Flying(Find.Text("Page 1")), 2);
            Assert.Equal(size, _tester.GetSize(Flying(Find.Text("Page 1")).First));
            Assert.Equal(size, _tester.GetSize(Flying(Find.Text("Page 1")).Last));
        }
    }

    // Flutter: 'Bottom middle and top back label transitions their font', 'Font transitions respect themes'
    [Theory]
    [InlineData(Brightness.Light, 0xff000306u, 0xff005ec5u)]
    [InlineData(Brightness.Dark, 0xfff8fbffu, 0xff409fffu)]
    public void BottomMiddleAndTopBackLabelTransitionTheirFont(Brightness brightness, uint start, uint end)
    {
        StartTransitionBetween(fromTitle: "Page 1", theme: new CupertinoThemeData(brightness: brightness));
        _tester.Pump(Ms(50));

        // The transition's stack is ordered. The bottom middle is inserted first.
        Finder bottomMiddle = Flying(Find.Text("Page 1")).First;
        Finder topBackLabel = Flying(Find.Text("Page 1")).Last;
        CheckTextStyle(bottomMiddle, start, 595, "CupertinoSystemText", -0.41);
        CheckOpacity(bottomMiddle, 0.9404401779174805);
        CheckTextStyle(topBackLabel, start, 595, "CupertinoSystemText", -0.41);
        CheckOpacity(topBackLabel, 0.0);

        // Move animation further a bit.
        _tester.Pump(Ms(200));
        CheckTextStyle(bottomMiddle, end, 445, "CupertinoSystemText", -0.41);
        CheckOpacity(bottomMiddle, 0.0);
        CheckTextStyle(topBackLabel, end, 445, "CupertinoSystemText", -0.41);
        CheckOpacity(topBackLabel, 0.5292819738388062);
    }

    // Flutter: 'Fullscreen dialogs do not create heroes'
    [Fact]
    public void FullscreenDialogsDoNotCreateHeroes()
    {
        _tester.PumpWidget(new CupertinoApp(home: new Placeholder()));
        Push("Page 1");
        _tester.Pump();
        _tester.Pump(Ms(500));
        Push("Page 2", fullscreenDialog: true);
        _tester.Pump();
        _tester.Pump(Ms(100));

        // Only the first (non-fullscreen-dialog) page has a Hero.
        Finds.OneWidget(Find.ByType<Hero>());
        ExpectNothingFlying();
    }

    // Flutter: 'Turning off transition works'
    [Fact]
    public void TurningOffTransitionWorks()
    {
        StartTransitionBetween(
            from: new CupertinoNavigationBar(transitionBetweenRoutes: false, middle: new Text("Page 1")),
            toTitle: "Page 2");
        _tester.Pump(Ms(50));

        // Only the second page that doesn't have the transitionBetweenRoutes override off has a Hero.
        Finds.OneWidget(Find.ByType<Hero>());
        Finds.OneWidget(Find.Descendant(of: Find.ByType<Hero>(), matching: Find.Text("Page 2")));
        ExpectNothingFlying();
    }

    // Flutter: 'Navigation bars in a CupertinoSheetRoute have no hero transitions'
    [Fact]
    public void NavigationBarsInASheetRouteHaveNoHeroTransitions()
    {
        _tester.PumpWidget(new CupertinoApp(home: new Placeholder()));
        void PushSheet(Widget navBar) =>
            _ = _tester.State<NavigatorState>(Find.ByType<Navigator>()).Push(
                new CupertinoSheetRoute<object?>(builder: _ => ScaffoldForNavBar(navBar)));
        PushSheet(new CupertinoNavigationBar(middle: new Text("Page 1")));
        _tester.Pump();
        _tester.Pump(Ms(600));
        PushSheet(new CupertinoSliverNavigationBar(largeTitle: new Text("Page 2")));
        _tester.Pump();
        _tester.Pump(Ms(50));
        Finds.Nothing(Find.ByType<Hero>());
        ExpectNothingFlying();
    }

    // Flutter: 'Popping mid-transition is symmetrical' (and its RTL variant)
    [Theory]
    [InlineData(TextDirection.Ltr, 342.547737105096302912)]
    [InlineData(TextDirection.Rtl, 357.912261979376353338)]
    public void PoppingMidTransitionIsSymmetrical(TextDirection direction, double left)
    {
        StartTransitionBetween(fromTitle: "Page 1", textDirection: direction);
        void CheckColorAndPositionAt50Ms()
        {
            foreach (Finder text in new[] { Flying(Find.Text("Page 1")).First, Flying(Find.Text("Page 1")).Last })
            {
                ColorMatchers.AssertSameColorAs(
                    new Color(0xff000306),
                    _tester.RenderObject<RenderParagraph>(text).Text.Style!.Color);
                ExpectOffset(left, 13.5, _tester.GetTopLeft(text));
            }
        }

        // Be mid-transition.
        _tester.Pump(Ms(50));
        CheckColorAndPositionAt50Ms();

        // Advance more, then pop and reverse the same amount of time.
        _tester.Pump(Ms(100));
        Pop();
        _tester.Pump();
        _tester.Pump(Ms(100));
        CheckColorAndPositionAt50Ms();
    }

    // Flutter: 'There should be no global keys in the hero flight'
    [Fact]
    public void ThereAreNoGlobalKeysInTheHeroFlight()
    {
        StartTransitionBetween(fromTitle: "Page 1");
        _tester.Pump(Ms(50));
        Finds.Nothing(Flying(Find.ByWidgetPredicate(widget => widget.Key is GlobalKey)));
    }

    // Flutter: 'DartPerformanceMode is latency mid-animation'
    [DebugOnlyFact]
    public void PerformanceModeIsLatencyMidAnimation()
    {
        Assert.Null(SchedulerBinding.Instance.DebugGetRequestedPerformanceMode());
        StartTransitionBetween(fromTitle: "Page 1");
        _tester.Pump(Ms(50));
        Assert.Equal(DartPerformanceMode.Latency, SchedulerBinding.Instance.DebugGetRequestedPerformanceMode());
        _tester.Pump(Ms(500));
        Assert.Null(SchedulerBinding.Instance.DebugGetRequestedPerformanceMode());
    }

    // Flutter: 'Multiple nav bars tags do not conflict if in different navigators'
    [Fact]
    public void NavBarTagsDoNotConflictInDifferentNavigators()
    {
        _tester.PumpWidget(new CupertinoApp(home: new CupertinoTabScaffold(
            tabBar: new CupertinoTabBar(items:
            [
                new BottomNavigationBarItem(icon: new Icon(CupertinoIcons.Search), label: "Tab 1"),
                new BottomNavigationBarItem(icon: new Icon(CupertinoIcons.Settings), label: "Tab 2"),
            ]),
            tabBuilder: (_, tab) => new CupertinoTabView(builder: context => new CupertinoPageScaffold(
                navigationBar: new CupertinoNavigationBar(middle: new Text($"Tab {tab + 1} Page 1")),
                child: new Center(child: new CupertinoButton(
                    child: new Text("Next"),
                    onPressed: () => Navigator.Push(context, new CupertinoPageRoute<object?>(
                        title: $"Tab {tab + 1} Page 2",
                        builder: _ => new CupertinoPageScaffold(
                            navigationBar: new CupertinoNavigationBar(),
                            child: new Placeholder()))))))))));

        _tester.Tap(Find.Text("Tab 2"));
        _tester.Pump();
        Finds.OneWidget(Find.Text("Tab 1 Page 1", skipOffstage: false));
        Finds.OneWidget(Find.Text("Tab 2 Page 1"));

        // At this point, there are 2 nav bars seeded with the same _defaultHeroTag.
        // But they're inside different navigators.
        _tester.Tap(Find.Text("Next"));
        _tester.Pump();
        _tester.Pump(Ms(200));

        // One is inside the flight shuttle and another is invisible in the incoming route.
        Finds.NWidgets(Find.Text("Tab 2 Page 2"), 2);
        _tester.Pump(Ms(500));
        Finds.OneWidget(Find.Text("Tab 2 Page 2"));
        // Offstaged by tab 2's navigator.
        Finds.OneWidget(Find.Text("Tab 2 Page 1", skipOffstage: false));
        // Offstaged by the CupertinoTabScaffold.
        Finds.OneWidget(Find.Text("Tab 1 Page 1", skipOffstage: false));
        // Never navigated to tab 1 page 2.
        Finds.Nothing(Find.Text("Tab 1 Page 2", skipOffstage: false));
    }

    // Flutter: 'Bottom nav bar transition background box', 'Top nav bar transition background box'
    [Theory]
    [InlineData(true, 0, 0.0)]
    [InlineData(false, 2, 800.0)]
    public void NavBarTransitionBackgroundBox(bool implyLeading, int boxIndex, double shift)
    {
        StartTransitionBetween(
            from: new CupertinoNavigationBar(automaticallyImplyLeading: implyLeading),
            to: new CupertinoNavigationBar(),
            fromTitle: "Page 1",
            toTitle: "Page 2");
        foreach (double right in new[] { 609.14, 362.91, 192.14, 95.30, 46.12 })
        {
            _tester.Pump(Ms(50));
            CheckBackgroundBoxOffset(boxIndex, shift + right);
        }
    }

    // Flutter: 'Extended large title removes bottom nav bar transition background box',
    // 'Opaque extended large title background keeps bottom nav bar transition background box'
    [Theory]
    [InlineData(true, 1)]
    [InlineData(false, 0)]
    public void ExtendedLargeTitleBackgroundBoxFollowsAutomaticVisibility(bool automatic, int added)
    {
        SetWindowToPortrait();
        var scrollController = new ScrollController();
        _tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(child: new CustomScrollView(
            controller: scrollController,
            slivers:
            [
                new CupertinoSliverNavigationBar(
                    largeTitle: new Text("Page 1"),
                    automaticBackgroundVisibility: automatic),
                new SliverToBoxAdapter(child: new SizedBox(height: 1200.0)),
            ]))));
        Push("Page 2");
        _tester.Pump();
        _tester.Pump(Ms(50));
        int componentCount = FlyingComponents().Count;
        _tester.PumpAndSettle();
        Pop();
        _tester.PumpAndSettle();

        // Scroll past the extended large title, collapsing the nav bar.
        scrollController.JumpTo(600.0);
        _tester.PumpAndSettle();
        Push("Page 2");
        _tester.Pump();
        _tester.Pump(Ms(50));
        Assert.Equal(componentCount + added, FlyingComponents().Count);
        _tester.PumpAndSettle();
        scrollController.Dispose();
    }

    // Flutter: 'Hero flight removed at the end of page transition'
    [Fact]
    public void HeroFlightIsRemovedAtTheEndOfThePageTransition()
    {
        StartTransitionBetween(fromTitle: "Page 1");
        _tester.Pump(Ms(50));
        Finds.NWidgets(Flying(Find.Text("Page 1")), 2);
        _tester.Pump(Ms(500));
        ExpectNothingFlying();
    }

    // Flutter: 'Exact widget is reused to build inside the transition',
    // 'Middle is not shown if alwaysShowMiddle is false and the nav bar is expanded'
    [Theory]
    [InlineData(false, true, 1)]
    [InlineData(true, false, 0)]
    public void UserMiddleIsReusedOnlyWhenShown(bool portrait, bool alwaysShowMiddle, int count)
    {
        if (portrait)
        {
            SetWindowToPortrait();
        }

        var userMiddle = new Placeholder();
        StartTransitionBetween(
            from: new CupertinoSliverNavigationBar(middle: userMiddle, alwaysShowMiddle: alwaysShowMiddle),
            fromTitle: "Page 1",
            toTitle: "Page 2");
        _tester.Pump(Ms(50));
        Finds.NWidgets(Flying(Find.ByWidget(userMiddle)), count);
    }

    // Flutter: 'Middle is shown if alwaysShowMiddle is false but the nav bar is collapsed'
    [Fact]
    public void MiddleIsShownWhenTheNavBarIsCollapsed()
    {
        var userMiddle = new Placeholder();
        var scrollController = new ScrollController();
        _tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(child: new CustomScrollView(
            controller: scrollController,
            slivers:
            [
                new CupertinoSliverNavigationBar(
                    largeTitle: new Text("Page 1"),
                    middle: userMiddle,
                    alwaysShowMiddle: false),
                new SliverToBoxAdapter(child: new SizedBox(height: 1200.0)),
            ]))));
        scrollController.JumpTo(600.0);
        _tester.PumpAndSettle();

        // Middle widget is visible when nav bar is collapsed.
        Assert.Equal(1.0, OpacityOf(Find.ByWidget(userMiddle)));
        Push("Page 2");
        _tester.Pump();
        _tester.Pump(Ms(50));
        Finds.OneWidget(Flying(Find.ByWidget(userMiddle)));
        _tester.PumpAndSettle();
        scrollController.Dispose();
    }

    // Flutter: 'First appearance of back chevron fades in from the right' (from the left in RTL)
    [Theory]
    [InlineData(TextDirection.Ltr, 80.54, 14.0)]
    [InlineData(TextDirection.Rtl, 706.66, 760.41)]
    public void FirstBackChevronFadesInFromTheTrailingSide(TextDirection direction, double first, double second)
    {
        _tester.PumpWidget(new CupertinoApp(
            builder: (_, navigator) => new Directionality(direction, navigator!),
            home: ScaffoldForNavBar(null)));
        Push("Page 1");
        _tester.Pump();
        _tester.Pump(Ms(50));

        // Only one exists from the top page. The bottom page has no back chevron.
        Finder backChevron = Flying(Find.Text(BackGlyph));
        Finds.OneWidget(backChevron);
        Offset Corner() => direction == TextDirection.Ltr
            ? _tester.GetTopLeft(backChevron)
            : _tester.GetTopRight(backChevron);

        // Come in from the right and fade in.
        CheckOpacity(backChevron, 0.0);
        ExpectOffset(first, 14.5, Corner());
        _tester.Pump(Ms(200));
        CheckOpacity(backChevron, 0.167);
        ExpectOffset(second, 7.0, Corner());
    }

    // Flutter: 'Back chevron fades out and in when both pages have it'
    [Fact]
    public void BackChevronFadesOutAndInWhenBothPagesHaveIt()
    {
        StartTransitionBetween(fromTitle: "Page 1");
        foreach ((double step, double firstOpacity, double lastOpacity) in new[]
                 {
                     (50.0, 0.9280824661254883, 0.0),
                     (200.0, 0.0, 0.167),
                 })
        {
            _tester.Pump(Ms(step));
            Finds.NWidgets(Flying(Find.Text(BackGlyph)), 2);
            Finder first = Flying(Find.Text(BackGlyph)).First;
            Finder last = Flying(Find.Text(BackGlyph)).Last;
            CheckOpacity(first, firstOpacity);
            CheckOpacity(last, lastOpacity);
            // Both overlap at the same place.
            ExpectOffset(14.0, 7.0, _tester.GetTopLeft(first));
            ExpectOffset(14.0, 7.0, _tester.GetTopLeft(last));
        }
    }

    // Flutter: 'Bottom middle just fades if top page has a custom leading'
    [Fact]
    public void BottomMiddleJustFadesIfTopPageHasACustomLeading()
    {
        StartTransitionBetween(
            fromTitle: "Page 1",
            to: new CupertinoSliverNavigationBar(leading: new Text("custom")),
            toTitle: "Page 2");
        foreach ((double step, double opacity) in new[] { (50.0, 0.9404401779174805), (200.0, 0.0) })
        {
            _tester.Pump(Ms(step));

            // There's just 1 in flight because there's no back label on the top page.
            Finds.OneWidget(Flying(Find.Text("Page 1")));
            CheckOpacity(Flying(Find.Text("Page 1")), opacity);
            // The middle widget doesn't move.
            ExpectOffset(400.0, 22.0, _tester.GetCenter(Flying(Find.Text("Page 1"))));
        }
    }

    // Flutter: 'Bottom leading fades in place', 'Bottom trailing fades in place'
    [Theory]
    [InlineData(true, 0.8948725312948227, 16.0)]
    [InlineData(false, 0.9280824661254883, 684.459999084472656250)]
    public void BottomLeadingAndTrailingFadeInPlace(bool leading, double opacity, double left)
    {
        StartTransitionBetween(
            from: new CupertinoSliverNavigationBar(
                leading: leading ? new Text("custom") : null,
                trailing: leading ? null : new Text("custom")),
            fromTitle: "Page 1",
            toTitle: "Page 2");
        foreach ((double step, double expected) in new[] { (50.0, opacity), (150.0, 0.0) })
        {
            _tester.Pump(Ms(step));
            Finds.OneWidget(Flying(Find.Text("custom")));
            CheckOpacity(Flying(Find.Text("custom")), expected);
            ExpectOffset(left, 13.5, _tester.GetTopLeft(Flying(Find.Text("custom"))));
        }
    }

    // Flutter: 'Bottom back label fades and slides to the left' (to the right in RTL)
    [Theory]
    [InlineData(TextDirection.Ltr, 41.3003370761871337891, -258.642192125320434570)]
    [InlineData(TextDirection.Rtl, 758.699662923812866211, 1058.64219212532043457)]
    public void BottomBackLabelFadesAndSlidesOut(TextDirection direction, double first, double second)
    {
        StartTransitionBetween(fromTitle: "Page 1", toTitle: "Page 2", textDirection: direction);
        _tester.Pump(Ms(500));
        Push("Page 3");
        _tester.Pump();
        foreach ((double step, double opacity, double dx) in new[]
                 {
                     (50.0, 0.7952219992876053, first),
                     (200.0, 0.0, second),
                 })
        {
            _tester.Pump(Ms(step));

            // 'Page 1' appears once on Page 2 as the back label.
            Finder label = Flying(Find.Text("Page 1"));
            Finds.OneWidget(label);
            CheckOpacity(label, opacity);
            ExpectOffset(
                dx,
                13.5,
                direction == TextDirection.Ltr ? _tester.GetTopLeft(label) : _tester.GetTopRight(label));
        }
    }

    // Flutter: 'Bottom large title moves to top back label', 'Long title turns into the word back mid transition'
    [Theory]
    [InlineData("Page 1", "Page 1")]
    [InlineData("A title too long to fit", "Back")]
    public void BottomLargeTitleMovesToTopBackLabel(string title, string backLabel)
    {
        SetWindowToPortrait();
        StartTransitionBetween(
            from: new CupertinoSliverNavigationBar(),
            fromTitle: title,
            toTitle: "Page 2");
        foreach ((double step, double titleOpacity, double labelOpacity, double dx, double dy) in new[]
                 {
                     (50.0, 0.9280824661254883, 0.0, 17.3, 52.2),
                     (200.0, 0.0, 0.4604858811944723, 51.6, 11.5),
                 })
        {
            _tester.Pump(Ms(step));
            Finds.NWidgets(Flying(Find.Text(title)), title == backLabel ? 2 : 1);

            // There's 2 of them, one fading into the other.
            Finder largeTitle = Flying(Find.Text(title)).First;
            Finder label = Flying(Find.Text(backLabel)).Last;
            CheckOpacity(largeTitle, titleOpacity);
            CheckOpacity(label, labelOpacity);
            ExpectOffset(dx, dy, _tester.GetTopLeft(largeTitle));
            ExpectOffset(dx, dy, _tester.GetTopLeft(label));
        }
    }

    // Flutter: 'Bottom CupertinoSliverNavigationBar.bottom fades and slides out from the left',
    // 'Bottom CupertinoNavigationBar.bottom fades and slides out from the left'
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void BottomNavBarBottomFadesAndSlidesOut(bool sliver)
    {
        SetWindowToPortrait();
        StartTransitionBetween(
            from: sliver
                ? new CupertinoSliverNavigationBar(bottom: PlaceholderBottom())
                : new CupertinoNavigationBar(bottom: PlaceholderBottom()),
            fromTitle: "Page 1");
        foreach ((double step, double opacity, double dx) in new[]
                 {
                     (50.0, 0.777, -156.62),
                     (200.0, 0.011, -751.94),
                 })
        {
            _tester.Pump(Ms(step));
            Finds.NWidgets(Flying(Find.Text("Page 1")), 2);
            Finds.OneWidget(Flying(Find.ByType<Placeholder>()));
            CheckOpacity(Flying(Find.ByType<Placeholder>()), opacity);
            ExpectNear(dx, _tester.GetTopLeft(Flying(Find.ByType<Placeholder>())).Dx);
        }
    }

    // Flutter: 'CupertinoSliverNavigationBar searchable-to-searchable transition clips its contents mid-transition
    // when scrolled'
    [DebugOnlyFact]
    public void SearchableTransitionClipsItsContentsWhenScrolled()
    {
        SetWindowToPortrait();
        static CupertinoSliverNavigationBar SearchBar() => CupertinoSliverNavigationBar.Search(
            searchField: new CupertinoSearchTextField(
                suffixMode: OverlayVisibilityMode.Always,
                suffixIcon: new Icon(CupertinoIcons.MicSolid)));
        void ExpectIcons(int count)
        {
            Finds.NWidgets(Find.ByIcon(CupertinoIcons.MicSolid), count);
            Finds.NWidgets(Find.ByIcon(CupertinoIcons.Search), count);
        }

        _tester.PumpWidget(new CupertinoApp(home: new Placeholder()));
        Push("Page 1", SearchBar());
        _tester.PumpAndSettle();
        TestGesture gesture = _tester.StartGesture(
            _tester.GetCenter(Find.ByType<CustomScrollView>()),
            PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -300.0));
        gesture.Up();
        _tester.PumpAndSettle();
        ExpectIcons(1);

        Push("Page 2", SearchBar());
        _tester.Pump();
        _tester.Pump(Ms(50));
        ExpectIcons(4);
        Finds.NWidgets(
            Find.Ancestor(
                of: Find.ByType<CupertinoSearchTextField>(),
                matching: Find.ByElementPredicate(element =>
                    element.Widget is ClipRect { ClipBehavior: Clip.HardEdge }
                    && element.RenderObject is { DebugNeedsPaint: false })),
            2);
        _tester.PumpAndSettle();
        ExpectIcons(1);
    }

    // Flutter: 'Bottom large title and top back label transitions their font'
    [Fact]
    public void BottomLargeTitleAndTopBackLabelTransitionTheirFont()
    {
        SetWindowToPortrait();
        StartTransitionBetween(from: new CupertinoSliverNavigationBar(), fromTitle: "Page 1");
        _tester.Pump(Ms(50));

        // The transition's stack is ordered. The bottom large title is inserted first.
        Finder[] texts = [Flying(Find.Text("Page 1")).First, Flying(Find.Text("Page 1")).Last];
        foreach (Finder text in texts)
        {
            CheckTextStyle(text, 0xff000306, 692, "CupertinoSystemDisplay", 0.35967791542410854);
        }

        // Move animation further a bit.
        _tester.Pump(Ms(200));
        foreach (Finder text in texts)
        {
            CheckTextStyle(text, 0xff005ec5, 467, "CupertinoSystemText", -0.23270857974886894);
        }
    }

    // Flutter: 'Top middle fades in and slides in from the right' (from the left in RTL)
    [Theory]
    [InlineData(TextDirection.Ltr, 739.940336465835571289, 504.880443334579467773)]
    [InlineData(TextDirection.Rtl, 60.0596635341644287109, 295.119556665420532227)]
    public void TopMiddleFadesAndSlidesIn(TextDirection direction, double first, double second)
    {
        StartTransitionBetween(toTitle: "Page 2", textDirection: direction);
        foreach ((double step, double opacity, double dx) in new[]
                 {
                     (50.0, 0.0, first),
                     (150.0, 0.29867843724787235, second),
                 })
        {
            _tester.Pump(Ms(step));
            Finder middle = Flying(Find.Text("Page 2"));
            Finds.OneWidget(middle);
            CheckOpacity(middle, opacity);
            ExpectOffset(
                dx,
                13.5,
                direction == TextDirection.Ltr ? _tester.GetTopLeft(middle) : _tester.GetTopRight(middle));
        }
    }

    // Flutter: 'Top middle never changes size during the animation'
    [Fact]
    public void TopMiddleNeverChangesSizeDuringTheAnimation()
    {
        _tester.Binding.SetSurfaceSize(new Size(1080.0 / 2.75, 600.0));
        StartTransitionBetween(toTitle: "Page 2");
        Size? previousSize = null;
        for (int i = 0; i < 150; i += 1)
        {
            _tester.Pump(Ms(1));
            Finds.OneWidget(Flying(Find.Text("Page 2")));
            Size size = _tester.GetSize(Flying(Find.Text("Page 2")));
            Assert.Equal(previousSize ?? size, size);
            previousSize = size;
        }
    }

    // Flutter: 'Top large title fades in and slides in from the right' (from the left in RTL)
    [Theory]
    [InlineData(TextDirection.Ltr, 661.64, 96.57)]
    [InlineData(TextDirection.Rtl, 138.36, 703.43)]
    public void TopLargeTitleFadesAndSlidesIn(TextDirection direction, double first, double second)
    {
        SetWindowToPortrait();
        StartTransitionBetween(
            to: new CupertinoSliverNavigationBar(),
            toTitle: "Page 2",
            textDirection: direction);
        foreach ((double step, double opacity, double dx) in new[]
                 {
                     (50.0, 0.193, first),
                     (150.0, 0.899, second),
                 })
        {
            _tester.Pump(Ms(step));
            Finder title = Flying(Find.Text("Page 2"));
            Finds.OneWidget(title);
            CheckOpacity(title, opacity);
            ExpectOffset(
                dx,
                54.0,
                direction == TextDirection.Ltr ? _tester.GetTopLeft(title) : _tester.GetTopRight(title));
        }
    }

    // Flutter: 'Top CupertinoSliverNavigationBar.bottom is aligned with top large title animation'
    [Fact]
    public void TopSliverBottomIsAlignedWithTheTopLargeTitle()
    {
        SetWindowToPortrait();
        StartTransitionBetween(
            toTitle: "Page 2",
            to: new CupertinoSliverNavigationBar(bottom: PlaceholderBottom()));
        foreach (double step in new[] { 50.0, 150.0 })
        {
            _tester.Pump(Ms(step));
            Finder title = Flying(Find.Text("Page 2"));
            Finder bottom = Flying(Find.ByType<Placeholder>());
            Finds.OneWidget(title);
            Finds.OneWidget(bottom);
            CheckOpacity(bottom, OpacityOf(title));
            // The nav bar bottom is horizontally aligned to the large title (minus the edge padding).
            ExpectNear(_tester.GetTopLeft(title).Dx - 16.0, _tester.GetTopLeft(bottom).Dx);
        }

        CheckOpacity(Flying(Find.ByType<Placeholder>()), 0.899);
    }

    // Flutter: 'Top CupertinoNavigationBar.bottom fades and slides in to the right'
    [Fact]
    public void TopNavBarBottomFadesAndSlidesIn()
    {
        StartTransitionBetween(toTitle: "Page 2", to: new CupertinoNavigationBar(bottom: PlaceholderBottom()));
        foreach ((double step, double opacity, double dx) in new[] { (50.0, 0.193, 645.64), (150.0, 0.899, 80.57) })
        {
            _tester.Pump(Ms(step));
            Finds.OneWidget(Flying(Find.Text("Page 2")));
            Finds.OneWidget(Flying(Find.ByType<Placeholder>()));
            CheckOpacity(Flying(Find.ByType<Placeholder>()), opacity);
            ExpectNear(dx, _tester.GetTopLeft(Flying(Find.ByType<Placeholder>())).Dx);
        }
    }

    // Flutter: 'Searchable-to-searchable transition does not fade'
    [Fact]
    public void SearchableToSearchableTransitionDoesNotFade()
    {
        StartTransitionBetween(
            from: CupertinoSliverNavigationBar.Search(searchField: new CupertinoSearchTextField()),
            to: CupertinoSliverNavigationBar.Search(searchField: new CupertinoSearchTextField()),
            fromTitle: "Page 1",
            toTitle: "Page 2");
        foreach (double step in new[] { 50.0, 150.0 })
        {
            _tester.Pump(Ms(step));
            Finds.NWidgets(Flying(Find.ByType<CupertinoSearchTextField>()), 2);

            // The bottom search field has no FadeTransition; the top one's belongs to its cancel button's route.
            Finds.Nothing(Find.Ancestor(
                of: Find.ByType<CupertinoSearchTextField>().First,
                matching: Find.ByType<FadeTransition>()));
            CheckOpacity(Flying(Find.ByType<CupertinoSearchTextField>().Last), 1.0);
        }
    }

    // Flutter: 'Components are not unnecessarily rebuilt during transitions'
    [Fact]
    public void ComponentsAreNotUnnecessarilyRebuiltDuringTransitions()
    {
        int bottomBuildTimes = 0;
        int topBuildTimes = 0;
        SetWindowToPortrait();
        StartTransitionBetween(
            from: new CupertinoNavigationBar(middle: new Builder(builder: _ =>
            {
                bottomBuildTimes += 1;
                return new Text("Page 1");
            })),
            to: new CupertinoSliverNavigationBar(largeTitle: new Builder(builder: _ =>
            {
                topBuildTimes += 1;
                return new Text("Page 2");
            })));
        Assert.Equal((1, 2), (bottomBuildTimes, topBuildTimes));

        // A shuttle component is built once more in the shuttle and never again.
        foreach (double? step in new double?[] { null, null, 100.0, 400.0 })
        {
            _tester.Pump(step is double milliseconds ? Ms(milliseconds) : null);
            Assert.Equal((2, 3), (bottomBuildTimes, topBuildTimes));
        }
    }

    // Flutter: 'Back swipe gesture transitions'
    [Fact]
    public void BackSwipeGestureTransitions()
    {
        StartTransitionBetween(fromTitle: "Page 1", toTitle: "Page 2");

        // Go to the next page.
        _tester.Pump(Ms(600));

        // Start the gesture at the edge of the screen.
        TestGesture gesture = _tester.StartGesture(new Offset(5.0, 200.0), PointerDeviceKind.Touch);
        // Trigger the swipe.
        gesture.MoveBy(new Offset(100.0, 0.0));
        _tester.Pump();

        // Page 2, which is the middle of the top route, start to fly back to the right.
        ExpectOffset(353.810205429792404175, 13.5, _tester.GetTopLeft(Flying(Find.Text("Page 2"))));
        // Page 1 is in transition in 2 places. Once as the top back label and once as the bottom middle.
        Finds.NWidgets(Flying(Find.Text("Page 1")), 2);

        // Past the halfway point now.
        gesture.MoveBy(new Offset(500.0, 0.0));
        gesture.Up();
        _tester.Pump();
        // Transition continues.
        ExpectOffset(655.435583114624023438, 13.5, _tester.GetTopLeft(Flying(Find.Text("Page 2"))));
        _tester.Pump(Ms(50));
        ExpectOffset(721.4629859924316, 13.5, _tester.GetTopLeft(Flying(Find.Text("Page 2"))));

        _tester.Pump(Ms(500));
        // Cleans up properly; just the bottom route's middle now.
        ExpectNothingFlying();
        Finds.OneWidget(Find.Text("Page 1"));
    }

    // Flutter: 'Back swipe gesture cancels properly with transition'
    [Fact]
    public void BackSwipeGestureCancelsProperlyWithTransition()
    {
        StartTransitionBetween(fromTitle: "Page 1", toTitle: "Page 2");
        _tester.Pump(Ms(600));
        TestGesture gesture = _tester.StartGesture(new Offset(5.0, 200.0), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(100.0, 0.0));
        _tester.Pump();
        ExpectOffset(353.810205429792404175, 13.5, _tester.GetTopLeft(Flying(Find.Text("Page 2"))));

        // Release before halfway: the transition continues from the point where it was when canceled.
        gesture.Up();
        _tester.Pump();
        ExpectOffset(353.810205429792404175, 13.5, _tester.GetTopLeft(Flying(Find.Text("Page 2"))));
        _tester.Pump(Ms(50));
        ExpectOffset(351.52365279197693, 13.5, _tester.GetTopLeft(Flying(Find.Text("Page 2"))));
        _tester.Pump(Ms(500));
        ExpectNothingFlying();
        // Back to page 2.
        Finds.OneWidget(Find.Text("Page 2"));
    }

    // Flutter: 'textScaleFactor is set to 1.0 on transition'
    [Fact]
    public void TextScaleFactorIsSetToOneOnTransition()
    {
        StartTransitionBetween(fromTitle: "Page 1", textScaler: TextScaler.Linear(99.0));
        _tester.Pump(Ms(50));
        TextScaler scaler = _tester.FirstWidget<RichText>(Flying(Find.ByType<RichText>())).TextScaler;
        for (int index = 0; index < 100; index += 1)
        {
            double fontSize = (index / 3.0) + 1.0;
            Assert.Equal(fontSize, scaler.Scale(fontSize));
        }
    }

    // Flutter: 'Bottom large title is shown mid-transition when top has no leading'
    [Fact]
    public void BottomLargeTitleIsShownWhenTopHasNoLeading()
    {
        SetWindowToPortrait();
        StartTransitionBetween(
            from: new CupertinoSliverNavigationBar(largeTitle: new Text("Page 1")),
            to: new CupertinoSliverNavigationBar(
                largeTitle: new Text("Page 2"),
                automaticallyImplyLeading: false));
        _tester.Pump(Ms(600));
        TestGesture gesture = _tester.StartGesture(new Offset(5.0, 200.0), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(200.0, 0.0));
        _tester.Pump();
        Finds.OneWidget(Flying(Find.Text("Page 1")));
        gesture.Up();
        _tester.PumpAndSettle();
    }

    // Flutter: 'Back label is not clipped mid-transition'
    [Fact]
    public void BackLabelIsNotClippedMidTransition()
    {
        const string label = "backbackback";
        StartTransitionBetween(
            fromTitle: "Page 1",
            toTitle: "Page 2",
            from: new CupertinoNavigationBar(),
            to: new CupertinoNavigationBar(previousPageTitle: label));
        _tester.Pump(Ms(500));

        // Mid-transition, the back labels in the shuttle and in the route end at the same place.
        Finds.NWidgets(Find.Text(label), 2);
        ExpectNear(
            _tester.GetTopRight(Find.Text(label).First).Dx,
            _tester.GetTopRight(Find.Text(label).Last).Dx);
        _tester.PumpAndSettle();
        ExpectNothingFlying();
    }

    // Dart compares the tags by navigator only.
    [Fact]
    public void DefaultHeroTagIsScopedPerNavigator()
    {
        _tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(
            navigationBar: new CupertinoNavigationBar(middle: new Text("Page")),
            child: new Placeholder())));
        NavigatorState navigator = _tester.State<NavigatorState>(Find.ByType<Navigator>());
        object tag = _tester.Widget<Hero>(Find.ByType<Hero>()).Tag;
        Assert.Equal(new NavigationBarHeroTag(navigator), tag);
        Assert.NotEqual(new NavigationBarHeroTag(null), tag);
        Assert.Equal(
            "Default Hero tag for Cupertino navigation bars with navigator null",
            new NavigationBarHeroTag(null).ToString());
    }
}
