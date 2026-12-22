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
public sealed class TextFieldGestures2DartParityTests : TextFieldDartTestBase
{
    [Theory(DisplayName = "long tap after a double tap select is not affected")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void LongTapAfterADoubleTapSelectIsNotAffected(TargetPlatform platform)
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

        Offset pPos = TextOffsetToPosition(tester, 9); // Index of 'P|eel'
        Offset ePos = TextOffsetToPosition(tester, 6); // Index of 'Atwate|r'

        tester.TapAt(pPos);
        tester.Pump(TimeSpan.FromMilliseconds(50));
        // First tap moved the cursor to the beginning of the second word.
        Assert.Equal(
            isTargetPlatformMobile
                ? TextSelection.Collapsed(offset: 12, affinity: TextAffinity.Upstream)
                : TextSelection.Collapsed(offset: 9),
            controller.Selection);
        tester.TapAt(pPos);
        tester.Pump(TimeSpan.FromMilliseconds(500));

        tester.LongPressAt(ePos);
        tester.PumpAndSettle();

        // Plain collapsed selection at the exact tap position.
        Assert.Equal(TextSelection.Collapsed(offset: 6), controller.Selection);

        // The toolbar shows up.
        ExpectCupertinoToolbarForCollapsedSelection();
    }

    [Theory(DisplayName = "double tap after a long tap is not affected")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void DoubleTapAfterALongTapIsNotAffected(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        // On iOS/iPadOS, during a tap we select the edge of the word closest to the tap.
        // On macOS, we select the precise position of the tap.
        bool isTargetPlatformMobile = PlatformDefaults.TargetPlatform == TargetPlatform.IOS;
        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new MaterialWidget(
                    child: new Center(child: new TextField(autofocus: true, controller: controller)))));

        // This extra pump is so autofocus can propagate to renderEditable.
        tester.Pump();

        // The second tap is slightly higher to avoid tapping the context menu on
        // desktop.
        Offset pPos = TextOffsetToPosition(tester, 9) + new Offset(0.0, -20.0); // Index of 'P|eel'
        Offset wPos = TextOffsetToPosition(tester, 3); // Index of 'Atw|ater'

        tester.LongPressAt(wPos);
        tester.PumpAndSettle(TimeSpan.FromMilliseconds(50));
        Assert.Equal(TextSelection.Collapsed(offset: 3), controller.Selection);

        tester.TapAt(pPos);
        tester.Pump(TimeSpan.FromMilliseconds(50));
        // First tap moved the cursor.
        Assert.Equal(
            isTargetPlatformMobile
                ? TextSelection.Collapsed(offset: 12, affinity: TextAffinity.Upstream)
                : TextSelection.Collapsed(offset: 9),
            controller.Selection);
        tester.TapAt(pPos);
        tester.PumpAndSettle();

