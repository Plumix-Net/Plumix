using Plumix.Foundation;
using Plumix.UI;

namespace Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/sensitive_content.dart

/// <summary>
/// Data structure used to track the <see cref="SensitiveContent"/> widgets in the widget tree
/// (Dart's <c>_ContentSensitivitySetting</c>).
/// </summary>
internal sealed class ContentSensitivitySetting
{
    /// <summary>The number of widgets that have sensitivity <see cref="ContentSensitivity.Sensitive"/>.</summary>
    private int _sensitiveWidgetCount;

    /// <summary>The number of widgets that have sensitivity <see cref="ContentSensitivity.AutoSensitive"/>.</summary>
    private int _autoSensitiveWidgetCount;

    /// <summary>The number of widgets that have sensitivity <see cref="ContentSensitivity.NotSensitive"/>.</summary>
    private int _notSensitiveWidgetCount;

    /// <summary>
    /// Returns true if this class is currently tracking at least one <see cref="SensitiveContent"/> widget.
    /// </summary>
    public bool HasWidgets =>
        Math.Max(0, _sensitiveWidgetCount)
        + Math.Max(0, _autoSensitiveWidgetCount)
        + Math.Max(0, _notSensitiveWidgetCount)
        > 0;

    /// <summary>
    /// Returns the highest prioritized <see cref="ContentSensitivity"/> of the <see cref="SensitiveContent"/>
    /// widgets that this setting tracks.
    /// </summary>
    public ContentSensitivity? ContentSensitivityBasedOnWidgetCounts
    {
        get
        {
            if (_sensitiveWidgetCount > 0)
            {
                return ContentSensitivity.Sensitive;
            }

            if (_autoSensitiveWidgetCount > 0)
            {
                return ContentSensitivity.AutoSensitive;
            }

            if (_notSensitiveWidgetCount > 0)
            {
                return ContentSensitivity.NotSensitive;
            }

            return null;
        }
    }

    /// <summary>
    /// Increases the count of <see cref="SensitiveContent"/> widgets with <paramref name="sensitivity"/> set.
    /// </summary>
    public void AddWidgetWithContentSensitivity(ContentSensitivity sensitivity)
    {
        switch (sensitivity)
        {
            case ContentSensitivity.Sensitive:
                _sensitiveWidgetCount++;
                break;
            case ContentSensitivity.AutoSensitive:
                _autoSensitiveWidgetCount++;
                break;
            case ContentSensitivity.NotSensitive:
                _notSensitiveWidgetCount++;
                break;
            default:
                ReportUnknownContentSensitivityDetected(sensitivity);
                break;
        }
    }

    /// <summary>
    /// Decreases the count of <see cref="SensitiveContent"/> widgets with <paramref name="sensitivity"/> set.
    /// </summary>
    public void RemoveWidgetWithContentSensitivity(ContentSensitivity sensitivity)
    {
        switch (sensitivity)
        {
            case ContentSensitivity.Sensitive:
                _sensitiveWidgetCount--;
                DebugAssertions.Assert(
                    _sensitiveWidgetCount >= 0,
                    GetNegativeWidgetCountErrorMessage(sensitivity, _sensitiveWidgetCount));
                break;
            case ContentSensitivity.AutoSensitive:
                _autoSensitiveWidgetCount--;
                DebugAssertions.Assert(
                    _autoSensitiveWidgetCount >= 0,
                    GetNegativeWidgetCountErrorMessage(sensitivity, _autoSensitiveWidgetCount));
                break;
            case ContentSensitivity.NotSensitive:
                _notSensitiveWidgetCount--;
                DebugAssertions.Assert(
                    _notSensitiveWidgetCount >= 0,
                    GetNegativeWidgetCountErrorMessage(sensitivity, _notSensitiveWidgetCount));
                break;
            default:
                ReportUnknownContentSensitivityDetected(sensitivity);
                break;
        }
    }

