// Dart parity sources:
// material_ui/lib/src/text_button.dart
// material_ui/lib/src/text_button_theme.dart
// Ports the Material 3 Expressive tests of text_button_test.dart and
// text_button_theme_test.dart (material_ui 1.14.0).

using Plumix.Foundation;
using Plumix.Material;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using MaterialWidget = Plumix.Material.Material;

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class TextButtonM3EDartParityTests : IDisposable
{
    private static readonly ValueKey<string> ButtonKey = new("button");

    // A square text button uses a RoundedRectangleBorder in Material 3 Expressive. Material 3 ignores ShapeVariant
    // and uses a StadiumBorder.
    private static TextButton SquareButton => new(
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

    public TextButtonM3EDartParityTests()
    {
        FocusManager.Instance.ResetForTests();
    }

    public void Dispose()
    {
        FocusManager.Instance.ResetForTests();
    }

    // Flutter: "M3E TextButton keeps size-specific padding when text scales"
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
            Find.Descendant(of: Find.ByType<TextButton>(), matching: Find.ByType<Padding>()));
        Assert.Equal(EdgeInsets.Symmetric(horizontal: 24.0), padding.Insets);
    }

    // Flutter: "M3E TextButton.icon uses size-specific icon-label spacing"
    [Fact]
    public void IconUsesSizeSpecificIconLabelSpacing()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Expressive(IconButtonOf(new ButtonStyle(SizeVariant: ButtonSizeVariant.Large))));

        Assert.Equal(12.0, tester.Widget<Row>(ButtonRow()).Spacing);
    }

    // Flutter: "TextButton.styleFrom supports M3E size and shape variants"
    [Fact]
    public void StyleFromSupportsSizeAndShapeVariants()
    {
        ButtonStyle style = TextButton.StyleFrom(
            sizeVariant: ButtonSizeVariant.Large,
            shapeVariant: ButtonShapeVariant.Square);
        Assert.Equal(ButtonSizeVariant.Large, style.SizeVariant);
        Assert.Equal(ButtonShapeVariant.Square, style.ShapeVariant);

        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Expressive(new TextButton(style: style, onPressed: OnPressed, child: new Text("Button"))));

        Assert.Equal(96.0, tester.GetSize(Find.ByType<TextButton>()).Height);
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
            home: new Center(child: ButtonOf(
                new ButtonStyle(SizeVariant: ButtonSizeVariant.XSmall, TapTargetSize: tapTargetSize),
                onPressed: () => pressCount += 1)));

        tester.PumpWidget(BuildApp());
        Assert.Equal(32.0, tester.GetSize(ButtonMaterial()).Height);
        Assert.Equal(48.0, tester.GetSize(Find.ByType<TextButton>()).Height);

        // Taps just above and below the 32dp button still reach it.
        Offset center = tester.GetCenter(Find.ByType<TextButton>());
        foreach (Offset offset in new[] { new Offset(0.0, 23.0), new Offset(0.0, -23.0) })
        {
            tester.TapAt(center + offset);
            tester.Pump();
        }

        Assert.Equal(2, pressCount);

        // An explicit tap target size in the style overrides the default.
        tester.PumpWidget(BuildApp(tapTargetSize: MaterialTapTargetSize.ShrinkWrap));
        Assert.Equal(32.0, tester.GetSize(Find.ByType<TextButton>()).Height);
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
        Assert.Equal(48.0, tester.GetSize(Find.ByType<TextButton>()).Height);

        // An explicit visual density in the style overrides the default.
        tester.PumpWidget(BuildApp(visualDensity: VisualDensity.Compact));
        Assert.Equal(32.0, tester.GetSize(ButtonMaterial()).Height);
        Assert.Equal(40.0, tester.GetSize(Find.ByType<TextButton>()).Height);
    }

    // Flutter: "resolves shapes for shape variants and states"
    [Fact]
    public void ResolvesShapesForShapeVariantsAndStates()
    {
        using var tester = new FrameworkDartTester();
        ButtonStyle StyleOf(ButtonShapeVariant? shapeVariant = null) => DefaultStyle(
            tester,
            ButtonOf(
                new ButtonStyle(SizeVariant: ButtonSizeVariant.Medium, ShapeVariant: shapeVariant)));

        ButtonStyle style = StyleOf();
        Assert.Equal(new StadiumBorder(), style.Shape!.Resolve(States()));
        Assert.Equal(Rounded(12.0), style.Shape.Resolve(Pressed));

        style = StyleOf(ButtonShapeVariant.Square);
        Assert.Equal(Rounded(16.0), style.Shape!.Resolve(States()));
        Assert.Equal(Rounded(12.0), style.Shape.Resolve(Pressed));

        // Text buttons have no selected shape.
        Assert.Equal(Rounded(16.0), style.Shape.Resolve(Selected));
    }

    // Flutter: "resolves colors and elevation for each state"
    [Fact]
    public void ResolvesColorsAndElevationForEachState()
    {
        using var tester = new FrameworkDartTester();
        ButtonStyle style = DefaultStyle(tester, ButtonOf());
        ColorScheme colors = M3ETheme().ColorScheme;

        Assert.All(new[] { States(), Hovered, Focused, Pressed }, states =>
        {
            Assert.Equal(MaterialColors.Transparent, style.BackgroundColor!.Resolve(states));
            Assert.Equal(colors.Primary, style.ForegroundColor!.Resolve(states));
            Assert.Equal(colors.Primary, style.IconColor!.Resolve(states));
        });

        Assert.Equal(colors.OnSurface.WithValues(alpha: 0.1), style.BackgroundColor!.Resolve(Disabled));
        Assert.Equal(colors.OnSurface.WithValues(alpha: 0.38), style.ForegroundColor!.Resolve(Disabled));
        Assert.Equal(colors.OnSurface.WithValues(alpha: 0.38), style.IconColor!.Resolve(Disabled));
        Assert.Null(style.Side);

        Assert.Null(style.OverlayColor!.Resolve(States()));
        Assert.Equal(colors.Primary.WithValues(alpha: 0.08), style.OverlayColor.Resolve(Hovered));
        Assert.Equal(colors.Primary.WithValues(alpha: 0.1), style.OverlayColor.Resolve(Focused));
        Assert.Equal(colors.Primary.WithValues(alpha: 0.1), style.OverlayColor.Resolve(Pressed));

        // Text buttons have no selected colors.
        Assert.Equal(MaterialColors.Transparent, style.BackgroundColor.Resolve(Selected));
        Assert.Equal(colors.Primary, style.ForegroundColor.Resolve(Selected));

        Assert.Equal(colors.Shadow, style.ShadowColor!.Resolve(States()));
        Assert.All(
            new[] { States(), Hovered, Focused, Pressed, Disabled },
            states => Assert.Equal(0.0, style.Elevation!.Resolve(states)));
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
        Assert.Equal(Rounded(28.0), tester.Widget<MaterialWidget>(ButtonMaterial()).Shape);

        // The widget style overrides the theme style.
        tester.PumpWidget(BuildApp(new ButtonStyle(SizeVariant: ButtonSizeVariant.XSmall)));
        tester.PumpAndSettle();
        Assert.Equal(32.0, tester.GetSize(ButtonMaterial()).Height);
        Assert.Equal(Rounded(12.0), tester.Widget<MaterialWidget>(ButtonMaterial()).Shape);
    }

    // Flutter: "TextButton.icon uses theme-level size for icon-label spacing"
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
                textButtonTheme: new TextButtonThemeData(variant: StyleVariant.Material3Expressive)),
            home: new Center(child: ButtonOf(new ButtonStyle(SizeVariant: ButtonSizeVariant.Large)))));
        tester.PumpAndSettle();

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
                home: new Center(child: SizedBox.Shrink(child: IconButtonOf()))));
            // Let the theme change animation finish.
            tester.PumpAndSettle();
            Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<TextButton>()));
        }
    }

    // Flutter: "MenuItemButton keeps its own style"
    [Fact]
    public void MenuItemButtonKeepsItsOwnStyle()
    {
        using var tester = new FrameworkDartTester();
        (Size, Color?, ShapeBorder?, EdgeInsetsGeometry) MenuItem(bool expressive)
        {
            tester.PumpWidget(new MaterialApp(
                theme: expressive ? M3ETheme() : new ThemeData(),
                home: new Center(child: new MenuItemButton(onPressed: OnPressed, child: new Text("Item")))));
            // Let the theme change animation finish.
            tester.PumpAndSettle();
            Finder button = Find.Descendant(of: Find.ByType<MenuItemButton>(), matching: Find.ByType<TextButton>());
            MaterialWidget material = tester.Widget<MaterialWidget>(
                Find.Descendant(of: button, matching: Find.ByType<MaterialWidget>()));
            Padding padding = tester.Widget<Padding>(
                Find.Descendant(of: button, matching: Find.ByType<Padding>()).First);
            return (tester.GetSize(button), material.Color, material.Shape, padding.Insets);
        }

        // MenuItemButton passes its complete style to the TextButton that it builds, so the Material 3 Expressive
        // TextButton defaults don't change the menu item.
        Assert.Equal(MenuItem(expressive: false), MenuItem(expressive: true));
    }

    // Flutter: "TextButtonThemeData supports Material style variants"
    [Fact]
    public void ThemeData_SupportsMaterialStyleVariants()
    {
        var material3 = new TextButtonThemeData(variant: StyleVariant.Material3);
        var expressive = new TextButtonThemeData(variant: StyleVariant.Material3Expressive);

        Assert.Equal(StyleVariant.Material3, material3.Variant);
        Assert.Equal(StyleVariant.Material3Expressive, expressive.Variant);
        Assert.Equal(material3, TextButtonThemeData.Lerp(material3, expressive, 0.49));
        Assert.Equal(expressive, TextButtonThemeData.Lerp(material3, expressive, 0.5));
        Assert.NotEqual(expressive, material3);
    }

    // Flutter: "TextButtonThemeData hashCode, diagnostics, and lerp include variant"
    [DebugOnlyFact]
    public void ThemeData_HashCodeDiagnosticsAndLerpIncludeVariant()
    {
        var expressive = new TextButtonThemeData(variant: StyleVariant.Material3Expressive);

        Assert.Equal(
            new TextButtonThemeData(variant: StyleVariant.Material3Expressive).GetHashCode(),
            expressive.GetHashCode());
        Assert.NotEqual(new TextButtonThemeData().GetHashCode(), expressive.GetHashCode());
        Assert.Equal(["variant: material3Expressive"], Descriptions(expressive));
        Assert.Null(TextButtonThemeData.Lerp(null, expressive, 0.4)?.Variant);
        Assert.Equal(
            StyleVariant.Material3Expressive,
            TextButtonThemeData.Lerp(null, expressive, 0.6)?.Variant);
    }

    // Flutter: "returns material3 when no theme specifies a variant"
    [Fact]
    public void VariantOf_ReturnsMaterial3WhenNoThemeSpecifiesAVariant() =>
        CheckVariant<StadiumBorder>(
            StyleVariant.Material3,
            theme: null,
            button => new TextButtonTheme(new TextButtonThemeData(CustomStyle), button));

    // Flutter: "returns the variant of ThemeData.textButtonTheme"
    [Fact]
    public void VariantOf_ReturnsTheVariantOfThemeData() =>
        CheckVariant<RoundedRectangleBorder>(StyleVariant.Material3Expressive, M3ETheme(), button => button);

    // Flutter: "a nested TextButtonTheme without a variant inherits it from a TextButtonTheme"
    [Fact]
    public void VariantOf_NestedThemeInheritsTheVariantOfTheOuterTheme() =>
        CheckVariant<RoundedRectangleBorder>(
            StyleVariant.Material3Expressive,
            theme: null,
            button => new TextButtonTheme(
                new TextButtonThemeData(variant: StyleVariant.Material3Expressive),
                new TextButtonTheme(new TextButtonThemeData(CustomStyle), button)));

    // Flutter: "a TextButtonTheme without a variant inherits it from ThemeData.textButtonTheme"
    [Fact]
    public void VariantOf_ThemeInheritsTheVariantOfThemeData() =>
        CheckVariant<RoundedRectangleBorder>(
            StyleVariant.Material3Expressive,
            M3ETheme(),
            button => new TextButtonTheme(new TextButtonThemeData(CustomStyle), button));

    // Flutter: "an explicit variant overrides the variant of the ancestors"
    [Fact]
    public void VariantOf_ExplicitVariantOverridesTheAncestors() =>
        CheckVariant<StadiumBorder>(
            StyleVariant.Material3,
            theme: null,
            button => new TextButtonTheme(
                new TextButtonThemeData(variant: StyleVariant.Material3Expressive),
                new TextButtonTheme(
                    new TextButtonThemeData(CustomStyle, StyleVariant.Material3),
                    button)));

    // Flutter: "an enclosing TextButtonTheme takes precedence over a closer Theme"
    [Fact]
    public void VariantOf_EnclosingThemeTakesPrecedenceOverACloserThemeData() =>
        CheckVariant<RoundedRectangleBorder>(
            StyleVariant.Material3Expressive,
            theme: null,
            button => new TextButtonTheme(
                new TextButtonThemeData(variant: StyleVariant.Material3Expressive),
                new Theme(
                    new ThemeData(
                        textButtonTheme: new TextButtonThemeData(variant: StyleVariant.Material3)),
                    button)));

    // Flutter: "TextButton is rebuilt when a TextButtonTheme above the closest one changes"
    [Fact]
    public void RebuildsWhenAThemeAboveTheClosestOneChanges()
    {
        using var tester = new FrameworkDartTester();
        using var variant = new ValueNotifier<StyleVariant?>(StyleVariant.Material3Expressive);
        tester.PumpWidget(new MaterialApp(home: new Center(child: new ValueListenableBuilder<StyleVariant?>(
            variant,
            // The child is one instance, so it is only rebuilt through its dependency on the outer theme.
            child: new TextButtonTheme(new TextButtonThemeData(CustomStyle), SquareButton),
            builder: (_, value, child) =>
                new TextButtonTheme(new TextButtonThemeData(variant: value), child!)))));
        Assert.IsType<RoundedRectangleBorder>(KeyedButtonShape(tester));

        variant.Value = StyleVariant.Material3;
        tester.PumpAndSettle();
        Assert.IsType<StadiumBorder>(KeyedButtonShape(tester));
    }

    // Flutter: "TextButton.icon uses the inherited variant for the icon-label gap"
    [Fact]
    public void IconUsesTheInheritedVariantForTheIconLabelGap()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: new TextButtonTheme(
            new TextButtonThemeData(variant: StyleVariant.Material3Expressive),
            new TextButtonTheme(
                new TextButtonThemeData(CustomStyle),
                IconButtonOf(new ButtonStyle(SizeVariant: ButtonSizeVariant.Large)))))));

        // Large Material 3 Expressive buttons have a 12 pixel gap between the icon and the label.
        // Material 3 uses 8 pixels.
        Assert.Equal(12.0, tester.Widget<Row>(ButtonRow()).Spacing);
    }

    private static void OnPressed()
    {
    }

    private static TextButton ButtonOf(
        ButtonStyle? style = null,
        Action? onPressed = null) => new(
            style: style,
            onPressed: onPressed ?? OnPressed,
            child: new Text("Button"));

    private static TextButton IconButtonOf(ButtonStyle? style = null) => TextButton.Icon(
        style: style,
        onPressed: OnPressed,
        icon: new Icon(Icons.Add),
        label: new Text("Button"));

    private static ThemeData M3ETheme(ButtonStyle? style = null) => new(
        textButtonTheme: new TextButtonThemeData(style, StyleVariant.Material3Expressive));

    private static Widget Expressive(Widget button) =>
        new MaterialApp(theme: M3ETheme(), home: new Center(child: button));

    private static Finder ButtonMaterial() =>
        Find.Descendant(of: Find.ByType<TextButton>(), matching: Find.ByType<MaterialWidget>());

    private static Finder ButtonRow() =>
        Find.Descendant(of: Find.ByType<TextButton>(), matching: Find.ByType<Row>());

    private static RoundedRectangleBorder Rounded(double radius) =>
        new(borderRadius: BorderRadius.Circular(radius));

    private static IReadOnlySet<WidgetState> States(params WidgetState[] states) => states.ToHashSet();

    private static ButtonStyle DefaultStyle(FrameworkDartTester tester, TextButton button)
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
            variant = TextButtonTheme.VariantOf(context);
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
