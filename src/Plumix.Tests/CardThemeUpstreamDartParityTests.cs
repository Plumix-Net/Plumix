using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/card_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class CardThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    private static CardThemeData GetCardTheme() => new CardThemeData(
        ClipBehavior: Clip.AntiAlias,
        Color: MaterialColors.Green,
        ShadowColor: MaterialColors.Red,
        SurfaceTintColor: MaterialColors.Purple,
        Elevation: 6.0,
        Margin: EdgeInsets.All(7.0),
        Shape: new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(5.0))));

    private static ThemeData GetThemeData() => new ThemeData(cardColor: MaterialColors.Pink);

    private static Material.Material GetCardMaterial(FrameworkDartTester tester) => tester
        .Widget<Material.Material>(Find.Descendant(
        of: Find.ByType<Card>(),
        matching: Find.ByType<Material.Material>()));

    private static Padding GetCardPadding(FrameworkDartTester tester) =>
        tester.Widget<Padding>(Find.Descendant(of: Find.ByType<Card>(), matching: Find.ByType<Padding>()));

    [Fact(DisplayName = "CardThemeData copyWith, ==, hashCode basics")]
    public void CardThemeDataCopyWithHashCodeBasics()
    {
        Assert.Equal(new CardThemeData().CopyWith(), new CardThemeData());
        Assert.Equal(new CardThemeData().CopyWith().GetHashCode(), new CardThemeData().GetHashCode());
    }

    [Fact(DisplayName = "CardThemeData lerp special cases")]
    public void CardThemeDataLerpSpecialCases()
    {
        Assert.Equal(new CardThemeData(), CardThemeData.Lerp(null, null, 0));
        var theme = new CardThemeData();
        Assert.Same(theme, CardThemeData.Lerp(theme, theme, 0.5));
    }

    [Fact(DisplayName = "CardThemeData defaults")]
    public void CardThemeDataDefaults()
    {
        var cardThemeData = new CardThemeData();

        Assert.Null(cardThemeData.ClipBehavior);
        Assert.Null(cardThemeData.Color);
        Assert.Null(cardThemeData.Elevation);
        Assert.Null(cardThemeData.Margin);
        Assert.Null(cardThemeData.ShadowColor);
        Assert.Null(cardThemeData.Shape);
        Assert.Null(cardThemeData.SurfaceTintColor);

        var cardTheme = new CardTheme(data: new CardThemeData(), child: new SizedBox());
        Assert.Null(cardTheme.ClipBehavior);
        Assert.Null(cardTheme.Color);
        Assert.Null(cardTheme.Elevation);
        Assert.Null(cardTheme.Margin);
        Assert.Null(cardTheme.ShadowColor);
        Assert.Null(cardTheme.Shape);
        Assert.Null(cardTheme.SurfaceTintColor);
    }

    [DebugOnlyFact(DisplayName = "Default CardThemeData debugFillProperties")]
    public void DefaultCardThemeDataDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new CardThemeData().DebugFillProperties(builder);

        List<string> description = DescriptionOf(builder);

        Assert.Empty(description);
    }

    [DebugOnlyFact(DisplayName = "CardThemeData implements debugFillProperties")]
    public void CardThemeDataImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new CardThemeData(
            ClipBehavior: Clip.AntiAlias,
            Color: MaterialColors.Amber,
            Elevation: 10.5,
            Margin: EdgeInsets.All(20.5),
            ShadowColor: MaterialColors.Green,
            SurfaceTintColor: MaterialColors.Purple,
            Shape: new BeveledRectangleBorder(
                borderRadius: BorderRadius.All(Radius.Circular(20.5)))).DebugFillProperties(
            builder);

        List<string> description = DescriptionOf(builder);

        Assert.Equal("clipBehavior: Clip.antiAlias", description[0]);
        Assert.Equal($"color: MaterialColor(primary value: {new Color(0xffffc107)})", description[1]);
        Assert.Equal($"shadowColor: MaterialColor(primary value: {new Color(0xff4caf50)})", description[2]);
        Assert.Equal($"surfaceTintColor: MaterialColor(primary value: {new Color(0xff9c27b0)})", description[3]);
        Assert.Equal("elevation: 10.5", description[4]);
        Assert.Equal("margin: EdgeInsets.all(20.5)", description[5]);
        Assert.Equal(
            "shape: BeveledRectangleBorder(BorderSide(width: 0.0, style: none), BorderRadius.circular(20.5))",
            description[6]);
    }

    [Fact(DisplayName = "Material3 - Passing no CardTheme returns defaults")]
    public void Material3PassingNoCardThemeReturnsDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        tester.PumpWidget(new MaterialApp(theme: theme, home: new Scaffold(body: new Card())));

        Padding padding = GetCardPadding(tester);
        Material.Material material = GetCardMaterial(tester);

        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(theme.ColorScheme.SurfaceContainerLow, material.Color);
        Assert.Equal(theme.ColorScheme.Shadow, material.ShadowColor);
        Assert.Equal(MaterialColors.Transparent, material.SurfaceTintColor); // Default primary color
        Assert.Equal(1.0, material.Elevation);
        Assert.Equal(EdgeInsets.All(4.0), padding.Insets);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(12.0))),
            material.Shape);
    }

    [Fact(DisplayName = "Card uses values from CardTheme")]
    public void CardUsesValuesFromCardTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        CardThemeData cardTheme = GetCardTheme();

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(cardTheme: cardTheme),
            home: new Scaffold(body: new Card())));

        Padding padding = GetCardPadding(tester);
        Material.Material material = GetCardMaterial(tester);

        Assert.Equal(cardTheme.ClipBehavior, material.ClipBehavior);
        Assert.Equal(cardTheme.Color, material.Color);
        Assert.Equal(cardTheme.ShadowColor, material.ShadowColor);
        Assert.Equal(cardTheme.SurfaceTintColor, material.SurfaceTintColor);
        Assert.Equal(cardTheme.Elevation, material.Elevation);
        Assert.Equal(cardTheme.Margin, padding.Insets);
        Assert.Equal(cardTheme.Shape, material.Shape);
    }

    [Fact(DisplayName = "Card widget properties take priority over theme")]
    public void CardWidgetPropertiesTakePriorityOverTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        Clip clip = Clip.HardEdge;
        Color color = MaterialColors.Orange;
        Color shadowColor = MaterialColors.Pink;
        const double elevation = 7.0;
        var margin = EdgeInsets.All(3.0);
        ShapeBorder shape = new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(9.0)));

        tester.PumpWidget(new MaterialApp(
            theme: GetThemeData() with { CardTheme = GetCardTheme() },
            home: new Scaffold(
                body: new Card(
                    clipBehavior: clip,
                    color: color,
                    shadowColor: shadowColor,
                    elevation: elevation,
                    margin: margin,
                    shape: shape))));

        Padding padding = GetCardPadding(tester);
        Material.Material material = GetCardMaterial(tester);

        Assert.Equal(clip, material.ClipBehavior);
        Assert.Equal(color, material.Color);
        Assert.Equal(shadowColor, material.ShadowColor);
        Assert.Equal(elevation, material.Elevation);
        Assert.Equal(margin, padding.Insets);
        Assert.Equal(shape, material.Shape);
    }

    [Fact(DisplayName = "CardTheme properties take priority over ThemeData properties")]
    public void CardThemePropertiesTakePriorityOverThemeDataProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        CardThemeData cardTheme = GetCardTheme();
        ThemeData themeData = GetThemeData() with { CardTheme = cardTheme };

        tester.PumpWidget(new MaterialApp(theme: themeData, home: new Scaffold(body: new Card())));

        Material.Material material = GetCardMaterial(tester);
        Assert.Equal(cardTheme.Color, material.Color);
    }

    [Fact(DisplayName = "Material3 - ThemeData properties are used when no CardTheme is set")]
    public void Material3ThemeDataPropertiesAreUsedWhenNoCardThemeIsSet()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();

        tester.PumpWidget(new MaterialApp(theme: themeData, home: new Scaffold(body: new Card())));

        Material.Material material = GetCardMaterial(tester);
        Assert.Equal(themeData.ColorScheme.SurfaceContainerLow, material.Color);
    }

    [Fact(DisplayName = "Card properties are taken over the theme values")]
    public void CardPropertiesAreTakenOverTheThemeValues()
    {
        using FrameworkDartTester tester = CreateTester();
        Clip themeClipBehavior = Clip.AntiAlias;
        Color themeColor = MaterialColors.Red;
        Color themeShadowColor = MaterialColors.Orange;
        const double themeElevation = 10.0;
        var themeMargin = EdgeInsets.All(12.0);
        ShapeBorder themeShape = new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(15.0)));

        Clip clipBehavior = Clip.HardEdge;
        Color color = MaterialColors.Yellow;
        Color shadowColor = MaterialColors.Green;
        const double elevation = 20.0;
        var margin = EdgeInsets.All(18.0);
        ShapeBorder shape = new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(25.0)));

        var themeData = new ThemeData(
            cardTheme: new CardThemeData(
                ClipBehavior: themeClipBehavior,
                Color: themeColor,
                ShadowColor: themeShadowColor,
                Elevation: themeElevation,
                Margin: themeMargin,
                Shape: themeShape));

        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(
                body: new Card(
                    clipBehavior: clipBehavior,
                    color: color,
                    shadowColor: shadowColor,
                    elevation: elevation,
                    margin: margin,
                    shape: shape,
                    child: new SizedBox(width: 200, height: 200)))));

        Padding cardMargin = GetCardPadding(tester);
        Material.Material material = GetCardMaterial(tester);

        Assert.Equal(clipBehavior, material.ClipBehavior);
        Assert.Equal(color, material.Color);
        Assert.Equal(shadowColor, material.ShadowColor);
        Assert.Equal(elevation, material.Elevation);
        Assert.Equal(shape, material.Shape);
        Assert.Equal(margin, cardMargin.Insets);
    }

    [Fact(DisplayName = "Local CardTheme can override global CardTheme")]
    public void LocalCardThemeCanOverrideGlobalCardTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        Clip globalClipBehavior = Clip.AntiAlias;
        Color globalColor = MaterialColors.Red;
        Color globalShadowColor = MaterialColors.Orange;
        const double globalElevation = 10.0;
        var globalMargin = EdgeInsets.All(12.0);
        ShapeBorder globalShape = new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(15.0)));

        Clip localClipBehavior = Clip.HardEdge;
        Color localColor = MaterialColors.Yellow;
        Color localShadowColor = MaterialColors.Green;
        const double localElevation = 20.0;
        var localMargin = EdgeInsets.All(18.0);
        ShapeBorder localShape = new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(25.0)));

        var themeData = new ThemeData(
            cardTheme: new CardThemeData(
                ClipBehavior: globalClipBehavior,
                Color: globalColor,
                ShadowColor: globalShadowColor,
                Elevation: globalElevation,
                Margin: globalMargin,
                Shape: globalShape));
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(
                body: new CardTheme(
                    data: new CardThemeData(
                        ClipBehavior: localClipBehavior,
                        Color: localColor,
                        ShadowColor: localShadowColor,
                        Elevation: localElevation,
                        Margin: localMargin,
                        Shape: localShape),
                    child: new Card(child: new SizedBox(width: 200, height: 200))))));

        Padding cardMargin = GetCardPadding(tester);
        Material.Material material = GetCardMaterial(tester);

        Assert.Equal(localClipBehavior, material.ClipBehavior);
        Assert.Equal(localColor, material.Color);
        Assert.Equal(localShadowColor, material.ShadowColor);
        Assert.Equal(localElevation, material.Elevation);
        Assert.Equal(localShape, material.Shape);
        Assert.Equal(localMargin, cardMargin.Insets);
    }

    // These tests are only relevant for Material 2. Once Material 2
    // support is deprecated and the APIs are removed, these tests
    // can be deleted.
    [Fact(DisplayName = "Material 2 Material2 - ThemeData properties are used when no CardTheme is set")]
    public void Material2Material2ThemeDataPropertiesAreUsedWhenNoCardThemeIsSet()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData(useMaterial3: false);

        tester.PumpWidget(new MaterialApp(theme: themeData, home: new Scaffold(body: new Card())));

        Material.Material material = GetCardMaterial(tester);
        Assert.Equal(themeData.CardColor, material.Color);
    }

    [Fact(DisplayName = "Material 2 Material2 - Passing no CardTheme returns defaults")]
    public void Material2Material2PassingNoCardThemeReturnsDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(body: new Card())));

        Padding padding = GetCardPadding(tester);
        Material.Material material = GetCardMaterial(tester);

        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(MaterialColors.White, material.Color);
        Assert.Equal(MaterialColors.Black, material.ShadowColor);
        Assert.Null(material.SurfaceTintColor);
        Assert.Equal(1.0, material.Elevation);
        Assert.Equal(EdgeInsets.All(4.0), padding.Insets);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(4.0))),
            material.Shape);
    }
}