    private static string GetNegativeWidgetCountErrorMessage(ContentSensitivity sensitivity, int count) =>
        $"A negative amount ({count}) of {sensitivity} SensitiveContent widgets have been detected, which is not "
        + "expected. Please file an issue.";

    private static void ReportUnknownContentSensitivityDetected(ContentSensitivity sensitivity)
    {
        FlutterError.ReportError(new FlutterErrorDetails(
            exception: new FlutterError(
                $"SensitiveContent widgets with ContentSensitivity {sensitivity} is unsupported by "
                + "_ContentSensitivitySetting"),
            library: "widget library",
            stack: Environment.StackTrace));
    }
}

/// <summary>
/// Host of the current content sensitivity for the widget tree that contains some number
/// <see cref="SensitiveContent"/> widgets.
/// </summary>
/// <remarks>Dart marks this class <c>@visibleForTesting</c>.</remarks>
internal sealed class SensitiveContentHost
{
    private readonly ContentSensitivitySetting _contentSensitivitySetting = new();
    private readonly SensitiveContentService _sensitiveContentService = new();
    private bool? _contentSensitivityIsSupported;
    private ContentSensitivity? _fallbackContentSensitivitySetting;

    private SensitiveContentHost()
    {
    }

    /// <summary><see cref="SensitiveContentHost"/> instance for the widget tree.</summary>
    public static SensitiveContentHost Instance { get; private set; } = new();

    /// <summary>Returns the current content sensitivity as tracked by the registered widgets.</summary>
    public ContentSensitivity? CalculatedContentSensitivity =>
        _contentSensitivitySetting.ContentSensitivityBasedOnWidgetCounts;

    /// <summary>C#-only: each Dart test file starts with a new host, since it runs in its own isolate.</summary>
    internal static void DebugReset() => Instance = new SensitiveContentHost();

    /// <summary>
    /// Registers a <see cref="SensitiveContent"/> widget that will help determine the
    /// <see cref="ContentSensitivity"/> for the widget tree.
    /// </summary>
    public static Task Register(ContentSensitivity desiredSensitivity) =>
        Instance.RegisterSensitivity(desiredSensitivity);

    /// <summary>
    /// Unregisters a <see cref="SensitiveContent"/> widget from the tracking of the content sensitivity of the widget
    /// tree.
    /// </summary>
    public static Task Unregister(ContentSensitivity widgetSensitivity) =>
        Instance.UnregisterSensitivity(widgetSensitivity);

    private async Task RegisterSensitivity(ContentSensitivity desiredSensitivity)
    {
        try
        {
            _contentSensitivityIsSupported ??= await _sensitiveContentService.IsSupported();
        }
        catch (PlatformException e)
        {
            _contentSensitivityIsSupported = false;
            ReportError(
                "Call to check if setting content sensitivity is supported on the current platform failed "
                + $"unexpectedly, so it is assumed to be unsupported: {e}}}",
                e.Stacktrace);
        }

        if (_contentSensitivityIsSupported != true)
        {
            // Setting content sensitivity is not supported on this device.
            return;
        }

        // When the first `SensitiveContent` widget is registered, determine the content sensitivity
        // we should fallback to if/when no `SensitiveContent` widgets remain in the tree.
        // For Android API 35, this will be auto sensitive if it is otherwise unset by the developer.
        if (_fallbackContentSensitivitySetting is null)
        {
            try
            {
                _fallbackContentSensitivitySetting = await _sensitiveContentService.GetContentSensitivity();
            }
            catch (NotSupportedException e)
            {
                // Unknown ContentSensitivity detected; fallback to not sensitive mode since we
                // cannot determine the desired behavior of the current mode and log error to user.
                _fallbackContentSensitivitySetting = ContentSensitivity.NotSensitive;
                ReportError(
                    $"Unknown content sensitivity set in the Android embedding or by default: {e.Message}}}",
                    e.StackTrace);
            }
        }

        // Check current calculated content sensitivity (or the fallback if it has not been set yet).
        // If this sensitivity is different from the one that accounts for the newly registered
        // desiredSensitivity, then update the sensitivity on the platform side.
        ContentSensitivity? contentSensitivityBasedOnWidgetCountsBeforeRegister =
            _contentSensitivitySetting.ContentSensitivityBasedOnWidgetCounts ?? _fallbackContentSensitivitySetting;

        // Update content sensitivity setting to account for adding the desiredSensitivity SensitiveContent
        // widget to the tree.
        _contentSensitivitySetting.AddWidgetWithContentSensitivity(desiredSensitivity);

        // Verify that desiredSensitivity should be set in order for sensitive
        // content to remain obscured.
        if (contentSensitivityBasedOnWidgetCountsBeforeRegister
            == _contentSensitivitySetting.ContentSensitivityBasedOnWidgetCounts)
        {
            return;
        }

        // Set content sensitivity as desiredSensitivity.
        try
        {
            await _sensitiveContentService.SetContentSensitivity(
                _contentSensitivitySetting.ContentSensitivityBasedOnWidgetCounts!.Value);
        }
        catch (PlatformException e)
        {
            ReportError($"Attempt to set {desiredSensitivity} sensitivity failed: {e}}}", e.Stacktrace);
        }
    }

