using System.Runtime.Versioning;
using Android.App;
using Android.Content.Res;
using Android.OS;
using Android.Views;
using Android.Window;
using Plumix.UI;
using Plumix.Widgets;
using Intent = Android.Content.Intent;
using View = Android.Views.View;
using Widget = Plumix.Widgets.Widget;

namespace Plumix.Android;

// C#-only host infrastructure; no Dart parity source. The prototype's Activity, the role FlutterActivity plays
// in the engine's Android embedding: a full-screen SurfaceView the ImpellerHost renders into, with lifecycle,
// insets, touches and back forwarded to it, the user settings and locales reported, `flutter/platform` answered,
// predictive back (FlutterActivity.setFrameworkHandlesBack, OnBackAnimationCallback) and restoration
// (`flutter/restoration`). An app derives from it, adds [Activity] and returns its root widget; for predictive back
// its manifest sets android:enableOnBackInvokedCallback="true". Launch extras: `--ez perf true` logs startup and
// frame timings (PerfProbe).

/// <summary>Runs a Plumix app in an Android Activity, rendered by Impeller.</summary>
public abstract class PlumixActivity : Activity, ISurfaceHolderCallback
{
    private const string FrameworkRestorationBundleKey = "framework";

    // The engine's RestorationChannel outlives an Activity, like the rest of the process-wide backend.
    private static AndroidRestorationChannel? s_restorationChannel;

    // The Activity the process-wide framework runs in: the last one created.
    private static PlumixActivity? s_current;

    private ImpellerHost? _host;
    private AndroidLifecycleChannel? _lifecycle;
    private AndroidAccessibilityFeatures? _accessibilityFeatures;
    private AndroidPlatformChannel? _platformChannel;
    private AndroidSensitiveContentChannel? _sensitiveContentChannel;
    private AndroidSpellCheckPlugin? _spellCheckPlugin;
    private AndroidProcessTextPlugin? _processTextPlugin;
    private AndroidScribePlugin? _scribePlugin;
    private AndroidMouseCursorPlugin? _mouseCursorPlugin;
    private readonly AndroidBackGesture _backGesture = new();
    private PlumixSurfaceView? _surfaceView;
    private Java.Lang.Object? _backCallback;
    private bool _backCallbackRegistered;

    /// <summary>The app's root widget, created once the backend is installed.</summary>
    protected abstract Widget CreateApp();

    /// <summary>Runs after the app is scheduled to start; the framework's bindings exist.</summary>
    protected virtual void OnAppScheduled()
    {
    }

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        // Android may stop and destroy the previous Activity only after this one runs: it lets go of the framework now.
        s_current?.ReleaseFramework();
        s_current = this;
        PerfProbe.Enabled = Intent?.GetBooleanExtra("perf", false) == true;
        PerfProbe.Mark("activity-create");
        ImpellerHost.InstallBackend(Assets!, GetType().Assembly.GetName().Name!);
        PerfProbe.Mark("backend-installed");
        _host = new ImpellerHost();
        PerfProbe.Mark("host-created");
        _lifecycle = new AndroidLifecycleChannel(_host.LifecycleChanged);
        _platformChannel = new AndroidPlatformChannel(this, SetFrameworkHandlesBack);
        s_restorationChannel ??= new AndroidRestorationChannel(waitForRestorationData: true);
        // An absent bundle is an answer too: it releases WidgetsApp's initial restoration request.
        s_restorationChannel.SetRestorationData(savedInstanceState?.GetByteArray(FrameworkRestorationBundleKey));
        AndroidSystemSettings.Report(this, _host, Resources?.Configuration);

