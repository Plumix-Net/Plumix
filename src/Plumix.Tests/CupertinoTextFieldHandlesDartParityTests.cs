using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: cupertino_ui/test/text_field_test.dart (cupertino_ui 1.1.7), its selection handle, toolbar,
// right click, magnifier, spell check and floating cursor tests.

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoTextFieldHandlesDartParityTests : CupertinoTextFieldDartTestBase
{
    private const string AbcDefGhi = "abc def ghi";
    private const string HouseText = "a big house\njumped over a mouse\nOne more line yay";
    private const string LongText = "aaaaaaaaaaaaaaaaaaaaaaaaaaa bbbbbbbbbbbbbbbbbbbbbbbbbbb";

    private readonly Widget _fakeMagnifier = new Container(key: new UniqueKey());
    private ValueNotifier<MagnifierInfo>? _magnifierInfo;

    private TextMagnifierConfiguration FakeMagnifier => new(magnifierBuilder: (_, _, info) =>
    {
        _magnifierInfo = info;
        return _fakeMagnifier;
    });

    private Offset MagnifierPosition => _magnifierInfo!.Value.GlobalGesturePosition;

    private void ExpectMagnifier(bool shown) => Finds.NWidgets(Find.ByKey(_fakeMagnifier.Key!), shown ? 1 : 0);

    private void DoubleTap(int index)
    {
        Offset position = TextOffsetToPosition(index);
        Tester.TapAt(position);
        Tester.Pump(Ms(50));
        Tester.TapAt(position);
        Tester.PumpAndSettle();
    }

    private void RightClick(TestGesture gesture, Offset at)
    {
        Click(gesture, at);
        Tester.PumpAndSettle();
    }

    // Handles.

    [Theory(DisplayName = "Cannot drag one handle past the other on non-Apple platform / Can drag one handle past the "
        + "other on iOS")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    [InlineData(TargetPlatform.IOS)]
    public void DragOneHandlePastTheOther(TargetPlatform platform)
    {
        SetPlatform(platform);
        TextEditingController controller = NewController(AbcDefGhi);
        Tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoTextField(
            dragStartBehavior: DragStartBehavior.Down,
            controller: controller,
            selectionControls: CupertinoTextSelectionHandleControls.Instance,
            style: new TextStyle(FontSize: 10.0)))));
        // Double tap on 'e' to select 'def'.
        DoubleTap(5);
        ExpectSelection(controller, 4, 7);
        // On Mac, the toolbar blocks the drag on the right handle, so hide it.
        EditableState.HideToolbar(false);
        Tester.PumpAndSettle();

        // Drag the right handle until there's only 1 char selected.
        TestGesture gesture = StartGesture(Endpoints(controller.Selection)[1]);
        Tester.Pump();
        gesture.MoveTo(TextOffsetToPosition(5));
        Tester.Pump();
        ExpectSelection(controller, 4, 5);
        // The selection doesn't move beyond the left handle, or it is inverted on iOS.
        gesture.MoveTo(TextOffsetToPosition(2));
        Tester.Pump();
        gesture.Up();
        Tester.Pump();
        ExpectSelection(controller, 4, IsIOS ? 2 : 5);
    }

    [Theory(DisplayName = "assertion error is not thrown when attempting to drag both selection handles / Can only "
        + "drag one handle at a time on iOS / Can drag both selection handles at a time on Android")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.Android)]
    public void DragBothHandles(TargetPlatform platform)
    {
        SetPlatform(platform);
        TextEditingController controller = PumpField(
            AbcDefGhi,
            fontSize: 10.0,
            dragStartBehavior: DragStartBehavior.Down);
        DoubleTap(5);
        ExpectSelection(controller, 4, 7);
        IReadOnlyList<Offset> endpoints = Endpoints(controller.Selection);

        // Drag the end handle until it's selecting 2 more characters.
        TestGesture endGesture = StartGesture(endpoints[1]);
        Tester.Pump();
        endGesture.MoveTo(TextOffsetToPosition(9));
        Tester.Pump();
        ExpectSelection(controller, 4, 9);

        // Attempt to drag the start handle to the start of the text.
        TestGesture startGesture = StartGesture(endpoints[0]);
        Tester.Pump();
        startGesture.MoveTo(TextOffsetToPosition(0));
        Tester.Pump();
        startGesture.Up();
        Tester.Pump();
        int start = IsIOS ? 4 : 0;

        // Drag the end handle to the end of the text after releasing the start handle.
        endGesture.MoveTo(TextOffsetToPosition(11));
        Tester.Pump();
        endGesture.Up();
        Tester.Pump();
        Assert.Null(Tester.TakeException());
        ExpectSelection(controller, start, 11);
    }

    [Theory(DisplayName = "Dragging between multiple lines keeps the contact point at the same place on the handle on "
        + "Android / on iOS")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    public void DraggingBetweenLinesKeepsTheContactPoint(TargetPlatform platform)
    {
        SetPlatform(platform);
        TextEditingController controller = PumpField(
            HouseText,
            maxLines: 3,
            minLines: 3,
            dragStartBehavior: DragStartBehavior.Down);
        double lineHeight = FindRenderEditable().PreferredLineHeight;
        var line = new Offset(0.0, lineHeight + 3.0);
        void ExpectOrdered(int start, int end) => ExpectSelection(controller, start, end);

        // Double tap to select 'over'.
        TestGesture gesture = StartGesture(TextOffsetToPosition(HouseText.IndexOf('v')));
        Tester.Pump();
        gesture.Up();
        Tester.Pump();
        Tester.Pump(Ms(200)); // skip past the frame where the opacity is zero
        Click(gesture, TextOffsetToPosition(HouseText.IndexOf('v')));
        Tester.Pump();
        ExpectOrdered(19, 23);

        // Drag the right handle 4 letters to the right. The adjustment moves the tap from the text position to the
        // handle.
        var endAdjustment = new Offset(1.0, 6.0);
        Offset End() => Endpoints(controller.Selection)[1] + endAdjustment;
        DragHandle(End(), TextOffsetToPosition(27) + endAdjustment);
        ExpectOrdered(19, 27);
        // Drag the right handle down one line, and back up.
        DragHandle(End(), End() + line);
        ExpectOrdered(19, 47);
        DragHandle(End(), End() - line);
        ExpectOrdered(19, 27);

        // Drag the left handle 4 letters to the left. On iOS the handles get inverted: the end is the base.
        Offset startAdjustment = new(-1.0, IsIOS ? -lineHeight + 6.0 : 6.0);
        Offset Start() => Endpoints(controller.Selection)[0] + startAdjustment;
        void ExpectDragged(int start, int end) =>
            ExpectSelection(controller, IsIOS ? end : start, IsIOS ? start : end);
        DragHandle(Start(), TextOffsetToPosition(15) + startAdjustment);
        ExpectDragged(15, 27);
        // Drag the left handle up one line, and back down.
        DragHandle(Start(), Start() - (IsIOS ? line : line * 2));
        ExpectDragged(3, 27);
        Offset from = Start();
        if (IsIOS)
        {
            DragHandle(from, from + line);
        }
        else
        {
            // Move handle up a small extra distance first, as upstream.
            DragHandle(from, from - line, from + line);
        }

        ExpectDragged(15, 27);
    }

    [Theory(DisplayName = "Can drag the left / right handle while the right / left handle remains off-screen")]
    [InlineData(true)]
    [InlineData(false)]
    public void DragAHandleWhileTheOtherIsOffScreen(bool left)
    {
        ScrollController scrollController = NewScrollController();
        TextEditingController controller = PumpField(
            LongText,
            scrollController: scrollController,
            dragStartBehavior: DragStartBehavior.Down);
        // Double tap to select a word, and scroll so that one of its ends is off-screen.
        DoubleTap(left ? 28 : 0);
        TextSelection selection = left ? new TextSelection(28, LongText.Length) : new TextSelection(0, 27);
        Assert.Equal(selection, controller.Selection);
        scrollController.JumpTo(left ? 0 : 800);
        Tester.PumpAndSettle();
        IReadOnlyList<Offset> endpoints = Endpoints(selection);
        Rect field = Tester.GetRect(Field);
        Offset visible = endpoints[left ? 0 : 1];
        Assert.InRange(visible.Dx, field.Left, field.Right);
        Assert.False(endpoints[left ? 1 : 0].Dx >= field.Left && endpoints[left ? 1 : 0].Dx <= field.Right);

        double before = scrollController.Offset;
        int to = left ? 25 : 50;
        DragHandle(visible + new Offset(left ? -1.0 : 1.0, 1.0), TextOffsetToPosition(to));
        ExpectSelection(controller, left ? to : 0, left ? LongText.Length : to);
        // The scroll offset of the text field should stay the same.
        Assert.Equal(before, scrollController.Offset);
    }

    [Fact(DisplayName = "Can drag handles to change selection correctly in multiline")]
    public void DragHandlesInMultiline()
    {
        const string text = "First line of text is\nSecond line goes until\nThird line of stuff";
        TextEditingController controller = NewController();
        Tester.PumpWidget(new CupertinoApp(
            debugShowCheckedModeBanner: false,
            home: new CupertinoPageScaffold(child: new CupertinoTextField(
                dragStartBehavior: DragStartBehavior.Down,
                controller: controller,
                style: new TextStyle(Color: new Color(0xFF000000), FontSize: 34.0),
                maxLines: 3))));
        Tester.EnterText(Field, text);
        Tester.Pump();
        Tester.PumpAndSettle(Ms(200));
        // Double tap on the 'n' in 'until' to select the word.
        DoubleTap(text.IndexOf("until", StringComparison.Ordinal) + 1);
        // Skip past the frame where the opacity is zero.
        Tester.Pump(Ms(200));
        ExpectSelection(controller, 39, 44);
        IReadOnlyList<Offset> endpoints = Endpoints(controller.Selection);
        var toMiddle = new Offset(0.0, -FindRenderEditable().PreferredLineHeight / 2);
        // Drag the left handle to just after 'Second', still on the second line.
        DragHandle(endpoints[0] + toMiddle, TextOffsetToPosition(28) + toMiddle);
        ExpectSelection(controller, 28, 44);
        // Drag the right handle to just after 'goes', still on the second line.
        DragHandle(endpoints[1] + toMiddle, TextOffsetToPosition(38) + toMiddle);
        ExpectSelection(controller, 28, 38);
        TapText("Cut");
        Tester.Pump();
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal("First line of text is\nSecond until\nThird line of stuff", controller.Text);
    }

    [Theory(DisplayName = "Tap does not show handles nor toolbar / Long press shows toolbar but not handles / Double "
        + "tap shows handles and toolbar if selection is not collapsed / Double tap shows toolbar but not handles if "
        + "selection is collapsed / Mouse long press / Mouse double tap does not show handles nor toolbar")]
    [InlineData("tap", false, false)]
    [InlineData("longPress", false, true)]
    [InlineData("doubleTapWord", true, true)]
    [InlineData("doubleTapEnd", false, true)]
    [InlineData("mouseLongPress", false, false)]
    [InlineData("mouseDoubleTap", false, false)]
    public void HandlesAndToolbarVisibility(string gesture, bool handles, bool toolbar)
    {
        TextEditingController controller = PumpField(AbcDefGhi);
        void TwoTaps(int index, PointerDeviceKind kind = PointerDeviceKind.Touch)
        {
            Offset position = TextOffsetToPosition(index);
            Tester.TapAt(position, kind: kind);
            Tester.Pump(Ms(50));
            Tester.TapAt(position, kind: kind);
        }

        switch (gesture)
        {
            case "tap":
                Tester.Tap(Field);
                break;
            case "longPress":
                Tester.LongPress(Field);
                Assert.True(controller.Selection.IsCollapsed);
                break;
            case "doubleTapWord":
                TwoTaps(9);
                break;
            case "doubleTapEnd":
                TwoTaps(11);
                break;
            case "mouseLongPress":
                TestGesture press = StartGesture(Tester.GetCenter(Field), PointerDeviceKind.Mouse);
                Tester.Pump(Seconds(2));
                press.Up();
                break;
            case "mouseDoubleTap":
                TwoTaps(11, PointerDeviceKind.Mouse);
                Tester.Pump();
                Assert.False(EditableState.SelectionOverlay!.ToolbarIsVisible);
                TwoTaps(9, PointerDeviceKind.Mouse);
                break;
        }

        Tester.Pump();
        Assert.Equal(handles, EditableState.SelectionOverlay!.HandlesAreVisible);
        Assert.Equal(toolbar, EditableState.SelectionOverlay!.ToolbarIsVisible);
    }

    // Toolbar buttons.

    [Fact(DisplayName = "Live Text button shows and hides correctly when LiveTextStatus changes")]
    public void LiveTextButton()
    {
        SetPlatform(TargetPlatform.IOS);
        var liveText = new LiveTextInputTester();
        AddTearDown(liveText.Dispose);
        FocusNode focusNode = NewFocusNode();
        liveText.MockLiveTextInputEnabled = true;
        PumpField("", focusNode: focusNode);
        focusNode.RequestFocus();
        Tester.PumpAndSettle();
        Tester.LongPress(Find.ByType<EditableText>());
        Tester.PumpAndSettle();
        Finds.OneWidget(TextFieldDartTestBase.FindLiveTextButton());

        liveText.MockLiveTextInputEnabled = false;
        Tester.LongPress(Find.ByType<EditableText>());
        Tester.PumpAndSettle();
        Finds.Nothing(TextFieldDartTestBase.FindLiveTextButton());
    }

    [Theory(DisplayName = "Look Up shows up on iOS only / Search Web shows up on iOS only / Share shows up on iOS and "
        + "Android")]
    [InlineData(TargetPlatform.IOS, "Look Up", "LookUp.invoke", true)]
    [InlineData(TargetPlatform.Android, "Look Up", "LookUp.invoke", false)]
    [InlineData(TargetPlatform.IOS, "Search Web", "SearchWeb.invoke", true)]
    [InlineData(TargetPlatform.Android, "Search Web", "SearchWeb.invoke", false)]
    [InlineData(TargetPlatform.IOS, "Share...", "Share.invoke", true)]
    [InlineData(TargetPlatform.Android, "Share...", "Share.invoke", true)]
    public void PlatformTextButtons(TargetPlatform platform, string label, string method, bool shown)
    {
        SetPlatform(platform);
        using var channel = new MockMethodCallHandler(SystemChannels.Platform);
        TextEditingController controller = PumpField("Test");
        // Long press to put the cursor after the "s".
        Tester.LongPressAt(TextOffsetToPosition(3));
        Tester.PumpAndSettle();
        // Double tap on the same location to select the word around the cursor.
        DoubleTap(3);
        ExpectSelection(controller, 0, 4);
        Finds.NWidgets(Find.Text(label), shown ? 1 : 0);
        if (shown)
        {
            TapText(label);
            MethodCall call = Assert.Single(channel.Log, call => call.Method == method);
            Assert.Equal("Test", call.Arguments);
        }
    }

    [Fact(DisplayName = "can use the desktop cut/copy/paste buttons on Mac")]
    public void DesktopCutCopyPasteOnMac()
    {
        SetPlatform(TargetPlatform.MacOS);
        TextEditingController controller = NewController("blah1 blah2");
        Tester.PumpWidget(new CupertinoApp(home: new Center(child: new ConstrainedBox(
            BoxConstraints.Loose(new Size(400, 200)),
            child: new CupertinoTextField(controller: controller)))));
        // Initially, the menu is not shown and there is no selection.
        ExpectNoToolbar();
        ExpectSelection(controller, -1);
        Offset midBlah1 = TextOffsetToPosition(2);

        // Right clicking shows the menu.
        TestGesture gesture = NewGesture(PointerDeviceKind.Mouse, PointerButtons.Secondary);
        RightClick(gesture, midBlah1);
        ExpectSelection(controller, 0, 5);
        ExpectToolbarForPartialSelection();

        // Copy the first word.
        TapTextAndSettle("Copy");
        Assert.Equal("blah1 blah2", controller.Text);
        ExpectSelection(controller, 0, 5);
        ExpectNoToolbar();

        // Paste it at the end.
        RightClick(gesture, TextOffsetToPosition(controller.Text.Length));
        Assert.Equal(TextSelection.Collapsed(11, TextAffinity.Upstream), controller.Selection);
        ExpectToolbarForCollapsedSelection();
        TapTextAndSettle("Paste");
        Assert.Equal("blah1 blah2blah1", controller.Text);
        Assert.Equal(TextSelection.Collapsed(16), controller.Selection);

        // Cut the first word.
        RightClick(gesture, midBlah1);
        ExpectToolbarForPartialSelection();
        ExpectSelection(controller, 0, 5);
        TapTextAndSettle("Cut");
        Assert.Equal(" blah2blah1", controller.Text);
        Assert.Equal(TextSelection.Collapsed(0), controller.Selection);
        ExpectNoToolbar();
    }

    [Theory(DisplayName = "text field toolbar options correctly changes options on Apple Platforms / on non-Apple "
        + "platforms")]
    [MemberData(nameof(AllPlatforms))]
    public void ToolbarOptionsChangeTheToolbar(TargetPlatform platform)
    {
        SetPlatform(platform);
        TextEditingController controller = NewController(Atwater);
        Tester.PumpWidget(new CupertinoApp(home: new Column(children:
        [
            new CupertinoTextField(
                autofocus: IsApple,
                controller: controller,
                toolbarOptions: new ToolbarOptions(Copy: true)),
        ])));
        Tester.Pump();
        DoubleTap(10);
        ExpectSelection(controller, 8, 12);
        // Selected text shows 'Copy'.
        Finds.NWidgets(Find.ByType<CupertinoButton>(), 1);
        Finds.OneWidget(Find.Text("Copy"));
    }

    [Fact(DisplayName = "Read only text field")]
    public void ReadOnlyTextField()
    {
        TextEditingController controller = NewController("readonly");
        Tester.PumpWidget(new CupertinoApp(home: new Column(children:
            [new CupertinoTextField(controller: controller, readOnly: true)])));
        // Read only text field cannot open keyboard.
        Tester.ShowKeyboard(Field);
        Assert.False(Tester.TestTextInput.HasAnyClients);
        Tester.LongPressAt(Tester.GetTopRight(Find.Text("readonly")));
        Tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Paste"));
        Finds.Nothing(Find.Text("Cut"));
        TapText("Select All");
        Tester.Pump();
        Finds.OneWidget(Find.Text("Copy"));
        Finds.Nothing(Find.Text("Paste"));
        Finds.Nothing(Find.Text("Cut"));
    }

    [Fact(DisplayName = "copy paste")]
    public void CopyPaste()
    {
        Tester.PumpWidget(new CupertinoApp(home: new Column(children:
        [
            new CupertinoTextField(placeholder: "field 1"),
            new CupertinoTextField(placeholder: "field 2"),
        ])));
        const string text = "j'aime la poutine";
        Tester.EnterText(Find.WidgetWithText<CupertinoTextField>("field 1"), text);
        Tester.Pump();
        // Tap an area inside the EditableText but with no text.
        Tester.LongPressAt(Tester.GetTopRight(Find.Text(text)));
        Tester.PumpAndSettle();
        Tester.Pump(Ms(200));
        TapText("Select All");
        Tester.Pump();
        Tester.Pump(Ms(200));
        TapText("Cut");
        Tester.Pump();
        // Placeholder 1 is back since the text is cut.
        Finds.OneWidget(Find.Text("field 1"));
        Finds.OneWidget(Find.Text("field 2"));
        Tester.LongPress(Find.Text("field 2"));
        Tester.Pump();
        Tester.Pump(Ms(200));
        TapText("Paste");
        Tester.Pump();
        Finds.OneWidget(Find.Text("field 1"));
        Finds.OneWidget(Find.Text(text));
        // Placeholder 2 is not visible.
        Assert.False(Visibility.Of(Tester.Element(Find.Text("field 2"))));
    }

    // group('Text selection toolbar')

    private double PumpSmallField(string text, AlignmentGeometry alignment)
    {
        Tester.View.PhysicalSize = new Size(400, 400);
        Tester.View.DevicePixelRatio = 1;
        AddTearDown(Tester.View.Reset);
        TextEditingController controller = NewController(text);
        Tester.PumpWidget(new CupertinoApp(
            debugShowCheckedModeBanner: false,
            home: new CupertinoPageScaffold(child: new Align(
                alignment: alignment,
                child: SizedBox.Square(
                    dimension: 200.0,
                    child: new CupertinoTextField(controller: controller, maxLines: null))))));
        return FindRenderEditable().PreferredLineHeight;
    }

    /// <summary>The toolbar's clip path: its bounds, and a point just inside of its arrow's tip.</summary>
    private static void ExpectToolbarPath(
        double top,
        Offset? includes,
        Offset? excludes,
        double? left,
        double? right) =>
        PaintAssert.Paints(
            Find.ByType<CupertinoTextSelectionToolbar>(),
            PaintPattern.Paints.Something(call =>
            {
                if (call.Method != "clipPath")
                {
                    return false;
                }

                Rect bounds = call.Path!.GetBounds();
                return Math.Abs(bounds.Top - top) <= 0.01
                    && Math.Abs(bounds.Bottom - (top + 44)) <= 0.01
                    && (left is null ? bounds.Left >= 8 : Math.Abs(bounds.Left - left.Value) <= 0.01)
                    && (right is null ? bounds.Right <= 400 - 8 : Math.Abs(bounds.Right - right.Value) <= 0.01)
                    && (includes is null || call.Path.Contains(includes.Value))
                    && (excludes is null || !call.Path.Contains(excludes.Value));
            }));

    [Fact(DisplayName = "Collapsed selection works")]
    public void ToolbarOfACollapsedSelection()
    {
        // This is a regression test for https://github.com/flutter/flutter/issues/37046: the selection is near the
        // left, then the right edge; the arrow stays 26 from it.
        PumpSmallField("a", Alignment.TopLeft);
        FindRenderEditable().SelectPositionAt(TextOffsetToPosition(0), SelectionChangedCause.Tap);
        Assert.True(EditableState.ShowToolbar());
        Tester.PumpAndSettle();
        Offset bottomLeft = Endpoints(TextSelection.Collapsed(0))[0];
        ExpectToolbarPath(
            bottomLeft.Dy + 8,
            includes: new Offset(26.0, bottomLeft.Dy + 8.0 + 0.1),
            excludes: bottomLeft + new Offset(0, 8 + 0.1),
            left: 8,
            right: null);

        PumpSmallField(new string('a', 200), Alignment.TopRight);
        FindRenderEditable().SelectPositionAt(
            Tester.GetTopRight(Find.ByType<CupertinoApp>()),
            SelectionChangedCause.Tap);
        EditableState.ShowToolbar();
        Tester.PumpAndSettle();
        // -1 because we want to reach the end of the line, not the start of a new line.
        bottomLeft = Endpoints(
            TextSelection.Collapsed(FindRenderEditable().Selection!.Value.BaseOffset - 1))[0];
        ExpectToolbarPath(
            bottomLeft.Dy + 8,
            includes: new Offset(400 - 26.0, bottomLeft.Dy + 8 + 0.1),
            excludes: bottomLeft + new Offset(0, 8 + 0.1),
            left: null,
            right: 400 - 8);

        // Normal centered collapsed selection. The toolbar arrow should point down, and it should point exactly to
        // the caret.
        double lineHeight = PumpSmallField(new string('a', 200), Alignment.Center);
        FindRenderEditable().SelectPositionAt(
            Tester.GetCenter(Find.ByType<EditableText>()),
            SelectionChangedCause.Tap);
        EditableState.ShowToolbar();
        Tester.PumpAndSettle();
        bottomLeft = Endpoints(TextSelection.Collapsed(FindRenderEditable().Selection!.Value.BaseOffset))[0];
        ExpectToolbarPath(
            bottomLeft.Dy - 8 - lineHeight - 44,
            includes: bottomLeft + new Offset(0, -lineHeight - 8 - 0.1),
            excludes: null,
            left: null,
            right: null);
    }

    [Theory(DisplayName = "selecting multiple words works / selecting multiline works")]
    [InlineData(false)]
    [InlineData(true)]
    public void ToolbarOfARangeSelection(bool multiline)
    {
        string text = multiline
            ? string.Join('\n', Enumerable.Repeat("a  a  ", 20))
            : string.Join("  ", Enumerable.Repeat("a", 20));
        double lineHeight = PumpSmallField(text, Alignment.Center);
        int extent = multiline ? 10 : 4;
        FindRenderEditable().SelectPositionAt(
            TextOffsetToPosition(0),
            SelectionChangedCause.Tap,
            TextOffsetToPosition(extent));
        Assert.True(EditableState.ShowToolbar());
        Tester.PumpAndSettle();
        Offset start = Endpoints(TextSelection.Collapsed(0))[0];
        Offset end = Endpoints(TextSelection.Collapsed(extent))[0];
        // The arrow points to the middle of the selection, of the whole field when it spans lines.
        Offset middle = multiline ? new Offset(200, start.Dy) : (start + end) / 2;
        ExpectToolbarPath(
            middle.Dy - 8 - lineHeight - 44,
            includes: middle + new Offset(0, -lineHeight - 8 - 0.1),
            excludes: null,
            left: null,
            right: null);
    }

    [Fact(DisplayName = "No exceptions when showing selection menu inside of nested Navigators")]
    public void ToolbarInsideOfNestedNavigators()
    {
        TextEditingController controller = NewController("123456");
        Tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(child: new Center(child: new Column(
            children:
            [
                new Container(height: 100, color: CupertinoColors.Black),
                new Expanded(child: new Navigator(onGenerateRoute: _ => new CupertinoPageRoute<object?>(
                    builder: _ => new CupertinoTextField(controller: controller)))),
            ])))));
        Finds.Nothing(Find.ByType<CupertinoTextSelectionToolbar>());
        Tester.PumpAndSettle();
        DoubleTap(3);
        Finds.OneWidget(Find.ByType<CupertinoTextSelectionToolbar>());
        Assert.Null(Tester.TakeException());
    }

    // Right click.

    [Theory(DisplayName = "Drag selection hides the selection menu / text selection toolbar is hidden on tap down on "
        + "desktop platforms")]
    [MemberData(nameof(DesktopPlatforms))]
    public void TheToolbarHidesOnTapDownAndDrag(TargetPlatform platform)
    {
        SetPlatform(platform);
        PumpField("blah1 blah2");
        Finder toolbar = Find.ByType<CupertinoAdaptiveTextSelectionToolbar>();
        Finds.Nothing(toolbar);
        TestGesture right = NewGesture(PointerDeviceKind.Mouse, PointerButtons.Secondary);
        RightClick(right, TextOffsetToPosition(8));
        Finds.OneWidget(toolbar);
        Finds.OneWidget(Find.Text("Paste"));

        TestGesture gesture = StartGesture(TextOffsetToPosition(2), PointerDeviceKind.Mouse);
        Tester.Pump();
        // After the gesture is down but not up, the toolbar is already gone.
        Finds.Nothing(toolbar);
        gesture.MoveTo(TextOffsetToPosition(8));
        Tester.Pump();
        gesture.Up();
        Tester.PumpAndSettle();
        Finds.Nothing(toolbar);
    }

    [Theory(DisplayName = "Right clicking menu behavior")]
    [MemberData(nameof(AllPlatforms))]
    public void RightClickingMenuBehavior(TargetPlatform platform)
    {
        SetPlatform(platform);
        TextEditingController controller = PumpField("blah1 blah2");
        // Initially, the menu is not shown and there is no selection.
        ExpectNoToolbar();
        ExpectSelection(controller, -1);
        void ExpectLabels(bool cutCopy, bool paste)
        {
            Finds.NWidgets(Find.Text("Cut"), cutCopy ? 1 : 0);
            Finds.NWidgets(Find.Text("Copy"), cutCopy ? 1 : 0);
            Finds.NWidgets(Find.Text("Paste"), paste ? 1 : 0);
        }

        Offset midBlah1 = TextOffsetToPosition(2);
        // Right click the second word: selected on Apple platforms, a caret elsewhere.
        TestGesture gesture = NewGesture(PointerDeviceKind.Mouse, PointerButtons.Secondary);
        RightClick(gesture, TextOffsetToPosition(8));
        ExpectSelection(controller, IsApple ? 6 : 8, IsApple ? 11 : 8);
        ExpectLabels(cutCopy: IsApple, paste: true);

        // Right click the first word: elsewhere it only hides the toolbar.
        RightClick(gesture, midBlah1);
        ExpectSelection(controller, IsApple ? 0 : 8, IsApple ? 5 : 8);
        ExpectLabels(cutCopy: IsApple, paste: IsApple);
    }

    [Theory(DisplayName = "Selection handles should not show when using a mouse on non-Apple platforms / on Apple "
        + "platforms using Flutter context menu")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    [InlineData(TargetPlatform.IOS)]
    public void HandlesDoNotShowWithAMouse(TargetPlatform platform)
    {
        SetPlatform(platform);
        TextEditingController controller = PumpField("blah1 blah2");
        Offset position = TextOffsetToPosition(IsIOS ? 5 : 8);
        if (IsIOS)
        {
            // Position the cursor: the right click on it does not select the word.
            Tester.TapAt(position, kind: PointerDeviceKind.Mouse);
            Tester.PumpAndSettle();
        }

        Tester.TapAt(position, PointerButtons.Secondary, PointerDeviceKind.Mouse);
        Tester.PumpAndSettle();
        ExpectSelection(controller, IsIOS ? 5 : 8);
        Finds.Nothing(Find.Text("Cut"));
        Finds.Nothing(Find.Text("Copy"));
        Finds.OneWidget(Find.Text("Paste"));

        // Tap 'Select All' with the mouse: no handles.
        Tester.Tap(Find.Text("Select All"), kind: PointerDeviceKind.Mouse);
        Tester.PumpAndSettle();
        ExpectSelection(controller, 0, 11);
        Assert.False(EditableState.SelectionOverlay!.HandlesAreVisible);
    }

    [Fact(DisplayName = "Can right click to focus multiple times")]
    public void RightClickToFocusMultipleTimes()
    {
        FocusNode[] nodes = [NewFocusNode(), NewFocusNode()];
        Key[] keys = [new UniqueKey(), new UniqueKey()];
        Tester.PumpWidget(new CupertinoApp(home: new Column(children:
        [
            new CupertinoTextField(key: keys[0], focusNode: nodes[0]),
            // This spacer prevents the context menu in one field from overlapping with the other field.
            new SizedBox(height: 100.0),
            new CupertinoTextField(key: keys[1], focusNode: nodes[1]),
        ])));
        foreach (int index in (ReadOnlySpan<int>)[0, 1, 0])
        {
            Tester.TapAt(Tester.GetCenter(Find.ByKey(keys[index])), PointerButtons.Secondary);
            Tester.Pump();
            Assert.True(nodes[index].HasFocus);
            Assert.False(nodes[1 - index].HasFocus);
        }
    }

    [Theory(DisplayName = "Can right click to focus on previously selected word on Apple platforms")]
    [MemberData(nameof(ApplePlatforms))]
    public void RightClickToFocusOnAPreviouslySelectedWord(TargetPlatform platform)
    {
        SetPlatform(platform);
        FocusNode focusNode1 = NewFocusNode();
        FocusNode focusNode2 = NewFocusNode();
        TextEditingController controller = NewController("first second");
        Tester.PumpWidget(new CupertinoApp(home: new Column(
            mainAxisAlignment: MainAxisAlignment.Center,
            children:
            [
                new CupertinoTextField(controller: controller, focusNode: focusNode1),
                new Focus(focusNode: focusNode2, child: new Text("focusable")),
            ])));
        void ExpectFocus(bool first)
        {
            Assert.Equal(first, focusNode1.HasFocus);
            Assert.Equal(!first, focusNode2.HasFocus);
        }

        Tester.TapAt(Tester.GetCenter(Field), PointerButtons.Secondary);
        Tester.Pump();
        ExpectFocus(first: true);

        // Select the second word, then unfocus the first field.
        controller.Selection = new TextSelection(6, 12);
        Tester.Pump();
        ExpectSelection(controller, 6, 12);
        focusNode2.RequestFocus();
        Tester.PumpAndSettle();
        ExpectFocus(first: false);

        // Right click the second word in the first field, which is still selected even though it is not visible.
        Tester.TapAt(TextOffsetToPosition(8), PointerButtons.Secondary);
        Tester.Pump();
        ExpectFocus(first: true);
        ExpectSelection(controller, 6, 12);

        // Select everything, unfocus, and right click the first word: it gets selected.
        controller.Selection = new TextSelection(0, 12);
        Tester.Pump();
        focusNode2.RequestFocus();
        Tester.PumpAndSettle();
        Tester.TapAt(TextOffsetToPosition(2), PointerButtons.Secondary);
        Tester.Pump();
        ExpectFocus(first: true);
        ExpectSelection(controller, 0, 5);
    }

    // group('magnifier')

    [Theory(DisplayName = "should build CupertinoMagnifier on iOS and Android / should build nothing on all platforms "
        + "but iOS and Android / should build custom magnifier if given")]
    [MemberData(nameof(AllPlatforms))]
    public void MagnifierBuilder(TargetPlatform platform)
    {
        SetPlatform(platform);
        Tester.PumpWidget(new CupertinoApp(home: new CupertinoTextField()));
        ValueNotifier<MagnifierInfo> info = Track(
            new ValueNotifier<MagnifierInfo>(MagnifierInfo.Empty),
            value => value.Dispose());
        Widget? Build() => Tester.Widget<EditableText>(Find.ByType<EditableText>())
            .MagnifierConfiguration.MagnifierBuilder(Tester.Element(Field), new MagnifierController(), info);
        if (platform is TargetPlatform.Android or TargetPlatform.IOS)
        {
            Assert.IsType<CupertinoTextMagnifier>(Build());
        }
        else
        {
            Assert.Null(Build());
        }

        Tester.PumpWidget(new CupertinoApp(home: new CupertinoTextField(magnifierConfiguration: FakeMagnifier)));
        Assert.Same(_fakeMagnifier, Build());
    }

    [Fact(DisplayName = "Can drag handles to show, unshow, and update magnifier")]
    public void DraggingAHandleShowsTheMagnifier()
    {
        SetPlatform(TargetPlatform.IOS);
        TextEditingController controller = PumpFieldAndEnterText(AbcDefGhi, magnifier: FakeMagnifier);
        // Double tap the 'e' to select 'def'.
        Tester.TapAt(TextOffsetToPosition(5));
        Tester.Pump(Ms(30));
        Tester.TapAt(TextOffsetToPosition(5));
        Tester.Pump(Ms(30));
        // Drag the right handle 2 letters to the right.
        TestGesture gesture = StartGesture(Endpoints(controller.Selection)[^1] + new Offset(1.0, 1.0));
        gesture.MoveTo(TextOffsetToPosition(9));
        Tester.Pump();
        ExpectMagnifier(true);
        Offset first = MagnifierPosition;
        gesture.MoveTo(TextOffsetToPosition(11));
        Tester.Pump();
        // Expect the position the magnifier gets to have moved.
        Assert.NotEqual(first, MagnifierPosition);
        gesture.Up();
        Tester.Pump();
        ExpectMagnifier(false);
    }

    [Theory(DisplayName = "Can drag to show, unshow, and update magnifier")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    public void DraggingShowsTheMagnifier(TargetPlatform platform)
    {
        SetPlatform(platform);
        TextEditingController controller = PumpFieldAndEnterText(AbcDefGhi, magnifier: FakeMagnifier);
        // Tap at '|a' to move the selection to position 0.
        Tester.TapAt(TextOffsetToPosition(0));
        Tester.PumpAndSettle(DoubleTapTimeout);
        ExpectSelection(controller, 0);
        ExpectMagnifier(false);

        // Start a drag gesture to move the selection to the dragged position, showing the magnifier.
        TestGesture gesture = StartGesture(TextOffsetToPosition(0));
        Tester.Pump();
        void DragTo(int position, int baseOffset, int extentOffset)
        {
            gesture.MoveTo(TextOffsetToPosition(position));
            Tester.Pump();
            ExpectSelection(controller, baseOffset, extentOffset);
            ExpectMagnifier(true);
        }

        DragTo(5, 5, 5);
        Offset first = MagnifierPosition;
        DragTo(10, 10, 10);
        Assert.NotEqual(first, MagnifierPosition);
        // The magnifier should hide when the drag ends.
        gesture.Up();
        Tester.Pump();
        ExpectSelection(controller, 10);
        ExpectMagnifier(false);

        // Start a double-tap select the word at the tapped position.
        Click(gesture, TextOffsetToPosition(1));
        Tester.Pump();
        gesture.Down(TextOffsetToPosition(1));
        Tester.PumpAndSettle();
        ExpectSelection(controller, 0, 3);
        // Start a drag gesture to extend the selection word-by-word, showing the magnifier.
        DragTo(5, 0, 7);
        first = MagnifierPosition;
        DragTo(10, 0, 11);
        Assert.NotEqual(first, MagnifierPosition);
        gesture.Up();
        Tester.Pump();
        ExpectSelection(controller, 0, 11);
        ExpectMagnifier(false);
    }

    [Theory(DisplayName = "Can long press to show, unshow, and update magnifier on non-Apple platforms / on iOS")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    public void LongPressShowsTheMagnifier(TargetPlatform platform)
    {
        SetPlatform(platform);
        TextEditingController controller = PumpFieldAndEnterText(AbcDefGhi, magnifier: FakeMagnifier);
        // Tap at 'e' to set the selection to position 5 on Android, to the closest word edge on iOS.
        Tester.TapAt(TextOffsetToPosition(5));
        Tester.PumpAndSettle(Ms(300));
        ExpectSelection(controller, IsIOS ? 7 : 5);
        ExpectMagnifier(false);

        // Long press the 'e' to select 'def' on Android, to move the cursor on iOS, and show the magnifier.
        TestGesture gesture = StartGesture(TextOffsetToPosition(5));
        Tester.PumpAndSettle(Ms(1000));
        ExpectSelection(controller, IsIOS ? 5 : 4, IsIOS ? 5 : 7);
        ExpectMagnifier(true);
        Offset first = MagnifierPosition;
        // Move the gesture to 'h' on Android to update the magnifier and select 'ghi'; the cursor moves on iOS.
        gesture.MoveTo(TextOffsetToPosition(9));
        Tester.PumpAndSettle();
        ExpectSelection(controller, IsIOS ? 9 : 4, IsIOS ? 9 : 11);
        ExpectMagnifier(true);
        Assert.NotEqual(first, MagnifierPosition);
        // End the long press to hide the magnifier.
        gesture.Up();
        Tester.PumpAndSettle();
        ExpectMagnifier(false);
    }

    [Fact(DisplayName = "Can double tap and drag to show, unshow, and update magnifier")]
    public void DoubleTapDragShowsTheMagnifier()
    {
        SetPlatform(TargetPlatform.IOS);
        MagnifierController? magnifierController = null;
        TextEditingController controller = PumpFieldAndEnterText(
            "one two three four five six seven",
            magnifier: new TextMagnifierConfiguration(magnifierBuilder: (_, controller, info) =>
            {
                magnifierController = controller;
                return new CupertinoTextMagnifier(controller: controller, magnifierInfo: info);
            }));
        Offset initial = TextOffsetToPosition(2);
        // Tap at the end of the first word.
        Tester.TapAt(initial);
        Tester.PumpAndSettle(Ms(300));
        ExpectSelection(controller, 3);
        Assert.Null(magnifierController);

        // Double tap and drag from there.
        TestGesture gesture = NewGesture();
        Click(gesture, initial);
        Tester.Pump();
        gesture.Down(initial);
        Tester.PumpAndSettle();
        ExpectSelection(controller, 0, 3);
        Assert.Null(magnifierController);

        // The magnifier hides when the gesture is too far below the text, though the selection still follows.
        var below = new Offset(0.0, 50.0);
        foreach ((Offset to, int extent, bool shown) in (ReadOnlySpan<(Offset, int, bool)>)
        [
            (TextOffsetToPosition(16), 18, true),
            (TextOffsetToPosition(16) + below, 18, false),
            (TextOffsetToPosition(20) + below, 23, false),
            (TextOffsetToPosition(20), 23, true),
        ])
        {
            gesture.MoveTo(to);
            Tester.PumpAndSettle();
            ExpectSelection(controller, 0, extent);
            Assert.NotNull(magnifierController);
            Assert.Equal(shown, magnifierController.Shown);
        }

        gesture.Up();
        Tester.PumpAndSettle();
        Assert.False(magnifierController!.Shown);
    }

    [Theory(DisplayName = "cancelling long press hides magnifier")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    public void CancellingALongPressHidesTheMagnifier(TargetPlatform platform)
    {
        SetPlatform(platform);
        PumpField("", magnifier: FakeMagnifier, dragStartBehavior: DragStartBehavior.Down);
        ExpectMagnifier(false);
        TestGesture gesture = StartGesture(Tester.GetCenter(Field));
        Tester.PumpAndSettle(GestureConstants.LongPressTimeout);
        ExpectMagnifier(true);
        gesture.Cancel();
        Tester.PumpAndSettle();
        ExpectMagnifier(false);
    }

    [Theory(DisplayName = "TextField cursor appears only when focused")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    public void TheCursorAppearsOnlyWhenFocused(TargetPlatform platform)
    {
        SetPlatform(platform);
        FocusNode focusNode = NewFocusNode();
        PumpField("", focusNode: focusNode, dragStartBehavior: DragStartBehavior.Down);
        // Start a drag on the field: it does not focus.
        TestGesture gesture = StartGesture(Tester.GetCenter(Find.ByType<EditableText>()));
        gesture.MoveBy(new Offset(30, 0));
        Tester.PumpAndSettle();
        Assert.False(focusNode.HasFocus);
        Assert.False(EditableState.CursorCurrentlyVisible);
        Tester.Pump();
        // Long press focuses the field and shows the cursor.
        Tester.LongPress(Find.ByType<EditableText>());
        Tester.PumpAndSettle();
        Assert.True(focusNode.HasFocus);
        Assert.True(EditableState.CursorCurrentlyVisible);
    }

    [Fact(DisplayName = "tapping on a misspelled word on iOS hides the handles and shows red selection")]
    public void TappingAMisspelledWordOnIOS()
    {
        SetPlatform(TargetPlatform.IOS);
        var defaultSelectionColor = new Color(0x33007aff);
        TextEditingController controller = PumpField("", spellCheck: new SpellCheckConfiguration(
            spellCheckService: new FakeSpellCheckService(),
            misspelledTextStyle: CupertinoTextField.CupertinoMisspelledTextStyle,
            spellCheckSuggestionsToolbarBuilder: CupertinoTextField.DefaultSpellCheckSuggestionsToolbarBuilder));
        // Entering the text is what makes the fake service report 'testt'.
        Tester.EnterText(Field, "test test testt");
        Tester.PumpAndSettle();
        void Expect(TextSelection selection, bool handles, Color color)
        {
            Assert.Equal(selection, controller.Selection);
            Assert.Equal(handles, EditableState.SelectionOverlay!.HandlesAreVisible);
            ColorMatchers.AssertSameColorAs(color, FindRenderEditable().SelectionColor!);
        }

        // Double tapping a non-misspelled word shows the normal blue selection and the selection handles.
        DoubleTap(2);
        Expect(new TextSelection(0, 4), handles: true, defaultSelectionColor);
        // Single tapping a non-misspelled word shows a collapsed cursor.
        Tester.TapAt(TextOffsetToPosition(7));
        Tester.PumpAndSettle();
        Expect(TextSelection.Collapsed(9, TextAffinity.Upstream), handles: false, defaultSelectionColor);
        // Single tapping a misspelled word shows the red selection with no handles.
        Tester.TapAt(TextOffsetToPosition(13));
        Tester.PumpAndSettle();
        Expect(new TextSelection(10, 15), handles: false, CupertinoTextField.KMisspelledSelectionColor);
    }

    // The floating cursor goldens show the regular and the floating cursor, then the floating one only.
    [Fact(DisplayName = "Start the floating cursor on long tap")]
    public void LongTapStartsTheFloatingCursor()
    {
        SetPlatform(TargetPlatform.IOS);
        PumpField("abcd", autofocus: true);
        Tester.PumpAndSettle();
        Offset center = Tester.GetCenter(Field);
        TestGesture gesture = StartGesture(center);
        Assert.False(FindRenderEditable().FloatingCursorOn);
        Tester.Pump(GestureConstants.LongPressTimeout);
        Assert.True(FindRenderEditable().FloatingCursorOn);
        gesture.MoveTo(new Offset(10, center.Dy));
        Tester.Pump();
        Assert.True(FindRenderEditable().FloatingCursorOn);
        gesture.Up();
        Tester.PumpAndSettle();
        Assert.False(FindRenderEditable().FloatingCursorOn);
    }

    private sealed class FakeSpellCheckService : ISpellCheckService
    {
        public Task<IReadOnlyList<SuggestionSpan>?> FetchSpellCheckSuggestions(Locale locale, string text) =>
            Task.FromResult<IReadOnlyList<SuggestionSpan>?>([new SuggestionSpan(new TextRange(10, 15), ["test"])]);
    }
}
