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

// Dart parity source: flutter/packages/flutter/test/widgets/scroll_position_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ScrollPositionUpstreamDartParityTests : UpstreamDartTestBase
{
    private static ScrollController Controller = new ScrollController(initialScrollOffset: 110.0);

    [Fact(DisplayName = "ScrollPosition jumpTo() doesn't call notifyListeners twice")]
    public void ScrollPositionJumpToDoesntCallNotifyListenersTwice()
    {
        using FrameworkDartTester tester = CreateTester();
        int count = 0;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new SizedBox(child: ListView.Builder(itemBuilder: (context, index) => new Text(
                $"{index}",
                textDirection: TextDirection.Ltr)))));

        ScrollPosition position = tester.State<ScrollableState>(Find.ByType<Scrollable>()).Position;
        position.AddListener(() => count++);
        position.JumpTo(100.0);

        Assert.Equal(1, count);
    }

    [Fact(DisplayName = "whether we remember our scroll position")]
    public void WhetherWeRememberOurScrollPosition()
    {
        using FrameworkDartTester tester = CreateTester();
        PerformTest(tester, true);
        PerformTest(tester, false);
    }

    [Fact(DisplayName = "scroll alignment is honored by ensureVisible")]
    public void ScrollAlignmentIsHonoredByEnsureVisible()
    {
        using FrameworkDartTester tester = CreateTester();
        List<int> items = Enumerable.Range(0, 11).Select<int, int>(index => index).ToList().ToList();
        List<FocusNode> nodes = Enumerable.Range(0, 11).Select<int, FocusNode>(index => new FocusNode(
            debugLabel: $"Item {index + 1}")).ToList().ToList();
        AddTearDown(() =>
        {
            foreach (var node in nodes)
            {
                node.Dispose();
            }
        });
        var controller = new ScrollController();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new SizedBox(child: new ListView(
                controller: controller,
                children:
                [
                    .. items.Select(item => new Focus(
                        key: new ValueKey<int>(item),
                        focusNode: nodes[item],
                        child: new Container(height: 110.0))),
                ]))));

        controller.Position.EnsureVisible(
            tester.RenderObject<RenderObject>(Find.ByKey(new ValueKey<int>(0))),
            alignmentPolicy: ScrollPositionAlignmentPolicy.KeepVisibleAtStart);
        Assert.Equal(0.0, controller.Position.Pixels);

        controller.Position.EnsureVisible(
            tester.RenderObject<RenderObject>(Find.ByKey(new ValueKey<int>(1))),
            alignmentPolicy: ScrollPositionAlignmentPolicy.KeepVisibleAtStart);
        Assert.Equal(0.0, controller.Position.Pixels);

        controller.Position.EnsureVisible(
            tester.RenderObject<RenderObject>(Find.ByKey(new ValueKey<int>(1))),
            alignmentPolicy: ScrollPositionAlignmentPolicy.KeepVisibleAtEnd);
        Assert.Equal(0.0, controller.Position.Pixels);

        controller.Position.EnsureVisible(
            tester.RenderObject<RenderObject>(Find.ByKey(new ValueKey<int>(4))),
            alignmentPolicy: ScrollPositionAlignmentPolicy.KeepVisibleAtStart);
        Assert.Equal(0.0, controller.Position.Pixels);

        controller.Position.EnsureVisible(
            tester.RenderObject<RenderObject>(Find.ByKey(new ValueKey<int>(5))),
            alignmentPolicy: ScrollPositionAlignmentPolicy.KeepVisibleAtStart);
        Assert.Equal(0.0, controller.Position.Pixels);

        controller.Position.EnsureVisible(
            tester.RenderObject<RenderObject>(Find.ByKey(new ValueKey<int>(5))),
            alignmentPolicy: ScrollPositionAlignmentPolicy.KeepVisibleAtEnd);
        Assert.Equal(60.0, controller.Position.Pixels);

        controller.Position.EnsureVisible(
            tester.RenderObject<RenderObject>(Find.ByKey(new ValueKey<int>(0))),
            alignmentPolicy: ScrollPositionAlignmentPolicy.KeepVisibleAtStart);
        Assert.Equal(0.0, controller.Position.Pixels);
    }

    [Fact(DisplayName = "jumpTo recommends deferred loading")]
    public void JumpToRecommendsDeferredLoading()
    {
        using FrameworkDartTester tester = CreateTester();
        int loadedWithDeferral = 0;
        int buildCount = 0;
        const double height = 500.0;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new SizedBox(child: ListView.Builder(itemBuilder: (context, index) =>
            {
                buildCount += 1;
                if (Scrollable.RecommendDeferredLoadingForContext(context))
                {
                    loadedWithDeferral += 1;
                }
                return new SizedBox(height: height);
            }))));

        // The two visible on screen should have loaded without deferral.
        Assert.Equal(2, buildCount);
        Assert.Equal(0, loadedWithDeferral);

        ScrollPosition position = tester.State<ScrollableState>(Find.ByType<Scrollable>()).Position;
        position.JumpTo(height * 100.0);
        tester.Pump();

        // All but the first two that were loaded normally should have gotten a
        // recommendation to defer.
        Assert.Equal(102, buildCount);
        Assert.Equal(100, loadedWithDeferral);

        position.JumpTo(height * 102.0);
        tester.Pump();

        // The smaller jump should not have recommended deferral.
        Assert.Equal(104, buildCount);
        Assert.Equal(100, loadedWithDeferral);
    }

    private sealed class ThePositiveNumbers : StatelessWidget
    {
        public int From { get; }

        public ThePositiveNumbers(int from, Key? key = null) : base(key: key)
        {
            From = from;
        }

        public override Widget Build(BuildContext context)
        {
            return ListView.Builder(
                key: new PageStorageKey<string>("ThePositiveNumbers"),
                itemExtent: 100.0,
                controller: Controller,
                itemBuilder: (context, index) => new Text($"{index + From}", key: new ValueKey<int>(index)));
        }
    }

    private static void PerformTest(FrameworkDartTester tester, bool maintainState)
    {
        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: MediaQueryData.FromView(tester.View),
                child: new Navigator(
                    key: navigatorKey,
                    onGenerateRoute: settings =>
                    {
                        if (settings.Name == "/")
                        {
                            return new PageRouteBuilder(
                                settings: settings,
                                maintainState: maintainState,
                                pageBuilder: (_, _, _) => new ThePositiveNumbers(from: 0));
                        }
                        else if (settings.Name == "/second")
                        {
                            return new PageRouteBuilder(
                                settings: settings,
                                maintainState: maintainState,
                                pageBuilder: (_, _, _) => new ThePositiveNumbers(from: 10000));
                        }
                        return null;
                    }))));

        // we're 600 pixels high, each item is 100 pixels high, scroll position is
        // 110.0, so we should have 7 items, 1..7.
        Finds.Nothing(Find.Text("0"));
        Finds.OneWidget(Find.Text("1"));
        Finds.OneWidget(Find.Text("2"));
        Finds.OneWidget(Find.Text("3"));
        Finds.OneWidget(Find.Text("4"));
        Finds.OneWidget(Find.Text("5"));
        Finds.OneWidget(Find.Text("6"));
        Finds.OneWidget(Find.Text("7"));
        Finds.Nothing(Find.Text("8"));
        Finds.Nothing(Find.Text("10"));
        Finds.Nothing(Find.Text("100"));

        tester.State<ScrollableState>(Find.ByType<Scrollable>()).Position.JumpTo(1000.0);
        tester.Pump(TimeSpan.FromSeconds(1));

        // we're 600 pixels high, each item is 100 pixels high, scroll position is
        // 1000, so we should have exactly 6 items, 10..15.
        Finds.Nothing(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));
        Finds.Nothing(Find.Text("8"));
        Finds.Nothing(Find.Text("9"));
        Finds.OneWidget(Find.Text("10"));
        Finds.OneWidget(Find.Text("11"));
        Finds.OneWidget(Find.Text("12"));
        Finds.OneWidget(Find.Text("13"));
        Finds.OneWidget(Find.Text("14"));
        Finds.OneWidget(Find.Text("15"));
        Finds.Nothing(Find.Text("16"));
        Finds.Nothing(Find.Text("100"));

        navigatorKey.CurrentState!.PushNamed("/second");
        tester.Pump();
        // navigating always takes two frames, one to start...
        tester.Pump(TimeSpan.FromSeconds(1));
        // ...and one to end the transition
        // the second list is now visible, starting at 10001
        Finds.Nothing(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));
        Finds.Nothing(Find.Text("10"));
        Finds.Nothing(Find.Text("11"));
        Finds.Nothing(Find.Text("10000"));
        Finds.OneWidget(Find.Text("10001"));
        Finds.OneWidget(Find.Text("10002"));
        Finds.OneWidget(Find.Text("10003"));
        Finds.OneWidget(Find.Text("10004"));
        Finds.OneWidget(Find.Text("10005"));
        Finds.OneWidget(Find.Text("10006"));
        Finds.OneWidget(Find.Text("10007"));
        Finds.Nothing(Find.Text("10008"));
        Finds.Nothing(Find.Text("10010"));
        Finds.Nothing(Find.Text("10100"));

        navigatorKey.CurrentState!.Pop();
        tester.Pump();
        // again, navigating always takes two frames
        // Ensure we don't clamp the scroll offset even during the navigation.
        // https://github.com/flutter/flutter/issues/4883
        ScrollableState state = tester.State<ScrollableState>(Find.ByType<Scrollable>().First);
        Assert.Equal(1000.0, state.Position.Pixels);

        tester.Pump(TimeSpan.FromSeconds(1));

        // we're 600 pixels high, each item is 100 pixels high, scroll position is
        // 1000, so we should have exactly 6 items, 10..15.
        Finds.Nothing(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));
        Finds.Nothing(Find.Text("8"));
        Finds.Nothing(Find.Text("9"));
        Finds.OneWidget(Find.Text("10"));
        Finds.OneWidget(Find.Text("11"));
        Finds.OneWidget(Find.Text("12"));
        Finds.OneWidget(Find.Text("13"));
        Finds.OneWidget(Find.Text("14"));
        Finds.OneWidget(Find.Text("15"));
        Finds.Nothing(Find.Text("16"));
        Finds.Nothing(Find.Text("100"));
    }
}
