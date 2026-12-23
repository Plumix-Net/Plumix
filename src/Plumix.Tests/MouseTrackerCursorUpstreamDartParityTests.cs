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

// Dart parity source: flutter/packages/flutter/test/rendering/mouse_tracker_cursor_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class MouseTrackerCursorUpstreamDartParityTests : UpstreamDartTestBase
{
    private readonly TestMouseTrackerFlutterBinding _binding = new TestMouseTrackerFlutterBinding();

    private Func<MethodCall, Task<object?>>? _methodCallHandler;

    private void SetUpMouseTracker(
        Func<Offset, IEnumerable<IHitTestTarget>> annotationFinder,
        List<CursorUpdateDetails>? logCursors = null,
        Func<MethodCall, Task<object?>>? cursorHandler = null)
    {
        Assert.True(logCursors == null || cursorHandler == null);
        _methodCallHandler = logCursors != null
            ? call =>
            {
                logCursors.Add(CursorUpdateDetails.Wrap(call));
                return Task.FromResult<object?>(null);
            }
            : cursorHandler;

        _binding.SetHitTest((result, position) =>
        {
            foreach (IHitTestTarget target in annotationFinder(position))
            {
                result.AddWithRawTransform(
                    transform: Matrix4.Identity(),
                    position: position,
                    hitTest: (result, position) =>
                    {
                        result.Add(new HitTestEntry(target));
                        return true;
                    });
            }
            return true;
        });
    }

    private static void DispatchRemoveDevice(int device = 0)
    {
        PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
            data: [PointerData(PointerChange.Remove, Offset.Zero, device: device)]));
    }

    private void SetUp()
    {
        _binding.PostFrameCallbacks.Clear();
        SystemChannels.MouseCursor.SetPlatformMethodCallHandler(
            (MethodCall call) => _methodCallHandler?.Invoke(call) ?? Task.FromResult<object?>(null));
    }

    private void TearDown()
    {
        SystemChannels.MouseCursor.SetPlatformMethodCallHandler(null);
    }

    [Fact(DisplayName = "pointer is added and removed out of any annotations")]
    public void PointerIsAddedAndRemovedOutOfAnyAnnotations()
    {
        SetUp();
        try
        {
            List<CursorUpdateDetails> logCursors = [];
            TestAnnotationTarget? annotation = null;
            SetUpMouseTracker(
                annotationFinder: position => [.. annotation is null ? (TestAnnotationTarget[])[] : [annotation]],
                logCursors: logCursors);

            // Pointer is added outside of the annotation.
            PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
                data: [PointerData(PointerChange.Add, Offset.Zero)]));

            Assert.Equal(
                (CursorUpdateDetails[])
                [
                    CursorUpdateDetails.ActivateSystemCursor(device: 0, kind: SystemMouseCursors.Basic.Kind),
                ],
                logCursors);
            logCursors.Clear();

            // Pointer moves into the annotation
            annotation = new TestAnnotationTarget(cursor: SystemMouseCursors.Grabbing);
            PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
                data: [PointerData(PointerChange.Hover, new Offset(5.0, 0.0))]));

            Assert.Equal(
                (CursorUpdateDetails[])
                [
                    CursorUpdateDetails.ActivateSystemCursor(device: 0, kind: SystemMouseCursors.Grabbing.Kind),
                ],
                logCursors);
            logCursors.Clear();

            // Pointer moves within the annotation
            annotation = new TestAnnotationTarget(cursor: SystemMouseCursors.Grabbing);
            PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
                data: [PointerData(PointerChange.Hover, new Offset(10.0, 0.0))]));

            Assert.Equal((CursorUpdateDetails[])[], logCursors);
            logCursors.Clear();

            // Pointer moves out of the annotation
            annotation = null;
            PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
                data: [PointerData(PointerChange.Hover, Offset.Zero)]));

            Assert.Equal(
                (CursorUpdateDetails[])
                [
                    CursorUpdateDetails.ActivateSystemCursor(device: 0, kind: SystemMouseCursors.Basic.Kind),
                ],
                logCursors);
            logCursors.Clear();

            // Pointer is removed outside of the annotation.
            PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
                data: [PointerData(PointerChange.Remove, Offset.Zero)]));

            Assert.Equal((CursorUpdateDetails[])[], logCursors);
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName = "pointer is added and removed in an annotation")]
    public void PointerIsAddedAndRemovedInAnAnnotation()
    {
        SetUp();
        try
        {
            List<CursorUpdateDetails> logCursors = [];
            TestAnnotationTarget? annotation = null;
            SetUpMouseTracker(
                annotationFinder: position => [.. annotation is null ? (TestAnnotationTarget[])[] : [annotation]],
                logCursors: logCursors);

            // Pointer is added in the annotation.
            annotation = new TestAnnotationTarget(cursor: SystemMouseCursors.Grabbing);
            PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
                data: [PointerData(PointerChange.Add, Offset.Zero)]));

            Assert.Equal(
                (CursorUpdateDetails[])
                [
                    CursorUpdateDetails.ActivateSystemCursor(device: 0, kind: SystemMouseCursors.Grabbing.Kind),
                ],
                logCursors);
            logCursors.Clear();

            // Pointer moves out of the annotation
            annotation = null;
            PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
                data: [PointerData(PointerChange.Hover, new Offset(5.0, 0.0))]));

            Assert.Equal(
                (CursorUpdateDetails[])
                [
                    CursorUpdateDetails.ActivateSystemCursor(device: 0, kind: SystemMouseCursors.Basic.Kind),
                ],
                logCursors);
            logCursors.Clear();

            // Pointer moves around out of the annotation
            annotation = null;
            PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
                data: [PointerData(PointerChange.Hover, new Offset(10.0, 0.0))]));

            Assert.Equal((CursorUpdateDetails[])[], logCursors);
            logCursors.Clear();

            // Pointer moves back into the annotation
            annotation = new TestAnnotationTarget(cursor: SystemMouseCursors.Grabbing);
            PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
                data: [PointerData(PointerChange.Hover, Offset.Zero)]));

            Assert.Equal(
                (CursorUpdateDetails[])
                [
                    CursorUpdateDetails.ActivateSystemCursor(device: 0, kind: SystemMouseCursors.Grabbing.Kind),
                ],
                logCursors);
            logCursors.Clear();

            // Pointer is removed within the annotation.
            PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
                data: [PointerData(PointerChange.Remove, Offset.Zero)]));

            Assert.Equal((CursorUpdateDetails[])[], logCursors);
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName = "pointer change caused by new frames")]
    public void PointerChangeCausedByNewFrames()
    {
        SetUp();
        try
        {
            List<CursorUpdateDetails> logCursors = [];
            TestAnnotationTarget? annotation = null;
            SetUpMouseTracker(
                annotationFinder: position => [.. annotation is null ? (TestAnnotationTarget[])[] : [annotation]],
                logCursors: logCursors);

            // Pointer is added outside of the annotation.
            PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
                data: [PointerData(PointerChange.Add, Offset.Zero)]));

            Assert.Equal(
                (CursorUpdateDetails[])
                [
                    CursorUpdateDetails.ActivateSystemCursor(device: 0, kind: SystemMouseCursors.Basic.Kind),
                ],
                logCursors);
            logCursors.Clear();

            // Synthesize a new frame while changing annotation
            annotation = new TestAnnotationTarget(cursor: SystemMouseCursors.Grabbing);
            _binding.ScheduleMouseTrackerPostFrameCheck();
            _binding.FlushPostFrameCallbacks(TimeSpan.Zero);

            Assert.Equal(
                (CursorUpdateDetails[])
                [
                    CursorUpdateDetails.ActivateSystemCursor(device: 0, kind: SystemMouseCursors.Grabbing.Kind),
                ],
                logCursors);
            logCursors.Clear();

            // Synthesize a new frame without changing annotation
            annotation = new TestAnnotationTarget(cursor: SystemMouseCursors.Grabbing);
            _binding.ScheduleMouseTrackerPostFrameCheck();

            Assert.Equal((CursorUpdateDetails[])[], logCursors);
            logCursors.Clear();

            // Pointer is removed outside of the annotation.
            PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
                data: [PointerData(PointerChange.Remove, Offset.Zero)]));

            Assert.Equal((CursorUpdateDetails[])[], logCursors);
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName = "Finding no annotation is equivalent to specifying default cursor")]
    public void FindingNoAnnotationIsEquivalentToSpecifyingDefaultCursor()
    {
        SetUp();
        try
        {
            List<CursorUpdateDetails> logCursors = [];
            TestAnnotationTarget? annotation = null;
            SetUpMouseTracker(
                annotationFinder: position => [.. annotation is null ? (TestAnnotationTarget[])[] : [annotation]],
                logCursors: logCursors);

            // Pointer is added outside of the annotation.
            PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
                data: [PointerData(PointerChange.Add, Offset.Zero)]));

            Assert.Equal(
                (CursorUpdateDetails[])
                [
                    CursorUpdateDetails.ActivateSystemCursor(device: 0, kind: SystemMouseCursors.Basic.Kind),
                ],
                logCursors);
            logCursors.Clear();

            // Pointer moved to an annotation specified with the default cursor
            annotation = new TestAnnotationTarget(cursor: SystemMouseCursors.Basic);
            PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
                data: [PointerData(PointerChange.Hover, new Offset(5.0, 0.0))]));

            Assert.Equal((CursorUpdateDetails[])[], logCursors);
            logCursors.Clear();

            // Pointer moved to no annotations
            annotation = null;
            PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
                data: [PointerData(PointerChange.Hover, Offset.Zero)]));

            Assert.Equal((CursorUpdateDetails[])[], logCursors);
            logCursors.Clear();

            // Remove
            PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
                data: [PointerData(PointerChange.Remove, Offset.Zero)]));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName = "Removing a pointer resets it back to the default cursor")]
    public void RemovingAPointerResetsItBackToTheDefaultCursor()
    {
        SetUp();
        try
        {
            List<CursorUpdateDetails> logCursors = [];
            TestAnnotationTarget? annotation = null;
            SetUpMouseTracker(
                annotationFinder: position => [.. annotation is null ? (TestAnnotationTarget[])[] : [annotation]],
                logCursors: logCursors);

            // Pointer is added to the annotation, then removed
            annotation = new TestAnnotationTarget(cursor: SystemMouseCursors.Click);
            PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
                data:
                [
                    PointerData(PointerChange.Add, Offset.Zero),
                    PointerData(PointerChange.Hover, new Offset(5.0, 0.0)),
                    PointerData(PointerChange.Remove, new Offset(5.0, 0.0)),
                ]));

            logCursors.Clear();

            // Pointer is added out of the annotation
            annotation = null;
            PlatformDispatcher.Instance.OnPointerDataPacket!(new PointerDataPacket(
                data: [PointerData(PointerChange.Add, Offset.Zero)]));
            AddTearDown(() => DispatchRemoveDevice());

            Assert.Equal(
                (CursorUpdateDetails[])
                [
                    CursorUpdateDetails.ActivateSystemCursor(device: 0, kind: SystemMouseCursors.Basic.Kind),
                ],
                logCursors);
            logCursors.Clear();
        }
        finally
        {
            TearDown();
        }
    }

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

    private sealed record CursorUpdateDetails(int Device, string Kind)
    {
        public static CursorUpdateDetails ActivateSystemCursor(int device, string kind) => new(device, kind);

        public static CursorUpdateDetails Wrap(MethodCall call)
        {
            Assert.Equal("activateSystemCursor", call.Method);
            var arguments = (System.Collections.IDictionary)call.Arguments!;
            return new CursorUpdateDetails((int)arguments["device"]!, (string)arguments["kind"]!);
        }
    }
}
