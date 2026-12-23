// Dart parity source: cupertino_ui/lib/src/context_menu.dart; ports cupertino-ui-src/test/context_menu_test.dart
// (goldens skipped, repeated openings condensed).

using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoContextMenuDartParityTests : IDisposable
{
    private const double KOpenScale = 1.15;
    private const double KMinScaleFactor = 1.02;

    private readonly FrameworkDartTester _tester;

    public CupertinoContextMenuDartParityTests()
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

    private static Container GetChild(double width = 300.0, double height = 100.0) =>
        new(width: width, height: height, color: CupertinoColors.ActiveOrange);

    private static Widget GetContextMenu(
        Alignment? alignment = null,
        Size? screenSize = null,
        Widget? child = null,
        CupertinoContextMenuBuilder? builder = null)
    {
        Alignment effectiveAlignment = alignment ?? Alignment.Center;
        Widget[] actions =
            [new CupertinoContextMenuAction(child: new Text($"CupertinoContextMenuAction {effectiveAlignment}"))];
        return new CupertinoApp(
            home: new CupertinoPageScaffold(
                child: new MediaQuery(
                    data: new MediaQueryData(Size: screenSize ?? new Size(800.0, 600.0)),
                    child: new Align(
                        alignment: effectiveAlignment,
                        child: builder is null
                            ? new CupertinoContextMenu(actions: actions, child: child ?? GetChild())
                            : CupertinoContextMenu.WithBuilder(actions: actions, builder: builder)))));
    }

    private static Finder FindDecoy() => Find.ByType<DecoyChild>();

    private static Finder FindDecoyChild(Widget child) =>
        Find.Descendant(of: FindDecoy(), matching: Find.ByWidget(child));

    private static Finder FindStatic() =>
        Find.Descendant(of: Find.ByType<CupertinoApp>(), matching: Find.ByType<ContextMenuRouteStatic>());

    private static Finder FindStaticChild(Widget child) =>
        Find.Descendant(of: FindStatic(), matching: Find.ByWidget(child));

    private static Finder FindStaticChildColor() => Find.Descendant(
        of: FindStatic(),
        matching: Find.ByWidgetPredicate(
            widget => widget is ColoredBox box && !box.Color.Equals(CupertinoColors.ActiveOrange)));

    private static Finder FindFittedBox() => Find.Descendant(of: FindStatic(), matching: Find.ByType<FittedBox>());

    private void Open(Widget child)
    {
        TestGesture gesture = _tester.StartGesture(
            _tester.GetCenter(Find.ByWidget(child)),
            PointerDeviceKind.Touch);
        _tester.PumpAndSettle();
        gesture.Up();
        _tester.PumpAndSettle();
        Finds.OneWidget(FindStatic());
    }

    private void CloseByTap(Offset? location = null)
    {
        _tester.TapAt(location ?? new Offset(1.0, 1.0));
        _tester.PumpAndSettle();
        Finds.Nothing(FindStatic());
    }

    // The press half of the opening: the decoy starts over the child, moves, and ends at the open scale.
    private TestGesture ExpectDecoyScales(Widget child, double scale)
    {
        Rect childRect = _tester.GetRect(Find.ByWidget(child));
        Finds.Nothing(FindDecoy());

        TestGesture gesture = _tester.StartGesture(childRect.Center, PointerDeviceKind.Touch);
        _tester.Pump();
        Finds.OneWidget(FindDecoy());
        Finds.OneWidget(FindDecoyChild(child));
        Assert.Equal(childRect, _tester.GetRect(FindDecoyChild(child)));

        _tester.Pump(TimeSpan.FromMilliseconds(400));
        Assert.NotEqual(childRect, _tester.GetRect(FindDecoyChild(child)));

        _tester.Pump(TimeSpan.FromMilliseconds(800));
        Assert.Equal(childRect.Width * scale, _tester.GetRect(FindDecoyChild(child)).Width, 9);
        return gesture;
    }

    [Fact]
    public void UnopenedMenu_RendersItsChildInTheSamePlaceAsWithout()
    {
        Widget child = GetChild();
        _tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(child: new Center(child: child))));
        Rect childRect = _tester.GetRect(Find.ByWidget(child));

        _tester.PumpWidget(GetContextMenu(child: child));
        Finds.OneWidget(Find.ByWidget(child));
        Assert.Equal(childRect, _tester.GetRect(Find.ByWidget(child)));
    }

    [Theory]
    [InlineData("child")]
    [InlineData("builder")]
    [InlineData("nestedNavigator")]
    [InlineData("scaled")]
    public void OpensByTapAndHold(string variant)
    {
        Widget child = GetChild();
        Widget menu = new CupertinoContextMenu(
            actions: [new CupertinoContextMenuAction(child: new Text("CupertinoContextMenuAction"))],
            child: child);
        _tester.PumpWidget(variant switch
        {
            "builder" => GetContextMenu(builder: (_, _) => child),
            "nestedNavigator" => new CupertinoApp(
                home: new CupertinoPageScaffold(
                    child: new MediaQuery(
                        data: new MediaQueryData(Size: new Size(800, 600)),
                        child: new Align(
                            alignment: Alignment.BottomRight,
                            child: new SizedBox(
                                width: 700,
                                height: 500,
                                child: new Navigator(
                                    onGenerateRoute: _ => new CupertinoPageRoute<object>(
                                        builder: _ => new Align(child: menu)))))))),
            "scaled" => new CupertinoApp(
                home: new CupertinoPageScaffold(
                    child: new MediaQuery(
                        data: new MediaQueryData(Size: new Size(800, 600)),
                        child: Transform.Scale(scale: 0.5, child: new Align(child: menu))))),
            _ => GetContextMenu(child: child),
        });

        TestGesture gesture = ExpectDecoyScales(child, KOpenScale);
        _tester.PumpAndSettle();
        gesture.Up();
        _tester.PumpAndSettle();
        Finds.OneWidget(FindStatic());

        CupertinoContextMenu widget = _tester.Widget<CupertinoContextMenu>(Find.ByType<CupertinoContextMenu>());
        foreach (Widget action in widget.Actions)
        {
            Assert.Equal(250.0, _tester.GetSize(Find.ByWidget(action)).Width);
        }
    }

    [Fact]
    public void DecoyChild_PreservesTheChildColor()
    {
        Widget child = GetChild();
        _tester.PumpWidget(GetContextMenu(child: child));
        Finds.Nothing(FindDecoy());

        TestGesture gesture = _tester.StartGesture(
            _tester.GetCenter(Find.ByWidget(child)),
            PointerDeviceKind.Touch);
        _tester.Pump();
        Container container = _tester.FirstWidget<Container>(
            Find.Descendant(of: FindDecoy(), matching: Find.ByType<Container>()));
        var decoration = Assert.IsType<BoxDecoration>(container.Decoration);
        Assert.True(decoration.Color is null || decoration.Color.Equals(new Color(0x00000000)));

        gesture.Up();
        _tester.PumpAndSettle();
        Finds.Nothing(FindDecoy());
    }

    [Fact]
    public void Builder_CanChangeTheAnimation()
    {
        _tester.PumpWidget(GetContextMenu(builder: (_, animation) => new Container(
            width: 300.0,
            height: 100.0,
            decoration: new BoxDecoration(
                Color: CupertinoColors.ActiveOrange,
                BorderRadius: BorderRadius.Circular(25.0 * animation.Value)))));

        Finder FindBuilderDecoyChild() => Find.Descendant(of: FindDecoy(), matching: Find.ByType<Container>());
        BorderRadiusGeometry? Radius() =>
            ((BoxDecoration)_tester.FirstWidget<Container>(FindBuilderDecoyChild()).Decoration!).BorderRadius;

        Finds.Nothing(FindDecoy());
        TestGesture gesture = _tester.StartGesture(
            _tester.GetCenter(Find.ByType<CupertinoContextMenu>()),
            PointerDeviceKind.Touch);
        _tester.Pump();
        Finds.OneWidget(FindBuilderDecoyChild());
        Assert.Equal(BorderRadius.Zero, Radius());

        _tester.Pump(TimeSpan.FromMilliseconds(500));
        Assert.NotEqual(BorderRadius.Zero, Radius());

        _tester.PumpAndSettle();
        gesture.Up();
        _tester.PumpAndSettle();
        Finds.OneWidget(FindStatic());
    }

    [DebugOnlyTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void Hovering_UsesTheClickCursorOnWebOnly(bool isWeb)
    {
        PlatformDefaults.DebugIsWebOverride = isWeb;
        try
        {
            Widget child = GetChild();
            _tester.PumpWidget(GetContextMenu(child: child));
            TestGesture gesture = _tester.CreateGesture(PointerDeviceKind.Mouse);
            gesture.AddPointer(new Offset(10.0, 10.0));
            _tester.PumpAndSettle();
            MouseCursor? Cursor() => RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer);
            Assert.Equal(SystemMouseCursors.Basic, Cursor());

            gesture.MoveTo(_tester.GetCenter(Find.ByWidget(child)));
            _tester.PumpAndSettle();
            Assert.Equal(isWeb ? SystemMouseCursors.Click : SystemMouseCursors.Basic, Cursor());
        }
        finally
        {
            PlatformDefaults.DebugIsWebOverride = null;
        }
    }

    [Fact]
    public void LastAction_DoesNotHaveABorder()
    {
        Widget child = GetChild();
        _tester.PumpWidget(GetContextMenu(child: child));
        Open(child);
        // The sheet and its only action.
        Finds.NWidgets(FindStaticChildColor(), 2);
        CloseByTap();

        _tester.PumpWidget(new CupertinoApp(
            home: new CupertinoPageScaffold(
                child: new Center(
                    child: new CupertinoContextMenu(
                        actions:
                        [
                            new CupertinoContextMenuAction(child: new Text("CupertinoContextMenuAction One")),
                            new CupertinoContextMenuAction(child: new Text("CupertinoContextMenuAction Two")),
                        ],
                        child: child)))));
        Open(child);
        Finds.NWidgets(FindStaticChildColor(), 3);

        // Only the second action is separated, by a hairline on its top.
        DecoratedBox separator = _tester.Widget<DecoratedBox>(Find.Descendant(
            of: Find.ByType<ContextMenuSheet>(),
            matching: Find.ByWidgetPredicate(widget =>
                widget is DecoratedBox { Position: DecorationPosition.Foreground })));
        var border = Assert.IsType<Border>(Assert.IsType<BoxDecoration>(separator.Decoration).Border);
        Assert.Equal(0.4, border.Top.Width);
        ColorMatchers.AssertSameColorAs(new Color(0xFFA9A9AF), border.Top.Color);
    }

    [Fact]
    public void ClosesByDraggingDown_AndReturnsHomeAfterAShortDrag()
    {
        Widget child = GetChild();
        _tester.PumpWidget(GetContextMenu(child: child));
        Open(child);

        // Drag down not far enough and it bounces back and doesn't close.
        Offset staticChildCenter = _tester.GetCenter(FindStaticChild(child));
        TestGesture swipeGesture = _tester.StartGesture(staticChildCenter, PointerDeviceKind.Touch);
        swipeGesture.MoveBy(new Offset(0.0, 100.0), TimeSpan.FromMilliseconds(100));
        _tester.Pump();
        swipeGesture.Up();
        _tester.Pump();
        Assert.True(_tester.GetCenter(FindStaticChild(child)).Dy > staticChildCenter.Dy);
        _tester.PumpAndSettle();
        Assert.Equal(staticChildCenter, _tester.GetCenter(FindStaticChild(child)));
        Finds.OneWidget(FindStatic());

        // Drag down far enough and it does close.
        swipeGesture = _tester.StartGesture(staticChildCenter, PointerDeviceKind.Touch);
        swipeGesture.MoveBy(new Offset(0.0, 200.0), TimeSpan.FromMilliseconds(100));
        _tester.Pump();
        swipeGesture.Up();
        _tester.PumpAndSettle();
        Finds.Nothing(FindStatic());
    }

    [Fact]
    public void ClosesByFlingingDown_NotUp()
    {
        Widget child = GetChild();
        _tester.PumpWidget(GetContextMenu(child: child));
        Open(child);

        _tester.Fling(FindStaticChild(child), new Offset(0.0, -100.0), 1000.0);
        _tester.PumpAndSettle();
        Finds.OneWidget(FindStaticChild(child));

        _tester.Fling(FindStaticChild(child), new Offset(0.0, 100.0), 1000.0);
        _tester.PumpAndSettle();
        Finds.Nothing(FindStatic());
    }

    [Fact]
    public void OpenMenu_HasABackdropFilterAndARoundedPreview()
    {
        Widget child = GetChild();
        _tester.PumpWidget(GetContextMenu(child: child));
        Finds.Nothing(Find.ByType<BackdropFilter>());

        Open(child);
        Finds.OneWidget(Find.ByType<BackdropFilter>());
        ClipRSuperellipse preview = _tester.Widget<ClipRSuperellipse>(
            Find.Descendant(of: FindFittedBox(), matching: Find.ByType<ClipRSuperellipse>()));
        Assert.Equal(BorderRadius.Circular(12.0), preview.BorderRadius);
        CloseByTap();
    }

    [Fact]
    public void MinimizesScalingOffscreen()
    {
        _tester.Binding.SetSurfaceSize(new Size(600.0, 800.0));
        Widget child = GetChild();

        _tester.PumpWidget(GetContextMenu(alignment: Alignment.TopLeft, child: child));
        TestGesture gesture1 = ExpectDecoyScales(child, KMinScaleFactor);
        _tester.PumpAndSettle();
        CloseByTap(new Offset(599.0, 799.0));

        _tester.PumpWidget(GetContextMenu(alignment: Alignment.BottomRight, child: child));
        TestGesture gesture2 = ExpectDecoyScales(child, KMinScaleFactor);
        _tester.PumpAndSettle();
        CloseByTap();
        gesture1.Up();
        gesture2.Up();
    }

    [Fact]
    public void RouteAnimation_DoesNotThrowOnDismiss()
    {
        List<int> items = [0, 1];
        _tester.PumpWidget(new CupertinoApp(
            home: new CupertinoPageScaffold(
                child: new StatefulBuilder((context, setState) => new ListView(
                    children:
                    [
                        .. items.Select(index => new CupertinoContextMenu(
                            actions:
                            [
                                new CupertinoContextMenuAction(
                                    child: new Text("DELETE"),
                                    onPressed: () =>
                                    {
                                        setState(() =>
                                        {
                                            items.Remove(index);
                                            Navigator.Of(context).Pop();
                                        });
                                        Navigator.Of(context).Pop();
                                    }),
                            ],
                            child: new Text($"Item {index}"))),
                    ])))));

        TestGesture gesture = _tester.StartGesture(
            _tester.GetCenter(Find.Text("Item 1")),
            PointerDeviceKind.Touch);
        _tester.PumpAndSettle();
        gesture.Up();
        _tester.PumpAndSettle();

        _tester.Tap(Find.Text("DELETE"));
        _tester.PumpAndSettle();
        Finds.Nothing(Find.Text("DELETE"));
        Assert.Null(_tester.TakeException());
    }

    // The top left of the action after opening the menu of a child at `alignment`.
    private Offset ActionPosition(Alignment alignment, Size screenSize, Offset closeAt)
    {
        Widget child = GetChild();
        _tester.PumpWidget(GetContextMenu(alignment: alignment, screenSize: screenSize, child: child));
        Finds.Nothing(Find.ByType<CupertinoContextMenuAction>());
        _tester.PumpAndSettle();
        Open(child);
        Offset position = _tester.GetTopLeft(Find.ByType<CupertinoContextMenuAction>());
        CloseByTap(closeAt);
        return position;
    }

    [Fact]
    public void OpenLayout_DependsOnTheChildPosition_Portrait()
    {
        var screenSize = new Size(600.0, 800.0);
        _tester.Binding.SetSurfaceSize(screenSize);
        Offset center = ActionPosition(Alignment.Center, screenSize, new Offset(1.0, 1.0));
        Offset left = ActionPosition(Alignment.CenterLeft, screenSize, new Offset(559.0, 799.0));
        Offset right = ActionPosition(Alignment.CenterRight, screenSize, new Offset(1.0, 1.0));
        Assert.True(left.Dx < center.Dx);
        Assert.True(right.Dx > center.Dx);
    }

    [Fact]
    public void OpenLayout_DependsOnTheChildPosition_Landscape()
    {
        var screenSize = new Size(800.0, 600.0);
        Offset center = ActionPosition(Alignment.Center, screenSize, new Offset(1.0, 1.0));
        Offset left = ActionPosition(Alignment.CenterLeft, screenSize, new Offset(1.0, 1.0));
        Offset right = ActionPosition(Alignment.CenterRight, screenSize, new Offset(1.0, 1.0));
        Assert.Equal(center.Dx, left.Dx);
        Assert.True(right.Dx < left.Dx);
    }

    [Theory]
    [InlineData(200, true)]
    [InlineData(501, false)]
    public void ConflictingGestureDetectors_LongPressWinsOverTheInnerTap(int milliseconds, bool expectInnerTap)
    {
        bool insideTapTriggered = false;
        var key = new ValueKey<string>("container");
        _tester.PumpWidget(new CupertinoApp(
            home: new Align(
                child: new CupertinoContextMenu(
                    actions: [new CupertinoContextMenuAction(child: new Text("CupertinoContextMenuAction"))],
                    child: new GestureDetector(
                        onTap: () => insideTapTriggered = true,
                        child: new Container(
                            width: 200,
                            height: 200,
                            key: key,
                            color: new Color(0xFF00FF00)))))));

        TestGesture gesture = _tester.CreateGesture();
        gesture.Down(_tester.GetCenter(Find.ByKey(key)));
        for (int i = 0; i < 100; i++)
        {
            _tester.Pump(TimeSpan.FromMilliseconds(milliseconds) / 100);
        }

        gesture.Up();
        _tester.PumpAndSettle();

        Assert.Equal(expectInnerTap, insideTapTriggered);
        Assert.Equal(!expectInnerTap, FindStatic().HasFound);
        Finds.Nothing(FindDecoy());
    }

    [Fact]
    public void ManyActions_Scroll()
    {
        const int numMenuItems = 100;
        Widget child = GetChild();
        _tester.PumpWidget(new CupertinoApp(
            home: new CupertinoPageScaffold(
                child: new MediaQuery(
                    data: new MediaQueryData(Size: new Size(100.0, 100.0)),
                    child: new CupertinoContextMenu(
                        actions:
                        [
                            .. Enumerable.Range(0, numMenuItems).Select(index => new CupertinoContextMenuAction(
                                child: new Text($"Item {index}"),
                                onPressed: () => { })),
                        ],
                        child: child)))));

        Open(child);
        Finds.OneWidget(Find.ByType<CupertinoContextMenu>());
        Finds.OneWidget(Find.Text("Item 0"));
        Finds.OneWidget(Find.Text("Item 1"));
        Finder scrollable = Find.ByType<Scrollable>();
        Finds.OneWidget(scrollable);
        Finds.OneWidget(Find.ByType<CupertinoScrollbar>());

        _tester.Drag(scrollable, new Offset(0.0, -500.0));
        _tester.PumpAndSettle();
        Finds.OneWidget(Find.Text($"Item {numMenuItems - 1}"));

        _tester.Drag(scrollable, new Offset(0.0, 500.0));
        _tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Item 0"));
        Finds.OneWidget(Find.Text("Item 1"));
    }

    [Fact]
    public void PushingANewRoute_RemovesTheOverlay()
    {
        Widget child = GetChild();
        const string page = "Page 2";
        _tester.PumpWidget(new CupertinoApp(
            home: new Builder(context => new Center(
                child: new CupertinoContextMenu(
                    actions: [new CupertinoContextMenuAction(child: new Text("Test"))],
                    child: new GestureDetector(
                        onTap: () => Navigator.Of(context).Push(new CupertinoPageRoute<object>(
                            builder: _ => new CupertinoPageScaffold(child: new Text(page)))),
                        child: child))))));

        Finds.Nothing(FindDecoy());
        TestGesture gesture = _tester.StartGesture(
            _tester.GetCenter(Find.ByWidget(child)),
            PointerDeviceKind.Touch);
        _tester.Pump();
        _tester.Pump(TimeSpan.FromMilliseconds(300));
        Finds.Nothing(Find.Text(page));

        // The inner tap wins and pushes the page while the decoy is up.
        _tester.Pump(TimeSpan.FromMilliseconds(300));
        gesture.Up();
        _tester.Pump();
        _tester.Pump(TimeSpan.FromMilliseconds(300));
        Finds.OneWidget(Find.Text(page));
        Finds.OneWidget(Find.ByWidget(child));
    }

    [Fact]
    public void RemovingTheMenu_RemovesTheOverlay()
    {
        Widget child = GetChild();
        bool removed = false;
        StateSetter? setState = null;
        _tester.PumpWidget(new CupertinoApp(
            home: new StatefulBuilder((_, stateSetter) =>
            {
                setState = stateSetter;
                return new Center(
                    child: removed
                        ? new SizedBox()
                        : new CupertinoContextMenu(
                            actions: [new CupertinoContextMenuAction(child: new Text("Test"), onPressed: () => { })],
                            child: child));
            })));

        TestGesture gesture = _tester.StartGesture(
            _tester.GetCenter(Find.ByWidget(child)),
            PointerDeviceKind.Touch);
        _tester.Pump();
        _tester.Pump(TimeSpan.FromMilliseconds(500));
        Finds.OneWidget(FindDecoyChild(child));

        setState!(() => removed = true);
        gesture.Up();
        _tester.PumpAndSettle();
        Finds.Nothing(Find.ByWidget(child));
    }

    [Theory]
    [InlineData(600.0, 800.0, -1.0, "start")]
    [InlineData(600.0, 800.0, 0.0, "center")]
    [InlineData(600.0, 800.0, 1.0, "end")]
    [InlineData(800.0, 600.0, -1.0, "start")]
    [InlineData(800.0, 600.0, 0.0, "start")]
    [InlineData(800.0, 600.0, 1.0, "end")]
    public void SheetShrinksTowardsItsAlignment(double width, double height, double alignmentX, string expected)
    {
        var screenSize = new Size(width, height);
        _tester.Binding.SetSurfaceSize(screenSize);
        Widget child = GetChild();
        _tester.PumpWidget(GetContextMenu(
            alignment: new Alignment(alignmentX, 0.0),
            screenSize: screenSize,
            child: child));
        Open(child);

        Finder sheetFinder = Find.ByType<ContextMenuSheet>();
        Rect initial = _tester.GetRect(sheetFinder);
        _tester.Pump();
        _tester.Fling(FindStaticChild(child), new Offset(0.0, 50.0), 1000.0);
        _tester.Pump();
        _tester.Pump(TimeSpan.FromMilliseconds(50));

        Rect shrunk = _tester.GetRect(sheetFinder);
        Assert.True(shrunk.Width < initial.Width);
        Assert.True(shrunk.Height < initial.Height);
        switch (expected)
        {
            case "start":
                Assert.Equal(initial.Left, shrunk.Left, 1e-3);
                break;
            case "center":
                Assert.Equal(initial.Center.Dx, shrunk.Center.Dx, 1e-3);
                break;
            default:
                Assert.Equal(initial.Right, shrunk.Right, 1e-3);
                break;
        }

        _tester.PumpAndSettle();
    }

    [Theory]
    [InlineData(300.0, 350.0, 300.0, 260.0)]
    [InlineData(350.0, 300.0, 500.0, 60.0)]
    public void Preview_RespectsTheAvailableScreenWidth(
        double width,
        double height,
        double childWidth,
        double expectedWidth)
    {
        _tester.Binding.SetSurfaceSize(new Size(width, height));
        Widget child = GetChild(width: childWidth);
        _tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(Size: new Size(width, height)),
            child: new CupertinoApp(
                home: new Center(
                    child: new CupertinoContextMenu(
                        actions: [new CupertinoContextMenuAction(child: new Text("Test"), onPressed: () => { })],
                        child: child)))));

        TestGesture gesture = _tester.StartGesture(
            _tester.GetCenter(Find.ByWidget(child)),
            PointerDeviceKind.Touch);
        _tester.Pump();
        _tester.Pump(TimeSpan.FromMilliseconds(500));
        gesture.Up();
        _tester.PumpAndSettle();

        Assert.Null(_tester.TakeException());
        Finds.OneWidget(FindStatic());
        Assert.Equal(expectedWidth, _tester.GetSize(FindFittedBox()).Width);
    }

    [Fact]
    public void ZeroArea_DoesNotCrash()
    {
        _tester.PumpWidget(new CupertinoApp(
            home: new Center(
                child: SizedBox.Shrink(
                    child: new CupertinoContextMenu(
                        actions: [new Text("X")],
                        child: new Text("Y"))))));
        Assert.Equal(default, _tester.GetSize(Find.ByType<CupertinoContextMenu>()));
        Assert.Null(_tester.TakeException());
    }
}
