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

// Dart parity source: flutter/packages/flutter/test/widgets/listview_end_append_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ListviewEndAppendUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "ListView.builder() fixed itemExtent, scroll to end, append, scroll")]
    public void ListViewBuilderFixedItemExtentScrollToEndAppendScroll()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/9506
        Widget BuildFrame(int itemCount)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: ListView.Builder(
                    dragStartBehavior: DragStartBehavior.Down,
                    itemExtent: 200.0,
                    itemCount: itemCount,
                    itemBuilder: (context, index) => new Text($"item {index}")));
        }

        tester.PumpWidget(BuildFrame(3));
        Finds.OneWidget(Find.Text("item 0"));
        Finds.OneWidget(Find.Text("item 1"));
        Finds.OneWidget(Find.Text("item 2"));

        tester.PumpWidget(BuildFrame(4));
        Finds.Nothing(Find.Text("item 3"));
        TestGesture gesture = tester.StartGesture(new Offset(0.0, 300.0), kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -200.0));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("item 3"));
    }

    [Fact(DisplayName = "ListView.builder() fixed itemExtent, scroll to end, append, scroll")]
    public void ListViewBuilderFixedItemExtentScrollToEndAppendScroll2()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/9506
        Widget BuildFrame(int itemCount)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: ListView.Builder(
                    dragStartBehavior: DragStartBehavior.Down,
                    itemCount: itemCount,
                    itemBuilder: (context, index) => new SizedBox(height: 200.0, child: new Text($"item {index}"))));
        }

        tester.PumpWidget(BuildFrame(3));
        Finds.OneWidget(Find.Text("item 0"));
        Finds.OneWidget(Find.Text("item 1"));
        Finds.OneWidget(Find.Text("item 2"));

        tester.PumpWidget(BuildFrame(4));
        TestGesture gesture = tester.StartGesture(new Offset(0.0, 300.0), kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -200.0));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("item 3"));
    }
}
