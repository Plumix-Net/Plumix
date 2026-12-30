// Dart parity sources:
// material_ui/lib/src/filled_button.dart
// material_ui/lib/src/filled_button_theme.dart
// Ports the Material 3 Expressive and isSelected tests of filled_button_test.dart and
// filled_button_theme_test.dart (material_ui 1.14.0).

using Plumix.Foundation;
using Plumix.Material;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using MaterialWidget = Plumix.Material.Material;

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class FilledButtonM3EDartParityTests : IDisposable
{
    private static readonly ValueKey<string> ButtonKey = new("button");

    // A square filled button uses a RoundedRectangleBorder in Material 3 Expressive. Material 3 ignores ShapeVariant
    // and uses a StadiumBorder.
    private static FilledButton SquareButton => new(
        key: ButtonKey,
        onPressed: OnPressed,
        style: new ButtonStyle(ShapeVariant: ButtonShapeVariant.Square),
        child: new Text("Button"));

    private static ButtonStyle CustomStyle =>
        new(ForegroundColor: WidgetStateProperty<Color?>.All(new Color(0xffff0000)));

    private static IReadOnlySet<WidgetState> Disabled => States(WidgetState.Disabled);

    private static IReadOnlySet<WidgetState> Hovered => States(WidgetState.Hovered);

    private static IReadOnlySet<WidgetState> Focused => States(WidgetState.Focused);

    private static IReadOnlySet<WidgetState> Pressed => States(WidgetState.Pressed);

    private static IReadOnlySet<WidgetState> Selected => States(WidgetState.Selected);

    public FilledButtonM3EDartParityTests()
    {
        FocusManager.Instance.ResetForTests();
    }

    public void Dispose()
    {
        FocusManager.Instance.ResetForTests();
    }

    // Flutter: "M3E FilledButton resolves selected and unselected colors"
    [Fact]
    public void ResolvesSelectedAndUnselectedColors()
    {
        using var tester = new FrameworkDartTester();
        Color? BackgroundColor(bool tonal, bool isSelected)
        {
            tester.PumpWidget(Expressive(ButtonOf(tonal, isSelected: isSelected)));
            return tester.Widget<MaterialWidget>(ButtonMaterial()).Color;
        }

        ColorScheme colors = M3ETheme().ColorScheme;
        Assert.Equal(colors.SurfaceContainer, BackgroundColor(tonal: false, isSelected: false));
        Assert.Equal(colors.Primary, BackgroundColor(tonal: false, isSelected: true));
        Assert.Equal(colors.SecondaryContainer, BackgroundColor(tonal: true, isSelected: false));
        Assert.Equal(colors.Secondary, BackgroundColor(tonal: true, isSelected: true));
    }

    // Flutter: "M3E FilledButton keeps size-specific padding when text scales"
    [Theory]
    [InlineData(1.0, false, false)]
    [InlineData(1.0, false, true)]
    [InlineData(1.0, true, false)]
    [InlineData(1.0, true, true)]
    [InlineData(2.0, false, false)]
    [InlineData(2.0, false, true)]
    [InlineData(2.0, true, false)]
    [InlineData(2.0, true, true)]
    [InlineData(3.0, false, false)]
    [InlineData(3.0, false, true)]
    [InlineData(3.0, true, false)]
    [InlineData(3.0, true, true)]
    public void KeepsSizeSpecificPaddingWhenTextScales(double textScaleFactor, bool withIcon, bool tonal)
    {
        using var tester = new FrameworkDartTester();
        var style = new ButtonStyle(SizeVariant: ButtonSizeVariant.Medium);
        tester.PumpWidget(new MaterialApp(
            theme: M3ETheme(),
            home: new Builder(_ => MediaQuery.WithClampedTextScaling(
                minScaleFactor: textScaleFactor,
                maxScaleFactor: textScaleFactor,
                child: new Center(child: withIcon ? IconButtonOf(tonal, style) : ButtonOf(tonal, style))))));

        Padding padding = tester.Widget<Padding>(
            Find.Descendant(of: Find.ByType<FilledButton>(), matching: Find.ByType<Padding>()));
        Assert.Equal(EdgeInsets.Symmetric(horizontal: 24.0), padding.Insets);
    }

    // Flutter: "FilledButton isSelected exposes selected semantics"
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void IsSelectedExposesSelectedSemantics(bool tonal)
    {
        using var tester = new FrameworkDartTester();
        using var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new MaterialApp(home: new Center(child: ButtonOf(tonal, isSelected: true))));

        SemanticsMatchers.ExpectSemantics(
            Find.ByType<FilledButton>(),
            SemanticsMatchers.MatchesSemantics(
                hasTapAction: true,
                hasFocusAction: true,
                hasEnabledState: true,
                isButton: true,
                isEnabled: true,
                isFocusable: true,
                hasSelectedState: true,
                isSelected: true,
                label: "Button"));
    }

    // Flutter: "M3E FilledButton.icon and FilledButton.tonalIcon use size-specific icon-label spacing"
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void IconUsesSizeSpecificIconLabelSpacing(bool tonal)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Expressive(IconButtonOf(tonal, new ButtonStyle(SizeVariant: ButtonSizeVariant.Large))));

        Assert.Equal(12.0, tester.Widget<Row>(ButtonRow()).Spacing);
    }

    // Flutter: "FilledButton.styleFrom supports M3E size and shape variants"
    [Fact]
    public void StyleFromSupportsSizeAndShapeVariants()
    {
        ButtonStyle style = FilledButton.StyleFrom(
            sizeVariant: ButtonSizeVariant.Large,
            shapeVariant: ButtonShapeVariant.Square);
        Assert.Equal(ButtonSizeVariant.Large, style.SizeVariant);
        Assert.Equal(ButtonShapeVariant.Square, style.ShapeVariant);

        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Expressive(new FilledButton(style: style, onPressed: OnPressed, child: new Text("Button"))));

        Assert.Equal(96.0, tester.GetSize(Find.ByType<FilledButton>()).Height);
        Assert.Equal(Rounded(28.0), tester.Widget<MaterialWidget>(ButtonMaterial()).Shape);
    }

    // Flutter: "uses size-specific height, icon size, and label font size"
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void UsesSizeSpecificHeightIconSizeAndLabelFontSize(bool tonal)
    {
        using var tester = new FrameworkDartTester();
        ThemeData theme = M3ETheme();
        // Font sizes of labelLarge, titleMedium, headlineSmall and headlineLarge.
        (ButtonSizeVariant Size, double Height, double IconSize, double FontSize)[] expectations =
        [
            (ButtonSizeVariant.XSmall, 32.0, 20.0, 14.0),
            (ButtonSizeVariant.Small, 40.0, 20.0, 14.0),
            (ButtonSizeVariant.Medium, 56.0, 24.0, 16.0),
            (ButtonSizeVariant.Large, 96.0, 32.0, 24.0),
            (ButtonSizeVariant.XLarge, 136.0, 40.0, 32.0),
        ];

        foreach ((ButtonSizeVariant size, double height, double iconSize, double fontSize) in expectations)
        {
            tester.PumpWidget(new MaterialApp(
                theme: theme,
                home: new Center(child: IconButtonOf(tonal, new ButtonStyle(SizeVariant: size)))));
            // The icon size and text style animate between size variants.
            tester.PumpAndSettle();

            Assert.Equal(height, tester.GetSize(ButtonMaterial()).Height);
            RichText icon = tester.Widget<RichText>(
                Find.Descendant(of: Find.ByIcon(Icons.Add), matching: Find.ByType<RichText>()));
            Assert.Equal(iconSize, icon.Text.Style!.FontSize);
            RichText label = tester.Widget<RichText>(
                Find.Descendant(of: Find.Text("Button"), matching: Find.ByType<RichText>()));
            Assert.Equal(fontSize, label.Text.Style!.FontSize);
        }
    }

    // Flutter: "xSmall keeps a 48dp tap target when the theme shrink-wraps"
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void XSmallKeepsA48DpTapTargetWhenTheThemeShrinkWraps(bool tonal)
    {
        using var tester = new FrameworkDartTester();
        int pressCount = 0;
        Widget BuildApp(MaterialTapTargetSize? tapTargetSize = null) => new MaterialApp(
            theme: M3ETheme() with { MaterialTapTargetSize = MaterialTapTargetSize.ShrinkWrap },
            home: new Center(child: ButtonOf(
                tonal, new ButtonStyle(SizeVariant: ButtonSizeVariant.XSmall, TapTargetSize: tapTargetSize),
                onPressed: () => pressCount += 1)));

        tester.PumpWidget(BuildApp());
        Assert.Equal(32.0, tester.GetSize(ButtonMaterial()).Height);
        Assert.Equal(48.0, tester.GetSize(Find.ByType<FilledButton>()).Height);

        // Taps just above and below the 32dp button still reach it.
        Offset center = tester.GetCenter(Find.ByType<FilledButton>());
        foreach (Offset offset in new[] { new Offset(0.0, 23.0), new Offset(0.0, -23.0) })
        {
            tester.TapAt(center + offset);
            tester.Pump();
        }

        Assert.Equal(2, pressCount);

        // An explicit tap target size in the style overrides the default.
        tester.PumpWidget(BuildApp(tapTargetSize: MaterialTapTargetSize.ShrinkWrap));
        Assert.Equal(32.0, tester.GetSize(Find.ByType<FilledButton>()).Height);
    }

    // Flutter: "ignores the theme visual density"
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void IgnoresTheThemeVisualDensity(bool tonal)
    {
        using var tester = new FrameworkDartTester();
        // Compact is the default density on desktop platforms.
        Widget BuildApp(VisualDensity? visualDensity = null) => new MaterialApp(
            theme: M3ETheme() with { VisualDensity = VisualDensity.Compact },
            home: new Center(child: ButtonOf(tonal, new ButtonStyle(VisualDensity: visualDensity))));

        tester.PumpWidget(BuildApp());
        Assert.Equal(40.0, tester.GetSize(ButtonMaterial()).Height);
        Assert.Equal(48.0, tester.GetSize(Find.ByType<FilledButton>()).Height);

        // An explicit visual density in the style overrides the default.
        tester.PumpWidget(BuildApp(visualDensity: VisualDensity.Compact));
        Assert.Equal(32.0, tester.GetSize(ButtonMaterial()).Height);
        Assert.Equal(40.0, tester.GetSize(Find.ByType<FilledButton>()).Height);
    }

    // Flutter: "resolves shapes for shape variants and states"
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ResolvesShapesForShapeVariantsAndStates(bool tonal)
    {
        using var tester = new FrameworkDartTester();
        ButtonStyle StyleOf(ButtonShapeVariant? shapeVariant = null, bool? isSelected = null) => DefaultStyle(
            tester,
            ButtonOf(
                tonal, new ButtonStyle(SizeVariant: ButtonSizeVariant.Medium, ShapeVariant: shapeVariant),
                isSelected: isSelected));

        ButtonStyle style = StyleOf(isSelected: false);
        Assert.Equal(new StadiumBorder(), style.Shape!.Resolve(States()));
        Assert.Equal(Rounded(16.0), style.Shape.Resolve(Selected));
        Assert.Equal(Rounded(12.0), style.Shape.Resolve(Pressed));

        style = StyleOf(ButtonShapeVariant.Square, isSelected: false);
        Assert.Equal(Rounded(16.0), style.Shape!.Resolve(States()));
        Assert.Equal(new StadiumBorder(), style.Shape.Resolve(Selected));
        Assert.Equal(Rounded(12.0), style.Shape.Resolve(Pressed));

        // A button that is not toggleable ignores the selected state.
        style = StyleOf();
        Assert.Equal(new StadiumBorder(), style.Shape!.Resolve(Selected));
    }

    // Flutter: "FilledButton resolves colors and elevation for each state",
    // "FilledButton.tonal resolves colors and elevation for each state"
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ResolvesColorsAndElevationForEachState(bool tonal)
    {
        using var tester = new FrameworkDartTester();
        ButtonStyle style = DefaultStyle(tester, ButtonOf(tonal));
        ColorScheme colors = M3ETheme().ColorScheme;
        Color container = tonal ? colors.SecondaryContainer : colors.Primary;
        Color content = tonal ? colors.OnSecondaryContainer : colors.OnPrimary;

        Assert.Equal(container, style.BackgroundColor!.Resolve(States()));
        Assert.Equal(colors.OnSurface.WithValues(alpha: 0.1), style.BackgroundColor.Resolve(Disabled));
        Assert.Equal(content, style.ForegroundColor!.Resolve(States()));
        Assert.Equal(colors.OnSurface.WithValues(alpha: 0.38), style.ForegroundColor.Resolve(Disabled));
        Assert.Equal(content, style.IconColor!.Resolve(States()));
        Assert.Equal(colors.OnSurface.WithValues(alpha: 0.38), style.IconColor.Resolve(Disabled));

        Assert.Null(style.OverlayColor!.Resolve(States()));
        Assert.Equal(content.WithValues(alpha: 0.08), style.OverlayColor.Resolve(Hovered));
        Assert.Equal(content.WithValues(alpha: 0.1), style.OverlayColor.Resolve(Focused));
        Assert.Equal(content.WithValues(alpha: 0.1), style.OverlayColor.Resolve(Pressed));

        // A button that is not toggleable ignores the selected state.
        Assert.Equal(container, style.BackgroundColor.Resolve(Selected));
        Assert.Equal(
            content.WithValues(alpha: 0.08),
            style.OverlayColor.Resolve(States(WidgetState.Selected, WidgetState.Hovered)));

        Assert.Equal(colors.Shadow, style.ShadowColor!.Resolve(States()));
        Assert.All(
            new[] { States(), Hovered, Focused, Pressed, Disabled },
            states => Assert.Equal(0.0, style.Elevation!.Resolve(states)));
    }

    // Flutter: "FilledButton resolves selected and unselected colors when toggleable",
    // "FilledButton.tonal resolves selected and unselected colors when toggleable"
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ResolvesSelectedAndUnselectedColorsWhenToggleable(bool tonal)
    {
        using var tester = new FrameworkDartTester();
        ButtonStyle style = DefaultStyle(tester, ButtonOf(tonal, isSelected: true));
        ColorScheme colors = M3ETheme().ColorScheme;
        Color selectedContent = tonal ? colors.OnSecondary : colors.OnPrimary;
        Color unselectedContent = tonal ? colors.OnSecondaryContainer : colors.OnSurfaceVariant;

        Assert.Equal(tonal ? colors.Secondary : colors.Primary, style.BackgroundColor!.Resolve(Selected));
        Assert.Equal(selectedContent, style.ForegroundColor!.Resolve(Selected));
        Assert.Equal(selectedContent, style.IconColor!.Resolve(Selected));
        Assert.Equal(
            selectedContent.WithValues(alpha: 0.08),
            style.OverlayColor!.Resolve(States(WidgetState.Selected, WidgetState.Hovered)));
        Assert.Equal(
            selectedContent.WithValues(alpha: 0.1),
            style.OverlayColor.Resolve(States(WidgetState.Selected, WidgetState.Pressed)));

        // Unselected toggle filled buttons use different colors than buttons that are not toggleable.
        Assert.Equal(
            tonal ? colors.SecondaryContainer : colors.SurfaceContainer,
            style.BackgroundColor.Resolve(States()));
        Assert.Equal(unselectedContent, style.ForegroundColor.Resolve(States()));
        Assert.Equal(unselectedContent, style.IconColor.Resolve(States()));
        Assert.Equal(unselectedContent.WithValues(alpha: 0.08), style.OverlayColor.Resolve(Hovered));
        Assert.Equal(unselectedContent.WithValues(alpha: 0.1), style.OverlayColor.Resolve(Focused));
        Assert.Equal(unselectedContent.WithValues(alpha: 0.1), style.OverlayColor.Resolve(Pressed));

        Assert.Equal(
            colors.OnSurface.WithValues(alpha: 0.1),
            style.BackgroundColor.Resolve(States(WidgetState.Selected, WidgetState.Disabled)));
    }

    // Flutter: "uses theme-level size and shape variants"
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void UsesThemeLevelSizeAndShapeVariants(bool tonal)
    {
        using var tester = new FrameworkDartTester();
        Widget BuildApp(ButtonStyle? style = null) => new MaterialApp(
            theme: M3ETheme(new ButtonStyle(
                SizeVariant: ButtonSizeVariant.Large,
                ShapeVariant: ButtonShapeVariant.Square)),
            home: new Center(child: ButtonOf(tonal, style)));

        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        Assert.Equal(96.0, tester.GetSize(ButtonMaterial()).Height);
        Assert.Equal(Rounded(28.0), tester.Widget<MaterialWidget>(ButtonMaterial()).Shape);

        // The widget style overrides the theme style.
        tester.PumpWidget(BuildApp(new ButtonStyle(SizeVariant: ButtonSizeVariant.XSmall)));
        tester.PumpAndSettle();
        Assert.Equal(32.0, tester.GetSize(ButtonMaterial()).Height);
        Assert.Equal(Rounded(12.0), tester.Widget<MaterialWidget>(ButtonMaterial()).Shape);
    }

    // Flutter: "FilledButton.icon uses theme-level size for icon-label spacing"
    [Fact]
    public void IconUsesThemeLevelSizeForIconLabelSpacing()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            theme: M3ETheme(new ButtonStyle(SizeVariant: ButtonSizeVariant.XLarge)),
            home: new Center(child: IconButtonOf(tonal: false))));

        Assert.Equal(16.0, tester.Widget<Row>(ButtonRow()).Spacing);
    }

    // Flutter: "variant is ignored when useMaterial3 is false"
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void VariantIsIgnoredWhenUseMaterial3IsFalse(bool tonal)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                useMaterial3: false,
                filledButtonTheme: new FilledButtonThemeData(variant: StyleVariant.Material3Expressive)),
            home: new Center(child: ButtonOf(tonal, new ButtonStyle(SizeVariant: ButtonSizeVariant.Large)))));
        tester.PumpAndSettle();

        // FilledButton uses its Material 3 defaults when useMaterial3 is false.
        Assert.Equal(40.0, tester.GetSize(ButtonMaterial()).Height);
        Assert.Equal(new StadiumBorder(), tester.Widget<MaterialWidget>(ButtonMaterial()).Shape);
    }

    // Flutter: "does not crash at zero area"
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DoesNotCrashAtZeroArea(bool tonal)
    {
        using var tester = new FrameworkDartTester();
        foreach (ButtonSizeVariant size in Enum.GetValues<ButtonSizeVariant>())
        {
            tester.PumpWidget(new MaterialApp(
                theme: M3ETheme(new ButtonStyle(SizeVariant: size)),
                home: new Center(child: SizedBox.Shrink(child: IconButtonOf(tonal, isSelected: true)))));
            // Let the theme change animation finish.
            tester.PumpAndSettle();
            Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<FilledButton>()));
        }
    }

    // Flutter: "FilledButton isSelected updates a provided statesController"
    [Fact]
    public void IsSelectedUpdatesAProvidedStatesController()
    {
        using var tester = new FrameworkDartTester();
        using var controller = new WidgetStatesController();
        void PumpButton(bool? isSelected) => tester.PumpWidget(new MaterialApp(home: new Center(
            child: new FilledButton(
                statesController: controller,
                isSelected: isSelected,
                onPressed: OnPressed,
                child: new Text("Button")))));

        PumpButton(true);
        Assert.Contains(WidgetState.Selected, controller.Value);
        PumpButton(false);
        Assert.DoesNotContain(WidgetState.Selected, controller.Value);
        PumpButton(true);
        Assert.Contains(WidgetState.Selected, controller.Value);
        PumpButton(null);
        Assert.DoesNotContain(WidgetState.Selected, controller.Value);
    }

    // Flutter: "FilledButton debugFillProperties includes selected"
    [DebugOnlyFact]
    public void DebugFillPropertiesIncludesSelected()
    {
        var button = new FilledButton(isSelected: true, onPressed: OnPressed, child: new Text("Button"));
        Assert.Contains("selected", Descriptions(button));
    }

    // Flutter: "FilledButtonThemeData supports Material style variants"
    [Fact]
    public void ThemeData_SupportsMaterialStyleVariants()
    {
        var material3 = new FilledButtonThemeData(variant: StyleVariant.Material3);
        var expressive = new FilledButtonThemeData(variant: StyleVariant.Material3Expressive);

        Assert.Equal(StyleVariant.Material3, material3.Variant);
        Assert.Equal(StyleVariant.Material3Expressive, expressive.Variant);
        Assert.Equal(material3, FilledButtonThemeData.Lerp(material3, expressive, 0.49));
        Assert.Equal(expressive, FilledButtonThemeData.Lerp(material3, expressive, 0.5));
        Assert.NotEqual(expressive, material3);
    }

    // Flutter: "FilledButtonThemeData hashCode, diagnostics, and lerp include variant"
    [DebugOnlyFact]
    public void ThemeData_HashCodeDiagnosticsAndLerpIncludeVariant()
    {
        var expressive = new FilledButtonThemeData(variant: StyleVariant.Material3Expressive);

        Assert.Equal(
            new FilledButtonThemeData(variant: StyleVariant.Material3Expressive).GetHashCode(),
            expressive.GetHashCode());
        Assert.NotEqual(new FilledButtonThemeData().GetHashCode(), expressive.GetHashCode());
        Assert.Equal(["variant: material3Expressive"], Descriptions(expressive));
        Assert.Null(FilledButtonThemeData.Lerp(null, expressive, 0.4)?.Variant);
        Assert.Equal(
            StyleVariant.Material3Expressive,
            FilledButtonThemeData.Lerp(null, expressive, 0.6)?.Variant);
    }

    // Flutter: "returns material3 when no theme specifies a variant"
    [Fact]
    public void VariantOf_ReturnsMaterial3WhenNoThemeSpecifiesAVariant() =>
        CheckVariant<StadiumBorder>(
            StyleVariant.Material3,
            theme: null,
            button => new FilledButtonTheme(new FilledButtonThemeData(CustomStyle), button));

    // Flutter: "returns the variant of ThemeData.filledButtonTheme"
    [Fact]
    public void VariantOf_ReturnsTheVariantOfThemeData() =>
        CheckVariant<RoundedRectangleBorder>(StyleVariant.Material3Expressive, M3ETheme(), button => button);

    // Flutter: "a nested FilledButtonTheme without a variant inherits it from a FilledButtonTheme"
    [Fact]
    public void VariantOf_NestedThemeInheritsTheVariantOfTheOuterTheme() =>
        CheckVariant<RoundedRectangleBorder>(
            StyleVariant.Material3Expressive,
            theme: null,
            button => new FilledButtonTheme(
                new FilledButtonThemeData(variant: StyleVariant.Material3Expressive),
                new FilledButtonTheme(new FilledButtonThemeData(CustomStyle), button)));

    // Flutter: "a FilledButtonTheme without a variant inherits it from ThemeData.filledButtonTheme"
    [Fact]
    public void VariantOf_ThemeInheritsTheVariantOfThemeData() =>
        CheckVariant<RoundedRectangleBorder>(
            StyleVariant.Material3Expressive,
            M3ETheme(),
            button => new FilledButtonTheme(new FilledButtonThemeData(CustomStyle), button));

    // Flutter: "an explicit variant overrides the variant of the ancestors"
    [Fact]
    public void VariantOf_ExplicitVariantOverridesTheAncestors() =>
        CheckVariant<StadiumBorder>(
            StyleVariant.Material3,
            theme: null,
            button => new FilledButtonTheme(
                new FilledButtonThemeData(variant: StyleVariant.Material3Expressive),
                new FilledButtonTheme(
                    new FilledButtonThemeData(CustomStyle, StyleVariant.Material3),
                    button)));

    // Flutter: "an enclosing FilledButtonTheme takes precedence over a closer Theme"
    [Fact]
    public void VariantOf_EnclosingThemeTakesPrecedenceOverACloserThemeData() =>
        CheckVariant<RoundedRectangleBorder>(
            StyleVariant.Material3Expressive,
            theme: null,
            button => new FilledButtonTheme(
                new FilledButtonThemeData(variant: StyleVariant.Material3Expressive),
                new Theme(
                    new ThemeData(
                        filledButtonTheme: new FilledButtonThemeData(variant: StyleVariant.Material3)),
                    button)));

    // Flutter: "FilledButton is rebuilt when a FilledButtonTheme above the closest one changes"
    [Fact]
    public void RebuildsWhenAThemeAboveTheClosestOneChanges()
    {
        using var tester = new FrameworkDartTester();
        using var variant = new ValueNotifier<StyleVariant?>(StyleVariant.Material3Expressive);
        tester.PumpWidget(new MaterialApp(home: new Center(child: new ValueListenableBuilder<StyleVariant?>(
            variant,
            // The child is one instance, so it is only rebuilt through its dependency on the outer theme.
            child: new FilledButtonTheme(new FilledButtonThemeData(CustomStyle), SquareButton),
            builder: (_, value, child) =>
                new FilledButtonTheme(new FilledButtonThemeData(variant: value), child!)))));
        Assert.IsType<RoundedRectangleBorder>(KeyedButtonShape(tester));

        variant.Value = StyleVariant.Material3;
        tester.PumpAndSettle();
        Assert.IsType<StadiumBorder>(KeyedButtonShape(tester));
    }

    // Flutter: "FilledButton.tonalIcon uses the inherited variant for the icon-label gap"
    [Fact]
    public void IconUsesTheInheritedVariantForTheIconLabelGap()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: new FilledButtonTheme(
            new FilledButtonThemeData(variant: StyleVariant.Material3Expressive),
            new FilledButtonTheme(
                new FilledButtonThemeData(CustomStyle),
                IconButtonOf(tonal: true, new ButtonStyle(SizeVariant: ButtonSizeVariant.Large)))))));

        // Large Material 3 Expressive buttons have a 12 pixel gap between the icon and the label.
        // Material 3 uses 8 pixels.
        Assert.Equal(12.0, tester.Widget<Row>(ButtonRow()).Spacing);
    }

    private static void OnPressed()
    {
    }

    private static FilledButton ButtonOf(
        bool tonal,
        ButtonStyle? style = null,
        Action? onPressed = null,
        bool? isSelected = null)
    {
        return tonal
            ? FilledButton.Tonal(
                style: style,
                onPressed: onPressed ?? OnPressed,
                isSelected: isSelected,
                child: new Text("Button"))
            : new FilledButton(
                style: style,
                onPressed: onPressed ?? OnPressed,
                isSelected: isSelected,
                child: new Text("Button"));
    }

    private static FilledButton IconButtonOf(bool tonal, ButtonStyle? style = null, bool? isSelected = null)
    {
        return tonal
            ? FilledButton.TonalIcon(
                style: style,
                onPressed: OnPressed,
                isSelected: isSelected,
                icon: new Icon(Icons.Add),
                label: new Text("Button"))
            : FilledButton.Icon(
                style: style,
                onPressed: OnPressed,
                isSelected: isSelected,
                icon: new Icon(Icons.Add),
                label: new Text("Button"));
    }

    private static ThemeData M3ETheme(ButtonStyle? style = null) => new(
        filledButtonTheme: new FilledButtonThemeData(style, StyleVariant.Material3Expressive));

    private static Widget Expressive(Widget button) =>
        new MaterialApp(theme: M3ETheme(), home: new Center(child: button));

    private static Finder ButtonMaterial() =>
        Find.Descendant(of: Find.ByType<FilledButton>(), matching: Find.ByType<MaterialWidget>());

    private static Finder ButtonRow() =>
        Find.Descendant(of: Find.ByType<FilledButton>(), matching: Find.ByType<Row>());

    private static RoundedRectangleBorder Rounded(double radius) =>
        new(borderRadius: BorderRadius.Circular(radius));

    private static IReadOnlySet<WidgetState> States(params WidgetState[] states) => states.ToHashSet();

    private static ButtonStyle DefaultStyle(FrameworkDartTester tester, FilledButton button)
    {
        BuildContext? context = null;
        tester.PumpWidget(new MaterialApp(theme: M3ETheme(), home: new Builder(innerContext =>
        {
            context = innerContext;
            return new SizedBox();
        })));
        return button.DefaultStyleOf(context!);
    }

    private static ShapeBorder? KeyedButtonShape(FrameworkDartTester tester) => tester.Widget<MaterialWidget>(
        Find.Descendant(of: Find.ByKey(ButtonKey), matching: Find.ByType<MaterialWidget>())).Shape;

    private static void CheckVariant<TShape>(StyleVariant expected, ThemeData? theme, Func<Widget, Widget> wrap)
        where TShape : ShapeBorder
    {
        using var tester = new FrameworkDartTester();
        StyleVariant? variant = null;
        tester.PumpWidget(new MaterialApp(theme: theme, home: new Center(child: wrap(new Builder(context =>
        {
            variant = FilledButtonTheme.VariantOf(context);
            return SquareButton;
        })))));

        Assert.Equal(expected, variant);
        Assert.IsType<TShape>(KeyedButtonShape(tester));
    }

    private static List<string> Descriptions(IDiagnosticable value)
    {
        var builder = new DiagnosticPropertiesBuilder();
        value.DebugFillProperties(builder);
        return builder.Properties
            .Where(node => !node.IsFiltered(DiagnosticLevel.Info))
            .Select(node => node.ToString()!)
            .ToList();
    }
}
