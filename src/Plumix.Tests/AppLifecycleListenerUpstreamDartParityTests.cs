using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/app_lifecycle_listener_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class AppLifecycleListenerUpstreamDartParityTests
{
    private AppLifecycleListener? _listener;

    private static void SetAppLifeCycleState(AppLifecycleState state)
    {
        ByteData? message = new StringCodec().EncodeMessage($"AppLifecycleState.{state.ToString().ToLowerInvariant()}");
        WidgetsTestUtils.HandlePlatformMessage("flutter/lifecycle", message, _ => { });
    }

    private static void SendAppExitRequest()
    {
        ByteData message = new JsonMethodCodec().EncodeMethodCall(new MethodCall("System.requestAppExit"));
        WidgetsTestUtils.HandlePlatformMessage("flutter/platform", message, _ => { });
    }

    private void SetUp()
    {
        WidgetsFlutterBinding.EnsureInitialized();
        // Reset the state to detached. Going to paused first makes it a valid
        // transition from any state, since the intermediate transitions will be
        // generated.
        SetAppLifeCycleState(AppLifecycleState.Paused);
        SetAppLifeCycleState(AppLifecycleState.Detached);
    }

    private void TearDown()
    {
        _listener?.Dispose();
        _listener = null;
        Assert.True(TestAppLifecycleListener.RegisterCount == 0);
    }

    [DebugOnlyFact(DisplayName = "Default Diagnostics")]
    public void DefaultDiagnostics()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _listener = new TestAppLifecycleListener(binding: WidgetsBinding.Instance);
        Assert.Equal(
            "TestAppLifecycleListener#00000(binding: <WidgetsFlutterBinding>)",
            FrameworkDartTester.IgnoringHashCodes(_listener!.ToString()!));
    }

    [DebugOnlyFact(DisplayName = "Diagnostics")]
    public void Diagnostics()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        AppExitResponse HandleExitRequested()
        {
            return AppExitResponse.Cancel;
        }

        _listener = new TestAppLifecycleListener(
            binding: WidgetsBinding.Instance,
            onExitRequested: () => Task.FromResult(HandleExitRequested()),
            onStateChange: _ => { });
        Assert.Equal(
            "TestAppLifecycleListener#00000(binding: <WidgetsFlutterBinding>, onStateChange, "
                + "onExitRequested)",
            FrameworkDartTester.IgnoringHashCodes(_listener!.ToString()!));
    }

    [Fact(DisplayName = "listens to AppLifecycleState")]
    public void ListensToAppLifecycleState()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        List<AppLifecycleState> states = [WidgetsBinding.Instance.LifecycleState!.Value];
        void StateChange(AppLifecycleState state)
        {
            states.Add(state);
        }

        _listener = new TestAppLifecycleListener(binding: WidgetsBinding.Instance, onStateChange: StateChange);
        Assert.Equal((AppLifecycleState[])[AppLifecycleState.Detached], states);
        SetAppLifeCycleState(AppLifecycleState.Inactive);
        // "resumed" is generated.
        Assert.Equal(
            (AppLifecycleState[])[AppLifecycleState.Detached, AppLifecycleState.Resumed, AppLifecycleState.Inactive],
            states);
        SetAppLifeCycleState(AppLifecycleState.Resumed);
        Assert.Equal(
            (AppLifecycleState[])
            [
                AppLifecycleState.Detached,
                AppLifecycleState.Resumed,
                AppLifecycleState.Inactive,
                AppLifecycleState.Resumed,
            ],
            states);
    }

    [Fact(DisplayName = "Triggers correct state transition callbacks")]
    public void TriggersCorrectStateTransitionCallbacks()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        List<string> transitions = [];
        _listener = new TestAppLifecycleListener(
            binding: WidgetsBinding.Instance,
            onDetach: () => transitions.Add("detach"),
            onHide: () => transitions.Add("hide"),
            onInactive: () => transitions.Add("inactive"),
            onPause: () => transitions.Add("pause"),
            onRestart: () => transitions.Add("restart"),
            onResume: () => transitions.Add("resume"),
            onShow: () => transitions.Add("show"));

        // Try "standard" sequence
        SetAppLifeCycleState(AppLifecycleState.Resumed);
        Assert.Equal((string[])["resume"], transitions);
        SetAppLifeCycleState(AppLifecycleState.Inactive);
        Assert.Equal((string[])["resume", "inactive"], transitions);
        SetAppLifeCycleState(AppLifecycleState.Hidden);
        Assert.Equal((string[])["resume", "inactive", "hide"], transitions);
        SetAppLifeCycleState(AppLifecycleState.Paused);
        Assert.Equal((string[])["resume", "inactive", "hide", "pause"], transitions);

        // Go back to resume
        transitions.Clear();
        SetAppLifeCycleState(AppLifecycleState.Hidden);
        Assert.Equal((string[])["restart"], transitions);
        SetAppLifeCycleState(AppLifecycleState.Inactive);
        Assert.Equal((string[])["restart", "show"], transitions);
        SetAppLifeCycleState(AppLifecycleState.Resumed);
        Assert.Equal((string[])["restart", "show", "resume"], transitions);

        // Generates intermediate states from lower to higher lifecycle states.
        transitions.Clear();
        SetAppLifeCycleState(AppLifecycleState.Paused);
        Assert.Equal((string[])["inactive", "hide", "pause"], transitions);

        // Wraps around from pause to detach.
        SetAppLifeCycleState(AppLifecycleState.Detached);
        Assert.Equal((string[])["inactive", "hide", "pause", "detach"], transitions);
        SetAppLifeCycleState(AppLifecycleState.Resumed);
        Assert.Equal((string[])["inactive", "hide", "pause", "detach", "resume"], transitions);
        SetAppLifeCycleState(AppLifecycleState.Paused);
        Assert.Equal(
            (string[])["inactive", "hide", "pause", "detach", "resume", "inactive", "hide", "pause"],
            transitions);

        // Generates intermediate states from higher to lower lifecycle states.
        transitions.Clear();
        SetAppLifeCycleState(AppLifecycleState.Resumed);
        Assert.Equal((string[])["restart", "show", "resume"], transitions);

        // Go to detached
        transitions.Clear();
        SetAppLifeCycleState(AppLifecycleState.Detached);
        Assert.Equal((string[])["inactive", "hide", "pause", "detach"], transitions);
    }

    [Fact(DisplayName = "Receives exit requests")]
    public void ReceivesExitRequests()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        bool exitRequested = false;
        AppExitResponse HandleExitRequested()
        {
            exitRequested = true;
            return AppExitResponse.Cancel;
        }

        _listener = new TestAppLifecycleListener(
            binding: WidgetsBinding.Instance,
            onExitRequested: () => Task.FromResult(HandleExitRequested()));
        SendAppExitRequest();
        Assert.True(exitRequested);
    }

    private sealed class TestAppLifecycleListener : AppLifecycleListener
    {
        public static int RegisterCount { get; set; } = 0;

        public TestAppLifecycleListener(
            WidgetsBinding? binding = null,
            Action? onResume = null,
            Action? onInactive = null,
            Action? onHide = null,
            Action? onShow = null,
            Action? onPause = null,
            Action? onRestart = null,
            Action? onDetach = null,
            AppExitRequestCallback? onExitRequested = null,
            Action<AppLifecycleState>? onStateChange = null) : base(binding: binding, onResume: onResume,
                onInactive: onInactive, onHide: onHide, onShow: onShow, onPause: onPause, onRestart: onRestart,
                    onDetach: onDetach, onExitRequested: onExitRequested, onStateChange: onStateChange)
        {
            RegisterCount += 1;
        }

        public override void Dispose()
        {
            base.Dispose();
            RegisterCount -= 1;
        }
    }
}
