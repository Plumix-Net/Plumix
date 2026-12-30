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

// Dart parity source: cupertino_ui/test/nav_bar_test.dart (cupertino_ui 1.1.8)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoNavBarUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Blur affect is disabled when enableBackgroundFilterBlur is false")]
    public void BlurAffectIsDisabledWhenEnableBackgroundFilterBlurIsFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(
            theme: new CupertinoThemeData(brightness: Brightness.Light),
            home: new CupertinoPageScaffold(
                navigationBar: new CupertinoNavigationBar(
                    backgroundColor: new Color(0xFFFFFFFF).WithOpacity(0),
                    middle: new Text("Title"),
                    automaticBackgroundVisibility: false,
                    enableBackgroundFilterBlur: false),
                child: new Column(children: [new Placeholder()]))));

        BackdropFilter value5 = Assert.IsAssignableFrom<BackdropFilter>(
            tester.Widget<Widget>(Find.ByType<BackdropFilter>()));
        Assert.False(value5.Enabled);
    }

    private static void ExpectSameStatusBarStyle(SystemUiOverlayStyle style, SystemUiOverlayStyle expectedStyle)
    {
        Assert.Equal(expectedStyle.StatusBarColor, style.StatusBarColor);
        Assert.Equal(expectedStyle.StatusBarBrightness, style.StatusBarBrightness);
        Assert.Equal(expectedStyle.StatusBarIconBrightness, style.StatusBarIconBrightness);
        Assert.Equal(expectedStyle.SystemStatusBarContrastEnforced, style.SystemStatusBarContrastEnforced);
        Assert.Null(style.SystemNavigationBarColor);
        Assert.Null(style.SystemNavigationBarContrastEnforced);
        Assert.Null(style.SystemNavigationBarDividerColor);
        Assert.Null(style.SystemNavigationBarIconBrightness);
    }

    [Fact(DisplayName = "Border should be displayed by default")]
    public void BorderShouldBeDisplayedByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new CupertinoNavigationBar(middle: new Text("Title"))));

        var decoratedBox = ((DecoratedBox)tester.WidgetList<Widget>(Find.Descendant(
            of: Find.ByType<CupertinoNavigationBar>(),
            matching: Find.ByType<DecoratedBox>())).First());
        Assert.Equal(typeof(BoxDecoration), decoratedBox.Decoration.GetType());

        var decoration = ((BoxDecoration)decoratedBox.Decoration);
        Assert.NotNull(decoration.Border);

        BorderSide side = decoration.Border!.Bottom;
    }

    [Fact(DisplayName = "Overrides border color")]
    public void OverridesBorderColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new CupertinoNavigationBar(
            automaticBackgroundVisibility: false,
            middle: new Text("Title"),
            border: new Border(bottom: new BorderSide(color: new Color(0xFFAABBCC), width: 0.0)))));

        var decoratedBox = ((DecoratedBox)tester.WidgetList<Widget>(Find.Descendant(
            of: Find.ByType<CupertinoNavigationBar>(),
            matching: Find.ByType<DecoratedBox>())).First());
        Assert.Equal(typeof(BoxDecoration), decoratedBox.Decoration.GetType());

        var decoration = ((BoxDecoration)decoratedBox.Decoration);
        Assert.NotNull(decoration.Border);

        BorderSide side = decoration.Border!.Bottom;
        Assert.Equal(new Color(0xFFAABBCC), side.Color);
    }

    [Fact(DisplayName = "CupertinoSliverNavigationBar has semantics")]
    public void CupertinoSliverNavigationBarHasSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(child: new CustomScrollView(slivers: [
            new CupertinoSliverNavigationBar(largeTitle: new Text("Large Title"), border: null)
        ]))));

        ExpectSemantics(
            tester.GetSemantics(Find.Text("Large Title")),
            ContainsSemantics(label: "Large Title", isHeader: true, textDirection: TextDirection.Ltr));
    }

    [Fact(DisplayName = "Large CupertinoNavigationBar has semantics")]
    public void LargeCupertinoNavigationBarHasSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(
            navigationBar: CupertinoNavigationBar.Large(largeTitle: new Text("Fixed Title")),
            child: new Container())));

        ExpectSemantics(
            tester.GetSemantics(Find.Text("Fixed Title")),
            ContainsSemantics(label: "Fixed Title", isHeader: true, textDirection: TextDirection.Ltr));
    }

    [Fact(DisplayName =
        "automaticBackgroundVisibility parameter has no effect if nav bar is not a child of CupertinoPageScaffold")]
    public void AutomaticBackgroundVisibilityParameterHasNoEffectIfNavBarIsNotAChildOfCupertinoPageScaffol()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new CupertinoNavigationBar(
            backgroundColor: new Color(0xFFE5E5E5),
            border: new Border(bottom: new BorderSide(color: new Color(0xFFAABBCC), width: 0.0)),
            middle: new Text("Title"))));

        var decoratedBox = ((DecoratedBox)tester.WidgetList<Widget>(Find.Descendant(
            of: Find.ByType<CupertinoNavigationBar>(),
            matching: Find.ByType<DecoratedBox>())).First());
        Assert.Equal(typeof(BoxDecoration), decoratedBox.Decoration.GetType());

        var decoration = ((BoxDecoration)decoratedBox.Decoration);
        BorderSide side = decoration.Border!.Bottom;
        Assert.Equal(new Color(0xFFAABBCC), side.Color);

        PaintAssert.Paints(
            Find.ByType<CupertinoNavigationBar>(),
            PaintPattern.Paints
                .Rect(color: new Color(0xFFE5E5E5)));
    }

    [Fact(DisplayName = "Nav bar background is always visible if `automaticBackgroundVisibility` is false")]
    public void NavBarBackgroundIsAlwaysVisibleIfAutomaticBackgroundVisibilityIsFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(
            navigationBar: new CupertinoNavigationBar(
                automaticBackgroundVisibility: false,
                backgroundColor: new Color(0xFFE5E5E5),
                border: new Border(bottom: new BorderSide(color: new Color(0xFFAABBCC), width: 0.0)),
                middle: new Text("Title")),
            child: new Placeholder())));

        var decoratedBox = ((DecoratedBox)tester.WidgetList<Widget>(Find.Descendant(
            of: Find.ByType<CupertinoNavigationBar>(),
            matching: Find.ByType<DecoratedBox>())).First());
        Assert.Equal(typeof(BoxDecoration), decoratedBox.Decoration.GetType());

        var decoration = ((BoxDecoration)decoratedBox.Decoration);
        BorderSide side = decoration.Border!.Bottom;
        Assert.Equal(new Color(0xFFAABBCC), side.Color);

        PaintAssert.Paints(
            Find.ByType<CupertinoNavigationBar>(),
            PaintPattern.Paints
                .Rect(color: new Color(0xFFE5E5E5)));

        tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(child: new CustomScrollView(slivers: [
            new CupertinoSliverNavigationBar(
                automaticBackgroundVisibility: false,
                backgroundColor: new Color(0xFFE5E5E5),
                border: new Border(bottom: new BorderSide(color: new Color(0xFFAABBCC), width: 0.0)),
                largeTitle: new Text("Title")),
            new SliverToBoxAdapter(child: new Container(height: 1200.0))
        ]))));

        decoratedBox = ((DecoratedBox)tester.WidgetList<Widget>(Find.Descendant(
            of: Find.ByType<CupertinoSliverNavigationBar>(),
            matching: Find.ByType<DecoratedBox>())).First());
        Assert.Equal(typeof(BoxDecoration), decoratedBox.Decoration.GetType());

        decoration = ((BoxDecoration)decoratedBox.Decoration);
        side = decoration.Border!.Bottom;
        Assert.Equal(new Color(0xFFAABBCC), side.Color);

        PaintAssert.Paints(
            Find.ByType<CupertinoSliverNavigationBar>(),
            PaintPattern.Paints
                .Rect(color: new Color(0xFFE5E5E5)));
    }

    [Fact(DisplayName = "NavBar draws a dark system bar for a light background")]
    public void NavBarDrawsADarkSystemBarForALightBackground()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new WidgetsApp(
            color: new Color(0xFFFFFFFF),
            onGenerateRoute: settings =>
            {
                return new CupertinoPageRoute<object?>(
                    settings: settings,
                    builder: _ =>
                    {
                        return new CupertinoNavigationBar(
                            middle: new Text("Test"),
                            backgroundColor: new Color(0xFFFFFFFF));
                    });
            }));
        ExpectSameStatusBarStyle(SystemChrome.LatestStyle!, SystemUiOverlayStyle.Dark);
    }

    [DebugOnlyFact(DisplayName =
        "CupertinoNavigationBarBackButton shows an error when placed in a route that cannot be popped")]
    public void CupertinoNavigationBarBackButtonShowsAnErrorWhenPlacedInARouteThatCannotBePopped()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new CupertinoNavigationBarBackButton()));

        object? exception = tester.TakeException();
        Assert.IsType<AssertionError>(exception);
        Assert.Contains(
            "CupertinoNavigationBarBackButton should only be used in routes that can be popped",
            exception!.ToString());
    }

    [DebugOnlyFact(DisplayName = "Disallow providing a bottomMode without a corresponding bottom")]
    public void DisallowProvidingABottomModeWithoutACorrespondingBottom()
    {
        using FrameworkDartTester tester = CreateTester();
        _ = new CupertinoSliverNavigationBar(
            bottom: new PreferredSize(preferredSize: Size.FromHeight(10.0), child: new Placeholder()),
            bottomMode: NavigationBarBottomMode.Automatic);

        _ = new CupertinoSliverNavigationBar(bottom: new PreferredSize(
            preferredSize: Size.FromHeight(10.0),
            child: new Placeholder()));

        AssertionError error6 = Assert.ThrowsAny<AssertionError>(
            () => new CupertinoSliverNavigationBar(bottomMode: NavigationBarBottomMode.Automatic));
        Assert.Contains("A bottomMode was provided without a corresponding bottom.", error6.Message);
    }

    [Fact(DisplayName = "Large title and bottom snap up when partially scrolled over halfway up in automatic mode")]
    public void LargeTitleAndBottomSnapUpWhenPartiallyScrolledOverHalfwayUpInAutomaticMode()
    {
        using FrameworkDartTester tester = CreateTester();
        var scrollController = new ScrollController();
        AddTearDown(() => scrollController.Dispose());
        double largeTitleHeight = 52.0;
        double bottomHeight = 100.0;
        SetWindowToPortrait(tester);

        tester.PumpWidget(new CupertinoApp(home: new CustomScrollView(
            controller: scrollController,
            slivers: [
                new CupertinoSliverNavigationBar(
                    largeTitle: new Text("Large title"),
                    middle: new Text("middle"),
                    alwaysShowMiddle: false,
                    bottom: new PreferredSize(preferredSize: Size.FromHeight(bottomHeight), child: new Placeholder()),
                    bottomMode: NavigationBarBottomMode.Automatic),
                new SliverFillRemaining(child: new SizedBox(height: 1000.0))
            ])));

        RenderAnimatedOpacity? renderOpacity = tester.Element(
            Find.Text("middle")).FindAncestorRenderObjectOfType<RenderAnimatedOpacity>();
        Finder bottomFinder = Find.ByType<Placeholder>();

        Assert.Equal(0.0, renderOpacity?.Opacity.Value);
        Assert.Equal(0.0, scrollController.Offset);

        // Scroll to just past the halfway point of the bottom widget.
        TestGesture scrollGesture1 = tester.StartGesture(
            tester.GetCenter(Find.ByType<Scrollable>()),
            PointerDeviceKind.Touch);
        scrollGesture1.MoveBy(new Offset(0.0, -(bottomHeight / 2) - 1));
        scrollGesture1.Up();
        tester.PumpAndSettle();

        // Expect the bottom to snap up to the large title.
        Assert.Equal(bottomHeight, scrollController.Position.Pixels);
        Assert.Equal(0.0, tester.GetBottomLeft(bottomFinder).Dy - tester.GetTopLeft(bottomFinder).Dy);
        Assert.Equal(0.0, renderOpacity?.Opacity.Value);

        // Scroll to just past the halfway point of the large title.
        TestGesture scrollGesture2 = tester.StartGesture(
            tester.GetCenter(Find.ByType<Scrollable>()),
            PointerDeviceKind.Touch);
        scrollGesture2.MoveBy(new Offset(0.0, -(largeTitleHeight / 2) - 1));
        scrollGesture2.Up();
        tester.PumpAndSettle();

        // Expect the large title to snap up to the persistent nav bar.
        Assert.Equal(bottomHeight + largeTitleHeight, scrollController.Position.Pixels);
        Assert.Equal(1.0, renderOpacity?.Opacity.Value);
    }

    [Fact(DisplayName =
        "Large title and bottom snap down when partially scrolled halfway up or less in automatic mode")]
    public void LargeTitleAndBottomSnapDownWhenPartiallyScrolledHalfwayUpOrLessInAutomaticMode()
    {
        using FrameworkDartTester tester = CreateTester();
        var scrollController = new ScrollController();
        AddTearDown(() => scrollController.Dispose());
        double largeTitleHeight = 52.0;
        double bottomHeight = 100.0;
        SetWindowToPortrait(tester);

        tester.PumpWidget(new CupertinoApp(home: new CustomScrollView(
            controller: scrollController,
            slivers: [
                new CupertinoSliverNavigationBar(
                    largeTitle: new Text("Large title"),
                    middle: new Text("middle"),
                    alwaysShowMiddle: false,
                    bottom: new PreferredSize(preferredSize: Size.FromHeight(bottomHeight), child: new Placeholder()),
                    bottomMode: NavigationBarBottomMode.Automatic),
                new SliverFillRemaining(child: new SizedBox(height: 1000.0))
            ])));

        RenderAnimatedOpacity? renderOpacity = tester.Element(
            Find.Text("middle")).FindAncestorRenderObjectOfType<RenderAnimatedOpacity>();
        Finder bottomFinder = Find.ByType<Placeholder>();

        Assert.Equal(0.0, renderOpacity?.Opacity.Value);
        Assert.Equal(0.0, scrollController.Offset);

        // Scroll to the halfway point of the bottom widget.
        TestGesture scrollGesture1 = tester.StartGesture(
            tester.GetCenter(Find.ByType<Scrollable>()),
            PointerDeviceKind.Touch);
        scrollGesture1.MoveBy(new Offset(0.0, -bottomHeight / 2));
        scrollGesture1.Up();
        tester.PumpAndSettle();

        // Expect the bottom to snap back to its extended height.
        Assert.Equal(0.0, scrollController.Position.Pixels);
        Assert.Equal(bottomHeight, tester.GetBottomLeft(bottomFinder).Dy - tester.GetTopLeft(bottomFinder).Dy);
        Assert.Equal(0.0, renderOpacity?.Opacity.Value);

        // Scroll to the halfway point of the large title.
        TestGesture scrollGesture2 = tester.StartGesture(
            tester.GetCenter(Find.ByType<Scrollable>()),
            PointerDeviceKind.Touch);
        scrollGesture2.MoveBy(new Offset(0.0, -(bottomHeight + largeTitleHeight / 2)));
        scrollGesture2.Up();
        tester.PumpAndSettle();

        // Expect the large title to snap back to its extended height, which is the
        // same scroll offset as the fully-shrunk bottom widget.
        Assert.Equal(bottomHeight, scrollController.Position.Pixels);
        Assert.Equal(0.0, renderOpacity?.Opacity.Value);
    }

    [Fact(DisplayName = "Large title and bottom snap up when partially scrolled over halfway up in always mode")]
    public void LargeTitleAndBottomSnapUpWhenPartiallyScrolledOverHalfwayUpInAlwaysMode()
    {
        using FrameworkDartTester tester = CreateTester();
        var scrollController = new ScrollController();
        AddTearDown(() => scrollController.Dispose());
        double largeTitleHeight = 52.0;
        double bottomHeight = 100.0;
        SetWindowToPortrait(tester);

        tester.PumpWidget(new CupertinoApp(home: new CustomScrollView(
            controller: scrollController,
            slivers: [
                new CupertinoSliverNavigationBar(
                    largeTitle: new Text("Large title"),
                    middle: new Text("middle"),
                    alwaysShowMiddle: false,
                    bottom: new PreferredSize(preferredSize: Size.FromHeight(bottomHeight), child: new Placeholder()),
                    bottomMode: NavigationBarBottomMode.Always),
                new SliverFillRemaining(child: new SizedBox(height: 1000.0))
            ])));

        RenderAnimatedOpacity? renderOpacity = tester.Element(
            Find.Text("middle")).FindAncestorRenderObjectOfType<RenderAnimatedOpacity>();
        Finder bottomFinder = Find.ByType<Placeholder>();

        Assert.Equal(0.0, renderOpacity?.Opacity.Value);
        Assert.Equal(0.0, scrollController.Position.Pixels);

        // Scroll to just past the halfway point of the large title.
        TestGesture scrollGesture1 = tester.StartGesture(
            tester.GetCenter(Find.ByType<Scrollable>()),
            PointerDeviceKind.Touch);
        scrollGesture1.MoveBy(new Offset(0.0, -(largeTitleHeight / 2) - 1));
        scrollGesture1.Up();
        tester.PumpAndSettle();

        // Expect the large title to snap up to the persistent nav bar.
        Assert.Equal(largeTitleHeight, scrollController.Position.Pixels);
        Assert.Equal(1.0, renderOpacity?.Opacity.Value);

        // Scroll to just past the halfway point of the bottom widget.
        TestGesture scrollGesture2 = tester.StartGesture(
            tester.GetCenter(Find.ByType<Scrollable>()),
            PointerDeviceKind.Touch);
        scrollGesture2.MoveBy(new Offset(0.0, -(bottomHeight / 2) - 1));
        scrollGesture2.Up();
        tester.PumpAndSettle();

        // The bottom widget is still fully extended.
        Assert.Equal(largeTitleHeight + (bottomHeight / 2) + 1, scrollController.Position.Pixels);
        Assert.Equal(bottomHeight, tester.GetBottomLeft(bottomFinder).Dy - tester.GetTopLeft(bottomFinder).Dy);
        Assert.Equal(1.0, renderOpacity?.Opacity.Value);
    }

    [Fact(DisplayName = "Large title and bottom snap down when partially scrolled halfway up or less in always mode")]
    public void LargeTitleAndBottomSnapDownWhenPartiallyScrolledHalfwayUpOrLessInAlwaysMode()
    {
        using FrameworkDartTester tester = CreateTester();
        var scrollController = new ScrollController();
        AddTearDown(() => scrollController.Dispose());
        double largeTitleHeight = 52.0;
        SetWindowToPortrait(tester);

        tester.PumpWidget(new CupertinoApp(home: new CustomScrollView(
            controller: scrollController,
            slivers: [
                new CupertinoSliverNavigationBar(
                    largeTitle: new Text("Large title"),
                    middle: new Text("middle"),
                    alwaysShowMiddle: false,
                    bottom: new PreferredSize(preferredSize: Size.FromHeight(100.0), child: new Placeholder()),
                    bottomMode: NavigationBarBottomMode.Always),
                new SliverFillRemaining(child: new SizedBox(height: 1000.0))
            ])));

        RenderAnimatedOpacity? renderOpacity = tester.Element(
            Find.Text("middle")).FindAncestorRenderObjectOfType<RenderAnimatedOpacity>();

        Assert.Equal(0.0, renderOpacity?.Opacity.Value);
        Assert.Equal(0.0, scrollController.Offset);

        // Scroll to the halfway point of the large title.
        TestGesture scrollGesture1 = tester.StartGesture(
            tester.GetCenter(Find.ByType<Scrollable>()),
            PointerDeviceKind.Touch);
        scrollGesture1.MoveBy(new Offset(0.0, -largeTitleHeight / 2));
        scrollGesture1.Up();
        tester.PumpAndSettle();

        // Expect the large title and bottom to snap back to their extended height.
        Assert.Equal(0.0, scrollController.Position.Pixels);
        Assert.Equal(0.0, renderOpacity?.Opacity.Value);
    }

    [Fact(DisplayName = "CupertinoNavigationBar.large has correct height")]
    public void CupertinoNavigationBarLargeHasCorrectHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        double persistentHeight = 44.0;
        double largeTitleExtension = 52.0;

        tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(
            navigationBar: CupertinoNavigationBar.Large(largeTitle: new Text("Large Title")),
            child: new Placeholder())));

        Finder navBarFinder = Find.ByType<CupertinoNavigationBar>();
        Finds.OneWidget(navBarFinder);

        RenderBox navBarBox = tester.RenderObject<RenderBox>(navBarFinder);
        CupertinoNavigationBar navBar = tester.Widget<CupertinoNavigationBar>(navBarFinder);

        // preferredSize should include both persistent height and large title extension
        Assert.Equal(persistentHeight + largeTitleExtension, navBar.PreferredSize.Height);
        // The box size height should match the preferred size height.
        Assert.Equal(persistentHeight + largeTitleExtension, navBarBox.Size.Height);
    }

    [Fact(DisplayName = "CupertinoNavigationBar.large with bottom widget has correct height")]
    public void CupertinoNavigationBarLargeWithBottomWidgetHasCorrectHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        double persistentHeight = 44.0;
        double largeTitleExtension = 52.0;
        double bottomHeight = 20.0;

        tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(
            navigationBar: CupertinoNavigationBar.Large(
                largeTitle: new Text("Large Title"),
                bottom: new PreferredSize(preferredSize: Size.FromHeight(bottomHeight), child: new Placeholder())),
            child: new Placeholder())));

        Finder navBarFinder = Find.ByType<CupertinoNavigationBar>();
        Finds.OneWidget(navBarFinder);

        RenderBox navBarBox = tester.RenderObject<RenderBox>(navBarFinder);
        CupertinoNavigationBar navBar = tester.Widget<CupertinoNavigationBar>(navBarFinder);

        // preferredSize should include persistent height, large title extension, and bottom height
        Assert.Equal(persistentHeight + largeTitleExtension + bottomHeight, navBar.PreferredSize.Height);
        // The box size height should match the preferred size height.
        Assert.Equal(persistentHeight + largeTitleExtension + bottomHeight, navBarBox.Size.Height);
    }

    private static void SetWindowToPortrait(FrameworkDartTester tester, Size? size = null)
    {
        Size sizeValue = size ?? new Size(2400.0, 3000.0);
        tester.View.PhysicalSize = sizeValue;
    }

    // Pushes a page and then a second one whose `leading` is a manually inserted back button.
    private static NavigatorState PumpPageWithBackButtonInLeading(FrameworkDartTester tester)
    {
        tester.PumpWidget(new CupertinoApp(home: new Placeholder()));
        NavigatorState navigator = tester.State<NavigatorState>(Find.ByType<Navigator>());
        _ = navigator.Push(new CupertinoPageRoute<object?>(_ => new CupertinoPageScaffold(
            navigationBar: new CupertinoNavigationBar(middle: new Text("A")),
            child: new Placeholder())));
        tester.PumpAndSettle();

        _ = navigator.Push(new CupertinoPageRoute<object?>(_ => new CupertinoPageScaffold(
            navigationBar: new CupertinoNavigationBar(
                leading: new CupertinoNavigationBarBackButton(),
                middle: new Text("B")),
            child: new Placeholder())));
        return navigator;
    }

    [Fact(DisplayName =
        "CupertinoNavigationBarBackButton in leading does not assert during the navigation bar transition")]
    public void BackButtonInLeadingDoesNotAssertDuringTheTransition()
    {
        using FrameworkDartTester tester = CreateTester();
        NavigatorState navigator = PumpPageWithBackButtonInLeading(tester);
        Assert.NotNull(navigator);

        // Pump into the middle of the transition, when the leading widget is
        // also built inside the navigation bar transition.
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(100));

        Assert.Null(tester.TakeException());

        tester.PumpAndSettle();
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName =
        "CupertinoNavigationBarBackButton in leading does not assert when popping during the navigation bar "
        + "transition")]
    public void BackButtonInLeadingDoesNotAssertWhenPoppingDuringTheTransition()
    {
        using FrameworkDartTester tester = CreateTester();
        NavigatorState navigator = PumpPageWithBackButtonInLeading(tester);
        tester.PumpAndSettle();
        Assert.Null(tester.TakeException());

        navigator.Pop();
        // Pump into the middle of the pop transition, when the leading widget is
        // built again inside the navigation bar transition.
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(100));

        Assert.Null(tester.TakeException());

        tester.PumpAndSettle();
        Assert.Null(tester.TakeException());
    }
}
