using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: cupertino_ui/test/sheet_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoSheetDartParityTests
{
    private readonly LabeledGlobalKey<State> _homeKey = new("home");
    private readonly LabeledGlobalKey<State> _sheetKey = new("sheet");

    private Widget App(Action<BuildContext> push) => new CupertinoApp(
        home: new CupertinoPageScaffold(
            key: _homeKey,
            child: new Center(child: new Column(children:
            [
                new Text("Page 1"),
                new CupertinoButton(
                    onPressed: () => push(_homeKey.CurrentContext!),
                    child: new Text("Push Page 2")),
            ]))));

    private Widget DragGestureApp(bool enableDrag = true, double? topGap = null) => App(context =>
        CupertinoSheets.ShowCupertinoSheet<object?>(
            context,
            pageBuilder: _ => new CupertinoPageScaffold(
                key: _sheetKey,
                child: new Center(child: new Text("Page 2"))),
            enableDrag: enableDrag,
            topGap: topGap));

    private Widget DraggableScrollableApp() => App(context => CupertinoSheets.ShowCupertinoSheet<object?>(
        context,
        scrollableBuilder: (_, controller) => new CupertinoPageScaffold(
            key: _sheetKey,
            child: new CustomScrollView(
                controller: controller,
                primary: false,
                slivers:
                [
                    new SliverList(new SliverChildBuilderDelegate(
                        (_, index) => new Container(
                            alignment: Alignment.Center,
                            height: 100,
                            child: new Text($"Scroll Item {index}")),
                        childCount: 20)),
                ]))));

    private static void PushPage2(FrameworkDartTester tester, Widget app)
    {
        tester.PumpWidget(app);
        tester.Tap(Find.Text("Push Page 2"));
        tester.PumpAndSettle();
    }

    private double SheetTop(FrameworkDartTester tester) => tester.GetTopLeft(Find.ByKey(_sheetKey)).Dy;

    private static double ScaffoldTop(FrameworkDartTester tester, string text) => tester.GetTopLeft(
        Find.Ancestor(of: Find.Text(text), matching: Find.ByType<CupertinoPageScaffold>())).Dy;

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ShowCupertinoSheetForwardsShowDragHandleToTheSheetRoute(bool useNestedNavigation)
    {
        using var tester = new FrameworkDartTester();
        PushPage2(tester, App(context => CupertinoSheets.ShowCupertinoSheet<object?>(
            context,
            useNestedNavigation: useNestedNavigation,
            showDragHandle: true,
            scrollableBuilder: (_, _) => new CupertinoPageScaffold(child: new Text("Page 2")))));

        Finds.OneWidget(Find.Text("Page 2"));
        Finds.OneWidget(Find.ByWidgetPredicate(widget =>
            widget is DecoratedBox { Decoration: ShapeDecoration shape }
            && shape.Color == CupertinoColors.TertiaryLabel));
    }

    [Fact]
    public void CoveredSheetDoesNotRevealTheRootRouteThroughItsTopGap()
    {
        using var tester = new FrameworkDartTester();
        PushPage2(tester, App(context => Navigator.Of(context).Push(new CupertinoSheetRoute<object?>(
            builder: sheetContext => new CupertinoPageScaffold(child: new Column(children:
            [
                new Text("Page 2"),
                new CupertinoButton(
                    onPressed: () => Navigator.Of(sheetContext).Push(new CupertinoSheetRoute<object?>(
                        builder: _ => new CupertinoPageScaffold(child: new Text("Page 3")))),
                    child: new Text("Push Page 3")),
            ]))))));
        tester.Tap(Find.Text("Push Page 3"));
        tester.PumpAndSettle();

        double page1Top = ScaffoldTop(tester, "Page 1");
        double page2Top = ScaffoldTop(tester, "Page 2");
        double page3Top = ScaffoldTop(tester, "Page 3");
        Assert.True(page2Top <= page1Top, $"{page2Top} <= {page1Top}");
        Assert.True(page2Top <= page3Top, $"{page2Top} <= {page3Top}");
    }

    [Fact]
    public void PartialDragAndDropDoesNotPopTheSheet()
    {
        using var tester = new FrameworkDartTester();
        PushPage2(tester, DragGestureApp());
        double initialPosition = SheetTop(tester);

        TestGesture gesture = tester.StartGesture(new Offset(100, 200), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0, 200));
        tester.Pump();
        double middlePosition = SheetTop(tester);
        Assert.True(middlePosition > initialPosition);

        gesture.Up();
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Page 2"));
        Assert.Equal(initialPosition, SheetTop(tester));
    }

    [Fact]
    public void DroppingTheDragFurtherDownThePagePopsTheSheet()
    {
        using var tester = new FrameworkDartTester();
        PushPage2(tester, DragGestureApp());

        TestGesture gesture = tester.StartGesture(new Offset(100, 200), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0, 350));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Page 2"));
    }

    [Fact]
    public void DismissingWithADragPopsAllNestedRoutes()
    {
        using var tester = new FrameworkDartTester();
        PushPage2(tester, App(context => CupertinoSheets.ShowCupertinoSheet<object?>(
            context,
            useNestedNavigation: true,
            pageBuilder: pageContext => new CupertinoPageScaffold(
                key: _sheetKey,
                child: new Column(children:
                [
                    new Text("Page 2"),
                    new CupertinoButton(
                        onPressed: () => Navigator.Of(pageContext).Push(new CupertinoPageRoute<object?>(
                            _ => new CupertinoPageScaffold(child: new Center(child: new Text("Page 3"))))),
                        child: new Text("Push Page 3")),
                ])))));
        Finds.OneWidget(Find.Text("Page 2"));
        tester.Tap(Find.Text("Push Page 3"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Page 3"));

        TestGesture gesture = tester.StartGesture(new Offset(100, 200), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0, 350));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Page 2"));
        Finds.Nothing(Find.Text("Page 3"));
        Finds.OneWidget(Find.Text("Page 1"));
    }

    [Fact]
    public void PoppingTheSheetDuringDragShouldNotCrash()
    {
        using var tester = new FrameworkDartTester();
        PushPage2(tester, DragGestureApp());

        TestGesture gesture = tester.CreateGesture();
        gesture.Down(new Offset(100, 200));
        // Need 2 events to form a valid drag.
        tester.Pump(TimeSpan.FromMilliseconds(100));
        gesture.MoveTo(new Offset(100, 300), timeStamp: TimeSpan.FromMilliseconds(100));
        tester.Pump(TimeSpan.FromMilliseconds(200));
        gesture.MoveTo(new Offset(100, 500), timeStamp: TimeSpan.FromMilliseconds(200));

        Navigator.Of(_homeKey.CurrentContext!).Pop();
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Page 1"));
        Finds.Nothing(Find.Text("Page 2"));

        gesture.Up();
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Page 1"));
        Assert.False(Navigator.Of(_homeKey.CurrentContext!).UserGestureInProgress);
    }

    [Fact]
    public void SheetShouldNotBlockNestedScroll()
    {
        using var tester = new FrameworkDartTester();
        PushPage2(tester, App(context => CupertinoSheets.ShowCupertinoSheet<object?>(
            context,
            pageBuilder: _ => new CupertinoPageScaffold(child: new ListView(children:
            [
                new Text("Top of Scroll"),
                new SizedBox(width: double.PositiveInfinity, height: 100),
                new Text("Middle of Scroll"),
                new SizedBox(width: double.PositiveInfinity, height: 100),
            ])))));
        Finds.OneWidget(Find.Text("Top of Scroll"));
        double startPosition = tester.GetTopLeft(Find.Text("Middle of Scroll")).Dy;

        TestGesture gesture = tester.CreateGesture();
        gesture.Down(new Offset(100, 100));
        tester.Pump(TimeSpan.FromMilliseconds(100));
        gesture.MoveTo(new Offset(100, 80), timeStamp: TimeSpan.FromMilliseconds(100));
        tester.Pump(TimeSpan.FromMilliseconds(200));
        gesture.MoveTo(new Offset(100, 50), timeStamp: TimeSpan.FromMilliseconds(200));
        tester.PumpAndSettle();

        Assert.True(tester.GetTopLeft(Find.Text("Middle of Scroll")).Dy < startPosition);
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact]
    public void DragDismissUsesRouteNavigatorInsteadOfRootNavigator()
    {
        bool wasPopped = false;
        bool rootNavigatorPopped = false;
        using var tester = new FrameworkDartTester();
        PushPage2(tester, new CupertinoApp(home: new PopScope<object?>(
            onPopInvokedWithResult: (didPop, _) => rootNavigatorPopped |= didPop,
            child: new CupertinoPageScaffold(
                key: _homeKey,
                child: new Navigator(onGenerateRoute: settings => new CupertinoPageRoute<object?>(
                    settings: settings,
                    builder: context => new Center(child: new Column(children:
                    [
                        new Text("Page 1"),
                        new CupertinoButton(
                            onPressed: () => Navigator.Of(context).Push(new CupertinoSheetRoute<object?>(
                                builder: _ => new PopScope<object?>(
                                    onPopInvokedWithResult: (didPop, _) => wasPopped |= didPop,
                                    child: new CupertinoPageScaffold(
                                        key: _sheetKey,
                                        child: new Center(child: new Text("Page 2")))))),
                            child: new Text("Push Page 2")),
                    ]))))))));
        Finds.OneWidget(Find.Text("Page 2"));
        Assert.False(wasPopped);

        TestGesture gesture = tester.StartGesture(new Offset(100, 200), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0, 350));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Page 2"));
        Finds.OneWidget(Find.Text("Page 1"));
        Assert.True(wasPopped);
        Assert.False(rootNavigatorPopped);
    }

    [Fact]
    public void DraggingDoesNotMoveTheSheetWhenEnableDragIsFalse()
    {
        using var tester = new FrameworkDartTester();
        PushPage2(tester, DragGestureApp(enableDrag: false));
        double initialPosition = SheetTop(tester);

        TestGesture gesture = tester.StartGesture(new Offset(100, 200), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0, 200));
        tester.Pump();
        Assert.Equal(initialPosition, SheetTop(tester));

        gesture.Up();
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Page 2"));
        Assert.Equal(initialPosition, SheetTop(tester));
    }

    [Fact]
    public void PartialUpwardDragStretchesAndReturnsWithoutPopping()
    {
        using var tester = new FrameworkDartTester();
        PushPage2(tester, DragGestureApp());
        double initialPosition = SheetTop(tester);

        TestGesture gesture = tester.StartGesture(new Offset(100, 400), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0, -100));
        tester.Pump();
        Assert.True(SheetTop(tester) < initialPosition);

        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(initialPosition, SheetTop(tester));
    }

    [Fact]
    public void DragCanEndWhileARelayoutOfTheSheetIsPending()
    {
        using var tester = new FrameworkDartTester();
        PushPage2(tester, DragGestureApp());
        double initialPosition = SheetTop(tester);

        TestGesture gesture = tester.StartGesture(new Offset(100, 200), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0, 100));
        tester.Pump();

        // The sheet measures the drag against the height of the box the drag gesture detector renders. Mark
        // it dirty so the drag ends before the next layout.
        tester.RenderObject<RenderObject>(Find.Ancestor(
            of: Find.ByKey(_sheetKey),
            matching: Find.ByType<CupertinoSheetDragGestureDetector>())).MarkNeedsLayout();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Null(tester.TakeException());
        Finds.OneWidget(Find.Text("Page 2"));
        Assert.Equal(initialPosition, SheetTop(tester));
    }

    [Fact]
    public void ScrollableSheetCanBeScrolledWhenAtFullHeight()
    {
        using var tester = new FrameworkDartTester();
        PushPage2(tester, DraggableScrollableApp());
        double initialSheetPosition = SheetTop(tester);
        double initialScrollPosition = tester.GetTopLeft(Find.Text("Scroll Item 3")).Dy;

        TestGesture gesture = tester.StartGesture(new Offset(100, 300), PointerDeviceKind.Touch);
        // Do a small drag first to win the gesture arena.
        gesture.MoveBy(new Offset(0, -30));
        gesture.MoveBy(new Offset(0, -100));
        tester.Pump();
        Assert.Equal(initialSheetPosition, SheetTop(tester));
        Assert.True(tester.GetTopLeft(Find.Text("Scroll Item 3")).Dy < initialScrollPosition);
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact]
    public void ScrollableSheetSwitchesBetweenScrollingAndDismissAnimation()
    {
        using var tester = new FrameworkDartTester();
        PushPage2(tester, DraggableScrollableApp());
        double initialSheetPosition = SheetTop(tester);
        double ItemTop() => tester.GetTopLeft(Find.Text("Scroll Item 3")).Dy;
        double initialScrollPosition = ItemTop();

        // The sheet scrolls on an upwards drag.
        TestGesture gesture = tester.StartGesture(new Offset(100, 300), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0, -30));
        gesture.MoveBy(new Offset(0, -100));
        tester.Pump();
        Assert.Equal(initialSheetPosition, SheetTop(tester));
        Assert.True(ItemTop() < initialScrollPosition);

        // Drag back down the same amount: the scroll returns to its original spot.
        gesture.MoveBy(new Offset(0, 100));
        tester.Pump();
        Assert.Equal(initialSheetPosition, SheetTop(tester));
        Assert.Equal(initialScrollPosition, ItemTop());

        // Drag downwards further: the entire sheet moves with its content.
        gesture.MoveBy(new Offset(0, 100));
        tester.Pump();
        Assert.True(SheetTop(tester) > initialSheetPosition);
        Assert.Equal(SheetTop(tester) - initialSheetPosition, ItemTop() - initialScrollPosition, 0.0005);
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact]
    public void FlingWhileScrolledDownDoesNotTriggerDragPop()
    {
        using var tester = new FrameworkDartTester();
        PushPage2(tester, DraggableScrollableApp());
        TestGesture gesture = tester.StartGesture(new Offset(100, 300), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0, -30));
        gesture.MoveBy(new Offset(0, -400));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        tester.FlingFrom(new Offset(100, 400), new Offset(0, 300), 500);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Scroll Item 3"));
    }

    [Fact]
    public void FlingWhileScrolledToTheTopCausesTheDragFling()
    {
        using var tester = new FrameworkDartTester();
        PushPage2(tester, DraggableScrollableApp());
        tester.FlingFrom(new Offset(100, 400), new Offset(0, 300), 500);
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Scroll Item 3"));
    }

    [Fact]
    public void DragCanEndWhileARelayoutOfTheSheetContentIsPending()
    {
        using var tester = new FrameworkDartTester();
        PushPage2(tester, DraggableScrollableApp());
        double initialPosition = SheetTop(tester);

        TestGesture gesture = tester.StartGesture(new Offset(100, 300), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0, 30));
        gesture.MoveBy(new Offset(0, 50));
        tester.Pump();
        Assert.True(SheetTop(tester) > initialPosition);

        tester.RenderObject<RenderBox>(Find.ByKey(_sheetKey)).MarkNeedsLayout();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Null(tester.TakeException());
        Finds.OneWidget(Find.Text("Scroll Item 3"));
        Assert.Equal(initialPosition, SheetTop(tester));
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(0.3)]
    public void CustomTopGapPositionsAndDragsTheSheet(double topGap)
    {
        using var tester = new FrameworkDartTester();
        PushPage2(tester, DragGestureApp(topGap: topGap));
        double sheetTop = SheetTop(tester);
        Assert.Equal(600.0 * topGap, sheetTop);

        TestGesture gesture = tester.StartGesture(new Offset(100, 300), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0, 100));
        tester.Pump();
        Assert.True(SheetTop(tester) > sheetTop);
        gesture.Up();
        tester.PumpAndSettle();
    }

    [DebugOnlyTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void HasPlatformViewsKeepsImageFilterLayersOutOfTheTransition(bool hasPlatformViews)
    {
        using var tester = new FrameworkDartTester();
        PushPage2(tester, App(context => CupertinoSheets.ShowCupertinoSheet<object?>(
            context,
            hasPlatformViews: hasPlatformViews,
            scrollableBuilder: (_, _) => new CupertinoPageScaffold(child: new Center(child: new Text("Page 2"))))));
        Finds.OneWidget(Find.Text("Page 2"));
        Assert.False(HasImageFilterLayer());

        TestGesture gesture = tester.StartGesture(new Offset(100, 300), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0, 100));
        tester.Pump();
        Assert.Equal(!hasPlatformViews, HasImageFilterLayer());
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact]
    public void DidUpdateWidgetInSheetTransitionDoesNotTryAndUseMultipleTickers()
    {
        using var tester = new FrameworkDartTester();
        using var animation = new AnimationController(vsync: new TestVSync());
        using var secondaryAnimation = new AnimationController(vsync: new TestVSync());
        using var newAnimation = new AnimationController(vsync: new TestVSync());
        tester.PumpWidget(Transition(animation));
        tester.PumpWidget(Transition(newAnimation));
        tester.PumpAndSettle();
        Assert.Null(tester.TakeException());

        Widget Transition(AnimationController primary) => new CupertinoSheetTransition(
            primaryRouteAnimation: primary,
            secondaryRouteAnimation: secondaryAnimation,
            linearTransition: false,
            child: new SizedBox(width: 100, height: 100));
    }

    private bool HasImageFilterLayer()
    {
        bool found = false;
        _homeKey.CurrentContext!.VisitAncestorElements(element =>
        {
            found = element.FindRenderObject()?.DebugLayer is ImageFilterLayer;
            return !found;
        });
        return found;
    }
}
