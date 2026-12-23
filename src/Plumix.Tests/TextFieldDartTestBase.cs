using System.Collections;
using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Material;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using MaterialWidget = Plumix.Material.Material;

namespace Plumix.Tests;

// C#-only test infrastructure: the set-up, the top-level helpers and the shared utilities of
// material_ui/test/text_field_test.dart, selectable_text_test.dart and text_form_field_test.dart
// (editable_text_utils.dart, clipboard_utils.dart, live_text_utils.dart), used by the ported tests.

/// <summary>
/// The <c>main()</c> scope of <c>text_field_test.dart</c>: a tester on Android with a filled mock
/// clipboard, the helpers the tests call and <c>addTearDown</c>.
/// </summary>
public abstract class TextFieldDartTestBase : IDisposable
{
    internal const string ThreeLines =
        "First line of text is\n"
        + "Second line goes until\n"
        + "Third line of stuff";

    internal const string MoreThanFourLines =
        ThreeLines + "\n"
        + "Fourth line won't display and ends at";

    // Gap between caret and edge of input, defined in editable.dart.
    internal const int CaretGap = 1;

    private readonly Stack<Action> _tearDowns = new();
    private readonly Key _textFieldKey = new UniqueKey();
    private bool _disposed;

    protected TextFieldDartTestBase()
    {
        FocusManager.Instance.ResetForTests();
        SemanticsNode.DebugResetSemanticsIdCounter();
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.Android;
        // Fill the clipboard so that the Paste option is available in the text selection menu.
        MockClipboard = new MockClipboard { Text = "Clipboard data" };
        Tester = new FrameworkDartTester(devicePixelRatio: 3.0);
    }

    internal FrameworkDartTester Tester { get; }

