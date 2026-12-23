using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/visibility_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class VisibilityDartParityTests
{
    [Fact(DisplayName = "Visibility")]
    public void VisibilityStates()
    {
        using var tester = new FrameworkDartTester(devicePixelRatio: 3.0);
        var semantics = new SemanticsTester(tester);
        List<string> log = [];

        Widget testChild = new GestureDetector(
            onTap: () => log.Add("tap"),
            child: new Builder(builder: context =>
            {
                bool animating = TickerMode.Of(context);
                return new TestState(
                    log: log,
                    child: new Text($"a {(animating ? "true" : "false")}", textDirection: TextDirection.Rtl));
            }));

        Action expectedSemanticsWhenPresent = () => semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    TestSemantics.RootChild(
                        label: "a true",
                        textDirection: TextDirection.Rtl,
                        actions: SemanticsActions.Tap),
                ]),
            ignoreId: true,
            ignoreRect: true,
            ignoreTransform: true);

        Action expectedSemanticsWhenPresentWithIgnorePointer = () => semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [TestSemantics.RootChild(label: "a true", textDirection: TextDirection.Rtl)]),
            ignoreId: true,
            ignoreRect: true,
            ignoreTransform: true);

        Action expectedSemanticsWhenAbsent = () => semantics.ExpectHasSemantics(TestSemantics.Root());

        // We now run a sequence of pumpWidget calls one after the other. In
        // addition to verifying that the right behavior is seen in each case, this
        // also verifies that the widget can dynamically change from state to state.
        tester.PumpWidget(new Visibility(child: testChild));
        Finds.OneWidget(Find.ByType<Text>(skipOffstage: false));
        Finds.OneWidget(Find.Text("a true", skipOffstage: false));
        PaintAssert.Paints(Find.ByType<Visibility>(), PaintPattern.Paints.Paragraph());
        Assert.Equal(new Size(800.0, 600.0), tester.GetSize(Find.ByType<Visibility>()));
        expectedSemanticsWhenPresent();
        Assert.Equal((string[])["created new state"], log);
        tester.Tap(Find.ByType<Visibility>());
        Assert.Equal((string[])["created new state", "tap"], log);
        log.Clear();

        tester.PumpWidget(new Visibility(visible: false, child: testChild));
        Finds.Nothing(Find.ByType<Text>(skipOffstage: false));
        PaintAssert.PaintsNothing(Find.ByType<Visibility>());
        Assert.Equal(new Size(800.0, 600.0), tester.GetSize(Find.ByType<Visibility>()));
        expectedSemanticsWhenAbsent();
        Assert.Equal((string[])[], log);
        tester.Tap(Find.ByType<Visibility>());
        Assert.Equal((string[])[], log);
        log.Clear();

        tester.PumpWidget(new Center(child: new Visibility(visible: false, child: testChild)));
        Finds.Nothing(Find.ByType<Text>(skipOffstage: false));
        Finds.Nothing(Find.ByType<Placeholder>());
        PaintAssert.PaintsNothing(Find.ByType<Visibility>());
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<Visibility>()));
        expectedSemanticsWhenAbsent();
        Assert.Equal((string[])[], log);
        tester.Tap(Find.ByType<Visibility>());
        Assert.Equal((string[])[], log);
        log.Clear();

        tester.PumpWidget(new Center(child: new Visibility(
            replacement: new Placeholder(),
            visible: false,
            child: testChild)));
        Finds.Nothing(Find.ByType<Text>(skipOffstage: false));
        Finds.OneWidget(Find.ByType<Placeholder>());
        PaintAssert.Paints(Find.ByType<Visibility>(), PaintPattern.Paints.Path());
        Assert.Equal(new Size(800.0, 600.0), tester.GetSize(Find.ByType<Visibility>()));
        expectedSemanticsWhenAbsent();
        Assert.Equal((string[])[], log);
        tester.Tap(Find.ByType<Visibility>());
        Assert.Equal((string[])[], log);
        log.Clear();

        tester.PumpWidget(new Center(child: new Visibility(replacement: new Placeholder(), child: testChild)));
        Finds.OneWidget(Find.ByType<Text>(skipOffstage: false));
        Finds.OneWidget(Find.Text("a true", skipOffstage: false));
        Finds.Nothing(Find.ByType<Placeholder>());
        PaintAssert.Paints(Find.ByType<Visibility>(), PaintPattern.Paints.Paragraph());
        Assert.Equal(new Size(84.0, 14.0), tester.GetSize(Find.ByType<Visibility>()));
        expectedSemanticsWhenPresent();
        Assert.Equal((string[])["created new state"], log);
        tester.Tap(Find.ByType<Visibility>());
        Assert.Equal((string[])["created new state", "tap"], log);
        log.Clear();

        tester.PumpWidget(new Center(child: new Visibility(
            maintainState: true,
            maintainAnimation: true,
            maintainSize: true,
            maintainInteractivity: true,
            maintainSemantics: true,
            child: testChild)));
        Finds.OneWidget(Find.ByType<Text>(skipOffstage: false));
        Finds.OneWidget(Find.Text("a true", skipOffstage: false));
        Finds.Nothing(Find.ByType<Placeholder>());
        PaintAssert.Paints(Find.ByType<Visibility>(), PaintPattern.Paints.Paragraph());
        Assert.Equal(new Size(84.0, 14.0), tester.GetSize(Find.ByType<Visibility>()));
        expectedSemanticsWhenPresent();
        Assert.Equal((string[])["created new state"], log);
        tester.Tap(Find.ByType<Visibility>());
        Assert.Equal((string[])["created new state", "tap"], log);
        log.Clear();

        tester.PumpWidget(new Center(child: new Visibility(
            visible: false,
            maintainState: true,
            maintainAnimation: true,
            maintainSize: true,
            maintainInteractivity: true,
            maintainSemantics: true,
            child: testChild)));
        Finds.OneWidget(Find.ByType<Text>(skipOffstage: false));
        Finds.OneWidget(Find.Text("a true", skipOffstage: false));
        Finds.Nothing(Find.ByType<Placeholder>());
        PaintAssert.PaintsNothing(Find.ByType<Visibility>());
        Assert.Equal(new Size(84.0, 14.0), tester.GetSize(Find.ByType<Visibility>()));
        expectedSemanticsWhenPresent();
        Assert.Equal((string[])[], log);
        tester.Tap(Find.ByType<Visibility>());
        Assert.Equal((string[])["tap"], log);
        log.Clear();

        tester.PumpWidget(new Center(child: new Visibility(
            visible: false,
            maintainState: true,
            maintainAnimation: true,
            maintainSize: true,
            maintainInteractivity: true,
            child: testChild)));
        Finds.OneWidget(Find.ByType<Text>(skipOffstage: false));
        Finds.OneWidget(Find.Text("a true", skipOffstage: false));
        Finds.Nothing(Find.ByType<Placeholder>());
        PaintAssert.PaintsNothing(Find.ByType<Visibility>());
        Assert.Equal(new Size(84.0, 14.0), tester.GetSize(Find.ByType<Visibility>()));
        expectedSemanticsWhenAbsent();
        Assert.Equal((string[])[], log);
        tester.Tap(Find.ByType<Visibility>());
        Assert.Equal((string[])["tap"], log);
        log.Clear();

        tester.PumpWidget(new Center(child: new Visibility(
            visible: false,
            maintainState: true,
            maintainAnimation: true,
            maintainSize: true,
            maintainSemantics: true,
            child: testChild)));
        Finds.OneWidget(Find.ByType<Text>(skipOffstage: false));
        Finds.OneWidget(Find.Text("a true", skipOffstage: false));
        Finds.Nothing(Find.ByType<Placeholder>());
        PaintAssert.PaintsNothing(Find.ByType<Visibility>());
        Assert.Equal(new Size(84.0, 14.0), tester.GetSize(Find.ByType<Visibility>()));
        expectedSemanticsWhenPresentWithIgnorePointer();
        Assert.Equal((string[])[], log);
        tester.Tap(Find.ByType<Visibility>());
        Assert.Equal((string[])[], log);
        log.Clear();

        tester.PumpWidget(new Center(child: new Visibility(
            visible: false,
            maintainState: true,
            maintainAnimation: true,
            maintainSize: true,
            child: testChild)));
        Finds.OneWidget(Find.ByType<Text>(skipOffstage: false));
        Finds.OneWidget(Find.Text("a true", skipOffstage: false));
        Finds.Nothing(Find.ByType<Placeholder>());
        PaintAssert.PaintsNothing(Find.ByType<Visibility>());
        Assert.Equal(new Size(84.0, 14.0), tester.GetSize(Find.ByType<Visibility>()));
        expectedSemanticsWhenAbsent();
        Assert.Equal((string[])[], log);
        tester.Tap(Find.ByType<Visibility>());
        Assert.Equal((string[])[], log);
        log.Clear();

        tester.PumpWidget(new Center(child: new Visibility(
            visible: false,
            maintainState: true,
            maintainAnimation: true,
            child: testChild)));
        Finds.OneWidget(Find.ByType<Text>(skipOffstage: false));
        Finds.Nothing(Find.ByType<Text>());
        Finds.OneWidget(Find.Text("a true", skipOffstage: false));
        Finds.Nothing(Find.ByType<Placeholder>());
        PaintAssert.PaintsNothing(Find.ByType<Visibility>());
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<Visibility>()));
        expectedSemanticsWhenAbsent();
        Assert.Equal((string[])["created new state"], log);
        tester.Tap(Find.ByType<Visibility>());
        Assert.Equal((string[])["created new state"], log);
        log.Clear();

        tester.PumpWidget(new Center(child: new Visibility(visible: false, maintainState: true, child: testChild)));
        Finds.OneWidget(Find.ByType<Text>(skipOffstage: false));
        Finds.Nothing(Find.ByType<Text>());
        Finds.OneWidget(Find.Text("a false", skipOffstage: false));
        Finds.Nothing(Find.ByType<Placeholder>());
        PaintAssert.PaintsNothing(Find.ByType<Visibility>());
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<Visibility>()));
        expectedSemanticsWhenAbsent();
        Assert.Equal((string[])["created new state"], log);
        tester.Tap(Find.ByType<Visibility>());
        Assert.Equal((string[])["created new state"], log);
        log.Clear();

        // Now we toggle the visibility off and on a few times to make sure that works.
        tester.PumpWidget(new Center(child: new Visibility(maintainState: true, child: testChild)));
        Finds.OneWidget(Find.ByType<Text>());
        Finds.OneWidget(Find.Text("a true", skipOffstage: false));
        Finds.Nothing(Find.ByType<Placeholder>());
        PaintAssert.Paints(Find.ByType<Visibility>(), PaintPattern.Paints.Paragraph());
        Assert.Equal(new Size(84.0, 14.0), tester.GetSize(Find.ByType<Visibility>()));
        expectedSemanticsWhenPresent();
        Assert.Equal((string[])[], log);
        tester.Tap(Find.ByType<Visibility>());
        Assert.Equal((string[])["tap"], log);
        log.Clear();

        tester.PumpWidget(new Center(child: new Visibility(visible: false, maintainState: true, child: testChild)));
        Finds.OneWidget(Find.ByType<Text>(skipOffstage: false));
        Finds.Nothing(Find.ByType<Text>());
        Finds.OneWidget(Find.Text("a false", skipOffstage: false));
        Finds.Nothing(Find.ByType<Placeholder>());
        PaintAssert.PaintsNothing(Find.ByType<Visibility>());
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<Visibility>()));
        expectedSemanticsWhenAbsent();
        Assert.Equal((string[])[], log);
        tester.Tap(Find.ByType<Visibility>());
        Assert.Equal((string[])[], log);
        log.Clear();

        tester.PumpWidget(new Center(child: new Visibility(maintainState: true, child: testChild)));
        Finds.OneWidget(Find.ByType<Text>());
        Finds.OneWidget(Find.Text("a true", skipOffstage: false));
        Finds.Nothing(Find.ByType<Placeholder>());
        PaintAssert.Paints(Find.ByType<Visibility>(), PaintPattern.Paints.Paragraph());
        Assert.Equal(new Size(84.0, 14.0), tester.GetSize(Find.ByType<Visibility>()));
        expectedSemanticsWhenPresent();
        Assert.Equal((string[])[], log);
        tester.Tap(Find.ByType<Visibility>());
        Assert.Equal((string[])["tap"], log);
        log.Clear();

        tester.PumpWidget(new Center(child: new Visibility(visible: false, maintainState: true, child: testChild)));
        Finds.OneWidget(Find.ByType<Text>(skipOffstage: false));
        Finds.Nothing(Find.ByType<Text>());
        Finds.OneWidget(Find.Text("a false", skipOffstage: false));
        Finds.Nothing(Find.ByType<Placeholder>());
        PaintAssert.PaintsNothing(Find.ByType<Visibility>());
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<Visibility>()));
        expectedSemanticsWhenAbsent();
        Assert.Equal((string[])[], log);
        tester.Tap(Find.ByType<Visibility>());
        Assert.Equal((string[])[], log);
        log.Clear();

        // Same but without maintainState.
        tester.PumpWidget(new Center(child: new Visibility(visible: false, child: testChild)));
        Finds.Nothing(Find.ByType<Text>(skipOffstage: false));
        Finds.Nothing(Find.ByType<Placeholder>());
        PaintAssert.PaintsNothing(Find.ByType<Visibility>());
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<Visibility>()));
        expectedSemanticsWhenAbsent();
        Assert.Equal((string[])[], log);
        tester.Tap(Find.ByType<Visibility>());
        Assert.Equal((string[])[], log);
        log.Clear();

        tester.PumpWidget(new Center(child: new Visibility(child: testChild)));
        Finds.OneWidget(Find.ByType<Text>());
        Finds.OneWidget(Find.Text("a true", skipOffstage: false));
        Finds.Nothing(Find.ByType<Placeholder>());
        PaintAssert.Paints(Find.ByType<Visibility>(), PaintPattern.Paints.Paragraph());
        Assert.Equal(new Size(84.0, 14.0), tester.GetSize(Find.ByType<Visibility>()));
        expectedSemanticsWhenPresent();
        Assert.Equal((string[])["created new state"], log);
        tester.Tap(Find.ByType<Visibility>());
        Assert.Equal((string[])["created new state", "tap"], log);
        log.Clear();

        tester.PumpWidget(new Center(child: new Visibility(visible: false, child: testChild)));
        Finds.Nothing(Find.ByType<Text>(skipOffstage: false));
        Finds.Nothing(Find.ByType<Placeholder>());
        PaintAssert.PaintsNothing(Find.ByType<Visibility>());
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<Visibility>()));
        expectedSemanticsWhenAbsent();
        Assert.Equal((string[])[], log);
        tester.Tap(Find.ByType<Visibility>());
        Assert.Equal((string[])[], log);
        log.Clear();

        tester.PumpWidget(new Center(child: new Visibility(child: testChild)));
        Finds.OneWidget(Find.ByType<Text>());
        Finds.OneWidget(Find.Text("a true", skipOffstage: false));
        Finds.Nothing(Find.ByType<Placeholder>());
        PaintAssert.Paints(Find.ByType<Visibility>(), PaintPattern.Paints.Paragraph());
        Assert.Equal(new Size(84.0, 14.0), tester.GetSize(Find.ByType<Visibility>()));
        expectedSemanticsWhenPresent();
        Assert.Equal((string[])["created new state"], log);
        tester.Tap(Find.ByType<Visibility>());
        Assert.Equal((string[])["created new state", "tap"], log);
        log.Clear();

        semantics.Dispose();
    }

    [Fact(DisplayName = "Visibility with maintain* false excludes focus of child when not visible")]
    public void VisibilityWithMaintainFalseExcludesFocusOfChildWhenNotVisible()
    {
        using var tester = new FrameworkDartTester();
        void PumpVisibility(bool visible)
        {
            tester.PumpWidget(new Visibility(
                visible: visible,
                child: new Focus(child: new Text("child", textDirection: TextDirection.Ltr))));
        }

        PumpVisibility(true);

        Element child = tester.Element(Find.Text("child", skipOffstage: false));
        FocusNode childFocusNode = Focus.Of(child);

        childFocusNode.RequestFocus();
        tester.Pump();

        Assert.True(childFocusNode.HasFocus);

        PumpVisibility(false);
        childFocusNode.RequestFocus();

        Assert.False(childFocusNode.HasFocus);
    }

    [Fact(DisplayName = "Visibility with maintain* true does not exclude focus of child when not visible")]
    public void VisibilityWithMaintainTrueDoesNotExcludeFocusOfChildWhenNotVisible()
    {
        using var tester = new FrameworkDartTester();
        void PumpVisibility(bool visible)
        {
            tester.PumpWidget(Visibility.Maintain(
                visible: visible,
                child: new Focus(child: new Text("child", textDirection: TextDirection.Ltr))));
        }

        PumpVisibility(true);

        Element child = tester.Element(Find.Text("child", skipOffstage: false));
        FocusNode childFocusNode = Focus.Of(child);

        childFocusNode.RequestFocus();
        tester.Pump();

        Assert.True(childFocusNode.HasFocus);

        PumpVisibility(false);

        Assert.True(childFocusNode.HasFocus);
    }

    [Fact(DisplayName =
        "Visibility with maintain* true except maintainFocusability which is false excludes focus of child "
        + "when not visible")]
    public void VisibilityWithMaintainTrueExceptMaintainFocusabilityWhichIsFalseExcludesFocusOfC()
    {
        using var tester = new FrameworkDartTester();
        void PumpVisibility(bool visible)
        {
            tester.PumpWidget(new Visibility(
                visible: visible,
                maintainState: true,
                maintainAnimation: true,
                maintainInteractivity: true,
                maintainSemantics: true,
                maintainSize: true,
                child: new Focus(child: new Text("child", textDirection: TextDirection.Ltr))));
        }

        PumpVisibility(true);

        Element child = tester.Element(Find.Text("child", skipOffstage: false));
        FocusNode childFocusNode = Focus.Of(child);

        childFocusNode.RequestFocus();
        tester.Pump();

        Assert.True(childFocusNode.HasFocus);

        PumpVisibility(false);
        childFocusNode.RequestFocus();

        Assert.False(childFocusNode.HasFocus);
    }

    [DebugOnlyFact(DisplayName =
        "Visibility throws assertion error if maintainFocusability is true without maintainState")]
    public void VisibilityThrowsAssertionErrorIfMaintainFocusabilityIsTrueWithoutMaintainState()
    {
        using var tester = new FrameworkDartTester();
        Assert.ThrowsAny<AssertionError>(() => new Visibility(
            maintainFocusability: true,
            child: new Text("hello", textDirection: TextDirection.Ltr)));
    }

    [Fact(DisplayName = "Visibility does not force compositing when visible and maintain*")]
    public void VisibilityDoesNotForceCompositingWhenVisibleAndMaintain()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Visibility(
            maintainSize: true,
            maintainAnimation: true,
            maintainState: true,
            child: new Text("hello", textDirection: TextDirection.Ltr)));

        // Root transform from the tester and then the picture created by the text.
        Assert.Equal(2, tester.Layers.Count());
        Assert.DoesNotContain(tester.Layers, layer => layer is OpacityLayer);
        Assert.IsAssignableFrom<PictureLayer>(tester.Layers.Last());
    }

    [Fact(DisplayName = "SliverVisibility does not force compositing when visible and maintain*")]
    public void SliverVisibilityDoesNotForceCompositingWhenVisibleAndMaintain()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                slivers:
                [
                    new SliverVisibility(
                        maintainSize: true,
                        maintainAnimation: true,
                        maintainState: true,
                        sliver: new SliverList(@delegate: SliverChildListDelegate.Fixed(
                            [new Text("hello")],
                            addRepaintBoundaries: false))),
                ])));

        // This requires a lot more layers due to including sliver lists which do manage additional
        // offset layers. Just trust me this is one fewer layers than before...
        Assert.Equal(6, tester.Layers.Count());
        Assert.DoesNotContain(tester.Layers, layer => layer is OpacityLayer);
        Assert.IsAssignableFrom<PictureLayer>(tester.Layers.Last());
    }

    [Fact(DisplayName = "Visibility.of returns correct value")]
    public void VisibilityOfReturnsCorrectValue()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(textDirection: TextDirection.Ltr, child: new ShowVisibility()));
        Finds.OneWidget(Find.Text("is visible ? true", skipOffstage: false));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Visibility(maintainState: true, child: new ShowVisibility())));
        Finds.OneWidget(Find.Text("is visible ? true", skipOffstage: false));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Visibility(visible: false, maintainState: true, child: new ShowVisibility())));
        Finds.OneWidget(Find.Text("is visible ? false", skipOffstage: false));
    }

    [Fact(DisplayName = "Visibility.of works when multiple Visibility widgets are in hierarchy")]
    public void VisibilityOfWorksWhenMultipleVisibilityWidgetsAreInHierarchy()
    {
        using var tester = new FrameworkDartTester();
        bool didChangeDependencies = false;
        void HandleDidChangeDependencies()
        {
            didChangeDependencies = true;
        }

        Widget NewWidget(bool ancestorIsVisible, bool descendantIsVisible)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Visibility(
                    visible: ancestorIsVisible,
                    maintainState: true,
                    child: new Center(child: new Visibility(
                        visible: descendantIsVisible,
                        maintainState: true,
                        child: new ShowVisibility(onDidChangeDependencies: HandleDidChangeDependencies)))));
        }

        tester.PumpWidget(NewWidget(ancestorIsVisible: true, descendantIsVisible: true));
        Assert.True(didChangeDependencies);
        Finds.OneWidget(Find.Text("is visible ? true", skipOffstage: false));
        didChangeDependencies = false;

        tester.PumpWidget(NewWidget(ancestorIsVisible: true, descendantIsVisible: false));
        Assert.True(didChangeDependencies);
        Finds.OneWidget(Find.Text("is visible ? false", skipOffstage: false));
        didChangeDependencies = false;

        tester.PumpWidget(NewWidget(ancestorIsVisible: true, descendantIsVisible: false));
        Assert.False(didChangeDependencies);

        tester.PumpWidget(NewWidget(ancestorIsVisible: false, descendantIsVisible: false));
        Assert.True(didChangeDependencies);
        didChangeDependencies = false;

        tester.PumpWidget(NewWidget(ancestorIsVisible: false, descendantIsVisible: true));
        Assert.True(didChangeDependencies);
        Finds.OneWidget(Find.Text("is visible ? false", skipOffstage: false));
    }

    [Fact(DisplayName = "Visibility does not crash at zero area")]
    public void VisibilityDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.View.PhysicalSize = Size.Zero;
        tester.AddTearDown(tester.View.Reset);
        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: new Visibility(child: new Placeholder()))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<Visibility>()));
    }

    private sealed class TestState : StatefulWidget
    {
        public Widget Child { get; }

        public List<string> Log { get; }

        public TestState(Widget child, List<string> log, Key? key = null) : base(key: key)
        {
            Child = child;
            Log = log;
        }

        public override State CreateState() => new TestStateState();
    }

    private sealed class TestStateState : State<TestState>
    {
        public override void InitState()
        {
            base.InitState();
            Widget.Log.Add("created new state");
        }

        public override Widget Build(BuildContext context)
        {
            return Widget.Child;
        }
    }

    private sealed class ShowVisibility : StatefulWidget
    {
        public Action? OnDidChangeDependencies { get; }

        public ShowVisibility(Action? onDidChangeDependencies = null)
        {
            OnDidChangeDependencies = onDidChangeDependencies;
        }

        public override State CreateState() => new ShowVisibilityState();
    }

    private sealed class ShowVisibilityState : State<ShowVisibility>
    {
        public override void DidChangeDependencies()
        {
            base.DidChangeDependencies();
            if (Widget.OnDidChangeDependencies != null)
            {
                Widget.OnDidChangeDependencies!();
            }
        }

        public override Widget Build(BuildContext context)
        {
            return new Text($"is visible ? {(Visibility.Of(context) ? "true" : "false")}");
        }
    }
}
