using System.Collections;
using Avalonia.Input.TextInput;
using Plumix.Rendering;
using Plumix.Material;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using AvaloniaInputElement = Avalonia.Input.InputElement;
using AvaloniaTextInputEventArgs = Avalonia.Input.TextInputEventArgs;
using AvaloniaTextSelection = Avalonia.Input.TextInput.TextSelection;
using Key = Avalonia.Input.Key;
using KeyEventArgs = Avalonia.Input.KeyEventArgs;
using KeyModifiers = Avalonia.Input.KeyModifiers;
using PhysicalKey = Avalonia.Input.PhysicalKey;
using TextSelection = Plumix.Widgets.TextSelection;

namespace Plumix.Tests;

/// <summary>
/// EditableText's text input connection against a mocked and against the real host platform side:
/// the <c>editable_text_test.dart</c> cases about the configuration's view id, private commands and
/// the style sent to the platform, <c>text_field_test.dart</c>'s <c>maxLength</c> cases (Dart's
/// <c>TextField</c> enforces it with a <c>LengthLimitingTextInputFormatter</c>), and the host's IME
/// round trip through <see cref="HostTextInputPlugin"/>.
/// </summary>
[Collection(SchedulerTestCollection.Name)]
public sealed class EditableTextInputConnectionDartParityTests : IDisposable
{
    private readonly TextEditingController _controller = new();
    private readonly FocusNode _focusNode = new();

    public EditableTextInputConnectionDartParityTests()
    {
        FocusManager.Instance.ResetForTests();
        Plumix.UI.TextInput.DebugReset();
    }

    public void Dispose()
    {
        PlatformDefaults.DebugTargetPlatformOverride = null;
        PlatformDefaults.DebugIsWebOverride = null;
        Plumix.UI.TextInput.DebugReset();
        FocusManager.Instance.ResetForTests();
        _focusNode.Dispose();
        _controller.Dispose();
    }

    private EditableText Field(
        TextStyle? style = null,
        AppPrivateCommandCallback? onAppPrivateCommand = null,
        bool multiline = false) =>
        new(
            controller: _controller,
            focusNode: _focusNode,
            style: style ?? new TextStyle(FontSize: 14),
            cursorColor: new Color(0xFF000000),
            backgroundCursorColor: new Color(0xFF9E9E9E),
            maxLines: multiline ? null : 1,
            onAppPrivateCommand: onAppPrivateCommand);

