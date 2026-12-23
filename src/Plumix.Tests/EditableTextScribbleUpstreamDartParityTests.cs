using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/editable_text_scribble_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class EditableTextScribbleUpstreamDartParityTests
{
    private static readonly Color Blue = new Color(0xFF0000FF);

    private static readonly Color Grey = new Color(0xFF888888);

    private static readonly Color Black = new Color(0xFF000000);

    private TextStyle _textStyle = new TextStyle();

    private Color _cursorColor = Color.FromARGB(0xFF, 0xFF, 0x00, 0x00);

    private TextEditingController _controller = null!;

    private FocusNode _focusNode = null!;

    private void SetUp()
    {
        _controller = new TextEditingController();
        _focusNode = new FocusNode(debugLabel: "EditableText Node");
    }

    private void TearDown()
    {
        _controller.Dispose();
        _focusNode.Dispose();
    }

    [Theory(DisplayName = "selection rects sent even when character corners are outside of paintBounds")]
    [InlineData(TargetPlatform.IOS)]
    public void SelectionRectsSentEvenWhenCharacterCornersAreOutsideOfPaintBounds(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        List<List<SelectionRect>> log = [];
        SystemChannels.TextInput.SetMockMethodCallHandler((MethodCall methodCall) =>
        {
            if (methodCall.Method == "TextInput.setSelectionRects")
            {
                var args = (List<object?>)methodCall.Arguments!;
                List<SelectionRect> selectionRects = [];
                foreach (object? item in args)
                {
                    var rect = (List<object?>)item!;
                    selectionRects.Add(new SelectionRect(
                        position: (int)rect[4]!,
                        bounds: Rect.FromLTWH(
                            (double)rect[0]!,
                            (double)rect[1]!,
                            (double)rect[2]!,
                            (double)rect[3]!)));
                }
                log.Add(selectionRects);
            }
            return null;
        });

        var scrollController = new ScrollController();
        tester.AddTearDown(() => scrollController.Dispose());
        _controller.Text = "Text1";

        var editableTextKey = new LabeledGlobalKey<EditableText.EditableTextState>(null);

        void PumpEditableText(double? width = null, double? height = null, TextAlign textAlign = TextAlign.Start)
        {
            tester.PumpWidget(new MediaQuery(
                data: new MediaQueryData(),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Center(child: new SizedBox(
                        width: width,
                        height: height,
                        child: new EditableText(
                            controller: _controller,
                            textAlign: textAlign,
                            scrollController: scrollController,
                            maxLines: null,
                            focusNode: _focusNode,
                            cursorWidth: 0.0,
                            key: editableTextKey,
                            style: new TextStyle(),
                            cursorColor: Blue,
                            backgroundCursorColor: Grey))))));
        }

        // Set height to 1 pixel less than full height.
        PumpEditableText(height: 13.0);
        Assert.Empty(log);

        // Scroll so that the top of each character is above the top of the renderEditable
        // and the bottom of each character is below the bottom of the renderEditable.
        var offset = ViewportOffset.Fixed(0.5);
        tester.AddTearDown(() => offset.Dispose());
        editableTextKey.CurrentState!.RenderEditableObject.Offset = offset;

        tester.ShowKeyboard(Find.ByType<EditableText>());
        // We should get all the rects.
        Assert.Equal(
            (SelectionRect[])
            [
                new SelectionRect(position: 0, bounds: Rect.FromLTRB(0.0, -0.5, 14.0, 13.5)),
                new SelectionRect(position: 1, bounds: Rect.FromLTRB(14.0, -0.5, 28.0, 13.5)),
                new SelectionRect(position: 2, bounds: Rect.FromLTRB(28.0, -0.5, 42.0, 13.5)),
                new SelectionRect(position: 3, bounds: Rect.FromLTRB(42.0, -0.5, 56.0, 13.5)),
                new SelectionRect(position: 4, bounds: Rect.FromLTRB(56.0, -0.5, 70.0, 13.5)),
            ],
            log.Single());
        log.Clear();
    }

    [Theory(DisplayName = "showToolbar does nothing and returns false when already shown during Scribble selection")]
    [InlineData(TargetPlatform.IOS)]
    public void ShowToolbarDoesNothingAndReturnsFalseWhenAlreadyShownDuringScribbleSelection(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "Lorem ipsum dolor sit amet";
        var editableTextKey = new LabeledGlobalKey<EditableText.EditableTextState>(null);

        tester.PumpWidget(new TestWidgetsApp(home: new EditableText(
            key: editableTextKey,
            controller: _controller,
            backgroundCursorColor: Grey,
            focusNode: _focusNode,
            style: _textStyle,
            cursorColor: _cursorColor,
            selectionControls: TestTextSelectionHandleControls.Instance,
            contextMenuBuilder: (context, editableTextState) => new SizedBox(
                key: new ValueKey<string>("test-toolbar")))));

        Finds.Nothing(Find.ByKey(new ValueKey<string>("test-toolbar")));

        tester.ShowKeyboard(Find.ByType<EditableText>());

        tester.TestTextInput.StartScribbleInteraction();
        tester.TestTextInput.UpdateEditingValue(new TextEditingValue(
            text: _controller.Text,
            selection: new TextSelection(BaseOffset: 3, ExtentOffset: 4)));
        tester.PumpAndSettle();

        Finds.Nothing(Find.ByKey(new ValueKey<string>("test-toolbar")));

        Assert.True(editableTextKey.CurrentState!.ShowToolbar());
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByKey(new ValueKey<string>("test-toolbar")));

        Assert.False(editableTextKey.CurrentState!.ShowToolbar());
        tester.Pump();

        Finds.OneWidget(Find.ByKey(new ValueKey<string>("test-toolbar")));

        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByKey(new ValueKey<string>("test-toolbar")));

        tester.TestTextInput.FinishScribbleInteraction();
    }
}
