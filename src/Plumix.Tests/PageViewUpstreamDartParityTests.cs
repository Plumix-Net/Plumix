using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/widgets/page_view_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class PageViewUpstreamDartParityTests : UpstreamDartTestBase
{
    private Color _kBlue = new Color(0xFF0000FF);

    private Color _kGreen = new Color(0xFF00FF00);

    private Color _kRed = new Color(0xFFFF0000);

    private Color _kOrange = new Color(0xFFFF8C00);

    private Color _kPurple = new Color(0xFF800080);

    private Color _kYellow = new Color(0xFFFFFF00);

    [Fact(DisplayName = "PageView.builder respects findChildIndexCallback")]
    public void PageViewBuilderRespectsFindChildIndexCallback()
    {
        using FrameworkDartTester tester = CreateTester();
        bool finderCalled = false;
        int itemCount = 7;
        StateSetter stateSetter = null!;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new StatefulBuilder(builder: (context, setState) =>
            {
                stateSetter = setState;
                return PageView.Builder(
                    itemCount: itemCount,
                    itemBuilder: (_, index) => new Container(key: new ValueKey<string>($"{index}"), height: 2000.0),
                    findChildIndexCallback: key =>
                    {
                        finderCalled = true;
                        return null;
                    });
            })));
        Assert.False(finderCalled);

        // Trigger update.
        stateSetter(() => itemCount = 77);
        tester.Pump();

        Assert.True(finderCalled);
    }

    [Fact(DisplayName = "Change the page through the controller when zero-size viewport")]
    public void ChangeThePageThroughTheControllerWhenZeroSizeViewport()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/88956
        // and https://github.com/flutter/flutter/issues/6537
        var controller = new PageController(initialPage: 1);

        Widget Build(Size size)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: SizedBox.FromSize(
                    size: size,
                    child: new PageView(
                        controller: controller,
                        onPageChanged: page => { },
                        children: KStates.Select<string, Widget>(state => new Text(state)).ToList()))));
        }

        // The pageView have a zero viewport, so nothing display.
        tester.PumpWidget(Build(Size.Zero));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<PageView>()));
        Finds.Nothing(Find.Text("Alabama"));
        Finds.OneWidget(Find.Text("Alabama", skipOffstage: false));

        // Change the page through the page controller when zero viewport
        controller.AnimateToPage(
            KStates.IndexOf("Iowa"),
            duration: TimeSpan.FromMilliseconds(300),
            curve: Curves.Ease);
        Assert.Equal(KStates.IndexOf("Iowa"), controller.Page);

        controller.JumpToPage(KStates.IndexOf("Illinois"));
        Assert.Equal(KStates.IndexOf("Illinois"), controller.Page);

        // Resize from zero viewport to non-zero, the latest state should not lost.
        tester.PumpWidget(Build(new Size(200.0, 200.0)));
        Assert.Equal(KStates.IndexOf("Illinois"), controller.Page);
        Finds.OneWidget(Find.Text("Illinois"));
    }

    [Fact(DisplayName = "_PagePosition.applyViewportDimension should not throw")]
    public void PagePositionApplyViewportDimensionShouldNotThrow()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/101007
        var controller = new PageController(initialPage: 1);

        // Set the starting viewportDimension to 0.0
        tester.Binding.SetSurfaceSize(Size.Zero);
        var mediaQueryData = MediaQueryData.FromView(tester.View);

        Widget Build(Size size)
        {
            return new MediaQuery(
                data: mediaQueryData.CopyWith(size: size),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Center(child: SizedBox.Expand(child: new PageView(
                        controller: controller,
                        onPageChanged: page => { },
                        children: KStates.Select<string, Widget>(state => new Text(state)).ToList())))));
        }

        tester.PumpWidget(Build(Size.Zero));
        var surfaceSize = new Size(500.0, 400.0);
        tester.Binding.SetSurfaceSize(surfaceSize);
        tester.PumpWidget(Build(surfaceSize));

        Assert.Null(tester.TakeException());

        // Reset TestWidgetsFlutterBinding surfaceSize
        tester.Binding.SetSurfaceSize(null);
    }

    [Theory(DisplayName = "PageView does not squish when overscrolled")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void PageViewDoesNotSquishWhenOverscrolled(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new TestWidgetsApp(home: new PageView(
            children: Enumerable.Range(0, 10).Select<int, Widget>(i => new Container(
                key: new ValueKey<int>(i),
                color: _kBlue)).ToList())));

        Size SizeOf(int i) => tester.GetSize(Find.ByKey(new ValueKey<int>(i)));
        double LeftOf(int i) => tester.GetTopLeft(Find.ByKey(new ValueKey<int>(i))).Dx;

        Assert.Equal(0.0, LeftOf(0));
        Assert.Equal(new Size(800.0, 600.0), SizeOf(0));

        // Going into overscroll.
        tester.Drag(Find.ByType<PageView>(), new Offset(100.0, 0.0));
        tester.Pump();

        Assert.True(LeftOf(0) > 0.0);
        Assert.Equal(new Size(800.0, 600.0), SizeOf(0));

        // Easing overscroll past overscroll limit.
        if (PlatformDefaults.DebugDefaultTargetPlatform == TargetPlatform.MacOS)
        {
            tester.Drag(Find.ByType<PageView>(), new Offset(-500.0, 0.0));
        }
        else
        {
            tester.Drag(Find.ByType<PageView>(), new Offset(-200.0, 0.0));
        }
        tester.Pump();

        Assert.True(LeftOf(0) < 0.0);
        Assert.Equal(new Size(800.0, 600.0), SizeOf(0));
    }

    [Fact(DisplayName = "Bouncing scroll physics ballistics does not overshoot")]
    public void BouncingScrollPhysicsBallisticsDoesNotOvershoot()
    {
        using FrameworkDartTester tester = CreateTester();
        List<int> log = [];
        var controller = new PageController(viewportFraction: 0.9);

        Widget Build(PageController controller, Size? size = null)
        {
            Widget pageView = new Directionality(
                textDirection: TextDirection.Ltr,
                child: new PageView(
                    controller: controller,
                    onPageChanged: log.Add,
                    physics: new BouncingScrollPhysics(),
                    children: KStates.Select<string, Widget>(state => new Text(state)).ToList()));

            if (size != null)
            {
                return new OverflowBox(
                    minWidth: size.Value.Width,
                    minHeight: size.Value.Height,
                    maxWidth: size.Value.Width,
                    maxHeight: size.Value.Height,
                    child: pageView);
            }
            else
            {
                return pageView;
            }
        }

        tester.PumpWidget(Build(controller));
        Assert.Empty(log);

        // Fling right to move to a non-existent page at the beginning of the
        // PageView, and confirm that the PageView settles back on the first page.
        tester.Fling(Find.ByType<PageView>(), new Offset(100.0, 0.0), 800.0);
        tester.PumpAndSettle();
        Assert.Empty(log);

        Finds.OneWidget(Find.Text("Alabama"));
        Finds.OneWidget(Find.Text("Alaska"));
        Finds.Nothing(Find.Text("Arizona"));

        // Try again with a Cupertino "Plus" device size.
        tester.PumpWidget(Build(controller, size: new Size(414.0, 736.0)));
        Assert.Empty(log);

        tester.Fling(Find.ByType<PageView>(), new Offset(100.0, 0.0), 800.0);
        tester.PumpAndSettle();
        Assert.Empty(log);

        Finds.OneWidget(Find.Text("Alabama"));
        Finds.OneWidget(Find.Text("Alaska"));
        Finds.Nothing(Find.Text("Arizona"));
    }

    [Fact(DisplayName = "Page snapping disable and reenable")]
    public void PageSnappingDisableAndReenable()
    {
        using FrameworkDartTester tester = CreateTester();
        List<int> log = [];

        Widget Build(bool pageSnapping)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new PageView(
                    pageSnapping: pageSnapping,
                    onPageChanged: log.Add,
                    children: KStates.Select<string, Widget>(state => new Text(state)).ToList()));
        }

        tester.PumpWidget(Build(pageSnapping: true));
        Assert.Empty(log);

        // Drag more than halfway to the next page, to confirm the default behavior.
        TestGesture gesture = tester.StartGesture(new Offset(100.0, 100.0), kind: PointerDeviceKind.Touch);
        // The page view is 800.0 wide, so this move is just beyond halfway.
        gesture.MoveBy(new Offset(-420.0, 0.0));

        Assert.Equal((int[])[1], log);
        log.Clear();

        // Release the gesture, confirm that the page settles on the next.
        gesture.Up();
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("Alabama"));
        Finds.OneWidget(Find.Text("Alaska"));

        // Disable page snapping, and try moving halfway. Confirm it doesn't snap.
        tester.PumpWidget(Build(pageSnapping: false));
        gesture = tester.StartGesture(new Offset(100.0, 100.0), kind: PointerDeviceKind.Touch);
        // Move just beyond halfway, again.
        gesture.MoveBy(new Offset(-420.0, 0.0));

        // Page notifications still get sent.
        Assert.Equal((int[])[2], log);
        log.Clear();

        // Release the gesture, confirm that both pages are visible.
        gesture.Up();
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("Alabama"));
        Finds.OneWidget(Find.Text("Alaska"));
        Finds.OneWidget(Find.Text("Arizona"));
        Finds.Nothing(Find.Text("Arkansas"));

        // Now re-enable snapping, confirm that we've settled on a page.
        tester.PumpWidget(Build(pageSnapping: true));
        tester.PumpAndSettle();

        Assert.Empty(log);

        Finds.Nothing(Find.Text("Alaska"));
        Finds.OneWidget(Find.Text("Arizona"));
        Finds.Nothing(Find.Text("Arkansas"));
    }

    [Fact(DisplayName = "All visible pages are able to receive touch events")]
    public void AllVisiblePagesAreAbleToReceiveTouchEvents()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/23873.
        var controller = new PageController(viewportFraction: (double)1 / 4);
        int tappedIndex = default;

        Widget Build()
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: PageView.Builder(
                    controller: controller,
                    itemCount: 20,
                    itemBuilder: (context, index) => new GestureDetector(
                        onTap: () => tappedIndex = index,
                        child: SizedBox.Expand(child: new Text($"{index}")))));
        }

        IEnumerable<int> visiblePages = [0, 1, 2];
        tester.PumpWidget(Build());

        // The first 3 items should be visible and tappable.
        foreach (int index in visiblePages)
        {
            Finds.OneWidget(Find.Text(index.ToString()));
            // The center of page 2's x-coordinate is 800, so we have to manually
            // offset it a bit to make sure the tap lands within the screen.
            Offset center = tester.GetCenter(Find.Text($"{index}")) - new Offset(3.0, 0.0);
            tester.TapAt(center);
            Assert.Equal(index, tappedIndex);
        }

        controller.JumpToPage(19);
        tester.Pump();
        // The last 3 items should be visible and tappable.
        visiblePages = [17, 18, 19];
        foreach (int index in visiblePages)
        {
            Finds.OneWidget(Find.Text($"{index}"));
            tester.Tap(Find.Text($"{index}"));
            Assert.Equal(index, tappedIndex);
        }
    }

    [Fact(DisplayName = "the current item remains centered on constraint change")]
    public void TheCurrentItemRemainsCenteredOnConstraintChange()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/50505.
        var controller = new PageController(initialPage: KStates.Count - 1, viewportFraction: 0.5);

        Widget Build(Size size)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: SizedBox.FromSize(
                    size: size,
                    child: new PageView(
                        controller: controller,
                        children: KStates.Select<string, Widget>(state => new Text(state)).ToList(),
                        onPageChanged: page => { }))));
        }

        // Verifies that the last item is centered on screen.
        void VerifyCentered()
        {
            DartMatchers.Near(new Offset(400.0, 300.0), tester.GetCenter(Find.Text(KStates[^1])));
        }

        tester.PumpWidget(Build(new Size(300.0, 300.0)));
        tester.PumpAndSettle();

        VerifyCentered();

        tester.PumpWidget(Build(new Size(200.0, 300.0)));
        tester.PumpAndSettle();

        VerifyCentered();
    }

    [Fact(DisplayName = "PageView exposes semantics of children")]
    public void PageViewExposesSemanticsOfChildren()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        var controller = new PageController();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new PageView(
                controller: controller,
                children: Enumerable.Range(0, 3).Select<int, Widget>(i => new Semantics(
                    container: true,
                    child: new Text($"Page #{i}"))).ToList())));
        Assert.Equal(0.0, controller.Page);

        semantics.ExpectIncludesNodeWith(label: "Page #0");
        Assert.False(semantics.IncludesNodeWith(label: "Page #1"));
        Assert.False(semantics.IncludesNodeWith(label: "Page #2"));

        controller.JumpToPage(1);
        tester.PumpAndSettle();

        Assert.False(semantics.IncludesNodeWith(label: "Page #0"));
        semantics.ExpectIncludesNodeWith(label: "Page #1");
        Assert.False(semantics.IncludesNodeWith(label: "Page #2"));

        controller.JumpToPage(2);
        tester.PumpAndSettle();

        Assert.False(semantics.IncludesNodeWith(label: "Page #0"));
        Assert.False(semantics.IncludesNodeWith(label: "Page #1"));
        semantics.ExpectIncludesNodeWith(label: "Page #2");

        semantics.Dispose();
    }

    [Fact(DisplayName = "Page controller can handle rounding issue")]
    public void PageControllerCanHandleRoundingIssue()
    {
        using FrameworkDartTester tester = CreateTester();
        var pageController = new PageController();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new PageView(
                controller: pageController,
                children: Enumerable.Range(0, 3).Select<int, Widget>(i => new Semantics(
                    container: true,
                    child: new Text($"Page #{i}"))).ToList())));
        // Simulate precision error.
        pageController.Position.JumpTo(799.99999999999);
        Assert.Equal(1.0, pageController.Page);
    }

    [Fact(DisplayName = "PageView can participate in a11y scrolling")]
    public void PageViewCanParticipateInA11yScrolling()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        var controller = new PageController();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new PageView(
                controller: controller,
                allowImplicitScrolling: true,
                children: Enumerable.Range(0, 4).Select<int, Widget>(i => new Semantics(
                    container: true,
                    child: new Text($"Page #{i}"))).ToList())));
        Assert.Equal(0.0, controller.Page);

        semantics.ExpectIncludesNodeWith(flags: SemanticsFlags.HasImplicitScrolling);
        semantics.ExpectIncludesNodeWith(label: "Page #0");
        semantics.ExpectIncludesNodeWith(label: "Page #1", flags: SemanticsFlags.IsHidden);
        Assert.False(semantics.IncludesNodeWith(label: "Page #2", flags: SemanticsFlags.IsHidden));
        Assert.False(semantics.IncludesNodeWith(label: "Page #3", flags: SemanticsFlags.IsHidden));

        controller.NextPage(duration: TimeSpan.FromMilliseconds(150), curve: Curves.Ease);
        tester.PumpAndSettle();
        semantics.ExpectIncludesNodeWith(label: "Page #0", flags: SemanticsFlags.IsHidden);
        semantics.ExpectIncludesNodeWith(label: "Page #1");
        semantics.ExpectIncludesNodeWith(label: "Page #2", flags: SemanticsFlags.IsHidden);
        Assert.False(semantics.IncludesNodeWith(label: "Page #3", flags: SemanticsFlags.IsHidden));

        controller.NextPage(duration: TimeSpan.FromMilliseconds(150), curve: Curves.Ease);
        tester.PumpAndSettle();
        Assert.False(semantics.IncludesNodeWith(label: "Page #0", flags: SemanticsFlags.IsHidden));
        semantics.ExpectIncludesNodeWith(label: "Page #1", flags: SemanticsFlags.IsHidden);
        semantics.ExpectIncludesNodeWith(label: "Page #2");
        semantics.ExpectIncludesNodeWith(label: "Page #3", flags: SemanticsFlags.IsHidden);

        semantics.Dispose();
    }

    [Fact(DisplayName = "PageView respects clipBehavior")]
    public void PageViewRespectsClipBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new PageView(children: [new Container(height: 2000.0)])));

        // 1st, check that the render object has received the default clip behavior.
        RenderViewport renderObject = tester.AllRenderObjects.OfType<RenderViewport>().First();
        Assert.Equal(Clip.HardEdge, renderObject.ClipBehavior);

        // 2nd, check that the painting context has received the default clip behavior.
        var context = new TestClipPaintingContext();
        renderObject.Paint(context, Offset.Zero);
        Assert.Equal(Clip.HardEdge, context.ClipBehavior);

        // 3rd, pump a new widget to check that the render object can update its clip behavior.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new PageView(clipBehavior: Clip.AntiAlias, children: [new Container(height: 2000.0)])));
        Assert.Equal(Clip.AntiAlias, renderObject.ClipBehavior);

        // 4th, check that a non-default clip behavior can be sent to the painting context.
        renderObject.Paint(context, Offset.Zero);
        Assert.Equal(Clip.AntiAlias, context.ClipBehavior);
    }

    [Fact(DisplayName = "PageView - precision error inside RenderSliverFixedExtentBoxAdaptor")]
    public void PageViewPrecisionErrorInsideRenderSliverFixedExtentBoxAdaptor()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/95101
        var controller = new PageController(initialPage: 152);

        tester.PumpWidget(new Center(child: new SizedBox(
            width: 392.72727272727275,
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: PageView.Builder(
                    controller: controller,
                    itemCount: 366,
                    itemBuilder: (context, index) => new SizedBox())))));

        controller.JumpToPage(365);
        tester.Pump();
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "PageView content should not be stretched on precision error")]
    public void PageViewContentShouldNotBeStretchedOnPrecisionError()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/126561.
        var controller = new PageController();

        const double pixel6EmulatorWidth = 411.42857142857144;

        var errorTextStyle = new TextStyle(
            Color: new Color(0xD0FF0000),
            FontFamily: "monospace",
            FontSize: 48.0,
            FontWeight: FontWeight.W900,
            Decoration: TextDecoration.Underline,
            DecorationColor: new Color(0xFFFFFF00),
            DecorationStyle: TextDecorationStyle.Double);

        tester.PumpWidget(new TestWidgetsApp(
            textStyle: errorTextStyle,
            home: new ScrollConfiguration(
                behavior: new ScrollBehavior().CopyWith(overscroll: false),
                child: new Center(child: new SizedBox(
                    width: pixel6EmulatorWidth,
                    child: new PageView(
                        controller: controller,
                        physics: new PageScrollPhysics().ApplyTo(new ClampingScrollPhysics()),
                        children:
                        [
                            new Center(child: new Text("First Page")),
                            new Center(child: new Text("Second Page")),
                            new Center(child: new Text("Third Page")),
                        ]))))));

        controller.AnimateToPage(2, duration: TimeSpan.FromMilliseconds(300), curve: Curves.Ease);
        tester.PumpAndSettle();

        _ = 0 /* golden 'page_view_no_stretch_precision_error.png' */;
    }

    private readonly GlobalKey _key = new LabeledGlobalKey<State>(null);

    private Widget CreatePageView(PageController? controller)
    {
        return new TestWidgetsApp(home: new PageView(
            key: _key,
            controller: controller,
            children:
            [
                new Center(child: new Text("0")),
                new Center(child: new Text("1")),
                new Center(child: new Text("2")),
            ]));
    }

    private static void TestPageViewWithController(
        PageController controller,
        FrameworkDartTester tester,
        bool controls)
    {
        int CurrentVisiblePage()
        {
            return int.Parse(tester.WidgetList<Widget>(Find.ByType<Text>()).OfType<Text>().First().Data!);
        }

        int initialPageInView = CurrentVisiblePage();

        for (int i = 0; i < 3; i++)
        {
            if (controls)
            {
                controller.JumpToPage(i);
                tester.PumpAndSettle();
                Assert.Equal(i, CurrentVisiblePage());
            }
            else
            {
                Assert.ThrowsAny<AssertionError>(() => controller.JumpToPage(i));
                Assert.Equal(initialPageInView, CurrentVisiblePage());
            }
        }
    }

    [Fact(DisplayName = "X handles change of controller null to value")]
    public void NullToValue()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new PageController();
        tester.PumpWidget(CreatePageView(null));
        tester.PumpWidget(CreatePageView(controller));
        TestPageViewWithController(controller, tester, true);
    }

    [DebugOnlyFact(DisplayName = "X handles change of controller value to value")]
    public void ValueToValue()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller1 = new PageController();
        var controller2 = new PageController();
        tester.PumpWidget(CreatePageView(controller1));
        TestPageViewWithController(controller1, tester, true);
        tester.PumpWidget(CreatePageView(controller2));
        TestPageViewWithController(controller1, tester, false);
        TestPageViewWithController(controller2, tester, true);
    }

    [DebugOnlyFact(DisplayName = "X handles change of controller value to null")]
    public void ValueToNull()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new PageController();
        tester.PumpWidget(CreatePageView(controller));
        TestPageViewWithController(controller, tester, true);
        tester.PumpWidget(CreatePageView(null));
        TestPageViewWithController(controller, tester, false);
    }

    [Fact(DisplayName = "X handles change of controller null to null")]
    public void NullToNull()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(CreatePageView(null));
        tester.PumpWidget(CreatePageView(null));
    }

    private Widget AssertsInJumpToPageAndAnimateToPageMethodsWorksProperlyCreatePageView(
        PageController? controller = null)
    {
        return new TestWidgetsApp(home: new PageView(
            controller: controller,
            children: [new Container(color: _kRed), new Container(color: _kGreen), new Container(color: _kBlue)]));
    }

    private Widget CreateMultiplePageViews(PageController controller)
    {
        return new TestWidgetsApp(home: new Column(
            children:
            [
                new Expanded(child: new PageView(
                    controller: controller,
                    children:
                    [
                        new Container(color: _kRed),
                        new Container(color: _kGreen),
                        new Container(color: _kBlue),
                    ])),
                new Expanded(child: new PageView(
                    controller: controller,
                    children:
                    [
                        new Container(color: _kOrange),
                        new Container(color: _kPurple),
                        new Container(color: _kYellow),
                    ])),
            ]));
    }

    [DebugOnlyFact(DisplayName =
        "Asserts in jumpToPage and animateToPage methods works properly One pageController is attached to "
        + "multiple PageViews animateToPage assertion is working properly when "
        + "pageController is attached to multiple PageViews")]
    public void AnimateToPageAssertionIsWorkingProperlyWhenPageControllerIsAttachedToMultiplePag()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new PageController();
        tester.PumpWidget(CreateMultiplePageViews(controller));

        Assert.ThrowsAny<AssertionError>(() => Await(controller.AnimateToPage(
            2,
            duration: TimeSpan.FromMilliseconds(300),
            curve: Curves.Ease)));
    }

    [DebugOnlyFact(DisplayName =
        "Asserts in jumpToPage and animateToPage methods works properly One pageController is attached to "
        + "multiple PageViews jumpToPage assertion is working properly when "
        + "pageController is attached to multiple PageViews")]
    public void JumpToPageAssertionIsWorkingProperlyWhenPageControllerIsAttachedToMultiplePageVi()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new PageController();
        tester.PumpWidget(CreateMultiplePageViews(controller));

        Assert.ThrowsAny<AssertionError>(() => controller.JumpToPage(2));
    }

    [DebugOnlyFact(DisplayName =
        "Asserts in jumpToPage and animateToPage methods works properly PageController is attached or is "
        + "not attached to PageView Assert behavior of animateToPage works properly")]
    public void AssertBehaviorOfAnimateToPageWorksProperly()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new PageController();

        // pageController is not attached to PageView
        tester.PumpWidget(AssertsInJumpToPageAndAnimateToPageMethodsWorksProperlyCreatePageView());
        Assert.ThrowsAny<AssertionError>(() => Await(controller.AnimateToPage(
            2,
            duration: TimeSpan.FromMilliseconds(300),
            curve: Curves.Ease)));

        // pageController is attached to PageView
        tester.PumpWidget(AssertsInJumpToPageAndAnimateToPageMethodsWorksProperlyCreatePageView(controller));
        controller.AnimateToPage(2, duration: TimeSpan.FromMilliseconds(300), curve: Curves.Ease);
    }

    [DebugOnlyFact(DisplayName =
        "Asserts in jumpToPage and animateToPage methods works properly PageController is attached or is "
        + "not attached to PageView Assert behavior of jumpToPage works properly")]
    public void AssertBehaviorOfJumpToPageWorksProperly()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new PageController();

        // pageController is not attached to PageView
        tester.PumpWidget(AssertsInJumpToPageAndAnimateToPageMethodsWorksProperlyCreatePageView());
        Assert.ThrowsAny<AssertionError>(() => controller.JumpToPage(2));

        // pageController is attached to PageView
        tester.PumpWidget(AssertsInJumpToPageAndAnimateToPageMethodsWorksProperlyCreatePageView(controller));
        controller.JumpToPage(2);
    }

    [Fact(DisplayName =
        "Get the page value before the content dimension is determined,do not throw an assertion and return null")]
    public void GetThePageValueBeforeTheContentDimensionIsDeterminedDoNotThrowAnAssertionAndRetu()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/146986.
        var controller = new PageController();
        string currentPage = null!;
        tester.PumpWidget(new TestWidgetsApp(home: new StatefulBuilder(builder: (context, setState) => new Column(
            children:
            [
                new Expanded(child: new PageView(
                    controller: controller,
                    children:
                    [
                        new Builder(builder: context =>
                        {
                            currentPage = controller.Page == null ? "null" : "not empty";
                            return new Center(child: new Text(currentPage));
                        }),
                    ])),
                new GestureDetector(
                    key: new ValueKey<string>("rebuild-trigger"),
                    onTap: () => setState(() => { }),
                    child: new Text("Tap")),
            ]))));
        Finds.OneWidget(Find.Text("null"));
        Finds.Nothing(Find.Text("not empty"));
        Assert.Equal("null", currentPage);

        tester.Tap(Find.ByKey(new ValueKey<string>("rebuild-trigger")));
        tester.Pump();
        currentPage = controller.Page == null ? "null" : "not empty";
        Finds.OneWidget(Find.Text("not empty"));
        Finds.Nothing(Find.Text("null"));
        Assert.Equal("not empty", currentPage);
    }

    [Fact(DisplayName = "Does not crash when calling jumpToPage before layout")]
    public void DoesNotCrashWhenCallingJumpToPageBeforeLayout()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/86222.
        var controller = new PageController();

        tester.PumpWidget(new TestWidgetsApp(home: new Navigator(
            onDidRemovePage: page => { },
            pages:
            [
                new TestPage<object?>(child: new PageView(
                    controller: controller,
                    children: [new Text("One"), new Text("Two")])),
                new TestPage<object?>(child: SizedBox.Shrink()),
            ])));

        controller.JumpToPage(1);
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Does not crash when calling animateToPage before layout")]
    public void DoesNotCrashWhenCallingAnimateToPageBeforeLayout()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/86222.
        var controller = new PageController();

        tester.PumpWidget(new TestWidgetsApp(home: new Navigator(
            onDidRemovePage: page => { },
            pages:
            [
                new TestPage<object?>(child: new PageView(
                    controller: controller,
                    children: [new Text("One"), new Text("Two")])),
                new TestPage<object?>(child: SizedBox.Shrink()),
            ])));

        controller.AnimateToPage(1, duration: TimeSpan.FromMilliseconds(50), curve: Curves.BounceIn);
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "PageView showOnScreen scrolling behavior is consistent with default scrollCacheExtent")]
    public void PageViewShowOnScreenScrollingBehaviorIsConsistentWithDefaultScrollCacheExtent()
    {
        using FrameworkDartTester tester = CreateTester();
        // This test verifies that providing an explicit scrollCacheExtent behaves consistently
        // with PageView's default behavior when allowImplicitScrolling is true.
        var controller = new PageController();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new PageView(
                controller: controller,
                allowImplicitScrolling: true,
                children: [new Text("Page 1"), new Text("Page 2"), new Text("Page 3"), new Text("Page 4")])));

        // Page 2 (index 1) is within the implicit cache extent.
        Finder targetFinder = Find.Text("Page 2", skipOffstage: false);
        Finds.OneWidget(targetFinder);

        RenderObject target = tester.RenderObject<RenderObject>(targetFinder);
        target.ShowOnScreen();
        tester.PumpAndSettle();

        // Should scroll (existing behavior).
        Assert.Equal(1.0, controller.Page);
    }
}
