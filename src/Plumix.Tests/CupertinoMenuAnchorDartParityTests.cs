// Dart parity source: cupertino_ui/lib/src/menu_anchor.dart; ports the cases of
// cupertino-ui-src/test/menu_anchor_test.dart that CupertinoMenuAnchorTests does not cover.

using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoMenuAnchorDartParityTests : IDisposable
{
    private static readonly Color DefaultLightTextColor = Color.FromRGBO(0, 0, 0, 0.96);
    private static readonly Color DefaultDarkTextColor = Color.FromRGBO(255, 255, 255, 0.96);
    private static readonly ValueKey<string> LeadingKey = new("leading_Key");
    private static readonly ValueKey<string> TrailingKey = new("trailing_Key");
    private static readonly ValueKey<string> ChildKey = new("child_Key");

    private readonly FrameworkDartTester _tester;
    private readonly MenuController _controller = new();

    public CupertinoMenuAnchorDartParityTests()
    {
        FocusManager.Instance.ResetForTests();
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.Android;
        _tester = new FrameworkDartTester();
        // flutter_test's default view, which the quantized dimensions below depend on.
        _tester.View.DevicePixelRatio = 3.0;
        _tester.View.PhysicalSize = new Size(2400.0, 1800.0);
    }

    public void Dispose()
    {
        _tester.PlatformDispatcher.ClearAccessibilityFeaturesTestValue();
        _tester.Dispose();
        PlatformDefaults.DebugIsWebOverride = null;
        PlatformDefaults.DebugTargetPlatformOverride = null;
        FocusManager.Instance.ResetForTests();
    }

    private sealed class AnchorButton : StatelessWidget
    {
        private readonly string _text;
        private readonly Action? _onPressed;
        private readonly Size? _size;
        private readonly FocusNode? _focusNode;

        public AnchorButton(string text = "anchor", Action? onPressed = null, Size? size = null, FocusNode? node = null)
        {
            _text = text;
            _onPressed = onPressed;
            _size = size;
            _focusNode = node;
        }

        public override Widget Build(BuildContext context)
        {
            MenuController? controller = MenuController.MaybeOf(context);
            return CupertinoButton.Filled(
                minimumSize: _size,
                onPressed: () =>
                {
                    _onPressed?.Invoke();
                    if (controller is { IsOpen: true })
                    {
                        controller.Close();
                    }
                    else
                    {
                        controller?.Open();
                    }
                },
                focusNode: _focusNode,
                child: new Text(_text));
        }
    }

    private sealed class DebugMenuEntry : StatelessWidget, CupertinoMenuEntry
    {
        private readonly bool _hasLeading;

        public DebugMenuEntry(bool isDivider = false, bool hasLeading = false, Key? key = null) : base(key)
        {
            IsDivider = isDivider;
            _hasLeading = hasLeading;
        }

        public bool IsDivider { get; }

        public bool HasLeading(BuildContext context) => _hasLeading;

        public override Widget Build(BuildContext context) => new Container(height: 30.0, width: 100.0);
    }

    private static TimeSpan Ms(double milliseconds) => TimeSpan.FromMilliseconds(milliseconds);

    private static TextScaler Scaler(double units) => TextScaler.Linear(1.0 + (units / 17.0));

    private static Widget App(
        Widget child,
        TextDirection textDirection = TextDirection.Ltr,
        AlignmentGeometry? alignment = null) =>
        new CupertinoApp(home: new ColoredBox(
            color: new Color(0xFF000000),
            child: new Directionality(
                textDirection,
                new Align(alignment: alignment ?? Alignment.Center, child: child))));

    private static CupertinoMenuItem Item(string text, FocusNode? focusNode = null, Action? onPressed = null) =>
        new(onPressed: onPressed ?? (() => { }), focusNode: focusNode, child: new Text(text));

    /// <summary>Dart's item with a leading, a trailing, a subtitle and a child.</summary>
    private static CupertinoMenuItem FullItem() => new(
        onPressed: () => { },
        leading: new Icon(CupertinoIcons.LeftChevron, key: LeadingKey),
        trailing: new Icon(CupertinoIcons.RightChevron, key: TrailingKey),
        subtitle: new Text("subtitle"),
        child: new Text("child"));

    private CupertinoMenuAnchor Anchor(params Widget[] children) =>
        new(controller: _controller, menuChildren: children, child: new AnchorButton());

    private void OpenAndSettle()
    {
        _controller.Open();
        _tester.Pump();
        _tester.PumpAndSettle();
    }

    /// <summary>Opens a menu with <paramref name="item"/> under an overridden MediaQuery.</summary>
    private void PumpItem(
        CupertinoMenuItem item,
        double units = 0.0,
        double? devicePixelRatio = null,
        TextDirection textDirection = TextDirection.Ltr)
    {
        _tester.PumpWidget(App(
            new Builder(builder: context => new MediaQuery(
                MediaQuery.Of(context).CopyWith(textScaler: Scaler(units), devicePixelRatio: devicePixelRatio),
                new CupertinoMenuAnchor(controller: _controller, menuChildren: [item]))),
            textDirection: textDirection));
        OpenAndSettle();
    }

    private Rect ItemRect => _tester.GetRect(Find.ByType<CupertinoMenuItem>());

    private Rect ChildRect => _tester.GetRect(Find.Text("child"));

    private void PumpFrames(int frames)
    {
        for (int i = 0; i < frames; i += 1)
        {
            _tester.Pump(Ms(16));
        }
    }

    private double Scale() => _tester.FirstWidget<ScaleTransition>(Find.Ancestor(
        of: Find.ByType<ClipRSuperellipse>(),
        matching: Find.ByType<ScaleTransition>())).Scale.Value;

    private double Fade() => _tester.FirstWidget<FadeTransition>(Find.Ancestor(
        of: Find.ByType<ClipRSuperellipse>(),
        matching: Find.ByType<FadeTransition>())).Opacity.Value;

    private IReadOnlyList<Widget> MenuChildren() => _tester.FirstWidget<Column>(Find.Descendant(
        of: Find.ByType<ClipRSuperellipse>(),
        matching: Find.ByType<Column>())).Children;

    private RenderParagraph Paragraph(Finder finder) => (RenderParagraph)_tester.FirstElement(Find.Descendant(
        of: finder,
        matching: Find.ByType<RichText>())).RenderObject!;

    private Color? ItemColor(string text) => ((BoxDecoration)_tester.Widget<DecoratedBox>(Find.Descendant(
        of: Find.WidgetWithText<CupertinoMenuItem>(text),
        matching: Find.ByType<DecoratedBox>())).Decoration).Color;

    private void Key(LogicalKeyboardKey key)
    {
        _tester.SendKeyEvent(key);
        _tester.Pump();
    }

    private void Focus(FocusNode node)
    {
        node.RequestFocus();
        _tester.Pump();
        Assert.Same(node, FocusManager.Instance.PrimaryFocus);
    }

    private static void AssertOffset(Offset expected, Offset actual, double tolerance = 0.01)
    {
        Assert.True(
            Math.Abs(expected.Dx - actual.Dx) <= tolerance && Math.Abs(expected.Dy - actual.Dy) <= tolerance,
            $"Expected {expected}, got {actual}");
    }

    private static void AssertSize(Size expected, Size actual, double tolerance = 0.01) =>
        AssertOffset(new Offset(expected.Width, expected.Height), new Offset(actual.Width, actual.Height), tolerance);

    private static void AssertRect(Rect expected, Rect actual)
    {
        AssertOffset(expected.TopLeft, actual.TopLeft);
        AssertOffset(expected.BottomRight, actual.BottomRight);
    }

    private static void AssertClose(double expected, double actual, double tolerance) =>
        Assert.InRange(actual, expected - tolerance, expected + tolerance);

    private static double Fraction(double value) => value - Math.Floor(value);

    // Flutter: "MenuController.isOpen is true when a menu's overlay is shown", 'MenuController.open() and .close()
    // toggle overlay visibility'
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ControllerTracksTheOverlay(bool viaController)
    {
        void Toggle()
        {
            if (!viaController)
            {
                _tester.Tap(Find.Text("anchor"));
            }
            else if (_controller.IsOpen)
            {
                _controller.Close();
            }
            else
            {
                _controller.Open();
            }

            _tester.Pump();
        }

        _tester.PumpWidget(App(Anchor(new Text("a"))));
        Assert.False(_controller.IsOpen);
        Finds.Nothing(Find.Text("a"));
        Toggle();
        Assert.True(_controller.IsOpen);
        Finds.OneWidget(Find.Text("a"));
        Toggle();
        Assert.False(_controller.IsOpen);
        Finds.Nothing(Find.Text("a"));
    }

    // Flutter: 'MenuController can be changed'
    [Fact]
    public void ControllerCanBeChanged()
    {
        var newController = new MenuController();
        var group = new MenuController();
        var newGroup = new MenuController();
        Widget Build(MenuController groupController, MenuController controller) => App(new RawMenuAnchorGroup(
            controller: groupController,
            child: new CupertinoMenuAnchor(
                controller: controller,
                menuChildren: [new Text("a")],
                child: new AnchorButton())));

        _tester.PumpWidget(Build(group, _controller));
        _tester.Tap(Find.Text("anchor"));
        _tester.Pump();
        Finds.OneWidget(Find.Text("a"));
        Assert.True(group.IsOpen && _controller.IsOpen);
        Assert.False(newGroup.IsOpen || newController.IsOpen);

        _tester.PumpWidget(Build(newGroup, newController));
        Finds.OneWidget(Find.Text("a"));
        Assert.False(group.IsOpen || _controller.IsOpen);
        Assert.True(newGroup.IsOpen && newController.IsOpen);

        newGroup.Close();
        _tester.Pump();
        Assert.False(newGroup.IsOpen || newController.IsOpen);
        Finds.Nothing(Find.Text("a"));
    }

    // Flutter: 'MenuController is detached on update', 'MenuController is detached on dispose'
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ControllerIsDetached(bool dispose)
    {
        _tester.PumpWidget(App(Anchor(SizedBox.Shrink())));
        _controller.CloseChildren();
        _tester.PumpWidget(App(dispose
            ? SizedBox.Shrink()
            : new CupertinoMenuAnchor(menuChildren: [SizedBox.Shrink()], child: SizedBox.Shrink())));
        Assert.ThrowsAny<Exception>(_controller.CloseChildren);
    }

    // Flutter: 'Intents are not blocked by a closed anchor'
    [Fact]
    public void IntentsAreNotBlockedByAClosedAnchor()
    {
        var invoked = new List<Intent>();
        CallbackAction<T> Record<T>() where T : Intent => new(intent =>
        {
            invoked.Add(intent);
            return null;
        });
        var anchorNode = new FocusNode();
        _tester.PumpWidget(App(new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(DirectionalFocusIntent)] = Record<DirectionalFocusIntent>(),
                [typeof(NextFocusIntent)] = Record<NextFocusIntent>(),
                [typeof(PreviousFocusIntent)] = Record<PreviousFocusIntent>(),
                [typeof(DismissIntent)] = Record<DismissIntent>(),
            },
            child: new CupertinoMenuAnchor(
                controller: _controller,
                menuChildren: [new Text("a")],
                child: new AnchorButton(node: anchorNode)))));
        Focus(anchorNode);
        Intent[] intents =
        [
            new DirectionalFocusIntent(TraversalDirection.Up),
            new DirectionalFocusIntent(TraversalDirection.Down),
            new DirectionalFocusIntent(TraversalDirection.Left),
            new DirectionalFocusIntent(TraversalDirection.Right),
            new NextFocusIntent(),
            new PreviousFocusIntent(),
            new DismissIntent(),
        ];
        foreach (Intent intent in intents)
        {
            Actions.Invoke(anchorNode.Context!, intent);
        }

        _tester.Pump();
        Assert.Equal(intents, invoked);
        anchorNode.Dispose();
    }

    // Flutter: 'Actions that wrap the menu are invoked by the anchor and the overlay'
    [Fact]
    public void ActionsThatWrapTheMenuAreInvokedByTheAnchorAndTheOverlay()
    {
        var anchorNode = new FocusNode();
        var itemNode = new FocusNode();
        int invoked = 0;
        _tester.PumpWidget(App(new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(VoidCallbackIntent)] = new CallbackAction<VoidCallbackIntent>(intent =>
                {
                    intent.Callback();
                    return null;
                }),
            },
            child: new CupertinoMenuAnchor(
                childFocusNode: anchorNode,
                menuChildren: [Item("a", itemNode)],
                child: new AnchorButton(node: anchorNode)))));
        _tester.Tap(Find.Text("anchor"));
        _tester.Pump();
        Actions.Invoke(anchorNode.Context!, new VoidCallbackIntent(() => invoked += 1));
        Assert.Equal(1, invoked);
        Actions.Invoke(itemNode.Context!, new VoidCallbackIntent(() => invoked += 1));
        Assert.Equal(2, invoked);
        _tester.PumpWidget(new SizedBox());
        anchorNode.Dispose();
        itemNode.Dispose();
    }

    // Flutter: 'DismissMenuAction closes menu', 'Menu closes with escape key'
    [Fact]
    public void DismissClosesTheMenu()
    {
        var itemNode = new FocusNode();
        _tester.PumpWidget(App(Anchor(Item("a", itemNode))));
        _controller.Open();
        _tester.Pump();
        new DismissMenuAction(_controller).Invoke(new DismissIntent());
        _tester.Pump();
        Assert.False(_controller.IsOpen);

        OpenAndSettle();
        Focus(itemNode);
        Assert.True(_controller.IsOpen);
        Key(LogicalKeyboardKey.Escape);
        _tester.PumpAndSettle();
        Assert.False(_controller.IsOpen);
        _tester.PumpWidget(new SizedBox());
        itemNode.Dispose();
    }

    // Flutter: 'Menus close and consume tap when consumeOutsideTap is true', '... do not consume tap ... is false'
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void OutsideTapsCloseTheMenu(bool consume)
    {
        var log = new List<string>();
        _tester.PumpWidget(new CupertinoApp(home: new Column(children:
        [
            new CupertinoButton(child: new Text("outside"), onPressed: () => log.Add("outside")),
            new CupertinoMenuAnchor(
                consumeOutsideTaps: consume,
                onOpen: () => log.Add("open"),
                onClose: () => log.Add("close"),
                menuChildren: [Item("a")],
                child: new AnchorButton(onPressed: () => log.Add("anchor"))),
        ])));
        void TapAndTake(string text, params string[] expected)
        {
            log.Clear();
            _tester.Tap(Find.Text(text));
            _tester.Pump();
            _tester.PumpAndSettle();
            Assert.Equal(expected.Order(), log.Order());
        }

        TapAndTake("outside", "outside");
        TapAndTake("anchor", "anchor", "open");
        TapAndTake("outside", consume ? ["close"] : ["close", "outside"]);
    }

    // Flutter: 'onOpen is called when the menu starts opening', 'onClose is called when the menu finishes closing'
    [Fact]
    public void OnOpenAndOnCloseTiming()
    {
        int opened = 0;
        int closed = 0;
        _tester.PumpWidget(new CupertinoApp(home: new CupertinoMenuAnchor(
            controller: _controller,
            onOpen: () => opened += 1,
            onClose: () => closed += 1,
            menuChildren: [],
            child: new AnchorButton())));
        void Tap(int expectedOpened, int expectedClosed)
        {
            _tester.Tap(Find.Text("anchor"));
            _tester.Pump();
            Assert.Equal((expectedOpened, expectedClosed), (opened, closed));
        }

        Tap(1, 0);
        _tester.Pump(Ms(50));
        // The menu starts closing, then opens again before it has closed.
        Tap(1, 0);
        Tap(1, 0);
        Tap(1, 0);
        _tester.PumpAndSettle();
        Assert.Equal((1, 1), (opened, closed));
        _controller.Open();
        _tester.Pump();
        Assert.Equal((2, 1), (opened, closed));
        _tester.PumpAndSettle();
        Assert.Equal((2, 1), (opened, closed));
        _controller.Close();
        _tester.Pump();
        Assert.Equal((2, 1), (opened, closed));
        _tester.PumpAndSettle();
        Assert.Equal((2, 2), (opened, closed));
        // Closing before the first animation frame has nothing to animate.
        _controller.Open();
        _tester.Pump();
        _controller.Close();
        _tester.Pump();
        Assert.Equal((3, 3), (opened, closed));
    }

    // Flutter: 'debugFillProperties'
    [DebugOnlyFact]
    public void AnchorDebugFillProperties()
    {
        var builder = new DiagnosticPropertiesBuilder();
        new CupertinoMenuAnchor(
            menuChildren: [new Text("Menu Item")],
            constraints: BoxConstraints.TightFor(width: 200.0),
            overlayPadding: EdgeInsetsGeometry.All(12.0),
            useRootOverlay: true,
            enableSwipe: false,
            consumeOutsideTaps: true,
            constrainCrossAxis: true,
            child: new Text("Anchor Child")).DebugFillProperties(builder);
        string[] descriptions = [.. builder.Properties.Select(node => node.ToString())];
        foreach (string expected in new[]
        {
            "constraints: BoxConstraints(w=200.0, 0.0<=h<=Infinity)",
            "constrains cross axis",
            "swipe disabled",
            "consumes outside taps",
            "uses root overlay",
            "overlayPadding: EdgeInsets.all(12.0)",
        })
        {
            Assert.Contains(expected, descriptions);
        }
    }

    // Flutter: 'Tab traversal is not handled'
    [Fact]
    public void TabTraversalIsNotHandled()
    {
        var anchorNode = new FocusNode();
        var itemNode = new FocusNode();
        var invoked = new List<Type>();
        CallbackAction<T> Record<T>() where T : Intent => new(_ =>
        {
            invoked.Add(typeof(T));
            return null;
        });
        Widget WithTabs(Widget child) => new Shortcuts(
            shortcuts: new Dictionary<ShortcutActivator, Intent>
            {
                [new SingleActivator(LogicalKeyboardKey.Tab)] = new NextFocusIntent(),
                [new SingleActivator(LogicalKeyboardKey.Tab, shift: true)] = new PreviousFocusIntent(),
            },
            child: child);
        _tester.PumpWidget(App(new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(NextFocusIntent)] = Record<NextFocusIntent>(),
                [typeof(PreviousFocusIntent)] = Record<PreviousFocusIntent>(),
            },
            child: new CupertinoMenuAnchor(
                controller: _controller,
                menuChildren: [Item("a"), WithTabs(Item("b", itemNode)), Item("c")],
                child: WithTabs(new AnchorButton(node: anchorNode))))));
        void TabBothWays(FocusNode node)
        {
            Focus(node);
            Key(LogicalKeyboardKey.Tab);
            Assert.Same(node, FocusManager.Instance.PrimaryFocus);
            _tester.SendKeyDownEvent(LogicalKeyboardKey.ShiftLeft);
            _tester.SendKeyEvent(LogicalKeyboardKey.Tab);
            _tester.SendKeyUpEvent(LogicalKeyboardKey.ShiftLeft);
            _tester.Pump();
            Assert.Same(node, FocusManager.Instance.PrimaryFocus);
        }

        TabBothWays(anchorNode);
        OpenAndSettle();
        TabBothWays(itemNode);
        Assert.Equal(
            [
                typeof(NextFocusIntent), typeof(PreviousFocusIntent),
                typeof(NextFocusIntent), typeof(PreviousFocusIntent),
            ],
            invoked);
        _tester.PumpWidget(new SizedBox());
        anchorNode.Dispose();
        itemNode.Dispose();
    }

    // Flutter: 'Menu closes on view size change'
    [Fact]
    public void MenuClosesOnViewSizeChange()
    {
        Widget Build(Size size) => new Builder(builder: context => new MediaQuery(
            MediaQuery.Of(context).CopyWith(size: size),
            App(Anchor(new Text("a")))));
        _tester.PumpWidget(Build(new Size(800.0, 600.0)));
        _tester.Tap(Find.Text("anchor"));
        _tester.Pump();
        Assert.True(_controller.IsOpen);
        _tester.PumpWidget(Build(new Size(200.0, 200.0)));
        _tester.Pump();
        Assert.False(_controller.IsOpen);
    }

    // Flutter: 'Menu closes on ancestor scroll', 'Menus do not close on root menu internal scroll'
    [Fact]
    public void MenuClosesOnAncestorScrollButNotOnItsOwn()
    {
        var scrollController = new ScrollController();
        CupertinoMenuItem LargeItem(string text) => new(
            onPressed: () => { },
            constraints: BoxConstraints.TightFor(width: 200.0, height: 300.0),
            child: new Text(text));
        _tester.PumpWidget(App(new SingleChildScrollView(
            controller: scrollController,
            child: new Container(
                height: 900.0,
                alignment: Alignment.TopLeft,
                child: Anchor(LargeItem("a"), LargeItem("b"), LargeItem("c"), LargeItem("d"))))));
        _tester.Tap(Find.Text("anchor"));
        _tester.Pump();
        _tester.PumpAndSettle();
        Assert.True(_controller.IsOpen);
        double before = _tester.GetTopLeft(Find.Text("a")).Dy;
        var pointer = new TestPointer(_tester, 901, PointerDeviceKind.Mouse);
        _tester.SendEventToBinding(pointer.Hover(_tester.GetCenter(Find.Text("a"))));
        _tester.Pump();
        _tester.SendEventToBinding(pointer.Scroll(new Offset(0.0, 30.0)));
        _tester.Pump();
        Assert.Equal(before - 30.0, _tester.GetTopLeft(Find.Text("a")).Dy, 0.01);
        Assert.True(_controller.IsOpen);

        scrollController.JumpTo(700.0);
        _tester.Pump();
        _tester.PumpAndSettle();
        Assert.False(_controller.IsOpen);
        scrollController.Dispose();
    }

    // Flutter: 'Menu builder rebuilds when isOpen state changes'
    [Fact]
    public void BuilderRebuildsWhenIsOpenChanges()
    {
        _tester.PumpWidget(App(new CupertinoMenuAnchor(
            menuChildren: [Item("a")],
            builder: (_, controller, _) => CupertinoButton.Filled(
                child: new Text(controller.IsOpen ? "close" : "open"),
                onPressed: () =>
                {
                    if (controller.IsOpen)
                    {
                        controller.Close();
                    }
                    else
                    {
                        controller.Open();
                    }
                }))));
        _tester.Tap(Find.Text("open"));
        _tester.Pump();
        Finds.OneWidget(Find.Text("close"));
        _tester.Tap(Find.Text("close"));
        _tester.Pump();
        Finds.OneWidget(Find.Text("open"));
    }

    // Flutter: 'Content is shown in the root overlay when useRootOverlay is true', 'Content is shown in the nearest
    // ancestor overlay when useRootOverlay is false', 'Menu is positioned in the root overlay when useRootOverlay is
    // true', 'Menu is positioned within the closest ancestor overlay when useRootOverlay is false'
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void UseRootOverlaySelectsTheOverlay(bool useRootOverlay)
    {
        var overlayKey = new UniqueKey();
        var entry = new OverlayEntry(_ => new Positioned(
            bottom: 0.0,
            child: new CupertinoMenuAnchor(
                overlayPadding: EdgeInsetsGeometry.Zero,
                useRootOverlay: useRootOverlay,
                menuChildren: [new SizedBox(height: 100.0, child: new Text("a"))],
                child: new AnchorButton())));
        _tester.PumpWidget(App(new Stack(children:
        [
            new Positioned(
                height: 200.0,
                width: 200.0,
                child: new Overlay(key: overlayKey, initialEntries: [entry])),
        ])));
        _tester.Tap(Find.Text("anchor"));
        _tester.Pump();
        _tester.PumpAndSettle();
        Finds.NWidgets(Find.ByType<Overlay>(), 2);

        RenderObject nested = _tester.RenderObject<RenderObject>(Find.ByKey(overlayKey));
        bool insideNested = false;
        for (RenderObject? node = _tester.RenderObject<RenderObject>(Find.Text("a")); node != null; node = node.Parent)
        {
            insideNested |= ReferenceEquals(node, nested);
        }

        Assert.Equal(!useRootOverlay, insideNested);
        Rect menu = _tester.GetRect(Find.ByType<UnconstrainedBox>());
        Rect anchor = _tester.GetRect(Find.WidgetWithText<CupertinoButton>("anchor"));
        if (useRootOverlay)
        {
            AssertOffset(anchor.BottomLeft + new Offset(0.0, 8.0), menu.TopLeft);
        }
        else
        {
            AssertOffset(anchor.TopLeft, menu.BottomLeft + new Offset(0.0, 8.0));
        }

        _tester.PumpWidget(new SizedBox());
        entry.Remove();
        entry.Dispose();
    }

    // Flutter: 'Swiping scales the menu', 'Swiping minimum scale is 80 percent'
    [Fact]
    public void SwipingScalesTheMenu()
    {
        _tester.Binding.SetSurfaceSize(new Size(2000.0, 2000.0));
        _tester.PumpWidget(App(Anchor(Item("a"))));
        OpenAndSettle();
        TestGesture gesture = _tester.CreateGesture();
        gesture.Down(_tester.GetCenter(Find.Text("a")));
        _tester.Pump();
        Rect menu = _tester.GetRect(Find.ByType<ClipRSuperellipse>());
        void MoveAndCheck(Offset location, int frames, double scale, double tolerance)
        {
            gesture.MoveTo(location);
            PumpFrames(frames);
            AssertClose(scale, Scale(), tolerance);
        }

        // The scale does not change while the pointer is within the menu.
        foreach (Offset corner in new[] { menu.TopLeft, menu.TopRight, menu.BottomLeft, menu.BottomRight })
        {
            MoveAndCheck(corner, 11, 1.0, 0.01);
        }

        MoveAndCheck(menu.TopLeft - new Offset(50.0, 50.0), 3, 0.98, 0.1);
        PumpFrames(6);
        double topLeftScale = Scale();
        AssertClose(0.94, topLeftScale, 0.1);
        Assert.True(topLeftScale < 1.0);
        MoveAndCheck(menu.BottomRight + new Offset(50.0, 50.0), 10, topLeftScale, 0.05);
        MoveAndCheck(menu.TopLeft - new Offset(500.0, 500.0), 30, 0.8, 0.01);
        MoveAndCheck(menu.BottomRight + new Offset(1000.0, 1000.0), 30, 0.8, 0.01);
        gesture.Up();
        _tester.Pump();
    }

    // Flutter: 'Menu scale rebounds to full size when swipe returns to menu bounds', '... when swipe gesture ends'
    [Fact]
    public void ScaleReboundsWhenTheSwipeReturnsOrEnds()
    {
        _tester.Binding.SetSurfaceSize(new Size(2000.0, 2000.0));
        _tester.PumpWidget(App(Anchor(Item("a"))));
        OpenAndSettle();
        TestGesture gesture = _tester.CreateGesture(PointerDeviceKind.Mouse);
        Rect menu = _tester.GetRect(Find.ByType<ClipRSuperellipse>());
        void MoveAndCheck(Action move, int frames, double scale, double tolerance)
        {
            move();
            PumpFrames(frames);
            AssertClose(scale, Scale(), tolerance);
        }

        MoveAndCheck(() => gesture.Down(menu.BottomRight - new Offset(5.0, 5.0)), 15, 1.0, 0.01);
        MoveAndCheck(() => gesture.MoveBy(new Offset(100.0, 100.0)), 40, 0.85, 0.1);
        MoveAndCheck(() => gesture.MoveBy(new Offset(-100.0, -100.0)), 40, 1.0, 0.01);
        MoveAndCheck(() => gesture.MoveTo(menu.TopLeft + new Offset(5.0, 5.0)), 15, 1.0, 0.01);
        MoveAndCheck(() => gesture.MoveBy(new Offset(-100.0, -100.0)), 15, 0.85, 0.1);
        MoveAndCheck(() => gesture.Up(), 40, 1.0, 0.01);

        TestGesture second = _tester.CreateGesture();
        second.Down(menu.Center);
        _tester.Pump();
        MoveAndCheck(() => second.MoveTo(menu.BottomRight + new Offset(200.0, 200.0)), 30, 0.8, 0.01);
        MoveAndCheck(() => second.Up(), 26, 1.0, 0.01);
    }

    // Flutter: 'Menu scale animation respects reduceMotion', 'Menu fade animation is disabled when animations are off'
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AccessibilityFeaturesDisableTheAnimations(bool disableAnimations)
    {
        double Value() => disableAnimations ? Fade() : Scale();
        _tester.PumpWidget(App(Anchor(Item("a"))));
        _controller.Open();
        _tester.Pump();
        Assert.True(Value() < (disableAnimations ? 0.5 : 1.0));
        _controller.Close();
        _tester.PumpAndSettle();
        _tester.PlatformDispatcher.AccessibilityFeaturesTestValue = new FakeAccessibilityFeatures(
            disableAnimations: disableAnimations,
            reduceMotion: !disableAnimations);
        _tester.Pump();
        _controller.Open();
        _tester.Pump();
        AssertClose(1.0, Value(), 0.01);
    }

    // Flutter: '[Browser] Focus wraps on all platforms'
    [Fact]
    public void FocusWrapsInTheBrowserOnApplePlatforms()
    {
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.IOS;
        PlatformDefaults.DebugIsWebOverride = true;
        var first = new FocusNode();
        var last = new FocusNode();
        _tester.PumpWidget(App(Anchor(Item("a", first), Item("b"), Item("c", last))));
        OpenAndSettle();
        Focus(first);
        Key(LogicalKeyboardKey.ArrowUp);
        Assert.Same(last, FocusManager.Instance.PrimaryFocus);
        Key(LogicalKeyboardKey.ArrowDown);
        Assert.Same(first, FocusManager.Instance.PrimaryFocus);
        _tester.PumpWidget(new SizedBox());
        first.Dispose();
        last.Dispose();
    }

    // Flutter: 'Menu items can be activated with enter key', 'Left and right arrow keys do not move focus in menu'
    [Fact]
    public void EnterActivatesAndHorizontalArrowsDoNotMoveFocus()
    {
        var node = new FocusNode();
        int activated = 0;
        _tester.PumpWidget(App(Anchor(Item("a", node, () => activated += 1), Item("b"))));
        OpenAndSettle();
        Focus(node);
        Key(LogicalKeyboardKey.ArrowLeft);
        Assert.Same(node, FocusManager.Instance.PrimaryFocus);
        Key(LogicalKeyboardKey.ArrowRight);
        Assert.Same(node, FocusManager.Instance.PrimaryFocus);
        Assert.Equal(0, activated);
        Key(LogicalKeyboardKey.Enter);
        Assert.Equal(1, activated);
        _tester.PumpWidget(new SizedBox());
        node.Dispose();
    }

    // Flutter: 'Focus returns to button after menu closes'
    [Fact]
    public void FocusReturnsToTheButtonAfterTheMenuCloses()
    {
        var anchorNode = new FocusNode();
        var itemNode = new FocusNode();
        _tester.PumpWidget(App(new CupertinoMenuAnchor(
            controller: _controller,
            childFocusNode: anchorNode,
            menuChildren: [Item("a", itemNode)],
            child: new AnchorButton(node: anchorNode))));
        Focus(anchorNode);
        _controller.Open();
        _tester.Pump();
        Focus(itemNode);
        Key(LogicalKeyboardKey.Escape);
        Assert.False(_controller.IsOpen);
        Assert.Same(anchorNode, FocusManager.Instance.PrimaryFocus);
        _tester.PumpWidget(new SizedBox());
        anchorNode.Dispose();
        itemNode.Dispose();
    }

    // Flutter: 'Down key after menu opens focuses the first menu item', 'Up key after open focuses the last menu item'
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ArrowAfterOpenFocusesTheBoundaryItem(bool down)
    {
        var anchorNode = new FocusNode();
        var first = new FocusNode();
        var last = new FocusNode();
        _tester.PumpWidget(App(new CupertinoMenuAnchor(
            controller: _controller,
            menuChildren: [Item("a", first), Item("b"), Item("c", last)],
            child: new AnchorButton(node: anchorNode))));
        Focus(anchorNode);
        OpenAndSettle();
        Key(down ? LogicalKeyboardKey.ArrowDown : LogicalKeyboardKey.ArrowUp);
        Assert.Same(down ? first : last, FocusManager.Instance.PrimaryFocus);
        _tester.PumpWidget(new SizedBox());
        anchorNode.Dispose();
        first.Dispose();
        last.Dispose();
    }

    // Flutter: 'LTR/RTL menu default layout', 'LTR/RTL menu positioned layout'
    [Theory]
    [InlineData(TextDirection.Ltr, false)]
    [InlineData(TextDirection.Rtl, false)]
    [InlineData(TextDirection.Ltr, true)]
    [InlineData(TextDirection.Rtl, true)]
    public void MenuLayout(TextDirection textDirection, bool positioned)
    {
        var size = new Size(2000.0, 2000.0);
        _tester.Binding.SetSurfaceSize(size);
        Widget Build(Alignment alignment) => App(
            new CupertinoMenuAnchor(
                controller: _controller,
                overlayPadding: EdgeInsetsGeometry.Zero,
                constraints: BoxConstraints.Tight(new Size(50.0, 50.0)),
                menuChildren:
                [
                    new Container(width: 50.0, height: 50.0, color: new Color(0xFF0000FF), child: new Text("a")),
                ],
                child: positioned
                    ? new ColoredBox(color: new Color(0xFF00FF00), child: SizedBox.Expand())
                    : new AnchorButton(size: new Size(50.0, 50.0))),
            textDirection: textDirection,
            alignment: alignment);
        _tester.PumpWidget(Build(Alignment.TopCenter));
        OpenAndSettle();
        for (double horizontal = -0.8; horizontal <= 0.8; horizontal += 0.15)
        {
            for (double vertical = -0.8; vertical <= 0.8; vertical += 0.15)
            {
                double x = horizontal < -0.2 ? -1.0 : horizontal > 0.2 ? 1.0 : 0.0;
                double y = vertical < 0.2 ? 1.0 : -1.0;
                Offset position;
                Alignment menuAlignment;
                if (positioned)
                {
                    position = new Alignment(x, y).AlongSize(size);
                    menuAlignment = new Alignment(x, y);
                    _controller.Open(position: position);
                    _tester.Pump();
                }
                else
                {
                    _tester.PumpWidget(Build(new Alignment(horizontal, vertical)));
                    Rect anchor = _tester.GetRect(Find.WidgetWithText<CupertinoButton>("anchor"));
                    position = new Alignment(x, y).WithinRect(anchor) + new Offset(0.0, 8.0 * y);
                    menuAlignment = new Alignment(x, -y);
                }

                AssertOffset(position, menuAlignment.WithinRect(_tester.GetRect(Find.WidgetWithText<Container>("a"))));
            }
        }
    }

    // Flutter: 'LTR/RTL constrained menu placement with unconstrained/constrained crossaxis'
    [Theory]
    [InlineData(TextDirection.Ltr, false, 0.0, 262.0)]
    [InlineData(TextDirection.Rtl, false, -62.0, 200.0)]
    [InlineData(TextDirection.Ltr, true, 0.0, 200.0)]
    [InlineData(TextDirection.Rtl, true, 0.0, 200.0)]
    public void ConstrainedMenuPlacement(TextDirection textDirection, bool constrain, double left, double right)
    {
        _tester.Binding.SetSurfaceSize(new Size(200.0, 200.0));
        _tester.PumpWidget(App(
            new CupertinoMenuAnchor(
                constrainCrossAxis: constrain,
                overlayPadding: EdgeInsetsGeometry.Zero,
                menuChildren:
                [
                    constrain
                        ? new CupertinoMenuItem(
                            onPressed: () => { },
                            constraints: BoxConstraints.TightFor(width: 300.0, height: 40.0),
                            child: new Text("a"))
                        : new Container(color: new Color(0xFFFF0000), height: 40.0),
                ],
                child: new AnchorButton(size: constrain ? new Size(300.0, 40.0) : null)),
            textDirection: textDirection));
        _tester.Tap(Find.Text("anchor"));
        _tester.Pump();
        _tester.PumpAndSettle();
        AssertRect(
            Rect.FromLTRB(left, 132.5, right, 172.5),
            _tester.GetRect(Find.ByType<ClipRSuperellipse>()));
    }

    // Flutter: 'Constraints applied to anchor do not affect overlay'
    [Fact]
    public void AnchorConstraintsDoNotAffectTheOverlay()
    {
        _tester.PumpWidget(App(
            new ConstrainedBox(
                BoxConstraints.TightFor(width: 60.0, height: 60.0),
                child: new CupertinoMenuAnchor(
                    overlayPadding: EdgeInsetsGeometry.Zero,
                    menuChildren: [new Container(color: new Color(0xFFFF0000), height: 100.0)],
                    child: new AnchorButton())),
            alignment: Alignment.TopLeft));
        _tester.Tap(Find.Text("anchor"));
        _tester.PumpAndSettle();
        AssertSize(new Size(262.0, 100.0), _tester.GetSize(Find.ByType<UnconstrainedBox>()));
    }

    // Flutter: 'Default overlay padding'
    [Fact]
    public void DefaultOverlayPadding()
    {
        _tester.PumpWidget(App(new CupertinoMenuAnchor(
            controller: _controller,
            constrainCrossAxis: true,
            constraints: BoxConstraints.Tight(new Size(200.0, 200.0)),
            menuChildren: [new SizedBox()],
            child: SizedBox.Expand())));
        _controller.Open(position: Offset.Zero);
        _tester.Pump();
        _tester.PumpAndSettle();
        AssertOffset(new Offset(8.0, 8.0), _tester.GetTopLeft(Find.ByType<ClipRSuperellipse>()));
        _controller.Open(position: new Offset(800.0, 600.0));
        _tester.Pump();
        AssertOffset(new Offset(792.0, 592.0), _tester.GetBottomRight(Find.ByType<ClipRSuperellipse>()));
    }

    // Flutter: 'LTR overlay padding', 'RTL overlay padding', 'App and overlay padding'
    [Theory]
    [InlineData(TextDirection.Ltr, false, 21.0, 11.0, 129.0, 189.0)]
    [InlineData(TextDirection.Rtl, false, 650.0, 11.0, 129.0, 189.0)]
    [InlineData(TextDirection.Ltr, true, 52.0, 18.0, 121.0, 132.0)]
    public void OverlayPadding(
        TextDirection textDirection,
        bool appPadding,
        double left,
        double top,
        double width,
        double height)
    {
        Widget app = App(
            new CupertinoMenuAnchor(
                controller: _controller,
                constrainCrossAxis: true,
                overlayPadding: EdgeInsetsGeometry.Directional(
                    start: 21.0,
                    top: 11.0,
                    end: appPadding ? 600.0 : 650.0,
                    bottom: 400.0),
                constraints: BoxConstraints.Tight(new Size(200.0, 200.0)),
                menuChildren: [new SizedBox()],
                child: SizedBox.Expand()),
            textDirection: textDirection);
        _tester.PumpWidget(appPadding
            ? new Padding(EdgeInsets.FromLTRB(31.0, 7.0, 27.0, 50.0), child: app)
            : app);
        _controller.Open(position: Offset.Zero);
        _tester.Pump();
        _tester.PumpAndSettle();
        Rect overlay = _tester.GetRect(Find.ByType<ClipRSuperellipse>());
        AssertOffset(new Offset(left, top), overlay.TopLeft, 0.1);
        AssertSize(new Size(width, height), overlay.Size);
    }

    // Flutter: 'App and anchor padding'
    [Fact]
    public void AppAndAnchorPadding()
    {
        _tester.PumpWidget(new Padding(
            EdgeInsets.FromLTRB(31.0, 7.0, 550.0, 0.0),
            child: App(
                new Padding(
                    EdgeInsets.FromLTRB(21.0, 11.0, 17.0, 0.0),
                    child: new CupertinoMenuAnchor(
                        constrainCrossAxis: true,
                        overlayPadding: EdgeInsetsGeometry.Zero,
                        constraints: BoxConstraints.TightFor(width: 250.0, height: 250.0),
                        menuChildren: [new SizedBox(width: 250.0, height: 250.0)],
                        child: new AnchorButton(size: new Size(125.0, 50.0)))),
                alignment: Alignment.TopLeft)));
        _tester.Tap(Find.Text("anchor"));
        _tester.Pump();
        _tester.PumpAndSettle();
        AssertOffset(new Offset(31.0 + 21.0, 7.0 + 11.0), _tester.GetTopLeft(Find.ByType<AnchorButton>()));
        AssertOffset(new Offset(31.0, 7.0 + 11.0 + 50.0 + 8.0), _tester.GetTopLeft(Find.ByType<ClipRSuperellipse>()));
    }

    // Flutter: 'Menu is positioned around display features'
    [Fact]
    public void MenuIsPositionedAroundDisplayFeatures()
    {
        _tester.PumpWidget(App(new MediaQuery(
            new MediaQueryData(
                PlatformBrightness: Brightness.Dark,
                DisplayFeatures:
                [
                    new DisplayFeature(Rect.FromLTRB(390.0, 0.0, 410.0, 1000.0), DisplayFeatureType.Cutout),
                ]),
            new Stack(children:
            [
                new Positioned(
                    left: 400.0,
                    top: 0.0,
                    child: new CupertinoMenuAnchor(
                        overlayPadding: EdgeInsetsGeometry.Zero,
                        menuChildren: [new SizedBox(width: 100.0, height: 50.0)],
                        child: new AnchorButton())),
            ]))));
        _tester.Tap(Find.Text("anchor"));
        _tester.Pump();
        _tester.PumpAndSettle();
        Assert.Equal(410.0, _tester.GetRect(Find.ByType<UnconstrainedBox>()).Left, 0.01);
    }

    // Flutter: 'Menu constraints are applied to menu surface'
    [Fact]
    public void MenuConstraintsAreAppliedToTheMenuSurface()
    {
        _tester.PumpWidget(App(new CupertinoMenuAnchor(
            overlayPadding: EdgeInsetsGeometry.Zero,
            constraints: new BoxConstraints(
                MinWidth: 75.0,
                MaxWidth: double.PositiveInfinity,
                MinHeight: 0.0,
                MaxHeight: 100.0),
            menuChildren: [new SizedBox(key: ChildKey, height: 150.0, width: 50.0)],
            child: new AnchorButton())));
        _tester.Tap(Find.Text("anchor"));
        _tester.Pump();
        _tester.PumpAndSettle();
        Rect overlay = _tester.GetRect(Find.ByType<UnconstrainedBox>());
        AssertSize(new Size(75.0, 100.0), overlay.Size, 1.0);
        AssertSize(new Size(50.0, 150.0), _tester.GetSize(Find.ByKey(ChildKey)), 1.0);
        AssertOffset(overlay.TopLeft + new Offset(12.5, 0.0), _tester.GetTopLeft(Find.ByKey(ChildKey)));
    }

    // Flutter: 'Implicit dividers are drawn between menu items when isDivider is false', 'no adjacent borders are
    // drawn', 'allows adjacent borders'
    [Theory]
    [InlineData(new[] { false, false, false }, new[] { 0, 2, 4 }, 5)]
    [InlineData(new[] { true, false, false }, new[] { 0, 1, 3 }, 4)]
    [InlineData(new[] { false, true, false }, new[] { 0, 1, 2 }, 3)]
    [InlineData(new[] { false, false, true }, new[] { 0, 2, 3 }, 4)]
    [InlineData(new[] { true, true, true }, new[] { 0, 1, 2 }, 3)]
    public void ImplicitDividersAreDrawnBetweenEntries(bool[] dividers, int[] entryIndexes, int count)
    {
        _tester.PumpWidget(App(Anchor([.. dividers.Select(divider => new DebugMenuEntry(isDivider: divider))])));
        OpenAndSettle();
        IReadOnlyList<Widget> children = MenuChildren();
        Assert.Equal(count, children.Count);
        Assert.Equal(entryIndexes, Enumerable.Range(0, count).Where(index => children[index] is DebugMenuEntry));
    }

    // Flutter: 'hasLeading aligns sibling CupertinoMenuItems'
    [Fact]
    public void HasLeadingAlignsSiblingItems()
    {
        _tester.PumpWidget(App(Anchor(Item("a"), new DebugMenuEntry())));
        OpenAndSettle();
        Offset without = _tester.GetTopLeft(Find.Text("a"));
        _tester.PumpWidget(App(Anchor(Item("a"), new DebugMenuEntry(hasLeading: true))));
        AssertOffset(without + new Offset(16.0, 0.0), _tester.GetTopLeft(Find.Text("a")));
    }

    // Flutter: CupertinoMenuDivider 'dimensions'
    [Fact]
    public void DividerDimensions()
    {
        _tester.PumpWidget(App(new CupertinoMenuDivider(), alignment: Alignment.TopLeft));
        AssertRect(Rect.FromLTRB(0.0, 0.0, 800.0, 8.0), _tester.GetRect(Find.ByType<CupertinoMenuDivider>()));
        _tester.PumpWidget(App(Anchor(Item("a"), new CupertinoMenuDivider())));
        OpenAndSettle();
        Rect item = ItemRect;
        AssertRect(
            Rect.FromLTWH(item.Left, item.Bottom, item.Width, 8.0),
            _tester.GetRect(Find.ByType<CupertinoMenuDivider>()));
    }

    // Flutter: 'leading style', 'trailing style'
    [Theory]
    [InlineData(true, 15.0, 20.0, 600.0)]
    [InlineData(false, 21.0, 28.5, 400.0)]
    public void LeadingAndTrailingStyle(bool leading, double fontSize, double largeIconSize, double iconWeight)
    {
        IconData icon = leading ? CupertinoIcons.CheckMark : CupertinoIcons.Trash;
        void Build(double units, Brightness brightness)
        {
            Widget slot = new Stack(children: [new Text("a"), new Icon(icon)]);
            _tester.PumpWidget(new CupertinoApp(
                theme: new CupertinoThemeData(brightness: brightness),
                home: new Builder(builder: context => new MediaQuery(
                    MediaQuery.Of(context).CopyWith(textScaler: Scaler(units)),
                    new CupertinoMenuAnchor(
                        controller: _controller,
                        menuChildren:
                        [
                            new CupertinoMenuItem(
                                onPressed: () => { },
                                leading: leading ? slot : null,
                                trailing: leading ? null : slot,
                                child: new Text("Menu Item")),
                        ])))));
        }

        void Check(double units, double iconSize, Color color)
        {
            RenderParagraph iconParagraph = Paragraph(Find.ByIcon(icon));
            RenderParagraph text = Paragraph(Find.Text("a"));
            TextStyle iconStyle = iconParagraph.Text.Style!;
            TextStyle textStyle = text.Text.Style!;
            Assert.Null(iconParagraph.MaxLines);
            AssertClose(iconSize, iconStyle.FontSize!.Value, 0.5);
            Assert.Equal(TextLeadingDistribution.Even, iconStyle.LeadingDistribution);
            Assert.Equal(iconWeight, iconStyle.FontVariations!.Single(variation => variation.Axis == "wght").Value);
            ColorMatchers.AssertSameColorAs(color, iconStyle.Color);
            Assert.Equal(Scaler(units).Scale(17.0), text.TextScaler.Scale(17.0), 1e-9);
            Assert.Equal(2, text.MaxLines);
            AssertClose(fontSize, textStyle.FontSize!.Value, 0.5);
            Assert.Equal(leading ? FontWeight.W600 : null, textStyle.FontWeight);
            ColorMatchers.AssertSameColorAs(color, textStyle.Color);
        }

        Build(0.0, Brightness.Light);
        OpenAndSettle();
        Check(0.0, fontSize, DefaultLightTextColor);
        Build(6.0, Brightness.Dark);
        Check(6.0, largeIconSize, DefaultDarkTextColor);
        // The trailing widget is dropped in large text mode.
        Build(11.0, Brightness.Light);
        Finds.NWidgets(Find.ByIcon(icon), leading ? 1 : 0);
        Finds.NWidgets(Find.Text("a"), leading ? 1 : 0);
    }

    // Flutter: 'child style'
    [Theory]
    [InlineData(-3, 14.0, 19.0, -0.15, false)]
    [InlineData(-2, 15.0, 20.0, -0.23, false)]
    [InlineData(-1, 16.0, 21.0, -0.31, false)]
    [InlineData(0, 17.0, 22.0, -0.43, false)]
    [InlineData(2, 19.0, 24.0, -0.44, false)]
    [InlineData(4, 21.0, 26.0, -0.36, false)]
    [InlineData(6, 23.0, 29.0, -0.10, true)]
    [InlineData(11, 28.0, 34.0, 0.38, true)]
    [InlineData(16, 33.0, 40.0, 0.40, true)]
    [InlineData(23, 40.0, 48.0, 0.37, true)]
    [InlineData(30, 47.0, 56.0, 0.37, true)]
    [InlineData(36, 53.0, 62.0, 0.31, true)]
    public void ChildStyle(int units, double fontSize, double lineHeight, double letterSpacing, bool display)
    {
        PumpItem(Item("child"), units);
        RenderParagraph text = Paragraph(Find.Text("child"));
        TextStyle style = text.Text.Style!;
        Assert.Equal(Scaler(units).Scale(17.0), text.TextScaler.Scale(17.0), 1e-9);
        Assert.Equal(units >= 11 ? 100 : 2, text.MaxLines);
        Assert.Equal(17.0, style.FontSize);
        Assert.Equal(letterSpacing, style.LetterSpacing!.Value, 1e-9);
        Assert.Equal(lineHeight / fontSize, style.Height!.Value, 1e-9);
        Assert.Equal(display ? "CupertinoSystemDisplay" : "CupertinoSystemText", style.FontFamily);
        Assert.Null(style.FontWeight);
        ColorMatchers.AssertSameColorAs(DefaultLightTextColor, style.Color);
    }

    // Flutter: 'isDestructiveAction style'
    [Theory]
    [InlineData(Brightness.Light)]
    [InlineData(Brightness.Dark)]
    public void DestructiveActionStyle(Brightness brightness)
    {
        bool dark = brightness == Brightness.Dark;
        _tester.PumpWidget(new CupertinoApp(home: new CupertinoTheme(
            data: new CupertinoThemeData(brightness: brightness),
            child: new CupertinoMenuAnchor(
                controller: _controller,
                menuChildren:
                [
                    new CupertinoMenuItem(
                        onPressed: () => { },
                        isDestructiveAction: true,
                        subtitle: new Text("b"),
                        leading: new Icon(CupertinoIcons.LeftChevron),
                        trailing: new Icon(CupertinoIcons.RightChevron),
                        child: new Text("a")),
                ]))));
        OpenAndSettle();
        Color red = dark ? CupertinoColors.SystemRed.DarkColor : CupertinoColors.SystemRed.Color;
        foreach (Finder finder in new[]
        {
            Find.ByIcon(CupertinoIcons.LeftChevron), Find.ByIcon(CupertinoIcons.RightChevron), Find.Text("a"),
        })
        {
            ColorMatchers.AssertSameColorAs(red, Paragraph(finder).Text.Style!.Color);
        }

        ColorMatchers.AssertSameColorAs(
            dark ? Color.FromRGBO(255, 255, 255, 0.4) : Color.FromRGBO(0, 0, 0, 0.55),
            Paragraph(Find.Text("b")).Text.Style!.Foreground!.Color);
    }

    // Flutter: 'disabled items should not interact'
    [Fact]
    public void DisabledItemsShouldNotInteract()
    {
        int interactions = 0;
        var node = new FocusNode();
        node.AddListener(() => interactions += 1);
        _tester.PumpWidget(new CupertinoApp(home: new CupertinoMenuAnchor(
            controller: _controller,
            menuChildren:
            [
                new CupertinoMenuItem(
                    focusNode: node,
                    onFocusChange: _ => interactions += 1,
                    onHover: _ => interactions += 1,
                    child: new Text("a")),
            ])));
        OpenAndSettle();
        node.RequestFocus();
        _tester.Pump();
        void CheckAppearance()
        {
            _tester.Pump();
            Assert.Null(ItemColor("a"));
            ColorMatchers.AssertSameColorAs(
                CupertinoColors.SystemGrey.Color,
                Paragraph(Find.Text("a")).Text.Style!.Color);
        }

        TestGesture gesture = _tester.CreateGesture();
        gesture.Down(_tester.GetCenter(Find.Text("a")));
        CheckAppearance();
        _tester.PumpAndSettle();
        gesture.Up();
        CheckAppearance();
        Assert.True(_controller.IsOpen);
        Assert.Equal(0, interactions);
        _tester.PumpWidget(new SizedBox());
        node.Dispose();
    }

    // Flutter: 'hover color', 'pressed color', 'focused color', 'swiped color'
    [Theory]
    [InlineData("hovered", 0.05, Brightness.Light)]
    [InlineData("hovered", 0.05, Brightness.Dark)]
    [InlineData("pressed", 0.1, Brightness.Light)]
    [InlineData("pressed", 0.1, Brightness.Dark)]
    [InlineData("focused", 0.075, Brightness.Light)]
    [InlineData("focused", 0.075, Brightness.Dark)]
    [InlineData("swiped", 0.1, Brightness.Light)]
    [InlineData("swiped", 0.1, Brightness.Dark)]
    public void StateColors(string state, double opacity, Brightness brightness)
    {
        var customColor = CupertinoDynamicColor.WithBrightness(
            color: new Color(0xFF4B0000),
            darkColor: new Color(0xFF960000));
        WidgetState widgetState = state switch
        {
            "hovered" => WidgetState.Hovered,
            "pressed" => WidgetState.Pressed,
            "focused" => WidgetState.Focused,
            _ => WidgetState.Dragged,
        };
        var nodes = new Dictionary<string, FocusNode> { ["a"] = new(), ["b"] = new() };
        CupertinoMenuItem StateItem(string text, WidgetStateProperty<BoxDecoration>? decoration) => new(
            onPressed: () => { },
            focusNode: nodes[text],
            requestFocusOnHover: false,
            requestCloseOnActivate: false,
            decoration: decoration,
            child: new Text(text));
        _tester.PumpWidget(new CupertinoApp(
            theme: new CupertinoThemeData(brightness: brightness),
            home: new CupertinoMenuAnchor(
                controller: _controller,
                menuChildren:
                [
                    StateItem("a", null),
                    StateItem("b", WidgetStateProperty<BoxDecoration>.FromMap(
                    [
                        new(widgetState, new BoxDecoration(Color: customColor)),
                        new(WidgetStatesConstraint.Any, new BoxDecoration()),
                    ])),
                ])));
        OpenAndSettle();
        Assert.Null(ItemColor("a"));
        Assert.Null(ItemColor("b"));
        TestGesture gesture = _tester.CreateGesture(
            state == "hovered" ? PointerDeviceKind.Mouse : PointerDeviceKind.Touch);
        void Enter(string text)
        {
            Offset center = _tester.GetCenter(Find.Text(text));
            if (state == "focused")
            {
                nodes[text].RequestFocus();
                _tester.Pump();
            }
            else if (state == "pressed")
            {
                if (text == "b")
                {
                    gesture.Up();
                    _tester.PumpAndSettle();
                }

                gesture.Down(center);
                _tester.PumpAndSettle();
            }
            else if (state == "swiped" && text == "a")
            {
                gesture.Down(center);
                _tester.Pump();
                gesture.MoveBy(new Offset(30.0, 0.0));
            }
            else
            {
                gesture.MoveTo(center);
            }

            _tester.Pump();
        }

        bool dark = brightness == Brightness.Dark;
        int channel = dark ? 255 : 50;
        Enter("a");
        ColorMatchers.AssertSameColorAs(Color.FromRGBO(channel, channel, channel, opacity), ItemColor("a"));
        Assert.Null(ItemColor("b"));
        Enter("b");
        Assert.Null(ItemColor("a"));
        ColorMatchers.AssertSameColorAs(dark ? customColor.DarkColor : customColor.Color, ItemColor("b"));
        if (state is "pressed" or "swiped")
        {
            gesture.Up();
            _tester.PumpAndSettle();
            Assert.Null(ItemColor("b"));
        }

        _tester.PumpWidget(new SizedBox());
        nodes["a"].Dispose();
        nodes["b"].Dispose();
    }

    // Flutter: 'mouse cursor can be set and is inherited'
    [DebugOnlyFact]
    public void MouseCursorCanBeSetAndIsInherited()
    {
        _tester.PumpWidget(new CupertinoApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new MouseRegion(
                cursor: SystemMouseCursors.Forbidden,
                child: new CupertinoMenuItem(
                    onPressed: () => { },
                    mouseCursor: WidgetStateProperty<MouseCursor>.All(SystemMouseCursors.Text),
                    child: new Text("a"))))));
        TestGesture gesture = _tester.CreateGesture(PointerDeviceKind.Mouse);
        gesture.AddPointer(_tester.GetCenter(Find.Text("a")));
        _tester.Pump();
        MouseCursor? Cursor() => RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer);
        Assert.Equal(SystemMouseCursors.Text, Cursor());
        _tester.PumpWidget(new CupertinoApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new CupertinoMenuItem(
                onPressed: () => { },
                child: new MouseRegion(cursor: SystemMouseCursors.Basic, child: new Container())))));
        Assert.Equal(SystemMouseCursors.Basic, Cursor());
        gesture.RemovePointer();
    }

    // Flutter: 'LTR hasLeading shift', 'RTL hasLeading shift'
    [Theory]
    [InlineData(TextDirection.Ltr)]
    [InlineData(TextDirection.Rtl)]
    public void HasLeadingShift(TextDirection textDirection)
    {
        double Start(string text)
        {
            Rect rect = _tester.GetRect(Find.Text(text));
            return textDirection == TextDirection.Ltr ? rect.Left : -rect.Right;
        }

        Widget Build(Widget? leading) => App(
            Anchor(
                Item("a"),
                new CupertinoMenuItem(onPressed: () => { }, leading: leading, child: new Text("b")),
                new CupertinoMenuItem(onPressed: () => { }, leadingWidth: 3.0, child: new Text("c"))),
            textDirection: textDirection);
        _tester.PumpWidget(Build(null));
        OpenAndSettle();
        double a = Start("a");
        Assert.Equal(a, Start("b"), 1e-9);
        AssertClose(16.0 - 3.0, a - Start("c"), 0.01);
        _tester.PumpWidget(Build(new Icon(CupertinoIcons.LeftChevron)));
        _tester.PumpAndSettle();
        Assert.Equal(Start("a"), Start("b"), 1e-9);
        AssertClose(32.0 - 3.0, Start("a") - Start("c"), 0.01);
        AssertClose(32.0 - 16.0, Start("a") - a, 0.01);
    }

    // Flutter: 'LTR child layout', 'RTL child layout'
    [Theory]
    [InlineData(TextDirection.Ltr)]
    [InlineData(TextDirection.Rtl)]
    public void ChildLayout(TextDirection textDirection)
    {
        PumpItem(Item("child"), textDirection: textDirection);
        AssertClose(22.0, ChildRect.Height, 0.1);
        AssertClose(ItemRect.Top + 10.83, ChildRect.Top, 0.1);
        AssertClose(
            16.0,
            textDirection == TextDirection.Ltr ? ChildRect.Left - ItemRect.Left : ItemRect.Right - ChildRect.Right,
            0.1);
    }

    // Flutter: 'child text overflow' and variants, 'subtitle text overflow', '... in large text mode'
    [Theory]
    [InlineData(false, 0.0, 2, 44.0, null)]
    [InlineData(false, 6.0, 2, 58.0, 87.0)]
    [InlineData(false, 11.0, 100, 3400.0, 3433.0)]
    [InlineData(true, 0.0, 2, 40.0, null)]
    [InlineData(true, 11.0, 100, 3100.0, null)]
    public void TextOverflow(bool subtitle, double units, int maxLines, double height, double? itemHeight)
    {
        string longText = string.Concat(Enumerable.Repeat("Very long text ", 1000));
        _tester.PumpWidget(App(new MediaQuery(
            new MediaQueryData(TextScaler: Scaler(units)),
            new CupertinoMenuAnchor(controller: _controller, menuChildren:
            [
                new CupertinoMenuItem(
                    onPressed: () => { },
                    subtitle: subtitle ? new Text(longText) : null,
                    child: new Text(subtitle ? "child" : longText)),
            ]))));
        OpenAndSettle();
        RenderParagraph paragraph = Paragraph(Find.Text(longText));
        Assert.Equal(maxLines, paragraph.MaxLines);
        AssertClose(height, paragraph.Size.Height, 1.0);
        if (itemHeight is double expected)
        {
            AssertClose(expected, ItemRect.Height, 1.0);
        }
    }

    // Flutter: 'LTR child with leading and trailing', 'RTL child with leading and trailing'
    [Theory]
    [InlineData(TextDirection.Ltr)]
    [InlineData(TextDirection.Rtl)]
    public void ChildWithLeadingAndTrailing(TextDirection textDirection)
    {
        PumpItem(
            new CupertinoMenuItem(
                onPressed: () => { },
                leadingWidth: 33.0,
                trailingWidth: 47.0,
                leading: new Icon(CupertinoIcons.Star, key: LeadingKey),
                trailing: new Icon(CupertinoIcons.Heart, key: TrailingKey),
                child: new Text("child")),
            textDirection: textDirection);
        Rect leading = _tester.GetRect(Find.ByKey(LeadingKey));
        Rect trailing = _tester.GetRect(Find.ByKey(TrailingKey));
        if (textDirection == TextDirection.Ltr)
        {
            AssertClose(ItemRect.Left + 33.0, ChildRect.Left, 0.1);
            Assert.True(ChildRect.Right <= ItemRect.Right - 47.0);
            Assert.True(ChildRect.Left > leading.Right);
            Assert.True(ChildRect.Right < trailing.Left);
        }
        else
        {
            AssertClose(ItemRect.Right - 33.0, ChildRect.Right, 0.1);
            Assert.True(ChildRect.Right < leading.Right);
            Assert.True(ChildRect.Left > trailing.Left);
        }

        AssertClose(ChildRect.Center.Dy, leading.Center.Dy, 0.1);
        AssertClose(ChildRect.Center.Dy, trailing.Center.Dy, 0.1);
    }

    /// <summary>
    /// The alignment of the leading (or trailing) widget's center within the space beside the child, with a
    /// horizontal value that grows to the right as in upstream's helper.
    /// </summary>
    private Alignment SlotAlignment(Key key, bool left, Rect? child = null)
    {
        Rect childRect = child ?? ChildRect;
        Rect item = ItemRect;
        double start = left ? item.Left : childRect.Right;
        double width = left ? childRect.Left - item.Left : item.Right - childRect.Right;
        Offset center = _tester.GetRect(Find.ByKey(key)).Center;
        return new Alignment(
            ((center.Dx - start) / width * 2.0) - 1.0,
            ((center.Dy - item.Top) / item.Height * 2.0) - 1.0);
    }

    // Flutter: 'LTR/RTL leading position', 'LTR/RTL trailing position', Subtitle 'default layout'
    [Theory]
    [InlineData(TextDirection.Ltr)]
    [InlineData(TextDirection.Rtl)]
    public void LeadingAndTrailingPosition(TextDirection textDirection)
    {
        bool ltr = textDirection == TextDirection.Ltr;
        double sign = ltr ? 1.0 : -1.0;
        PumpItem(FullItem(), textDirection: textDirection);
        Alignment leading = SlotAlignment(LeadingKey, left: ltr);
        AssertClose(0.168 * sign, leading.X, 0.01);
        AssertClose(0.0, leading.Y, 0.01);
        Alignment trailing = SlotAlignment(TrailingKey, left: !ltr);
        AssertClose(-0.2727 * sign, trailing.X, 0.01);
        AssertClose(0.0, trailing.Y, 0.01);

        Rect subtitle = _tester.GetRect(Find.Text("subtitle"));
        AssertClose(20.0, subtitle.Height, 0.1);
        AssertClose(ChildRect.Bottom + 1.0, subtitle.Top, 0.1);
        Assert.Equal(ChildRect.Left, subtitle.Left);
        Assert.Equal(ChildRect.Right, subtitle.Right);
    }

    // Flutter: 'child adjusts to dynamic type', 'leadingMidpointAlignment adjusts to dynamic type', 'leadingWidth
    // adjusts to dynamic type', the trailing counterparts and 'subtitle adjusts to dynamic type'
    [Theory]
    [InlineData(-10, 19.0, 16.0, 30.0, 0.1673, 40.5, -0.2963)]
    [InlineData(-3, 19.0, 16.0, 30.0, 0.1673, 40.5, -0.2963)]
    [InlineData(0, 22.0, 20.0, 32.0, 0.168, 44.0, -0.2727)]
    [InlineData(36, 124.0, 110.0, 61.0, 0.1765, 16.0, null)]
    [InlineData(46, 124.0, 110.0, 61.0, 0.1765, 16.0, null)]
    public void ItemAdjustsToDynamicType(
        int units,
        double childHeight,
        double subtitleHeight,
        double leadingWidth,
        double leadingX,
        double trailingWidth,
        double? trailingX)
    {
        PumpItem(FullItem(), units);
        AssertClose(childHeight, ChildRect.Height, 0.1);
        Rect subtitle = _tester.GetRect(Find.Text("subtitle"));
        AssertClose(subtitleHeight, subtitle.Height, units >= 36 ? 3.0 : 0.1);
        AssertClose(ChildRect.Bottom + 1.0, subtitle.Top, 0.1);
        Assert.Equal(ChildRect.Left, subtitle.Left);
        Assert.Equal(ChildRect.Right, subtitle.Right);

        AssertClose(leadingWidth, ChildRect.Left - ItemRect.Left, units >= 36 ? 0.5 : 0.1);
        Alignment leading = SlotAlignment(LeadingKey, left: true);
        AssertClose(leadingX, leading.X, 0.01);
        AssertClose(0.0, leading.Y, 0.01);

        AssertClose(trailingWidth, ItemRect.Right - ChildRect.Right, units >= 36 ? 0.5 : 0.25);
        Finds.NWidgets(Find.ByKey(TrailingKey), trailingX is null ? 0 : 1);
        if (trailingX is double x)
        {
            Alignment trailing = SlotAlignment(TrailingKey, left: false);
            AssertClose(x, trailing.X, 0.01);
            AssertClose(0.0, trailing.Y, 0.01);
        }
    }

    // Flutter: 'leadingWidth is quantized to pixel ratio', 'trailingWidth is quantized to pixel ratio', 'minimum
    // height constraint is quantized to pixel ratio'
    [Theory]
    [InlineData(2.0, 0.5, 0.5, 0.5)]
    [InlineData(3.0, 1.0 / 3.0, 2.0 / 3.0, 2.0 / 3.0)]
    public void DimensionsAreQuantizedToThePixelRatio(double ratio, double leading, double trailing, double height)
    {
        PumpItem(FullItem(), -1.0, ratio);
        AssertClose(leading, Fraction(ChildRect.Left - ItemRect.Left), 0.01);
        PumpItem(FullItem(), -3.0, ratio);
        AssertClose(trailing, Fraction(ItemRect.Right - ChildRect.Right), 0.01);
        PumpItem(Item("child"), 0.0, ratio);
        AssertClose(height, Fraction(ItemRect.Height), 0.01);
    }

    // Flutter: 'custom leadingWidth', 'custom trailingWidth', 'custom leadingMidpointAlignment',
    // 'custom trailingMidpointAlignment'
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CustomSlotWidthAndMidpointAlignment(bool leading)
    {
        Widget slot = new Container(key: LeadingKey, color: CupertinoColors.SystemBlue, width: 5.0, height: 5.0);
        PumpItem(new CupertinoMenuItem(
            padding: EdgeInsetsGeometry.Zero,
            leadingWidth: leading ? 60.0 : null,
            leadingMidpointAlignment: leading ? new Alignment(0.5, 0.5) : null,
            leading: leading ? slot : null,
            trailingWidth: leading ? null : 60.0,
            trailingMidpointAlignment: leading ? null : new Alignment(0.5, 0.5),
            trailing: leading ? null : slot,
            onPressed: () => { },
            child: new Center(key: ChildKey, child: new Text("child"))));
        Rect child = _tester.GetRect(Find.ByKey(ChildKey));
        AssertClose(60.0, leading ? child.Left - ItemRect.Left : ItemRect.Right - child.Right, 1.0);
        Alignment alignment = SlotAlignment(LeadingKey, left: leading, child);
        AssertClose(0.5, alignment.X, 0.01);
        AssertClose(0.5, alignment.Y, 0.01);
    }

    // Flutter: 'default padding', 'padding adjusts to dynamic type'
    [Theory]
    [InlineData(-10, 9.3)]
    [InlineData(-3, 9.3)]
    [InlineData(0, 10.8)]
    [InlineData(36, 30.5)]
    [InlineData(46, 30.5)]
    public void PaddingAdjustsToDynamicType(int units, double vertical)
    {
        PumpItem(
            new CupertinoMenuItem(onPressed: () => { }, subtitle: new Text("subtitle"), child: new Text("child")),
            units);
        AssertClose(vertical, ChildRect.Top - ItemRect.Top, 0.1);
        AssertClose(vertical, ItemRect.Bottom - _tester.GetRect(Find.Text("subtitle")).Bottom, 0.1);
        AssertClose(16.0, ChildRect.Left - ItemRect.Left, 0.1);
        AssertClose(16.0, ItemRect.Right - ChildRect.Right, 0.1);
    }

    // Flutter: 'LTR/RTL custom padding', 'LTR/RTL custom padding is added to leading and trailing width'
    [Theory]
    [InlineData(TextDirection.Ltr, null, null)]
    [InlineData(TextDirection.Rtl, null, null)]
    [InlineData(TextDirection.Ltr, 19.0, 23.0)]
    [InlineData(TextDirection.Rtl, 19.0, 23.0)]
    public void CustomPadding(TextDirection textDirection, double? leadingWidth, double? trailingWidth)
    {
        PumpItem(
            new CupertinoMenuItem(
                padding: EdgeInsetsGeometry.Directional(start: 7.0, top: 17.0, end: 13.0, bottom: 11.0),
                leadingWidth: leadingWidth,
                trailingWidth: trailingWidth,
                onPressed: () => { },
                child: new Center(key: ChildKey, child: new Text("child"))),
            textDirection: textDirection);
        Rect child = _tester.GetRect(Find.ByKey(ChildKey));
        Rect item = ItemRect;
        AssertClose(17.0, child.Top - item.Top, 0.1);
        AssertClose(11.0, item.Bottom - child.Bottom, 0.1);
        double left = child.Left - item.Left;
        double right = item.Right - child.Right;
        AssertClose(7.0 + (leadingWidth ?? 16.0), textDirection == TextDirection.Ltr ? left : right, 0.1);
        AssertClose(13.0 + (trailingWidth ?? 16.0), textDirection == TextDirection.Ltr ? right : left, 0.1);
    }

    // Flutter: 'padding is applied before constraints', 'custom constraints applied', 'custom constraints are
    // constrained by menu constraints'
    [Fact]
    public void CustomConstraints()
    {
        CupertinoMenuItem Constrained(BoxConstraints constraints) => new(
            padding: EdgeInsets.FromLTRB(30.0, 7.0, 30.0, 11.0),
            constraints: constraints,
            onPressed: () => { },
            child: new Text("child"));
        PumpItem(Constrained(new BoxConstraints(0.0, 50.0, 100.0, double.PositiveInfinity)));
        AssertSize(new Size(50.0, 100.0), ItemRect.Size);
        PumpItem(Constrained(new BoxConstraints(500.0, double.PositiveInfinity, 0.0, double.PositiveInfinity)));
        Assert.Equal(262.0, _tester.GetSize(Find.ByType<CupertinoMenuItem>()).Width);
    }

    // Flutter: 'minimum height constraint adjusts to dynamic type'
    [Theory]
    [InlineData(-10, 37.5)]
    [InlineData(-3, 37.5)]
    [InlineData(0, 43.5)]
    [InlineData(36, 123.0)]
    [InlineData(46, 123.0)]
    public void MinimumHeightAdjustsToDynamicType(int units, double height)
    {
        PumpItem(Item("child"), units, 2.0);
        AssertClose(height, ItemRect.Height, 0.1);
    }

    // Flutter: 'unconstrained width outside of menu'
    [Fact]
    public void UnconstrainedWidthOutsideOfAMenu()
    {
        _tester.Binding.SetSurfaceSize(new Size(800.0, 800.0));
        _tester.PumpWidget(App(new Column(children: [new Center(child: Item("child"))])));
        Assert.Equal(800.0, ItemRect.Width);
        AssertClose(43.5, ItemRect.Height, 0.25);
    }

    // Flutter: 'onFocusChange is called on enabled items'
    [Fact]
    public void OnFocusChangeIsCalledOnEnabledItems()
    {
        var changes = new List<bool>();
        var disabledChanges = new List<bool>();
        var node = new FocusNode();
        _tester.PumpWidget(App(Anchor(
            new CupertinoMenuItem(
                focusNode: node,
                onFocusChange: changes.Add,
                onPressed: () => { },
                child: new Text("a")),
            new CupertinoMenuItem(onFocusChange: disabledChanges.Add, child: new Text("b")),
            Item("c"))));
        OpenAndSettle();
        Focus(node);
        Key(LogicalKeyboardKey.ArrowDown);
        Key(LogicalKeyboardKey.ArrowUp);
        _controller.Close();
        _tester.PumpAndSettle();
        Assert.Equal([true, false, true, false], changes);
        Assert.Empty(disabledChanges);
        node.Dispose();
    }

    // Flutter: 'onHover is called on enabled items', 'respects requestFocusOnHover property'
    [Fact]
    public void HoverReportsAndFocusesEnabledItems()
    {
        var hovers = new List<string>();
        var focusChanges = new List<string>();
        CupertinoMenuItem HoverItem(string text, bool enabled = true, bool requestFocus = true) => new(
            onPressed: enabled ? () => { } : null,
            onHover: value => hovers.Add($"{text}:{value}"),
            onFocusChange: value => focusChanges.Add($"{text}:{value}"),
            requestFocusOnHover: requestFocus,
            child: new Text(text));
        _tester.PumpWidget(App(new CupertinoMenuAnchor(controller: _controller, menuChildren:
        [
            HoverItem("a"), HoverItem("b", enabled: false), HoverItem("c"), HoverItem("d", requestFocus: false),
        ])));
        OpenAndSettle();
        TestGesture gesture = _tester.CreateGesture(PointerDeviceKind.Mouse);
        foreach (string text in new[] { "a", "b", "c", "d", "a" })
        {
            gesture.MoveTo(_tester.GetCenter(Find.Text(text)));
            _tester.Pump();
        }

        Assert.Equal(["a:True", "a:False", "c:True", "c:False", "d:True", "d:False", "a:True"], hovers);
        Assert.Equal(["a:True", "a:False", "c:True", "c:False", "a:True"], focusChanges);
        gesture.RemovePointer();
    }

    // Flutter: 'onPressed is called when set'
    [Fact]
    public void OnPressedIsCalledUnlessTheMenuIsClosing()
    {
        int pressed = 0;
        _tester.PumpWidget(App(new CupertinoMenuAnchor(
            controller: _controller,
            menuChildren: [Item("a", onPressed: () => pressed += 1)],
            child: new AnchorButton())));
        _controller.Open();
        _tester.Pump();
        _tester.Pump(Ms(100));
        // Items can be pressed while the menu is still opening.
        _tester.Tap(Find.Text("a"));
        _tester.Pump();
        Assert.Equal(1, pressed);
        OpenAndSettle();
        Offset center = _tester.GetCenter(Find.Text("a"));
        _tester.TapAt(center);
        _tester.PumpAndSettle();
        Assert.Equal(2, pressed);
        OpenAndSettle();
        _tester.Tap(Find.Text("anchor"));
        _tester.Pump();
        _tester.TapAt(center);
        _tester.PumpAndSettle();
        Assert.Equal(2, pressed);
    }

    // Flutter: 'HitTestBehavior can be set'
    [Fact]
    public void HitTestBehaviorCanBeSet()
    {
        _tester.PumpWidget(App(Anchor(
            Item("a"),
            new CupertinoMenuItem(
                onPressed: () => { },
                behavior: HitTestBehavior.Translucent,
                child: new Text("b")))));
        OpenAndSettle();
        HitTestBehavior? Behavior(string text) => _tester.FirstWidget<RawGestureDetector>(Find.Descendant(
            of: Find.WidgetWithText<CupertinoMenuItem>(text),
            matching: Find.ByType<RawGestureDetector>())).Behavior;
        Assert.Equal(HitTestBehavior.Opaque, Behavior("a"));
        Assert.Equal(HitTestBehavior.Translucent, Behavior("b"));
    }

    // Flutter: 'Focus node can be changed', 'Autofocus works'
    [Fact]
    public void FocusNodeCanBeChangedAndAutofocusWorks()
    {
        var first = new FocusNode(debugLabel: "Node 1");
        var second = new FocusNode(debugLabel: "Node 2");
        Widget Build(FocusNode? node) => App(Anchor(new CupertinoMenuItem(
            onPressed: () => { },
            autofocus: true,
            focusNode: node,
            child: new Text("a"))));
        _tester.PumpWidget(Build(first));
        _controller.Open();
        _tester.Pump();
        Assert.True(first.HasPrimaryFocus);
        _tester.PumpWidget(Build(second));
        _tester.Pump();
        Focus(second);
        Assert.False(first.HasPrimaryFocus);
        _tester.PumpWidget(Build(null));
        _tester.Pump();
        Assert.False(first.HasPrimaryFocus);
        Assert.False(second.HasPrimaryFocus);
        _tester.PumpWidget(new SizedBox());
        first.Dispose();
        second.Dispose();
    }

    // Flutter: 'Changing DeviceGestureSettings does not throw'
    [Fact]
    public void ChangingDeviceGestureSettingsDoesNotThrow()
    {
        Widget Build(double touchSlop) => App(new MediaQuery(
            new MediaQueryData(GestureSettings: new DeviceGestureSettings(touchSlop)),
            Anchor(Item("a"))));
        _tester.PumpWidget(Build(30.0));
        OpenAndSettle();
        TestGesture gesture = _tester.StartGesture(
            _tester.GetCenter(Find.ByType<CupertinoMenuItem>()),
            PointerDeviceKind.Touch);
        _tester.Pump();
        _tester.Pump(Ms(100));
        _tester.PumpWidget(Build(100.0));
        _tester.Pump();
        gesture.Up();
        _tester.PumpAndSettle();
        Assert.Null(_tester.TakeException());
    }

    // Flutter: 'CupertinoMenuItem default semantics', 'CupertinoMenuItem disabled semantics'
    [Theory]
    [InlineData(true, TextDirection.Rtl)]
    [InlineData(false, TextDirection.Ltr)]
    public void ItemSemantics(bool enabled, TextDirection textDirection)
    {
        SemanticsHandle handle = _tester.EnsureSemantics();
        _tester.PumpWidget(new Directionality(textDirection, new Center(child: new CupertinoMenuItem(
            onPressed: enabled ? () => { } : null,
            constraints: BoxConstraints.Tight(new Size(250.0, 48.0)),
            child: new Text("a")))));
        SemanticsMatchers.ExpectSemantics(
            _tester.GetSemantics(Find.WidgetWithText<CupertinoMenuItem>("a")),
            SemanticsMatchers.MatchesSemantics(
                label: "a",
                textDirection: textDirection,
                rect: Rect.FromLTRB(0.0, 0.0, 250.0, 48.0),
                hasEnabledState: true,
                isEnabled: enabled,
                isFocusable: enabled,
                hasTapAction: enabled,
                hasDismissAction: enabled,
                hasFocusAction: enabled));
        handle.Dispose();
    }

    // Flutter: 'CupertinoMenuAnchor semantics', 'CupertinoMenuAnchor semantics (web)'
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AnchorSemantics(bool web)
    {
        PlatformDefaults.DebugIsWebOverride = web;
        SemanticsHandle handle = _tester.EnsureSemantics();
        _tester.PumpWidget(App(Anchor(new CupertinoMenuItem(
            onPressed: () => { },
            constraints: BoxConstraints.Tight(new Size(250.0, 48.0)),
            child: new Text("a")))));
        _tester.Tap(Find.ByType<AnchorButton>());
        _tester.PumpAndSettle();
        SemanticsMatchers.ExpectSemantics(
            _tester.GetSemantics(Find.ByType<AnchorButton>()),
            SemanticsMatchers.ContainsSemantics(
                label: "anchor",
                textDirection: TextDirection.Ltr,
                isButton: true,
                isFocusable: true,
                hasTapAction: true,
                hasFocusAction: true));
        SemanticsNode item = _tester.GetSemantics(Find.WidgetWithText<CupertinoMenuItem>("a"));
        SemanticsMatchers.ExpectSemantics(
            item,
            SemanticsMatchers.ContainsSemantics(
                label: "a",
                textDirection: TextDirection.Ltr,
                hasEnabledState: true,
                isEnabled: true,
                isFocusable: true,
                hasTapAction: true,
                hasDismissAction: true,
                hasFocusAction: true));
        SemanticsMatchers.ExpectSemantics(
            item.Parent!,
            SemanticsMatchers.ContainsSemantics(hasImplicitScrolling: true));
        handle.Dispose();
    }
}
