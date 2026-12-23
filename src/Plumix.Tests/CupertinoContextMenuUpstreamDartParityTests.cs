using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: cupertino_ui/test/context_menu_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoContextMenuUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly double KOpenScale = 1.15;

    private static Widget GetChild(double width = 300.0, double height = 100.0)
    {
        return new Container(width: width, height: height, color: CupertinoColors.ActiveOrange);
    }

    private static List<Widget> GetActions(int number = 10)
    {
        return Enumerable.Range(0, number)
            .Select<int, Widget>(index => new CupertinoContextMenuAction(child: new Text($"Action {index}")))
            .ToList();
    }

    private static Widget GetBuilder(BuildContext context, Animation<double> animation)
    {
        return GetChild();
    }

    private static Widget GetContextMenu(Alignment? alignment = null, Size? screenSize = null, Widget? child = null)
    {
        Alignment alignmentValue = alignment ?? Alignment.Center;
        Size screenSizeValue = screenSize ?? new Size(800.0, 600.0);
        return new CupertinoApp(home: new CupertinoPageScaffold(child: new MediaQuery(
            data: new MediaQueryData(Size: screenSizeValue),
            child: new Align(
                alignment: alignmentValue,
                child: new CupertinoContextMenu(
                    actions: [
                        new CupertinoContextMenuAction(child: new Text($"CupertinoContextMenuAction {alignmentValue}"))
                    ],
                    child: child ?? GetChild())))));
    }

    private static Widget GetBuilderContextMenu(
        Alignment? alignment = null,
        Size? screenSize = null,
        CupertinoContextMenuBuilder? builder = null)
    {
        Alignment alignmentValue = alignment ?? Alignment.Center;
        Size screenSizeValue = screenSize ?? new Size(800.0, 600.0);
        return new CupertinoApp(home: new CupertinoPageScaffold(child: new MediaQuery(
            data: new MediaQueryData(Size: screenSizeValue),
            child: new Align(
                alignment: alignmentValue,
                child: CupertinoContextMenu.WithBuilder(
                    actions: [
                        new CupertinoContextMenuAction(child: new Text($"CupertinoContextMenuAction {alignmentValue}"))
                    ],
                    builder: builder ?? GetBuilder)))));
    }

    private static Finder FindDecoyChild(Widget child)
    {
        return Find.Descendant(
            of: Find.ByWidgetPredicate(w => w is DecoyChild),
            matching: Find.ByWidget(child));
    }

    private static Finder FindStatic()
    {
        return Find.Descendant(
            of: Find.ByType<CupertinoApp>(),
            matching: Find.ByWidgetPredicate(w => w is ContextMenuRouteStatic));
    }

    private static Finder FindStaticChild(Widget child)
    {
        return Find.Descendant(of: FindStatic(), matching: Find.ByWidget(child));
    }

    private static Finder FindFittedBox()
    {
        return Find.Descendant(of: FindStatic(), matching: Find.ByType<FittedBox>());
    }

    private static Finder FindStaticDefaultPreview()
    {
        return Find.Descendant(of: FindFittedBox(), matching: Find.ByType<ClipRSuperellipse>());
    }

    [Fact(DisplayName = "CupertinoContextMenu is in the correct position when within a nested navigator")]
    public void CupertinoContextMenuIsInTheCorrectPositionWhenWithinANestedNavigator()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget child = GetChild();
        tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(child: new MediaQuery(
            data: new MediaQueryData(Size: new Size(800, 600)),
            child: new Align(
                alignment: Alignment.BottomRight,
                child: new SizedBox(
                    width: 700,
                    height: 500,
                    child: new Navigator(onGenerateRoute: _ =>
                    {
                        return new CupertinoPageRoute<object?>(builder: _ => new Align(child: new CupertinoContextMenu(
                            actions: [new CupertinoContextMenuAction(child: new Text("CupertinoContextMenuAction"))],
                            child: child)));
                    })))))));
        Finds.OneWidget(Find.ByWidget(child));
        Rect childRect = tester.GetRect(Find.ByWidget(child));
        Finds.Nothing(Find.ByWidgetPredicate(w => w is DecoyChild));

        // Start a press on the child.
        TestGesture gesture = tester.StartGesture(childRect.Center, PointerDeviceKind.Touch);
        tester.Pump();

        // The _DecoyChild is showing directly on top of the child.
        Finds.OneWidget(FindDecoyChild(child));
        Rect decoyChildRect = tester.GetRect(FindDecoyChild(child));
        Assert.Equal(decoyChildRect, childRect);

        Finds.OneWidget(Find.ByWidgetPredicate(w => w is DecoyChild));

        // After a small delay, the _DecoyChild has begun to animate.
        tester.Pump(Ms(400));
        decoyChildRect = tester.GetRect(FindDecoyChild(child));
        Assert.NotEqual(decoyChildRect, childRect);

        // Eventually the decoy fully scales by _kOpenSize.
        tester.Pump(Ms(800));
        decoyChildRect = tester.GetRect(FindDecoyChild(child));
        Assert.NotEqual(decoyChildRect, childRect);
        Assert.Equal(childRect.Width * KOpenScale, decoyChildRect.Width);

        // Then the CupertinoContextMenu opens.
        tester.PumpAndSettle();
        gesture.Up();
        tester.PumpAndSettle();
        Finds.OneWidget(FindStatic());
    }

    [Fact(DisplayName =
        "CupertinoContextMenu with a basic builder opens and closes the same as when providing a child")]
    public void CupertinoContextMenuWithABasicBuilderOpensAndClosesTheSameAsWhenProvidingAChild()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget child = GetChild();
        tester.PumpWidget(GetBuilderContextMenu(builder: (_, _) =>
        {
            return child;
        }));
        Finds.OneWidget(Find.ByWidget(child));
        Rect childRect = tester.GetRect(Find.ByWidget(child));
        Finds.Nothing(Find.ByWidgetPredicate(w => w is DecoyChild));

        // Start a press on the child.
        TestGesture gesture = tester.StartGesture(childRect.Center, PointerDeviceKind.Touch);
        tester.Pump();

        // The _DecoyChild is showing directly on top of the child.
        Finds.OneWidget(FindDecoyChild(child));
        Rect decoyChildRect = tester.GetRect(FindDecoyChild(child));
        Assert.Equal(decoyChildRect, childRect);

        Finds.OneWidget(Find.ByWidgetPredicate(w => w is DecoyChild));

        // After a small delay, the _DecoyChild has begun to animate.
        tester.Pump(Ms(400));
        decoyChildRect = tester.GetRect(FindDecoyChild(child));
        Assert.NotEqual(decoyChildRect, childRect);

        // Eventually the decoy fully scales by _kOpenSize.
        tester.Pump(Ms(800));
        decoyChildRect = tester.GetRect(FindDecoyChild(child));
        Assert.NotEqual(decoyChildRect, childRect);
        Assert.Equal(childRect.Width * KOpenScale, decoyChildRect.Width);

        // Then the CupertinoContextMenu opens.
        tester.PumpAndSettle();
        gesture.Up();
        tester.PumpAndSettle();
        Finds.OneWidget(FindStatic());
    }

    [DebugOnlyFact(DisplayName = "Hovering over Cupertino context menu updates cursor to clickable on Web")]
    public void HoveringOverCupertinoContextMenuUpdatesCursorToClickableOnWeb()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget child = GetChild();
        tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(child: new Center(
            child: new CupertinoContextMenu(
            actions: [new CupertinoContextMenuAction(child: new Text("CupertinoContextMenuAction One"))],
            child: child)))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: new Offset(10, 10));
        tester.PumpAndSettle();
        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor(gesture));

        Offset contextMenu = tester.GetCenter(Find.ByWidget(child));
        gesture.MoveTo(contextMenu);
        tester.PumpAndSettle();
        Assert.Equal(
            false ? SystemMouseCursors.Click : SystemMouseCursors.Basic,
            ActiveCursor(gesture));
    }

    [Fact(DisplayName = "CupertinoContextMenu is in the correct position when within a Transform.scale")]
    public void CupertinoContextMenuIsInTheCorrectPositionWhenWithinATransformScale()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget child = GetChild();
        tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(child: new MediaQuery(
            data: new MediaQueryData(Size: new Size(800, 600)),
            child: Transform.Scale(
                scale: 0.5,
                child: new Align(child: new CupertinoContextMenu(
                    actions: [new CupertinoContextMenuAction(child: new Text("CupertinoContextMenuAction"))],
                    child: child)))))));
        Finds.OneWidget(Find.ByWidget(child));
        Rect childRect = tester.GetRect(Find.ByWidget(child));
        Finds.Nothing(Find.ByWidgetPredicate(w => w is DecoyChild));

        // Start a press on the child.
        TestGesture gesture = tester.StartGesture(childRect.Center, PointerDeviceKind.Touch);
        tester.Pump();

        // The _DecoyChild is showing directly on top of the child.
        Finds.OneWidget(FindDecoyChild(child));
        Rect decoyChildRect = tester.GetRect(FindDecoyChild(child));
        Assert.Equal(decoyChildRect, childRect);

        Finds.OneWidget(Find.ByWidgetPredicate(w => w is DecoyChild));

        // After a small delay, the _DecoyChild has begun to animate.
        tester.Pump(Ms(400));
        decoyChildRect = tester.GetRect(FindDecoyChild(child));
        Assert.NotEqual(decoyChildRect, childRect);

        // Eventually the decoy fully scales by _kOpenSize.
        tester.Pump(Ms(800));
        decoyChildRect = tester.GetRect(FindDecoyChild(child));
        Assert.NotEqual(decoyChildRect, childRect);
        Assert.Equal(childRect.Width * KOpenScale, decoyChildRect.Width);

        // Then the CupertinoContextMenu opens.
        tester.PumpAndSettle();
        gesture.Up();
        tester.PumpAndSettle();
        Finds.OneWidget(FindStatic());
    }

    [Fact(DisplayName = "Can close CupertinoContextMenu by background tap")]
    public void CanCloseCupertinoContextMenuByBackgroundTap()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget child = GetChild();
        tester.PumpWidget(GetContextMenu(child: child));

        // Open the CupertinoContextMenu
        Rect childRect = tester.GetRect(Find.ByWidget(child));
        TestGesture gesture = tester.StartGesture(childRect.Center, PointerDeviceKind.Touch);
        tester.PumpAndSettle();
        gesture.Up();
        tester.PumpAndSettle();
        Finds.OneWidget(FindStatic());

        // Tap and ensure that the CupertinoContextMenu is closed.
        tester.TapAt(new Offset(1.0, 1.0));
        tester.PumpAndSettle();
        Finds.Nothing(FindStatic());
    }

    [Fact(DisplayName = "Can close CupertinoContextMenu by dragging down")]
    public void CanCloseCupertinoContextMenuByDraggingDown()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget child = GetChild();
        tester.PumpWidget(GetContextMenu(child: child));

        // Open the CupertinoContextMenu
        Rect childRect = tester.GetRect(Find.ByWidget(child));
        TestGesture gesture = tester.StartGesture(childRect.Center, PointerDeviceKind.Touch);
        tester.PumpAndSettle();
        gesture.Up();
        tester.PumpAndSettle();
        Finds.OneWidget(FindStatic());

        // Drag down not far enough and it bounces back and doesn't close.
        Finds.OneWidget(FindStaticChild(child));
        Offset staticChildCenter = tester.GetCenter(FindStaticChild(child));
        TestGesture swipeGesture = tester.StartGesture(staticChildCenter, PointerDeviceKind.Touch);
        swipeGesture.MoveBy(new Offset(0.0, 100.0), timeStamp: Ms(100));
        tester.Pump();
        swipeGesture.Up();
        tester.Pump();
        Assert.True(tester.GetCenter(FindStaticChild(child)).Dy > staticChildCenter.Dy);
        tester.PumpAndSettle();
        Assert.Equal(staticChildCenter, tester.GetCenter(FindStaticChild(child)));
        Finds.OneWidget(FindStatic());

        // Drag down far enough and it does close.
        Finds.OneWidget(FindStaticChild(child));
        staticChildCenter = tester.GetCenter(FindStaticChild(child));
        swipeGesture = tester.StartGesture(staticChildCenter, PointerDeviceKind.Touch);
        swipeGesture.MoveBy(new Offset(0.0, 200.0), timeStamp: Ms(100));
        tester.Pump();
        swipeGesture.Up();
        tester.PumpAndSettle();
        Finds.Nothing(FindStatic());
    }

    [Fact(DisplayName = "Can close CupertinoContextMenu by flinging down")]
    public void CanCloseCupertinoContextMenuByFlingingDown()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget child = GetChild();
        tester.PumpWidget(GetContextMenu(child: child));

        // Open the CupertinoContextMenu
        Rect childRect = tester.GetRect(Find.ByWidget(child));
        TestGesture gesture = tester.StartGesture(childRect.Center, PointerDeviceKind.Touch);
        tester.PumpAndSettle();
        gesture.Up();
        tester.PumpAndSettle();
        Finds.OneWidget(FindStatic());

        // Fling up and nothing happens.
        Finds.OneWidget(FindStaticChild(child));
        tester.Fling(FindStaticChild(child), new Offset(0.0, -100.0), 1000.0);
        tester.PumpAndSettle();
        Finds.OneWidget(FindStaticChild(child));

        // Fling down to close the menu.
        Finds.OneWidget(FindStaticChild(child));
        tester.Fling(FindStaticChild(child), new Offset(0.0, 100.0), 1000.0);
        tester.PumpAndSettle();
        Finds.Nothing(FindStatic());
    }

    [Fact(DisplayName = "Backdrop is added using ModalRoute's filter parameter")]
    public void BackdropIsAddedUsingModalRouteSFilterParameter()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget child = GetChild();
        tester.PumpWidget(GetContextMenu(child: child));
        Finds.Nothing(Find.ByType<BackdropFilter>());

        // Open the CupertinoContextMenu
        Rect childRect = tester.GetRect(Find.ByWidget(child));
        TestGesture gesture = tester.StartGesture(childRect.Center, PointerDeviceKind.Touch);
        tester.PumpAndSettle();
        gesture.Up();
        tester.PumpAndSettle();
        Finds.OneWidget(FindStatic());
        Finds.OneWidget(Find.ByType<BackdropFilter>());
    }

    [Fact(DisplayName = "Preview widget should have the correct border radius")]
    public void PreviewWidgetShouldHaveTheCorrectBorderRadius()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget child = GetChild();
        tester.PumpWidget(GetContextMenu(child: child));

        // Open the CupertinoContextMenu.
        Rect childRect = tester.GetRect(Find.ByWidget(child));
        TestGesture gesture = tester.StartGesture(childRect.Center, PointerDeviceKind.Touch);
        tester.PumpAndSettle();
        gesture.Up();
        tester.PumpAndSettle();
        Finds.OneWidget(FindStatic());

        // Check border radius.
        Finds.OneWidget(FindStaticDefaultPreview());
        var previewWidget = (ClipRSuperellipse)tester.FirstWidget<Widget>(FindStaticDefaultPreview());
        Assert.Equal(BorderRadius.All(Radius.Circular(12.0)), previewWidget.BorderRadius);
    }

    [Fact(DisplayName = "CupertinoContextMenu width is correct")]
    public void CupertinoContextMenuWidthIsCorrect()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget child = GetChild();
        tester.PumpWidget(GetContextMenu(child: child));
        Finds.OneWidget(Find.ByWidget(child));
        Rect childRect = tester.GetRect(Find.ByWidget(child));
        Finds.Nothing(Find.ByWidgetPredicate(w => w is DecoyChild));

        // Start a press on the child.
        TestGesture gesture = tester.StartGesture(childRect.Center, PointerDeviceKind.Touch);
        tester.Pump();

        // The _DecoyChild is showing directly on top of the child.
        Finds.OneWidget(FindDecoyChild(child));
        Rect decoyChildRect = tester.GetRect(FindDecoyChild(child));
        Assert.Equal(decoyChildRect, childRect);

        Finds.OneWidget(Find.ByWidgetPredicate(w => w is DecoyChild));

        // After a small delay, the _DecoyChild has begun to animate.
        tester.Pump(Ms(400));
        decoyChildRect = tester.GetRect(FindDecoyChild(child));
        Assert.NotEqual(decoyChildRect, childRect);

        // Eventually the decoy fully scales by _kOpenSize.
        tester.Pump(Ms(800));
        decoyChildRect = tester.GetRect(FindDecoyChild(child));
        Assert.NotEqual(decoyChildRect, childRect);
        Assert.Equal(childRect.Width * KOpenScale, decoyChildRect.Width);

        // Then the CupertinoContextMenu opens.
        tester.PumpAndSettle();
        gesture.Up();
        tester.PumpAndSettle();
        Finds.OneWidget(FindStatic());

        // The CupertinoContextMenu has the correct width and height.
        CupertinoContextMenu widget = tester.Widget<CupertinoContextMenu>(Find.ByType<CupertinoContextMenu>());
        foreach (Widget action in widget.Actions)
        {
            // The value of the height is 80 because of the font and icon size.
            Assert.Equal(250.0, tester.GetSize(Find.ByWidget(action)).Width);
        }
    }

    [Fact(DisplayName = "CupertinoContextMenu scrolls correctly")]
    public void CupertinoContextMenuScrollsCorrectly()
    {
        using FrameworkDartTester tester = CreateTester();
        int numMenuItems = 100;
        Widget child = GetChild();
        tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(child: new MediaQuery(
            data: new MediaQueryData(Size: new Size(100, 100)),
            child: new CupertinoContextMenu(
                actions: Enumerable.Range(0, numMenuItems)
                    .Select<int, CupertinoContextMenuAction>(index =>
                    {
                        return new CupertinoContextMenuAction(child: new Text($"Item {index}"), onPressed: () => { });
                    })
                    .ToList(),
                child: child)))));

        // Open the CupertinoContextMenu.
        TestGesture gesture = tester.StartGesture(tester.GetCenter(Find.ByWidget(child)), PointerDeviceKind.Touch);
        tester.PumpAndSettle();
        gesture.Up();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByType<CupertinoContextMenu>());

        // Verify the first items are visible.
        Finds.OneWidget(Find.Text("Item 0"));
        Finds.OneWidget(Find.Text("Item 1"));

        // Find the scrollable part of the context menu.
        Finder scrollableFinder = Find.ByType<Scrollable>();
        Finds.OneWidget(scrollableFinder);

        // Verify a scrollbar is displayed.
        Finds.OneWidget(Find.ByType<CupertinoScrollbar>());

        // Scroll to the bottom.
        tester.Drag(scrollableFinder, new Offset(0, -500.0));
        tester.PumpAndSettle();

        // Verify the last item is visible.
        Finds.OneWidget(Find.Text($"Item {numMenuItems - 1}"));

        // Scroll back to the top.
        tester.Drag(scrollableFinder, new Offset(0, 500));
        tester.PumpAndSettle();

        // Verify the first items are still visible.
        Finds.OneWidget(Find.Text("Item 0"));
        Finds.OneWidget(Find.Text("Item 1"));
    }

    [Fact(DisplayName = "CupertinoContextMenu goldens in portrait orientation")]
    public void CupertinoContextMenuGoldensInPortraitOrientation()
    {
        using FrameworkDartTester tester = CreateTester();
        var portraitScreenSize = new Size(800.0, 900.0);
        tester.SetSurfaceSize(portraitScreenSize);
        AddTearDown(() => tester.SetSurfaceSize(null));

        Widget leftChild = GetChild(width: 200, height: 300);
        Widget rightChild = GetChild(width: 200, height: 300);
        Widget centerChild = GetChild(width: 200, height: 300);
        List<Widget> children = [leftChild, centerChild, rightChild];

        tester.PumpWidget(new CupertinoApp(home: GridView.Count(
            crossAxisCount: 3,
            children: children.Select<Widget, CupertinoContextMenu>(child =>
            {
                return new CupertinoContextMenu(actions: GetActions(), child: child);
            }).ToList())));

        void ExpectGolden(string name, Widget child)
        {
            // Open the child's CupertinoContextMenu.
            Rect childRect = tester.GetRect(Find.ByWidget(child));
            TestGesture gesture = tester.StartGesture(childRect.Center, PointerDeviceKind.Touch);
            tester.PumpAndSettle();
            gesture.Up();
            tester.PumpAndSettle();
            Finds.OneWidget(FindStatic());

            // Tap and ensure that the CupertinoContextMenu is closed.
            tester.TapAt(new Offset(1.0, 1.0));
            tester.PumpAndSettle();
            Finds.Nothing(FindStatic());
        }

        ExpectGolden("left", leftChild);
        ExpectGolden("center", centerChild);
        ExpectGolden("right", rightChild);
    }

    [Fact(DisplayName = "CupertinoContextMenu goldens in landscape orientation")]
    public void CupertinoContextMenuGoldensInLandscapeOrientation()
    {
        using FrameworkDartTester tester = CreateTester();
        var landscapeScreenSize = new Size(800.0, 600.0);
        tester.SetSurfaceSize(landscapeScreenSize);
        AddTearDown(() => tester.SetSurfaceSize(null));

        Widget leftChild = GetChild(width: 200, height: 300);
        Widget rightChild = GetChild(width: 200, height: 300);
        Widget centerChild = GetChild(width: 200, height: 300);
        List<Widget> children = [leftChild, centerChild, rightChild];

        tester.PumpWidget(new CupertinoApp(home: GridView.Count(
            crossAxisCount: 3,
            children: children.Select<Widget, CupertinoContextMenu>(child =>
            {
                return new CupertinoContextMenu(actions: GetActions(), child: child);
            }).ToList())));

        void ExpectGolden(string name, Widget child)
        {
            // Open the child's CupertinoContextMenu.
            Rect childRect = tester.GetRect(Find.ByWidget(child));
            TestGesture gesture = tester.StartGesture(childRect.Center, PointerDeviceKind.Touch);
            tester.PumpAndSettle();
            gesture.Up();
            tester.PumpAndSettle();
            Finds.OneWidget(FindStatic());

            // Tap and ensure that the CupertinoContextMenu is closed.
            tester.TapAt(new Offset(1.0, 1.0));
            tester.PumpAndSettle();
            Finds.Nothing(FindStatic());
        }

        ExpectGolden("left", leftChild);
        ExpectGolden("center", centerChild);
        ExpectGolden("right", rightChild);
    }

    [Fact(DisplayName = "CupertinoContextMenu respects available screen width - Portrait")]
    public void CupertinoContextMenuRespectsAvailableScreenWidthPortrait()
    {
        using FrameworkDartTester tester = CreateTester();
        var portraitScreenSize = new Size(300.0, 350.0);
        tester.SetSurfaceSize(portraitScreenSize);
        AddTearDown(() => tester.SetSurfaceSize(null));

        Widget child = GetChild();
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(Size: portraitScreenSize),
            child: new CupertinoApp(home: new Center(child: new CupertinoContextMenu(
                actions: [new CupertinoContextMenuAction(child: new Text("Test"), onPressed: () => { })],
                child: child)))));

        Finds.OneWidget(Find.ByWidget(child));
        Rect childRect = tester.GetRect(Find.ByWidget(child));

        // Start a press on the child.
        TestGesture gesture = tester.StartGesture(childRect.Center, PointerDeviceKind.Touch);
        tester.Pump();
        tester.Pump(Ms(500));
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Null(tester.TakeException());

        // Verify the child width is constrained correctly.
        Finds.OneWidget(FindStatic());
        Size fittedBoxSize = tester.GetSize(FindFittedBox());
        // availableWidth = 300.0 (screen width) - 2 * 20.0 (padding) = 260.0
        Assert.Equal(260.0, fittedBoxSize.Width);
    }

    [Fact(DisplayName = "CupertinoContextMenu respects available screen width - Landscape")]
    public void CupertinoContextMenuRespectsAvailableScreenWidthLandscape()
    {
        using FrameworkDartTester tester = CreateTester();
        var landscapeScreenSize = new Size(350.0, 300.0);
        tester.SetSurfaceSize(landscapeScreenSize);
        AddTearDown(() => tester.SetSurfaceSize(null));

        Widget child = GetChild(width: 500);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(Size: landscapeScreenSize),
            child: new CupertinoApp(home: new Center(child: new CupertinoContextMenu(
                actions: [new CupertinoContextMenuAction(child: new Text("Test"), onPressed: () => { })],
                child: child)))));

        Finds.OneWidget(Find.ByWidget(child));
        Rect childRect = tester.GetRect(Find.ByWidget(child));

        // Start a press on the child.
        TestGesture gesture = tester.StartGesture(childRect.Center, PointerDeviceKind.Touch);
        tester.Pump();
        tester.Pump(Ms(500));
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Null(tester.TakeException());

        // Verify the child width is constrained correctly.
        Finds.OneWidget(FindStatic());
        Size fittedBoxSize = tester.GetSize(FindFittedBox());
        // availableWidth = 350.0 (screen width) - 2 * 20.0 (padding) = 310.0
        // availableWidthForChild = 310.0 - 250.0 (menu width) = 60.0
        Assert.Equal(60.0, fittedBoxSize.Width);
    }
}
