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

// Dart parity source: flutter/packages/flutter/test/widgets/baseline_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class BaselineUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly Color DebugChipColor = new Color(0xFFCCCCCC);

    [Fact(DisplayName = "Baseline - control test")]
    public void BaselineControlTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Center(child: new DefaultTextStyle(
            style: new TextStyle(FontSize: 100.0),
            child: new Text("X", textDirection: TextDirection.Ltr))));
        Assert.Equal(new Size(100.0, 100.0), tester.RenderObject<RenderBox>(Find.Text("X")).Size);
    }

    [Fact(DisplayName = "Baseline - position test")]
    public void BaselinePositionTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Center(child: new Baseline(
            baseline: 175.0,
            baselineType: TextBaseline.Alphabetic,
            child: new DefaultTextStyle(
                style: new TextStyle(FontFamily: "FlutterTest", FontSize: 100.0),
                child: new Text("X", textDirection: TextDirection.Ltr)))));
        Assert.Equal(new Size(100.0, 100.0), tester.RenderObject<RenderBox>(Find.Text("X")).Size);
        Assert.Equal(new Size(100.0, 200.0), tester.RenderObject<RenderBox>(Find.ByType<Baseline>()).Size);
    }

    [Fact(DisplayName = "Chip caches baseline")]
    public void ChipCachesBaseline()
    {
        using FrameworkDartTester tester = CreateTester();
        bool checkIntrinsicSizes = RenderingDebug.CheckIntrinsicSizes;
        RenderingDebug.CheckIntrinsicSizes = false;
        int calls = 0;
        tester.PumpWidget(new TestWidgetsApp(home: new Baseline(
            baseline: 100.0,
            baselineType: TextBaseline.Alphabetic,
            child: new TestChip(label: new BaselineDetector(() =>
            {
                Assert.True(!RenderingDebug.CheckIntrinsicSizes);
                calls += 1;
            })))));
        Assert.Equal(1, calls);
        tester.Pump();
        Assert.Equal(1, calls);
        tester.RenderObject<RenderBaselineDetector>(Find.ByType<BaselineDetector>()).Dirty();
        tester.Pump();
        Assert.Equal(2, calls);
        RenderingDebug.CheckIntrinsicSizes = checkIntrinsicSizes;
    }

    [Fact(DisplayName = "ListTile caches baseline")]
    public void ListTileCachesBaseline()
    {
        using FrameworkDartTester tester = CreateTester();
        bool checkIntrinsicSizes = RenderingDebug.CheckIntrinsicSizes;
        RenderingDebug.CheckIntrinsicSizes = false;
        int calls = 0;
        tester.PumpWidget(new TestWidgetsApp(home: new Baseline(
            baseline: 100.0,
            baselineType: TextBaseline.Alphabetic,
            child: new TestListTile(title: new BaselineDetector(() =>
            {
                Assert.True(!RenderingDebug.CheckIntrinsicSizes);
                calls += 1;
            })))));
        Assert.Equal(1, calls);
        tester.Pump();
        Assert.Equal(1, calls);
        tester.RenderObject<RenderBaselineDetector>(Find.ByType<BaselineDetector>()).Dirty();
        tester.Pump();
        Assert.Equal(2, calls);
        RenderingDebug.CheckIntrinsicSizes = checkIntrinsicSizes;
    }

    [Fact(DisplayName = "LayoutBuilder returns child's baseline")]
    public void LayoutBuilderReturnsChildsBaseline()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new TestWidgetsApp(home: new Baseline(
            baseline: 180.0,
            baselineType: TextBaseline.Alphabetic,
            child: new LayoutBuilder(builder: (context, constraints) => new BaselineDetector(() => { })))));

        Assert.Equal(160.0, tester.GetRect(Find.ByType<BaselineDetector>()).Top);
    }

    private sealed class TestChip : StatelessWidget
    {
        public Widget Label { get; }

        public TestChip(Widget label, Key? key = null) : base(key: key)
        {
            Label = label;
        }

        public override Widget Build(BuildContext context)
        {
            return new DecoratedBox(
                decoration: new BoxDecoration(
                    Color: DebugChipColor,
                    BorderRadius: BorderRadius.All(Radius.Circular(16.0))),
                child: new ConstrainedBox(
                    constraints: new BoxConstraints(MinHeight: 32.0),
                    child: new Padding(insets: EdgeInsets.Symmetric(horizontal: 12.0, vertical: 4.0), child: Label)));
        }
    }

    private sealed class BaselineDetector : LeafRenderObjectWidget
    {
        public Action Callback { get; }

        public BaselineDetector(Action callback, Key? key = null) : base(key: key)
        {
            Callback = callback;
        }

        public override RenderBaselineDetector CreateRenderObject(BuildContext context) => new RenderBaselineDetector(
            Callback);

        public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
        {
            ((RenderBaselineDetector)renderObject).Callback = Callback;
        }
    }

    private sealed class RenderBaselineDetector : RenderBox
    {
        public Action Callback { get; set; }

        public RenderBaselineDetector(Action callback)
        {
            Callback = callback;
        }

        protected override bool SizedByParent => true;

        protected override double ComputeMinIntrinsicWidth(double height) => 0.0;

        protected override double ComputeMaxIntrinsicWidth(double height) => 0.0;

        protected override double ComputeMinIntrinsicHeight(double width) => 0.0;

        protected override double ComputeMaxIntrinsicHeight(double width) => 0.0;

        protected override double? ComputeDistanceToActualBaseline(TextBaseline baseline)
        {
            Callback();
            return 20.0;
        }

        public void Dirty()
        {
            MarkNeedsLayout();
        }

        protected override Size ComputeDryLayout(BoxConstraints constraints)
        {
            return constraints.Smallest;
        }

        public override void Paint(PaintingContext context, Offset offset)
        {
        }
    }
}
