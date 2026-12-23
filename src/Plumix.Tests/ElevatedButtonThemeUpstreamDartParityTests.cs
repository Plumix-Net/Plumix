using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/elevated_button_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class ElevatedButtonThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    private static TextStyle IconStyle(FrameworkDartTester tester, IconData icon)
    {
        RichText iconRichText = tester.Widget<RichText>(Find.Descendant(
            of: Find.ByIcon(icon),
            matching: Find.ByType<RichText>()));
        return iconRichText.Text.Style!;
    }

    [Fact(DisplayName = "ElevatedButtonThemeData lerp special cases")]
    public void ElevatedButtonThemeDataLerpSpecialCases()
    {
        Assert.Null(ElevatedButtonThemeData.Lerp(null, null, 0));
        var data = new ElevatedButtonThemeData();
        Assert.True(ReferenceEquals(ElevatedButtonThemeData.Lerp(data, data, 0.5), data));
    }

    [Fact(DisplayName = "Material3: Passing no ElevatedButtonTheme returns defaults")]
    public void Material3PassingNoElevatedButtonThemeReturnsDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var colorScheme = ColorScheme.Light();
        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: colorScheme),
            home: new Scaffold(body: new Center(child: new ElevatedButton(
                onPressed: () => { },
                child: new Text("button"))))));

        Finder buttonMaterial = Find.Descendant(
            of: Find.ByType<ElevatedButton>(),
            matching: Find.ByType<Material.Material>());

        Material.Material material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.Null(material.BorderRadius);
        Assert.Equal(colorScheme.Surface, material.Color);
        Assert.Equal(1.0, material.Elevation);
        Assert.Equal(colorScheme.Shadow, material.ShadowColor);
        Assert.Equal(new StadiumBorder(), material.Shape);
        Assert.Equal(colorScheme.Primary, material.TextStyle!.Color);
        Assert.Equal("Roboto", material.TextStyle!.FontFamily);
        Assert.Equal(14.0, material.TextStyle!.FontSize);
        Assert.Equal(FontWeight.W500, material.TextStyle!.FontWeight);

        Align align = tester.FirstWidget<Align>(Find.Ancestor(
            of: Find.Text("button"),
            matching: Find.ByType<Align>()));
        Assert.Equal(Alignment.Center, align.Alignment);
    }

    [Fact(DisplayName = "Material2: Passing no ElevatedButtonTheme returns defaults")]
    public void Material2PassingNoElevatedButtonThemeReturnsDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var colorScheme = ColorScheme.Light();
        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: colorScheme, useMaterial3: false),
            home: new Scaffold(body: new Center(child: new ElevatedButton(
                onPressed: () => { },
                child: new Text("button"))))));

        Finder buttonMaterial = Find.Descendant(
            of: Find.ByType<ElevatedButton>(),
            matching: Find.ByType<Material.Material>());

        Material.Material material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.Null(material.BorderRadius);
        Assert.Equal(colorScheme.Primary, material.Color);
        Assert.Equal(2.0, material.Elevation);
        Assert.Equal(new Color(0xff000000), material.ShadowColor);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(4.0))),
            material.Shape);
        Assert.Equal(colorScheme.OnPrimary, material.TextStyle!.Color);
        Assert.Equal("Roboto", material.TextStyle!.FontFamily);
        Assert.Equal(14.0, material.TextStyle!.FontSize);
        Assert.Equal(FontWeight.W500, material.TextStyle!.FontWeight);

        Align align = tester.FirstWidget<Align>(Find.Ancestor(
            of: Find.Text("button"),
            matching: Find.ByType<Align>()));
        Assert.Equal(Alignment.Center, align.Alignment);
    }

    private static readonly Color ForegroundColor = new(0xff000001);

    private static readonly Color BackgroundColor = new(0xff000002);

    private static readonly Color DisabledColor = new(0xff000003);

    private static readonly Color ShadowColor = new(0xff000004);

    private static readonly double Elevation = 1;

    private static readonly TextStyle TextStyle = new(FontSize: 12.0);

    private static readonly EdgeInsets Padding = EdgeInsets.All(3);

    private static readonly Size MinimumSize = new(200, 200);

    private static readonly BorderSide Side = new(color: MaterialColors.Green, width: 2);

    private static readonly OutlinedBorder Shape = new RoundedRectangleBorder(
        side: Side,
        borderRadius: BorderRadius.All(Radius.Circular(2)));

    private static readonly MouseCursor EnabledMouseCursor = SystemMouseCursors.Text;

    private static readonly MouseCursor DisabledMouseCursor = SystemMouseCursors.Grab;

    private static readonly MaterialTapTargetSize TapTargetSize = MaterialTapTargetSize.ShrinkWrap;

    private static readonly TimeSpan AnimationDuration = Ms(25);

    private static readonly bool EnableFeedback = false;

    private static readonly Alignment Alignment = Alignment.CenterLeft;

    private static readonly ButtonStyle Style = ElevatedButton.StyleFrom(
        foregroundColor: ForegroundColor,
        disabledForegroundColor: DisabledColor,
        backgroundColor: BackgroundColor,
        disabledBackgroundColor: DisabledColor,
        shadowColor: ShadowColor,
        elevation: Elevation,
        textStyle: TextStyle,
        padding: Padding,
        minimumSize: MinimumSize,
        side: Side,
        shape: Shape,
        enabledMouseCursor: EnabledMouseCursor,
        disabledMouseCursor: DisabledMouseCursor,
        tapTargetSize: TapTargetSize,
        animationDuration: AnimationDuration,
        enableFeedback: EnableFeedback,
        alignment: Alignment);

    private static Widget BuildFrame(
        ButtonStyle? buttonStyle = null,
        ButtonStyle? themeStyle = null,
        ButtonStyle? overallStyle = null)
    {
        Widget child = new Builder(builder: _ =>
        {
            return new ElevatedButton(style: buttonStyle, onPressed: () => { }, child: new Text("button"));
        });
        return new MaterialApp(
            theme: (ThemeData.From(useMaterial3: false, colorScheme: ColorScheme.Light()) with
            {
                ElevatedButtonTheme = new ElevatedButtonThemeData(style: overallStyle)
            }),
            home: new Scaffold(body: new Center(child: themeStyle is null
                ? child
                : new ElevatedButtonTheme(data: new ElevatedButtonThemeData(style: themeStyle), child: child))));
    }

    private static readonly Finder FindMaterial = Find.Descendant(
        of: Find.ByType<ElevatedButton>(),
        matching: Find.ByType<Material.Material>());

    private static readonly Finder FindInkWell = Find.Descendant(
        of: Find.ByType<ElevatedButton>(),
        matching: Find.ByType<InkWell>());

    private static readonly IReadOnlySet<WidgetState> Enabled = new HashSet<WidgetState>();

    private static readonly IReadOnlySet<WidgetState> Disabled = new HashSet<WidgetState> { WidgetState.Disabled };

    private static readonly IReadOnlySet<WidgetState> Hovered = new HashSet<WidgetState> { WidgetState.Hovered };

    private static readonly IReadOnlySet<WidgetState> Focused = new HashSet<WidgetState> { WidgetState.Focused };

    private static readonly IReadOnlySet<WidgetState> Pressed = new HashSet<WidgetState> { WidgetState.Pressed };

    private static void CheckButton(FrameworkDartTester tester)
    {
        Material.Material material = tester.Widget<Material.Material>(FindMaterial);
        InkWell inkWell = tester.Widget<InkWell>(FindInkWell);
        Assert.Equal(ForegroundColor, material.TextStyle!.Color);
        Assert.Equal(12.0, material.TextStyle!.FontSize);
        Assert.Equal(BackgroundColor, material.Color);
        Assert.Equal(ShadowColor, material.ShadowColor);
        Assert.Equal(Elevation, material.Elevation);
        Assert.Equal(EnabledMouseCursor, WidgetStateProperty<MouseCursor>.ResolveAs(inkWell.MouseCursor!, Enabled));
        Assert.Equal(DisabledMouseCursor, WidgetStateProperty<MouseCursor>.ResolveAs(inkWell.MouseCursor!, Disabled));
        Assert.Equal(ForegroundColor.WithOpacity(0.08), inkWell.OverlayColor!.Resolve(Hovered));
        Assert.Equal(ForegroundColor.WithOpacity(0.1), inkWell.OverlayColor!.Resolve(Focused));
        Assert.Equal(ForegroundColor.WithOpacity(0.1), inkWell.OverlayColor!.Resolve(Pressed));
        Assert.Equal(EnableFeedback, inkWell.EnableFeedback);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Shape, material.Shape);
        Assert.Equal(AnimationDuration, material.AnimationDuration);
        Assert.Equal(new Size(200, 200), tester.GetSize(Find.ByType<ElevatedButton>()));
        Align align = tester.FirstWidget<Align>(Find.Ancestor(
            of: Find.Text("button"),
            matching: Find.ByType<Align>()));
        Assert.Equal(Alignment, align.Alignment);
    }

    [Fact(DisplayName = "Button style overrides defaults")]
    public void ButtonStyleOverridesDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(buttonStyle: Style));
        tester.PumpAndSettle(); // allow the animations to finish
        CheckButton(tester);
    }

    [Fact(DisplayName = "Button theme style overrides defaults")]
    public void ButtonThemeStyleOverridesDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(themeStyle: Style));
        tester.PumpAndSettle();
        CheckButton(tester);
    }

    [Fact(DisplayName = "Overall Theme button theme style overrides defaults")]
    public void OverallThemeButtonThemeStyleOverridesDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(overallStyle: Style));
        tester.PumpAndSettle();
        CheckButton(tester);
    }

    // Same as the previous tests with empty ButtonStyle's instead of null.
    [Fact(DisplayName = "Button style overrides defaults, empty theme and overall styles")]
    public void ButtonStyleOverridesDefaultsEmptyThemeAndOverallStyles()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(
            buttonStyle: Style,
            themeStyle: new ButtonStyle(),
            overallStyle: new ButtonStyle()));
        tester.PumpAndSettle(); // allow the animations to finish
        CheckButton(tester);
    }

    [Fact(DisplayName = "Button theme style overrides defaults, empty button and overall styles")]
    public void ButtonThemeStyleOverridesDefaultsEmptyButtonAndOverallStyles()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(
            buttonStyle: new ButtonStyle(),
            themeStyle: Style,
            overallStyle: new ButtonStyle()));
        tester.PumpAndSettle(); // allow the animations to finish
        CheckButton(tester);
    }

    [Fact(DisplayName = "Overall Theme button theme style overrides defaults, null theme and empty overall style")]
    public void OverallThemeButtonThemeStyleOverridesDefaultsNullThemeAndEmptyOverallStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(buttonStyle: new ButtonStyle(), overallStyle: Style));
        tester.PumpAndSettle(); // allow the animations to finish
        CheckButton(tester);
    }

    [Fact(DisplayName = "Material3 - ElevatedButton respects Theme shadowColor")]
    public void Material3ElevatedButtonRespectsThemeShadowColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var colorScheme = ColorScheme.Light();
        var shadowColor = new Color(0xff000001);
        var overriddenColor = new Color(0xff000002);

        Widget BuildFrame(Color? overallShadowColor = null, Color? themeShadowColor = null, Color? shadowColor = null)
        {
            return new MaterialApp(
                theme: ThemeData.From(colorScheme: colorScheme.CopyWith(shadow: overallShadowColor)),
                home: new Scaffold(body: new Center(child: new ElevatedButtonTheme(
                    data: new ElevatedButtonThemeData(style: ElevatedButton.StyleFrom(shadowColor: themeShadowColor)),
                    child: new Builder(builder: _ =>
                    {
                        return new ElevatedButton(
                            style: ElevatedButton.StyleFrom(shadowColor: shadowColor),
                            onPressed: () => { },
                            child: new Text("button"));
                    })))));
        }

        Finder buttonMaterialFinder = Find.Descendant(
            of: Find.ByType<ElevatedButton>(),
            matching: Find.ByType<Material.Material>());

        tester.PumpWidget(BuildFrame());
        Material.Material material = tester.Widget<Material.Material>(buttonMaterialFinder);
        Assert.Equal(MaterialColors.Black, material.ShadowColor); //default

        tester.PumpWidget(BuildFrame(overallShadowColor: shadowColor));
        tester.PumpAndSettle(); // theme animation
        material = tester.Widget<Material.Material>(buttonMaterialFinder);
        Assert.Equal(shadowColor, material.ShadowColor);

        tester.PumpWidget(BuildFrame(themeShadowColor: shadowColor));
        tester.PumpAndSettle(); // theme animation
        material = tester.Widget<Material.Material>(buttonMaterialFinder);
        Assert.Equal(shadowColor, material.ShadowColor);

        tester.PumpWidget(BuildFrame(shadowColor: shadowColor));
        tester.PumpAndSettle(); // theme animation
        material = tester.Widget<Material.Material>(buttonMaterialFinder);
        Assert.Equal(shadowColor, material.ShadowColor);

        tester.PumpWidget(BuildFrame(overallShadowColor: overriddenColor, themeShadowColor: shadowColor));
        tester.PumpAndSettle(); // theme animation
        material = tester.Widget<Material.Material>(buttonMaterialFinder);
        Assert.Equal(shadowColor, material.ShadowColor);

        tester.PumpWidget(BuildFrame(themeShadowColor: overriddenColor, shadowColor: shadowColor));
        tester.PumpAndSettle(); // theme animation
        material = tester.Widget<Material.Material>(buttonMaterialFinder);
        Assert.Equal(shadowColor, material.ShadowColor);
    }

    [Fact(DisplayName = "Material2 - ElevatedButton respects Theme shadowColor")]
    public void Material2ElevatedButtonRespectsThemeShadowColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var colorScheme = ColorScheme.Light();
        var shadowColor = new Color(0xff000001);
        var overriddenColor = new Color(0xff000002);

        Widget BuildFrame(Color? overallShadowColor = null, Color? themeShadowColor = null, Color? shadowColor = null)
        {
            return new MaterialApp(
                theme: (ThemeData.From(useMaterial3: false, colorScheme: colorScheme) with
                {
                    ShadowColor = overallShadowColor ?? MaterialColors.Black
                }),
                home: new Scaffold(body: new Center(child: new ElevatedButtonTheme(
                    data: new ElevatedButtonThemeData(style: ElevatedButton.StyleFrom(shadowColor: themeShadowColor)),
                    child: new Builder(builder: _ =>
                    {
                        return new ElevatedButton(
                            style: ElevatedButton.StyleFrom(shadowColor: shadowColor),
                            onPressed: () => { },
                            child: new Text("button"));
                    })))));
        }

        Finder buttonMaterialFinder = Find.Descendant(
            of: Find.ByType<ElevatedButton>(),
            matching: Find.ByType<Material.Material>());

        tester.PumpWidget(BuildFrame());
        Material.Material material = tester.Widget<Material.Material>(buttonMaterialFinder);
        Assert.Equal(MaterialColors.Black, material.ShadowColor); //default

        tester.PumpWidget(BuildFrame(overallShadowColor: shadowColor));
        tester.PumpAndSettle(); // theme animation
        material = tester.Widget<Material.Material>(buttonMaterialFinder);
        Assert.Equal(shadowColor, material.ShadowColor);

        tester.PumpWidget(BuildFrame(themeShadowColor: shadowColor));
        tester.PumpAndSettle(); // theme animation
        material = tester.Widget<Material.Material>(buttonMaterialFinder);
        Assert.Equal(shadowColor, material.ShadowColor);

        tester.PumpWidget(BuildFrame(shadowColor: shadowColor));
        tester.PumpAndSettle(); // theme animation
        material = tester.Widget<Material.Material>(buttonMaterialFinder);
        Assert.Equal(shadowColor, material.ShadowColor);

        tester.PumpWidget(BuildFrame(overallShadowColor: overriddenColor, themeShadowColor: shadowColor));
        tester.PumpAndSettle(); // theme animation
        material = tester.Widget<Material.Material>(buttonMaterialFinder);
        Assert.Equal(shadowColor, material.ShadowColor);

        tester.PumpWidget(BuildFrame(themeShadowColor: overriddenColor, shadowColor: shadowColor));
        tester.PumpAndSettle(); // theme animation
        material = tester.Widget<Material.Material>(buttonMaterialFinder);
        Assert.Equal(shadowColor, material.ShadowColor);
    }

    [Fact(DisplayName = "ElevatedButton.icon respects ElevatedButtonTheme ButtonStyle.iconAlignment")]
    public void ElevatedButtonIconRespectsElevatedButtonThemeButtonStyleIconAlignment()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildButton(IconAlignment? iconAlignment = null)
        {
            return new MaterialApp(
                theme: new ThemeData(
                    elevatedButtonTheme: new ElevatedButtonThemeData(
                        style: new ButtonStyle(IconAlignment: iconAlignment))),
                home: new Scaffold(body: new Center(child: ElevatedButton.Icon(
                    onPressed: () => { },
                    icon: new Icon(Icons.Add),
                    label: new Text("button")))));
        }

        tester.PumpWidget(BuildButton());

        Offset buttonTopLeft = tester.GetTopLeft(Find.ByType<Material.Material>().Last);
        Offset iconTopLeft = tester.GetTopLeft(Find.ByIcon(Icons.Add));

        Assert.Equal(iconTopLeft.Dx - 16.0, buttonTopLeft.Dx);

        tester.PumpWidget(BuildButton(iconAlignment: IconAlignment.End));
        tester.PumpAndSettle();

        Offset buttonTopRight = tester.GetTopRight(Find.ByType<Material.Material>().Last);
        Offset iconTopRight = tester.GetTopRight(Find.ByIcon(Icons.Add));

        Assert.Equal(iconTopRight.Dx + 24.0, buttonTopRight.Dx);
    }

    // Regression test for https://github.com/flutter/flutter/issues/162839.
    [Fact(DisplayName =
        "ElevatedButton icon uses provided ElevatedButtonTheme foregroundColor over default icon color")]
    public void ElevatedButtonIconUsesProvidedElevatedButtonThemeForegroundColorOverDefaultIconColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var foregroundColor = new Color(0xFFFFA500);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                elevatedButtonTheme: new ElevatedButtonThemeData(
                    style: ElevatedButton.StyleFrom(foregroundColor: foregroundColor))),
            home: new Material.Material(child: new Center(child: ElevatedButton.Icon(
                onPressed: () => { },
                icon: new Icon(Icons.Add),
                label: new Text("Button"))))));

        Assert.Equal(foregroundColor, IconStyle(tester, Icons.Add).Color);
    }
}