    internal MockClipboard MockClipboard { get; }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        GC.SuppressFinalize(this);
        try
        {
            // flutter_test unmounts the tree first and then runs the tear-downs, last added first.
            Tester.Dispose();
        }
        finally
        {
            while (_tearDowns.Count > 0)
            {
                _tearDowns.Pop()();
            }

            MockClipboard.Dispose();
            PlatformDefaults.DebugTargetPlatformOverride = null;
            FocusManager.Instance.ResetForTests();
        }
    }

    /// <summary>flutter_test's <c>addTearDown</c>.</summary>
    internal void AddTearDown(Action tearDown) => _tearDowns.Push(tearDown);

    /// <summary>Dart's cascade on an expression (<c>value..property = …</c>).</summary>
    internal static T With<T>(T value, Action<T> configure)
    {
        configure(value);
        return value;
    }

    /// <summary>Dart's <c>entry..remove()..dispose()</c>.</summary>
    internal static void RemoveEntry(OverlayEntry entry)
    {
        entry.Remove();
        entry.Dispose();
    }

    /// <summary>
    /// Dart's <c>defaultBinaryMessenger.setMockMethodCallHandler(SystemChannels.platform, handler)</c>, in
    /// place of the mock clipboard.
    /// </summary>
    internal void SetMockPlatformHandler(Func<MethodCall, object?> handler) =>
        Tester.Binding.SetMockMethodCallHandler(SystemChannels.Platform, call => Task.FromResult(handler(call)));

    /// <summary>The variant's platform (<c>TargetPlatformVariant</c>).</summary>
    internal static void SetPlatform(TargetPlatform platform) =>
        PlatformDefaults.DebugTargetPlatformOverride = platform;

    // text_field_test.dart's `_textEditingController`.
    internal TextEditingController NewTextEditingController(string text = "")
    {
        var result = new TextEditingController(text);
        AddTearDown(result.Dispose);
        return result;
    }

    // text_field_test.dart's `_focusNode`.
    internal FocusNode NewFocusNode()
    {
        var result = new FocusNode();
        AddTearDown(result.Dispose);
        return result;
    }

    // text_field_test.dart's `overlay`.
    internal virtual Widget OverlayWith(Widget? child = null)
    {
        var entry = new OverlayEntry(builder: _ => new Center(child: new MaterialWidget(child: child)));
        AddTearDown(() => RemoveEntry(entry));
        return OverlayWithEntry(entry);
    }

    // text_field_test.dart's `overlayWithEntry`.
    internal virtual Widget OverlayWithEntry(OverlayEntry entry) => new Localizations(
        locale: new Locale("en", "US"),
        delegates:
        [
            DefaultWidgetsLocalizations.Delegate,
            DefaultMaterialLocalizations.Delegate,
            DefaultCupertinoLocalizations.Delegate,
        ],
        child: new DefaultTextEditingShortcuts(
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(Size: new Size(800.0, 600.0)),
                    child: new Overlay(initialEntries: [entry])))));

    // text_field_test.dart's `boilerplate`.
    internal virtual Widget Boilerplate(Widget? child = null, ThemeData? theme = null) => new MaterialApp(
        theme: theme,
        home: new Localizations(
            locale: new Locale("en", "US"),
            delegates: [DefaultWidgetsLocalizations.Delegate, DefaultMaterialLocalizations.Delegate],
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(Size: new Size(800.0, 600.0)),
                    child: new Center(child: new MaterialWidget(child: child))))));

    // text_field_test.dart's `textFieldBuilder`.
    internal Widget TextFieldBuilder(int? maxLines = 1, int? minLines = null) => Boilerplate(
        child: new TextField(
            key: _textFieldKey,
            style: new TextStyle(Color: Colors.Black, FontSize: 34.0),
            maxLines: maxLines,
            minLines: minLines,
            decoration: new InputDecoration(hintText: "Placeholder")));

    internal static void SkipPastScrollingAnimation(FrameworkDartTester tester)
    {
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200));
    }

    internal static double GetOpacity(FrameworkDartTester tester, Finder finder) => tester
        .Widget<FadeTransition>(Find.Ancestor(of: finder, matching: Find.ByType<FadeTransition>()))
        .Opacity
        .Value;

    // editable_text_utils.dart's `findRenderEditable`.
    internal static RenderEditable FindRenderEditable(FrameworkDartTester tester, int index = 0)
    {
        RenderObject root = tester.RenderObject<RenderObject>(Find.ByType<EditableText>().At(index));
        RenderEditable? renderEditable = null;
        void RecursiveFinder(RenderObject child)
        {
            if (child is RenderEditable editable)
            {
                renderEditable = editable;
                return;
            }

            child.VisitChildren(RecursiveFinder);
        }

        root.VisitChildren(RecursiveFinder);
        Assert.NotNull(renderEditable);
        return renderEditable;
    }

    // editable_text_utils.dart's `globalize`.
    internal static List<TextSelectionPoint> Globalize(IEnumerable<TextSelectionPoint> points, RenderBox box) =>
        points.Select(point => new TextSelectionPoint(box.LocalToGlobal(point.Point), point.Direction)).ToList();

    // editable_text_utils.dart's `textOffsetToPosition`.
    internal static Offset TextOffsetToPosition(FrameworkDartTester tester, int offset, int index = 0)
    {
        RenderEditable renderEditable = FindRenderEditable(tester, index: index);
        List<TextSelectionPoint> endpoints = Globalize(
            renderEditable.GetEndpointsForSelection(TextSelection.Collapsed(offset)),
            renderEditable);
        Assert.Single(endpoints);
        return endpoints[0].Point + new Offset(0.0, -2.0);
    }

    // Show the selection menu at the given index into the text by tapping to
    // place the cursor and then tapping on the handle.
    internal static void ShowSelectionMenuAt(FrameworkDartTester tester, TextEditingController controller, int index)
    {
        tester.TapAt(tester.GetCenter(Find.ByType<EditableText>()));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200)); // skip past the frame where the opacity is zero
        Finds.Nothing(Find.Text("Select all"));

        // Tap the selection handle to bring up the "paste / select all" menu for
        // the last line of text.
        tester.TapAt(TextOffsetToPosition(tester, index));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200)); // skip past the frame where the opacity is zero
        RenderEditable renderEditable = FindRenderEditable(tester);
        List<TextSelectionPoint> endpoints = Globalize(
            renderEditable.GetEndpointsForSelection(controller.Selection),
            renderEditable);
        // Tapping on the part of the handle's GestureDetector where it overlaps
        // with the text itself does not show the menu, so add a small vertical
        // offset to tap below the text.
        tester.TapAt(endpoints[0].Point + new Offset(1.0, 13.0));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200)); // skip past the frame where the opacity is zero
    }

    // editable_text_utils.dart's `sendKeys`.
    internal static void SendKeys(
        FrameworkDartTester tester,
        IReadOnlyList<LogicalKeyboardKey> keys,
        bool shift = false,
        bool wordModifier = false,
        bool lineModifier = false,
        bool shortcutModifier = false,
        TargetPlatform targetPlatform = TargetPlatform.Android)
    {
        bool isApple = targetPlatform is TargetPlatform.MacOS or TargetPlatform.IOS;
        var modifiers = new List<LogicalKeyboardKey>();
        if (shift)
        {
            modifiers.Add(LogicalKeyboardKey.ShiftLeft);
        }

        if (shortcutModifier)
        {
            modifiers.Add(isApple ? LogicalKeyboardKey.MetaLeft : LogicalKeyboardKey.ControlLeft);
        }

        if (wordModifier)
        {
            modifiers.Add(isApple ? LogicalKeyboardKey.AltLeft : LogicalKeyboardKey.ControlLeft);
        }

        if (lineModifier)
        {
            modifiers.Add(isApple ? LogicalKeyboardKey.MetaLeft : LogicalKeyboardKey.AltLeft);
        }

        foreach (LogicalKeyboardKey modifier in modifiers)
        {
            tester.SendKeyDownEvent(modifier);
        }

        foreach (LogicalKeyboardKey key in keys)
        {
            tester.SendKeyEvent(key);
            tester.Pump();
        }

        foreach (LogicalKeyboardKey modifier in Enumerable.Reverse(modifiers))
        {
            tester.SendKeyUpEvent(modifier);
        }

        if (shift || wordModifier || lineModifier)
        {
            tester.Pump();
        }
    }

    // live_text_utils.dart's `findLiveTextButton`.
    internal static Finder FindLiveTextButton()
    {
        TargetPlatform platform = PlatformDefaults.TargetPlatform;
        if (platform is TargetPlatform.Android or TargetPlatform.Fuchsia or TargetPlatform.IOS)
        {
            return Find.ByWidgetPredicate(widget =>
                (widget is CustomPaint paint && paint.Painter?.GetType().Name.TrimStart('_') == "LiveTextIconPainter")
                || widget is Text { Data: "Scan text" }); // Android and Fuchsia when inside a MaterialApp.
        }

        if (platform == TargetPlatform.MacOS)
        {
            return Find.Ancestor(
                of: Find.Text(string.Empty),
                matching: Find.ByType<CupertinoDesktopTextSelectionToolbarButton>());
        }

        return Find.ByWidgetPredicate(widget => widget is Text { Data: "" or "Scan text" });
    }

    // flutter_test's `moreOrLessEquals`/`offsetMoreOrLessEquals`/`rectMoreOrLessEquals` and `within`.
    internal static void MoreOrLessEquals(double expected, double actual, double epsilon = 1e-10) =>
        Assert.True(Math.Abs(actual - expected) <= epsilon, $"Expected {expected} (±{epsilon}), got {actual}");

    internal static void MoreOrLessEquals(Offset expected, Offset actual, double epsilon = 1e-10) =>
        Assert.True((actual - expected).Distance <= epsilon, $"Expected {expected} (±{epsilon}), got {actual}");

    // flutter_test's `paintsExactlyCountTimes`.
    internal static void PaintsExactlyCountTimes(RenderObject renderObject, string method, int count) =>
        Assert.Equal(count, PaintRecording.Record(renderObject).CountCalls(method));

    internal static void PaintsExactlyCountTimes(Finder finder, string method, int count) =>
        Assert.Equal(count, FrameworkDartTester.RequireCurrent().RecordPaint(finder).CountCalls(method));

    internal static void ExpectNoCupertinoToolbar() => Finds.Nothing(Find.ByType<CupertinoButton>());

    internal static void ExpectNoMaterialToolbar() => Finds.Nothing(Find.ByType<TextButton>());

    // Check that the Cupertino text selection toolbars show the expected buttons
    // when the content is partially selected.
    internal static void ExpectCupertinoToolbarForPartialSelection() => ExpectToolbar<CupertinoButton>(
        PlatformDefaults.TargetPlatform switch
        {
            TargetPlatform.Android => ["Cut", "Copy", "Paste", "Share...", "Select All"],
            TargetPlatform.IOS => ["Cut", "Copy", "Paste", "Share...", "Look Up", "Search Web"],
            TargetPlatform.MacOS => ["Cut", "Copy", "Paste"],
            _ => ["Cut", "Copy", "Paste", "Select All"],
        });

    // Check that the Cupertino text selection toolbar shows the expected buttons
    // when the content is fully selected.
    internal static void ExpectCupertinoToolbarForFullSelection() => ExpectToolbar<CupertinoButton>(
        PlatformDefaults.TargetPlatform switch
        {
            TargetPlatform.Android => ["Cut", "Copy", "Paste", "Share..."],
            TargetPlatform.IOS => ["Cut", "Copy", "Paste", "Share...", "Look Up", "Search Web"],
            _ => ["Cut", "Copy", "Paste"],
        });

    // Check that the Cupertino text selection toolbar is correct for a collapsed selection.
    // (On Android Dart expects four buttons for a collapsed selection.)
    internal static void ExpectCupertinoToolbarForCollapsedSelection() => ExpectToolbar<CupertinoButton>(
        PlatformDefaults.TargetPlatform switch
        {
            TargetPlatform.Android => ["Cut", "Copy", "Paste", "Share..."],
            TargetPlatform.IOS => ["Paste", "Select All"],
            _ => ["Paste"],
        });

    // Check that the Material text selection toolbars show the expected buttons
    // when the content is partially selected.
    internal static void ExpectMaterialToolbarForPartialSelection() => ExpectToolbar<TextButton>(
        PlatformDefaults.TargetPlatform == TargetPlatform.Android
            ? ["Cut", "Copy", "Paste", "Share", "Select all"]
            : ["Cut", "Copy", "Paste", "Select all"]);

    // Check that the Material text selection toolbar shows the expected buttons
    // when the content is fully selected.
    internal static void ExpectMaterialToolbarForFullSelection() => ExpectToolbar<TextButton>(
        PlatformDefaults.TargetPlatform == TargetPlatform.Android
            ? ["Cut", "Copy", "Paste", "Share"]
            : ["Cut", "Copy", "Paste"]);

    private protected static void ExpectToolbar<TButton>(IReadOnlyList<string> labels) where TButton : Widget
    {
        Finds.NWidgets(Find.ByType<TButton>(), labels.Count);
        foreach (string label in labels)
        {
            Finds.OneWidget(Find.Text(label));
        }
    }
}

