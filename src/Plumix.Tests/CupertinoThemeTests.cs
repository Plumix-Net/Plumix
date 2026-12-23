using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Mirrors cupertino_ui/test/theme_test.dart.
public sealed class CupertinoThemeTests
{
    private int _buildCount;
    private CupertinoThemeData? _actualTheme;
    private IconThemeData? _actualIconTheme;
    private readonly Widget _singletonThemeSubtree;

    public CupertinoThemeTests()
    {
        // One widget instance reused across pumps, so a rebuild can only come from an inherited
        // dependency — the C# equivalent of Flutter's `const` subtree.
        _singletonThemeSubtree = new Builder(context =>
        {
            _buildCount++;
            _actualTheme = CupertinoTheme.Of(context);
            _actualIconTheme = IconTheme.Of(context);
            return new SizedBox();
        });
    }

    [Fact]
    public void DefaultTheme_HasDefaults()
    {
        using var harness = TestTheme(new CupertinoThemeData(), out CupertinoThemeData theme);

        Assert.Null(theme.Brightness);
        ColorMatchers.AssertSameColorAs(CupertinoColors.ActiveBlue.Color, theme.PrimaryColor);
        Assert.Equal(17.0, theme.TextTheme.TextStyle.FontSize);
        Assert.False(theme.ApplyThemeToAll);
    }

    [Fact]
    public void ThemeAttributes_CascadeIntoTheTextTheme()
    {
        using var harness = TestTheme(
            new CupertinoThemeData(primaryColor: CupertinoColors.SystemRed),
            out CupertinoThemeData theme);

        ColorMatchers.AssertSameColorAs(CupertinoColors.SystemRed.Color, theme.TextTheme.ActionTextStyle.Color);
    }

    [Fact]
    public void DependentAttribute_CanBeOverriddenFromTheCascadedValue()
    {
        using var harness = TestTheme(
            new CupertinoThemeData(
                brightness: Brightness.Dark,
                textTheme: new CupertinoTextThemeData(textStyle: new TextStyle(Color: CupertinoColors.Black))),
            out CupertinoThemeData theme);

        // The brightness still cascaded down to the background color.
        ColorMatchers.AssertSameColorAs(CupertinoColors.Black, theme.ScaffoldBackgroundColor);
        // But not to the font color, which was overridden.
        Assert.Equal(CupertinoColors.Black, theme.TextTheme.TextStyle.Color);
    }

    [Fact]
    public void ReadingThemes_CreatesDependencies()
    {
        Color barBackground = new Color(0x11223344);
        using var harness = new CupertinoThemeTestHarness(new CupertinoTheme(
            new CupertinoThemeData(
                barBackgroundColor: barBackground,
                textTheme: new CupertinoTextThemeData(
                    textStyle: new TextStyle(FontFamily: "Skeuomorphic"))),
            _singletonThemeSubtree));

        Assert.Equal(1, _buildCount);
        Assert.Equal("Skeuomorphic", _actualTheme!.TextTheme.TextStyle.FontFamily!);

        // Changing another property also triggers a rebuild.
        harness.PumpWidget(new CupertinoTheme(
            new CupertinoThemeData(
                brightness: Brightness.Light,
                barBackgroundColor: barBackground,
                textTheme: new CupertinoTextThemeData(
                    textStyle: new TextStyle(FontFamily: "Skeuomorphic"))),
            _singletonThemeSubtree));

        Assert.Equal(2, _buildCount);
        Assert.Equal("Skeuomorphic", _actualTheme!.TextTheme.TextStyle.FontFamily!);

        harness.PumpWidget(new CupertinoTheme(
            new CupertinoThemeData(
                brightness: Brightness.Light,
                barBackgroundColor: barBackground,
                textTheme: new CupertinoTextThemeData(
                    textStyle: new TextStyle(FontFamily: "Flat"))),
            _singletonThemeSubtree));

        Assert.Equal(3, _buildCount);
        Assert.Equal("Flat", _actualTheme!.TextTheme.TextStyle.FontFamily!);
    }

