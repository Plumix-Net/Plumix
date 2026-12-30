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

// Dart parity source: material_ui/test/text_field_test.dart (material_ui 1.14.0)
[Collection(SchedulerTestCollection.Name)]
public sealed class TextFieldMagnifierDartParityTests : TextFieldDartTestBase
{
    [Fact(DisplayName = "magnifier builder should build custom magnifier if given")]
    public void MagnifierBuilderShouldBuildCustomMagnifierIfGiven()
    {
        FrameworkDartTester tester = Tester;
        Widget customMagnifier = new Container(key: new UniqueKey());
        var textField = new TextField(
            magnifierConfiguration: new TextMagnifierConfiguration(
                magnifierBuilder: (context, controller, info) => customMagnifier));

        tester.PumpWidget(new MaterialApp(home: new Placeholder()));

        BuildContext context = tester.FirstElement(Find.ByType<Placeholder>());
        var magnifierInfo = new ValueNotifier<MagnifierInfo>(MagnifierInfo.Empty);
        AddTearDown(magnifierInfo.Dispose);

        // Dart checks the key of the built magnifier.
        Assert.Equal(
            customMagnifier.Key,
            textField.MagnifierConfiguration!
                .MagnifierBuilder(context, new MagnifierController(), magnifierInfo)!
                .Key);
    }