/// <summary>The <c>main()</c> scope of <c>selectable_text_test.dart</c>, whose fixtures use Material 2.</summary>
public abstract class SelectableTextDartTestBase : TextFieldDartTestBase
{
    internal override Widget OverlayWithEntry(OverlayEntry entry) =>
        Localized(new Overlay(initialEntries: [entry]));

    internal override Widget Boilerplate(Widget? child = null, ThemeData? theme = null) =>
        Localized(new Center(child: new MaterialWidget(child: child)));

    // selectable_text_test.dart's `selectableTextBuilder`.
    internal Widget SelectableTextBuilder(string text = "", int? maxLines = 1, int? minLines = null) => Boilerplate(
        child: new SelectableText(
            text,
            style: new TextStyle(Color: Colors.Black, FontSize: 34.0),
            maxLines: maxLines,
            minLines: minLines));

    // Check that the Cupertino text selection toolbar is the expected one on iOS and macOS.
    internal static void ExpectCupertinoSelectionToolbar()
    {
        // This function is valid only for tests running on Apple platforms.
        Assert.True(PlatformDefaults.TargetPlatform is TargetPlatform.IOS or TargetPlatform.MacOS);
        ExpectToolbar<CupertinoButton>(PlatformDefaults.TargetPlatform == TargetPlatform.IOS
            ? ["Copy", "Look Up", "Search Web", "Share..."]
            : ["Copy"]);
    }

