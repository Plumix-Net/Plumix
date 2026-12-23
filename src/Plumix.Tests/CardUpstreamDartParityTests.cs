using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.SemanticsMatchers;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/card_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class CardUpstreamDartParityTests : UpstreamDartTestBase
{
    private static Material.Material GetCardMaterial(FrameworkDartTester tester) => tester
        .Widget<Material.Material>(Find.Descendant(
        of: Find.ByType<Card>(),
        matching: Find.ByType<Material.Material>()));

    private static Padding GetCardPadding(FrameworkDartTester tester) =>
        tester.Widget<Padding>(Find.Descendant(of: Find.ByType<Card>(), matching: Find.ByType<Padding>()));

    [Fact(DisplayName = "Material3 - Card defaults (Elevated card)")]
    public void Material3CardDefaultsElevatedCard()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        ColorScheme colors = theme.ColorScheme;
        tester.PumpWidget(new MaterialApp(theme: theme, home: new Scaffold(body: new Card())));

        Padding padding = GetCardPadding(tester);
        Material.Material material = GetCardMaterial(tester);

        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(1.0, material.Elevation);
        Assert.Equal(EdgeInsets.All(4.0), padding.Insets);
        Assert.Equal(colors.SurfaceContainerLow, material.Color);
        Assert.Equal(colors.Shadow, material.ShadowColor);
        // Don't use surface tint. Toned surface container is used instead.
        Assert.Equal(MaterialColors.Transparent, material.SurfaceTintColor);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(12.0))),
            material.Shape);
    }

    [Fact(DisplayName = "Material3 - Card.filled defaults")]
    public void Material3CardFilledDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        ColorScheme colors = theme.ColorScheme;
        tester.PumpWidget(new MaterialApp(theme: theme, home: new Scaffold(body: Card.Filled())));

        Padding padding = GetCardPadding(tester);
        Material.Material material = GetCardMaterial(tester);

        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(EdgeInsets.All(4.0), padding.Insets);
        Assert.Equal(colors.SurfaceContainerHighest, material.Color);
        Assert.Equal(colors.Shadow, material.ShadowColor);
        Assert.Equal(MaterialColors.Transparent, material.SurfaceTintColor);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(12.0))),
            material.Shape);
    }

    [Fact(DisplayName = "Material3 - Card.outlined defaults")]
    public void Material3CardOutlinedDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        ColorScheme colors = theme.ColorScheme;
        tester.PumpWidget(new MaterialApp(theme: theme, home: new Scaffold(body: Card.Outlined())));

        Padding padding = GetCardPadding(tester);
        Material.Material material = GetCardMaterial(tester);

        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(EdgeInsets.All(4.0), padding.Insets);
        Assert.Equal(colors.Surface, material.Color);
        Assert.Equal(colors.Shadow, material.ShadowColor);
        Assert.Equal(MaterialColors.Transparent, material.SurfaceTintColor);
        Assert.Equal(
            new RoundedRectangleBorder(
                side: new BorderSide(color: colors.OutlineVariant),
                borderRadius: BorderRadius.All(Radius.Circular(12.0))),
            material.Shape);
    }

    [Fact(DisplayName = "Card can take semantic text from multiple children")]
    public void CardCanTakeSemanticTextFromMultipleChildren()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Material.Material(
                child: new Center(
                    child: new Card(
                        semanticContainer: false,
                        child: new Column(
                            children: [
                                new Text("I am text!"),
                                new Text("Moar text!!1"),
                                new ElevatedButton(onPressed: () => { }, child: new Text("Button")),
                            ]))))));

        ExpectSemantics(
            tester.GetSemantics(Find.Text("I am text!")),
            MatchesSemantics(label: "I am text!", textDirection: TextDirection.Ltr));
        ExpectSemantics(
            tester.GetSemantics(Find.Text("Moar text!!1")),
            MatchesSemantics(label: "Moar text!!1", textDirection: TextDirection.Ltr));
        ExpectSemantics(
            tester.GetSemantics(Find.WidgetWithText<ElevatedButton>("Button")),
            MatchesSemantics(
                label: "Button",
                textDirection: TextDirection.Ltr,
                hasTapAction: true,
                hasFocusAction: true,
                hasEnabledState: true,
                isButton: true,
                isEnabled: true,
                isFocusable: true));
    }

    [Fact(DisplayName = "Card merges children when it is a semanticContainer")]
    public void CardMergesChildrenWhenItIsASemanticContainer()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Material.Material(
                child: new Center(
                    child: new Card(
                        child: new Column(children: [new Text("First child"), new Text("Second child")]))))));

        ExpectSemantics(
            tester.GetSemantics(Find.ByType<Card>()),
            MatchesSemantics(label: "First child\nSecond child", textDirection: TextDirection.Ltr));
    }

    [Fact(DisplayName = "Card margin")]
    public void CardMargin()
    {
        using FrameworkDartTester tester = CreateTester();
        Key contentsKey = new ValueKey<string>("contents");

        tester.PumpWidget(new Container(
            alignment: Alignment.TopLeft,
            child: new Card(
                child: new Container(
                    key: contentsKey,
                    color: new Color(0xFF00FF00),
                    width: 100.0,
                    height: 100.0))));

        // Default margin is 4
        Assert.Equal(Offset.Zero, tester.GetTopLeft(Find.ByType<Card>()));
        Assert.Equal(new Size(108.0, 108.0), tester.GetSize(Find.ByType<Card>()));

        Assert.Equal(new Offset(4.0, 4.0), tester.GetTopLeft(Find.ByKey(contentsKey)));
        Assert.Equal(new Size(100.0, 100.0), tester.GetSize(Find.ByKey(contentsKey)));

        tester.PumpWidget(new Container(
            alignment: Alignment.TopLeft,
            child: new Card(
                margin: EdgeInsets.Zero,
                child: new Container(
                    key: contentsKey,
                    color: new Color(0xFF00FF00),
                    width: 100.0,
                    height: 100.0))));

        // Specified margin is zero
        Assert.Equal(Offset.Zero, tester.GetTopLeft(Find.ByType<Card>()));
        Assert.Equal(new Size(100.0, 100.0), tester.GetSize(Find.ByType<Card>()));

        Assert.Equal(Offset.Zero, tester.GetTopLeft(Find.ByKey(contentsKey)));
        Assert.Equal(new Size(100.0, 100.0), tester.GetSize(Find.ByKey(contentsKey)));
    }

    [Fact(DisplayName = "Card clipBehavior property passes through to the Material")]
    public void CardClipBehaviorPropertyPassesThroughToTheMaterial()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Card());
        Assert.Equal(Clip.None, tester.Widget<Material.Material>(Find.ByType<Material.Material>()).ClipBehavior);

        tester.PumpWidget(new Card(clipBehavior: Clip.AntiAlias));
        Assert.Equal(
            Clip.AntiAlias,
            tester.Widget<Material.Material>(Find.ByType<Material.Material>()).ClipBehavior);
    }

    [Fact(DisplayName = "Card clipBehavior property defers to theme when null")]
    public void CardClipBehaviorPropertyDefersToThemeWhenNull()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Builder(builder: context =>
        {
            ThemeData themeData = Theme.Of(context);
            return new Theme(
                data: themeData with
                {
                    CardTheme = themeData.CardTheme.CopyWith(clipBehavior: Clip.AntiAliasWithSaveLayer),
                },
                child: new Card());
        }));
        Assert.Equal(
            Clip.AntiAliasWithSaveLayer,
            tester.Widget<Material.Material>(Find.ByType<Material.Material>()).ClipBehavior);
    }

    [Fact(DisplayName = "Card shadowColor")]
    public void CardShadowColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Material.Material GetCardMaterial(FrameworkDartTester tester) =>
            tester.Widget<Material.Material>(Find.Descendant(
                of: Find.ByType<Card>(),
                matching: Find.ByType<Material.Material>()));

        Card GetCard(FrameworkDartTester tester) => tester.Widget<Card>(Find.ByType<Card>());

        tester.PumpWidget(new Card());

        Assert.Null(GetCard(tester).ShadowColor);
        Assert.Equal(new Color(0xFF000000), GetCardMaterial(tester).ShadowColor);

        tester.PumpWidget(new Card(shadowColor: MaterialColors.Red));

        Assert.Equal(GetCard(tester).ShadowColor, GetCardMaterial(tester).ShadowColor);
        Assert.Equal(MaterialColors.Red, GetCardMaterial(tester).ShadowColor);
    }

    [Fact(DisplayName = "Card renders at zero size")]
    public void CardRendersAtZeroSize()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Center(child: SizedBox.Shrink(child: new Scaffold(body: new Card(child: new Text("X")))))));
        Finder xText = Find.Text("X");
        Assert.True(tester.GetSize(xText).IsEmpty);
    }
}
