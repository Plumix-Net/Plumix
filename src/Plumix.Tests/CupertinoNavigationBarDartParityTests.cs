// Dart parity source: cupertino_ui/lib/src/nav_bar.dart; ports the cases of
// cupertino-ui-src/test/nav_bar_test.dart that CupertinoNavigationBarTests does not cover.

using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoNavigationBarDartParityTests : IDisposable
{
    private const double LargeTitleHeight = 52.0;

    private static readonly string BackGlyph = char.ConvertFromUtf32(CupertinoIcons.Back.CodePoint);

    private readonly FrameworkDartTester _tester;

    public CupertinoNavigationBarDartParityTests()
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

    private static CupertinoButton DisabledButton(string text) => new(onPressed: null, child: new Text(text));

    private static PreferredSize Bottom(double height) => new(
        preferredSize: Size.FromHeight(height),
        child: new Placeholder());

    private static SliverToBoxAdapter Filler() => new(child: new Container(height: 1200.0));

    private static SliverFillRemaining FillRemaining() => new(child: new SizedBox(height: 1000.0));

    private void SetWindowToPortrait(double width = 800.0, double height = 1000.0)
    {
        _tester.View.PhysicalSize = new Size(
            width * _tester.View.DevicePixelRatio,
            height * _tester.View.DevicePixelRatio);
    }

    private void PumpSlivers(params Widget[] slivers) => PumpSlivers(null, slivers);

    private void PumpSlivers(ScrollController? controller, params Widget[] slivers) =>
        _tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(
            child: new CustomScrollView(controller: controller, slivers: slivers))));

    private void Push(Func<Widget> page, string? title = null, bool fullscreenDialog = false, int settle = 600)
    {
        _ = _tester.State<NavigatorState>(Find.ByType<Navigator>()).Push(new CupertinoPageRoute<object?>(
            title: title,
            fullscreenDialog: fullscreenDialog,
            builder: _ => page()));
        _tester.Pump();
        _tester.Pump(Ms(settle));
    }

    private double OpacityOf(Finder finder) => _tester.Element(finder)
        .FindAncestorRenderObjectOfType<RenderAnimatedOpacity>()!.Opacity.Value;

    private double HeightOf(Finder finder) => _tester.GetBottomLeft(finder).Dy - _tester.GetTopLeft(finder).Dy;

    private void ScrollUpBy(double distance)
    {
        TestGesture gesture = _tester.StartGesture(
            _tester.GetCenter(Find.ByType<Scrollable>().First),
            PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -distance));
        gesture.Up();
        _tester.PumpAndSettle();
    }

    private static void ExpectSameStatusBarStyle(SystemUiOverlayStyle expected)
    {
        SystemUiOverlayStyle style = SystemChrome.LatestStyle!;
        Assert.Equal(expected.StatusBarColor, style.StatusBarColor);
        Assert.Equal(expected.StatusBarBrightness, style.StatusBarBrightness);
        Assert.Equal(expected.StatusBarIconBrightness, style.StatusBarIconBrightness);
        Assert.Equal(expected.SystemStatusBarContrastEnforced, style.SystemStatusBarContrastEnforced);
        Assert.Null(style.SystemNavigationBarColor);
        Assert.Null(style.SystemNavigationBarContrastEnforced);
        Assert.Null(style.SystemNavigationBarDividerColor);
        Assert.Null(style.SystemNavigationBarIconBrightness);
    }

    // Flutter: 'largeTitle is aligned with asymmetrical actions'
    [Fact]
    public void LargeTitleIsAlignedWithAsymmetricalActions()
    {
        _tester.PumpWidget(new CupertinoApp(home: CupertinoNavigationBar.Large(
            leading: DisabledButton("Something"),
            largeTitle: new Text("Title"))));
        Assert.InRange(_tester.GetCenter(Find.Text("Title")).Dx, 110.0, 111.0);
    }

    // Flutter: 'Middle still in center with back button', 'largeTitle still aligned with back button'
    [Theory]
    [InlineData(false, 400.0, 400.0)]
    [InlineData(true, 129.0, 130.0)]
    public void TitleIsAlignedWithBackButton(bool large, double min, double max)
    {
        Widget Bar(string title) => large
            ? CupertinoNavigationBar.Large(largeTitle: new Text(title))
            : new CupertinoNavigationBar(middle: new Text(title));
        _tester.PumpWidget(new CupertinoApp(home: Bar("Title")));
        Push(() => Bar("Page 2"));
        Assert.InRange(_tester.GetCenter(Find.Text("Page 2")).Dx, min, max);
    }

    // Flutter: 'Opaque background does not add blur effects, non-opaque background adds blur effects'
    [Theory]
    [InlineData(Brightness.Light, 0xFFE5E5E5u, false)]
    [InlineData(Brightness.Dark, 0xF3E5E5E5u, true)]
    public void BlurFollowsTheResolvedBackgroundOpacity(Brightness brightness, uint painted, bool enabled)
    {
        var background = CupertinoDynamicColor.WithBrightness(
            color: new Color(0xFFE5E5E5),
            darkColor: new Color(0xF3E5E5E5));
        var scrollController = new ScrollController();
        _tester.PumpWidget(new CupertinoApp(
            theme: new CupertinoThemeData(brightness: brightness),
            home: new CupertinoPageScaffold(
                navigationBar: new CupertinoNavigationBar(
                    middle: new Text("Title"),
                    backgroundColor: background),
                child: new ListView(controller: scrollController, children: [new SizedBox(height: 1000.0)]))));
        scrollController.JumpTo(100.0);
        _tester.Pump();
        Assert.Equal(enabled, _tester.Widget<BackdropFilter>(Find.ByType<BackdropFilter>()).Enabled);
        PaintAssert.Paints(
            _tester.RecordPaint(Find.ByType<CupertinoNavigationBar>()),
            new PaintPattern().Rect(color: new Color(painted)));
        scrollController.Dispose();
    }

    // Flutter: "Background doesn't add blur effect when no content is scrolled under"
    [Fact]
    public void BlurStartsWhenContentIsScrolledUnder()
    {
        var scrollController = new ScrollController();
        _tester.PumpWidget(new CupertinoApp(
            theme: new CupertinoThemeData(brightness: Brightness.Light),
            home: new CupertinoPageScaffold(
                navigationBar: new CupertinoNavigationBar(middle: new Text("Title")),
                child: new ListView(controller: scrollController, children: [new SizedBox(height: 1000.0)]))));
        Assert.False(_tester.Widget<BackdropFilter>(Find.ByType<BackdropFilter>()).Enabled);
        scrollController.JumpTo(100.0);
        _tester.Pump();
        Assert.True(_tester.Widget<BackdropFilter>(Find.ByType<BackdropFilter>()).Enabled);
        scrollController.Dispose();
    }

    // Dart leaves the extent at 0 for a horizontal scroll view, which resets the background.
    [Fact]
    public void HorizontalScrollResetsTheScrolledUnderBackground()
    {
        var vertical = new ScrollController();
        var horizontal = new ScrollController();
        _tester.PumpWidget(new CupertinoApp(
            theme: new CupertinoThemeData(brightness: Brightness.Light),
            home: new CupertinoPageScaffold(
                navigationBar: new CupertinoNavigationBar(middle: new Text("Title")),
                child: new Column(children:
                [
                    new Expanded(child: new ListView(
                        controller: vertical,
                        children: [new SizedBox(height: 1000.0)])),
                    new Expanded(child: new ListView(
                        controller: horizontal,
                        scrollDirection: Axis.Horizontal,
                        children: [new SizedBox(width: 2000.0)])),
                ]))));
        vertical.JumpTo(100.0);
        _tester.Pump();
        Assert.True(_tester.Widget<BackdropFilter>(Find.ByType<BackdropFilter>()).Enabled);
        horizontal.JumpTo(100.0);
        _tester.Pump();
        Assert.False(_tester.Widget<BackdropFilter>(Find.ByType<BackdropFilter>()).Enabled);
        vertical.Dispose();
        horizontal.Dispose();
    }

    // Flutter: 'Nav bar displays correctly'
    [Fact]
    public void NavBarDisplaysCorrectly()
    {
        _tester.PumpWidget(new CupertinoApp(home: new CupertinoNavigationBar(middle: new Text("Page 1"))));
        Push(() => new CupertinoNavigationBar(middle: new Text("Page 2")));
        _tester.PumpAndSettle();
        Finds.OneWidget(Find.ByType<CupertinoNavigationBarBackButton>());

        // Pops the page 2, and the back button of page 2 is still there during the transition.
        _tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
        _tester.Pump();
        _tester.Pump();
        Finds.OneWidget(Find.ByType<CupertinoNavigationBarBackButton>());
        Assert.Null(_tester.TakeException());
    }

    // Flutter: 'Can specify custom padding', 'Padding works in RTL'
    [Theory]
    [InlineData(TextDirection.Ltr)]
    [InlineData(TextDirection.Rtl)]
    public void CustomPaddingIsDirectional(TextDirection direction)
    {
        var middleBox = new LabeledGlobalKey<State>(null);
        _tester.PumpWidget(new CupertinoApp(home: new Directionality(direction, new Align(
            alignment: Alignment.TopCenter,
            child: new CupertinoNavigationBar(
                leading: DisabledButton("Cheetah"),
                // Let the box take all the vertical space to test vertical padding but let the nav bar
                // position it horizontally.
                middle: new Align(key: middleBox, widthFactor: 1.0, child: new Text("Title")),
                trailing: DisabledButton("Puma"),
                padding: EdgeInsetsDirectional.Only(start: 10.0, end: 20.0, top: 3.0, bottom: 4.0))))));
        Rect middle = _tester.GetRect(Find.ByKey(middleBox));
        Assert.Equal(3.0, middle.Top);
        // 44 is the standard height of the nav bar.
        Assert.Equal(44.0 - 4.0, middle.Bottom);
        Rect leading = _tester.GetRect(Find.WidgetWithText<CupertinoButton>("Cheetah"));
        Rect trailing = _tester.GetRect(Find.WidgetWithText<CupertinoButton>("Puma"));
        Assert.Equal(10.0, direction == TextDirection.Ltr ? leading.Left : 800.0 - leading.Right, 1e-9);
        Assert.Equal(20.0, direction == TextDirection.Ltr ? 800.0 - trailing.Right : trailing.Left, 1e-9);

        // Title is still exactly centered.
        Assert.Equal(400.0, _tester.GetCenter(Find.Text("Title")).Dx, 1e-9);
    }

    // Flutter: 'System navigation bar properties are not overridden', 'Can specify custom brightness',
    // 'NavBar draws a light system bar for a dark background', '... a dark system bar for a light background'
    [Theory]
    [InlineData(0xF0F9F9F9u, null, false)]
    [InlineData(0xFF000000u, null, true)]
    [InlineData(0xFFFFFFFFu, null, false)]
    [InlineData(0xF0F9F9F9u, Brightness.Dark, true)]
    [InlineData(0xF01D1D1Du, Brightness.Light, false)]
    public void StatusBarStyleFollowsBackgroundOrBrightness(uint background, Brightness? brightness, bool light)
    {
        SetWindowToPortrait();
        SystemUiOverlayStyle expected = light ? SystemUiOverlayStyle.Light : SystemUiOverlayStyle.Dark;
        _tester.PumpWidget(new CupertinoApp(home: new CupertinoNavigationBar(
            backgroundColor: new Color(background),
            brightness: brightness)));
        ExpectSameStatusBarStyle(expected);
        _tester.PumpWidget(new CupertinoApp(home: new CustomScrollView(slivers:
        [
            new CupertinoSliverNavigationBar(
                largeTitle: new Text("Title"),
                backgroundColor: new Color(background),
                brightness: brightness),
        ])));
        ExpectSameStatusBarStyle(expected);
    }

    // Flutter: 'Nav bar uses theme defaults', 'Nav bar respects themes', 'Theme active color can be overridden'
    [Theory]
    [InlineData(Brightness.Light, null, 0xFF000000u)]
    [InlineData(Brightness.Dark, null, 0xFFFFFFFFu)]
    [InlineData(null, 0xFF001122u, 0xFF000000u)]
    public void NavBarRespectsThemes(Brightness? brightness, uint? primary, uint middleColor)
    {
        Color actionColor = primary is uint value
            ? new Color(value)
            : brightness == Brightness.Dark
                ? CupertinoColors.SystemBlue.DarkColor
                : CupertinoColors.SystemBlue.Color;
        var checkedIndexes = new List<int>();
        Widget ExpectStyles(Color color, int index) => new Builder(builder: context =>
        {
            TextStyle style = DefaultTextStyle.Of(context).Style;
            ColorMatchers.AssertSameColorAs(color, style.Color);
            Assert.Equal("CupertinoSystemText", style.FontFamily);
            Assert.Equal(17.0, style.FontSize);
            Assert.Equal(-0.41, style.LetterSpacing);
            checkedIndexes.Add(index);
            return new Container();
        });
        _tester.PumpWidget(new CupertinoApp(
            theme: new CupertinoThemeData(
                brightness: brightness,
                primaryColor: primary is uint primaryValue ? new Color(primaryValue) : null),
            home: new CupertinoNavigationBar(
                leading: new CupertinoButton(onPressed: () => { }, child: ExpectStyles(actionColor, 1)),
                middle: ExpectStyles(new Color(middleColor), 2),
                trailing: new CupertinoButton(onPressed: () => { }, child: ExpectStyles(actionColor, 3)))));
        Assert.Null(_tester.TakeException());
        Assert.Equal([1, 2, 3], checkedIndexes.Order());
    }

    // Flutter: 'Nav bar static components respect MediaQueryData'
    [Fact]
    public void StaticComponentsRespectMediaQueryData()
    {
        const double value = 10.0;
        Widget Item(string text) => new Builder(builder: context =>
        {
            Assert.Equal(Brightness.Dark, MediaQuery.PlatformBrightnessOf(context));
            Assert.Equal(value, MediaQuery.DevicePixelRatioOf(context));
            Assert.Equal(EdgeInsets.All(value), MediaQuery.ViewInsetsOf(context));
            return new CupertinoButton(onPressed: () => { }, child: new Text(text));
        });
        _tester.PumpWidget(new CupertinoApp(home: new MediaQuery(
            new MediaQueryData(
                DevicePixelRatio: value,
                ViewInsets: EdgeInsets.All(value),
                PlatformBrightness: Brightness.Dark),
            new CupertinoNavigationBar(leading: Item("leading"), middle: Item("middle"), trailing: Item("trailing")))));
        Assert.Null(_tester.TakeException());
        foreach (string text in new[] { "leading", "middle", "trailing" })
        {
            Finds.OneWidget(Find.Text(text));
        }
    }

    // Flutter: 'No slivers with no large titles'
    [Fact]
    public void StaticBarHasNoSlivers()
    {
        _tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(
            navigationBar: new CupertinoNavigationBar(middle: new Text("Title")),
            child: new Center())));
        Finds.Nothing(Find.ByType<SliverPersistentHeader>());
    }

    // Flutter: 'Media padding is applied to CupertinoSliverNavigationBar'
    [Fact]
    public void MediaPaddingIsAppliedToTheSliverBar()
    {
        var leadingKey = new LabeledGlobalKey<State>(null);
        var middleKey = new LabeledGlobalKey<State>(null);
        var trailingKey = new LabeledGlobalKey<State>(null);
        var titleKey = new LabeledGlobalKey<State>(null);
        _tester.PumpWidget(new CupertinoApp(home: new MediaQuery(
            new MediaQueryData(Padding: EdgeInsets.FromLTRB(20.0, 10.0, 40.0, 30.0)),
            new CupertinoPageScaffold(child: new CustomScrollView(slivers:
            [
                new CupertinoSliverNavigationBar(
                    leading: new Placeholder(key: leadingKey),
                    middle: new Placeholder(key: middleKey),
                    largeTitle: new Text("Large Title", key: titleKey),
                    trailing: new Placeholder(key: trailingKey)),
                Filler(),
            ])))));

        // Media padding applied to leading (T,L), middle (T), trailing (T, R).
        Assert.Equal(new Offset(16.0 + 20.0, 10.0), _tester.GetTopLeft(Find.ByKey(leadingKey)));
        Assert.Equal(10.0, _tester.GetRect(Find.ByKey(middleKey)).Top);
        Assert.Equal(new Offset(800.0 - 16.0 - 40.0, 10.0), _tester.GetTopRight(Find.ByKey(trailingKey)));

        // Top and left padding is applied to large title.
        Assert.Equal(new Offset(16.0 + 20.0, 54.0 + 10.0), _tester.GetTopLeft(Find.ByKey(titleKey)));
    }

    // Flutter: 'Large title nav bar scrolls'
    [Fact]
    public void LargeTitleNavBarScrolls()
    {
        SetWindowToPortrait();
        var scrollController = new ScrollController();
        PumpSlivers(scrollController, new CupertinoSliverNavigationBar(largeTitle: new Text("Title")), Filler());
        double[] Opacities() =>
        [
            .. _tester.ElementList(Find.Text("Title"))
                .OrderBy(element => ((RenderParagraph)element.RenderObject!).Text.Style!.FontSize)
                .Select(element => element.FindAncestorRenderObjectOfType<RenderAnimatedOpacity>()!.Opacity.Value),
        ];
        void ExpectToolbar()
        {
            Assert.Equal(0.0, _tester.GetTopLeft(Find.ByType<NavigationToolbar>()).Dy);
            Assert.Equal(44.0, _tester.GetSize(Find.ByType<NavigationToolbar>()).Height);
        }

        Finder clip = Find.WidgetWithText<ClipRect>("Title").First;
        ExpectToolbar();
        // Initially the smaller font title is invisible.
        Assert.Equal([0.0, 1.0], Opacities());
        // Check that the large font title is at the right place.
        Assert.Equal(44.0, _tester.GetTopLeft(clip).Dy);
        Assert.Equal(52.0, _tester.GetSize(clip).Height);

        scrollController.JumpTo(600.0);
        _tester.Pump(); // Once to trigger the opacity animation.
        _tester.Pump(Ms(300));
        Assert.Equal([1.0, 0.0], Opacities());
        // The persistent toolbar doesn't move or change size.
        ExpectToolbar();
        Assert.Equal(44.0, _tester.GetTopLeft(clip).Dy);
        // The OverflowBox is squished with the text in it.
        Assert.Equal(0.0, _tester.GetSize(clip).Height);
        scrollController.Dispose();
    }

    // Flutter: 'User specified middle is only visible when sliver is collapsed if alwaysShowMiddle is false'
    [Fact]
    public void MiddleIsOnlyVisibleWhenCollapsedIfAlwaysShowMiddleIsFalse()
    {
        SetWindowToPortrait();
        var scrollController = new ScrollController();
        PumpSlivers(
            scrollController,
            new CupertinoSliverNavigationBar(
                largeTitle: new Text("Large"),
                middle: new Text("Middle"),
                alwaysShowMiddle: false),
            Filler());
        Assert.Equal(0.0, OpacityOf(Find.Text("Middle")));
        scrollController.JumpTo(600.0);
        _tester.PumpAndSettle();
        Assert.Equal(1.0, OpacityOf(Find.Text("Middle")));
        scrollController.JumpTo(0.0);
        _tester.PumpAndSettle();
        Assert.Equal(0.0, OpacityOf(Find.Text("Middle")));
        scrollController.Dispose();
    }

    // Flutter: 'Small title can be overridden'
    [Fact]
    public void SmallTitleCanBeOverridden()
    {
        SetWindowToPortrait();
        var scrollController = new ScrollController();
        PumpSlivers(
            scrollController,
            new CupertinoSliverNavigationBar(middle: new Text("Different title"), largeTitle: new Text("Title")),
            Filler());
        Finds.OneWidget(Find.Text("Title"));
        Finds.OneWidget(Find.Text("Different title"));
        Assert.Equal(1.0, OpacityOf(Find.Text("Title")));
        // Overridden middle is not wrapped in an AnimatedOpacity.
        Assert.Null(_tester.Element(Find.Text("Different title"))
            .FindAncestorRenderObjectOfType<RenderAnimatedOpacity>());
        // Static part + extension - padding.
        Assert.Equal(44.0 + 52.0 - 8.0, _tester.GetBottomLeft(Find.Text("Title")).Dy, 1e-9);

        scrollController.JumpTo(600.0);
        _tester.Pump();
        _tester.Pump(Ms(300));
        Assert.Equal(0.0, OpacityOf(Find.Text("Title")));
        // Extension gone.
        Assert.Equal(44.0, _tester.GetBottomLeft(Find.Text("Title")).Dy, 1e-9);
        scrollController.Dispose();
    }

    // Flutter: 'Auto back/cancel button'
    [Fact]
    public void AutoBackAndCancelButton()
    {
        _tester.PumpWidget(new CupertinoApp(home: new CupertinoNavigationBar(middle: new Text("Home page"))));
        Finds.Nothing(Find.ByType<CupertinoButton>());
        Push(() => new CupertinoNavigationBar(middle: new Text("Page 2")));
        Finds.OneWidget(Find.ByType<CupertinoButton>());
        Finds.OneWidget(Find.Text(BackGlyph));

        Push(() => new CupertinoNavigationBar(middle: new Text("Dialog page")), fullscreenDialog: true);
        Finds.OneWidget(Find.WidgetWithText<CupertinoButton>("Cancel"));

        // Test popping goes back correctly.
        _tester.Tap(Find.Text("Cancel"));
        _tester.Pump();
        _tester.Pump(Ms(600));
        Finds.OneWidget(Find.Text("Page 2"));
        _tester.Tap(Find.Text(BackGlyph));
        _tester.Pump();
        _tester.Pump(Ms(600));
        Finds.OneWidget(Find.Text("Home page"));
    }

    // Flutter: 'Navigation bars in a CupertinoSheetRoute have no back button'
    [Fact]
    public void NavigationBarsInASheetHaveNoBackButton()
    {
        _tester.PumpWidget(new CupertinoApp(home: new CupertinoNavigationBar(middle: new Text("Home page"))));
        Widget[] pages =
        [
            new CupertinoPageScaffold(
                navigationBar: new CupertinoNavigationBar(middle: new Text("Page 2")),
                child: new Placeholder()),
            new CupertinoPageScaffold(child: new CustomScrollView(slivers:
            [
                new CupertinoSliverNavigationBar(largeTitle: new Text("Page 3")),
            ])),
        ];
        foreach (Widget page in pages)
        {
            _ = _tester.State<NavigatorState>(Find.ByType<Navigator>()).Push(
                new CupertinoSheetRoute<object?>(builder: _ => page));
            _tester.Pump();
            _tester.Pump(Ms(600));
            Finds.Nothing(Find.ByType<CupertinoButton>());
            Finds.Nothing(Find.Text(BackGlyph));
        }
    }

    // Flutter: 'Long back label turns into "back"'
    [Theory]
    [InlineData("012345678901", "012345678901")]
    [InlineData("0123456789012", "Back")]
    public void LongBackLabelTurnsIntoBack(string previousPageTitle, string label)
    {
        _tester.PumpWidget(new CupertinoApp(home: new Placeholder()));
        Push(() => new CupertinoPageScaffold(
            navigationBar: new CupertinoNavigationBar(previousPageTitle: previousPageTitle),
            child: new Placeholder()));
        Finds.OneWidget(Find.WidgetWithText<CupertinoButton>(label));
    }

    // Flutter: 'Border is displayed by default in sliver nav bar', '... not displayed when null ...',
    // 'Border can be overridden in sliver nav bar'
    [Fact]
    public void SliverBarBorder()
    {
        BoxDecoration Decoration() => (BoxDecoration)_tester.WidgetList<DecoratedBox>(Find.Descendant(
            of: Find.ByType<CupertinoSliverNavigationBar>(),
            matching: Find.ByType<DecoratedBox>()))[0].Decoration;
        PumpSlivers(new CupertinoSliverNavigationBar(largeTitle: new Text("Large Title")));
        Assert.NotNull(Decoration().Border);

        PumpSlivers(new CupertinoSliverNavigationBar(border: null, largeTitle: new Text("Large Title")));
        Assert.Null(Decoration().Border);

        PumpSlivers(new CupertinoSliverNavigationBar(
            border: new Border(bottom: new BorderSide(new Color(0xFFAABBCC), width: 0.0)),
            automaticBackgroundVisibility: false,
            largeTitle: new Text("Large Title")));
        var border = Assert.IsType<Border>(Decoration().Border);
        Assert.Equal(BorderSide.None, border.Top);
        Assert.Equal(new Color(0xFFAABBCC), border.Bottom.Color);
    }

    // Flutter: 'CupertinoSliverNavigationBar background is transparent if `automaticBackgroundVisibility` is true
    // and has no content scrolled under it', 'Nav bar background is always visible if ... is false'
    [Theory]
    [InlineData(true, 0.0, 0xFFFFFFFFu)]
    [InlineData(false, 1.0, 0xFFE5E5E5u)]
    public void SliverBarBackgroundFollowsAutomaticVisibility(bool automatic, double borderOpacity, uint background)
    {
        var scrollController = new ScrollController();
        _tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(
            backgroundColor: new Color(0xFFFFFFFF),
            child: new CustomScrollView(controller: scrollController, slivers:
            [
                new CupertinoSliverNavigationBar(
                    border: new Border(bottom: new BorderSide(new Color(0xFFAABBCC), width: 0.0)),
                    automaticBackgroundVisibility: automatic,
                    backgroundColor: new Color(0xFFE5E5E5),
                    largeTitle: new Text("Title")),
                Filler(),
            ]))));
        void Check(double opacity, uint color)
        {
            var decoration = (BoxDecoration)_tester.WidgetList<DecoratedBox>(Find.Descendant(
                of: Find.ByType<CupertinoSliverNavigationBar>(),
                matching: Find.ByType<DecoratedBox>()))[0].Decoration;
            Assert.Equal(opacity, decoration.Border!.Bottom.Color.Opacity, 1e-9);
            PaintAssert.Paints(
                _tester.RecordPaint(Find.ByType<CupertinoSliverNavigationBar>()),
                new PaintPattern().Rect(color: new Color(color)));
        }

        Check(borderOpacity, background);
        scrollController.JumpTo(400.0);
        _tester.Pump();
        Check(1.0, 0xFFE5E5E5);
        scrollController.Dispose();
    }

    // Flutter: 'CupertinoNavigationBarBackButton shows an error when manually added outside a route',
    // '... when placed in a route that cannot be popped'
    [DebugOnlyTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void BackButtonShowsAnErrorWhenItCannotPop(bool inRoute)
    {
        _tester.PumpWidget(inRoute
            ? new CupertinoApp(home: new CupertinoNavigationBarBackButton())
            : new CupertinoNavigationBarBackButton());
        var exception = Assert.IsType<AssertionError>(_tester.TakeException());
        Assert.Contains(
            "CupertinoNavigationBarBackButton should only be used in routes that can be popped",
            exception.ToString());
    }

    // Flutter: 'CupertinoNavigationBarBackButton with a custom onPressed callback can be placed anywhere'
    [Fact]
    public void BackButtonWithCustomOnPressedCanBePlacedAnywhere()
    {
        bool backPressed = false;
        _tester.PumpWidget(new CupertinoApp(home: new CupertinoNavigationBarBackButton(
            onPressed: () => backPressed = true)));
        Assert.Null(_tester.TakeException());
        Finds.OneWidget(Find.Text(BackGlyph));
        _tester.Tap(Find.ByType<CupertinoNavigationBarBackButton>());
        Assert.True(backPressed);
    }

    // Flutter: 'Manually inserted CupertinoNavigationBarBackButton still automatically show previous page title when
    // possible', 'CupertinoNavigationBarBackButton onPressed overrides default pop behavior'
    [Fact]
    public void ManualBackButtonShowsPreviousTitleAndOverridesPop()
    {
        bool backPressed = false;
        _tester.PumpWidget(new CupertinoApp(home: new Placeholder()));
        Push(
            () => new CupertinoPageScaffold(navigationBar: new CupertinoNavigationBar(), child: new Placeholder()),
            title: "An iPod");
        Push(
            () => new CupertinoPageScaffold(
                navigationBar: new CupertinoNavigationBar(
                    leading: new CupertinoNavigationBarBackButton(onPressed: () => backPressed = true)),
                child: new Placeholder()),
            title: "A Phone");
        Finds.OneWidget(Find.WidgetWithText<CupertinoButton>("An iPod"));
        _tester.Tap(Find.ByType<CupertinoNavigationBarBackButton>());
        _tester.Pump();
        _tester.Pump(Ms(600));

        // The second page is still on top and didn't pop.
        Finds.OneWidget(Find.Text("A Phone"));
        Assert.True(backPressed);
    }

    // Flutter: 'Nav bar contents text scale', 'Persistent nav bar text scaling clamps to upper bound',
    // 'Nav bar text scaling clamps to lower bounds'
    [Theory]
    [InlineData(1.18, 1.18, 1.0 + (0.18 / 3.0))]
    [InlineData(10.0, 1.235, 1.0 + (9.0 / 3.0))]
    [InlineData(0.5, 1.0, 0.9)]
    public void NavBarContentsTextScale(double scaleFactor, double persistentScale, double largeTitleScale)
    {
        SetWindowToPortrait();
        const double iconSize = 10.0;
        _tester.PumpWidget(new CupertinoApp(home: new Builder(builder: context =>
            MediaQuery.WithClampedTextScaling(
                minScaleFactor: scaleFactor,
                maxScaleFactor: scaleFactor,
                child: new CupertinoPageScaffold(child: new CustomScrollView(slivers:
                [
                    CupertinoSliverNavigationBar.Search(
                        largeTitle: new Text("Large Title"),
                        leading: new Text("leading"),
                        trailing: new Text("trailing"),
                        middle: new Text("middle"),
                        searchField: new CupertinoSearchTextField(
                            placeholder: "Search",
                            prefixIcon: new Icon(CupertinoIcons.Add),
                            suffixIcon: new Icon(CupertinoIcons.Xmark),
                            suffixMode: OverlayVisibilityMode.Always,
                            itemSize: iconSize)),
                    new SliverFillRemaining(),
                ]))))));
        IReadOnlyList<RichText> barItems = _tester.WidgetList<RichText>(Find.Descendant(
            of: Find.ByType<CupertinoSliverNavigationBar>(),
            matching: Find.ByType<RichText>()));
        void ExpectScale(string text, double scale) => Assert.Contains(
            barItems,
            item => item.Text.ToPlainText() == text && Math.Abs(item.TextScaler.Scale(1.0) - scale) < 1e-9);
        ExpectScale("Large Title", largeTitleScale);
        ExpectScale("Search", scaleFactor);
        foreach (string text in new[] { "leading", "middle", "trailing" })
        {
            ExpectScale(text, persistentScale);
        }

        foreach (IconData icon in new[] { CupertinoIcons.Add, CupertinoIcons.Xmark })
        {
            Size size = _tester.GetSize(Find.ByIcon(icon));
            Assert.Equal(scaleFactor * iconSize, size.Width, 1e-6);
            Assert.Equal(scaleFactor * iconSize, size.Height, 1e-6);
        }
    }

    // Flutter: 'Active search view cancel button does not text scale'
    [Fact]
    public void ActiveSearchViewCancelButtonDoesNotTextScale()
    {
        SetWindowToPortrait();
        _tester.PumpWidget(new CupertinoApp(home: MediaQuery.WithClampedTextScaling(
            minScaleFactor: 10.0,
            maxScaleFactor: 10.0,
            child: new CupertinoPageScaffold(child: new CustomScrollView(slivers:
            [
                CupertinoSliverNavigationBar.Search(
                    largeTitle: new Text("Large Title"),
                    searchField: new CupertinoSearchTextField()),
                new SliverFillRemaining(),
            ])))));
        _tester.Tap(Find.ByType<CupertinoSearchTextField>());
        _tester.PumpAndSettle();
        IReadOnlyList<RichText> barItems = _tester.WidgetList<RichText>(Find.Descendant(
            of: Find.ByType<CupertinoSliverNavigationBar>(),
            matching: Find.ByType<RichText>()));
        Assert.Contains(barItems, item => item.Text.ToPlainText() == "Search" && item.TextScaler.Scale(1.0) == 10.0);
        Assert.Contains(barItems, item => item.Text.ToPlainText() == "Cancel" && item.TextScaler.Scale(1.0) == 1.0);
    }

    // Flutter: 'CupertinoSliverNavigationBar stretches upon over-scroll and bounces back once over-scroll ends',
    // 'CupertinoSliverNavigationBar does not stretch upon over-scroll if stretch parameter is false'
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SliverBarStretchesUponOverScroll(bool stretch)
    {
        var trailing = new Text("Bar Button");
        var title = new Text("Large Title");
        SetWindowToPortrait();
        PumpSlivers(
            new CupertinoSliverNavigationBar(trailing: trailing, largeTitle: title, stretch: stretch),
            Filler());
        double Distance() => Math.Abs(
            _tester.GetTopLeft(Find.ByWidget(trailing).First).Dy - _tester.GetTopLeft(Find.ByWidget(title).First).Dy);
        double initial = Distance();
        _tester.Drag(Find.ByType<Scrollable>(), new Offset(0.0, 150.0));
        _tester.Pump();
        if (stretch)
        {
            Assert.True(Distance() > initial);
        }
        else
        {
            Assert.Equal(initial, Distance(), 1e-9);
        }

        _tester.PumpAndSettle();
        Assert.Equal(initial, Distance(), 1e-9);
    }

    // Flutter: 'CupertinoSliverNavigationBar magnifies upon over-scroll and shrinks back once over-scroll ends',
    // 'CupertinoSliverNavigationBar large title text does not get clipped when magnified'
    [Fact]
    public void LargeTitleMagnifiesUponOverScroll()
    {
        SetWindowToPortrait();
        var title = new Text("Large Title");
        PumpSlivers(new CupertinoSliverNavigationBar(largeTitle: title, stretch: true), Filler());
        Finder finder = Find.ByWidget(title).First;
        double initialHeight = HeightOf(finder);
        _tester.Drag(Find.ByType<Scrollable>(), new Offset(0.0, 150.0));
        _tester.Pump();
        Assert.True(HeightOf(finder) > initialHeight);
        _tester.PumpAndSettle();
        Assert.Equal(initialHeight, HeightOf(finder), 1e-9);

        var longTitle = new Text("Very very very long large title");
        PumpSlivers(new CupertinoSliverNavigationBar(largeTitle: longTitle, stretch: true), Filler());
        finder = Find.ByWidget(longTitle).First;
        double Width() => _tester.GetBottomRight(finder).Dx - _tester.GetBottomLeft(finder).Dx;
        double initialWidth = Width();
        _tester.Drag(Find.ByType<Scrollable>(), new Offset(0.0, 150.0));
        _tester.Pump();
        Assert.Equal(initialWidth, Width(), 1e-9);
        _tester.PumpAndSettle();
    }

    // Flutter: 'CupertinoSliverNavigationBar large title can be hit tested when magnified'
    [Fact]
    public void MagnifiedLargeTitleCanBeHitTested()
    {
        SetWindowToPortrait();
        int taps = 0;
        var scrollController = new ScrollController();
        PumpSlivers(
            scrollController,
            new CupertinoSliverNavigationBar(
                largeTitle: new GestureDetector(onTap: () => taps += 1, child: new Text("Large title")),
                stretch: true),
            Filler());
        _tester.Drag(Find.ByType<Scrollable>(), new Offset(0.0, 250.0));
        // Hold position of the scroll view, so the Scrollable unblocks the hit-testing.
        scrollController.Position.Hold(() => { });
        _tester.PumpAndSettle();
        Finder title = Find.Text("Large title").First;
        _tester.TapAt(_tester.GetBottomRight(title) - new Offset(1.0, 1.0));
        _tester.Pump();
        Assert.Equal(1, taps);
        scrollController.Dispose();
    }

    // Flutter: 'Null NavigationBar border transition'
    [Fact]
    public void NullBorderTransition()
    {
        static Widget Page(string title) => new CupertinoPageScaffold(
            navigationBar: new CupertinoNavigationBar(border: null, middle: new Text(title)),
            child: new Placeholder());
        _tester.PumpWidget(new CupertinoApp(home: Page("Page 1")));
        Push(() => Page("Page 2"));
        Finds.Nothing(Find.Text("Page 1"));
        Finds.OneWidget(Find.Text("Page 2"));
        _tester.Tap(Find.Text(BackGlyph));
        _tester.Pump();
        _tester.Pump(Ms(600));
        Finds.OneWidget(Find.Text("Page 1"));
        Finds.Nothing(Find.Text("Page 2"));
    }

    // Flutter: 'NavigationBarBottomMode.automatic mode for bottom', 'NavigationBarBottomMode.always mode for bottom'
    [Theory]
    [InlineData(NavigationBarBottomMode.Automatic)]
    [InlineData(NavigationBarBottomMode.Always)]
    public void BottomModeControlsTheBottomWhileScrolling(NavigationBarBottomMode mode)
    {
        const double persistentHeight = 44.0;
        const double bottomHeight = 10.0;
        var controller = new ScrollController();
        SetWindowToPortrait();
        PumpSlivers(
            controller,
            new CupertinoSliverNavigationBar(
                largeTitle: new Text("Large title"),
                bottom: Bottom(bottomHeight),
                bottomMode: mode),
            Filler());
        Finder largeTitle = Find.Ancestor(of: Find.Text("Large title").First, matching: Find.ByType<Padding>()).First;
        Finder bottom = Find.ByType<Placeholder>();
        Assert.Equal(persistentHeight, _tester.GetTopLeft(largeTitle).Dy);
        Assert.Equal(persistentHeight + 44.0, _tester.GetBottomLeft(largeTitle).Dy);
        Assert.Equal(96.0, _tester.GetTopLeft(bottom).Dy);
        Assert.Equal(96.0 + bottomHeight, _tester.GetBottomLeft(bottom).Dy);
        if (mode == NavigationBarBottomMode.Automatic)
        {
            // Scroll the bottom out of view; the large title is still fully extended.
            controller.JumpTo(bottomHeight);
            _tester.Pump();
            Assert.Equal(persistentHeight + 44.0, _tester.GetBottomLeft(largeTitle).Dy);
            Assert.Equal(0.0, HeightOf(bottom));
        }

        _tester.Fling(Find.ByType<CustomScrollView>(), new Offset(0.0, -400.0), 10.0);
        _tester.Pump();
        Assert.Equal(0.0, _tester.GetBottomLeft(largeTitle).Dy - _tester.GetTopLeft(bottom).Dy);
        Assert.Equal(mode == NavigationBarBottomMode.Always ? bottomHeight : 0.0, HeightOf(bottom));
        controller.Dispose();
    }

    // Flutter: 'Overscroll when stretched does not resize bottom in automatic mode'
    [Fact]
    public void StretchedOverscrollDoesNotResizeBottom()
    {
        SetWindowToPortrait();
        PumpSlivers(
            new CupertinoSliverNavigationBar(
                stretch: true,
                largeTitle: new Text("Large title"),
                bottom: Bottom(10.0),
                bottomMode: NavigationBarBottomMode.Automatic),
            Filler());
        Finder bottom = Find.ByType<Placeholder>();
        Assert.Equal(96.0, _tester.GetTopLeft(bottom).Dy);
        Assert.Equal(10.0, HeightOf(bottom), 1e-9);
        _tester.Fling(Find.ByType<CustomScrollView>(), new Offset(0.0, 50.0), 10.0);
        _tester.Pump();
        Assert.True(_tester.GetTopLeft(bottom).Dy > 96.0);
        Assert.Equal(10.0, HeightOf(bottom), 1e-9);
        _tester.PumpAndSettle();
    }

    // Flutter: 'Large title snaps up to persistent nav bar when partially scrolled over halfway up', 'Large title
    // snaps back to extended height when partially scrolled halfway up or less', 'Large title and bottom snap
    // up/down ... in automatic/always mode'. Each step is a drag distance, the snapped offset and the middle opacity.
    [Theory]
    [InlineData(null, 0.0, new[] { 27.0, 52.0, 1.0 })]
    [InlineData(null, 0.0, new[] { 26.0, 0.0, 0.0 })]
    [InlineData(NavigationBarBottomMode.Automatic, 100.0, new[] { 51.0, 100.0, 0.0, 27.0, 152.0, 1.0 })]
    [InlineData(NavigationBarBottomMode.Automatic, 100.0, new[] { 50.0, 0.0, 0.0, 126.0, 100.0, 0.0 })]
    [InlineData(NavigationBarBottomMode.Always, 100.0, new[] { 27.0, 52.0, 1.0, 51.0, 103.0, 1.0 })]
    [InlineData(NavigationBarBottomMode.Always, 100.0, new[] { 26.0, 0.0, 0.0 })]
    public void LargeTitleAndBottomSnap(NavigationBarBottomMode? mode, double bottomHeight, double[] steps)
    {
        var scrollController = new ScrollController();
        SetWindowToPortrait();
        _tester.PumpWidget(new CupertinoApp(home: new CustomScrollView(controller: scrollController, slivers:
        [
            new CupertinoSliverNavigationBar(
                largeTitle: new Text("Large title"),
                middle: new Text("middle"),
                alwaysShowMiddle: false,
                bottom: mode == null ? null : Bottom(bottomHeight),
                bottomMode: mode),
            FillRemaining(),
        ])));
        Assert.Equal(0.0, OpacityOf(Find.Text("middle")));
        Assert.Equal(0.0, scrollController.Offset);
        for (int i = 0; i < steps.Length; i += 3)
        {
            ScrollUpBy(steps[i]);
            Assert.Equal(steps[i + 1], scrollController.Position.Pixels, 1e-6);
            Assert.Equal(steps[i + 2], OpacityOf(Find.Text("middle")));
            if (mode != null)
            {
                Assert.Equal(
                    mode == NavigationBarBottomMode.Always || steps[i + 1] == 0.0 ? bottomHeight : 0.0,
                    HeightOf(Find.ByType<Placeholder>()),
                    1e-6);
            }
        }

        scrollController.Dispose();
    }

    // Flutter: 'CupertinoNavigationBar with bottom widget', '... has correct height', '.large has correct height',
    // '.large with bottom widget has correct height'
    [Theory]
    [InlineData(false, 0.0, 44.0)]
    [InlineData(false, 20.0, 64.0)]
    [InlineData(true, 0.0, 96.0)]
    [InlineData(true, 20.0, 116.0)]
    public void StaticBarHasCorrectHeight(bool large, double bottomHeight, double height)
    {
        PreferredSize? bottom = bottomHeight == 0.0 ? null : Bottom(bottomHeight);
        CupertinoNavigationBar navBar = large
            ? CupertinoNavigationBar.Large(largeTitle: new Text("Large Title"), bottom: bottom)
            : new CupertinoNavigationBar(middle: new Text("Middle"), bottom: bottom);
        _tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(
            navigationBar: navBar,
            child: new Container())));
        Assert.Equal(height, navBar.PreferredSize.Height);
        Assert.Equal(height, _tester.GetSize(Find.ByType<CupertinoNavigationBar>()).Height);
        Column column = _tester.Widget<Column>(Find.Descendant(
            of: Find.ByType<CupertinoNavigationBar>(),
            matching: Find.ByType<Column>()));
        Assert.Equal(1 + (large ? 1 : 0) + (bottom == null ? 0 : 1), column.Children.Count);
        if (bottom != null)
        {
            Finds.OneWidget(Find.Descendant(
                of: Find.ByWidget(column.Children[^1]),
                matching: Find.ByType<Placeholder>()));
        }
    }

    // Flutter: 'CupertinoSliverNavigationBar.search field collapses nav bar on tap'
    [Fact]
    public void SearchFieldCollapsesTheNavBarOnTap()
    {
        SetWindowToPortrait();
        int leadingTaps = 0;
        _tester.PumpWidget(new CupertinoApp(home: new CustomScrollView(slivers:
        [
            CupertinoSliverNavigationBar.Search(
                leading: new Icon(CupertinoIcons.Person2),
                trailing: new Icon(CupertinoIcons.AddCircled),
                largeTitle: new Text("Large title"),
                middle: new GestureDetector(onTap: () => leadingTaps += 1, child: new Text("middle")),
                searchField: new CupertinoSearchTextField()),
            FillRemaining(),
        ])));
        Finder largeTitle = Find.Ancestor(of: Find.Text("Large title").First, matching: Find.ByType<Padding>()).First;
        Finder middle = Find.Ancestor(of: Find.Text("middle").First, matching: Find.ByType<Padding>()).First;
        void ExpectExpanded()
        {
            Finds.OneWidget(Find.ByIcon(CupertinoIcons.Person2));
            Finds.OneWidget(Find.ByIcon(CupertinoIcons.AddCircled));
            Finds.OneWidget(largeTitle);
            Finds.OneWidget(middle);
            Finds.OneWidget(Find.ByType<CupertinoSearchTextField>());
            // A decoy 'Cancel' button used in the animation.
            Finds.OneWidget(Find.WidgetWithText<CupertinoButton>("Cancel"));
        }

        ExpectExpanded();
        _tester.Tap(Find.Text("middle"));
        Assert.Equal(1, leadingTaps);

        // Tap the search field.
        _tester.Tap(Find.ByType<CupertinoSearchTextField>());
        _tester.Pump();
        _tester.Pump(Ms(300.001));

        // After tapping, the leading and trailing widgets are removed from the widget tree, the large title is
        // collapsed, and middle is hidden underneath the navigation bar.
        Finds.Nothing(Find.ByIcon(CupertinoIcons.Person2));
        Finds.Nothing(Find.ByIcon(CupertinoIcons.AddCircled));
        Assert.Equal(0.0, _tester.GetBottomRight(largeTitle).Dy, 1e-9);
        // Search field and 'Cancel' button.
        Finds.OneWidget(Find.ByType<CupertinoSearchTextField>());
        Finds.OneWidget(Find.WidgetWithText<CupertinoButton>("Cancel"));

        // Tap the 'Cancel' button to exit the search view.
        _tester.Tap(Find.WidgetWithText<CupertinoButton>("Cancel"));
        _tester.Pump();
        _tester.Pump(Ms(300.001));
        ExpectExpanded();
        _tester.Tap(Find.Text("middle"));
        Assert.Equal(2, leadingTaps);
    }

    // Flutter: 'onSearchableBottomTap callback'
    [Fact]
    public void OnSearchableBottomTapCallback()
    {
        SetWindowToPortrait();
        bool isSearchActive = false;
        string text = "";
        _tester.PumpWidget(new CupertinoApp(home: new StatefulBuilder((_, setState) => new CustomScrollView(slivers:
        [
            CupertinoSliverNavigationBar.Search(
                searchField: new CupertinoSearchTextField(
                    onChanged: value => setState(() => text = "The text has changed to: " + value)),
                onSearchableBottomTap: value => setState(() => isSearchActive = value),
                largeTitle: new Text("Large title"),
                middle: new Text("middle"),
                bottomMode: NavigationBarBottomMode.Always),
            new SliverFillRemaining(child: new Text(isSearchActive ? "active " + text : "inactive")),
        ]))));
        Finds.OneWidget(Find.Text("Large title"));
        Finds.OneWidget(Find.Text("middle"));
        Finds.OneWidget(Find.WidgetWithText<CupertinoSearchTextField>("Search"));
        Finds.OneWidget(Find.Text("inactive"));

        // Tap the search field.
        _tester.Tap(Find.WidgetWithText<CupertinoSearchTextField>("Search"));
        _tester.PumpAndSettle();
        Assert.True(isSearchActive);
        Finds.OneWidget(Find.WidgetWithText<CupertinoSearchTextField>("Search"));
        Finds.OneWidget(Find.WidgetWithText<CupertinoButton>("Cancel"));
        Finds.OneWidget(Find.Text("active "));
        _tester.EnterText(Find.WidgetWithText<CupertinoSearchTextField>("Search"), "aaa");
        _tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("active The text has changed to: aaa"));
    }

    // Flutter: 'CupertinoSliverNavigationBar.search large title and cancel buttons fade during search animation'
    [Fact]
    public void LargeTitleAndCancelButtonsFadeDuringTheSearchAnimation()
    {
        SetWindowToPortrait();
        _tester.PumpWidget(new CupertinoApp(home: new CustomScrollView(slivers:
        [
            CupertinoSliverNavigationBar.Search(
                largeTitle: new Text("Large title"),
                middle: new Text("Middle"),
                searchField: new CupertinoSearchTextField()),
            FillRemaining(),
        ])));
        RenderAnimatedOpacity largeTitleOpacity = _tester.Element(Find.Text("Large title"))
            .FindAncestorRenderObjectOfType<RenderAnimatedOpacity>()!;
        // The opacity of the decoy 'Cancel' button, which is always semi-transparent.
        RenderOpacity decoyCancelOpacity = _tester.Element(Find.WidgetWithText<CupertinoButton>("Cancel"))
            .FindAncestorRenderObjectOfType<RenderOpacity>()!;
        Assert.Equal(1.0, largeTitleOpacity.Opacity.Value);
        Assert.Equal(0.4, decoyCancelOpacity.Opacity);

        _tester.Tap(Find.WidgetWithText<CupertinoSearchTextField>("Search"));
        _tester.Pump();
        _tester.Pump(Ms(50));
        // During the inactive-to-active search animation, the large title fades out and the 'Cancel' button
        // remains at a constant semi-transparent value.
        Assert.InRange(largeTitleOpacity.Opacity.Value, 0.001, 0.999);
        Assert.Equal(0.4, decoyCancelOpacity.Opacity);
        _tester.Pump(Ms(300));
        Assert.Equal(0.0, largeTitleOpacity.Opacity.Value);

        RenderAnimatedOpacity cancelOpacity = _tester.Element(Find.WidgetWithText<CupertinoButton>("Cancel"))
            .FindAncestorRenderObjectOfType<RenderAnimatedOpacity>()!;
        Assert.Equal(1.0, cancelOpacity.Opacity.Value);
        _tester.Tap(Find.WidgetWithText<CupertinoButton>("Cancel"));
        _tester.Pump();
        _tester.Pump(Ms(50));
        // During the active-to-inactive search animation, the large title fades in and the 'Cancel' button fades out.
        Assert.InRange(largeTitleOpacity.Opacity.Value, 0.001, 0.999);
        Assert.InRange(cancelOpacity.Opacity.Value, 0.001, 0.999);
        _tester.Pump(Ms(300));
        Assert.Equal(1.0, largeTitleOpacity.Opacity.Value);
        Assert.Equal(0.0, cancelOpacity.Opacity.Value);
    }

    // Flutter: 'Large title is hidden if middle is provided in landscape mode', 'Large title is shown in middle
    // position in landscape mode'
    [Theory]
    [InlineData("Middle", 0)]
    [InlineData(null, 1)]
    public void LandscapeShowsMiddleOrLargeTitle(string? middle, int largeTitles)
    {
        _tester.PumpWidget(new CupertinoApp(home: new CustomScrollView(slivers:
        [
            CupertinoSliverNavigationBar.Search(
                largeTitle: new Text("Large title"),
                middle: middle == null ? null : new Text(middle),
                searchField: new CupertinoSearchTextField()),
            FillRemaining(),
        ])));
        Finds.NWidgets(Find.Text("Large title"), largeTitles);
        Finds.NWidgets(Find.Text("Middle"), 1 - largeTitles);
        Finds.OneWidget(Find.ByType<CupertinoSearchTextField>());
    }

    // Flutter: 'CupertinoSliverNavigationBar does not enter infinite animation loop when target exceeds
    // maxScrollExtent and prevents buttons from being tapped'
    [Fact]
    public void DoesNotLoopWhenTheSnapTargetExceedsMaxScrollExtent()
    {
        _tester.View.DevicePixelRatio = 1.0;
        SetWindowToPortrait(402.0, 874.0);
        int count = 0;
        _tester.PumpWidget(new CupertinoApp(home: new CustomScrollView(slivers:
        [
            new CupertinoSliverNavigationBar(largeTitle: new Text("Large Title")),
            new SliverToBoxAdapter(child: new SizedBox(
                height: 805.0,
                child: new Center(child: new CupertinoButton(
                    child: new Text("Press me!"),
                    onPressed: () => count += 1)))),
        ])));
        _tester.PumpAndSettle();
        _tester.Tap(Find.WidgetWithText<CupertinoButton>("Press me!"));
        _tester.Pump();
        Assert.Equal(1, count);

        // Scroll to just past the midpoint of the large title.
        ScrollUpBy((LargeTitleHeight / 2) + 1);
        _tester.Tap(Find.WidgetWithText<CupertinoButton>("Press me!"));
        _tester.Pump();
        Assert.Equal(2, count);
    }

    // Flutter: 'Sliver nav bar middle can be updated'
    [Fact]
    public void SliverNavBarMiddleCanBeUpdated()
    {
        SetWindowToPortrait();
        foreach (string middle in new[] { "First", "Second" })
        {
            _tester.PumpWidget(new CupertinoApp(home: new CustomScrollView(slivers:
            [
                new CupertinoSliverNavigationBar(largeTitle: new Text("Large title"), middle: new Text(middle)),
                FillRemaining(),
            ])));
            Finds.OneWidget(Find.Text(middle));
            Finds.NWidgets(Find.Text("First"), middle == "First" ? 1 : 0);
        }
    }

    // Flutter: 'CupertinoNavigationBar does not crash at zero area'
    [Fact]
    public void DoesNotCrashAtZeroArea()
    {
        _tester.PumpWidget(new CupertinoApp(home: new Center(
            child: SizedBox.Shrink(child: new CupertinoNavigationBar()))));
        Assert.Equal(Size.Zero, _tester.GetSize(Find.ByType<CupertinoNavigationBar>()));
        Assert.Null(_tester.TakeException());
    }

    // Unlike CupertinoNavigationBar, Dart's sliver bar has no heroTag assertion.
    [Fact]
    public void SliverBarAcceptsACustomHeroTag()
    {
        PumpSlivers(new CupertinoSliverNavigationBar(largeTitle: new Text("Title"), heroTag: "tag"), Filler());
        Assert.Equal("tag", _tester.Widget<Hero>(Find.ByType<Hero>()).Tag);
    }
}