        var surfaceView = new PlumixSurfaceView(this);
        surfaceView.AccessibilityProvider = new PlumixAccessibilityNodeProvider(surfaceView, _host.Accessibility);
        surfaceView.Holder!.AddCallback(this);
        surfaceView.TouchProcessor = _host.TouchProcessor;
        surfaceView.BackGesture = _backGesture;
        surfaceView.SetOnApplyWindowInsetsListener(new InsetsListener(_host));
        SetContentView(surfaceView);
        _surfaceView = surfaceView;
        _sensitiveContentChannel = new AndroidSensitiveContentChannel(surfaceView);
        _spellCheckPlugin = AndroidSpellCheckPlugin.Create(this);
        _processTextPlugin = new AndroidProcessTextPlugin(this);
        _scribePlugin = new AndroidScribePlugin(surfaceView);
        _mouseCursorPlugin = new AndroidMouseCursorPlugin(surfaceView);
        if (OperatingSystem.IsAndroidVersionAtLeast(30))
        {
            Window!.SetDecorFitsSystemWindows(false);
        }
        else
        {
            ConfigureStatusBarForFullscreen(Window!);
        }

        // The engine's app template asks for adjustResize: the keyboard then arrives as a window inset.
        if ((Window!.Attributes!.SoftInputMode & SoftInput.MaskAdjust) == SoftInput.AdjustUnspecified)
        {
            Window.SetSoftInputMode(SoftInput.AdjustResize);
        }

        _host.Run(CreateApp(), Resources!.DisplayMetrics!.Density);
        _accessibilityFeatures = new AndroidAccessibilityFeatures(this, _host.Accessibility);
        if (PerfProbe.Enabled)
        {
            PerfProbe.Start();
        }

        OnAppScheduled();
    }

    protected override void OnSaveInstanceState(Bundle outState)
    {
        outState.PutByteArray(FrameworkRestorationBundleKey, s_restorationChannel?.RestorationData);
        base.OnSaveInstanceState(outState);
    }

    public override void OnConfigurationChanged(Configuration newConfig)
    {
        base.OnConfigurationChanged(newConfig);
        if (_host is not null)
        {
            AndroidSystemSettings.Report(this, _host, newConfig);
        }

        // The bold-text setting changes the configuration's font weight adjustment.
        _accessibilityFeatures?.Report();
    }

    protected override void OnActivityResult(int requestCode, Result resultCode, Intent? data)
    {
        if (_processTextPlugin?.OnActivityResult(requestCode, resultCode, data) != true)
        {
            base.OnActivityResult(requestCode, resultCode, data);
        }
    }

    protected override void OnResume()
    {
        base.OnResume();
        if (_host is null)
        {
            // Another PlumixActivity took the framework over and is gone: start again, from the saved state.
            Recreate();
            return;
        }

        _lifecycle?.AppIsResumed();
    }

    protected override void OnPostResume()
    {
        base.OnPostResume();
        _platformChannel?.UpdateSystemUiOverlays();
    }

    protected override void OnPause()
    {
        _lifecycle?.AppIsInactive();
        base.OnPause();
    }

    protected override void OnStop()
    {
        _lifecycle?.AppIsPaused();
        base.OnStop();
    }

    public override void OnWindowFocusChanged(bool hasFocus)
    {
        base.OnWindowFocusChanged(hasFocus);
        if (hasFocus)
        {
            _lifecycle?.AWindowIsFocused();
        }
        else
        {
            _lifecycle?.NoWindowsAreFocused();
        }
    }

#pragma warning disable CA1422, CS0672, CS0618 // The prototype keeps the pre-predictive back path.
    public override async void OnBackPressed()
    {
        if (_backGesture.IsFromHandledTap(SystemClock.UptimeMillis()))
        {
            return;
        }

        if (_host is null || !await _host.HandleBackAsync())
        {
            Finish();
        }
    }