    // Check that the Material text selection toolbar is the expected one.
    internal static void ExpectMaterialSelectionToolbar() => ExpectToolbar<TextButton>(
        PlatformDefaults.TargetPlatform == TargetPlatform.Android
            ? ["Copy", "Share", "Select all"]
            : ["Copy", "Select all"]);

    private static Widget Localized(Widget child) => new Theme(
        data: new ThemeData(useMaterial3: false),
        child: new Localizations(
            locale: new Locale("en", "US"),
            delegates: [DefaultWidgetsLocalizations.Delegate, DefaultMaterialLocalizations.Delegate],
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(Size: new Size(800.0, 600.0)),
                    child: child))));
}

/// <summary>clipboard_utils.dart's <c>MockClipboard</c>, installed on <see cref="SystemChannels.Platform"/>.</summary>
internal sealed class MockClipboard : IDisposable
{
    private readonly MockMethodCallHandler _handler;

    public MockClipboard(bool hasStringsThrows = false)
    {
        HasStringsThrows = hasStringsThrows;
        _handler = new MockMethodCallHandler(SystemChannels.Platform, HandleMethodCall);
    }

    public bool HasStringsThrows { get; }

    /// <summary>Dart's <c>clipboardData['text']</c>.</summary>
    public string? Text { get; set; }

