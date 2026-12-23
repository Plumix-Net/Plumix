using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: cupertino_ui/test/text_selection_test.dart (cupertino_ui 1.1.7); 'canSelectAll' and what the
// handle goldens show are in CupertinoTextSelectionControlsTests.

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoTextSelectionDartParityTests : CupertinoDartTestBase
{
    private readonly MockClipboardPlatform _clipboard = new("Clipboard data");

    public CupertinoTextSelectionDartParityTests()
    {
        AddTearDown(_clipboard.Dispose);
        SetPlatform(TargetPlatform.IOS);
    }

    private static Finder NextButton => Find.ByWidgetPredicate(
        widget => widget is CustomPaint { Painter: RightCupertinoChevronPainter });

    private static Finder BackButton => Find.ByWidgetPredicate(
        widget => widget is CustomPaint { Painter: LeftCupertinoChevronPainter });

    private static readonly string[] Labels =
        ["Cut", "Copy", "Paste", "Select All", "Look Up", "Search Web", "Share..."];

    /// <summary>Exactly these buttons, and these page buttons, are visible.</summary>
    private static void ExpectMenu(IReadOnlyList<string> visible, bool back = false, bool next = false)
    {
        foreach (string label in Labels.Union(visible))
        {
            Finds.NWidgets(Find.Text(label), visible.Contains(label) ? 1 : 0);
        }

        Finds.NWidgets(BackButton, back ? 1 : 0);
        Finds.NWidgets(NextButton, next ? 1 : 0);
    }

    private TextEditingController PumpField(
        string text = "abc def ghi",
        bool autofocus = false,
        int? maxLines = 1,
        IReadOnlyList<LocalizationsDelegate>? delegates = null)
    {
        TextEditingController controller = Track(new TextEditingController(text), value => value.Dispose());
        Tester.PumpWidget(new CupertinoApp(
            locale: new Locale("en", "us"),
            localizationsDelegates: delegates,
            home: new Directionality(TextDirection.Ltr, new MediaQuery(
                data: new MediaQueryData(Size: new Size(800.0, 600.0)),
                child: new Center(child: new CupertinoTextField(
                    autofocus: autofocus,
                    padding: maxLines == 1 ? null : EdgeInsets.All(8.0),
                    controller: controller,
                    maxLines: maxLines))))));
        Tester.Pump(); // Wait for autofocus to take effect.
        ExpectMenu([]);
        return controller;
    }

    private void DoubleTap(int index, double interval = 200)
    {
        Offset position = TextOffsetToPosition(index);
        Tester.TapAt(position);
        Tester.Pump(Ms(interval));
        Tester.TapAt(position);
        Tester.PumpAndSettle();
    }

    private void TapPage(Finder button)
    {
        Tester.TapAt(Tester.GetCenter(button));
        Tester.PumpAndSettle();
    }

    private void SetPhysicalSize(Size size)
    {
        Tester.View.PhysicalSize = size;
        AddTearDown(Tester.View.ResetPhysicalSize);
    }

    [Fact(DisplayName = "All menu items show when they fit.")]
    public void AllItemsShowWhenTheyFit()
    {
        PumpField(autofocus: true);
        // Long press on an empty space to show the selection menu.
        Tester.LongPressAt(TextOffsetToPosition(4));
        Tester.PumpAndSettle();
        ExpectMenu(["Paste", "Select All"]);

        // Double tap to select a word and show the full selection menu.
        DoubleTap(1);
        ExpectMenu(["Cut", "Copy", "Paste", "Look Up", "Search Web", "Share..."]);
    }

    [Fact(DisplayName = "When a menu item doesn't fit, a second page is used.")]
    public void UsesASecondPage()
    {
        SetPhysicalSize(new Size(1000, 800));
        PumpField();
        DoubleTap(1);
        ExpectMenu(["Cut", "Copy"], next: true);
        TapPage(NextButton);
        ExpectMenu(["Paste"], back: true, next: true);
        TapPage(NextButton);
        ExpectMenu(["Look Up"], back: true, next: true);
        TapPage(NextButton);
        ExpectMenu(["Search Web"], back: true, next: true);
        TapPage(BackButton);
        TapPage(BackButton);
        TapPage(BackButton);
        ExpectMenu(["Cut", "Copy"], next: true);
    }

    [Fact(DisplayName = "A smaller menu puts each button on its own page.")]
    public void EachButtonOnItsOwnPage()
    {
        SetPhysicalSize(new Size(640, 800));
        PumpField();
        DoubleTap(1);
        string[] pages = ["Cut", "Copy", "Paste", "Look Up", "Search Web", "Share..."];
        for (int page = 0; page < pages.Length; page++)
        {
            ExpectMenu([pages[page]], back: page > 0, next: page < pages.Length - 1);
            if (page < pages.Length - 1)
            {
                TapPage(NextButton);
            }
        }

        for (int page = pages.Length - 1; page > 0; page--)
        {
            TapPage(BackButton);
        }

        Finds.NWidgets(Find.ByType<CupertinoTextSelectionToolbarButton>(), 2);
        ExpectMenu(["Cut"], next: true);
    }

    [Fact(DisplayName = "Handles very long locale strings")]
    public void HandlesVeryLongLocaleStrings()
    {
        var localizations = new LongCupertinoLocalizations();
        PumpField(
            autofocus: true,
            delegates: [new LongCupertinoLocalizationsDelegate(), DefaultWidgetsLocalizations.Delegate]);
        Tester.LongPressAt(TextOffsetToPosition(4));
        Tester.PumpAndSettle();
        ExpectMenu([localizations.PasteButtonLabel], next: true);
        TapPage(NextButton);
        ExpectMenu([localizations.SelectAllButtonLabel], back: true);

        // Tap select all to show the full selection menu.
        TapTextAndSettle(localizations.SelectAllButtonLabel);
        ExpectMenu([localizations.CutButtonLabel], next: true);
        TapPage(NextButton);
        ExpectMenu([localizations.CopyButtonLabel], back: true, next: true);
        TapPage(NextButton);
        ExpectMenu([localizations.PasteButtonLabel], back: true, next: true);
        TapPage(BackButton);
        ExpectMenu([localizations.CopyButtonLabel], back: true, next: true);
        TapPage(BackButton);
        ExpectMenu([localizations.CutButtonLabel], next: true);
    }

    [Fact(DisplayName = "When selecting multiple lines over max lines")]
    public void SelectingMultipleLinesOverMaxLines()
    {
        PumpField("abc\ndef\nghi\njkl\nmno\npqr", autofocus: true, maxLines: 2);
        Tester.LongPressAt(TextOffsetToPosition(1));
        Tester.PumpAndSettle();
        ExpectMenu(["Paste", "Select All"]);
        TapTextAndSettle("Select All");
        ExpectMenu(["Cut", "Copy", "Paste", "Look Up", "Search Web", "Share..."]);

        // The toolbar's bottom is above the text field: 7 arrow, 44 content, 8 distance, 8 padding of the field.
        Offset toolbar = Tester.GetTopLeft(Find.ByType<CupertinoTextSelectionToolbarButton>().First);
        Offset field = Tester.GetTopLeft(Find.ByType<CupertinoTextField>());
        Assert.Equal(field.Dy, toolbar.Dy + 7.0 + 44.0 + 8.0 - 8.0);
    }

    [Theory(DisplayName = "iOS selection handles scale with rich text (grapheme clusters) "
        + "(selection height style …)")]
    [InlineData(false, BoxHeightStyle.Tight, 60.5, 35.5)]
    [InlineData(false, null, 110.5, 110.5)]
    [InlineData(true, BoxHeightStyle.Tight, 60.5, 45.5)]
    [InlineData(true, null, 110.5, 110.5)]
    public void HandlesScaleWithRichText(
        bool graphemeClusters,
        BoxHeightStyle? heightStyle,
        double startHeight,
        double endHeight)
    {
        List<InlineSpan> spans = [Span("abc ", 100.0), Span("def ", 50.0)];
        if (graphemeClusters)
        {
            spans.Add(Span("👨‍👩‍👦 ", 35.0));
        }

        spans.Add(Span("hij", 25.0));
        CheckHandles(
            spans,
            fontSize: 100.0,
            heightStyle,
            initial: new TextSelection(4, 7),
            dragTo: graphemeClusters ? 16 : 11,
            startHeight,
            endHeight);
    }

    [Fact(DisplayName = "iOS selection handles scaling falls back to preferredLineHeight when the current frame does "
        + "not match the previous with a tight selection height style")]
    public void HandlesFallBackToPreferredLineHeight() => CheckHandles(
        [Span("abc", 40.0), Span("def", 50.0)],
        fontSize: 50.0,
        BoxHeightStyle.Tight,
        initial: new TextSelection(0, 6),
        dragTo: 3,
        startHeight: 50.5,
        endHeight: 50.5);

    private static TextSpan Span(string text, double fontSize) =>
        new(text: text, style: new TextStyle(FontSize: fontSize));

    private void CheckHandles(
        IReadOnlyList<InlineSpan> spans,
        double fontSize,
        BoxHeightStyle? heightStyle,
        TextSelection initial,
        int dragTo,
        double startHeight,
        double endHeight)
    {
        var controller = new RichTextController(new TextSpan(children: spans));
        AddTearDown(controller.Dispose);
        Tester.PumpWidget(new CupertinoApp(home: new Center(child: CupertinoTextField.Borderless(
            controller: controller,
            focusNode: NewFocusNode(),
            style: new TextStyle(FontSize: fontSize),
            cursorColor: Color.FromARGB(0, 0, 0, 0),
            selectionHeightStyle: heightStyle,
            selectionControls: CupertinoTextSelectionControls.Instance,
            readOnly: true,
            padding: EdgeInsets.Zero))));
        EditableText.EditableTextState state =
            Tester.State<EditableText.EditableTextState>(Find.ByType<EditableText>());

        // Double tap to select the second word.
        DoubleTap(4, interval: 50);
        Assert.True(state.SelectionOverlay!.HandlesAreVisible);
        Assert.Equal(initial, controller.Selection);

        // Drag the right handle until the new position. We use a small offset because the endpoint is on the very
        // corner of the handle.
        RenderEditable editable = FindRenderEditable();
        IReadOnlyList<TextSelectionPoint> endpoints = editable.GetEndpointsForSelection(controller.Selection);
        Assert.Equal(2, endpoints.Count);
        Offset handle = editable.LocalToGlobal(endpoints[1].Point) + new Offset(1.0, 1.0);
        Offset target = TextOffsetToPosition(dragTo);
        TestGesture gesture = StartGesture(handle);
        Tester.Pump();
        gesture.MoveTo(target);
        Tester.Pump();
        gesture.Up();
        Tester.Pump();
        Assert.Equal(new TextSelection(initial.BaseOffset, dragTo), controller.Selection);

        // Find start and end handles and verify their sizes.
        Finds.OneWidget(Find.ByType<Overlay>());
        IReadOnlyList<RenderBox> handles = Tester.RenderObjectList<RenderBox>(
            Find.Descendant(of: Find.ByType<Overlay>(), matching: Find.ByType<CustomPaint>()));
        Assert.Equal(2, handles.Count);
        Close(startHeight, handles[0].Size.Height, 1e-4);
        Close(endHeight, handles[1].Size.Height, 1e-4);
    }

    private sealed class RichTextController(TextSpan textSpan) : TextEditingController(textSpan.ToPlainText())
    {
        public override TextSpan BuildTextSpan(BuildContext context, TextStyle? style, bool withComposing) => textSpan;
    }

    private sealed class LongCupertinoLocalizations : DefaultCupertinoLocalizations
    {
        public override string CutButtonLabel => "Cutttttttttttttttttttttttttttttttttttttttttttt";

        public override string CopyButtonLabel => "Copyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyy";

        public override string PasteButtonLabel => "Pasteeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeee";

        public override string SelectAllButtonLabel => "Select Allllllllllllllllllllllllllllllll";
    }

    private sealed class LongCupertinoLocalizationsDelegate : LocalizationsDelegate<CupertinoLocalizations>
    {
        public override bool IsSupported(Locale locale) => locale.LanguageCode == "en";

        public override CupertinoLocalizations LoadTyped(Locale locale) => new LongCupertinoLocalizations();

        public override bool ShouldReload(LocalizationsDelegate oldDelegate) => false;
    }
}
