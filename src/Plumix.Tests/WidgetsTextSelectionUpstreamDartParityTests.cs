using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/text_selection_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class WidgetsTextSelectionUpstreamDartParityTests
{
    private const string Arabic = "\u0645\u0631\u062D\u0628\u0627";

    [Theory(DisplayName = "selection handles match the direction of their endpoint")]
    [InlineData(TargetPlatform.Android, TextDirection.Ltr, "Hello", false, false)]
    [InlineData(TargetPlatform.Android, TextDirection.Rtl, "Hello", false, false)]
    [InlineData(TargetPlatform.Android, TextDirection.Rtl, Arabic, true, true)]
    [InlineData(TargetPlatform.Android, TextDirection.Ltr, Arabic, true, true)]
    [InlineData(TargetPlatform.Android, TextDirection.Ltr, "abc " + Arabic, false, true)]
    [InlineData(TargetPlatform.Android, TextDirection.Rtl, "abc " + Arabic, true, false)]
    // The other platforms choose by the direction of the text field.
    [InlineData(TargetPlatform.IOS, TextDirection.Ltr, "abc " + Arabic, false, true)]
    public void SelectionHandlesMatchTheDirectionOfTheirEndpoint(
        TargetPlatform platform,
        TextDirection ambient,
        string text,
        bool startIsRtl,
        bool endIsRtl)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        var controls = new HandleTypesSpy();
        var controller = new TextEditingController(text: text);
        var focusNode = new FocusNode();
        tester.AddTearDown(controller.Dispose);
        tester.AddTearDown(focusNode.Dispose);
        tester.PumpWidget(new TestWidgetsApp(home: new Directionality(
            textDirection: ambient,
            child: new TestTextField(
                controller: controller,
                focusNode: focusNode,
                selectionControls: controls,
                showSelectionHandles: true))));
        focusNode.RequestFocus();
        tester.Pump();

        controls.BuiltHandleTypes.Clear();
        controller.Selection = new TextSelection(BaseOffset: 0, ExtentOffset: text.Length);
        tester.PumpAndSettle();

        IReadOnlyList<TextSelectionPoint> endpoints = tester
            .RenderObject<RenderEditable>(Find.ByElementPredicate(element => element.RenderObject is RenderEditable))
            .GetEndpointsForSelection(controller.Selection);
        Assert.Equal(startIsRtl ? TextDirection.Rtl : TextDirection.Ltr, endpoints[0].Direction);
        Assert.Equal(endIsRtl ? TextDirection.Rtl : TextDirection.Ltr, endpoints[^1].Direction);

        bool startFollowsText = platform == TargetPlatform.Android ? startIsRtl : ambient == TextDirection.Rtl;
        bool endFollowsText = platform == TargetPlatform.Android ? endIsRtl : ambient == TextDirection.Rtl;
        Assert.Equal(
            [
                startFollowsText ? TextSelectionHandleType.Right : TextSelectionHandleType.Left,
                endFollowsText ? TextSelectionHandleType.Left : TextSelectionHandleType.Right,
            ],
            controls.BuiltHandleTypes);
    }

    private sealed class HandleTypesSpy : TextSelectionControls
    {
        public List<TextSelectionHandleType> BuiltHandleTypes { get; } = [];

        public override Widget BuildHandle(
            BuildContext context,
            TextSelectionHandleType type,
            double textLineHeight,
            Action? onTap = null)
        {
            BuiltHandleTypes.Add(type);
            return SizedBox.Square(dimension: textLineHeight);
        }

        public override Widget BuildToolbar(
            BuildContext context,
            Rect globalEditableRegion,
            double textLineHeight,
            Offset position,
            IReadOnlyList<TextSelectionPoint> endpoints,
            ITextSelectionDelegate @delegate,
            IValueListenable<ClipboardStatus>? clipboardStatus,
            Offset? lastSecondaryTapDownPosition) => SizedBox.Shrink();

        public override Offset GetHandleAnchor(TextSelectionHandleType type, double textLineHeight) => Offset.Zero;

        public override Size GetHandleSize(double textLineHeight) => new(textLineHeight, textLineHeight);
    }

    private const int KSingleTapUpTimeout = 500;

    private static readonly Color White = new Color(0xFFFFFFFF);

    private int _tapCount;

    private int _singleTapUpCount;

    private int _singleTapCancelCount;

    private int _singleLongTapStartCount;

    private int _doubleTapDownCount;

    private int _tripleTapDownCount;

    private int _forcePressStartCount;

    private int _forcePressEndCount;

    private int _dragStartCount;

    private int _dragUpdateCount;

    private int _dragEndCount;

    private Offset _forcePressOffset = new Offset(400.0, 50.0);

    private void HandleTapDown(TapDragDownDetails details)
    {
        _tapCount++;
    }

    private void HandleSingleTapUp(TapDragUpDetails details)
    {
        _singleTapUpCount++;
    }

    private void HandleSingleTapCancel()
    {
        _singleTapCancelCount++;
    }

    private void HandleSingleLongTapStart(LongPressStartDetails details)
    {
        _singleLongTapStartCount++;
    }

    private void HandleDoubleTapDown(TapDragDownDetails details)
    {
        _doubleTapDownCount++;
    }

    private void HandleTripleTapDown(TapDragDownDetails details)
    {
        _tripleTapDownCount++;
    }

    private void HandleForcePressStart(ForcePressDetails details)
    {
        _forcePressStartCount++;
    }

    private void HandleForcePressEnd(ForcePressDetails details)
    {
        _forcePressEndCount++;
    }

    private void HandleDragSelectionStart(TapDragStartDetails details)
    {
        _dragStartCount++;
    }

    private void HandleDragSelectionUpdate(TapDragUpdateDetails details)
    {
        _dragUpdateCount++;
    }

    private void HandleDragSelectionEnd(TapDragEndDetails details)
    {
        _dragEndCount++;
    }

    private void SetUp()
    {
        _tapCount = 0;
        _singleTapUpCount = 0;
        _singleTapCancelCount = 0;
        _singleLongTapStartCount = 0;
        _doubleTapDownCount = 0;
        _tripleTapDownCount = 0;
        _forcePressStartCount = 0;
        _forcePressEndCount = 0;
        _dragStartCount = 0;
        _dragUpdateCount = 0;
        _dragEndCount = 0;
    }

    private void PumpGestureDetector(FrameworkDartTester tester)
    {
        tester.PumpWidget(new TextSelectionGestureDetector(
            behavior: HitTestBehavior.Opaque,
            onTapDown: HandleTapDown,
            onSingleTapUp: HandleSingleTapUp,
            onSingleTapCancel: HandleSingleTapCancel,
            onSingleLongTapStart: HandleSingleLongTapStart,
            onDoubleTapDown: HandleDoubleTapDown,
            onTripleTapDown: HandleTripleTapDown,
            onForcePressStart: HandleForcePressStart,
            onForcePressEnd: HandleForcePressEnd,
            onDragSelectionStart: HandleDragSelectionStart,
            onDragSelectionUpdate: HandleDragSelectionUpdate,
            onDragSelectionEnd: HandleDragSelectionEnd,
            child: new Container()));
    }

    private static void PumpTextSelectionGestureDetectorBuilder(
        FrameworkDartTester tester,
        bool forcePressEnabled = true,
        bool selectionEnabled = true)
    {
        var editableTextKey = new LabeledGlobalKey<EditableText.EditableTextState>(null);
        var @delegate = new FakeTextSelectionGestureDetectorBuilderDelegate(
            editableTextKey: editableTextKey,
            forcePressEnabled: forcePressEnabled,
            selectionEnabled: selectionEnabled);

        var provider = new TextSelectionGestureDetectorBuilder(@delegate: @delegate);
        var controller = new TextEditingController();
        tester.AddTearDown(() => controller.Dispose());
        var focusNode = new FocusNode();
        tester.AddTearDown(() => focusNode.Dispose());

        tester.PumpWidget(new TestWidgetsApp(home: provider.BuildGestureDetector(
            behavior: HitTestBehavior.Translucent,
            child: new FakeEditableText(key: editableTextKey, controller: controller, focusNode: focusNode))));
    }

    [Fact(DisplayName = "a very quick swipe is ignored")]
    public void AVeryQuickSwipeIsIgnored()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        PumpGestureDetector(tester);
        TestGesture gesture = tester.StartGesture(new Offset(200.0, 200.0), kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromMilliseconds(20));
        gesture.MoveBy(new Offset(100.0, 100.0));
        tester.Pump();
        Assert.Equal(0, _singleTapUpCount);
        // Before the move to TapAndDragGestureRecognizer the tapCount was 0 because the
        // TapGestureRecognizer rejected itself when the initial pointer moved past a certain
        // threshold. With TapAndDragGestureRecognizer, we have two thresholds, a normal tap
        // threshold, and a drag threshold, so it is possible for the tap count to increase
        // even though the original pointer has moved beyond the tap threshold.
        Assert.Equal(1, _tapCount);
        Assert.Equal(0, _singleTapCancelCount);
        Assert.Equal(0, _doubleTapDownCount);
        Assert.Equal(0, _singleLongTapStartCount);

        gesture.Up();
        // Nothing else happens on up.
        Assert.Equal(0, _singleTapUpCount);
        Assert.Equal(1, _tapCount);
        Assert.Equal(0, _singleTapCancelCount);
        Assert.Equal(0, _doubleTapDownCount);
        Assert.Equal(0, _singleLongTapStartCount);
    }

    [Fact(DisplayName = "a slower swipe has a tap down and a canceled tap")]
    public void ASlowerSwipeHasATapDownAndACanceledTap()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        PumpGestureDetector(tester);
        TestGesture gesture = tester.StartGesture(new Offset(200.0, 200.0), kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromMilliseconds(120));
        gesture.MoveBy(new Offset(100.0, 100.0));
        tester.Pump();
        Assert.Equal(0, _singleTapUpCount);
        Assert.Equal(1, _tapCount);
        Assert.Equal(0, _singleTapCancelCount);
        Assert.Equal(0, _doubleTapDownCount);
        Assert.Equal(0, _singleLongTapStartCount);
    }

    [Fact(DisplayName = "a force press initiates a force press")]
    public void AForcePressInitiatesAForcePress()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        PumpGestureDetector(tester);

        int pointerValue = tester.NextPointer;

        TestGesture gesture = tester.CreateGesture();

        gesture.DownWithCustomEvent(
            _forcePressOffset,
            new PointerDownEvent(
                pointer: pointerValue,
                position: _forcePressOffset,
                pressure: 0.0,
                pressureMax: 6.0,
                pressureMin: 0.0));

        gesture.UpdateWithCustomEvent(new PointerMoveEvent(pointer: pointerValue, pressure: 0.5, pressureMin: 0.0));
        gesture.Up();
        tester.PumpAndSettle();

        gesture.DownWithCustomEvent(
            _forcePressOffset,
            new PointerDownEvent(
                pointer: pointerValue,
                position: _forcePressOffset,
                pressure: 0.0,
                pressureMax: 6.0,
                pressureMin: 0.0));
        gesture.UpdateWithCustomEvent(new PointerMoveEvent(pointer: pointerValue, pressure: 0.5, pressureMin: 0.0));
        gesture.Up();
        tester.Pump(TimeSpan.FromMilliseconds(20));

        gesture.DownWithCustomEvent(
            _forcePressOffset,
            new PointerDownEvent(
                pointer: pointerValue,
                position: _forcePressOffset,
                pressure: 0.0,
                pressureMax: 6.0,
                pressureMin: 0.0));
        gesture.UpdateWithCustomEvent(new PointerMoveEvent(pointer: pointerValue, pressure: 0.5, pressureMin: 0.0));
        gesture.Up();
        tester.Pump(TimeSpan.FromMilliseconds(20));

        gesture.DownWithCustomEvent(
            _forcePressOffset,
            new PointerDownEvent(
                pointer: pointerValue,
                position: _forcePressOffset,
                pressure: 0.0,
                pressureMax: 6.0,
                pressureMin: 0.0));
        gesture.UpdateWithCustomEvent(new PointerMoveEvent(pointer: pointerValue, pressure: 0.5, pressureMin: 0.0));
        gesture.Up();

        Assert.Equal(4, _forcePressStartCount);
    }

    [Fact(DisplayName = "a tap and then force press initiates a force press and not a double tap")]
    public void ATapAndThenForcePressInitiatesAForcePressAndNotADoubleTap()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        PumpGestureDetector(tester);

        int pointerValue = tester.NextPointer;
        TestGesture gesture = tester.CreateGesture();
        gesture.DownWithCustomEvent(
            _forcePressOffset,
            new PointerDownEvent(
                pointer: pointerValue,
                position: _forcePressOffset,
                pressure: 0.0,
                pressureMax: 6.0,
                pressureMin: 0.0));
        // Initiate a quick tap.
        gesture.UpdateWithCustomEvent(new PointerMoveEvent(pointer: pointerValue, pressure: 0.0, pressureMin: 0.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        gesture.Up();

        // Initiate a force tap.
        gesture.DownWithCustomEvent(
            _forcePressOffset,
            new PointerDownEvent(
                pointer: pointerValue,
                position: _forcePressOffset,
                pressure: 0.0,
                pressureMax: 6.0,
                pressureMin: 0.0));
        gesture.UpdateWithCustomEvent(new PointerMoveEvent(pointer: pointerValue, pressure: 0.5, pressureMin: 0.0));
        Assert.Equal(1, _forcePressStartCount);

        tester.Pump(TimeSpan.FromMilliseconds(50));
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(1, _forcePressEndCount);
        Assert.Equal(0, _doubleTapDownCount);
    }

    [Fact(DisplayName = "a slow mouse drag is still recognized for text selection")]
    public void ASlowMouseDragIsStillRecognizedForTextSelection()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        PumpGestureDetector(tester);

        int pointerValue = tester.NextPointer;
        TestGesture gesture = tester.StartGesture(
            new Offset(200.0, 200.0),
            pointer: pointerValue,
            kind: PointerDeviceKind.Mouse);
        tester.Pump(TimeSpan.FromSeconds(2));
        gesture.MoveBy(new Offset(210.0, 200.0));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        // The tap and drag gesture recognizer will detect the tap down, but not the tap up.
        Assert.Equal(1, _tapCount);
        Assert.Equal(0, _singleTapCancelCount);
        Assert.Equal(0, _singleTapUpCount);

        Assert.Equal(1, _dragStartCount);
        Assert.Equal(1, _dragUpdateCount);
        Assert.Equal(1, _dragEndCount);
    }

    [Theory(DisplayName =
        "test TextSelectionGestureDetectorBuilder long press on Apple Platforms - focused renderEditable")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void TestTextSelectionGestureDetectorBuilderLongPressOnApplePlatformsFocusedRenderEdi(
        TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        PumpTextSelectionGestureDetectorBuilder(tester);
        FakeEditableTextState state = tester.State<FakeEditableTextState>(Find.ByType<FakeEditableText>());
        FakeRenderEditable renderEditable = tester.RenderObject<FakeRenderEditable>(Find.ByType<FakeEditable>());
        renderEditable.HasFocus = true;

        TestGesture gesture = tester.StartGesture(new Offset(200.0, 200.0), pointer: 0, kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromSeconds(2));
        gesture.Up();
        tester.PumpAndSettle();

        Assert.True(state.ShowToolbarCalled);
        Assert.True(renderEditable.SelectPositionAtCalled);
        Assert.Equal(SelectionChangedCause.LongPress, renderEditable.LastCause);
    }

    [Theory(DisplayName = "test TextSelectionGestureDetectorBuilder long press on iOS - renderEditable not focused")]
    [InlineData(TargetPlatform.IOS)]
    public void TestTextSelectionGestureDetectorBuilderLongPressOnIOSRenderEditableNotFocused(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        PumpTextSelectionGestureDetectorBuilder(tester);
        FakeEditableTextState state = tester.State<FakeEditableTextState>(Find.ByType<FakeEditableText>());
        FakeRenderEditable renderEditable = tester.RenderObject<FakeRenderEditable>(Find.ByType<FakeEditable>());

        TestGesture gesture = tester.StartGesture(new Offset(200.0, 200.0), pointer: 0, kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromSeconds(2));
        gesture.Up();
        tester.PumpAndSettle();

        Assert.True(state.ShowToolbarCalled);
        Assert.True(renderEditable.SelectWordCalled);
        Assert.Equal(SelectionChangedCause.LongPress, renderEditable.LastCause);
    }

    [Theory(DisplayName = "test TextSelectionGestureDetectorBuilder long press on non-Apple Platforms")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    public void TestTextSelectionGestureDetectorBuilderLongPressOnNonApplePlatforms(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        PumpTextSelectionGestureDetectorBuilder(tester);
        TestGesture gesture = tester.StartGesture(new Offset(200.0, 200.0), pointer: 0, kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromSeconds(2));
        gesture.Up();
        tester.PumpAndSettle();

        FakeEditableTextState state = tester.State<FakeEditableTextState>(Find.ByType<FakeEditableText>());
        FakeRenderEditable renderEditable = tester.RenderObject<FakeRenderEditable>(Find.ByType<FakeEditable>());
        Assert.True(state.ShowToolbarCalled);
        Assert.True(renderEditable.SelectWordCalled);
        Assert.Equal(SelectionChangedCause.LongPress, renderEditable.LastCause);
    }

    [Theory(DisplayName = "does not crash when long press is cancelled after unmounting")]
    [InlineData(TargetPlatform.IOS)]
    public void DoesNotCrashWhenLongPressIsCancelledAfterUnmounting(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        // Regression test for b/425840577.
        var scrollController = new ScrollController();
        tester.AddTearDown(() => scrollController.Dispose());

        tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(
            controller: scrollController,
            slivers:
            [
                new SliverList(@delegate: new SliverChildBuilderDelegate(
                    (_, index) => index == 0 ? new TestTextField() : new SizedBox(height: 50.0),
                    childCount: 200,
                    addAutomaticKeepAlives: false)),
            ])));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        // Start a long press, don't release it, and don't completely reach kLongPressTimeout so the
        // gesture is not accepted and is cancelled when the recognizer is disposed.
        tester.StartGesture(tester.GetCenter(Find.ByType<TestTextField>()), kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromMilliseconds(200));
        tester.PumpAndSettle();

        // While attempting to long press, scroll the TextField out of view
        // to dispose of it and its gesture recognizers.
        scrollController.JumpTo(8000.0);
        tester.Pump();
        Assert.False(state.Mounted);
    }

    [Theory(DisplayName = "TextSelectionGestureDetectorBuilder right click Apple platforms")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void TextSelectionGestureDetectorBuilderRightClickApplePlatforms(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        // Regression test for https://github.com/flutter/flutter/issues/80119
        PumpTextSelectionGestureDetectorBuilder(tester);

        FakeRenderEditable renderEditable = tester.RenderObject<FakeRenderEditable>(Find.ByType<FakeEditable>());
        renderEditable.Text = new TextSpan(text: "one two three four five six seven");
        tester.Pump();

        TestGesture gesture = tester.CreateGesture(
            pointer: 0,
            kind: PointerDeviceKind.Mouse,
            buttons: PointerButtons.Secondary);

        // Get the location of the 10th character
        Offset charLocation = renderEditable.GetLocalRectForCaret(new TextPosition(Offset: 10)).Center;
        Offset globalCharLocation = charLocation + tester.GetTopLeft(Find.ByType<FakeEditable>());

        // Right clicking on a word should select it
        gesture.Down(globalCharLocation);
        gesture.Up();
        tester.Pump();
        Assert.True(renderEditable.SelectWordCalled);
        Assert.Equal(SelectionChangedCause.Tap, renderEditable.LastCause);

        // Right clicking on a word within a selection shouldn't change the selection
        renderEditable.SelectWordCalled = false;
        renderEditable.Selection = new TextSelection(BaseOffset: 3, ExtentOffset: 20);
        gesture.Down(globalCharLocation);
        gesture.Up();
        tester.Pump();
        Assert.False(renderEditable.SelectWordCalled);

        // Right clicking on a word within a reverse (right-to-left) selection shouldn't change the selection
        renderEditable.SelectWordCalled = false;
        renderEditable.Selection = new TextSelection(BaseOffset: 20, ExtentOffset: 3);
        gesture.Down(globalCharLocation);
        gesture.Up();
        tester.Pump();
        Assert.False(renderEditable.SelectWordCalled);
    }

    [Theory(DisplayName = "TextSelectionGestureDetectorBuilder right click non-Apple platforms")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    public void TextSelectionGestureDetectorBuilderRightClickNonApplePlatforms(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        // Regression test for https://github.com/flutter/flutter/issues/80119
        PumpTextSelectionGestureDetectorBuilder(tester);

        FakeRenderEditable renderEditable = tester.RenderObject<FakeRenderEditable>(Find.ByType<FakeEditable>());
        renderEditable.Text = new TextSpan(text: "one two three four five six seven");
        tester.Pump();

        TestGesture gesture = tester.CreateGesture(
            pointer: 0,
            kind: PointerDeviceKind.Mouse,
            buttons: PointerButtons.Secondary);

        // Get the location of the 10th character
        Offset charLocation = renderEditable.GetLocalRectForCaret(new TextPosition(Offset: 10)).Center;
        Offset globalCharLocation = charLocation + tester.GetTopLeft(Find.ByType<FakeEditable>());

        // Right clicking on an unfocused field should place the cursor, not select
        // the word.
        gesture.Down(globalCharLocation);
        gesture.Up();
        tester.Pump();
        Assert.False(renderEditable.SelectWordCalled);
        Assert.True(renderEditable.SelectPositionCalled);

        // Right clicking on a focused field with selection shouldn't change the
        // selection.
        renderEditable.SelectPositionCalled = false;
        renderEditable.Selection = new TextSelection(BaseOffset: 3, ExtentOffset: 20);
        renderEditable.HasFocus = true;
        gesture.Down(globalCharLocation);
        gesture.Up();
        tester.Pump();
        Assert.False(renderEditable.SelectWordCalled);
        Assert.False(renderEditable.SelectPositionCalled);

        // Right clicking on a focused field with a reverse (right to left)
        // selection shouldn't change the selection.
        renderEditable.Selection = new TextSelection(BaseOffset: 20, ExtentOffset: 3);
        gesture.Down(globalCharLocation);
        gesture.Up();
        tester.Pump();
        Assert.False(renderEditable.SelectWordCalled);
        Assert.False(renderEditable.SelectPositionCalled);
    }

    [Theory(DisplayName = "test TextSelectionGestureDetectorBuilder tap")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void TestTextSelectionGestureDetectorBuilderTap(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        PumpTextSelectionGestureDetectorBuilder(tester);
        TestGesture gesture = tester.StartGesture(new Offset(200.0, 200.0), pointer: 0, kind: PointerDeviceKind.Touch);
        gesture.Up();
        tester.PumpAndSettle();

        FakeEditableTextState state = tester.State<FakeEditableTextState>(Find.ByType<FakeEditableText>());
        FakeRenderEditable renderEditable = tester.RenderObject<FakeRenderEditable>(Find.ByType<FakeEditable>());
        Assert.False(state.ShowToolbarCalled);

        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.IOS:
            {
                Assert.True(renderEditable.SelectWordEdgeCalled);
                Assert.Equal(SelectionChangedCause.Tap, renderEditable.LastCause);
                break;
            }
            case TargetPlatform.MacOS:
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
            {
                Assert.True(renderEditable.SelectPositionAtCalled);
                Assert.Equal(SelectionChangedCause.Tap, renderEditable.LastCause);
                break;
            }
        }
    }

    [Theory(DisplayName =
        "test TextSelectionGestureDetectorBuilder toggles toolbar on single tap on previous selection iOS")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void TestTextSelectionGestureDetectorBuilderTogglesToolbarOnSingleTapOnPreviousSelect(
        TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        PumpTextSelectionGestureDetectorBuilder(tester);

        FakeEditableTextState state = tester.State<FakeEditableTextState>(Find.ByType<FakeEditableText>());
        FakeRenderEditable renderEditable = tester.RenderObject<FakeRenderEditable>(Find.ByType<FakeEditable>());
        Assert.False(state.ShowToolbarCalled);
        Assert.False(state.ToggleToolbarCalled);
        renderEditable.Selection = new TextSelection(BaseOffset: 2, ExtentOffset: 6);
        renderEditable.HasFocus = true;

        TestGesture gesture = tester.StartGesture(new Offset(25.0, 200.0), pointer: 0, kind: PointerDeviceKind.Touch);
        gesture.Up();
        tester.PumpAndSettle();

        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.IOS:
            {
                Assert.False(renderEditable.SelectWordEdgeCalled);
                Assert.True(state.ToggleToolbarCalled);
                break;
            }
            case TargetPlatform.MacOS:
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
            {
                Assert.True(renderEditable.SelectPositionAtCalled);
                Assert.Equal(SelectionChangedCause.Tap, renderEditable.LastCause);
                break;
            }
        }
    }

    [Theory(DisplayName =
        "test TextSelectionGestureDetectorBuilder shows spell check toolbar on single tap on Android")]
    [InlineData(TargetPlatform.Android)]
    public void TestTextSelectionGestureDetectorBuilderShowsSpellCheckToolbarOnSingleTapOnAndroi(
        TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        PumpTextSelectionGestureDetectorBuilder(tester);

        FakeEditableTextState state = tester.State<FakeEditableTextState>(Find.ByType<FakeEditableText>());
        FakeRenderEditable renderEditable = tester.RenderObject<FakeRenderEditable>(Find.ByType<FakeEditable>());
        Assert.False(state.ShowSpellCheckSuggestionsToolbarCalled);
        renderEditable.Selection = new TextSelection(BaseOffset: 2, ExtentOffset: 6);
        renderEditable.HasFocus = true;

        TestGesture gesture = tester.StartGesture(new Offset(25.0, 200.0), pointer: 0, kind: PointerDeviceKind.Touch);
        gesture.Up();
        tester.PumpAndSettle();

        Assert.True(state.ShowSpellCheckSuggestionsToolbarCalled);
    }

    [Theory(DisplayName =
        "test TextSelectionGestureDetectorBuilder shows spell check toolbar on single tap on iOS if word "
        + "misspelled and text selection toolbar on additional taps")]
    [InlineData(TargetPlatform.IOS)]
    public void TestTextSelectionGestureDetectorBuilderShowsSpellCheckToolbarOnSingleTapOnIOSIfW(
        TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        PumpTextSelectionGestureDetectorBuilder(tester);
        FakeEditableTextState state = tester.State<FakeEditableTextState>(Find.ByType<FakeEditableText>());
        FakeRenderEditable renderEditable = tester.RenderObject<FakeRenderEditable>(Find.ByType<FakeEditable>());
        var selection = TextSelection.Collapsed(offset: 1);
        state.UpdateEditingValue(new TextEditingValue(text: "something misspelled", selection: selection));

        // Mark word to be tapped as misspelled for testing.
        state.MarkCurrentSelectionAsMisspelled = true;
        tester.Pump();

        // Test spell check suggestions toolbar is shown on first tap of misspelled word.
        var position = new Offset(25.0, 200.0);
        tester.TapAt(position);
        tester.PumpAndSettle();

        Assert.True(state.ShowSpellCheckSuggestionsToolbarCalled);

        // Reset and test text selection toolbar is toggled for additional taps.
        state.ShowSpellCheckSuggestionsToolbarCalled = false;
        renderEditable.Selection = selection;
        tester.Pump(TimeSpan.FromMilliseconds(KSingleTapUpTimeout));

        // Test first tap.
        tester.TapAt(position);
        tester.PumpAndSettle();

        Assert.False(state.ShowSpellCheckSuggestionsToolbarCalled);
        Assert.True(state.ToggleToolbarCalled);

        // Reset and test second tap.
        state.ToggleToolbarCalled = false;
        tester.Pump(TimeSpan.FromMilliseconds(KSingleTapUpTimeout));

        tester.TapAt(position);
        tester.PumpAndSettle();

        Assert.False(state.ShowSpellCheckSuggestionsToolbarCalled);
        Assert.True(state.ToggleToolbarCalled);
    }

    [Fact(DisplayName = "test TextSelectionGestureDetectorBuilder double tap")]
    public void TestTextSelectionGestureDetectorBuilderDoubleTap()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        PumpTextSelectionGestureDetectorBuilder(tester);
        TestGesture gesture = tester.StartGesture(new Offset(200.0, 200.0), pointer: 0, kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromMilliseconds(50));
        gesture.Up();
        gesture.Down(new Offset(200.0, 200.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        gesture.Up();
        tester.PumpAndSettle();

        FakeEditableTextState state = tester.State<FakeEditableTextState>(Find.ByType<FakeEditableText>());
        FakeRenderEditable renderEditable = tester.RenderObject<FakeRenderEditable>(Find.ByType<FakeEditable>());
        Assert.True(state.ShowToolbarCalled);
        Assert.True(renderEditable.SelectWordCalled);
        Assert.Equal(SelectionChangedCause.DoubleTap, renderEditable.LastCause);
    }

    [Fact(DisplayName = "test TextSelectionGestureDetectorBuilder forcePress enabled")]
    public void TestTextSelectionGestureDetectorBuilderForcePressEnabled()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        PumpTextSelectionGestureDetectorBuilder(tester);
        TestGesture gesture = tester.CreateGesture();
        gesture.DownWithCustomEvent(
            new Offset(200.0, 200.0),
            new PointerDownEvent(
                position: new Offset(200.0, 200.0),
                pressure: 3.0,
                pressureMax: 6.0,
                pressureMin: 0.0));
        gesture.UpdateWithCustomEvent(new PointerUpEvent(
            position: new Offset(200.0, 200.0),
            pressureMax: 6.0,
            pressureMin: 0.0));
        tester.Pump();

        FakeEditableTextState state = tester.State<FakeEditableTextState>(Find.ByType<FakeEditableText>());
        FakeRenderEditable renderEditable = tester.RenderObject<FakeRenderEditable>(Find.ByType<FakeEditable>());
        Assert.True(state.ShowToolbarCalled);
        Assert.True(renderEditable.SelectWordsInRangeCalled);
    }

    [Fact(DisplayName = "Mouse drag does not show handles nor toolbar")]
    public void MouseDragDoesNotShowHandlesNorToolbar()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        // Regression test for https://github.com/flutter/flutter/issues/69001
        var controller = new TextEditingController(text: "I love Flutter!");
        tester.AddTearDown(() => controller.Dispose());
        tester.PumpWidget(new TestWidgetsApp(home: new TestTextField(controller: controller, readOnly: true)));

        Offset textFieldStart = tester.GetTopLeft(Find.ByType<TestTextField>());

        TestGesture gesture = tester.StartGesture(textFieldStart, kind: PointerDeviceKind.Mouse);
        tester.Pump();
        gesture.MoveTo(textFieldStart + new Offset(50.0, 0.0));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        EditableText.EditableTextState editableText = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.False(editableText.SelectionOverlay!.HandlesAreVisible);
        Assert.False(editableText.SelectionOverlay!.ToolbarIsVisible);
    }

    [Fact(DisplayName = "Mouse drag selects and cannot drag cursor")]
    public void MouseDragSelectsAndCannotDragCursor()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        // Regression test for https://github.com/flutter/flutter/issues/102928
        var controller = new TextEditingController(text: "I love flutter!");
        tester.AddTearDown(() => controller.Dispose());
        var editableTextKey = new LabeledGlobalKey<EditableText.EditableTextState>(null);
        var @delegate = new FakeTextSelectionGestureDetectorBuilderDelegate(
            editableTextKey: editableTextKey,
            forcePressEnabled: false,
            selectionEnabled: true);
        var provider = new TextSelectionGestureDetectorBuilder(@delegate: @delegate);
        var focusNode = new FocusNode();
        tester.AddTearDown(() => focusNode.Dispose());

        tester.PumpWidget(new TestWidgetsApp(home: provider.BuildGestureDetector(
            behavior: HitTestBehavior.Translucent,
            child: new EditableText(
                key: editableTextKey,
                controller: controller,
                focusNode: focusNode,
                backgroundCursorColor: White,
                cursorColor: White,
                style: new TextStyle(),
                selectionControls: TestTextSelectionHandleControls.Instance))));

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(-1, controller.Selection.BaseOffset);

        Offset position = WidgetsTestUtils.TextOffsetToPosition(tester, 4);

        tester.TapAt(position);
        // Don't do a double tap drag.
        tester.Pump(TimeSpan.FromMilliseconds(300));

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(4, controller.Selection.BaseOffset);

        TestGesture gesture = tester.StartGesture(position, kind: PointerDeviceKind.Mouse);

        // Checking that double-tap was not registered.
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(4, controller.Selection.BaseOffset);

        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.MoveTo(WidgetsTestUtils.TextOffsetToPosition(tester, 7));
        tester.Pump();
        gesture.MoveTo(WidgetsTestUtils.TextOffsetToPosition(tester, 10));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        Assert.False(controller.Selection.IsCollapsed);
        Assert.Equal(4, controller.Selection.BaseOffset);
        Assert.Equal(10, controller.Selection.ExtentOffset);
    }

    [Theory(DisplayName = "Stylus drag selects text")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void StylusDragSelectsText(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        // Regression test for https://github.com/flutter/flutter/issues/102928
        var controller = new TextEditingController(text: "I love flutter!");
        tester.AddTearDown(() => controller.Dispose());
        var editableTextKey = new LabeledGlobalKey<EditableText.EditableTextState>(null);
        var @delegate = new FakeTextSelectionGestureDetectorBuilderDelegate(
            editableTextKey: editableTextKey,
            forcePressEnabled: false,
            selectionEnabled: true);
        var provider = new TextSelectionGestureDetectorBuilder(@delegate: @delegate);
        var focusNode = new FocusNode();
        tester.AddTearDown(() => focusNode.Dispose());

        tester.PumpWidget(new TestWidgetsApp(home: provider.BuildGestureDetector(
            behavior: HitTestBehavior.Translucent,
            child: new EditableText(
                key: editableTextKey,
                controller: controller,
                focusNode: focusNode,
                backgroundCursorColor: White,
                cursorColor: White,
                style: new TextStyle(),
                selectionControls: TestTextSelectionHandleControls.Instance))));

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(-1, controller.Selection.BaseOffset);

        Offset position = WidgetsTestUtils.TextOffsetToPosition(tester, 4);

        tester.TapAt(position);
        tester.Pump();

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(4, controller.Selection.BaseOffset);

        TestGesture gesture = tester.StartGesture(position, kind: PointerDeviceKind.Stylus);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.MoveTo(WidgetsTestUtils.TextOffsetToPosition(tester, 7));
        tester.Pump();
        gesture.MoveTo(WidgetsTestUtils.TextOffsetToPosition(tester, 10));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        // On Android, stylus drag selects text (like mouse), not moves cursor.
        Assert.False(controller.Selection.IsCollapsed);
        Assert.Equal(4, controller.Selection.BaseOffset);
        Assert.Equal(10, controller.Selection.ExtentOffset);
    }

    [Fact(DisplayName = "Drag of unknown type moves the cursor")]
    public void DragOfUnknownTypeMovesTheCursor()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        // Regression test for https://github.com/flutter/flutter/issues/102928
        var controller = new TextEditingController(text: "I love flutter!");
        tester.AddTearDown(() => controller.Dispose());
        var editableTextKey = new LabeledGlobalKey<EditableText.EditableTextState>(null);
        var @delegate = new FakeTextSelectionGestureDetectorBuilderDelegate(
            editableTextKey: editableTextKey,
            forcePressEnabled: false,
            selectionEnabled: true);
        var provider = new TextSelectionGestureDetectorBuilder(@delegate: @delegate);
        var focusNode = new FocusNode();
        tester.AddTearDown(() => focusNode.Dispose());

        tester.PumpWidget(new TestWidgetsApp(home: provider.BuildGestureDetector(
            behavior: HitTestBehavior.Translucent,
            child: new EditableText(
                key: editableTextKey,
                controller: controller,
                focusNode: focusNode,
                backgroundCursorColor: White,
                cursorColor: White,
                style: new TextStyle(),
                selectionControls: TestTextSelectionHandleControls.Instance))));

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(-1, controller.Selection.BaseOffset);

        Offset position = WidgetsTestUtils.TextOffsetToPosition(tester, 4);

        tester.TapAt(position);
        tester.Pump();

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(4, controller.Selection.BaseOffset);

        TestGesture gesture = tester.StartGesture(position, kind: PointerDeviceKind.Unknown);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.MoveTo(WidgetsTestUtils.TextOffsetToPosition(tester, 7));
        tester.Pump();
        gesture.MoveTo(WidgetsTestUtils.TextOffsetToPosition(tester, 10));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(10, controller.Selection.BaseOffset);
    }

    [Fact(DisplayName = "test TextSelectionGestureDetectorBuilder drag with RenderEditable viewport offset change")]
    public void TestTextSelectionGestureDetectorBuilderDragWithRenderEditableViewportOffsetChang()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        PumpTextSelectionGestureDetectorBuilder(tester);
        FakeRenderEditable renderEditable = tester.RenderObject<FakeRenderEditable>(Find.ByType<FakeEditable>());

        // Reconfigure the RenderEditable for multi-line.
        renderEditable.MaxLines = null;
        var offset1 = ViewportOffset.Fixed(20.0);
        tester.AddTearDown(() => offset1.Dispose());
        renderEditable.Offset = offset1;
        renderEditable.Layout(BoxConstraints.TightFor(width: 400.0, height: 300.0));
        tester.PumpAndSettle();

        TestGesture gesture = tester.StartGesture(new Offset(200.0, 200.0), kind: PointerDeviceKind.Mouse);
        tester.PumpAndSettle();
        Assert.False(renderEditable.SelectPositionAtCalled);

        gesture.MoveTo(new Offset(300.0, 200.0));
        tester.PumpAndSettle();
        Assert.True(renderEditable.SelectPositionAtCalled);
        Assert.Equal(new Offset(200.0, 200.0), renderEditable.SelectPositionAtFrom);
        Assert.Equal(new Offset(300.0, 200.0), renderEditable.SelectPositionAtTo);

        // Move the viewport offset (scroll).
        var offset2 = ViewportOffset.Fixed(150.0);
        tester.AddTearDown(() => offset2.Dispose());
        renderEditable.Offset = offset2;
        renderEditable.Layout(BoxConstraints.TightFor(width: 400.0, height: 300.0));
        tester.PumpAndSettle();

        gesture.MoveTo(new Offset(300.0, 400.0));
        tester.PumpAndSettle();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.True(renderEditable.SelectPositionAtCalled);
        Assert.Equal(new Offset(200.0, 70.0), renderEditable.SelectPositionAtFrom);
        Assert.Equal(new Offset(300.0, 400.0), renderEditable.SelectPositionAtTo);
    }

    [Fact(DisplayName = "test TextSelectionGestureDetectorBuilder selection disabled")]
    public void TestTextSelectionGestureDetectorBuilderSelectionDisabled()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        PumpTextSelectionGestureDetectorBuilder(tester, selectionEnabled: false);
        TestGesture gesture = tester.StartGesture(new Offset(200.0, 200.0), pointer: 0, kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromSeconds(2));
        gesture.Up();
        tester.PumpAndSettle();

        FakeEditableTextState state = tester.State<FakeEditableTextState>(Find.ByType<FakeEditableText>());
        FakeRenderEditable renderEditable = tester.RenderObject<FakeRenderEditable>(Find.ByType<FakeEditable>());
        Assert.True(state.ShowToolbarCalled);
        Assert.False(renderEditable.SelectWordsInRangeCalled);
    }

    [Fact(DisplayName = "test TextSelectionGestureDetectorBuilder mouse drag disabled")]
    public void TestTextSelectionGestureDetectorBuilderMouseDragDisabled()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        PumpTextSelectionGestureDetectorBuilder(tester, selectionEnabled: false);
        TestGesture gesture = tester.StartGesture(Offset.Zero, kind: PointerDeviceKind.Mouse);
        tester.Pump();
        gesture.MoveTo(new Offset(50.0, 0.0));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        FakeRenderEditable renderEditable = tester.RenderObject<FakeRenderEditable>(Find.ByType<FakeEditable>());
        Assert.False(renderEditable.SelectPositionAtCalled);
    }

    [Fact(DisplayName = "test TextSelectionGestureDetectorBuilder forcePress disabled")]
    public void TestTextSelectionGestureDetectorBuilderForcePressDisabled()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        PumpTextSelectionGestureDetectorBuilder(tester, forcePressEnabled: false);
        TestGesture gesture = tester.CreateGesture();
        gesture.DownWithCustomEvent(
            new Offset(200.0, 200.0),
            new PointerDownEvent(
                position: new Offset(200.0, 200.0),
                pressure: 3.0,
                pressureMax: 6.0,
                pressureMin: 0.0));
        gesture.Up();
        tester.Pump();

        FakeEditableTextState state = tester.State<FakeEditableTextState>(Find.ByType<FakeEditableText>());
        FakeRenderEditable renderEditable = tester.RenderObject<FakeRenderEditable>(Find.ByType<FakeEditable>());
        Assert.False(state.ShowToolbarCalled);
        Assert.False(renderEditable.SelectWordsInRangeCalled);
    }

    [Theory(DisplayName = "selection handle's GestureDetector should not cover the entire screen")]
    [InlineData(TargetPlatform.IOS)]
    public void SelectionHandlesGestureDetectorShouldNotCoverTheEntireScreen(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        var controller = new TextEditingController(text: "a");
        tester.AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new TestWidgetsApp(home: new TestTextField(autofocus: true, controller: controller)));

        tester.PumpAndSettle();

        Finder gestureDetector = Find.Descendant(
            of: Find.ByType<CompositedTransformFollower>(),
            matching: Find.Descendant(of: Find.ByType<FadeTransition>(), matching: Find.ByType<RawGestureDetector>()));

        Finds.OneWidget(gestureDetector);
        // The GestureDetector's size should not exceed that of the TextField.
        Rect hitRect = tester.GetRect(gestureDetector);
        Rect textFieldRect = tester.GetRect(Find.ByType<TestTextField>());

        Assert.True(hitRect.Size.Width <= textFieldRect.Size.Width);
        Assert.True(hitRect.Size.Height <= textFieldRect.Size.Height);
    }

    [Fact(DisplayName = "dragging selection handle does not crash when RenderObject is degenerate")]
    public void DraggingSelectionHandleDoesNotCrashWhenRenderObjectIsDegenerate()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        // Regression test for https://github.com/flutter/flutter/issues/187644
        var controller = new TextEditingController(text: "The quick fox jumps over the fence.");
        var focusNode = new FocusNode();
        var selectionControls = new MockTextSelectionHandleControls();
        tester.AddTearDown(() => controller.Dispose());
        tester.AddTearDown(() => focusNode.Dispose());

        double scaleY = 1.0;
        StateSetter setState = null!;

        // Build the widget tree with a Transform that scales only the height (Y-axis).
        // Collapsing only the height axis to a subnormal value (like 1e-310) mirrors
        // a horizontal fold and causes the inverse Y coordinate to overflow to Infinity.
        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: new StatefulBuilder(builder: (context,
            localSetState) =>
        {
            setState = localSetState;
            return new Transform(
                transform: Matrix4.Diagonal3Values(1.0, scaleY, 1.0),
                alignment: Alignment.Center,
                child: new SizedBox(
                    width: 300.0,
                    height: 200.0,
                    child: new TestTextField(
                        controller: controller,
                        focusNode: focusNode,
                        maxLines: null,
                        selectionControls: selectionControls,
                        showSelectionHandles: true)));
        }))));

        // Focus and select text programatically.
        focusNode.RequestFocus();
        tester.Pump();
        controller.Selection = new TextSelection(BaseOffset: 14, ExtentOffset: 19);
        tester.PumpAndSettle();

        RenderEditable renderEditable = tester.AllRenderObjects.OfType<RenderEditable>().First();

        IReadOnlyList<TextSelectionPoint> endpoints = renderEditable.GetEndpointsForSelection(controller.Selection);
        Offset handleGlobalPos = renderEditable.LocalToGlobal(endpoints[1].Point);

        // Start a drag gesture.
        TestGesture gesture = tester.StartGesture(handleGlobalPos, kind: PointerDeviceKind.Touch);
        tester.Pump();

        // Move the gesture slightly to exceed the touch slop and accept the gesture.
        gesture.MoveBy(new Offset(20.0, 0.0));
        tester.Pump();

        // Trigger a degenerate transform mid-drag.
        // Set the height scale (Y-axis) to a subnormal value (1e-310) to trigger
        // coordinate inversion overflow.
        setState(() => scaleY = 1e-310);
        tester.Pump();

        Offset newGlobalPos = handleGlobalPos + new Offset(50.0, 0.0);

        // Move the drag handle, this should not crash.
        gesture.MoveTo(newGlobalPos);
        gesture.MoveTo(newGlobalPos + new Offset(10.0, 0.0));
        tester.Pump();
        Assert.Null(tester.TakeException());

        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName =
        "dragging selection handle does not crash when layout is degenerate (preferredLineHeight == 0)")]
    public void DraggingSelectionHandleDoesNotCrashWhenLayoutIsDegeneratePreferredLineHeight0()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        // Regression test for https://github.com/flutter/flutter/issues/187644
        var controller = new TextEditingController(text: "The quick fox jumps over the fence.");
        var focusNode = new FocusNode();
        var selectionControls = new MockTextSelectionHandleControls();
        tester.AddTearDown(() => controller.Dispose());
        tester.AddTearDown(() => focusNode.Dispose());

        double scaleFactor = 1.0;
        StateSetter setState = null!;

        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: new StatefulBuilder(builder: (context,
            localSetState) =>
        {
            setState = localSetState;
            return new SizedBox(
                width: 300.0,
                height: 200.0,
                child: new MediaQuery(
                    data: MediaQuery.Of(context).CopyWith(textScaler: TextScaler.Linear(scaleFactor)),
                    child: new TestTextField(
                        controller: controller,
                        focusNode: focusNode,
                        maxLines: null,
                        style: new TextStyle(FontSize: 14.0, Height: 1.0),
                        showSelectionHandles: true,
                        selectionControls: selectionControls)));
        }))));

        // Focus the text field to allow selection.
        focusNode.RequestFocus();
        tester.Pump();

        // Programmatically select a range of text to show the selection handles.
        controller.Selection = new TextSelection(BaseOffset: 14, ExtentOffset: 19);
        tester.PumpAndSettle();

        // Find the RenderEditable to get the handle coordinates.
        RenderEditable renderEditable = tester.AllRenderObjects.OfType<RenderEditable>().First();
        IReadOnlyList<TextSelectionPoint> endpoints = renderEditable.GetEndpointsForSelection(controller.Selection);
        Assert.Equal(2, endpoints.Count);

        // Calculate the global coordinate of the end handle.
        Offset handleLocalPos = endpoints[1].Point;
        Offset handleGlobalPos = renderEditable.LocalToGlobal(handleLocalPos);

        // Start the drag gesture on the end handle.
        TestGesture gesture = tester.StartGesture(handleGlobalPos, kind: PointerDeviceKind.Touch);
        tester.Pump();

        // Simulate a transient degenerate layout state mid-drag.
        // By setting scaleFactor to 0.0, the RenderEditable's preferredLineHeight
        // will become 0.0 on the next layout pass.
        setState(() => scaleFactor = 0.0);
        tester.Pump();

        // Move the drag handle. This triggers the drag update callback which
        // should not crash.
        Offset newGlobalPos = handleGlobalPos + new Offset(50.0, 0.0);

        // We expect this to not throw.
        gesture.MoveTo(newGlobalPos);
        gesture.MoveTo(newGlobalPos + new Offset(20.0, 0.0));
        tester.Pump();
        Assert.Null(tester.TakeException());

        // Clean up the gesture.
        gesture.Up();
        tester.PumpAndSettle();
    }

    private static SelectionOverlay PumpApp(
        FrameworkDartTester tester,
        Action<DragStartDetails>? onStartDragStart = null,
        Action<DragUpdateDetails>? onStartDragUpdate = null,
        Action<DragEndDetails>? onStartDragEnd = null,
        Action<DragStartDetails>? onEndDragStart = null,
        Action<DragUpdateDetails>? onEndDragUpdate = null,
        Action<DragEndDetails>? onEndDragEnd = null,
        Action? onSelectionHandleTapped = null,
        TextSelectionControls? selectionControls = null,
        TextMagnifierConfiguration? magnifierConfiguration = null)
    {
        var column = new UniqueKey();
        var startHandleLayerLink = new LayerLink();
        var endHandleLayerLink = new LayerLink();
        var toolbarLayerLink = new LayerLink();
        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            key: column,
            children:
            [
                new CompositedTransformTarget(
                    link: startHandleLayerLink,
                    child: new SizedBox(height: 100.0, child: new Text("start handle"))),
                new CompositedTransformTarget(
                    link: endHandleLayerLink,
                    child: new SizedBox(height: 100.0, child: new Text("end handle"))),
                new CompositedTransformTarget(
                    link: toolbarLayerLink,
                    child: new SizedBox(height: 100.0, child: new Text("toolbar"))),
            ])));

        var clipboardStatus = new FakeClipboardStatusNotifier();
        tester.AddTearDown(() => clipboardStatus.Dispose());

        return new SelectionOverlay(
            context: tester.Element(Find.ByKey(column)),
            onSelectionHandleTapped: onSelectionHandleTapped,
            startHandleType: TextSelectionHandleType.Collapsed,
            startHandleLayerLink: startHandleLayerLink,
            lineHeightAtStart: 0.0,
            onStartHandleDragStart: onStartDragStart,
            onStartHandleDragUpdate: onStartDragUpdate,
            onStartHandleDragEnd: onStartDragEnd,
            endHandleType: TextSelectionHandleType.Collapsed,
            endHandleLayerLink: endHandleLayerLink,
            lineHeightAtEnd: 0.0,
            onEndHandleDragStart: onEndDragStart,
            onEndHandleDragUpdate: onEndDragUpdate,
            onEndHandleDragEnd: onEndDragEnd,
            clipboardStatus: clipboardStatus,
            selectionDelegate: new FakeTextSelectionDelegate(),
            selectionControls: selectionControls,
            selectionEndpoints: [],
            toolbarLayerLink: toolbarLayerLink,
            magnifierConfiguration: magnifierConfiguration ?? TextMagnifierConfiguration.Disabled);
    }

    [Fact(DisplayName = "SelectionOverlay can show and hide handles")]
    public void CanShowAndHideHandles()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var spy = new TextSelectionControlsSpy();
        SelectionOverlay selectionOverlay = PumpApp(tester, selectionControls: spy);
        selectionOverlay.StartHandleType = TextSelectionHandleType.Left;
        selectionOverlay.EndHandleType = TextSelectionHandleType.Right;
        selectionOverlay.SelectionEndpoints =
        [
            new TextSelectionPoint(new Offset(10.0, 10.0), TextDirection.Ltr),
            new TextSelectionPoint(new Offset(20.0, 20.0), TextDirection.Ltr),
        ];
        selectionOverlay.ShowHandles();
        tester.Pump();
        Finds.OneWidget(Find.ByKey(spy.LeftHandleKey));
        Finds.OneWidget(Find.ByKey(spy.RightHandleKey));

        selectionOverlay.HideHandles();
        tester.Pump();
        Finds.Nothing(Find.ByKey(spy.LeftHandleKey));
        Finds.Nothing(Find.ByKey(spy.RightHandleKey));

        selectionOverlay.ShowToolbar();
        tester.Pump();
        Finds.OneWidget(Find.ByKey(spy.ToolBarKey));

        selectionOverlay.HideToolbar();
        tester.Pump();
        Finds.Nothing(Find.ByKey(spy.ToolBarKey));

        selectionOverlay.ShowHandles();
        selectionOverlay.ShowToolbar();
        tester.Pump();
        Finds.OneWidget(Find.ByKey(spy.LeftHandleKey));
        Finds.OneWidget(Find.ByKey(spy.RightHandleKey));
        Finds.OneWidget(Find.ByKey(spy.ToolBarKey));

        selectionOverlay.Hide();
        tester.Pump();
        Finds.Nothing(Find.ByKey(spy.LeftHandleKey));
        Finds.Nothing(Find.ByKey(spy.RightHandleKey));
        Finds.Nothing(Find.ByKey(spy.ToolBarKey));

        selectionOverlay.Dispose();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "SelectionOverlay only paints one collapsed handle")]
    public void OnlyPaintsOneCollapsedHandle()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var spy = new TextSelectionControlsSpy();
        SelectionOverlay selectionOverlay = PumpApp(tester, selectionControls: spy);
        selectionOverlay.StartHandleType = TextSelectionHandleType.Collapsed;
        selectionOverlay.EndHandleType = TextSelectionHandleType.Collapsed;
        selectionOverlay.SelectionEndpoints =
        [
            new TextSelectionPoint(new Offset(10.0, 10.0), TextDirection.Ltr),
            new TextSelectionPoint(new Offset(20.0, 20.0), TextDirection.Ltr),
        ];
        selectionOverlay.ShowHandles();
        tester.Pump();
        Finds.Nothing(Find.ByKey(spy.LeftHandleKey));
        Finds.Nothing(Find.ByKey(spy.RightHandleKey));
        Finds.OneWidget(Find.ByKey(spy.CollapsedHandleKey));

        selectionOverlay.Dispose();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "SelectionOverlay can change handle parameter")]
    public void CanChangeHandleParameter()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var spy = new TextSelectionControlsSpy();
        SelectionOverlay selectionOverlay = PumpApp(tester, selectionControls: spy);
        selectionOverlay.StartHandleType = TextSelectionHandleType.Left;
        selectionOverlay.LineHeightAtStart = 10.0;
        selectionOverlay.EndHandleType = TextSelectionHandleType.Right;
        selectionOverlay.LineHeightAtEnd = 11.0;
        selectionOverlay.SelectionEndpoints =
        [
            new TextSelectionPoint(new Offset(10.0, 10.0), TextDirection.Ltr),
            new TextSelectionPoint(new Offset(20.0, 20.0), TextDirection.Ltr),
        ];
        selectionOverlay.ShowHandles();
        tester.Pump();
        var leftHandle = (Text)tester.Widget<Widget>(Find.ByKey(spy.LeftHandleKey));
        var rightHandle = (Text)tester.Widget<Widget>(Find.ByKey(spy.RightHandleKey));
        Assert.Equal("height 10", leftHandle.Data);
        Assert.Equal("height 11", rightHandle.Data);

        selectionOverlay.StartHandleType = TextSelectionHandleType.Right;
        selectionOverlay.LineHeightAtStart = 12.0;
        selectionOverlay.EndHandleType = TextSelectionHandleType.Left;
        selectionOverlay.LineHeightAtEnd = 13.0;
        tester.Pump();
        leftHandle = (Text)tester.Widget<Widget>(Find.ByKey(spy.LeftHandleKey));
        rightHandle = (Text)tester.Widget<Widget>(Find.ByKey(spy.RightHandleKey));
        Assert.Equal("height 13", leftHandle.Data);
        Assert.Equal("height 12", rightHandle.Data);

        selectionOverlay.Dispose();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "SelectionOverlay can trigger selection handle onTap")]
    public void CanTriggerSelectionHandleOnTap()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        bool selectionHandleTapped = false;
        void HandleTapped() => selectionHandleTapped = true;
        var spy = new TextSelectionControlsSpy();
        SelectionOverlay selectionOverlay = PumpApp(
            tester,
            onSelectionHandleTapped: HandleTapped,
            selectionControls: spy);
        selectionOverlay.StartHandleType = TextSelectionHandleType.Left;
        selectionOverlay.LineHeightAtStart = 10.0;
        selectionOverlay.EndHandleType = TextSelectionHandleType.Right;
        selectionOverlay.LineHeightAtEnd = 11.0;
        selectionOverlay.SelectionEndpoints =
        [
            new TextSelectionPoint(new Offset(10.0, 10.0), TextDirection.Ltr),
            new TextSelectionPoint(new Offset(20.0, 20.0), TextDirection.Ltr),
        ];
        selectionOverlay.ShowHandles();
        tester.Pump();
        Finds.OneWidget(Find.ByKey(spy.LeftHandleKey));
        Finds.OneWidget(Find.ByKey(spy.RightHandleKey));
        Assert.False(selectionHandleTapped);

        tester.Tap(Find.ByKey(spy.LeftHandleKey));
        Assert.True(selectionHandleTapped);

        selectionHandleTapped = false;
        tester.Tap(Find.ByKey(spy.RightHandleKey));
        Assert.True(selectionHandleTapped);

        selectionOverlay.Dispose();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "SelectionOverlay can trigger selection handle drag")]
    public void CanTriggerSelectionHandleDrag()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        DragStartDetails? startDragStartDetails = null;
        DragUpdateDetails? startDragUpdateDetails = null;
        DragEndDetails? startDragEndDetails = null;
        DragStartDetails? endDragStartDetails = null;
        DragUpdateDetails? endDragUpdateDetails = null;
        DragEndDetails? endDragEndDetails = null;
        void StartDragStart(DragStartDetails details) => startDragStartDetails = details;
        void StartDragUpdate(DragUpdateDetails details) => startDragUpdateDetails = details;
        void StartDragEnd(DragEndDetails details) => startDragEndDetails = details;
        void EndDragStart(DragStartDetails details) => endDragStartDetails = details;
        void EndDragUpdate(DragUpdateDetails details) => endDragUpdateDetails = details;
        void EndDragEnd(DragEndDetails details) => endDragEndDetails = details;
        var spy = new TextSelectionControlsSpy();
        SelectionOverlay selectionOverlay = PumpApp(
            tester,
            onStartDragStart: StartDragStart,
            onStartDragUpdate: StartDragUpdate,
            onStartDragEnd: StartDragEnd,
            onEndDragStart: EndDragStart,
            onEndDragUpdate: EndDragUpdate,
            onEndDragEnd: EndDragEnd,
            selectionControls: spy);
        selectionOverlay.StartHandleType = TextSelectionHandleType.Left;
        selectionOverlay.LineHeightAtStart = 10.0;
        selectionOverlay.EndHandleType = TextSelectionHandleType.Right;
        selectionOverlay.LineHeightAtEnd = 11.0;
        selectionOverlay.SelectionEndpoints =
        [
            new TextSelectionPoint(new Offset(10.0, 10.0), TextDirection.Ltr),
            new TextSelectionPoint(new Offset(20.0, 20.0), TextDirection.Ltr),
        ];
        selectionOverlay.ShowHandles();
        tester.Pump();
        Finds.OneWidget(Find.ByKey(spy.LeftHandleKey));
        Finds.OneWidget(Find.ByKey(spy.RightHandleKey));
        Assert.Null(startDragStartDetails);
        Assert.Null(startDragUpdateDetails);
        Assert.Null(startDragEndDetails);
        Assert.Null(endDragStartDetails);
        Assert.Null(endDragUpdateDetails);
        Assert.Null(endDragEndDetails);

        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByKey(spy.LeftHandleKey)),
            kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromMilliseconds(200));
        Assert.Equal(tester.GetCenter(Find.ByKey(spy.LeftHandleKey)), startDragStartDetails!.Value.GlobalPosition);

        var newLocation = new Offset(20.0, 20.0);
        gesture.MoveTo(newLocation);
        tester.Pump(TimeSpan.FromMilliseconds(20));
        Assert.Equal(newLocation, startDragUpdateDetails!.Value.GlobalPosition);

        gesture.Up();
        tester.Pump(TimeSpan.FromMilliseconds(20));
        Assert.NotNull(startDragEndDetails);

        TestGesture gesture2 = tester.StartGesture(
            tester.GetCenter(Find.ByKey(spy.RightHandleKey)),
            kind: PointerDeviceKind.Touch);
        tester.AddTearDown(() => gesture2.RemovePointer());
        tester.Pump(TimeSpan.FromMilliseconds(200));
        Assert.Equal(tester.GetCenter(Find.ByKey(spy.RightHandleKey)), endDragStartDetails!.Value.GlobalPosition);

        gesture2.MoveTo(newLocation);
        tester.Pump(TimeSpan.FromMilliseconds(20));
        Assert.Equal(newLocation, endDragUpdateDetails!.Value.GlobalPosition);

        gesture2.Up();
        tester.Pump(TimeSpan.FromMilliseconds(20));
        Assert.NotNull(endDragEndDetails);

        selectionOverlay.Dispose();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "SelectionOverlay can show magnifier when no handles exist")]
    public void CanShowMagnifierWhenNoHandlesExist()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var magnifierKey = new LabeledGlobalKey<State>(null);
        Offset? builtGlobalGesturePosition = null;
        Rect? builtFieldBounds = null;
        SelectionOverlay selectionOverlay = PumpApp(
            tester,
            magnifierConfiguration: new TextMagnifierConfiguration(
                shouldDisplayHandlesInMagnifier: false,
                magnifierBuilder: (context, controller, notifier) =>
                {
                    builtGlobalGesturePosition = notifier?.Value.GlobalGesturePosition;
                    builtFieldBounds = notifier?.Value.FieldBounds;
                    return SizedBox.Shrink(key: magnifierKey);
                }));

        Finds.Nothing(Find.ByKey(magnifierKey));

        var globalGesturePosition = new Offset(10.0, 10.0);
        Rect fieldBounds = Offset.Zero & new Size(200.0, 50.0);
        var info = new MagnifierInfo(
            GlobalGesturePosition: globalGesturePosition,
            CaretRect: Offset.Zero & new Size(5.0, 20.0),
            FieldBounds: fieldBounds,
            CurrentLineBoundaries: Offset.Zero & new Size(200.0, 50.0));
        selectionOverlay.ShowMagnifier(info);
        tester.Pump();

        Assert.Null(tester.TakeException());
        Finds.OneWidget(Find.ByKey(magnifierKey));
        Assert.Equal(fieldBounds, builtFieldBounds);
        Assert.Equal(globalGesturePosition, builtGlobalGesturePosition);

        selectionOverlay.Dispose();
        tester.PumpAndSettle();
    }

    private void ClipboardStatusNotifierWhenClipboardFailsSetUp()
    {
        var mockClipboard = new MockClipboard(hasStringsThrows: true);
        SystemChannels.Platform.SetPlatformMethodCallHandler(mockClipboard.HandleMethodCallAsync);
    }

    private void ClipboardStatusNotifierWhenClipboardFailsTearDown()
    {
        SystemChannels.Platform.SetPlatformMethodCallHandler(null);
    }

    private readonly MockClipboard _mockClipboard = new MockClipboard();

    private void ClipboardStatusNotifierWhenClipboardSucceedsSetUp()
    {
        SystemChannels.Platform.SetPlatformMethodCallHandler(_mockClipboard.HandleMethodCallAsync);
    }

    private void ClipboardStatusNotifierWhenClipboardSucceedsTearDown()
    {
        SystemChannels.Platform.SetPlatformMethodCallHandler(null);
    }

    [Fact(DisplayName = "Mouse edge scrolling works in an outer scrollable")]
    public void MouseEdgeScrollingWorksInAnOuterScrollable()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        // Regression test for https://github.com/flutter/flutter/issues/102484
        var controller = new TextEditingController(text: string.Concat(Enumerable.Repeat("I love flutter!\n", 8)));
        tester.AddTearDown(() => controller.Dispose());
        var editableTextKey = new LabeledGlobalKey<EditableText.EditableTextState>(null);
        var @delegate = new FakeTextSelectionGestureDetectorBuilderDelegate(
            editableTextKey: editableTextKey,
            forcePressEnabled: false,
            selectionEnabled: true);

        var scrollController = new ScrollController();
        tester.AddTearDown(() => scrollController.Dispose());
        const double kLineHeight = 16.0;
        var provider = new TextSelectionGestureDetectorBuilder(@delegate: @delegate);
        var focusNode = new FocusNode();
        tester.AddTearDown(() => focusNode.Dispose());

        tester.PumpWidget(new TestWidgetsApp(home: new SizedBox(
            height: kLineHeight * 4.0,
            child: new SingleChildScrollView(
                controller: scrollController,
                child: provider.BuildGestureDetector(
                    behavior: HitTestBehavior.Translucent,
                    child: new EditableText(
                        key: editableTextKey,
                        controller: controller,
                        focusNode: focusNode,
                        backgroundCursorColor: White,
                        cursorColor: White,
                        style: new TextStyle(),
                        selectionControls: TestTextSelectionHandleControls.Instance,
                        maxLines: null))))));

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(-1, controller.Selection.BaseOffset);
        Assert.Equal(0.0, scrollController.Position.Pixels);

        Offset position = WidgetsTestUtils.TextOffsetToPosition(tester, 4);

        tester.TapAt(position);
        tester.Pump();

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(4, controller.Selection.BaseOffset);

        // Select all text with the mouse.
        TestGesture gesture = tester.StartGesture(position, kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.MoveTo(WidgetsTestUtils.TextOffsetToPosition(
            tester,
            (int)Math.Floor(((double)controller.Text.Length / 2))));
        tester.Pump();
        gesture.MoveTo(WidgetsTestUtils.TextOffsetToPosition(tester, controller.Text.Length));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        Assert.False(controller.Selection.IsCollapsed);
        Assert.Equal(4, controller.Selection.BaseOffset);
        Assert.Equal(controller.Text.Length, controller.Selection.ExtentOffset);
        Assert.Equal(scrollController.Position.MaxScrollExtent, scrollController.Position.Pixels);
    }

    [Fact(DisplayName = "Mouse edge scrolling works with both an outer scrollable and scrolling in the EditableText")]
    public void MouseEdgeScrollingWorksWithBothAnOuterScrollableAndScrollingInTheEditableText()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        // Regression test for https://github.com/flutter/flutter/issues/102484
        var controller = new TextEditingController(text: string.Concat(Enumerable.Repeat("I love flutter!\n", 8)));
        tester.AddTearDown(() => controller.Dispose());
        var editableTextKey = new LabeledGlobalKey<EditableText.EditableTextState>(null);
        var @delegate = new FakeTextSelectionGestureDetectorBuilderDelegate(
            editableTextKey: editableTextKey,
            forcePressEnabled: false,
            selectionEnabled: true);

        var scrollController = new ScrollController();
        tester.AddTearDown(() => scrollController.Dispose());
        const double kLineHeight = 16.0;
        var provider = new TextSelectionGestureDetectorBuilder(@delegate: @delegate);
        var focusNode = new FocusNode();
        tester.AddTearDown(() => focusNode.Dispose());

        tester.PumpWidget(new TestWidgetsApp(home: new SizedBox(
            height: kLineHeight * 4.0,
            child: new SingleChildScrollView(
                controller: scrollController,
                child: provider.BuildGestureDetector(
                    behavior: HitTestBehavior.Translucent,
                    child: new EditableText(
                        key: editableTextKey,
                        controller: controller,
                        focusNode: focusNode,
                        backgroundCursorColor: White,
                        cursorColor: White,
                        style: new TextStyle(),
                        selectionControls: TestTextSelectionHandleControls.Instance,
                        maxLines: 6))))));

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(-1, controller.Selection.BaseOffset);
        Assert.Equal(0.0, scrollController.Position.Pixels);

        Offset position = WidgetsTestUtils.TextOffsetToPosition(tester, 4);

        tester.TapAt(position);
        tester.Pump();

        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(4, controller.Selection.BaseOffset);

        // Select all text with the mouse.
        TestGesture gesture = tester.StartGesture(position, kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        tester.Pump();
        gesture.MoveTo(WidgetsTestUtils.TextOffsetToPosition(
            tester,
            (int)Math.Floor(((double)controller.Text.Length / 2))));
        tester.Pump();
        gesture.MoveTo(WidgetsTestUtils.TextOffsetToPosition(tester, controller.Text.Length));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        Assert.False(controller.Selection.IsCollapsed);
        Assert.Equal(4, controller.Selection.BaseOffset);
        Assert.Equal(controller.Text.Length, controller.Selection.ExtentOffset);
        Assert.Equal(scrollController.Position.MaxScrollExtent, scrollController.Position.Pixels);
    }

    private static TextSelectionOverlay TextSelectionOverlayPumpApp(FrameworkDartTester tester)
    {
        var column = new UniqueKey();
        var startHandleLayerLink = new LayerLink();
        var endHandleLayerLink = new LayerLink();
        var toolbarLayerLink = new LayerLink();

        var editableTextKey = new UniqueKey();
        var controller = new TextEditingController();
        tester.AddTearDown(() => controller.Dispose());
        var focusNode = new FocusNode();
        tester.AddTearDown(() => focusNode.Dispose());

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            key: column,
            children:
            [
                new FakeEditableText(key: editableTextKey, controller: controller, focusNode: focusNode),
                new CompositedTransformTarget(link: startHandleLayerLink, child: new Text("start handle")),
                new CompositedTransformTarget(link: endHandleLayerLink, child: new Text("end handle")),
                new CompositedTransformTarget(link: toolbarLayerLink, child: new Text("toolbar")),
            ])));

        return new TextSelectionOverlay(
            value: TextEditingValue.Empty,
            renderObject: tester.State<EditableText.EditableTextState>(Find.ByKey(editableTextKey))
                .RenderEditableObject,
            context: tester.Element(Find.ByKey(column)),
            onSelectionHandleTapped: () => { },
            startHandleLayerLink: startHandleLayerLink,
            endHandleLayerLink: endHandleLayerLink,
            selectionDelegate: new FakeTextSelectionDelegate(),
            toolbarLayerLink: toolbarLayerLink,
            magnifierConfiguration: TextMagnifierConfiguration.Disabled);
    }

    [Fact(DisplayName = "Context menus")]
    public void ContextMenus()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var controller = new TextEditingController(text: "You make wine from sour grapes");
        tester.AddTearDown(() => controller.Dispose());
        var editableTextKey = new LabeledGlobalKey<EditableText.EditableTextState>(null);
        var @delegate = new FakeTextSelectionGestureDetectorBuilderDelegate(
            editableTextKey: editableTextKey,
            forcePressEnabled: false,
            selectionEnabled: true);
        var provider = new TextSelectionGestureDetectorBuilder(@delegate: @delegate);
        var focusNode = new FocusNode();
        tester.AddTearDown(() => focusNode.Dispose());

        tester.PumpWidget(new TestWidgetsApp(home: provider.BuildGestureDetector(
            behavior: HitTestBehavior.Translucent,
            child: new EditableText(
                key: editableTextKey,
                controller: controller,
                focusNode: focusNode,
                backgroundCursorColor: White,
                cursorColor: White,
                style: new TextStyle(),
                contextMenuBuilder: (context, editableTextState) => new Placeholder()))));

        Offset position = WidgetsTestUtils.TextOffsetToPosition(tester, 0);
        Finds.Nothing(Find.ByType<Placeholder>());
        tester.TapAt(position, buttons: PointerButtons.Secondary, kind: PointerDeviceKind.Mouse);
        tester.Pump();
        Finds.OneWidget(Find.ByType<Placeholder>());
    }

    private sealed class FakeTextSelectionGestureDetectorBuilderDelegate : ITextSelectionGestureDetectorBuilderDelegate
    {
        public GlobalKey<EditableText.EditableTextState> EditableTextKey { get; }

        public bool ForcePressEnabled { get; }

        public bool SelectionEnabled { get; }

        public FakeTextSelectionGestureDetectorBuilderDelegate(
            GlobalKey<EditableText.EditableTextState> editableTextKey,
            bool forcePressEnabled,
            bool selectionEnabled)
        {
            EditableTextKey = editableTextKey;
            ForcePressEnabled = forcePressEnabled;
            SelectionEnabled = selectionEnabled;
        }
    }

    private sealed class FakeEditableText : EditableText
    {
        public FakeEditableText(TextEditingController controller, FocusNode focusNode,
            Key? key = null) : base(backgroundCursorColor: White, cursorColor: White, style: new TextStyle(),
                controller: controller, focusNode: focusNode, key: key)
        {
        }

        public override State CreateState() => new FakeEditableTextState();
    }

    private sealed class FakeEditableTextState : EditableText.EditableTextState
    {
        private readonly GlobalKey<State> _editableKey = new LabeledGlobalKey<State>(null);

        public bool ShowToolbarCalled { get; set; } = false;

        public bool ToggleToolbarCalled { get; set; } = false;

        public bool ShowSpellCheckSuggestionsToolbarCalled { get; set; } = false;

        public bool MarkCurrentSelectionAsMisspelled { get; set; } = false;

        public override RenderEditable RenderEditableObject =>
            (RenderEditable)_editableKey.CurrentContext!.FindRenderObject()!;

        public override bool ShowToolbar()
        {
            ShowToolbarCalled = true;
            return true;
        }

        public override void ToggleToolbar(bool hideHandles = true)
        {
            ToggleToolbarCalled = true;
            return;
        }

        public override bool ShowSpellCheckSuggestionsToolbar()
        {
            ShowSpellCheckSuggestionsToolbarCalled = true;
            return true;
        }

        public override SuggestionSpan? FindSuggestionSpanAtCursorIndex(int cursorIndex)
        {
            return MarkCurrentSelectionAsMisspelled
                ? new SuggestionSpan(new TextRange(Start: 7, End: 12), ["word", "world", "old"])
                : null;
        }

        public override Widget Build(BuildContext context)
        {
            base.Build(context);
            return new FakeEditable(this, key: _editableKey);
        }
    }

    private sealed class FakeEditable : LeafRenderObjectWidget
    {
        public EditableText.EditableTextState Delegate { get; }

        public FakeEditable(EditableText.EditableTextState @delegate, Key? key = null) : base(key: key)
        {
            Delegate = @delegate;
        }

        public override RenderObject CreateRenderObject(BuildContext context)
        {
            return new FakeRenderEditable(Delegate);
        }
    }

    private sealed class FakeRenderEditable : RenderEditable
    {
        public SelectionChangedCause? LastCause { get; set; }

        private ViewportOffset _offset;

        public bool SelectWordsInRangeCalled { get; set; } = false;

        public bool SelectWordEdgeCalled { get; set; } = false;

        public bool SelectPositionAtCalled { get; set; } = false;

        public Offset? SelectPositionAtFrom { get; set; }

        public Offset? SelectPositionAtTo { get; set; }

        public bool SelectPositionCalled { get; set; } = false;

        public bool SelectWordCalled { get; set; } = false;

        public override bool HasFocus { get; set; } = false;

        public FakeRenderEditable(
            EditableText.EditableTextState @delegate) : this(@delegate, ViewportOffset.Fixed(10.0))
        {
        }

        private FakeRenderEditable(EditableText.EditableTextState @delegate, ViewportOffset offset) : base(
            text: new TextSpan(style: new TextStyle(Height: 1.0, FontSize: 10.0), text: "placeholder"),
            startHandleLayerLink: new LayerLink(),
            endHandleLayerLink: new LayerLink(),
            ignorePointer: true,
            textAlign: TextAlign.Start,
            textDirection: TextDirection.Ltr,
            locale: "en-US",
            offset: offset,
            textSelectionDelegate: @delegate,
            selection: TextSelection.Collapsed(offset: 0))
        {
            _offset = offset;
        }

        public override void SelectWordsInRange(Offset from, SelectionChangedCause cause, Offset? to = null)
        {
            SelectWordsInRangeCalled = true;
            HasFocus = true;
            LastCause = cause;
        }

        public override void SelectWordEdge(SelectionChangedCause cause)
        {
            SelectWordEdgeCalled = true;
            HasFocus = true;
            LastCause = cause;
        }

        public override void SelectPositionAt(Offset from, SelectionChangedCause cause, Offset? to = null)
        {
            SelectPositionAtCalled = true;
            SelectPositionAtFrom = from;
            SelectPositionAtTo = to;
            HasFocus = true;
            LastCause = cause;
        }

        public override void SelectPosition(SelectionChangedCause cause)
        {
            SelectPositionCalled = true;
            LastCause = cause;
            base.SelectPosition(cause: cause);
        }

        public override void SelectWord(SelectionChangedCause cause)
        {
            SelectWordCalled = true;
            HasFocus = true;
            LastCause = cause;
        }

        public override void Dispose()
        {
            _offset.Dispose();
            base.Dispose();
        }
    }

    private sealed class TextSelectionControlsSpy : TextSelectionControls
    {
        public UniqueKey LeftHandleKey { get; set; } = new UniqueKey();

        public UniqueKey RightHandleKey { get; set; } = new UniqueKey();

        public UniqueKey CollapsedHandleKey { get; set; } = new UniqueKey();

        public UniqueKey ToolBarKey { get; set; } = new UniqueKey();

        public override Widget BuildHandle(
            BuildContext context,
            TextSelectionHandleType type,
            double textLineHeight,
            Action? onTap = null)
        {
            return new TapCallbackWidget(
                onTap: onTap,
                child: new Text(
                    $"height {(int)textLineHeight}",
                    key: type switch
                    {
                        TextSelectionHandleType.Left => LeftHandleKey,
                        TextSelectionHandleType.Right => RightHandleKey,
                        TextSelectionHandleType.Collapsed => CollapsedHandleKey,
                    }));
        }

        public override Widget BuildToolbar(
            BuildContext context,
            Rect globalEditableRegion,
            double textLineHeight,
            Offset position,
            IReadOnlyList<TextSelectionPoint> endpoints,
            ITextSelectionDelegate @delegate,
            IValueListenable<ClipboardStatus>? clipboardStatus,
            Offset? lastSecondaryTapDownPosition)
        {
            return new Text("dummy", key: ToolBarKey);
        }

        public override Offset GetHandleAnchor(TextSelectionHandleType type, double textLineHeight)
        {
            return Offset.Zero;
        }

        public override Size GetHandleSize(double textLineHeight)
        {
            return new Size(textLineHeight, textLineHeight);
        }
    }

    private sealed class FakeClipboardStatusNotifier : ClipboardStatusNotifier
    {
        public bool UpdateCalled { get; set; } = false;

        public FakeClipboardStatusNotifier() : base(value: ClipboardStatus.Unknown)
        {
        }

        public override async Task Update()
        {
            UpdateCalled = true;
        }
    }

    private sealed class FakeTextSelectionDelegate : ITextSelectionDelegate
    {
        public void CutSelection(SelectionChangedCause cause)
        {
        }

        public void CopySelection(SelectionChangedCause cause)
        {
        }

        public void UserUpdateTextEditingValue(TextEditingValue value, SelectionChangedCause? cause) =>
            throw new NotImplementedException();

        public void PasteText(SelectionChangedCause cause) => throw new NotImplementedException();

        public Task PasteTextAsync(SelectionChangedCause cause) => throw new NotImplementedException();

        public void SelectAll(SelectionChangedCause cause) => throw new NotImplementedException();

        public void HideToolbar(bool hideHandles) => throw new NotImplementedException();

        public void BringIntoView(TextPosition position) => throw new NotImplementedException();

        public TextEditingValue TextEditingValue => throw new NotImplementedException();

        public bool CutEnabled => throw new NotImplementedException();

        public bool CopyEnabled => throw new NotImplementedException();

        public bool PasteEnabled => throw new NotImplementedException();

        public bool SelectAllEnabled => throw new NotImplementedException();

        public bool LookUpEnabled => throw new NotImplementedException();

        public bool SearchWebEnabled => throw new NotImplementedException();

        public bool ShareEnabled => throw new NotImplementedException();

        public bool LiveTextInputEnabled => throw new NotImplementedException();
    }

    private sealed class TapCallbackWidget : StatelessWidget
    {
        public Action? OnTap { get; }

        public Widget Child { get; }

        public TapCallbackWidget(Action? onTap, Widget child)
        {
            OnTap = onTap;
            Child = child;
        }

        public override Widget Build(BuildContext context)
        {
            return new Listener(
                behavior: HitTestBehavior.Opaque,
                onPointerUp: OnTap != null ? _ => OnTap!() : null,
                child: Child);
        }
    }

    private sealed class MockTextSelectionHandleControls : TextSelectionControls, ITextSelectionHandleControls
    {
        public override Widget BuildToolbar(
            BuildContext context,
            Rect globalEditableRegion,
            double textLineHeight,
            Offset selectionMidpoint,
            IReadOnlyList<TextSelectionPoint> endpoints,
            ITextSelectionDelegate @delegate,
            IValueListenable<ClipboardStatus>? clipboardStatus,
            Offset? lastSecondaryTapDownPosition) => SizedBox.Shrink();

        public override Size GetHandleSize(double textLineHeight) => new Size(30.0, 30.0);

        public override Offset GetHandleAnchor(TextSelectionHandleType type, double textLineHeight)
        {
            // Anchor the handle at the top-center (x: 15, y: 0) of the 30x30 box.
            return new Offset(15.0, 0.0);
        }

        public override Widget BuildHandle(
            BuildContext context,
            TextSelectionHandleType type,
            double textLineHeight,
            Action? onTap = null)
        {
            return new GestureDetector(
                onTap: onTap,
                child: new SizedBox(width: 30.0, height: 30.0, child: new ColoredBox(color: new Color(0xFF0000FF))));
        }
    }
}
