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

// Dart parity source: material_ui/test/selectable_text_test.dart
[Collection(SchedulerTestCollection.Name)]
public sealed class SelectableTextDartParityTests : SelectableTextDartTestBase
{
    [DebugOnlyFact(DisplayName = "throw if no Overlay widget exists above")]
    public void ThrowIfNoOverlayWidgetExistsAbove()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(Size: new Size(800.0, 600.0)),
                    child: new Center(child: new MaterialWidget(child: new SelectableText("I love Flutter!"))))));

        Offset textFieldStart = tester.GetTopLeft(Find.ByType<SelectableText>());
        TestGesture gesture = tester.StartGesture(textFieldStart, kind: PointerDeviceKind.Mouse);
        tester.Pump(TimeSpan.FromSeconds(2));
        gesture.Up();
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);

        var error = Assert.IsType<FlutterError>(tester.TakeException());
        Assert.Contains("EditableText widgets require an Overlay widget ancestor", error.Message);

        tester.PumpWidget(SizedBox.Shrink());
        Assert.NotNull(tester.TakeException()); // side effect exception
    }

    [Fact(DisplayName = "Do not crash when remove SelectableText during handle drag")]
    public void DoNotCrashWhenRemoveSelectableTextDuringHandleDrag()
    {
        FrameworkDartTester tester = Tester;
        // Regression test https://github.com/flutter/flutter/issues/108242
        bool isShow = true;
        StateSetter setter = null!;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new StatefulBuilder(builder: (context, setState) =>
                    {
                        setter = setState;
                        if (isShow)
                        {
                            return new SelectableText("abc def ghi", dragStartBehavior: DragStartBehavior.Down);
                        }
                        else
                        {
                            return SizedBox.Shrink();
                        }
                    }))));

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>());
        TextEditingController controller = editableTextWidget.Controller;

        // Long press the 'e' to select 'def'.
        Offset ePos = TextOffsetToPosition(tester, 5);
        TestGesture gesture = tester.StartGesture(ePos, kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromSeconds(2));
        gesture.Up();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200)); // skip past the frame where the opacity is zero

        TextSelection selection = controller.Selection;
        Assert.Equal(4, selection.BaseOffset);
        Assert.Equal(7, selection.ExtentOffset);

        RenderEditable renderEditable = FindRenderEditable(tester);
        List<TextSelectionPoint> endpoints = Globalize(
            renderEditable.GetEndpointsForSelection(selection),
            renderEditable);
        Assert.Equal(2, endpoints.Count);

        // Drag the left handle to the left.
        Offset handlePos = endpoints[0].Point + new Offset(-1.0, 1.0);
        Offset newHandlePos = TextOffsetToPosition(tester, 1);
        Offset newHandlePos1 = TextOffsetToPosition(tester, 0);
        gesture = tester.StartGesture(handlePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(newHandlePos);
        tester.Pump();

        // Unmount the SelectableText during handle drag.
        setter(() =>
        {
            isShow = false;
        });
        tester.Pump();

        gesture.MoveTo(newHandlePos1);
        tester.Pump(); // Do not crash here.

        gesture.Up();
        tester.Pump();
    }

    [Fact(DisplayName = "has expected defaults")]
    public void HasExpectedDefaults()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(Boilerplate(child: new SelectableText("selectable text")));

        SelectableText selectableText = tester.FirstWidget<SelectableText>(Find.ByType<SelectableText>());
        Assert.False(selectableText.ShowCursor);
        Assert.False(selectableText.Autofocus);
        Assert.Equal(DragStartBehavior.Start, selectableText.DragStartBehavior);
        Assert.Equal(2.0, selectableText.CursorWidth);
        Assert.Null(selectableText.CursorHeight);
        Assert.True(selectableText.EnableInteractiveSelection);
    }

    [Fact(DisplayName = "Rich selectable text has expected defaults")]
    public void RichSelectableTextHasExpectedDefaults()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MediaQuery(
                data: new MediaQueryData(),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: SelectableText.Rich(
                        new TextSpan(
                            text: "First line!",
                            style: new TextStyle(FontSize: 14, FontFamily: "Roboto"),
                            children: [
                                new TextSpan(
                                    text: "Second line!\n",
                                    style: new TextStyle(FontSize: 30, FontFamily: "Roboto")),
                                new TextSpan(
                                    text: "Third line!\n",
                                    style: new TextStyle(FontSize: 14, FontFamily: "Roboto"))
                            ])))));

        SelectableText selectableText = tester.FirstWidget<SelectableText>(Find.ByType<SelectableText>());
        Assert.False(selectableText.ShowCursor);
        Assert.False(selectableText.Autofocus);
        Assert.Equal(DragStartBehavior.Start, selectableText.DragStartBehavior);
        Assert.Equal(2.0, selectableText.CursorWidth);
        Assert.Null(selectableText.CursorHeight);
        Assert.True(selectableText.EnableInteractiveSelection);
    }

    [Fact(DisplayName = "Rich selectable text supports WidgetSpan")]
    public void RichSelectableTextSupportsWidgetSpan()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MediaQuery(
                data: new MediaQueryData(),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: SelectableText.Rich(
                        new TextSpan(
                            text: "First line!",
                            style: new TextStyle(FontSize: 14, FontFamily: "Roboto"),
                            children: [
                                new WidgetSpan(
                                    child: new SizedBox(
                                        width: 120,
                                        height: 50,
                                        child: new Card(child: new Center(child: new Text("Hello World!"))))),
                                new TextSpan(
                                    text: "Third line!\n",
                                    style: new TextStyle(FontSize: 14, FontFamily: "Roboto"))
                            ])))));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "no text keyboard when widget is focused")]
    public void NoTextKeyboardWhenWidgetIsFocused()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(OverlayWith(child: new SelectableText("selectable text")));
        tester.Tap(Find.ByType<SelectableText>());
        tester.Idle();
        Assert.False(tester.TestTextInput.HasAnyClients);
    }

    [Fact(DisplayName = "uses DefaultSelectionStyle for selection and cursor colors if provided")]
    public void UsesDefaultSelectionStyleForSelectionAndCursorColorsIfProvided()
    {
        FrameworkDartTester tester = Tester;
        Color selectionColor = MaterialColors.Orange;
        Color cursorColor = MaterialColors.Red;

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new DefaultSelectionStyle(
                        selectionColor: selectionColor,
                        cursorColor: cursorColor,
                        child: new SelectableText("text")))));
        tester.Pump();
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.Equal(selectionColor, state.Widget.SelectionColor);
        Assert.Equal(cursorColor, state.Widget.CursorColor);
    }

    [Fact(DisplayName = "Selectable Text can have custom selection color")]
    public void SelectableTextCanHaveCustomSelectionColor()
    {
        FrameworkDartTester tester = Tester;
        Color selectionColor = MaterialColors.Orange;
        Color defaultSelectionColor = MaterialColors.Red;

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new DefaultSelectionStyle(
                        selectionColor: defaultSelectionColor,
                        child: new SelectableText("text", selectionColor: selectionColor)))));
        tester.Pump();
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.Equal(selectionColor, state.Widget.SelectionColor);
    }

    [Fact(DisplayName = "Selectable Text has adaptive size")]
    public void SelectableTextHasAdaptiveSize()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(Boilerplate(child: new SelectableText("s")));

        RenderBox FindSelectableTextBox() => tester.RenderObject<RenderBox>(Find.ByType<SelectableText>());

        RenderBox textBox = FindSelectableTextBox();
        Assert.Equal(new Size(17.0, 14.0), textBox.Size);

        tester.PumpWidget(Boilerplate(child: new SelectableText("very very long")));

        RenderBox longtextBox = FindSelectableTextBox();
        Assert.Equal(new Size(199.0, 14.0), longtextBox.Size);
    }

    [Fact(DisplayName = "can scale with textScaleFactor")]
    public void CanScaleWithTextScaleFactor()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(Boilerplate(child: new SelectableText("selectable text")));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<SelectableText>());
        Assert.Equal(14.0, renderBox.Size.Height);

        tester.PumpWidget(Boilerplate(child: new SelectableText("selectable text", textScaleFactor: 1.9)));

        RenderBox scaledBox = tester.RenderObject<RenderBox>(Find.ByType<SelectableText>());
        Assert.Equal(27.0, scaledBox.Size.Height);
    }

    [Fact(DisplayName = "can switch between textWidthBasis")]
    public void CanSwitchBetweenTextWidthBasis()
    {
        FrameworkDartTester tester = Tester;
        RenderBox FindTextBox() => tester.RenderObject<RenderBox>(Find.ByType<SelectableText>());

        const string text = "I can face roll keyboardkeyboardaszzaaaaszzaaaaszzaaaaszzaaaa";
        tester.PumpWidget(Boilerplate(child: new SelectableText(text, textWidthBasis: TextWidthBasis.Parent)));
        RenderBox textBox = FindTextBox();
        Assert.Equal(new Size(800.0, 28.0), textBox.Size);

        tester.PumpWidget(Boilerplate(child: new SelectableText(text, textWidthBasis: TextWidthBasis.LongestLine)));
        textBox = FindTextBox();
        Assert.Equal(new Size(633.0, 28.0), textBox.Size);
    }

    [Fact(DisplayName = "can switch between textHeightBehavior")]
    public void CanSwitchBetweenTextHeightBehavior()
    {
        FrameworkDartTester tester = Tester;
        const string text = "selectable text";
        var textHeightBehavior = new TextHeightBehavior(
            ApplyHeightToFirstAscent: false,
            ApplyHeightToLastDescent: false);
        tester.PumpWidget(Boilerplate(child: new SelectableText(text)));
        Assert.Null(FindRenderEditable(tester).TextHeightBehavior);

        tester.PumpWidget(Boilerplate(child: new SelectableText(text, textHeightBehavior: textHeightBehavior)));
        Assert.Equal(textHeightBehavior, FindRenderEditable(tester).TextHeightBehavior);
    }

    [Fact(DisplayName = "Cursor blinks when showCursor is true")]
    public void CursorBlinksWhenShowCursorIsTrue()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(OverlayWith(child: new SelectableText("some text", showCursor: true)));
        tester.Tap(Find.ByType<SelectableText>());
        tester.Idle();

        EditableText.EditableTextState editableText = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // Check that the cursor visibility toggles after each blink interval.
        bool initialShowCursor = editableText.CursorCurrentlyVisible;
        tester.Pump(editableText.CursorBlinkInterval);
        Assert.Equal(!initialShowCursor, editableText.CursorCurrentlyVisible);
        tester.Pump(editableText.CursorBlinkInterval);
        Assert.Equal(initialShowCursor, editableText.CursorCurrentlyVisible);
        tester.Pump(editableText.CursorBlinkInterval / 10);
        Assert.Equal(initialShowCursor, editableText.CursorCurrentlyVisible);
        tester.Pump(editableText.CursorBlinkInterval);
        Assert.Equal(!initialShowCursor, editableText.CursorCurrentlyVisible);
        tester.Pump(editableText.CursorBlinkInterval);
        Assert.Equal(initialShowCursor, editableText.CursorCurrentlyVisible);
    }

    [Fact(DisplayName = "selectable text selection toolbar renders correctly inside opacity")]
    public void SelectableTextSelectionToolbarRendersCorrectlyInsideOpacity()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(
                    body: new Center(
                        child: SizedBox.Square(
                            dimension: 100.0,
                            child: new Opacity(opacity: 0.5, child: new SelectableText("selectable text")))))));

        // The selectWordsInRange with SelectionChangedCause.tap seems to be needed to show the toolbar.
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        state.RenderEditableObject.SelectWordsInRange(from: Offset.Zero, cause: SelectionChangedCause.Tap);

        Assert.True(state.ShowToolbar());

        // This is needed for the AnimatedOpacity to turn from 0 to 1 so the toolbar is visible.
        tester.PumpAndSettle();
        tester.Pump(TimeSpan.FromSeconds(1));

        Finds.OneWidget(Find.Text("Select all"));
    }

    [Fact(DisplayName = "Caret position is updated on tap")]
    public void CaretPositionIsUpdatedOnTap()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(OverlayWith(child: new SelectableText("abc def ghi")));
        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.Equal(-1, editableText.Controller.Selection.BaseOffset);
        Assert.Equal(-1, editableText.Controller.Selection.ExtentOffset);

        // Tap to reposition the caret.
        const int tapIndex = 4;
        Offset ePos = TextOffsetToPosition(tester, tapIndex);
        tester.TapAt(ePos);
        tester.Pump();

        Assert.Equal(tapIndex, editableText.Controller.Selection.BaseOffset);
        Assert.Equal(tapIndex, editableText.Controller.Selection.ExtentOffset);
    }

    [Fact(DisplayName = "enableInteractiveSelection = false, tap")]
    public void EnableInteractiveSelectionFalseTap()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(OverlayWith(child: new SelectableText("abc def ghi", enableInteractiveSelection: false)));
        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.Equal(-1, editableText.Controller.Selection.BaseOffset);
        Assert.Equal(-1, editableText.Controller.Selection.ExtentOffset);

        // Tap would ordinarily reposition the caret.
        const int tapIndex = 4;
        Offset ePos = TextOffsetToPosition(tester, tapIndex);
        tester.TapAt(ePos);
        tester.Pump();

        Assert.Equal(-1, editableText.Controller.Selection.BaseOffset);
        Assert.Equal(-1, editableText.Controller.Selection.ExtentOffset);
    }

    [Fact(DisplayName = "enableInteractiveSelection = false, long-press")]
    public void EnableInteractiveSelectionFalseLongPress()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(OverlayWith(child: new SelectableText("abc def ghi", enableInteractiveSelection: false)));
        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.Equal(-1, editableText.Controller.Selection.BaseOffset);
        Assert.Equal(-1, editableText.Controller.Selection.ExtentOffset);

        // Long press the 'e' to select 'def'.
        Offset ePos = TextOffsetToPosition(tester, 5);
        TestGesture gesture = tester.StartGesture(ePos, kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromSeconds(2));
        gesture.Up();
        tester.Pump();

        Assert.True(editableText.Controller.Selection.IsCollapsed);
        Assert.Equal(-1, editableText.Controller.Selection.BaseOffset);
        Assert.Equal(-1, editableText.Controller.Selection.ExtentOffset);
    }

    [Fact(DisplayName = "Can long press to select")]
    public void CanLongPressToSelect()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(OverlayWith(child: new SelectableText("abc def ghi")));

        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());

        Assert.True(editableText.Controller.Selection.IsCollapsed);

        // Long press the 'e' to select 'def'.
        const int tapIndex = 5;
        Offset ePos = TextOffsetToPosition(tester, tapIndex);
        tester.LongPressAt(ePos);
        tester.Pump();

        // 'def' is selected.
        Assert.Equal(4, editableText.Controller.Selection.BaseOffset);
        Assert.Equal(7, editableText.Controller.Selection.ExtentOffset);

        // Tapping elsewhere immediately collapses and moves the cursor.
        tester.TapAt(TextOffsetToPosition(tester, 9));
        tester.Pump();

        Assert.True(editableText.Controller.Selection.IsCollapsed);
        Assert.Equal(9, editableText.Controller.Selection.BaseOffset);
    }

    [Fact(DisplayName = "Slight movements in longpress don't hide/show handles")]
    public void SlightMovementsInLongpressDontHideShowHandles()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(OverlayWith(child: new SelectableText("abc def ghi")));
        // Long press the 'e' to select 'def', but don't release the gesture.
        Offset ePos = TextOffsetToPosition(tester, 5);
        TestGesture gesture = tester.StartGesture(ePos, kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromSeconds(2));
        tester.PumpAndSettle();

        // Handles are shown.
        Finder fadeFinder = Find.ByType<FadeTransition>();
        Finds.NWidgets(fadeFinder, 2); // 2 handles, 1 toolbar
        FadeTransition handle = tester.Widget<FadeTransition>(fadeFinder.At(0));
        Assert.Equal(1.0, handle.Opacity.Value);

        // Move the gesture very slightly.
        gesture.MoveBy(new Offset(1.0, 1.0));
        tester.Pump(SelectionOverlay.FadeDuration * 0.5);
        handle = tester.Widget<FadeTransition>(fadeFinder.At(0));

        // The handle should still be fully opaque.
        Assert.Equal(1.0, handle.Opacity.Value);
    }

    [Fact(DisplayName = "Mouse long press is just like a tap")]
    public void MouseLongPressIsJustLikeATap()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(OverlayWith(child: new SelectableText("abc def ghi")));

        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());

        // Long press the 'e' using a mouse device.
        const int eIndex = 5;
        Offset ePos = TextOffsetToPosition(tester, eIndex);
        TestGesture gesture = tester.StartGesture(ePos, kind: PointerDeviceKind.Mouse);
        tester.Pump(TimeSpan.FromSeconds(2));
        gesture.Up();
        tester.Pump();

        // The cursor is placed just like a regular tap.
        Assert.Equal(eIndex, editableText.Controller.Selection.BaseOffset);
        Assert.Equal(eIndex, editableText.Controller.Selection.ExtentOffset);
    }

    [Fact(DisplayName = "selectable text basic")]
    public void SelectableTextBasic()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(OverlayWith(child: new SelectableText("selectable")));
        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>());
        // Selectable text cannot open keyboard.
        tester.ShowKeyboard(Find.ByType<SelectableText>());
        Assert.False(tester.TestTextInput.HasAnyClients);
        SkipPastScrollingAnimation(tester);

        Assert.True(editableTextWidget.Controller.Selection.IsCollapsed);

        tester.Tap(Find.ByType<SelectableText>());
        tester.Pump();

        EditableText.EditableTextState editableText = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        // Collapse selection should not paint.
        Assert.False(editableText.SelectionOverlay!.HandlesAreVisible);
        // Long press on the 't' character of text 'selectable' to show context menu.
        const int dIndex = 5;
        Offset dPos = TextOffsetToPosition(tester, dIndex);
        tester.LongPressAt(dPos);
        tester.Pump();

        // Context menu should not have paste and cut.
        Finds.OneWidget(Find.Text("Copy"));
        Finds.Nothing(Find.Text("Paste"));
        Finds.Nothing(Find.Text("Cut"));
    }

    [Fact(DisplayName = "selectable text can disable toolbar options")]
    public void SelectableTextCanDisableToolbarOptions()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            OverlayWith(
                child: new SelectableText("a selectable text", toolbarOptions: new ToolbarOptions(SelectAll: true))));
        const int dIndex = 5;
        Offset dPos = TextOffsetToPosition(tester, dIndex);
        tester.LongPressAt(dPos);
        tester.Pump();
        // Context menu should not have copy.
        Finds.Nothing(Find.Text("Copy"));
        Finds.OneWidget(Find.Text("Select all"));
    }

    [Fact(DisplayName = "Can select text by dragging with a mouse")]
    public void CanSelectTextByDraggingWithAMouse()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new SelectableText("abc def ghi", dragStartBehavior: DragStartBehavior.Down))));
        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>());
        TextEditingController controller = editableTextWidget.Controller;

        Offset ePos = TextOffsetToPosition(tester, 5);
        Offset gPos = TextOffsetToPosition(tester, 8);

        TestGesture gesture = tester.StartGesture(ePos, kind: PointerDeviceKind.Mouse);
        tester.Pump();
        gesture.MoveTo(gPos);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(5, controller.Selection.BaseOffset);
        Assert.Equal(8, controller.Selection.ExtentOffset);
    }

    [Fact(DisplayName = "Continuous dragging does not cause flickering")]
    public void ContinuousDraggingDoesNotCauseFlickering()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new SelectableText(
                        "abc def ghi",
                        dragStartBehavior: DragStartBehavior.Down,
                        style: new TextStyle(FontSize: 10.0)))));
        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>());
        TextEditingController controller = editableTextWidget.Controller;

        int selectionChangedCount = 0;

        controller.AddListener(() =>
        {
            selectionChangedCount++;
        });

        Offset cPos = TextOffsetToPosition(tester, 2); // Index of 'c'.
        Offset gPos = TextOffsetToPosition(tester, 8); // Index of 'g'.
        Offset hPos = TextOffsetToPosition(tester, 9); // Index of 'h'.

        // Drag from 'c' to 'g'.
        TestGesture gesture = tester.StartGesture(cPos, kind: PointerDeviceKind.Mouse);
        tester.Pump();
        gesture.MoveTo(gPos);
        tester.PumpAndSettle();

        Assert.NotEqual(0, selectionChangedCount);
        selectionChangedCount = 0;
        Assert.Equal(2, controller.Selection.BaseOffset);
        Assert.Equal(8, controller.Selection.ExtentOffset);

        // Tiny movement shouldn't cause text selection to change.
        gesture.MoveTo(gPos + new Offset(4.0, 0.0));
        tester.PumpAndSettle();
        Assert.Equal(0, selectionChangedCount);

        // Now a text selection change will occur after a significant movement.
        gesture.MoveTo(hPos);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(1, selectionChangedCount);
        Assert.Equal(2, controller.Selection.BaseOffset);
        Assert.Equal(9, controller.Selection.ExtentOffset);
    }

    [Fact(DisplayName = "Dragging in opposite direction also works")]
    public void DraggingInOppositeDirectionAlsoWorks()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new SelectableText("abc def ghi", dragStartBehavior: DragStartBehavior.Down))));
        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>());
        TextEditingController controller = editableTextWidget.Controller;

        Offset ePos = TextOffsetToPosition(tester, 5);
        Offset gPos = TextOffsetToPosition(tester, 8);

        TestGesture gesture = tester.StartGesture(gPos, kind: PointerDeviceKind.Mouse);
        tester.Pump();
        gesture.MoveTo(ePos);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(8, controller.Selection.BaseOffset);
        Assert.Equal(5, controller.Selection.ExtentOffset);
    }

    [Fact(DisplayName = "Slow mouse dragging also selects text")]
    public void SlowMouseDraggingAlsoSelectsText()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new SelectableText("abc def ghi", dragStartBehavior: DragStartBehavior.Down))));
        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>());
        TextEditingController controller = editableTextWidget.Controller;

        Offset ePos = TextOffsetToPosition(tester, 5);
        Offset gPos = TextOffsetToPosition(tester, 8);

        TestGesture gesture = tester.StartGesture(ePos, kind: PointerDeviceKind.Mouse);
        tester.Pump(TimeSpan.FromSeconds(2));
        gesture.MoveTo(gPos);
        tester.Pump();
        gesture.Up();

        Assert.Equal(5, controller.Selection.BaseOffset);
        Assert.Equal(8, controller.Selection.ExtentOffset);
    }

    [Fact(DisplayName = "Can drag handles to change selection")]
    public void CanDragHandlesToChangeSelection()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new SelectableText("abc def ghi", dragStartBehavior: DragStartBehavior.Down))));
        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>());
        TextEditingController controller = editableTextWidget.Controller;

        // Long press the 'e' to select 'def'.
        Offset ePos = TextOffsetToPosition(tester, 5);
        TestGesture gesture = tester.StartGesture(ePos, kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromSeconds(2));
        gesture.Up();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200)); // skip past the frame where the opacity is zero

        TextSelection selection = controller.Selection;
        Assert.Equal(4, selection.BaseOffset);
        Assert.Equal(7, selection.ExtentOffset);

        RenderEditable renderEditable = FindRenderEditable(tester);
        List<TextSelectionPoint> endpoints = Globalize(
            renderEditable.GetEndpointsForSelection(selection),
            renderEditable);
        Assert.Equal(2, endpoints.Count);

        // Drag the right handle 2 letters to the right.
        // We use a small offset because the endpoint is on the very corner
        // of the handle.
        Offset handlePos = endpoints[1].Point + new Offset(1.0, 1.0);
        Offset newHandlePos = TextOffsetToPosition(tester, 11);
        gesture = tester.StartGesture(handlePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(newHandlePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.Equal(4, controller.Selection.BaseOffset);
        Assert.Equal(11, controller.Selection.ExtentOffset);

        // Drag the left handle 2 letters to the left.
        handlePos = endpoints[0].Point + new Offset(-1.0, 1.0);
        newHandlePos = TextOffsetToPosition(tester, 0);
        gesture = tester.StartGesture(handlePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(newHandlePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(11, controller.Selection.ExtentOffset);
    }

    [Fact(DisplayName = "Dragging handles calls onSelectionChanged")]
    public void DraggingHandlesCallsOnSelectionChanged()
    {
        FrameworkDartTester tester = Tester;
        TextSelection? newSelection = null;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new SelectableText(
                        "abc def ghi",
                        dragStartBehavior: DragStartBehavior.Down,
                        onSelectionChanged: (selection, cause) =>
                        {
                            Assert.Null(newSelection);
                            newSelection = selection;
                        }))));

        // Long press the 'e' to select 'def'.
        Offset ePos = TextOffsetToPosition(tester, 5);
        TestGesture gesture = tester.StartGesture(ePos, kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromSeconds(2));
        gesture.Up();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200)); // skip past the frame where the opacity is zero

        Assert.Equal(4, newSelection!.Value.BaseOffset);
        Assert.Equal(7, newSelection!.Value.ExtentOffset);

        RenderEditable renderEditable = FindRenderEditable(tester);
        List<TextSelectionPoint> endpoints = Globalize(
            renderEditable.GetEndpointsForSelection(newSelection!.Value),
            renderEditable);
        Assert.Equal(2, endpoints.Count);
        newSelection = null;

        // Drag the right handle 2 letters to the right.
        // We use a small offset because the endpoint is on the very corner
        // of the handle.
        Offset handlePos = endpoints[1].Point + new Offset(1.0, 1.0);
        Offset newHandlePos = TextOffsetToPosition(tester, 9);
        gesture = tester.StartGesture(handlePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(newHandlePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.Equal(4, newSelection!.Value.BaseOffset);
        Assert.Equal(9, newSelection!.Value.ExtentOffset);
    }

    [Fact(DisplayName = "Cannot drag one handle past the other")]
    public void CannotDragOneHandlePastTheOther()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new SelectableText("abc def ghi", dragStartBehavior: DragStartBehavior.Down))));
        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>());
        TextEditingController controller = editableTextWidget.Controller;

        // Long press the 'e' to select 'def'.
        Offset ePos = TextOffsetToPosition(tester, 5); // Position before 'e'.
        TestGesture gesture = tester.StartGesture(ePos, kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromSeconds(2));
        gesture.Up();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200)); // skip past the frame where the opacity is zero

        TextSelection selection = controller.Selection;
        Assert.Equal(4, selection.BaseOffset);
        Assert.Equal(7, selection.ExtentOffset);

        RenderEditable renderEditable = FindRenderEditable(tester);
        List<TextSelectionPoint> endpoints = Globalize(
            renderEditable.GetEndpointsForSelection(selection),
            renderEditable);
        Assert.Equal(2, endpoints.Count);

        // Drag the right handle until there's only 1 char selected.
        // We use a small offset because the endpoint is on the very corner
        // of the handle.
        Offset handlePos = endpoints[1].Point + new Offset(4.0, 0.0);
        Offset newHandlePos = TextOffsetToPosition(tester, 5); // Position before 'e'.
        gesture = tester.StartGesture(handlePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(newHandlePos);
        tester.Pump();

        Assert.Equal(4, controller.Selection.BaseOffset);
        Assert.Equal(5, controller.Selection.ExtentOffset);

        newHandlePos = TextOffsetToPosition(tester, 2); // Position before 'c'.
        gesture.MoveTo(newHandlePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.Equal(4, controller.Selection.BaseOffset);
        // The selection doesn't move beyond the left handle. There's always at
        // least 1 char selected.
        Assert.Equal(5, controller.Selection.ExtentOffset);
    }

    [Fact(DisplayName = "Selectable height with maxLine")]
    public void SelectableHeightWithMaxLine()
    {
        FrameworkDartTester tester = Tester;
        Widget SelectableTextBuilder(string text = "", int? maxLines = 1, int? minLines = null)
        {
            return Boilerplate(
                child: new SelectableText(
                    text,
                    style: new TextStyle(Color: MaterialColors.Black, FontSize: 34.0),
                    maxLines: maxLines,
                    minLines: minLines));
        }
        tester.PumpWidget(SelectableTextBuilder());

        RenderBox FindTextBox() => tester.RenderObject<RenderBox>(Find.ByType<SelectableText>());

        RenderBox textBox = FindTextBox();
        Size emptyInputSize = textBox.Size;

        tester.PumpWidget(SelectableTextBuilder(text: "No wrapping here."));
        Assert.Equal(textBox, FindTextBox());
        Assert.Equal(emptyInputSize.Height, textBox.Size.Height);

        // Even when entering multiline text, SelectableText doesn't grow. It's a single
        // line input.
        tester.PumpWidget(SelectableTextBuilder(text: ThreeLines));
        Assert.Equal(textBox, FindTextBox());
        Assert.Equal(emptyInputSize.Height, textBox.Size.Height);

        // maxLines: 3 makes the SelectableText 3 lines tall.
        tester.PumpWidget(SelectableTextBuilder(maxLines: 3));
        Assert.Equal(textBox, FindTextBox());
        Assert.True(textBox.Size.Height > emptyInputSize.Height);

        Size threeLineInputSize = textBox.Size;

        // Filling with 3 lines of text stays the same size.
        tester.PumpWidget(SelectableTextBuilder(text: ThreeLines, maxLines: 3));
        Assert.Equal(textBox, FindTextBox());
        Assert.Equal(threeLineInputSize.Height, textBox.Size.Height);

        // An extra line won't increase the size because we max at 3.
        tester.PumpWidget(SelectableTextBuilder(text: MoreThanFourLines, maxLines: 3));
        Assert.Equal(textBox, FindTextBox());
        Assert.Equal(threeLineInputSize.Height, textBox.Size.Height);

        // But now it will... but it will max at four.
        tester.PumpWidget(SelectableTextBuilder(text: MoreThanFourLines, maxLines: 4));
        Assert.Equal(textBox, FindTextBox());
        Assert.True(textBox.Size.Height > threeLineInputSize.Height);

        Size fourLineInputSize = textBox.Size;

        // Now it won't max out until the end.
        tester.PumpWidget(SelectableTextBuilder(maxLines: null));
        Assert.Equal(textBox, FindTextBox());
        Assert.Equal(emptyInputSize, textBox.Size);
        tester.PumpWidget(SelectableTextBuilder(text: ThreeLines, maxLines: null));
        Assert.Equal(threeLineInputSize.Height, textBox.Size.Height);
        tester.PumpWidget(SelectableTextBuilder(text: MoreThanFourLines, maxLines: null));
        Assert.True(textBox.Size.Height > fourLineInputSize.Height);
    }

    [Fact(DisplayName = "Can drag handles to change selection in multiline")]
    public void CanDragHandlesToChangeSelectionInMultiline()
    {
        FrameworkDartTester tester = Tester;
        string testValue = ThreeLines;
        tester.PumpWidget(
            OverlayWith(
                child: new SelectableText(
                    testValue,
                    dragStartBehavior: DragStartBehavior.Down,
                    style: new TextStyle(Color: MaterialColors.Black, FontSize: 34.0),
                    maxLines: 3)));

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>());
        TextEditingController controller = editableTextWidget.Controller;

        // Check that the text spans multiple lines.
        Offset firstPos = TextOffsetToPosition(tester, testValue.IndexOf("First", StringComparison.Ordinal));
        Offset secondPos = TextOffsetToPosition(tester, testValue.IndexOf("Second", StringComparison.Ordinal));
        Offset thirdPos = TextOffsetToPosition(tester, testValue.IndexOf("Third", StringComparison.Ordinal));
        Offset middleStringPos = TextOffsetToPosition(tester, testValue.IndexOf("irst", StringComparison.Ordinal));

        Assert.Equal(24.5, firstPos.Dx);
        Assert.Equal(24.5, secondPos.Dx);
        Assert.Equal(24.5, thirdPos.Dx);
        Assert.Equal(58.5, middleStringPos.Dx);
        Assert.Equal(secondPos.Dx, firstPos.Dx);
        Assert.Equal(thirdPos.Dx, firstPos.Dx);
        Assert.True(firstPos.Dy < secondPos.Dy);
        Assert.True(secondPos.Dy < thirdPos.Dy);

        // Long press the 'n' in 'until' to select the word.
        Offset untilPos = TextOffsetToPosition(tester, testValue.IndexOf("until", StringComparison.Ordinal) + 1);
        TestGesture gesture = tester.StartGesture(untilPos, kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromSeconds(2));
        gesture.Up();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200)); // skip past the frame where the opacity is zero

        Assert.Equal(39, controller.Selection.BaseOffset);
        Assert.Equal(44, controller.Selection.ExtentOffset);

        RenderEditable renderEditable = FindRenderEditable(tester);
        List<TextSelectionPoint> endpoints = Globalize(
            renderEditable.GetEndpointsForSelection(controller.Selection),
            renderEditable);
        Assert.Equal(2, endpoints.Count);

        // Drag the right handle to the third line, just after 'Third'.
        Offset handlePos = endpoints[1].Point + new Offset(1.0, 1.0);
        // The distance below the y value returned by textOffsetToPosition required
        // to register a full vertical line drag.
        var downLineOffset = new Offset(0.0, 3.0);
        Offset newHandlePos = TextOffsetToPosition(tester, testValue.IndexOf("Third", StringComparison.Ordinal) + 5)
            + downLineOffset;
        gesture = tester.StartGesture(handlePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(newHandlePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.Equal(new TextSelection(BaseOffset: 39, ExtentOffset: 50), controller.Selection);

        // Drag the left handle to the first line, just after 'First'.
        handlePos = endpoints[0].Point + new Offset(-1.0, 1.0);
        newHandlePos = TextOffsetToPosition(tester, testValue.IndexOf("First", StringComparison.Ordinal) + 5);
        gesture = tester.StartGesture(handlePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(newHandlePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.Equal(5, controller.Selection.BaseOffset);
        Assert.Equal(50, controller.Selection.ExtentOffset);
        tester.Tap(Find.Text("Copy"));
        tester.Pump();
        Assert.True(controller.Selection.IsCollapsed);
    }

    [Fact(DisplayName = "Can scroll multiline input")]
    public void CanScrollMultilineInput()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            OverlayWith(
                child: new SelectableText(
                    MoreThanFourLines,
                    dragStartBehavior: DragStartBehavior.Down,
                    style: new TextStyle(Color: MaterialColors.Black, FontSize: 34.0),
                    maxLines: 2)));

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>());
        TextEditingController controller = editableTextWidget.Controller;
        RenderBox FindInputBox() => tester.RenderObject<RenderBox>(Find.ByType<SelectableText>());

        RenderBox inputBox = FindInputBox();

        // Check that the last line of text is not displayed.
        Offset firstPos = TextOffsetToPosition(tester, MoreThanFourLines.IndexOf("First", StringComparison.Ordinal));
        Offset fourthPos = TextOffsetToPosition(
            tester,
            MoreThanFourLines.IndexOf("Fourth", StringComparison.Ordinal));
        Assert.Equal(0.0, firstPos.Dx);
        Assert.Equal(0.0, fourthPos.Dx);
        Assert.Equal(fourthPos.Dx, firstPos.Dx);
        Assert.True(firstPos.Dy < fourthPos.Dy);
        Assert.True(inputBox.HitTest(new BoxHitTestResult(), position: inputBox.GlobalToLocal(firstPos)));
        Assert.False(inputBox.HitTest(new BoxHitTestResult(), position: inputBox.GlobalToLocal(fourthPos)));

        TestGesture gesture = tester.StartGesture(firstPos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveBy(new Offset(0.0, -1000.0));
        tester.Pump(TimeSpan.FromSeconds(1));
        // Wait and drag again to trigger https://github.com/flutter/flutter/issues/6329
        // (No idea why this is necessary, but the bug wouldn't repro without it.)
        gesture.MoveBy(new Offset(0.0, -1000.0));
        tester.Pump(TimeSpan.FromSeconds(1));
        gesture.Up();
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        // Now the first line is scrolled up, and the fourth line is visible.
        Offset newFirstPos = TextOffsetToPosition(
            tester,
            MoreThanFourLines.IndexOf("First", StringComparison.Ordinal));
        Offset newFourthPos = TextOffsetToPosition(
            tester,
            MoreThanFourLines.IndexOf("Fourth", StringComparison.Ordinal));

        Assert.True(newFirstPos.Dy < firstPos.Dy);
        Assert.False(inputBox.HitTest(new BoxHitTestResult(), position: inputBox.GlobalToLocal(newFirstPos)));
        Assert.True(inputBox.HitTest(new BoxHitTestResult(), position: inputBox.GlobalToLocal(newFourthPos)));

        // Now try scrolling by dragging the selection handle.
        // Long press the middle of the word "won't" in the fourth line.
        Offset selectedWordPos = TextOffsetToPosition(
            tester,
            MoreThanFourLines.IndexOf("Fourth line", StringComparison.Ordinal) + 14);

        gesture = tester.StartGesture(selectedWordPos, kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromSeconds(1));
        gesture.Up();
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        Assert.Equal(77, controller.Selection.Base.Offset);
        Assert.Equal(82, controller.Selection.Extent.Offset);
        // Sanity check for the word selected is the intended one.
        Assert.Equal("won't", controller.Text[controller.Selection.BaseOffset..controller.Selection.ExtentOffset]);

        RenderEditable renderEditable = FindRenderEditable(tester);
        List<TextSelectionPoint> endpoints = Globalize(
            renderEditable.GetEndpointsForSelection(controller.Selection),
            renderEditable);
        Assert.Equal(2, endpoints.Count);

        // Drag the left handle to the first line, just after 'First'.
        Offset handlePos = endpoints[0].Point + new Offset(-1, 1);
        Offset newHandlePos = TextOffsetToPosition(
            tester,
            MoreThanFourLines.IndexOf("First", StringComparison.Ordinal) + 5);
        gesture = tester.StartGesture(handlePos, kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromSeconds(1));
        gesture.MoveTo(newHandlePos + new Offset(0.0, -10.0));
        tester.Pump(TimeSpan.FromSeconds(1));
        gesture.Up();
        tester.Pump(TimeSpan.FromSeconds(1));

        // The text should have scrolled up with the handle to keep the active
        // cursor visible, back to its original position.
        newFirstPos = TextOffsetToPosition(tester, MoreThanFourLines.IndexOf("First", StringComparison.Ordinal));
        newFourthPos = TextOffsetToPosition(tester, MoreThanFourLines.IndexOf("Fourth", StringComparison.Ordinal));
        Assert.Equal(firstPos.Dy, newFirstPos.Dy);
        Assert.True(inputBox.HitTest(new BoxHitTestResult(), position: inputBox.GlobalToLocal(newFirstPos)));
        Assert.False(inputBox.HitTest(new BoxHitTestResult(), position: inputBox.GlobalToLocal(newFourthPos)));
    }

    [Fact(DisplayName = "ScrollBehavior can be overridden")]
    public void ScrollBehaviorCanBeOverridden()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            Boilerplate(
                child: new SelectableText(
                    MoreThanFourLines,
                    dragStartBehavior: DragStartBehavior.Down,
                    style: new TextStyle(Color: MaterialColors.Black, FontSize: 34.0),
                    maxLines: 2)));
        Assert.Null(tester.Widget<EditableText>(Find.ByType<EditableText>()).ScrollBehavior);
        Assert.NotNull(tester.Widget<Scrollable>(Find.ByType<Scrollable>()).ScrollBehavior);

        var behavior = new ScrollBehavior();
        behavior.CopyWith(scrollbars: false);
        tester.PumpWidget(
            Boilerplate(
                child: new SelectableText(
                    MoreThanFourLines,
                    dragStartBehavior: DragStartBehavior.Down,
                    style: new TextStyle(Color: MaterialColors.Black, FontSize: 34.0),
                    maxLines: 2,
                    scrollBehavior: behavior)));
        Assert.Equal(behavior, tester.Widget<EditableText>(Find.ByType<EditableText>()).ScrollBehavior);
        Assert.Equal(behavior, tester.Widget<Scrollable>(Find.ByType<Scrollable>()).ScrollBehavior);
    }

    [Fact(DisplayName = "minLines cannot be greater than maxLines")]
    public void MinLinesCannotBeGreaterThanMaxLines()
    {
        FrameworkDartTester tester = Tester;
        // The port reports invalid constructor arguments as ArgumentException.
        ArgumentException error = Assert.Throws<ArgumentException>(() =>
        {
            tester.PumpWidget(
                OverlayWith(
                    child: new SizedBox(
                        width: 300.0,
                        child: new SelectableText("abcd", minLines: 4, maxLines: 3))));
        });
        Assert.Contains("minLines can't be greater than maxLines", error.ToString());
    }

    [Fact(DisplayName = "Selectable height with minLine")]
    public void SelectableHeightWithMinLine()
    {
        FrameworkDartTester tester = Tester;
        Widget SelectableTextBuilder(string text = "", int? maxLines = 1, int? minLines = null)
        {
            return Boilerplate(
                child: new SelectableText(
                    text,
                    style: new TextStyle(Color: MaterialColors.Black, FontSize: 34.0),
                    maxLines: maxLines,
                    minLines: minLines));
        }
        tester.PumpWidget(SelectableTextBuilder());

        RenderBox FindTextBox() => tester.RenderObject<RenderBox>(Find.ByType<SelectableText>());

        RenderBox textBox = FindTextBox();
        Size emptyInputSize = textBox.Size;

        // Even if the text is a one liner, minimum height of SelectableText will determined by minLines.
        tester.PumpWidget(SelectableTextBuilder(text: "No wrapping here.", minLines: 2, maxLines: 3));
        Assert.Equal(textBox, FindTextBox());
        Assert.Equal(emptyInputSize.Height * 2, textBox.Size.Height);
    }

    [Fact(DisplayName = "Can align to center")]
    public void CanAlignToCenter()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            OverlayWith(
                child: new SizedBox(width: 300.0, child: new SelectableText("abcd", textAlign: TextAlign.Center))));

        RenderEditable editable = FindRenderEditable(tester);

        Offset topLeft = editable.LocalToGlobal(editable.GetLocalRectForCaret(new TextPosition(Offset: 2)).TopLeft);

        Assert.Equal(399.0, topLeft.Dx);
    }

    [Fact(DisplayName = "Can align to center within center")]
    public void CanAlignToCenterWithinCenter()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            OverlayWith(
                child: new SizedBox(
                    width: 300.0,
                    child: new Center(child: new SelectableText("abcd", textAlign: TextAlign.Center)))));

        RenderEditable editable = FindRenderEditable(tester);

        Offset topLeft = editable.LocalToGlobal(editable.GetLocalRectForCaret(new TextPosition(Offset: 2)).TopLeft);

        Assert.Equal(399.0, topLeft.Dx);
    }

    [Fact(DisplayName = "Tapping outside SelectableText clears the selection")]
    public void TappingOutsideSelectableTextClearsTheSelection()
    {
        FrameworkDartTester tester = Tester;
        void SetAppLifecycleState(AppLifecycleState state)
        {
            ByteData? message = new StringCodec().EncodeMessage(
                $"AppLifecycleState.{state.ToString().ToLowerInvariant()}");
            _ = tester.Binding.DefaultBinaryMessenger.HandlePlatformMessage(
                "flutter/lifecycle",
                message,
                _ =>
                {
                });
        }

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new Column(children: [
                            new SelectableText("first selectable text"),
                            new SelectableText("second selectable text")
                        ])))));
        // Setting the app lifecycle state to AppLifecycleState.resumed to simulate
        // an applications default running mode, i.e. the application window is focused.
        SetAppLifecycleState(AppLifecycleState.Resumed);
        tester.PumpAndSettle();

        // First tap on the first SelectableText sets the cursor.
        tester.TapAt(TextOffsetToPosition(tester, 5));
        tester.PumpAndSettle();

        EditableText editableTextWidgetFirst = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controllerA = editableTextWidgetFirst.Controller;
        EditableText editableTextWidgetSecond = tester.Widget<EditableText>(Find.ByType<EditableText>().Last);
        TextEditingController controllerB = editableTextWidgetSecond.Controller;

        Assert.Equal(TextSelection.Collapsed(offset: 5), controllerA.Selection);
        Assert.Equal(TextSelection.Collapsed(-1), controllerB.Selection);

        // Tapping on the second SelectableText sets the cursor on it, and clears the selection from
        // the first SelectableText.
        Offset selectableTextStart = tester.GetTopLeft(Find.ByType<SelectableText>().Last);
        tester.TapAt(selectableTextStart);
        tester.PumpAndSettle();
        Assert.Equal(TextSelection.Collapsed(-1), controllerA.Selection);
        Assert.Equal(TextSelection.Collapsed(offset: 0), controllerB.Selection);

        // Setting the app lifecycle state to AppLifecycleState.inactive to simulate
        // a lose of window focus. Selection should remain the same.
        SetAppLifecycleState(AppLifecycleState.Inactive);
        tester.PumpAndSettle();
        Assert.Equal(TextSelection.Collapsed(-1), controllerA.Selection);
        Assert.Equal(TextSelection.Collapsed(offset: 0), controllerB.Selection);
    }

    [Fact(DisplayName = "Selectable text is skipped during focus traversal")]
    public void SelectableTextIsSkippedDuringFocusTraversal()
    {
        FrameworkDartTester tester = Tester;
        var firstFieldFocus = new FocusNode();
        AddTearDown(firstFieldFocus.Dispose);
        var lastFieldFocus = new FocusNode();
        AddTearDown(lastFieldFocus.Dispose);

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new Column(children: [
                            new TextField(focusNode: firstFieldFocus, autofocus: true),
                            new SelectableText("some text"),
                            new TextField(focusNode: lastFieldFocus)
                        ])))));

        tester.Pump();

        Assert.True(firstFieldFocus.HasFocus);
        Assert.False(lastFieldFocus.HasFocus);

        firstFieldFocus.NextFocus();
        tester.Pump();

        // Expecting focus to skip straight to the second field.
        Assert.False(firstFieldFocus.HasFocus);
        Assert.True(lastFieldFocus.HasFocus);
    }

    [Fact(DisplayName = "strut basic single line")]
    public void StrutBasicSingleLine()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(platform: TargetPlatform.Android, useMaterial3: false),
                home: new MaterialWidget(child: new Center(child: new SelectableText("something")))));

        Assert.Equal(new Size(129.0, 14.0), tester.GetSize(Find.ByType<SelectableText>()));
    }

    [Fact(DisplayName = "strut TextStyle increases height")]
    public void StrutTextStyleIncreasesHeight()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(platform: TargetPlatform.Android, useMaterial3: false),
                home: new MaterialWidget(
                    child: new Center(child: new SelectableText("something", style: new TextStyle(FontSize: 20))))));

        Assert.Equal(new Size(183.0, 20.0), tester.GetSize(Find.ByType<SelectableText>()));

        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(platform: TargetPlatform.Android, useMaterial3: false),
                home: new MaterialWidget(
                    child: new Center(
                        child: new SelectableText(
                            "something",
                            style: new TextStyle(FontSize: 20),
                            strutStyle: StrutStyle.Disabled)))));

        Assert.Equal(new Size(183.0, 20.0), tester.GetSize(Find.ByType<SelectableText>()));
    }

    [Fact(DisplayName = "strut basic multi line")]
    public void StrutBasicMultiLine()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(platform: TargetPlatform.Android, useMaterial3: false),
                home: new MaterialWidget(child: new Center(child: new SelectableText("something", maxLines: 6)))));

        Assert.Equal(new Size(129.0, 84.0), tester.GetSize(Find.ByType<SelectableText>()));
    }

    [Fact(DisplayName = "strut no force small strut")]
    public void StrutNoForceSmallStrut()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(platform: TargetPlatform.Android, useMaterial3: false),
                home: new MaterialWidget(
                    child: new Center(
                        child: new SelectableText(
                            "something",
                            maxLines: 6,
                            strutStyle: new StrutStyle(
                                // The small strut is overtaken by the larger
                                // TextStyle fontSize.
                                FontSize: 5))))));

        Assert.Equal(new Size(129.0, 84.0), tester.GetSize(Find.ByType<SelectableText>()));
    }

    [Fact(DisplayName = "strut no force large strut")]
    public void StrutNoForceLargeStrut()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(platform: TargetPlatform.Android, useMaterial3: false),
                home: new MaterialWidget(
                    child: new Center(
                        child: new SelectableText(
                            "something",
                            maxLines: 6,
                            strutStyle: new StrutStyle(FontSize: 25))))));

        Assert.Equal(new Size(129.0, 150.0), tester.GetSize(Find.ByType<SelectableText>()));
    }

    [Fact(DisplayName = "strut height override")]
    public void StrutHeightOverride()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(platform: TargetPlatform.Android, useMaterial3: false),
                home: new MaterialWidget(
                    child: new Center(
                        child: new SelectableText(
                            "something",
                            maxLines: 3,
                            strutStyle: new StrutStyle(FontSize: 8, ForceStrutHeight: true))))));

        Assert.Equal(new Size(129.0, 24.0), tester.GetSize(Find.ByType<SelectableText>()));
    }

    [Fact(DisplayName = "strut forces field taller")]
    public void StrutForcesFieldTaller()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(platform: TargetPlatform.Android, useMaterial3: false),
                home: new MaterialWidget(
                    child: new Center(
                        child: new SelectableText(
                            "something",
                            maxLines: 3,
                            style: new TextStyle(FontSize: 10),
                            strutStyle: new StrutStyle(FontSize: 18, ForceStrutHeight: true))))));

        Assert.Equal(new Size(93.0, 54.0), tester.GetSize(Find.ByType<SelectableText>()));
    }

    [Fact(DisplayName = "Caret center position")]
    public void CaretCenterPosition()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            OverlayWith(
                child: new SizedBox(width: 300.0, child: new SelectableText("abcd", textAlign: TextAlign.Center))));

        RenderEditable editable = FindRenderEditable(tester);

        Offset topLeft = editable.LocalToGlobal(editable.GetLocalRectForCaret(new TextPosition(Offset: 4)).TopLeft);
        Assert.Equal(427, topLeft.Dx);

        topLeft = editable.LocalToGlobal(editable.GetLocalRectForCaret(new TextPosition(Offset: 3)).TopLeft);
        Assert.Equal(413, topLeft.Dx);

        topLeft = editable.LocalToGlobal(editable.GetLocalRectForCaret(new TextPosition(Offset: 2)).TopLeft);
        Assert.Equal(399, topLeft.Dx);

        topLeft = editable.LocalToGlobal(editable.GetLocalRectForCaret(new TextPosition(Offset: 1)).TopLeft);
        Assert.Equal(385, topLeft.Dx);
    }

    [Fact(DisplayName = "Caret indexes into trailing whitespace center align")]
    public void CaretIndexesIntoTrailingWhitespaceCenterAlign()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            OverlayWith(
                child: new SizedBox(
                    width: 300.0,
                    child: new SelectableText("abcd    ", textAlign: TextAlign.Center))));

        RenderEditable editable = FindRenderEditable(tester);

        Offset topLeft = editable.LocalToGlobal(editable.GetLocalRectForCaret(new TextPosition(Offset: 7)).TopLeft);
        Assert.Equal(469, topLeft.Dx);

        topLeft = editable.LocalToGlobal(editable.GetLocalRectForCaret(new TextPosition(Offset: 8)).TopLeft);
        Assert.Equal(483, topLeft.Dx);

        topLeft = editable.LocalToGlobal(editable.GetLocalRectForCaret(new TextPosition(Offset: 4)).TopLeft);
        Assert.Equal(427, topLeft.Dx);

        topLeft = editable.LocalToGlobal(editable.GetLocalRectForCaret(new TextPosition(Offset: 3)).TopLeft);
        Assert.Equal(413, topLeft.Dx);

        topLeft = editable.LocalToGlobal(editable.GetLocalRectForCaret(new TextPosition(Offset: 2)).TopLeft);
        Assert.Equal(399, topLeft.Dx);

        topLeft = editable.LocalToGlobal(editable.GetLocalRectForCaret(new TextPosition(Offset: 1)).TopLeft);
        Assert.Equal(385, topLeft.Dx);
    }

    [Fact(DisplayName = "selection handles are rendered and not faded away")]
    public void SelectionHandlesAreRenderedAndNotFadedAway()
    {
        FrameworkDartTester tester = Tester;
        const string testText = "lorem ipsum";
        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new SelectableText(testText))));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        RenderEditable renderEditable = state.RenderEditableObject;

        tester.TapAt(new Offset(20, 10));
        renderEditable.SelectWord(cause: SelectionChangedCause.LongPress);
        tester.PumpAndSettle();

        List<FadeTransition> transitions = Find.Descendant(
            of: Find.ByWidgetPredicate(w => w.GetType().Name == "SelectionHandleOverlay"),
            matching: Find.ByType<FadeTransition>()).Evaluate()
            .Select(e => e.Widget).Cast<FadeTransition>()
            .ToList();
        Assert.Equal(2, transitions.Count);
        FadeTransition left = transitions[0];
        FadeTransition right = transitions[1];

        Assert.Equal(1.0, left.Opacity.Value);
        Assert.Equal(1.0, right.Opacity.Value);
    }

    [Theory(DisplayName = "selection handles are rendered and not faded away")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void SelectionHandlesAreRenderedAndNotFadedAway2(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        const string testText = "lorem ipsum";

        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new SelectableText(testText))));

        RenderEditable renderEditable = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>()).RenderEditableObject;

        tester.TapAt(new Offset(20, 10));
        renderEditable.SelectWord(cause: SelectionChangedCause.LongPress);
        tester.PumpAndSettle();

        List<Widget> transitions = Find.ByType<FadeTransition>().Evaluate().Select(e => e.Widget).ToList();
        Assert.Equal(2, transitions.Count);
        var left = (FadeTransition)transitions[0];
        var right = (FadeTransition)transitions[1];

        Assert.Equal(1.0, left.Opacity.Value);
        Assert.Equal(1.0, right.Opacity.Value);
    }

    [Fact(DisplayName = "Long press shows handles and toolbar")]
    public void LongPressShowsHandlesAndToolbar()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new SelectableText("abc def ghi"))));

        // Long press at 'e' in 'def'.
        Offset ePos = TextOffsetToPosition(tester, 5);
        tester.LongPressAt(ePos);
        tester.PumpAndSettle();

        EditableText.EditableTextState editableText = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.True(editableText.SelectionOverlay!.HandlesAreVisible);
        Assert.True(editableText.SelectionOverlay!.ToolbarIsVisible);
    }

    [Fact(DisplayName = "Double tap shows handles and toolbar")]
    public void DoubleTapShowsHandlesAndToolbar()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new SelectableText("abc def ghi"))));

        // Double tap at 'e' in 'def'.
        Offset ePos = TextOffsetToPosition(tester, 5);
        tester.TapAt(ePos);
        tester.Pump(TimeSpan.FromMilliseconds(50));
        tester.TapAt(ePos);
        tester.Pump();

        EditableText.EditableTextState editableText = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.True(editableText.SelectionOverlay!.HandlesAreVisible);
        Assert.True(editableText.SelectionOverlay!.ToolbarIsVisible);
    }

    [Fact(DisplayName = "Mouse tap does not show handles nor toolbar")]
    public void MouseTapDoesNotShowHandlesNorToolbar()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new SelectableText("abc def ghi"))));

        // Long press to trigger the selectable text.
        Offset ePos = TextOffsetToPosition(tester, 5);
        TestGesture gesture = tester.StartGesture(ePos, kind: PointerDeviceKind.Mouse);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        EditableText.EditableTextState editableText = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.False(editableText.SelectionOverlay!.ToolbarIsVisible);
        Assert.False(editableText.SelectionOverlay!.HandlesAreVisible);
    }

    [Fact(DisplayName = "Mouse long press does not show handles nor toolbar")]
    public void MouseLongPressDoesNotShowHandlesNorToolbar()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new SelectableText("abc def ghi"))));

        // Long press to trigger the selectable text.
        Offset ePos = TextOffsetToPosition(tester, 5);
        TestGesture gesture = tester.StartGesture(ePos, kind: PointerDeviceKind.Mouse);
        tester.Pump(TimeSpan.FromSeconds(2));
        gesture.Up();
        tester.Pump();

        EditableText.EditableTextState editableText = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.False(editableText.SelectionOverlay!.ToolbarIsVisible);
        Assert.False(editableText.SelectionOverlay!.HandlesAreVisible);
    }

    [Fact(DisplayName = "Mouse double tap does not show handles nor toolbar")]
    public void MouseDoubleTapDoesNotShowHandlesNorToolbar()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new SelectableText("abc def ghi"))));

        // Double tap to trigger the selectable text.
        Offset selectableTextPos = tester.GetCenter(Find.ByType<SelectableText>());
        TestGesture gesture = tester.StartGesture(selectableTextPos, kind: PointerDeviceKind.Mouse);
        tester.Pump(TimeSpan.FromMilliseconds(50));
        gesture.Up();
        tester.Pump();
        gesture.Down(selectableTextPos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        EditableText.EditableTextState editableText = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.False(editableText.SelectionOverlay!.ToolbarIsVisible);
        Assert.False(editableText.SelectionOverlay!.HandlesAreVisible);
    }

    [Fact(DisplayName = "keeps alive when has focus")]
    public void KeepsAliveWhenHasFocus()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new DefaultTabController(
                    length: 2,
                    child: new Scaffold(
                        body: new NestedScrollView(
                            headerSliverBuilder: (context, innerBoxIsScrolled) =>
                            {
                                return [
                                    new SliverToBoxAdapter(
                                        child: new Container(
                                            height: 200,
                                            color: MaterialColors.Black12,
                                            child: new Center(child: new Text("Sliver 1")))),
                                    new SliverToBoxAdapter(
                                        child: new Center(
                                            child: new TabBar(
                                                labelColor: MaterialColors.Black,
                                                tabs: [
                                                    new Tab(text: "Sliver Tab 1"),
                                                    new Tab(text: "Sliver Tab 2")
                                                ])))
                                ];
                            },
                            body: new TabBarView(children: [
                                new Padding(insets: EdgeInsets.Only(top: 100.0), child: new Text("Regular Text")),
                                new Padding(
                                    insets: EdgeInsets.Only(top: 100.0),
                                    child: new SelectableText("Selectable Text"))
                            ]))))));

        // Without any selection, the offscreen widget is disposed and can't be
        // found, for both Text and SelectableText.
        Finds.OneWidget(Find.Text("Regular Text", skipOffstage: false));
        Finds.Nothing(Find.ByType<SelectableText>(skipOffstage: false));

        tester.Tap(Find.Text("Sliver Tab 2"));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Regular Text", skipOffstage: false));
        Finds.OneWidget(Find.ByType<SelectableText>(skipOffstage: false));

        tester.Tap(Find.Text("Sliver Tab 1"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Regular Text", skipOffstage: false));
        Finds.Nothing(Find.ByType<SelectableText>(skipOffstage: false));

        // Switch back to tab 2 and select some text in SelectableText.
        tester.Tap(Find.Text("Sliver Tab 2"));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Regular Text", skipOffstage: false));
        Finds.OneWidget(Find.ByType<SelectableText>(skipOffstage: false));

        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.False(editableText.Controller.Selection.IsValid);
        tester.TapAt(TextOffsetToPosition(tester, 4));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        tester.TapAt(TextOffsetToPosition(tester, 4));
        tester.PumpAndSettle();
        Assert.True(editableText.Controller.Selection.IsValid);
        Assert.Equal(0, editableText.Controller.Selection.BaseOffset);
        Assert.Equal("Selectable".Length, editableText.Controller.Selection.ExtentOffset);

        // Switch back to tab 1. The SelectableText remains because it is preserving
        // its selection.
        tester.Tap(Find.Text("Sliver Tab 1"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Regular Text", skipOffstage: false));
        Finds.OneWidget(Find.ByType<SelectableText>(skipOffstage: false));
    }

    [Fact(DisplayName = "SelectableText text span style is merged with default text style")]
    public void SelectableTextTextSpanStyleIsMergedWithDefaultTextStyle()
    {
        FrameworkDartTester tester = Tester;
        // This is a regression test for https://github.com/flutter/flutter/issues/71389
        var textStyle = new TextStyle(Color: new Color(0xFF00FF00), FontSize: 12.0);

        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: SelectableText.Rich(new TextSpan(text: "Abcd", style: textStyle))));

        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.Equal(textStyle.FontSize, editableText.Style.FontSize);
    }

    [Fact(DisplayName = "SelectableText text span style is merged with default text style")]
    public void SelectableTextTextSpanStyleIsMergedWithDefaultTextStyle2()
    {
        FrameworkDartTester tester = Tester;
        TextSelection? selection = null;
        int count = 0;

        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new SelectableText(
                    "I love Flutter!",
                    onSelectionChanged: (s, _) =>
                    {
                        selection = s;
                        count++;
                    })));

        Assert.Null(selection);
        Assert.Equal(0, count);

        // Tap to put the cursor before the "F".
        const int index = 7;
        tester.TapAt(TextOffsetToPosition(tester, index));
        tester.Pump(TimeSpan.FromMilliseconds(500));
        Assert.Equal(TextSelection.Collapsed(offset: index), selection);
        Assert.Equal(1, count); // The `onSelectionChanged` will be triggered one time.

        // Tap on the same location again.
        tester.TapAt(TextOffsetToPosition(tester, index));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.Equal(TextSelection.Collapsed(offset: index), selection);
        Assert.Equal(1, count); // The `onSelectionChanged` will not be triggered.
    }

    [Fact(DisplayName = "Off-screen selected text doesn't throw exception")]
    public void OffScreenSelectedTextDoesntThrowException()
    {
        FrameworkDartTester tester = Tester;
        // This is a regression test for https://github.com/flutter/flutter/issues/123527
        TextSelection? selection = null;
        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new MaterialWidget(
                    child: new Builder(builder: context =>
                    {
                        return new Column(children: [
                            new Expanded(
                                child: ListView.Builder(
                                    itemCount: 100,
                                    itemBuilder: (context, index) =>
                                    {
                                        return new SelectableText(
                                            $"I love Flutter! {index}",
                                            onSelectionChanged: (s, _) =>
                                            {
                                                selection = s;
                                            });
                                    })),
                            new TextButton(
                                onPressed: () =>
                                {
                                    Navigator.Pop(context);
                                },
                                child: new Text("Pop"))
                        ]);
                    }))));

        Assert.Null(selection);

        Offset selectableTextStart = tester.GetTopLeft(Find.ByType<SelectableText>().First);
        TestGesture gesture = tester.StartGesture(
            selectableTextStart + new Offset(50, 5),
            kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromMilliseconds(500));
        gesture.Up();

        Assert.NotNull(selection);

        tester.Drag(Find.ByType<ListView>(), new Offset(0.0, -3000.0));
        tester.PumpAndSettle();

        tester.Tap(Find.Text("Pop"));
        tester.PumpAndSettle();

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "SelectableText does not crash at zero area")]
    public void SelectableTextDoesNotCrashAtZeroArea()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(home: new Center(child: SizedBox.Shrink(child: new SelectableText("XYZ")))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<SelectableText>()));

        // Manually set a selection to trigger the code path that was crashing.
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        state.UpdateEditingValue(
            new TextEditingValue(text: "XYZ", selection: new TextSelection(BaseOffset: 0, ExtentOffset: 3)));
        tester.Pump();
    }
}