    private async Task UnregisterSensitivity(ContentSensitivity widgetSensitivity)
    {
        if (_contentSensitivityIsSupported != true)
        {
            // Setting content sensitivity is not supported on this device or register
            // was not called before unregister.
            return;
        }

        // Check current calculated content sensitivity. Use this to determine whether or not
        // a new content sensitivity needs to be set based on which sensitivity needs to be
        // restored to accurately reflect the SensitiveContent widgets in the tree.
        ContentSensitivity contentSensitivityBasedOnWidgetCountsBeforeUnregister =
            _contentSensitivitySetting.ContentSensitivityBasedOnWidgetCounts!.Value;

        // Update the content sensitivity setting to account for removing a SensitiveContent
        // widget with sensitivity widgetSensitivity from the tree.
        _contentSensitivitySetting.RemoveWidgetWithContentSensitivity(widgetSensitivity);

        ContentSensitivity contentSensitivityToRestore;
        if (!_contentSensitivitySetting.HasWidgets)
        {
            // Restore fallback content sensitivity setting if there are no more SensitiveContent
            // widgets in the tree.
            contentSensitivityToRestore = _fallbackContentSensitivitySetting!.Value;
        }
        else
        {
            // Determine if another sensitivity needs to be restored. The value is always set as long
            // as there are still SensitiveContent widgets in the tree.
            contentSensitivityToRestore = _contentSensitivitySetting.ContentSensitivityBasedOnWidgetCounts!.Value;
        }

        if (contentSensitivityToRestore == contentSensitivityBasedOnWidgetCountsBeforeUnregister)
        {
            return;
        }

        // Set content sensitivity as contentSensitivityToRestore.
        try
        {
            await _sensitiveContentService.SetContentSensitivity(contentSensitivityToRestore);
        }
        catch (PlatformException e)
        {
            ReportError(
                $"Attempted to set {_fallbackContentSensitivitySetting} sensitivity failed: {e}}}",
                e.Stacktrace);
        }
    }

    private static void ReportError(string message, string? stack)
    {
        FlutterError.ReportError(new FlutterErrorDetails(
            exception: new FlutterError(message),
            library: "widget library",
            stack: stack ?? Environment.StackTrace));
    }
}

