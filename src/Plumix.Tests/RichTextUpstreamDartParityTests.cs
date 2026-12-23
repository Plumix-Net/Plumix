using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/rich_text_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RichTextUpstreamDartParityTests
{
    [Fact(DisplayName = "RichText with recognizers without handlers does not throw")]
    public void RichTextWithRecognizersWithoutHandlersDoesNotThrow()
    {
        using var tester = new FrameworkDartTester();
        var recognizer1 = new TapGestureRecognizer();
        tester.AddTearDown(() => recognizer1.Dispose());
        var recognizer2 = new LongPressGestureRecognizer();
        tester.AddTearDown(() => recognizer2.Dispose());
        var recognizer3 = new DoubleTapGestureRecognizer();
        tester.AddTearDown(() => recognizer3.Dispose());

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new RichText(text: new TextSpan(
                text: "root",
                children:
                [
                    new TextSpan(text: "one", recognizer: recognizer1),
                    new TextSpan(text: "two", recognizer: recognizer2),
                    new TextSpan(text: "three", recognizer: recognizer3),
                ]))));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByType<RichText>()),
            SemanticsMatchers.MatchesSemantics(
                children:
                [
                    SemanticsMatchers.MatchesSemantics(label: "root"),
                    SemanticsMatchers.MatchesSemantics(label: "one"),
                    SemanticsMatchers.MatchesSemantics(label: "two"),
                    SemanticsMatchers.MatchesSemantics(label: "three"),
                ]));
    }

    [Fact(DisplayName = "TextSpan Locale works")]
    public void TextSpanLocaleWorks()
    {
        using var tester = new FrameworkDartTester();
        var recognizer1 = new TapGestureRecognizer();
        tester.AddTearDown(() => recognizer1.Dispose());
        var recognizer2 = new DoubleTapGestureRecognizer();
        tester.AddTearDown(() => recognizer2.Dispose());

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new RichText(text: new TextSpan(
                text: "root",
                locale: "es-MX",
                children:
                [
                    new TextSpan(text: "one", recognizer: recognizer1),
                    new WidgetSpan(child: new SizedBox()),
                    new TextSpan(text: "three", recognizer: recognizer2),
                ]))));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByType<RichText>()),
            SemanticsMatchers.MatchesSemantics(
                children:
                [
                    SemanticsMatchers.MatchesSemantics(attributedLabel: new AttributedString(
                        "root",
                        attributes:
                        [
                            new LocaleStringAttribute(
                                Range: new TextRange(Start: 0, End: 4),
                                Locale: "es-MX"),
                        ])),
                    SemanticsMatchers.MatchesSemantics(attributedLabel: new AttributedString(
                        "one",
                        attributes:
                        [
                            new LocaleStringAttribute(
                                Range: new TextRange(Start: 0, End: 3),
                                Locale: "es-MX"),
                        ])),
                    SemanticsMatchers.MatchesSemantics(attributedLabel: new AttributedString(
                        "three",
                        attributes:
                        [
                            new LocaleStringAttribute(
                                Range: new TextRange(Start: 0, End: 5),
                                Locale: "es-MX"),
                        ])),
                ]));
    }

    [Fact(DisplayName = "TextSpan spellOut works")]
    public void TextSpanSpellOutWorks()
    {
        using var tester = new FrameworkDartTester();
        var recognizer1 = new TapGestureRecognizer();
        tester.AddTearDown(() => recognizer1.Dispose());
        var recognizer2 = new DoubleTapGestureRecognizer();
        tester.AddTearDown(() => recognizer2.Dispose());

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new RichText(text: new TextSpan(
                text: "root",
                spellOut: true,
                children:
                [
                    new TextSpan(text: "one", recognizer: recognizer1),
                    new WidgetSpan(child: new SizedBox()),
                    new TextSpan(text: "three", recognizer: recognizer2),
                ]))));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByType<RichText>()),
            SemanticsMatchers.MatchesSemantics(
                children:
                [
                    SemanticsMatchers.MatchesSemantics(attributedLabel: new AttributedString(
                        "root",
                        attributes: [new SpellOutStringAttribute(Range: new TextRange(Start: 0, End: 4))])),
                    SemanticsMatchers.MatchesSemantics(attributedLabel: new AttributedString(
                        "one",
                        attributes: [new SpellOutStringAttribute(Range: new TextRange(Start: 0, End: 3))])),
                    SemanticsMatchers.MatchesSemantics(attributedLabel: new AttributedString(
                        "three",
                        attributes: [new SpellOutStringAttribute(Range: new TextRange(Start: 0, End: 5))])),
                ]));
    }

    [Fact(DisplayName = "WidgetSpan calculate correct intrinsic heights")]
    public void WidgetSpanCalculateCorrectIntrinsicHeights()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new ColoredBox(
                color: new Color(0xff00ff00),
                child: new IntrinsicHeight(child: new RichText(text: new TextSpan(
                    children:
                    [
                        new TextSpan(text: "Start\n", style: new TextStyle(Height: 1.0, FontSize: 16.0)),
                        new WidgetSpan(child: new Row(children: [new SizedBox(height: 16.0, width: 16.0)])),
                        new TextSpan(text: "End", style: new TextStyle(Height: 1.0, FontSize: 16.0)),
                    ])))))));

        Assert.Equal(3 * 16, tester.GetSize(Find.ByType<IntrinsicHeight>()).Height);
    }

    [DebugOnlyFact(DisplayName = "RichText implements debugFillProperties")]
    public void RichTextImplementsDebugFillProperties()
    {
        using var tester = new FrameworkDartTester();
        var builder = new DiagnosticPropertiesBuilder();
        new RichText(
            text: new TextSpan(text: "rich text"),
            textAlign: TextAlign.Center,
            textDirection: TextDirection.Rtl,
            softWrap: false,
            overflow: TextOverflow.Ellipsis,
            textScaleFactor: 1.3,
            maxLines: 1,
            locale: new Locale("zh", "HK"),
            strutStyle: new StrutStyle(FontSize: 16.0),
            textWidthBasis: TextWidthBasis.LongestLine,
            textHeightBehavior: new TextHeightBehavior(ApplyHeightToFirstAscent: false)).DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(node => !node.IsFiltered(DiagnosticLevel.Info)).Select(
            node => node.ToString()!).ToList();

        string[][] expected =
        [
            ["textAlign: center"],
            ["textDirection: rtl"],
            ["softWrap: no wrapping except at line break characters"],
            ["overflow: ellipsis"],
            ["textScaler: linear (1.3x)"],
            ["maxLines: 1"],
            ["textWidthBasis: longestLine"],
            ["text: \"rich text\""],
            ["locale: zh_HK"],
            ["strutStyle: StrutStyle(", "size: 16.0"],
            ["textHeightBehavior: TextHeightBehavior(", "applyHeightToFirstAscent: false",
                "applyHeightToLastDescent: true"],
        ];
        Assert.Equal(expected.Length, description.Count);
        foreach (string[] parts in expected)
        {
            Assert.Single(description, line => parts.All(line.Contains));
        }
    }

    [Fact(DisplayName = "RichText propagates devicePixelRatio")]
    public void RichTextPropagatesDevicePixelRatio()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(DevicePixelRatio: 3.0),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new RichText(text: new TextSpan(text: "Hello")))));

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.ByType<RichText>());
        Assert.Equal(3.0, paragraph.DevicePixelRatio);

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(DevicePixelRatio: 4.0),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new RichText(text: new TextSpan(text: "Hello")))));

        paragraph = tester.RenderObject<RenderParagraph>(Find.ByType<RichText>());
        Assert.Equal(4.0, paragraph.DevicePixelRatio);
    }

    [Fact(DisplayName = "RichText propagates devicePixelRatio from View")]
    public void RichTextPropagatesDevicePixelRatioFromView()
    {
        using var tester = new FrameworkDartTester();
        tester.View.DevicePixelRatio = 3.0;
        tester.AddTearDown(() => tester.View.ResetDevicePixelRatio());
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new RichText(text: new TextSpan(text: "Hello"))));

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.ByType<RichText>());
        Assert.Equal(3.0, paragraph.DevicePixelRatio);

        tester.View.DevicePixelRatio = 4.0;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new RichText(text: new TextSpan(text: "Hello"))));

        paragraph = tester.RenderObject<RenderParagraph>(Find.ByType<RichText>());
        Assert.Equal(4.0, paragraph.DevicePixelRatio);
    }

    [Fact(DisplayName = "RichText defaults to 1.0 devicePixelRatio when no View or MediaQuery is present")]
    public void RichTextDefaultsTo10DevicePixelRatioWhenNoViewOrMediaQueryIsPresent()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(
            new RawView(
                view: tester.View,
                child: new LookupBoundary(child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new RichText(text: new TextSpan(text: "Hello"))))),
            wrapWithView: false);

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.ByType<RichText>());
        Assert.Equal(1.0, paragraph.DevicePixelRatio);
    }
}
