using Plumix.Foundation;
using Plumix.Material;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.SemanticsMatchers;

// Dart parity source: material_ui/test/persistent_bottom_sheet_test.dart, drawer_button_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class MaterialPersistentBottomSheetDartParityTests
{
    private static readonly Key Content = new ValueKey<string>("content");

    // The scaffold's persistent bottom sheet is StandardBottomSheet -> BottomSheet -> Material.
    private static Finder SheetMaterial() => MaterialOf(Find.ByType<BottomSheet>());

    private static Finder MaterialOf(Finder sheet) =>
        Find.Descendant(of: sheet, matching: Find.ByType<Plumix.Material.Material>()).First;

    private static Widget Keyboard(double keyboardHeight, Widget child) => new MaterialApp(
        home: new MediaQuery(
            data: new MediaQueryData(ViewInsets: EdgeInsets.Only(bottom: keyboardHeight)),
            child: child));

    private static Widget BuildApp(
        double keyboardHeight,
        bool resizeToAvoidBottomInset = true,
        Widget? bottomNavigationBar = null,
        bool dockedButton = false,
        Widget? bottomSheet = null) => Keyboard(keyboardHeight, new Scaffold(
        resizeToAvoidBottomInset: resizeToAvoidBottomInset,
        bottomNavigationBar: bottomNavigationBar,
        floatingActionButton: dockedButton
            ? new FloatingActionButton(onPressed: () => { }, child: new Icon(Icons.Add))
            : null,
        floatingActionButtonLocation: dockedButton ? FloatingActionButtonLocation.CenterDocked : null,
        bottomSheet: bottomSheet ?? new SizedBox(
            key: Content,
            width: double.PositiveInfinity,
            height: 100.0,
            child: new Text("sheet"))));

    private static void AssertSpan(FrameworkDartTester tester, Finder finder, double top, double bottom)
    {
        Rect rect = tester.GetRect(finder);
        Assert.Equal((top, bottom), (rect.Top, rect.Bottom));
    }

    [Fact]
    public void SheetMaterialExtendsBehindTheKeyboardContentStaysAbove()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildApp(0.0));
        AssertSpan(tester, Find.ByKey(Content), 500, 600);
        AssertSpan(tester, SheetMaterial(), 500, 600);

        tester.PumpWidget(BuildApp(200.0));
        AssertSpan(tester, Find.ByKey(Content), 300, 400);
        AssertSpan(tester, SheetMaterial(), 300, 600);
    }

    [Fact]
    public void ResizeToAvoidBottomInsetFalseIsUnchanged()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildApp(200.0, resizeToAvoidBottomInset: false));
        AssertSpan(tester, Find.ByKey(Content), 500, 600);
        AssertSpan(tester, SheetMaterial(), 500, 600);
    }

    [Fact]
    public void SheetMaterialStopsAboveABottomNavigationBar()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildApp(200.0, bottomNavigationBar: new SizedBox(height: 50.0)));
        AssertSpan(tester, Find.ByKey(Content), 300, 400);
        AssertSpan(tester, SheetMaterial(), 300, 550);
    }

    [Fact]
    public void DockedFabStillStraddlesTheTopEdgeOfTheSheetContent()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildApp(0.0, dockedButton: true));
        Assert.Equal(500.0, tester.GetCenter(Find.ByType<FloatingActionButton>()).Dy);

        tester.PumpWidget(BuildApp(200.0, dockedButton: true));
        tester.PumpAndSettle();
        Assert.Equal(300.0, tester.GetCenter(Find.ByType<FloatingActionButton>()).Dy);
    }

    [Fact]
    public void KeyboardAppearingPreservesTheSheetContentStateAndFocus()
    {
        using var tester = new FrameworkDartTester();
        var focusNode = new FocusNode();
        Widget sheet = new SizedBox(height: 100.0, child: new TextField(focusNode: focusNode));
        tester.PumpWidget(BuildApp(0.0, bottomSheet: sheet));
        focusNode.RequestFocus();
        tester.Pump();
        Assert.True(focusNode.HasFocus);
        State before = tester.State<State>(Find.ByType<EditableText>());

        tester.PumpWidget(BuildApp(200.0, bottomSheet: sheet));
        tester.Pump();
        Assert.True(focusNode.HasFocus);
        Assert.Same(before, tester.State<State>(Find.ByType<EditableText>()));
        tester.PumpWidget(new SizedBox());
        focusNode.Dispose();
    }

    private static ScaffoldState ShowSheet(
        FrameworkDartTester tester,
        double contentHeight,
        BoxConstraints? constraints = null)
    {
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>("scaffold");
        tester.PumpWidget(Keyboard(200.0, new Scaffold(key: scaffoldKey, body: SizedBox.Expand())));
        scaffoldKey.CurrentState!.ShowBottomSheet(
            _ => new SizedBox(height: contentHeight, child: new Text("sheet")),
            constraints: constraints);
        tester.PumpAndSettle();
        return scaffoldKey.CurrentState;
    }

    [Fact]
    public void ShowBottomSheetSheetCanStillBeFlungClosedWithTheKeyboardUp()
    {
        using var tester = new FrameworkDartTester();
        ShowSheet(tester, 100.0);
        Assert.Equal(400.0, tester.GetRect(Find.Text("sheet")).Bottom);
        Assert.Equal(600.0, tester.GetRect(SheetMaterial()).Bottom);

        tester.Fling(Find.Text("sheet"), new Offset(0.0, 300.0), 2000.0);
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("sheet"));
    }

    [Fact]
    public void ShowBottomSheetSheetFollowsTheDragWithTheKeyboardUp()
    {
        const double materialHeight = 300.0;
        const double contentTop = 300.0;
        using var tester = new FrameworkDartTester();
        ShowSheet(tester, 100.0);
        Assert.Equal(contentTop, tester.GetRect(Find.Text("sheet")).Top);
        Assert.Equal(materialHeight, tester.GetRect(SheetMaterial()).Height);

        // The whole sheet moves with the finger.
        TestGesture gesture = tester.StartGesture(tester.GetCenter(Find.Text("sheet")), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, 20.0)); // Past the touch slop.
        tester.Pump();
        gesture.MoveBy(new Offset(0.0, 100.0));
        tester.Pump();
        Assert.Equal(contentTop + 100.0, tester.GetRect(Find.Text("sheet")).Top, 1e-6);

        // More than half of the content, but less than half of the whole sheet: springs back open.
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(contentTop, tester.GetRect(Find.Text("sheet")).Top);

        // More than half of the whole sheet: closes.
        tester.Drag(Find.Text("sheet"), new Offset(0.0, materialHeight * 0.75));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("sheet"));
    }

    [Fact]
    public void MaxHeightBoundsTheContentNotTheMaterialBehindTheKeyboard()
    {
        using var tester = new FrameworkDartTester();
        ShowSheet(tester, 400.0, new BoxConstraints(MaxHeight: 250.0));
        AssertSpan(tester, Find.Text("sheet"), 150.0, 400.0);
        AssertSpan(tester, SheetMaterial(), 150.0, 600.0);
    }

    [Fact]
    public void TapsInTheMaterialBehindTheKeyboardDoNotReachTheContent()
    {
        using var tester = new FrameworkDartTester();
        int tapCount = 0;
        tester.PumpWidget(BuildApp(200.0, bottomSheet: new SizedBox(
            height: 100.0,
            child: new GestureDetector(
                behavior: HitTestBehavior.Opaque,
                onTap: () => tapCount += 1,
                child: new Text("sheet")))));
        Assert.Equal(400.0, tester.GetRect(Find.Text("sheet")).Bottom);
        Assert.Equal(600.0, tester.GetRect(SheetMaterial()).Bottom);
        tester.TapAt(new Offset(400.0, 350.0));
        Assert.Equal(1, tapCount);
        tester.TapAt(new Offset(400.0, 500.0));
        Assert.Equal(1, tapCount);
    }

    [Fact]
    public void AScaffoldShorterThanTheKeyboardInsetKeepsTheSheetInsideItsBounds()
    {
        // A 250px tall Scaffold centered on the 600px screen, so it spans y 175..425.
        static Widget BuildNested(double keyboardHeight) => new MaterialApp(
            theme: ThemeData.Light with
            {
                BottomSheetTheme = new BottomSheetThemeData(Constraints: BoxConstraints.TightFor(height: 150.0)),
            },
            home: new MediaQuery(
                data: new MediaQueryData(ViewInsets: EdgeInsets.Only(bottom: keyboardHeight)),
                child: new Center(child: new SizedBox(
                    width: 320.0,
                    height: 250.0,
                    child: new Scaffold(
                        body: SizedBox.Expand(),
                        bottomSheet: SizedBox.Expand(key: Content))))));

        using var tester = new FrameworkDartTester();
        foreach (double keyboardHeight in new[] { 0.0, 200.0, 400.0, 0.0 })
        {
            tester.PumpWidget(BuildNested(keyboardHeight));
            tester.PumpAndSettle();
            Assert.Null(tester.TakeException());
            Assert.Equal(
                Math.Min(150.0, Math.Max(0.0, 250.0 - keyboardHeight)),
                tester.GetSize(Find.ByKey(Content)).Height);
            Assert.Equal(425.0, tester.GetRect(SheetMaterial()).Bottom);
            Assert.True(tester.GetRect(SheetMaterial()).Top >= 175.0);
        }
    }

    [Fact]
    public void ABottomSheetPassedAsScaffoldBottomSheetIsNotExtendedTwice()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildApp(200.0, bottomSheet: new BottomSheet(
            enableDrag: false,
            onClosing: () => { },
            builder: _ => new SizedBox(key: Content, width: double.PositiveInfinity, height: 100.0))));
        Finder sheets = Find.ByType<BottomSheet>();
        Finds.NWidgets(sheets, 2);
        Assert.Equal(400.0, tester.GetRect(Find.ByKey(Content)).Bottom);
        Assert.Equal(600.0, tester.GetRect(MaterialOf(sheets.First)).Bottom);
        Assert.Equal(400.0, tester.GetRect(MaterialOf(sheets.Last)).Bottom);
    }

    [Fact]
    public void DrawerButtonSemanticsReflectScaffoldDrawerOpenState()
    {
        using var tester = new FrameworkDartTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>("scaffold");
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            key: scaffoldKey,
            appBar: new AppBar(),
            drawer: new Drawer(),
            endDrawer: new Drawer())));
        tester.PumpAndSettle();

        void AssertExpanded(bool start, bool end)
        {
            foreach ((Finder button, bool expanded) in new[]
                     {
                         (Find.ByType<DrawerButton>(), start), (Find.ByType<EndDrawerButton>(), end),
                     })
            {
                ExpectSemantics(tester.GetSemantics(button), MatchesSemantics(
                    tooltip: "Open navigation menu",
                    isButton: true,
                    hasEnabledState: true,
                    isEnabled: true,
                    hasExpandedState: true,
                    isExpanded: expanded,
                    hasTapAction: true,
                    hasFocusAction: true,
                    isFocusable: true));
            }
        }

        AssertExpanded(start: false, end: false);
        scaffoldKey.CurrentState!.OpenDrawer();
        tester.PumpAndSettle();
        AssertExpanded(start: true, end: false);
        scaffoldKey.CurrentState.CloseDrawer();
        tester.PumpAndSettle();
        AssertExpanded(start: false, end: false);
        scaffoldKey.CurrentState.OpenEndDrawer();
        tester.PumpAndSettle();
        AssertExpanded(start: false, end: true);
        handle.Dispose();
    }
}
