// Dart parity source: cupertino_ui/lib/src/tab_scaffold.dart; ports the cases of
// cupertino-ui-src/test/tab_scaffold_test.dart that CupertinoTabScaffoldTests does not cover.

using Plumix.Cupertino;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoTabScaffoldDartParityTests : IDisposable
{
    private readonly FrameworkDartTester _tester;

    public CupertinoTabScaffoldDartParityTests()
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

    // Upstream counts paints of a CustomPaint; so does this painter.
    private sealed class CallbackPainter(Action onPaint) : CustomPainter
    {
        public override void Paint(PaintingContext context, Size size) => onPaint();

        public override bool ShouldRepaint(CustomPainter oldDelegate) => true;
    }

    private sealed class MockTabController(int initialIndex) : CupertinoTabController(initialIndex)
    {
        public int NumOfListeners { get; private set; }

        public override void AddListener(Action listener)
        {
            NumOfListeners++;
            base.AddListener(listener);
        }

        public override void RemoveListener(Action listener)
        {
            NumOfListeners--;
            base.RemoveListener(listener);
        }
    }

    private static CupertinoTabBar TabBar(int count = 2) => new(items:
    [
        .. Enumerable.Range(1, count).Select(index => new BottomNavigationBarItem(
            icon: new ImageIcon(null),
            label: $"Tab {index}")),
    ]);

    private static CupertinoTabScaffold PaintingScaffold(
        List<int> painted,
        CupertinoTabController? controller,
        int count) => new(
        tabBar: TabBar(count),
        controller: controller,
        tabBuilder: (_, index) => new CustomPaint(
            painter: new CallbackPainter(() => painted.Add(index)),
            child: new Text($"Page {index + 1}")));

    // Flutter: 'Do not affect focus order in the route'
    [Fact]
    public void DoesNotAffectFocusOrderInTheRoute()
    {
        FocusNode[] nodes = [new(), new(), new(), new()];
        _tester.PumpWidget(new CupertinoApp(home: new CupertinoTabScaffold(
            tabBar: TabBar(),
            tabBuilder: (_, index) => new Column(children:
            [
                new CupertinoTextField(focusNode: nodes[index * 2], placeholder: "TextField 1"),
                new CupertinoTextField(focusNode: nodes[(index * 2) + 1], placeholder: "TextField 2"),
            ]))));
        int Focused() => Array.IndexOf(nodes, nodes.Single(node => node.HasFocus));
        Assert.DoesNotContain(nodes, node => node.HasFocus);

        _tester.Tap(Find.WidgetWithText<CupertinoTextField>("TextField 2"));
        Assert.Equal(1, Focused());

        _tester.Tap(Find.Text("Tab 2"));
        _tester.Pump();
        _tester.Tap(Find.WidgetWithText<CupertinoTextField>("TextField 1"));
        Assert.Equal(2, Focused());

        // Upon going back to tab 1, the item that previously had the focus (TextField 2) gets it back.
        _tester.Tap(Find.Text("Tab 1"));
        _tester.Pump();
        Assert.Equal(1, Focused());
    }

    // Dart names the scope of each tab.
    [Fact]
    public void TabFocusScopesAreLabelled()
    {
        _tester.PumpWidget(new CupertinoApp(home: new CupertinoTabScaffold(
            tabBar: TabBar(),
            tabBuilder: (_, index) => new Text($"Page {index}"))));
        FocusScope scope = _tester.Widget<FocusScope>(Find.Ancestor(
            of: Find.Text("Page 0"),
            matching: Find.ByType<FocusScope>()).First);
        Assert.Equal("CupertinoTabScaffold Tab 0", scope.FocusScopeNode!.DebugLabel);
    }

    // Flutter: 'Tab bar respects themes'
    [Fact]
    public void TabBarRespectsThemes()
    {
        void PumpApp(CupertinoThemeData? theme) => _tester.PumpWidget(new CupertinoApp(
            theme: theme,
            home: new CupertinoTabScaffold(tabBar: TabBar(), tabBuilder: (_, _) => new Placeholder())));
        Color? BarColor() => ((BoxDecoration)_tester.Widget<DecoratedBox>(Find.Descendant(
            of: Find.ByType<CupertinoTabBar>(),
            matching: Find.ByType<DecoratedBox>())).Decoration).Color;
        Color? LabelColor(string label) => _tester.Widget<RichText>(Find.Descendant(
            of: Find.Text(label),
            matching: Find.ByType<RichText>())).Text.Style!.Color;

        PumpApp(null);
        ColorMatchers.AssertSameColorAs(new Color(0xF0F9F9F9), BarColor());
        _tester.Tap(Find.Text("Tab 2"));
        _tester.Pump();

        // Tab 2 is still selected after changing the theme.
        PumpApp(new CupertinoThemeData(
            brightness: Brightness.Dark,
            primaryColor: CupertinoColors.DestructiveRed));
        ColorMatchers.AssertSameColorAs(new Color(0xF01D1D1D), BarColor());
        ColorMatchers.AssertSameColorAs(new Color(0xFF757575), LabelColor("Tab 1"));
        ColorMatchers.AssertSameColorAs(CupertinoColors.SystemRed.DarkColor, LabelColor("Tab 2"));
    }

    // Flutter: 'Tab and page scaffolds do not double stack view insets'
    [Fact]
    public void TabAndPageScaffoldsDoNotDoubleStackViewInsets()
    {
        BuildContext? innerContext = null;
        _tester.PumpWidget(new CupertinoApp(home: new MediaQuery(
            data: new MediaQueryData(ViewInsets: EdgeInsets.Only(bottom: 200)),
            child: new CupertinoTabScaffold(
                tabBar: TabBar(),
                tabBuilder: (_, _) => new CupertinoPageScaffold(child: new Builder(context =>
                {
                    innerContext = context;
                    return new Placeholder();
                }))))));

        Assert.Equal(Rect.FromLTWH(0, 0, 800, 400), _tester.GetRect(Find.ByType<Placeholder>()));
        Assert.Equal(0, MediaQuery.Of(innerContext!).Padding.Bottom);
    }

    // Flutter: 'If a controller is initially provided then the parent stops doing so for rebuilds, a new instance
    // of CupertinoTabController should be created and used by the widget, ...'
    [Fact]
    public void RemovingTheControllerCreatesAnInternalOne()
    {
        var tabsPainted = new List<int>();
        var oldController = new CupertinoTabController();
        _tester.PumpWidget(new CupertinoApp(home: PaintingScaffold(tabsPainted, oldController, 10)));
        Assert.Equal([0], tabsPainted);

        _tester.PumpWidget(new CupertinoApp(home: PaintingScaffold(tabsPainted, null, 10)));
        Assert.Equal([0, 0], tabsPainted);

        _tester.Tap(Find.Text("Tab 2"));
        _tester.Pump();
        Assert.Equal([0, 0, 1], tabsPainted);

        // Changing the index of the old controller does not matter any more.
        oldController.Index = 10;
        _tester.Pump();
        Assert.Equal([0, 0, 1], tabsPainted);
        oldController.Dispose();
    }

    // Flutter: 'A controller can control more than one CupertinoTabScaffold, removal of listeners does not break
    // the controller'
    [Fact]
    public void AControllerCanControlMoreThanOneScaffold()
    {
        var painted0 = new List<int>();
        var painted1 = new List<int>();
        var controller = new MockTabController(2);
        void PumpScaffolds(params List<int>[] painted) => _tester.PumpWidget(new CupertinoApp(
            home: new CupertinoPageScaffold(child: new Stack(
                children: [.. painted.Select(list => PaintingScaffold(list, controller, 3))]))));

        PumpScaffolds(painted0, painted1);
        Assert.Equal([2], painted0);
        Assert.Equal([2], painted1);
        Assert.Equal(2, controller.NumOfListeners);

        controller.Index = 0;
        _tester.Pump();
        Assert.Equal([2, 0], painted0);
        Assert.Equal([2, 0], painted1);

        // Removing one of the scaffolds works.
        controller.Index = 1;
        PumpScaffolds(painted0);
        Assert.Equal([2, 0, 1], painted0);
        Assert.Equal([2, 0], painted1);
        Assert.Equal(1, controller.NumOfListeners);

        // Replacing the controller works.
        controller.Dispose();
        controller = new MockTabController(2);
        PumpScaffolds(painted0);
        Assert.Equal([2, 0, 1, 2], painted0);
        Assert.Equal([2, 0], painted1);
        Assert.Equal(1, controller.NumOfListeners);
    }

    // Flutter: 'Does not lose state when focusing on text input'
    [Fact]
    public void DoesNotLoseStateWhenFocusingOnTextInput()
    {
        Widget Build(double bottomInset) => new MediaQuery(
            data: new MediaQueryData(
                Size: new Size(800, 600),
                ViewInsets: EdgeInsets.Only(bottom: bottomInset)),
            child: new CupertinoApp(home: new CupertinoTabScaffold(
                tabBar: TabBar(),
                tabBuilder: (_, _) => new CupertinoTextField())));
        _tester.PumpWidget(Build(0));
        EditableText.EditableTextState state =
            _tester.State<EditableText.EditableTextState>(Find.ByType<EditableText>());
        _tester.EnterText(Find.ByType<CupertinoTextField>(), "don't lose me");

        _tester.PumpWidget(Build(100));
        Assert.Same(state, _tester.State<EditableText.EditableTextState>(Find.ByType<EditableText>()));
        Finds.OneWidget(Find.Text("don't lose me"));
    }

    // Flutter: 'switch from internal to external controller with state restoration'
    [Fact]
    public void SwitchFromInternalToExternalControllerWithStateRestoration()
    {
        void PumpApp(CupertinoTabController? controller) => _tester.PumpWidget(new CupertinoApp(
            restorationScopeId: "app",
            home: new CupertinoTabScaffold(
                controller: controller,
                restorationId: "scaffold",
                tabBar: TabBar(4),
                tabBuilder: (_, index) => new Text($"Content {index}"))));
        void ExpectContent(int visible)
        {
            for (int index = 0; index < 4; index++)
            {
                Finds.NWidgets(Find.Text($"Content {index}"), index == visible ? 1 : 0);
            }
        }

        PumpApp(null);
        ExpectContent(0);
        _tester.Tap(Find.Text("Tab 3"));
        _tester.PumpAndSettle();
        ExpectContent(2);

        PumpApp(new CupertinoTabController(initialIndex: 3));
        ExpectContent(3);
        PumpApp(null);
        ExpectContent(0);
    }
}
