using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// C#-only test infrastructure: the set-up and the small helpers the ported cupertino_ui/test/*.dart files share.

/// <summary>
/// The <c>main()</c> scope of a <c>cupertino_ui</c> test file: a tester on flutter_test's 2400x1800 view at 3x with
/// <c>defaultTargetPlatform == android</c>, and <c>addTearDown</c>.
/// </summary>
public abstract class CupertinoDartTestBase : IDisposable
{
    private readonly Stack<Action> _tearDowns = new();
    private readonly TargetPlatform? _previousPlatform;
    private readonly FocusHighlightStrategy _previousHighlightStrategy;
    private bool _disposed;

    protected CupertinoDartTestBase()
    {
        FocusManager.Instance.ResetForTests();
        _previousHighlightStrategy = FocusManager.Instance.HighlightStrategy;
        _previousPlatform = PlatformDefaults.DebugDefaultTargetPlatform;
        SetPlatform(TargetPlatform.Android);
        Tester = new FrameworkDartTester(devicePixelRatio: 3.0);
    }

    public static TheoryData<TargetPlatform> AllPlatforms => new(Enum.GetValues<TargetPlatform>());

    internal FrameworkDartTester Tester { get; }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        GC.SuppressFinalize(this);
        try
        {
            Tester.Dispose();
        }
        finally
        {
            while (_tearDowns.Count > 0)
            {
                _tearDowns.Pop()();
            }

            PlatformDefaults.DebugDefaultTargetPlatform = _previousPlatform;
            FocusManager.Instance.HighlightStrategy = _previousHighlightStrategy;
            FocusManager.Instance.ResetForTests();
        }
    }

    /// <summary>Dart's <c>addTearDown</c>: runs after the tree is unmounted, last added first.</summary>
    internal void AddTearDown(Action tearDown) => _tearDowns.Push(tearDown);

    /// <summary>Dart's <c>addTearDown(x.dispose)</c>.</summary>
    internal T Track<T>(T disposable, Action<T> dispose)
    {
        AddTearDown(() => dispose(disposable));
        return disposable;
    }

    internal ScrollController NewScrollController() => Track(new ScrollController(), value => value.Dispose());

    internal FocusNode NewFocusNode() => Track(new FocusNode(), value => value.Dispose());

    /// <summary>Dart's <c>TargetPlatformVariant.only</c>.</summary>
    internal static void SetPlatform(TargetPlatform platform) =>
        PlatformDefaults.DebugDefaultTargetPlatform = platform;

    internal static void AlwaysShowFocusHighlights() =>
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;

    internal static TimeSpan Ms(double value) => TimeSpan.FromMilliseconds(value);

    internal static TimeSpan Seconds(double value) => TimeSpan.FromSeconds(value);

    internal static void Close(double expected, double actual, double epsilon = 1e-10) =>
        Assert.True(Math.Abs(expected - actual) <= epsilon, $"Expected {expected} (+- {epsilon}), got {actual}.");

    internal static void Close(Offset expected, Offset actual, double epsilon = 1e-10) =>
        Assert.True((expected - actual).Distance <= epsilon, $"Expected {expected} (+- {epsilon}), got {actual}.");

    internal static MouseCursor? ActiveCursor(TestGesture gesture) =>
        RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer);

    /// <summary>Dart's <c>tester.startGesture(downLocation)</c>.</summary>
    internal TestGesture StartGesture(Offset downLocation, PointerDeviceKind kind = PointerDeviceKind.Touch) =>
        Tester.StartGesture(downLocation, kind);

    /// <summary>editable_text_utils.dart's <c>findRenderEditable</c>, of the first field.</summary>
    internal RenderEditable FindRenderEditable() =>
        Tester.FirstState<EditableText.EditableTextState>(Find.ByType<EditableText>()).RenderEditableObject;

    /// <summary>editable_text_utils.dart's <c>textOffsetToPosition</c>.</summary>
    internal Offset TextOffsetToPosition(int offset)
    {
        RenderEditable editable = FindRenderEditable();
        TextSelectionPoint endpoint = Assert.Single(
            editable.GetEndpointsForSelection(TextSelection.Collapsed(offset)));
        return editable.LocalToGlobal(endpoint.Point) + new Offset(0.0, -2.0);
    }

    /// <summary>A mouse that entered the view at (10, 10).</summary>
    internal TestGesture AddMouse()
    {
        TestGesture gesture = Tester.CreateGesture(PointerDeviceKind.Mouse);
        gesture.AddPointer(new Offset(10, 10));
        Tester.PumpAndSettle();
        return gesture;
    }

    /// <summary>flutter_test's <c>finder.hitTestable()</c>: the matches a hit test at their center reaches.</summary>
    internal static Finder HitTestable(Finder finder) => new HitTestableFinder(finder);

    internal void TapText(string text) => Tester.Tap(Find.Text(text));

    internal void TapTextAndSettle(string text)
    {
        TapText(text);
        Tester.PumpAndSettle();
    }

    private sealed class HitTestableFinder(Finder parent) : Finder(skipOffstage: false)
    {
        public override string Description => $"{parent.Description} (considering only hit-testable ones)";

        protected internal override IEnumerable<Element> AllCandidates(FrameworkDartTester tester) =>
            parent.Evaluate(tester);

        protected internal override IEnumerable<Element> FindInCandidates(IEnumerable<Element> candidates)
        {
            FrameworkDartTester tester = FrameworkDartTester.RequireCurrent();
            foreach (Element candidate in candidates.ToList())
            {
                RenderObject target = candidate.FindRenderObject()!;
                var result = new HitTestResult();
                tester.RenderView.HitTest(result, tester.GetCenter(candidate));
                if (result.Path.Any(entry => ReferenceEquals(entry.Target, target)))
                {
                    yield return candidate;
                }
            }
        }
    }
}
