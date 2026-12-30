using System.Text.RegularExpressions;
using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.SemanticsMatchers;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/text_theme_test.dart (material_ui 1.14.0)

[Collection(SchedulerTestCollection.Name)]
public sealed class TextThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "TextTheme copyWith apply, merge basics with const TextTheme()")]
    public void TextThemeCopyWithApplyMergeBasicsWithConstTextTheme()
    {
        Assert.Equal(new TextTheme().CopyWith(), new TextTheme());
        Assert.Equal(new TextTheme().Apply(), new TextTheme());
        Assert.Equal(new TextTheme().Merge(null), new TextTheme());
        Assert.Equal(new TextTheme().CopyWith().GetHashCode(), new TextTheme().GetHashCode());
        Assert.Equal(new TextTheme().CopyWith(), new TextTheme());
    }

    [Fact(DisplayName = "TextTheme lerp special cases")]
    public void TextThemeLerpSpecialCases()
    {
        Assert.Equal(new TextTheme(), TextTheme.Lerp(null, null, 0));
        var theme = new TextTheme();
        Assert.True(ReferenceEquals(TextTheme.Lerp(theme, theme, 0.5), theme));
    }

    [Fact(DisplayName = "TextTheme copyWith apply, merge basics with Typography.black")]
    public void TextThemeCopyWithApplyMergeBasicsWithTypographyBlack()
    {
        var typography = Typography.Material2018();
        Assert.Equal(typography.Black.CopyWith(), typography.Black);
        Assert.Equal(typography.Black.Apply(), typography.Black);
        Assert.Equal(typography.Black.Merge(null), typography.Black);
        Assert.Equal(new TextTheme().Merge(typography.Black), typography.Black);
        Assert.Equal(typography.Black.Merge(typography.Black), typography.Black);
        Assert.Equal(typography.Black.Merge(typography.White), typography.White);
        Assert.Equal(typography.Black.CopyWith().GetHashCode(), typography.Black.GetHashCode());
        Assert.NotEqual(typography.White, typography.Black);
    }

    [Fact(DisplayName = "TextTheme copyWith")]
    public void TextThemeCopyWith()
    {
        var typography = Typography.Material2018();
        TextTheme whiteCopy = typography.Black.CopyWith(
            displayLarge: typography.White.DisplayLarge,
            displayMedium: typography.White.DisplayMedium,
            displaySmall: typography.White.DisplaySmall,
            headlineLarge: typography.White.HeadlineLarge,
            headlineMedium: typography.White.HeadlineMedium,
            headlineSmall: typography.White.HeadlineSmall,
            titleLarge: typography.White.TitleLarge,
            titleMedium: typography.White.TitleMedium,
            titleSmall: typography.White.TitleSmall,
            bodyLarge: typography.White.BodyLarge,
            bodyMedium: typography.White.BodyMedium,
            bodySmall: typography.White.BodySmall,
            labelLarge: typography.White.LabelLarge,
            labelMedium: typography.White.LabelMedium,
            labelSmall: typography.White.LabelSmall);
        Assert.Equal(whiteCopy, typography.White);
    }

    [Fact(DisplayName = "TextTheme merges properly in the presence of null fields.")]
    public void TextThemeMergesProperlyInThePresenceOfNullFields()
    {
        var partialTheme = new TextTheme(titleLarge: new TextStyle(Color: new Color(0xcafefeed)));
        TextTheme fullTheme = ThemeData.Fallback.TextTheme.Merge(partialTheme);
        Assert.Equal(partialTheme.TitleLarge!.Color, fullTheme.TitleLarge!.Color);

        var onlyHeadlineSmallAndTitleLarge = new TextTheme(
            headlineSmall: new TextStyle(Color: new Color(0xcafefeed)),
            titleLarge: new TextStyle(Color: new Color(0xbeefcafe)));
        var onlyBodyMediumAndTitleLarge = new TextTheme(
            bodyMedium: new TextStyle(Color: new Color(0xfeedfeed)),
            titleLarge: new TextStyle(Color: new Color(0xdeadcafe)));
        TextTheme merged = onlyHeadlineSmallAndTitleLarge.Merge(onlyBodyMediumAndTitleLarge);
        Assert.Null(merged.BodyLarge);
        Assert.Equal(onlyBodyMediumAndTitleLarge.BodyMedium!.Color, merged.BodyMedium!.Color);
        Assert.Equal(onlyHeadlineSmallAndTitleLarge.HeadlineSmall!.Color, merged.HeadlineSmall!.Color);
        Assert.Equal(onlyBodyMediumAndTitleLarge.TitleLarge!.Color, merged.TitleLarge!.Color);

        merged = onlyHeadlineSmallAndTitleLarge.Merge(null);
        Assert.Equal(onlyHeadlineSmallAndTitleLarge, merged);
    }

    [Fact(DisplayName = "TextTheme lerp with second parameter null")]
    public void TextThemeLerpWithSecondParameterNull()
    {
        TextTheme theme = Typography.Material2018().Black;
        TextTheme lerped = TextTheme.Lerp(theme, null, 0.25);

        Assert.Equal(TextStyle.Lerp(theme.DisplayLarge, null, 0.25), lerped.DisplayLarge);
        Assert.Equal(TextStyle.Lerp(theme.DisplayMedium, null, 0.25), lerped.DisplayMedium);
        Assert.Equal(TextStyle.Lerp(theme.DisplaySmall, null, 0.25), lerped.DisplaySmall);
        Assert.Equal(TextStyle.Lerp(theme.HeadlineLarge, null, 0.25), lerped.HeadlineLarge);
        Assert.Equal(TextStyle.Lerp(theme.HeadlineMedium, null, 0.25), lerped.HeadlineMedium);
        Assert.Equal(TextStyle.Lerp(theme.HeadlineSmall, null, 0.25), lerped.HeadlineSmall);
        Assert.Equal(TextStyle.Lerp(theme.TitleLarge, null, 0.25), lerped.TitleLarge);
        Assert.Equal(TextStyle.Lerp(theme.TitleMedium, null, 0.25), lerped.TitleMedium);
        Assert.Equal(TextStyle.Lerp(theme.TitleSmall, null, 0.25), lerped.TitleSmall);
        Assert.Equal(TextStyle.Lerp(theme.BodyLarge, null, 0.25), lerped.BodyLarge);
        Assert.Equal(TextStyle.Lerp(theme.BodyMedium, null, 0.25), lerped.BodyMedium);
        Assert.Equal(TextStyle.Lerp(theme.BodySmall, null, 0.25), lerped.BodySmall);
        Assert.Equal(TextStyle.Lerp(theme.LabelLarge, null, 0.25), lerped.LabelLarge);
        Assert.Equal(TextStyle.Lerp(theme.LabelMedium, null, 0.25), lerped.LabelMedium);
        Assert.Equal(TextStyle.Lerp(theme.LabelSmall, null, 0.25), lerped.LabelSmall);
    }

    [Fact(DisplayName = "TextTheme lerp with first parameter null")]
    public void TextThemeLerpWithFirstParameterNull()
    {
        TextTheme theme = Typography.Material2018().Black;
        TextTheme lerped = TextTheme.Lerp(null, theme, 0.25);

        Assert.Equal(TextStyle.Lerp(null, theme.DisplayLarge, 0.25), lerped.DisplayLarge);
        Assert.Equal(TextStyle.Lerp(null, theme.DisplayMedium, 0.25), lerped.DisplayMedium);
        Assert.Equal(TextStyle.Lerp(null, theme.DisplaySmall, 0.25), lerped.DisplaySmall);
        Assert.Equal(TextStyle.Lerp(null, theme.HeadlineLarge, 0.25), lerped.HeadlineLarge);
        Assert.Equal(TextStyle.Lerp(null, theme.HeadlineMedium, 0.25), lerped.HeadlineMedium);
        Assert.Equal(TextStyle.Lerp(null, theme.HeadlineSmall, 0.25), lerped.HeadlineSmall);
        Assert.Equal(TextStyle.Lerp(null, theme.TitleLarge, 0.25), lerped.TitleLarge);
        Assert.Equal(TextStyle.Lerp(null, theme.TitleMedium, 0.25), lerped.TitleMedium);
        Assert.Equal(TextStyle.Lerp(null, theme.TitleSmall, 0.25), lerped.TitleSmall);
        Assert.Equal(TextStyle.Lerp(null, theme.BodyLarge, 0.25), lerped.BodyLarge);
        Assert.Equal(TextStyle.Lerp(null, theme.BodyMedium, 0.25), lerped.BodyMedium);
        Assert.Equal(TextStyle.Lerp(null, theme.BodySmall, 0.25), lerped.BodySmall);
        Assert.Equal(TextStyle.Lerp(null, theme.LabelLarge, 0.25), lerped.LabelLarge);
        Assert.Equal(TextStyle.Lerp(null, theme.LabelMedium, 0.25), lerped.LabelMedium);
        Assert.Equal(TextStyle.Lerp(null, theme.LabelSmall, 0.25), lerped.LabelSmall);
    }

    [Fact(DisplayName = "TextTheme lerp with null parameters")]
    public void TextThemeLerpWithNullParameters()
    {
        TextTheme lerped = TextTheme.Lerp(null, null, 0.25);
        Assert.Null(lerped.DisplayLarge);
        Assert.Null(lerped.DisplayMedium);
        Assert.Null(lerped.DisplaySmall);
        Assert.Null(lerped.HeadlineLarge);
        Assert.Null(lerped.HeadlineMedium);
        Assert.Null(lerped.HeadlineSmall);
        Assert.Null(lerped.TitleLarge);
        Assert.Null(lerped.TitleMedium);
        Assert.Null(lerped.TitleSmall);
        Assert.Null(lerped.BodyLarge);
        Assert.Null(lerped.BodyMedium);
        Assert.Null(lerped.BodySmall);
        Assert.Null(lerped.LabelLarge);
        Assert.Null(lerped.LabelMedium);
        Assert.Null(lerped.LabelSmall);
    }

    [Fact(DisplayName = "VisualDensity.lerp")]
    public void VisualDensityLerp()
    {
        var a = new VisualDensity(horizontal: 1.0, vertical: 0.5);
        var b = new VisualDensity(horizontal: 2.0, vertical: 1.0);

        VisualDensity noLerp = VisualDensity.Lerp(a, b, 0.0);
        Assert.Equal(1.0, noLerp.Horizontal);
        Assert.Equal(0.5, noLerp.Vertical);

        VisualDensity quarterLerp = VisualDensity.Lerp(a, b, 0.25);
        Assert.Equal(1.25, quarterLerp.Horizontal);
        Assert.Equal(0.625, quarterLerp.Vertical);

        VisualDensity fullLerp = VisualDensity.Lerp(a, b, 1.0);
        Assert.Equal(2.0, fullLerp.Horizontal);
        Assert.Equal(1.0, fullLerp.Vertical);
    }

    [Fact(DisplayName = "TextTheme.of(context) is equivalent to Theme.of(context).textTheme")]
    public void TextThemeOfContextIsEquivalentToThemeOfContextTextTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var sizedBoxKey = new ValueKey<string>("sizedBox");

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(textTheme: new TextTheme(displayLarge: new TextStyle(
                Color: MaterialColors.Blue,
                FontSize: 30.0))),
            home: new SizedBox(key: sizedBoxKey)));
        BuildContext context = tester.Element(Find.ByKey(sizedBoxKey));

        ThemeData themeData = Theme.Of(context);
        TextTheme expectedTextTheme = themeData.TextTheme;
        TextTheme actualTextTheme = TextTheme.Of(context);

        Assert.Equal(expectedTextTheme, actualTextTheme);
    }

    [Fact(DisplayName = "TextTheme.primaryOf(context) is equivalent to Theme.of(context).primaryTextTheme")]
    public void TextThemePrimaryOfContextIsEquivalentToThemeOfContextPrimaryTextTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var sizedBoxKey = new ValueKey<string>("sizedBox");

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(primaryTextTheme: new TextTheme(displayLarge: new TextStyle(
                BackgroundColor: MaterialColors.Green,
                FontStyle: FontStyle.Italic))),
            home: new SizedBox(key: sizedBoxKey)));

        BuildContext context = tester.Element(Find.ByKey(sizedBoxKey));
        ThemeData themeData = Theme.Of(context);
        TextTheme expectedTextTheme = themeData.PrimaryTextTheme;
        TextTheme actualTextTheme = TextTheme.PrimaryOf(context);

        Assert.Equal(expectedTextTheme, actualTextTheme);
    }

    [DebugOnlyFact(DisplayName = "Default TextTheme debugFillProperties")]
    public void DefaultTextThemeDebugFillProperties()
    {
        var builder = new DiagnosticPropertiesBuilder();
        ThemeData.Fallback.TextTheme.DebugFillProperties(builder);

        List<string> nonDefaultPropertyNames = builder.Properties.Where(
            node => !node.IsFiltered(DiagnosticLevel.Info)).Select<DiagnosticsNode, string>(
                node => node.Name!).ToList();

        Assert.Empty(nonDefaultPropertyNames);
    }

    [DebugOnlyFact(DisplayName = "Custom TextTheme debugFillProperties")]
    public void CustomTextThemeDebugFillProperties()
    {
        var builder = new DiagnosticPropertiesBuilder();
        new TextTheme(
            displayLarge: new TextStyle(FontSize: 40.0),
            bodyMedium: new TextStyle(Color: new Color(0xFF123456))).DebugFillProperties(builder);

        List<string> nonDefaultPropertyNames = builder.Properties.Where(
            node => !node.IsFiltered(DiagnosticLevel.Info)).Select<DiagnosticsNode, string>(
                node => node.Name!).ToList();

        Assert.Equal(new List<string> { "displayLarge", "bodyMedium" }, nonDefaultPropertyNames);
    }

    // A text theme where every emphasized style is distinct from its baseline
    // style and from every other style.
    private static TextTheme DistinctTheme(double offset = 0.0)
    {
        double size = offset;
        TextStyle Next() => new(FontSize: ++size);
        return new TextTheme(
            displayLarge: Next(),
            displayMedium: Next(),
            displaySmall: Next(),
            headlineLarge: Next(),
            headlineMedium: Next(),
            headlineSmall: Next(),
            titleLarge: Next(),
            titleMedium: Next(),
            titleSmall: Next(),
            bodyLarge: Next(),
            bodyMedium: Next(),
            bodySmall: Next(),
            labelLarge: Next(),
            labelMedium: Next(),
            labelSmall: Next(),
            displayLargeEmphasized: Next(),
            displayMediumEmphasized: Next(),
            displaySmallEmphasized: Next(),
            headlineLargeEmphasized: Next(),
            headlineMediumEmphasized: Next(),
            headlineSmallEmphasized: Next(),
            titleLargeEmphasized: Next(),
            titleMediumEmphasized: Next(),
            titleSmallEmphasized: Next(),
            bodyLargeEmphasized: Next(),
            bodyMediumEmphasized: Next(),
            bodySmallEmphasized: Next(),
            labelLargeEmphasized: Next(),
            labelMediumEmphasized: Next(),
            labelSmallEmphasized: Next());
    }

    [Fact(DisplayName = "TextTheme emphasized styles default to null")]
    public void EmphasizedStylesDefaultToNull()
    {
        Assert.All(TextThemeStyleLists.Emphasized(new TextTheme()), Assert.Null);
        Assert.All(TextThemeStyleLists.Emphasized(Typography.Material2021().Black), Assert.Null);
    }

    [Fact(DisplayName = "TextTheme emphasized styles copyWith replaces each emphasized style")]
    public void CopyWithReplacesEachEmphasizedStyle()
    {
        TextTheme source = DistinctTheme(offset: 100.0);
        TextTheme copy = new TextTheme().CopyWith(
            displayLargeEmphasized: source.DisplayLargeEmphasized,
            displayMediumEmphasized: source.DisplayMediumEmphasized,
            displaySmallEmphasized: source.DisplaySmallEmphasized,
            headlineLargeEmphasized: source.HeadlineLargeEmphasized,
            headlineMediumEmphasized: source.HeadlineMediumEmphasized,
            headlineSmallEmphasized: source.HeadlineSmallEmphasized,
            titleLargeEmphasized: source.TitleLargeEmphasized,
            titleMediumEmphasized: source.TitleMediumEmphasized,
            titleSmallEmphasized: source.TitleSmallEmphasized,
            bodyLargeEmphasized: source.BodyLargeEmphasized,
            bodyMediumEmphasized: source.BodyMediumEmphasized,
            bodySmallEmphasized: source.BodySmallEmphasized,
            labelLargeEmphasized: source.LabelLargeEmphasized,
            labelMediumEmphasized: source.LabelMediumEmphasized,
            labelSmallEmphasized: source.LabelSmallEmphasized);
        Assert.Equal(TextThemeStyleLists.Emphasized(source), TextThemeStyleLists.Emphasized(copy));
        Assert.All(TextThemeStyleLists.Baseline(copy), Assert.Null);

        // Emphasized styles are preserved when not overridden.
        Assert.Equal(source, source.CopyWith());
    }

    [Fact(DisplayName = "TextTheme emphasized styles merge merges each emphasized style")]
    public void MergeMergesEachEmphasizedStyle()
    {
        TextTheme baseTheme = DistinctTheme();
        var color = new Color(0xFF123456);
        var other = new TextTheme(
            titleMediumEmphasized: new TextStyle(Color: color),
            labelSmallEmphasized: new TextStyle(Color: color));
        TextTheme merged = baseTheme.Merge(other);
        Assert.Equal(baseTheme.TitleMediumEmphasized!.CopyWith(color: color), merged.TitleMediumEmphasized);
        Assert.Equal(baseTheme.LabelSmallEmphasized!.CopyWith(color: color), merged.LabelSmallEmphasized);
        Assert.Equal(baseTheme.BodyMediumEmphasized, merged.BodyMediumEmphasized);

        // Null emphasized styles take the other theme's style.
        TextTheme fromEmpty = new TextTheme().Merge(baseTheme);
        Assert.Equal(TextThemeStyleLists.Emphasized(baseTheme), TextThemeStyleLists.Emphasized(fromEmpty));
    }

    [Fact(DisplayName = "TextTheme emphasized styles apply uses the same color as the baseline style")]
    public void ApplyUsesTheSameColorAsTheBaselineStyle()
    {
        var displayColor = new Color(0x00000001);
        var bodyColor = new Color(0x00000002);
        TextTheme applied = DistinctTheme().Apply(
            displayColor: displayColor,
            bodyColor: bodyColor,
            fontFamily: "fontFamily",
            fontSizeFactor: 2.0);

        List<TextStyle?> baseline = TextThemeStyleLists.Baseline(applied);
        List<TextStyle?> emphasized = TextThemeStyleLists.Emphasized(applied);
        for (int i = 0; i < baseline.Count; i++)
        {
            Assert.Equal(baseline[i]!.Color, emphasized[i]!.Color);
            Assert.Equal("fontFamily", emphasized[i]!.FontFamily);
        }

        Assert.Equal(displayColor, applied.DisplayLargeEmphasized!.Color);
        Assert.Equal(displayColor, applied.BodySmallEmphasized!.Color);
        Assert.Equal(bodyColor, applied.BodyLargeEmphasized!.Color);
        Assert.Equal(bodyColor, applied.LabelSmallEmphasized!.Color);
        Assert.Equal(32.0, applied.DisplayLargeEmphasized!.FontSize);

        // Null emphasized styles stay null.
        Assert.All(TextThemeStyleLists.Emphasized(new TextTheme().Apply(bodyColor: bodyColor)), Assert.Null);
    }

    [Fact(DisplayName = "TextTheme emphasized styles lerp interpolates each emphasized style")]
    public void LerpInterpolatesEachEmphasizedStyle()
    {
        TextTheme a = DistinctTheme();
        TextTheme b = DistinctTheme(offset: 100.0);
        List<TextStyle?> aStyles = TextThemeStyleLists.Emphasized(a);
        List<TextStyle?> bStyles = TextThemeStyleLists.Emphasized(b);
        List<TextStyle?> lerpedStyles = TextThemeStyleLists.Emphasized(TextTheme.Lerp(a, b, 0.25));
        for (int i = 0; i < lerpedStyles.Count; i++)
        {
            Assert.Equal(TextStyle.Lerp(aStyles[i], bStyles[i], 0.25), lerpedStyles[i]);
        }
    }

    [Fact(DisplayName = "TextTheme emphasized styles equality and hashCode account for emphasized styles")]
    public void EqualityAndHashCodeAccountForEmphasizedStyles()
    {
        TextTheme theme = DistinctTheme();
        Assert.Equal(DistinctTheme(), theme);
        Assert.Equal(DistinctTheme().GetHashCode(), theme.GetHashCode());

        TextTheme changed = theme.CopyWith(
            labelSmallEmphasized: theme.LabelSmallEmphasized!.CopyWith(color: new Color(0xFF123456)));
        Assert.NotEqual(theme, changed);
        Assert.NotEqual(theme.GetHashCode(), changed.GetHashCode());
    }

    [DebugOnlyFact(DisplayName = "TextTheme emphasized styles debugFillProperties reports emphasized styles")]
    public void DebugFillPropertiesReportsEmphasizedStyles()
    {
        var builder = new DiagnosticPropertiesBuilder();
        new TextTheme(titleMediumEmphasized: new TextStyle(FontSize: 16.0)).DebugFillProperties(builder);

        List<string> nonDefaultPropertyNames = builder.Properties
            .Where(node => !node.IsFiltered(DiagnosticLevel.Info))
            .Select(node => node.Name!)
            .ToList();

        Assert.Equal(new List<string> { "titleMediumEmphasized" }, nonDefaultPropertyNames);
    }
}