    [Fact]
    public void ReadingThemes_DoesNotRebuildWhenTheDataIsUnchanged()
    {
        var data = new CupertinoThemeData(primaryColor: CupertinoColors.SystemRed);
        using var harness = new CupertinoThemeTestHarness(
            new CupertinoTheme(data, _singletonThemeSubtree));

        Assert.Equal(1, _buildCount);

        harness.PumpWidget(new CupertinoTheme(
            new CupertinoThemeData(primaryColor: CupertinoColors.SystemRed),
            _singletonThemeSubtree));

        Assert.Equal(1, _buildCount);
    }

    [Fact]
    public void CopyWith_Works()
    {
        var originalTheme = new CupertinoThemeData(
            brightness: Brightness.Dark,
            applyThemeToAll: true);

        using var harness = TestTheme(
            originalTheme.CopyWith(primaryColor: CupertinoColors.SystemGreen, applyThemeToAll: false),
            out CupertinoThemeData theme);

        Assert.Equal(Brightness.Dark, theme.Brightness);
        ColorMatchers.AssertSameColorAs(CupertinoColors.SystemGreen.DarkColor, theme.PrimaryColor);
        // Now check calculated derivatives.
        ColorMatchers.AssertSameColorAs(CupertinoColors.SystemGreen.DarkColor, theme.TextTheme.ActionTextStyle.Color);
        ColorMatchers.AssertSameColorAs(CupertinoColors.Black, theme.ScaffoldBackgroundColor);
        Assert.False(theme.ApplyThemeToAll);
    }

    [Fact]
    public void Theme_HasADefaultIconThemeDerivedFromThePrimaryColor()
    {
        CupertinoDynamicColor primaryColor = CupertinoColors.SystemRed;
        var themeData = new CupertinoThemeData(primaryColor: primaryColor);

        using (TestIconTheme(themeData, out IconThemeData lightIconTheme))
        {
            ColorMatchers.AssertSameColorAs(primaryColor.Color, lightIconTheme.Color);
        }

        // Works in dark mode when primaryColor is a CupertinoDynamicColor.
        using (TestIconTheme(
                   themeData.CopyWith(brightness: Brightness.Dark),
                   out IconThemeData darkIconTheme))
        {
            ColorMatchers.AssertSameColorAs(primaryColor.DarkColor, darkIconTheme.Color);
        }
    }

    [Fact]
    public void IconThemeOf_CreatesADependencyOnTheIconTheme()
    {
        using var harness = new CupertinoThemeTestHarness(new CupertinoTheme(
            new CupertinoThemeData(primaryColor: CupertinoColors.DestructiveRed),
            _singletonThemeSubtree));

        Assert.Equal(1, _buildCount);
        ColorMatchers.AssertSameColorAs(CupertinoColors.DestructiveRed.Color, _actualIconTheme!.Color);

        harness.PumpWidget(new CupertinoTheme(
            new CupertinoThemeData(primaryColor: CupertinoColors.ActiveOrange),
            _singletonThemeSubtree));

        Assert.Equal(2, _buildCount);
        ColorMatchers.AssertSameColorAs(CupertinoColors.ActiveOrange.Color, _actualIconTheme!.Color);
    }

    [Fact]
    public void CupertinoThemeData_Equality()
    {
        var a = new CupertinoThemeData(brightness: Brightness.Dark);
        CupertinoThemeData b = a.CopyWith();
        CupertinoThemeData c = a.CopyWith(brightness: Brightness.Light);

        Assert.Equal(a, b);
        Assert.Equal(b, a);
        Assert.NotEqual(a, c);
        Assert.NotEqual(c, a);
        Assert.NotEqual(b, c);
        Assert.NotEqual(c, b);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }

    [Fact]
    public void NoDefaultCupertinoThemeData_Equality()
    {
        var a = new NoDefaultCupertinoThemeData();
        NoDefaultCupertinoThemeData b = a.CopyWith();
        NoDefaultCupertinoThemeData c = a.CopyWith(brightness: Brightness.Light);

        Assert.Equal(a, b);
        Assert.NotEqual(a, c);
        // Dart compares `runtimeType`, so the defaulted subclass never equals the raw form.
        Assert.NotEqual<object>(a, new CupertinoThemeData());
    }

