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

// Dart parity source: flutter/packages/flutter/test/widgets/scroll_controller_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ScrollControllerUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "DrivenScrollActivity ending after dispose")]
    public void DrivenScrollActivityEndingAfterDispose()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(controller: controller, children: [new Container(height: 200000.0)])));

        controller.AnimateTo(1000.0, duration: TimeSpan.FromSeconds(1), curve: Curves.Linear);

        tester.Pump();
        // Start the animation.
        // We will now change the tree on the same frame as the animation ends.
        tester.PumpWidget(new Container(), duration: TimeSpan.FromSeconds(2));
    }

    [DebugOnlyFact(DisplayName = "Read operations on ScrollControllers with no positions fail")]
    public void ReadOperationsOnScrollControllersWithNoPositionsFail()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        Assert.ThrowsAny<AssertionError>(() => controller.Offset);
        Assert.ThrowsAny<AssertionError>(() => controller.Position);
    }

    [DebugOnlyFact(DisplayName = "Read operations on ScrollControllers with more than one position fail")]
    public void ReadOperationsOnScrollControllersWithMoreThanOnePositionFail()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(
                children:
                [
                    new Container(
                        constraints: new BoxConstraints(MaxHeight: 500.0),
                        child: new ListView(
                            controller: controller,
                            children: KStates.Select<string, Widget>(state => new SizedBox(
                                height: 200.0,
                                child: new Text(state))).ToList())),
                    new Container(
                        constraints: new BoxConstraints(MaxHeight: 500.0),
                        child: new ListView(
                            controller: controller,
                            children: KStates.Select<string, Widget>(state => new SizedBox(
                                height: 200.0,
                                child: new Text(state))).ToList())),
                ])));

        Assert.ThrowsAny<AssertionError>(() => controller.Offset);
        Assert.ThrowsAny<AssertionError>(() => controller.Position);
    }

    [DebugOnlyFact(DisplayName = "Write operations on ScrollControllers with no positions fail")]
    public void WriteOperationsOnScrollControllersWithNoPositionsFail()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        Assert.ThrowsAny<AssertionError>(() => Await(controller.AnimateTo(
            1.0,
            duration: TimeSpan.FromSeconds(1),
            curve: Curves.Linear)));
        Assert.ThrowsAny<AssertionError>(() => controller.JumpTo(1.0));
    }

    [Fact(DisplayName = "Write operations on ScrollControllers with more than one position do not throw")]
    public void WriteOperationsOnScrollControllersWithMoreThanOnePositionDoNotThrow()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(
                children:
                [
                    new Container(
                        constraints: new BoxConstraints(MaxHeight: 500.0),
                        child: new ListView(
                            controller: controller,
                            children: KStates.Select<string, Widget>(state => new SizedBox(
                                height: 200.0,
                                child: new Text(state))).ToList())),
                    new Container(
                        constraints: new BoxConstraints(MaxHeight: 500.0),
                        child: new ListView(
                            controller: controller,
                            children: KStates.Select<string, Widget>(state => new SizedBox(
                                height: 200.0,
                                child: new Text(state))).ToList())),
                ])));

        controller.JumpTo(1.0);
        controller.AnimateTo(1.0, duration: TimeSpan.FromSeconds(1), curve: Curves.Linear);
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Scroll controllers notify when the position changes")]
    public void ScrollControllersNotifyWhenThePositionChanges()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();

        List<double> log = [];

        controller.AddListener(() => log.Add(controller.Offset));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(
                controller: controller,
                children: KStates.Select<string, Widget>(state => new SizedBox(height: 200.0, child: new Text(state)))
                    .ToList())));

        Assert.Empty(log);

        tester.Drag(Find.ByType<ListView>(), new Offset(0.0, -250.0));

        Assert.Equal((double[])[20.0, 250.0], log);
        log.Clear();

        controller.Dispose();

        tester.Drag(Find.ByType<ListView>(), new Offset(0.0, -130.0));
        Assert.Empty(log);
    }

    [Fact(DisplayName = "isScrollingNotifier works with pointer scroll")]
    public void IsScrollingNotifierWorksWithPointerScroll()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(ScrollController controller)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new ListView(
                    controller: controller,
                    children: Enumerable.Range(0, 50).Select<int, Widget>(index => new SizedBox(
                        height: 100.0,
                        child: new Text($"Item {index}"))).ToList().ToList()));
        }

        bool isScrolling = false;
        var controller = new ScrollController();
        controller.AddListener(() => isScrolling = controller.Position.IsScrollingNotifier.Value);
        tester.PumpWidget(BuildFrame(controller));
        Offset scrollEventLocation = tester.GetCenter(Find.ByType<ListView>());
        var testPointer = new TestPointer(tester, 1, PointerDeviceKind.Mouse);
        // Create a hover event so that |testPointer| has a location when generating the scroll.
        testPointer.Hover(scrollEventLocation);
        tester.SendEventToBinding(testPointer.Scroll(new Offset(0.0, 300.0)));
        // When the listener was notified, the value of the isScrollingNotifier
        // should have been true
        Assert.True(isScrolling);
    }

    [DebugOnlyFact(DisplayName = "X dispatches object creation in constructor")]
    public void XDispatchesObjectCreationInConstructor()
    {
        Assert.Equal(
            ["Created", "Disposed"],
            DartTestUtils.MemoryEvents<ScrollController>(() => new ScrollController().Dispose()));
    }
}