        // Double tap selection.
        Assert.Equal(new TextSelection(BaseOffset: 8, ExtentOffset: 12), controller.Selection);
        ExpectCupertinoToolbarForPartialSelection();
    }

    [Theory(DisplayName = "double click after a click on desktop platforms")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void DoubleClickAfterAClickOnDesktopPlatforms(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextField(controller: controller)))));

        Offset textFieldStart = tester.GetTopLeft(Find.ByType<TextField>());

        TestGesture gesture = tester.StartGesture(
            textFieldStart + new Offset(50.0, 9.0),
            kind: PointerDeviceKind.Mouse);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);
        Assert.Equal(TextSelection.Collapsed(offset: 3), controller.Selection);

        gesture.Down(textFieldStart + new Offset(150.0, 9.0));
        tester.Pump();
        gesture.Up();
        tester.Pump(TimeSpan.FromMilliseconds(50));
        // First click moved the cursor to the precise location, not the start of
        // the word.
        Assert.Equal(TextSelection.Collapsed(offset: 9), controller.Selection);

        // Double click selection.
        gesture.Down(textFieldStart + new Offset(150.0, 9.0));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 8, ExtentOffset: 12), controller.Selection);
        // The text selection toolbar isn't shown on Mac without a right click.
        ExpectNoCupertinoToolbar();
    }

    [Fact(DisplayName = "double tap chains work")]
    public void DoubleTapChainsWork()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new MaterialWidget(child: new Center(child: new TextField(controller: controller)))));

        Offset textfieldStart = tester.GetTopLeft(Find.ByType<TextField>());

        tester.TapAt(textfieldStart + new Offset(50.0, 9.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.Equal(TextSelection.Collapsed(offset: 7, affinity: TextAffinity.Upstream), controller.Selection);
        tester.TapAt(textfieldStart + new Offset(50.0, 9.0));
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), controller.Selection);
        ExpectCupertinoToolbarForPartialSelection();

        // Double tap selecting the same word somewhere else is fine.
        tester.TapAt(textfieldStart + new Offset(100.0, 9.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        // First tap hides the toolbar and retains the selection.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), controller.Selection);
        ExpectNoCupertinoToolbar();

        // Second tap shows the toolbar and retains the selection.
        tester.TapAt(textfieldStart + new Offset(100.0, 9.0));
        // Wait for the consecutive tap timer to timeout so the next
        // tap is not detected as a triple tap.
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), controller.Selection);
        ExpectCupertinoToolbarForPartialSelection();

        tester.TapAt(textfieldStart + new Offset(150.0, 9.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        // First tap moved the cursor and hid the toolbar.
        Assert.Equal(TextSelection.Collapsed(offset: 12, affinity: TextAffinity.Upstream), controller.Selection);
        ExpectNoCupertinoToolbar();
        tester.TapAt(textfieldStart + new Offset(150.0, 9.0));
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 8, ExtentOffset: 12), controller.Selection);
        ExpectCupertinoToolbarForPartialSelection();
    }

    [Theory(DisplayName = "double click chains work")]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    [InlineData(TargetPlatform.Linux)]
    public void DoubleClickChainsWork(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextField(controller: controller)))));

        Offset textFieldStart = tester.GetTopLeft(Find.ByType<TextField>());

        // First click moves the cursor to the point of the click, not the edge of
        // the clicked word.
        TestGesture gesture = tester.StartGesture(
            textFieldStart + new Offset(50.0, 9.0),
            kind: PointerDeviceKind.Mouse);
        tester.Pump();
        gesture.Up();
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.Equal(TextSelection.Collapsed(offset: 3), controller.Selection);

        // Second click selects.
        gesture.Down(textFieldStart + new Offset(50.0, 9.0));
        tester.Pump();
        gesture.Up();
        // Wait for the consecutive tap timer to timeout so the next
        // tap is not detected as a triple tap.
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), controller.Selection);
        ExpectNoCupertinoToolbar();

        // Double tap selecting the same word somewhere else is fine.
        gesture.Down(textFieldStart + new Offset(100.0, 9.0));
        tester.Pump();
        gesture.Up();
        tester.Pump(TimeSpan.FromMilliseconds(50));
        // First tap moved the cursor.
        Assert.Equal(TextSelection.Collapsed(offset: 6), controller.Selection);
        gesture.Down(textFieldStart + new Offset(100.0, 9.0));
        tester.Pump();
        gesture.Up();
        // Wait for the consecutive tap timer to timeout so the next
        // tap is not detected as a triple tap.
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), controller.Selection);
        ExpectNoCupertinoToolbar();

        gesture.Down(textFieldStart + new Offset(150.0, 9.0));
        tester.Pump();
        gesture.Up();
        tester.Pump(TimeSpan.FromMilliseconds(50));
        // First tap moved the cursor.
        Assert.Equal(TextSelection.Collapsed(offset: 9), controller.Selection);
        gesture.Down(textFieldStart + new Offset(150.0, 9.0));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(new TextSelection(BaseOffset: 8, ExtentOffset: 12), controller.Selection);
        ExpectNoCupertinoToolbar();
    }

    [Fact(DisplayName = "double tapping a space selects the previous word on iOS")]
    public void DoubleTappingASpaceSelectsThePreviousWordOnIOS()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: " blah blah  \n  blah");
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new TextField(maxLines: null, controller: controller)))));

        Assert.NotNull(controller.Value.Selection);
        Assert.Equal(-1, controller.Value.Selection.BaseOffset);
        Assert.Equal(-1, controller.Value.Selection.ExtentOffset);

        // Put the cursor at the end of the field.
        tester.TapAt(TextOffsetToPosition(tester, 19));
        Assert.NotNull(controller.Value.Selection);
        Assert.Equal(19, controller.Value.Selection.BaseOffset);
        Assert.Equal(19, controller.Value.Selection.ExtentOffset);

        // Double tapping does the same thing.
        tester.Pump(TimeSpan.FromMilliseconds(500));
        tester.TapAt(TextOffsetToPosition(tester, 5));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        tester.TapAt(TextOffsetToPosition(tester, 5));
        tester.PumpAndSettle();
        Assert.NotNull(controller.Value.Selection);
        Assert.Equal(5, controller.Value.Selection.ExtentOffset);
        Assert.Equal(1, controller.Value.Selection.BaseOffset);

        // Put the cursor at the end of the field.
        tester.TapAt(TextOffsetToPosition(tester, 19));
        Assert.NotNull(controller.Value.Selection);
        Assert.Equal(19, controller.Value.Selection.BaseOffset);
        Assert.Equal(19, controller.Value.Selection.ExtentOffset);

        // Double tapping does the same thing for the first space.
        tester.Pump(TimeSpan.FromMilliseconds(500));
        tester.TapAt(TextOffsetToPosition(tester, 0));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        tester.TapAt(TextOffsetToPosition(tester, 0));
        tester.PumpAndSettle();
        Assert.NotNull(controller.Value.Selection);
        Assert.Equal(0, controller.Value.Selection.BaseOffset);
        Assert.Equal(1, controller.Value.Selection.ExtentOffset);

        // Put the cursor at the end of the field.
        tester.TapAt(TextOffsetToPosition(tester, 19));
        Assert.NotNull(controller.Value.Selection);
        Assert.Equal(19, controller.Value.Selection.BaseOffset);
        Assert.Equal(19, controller.Value.Selection.ExtentOffset);

        // Double tapping the last space selects all previous contiguous spaces on
        // both lines and the previous word.
        tester.Pump(TimeSpan.FromMilliseconds(500));
        tester.TapAt(TextOffsetToPosition(tester, 14));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        tester.TapAt(TextOffsetToPosition(tester, 14));
        tester.PumpAndSettle();
        Assert.NotNull(controller.Value.Selection);
        Assert.Equal(6, controller.Value.Selection.BaseOffset);
        Assert.Equal(14, controller.Value.Selection.ExtentOffset);
    }

    [Theory(DisplayName = "selecting a space selects the space on non-iOS platforms")]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Android)]
    public void SelectingASpaceSelectsTheSpaceOnNonIOSPlatforms(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: " blah blah");
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextField(controller: controller)))));

        Assert.NotNull(controller.Value.Selection);
        Assert.Equal(-1, controller.Value.Selection.BaseOffset);
        Assert.Equal(-1, controller.Value.Selection.ExtentOffset);

        // Put the cursor at the end of the field.
        tester.TapAt(TextOffsetToPosition(tester, 10));
        Assert.NotNull(controller.Value.Selection);
        Assert.Equal(10, controller.Value.Selection.BaseOffset);
        Assert.Equal(10, controller.Value.Selection.ExtentOffset);

        // Double tapping the second space selects it.
        tester.Pump(TimeSpan.FromMilliseconds(500));
        tester.TapAt(TextOffsetToPosition(tester, 5));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        tester.TapAt(TextOffsetToPosition(tester, 5));
        tester.PumpAndSettle();
        Assert.NotNull(controller.Value.Selection);
        Assert.Equal(5, controller.Value.Selection.BaseOffset);
        Assert.Equal(6, controller.Value.Selection.ExtentOffset);

        // Tap at the end of the text to move the selection to the end. On some
        // platforms, the context menu "Cut" button blocks this tap, so move it out
        // of the way by an Offset.
        tester.TapAt(TextOffsetToPosition(tester, 10) + new Offset(200.0, 0.0));
        Assert.NotNull(controller.Value.Selection);
        Assert.Equal(10, controller.Value.Selection.BaseOffset);
        Assert.Equal(10, controller.Value.Selection.ExtentOffset);

        // Double tapping the second space selects it.
        tester.Pump(TimeSpan.FromMilliseconds(500));
        tester.TapAt(TextOffsetToPosition(tester, 0));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        tester.TapAt(TextOffsetToPosition(tester, 0));
        tester.PumpAndSettle();
        Assert.NotNull(controller.Value.Selection);
        Assert.Equal(0, controller.Value.Selection.BaseOffset);
        Assert.Equal(1, controller.Value.Selection.ExtentOffset);
    }

    [Theory(DisplayName = "selecting a space selects the space on Desktop platforms")]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    [InlineData(TargetPlatform.Linux)]
    public void SelectingASpaceSelectsTheSpaceOnDesktopPlatforms(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: " blah blah");
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextField(controller: controller)))));

        Assert.NotNull(controller.Value.Selection);
        Assert.Equal(-1, controller.Value.Selection.BaseOffset);
        Assert.Equal(-1, controller.Value.Selection.ExtentOffset);

        // Put the cursor at the end of the field.
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(tester, 10), kind: PointerDeviceKind.Mouse);
        tester.Pump();
        gesture.Up();
        Assert.NotNull(controller.Value.Selection);
        Assert.Equal(10, controller.Value.Selection.BaseOffset);
        Assert.Equal(10, controller.Value.Selection.ExtentOffset);

        // Double clicking the second space selects it.
        tester.Pump(TimeSpan.FromMilliseconds(500));
        gesture.Down(TextOffsetToPosition(tester, 5));
        tester.Pump();
        gesture.Up();
        tester.Pump(TimeSpan.FromMilliseconds(50));
        gesture.Down(TextOffsetToPosition(tester, 5));
        tester.Pump();
        gesture.Up();
        // Wait for the consecutive tap timer to timeout so our next tap is not
        // detected as a triple tap.
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);
        Assert.NotNull(controller.Value.Selection);
        Assert.Equal(5, controller.Value.Selection.BaseOffset);
        Assert.Equal(6, controller.Value.Selection.ExtentOffset);

        // Put the cursor at the end of the field.
        gesture.Down(TextOffsetToPosition(tester, 10));
        tester.Pump();
        gesture.Up();
        tester.Pump();
        Assert.NotNull(controller.Value.Selection);
        Assert.Equal(10, controller.Value.Selection.BaseOffset);
        Assert.Equal(10, controller.Value.Selection.ExtentOffset);

        // Double tapping the second space selects it.
        tester.Pump(TimeSpan.FromMilliseconds(500));
        gesture.Down(TextOffsetToPosition(tester, 0));
        tester.Pump();
        gesture.Up();
        tester.Pump(TimeSpan.FromMilliseconds(50));
        gesture.Down(TextOffsetToPosition(tester, 0));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.NotNull(controller.Value.Selection);
        Assert.Equal(0, controller.Value.Selection.BaseOffset);
        Assert.Equal(1, controller.Value.Selection.ExtentOffset);
    }

    [Theory(DisplayName = "Force press does not set selection on Android or Fuchsia touch devices")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    public void ForcePressDoesNotSetSelectionOnAndroidOrFuchsiaTouchDevices(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField(controller: controller))));

        Offset offset = tester.GetTopLeft(Find.ByType<TextField>()) + new Offset(150.0, 9.0);

        int pointerValue = tester.NextPointer;
        TestGesture gesture = tester.CreateGesture();
        gesture.DownWithCustomEvent(
            offset,
            new PointerDownEvent(
                pointer: pointerValue,
                position: offset,
                pressure: 0.0,
                pressureMax: 6.0,
                pressureMin: 0.0));
        gesture.UpdateWithCustomEvent(
            new PointerMoveEvent(
                pointer: pointerValue,
                position: offset + new Offset(150.0, 9.0),
                pressure: 0.5,
                pressureMin: 0));

        gesture.Up();
        tester.Pump();

        // We don't want this gesture to select any word on Android.
        Assert.Equal(TextSelection.Collapsed(offset: -1), controller.Selection);
        ExpectNoMaterialToolbar();
    }

    [Theory(DisplayName = "Force press sets selection on desktop platforms that do not support it")]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    public void ForcePressSetsSelectionOnDesktopPlatformsThatDoNotSupportIt(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField(controller: controller))));

        Offset offset = tester.GetTopLeft(Find.ByType<TextField>()) + new Offset(150.0, 9.0);

        int pointerValue = tester.NextPointer;
        TestGesture gesture = tester.CreateGesture();
        gesture.DownWithCustomEvent(
            offset,
            new PointerDownEvent(
                pointer: pointerValue,
                position: offset,
                pressure: 0.0,
                pressureMax: 6.0,
                pressureMin: 0.0));
        gesture.UpdateWithCustomEvent(
            new PointerMoveEvent(
                pointer: pointerValue,
                position: offset + new Offset(150.0, 9.0),
                pressure: 0.5,
                pressureMin: 0));

        gesture.Up();
        tester.Pump();

        // We don't want this gesture to select any word on Android.
        Assert.Equal(TextSelection.Collapsed(offset: 9), controller.Selection);
        ExpectNoMaterialToolbar();
    }

    [Fact(DisplayName = "force press selects word")]
    public void ForcePressSelectsWord()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField(controller: controller))));

        Offset textfieldStart = tester.GetTopLeft(Find.ByType<TextField>());

        int pointerValue = tester.NextPointer;
        Offset offset = textfieldStart + new Offset(150.0, 9.0);
        TestGesture gesture = tester.CreateGesture();
        gesture.DownWithCustomEvent(
            offset,
            new PointerDownEvent(
                pointer: pointerValue,
                position: offset,
                pressure: 0.0,
                pressureMax: 6.0,
                pressureMin: 0.0));

        gesture.UpdateWithCustomEvent(
            new PointerMoveEvent(
                pointer: pointerValue,
                position: textfieldStart + new Offset(150.0, 9.0),
                pressure: 0.5,
                pressureMin: 0));
        // We expect the force press to select a word at the given location.
        Assert.Equal(new TextSelection(BaseOffset: 8, ExtentOffset: 12), controller.Selection);

        gesture.Up();
        tester.PumpAndSettle();
        ExpectCupertinoToolbarForPartialSelection();
    }

    [Fact(DisplayName = "tap on non-force-press-supported devices work")]
    public void TapOnNonForcePressSupportedDevicesWork()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        tester.PumpWidget(new Container(key: new LabeledGlobalKey<State>(null)));
        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField(controller: controller))));

        Offset textfieldStart = tester.GetTopLeft(Find.ByType<TextField>());

        int pointerValue = tester.NextPointer;
        Offset offset = textfieldStart + new Offset(150.0, 9.0);
        TestGesture gesture = tester.CreateGesture();
        gesture.DownWithCustomEvent(
            offset,
            new PointerDownEvent(
                pointer: pointerValue,
                position: offset,
                // iPhone 6 and below report 0 across the board.
                pressure: 0,
                pressureMax: 0,
                pressureMin: 0));

        gesture.UpdateWithCustomEvent(
            new PointerMoveEvent(
                pointer: pointerValue,
                position: textfieldStart + new Offset(150.0, 9.0),
                pressure: 0.5,
                pressureMin: 0));
        gesture.Up();
        // The event should fallback to a normal tap and move the cursor.
        // Single taps selects the edge of the word.
        Assert.Equal(TextSelection.Collapsed(offset: 12, affinity: TextAffinity.Upstream), controller.Selection);

        tester.Pump();
        // Single taps shouldn't trigger the toolbar.
        ExpectNoCupertinoToolbar();
        // TODO(gspencergoog): Add in TargetPlatform.macOS in the line below when we figure out what global state
        // is leaking.
        // https://github.com/flutter/flutter/issues/43445
    }

    [Fact(DisplayName = "TextField does not leak touch events when deadline has exceeded")]
    public void TextFieldDoesNotLeakTouchEventsWhenDeadlineHasExceeded()
    {
        FrameworkDartTester tester = Tester;
        // Regression test for https://github.com/flutter/flutter/issues/118340.
        int textFieldTapCount = 0;
        int prefixTapCount = 0;
        int suffixTapCount = 0;

        FocusNode focusNode = NewFocusNode();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(
                    body: new TextField(
                        focusNode: focusNode,
                        onTap: () =>
                        {
                            textFieldTapCount += 1;
                        },
                        decoration: new InputDecoration(
                            labelText: "Label",
                            prefix: new ElevatedButton(
                                onPressed: () =>
                                {
                                    prefixTapCount += 1;
                                },
                                child: new Text("prefix")),
                            suffix: new ElevatedButton(
                                onPressed: () =>
                                {
                                    suffixTapCount += 1;
                                },
                                child: new Text("suffix")))))));

        // Focus to show the prefix and suffix buttons.
        focusNode.RequestFocus();
        tester.Pump();

        TestGesture gesture = tester.StartGesture(
            tester.GetRect(Find.Text("prefix")).Center,
            kind: PointerDeviceKind.Mouse);
        tester.PumpAndSettle();
        gesture.Up();
        Assert.Equal(0, textFieldTapCount);
        Assert.Equal(1, prefixTapCount);
        Assert.Equal(0, suffixTapCount);

        gesture = tester.StartGesture(tester.GetRect(Find.Text("suffix")).Center, kind: PointerDeviceKind.Mouse);
        tester.PumpAndSettle();
        gesture.Up();
        Assert.Equal(0, textFieldTapCount);
        Assert.Equal(1, prefixTapCount);
        Assert.Equal(1, suffixTapCount);
    }

    [Fact(DisplayName = "prefix/suffix buttons do not leak touch events")]
    public void PrefixSuffixButtonsDoNotLeakTouchEvents()
    {
        FrameworkDartTester tester = Tester;
        // Regression test for https://github.com/flutter/flutter/issues/39376.
        int textFieldTapCount = 0;
        int prefixTapCount = 0;
        int suffixTapCount = 0;

        FocusNode focusNode = NewFocusNode();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(
                    body: new TextField(
                        focusNode: focusNode,
                        onTap: () =>
                        {
                            textFieldTapCount += 1;
                        },
                        decoration: new InputDecoration(
                            labelText: "Label",
                            prefix: new ElevatedButton(
                                onPressed: () =>
                                {
                                    prefixTapCount += 1;
                                },
                                child: new Text("prefix")),
                            suffix: new ElevatedButton(
                                onPressed: () =>
                                {
                                    suffixTapCount += 1;
                                },
                                child: new Text("suffix")))))));

        // Focus to show the prefix and suffix buttons.
        focusNode.RequestFocus();
        tester.Pump();

        tester.Tap(Find.Text("prefix"));
        Assert.Equal(0, textFieldTapCount);
        Assert.Equal(1, prefixTapCount);
        Assert.Equal(0, suffixTapCount);

        tester.Tap(Find.Text("suffix"));
        Assert.Equal(0, textFieldTapCount);
        Assert.Equal(1, prefixTapCount);
        Assert.Equal(1, suffixTapCount);
    }

    [Theory(DisplayName = "can shift + tap to select with a keyboard (Apple platforms)")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void CanShiftTapToSelectWithAKeyboardApplePlatforms(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextField(controller: controller)))));

        tester.TapAt(TextOffsetToPosition(tester, 13));
        tester.PumpAndSettle();
        Assert.Equal(13, controller.Selection.BaseOffset);
        Assert.Equal(13, controller.Selection.ExtentOffset);

        tester.Pump(GestureConstants.DoubleTapTimeout);
        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        tester.TapAt(TextOffsetToPosition(tester, 20));
        tester.PumpAndSettle();
        Assert.Equal(13, controller.Selection.BaseOffset);
        Assert.Equal(20, controller.Selection.ExtentOffset);

        tester.Pump(GestureConstants.DoubleTapTimeout);
        tester.TapAt(TextOffsetToPosition(tester, 23));
        tester.PumpAndSettle();
        Assert.Equal(13, controller.Selection.BaseOffset);
        Assert.Equal(23, controller.Selection.ExtentOffset);

        tester.Pump(GestureConstants.DoubleTapTimeout);
        tester.TapAt(TextOffsetToPosition(tester, 4));
        tester.PumpAndSettle();
        Assert.Equal(23, controller.Selection.BaseOffset);
        Assert.Equal(4, controller.Selection.ExtentOffset);

        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
        Assert.Equal(23, controller.Selection.BaseOffset);
        Assert.Equal(4, controller.Selection.ExtentOffset);
    }

    [Theory(DisplayName = "can shift + tap to select with a keyboard (non-Apple platforms)")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    public void CanShiftTapToSelectWithAKeyboardNonApplePlatforms(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextField(controller: controller)))));

        tester.TapAt(TextOffsetToPosition(tester, 13));
        tester.PumpAndSettle();
        Assert.Equal(13, controller.Selection.BaseOffset);
        Assert.Equal(13, controller.Selection.ExtentOffset);

        tester.Pump(GestureConstants.DoubleTapTimeout);
        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        tester.TapAt(TextOffsetToPosition(tester, 20));
        tester.PumpAndSettle();
        Assert.Equal(13, controller.Selection.BaseOffset);
        Assert.Equal(20, controller.Selection.ExtentOffset);

        tester.Pump(GestureConstants.DoubleTapTimeout);
        tester.TapAt(TextOffsetToPosition(tester, 23));
        tester.PumpAndSettle();
        Assert.Equal(13, controller.Selection.BaseOffset);
        Assert.Equal(23, controller.Selection.ExtentOffset);

        tester.Pump(GestureConstants.DoubleTapTimeout);
        tester.TapAt(TextOffsetToPosition(tester, 4));
        tester.PumpAndSettle();
        Assert.Equal(13, controller.Selection.BaseOffset);
        Assert.Equal(4, controller.Selection.ExtentOffset);

        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
        Assert.Equal(13, controller.Selection.BaseOffset);
        Assert.Equal(4, controller.Selection.ExtentOffset);
    }

    [Theory(DisplayName = "shift tapping an unfocused field")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void ShiftTappingAnUnfocusedField(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        FocusNode focusNode = NewFocusNode();
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new TextField(controller: controller, focusNode: focusNode)))));
        Assert.False(focusNode.HasFocus);

        // Put the cursor at the end of the field.
        tester.TapAt(TextOffsetToPosition(tester, controller.Text.Length));
        tester.Pump(GestureConstants.DoubleTapTimeout);
        tester.PumpAndSettle();
        Assert.True(focusNode.HasFocus);
        Assert.Equal(35, controller.Selection.BaseOffset);
        Assert.Equal(35, controller.Selection.ExtentOffset);

        // Unfocus the field, but the selection remains.
        focusNode.Unfocus();
        tester.PumpAndSettle();
        Assert.False(focusNode.HasFocus);
        Assert.Equal(35, controller.Selection.BaseOffset);
        Assert.Equal(35, controller.Selection.ExtentOffset);

        // Shift tap in the middle of the field.
        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        tester.TapAt(TextOffsetToPosition(tester, 20));
        tester.PumpAndSettle();
        Assert.True(focusNode.HasFocus);
        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
                Assert.Equal(0, controller.Selection.BaseOffset);
                break;
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
                Assert.Equal(35, controller.Selection.BaseOffset);
                break;
        }

        Assert.Equal(20, controller.Selection.ExtentOffset);
    }

    [Theory(DisplayName = "can shift + tap + drag to select with a keyboard (Apple platforms)")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void CanShiftTapDragToSelectWithAKeyboardApplePlatforms(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        bool isTargetPlatformMobile = PlatformDefaults.TargetPlatform == TargetPlatform.IOS;
        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new MaterialWidget(child: new Center(child: new TextField(controller: controller)))));

        tester.TapAt(TextOffsetToPosition(tester, 8));
        tester.PumpAndSettle();
        Assert.Equal(8, controller.Selection.BaseOffset);
        Assert.Equal(8, controller.Selection.ExtentOffset);

        tester.Pump(GestureConstants.DoubleTapTimeout);
        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(tester, 23), kind: PointerDeviceKind.Mouse);
        if (isTargetPlatformMobile)
        {
            gesture.Up();
        }

        tester.PumpAndSettle();
        Assert.Equal(8, controller.Selection.BaseOffset);
        Assert.Equal(23, controller.Selection.ExtentOffset);

        // Expand the selection a bit.
        if (isTargetPlatformMobile)
        {
            gesture.Down(TextOffsetToPosition(tester, 24));
        }

        tester.PumpAndSettle();
        gesture.MoveTo(TextOffsetToPosition(tester, 28));
        tester.PumpAndSettle();
        Assert.Equal(8, controller.Selection.BaseOffset);
        Assert.Equal(28, controller.Selection.ExtentOffset);

        // Move back to the original selection.
        gesture.MoveTo(TextOffsetToPosition(tester, 23));
        tester.PumpAndSettle();
        Assert.Equal(8, controller.Selection.BaseOffset);
        Assert.Equal(23, controller.Selection.ExtentOffset);

        // Collapse the selection.
        gesture.MoveTo(TextOffsetToPosition(tester, 8));
        tester.PumpAndSettle();
        Assert.Equal(8, controller.Selection.BaseOffset);
        Assert.Equal(8, controller.Selection.ExtentOffset);

        // Invert the selection. The base jumps to the original extent.
        gesture.MoveTo(TextOffsetToPosition(tester, 7));
        tester.PumpAndSettle();
        Assert.Equal(23, controller.Selection.BaseOffset);
        Assert.Equal(7, controller.Selection.ExtentOffset);

        // Continuing to move in the inverted direction expands the selection.
        gesture.MoveTo(TextOffsetToPosition(tester, 4));
        tester.PumpAndSettle();
        Assert.Equal(23, controller.Selection.BaseOffset);
        Assert.Equal(4, controller.Selection.ExtentOffset);

        // Move back to the original base.
        gesture.MoveTo(TextOffsetToPosition(tester, 8));
        tester.PumpAndSettle();
        Assert.Equal(23, controller.Selection.BaseOffset);
        Assert.Equal(8, controller.Selection.ExtentOffset);

        // Continue to move past the original base, which will cause the selection
        // to invert back to the original orientation.
        gesture.MoveTo(TextOffsetToPosition(tester, 9));
        tester.PumpAndSettle();
        Assert.Equal(8, controller.Selection.BaseOffset);
        Assert.Equal(9, controller.Selection.ExtentOffset);

        // Continuing to select in this direction selects just like it did
        // originally.
        gesture.MoveTo(TextOffsetToPosition(tester, 24));
        tester.PumpAndSettle();
        Assert.Equal(8, controller.Selection.BaseOffset);
        Assert.Equal(24, controller.Selection.ExtentOffset);

        // Releasing the shift key has no effect; the selection continues as the
        // mouse continues to move.
        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
        Assert.Equal(8, controller.Selection.BaseOffset);
        Assert.Equal(24, controller.Selection.ExtentOffset);
        gesture.MoveTo(TextOffsetToPosition(tester, 26));
        tester.PumpAndSettle();
        Assert.Equal(8, controller.Selection.BaseOffset);
        Assert.Equal(26, controller.Selection.ExtentOffset);

        gesture.Up();
        Assert.Equal(8, controller.Selection.BaseOffset);
        Assert.Equal(26, controller.Selection.ExtentOffset);
    }

    [Theory(DisplayName = "can shift + tap + drag to select with a keyboard (non-Apple platforms)")]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Windows)]
    public void CanShiftTapDragToSelectWithAKeyboardNonApplePlatforms(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        bool isTargetPlatformMobile = PlatformDefaults.TargetPlatform == TargetPlatform.Android
            || PlatformDefaults.TargetPlatform == TargetPlatform.Fuchsia;
        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new MaterialWidget(child: new Center(child: new TextField(controller: controller)))));

        tester.TapAt(TextOffsetToPosition(tester, 8));
        tester.PumpAndSettle();
        Assert.Equal(8, controller.Selection.BaseOffset);
        Assert.Equal(8, controller.Selection.ExtentOffset);

        tester.Pump(GestureConstants.DoubleTapTimeout);
        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(tester, 23), kind: PointerDeviceKind.Mouse);
        tester.PumpAndSettle();
        if (isTargetPlatformMobile)
        {
            gesture.Up();
            // Not a double tap + drag.
            tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);
        }

        Assert.Equal(8, controller.Selection.BaseOffset);
        Assert.Equal(23, controller.Selection.ExtentOffset);

        // Expand the selection a bit.
        if (isTargetPlatformMobile)
        {
            gesture.Down(TextOffsetToPosition(tester, 23));
            tester.PumpAndSettle();
        }

        gesture.MoveTo(TextOffsetToPosition(tester, 28));
        tester.PumpAndSettle();
        Assert.Equal(8, controller.Selection.BaseOffset);
        Assert.Equal(28, controller.Selection.ExtentOffset);

        // Move back to the original selection.
        gesture.MoveTo(TextOffsetToPosition(tester, 23));
        tester.PumpAndSettle();
        Assert.Equal(8, controller.Selection.BaseOffset);
        Assert.Equal(23, controller.Selection.ExtentOffset);

        // Collapse the selection.
        gesture.MoveTo(TextOffsetToPosition(tester, 8));
        tester.PumpAndSettle();
        Assert.Equal(8, controller.Selection.BaseOffset);
        Assert.Equal(8, controller.Selection.ExtentOffset);

        // Invert the selection. The original selection is not restored like on iOS
        // and Mac.
        gesture.MoveTo(TextOffsetToPosition(tester, 7));
        tester.PumpAndSettle();
        Assert.Equal(8, controller.Selection.BaseOffset);
        Assert.Equal(7, controller.Selection.ExtentOffset);

        // Continuing to move in the inverted direction expands the selection.
        gesture.MoveTo(TextOffsetToPosition(tester, 4));
        tester.PumpAndSettle();
        Assert.Equal(8, controller.Selection.BaseOffset);
        Assert.Equal(4, controller.Selection.ExtentOffset);

        // Move back to the original base.
        gesture.MoveTo(TextOffsetToPosition(tester, 8));
        tester.PumpAndSettle();
        Assert.Equal(8, controller.Selection.BaseOffset);
        Assert.Equal(8, controller.Selection.ExtentOffset);

        // Continue to move past the original base.
        gesture.MoveTo(TextOffsetToPosition(tester, 9));
        tester.PumpAndSettle();
        Assert.Equal(8, controller.Selection.BaseOffset);
        Assert.Equal(9, controller.Selection.ExtentOffset);

        // Continuing to select in this direction selects just like it did
        // originally.
        gesture.MoveTo(TextOffsetToPosition(tester, 24));
        tester.PumpAndSettle();
        Assert.Equal(8, controller.Selection.BaseOffset);
        Assert.Equal(24, controller.Selection.ExtentOffset);

        // Releasing the shift key has no effect; the selection continues as the
        // mouse continues to move.
        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
        Assert.Equal(8, controller.Selection.BaseOffset);
        Assert.Equal(24, controller.Selection.ExtentOffset);
        gesture.MoveTo(TextOffsetToPosition(tester, 26));
        tester.PumpAndSettle();
        Assert.Equal(8, controller.Selection.BaseOffset);
        Assert.Equal(26, controller.Selection.ExtentOffset);

        gesture.Up();
        Assert.Equal(8, controller.Selection.BaseOffset);
        Assert.Equal(26, controller.Selection.ExtentOffset);
    }

    [Theory(DisplayName = "can shift + tap + drag to select with a keyboard, reversed (Apple platforms)")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void CanShiftTapDragToSelectWithAKeyboardReversedApplePlatforms(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        bool isTargetPlatformMobile = PlatformDefaults.TargetPlatform == TargetPlatform.IOS;
        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new MaterialWidget(child: new Center(child: new TextField(controller: controller)))));

        // Make a selection from right to left.
        tester.TapAt(TextOffsetToPosition(tester, 23));
        tester.PumpAndSettle();
        Assert.Equal(23, controller.Selection.BaseOffset);
        Assert.Equal(23, controller.Selection.ExtentOffset);
        tester.Pump(GestureConstants.DoubleTapTimeout);
        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(tester, 8), kind: PointerDeviceKind.Mouse);
        if (isTargetPlatformMobile)
        {
            gesture.Up();
        }

        tester.PumpAndSettle();
        Assert.Equal(23, controller.Selection.BaseOffset);
        Assert.Equal(8, controller.Selection.ExtentOffset);

        // Expand the selection a bit.
        if (isTargetPlatformMobile)
        {
            gesture.Down(TextOffsetToPosition(tester, 7));
        }

        gesture.MoveTo(TextOffsetToPosition(tester, 5));
        tester.PumpAndSettle();
        Assert.Equal(23, controller.Selection.BaseOffset);
        Assert.Equal(5, controller.Selection.ExtentOffset);

        // Move back to the original selection.
        gesture.MoveTo(TextOffsetToPosition(tester, 8));
        tester.PumpAndSettle();
        Assert.Equal(23, controller.Selection.BaseOffset);
        Assert.Equal(8, controller.Selection.ExtentOffset);

        // Collapse the selection.
        gesture.MoveTo(TextOffsetToPosition(tester, 23));
        tester.PumpAndSettle();
        Assert.Equal(23, controller.Selection.BaseOffset);
        Assert.Equal(23, controller.Selection.ExtentOffset);

        // Invert the selection. The base jumps to the original extent.
        gesture.MoveTo(TextOffsetToPosition(tester, 24));
        tester.PumpAndSettle();
        Assert.Equal(8, controller.Selection.BaseOffset);
        Assert.Equal(24, controller.Selection.ExtentOffset);

        // Continuing to move in the inverted direction expands the selection.
        gesture.MoveTo(TextOffsetToPosition(tester, 27));
        tester.PumpAndSettle();
        Assert.Equal(8, controller.Selection.BaseOffset);
        Assert.Equal(27, controller.Selection.ExtentOffset);

        // Move back to the original base.
        gesture.MoveTo(TextOffsetToPosition(tester, 23));
        tester.PumpAndSettle();
        Assert.Equal(8, controller.Selection.BaseOffset);
        Assert.Equal(23, controller.Selection.ExtentOffset);

        // Continue to move past the original base, which will cause the selection
        // to invert back to the original orientation.
        gesture.MoveTo(TextOffsetToPosition(tester, 22));
        tester.PumpAndSettle();
        Assert.Equal(23, controller.Selection.BaseOffset);
        Assert.Equal(22, controller.Selection.ExtentOffset);

        // Continuing to select in this direction selects just like it did
        // originally.
        gesture.MoveTo(TextOffsetToPosition(tester, 16));
        tester.PumpAndSettle();
        Assert.Equal(23, controller.Selection.BaseOffset);
        Assert.Equal(16, controller.Selection.ExtentOffset);

        // Releasing the shift key has no effect; the selection continues as the
        // mouse continues to move.
        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
        Assert.Equal(23, controller.Selection.BaseOffset);
        Assert.Equal(16, controller.Selection.ExtentOffset);
        gesture.MoveTo(TextOffsetToPosition(tester, 14));
        tester.PumpAndSettle();
        Assert.Equal(23, controller.Selection.BaseOffset);
        Assert.Equal(14, controller.Selection.ExtentOffset);

        gesture.Up();
        Assert.Equal(23, controller.Selection.BaseOffset);
        Assert.Equal(14, controller.Selection.ExtentOffset);
    }

    [Theory(DisplayName = "can shift + tap + drag to select with a keyboard, reversed (non-Apple platforms)")]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Windows)]
    public void CanShiftTapDragToSelectWithAKeyboardReversedNonApplePlatforms(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        bool isTargetPlatformMobile = PlatformDefaults.TargetPlatform == TargetPlatform.Android
            || PlatformDefaults.TargetPlatform == TargetPlatform.Fuchsia;
        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new MaterialWidget(child: new Center(child: new TextField(controller: controller)))));

        // Make a selection from right to left.
        tester.TapAt(TextOffsetToPosition(tester, 23));
        tester.PumpAndSettle();
        Assert.Equal(23, controller.Selection.BaseOffset);
        Assert.Equal(23, controller.Selection.ExtentOffset);
        tester.Pump(GestureConstants.DoubleTapTimeout);
        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(tester, 8), kind: PointerDeviceKind.Mouse);
        tester.PumpAndSettle();
        if (isTargetPlatformMobile)
        {
            gesture.Up();
            // Not a double tap + drag.
            tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);
        }

        Assert.Equal(23, controller.Selection.BaseOffset);
        Assert.Equal(8, controller.Selection.ExtentOffset);

        // Expand the selection a bit.
        if (isTargetPlatformMobile)
        {
            gesture.Down(TextOffsetToPosition(tester, 8));
            tester.PumpAndSettle();
        }

        gesture.MoveTo(TextOffsetToPosition(tester, 5));
        tester.PumpAndSettle();
        Assert.Equal(23, controller.Selection.BaseOffset);
        Assert.Equal(5, controller.Selection.ExtentOffset);

        // Move back to the original selection.
        gesture.MoveTo(TextOffsetToPosition(tester, 8));
        tester.PumpAndSettle();
        Assert.Equal(23, controller.Selection.BaseOffset);
        Assert.Equal(8, controller.Selection.ExtentOffset);

        // Collapse the selection.
        gesture.MoveTo(TextOffsetToPosition(tester, 23));
        tester.PumpAndSettle();
        Assert.Equal(23, controller.Selection.BaseOffset);
        Assert.Equal(23, controller.Selection.ExtentOffset);

        // Invert the selection. The selection is not restored like it would be on
        // iOS and Mac.
        gesture.MoveTo(TextOffsetToPosition(tester, 24));
        tester.PumpAndSettle();
        Assert.Equal(23, controller.Selection.BaseOffset);
        Assert.Equal(24, controller.Selection.ExtentOffset);

        // Continuing to move in the inverted direction expands the selection.
        gesture.MoveTo(TextOffsetToPosition(tester, 27));
        tester.PumpAndSettle();
        Assert.Equal(23, controller.Selection.BaseOffset);
        Assert.Equal(27, controller.Selection.ExtentOffset);

        // Move back to the original base.
        gesture.MoveTo(TextOffsetToPosition(tester, 23));
        tester.PumpAndSettle();
        Assert.Equal(23, controller.Selection.BaseOffset);
        Assert.Equal(23, controller.Selection.ExtentOffset);

        // Continue to move past the original base.
        gesture.MoveTo(TextOffsetToPosition(tester, 22));
        tester.PumpAndSettle();
        Assert.Equal(23, controller.Selection.BaseOffset);
        Assert.Equal(22, controller.Selection.ExtentOffset);

        // Continuing to select in this direction selects just like it did
        // originally.
        gesture.MoveTo(TextOffsetToPosition(tester, 16));
        tester.PumpAndSettle();
        Assert.Equal(23, controller.Selection.BaseOffset);
        Assert.Equal(16, controller.Selection.ExtentOffset);

        // Releasing the shift key has no effect; the selection continues as the
        // mouse continues to move.
        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
        Assert.Equal(23, controller.Selection.BaseOffset);
        Assert.Equal(16, controller.Selection.ExtentOffset);
        gesture.MoveTo(TextOffsetToPosition(tester, 14));
        tester.PumpAndSettle();
        Assert.Equal(23, controller.Selection.BaseOffset);
        Assert.Equal(14, controller.Selection.ExtentOffset);

        gesture.Up();
        Assert.Equal(23, controller.Selection.BaseOffset);
        Assert.Equal(14, controller.Selection.ExtentOffset);
    }

    [Fact(DisplayName = "Right click focus Can right click to focus multiple times")]
    public void RightClickFocusCanRightClickToFocusMultipleTimes()
    {
        FrameworkDartTester tester = Tester;
        // Regression test for https://github.com/flutter/flutter/pull/103228
        FocusNode focusNode1 = NewFocusNode();
        FocusNode focusNode2 = NewFocusNode();
        var key1 = new UniqueKey();
        var key2 = new UniqueKey();
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Column(children: [
                        new TextField(key: key1, focusNode: focusNode1),
                        new SizedBox(height: 100.0),
                        new TextField(key: key2, focusNode: focusNode2)
                    ]))));

        // Interact with the field to establish the input connection.
        tester.TapAt(tester.GetCenter(Find.ByKey(key1)), buttons: PointerButtons.Secondary);
        tester.Pump();

        Assert.True(focusNode1.HasFocus);
        Assert.False(focusNode2.HasFocus);

        tester.TapAt(tester.GetCenter(Find.ByKey(key2)), buttons: PointerButtons.Secondary);
        tester.Pump();

        Assert.False(focusNode1.HasFocus);
        Assert.True(focusNode2.HasFocus);

        tester.TapAt(tester.GetCenter(Find.ByKey(key1)), buttons: PointerButtons.Secondary);
        tester.Pump();

        Assert.True(focusNode1.HasFocus);
        Assert.False(focusNode2.HasFocus);
    }

    [Theory(DisplayName = "Right click focus Can right click to focus on previously selected word on Apple platforms")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void RightClickFocusCanRightClickToFocusOnPreviouslySelectedWordOnApplePlatforms(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        FocusNode focusNode1 = NewFocusNode();
        FocusNode focusNode2 = NewFocusNode();
        TextEditingController controller = NewTextEditingController(text: "first second");
        var key1 = new UniqueKey();
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Column(children: [
                        new TextField(key: key1, controller: controller, focusNode: focusNode1),
                        new Focus(focusNode: focusNode2, child: new Text("focusable"))
                    ]))));

        // Interact with the field to establish the input connection.
        tester.TapAt(tester.GetCenter(Find.ByKey(key1)), buttons: PointerButtons.Secondary);
        tester.Pump();

        Assert.True(focusNode1.HasFocus);
        Assert.False(focusNode2.HasFocus);

        // Select the second word.
        controller.Selection = new TextSelection(BaseOffset: 6, ExtentOffset: 12);
        tester.Pump();

        Assert.True(focusNode1.HasFocus);
        Assert.False(focusNode2.HasFocus);
        Assert.False(controller.Selection.IsCollapsed);
        Assert.Equal(6, controller.Selection.BaseOffset);
        Assert.Equal(12, controller.Selection.ExtentOffset);

        // Unfocus the first field.
        focusNode2.RequestFocus();
        tester.PumpAndSettle();

        Assert.False(focusNode1.HasFocus);
        Assert.True(focusNode2.HasFocus);

        // Right click the second word in the first field, which is still selected
        // even though the selection is not visible.
        tester.TapAt(TextOffsetToPosition(tester, 8), buttons: PointerButtons.Secondary);
        tester.Pump();

        Assert.True(focusNode1.HasFocus);
        Assert.False(focusNode2.HasFocus);
        Assert.Equal(6, controller.Selection.BaseOffset);
        Assert.Equal(12, controller.Selection.ExtentOffset);

        // Select everything.
        controller.Selection = new TextSelection(BaseOffset: 0, ExtentOffset: 12);
        tester.Pump();

        Assert.True(focusNode1.HasFocus);
        Assert.False(focusNode2.HasFocus);
        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(12, controller.Selection.ExtentOffset);

        // Unfocus the first field.
        focusNode2.RequestFocus();
        tester.PumpAndSettle();

        // Right click the first word in the first field.
        tester.TapAt(TextOffsetToPosition(tester, 2), buttons: PointerButtons.Secondary);
        tester.Pump();

        Assert.True(focusNode1.HasFocus);
        Assert.False(focusNode2.HasFocus);
        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(5, controller.Selection.ExtentOffset);
    }

    [Fact(DisplayName = "Right click focus Right clicking cannot request focus if canRequestFocus is false")]
    public void RightClickFocusRightClickingCannotRequestFocusIfCanRequestFocusIsFalse()
    {
        FrameworkDartTester tester = Tester;
        FocusNode focusNode = NewFocusNode();
        var key = new UniqueKey();
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Column(children: [
                        new TextField(key: key, focusNode: focusNode, canRequestFocus: false)]))));

        tester.TapAt(tester.GetCenter(Find.ByKey(key)), buttons: PointerButtons.Secondary);
        tester.Pump();

        Assert.False(focusNode.HasFocus);
    }

    [Fact(DisplayName = "entering text does not scroll a surrounding PageView")]
    public void EnteringTextDoesNotScrollASurroundingPageView()
    {
        FrameworkDartTester tester = Tester;
        // regression test for https://github.com/flutter/flutter/issues/19523
        var pageController = new PageController(initialPage: 1);
        var controller = new TextEditingController();
        AddTearDown(pageController.Dispose);
        AddTearDown(controller.Dispose);

        tester.PumpWidget(
            new MaterialApp(
                home: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new Directionality(
                        textDirection: TextDirection.Ltr,
                        child: new MaterialWidget(
                            child: new PageView(
                                controller: pageController,
                                children: [
                                    new Container(color: MaterialColors.Red),
                                    new ColoredBox(
                                        color: MaterialColors.Green,
                                        child: new TextField(controller: controller)),
                                    new Container(color: MaterialColors.Red)
                                ]))))));

        tester.ShowKeyboard(Find.ByType<EditableText>());
        tester.PumpAndSettle();
        Assert.Equal("", controller.Text);
        tester.TestTextInput.EnterText("H");
        int frames = tester.PumpAndSettle();

        // The text input should not trigger any animations, which would indicate
        // that the surrounding PageView is incorrectly scrolling back-and-forth.
        Assert.Equal(1, frames);

        Assert.Equal("H", controller.Text);
    }
}
