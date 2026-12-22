using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.PageTransitionTestHelpers;
using static Plumix.Tests.SemanticsMatchers;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/drawer_test.dart, dialog_test.dart (material_ui 1.11.1): the tests the
// 1.0.0 -> 1.11.1 delta added.

[Collection(SchedulerTestCollection.Name)]
public sealed class DrawerDartParityTests
{
    private readonly LabeledGlobalKey<ScaffoldState> _scaffoldKey = new("scaffold");

    private ScaffoldState Scaffold => _scaffoldKey.CurrentState!;

    private static void Settle(FrameworkDartTester tester)
    {
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DrawerControlTest(bool useMaterial3)
    {
        using var tester = new FrameworkDartTester();
        BuildContext savedContext = null!;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: useMaterial3),
            home: new Builder(context =>
            {
                savedContext = context;
                return new Scaffold(drawer: new Drawer(child: new ListView(children:
                [
                    new DrawerHeader(child: new Text("header")),
                    new ListTile(title: new Text("Archive")),
                ])));
            })));
        Finds.Nothing(Find.Text("Archive"));

        tester.State<ScaffoldState>().OpenDrawer();
        tester.Pump();
        Finds.OneWidget(Find.Text("Archive"));
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.OneWidget(Find.Text("Archive"));

        Navigator.Pop(savedContext);
        tester.Pump();
        Finds.OneWidget(Find.Text("Archive"));
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.Nothing(Find.Text("Archive"));
    }

    [Fact]
    public void DrawerTapTest()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            key: _scaffoldKey,
            drawer: new Text("drawer"),
            body: new Container())));
        tester.Pump();
        Finds.Nothing(Find.Text("drawer"));
        Scaffold.OpenDrawer();
        tester.Pump();
        Finds.OneWidget(Find.Text("drawer"));
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.OneWidget(Find.Text("drawer"));

        tester.Tap(Find.Text("drawer"));
        Settle(tester);
        Finds.OneWidget(Find.Text("drawer"));

        tester.TapAt(new Offset(750.0, 100.0)); // on the mask
        tester.Pump();
        tester.Pump(Ms(10));
        Finds.OneWidget(Find.Text("drawer"));
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.Nothing(Find.Text("drawer"));
    }

    [Fact]
    public void DrawerHoverTest()
    {
        using var tester = new FrameworkDartTester();
        var logs = new List<string>();
        TestGesture gesture = tester.CreateGesture(PointerDeviceKind.Mouse);
        gesture.AddPointer(new Offset(100, 100));
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            key: _scaffoldKey,
            drawer: new Text("drawer"),
            body: new Align(alignment: Alignment.TopLeft, child: new MouseRegion(
                onEnter: _ => logs.Add("enter"),
                onHover: _ => logs.Add("hover"),
                onExit: _ => logs.Add("exit"),
                child: new SizedBox(width: 10, height: 10))))));

        void ExpectHover(double position, params string[] expected)
        {
            gesture.MoveTo(new Offset(position, position));
            tester.Pump();
            Assert.Equal(expected, logs);
            logs.Clear();
        }

        Assert.Empty(logs);
        // When the drawer is closed, hover is interactable.
        ExpectHover(5, "enter", "hover");
        ExpectHover(20, "exit");

        // When the drawer is open, hover is uninteractable.
        Scaffold.OpenDrawer();
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.OneWidget(Find.Text("drawer"));
        ExpectHover(5);
        ExpectHover(20);

        // Close the drawer: hover is interactable again.
        tester.TapAt(new Offset(750.0, 100.0));
        Settle(tester);
        Finds.Nothing(Find.Text("drawer"));
        ExpectHover(5, "enter", "hover");
        ExpectHover(20, "exit");
    }

    [Fact]
    public void CloseDrawerWithNavigatorPop()
    {
        using var tester = new FrameworkDartTester();
        bool buttonPressed = false;
        tester.PumpWidget(new MaterialApp(home: new Builder(context => new Scaffold(
            key: _scaffoldKey,
            drawer: new Drawer(child: new ListView(children:
            [
                new Text("drawer"),
                new TextButton(child: new Text("close"), onPressed: () => Navigator.Pop(context)),
            ])),
            body: new TextButton(child: new Text("button"), onPressed: () => buttonPressed = true)))));

        Scaffold.OpenDrawer();
        tester.Pump();
        Finds.OneWidget(Find.Text("drawer"));
        tester.Pump(Ms(100));
        tester.Tap(Find.Text("close"));
        Settle(tester);
        Finds.Nothing(Find.Text("drawer"));

        tester.Tap(Find.Text("button"));
        Assert.True(buttonPressed);
    }

    [Theory]
    [InlineData(TextDirection.Ltr)]
    [InlineData(TextDirection.Rtl)]
    public void DrawerClosingCanBeCanceledByGesture(TextDirection direction)
    {
        using var tester = new FrameworkDartTester();
        bool ltr = direction == TextDirection.Ltr;
        tester.PumpWidget(new MaterialApp(home: new Directionality(direction, new Scaffold(
            drawerDragStartBehavior: DragStartBehavior.Down,
            key: _scaffoldKey,
            drawer: new Drawer(child: new ListView(children:
            [
                new Text("drawer"),
                new Container(height: 1000.0, color: MaterialColors.Blue[500]),
            ])),
            body: new Container()))));

        // The distance the drawer's outer edge is off the screen.
        double Hidden()
        {
            Rect rect = tester.GetRect(Find.Text("drawer"));
            return ltr ? -rect.Left : rect.Right - 800.0;
        }

        Offset At(double x) => new(ltr ? x : 800.0 - x, 100.0);

        Finds.Nothing(Find.Text("drawer"));
        Scaffold.OpenDrawer();
        Settle(tester);
        Finds.OneWidget(Find.Text("drawer"));

        tester.TapAt(At(750.0)); // on the mask
        tester.Pump();
        tester.Pump(Ms(10));
        double hidden = Hidden();
        Assert.True(hidden > 0.0);

        TestGesture gesture = tester.StartGesture(At(100.0), PointerDeviceKind.Touch);
        tester.Pump();
        tester.Pump(Ms(10));
        Assert.Equal(hidden, Hidden());

        gesture.MoveBy(new Offset(ltr ? 50.0 : -50.0, 0.0));
        Settle(tester);
        Assert.Equal(0.0, Hidden());
        gesture.Up();
    }

    [Theory]
    [InlineData(TargetPlatform.IOS, true)]
    [InlineData(TargetPlatform.MacOS, true)]
    [InlineData(TargetPlatform.Android, false)]
    public void DismissibleDrawerBarrierSemantics(TargetPlatform platform, bool visible)
    {
        // On Android the back button is used to dismiss the drawer, so its barrier is hidden.
        using var scope = new PlatformScope(platform);
        using var tester = new FrameworkDartTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            key: _scaffoldKey,
            drawer: new Drawer(),
            body: new Container())));
        Scaffold.OpenDrawer();
        tester.Pump(Ms(100));

        List<SemanticsData> nodes = AllData(tester.SemanticsRootNode!);
        Assert.Equal(visible, nodes.Any(data => data.HasAction(SemanticsActions.Tap)));
        Assert.Equal(visible, nodes.Any(data => data.Label == "Dismiss"));
        handle.Dispose();
    }

    [Fact]
    public void DrawerContainsRouteSemanticsFlags()
    {
        using var scope = new PlatformScope(TargetPlatform.Android);
        using var tester = new FrameworkDartTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            key: _scaffoldKey,
            drawer: new Drawer(),
            body: new Container())));
        Scaffold.OpenDrawer();
        tester.Pump();
        tester.Pump(Ms(100));

        Assert.Contains(AllData(tester.SemanticsRootNode!), data => data.Label == "Navigation menu"
            && data.Flags.HasFlag(SemanticsFlags.ScopesRoute)
            && data.Flags.HasFlag(SemanticsFlags.NamesRoute));
        handle.Dispose();
    }

    private static List<SemanticsData> AllData(SemanticsNode node)
    {
        var result = new List<SemanticsData> { node.GetSemanticsData() };
        node.VisitChildren(child =>
        {
            result.AddRange(AllData(child));
            return true;
        });
        return result;
    }

    [Fact]
    public void DrawerHeaderProvidesHeaderSemantics()
    {
        using var tester = new FrameworkDartTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            body: new DrawerHeader(child: new Text("Drawer Title")))));
        ExpectSemantics(tester.GetSemantics(Find.ByType<DrawerHeader>()), MatchesSemantics(
            isHeader: true,
            label: "Drawer Title",
            textDirection: TextDirection.Ltr));
        handle.Dispose();
    }

    private static ModalRoute PushSecondPage(FrameworkDartTester tester, bool endDrawer)
    {
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(platform: TargetPlatform.IOS),
            home: new Scaffold(body: new Center(child: new Text("Home")))));
        var drawer = new Drawer(child: new Text("Drawer Item"));
        _ = NavigatorOf(tester).Push(new MaterialPageRoute(_ => new Scaffold(
            appBar: new AppBar(title: new Text("Second")),
            drawer: endDrawer ? null : drawer,
            endDrawer: endDrawer ? drawer : null,
            body: new Center(child: new Text("Second Body")))));
        tester.PumpAndSettle();
        return ModalRoute.Of(tester.Element(Find.Text("Second Body")));
    }

    private static ScaffoldState SecondScaffold(FrameworkDartTester tester) =>
        Plumix.Material.Scaffold.Of(tester.Element(Find.Text("Second Body")));

    [Fact]
    public void DrawerDoubleTapToCloseDoesNotLeakLocalHistoryEntry()
    {
        using var tester = new FrameworkDartTester();
        ModalRoute route = PushSecondPage(tester, endDrawer: true);
        SecondScaffold(tester).OpenEndDrawer();
        tester.PumpAndSettle();

        // Rapid double tap on the scrim, the second one when the drawer is more than half closed.
        tester.StartGesture(new Offset(10.0, 200.0), PointerDeviceKind.Touch).Up();
        tester.Pump();
        tester.Pump(Ms(150));
        tester.StartGesture(new Offset(10.0, 200.0), PointerDeviceKind.Touch).Up();
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Drawer Item"));
        Assert.False(route.WillHandlePopInternally);

        // The back swipe works again.
        TestGesture swipe = tester.StartGesture(new Offset(5.0, 200.0), PointerDeviceKind.Touch);
        swipe.MoveBy(new Offset(500.0, 0.0));
        swipe.Up();
        tester.Pump();
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Home"));
        Finds.Nothing(Find.Text("Second Body"));
    }

    [Fact]
    public void DrawerDragWhileClosingDoesNotLeakLocalHistoryEntry()
    {
        using var tester = new FrameworkDartTester();
        ModalRoute route = PushSecondPage(tester, endDrawer: false);
        SecondScaffold(tester).OpenDrawer();
        tester.PumpAndSettle();
        Assert.True(route.WillHandlePopInternally);

        SecondScaffold(tester).CloseDrawer();
        tester.Pump();
        tester.Pump(Ms(100));

        // Grabbing the closing drawer adds the history entry back.
        TestGesture gesture = tester.StartGesture(new Offset(50.0, 200.0), PointerDeviceKind.Touch);
        tester.Pump();
        Assert.True(route.WillHandlePopInternally);

        gesture.MoveBy(new Offset(-20.0, 0.0));
        tester.Pump();
        gesture.Up();
        tester.Pump();
        Assert.False(route.WillHandlePopInternally);
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Drawer Item"));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DragUsesTheWidthOfTheLaidOutDrawer(bool startOpen)
    {
        // C#-only: Dart's `_width` is the 304 estimate until the drawer is laid out, then its real width.
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new DrawerController(
            isDrawerOpen: startOpen,
            alignment: DrawerAlignment.Start,
            child: new SizedBox(width: 200, child: new Text("narrow")))));
        double direction = startOpen ? -1.0 : 1.0;

        TestGesture gesture = tester.StartGesture(new Offset(startOpen ? 180 : 2, 120), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(30 * direction, 0));
        tester.Pump();
        gesture.MoveBy(new Offset(120 * direction, 0));
        tester.Pump(TimeSpan.FromSeconds(1));
        gesture.Cancel();
        tester.PumpAndSettle();

        // 120 of 200 is past the middle, 120 (plus the first 30) of 304 would not be.
        Finds.NWidgets(Find.Text("narrow"), startOpen ? 0 : 1);
    }

    [Fact]
    public void FullscreenDialogMaterialExtendsBehindTheKeyboardAndItsChildStaysAboveIt()
    {
        using var tester = new FrameworkDartTester();
        BuildContext childContext = null!;
        Dialog dialog = Dialog.Fullscreen(child: new Builder(context =>
        {
            childContext = context;
            return new Placeholder();
        }));
        Finder material = Find.Descendant(of: Find.ByType<Dialog>(), matching: Find.ByType<Material.Material>());
        var screen = Rect.FromLTRB(0.0, 0.0, 800.0, 600.0);

        tester.PumpWidget(new MediaQuery(
            new MediaQueryData(ViewInsets: EdgeInsets.Only(bottom: 200.0)),
            dialog));
        tester.PumpAndSettle();
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 800.0, 400.0), tester.GetRect(Find.ByType<Placeholder>()));
        Assert.Equal(EdgeInsets.Zero, MediaQuery.ViewInsetsOf(childContext));
        Assert.Equal(screen, tester.GetRect(material));

        // Hiding the keyboard gives the child the whole screen back.
        tester.PumpWidget(new MediaQuery(new MediaQueryData(), dialog));
        tester.PumpAndSettle();
        Assert.Equal(screen, tester.GetRect(Find.ByType<Placeholder>()));
        Assert.Equal(screen, tester.GetRect(material));
    }
}
