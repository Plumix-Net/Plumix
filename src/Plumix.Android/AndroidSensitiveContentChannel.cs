using Android.Views;
using Plumix.UI;

namespace Plumix.Android;

// C#-only host infrastructure parity source:
// flutter/engine/src/flutter/shell/platform/android/io/flutter/plugin/view/SensitiveContentPlugin.java and
// .../embedding/engine/systemchannels/SensitiveContentChannel.java. The plugin holds the view itself instead of its id.

/// <summary>
/// Answers the framework's <c>flutter/sensitivecontent</c> calls: Android 15+ hides a sensitive view while the screen
/// is shared.
/// </summary>
internal sealed class AndroidSensitiveContentChannel : IDisposable
{
    // SensitiveContentChannel's indices, the order of Dart's ContentSensitivity.
    private const int AutoSensitive = 0;
    private const int Sensitive = 1;
    private const int NotSensitive = 2;
    private const int Unknown = 3;

    private readonly View _view;

    public AndroidSensitiveContentChannel(View view)
    {
        _view = view;
        SystemChannels.SensitiveContent.SetPlatformMethodCallHandler(Handle);
    }

    public void Dispose() => SystemChannels.SensitiveContent.SetPlatformMethodCallHandler(null);

    private Task<object?> Handle(MethodCall call)
    {
        switch (call.Method)
        {
            case "SensitiveContent.setContentSensitivity":
                SetContentSensitivity(Convert.ToInt32(call.Arguments));
                return Task.FromResult<object?>(null);
            case "SensitiveContent.getContentSensitivity":
                return Task.FromResult<object?>(GetContentSensitivity());
            case "SensitiveContent.isSupported":
                return Task.FromResult<object?>(OperatingSystem.IsAndroidVersionAtLeast(35));
            default:
                throw new MissingPluginException();
        }
    }

    private void SetContentSensitivity(int index)
    {
        if (!OperatingSystem.IsAndroidVersionAtLeast(35))
        {
            throw new PlatformException(
                "error",
                "isSupported() should be called before attempting to set content sensitivity as it is not supported on "
                + "this device.");
        }

        ViewContentSensitivity requested = index switch
        {
            AutoSensitive => ViewContentSensitivity.Auto,
            Sensitive => ViewContentSensitivity.Sensitive,
            NotSensitive => ViewContentSensitivity.NotSensitive,
            _ => throw new PlatformException(
                "error",
                $"contentSensitivityIndex {index} not known to the SensitiveContentChannel."),
        };
        if (_view.ContentSensitivity == requested)
        {
            return;
        }

        _view.ContentSensitivity = requested;
        _view.Invalidate();
    }

    private int GetContentSensitivity()
    {
        if (!OperatingSystem.IsAndroidVersionAtLeast(35))
        {
            return NotSensitive;
        }

        return _view.ContentSensitivity switch
        {
            ViewContentSensitivity.Auto => AutoSensitive,
            ViewContentSensitivity.Sensitive => Sensitive,
            ViewContentSensitivity.NotSensitive => NotSensitive,
            _ => Unknown,
        };
    }
}
