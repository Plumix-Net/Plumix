// Dart parity source: flutter/packages/flutter/lib/src/services/sensitive_content.dart

namespace Plumix.UI;

/// <summary>The possible values for a widget tree's content sensitivity.</summary>
/// <remarks>
/// <para>
/// The levels are set via the <c>SensitiveContent</c> widget. <see cref="Sensitive"/> has the highest priority: it
/// keeps the tree marked sensitive even if there are other <c>SensitiveContent</c> widgets in the tree.
/// <see cref="AutoSensitive"/> comes second and <see cref="NotSensitive"/> last.
/// </para>
/// <para>
/// Without <c>SensitiveContent</c> widgets in the tree the default setting queried from the embedding is used; Android
/// uses <see cref="AutoSensitive"/> unless the app sets another one natively.
/// </para>
/// <para>
/// Dart's private <c>_unknown</c> value (index 3) is <see cref="SensitiveContentService.UnknownContentSensitivity"/>.
/// </para>
/// </remarks>
public enum ContentSensitivity
{
    /// <summary>Content sensitivity is auto-detected by the native platform.</summary>
    /// <remarks>
    /// The window is only marked as sensitive if other <c>SensitiveContent</c> widgets with the
    /// <see cref="Sensitive"/> level are present in the widget tree. As of API 35 Android cannot determine whether
    /// the view contains sensitive content, and thus never obscures the screen in this mode.
    /// </remarks>
    AutoSensitive,

    /// <summary>
    /// The widget tree contains sensitive content: the window is marked as sensitive during an active media
    /// projection session.
    /// </summary>
    Sensitive,

    /// <summary>The widget tree does not contain sensitive content.</summary>
    /// <remarks>
    /// The window is only marked as sensitive if other <c>SensitiveContent</c> widgets with the
    /// <see cref="Sensitive"/> level are present in the widget tree.
    /// </remarks>
    NotSensitive,
}

/// <summary>
/// Service for setting the content sensitivity of the native app window (Android <c>View</c>) that contains the app's
/// widget tree.
/// </summary>
/// <remarks>This service is only currently supported on Android API 35+.</remarks>
public class SensitiveContentService
{
    /// <summary>
    /// Dart's private <c>ContentSensitivity._unknown</c>: the window has a content sensitivity the framework does not
    /// recognize.
    /// </summary>
    internal const ContentSensitivity UnknownContentSensitivity = (ContentSensitivity)3;

    /// <summary>
    /// Creates service to set content sensitivity of an app window (Android <c>View</c>) via communication over the
    /// sensitive content <see cref="MethodChannel"/>.
    /// </summary>
    public SensitiveContentService()
    {
        SensitiveContentChannel = SystemChannels.SensitiveContent;
    }

    /// <summary>
    /// The channel used to communicate with the shell side to get and set the content sensitivity of an app window
    /// (Android <c>View</c>).
    /// </summary>
    public MethodChannel SensitiveContentChannel { get; set; }

    /// <summary>
    /// Sets content sensitivity level of the app window (Android <c>View</c>) that contains the app's widget tree to
    /// the level specified by <paramref name="contentSensitivity"/> via a call to the native embedder.
    /// </summary>
    public async Task SetContentSensitivity(ContentSensitivity contentSensitivity)
    {
        await SensitiveContentChannel.InvokeMethod<object>(
            "SensitiveContent.setContentSensitivity",
            (int)contentSensitivity);
    }

    /// <summary>
    /// Gets content sensitivity level of the app window (Android <c>View</c>) that contains the app's widget tree.
    /// </summary>
    public async Task<ContentSensitivity> GetContentSensitivity()
    {
        int? result = await SensitiveContentChannel.InvokeMethod<int?>("SensitiveContent.getContentSensitivity");

        var contentSensitivity = (ContentSensitivity)result!.Value;
        if (contentSensitivity == UnknownContentSensitivity)
        {
            throw new NotSupportedException(
                "Android Flutter View has a content sensitivity mode "
                + "that is not recognized by Flutter. If you see this error, it "
                + "is possible that the View uses a new mode that Flutter needs to "
                + "support; please file an issue.");
        }

        return contentSensitivity;
    }

    /// <summary>Returns whether or not setting content sensitivity levels is supported by the device.</summary>
    /// <remarks>
    /// This method must be called before attempting to call <see cref="GetContentSensitivity"/> or
    /// <see cref="SetContentSensitivity"/>. This feature is only supported on Android 35+ currently. Its return value
    /// will not change and thus, is safe to cache.
    /// </remarks>
    public async Task<bool> IsSupported()
    {
        if (PlatformDefaults.TargetPlatform != TargetPlatform.Android)
        {
            return false;
        }

        return (await SensitiveContentChannel.InvokeMethod<bool?>("SensitiveContent.isSupported"))!.Value;
    }
}
