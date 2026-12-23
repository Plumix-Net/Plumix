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

// Dart parity source: material_ui/test/tabbed_scrollview_warp_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class TabbedScrollviewWarpUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Tabbed CustomScrollViews, warp from tab 1 to 3")]
    public void TabbedCustomScrollViewsWarpFromTab1To3()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new MyHomePage()));

        // should not crash.
        tester.Tap(Find.Text("Tab 2"));
        tester.PumpAndSettle();
    }

    private sealed class MySliverPersistentHeaderDelegate : SliverPersistentHeaderDelegate
    {
        public override double MinExtent => 50.0;

        public override double MaxExtent => 150.0;

        public override Widget Build(BuildContext context, double shrinkOffset, bool overlapsContent) =>
            new Placeholder(color: MaterialColors.Teal);

        public override bool ShouldRebuild(SliverPersistentHeaderDelegate oldDelegate) => false;
    }

    private sealed class MyHomePage : StatefulWidget
    {
        public MyHomePage(Key? key = null) : base(key: key)
        {
        }

        public override State<MyHomePage> CreateState() => new MyHomePageState();
    }

    private sealed class MyHomePageState : State<MyHomePage>
    {
        public static int TabCount { get; set; } = 3;

        public TabController TabController { get; set; } = null!;

        public override void InitState()
        {
            base.InitState();
            TabController = new TabController(length: TabCount, vsync: this);
        }

        public override void Dispose()
        {
            TabController.Dispose();
            base.Dispose();
        }

        public override Widget Build(BuildContext context)
        {
            return new Scaffold(
                appBar: new AppBar(bottom: new TabBar(
                    controller: TabController,
                    tabs: Enumerable.Range(0, TabCount)
                        .Select<int, Widget>(index => new Tab(text: $"Tab {index}"))
                        .ToList().ToList())),
                body: new TabBarView(
                    controller: TabController,
                    children: Enumerable.Range(0, TabCount)
                        .Select<int, Widget>(index =>
                        {
                            return new CustomScrollView(
                                key: new ValueKey<string>($"Page {index}"),
                                slivers: [
                                    new SliverPersistentHeader(@delegate: new MySliverPersistentHeaderDelegate())
                                ]);
                        })
                        .ToList().ToList()));
        }
    }
}
