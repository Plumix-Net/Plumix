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

// Dart parity source: material_ui/test/text_field_test.dart
[Collection(SchedulerTestCollection.Name)]
public sealed class TextFieldToolbarDartParityTests : TextFieldDartTestBase
{
    [Fact(DisplayName = "Live Text button shows and hides correctly when LiveTextStatus changes")]
    public void LiveTextButtonShowsAndHidesCorrectlyWhenLiveTextStatusChanges()
    {
        FrameworkDartTester tester = Tester;
        var liveTextInputTester = new LiveTextInputTester();
        AddTearDown(liveTextInputTester.Dispose);
        TextEditingController controller = NewTextEditingController();
        Key key = new ValueKey<string>("TextField");
        FocusNode focusNode = NewFocusNode();
        Widget app = new MaterialApp(
            theme: new ThemeData(platform: TargetPlatform.IOS),
            home: new Scaffold(
                body: new Center(child: new TextField(key: key, controller: controller, focusNode: focusNode))));

        liveTextInputTester.MockLiveTextInputEnabled = true;
        tester.PumpWidget(app);
        focusNode.RequestFocus();
        tester.PumpAndSettle();

        Finder textFinder = Find.ByType<EditableText>();
        tester.LongPress(textFinder);
        tester.PumpAndSettle();
        Finds.OneWidget(FindLiveTextButton());

        liveTextInputTester.MockLiveTextInputEnabled = false;
        tester.LongPress(textFinder);
        tester.PumpAndSettle();
        Finds.Nothing(FindLiveTextButton());
    }

