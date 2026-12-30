// Dart parity sources:
// material_ui/lib/src/outlined_button.dart
// material_ui/lib/src/outlined_button_theme.dart
// Ports the Material 3 Expressive and isSelected tests of outlined_button_test.dart and
// outlined_button_theme_test.dart (material_ui 1.14.0).

using Plumix.Foundation;
using Plumix.Material;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using MaterialWidget = Plumix.Material.Material;

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class OutlinedButtonM3EDartParityTests : IDisposable
{
    private static readonly ValueKey<string> ButtonKey = new("button");

    // A square outlined button uses a RoundedRectangleBorder in Material 3 Expressive. Material 3 ignores ShapeVariant
    // and uses a StadiumBorder.
    private static OutlinedButton SquareButton => new(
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

    public OutlinedButtonM3EDartParityTests()
    {
        FocusManager.Instance.ResetForTests();
    }

    public void Dispose()
    {
        FocusManager.Instance.ResetForTests();
    }

    // Flutter: "M3E OutlinedButton resolves selected and unselected colors"
    [Fact]
    public void ResolvesSelectedAndUnselectedColors()
    {
        using var tester = new FrameworkDartTester();
        MaterialWidget PumpMaterial(bool isSelected)
        {
            tester.PumpWidget(Expressive(ButtonOf(isSelected: isSelected)));
            return tester.Widget<MaterialWidget>(ButtonMaterial());
        }

        ColorScheme colors = M3ETheme().ColorScheme;
        MaterialWidget material = PumpMaterial(isSelected: false);
        Assert.Equal(MaterialColors.Transparent, material.Color);
        Assert.Equal(new BorderSide(colors.OutlineVariant), ((OutlinedBorder)material.Shape!).Side);

        material = PumpMaterial(isSelected: true);
        Assert.Equal(colors.InverseSurface, material.Color);
        Assert.Equal(BorderSide.None, ((OutlinedBorder)material.Shape!).Side);
    }

    // Flutter: "M3E OutlinedButton keeps size-specific padding when text scales"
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
                child: new Center(child: withIcon ? IconButtonOf(style) : ButtonOf(style))))));

        Padding padding = tester.Widget<Padding>(
            Find.Descendant(of: Find.ByType<OutlinedButton>(), matching: Find.ByType<Padding>()));
        Assert.Equal(EdgeInsets.Symmetric(horizontal: 24.0), padding.Insets);
    }

    // Flutter: "OutlinedButton isSelected exposes selected semantics"
    [Fact]
    public void IsSelectedExposesSelectedSemantics()
    {
        using var tester = new FrameworkDartTester();
        using var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new MaterialApp(home: new Center(child: ButtonOf(isSelected: true))));

        SemanticsMatchers.ExpectSemantics(
            Find.ByType<OutlinedButton>(),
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

    // Flutter: "M3E OutlinedButton.icon uses size-specific icon-label spacing"
    [Fact]
    public void IconUsesSizeSpecificIconLabelSpacing()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Expressive(IconButtonOf(new ButtonStyle(SizeVariant: ButtonSizeVariant.Large))));

        Assert.Equal(12.0, tester.Widget<Row>(ButtonRow()).Spacing);
    }

    // Flutter: "OutlinedButton.styleFrom supports M3E size and shape variants"
    [Fact]
    public void StyleFromSupportsSizeAndShapeVariants()
    {
        ButtonStyle style = OutlinedButton.StyleFrom(
            sizeVariant: ButtonSizeVariant.Large,
            shapeVariant: ButtonShapeVariant.Square);
        Assert.Equal(ButtonSizeVariant.Large, style.SizeVariant);
        Assert.Equal(ButtonShapeVariant.Square, style.ShapeVariant);

        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Expressive(ButtonOf(style)));

        Assert.Equal(96.0, tester.GetSize(Find.ByType<OutlinedButton>()).Height);
        Assert.Equal(Outlined(28.0, width: 2.0), tester.Widget<MaterialWidget>(ButtonMaterial()).Shape);
    }

    // Flutter: "uses size-specific height, icon size, label font size, and outline width"
    [Fact]
    public void UsesSizeSpecificHeightIconSizeLabelFontSizeAndOutlineWidth()
    {
        using var tester = new FrameworkDartTester();
        ThemeData theme = M3ETheme();
        // Font sizes of labelLarge, titleMedium, headlineSmall and headlineLarge.
        (ButtonSizeVariant Size, double Height, double IconSize, double FontSize, double OutlineWidth)[] expectations =
        [
            (ButtonSizeVariant.XSmall, 32.0, 20.0, 14.0, 1.0),
            (ButtonSizeVariant.Small, 40.0, 20.0, 14.0, 1.0),
            (ButtonSizeVariant.Medium, 56.0, 24.0, 16.0, 1.0),
            (ButtonSizeVariant.Large, 96.0, 32.0, 24.0, 2.0),
            (ButtonSizeVariant.XLarge, 136.0, 40.0, 32.0, 3.0),
        ];

        foreach ((ButtonSizeVariant size, double height, double iconSize, double fontSize, double outlineWidth)
                 in expectations)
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
            var shape = (OutlinedBorder)tester.Widget<MaterialWidget>(ButtonMaterial()).Shape!;
            Assert.Equal(outlineWidth, shape.Side.Width);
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
            home: new Center(child: ButtonOf(
                new ButtonStyle(SizeVariant: ButtonSizeVariant.XSmall, TapTargetSize: tapTargetSize),
                onPressed: () => pressCount += 1)));

        tester.PumpWidget(BuildApp());
        Assert.Equal(32.0, tester.GetSize(ButtonMaterial()).Height);
        Assert.Equal(48.0, tester.GetSize(Find.ByType<OutlinedButton>()).Height);

        // Taps just above and below the 32dp button still reach it.
        Offset center = tester.GetCenter(Find.ByType<OutlinedButton>());
        foreach (Offset offset in new[] { new Offset(0.0, 23.0), new Offset(0.0, -23.0) })
        {
            tester.TapAt(center + offset);
            tester.Pump();
        }

        Assert.Equal(2, pressCount);

        // An explicit tap target size in the style overrides the default.
        tester.PumpWidget(BuildApp(tapTargetSize: MaterialTapTargetSize.ShrinkWrap));
        Assert.Equal(32.0, tester.GetSize(Find.ByType<OutlinedButton>()).Height);
    }

    // Flutter: "ignores the theme visual density"
    [Fact]
    public void IgnoresTheThemeVisualDensity()
    {
        using var tester = new FrameworkDartTester();
        // Compact is the default density on desktop platforms.
        Widget BuildApp(VisualDensity? visualDensity = null) => new MaterialApp(
            theme: M3ETheme() with { VisualDensity = VisualDensity.Compact },
            home: new Center(child: ButtonOf(new ButtonStyle(VisualDensity: visualDensity))));

        tester.PumpWidget(BuildApp());
        Assert.Equal(40.0, tester.GetSize(ButtonMaterial()).Height);
        Assert.Equal(48.0, tester.GetSize(Find.ByType<OutlinedButton>()).Height);

        // An explicit visual density in the style overrides the default.
        tester.PumpWidget(BuildApp(visualDensity: VisualDensity.Compact));
        Assert.Equal(32.0, tester.GetSize(ButtonMaterial()).Height);
        Assert.Equal(40.0, tester.GetSize(Find.ByType<OutlinedButton>()).Height);
    }

    // Flutter: "resolves shapes for shape variants and states"
    [Fact]
    public void ResolvesShapesForShapeVariantsAndStates()
    {
        using var tester = new FrameworkDartTester();
        ButtonStyle StyleOf(ButtonShapeVariant? shapeVariant = null, bool? isSelected = null) => DefaultStyle(
            tester,
            ButtonOf(
                new ButtonStyle(SizeVariant: ButtonSizeVariant.Medium, ShapeVariant: shapeVariant),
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

    // Flutter: "resolves colors, outline, and elevation for each state"
    [Fact]
    public void ResolvesColorsOutlineAndElevationForEachState()
    {
        using var tester = new FrameworkDartTester();
        ButtonStyle style = DefaultStyle(tester, ButtonOf());
        ColorScheme colors = M3ETheme().ColorScheme;
        var outline = new BorderSide(colors.OutlineVariant);

        Assert.All(new[] { States(), Hovered, Focused, Pressed }, states =>
        {
            Assert.Equal(MaterialColors.Transparent, style.BackgroundColor!.Resolve(states));
            Assert.Equal(colors.OnSurfaceVariant, style.ForegroundColor!.Resolve(states));
            Assert.Equal(colors.OnSurfaceVariant, style.IconColor!.Resolve(states));
            Assert.Equal(outline, style.Side!.Resolve(states));
        });

        // The container stays transparent when disabled, because there is no disabled container token for buttons
        // that aren't selected.
        Assert.Equal(MaterialColors.Transparent, style.BackgroundColor!.Resolve(Disabled));
        Assert.Equal(colors.OnSurface.WithValues(alpha: 0.38), style.ForegroundColor!.Resolve(Disabled));
        Assert.Equal(colors.OnSurface.WithValues(alpha: 0.38), style.IconColor!.Resolve(Disabled));
        Assert.Equal(outline, style.Side!.Resolve(Disabled));

        Assert.Null(style.OverlayColor!.Resolve(States()));
        Assert.Equal(colors.OnSurfaceVariant.WithValues(alpha: 0.08), style.OverlayColor.Resolve(Hovered));
        Assert.Equal(colors.OnSurfaceVariant.WithValues(alpha: 0.1), style.OverlayColor.Resolve(Focused));
        Assert.Equal(colors.OnSurfaceVariant.WithValues(alpha: 0.1), style.OverlayColor.Resolve(Pressed));

        // A button that is not toggleable ignores the selected state.
        Assert.Equal(MaterialColors.Transparent, style.BackgroundColor.Resolve(Selected));
        Assert.Equal(outline, style.Side.Resolve(Selected));

        Assert.Equal(colors.Shadow, style.ShadowColor!.Resolve(States()));
        Assert.All(
            new[] { States(), Hovered, Focused, Pressed, Disabled },
            states => Assert.Equal(0.0, style.Elevation!.Resolve(states)));
    }

    // Flutter: "resolves selected and unselected colors when toggleable"
    [Fact]
    public void ResolvesSelectedAndUnselectedColorsWhenToggleable()
    {
        using var tester = new FrameworkDartTester();
        ButtonStyle style = DefaultStyle(tester, ButtonOf(isSelected: true));
        ColorScheme colors = M3ETheme().ColorScheme;
        var outline = new BorderSide(colors.OutlineVariant);

        Assert.Equal(colors.InverseSurface, style.BackgroundColor!.Resolve(Selected));
        Assert.Equal(colors.OnInverseSurface, style.ForegroundColor!.Resolve(Selected));
        Assert.Equal(colors.OnInverseSurface, style.IconColor!.Resolve(Selected));
        Assert.Equal(BorderSide.None, style.Side!.Resolve(Selected));
        Assert.Equal(
            colors.OnInverseSurface.WithValues(alpha: 0.08),
            style.OverlayColor!.Resolve(States(WidgetState.Selected, WidgetState.Hovered)));
        Assert.Equal(
            colors.OnInverseSurface.WithValues(alpha: 0.1),
            style.OverlayColor.Resolve(States(WidgetState.Selected, WidgetState.Pressed)));

        Assert.Equal(MaterialColors.Transparent, style.BackgroundColor.Resolve(States()));
        Assert.Equal(colors.OnSurfaceVariant, style.ForegroundColor.Resolve(States()));
        Assert.Equal(colors.OnSurfaceVariant, style.IconColor.Resolve(States()));
        Assert.Equal(outline, style.Side.Resolve(States()));
        Assert.Equal(colors.OnSurfaceVariant.WithValues(alpha: 0.08), style.OverlayColor.Resolve(Hovered));

        // Only selected toggle buttons have a disabled container color.
        IReadOnlySet<WidgetState> selectedAndDisabled = States(WidgetState.Selected, WidgetState.Disabled);
        Assert.Equal(colors.OnSurface.WithValues(alpha: 0.1), style.BackgroundColor.Resolve(selectedAndDisabled));
        Assert.Equal(BorderSide.None, style.Side.Resolve(selectedAndDisabled));
        Assert.Equal(MaterialColors.Transparent, style.BackgroundColor.Resolve(Disabled));
        Assert.Equal(outline, style.Side.Resolve(Disabled));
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
            home: new Center(child: ButtonOf(style)));

        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        Assert.Equal(96.0, tester.GetSize(ButtonMaterial()).Height);
        Assert.Equal(Outlined(28.0, width: 2.0), tester.Widget<MaterialWidget>(ButtonMaterial()).Shape);

        // The widget style overrides the theme style.
        tester.PumpWidget(BuildApp(new ButtonStyle(SizeVariant: ButtonSizeVariant.XSmall)));
        tester.PumpAndSettle();
        Assert.Equal(32.0, tester.GetSize(ButtonMaterial()).Height);
        Assert.Equal(Outlined(12.0), tester.Widget<MaterialWidget>(ButtonMaterial()).Shape);
    }

    // Flutter: "OutlinedButton.icon uses theme-level size for icon-label spacing"
    [Fact]
    public void IconUsesThemeLevelSizeForIconLabelSpacing()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            theme: M3ETheme(new ButtonStyle(SizeVariant: ButtonSizeVariant.XLarge)),
            home: new Center(child: IconButtonOf())));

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
                outlinedButtonTheme: new OutlinedButtonThemeData(variant: StyleVariant.Material3Expressive)),
            home: new Center(child: ButtonOf(new ButtonStyle(SizeVariant: ButtonSizeVariant.Large)))));
        tester.PumpAndSettle();

        Assert.Equal(36.0, tester.GetSize(ButtonMaterial()).Height);
        var shape = (RoundedRectangleBorder)tester.Widget<MaterialWidget>(ButtonMaterial()).Shape!;
        Assert.Equal(BorderRadius.Circular(4.0), shape.BorderRadius);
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
                home: new Center(child: SizedBox.Shrink(child: IconButtonOf(isSelected: true)))));
            // Let the theme change animation finish.
            tester.PumpAndSettle();
            Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<OutlinedButton>()));
        }
    }

    // Flutter: "OutlinedButton isSelected updates a provided statesController"
    [Fact]
    public void IsSelectedUpdatesAProvidedStatesController()
    {
        using var tester = new FrameworkDartTester();
        using var controller = new WidgetStatesController();
        void PumpButton(bool? isSelected) => tester.PumpWidget(new MaterialApp(home: new Center(
            child: new OutlinedButton(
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

    // Flutter: "OutlinedButton debugFillProperties includes selected"
    [DebugOnlyFact]
    public void DebugFillPropertiesIncludesSelected()
    {
        var button = new OutlinedButton(isSelected: true, onPressed: OnPressed, child: new Text("Button"));
        Assert.Contains("selected", Descriptions(button));
    }

    // Flutter: "OutlinedButtonThemeData supports Material style variants"
    [Fact]
    public void ThemeData_SupportsMaterialStyleVariants()
    {
        var material3 = new OutlinedButtonThemeData(variant: StyleVariant.Material3);
        var expressive = new OutlinedButtonThemeData(variant: StyleVariant.Material3Expressive);

        Assert.Equal(StyleVariant.Material3, material3.Variant);
        Assert.Equal(StyleVariant.Material3Expressive, expressive.Variant);
        Assert.Equal(material3, OutlinedButtonThemeData.Lerp(material3, expressive, 0.49));
        Assert.Equal(expressive, OutlinedButtonThemeData.Lerp(material3, expressive, 0.5));
        Assert.NotEqual(expressive, material3);
    }

    // Flutter: "OutlinedButtonThemeData hashCode, diagnostics, and lerp include variant"
    [DebugOnlyFact]
    public void ThemeData_HashCodeDiagnosticsAndLerpIncludeVariant()
    {
        var expressive = new OutlinedButtonThemeData(variant: StyleVariant.Material3Expressive);

        Assert.Equal(
            new OutlinedButtonThemeData(variant: StyleVariant.Material3Expressive).GetHashCode(),
            expressive.GetHashCode());
        Assert.NotEqual(new OutlinedButtonThemeData().GetHashCode(), expressive.GetHashCode());
        Assert.Equal(["variant: material3Expressive"], Descriptions(expressive));
        Assert.Null(OutlinedButtonThemeData.Lerp(null, expressive, 0.4)?.Variant);
        Assert.Equal(
            StyleVariant.Material3Expressive,
            OutlinedButtonThemeData.Lerp(null, expressive, 0.6)?.Variant);
    }

    // Flutter: "returns material3 when no theme specifies a variant"
    [Fact]
    public void VariantOf_ReturnsMaterial3WhenNoThemeSpecifiesAVariant() =>
        CheckVariant<StadiumBorder>(
            StyleVariant.Material3,
            theme: null,
            button => new OutlinedButtonTheme(new OutlinedButtonThemeData(CustomStyle), button));

    // Flutter: "returns the variant of ThemeData.outlinedButtonTheme"
    [Fact]
    public void VariantOf_ReturnsTheVariantOfThemeData() =>
        CheckVariant<RoundedRectangleBorder>(StyleVariant.Material3Expressive, M3ETheme(), button => button);

    // Flutter: "a nested OutlinedButtonTheme without a variant inherits it from an OutlinedButtonTheme"
    [Fact]
    public void VariantOf_NestedThemeInheritsTheVariantOfTheOuterTheme() =>
        CheckVariant<RoundedRectangleBorder>(
            StyleVariant.Material3Expressive,
            theme: null,
            button => new OutlinedButtonTheme(
                new OutlinedButtonThemeData(variant: StyleVariant.Material3Expressive),
                new OutlinedButtonTheme(new OutlinedButtonThemeData(CustomStyle), button)));

    // Flutter: "an OutlinedButtonTheme without a variant inherits it from ThemeData.outlinedButtonTheme"
    [Fact]
    public void VariantOf_ThemeInheritsTheVariantOfThemeData() =>
        CheckVariant<RoundedRectangleBorder>(
            StyleVariant.Material3Expressive,
            M3ETheme(),
            button => new OutlinedButtonTheme(new OutlinedButtonThemeData(CustomStyle), button));

    // Flutter: "an explicit variant overrides the variant of the ancestors"
    [Fact]
    public void VariantOf_ExplicitVariantOverridesTheAncestors() =>
        CheckVariant<StadiumBorder>(
            StyleVariant.Material3,
            theme: null,
            button => new OutlinedButtonTheme(
                new OutlinedButtonThemeData(variant: StyleVariant.Material3Expressive),
                new OutlinedButtonTheme(
                    new OutlinedButtonThemeData(CustomStyle, StyleVariant.Material3),
                    button)));

    // Flutter: "an enclosing OutlinedButtonTheme takes precedence over a closer Theme"
    [Fact]
    public void VariantOf_EnclosingThemeTakesPrecedenceOverACloserThemeData() =>
        CheckVariant<RoundedRectangleBorder>(
            StyleVariant.Material3Expressive,
            theme: null,
            button => new OutlinedButtonTheme(
                new OutlinedButtonThemeData(variant: StyleVariant.Material3Expressive),
                new Theme(
                    new ThemeData(
                        outlinedButtonTheme: new OutlinedButtonThemeData(variant: StyleVariant.Material3)),
                    button)));

    // Flutter: "OutlinedButton is rebuilt when an OutlinedButtonTheme above the closest one changes"
    [Fact]
    public void RebuildsWhenAThemeAboveTheClosestOneChanges()
    {
        using var tester = new FrameworkDartTester();
        using var variant = new ValueNotifier<StyleVariant?>(StyleVariant.Material3Expressive);
        tester.PumpWidget(new MaterialApp(home: new Center(child: new ValueListenableBuilder<StyleVariant?>(
            variant,
            // The child is one instance, so it is only rebuilt through its dependency on the outer theme.
            child: new OutlinedButtonTheme(new OutlinedButtonThemeData(CustomStyle), SquareButton),
            builder: (_, value, child) =>
                new OutlinedButtonTheme(new OutlinedButtonThemeData(variant: value), child!)))));
        Assert.IsType<RoundedRectangleBorder>(KeyedButtonShape(tester));

        variant.Value = StyleVariant.Material3;
        tester.PumpAndSettle();
        Assert.IsType<StadiumBorder>(KeyedButtonShape(tester));
    }

    // Flutter: "OutlinedButton.icon uses the inherited variant for the icon-label gap"
    [Fact]
    public void IconUsesTheInheritedVariantForTheIconLabelGap()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: new OutlinedButtonTheme(
            new OutlinedButtonThemeData(variant: StyleVariant.Material3Expressive),
            new OutlinedButtonTheme(
                new OutlinedButtonThemeData(CustomStyle),
                IconButtonOf(new ButtonStyle(SizeVariant: ButtonSizeVariant.Large)))))));

        // Large Material 3 Expressive buttons have a 12 pixel gap between the icon and the label.
        // Material 3 uses 8 pixels.
        Assert.Equal(12.0, tester.Widget<Row>(ButtonRow()).Spacing);
    }

    private static void OnPressed()
    {
    }

    private static OutlinedButton ButtonOf(
        ButtonStyle? style = null,
        Action? onPressed = null,
        bool? isSelected = null) => new(
            style: style,
            onPressed: onPressed ?? OnPressed,
            isSelected: isSelected,
            child: new Text("Button"));

    private static OutlinedButton IconButtonOf(ButtonStyle? style = null, bool? isSelected = null) =>
        OutlinedButton.Icon(
            style: style,
            onPressed: OnPressed,
            isSelected: isSelected,
            icon: new Icon(Icons.Add),
            label: new Text("Button"));

    private static RoundedRectangleBorder Outlined(double radius, double width = 1.0) => new(
        side: new BorderSide(M3ETheme().ColorScheme.OutlineVariant, width),
        borderRadius: BorderRadius.Circular(radius));

    private static ThemeData M3ETheme(ButtonStyle? style = null) => new(
        outlinedButtonTheme: new OutlinedButtonThemeData(style, StyleVariant.Material3Expressive));

    private static Widget Expressive(Widget button) =>
        new MaterialApp(theme: M3ETheme(), home: new Center(child: button));

    private static Finder ButtonMaterial() =>
        Find.Descendant(of: Find.ByType<OutlinedButton>(), matching: Find.ByType<MaterialWidget>());

    private static Finder ButtonRow() =>
        Find.Descendant(of: Find.ByType<OutlinedButton>(), matching: Find.ByType<Row>());

    private static RoundedRectangleBorder Rounded(double radius) =>
        new(borderRadius: BorderRadius.Circular(radius));

    private static IReadOnlySet<WidgetState> States(params WidgetState[] states) => states.ToHashSet();

    private static ButtonStyle DefaultStyle(FrameworkDartTester tester, OutlinedButton button)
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
            variant = OutlinedButtonTheme.VariantOf(context);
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
