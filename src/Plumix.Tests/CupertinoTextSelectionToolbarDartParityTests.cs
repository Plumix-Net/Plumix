using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: cupertino_ui/test/text_selection_toolbar_test.dart, text_selection_toolbar_button_test.dart,
// desktop_text_selection_toolbar_test.dart, desktop_text_selection_toolbar_button_test.dart,
// spell_check_suggestions_toolbar_test.dart, adaptive_text_selection_toolbar_test.dart (cupertino_ui 1.1.8).

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoTextSelectionToolbarDartParityTests : CupertinoDartTestBase
{
    private const double ToolbarContentDistance = 8.0;
    private const double ToolbarArrowHeight = 7.0;
    private static readonly Color ToolbarShadowColor = new(0x33000000);

    private static Finder NextButton => Find.ByWidgetPredicate(
        widget => widget is CustomPaint { Painter: RightCupertinoChevronPainter });

    private static Finder BackButton => Find.ByWidgetPredicate(
        widget => widget is CustomPaint { Painter: LeftCupertinoChevronPainter });

    private static Finder Box => Find.ByType<TestBox>();

    private static bool IsMobile => PlatformDefaults.TargetPlatform
        is TargetPlatform.Android or TargetPlatform.IOS or TargetPlatform.Fuchsia;

    private void PumpCentered(Widget child, CupertinoThemeData? theme = null) =>
        Tester.PumpWidget(new CupertinoApp(theme: theme, home: new Center(child: child)));

    private void TapPageButton(Finder button)
    {
        Tester.TapAt(Tester.GetCenter(button));
        Tester.PumpAndSettle();
    }

    private static void ExpectPageButtons(bool back, bool next)
    {
        Finds.NWidgets(BackButton, back ? 1 : 0);
        Finds.NWidgets(NextButton, next ? 1 : 0);
    }

    private static CupertinoTextSelectionToolbar Toolbar(IReadOnlyList<Widget> children) => new(
        anchorAbove: new Offset(50.0, 100.0),
        anchorBelow: new Offset(50.0, 200.0),
        children: children);

    private static List<Widget> Boxes(int count) =>
        Enumerable.Range(0, count).Select(_ => (Widget)new TestBox()).ToList();

    // text_selection_toolbar_test.dart

    [Fact(DisplayName = "chevrons point to the correct side")]
    public void ChevronsPointToTheCorrectSide()
    {
        void ExpectNext() => PaintAssert.Paints(NextButton, PaintPattern.Paints
            .Line(p1: new Offset(2.5, 0), p2: new Offset(7.5, 5))
            .Line(p1: new Offset(7.5, 5), p2: new Offset(2.5, 10)));
        void ExpectBack() => PaintAssert.Paints(BackButton, PaintPattern.Paints
            .Line(p1: new Offset(7.5, 0), p2: new Offset(2.5, 5))
            .Line(p1: new Offset(2.5, 5), p2: new Offset(7.5, 10)));

        PumpCentered(Toolbar(Boxes(15)));
        ExpectPageButtons(back: false, next: true);
        ExpectNext();
        TapPageButton(NextButton);
        ExpectPageButtons(back: true, next: true);
        ExpectBack();
        ExpectNext();
        TapPageButton(NextButton);
        ExpectPageButtons(back: true, next: false);
        ExpectBack();
    }

    [Fact(DisplayName = "paginates children if they overflow")]
    public void PaginatesChildren()
    {
        void Expect(int boxes, bool back, bool next)
        {
            Finds.NWidgets(Box, boxes);
            ExpectPageButtons(back, next);
        }

        PumpCentered(Toolbar(Boxes(7)));
        // All children fit on the screen, so they are all rendered.
        Expect(7, back: false, next: false);

        // Adding one more child makes the children overflow.
        PumpCentered(Toolbar(Boxes(8)));
        Tester.PumpAndSettle();
        Expect(7, back: false, next: true);

        // Tap the overflow next button to show the next page of children, and the back one to return.
        TapPageButton(NextButton);
        Expect(1, back: true, next: false);
        TapPageButton(BackButton);
        Expect(7, back: false, next: true);

        // Adding 7 more children overflows onto a third page, whose middle page shows both buttons.
        PumpCentered(Toolbar(Boxes(14)));
        Tester.PumpAndSettle();
        Expect(7, back: false, next: true);
        TapPageButton(NextButton);
        Expect(6, back: true, next: true);
        TapPageButton(NextButton);
        Expect(1, back: true, next: false);
        TapPageButton(BackButton);
        Expect(6, back: true, next: true);
        TapPageButton(BackButton);
        Expect(7, back: false, next: true);
    }

    // Regression test for https://github.com/flutter/flutter/issues/196649.
    [Fact(DisplayName = "reports children on other pages as not painted")]
    public void ReportsChildrenOnOtherPagesAsNotPainted()
    {
        PumpCentered(Toolbar(Boxes(8)));

        static bool PaintedByToolbarItems(Element element)
        {
            RenderObject child = element.FindRenderObject()!;
            RenderObject parent = child.Parent!;
            while (parent is not RenderCupertinoTextSelectionToolbarItems)
            {
                child = parent;
                parent = parent.Parent!;
            }

            return parent.PaintsChild(child);
        }

        Assert.Equal(
            [.. Enumerable.Repeat(true, 7), false],
            Find.ByType<TestBox>(skipOffstage: false).Evaluate(Tester).Select(PaintedByToolbarItems));
    }

    [Fact(DisplayName = "rapidly paginating while reverse animation is in progress does not throw")]
    public void RapidlyPaginatingDoesNotThrow()
    {
        PumpCentered(Toolbar(Boxes(15)));
        Finds.OneWidget(NextButton);

        // Trigger next page twice while the 125ms reverse transition animation is in progress.
        Tester.TapAt(Tester.GetCenter(NextButton));
        Tester.Pump(TimeSpan.FromMilliseconds(20));
        TapPageButton(NextButton);
        Assert.Null(Tester.TakeException());
        ExpectPageButtons(back: true, next: true);

        // Trigger previous page twice while the reverse transition animation is in progress.
        Tester.TapAt(Tester.GetCenter(BackButton));
        Tester.Pump(TimeSpan.FromMilliseconds(20));
        TapPageButton(BackButton);
        Assert.Null(Tester.TakeException());
        ExpectPageButtons(back: false, next: true);
    }

    [Fact(DisplayName = "paginating right as reverse transition completes does not leave toolbar invisible")]
    public void PaginatingAsReverseTransitionCompletesDoesNotLeaveToolbarInvisible()
    {
        PumpCentered(Toolbar(Boxes(15)));
        Tester.TapAt(Tester.GetCenter(NextButton));
        Tester.Pump();
        Tester.Pump(TimeSpan.FromMilliseconds(50));

        TestGesture gesture = Tester.StartGesture(Tester.GetCenter(NextButton), PointerDeviceKind.Touch);
        Tester.Pump(TimeSpan.FromMilliseconds(25));
        gesture.MoveBy(new Offset(-50.0, 0.0), timeStamp: TimeSpan.FromMilliseconds(25));
        Tester.Pump(TimeSpan.FromMilliseconds(51));
        gesture.MoveBy(new Offset(-50.0, 0.0), timeStamp: TimeSpan.FromMilliseconds(60));
        gesture.Up(timeStamp: TimeSpan.FromMilliseconds(76));
        Tester.PumpAndSettle();

        FadeTransition fade = Tester.Widget<FadeTransition>(Find.Ancestor(
            of: Find.ByType<AnimatedSize>(),
            matching: Find.ByType<FadeTransition>()));
        Assert.Equal(1.0, fade.Opacity.Value);
        ExpectPageButtons(back: true, next: false);
    }

    [Fact(DisplayName = "does not paginate if children fit with zero margin")]
    public void DoesNotPaginateWithZeroMargin()
    {
        const double physicalPixel = 1.0 / 3.0;
        PumpCentered(new SizedBox(
            width: (7 * TestBox.ItemWidth) + (6 * (physicalPixel + (2 * physicalPixel))) + (2 * 8.0),
            child: Toolbar(Boxes(7))));
        Finds.NWidgets(Box, 7);
        ExpectPageButtons(back: false, next: false);
    }

    [Fact(DisplayName = "correctly sizes large toolbar buttons")]
    public void SizesLargeButtons()
    {
        Key[] keys = [new UniqueKey(), new UniqueKey(), new UniqueKey(), new UniqueKey()];
        double[] widths = [100, 300, 100, 100];
        PumpCentered(new SizedBox(
            width: 420,
            child: Toolbar(keys.Select((key, i) => (Widget)new SizedBox(key: key, width: widths[i])).ToList())));
        void ExpectVisible(params int[] visible)
        {
            for (int i = 0; i < keys.Length; i++)
            {
                Finds.NWidgets(Find.ByKey(keys[i]), visible.Contains(i) ? 1 : 0);
            }
        }

        ExpectVisible(0);
        TapPageButton(NextButton);
        ExpectVisible(1);
        Assert.Equal(300, Tester.GetSize(Find.ByKey(keys[1])).Width);
        TapPageButton(NextButton);
        ExpectVisible(2, 3);
    }

    /// <summary>The three-color toolbar below a 12px top padding.</summary>
    private void PumpAnchored(double anchorAboveY, CupertinoThemeData? theme = null) => PumpCentered(
        new Builder(context =>
        {
            MediaQueryData data = MediaQuery.Of(context);
            return new MediaQuery(
                data: data.CopyWith(padding: data.ViewPadding.CopyWith(top: 12.0)),
                child: new CupertinoTextSelectionToolbar(
                    anchorAbove: new Offset(50.0, anchorAboveY),
                    anchorBelow: new Offset(50.0, 500.0),
                    children:
                    [
                        new Container(color: new Color(0xFFFF0000), width: 50.0, height: 50.0),
                        new Container(color: new Color(0xFF00FF00), width: 50.0, height: 50.0),
                        new Container(color: new Color(0xFF0000FF), width: 50.0, height: 50.0),
                    ]));
        }),
        theme);

    [Fact(DisplayName = "positions itself at anchorAbove if it fits")]
    public void PositionsItselfAboveIfItFits()
    {
        double ToolbarY() => Tester.GetTopLeft(Find.ByType<CupertinoTextSelectionToolbarContent>()).Dy;

        // When the toolbar doesn't fit above anchorAbove, it positions itself below anchorBelow.
        PumpAnchored(anchorAboveY: 0.0);
        Assert.Equal(500.0 + ToolbarContentDistance, ToolbarY());
        CustomSingleChildLayout layout = Tester.Widget<CustomSingleChildLayout>(
            Find.ByType<CustomSingleChildLayout>());
        Assert.Equal(
            500.0 - 12.0 - 8.0 + ToolbarContentDistance,
            Assert.IsType<TextSelectionToolbarLayoutDelegate>(layout.Delegate).AnchorBelow.Dy);

        // Even when it barely doesn't fit.
        PumpAnchored(anchorAboveY: 70.0);
        Assert.Equal(500.0 + ToolbarContentDistance, ToolbarY());

        // When it does fit above anchorAbove, it positions itself there.
        PumpAnchored(anchorAboveY: 80.0);
        Assert.Equal(80.0 - 50.0 + ToolbarArrowHeight - ToolbarContentDistance, ToolbarY());
    }

    [Fact(DisplayName = "Arrow points upwards if toolbar is below the anchor")]
    public void ArrowPointsUpwardsBelowTheAnchor()
    {
        Tester.PumpWidget(new CupertinoApp(home: new Builder(context => new MediaQuery(
            data: MediaQuery.Of(context).CopyWith(padding: EdgeInsets.Only(top: 59.0)),
            child: new Padding(
                EdgeInsets.Symmetric(vertical: 51.0),
                new CupertinoTextSelectionToolbar(
                    anchorAbove: new Offset(15.0, 117.0),
                    anchorBelow: new Offset(15.0, 140.0),
                    children: [new SizedBox(height: 56.0)]))))));
        PaintAssert.Paints(Find.ByType<CupertinoTextSelectionToolbarShape>(), PaintPattern.Paints
            .RRect()
            .Something(call => call.Method == "clipPath"
                && call.Path!.Contains(new Offset(18.0, 49.0))
                && call.Path.Contains(new Offset(25.0, 42.0))
                && !call.Path.Contains(new Offset(18.0, 0.0))
                && !call.Path.Contains(new Offset(25.0, 7.0))));
    }

    [Fact(DisplayName = "can create and use a custom toolbar")]
    public void CustomToolbar()
    {
        var controller = new TextEditingController("Select me custom menu");
        AddTearDown(controller.Dispose);
        PumpCentered(new CupertinoTextField(
            controller: controller,
            selectionControls: new CustomControls()));
        // The selection menu is not initially shown.
        Finds.Nothing(Find.Text("Custom button"));

        TestGesture gesture = StartGesture(TextOffsetToPosition(11));
        Tester.Pump(Seconds(2));
        gesture.Up();
        Tester.Pump();
        // The custom selection menu is shown.
        Finds.OneWidget(Find.Text("Custom button"));
        foreach (string label in (string[])["Cut", "Copy", "Paste", "Select all"])
        {
            Finds.Nothing(Find.Text(label));
        }
    }

    [Theory(DisplayName = "draws dark buttons in dark mode and light button in light mode when theme is … and "
        + "MediaQuery is …")]
    [InlineData(Brightness.Light, Brightness.Light)]
    [InlineData(Brightness.Light, Brightness.Dark)]
    [InlineData(Brightness.Dark, Brightness.Light)]
    [InlineData(Brightness.Dark, Brightness.Dark)]
    [InlineData(null, Brightness.Light)]
    [InlineData(null, Brightness.Dark)]
    public void ButtonBrightness(Brightness? themeBrightness, Brightness mediaBrightness)
    {
        PumpCentered(
            new Builder(context => new MediaQuery(
                data: MediaQuery.Of(context).CopyWith(platformBrightness: mediaBrightness),
                child: new CupertinoTextSelectionToolbar(
                    anchorAbove: new Offset(100.0, 0.0),
                    anchorBelow: new Offset(100.0, 0.0),
                    children: [CupertinoTextSelectionToolbarButton.TextButton(() => { }, "Button")]))),
            new CupertinoThemeData(brightness: themeBrightness));
        Finds.OneWidget(Find.ByType<CupertinoButton>());
        Text text = Tester.Widget<Text>(
            Find.Descendant(of: Find.ByType<CupertinoButton>(), matching: Find.ByType<Text>()));
        ColorMatchers.AssertSameColorAs(
            (themeBrightness ?? mediaBrightness) == Brightness.Dark ? CupertinoColors.White : CupertinoColors.Black,
            text.Style!.Color!);
    }

    [Fact(DisplayName = "draws a shadow below the toolbar in light mode")]
    public void DrawsAShadowInLightMode()
    {
        const double dividerWidth = 1.0 / 3.0;
        var light = new CupertinoThemeData(brightness: Brightness.Light);
        void Expect(double top, double bottom) => PaintAssert.Paints(
            Find.ByType<CupertinoTextSelectionToolbar>(),
            PaintPattern.Paints.RRect(
                RRect.FromLTRBR(8.0, top, 158.0 + (2 * dividerWidth), bottom, Radius.Circular(8.0)),
                ToolbarShadowColor));

        PumpAnchored(anchorAboveY: 0.0, light);
        Expect(515.0, 558.0);
        // When the toolbar is above the anchor, the shadow is below the content, above the arrow.
        PumpAnchored(anchorAboveY: 80.0, light);
        Expect(29.0, 72.0);
    }

    // text_selection_toolbar_button_test.dart, desktop_text_selection_toolbar_button_test.dart

    private static Widget Button(bool desktop, Action? onPressed) => desktop
        ? new CupertinoDesktopTextSelectionToolbarButton(onPressed, new Text("Tap me"))
        : new CupertinoTextSelectionToolbarButton(onPressed, new Text("Tap me"));

    [Theory(DisplayName = "can press / passing null to onPressed disables the button")]
    [InlineData(false)]
    [InlineData(true)]
    public void CanPress(bool desktop)
    {
        bool pressed = false;
        PumpCentered(Button(desktop, () => pressed = true));
        Assert.False(pressed);
        TapText("Tap me");
        Assert.True(pressed);

        PumpCentered(Button(desktop, null));
        Assert.False(Tester.Widget<CupertinoButton>(Find.ByType<CupertinoButton>()).Enabled);
    }

    [Fact(DisplayName = "background darkens when pressed")]
    public void BackgroundDarkensWhenPressed()
    {
        PumpCentered(Button(desktop: false, () => { }));
        Finder button = Find.ByType<CupertinoTextSelectionToolbarButton>();
        Color Background() => Assert.IsType<ShapeDecoration>(Tester.Widget<DecoratedBox>(
            Find.Descendant(of: button, matching: Find.ByType<DecoratedBox>())).Decoration).Color!;

        // Originally the background is transparent.
        ColorMatchers.AssertSameColorAs(CupertinoColors.Transparent, Background());
        TestGesture gesture = StartGesture(Tester.GetCenter(button));
        Tester.PumpAndSettle();
        // When pressed the background darkens.
        ColorMatchers.AssertSameColorAs(new Color(0x10000000), Background());
        gesture.Up();
        Tester.PumpAndSettle();
        // Original color is restored.
        ColorMatchers.AssertSameColorAs(CupertinoColors.Transparent, Background());
    }

    [Fact(DisplayName = "keeps contrast with background on hover")]
    public void DesktopButtonKeepsContrastOnHover()
    {
        PumpCentered(CupertinoDesktopTextSelectionToolbarButton.TextButton(() => { }, "Tap me"));
        Finder button = Find.ByType<CupertinoDesktopTextSelectionToolbarButton>();
        Color TextColor() => Tester.FirstWidget<Text>(Find.Text("Tap me")).Style!.Color!;
        ColorMatchers.AssertSameColorAs(CupertinoColors.Black, TextColor());

        // Hover gesture
        TestGesture gesture = AddMouse();
        gesture.MoveTo(Tester.GetCenter(button));
        Tester.PumpAndSettle();
        // The color changes to primaryContrastingColor.
        ColorMatchers.AssertSameColorAs(
            CupertinoTheme.Of(Tester.Element(button)).PrimaryContrastingColor,
            TextColor());
    }

    [Fact(DisplayName = "pressedOpacity defaults to 0.1")]
    public void DesktopButtonPressedOpacity()
    {
        PumpCentered(Button(desktop: true, () => { }));
        Finder button = Find.ByType<CupertinoDesktopTextSelectionToolbarButton>();
        double Opacity() => Tester.Widget<FadeTransition>(
            Find.Descendant(of: button, matching: Find.ByType<FadeTransition>())).Opacity.Value;
        Assert.Equal(1.0, Opacity());
        TestGesture gesture = StartGesture(Tester.GetCenter(button));
        Tester.PumpAndSettle();
        // Opacity changes when pressed.
        Assert.Equal(0.7, Opacity());
        gesture.Up();
        Tester.PumpAndSettle();
        // Opacity returns after released.
        Assert.Equal(1.0, Opacity());
    }

    // desktop_text_selection_toolbar_test.dart

    [Fact(DisplayName = "has correct backdrop filters / has shadow / is translucent / positions itself at the anchor")]
    public void DesktopToolbarSurface()
    {
        var anchor = new Offset(30.0, 40.0);
        PumpCentered(new CupertinoDesktopTextSelectionToolbar(anchor, [Button(desktop: true, () => { })]));
        Finder toolbar = Find.ByType<CupertinoDesktopTextSelectionToolbar>();
        Assert.IsType<ImageFilter.Compose>(Tester.FirstWidget<BackdropFilter>(
            Find.Descendant(of: toolbar, matching: Find.ByType<BackdropFilter>())).Filter);
        List<ShapeDecoration> decorations = Tester.WidgetList<DecoratedBox>(
                Find.Descendant(of: toolbar, matching: Find.ByType<DecoratedBox>()))
            .Take(2)
            .Select(box => Assert.IsType<ShapeDecoration>(box.Decoration))
            .ToList();
        Assert.NotNull(decorations[0].Shadows);
        Assert.True(decorations[1].Color!.Opacity < 1.0);

        // Greater than due to padding internal to the toolbar.
        Offset topLeft = Tester.GetTopLeft(Find.ByType<CupertinoDesktopTextSelectionToolbarButton>());
        Assert.True(topLeft.Dx > anchor.Dx && topLeft.Dy > anchor.Dy);
    }

    // spell_check_suggestions_toolbar_test.dart

    private static List<ContextMenuButtonItem> Items(params string[] labels) =>
        labels.Select(label => new ContextMenuButtonItem(() => { }, label: label)).ToList();

    [DebugOnlyFact(DisplayName = "more than three suggestions throws an error")]
    public void MoreThanThreeSuggestions()
    {
        var anchors = new TextSelectionToolbarAnchors(Offset.Zero);
        PumpCentered(new CupertinoSpellCheckSuggestionsToolbar(anchors, Items("hello", "yellow", "yell")));
        Assert.Throws<AssertionError>(() =>
            new CupertinoSpellCheckSuggestionsToolbar(anchors, Items("hello", "yellow", "yell", "yeller")));
    }

    private EditableText.EditableTextState PumpMisspelledField(
        TextEditingController controller,
        params string[] suggestions)
    {
        PumpCentered(new CupertinoTextField(
            controller: controller,
            spellCheckConfiguration: new SpellCheckConfiguration(
                spellCheckService: new FakeSpellCheckService(suggestions))));
        Tester.EnterText(Find.ByType<EditableText>(), "a helo b");
        controller.Selection = TextSelection.Collapsed(4);
        Tester.Pump();
        return Tester.State<EditableText.EditableTextState>(Find.ByType<EditableText>());
    }

    [Fact(DisplayName = "buildSuggestionButtons only considers the first three suggestions")]
    public void OnlyTheFirstThreeSuggestions()
    {
        var controller = new TextEditingController();
        AddTearDown(controller.Dispose);
        EditableText.EditableTextState state =
            PumpMisspelledField(controller, "hello", "yellow", "yell", "yeller");
        IReadOnlyList<ContextMenuButtonItem> items = CupertinoSpellCheckSuggestionsToolbar.BuildButtonItems(state)!;
        Assert.Equal(["hello", "yellow", "yell"], items.Select(item => item.Label));

        items[0].OnPressed!();
        Tester.Pump();
        Assert.Equal("a hello b", controller.Text);
        Assert.Equal(TextSelection.Collapsed(7), controller.Selection);
    }

    [Fact(DisplayName = "buildButtonItems builds a disabled \"No Replacements Found\" button when no suggestions")]
    public void NoSuggestions()
    {
        var controller = new TextEditingController();
        AddTearDown(controller.Dispose);
        EditableText.EditableTextState state = PumpMisspelledField(controller);
        ContextMenuButtonItem item = Assert.Single(CupertinoSpellCheckSuggestionsToolbar.BuildButtonItems(state)!);
        Assert.Equal("No Replacements Found", item.Label);
        Assert.Null(item.OnPressed);
    }

    // adaptive_text_selection_toolbar_test.dart

    [Theory(DisplayName = "Builds the right toolbar on each platform, including web, and shows buttonItems / "
        + "Builds the correct button per-platform")]
    [MemberData(nameof(AllPlatforms))]
    public void BuildsTheRightToolbar(TargetPlatform platform)
    {
        SetPlatform(platform);
        PumpCentered(CupertinoAdaptiveTextSelectionToolbar.FromButtonItems(
            Items("Click me"),
            new TextSelectionToolbarAnchors(Offset.Zero)));
        Finds.OneWidget(Find.Text("Click me"));
        Finds.NWidgets(Find.ByType<CupertinoTextSelectionToolbar>(), IsMobile ? 1 : 0);
        Finds.NWidgets(Find.ByType<CupertinoDesktopTextSelectionToolbar>(), IsMobile ? 0 : 1);

        PumpCentered(new Builder(context => new Column(
            children: CupertinoAdaptiveTextSelectionToolbar.GetAdaptiveButtons(context, Items("Click me")))));
        Finds.OneWidget(Find.Text("Click me"));
        Finds.NWidgets(Find.ByType<CupertinoTextSelectionToolbarButton>(), IsMobile ? 1 : 0);
        Finds.NWidgets(Find.ByType<CupertinoDesktopTextSelectionToolbarButton>(), IsMobile ? 0 : 1);
    }

    [Theory(DisplayName = "Can build children directly as well / Builds empty toolbar when children and "
        + "buttonItems are null")]
    [MemberData(nameof(AllPlatforms))]
    public void BuildsChildrenOrNothing(TargetPlatform platform)
    {
        SetPlatform(platform);
        Key key = new UniqueKey();
        var anchors = new TextSelectionToolbarAnchors(Offset.Zero);
        PumpCentered(new CupertinoAdaptiveTextSelectionToolbar([new Container(key: key)], anchors));
        Finds.OneWidget(Find.ByKey(key));

        PumpCentered(new CupertinoAdaptiveTextSelectionToolbar(children: null, anchors));
        Assert.Equal(Size.Zero, Tester.GetSize(Find.ByType<CupertinoAdaptiveTextSelectionToolbar>()));
        Assert.Null(Tester.TakeException());
    }

    [Theory(DisplayName = "Can build from EditableTextState")]
    [MemberData(nameof(AllPlatforms))]
    public void BuildsFromEditableTextState(TargetPlatform platform)
    {
        SetPlatform(platform);
        using var clipboard = new MockClipboardPlatform("Clipboard data");
        Key key = new UniqueKey();
        var controller = new TextEditingController();
        AddTearDown(controller.Dispose);
        Tester.PumpWidget(new CupertinoApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 400,
                child: new EditableText(
                    controller: controller,
                    backgroundCursorColor: new Color(0xFF00FFFF),
                    focusNode: NewFocusNode(),
                    style: new TextStyle(),
                    cursorColor: new Color(0xFF00FFFF),
                    selectionControls: CupertinoTextSelectionHandleControls.Instance,
                    contextMenuBuilder: (_, state) =>
                        CupertinoAdaptiveTextSelectionToolbar.EditableText(state, key: key))))));
        Tester.Pump(); // Wait for autofocus to take effect.
        Finds.Nothing(Find.ByKey(key));

        // Long-press to bring up the context menu.
        Finder field = Find.ByType<EditableText>();
        Tester.LongPress(field);
        Tester.State<EditableText.EditableTextState>(field).ShowToolbar();
        Tester.PumpAndSettle();
        Finds.OneWidget(Find.ByKey(key));
        Finds.Nothing(Find.Text("Copy"));
        Finds.Nothing(Find.Text("Cut"));
        Finds.Nothing(Find.Text("Select all"));
        Finds.OneWidget(Find.Text("Paste"));
        Finds.NWidgets(Find.ByType<CupertinoTextSelectionToolbarButton>(), IsMobile ? 1 : 0);
        Finds.NWidgets(Find.ByType<CupertinoDesktopTextSelectionToolbarButton>(), IsMobile ? 0 : 1);
    }

    [Theory(DisplayName = "Can build for editable text from raw parameters")]
    [MemberData(nameof(AllPlatforms))]
    public void BuildsFromRawParameters(TargetPlatform platform)
    {
        SetPlatform(platform);
        Key key = new UniqueKey();
        static void Nothing()
        {
        }

        PumpCentered(CupertinoAdaptiveTextSelectionToolbar.Editable(
            clipboardStatus: ClipboardStatus.Pasteable,
            onCopy: Nothing,
            onCut: Nothing,
            onPaste: Nothing,
            onSelectAll: Nothing,
            onLookUp: Nothing,
            onSearchWeb: Nothing,
            onShare: Nothing,
            onLiveTextInput: Nothing,
            anchors: new TextSelectionToolbarAnchors(Offset.Zero),
            key: key));
        Finds.OneWidget(Find.ByKey(key));

        // live_text_utils.dart: the live text button is a 13x13 CustomPaint without a label.
        Finder liveText = Find.ByWidgetPredicate(widget =>
            widget is SizedBox { Width: 13.0, Height: 13.0, Child: CustomPaint });
        void ExpectLabels(params string[] labels)
        {
            foreach (string label in labels)
            {
                Finds.OneWidget(Find.Text(label));
            }
        }

        if (!IsMobile)
        {
            Finds.NWidgets(Find.ByType<CupertinoDesktopTextSelectionToolbarButton>(), 8);
            ExpectLabels("Cut", "Copy", "Paste", "Select All", "Share...", "Look Up", "Search Web");
            return;
        }

        bool android = platform == TargetPlatform.Android;
        Finds.NWidgets(Find.ByType<CupertinoTextSelectionToolbarButton>(), 6);
        ExpectLabels("Cut", "Copy", "Paste", "Select All", android ? "Share..." : "Look Up");
        ExpectPageButtons(back: false, next: true);
        TapPageButton(NextButton);
        Finds.NWidgets(Find.ByType<CupertinoTextSelectionToolbarButton>(), 4);
        ExpectLabels(android ? ["Look Up", "Search Web"] : ["Search Web", "Share..."]);
        ExpectPageButtons(back: true, next: false);
        Finds.OneWidget(liveText);
    }

    [Fact(DisplayName = "… does not crash at zero area")]
    public void DoNotCrashAtZeroArea()
    {
        void Check<T>(T child) where T : Widget
        {
            PumpCentered(SizedBox.Shrink(child: child));
            Assert.Equal(Size.Zero, Tester.GetSize(Find.ByType<T>()));
        }

        var anchors = new TextSelectionToolbarAnchors(new Offset(1, 1));
        Check(new CupertinoTextSelectionToolbarButton(null, new Text("X")));
        Check(new CupertinoDesktopTextSelectionToolbarButton(null, new Text("X")));
        Check(new CupertinoDesktopTextSelectionToolbar(new Offset(10, 10), [new Text("X")]));
        Check(new CupertinoSpellCheckSuggestionsToolbar(anchors, []));
    }

    private sealed class FakeSpellCheckService(IReadOnlyList<string> suggestions) : ISpellCheckService
    {
        public Task<IReadOnlyList<SuggestionSpan>?> FetchSpellCheckSuggestions(Locale locale, string text) =>
            Task.FromResult<IReadOnlyList<SuggestionSpan>?>([new SuggestionSpan(new TextRange(2, 6), suggestions)]);
    }

    private sealed class TestBox() : StatelessWidget(null)
    {
        public const double ItemWidth = 100.0;
        private const double ItemHeight = 44.0;

        public override Widget Build(BuildContext context) => new SizedBox(width: ItemWidth, height: ItemHeight);
    }

    private sealed class CustomControls : CupertinoTextSelectionControls
    {
        [Obsolete("Dart deprecates TextSelectionControls.buildToolbar.")]
        public override Widget BuildToolbar(
            BuildContext context,
            Rect globalEditableRegion,
            double textLineHeight,
            Offset selectionMidpoint,
            IReadOnlyList<TextSelectionPoint> endpoints,
            ITextSelectionDelegate @delegate,
            IValueListenable<ClipboardStatus>? clipboardStatus,
            Offset? lastSecondaryTapDownPosition)
        {
            EdgeInsets padding = MediaQuery.PaddingOf(context);
            double anchorX = Math.Clamp(
                selectionMidpoint.Dx + globalEditableRegion.Left,
                26.0 + padding.Left,
                MediaQuery.SizeOf(context).Width - padding.Right - 26.0);
            return new CupertinoTextSelectionToolbar(
                anchorAbove: new Offset(anchorX, endpoints[0].Point.Dy - textLineHeight + globalEditableRegion.Top),
                anchorBelow: new Offset(anchorX, endpoints[^1].Point.Dy + globalEditableRegion.Top),
                children: [new CupertinoTextSelectionToolbarButton(() => { }, new Text("Custom button"))]);
        }
    }
}
