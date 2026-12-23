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
public sealed class TextFieldHandlesDartParityTests : TextFieldDartTestBase
{
    [Fact(DisplayName = "Entering text hides selection handle caret")]
    public void EnteringTextHidesSelectionHandleCaret()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(OverlayWith(child: new TextField(controller: controller)));

        const string testValue = "abcdefghi";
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
        Assert.True(controller.Selection.IsCollapsed);
        Finds.NWidgets(fadeFinder, 1);
        handle = tester.Widget<FadeTransition>(fadeFinder.At(0));
        Assert.Equal(1.0, handle.Opacity.Value);

        // Enter more text.
        const string testValueAddition = "jklmni";
        tester.EnterText(Find.ByType<TextField>(), testValueAddition);
        Assert.Equal(testValueAddition, controller.Value.Text);
        SkipPastScrollingAnimation(tester);

        // Handle not shown.
        Assert.True(controller.Selection.IsCollapsed);
        handle = tester.Widget<FadeTransition>(fadeFinder.At(0));
        Assert.Equal(0.0, handle.Opacity.Value);
    }

    [Fact(DisplayName = "Can drag handles to change selection on iOS")]
    public void CanDragHandlesToChangeSelectionOnIOS()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(
            OverlayWith(child: new TextField(dragStartBehavior: DragStartBehavior.Down, controller: controller)));

        const string testValue = "abc def ghi";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        SkipPastScrollingAnimation(tester);

        // Double tap the 'e' to select 'def'.
        Offset ePos = TextOffsetToPosition(tester, testValue.IndexOf("e", StringComparison.Ordinal));
        // The first tap.
        TestGesture gesture = tester.StartGesture(ePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.Up();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200)); // skip past the frame where the opacity is zero

        // The second tap.
        gesture.Down(ePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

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
        Offset newHandlePos = TextOffsetToPosition(tester, testValue.Length);
        gesture = tester.StartGesture(handlePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(newHandlePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.Equal(4, controller.Selection.BaseOffset);
        Assert.Equal(11, controller.Selection.ExtentOffset);

        // Drag the left handle 2 letters to the left. The Cupertino start handle
        // sits above the line with its anchor at the line's bottom edge, so grab
        // just inside its bottom-left corner.
        handlePos = endpoints[0].Point + new Offset(-1.0, -1.0);
        newHandlePos = TextOffsetToPosition(tester, 2);
        gesture = tester.StartGesture(handlePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(newHandlePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        // On iOS, dragging the base handle makes it the extent.
        Assert.Equal(11, controller.Selection.BaseOffset);
        Assert.Equal(2, controller.Selection.ExtentOffset);

        // Drag the left handle 2 letters to the left again.
        endpoints = Globalize(renderEditable.GetEndpointsForSelection(controller.Selection), renderEditable);
        handlePos = endpoints[0].Point + new Offset(-1.0, -1.0);
        newHandlePos = TextOffsetToPosition(tester, 0);
        gesture = tester.StartGesture(handlePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(newHandlePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        // The left handle was already the extent, and it remains so.
        Assert.Equal(11, controller.Selection.BaseOffset);
        Assert.Equal(0, controller.Selection.ExtentOffset);
    }

    [Theory(DisplayName = "Can drag handles to change selection on Android and Fuchsia")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    public void CanDragHandlesToChangeSelectionOnAndroidAndFuchsia(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(
            OverlayWith(child: new TextField(dragStartBehavior: DragStartBehavior.Down, controller: controller)));

        const string testValue = "abc def ghi";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        SkipPastScrollingAnimation(tester);

        // Long press the 'e' to select 'def'.
        Offset ePos = TextOffsetToPosition(tester, testValue.IndexOf("e", StringComparison.Ordinal));
        TestGesture gesture = tester.StartGesture(ePos, kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromSeconds(2));
        gesture.Up();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200)); // skip past the frame where the opacity is zero

        TextSelection selection = controller.Selection;
        Assert.Equal(4, selection.BaseOffset);
        Assert.Equal(7, selection.ExtentOffset);

        // On Fuchsia the desktop-style toolbar shown by the long press covers the
        // handles; hide it so the drags below reach them.
        tester.State<EditableText.EditableTextState>(Find.ByType<EditableText>()).HideToolbar(false);
        tester.Pump();

        RenderEditable renderEditable = FindRenderEditable(tester);
        List<TextSelectionPoint> endpoints = Globalize(
            renderEditable.GetEndpointsForSelection(selection),
            renderEditable);
        Assert.Equal(2, endpoints.Count);

        // Drag the right handle 2 letters to the right.
        // We use a small offset because the endpoint is on the very corner
        // of the handle.
        Offset handlePos = endpoints[1].Point + new Offset(1.0, 1.0);
        Offset newHandlePos = TextOffsetToPosition(tester, testValue.Length);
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
        newHandlePos = TextOffsetToPosition(tester, 2);
        gesture = tester.StartGesture(handlePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(newHandlePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
                Assert.Equal(11, controller.Selection.BaseOffset);
                Assert.Equal(2, controller.Selection.ExtentOffset);
                break;
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
                Assert.Equal(2, controller.Selection.BaseOffset);
                Assert.Equal(11, controller.Selection.ExtentOffset);
                break;
        }

        // Drag the left handle 2 letters to the left again.
        endpoints = Globalize(renderEditable.GetEndpointsForSelection(controller.Selection), renderEditable);
        handlePos = endpoints[0].Point + new Offset(-1.0, 1.0);
        newHandlePos = TextOffsetToPosition(tester, 0);
        gesture = tester.StartGesture(handlePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(newHandlePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
                // The left handle was already the extent, and it remains so.
                Assert.Equal(11, controller.Selection.BaseOffset);
                Assert.Equal(0, controller.Selection.ExtentOffset);
                break;
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
                Assert.Equal(0, controller.Selection.BaseOffset);
                Assert.Equal(11, controller.Selection.ExtentOffset);
                break;
        }
    }

    [Theory(DisplayName = "Desktop platforms do not show selection handles by default")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void DesktopPlatformsDoNotShowSelectionHandlesByDefault(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(
            OverlayWith(child: new TextField(dragStartBehavior: DragStartBehavior.Down, controller: controller)));

        const string testValue = "abc def ghi";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        SkipPastScrollingAnimation(tester);

        // Double tap the 'e' to select 'def'.
        Offset ePos = TextOffsetToPosition(tester, testValue.IndexOf("e", StringComparison.Ordinal));
        TestGesture gesture = tester.StartGesture(ePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.Up();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200));
        gesture.Down(ePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.Equal(4, controller.Selection.BaseOffset);
        Assert.Equal(7, controller.Selection.ExtentOffset);
        Finds.Nothing(
            Find.Descendant(
                of: Find.ByWidgetPredicate(w => w.GetType().Name == "SelectionHandleOverlay"),
                matching: Find.ByType<CustomPaint>()));
    }

    [Fact(DisplayName = "assertion error is not thrown when attempting to drag both selection handles")]
    public void AssertionErrorIsNotThrownWhenAttemptingToDragBothSelectionHandles()
    {
        SetPlatform(TargetPlatform.Android);
        FrameworkDartTester tester = Tester;
        // Regression test for https://github.com/flutter/flutter/issues/168578.
        var controller = new TextEditingController(text: "abc def ghi");
        AddTearDown(controller.Dispose);

        tester.PumpWidget(
            OverlayWith(
                child: new Center(
                    child: new TextField(
                        dragStartBehavior: DragStartBehavior.Down,
                        controller: controller,
                        style: new TextStyle(FontSize: 10.0)))));

        // Double tap on 'e' to select 'def'.
        Offset ePos = TextOffsetToPosition(tester, 5);
        tester.TapAt(ePos);
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(5, controller.Selection.BaseOffset);
        tester.TapAt(ePos);
        tester.PumpAndSettle();
        Assert.Equal(4, controller.Selection.BaseOffset);
        Assert.Equal(7, controller.Selection.ExtentOffset);

        RenderEditable renderEditable = FindRenderEditable(tester);
        List<TextSelectionPoint> endpoints = Globalize(
            renderEditable.GetEndpointsForSelection(controller.Selection),
            renderEditable);
        Assert.Equal(2, endpoints.Count);

        // Drag the end handle to 'g'.
        Offset endHandlePos = endpoints[1].Point + new Offset(1.0, 1.0);
        Offset newHandlePos = TextOffsetToPosition(tester, 9); // Position of 'g'.
        TestGesture endHandleGesture = tester.StartGesture(endHandlePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        endHandleGesture.MoveTo(newHandlePos);
        tester.Pump();
        Assert.Equal(4, controller.Selection.BaseOffset);
        Assert.Equal(9, controller.Selection.ExtentOffset);

        // Attempt to drag the start handle to the start of the text.
        Offset startHandlePos = endpoints[0].Point + new Offset(1.0, 1.0);
        newHandlePos = TextOffsetToPosition(tester, 0);
        TestGesture startHandleGesture = tester.StartGesture(startHandlePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        startHandleGesture.MoveTo(newHandlePos);
        tester.Pump();
        startHandleGesture.Up();
        tester.Pump();

        // Drag the end handle to the end of the text after releasing the start handle.
        newHandlePos = TextOffsetToPosition(tester, 11); // Position of 'i'.
        tester.Pump();
        endHandleGesture.MoveTo(newHandlePos);
        tester.Pump();
        endHandleGesture.Up();
        tester.Pump();

        Assert.Null(tester.TakeException());
        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(11, controller.Selection.ExtentOffset);
    }

    [Fact(DisplayName = "Can only drag one selection handle at a time on iOS")]
    public void CanOnlyDragOneSelectionHandleAtATimeOnIOS()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        var controller = new TextEditingController(text: "abc def ghi");
        AddTearDown(controller.Dispose);

        tester.PumpWidget(
            OverlayWith(
                child: new Center(
                    child: new TextField(
                        dragStartBehavior: DragStartBehavior.Down,
                        controller: controller,
                        style: new TextStyle(FontSize: 10.0)))));

        // Double tap on 'e' to select 'def'.
        Offset ePos = TextOffsetToPosition(tester, 5);
        tester.TapAt(ePos);
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(7, controller.Selection.BaseOffset);
        tester.TapAt(ePos);
        tester.PumpAndSettle();
        Assert.Equal(4, controller.Selection.BaseOffset);
        Assert.Equal(7, controller.Selection.ExtentOffset);

        RenderEditable renderEditable = FindRenderEditable(tester);
        List<TextSelectionPoint> endpoints = Globalize(
            renderEditable.GetEndpointsForSelection(controller.Selection),
            renderEditable);
        Assert.Equal(2, endpoints.Count);

        // Drag the end handle to the end of the text.
        Offset endHandlePos = endpoints[1].Point;
        Offset newHandlePos = TextOffsetToPosition(tester, 11); // Position of 'i'.
        TestGesture endHandleGesture = tester.StartGesture(endHandlePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        endHandleGesture.MoveTo(newHandlePos);
        tester.Pump();
        Assert.Equal(4, controller.Selection.BaseOffset);
        Assert.Equal(11, controller.Selection.ExtentOffset);

        // Attempt to drag the start handle to the start of the text.
        Offset startHandlePos = endpoints[0].Point;
        newHandlePos = TextOffsetToPosition(tester, 0);
        TestGesture startHandleGesture = tester.StartGesture(startHandlePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        startHandleGesture.MoveTo(newHandlePos);
        tester.Pump();
        startHandleGesture.Up();
        endHandleGesture.Up();
        tester.Pump();

        // The start handle does not cause the selection to change.
        Assert.Equal(4, controller.Selection.BaseOffset);
        Assert.Equal(11, controller.Selection.ExtentOffset);
    }

    [Fact(DisplayName = "Can drag both selection handles at a time on Android")]
    public void CanDragBothSelectionHandlesAtATimeOnAndroid()
    {
        SetPlatform(TargetPlatform.Android);
        FrameworkDartTester tester = Tester;
        var controller = new TextEditingController(text: "abc def ghi");
        AddTearDown(controller.Dispose);

        tester.PumpWidget(
            OverlayWith(
                child: new Center(
                    child: new TextField(
                        dragStartBehavior: DragStartBehavior.Down,
                        controller: controller,
                        style: new TextStyle(FontSize: 10.0)))));

        // Double tap on 'e' to select 'def'.
        Offset ePos = TextOffsetToPosition(tester, 5);
        tester.TapAt(ePos);
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(5, controller.Selection.BaseOffset);
        tester.TapAt(ePos);
        tester.PumpAndSettle();
        Assert.Equal(4, controller.Selection.BaseOffset);
        Assert.Equal(7, controller.Selection.ExtentOffset);

        RenderEditable renderEditable = FindRenderEditable(tester);
        List<TextSelectionPoint> endpoints = Globalize(
            renderEditable.GetEndpointsForSelection(controller.Selection),
            renderEditable);
        Assert.Equal(2, endpoints.Count);

        // Drag the end handle to the end of the text.
        Offset endHandlePos = endpoints[1].Point + new Offset(1.0, 1.0);
        Offset newHandlePos = TextOffsetToPosition(tester, 11); // Position of 'i'.
        TestGesture endHandleGesture = tester.StartGesture(endHandlePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        endHandleGesture.MoveTo(newHandlePos);
        tester.Pump();
        Assert.Equal(4, controller.Selection.BaseOffset);
        Assert.Equal(11, controller.Selection.ExtentOffset);

        // Attempt to drag the start handle to the start of the text.
        Offset startHandlePos = endpoints[0].Point + new Offset(1.0, 1.0);
        newHandlePos = TextOffsetToPosition(tester, 0);
        TestGesture startHandleGesture = tester.StartGesture(startHandlePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        startHandleGesture.MoveTo(newHandlePos);
        tester.Pump();
        startHandleGesture.Up();
        endHandleGesture.Up();
        tester.Pump();

        // Moving the start handle changes the selection.
        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(11, controller.Selection.ExtentOffset);
    }

    [Fact(DisplayName = "Can drag the left handle while the right handle remains off-screen")]
    public void CanDragTheLeftHandleWhileTheRightHandleRemainsOffScreen()
    {
        FrameworkDartTester tester = Tester;
        // Text is longer than textfield width.
        const string testValue = "aaaaaaaaaaaaaaaaaaaaaaaaaaa bbbbbbbbbbbbbbbbbbbbbbbbbbb";
        TextEditingController controller = NewTextEditingController(text: testValue);
        var scrollController = new ScrollController();
        AddTearDown(scrollController.Dispose);

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new MediaQuery(
                        data: new MediaQueryData(Size: new Size(800.0, 600.0)),
                        child: new TextField(
                            dragStartBehavior: DragStartBehavior.Down,
                            controller: controller,
                            scrollController: scrollController)))));

        // Double tap 'b' to show handles.
        Offset bPos = TextOffsetToPosition(tester, testValue.IndexOf("b", StringComparison.Ordinal));
        tester.TapAt(bPos);
        tester.Pump(GestureConstants.DoubleTapTimeout / 2);
        tester.TapAt(bPos);
        tester.PumpAndSettle();

        TextSelection selection = controller.Selection;
        Assert.Equal(28, selection.BaseOffset);
        Assert.Equal(testValue.Length, selection.ExtentOffset);

        // Move to the left edge.
        scrollController.JumpTo(0);
        tester.PumpAndSettle();

        RenderEditable renderEditable = FindRenderEditable(tester);
        List<TextSelectionPoint> endpoints = Globalize(
            renderEditable.GetEndpointsForSelection(selection),
            renderEditable);
        Assert.Equal(2, endpoints.Count);

        // Left handle should appear between textfield's left and right position.
        Offset textFieldLeftPosition = tester.GetTopLeft(Find.ByType<TextField>());
        Assert.True(endpoints[0].Point.Dx - textFieldLeftPosition.Dx > 0);
        Offset textFieldRightPosition = tester.GetTopRight(Find.ByType<TextField>());
        Assert.True(textFieldRightPosition.Dx - endpoints[0].Point.Dx > 0);
        // Right handle should remain off-screen.
        Assert.True(endpoints[1].Point.Dx - textFieldRightPosition.Dx > 0);

        // Drag the left handle to the right by 25 offset.
        const int toOffset = 25;
        double beforeScrollOffset = scrollController.Offset;
        Offset handlePos = endpoints[0].Point + new Offset(-1.0, 1.0);
        Offset newHandlePos = TextOffsetToPosition(tester, toOffset);
        TestGesture gesture = tester.StartGesture(handlePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(newHandlePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
                // On Apple platforms, dragging the base handle makes it the extent.
                Assert.Equal(testValue.Length, controller.Selection.BaseOffset);
                Assert.Equal(toOffset, controller.Selection.ExtentOffset);
                break;
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
                Assert.Equal(toOffset, controller.Selection.BaseOffset);
                Assert.Equal(testValue.Length, controller.Selection.ExtentOffset);
                break;
        }

        // The scroll area of text field should not move.
        Assert.Equal(beforeScrollOffset, scrollController.Offset);
    }

    [Fact(DisplayName = "Can drag the right handle while the left handle remains off-screen")]
    public void CanDragTheRightHandleWhileTheLeftHandleRemainsOffScreen()
    {
        FrameworkDartTester tester = Tester;
        // Text is longer than textfield width.
        const string testValue = "aaaaaaaaaaaaaaaaaaaaaaaaaaa bbbbbbbbbbbbbbbbbbbbbbbbbbb";
        TextEditingController controller = NewTextEditingController(text: testValue);
        var scrollController = new ScrollController();
        AddTearDown(scrollController.Dispose);

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new MediaQuery(
                        data: new MediaQueryData(Size: new Size(800.0, 600.0)),
                        child: new TextField(
                            dragStartBehavior: DragStartBehavior.Down,
                            controller: controller,
                            scrollController: scrollController)))));

        // Double tap 'a' to show handles.
        Offset aPos = TextOffsetToPosition(tester, testValue.IndexOf("a", StringComparison.Ordinal));
        tester.TapAt(aPos);
        tester.Pump(GestureConstants.DoubleTapTimeout / 2);
        tester.TapAt(aPos);
        tester.PumpAndSettle();

        TextSelection selection = controller.Selection;
        Assert.Equal(0, selection.BaseOffset);
        Assert.Equal(27, selection.ExtentOffset);

        // Move to the right edge.
        scrollController.JumpTo(800);
        tester.PumpAndSettle();

        RenderEditable renderEditable = FindRenderEditable(tester);
        List<TextSelectionPoint> endpoints = Globalize(
            renderEditable.GetEndpointsForSelection(selection),
            renderEditable);
        Assert.Equal(2, endpoints.Count);

        // Right handle should appear between textfield's left and right position.
        Offset textFieldLeftPosition = tester.GetTopLeft(Find.ByType<TextField>());
        Assert.True(endpoints[1].Point.Dx - textFieldLeftPosition.Dx > 0);
        Offset textFieldRightPosition = tester.GetTopRight(Find.ByType<TextField>());
        Assert.True(textFieldRightPosition.Dx - endpoints[1].Point.Dx > 0);
        // Left handle should remain off-screen.
        Assert.True(endpoints[0].Point.Dx < 0);

        // Drag the right handle to the left by 50 offset.
        const int toOffset = 50;
        double beforeScrollOffset = scrollController.Offset;
        Offset handlePos = endpoints[1].Point + new Offset(1.0, 1.0);
        Offset newHandlePos = TextOffsetToPosition(tester, toOffset);
        TestGesture gesture = tester.StartGesture(handlePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(newHandlePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(toOffset, controller.Selection.ExtentOffset);

        // The scroll area of text field should not move.
        Assert.Equal(beforeScrollOffset, scrollController.Offset);
    }

    [Fact(DisplayName = "Drag handles trigger feedback")]
    public void DragHandlesTriggerFeedback()
    {
        FrameworkDartTester tester = Tester;
        var feedback = new FeedbackTester();
        AddTearDown(feedback.Dispose);
        TextEditingController controller = NewTextEditingController();
        tester.PumpWidget(
            OverlayWith(child: new TextField(dragStartBehavior: DragStartBehavior.Down, controller: controller)));

        const string testValue = "abc def ghi";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        Assert.Equal(0, feedback.HapticCount);
        SkipPastScrollingAnimation(tester);

        // Long press the 'e' to select 'def'.
        Offset ePos = TextOffsetToPosition(tester, testValue.IndexOf("e", StringComparison.Ordinal));
        TestGesture gesture = tester.StartGesture(ePos, kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromSeconds(2));
        gesture.Up();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200)); // skip past the frame where the opacity is zero

        TextSelection selection = controller.Selection;
        Assert.Equal(4, selection.BaseOffset);
        Assert.Equal(7, selection.ExtentOffset);
        Assert.Equal(1, feedback.HapticCount);

        RenderEditable renderEditable = FindRenderEditable(tester);
        List<TextSelectionPoint> endpoints = Globalize(
            renderEditable.GetEndpointsForSelection(selection),
            renderEditable);
        Assert.Equal(2, endpoints.Count);

        // Drag the right handle 2 letters to the right.
        // Use a small offset because the endpoint is on the very corner
        // of the handle.
        Offset handlePos = endpoints[1].Point + new Offset(1.0, 1.0);
        Offset newHandlePos = TextOffsetToPosition(tester, testValue.Length);
        gesture = tester.StartGesture(handlePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(newHandlePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.Equal(4, controller.Selection.BaseOffset);
        Assert.Equal(11, controller.Selection.ExtentOffset);
        Assert.Equal(2, feedback.HapticCount);
    }

    [Fact(DisplayName = "Dragging a collapsed handle should trigger feedback.")]
    public void DraggingACollapsedHandleShouldTriggerFeedback()
    {
        FrameworkDartTester tester = Tester;
        var feedback = new FeedbackTester();
        AddTearDown(feedback.Dispose);
        TextEditingController controller = NewTextEditingController();
        tester.PumpWidget(
            OverlayWith(child: new TextField(dragStartBehavior: DragStartBehavior.Down, controller: controller)));

        const string testValue = "abc def ghi";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        Assert.Equal(0, feedback.HapticCount);
        SkipPastScrollingAnimation(tester);

        // Tap the 'e' to bring up a collapsed handle.
        Offset ePos = TextOffsetToPosition(tester, testValue.IndexOf("e", StringComparison.Ordinal));
        TestGesture gesture = tester.StartGesture(ePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.Up();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200)); // skip past the frame where the opacity is zero

        TextSelection selection = controller.Selection;
        Assert.Equal(5, selection.BaseOffset);
        Assert.Equal(5, selection.ExtentOffset);
        Assert.Equal(0, feedback.HapticCount);

        RenderEditable renderEditable = FindRenderEditable(tester);
        List<TextSelectionPoint> endpoints = Globalize(
            renderEditable.GetEndpointsForSelection(selection),
            renderEditable);
        Assert.Equal(1, endpoints.Count);

        // Drag the right handle 3 letters to the right.
        // Use a small offset because the endpoint is on the very corner
        // of the handle.
        Offset handlePos = endpoints[0].Point + new Offset(1.0, 1.0);
        Offset newHandlePos = TextOffsetToPosition(tester, testValue.IndexOf("g", StringComparison.Ordinal));
        gesture = tester.StartGesture(handlePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(newHandlePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.Equal(8, controller.Selection.BaseOffset);
        Assert.Equal(8, controller.Selection.ExtentOffset);
        Assert.Equal(1, feedback.HapticCount);
    }

    [Fact(DisplayName = "Cannot drag one handle past the other")]
    public void CannotDragOneHandlePastTheOther()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(
            OverlayWith(child: new TextField(dragStartBehavior: DragStartBehavior.Down, controller: controller)));

        const string testValue = "abc def ghi";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        SkipPastScrollingAnimation(tester);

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

    [Fact(
        DisplayName = "Dragging between multiple lines keeps the contact point at the same place on the "
            + "handle on Android")]
    public void DraggingBetweenMultipleLinesKeepsTheContactPointAtTheSamePlaceOnTheHandleOnAndroid()
    {
        SetPlatform(TargetPlatform.Android);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(
            // 11 first line, 19 second line, 17 third line = length 49
            text: "a big house\njumped over a mouse\nOne more line yay");

        tester.PumpWidget(
            OverlayWith(
                child: new TextField(
                    dragStartBehavior: DragStartBehavior.Down,
                    controller: controller,
                    maxLines: 3,
                    minLines: 3)));

        // Double tap to select 'over'.
        Offset pos = TextOffsetToPosition(tester, controller.Text.IndexOf("v", StringComparison.Ordinal));
        // The first tap.
        TestGesture gesture = tester.StartGesture(pos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.Up();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200)); // skip past the frame where the opacity is zero

        // The second tap.
        gesture.Down(pos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        TextSelection selection = controller.Selection;
        Assert.Equal(new TextSelection(BaseOffset: 19, ExtentOffset: 23), controller.Selection);

        RenderEditable renderEditable = FindRenderEditable(tester);
        List<TextSelectionPoint> endpoints = Globalize(
            renderEditable.GetEndpointsForSelection(selection),
            renderEditable);
        Assert.Equal(2, endpoints.Count);

        // Drag the right handle 4 letters to the right.
        // The adjustment moves the tap from the text position to the handle.
        var endHandleAdjustment = new Offset(1.0, 6.0);
        Offset handlePos = endpoints[1].Point + endHandleAdjustment;
        Offset newHandlePos = TextOffsetToPosition(tester, 27) + endHandleAdjustment;
        tester.Pump();
        gesture = tester.StartGesture(handlePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(newHandlePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.Equal(new TextSelection(BaseOffset: 19, ExtentOffset: 27), controller.Selection);

        // Drag the right handle 1 line down.
        endpoints = Globalize(renderEditable.GetEndpointsForSelection(controller.Selection), renderEditable);
        handlePos = endpoints[1].Point + endHandleAdjustment;
        var toNextLine = new Offset(0.0, FindRenderEditable(tester).PreferredLineHeight + 3.0);
        newHandlePos = handlePos + toNextLine;
        gesture = tester.StartGesture(handlePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(newHandlePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.Equal(new TextSelection(BaseOffset: 19, ExtentOffset: 47), controller.Selection);

        // Drag the right handle back up 1 line.
        endpoints = Globalize(renderEditable.GetEndpointsForSelection(controller.Selection), renderEditable);
        handlePos = endpoints[1].Point + endHandleAdjustment;
        newHandlePos = handlePos - toNextLine;
        gesture = tester.StartGesture(handlePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(newHandlePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.Equal(new TextSelection(BaseOffset: 19, ExtentOffset: 27), controller.Selection);

        // Drag the left handle 4 letters to the left.
        // The adjustment moves the tap from the text position to the handle.
        var startHandleAdjustment = new Offset(-1.0, 6.0);
        endpoints = Globalize(renderEditable.GetEndpointsForSelection(controller.Selection), renderEditable);
        handlePos = endpoints[0].Point + startHandleAdjustment;
        newHandlePos = TextOffsetToPosition(tester, 15) + startHandleAdjustment;
        gesture = tester.StartGesture(handlePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(newHandlePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.Equal(new TextSelection(BaseOffset: 15, ExtentOffset: 27), controller.Selection);

        // Drag the left handle 1 line up.
        endpoints = Globalize(renderEditable.GetEndpointsForSelection(controller.Selection), renderEditable);
        handlePos = endpoints[0].Point + startHandleAdjustment;
        newHandlePos = handlePos - toNextLine;
        gesture = tester.StartGesture(handlePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(newHandlePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.Equal(new TextSelection(BaseOffset: 3, ExtentOffset: 27), controller.Selection);

        // Drag the left handle 1 line back down.
        endpoints = Globalize(renderEditable.GetEndpointsForSelection(controller.Selection), renderEditable);
        handlePos = endpoints[0].Point + startHandleAdjustment;
        newHandlePos = handlePos + toNextLine;
        gesture = tester.StartGesture(handlePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(newHandlePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.Equal(new TextSelection(BaseOffset: 15, ExtentOffset: 27), controller.Selection);
    }

    [Fact(
        DisplayName = "Dragging between multiple lines keeps the contact point at the same place on the handle on iOS")]
    public void DraggingBetweenMultipleLinesKeepsTheContactPointAtTheSamePlaceOnTheHandleOnIOS()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(
            // 11 first line, 19 second line, 17 third line = length 49
            text: "a big house\njumped over a mouse\nOne more line yay");

        tester.PumpWidget(
            new Theme(
                data: new ThemeData(useMaterial3: false),
                child: OverlayWith(
                    child: new TextField(
                        dragStartBehavior: DragStartBehavior.Down,
                        controller: controller,
                        maxLines: 3,
                        minLines: 3))));

        // Double tap to select 'over'.
        Offset pos = TextOffsetToPosition(tester, controller.Text.IndexOf("v", StringComparison.Ordinal));
        // The first tap.
        TestGesture gesture = tester.StartGesture(pos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.Up();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200)); // skip past the frame where the opacity is zero

        // The second tap.
        gesture.Down(pos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        TextSelection selection = controller.Selection;
        Assert.Equal(new TextSelection(BaseOffset: 19, ExtentOffset: 23), controller.Selection);

        RenderEditable renderEditable = FindRenderEditable(tester);
        List<TextSelectionPoint> endpoints = Globalize(
            renderEditable.GetEndpointsForSelection(selection),
            renderEditable);
        Assert.Equal(2, endpoints.Count);

        // Drag the right handle 4 letters to the right.
        // The adjustment moves the tap from the text position to the handle.
        var endHandleAdjustment = new Offset(1.0, 6.0);
        Offset handlePos = endpoints[1].Point + endHandleAdjustment;
        Offset newHandlePos = TextOffsetToPosition(tester, 27) + endHandleAdjustment;
        tester.Pump();
        gesture = tester.StartGesture(handlePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(newHandlePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.Equal(new TextSelection(BaseOffset: 19, ExtentOffset: 27), controller.Selection);

        // Drag the right handle 1 line down.
        endpoints = Globalize(renderEditable.GetEndpointsForSelection(controller.Selection), renderEditable);
        handlePos = endpoints[1].Point + endHandleAdjustment;
        double lineHeight = FindRenderEditable(tester).PreferredLineHeight;
        var toNextLine = new Offset(0.0, lineHeight + 3.0);
        newHandlePos = handlePos + toNextLine;
        gesture = tester.StartGesture(handlePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(newHandlePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.Equal(new TextSelection(BaseOffset: 19, ExtentOffset: 47), controller.Selection);

        // Drag the right handle back up 1 line.
        endpoints = Globalize(renderEditable.GetEndpointsForSelection(controller.Selection), renderEditable);
        handlePos = endpoints[1].Point + endHandleAdjustment;
        newHandlePos = handlePos - toNextLine;
        gesture = tester.StartGesture(handlePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(newHandlePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.Equal(new TextSelection(BaseOffset: 19, ExtentOffset: 27), controller.Selection);

        // Drag the left handle 4 letters to the left.
        // The adjustment moves the tap from the text position to the handle.
        var startHandleAdjustment = new Offset(-1.0, -lineHeight + 6.0);
        endpoints = Globalize(renderEditable.GetEndpointsForSelection(controller.Selection), renderEditable);
        handlePos = endpoints[0].Point + startHandleAdjustment;
        newHandlePos = TextOffsetToPosition(tester, 15) + startHandleAdjustment;
        gesture = tester.StartGesture(handlePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(newHandlePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        // On Apple platforms, dragging the base handle makes it the extent.
        Assert.Equal(new TextSelection(BaseOffset: 27, ExtentOffset: 15), controller.Selection);

        // Drag the left handle 1 line up.
        endpoints = Globalize(renderEditable.GetEndpointsForSelection(controller.Selection), renderEditable);
        handlePos = endpoints[0].Point + startHandleAdjustment;
        // Move handle a sufficient global distance so it can be considered a drag
        // by the selection handle's [PanGestureRecognizer].
        newHandlePos = handlePos - (toNextLine * 2);
        gesture = tester.StartGesture(handlePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(newHandlePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.Equal(new TextSelection(BaseOffset: 27, ExtentOffset: 3), controller.Selection);

        // Drag the left handle 1 line back down.
        endpoints = Globalize(renderEditable.GetEndpointsForSelection(controller.Selection), renderEditable);
        handlePos = endpoints[0].Point + startHandleAdjustment;
        newHandlePos = handlePos + toNextLine;
        gesture = tester.StartGesture(handlePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        // Move handle up a small amount before dragging it down so the total global
        // distance travelled can be accepted by the selection handle's [PanGestureRecognizer] as a drag.
        // This way it can declare itself the winner before the [TapAndDragGestureRecognizer] that
        // is on the selection overlay.
        gesture.MoveTo(handlePos - toNextLine);
        tester.Pump();
        gesture.MoveTo(newHandlePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.Equal(new TextSelection(BaseOffset: 27, ExtentOffset: 15), controller.Selection);
    }

    [Theory(DisplayName = "dragging caret within a word doesn't affect composing region")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    public void DraggingCaretWithinAWordDoesntAffectComposingRegion(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        const string testValue = "abc def ghi";
        var controller = TextEditingController.FromValue(
            new TextEditingValue(
                text: testValue,
                selection: new TextSelection(BaseOffset: 4, ExtentOffset: 4, Affinity: TextAffinity.Upstream),
                composing: new TextRange(Start: 4, End: 7)));
        AddTearDown(controller.Dispose);
        tester.PumpWidget(
            OverlayWith(child: new TextField(dragStartBehavior: DragStartBehavior.Down, controller: controller)));

        tester.Pump();
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(4, controller.Selection.BaseOffset);
        Assert.Equal(4, controller.Value.Composing.Start);
        Assert.Equal(7, controller.Value.Composing.End);

        // Tap the caret to show the handle.
        Offset ePos = TextOffsetToPosition(tester, 4);
        tester.TapAt(ePos);
        tester.PumpAndSettle();

        TextSelection selection = controller.Selection;
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(4, selection.BaseOffset);
        Assert.Equal(4, controller.Value.Composing.Start);
        Assert.Equal(7, controller.Value.Composing.End);

        RenderEditable renderEditable = FindRenderEditable(tester);
        List<TextSelectionPoint> endpoints = Globalize(
            renderEditable.GetEndpointsForSelection(selection),
            renderEditable);
        Assert.Equal(1, endpoints.Count);

        // Drag the right handle 2 letters to the right.
        // We use a small offset because the endpoint is on the very corner
        // of the handle.
        Offset handlePos = endpoints[0].Point + new Offset(1.0, 1.0);
        Offset newHandlePos = TextOffsetToPosition(tester, 7);
        TestGesture gesture = tester.StartGesture(handlePos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(newHandlePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(7, controller.Selection.BaseOffset);
        Assert.Equal(4, controller.Value.Composing.Start);
        Assert.Equal(7, controller.Value.Composing.End);
    }

    [Fact(DisplayName = "Can drag handles to change selection in multiline")]
    public void CanDragHandlesToChangeSelectionInMultiline()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(
            new Theme(
                data: new ThemeData(useMaterial3: false),
                child: OverlayWith(
                    child: new TextField(
                        dragStartBehavior: DragStartBehavior.Down,
                        controller: controller,
                        style: new TextStyle(Color: MaterialColors.Black, FontSize: 34.0),
                        maxLines: 3))));

        string testValue = ThreeLines;
        const string cutValue = "First line of stuff";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        SkipPastScrollingAnimation(tester);

        // Check that the text spans multiple lines.
        Offset firstPos = TextOffsetToPosition(tester, testValue.IndexOf("First", StringComparison.Ordinal));
        Offset secondPos = TextOffsetToPosition(tester, testValue.IndexOf("Second", StringComparison.Ordinal));
        Offset thirdPos = TextOffsetToPosition(tester, testValue.IndexOf("Third", StringComparison.Ordinal));
        Offset middleStringPos = TextOffsetToPosition(tester, testValue.IndexOf("irst", StringComparison.Ordinal));
        Assert.True(firstPos.Dx < middleStringPos.Dx);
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

        Assert.Equal(new TextSelection(BaseOffset: 39, ExtentOffset: 44), controller.Selection);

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

        tester.Tap(Find.Text("Cut"));
        tester.Pump();
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(cutValue, controller.Text);
    }

    [Theory(DisplayName = "selection handles color respects Theme")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    public void SelectionHandlesColorRespectsTheme(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        // Regression test for https://github.com/flutter/flutter/issues/74890.
        var expectedSelectionHandleColor = Color.FromARGB(255, 10, 200, 255);

        var controller = new TextEditingController(text: "Some text.");
        AddTearDown(controller.Dispose);

        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(
                    textSelectionTheme: new TextSelectionThemeData(SelectionHandleColor: MaterialColors.Red)),
                home: new MaterialWidget(
                    child: new Theme(
                        data: new ThemeData(
                            textSelectionTheme: new TextSelectionThemeData(
                                SelectionHandleColor: expectedSelectionHandleColor)),
                        child: new TextField(controller: controller)))));

        tester.LongPressAt(TextOffsetToPosition(tester, 0));
        tester.PumpAndSettle();
        IEnumerable<RenderBox> boxes = tester.RenderObjectList<RenderBox>(
            Find.Descendant(
                of: Find.ByWidgetPredicate(w => w.GetType().Name == "SelectionHandleOverlay"),
                matching: Find.ByType<CustomPaint>()));
        Assert.Equal(2, boxes.Count());

        foreach (var box in boxes)
        {
            PaintAssert.Paints(box, PaintPattern.Paints.Path(color: expectedSelectionHandleColor));
        }
    }

    [Fact(DisplayName = "selection handles are rendered and not faded away")]
    public void SelectionHandlesAreRenderedAndNotFadedAway()
    {
        FrameworkDartTester tester = Tester;
        const string testText = "lorem ipsum";
        TextEditingController controller = NewTextEditingController(text: testText);

        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField(controller: controller))));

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

    [Theory(DisplayName = "iOS selection handles are rendered and not faded away")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void IOSSelectionHandlesAreRenderedAndNotFadedAway(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        const string testText = "lorem ipsum";
        TextEditingController controller = NewTextEditingController(text: testText);

        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField(controller: controller))));

        RenderEditable renderEditable = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>()).RenderEditableObject;

        tester.TapAt(new Offset(20, 10));
        renderEditable.SelectWord(cause: SelectionChangedCause.LongPress);
        tester.PumpAndSettle();

        List<FadeTransition> transitions = Find.ByType<FadeTransition>().Evaluate()
            .Select(e => e.Widget).Cast<FadeTransition>()
            .ToList();
        Assert.Equal(2, transitions.Count);
        FadeTransition left = transitions[0];
        FadeTransition right = transitions[1];

        Assert.Equal(1.0, left.Opacity.Value);
        Assert.Equal(1.0, right.Opacity.Value);
    }

    [Fact(DisplayName = "iPad Scribble selection change shows selection handles")]
    public void IPadScribbleSelectionChangeShowsSelectionHandles()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        const string testText = "lorem ipsum";
        TextEditingController controller = NewTextEditingController(text: testText);

        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField(controller: controller))));

        tester.ShowKeyboard(Find.ByType<EditableText>());
        tester.TestTextInput.StartScribbleInteraction();
        // Dart runs each test file in its own isolate; here the state would leak into other classes.
        tester.AddTearDown(tester.TestTextInput.FinishScribbleInteraction);
        tester.TestTextInput.UpdateEditingValue(
            new TextEditingValue(text: testText, selection: new TextSelection(BaseOffset: 2, ExtentOffset: 7)));
        tester.PumpAndSettle();

        List<FadeTransition> transitions = Find.ByType<FadeTransition>().Evaluate()
            .Select(e => e.Widget).Cast<FadeTransition>()
            .ToList();
        Assert.Equal(2, transitions.Count);
        FadeTransition left = transitions[0];
        FadeTransition right = transitions[1];

        Assert.Equal(1.0, left.Opacity.Value);
        Assert.Equal(1.0, right.Opacity.Value);
    }

    [Fact(DisplayName = "Tap shows handles but not toolbar")]
    public void TapShowsHandlesButNotToolbar()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "abc def ghi");

        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField(controller: controller))));

        // Tap to trigger the text field.
        tester.Tap(Find.ByType<TextField>());
        tester.Pump();

        EditableText.EditableTextState editableText = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.True(editableText.SelectionOverlay!.HandlesAreVisible);
        Assert.False(editableText.SelectionOverlay!.ToolbarIsVisible);
    }

    [Fact(DisplayName = "Tap in empty text field does not show handles nor toolbar")]
    public void TapInEmptyTextFieldDoesNotShowHandlesNorToolbar()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField(controller: controller))));

        // Tap to trigger the text field.
        tester.Tap(Find.ByType<TextField>());
        tester.Pump();

        EditableText.EditableTextState editableText = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.False(editableText.SelectionOverlay!.HandlesAreVisible);
        Assert.False(editableText.SelectionOverlay!.ToolbarIsVisible);
    }

    [Fact(DisplayName = "Long press shows handles and toolbar")]
    public void LongPressShowsHandlesAndToolbar()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "abc def ghi");

        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField(controller: controller))));

        // Long press to trigger the text field.
        tester.LongPress(Find.ByType<TextField>());
        tester.Pump();

        EditableText.EditableTextState editableText = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.True(editableText.SelectionOverlay!.HandlesAreVisible);
        Assert.True(editableText.SelectionOverlay!.ToolbarIsVisible);
    }

    [Fact(DisplayName = "Long press in empty text field shows handles and toolbar")]
    public void LongPressInEmptyTextFieldShowsHandlesAndToolbar()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField(controller: controller))));

        // Tap to trigger the text field.
        tester.LongPress(Find.ByType<TextField>());
        tester.Pump();

        EditableText.EditableTextState editableText = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.True(editableText.SelectionOverlay!.HandlesAreVisible);
        Assert.True(editableText.SelectionOverlay!.ToolbarIsVisible);
    }

    [Fact(DisplayName = "Double tap shows handles and toolbar")]
    public void DoubleTapShowsHandlesAndToolbar()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "abc def ghi");

        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField(controller: controller))));

        // Double tap to trigger the text field.
        tester.Tap(Find.ByType<TextField>());
        tester.Pump(TimeSpan.FromMilliseconds(50));
        tester.Tap(Find.ByType<TextField>());
        tester.Pump();

        EditableText.EditableTextState editableText = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.True(editableText.SelectionOverlay!.HandlesAreVisible);
        Assert.True(editableText.SelectionOverlay!.ToolbarIsVisible);
    }

    [Fact(DisplayName = "Double tap in empty text field shows toolbar but not handles")]
    public void DoubleTapInEmptyTextFieldShowsToolbarButNotHandles()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField(controller: controller))));

        // Double tap to trigger the text field.
        tester.Tap(Find.ByType<TextField>());
        tester.Pump(TimeSpan.FromMilliseconds(50));
        tester.Tap(Find.ByType<TextField>());
        tester.Pump();

        EditableText.EditableTextState editableText = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.False(editableText.SelectionOverlay!.HandlesAreVisible);
        Assert.True(editableText.SelectionOverlay!.ToolbarIsVisible);
    }

    [Fact(DisplayName = "Mouse tap does not show handles nor toolbar")]
    public void MouseTapDoesNotShowHandlesNorToolbar()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "abc def ghi");

        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField(controller: controller))));

        // Long press to trigger the text field.
        Offset textFieldPos = tester.GetCenter(Find.ByType<TextField>());
        TestGesture gesture = tester.StartGesture(textFieldPos, kind: PointerDeviceKind.Mouse);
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
        TextEditingController controller = NewTextEditingController(text: "abc def ghi");

        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField(controller: controller))));

        // Long press to trigger the text field.
        Offset textFieldPos = tester.GetCenter(Find.ByType<TextField>());
        TestGesture gesture = tester.StartGesture(textFieldPos, kind: PointerDeviceKind.Mouse);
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
        TextEditingController controller = NewTextEditingController(text: "abc def ghi");

        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField(controller: controller))));

        // Double tap to trigger the text field.
        Offset textFieldPos = tester.GetCenter(Find.ByType<TextField>());
        TestGesture gesture = tester.StartGesture(textFieldPos, kind: PointerDeviceKind.Mouse);
        tester.Pump(TimeSpan.FromMilliseconds(50));
        gesture.Up();
        tester.Pump();
        gesture.Down(textFieldPos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        EditableText.EditableTextState editableText = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.False(editableText.SelectionOverlay!.ToolbarIsVisible);
        Assert.False(editableText.SelectionOverlay!.HandlesAreVisible);
    }

    [Fact(DisplayName = "Does not show handles when updated from the web engine")]
    public void DoesNotShowHandlesWhenUpdatedFromTheWebEngine()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "abc def ghi");

        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField(controller: controller))));

        // Interact with the text field to establish the input connection.
        Offset topLeft = tester.GetTopLeft(Find.ByType<EditableText>());
        TestGesture gesture = tester.StartGesture(topLeft + new Offset(0.0, 5.0), kind: PointerDeviceKind.Mouse);
        tester.Pump(TimeSpan.FromMilliseconds(50));
        gesture.Up();
        tester.PumpAndSettle();

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.False(state.SelectionOverlay!.HandlesAreVisible);
        Assert.Equal(TextSelection.Collapsed(offset: 0), controller.Selection);
    }

    [Fact(DisplayName = "Tapping selection handles toggles the toolbar")]
    public void TappingSelectionHandlesTogglesTheToolbar()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "abc def ghi");

        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField(controller: controller))));

        // Tap to position the cursor and show the selection handles.
        Offset ePos = TextOffsetToPosition(tester, 5); // Index of 'e'.
        tester.TapAt(ePos);
        tester.PumpAndSettle();

        EditableText.EditableTextState editableText = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.False(editableText.SelectionOverlay!.ToolbarIsVisible);
        Assert.True(editableText.SelectionOverlay!.HandlesAreVisible);

        RenderEditable renderEditable = FindRenderEditable(tester);
        List<TextSelectionPoint> endpoints = Globalize(
            renderEditable.GetEndpointsForSelection(controller.Selection),
            renderEditable);
        Assert.Equal(1, endpoints.Count);

        // Tap the handle to show the toolbar.
        Offset handlePos = endpoints[0].Point + new Offset(0.0, 1.0);
        tester.TapAt(handlePos);
        tester.Pump();
        Assert.True(editableText.SelectionOverlay!.ToolbarIsVisible);

        // Tap the handle again to hide the toolbar.
        tester.TapAt(handlePos);
        tester.Pump();
        Assert.False(editableText.SelectionOverlay!.ToolbarIsVisible);
    }

    [Fact(
        DisplayName = "when TextField would be blocked by keyboard, it is shown with enough space for the "
            + "selection handle")]
    public void WhenTextFieldWouldBeBlockedByKeyboardItIsShownWithEnoughSpaceForTheSelectionHandle()
    {
        FrameworkDartTester tester = Tester;
        var scrollController = new ScrollController();
        AddTearDown(scrollController.Dispose);

        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new Scaffold(
                    body: new Center(
                        child: new ListView(
                            controller: scrollController,
                            children: [
                                new Container(height: 579), // Push field almost off screen.
                                new TextField(),
                                new Container(height: 1000)
                            ])))));

        // Tap the TextField to put the cursor into it and bring it into view.
        Assert.Equal(0.0, scrollController.Offset);
        tester.TapAt(tester.GetTopLeft(Find.ByType<TextField>()));
        tester.PumpAndSettle();

        // The ListView has scrolled to keep the TextField and cursor handle
        // visible.
        Assert.Equal(50.0, scrollController.Offset);
    }

    [Theory(DisplayName = "Selection handles should not show when using a mouse on non-Apple platforms")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    public void SelectionHandlesShouldNotShowWhenUsingAMouseOnNonApplePlatforms(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        // Regression test for https://github.com/flutter/flutter/pull/168252.
        TextEditingController controller = NewTextEditingController(text: "blah1 blah2");
        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField(controller: controller))));

        // Initially, the menu is not shown and there is no selection.
        ExpectNoMaterialToolbar();
        Assert.Equal(new TextSelection(BaseOffset: -1, ExtentOffset: -1), controller.Selection);

        Offset secondBlah = TextOffsetToPosition(tester, 8);

        // Right click the second word using a mouse.
        TestGesture gesture = tester.StartGesture(
            secondBlah,
            kind: PointerDeviceKind.Mouse,
            buttons: PointerButtons.Secondary);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
                return;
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

        // Press select all.
        tester.Tap(Find.Text("Select all"), kind: PointerDeviceKind.Mouse);
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 11), controller.Selection);

        // Selection handles are hidden.
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.NotNull(state.SelectionOverlay);
        Assert.False(state.SelectionOverlay!.HandlesAreVisible);
    }

    [Fact(
        DisplayName = "Selection handles should not show when using a mouse on Apple platforms using "
            + "Flutter context menu")]
    public void SelectionHandlesShouldNotShowWhenUsingAMouseOnApplePlatformsUsingFlutterContextMenu()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        // Regression test for https://github.com/flutter/flutter/pull/168252.
        TextEditingController controller = NewTextEditingController(text: "blah1 blah2");
        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField(controller: controller))));

        // Initially, the menu is not shown and there is no selection.
        ExpectNoCupertinoToolbar();
        Assert.Equal(new TextSelection(BaseOffset: -1, ExtentOffset: -1), controller.Selection);

        Offset firstBlah = TextOffsetToPosition(tester, 5);

        // Click at the end of blah1.
        tester.TapAt(firstBlah, kind: PointerDeviceKind.Mouse);
        tester.PumpAndSettle();

        // Right click the same position to reveal the context menu.
        tester.TapAt(firstBlah, kind: PointerDeviceKind.Mouse, buttons: PointerButtons.Secondary);
        tester.PumpAndSettle();
        Assert.Equal(TextSelection.Collapsed(offset: 5), controller.Selection);
        ExpectCupertinoToolbarForCollapsedSelection();

        // Press select all.
        tester.Tap(Find.Text("Select All"), kind: PointerDeviceKind.Mouse);
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 11), controller.Selection);

        // Selection handles are hidden.
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.NotNull(state.SelectionOverlay);
        Assert.False(state.SelectionOverlay!.HandlesAreVisible);
    }
}
