using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/text_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class TextUpstreamDartParityTests
{
    private Color _kBlack = new Color(0xFF000000);

    private Color _kRed = new Color(0xFFFF0000);

    private Color _kGreen = new Color(0xFF00FF00);

    private Color _kOpaqueColor = new Color(0xFF123456);

    private Color _kTranslucentColor = new Color(0x87654321);

    [Fact(DisplayName = "DefaultTextStyle.merge correctly merges arguments")]
    public void DefaultTextStyleMergeCorrectlyMergesArguments()
    {
        using var tester = new FrameworkDartTester();
        var defaultTextStyle = DefaultTextStyle.Fallback();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new DefaultTextStyle(
                style: new TextStyle(Color: _kBlack, FontSize: 20.0),
                textAlign: TextAlign.Left,
                softWrap: false,
                overflow: TextOverflow.Ellipsis,
                maxLines: 2,
                textWidthBasis: TextWidthBasis.LongestLine,
                textHeightBehavior: new TextHeightBehavior(ApplyHeightToFirstAscent: false),
                child: DefaultTextStyle.Merge(
                    style: new TextStyle(Color: _kRed, FontWeight: FontWeight.Bold),
                    textAlign: TextAlign.Center,
                    softWrap: true,
                    overflow: TextOverflow.Fade,
                    maxLines: 3,
                    textWidthBasis: TextWidthBasis.Parent,
                    textHeightBehavior: new TextHeightBehavior(ApplyHeightToLastDescent: false),
                    child: new Builder(builder: context =>
                    {
                        defaultTextStyle = DefaultTextStyle.Of(context);
                        return new Text("Text");
                    })))));

        Assert.Equal(new TextStyle(Color: _kRed, FontSize: 20.0, FontWeight: FontWeight.Bold), defaultTextStyle.Style);
        Assert.Equal(TextAlign.Center, defaultTextStyle.TextAlign);
        Assert.True(defaultTextStyle.SoftWrap);
        Assert.Equal(TextOverflow.Fade, defaultTextStyle.Overflow);
        Assert.Equal(3, defaultTextStyle.MaxLines);
        Assert.Equal(TextWidthBasis.Parent, defaultTextStyle.TextWidthBasis);
        Assert.Equal(new TextHeightBehavior(ApplyHeightToLastDescent: false), defaultTextStyle.TextHeightBehavior);
    }

    [Fact(DisplayName =
        "Text respects MediaQueryData.lineHeightScaleFactorOverride, MediaQueryData.letterSpacingOverride, "
        + "and MediaQueryData.wordSpacingOverride")]
    public void TextRespectsMediaQueryDataLineHeightScaleFactorOverrideMediaQueryDataLetterSpaci()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(
                LineHeightScaleFactorOverride: 2.0,
                LetterSpacingOverride: 2.0,
                WordSpacingOverride: 2.0),
            child: new Center(child: new Text("Hello", textDirection: TextDirection.Ltr))));

        RichText text = tester.FirstWidget<RichText>(Find.ByType<RichText>());
        Assert.NotNull(text);
        Assert.Equal(2.0, text.Text.Style?.Height);
        Assert.Equal(2.0, text.Text.Style?.LetterSpacing);
        Assert.Equal(2.0, text.Text.Style?.WordSpacing);

        tester.PumpWidget(new Center(child: new Text("Hello", textDirection: TextDirection.Ltr)));

        text = tester.FirstWidget<RichText>(Find.ByType<RichText>());
        Assert.NotNull(text);
        Assert.Null(text.Text.Style?.Height);
        Assert.Null(text.Text.Style?.LetterSpacing);
        Assert.Null(text.Text.Style?.WordSpacing);
    }

    [Fact(DisplayName =
        "Text.rich respects MediaQueryData.lineHeightScaleFactorOverride, "
        + "MediaQueryData.letterSpacingOverride, and MediaQueryData.wordSpacingOverride")]
    public void TextRichRespectsMediaQueryDataLineHeightScaleFactorOverrideMediaQueryDataLetterS()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(
                LineHeightScaleFactorOverride: 2.0,
                LetterSpacingOverride: 2.0,
                WordSpacingOverride: 2.0),
            child: new Center(child: Text.Rich(
                new TextSpan(text: "Hello"),
                textDirection: TextDirection.Ltr,
                strutStyle: new StrutStyle(Height: 0.9)))));

        RichText text = tester.FirstWidget<RichText>(Find.ByType<RichText>());
        Assert.NotNull(text);
        Assert.Equal(2.0, text.Text.Style?.Height);
        Assert.Equal(2.0, text.Text.Style?.LetterSpacing);
        Assert.Equal(2.0, text.Text.Style?.WordSpacing);
        Assert.Equal(2.0, text.StrutStyle?.Height);

        tester.PumpWidget(new Center(child: Text.Rich(
            new TextSpan(text: "Hello"),
            textDirection: TextDirection.Ltr,
            strutStyle: new StrutStyle(Height: 0.9))));

        text = tester.FirstWidget<RichText>(Find.ByType<RichText>());
        Assert.NotNull(text);
        Assert.Null(text.Text.Style?.Height);
        Assert.Null(text.Text.Style?.LetterSpacing);
        Assert.Null(text.Text.Style?.WordSpacing);
        Assert.Equal(0.9, text.StrutStyle?.Height);
    }

    [Fact(DisplayName =
        "RichText ignores MediaQueryData.lineHeightScaleFactorOverride, "
        + "MediaQueryData.letterSpacingOverride, and MediaQueryData.wordSpacingOverride")]
    public void RichTextIgnoresMediaQueryDataLineHeightScaleFactorOverrideMediaQueryDataLetterSp()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(
                LineHeightScaleFactorOverride: 2.0,
                LetterSpacingOverride: 2.0,
                WordSpacingOverride: 2.0),
            child: new Center(child: new RichText(
                text: new TextSpan(text: "Hello"),
                textDirection: TextDirection.Ltr,
                strutStyle: new StrutStyle(Height: 0.9)))));

        RichText text = tester.FirstWidget<RichText>(Find.ByType<RichText>());
        Assert.NotNull(text);
        Assert.Null(text.Text.Style?.Height);
        Assert.Null(text.Text.Style?.LetterSpacing);
        Assert.Null(text.Text.Style?.WordSpacing);
        Assert.Equal(0.9, text.StrutStyle?.Height);
    }

    [Fact(DisplayName = "Text respects textScaleFactor with default font size")]
    public void TextRespectsTextScaleFactorWithDefaultFontSize()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Center(child: new Text("Hello", textDirection: TextDirection.Ltr)));

        RichText text = tester.FirstWidget<RichText>(Find.ByType<RichText>());
        Assert.NotNull(text);
        WidgetsTestUtils.AssertIsSystemTextScaler(text.TextScaler, withScaleFactor: 1.0);
        Size baseSize = tester.GetSize(Find.ByType<RichText>());
        Assert.Equal(70.0, baseSize.Width);
        Assert.Equal(14.0, baseSize.Height);

        tester.PumpWidget(new Center(child: new Text(
            "Hello",
            textScaleFactor: 1.5,
            textDirection: TextDirection.Ltr)));

        text = tester.FirstWidget<RichText>(Find.ByType<RichText>());
        Assert.NotNull(text);
        Assert.Equal(TextScaler.Linear(1.5), text.TextScaler);
        Size largeSize = tester.GetSize(Find.ByType<RichText>());
        Assert.Equal(105.0, largeSize.Width);
        Assert.Equal(21.0, largeSize.Height);
    }

    [Fact(DisplayName = "Text respects textScaleFactor with explicit font size")]
    public void TextRespectsTextScaleFactorWithExplicitFontSize()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Center(child: new Text(
            "Hello",
            style: new TextStyle(FontSize: 20.0),
            textDirection: TextDirection.Ltr)));

        RichText text = tester.FirstWidget<RichText>(Find.ByType<RichText>());
        Assert.NotNull(text);
        WidgetsTestUtils.AssertIsSystemTextScaler(text.TextScaler, withScaleFactor: 1.0);
        Size baseSize = tester.GetSize(Find.ByType<RichText>());
        Assert.Equal(100.0, baseSize.Width);
        Assert.Equal(20.0, baseSize.Height);

        tester.PumpWidget(new Center(child: new Text(
            "Hello",
            style: new TextStyle(FontSize: 20.0),
            textScaleFactor: 1.3,
            textDirection: TextDirection.Ltr)));

        text = tester.FirstWidget<RichText>(Find.ByType<RichText>());
        Assert.NotNull(text);
        Assert.Equal(TextScaler.Linear(1.3), text.TextScaler);
        Size largeSize = tester.GetSize(Find.ByType<RichText>());
        Assert.Equal(130.0, largeSize.Width);
        Assert.Equal(26.0, largeSize.Height);
    }

    [DebugOnlyFact(DisplayName = "Text throws a nice error message if there's no Directionality")]
    public void TextThrowsANiceErrorMessageIfTheresNoDirectionality()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Text("Hello"));
        string message = tester.TakeException()!.ToString()!;
        Assert.Contains("Directionality", message);
        Assert.Contains(" Text ", message);
    }

    [Fact(DisplayName = "Text can be created from TextSpans and uses defaultTextStyle")]
    public void TextCanBeCreatedFromTextSpansAndUsesDefaultTextStyle()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new DefaultTextStyle(
            style: new TextStyle(FontSize: 20.0),
            child: Text.Rich(
                new TextSpan(
                    text: "Hello",
                    children:
                    [
                        new TextSpan(text: " beautiful ", style: new TextStyle(FontStyle: FontStyle.Italic)),
                        new TextSpan(text: "world", style: new TextStyle(FontWeight: FontWeight.Bold)),
                    ]),
                textDirection: TextDirection.Ltr)));

        RichText text = tester.FirstWidget<RichText>(Find.ByType<RichText>());
        Assert.NotNull(text);
        Assert.Equal(20.0, text.Text.Style!.FontSize);
    }

    [Fact(DisplayName = "inline widgets works with ellipsis")]
    public void InlineWidgetsWorksWithEllipsis()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/35869
        var textStyle = new TextStyle();
        tester.PumpWidget(Text.Rich(
            new TextSpan(
                children:
                [
                    new TextSpan(text: "a very very very very very very very very very very long line"),
                    new WidgetSpan(child: new SizedBox(
                        width: 20.0,
                        height: 40.0,
                        child: new RichText(
                            text: new TextSpan(text: "widget should be truncated"),
                            textDirection: TextDirection.Rtl))),
                ],
                style: textStyle),
            textDirection: TextDirection.Ltr,
            maxLines: 1,
            overflow: TextOverflow.Ellipsis));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "inline widgets hitTest works with ellipsis")]
    public void InlineWidgetsHitTestWorksWithEllipsis()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/68559
        var textStyle = new TextStyle();
        tester.PumpWidget(Text.Rich(
            new TextSpan(
                children:
                [
                    new TextSpan(text: "a very very very very very very very very very very long line"),
                    new WidgetSpan(child: new SizedBox(
                        width: 20.0,
                        height: 40.0,
                        child: new RichText(
                            text: new TextSpan(text: "widget should be truncated"),
                            textDirection: TextDirection.Rtl))),
                ],
                style: textStyle),
            textDirection: TextDirection.Ltr,
            maxLines: 1,
            overflow: TextOverflow.Ellipsis));

        tester.Tap(Find.ByType<Text>());

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "inline widgets works with textScaleFactor")]
    public void InlineWidgetsWorksWithTextScaleFactor()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/59316
        var key = new UniqueKey();
        double textScaleFactor = 1.0;
        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: Text.Rich(
            new TextSpan(
                children:
                [
                    new WidgetSpan(child: new RichText(
                        text: new TextSpan(text: "widget should be truncated"),
                        textDirection: TextDirection.Ltr)),
                ]),
            key: key,
            textDirection: TextDirection.Ltr,
            textScaleFactor: textScaleFactor))));
        RenderBox renderText = tester.RenderObject<RenderBox>(Find.ByKey(key));
        double singleLineHeight = renderText.Size.Height;
        // Now, increases the text scale factor by 5 times.
        textScaleFactor = textScaleFactor * 5.0;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: Text.Rich(
                new TextSpan(
                    children:
                    [
                        new WidgetSpan(child: new RichText(
                            text: new TextSpan(text: "widget should be truncated"),
                            textDirection: TextDirection.Ltr)),
                    ]),
                key: key,
                textDirection: TextDirection.Ltr,
                textScaleFactor: textScaleFactor))));

        renderText = tester.RenderObject<RenderBox>(Find.ByKey(key));
        // The RichText in the widget span should wrap into three lines.
        Assert.Equal(singleLineHeight * textScaleFactor * 3.0, renderText.Size.Height);
    }

    [Fact(DisplayName = "Inline widgets' scaled sizes are constrained")]
    public void InlineWidgetsScaledSizesAreConstrained()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/130588
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SizedBox(
                width: 502.5454545454545,
                child: Text.Rich(new WidgetSpan(child: new Row()), textScaleFactor: 0.95)))));

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "semanticsLabel can override text label")]
    public void SemanticsLabelCanOverrideTextLabel()
    {
        using var tester = new FrameworkDartTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new Text("$$", semanticsLabel: "Double dollars", textDirection: TextDirection.Ltr));
        var expectedSemantics = TestSemantics.Root(
            children: [TestSemantics.RootChild(label: "Double dollars", textDirection: TextDirection.Ltr)]);
        semantics.ExpectHasSemantics(expectedSemantics, ignoreTransform: true, ignoreId: true, ignoreRect: true);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Text("$$", semanticsLabel: "Double dollars")));

        semantics.ExpectHasSemantics(expectedSemantics, ignoreTransform: true, ignoreId: true, ignoreRect: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "semanticsLabel can be shorter than text")]
    public void SemanticsLabelCanBeShorterThanText()
    {
        using var tester = new FrameworkDartTester();
        var semantics = new SemanticsTester(tester);
        var recognizer = new TapGestureRecognizer();
        tester.AddTearDown(() => recognizer.Dispose());

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new RichText(text: new TextSpan(
                children:
                [
                    new TextSpan(text: "Some Text", semanticsLabel: ""),
                    new TextSpan(
                        text: "Clickable",
                        recognizer: DartMatchers.Also(
                            recognizer,
                            it =>
                            {
                                it.OnTap = () => { };
                            })),
                ]))));
        var expectedSemantics = TestSemantics.Root(
            children:
            [
                new TestSemantics(
                    children:
                    [
                        new TestSemantics(textDirection: TextDirection.Ltr),
                        new TestSemantics(
                            label: "Clickable",
                            actions: SemanticsActions.Tap,
                            flags: SemanticsFlags.IsLink,
                            textDirection: TextDirection.Ltr),
                    ]),
            ]);
        semantics.ExpectHasSemantics(expectedSemantics, ignoreTransform: true, ignoreId: true, ignoreRect: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "recognizers split semantic node")]
    public void RecognizersSplitSemanticNode()
    {
        using var tester = new FrameworkDartTester();
        var semantics = new SemanticsTester(tester);
        var textStyle = new TextStyle();
        var recognizer = new TapGestureRecognizer();
        tester.AddTearDown(() => recognizer.Dispose());

        tester.PumpWidget(Text.Rich(
            new TextSpan(
                children:
                [
                    new TextSpan(text: "hello "),
                    new TextSpan(
                        text: "world",
                        recognizer: DartMatchers.Also(
                            recognizer,
                            it =>
                            {
                                it.OnTap = () => { };
                            })),
                    new TextSpan(text: " this is a "),
                    new TextSpan(text: "cat-astrophe"),
                ],
                style: textStyle),
            textDirection: TextDirection.Ltr));
        var expectedSemantics = TestSemantics.Root(
            children:
            [
                TestSemantics.RootChild(
                    children:
                    [
                        new TestSemantics(label: "hello ", textDirection: TextDirection.Ltr),
                        new TestSemantics(
                            label: "world",
                            textDirection: TextDirection.Ltr,
                            actions: SemanticsActions.Tap,
                            flags: SemanticsFlags.IsLink),
                        new TestSemantics(label: " this is a cat-astrophe", textDirection: TextDirection.Ltr),
                    ]),
            ]);
        semantics.ExpectHasSemantics(expectedSemantics, ignoreTransform: true, ignoreId: true, ignoreRect: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "semantic nodes of offscreen recognizers are marked hidden")]
    public void SemanticNodesOfOffscreenRecognizersAreMarkedHidden()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/100395.
        var semantics = new SemanticsTester(tester);
        var textStyle = new TextStyle(FontSize: 200.0);
        const string onScreenText = "onscreen\n"
            + "\n"
            + "\n"
            + "\n"
            + "\n"
            + "\n"
            + "\n"
            + "\n"
            + "\n"
            + "\n"
            + "\n"
            + "\n"
            + "\n"
            + "\n"
            + "\n"
            + "\n"
            + "\n";
        const string offScreenText = "off screen";
        var controller = new ScrollController();
        tester.AddTearDown(() => controller.Dispose());
        var recognizer = new TapGestureRecognizer();
        tester.AddTearDown(() => recognizer.Dispose());

        tester.PumpWidget(new SingleChildScrollView(
            controller: controller,
            child: Text.Rich(
                new TextSpan(
                    children:
                    [
                        new TextSpan(text: onScreenText),
                        new TextSpan(
                            text: offScreenText,
                            recognizer: DartMatchers.Also(
                                recognizer,
                                it =>
                                {
                                    it.OnTap = () => { };
                                })),
                    ],
                    style: textStyle),
                textDirection: TextDirection.Ltr)));

        var expectedSemantics = TestSemantics.Root(
            children:
            [
                new TestSemantics(
                    flags: SemanticsFlags.HasImplicitScrolling,
                    actions: SemanticsActions.ScrollUp | SemanticsActions.ScrollToOffset,
                    children:
                    [
                        new TestSemantics(
                            children:
                            [
                                new TestSemantics(label: onScreenText, textDirection: TextDirection.Ltr),
                                new TestSemantics(
                                    label: offScreenText,
                                    textDirection: TextDirection.Ltr,
                                    actions: SemanticsActions.Tap,
                                    flags: SemanticsFlags.IsLink | SemanticsFlags.IsHidden),
                            ]),
                    ]),
            ]);
        semantics.ExpectHasSemantics(expectedSemantics, ignoreTransform: true, ignoreId: true, ignoreRect: true);

        // Test show on screen.
        Assert.Equal(0.0, controller.Offset);
        tester.Binding.PipelineOwner.SemanticsOwner!.PerformAction(4, SemanticsActions.ShowOnScreen);
        tester.PumpAndSettle();
        Assert.True(controller.Offset != 0.0);

        semantics.Dispose();
    }

    [Fact(DisplayName = "recognizers split semantic node when TextSpan overflows")]
    public void RecognizersSplitSemanticNodeWhenTextSpanOverflows()
    {
        using var tester = new FrameworkDartTester();
        var semantics = new SemanticsTester(tester);
        var textStyle = new TextStyle();
        var recognizer = new TapGestureRecognizer();
        tester.AddTearDown(() => recognizer.Dispose());

        tester.PumpWidget(new SizedBox(
            height: 10.0,
            child: Text.Rich(
                new TextSpan(
                    children:
                    [
                        new TextSpan(
                            text: "\n"
                                + "\n"
                                + "\n"
                                + "\n"
                                + "\n"
                                + "\n"
                                + "\n"
                                + "\n"
                                + "\n"
                                + "\n"
                                + "\n"
                                + "\n"
                                + "\n"
                                + "\n"
                                + "\n"
                                + "\n"
                                + "\n"),
                        new TextSpan(
                            text: "world",
                            recognizer: DartMatchers.Also(
                                recognizer,
                                it =>
                                {
                                    it.OnTap = () => { };
                                })),
                    ],
                    style: textStyle),
                textDirection: TextDirection.Ltr)));
        var expectedSemantics = TestSemantics.Root(
            children:
            [
                TestSemantics.RootChild(
                    children:
                    [
                        new TestSemantics(
                            label: "\n"
                                + "\n"
                                + "\n"
                                + "\n"
                                + "\n"
                                + "\n"
                                + "\n"
                                + "\n"
                                + "\n"
                                + "\n"
                                + "\n"
                                + "\n"
                                + "\n"
                                + "\n"
                                + "\n"
                                + "\n"
                                + "\n",
                            textDirection: TextDirection.Ltr),
                        new TestSemantics(
                            label: "world",
                            textDirection: TextDirection.Ltr,
                            actions: SemanticsActions.Tap,
                            flags: SemanticsFlags.IsLink),
                    ]),
            ]);
        semantics.ExpectHasSemantics(expectedSemantics, ignoreTransform: true, ignoreId: true, ignoreRect: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "recognizers split semantic nodes with text span labels")]
    public void RecognizersSplitSemanticNodesWithTextSpanLabels()
    {
        using var tester = new FrameworkDartTester();
        var semantics = new SemanticsTester(tester);
        var textStyle = new TextStyle();
        var recognizer = new TapGestureRecognizer();
        tester.AddTearDown(() => recognizer.Dispose());

        tester.PumpWidget(Text.Rich(
            new TextSpan(
                children:
                [
                    new TextSpan(text: "hello "),
                    new TextSpan(
                        text: "world",
                        recognizer: DartMatchers.Also(
                            recognizer,
                            it =>
                            {
                                it.OnTap = () => { };
                            })),
                    new TextSpan(text: " this is a "),
                    new TextSpan(text: "cat-astrophe", semanticsLabel: "regrettable event"),
                ],
                style: textStyle),
            textDirection: TextDirection.Ltr));
        var expectedSemantics = TestSemantics.Root(
            children:
            [
                TestSemantics.RootChild(
                    children:
                    [
                        new TestSemantics(label: "hello ", textDirection: TextDirection.Ltr),
                        new TestSemantics(
                            label: "world",
                            textDirection: TextDirection.Ltr,
                            actions: SemanticsActions.Tap,
                            flags: SemanticsFlags.IsLink),
                        new TestSemantics(label: " this is a regrettable event", textDirection: TextDirection.Ltr),
                    ]),
            ]);
        semantics.ExpectHasSemantics(expectedSemantics, ignoreTransform: true, ignoreId: true, ignoreRect: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "recognizers split semantic node - bidi")]
    public void RecognizersSplitSemanticNodeBidi()
    {
        using var tester = new FrameworkDartTester();
        tester.View.PhysicalSize = new Size(2400, 1800);
        tester.View.DevicePixelRatio = 3.0;
        var semantics = new SemanticsTester(tester);
        var textStyle = new TextStyle();
        var recognizer1 = new LongPressGestureRecognizer();
        tester.AddTearDown(() => recognizer1.Dispose());
        var recognizer2 = new TapGestureRecognizer();
        tester.AddTearDown(() => recognizer2.Dispose());

        tester.PumpWidget(new RichText(
            text: new TextSpan(
                style: textStyle,
                children:
                [
                    new TextSpan(
                        text: $"hello world{UnicodeMarks.RightToLeftEmbedding}{UnicodeMarks.RightToLeftOverride} "),
                    new TextSpan(
                        text: "BOY",
                        recognizer: DartMatchers.Also(
                            recognizer1,
                            it =>
                            {
                                it.OnLongPress = () => { };
                            })),
                    new TextSpan(text: $" HOW DO{UnicodeMarks.PopDirectionalFormatting} you "
                        + $"{UnicodeMarks.RightToLeftOverride} DO "),
                    new TextSpan(
                        text: "SIR",
                        recognizer: DartMatchers.Also(
                            recognizer2,
                            it =>
                            {
                                it.OnTap = () => { };
                            })),
                    new TextSpan(text: $"{UnicodeMarks.PopDirectionalFormatting}{UnicodeMarks.PopDirectionalFormatting}"
                        + " good bye"),
                ]),
            textDirection: TextDirection.Ltr));
        // The expected visual order of the text is:
        //   hello world RIS OD you OD WOH YOB good bye
        // There are five unique text areas, they are, in visual order but
        // showing the logical text:
        //   [hello world][SIR][HOW DO you DO][BOY][good bye]
        // The direction of each varies based on the first bit of that area.
        // The presence of the bidi formatting characters in the text is a
        // bit dubious, but that's what we do currently, and it's not really
        // clear what the perfect behavior would be...
        var expectedSemantics = TestSemantics.Root(
            children:
            [
                TestSemantics.RootChild(
                    rect: Rect.FromLTRB(0.0, 0.0, 800.0, 600.0),
                    children:
                    [
                        new TestSemantics(
                            rect: Rect.FromLTRB(-4.0, -4.0, 480.0, 18.0),
                            label: $"hello world{UnicodeMarks.RightToLeftEmbedding}{UnicodeMarks.RightToLeftOverride} ",
                            textDirection: TextDirection.Ltr),
                        new TestSemantics(
                            rect: Rect.FromLTRB(416.0, -4.0, 466.0, 18.0),
                            label: "BOY",
                            textDirection: TextDirection.Rtl,
                            actions: SemanticsActions.LongPress),
                        new TestSemantics(
                            rect: Rect.FromLTRB(192.0, -4.0, 424.0, 18.0),
                            label: $" HOW DO{UnicodeMarks.PopDirectionalFormatting} you "
                                + $"{UnicodeMarks.RightToLeftOverride} DO ",
                            textDirection: TextDirection.Rtl),
                        new TestSemantics(
                            rect: Rect.FromLTRB(150.0, -4.0, 200.0, 18.0),
                            label: "SIR",
                            textDirection: TextDirection.Rtl,
                            actions: SemanticsActions.Tap,
                            flags: SemanticsFlags.IsLink),
                        new TestSemantics(
                            rect: Rect.FromLTRB(472.0, -4.0, 606.0, 18.0),
                            label: $"{UnicodeMarks.PopDirectionalFormatting}"
                                + $"{UnicodeMarks.PopDirectionalFormatting} good bye",
                            textDirection: TextDirection.Rtl),
                    ]),
            ]);
        semantics.ExpectHasSemantics(expectedSemantics, ignoreTransform: true, ignoreId: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "TapGesture recognizers contribute link semantics")]
    public void TapGestureRecognizersContributeLinkSemantics()
    {
        using var tester = new FrameworkDartTester();
        var semantics = new SemanticsTester(tester);
        var textStyle = new TextStyle();
        var recognizer = new TapGestureRecognizer();
        tester.AddTearDown(() => recognizer.Dispose());

        tester.PumpWidget(Text.Rich(
            new TextSpan(
                children:
                [
                    new TextSpan(
                        text: "click me",
                        recognizer: DartMatchers.Also(
                            recognizer,
                            it =>
                            {
                                it.OnTap = () => { };
                            })),
                ],
                style: textStyle),
            textDirection: TextDirection.Ltr));
        var expectedSemantics = TestSemantics.Root(
            children:
            [
                TestSemantics.RootChild(
                    children:
                    [
                        new TestSemantics(
                            label: "click me",
                            textDirection: TextDirection.Ltr,
                            actions: SemanticsActions.Tap,
                            flags: SemanticsFlags.IsLink),
                    ]),
            ]);
        semantics.ExpectHasSemantics(expectedSemantics, ignoreTransform: true, ignoreId: true, ignoreRect: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "inline widgets generate semantic nodes")]
    public void InlineWidgetsGenerateSemanticNodes()
    {
        using var tester = new FrameworkDartTester();
        var semantics = new SemanticsTester(tester);
        var textStyle = new TextStyle();
        var recognizer = new TapGestureRecognizer();
        tester.AddTearDown(() => recognizer.Dispose());

        tester.PumpWidget(Text.Rich(
            new TextSpan(
                children:
                [
                    new TextSpan(text: "a "),
                    new TextSpan(
                        text: "pebble",
                        recognizer: DartMatchers.Also(
                            recognizer,
                            it =>
                            {
                                it.OnTap = () => { };
                            })),
                    new TextSpan(text: " in the "),
                    new WidgetSpan(child: new SizedBox(
                        width: 20.0,
                        height: 40.0,
                        child: new RichText(
                            text: new TextSpan(text: "INTERRUPTION"),
                            textDirection: TextDirection.Rtl))),
                    new TextSpan(text: "sky"),
                ],
                style: textStyle),
            textDirection: TextDirection.Ltr));
        var expectedSemantics = TestSemantics.Root(
            children:
            [
                TestSemantics.RootChild(
                    children:
                    [
                        new TestSemantics(label: "a ", textDirection: TextDirection.Ltr),
                        new TestSemantics(
                            label: "pebble",
                            textDirection: TextDirection.Ltr,
                            actions: SemanticsActions.Tap,
                            flags: SemanticsFlags.IsLink),
                        new TestSemantics(label: " in the ", textDirection: TextDirection.Ltr),
                        new TestSemantics(label: "INTERRUPTION", textDirection: TextDirection.Rtl),
                        new TestSemantics(label: "sky", textDirection: TextDirection.Ltr),
                    ]),
            ]);
        semantics.ExpectHasSemantics(expectedSemantics, ignoreTransform: true, ignoreId: true, ignoreRect: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "inline widgets semantic nodes scale")]
    public void InlineWidgetsSemanticNodesScale()
    {
        using var tester = new FrameworkDartTester();
        tester.View.PhysicalSize = new Size(2400, 1800);
        tester.View.DevicePixelRatio = 3.0;
        var semantics = new SemanticsTester(tester);
        var textStyle = new TextStyle();
        var recognizer = new TapGestureRecognizer();
        tester.AddTearDown(() => recognizer.Dispose());

        tester.PumpWidget(Text.Rich(
            new TextSpan(
                children:
                [
                    new TextSpan(text: "a "),
                    new TextSpan(
                        text: "pebble",
                        recognizer: DartMatchers.Also(
                            recognizer,
                            it =>
                            {
                                it.OnTap = () => { };
                            })),
                    new TextSpan(text: " in the "),
                    new WidgetSpan(child: new SizedBox(
                        width: 20.0,
                        height: 40.0,
                        child: new RichText(
                            text: new TextSpan(text: "INTERRUPTION"),
                            textDirection: TextDirection.Rtl))),
                    new TextSpan(text: "sky"),
                ],
                style: textStyle),
            textDirection: TextDirection.Ltr,
            textScaleFactor: 2.0));
        var expectedSemantics = TestSemantics.Root(
            children:
            [
                TestSemantics.RootChild(
                    rect: Rect.FromLTRB(0.0, 0.0, 800.0, 600.0),
                    children:
                    [
                        new TestSemantics(
                            label: "a ",
                            textDirection: TextDirection.Ltr,
                            rect: Rect.FromLTRB(-4.0, 48.0, 60.0, 84.0)),
                        new TestSemantics(
                            label: "pebble",
                            textDirection: TextDirection.Ltr,
                            actions: SemanticsActions.Tap,
                            flags: SemanticsFlags.IsLink,
                            rect: Rect.FromLTRB(52.0, 48.0, 228.0, 84.0)),
                        new TestSemantics(
                            label: " in the ",
                            textDirection: TextDirection.Ltr,
                            rect: Rect.FromLTRB(220.0, 48.0, 452.0, 84.0)),
                        new TestSemantics(
                            label: "INTERRUPTION",
                            textDirection: TextDirection.Rtl,
                            rect: Rect.FromLTRB(0.0, 0.0, 20.0, 40.0)),
                        new TestSemantics(
                            label: "sky",
                            textDirection: TextDirection.Ltr,
                            rect: Rect.FromLTRB(484.0, 48.0, 576.0, 84.0)),
                    ]),
            ]);
        semantics.ExpectHasSemantics(expectedSemantics, ignoreTransform: true, ignoreId: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "Overflow is clipping correctly - short text with overflow: clip")]
    public void OverflowIsClippingCorrectlyShortTextWithOverflowClip()
    {
        using var tester = new FrameworkDartTester();
        PumpTextWidget(tester: tester, overflow: TextOverflow.Clip, text: "Hi");

        PaintAssert.DoesNotPaint(Find.ByType<Text>(), PaintPattern.Paints.ClipRect());
    }

    [Fact(DisplayName = "Overflow is clipping correctly - long text with overflow: ellipsis")]
    public void OverflowIsClippingCorrectlyLongTextWithOverflowEllipsis()
    {
        using var tester = new FrameworkDartTester();
        PumpTextWidget(
            tester: tester,
            overflow: TextOverflow.Ellipsis,
            text: "a long long long long text, should be clip");

        PaintAssert.Paints(
            Find.ByType<Text>(),
            PaintPattern.Paints.ClipRect(rect: Rect.FromLTWH(0.0, 0.0, 50.0, 50.0)));
    }

    [Fact(DisplayName = "Overflow is clipping correctly - short text with overflow: ellipsis")]
    public void OverflowIsClippingCorrectlyShortTextWithOverflowEllipsis()
    {
        using var tester = new FrameworkDartTester();
        PumpTextWidget(tester: tester, overflow: TextOverflow.Ellipsis, text: "Hi");

        PaintAssert.DoesNotPaint(Find.ByType<Text>(), PaintPattern.Paints.ClipRect());
    }

    [Fact(DisplayName = "Overflow is clipping correctly - long text with overflow: fade")]
    public void OverflowIsClippingCorrectlyLongTextWithOverflowFade()
    {
        using var tester = new FrameworkDartTester();
        PumpTextWidget(
            tester: tester,
            overflow: TextOverflow.Fade,
            text: "a long long long long text, should be clip");

        PaintAssert.Paints(
            Find.ByType<Text>(),
            PaintPattern.Paints.ClipRect(rect: Rect.FromLTWH(0.0, 0.0, 50.0, 50.0)));
    }

    [Fact(DisplayName = "Overflow is clipping correctly - short text with overflow: fade")]
    public void OverflowIsClippingCorrectlyShortTextWithOverflowFade()
    {
        using var tester = new FrameworkDartTester();
        PumpTextWidget(tester: tester, overflow: TextOverflow.Fade, text: "Hi");

        PaintAssert.DoesNotPaint(Find.ByType<Text>(), PaintPattern.Paints.ClipRect());
    }

    [Fact(DisplayName = "Overflow is clipping correctly - long text with overflow: visible")]
    public void OverflowIsClippingCorrectlyLongTextWithOverflowVisible()
    {
        using var tester = new FrameworkDartTester();
        PumpTextWidget(
            tester: tester,
            overflow: TextOverflow.Visible,
            text: "a long long long long text, should be clip");

        PaintAssert.DoesNotPaint(Find.ByType<Text>(), PaintPattern.Paints.ClipRect());
    }

    [Fact(DisplayName = "Overflow is clipping correctly - short text with overflow: visible")]
    public void OverflowIsClippingCorrectlyShortTextWithOverflowVisible()
    {
        using var tester = new FrameworkDartTester();
        PumpTextWidget(tester: tester, overflow: TextOverflow.Visible, text: "Hi");

        PaintAssert.DoesNotPaint(Find.ByType<Text>(), PaintPattern.Paints.ClipRect());
    }

    [Fact(DisplayName = "textWidthBasis affects the width of a Text widget")]
    public void TextWidthBasisAffectsTheWidthOfATextWidget()
    {
        using var tester = new FrameworkDartTester();
        void CreateText(TextWidthBasis textWidthBasis)
        {
            tester.PumpWidget(new TestWidgetsApp(home: new Center(child: new Text(
                "twowordsthateachtakeupmorethanhalfof alineoftextsothattheywrapwithlotsofextraspace",
                textDirection: TextDirection.Ltr,
                textWidthBasis: textWidthBasis))));
        }

        const double fontHeight = 14.0;
        const double screenWidth = 800.0;

        // When textWidthBasis is parent, takes up full screen width.
        CreateText(TextWidthBasis.Parent);
        Size textSizeParent = tester.GetSize(Find.ByType<Text>());
        Assert.Equal(screenWidth, textSizeParent.Width);
        Assert.Equal(fontHeight * 2.0, textSizeParent.Height);

        // When textWidthBasis is longestLine, sets the width to as small as
        // possible for the two lines.
        CreateText(TextWidthBasis.LongestLine);
        Size textSizeLongestLine = tester.GetSize(Find.ByType<Text>());
        Assert.Equal(630.0, textSizeLongestLine.Width);
        Assert.Equal(fontHeight * 2.0, textSizeLongestLine.Height);
    }

    [Fact(DisplayName = "textWidthBasis with textAlign still obeys parent alignment")]
    public void TextWidthBasisWithTextAlignStillObeysParentAlignment()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: new Column(
            mainAxisSize: MainAxisSize.Min,
            crossAxisAlignment: CrossAxisAlignment.Start,
            children:
            [
                new Text("LEFT ALIGNED, PARENT", textAlign: TextAlign.Left, textWidthBasis: TextWidthBasis.Parent),
                new Text("RIGHT ALIGNED, PARENT", textAlign: TextAlign.Right, textWidthBasis: TextWidthBasis.Parent),
                new Text(
                    "LEFT ALIGNED, LONGEST LINE",
                    textAlign: TextAlign.Left,
                    textWidthBasis: TextWidthBasis.LongestLine),
                new Text(
                    "RIGHT ALIGNED, LONGEST LINE",
                    textAlign: TextAlign.Right,
                    textWidthBasis: TextWidthBasis.LongestLine),
            ]))));

        // All Texts have the same horizontal alignment.
        double offsetX = tester.GetTopLeft(Find.Text("LEFT ALIGNED, PARENT")).Dx;
        Assert.Equal(offsetX, tester.GetTopLeft(Find.Text("RIGHT ALIGNED, PARENT")).Dx);
        Assert.Equal(offsetX, tester.GetTopLeft(Find.Text("LEFT ALIGNED, LONGEST LINE")).Dx);
        Assert.Equal(offsetX, tester.GetTopLeft(Find.Text("RIGHT ALIGNED, LONGEST LINE")).Dx);

        // All Texts are less than or equal to the width of the Column.
        double width = tester.GetSize(Find.ByType<Column>()).Width;
        Assert.True(tester.GetSize(Find.Text("LEFT ALIGNED, PARENT")).Width < width);
        Assert.True(tester.GetSize(Find.Text("RIGHT ALIGNED, PARENT")).Width < width);
        Assert.True(tester.GetSize(Find.Text("LEFT ALIGNED, LONGEST LINE")).Width < width);
        Assert.Equal(width, tester.GetSize(Find.Text("RIGHT ALIGNED, LONGEST LINE")).Width);
    }

    [Fact(DisplayName = "textWidthBasis.longestLine confines the width of the paragraph when given loose constraints")]
    public void TextWidthBasisLongestLineConfinesTheWidthOfTheParagraphWhenGivenLooseConstraints()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/62550.
        tester.PumpWidget(new Center(child: new SizedBox(
            width: 400.0,
            child: new Center(child: new RichText(
                text: new TextSpan(text: "fwefwefwewfefewfwe fwfwfwefweabcdefghijklmnopqrstuvwxyz"),
                textWidthBasis: TextWidthBasis.LongestLine,
                textDirection: TextDirection.Rtl)))));

        PaintAssert.Paints(
            Find.ByType<RichText>(),
            PaintPattern.Paints
                .Something(call =>
                {
                    if (call.Method != "drawParagraph")
                    {
                        return false;
                    }
                    var paragraph = call.Paragraph!;
                    var offset = call.Offset!.Value;
                    IReadOnlyList<LineMetrics> lines = paragraph.ComputeLineMetrics();
                    foreach (var line in lines)
                    {
                        if (line.Left + offset.Dx + line.Width >= 400.0)
                        {
                            Assert.Fail($"line {line} is greater than the max width constraints");
                        }
                    }
                    return true;
                }));
    }

    [Fact(DisplayName = "Paragraph.getBoxesForRange returns nothing when selection range is zero length")]
    public void ParagraphGetBoxesForRangeReturnsNothingWhenSelectionRangeIsZeroLength()
    {
        using var tester = new FrameworkDartTester();
        var builder = new ParagraphBuilder(new ParagraphStyle());
        builder.AddText("hello");
        Paragraph paragraph = builder.Build();
        paragraph.Layout(new ParagraphConstraints(Width: 1000.0));
        Assert.Empty(paragraph.GetBoxesForRange(2, 2));
        paragraph.Dispose();
    }

    [Fact(DisplayName = "WidgetSpans with no semantic information are elided from semantics")]
    public void WidgetSpansWithNoSemanticInformationAreElidedFromSemantics()
    {
        using var tester = new FrameworkDartTester();
        tester.View.PhysicalSize = new Size(2400, 1800);
        tester.View.DevicePixelRatio = 3.0;
        var semantics = new SemanticsTester(tester);
        var recognizer = new TapGestureRecognizer();
        tester.AddTearDown(() => recognizer.Dispose());
        // Without the fix for this bug the pump widget will throw a RangeError.
        tester.PumpWidget(new RichText(
            textDirection: TextDirection.Ltr,
            text: new TextSpan(
                children:
                [
                    new WidgetSpan(child: SizedBox.Shrink()),
                    new TextSpan(
                        text: "HELLO",
                        style: new TextStyle(Color: _kBlack),
                        recognizer: DartMatchers.Also(
                            recognizer,
                            it =>
                            {
                                it.OnTap = () => { };
                            })),
                ])));

        semantics.ExpectHasSemantics(TestSemantics.Root(
            children:
            [
                new TestSemantics(
                    id: 1,
                    rect: Rect.FromLTRB(0.0, 0.0, 800.0, 600.0),
                    transform: new Matrix4(
                        3.0,
                        0.0,
                        0.0,
                        0.0,
                        0.0,
                        3.0,
                        0.0,
                        0.0,
                        0.0,
                        0.0,
                        1.0,
                        0.0,
                        0.0,
                        0.0,
                        0.0,
                        1.0),
                    children:
                    [
                        new TestSemantics(
                            rect: Rect.FromLTRB(-4.0, -4.0, 74.0, 18.0),
                            id: 2,
                            label: "HELLO",
                            actions: SemanticsActions.Tap,
                            flags: SemanticsFlags.IsLink),
                    ]),
            ]));
        semantics.Dispose();
    }

    [Fact(DisplayName = "WidgetSpans with no semantic information are elided from semantics - case 2")]
    public void WidgetSpansWithNoSemanticInformationAreElidedFromSemanticsCase2()
    {
        using var tester = new FrameworkDartTester();
        var semantics = new SemanticsTester(tester);
        var recognizer = new TapGestureRecognizer();
        tester.AddTearDown(() => recognizer.Dispose());

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new RichText(text: new TextSpan(
                children:
                [
                    new WidgetSpan(child: SizedBox.Shrink()),
                    new WidgetSpan(child: new Text("included")),
                    new TextSpan(
                        text: "HELLO",
                        style: new TextStyle(Color: _kBlack),
                        recognizer: DartMatchers.Also(
                            recognizer,
                            it =>
                            {
                                it.OnTap = () => { };
                            })),
                    new WidgetSpan(child: new Text("included2")),
                ]))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    new TestSemantics(
                        children:
                        [
                            new TestSemantics(label: "included"),
                            new TestSemantics(
                                label: "HELLO",
                                actions: SemanticsActions.Tap,
                                flags: SemanticsFlags.IsLink),
                            new TestSemantics(label: "included2"),
                        ]),
                ]),
            ignoreId: true,
            ignoreRect: true,
            ignoreTransform: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "WidgetSpans with no semantic information are elided from semantics - case 3")]
    public void WidgetSpansWithNoSemanticInformationAreElidedFromSemanticsCase3()
    {
        using var tester = new FrameworkDartTester();
        var semantics = new SemanticsTester(tester);
        var recognizer = new TapGestureRecognizer();
        tester.AddTearDown(() => recognizer.Dispose());

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new RichText(text: new TextSpan(
                children:
                [
                    new WidgetSpan(child: SizedBox.Shrink()),
                    new WidgetSpan(child: new Row(
                        children:
                        [
                            new Semantics(container: true, child: new Text("foo")),
                            new Semantics(container: true, child: new Text("bar")),
                        ])),
                    new TextSpan(
                        text: "HELLO",
                        style: new TextStyle(Color: _kBlack),
                        recognizer: DartMatchers.Also(
                            recognizer,
                            it =>
                            {
                                it.OnTap = () => { };
                            })),
                ]))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    new TestSemantics(
                        children:
                        [
                            new TestSemantics(label: "foo"),
                            new TestSemantics(label: "bar"),
                            new TestSemantics(
                                label: "HELLO",
                                actions: SemanticsActions.Tap,
                                flags: SemanticsFlags.IsLink),
                        ]),
                ]),
            ignoreId: true,
            ignoreRect: true,
            ignoreTransform: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "WidgetSpans with no semantic information are elided from semantics - case 4")]
    public void WidgetSpansWithNoSemanticInformationAreElidedFromSemanticsCase4()
    {
        using var tester = new FrameworkDartTester();
        var semantics = new SemanticsTester(tester);
        var recognizer = new TapGestureRecognizer();
        tester.AddTearDown(() => recognizer.Dispose());

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new ClipRect(child: new Container(
                color: _kGreen,
                height: 100.0,
                width: 100.0,
                child: new OverflowBox(
                    alignment: Alignment.TopLeft,
                    maxWidth: double.PositiveInfinity,
                    child: new RichText(text: new TextSpan(
                        children:
                        [
                            new WidgetSpan(child: new Semantics(
                                label: "not clipped",
                                child: new SizedBox(width: 16.0, height: 16.0))),
                            new TextSpan(
                                text: "next WS is clipped",
                                recognizer: DartMatchers.Also(
                                    recognizer,
                                    it =>
                                    {
                                        it.OnTap = () => { };
                                    })),
                            new WidgetSpan(child: new Semantics(
                                label: "clipped",
                                child: new SizedBox(width: 16.0, height: 16.0))),
                        ]))))))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    new TestSemantics(
                        children:
                        [
                            new TestSemantics(label: "not clipped"),
                            new TestSemantics(
                                label: "next WS is clipped",
                                flags: SemanticsFlags.IsLink,
                                actions: SemanticsActions.Tap),
                        ]),
                ]),
            ignoreId: true,
            ignoreRect: true,
            ignoreTransform: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "RenderParagraph intrinsic width")]
    public void RenderParagraphIntrinsicWidth()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SizedBox(
                height: 100.0,
                child: new IntrinsicWidth(child: new RichText(text: new TextSpan(
                    style: new TextStyle(FontSize: 16.0, Height: 1.0),
                    children:
                    [
                        new TextSpan(text: "S "),
                        new WidgetSpan(
                            alignment: PlaceholderAlignment.Top,
                            child: new Wrap(
                                direction: Axis.Vertical,
                                children:
                                [
                                    new SizedBox(width: 200.0, height: 100.0),
                                    new SizedBox(width: 200.0, height: 30.0),
                                ])),
                        new TextSpan(text: " E"),
                    ])))))));

        Assert.Equal(200.0 + 4.0 * 16.0, tester.GetSize(Find.ByType<RichText>()).Width);
        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.ByType<RichText>());
        // The inline spans are rendered on one (horizontal) line, the sum of the widths is the max intrinsic width.
        Assert.Equal(200.0 + 4.0 * 16.0, paragraph.GetMaxIntrinsicWidth(0.0));
        // The inline spans are rendered in one vertical run, the widest one determines the min intrinsic width.
        Assert.Equal(200.0, paragraph.GetMinIntrinsicWidth(0.0));
    }

    [Fact(DisplayName = "can compute intrinsic width and height for widget span with text scaling")]
    public void CanComputeIntrinsicWidthAndHeightForWidgetSpanWithTextScaling()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/59316
        var textKey = new ValueKey<string>("RichText");
        Widget TextWithNestedInlineSpans(double textScaleFactor, double screenWidth)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new OverflowBox(
                    alignment: Alignment.TopLeft,
                    maxWidth: screenWidth,
                    child: new RichText(
                        key: textKey,
                        textScaleFactor: textScaleFactor,
                        text: new TextSpan(children: [new WidgetSpan(child: new Text("one two"))])))));
        }

        tester.PumpWidget(TextWithNestedInlineSpans(textScaleFactor: 1.0, screenWidth: 100.0));
        // The render object is going to be reused across widget tree rebuilds.
        RenderParagraph outerParagraph = tester.RenderObject<RenderParagraph>(Find.ByKey(textKey));
        Assert.Equal(14.0, outerParagraph.GetMaxIntrinsicHeight(100.0));

        tester.PumpWidget(TextWithNestedInlineSpans(textScaleFactor: 2.0, screenWidth: 100.0));
        Assert.Equal(14.0 * 2.0 * 2.0, outerParagraph.GetMinIntrinsicHeight(100.0));

        tester.PumpWidget(TextWithNestedInlineSpans(textScaleFactor: 1.0, screenWidth: 1000.0));
        Assert.Equal(14.0 * 7.0, outerParagraph.GetMaxIntrinsicWidth(1000.0));

        tester.PumpWidget(TextWithNestedInlineSpans(textScaleFactor: 2.0, screenWidth: 1000.0));
        Assert.Equal(14.0 * 2.0 * 7.0, outerParagraph.GetMaxIntrinsicWidth(1000.0));
    }

    [Fact(DisplayName = "Text can be hit-tested without layout or paint being called in a frame")]
    public void TextCanBeHitTestedWithoutLayoutOrPaintBeingCalledInAFrame()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/85108.
        tester.PumpWidget(new Opacity(
            opacity: 1.0,
            child: new Text(
                "Hello World",
                textDirection: TextDirection.Ltr,
                style: new TextStyle(Color: _kOpaqueColor))));

        // The color changed and the opacity is set to 0:
        //  * 0 opacity will prevent RenderParagraph.paint from being called.
        //  * Only changing the color will prevent RenderParagraph.performLayout
        //    from being called.
        //  The underlying TextPainter should not evict its layout cache in this
        //  case, for hit-testing.
        tester.PumpWidget(new Opacity(
            opacity: 0.0,
            child: new Text(
                "Hello World",
                textDirection: TextDirection.Ltr,
                style: new TextStyle(Color: _kTranslucentColor))));

        tester.Tap(Find.Text("Hello World"));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "can set heading level")]
    public void CanSetHeadingLevel()
    {
        using var tester = new FrameworkDartTester();
        var semantics = new SemanticsTester(tester);

        for (int level = 1; level <= 6; level++)
        {
            tester.PumpWidget(new Semantics(
                headingLevel: 1,
                child: new Text($"Heading level {level}", textDirection: TextDirection.Ltr)));
            var expectedSemantics = TestSemantics.Root(
                children:
                [
                    TestSemantics.RootChild(
                        label: $"Heading level {level}",
                        headingLevel: 1,
                        textDirection: TextDirection.Ltr),
                ]);
            semantics.ExpectHasSemantics(expectedSemantics, ignoreTransform: true, ignoreId: true, ignoreRect: true);
        }

        semantics.Dispose();
    }

    [Fact(DisplayName = "Text does not crash at zero area")]
    public void TextDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: SizedBox.Shrink(child: new Text("X")))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<Text>()));
    }

    private static void PumpTextWidget(FrameworkDartTester tester, string text, TextOverflow overflow)
    {
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SizedBox(
                width: 50.0,
                height: 50.0,
                child: new Text(text, overflow: overflow)))));
    }
}
