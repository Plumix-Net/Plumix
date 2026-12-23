using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Rendering;
using Plumix.UI;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/rendering/mouse_tracker_test_utils.dart (Flutter 3.47.0)

namespace Plumix.Tests;

internal delegate bool BoxHitTestOverride(BoxHitTestResult result, Offset position);

/// <summary>A binding used to test <see cref="MouseTracker"/>, which lets the test override the hit test.</summary>
/// <remarks>It uses the render view and the pipeline of <see cref="TestRenderingFlutterBinding"/>.</remarks>
internal sealed class TestMouseTrackerFlutterBinding
{
    private readonly TestRenderingFlutterBinding _binding = TestRenderingFlutterBinding.EnsureInitialized();

    public PlatformDispatcher PlatformDispatcher => PlatformDispatcher.Instance;

    public List<Action<TimeSpan>> PostFrameCallbacks { get; } = [];

    public void SetHitTest(BoxHitTestOverride hitTest) => _binding.RenderView.Child = new TestHitTester(hitTest);

    /// <summary>Manually schedules a post-frame check, which the renderer binding does in real apps.</summary>
    public void ScheduleMouseTrackerPostFrameCheck() =>
        PostFrameCallbacks.Add(_ => RendererBinding.Instance.MouseTracker.UpdateAllDevices());

    public void FlushPostFrameCallbacks(TimeSpan duration)
    {
        foreach (Action<TimeSpan> callback in PostFrameCallbacks)
        {
            callback(duration);
        }

        PostFrameCallbacks.Clear();
    }

    private sealed class TestHitTester(BoxHitTestOverride hitTestOverride) : RenderBox
    {
        public override bool HitTest(BoxHitTestResult result, Offset position) => hitTestOverride(result, position);
    }
}

/// <summary>An object that mocks the behavior of a render object with a mouse tracker annotation.</summary>
internal sealed class TestAnnotationTarget(
    PointerEnterEventListener? onEnter = null,
    Action<PointerHoverEvent>? onHover = null,
    PointerExitEventListener? onExit = null,
    MouseCursor? cursor = null,
    bool validForMouseTracker = true) : Diagnosticable, IMouseTrackerAnnotation, IHitTestTarget
{
    public PointerEnterEventListener? OnEnter { get; } = onEnter;

    public PointerExitEventListener? OnExit { get; } = onExit;

    public MouseCursor Cursor { get; } = cursor ?? MouseCursor.Defer;

    public bool ValidForMouseTracker { get; } = validForMouseTracker;

    public void HandleEvent(PointerEvent @event, HitTestEntry entry)
    {
        if (@event is PointerHoverEvent hover)
        {
            onHover?.Invoke(hover);
        }
    }
}

/// <summary>A hit test entry with an optional transform matrix.</summary>
internal sealed class TestAnnotationEntry(TestAnnotationTarget target, Matrix4? transform = null) : HitTestEntry(target)
{
    private readonly Matrix4 _transform = transform ?? Matrix4.Identity();

    public override Matrix4? Transform => _transform;
}

internal static partial class DartTestKit
{
    /// <summary>
    /// mouse_tracker_test.dart's <c>_equalToEventsOnCriticalFields</c>: the same event types from a mouse or
    /// stylus, with the same positions and devices.
    /// </summary>
    public static void ExpectEqualToEventsOnCriticalFields(
        IReadOnlyList<PointerEvent> expected,
        IReadOnlyList<PointerEvent> actual)
    {
        Assert.Equal(
            expected.Select(item => (item.GetType(), item.Position, item.LocalPosition, item.Device)),
            actual.Select(item => (item.GetType(), item.Position, item.LocalPosition, item.Device)));
        Assert.All(actual, item => Assert.True(item.Kind is PointerDeviceKind.Mouse or PointerDeviceKind.Stylus));
    }

    /// <summary>
    /// Calls a member that is public in Dart (<c>@protected</c>) and protected here: <c>debugPaint</c>,
    /// <c>assembleSemanticsNode</c>, <c>describeSemanticsClip</c>.
    /// </summary>
    public static object? InvokeProtected(object target, string name, params object?[] arguments)
    {
        for (Type? type = target.GetType(); type is not null; type = type.BaseType)
        {
            System.Reflection.MethodInfo? method = type.GetMethods(
                    System.Reflection.BindingFlags.Instance
                    | System.Reflection.BindingFlags.Public
                    | System.Reflection.BindingFlags.NonPublic
                    | System.Reflection.BindingFlags.DeclaredOnly)
                .FirstOrDefault(item => item.Name == name && item.GetParameters().Length == arguments.Length);
            if (method is not null)
            {
                return method.Invoke(
                    target,
                    System.Reflection.BindingFlags.DoNotWrapExceptions,
                    binder: null,
                    arguments,
                    culture: null);
            }
        }

        throw new MissingMethodException(target.GetType().Name, name);
    }

    /// <summary>layer_annotations_test.dart's <c>_equalToAnnotationResult</c>.</summary>
    public static void ExpectEqualToAnnotationResult(
        IReadOnlyList<AnnotationEntry<int>> expected,
        IEnumerable<AnnotationEntry<int>> actual,
        double maxCoordinateRelativeDiff = 0)
    {
        AnnotationEntry<int>[] entries = [.. actual];
        Assert.Equal(expected.Select(entry => entry.Annotation), entries.Select(entry => entry.Annotation));
        for (int i = 0; i < entries.Length; i++)
        {
            Offset want = expected[i].LocalPosition;
            Offset got = entries[i].LocalPosition;
            Assert.Equal(want.Dx, got.Dx, Math.Abs(want.Dx) * maxCoordinateRelativeDiff);
            Assert.Equal(want.Dy, got.Dy, Math.Abs(want.Dy) * maxCoordinateRelativeDiff);
        }
    }
}
