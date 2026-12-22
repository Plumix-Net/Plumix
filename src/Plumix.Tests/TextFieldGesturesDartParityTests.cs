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
public sealed class TextFieldGesturesDartParityTests : TextFieldDartTestBase
{
    [Fact(DisplayName = "Caret position is updated on tap")]
    public void CaretPositionIsUpdatedOnTap()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(OverlayWith(child: new TextField(controller: controller)));
        Assert.Equal(-1, controller.Selection.BaseOffset);
        Assert.Equal(-1, controller.Selection.ExtentOffset);

        const string testValue = "abc def ghi";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        SkipPastScrollingAnimation(tester);

        // Tap to reposition the caret.
        int tapIndex = testValue.IndexOf("e", StringComparison.Ordinal);
        Offset ePos = TextOffsetToPosition(tester, tapIndex);
        tester.TapAt(ePos);
        tester.Pump();

        Assert.Equal(tapIndex, controller.Selection.BaseOffset);
        Assert.Equal(tapIndex, controller.Selection.ExtentOffset);
    }

    [Fact(DisplayName = "enableInteractiveSelection = false, tap")]
    public void EnableInteractiveSelectionFalseTap()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(
            OverlayWith(child: new TextField(controller: controller, enableInteractiveSelection: false)));
        Assert.Equal(-1, controller.Selection.BaseOffset);
        Assert.Equal(-1, controller.Selection.ExtentOffset);

        const string testValue = "abc def ghi";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        SkipPastScrollingAnimation(tester);

        // Tap would ordinarily reposition the caret.
        int tapIndex = testValue.IndexOf("e", StringComparison.Ordinal);
        Offset ePos = TextOffsetToPosition(tester, tapIndex);
        tester.TapAt(ePos);
        tester.Pump();

        Assert.Equal(testValue.Length, controller.Selection.BaseOffset);
        Assert.True(controller.Selection.IsCollapsed);
    }

    [Fact(DisplayName = "Can long press to select")]
    public void CanLongPressToSelect()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(OverlayWith(child: new TextField(controller: controller)));

        const string testValue = "abc def ghi";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        Assert.Equal(testValue, controller.Value.Text);
        SkipPastScrollingAnimation(tester);

        Assert.True(controller.Selection.IsCollapsed);

        // Long press the 'e' to select 'def'.
        Offset ePos = TextOffsetToPosition(tester, testValue.IndexOf("e", StringComparison.Ordinal));
        tester.LongPressAt(ePos);
        tester.PumpAndSettle();

        // 'def' is selected.
        Assert.Equal(testValue.IndexOf("d", StringComparison.Ordinal), controller.Selection.BaseOffset);
        Assert.Equal(testValue.IndexOf("f", StringComparison.Ordinal) + 1, controller.Selection.ExtentOffset);

        // Tapping elsewhere immediately collapses and moves the cursor.
        tester.TapAt(TextOffsetToPosition(tester, testValue.IndexOf("h", StringComparison.Ordinal)));
        tester.Pump();

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(testValue.IndexOf("h", StringComparison.Ordinal), controller.Selection.BaseOffset);
    }

    [Fact(DisplayName = "Slight movements in longpress don't hide/show handles")]
    public void SlightMovementsInLongpressDontHideShowHandles()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(OverlayWith(child: new TextField(controller: controller)));

        const string testValue = "abc def ghi";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        Assert.Equal(testValue, controller.Value.Text);
        SkipPastScrollingAnimation(tester);

        Assert.True(controller.Selection.IsCollapsed);

        // Long press the 'e' to select 'def', but don't release the gesture.
        Offset ePos = TextOffsetToPosition(tester, testValue.IndexOf("e", StringComparison.Ordinal));
        TestGesture gesture = tester.StartGesture(ePos, kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromSeconds(2));
        tester.PumpAndSettle();

        // Handles are shown
        Finder fadeFinder = Find.ByType<FadeTransition>();
        Finds.NWidgets(fadeFinder, 2); // 2 handles, 1 toolbar
        FadeTransition handle = tester.Widget<FadeTransition>(fadeFinder.At(0));
        Assert.Equal(1.0, handle.Opacity.Value);

        // Move the gesture very slightly
        gesture.MoveBy(new Offset(1.0, 1.0));
        tester.Pump(SelectionOverlay.FadeDuration * 0.5);
        handle = tester.Widget<FadeTransition>(fadeFinder.At(0));

        // The handle should still be fully opaque.
        Assert.Equal(1.0, handle.Opacity.Value);
    }

    [Fact(DisplayName = "Long pressing a field with selection 0,0 shows the selection menu")]
    public void LongPressingAFieldWithSelection00ShowsTheSelectionMenu()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = null!;
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(
            OverlayWith(
                child: new TextField(
                    controller: controller = TextEditingController.FromValue(
                            new TextEditingValue(selection: new TextSelection(BaseOffset: 0, ExtentOffset: 0))))));

        Finds.Nothing(Find.Text("Paste"));
        Offset emptyPos = TextOffsetToPosition(tester, 0);
        tester.LongPressAt(emptyPos);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Paste"));
    }

    [Fact(DisplayName = "Mouse long press is just like a tap")]
    public void MouseLongPressIsJustLikeATap()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(OverlayWith(child: new TextField(controller: controller)));

        const string testValue = "abc def ghi";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        Assert.Equal(testValue, controller.Value.Text);
        SkipPastScrollingAnimation(tester);

        Assert.True(controller.Selection.IsCollapsed);

        // Long press the 'e' using a mouse device.
        int eIndex = testValue.IndexOf("e", StringComparison.Ordinal);
        Offset ePos = TextOffsetToPosition(tester, eIndex);
        TestGesture gesture = tester.StartGesture(ePos, kind: PointerDeviceKind.Mouse);
        tester.Pump(TimeSpan.FromSeconds(2));
        gesture.Up();
        tester.Pump();

        // The cursor is placed just like a regular tap.
        Assert.Equal(eIndex, controller.Selection.BaseOffset);
        Assert.Equal(eIndex, controller.Selection.ExtentOffset);
    }

    [Fact(DisplayName = "enableInteractiveSelection = false, long-press")]
    public void EnableInteractiveSelectionFalseLongPress()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(
            OverlayWith(child: new TextField(controller: controller, enableInteractiveSelection: false)));

        const string testValue = "abc def ghi";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        Assert.Equal(testValue, controller.Value.Text);
        SkipPastScrollingAnimation(tester);

        Assert.True(controller.Selection.IsCollapsed);

        // Long press the 'e' to select 'def'.
        Offset ePos = TextOffsetToPosition(tester, testValue.IndexOf("e", StringComparison.Ordinal));
        tester.LongPressAt(ePos);
        tester.PumpAndSettle();

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(testValue.Length, controller.Selection.BaseOffset);
    }

    [Theory(DisplayName = "Selection updates on tap down (Desktop platforms)")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void SelectionUpdatesOnTapDownDesktopPlatforms(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField(controller: controller))));

        const string testValue = "abc def ghi";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        SkipPastScrollingAnimation(tester);

        Offset ePos = TextOffsetToPosition(tester, 5);
        Offset gPos = TextOffsetToPosition(tester, 8);

        TestGesture gesture = tester.StartGesture(ePos, kind: PointerDeviceKind.Mouse);
        tester.PumpAndSettle();
        Assert.Equal(5, controller.Selection.BaseOffset);
        Assert.Equal(5, controller.Selection.ExtentOffset);

        gesture.Up();
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);

        gesture.Down(gPos);
        tester.PumpAndSettle();
        Assert.Equal(8, controller.Selection.BaseOffset);
        Assert.Equal(8, controller.Selection.ExtentOffset);

        // This should do nothing. The selection is set on tap down on desktop platforms.
        gesture.Up();
        Assert.Equal(8, controller.Selection.BaseOffset);
        Assert.Equal(8, controller.Selection.ExtentOffset);
    }

    [Theory(DisplayName = "Selection updates on tap up (Mobile platforms)")]
    [MemberData(nameof(TargetPlatformVariant.MobileData), MemberType = typeof(TargetPlatformVariant))]
    public void SelectionUpdatesOnTapUpMobilePlatforms(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();
        bool isTargetPlatformApple = PlatformDefaults.TargetPlatform == TargetPlatform.IOS;

        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField(controller: controller))));

        const string testValue = "abc def ghi";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        SkipPastScrollingAnimation(tester);

        Offset ePos = TextOffsetToPosition(tester, 5);
        Offset gPos = TextOffsetToPosition(tester, 8);

        TestGesture gesture = tester.StartGesture(ePos, kind: PointerDeviceKind.Mouse);
        gesture.Up();
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);

        gesture.Down(gPos);
        tester.PumpAndSettle();
        Assert.Equal(5, controller.Selection.BaseOffset);
        Assert.Equal(5, controller.Selection.ExtentOffset);

        gesture.Up();
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);
        Assert.Equal(8, controller.Selection.BaseOffset);
        Assert.Equal(8, controller.Selection.ExtentOffset);

        TestGesture touchGesture = tester.StartGesture(ePos, kind: PointerDeviceKind.Touch);
        touchGesture.Up();
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);
        // On iOS a tap to select, selects the word edge instead of the exact tap position.
        Assert.Equal(isTargetPlatformApple ? 7 : 5, controller.Selection.BaseOffset);
        Assert.Equal(isTargetPlatformApple ? 7 : 5, controller.Selection.ExtentOffset);

        // Selection should stay the same since it is set on tap up for mobile platforms.
        touchGesture.Down(gPos);
        tester.Pump();
        Assert.Equal(isTargetPlatformApple ? 7 : 5, controller.Selection.BaseOffset);
        Assert.Equal(isTargetPlatformApple ? 7 : 5, controller.Selection.ExtentOffset);

        touchGesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(8, controller.Selection.BaseOffset);
        Assert.Equal(8, controller.Selection.ExtentOffset);
    }

    [Theory(
        DisplayName = "Can select text with a mouse when wrapped in a GestureDetector with tap/double tap callbacks")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void CanSelectTextWithAMouseWhenWrappedInAGestureDetectorWithTapDoubleTapCallbacks(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        // This is a regression test for https://github.com/flutter/flutter/issues/129161.
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new GestureDetector(
                        onTap: () =>
                        {
                        },
                        onDoubleTap: () =>
                        {
                        },
                        child: new TextField(dragStartBehavior: DragStartBehavior.Down, controller: controller)))));

        const string testValue = "abc def ghi";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        SkipPastScrollingAnimation(tester);

        Offset ePos = TextOffsetToPosition(tester, testValue.IndexOf("e", StringComparison.Ordinal));
        Offset gPos = TextOffsetToPosition(tester, testValue.IndexOf("g", StringComparison.Ordinal));

        TestGesture gesture = tester.StartGesture(ePos, kind: PointerDeviceKind.Mouse);
        tester.Pump();
        gesture.Up();
        // This is to allow the GestureArena to decide a winner between TapGestureRecognizer,
        // DoubleTapGestureRecognizer, and BaseTapAndDragGestureRecognizer.
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(testValue.IndexOf("e", StringComparison.Ordinal), controller.Selection.BaseOffset);

        gesture.Down(ePos);
        tester.Pump();
        gesture.MoveTo(gPos);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(testValue.IndexOf("e", StringComparison.Ordinal), controller.Selection.BaseOffset);
        Assert.Equal(testValue.IndexOf("g", StringComparison.Ordinal), controller.Selection.ExtentOffset);
    }

    [Fact(DisplayName = "tap moves cursor to the edge of the word it tapped")]
    public void TapMovesCursorToTheEdgeOfTheWordItTapped()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextField(controller: controller)))));

        Offset textfieldStart = tester.GetTopLeft(Find.ByType<TextField>());

        tester.TapAt(textfieldStart + new Offset(50.0, 9.0));
        tester.Pump();

        // We moved the cursor.
        Assert.Equal(TextSelection.Collapsed(offset: 7, affinity: TextAffinity.Upstream), controller.Selection);

        // But don't trigger the toolbar.
        ExpectNoCupertinoToolbar();
    }

    [Theory(DisplayName = "tap with a mouse does not move cursor to the edge of the word")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void TapWithAMouseDoesNotMoveCursorToTheEdgeOfTheWord(TargetPlatform platform)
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
            kind: PointerDeviceKind.Mouse);
        gesture.Up();

        // Cursor at tap position, not at word edge.
        Assert.Equal(TextSelection.Collapsed(offset: 3), controller.Selection);
    }

    [Theory(DisplayName = "tap moves cursor to the position tapped")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    public void TapMovesCursorToThePositionTapped(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextField(controller: controller)))));

        Offset textfieldStart = tester.GetTopLeft(Find.ByType<TextField>());

        tester.TapAt(textfieldStart + new Offset(50.0, 9.0));
        tester.Pump();

        // We moved the cursor.
        Assert.Equal(TextSelection.Collapsed(offset: 3), controller.Selection);

        // But don't trigger the toolbar.
        ExpectNoMaterialToolbar();
    }

    [Theory(DisplayName = "two slow taps do not trigger a word selection")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void TwoSlowTapsDoNotTriggerAWordSelection(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        // On iOS/iPadOS, during a tap we select the edge of the word closest to the tap.
        // On macOS, we select the precise position of the tap.
        bool isTargetPlatformMobile = PlatformDefaults.TargetPlatform == TargetPlatform.IOS;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextField(controller: controller)))));

        Offset pos = TextOffsetToPosition(tester, 6); // Index of 'Atwate|r'.

        tester.TapAt(pos);
        tester.Pump(TimeSpan.FromMilliseconds(500));
        tester.TapAt(pos);
        tester.Pump();

        // Plain collapsed selection.
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(isTargetPlatformMobile ? 7 : 6, controller.Selection.BaseOffset);

        // Toolbar shows on mobile only.
        if (isTargetPlatformMobile)
        {
            ExpectCupertinoToolbarForCollapsedSelection();
        }
        else
        {
            // After a tap, macOS does not show a selection toolbar for a collapsed selection.
            ExpectNoCupertinoToolbar();
        }
    }

    [Fact(DisplayName = "double tap selects word and first tap of double tap moves cursor (iOS)")]
    public void DoubleTapSelectsWordAndFirstTapOfDoubleTapMovesCursorIOS()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextField(controller: controller)))));

        Offset pPos = TextOffsetToPosition(tester, 9); // Index of 'P|eel'.
        Offset wPos = TextOffsetToPosition(tester, 3); // Index of 'Atw|ater'.

        // This tap just puts the cursor somewhere different than where the double
        // tap will occur to test that the double tap moves the existing cursor first.
        tester.TapAt(wPos);
        tester.Pump(TimeSpan.FromMilliseconds(500));

        tester.TapAt(pPos);
        tester.Pump(TimeSpan.FromMilliseconds(50));
        // First tap moved the cursor.
        Assert.Equal(TextSelection.Collapsed(offset: 12, affinity: TextAffinity.Upstream), controller.Selection);
        tester.TapAt(pPos);
        tester.PumpAndSettle();

        // Second tap selects the word around the cursor.
        Assert.Equal(new TextSelection(BaseOffset: 8, ExtentOffset: 12), controller.Selection);

        // The toolbar shows up.
        ExpectCupertinoToolbarForPartialSelection();
    }

    [Fact(DisplayName = "iOS selectWordEdge works correctly")]
    public void IOSSelectWordEdgeWorksCorrectly()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "blah1 blah2");
        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField(controller: controller))));

        // Initially, the menu is not shown and there is no selection.
        Assert.Equal(new TextSelection(BaseOffset: -1, ExtentOffset: -1), controller.Selection);
        Offset pos1 = TextOffsetToPosition(tester, 1);
        TestGesture gesture = tester.StartGesture(pos1, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(TextSelection.Collapsed(offset: 5, affinity: TextAffinity.Upstream), controller.Selection);

        Offset pos0 = TextOffsetToPosition(tester, 0);
        gesture = tester.StartGesture(pos0, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(TextSelection.Collapsed(offset: 0), controller.Selection);
    }

    [Theory(DisplayName = "double tap does not select word on read-only obscured field")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void DoubleTapDoesNotSelectWordOnReadOnlyObscuredField(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextField(obscureText: true, readOnly: true, controller: controller)))));

        Offset textfieldStart = tester.GetTopLeft(Find.ByType<TextField>());

        // This tap just puts the cursor somewhere different than where the double
        // tap will occur to test that the double tap moves the existing cursor first.
        tester.TapAt(textfieldStart + new Offset(50.0, 9.0));
        tester.Pump(TimeSpan.FromMilliseconds(500));

        tester.TapAt(textfieldStart + new Offset(150.0, 9.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        // First tap moved the cursor.
        Assert.Equal(TextSelection.Collapsed(offset: 35), controller.Selection);
        tester.TapAt(textfieldStart + new Offset(150.0, 9.0));
        tester.PumpAndSettle();

        // Second tap doesn't select anything.
        Assert.Equal(TextSelection.Collapsed(offset: 35), controller.Selection);

        // Selected text shows no toolbar.
        ExpectNoCupertinoToolbar();
    }

    [Theory(DisplayName = "double tap selects word and first tap of double tap moves cursor and shows toolbar")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    public void DoubleTapSelectsWordAndFirstTapOfDoubleTapMovesCursorAndShowsToolbar(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextField(controller: controller)))));

        Offset textfieldStart = tester.GetTopLeft(Find.ByType<TextField>());

        // This tap just puts the cursor somewhere different than where the double
        // tap will occur to test that the double tap moves the existing cursor first.
        tester.TapAt(textfieldStart + new Offset(50.0, 9.0));
        tester.Pump(TimeSpan.FromMilliseconds(500));

        tester.TapAt(textfieldStart + new Offset(150.0, 9.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        // First tap moved the cursor.
        Assert.Equal(TextSelection.Collapsed(offset: 9), controller.Selection);
        tester.TapAt(textfieldStart + new Offset(150.0, 9.0));
        tester.PumpAndSettle();

        // Second tap selects the word around the cursor.
        Assert.Equal(new TextSelection(BaseOffset: 8, ExtentOffset: 12), controller.Selection);

        // The toolbar shows up.
        ExpectMaterialToolbarForPartialSelection();
    }

    [Fact(DisplayName = "Can double click + drag with a mouse to select word by word")]
    public void CanDoubleClickDragWithAMouseToSelectWordByWord()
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
        Offset hPos = TextOffsetToPosition(tester, testValue.IndexOf("h", StringComparison.Ordinal));

        // Tap on text field to gain focus, and set selection to '|e'.
        TestGesture gesture = tester.StartGesture(ePos, kind: PointerDeviceKind.Mouse);
        tester.Pump();
        gesture.Up();
        tester.Pump();
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(testValue.IndexOf("e", StringComparison.Ordinal), controller.Selection.BaseOffset);

        // Here we tap on '|e' again, to register a double tap. This will select
        // the word at the tapped position.
        gesture.Down(ePos);
        tester.Pump();

        Assert.Equal(4, controller.Selection.BaseOffset);
        Assert.Equal(7, controller.Selection.ExtentOffset);

        // Drag, right after the double tap, to select word by word.
        // Moving to the position of 'h', will extend the selection to 'ghi'.
        gesture.MoveTo(hPos);
        tester.PumpAndSettle();

        Assert.Equal(testValue.IndexOf("d", StringComparison.Ordinal), controller.Selection.BaseOffset);
        Assert.Equal(testValue.IndexOf("i", StringComparison.Ordinal) + 1, controller.Selection.ExtentOffset);
    }

    [Fact(DisplayName = "Can double tap + drag to select word by word")]
    public void CanDoubleTapDragToSelectWordByWord()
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
        Offset hPos = TextOffsetToPosition(tester, testValue.IndexOf("h", StringComparison.Ordinal));

        // Tap on text field to gain focus, and set selection to '|e'.
        TestGesture gesture = tester.StartGesture(ePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(testValue.IndexOf("e", StringComparison.Ordinal), controller.Selection.BaseOffset);

        // Here we tap on '|e' again, to register a double tap. This will select
        // the word at the tapped position.
        gesture.Down(ePos);
        tester.PumpAndSettle();

        Assert.Equal(4, controller.Selection.BaseOffset);
        Assert.Equal(7, controller.Selection.ExtentOffset);

        // Drag, right after the double tap, to select word by word.
        // Moving to the position of 'h', will extend the selection to 'ghi'.
        gesture.MoveTo(hPos);
        tester.PumpAndSettle();

        // Toolbar should be hidden during a drag.
        ExpectNoMaterialToolbar();
        Assert.Equal(testValue.IndexOf("d", StringComparison.Ordinal), controller.Selection.BaseOffset);
        Assert.Equal(testValue.IndexOf("i", StringComparison.Ordinal) + 1, controller.Selection.ExtentOffset);

        // Toolbar should re-appear after a drag.
        gesture.Up();
        tester.Pump();
        ExpectMaterialToolbarForPartialSelection();
    }

    [Theory(
        DisplayName = "Triple tap/click Can triple tap to select a paragraph on mobile platforms when "
            + "tapping at a word edge")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    public void TripleTapClickCanTripleTapToSelectAParagraphOnMobilePlatformsWhenTappingAtAWordEdge(
        TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        const string testValueA = "Now is the time for\n"
            + "all good people\n"
            + "to come to the aid\n"
            + "of their country."; // 55 + 17 => 72
        // TODO(Renzo-Olivares): Enable for iOS, currently broken because selection overlay blocks the
        // TextSelectionGestureDetector https://github.com/flutter/flutter/issues/123415.
        TextEditingController controller = NewTextEditingController();
        bool isTargetPlatformApple = PlatformDefaults.TargetPlatform == TargetPlatform.IOS;

        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new MaterialWidget(
                    child: new TextField(
                        dragStartBehavior: DragStartBehavior.Down,
                        controller: controller,
                        maxLines: null))));

        tester.EnterText(Find.ByType<TextField>(), testValueA);
        SkipPastScrollingAnimation(tester);
        Assert.Equal(testValueA, controller.Value.Text);

        Offset firstLinePos = TextOffsetToPosition(tester, 6);

        // Tap on text field to gain focus, and set selection to 'is|' on the first line.
        TestGesture gesture = tester.StartGesture(firstLinePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(6, controller.Selection.BaseOffset);

        // Here we tap on same position again, to register a double tap. This will select
        // the word at the tapped position.
        gesture.Down(firstLinePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.Equal(isTargetPlatformApple ? 4 : 6, controller.Selection.BaseOffset);
        Assert.Equal(isTargetPlatformApple ? 6 : 7, controller.Selection.ExtentOffset);

        // Here we tap on same position again, to register a triple tap. This will select
        // the paragraph at the tapped position.
        gesture.Down(firstLinePos);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(20, controller.Selection.ExtentOffset);
    }

    [Theory(DisplayName = "Triple tap/click Can triple tap to select a paragraph on mobile platforms")]
    [MemberData(nameof(TargetPlatformVariant.MobileData), MemberType = typeof(TargetPlatformVariant))]
    public void TripleTapClickCanTripleTapToSelectAParagraphOnMobilePlatforms(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        const string testValueB = "Today is the time for\n"
            + "all good people\n"
            + "to come to the aid\n"
            + "of their country."; // 57 + 17 => 74
        TextEditingController controller = NewTextEditingController();
        bool isTargetPlatformApple = PlatformDefaults.TargetPlatform == TargetPlatform.IOS;

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new TextField(
                        dragStartBehavior: DragStartBehavior.Down,
                        controller: controller,
                        maxLines: null))));

        tester.EnterText(Find.ByType<TextField>(), testValueB);
        SkipPastScrollingAnimation(tester);
        Assert.Equal(testValueB, controller.Value.Text);

        Offset firstLinePos = tester.GetTopLeft(Find.ByType<TextField>()) + new Offset(50.0, 9.0);

        // Tap on text field to gain focus, and move the selection.
        TestGesture gesture = tester.StartGesture(firstLinePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(isTargetPlatformApple ? 5 : 3, controller.Selection.BaseOffset);

        // Here we tap on same position again, to register a double tap. This will select
        // the word at the tapped position.
        gesture.Down(firstLinePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(5, controller.Selection.ExtentOffset);

        // Here we tap on same position again, to register a triple tap. This will select
        // the paragraph at the tapped position.
        gesture.Down(firstLinePos);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(22, controller.Selection.ExtentOffset);
    }

    [Theory(
        DisplayName = "Triple tap/click Triple click at the beginning of a line should not select the "
            + "previous paragraph")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void TripleTapClickTripleClickAtTheBeginningOfALineShouldNotSelectThePreviousParagraph(
        TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        const string testValueB = "Today is the time for\n"
            + "all good people\n"
            + "to come to the aid\n"
            + "of their country."; // 57 + 17 => 74
        // Regression test for https://github.com/flutter/flutter/issues/132126
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new TextField(
                        dragStartBehavior: DragStartBehavior.Down,
                        controller: controller,
                        maxLines: null))));

        tester.EnterText(Find.ByType<TextField>(), testValueB);
        SkipPastScrollingAnimation(tester);
        Assert.Equal(testValueB, controller.Value.Text);

        Offset thirdLinePos = TextOffsetToPosition(tester, 38);

        // Click on text field to gain focus, and move the selection.
        TestGesture gesture = tester.StartGesture(thirdLinePos, kind: PointerDeviceKind.Mouse);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(38, controller.Selection.BaseOffset);

        // Here we click on same position again, to register a double click. This will select
        // the word at the clicked position.
        gesture.Down(thirdLinePos);
        gesture.Up();

        Assert.Equal(38, controller.Selection.BaseOffset);
        Assert.Equal(40, controller.Selection.ExtentOffset);

        // Here we click on same position again, to register a triple click. This will select
        // the paragraph at the clicked position.
        gesture.Down(thirdLinePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();
        tester.PumpAndSettle();

        Assert.Equal(38, controller.Selection.BaseOffset);
        Assert.Equal(57, controller.Selection.ExtentOffset);
    }

    [Theory(DisplayName = "Triple tap/click Triple click at the end of text should select the previous paragraph")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void TripleTapClickTripleClickAtTheEndOfTextShouldSelectThePreviousParagraph(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        const string testValueB = "Today is the time for\n"
            + "all good people\n"
            + "to come to the aid\n"
            + "of their country."; // 57 + 17 => 74
        // Regression test for https://github.com/flutter/flutter/issues/132126.
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new TextField(
                        dragStartBehavior: DragStartBehavior.Down,
                        controller: controller,
                        maxLines: null))));

        tester.EnterText(Find.ByType<TextField>(), testValueB);
        SkipPastScrollingAnimation(tester);
        Assert.Equal(testValueB, controller.Value.Text);

        Offset endOfTextPos = TextOffsetToPosition(tester, 74);

        // Click on text field to gain focus, and move the selection.
        TestGesture gesture = tester.StartGesture(endOfTextPos, kind: PointerDeviceKind.Mouse);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(74, controller.Selection.BaseOffset);

        // Here we click on same position again, to register a double click.
        gesture.Down(endOfTextPos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.Equal(74, controller.Selection.BaseOffset);
        Assert.Equal(74, controller.Selection.ExtentOffset);

        // Here we click on same position again, to register a triple click. This will select
        // the paragraph at the clicked position.
        gesture.Down(endOfTextPos);
        tester.Pump();
        gesture.Up();
        tester.Pump();
        tester.PumpAndSettle();

        Assert.Equal(57, controller.Selection.BaseOffset);
        Assert.Equal(74, controller.Selection.ExtentOffset);
    }

    [Theory(DisplayName = "Triple tap/click triple tap chains work on Non-Apple mobile platforms")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    public void TripleTapClickTripleTapChainsWorkOnNonAppleMobilePlatforms(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new MaterialWidget(child: new Center(child: new TextField(controller: controller)))));

        Offset textfieldStart = tester.GetTopLeft(Find.ByType<TextField>());

        tester.TapAt(textfieldStart + new Offset(50.0, 9.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(3, controller.Selection.BaseOffset);
        tester.TapAt(textfieldStart + new Offset(50.0, 9.0));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), controller.Selection);
        ExpectMaterialToolbarForPartialSelection();

        tester.TapAt(textfieldStart + new Offset(50.0, 9.0));
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 35), controller.Selection);
        // Triple tap selecting the same paragraph somewhere else is fine.
        tester.TapAt(textfieldStart + new Offset(100.0, 9.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        // First tap hides the toolbar and moves the selection.
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(6, controller.Selection.BaseOffset);
        ExpectNoMaterialToolbar();
        // Second tap shows the toolbar and selects the word.
        tester.TapAt(textfieldStart + new Offset(100.0, 9.0));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), controller.Selection);
        ExpectMaterialToolbarForPartialSelection();

        // Third tap shows the toolbar and selects the paragraph.
        tester.TapAt(textfieldStart + new Offset(100.0, 9.0));
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 35), controller.Selection);
        ExpectMaterialToolbarForFullSelection();

        tester.TapAt(textfieldStart + new Offset(150.0, 9.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        // First tap moved the cursor and hid the toolbar.
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(9, controller.Selection.BaseOffset);
        ExpectNoMaterialToolbar();
        // Second tap selects the word.
        tester.TapAt(textfieldStart + new Offset(150.0, 9.0));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 8, ExtentOffset: 12), controller.Selection);
        ExpectMaterialToolbarForPartialSelection();

        // Third tap selects the paragraph and shows the toolbar.
        tester.TapAt(textfieldStart + new Offset(150.0, 9.0));
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 35), controller.Selection);
        ExpectMaterialToolbarForFullSelection();
    }

    [Fact(DisplayName = "Triple tap/click triple tap chains work on Apple platforms")]
    public void TripleTapClickTripleTapChainsWorkOnApplePlatforms()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(
            text: "Atwater Peel Sherbrooke Bonaventure\nThe fox jumped over the fence.");
        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new MaterialWidget(
                    child: new Center(child: new TextField(controller: controller, maxLines: null)))));

        Offset textfieldStart = tester.GetTopLeft(Find.ByType<TextField>());

        tester.TapAt(textfieldStart + new Offset(50.0, 9.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(7, controller.Selection.BaseOffset);
        tester.TapAt(textfieldStart + new Offset(50.0, 9.0));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), controller.Selection);
        ExpectCupertinoToolbarForPartialSelection();

        tester.TapAt(textfieldStart + new Offset(50.0, 9.0));
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 36), controller.Selection);
        // Triple tap selecting the same paragraph somewhere else is fine.
        tester.TapAt(textfieldStart + new Offset(100.0, 9.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        // First tap hides the toolbar and retains the selection.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 36), controller.Selection);
        ExpectNoCupertinoToolbar();
        // Second tap shows the toolbar and selects the word.
        tester.TapAt(textfieldStart + new Offset(100.0, 9.0));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), controller.Selection);
        ExpectCupertinoToolbarForPartialSelection();

        // Third tap shows the toolbar and selects the paragraph.
        tester.TapAt(textfieldStart + new Offset(100.0, 9.0));
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 36), controller.Selection);
        ExpectCupertinoToolbarForPartialSelection();

        tester.TapAt(textfieldStart + new Offset(150.0, 50.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        // First tap moved the cursor and hid the toolbar.
        Assert.Equal(TextSelection.Collapsed(offset: 50, affinity: TextAffinity.Upstream), controller.Selection);
        ExpectNoCupertinoToolbar();
        // Second tap selects the word.
        tester.TapAt(textfieldStart + new Offset(150.0, 50.0));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 44, ExtentOffset: 50), controller.Selection);
        ExpectCupertinoToolbarForPartialSelection();

        // Third tap selects the paragraph and shows the toolbar.
        tester.TapAt(textfieldStart + new Offset(150.0, 50.0));
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 36, ExtentOffset: 66), controller.Selection);
        ExpectCupertinoToolbarForPartialSelection();
    }

    [Theory(DisplayName = "Triple tap/click triple click chains work")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void TripleTapClickTripleClickChainsWork(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        const string testValueA = "Now is the time for\n"
            + "all good people\n"
            + "to come to the aid\n"
            + "of their country."; // 55 + 17 => 72
        TextEditingController controller = NewTextEditingController(text: testValueA);
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new TextField(controller: controller, maxLines: null)))));

        Offset textFieldStart = tester.GetTopLeft(Find.ByType<TextField>());
        bool platformSelectsByLine = PlatformDefaults.TargetPlatform == TargetPlatform.Linux;

        // First click moves the cursor to the point of the click, not the edge of
        // the clicked word.
        TestGesture gesture = tester.StartGesture(
            textFieldStart + new Offset(210.0, 9.0),
            kind: PointerDeviceKind.Mouse);
        tester.Pump();
        gesture.Up();
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(13, controller.Selection.BaseOffset);

        // Second click selects the word.
        gesture.Down(textFieldStart + new Offset(210.0, 9.0));
        tester.Pump();
        gesture.Up();
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 11, ExtentOffset: 15), controller.Selection);

        // Triple click selects the paragraph.
        gesture.Down(textFieldStart + new Offset(210.0, 9.0));
        tester.Pump();
        gesture.Up();
        // Wait for the consecutive tap timer to timeout so the next
        // tap is not detected as a triple tap.
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);
        Assert.Equal(
            new TextSelection(BaseOffset: 0, ExtentOffset: platformSelectsByLine ? 19 : 20),
            controller.Selection);

        // Triple click selecting the same paragraph somewhere else is fine.
        gesture.Down(textFieldStart + new Offset(100.0, 9.0));
        tester.Pump();
        gesture.Up();
        tester.Pump(TimeSpan.FromMilliseconds(50));
        // First click moved the cursor.
        Assert.Equal(TextSelection.Collapsed(offset: 6), controller.Selection);
        gesture.Down(textFieldStart + new Offset(100.0, 9.0));
        tester.Pump();
        gesture.Up();
        tester.Pump();
        // Second click selected the word.
        Assert.Equal(new TextSelection(BaseOffset: 6, ExtentOffset: 7), controller.Selection);

        gesture.Down(textFieldStart + new Offset(100.0, 9.0));
        tester.Pump();
        gesture.Up();
        // Wait for the consecutive tap timer to timeout so the tap count
        // is reset.
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);
        // Third click selected the paragraph.
        Assert.Equal(
            new TextSelection(BaseOffset: 0, ExtentOffset: platformSelectsByLine ? 19 : 20),
            controller.Selection);

        gesture.Down(textFieldStart + new Offset(150.0, 9.0));
        tester.Pump();
        gesture.Up();
        tester.Pump(TimeSpan.FromMilliseconds(50));
        // First click moved the cursor.
        Assert.Equal(TextSelection.Collapsed(offset: 9), controller.Selection);
        gesture.Down(textFieldStart + new Offset(150.0, 9.0));
        tester.Pump();
        gesture.Up();
        tester.Pump();
        // Second click selected the word.
        Assert.Equal(new TextSelection(BaseOffset: 7, ExtentOffset: 10), controller.Selection);

        gesture.Down(textFieldStart + new Offset(150.0, 9.0));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        // Third click selects the paragraph.
        Assert.Equal(
            new TextSelection(BaseOffset: 0, ExtentOffset: platformSelectsByLine ? 19 : 20),
            controller.Selection);
    }

    [Theory(DisplayName = "Triple tap/click triple click after a click on desktop platforms")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void TripleTapClickTripleClickAfterAClickOnDesktopPlatforms(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        const string testValueA = "Now is the time for\n"
            + "all good people\n"
            + "to come to the aid\n"
            + "of their country."; // 55 + 17 => 72
        TextEditingController controller = NewTextEditingController(text: testValueA);
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new TextField(controller: controller, maxLines: null)))));

        Offset textFieldStart = tester.GetTopLeft(Find.ByType<TextField>());
        bool platformSelectsByLine = PlatformDefaults.TargetPlatform == TargetPlatform.Linux;

        TestGesture gesture = tester.StartGesture(
            textFieldStart + new Offset(50.0, 9.0),
            kind: PointerDeviceKind.Mouse);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);
        Assert.Equal(TextSelection.Collapsed(offset: 3), controller.Selection);
        // First click moves the selection.
        gesture.Down(textFieldStart + new Offset(150.0, 9.0));
        tester.Pump();
        gesture.Up();
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.Equal(TextSelection.Collapsed(offset: 9), controller.Selection);

        // Double click selection to select a word.
        gesture.Down(textFieldStart + new Offset(150.0, 9.0));
        tester.Pump();
        gesture.Up();
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 7, ExtentOffset: 10), controller.Selection);

        // Triple click selection to select a paragraph.
        gesture.Down(textFieldStart + new Offset(150.0, 9.0));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(
            new TextSelection(BaseOffset: 0, ExtentOffset: platformSelectsByLine ? 19 : 20),
            controller.Selection);
    }

    [Theory(
        DisplayName = "Triple tap/click Can triple tap to select all on a single-line textfield on mobile platforms")]
    [MemberData(nameof(TargetPlatformVariant.MobileData), MemberType = typeof(TargetPlatformVariant))]
    public void TripleTapClickCanTripleTapToSelectAllOnASingleLineTextfieldOnMobilePlatforms(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        const string testValueB = "Today is the time for\n"
            + "all good people\n"
            + "to come to the aid\n"
            + "of their country."; // 57 + 17 => 74
        TextEditingController controller = NewTextEditingController(text: testValueB);
        bool isTargetPlatformApple = PlatformDefaults.TargetPlatform == TargetPlatform.IOS;

        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField(controller: controller))));

        Offset firstLinePos = tester.GetTopLeft(Find.ByType<TextField>()) + new Offset(50.0, 9.0);

        // Tap on text field to gain focus, and set selection somewhere on the first word.
        TestGesture gesture = tester.StartGesture(firstLinePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(isTargetPlatformApple ? 5 : 3, controller.Selection.BaseOffset);

        // Here we tap on same position again, to register a double tap. This will select
        // the word at the tapped position.
        gesture.Down(firstLinePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(5, controller.Selection.ExtentOffset);

        // Here we tap on same position again, to register a triple tap. This will select
        // the entire text field if it is a single-line field.
        gesture.Down(firstLinePos);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(74, controller.Selection.ExtentOffset);
    }

    [Theory(
        DisplayName = "Triple tap/click Can triple click to select all on a single-line textfield on "
            + "desktop platforms")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void TripleTapClickCanTripleClickToSelectAllOnASingleLineTextfieldOnDesktopPlatforms(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        const string testValueA = "Now is the time for\n"
            + "all good people\n"
            + "to come to the aid\n"
            + "of their country."; // 55 + 17 => 72
        TextEditingController controller = NewTextEditingController(text: testValueA);

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new TextField(dragStartBehavior: DragStartBehavior.Down, controller: controller))));

        Offset firstLinePos = TextOffsetToPosition(tester, 5);

        // Tap on text field to gain focus, and set selection to 'i|s' on the first line.
        TestGesture gesture = tester.StartGesture(firstLinePos, kind: PointerDeviceKind.Mouse);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(5, controller.Selection.BaseOffset);

        // Here we tap on same position again, to register a double tap. This will select
        // the word at the tapped position.
        gesture.Down(firstLinePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.Equal(4, controller.Selection.BaseOffset);
        Assert.Equal(6, controller.Selection.ExtentOffset);

        // Here we tap on same position again, to register a triple tap. This will select
        // the entire text field if it is a single-line field.
        gesture.Down(firstLinePos);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(72, controller.Selection.ExtentOffset);
    }

    [Fact(DisplayName = "Triple tap/click Can triple click to select a line on Linux")]
    public void TripleTapClickCanTripleClickToSelectALineOnLinux()
    {
        SetPlatform(TargetPlatform.Linux);
        FrameworkDartTester tester = Tester;
        const string testValueA = "Now is the time for\n"
            + "all good people\n"
            + "to come to the aid\n"
            + "of their country."; // 55 + 17 => 72
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new TextField(
                        dragStartBehavior: DragStartBehavior.Down,
                        controller: controller,
                        maxLines: null))));

        tester.EnterText(Find.ByType<TextField>(), testValueA);
        SkipPastScrollingAnimation(tester);
        Assert.Equal(testValueA, controller.Value.Text);

        Offset firstLinePos = TextOffsetToPosition(tester, 5);

        // Tap on text field to gain focus, and set selection to 'i|s' on the first line.
        TestGesture gesture = tester.StartGesture(firstLinePos, kind: PointerDeviceKind.Mouse);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(5, controller.Selection.BaseOffset);

        // Here we tap on same position again, to register a double tap. This will select
        // the word at the tapped position.
        gesture.Down(firstLinePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.Equal(4, controller.Selection.BaseOffset);
        Assert.Equal(6, controller.Selection.ExtentOffset);

        // Here we tap on same position again, to register a triple tap. This will select
        // the paragraph at the tapped position.
        gesture.Down(firstLinePos);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(19, controller.Selection.ExtentOffset);
    }

    [Theory(DisplayName = "Triple tap/click Can triple click to select a paragraph")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void TripleTapClickCanTripleClickToSelectAParagraph(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        const string testValueA = "Now is the time for\n"
            + "all good people\n"
            + "to come to the aid\n"
            + "of their country."; // 55 + 17 => 72
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new TextField(
                        dragStartBehavior: DragStartBehavior.Down,
                        controller: controller,
                        maxLines: null))));

        tester.EnterText(Find.ByType<TextField>(), testValueA);
        SkipPastScrollingAnimation(tester);
        Assert.Equal(testValueA, controller.Value.Text);

        Offset firstLinePos = TextOffsetToPosition(tester, 5);

        // Tap on text field to gain focus, and set selection to 'i|s' on the first line.
        TestGesture gesture = tester.StartGesture(firstLinePos, kind: PointerDeviceKind.Mouse);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(5, controller.Selection.BaseOffset);

        // Here we tap on same position again, to register a double tap. This will select
        // the word at the tapped position.
        gesture.Down(firstLinePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.Equal(4, controller.Selection.BaseOffset);
        Assert.Equal(6, controller.Selection.ExtentOffset);

        // Here we tap on same position again, to register a triple tap. This will select
        // the paragraph at the tapped position.
        gesture.Down(firstLinePos);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(20, controller.Selection.ExtentOffset);
    }

    [Fact(DisplayName = "Triple tap/click Can triple click + drag to select line by line on Linux")]
    public void TripleTapClickCanTripleClickDragToSelectLineByLineOnLinux()
    {
        SetPlatform(TargetPlatform.Linux);
        FrameworkDartTester tester = Tester;
        const string testValueA = "Now is the time for\n"
            + "all good people\n"
            + "to come to the aid\n"
            + "of their country."; // 55 + 17 => 72
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new MaterialWidget(
                    child: new TextField(
                        dragStartBehavior: DragStartBehavior.Down,
                        controller: controller,
                        maxLines: null))));

        tester.EnterText(Find.ByType<TextField>(), testValueA);
        SkipPastScrollingAnimation(tester);
        Assert.Equal(testValueA, controller.Value.Text);

        Offset firstLinePos = TextOffsetToPosition(tester, 5);
        double lineHeight = FindRenderEditable(tester).PreferredLineHeight;

        // Tap on text field to gain focus, and set selection to 'i|s' on the first line.
        TestGesture gesture = tester.StartGesture(firstLinePos, kind: PointerDeviceKind.Mouse);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(5, controller.Selection.BaseOffset);

        // Here we tap on same position again, to register a double tap. This will select
        // the word at the tapped position.
        gesture.Down(firstLinePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.Equal(4, controller.Selection.BaseOffset);
        Assert.Equal(6, controller.Selection.ExtentOffset);

        // Here we tap on the same position again, to register a triple tap. This will select
        // the line at the tapped position.
        gesture.Down(firstLinePos);
        tester.PumpAndSettle();

        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(19, controller.Selection.ExtentOffset);

        // Drag, down after the triple tap, to select line by line.
        // Moving down will extend the selection to the second line.
        gesture.MoveTo(firstLinePos + new Offset(0, lineHeight));
        tester.PumpAndSettle();

        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(35, controller.Selection.ExtentOffset);

        // Moving down will extend the selection to the third line.
        gesture.MoveTo(firstLinePos + new Offset(0, lineHeight * 2));
        tester.PumpAndSettle();

        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(54, controller.Selection.ExtentOffset);

        // Moving down will extend the selection to the last line.
        gesture.MoveTo(firstLinePos + new Offset(0, lineHeight * 4));
        tester.PumpAndSettle();

        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(72, controller.Selection.ExtentOffset);

        // Moving up will extend the selection to the third line.
        gesture.MoveTo(firstLinePos + new Offset(0, lineHeight * 2));
        tester.PumpAndSettle();

        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(54, controller.Selection.ExtentOffset);

        // Moving up will extend the selection to the second line.
        gesture.MoveTo(firstLinePos + new Offset(0, lineHeight * 1));
        tester.PumpAndSettle();

        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(35, controller.Selection.ExtentOffset);

        // Moving up will extend the selection to the first line.
        gesture.MoveTo(firstLinePos);
        tester.PumpAndSettle();

        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(19, controller.Selection.ExtentOffset);
    }

    [Theory(DisplayName = "Triple tap/click Can triple click + drag to select paragraph by paragraph")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void TripleTapClickCanTripleClickDragToSelectParagraphByParagraph(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        const string testValueA = "Now is the time for\n"
            + "all good people\n"
            + "to come to the aid\n"
            + "of their country."; // 55 + 17 => 72
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new MaterialWidget(
                    child: new TextField(
                        dragStartBehavior: DragStartBehavior.Down,
                        controller: controller,
                        maxLines: null))));

        tester.EnterText(Find.ByType<TextField>(), testValueA);
        SkipPastScrollingAnimation(tester);
        Assert.Equal(testValueA, controller.Value.Text);

        Offset firstLinePos = TextOffsetToPosition(tester, 5);
        double lineHeight = FindRenderEditable(tester).PreferredLineHeight;

        // Tap on text field to gain focus, and set selection to 'i|s' on the first line.
        TestGesture gesture = tester.StartGesture(firstLinePos, kind: PointerDeviceKind.Mouse);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(5, controller.Selection.BaseOffset);

        // Here we tap on same position again, to register a double tap. This will select
        // the word at the tapped position.
        gesture.Down(firstLinePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.Equal(4, controller.Selection.BaseOffset);
        Assert.Equal(6, controller.Selection.ExtentOffset);

        // Here we tap on the same position again, to register a triple tap. This will select
        // the paragraph at the tapped position.
        gesture.Down(firstLinePos);
        tester.PumpAndSettle();

        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(20, controller.Selection.ExtentOffset);

        // Drag, down after the triple tap, to select paragraph by paragraph.
        // Moving down will extend the selection to the second line.
        gesture.MoveTo(firstLinePos + new Offset(0, lineHeight));
        tester.PumpAndSettle();

        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(36, controller.Selection.ExtentOffset);

        // Moving down will extend the selection to the third line.
        gesture.MoveTo(firstLinePos + new Offset(0, lineHeight * 2));
        tester.PumpAndSettle();

        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(55, controller.Selection.ExtentOffset);

        // Moving down will extend the selection to the last line.
        gesture.MoveTo(firstLinePos + new Offset(0, lineHeight * 4));
        tester.PumpAndSettle();

        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(72, controller.Selection.ExtentOffset);

        // Moving up will extend the selection to the third line.
        gesture.MoveTo(firstLinePos + new Offset(0, lineHeight * 2));
        tester.PumpAndSettle();

        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(55, controller.Selection.ExtentOffset);

        // Moving up will extend the selection to the second line.
        gesture.MoveTo(firstLinePos + new Offset(0, lineHeight));
        tester.PumpAndSettle();

        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(36, controller.Selection.ExtentOffset);

        // Moving up will extend the selection to the first line.
        gesture.MoveTo(firstLinePos);
        tester.PumpAndSettle();

        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(20, controller.Selection.ExtentOffset);
    }

    [Theory(DisplayName = "Triple tap/click Going past triple click retains the selection on Apple platforms")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void TripleTapClickGoingPastTripleClickRetainsTheSelectionOnApplePlatforms(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        const string testValueA = "Now is the time for\n"
            + "all good people\n"
            + "to come to the aid\n"
            + "of their country."; // 55 + 17 => 72
        TextEditingController controller = NewTextEditingController(text: testValueA);
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new TextField(controller: controller, maxLines: null)))));

        Offset textFieldStart = tester.GetTopLeft(Find.ByType<TextField>());

        // First click moves the cursor to the point of the click, not the edge of
        // the clicked word.
        TestGesture gesture = tester.StartGesture(
            textFieldStart + new Offset(210.0, 9.0),
            kind: PointerDeviceKind.Mouse);
        tester.Pump();
        gesture.Up();
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(13, controller.Selection.BaseOffset);

        // Second click selects the word.
        gesture.Down(textFieldStart + new Offset(210.0, 9.0));
        tester.Pump();
        gesture.Up();
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 11, ExtentOffset: 15), controller.Selection);

        // Triple click selects the paragraph.
        gesture.Down(textFieldStart + new Offset(210.0, 9.0));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 20), controller.Selection);

        // Clicking again retains the selection.
        gesture.Down(textFieldStart + new Offset(210.0, 9.0));
        tester.Pump();
        gesture.Up();
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 20), controller.Selection);

        gesture.Down(textFieldStart + new Offset(210.0, 9.0));
        tester.Pump();
        gesture.Up();
        tester.Pump();
        // Clicking again retains the selection.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 20), controller.Selection);

        gesture.Down(textFieldStart + new Offset(210.0, 9.0));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        // Clicking again retains the selection.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 20), controller.Selection);
    }

    [Theory(
        DisplayName = "Triple tap/click Tap count resets when going past a triple tap on Android, Fuchsia, and Linux")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    public void TripleTapClickTapCountResetsWhenGoingPastATripleTapOnAndroidFuchsiaAndLinux(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        const string testValueA = "Now is the time for\n"
            + "all good people\n"
            + "to come to the aid\n"
            + "of their country."; // 55 + 17 => 72
        TextEditingController controller = NewTextEditingController(text: testValueA);
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new TextField(controller: controller, maxLines: null)))));

        Offset textFieldStart = tester.GetTopLeft(Find.ByType<TextField>());
        bool platformSelectsByLine = PlatformDefaults.TargetPlatform == TargetPlatform.Linux;

        // First click moves the cursor to the point of the click, not the edge of
        // the clicked word.
        TestGesture gesture = tester.StartGesture(
            textFieldStart + new Offset(210.0, 9.0),
            kind: PointerDeviceKind.Mouse);
        tester.Pump();
        gesture.Up();
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(13, controller.Selection.BaseOffset);

        // Second click selects the word.
        gesture.Down(textFieldStart + new Offset(210.0, 9.0));
        tester.Pump();
        gesture.Up();
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 11, ExtentOffset: 15), controller.Selection);

        // Triple click selects the paragraph.
        gesture.Down(textFieldStart + new Offset(210.0, 9.0));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(
            new TextSelection(BaseOffset: 0, ExtentOffset: platformSelectsByLine ? 19 : 20),
            controller.Selection);

        // Clicking again moves the caret to the tapped position.
        gesture.Down(textFieldStart + new Offset(210.0, 9.0));
        tester.Pump();
        gesture.Up();
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(13, controller.Selection.BaseOffset);

        gesture.Down(textFieldStart + new Offset(210.0, 9.0));
        tester.Pump();
        gesture.Up();
        tester.Pump();
        // Clicking again selects the word.
        Assert.Equal(new TextSelection(BaseOffset: 11, ExtentOffset: 15), controller.Selection);

        gesture.Down(textFieldStart + new Offset(210.0, 9.0));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        // Clicking again selects the paragraph.
        Assert.Equal(
            new TextSelection(BaseOffset: 0, ExtentOffset: platformSelectsByLine ? 19 : 20),
            controller.Selection);

        gesture.Down(textFieldStart + new Offset(210.0, 9.0));
        tester.Pump();
        gesture.Up();
        tester.Pump(TimeSpan.FromMilliseconds(50));
        // Clicking again moves the caret to the tapped position.
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(13, controller.Selection.BaseOffset);

        gesture.Down(textFieldStart + new Offset(210.0, 9.0));
        tester.Pump();
        gesture.Up();
        tester.Pump();
        // Clicking again selects the word.
        Assert.Equal(new TextSelection(BaseOffset: 11, ExtentOffset: 15), controller.Selection);

        gesture.Down(textFieldStart + new Offset(210.0, 9.0));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        // Clicking again selects the paragraph.
        Assert.Equal(
            new TextSelection(BaseOffset: 0, ExtentOffset: platformSelectsByLine ? 19 : 20),
            controller.Selection);
    }

    [Fact(DisplayName = "Triple tap/click Double click and triple click alternate on Windows")]
    public void TripleTapClickDoubleClickAndTripleClickAlternateOnWindows()
    {
        SetPlatform(TargetPlatform.Windows);
        FrameworkDartTester tester = Tester;
        const string testValueA = "Now is the time for\n"
            + "all good people\n"
            + "to come to the aid\n"
            + "of their country."; // 55 + 17 => 72
        TextEditingController controller = NewTextEditingController(text: testValueA);
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new TextField(controller: controller, maxLines: null)))));

        Offset textFieldStart = tester.GetTopLeft(Find.ByType<TextField>());

        // First click moves the cursor to the point of the click, not the edge of
        // the clicked word.
        TestGesture gesture = tester.StartGesture(
            textFieldStart + new Offset(210.0, 9.0),
            kind: PointerDeviceKind.Mouse);
        tester.Pump();
        gesture.Up();
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(13, controller.Selection.BaseOffset);

        // Second click selects the word.
        gesture.Down(textFieldStart + new Offset(210.0, 9.0));
        tester.Pump();
        gesture.Up();
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 11, ExtentOffset: 15), controller.Selection);

        // Triple click selects the paragraph.
        gesture.Down(textFieldStart + new Offset(210.0, 9.0));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 20), controller.Selection);

        // Clicking again selects the word.
        gesture.Down(textFieldStart + new Offset(210.0, 9.0));
        tester.Pump();
        gesture.Up();
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.Equal(new TextSelection(BaseOffset: 11, ExtentOffset: 15), controller.Selection);

        gesture.Down(textFieldStart + new Offset(210.0, 9.0));
        tester.Pump();
        gesture.Up();
        tester.Pump();
        // Clicking again selects the paragraph.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 20), controller.Selection);

        gesture.Down(textFieldStart + new Offset(210.0, 9.0));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        // Clicking again selects the word.
        Assert.Equal(new TextSelection(BaseOffset: 11, ExtentOffset: 15), controller.Selection);

        gesture.Down(textFieldStart + new Offset(210.0, 9.0));
        tester.Pump();
        gesture.Up();
        tester.Pump(TimeSpan.FromMilliseconds(50));
        // Clicking again selects the paragraph.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 20), controller.Selection);

        gesture.Down(textFieldStart + new Offset(210.0, 9.0));
        tester.Pump();
        gesture.Up();
        tester.Pump();
        // Clicking again selects the word.
        Assert.Equal(new TextSelection(BaseOffset: 11, ExtentOffset: 15), controller.Selection);

        gesture.Down(textFieldStart + new Offset(210.0, 9.0));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        // Clicking again selects the paragraph.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 20), controller.Selection);
    }

    [Theory(DisplayName = "double tap on top of cursor also selects word")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    public void DoubleTapOnTopOfCursorAlsoSelectsWord(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextField(controller: controller)))));

        // Tap to put the cursor after the "w".
        const int index = 3;
        tester.TapAt(TextOffsetToPosition(tester, index));
        tester.Pump(TimeSpan.FromMilliseconds(500));
        Assert.Equal(TextSelection.Collapsed(offset: index), controller.Selection);

        // Double tap on the same location.
        tester.TapAt(TextOffsetToPosition(tester, index));
        tester.Pump(TimeSpan.FromMilliseconds(50));

        // First tap doesn't change the selection
        Assert.Equal(TextSelection.Collapsed(offset: index), controller.Selection);

        // Second tap selects the word around the cursor.
        tester.TapAt(TextOffsetToPosition(tester, index));
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), controller.Selection);

        // The toolbar shows up.
        ExpectMaterialToolbarForPartialSelection();
    }

    [Fact(DisplayName = "double double tap just shows the selection menu")]
    public void DoubleDoubleTapJustShowsTheSelectionMenu()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextField(controller: controller)))));

        // Double tap on the same location shows the selection menu.
        tester.TapAt(TextOffsetToPosition(tester, 0));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        tester.TapAt(TextOffsetToPosition(tester, 0));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Paste"));

        // Double tap again keeps the selection menu visible.
        tester.TapAt(TextOffsetToPosition(tester, 0));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        tester.TapAt(TextOffsetToPosition(tester, 0));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Paste"));
    }

    [Fact(DisplayName = "double long press just shows the selection menu")]
    public void DoubleLongPressJustShowsTheSelectionMenu()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextField(controller: controller)))));

        // Long press shows the selection menu.
        tester.LongPressAt(TextOffsetToPosition(tester, 0));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Paste"));

        // Long press again keeps the selection menu visible.
        tester.LongPressAt(TextOffsetToPosition(tester, 0));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Paste"));
    }

    [Fact(DisplayName = "A single tap hides the selection menu")]
    public void ASingleTapHidesTheSelectionMenu()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextField(controller: controller)))));

        // Long press shows the selection menu.
        tester.LongPress(Find.ByType<TextField>());
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Paste"));

        // Tap hides the selection menu.
        tester.Tap(Find.ByType<TextField>());
        tester.Pump();
        Finds.Nothing(Find.Text("Paste"));
    }

    [Theory(DisplayName = "Drag selection hides the selection menu")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void DragSelectionHidesTheSelectionMenu(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "blah1 blah2");
        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField(controller: controller))));

        // Initially, the menu is not shown and there is no selection.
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

        // The toolbar is shown.
        Finds.OneWidget(Find.Text("Paste"));

        // Drag the mouse to the first word.
        TestGesture gesture2 = tester.StartGesture(midBlah1, kind: PointerDeviceKind.Mouse);
        tester.Pump();
        gesture2.MoveTo(midBlah2);
        tester.Pump();
        gesture2.Up();
        tester.PumpAndSettle();

        // The toolbar is hidden.
        Finds.Nothing(Find.Text("Paste"));
    }

    [Fact(DisplayName = "Long press on an autofocused field shows the selection menu")]
    public void LongPressOnAnAutofocusedFieldShowsTheSelectionMenu()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new TextField(autofocus: true, controller: controller)))));
        // This extra pump allows the selection set by autofocus to propagate to
        // the RenderEditable.
        tester.Pump();

        // Long press shows the selection menu.
        Finds.Nothing(Find.Text("Paste"));
        tester.LongPress(Find.ByType<TextField>());
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Paste"));
    }

    [Theory(DisplayName = "double tap hold selects word")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void DoubleTapHoldSelectsWord(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextField(controller: controller)))));

        Offset textfieldStart = tester.GetTopLeft(Find.ByType<TextField>());

        tester.TapAt(textfieldStart + new Offset(150.0, 9.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        TestGesture gesture = tester.StartGesture(
            textfieldStart + new Offset(150.0, 9.0),
            kind: PointerDeviceKind.Touch);
        // Hold the press.
        tester.PumpAndSettle();

        Assert.Equal(new TextSelection(BaseOffset: 8, ExtentOffset: 12), controller.Selection);

        // The toolbar shows up.
        ExpectCupertinoToolbarForPartialSelection();

        gesture.Up();
        tester.Pump();

        // Still selected.
        Assert.Equal(new TextSelection(BaseOffset: 8, ExtentOffset: 12), controller.Selection);

        // The toolbar is still showing.
        ExpectCupertinoToolbarForPartialSelection();
    }

    [Theory(DisplayName = "tap after a double tap select is not affected")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void TapAfterADoubleTapSelectIsNotAffected(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        // On iOS/iPadOS, during a tap we select the edge of the word closest to the tap.
        // On macOS, we select the precise position of the tap.
        bool isTargetPlatformMobile = PlatformDefaults.TargetPlatform == TargetPlatform.IOS;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextField(controller: controller)))));

        Offset pPos = TextOffsetToPosition(tester, 9); // Index of 'P|eel'.
        Offset ePos = TextOffsetToPosition(tester, 6); // Index of 'Atwate|r'

        tester.TapAt(pPos);
        tester.Pump(TimeSpan.FromMilliseconds(50));
        // First tap moved the cursor.
        Assert.Equal(
            isTargetPlatformMobile
                ? TextSelection.Collapsed(offset: 12, affinity: TextAffinity.Upstream)
                : TextSelection.Collapsed(offset: 9),
            controller.Selection);
        tester.TapAt(pPos);
        tester.Pump(TimeSpan.FromMilliseconds(500));

        tester.TapAt(ePos);
        tester.Pump();

        // Plain collapsed selection at the edge of first word on iOS. In iOS 12,
        // the first tap after a double tap ends up putting the cursor at where
        // you tapped instead of the edge like every other single tap. This is
        // likely a bug in iOS 12 and not present in other versions.
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(isTargetPlatformMobile ? 7 : 6, controller.Selection.BaseOffset);

        // No toolbar.
        ExpectNoCupertinoToolbar();
    }

    [Theory(
        DisplayName = "long press moves cursor to the exact long press position and shows toolbar when the "
            + "field is focused")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void LongPressMovesCursorToTheExactLongPressPositionAndShowsToolbarWhenTheFieldIsFocused(
        TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new TextField(autofocus: true, controller: controller)))));

        // This extra pump allows the selection set by autofocus to propagate to
        // the RenderEditable.
        tester.Pump();

        Offset textfieldStart = tester.GetTopLeft(Find.ByType<TextField>());

        tester.LongPressAt(textfieldStart + new Offset(50.0, 9.0));
        tester.PumpAndSettle();

        // Collapsed cursor for iOS long press.
        Assert.Equal(TextSelection.Collapsed(offset: 3), controller.Selection);

        ExpectCupertinoToolbarForCollapsedSelection();
    }

    [Theory(
        DisplayName = "long press that starts on an unfocused TextField selects the word at the exact long "
            + "press position and shows toolbar")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void LongPressThatStartsOnAnUnfocusedTextFieldSelectsTheWordAtTheExactLongPressPositionAndShowsToolbar(
        TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextField(controller: controller)))));

        Offset textfieldStart = tester.GetTopLeft(Find.ByType<TextField>());

        tester.LongPressAt(textfieldStart + new Offset(50.0, 9.0));
        tester.PumpAndSettle();

        // Collapsed cursor for iOS long press.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), controller.Selection);

        // The toolbar shows up.
        ExpectCupertinoToolbarForPartialSelection();
    }

    [Theory(DisplayName = "long press selects word and shows toolbar")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    public void LongPressSelectsWordAndShowsToolbar(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextField(controller: controller)))));

        Offset textfieldStart = tester.GetTopLeft(Find.ByType<TextField>());

        tester.LongPressAt(textfieldStart + new Offset(50.0, 9.0));
        tester.PumpAndSettle();

        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), controller.Selection);

        // The toolbar shows up.
        ExpectMaterialToolbarForPartialSelection();
    }

    [Theory(DisplayName = "long press tap cannot initiate a double tap")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void LongPressTapCannotInitiateADoubleTap(TargetPlatform platform)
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

        Offset ePos = TextOffsetToPosition(tester, 6); // Index of 'Atwate|r'

        tester.LongPressAt(ePos);
        tester.PumpAndSettle(TimeSpan.FromMilliseconds(50));

        // Tap slightly behind the previous tap to avoid tapping the context menu
        // on desktop.
        bool isTargetPlatformMobile = PlatformDefaults.TargetPlatform == TargetPlatform.IOS;
        Offset secondTapPos = isTargetPlatformMobile ? ePos : ePos + new Offset(-1.0, 0.0);
        tester.TapAt(secondTapPos);
        tester.Pump();

        // The cursor does not move and the toolbar is toggled.
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(6, controller.Selection.BaseOffset);

        // The toolbar from the long press is now dismissed by the second tap.
        ExpectNoCupertinoToolbar();
    }
}