/// <summary>Widget to set the <see cref="ContentSensitivity"/> of content in the widget tree.</summary>
/// <remarks>
/// <para>
/// The <see cref="Sensitivity"/> of the widget in conjunction with the other <see cref="SensitiveContent"/> widgets in
/// the tree will determine whether or not the screen will be obscured during media projection, e.g. screen sharing.
/// See <see cref="ContentSensitivity"/> for the priorities.
/// </para>
/// <para>
/// Currently, this widget is only supported on Android API 35+. On all lower Android versions and non-Android
/// platforms, this does nothing; the screen will never be obscured regardless of the <see cref="Sensitivity"/> set. To
/// programmatically check if a device supports this widget, call <see cref="SensitiveContentService.IsSupported"/>.
/// </para>
/// <para>
/// It is possible for a frame to be projected before the screen is updated to match the widget's sensitivity,
/// potentially revealing sensitive information during that frame, for example when a route with a zero transition
/// duration replaces a page without <see cref="SensitiveContent"/>.
/// </para>
/// </remarks>
public class SensitiveContent : StatefulWidget
{
    /// <summary>Creates a <see cref="SensitiveContent"/> widget.</summary>
    public SensitiveContent(ContentSensitivity sensitivity, Widget child, Key? key = null) : base(key)
    {
        Sensitivity = sensitivity;
        Child = child;
    }

    /// <summary>
    /// The sensitivity that the <see cref="SensitiveContent"/> widget should sets for the Android native <c>View</c>
    /// hosting the widget tree.
    /// </summary>
    public ContentSensitivity Sensitivity { get; }

    /// <summary>The child widget of this <see cref="SensitiveContent"/>.</summary>
    /// <remarks>
    /// If the <see cref="Sensitivity"/> is set to <see cref="ContentSensitivity.Sensitive"/>, then the entire screen
    /// will be obscured when the screen is projected irrespective to the parent/child widgets.
    /// </remarks>
    public Widget Child { get; }

    public override State CreateState() => new SensitiveContentState();

    private sealed class SensitiveContentState : State<SensitiveContent>
    {
        private Task<object?> _sensitiveContentRegistrationFuture = Task.FromResult<object?>(null);

        public override void InitState()
        {
            base.InitState();
            _sensitiveContentRegistrationFuture = RegisterWidget(Widget.Sensitivity);
        }

        public override void Dispose()
        {
            ContentSensitivity sensitivity = Widget.Sensitivity;
            EventLoop.RunAsync(() => UnregisterWidget(sensitivity));
            base.Dispose();
        }

        public override void DidUpdateWidget(SensitiveContent oldWidget)
        {
            base.DidUpdateWidget(oldWidget);

            if (Widget.Sensitivity == oldWidget.Sensitivity)
            {
                return;
            }

            // Re-register SensitiveContent widget if the sensitivity changed.
            _sensitiveContentRegistrationFuture = ReregisterWidget(oldWidget.Sensitivity, Widget.Sensitivity);
        }

        public override Widget Build(BuildContext context)
        {
            return new FutureBuilder<object?>(
                future: _sensitiveContentRegistrationFuture,
                builder: (_, snapshot) =>
                    snapshot.ConnectionState == ConnectionState.Done ? Widget.Child : SizedBox.Shrink());
        }

        private static async Task<object?> RegisterWidget(ContentSensitivity sensitivity)
        {
            await SensitiveContentHost.Register(sensitivity);
            return null;
        }

        private static async Task UnregisterWidget(ContentSensitivity sensitivity)
        {
            try
            {
                await SensitiveContentHost.Unregister(sensitivity);
            }
            catch (Exception exception)
            {
                FlutterError.ReportError(new FlutterErrorDetails(
                    exception: exception,
                    stack: exception.StackTrace,
                    library: "widgets library",
                    context: new ErrorDescription("while unregistering sensitive content")));
            }
        }

        private static async Task<object?> ReregisterWidget(
            ContentSensitivity oldSensitivity,
            ContentSensitivity newSensitivity)
        {
            await SensitiveContentHost.Register(newSensitivity);
            await SensitiveContentHost.Unregister(oldSensitivity);
            return null;
        }
    }
}
