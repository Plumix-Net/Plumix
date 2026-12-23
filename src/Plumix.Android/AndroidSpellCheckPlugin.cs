using System.Collections;
using Android.Content;
using Android.Views.TextService;
using Plumix.UI;
using JavaLocale = Java.Util.Locale;

namespace Plumix.Android;

// C#-only host infrastructure parity source:
// flutter/engine/src/flutter/shell/platform/android/io/flutter/plugin/editing/SpellCheckPlugin.java,
// .../embedding/engine/systemchannels/SpellCheckChannel.java, LocalizationPlugin.localeFromString and the spell check
// part of FlutterView.sendUserSettingsToFlutter.

/// <summary>Answers the framework's <c>flutter/spellcheck</c> calls with Android's spell checker.</summary>
internal sealed class AndroidSpellCheckPlugin : Java.Lang.Object, SpellCheckerSession.ISpellCheckerSessionListener
{
    // SpellCheckPlugin.MAX_SPELL_CHECK_SUGGESTIONS.
    private const int MaxSpellCheckSuggestions = 5;

    // FlutterView.GBOARD_PACKAGE_NAME.
    private const string GboardPackageName = "com.google.android.inputmethod.latin";

    private readonly TextServicesManager _textServicesManager;
    private SpellCheckerSession? _spellCheckerSession;
    private TaskCompletionSource<object?>? _pendingResult;

    private AndroidSpellCheckPlugin(TextServicesManager textServicesManager)
    {
        _textServicesManager = textServicesManager;
        SystemChannels.SpellCheck.SetPlatformMethodCallHandler(Handle);
    }

    /// <summary>The plugin for <paramref name="context"/>, or null when the device has no text services.</summary>
    public static AndroidSpellCheckPlugin? Create(Context context) =>
        context.GetSystemService(Context.TextServicesManagerService) is TextServicesManager manager
            ? new AndroidSpellCheckPlugin(manager)
            : null;

    /// <summary>Reports whether the spell checker is one Flutter supports: Gboard's since Android 12.</summary>
    public static void ReportServiceDefined(Context context)
    {
        bool defined = false;
        if (context.GetSystemService(Context.TextServicesManagerService) is TextServicesManager manager)
        {
            defined = !OperatingSystem.IsAndroidVersionAtLeast(31)
                      || (manager.IsSpellCheckerEnabled
                          && manager.EnabledSpellCheckerInfos.Any(info => info.PackageName == GboardPackageName));
        }

        PlatformDispatcher.Instance.UpdateNativeSpellCheckServiceDefined(defined);
    }

    public void Destroy()
    {
        SystemChannels.SpellCheck.SetPlatformMethodCallHandler(null);
        _spellCheckerSession?.Close();
        _spellCheckerSession = null;
        // The engine drops the reply with its messenger; here the awaiting framework call must end.
        Complete([]);
    }

    private Task<object?> Handle(MethodCall call)
    {
        if (call.Method != "SpellCheck.initiateSpellCheck")
        {
            throw new MissingPluginException();
        }

        if (_pendingResult is not null)
        {
            throw new PlatformException("error", "Previous spell check request still pending.");
        }

        var arguments = (IList)call.Arguments!;
        var pending = new TaskCompletionSource<object?>();
        _pendingResult = pending;
        PerformSpellCheck((string)arguments[0]!, (string)arguments[1]!);
        return pending.Task;
    }

    private void PerformSpellCheck(string locale, string text)
    {
        // Null when the user turned the spell checker off, where the engine would throw; there is nothing to suggest.
        _spellCheckerSession ??= _textServicesManager.NewSpellCheckerSession(
            null,
            JavaLocale.ForLanguageTag(locale.Replace('_', '-')),
            this,
            referToSpellCheckerLanguageSettings: true);
        if (_spellCheckerSession is null)
        {
            Complete([]);
            return;
        }

        _spellCheckerSession.GetSentenceSuggestions([new TextInfo(text)], MaxSpellCheckSuggestions);
    }

    public void OnGetSentenceSuggestions(SentenceSuggestionsInfo[]? results)
    {
        List<object?> spans = [];
        if (results is not [{ } spellCheckResults, ..])
        {
            Complete(spans);
            return;
        }

        for (int i = 0; i < spellCheckResults.SuggestionsCount; i++)
        {
            if (spellCheckResults.GetSuggestionsInfoAt(i) is not { SuggestionsCount: > 0 } suggestionsInfo)
            {
                continue;
            }

            List<string> suggestions = [];
            for (int j = 0; j < suggestionsInfo.SuggestionsCount; j++)
            {
                if (suggestionsInfo.GetSuggestionAt(j) is { Length: > 0 } suggestion)
                {
                    suggestions.Add(suggestion);
                }
            }

            if (suggestions.Count == 0)
            {
                continue;
            }

            int start = spellCheckResults.GetOffsetAt(i);
            spans.Add(new Dictionary<string, object?>
            {
                ["startIndex"] = start,
                ["endIndex"] = start + spellCheckResults.GetLengthAt(i),
                ["suggestions"] = suggestions,
            });
        }

        Complete(spans);
    }

    // Deprecated callback, never requested: getSentenceSuggestions is used instead.
    public void OnGetSuggestions(SuggestionsInfo[]? results)
    {
    }

    private void Complete(List<object?> spans)
    {
        TaskCompletionSource<object?>? pending = _pendingResult;
        _pendingResult = null;
        pending?.TrySetResult(spans);
    }
}
