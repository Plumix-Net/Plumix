using Android.Content;
using Android.Views;
using Android.Views.InputMethods;
using Plumix.UI;

namespace Plumix.Android;

// C#-only host infrastructure parity source:
// flutter/engine/src/flutter/shell/platform/android/io/flutter/plugin/editing/ScribePlugin.java and
// .../embedding/engine/systemchannels/ScribeChannel.java.

/// <summary>Answers the framework's <c>flutter/scribe</c> calls: stylus handwriting into text fields.</summary>
internal sealed class AndroidScribePlugin : IDisposable
{
    private readonly View _view;
    private readonly InputMethodManager _inputMethodManager;

    public AndroidScribePlugin(View view)
    {
        if (OperatingSystem.IsAndroidVersionAtLeast(33))
        {
            // The framework decides where handwriting starts.
            view.AutoHandwritingEnabled = false;
        }

        _view = view;
        _inputMethodManager = (InputMethodManager)view.Context!.GetSystemService(Context.InputMethodService)!;
        SystemChannels.Scribe.SetPlatformMethodCallHandler(Handle);
    }

    public void Dispose() => SystemChannels.Scribe.SetPlatformMethodCallHandler(null);

    private Task<object?> Handle(MethodCall call)
    {
        switch (call.Method)
        {
            case "Scribe.isFeatureAvailable":
                return Task.FromResult<object?>(
                    OperatingSystem.IsAndroidVersionAtLeast(34) && _inputMethodManager.IsStylusHandwritingAvailable);
            case "Scribe.isStylusHandwritingAvailable":
                if (!OperatingSystem.IsAndroidVersionAtLeast(34))
                {
                    throw new PlatformException("error", "Requires API level 34 or higher.");
                }

                return Task.FromResult<object?>(_inputMethodManager.IsStylusHandwritingAvailable);
            case "Scribe.startStylusHandwriting":
                if (!OperatingSystem.IsAndroidVersionAtLeast(33))
                {
                    throw new PlatformException("error", "Requires API level 33 or higher.");
                }

                _inputMethodManager.StartStylusHandwriting(_view);
                return Task.FromResult<object?>(null);
            default:
                throw new MissingPluginException();
        }
    }
}