    [Fact]
    public void NoDefault_ReportsOnlyTheValuesThatWereSpecified()
    {
        var theme = new CupertinoThemeData(primaryColor: CupertinoColors.SystemRed);
        NoDefaultCupertinoThemeData raw = theme.NoDefault();

        Assert.Equal(CupertinoColors.SystemRed, raw.PrimaryColor);
        Assert.Null(raw.PrimaryContrastingColor);
        Assert.Null(raw.TextTheme);
        Assert.Null(raw.BarBackgroundColor);
        Assert.Null(raw.ScaffoldBackgroundColor);
        Assert.Null(raw.SelectionHandleColor);
        Assert.Null(raw.ApplyThemeToAll);
        Assert.Same(raw, raw.NoDefault());
    }

    [Theory]
    [InlineData(Brightness.Light)]
    [InlineData(Brightness.Dark)]
    public void Of_ResolvesColors(Brightness brightness)
    {
        var data = new CupertinoThemeData(
            brightness: brightness,
            primaryColor: CupertinoColors.SystemRed);

        ColorMatchers.AssertSameColorAs(CupertinoColors.SystemRed.Color, data.PrimaryColor);

        using var harness = TestTheme(data, out CupertinoThemeData theme);

        ColorMatchers.AssertSameColorAs(Variant(CupertinoColors.SystemRed, brightness), theme.PrimaryColor);
    }

    [Theory]
    [InlineData(Brightness.Light)]
    [InlineData(Brightness.Dark)]
    public void Of_ResolvesDefaultValues(Brightness brightness)
    {
        CupertinoDynamicColor primaryColor = CupertinoColors.SystemRed;
        var data = new CupertinoThemeData(brightness: brightness, primaryColor: primaryColor);
        CupertinoDynamicColor barBackgroundColor = CupertinoDynamicColor.WithBrightness(
            new Color(0xF0F9F9F9),
            new Color(0xF01D1D1D));

        using var harness = TestTheme(data, out CupertinoThemeData theme);

        ColorMatchers.AssertSameColorAs(CupertinoColors.White, theme.PrimaryContrastingColor);
        ColorMatchers.AssertSameColorAs(Variant(barBackgroundColor, brightness), theme.BarBackgroundColor);
        ColorMatchers.AssertSameColorAs(
            Variant(CupertinoColors.SystemBackground, brightness),
            theme.ScaffoldBackgroundColor);
        ColorMatchers.AssertSameColorAs(Variant(CupertinoColors.SystemBlue, brightness), theme.SelectionHandleColor);
        ColorMatchers.AssertSameColorAs(Variant(CupertinoColors.Label, brightness), theme.TextTheme.TextStyle.Color);
        ColorMatchers.AssertSameColorAs(Variant(primaryColor, brightness), theme.TextTheme.ActionTextStyle.Color);
        ColorMatchers.AssertSameColorAs(
            Variant(CupertinoColors.InactiveGray, brightness),
            theme.TextTheme.TabLabelTextStyle.Color);
        ColorMatchers.AssertSameColorAs(
            Variant(CupertinoColors.Label, brightness),
            theme.TextTheme.NavTitleTextStyle.Color);
        ColorMatchers.AssertSameColorAs(
            Variant(CupertinoColors.Label, brightness),
            theme.TextTheme.NavLargeTitleTextStyle.Color);
        ColorMatchers.AssertSameColorAs(Variant(primaryColor, brightness), theme.TextTheme.NavActionTextStyle.Color);
        ColorMatchers.AssertSameColorAs(
            Variant(CupertinoColors.Label, brightness),
            theme.TextTheme.PickerTextStyle.Color);
        ColorMatchers.AssertSameColorAs(
            Variant(CupertinoColors.Label, brightness),
            theme.TextTheme.DateTimePickerTextStyle.Color);
    }