    private FrameworkDartTester PumpFocused(Widget field)
    {
        var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidgetsApp(
            home: new Align(
                alignment: Alignment.TopLeft,
                child: new SizedBox(width: 400, height: 300, child: field))));
        _focusNode.RequestFocus();
        tester.Pump();
        return tester;
    }

    // Flutter: 'editable_text_test.dart: EditableText sends viewId to config'
    [Fact]
    public void EditableTextSendsViewIdToConfig()
    {
        using FrameworkDartTester tester = PumpFocused(Field());
        TestTextInput textInput = tester.TestTextInput;

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>();
        Assert.Equal(tester.View.ViewId, state.TextInputConfiguration.ViewId);
        Assert.Equal(tester.View.ViewId, Convert.ToInt32(textInput.SetClientArgs!["viewId"]));
    }

    // Flutter: 'editable_text_test.dart: onAppPrivateCommand does not throw'
    [DebugOnlyFact]
    public void OnAppPrivateCommandDoesNotThrowAndReachesTheCallback()
    {
        string? receivedAction = null;
        IDictionary? receivedData = null;
        using FrameworkDartTester tester = PumpFocused(Field(onAppPrivateCommand: (action, data) =>
        {
            receivedAction = action;
            receivedData = data;
        }));
        TestTextInput textInput = tester.TestTextInput;
        _controller.Text = "test";

        TestTextInput.Send(
            "TextInputClient.performPrivateCommand",
            new List<object?>
            {
                -1, // The magic client id that points to the current client.
                new Dictionary<string, object?>
                {
                    ["action"] = "actionCommand",
                    ["data"] = new Dictionary<string, object?> { ["input_context"] = "abcdefg" },
                },
            });

        Assert.Equal("actionCommand", receivedAction);
        Assert.Equal("abcdefg", receivedData!["input_context"]);
    }

    [Fact]
    public void OpeningTheConnectionSendsTheStyleBeforeTheEditingStateAndShow()
    {
        using FrameworkDartTester tester = PumpFocused(Field());
        TestTextInput textInput = tester.TestTextInput;

        // Dart's `_openInputConnection`: setClient, then (after the size and transform) updateStyle,
        // setEditingState and show.
        List<string> methods = textInput.Log.Select(call => call.Method).ToList();
        int setClient = methods.IndexOf("TextInput.setClient");
        int setStyle = methods.IndexOf("TextInput.setStyle");
        int setEditingState = methods.IndexOf("TextInput.setEditingState");
        int show = methods.IndexOf("TextInput.show");
        Assert.True(setClient >= 0 && setClient < setStyle, string.Join(", ", methods));
        Assert.True(setStyle < setEditingState && setEditingState < show, string.Join(", ", methods));
    }

    // Flutter: 'editable_text_test.dart: text styling info is sent on style update'
    [Fact]
    public void TextStylingInfoIsSentOnStyleUpdate()
    {
        var textStyle1 = new TextStyle(FontSize: 20.0, FontFamily: "RobotoMono", FontWeight: FontWeight.W600);
        var textStyle2 = new TextStyle(
            FontSize: 20.0,
            FontFamily: "Raleway",
            FontWeight: FontWeight.Bold,
            LetterSpacing: 1.0,
            WordSpacing: 2.0);
        TextStyle currentTextStyle = textStyle1;
        StateSetter? setState = null;
        using FrameworkDartTester tester = PumpFocused(new StatefulBuilder((_, setter) =>
        {
            setState = setter;
            return Field(style: currentTextStyle);
        }));
        TestTextInput textInput = tester.TestTextInput;

        textInput.Log.Clear();
        setState!(() => currentTextStyle = textStyle2);
        tester.Pump();

        // Updated styling information should be sent via TextInput.setStyle method.
        MethodCall setStyle = textInput.Log.First(call => call.Method == "TextInput.setStyle");
        var arguments = (IDictionary)setStyle.Arguments!;
        Assert.Equal(20.0, Convert.ToDouble(arguments["fontSize"]));
        Assert.Equal("Raleway", arguments["fontFamily"]);
        Assert.Equal(6, Convert.ToInt32(arguments["fontWeightIndex"]));
        Assert.Equal(4, Convert.ToInt32(arguments["textAlignIndex"]));
        Assert.Equal(1, Convert.ToInt32(arguments["textDirectionIndex"]));
        Assert.Equal(1.0, Convert.ToDouble(arguments["letterSpacing"]));
        Assert.Equal(2.0, Convert.ToDouble(arguments["wordSpacing"]));
        Assert.Equal(
            tester.State<EditableText.EditableTextState>().RenderEditableObject.PreferredLineHeight,
            Convert.ToDouble(arguments["lineHeight"]));
    }

    // ------------------------------------------------------------ the host plugin

    [Fact]
    public void HostPluginTypesComposesAndCommitsIntoTheField()
    {
        using FrameworkDartTester tester = PumpFocused(Field());
        var plugin = new HostTextInputPlugin();
        plugin.Attach();
        try
        {
            Assert.Equal(tester.View.ViewId, plugin.ViewId);

            plugin.InsertText("ab");
            Assert.Equal("ab", _controller.Text);
            Assert.Equal(TextSelection.Collapsed(2), _controller.Selection);

            plugin.SetMarkedText("ni", 2);
            Assert.Equal("abni", _controller.Text);
            Assert.Equal(new TextRange(2, 4), _controller.Composing);

            plugin.InsertText("に");
            Assert.Equal("abに", _controller.Text);
            Assert.Equal(TextRange.Empty, _controller.Composing);
            Assert.Equal(TextSelection.Collapsed(3), _controller.Selection);

            Assert.True(plugin.SetSelection(0, 1));
            Assert.Equal(new TextSelection(0, 1), _controller.Selection);
        }
        finally
        {
            plugin.Detach();
        }
    }

    [Fact]
    public void HostPluginFollowsTheFrameworksEditingState()
    {
        using FrameworkDartTester tester = PumpFocused(Field());
        var plugin = new HostTextInputPlugin();
        plugin.Attach();
        try
        {
            // A framework-side edit reaches the plugin through TextInput.setEditingState.
            _controller.Value = new TextEditingValue("hello", TextSelection.Collapsed(1));
            tester.Pump();
            Assert.Equal("hello", plugin.ActiveModel!.GetText());
            Assert.Equal(new TextInputModel.Range(1, 1), plugin.ActiveModel.Selection);

            plugin.InsertText("X");
            Assert.Equal("hXello", _controller.Text);
        }
        finally
        {
            plugin.Detach();
        }

        // Losing focus clears the client.
        plugin.Attach();
        _focusNode.Unfocus();
        tester.Pump();
        Assert.Null(plugin.ActiveModel);
        plugin.Detach();
    }

    [Fact]
    public void SingleLineFieldsDropNewlinesTheHostTypes()
    {
        using FrameworkDartTester tester = PumpFocused(Field());

        Assert.True(HostTextInput.InsertText("a\nb"));

        Assert.Equal("ab", _controller.Text);
    }

    [Fact]
    public void ReadOnlyFieldsOpenNoConnectionSoTheHostTypesNothing()
    {
        var tester = new FrameworkDartTester();
        using (tester)
        {
            tester.PumpWidget(new TestWidgetsApp(
                home: new EditableText(
                    controller: _controller,
                    focusNode: _focusNode,
                    readOnly: true,
                    style: new TextStyle(FontSize: 14.0, Color: new Color(0xFF000000)),
                    cursorColor: new Color(0xFF000000),
                    backgroundCursorColor: new Color(0xFF9E9E9E))));
            _focusNode.RequestFocus();
            tester.Pump();

            Assert.False(HostTextInput.InsertText("x"));
            Assert.Equal(string.Empty, _controller.Text);
        }
    }

    // ------------------------------------------------------------- TextField.maxLength

    private FrameworkDartTester PumpTextField(TextField field)
    {
        var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            home: new Center(child: new Material.Material(child: field))));
        _focusNode.RequestFocus();
        tester.Pump();
        return tester;
    }

    // Flutter: 'text_field_test.dart: maxLength limits input.'
    [Fact]
    public void MaxLengthLimitsInput()
    {
        using FrameworkDartTester tester = PumpTextField(
            new TextField(controller: _controller, focusNode: _focusNode, maxLength: 10));
        TestTextInput textInput = tester.TestTextInput;

        textInput.EnterText("0123456789101112");
        Assert.Equal("0123456789", _controller.Text);
    }

    // Flutter: 'text_field_test.dart: maxLength limits input with surrogate pairs.'
    [Fact]
    public void MaxLengthLimitsInputWithSurrogatePairs()
    {
        using FrameworkDartTester tester = PumpTextField(
            new TextField(controller: _controller, focusNode: _focusNode, maxLength: 10));
        TestTextInput textInput = tester.TestTextInput;

        const string surrogatePair = "😆";
        textInput.EnterText($"{surrogatePair}0123456789101112");
        Assert.Equal($"{surrogatePair}012345678", _controller.Text);
    }

    // Flutter: 'text_field_test.dart: maxLength limits input with grapheme clusters.'
    [Fact]
    public void MaxLengthLimitsInputWithGraphemeClusters()
    {
        using FrameworkDartTester tester = PumpTextField(
            new TextField(controller: _controller, focusNode: _focusNode, maxLength: 10));
        TestTextInput textInput = tester.TestTextInput;

        const string graphemeCluster = "👨‍👩‍👦";
        textInput.EnterText($"{graphemeCluster}0123456789101112");
        Assert.Equal($"{graphemeCluster}012345678", _controller.Text);
    }

    // Flutter: 'text_field_test.dart: maxLength limits input in the center of a maxed-out field.'
    [Fact]
    public void MaxLengthLimitsInputInTheCenterOfAMaxedOutField()
    {
        const string testValue = "0123456789";
        using FrameworkDartTester tester = PumpTextField(
            new TextField(controller: _controller, focusNode: _focusNode, maxLength: 10));
        TestTextInput textInput = tester.TestTextInput;

        // Max out the character limit in the field.
        textInput.EnterText(testValue);
        Assert.Equal(testValue, _controller.Text);

        // Entering more characters at the end does nothing.
        textInput.EnterText($"{testValue}9999999");
        Assert.Equal(testValue, _controller.Text);

        // Entering text in the middle of the field also does nothing.
        textInput.EnterText("0123455555555556789");
        Assert.Equal(testValue, _controller.Text);
    }

    // Flutter: 'text_field_test.dart: maxLength still works with other formatters'
    [Fact]
    public void MaxLengthStillWorksWithOtherFormatters()
    {
        using FrameworkDartTester tester = PumpTextField(new TextField(
            controller: _controller,
            focusNode: _focusNode,
            maxLength: 10,
            inputFormatters:
            [
                FilteringTextInputFormatter.Deny(new System.Text.RegularExpressions.Regex("[a-z]"), "#"),
            ]));
        TestTextInput textInput = tester.TestTextInput;

        textInput.EnterText("a一b二c三\nd四e五f六");
        // The default single line formatter replaces \n with empty string.
        Assert.Equal("#一#二#三#四#五", _controller.Text);
    }

    [Fact]
    public void MaxLengthEnforcementNoneDoesNotLimitInput()
    {
        using FrameworkDartTester tester = PumpTextField(new TextField(
            controller: _controller,
            focusNode: _focusNode,
            maxLength: 3,
            maxLengthEnforcement: MaxLengthEnforcement.None));
        TestTextInput textInput = tester.TestTextInput;

        textInput.EnterText("12345");
        Assert.Equal("12345", _controller.Text);
    }

    // ------------------------------------------------------------------ PlumixHost

    [Fact]
    public void WidgetHostServesTheImeFromThePlugin()
    {
        var host = new WidgetHost();
        try
        {
            host.RootWidget = new Directionality(
                Plumix.UI.TextDirection.Ltr,
                new Align(
                    alignment: Alignment.TopLeft,
                    child: new SizedBox(
                        width: 200,
                        child: new EditableText(
                            controller: _controller,
                            focusNode: _focusNode,
                            style: new TextStyle(FontSize: 14.0, Color: new Color(0xFF000000)),
                            cursorColor: new Color(0xFF000000),
                            backgroundCursorColor: new Color(0xFF9E9E9E)))));
            host.PumpFrameForTests(new Size(300, 200));
            Assert.Null(RequestClient(host));

            _focusNode.RequestFocus();
            EventLoop.FlushMicrotasks();
            host.PumpFrameForTests(new Size(300, 200));
            SchedulerBinding.PumpFrameForTests();

            TextInputMethodClient client = Assert.IsAssignableFrom<TextInputMethodClient>(RequestClient(host));
            Assert.True(client.SupportsPreedit);

            // Committed text arrives as Avalonia's TextInput event.
            host.RaiseEvent(new AvaloniaTextInputEventArgs
            {
                RoutedEvent = AvaloniaInputElement.TextInputEvent,
                Text = "abcd",
            });
            Assert.Equal("abcd", _controller.Text);
            Assert.True(client.SupportsSurroundingText);
            Assert.Equal("abcd", client.SurroundingText);
            Assert.Equal(new AvaloniaTextSelection(4, 4), client.Selection);

            client.SetPreeditText("ni", 1);
            Assert.Equal("abcdni", _controller.Text);
            Assert.Equal(new TextRange(4, 6), _controller.Composing);
            Assert.Equal(TextSelection.Collapsed(5), _controller.Selection);

            client.SetPreeditText(null);
            Assert.Equal("abcd", _controller.Text);
            Assert.Equal(TextRange.Empty, _controller.Composing);

            client.Selection = new AvaloniaTextSelection(1, 3);
            Assert.Equal(new TextSelection(1, 3), _controller.Selection);

            host.PumpFrameForTests(new Size(300, 200));
            SchedulerBinding.PumpFrameForTests();
            Rect cursor = client.CursorRectangle.ToPlumix();
            Assert.True(cursor.Height > 0, cursor.ToString());

            // Without a focused field Avalonia gets no IME client, so focusing the host (any pointer
            // down: a drag, a scroll, a route transition) does not raise the soft keyboard.
            _focusNode.Unfocus();
            EventLoop.FlushMicrotasks();
            host.PumpFrameForTests(new Size(300, 200));
            SchedulerBinding.PumpFrameForTests();
            Assert.Null(RequestClient(host));
        }
        finally
        {
            host.RootWidget = null;
            SchedulerBinding.PumpFrameForTests();
        }
    }

    [Fact]
    public void IosBackspaceDeletesThroughThePlugin_AndDeleteKeyCharactersAreNotTyped()
    {
        // iOS's text-editing shortcuts hand Backspace back to the platform, where the engine's plugin
        // runs `deleteBackward`. Avalonia reports UIKit's `deleteBackward` as a Backspace key press,
        // and raises an unhandled hardware key's characters (U+007F for Delete) as text input.
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.IOS;
        var host = new WidgetHost();
        try
        {
            host.RootWidget = new TestWidgetsApp(
                home: new Align(
                    alignment: Alignment.TopLeft,
                    child: new SizedBox(
                        width: 200,
                        child: new EditableText(
                            controller: _controller,
                            focusNode: _focusNode,
                            style: new TextStyle(FontSize: 14.0, Color: new Color(0xFF000000)),
                            cursorColor: new Color(0xFF000000),
                            backgroundCursorColor: new Color(0xFF9E9E9E)))));
            host.PumpFrameForTests(new Size(300, 200));
            _focusNode.RequestFocus();
            EventLoop.FlushMicrotasks();
            host.PumpFrameForTests(new Size(300, 200));
            SchedulerBinding.PumpFrameForTests();
            Assert.NotNull(RequestClient(host));
            host.RaiseEvent(new AvaloniaTextInputEventArgs
            {
                RoutedEvent = AvaloniaInputElement.TextInputEvent,
                Text = "abc",
            });

            PressBackspace();
            Assert.Equal("ab", _controller.Text);
            Assert.Equal(TextSelection.Collapsed(2), _controller.Selection);

            host.RaiseEvent(new AvaloniaTextInputEventArgs
            {
                RoutedEvent = AvaloniaInputElement.TextInputEvent,
                Text = "\u007f",
            });
            Assert.Equal("ab", _controller.Text);
        }
        finally
        {
            host.RootWidget = null;
            SchedulerBinding.PumpFrameForTests();
        }

        void PressBackspace()
        {
            Avalonia.Interactivity.RoutedEvent[] events =
                [AvaloniaInputElement.KeyDownEvent, AvaloniaInputElement.KeyUpEvent];
            foreach (Avalonia.Interactivity.RoutedEvent routedEvent in events)
            {
                host.RaiseEvent(new Avalonia.Input.KeyEventArgs
                {
                    RoutedEvent = routedEvent,
                    Key = Avalonia.Input.Key.Back,
                    PhysicalKey = Avalonia.Input.PhysicalKey.Backspace,
                    KeySymbol = "\b",
                });
            }
        }
    }

    [Theory]
    [InlineData(TargetPlatform.MacOS, KeyModifiers.Meta, KeyModifiers.Alt)]
    [InlineData(TargetPlatform.IOS, KeyModifiers.Meta, KeyModifiers.Alt)]
    [InlineData(TargetPlatform.Windows, KeyModifiers.Control, KeyModifiers.Control)]
    [InlineData(TargetPlatform.Linux, KeyModifiers.Control, KeyModifiers.Control)]
    [InlineData(TargetPlatform.Android, KeyModifiers.Control, KeyModifiers.Control)]
    public void BrowserHostEditsTextWithTheOperatingSystemsKeys(
        TargetPlatform platform, KeyModifiers command, KeyModifiers word)
    {
        PlatformDefaults.DebugIsWebOverride = true;
        PlatformDefaults.DebugTargetPlatformOverride = platform;
        WithFocusedBrowserField(host =>
        {
            Type(host, "one two");

            Assert.True(PressInBrowser(host, Key.Left, PhysicalKey.ArrowLeft));
            Assert.Equal(TextSelection.Collapsed(6), _controller.Selection);
            Assert.True(PressInBrowser(host, Key.Left, PhysicalKey.ArrowLeft, word));
            Assert.Equal(TextSelection.Collapsed(4), _controller.Selection);
            Assert.True(PressInBrowser(host, Key.Right, PhysicalKey.ArrowRight, KeyModifiers.Shift));
            Assert.Equal(new TextSelection(4, 5), _controller.Selection);

            Assert.True(PressInBrowser(host, Key.Back, PhysicalKey.Backspace));
            Assert.Equal("one wo", _controller.Text);
            Assert.True(PressInBrowser(host, Key.Delete, PhysicalKey.Delete));
            Assert.Equal("one o", _controller.Text);
            Assert.True(PressInBrowser(host, Key.Back, PhysicalKey.Backspace, word));
            Assert.Equal("o", _controller.Text);

            Assert.True(PressInBrowser(host, Key.A, PhysicalKey.A, command, "a"));
            Assert.Equal("o", _controller.Text);
            Assert.Equal(new TextSelection(0, 1), _controller.Selection);
        });
    }

    [Fact]
    public void BrowserHostDoesNotTypeTheLetterOfAnUnhandledShortcut()
    {
        PlatformDefaults.DebugIsWebOverride = true;
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.Windows;
        WithFocusedBrowserField(host =>
        {
            // Unhandled, so that the browser still runs its own shortcut.
            Assert.False(PressInBrowser(host, Key.J, PhysicalKey.J, KeyModifiers.Control, "j"));
            Assert.False(PressInBrowser(host, Key.J, PhysicalKey.J, KeyModifiers.Meta, "j"));
            Assert.Equal(string.Empty, _controller.Text);

            Assert.True(PressInBrowser(host, Key.J, PhysicalKey.J, keySymbol: "j"));
            Assert.Equal("j", _controller.Text);

            // AltGr is Control with Alt in a Windows browser.
            Assert.True(PressInBrowser(
                host, Key.Q, PhysicalKey.Q, KeyModifiers.Control | KeyModifiers.Alt, "@"));
            Assert.Equal("j@", _controller.Text);
        });
    }

    private void WithFocusedBrowserField(Action<WidgetHost> body)
    {
        var host = new WidgetHost();
        try
        {
            host.RootWidget = new TestWidgetsApp(
                home: new Align(
                    alignment: Alignment.TopLeft,
                    child: new SizedBox(width: 200, child: Field())));
            host.PumpFrameForTests(new Size(300, 200));
            _focusNode.RequestFocus();
            EventLoop.FlushMicrotasks();
            host.PumpFrameForTests(new Size(300, 200));
            SchedulerBinding.PumpFrameForTests();
            Assert.NotNull(RequestClient(host));
            body(host);
        }
        finally
        {
            host.RootWidget = null;
            SchedulerBinding.PumpFrameForTests();
        }
    }

    private static bool Type(PlumixHost host, string text)
    {
        var args = new AvaloniaTextInputEventArgs
        {
            RoutedEvent = AvaloniaInputElement.TextInputEvent,
            Text = text,
        };
        host.RaiseEvent(args);
        return args.Handled;
    }

    /// <summary>
    /// A key press as <c>Avalonia.Browser</c>'s <c>BrowserInputHandler.DispatchInput</c> raises it: an
    /// unhandled key down with a one-character symbol is text input too, whatever its modifiers. Returns
    /// whether the browser's own action for the key is suppressed.
    /// </summary>
    private static bool PressInBrowser(
        WidgetHost host,
        Key key,
        PhysicalKey physicalKey,
        KeyModifiers modifiers = KeyModifiers.None,
        string? keySymbol = null)
    {
        KeyEventArgs Args(Avalonia.Interactivity.RoutedEvent routedEvent) => new()
        {
            RoutedEvent = routedEvent,
            Key = key,
            PhysicalKey = physicalKey,
            KeyModifiers = modifiers,
            KeySymbol = keySymbol,
        };

        // The caret moves over the laid-out text.
        host.PumpFrameForTests(new Size(300, 200));
        KeyEventArgs down = Args(AvaloniaInputElement.KeyDownEvent);
        host.RaiseEvent(down);
        bool handled = down.Handled || (keySymbol is { Length: 1 } && Type(host, keySymbol));
        host.RaiseEvent(Args(AvaloniaInputElement.KeyUpEvent));
        return handled;
    }

    private static TextInputMethodClient? RequestClient(PlumixHost host)
    {
        var request = new TextInputMethodClientRequestedEventArgs
        {
            RoutedEvent = AvaloniaInputElement.TextInputMethodClientRequestedEvent,
        };
        host.RaiseEvent(request);
        return request.Client;
    }
}