#pragma warning restore CA1422, CS0672, CS0618

    protected override void OnDestroy()
    {
        ReleaseFramework();
        if (s_current == this)
        {
            s_current = null;
        }

        base.OnDestroy();
    }

    // Leaves the process-wide framework and its platform channels, once.
    private void ReleaseFramework()
    {
        _lifecycle?.AppIsDetached();
        _lifecycle = null;
        _surfaceView?.ReleaseFramework();
        _surfaceView = null;
        _accessibilityFeatures?.Dispose();
        _accessibilityFeatures = null;
        SetFrameworkHandlesBack(false);
        _platformChannel?.Dispose();
        _platformChannel = null;
        _sensitiveContentChannel?.Dispose();
        _sensitiveContentChannel = null;
        _spellCheckPlugin?.Destroy();
        _spellCheckPlugin = null;
        _processTextPlugin?.Dispose();
        _processTextPlugin = null;
        _scribePlugin?.Dispose();
        _scribePlugin = null;
        _mouseCursorPlugin?.Dispose();
        _mouseCursorPlugin = null;
        _host?.Dispose();
        _host = null;
    }

    // FlutterActivity.setFrameworkHandlesBack: the back callback is registered only while the framework has a
    // route to pop, so at the root the system's own back (and its back-to-home animation) applies. Below Android 13,
    // or without the manifest flag, the press arrives through OnBackPressed instead.
    private void SetFrameworkHandlesBack(bool handles)
    {
        if (!OperatingSystem.IsAndroidVersionAtLeast(33))
        {
            return;
        }

        if (handles == _backCallbackRegistered)
        {
            return;
        }

        // One callback for the Activity's lifetime, as in FlutterActivity: Android keeps calling an unregistered one
        // until its gesture animation ends, and a call into a disposed callback kills the process.
        _backCallback ??= OperatingSystem.IsAndroidVersionAtLeast(34)
            ? new BackAnimationCallback(_backGesture)
            : new BackInvokedCallback(_backGesture);
        var callback = (IOnBackInvokedCallback)_backCallback;
        _backCallbackRegistered = handles;
        if (handles)
        {
            OnBackInvokedDispatcher.RegisterOnBackInvokedCallback(IOnBackInvokedDispatcher.PriorityDefault, callback);
        }
        else
        {
            OnBackInvokedDispatcher.UnregisterOnBackInvokedCallback(callback);
        }
    }

    public void SurfaceCreated(ISurfaceHolder holder) => _host?.SurfaceCreated(holder.Surface!);

    public void SurfaceChanged(ISurfaceHolder holder, global::Android.Graphics.Format format, int width, int height) =>
        _host?.SurfaceChanged(width, height);

    public void SurfaceDestroyed(ISurfaceHolder holder) => _host?.SurfaceDestroyed();

    /// <summary>Android 13: a back press commits the framework's back gesture.</summary>
    [SupportedOSPlatform("android33.0")]
    private sealed class BackInvokedCallback(AndroidBackGesture gesture) : Java.Lang.Object, IOnBackInvokedCallback
    {
        public void OnBackInvoked() => gesture.Invoked(SystemClock.UptimeMillis());
    }

    /// <summary>Android 14+: the predictive back gesture's progress goes to the framework.</summary>
    [SupportedOSPlatform("android34.0")]
    private sealed class BackAnimationCallback(AndroidBackGesture gesture) : Java.Lang.Object, IOnBackAnimationCallback
    {
        public void OnBackStarted(BackEvent backEvent) =>
            gesture.Started(ToFrameworkEvent(backEvent), SystemClock.UptimeMillis());

        public void OnBackProgressed(BackEvent backEvent) =>
            gesture.Progressed(ToFrameworkEvent(backEvent));

        public void OnBackCancelled() => gesture.Cancelled();

        public void OnBackInvoked() => gesture.Invoked(SystemClock.UptimeMillis());

        private static PredictiveBackEvent ToFrameworkEvent(BackEvent backEvent) => new(
            progress: backEvent.Progress,
            swipeEdge: backEvent.SwipeEdge == BackEventEdge.Right ? SwipeEdge.Right : SwipeEdge.Left,
            touchOffset: new Offset(backEvent.TouchX, backEvent.TouchY));
    }

    // FlutterActivity.configureStatusBarForFullscreenFlutterExperience, before Android 11: the app lays out
    // behind a translucent status bar and receives the bars as insets.
    private static void ConfigureStatusBarForFullscreen(global::Android.Views.Window window)
    {
        window.AddFlags(WindowManagerFlags.DrawsSystemBarBackgrounds);
#pragma warning disable CA1422, CS0618 // The pre-Android 11 status bar colour and layout flags.
        window.SetStatusBarColor(new global::Android.Graphics.Color(0x40000000));
        window.DecorView.SystemUiVisibility =
            (StatusBarVisibility)(SystemUiFlags.LayoutStable | SystemUiFlags.LayoutFullscreen);
#pragma warning restore CA1422, CS0618
    }

    // FlutterView.onApplyWindowInsets: the system bars as view padding and the keyboard as view insets.
    private sealed class InsetsListener(ImpellerHost host) : Java.Lang.Object, View.IOnApplyWindowInsetsListener
    {
        // FlutterView.guessBottomKeyboardInset: a bottom inset taller than this share of the screen is a keyboard.
        private const double KeyboardHeightRatioHeuristic = 0.18;

        public WindowInsets OnApplyWindowInsets(View view, WindowInsets insets)
        {
            if (OperatingSystem.IsAndroidVersionAtLeast(30))
            {
                global::Android.Graphics.Insets bars = insets.GetInsets(
                    WindowInsets.Type.SystemBars() | WindowInsets.Type.DisplayCutout());
                global::Android.Graphics.Insets ime = insets.GetInsets(WindowInsets.Type.Ime());
                host.InsetsChanged(bars.Left, bars.Top, bars.Right, bars.Bottom, ime.Bottom);
            }
            else
            {
                ReportBeforeAndroid11(view, insets);
            }

            return insets;
        }

#pragma warning disable CA1422, CS0618 // The pre-Android 11 system window insets and visibility flags.
        private void ReportBeforeAndroid11(View view, WindowInsets insets)
        {
            var visibility = (SystemUiFlags)view.WindowSystemUiVisibility;
            bool statusBarVisible = (visibility & SystemUiFlags.Fullscreen) == 0;
            bool navigationBarVisible = (visibility & SystemUiFlags.HideNavigation) == 0;
            (bool zeroLeft, bool zeroRight) = navigationBarVisible ? (false, false) : ShouldZeroSides(view);
            int keyboard = GuessBottomKeyboardInset(view, insets);
            host.InsetsChanged(
                zeroLeft ? 0 : insets.SystemWindowInsetLeft,
                statusBarVisible ? insets.SystemWindowInsetTop : 0,
                zeroRight ? 0 : insets.SystemWindowInsetRight,
                navigationBarVisible && keyboard == 0 ? insets.SystemWindowInsetBottom : 0,
                keyboard);
        }

        private static int GuessBottomKeyboardInset(View view, WindowInsets insets)
        {
            int screenHeight = view.RootView?.Height ?? 0;
            return insets.SystemWindowInsetBottom < screenHeight * KeyboardHeightRatioHeuristic
                ? 0
                : insets.SystemWindowInsetBottom;
        }

        // FlutterView.calculateShouldZeroSides: in landscape the hidden navigation bar's side gets no padding.
        private static (bool Left, bool Right) ShouldZeroSides(View view)
        {
            if (view.Context?.Resources?.Configuration?.Orientation
                != global::Android.Content.Res.Orientation.Landscape)
            {
                return (false, false);
            }

            return view.Display?.Rotation switch
            {
                SurfaceOrientation.Rotation90 => (false, true),
                SurfaceOrientation.Rotation270 => (true, false),
                _ => (true, true),
            };
        }
#pragma warning restore CA1422, CS0618
    }
}