    [Fact]
    public void BrightnessOf_PrefersTheThemeAndFallsBackToTheMediaQuery()
    {
        Brightness? fromTheme = null;
        Brightness? fromMediaQuery = null;
        Brightness? maybeWithoutAncestors = null;

        using var themed = new CupertinoThemeTestHarness(new MediaQuery(
            new MediaQueryData(PlatformBrightness: Brightness.Light),
            new CupertinoTheme(
                new CupertinoThemeData(brightness: Brightness.Dark),
                new Builder(context =>
                {
                    fromTheme = CupertinoTheme.BrightnessOf(context);
                    return new SizedBox();
                }))));

        using var unthemed = new CupertinoThemeTestHarness(new MediaQuery(
            new MediaQueryData(PlatformBrightness: Brightness.Dark),
            new Builder(context =>
            {
                fromMediaQuery = CupertinoTheme.BrightnessOf(context);
                return new SizedBox();
            })));

        using var bare = new CupertinoThemeTestHarness(new Builder(context =>
        {
            maybeWithoutAncestors = CupertinoTheme.MaybeBrightnessOf(context);
            return new SizedBox();
        }));

        Assert.Equal(Brightness.Dark, fromTheme);
        Assert.Equal(Brightness.Dark, fromMediaQuery);
        Assert.Null(maybeWithoutAncestors);
    }

    [Fact]
    public void InheritedCupertinoTheme_WrapsCapturedSubtreesBackIntoATheme()
    {
        CupertinoThemeData? captured = null;
        var inherited = new InheritedCupertinoTheme(
            new CupertinoTheme(
                new CupertinoThemeData(primaryColor: CupertinoColors.SystemPink),
                new SizedBox()),
            new SizedBox());

        using var harness = new CupertinoThemeTestHarness(inherited.Wrap(
            null!,
            new Builder(context =>
            {
                captured = CupertinoTheme.Of(context);
                return new SizedBox();
            })));

        ColorMatchers.AssertSameColorAs(CupertinoColors.SystemPink.Color, captured!.PrimaryColor);
    }

    // Flutter: 'CupertinoTheme diagnostics'
    [DebugOnlyFact]
    public void Diagnostics_ListEveryProperty()
    {
        var builder = new DiagnosticPropertiesBuilder();
        new CupertinoThemeData().DebugFillProperties(builder);
        Assert.Equal(
            new HashSet<string?>
            {
                "brightness",
                "primaryColor",
                "primaryContrastingColor",
                "barBackgroundColor",
                "scaffoldBackgroundColor",
                "applyThemeToAll",
                "textStyle",
                "actionTextStyle",
                "actionSmallTextStyle",
                "tabLabelTextStyle",
                "navTitleTextStyle",
                "navLargeTitleTextStyle",
                "navActionTextStyle",
                "pickerTextStyle",
                "dateTimePickerTextStyle",
                "selectionHandleColor",
            },
            builder.Properties.Select(node => node.Name).ToHashSet());
    }

    // Flutter: 'CupertinoTheme.toStringDeep uses single-line style'
    [Fact]
    public void ToStringDeep_UsesSingleLineStyle() => Assert.DoesNotContain(
        "\n",
        new CupertinoTheme(new CupertinoThemeData(primaryColor: CupertinoColors.Transparent), new SizedBox())
            .ToStringDeep()
            .TrimEnd());

    private static Color Variant(CupertinoDynamicColor color, Brightness brightness)
    {
        return brightness == Brightness.Dark ? color.DarkColor : color.Color;
    }

    private CupertinoThemeTestHarness TestTheme(CupertinoThemeData data, out CupertinoThemeData theme)
    {
        var harness = new CupertinoThemeTestHarness(new CupertinoTheme(data, _singletonThemeSubtree));
        theme = _actualTheme!;
        return harness;
    }

    private CupertinoThemeTestHarness TestIconTheme(CupertinoThemeData data, out IconThemeData iconTheme)
    {
        var harness = new CupertinoThemeTestHarness(new CupertinoTheme(data, _singletonThemeSubtree));
        iconTheme = _actualIconTheme!;
        return harness;
    }
}
