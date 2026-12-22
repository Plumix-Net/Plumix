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
public sealed class TextFieldDragSelectionDartParityTests : TextFieldDartTestBase
{
    [Fact(DisplayName = "Can select text by dragging with a mouse")]
    public void CanSelectTextByDraggingWithAMouse()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new TextField(dragStartBehavior: DragStartBehavior.Down, controller: controller))));

        const string testValue = "abc def ghi";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        SkipPastScrollingAnimation(tester);

        Offset ePos = TextOffsetToPosition(tester, testValue.IndexOf("e", StringComparison.Ordinal));
        Offset gPos = TextOffsetToPosition(tester, testValue.IndexOf("g", StringComparison.Ordinal));

        TestGesture gesture = tester.StartGesture(ePos, kind: PointerDeviceKind.Mouse);
        tester.Pump();
        gesture.MoveTo(gPos);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(testValue.IndexOf("e", StringComparison.Ordinal), controller.Selection.BaseOffset);
        Assert.Equal(testValue.IndexOf("g", StringComparison.Ordinal), controller.Selection.ExtentOffset);
    }

    [Fact(DisplayName = "Can move cursor when dragging, when tap is on collapsed selection (iOS)")]
    public void CanMoveCursorWhenDraggingWhenTapIsOnCollapsedSelectionIOS()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new TextField(dragStartBehavior: DragStartBehavior.Down, controller: controller))));

        const string testValue = "abc def ghi";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        SkipPastScrollingAnimation(tester);

        Offset ePos = TextOffsetToPosition(tester, testValue.IndexOf("e", StringComparison.Ordinal));
        Offset iPos = TextOffsetToPosition(tester, testValue.IndexOf("i", StringComparison.Ordinal));

        // Tap on text field to gain focus, and set selection to '|g'. On iOS
        // the selection is set to the word edge closest to the tap position.
        // We await for kDoubleTapTimeout after the up event, so our next down event
        // does not register as a double tap.
        TestGesture gesture = tester.StartGesture(ePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(7, controller.Selection.BaseOffset);

        // If the position we tap during a drag start is on the collapsed selection, then
        // we can move the cursor with a drag.
        // Here we tap on '|g', where our selection was previously, and move to '|i'.
        gesture.Down(TextOffsetToPosition(tester, 7));
        tester.Pump();
        gesture.MoveTo(iPos);
        tester.PumpAndSettle();

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(testValue.IndexOf("i", StringComparison.Ordinal), controller.Selection.BaseOffset);

        // End gesture and skip the magnifier hide animation, so it can release
        // resources.
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact(
        DisplayName = "Cursor should not move on a quick touch drag when touch does not begin on previous "
            + "selection (iOS)")]
    public void CursorShouldNotMoveOnAQuickTouchDragWhenTouchDoesNotBeginOnPreviousSelectionIOS()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new TextField(dragStartBehavior: DragStartBehavior.Down, controller: controller))));

        const string testValue = "abc def ghi";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        SkipPastScrollingAnimation(tester);

        Offset aPos = TextOffsetToPosition(tester, testValue.IndexOf("a", StringComparison.Ordinal));
        Offset iPos = TextOffsetToPosition(tester, testValue.IndexOf("i", StringComparison.Ordinal));

        // Tap on text field to gain focus, and set selection to '|a'. On iOS
        // the selection is set to the word edge closest to the tap position.
        // We await for kDoubleTapTimeout after the up event, so our next down event
        // does not register as a double tap.
        TestGesture gesture = tester.StartGesture(aPos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(0, controller.Selection.BaseOffset);

        // The position we tap during a drag start is not on the collapsed selection,
        // so the cursor should not move.
        gesture.Down(TextOffsetToPosition(tester, 7));
        gesture.MoveTo(iPos);
        tester.PumpAndSettle();

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(0, controller.Selection.BaseOffset);
    }

    [Fact(DisplayName = "Can move cursor when dragging, when tap is on collapsed selection (iOS) - multiline")]
    public void CanMoveCursorWhenDraggingWhenTapIsOnCollapsedSelectionIOSMultiline()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new TextField(
                        dragStartBehavior: DragStartBehavior.Down,
                        controller: controller,
                        maxLines: null))));

        const string testValue = "abc\ndef\nghi";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        SkipPastScrollingAnimation(tester);

        Offset aPos = TextOffsetToPosition(tester, testValue.IndexOf("a", StringComparison.Ordinal));
        Offset iPos = TextOffsetToPosition(tester, testValue.IndexOf("i", StringComparison.Ordinal));

        // Tap on text field to gain focus, and set selection to '|a'. On iOS
        // the selection is set to the word edge closest to the tap position.
        // We await for kDoubleTapTimeout after the up event, so our next down event
        // does not register as a double tap.
        TestGesture gesture = tester.StartGesture(aPos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(0, controller.Selection.BaseOffset);

        // If the position we tap during a drag start is on the collapsed selection, then
        // we can move the cursor with a drag.
        // Here we tap on '|a', where our selection was previously, and move to '|i'.
        gesture.Down(aPos);
        tester.Pump();
        gesture.MoveTo(iPos);
        tester.PumpAndSettle();

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(testValue.IndexOf("i", StringComparison.Ordinal), controller.Selection.BaseOffset);

        // End gesture and skip the magnifier hide animation, so it can release
        // resources.
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Can move cursor when dragging, when tap is on collapsed selection (iOS) - PageView")]
    public void CanMoveCursorWhenDraggingWhenTapIsOnCollapsedSelectionIOSPageView()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        // This is a regression test for
        // https://github.com/flutter/flutter/issues/142624.
        TextEditingController controller = NewTextEditingController();
        var pageController = new PageController();
        AddTearDown(pageController.Dispose);

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new PageView(
                        controller: pageController,
                        children: [
                            new Center(
                                child: new TextField(
                                    dragStartBehavior: DragStartBehavior.Down,
                                    controller: controller)),
                            new SizedBox(height: 200.0, child: new Center(child: new Text("Page 2")))
                        ]))));

        const string testValue = "abc def ghi jkl mno pqr stu vwx yz";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        SkipPastScrollingAnimation(tester);

        Offset aPos = TextOffsetToPosition(tester, testValue.IndexOf("a", StringComparison.Ordinal));
        Offset gPos = TextOffsetToPosition(tester, testValue.IndexOf("g", StringComparison.Ordinal));
        Offset iPos = TextOffsetToPosition(tester, testValue.IndexOf("i", StringComparison.Ordinal));

        // Tap on text field to gain focus, and set selection to '|a'. On iOS
        // the selection is set to the word edge closest to the tap position.
        // We await for kDoubleTapTimeout after the up event, so our next down event
        // does not register as a double tap.
        TestGesture gesture = tester.StartGesture(aPos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(0, controller.Selection.BaseOffset);

        // If the position we tap during a drag start is on the collapsed selection, then
        // we can move the cursor with a drag.
        // Here we tap on '|a', where our selection was previously, and attempt move
        // to '|g'.
        gesture.Down(aPos);
        tester.Pump();
        gesture.MoveTo(gPos);
        tester.PumpAndSettle();

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(testValue.IndexOf("g", StringComparison.Ordinal), controller.Selection.BaseOffset);

        // Release the pointer.
        gesture.Up();
        tester.PumpAndSettle();

        // If the position we tap during a drag start is on the collapsed selection, then
        // we can move the cursor with a drag.
        // Here we tap on '|g', where our selection was previously, and move to '|i'.
        gesture.Down(gPos);
        tester.Pump();
        gesture.MoveTo(iPos);
        tester.PumpAndSettle();

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(testValue.IndexOf("i", StringComparison.Ordinal), controller.Selection.BaseOffset);

        // End gesture and skip the magnifier hide animation, so it can release
        // resources.
        gesture.Up();
        tester.PumpAndSettle();

        Assert.NotNull(pageController.Page);
        Assert.Equal(0.0, pageController.Page);
        // A horizontal drag directly on the TextField, but not on the current
        // collapsed selection should move the page view to the next page.
        Rect textFieldRect = tester.GetRect(Find.ByType<TextField>());
        tester.DragFrom(textFieldRect.CenterRight - new Offset(0.1, 0.0), new Offset(-500.0, 0.0));
        tester.PumpAndSettle();
        Assert.Equal(testValue.IndexOf("i", StringComparison.Ordinal), controller.Selection.BaseOffset);
        Assert.NotNull(pageController.Page);
        Assert.Equal(1.0, pageController.Page);
    }

    [Fact(
        DisplayName = "Can move cursor when dragging, when tap is on collapsed selection (iOS) - TextField "
            + "in Dismissible")]
    public void CanMoveCursorWhenDraggingWhenTapIsOnCollapsedSelectionIOSTextFieldInDismissible()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        // This is a regression test for
        // https://github.com/flutter/flutter/issues/124421.
        TextEditingController controller = NewTextEditingController();
        bool dismissed = false;

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new ListView(children: [
                        new Dismissible(
                            key: new UniqueKey(),
                            onDismissed: direction =>
                            {
                                dismissed = true;
                            },
                            child: new TextField(
                                dragStartBehavior: DragStartBehavior.Down,
                                controller: controller))]))));

        const string testValue = "abc def ghi jkl mno pqr stu vwx yz";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        SkipPastScrollingAnimation(tester);

        Offset aPos = TextOffsetToPosition(tester, testValue.IndexOf("a", StringComparison.Ordinal));
        Offset gPos = TextOffsetToPosition(tester, testValue.IndexOf("g", StringComparison.Ordinal));
        Offset iPos = TextOffsetToPosition(tester, testValue.IndexOf("i", StringComparison.Ordinal));

        // Tap on text field to gain focus, and set selection to '|a'. On iOS
        // the selection is set to the word edge closest to the tap position.
        // We await for kDoubleTapTimeout after the up event, so our next down event
        // does not register as a double tap.
        TestGesture gesture = tester.StartGesture(aPos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(0, controller.Selection.BaseOffset);

        // If the position we tap during a drag start is on the collapsed selection, then
        // we can move the cursor with a drag.
        // Here we tap on '|a', where our selection was previously, and attempt move
        // to '|g'.
        gesture.Down(aPos);
        tester.Pump();
        gesture.MoveTo(gPos);
        tester.PumpAndSettle();

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(testValue.IndexOf("g", StringComparison.Ordinal), controller.Selection.BaseOffset);

        // Release the pointer.
        gesture.Up();
        tester.PumpAndSettle();

        // If the position we tap during a drag start is on the collapsed selection, then
        // we can move the cursor with a drag.
        // Here we tap on '|g', where our selection was previously, and move to '|i'.
        gesture.Down(gPos);
        tester.Pump();
        gesture.MoveTo(iPos);
        tester.PumpAndSettle();

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(testValue.IndexOf("i", StringComparison.Ordinal), controller.Selection.BaseOffset);

        // End gesture and skip the magnifier hide animation, so it can release
        // resources.
        gesture.Up();
        tester.PumpAndSettle();

        Assert.False(dismissed);
        // A horizontal drag directly on the TextField, but not on the current
        // collapsed selection should allow for the Dismissible to be dismissed.
        tester.DragFrom(
            tester.GetRect(Find.ByType<TextField>()).CenterRight - new Offset(0.1, 0.0),
            new Offset(-400.0, 0.0));
        tester.PumpAndSettle();
        Assert.True(dismissed);
    }

    [Fact(DisplayName = "Can move cursor when dragging, when tap is on collapsed selection (iOS) - ListView")]
    public void CanMoveCursorWhenDraggingWhenTapIsOnCollapsedSelectionIOSListView()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        // This is a regression test for
        // https://github.com/flutter/flutter/issues/122519
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new ListView(children: [
                        new TextField(
                            dragStartBehavior: DragStartBehavior.Down,
                            controller: controller,
                            maxLines: null)]))));

        const string testValue = "abc\ndef\nghi";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        SkipPastScrollingAnimation(tester);

        Offset aPos = TextOffsetToPosition(tester, testValue.IndexOf("a", StringComparison.Ordinal));
        Offset gPos = TextOffsetToPosition(tester, testValue.IndexOf("g", StringComparison.Ordinal));
        Offset iPos = TextOffsetToPosition(tester, testValue.IndexOf("i", StringComparison.Ordinal));

        // Tap on text field to gain focus, and set selection to '|a'. On iOS
        // the selection is set to the word edge closest to the tap position.
        // We await for kDoubleTapTimeout after the up event, so our next down event
        // does not register as a double tap.
        TestGesture gesture = tester.StartGesture(aPos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(0, controller.Selection.BaseOffset);

        // If the position we tap during a drag start is on the collapsed selection, then
        // we can move the cursor with a drag.
        // Here we tap on '|a', where our selection was previously, and attempt move
        // to '|g'.
        gesture.Down(aPos);
        tester.Pump();
        gesture.MoveTo(gPos);
        tester.PumpAndSettle();

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(testValue.IndexOf("g", StringComparison.Ordinal), controller.Selection.BaseOffset);

        // Release the pointer.
        gesture.Up();
        tester.PumpAndSettle();

        // If the position we tap during a drag start is on the collapsed selection, then
        // we can move the cursor with a drag.
        // Here we tap on '|g', where our selection was previously, and move to '|i'.
        gesture.Down(gPos);
        tester.Pump();
        gesture.MoveTo(iPos);
        tester.PumpAndSettle();

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(testValue.IndexOf("i", StringComparison.Ordinal), controller.Selection.BaseOffset);

        // End gesture and skip the magnifier hide animation, so it can release
        // resources.
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Theory(DisplayName = "Can move cursor when dragging (Android)")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    public void CanMoveCursorWhenDraggingAndroid(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new TextField(dragStartBehavior: DragStartBehavior.Down, controller: controller))));

        const string testValue = "abc def ghi";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        SkipPastScrollingAnimation(tester);

        Offset ePos = TextOffsetToPosition(tester, testValue.IndexOf("e", StringComparison.Ordinal));
        Offset gPos = TextOffsetToPosition(tester, testValue.IndexOf("g", StringComparison.Ordinal));

        // Tap on text field to gain focus, and set selection to '|e'.
        // We await for kDoubleTapTimeout after the up event, so our next down event
        // does not register as a double tap.
        TestGesture gesture = tester.StartGesture(ePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(testValue.IndexOf("e", StringComparison.Ordinal), controller.Selection.BaseOffset);

        // Here we tap on '|d', and move to '|g'.
        gesture.Down(TextOffsetToPosition(tester, testValue.IndexOf("d", StringComparison.Ordinal)));
        tester.Pump();
        gesture.MoveTo(gPos);
        tester.PumpAndSettle();

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(testValue.IndexOf("g", StringComparison.Ordinal), controller.Selection.BaseOffset);
    }

    [Theory(DisplayName = "Can move cursor when dragging (Android) - multiline")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    public void CanMoveCursorWhenDraggingAndroidMultiline(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new TextField(
                        dragStartBehavior: DragStartBehavior.Down,
                        controller: controller,
                        maxLines: null))));

        const string testValue = "abc\ndef\nghi";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        SkipPastScrollingAnimation(tester);

        Offset aPos = TextOffsetToPosition(tester, testValue.IndexOf("a", StringComparison.Ordinal));
        Offset gPos = TextOffsetToPosition(tester, testValue.IndexOf("g", StringComparison.Ordinal));

        // Tap on text field to gain focus, and set selection to '|a'.
        // We await for kDoubleTapTimeout after the up event, so our next down event
        // does not register as a double tap.
        TestGesture gesture = tester.StartGesture(aPos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(testValue.IndexOf("a", StringComparison.Ordinal), controller.Selection.BaseOffset);

        // Here we tap on '|c', and move down to '|g'.
        gesture.Down(TextOffsetToPosition(tester, testValue.IndexOf("c", StringComparison.Ordinal)));
        tester.Pump();
        gesture.MoveTo(gPos);
        tester.PumpAndSettle();

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(testValue.IndexOf("g", StringComparison.Ordinal), controller.Selection.BaseOffset);
    }

    [Theory(DisplayName = "Can move cursor when dragging (Android) - ListView")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    public void CanMoveCursorWhenDraggingAndroidListView(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        // This is a regression test for
        // https://github.com/flutter/flutter/issues/122519
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new ListView(children: [
                        new TextField(
                            dragStartBehavior: DragStartBehavior.Down,
                            controller: controller,
                            maxLines: null)]))));

        const string testValue = "abc\ndef\nghi";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        SkipPastScrollingAnimation(tester);

        Offset aPos = TextOffsetToPosition(tester, testValue.IndexOf("a", StringComparison.Ordinal));
        Offset cPos = TextOffsetToPosition(tester, testValue.IndexOf("c", StringComparison.Ordinal));
        Offset gPos = TextOffsetToPosition(tester, testValue.IndexOf("g", StringComparison.Ordinal));

        // Tap on text field to gain focus, and set selection to '|c'.
        // We await for kDoubleTapTimeout after the up event, so our next down event
        // does not register as a double tap.
        TestGesture gesture = tester.StartGesture(cPos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(testValue.IndexOf("c", StringComparison.Ordinal), controller.Selection.BaseOffset);

        // Here we tap on '|a', and attempt move to '|g'. The cursor will not move
        // because the `VerticalDragGestureRecognizer` in the scrollable will beat
        // the `TapAndHorizontalDragGestureRecognizer` in the TextField. This is
        // because moving from `|a` to `|g` is a completely vertical movement.
        gesture.Down(aPos);
        tester.Pump();
        gesture.MoveTo(gPos);
        tester.PumpAndSettle();

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(testValue.IndexOf("c", StringComparison.Ordinal), controller.Selection.BaseOffset);

        // Release the pointer.
        gesture.Up();
        tester.PumpAndSettle();

        // Here we tap on '|c', and move to '|g'. Unlike our previous attempt to
        // drag to `|g`, this works because moving from `|c` to `|g` includes a
        // horizontal movement so the `TapAndHorizontalDragGestureRecognizer`
        // in TextField can beat the `VerticalDragGestureRecognizer` in the scrollable.
        gesture.Down(cPos);
        tester.Pump();
        gesture.MoveTo(gPos);
        tester.PumpAndSettle();

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(testValue.IndexOf("g", StringComparison.Ordinal), controller.Selection.BaseOffset);
    }

    [Fact(DisplayName = "Continuous dragging does not cause flickering")]
    public void ContinuousDraggingDoesNotCauseFlickering()
    {
        FrameworkDartTester tester = Tester;
        int selectionChangedCount = 0;
        const string testValue = "abc def ghi";
        TextEditingController controller = NewTextEditingController(text: testValue);

        controller.AddListener(() =>
        {
            selectionChangedCount++;
        });

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new TextField(
                        dragStartBehavior: DragStartBehavior.Down,
                        controller: controller,
                        style: new TextStyle(FontSize: 10.0)))));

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
        gesture.MoveTo(gPos + new Offset(2.0, 0.0));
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
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new TextField(dragStartBehavior: DragStartBehavior.Down, controller: controller))));

        const string testValue = "abc def ghi";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        SkipPastScrollingAnimation(tester);

        Offset ePos = TextOffsetToPosition(tester, testValue.IndexOf("e", StringComparison.Ordinal));
        Offset gPos = TextOffsetToPosition(tester, testValue.IndexOf("g", StringComparison.Ordinal));

        TestGesture gesture = tester.StartGesture(gPos, kind: PointerDeviceKind.Mouse);
        tester.Pump();
        gesture.MoveTo(ePos);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(testValue.IndexOf("g", StringComparison.Ordinal), controller.Selection.BaseOffset);
        Assert.Equal(testValue.IndexOf("e", StringComparison.Ordinal), controller.Selection.ExtentOffset);
    }

    [Fact(DisplayName = "Slow mouse dragging also selects text")]
    public void SlowMouseDraggingAlsoSelectsText()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new TextField(dragStartBehavior: DragStartBehavior.Down, controller: controller))));

        const string testValue = "abc def ghi";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        SkipPastScrollingAnimation(tester);

        Offset ePos = TextOffsetToPosition(tester, testValue.IndexOf("e", StringComparison.Ordinal));
        Offset gPos = TextOffsetToPosition(tester, testValue.IndexOf("g", StringComparison.Ordinal));

        TestGesture gesture = tester.StartGesture(ePos, kind: PointerDeviceKind.Mouse);
        tester.Pump(TimeSpan.FromSeconds(2));
        gesture.MoveTo(gPos);
        tester.Pump();
        gesture.Up();

        Assert.Equal(testValue.IndexOf("e", StringComparison.Ordinal), controller.Selection.BaseOffset);
        Assert.Equal(testValue.IndexOf("g", StringComparison.Ordinal), controller.Selection.ExtentOffset);
    }

    [Theory(
        DisplayName = "long press drag extends the selection to the word under the drag and shows toolbar "
            + "on lift on non-Apple platforms")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    public void LongPressDragExtendsTheSelectionToTheWordUnderTheDragAndShowsToolbarOnLiftOnNonApplePlatforms(
        TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextField(controller: controller)))));

        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(tester, 18), kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromMilliseconds(500));

        // Long press selects the word at the long presses position.
        Assert.Equal(new TextSelection(BaseOffset: 13, ExtentOffset: 23), controller.Selection);
        // Cursor move doesn't trigger a toolbar initially.
        ExpectNoMaterialToolbar();

        // Drag into the middle of 'Bonaventure'.
        gesture.MoveTo(TextOffsetToPosition(tester, 30));
        tester.Pump();

        // The selection is now moved with the drag.
        Assert.Equal(new TextSelection(BaseOffset: 13, ExtentOffset: 35), controller.Selection);
        // Still no toolbar.
        ExpectNoMaterialToolbar();

        // The selection is moved on a backwards drag into the middle of 'Peel'.
        gesture.MoveTo(TextOffsetToPosition(tester, 10));
        tester.Pump();

        // The selection is now moved with the drag.
        Assert.Equal(new TextSelection(BaseOffset: 23, ExtentOffset: 8), controller.Selection);
        // Still no toolbar.
        ExpectNoMaterialToolbar();

        // Drag into the middle of 'Atwater'.
        gesture.MoveTo(TextOffsetToPosition(tester, 3));
        tester.Pump();

        // The selection is now moved with the drag.
        Assert.Equal(new TextSelection(BaseOffset: 23, ExtentOffset: 0), controller.Selection);
        // Still no toolbar.
        ExpectNoMaterialToolbar();

        gesture.Up();
        tester.PumpAndSettle();

        // The selection isn't affected by the gesture lift.
        Assert.Equal(new TextSelection(BaseOffset: 23, ExtentOffset: 0), controller.Selection);
        // The toolbar now shows up.
        ExpectMaterialToolbarForPartialSelection();
    }

    [Theory(
        DisplayName = "long press drag on a focused TextField moves the cursor under the drag and shows "
            + "toolbar on lift")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void LongPressDragOnAFocusedTextFieldMovesTheCursorUnderTheDragAndShowsToolbarOnLift(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new TextField(autofocus: true, controller: controller)))));

        // This extra pump is so autofocus can propagate to renderEditable.
        tester.Pump();

        Offset textfieldStart = tester.GetTopLeft(Find.ByType<TextField>());

        TestGesture gesture = tester.StartGesture(
            textfieldStart + new Offset(50.0, 9.0),
            kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromMilliseconds(500));

        // Long press on iOS shows collapsed selection cursor.
        Assert.Equal(TextSelection.Collapsed(offset: 3), controller.Selection);
        // Cursor move doesn't trigger a toolbar initially.
        ExpectNoCupertinoToolbar();

        gesture.MoveBy(new Offset(50, 0));
        tester.Pump();

        // The selection position is now moved with the drag.
        Assert.Equal(TextSelection.Collapsed(offset: 6), controller.Selection);
        // Still no toolbar.
        ExpectNoCupertinoToolbar();

        gesture.MoveBy(new Offset(50, 0));
        tester.Pump();

        // The selection position is now moved with the drag.
        Assert.Equal(TextSelection.Collapsed(offset: 9), controller.Selection);
        // Still no toolbar.
        ExpectNoCupertinoToolbar();

        gesture.Up();
        tester.PumpAndSettle();

        // The selection isn't affected by the gesture lift.
        Assert.Equal(TextSelection.Collapsed(offset: 9), controller.Selection);
        // The toolbar now shows up.
        ExpectCupertinoToolbarForCollapsedSelection();
    }

    [Theory(DisplayName = "long press drag on an unfocused TextField selects word-by-word and shows toolbar on lift")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void LongPressDragOnAnUnfocusedTextFieldSelectsWordByWordAndShowsToolbarOnLift(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextField(controller: controller)))));

        Offset textfieldStart = tester.GetTopLeft(Find.ByType<TextField>());

        TestGesture gesture = tester.StartGesture(
            textfieldStart + new Offset(50.0, 9.0),
            kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromMilliseconds(500));

        // Long press on iOS shows collapsed selection cursor.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), controller.Selection);
        // Cursor move doesn't trigger a toolbar initially.
        ExpectNoCupertinoToolbar();

        gesture.MoveBy(new Offset(100, 0));
        tester.Pump();

        // The selection position is now moved with the drag.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 12), controller.Selection);
        // Still no toolbar.
        ExpectNoCupertinoToolbar();

        gesture.MoveBy(new Offset(100, 0));
        tester.Pump();

        // The selection position is now moved with the drag.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 23), controller.Selection);
        // Still no toolbar.
        ExpectNoCupertinoToolbar();

        gesture.Up();
        tester.PumpAndSettle();

        // The selection isn't affected by the gesture lift.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 23), controller.Selection);
        // The toolbar now shows up.
        ExpectCupertinoToolbarForPartialSelection();
    }

    [Theory(DisplayName = "long press drag can edge scroll on non-Apple platforms")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    public void LongPressDragCanEdgeScrollOnNonApplePlatforms(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(
            text: "Atwater Peel Sherbrooke Bonaventure Angrignon Peel Côte-des-Neiges");
        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new MaterialWidget(child: new Center(child: new TextField(controller: controller)))));

        RenderEditable renderEditable = FindRenderEditable(tester);

        IReadOnlyList<TextSelectionPoint> lastCharEndpoint = renderEditable.GetEndpointsForSelection(
            TextSelection.Collapsed(offset: 66) // Last character's position.
            );

        Assert.Equal(1, lastCharEndpoint.Count);
        // Just testing the text and making sure that the last character is off
        // the right side of the screen.
        Assert.Equal(1056, lastCharEndpoint[0].Point.Dx);

        Offset textfieldStart = tester.GetTopLeft(Find.ByType<TextField>());

        TestGesture gesture = tester.StartGesture(textfieldStart, kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromMilliseconds(500));

        Assert.Equal(
            new TextSelection(BaseOffset: 0, ExtentOffset: 7, Affinity: TextAffinity.Upstream),
            controller.Selection);
        ExpectNoMaterialToolbar();

        gesture.MoveBy(new Offset(900, 5));
        // To the edge of the screen basically.
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 59), controller.Selection);
        // Keep moving out.
        gesture.MoveBy(new Offset(1, 0));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 66), controller.Selection);
        gesture.MoveBy(new Offset(1, 0));
        tester.Pump();
        Assert.Equal(
            new TextSelection(BaseOffset: 0, ExtentOffset: 66, Affinity: TextAffinity.Upstream),
            controller.Selection); // We're at the edge now.
        ExpectNoMaterialToolbar();

        gesture.Up();
        tester.PumpAndSettle();

        // The selection isn't affected by the gesture lift.
        Assert.Equal(
            new TextSelection(BaseOffset: 0, ExtentOffset: 66, Affinity: TextAffinity.Upstream),
            controller.Selection);
        // The toolbar now shows up.
        ExpectMaterialToolbarForFullSelection();

        lastCharEndpoint = renderEditable.GetEndpointsForSelection(
                TextSelection.Collapsed(offset: 66) // Last character's position.
                );

        Assert.Equal(1, lastCharEndpoint.Count);
        // The last character is now on screen near the right edge.
        MoreOrLessEquals(798, lastCharEndpoint[0].Point.Dx, epsilon: 1);

        IReadOnlyList<TextSelectionPoint> firstCharEndpoint = renderEditable.GetEndpointsForSelection(
            TextSelection.Collapsed(offset: 0) // First character's position.
            );
        Assert.Equal(1, firstCharEndpoint.Count);
        // The first character is now offscreen to the left.
        MoreOrLessEquals(-257.0, firstCharEndpoint[0].Point.Dx, epsilon: 1);
    }

    [Theory(DisplayName = "long press drag can edge scroll on Apple platforms - unfocused TextField")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void LongPressDragCanEdgeScrollOnApplePlatformsUnfocusedTextField(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(
            text: "Atwater Peel Sherbrooke Bonaventure Angrignon Peel Côte-des-Neiges");
        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new MaterialWidget(child: new Center(child: new TextField(controller: controller)))));

        RenderEditable renderEditable = FindRenderEditable(tester);

        IReadOnlyList<TextSelectionPoint> lastCharEndpoint = renderEditable.GetEndpointsForSelection(
            TextSelection.Collapsed(offset: 66) // Last character's position.
            );

        Assert.Equal(1, lastCharEndpoint.Count);
        // Just testing the test and making sure that the last character is off
        // the right side of the screen.
        Assert.Equal(1056, lastCharEndpoint[0].Point.Dx);

        Offset textfieldStart = tester.GetTopLeft(Find.ByType<TextField>());

        TestGesture gesture = tester.StartGesture(textfieldStart, kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromMilliseconds(500));

        Assert.Equal(
            new TextSelection(BaseOffset: 0, ExtentOffset: 7, Affinity: TextAffinity.Upstream),
            controller.Selection);
        ExpectNoCupertinoToolbar();

        gesture.MoveBy(new Offset(900, 5));
        // To the edge of the screen basically.
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 59), controller.Selection);
        // Keep moving out.
        gesture.MoveBy(new Offset(1, 0));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 66), controller.Selection);
        gesture.MoveBy(new Offset(1, 0));
        tester.Pump();
        Assert.Equal(
            new TextSelection(BaseOffset: 0, ExtentOffset: 66, Affinity: TextAffinity.Upstream),
            controller.Selection); // We're at the edge now.
        ExpectNoCupertinoToolbar();

        gesture.Up();
        tester.PumpAndSettle();

        // The selection isn't affected by the gesture lift.
        Assert.Equal(
            new TextSelection(BaseOffset: 0, ExtentOffset: 66, Affinity: TextAffinity.Upstream),
            controller.Selection);
        // The toolbar now shows up.
        ExpectCupertinoToolbarForFullSelection();

        lastCharEndpoint = renderEditable.GetEndpointsForSelection(
                TextSelection.Collapsed(offset: 66) // Last character's position.
                );

        Assert.Equal(1, lastCharEndpoint.Count);
        // The last character is now on screen near the right edge.
        MoreOrLessEquals(798, lastCharEndpoint[0].Point.Dx, epsilon: 1);

        IReadOnlyList<TextSelectionPoint> firstCharEndpoint = renderEditable.GetEndpointsForSelection(
            TextSelection.Collapsed(offset: 0) // First character's position.
            );
        Assert.Equal(1, firstCharEndpoint.Count);
        // The first character is now offscreen to the left.
        MoreOrLessEquals(-257.0, firstCharEndpoint[0].Point.Dx, epsilon: 1);
    }

    [Theory(DisplayName = "long press drag can edge scroll on Apple platforms - focused TextField")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void LongPressDragCanEdgeScrollOnApplePlatformsFocusedTextField(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(
            text: "Atwater Peel Sherbrooke Bonaventure Angrignon Peel Côte-des-Neiges");
        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new MaterialWidget(
                    child: new Center(child: new TextField(autofocus: true, controller: controller)))));

        // This extra pump is so autofocus can propagate to renderEditable.
        tester.Pump();

        RenderEditable renderEditable = FindRenderEditable(tester);

        IReadOnlyList<TextSelectionPoint> lastCharEndpoint = renderEditable.GetEndpointsForSelection(
            TextSelection.Collapsed(offset: 66) // Last character's position.
            );

        Assert.Equal(1, lastCharEndpoint.Count);
        // Just testing the test and making sure that the last character is off
        // the right side of the screen.
        Assert.Equal(1056, lastCharEndpoint[0].Point.Dx);

        Offset textfieldStart = tester.GetTopLeft(Find.ByType<TextField>());

        TestGesture gesture = tester.StartGesture(textfieldStart + new Offset(300, 5), kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromMilliseconds(500));

        Assert.Equal(TextSelection.Collapsed(offset: 19, affinity: TextAffinity.Upstream), controller.Selection);
        ExpectNoCupertinoToolbar();

        gesture.MoveBy(new Offset(600, 0));
        // To the edge of the screen basically.
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 56), controller.Selection);
        // Keep moving out.
        gesture.MoveBy(new Offset(1, 0));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 62), controller.Selection);
        gesture.MoveBy(new Offset(1, 0));
        tester.Pump();
        Assert.Equal(
            TextSelection.Collapsed(offset: 66, affinity: TextAffinity.Upstream),
            controller.Selection); // We're at the edge now.
        ExpectNoCupertinoToolbar();

        gesture.Up();
        tester.PumpAndSettle();

        // The selection isn't affected by the gesture lift.
        Assert.Equal(TextSelection.Collapsed(offset: 66, affinity: TextAffinity.Upstream), controller.Selection);
        // The toolbar now shows up.
        ExpectCupertinoToolbarForCollapsedSelection();

        lastCharEndpoint = renderEditable.GetEndpointsForSelection(
                TextSelection.Collapsed(offset: 66) // Last character's position.
                );

        Assert.Equal(1, lastCharEndpoint.Count);
        // The last character is now on screen near the right edge.
        MoreOrLessEquals(798, lastCharEndpoint[0].Point.Dx, epsilon: 1);

        IReadOnlyList<TextSelectionPoint> firstCharEndpoint = renderEditable.GetEndpointsForSelection(
            TextSelection.Collapsed(offset: 0) // First character's position.
            );
        Assert.Equal(1, firstCharEndpoint.Count);
        // The first character is now offscreen to the left.
        MoreOrLessEquals(-257.0, firstCharEndpoint[0].Point.Dx, epsilon: 1);
    }

    [Theory(DisplayName = "mouse click and drag can edge scroll")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void MouseClickAndDragCanEdgeScroll(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(
            text: "Atwater Peel Sherbrooke Bonaventure Angrignon Peel Côte-des-Neiges");
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextField(controller: controller)))));
        Size screenSize = MediaQuery.Of(tester.Element(Find.ByType<TextField>())).Size;
        // Just testing the test and making sure that the last character is off
        // the right side of the screen.
        Assert.True(TextOffsetToPosition(tester, 66).Dx > screenSize.Width);

        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(tester, 19), kind: PointerDeviceKind.Mouse);

        gesture.MoveTo(TextOffsetToPosition(tester, 56));
        // To the edge of the screen basically.
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 19, ExtentOffset: 56), controller.Selection);

        // Keep moving out.
        gesture.MoveTo(TextOffsetToPosition(tester, 62));
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 19, ExtentOffset: 62), controller.Selection);
        gesture.MoveTo(TextOffsetToPosition(tester, 66));
        tester.PumpAndSettle();
        Assert.Equal(
            new TextSelection(BaseOffset: 19, ExtentOffset: 66),
            controller.Selection); // We're at the edge now.
        ExpectNoCupertinoToolbar();

        gesture.Up();
        tester.PumpAndSettle();

        // The selection isn't affected by the gesture lift.
        Assert.Equal(new TextSelection(BaseOffset: 19, ExtentOffset: 66), controller.Selection);

        // The last character is now on screen near the right edge.
        MoreOrLessEquals(TestSemantics.FullScreen.Width, TextOffsetToPosition(tester, 66).Dx, epsilon: 2.0);

        // The first character is now offscreen to the left.
        Assert.True(TextOffsetToPosition(tester, 0).Dx < -100.0);
    }

    [Theory(DisplayName = "keyboard selection change scrolls the field")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void KeyboardSelectionChangeScrollsTheField(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(
            text: "Atwater Peel Sherbrooke Bonaventure Angrignon Peel Côte-des-Neiges");
        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new MaterialWidget(child: new Center(child: new TextField(controller: controller)))));

        // Just testing the test and making sure that the last character is off
        // the right side of the screen.
        Assert.Equal(1056, TextOffsetToPosition(tester, 66).Dx);

        tester.TapAt(TextOffsetToPosition(tester, 13));
        tester.PumpAndSettle();
        Assert.Equal(TextSelection.Collapsed(offset: 13), controller.Selection);

        // Move to position 56 with the right arrow (near the edge of the screen).
        for (int i = 0; i < (56 - 13); i += 1)
        {
            tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        }

        tester.PumpAndSettle();
        Assert.Equal(TextSelection.Collapsed(offset: 56), controller.Selection);

        // Keep moving out.
        for (int i = 0; i < (62 - 56); i += 1)
        {
            tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        }

        tester.PumpAndSettle();
        Assert.Equal(TextSelection.Collapsed(offset: 62), controller.Selection);
        for (int i = 0; i < (66 - 62); i += 1)
        {
            tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        }

        tester.PumpAndSettle();
        Assert.Equal(TextSelection.Collapsed(offset: 66), controller.Selection); // We're at the edge now.

        tester.PumpAndSettle();

        // The last character is now on screen near the right edge.
        MoreOrLessEquals(TestSemantics.FullScreen.Width, TextOffsetToPosition(tester, 66).Dx, epsilon: 2.0);

        // The first character is now offscreen to the left.
        MoreOrLessEquals(-257.0, TextOffsetToPosition(tester, 0).Dx, epsilon: 1);
    }

    [Theory(DisplayName = "long press drag can edge scroll vertically")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void LongPressDragCanEdgeScrollVertically(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(
            text: "Atwater Peel Sherbrooke Bonaventure Angrignon Peel Côte-des-Neigse Atwater Peel "
                + "Sherbrooke Bonaventure Angrignon Peel Côte-des-Neiges");
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new TextField(autofocus: true, maxLines: 2, controller: controller)))));

        // This extra pump is so autofocus can propagate to renderEditable.
        tester.Pump();

        // Just testing the test and making sure that the last character is outside
        // the bottom of the field.
        int textLength = controller.Text.Length;
        double lineHeight = FindRenderEditable(tester).PreferredLineHeight;
        double firstCharY = TextOffsetToPosition(tester, 0).Dy;
        MoreOrLessEquals(firstCharY + lineHeight * 2, TextOffsetToPosition(tester, textLength).Dy, epsilon: 1);

        // Start long pressing on the first line.
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(tester, 19), kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromMilliseconds(500));
        Assert.Equal(TextSelection.Collapsed(offset: 19), controller.Selection);
        tester.PumpAndSettle();

        // Move down to the second line.
        gesture.MoveBy(new Offset(0.0, lineHeight));
        tester.PumpAndSettle();
        Assert.Equal(TextSelection.Collapsed(offset: 65), controller.Selection);

        // Still hasn't scrolled.
        MoreOrLessEquals(firstCharY + lineHeight, TextOffsetToPosition(tester, 65).Dy, epsilon: 1);

        // Keep selecting down to the third and final line.
        gesture.MoveBy(new Offset(0.0, lineHeight));
        tester.PumpAndSettle();
        Assert.Equal(TextSelection.Collapsed(offset: 110), controller.Selection);

        // The last character is no longer three line heights down from the top of
        // the field, it's now only two line heights down, because it has scrolled
        // down by one line.
        MoreOrLessEquals(firstCharY + lineHeight, TextOffsetToPosition(tester, 110).Dy, epsilon: 1);

        // Likewise, the first character is now scrolled out of the top of the field
        // by one line.
        MoreOrLessEquals(firstCharY - lineHeight, TextOffsetToPosition(tester, 0).Dy, epsilon: 1);

        // End gesture and skip the magnifier hide animation, so it can release
        // resources.
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Theory(DisplayName = "keyboard selection change scrolls the field vertically")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void KeyboardSelectionChangeScrollsTheFieldVertically(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(
            text: "Atwater Peel Sherbrooke Bonaventure Angrignon Peel Côte-des-Neiges Atwater Peel "
                + "Sherbrooke Bonaventure Angrignon Peel Côte-des-Neiges");
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new TextField(maxLines: 2, controller: controller)))));

        // Just testing the test and making sure that the last character is outside
        // the bottom of the field.
        int textLength = controller.Text.Length;
        double lineHeight = FindRenderEditable(tester).PreferredLineHeight;
        double firstCharY = TextOffsetToPosition(tester, 0).Dy;
        MoreOrLessEquals(firstCharY + lineHeight * 2, TextOffsetToPosition(tester, textLength).Dy, epsilon: 1);

        tester.TapAt(TextOffsetToPosition(tester, 13));
        tester.PumpAndSettle();
        Assert.Equal(TextSelection.Collapsed(offset: 13), controller.Selection);

        // Move down to the second line.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.PumpAndSettle();
        Assert.Equal(TextSelection.Collapsed(offset: 59), controller.Selection);

        // Still hasn't scrolled.
        MoreOrLessEquals(firstCharY + lineHeight, TextOffsetToPosition(tester, 66).Dy, epsilon: 1);

        // Move down to the third and final line.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.PumpAndSettle();
        Assert.Equal(TextSelection.Collapsed(offset: 104), controller.Selection);

        // The last character is no longer three line heights down from the top of
        // the field, it's now only two line heights down, because it has scrolled
        // down by one line.
        MoreOrLessEquals(firstCharY + lineHeight, TextOffsetToPosition(tester, textLength).Dy, epsilon: 1);

        // Likewise, the first character is now scrolled out of the top of the field
        // by one line.
        MoreOrLessEquals(firstCharY - lineHeight, TextOffsetToPosition(tester, 0).Dy, epsilon: 1);
    }

    [Theory(DisplayName = "mouse click and drag can edge scroll vertically")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void MouseClickAndDragCanEdgeScrollVertically(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(
            text: "Atwater Peel Sherbrooke Bonaventure Angrignon Peel Côte-des-Neiges Atwater Peel "
                + "Sherbrooke Bonaventure Angrignon Peel Côte-des-Neiges");
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new TextField(maxLines: 2, controller: controller)))));

        // Just testing the test and making sure that the last character is outside
        // the bottom of the field.
        int textLength = controller.Text.Length;
        double lineHeight = FindRenderEditable(tester).PreferredLineHeight;
        double firstCharY = TextOffsetToPosition(tester, 0).Dy;
        MoreOrLessEquals(firstCharY + lineHeight * 2, TextOffsetToPosition(tester, textLength).Dy, epsilon: 1);

        // Start selecting on the first line.
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(tester, 19), kind: PointerDeviceKind.Mouse);

        // Still hasn't scrolled.
        MoreOrLessEquals(firstCharY + lineHeight, TextOffsetToPosition(tester, 60).Dy, epsilon: 1);

        // Select down to the second line.
        gesture.MoveBy(new Offset(0.0, lineHeight));
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 19, ExtentOffset: 65), controller.Selection);

        // Still hasn't scrolled.
        MoreOrLessEquals(firstCharY + lineHeight, TextOffsetToPosition(tester, 60).Dy, epsilon: 1);

        // Keep selecting down to the third and final line.
        gesture.MoveBy(new Offset(0.0, lineHeight));
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 19, ExtentOffset: 110), controller.Selection);

        // The last character is no longer three line heights down from the top of
        // the field, it's now only two line heights down, because it has scrolled
        // down by one line.
        MoreOrLessEquals(firstCharY + lineHeight, TextOffsetToPosition(tester, textLength).Dy, epsilon: 1);

        // Likewise, the first character is now scrolled out of the top of the field
        // by one line.
        MoreOrLessEquals(firstCharY - lineHeight, TextOffsetToPosition(tester, 0).Dy, epsilon: 1);
    }
}
