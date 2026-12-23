using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/editable_text_cursor_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class EditableTextCursorUpstreamDartParityTests
{
    private static readonly TextStyle TextStyle = new TextStyle();

    private static readonly Color CursorColor = Color.FromARGB(0xFF, 0xFF, 0x00, 0x00);

    private static readonly Color Blue = new Color(0xff2196f3);

    private static readonly Color Grey = new Color(0xff9e9e9e);

    private static readonly Color TextFieldBackgroundCursorColor = new Color(0xff999999);

    private static readonly Color Black87 = new Color(0xdd000000);

    private static readonly TextStyle MaterialTitleMediumStyle = new TextStyle(
        FontFamily: "Roboto",
        Color: Black87,
        Decoration: TextDecoration.None);

    private static readonly TextStyle CupertinoTitleMediumStyle = new TextStyle(
        FontFamily: "CupertinoSystemText",
        Color: Black87,
        Decoration: TextDecoration.None);

    private TextEditingController _controller = null!;

    private FocusNode _focusNode = null!;

    private FocusScopeNode _focusScopeNode = null!;

    private void SetUp()
    {
        // Fill the clipboard so that the Paste option is available in the text
        // selection menu.
        Clipboard.SetData(new ClipboardData(text: "Clipboard data")).Await();
        _controller = new TextEditingController();
        _focusNode = new FocusNode();
        _focusScopeNode = new FocusScopeNode();
    }

    private void TearDown()
    {
        _controller.Dispose();
        _focusNode.Dispose();
        _focusScopeNode.Dispose();
    }

    [Fact(DisplayName = "cursor has expected width, height, and radius")]
    public void CursorHasExpectedWidthHeightAndRadius()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new EditableText(
                    backgroundCursorColor: Grey,
                    controller: _controller,
                    focusNode: _focusNode,
                    style: TextStyle,
                    cursorColor: CursorColor,
                    cursorWidth: 10.0,
                    cursorHeight: 10.0,
                    cursorRadius: Radius.Circular(2.0)))));

        EditableText editableText = tester.FirstWidget<EditableText>(Find.ByType<EditableText>());
        Assert.Equal(10.0, editableText.CursorWidth);
        Assert.Equal(10.0, editableText.CursorHeight);
        Assert.Equal(2.0, editableText.CursorRadius!.Value.X);
    }

    [Fact(DisplayName = "cursor layout has correct width")]
    public void CursorLayoutHasCorrectWidth()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        EditableText.DebugDeterministicCursor = true;
        var editableTextKey = new LabeledGlobalKey<EditableText.EditableTextState>(null);

        string? changedValue = null;
        Widget widget = new TestWidgetsApp(home: new RepaintBoundary(
            key: new ValueKey<int>(1),
            child: new EditableText(
                backgroundCursorColor: Grey,
                key: editableTextKey,
                controller: _controller,
                focusNode: _focusNode,
                style: MaterialTitleMediumStyle,
                cursorColor: Blue,
                selectionControls: TestTextSelectionHandleControls.Instance,
                contextMenuBuilder: PasteOnlyContextMenuBuilder,
                keyboardType: TextInputType.Text,
                onChanged: value => changedValue = value,
                cursorWidth: 15.0)));
        tester.PumpWidget(widget);

        // Populate a fake clipboard.
        const string clipboardContent = " ";
        SystemChannels.Platform.SetMockMethodCallHandler((MethodCall methodCall) =>
        {
            if (methodCall.Method == "Clipboard.getData")
            {
                return new Dictionary<string, object?>
                {
                    ["text"] = clipboardContent,
                };
            }
            if (methodCall.Method == "Clipboard.hasStrings")
            {
                return new Dictionary<string, object?>
                {
                    ["value"] = clipboardContent.Length > 0,
                };
            }
            return null;
        });

        // Long-press to bring up the text editing controls.
        Finder textFinder = Find.ByKey(editableTextKey);
        tester.LongPress(textFinder);
        tester.State<EditableText.EditableTextState>(textFinder).ShowToolbar();
        tester.PumpAndSettle();

        tester.Tap(Find.Text("Paste"));
        tester.Pump();

        Assert.Equal(clipboardContent, changedValue);

        _ = 0 /* golden 'editable_text_test.0.png' */;
        EditableText.DebugDeterministicCursor = false;
    }

    [Fact(DisplayName = "cursor layout has correct radius")]
    public void CursorLayoutHasCorrectRadius()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var editableTextKey = new LabeledGlobalKey<EditableText.EditableTextState>(null);

        string? changedValue = null;
        Widget widget = new TestWidgetsApp(home: new RepaintBoundary(
            key: new ValueKey<int>(1),
            child: new EditableText(
                backgroundCursorColor: Grey,
                key: editableTextKey,
                controller: _controller,
                focusNode: _focusNode,
                style: MaterialTitleMediumStyle,
                cursorColor: Blue,
                selectionControls: TestTextSelectionHandleControls.Instance,
                contextMenuBuilder: PasteOnlyContextMenuBuilder,
                keyboardType: TextInputType.Text,
                onChanged: value => changedValue = value,
                cursorWidth: 15.0,
                cursorRadius: Radius.Circular(3.0))));
        tester.PumpWidget(widget);

        // Populate a fake clipboard.
        const string clipboardContent = " ";
        SystemChannels.Platform.SetMockMethodCallHandler((MethodCall methodCall) =>
        {
            if (methodCall.Method == "Clipboard.getData")
            {
                return new Dictionary<string, object?>
                {
                    ["text"] = clipboardContent,
                };
            }
            if (methodCall.Method == "Clipboard.hasStrings")
            {
                return new Dictionary<string, object?>
                {
                    ["value"] = clipboardContent.Length > 0,
                };
            }
            return null;
        });

        // Long-press to bring up the text editing controls.
        Finder textFinder = Find.ByKey(editableTextKey);
        tester.LongPress(textFinder);
        tester.State<EditableText.EditableTextState>(textFinder).ShowToolbar();
        tester.PumpAndSettle();

        tester.Tap(Find.Text("Paste"));
        tester.Pump();

        Assert.Equal(clipboardContent, changedValue);

        _ = 0 /* golden 'editable_text_test.1.png' */;
    }

    [Fact(DisplayName =
        "Cursor does not animate when EditableText.debugDeterministicCursor and cursorOpacityAnimates are true")]
    public void CursorDoesNotAnimateWhenEditableTextDebugDeterministicCursorAndCursorOpacityAnim()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        EditableText.DebugDeterministicCursor = true;
        Color defaultCursorColor = Blue;
        Widget widget = new TestWidgetsApp(home: new TestTextField(
            maxLines: 3,
            cursorColor: defaultCursorColor,
            cursorOpacityAnimates: true));
        tester.PumpWidget(widget);

        tester.Tap(Find.ByType<TestTextField>());
        tester.Pump();

        EditableText.EditableTextState editableTextState = tester.FirstState<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        RenderEditable renderEditable = editableTextState.RenderEditableObject;

        Assert.Equal(255, renderEditable.CursorColor!.Alpha);

        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200));
        Assert.Equal(255, renderEditable.CursorColor!.Alpha);
        PaintAssert.Paints(renderEditable, PaintPattern.Paints.Rect(color: defaultCursorColor));

        // Cursor draw never changes.
        tester.Pump(TimeSpan.FromMilliseconds(200));
        Assert.Equal(255, renderEditable.CursorColor!.Alpha);
        PaintAssert.Paints(renderEditable, PaintPattern.Paints.Rect(color: defaultCursorColor));

        // No more transient calls.
        tester.PumpAndSettle();
        Assert.Equal(255, renderEditable.CursorColor!.Alpha);
        PaintAssert.Paints(renderEditable, PaintPattern.Paints.Rect(color: defaultCursorColor));

        EditableText.DebugDeterministicCursor = false;
    }

    [Fact(DisplayName = "Cursor gets placed correctly after going out of bounds")]
    public void CursorGetsPlacedCorrectlyAfterGoingOutOfBounds()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        const string text = "hello world this is fun and cool and awesome!";
        _controller.Text = text;

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        backgroundCursorColor: Grey,
                        controller: _controller,
                        focusNode: _focusNode,
                        style: TextStyle,
                        cursorColor: CursorColor)))));

        tester.Tap(Find.ByType<EditableText>());
        RenderEditable renderEditable = WidgetsTestUtils.FindRenderEditable(tester);
        renderEditable.Selection = new TextSelection(BaseOffset: 29, ExtentOffset: 29);

        Assert.Equal(29, _controller.Selection.BaseOffset);

        EditableText.EditableTextState editableTextState = tester.FirstState<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // Sets the origin.
        editableTextState.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.Start,
            offset: new Offset(20.0, 20.0)));

        Assert.Equal(29, _controller.Selection.BaseOffset);

        // Moves the cursor super far right
        editableTextState.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.Update,
            offset: new Offset(2090.0, 20.0)));
        editableTextState.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.Update,
            offset: new Offset(2100.0, 20.0)));
        editableTextState.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.Update,
            offset: new Offset(2090.0, 20.0)));

        // After peaking the cursor, we move in the opposite direction.
        editableTextState.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.Update,
            offset: new Offset(1400.0, 20.0)));

        editableTextState.UpdateFloatingCursor(new RawFloatingCursorPoint(state: FloatingCursorDragState.End));

        tester.PumpAndSettle();
        // The cursor has been set.
        Assert.Equal(8, _controller.Selection.BaseOffset);

        // Go in the other direction.
        // Sets the origin.
        editableTextState.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.Start,
            offset: new Offset(20.0, 20.0)));

        editableTextState.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.Update,
            offset: new Offset(-5000.0, 20.0)));
        editableTextState.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.Update,
            offset: new Offset(-5010.0, 20.0)));
        editableTextState.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.Update,
            offset: new Offset(-5000.0, 20.0)));

        // Move back in the opposite direction only a few hundred.
        editableTextState.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.Update,
            offset: new Offset(-4850.0, 20.0)));

        editableTextState.UpdateFloatingCursor(new RawFloatingCursorPoint(state: FloatingCursorDragState.End));

        tester.PumpAndSettle();

        Assert.Equal(10, _controller.Selection.BaseOffset);
    }

    [Fact(DisplayName = "Updating the floating cursor correctly moves the cursor")]
    public void UpdatingTheFloatingCursorCorrectlyMovesTheCursor()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        const string text = "hello world this is fun and cool and awesome!";
        _controller.Text = text;

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        backgroundCursorColor: Grey,
                        controller: _controller,
                        focusNode: _focusNode,
                        style: TextStyle,
                        cursorColor: CursorColor)))));

        tester.Tap(Find.ByType<EditableText>());
        RenderEditable renderEditable = WidgetsTestUtils.FindRenderEditable(tester);
        renderEditable.Selection = new TextSelection(BaseOffset: 29, ExtentOffset: 29);

        Assert.Equal(29, _controller.Selection.BaseOffset);

        EditableText.EditableTextState editableTextState = tester.FirstState<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // Sets the origin.
        editableTextState.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.Start,
            offset: new Offset(20.0, 20.0)));

        Assert.Equal(29, _controller.Selection.BaseOffset);

        // Moves the cursor right a few characters.
        editableTextState.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.Update,
            offset: new Offset(-250.0, 20.0)));

        // But we have not yet set the offset because the user is not done placing the cursor.
        Assert.Equal(29, _controller.Selection.BaseOffset);

        editableTextState.UpdateFloatingCursor(new RawFloatingCursorPoint(state: FloatingCursorDragState.End));

        tester.PumpAndSettle();
        // The cursor has been set.
        Assert.Equal(10, _controller.Selection.BaseOffset);
    }

    [Fact(DisplayName = "Drag the floating cursor, it won't blink.")]
    public void DragTheFloatingCursorItWontBlink()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        const string text = "hello world this is fun and cool and awesome!";
        _controller.Text = text;

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        backgroundCursorColor: Grey,
                        controller: _controller,
                        focusNode: _focusNode,
                        style: TextStyle,
                        cursorColor: CursorColor)))));

        EditableText.EditableTextState editableText = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // Check that the cursor visibility toggles after each blink interval.
        // Or if it's not blinking at all, it stays on.
        void CheckCursorBlinking(bool isBlinking = true)
        {
            bool initialShowCursor = true;
            if (isBlinking)
            {
                initialShowCursor = editableText.CursorCurrentlyVisible;
            }
            tester.Pump(editableText.CursorBlinkInterval);
            Assert.Equal(isBlinking ? !initialShowCursor : initialShowCursor, editableText.CursorCurrentlyVisible);
            tester.Pump(editableText.CursorBlinkInterval);
            Assert.Equal(initialShowCursor, editableText.CursorCurrentlyVisible);
            tester.Pump(editableText.CursorBlinkInterval / 10);
            Assert.Equal(initialShowCursor, editableText.CursorCurrentlyVisible);
            tester.Pump(editableText.CursorBlinkInterval);
            Assert.Equal(isBlinking ? !initialShowCursor : initialShowCursor, editableText.CursorCurrentlyVisible);
            tester.Pump(editableText.CursorBlinkInterval);
            Assert.Equal(initialShowCursor, editableText.CursorCurrentlyVisible);
        }

        Offset textfieldStart = tester.GetTopLeft(Find.ByType<EditableText>());

        tester.TapAt(textfieldStart + new Offset(50.0, 9.0));
        tester.PumpAndSettle();

        // Before dragging, the cursor should blink.
        CheckCursorBlinking();

        EditableText.EditableTextState editableTextState = tester.FirstState<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        editableTextState.UpdateFloatingCursor(new RawFloatingCursorPoint(state: FloatingCursorDragState.Start));

        // When drag cursor, the cursor shouldn't blink.
        CheckCursorBlinking(isBlinking: false);

        editableTextState.UpdateFloatingCursor(new RawFloatingCursorPoint(state: FloatingCursorDragState.End));
        tester.PumpAndSettle();

        // After dragging, the cursor should blink.
        CheckCursorBlinking();
    }

    [Fact(DisplayName = "Trying to select with the floating cursor does not crash")]
    public void TryingToSelectWithTheFloatingCursorDoesNotCrash()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        const string text = "hello world this is fun and cool and awesome!";
        _controller.Text = text;

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        backgroundCursorColor: Grey,
                        controller: _controller,
                        focusNode: _focusNode,
                        style: TextStyle,
                        cursorColor: CursorColor)))));

        tester.Tap(Find.ByType<EditableText>());
        RenderEditable renderEditable = WidgetsTestUtils.FindRenderEditable(tester);
        renderEditable.Selection = new TextSelection(BaseOffset: 29, ExtentOffset: 29);

        Assert.Equal(29, _controller.Selection.BaseOffset);

        EditableText.EditableTextState editableTextState = tester.FirstState<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // Sets the origin.
        editableTextState.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.Start,
            offset: new Offset(20.0, 20.0)));

        Assert.Equal(29, _controller.Selection.BaseOffset);

        // Moves the cursor right a few characters.
        editableTextState.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.Update,
            offset: new Offset(-250.0, 20.0)));

        // But we have not yet set the offset because the user is not done placing the cursor.
        Assert.Equal(29, _controller.Selection.BaseOffset);

        editableTextState.UpdateFloatingCursor(new RawFloatingCursorPoint(state: FloatingCursorDragState.End));
        // Immediately start a new floating cursor, in the same way as happens when
        // the user tries to select text in trackpad mode.
        editableTextState.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.Start,
            offset: new Offset(20.0, 20.0)));
        tester.PumpAndSettle();

        // Set and move the second cursor like a selection. Previously, the second
        // Update here caused a crash.
        editableTextState.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.Update,
            offset: new Offset(-250.0, 20.0)));
        editableTextState.UpdateFloatingCursor(new RawFloatingCursorPoint(state: FloatingCursorDragState.End));
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "autofocus sets cursor to the end of text")]
    public void AutofocusSetsCursorToTheEndOfText()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        const string text = "hello world";
        _controller.Text = text;

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusScope(
                    focusScopeNode: _focusScopeNode,
                    autofocus: true,
                    child: new EditableText(
                        backgroundCursorColor: Grey,
                        controller: _controller,
                        focusNode: _focusNode,
                        autofocus: true,
                        style: TextStyle,
                        cursorColor: CursorColor)))));

        Assert.True(_focusNode.HasFocus);
        Assert.True(_controller.Selection.IsCollapsed);
        Assert.Equal(text.Length, _controller.Selection.BaseOffset);
    }

    [Theory(DisplayName = "Floating cursor is painted")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void FloatingCursorIsPainted(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        // The caret snaps to the physical pixels of flutter_test's 3.0 view.
        tester.View.PhysicalSize = new Size(2400, 1800);
        tester.View.DevicePixelRatio = 3.0;
        SetUp();
        tester.AddTearDown(TearDown);
        var textStyle = new TextStyle(FontFamily: "Roboto", FontSize: 16.0);
        const string text = "hello world this is fun and cool and awesome!";
        _controller.Text = text;

        tester.PumpWidget(new TestWidgetsApp(home: new Padding(
            insets: EdgeInsets.Only(top: 0.25),
            child: new EditableText(
                controller: _controller,
                focusNode: _focusNode,
                style: textStyle,
                cursorColor: Blue,
                cursorRadius: Radius.Circular(2.0),
                backgroundCursorColor: TextFieldBackgroundCursorColor))));

        tester.Tap(Find.ByType<EditableText>());
        RenderEditable editable = WidgetsTestUtils.FindRenderEditable(tester);
        editable.Selection = new TextSelection(BaseOffset: 29, ExtentOffset: 29);

        EditableText.EditableTextState editableTextState = tester.FirstState<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        editableTextState.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.Start,
            offset: new Offset(20.0, 20.0)));
        tester.Pump();

        // TestWidgetsApp leaves the EditableText origin on whole pixels instead
        // of inheriting Material's fractional text field offset, so the odd-width
        // floating cursor is centered on half-pixel x values.
        PaintAssert.Paints(
            editable,
            PaintPattern.Paints
                .RRect(
                    rrect: RRect.FromRectAndRadius(
                        Rect.FromLTRB(464.5, -0.916666666666668, 467.5, 19.083333969116211),
                        Radius.Circular(1.0)),
                    color: new Color(0xbf2196f3)));

        // Moves the cursor right a few characters.
        editableTextState.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.Update,
            offset: new Offset(-250.0, 20.0)));

        PaintAssert.Paints(
            Find.ByType<EditableText>(),
            PaintPattern.Paints
                .RRect(
                    rrect: RRect.FromRectAndRadius(
                        Rect.FromLTWH(194.5, -0.916666666666668, 3.0, 20.0),
                        Radius.Circular(1.0)),
                    color: new Color(0xbf2196f3)));

        // Move the cursor away from characters, this will show the regular cursor.
        editableTextState.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.Update,
            offset: new Offset(800.0, 0.0)));

        PaintAssert.Paints(
            Find.ByType<EditableText>(),
            PaintPattern.Paints
                .RRect(
                    rrect: RRect.FromRectAndRadius(
                        Rect.FromLTWH(720.0, -0.9166666666666679, 2.0, 18.0),
                        Radius.Circular(2.0)),
                    color: TextFieldBackgroundCursorColor)
                .RRect(
                    rrect: RRect.FromRectAndRadius(Rect.FromLTRB(800.5, -5.0, 803.5, 15.0), Radius.Circular(1.0)),
                    color: new Color(0xbf2196f3)));

        editableTextState.UpdateFloatingCursor(new RawFloatingCursorPoint(state: FloatingCursorDragState.End));
        tester.PumpAndSettle();
        PlatformDefaults.DebugTargetPlatformOverride = null;
    }

    [Theory(DisplayName = "cursor layout")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void CursorLayout(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        EditableText.DebugDeterministicCursor = true;
        var editableTextKey = new LabeledGlobalKey<EditableText.EditableTextState>(null);

        string? changedValue = null;
        Widget widget = new TestWidgetsApp(home: new RepaintBoundary(
            key: new ValueKey<int>(1),
            child: new Column(
                children:
                [
                    new SizedBox(width: 10.0, height: 10.0),
                    new EditableText(
                        backgroundCursorColor: Grey,
                        key: editableTextKey,
                        controller: _controller,
                        focusNode: _focusNode,
                        style: CupertinoTitleMediumStyle,
                        cursorColor: Blue,
                        selectionControls: TestTextSelectionHandleControls.Instance,
                        contextMenuBuilder: PasteOnlyContextMenuBuilder,
                        keyboardType: TextInputType.Text,
                        onChanged: value => changedValue = value,
                        cursorWidth: 15.0),
                ])));
        tester.PumpWidget(widget);

        // Populate a fake clipboard.
        const string clipboardContent = "Hello world!";
        SystemChannels.Platform.SetMockMethodCallHandler((MethodCall methodCall) =>
        {
            if (methodCall.Method == "Clipboard.getData")
            {
                return new Dictionary<string, object?>
                {
                    ["text"] = clipboardContent,
                };
            }
            if (methodCall.Method == "Clipboard.hasStrings")
            {
                return new Dictionary<string, object?>
                {
                    ["value"] = clipboardContent.Length > 0,
                };
            }
            return null;
        });

        // Long-press to bring up the text editing controls.
        Finder textFinder = Find.ByKey(editableTextKey);
        tester.LongPress(textFinder);
        tester.State<EditableText.EditableTextState>(textFinder).ShowToolbar();
        tester.PumpAndSettle();

        tester.Tap(Find.Text("Paste"));
        tester.Pump();

        Assert.Equal(clipboardContent, changedValue);

        _ = 0 /* golden 'editable_text_test.2.png' */;
        EditableText.DebugDeterministicCursor = false;
    }

    [Theory(DisplayName = "cursor layout has correct height")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void CursorLayoutHasCorrectHeight(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        EditableText.DebugDeterministicCursor = true;
        var editableTextKey = new LabeledGlobalKey<EditableText.EditableTextState>(null);

        string? changedValue = null;
        Widget widget = new TestWidgetsApp(home: new RepaintBoundary(
            key: new ValueKey<int>(1),
            child: new Column(
                children:
                [
                    new SizedBox(width: 10.0, height: 10.0),
                    new EditableText(
                        backgroundCursorColor: Grey,
                        key: editableTextKey,
                        controller: _controller,
                        focusNode: _focusNode,
                        style: CupertinoTitleMediumStyle,
                        cursorColor: Blue,
                        selectionControls: TestTextSelectionHandleControls.Instance,
                        contextMenuBuilder: PasteOnlyContextMenuBuilder,
                        keyboardType: TextInputType.Text,
                        onChanged: value => changedValue = value,
                        cursorWidth: 15.0,
                        cursorHeight: 30.0),
                ])));
        tester.PumpWidget(widget);

        // Populate a fake clipboard.
        const string clipboardContent = "Hello world!";
        SystemChannels.Platform.SetMockMethodCallHandler((MethodCall methodCall) =>
        {
            if (methodCall.Method == "Clipboard.getData")
            {
                return new Dictionary<string, object?>
                {
                    ["text"] = clipboardContent,
                };
            }
            if (methodCall.Method == "Clipboard.hasStrings")
            {
                return new Dictionary<string, object?>
                {
                    ["value"] = clipboardContent.Length > 0,
                };
            }
            return null;
        });

        // Long-press to bring up the text editing controls.
        Finder textFinder = Find.ByKey(editableTextKey);
        tester.LongPress(textFinder);
        tester.State<EditableText.EditableTextState>(textFinder).ShowToolbar();
        tester.PumpAndSettle();

        tester.Tap(Find.Text("Paste"));
        tester.Pump();

        Assert.Equal(clipboardContent, changedValue);

        _ = 0 /* golden 'editable_text_test.3.png' */;
        EditableText.DebugDeterministicCursor = false;
    }

    [Fact(DisplayName = "getLocalRectForCaret with empty text")]
    public void GetLocalRectForCaretWithEmptyText()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        EditableText.DebugDeterministicCursor = true;
        tester.AddTearDown(() => EditableText.DebugDeterministicCursor = false);
        const string text = "12";
        var controller = TextEditingController.FromValue(new TextEditingValue(
            text: text,
            selection: TextSelection.Collapsed(offset: text.Length)));
        tester.AddTearDown(() => controller.Dispose());

        Widget widget = new EditableText(
            autofocus: true,
            backgroundCursorColor: Grey,
            controller: controller,
            focusNode: _focusNode,
            style: new TextStyle(FontSize: 20.0),
            textAlign: TextAlign.Center,
            keyboardType: TextInputType.Text,
            cursorColor: CursorColor,
            maxLines: null);
        tester.PumpWidget(new TestWidgetsApp(home: widget));

        EditableText.EditableTextState editableTextState =
            tester.FirstState<EditableText.EditableTextState>(Find.ByWidget(
            widget));
        RenderEditable renderEditable = editableTextState.RenderEditableObject;
        Rect initialLocalCaretRect = renderEditable.GetLocalRectForCaret(new TextPosition(Offset: text.Length));

        for (int i = 0; i < 3; i++)
        {
            Actions.Invoke(FocusManager.Instance.PrimaryFocus!.Context!, new DeleteCharacterIntent(forward: false));
            tester.Pump();
            Assert.Equal(Math.Max(0, text.Length - 1 - i), controller.Text.Length);
            Rect localRect = renderEditable.GetLocalRectForCaret(new TextPosition(Offset: controller.Text.Length));

            Assert.Equal(initialLocalCaretRect.Size, localRect.Size);
            Assert.Equal(initialLocalCaretRect.Top, localRect.Top);
            Assert.True(localRect.Left < initialLocalCaretRect.Left);
        }

        Assert.Empty(controller.Text);
    }

    [Fact(DisplayName = "Caret center space test")]
    public void CaretCenterSpaceTest()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        EditableText.DebugDeterministicCursor = true;
        tester.AddTearDown(() => EditableText.DebugDeterministicCursor = false);
        string text = $"test{string.Concat(Enumerable.Repeat(" ", 1000))}";
        var controller = TextEditingController.FromValue(new TextEditingValue(
            text: text,
            selection: TextSelection.Collapsed(offset: text.Length, affinity: TextAffinity.Upstream)));
        tester.AddTearDown(() => controller.Dispose());

        Widget widget = new EditableText(
            autofocus: true,
            backgroundCursorColor: Grey,
            controller: controller,
            focusNode: _focusNode,
            style: new TextStyle(FontSize: 17.0),
            textAlign: TextAlign.Center,
            keyboardType: TextInputType.Text,
            cursorColor: CursorColor,
            cursorWidth: 13.0,
            cursorHeight: 17.0,
            maxLines: null);
        tester.PumpWidget(new TestWidgetsApp(home: widget));

        EditableText.EditableTextState editableTextState =
            tester.FirstState<EditableText.EditableTextState>(Find.ByWidget(
            widget));
        Rect editableTextRect = tester.GetRect(Find.ByWidget(widget));
        RenderEditable renderEditable = editableTextState.RenderEditableObject;
        // The trailing whitespaces are not line break opportunities.
        Assert.Equal(0, renderEditable.GetLineAtOffset(new TextPosition(Offset: text.Length)).Start);

        // The caretRect shouldn't be outside of the RenderEditable.
        var caretRect = Rect.FromLTWH(editableTextRect.Right - 13.0 - 1.0, editableTextRect.Top, 13.0, 17.0);
        PaintAssert.Paints(renderEditable, PaintPattern.Paints.Rect(color: CursorColor, rect: caretRect));
    }

    [Theory(DisplayName =
        "Caret with a cursorHeight smaller than font size is vertically centered on non-Apple platforms")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    public void CaretWithACursorHeightSmallerThanFontSizeIsVerticallyCenteredOnNonApplePlatforms(
        TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/143480.
        var controller = TextEditingController.FromValue(new TextEditingValue(selection: TextSelection.Collapsed(
            offset: 0)));
        tester.AddTearDown(() => controller.Dispose());

        const double cursorHeight = 12.0;
        const double cursorWidth = 4.0;
        const double fontSize = 16.0;

        Widget widget = new EditableText(
            autofocus: true,
            backgroundCursorColor: Grey,
            controller: controller,
            focusNode: _focusNode,
            style: new TextStyle(FontSize: fontSize),
            keyboardType: TextInputType.Text,
            cursorColor: CursorColor,
            cursorHeight: cursorHeight,
            cursorWidth: cursorWidth);
        tester.PumpWidget(new TestWidgetsApp(home: widget));

        EditableText.EditableTextState editableTextState =
            tester.FirstState<EditableText.EditableTextState>(Find.ByWidget(
            widget));
        RenderEditable renderEditable = editableTextState.RenderEditableObject;

        // The caretRect is vertically centered.
        var caretRect = Rect.FromLTWH(0.0, (fontSize - cursorHeight) / 2.0, cursorWidth, cursorHeight);
        PaintAssert.Paints(renderEditable, PaintPattern.Paints.Rect(color: CursorColor, rect: caretRect));
    }

    [Theory(DisplayName =
        "Caret with a cursorHeight bigger than font size is vertically centered on non-Apple platforms")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    public void CaretWithACursorHeightBiggerThanFontSizeIsVerticallyCenteredOnNonApplePlatforms(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/143480.
        var controller = TextEditingController.FromValue(new TextEditingValue(selection: TextSelection.Collapsed(
            offset: 0)));
        tester.AddTearDown(() => controller.Dispose());

        const double cursorHeight = 24.0;
        const double cursorWidth = 4.0;
        const double fontSize = 16.0;

        Widget widget = new EditableText(
            autofocus: true,
            backgroundCursorColor: Grey,
            controller: controller,
            focusNode: _focusNode,
            style: new TextStyle(FontSize: fontSize),
            keyboardType: TextInputType.Text,
            cursorColor: CursorColor,
            cursorHeight: cursorHeight,
            cursorWidth: cursorWidth);
        tester.PumpWidget(new TestWidgetsApp(home: widget));

        EditableText.EditableTextState editableTextState =
            tester.FirstState<EditableText.EditableTextState>(Find.ByWidget(
            widget));
        RenderEditable renderEditable = editableTextState.RenderEditableObject;

        // The caretRect is vertically centered.
        var caretRect = Rect.FromLTWH(0.0, (fontSize - cursorHeight) / 2.0, cursorWidth, cursorHeight);
        PaintAssert.Paints(renderEditable, PaintPattern.Paints.Rect(color: CursorColor, rect: caretRect));
    }

    [Theory(DisplayName = "getLocalRectForCaret reports the real caret Rect")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void GetLocalRectForCaretReportsTheRealCaretRect(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        EditableText.DebugDeterministicCursor = true;
        tester.AddTearDown(() => EditableText.DebugDeterministicCursor = false);
        string text = $"test{string.Concat(Enumerable.Repeat(" ", 50))}\n" + "2nd line\n" + "\n";
        var controller = TextEditingController.FromValue(new TextEditingValue(
            text: text,
            selection: TextSelection.Collapsed(offset: 0)));
        tester.AddTearDown(() => controller.Dispose());

        Widget widget = new EditableText(
            autofocus: true,
            backgroundCursorColor: Grey,
            controller: controller,
            focusNode: _focusNode,
            style: new TextStyle(FontSize: 20.0),
            textAlign: TextAlign.Center,
            keyboardType: TextInputType.Text,
            cursorColor: CursorColor,
            maxLines: null);
        tester.PumpWidget(new TestWidgetsApp(home: widget));

        EditableText.EditableTextState editableTextState =
            tester.FirstState<EditableText.EditableTextState>(Find.ByWidget(
            widget));
        Rect editableTextRect = tester.GetRect(Find.ByWidget(widget));
        RenderEditable renderEditable = editableTextState.RenderEditableObject;

        IEnumerable<TextPosition> positions =
            Enumerable.Range(0, text.Length + 1).Select((int index) => index).ToList().SelectMany<int, TextPosition>(
            i => [new TextPosition(Offset: i, Affinity: TextAffinity.Upstream), new TextPosition(Offset: i)]);
        foreach (var position in positions)
        {
            controller.Selection = TextSelection.FromPosition(position);
            tester.Pump();

            Rect localRect = renderEditable.GetLocalRectForCaret(position);
            PaintAssert.Paints(
                renderEditable,
                PaintPattern.Paints.Rect(color: CursorColor, rect: localRect.Shift(editableTextRect.TopLeft)));
        }
    }

    [Fact(DisplayName = "Floating cursor showing with local position")]
    public void FloatingCursorShowingWithLocalPosition()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        EditableText.DebugDeterministicCursor = true;
        var key = new LabeledGlobalKey<State>(null);
        _controller.Text = "ABCDEFGHIJKLMNOPQRSTUVWXYZ\n" + "1234567890";
        _controller.Selection = TextSelection.Collapsed(offset: 0);

        tester.PumpWidget(new TestWidgetsApp(home: new EditableText(
            key: key,
            autofocus: true,
            controller: _controller,
            focusNode: _focusNode,
            style: TextStyle,
            cursorColor: Blue,
            backgroundCursorColor: Grey,
            cursorOpacityAnimates: true,
            maxLines: 2)));
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        state.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.Start,
            offset: Offset.Zero,
            startLocation: (
                Offset.Zero,
                new TextPosition(
                    Offset: _controller.Selection.BaseOffset,
                    Affinity: _controller.Selection.Affinity))));
        tester.Pump();

        PaintAssert.Paints(
            key.CurrentContext!.FindRenderObject()!,
            PaintPattern.Paints
                .RRect(rrect: RRect.FromRectAndRadius(Rect.FromLTWH(-0.5, -3.0, 3.0, 12.0), Radius.Circular(1.0))));

        state.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.Update,
            offset: new Offset(51.0, 0.0)));
        tester.Pump();

        PaintAssert.Paints(
            key.CurrentContext!.FindRenderObject()!,
            PaintPattern.Paints
                .RRect(rrect: RRect.FromRectAndRadius(Rect.FromLTWH(50.5, -3.0, 3.0, 12.0), Radius.Circular(1.0))));

        state.UpdateFloatingCursor(new RawFloatingCursorPoint(state: FloatingCursorDragState.End));
        tester.PumpAndSettle();

        state.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.Start,
            offset: Offset.Zero,
            startLocation: (
                new Offset(800.0, 10.0),
                new TextPosition(
                    Offset: _controller.Selection.BaseOffset,
                    Affinity: _controller.Selection.Affinity))));
        tester.Pump();

        PaintAssert.Paints(
            key.CurrentContext!.FindRenderObject()!,
            PaintPattern.Paints
                .RRect(rrect: RRect.FromRectAndRadius(Rect.FromLTWH(799.5, 4.0, 3.0, 12.0), Radius.Circular(1.0))));

        state.UpdateFloatingCursor(new RawFloatingCursorPoint(
            state: FloatingCursorDragState.Update,
            offset: new Offset(100.0, 10.0)));
        tester.Pump();

        PaintAssert.Paints(
            key.CurrentContext!.FindRenderObject()!,
            PaintPattern.Paints
                .RRect(rrect: RRect.FromRectAndRadius(Rect.FromLTWH(800.5, 14.0, 3.0, 12.0), Radius.Circular(1.0))));

        state.UpdateFloatingCursor(new RawFloatingCursorPoint(state: FloatingCursorDragState.End));
        tester.PumpAndSettle();

        EditableText.DebugDeterministicCursor = false;
    }

    private static Widget PasteOnlyContextMenuBuilder(
        BuildContext context,
        EditableText.EditableTextState editableTextState)
    {
        return new GestureDetector(
            onTap: () => editableTextState.PasteText(SelectionChangedCause.Toolbar),
            child: new Text("Paste"));
    }
}
