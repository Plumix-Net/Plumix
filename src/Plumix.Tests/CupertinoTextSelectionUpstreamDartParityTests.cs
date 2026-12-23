#pragma warning disable CS0618 // The upstream tests cover the deprecated canSelectAll.
using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: cupertino_ui/test/text_selection_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoTextSelectionUpstreamDartParityTests : UpstreamDartTestBase
{

    private MockClipboard _mockClipboard = null!;

    private static List<TextSelectionPoint> Globalize(IEnumerable<TextSelectionPoint> points, RenderBox box)
    {
        return points.Select<TextSelectionPoint, TextSelectionPoint>(point =>
        {
            return new TextSelectionPoint(box.LocalToGlobal(point.Point), point.Direction);
        }).ToList();
    }

    private void SetUp1()
    {
        _mockClipboard = new MockClipboard();
        AddTearDown(_mockClipboard.Dispose);
        // Fill the clipboard so that the Paste option is available in the text
        // selection menu.
        Clipboard.SetData(new ClipboardData("Clipboard data"));
    }

    private static Widget CreateEditableText(Key? key = null, string? text = null, TextSelection? selection = null)
    {
        var controller = new TextEditingController(text: text);
        controller.Selection = selection ?? TextSelection.Collapsed(offset: -1);
        AddTearDown(() => controller.Dispose());
        var focusNode = new FocusNode();
        AddTearDown(() => focusNode.Dispose());

        return new CupertinoApp(home: new EditableText(
            key: key,
            controller: controller,
            focusNode: focusNode,
            style: new TextStyle(),
            cursorColor: Color.FromARGB(0, 0, 0, 0),
            backgroundCursorColor: Color.FromARGB(0, 0, 0, 0)));
    }

    [Fact(DisplayName = "should return false when there is no text")]
    public void ShouldReturnFalseWhenThereIsNoText()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<EditableText.EditableTextState>(null);
        tester.PumpWidget(CreateEditableText(key: key));
        Assert.False(CupertinoTextSelectionControls.Instance.CanSelectAll(key.CurrentState!));
    }

    [Fact(DisplayName = "should return true when there is text and collapsed selection")]
    public void ShouldReturnTrueWhenThereIsTextAndCollapsedSelection()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<EditableText.EditableTextState>(null);
        tester.PumpWidget(CreateEditableText(key: key, text: "123"));
        Assert.True(CupertinoTextSelectionControls.Instance.CanSelectAll(key.CurrentState!));
    }

    [Fact(DisplayName = "should return false when there is text and partial uncollapsed selection")]
    public void ShouldReturnFalseWhenThereIsTextAndPartialUncollapsedSelection()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<EditableText.EditableTextState>(null);
        tester.PumpWidget(CreateEditableText(
            key: key,
            text: "123",
            selection: new TextSelection(BaseOffset: 1, ExtentOffset: 2)));
        Assert.False(CupertinoTextSelectionControls.Instance.CanSelectAll(key.CurrentState!));
    }

    [Fact(DisplayName = "should return false when there is text and full selection")]
    public void ShouldReturnFalseWhenThereIsTextAndFullSelection()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<EditableText.EditableTextState>(null);
        tester.PumpWidget(CreateEditableText(
            key: key,
            text: "123",
            selection: new TextSelection(BaseOffset: 0, ExtentOffset: 3)));
        Assert.False(CupertinoTextSelectionControls.Instance.CanSelectAll(key.CurrentState!));
    }

    // skip: isBrowser
    [Fact(DisplayName =
        "iOS selection handles scale with rich text (selection height style includeLineSpacingMiddle) (default)")]
    public void IOSSelectionHandlesScaleWithRichTextSelectionHeightStyleIncludeLineSpacingMiddleDefault()
    {
        SetUp1();
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.IOS);
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        AddTearDown(() => focusNode.Dispose());
        var controller = new RichTextController(textSpan: new TextSpan(children: [
            new TextSpan(text: "abc ", style: new TextStyle(FontSize: 100.0)),
            new TextSpan(text: "def ", style: new TextStyle(FontSize: 50.0)),
            new TextSpan(text: "hij", style: new TextStyle(FontSize: 25.0))
        ]));
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoTextField(
            controller: controller,
            focusNode: focusNode,
            style: new TextStyle(FontSize: 100.0),
            cursorColor: Color.FromARGB(0, 0, 0, 0),
            selectionControls: CupertinoTextSelectionControls.Instance,
            readOnly: true,
            decoration: null,
            padding: EdgeInsets.Zero))));

        EditableText.EditableTextState editableTextState = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // Double tap to select the second word.
        int index = 4;
        tester.TapAt(TextFieldDartTestBase.TextOffsetToPosition(tester, index));
        tester.Pump(Ms(50));
        tester.TapAt(TextFieldDartTestBase.TextOffsetToPosition(tester, index));
        tester.PumpAndSettle();
        Assert.True(editableTextState.SelectionOverlay!.HandlesAreVisible);
        Assert.Equal(4, controller.Selection.BaseOffset);
        Assert.Equal(7, controller.Selection.ExtentOffset);

        // Drag the right handle 2 letters to the right. Placing the end handle on
        // the third word. We use a small offset because the endpoint is on the very
        // corner of the handle.
        TextSelection selection = controller.Selection;
        RenderEditable renderEditable = editableTextState.RenderEditableObject;
        List<TextSelectionPoint> endpoints = Globalize(
            renderEditable.GetEndpointsForSelection(selection),
            renderEditable);
        Assert.Equal(2, endpoints.Count);

        Offset handlePos = endpoints[1].Point + new Offset(1.0, 1.0);
        Offset newHandlePos = TextFieldDartTestBase.TextOffsetToPosition(tester, 11);
        TestGesture gesture = tester.StartGesture(handlePos, PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(newHandlePos);
        tester.Pump();
        gesture.Up();
        tester.Pump();

        Assert.Equal(4, controller.Selection.BaseOffset);
        Assert.Equal(11, controller.Selection.ExtentOffset);

        // Find start and end handles and verify their sizes.
        Finds.OneWidget(Find.ByType<Overlay>());
        Finds.NWidgets(Find.Descendant(of: Find.ByType<Overlay>(), matching: Find.ByType<CustomPaint>()), 2);

        IEnumerable<RenderBox> handles = tester.RenderObjectList<RenderBox>(Find.Descendant(
            of: Find.ByType<Overlay>(),
            matching: Find.ByType<CustomPaint>()));

        // The handle height is determined by the formula:
        // textLineHeight + _kSelectionHandleRadius * 2 - _kSelectionHandleOverlap .
        // The text line height will be the value of the fontSize, of the largest word on the line.
        // The constant _kSelectionHandleRadius has the value of 6.
        // The constant _kSelectionHandleOverlap has the value of 1.5.
        // In the case of the start handle, which is located on the word 'def',
        // 100 + 6 * 2 - 1.5 = 110.5 .
        // In this case both selection handles are the same size because the selection
        // height style is set to BoxHeightStyle.max which means that the height of
        // the selection highlight will be the height of the largest word on the line.
        Assert.Equal(110.5, handles.First().Size.Height);
        Assert.Equal(110.5, handles.Last().Size.Height);
    }

    private sealed class RichTextController : TextEditingController
    {
        public RichTextController(TextSpan textSpan) : base(text: textSpan.ToPlainText())
        {
            TextSpan = textSpan;
        }

        public TextSpan TextSpan { get; }

        public override TextSpan BuildTextSpan(BuildContext context, TextStyle? style, bool withComposing)
        {
            return TextSpan;
        }
    }
}