    [Fact(DisplayName = "magnifier builder defaults should build Magnifier on Android")]
    public void MagnifierBuilderDefaultsShouldBuildMagnifierOnAndroid()
    {
        SetPlatform(TargetPlatform.Android);
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new TextField())));

        BuildContext context = tester.FirstElement(Find.ByType<TextField>());
        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        var magnifierInfo = new ValueNotifier<MagnifierInfo>(MagnifierInfo.Empty);
        AddTearDown(magnifierInfo.Dispose);

        Assert.IsAssignableFrom<TextMagnifier>(
            editableText.MagnifierConfiguration.MagnifierBuilder(context, new MagnifierController(), magnifierInfo));
    }

    [Fact(DisplayName = "magnifier builder defaults should build CupertinoMagnifier on iOS")]
    public void MagnifierBuilderDefaultsShouldBuildCupertinoMagnifierOnIOS()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new TextField())));

        BuildContext context = tester.FirstElement(Find.ByType<TextField>());
        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        var magnifierInfo = new ValueNotifier<MagnifierInfo>(MagnifierInfo.Empty);
        AddTearDown(magnifierInfo.Dispose);

        Assert.IsAssignableFrom<CupertinoTextMagnifier>(
            editableText.MagnifierConfiguration.MagnifierBuilder(context, new MagnifierController(), magnifierInfo));
    }

    [Theory(DisplayName = "magnifier builder defaults should build nothing on all platforms but iOS and Android")]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void MagnifierBuilderDefaultsShouldBuildNothingOnAllPlatformsButIOSAndAndroid(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new TextField())));

        BuildContext context = tester.FirstElement(Find.ByType<TextField>());
        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        var magnifierInfo = new ValueNotifier<MagnifierInfo>(MagnifierInfo.Empty);
        AddTearDown(magnifierInfo.Dispose);

        Assert.Null(
            editableText.MagnifierConfiguration.MagnifierBuilder(context, new MagnifierController(), magnifierInfo));
    }

    [Fact(DisplayName = "magnifier Can drag handles to show, unshow, and update magnifier")]
    public void MagnifierCanDragHandlesToShowUnshowAndUpdateMagnifier()
    {
        FrameworkDartTester tester = Tester;
        ValueNotifier<MagnifierInfo> magnifierInfo = null!;
        Widget fakeMagnifier = new Container(key: new UniqueKey());
        TextEditingController controller = NewTextEditingController();
        tester.PumpWidget(
            OverlayWith(
                child: new TextField(
                    dragStartBehavior: DragStartBehavior.Down,
                    controller: controller,
                    magnifierConfiguration: new TextMagnifierConfiguration(
                        magnifierBuilder: (context, controller, localMagnifierInfo) =>
                        {
                            magnifierInfo = localMagnifierInfo;
                            return fakeMagnifier;
                        }))));

        const string testValue = "abc def ghi";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        SkipPastScrollingAnimation(tester);

        // Double tap the 'e' to select 'def'.
        tester.TapAt(TextOffsetToPosition(tester, testValue.IndexOf("e", StringComparison.Ordinal)));
        tester.Pump(TimeSpan.FromMilliseconds(30));
        tester.TapAt(TextOffsetToPosition(tester, testValue.IndexOf("e", StringComparison.Ordinal)));
        tester.Pump(TimeSpan.FromMilliseconds(30));

        TextSelection selection = controller.Selection;

        RenderEditable renderEditable = FindRenderEditable(tester);
        List<TextSelectionPoint> endpoints = Globalize(
            renderEditable.GetEndpointsForSelection(selection),
            renderEditable);

        // Drag the right handle 2 letters to the right.
        Offset handlePos = endpoints[^1].Point + new Offset(1.0, 1.0);
        TestGesture gesture = tester.StartGesture(handlePos, kind: PointerDeviceKind.Touch);

        gesture.MoveTo(TextOffsetToPosition(tester, testValue.Length - 2));
        tester.Pump();

        Finds.OneWidget(Find.ByKey(fakeMagnifier.Key!));
        Offset firstDragGesturePosition = magnifierInfo.Value.GlobalGesturePosition;

        gesture.MoveTo(TextOffsetToPosition(tester, testValue.Length));
        tester.Pump();

        // Expect the position the magnifier gets to have moved.
        Assert.NotEqual(magnifierInfo.Value.GlobalGesturePosition, firstDragGesturePosition);

        gesture.Up();
        tester.Pump();

        Finds.Nothing(Find.ByKey(fakeMagnifier.Key!));
    }

    // Regression test for https://github.com/flutter/flutter/issues/159230.
    [Fact(DisplayName =
        "magnifier Magnifier hides when dragging far past the end of the text and reappears on return")]
    public void MagnifierHidesWhenDraggingFarPastTheEndOfTheTextAndReappearsOnReturn()
    {
        SetPlatform(TargetPlatform.Android);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();
        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new Center(child: new TextField(
            dragStartBehavior: DragStartBehavior.Down,
            controller: controller)))));

        const string testValue = "abc def ghi";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        SkipPastScrollingAnimation(tester);

        // Tap at the end of the text to focus the field and place the cursor.
        tester.TapAt(TextOffsetToPosition(tester, testValue.Length));
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(testValue.Length, controller.Selection.BaseOffset);
        Finds.Nothing(Find.ByType<Magnifier>());

        // Drag along the text to show the magnifier.
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(tester, 0), kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(TextOffsetToPosition(tester, 5));
        tester.Pump();
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(5, controller.Selection.BaseOffset);
        Finds.OneWidget(Find.ByType<Magnifier>());
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.True(state.SelectionOverlay!.MagnifierIsVisible);

        // Drag inside the field, but far past the end of the text. The magnifier
        // should hide.
        Offset endOfText = TextOffsetToPosition(tester, testValue.Length);
        Rect fieldRect = tester.GetRect(Find.ByType<EditableText>());
        Assert.True(fieldRect.Right - endOfText.Dx > 200);
        gesture.MoveTo(new Offset(endOfText.Dx + 200, endOfText.Dy));
        tester.Pump();
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(testValue.Length, controller.Selection.BaseOffset);
        Finds.OneWidget(Find.ByType<TextMagnifier>());
        Finds.Nothing(Find.ByType<Magnifier>());
        Assert.False(state.SelectionOverlay!.MagnifierIsVisible);
        Assert.True(state.SelectionOverlay!.MagnifierExists);

        // Drag back onto the text. The magnifier should reappear.
        gesture.MoveTo(TextOffsetToPosition(tester, 5));
        tester.Pump();
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(5, controller.Selection.BaseOffset);
        Finds.OneWidget(Find.ByType<Magnifier>());
        Assert.True(state.SelectionOverlay!.MagnifierIsVisible);

        gesture.Up();
        tester.Pump();
        Finds.Nothing(Find.ByType<TextMagnifier>());
    }

    [Theory(DisplayName = "magnifier Can drag to show, unshow, and update magnifier")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    public void MagnifierCanDragToShowUnshowAndUpdateMagnifier(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        ValueNotifier<MagnifierInfo> magnifierInfo = null!;
        Widget fakeMagnifier = new Container(key: new UniqueKey());
        TextEditingController controller = NewTextEditingController();
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextField(
                            dragStartBehavior: DragStartBehavior.Down,
                            controller: controller,
                            magnifierConfiguration: new TextMagnifierConfiguration(
                                magnifierBuilder: (context, controller, localMagnifierInfo) =>
                                {
                                    magnifierInfo = localMagnifierInfo;
                                    return fakeMagnifier;
                                }))))));

        const string testValue = "abc def ghi";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        SkipPastScrollingAnimation(tester);

        // Tap at '|a' to move the selection to position 0.
        tester.TapAt(TextOffsetToPosition(tester, 0));
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(0, controller.Selection.BaseOffset);
        Finds.Nothing(Find.ByKey(fakeMagnifier.Key!));

        // Start a drag gesture to move the selection to the dragged position, showing
        // the magnifier.
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(tester, 0), kind: PointerDeviceKind.Touch);
        tester.Pump();

        gesture.MoveTo(TextOffsetToPosition(tester, 5));
        tester.Pump();
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(5, controller.Selection.BaseOffset);
        Finds.OneWidget(Find.ByKey(fakeMagnifier.Key!));

        Offset firstDragGesturePosition = magnifierInfo.Value.GlobalGesturePosition;

        gesture.MoveTo(TextOffsetToPosition(tester, 10));
        tester.Pump();
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(10, controller.Selection.BaseOffset);
        Finds.OneWidget(Find.ByKey(fakeMagnifier.Key!));
        // Expect the position the magnifier gets to have moved.
        Assert.NotEqual(magnifierInfo.Value.GlobalGesturePosition, firstDragGesturePosition);

        // The magnifier should hide when the drag ends.
        gesture.Up();
        tester.Pump();
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(10, controller.Selection.BaseOffset);
        Finds.Nothing(Find.ByKey(fakeMagnifier.Key!));

        // Start a double-tap select the word at the tapped position.
        gesture.Down(TextOffsetToPosition(tester, 1));
        tester.Pump();
        gesture.Up();
        tester.Pump();

        gesture.Down(TextOffsetToPosition(tester, 1));
        tester.PumpAndSettle();
        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(3, controller.Selection.ExtentOffset);

        // Start a drag gesture to extend the selection word-by-word, showing the
        // magnifier.
        gesture.MoveTo(TextOffsetToPosition(tester, 5));
        tester.Pump();
        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(7, controller.Selection.ExtentOffset);
        Finds.OneWidget(Find.ByKey(fakeMagnifier.Key!));

        firstDragGesturePosition = magnifierInfo.Value.GlobalGesturePosition;

        gesture.MoveTo(TextOffsetToPosition(tester, 10));
        tester.Pump();
        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(11, controller.Selection.ExtentOffset);
        Finds.OneWidget(Find.ByKey(fakeMagnifier.Key!));
        // Expect the position the magnifier gets to have moved.
        Assert.NotEqual(magnifierInfo.Value.GlobalGesturePosition, firstDragGesturePosition);

        // The magnifier should hide when the drag ends.
        gesture.Up();
        tester.Pump();
        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(11, controller.Selection.ExtentOffset);
        Finds.Nothing(Find.ByKey(fakeMagnifier.Key!));
    }

    [Theory(DisplayName = "magnifier Can long press to show, unshow, and update magnifier")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    public void MagnifierCanLongPressToShowUnshowAndUpdateMagnifier(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        ValueNotifier<MagnifierInfo> magnifierInfo = null!;
        Widget fakeMagnifier = new Container(key: new UniqueKey());
        TextEditingController controller = NewTextEditingController();
        bool isTargetPlatformAndroid = PlatformDefaults.TargetPlatform == TargetPlatform.Android;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextField(
                            dragStartBehavior: DragStartBehavior.Down,
                            controller: controller,
                            magnifierConfiguration: new TextMagnifierConfiguration(
                                magnifierBuilder: (context, controller, localMagnifierInfo) =>
                                {
                                    magnifierInfo = localMagnifierInfo;
                                    return fakeMagnifier;
                                }))))));

        const string testValue = "abc def ghi";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        SkipPastScrollingAnimation(tester);

        // Tap at 'e' to set the selection to position 5 on Android.
        // Tap at 'e' to set the selection to the closest word edge, which is position 4 on iOS.
        tester.TapAt(TextOffsetToPosition(tester, testValue.IndexOf("e", StringComparison.Ordinal)));
        tester.PumpAndSettle(TimeSpan.FromMilliseconds(300));
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(isTargetPlatformAndroid ? 5 : 7, controller.Selection.BaseOffset);
        Finds.Nothing(Find.ByKey(fakeMagnifier.Key!));

        // Long press the 'e' to select 'def' on Android and show magnifier.
        // Long press the 'e' to move the cursor in front of the 'e' on iOS and show the magnifier.
        TestGesture gesture = tester.StartGesture(
            TextOffsetToPosition(tester, testValue.IndexOf("e", StringComparison.Ordinal)),
            kind: PointerDeviceKind.Touch);
        tester.PumpAndSettle(TimeSpan.FromMilliseconds(1000));
        Assert.Equal(isTargetPlatformAndroid ? 4 : 5, controller.Selection.BaseOffset);
        Assert.Equal(isTargetPlatformAndroid ? 7 : 5, controller.Selection.ExtentOffset);
        Finds.OneWidget(Find.ByKey(fakeMagnifier.Key!));

        Offset firstLongPressGesturePosition = magnifierInfo.Value.GlobalGesturePosition;

        // Move the gesture to 'h' on Android to update the magnifier and select 'ghi'.
        // Move the gesture to 'h' on iOS to update the magnifier and move the cursor to 'h'.
        gesture.MoveTo(TextOffsetToPosition(tester, testValue.IndexOf("h", StringComparison.Ordinal)));
        tester.PumpAndSettle();
        Assert.Equal(isTargetPlatformAndroid ? 4 : 9, controller.Selection.BaseOffset);
        Assert.Equal(isTargetPlatformAndroid ? 11 : 9, controller.Selection.ExtentOffset);
        Finds.OneWidget(Find.ByKey(fakeMagnifier.Key!));
        // Expect the position the magnifier gets to have moved.
        Assert.NotEqual(magnifierInfo.Value.GlobalGesturePosition, firstLongPressGesturePosition);

        // End the long press to hide the magnifier.
        gesture.Up();
        tester.PumpAndSettle();
        Finds.Nothing(Find.ByKey(fakeMagnifier.Key!));
    }

    [Fact(DisplayName = "magnifier Can double tap and drag to show, unshow, and update magnifier")]
    public void MagnifierCanDoubleTapAndDragToShowUnshowAndUpdateMagnifier()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();
        MagnifierController? magnifierController = null;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextField(
                            dragStartBehavior: DragStartBehavior.Down,
                            controller: controller,
                            magnifierConfiguration: new TextMagnifierConfiguration(
                                magnifierBuilder: (context, controller, localMagnifierInfo) =>
                                {
                                    magnifierController = controller;
                                    return TextMagnifier.AdaptiveMagnifierConfiguration.MagnifierBuilder(
                                        context,
                                        controller,
                                        localMagnifierInfo);
                                }))))));

        const string testValue = "one two three four five six seven";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        SkipPastScrollingAnimation(tester);

        // Tap at 'e' to set the selection to the closest word edge, which is position 3 on iOS.
        Offset initialPosition = TextOffsetToPosition(tester, testValue.IndexOf("e", StringComparison.Ordinal));
        tester.TapAt(initialPosition);
        tester.PumpAndSettle(TimeSpan.FromMilliseconds(300));
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(3, controller.Selection.BaseOffset);
        Assert.Null(magnifierController);

        // Double tap the 'e' to select 'one'.
        TestGesture gesture = tester.StartGesture(initialPosition, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.Up();
        tester.Pump();
        gesture.Down(initialPosition);
        tester.PumpAndSettle();
        Assert.False(controller.Selection.IsCollapsed);
        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(3, controller.Selection.ExtentOffset);
        Assert.Null(magnifierController);

        // Drag immediately after the double tap to select 'one two three four' and show the magnifier.
        gesture.MoveTo(TextOffsetToPosition(tester, 16));
        tester.PumpAndSettle();

        Assert.False(controller.Selection.IsCollapsed);
        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(18, controller.Selection.ExtentOffset);
        Assert.NotNull(magnifierController);
        Assert.True(magnifierController!.Shown);

        // Dragging down at the same position should hide the cupertino magnifier when it
        // exceeds its `hideBelowThreshold`.
        gesture.MoveTo(TextOffsetToPosition(tester, 16) + new Offset(0.0, 50.0));
        tester.PumpAndSettle();
        Assert.False(controller.Selection.IsCollapsed);
        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(18, controller.Selection.ExtentOffset);
        Assert.NotNull(magnifierController);
        Assert.False(magnifierController!.Shown);

        // Keep dragging to select 'one two three four five' while the position continues to
        // exceed the `hideBelowThreshold` keeping the magnifier hidden.
        gesture.MoveTo(TextOffsetToPosition(tester, 20) + new Offset(0.0, 50.0));
        tester.PumpAndSettle();
        Assert.False(controller.Selection.IsCollapsed);
        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(23, controller.Selection.ExtentOffset);
        Assert.NotNull(magnifierController);
        Assert.False(magnifierController!.Shown);

        // Remove offset that is used to exceed threshold, this should reveal the magnifier.
        gesture.MoveTo(TextOffsetToPosition(tester, 20));
        tester.PumpAndSettle();
        Assert.False(controller.Selection.IsCollapsed);
        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(23, controller.Selection.ExtentOffset);
        Assert.NotNull(magnifierController);
        Assert.True(magnifierController!.Shown);

        // End the drag to hide the magnifier.
        gesture.Up();
        tester.PumpAndSettle();
        Assert.NotNull(magnifierController);
        Assert.False(magnifierController!.Shown);
    }

    [Theory(DisplayName = "magnifier cancelling long press hides magnifier")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    public void MagnifierCancellingLongPressHidesMagnifier(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        ValueNotifier<MagnifierInfo> magnifierInfo = null!;
        Widget fakeMagnifier = new Container(key: new UniqueKey());
        // Regression test for https://github.com/flutter/flutter/issues/167879
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextField(
                            dragStartBehavior: DragStartBehavior.Down,
                            magnifierConfiguration: new TextMagnifierConfiguration(
                                magnifierBuilder: (context, controller, localMagnifierInfo) =>
                                {
                                    magnifierInfo = localMagnifierInfo;
                                    return fakeMagnifier;
                                }))))));

        Finds.Nothing(Find.ByKey(fakeMagnifier.Key!));

        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<TextField>()),
            kind: PointerDeviceKind.Touch);

        tester.PumpAndSettle(GestureConstants.LongPressTimeout);

        Finds.OneWidget(Find.ByKey(fakeMagnifier.Key!));

        // Cancel the long press to hide the magnifier.
        gesture.Cancel();
        tester.PumpAndSettle();

        Finds.Nothing(Find.ByKey(fakeMagnifier.Key!));
    }

    [Fact(DisplayName = "magnifier magnifier does not show when tapping outside field")]
    public void MagnifierMagnifierDoesNotShowWhenTappingOutsideField()
    {
        SetPlatform(TargetPlatform.Android);
        FrameworkDartTester tester = Tester;
        ValueNotifier<MagnifierInfo> magnifierInfo = null!;
        Widget fakeMagnifier = new Container(key: new UniqueKey());
        // Regression test for https://github.com/flutter/flutter/issues/128321
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(
                    body: new Padding(
                        insets: EdgeInsets.All(20),
                        child: new TextField(
                            magnifierConfiguration: new TextMagnifierConfiguration(
                                magnifierBuilder: (context, controller, localMagnifierInfo) =>
                                {
                                    magnifierInfo = localMagnifierInfo;
                                    return fakeMagnifier;
                                }),
                            onTapOutside: @event =>
                            {
                                FocusManager.Instance.PrimaryFocus?.Unfocus();
                            })))));

        tester.TapAt(tester.GetCenter(Find.ByType<TextField>()));
        tester.Pump();

        Finds.Nothing(Find.ByKey(fakeMagnifier.Key!));

        TestGesture gesture = tester.StartGesture(
            tester.GetBottomLeft(Find.ByType<TextField>()) - new Offset(10.0, 20.0),
            kind: PointerDeviceKind.Touch);
        tester.Pump();
        Finds.Nothing(Find.ByKey(fakeMagnifier.Key!));
        gesture.Up();
        tester.Pump();

        Finds.Nothing(Find.ByKey(fakeMagnifier.Key!));
    }
}
