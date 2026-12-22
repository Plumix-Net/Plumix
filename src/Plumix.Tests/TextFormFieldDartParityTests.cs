using System.Collections;
using System.Diagnostics;
using System.Text.RegularExpressions;
using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.SemanticsMatchers;
using MaterialWidget = Plumix.Material.Material;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/text_form_field_test.dart
[Collection(SchedulerTestCollection.Name)]
public sealed class TextFormFieldDartParityTests : TextFieldDartTestBase
{
    [Fact(DisplayName = "can use the desktop cut/copy/paste buttons on Mac")]
    public void CanUseTheDesktopCutCopyPasteButtonsOnMac()
    {
        SetPlatform(TargetPlatform.MacOS);
        FrameworkDartTester tester = Tester;
        var controller = new TextEditingController(text: "blah1 blah2");
        AddTearDown(controller.Dispose);
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextFormField(controller: controller)))));

        // Initially, the menu is not shown and there is no selection.
        Finds.Nothing(Find.ByType<CupertinoButton>());
        Assert.Equal(new TextSelection(BaseOffset: -1, ExtentOffset: -1), controller.Selection);

        Offset midBlah1 = TextOffsetToPosition(tester, 2);

        // Right clicking shows the menu.
        TestGesture gesture = tester.StartGesture(
            midBlah1,
            kind: PointerDeviceKind.Mouse,
            buttons: PointerButtons.Secondary);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 5), controller.Selection);
        Finds.OneWidget(Find.Text("Copy"));
        Finds.OneWidget(Find.Text("Cut"));
        Finds.OneWidget(Find.Text("Paste"));

        // Copy the first word.
        tester.Tap(Find.Text("Copy"));
        tester.PumpAndSettle();
        Assert.Equal("blah1 blah2", controller.Text);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 5), controller.Selection);
        Finds.Nothing(Find.ByType<CupertinoButton>());

        // Paste it at the end.
        gesture.Down(TextOffsetToPosition(tester, controller.Text.Length));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(TextSelection.Collapsed(offset: 11, affinity: TextAffinity.Upstream), controller.Selection);
        Finds.Nothing(Find.Text("Cut"));
        Finds.Nothing(Find.Text("Copy"));
        Finds.OneWidget(Find.Text("Paste"));
        tester.Tap(Find.Text("Paste"));
        tester.PumpAndSettle();
        Assert.Equal("blah1 blah2blah1", controller.Text);
        Assert.Equal(TextSelection.Collapsed(offset: 16), controller.Selection);

        // Cut the first word.
        gesture.Down(midBlah1);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Cut"));
        Finds.OneWidget(Find.Text("Copy"));
        Finds.OneWidget(Find.Text("Paste"));
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 5), controller.Selection);
        tester.Tap(Find.Text("Cut"));
        tester.PumpAndSettle();
        Assert.Equal(" blah2blah1", controller.Text);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 0), controller.Selection);
        Finds.Nothing(Find.ByType<CupertinoButton>());
    }

    [Theory(DisplayName = "can use the desktop cut/copy/paste buttons on Windows and Linux")]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    public void CanUseTheDesktopCutCopyPasteButtonsOnWindowsAndLinux(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        var controller = new TextEditingController(text: "blah1 blah2");
        AddTearDown(controller.Dispose);
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextFormField(controller: controller)))));

        // Initially, the menu is not shown and there is no selection.
        Finds.Nothing(Find.ByType<CupertinoButton>());
        Assert.Equal(new TextSelection(BaseOffset: -1, ExtentOffset: -1), controller.Selection);

        Offset midBlah1 = TextOffsetToPosition(tester, 2);

        // Right clicking shows the menu.
        TestGesture gesture = tester.StartGesture(
            midBlah1,
            kind: PointerDeviceKind.Mouse,
            buttons: PointerButtons.Secondary);
        tester.Pump();
        gesture.Up();
        gesture.RemovePointer();
        tester.PumpAndSettle();
        Assert.Equal(TextSelection.Collapsed(offset: 2), controller.Selection);
        Finds.Nothing(Find.Text("Cut"));
        Finds.Nothing(Find.Text("Copy"));
        Finds.OneWidget(Find.Text("Paste"));
        Finds.OneWidget(Find.Text("Select all"));

        // Double tap to select the first word, then right click to show the menu.
        Offset startBlah1 = TextOffsetToPosition(tester, 0);
        gesture = tester.StartGesture(startBlah1, kind: PointerDeviceKind.Mouse);
        tester.Pump();
        gesture.Up();
        tester.Pump(TimeSpan.FromMilliseconds(100));
        gesture.Down(startBlah1);
        tester.Pump();
        gesture.Up();
        gesture.RemovePointer();
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 5), controller.Selection);
        Finds.Nothing(Find.Text("Cut"));
        Finds.Nothing(Find.Text("Copy"));
        Finds.Nothing(Find.Text("Paste"));
        Finds.Nothing(Find.Text("Select all"));
        gesture = tester.StartGesture(midBlah1, kind: PointerDeviceKind.Mouse, buttons: PointerButtons.Secondary);
        tester.Pump();
        gesture.Up();
        gesture.RemovePointer();
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 5), controller.Selection);
        Finds.OneWidget(Find.Text("Cut"));
        Finds.OneWidget(Find.Text("Copy"));
        Finds.OneWidget(Find.Text("Paste"));

        // Copy the first word.
        tester.Tap(Find.Text("Copy"));
        tester.PumpAndSettle();
        Assert.Equal("blah1 blah2", controller.Text);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 5), controller.Selection);
        Finds.Nothing(Find.ByType<CupertinoButton>());

        // Paste it at the end.
        gesture = tester.StartGesture(
                TextOffsetToPosition(tester, controller.Text.Length),
                kind: PointerDeviceKind.Mouse);
        tester.Pump();
        gesture.Up();
        gesture.RemovePointer();
        Assert.Equal(TextSelection.Collapsed(offset: 11, affinity: TextAffinity.Upstream), controller.Selection);
        gesture = tester.StartGesture(
                TextOffsetToPosition(tester, controller.Text.Length),
                kind: PointerDeviceKind.Mouse,
                buttons: PointerButtons.Secondary);
        tester.Pump();
        gesture.Up();
        gesture.RemovePointer();
        tester.PumpAndSettle();
        Assert.Equal(TextSelection.Collapsed(offset: 11, affinity: TextAffinity.Upstream), controller.Selection);
        Finds.Nothing(Find.Text("Cut"));
        Finds.Nothing(Find.Text("Copy"));
        Finds.OneWidget(Find.Text("Paste"));
        tester.Tap(Find.Text("Paste"));
        tester.PumpAndSettle();
        Assert.Equal("blah1 blah2blah1", controller.Text);
        Assert.Equal(TextSelection.Collapsed(offset: 16), controller.Selection);

        // Cut the first word.
        gesture = tester.StartGesture(midBlah1, kind: PointerDeviceKind.Mouse);
        tester.Pump();
        gesture.Up();
        tester.Pump(TimeSpan.FromMilliseconds(100));
        gesture.Down(startBlah1);
        tester.Pump();
        gesture.Up();
        gesture.RemovePointer();
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 5), controller.Selection);
        Finds.Nothing(Find.Text("Cut"));
        Finds.Nothing(Find.Text("Copy"));
        Finds.Nothing(Find.Text("Paste"));
        Finds.Nothing(Find.Text("Select all"));
        gesture = tester.StartGesture(
                TextOffsetToPosition(tester, controller.Text.Length),
                kind: PointerDeviceKind.Mouse,
                buttons: PointerButtons.Secondary);
        tester.Pump();
        gesture.Up();
        gesture.RemovePointer();
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 5), controller.Selection);
        Finds.OneWidget(Find.Text("Cut"));
        Finds.OneWidget(Find.Text("Copy"));
        Finds.OneWidget(Find.Text("Paste"));
        tester.Tap(Find.Text("Cut"));
        tester.PumpAndSettle();
        Assert.Equal(" blah2blah1", controller.Text);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 0), controller.Selection);
        Finds.Nothing(Find.ByType<CupertinoButton>());
    }

    [Fact(DisplayName = "${SelectionOverlay} is not leaking")]
    public void SelectionOverlayIsNotLeaking()
    {
        FrameworkDartTester tester = Tester;
        var controller = new TextEditingController(text: "blah1 blah2");
        AddTearDown(controller.Dispose);
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextField(controller: controller)))));

        Offset startBlah1 = TextOffsetToPosition(tester, 0);
        tester.TapAt(startBlah1);
        tester.Pump(TimeSpan.FromMilliseconds(100));
        tester.TapAt(startBlah1);
        tester.PumpAndSettle();
        tester.Pump();
    }

    [Theory(DisplayName = "the desktop cut/copy/paste buttons are disabled for read-only obscured form fields")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void TheDesktopCutCopyPasteButtonsAreDisabledForReadOnlyObscuredFormFields(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        var controller = new TextEditingController(text: "blah1 blah2");
        AddTearDown(controller.Dispose);
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextFormField(readOnly: true, obscureText: true, controller: controller)))));

        // Initially, the menu is not shown and there is no selection.
        Finds.Nothing(Find.ByType<CupertinoButton>());
        var invalidSelection = new TextSelection(BaseOffset: -1, ExtentOffset: -1);
        Assert.Equal(invalidSelection, controller.Selection);

        Offset midBlah1 = TextOffsetToPosition(tester, 2);

        // Right clicking shows the menu.
        TestGesture gesture = tester.StartGesture(
            midBlah1,
            kind: PointerDeviceKind.Mouse,
            buttons: PointerButtons.Secondary);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(invalidSelection, controller.Selection);
        Finds.Nothing(Find.Text("Copy"));
        Finds.Nothing(Find.Text("Cut"));
        Finds.Nothing(Find.Text("Paste"));
        Finds.Nothing(Find.ByType<CupertinoButton>());
    }

    [Theory(DisplayName = "the desktop cut/copy buttons are disabled for obscured form fields")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void TheDesktopCutCopyButtonsAreDisabledForObscuredFormFields(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        var controller = new TextEditingController(text: "blah1 blah2");
        AddTearDown(controller.Dispose);
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new TextFormField(obscureText: true, controller: controller)))));

        // Initially, the menu is not shown and there is no selection.
        Finds.Nothing(Find.ByType<CupertinoButton>());
        var invalidSelection = new TextSelection(BaseOffset: -1, ExtentOffset: -1);
        Assert.Equal(invalidSelection, controller.Selection);

        Offset midBlah1 = TextOffsetToPosition(tester, 2);

        // Make a selection.
        tester.TapAt(midBlah1);
        tester.Pump();
        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 2, ExtentOffset: 0), controller.Selection);

        // Right clicking shows the menu.
        TestGesture gesture = tester.StartGesture(
            midBlah1,
            kind: PointerDeviceKind.Mouse,
            buttons: PointerButtons.Secondary);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Copy"));
        Finds.Nothing(Find.Text("Cut"));
        Finds.OneWidget(Find.Text("Paste"));
    }

    [Fact(DisplayName = "TextFormField accepts TextField.noMaxLength as value to maxLength parameter")]
    public void TextFormFieldAcceptsTextFieldNoMaxLengthAsValueToMaxLengthParameter()
    {
        FrameworkDartTester tester = Tester;
        bool asserted = default;
        try
        {
            new TextFormField(maxLength: TextField.NoMaxLength);
            asserted = false;
        }
        catch (Exception e)
        {
            asserted = true;
        }
        Assert.False(asserted);
    }

    [Fact(DisplayName = "Passes textAlign to underlying TextField")]
    public void PassesTextAlignToUnderlyingTextField()
    {
        FrameworkDartTester tester = Tester;
        TextAlign alignment = TextAlign.Center;

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextFormField(textAlign: alignment)))));

        Finder textFieldFinder = Find.ByType<TextField>();
        Finds.OneWidget(textFieldFinder);

        TextField textFieldWidget = tester.Widget<TextField>(textFieldFinder);
        Assert.Equal(alignment, textFieldWidget.TextAlign);
    }

    [Fact(DisplayName = "Passes scrollPhysics to underlying TextField")]
    public void PassesScrollPhysicsToUnderlyingTextField()
    {
        FrameworkDartTester tester = Tester;
        var scrollPhysics = new ScrollPhysics();

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextFormField(scrollPhysics: scrollPhysics)))));

        Finder textFieldFinder = Find.ByType<TextField>();
        Finds.OneWidget(textFieldFinder);

        TextField textFieldWidget = tester.Widget<TextField>(textFieldFinder);
        Assert.Equal(scrollPhysics, textFieldWidget.ScrollPhysics);
    }

    [Fact(DisplayName = "Passes textAlignVertical to underlying TextField")]
    public void PassesTextAlignVerticalToUnderlyingTextField()
    {
        FrameworkDartTester tester = Tester;
        TextAlignVertical textAlignVertical = TextAlignVertical.Bottom;

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new TextFormField(textAlignVertical: textAlignVertical)))));

        Finder textFieldFinder = Find.ByType<TextField>();
        Finds.OneWidget(textFieldFinder);

        TextField textFieldWidget = tester.Widget<TextField>(textFieldFinder);
        Assert.Equal(textAlignVertical, textFieldWidget.TextAlignVertical);
    }

    [Fact(DisplayName = "Passes textInputAction to underlying TextField")]
    public void PassesTextInputActionToUnderlyingTextField()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new TextFormField(textInputAction: TextInputActionType.Next)))));

        Finder textFieldFinder = Find.ByType<TextField>();
        Finds.OneWidget(textFieldFinder);

        TextField textFieldWidget = tester.Widget<TextField>(textFieldFinder);
        Assert.Equal(TextInputActionType.Next, textFieldWidget.TextInputAction);
    }

    [Fact(DisplayName = "Passes onEditingComplete to underlying TextField")]
    public void PassesOnEditingCompleteToUnderlyingTextField()
    {
        FrameworkDartTester tester = Tester;
        void OnEditingComplete()
        {
        }

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new TextFormField(onEditingComplete: OnEditingComplete)))));

        Finder textFieldFinder = Find.ByType<TextField>();
        Finds.OneWidget(textFieldFinder);

        TextField textFieldWidget = tester.Widget<TextField>(textFieldFinder);
        Assert.Equal(OnEditingComplete, textFieldWidget.OnEditingComplete);
    }

    [Fact(DisplayName = "Passes cursor attributes to underlying TextField")]
    public void PassesCursorAttributesToUnderlyingTextField()
    {
        FrameworkDartTester tester = Tester;
        const double cursorWidth = 3.14;
        const double cursorHeight = 6.28;
        var cursorRadius = Radius.Circular(4);
        Color cursorColor = MaterialColors.Purple;

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextFormField(
                            cursorWidth: cursorWidth,
                            cursorHeight: cursorHeight,
                            cursorRadius: cursorRadius,
                            cursorColor: cursorColor)))));

        Finder textFieldFinder = Find.ByType<TextField>();
        Finds.OneWidget(textFieldFinder);

        TextField textFieldWidget = tester.Widget<TextField>(textFieldFinder);
        Assert.Equal(cursorWidth, textFieldWidget.CursorWidth);
        Assert.Equal(cursorHeight, textFieldWidget.CursorHeight);
        Assert.Equal(cursorRadius, textFieldWidget.CursorRadius);
        Assert.Equal(cursorColor, textFieldWidget.CursorColor);
    }

    [Fact(DisplayName = "onFieldSubmit callbacks are called")]
    public void OnFieldSubmitCallbacksAreCalled()
    {
        FrameworkDartTester tester = Tester;
        bool called = false;

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextFormField(
                            onFieldSubmitted: value =>
                            {
                                called = true;
                            })))));

        tester.ShowKeyboard(Find.ByType<TextField>());
        tester.TestTextInput.ReceiveAction(TextInputActionType.Done);
        tester.Pump();
        Assert.True(called);
    }

    [Fact(DisplayName = "onChanged callbacks are called")]
    public void OnChangedCallbacksAreCalled()
    {
        FrameworkDartTester tester = Tester;
        string value = null!;

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextFormField(
                            onChanged: v =>
                            {
                                value = v;
                            })))));

        tester.EnterText(Find.ByType<TextField>(), "Soup");
        tester.Pump();
        Assert.Equal("Soup", value);
    }

    [Fact(DisplayName = "autovalidateMode is passed to super")]
    public void AutovalidateModeIsPassedToSuper()
    {
        FrameworkDartTester tester = Tester;
        int validateCalled = 0;

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextFormField(
                            autovalidateMode: AutovalidateMode.Always,
                            validator: value =>
                            {
                                validateCalled++;
                                return null;
                            })))));

        Assert.Equal(1, validateCalled);
        tester.EnterText(Find.ByType<TextField>(), "a");
        tester.Pump();
        Assert.Equal(2, validateCalled);
    }

    [Fact(DisplayName = "validate is called if widget is enabled")]
    public void ValidateIsCalledIfWidgetIsEnabled()
    {
        FrameworkDartTester tester = Tester;
        int validateCalled = 0;

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextFormField(
                            enabled: true,
                            autovalidateMode: AutovalidateMode.Always,
                            validator: value =>
                            {
                                validateCalled += 1;
                                return null;
                            })))));

        Assert.Equal(1, validateCalled);
        tester.EnterText(Find.ByType<TextField>(), "a");
        tester.Pump();
        Assert.Equal(2, validateCalled);
    }

    [Fact(DisplayName = "Disabled field hides helper and counter in M2")]
    public void DisabledFieldHidesHelperAndCounterInM2()
    {
        FrameworkDartTester tester = Tester;
        const string helperText = "helper text";
        const string counterText = "counter text";
        const string errorText = "error text";
        Widget BuildFrame(bool enabled, bool hasError)
        {
            return new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextFormField(
                            decoration: new InputDecoration(
                                labelText: "label text",
                                helperText: helperText,
                                counterText: counterText,
                                errorText: hasError ? errorText : null,
                                enabled: enabled)))));
        }

        // When enabled is true, the helper/error and counter are visible.
        tester.PumpWidget(BuildFrame(true, false));
        Text helperWidget = tester.Widget<Text>(Find.Text(helperText));
        Text counterWidget = tester.Widget<Text>(Find.Text(counterText));
        Assert.NotEqual(MaterialColors.Transparent, helperWidget.Style!.Color);
        Assert.NotEqual(MaterialColors.Transparent, counterWidget.Style!.Color);
        tester.PumpWidget(BuildFrame(true, true));
        counterWidget = tester.Widget<Text>(Find.Text(counterText));
        Text errorWidget = tester.Widget<Text>(Find.Text(errorText));
        Assert.NotEqual(MaterialColors.Transparent, helperWidget.Style!.Color);
        Assert.NotEqual(MaterialColors.Transparent, errorWidget.Style!.Color);

        // When enabled is false, the helper/error and counter are not visible.
        tester.PumpWidget(BuildFrame(false, false));
        helperWidget = tester.Widget<Text>(Find.Text(helperText));
        counterWidget = tester.Widget<Text>(Find.Text(counterText));
        Assert.Equal(MaterialColors.Transparent, helperWidget.Style!.Color);
        Assert.Equal(MaterialColors.Transparent, counterWidget.Style!.Color);
        tester.PumpWidget(BuildFrame(false, true));
        errorWidget = tester.Widget<Text>(Find.Text(errorText));
        counterWidget = tester.Widget<Text>(Find.Text(counterText));
        Assert.Equal(MaterialColors.Transparent, counterWidget.Style!.Color);
        Assert.Equal(MaterialColors.Transparent, errorWidget.Style!.Color);
    }

    [Fact(DisplayName = "passing a buildCounter shows returned widget")]
    public void PassingABuildCounterShowsReturnedWidget()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextFormField(
                            buildCounter: (context, currentLength, maxLength, isFocused) =>
                            {
                                return new Text($"{currentLength} of {maxLength}");
                            },
                            maxLength: 10)))));

        Finds.OneWidget(Find.Text("0 of 10"));

        tester.EnterText(Find.ByType<TextField>(), "01234");
        tester.Pump();

        Finds.OneWidget(Find.Text("5 of 10"));
    }

    [Fact(DisplayName = "readonly text form field will hide cursor by default")]
    public void ReadonlyTextFormFieldWillHideCursorByDefault()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new TextFormField(initialValue: "readonly", readOnly: true)))));

        tester.ShowKeyboard(Find.ByType<TextFormField>());
        Assert.False(tester.TestTextInput.HasAnyClients);

        tester.Tap(Find.ByType<TextField>());
        tester.Pump();
        Assert.False(tester.TestTextInput.HasAnyClients);

        tester.LongPress(Find.ByType<TextFormField>());
        tester.Pump();

        // Context menu should not have paste.
        Finds.OneWidget(Find.Text("Select all"));
        Finds.Nothing(Find.Text("Paste"));

        EditableText.EditableTextState editableTextState = tester.FirstState<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        RenderEditable renderEditable = editableTextState.RenderEditableObject;

        // Make sure it does not paint caret for a period of time.
        tester.Pump(TimeSpan.FromMilliseconds(200));
        PaintsExactlyCountTimes(renderEditable, "drawRect", 0);

        tester.Pump(TimeSpan.FromMilliseconds(200));
        PaintsExactlyCountTimes(renderEditable, "drawRect", 0);

        tester.Pump(TimeSpan.FromMilliseconds(200));
        PaintsExactlyCountTimes(renderEditable, "drawRect", 0);
    }

    [Fact(DisplayName = "onTap is called upon tap")]
    public void OnTapIsCalledUponTap()
    {
        FrameworkDartTester tester = Tester;
        int tapCount = 0;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextFormField(
                            onTap: () =>
                            {
                                tapCount += 1;
                            })))));

        Assert.Equal(0, tapCount);
        tester.Tap(Find.ByType<TextField>());
        // Wait a bit so they're all single taps and not double taps.
        tester.Pump(TimeSpan.FromMilliseconds(300));
        tester.Tap(Find.ByType<TextField>());
        tester.Pump(TimeSpan.FromMilliseconds(300));
        tester.Tap(Find.ByType<TextField>());
        tester.Pump(TimeSpan.FromMilliseconds(300));
        Assert.Equal(3, tapCount);
    }

    [Fact(DisplayName = "onTapOutside is called upon tap outside")]
    public void OnTapOutsideIsCalledUponTapOutside()
    {
        FrameworkDartTester tester = Tester;
        int tapOutsideCount = 0;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new Column(children: [
                            new Text("Outside"),
                            new TextFormField(
                                autofocus: true,
                                onTapOutside: @event =>
                                {
                                    tapOutsideCount += 1;
                                })
                        ])))));
        tester.Pump(); // Wait for autofocus to take effect.

        Assert.Equal(0, tapOutsideCount);
        tester.Tap(Find.ByType<TextFormField>());
        tester.Tap(Find.Text("Outside"));
        tester.Tap(Find.Text("Outside"));
        tester.Tap(Find.Text("Outside"));
        Assert.Equal(3, tapOutsideCount);
    }

    // Regression test for https://github.com/flutter/flutter/issues/127597.
    [Fact(
        DisplayName = "The second TextFormField is clicked, triggers the onTapOutside callback of the "
            + "previous TextFormField")]
    public void TheSecondTextFormFieldIsClickedTriggersTheOnTapOutsideCallbackOfThePreviousTextFormField()
    {
        FrameworkDartTester tester = Tester;
        GlobalKey keyA = new LabeledGlobalKey<State>(null);
        GlobalKey keyB = new LabeledGlobalKey<State>(null);
        GlobalKey keyC = new LabeledGlobalKey<State>(null);
        bool outsideClickA = false;
        bool outsideClickB = false;
        bool outsideClickC = false;
        tester.PumpWidget(
            new MaterialApp(
                home: new Align(
                    alignment: Alignment.TopLeft,
                    child: new Column(children: [
                        new Text("Outside"),
                        new MaterialWidget(
                            child: new TextFormField(
                                key: keyA,
                                groupId: "Group A",
                                onTapOutside: @event =>
                                {
                                    outsideClickA = true;
                                })),
                        new MaterialWidget(
                            child: new TextFormField(
                                key: keyB,
                                groupId: "Group B",
                                onTapOutside: @event =>
                                {
                                    outsideClickB = true;
                                })),
                        new MaterialWidget(
                            child: new TextFormField(
                                key: keyC,
                                groupId: "Group C",
                                onTapOutside: @event =>
                                {
                                    outsideClickC = true;
                                }))
                    ]))));

        tester.Pump();

        void Click(Finder finder)
        {
            tester.Tap(finder);
            tester.EnterText(finder, "Hello");
            tester.Pump();
        }

        Assert.False(outsideClickA);
        Assert.False(outsideClickB);
        Assert.False(outsideClickC);

        Click(Find.ByKey(keyA));
        tester.ShowKeyboard(Find.ByKey(keyA));
        tester.Idle();
        Assert.False(outsideClickA);
        Assert.False(outsideClickB);
        Assert.False(outsideClickC);

        Click(Find.ByKey(keyB));
        Assert.True(outsideClickA);
        Assert.False(outsideClickB);
        Assert.False(outsideClickC);

        Click(Find.ByKey(keyC));
        Assert.True(outsideClickA);
        Assert.True(outsideClickB);
        Assert.False(outsideClickC);

        tester.Tap(Find.Text("Outside"));
        Assert.True(outsideClickA);
        Assert.True(outsideClickB);
        Assert.True(outsideClickC);
    }

    // Regression test for https://github.com/flutter/flutter/issues/54472.
    [Fact(DisplayName = "reset resets the text fields value to the initialValue")]
    public void ResetResetsTheTextFieldsValueToTheInitialValue()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextFormField(initialValue: "initialValue")))));

        tester.EnterText(Find.ByType<TextFormField>(), "changedValue");

        FormFieldState<string> state = tester.State<FormFieldState<string>>(Find.ByType<TextFormField>());
        state.Reset();

        Finds.Nothing(Find.Text("changedValue"));
        Finds.OneWidget(Find.Text("initialValue"));
    }

    [Fact(DisplayName = "reset resets the text fields value to the controller initial value")]
    public void ResetResetsTheTextFieldsValueToTheControllerInitialValue()
    {
        FrameworkDartTester tester = Tester;
        var controller = new TextEditingController(text: "initialValue");
        AddTearDown(controller.Dispose);

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextFormField(controller: controller)))));

        tester.EnterText(Find.ByType<TextFormField>(), "changedValue");

        FormFieldState<string> state = tester.State<FormFieldState<string>>(Find.ByType<TextFormField>());
        state.Reset();

        Finds.Nothing(Find.Text("changedValue"));
        Finds.OneWidget(Find.Text("initialValue"));
    }

    // Regression test for https://github.com/flutter/flutter/issues/34847.
    [Fact(DisplayName = "didChange resets the text field's value to empty when passed null")]
    public void DidChangeResetsTheTextFieldsValueToEmptyWhenPassedNull()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new Center(child: new TextFormField()))));

        tester.EnterText(Find.ByType<TextFormField>(), "changedValue");
        tester.Pump();
        Finds.OneWidget(Find.Text("changedValue"));

        FormFieldState<string> state = tester.State<FormFieldState<string>>(Find.ByType<TextFormField>());
        state.DidChange(null);

        Finds.Nothing(Find.Text("changedValue"));
        Finds.OneWidget(Find.Text(""));
    }

    // Regression test for https://github.com/flutter/flutter/issues/34847.
    [Fact(DisplayName = "reset resets the text field's value to empty when initialValue is null")]
    public void ResetResetsTheTextFieldsValueToEmptyWhenInitialValueIsNull()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new Center(child: new TextFormField()))));

        tester.EnterText(Find.ByType<TextFormField>(), "changedValue");
        tester.Pump();
        Finds.OneWidget(Find.Text("changedValue"));

        FormFieldState<string> state = tester.State<FormFieldState<string>>(Find.ByType<TextFormField>());
        state.Reset();

        Finds.Nothing(Find.Text("changedValue"));
        Finds.OneWidget(Find.Text(""));
    }

    // Regression test for https://github.com/flutter/flutter/issues/54472.
    [Fact(DisplayName = "didChange changes text fields value")]
    public void DidChangeChangesTextFieldsValue()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextFormField(initialValue: "initialValue")))));

        Finds.OneWidget(Find.Text("initialValue"));

        FormFieldState<string> state = tester.State<FormFieldState<string>>(Find.ByType<TextFormField>());
        state.DidChange("changedValue");

        Finds.Nothing(Find.Text("initialValue"));
        Finds.OneWidget(Find.Text("changedValue"));
    }

    [Fact(DisplayName = "onChanged callbacks value and FormFieldState.value are sync")]
    public void OnChangedCallbacksValueAndFormFieldStateValueAreSync()
    {
        FrameworkDartTester tester = Tester;
        bool called = false;

        FormFieldState<string> state = null!;

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextFormField(
                            onChanged: value =>
                            {
                                called = true;
                                Assert.Equal(state.Value, value);
                            })))));

        state = tester.State<FormFieldState<string>>(Find.ByType<TextFormField>());

        tester.EnterText(Find.ByType<TextField>(), "Soup");

        Assert.True(called);
    }

    [Fact(DisplayName = "autofillHints is passed to super")]
    public void AutofillHintsIsPassedToSuper()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new TextFormField(autofillHints: [AutofillHints.CountryName])))));

        TextField widget = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal([AutofillHints.CountryName], widget.AutofillHints);
    }

    [Fact(DisplayName = "autovalidateMode is passed to super")]
    public void AutovalidateModeIsPassedToSuper2()
    {
        FrameworkDartTester tester = Tester;
        int validateCalled = 0;

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Scaffold(
                        body: new TextFormField(
                            autovalidateMode: AutovalidateMode.OnUserInteraction,
                            validator: value =>
                            {
                                validateCalled++;
                                return null;
                            })))));

        Assert.Equal(0, validateCalled);
        tester.EnterText(Find.ByType<TextField>(), "a");
        tester.Pump();
        Assert.Equal(1, validateCalled);
    }

    [Fact(DisplayName = "textSelectionControls is passed to super")]
    public void TextSelectionControlsIsPassedToSuper()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Scaffold(
                        body: new TextFormField(selectionControls: MaterialTextSelectionControls.Instance)))));

        TextField widget = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal(MaterialTextSelectionControls.Instance, widget.SelectionControls);
    }

    [Fact(DisplayName = "TextFormField respects hintTextDirection")]
    public void TextFormFieldRespectsHintTextDirection()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Directionality(
                        textDirection: TextDirection.Rtl,
                        child: new TextFormField(
                            decoration: new InputDecoration(
                                border: new OutlineInputBorder(),
                                labelText: "Some Label",
                                hintText: "Some Hint",
                                hintTextDirection: TextDirection.Ltr))))));

        Finder hintTextFinder = Find.Text("Some Hint");

        Text hintText = tester.FirstWidget<Text>(hintTextFinder);
        Assert.Equal(TextDirection.Ltr, hintText.TextDirection);

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Directionality(
                        textDirection: TextDirection.Rtl,
                        child: new TextFormField(
                            decoration: new InputDecoration(
                                border: new OutlineInputBorder(),
                                labelText: "Some Label",
                                hintText: "Some Hint"))))));

        BuildContext context = tester.Element(hintTextFinder);
        TextDirection textDirection = Directionality.Of(context);
        Assert.Equal(TextDirection.Rtl, textDirection);
    }

    [Fact(DisplayName = "Passes scrollController to underlying TextField")]
    public void PassesScrollControllerToUnderlyingTextField()
    {
        FrameworkDartTester tester = Tester;
        var scrollController = new ScrollController();
        AddTearDown(scrollController.Dispose);

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new TextFormField(scrollController: scrollController)))));

        Finder textFieldFinder = Find.ByType<TextField>();
        Finds.OneWidget(textFieldFinder);

        TextField textFieldWidget = tester.Widget<TextField>(textFieldFinder);
        Assert.Equal(scrollController, textFieldWidget.ScrollController);
    }

    [DebugOnlyFact(DisplayName = "TextFormField changes mouse cursor when hovered")]
    public void TextFormFieldChangesMouseCursorWhenHovered()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new MouseRegion(
                        cursor: SystemMouseCursors.Forbidden,
                        child: new TextFormField(mouseCursor: SystemMouseCursors.Grab)))));

        // Center, which is within the area
        Offset center = tester.GetCenter(Find.ByType<TextFormField>());
        // Top left, which is also within the area
        Offset edge = tester.GetTopLeft(Find.ByType<TextFormField>()) + new Offset(1, 1);

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: center);

        tester.Pump();

        Assert.Equal(
            SystemMouseCursors.Grab,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));

        // Test default cursor
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new MouseRegion(cursor: SystemMouseCursors.Forbidden, child: new TextFormField()))));

        Assert.Equal(
            SystemMouseCursors.Text,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
        gesture.MoveTo(edge);
        Assert.Equal(
            SystemMouseCursors.Text,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
        gesture.MoveTo(center);

        // Test default cursor when disabled
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new MouseRegion(
                        cursor: SystemMouseCursors.Forbidden,
                        child: new TextFormField(enabled: false)))));

        Assert.Equal(
            SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
        gesture.MoveTo(edge);
        Assert.Equal(
            SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
        gesture.MoveTo(center);
    }

    // Regression test for https://github.com/flutter/flutter/issues/101587.
    [Theory(DisplayName = "Right clicking menu behavior")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void RightClickingMenuBehavior(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        var controller = new TextEditingController(text: "blah1 blah2");
        AddTearDown(controller.Dispose);
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextFormField(controller: controller)))));

        // Initially, the menu is not shown and there is no selection.
        Finds.Nothing(Find.ByType<CupertinoButton>());
        Assert.Equal(new TextSelection(BaseOffset: -1, ExtentOffset: -1), controller.Selection);

        Offset midBlah1 = TextOffsetToPosition(tester, 2);
        Offset midBlah2 = TextOffsetToPosition(tester, 8);

        // Right click the second word.
        TestGesture gesture = tester.StartGesture(
            midBlah2,
            kind: PointerDeviceKind.Mouse,
            buttons: PointerButtons.Secondary);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
                Assert.Equal(new TextSelection(BaseOffset: 6, ExtentOffset: 11), controller.Selection);
                Finds.OneWidget(Find.Text("Cut"));
                Finds.OneWidget(Find.Text("Copy"));
                Finds.OneWidget(Find.Text("Paste"));
                break;
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
                Assert.Equal(TextSelection.Collapsed(offset: 8), controller.Selection);
                Finds.Nothing(Find.Text("Cut"));
                Finds.Nothing(Find.Text("Copy"));
                Finds.OneWidget(Find.Text("Paste"));
                Finds.OneWidget(Find.Text("Select all"));
                break;
        }

        // Right click the first word.
        gesture.Down(midBlah1);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
                Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 5), controller.Selection);
                Finds.OneWidget(Find.Text("Cut"));
                Finds.OneWidget(Find.Text("Copy"));
                Finds.OneWidget(Find.Text("Paste"));
                break;
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
                Assert.Equal(TextSelection.Collapsed(offset: 8), controller.Selection);
                Finds.Nothing(Find.Text("Cut"));
                Finds.Nothing(Find.Text("Copy"));
                Finds.Nothing(Find.Text("Paste"));
                Finds.Nothing(Find.Text("Select all"));
                break;
        }
    }

    [Fact(DisplayName = "spellCheckConfiguration passes through to EditableText")]
    public void SpellCheckConfigurationPassesThroughToEditableText()
    {
        FrameworkDartTester tester = Tester;
        var mySpellCheckConfiguration = new SpellCheckConfiguration(
            spellCheckService: new DefaultSpellCheckService(),
            misspelledTextStyle: TextField.MaterialMisspelledTextStyle);

        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new TextFormField(spellCheckConfiguration: mySpellCheckConfiguration))));

        Finds.OneWidget(Find.ByType<EditableText>());

        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());

        // Can't do equality comparison on spellCheckConfiguration itself because it
        // will have been copied.
        Assert.Equal(
            mySpellCheckConfiguration.SpellCheckService,
            editableText.SpellCheckConfiguration?.SpellCheckService);
        Assert.Equal(
            mySpellCheckConfiguration.MisspelledTextStyle,
            editableText.SpellCheckConfiguration?.MisspelledTextStyle);
    }

    [Fact(DisplayName = "magnifierConfiguration passes through to EditableText")]
    public void MagnifierConfigurationPassesThroughToEditableText()
    {
        FrameworkDartTester tester = Tester;
        var myTextMagnifierConfiguration = new TextMagnifierConfiguration(
            magnifierBuilder: (context, controller, notifier) =>
            {
                return new Placeholder();
            });

        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new TextFormField(magnifierConfiguration: myTextMagnifierConfiguration))));

        Finds.OneWidget(Find.ByType<EditableText>());

        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.Equal(myTextMagnifierConfiguration, editableText.MagnifierConfiguration);
    }

    [Fact(DisplayName = "Passes undoController to undoController TextField")]
    public void PassesUndoControllerToUndoControllerTextField()
    {
        FrameworkDartTester tester = Tester;
        var undoController = new UndoHistoryController(value: UndoHistoryValue.Empty);
        AddTearDown(undoController.Dispose);

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new TextFormField(undoController: undoController)))));

        Finder textFieldFinder = Find.ByType<TextField>();
        Finds.OneWidget(textFieldFinder);

        TextField textFieldWidget = tester.Widget<TextField>(textFieldFinder);
        Assert.Equal(undoController, textFieldWidget.UndoController);
    }

    [Fact(DisplayName = "Passes cursorOpacityAnimates to cursorOpacityAnimates TextField")]
    public void PassesCursorOpacityAnimatesToCursorOpacityAnimatesTextField()
    {
        FrameworkDartTester tester = Tester;
        bool cursorOpacityAnimates = true;

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new TextFormField(cursorOpacityAnimates: cursorOpacityAnimates)))));

        Finder textFieldFinder = Find.ByType<TextField>();
        Finds.OneWidget(textFieldFinder);

        TextField textFieldWidget = tester.Widget<TextField>(textFieldFinder);
        Assert.Equal(cursorOpacityAnimates, textFieldWidget.CursorOpacityAnimates);
    }

    [Fact(DisplayName = "Passes contentInsertionConfiguration to contentInsertionConfiguration TextField")]
    public void PassesContentInsertionConfigurationToContentInsertionConfigurationTextField()
    {
        FrameworkDartTester tester = Tester;
        var contentInsertionConfiguration = new ContentInsertionConfiguration(
            onContentInserted: value =>
            {
            });

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextFormField(contentInsertionConfiguration: contentInsertionConfiguration)))));

        Finder textFieldFinder = Find.ByType<TextField>();
        Finds.OneWidget(textFieldFinder);

        TextField textFieldWidget = tester.Widget<TextField>(textFieldFinder);
        Assert.Equal(contentInsertionConfiguration, textFieldWidget.ContentInsertionConfiguration);
    }

    [Fact(DisplayName = "Passes clipBehavior to clipBehavior TextField")]
    public void PassesClipBehaviorToClipBehaviorTextField()
    {
        FrameworkDartTester tester = Tester;
        Clip clipBehavior = Clip.AntiAlias;

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextFormField(clipBehavior: clipBehavior)))));

        Finder textFieldFinder = Find.ByType<TextField>();
        Finds.OneWidget(textFieldFinder);

        TextField textFieldWidget = tester.Widget<TextField>(textFieldFinder);
        Assert.Equal(clipBehavior, textFieldWidget.ClipBehavior);
    }

    [Fact(DisplayName = "Passes scribbleEnabled to scribbleEnabled TextField")]
    public void PassesScribbleEnabledToScribbleEnabledTextField()
    {
        FrameworkDartTester tester = Tester;
        bool scribbleEnabled = false;

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new TextFormField(scribbleEnabled: scribbleEnabled)))));

        Finder textFieldFinder = Find.ByType<TextField>();
        Finds.OneWidget(textFieldFinder);

        TextField textFieldWidget = tester.Widget<TextField>(textFieldFinder);
        Assert.Equal(scribbleEnabled, textFieldWidget.ScribbleEnabled);
    }

    [Fact(DisplayName = "Passes canRequestFocus to canRequestFocus TextField")]
    public void PassesCanRequestFocusToCanRequestFocusTextField()
    {
        FrameworkDartTester tester = Tester;
        bool canRequestFocus = false;

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new TextFormField(canRequestFocus: canRequestFocus)))));

        Finder textFieldFinder = Find.ByType<TextField>();
        Finds.OneWidget(textFieldFinder);

        TextField textFieldWidget = tester.Widget<TextField>(textFieldFinder);
        Assert.Equal(canRequestFocus, textFieldWidget.CanRequestFocus);
    }

    [Fact(DisplayName = "Passes onAppPrivateCommand to onAppPrivateCommand TextField")]
    public void PassesOnAppPrivateCommandToOnAppPrivateCommandTextField()
    {
        FrameworkDartTester tester = Tester;
        AppPrivateCommandCallback onAppPrivateCommand = (_, _) =>
        {
        };

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new TextFormField(onAppPrivateCommand: onAppPrivateCommand)))));

        Finder textFieldFinder = Find.ByType<TextField>();
        Finds.OneWidget(textFieldFinder);

        TextField textFieldWidget = tester.Widget<TextField>(textFieldFinder);
        Assert.Equal(onAppPrivateCommand, textFieldWidget.OnAppPrivateCommand);
    }

    [Fact(DisplayName = "Passes selectionHeightStyle to selectionHeightStyle TextField")]
    public void PassesSelectionHeightStyleToSelectionHeightStyleTextField()
    {
        FrameworkDartTester tester = Tester;
        BoxHeightStyle selectionHeightStyle = BoxHeightStyle.Max;

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new TextFormField(selectionHeightStyle: selectionHeightStyle)))));

        Finder textFieldFinder = Find.ByType<TextField>();
        Finds.OneWidget(textFieldFinder);

        TextField textFieldWidget = tester.Widget<TextField>(textFieldFinder);
        Assert.Equal(selectionHeightStyle, textFieldWidget.SelectionHeightStyle);
    }

    [Fact(DisplayName = "Passes selectionWidthStyle to selectionWidthStyle TextField")]
    public void PassesSelectionWidthStyleToSelectionWidthStyleTextField()
    {
        FrameworkDartTester tester = Tester;
        BoxWidthStyle selectionWidthStyle = BoxWidthStyle.Max;

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new TextFormField(selectionWidthStyle: selectionWidthStyle)))));

        Finder textFieldFinder = Find.ByType<TextField>();
        Finds.OneWidget(textFieldFinder);

        TextField textFieldWidget = tester.Widget<TextField>(textFieldFinder);
        Assert.Equal(selectionWidthStyle, textFieldWidget.SelectionWidthStyle);
    }

    [Fact(DisplayName = "Passes dragStartBehavior to dragStartBehavior TextField")]
    public void PassesDragStartBehaviorToDragStartBehaviorTextField()
    {
        FrameworkDartTester tester = Tester;
        DragStartBehavior dragStartBehavior = DragStartBehavior.Down;

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new TextFormField(dragStartBehavior: dragStartBehavior)))));

        Finder textFieldFinder = Find.ByType<TextField>();
        Finds.OneWidget(textFieldFinder);

        TextField textFieldWidget = tester.Widget<TextField>(textFieldFinder);
        Assert.Equal(dragStartBehavior, textFieldWidget.DragStartBehavior);
    }

    [Fact(DisplayName = "Passes onTapAlwaysCalled to onTapAlwaysCalled TextField")]
    public void PassesOnTapAlwaysCalledToOnTapAlwaysCalledTextField()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextFormField(onTapAlwaysCalled: true)))));

        Finder textFieldFinder = Find.ByType<TextField>();
        Finds.OneWidget(textFieldFinder);

        TextField textFieldWidget = tester.Widget<TextField>(textFieldFinder);
        Assert.True(textFieldWidget.OnTapAlwaysCalled);
    }

    [Fact(DisplayName = "Passes hintLocales to hintLocales TextField")]
    public void PassesHintLocalesToHintLocalesTextField()
    {
        FrameworkDartTester tester = Tester;
        List<Locale> hintLocales = [new Locale("fr", "FR")];
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextFormField(hintLocales: hintLocales)))));

        TextField textFieldWidget = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal(hintLocales, textFieldWidget.HintLocales);
    }

    [Fact(DisplayName = "Passes through enableInlinePrediction to TextField")]
    public void PassesThroughEnableInlinePredictionToTextField()
    {
        FrameworkDartTester tester = Tester;
        bool enableInlinePrediction = false;

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new TextFormField(enableInlinePrediction: enableInlinePrediction)))));

        Finder textFieldFinder = Find.ByType<TextField>();
        Finds.OneWidget(textFieldFinder);

        TextField textFieldWidget = tester.Widget<TextField>(textFieldFinder);
        Assert.Equal(enableInlinePrediction, textFieldWidget.EnableInlinePrediction);
    }

    [Fact(DisplayName = "Error color for cursor while validating")]
    public void ErrorColorForCursorWhileValidating()
    {
        FrameworkDartTester tester = Tester;
        var themeErrorColor = new Color(0xFF111111);
        var errorStyleColor = new Color(0xFF777777);
        var cursorErrorColor = new Color(0xFFBBBBBB);

        Widget BuildWidget(Color? errorStyleColor = null, Color? cursorErrorColor = null)
        {
            return new MaterialApp(
                theme: new ThemeData(colorScheme: ColorScheme.Light(error: themeErrorColor)),
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextFormField(
                            enabled: true,
                            autovalidateMode: AutovalidateMode.Always,
                            decoration: new InputDecoration(errorStyle: new TextStyle(Color: errorStyleColor)),
                            cursorErrorColor: cursorErrorColor,
                            validator: value =>
                            {
                                return "Please enter value";
                            }))));
        }

        void RunTest(Widget widget, Color expectedColor)
        {
            tester.PumpWidget(widget);
            tester.EnterText(Find.ByType<TextField>(), "a");
            EditableText textField = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
            tester.Pump();
            Assert.Equal(expectedColor, textField.CursorColor);
        }

        RunTest(BuildWidget(), expectedColor: themeErrorColor);
        RunTest(BuildWidget(errorStyleColor: errorStyleColor), expectedColor: errorStyleColor);
        RunTest(BuildWidget(cursorErrorColor: cursorErrorColor), expectedColor: cursorErrorColor);
        RunTest(
            BuildWidget(errorStyleColor: errorStyleColor, cursorErrorColor: cursorErrorColor),
            expectedColor: cursorErrorColor);
    }

    [Fact(DisplayName = "TextFormField onChanged is called when the form is reset")]
    public void TextFormFieldOnChangedIsCalledWhenTheFormIsReset()
    {
        FrameworkDartTester tester = Tester;
        // Regression test for https://github.com/flutter/flutter/issues/123009.
        var stateKey = new LabeledGlobalKey<FormFieldState<string>>(null);
        var formKey = new LabeledGlobalKey<FormState>(null);
        string value = "initialValue";

        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(
                    body: new Form(
                        key: formKey,
                        child: new TextFormField(
                            key: stateKey,
                            initialValue: value,
                            onChanged: newValue =>
                            {
                                value = newValue;
                            })))));

        // Initial value is 'initialValue'.
        Assert.Equal("initialValue", stateKey.CurrentState!.Value);
        Assert.Equal("initialValue", value);

        // Change value to 'changedValue'.
        tester.EnterText(Find.ByType<TextField>(), "changedValue");
        Assert.Equal("changedValue", stateKey.CurrentState!.Value);
        Assert.Equal("changedValue", value);

        // Should be back to 'initialValue' when the form is reset.
        formKey.CurrentState!.Reset();
        tester.Pump();
        Assert.Equal("initialValue", stateKey.CurrentState!.Value);
        Assert.Equal("initialValue", value);
    }

    [Fact(DisplayName = "isValid returns false when forceErrorText is set and will change error display")]
    public void IsValidReturnsFalseWhenForceErrorTextIsSetAndWillChangeErrorDisplay()
    {
        FrameworkDartTester tester = Tester;
        var fieldKey1 = new LabeledGlobalKey<FormFieldState<string>>(null);
        var fieldKey2 = new LabeledGlobalKey<FormFieldState<string>>(null);
        const string forceErrorText = "Forcing error.";
        const string validString = "Valid string";
        string? Validator(string? s) => s == validString ? null : "Error text";

        tester.PumpWidget(
            new MaterialApp(
                home: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new Directionality(
                        textDirection: TextDirection.Ltr,
                        child: new Center(
                            child: new MaterialWidget(
                                child: new Form(
                                    child: new ListView(children: [
                                        new TextFormField(
                                            key: fieldKey1,
                                            initialValue: validString,
                                            validator: Validator,
                                            autovalidateMode: AutovalidateMode.Disabled),
                                        new TextFormField(
                                            key: fieldKey2,
                                            initialValue: "",
                                            forceErrorText: forceErrorText,
                                            validator: Validator,
                                            autovalidateMode: AutovalidateMode.Disabled)
                                    ]))))))));

        Assert.True(fieldKey1.CurrentState!.IsValid);
        Assert.False(fieldKey1.CurrentState!.HasError);
        Assert.False(fieldKey2.CurrentState!.IsValid);
        Assert.True(fieldKey2.CurrentState!.HasError);
    }

    [Fact(DisplayName = "forceErrorText will override InputDecoration.error when both are provided")]
    public void ForceErrorTextWillOverrideInputDecorationErrorWhenBothAreProvided()
    {
        FrameworkDartTester tester = Tester;
        const string forceErrorText = "Forcing error";
        const string decorationErrorText = "Decoration";

        tester.PumpWidget(
            new MaterialApp(
                home: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new Directionality(
                        textDirection: TextDirection.Ltr,
                        child: new Center(
                            child: new MaterialWidget(
                                child: new Form(
                                    child: new TextFormField(
                                        forceErrorText: forceErrorText,
                                        decoration: new InputDecoration(errorText: decorationErrorText)))))))));

        Finds.OneWidget(Find.Text(forceErrorText));
        Finds.Nothing(Find.Text(decorationErrorText));
    }

    // Regression test for https://github.com/flutter/flutter/issues/135292.
    [Fact(DisplayName = "Widget returned by errorBuilder is shown")]
    public void WidgetReturnedByErrorBuilderIsShown()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextFormField(
                            autovalidateMode: AutovalidateMode.Always,
                            validator: value => "validation error",
                            errorBuilder: (context, errorText) => new Text($"**{errorText}**"))))));

        tester.Pump();

        Finds.OneWidget(Find.Text("**validation error**"));
    }

    [Fact(DisplayName = "TextFormField asserts when both errorBuilder and decoration.errorText are provided")]
    public void TextFormFieldAssertsWhenBothErrorBuilderAndDecorationErrorTextAreProvided()
    {
        FrameworkDartTester tester = Tester;
        Assert.ThrowsAny<Exception>(
            () => new TextFormField(
                decoration: new InputDecoration(errorText: "Decoration error"),
                errorBuilder: (context, errorText) =>
                {
                    return new Text(errorText);
                }));
    }

    // Regression test for https://github.com/flutter/flutter/issues/176391.
    [Fact(DisplayName = "TextFormField can inherit decoration from local InputDecorationThemeData")]
    public void TextFormFieldCanInheritDecorationFromLocalInputDecorationThemeData()
    {
        FrameworkDartTester tester = Tester;
        var decoration = new InputDecoration(labelText: "Label");
        var decorationTheme = new InputDecorationThemeData(labelStyle: new TextStyle(Color: MaterialColors.Green));

        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(
                    body: new InputDecorationTheme(
                        data: decorationTheme,
                        child: new TextFormField(decoration: decoration)))));

        InputDecorator decorator = tester.Widget<InputDecorator>(Find.ByType<InputDecorator>());
        InputDecoration expectedDecoration = decoration.ApplyDefaults(decorationTheme).CopyWith(
            enabled: true,
            hintMaxLines: 1);
        Assert.Equal(expectedDecoration, decorator.Decoration);
    }

    [Fact(DisplayName = "TextFormField does not crash at zero area")]
    public void TextFormFieldDoesNotCrashAtZeroArea()
    {
        FrameworkDartTester tester = Tester;
        tester.View.PhysicalSize = Size.Zero;
        var controller = new TextEditingController(text: "X");
        AddTearDown(tester.View.Reset);
        AddTearDown(controller.Dispose);
        tester.PumpWidget(
            new MaterialApp(home: new Scaffold(body: new Center(child: new TextFormField(controller: controller)))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<TextFormField>()));
        controller.Selection = TextSelection.Collapsed(offset: 0);
        tester.Pump();
    }

    // Regression test for https://github.com/flutter/flutter/issues/180056.
    [Fact(DisplayName = "TextFormField resets to initial value after setState")]
    public void TextFormFieldResetsToInitialValueAfterSetState()
    {
        FrameworkDartTester tester = Tester;
        var formKey = new LabeledGlobalKey<FormState>(null);
        var controller = new TextEditingController(text: "Initial Value");
        AddTearDown(controller.Dispose);

        StateSetter setState = null!;

        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(
                    body: new StatefulBuilder(builder: (context, setter) =>
                    {
                        setState = setter;
                        return new Form(key: formKey, child: new TextFormField(controller: controller));
                    }))));

        tester.EnterText(Find.ByType<TextFormField>(), "Changed");
        tester.Pump();
        Assert.Equal("Changed", controller.Text);

        setState(() =>
        {
        });
        tester.Pump();

        formKey.CurrentState!.Reset();
        tester.Pump();

        Assert.Equal("Initial Value", controller.Text);
    }
}
