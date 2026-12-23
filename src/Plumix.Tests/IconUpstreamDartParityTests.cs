using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/widgets/icon_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class IconUpstreamDartParityTests : UpstreamDartTestBase
{
    private IconData _kTimeToLeaveIcon = new IconData(0xe65f, FontFamily: "MaterialIcons");

    private IconData _kAbcIcon = new IconData(0xf04b6, FontFamily: "MaterialIcons");

    [Fact(DisplayName = "Can set opacity for an Icon")]
    public void CanSetOpacityForAnIcon()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new IconTheme(
                data: new IconThemeData(Color: new Color(0xFF666666), Opacity: 0.5),
                child: new Icon(new IconData(0xd0a0, FontFamily: "Arial")))));
        RichText text = tester.Widget<RichText>(Find.ByType<RichText>());
        Assert.Equal(new Color(0xFF666666).WithOpacity(0.5), text.Text.Style!.Color);
    }

    [Fact(DisplayName = "Icon sizing - no theme, default size")]
    public void IconSizingNoThemeDefaultSize()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new Icon(null))));

        RenderBox renderObject = tester.RenderObject<RenderBox>(Find.ByType<Icon>());
        Assert.Equal(Size.Square(24.0), renderObject.Size);
    }

    [Fact(DisplayName = "Icon sizing - no theme, explicit size")]
    public void IconSizingNoThemeExplicitSize()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new Icon(null, size: 96.0))));

        RenderBox renderObject = tester.RenderObject<RenderBox>(Find.ByType<Icon>());
        Assert.Equal(Size.Square(96.0), renderObject.Size);
    }

    [Fact(DisplayName = "Icon sizing - sized theme")]
    public void IconSizingSizedTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new IconTheme(data: new IconThemeData(Size: 36.0), child: new Icon(null)))));

        RenderBox renderObject = tester.RenderObject<RenderBox>(Find.ByType<Icon>());
        Assert.Equal(Size.Square(36.0), renderObject.Size);
    }

    [Fact(DisplayName = "Icon sizing - sized theme, explicit size")]
    public void IconSizingSizedThemeExplicitSize()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new IconTheme(
                data: new IconThemeData(Size: 36.0),
                child: new Icon(null, size: 48.0)))));

        RenderBox renderObject = tester.RenderObject<RenderBox>(Find.ByType<Icon>());
        Assert.Equal(Size.Square(48.0), renderObject.Size);
    }

    [Fact(DisplayName = "Icon sizing - sizeless theme, default size")]
    public void IconSizingSizelessThemeDefaultSize()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new IconTheme(data: new IconThemeData(), child: new Icon(null)))));

        RenderBox renderObject = tester.RenderObject<RenderBox>(Find.ByType<Icon>());
        Assert.Equal(Size.Square(24.0), renderObject.Size);
    }

    [Fact(DisplayName = "Icon sizing - no theme, default size, considering text scaler")]
    public void IconSizingNoThemeDefaultSizeConsideringTextScaler()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(TextScaler: new TextDoubler()),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new Icon(null, applyTextScaling: true)))));

        RenderBox renderObject = tester.RenderObject<RenderBox>(Find.ByType<Icon>());
        Assert.Equal(Size.Square(48.0), renderObject.Size);
    }

    [Fact(DisplayName = "Icon sizing - no theme, explicit size, considering text scaler")]
    public void IconSizingNoThemeExplicitSizeConsideringTextScaler()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(TextScaler: new TextDoubler()),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new Icon(null, size: 96.0, applyTextScaling: true)))));

        RenderBox renderObject = tester.RenderObject<RenderBox>(Find.ByType<Icon>());
        Assert.Equal(Size.Square(192.0), renderObject.Size);
    }

    [Fact(DisplayName = "Icon sizing - sized theme, considering text scaler")]
    public void IconSizingSizedThemeConsideringTextScaler()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(TextScaler: new TextDoubler()),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new IconTheme(
                    data: new IconThemeData(Size: 36.0, ApplyTextScaling: true),
                    child: new Icon(null))))));

        RenderBox renderObject = tester.RenderObject<RenderBox>(Find.ByType<Icon>());
        Assert.Equal(Size.Square(72.0), renderObject.Size);
    }

    [Fact(DisplayName = "Icon sizing - sized theme, explicit size, considering text scale")]
    public void IconSizingSizedThemeExplicitSizeConsideringTextScale()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(TextScaler: new TextDoubler()),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new IconTheme(
                    data: new IconThemeData(Size: 36.0, ApplyTextScaling: true),
                    child: new Icon(null, size: 48.0, applyTextScaling: false))))));

        RenderBox renderObject = tester.RenderObject<RenderBox>(Find.ByType<Icon>());
        Assert.Equal(Size.Square(48.0), renderObject.Size);
    }

    [Fact(DisplayName = "Icon sizing - sizeless theme, default size, default consideration for text scaler")]
    public void IconSizingSizelessThemeDefaultSizeDefaultConsiderationForTextScaler()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(TextScaler: new TextDoubler()),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new IconTheme(data: new IconThemeData(), child: new Icon(null))))));

        RenderBox renderObject = tester.RenderObject<RenderBox>(Find.ByType<Icon>());
        Assert.Equal(Size.Square(24.0), renderObject.Size);
    }

    [Fact(DisplayName = "Icon with custom font")]
    public void IconWithCustomFont()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new Icon(new IconData(0x41, FontFamily: "Roboto")))));

        RichText richText = tester.FirstWidget<RichText>(Find.ByType<RichText>());
        Assert.Equal("Roboto", richText.Text.Style!.FontFamily);
    }

    [Fact(DisplayName = "Icon with custom font weight")]
    public void IconWithCustomFontWeight()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new Icon(new IconData(0x41), fontWeight: FontWeight.Bold))));

        RichText richText = tester.FirstWidget<RichText>(Find.ByType<RichText>());
        Assert.Equal(FontWeight.Bold, richText.Text.Style!.FontWeight);
    }

    [Fact(DisplayName = "Icon's TextStyle makes sure the font body is vertically center-aligned")]
    public void IconsTextStyleMakesSureTheFontBodyIsVerticallyCenterAligned()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/138592.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new Icon(new IconData(0x41)))));

        RichText richText = tester.FirstWidget<RichText>(Find.ByType<RichText>());
        Assert.Equal(1.0, richText.Text.Style?.Height);
        Assert.Equal(TextLeadingDistribution.Even, richText.Text.Style?.LeadingDistribution);
    }

    [Fact(DisplayName = "Icon with custom fontFamilyFallback")]
    public void IconWithCustomFontFamilyFallback()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new Icon(new IconData(0x41, FontFamilyFallback: ["FallbackFont"])))));

        RichText richText = tester.FirstWidget<RichText>(Find.ByType<RichText>());
        Assert.Equal((string[])["FallbackFont"], richText.Text.Style!.FontFamilyFallback);
    }

    [Fact(DisplayName = "Null icon with semantic label")]
    public void NullIconWithSemanticLabel()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new Icon(null, semanticLabel: "a label"))));

        semantics.ExpectIncludesNodeWith(label: "a label");

        semantics.Dispose();
    }

    [Fact(DisplayName = "Changing semantic label from null doesn't rebuild tree ")]
    public void ChangingSemanticLabelFromNullDoesntRebuildTree()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new Icon(_kTimeToLeaveIcon))));

        Element richText1 = tester.Element(Find.ByType<RichText>());

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new Icon(_kTimeToLeaveIcon, semanticLabel: "a label"))));

        Element richText2 = tester.Element(Find.ByType<RichText>());

        // Compare a leaf Element in the Icon subtree before and after changing the
        // semanticLabel to make sure the subtree was not rebuilt.
        Assert.Same(richText1, richText2);
    }

    [Fact(DisplayName = "Fill, weight, grade, and optical size variations are passed")]
    public void FillWeightGradeAndOpticalSizeVariationsArePassed()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(textDirection: TextDirection.Ltr, child: new Icon(_kAbcIcon)));

        RichText text = tester.Widget<RichText>(Find.ByType<RichText>());
        Assert.Equal(
            (FontVariation[])
            [
                new FontVariation("FILL", 0.0),
                new FontVariation("wght", 400.0),
                new FontVariation("GRAD", 0.0),
                new FontVariation("opsz", 48.0),
            ],
            text.Text.Style!.FontVariations);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Icon(_kAbcIcon, fill: 0.5, weight: 300.0, grade: 200.0, opticalSize: 48.0)));

        text = tester.Widget<RichText>(Find.ByType<RichText>());
        Assert.NotNull(text.Text.Style!.FontVariations);
        Assert.Equal(
            (FontVariation[])
            [
                new FontVariation("FILL", 0.5),
                new FontVariation("wght", 300.0),
                new FontVariation("GRAD", 200.0),
                new FontVariation("opsz", 48.0),
            ],
            text.Text.Style!.FontVariations);
    }

    [Fact(DisplayName = "Fill, weight, grade, and optical size can be set at the theme-level")]
    public void FillWeightGradeAndOpticalSizeCanBeSetAtTheThemeLevel()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new IconTheme(
                data: new IconThemeData(Fill: 0.2, Weight: 3.0, Grade: 4.0, OpticalSize: 5.0),
                child: new Icon(_kAbcIcon))));

        RichText text = tester.Widget<RichText>(Find.ByType<RichText>());
        Assert.Equal(
            (FontVariation[])
            [
                new FontVariation("FILL", 0.2),
                new FontVariation("wght", 3.0),
                new FontVariation("GRAD", 4.0),
                new FontVariation("opsz", 5.0),
            ],
            text.Text.Style!.FontVariations);
    }

    [Fact(DisplayName = "Theme-level fill, weight, grade, and optical size can be overridden")]
    public void ThemeLevelFillWeightGradeAndOpticalSizeCanBeOverridden()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new IconTheme(
                data: new IconThemeData(Fill: 0.2, Weight: 3.0, Grade: 4.0, OpticalSize: 5.0),
                child: new Icon(_kAbcIcon, fill: 0.6, weight: 7.0, grade: 8.0, opticalSize: 9.0))));

        RichText text = tester.Widget<RichText>(Find.ByType<RichText>());
        Assert.NotNull(text.Text.Style!.FontVariations);
        Assert.Equal(
            (FontVariation[])
            [
                new FontVariation("FILL", 0.6),
                new FontVariation("wght", 7.0),
                new FontVariation("GRAD", 8.0),
                new FontVariation("opsz", 9.0),
            ],
            text.Text.Style!.FontVariations);
    }

    [Fact(DisplayName = "TextStyle's blendMode should bind in foreground property")]
    public void TextStylesBlendModeShouldBindInForegroundProperty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new IconTheme(
                data: new IconThemeData(Opacity: 0.5),
                child: new Icon(new IconData(0x41), blendMode: BlendMode.Clear)))));

        RichText richText = tester.FirstWidget<RichText>(Find.ByType<RichText>());
        Assert.Null(richText.Text.Style?.Color);
        Assert.Equal(BlendMode.Clear, richText.Text.Style?.Foreground?.BlendMode);
    }

    [DebugOnlyFact(DisplayName = "Throws if given invalid values")]
    public void ThrowsIfGivenInvalidValues()
    {
        Assert.ThrowsAny<AssertionError>(() => new Icon(_kAbcIcon, fill: -0.1));
        Assert.ThrowsAny<AssertionError>(() => new Icon(_kAbcIcon, fill: 1.1));
        Assert.ThrowsAny<AssertionError>(() => new Icon(_kAbcIcon, weight: -0.1));
        Assert.ThrowsAny<AssertionError>(() => new Icon(_kAbcIcon, weight: 0.0));
        Assert.ThrowsAny<AssertionError>(() => new Icon(_kAbcIcon, opticalSize: -0.1));
        Assert.ThrowsAny<AssertionError>(() => new Icon(_kAbcIcon, opticalSize: 0.0));
    }

    private sealed record TextDoubler : TextScaler
    {
        public TextDoubler()
        {
        }

        public override double Scale(double fontSize) => fontSize * 2.0;

        public override double TextScaleFactor => 2.0;
    }
}
