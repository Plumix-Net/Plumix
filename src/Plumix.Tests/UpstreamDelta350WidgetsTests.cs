using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Regression coverage for the Flutter 3.47.0 -> 3.50.4 upstream deltas of the widgets library.
//
// Dart parity sources:
// flutter/packages/flutter/test/widgets/accessibility_inspector_test.dart
// flutter/packages/flutter/test/widgets/app_lifecycle_listener_test.dart
// flutter/packages/flutter/test/widgets/context_menu_button_item_test.dart
// flutter/packages/flutter/test/widgets/fade_in_image_test.dart
// flutter/packages/flutter/test/widgets/focus_traversal_test.dart
// flutter/packages/flutter/test/widgets/form_test.dart
// flutter/packages/flutter/test/widgets/heroes_test.dart
// flutter/packages/flutter/test/widgets/inherited_model_test.dart
// flutter/packages/flutter/test/widgets/raw_tooltip_test.dart
// flutter/packages/flutter/test/widgets/routes_test.dart
// flutter/packages/flutter/test/widgets/scroll_physics_test.dart
// flutter/packages/flutter/test/widgets/scrollable_selection_test.dart
// flutter/packages/flutter/test/widgets/scrollbar_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class UpstreamDelta350WidgetsTests : UpstreamDartTestBase
{
    private static readonly Offset OverThumb = new(796.0, 5.0);
    private static readonly Offset OverContent = new(100.0, 100.0);

    private static readonly IWidgetStateProperty<MouseCursor?> GrabCursors =
        WidgetStateProperty<MouseCursor?>.ResolveWith(states =>
            states.Contains(WidgetState.Dragged) ? SystemMouseCursors.Grabbing
            : states.Contains(WidgetState.Hovered) ? SystemMouseCursors.Grab
            : null);

    private static MouseCursor? ActiveCursor =>
        RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1);

    // ------------------------------------------------------------------ RawScrollbar.mouseCursor

    private static Widget ScrollbarFrame(
        ScrollController controller,
        IWidgetStateProperty<MouseCursor?>? mouseCursor,
        bool interactive = true,
        double childHeight = 4000.0) =>
        new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new MouseRegion(
                    cursor: SystemMouseCursors.Text,
                    child: new RawScrollbar(
                        controller: controller,
                        thumbVisibility: true,
                        interactive: interactive,
                        mouseCursor: mouseCursor,
                        child: new SingleChildScrollView(
                            controller: controller,
                            child: new SizedBox(width: 4000.0, height: childHeight))))));

    private static TestGesture HoverThumb(FrameworkDartTester tester)
    {
        TestGesture gesture = tester.CreateGesture(PointerDeviceKind.Mouse, pointer: 1, device: 1);
        gesture.AddPointer(OverContent);
        tester.Pump();
        gesture.MoveTo(OverThumb);
        tester.Pump();
        return gesture;
    }

    [DebugOnlyFact]
    public void ScrollbarCursor_OnlyAppliesOverTheScrollbar()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        var resolvedStates = new List<IReadOnlySet<WidgetState>>();
        IWidgetStateProperty<MouseCursor?> cursor = WidgetStateProperty<MouseCursor?>.ResolveWith(states =>
        {
            resolvedStates.Add(states.ToHashSet());
            return SystemMouseCursors.Basic;
        });
        tester.PumpWidget(ScrollbarFrame(controller, cursor));

        TestGesture gesture = tester.CreateGesture(PointerDeviceKind.Mouse, pointer: 1, device: 1);
        gesture.AddPointer(OverContent);
        tester.Pump();
        Assert.Equal(SystemMouseCursors.Text, ActiveCursor);

        gesture.MoveTo(OverThumb);
        tester.Pump();
        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor);
        Assert.Equal([WidgetState.Hovered], resolvedStates[^1]);

        gesture.MoveTo(OverContent);
        tester.Pump();
        Assert.Equal(SystemMouseCursors.Text, ActiveCursor);
        Assert.DoesNotContain(WidgetState.Hovered, resolvedStates[^1]);
        gesture.RemovePointer();
    }

    [DebugOnlyFact]
    public void ScrollbarCursor_NullKeepsTheAncestorCursor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(ScrollbarFrame(new ScrollController(), mouseCursor: null));
        TestGesture gesture = HoverThumb(tester);
        Assert.Equal(SystemMouseCursors.Text, ActiveCursor);
        gesture.RemovePointer();
    }

    [DebugOnlyFact]
    public void ScrollbarCursor_FollowsTheDragAndThePropertyChange()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        tester.PumpWidget(ScrollbarFrame(controller, GrabCursors));
        tester.PumpAndSettle();
        TestGesture gesture = HoverThumb(tester);
        Assert.Equal(SystemMouseCursors.Grab, ActiveCursor);

        gesture.Down(OverThumb);
        tester.Pump();
        gesture.MoveBy(new Offset(0.0, 10.0));
        tester.Pump();
        Assert.Equal(SystemMouseCursors.Grabbing, ActiveCursor);

        gesture.Up();
        tester.Pump();
        Assert.Equal(SystemMouseCursors.Grab, ActiveCursor);

        tester.PumpWidget(ScrollbarFrame(
            controller,
            WidgetStateProperty<MouseCursor?>.ResolveWith(_ => SystemMouseCursors.Click)));
        gesture.MoveBy(new Offset(0.0, 1.0));
        tester.Pump();
        Assert.Equal(SystemMouseCursors.Click, ActiveCursor);
        gesture.RemovePointer();
    }

    [DebugOnlyFact]
    public void ScrollbarCursor_IsReleasedWhenTheDragEndsOffTheScrollbar()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(ScrollbarFrame(new ScrollController(), GrabCursors));
        tester.PumpAndSettle();
        TestGesture gesture = HoverThumb(tester);

        gesture.Down(OverThumb);
        tester.Pump();
        gesture.MoveTo(OverContent);
        tester.Pump();
        Assert.Equal(SystemMouseCursors.Grabbing, ActiveCursor);

        gesture.Up();
        tester.Pump();
        Assert.Equal(SystemMouseCursors.Text, ActiveCursor);
        gesture.RemovePointer();
    }

    [DebugOnlyFact]
    public void ScrollbarCursor_IsReleasedWhenTheScrollbarStopsBeingInteractive()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        tester.PumpWidget(ScrollbarFrame(controller, GrabCursors));
        tester.PumpAndSettle();
        TestGesture gesture = HoverThumb(tester);
        Assert.Equal(SystemMouseCursors.Grab, ActiveCursor);

        tester.PumpWidget(ScrollbarFrame(controller, GrabCursors, interactive: false));
        tester.Pump();
        Assert.Equal(SystemMouseCursors.Text, ActiveCursor);

        // The thumb drag recognizer is dropped without reporting a cancel.
        tester.PumpWidget(ScrollbarFrame(controller, GrabCursors));
        gesture.MoveTo(new Offset(796.0, 6.0));
        tester.Pump();
        gesture.Down(new Offset(796.0, 6.0));
        tester.Pump();
        gesture.MoveBy(new Offset(0.0, 10.0));
        tester.Pump();
        Assert.Equal(SystemMouseCursors.Grabbing, ActiveCursor);

        tester.PumpWidget(ScrollbarFrame(controller, GrabCursors, interactive: false));
        tester.Pump();
        Assert.Equal(SystemMouseCursors.Text, ActiveCursor);
        gesture.Up();
        tester.Pump();
        Assert.Equal(SystemMouseCursors.Text, ActiveCursor);
        gesture.RemovePointer();
    }

    [DebugOnlyFact]
    public void ScrollbarCursor_DragIsReleasedWhenTheChildStopsBeingScrollable()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        tester.PumpWidget(ScrollbarFrame(controller, GrabCursors));
        tester.PumpAndSettle();
        TestGesture gesture = HoverThumb(tester);
        gesture.Down(OverThumb);
        tester.Pump();
        gesture.MoveBy(new Offset(0.0, 10.0));
        tester.Pump();
        Assert.Equal(SystemMouseCursors.Grabbing, ActiveCursor);

        tester.PumpWidget(ScrollbarFrame(controller, GrabCursors, childHeight: 10.0));
        tester.PumpAndSettle();
        Assert.Equal(SystemMouseCursors.Grab, ActiveCursor);

        gesture.Up();
        gesture.MoveTo(OverContent);
        tester.Pump();
        Assert.Equal(SystemMouseCursors.Text, ActiveCursor);
        gesture.RemovePointer();
    }

    [DebugOnlyFact]
    public void ScrollbarCursor_ClearsTheDraggedStateOnCancel()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(ScrollbarFrame(new ScrollController(), GrabCursors));
        tester.PumpAndSettle();
        TestGesture mouse = HoverThumb(tester);

        TestGesture touch = tester.StartGesture(new Offset(796.0, 6.0), PointerDeviceKind.Touch, pointer: 2);
        touch.MoveBy(new Offset(0.0, 5.0));
        tester.Pump();
        MouseCursor[] ScrollbarCursors() => tester
            .WidgetList<MouseRegion>(Find.Descendant(
                of: Find.ByType<RawScrollbar>(),
                matching: Find.ByType<MouseRegion>()))
            .Select(static region => region.Cursor)
            .ToArray();
        Assert.Contains(SystemMouseCursors.Grabbing, ScrollbarCursors());

        touch.Cancel();
        tester.Pump();
        Assert.DoesNotContain(SystemMouseCursors.Grabbing, ScrollbarCursors());
        mouse.RemovePointer();
    }

    // ------------------------------------------------------------------ ScrollPhysics

    private static FixedScrollMetrics Metrics(double pixels) => new(
        minScrollExtent: 0.0,
        maxScrollExtent: 1000.0,
        pixels: pixels,
        viewportDimension: 500.0,
        axisDirection: AxisDirection.Down,
        devicePixelRatio: 1.0);

    [Fact]
    public void BouncingScrollPhysics_ReturnsWithTheRubberBandSpringWhenReleasedAtRest()
    {
        double[] expected = [185.7511436536831, 69.00628466755506, 25.635736232654022, 9.523639409892818];
        var physics = new BouncingScrollPhysics();
        Simulation leading = physics.CreateBallisticSimulation(Metrics(-500.0), 0.0)!;
        Simulation trailing = physics.CreateBallisticSimulation(Metrics(1500.0), 0.0)!;
        for (int i = 0; i < expected.Length; i++)
        {
            double time = (i + 1) * 0.1;
            Assert.InRange(leading.X(time), -expected[i] - 0.01, -expected[i] + 0.01);
            Assert.InRange(trailing.X(time), 1000.0 + expected[i] - 0.01, 1000.0 + expected[i] + 0.01);
        }

        Simulation moving = physics.CreateBallisticSimulation(Metrics(-500.0), -100.0)!;
        Assert.True(Math.Abs(moving.X(0.2) - leading.X(0.2)) > Constants.PrecisionErrorTolerance);
    }

    [Fact]
    public void ScrollPhysics_ShouldUpdateComparesTheParentChain()
    {
        ScrollPhysics clampingParent = new BouncingScrollPhysics(parent: new ClampingScrollPhysics());
        Assert.False(clampingParent.ShouldUpdate(clampingParent));
        Assert.False(clampingParent.ShouldUpdate(new BouncingScrollPhysics(parent: new ClampingScrollPhysics())));
        Assert.True(clampingParent.ShouldUpdate(
            new BouncingScrollPhysics(parent: new AlwaysScrollableScrollPhysics())));
        Assert.True(new BouncingScrollPhysics().ShouldUpdate(clampingParent));
    }

    [Fact]
    public void Scrollable_ReplacesThePositionWhenTheDecelerationRateChanges()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget Build(ScrollDecelerationRate rate) => new Directionality(
            textDirection: TextDirection.Ltr,
            child: new SingleChildScrollView(
                physics: new BouncingScrollPhysics(rate),
                child: new SizedBox(height: 2000.0)));
        ScrollPosition Position() => tester.State<ScrollableState>(Find.ByType<Scrollable>()).Position;

        tester.PumpWidget(Build(ScrollDecelerationRate.Normal));
        ScrollPosition first = Position();
        tester.PumpWidget(Build(ScrollDecelerationRate.Normal));
        Assert.Same(first, Position());
        tester.PumpWidget(Build(ScrollDecelerationRate.Fast));
        Assert.NotSame(first, Position());
    }

    [Fact]
    public void ScrollPhysics_PagedPhysicsDisallowSelectionEdgeScrolling()
    {
        Assert.True(new BouncingScrollPhysics().AllowSelectionEdgeScrolling);
        Assert.False(new PageScrollPhysics().AllowSelectionEdgeScrolling);
        Assert.False(new ClampingScrollPhysics(parent: new PageScrollPhysics()).AllowSelectionEdgeScrolling);
    }

    [Theory]
    [InlineData(Axis.Horizontal)]
    [InlineData(Axis.Vertical)]
    public void Selection_ScrollsTheListButDoesNotFlipThePage(Axis axis)
    {
        using FrameworkDartTester tester = CreateTester();
        var pageController = new PageController();
        var listController = new ScrollController();
        tester.PumpWidget(new TestWidgetsApp(home: new SelectableRegion(
            selectionControls: TestTextSelectionHandleControls.Instance,
            child: new PageView(
                scrollDirection: axis,
                controller: pageController,
                children:
                [
                    ListView.Builder(
                        scrollDirection: axis,
                        controller: listController,
                        itemCount: 100,
                        itemBuilder: static (_, index) => new Center(child: new Text($"Item {index}"))),
                    new Center(child: new Text("Second page")),
                ]))));
        tester.PumpAndSettle();

        Rect box = tester.GetRect(Find.ByType<PageView>());
        Offset target = axis == Axis.Vertical
            ? new Offset(box.Center.Dx, box.Bottom + 40.0)
            : new Offset(box.Right + 40.0, box.Center.Dy);
        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.Text("Item 0")),
            PointerDeviceKind.Mouse);
        tester.Pump();
        gesture.MoveTo(target);
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        Assert.True(listController.Offset > 0.0);
        Assert.Equal(0.0, pageController.Page);
        gesture.Up();
        tester.PumpAndSettle();
    }

    // ------------------------------------------------------------------ FocusOrder, ContextMenuButtonItem

    [Fact]
    public void FocusOrder_ShorthandsCreateTheConcreteOrders()
    {
        Assert.Equal("a", Assert.IsType<LexicalFocusOrder>(FocusOrder.Lexical("a")).Order);
        Assert.Equal(2.0, Assert.IsType<NumericFocusOrder>(FocusOrder.Numeric(2.0)).Order);
    }

    [Fact]
    public void ContextMenuButtonItem_KindAndTypeDescribeEachOther()
    {
        static void OnPressed()
        {
        }

        Assert.Same(ContextMenuButtonKind.Custom, new ContextMenuButtonItem(null).Kind);
        foreach (ContextMenuButtonType type in Enum.GetValues<ContextMenuButtonType>())
        {
            var byType = new ContextMenuButtonItem(OnPressed, type: type);
            Assert.Equal(type, byType.Type);
            var byKind = new ContextMenuButtonItem(OnPressed, kind: byType.Kind);
            Assert.Equal(type, byKind.Type);
            Assert.Equal(byType, byKind);
            Assert.Equal(byType.GetHashCode(), byKind.GetHashCode());
        }

        var translate = new ContextMenuButtonItem(OnPressed, kind: ContextMenuButtonKind.Translate, label: "T");
        Assert.Equal(ContextMenuButtonType.Custom, translate.Type);
        Assert.Equal(translate, translate.CopyWith());
        Assert.Same(ContextMenuButtonKind.Cut, translate.CopyWith(type: ContextMenuButtonType.Cut).Kind);
        Assert.Equal("U", translate.CopyWith(label: "U").Label);
    }

    // ------------------------------------------------------------------ Form

    private static readonly Key SemanticsWrapperKey = new ValueKey<string>("semantics wrapper");
    private static readonly Key FocusWrapperKey = new ValueKey<string>("focus wrapper");

    private sealed class WrappingFormField(SemanticsValidationResult result, bool focusIncludesSemantics)
        : FormField<string>(initialValue: "value", builder: static _ => new Text("field"))
    {
        public SemanticsValidationResult Result { get; } = result;

        public bool IncludesSemantics { get; } = focusIncludesSemantics;

        public override State CreateState() => new WrappingFormFieldState();
    }

    private sealed class WrappingFormFieldState : FormFieldState<string>
    {
        private WrappingFormField Field => (WrappingFormField)StateWidget;

        protected override SemanticsValidationResult SemanticsValidationResult => Field.Result;

        protected override bool FocusIncludesSemantics => Field.IncludesSemantics;

        protected override Widget WrapWithSemantics(Widget child) =>
            new KeyedSubtree(key: SemanticsWrapperKey, child: base.WrapWithSemantics(child));

        protected override Widget WrapWithFocus(Widget child) =>
            new KeyedSubtree(key: FocusWrapperKey, child: base.WrapWithFocus(child));
    }

    [Fact]
    public void FormField_DelegatesWrappingToTheVirtualMethods()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(TextDirection.Ltr, new Form(
            child: new WrappingFormField(SemanticsValidationResult.Invalid, focusIncludesSemantics: true))));
        Finds.One(Find.ByKey(SemanticsWrapperKey));
        Finds.Nothing(Find.ByKey(FocusWrapperKey));
        Assert.Equal(
            SemanticsValidationResult.Invalid,
            tester.GetSemantics(Find.Text("field")).GetSemanticsData().ValidationResult);

        tester.PumpWidget(new Directionality(TextDirection.Ltr, new Form(
            key: new UniqueKey(),
            autovalidateMode: AutovalidateMode.OnUnfocus,
            child: new WrappingFormField(SemanticsValidationResult.Valid, focusIncludesSemantics: false))));
        Finds.One(Find.ByKey(FocusWrapperKey));
        Finds.One(Find.ByKey(SemanticsWrapperKey));
        Focus focus = tester.Widget<Focus>(Find.Descendant(
            of: Find.ByKey(FocusWrapperKey),
            matching: Find.ByType<Focus>()));
        Assert.False(focus.IncludeSemantics);
    }

    // ------------------------------------------------------------------ routes and heroes

    [Fact]
    public void ShowGeneralDialog_AppliesTheBarrierBuilder()
    {
        using FrameworkDartTester tester = CreateTester();
        Key barrierKey = new ValueKey<string>("custom-barrier-padding");
        Color color = Color.FromARGB(0xFF, 0x00, 0xFF, 0x00);
        RouteBarrierDetails? captured = null;
        BuildContext? context = null;
        tester.PumpWidget(new TestWidgetsApp(home: new Builder(builder: homeContext =>
        {
            context = homeContext;
            return new SizedBox();
        })));
        _ = GeneralDialogs.ShowGeneralDialog<object>(
            context: context!,
            barrierDismissible: true,
            barrierLabel: "barrier_label",
            transitionDuration: TimeSpan.Zero,
            barrierColor: color,
            barrierBuilder: (_, details, barrier) =>
            {
                captured = details;
                return new Padding(key: barrierKey, insets: EdgeInsets.All(12.0), child: barrier);
            },
            pageBuilder: static (_, _, _) => new SizedBox());
        tester.PumpAndSettle();

        Finds.One(Find.ByKey(barrierKey));
        Assert.Equal(color, captured!.BarrierColor);
        Assert.Equal("barrier_label", captured.BarrierLabel);
        Assert.True(captured.BarrierDismissible);
        Assert.Equal(AnimationStatus.Completed, captured.Animation.Status);
    }

    [Fact]
    public void Hero_DoesNotResizeWhenItsNavigatorResizesDuringTheFlight()
    {
        using FrameworkDartTester tester = CreateTester();
        var heroController = new HeroController((begin, end) => new RectTween(begin: begin, end: end));
        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);
        Key shuttleKey = new ValueKey<string>("hero-shuttle");
        StateSetter updateHost = null!;
        double navigatorHeight = 600.0;
        Route Page(Alignment alignment) => new PageRouteBuilder(
            transitionDuration: TimeSpan.FromSeconds(1),
            pageBuilder: (_, _, _) => new Align(
                alignment: alignment,
                child: new Hero(
                    "hero",
                    new SizedBox(width: 100.0, height: 100.0),
                    flightShuttleBuilder: (_, _, _, _, _) =>
                        new SizedBox(key: shuttleKey, width: 100.0, height: 100.0))));
        tester.PumpWidget(new TestWidgetsApp(home: new StatefulBuilder((_, setState) =>
        {
            updateHost = setState;
            return new Align(
                alignment: Alignment.TopLeft,
                child: new SizedBox(
                    width: 400.0,
                    height: navigatorHeight,
                    child: new HeroControllerScope(
                        controller: heroController,
                        child: new Navigator(
                            key: navigatorKey,
                            onGenerateRoute: _ => Page(Alignment.TopLeft)))));
        })));
        tester.PumpAndSettle();

        _ = navigatorKey.CurrentState!.Push(Page(Alignment.TopRight));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200));
        Assert.Equal(new Size(100.0, 100.0), tester.GetSize(Find.ByKey(shuttleKey)));
        updateHost(() => navigatorHeight -= 100.0);
        tester.Pump();
        Assert.Equal(new Size(100.0, 100.0), tester.GetSize(Find.ByKey(shuttleKey)));
        tester.PumpAndSettle();
    }

    // ------------------------------------------------------------------ InheritedModel, lifecycle, traversal

    private sealed class AspectModel(int a, int c, Widget child) : InheritedModel<string>(child)
    {
        public int A { get; } = a;

        public int C { get; } = c;

        public override bool UpdateShouldNotify(InheritedWidget oldWidget) =>
            oldWidget is AspectModel old && (A != old.A || C != old.C);

        protected override bool UpdateShouldNotifyDependent(
            InheritedModel<string> oldWidget,
            IReadOnlySet<string> dependencies) =>
            oldWidget is AspectModel old
            && ((A != old.A && dependencies.Contains("a")) || (C != old.C && dependencies.Contains("c")));
    }

    [Fact]
    public void InheritedModel_UnconditionalDependencyIgnoresLaterAspects()
    {
        using FrameworkDartTester tester = CreateTester();
        int builds = 0;
        bool subscribeAll = false;
        Widget child = new Builder(builder: context =>
        {
            builds++;
            InheritedModel<string>.InheritFrom<AspectModel>(context, "a");
            if (subscribeAll)
            {
                InheritedModel<string>.InheritFrom<AspectModel>(context);
                InheritedModel<string>.InheritFrom<AspectModel>(context, "a");
            }

            return new SizedBox();
        });
        // A second dependent proves that the shared "every aspect" set is not mutated through the first.
        int otherBuilds = 0;
        Widget other = new Builder(builder: context =>
        {
            otherBuilds++;
            InheritedModel<string>.InheritFrom<AspectModel>(context, "a");
            return new SizedBox();
        });
        Widget children = new Directionality(TextDirection.Ltr, new Row(children: [child, other]));

        tester.PumpWidget(new AspectModel(1, 1, children));
        tester.PumpWidget(new AspectModel(1, 2, children));
        Assert.Equal((1, 1), (builds, otherBuilds));
        subscribeAll = true;
        tester.PumpWidget(new AspectModel(2, 2, children));
        Assert.Equal((2, 2), (builds, otherBuilds));
        tester.PumpWidget(new AspectModel(2, 3, children));
        Assert.Equal((3, 2), (builds, otherBuilds));
    }

    [Fact]
    public void AppLifecycleListener_DisposedDuringAnExitRequestIsNotAsked()
    {
        using FrameworkDartTester tester = CreateTester();
        var finishFirstRequest = new TaskCompletionSource();
        bool disposedListenerCalled = false;
        using var first = new AppLifecycleListener(
            binding: WidgetsBinding.Instance,
            onExitRequested: async () =>
            {
                await finishFirstRequest.Task;
                return AppExitResponse.Exit;
            });
        var second = new AppLifecycleListener(
            binding: WidgetsBinding.Instance,
            onExitRequested: () =>
            {
                disposedListenerCalled = true;
                return Task.FromResult(AppExitResponse.Exit);
            });

        Task<AppExitResponse> request = WidgetsBinding.Instance.HandleRequestAppExit();
        second.Dispose();
        finishFirstRequest.SetResult();
        Assert.Equal(AppExitResponse.Exit, Await(request));
        Assert.False(disposedListenerCalled);
    }

    [Fact]
    public void DirectionalFocusHistory_IsClearedByAnExplicitFocusRequest()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusNode[] nodes = [.. Enumerable.Range(0, 5).Select(static index => new FocusNode($"Node {index}"))];
        tester.PumpWidget(new Directionality(TextDirection.Ltr, new FocusTraversalGroup(
            policy: new WidgetOrderTraversalPolicy(),
            child: new FocusScope(child: new Column(children:
            [
                .. nodes.Select(static node => new Focus(
                    focusNode: node,
                    child: new SizedBox(width: 100.0, height: 100.0))),
            ])))));
        FocusScopeNode scope = nodes[0].EnclosingScope!;
        nodes[0].RequestFocus();
        tester.Pump();

        void Move(TraversalDirection direction, int expected)
        {
            Assert.True(scope.FocusInDirection(direction));
            tester.Pump();
            Assert.True(nodes[expected].HasPrimaryFocus, $"{direction} should focus {expected}");
        }

        Move(TraversalDirection.Down, 1);
        Move(TraversalDirection.Down, 2);
        Move(TraversalDirection.Down, 3);

        nodes[1].RequestFocus();
        tester.Pump();
        Move(TraversalDirection.Down, 2);
        Move(TraversalDirection.Up, 1);
        Move(TraversalDirection.Up, 0);
    }

    // ------------------------------------------------------------------ RawTooltip

    private static Widget Tooltip(AnimationStyle? style, Key key) => new TestWidgetsApp(home: new Center(
        child: new RawTooltip(
            key: key,
            semanticsTooltip: "tip",
            animationStyle: style,
            tooltipBuilder: static (_, animation) => new FadeTransition(
                opacity: animation,
                child: new Text("tip")),
            child: new SizedBox(width: 50.0, height: 50.0))));

    [Fact]
    public void RawTooltip_AnimationStyleChangesApplyToALiveTooltip()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<RawTooltipState>(null);
        tester.PumpWidget(Tooltip(new AnimationStyle(Duration: TimeSpan.FromMilliseconds(100)), key));
        double Opacity() => tester.Widget<FadeTransition>(Find.Ancestor(
            of: Find.Text("tip"),
            matching: Find.ByType<FadeTransition>()).First).Opacity.Value;

        key.CurrentState!.EnsureTooltipVisible();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.Equal(1.0, Opacity());

        tester.PumpWidget(Tooltip(
            new AnimationStyle(ReverseDuration: TimeSpan.FromSeconds(1), Curve: Curves.Linear),
            key));
        RawTooltip.DismissAllToolTips();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(500));
        Assert.Equal(0.5, Opacity(), 6);
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("tip"));
    }

    [Fact]
    public void RawTooltip_EscapeDismissesBeforeTheFocusedWidgetSeesIt()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<RawTooltipState>(null);
        var focusNode = new FocusNode();
        int escapes = 0;
        tester.PumpWidget(new TestWidgetsApp(home: new Column(children:
        [
            new Focus(
                autofocus: true,
                focusNode: focusNode,
                onKeyEvent: (_, _) =>
                {
                    escapes++;
                    return KeyEventResult.Handled;
                },
                child: new SizedBox(width: 10.0, height: 10.0)),
            new RawTooltip(
                key: key,
                semanticsTooltip: "tip",
                tooltipBuilder: static (_, _) => new Text("tip"),
                child: new SizedBox(width: 50.0, height: 50.0)),
        ])));
        tester.Pump();
        Assert.True(focusNode.HasPrimaryFocus);
        key.CurrentState!.EnsureTooltipVisible();
        tester.PumpAndSettle();
        Finds.One(Find.Text("tip"));

        tester.SendKeyDownEvent(LogicalKeyboardKey.Escape);
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("tip"));
        Assert.Equal(0, escapes);
        tester.SendKeyUpEvent(LogicalKeyboardKey.Escape);
    }

    // ------------------------------------------------------------------ AccessibilityInspector

    private static Dictionary<string, ServiceExtensionCallback> InspectorExtensions()
    {
        var extensions = new Dictionary<string, ServiceExtensionCallback>();
        AccessibilityInspector.Instance.InitServiceExtensions((name, callback) => extensions[name] = callback);
        return extensions;
    }

    [Fact]
    public void AccessibilityInspector_ReturnsTheSemanticsTree()
    {
        using var tester = new FrameworkDartTester(semanticsEnabled: false);
        tester.PumpWidget(new Directionality(TextDirection.Ltr, new Semantics(
            label: "Root Node",
            container: true,
            explicitChildNodes: true,
            child: new Column(children:
            [
                new Semantics(label: "Child Node 1", button: true, tooltip: "This is a tooltip",
                    child: new Text("Button 1")),
                new Semantics(label: "Child Node 2", value: "42", increasedValue: "43", decreasedValue: "41",
                    onIncrease: static () => { }, onDecrease: static () => { }, child: new Text("Value 2")),
            ]))));
        Dictionary<string, ServiceExtensionCallback> extensions = InspectorExtensions();
        Dictionary<string, object?> Call(AccessibilityServiceExtensions extension) =>
            Await(extensions[extension.ExtensionName()](new Dictionary<string, string>()));

        Assert.Equal(
            "Semantics not enabled.",
            Call(AccessibilityServiceExtensions.GetSemanticsTree)[AccessibilityInspectorKeys.Error]);
        Assert.Empty(Call(AccessibilityServiceExtensions.EnableSemantics));
        Assert.Equal(
            "rootSemanticsNode is null, needs a frame.",
            Call(AccessibilityServiceExtensions.GetSemanticsTree)[AccessibilityInspectorKeys.Error]);
        tester.Pump();

        Dictionary<string, object?> tree = Call(AccessibilityServiceExtensions.GetSemanticsTree);
        Assert.False(tree.ContainsKey(AccessibilityInspectorKeys.Error));
        List<Dictionary<string, object?>> nodes =
            [.. ((Dictionary<string, object?>)tree[AccessibilityInspectorKeys.Data]!).Values
                .Cast<Dictionary<string, object?>>()];
        Dictionary<string, object?> Node(string label) =>
            nodes.Single(node => ((string)node["label"]!).Contains(label, StringComparison.Ordinal));
        Assert.Contains("isButton", (List<string>)Node("Child Node 1")["flags"]!);
        Assert.Equal("This is a tooltip", Node("Child Node 1")["tooltip"]);
        Assert.Equal("42", Node("Child Node 2")["value"]);
        Assert.Equal(["increase", "decrease"], (List<string>)Node("Child Node 2")["actions"]!);
        Assert.Equal(
            [(int)Node("Child Node 1")["id"]!, (int)Node("Child Node 2")["id"]!],
            (List<int>)Node("Root Node")["childrenInTraversalOrder"]!);

        Assert.Empty(Call(AccessibilityServiceExtensions.DisposeSemantics));
        Assert.False(SemanticsBinding.Instance.SemanticsEnabled);
    }

    [Fact]
    public void AccessibilityInspector_ReportsIssues()
    {
        using var tester = new FrameworkDartTester(semanticsEnabled: false);
        tester.PumpWidget(new Directionality(TextDirection.Ltr, new Padding(
            insets: EdgeInsets.All(50.0),
            child: new Column(children:
            [
                new Semantics(onTap: static () => { }, child: new SizedBox(width: 20.0, height: 20.0)),
                new Semantics(button: true, label: "Accessible Button", onTap: static () => { },
                    child: new SizedBox(width: 48.0, height: 48.0)),
            ]))));
        Dictionary<string, ServiceExtensionCallback> extensions = InspectorExtensions();
        Dictionary<string, object?> Call(AccessibilityServiceExtensions extension) =>
            Await(extensions[extension.ExtensionName()](new Dictionary<string, string>()));
        Call(AccessibilityServiceExtensions.EnableSemantics);
        tester.Pump();

        Dictionary<string, object?> result = Call(AccessibilityServiceExtensions.GetIssuesAndSemanticsTree);
        var issues = (List<Dictionary<string, object?>>)result[AccessibilityInspectorKeys.Issues]!;
        Assert.Equal(
            ["minimumTapTarget", "labeledTapTarget", "unlabeledLeafNode"],
            issues.Select(static issue => (string)issue[AccessibilityInspectorKeys.Rule]!));
        Assert.Single(issues.Select(static issue => issue[AccessibilityInspectorKeys.NodeId]).Distinct());
        Assert.Contains(
            "expected tap target size",
            (string)issues[0][AccessibilityInspectorKeys.Description]!);
        Call(AccessibilityServiceExtensions.DisposeSemantics);
    }
}
