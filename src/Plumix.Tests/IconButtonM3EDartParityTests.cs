// Dart parity sources:
// material_ui/lib/src/icon_button.dart
// material_ui/lib/src/icon_button_theme.dart
// Ports the Material 3 Expressive tests of icon_button_test.dart and icon_button_theme_test.dart.

using Plumix.Foundation;
using Plumix.Material;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using MaterialWidget = Plumix.Material.Material;

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class IconButtonM3EDartParityTests : IDisposable
{
    private static readonly ValueKey<string> ButtonKey = new("button");

    // A square icon button uses a RoundedRectangleBorder in Material 3 Expressive. Material 3 ignores
    // ShapeVariant and uses a StadiumBorder.
    private static IconButton SquareButton => new(
        key: ButtonKey,
        onPressed: OnPressed,
        style: new ButtonStyle(ShapeVariant: ButtonShapeVariant.Square),
        icon: new Icon(Icons.Add));

    private static ButtonStyle CustomStyle =>
        new(ForegroundColor: WidgetStateProperty<Color?>.All(new Color(0xffff0000)));

    public IconButtonM3EDartParityTests()
    {
        FocusManager.Instance.ResetForTests();
    }

    public void Dispose()
    {
        FocusManager.Instance.ResetForTests();
    }

    // Flutter: "default size is small (40x40)"
    [Fact]
    public void Size_DefaultIsSmall()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildM3EApp(new IconButton(onPressed: OnPressed, icon: new Icon(Icons.Add))));

        // The minimum size is 40x40, but the tap target padding brings the button to 48x48.
        AssertSizes(tester, material: 40.0, button: 48.0);
    }

    // Flutter: "xSmall size renders at 32dp minimum with 48dp tap target"
    [Fact]
    public void Size_XSmallRendersAt32DpWith48DpTapTarget()
    {
        using var tester = new FrameworkDartTester();
        int pressCount = 0;
        tester.PumpWidget(BuildM3EApp(new IconButton(
            onPressed: () => pressCount += 1,
            icon: new Icon(Icons.Add),
            style: new ButtonStyle(SizeVariant: ButtonSizeVariant.XSmall))));

        AssertSizes(tester, material: 32.0, button: 48.0);

        Offset center = tester.GetCenter(Find.ByType<IconButton>());
        Offset[] offsets = [new(23.0, 0.0), new(-23.0, 0.0), new(0.0, 23.0), new(0.0, -23.0)];
        foreach (Offset offset in offsets)
        {
            tester.TapAt(center + offset);
            tester.Pump();
        }

        Assert.Equal(4, pressCount);
    }

    // Flutter: "styleFrom sets the size variant"
    [Fact]
    public void Size_StyleFromSetsTheSizeVariant()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildM3EApp(new IconButton(
            onPressed: OnPressed,
            icon: new Icon(Icons.Add),
            style: IconButton.StyleFrom(sizeVariant: ButtonSizeVariant.Medium))));

        AssertSizes(tester, material: 56.0, button: 56.0);
    }

    // Flutter: "medium size renders at 56dp minimum", "large size renders at 96dp minimum",
    // "xLarge size renders at 136dp minimum"
    [Theory]
    [InlineData(ButtonSizeVariant.Medium, 56.0)]
    [InlineData(ButtonSizeVariant.Large, 96.0)]
    [InlineData(ButtonSizeVariant.XLarge, 136.0)]
    public void Size_RendersAtTheMinimumOfTheVariant(ButtonSizeVariant size, double expected)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildM3EApp(new IconButton(
            onPressed: OnPressed,
            icon: new Icon(Icons.Add),
            style: new ButtonStyle(SizeVariant: size))));

        AssertSizes(tester, material: expected, button: expected);
    }

    // Flutter: "small IconButton supports narrow, standard, and wide widths"
    [Fact]
    public void Width_SmallSupportsNarrowStandardAndWide()
    {
        using var tester = new FrameworkDartTester();
        Size MaterialSizeFor(IconButtonWidthVariant width)
        {
            tester.PumpWidget(BuildM3EApp(new IconButton(
                onPressed: OnPressed,
                icon: new Icon(Icons.Add),
                style: new ButtonStyle(IconButtonWidth: width))));
            return tester.GetSize(MaterialFinder());
        }

        Assert.Equal(new Size(32.0, 40.0), MaterialSizeFor(IconButtonWidthVariant.Narrow));
        Assert.Equal(new Size(40.0, 40.0), MaterialSizeFor(IconButtonWidthVariant.Standard));
        Assert.Equal(new Size(52.0, 40.0), MaterialSizeFor(IconButtonWidthVariant.Wide));
        // kThemeChangeDuration.
        Assert.Equal(TimeSpan.FromMilliseconds(200), MaterialOf(tester).AnimationDuration);
    }

    // Flutter: "IconButtonThemeData style width sets default width"
    [Fact]
    public void Width_ThemeStyleSetsTheDefaultWidth()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildM3EApp(
            new IconButton(onPressed: OnPressed, icon: new Icon(Icons.Add)),
            M3ETheme(new ButtonStyle(IconButtonWidth: IconButtonWidthVariant.Wide))));

        Assert.Equal(new Size(52.0, 40.0), tester.GetSize(MaterialFinder()));
    }

    // Flutter: "default shape resolves M3E token shapes by state"
    [Fact]
    public void Shape_DefaultResolvesTokenShapesByState()
    {
        using var tester = new FrameworkDartTester();
        using var statesController = new WidgetStatesController();
        tester.PumpWidget(BuildM3EApp(new IconButton(
            statesController: statesController,
            isSelected: true,
            onPressed: OnPressed,
            icon: new Icon(Icons.Add))));
        Assert.Equal(Rounded(12.0), MaterialOf(tester).Shape);

        statesController.Update(WidgetState.Pressed, true);
        tester.PumpAndSettle();
        Assert.Equal(Rounded(8.0), MaterialOf(tester).Shape);
    }

    // Flutter: "square shape resolves M3E token shapes by state"
    [Fact]
    public void Shape_SquareResolvesTokenShapesByState()
    {
        using var tester = new FrameworkDartTester();
        using var statesController = new WidgetStatesController();
        void PumpButton(bool isSelected) => tester.PumpWidget(BuildM3EApp(new IconButton(
            statesController: statesController,
            isSelected: isSelected,
            onPressed: OnPressed,
            icon: new Icon(Icons.Add),
            style: new ButtonStyle(
                SizeVariant: ButtonSizeVariant.Medium,
                ShapeVariant: ButtonShapeVariant.Square))));

        PumpButton(false);
        Assert.Equal(Rounded(16.0), MaterialOf(tester).Shape);

        statesController.Update(WidgetState.Pressed, true);
        tester.PumpAndSettle();
        Assert.Equal(Rounded(12.0), MaterialOf(tester).Shape);

        statesController.Update(WidgetState.Pressed, false);
        PumpButton(true);
        tester.PumpAndSettle();
        Assert.Equal(new StadiumBorder(), MaterialOf(tester).Shape);
    }

    // Flutter: "ButtonStyle.shape remains the stateful shape override API"
    [Fact]
    public void Shape_ButtonStyleShapeRemainsTheOverride()
    {
        using var tester = new FrameworkDartTester();
        using var statesController = new WidgetStatesController();
        tester.PumpWidget(BuildM3EApp(new IconButton(
            statesController: statesController,
            onPressed: OnPressed,
            icon: new Icon(Icons.Add),
            style: new ButtonStyle(Shape: WidgetStateProperty<OutlinedBorder?>.ResolveWith(states =>
                states.Contains(WidgetState.Pressed) ? Rounded(4.0) : new StadiumBorder())))));
        Assert.Equal(new StadiumBorder(), MaterialOf(tester).Shape);

        statesController.Update(WidgetState.Pressed, true);
        tester.PumpAndSettle();
        Assert.Equal(Rounded(4.0), MaterialOf(tester).Shape);
    }

    // Flutter: "standard variant has transparent background"
    [Fact]
    public void Variant_StandardHasATransparentBackground()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildM3EApp(new IconButton(onPressed: OnPressed, icon: new Icon(Icons.Add))));

        Assert.Equal(MaterialColors.Transparent, MaterialOf(tester).Color);
        Assert.Equal(new StadiumBorder(), MaterialOf(tester).Shape);
    }

    // Flutter: "filled variant resolves default container color"
    [Fact]
    public void Variant_FilledResolvesTheDefaultContainerColor()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildM3EApp(IconButton.Filled(onPressed: OnPressed, icon: new Icon(Icons.Add))));

        Assert.Equal(ColorSchemeOf(tester).Primary, MaterialOf(tester).Color);
        Assert.Equal(new StadiumBorder(), MaterialOf(tester).Shape);
    }

    // Flutter: "filledTonal variant resolves default container color"
    [Fact]
    public void Variant_FilledTonalResolvesTheDefaultContainerColor()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildM3EApp(IconButton.FilledTonal(onPressed: OnPressed, icon: new Icon(Icons.Add))));

        Assert.Equal(ColorSchemeOf(tester).SecondaryContainer, MaterialOf(tester).Color);
        Assert.Equal(new StadiumBorder(), MaterialOf(tester).Shape);
    }

    // Flutter: "outlined variant resolves default side and transparent background"
    [Fact]
    public void Variant_OutlinedResolvesTheDefaultSideAndATransparentBackground()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildM3EApp(IconButton.Outlined(onPressed: OnPressed, icon: new Icon(Icons.Add))));

        StadiumBorder shape = Assert.IsType<StadiumBorder>(MaterialOf(tester).Shape);
        Assert.Equal(MaterialColors.Transparent, MaterialOf(tester).Color);
        Assert.Equal(new BorderSide(ColorSchemeOf(tester).OutlineVariant), shape.Side);
    }

    // Flutter: "filled variant with style size", "outlined variant with style size"
    [Fact]
    public void Variant_FilledAndOutlinedFollowTheStyleSize()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildM3EApp(IconButton.Filled(
            onPressed: OnPressed,
            icon: new Icon(Icons.Add),
            style: new ButtonStyle(SizeVariant: ButtonSizeVariant.Large))));
        AssertSizes(tester, material: 96.0, button: 96.0);

        tester.PumpWidget(BuildM3EApp(IconButton.Outlined(
            onPressed: OnPressed,
            icon: new Icon(Icons.Add),
            style: new ButtonStyle(SizeVariant: ButtonSizeVariant.Medium))));
        tester.PumpAndSettle();
        AssertSizes(tester, material: 56.0, button: 56.0);
    }

    // Flutter: "IconButtonThemeData style size sets default size"
    [Fact]
    public void Theme_StyleSizeSetsTheDefaultSize()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildM3EApp(
            new IconButton(onPressed: OnPressed, icon: new Icon(Icons.Add)),
            M3ETheme(new ButtonStyle(SizeVariant: ButtonSizeVariant.Large))));

        AssertSizes(tester, material: 96.0, button: 96.0);
    }

    // Flutter: "widget size overrides theme size"
    [Fact]
    public void Theme_WidgetSizeOverridesTheThemeSize()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildM3EApp(
            new IconButton(
                onPressed: OnPressed,
                icon: new Icon(Icons.Add),
                style: new ButtonStyle(SizeVariant: ButtonSizeVariant.XSmall)),
            M3ETheme(new ButtonStyle(SizeVariant: ButtonSizeVariant.Large))));

        AssertSizes(tester, material: 32.0, button: 48.0);
    }

    // Flutter: "IconButtonTheme wrapping sets size"
    [Fact]
    public void Theme_IconButtonThemeSetsTheSize()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildM3EApp(new IconButtonTheme(
            new IconButtonThemeData(
                new ButtonStyle(SizeVariant: ButtonSizeVariant.Medium),
                StyleVariant.Material3Expressive),
            new IconButton(onPressed: OnPressed, icon: new Icon(Icons.Add)))));

        AssertSizes(tester, material: 56.0, button: 56.0);
    }

    // Flutter: "isSelected shows selectedIcon", "isSelected false shows regular icon"
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Selection_IsSelectedPicksTheIcon(bool isSelected)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildM3EApp(FavoriteButton(isSelected)));

        Finds.OneWidget(Find.ByIcon(isSelected ? Icons.Favorite : Icons.FavoriteBorder));
        Finds.Nothing(Find.ByIcon(isSelected ? Icons.FavoriteBorder : Icons.Favorite));
    }

    // Flutter: "isSelected exposes selected semantics"
    [Fact]
    public void Selection_IsSelectedExposesSelectedSemantics()
    {
        using var tester = new FrameworkDartTester();
        using var semantics = new SemanticsTester(tester);
        tester.PumpWidget(BuildM3EApp(new IconButton(
            onPressed: OnPressed,
            isSelected: true,
            icon: new Icon(Icons.FavoriteBorder, semanticLabel: "favorite"),
            selectedIcon: new Icon(Icons.Favorite, semanticLabel: "favorite"))));

        SemanticsMatchers.ExpectSemantics(
            Find.ByType<IconButton>(),
            SemanticsMatchers.MatchesSemantics(
                hasTapAction: true,
                hasFocusAction: true,
                hasEnabledState: true,
                isButton: true,
                isEnabled: true,
                isFocusable: true,
                hasSelectedState: true,
                isSelected: true,
                label: "favorite"));
    }

    // Flutter: "external selected state does not affect non-toggleable visual state"
    [Fact]
    public void Selection_ExternalSelectedStateDoesNotAffectANonToggleableButton()
    {
        using var tester = new FrameworkDartTester();
        using var statesController = new WidgetStatesController();
        statesController.Update(WidgetState.Selected, true);
        tester.PumpWidget(BuildM3EApp(FavoriteButton(isSelected: null, statesController)));

        Assert.Equal(new StadiumBorder(), MaterialOf(tester).Shape);
        Finds.OneWidget(Find.ByIcon(Icons.FavoriteBorder));
        Finds.Nothing(Find.ByIcon(Icons.Favorite));
    }

    // Flutter: "isSelected updates selected widget state when toggled through null"
    [Fact]
    public void Selection_IsSelectedUpdatesTheStateWhenToggledThroughNull()
    {
        using var tester = new FrameworkDartTester();
        using var statesController = new WidgetStatesController();

        tester.PumpWidget(BuildM3EApp(FavoriteButton(isSelected: true, statesController)));
        Assert.Contains(WidgetState.Selected, statesController.Value);
        tester.PumpWidget(BuildM3EApp(FavoriteButton(isSelected: null, statesController)));
        Assert.DoesNotContain(WidgetState.Selected, statesController.Value);
        tester.PumpWidget(BuildM3EApp(FavoriteButton(isSelected: false, statesController)));
        Assert.DoesNotContain(WidgetState.Selected, statesController.Value);
        tester.PumpWidget(BuildM3EApp(FavoriteButton(isSelected: true, statesController)));
        Assert.Contains(WidgetState.Selected, statesController.Value);
    }

    // Flutter: "disabled button has reduced opacity colors"
    [Fact]
    public void Disabled_ButtonHasReducedOpacityColors()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildM3EApp(new IconButton(onPressed: null, icon: new Icon(Icons.Add))));

        Assert.Equal(MaterialColors.Transparent, MaterialOf(tester).Color);
        Assert.Equal(ColorSchemeOf(tester).OnSurface.WithValues(alpha: 0.38), IconColor(tester, Icons.Add));
    }

    // Flutter: "onLongPress without onPressed keeps button disabled"
    [Fact]
    public void Disabled_OnLongPressWithoutOnPressedKeepsTheButtonDisabled()
    {
        using var tester = new FrameworkDartTester(fakeGestureTimers: true);
        using var semantics = new SemanticsTester(tester);
        bool longPressed = false;
        tester.PumpWidget(BuildM3EApp(new IconButton(
            onPressed: null,
            onLongPress: () => longPressed = true,
            icon: new Icon(Icons.Add, semanticLabel: "add"))));

        SemanticsMatchers.ExpectSemantics(
            Find.ByType<IconButton>(),
            SemanticsMatchers.MatchesSemantics(hasEnabledState: true, isButton: true, label: "add"));

        tester.LongPress(Find.ByType<IconButton>());
        Assert.False(longPressed);
    }

    // Flutter: "disabled filled button has reduced background"
    [Fact]
    public void Disabled_FilledButtonHasAReducedBackground()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildM3EApp(IconButton.Filled(onPressed: null, icon: new Icon(Icons.Add))));

        Assert.Equal(ColorSchemeOf(tester).OnSurface.WithValues(alpha: 0.1), MaterialOf(tester).Color);
        Assert.Equal(ColorSchemeOf(tester).OnSurface.WithValues(alpha: 0.38), IconColor(tester, Icons.Add));
    }

    // Flutter: group "IconButtonThemeData" — "equality", "hashCode"
    [Fact]
    public void ThemeData_EqualityAndHashCodeIncludeTheStyleVariants()
    {
        IconButtonThemeData a = VariantData(
            ButtonSizeVariant.Small, IconButtonWidthVariant.Standard, ButtonShapeVariant.Round);
        IconButtonThemeData b = VariantData(
            ButtonSizeVariant.Small, IconButtonWidthVariant.Standard, ButtonShapeVariant.Round);
        IconButtonThemeData c = VariantData(
            ButtonSizeVariant.Large, IconButtonWidthVariant.Wide, ButtonShapeVariant.Square);

        Assert.Equal(b, a);
        Assert.NotEqual(c, a);
        Assert.Equal(b.GetHashCode(), a.GetHashCode());
    }

    // Flutter: group "IconButtonThemeData" — "lerp"
    [Fact]
    public void ThemeData_LerpSwitchesTheStyleVariantsAtTheMidpoint()
    {
        IconButtonThemeData a = VariantData(
            ButtonSizeVariant.Small, IconButtonWidthVariant.Narrow, ButtonShapeVariant.Round);
        IconButtonThemeData b = VariantData(
            ButtonSizeVariant.Large, IconButtonWidthVariant.Wide, ButtonShapeVariant.Square);

        Assert.Equal(ButtonSizeVariant.Small, IconButtonThemeData.Lerp(a, b, 0.0)?.Style?.SizeVariant);
        Assert.Equal(ButtonSizeVariant.Small, IconButtonThemeData.Lerp(a, b, 0.4)?.Style?.SizeVariant);
        Assert.Equal(ButtonSizeVariant.Large, IconButtonThemeData.Lerp(a, b, 0.5)?.Style?.SizeVariant);
        Assert.Equal(ButtonSizeVariant.Large, IconButtonThemeData.Lerp(a, b, 1.0)?.Style?.SizeVariant);
        Assert.Equal(IconButtonWidthVariant.Narrow, IconButtonThemeData.Lerp(a, b, 0.4)?.Style?.IconButtonWidth);
        Assert.Equal(IconButtonWidthVariant.Wide, IconButtonThemeData.Lerp(a, b, 0.5)?.Style?.IconButtonWidth);
        Assert.Equal(ButtonShapeVariant.Round, IconButtonThemeData.Lerp(a, b, 0.4)?.Style?.ShapeVariant);
        Assert.Equal(ButtonShapeVariant.Square, IconButtonThemeData.Lerp(a, b, 0.5)?.Style?.ShapeVariant);
    }

    // Flutter: "debugFillProperties includes size variant, width, and shape variant"
    [DebugOnlyFact]
    public void ThemeData_DebugFillPropertiesIncludesTheStyleVariants()
    {
        IconButtonThemeData data = VariantData(
            ButtonSizeVariant.Medium, IconButtonWidthVariant.Wide, ButtonShapeVariant.Square);
        var builder = new DiagnosticPropertiesBuilder();
        data.DebugFillProperties(builder);
        List<string> descriptions = builder.Properties
            .Where(node => !node.IsFiltered(DiagnosticLevel.Info))
            .Select(node => node.ToString()!)
            .ToList();

        Assert.Contains(descriptions, description => description.Contains("sizeVariant: medium"));
        Assert.Contains(descriptions, description => description.Contains("iconButtonWidth: wide"));
        Assert.Contains(descriptions, description => description.Contains("shapeVariant: square"));
    }

    // Flutter: "IconButtonThemeData supports Material 3 Expressive variant",
    // "IconButtonThemeData variant defaults to null"
    [Fact]
    public void ThemeData_VariantDefaultsToNull()
    {
        Assert.Null(new IconButtonThemeData().Variant);
        Assert.Equal(
            StyleVariant.Material3Expressive,
            new IconButtonThemeData(variant: StyleVariant.Material3Expressive).Variant);
    }

    // Flutter: "IconButton supports Material 3 Expressive style variants"
    [Fact]
    public void SupportsMaterial3ExpressiveStyleVariants()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: true),
            home: new Scaffold(body: new IconButtonTheme(
                new IconButtonThemeData(variant: StyleVariant.Material3Expressive),
                new IconButton(onPressed: null, icon: new Icon(Icons.AcUnit))))));

        Assert.Null(tester.TakeException());
    }

    // Flutter: "returns material3 when no theme specifies a variant"
    [Fact]
    public void VariantOf_ReturnsMaterial3WhenNoThemeSpecifiesAVariant() =>
        CheckVariant<StadiumBorder>(
            StyleVariant.Material3,
            theme: null,
            button => new IconButtonTheme(new IconButtonThemeData(CustomStyle), button));

    // Flutter: "returns the variant of ThemeData.iconButtonTheme"
    [Fact]
    public void VariantOf_ReturnsTheVariantOfThemeData() =>
        CheckVariant<RoundedRectangleBorder>(StyleVariant.Material3Expressive, M3ETheme(), button => button);

    // Flutter: "a nested IconButtonTheme without a variant inherits it from an IconButtonTheme"
    [Fact]
    public void VariantOf_NestedThemeInheritsTheVariantOfTheOuterTheme() =>
        CheckVariant<RoundedRectangleBorder>(
            StyleVariant.Material3Expressive,
            theme: null,
            button => new IconButtonTheme(
                new IconButtonThemeData(variant: StyleVariant.Material3Expressive),
                new IconButtonTheme(new IconButtonThemeData(CustomStyle), button)));

    // Flutter: "an IconButtonTheme without a variant inherits it from ThemeData.iconButtonTheme"
    [Fact]
    public void VariantOf_ThemeInheritsTheVariantOfThemeData() =>
        CheckVariant<RoundedRectangleBorder>(
            StyleVariant.Material3Expressive,
            M3ETheme(),
            button => new IconButtonTheme(new IconButtonThemeData(CustomStyle), button));

    // Flutter: "an explicit variant overrides the variant of the ancestors"
    [Fact]
    public void VariantOf_ExplicitVariantOverridesTheAncestors() =>
        CheckVariant<StadiumBorder>(
            StyleVariant.Material3,
            theme: null,
            button => new IconButtonTheme(
                new IconButtonThemeData(variant: StyleVariant.Material3Expressive),
                new IconButtonTheme(new IconButtonThemeData(CustomStyle, StyleVariant.Material3), button)));

    // Flutter: "an enclosing IconButtonTheme takes precedence over a closer Theme"
    [Fact]
    public void VariantOf_EnclosingThemeTakesPrecedenceOverACloserThemeData() =>
        CheckVariant<RoundedRectangleBorder>(
            StyleVariant.Material3Expressive,
            theme: null,
            button => new IconButtonTheme(
                new IconButtonThemeData(variant: StyleVariant.Material3Expressive),
                new Theme(
                    new ThemeData(iconButtonTheme: new IconButtonThemeData(variant: StyleVariant.Material3)),
                    button)));

    // Flutter: "IconButton is rebuilt when an IconButtonTheme above the closest one changes"
    [Fact]
    public void RebuildsWhenAThemeAboveTheClosestOneChanges()
    {
        using var tester = new FrameworkDartTester();
        using var variant = new ValueNotifier<StyleVariant?>(StyleVariant.Material3Expressive);
        tester.PumpWidget(new MaterialApp(home: new Center(child: new ValueListenableBuilder<StyleVariant?>(
            variant,
            // The child is one instance, so it is only rebuilt through its dependency on the outer theme.
            child: new IconButtonTheme(new IconButtonThemeData(CustomStyle), SquareButton),
            builder: (_, value, child) =>
                new IconButtonTheme(new IconButtonThemeData(variant: value), child!)))));
        Assert.IsType<RoundedRectangleBorder>(KeyedButtonShape(tester));

        variant.Value = StyleVariant.Material3;
        tester.PumpAndSettle();
        Assert.IsType<StadiumBorder>(KeyedButtonShape(tester));
    }

    // Flutter: "IconButton in a ListTile uses the inherited variant"
    [Fact]
    public void ListTile_UsesTheInheritedVariant()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            theme: M3ETheme(),
            home: new MaterialWidget(
                child: new ListTile(title: new Text("Title"), trailing: SquareButton))));

        Assert.IsType<RoundedRectangleBorder>(KeyedButtonShape(tester));
    }

    // Flutter: "IconButton in an InputDecorator suffix icon uses the inherited variant"
    [Fact]
    public void InputDecorator_SuffixIconUsesTheInheritedVariant()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            theme: M3ETheme(),
            home: new MaterialWidget(
                child: new TextField(decoration: new InputDecoration(suffixIcon: SquareButton)))));

        Assert.IsType<RoundedRectangleBorder>(KeyedButtonShape(tester));
    }

    // Flutter: "IconButton in an AppBar with a custom foregroundColor uses the inherited variant"
    [Fact]
    public void AppBar_WithACustomForegroundColorUsesTheInheritedVariant()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            theme: M3ETheme(),
            home: new Scaffold(appBar: new AppBar(
                foregroundColor: new Color(0xffff0000),
                actions: [SquareButton]))));

        Assert.IsType<RoundedRectangleBorder>(KeyedButtonShape(tester));
    }

    private static void OnPressed()
    {
    }

    private static ThemeData M3ETheme(ButtonStyle? style = null) => new(
        iconButtonTheme: new IconButtonThemeData(style, StyleVariant.Material3Expressive));

    private static Widget BuildM3EApp(Widget child, ThemeData? theme = null) => new MaterialApp(
        theme: theme ?? M3ETheme(),
        home: new Scaffold(body: new Center(child: child)));

    private static IconButton FavoriteButton(
        bool? isSelected,
        WidgetStatesController? statesController = null) => new(
        onPressed: OnPressed,
        isSelected: isSelected,
        statesController: statesController,
        icon: new Icon(Icons.FavoriteBorder),
        selectedIcon: new Icon(Icons.Favorite));

    private static IconButtonThemeData VariantData(
        ButtonSizeVariant size,
        IconButtonWidthVariant width,
        ButtonShapeVariant shape) =>
        new(new ButtonStyle(SizeVariant: size, IconButtonWidth: width, ShapeVariant: shape));

    private static Finder MaterialFinder() =>
        Find.Descendant(of: Find.ByType<IconButton>(), matching: Find.ByType<MaterialWidget>());

    private static MaterialWidget MaterialOf(FrameworkDartTester tester) =>
        tester.Widget<MaterialWidget>(MaterialFinder());

    private static ColorScheme ColorSchemeOf(FrameworkDartTester tester) =>
        Theme.Of(tester.Element(Find.ByType<IconButton>())).ColorScheme;

    private static Color? IconColor(FrameworkDartTester tester, IconData icon) =>
        IconTheme.Of(tester.Element(Find.ByIcon(icon))).Color;

    private static void AssertSizes(FrameworkDartTester tester, double material, double button)
    {
        Assert.Equal(new Size(material, material), tester.GetSize(MaterialFinder()));
        Assert.Equal(new Size(button, button), tester.GetSize(Find.ByType<IconButton>()));
    }

    private static RoundedRectangleBorder Rounded(double radius) =>
        new(borderRadius: BorderRadius.Circular(radius));

    private static ShapeBorder? KeyedButtonShape(FrameworkDartTester tester) => tester.Widget<MaterialWidget>(
        Find.Descendant(of: Find.ByKey(ButtonKey), matching: Find.ByType<MaterialWidget>())).Shape;

    private static void CheckVariant<TShape>(StyleVariant expected, ThemeData? theme, Func<Widget, Widget> wrap)
        where TShape : ShapeBorder
    {
        using var tester = new FrameworkDartTester();
        StyleVariant? variant = null;
        tester.PumpWidget(new MaterialApp(theme: theme, home: new Center(child: wrap(new Builder(context =>
        {
            variant = IconButtonTheme.VariantOf(context);
            return SquareButton;
        })))));

        Assert.Equal(expected, variant);
        Assert.IsType<TShape>(KeyedButtonShape(tester));
    }
}
