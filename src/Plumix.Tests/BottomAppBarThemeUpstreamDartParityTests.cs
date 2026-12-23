using Plumix.Cupertino;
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

// Dart parity source: material_ui/test/bottom_app_bar_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class BottomAppBarThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "BottomAppBarThemeData copyWith, ==, hashCode, defaults")]
    public void BottomAppBarThemeDataCopyWithHashCodeDefaults()
    {
        Assert.Equal(new BottomAppBarThemeData().CopyWith(), new BottomAppBarThemeData());
        Assert.Equal(new BottomAppBarThemeData().CopyWith().GetHashCode(), new BottomAppBarThemeData().GetHashCode());
        Assert.Null(new BottomAppBarThemeData().Color);
        Assert.Null(new BottomAppBarThemeData().Elevation);
        Assert.Null(new BottomAppBarThemeData().ShadowColor);
        Assert.Null(new BottomAppBarThemeData().Shape);
        Assert.Null(new BottomAppBarThemeData().Height);
        Assert.Null(new BottomAppBarThemeData().SurfaceTintColor);
        Assert.Null(new BottomAppBarThemeData().Padding);
    }

    [Fact(DisplayName = "BottomAppBarThemeData lerp special cases")]
    public void BottomAppBarThemeDataLerpSpecialCases()
    {
        var theme = new BottomAppBarThemeData();
        Assert.True(ReferenceEquals(BottomAppBarThemeData.Lerp(theme, theme, 0.5), theme));
    }

    [DebugOnlyFact(DisplayName = "Default BottomAppBarThemeData debugFillProperties")]
    public void DefaultBottomAppBarThemeDataDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new BottomAppBarThemeData().DebugFillProperties(builder);

        List<string> description = DescriptionOf(builder);

        Assert.Equal(new List<string>(), description);
    }

    [DebugOnlyFact(DisplayName = "BottomAppBarThemeData implements debugFillProperties")]
    public void BottomAppBarThemeDataImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new BottomAppBarThemeData(
            Color: new Color(0xffff0000),
            Elevation: 1.0,
            Shape: new CircularNotchedRectangle(),
            Height: 1.0,
            ShadowColor: new Color(0xff0000ff),
            SurfaceTintColor: new Color(0xff00ff00),
            Padding: EdgeInsets.All(8)).DebugFillProperties(builder);

        List<string> description = DescriptionOf(builder);

        Assert.Equal(
            new List<string> {
                $"color: {new Color(0xffff0000)}",
                "elevation: 1.0",
                "shape: Instance of 'CircularNotchedRectangle'",
                "height: 1.0",
                $"surfaceTintColor: {new Color(0xff00ff00)}",
                $"shadowColor: {new Color(0xff0000ff)}",
                "padding: EdgeInsets.all(8.0)"
             },
            description);
    }

    [Fact(DisplayName = "Local BottomAppBarTheme overrides defaults")]
    public void LocalBottomAppBarThemeOverridesDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        Color color = MaterialColors.BlueAccent;
        double elevation = 1.0;
        Color shadowColor = MaterialColors.Black87;
        double height = 100.0;
        Color surfaceTintColor = MaterialColors.Transparent;
        NotchedShape shape = new CircularNotchedRectangle();
        EdgeInsetsGeometry padding = EdgeInsets.All(8);
        var themeData = new BottomAppBarThemeData(
            Color: color,
            Elevation: elevation,
            ShadowColor: shadowColor,
            Shape: shape,
            Height: height,
            SurfaceTintColor: surfaceTintColor,
            Padding: padding);

        tester.PumpWidget(WithTheme(localBABTheme: themeData));

        PhysicalShape widget = GetBabRenderObject(tester);
        Assert.Equal(themeData.Color, widget.Color);
        Assert.Equal(themeData.Elevation, widget.Elevation);
        Assert.Equal(themeData.ShadowColor, widget.ShadowColor);

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByType<BottomAppBar>());
        Assert.Equal(themeData.Height, renderBox.Size.Height);

        bool hasFab = Scaffold.Of(tester.Element(Find.ByType<BottomAppBar>())).HasFloatingActionButton;
        if (hasFab)
        {
            Assert.IsType<BottomAppBarClipper>(widget.Clipper);
        }
        else
        {
            Assert.IsAssignableFrom<ShapeBorderClipper>(widget.Clipper);
            var clipper = ((ShapeBorderClipper)widget.Clipper);
            Assert.IsAssignableFrom<RoundedRectangleBorder>(clipper.Shape);
        }

        Color effectiveColor = ElevationOverlay.ApplySurfaceTint(
            themeData.Color!,
            themeData.SurfaceTintColor,
            themeData.Elevation!.Value);
        Assert.Equal(effectiveColor, widget.Color);

        // The BottomAppBar has two Padding widgets in its hierarchy:
        // 1. The first Padding is from the SafeArea widget.
        // 2. The second Padding is the one that applies the theme's padding.
        Padding paddingWidget = tester.Widget<Padding>(Find.Descendant(
            of: Find.ByType<BottomAppBar>(),
            matching: Find.ByType<Padding>().At(1)));
        Assert.Equal(padding, paddingWidget.Insets);
    }

    [Fact(DisplayName = "Material2 - BAB theme overrides color")]
    public void Material2BABThemeOverridesColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Color themedColor = MaterialColors.Black87;
        var theme = new BottomAppBarThemeData(Color: themedColor);

        tester.PumpWidget(WithTheme(babTheme: theme, useMaterial3: false));

        PhysicalShape widget = GetBabRenderObject(tester);
        Assert.Equal(themedColor, widget.Color);
    }

    [Fact(DisplayName = "Material2 - BAB color - Widget")]
    public void Material2BABColorWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        Color babThemeColor = MaterialColors.Black87;
        Color babColor = MaterialColors.Pink;
        var theme = new BottomAppBarThemeData(Color: babThemeColor);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false, bottomAppBarTheme: theme),
            home: new Scaffold(body: new BottomAppBar(color: babColor))));

        PhysicalShape widget = GetBabRenderObject(tester);
        Assert.Equal(babColor, widget.Color);
    }

    [Fact(DisplayName = "Material2 - BAB color - BabTheme")]
    public void Material2BABColorBabTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        Color babThemeColor = MaterialColors.Black87;
        var theme = new BottomAppBarThemeData(Color: babThemeColor);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false, bottomAppBarTheme: theme),
            home: new Scaffold(body: new BottomAppBar())));

        PhysicalShape widget = GetBabRenderObject(tester);
        Assert.Equal(babThemeColor, widget.Color);
    }

    [Fact(DisplayName = "Material2 - BAB color - Theme")]
    public void Material2BABColorTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        Color themeColor = MaterialColors.White10;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                useMaterial3: false,
                bottomAppBarTheme: new BottomAppBarThemeData(Color: themeColor)),
            home: new Scaffold(body: new BottomAppBar())));

        PhysicalShape widget = GetBabRenderObject(tester);
        Assert.Equal(themeColor, widget.Color);
    }

    [Fact(DisplayName = "Material2 - BAB color - Default")]
    public void Material2BABColorDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(body: new BottomAppBar())));

        PhysicalShape widget = GetBabRenderObject(tester);

        Assert.Equal(MaterialColors.White, widget.Color);
    }

    [Fact(DisplayName = "Material2 - BAB theme does not affect defaults")]
    public void Material2BABThemeDoesNotAffectDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(body: new BottomAppBar())));

        PhysicalShape widget = GetBabRenderObject(tester);

        Assert.Equal(MaterialColors.White, widget.Color);
        Assert.Equal(8.0, widget.Elevation);
    }

    [Fact(DisplayName = "Material3 - BAB theme overrides color")]
    public void Material3BABThemeOverridesColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Color themedColor = MaterialColors.Black87;
        var theme = new BottomAppBarThemeData(Color: themedColor, Elevation: 0);
        tester.PumpWidget(WithTheme(babTheme: theme));

        PhysicalShape widget = GetBabRenderObject(tester);
        Assert.Equal(themedColor, widget.Color);
    }

    [Fact(DisplayName = "Material3 - BAB color - Widget")]
    public void Material3BABColorWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        Color babThemeColor = MaterialColors.Black87;
        Color babColor = MaterialColors.Pink;
        var theme = new BottomAppBarThemeData(Color: babThemeColor);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(bottomAppBarTheme: theme),
            home: new Scaffold(body: new BottomAppBar(
                color: babColor,
                surfaceTintColor: MaterialColors.Transparent))));

        PhysicalShape widget = GetBabRenderObject(tester);
        Assert.Equal(babColor, widget.Color);
    }

    [Fact(DisplayName = "Material3 - BAB color - BabTheme")]
    public void Material3BABColorBabTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        Color babThemeColor = MaterialColors.Black87;
        var theme = new BottomAppBarThemeData(Color: babThemeColor);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(bottomAppBarTheme: theme),
            home: new Scaffold(body: new BottomAppBar(surfaceTintColor: MaterialColors.Transparent))));

        PhysicalShape widget = GetBabRenderObject(tester);
        Assert.Equal(babThemeColor, widget.Color);
    }

    [Fact(DisplayName = "Material3 - BAB theme does not affect defaults")]
    public void Material3BABThemeDoesNotAffectDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new BottomAppBar(surfaceTintColor: MaterialColors.Transparent))));

        PhysicalShape widget = GetBabRenderObject(tester);

        Assert.Equal(theme.ColorScheme.SurfaceContainer, widget.Color);
        Assert.Equal(3.0, widget.Elevation);
    }

    [Fact(DisplayName = "Material3 - BAB theme overrides surfaceTintColor")]
    public void Material3BABThemeOverridesSurfaceTintColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Color color = MaterialColors.Blue; // base color that the surface tint will be applied to
        Color babThemeSurfaceTintColor = MaterialColors.Black87;
        var theme = new BottomAppBarThemeData(Color: color, SurfaceTintColor: babThemeSurfaceTintColor, Elevation: 0);
        tester.PumpWidget(WithTheme(babTheme: theme));

        PhysicalShape widget = GetBabRenderObject(tester);
        Assert.Equal(ElevationOverlay.ApplySurfaceTint(color, babThemeSurfaceTintColor, 0), widget.Color);
    }

    [Fact(DisplayName = "Material3 - BAB theme overrides shadowColor")]
    public void Material3BABThemeOverridesShadowColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Color babThemeShadowColor = MaterialColors.Yellow;
        var theme = new BottomAppBarThemeData(ShadowColor: babThemeShadowColor, Elevation: 0);
        tester.PumpWidget(WithTheme(babTheme: theme));

        PhysicalShape widget = GetBabRenderObject(tester);
        Assert.Equal(babThemeShadowColor, widget.ShadowColor);
    }

    [Fact(DisplayName = "Material3 - BAB surfaceTintColor - Widget")]
    public void Material3BABSurfaceTintColorWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        Color color = MaterialColors.White10; // base color that the surface tint will be applied to
        Color babThemeSurfaceTintColor = MaterialColors.Black87;
        Color babSurfaceTintColor = MaterialColors.Pink;
        var theme = new BottomAppBarThemeData(SurfaceTintColor: babThemeSurfaceTintColor);
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(bottomAppBarTheme: theme),
            home: new Scaffold(body: new BottomAppBar(color: color, surfaceTintColor: babSurfaceTintColor))));

        PhysicalShape widget = GetBabRenderObject(tester);
        Assert.Equal(ElevationOverlay.ApplySurfaceTint(color, babSurfaceTintColor, 3.0), widget.Color);
    }

    [Fact(DisplayName = "Material3 - BAB surfaceTintColor - BabTheme")]
    public void Material3BABSurfaceTintColorBabTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        Color color = MaterialColors.Blue; // base color that the surface tint will be applied to
        Color babThemeColor = MaterialColors.Black87;
        var theme = new BottomAppBarThemeData(SurfaceTintColor: babThemeColor);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(bottomAppBarTheme: theme),
            home: new Scaffold(body: new BottomAppBar(color: color))));

        PhysicalShape widget = GetBabRenderObject(tester);
        Assert.Equal(ElevationOverlay.ApplySurfaceTint(color, babThemeColor, 3.0), widget.Color);
    }

    private static PhysicalShape GetBabRenderObject(FrameworkDartTester tester)
    {
        return tester.Widget<PhysicalShape>(Find.Descendant(
            of: Find.ByType<BottomAppBar>(),
            matching: Find.ByType<PhysicalShape>()));
    }

    private static readonly Key PainterKey = new UniqueKey();

    private static Widget WithTheme(
        BottomAppBarThemeData? babTheme = null,
        BottomAppBarThemeData? localBABTheme = null,
        bool useMaterial3 = true)
    {
        Widget babWidget = new BottomAppBar(child: new Row(children: [
            new Icon(Icons.Add),
            new Expanded(child: new SizedBox()),
            new Icon(Icons.Add)
        ]));
        if (localBABTheme is not null)
        {
            babWidget = new BottomAppBarTheme(data: localBABTheme, child: babWidget);
        }
        return new MaterialApp(
            theme: new ThemeData(useMaterial3: useMaterial3, bottomAppBarTheme: babTheme),
            home: new Scaffold(
                floatingActionButton: new FloatingActionButton(onPressed: null),
                floatingActionButtonLocation: FloatingActionButtonLocation.CenterDocked,
                bottomNavigationBar: new RepaintBoundary(key: PainterKey, child: babWidget)));
    }
}
