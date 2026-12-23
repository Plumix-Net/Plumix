using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// C#-only test infrastructure: the per-test state flutter_test keeps for the ported material_ui suites
// (`*UpstreamDartParityTests`) — the default platform, `addTearDown` — and the matchers they share.

/// <summary>
/// The scope of one ported <c>testWidgets</c>: Android as the default platform, a 3x view and
/// <c>addTearDown</c>, all undone when xUnit disposes the test class.
/// </summary>
public abstract class UpstreamDartTestBase : IDisposable
{
    private static Stack<Action> s_tearDowns = new();

    private readonly int _outstandingSemanticsHandles = SemanticsBinding.Instance.DebugOutstandingSemanticsHandles;
    private readonly TargetPlatform? _previousPlatform = PlatformDefaults.DebugTargetPlatformOverride;
    private readonly FocusHighlightStrategy _previousStrategy;
    private readonly bool _previousDisableShadows;
    private readonly double _previousTimeDilation = Scheduler.TimeDilation;

    protected UpstreamDartTestBase()
    {
        FocusManager.Instance.ResetForTests();
        _previousStrategy = FocusManager.Instance.HighlightStrategy;
        SemanticsNode.DebugResetSemanticsIdCounter();
        s_tearDowns = new Stack<Action>();
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.Android;
        // flutter_test_config.dart turns it on for every test of the package.
        RenderingDebug.CheckIntrinsicSizes = true;
        _previousDisableShadows = RenderingDebug.DisableShadows;
    }

    public virtual void Dispose()
    {
        GC.SuppressFinalize(this);
        try
        {
            // flutter_test runs the tear-downs last added first.
            while (s_tearDowns.TryPop(out Action? tearDown))
            {
                tearDown();
            }
        }
        finally
        {
            TestRenderingFlutterBinding.Reset();
            PlatformDefaults.DebugTargetPlatformOverride = _previousPlatform;
            FocusManager.Instance.HighlightStrategy = _previousStrategy;
            Scheduler.TimeDilation = _previousTimeDilation;
            RenderingDebug.CheckIntrinsicSizes = false;
            RenderingDebug.DisableShadows = _previousDisableShadows;
            FocusManager.Instance.ResetForTests();
        }

        // flutter_test's _verifySemanticsHandlesWereDisposed.
        Assert.True(
            SemanticsBinding.Instance.DebugOutstandingSemanticsHandles <= _outstandingSemanticsHandles,
            "A SemanticsHandle was active at the end of the test.");
    }

    /// <summary>flutter_test's <c>addTearDown</c>: runs after the tree is unmounted.</summary>
    internal static void AddTearDown(Action tearDown) => s_tearDowns.Push(tearDown);

    /// <summary>scheduler_tester.dart's <c>tick</c>: one frame at the absolute <paramref name="duration"/>.</summary>
    internal static void Tick(TimeSpan duration)
    {
        SchedulerBinding.Instance.HandleBeginFrame(duration);
        SchedulerBinding.Instance.HandleDrawFrame();
    }

    /// <summary>flutter_test's own view: 800x600 logical pixels at 3x.</summary>
    internal static FrameworkDartTester CreateTester(bool semanticsEnabled = true) =>
        new(devicePixelRatio: 3.0, semanticsEnabled: semanticsEnabled);

    /// <summary>Dart's cascade on an expression (<c>value..property = …</c>).</summary>
    internal static T With<T>(T value, Action<T> configure)
    {
        configure(value);
        return value;
    }

    /// <summary>The properties a <c>debugFillProperties</c> test lists: those not filtered at info level.</summary>
    internal static List<string> DescriptionOf(DiagnosticPropertiesBuilder builder) =>
        [.. builder.Properties.Where(node => !node.IsFiltered(DiagnosticLevel.Info)).Select(node => node.ToString())];

