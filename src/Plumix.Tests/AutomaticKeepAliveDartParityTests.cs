using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/automatic_keep_alive_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class AutomaticKeepAliveDartParityTests
{
    [Fact(DisplayName = "AutomaticKeepAlive double")]
    public void AutomaticKeepAliveDouble()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(
                addAutomaticKeepAlives: false,
                addRepaintBoundaries: false,
                addSemanticIndexes: false,
                cacheExtent: 0.0,
                children:
                [
                    new AutomaticKeepAlive(child: new SizedBox(
                        height: 400.0,
                        child: new Stack(
                            children:
                            [
                                new Leaf(key: new GlobalObjectKey<LeafState>(0), child: new Placeholder()),
                                new Leaf(key: new GlobalObjectKey<LeafState>(1), child: new Placeholder()),
                            ]))),
                    new AutomaticKeepAlive(child: new SizedBox(key: new GlobalObjectKey<LeafState>(2), height: 400.0)),
                    new AutomaticKeepAlive(child: new SizedBox(key: new GlobalObjectKey<LeafState>(3), height: 400.0)),
                ])));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(0)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(1)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(2)));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(3), skipOffstage: false));
        tester.Drag(Find.ByType<ListView>(), new Offset(0.0, -1000.0));
        // move to bottom
        tester.Pump();
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(0), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(1), skipOffstage: false));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(2)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(3)));
        tester.Drag(Find.ByType<ListView>(), new Offset(0.0, 1000.0));
        // move to top
        tester.Pump();
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(0)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(1)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(2)));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(3), skipOffstage: false));
        new GlobalObjectKey<LeafState>(0).CurrentState!.SetKeepAlive(true);
        tester.Drag(Find.ByType<ListView>(), new Offset(0.0, -1000.0));
        // move to bottom
        tester.Pump();
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(0), skipOffstage: false));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(1), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(0)));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(1)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(2)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(3)));
        new GlobalObjectKey<LeafState>(1).CurrentState!.SetKeepAlive(true);
        tester.Pump();
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(0), skipOffstage: false));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(1), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(0)));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(1)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(2)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(3)));
        new GlobalObjectKey<LeafState>(0).CurrentState!.SetKeepAlive(false);
        tester.Pump();
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(0), skipOffstage: false));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(1), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(0)));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(1)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(2)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(3)));
        new GlobalObjectKey<LeafState>(1).CurrentState!.SetKeepAlive(false);
        tester.Pump();
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(0), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(1), skipOffstage: false));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(2)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(3)));
    }

    [Fact(DisplayName = "AutomaticKeepAlive double 2")]
    public void AutomaticKeepAliveDouble2()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(
                addAutomaticKeepAlives: false,
                addRepaintBoundaries: false,
                addSemanticIndexes: false,
                cacheExtent: 0.0,
                children:
                [
                    new AutomaticKeepAlive(child: new SizedBox(
                        height: 400.0,
                        child: new Stack(
                            children:
                            [
                                new Leaf(key: new GlobalObjectKey<LeafState>(0), child: new Placeholder()),
                                new Leaf(key: new GlobalObjectKey<LeafState>(1), child: new Placeholder()),
                            ]))),
                    new AutomaticKeepAlive(child: new SizedBox(
                        height: 400.0,
                        child: new Stack(
                            children:
                            [
                                new Leaf(key: new GlobalObjectKey<LeafState>(2), child: new Placeholder()),
                                new Leaf(key: new GlobalObjectKey<LeafState>(3), child: new Placeholder()),
                            ]))),
                    new AutomaticKeepAlive(child: new SizedBox(
                        height: 400.0,
                        child: new Stack(
                            children:
                            [
                                new Leaf(key: new GlobalObjectKey<LeafState>(4), child: new Placeholder()),
                                new Leaf(key: new GlobalObjectKey<LeafState>(5), child: new Placeholder()),
                            ]))),
                ])));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(0)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(1)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(2)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(3)));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(4), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(5), skipOffstage: false));
        new GlobalObjectKey<LeafState>(0).CurrentState!.SetKeepAlive(true);
        tester.Drag(Find.ByType<ListView>(), new Offset(0.0, -1000.0));
        // move to bottom
        tester.Pump();
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(0), skipOffstage: false));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(1), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(1)));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(0)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(2)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(3)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(4)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(5)));
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(
                addAutomaticKeepAlives: false,
                addRepaintBoundaries: false,
                addSemanticIndexes: false,
                cacheExtent: 0.0,
                children:
                [
                    new AutomaticKeepAlive(child: new SizedBox(
                        height: 400.0,
                        child: new Stack(
                            children: [new Leaf(key: new GlobalObjectKey<LeafState>(1), child: new Placeholder())]))),
                    new AutomaticKeepAlive(child: new SizedBox(
                        height: 400.0,
                        child: new Stack(
                            children:
                            [
                                new Leaf(key: new GlobalObjectKey<LeafState>(2), child: new Placeholder()),
                                new Leaf(key: new GlobalObjectKey<LeafState>(3), child: new Placeholder()),
                            ]))),
                    new AutomaticKeepAlive(child: new SizedBox(
                        height: 400.0,
                        child: new Stack(
                            children:
                            [
                                new Leaf(key: new GlobalObjectKey<LeafState>(4), child: new Placeholder()),
                                new Leaf(key: new GlobalObjectKey<LeafState>(5), child: new Placeholder()),
                                new Leaf(key: new GlobalObjectKey<LeafState>(0), child: new Placeholder()),
                            ]))),
                ])));
        tester.Pump();
        // Sometimes AutomaticKeepAlive needs an extra pump to clean things up.
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(1), skipOffstage: false));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(2)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(3)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(4)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(5)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(0)));
        tester.Drag(Find.ByType<ListView>(), new Offset(0.0, 1000.0));
        // move to top
        tester.Pump();
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(1)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(2)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(3)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(4), skipOffstage: false));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(5), skipOffstage: false));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(0), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(4)));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(5)));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(0)));
        new GlobalObjectKey<LeafState>(0).CurrentState!.SetKeepAlive(false);
        tester.Pump();
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(1)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(2)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(3)));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(4), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(5), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(0), skipOffstage: false));
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(
                addAutomaticKeepAlives: false,
                addRepaintBoundaries: false,
                addSemanticIndexes: false,
                cacheExtent: 0.0,
                children:
                [
                    new AutomaticKeepAlive(child: new SizedBox(
                        height: 400.0,
                        child: new Stack(
                            children:
                            [
                                new Leaf(key: new GlobalObjectKey<LeafState>(1), child: new Placeholder()),
                                new Leaf(key: new GlobalObjectKey<LeafState>(2), child: new Placeholder()),
                            ]))),
                    new AutomaticKeepAlive(child: new SizedBox(height: 400.0, child: new Stack())),
                    new AutomaticKeepAlive(child: new SizedBox(
                        height: 400.0,
                        child: new Stack(
                            children:
                            [
                                new Leaf(key: new GlobalObjectKey<LeafState>(3), child: new Placeholder()),
                                new Leaf(key: new GlobalObjectKey<LeafState>(4), child: new Placeholder()),
                                new Leaf(key: new GlobalObjectKey<LeafState>(5), child: new Placeholder()),
                                new Leaf(key: new GlobalObjectKey<LeafState>(0), child: new Placeholder()),
                            ]))),
                ])));
        tester.Pump();
        // Sometimes AutomaticKeepAlive needs an extra pump to clean things up.
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(1)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(2)));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(3), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(4), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(5), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(0), skipOffstage: false));
    }

    [Fact(DisplayName = "AutomaticKeepAlive with keepAlive set to true before initState")]
    public void AutomaticKeepAliveWithKeepAliveSetToTrueBeforeInitState()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: ListView.Builder(
                dragStartBehavior: DragStartBehavior.Down,
                addSemanticIndexes: false,
                itemCount: 50,
                itemBuilder: (context, index) =>
                {
                    if (index == 0)
                    {
                        return new AlwaysKeepAlive(key: new GlobalObjectKey<AlwaysKeepAliveState>(0));
                    }
                    return new SizedBox(height: 44.0, child: new Text($"FooBar {index}"));
                })));

        Finds.OneWidget(Find.Text("keep me alive"));
        Finds.OneWidget(Find.Text("FooBar 1"));
        Finds.OneWidget(Find.Text("FooBar 2"));

        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<AlwaysKeepAliveState>(0)));
        tester.Drag(Find.ByType<ListView>(), new Offset(0.0, -1000.0));
        // move to bottom
        tester.Pump();
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<AlwaysKeepAliveState>(0), skipOffstage: false));

        Finds.OneWidget(Find.Text("keep me alive", skipOffstage: false));
        Finds.Nothing(Find.Text("FooBar 1"));
        Finds.Nothing(Find.Text("FooBar 2"));
    }

    [Fact(DisplayName = "AutomaticKeepAlive with keepAlive set to true before initState and widget goes out of scope")]
    public void AutomaticKeepAliveWithKeepAliveSetToTrueBeforeInitStateAndWidgetGoesOutOfScope()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: ListView.Builder(
                addSemanticIndexes: false,
                itemCount: 250,
                itemBuilder: (context, index) =>
                {
                    if (index % 2 == 0)
                    {
                        return new AlwaysKeepAlive(key: new GlobalObjectKey<AlwaysKeepAliveState>(index));
                    }
                    return new SizedBox(height: 44.0, child: new Text($"FooBar {index}"));
                })));

        Finds.NWidgets(Find.Text("keep me alive"), 7);
        Finds.OneWidget(Find.Text("FooBar 1"));
        Finds.OneWidget(Find.Text("FooBar 3"));

        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<AlwaysKeepAliveState>(0)));

        ScrollableState state = tester.State<ScrollableState>(Find.ByType<Scrollable>());
        ScrollPosition position = state.Position;
        position.JumpTo(3025.0);

        tester.Pump();
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<AlwaysKeepAliveState>(0), skipOffstage: false));

        Finds.NWidgets(Find.Text("keep me alive", skipOffstage: false), 23);
        Finds.Nothing(Find.Text("FooBar 1"));
        Finds.Nothing(Find.Text("FooBar 3"));
        Finds.OneWidget(Find.Text("FooBar 73"));
    }

    [Fact(DisplayName = "Keep alive Listenable has its listener removed once called")]
    public void KeepAliveListenableHasItsListenerRemovedOnceCalled()
    {
        using var tester = new FrameworkDartTester();
        var handle = new LeakCheckerHandle();
        tester.AddTearDown(handle.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: ListView.Builder(
                itemCount: 1,
                itemBuilder: (context, index) =>
                    new KeepAliveListenableLeakChecker(key: new GlobalObjectKey<KeepAliveListenableLeakCheckerState>(
                    0)))));
        KeepAliveListenableLeakCheckerState state =
            new GlobalObjectKey<KeepAliveListenableLeakCheckerState>(0).CurrentState!;

        Assert.False(handle.HasListeners);
        state.Dispatch(handle);
        Assert.True(handle.HasListeners);
        handle.NotifyListeners();
        Assert.False(handle.HasListeners);
    }

    private sealed class Leaf : StatefulWidget
    {
        public Widget Child { get; }

        public Leaf(Key key, Widget child) : base(key: key)
        {
            Child = child;
        }

        public override State CreateState() => new LeafState();
    }

    private sealed class LeafState : State<Leaf>
    {
        private bool _keepAlive = false;

        private KeepAliveHandle? _handle;

        public override void Deactivate()
        {
            _handle?.Dispose();
            _handle = null;
            base.Deactivate();
        }

        public void SetKeepAlive(bool value)
        {
            _keepAlive = value;
            if (_keepAlive)
            {
                if (_handle == null)
                {
                    _handle = new KeepAliveHandle();
                    new KeepAliveNotification(_handle!).Dispatch(Context);
                }
            }
            else
            {
                _handle?.Dispose();
                _handle = null;
            }
        }

        public override Widget Build(BuildContext context)
        {
            if (_keepAlive && _handle == null)
            {
                _handle = new KeepAliveHandle();
                new KeepAliveNotification(_handle!).Dispatch(context);
            }
            return Widget.Child;
        }
    }

    private static List<Widget> GenerateList(Widget child, bool impliedMode)
    {
        return Enumerable.Range(0, 100).Select((int index) =>
        {
            Widget result = new Leaf(key: new GlobalObjectKey<LeafState>(index), child: child);
            if (impliedMode)
            {
                return result;
            }
            return new AutomaticKeepAlive(child: result);
        }).ToList();
    }

    [Theory(DisplayName = "AutomaticKeepAlive with ListView with itemExtent")]
    [InlineData(true)]
    [InlineData(false)]
    public void AutomaticKeepAliveWithListViewWithItemExtent(bool impliedMode)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(
                addAutomaticKeepAlives: impliedMode,
                addRepaintBoundaries: impliedMode,
                addSemanticIndexes: false,
                itemExtent: 12.3,
                cacheExtent: 0.0,
                children: GenerateList(new Placeholder(), impliedMode: impliedMode))));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(3)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(30)));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(59), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(60), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(61), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(90), skipOffstage: false));
        tester.Drag(Find.ByType<ListView>(), new Offset(0.0, -300.0));
        // about 25 widgets' worth
        tester.Pump();
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(3), skipOffstage: false));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(30)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(59)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(60)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(61)));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(90), skipOffstage: false));
        new GlobalObjectKey<LeafState>(60).CurrentState!.SetKeepAlive(true);
        tester.Drag(Find.ByType<ListView>(), new Offset(0.0, 300.0));
        // back to top
        tester.Pump();
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(3)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(30)));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(59), skipOffstage: false));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(60), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(60)));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(61), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(90), skipOffstage: false));
        new GlobalObjectKey<LeafState>(60).CurrentState!.SetKeepAlive(false);
        tester.Pump();
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(3)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(30)));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(59), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(60), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(61), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(90), skipOffstage: false));
    }

    [Theory(DisplayName = "AutomaticKeepAlive with ListView without itemExtent")]
    [InlineData(true)]
    [InlineData(false)]
    public void AutomaticKeepAliveWithListViewWithoutItemExtent(bool impliedMode)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(
                addAutomaticKeepAlives: impliedMode,
                addRepaintBoundaries: impliedMode,
                addSemanticIndexes: false,
                cacheExtent: 0.0,
                children: GenerateList(
                    new SizedBox(height: 12.3, child: new Placeholder()),
                    impliedMode: impliedMode))));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(3)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(30)));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(59), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(60), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(61), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(90), skipOffstage: false));
        tester.Drag(Find.ByType<ListView>(), new Offset(0.0, -300.0));
        // about 25 widgets' worth
        tester.Pump();
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(3), skipOffstage: false));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(30)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(59)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(60)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(61)));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(90), skipOffstage: false));
        new GlobalObjectKey<LeafState>(60).CurrentState!.SetKeepAlive(true);
        tester.Drag(Find.ByType<ListView>(), new Offset(0.0, 300.0));
        // back to top
        tester.Pump();
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(3)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(30)));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(59), skipOffstage: false));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(60), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(60)));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(61), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(90), skipOffstage: false));
        new GlobalObjectKey<LeafState>(60).CurrentState!.SetKeepAlive(false);
        tester.Pump();
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(3)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(30)));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(59), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(60), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(61), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(90), skipOffstage: false));
    }

    [Theory(DisplayName = "AutomaticKeepAlive with GridView")]
    [InlineData(true)]
    [InlineData(false)]
    public void AutomaticKeepAliveWithGridView(bool impliedMode)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: GridView.Count(
                addAutomaticKeepAlives: impliedMode,
                addRepaintBoundaries: impliedMode,
                addSemanticIndexes: false,
                crossAxisCount: 2,
                childAspectRatio: 400.0 / 24.6,
                cacheExtent: 0.0,
                children: GenerateList(new Placeholder(), impliedMode: impliedMode))));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(3)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(30)));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(59), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(60), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(61), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(90), skipOffstage: false));
        tester.Drag(Find.ByType<GridView>(), new Offset(0.0, -300.0));
        // about 25 widgets' worth
        tester.Pump();
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(3), skipOffstage: false));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(30)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(59)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(60)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(61)));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(90), skipOffstage: false));
        new GlobalObjectKey<LeafState>(60).CurrentState!.SetKeepAlive(true);
        tester.Drag(Find.ByType<GridView>(), new Offset(0.0, 300.0));
        // back to top
        tester.Pump();
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(3)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(30)));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(59), skipOffstage: false));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(60), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(60)));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(61), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(90), skipOffstage: false));
        new GlobalObjectKey<LeafState>(60).CurrentState!.SetKeepAlive(false);
        tester.Pump();
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(3)));
        Finds.OneWidget(Find.ByKey(new GlobalObjectKey<LeafState>(30)));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(59), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(60), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(61), skipOffstage: false));
        Finds.Nothing(Find.ByKey(new GlobalObjectKey<LeafState>(90), skipOffstage: false));
    }

    private sealed class AlwaysKeepAlive : StatefulWidget
    {
        public AlwaysKeepAlive(Key key) : base(key: key)
        {
        }

        public override State CreateState() => new AlwaysKeepAliveState();
    }

    private sealed class AlwaysKeepAliveState : AutomaticKeepAliveClientMixin
    {
        protected override bool WantKeepAlive => true;

        public override Widget Build(BuildContext context)
        {
            return new SizedBox(height: 48.0, child: new Text("keep me alive"));
        }
    }

    private sealed class LeakCheckerHandle : ChangeNotifier
    {
        public new bool HasListeners => base.HasListeners;
    }

    private sealed class KeepAliveListenableLeakChecker : StatefulWidget
    {
        public KeepAliveListenableLeakChecker(Key? key = null) : base(key: key)
        {
        }

        public override State CreateState() => new KeepAliveListenableLeakCheckerState();
    }

    private sealed class KeepAliveListenableLeakCheckerState : State<KeepAliveListenableLeakChecker>
    {
        public void Dispatch(IListenable handle)
        {
            new KeepAliveNotification(handle).Dispatch(Context);
        }

        public override Widget Build(BuildContext context)
        {
            return new Placeholder();
        }
    }
}
