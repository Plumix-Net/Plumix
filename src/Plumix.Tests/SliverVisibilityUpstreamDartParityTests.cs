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

// Dart parity source: flutter/packages/flutter/test/widgets/sliver_visibility_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SliverVisibilityUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "SliverVisibility")]
    public void SliverVisibility()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        List<string> log = [];
        var anchor = new ValueKey<string>("drag");

        Widget BoilerPlate(Widget sliver)
        {
            return new Localizations(
                locale: new Locale("en", "us"),
                delegates: [DefaultWidgetsLocalizations.Delegate],
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new MediaQuery(
                        data: new MediaQueryData(),
                        child: new CustomScrollView(slivers: [sliver]))));
        }

        Widget testChild = new SliverToBoxAdapter(child: new GestureDetector(
            onTap: () => log.Add("tap"),
            child: new Builder(builder: context =>
            {
                bool animating = TickerMode.Of(context);
                return new TestState(
                    key: anchor,
                    log: log,
                    child: new Text($"a {(animating ? "true" : "false")}", textDirection: TextDirection.Rtl));
            })));

        // We now run a sequence of pumpWidget calls one after the other. In
        // addition to verifying that the right behavior is seen in each case, this
        // also verifies that the widget can dynamically change from state to state.
        // Default
        tester.PumpWidget(BoilerPlate(new SliverVisibility(sliver: testChild)));
        Finds.OneWidget(Find.ByType<Text>(skipOffstage: false));
        Finds.OneWidget(Find.Text("a true", skipOffstage: false));
        Finds.OneWidget(Find.ByType<SliverVisibility>());
        PaintAssert.Paints(Find.ByType<SliverVisibility>(), PaintPattern.Paints.Paragraph());
        RenderViewport renderViewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
        RenderSliver renderSliver = renderViewport.LastChild!;
        Assert.Equal(14.0, renderSliver.Geometry!.ScrollExtent);
        Assert.Equal(800.0, renderSliver.Constraints.CrossAxisExtent);
        Assert.Equal(1, semantics.NodesWith(label: "a true").Count);
        Assert.Equal((string[])["created new state"], log);
        tester.Tap(Find.ByKey(anchor));
        Assert.Equal((string[])["created new state", "tap"], log);
        log.Clear();

        // visible: false
        tester.PumpWidget(BoilerPlate(new SliverVisibility(sliver: testChild, visible: false)));
        Finds.Nothing(Find.ByType<Text>());
        Finds.Nothing(Find.ByType<Text>(skipOffstage: false));
        Finds.OneWidget(Find.ByType<SliverVisibility>(skipOffstage: false));
        PaintAssert.PaintsNothing(Find.ByType<SliverVisibility>(skipOffstage: false));
        renderViewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
        renderSliver = renderViewport.LastChild!;
        Assert.Equal(0.0, renderSliver.Geometry!.ScrollExtent);
        Assert.Equal(0, semantics.NodesWith(label: "a true").Count);
        Assert.Equal((string[])[], log);
        Finds.Nothing(Find.ByKey(anchor));
        log.Clear();

        // visible: false, with replacementSliver
        tester.PumpWidget(BoilerPlate(new SliverVisibility(
            sliver: testChild,
            replacementSliver: new SliverToBoxAdapter(child: new Placeholder()),
            visible: false)));
        Finds.Nothing(Find.ByType<Text>(skipOffstage: false));
        Finds.OneWidget(Find.ByType<Placeholder>());
        Finds.OneWidget(Find.ByType<SliverVisibility>());
        PaintAssert.Paints(Find.ByType<SliverVisibility>(), PaintPattern.Paints.Path());
        renderViewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
        renderSliver = renderViewport.LastChild!;
        Assert.Equal(400.0, renderSliver.Geometry!.ScrollExtent);
        Assert.Equal(0, semantics.NodesWith(label: "a true").Count);
        Assert.Equal((string[])[], log);
        Finds.Nothing(Find.ByKey(anchor));
        log.Clear();

        // visible: true, with replacementSliver
        tester.PumpWidget(BoilerPlate(new SliverVisibility(
            sliver: testChild,
            replacementSliver: new SliverToBoxAdapter(child: new Placeholder()))));
        Finds.OneWidget(Find.ByType<Text>(skipOffstage: false));
        Finds.OneWidget(Find.Text("a true", skipOffstage: false));
        Finds.Nothing(Find.ByType<Placeholder>());
        Finds.OneWidget(Find.ByType<SliverVisibility>());
        PaintAssert.Paints(Find.ByType<SliverVisibility>(), PaintPattern.Paints.Paragraph());
        renderViewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
        renderSliver = renderViewport.LastChild!;
        Assert.Equal(14.0, renderSliver.Geometry!.ScrollExtent);
        Assert.Equal(1, semantics.NodesWith(label: "a true").Count);
        Assert.Equal((string[])["created new state"], log);
        tester.Tap(Find.ByKey(anchor));
        Assert.Equal((string[])["created new state", "tap"], log);
        log.Clear();

        // visible: true, maintain all
        tester.PumpWidget(BoilerPlate(new SliverVisibility(
            sliver: testChild,
            maintainState: true,
            maintainAnimation: true,
            maintainSize: true,
            maintainInteractivity: true,
            maintainSemantics: true)));
        Finds.OneWidget(Find.ByType<Text>(skipOffstage: false));
        Finds.OneWidget(Find.Text("a true", skipOffstage: false));
        Finds.OneWidget(Find.ByType<SliverVisibility>());
        PaintAssert.Paints(Find.ByType<SliverVisibility>(), PaintPattern.Paints.Paragraph());
        renderViewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
        renderSliver = renderViewport.LastChild!;
        Assert.Equal(14.0, renderSliver.Geometry!.ScrollExtent);
        Assert.Equal(1, semantics.NodesWith(label: "a true").Count);
        Assert.Equal((string[])["created new state"], log);
        tester.Tap(Find.ByKey(anchor));
        Assert.Equal((string[])["created new state", "tap"], log);
        log.Clear();

        // visible: false, maintain all
        tester.PumpWidget(BoilerPlate(new SliverVisibility(
            sliver: testChild,
            visible: false,
            maintainState: true,
            maintainAnimation: true,
            maintainSize: true,
            maintainInteractivity: true,
            maintainSemantics: true)));
        Finds.OneWidget(Find.ByType<Text>(skipOffstage: false));
        Finds.OneWidget(Find.Text("a true", skipOffstage: false));
        Finds.OneWidget(Find.ByType<SliverVisibility>());
        PaintAssert.PaintsNothing(Find.ByType<SliverVisibility>());
        renderViewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
        renderSliver = renderViewport.LastChild!;
        Assert.Equal(14.0, renderSliver.Geometry!.ScrollExtent);
        Assert.Equal(1, semantics.NodesWith(label: "a true").Count);
        Assert.Equal((string[])[], log);
        tester.Tap(Find.ByKey(anchor));
        Assert.Equal((string[])["tap"], log);
        log.Clear();

        // visible: false, maintain all, replacementSliver
        tester.PumpWidget(BoilerPlate(new SliverVisibility(
            sliver: testChild,
            replacementSliver: new SliverToBoxAdapter(child: new Placeholder()),
            visible: false,
            maintainState: true,
            maintainAnimation: true,
            maintainSize: true,
            maintainInteractivity: true,
            maintainSemantics: true)));
        Finds.OneWidget(Find.ByType<Text>(skipOffstage: false));
        Finds.OneWidget(Find.Text("a true", skipOffstage: false));
        Finds.Nothing(Find.ByType<Placeholder>());
        Finds.OneWidget(Find.ByType<SliverVisibility>());
        PaintAssert.PaintsNothing(Find.ByType<SliverVisibility>());
        renderViewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
        renderSliver = renderViewport.LastChild!;
        Assert.Equal(14.0, renderSliver.Geometry!.ScrollExtent);
        Assert.Equal(800.0, renderSliver.Constraints.CrossAxisExtent);
        Assert.Equal(1, semantics.NodesWith(label: "a true").Count);
        Assert.Equal((string[])[], log);
        tester.Tap(Find.ByKey(anchor));
        Assert.Equal((string[])["tap"], log);
        log.Clear();

        // visible: false, maintain all but semantics
        tester.PumpWidget(BoilerPlate(new SliverVisibility(
            sliver: testChild,
            visible: false,
            maintainState: true,
            maintainAnimation: true,
            maintainSize: true,
            maintainInteractivity: true)));
        Finds.OneWidget(Find.ByType<Text>(skipOffstage: false));
        Finds.OneWidget(Find.Text("a true", skipOffstage: false));
        Finds.OneWidget(Find.ByType<SliverVisibility>());
        PaintAssert.PaintsNothing(Find.ByType<SliverVisibility>());
        renderViewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
        renderSliver = renderViewport.LastChild!;
        Assert.Equal(14.0, renderSliver.Geometry!.ScrollExtent);
        Assert.Equal(800.0, renderSliver.Constraints.CrossAxisExtent);
        Assert.Equal(0, semantics.NodesWith(label: "a true").Count);
        Assert.Equal((string[])[], log);
        tester.Tap(Find.ByKey(anchor));
        Assert.Equal((string[])["tap"], log);
        log.Clear();

        // visible: false, maintain all but interactivity
        tester.PumpWidget(BoilerPlate(new SliverVisibility(
            sliver: testChild,
            visible: false,
            maintainState: true,
            maintainAnimation: true,
            maintainSize: true,
            maintainSemantics: true)));
        Finds.OneWidget(Find.ByType<Text>(skipOffstage: false));
        Finds.OneWidget(Find.Text("a true", skipOffstage: false));
        Finds.OneWidget(Find.ByType<SliverVisibility>());
        PaintAssert.PaintsNothing(Find.ByType<SliverVisibility>());
        renderViewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
        renderSliver = renderViewport.LastChild!;
        Assert.Equal(14.0, renderSliver.Geometry!.ScrollExtent);
        Assert.Equal(800.0, renderSliver.Constraints.CrossAxisExtent);
        Assert.Equal(1, semantics.NodesWith(label: "a true").Count);
        Assert.Equal((string[])[], log);
        tester.Tap(Find.ByKey(anchor));
        Assert.Equal((string[])[], log);
        log.Clear();

        // visible: false, maintain state, animation, size.
        tester.PumpWidget(BoilerPlate(new SliverVisibility(
            sliver: testChild,
            visible: false,
            maintainState: true,
            maintainAnimation: true,
            maintainSize: true)));
        Finds.OneWidget(Find.ByType<Text>(skipOffstage: false));
        Finds.OneWidget(Find.Text("a true", skipOffstage: false));
        Finds.OneWidget(Find.ByType<SliverVisibility>());
        PaintAssert.PaintsNothing(Find.ByType<SliverVisibility>());
        renderViewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
        renderSliver = renderViewport.LastChild!;
        Assert.Equal(14.0, renderSliver.Geometry!.ScrollExtent);
        Assert.Equal(800.0, renderSliver.Constraints.CrossAxisExtent);
        Assert.Equal(0, semantics.NodesWith(label: "a true").Count);
        Assert.Equal((string[])[], log);
        tester.Tap(Find.ByKey(anchor));
        Assert.Equal((string[])[], log);
        log.Clear();

        // visible: false, maintain state and animation.
        tester.PumpWidget(BoilerPlate(new SliverVisibility(
            sliver: testChild,
            visible: false,
            maintainState: true,
            maintainAnimation: true)));
        Finds.OneWidget(Find.ByType<Text>(skipOffstage: false));
        Finds.Nothing(Find.ByType<Text>());
        Finds.OneWidget(Find.Text("a true", skipOffstage: false));
        Finds.OneWidget(Find.ByType<SliverVisibility>(skipOffstage: false));
        PaintAssert.PaintsNothing(Find.ByType<SliverVisibility>(skipOffstage: false));
        renderViewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
        renderSliver = renderViewport.LastChild!;
        Assert.Equal(0.0, renderSliver.Geometry!.ScrollExtent);
        Assert.Equal(800.0, renderSliver.Constraints.CrossAxisExtent);
        Assert.Equal(0, semantics.NodesWith(label: "a true").Count);
        Assert.Equal((string[])["created new state"], log);
        Finds.Nothing(Find.ByKey(anchor));
        log.Clear();

        // visible: false, maintain state.
        tester.PumpWidget(BoilerPlate(new SliverVisibility(sliver: testChild, visible: false, maintainState: true)));
        Finds.OneWidget(Find.ByType<Text>(skipOffstage: false));
        Finds.Nothing(Find.ByType<Text>());
        Finds.OneWidget(Find.Text("a false", skipOffstage: false));
        Finds.OneWidget(Find.ByType<SliverVisibility>(skipOffstage: false));
        PaintAssert.PaintsNothing(Find.ByType<SliverVisibility>(skipOffstage: false));
        renderViewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
        renderSliver = renderViewport.LastChild!;
        Assert.Equal(0.0, renderSliver.Geometry!.ScrollExtent);
        Assert.Equal(800.0, renderSliver.Constraints.CrossAxisExtent);
        Assert.Equal(0, semantics.NodesWith(label: "a true").Count);
        Assert.Equal((string[])["created new state"], log);
        Finds.Nothing(Find.ByKey(anchor));
        log.Clear();

        // Now we toggle the visibility off and on a few times to make sure that
        // works.
        // visible: true, maintain state
        tester.PumpWidget(BoilerPlate(new SliverVisibility(sliver: testChild, maintainState: true)));
        Finds.OneWidget(Find.ByType<Text>());
        Finds.OneWidget(Find.Text("a true"));
        Finds.OneWidget(Find.ByType<SliverVisibility>());
        PaintAssert.Paints(Find.ByType<SliverVisibility>(), PaintPattern.Paints.Paragraph());
        renderViewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
        renderSliver = renderViewport.LastChild!;
        Assert.Equal(14.0, renderSliver.Geometry!.ScrollExtent);
        Assert.Equal(800.0, renderSliver.Constraints.CrossAxisExtent);
        Assert.Equal(1, semantics.NodesWith(label: "a true").Count);
        Assert.Equal((string[])[], log);
        tester.Tap(Find.ByKey(anchor));
        Assert.Equal((string[])["tap"], log);
        log.Clear();

        // visible: false, maintain state.
        tester.PumpWidget(BoilerPlate(new SliverVisibility(sliver: testChild, visible: false, maintainState: true)));
        Finds.OneWidget(Find.ByType<Text>(skipOffstage: false));
        Finds.Nothing(Find.ByType<Text>());
        Finds.OneWidget(Find.Text("a false", skipOffstage: false));
        Finds.OneWidget(Find.ByType<SliverVisibility>(skipOffstage: false));
        PaintAssert.PaintsNothing(Find.ByType<SliverVisibility>(skipOffstage: false));
        renderViewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
        renderSliver = renderViewport.LastChild!;
        Assert.Equal(0.0, renderSliver.Geometry!.ScrollExtent);
        Assert.Equal(800.0, renderSliver.Constraints.CrossAxisExtent);
        Assert.Equal(0, semantics.NodesWith(label: "a false").Count);
        Assert.Equal((string[])[], log);
        Finds.Nothing(Find.ByKey(anchor));
        log.Clear();

        // visible: true, maintain state.
        tester.PumpWidget(BoilerPlate(new SliverVisibility(sliver: testChild, maintainState: true)));
        Finds.OneWidget(Find.ByType<Text>());
        Finds.OneWidget(Find.Text("a true", skipOffstage: false));
        Finds.OneWidget(Find.ByType<SliverVisibility>(skipOffstage: false));
        PaintAssert.Paints(Find.ByType<SliverVisibility>(skipOffstage: false), PaintPattern.Paints.Paragraph());
        renderViewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
        renderSliver = renderViewport.LastChild!;
        Assert.Equal(14.0, renderSliver.Geometry!.ScrollExtent);
        Assert.Equal(800.0, renderSliver.Constraints.CrossAxisExtent);
        Assert.Equal(1, semantics.NodesWith(label: "a true").Count);
        Assert.Equal((string[])[], log);
        tester.Tap(Find.ByKey(anchor));
        Assert.Equal((string[])["tap"], log);
        log.Clear();

        // visible: false, maintain state.
        tester.PumpWidget(BoilerPlate(new SliverVisibility(sliver: testChild, visible: false, maintainState: true)));
        Finds.OneWidget(Find.ByType<Text>(skipOffstage: false));
        Finds.Nothing(Find.ByType<Text>());
        Finds.OneWidget(Find.Text("a false", skipOffstage: false));
        Finds.OneWidget(Find.ByType<SliverVisibility>(skipOffstage: false));
        PaintAssert.PaintsNothing(Find.ByType<SliverVisibility>(skipOffstage: false));
        renderViewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
        renderSliver = renderViewport.LastChild!;
        Assert.Equal(0.0, renderSliver.Geometry!.ScrollExtent);
        Assert.Equal(800.0, renderSliver.Constraints.CrossAxisExtent);
        Assert.Equal(0, semantics.NodesWith(label: "a false").Count);
        Assert.Equal((string[])[], log);
        Finds.Nothing(Find.ByKey(anchor));
        log.Clear();

        // Same but without maintainState.
        // visible: false.
        tester.PumpWidget(BoilerPlate(new SliverVisibility(sliver: testChild, visible: false)));
        Finds.Nothing(Find.ByType<Text>(skipOffstage: false));
        Finds.OneWidget(Find.ByType<SliverVisibility>(skipOffstage: false));
        PaintAssert.PaintsNothing(Find.ByType<SliverVisibility>(skipOffstage: false));
        renderViewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
        renderSliver = renderViewport.LastChild!;
        Assert.Equal(0.0, renderSliver.Geometry!.ScrollExtent);
        Assert.Equal(800.0, renderSliver.Constraints.CrossAxisExtent);
        Assert.Equal(0, semantics.NodesWith(label: "a true").Count);
        Assert.Equal((string[])[], log);
        Finds.Nothing(Find.ByKey(anchor));
        log.Clear();

        // visible: true.
        tester.PumpWidget(BoilerPlate(new SliverVisibility(sliver: testChild)));
        Finds.OneWidget(Find.ByType<Text>());
        Finds.OneWidget(Find.Text("a true", skipOffstage: false));
        Finds.OneWidget(Find.ByType<SliverVisibility>());
        PaintAssert.Paints(Find.ByType<SliverVisibility>(), PaintPattern.Paints.Paragraph());
        renderViewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
        renderSliver = renderViewport.LastChild!;
        Assert.Equal(14.0, renderSliver.Geometry!.ScrollExtent);
        Assert.Equal(800.0, renderSliver.Constraints.CrossAxisExtent);
        Assert.Equal(1, semantics.NodesWith(label: "a true").Count);
        Assert.Equal((string[])["created new state"], log);
        tester.Tap(Find.ByKey(anchor));
        Assert.Equal((string[])["created new state", "tap"], log);
        log.Clear();

        //visible: false.
        tester.PumpWidget(BoilerPlate(new SliverVisibility(sliver: testChild, visible: false)));
        Finds.Nothing(Find.ByType<Text>(skipOffstage: false));
        Finds.OneWidget(Find.ByType<SliverVisibility>(skipOffstage: false));
        PaintAssert.PaintsNothing(Find.ByType<SliverVisibility>(skipOffstage: false));
        renderViewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
        renderSliver = renderViewport.LastChild!;
        Assert.Equal(0.0, renderSliver.Geometry!.ScrollExtent);
        Assert.Equal(800.0, renderSliver.Constraints.CrossAxisExtent);
        Assert.Equal(0, semantics.NodesWith(label: "a true").Count);
        Assert.Equal((string[])[], log);
        Finds.Nothing(Find.ByKey(anchor));
        log.Clear();

        // visible: true.
        tester.PumpWidget(BoilerPlate(new SliverVisibility(sliver: testChild)));
        Finds.OneWidget(Find.ByType<Text>());
        Finds.OneWidget(Find.Text("a true", skipOffstage: false));
        Finds.OneWidget(Find.ByType<SliverVisibility>());
        PaintAssert.Paints(Find.ByType<SliverVisibility>(), PaintPattern.Paints.Paragraph());
        renderViewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
        renderSliver = renderViewport.LastChild!;
        Assert.Equal(14.0, renderSliver.Geometry!.ScrollExtent);
        Assert.Equal(800.0, renderSliver.Constraints.CrossAxisExtent);
        Assert.Equal(1, semantics.NodesWith(label: "a true").Count);
        Assert.Equal((string[])["created new state"], log);
        tester.Tap(Find.ByKey(anchor));
        Assert.Equal((string[])["created new state", "tap"], log);
        log.Clear();

        semantics.Dispose();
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
}
