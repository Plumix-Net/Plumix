using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/text_scaler_backward_compatibility_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class TextScalerBackwardCompatibilityUpstreamDartParityTests
{
    [Fact(DisplayName = "TextStyle getTextStyle is backward compatible")]
    public void GetTextStyleIsBackwardCompatible()
    {
        Assert.Contains("fontSize: 28", new TextStyle(FontSize: 14.0).GetTextStyle(textScaleFactor: 2.0).ToString()!);
    }

    [Fact(DisplayName = "TextPainter textScaleFactor translates to textScaler")]
    public void TextScaleFactorTranslatesToTextScaler()
    {
        var textPainter = new TextPainter(
            text: new TextSpan(text: "text"),
            textDirection: TextDirection.Ltr,
            textScaleFactor: 42.0);

        Assert.Equal(TextScaler.Linear(42.0), textPainter.TextScaler);

        // Linear TextScaler translates to textScaleFactor.
        textPainter.TextScaler = TextScaler.Linear(12.0);
        Assert.Equal(12.0, textPainter.TextScaleFactor);

        textPainter.TextScaleFactor = 10.0;
        Assert.Equal(TextScaler.Linear(10.0), textPainter.TextScaler);
    }

    [DebugOnlyFact(DisplayName = "MediaQuery specifying both textScaler and textScalingFactor asserts")]
    public void SpecifyingBothTextScalerAndTextScalingFactorAsserts()
    {
        Assert.ThrowsAny<AssertionError>(() => new MediaQueryData(
            TextScaleFactor: 2.0,
            TextScaler: TextScaler.Linear(2.0)));
    }

    [Fact(DisplayName = "MediaQuery copyWith is backward compatible")]
    public void CopyWithIsBackwardCompatible()
    {
        var data = new MediaQueryData(TextScaler: TextScaler.Linear(2.0));

        MediaQueryData data1 = data.CopyWith(textScaleFactor: 42.0);
        Assert.Equal(TextScaler.Linear(42.0), data1.TextScaler);
        Assert.Equal(42.0, data1.TextScaleFactor);

        MediaQueryData data2 = data.CopyWith(textScaler: TextScaler.NoScaling);
        Assert.Equal(TextScaler.NoScaling, data2.TextScaler);
        Assert.Equal(1.0, data2.TextScaleFactor);
    }

    [DebugOnlyFact(DisplayName = "MediaQuery copyWith specifying both textScaler and textScalingFactor asserts")]
    public void CopyWithSpecifyingBothTextScalerAndTextScalingFactorAsserts()
    {
        var data = new MediaQueryData();
        Assert.ThrowsAny<AssertionError>(() => data.CopyWith(
            textScaleFactor: 2.0,
            textScaler: TextScaler.Linear(2.0)));
    }

    [Fact(DisplayName = "MediaQuery MediaQuery.textScaleFactorOf overriding compatibility")]
    public void MediaQueryTextScaleFactorOfOverridingCompatibility()
    {
        using var tester = new FrameworkDartTester();
        double outsideTextScaleFactor = default;
        TextScaler outsideTextScaler = null!;
        double insideTextScaleFactor = default;
        TextScaler insideTextScaler = null!;

        tester.PumpWidget(new Builder(builder: context =>
        {
            outsideTextScaleFactor = MediaQuery.TextScaleFactorOf(context);
            outsideTextScaler = MediaQuery.TextScalerOf(context);
            return new MediaQuery(
                data: new MediaQueryData(TextScaleFactor: 4.0),
                child: new Builder(builder: context =>
                {
                    insideTextScaleFactor = MediaQuery.TextScaleFactorOf(context);
                    insideTextScaler = MediaQuery.TextScalerOf(context);
                    return new Container();
                }));
        }));

        // Overriding textScaleFactor should work for unmigrated widgets that are
        // still using MediaQuery.textScaleFactorOf. Also if a unmigrated widget
        // overrides MediaQuery.textScaleFactor, migrated widgets in the subtree
        // should get the correct TextScaler.
        Assert.Equal(1.0, outsideTextScaleFactor);
        Assert.Equal(1.0, outsideTextScaler.TextScaleFactor);
        WidgetsTestUtils.AssertIsSystemTextScaler(outsideTextScaler, withScaleFactor: 1.0);
        Assert.Equal(4.0, insideTextScaleFactor);
        Assert.Equal(4.0, insideTextScaler.TextScaleFactor);
        Assert.Equal(TextScaler.Linear(4.0), insideTextScaler);
    }

    [Fact(DisplayName = "MediaQuery textScaleFactor overriding backward compatibility")]
    public void TextScaleFactorOverridingBackwardCompatibility()
    {
        using var tester = new FrameworkDartTester();
        double outsideTextScaleFactor = default;
        TextScaler outsideTextScaler = null!;
        double insideTextScaleFactor = default;
        TextScaler insideTextScaler = null!;

        tester.PumpWidget(new Builder(builder: context =>
        {
            outsideTextScaleFactor = MediaQuery.TextScaleFactorOf(context);
            outsideTextScaler = MediaQuery.TextScalerOf(context);
            return new MediaQuery(
                data: new MediaQueryData(TextScaler: TextScaler.Linear(4.0)),
                child: new Builder(builder: context =>
                {
                    insideTextScaleFactor = MediaQuery.TextScaleFactorOf(context);
                    insideTextScaler = MediaQuery.TextScalerOf(context);
                    return new Container();
                }));
        }));

        Assert.Equal(1.0, outsideTextScaleFactor);
        Assert.Equal(1.0, outsideTextScaler.TextScaleFactor);
        WidgetsTestUtils.AssertIsSystemTextScaler(outsideTextScaler, withScaleFactor: 1.0);
        Assert.Equal(4.0, insideTextScaleFactor);
        Assert.Equal(4.0, insideTextScaler.TextScaleFactor);
        Assert.Equal(TextScaler.Linear(4.0), insideTextScaler);
    }

    [Fact(DisplayName = "RenderObjects backward compatibility RenderEditable")]
    public void RenderEditable()
    {
        var renderObject = new RenderEditable(
            backgroundCursorColor: Color.FromARGB(0xFF, 0xFF, 0x00, 0x00),
            textDirection: TextDirection.Ltr,
            cursorColor: Color.FromARGB(0xFF, 0xFF, 0x00, 0x00),
            offset: ViewportOffset.Zero(),
            textSelectionDelegate: new FakeEditableTextState(),
            text: new TextSpan(text: "test", style: new TextStyle(Height: 1.0, FontSize: 10.0)),
            startHandleLayerLink: new LayerLink(),
            endHandleLayerLink: new LayerLink(),
            selection: TextSelection.Collapsed(offset: 0));
        Assert.Equal(1.0, renderObject.TextScaleFactor);

        renderObject.TextScaleFactor = 3.0;
        Assert.Equal(3.0, renderObject.TextScaleFactor);
        Assert.Equal(TextScaler.Linear(3.0), renderObject.TextScaler);

        renderObject.TextScaler = TextScaler.Linear(4.0);
        Assert.Equal(4.0, renderObject.TextScaleFactor);
    }

    [Fact(DisplayName = "RenderObjects backward compatibility RenderParagraph")]
    public void RenderParagraph()
    {
        var renderObject = new RenderParagraph(
            new TextSpan(text: "test", style: new TextStyle(Height: 1.0, FontSize: 10.0)),
            TextDirection.Ltr);
        Assert.Equal(1.0, renderObject.TextScaleFactor);

        renderObject.TextScaleFactor = 3.0;
        Assert.Equal(3.0, renderObject.TextScaleFactor);
        Assert.Equal(TextScaler.Linear(3.0), renderObject.TextScaler);

        renderObject.TextScaler = TextScaler.Linear(4.0);
        Assert.Equal(4.0, renderObject.TextScaleFactor);
    }

    [Fact(DisplayName = "Widgets backward compatibility RichText")]
    public void RichText()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new RichText(textDirection: TextDirection.Ltr, text: new TextSpan(), textScaleFactor: 2.0));

        Assert.Equal(TextScaler.Linear(2.0), tester.RenderObject<RenderParagraph>(Find.ByType<RichText>()).TextScaler);
        Assert.Equal(2.0, tester.RenderObject<RenderParagraph>(Find.ByType<RichText>()).TextScaleFactor);
    }

    [Fact(DisplayName = "Widgets backward compatibility Text")]
    public void WidgetsBackwardCompatibilityText()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Text("text", textDirection: TextDirection.Ltr, textScaleFactor: 2.0));

        Assert.Equal(TextScaler.Linear(2.0), tester.RenderObject<RenderParagraph>(Find.Text("text")).TextScaler);
    }

    [Fact(DisplayName = "Widgets backward compatibility EditableText")]
    public void EditableText()
    {
        using var tester = new FrameworkDartTester();
        var controller = new TextEditingController();
        tester.AddTearDown(() => controller.Dispose());
        var focusNode = new FocusNode(debugLabel: "EditableText Node");
        tester.AddTearDown(() => focusNode.Dispose());
        var textStyle = new TextStyle();
        var cursorColor = Color.FromARGB(0xFF, 0xFF, 0x00, 0x00);
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new EditableText(
                    backgroundCursorColor: cursorColor,
                    controller: controller,
                    focusNode: focusNode,
                    style: textStyle,
                    cursorColor: cursorColor,
                    textScaleFactor: 2.0))));

        RenderEditable renderEditable = tester.AllRenderObjects.OfType<RenderEditable>().First();
        Assert.Equal(TextScaler.Linear(2.0), renderEditable.TextScaler);
    }

    // Dart mixins: TextSelectionDelegate
    private sealed class FakeEditableTextState : ITextSelectionDelegate
    {
        public TextEditingValue TextEditingValue { get; set; } = TextEditingValue.Empty;

        public TextSelection? Selection { get; set; }

        public void HideToolbar(bool hideHandles = true)
        {
        }

        public void UserUpdateTextEditingValue(TextEditingValue value, SelectionChangedCause? cause)
        {
            Selection = value.Selection;
        }

        public void BringIntoView(TextPosition position)
        {
        }

        public void CutSelection(SelectionChangedCause cause)
        {
        }

        public void PasteText(SelectionChangedCause cause)
        {
        }

        public void SelectAll(SelectionChangedCause cause)
        {
        }

        public void CopySelection(SelectionChangedCause cause)
        {
        }
    }
}