    [Fact(DisplayName = "text field selection toolbar should hide when the user starts typing")]
    public void TextFieldSelectionToolbarShouldHideWhenTheUserStartsTyping()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(
                    body: new Center(
                        child: SizedBox.Square(
                            dimension: 100.0,
                            child: new TextField(decoration: new InputDecoration(hintText: "Placeholder")))))));

        tester.ShowKeyboard(Find.ByType<TextField>());

        const string testValue = "A B C";
        tester.TestTextInput.UpdateEditingValue(new TextEditingValue(text: testValue));
        tester.Pump();

        // The selectWordsInRange with SelectionChangedCause.tap seems to be needed to show the toolbar.
        // (This is true even if we provide selection parameter to the TextEditingValue above.)
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        state.RenderEditableObject.SelectWordsInRange(from: Offset.Zero, cause: SelectionChangedCause.Tap);

        Assert.True(state.ShowToolbar());

        // This is needed for the AnimatedOpacity to turn from 0 to 1 so the toolbar is visible.
        tester.PumpAndSettle();

        // Sanity check that the toolbar widget exists.
        Finds.OneWidget(Find.Text("Paste"));

        const string newValue = "A B C D";
        tester.TestTextInput.UpdateEditingValue(new TextEditingValue(text: newValue));
        tester.Pump();

        Assert.False(state.SelectionOverlay!.ToolbarIsVisible);
    }

    [Fact(DisplayName = "Composing change does not hide selection handle caret")]
    public void ComposingChangeDoesNotHideSelectionHandleCaret()
    {
        FrameworkDartTester tester = Tester;
        // Regression test for https://github.com/flutter/flutter/issues/108673
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(OverlayWith(child: new TextField(controller: controller)));

        const string testValue = "I Love Flutter!";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        Assert.Equal(testValue, controller.Value.Text);
        SkipPastScrollingAnimation(tester);

        // Handle not shown.
        Assert.True(controller.Selection.IsCollapsed);
        Finder fadeFinder = Find.ByType<FadeTransition>();
        FadeTransition handle = tester.Widget<FadeTransition>(fadeFinder.At(0));
        Assert.Equal(0.0, handle.Opacity.Value);

        // Tap on the text field to show the handle.
        tester.Tap(Find.ByType<TextField>());
        tester.PumpAndSettle();

        Finds.NWidgets(fadeFinder, 1);
        handle = tester.Widget<FadeTransition>(fadeFinder.At(0));
        Assert.Equal(1.0, handle.Opacity.Value);
        RenderObject handleRenderObjectBegin = tester.RenderObject<RenderObject>(fadeFinder.At(0));

        Assert.Equal(
            new TextEditingValue(
                text: "I Love Flutter!",
                selection: TextSelection.Collapsed(offset: 15, affinity: TextAffinity.Upstream)),
            controller.Value);

        // Simulate text composing change.
        tester.TestTextInput.UpdateEditingValue(
            controller.Value.CopyWith(composing: new TextRange(Start: 7, End: 15)));
        SkipPastScrollingAnimation(tester);

        Assert.Equal(
            new TextEditingValue(
                text: "I Love Flutter!",
                selection: TextSelection.Collapsed(offset: 15, affinity: TextAffinity.Upstream),
                composing: new TextRange(Start: 7, End: 15)),
            controller.Value);

        // Handle still shown.
        Assert.True(controller.Selection.IsCollapsed);
        handle = tester.Widget<FadeTransition>(fadeFinder.At(0));
        Assert.Equal(1.0, handle.Opacity.Value);

        // Simulate text composing and affinity change.
        tester.TestTextInput.UpdateEditingValue(
            controller.Value.CopyWith(
                selection: controller.Value.Selection.CopyWith(affinity: TextAffinity.Downstream),
                composing: new TextRange(Start: 8, End: 15)));
        SkipPastScrollingAnimation(tester);

        Assert.Equal(
            new TextEditingValue(
                text: "I Love Flutter!",
                selection: TextSelection.Collapsed(offset: 15, affinity: TextAffinity.Upstream),
                composing: new TextRange(Start: 8, End: 15)),
            controller.Value);

        // Handle still shown.
        Assert.True(controller.Selection.IsCollapsed);
        handle = tester.Widget<FadeTransition>(fadeFinder.At(0));
        Assert.Equal(1.0, handle.Opacity.Value);

        RenderObject handleRenderObjectEnd = tester.RenderObject<RenderObject>(fadeFinder.At(0));
        // The RenderObject sub-tree should not be unmounted.
        Assert.True(ReferenceEquals(handleRenderObjectBegin, handleRenderObjectEnd));
    }

    [Fact(DisplayName = "can use the desktop cut/copy/paste buttons on Mac")]
    public void CanUseTheDesktopCutCopyPasteButtonsOnMac()
    {
        SetPlatform(TargetPlatform.MacOS);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "blah1 blah2");
        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField(controller: controller))));

        // Initially, the menu is not shown and there is no selection.
        ExpectNoCupertinoToolbar();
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
        Finds.OneWidget(Find.Text("Cut"));
        Finds.OneWidget(Find.Text("Copy"));
        Finds.OneWidget(Find.Text("Paste"));

        // Copy the first word.
        tester.Tap(Find.Text("Copy"));
        tester.PumpAndSettle();
        Assert.Equal("blah1 blah2", controller.Text);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 5), controller.Selection);
        ExpectNoCupertinoToolbar();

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
        ExpectNoCupertinoToolbar();
    }

    [Theory(DisplayName = "can use the desktop cut/copy/paste buttons on Windows and Linux")]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    public void CanUseTheDesktopCutCopyPasteButtonsOnWindowsAndLinux(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "blah1 blah2");
        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField(controller: controller))));

        // Initially, the menu is not shown and there is no selection.
        ExpectNoCupertinoToolbar();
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
        ExpectNoCupertinoToolbar();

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
        ExpectNoCupertinoToolbar();
    }

    [Fact(DisplayName = "text field selection toolbar renders correctly inside opacity")]
    public void TextFieldSelectionToolbarRendersCorrectlyInsideOpacity()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new Scaffold(
                    body: new Center(
                        child: SizedBox.Square(
                            dimension: 100.0,
                            child: new Opacity(
                                opacity: 0.5,
                                child: new TextField(decoration: new InputDecoration(hintText: "Placeholder"))))))));

        tester.ShowKeyboard(Find.ByType<TextField>());

        const string testValue = "A B C";
        tester.TestTextInput.UpdateEditingValue(new TextEditingValue(text: testValue));
        tester.Pump();

        // The selectWordsInRange with SelectionChangedCause.tap seems to be needed to show the toolbar.
        // (This is true even if we provide selection parameter to the TextEditingValue above.)
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        state.RenderEditableObject.SelectWordsInRange(from: Offset.Zero, cause: SelectionChangedCause.Tap);

        Assert.True(state.ShowToolbar());

        // This is needed for the AnimatedOpacity to turn from 0 to 1 so the toolbar is visible.
        tester.PumpAndSettle();
        tester.Pump(TimeSpan.FromSeconds(1));

        // Sanity check that the toolbar widget exists.
        Finds.OneWidget(Find.Text("Paste"));

        // Dart compares the overlay with a golden here.
    }

    [Theory(DisplayName = "text field toolbar options correctly changes options")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void TextFieldToolbarOptionsCorrectlyChangesOptions(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        // On iOS/iPadOS, during a tap we select the edge of the word closest to the tap.
        // On macOS, we select the precise position of the tap.
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextField(
                            controller: controller,
                            toolbarOptions: new ToolbarOptions(Copy: true))))));

        // This tap just puts the cursor somewhere different than where the double
        // tap will occur to test that the double tap moves the existing cursor first.
        tester.TapAt(TextOffsetToPosition(tester, 3));
        tester.Pump(TimeSpan.FromMilliseconds(500));

        tester.TapAt(TextOffsetToPosition(tester, 8));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        // First tap moved the cursor.
        Assert.Equal(TextSelection.Collapsed(offset: 8), controller.Selection);
        tester.TapAt(TextOffsetToPosition(tester, 8));
        tester.Pump();

        // Second tap selects the word around the cursor.
        Assert.Equal(new TextSelection(BaseOffset: 8, ExtentOffset: 12), controller.Selection);

        // Selected text shows 'Copy', and not 'Paste', 'Cut', 'Select All'.
        Finds.Nothing(Find.Text("Paste"));
        Finds.OneWidget(Find.Text("Copy"));
        Finds.Nothing(Find.Text("Cut"));
        Finds.Nothing(Find.Text("Select All"));
    }

    [Theory(DisplayName = "text field toolbar options correctly changes options")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    public void TextFieldToolbarOptionsCorrectlyChangesOptions2(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextField(
                            controller: controller,
                            toolbarOptions: new ToolbarOptions(Copy: true))))));

        Offset pos = TextOffsetToPosition(tester, 9); // Index of 'P|eel'

        tester.TapAt(pos);
        tester.Pump(TimeSpan.FromMilliseconds(50));

        tester.TapAt(pos);
        tester.Pump();

        // Selected text shows 'Copy', and not 'Paste', 'Cut', 'Select all'.
        Finds.Nothing(Find.Text("Paste"));
        Finds.OneWidget(Find.Text("Copy"));
        Finds.Nothing(Find.Text("Cut"));
        Finds.Nothing(Find.Text("Select all"));
    }

    [Theory(DisplayName = "does not paint toolbar when no options available")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void DoesNotPaintToolbarWhenNoOptionsAvailable(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField(readOnly: true))));

        tester.Tap(Find.ByType<TextField>());
        tester.Pump(TimeSpan.FromMilliseconds(50));

        tester.Tap(Find.ByType<TextField>());
        // Wait for context menu to be built.
        tester.PumpAndSettle();

        Finds.Nothing(Find.ByType<CupertinoTextSelectionToolbar>());
    }

    [Theory(DisplayName = "text field build empty toolbar when no options available")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    public void TextFieldBuildEmptyToolbarWhenNoOptionsAvailable(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField(readOnly: true))));

        tester.Tap(Find.ByType<TextField>());
        tester.Pump(TimeSpan.FromMilliseconds(50));

        tester.Tap(Find.ByType<TextField>());
        // Wait for context menu to be built.
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByType<AdaptiveTextSelectionToolbar>());
        SizedBox sizedBox = tester.Widget<SizedBox>(
            Find.Descendant(of: Find.ByType<AdaptiveTextSelectionToolbar>(), matching: Find.ByType<SizedBox>()));
        Assert.Equal(0.0, sizedBox.Width);
        Assert.Equal(0.0, sizedBox.Height);
    }

    [Fact(DisplayName = "Can use selection toolbar")]
    public void CanUseSelectionToolbar()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(OverlayWith(child: new TextField(controller: controller)));

        const string testValue = "abc def ghi";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        SkipPastScrollingAnimation(tester);

        // Tap the selection handle to bring up the "paste / select all" menu.
        tester.TapAt(TextOffsetToPosition(tester, testValue.IndexOf("e", StringComparison.Ordinal)));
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

        // Select all should select all the text.
        tester.Tap(Find.Text("Select all"));
        tester.Pump();
        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(testValue.Length, controller.Selection.ExtentOffset);

        // Copy should reset the selection.
        tester.Tap(Find.Text("Copy"));
        SkipPastScrollingAnimation(tester);
        Assert.True(controller.Selection.IsCollapsed);

        // Tap again to bring back the menu.
        tester.TapAt(TextOffsetToPosition(tester, testValue.IndexOf("e", StringComparison.Ordinal)));
        tester.Pump();
        // Allow time for handle to appear and double tap to time out.
        tester.Pump(TimeSpan.FromMilliseconds(300));
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(testValue.IndexOf("e", StringComparison.Ordinal), controller.Selection.BaseOffset);
        Assert.Equal(testValue.IndexOf("e", StringComparison.Ordinal), controller.Selection.ExtentOffset);
        renderEditable = FindRenderEditable(tester);
        endpoints = Globalize(renderEditable.GetEndpointsForSelection(controller.Selection), renderEditable);
        tester.TapAt(endpoints[0].Point + new Offset(1.0, 1.0));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200)); // skip past the frame where the opacity is zero
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(testValue.IndexOf("e", StringComparison.Ordinal), controller.Selection.BaseOffset);
        Assert.Equal(testValue.IndexOf("e", StringComparison.Ordinal), controller.Selection.ExtentOffset);

        // Paste right before the 'e'.
        tester.Tap(Find.Text("Paste"));
        tester.Pump();
        Assert.Equal($"abc d{testValue}ef ghi", controller.Text);
    }

    [Fact(
        DisplayName = "Check the toolbar appears below the TextField when there is not enough space above "
            + "the TextField to show it")]
    public void CheckTheToolbarAppearsBelowTheTextFieldWhenThereIsNotEnoughSpaceAboveTheTextFieldToShowIt()
    {
        FrameworkDartTester tester = Tester;
        // Show the selection menu at the given index into the text by tapping to
        // place the cursor and then tapping on the handle.
        void ShowSelectionMenuAt(FrameworkDartTester tester, TextEditingController controller, int index)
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
        // This is a regression test for
        // https://github.com/flutter/flutter/issues/29808
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(
                    body: new Padding(insets: EdgeInsets.All(30.0), child: new TextField(controller: controller)))));

        const string testValue = "abc def ghi";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        SkipPastScrollingAnimation(tester);

        ShowSelectionMenuAt(tester, controller, testValue.IndexOf("e", StringComparison.Ordinal));

        // Verify the selection toolbar position is below the text.
        Offset toolbarTopLeft = tester.GetTopLeft(Find.Text("Select all"));
        Offset textFieldTopLeft = tester.GetTopLeft(Find.ByType<TextField>());
        Assert.True(textFieldTopLeft.Dy < toolbarTopLeft.Dy);

        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(
                    body: new Padding(insets: EdgeInsets.All(150.0), child: new TextField(controller: controller)))));

        tester.EnterText(Find.ByType<TextField>(), testValue);
        SkipPastScrollingAnimation(tester);

        ShowSelectionMenuAt(tester, controller, testValue.IndexOf("e", StringComparison.Ordinal));

        // Verify the selection toolbar position
        toolbarTopLeft = tester.GetTopLeft(Find.Text("Select all"));
        textFieldTopLeft = tester.GetTopLeft(Find.ByType<TextField>());
        Assert.True(toolbarTopLeft.Dy < textFieldTopLeft.Dy);
    }

    [Fact(DisplayName = "the toolbar adjusts its position above/below when bottom inset changes")]
    public void TheToolbarAdjustsItsPositionAboveBelowWhenBottomInsetChanges()
    {
        FrameworkDartTester tester = Tester;
        // Show the selection menu at the given index into the text by tapping to
        // place the cursor and then tapping on the handle.
        void ShowSelectionMenuAt(FrameworkDartTester tester, TextEditingController controller, int index)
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
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(
                    body: new Center(
                        child: new Padding(
                            insets: EdgeInsets.Symmetric(horizontal: 48.0),
                            child: new Column(
                                mainAxisSize: MainAxisSize.Min,
                                children: [
                                    new IntrinsicHeight(
                                        child: new TextField(controller: controller, expands: true, maxLines: null)),
                                    new SizedBox(height: 325.0)
                                ]))))));

        const string testValue = "abc def ghi";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        SkipPastScrollingAnimation(tester);

        ShowSelectionMenuAt(tester, controller, testValue.IndexOf("e", StringComparison.Ordinal));

        // Verify the selection toolbar position is above the text.
        Finds.OneWidget(Find.Text("Select all"));
        Offset toolbarTopLeft = tester.GetTopLeft(Find.Text("Select all"));
        Offset textFieldTopLeft = tester.GetTopLeft(Find.ByType<TextField>());
        Assert.True(toolbarTopLeft.Dy < textFieldTopLeft.Dy);

        // Add a viewInset tall enough to push the field to the top, where there
        // is no room to display the toolbar above. This is similar to when the
        // keyboard is shown.
        tester.View.ViewInsets = FakeViewPadding.Create(bottom: 500.0);
        AddTearDown(tester.View.Reset);
        tester.PumpAndSettle();

        // Verify the selection toolbar position is below the text.
        toolbarTopLeft = tester.GetTopLeft(Find.Text("Select all"));
        textFieldTopLeft = tester.GetTopLeft(Find.ByType<TextField>());
        Assert.True(toolbarTopLeft.Dy > textFieldTopLeft.Dy);

        // Remove the viewInset, as if the keyboard were hidden.
        tester.View.ResetViewInsets();
        tester.PumpAndSettle();

        // Verify the selection toolbar position is below the text.
        toolbarTopLeft = tester.GetTopLeft(Find.Text("Select all"));
        textFieldTopLeft = tester.GetTopLeft(Find.ByType<TextField>());
        Assert.True(toolbarTopLeft.Dy < textFieldTopLeft.Dy);
    }

    [Fact(DisplayName = "Toolbar appears in the right places in multiline inputs")]
    public void ToolbarAppearsInTheRightPlacesInMultilineInputs()
    {
        FrameworkDartTester tester = Tester;
        // Show the selection menu at the given index into the text by tapping to
        // place the cursor and then tapping on the handle.
        void ShowSelectionMenuAt(FrameworkDartTester tester, TextEditingController controller, int index)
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
        // This is a regression test for
        // https://github.com/flutter/flutter/issues/36749
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new Scaffold(
                    body: new Padding(
                        insets: EdgeInsets.All(30.0),
                        child: new TextField(controller: controller, minLines: 6, maxLines: 6)))));

        Finds.Nothing(Find.Text("Select all"));
        const string testValue = "abc\ndef\nghi\njkl\nmno\npqr";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        SkipPastScrollingAnimation(tester);

        // Show the selection menu on the first line and verify the selection
        // toolbar position is below the first line.
        ShowSelectionMenuAt(tester, controller, testValue.IndexOf("c", StringComparison.Ordinal));
        Finds.OneWidget(Find.Text("Select all"));
        Offset firstLineToolbarTopLeft = tester.GetTopLeft(Find.Text("Select all"));
        Offset firstLineTopLeft = TextOffsetToPosition(tester, testValue.IndexOf("a", StringComparison.Ordinal));
        Assert.True(firstLineTopLeft.Dy < firstLineToolbarTopLeft.Dy);

        // Show the selection menu on the second to last line and verify the
        // selection toolbar position is above that line and above the first
        // line's toolbar.
        ShowSelectionMenuAt(tester, controller, testValue.IndexOf("o", StringComparison.Ordinal));
        Finds.OneWidget(Find.Text("Select all"));
        Offset penultimateLineToolbarTopLeft = tester.GetTopLeft(Find.Text("Select all"));
        Offset penultimateLineTopLeft = TextOffsetToPosition(
            tester,
            testValue.IndexOf("p", StringComparison.Ordinal));
        Assert.True(penultimateLineToolbarTopLeft.Dy < penultimateLineTopLeft.Dy);
        Assert.True(penultimateLineToolbarTopLeft.Dy < firstLineToolbarTopLeft.Dy);

        // Show the selection menu on the last line and verify the selection
        // toolbar position is above that line and below the position of the
        // second to last line's toolbar.
        ShowSelectionMenuAt(tester, controller, testValue.IndexOf("r", StringComparison.Ordinal));
        Finds.OneWidget(Find.Text("Select all"));
        Offset lastLineToolbarTopLeft = tester.GetTopLeft(Find.Text("Select all"));
        Offset lastLineTopLeft = TextOffsetToPosition(tester, testValue.IndexOf("p", StringComparison.Ordinal));
        Assert.True(lastLineToolbarTopLeft.Dy < lastLineTopLeft.Dy);
        Assert.True(lastLineToolbarTopLeft.Dy > penultimateLineToolbarTopLeft.Dy);
    }

    [Fact(DisplayName = "Selection toolbar fades in")]
    public void SelectionToolbarFadesIn()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(OverlayWith(child: new TextField(controller: controller)));

        const string testValue = "abc def ghi";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        SkipPastScrollingAnimation(tester);

        // Tap the selection handle to bring up the "paste / select all" menu.
        tester.TapAt(TextOffsetToPosition(tester, testValue.IndexOf("e", StringComparison.Ordinal)));
        tester.Pump();
        // Allow time for the handle to appear and for a double tap to time out.
        tester.Pump(TimeSpan.FromMilliseconds(600));
        RenderEditable renderEditable = FindRenderEditable(tester);
        List<TextSelectionPoint> endpoints = Globalize(
            renderEditable.GetEndpointsForSelection(controller.Selection),
            renderEditable);
        tester.TapAt(endpoints[0].Point + new Offset(1.0, 1.0));
        // Pump an extra frame to allow the selection menu to read the clipboard.
        tester.Pump();
        tester.Pump();

        // Toolbar should fade in. Starting at 0% opacity.
        Finds.OneWidget(Find.Text("Select all"));
        Element target = tester.Element(Find.Text("Select all"));
        FadeTransition opacity = target.FindAncestorWidgetOfExactType<FadeTransition>()!;
        Assert.Equal(0.0, opacity.Opacity.Value);

        // Still fading in.
        tester.Pump(TimeSpan.FromMilliseconds(50));
        FadeTransition opacity2 = target.FindAncestorWidgetOfExactType<FadeTransition>()!;
        Assert.Same(opacity2, opacity);
        Assert.True(opacity.Opacity.Value > 0.0);
        Assert.True(opacity.Opacity.Value < 1.0);
        // End the test here to ensure the animation is properly disposed of.
    }

    [Fact(DisplayName = "An obscured TextField has correct default context menu")]
    public void AnObscuredTextFieldHasCorrectDefaultContextMenu()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(OverlayWith(child: new TextField(controller: controller, obscureText: true)));
        tester.EnterText(Find.ByType<TextField>(), "abcde fghi");
        SkipPastScrollingAnimation(tester);

        // Long press to select text.
        Offset bPos = TextOffsetToPosition(tester, 1);
        tester.LongPressAt(bPos);
        tester.PumpAndSettle();

        // Should only have paste option when whole obscure text is selected.
        Finds.OneWidget(Find.Text("Paste"));
        Finds.Nothing(Find.Text("Copy"));
        Finds.Nothing(Find.Text("Cut"));
        Finds.Nothing(Find.Text("Select all"));

        // Long press at the end
        Offset iPos = TextOffsetToPosition(tester, 10);
        Offset slightRight = iPos + new Offset(30.0, 0.0);
        tester.LongPressAt(slightRight);
        tester.PumpAndSettle();

        // Should have paste and select all options when collapse.
        Finds.OneWidget(Find.Text("Paste"));
        Finds.OneWidget(Find.Text("Select all"));
        Finds.Nothing(Find.Text("Copy"));
        Finds.Nothing(Find.Text("Cut"));
    }

    [Fact(DisplayName = "create selection overlay if none exists when toggleToolbar is called")]
    public void CreateSelectionOverlayIfNoneExistsWhenToggleToolbarIsCalled()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        // Regression test for https://github.com/flutter/flutter/issues/111660
        Widget testWidget = new MaterialApp(
            home: new Scaffold(
                appBar: new AppBar(
                    title: new Text("Test"),
                    actions: [
                        new PopupMenuButton<string>(
                            itemBuilder: context =>
                            {
                                return new HashSet<string> { "About" }
                                    .Select(value =>
                                    {
                                        return new PopupMenuItem<string>(value: value, child: new Text(value));
                                    })
                                    .ToList();
                            })]),
                body: new TextField()));

        tester.PumpWidget(testWidget);

        // Tap on TextField.
        Offset textFieldStart = tester.GetTopLeft(Find.ByType<TextField>());
        TestGesture gesture = tester.StartGesture(textFieldStart, kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromMilliseconds(300));
        gesture.Up();
        tester.PumpAndSettle();

        // Tap on 3 dot menu.
        tester.Tap(Find.ByType<PopupMenuButton<string>>());
        tester.PumpAndSettle();

        // Tap on TextField.
        gesture.Down(textFieldStart);
        tester.Pump(TimeSpan.FromMilliseconds(300));
        gesture.Up();
        tester.PumpAndSettle();

        // Tap on TextField again.
        tester.TapAt(textFieldStart);
        tester.PumpAndSettle();

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Tapping on a collapsed selection toggles the toolbar")]
    public void TappingOnACollapsedSelectionTogglesTheToolbar()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(
            text: "Atwater Peel Sherbrooke Bonaventure Angrignon Peel Côte-des-Neigse Atwater Peel "
                + "Sherbrooke Bonaventure Angrignon Peel Côte-des-Neiges");
        // On iOS/iPadOS, during a tap we select the edge of the word closest to the tap.
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new TextField(controller: controller, maxLines: 2)))));

        double lineHeight = FindRenderEditable(tester).PreferredLineHeight;
        Offset begPos = TextOffsetToPosition(tester, 0);
        Offset endPos = TextOffsetToPosition(tester, 35)
            + new Offset(
                200.0,
                0.0); // Index of 'Bonaventure|' + Offset(200.0,0), which is at the end of the first line.
        Offset vPos = TextOffsetToPosition(tester, 29); // Index of 'Bonav|enture'.
        Offset wPos = TextOffsetToPosition(tester, 3); // Index of 'Atw|ater'.

        // This tap just puts the cursor somewhere different than where the double
        // tap will occur to test that the double tap moves the existing cursor first.
        tester.TapAt(wPos);
        tester.Pump(TimeSpan.FromMilliseconds(500));

        tester.TapAt(vPos);
        tester.Pump(TimeSpan.FromMilliseconds(500));
        // First tap moved the cursor. Here we tap the position where 'v' is located.
        // On iOS this will select the closest word edge, in this case the cursor is placed
        // at the end of the word 'Bonaventure|'.
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(35, controller.Selection.BaseOffset);
        ExpectNoCupertinoToolbar();

        tester.TapAt(vPos);
        tester.PumpAndSettle(TimeSpan.FromMilliseconds(500));
        // Second tap toggles the toolbar. Here we tap on 'v' again, and select the word edge. Since
        // the selection has not changed we toggle the toolbar.
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(35, controller.Selection.BaseOffset);
        ExpectCupertinoToolbarForCollapsedSelection();

        // Tap the 'v' position again to hide the toolbar.
        tester.TapAt(vPos);
        tester.PumpAndSettle();
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(35, controller.Selection.BaseOffset);
        ExpectNoCupertinoToolbar();

        // Long press at the end of the first line to move the cursor to the end of the first line
        // where the word wrap is. Since there is a word wrap here, and the direction of the text is LTR,
        // the TextAffinity will be upstream and against the natural direction. The toolbar is also
        // shown after a long press.
        tester.LongPressAt(endPos);
        tester.PumpAndSettle(TimeSpan.FromMilliseconds(500));
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(46, controller.Selection.BaseOffset);
        Assert.Equal(TextAffinity.Upstream, controller.Selection.Affinity);
        ExpectCupertinoToolbarForCollapsedSelection();

        // Tap at the same position to toggle the toolbar.
        tester.TapAt(endPos);
        tester.PumpAndSettle();
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(46, controller.Selection.BaseOffset);
        Assert.Equal(TextAffinity.Upstream, controller.Selection.Affinity);
        ExpectNoCupertinoToolbar();

        // Tap at the beginning of the second line to move the cursor to the front of the first word on the
        // second line, where the word wrap is. Since there is a word wrap here, and the direction of the text is LTR,
        // the TextAffinity will be downstream and following the natural direction. The toolbar will be hidden
        // after this tap.
        tester.TapAt(begPos + new Offset(0.0, lineHeight));
        tester.PumpAndSettle();
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(46, controller.Selection.BaseOffset);
        Assert.Equal(TextAffinity.Downstream, controller.Selection.Affinity);
        ExpectNoCupertinoToolbar();
    }

    [Fact(DisplayName = "Tapping on a non-collapsed selection toggles the toolbar and retains the selection")]
    public void TappingOnANonCollapsedSelectionTogglesTheToolbarAndRetainsTheSelection()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        // On iOS/iPadOS, during a tap we select the edge of the word closest to the tap.
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextField(controller: controller)))));

        Offset vPos = TextOffsetToPosition(tester, 29); // Index of 'Bonav|enture'.
        Offset ePos = TextOffsetToPosition(tester, 35)
            + new Offset(
                7.0,
                // Index of 'Bonaventure|' + Offset(7.0,0), which taps slightly to the right of the end of the text.
                0.0);
        Offset wPos = TextOffsetToPosition(tester, 3); // Index of 'Atw|ater'.

        // This tap just puts the cursor somewhere different than where the double
        // tap will occur to test that the double tap moves the existing cursor first.
        tester.TapAt(wPos);
        tester.Pump(TimeSpan.FromMilliseconds(500));

        tester.TapAt(vPos);
        tester.Pump(TimeSpan.FromMilliseconds(50));
        // First tap moved the cursor.
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(35, controller.Selection.BaseOffset);
        tester.TapAt(vPos);
        tester.PumpAndSettle(TimeSpan.FromMilliseconds(500));

        // Second tap selects the word around the cursor.
        Assert.Equal(new TextSelection(BaseOffset: 24, ExtentOffset: 35), controller.Selection);

        // The toolbar shows up.
        ExpectCupertinoToolbarForPartialSelection();

        // Tap the selected word to hide the toolbar and retain the selection.
        tester.TapAt(vPos);
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 24, ExtentOffset: 35), controller.Selection);
        ExpectNoCupertinoToolbar();

        // Tap the selected word to show the toolbar and retain the selection.
        tester.TapAt(vPos);
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 24, ExtentOffset: 35), controller.Selection);
        ExpectCupertinoToolbarForPartialSelection();

        // Tap past the selected word to move the cursor and hide the toolbar.
        tester.TapAt(ePos);
        tester.PumpAndSettle();
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(35, controller.Selection.BaseOffset);
        ExpectNoCupertinoToolbar();
    }

    [Theory(DisplayName = "Custom toolbar test - Android text selection controls")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CustomToolbarTestAndroidTextSelectionControls(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextField(
                            controller: controller,
                            selectionControls: MaterialTextSelectionControls.Instance)))));

        Offset textfieldStart = tester.GetTopLeft(Find.ByType<TextField>());

        tester.TapAt(textfieldStart + new Offset(150.0, 9.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));

        tester.TapAt(textfieldStart + new Offset(150.0, 9.0));
        tester.PumpAndSettle();

        // Selected text shows 4 toolbar buttons: cut, copy, paste, select all
        Finds.NWidgets(Find.ByType<TextButton>(), 4);
        Finds.OneWidget(Find.Text("Cut"));
        Finds.OneWidget(Find.Text("Copy"));
        Finds.OneWidget(Find.Text("Paste"));
        Finds.OneWidget(Find.Text("Select all"));
    }

    [Theory(DisplayName = "Custom toolbar test - Cupertino text selection controls")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CustomToolbarTestCupertinoTextSelectionControls(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextField(
                            controller: controller,
                            selectionControls: CupertinoTextSelectionControls.Instance)))));

        Offset textfieldStart = tester.GetTopLeft(Find.ByType<TextField>());

        tester.TapAt(textfieldStart + new Offset(150.0, 9.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));

        tester.TapAt(textfieldStart + new Offset(150.0, 9.0));
        tester.PumpAndSettle();

        // Selected text shows 3 toolbar buttons: cut, copy, paste
        Finds.NWidgets(Find.ByType<CupertinoButton>(), 3);
    }

    [Fact(DisplayName = "selectionControls is passed to EditableText")]
    public void SelectionControlsIsPassedToEditableText()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Scaffold(
                        body: new TextField(selectionControls: MaterialTextSelectionControls.Instance)))));

        EditableText widget = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.Equal(MaterialTextSelectionControls.Instance, widget.SelectionControls);
    }

    [Fact(DisplayName = "Toolbar hides on scroll start and re-appears on scroll end on Android")]
    public void ToolbarHidesOnScrollStartAndReAppearsOnScrollEndOnAndroid()
    {
        SetPlatform(TargetPlatform.Android);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(
            text: string.Concat(Enumerable.Repeat("Atwater Peel Sherbrooke Bonaventure ", 20)));
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextField(controller: controller)))));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        RenderEditable renderEditable = state.RenderEditableObject;

        Offset textfieldStart = tester.GetTopLeft(Find.ByType<TextField>());

        tester.LongPressAt(textfieldStart + new Offset(50.0, 9.0));
        tester.PumpAndSettle();

        // Long press should select word at position and show toolbar.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), controller.Selection);

        bool targetPlatformIsiOS = PlatformDefaults.TargetPlatform == TargetPlatform.IOS;
        Finder contextMenuButtonFinder = targetPlatformIsiOS
            ? Find.ByType<CupertinoButton>()
            : Find.ByType<TextButton>();
        // Context menu shows 5 buttons: cut, copy, paste, select all, share on Android.
        // Context menu shows 6 buttons: cut, copy, paste, select all, lookup, share on iOS.
        int numberOfContextMenuButtons = targetPlatformIsiOS ? 6 : 5;

        Finds.NWidgets(contextMenuButtonFinder, numberOfContextMenuButtons);

        // Scroll to the left, the toolbar should be hidden since we are scrolling.
        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<TextField>()),
            kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(tester.GetBottomLeft(Find.ByType<TextField>()));
        tester.PumpAndSettle();
        Finds.Nothing(contextMenuButtonFinder);

        // Scroll back to center, the toolbar should still be hidden since
        // we are still scrolling.
        gesture.MoveTo(tester.GetCenter(Find.ByType<TextField>()));
        tester.PumpAndSettle();
        Finds.Nothing(contextMenuButtonFinder);

        // Release finger to end scroll, toolbar should now be visible.
        gesture.Up();
        tester.PumpAndSettle();
        Finds.NWidgets(contextMenuButtonFinder, numberOfContextMenuButtons);
        Assert.True(renderEditable.SelectionStartInViewport.Value);
        Assert.True(renderEditable.SelectionEndInViewport.Value);
    }

    [Theory(
        DisplayName = "Toolbar hides on parent scrollable scroll start and re-appears on scroll end on "
            + "Android and iOS")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    public void ToolbarHidesOnParentScrollableScrollStartAndReAppearsOnScrollEndOnAndroidAndIOS(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(
            text: string.Concat(Enumerable.Repeat("Atwater Peel Sherbrooke Bonaventure ", 20)));
        Key key1 = new UniqueKey();
        Key key2 = new UniqueKey();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(
                    body: new Center(
                        child: new ListView(children: [
                            new Container(height: 400, key: key1),
                            new TextField(controller: controller),
                            new Container(height: 1000, key: key2)
                        ])))));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        RenderEditable renderEditable = state.RenderEditableObject;

        Offset textfieldStart = tester.GetTopLeft(Find.ByType<TextField>());

        tester.LongPressAt(textfieldStart + new Offset(50.0, 9.0));
        tester.PumpAndSettle();

        // Long press should select word at position and show toolbar.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), controller.Selection);
        bool targetPlatformIsiOS = PlatformDefaults.TargetPlatform == TargetPlatform.IOS;
        Finder contextMenuButtonFinder = targetPlatformIsiOS
            ? Find.ByType<CupertinoButton>()
            : Find.ByType<TextButton>();
        // Context menu shows 5 buttons: cut, copy, paste, select all, share on Android.
        // Context menu shows 6 buttons: cut, copy, paste, select all, lookup, share on iOS.
        int numberOfContextMenuButtons = targetPlatformIsiOS ? 6 : 5;
        Finds.NWidgets(contextMenuButtonFinder, numberOfContextMenuButtons);

        // Scroll down, the toolbar should be hidden since we are scrolling.
        TestGesture gesture = tester.StartGesture(
            tester.GetBottomLeft(Find.ByKey(key1)),
            kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(tester.GetTopLeft(Find.ByKey(key1)));
        tester.PumpAndSettle();
        Finds.Nothing(contextMenuButtonFinder);

        // Release finger to end scroll, toolbar should now be visible.
        gesture.Up();
        tester.PumpAndSettle();
        Finds.NWidgets(contextMenuButtonFinder, numberOfContextMenuButtons);
        Assert.True(renderEditable.SelectionStartInViewport.Value);
        Assert.True(renderEditable.SelectionEndInViewport.Value);
    }

    [Theory(DisplayName = "Toolbar can re-appear after being scrolled out of view on Android and iOS")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    public void ToolbarCanReAppearAfterBeingScrolledOutOfViewOnAndroidAndIOS(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(
            text: string.Concat(Enumerable.Repeat("Atwater Peel Sherbrooke Bonaventure ", 20)));
        var scrollController = new ScrollController();
        AddTearDown(scrollController.Dispose);
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextField(controller: controller, scrollController: scrollController)))));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        RenderEditable renderEditable = state.RenderEditableObject;

        Offset textfieldStart = tester.GetTopLeft(Find.ByType<TextField>());

        Assert.False(renderEditable.SelectionStartInViewport.Value);
        Assert.False(renderEditable.SelectionEndInViewport.Value);

        tester.LongPressAt(textfieldStart + new Offset(50.0, 9.0));
        tester.PumpAndSettle();

        // Long press should select word at position and show toolbar.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), controller.Selection);

        bool targetPlatformIsiOS = PlatformDefaults.TargetPlatform == TargetPlatform.IOS;
        Finder contextMenuButtonFinder = targetPlatformIsiOS
            ? Find.ByType<CupertinoButton>()
            : Find.ByType<TextButton>();
        // Context menu shows 5 buttons: cut, copy, paste, select all, share on Android.
        // Context menu shows 6 buttons: cut, copy, paste, select all, lookup, share on iOS.
        int numberOfContextMenuButtons = targetPlatformIsiOS ? 6 : 5;

        Finds.NWidgets(contextMenuButtonFinder, numberOfContextMenuButtons);
        Assert.True(renderEditable.SelectionStartInViewport.Value);
        Assert.True(renderEditable.SelectionEndInViewport.Value);

        // Scroll to the end so the selection is no longer visible. This should
        // hide the toolbar, but schedule it to be shown once the selection is
        // visible again.
        scrollController.AnimateTo(500.0, duration: TimeSpan.FromMilliseconds(100), curve: Curves.Linear);
        tester.PumpAndSettle();
        Finds.Nothing(contextMenuButtonFinder);
        Assert.False(renderEditable.SelectionStartInViewport.Value);
        Assert.False(renderEditable.SelectionEndInViewport.Value);

        // Scroll to the beginning where the selection is in view
        // and the toolbar should show again.
        scrollController.AnimateTo(0.0, duration: TimeSpan.FromMilliseconds(100), curve: Curves.Linear);
        tester.PumpAndSettle();
        Finds.NWidgets(contextMenuButtonFinder, numberOfContextMenuButtons);
        Assert.True(renderEditable.SelectionStartInViewport.Value);
        Assert.True(renderEditable.SelectionEndInViewport.Value);

        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(tester, 0), kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.Up();
        gesture.Down(TextOffsetToPosition(tester, 0));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        // Double tap should select word at position and show toolbar.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), controller.Selection);
        Finds.NWidgets(contextMenuButtonFinder, numberOfContextMenuButtons);
        Assert.True(renderEditable.SelectionStartInViewport.Value);
        Assert.True(renderEditable.SelectionEndInViewport.Value);

        // Scroll to the end so the selection is no longer visible. This should
        // hide the toolbar, but schedule it to be shown once the selection is
        // visible again.
        scrollController.AnimateTo(500.0, duration: TimeSpan.FromMilliseconds(100), curve: Curves.Linear);
        tester.PumpAndSettle();
        Finds.Nothing(contextMenuButtonFinder);
        Assert.False(renderEditable.SelectionStartInViewport.Value);
        Assert.False(renderEditable.SelectionEndInViewport.Value);

        // Tap to change the selection. This will invalidate the scheduled
        // toolbar.
        gesture.Down(tester.GetCenter(Find.ByType<TextField>()));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        // Scroll to the beginning where the selection was previously
        // and the toolbar should not show because it was invalidated.
        scrollController.AnimateTo(0.0, duration: TimeSpan.FromMilliseconds(100), curve: Curves.Linear);
        tester.PumpAndSettle();
        Finds.Nothing(contextMenuButtonFinder);
        Assert.False(renderEditable.SelectionStartInViewport.Value);
        Assert.False(renderEditable.SelectionEndInViewport.Value);
    }

    [Theory(
        DisplayName = "Toolbar can re-appear after parent scrollable scrolls selection out of view on Android and iOS")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    public void ToolbarCanReAppearAfterParentScrollableScrollsSelectionOutOfViewOnAndroidAndIOS(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        var scrollController = new ScrollController();
        AddTearDown(scrollController.Dispose);
        Key key1 = new UniqueKey();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(
                    body: new Center(
                        child: new ListView(
                            controller: scrollController,
                            children: [
                                new TextField(controller: controller),
                                new Container(height: 1500.0, key: key1)
                            ])))));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        RenderEditable renderEditable = state.RenderEditableObject;

        Offset textfieldStart = tester.GetTopLeft(Find.ByType<TextField>());

        tester.LongPressAt(textfieldStart + new Offset(50.0, 9.0));
        tester.PumpAndSettle();

        // Long press should select word at position and show toolbar.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), controller.Selection);
        bool targetPlatformIsiOS = PlatformDefaults.TargetPlatform == TargetPlatform.IOS;
        Finder contextMenuButtonFinder = targetPlatformIsiOS
            ? Find.ByType<CupertinoButton>()
            : Find.ByType<TextButton>();
        // Context menu shows 5 buttons: cut, copy, paste, select all, share on Android.
        // Context menu shows 6 buttons: cut, copy, paste, select all, lookup, share on iOS.
        int numberOfContextMenuButtons = targetPlatformIsiOS ? 6 : 5;
        Finds.NWidgets(contextMenuButtonFinder, numberOfContextMenuButtons);

        // Scroll down, the TextField should no longer be in the viewport.
        scrollController.AnimateTo(
            scrollController.Position.MaxScrollExtent,
            duration: TimeSpan.FromMilliseconds(100),
            curve: Curves.Linear);
        tester.PumpAndSettle();
        Finds.Nothing(Find.ByType<TextField>());
        Finds.Nothing(contextMenuButtonFinder);

        // Scroll back up so the TextField is inside the viewport.
        scrollController.AnimateTo(0.0, duration: TimeSpan.FromMilliseconds(100), curve: Curves.Linear);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByType<TextField>());
        Finds.NWidgets(contextMenuButtonFinder, numberOfContextMenuButtons);
        Assert.True(renderEditable.SelectionStartInViewport.Value);
        Assert.True(renderEditable.SelectionEndInViewport.Value);
    }

    [Fact(DisplayName = "The selection menu displays in an Overlay without error")]
    public void TheSelectionMenuDisplaysInAnOverlayWithoutError()
    {
        FrameworkDartTester tester = Tester;
        // Show the selection menu at the given index into the text by tapping to
        // place the cursor and then tapping on the handle.
        void ShowSelectionMenuAt(FrameworkDartTester tester, TextEditingController controller, int index)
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
        // This is a regression test for
        // https://github.com/flutter/flutter/issues/43787
        TextEditingController controller = NewTextEditingController(
            text: "This is a test that shows some odd behavior with Text Selection!");

        OverlayEntry overlayEntry = null!;
        AddTearDown(() => RemoveEntry(overlayEntry));

        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(
                    body: new ColoredBox(
                        color: MaterialColors.Grey,
                        child: new Center(
                            child: new Container(
                                color: MaterialColors.Red,
                                width: 300,
                                height: 600,
                                child: new Overlay(initialEntries: [
                                    overlayEntry = new OverlayEntry(builder: context => new Center(
                                            child: new TextField(controller: controller)))])))))));

        ShowSelectionMenuAt(tester, controller, controller.Text.IndexOf("test", StringComparison.Ordinal));
        tester.PumpAndSettle();
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "clipboard status is checked via hasStrings without getting the full clipboard contents")]
    public void ClipboardStatusIsCheckedViaHasStringsWithoutGettingTheFullClipboardContents()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextField(controller: controller)))));

        bool calledGetData = false;
        bool calledHasStrings = false;
        SetMockPlatformHandler(
            methodCall =>
            {
                switch (methodCall.Method)
                {
                    case "Clipboard.getData":
                        calledGetData = true;
                        break;
                    case "Clipboard.hasStrings":
                        calledHasStrings = true;
                        break;
                    default:
                        break;
                }

                return null;
            });

        Offset textfieldStart = tester.GetTopLeft(Find.ByType<TextField>());

        // Double tap like when showing the text selection menu on Android/iOS.
        tester.TapAt(textfieldStart + new Offset(150.0, 9.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        tester.TapAt(textfieldStart + new Offset(150.0, 9.0));
        tester.Pump();

        // getData is not called unless something is pasted.  hasStrings is used to
        // check the status of the clipboard.
        Assert.False(calledGetData);
        // hasStrings is checked in order to decide if the content can be pasted.
        Assert.True(calledHasStrings);
    }

    [Theory(DisplayName = "Text selection menu hides after select all on desktop")]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    public void TextSelectionMenuHidesAfterSelectAllOnDesktop(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField(controller: controller))));

        string selectAll = PlatformDefaults.TargetPlatform == TargetPlatform.MacOS ? "Select All" : "Select all";

        Finds.Nothing(Find.Text(selectAll));
        Finds.Nothing(Find.Text("Copy"));

        TestGesture gesture = tester.StartGesture(
            new Offset(10.0, 0.0) + TextOffsetToPosition(tester, controller.Text.Length),
            kind: PointerDeviceKind.Mouse,
            buttons: PointerButtons.Secondary);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(
            TextSelection.Collapsed(offset: controller.Text.Length, affinity: TextAffinity.Upstream),
            controller.Value.Selection);
        Finds.OneWidget(Find.Text(selectAll));

        tester.TapAt(tester.GetCenter(Find.Text(selectAll)));

        tester.Pump();
        Finds.Nothing(Find.Text(selectAll));
        Finds.Nothing(Find.Text("Copy"));
    }

    // Regression test for https://github.com/flutter/flutter/issues/101587.
    [Theory(DisplayName = "Right clicking menu behavior")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void RightClickingMenuBehavior(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "blah1 blah2");
        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField(controller: controller))));

        // Initially, the menu is not shown and there is no selection.
        ExpectNoCupertinoToolbar();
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

    [Fact(DisplayName = "context menu builds AdaptiveTextSelectionToolbar by default")]
    public void ContextMenuBuildsAdaptiveTextSelectionToolbarByDefault()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Column(children: [new TextField(controller: controller)]))));

        tester.Pump(); // Wait for autofocus to take effect.

        Finds.Nothing(Find.ByType<AdaptiveTextSelectionToolbar>());

        // Long-press to bring up the context menu.
        Finder textFinder = Find.ByType<EditableText>();
        tester.LongPress(textFinder);
        tester.State<EditableText.EditableTextState>(textFinder).ShowToolbar();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByType<AdaptiveTextSelectionToolbar>());
    }

    [Fact(DisplayName = "context menu contextMenuBuilder is used in place of the default text selection toolbar")]
    public void ContextMenuContextMenuBuilderIsUsedInPlaceOfTheDefaultTextSelectionToolbar()
    {
        FrameworkDartTester tester = Tester;
        GlobalKey key = new LabeledGlobalKey<State>(null);
        TextEditingController controller = NewTextEditingController();
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Column(children: [
                        new TextField(
                            controller: controller,
                            contextMenuBuilder: (context, editableTextState) =>
                            {
                                return new Placeholder(key: key);
                            })]))));

        tester.Pump(); // Wait for autofocus to take effect.

        Finds.Nothing(Find.ByKey(key));

        // Long-press to bring up the context menu.
        Finder textFinder = Find.ByType<EditableText>();
        tester.LongPress(textFinder);
        tester.State<EditableText.EditableTextState>(textFinder).ShowToolbar();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByKey(key));
    }

    [Fact(DisplayName = "context menu contextMenuBuilder changes from default to null")]
    public void ContextMenuContextMenuBuilderChangesFromDefaultToNull()
    {
        FrameworkDartTester tester = Tester;
        GlobalKey key = new LabeledGlobalKey<State>(null);
        TextEditingController controller = NewTextEditingController();
        tester.PumpWidget(
            new MaterialApp(home: new MaterialWidget(child: new TextField(key: key, controller: controller))));

        tester.Pump(); // Wait for autofocus to take effect.

        // Long-press to bring up the context menu.
        Finder textFinder = Find.ByType<EditableText>();
        tester.LongPress(textFinder);
        tester.State<EditableText.EditableTextState>(textFinder).ShowToolbar();
        tester.Pump();

        Finds.OneWidget(Find.ByType<AdaptiveTextSelectionToolbar>());

        // Set contextMenuBuilder to null.
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new TextField(key: key, controller: controller, contextMenuBuilder: null))));

        // Trigger build one more time...
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Padding(
                        insets: EdgeInsets.Zero,
                        child: new TextField(key: key, controller: controller, contextMenuBuilder: null)))));
    }

    [Theory(DisplayName = "Builds the corresponding default spell check toolbar by platform")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    public void BuildsTheCorrespondingDefaultSpellCheckToolbarByPlatform(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        tester.Binding.PlatformDispatcher.NativeSpellCheckServiceDefinedTestValue = true;
        BuildContext builderContext = null!;
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(
                    body: new Center(
                        child: new Builder(builder: context =>
                        {
                            builderContext = context;
                            return new TextField(
                                autofocus: true,
                                spellCheckConfiguration: new SpellCheckConfiguration());
                        })))));

        // Allow the autofocus to take effect.
        tester.Pump();

        EditableText.EditableTextState editableTextState = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        editableTextState.SpellCheckResults = new SpellCheckResults(
                "",
                [new SuggestionSpan(new TextRange(Start: 0, End: 0), ["something"])]);
        Widget spellCheckToolbar = TextField.DefaultSpellCheckSuggestionsToolbarBuilder(
            builderContext,
            editableTextState);

        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
                Assert.IsAssignableFrom<CupertinoSpellCheckSuggestionsToolbar>(spellCheckToolbar);
                break;
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
                Assert.IsAssignableFrom<SpellCheckSuggestionsToolbar>(spellCheckToolbar);
                break;
        }
    }

    [Theory(DisplayName = "Builds the corresponding default spell check configuration by platform")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    public void BuildsTheCorrespondingDefaultSpellCheckConfigurationByPlatform(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        tester.Binding.PlatformDispatcher.NativeSpellCheckServiceDefinedTestValue = true;

        SpellCheckConfiguration expectedConfiguration = null!;
        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
                expectedConfiguration = new SpellCheckConfiguration(
                        misspelledTextStyle: CupertinoTextField.CupertinoMisspelledTextStyle,
                        misspelledSelectionColor: CupertinoTextField.KMisspelledSelectionColor,
                        spellCheckService: new DefaultSpellCheckService(),
                        spellCheckSuggestionsToolbarBuilder:
                            CupertinoTextField.DefaultSpellCheckSuggestionsToolbarBuilder);
                break;
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
                expectedConfiguration = new SpellCheckConfiguration(
                        misspelledTextStyle: TextField.MaterialMisspelledTextStyle,
                        spellCheckService: new DefaultSpellCheckService(),
                        spellCheckSuggestionsToolbarBuilder: TextField.DefaultSpellCheckSuggestionsToolbarBuilder);
                break;
        }

        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(
                    body: new Center(
                        child: new TextField(
                            autofocus: true,
                            spellCheckConfiguration: new SpellCheckConfiguration())))));

        EditableText.EditableTextState editableTextState = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        Assert.Equal(
            expectedConfiguration.MisspelledTextStyle,
            editableTextState.SpellCheckConfiguration.MisspelledTextStyle);
        Assert.Equal(
            expectedConfiguration.MisspelledSelectionColor,
            editableTextState.SpellCheckConfiguration.MisspelledSelectionColor);
        Assert.Equal(
            expectedConfiguration.SpellCheckService!.GetType(),
            editableTextState.SpellCheckConfiguration.SpellCheckService!.GetType());
        Assert.Equal(
            expectedConfiguration.SpellCheckSuggestionsToolbarBuilder,
            editableTextState.SpellCheckConfiguration.SpellCheckSuggestionsToolbarBuilder);
    }

    [Theory(DisplayName = "text selection toolbar is hidden on tap down on desktop platforms")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void TextSelectionToolbarIsHiddenOnTapDownOnDesktopPlatforms(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "blah1 blah2");
        tester.PumpWidget(
            new MaterialApp(home: new Scaffold(body: new Center(child: new TextField(controller: controller)))));

        Finds.Nothing(Find.ByType<AdaptiveTextSelectionToolbar>());

        TestGesture gesture = tester.StartGesture(
            TextOffsetToPosition(tester, 8),
            kind: PointerDeviceKind.Mouse,
            buttons: PointerButtons.Secondary);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByType<AdaptiveTextSelectionToolbar>());

        gesture = tester.StartGesture(TextOffsetToPosition(tester, 2), kind: PointerDeviceKind.Mouse);
        tester.Pump();

        // After the gesture is down but not up, the toolbar is already gone.
        Finds.Nothing(Find.ByType<AdaptiveTextSelectionToolbar>());

        gesture.Up();
        tester.PumpAndSettle();

        Finds.Nothing(Find.ByType<AdaptiveTextSelectionToolbar>());
    }

    [Fact(DisplayName = "Does not crash when editing value changes between consecutive scrolls")]
    public void DoesNotCrashWhenEditingValueChangesBetweenConsecutiveScrolls()
    {
        SetPlatform(TargetPlatform.Android);
        FrameworkDartTester tester = Tester;
        // Regression test for https://github.com/flutter/flutter/issues/179164.
        var controller = new TextEditingController(text: string.Concat(Enumerable.Repeat("text ", 10000)));
        AddTearDown(controller.Dispose);

        tester.PumpWidget(
            new MaterialApp(home: new MaterialWidget(child: new TextField(controller: controller, maxLines: null))));

        Finder textField = Find.ByType<TextField>();
        EditableText.EditableTextState editableTextState = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        // Long press to select the first word and show the toolbar.
        tester.LongPressAt(TextOffsetToPosition(tester, 0));
        tester.PumpAndSettle();
        Assert.True(editableTextState.SelectionOverlay?.ToolbarIsVisible);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 4), controller.Selection);

        // Scroll down so selection is not visible, and toolbar is scheduled to be shown
        // when the selection is once again visible.
        TestGesture gesture = tester.StartGesture(tester.GetCenter(textField), kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -200.0));
        tester.Pump();
        gesture.Up();

        // Scroll again before the post-frame callback from the first scroll is run to invalidate
        // the data from the first scroll.
        controller.Value = new TextEditingValue(text: "a different value");

        gesture.Down(tester.GetCenter(textField));
        gesture.MoveBy(new Offset(0.0, -100.0));
        tester.Pump();
        gesture.Up();
        tester.Pump();
        // This test should reach the end without crashing.
    }

    [Fact(DisplayName = "toolbar should not reappear when editing value changes during a scroll")]
    public void ToolbarShouldNotReappearWhenEditingValueChangesDuringAScroll()
    {
        SetPlatform(TargetPlatform.Android);
        FrameworkDartTester tester = Tester;
        // Regression test for https://github.com/flutter/flutter/issues/179164.
        var controller = new TextEditingController(text: string.Concat(Enumerable.Repeat("text ", 10000)));
        AddTearDown(controller.Dispose);

        tester.PumpWidget(
            new MaterialApp(home: new MaterialWidget(child: new TextField(controller: controller, maxLines: null))));

        Finder textField = Find.ByType<TextField>();
        EditableText.EditableTextState editableTextState = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        // Long press to select the first word and show the toolbar.
        tester.LongPressAt(TextOffsetToPosition(tester, 0));
        tester.PumpAndSettle();
        Assert.True(editableTextState.SelectionOverlay?.ToolbarIsVisible);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 4), controller.Selection);

        // Scroll down so selection is not visible, and toolbar is scheduled to be shown
        // when the selection is once again visible.
        TestGesture gesture = tester.StartGesture(tester.GetCenter(textField), kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -200.0));
        tester.Pump();
        gesture.Up();
        // Change the editing value before the post-frame callback from the scroll is run,
        // this should invalidate the data from the scroll and cause the toolbar to not
        // reappear.
        controller.Value = new TextEditingValue(text: "a different value");
        // Pump and settle to allow postFrameCallbacks to complete.
        tester.PumpAndSettle();
        Assert.False(editableTextState.SelectionOverlay?.ToolbarIsVisible);
    }
}
