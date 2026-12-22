// Dart parity sources:
// material_ui/lib/src/elevated_button.dart
// material_ui/lib/src/elevated_button_theme.dart
// material_ui/lib/src/button_style.dart
// Ports the Material 3 Expressive and isSelected tests of elevated_button_test.dart,
// elevated_button_theme_test.dart and button_style_test.dart.

using Plumix.Foundation;
using Plumix.Material;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using MaterialWidget = Plumix.Material.Material;

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ElevatedButtonM3EDartParityTests : IDisposable
{
    private static readonly ValueKey<string> ButtonKey = new("button");

    // A square elevated button uses a RoundedRectangleBorder in Material 3 Expressive. Material 3 ignores
    // ShapeVariant and uses a StadiumBorder.
    private static ElevatedButton SquareButton => new(
        key: ButtonKey,
        onPressed: OnPressed,
        style: new ButtonStyle(ShapeVariant: ButtonShapeVariant.Square),
        child: new Text("Button"));

    private static ButtonStyle CustomStyle =>
        new(ForegroundColor: WidgetStateProperty<Color?>.All(new Color(0xffff0000)));

    public ElevatedButtonM3EDartParityTests()
    {
        FocusManager.Instance.ResetForTests();
    }

    public void Dispose()
    {
        FocusManager.Instance.ResetForTests();
    }

    // Flutter: "ButtonStyle.lerp selects discrete variants at midpoint"
    [Fact]
    public void ButtonStyle_LerpSelectsDiscreteVariantsAtMidpoint()
    {
        var a = new ButtonStyle(
            SizeVariant: ButtonSizeVariant.XSmall,
            IconButtonWidth: IconButtonWidthVariant.Narrow,
            ShapeVariant: ButtonShapeVariant.Round);
        var b = new ButtonStyle(
            SizeVariant: ButtonSizeVariant.XLarge,
            IconButtonWidth: IconButtonWidthVariant.Wide,
            ShapeVariant: ButtonShapeVariant.Square);

        ButtonStyle before = ButtonStyle.Lerp(a, b, 0.49)!;
        Assert.Equal(ButtonSizeVariant.XSmall, before.SizeVariant);
        Assert.Equal(IconButtonWidthVariant.Narrow, before.IconButtonWidth);
        Assert.Equal(ButtonShapeVariant.Round, before.ShapeVariant);
        ButtonStyle after = ButtonStyle.Lerp(a, b, 0.5)!;
        Assert.Equal(ButtonSizeVariant.XLarge, after.SizeVariant);
        Assert.Equal(IconButtonWidthVariant.Wide, after.IconButtonWidth);
        Assert.Equal(ButtonShapeVariant.Square, after.ShapeVariant);
    }

    // Flutter: "ButtonStyle defaults", "ButtonStyle copyWith, merge"
    [Fact]
    public void ButtonStyle_VariantsDefaultToNullAndFollowCopyWithAndMerge()
    {
        var empty = new ButtonStyle();
        Assert.Null(empty.SizeVariant);
        Assert.Null(empty.IconButtonWidth);
        Assert.Null(empty.ShapeVariant);

        var style = new ButtonStyle(
            SizeVariant: ButtonSizeVariant.Small,
            IconButtonWidth: IconButtonWidthVariant.Standard,
            ShapeVariant: ButtonShapeVariant.Round);
        Assert.Equal(style, empty.CopyWith(
            sizeVariant: ButtonSizeVariant.Small,
            iconButtonWidth: IconButtonWidthVariant.Standard,
            shapeVariant: ButtonShapeVariant.Round));
        Assert.Equal(style, empty.Merge(style));
        Assert.Equal(style, style.Merge(empty));
        Assert.Equal(style, style.CopyWith());
    }

    // Flutter: "ButtonStyle implements debugFillProperties"
    [DebugOnlyFact]
    public void ButtonStyle_DebugFillPropertiesIncludesVariants()
    {
        var style = new ButtonStyle(
            SizeVariant: ButtonSizeVariant.Small,
            IconButtonWidth: IconButtonWidthVariant.Standard,
            ShapeVariant: ButtonShapeVariant.Round);

        Assert.Equal(
            ["sizeVariant: small", "iconButtonWidth: standard", "shapeVariant: round"],
            Descriptions(style));
    }

    // Flutter: "M3E ElevatedButton resolves selected and unselected colors"
    [Fact]
    public void ResolvesSelectedAndUnselectedColors()
    {
        using var tester = new FrameworkDartTester();
        void PumpButton(bool isSelected) => tester.PumpWidget(Expressive(new ElevatedButton(
            isSelected: isSelected,
            onPressed: OnPressed,
            child: new Text("Button"))));

        PumpButton(false);
        ColorScheme colors = Theme.Of(tester.Element(Find.ByType<ElevatedButton>())).ColorScheme;
        Assert.Equal(colors.SurfaceContainerLow, tester.Widget<MaterialWidget>(ButtonMaterial()).Color);

        PumpButton(true);
        Assert.Equal(colors.Primary, tester.Widget<MaterialWidget>(ButtonMaterial()).Color);
    }

    // Flutter: "M3E ElevatedButton uses size variants"
    [Fact]
    public void UsesSizeVariants()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Expressive(new ElevatedButton(
            style: new ButtonStyle(SizeVariant: ButtonSizeVariant.Medium),
            onPressed: OnPressed,
            child: new Text("Button"))));

        Assert.Equal(56.0, tester.GetSize(Find.ByType<ElevatedButton>()).Height);
    }

    // Flutter: "M3E ElevatedButton keeps size-specific padding when text scales"
    [Theory]
    [InlineData(1.0, false)]
    [InlineData(1.0, true)]
    [InlineData(2.0, false)]
    [InlineData(2.0, true)]
    [InlineData(3.0, false)]
    [InlineData(3.0, true)]
    public void KeepsSizeSpecificPaddingWhenTextScales(double textScaleFactor, bool withIcon)
    {
        using var tester = new FrameworkDartTester();
        var style = new ButtonStyle(SizeVariant: ButtonSizeVariant.Medium);
        tester.PumpWidget(new MaterialApp(
            theme: M3ETheme(),
            home: new Builder(_ => MediaQuery.WithClampedTextScaling(
                minScaleFactor: textScaleFactor,
                maxScaleFactor: textScaleFactor,
                child: new Center(child: withIcon
                    ? ElevatedButton.Icon(
                        style: style,
                        onPressed: OnPressed,
                        icon: new Icon(Icons.Add),
                        label: new Text("Button"))
                    : new ElevatedButton(style: style, onPressed: OnPressed, child: new Text("Button")))))));

        Padding padding = tester.Widget<Padding>(
            Find.Descendant(of: Find.ByType<ElevatedButton>(), matching: Find.ByType<Padding>()));
        Assert.Equal(EdgeInsets.Symmetric(horizontal: 24.0), padding.Insets);
    }

    // Flutter: "ElevatedButton isSelected exposes selected semantics"
    [Fact]
    public void IsSelectedExposesSelectedSemantics()
    {
        using var tester = new FrameworkDartTester();
        using var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new MaterialApp(home: new Center(
            child: new ElevatedButton(isSelected: true, onPressed: OnPressed, child: new Text("Button")))));

        SemanticsMatchers.ExpectSemantics(
            Find.ByType<ElevatedButton>(),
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

    // Flutter: "M3E ElevatedButton.icon uses size-specific icon-label spacing"
    [Fact]
    public void IconUsesSizeSpecificIconLabelSpacing()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Expressive(IconButtonOf(new ButtonStyle(SizeVariant: ButtonSizeVariant.Large))));

        Assert.Equal(12.0, tester.Widget<Row>(ButtonRow()).Spacing);
    }

    // Flutter: "ElevatedButton.styleFrom supports M3E size and shape variants"
    [Fact]
    public void StyleFromSupportsSizeAndShapeVariants()
    {
        ButtonStyle style = ElevatedButton.StyleFrom(
            sizeVariant: ButtonSizeVariant.Large,
            shapeVariant: ButtonShapeVariant.Square);
        Assert.Equal(ButtonSizeVariant.Large, style.SizeVariant);
        Assert.Equal(ButtonShapeVariant.Square, style.ShapeVariant);

        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Expressive(new ElevatedButton(
            style: style,
            onPressed: OnPressed,
            child: new Text("Button"))));

        Assert.Equal(96.0, tester.GetSize(Find.ByType<ElevatedButton>()).Height);
        Assert.Equal(Rounded(28.0), tester.Widget<MaterialWidget>(ButtonMaterial()).Shape);
    }

    // Flutter: "uses size-specific height, icon size, and label font size"
    [Fact]
    public void UsesSizeSpecificHeightIconSizeAndLabelFontSize()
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
                home: new Center(child: IconButtonOf(new ButtonStyle(SizeVariant: size)))));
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
    [Fact]
    public void XSmallKeepsA48DpTapTargetWhenTheThemeShrinkWraps()
    {
        using var tester = new FrameworkDartTester();
        int pressCount = 0;
        Widget BuildApp(MaterialTapTargetSize? tapTargetSize = null) => new MaterialApp(
            theme: M3ETheme() with { MaterialTapTargetSize = MaterialTapTargetSize.ShrinkWrap },
            home: new Center(child: new ElevatedButton(
                style: new ButtonStyle(SizeVariant: ButtonSizeVariant.XSmall, TapTargetSize: tapTargetSize),
                onPressed: () => pressCount += 1,
                child: new Text("Button"))));

        tester.PumpWidget(BuildApp());
        Assert.Equal(32.0, tester.GetSize(ButtonMaterial()).Height);
        Assert.Equal(48.0, tester.GetSize(Find.ByType<ElevatedButton>()).Height);

        // Taps just above and below the 32dp button still reach it.
        Offset center = tester.GetCenter(Find.ByType<ElevatedButton>());
        foreach (Offset offset in new[] { new Offset(0.0, 23.0), new Offset(0.0, -23.0) })
        {
            tester.TapAt(center + offset);
            tester.Pump();
        }

        Assert.Equal(2, pressCount);

        // An explicit tap target size in the style overrides the default.
        tester.PumpWidget(BuildApp(tapTargetSize: MaterialTapTargetSize.ShrinkWrap));
        Assert.Equal(32.0, tester.GetSize(Find.ByType<ElevatedButton>()).Height);
    }

    // Flutter: "ignores the theme visual density"
    [Fact]
    public void IgnoresTheThemeVisualDensity()
    {
        using var tester = new FrameworkDartTester();
        // Compact is the default density on desktop platforms.
        Widget BuildApp(VisualDensity? visualDensity = null) => new MaterialApp(
            theme: M3ETheme() with { VisualDensity = VisualDensity.Compact },
            home: new Center(child: new ElevatedButton(
                style: new ButtonStyle(VisualDensity: visualDensity),
                onPressed: OnPressed,
                child: new Text("Button"))));

        tester.PumpWidget(BuildApp());
        Assert.Equal(40.0, tester.GetSize(ButtonMaterial()).Height);
        Assert.Equal(48.0, tester.GetSize(Find.ByType<ElevatedButton>()).Height);

        // An explicit visual density in the style overrides the default.
        tester.PumpWidget(BuildApp(visualDensity: VisualDensity.Compact));
        Assert.Equal(32.0, tester.GetSize(ButtonMaterial()).Height);
        Assert.Equal(40.0, tester.GetSize(Find.ByType<ElevatedButton>()).Height);
    }

    // Flutter: "resolves shapes for shape variants and states"
    [Fact]
    public void ResolvesShapesForShapeVariantsAndStates()
    {
        using var tester = new FrameworkDartTester();
        ButtonStyle style = DefaultStyle(tester, new ElevatedButton(
            isSelected: false,
            style: new ButtonStyle(SizeVariant: ButtonSizeVariant.Medium),
            onPressed: OnPressed,
            child: new Text("Button")));
        Assert.Equal(new StadiumBorder(), style.Shape!.Resolve(States()));
        Assert.Equal(Rounded(16.0), style.Shape.Resolve(States(WidgetState.Selected)));
        Assert.Equal(Rounded(12.0), style.Shape.Resolve(States(WidgetState.Pressed)));

        style = DefaultStyle(tester, new ElevatedButton(
            isSelected: false,
            style: new ButtonStyle(
                SizeVariant: ButtonSizeVariant.Medium,
                ShapeVariant: ButtonShapeVariant.Square),
            onPressed: OnPressed,
            child: new Text("Button")));
        Assert.Equal(Rounded(16.0), style.Shape!.Resolve(States()));
        Assert.Equal(new StadiumBorder(), style.Shape.Resolve(States(WidgetState.Selected)));
        Assert.Equal(Rounded(12.0), style.Shape.Resolve(States(WidgetState.Pressed)));

        // A button that is not toggleable ignores the selected state.
        style = DefaultStyle(tester, new ElevatedButton(onPressed: OnPressed, child: new Text("Button")));
        Assert.Equal(new StadiumBorder(), style.Shape!.Resolve(States(WidgetState.Selected)));
    }

    // Flutter: "resolves colors and elevation for each state"
    [Fact]
    public void ResolvesColorsAndElevationForEachState()
    {
        using var tester = new FrameworkDartTester();
        ButtonStyle style = DefaultStyle(
            tester,
            new ElevatedButton(onPressed: OnPressed, child: new Text("Button")));
        ColorScheme colors = M3ETheme().ColorScheme;
        IReadOnlySet<WidgetState> disabled = States(WidgetState.Disabled);
        IReadOnlySet<WidgetState> hovered = States(WidgetState.Hovered);
        IReadOnlySet<WidgetState> focused = States(WidgetState.Focused);
        IReadOnlySet<WidgetState> pressed = States(WidgetState.Pressed);

        Assert.Equal(colors.SurfaceContainerLow, style.BackgroundColor!.Resolve(States()));
        Assert.Equal(colors.OnSurface.WithValues(alpha: 0.1), style.BackgroundColor.Resolve(disabled));
        Assert.Equal(colors.Primary, style.ForegroundColor!.Resolve(States()));
        Assert.Equal(colors.OnSurface.WithValues(alpha: 0.38), style.ForegroundColor.Resolve(disabled));
        Assert.Equal(colors.Primary, style.IconColor!.Resolve(States()));
        Assert.Equal(colors.OnSurface.WithValues(alpha: 0.38), style.IconColor.Resolve(disabled));

        Assert.Null(style.OverlayColor!.Resolve(States()));
        Assert.Equal(colors.Primary.WithValues(alpha: 0.08), style.OverlayColor.Resolve(hovered));
        Assert.Equal(colors.Primary.WithValues(alpha: 0.1), style.OverlayColor.Resolve(focused));
        Assert.Equal(colors.Primary.WithValues(alpha: 0.1), style.OverlayColor.Resolve(pressed));

        Assert.Equal(1.0, style.Elevation!.Resolve(States()));
        Assert.Equal(1.0, style.Elevation.Resolve(hovered));
        Assert.Equal(1.0, style.Elevation.Resolve(focused));
        Assert.Equal(1.0, style.Elevation.Resolve(pressed));
        Assert.Equal(0.0, style.Elevation.Resolve(disabled));
    }

    // Flutter: "resolves selected and unselected colors when toggleable"
    [Fact]
    public void ResolvesSelectedAndUnselectedColorsWhenToggleable()
    {
        using var tester = new FrameworkDartTester();
        ButtonStyle style = DefaultStyle(
            tester,
            new ElevatedButton(isSelected: true, onPressed: OnPressed, child: new Text("Button")));
        ColorScheme colors = M3ETheme().ColorScheme;
        IReadOnlySet<WidgetState> selected = States(WidgetState.Selected);

        Assert.Equal(colors.Primary, style.BackgroundColor!.Resolve(selected));
        Assert.Equal(colors.OnPrimary, style.ForegroundColor!.Resolve(selected));
        Assert.Equal(colors.OnPrimary, style.IconColor!.Resolve(selected));
        Assert.Equal(
            colors.OnPrimary.WithValues(alpha: 0.08),
            style.OverlayColor!.Resolve(States(WidgetState.Selected, WidgetState.Hovered)));
        Assert.Equal(colors.SurfaceContainerLow, style.BackgroundColor.Resolve(States()));
        Assert.Equal(colors.Primary, style.ForegroundColor.Resolve(States()));
        Assert.Equal(
            colors.OnSurface.WithValues(alpha: 0.1),
            style.BackgroundColor.Resolve(States(WidgetState.Selected, WidgetState.Disabled)));
    }

    // Flutter: "uses theme-level size and shape variants"
    [Fact]
    public void UsesThemeLevelSizeAndShapeVariants()
    {
        using var tester = new FrameworkDartTester();
        Widget BuildApp(ButtonStyle? style = null) => new MaterialApp(
            theme: M3ETheme(new ButtonStyle(
                SizeVariant: ButtonSizeVariant.Large,
                ShapeVariant: ButtonShapeVariant.Square)),
            home: new Center(child: new ElevatedButton(
                style: style,
                onPressed: OnPressed,
                child: new Text("Button"))));

        tester.PumpWidget(BuildApp());
        Assert.Equal(96.0, tester.GetSize(ButtonMaterial()).Height);
        Assert.Equal(Rounded(28.0), tester.Widget<MaterialWidget>(ButtonMaterial()).Shape);

        // The widget style overrides the theme style.
        tester.PumpWidget(BuildApp(new ButtonStyle(SizeVariant: ButtonSizeVariant.XSmall)));
        tester.PumpAndSettle();
        Assert.Equal(32.0, tester.GetSize(ButtonMaterial()).Height);
        Assert.Equal(Rounded(12.0), tester.Widget<MaterialWidget>(ButtonMaterial()).Shape);
    }

    // Flutter: "ElevatedButton.icon uses theme-level size for icon-label spacing"
    [Fact]
    public void IconUsesThemeLevelSizeForIconLabelSpacing()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            theme: M3ETheme(new ButtonStyle(SizeVariant: ButtonSizeVariant.XLarge)),
            home: new Center(child: IconButtonOf(style: null))));

        Assert.Equal(16.0, tester.Widget<Row>(ButtonRow()).Spacing);
    }

    // Flutter: "variant is ignored when useMaterial3 is false"
    [Fact]
    public void VariantIsIgnoredWhenUseMaterial3IsFalse()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                useMaterial3: false,
                elevatedButtonTheme: new ElevatedButtonThemeData(variant: StyleVariant.Material3Expressive)),
            home: new Center(child: new ElevatedButton(
                style: new ButtonStyle(SizeVariant: ButtonSizeVariant.Large),
                onPressed: OnPressed,
                child: new Text("Button")))));

        Assert.Equal(36.0, tester.GetSize(ButtonMaterial()).Height);
        Assert.Equal(Rounded(4.0), tester.Widget<MaterialWidget>(ButtonMaterial()).Shape);
    }

    // Flutter: "does not crash at zero area"
    [Fact]
    public void DoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        foreach (ButtonSizeVariant size in Enum.GetValues<ButtonSizeVariant>())
        {
            tester.PumpWidget(new MaterialApp(
                theme: M3ETheme(new ButtonStyle(SizeVariant: size)),
                home: new Center(child: SizedBox.Shrink(child: ElevatedButton.Icon(
                    onPressed: OnPressed,
                    isSelected: true,
                    icon: new Icon(Icons.Add),
                    label: new Text("X"))))));
            Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<ElevatedButton>()));
        }
    }

    // Flutter: "ElevatedButton isSelected updates a provided statesController"
    [Fact]
    public void IsSelectedUpdatesAProvidedStatesController()
    {
        using var tester = new FrameworkDartTester();
        using var controller = new WidgetStatesController();
        void PumpButton(bool? isSelected) => tester.PumpWidget(new MaterialApp(home: new Center(
            child: new ElevatedButton(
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

    // Flutter: "ElevatedButton statesController selected override is visual-only until isSelected changes"
    [Fact]
    public void StatesControllerSelectedOverrideIsVisualOnlyUntilIsSelectedChanges()
    {
        using var tester = new FrameworkDartTester();
        using var semantics = new SemanticsTester(tester);
        using var controller = new WidgetStatesController();
        void PumpButton(bool isSelected) => tester.PumpWidget(Expressive(new ElevatedButton(
            statesController: controller,
            isSelected: isSelected,
            onPressed: OnPressed,
            child: new Text("Button"))));
        Color? BackgroundColor() => tester.Widget<MaterialWidget>(ButtonMaterial()).Color;

        PumpButton(false);
        ColorScheme colors = Theme.Of(tester.Element(Find.ByType<ElevatedButton>())).ColorScheme;
        Assert.Equal(colors.SurfaceContainerLow, BackgroundColor());

        // Updating the controller changes only the appearance, not the semantics.
        controller.Update(WidgetState.Selected, true);
        tester.Pump();
        Assert.Equal(colors.Primary, BackgroundColor());
        SemanticsMatchers.ExpectSemantics(
            Find.ByType<ElevatedButton>(),
            SemanticsMatchers.ContainsSemantics(hasSelectedState: true, isSelected: false));

        // Rebuilding with the same isSelected keeps the controller's value.
        PumpButton(false);
        Assert.Contains(WidgetState.Selected, controller.Value);
        Assert.Equal(colors.Primary, BackgroundColor());

        // Changing isSelected overwrites the controller's value.
        PumpButton(true);
        PumpButton(false);
        Assert.DoesNotContain(WidgetState.Selected, controller.Value);
        Assert.Equal(colors.SurfaceContainerLow, BackgroundColor());
    }

    // Flutter: "ElevatedButton debugFillProperties includes selected"
    [DebugOnlyFact]
    public void DebugFillPropertiesIncludesSelected()
    {
        var button = new ElevatedButton(isSelected: true, onPressed: OnPressed, child: new Text("Button"));
        Assert.Contains("selected", Descriptions(button));
    }

    // Flutter: "ElevatedButtonThemeData supports Material style variants"
    [Fact]
    public void ThemeData_SupportsMaterialStyleVariants()
    {
        var material3 = new ElevatedButtonThemeData(variant: StyleVariant.Material3);
        var expressive = new ElevatedButtonThemeData(variant: StyleVariant.Material3Expressive);

        Assert.Equal(StyleVariant.Material3, material3.Variant);
        Assert.Equal(StyleVariant.Material3Expressive, expressive.Variant);
        Assert.Equal(material3, ElevatedButtonThemeData.Lerp(material3, expressive, 0.49));
        Assert.Equal(expressive, ElevatedButtonThemeData.Lerp(material3, expressive, 0.5));
        Assert.NotEqual(expressive, material3);
    }

    // Flutter: "ElevatedButtonThemeData hashCode, diagnostics, and lerp include variant"
    [DebugOnlyFact]
    public void ThemeData_HashCodeDiagnosticsAndLerpIncludeVariant()
    {
        var expressive = new ElevatedButtonThemeData(variant: StyleVariant.Material3Expressive);

        Assert.Equal(
            new ElevatedButtonThemeData(variant: StyleVariant.Material3Expressive).GetHashCode(),
            expressive.GetHashCode());
        Assert.NotEqual(new ElevatedButtonThemeData().GetHashCode(), expressive.GetHashCode());
        Assert.Equal(["variant: material3Expressive"], Descriptions(expressive));
        Assert.Null(ElevatedButtonThemeData.Lerp(null, expressive, 0.4)?.Variant);
        Assert.Equal(
            StyleVariant.Material3Expressive,
            ElevatedButtonThemeData.Lerp(null, expressive, 0.6)?.Variant);
    }

    // Flutter: "returns material3 when no theme specifies a variant"
    [Fact]
    public void VariantOf_ReturnsMaterial3WhenNoThemeSpecifiesAVariant() =>
        CheckVariant<StadiumBorder>(
            StyleVariant.Material3,
            theme: null,
            button => new ElevatedButtonTheme(new ElevatedButtonThemeData(CustomStyle), button));

    // Flutter: "returns the variant of ThemeData.elevatedButtonTheme"
    [Fact]
    public void VariantOf_ReturnsTheVariantOfThemeData() =>
        CheckVariant<RoundedRectangleBorder>(StyleVariant.Material3Expressive, M3ETheme(), button => button);

    // Flutter: "a nested ElevatedButtonTheme without a variant inherits it from an ElevatedButtonTheme"
    [Fact]
    public void VariantOf_NestedThemeInheritsTheVariantOfTheOuterTheme() =>
        CheckVariant<RoundedRectangleBorder>(
            StyleVariant.Material3Expressive,
            theme: null,
            button => new ElevatedButtonTheme(
                new ElevatedButtonThemeData(variant: StyleVariant.Material3Expressive),
                new ElevatedButtonTheme(new ElevatedButtonThemeData(CustomStyle), button)));

    // Flutter: "an ElevatedButtonTheme without a variant inherits it from ThemeData.elevatedButtonTheme"
    [Fact]
    public void VariantOf_ThemeInheritsTheVariantOfThemeData() =>
        CheckVariant<RoundedRectangleBorder>(
            StyleVariant.Material3Expressive,
            M3ETheme(),
            button => new ElevatedButtonTheme(new ElevatedButtonThemeData(CustomStyle), button));

    // Flutter: "an explicit variant overrides the variant of the ancestors"
    [Fact]
    public void VariantOf_ExplicitVariantOverridesTheAncestors() =>
        CheckVariant<StadiumBorder>(
            StyleVariant.Material3,
            theme: null,
            button => new ElevatedButtonTheme(
                new ElevatedButtonThemeData(variant: StyleVariant.Material3Expressive),
                new ElevatedButtonTheme(
                    new ElevatedButtonThemeData(CustomStyle, StyleVariant.Material3),
                    button)));

    // Flutter: "an enclosing ElevatedButtonTheme takes precedence over a closer Theme"
    [Fact]
    public void VariantOf_EnclosingThemeTakesPrecedenceOverACloserThemeData() =>
        CheckVariant<RoundedRectangleBorder>(
            StyleVariant.Material3Expressive,
            theme: null,
            button => new ElevatedButtonTheme(
                new ElevatedButtonThemeData(variant: StyleVariant.Material3Expressive),
                new Theme(
                    new ThemeData(
                        elevatedButtonTheme: new ElevatedButtonThemeData(variant: StyleVariant.Material3)),
                    button)));

    // Flutter: "ElevatedButton is rebuilt when an ElevatedButtonTheme above the closest one changes"
    [Fact]
    public void RebuildsWhenAThemeAboveTheClosestOneChanges()
    {
        using var tester = new FrameworkDartTester();
        using var variant = new ValueNotifier<StyleVariant?>(StyleVariant.Material3Expressive);
        tester.PumpWidget(new MaterialApp(home: new Center(child: new ValueListenableBuilder<StyleVariant?>(
            variant,
            // The child is one instance, so it is only rebuilt through its dependency on the outer theme.
            child: new ElevatedButtonTheme(new ElevatedButtonThemeData(CustomStyle), SquareButton),
            builder: (_, value, child) =>
                new ElevatedButtonTheme(new ElevatedButtonThemeData(variant: value), child!)))));
        Assert.IsType<RoundedRectangleBorder>(KeyedButtonShape(tester));

        variant.Value = StyleVariant.Material3;
        tester.PumpAndSettle();
        Assert.IsType<StadiumBorder>(KeyedButtonShape(tester));
    }

    // Flutter: "ElevatedButton.icon uses the inherited variant for the icon-label gap"
    [Fact]
    public void IconUsesTheInheritedVariantForTheIconLabelGap()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: new ElevatedButtonTheme(
            new ElevatedButtonThemeData(variant: StyleVariant.Material3Expressive),
            new ElevatedButtonTheme(
                new ElevatedButtonThemeData(CustomStyle),
                IconButtonOf(new ButtonStyle(SizeVariant: ButtonSizeVariant.Large)))))));

        // Large Material 3 Expressive buttons have a 12 pixel gap between the icon and the label.
        // Material 3 uses 8 pixels.
        Assert.Equal(12.0, tester.Widget<Row>(ButtonRow()).Spacing);
    }

    private static void OnPressed()
    {
    }

    private static ThemeData M3ETheme(ButtonStyle? style = null) => new(
        elevatedButtonTheme: new ElevatedButtonThemeData(style, StyleVariant.Material3Expressive));

    private static Widget Expressive(Widget button) =>
        new MaterialApp(theme: M3ETheme(), home: new Center(child: button));

    private static ElevatedButton IconButtonOf(ButtonStyle? style) => ElevatedButton.Icon(
        style: style,
        onPressed: OnPressed,
        icon: new Icon(Icons.Add),
        label: new Text("Button"));

    private static Finder ButtonMaterial() =>
        Find.Descendant(of: Find.BySubtype<ElevatedButton>(), matching: Find.ByType<MaterialWidget>());

    private static Finder ButtonRow() =>
        Find.Descendant(of: Find.BySubtype<ElevatedButton>(), matching: Find.ByType<Row>());

    private static RoundedRectangleBorder Rounded(double radius) =>
        new(borderRadius: BorderRadius.Circular(radius));

    private static IReadOnlySet<WidgetState> States(params WidgetState[] states) => states.ToHashSet();

    private static ButtonStyle DefaultStyle(FrameworkDartTester tester, ElevatedButton button)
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
            variant = ElevatedButtonTheme.VariantOf(context);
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
