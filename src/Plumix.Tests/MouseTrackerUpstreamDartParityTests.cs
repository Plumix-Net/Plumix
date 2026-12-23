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

// Dart parity source: flutter/packages/flutter/test/rendering/mouse_tracker_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class MouseTrackerUpstreamDartParityTests : UpstreamDartTestBase
{
    private readonly TestMouseTrackerFlutterBinding _binding = new TestMouseTrackerFlutterBinding();

    private void SetUpMouseAnnotationFinder(Func<Offset, IEnumerable<TestAnnotationEntry>> annotationFinder)
    {
        _binding.SetHitTest((result, position) =>
        {
            foreach (TestAnnotationEntry entry in annotationFinder(position))
            {
                result.AddWithRawTransform(
                    transform: entry.Transform,
                    position: position,
                    hitTest: (result, position) =>
                    {
                        result.Add(entry);
                        return true;
                    });
            }
            return true;
        });
    }

    private TestAnnotationTarget SetUpWithOneAnnotation(List<PointerEvent> logEvents)
    {
        var oneAnnotation = new TestAnnotationTarget(
            onEnter: @event => logEvents.Add(@event),
            onHover: @event => logEvents.Add(@event),
            onExit: @event => logEvents.Add(@event));
        SetUpMouseAnnotationFinder(position =>
        {
            List<TestAnnotationEntry> entries = [];
            entries.Add(new TestAnnotationEntry(oneAnnotation));
            return entries;
        });
        return oneAnnotation;
    }

    private static void DispatchRemoveDevice(int device = 0)
    {
        PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
            data: [PointerData(PointerChange.Remove, Offset.Zero, device: device)]));
    }

    private void SetUp()
    {
        _binding.PostFrameCallbacks.Clear();
    }

    private readonly Matrix4 _translate10by20 = Matrix4.TranslationValues(10.0, 20.0, 0.0);

    [Fact(DisplayName = "should not crash if the first event is a Removed event")]
    public void ShouldNotCrashIfTheFirstEventIsARemovedEvent()
    {
        SetUp();
        List<PointerEvent> events = [];
        SetUpWithOneAnnotation(logEvents: events);
        _binding.PlatformDispatcher.OnPointerDataPacket!(new PointerDataPacket(
            data: [PointerData(PointerChange.Remove, Offset.Zero)]));
        events.Clear();
    }

    [Fact(DisplayName = "should correctly handle multiple devices")]
    public void ShouldCorrectlyHandleMultipleDevices()
    {
        SetUp();
        List<PointerEvent> events = [];
        SetUpWithOneAnnotation(logEvents: events);

        Assert.False(MouseTracker.MouseIsConnected);

        // The first mouse is added on the annotation.
        PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
            data:
            [
                PointerData(PointerChange.Add, Offset.Zero),
                PointerData(PointerChange.Hover, new Offset(0.0, 1.0)),
            ]));
        ExpectEqualToEventsOnCriticalFields(
            [
                new PointerEnterEvent(),
                new PointerHoverEvent(position: new Offset(0.0, 1.0)),
            ],
            events);
        Assert.True(MouseTracker.MouseIsConnected);
        events.Clear();

        // The second mouse is added on the annotation.
        PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
            data:
            [
                PointerData(PointerChange.Add, new Offset(0.0, 401.0), device: 1),
                PointerData(PointerChange.Hover, new Offset(1.0, 401.0), device: 1),
            ]));
        ExpectEqualToEventsOnCriticalFields(
            [
                new PointerEnterEvent(position: new Offset(0.0, 401.0), device: 1),
                new PointerHoverEvent(position: new Offset(1.0, 401.0), device: 1),
            ],
            events);
        Assert.True(MouseTracker.MouseIsConnected);
        events.Clear();

        // The first mouse moves on the annotation.
        PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
            data: [PointerData(PointerChange.Hover, new Offset(0.0, 101.0))]));
        ExpectEqualToEventsOnCriticalFields(
            [new PointerHoverEvent(position: new Offset(0.0, 101.0))],
            events);
        Assert.True(MouseTracker.MouseIsConnected);
        events.Clear();

        // The second mouse moves on the annotation.
        PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
            data: [PointerData(PointerChange.Hover, new Offset(1.0, 501.0), device: 1)]));
        ExpectEqualToEventsOnCriticalFields(
            [new PointerHoverEvent(position: new Offset(1.0, 501.0), device: 1)],
            events);
        Assert.True(MouseTracker.MouseIsConnected);
        events.Clear();

        // The first mouse is removed while on the annotation.
        PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
            data: [PointerData(PointerChange.Remove, new Offset(0.0, 101.0))]));
        ExpectEqualToEventsOnCriticalFields(
            [new PointerExitEvent(position: new Offset(0.0, 101.0))],
            events);
        Assert.True(MouseTracker.MouseIsConnected);
        events.Clear();

        // The second mouse still moves on the annotation.
        PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
            data: [PointerData(PointerChange.Hover, new Offset(1.0, 601.0), device: 1)]));
        ExpectEqualToEventsOnCriticalFields(
            [new PointerHoverEvent(position: new Offset(1.0, 601.0), device: 1)],
            events);
        Assert.True(MouseTracker.MouseIsConnected);
        events.Clear();

        // The second mouse is removed while on the annotation.
        PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
            data: [PointerData(PointerChange.Remove, new Offset(1.0, 601.0), device: 1)]));
        ExpectEqualToEventsOnCriticalFields(
            [new PointerExitEvent(position: new Offset(1.0, 601.0), device: 1)],
            events);
        Assert.False(MouseTracker.MouseIsConnected);
        events.Clear();
    }

    [Fact(DisplayName = "should not handle non-hover events")]
    public void ShouldNotHandleNonHoverEvents()
    {
        SetUp();
        List<PointerEvent> events = [];
        SetUpWithOneAnnotation(logEvents: events);

        PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
            data:
            [
                PointerData(PointerChange.Add, new Offset(0.0, 101.0)),
                PointerData(PointerChange.Down, new Offset(0.0, 101.0)),
            ]));
        AddTearDown(() => DispatchRemoveDevice());
        ExpectEqualToEventsOnCriticalFields(
            [new PointerEnterEvent(position: new Offset(0.0, 101.0))],
            events);
        events.Clear();

        PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
            data: [PointerData(PointerChange.Move, new Offset(0.0, 201.0))]));
        ExpectEqualToEventsOnCriticalFields([], events);
        events.Clear();

        PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
            data: [PointerData(PointerChange.Up, new Offset(0.0, 301.0))]));
        ExpectEqualToEventsOnCriticalFields([], events);
        events.Clear();
    }

    [Fact(DisplayName = "should correctly handle when the pointer is added or removed on the annotation")]
    public void ShouldCorrectlyHandleWhenThePointerIsAddedOrRemovedOnTheAnnotation()
    {
        SetUp();
        bool isInHitRegion = default;
        List<PointerEvent> events = [];
        var annotation = new TestAnnotationTarget(
            onEnter: @event => events.Add(@event),
            onHover: @event => events.Add(@event),
            onExit: @event => events.Add(@event));
        SetUpMouseAnnotationFinder(position =>
        {
            List<TestAnnotationEntry> entries = [];
            if (isInHitRegion)
            {
                entries.Add(new TestAnnotationEntry(annotation, Matrix4.TranslationValues(10.0, 20.0, 0.0)));
            }
            return entries;
        });

        isInHitRegion = false;

        // Connect a mouse in the region. Should trigger Enter.
        isInHitRegion = true;
        PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
            data: [PointerData(PointerChange.Add, new Offset(0.0, 100.0))]));

        Assert.Equal(0, _binding.PostFrameCallbacks.Count);
        ExpectEqualToEventsOnCriticalFields(
            [
                new PointerEnterEvent(position: new Offset(0.0, 100.0)).Transformed(
                    _translate10by20),
            ],
            events);
        events.Clear();

        // Disconnect the mouse from the region. Should trigger Exit.
        PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
            data: [PointerData(PointerChange.Remove, new Offset(0.0, 100.0))]));
        Assert.Equal(0, _binding.PostFrameCallbacks.Count);
        ExpectEqualToEventsOnCriticalFields(
            [
                new PointerExitEvent(position: new Offset(0.0, 100.0)).Transformed(
                    _translate10by20),
            ],
            events);
    }

    [Fact(DisplayName = "should not schedule post-frame callbacks when no mouse is connected")]
    public void ShouldNotSchedulePostFrameCallbacksWhenNoMouseIsConnected()
    {
        SetUp();
        SetUpMouseAnnotationFinder(_ => []);

        // Connect a touch device, which should not be recognized by MouseTracker
        PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
            data: [PointerData(PointerChange.Add, new Offset(0.0, 100.0), kind: PointerDeviceKind.Touch)]));
        Assert.False(MouseTracker.MouseIsConnected);

        Assert.Equal(0, _binding.PostFrameCallbacks.Count);
    }

    [Fact(DisplayName = "should not flip out if not all mouse events are listened to")]
    public void ShouldNotFlipOutIfNotAllMouseEventsAreListenedTo()
    {
        SetUp();
        bool isInHitRegionOne = true;
        bool isInHitRegionTwo = false;
        var annotation1 = new TestAnnotationTarget(onEnter: @event => { });
        var annotation2 = new TestAnnotationTarget(onExit: @event => { });
        SetUpMouseAnnotationFinder(position =>
        {
            List<TestAnnotationEntry> entries = [];
            if (isInHitRegionOne)
            {
                entries.Add(new TestAnnotationEntry(annotation1));
            }
            else if (isInHitRegionTwo)
            {
                entries.Add(new TestAnnotationEntry(annotation2));
            }
            return entries;
        });

        isInHitRegionOne = false;
        isInHitRegionTwo = true;
        PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
            data:
            [
                PointerData(PointerChange.Add, new Offset(0.0, 101.0)),
                PointerData(PointerChange.Hover, new Offset(1.0, 101.0)),
            ]));
        AddTearDown(() => DispatchRemoveDevice());
    }

    [Fact(DisplayName = "should trigger callbacks between parents and children in correct order")]
    public void ShouldTriggerCallbacksBetweenParentsAndChildrenInCorrectOrder()
    {
        SetUp();
        // This test simulates the scenario of a layer being the child of another.
        //
        //   ———————————
        //   |A        |
        //   |  —————— |
        //   |  |B   | |
        //   |  —————— |
        //   ———————————
        bool isInB = default;
        List<string> logs = [];
        var annotationA = new TestAnnotationTarget(
            onEnter: @event => logs.Add("enterA"),
            onExit: @event => logs.Add("exitA"),
            onHover: @event => logs.Add("hoverA"));
        var annotationB = new TestAnnotationTarget(
            onEnter: @event => logs.Add("enterB"),
            onExit: @event => logs.Add("exitB"),
            onHover: @event => logs.Add("hoverB"));
        SetUpMouseAnnotationFinder(position =>
        {
            List<TestAnnotationEntry> entries = [];
            // Children's annotations come before parents'.
            if (isInB)
            {
                entries.Add(new TestAnnotationEntry(annotationB));
                entries.Add(new TestAnnotationEntry(annotationA));
            }
            return entries;
        });

        // Starts out of A.
        isInB = false;
        PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
            data: [PointerData(PointerChange.Add, new Offset(0.0, 1.0))]));
        AddTearDown(() => DispatchRemoveDevice());
        Assert.Equal((string[])[], logs);

        // Moves into B within one frame.
        isInB = true;
        PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
            data: [PointerData(PointerChange.Hover, new Offset(0.0, 10.0))]));
        Assert.Equal((string[])["enterA", "enterB", "hoverB", "hoverA"], logs);
        logs.Clear();

        // Moves out of A within one frame.
        isInB = false;
        PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
            data: [PointerData(PointerChange.Hover, new Offset(0.0, 20.0))]));
        Assert.Equal((string[])["exitB", "exitA"], logs);
    }

    [Fact(DisplayName = "should trigger callbacks between disjoint siblings in correctly order")]
    public void ShouldTriggerCallbacksBetweenDisjointSiblingsInCorrectlyOrder()
    {
        SetUp();
        // This test simulates the scenario of 2 sibling layers that do not overlap
        // with each other.
        //
        //   ————————  ————————
        //   |A     |  |B     |
        //   |      |  |      |
        //   ————————  ————————
        bool isInA = default;
        bool isInB = default;
        List<string> logs = [];
        var annotationA = new TestAnnotationTarget(
            onEnter: @event => logs.Add("enterA"),
            onExit: @event => logs.Add("exitA"),
            onHover: @event => logs.Add("hoverA"));
        var annotationB = new TestAnnotationTarget(
            onEnter: @event => logs.Add("enterB"),
            onExit: @event => logs.Add("exitB"),
            onHover: @event => logs.Add("hoverB"));
        SetUpMouseAnnotationFinder(position =>
        {
            List<TestAnnotationEntry> entries = [];
            if (isInA)
            {
                entries.Add(new TestAnnotationEntry(annotationA));
            }
            else if (isInB)
            {
                entries.Add(new TestAnnotationEntry(annotationB));
            }
            return entries;
        });

        // Starts within A.
        isInA = true;
        isInB = false;
        PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
            data: [PointerData(PointerChange.Add, new Offset(0.0, 1.0))]));
        AddTearDown(() => DispatchRemoveDevice());
        Assert.Equal((string[])["enterA"], logs);
        logs.Clear();

        // Moves into B within one frame.
        isInA = false;
        isInB = true;
        PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
            data: [PointerData(PointerChange.Hover, new Offset(0.0, 10.0))]));
        Assert.Equal((string[])["exitA", "enterB", "hoverB"], logs);
        logs.Clear();

        // Moves into A within one frame.
        isInA = true;
        isInB = false;
        PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
            data: [PointerData(PointerChange.Hover, new Offset(0.0, 1.0))]));
        Assert.Equal((string[])["exitB", "enterA", "hoverA"], logs);
    }

    private static MouseTracker MouseTracker => RendererBinding.Instance.MouseTracker;

    private static PointerData PointerData(
        PointerChange change,
        Offset logicalPosition,
        int device = 0,
        PointerDeviceKind kind = PointerDeviceKind.Mouse)
    {
        double devicePixelRatio = PlatformDispatcher.Instance.ImplicitView!.DevicePixelRatio;
        return new PointerData(
            change: change,
            physicalX: logicalPosition.Dx * devicePixelRatio,
            physicalY: logicalPosition.Dy * devicePixelRatio,
            kind: kind,
            device: device,
            viewId: TestRenderingFlutterBinding.Instance.View.ViewId);
    }
}