    /// <summary>Dart's <c>clipboardData</c>.</summary>
    public Dictionary<string, object?> ClipboardData
    {
        get => new() { ["text"] = Text };
        set => Text = value["text"] as string;
    }

    public Task<object?> HandleMethodCallAsync(MethodCall methodCall) => Task.FromResult(HandleMethodCall(methodCall));

    public object? HandleMethodCall(MethodCall methodCall)
    {
        switch (methodCall.Method)
        {
            case "Clipboard.getData":
                return new Dictionary<string, object?> { ["text"] = Text };
            case "Clipboard.hasStrings":
                if (HasStringsThrows)
                {
                    throw new InvalidOperationException();
                }

                return new Dictionary<string, object?> { ["value"] = !string.IsNullOrEmpty(Text) };
            case "Clipboard.setData":
                Text = ((IDictionary)methodCall.Arguments!)["text"] as string;
                break;
        }

        return null;
    }

    public void Dispose() => _handler.Dispose();
}

/// <summary>live_text_utils.dart's <c>LiveTextInputTester</c>.</summary>
internal sealed class LiveTextInputTester : IDisposable
{
    private readonly MockMethodCallHandler _handler;

    public LiveTextInputTester()
    {
        _handler = new MockMethodCallHandler(SystemChannels.Platform, HandleMethodCall);
    }

    /// <summary>Whether the mock Live Text input is enabled.</summary>
    public bool MockLiveTextInputEnabled { get; set; }

    public void Dispose() => _handler.Dispose();

    private object? HandleMethodCall(MethodCall methodCall) => methodCall.Method switch
    {
        // Clipboard.hasStrings is also invoked when the toolbar is shown.
        "Clipboard.hasStrings" => new Dictionary<string, object?> { ["value"] = true },
        "LiveText.isLiveTextInputAvailable" => MockLiveTextInputEnabled,
        _ => false,
    };
}

/// <summary>text_field_test.dart's <c>TestFormatter</c>.</summary>
internal sealed class TestFormatter(Action<TextEditingValue, TextEditingValue> onFormatEditUpdate) : TextInputFormatter
{
    public override TextEditingValue FormatEditUpdate(TextEditingValue oldValue, TextEditingValue newValue)
    {
        onFormatEditUpdate(oldValue, newValue);
        return newValue;
    }
}

/// <summary>text_field_test.dart's <c>_ObscureTextTestWidget</c>.</summary>
internal sealed class ObscureTextTestWidget(TextEditingController controller) : StatefulWidget
{
    public TextEditingController Controller { get; } = controller;

    public override State CreateState() => new ObscureTextTestWidgetState();

    private sealed class ObscureTextTestWidgetState : State<ObscureTextTestWidget>
    {
        private bool _obscureText;

        public override Widget Build(BuildContext context) => new MaterialApp(
            home: new Scaffold(
                body: new Builder(_ => new Column(
                    children:
                    [
                        new TextField(obscureText: _obscureText, controller: Widget.Controller),
                        new ElevatedButton(
                            onPressed: () => SetState(() => _obscureText = !_obscureText),
                            child: SizedBox.Shrink()),
                    ]))));
    }
}
