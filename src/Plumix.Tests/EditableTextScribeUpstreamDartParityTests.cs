using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/editable_text_scribe_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class EditableTextScribeUpstreamDartParityTests
{
    private static readonly Color Grey = new Color(0xFF888888);

    private TextStyle _textStyle = new TextStyle();

    private Color _cursorColor = Color.FromARGB(0xFF, 0xFF, 0x00, 0x00);

    private readonly List<MethodCall> _calls = [];

    private bool _isFeatureAvailableReturnValue = true;

    private TextEditingController _controller = null!;

    private FocusNode _focusNode = null!;

    private void SetUp()
    {
        _calls.Clear();
        _isFeatureAvailableReturnValue = true;
        SystemChannels.Scribe.SetPlatformMethodCallHandler((MethodCall methodCall) =>
        {
            _calls.Add(methodCall);

            return methodCall.Method switch
            {
                "Scribe.isFeatureAvailable" => Task.FromResult<object?>(_isFeatureAvailableReturnValue),
                "Scribe.startStylusHandwriting" => Task.FromResult<object?>(null),
                _ => throw new FlutterError($"Unexpected method call: {methodCall.Method}"),
            };
        });

        _controller = new TextEditingController(text: "Lorem ipsum dolor sit amet");
        _focusNode = new FocusNode(debugLabel: "EditableText Node");
    }

    private void TearDown()
    {
        _controller.Dispose();
        _focusNode.Dispose();
    }

    private void PumpTextSelectionGestureDetectorBuilder(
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

        tester.PumpWidget(new TestWidgetsApp(home: provider.BuildGestureDetector(
            behavior: HitTestBehavior.Translucent,
            child: new EditableText(
                key: editableTextKey,
                controller: _controller,
                backgroundCursorColor: Grey,
                focusNode: _focusNode,
                style: _textStyle,
                cursorColor: _cursorColor,
                selectionControls: VisibleHandleControls,
                showSelectionHandles: true))));
    }

    [Theory(DisplayName =
        "tap down event on a collapsed selection handle is handled by the handle and does not start handwriting")]
    [InlineData(TargetPlatform.Android)]
    public void TapDownEventOnACollapsedSelectionHandleIsHandledByTheHandleAndDoesNotStartHandwr(
        TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _isFeatureAvailableReturnValue = true;

        PumpTextSelectionGestureDetectorBuilder(tester);

        Assert.False(_focusNode.HasFocus);
        Finds.Nothing(Find.ByType<CompositedTransformFollower>());

        // Tap to show the collapsed selection handle.
        Offset fieldOffset = tester.GetTopLeft(Find.ByType<EditableText>());
        tester.TapAt(fieldOffset + new Offset(20.0, 10.0));
        tester.Pump();
        Finds.OneWidget(Find.ByType<CompositedTransformFollower>());

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Stylus, pointer: 1);
        Finder handleFinder = Find.Descendant(
            of: Find.ByType<CompositedTransformFollower>(),
            matching: Find.ByType<CustomPaint>());
        gesture.Down(tester.GetCenter(handleFinder));

        // Wait for the gesture arena.
        tester.PumpAndSettle();

        Assert.Equal(0, _calls.Count);
        Assert.True(_controller.Selection.IsCollapsed);
        int cursorStart = _controller.Selection.Start;

        // Dragging on top of the handle moves it like normal.
        gesture.MoveBy(new Offset(20.0, 0.0));
        Assert.True(_controller.Selection.IsCollapsed);
        Assert.True(_controller.Selection.Start > cursorStart);
        Assert.Equal(0, _calls.Count);

        gesture.Up();
    }

    [Theory(DisplayName =
        "tap down event on the end selection handle is handled by the handle and does not start handwriting")]
    [InlineData(TargetPlatform.Android)]
    public void TapDownEventOnTheEndSelectionHandleIsHandledByTheHandleAndDoesNotStartHandwritin(
        TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _isFeatureAvailableReturnValue = true;

        PumpTextSelectionGestureDetectorBuilder(tester);

        Assert.False(_focusNode.HasFocus);
        Finds.Nothing(Find.ByType<CompositedTransformFollower>());

        // Long press to select the first word and show both handles.
        Offset fieldOffset = tester.GetTopLeft(Find.ByType<EditableText>());
        tester.LongPressAt(fieldOffset + new Offset(20.0, 10.0));
        tester.Pump();
        Finds.NWidgets(Find.ByType<CompositedTransformFollower>(), 2);

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Stylus, pointer: 1);
        Finder endHandleFinder = Find.Descendant(
            of: Find.ByType<CompositedTransformFollower>().At(1),
            matching: Find.ByType<CustomPaint>());
        gesture.Down(tester.GetCenter(endHandleFinder));

        // Wait for the gesture arena.
        tester.PumpAndSettle();

        Assert.Empty(_calls);
        Assert.False(_controller.Selection.IsCollapsed);
        TextSelection selectionStart = _controller.Selection;

        // Dragging on top of the handle extends selection like normal.
        gesture.MoveBy(new Offset(20.0, 0.0));
        Assert.False(_controller.Selection.IsCollapsed);
        Assert.Equal(selectionStart.Start, _controller.Selection.Start);
        Assert.True(_controller.Selection.End > selectionStart.End);
        Assert.Empty(_calls);

        gesture.Up();
    }

    private static readonly TextSelectionControls VisibleHandleControls = new VisibleHandleTextSelectionControls();

    // Dart mixins: TextSelectionHandleControls
    private sealed class VisibleHandleTextSelectionControls : TextSelectionControls, ITextSelectionHandleControls
    {
        public override Widget BuildHandle(
            BuildContext context,
            TextSelectionHandleType type,
            double textLineHeight,
            Action? onTap = null)
        {
            return new SizedBox(width: 20.0, height: 20.0, child: new CustomPaint(painter: new HandlePainter()));
        }

        public override Widget BuildToolbar(
            BuildContext context,
            Rect globalEditableRegion,
            double textLineHeight,
            Offset selectionMidpoint,
            IReadOnlyList<TextSelectionPoint> endpoints,
            ITextSelectionDelegate @delegate,
            IValueListenable<ClipboardStatus>? clipboardStatus,
            Offset? lastSecondaryTapDownPosition) => new SizedBox();

        public override Offset GetHandleAnchor(TextSelectionHandleType type, double textLineHeight) => Offset.Zero;

        public override Size GetHandleSize(double textLineHeight) => new Size(20.0, 20.0);
    }

    private sealed class HandlePainter : CustomPainter
    {
        public override void Paint(Canvas canvas, Size size)
        {
            canvas.DrawRect(Offset.Zero & size, new Paint() { Color = new Color(0xFF000000) });
        }

        public override bool ShouldRepaint(CustomPainter oldDelegate) => false;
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
}
