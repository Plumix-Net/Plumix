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

// Dart parity source: flutter/packages/flutter/test/widgets/list_view_relayout_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ListViewRelayoutUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Nested ListView with shrinkWrap")]
    public void NestedListViewWithShrinkWrap()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(
                shrinkWrap: true,
                children:
                [
                    new ListView(shrinkWrap: true, children: [new Text("1"), new Text("2"), new Text("3")]),
                    new ListView(shrinkWrap: true, children: [new Text("4"), new Text("5"), new Text("6")]),
                ])));
    }

    [Fact(DisplayName = "Overflowing ListView should relayout for missing children")]
    public void OverflowingListViewShouldRelayoutForMissingChildren()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(
                children:
                [
                    new SizedBox(height: 300.0, child: new Text("300")),
                    new SizedBox(height: 400.0, child: new Text("400")),
                ])));

        Finds.OneWidget(Find.Text("300"));
        Finds.OneWidget(Find.Text("400"));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(children: [new SizedBox(height: 300.0, child: new Text("300"))])));

        Finds.OneWidget(Find.Text("300"));
        Finds.Nothing(Find.Text("400"));

        tester.PumpWidget(new Directionality(textDirection: TextDirection.Ltr, child: new ListView()));

        Finds.Nothing(Find.Text("300"));
        Finds.Nothing(Find.Text("400"));
    }

    [Fact(DisplayName = "Overflowing ListView should not relayout for additional children")]
    public void OverflowingListViewShouldNotRelayoutForAdditionalChildren()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(
                children:
                [
                    new SizedBox(height: 300.0, child: new Text("300")),
                    new SizedBox(height: 400.0, child: new Text("400")),
                ])));

        Finds.OneWidget(Find.Text("300"));
        Finds.OneWidget(Find.Text("400"));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(
                children:
                [
                    new SizedBox(height: 300.0, child: new Text("300")),
                    new SizedBox(height: 400.0, child: new Text("400")),
                    new SizedBox(height: 100.0, child: new Text("100")),
                ])));

        Finds.OneWidget(Find.Text("300"));
        Finds.OneWidget(Find.Text("400"));
        Finds.Nothing(Find.Text("100"));
    }

    [Fact(DisplayName = "Overflowing ListView should become scrollable")]
    public void OverflowingListViewShouldBecomeScrollable()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/5920
        // When a ListView's viewport hasn't overflowed, scrolling is disabled.
        // When children are added that cause it to overflow, scrolling should
        // be enabled.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(children: [new SizedBox(height: 100.0, child: new Text("100"))])));

        ScrollableState scrollable = tester.State<ScrollableState>(Find.ByType<Scrollable>());
        Assert.Equal(0.0, scrollable.Position.MaxScrollExtent);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(
                children:
                [
                    new SizedBox(height: 100.0, child: new Text("100")),
                    new SizedBox(height: 200.0, child: new Text("200")),
                    new SizedBox(height: 400.0, child: new Text("400")),
                ])));

        Assert.Equal(100.0, scrollable.Position.MaxScrollExtent);
    }
}