    /// <summary>The cursor <c>mouseTracker</c> last activated for the pointer of <paramref name="gesture"/>.</summary>
    internal static MouseCursor? ActiveCursor(TestGesture gesture) =>
        RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1);

    /// <summary>matchers.dart's <c>offsetMoreOrLessEquals</c>.</summary>
    internal static void AssertWithin(Offset expected, Offset actual, double epsilon) =>
        Assert.True((expected - actual).Distance <= epsilon, $"{actual} is not within {epsilon} of {expected}");

    /// <summary>matchers.dart's <c>rectMoreOrLessEquals</c>.</summary>
    internal static void AssertWithin(Rect expected, Rect actual, double epsilon)
    {
        Assert.Equal(expected.Left, actual.Left, epsilon);
        Assert.Equal(expected.Top, actual.Top, epsilon);
        Assert.Equal(expected.Right, actual.Right, epsilon);
        Assert.Equal(expected.Bottom, actual.Bottom, epsilon);
    }

    /// <summary>matchers.dart's <c>isNot(isSameColorAs(...))</c>.</summary>
    internal static void AssertNotSameColor(Color unexpected, Color? actual)
    {
        const double threshold = 0.004;
        Assert.True(
            actual is null
            || Math.Abs(unexpected.A - actual.A) > threshold
            || Math.Abs(unexpected.R - actual.R) > threshold
            || Math.Abs(unexpected.G - actual.G) > threshold
            || Math.Abs(unexpected.B - actual.B) > threshold,
            $"{actual} is the same color as {unexpected}");
    }

    /// <summary>matchers.dart's <c>isSameColorAs</c>: components within 1/255.</summary>
    internal static void AssertSameColor(Color expected, Color? actual)
    {
        const double threshold = 0.004;
        Assert.NotNull(actual);
        Assert.Equal(expected.A, actual.A, threshold);
        Assert.Equal(expected.R, actual.R, threshold);
        Assert.Equal(expected.G, actual.G, threshold);
        Assert.Equal(expected.B, actual.B, threshold);
    }

    /// <summary>
    /// Dart's <c>SemanticsFlag.values</c>, which has no <c>isAccessibilityFocusBlocked</c> (that one is a
    /// field of <c>SemanticsFlags</c> only).
    /// </summary>
    protected static List<SemanticsFlags> SemanticsFlagValues =>
        Enum.GetValues<SemanticsFlags>()
            .Where(flag => flag is not (SemanticsFlags.None or SemanticsFlags.IsAccessibilityFocusBlocked))
            .ToList();

    /// <summary>Dart's <c>SemanticsAction.values</c>.</summary>
    protected static List<SemanticsActions> SemanticsActionValues =>
        Enum.GetValues<SemanticsActions>().Where(action => action != SemanticsActions.None).ToList();

    /// <summary>
    /// Dart's <c>TestDefaultBinaryMessenger.setMockDecodedMessageHandler(channel, handler)</c>: null removes it.
    /// </summary>
    protected static void SetMockDecodedMessageHandler<T>(
        BasicMessageChannel<T> channel,
        Func<T?, Task<T?>>? handler)
    {
        ServicesBinding.Instance.DefaultBinaryMessenger.SetPlatformMessageHandler(
            channel.Name,
            handler is null
                ? null
                : async message => channel.Codec.EncodeMessage((await handler(channel.Codec.DecodeMessage(message)))!));
    }

    /// <summary>The straight RGBA bytes of an image, for a comparison without a golden file.</summary>
    protected static byte[] PixelsOf(RasterImage image) =>
        image.ToByteData(ImageByteFormat.RawStraightRgba).Await()!.ToUint8List();

    /// <summary>foundation's <c>setEquals</c>.</summary>
    protected static bool SetEquals<T>(IReadOnlySet<T>? a, IReadOnlySet<T>? b) =>
        a is null ? b is null : b is not null && a.SetEquals(b);

    /// <summary>What Dart prints for an enum value: <c>SemanticsRole.listItem</c>.</summary>
    protected internal static string DartName(Enum value) => $"{value.GetType().Name}.{Diagnostics.EnumName(value)}";

    /// <summary>Dart's <c>double.toStringAsFixed</c>.</summary>
    protected static string ToStringAsFixed(double value, int fractionDigits) =>
        value.ToString($"F{fractionDigits}", System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>Dart's <c>Platform.operatingSystem</c>.</summary>
    protected static string PlatformOperatingSystem =>
        OperatingSystem.IsMacOS() ? "macos" : OperatingSystem.IsWindows() ? "windows" : "linux";
}

internal static class DartMessengerExtensions
{
    /// <summary>
    /// Dart's <c>setMockDecodedMessageHandler</c> for a map-valued channel: maps arrive keyed by string.
    /// </summary>
    public static void SetMockDecodedMessageHandler<T>(
        this FrameworkDartTestBinding binding,
        BasicMessageChannel<T> channel,
        Action<object?>? handler)
    {
        binding.SetMockMessageHandler(channel.Name, handler is null ? null : message =>
        {
            handler(WithStringKeys(channel.Codec.DecodeMessage(message)));
            return Task.FromResult<ByteData?>(null);
        });
    }

    private static object? WithStringKeys(object? value) => value is not System.Collections.IDictionary map
        ? value
        : map.Keys.Cast<object>().ToDictionary(key => (string)key, key => WithStringKeys(map[key]));
}

/// <summary>dart:async's callback registration, which the ported tests use where C# code would await.</summary>
internal static class DartFutureExtensions
{
    /// <summary>Dart's <c>future.whenComplete(callback)</c>: the callback runs in a microtask.</summary>
    public static void WhenComplete(this Task future, Action callback) =>
        EventLoop.RunAsync(async () =>
        {
            await future;
            callback();
        });

    /// <summary>Dart's <c>future.then(callback)</c>: the callback runs in a microtask.</summary>
    public static void Then<T>(this Task<T> future, Action<T> callback) =>
        EventLoop.RunAsync(async () => callback(await future));

    /// <summary>Dart's <c>await future</c> for a future that is about to complete.</summary>
    public static T Await<T>(this Task<T> future)
    {
        Assert.True(EventLoopPump.SpinUntil(() => future.IsCompleted), "The future did not complete.");
        return future.GetAwaiter().GetResult();
    }

    /// <summary>Dart's <c>await future</c> for a <c>Future&lt;void&gt;</c> that is about to complete.</summary>
    public static void Await(this Task future)
    {
        Assert.True(EventLoopPump.SpinUntil(() => future.IsCompleted), "The future did not complete.");
        future.GetAwaiter().GetResult();
    }
}
