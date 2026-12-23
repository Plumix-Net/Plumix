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

// Dart parity source: flutter/packages/flutter/test/widgets/binding_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class BindingUpstreamDartParityTests : UpstreamDartTestBase
{
    private static void SetAppLifeCycleState(AppLifecycleState state)
    {
        ByteData? message = new StringCodec().EncodeMessage($"AppLifecycleState.{Diagnostics.EnumName(state)}");
        ServicesBinding.Instance.DefaultBinaryMessenger.HandlePlatformMessage(
            "flutter/lifecycle",
            message,
            _ => { });
    }

    [Fact(DisplayName = "handleLifecycleStateChanged callback")]
    public void HandleLifecycleStateChangedCallback()
    {
        using FrameworkDartTester tester = CreateTester();
        var observer = new AppLifecycleStateObserver();
        WidgetsBinding.Instance.AddObserver(observer);

        SetAppLifeCycleState(AppLifecycleState.Paused);
        Assert.Equal((AppLifecycleState[])[AppLifecycleState.Paused], observer.AccumulatedStates);

        observer.AccumulatedStates.Clear();
        SetAppLifeCycleState(AppLifecycleState.Resumed);
        Assert.Equal(
            (AppLifecycleState[])[AppLifecycleState.Hidden, AppLifecycleState.Inactive, AppLifecycleState.Resumed],
            observer.AccumulatedStates);

        observer.AccumulatedStates.Clear();
        SetAppLifeCycleState(AppLifecycleState.Paused);
        Assert.Equal(
            (AppLifecycleState[])[AppLifecycleState.Inactive, AppLifecycleState.Hidden, AppLifecycleState.Paused],
            observer.AccumulatedStates);

        observer.AccumulatedStates.Clear();
        SetAppLifeCycleState(AppLifecycleState.Inactive);
        Assert.Equal(
            (AppLifecycleState[])[AppLifecycleState.Hidden, AppLifecycleState.Inactive],
            observer.AccumulatedStates);

        observer.AccumulatedStates.Clear();
        SetAppLifeCycleState(AppLifecycleState.Hidden);
        Assert.Equal((AppLifecycleState[])[AppLifecycleState.Hidden], observer.AccumulatedStates);

        observer.AccumulatedStates.Clear();
        SetAppLifeCycleState(AppLifecycleState.Paused);
        Assert.Equal((AppLifecycleState[])[AppLifecycleState.Paused], observer.AccumulatedStates);

        observer.AccumulatedStates.Clear();
        SetAppLifeCycleState(AppLifecycleState.Detached);
        Assert.Equal((AppLifecycleState[])[AppLifecycleState.Detached], observer.AccumulatedStates);

        observer.AccumulatedStates.Clear();
        SetAppLifeCycleState(AppLifecycleState.Resumed);
        Assert.Equal((AppLifecycleState[])[AppLifecycleState.Resumed], observer.AccumulatedStates);

        observer.AccumulatedStates.Clear();
        SetAppLifeCycleState(AppLifecycleState.Detached);
        Assert.Equal(
            (AppLifecycleState[])
            [
                AppLifecycleState.Inactive,
                AppLifecycleState.Hidden,
                AppLifecycleState.Paused,
                AppLifecycleState.Detached,
            ],
            observer.AccumulatedStates);
        WidgetsBinding.Instance.RemoveObserver(observer);
    }

    [Fact(DisplayName = "Application lifecycle affects frame scheduling")]
    public void ApplicationLifecycleAffectsFrameScheduling()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.False(tester.Binding.HasScheduledFrame);

        SetAppLifeCycleState(AppLifecycleState.Paused);
        Assert.False(tester.Binding.HasScheduledFrame);

        SetAppLifeCycleState(AppLifecycleState.Resumed);
        Assert.True(tester.Binding.HasScheduledFrame);
        tester.Pump();
        Assert.False(tester.Binding.HasScheduledFrame);

        SetAppLifeCycleState(AppLifecycleState.Inactive);
        Assert.False(tester.Binding.HasScheduledFrame);

        SetAppLifeCycleState(AppLifecycleState.Paused);
        Assert.False(tester.Binding.HasScheduledFrame);

        SetAppLifeCycleState(AppLifecycleState.Detached);
        Assert.False(tester.Binding.HasScheduledFrame);

        SetAppLifeCycleState(AppLifecycleState.Inactive);
        Assert.True(tester.Binding.HasScheduledFrame);
        tester.Pump();
        Assert.False(tester.Binding.HasScheduledFrame);

        SetAppLifeCycleState(AppLifecycleState.Paused);
        Assert.False(tester.Binding.HasScheduledFrame);

        tester.Binding.ScheduleFrame();
        Assert.False(tester.Binding.HasScheduledFrame);

        SchedulerBinding.Instance.ScheduleForcedFrame();
        Assert.True(tester.Binding.HasScheduledFrame);
        tester.Pump();

        int frameCount = 0;
        SchedulerBinding.Instance.AddPostFrameCallback(duration => frameCount += 1);
        Assert.False(tester.Binding.HasScheduledFrame);
        tester.Pump(TimeSpan.FromMilliseconds(1));
        Assert.False(tester.Binding.HasScheduledFrame);
        Assert.Equal(0, frameCount);

        // flutter_test's scheduleWarmUpFrame draws the frame at once.
        SchedulerBinding.Instance.HandleBeginFrame(null);
        SchedulerBinding.Instance.HandleDrawFrame();
        Assert.False(tester.Binding.HasScheduledFrame);
        Assert.Equal(1, frameCount);

        // Get the tester back to a resumed state for subsequent tests.
        SetAppLifeCycleState(AppLifecycleState.Resumed);
        Assert.True(tester.Binding.HasScheduledFrame);
        tester.Pump();
    }

    [Fact(DisplayName = "resetInternalState resets lifecycleState and framesEnabled to initial state")]
    public void ResetInternalStateResetsLifecycleStateAndFramesEnabledToInitialState()
    {
        using FrameworkDartTester tester = CreateTester();
        // Initial state
        Assert.Null(SchedulerBinding.Instance.LifecycleState);
        Assert.True(SchedulerBinding.Instance.FramesEnabled);

        SchedulerBinding.Instance.HandleAppLifecycleStateChanged(AppLifecycleState.Paused);
        Assert.Equal(AppLifecycleState.Paused, SchedulerBinding.Instance.LifecycleState);
        Assert.False(SchedulerBinding.Instance.FramesEnabled);

        SchedulerBinding.Instance.ResetInternalState();

        Assert.Null(SchedulerBinding.Instance.LifecycleState);
        Assert.True(SchedulerBinding.Instance.FramesEnabled);
    }

    [DebugOnlyFact(DisplayName = "WidgetsBindingObserver callbacks handle exceptions gracefully didRequestAppExit")]
    public void DidRequestAppExit()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> log = [];
        List<FlutterErrorDetails> errors = [];
        FlutterExceptionHandler? oldHandler = FlutterError.OnError;
        FlutterError.OnError = details => errors.Add(details);
        AddTearDown(() => FlutterError.OnError = oldHandler);

        var throwingObserver = new ThrowingObserver();
        var loggingObserver = new LoggingObserver(log);
        WidgetsBinding.Instance.AddObserver(throwingObserver);
        WidgetsBinding.Instance.AddObserver(loggingObserver);
        AddTearDown(() =>
        {
            WidgetsBinding.Instance.RemoveObserver(throwingObserver);
            WidgetsBinding.Instance.RemoveObserver(loggingObserver);
        });

        Await(WidgetsBinding.Instance.HandleRequestAppExit());
        Assert.Contains("didRequestAppExit", log);
        Assert.Equal(1, errors.Count);
    }

    private sealed class AppLifecycleStateObserver : WidgetsBindingObserver
    {
        public List<AppLifecycleState> AccumulatedStates { get; set; } = [];

        public void DidChangeAppLifecycleState(AppLifecycleState state)
        {
            AccumulatedStates.Add(state);
        }
    }

    private sealed class ThrowingObserver : WidgetsBindingObserver
    {
        public Task<AppExitResponse> DidRequestAppExit()
        {
            throw new Exception("Intentional test exception from observer");
        }

        public void DidChangeMetrics()
        {
            throw new Exception("Intentional test exception from observer");
        }

        public void DidChangeTextScaleFactor()
        {
            throw new Exception("Intentional test exception from observer");
        }

        public void DidChangePlatformBrightness()
        {
            throw new Exception("Intentional test exception from observer");
        }

        public void DidChangeAccessibilityFeatures()
        {
            throw new Exception("Intentional test exception from observer");
        }

        public void DidChangeLocales(List<Locale>? locales)
        {
            throw new Exception("Intentional test exception from observer");
        }

        public bool DidPopRoute()
        {
            throw new Exception("Intentional test exception from observer");
        }

        public bool HandleStartBackGesture(PredictiveBackEvent backEvent)
        {
            throw new Exception("Intentional test exception from observer");
        }

        public void HandleUpdateBackGestureProgress(PredictiveBackEvent backEvent)
        {
            throw new Exception("Intentional test exception from observer");
        }

        public void HandleCommitBackGesture()
        {
            throw new Exception("Intentional test exception from observer");
        }

        public void HandleCancelBackGesture()
        {
            throw new Exception("Intentional test exception from observer");
        }

        public bool DidPushRouteInformation(RouteInformation routeInformation)
        {
            throw new Exception("Intentional test exception from observer");
        }

        public void DidChangeAppLifecycleState(AppLifecycleState state)
        {
            throw new Exception("Intentional test exception from observer");
        }

        public void DidChangeViewFocus(ViewFocusEvent @event)
        {
            throw new Exception("Intentional test exception from observer");
        }

        public void DidHaveMemoryPressure()
        {
            throw new Exception("Intentional test exception from observer");
        }
    }

    private sealed class LoggingObserver : WidgetsBindingObserver
    {
        public List<string> Log { get; }

        public LoggingObserver(List<string> log)
        {
            Log = log;
        }

        public void DidChangeAppLifecycleState(AppLifecycleState state)
        {
            Log.Add("didChangeAppLifecycleState");
        }

        public void DidChangeMetrics()
        {
            Log.Add("didChangeMetrics");
        }

        public bool DidPopRoute()
        {
            Log.Add("didPopRoute");
            return false;
        }

        public Task<AppExitResponse> DidRequestAppExit()
        {
            Log.Add("didRequestAppExit");
            return Task.FromResult<AppExitResponse>(AppExitResponse.Exit);
        }

        public void DidChangeTextScaleFactor()
        {
            Log.Add("didChangeTextScaleFactor");
        }

        public void DidChangePlatformBrightness()
        {
            Log.Add("didChangePlatformBrightness");
        }

        public void DidChangeAccessibilityFeatures()
        {
            Log.Add("didChangeAccessibilityFeatures");
        }

        public void DidChangeLocales(List<Locale>? locales)
        {
            Log.Add("didChangeLocales");
        }

        public bool HandleStartBackGesture(PredictiveBackEvent backEvent)
        {
            Log.Add("handleStartBackGesture");
            return true;
        }

        public void HandleUpdateBackGestureProgress(PredictiveBackEvent backEvent)
        {
            Log.Add("handleUpdateBackGestureProgress");
        }

        public void HandleCommitBackGesture()
        {
            Log.Add("handleCommitBackGesture");
        }

        public void HandleCancelBackGesture()
        {
            Log.Add("handleCancelBackGesture");
        }

        public Task<bool> DidPushRouteInformation(RouteInformation routeInformation)
        {
            Log.Add("didPushRouteInformation");
            return Task.FromResult<bool>(false);
        }

        public void DidChangeViewFocus(ViewFocusEvent @event)
        {
            Log.Add("didChangeViewFocus");
        }

        public void DidHaveMemoryPressure()
        {
            Log.Add("didHaveMemoryPressure");
        }
    }
}
