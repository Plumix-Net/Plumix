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

// Dart parity source: material_ui/test/icon_button_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class IconButtonThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    private static RenderObject GetOverlayColor(FrameworkDartTester tester)
    {
        return tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);
    }

    [Fact(DisplayName = "IconButtonThemeData lerp special cases")]
    public void IconButtonThemeDataLerpSpecialCases()
    {
        Assert.Null(IconButtonThemeData.Lerp(null, null, 0));
        var data = new IconButtonThemeData();
        Assert.True(ReferenceEquals(IconButtonThemeData.Lerp(data, data, 0.5), data));
    }

    [Fact(DisplayName = "Passing no IconButtonTheme returns defaults")]
    public void PassingNoIconButtonThemeReturnsDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var colorScheme = ColorScheme.Light();
        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: colorScheme),
            home: new Scaffold(body: new Center(child: new IconButton(
                onPressed: () => { },
                icon: new Icon(Icons.AcUnit))))));

        Finder buttonMaterial = Find.Descendant(
            of: Find.ByType<IconButton>(),
            matching: Find.ByType<Material.Material>());

        Material.Material material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.Null(material.BorderRadius);
        Assert.Equal(MaterialColors.Transparent, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(MaterialColors.Transparent, material.ShadowColor);
        Assert.Equal(new StadiumBorder(), material.Shape);
        Assert.Null(material.TextStyle);
        Assert.Equal(MaterialType.Button, material.Type);

        Align align = tester.FirstWidget<Align>(Find.Ancestor(
            of: Find.ByIcon(Icons.AcUnit),
            matching: Find.ByType<Align>()));
        Assert.Equal(Alignment.Center, align.Alignment);
    }

    private static readonly Color ForegroundColor = new(0xff000001);

    private static readonly Color DisabledForegroundColor = new(0xff000002);

    private static readonly Color BackgroundColor = new(0xff000003);

    private static readonly Color ShadowColor = new(0xff000004);

    private static readonly double Elevation = 3;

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

    private static readonly ButtonStyle Style = IconButton.StyleFrom(
        foregroundColor: ForegroundColor,
        disabledForegroundColor: DisabledForegroundColor,
        backgroundColor: BackgroundColor,
        shadowColor: ShadowColor,
        elevation: Elevation,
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
            return new IconButton(style: buttonStyle, onPressed: () => { }, icon: new Icon(Icons.AcUnit));
        });
        return new MaterialApp(
            theme: (ThemeData.From(colorScheme: ColorScheme.Light()) with
            {
                IconButtonTheme = new IconButtonThemeData(style: overallStyle)
            }),
            home: new Scaffold(body: new Center(child: themeStyle is null
                ? child
                : new IconButtonTheme(data: new IconButtonThemeData(style: themeStyle), child: child))));
    }

    private static readonly Finder FindMaterial = Find.Descendant(
        of: Find.ByType<IconButton>(),
        matching: Find.ByType<Material.Material>());

    private static readonly Finder FindInkWell = Find.Descendant(
        of: Find.ByType<IconButton>(),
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
        Assert.Null(material.TextStyle);
        Assert.Equal(BackgroundColor, material.Color);
        Assert.Equal(ShadowColor, material.ShadowColor);
        Assert.Equal(Elevation, material.Elevation);
        Assert.Equal(EnabledMouseCursor, WidgetStateProperty<MouseCursor?>.ResolveAs(inkWell.MouseCursor, Enabled));
        Assert.Equal(DisabledMouseCursor, WidgetStateProperty<MouseCursor?>.ResolveAs(inkWell.MouseCursor, Disabled));
        Assert.Equal(ForegroundColor.WithOpacity(0.08), inkWell.OverlayColor!.Resolve(Hovered));
        Assert.Equal(ForegroundColor.WithOpacity(0.1), inkWell.OverlayColor!.Resolve(Focused));
        Assert.Equal(ForegroundColor.WithOpacity(0.1), inkWell.OverlayColor!.Resolve(Pressed));
        Assert.Equal(EnableFeedback, inkWell.EnableFeedback);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Shape, material.Shape);
        Assert.Equal(AnimationDuration, material.AnimationDuration);
        Assert.Equal(new Size(200, 200), tester.GetSize(Find.ByType<IconButton>()));
        Align align = tester.FirstWidget<Align>(Find.Ancestor(
            of: Find.ByIcon(Icons.AcUnit),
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

    [Fact(DisplayName = "IconButtonTheme IconButton.styleFrom overlayColor overrides default overlay color")]
    public void IconButtonThemeIconButtonStyleFromOverlayColorOverridesDefaultOverlayColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var overlayColor = new Color(0xffff0000);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new IconButtonTheme(
            data: new IconButtonThemeData(style: IconButton.StyleFrom(overlayColor: overlayColor)),
            child: new IconButton(onPressed: () => { }, icon: new Icon(Icons.Add)))))));

        // Hovered.
        Offset center = tester.GetCenter(Find.ByType<IconButton>());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();
        PaintAssert.Paints(GetOverlayColor(tester), PaintPattern.Paints.Rect(color: overlayColor.WithOpacity(0.08)));

        // Highlighted (pressed).
        gesture.Down(center);
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetOverlayColor(tester),
            PaintPattern.Paints
                .Rect(color: overlayColor.WithOpacity(0.08))
                .Rect(color: overlayColor.WithOpacity(0.1)));
        // Remove pressed and hovered states,
        gesture.Up();
        tester.PumpAndSettle();
        gesture.MoveTo(new Offset(0, 50));
        tester.PumpAndSettle();

        // Focused.
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.PumpAndSettle();
        PaintAssert.Paints(GetOverlayColor(tester), PaintPattern.Paints.Rect(color: overlayColor.WithOpacity(0.1)));
    }

    [Fact(DisplayName = "Theme shadowColor")]
    public void ThemeShadowColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var colorScheme = ColorScheme.Light();
        var shadowColor = new Color(0xff000001);
        var overriddenColor = new Color(0xff000002);

        Widget BuildFrame(Color? overallShadowColor = null, Color? themeShadowColor = null, Color? shadowColor = null)
        {
            return new MaterialApp(
                theme: (
                    ThemeData.From(
                        colorScheme: colorScheme) with { ShadowColor = overallShadowColor ?? MaterialColors.Black }),
                home: new Scaffold(body: new Center(child: new IconButtonTheme(
                    data: new IconButtonThemeData(style: IconButton.StyleFrom(shadowColor: themeShadowColor)),
                    child: new Builder(builder: _ =>
                    {
                        return new IconButton(
                            style: IconButton.StyleFrom(shadowColor: shadowColor),
                            onPressed: () => { },
                            icon: new Icon(Icons.Add));
                    })))));
        }

        Finder buttonMaterialFinder = Find.Descendant(
            of: Find.ByType<IconButton>(),
            matching: Find.ByType<Material.Material>());

        tester.PumpWidget(BuildFrame());
        Material.Material material = tester.Widget<Material.Material>(buttonMaterialFinder);
        Assert.Equal(MaterialColors.Transparent, material.ShadowColor); //default

        tester.PumpWidget(BuildFrame(overallShadowColor: shadowColor));
        tester.PumpAndSettle(); // theme animation
        material = tester.Widget<Material.Material>(buttonMaterialFinder);
        Assert.Equal(MaterialColors.Transparent, material.ShadowColor);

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
}
