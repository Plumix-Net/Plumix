using System.Collections;
using System.Runtime.InteropServices;
using CoreFoundation;
using Foundation;
using ObjCRuntime;
using Plumix.UI;
using UIKit;

namespace Plumix.iOS;

// C#-only host infrastructure parity source:
// flutter/engine/src/flutter/shell/platform/darwin/ios/framework/Source/FlutterSpellCheckPlugin.mm.

/// <summary>Answers the framework's <c>flutter/spellcheck</c> calls with <see cref="UITextChecker"/>.</summary>
internal sealed class IosSpellCheckPlugin : IDisposable
{
    // Expensive to create (flutter/flutter#104454), so it waits for the first request.
    private UITextChecker? _textChecker;

    public IosSpellCheckPlugin()
    {
        SystemChannels.SpellCheck.SetPlatformMethodCallHandler(Handle);
        // FlutterViewController.onUserSettingsChanged reports the service as always defined.
        PlatformDispatcher.Instance.UpdateNativeSpellCheckServiceDefined(true);
    }

    public void Dispose()
    {
        SystemChannels.SpellCheck.SetPlatformMethodCallHandler(null);
        _textChecker?.Dispose();
        _textChecker = null;
    }

    private Task<object?> Handle(MethodCall call)
    {
        if (call.Method != "SpellCheck.initiateSpellCheck")
        {
            throw new MissingPluginException();
        }

        _textChecker ??= new UITextChecker();
        var arguments = (IList)call.Arguments!;
        return Task.FromResult<object?>(
            arguments[0] is string language && arguments[1] is string text
                ? FindAllSpellCheckSuggestions(_textChecker, text, language)
                : null);
    }

    // Null if the language is invalid, an empty list if there are no suggestions.
    private static List<object?>? FindAllSpellCheckSuggestions(UITextChecker checker, string text, string language)
    {
        // Dart's locale format to iOS's.
        if (language.Contains('-'))
        {
            string[] codes = language.Split('-');
            language = $"{codes[0]}_{codes[^1].ToUpperInvariant()}";
        }

        if (!ReadAvailableLanguages().Contains(language))
        {
            return null;
        }

        List<object?> spans = [];
        nint nextOffset = 0;
        // NSString lengths and ranges are UTF-16 units, like C#'s.
        while (nextOffset < text.Length)
        {
            NSRange misspelled = checker.RangeOfMisspelledWordInString(
                text, new NSRange(0, text.Length), nextOffset, wrapFlag: false, language);
            if (misspelled.Location == NSRange.NotFound)
            {
                break;
            }

            string[] suggestions = checker.GuessesForWordRange(misspelled, text, language) ?? [];
            nextOffset = misspelled.Location + misspelled.Length;
            spans.Add(new Dictionary<string, object?>
            {
                ["startIndex"] = (int)misspelled.Location,
                ["endIndex"] = (int)nextOffset,
                ["suggestions"] = suggestions.ToList(),
            });
        }

        return spans;
    }

    // UITextChecker.AvailableLangauges is bound as one string, but the selector returns an array: reading it throws.
    private static string?[] ReadAvailableLanguages() =>
        CFArray.StringArrayFromHandle(
            SendMessage(Class.GetHandle(typeof(UITextChecker)), Selector.GetHandle("availableLanguages"))) ?? [];

    [DllImport(Constants.ObjectiveCLibrary, EntryPoint = "objc_msgSend")]
    private static extern NativeHandle SendMessage(NativeHandle receiver, NativeHandle selector);
}
