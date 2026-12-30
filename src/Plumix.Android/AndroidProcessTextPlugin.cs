using System.Collections;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Plumix.UI;

namespace Plumix.Android;

// C#-only host infrastructure parity source:
// flutter/engine/src/flutter/shell/platform/android/io/flutter/plugin/text/ProcessTextPlugin.java and
// .../embedding/engine/systemchannels/ProcessTextChannel.java. The app's manifest needs the <queries> entry for
// android.intent.action.PROCESS_TEXT, as in Flutter's app template.

/// <summary>Answers the framework's <c>flutter/processtext</c> calls: other apps' text selection actions.</summary>
internal sealed class AndroidProcessTextPlugin : IDisposable
{
    private readonly Activity _activity;
    private readonly PackageManager _packageManager;
    private readonly Dictionary<int, TaskCompletionSource<object?>> _requestsByCode = [];
    private volatile Dictionary<string, ResolveInfo>? _resolveInfosById;

    // The engine takes the reply's hash code; any number other activity requests are unlikely to use will do.
    private int _nextRequestCode = 0x50540000;

    public AndroidProcessTextPlugin(Activity activity)
    {
        _activity = activity;
        _packageManager = activity.PackageManager!;
        SystemChannels.ProcessText.SetPlatformMethodCallHandler(Handle);
    }

    public void Dispose()
    {
        SystemChannels.ProcessText.SetPlatformMethodCallHandler(null);
        foreach (TaskCompletionSource<object?> request in _requestsByCode.Values)
        {
            request.TrySetResult(null);
        }

        _requestsByCode.Clear();
    }

    /// <summary>Takes the result of an activity this plugin started.</summary>
    public bool OnActivityResult(int requestCode, Result resultCode, Intent? intent)
    {
        if (!_requestsByCode.Remove(requestCode, out TaskCompletionSource<object?>? request))
        {
            return false;
        }

        request.TrySetResult(resultCode == Result.Ok ? intent?.GetStringExtra(Intent.ExtraProcessText) : null);
        return true;
    }

    private Task<object?> Handle(MethodCall call)
    {
        switch (call.Method)
        {
            case "ProcessText.queryTextActions":
                // Querying the package manager and loading the labels block, so they run off the UI thread.
                return Task.Run<object?>(QueryTextActions);
            case "ProcessText.processTextAction":
                var arguments = (IList)call.Arguments!;
                return ProcessTextAction((string)arguments[0]!, (string)arguments[1]!, (bool)arguments[2]!);
            default:
                throw new MissingPluginException();
        }
    }

    private Dictionary<string, string> QueryTextActions()
    {
        _resolveInfosById ??= ReadResolveInfos();
        return _resolveInfosById.ToDictionary(
            entry => entry.Key,
            entry => entry.Value.LoadLabel(_packageManager)?.ToString() ?? string.Empty);
    }

    private Task<object?> ProcessTextAction(string id, string text, bool readOnly)
    {
        if (_resolveInfosById is null)
        {
            throw new PlatformException("error", "Can not process text actions before calling queryTextActions");
        }

        if (!_resolveInfosById.TryGetValue(id, out ResolveInfo? info))
        {
            throw new PlatformException("error", "Text processing activity not found");
        }

        var intent = new Intent();
        intent.SetClassName(info.ActivityInfo!.PackageName!, info.ActivityInfo.Name!);
        intent.SetAction(Intent.ActionProcessText);
        intent.SetType("text/plain");
        intent.PutExtra(Intent.ExtraProcessText, text);
        intent.PutExtra(Intent.ExtraProcessTextReadonly, readOnly);

        int requestCode = _nextRequestCode++;
        var request = new TaskCompletionSource<object?>();
        _requestsByCode[requestCode] = request;
        _activity.StartActivityForResult(intent, requestCode);
        return request.Task;
    }

    private Dictionary<string, ResolveInfo> ReadResolveInfos()
    {
        Intent intent = new Intent().SetAction(Intent.ActionProcessText).SetType("text/plain")!;
        IList<ResolveInfo> infos;
        if (OperatingSystem.IsAndroidVersionAtLeast(33))
        {
            infos = _packageManager.QueryIntentActivities(intent, PackageManager.ResolveInfoFlags.Of(0));
        }
        else
        {
#pragma warning disable CA1422 // The overload before Android 13.
            infos = _packageManager.QueryIntentActivities(intent, (PackageInfoFlags)0);
#pragma warning restore CA1422
        }

        var result = new Dictionary<string, ResolveInfo>();
        foreach (ResolveInfo info in infos)
        {
            if (info.ActivityInfo?.Name is { } id)
            {
                result[id] = info;
            }
        }

        return result;
    }
}
