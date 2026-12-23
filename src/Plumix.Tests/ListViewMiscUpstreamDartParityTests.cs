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

// Dart parity source: flutter/packages/flutter/test/widgets/list_view_misc_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ListViewMiscUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly Key BlockKey = new ValueKey<string>("test");

    [Fact(DisplayName = "Cannot scroll a non-overflowing block")]
    public void CannotScrollANonOverflowingBlock()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(key: BlockKey, children: [new SizedBox(height: 200.0, child: new Text("Hello"))])));

        Offset middleOfContainer = tester.GetCenter(Find.Text("Hello"));
        Offset target = tester.GetCenter(Find.ByKey(BlockKey));
        TestGesture gesture = tester.StartGesture(target, kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -10.0));

        tester.Pump(TimeSpan.FromMilliseconds(1));

        Assert.True(tester.GetCenter(Find.Text("Hello")) == middleOfContainer);

        gesture.Up();
    }

    [Fact(DisplayName = "Can scroll an overflowing block")]
    public void CanScrollAnOverflowingBlock()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(key: BlockKey, children: [new SizedBox(height: 2000.0, child: new Text("Hello"))])));

        Offset middleOfContainer = tester.GetCenter(Find.Text("Hello"));
        Assert.Equal(400.0, middleOfContainer.Dx);
        Assert.Equal(1000.0, middleOfContainer.Dy);

        Offset target = tester.GetCenter(Find.ByKey(BlockKey));
        TestGesture gesture = tester.StartGesture(target, kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -10.0));

        tester.Pump();
        // redo layout
        Assert.NotEqual(middleOfContainer, tester.GetCenter(Find.Text("Hello")));

        gesture.Up();
    }

    [Fact(DisplayName = "ListView reverse")]
    public void ListViewReverse()
    {
        using FrameworkDartTester tester = CreateTester();
        int first = 0;
        int second = 0;

        Widget BuildBlock(bool reverse = false)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new ListView(
                    key: new UniqueKey(),
                    reverse: reverse,
                    children:
                    [
                        new GestureDetector(
                            onTap: () => first += 1,
                            child: new Container(height: 350.0, color: new Color(0xFF00FF00))),
                        new GestureDetector(
                            onTap: () => second += 1,
                            child: new Container(height: 350.0, color: new Color(0xFF0000FF))),
                    ]));
        }

        tester.PumpWidget(BuildBlock(reverse: true));

        var target = new Offset(200.0, 200.0);
        tester.TapAt(target);
        Assert.Equal(0, first);
        Assert.Equal(1, second);

        tester.PumpWidget(BuildBlock());

        tester.TapAt(target);
        Assert.Equal(1, first);
        Assert.Equal(1, second);
    }

    [Fact(DisplayName = "ListView controller")]
    public void ListViewController()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();

        Widget BuildBlock()
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new ListView(controller: controller, children: [new Text("A"), new Text("B"), new Text("C")]));
        }

        tester.PumpWidget(BuildBlock());
        Assert.Equal(0.0, controller.Offset);
    }

    [Fact(DisplayName = "Resizing a ListView child restores scroll offset")]
    public void ResizingAListViewChildRestoresScrollOffset()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/9221
        var controller = new AnimationController(vsync: new TestVSync(), duration: TimeSpan.FromMilliseconds(200));

        // The overall height of the frame is (as ever) 600
        Widget BuildFrame()
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Column(
                    children:
                    [
                        new Flexible(child: new ListView(
                            children:
                            [
                                new SizedBox(height: 150.0, child: new Center(child: new Text("top"))),
                                new SizedBox(height: 200.0, child: new Center(child: new Text("middle"))),
                                new SizedBox(height: 150.0, child: new Center(child: new Text("bottom"))),
                            ])),
                        new SizeTransition(
                            sizeFactor: controller.View,
                            child: new SizedBox(height: 300.0, child: new Text("keyboard"))),
                    ]));
        }

        tester.PumpWidget(BuildFrame());
        Finds.OneWidget(Find.Text("top"));

        ScrollPosition position = Scrollable.Of(tester.Element(Find.Text("middle"))).Position;
        Assert.Equal(600.0, position.ViewportDimension);
        Assert.Equal(0.0, position.Pixels);

        // Animate the 'keyboard' height from 0 to 300
        controller.Forward();
        tester.PumpAndSettle();
        Assert.Equal(300.0, position.ViewportDimension);

        // Scroll the ListView upwards
        position.JumpTo(200.0);
        tester.PumpAndSettle();
        Assert.Equal(200.0, position.Pixels);
        Finds.Nothing(Find.Text("top"));

        // Animate the 'keyboard' height back to 0. This causes the scroll
        // offset to return to 0.0
        controller.Reverse();
        tester.PumpAndSettle();
        Assert.Equal(600.0, position.ViewportDimension);
        Assert.Equal(0.0, position.Pixels);
        Finds.OneWidget(Find.Text("top"));
    }
}
