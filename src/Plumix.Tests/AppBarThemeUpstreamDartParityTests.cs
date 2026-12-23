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

// Dart parity source: material_ui/test/app_bar_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class AppBarThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly AppBarThemeData AppBarTheme2 = new(
        BackgroundColor: new Color(0xff00ff00),
        ForegroundColor: new Color(0xff00ffff),
        Elevation: 4.0,
        ScrolledUnderElevation: 6.0,
        ShadowColor: new Color(0xff1212ff),
        Shape: new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(14.0))),
        IconTheme: new IconThemeData(Color: new Color(0xffff0000)),
        ActionsIconTheme: new IconThemeData(Color: new Color(0xff0000ff)),
        CenterTitle: false,
        TitleSpacing: 10.0,
        TitleTextStyle: new TextStyle(FontSize: 22.0, FontStyle: FontStyle.Italic));

    private static ScrollController PrimaryController(FrameworkDartTester tester)
    {
        return PrimaryScrollController.Of(tester.Element(Find.ByType<CustomScrollView>()));
    }

    [Fact(DisplayName = "AppBarThemeData copyWith, ==, hashCode basics")]
    public void AppBarThemeDataCopyWithHashCodeBasics()
    {
        Assert.Equal(new AppBarThemeData().CopyWith(), new AppBarThemeData());
        Assert.Equal(new AppBarThemeData().CopyWith().GetHashCode(), new AppBarThemeData().GetHashCode());

        Assert.Null(new AppBarThemeData().BackgroundColor);
        Assert.Null(new AppBarThemeData().ForegroundColor);
        Assert.Null(new AppBarThemeData().Elevation);
        Assert.Null(new AppBarThemeData().ScrolledUnderElevation);
        Assert.Null(new AppBarThemeData().ShadowColor);
        Assert.Null(new AppBarThemeData().SurfaceTintColor);
        Assert.Null(new AppBarThemeData().Shape);
        Assert.Null(new AppBarThemeData().IconTheme);
        Assert.Null(new AppBarThemeData().ActionsIconTheme);
        Assert.Null(new AppBarThemeData().CenterTitle);
        Assert.Null(new AppBarThemeData().TitleSpacing);
        Assert.Null(new AppBarThemeData().LeadingWidth);
        Assert.Null(new AppBarThemeData().ToolbarHeight);
        Assert.Null(new AppBarThemeData().ToolbarTextStyle);
        Assert.Null(new AppBarThemeData().TitleTextStyle);
        Assert.Null(new AppBarThemeData().SystemOverlayStyle);
        Assert.Null(new AppBarThemeData().ActionsPadding);
    }

    [Fact(DisplayName = "AppBarTheme lerp special cases")]
    public void AppBarThemeLerpSpecialCases()
    {
        var data = new AppBarTheme();
        Assert.True(ReferenceEquals(AppBarTheme.Lerp(data, data, 0.5), data));
    }

    [Fact(DisplayName = "Material2 - Passing no AppBarTheme returns defaults")]
    public void Material2PassingNoAppBarThemeReturnsDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(useMaterial3: false);
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(appBar: new AppBar(actions: [
                new IconButton(icon: new Icon(Icons.Share), onPressed: () => { })
            ]))));

        Material.Material widget = GetAppBarMaterial(tester);
        IconTheme iconTheme = GetAppBarIconTheme(tester);
        IconTheme actionsIconTheme = GetAppBarActionsIconTheme(tester);
        RichText actionIconText = GetAppBarIconRichText(tester);
        DefaultTextStyle text = GetAppBarText(tester);

        Assert.Equal(SystemUiOverlayStyle.Light.StatusBarBrightness, SystemChrome.LatestStyle!.StatusBarBrightness);
        Assert.Equal(MaterialColors.Blue, widget.Color);
        Assert.Equal(4.0, widget.Elevation);
        Assert.Equal(MaterialColors.Black, widget.ShadowColor);
        Assert.Null(widget.SurfaceTintColor);
        Assert.Null(widget.Shape);
        Assert.Equal(new IconThemeData(Color: MaterialColors.White), iconTheme.Data);
        Assert.Equal(new IconThemeData(Color: MaterialColors.White), actionsIconTheme.Data);
        Assert.Equal(MaterialColors.White, actionIconText.Text.Style!.Color);
        Assert.Equal(
            Typography.Material2014().EnglishLike.BodyMedium!.Merge(Typography.Material2014().White.BodyMedium),
            text.Style);
        Assert.Equal(MaterialConstants.ToolbarHeight, tester.GetSize(Find.ByType<AppBar>()).Height);
        Assert.Equal(800.0, tester.GetSize(Find.ByType<AppBar>()).Width);
    }

    [Fact(DisplayName = "Material3 - Passing no AppBarTheme returns defaults")]
    public void Material3PassingNoAppBarThemeReturnsDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(appBar: new AppBar(actions: [
                new IconButton(icon: new Icon(Icons.Share), onPressed: () => { })
            ]))));

        Material.Material widget = GetAppBarMaterial(tester);
        IconTheme iconTheme = GetAppBarIconTheme(tester);
        IconTheme actionsIconTheme = GetAppBarActionsIconTheme(tester);
        RichText actionIconText = GetAppBarIconRichText(tester);
        DefaultTextStyle text = GetAppBarText(tester);

        Assert.Equal(Brightness.Light, SystemChrome.LatestStyle!.StatusBarBrightness);
        Assert.Equal(theme.ColorScheme.Surface, widget.Color);
        Assert.Equal(0.0, widget.Elevation);
        Assert.Equal(MaterialColors.Transparent, widget.ShadowColor);
        Assert.Equal(theme.ColorScheme.SurfaceTint, widget.SurfaceTintColor);
        Assert.Null(widget.Shape);
        Assert.Equal(new IconThemeData(Color: theme.ColorScheme.OnSurface, Size: 24), iconTheme.Data);
        Assert.Equal(new IconThemeData(Color: theme.ColorScheme.OnSurfaceVariant, Size: 24), actionsIconTheme.Data);
        Assert.Equal(theme.ColorScheme.OnSurfaceVariant, actionIconText.Text.Style!.Color);
        Assert.Equal(
            Typography.Material2021().EnglishLike.BodyMedium!.Merge(Typography.Material2021(
                ).Black.BodyMedium).CopyWith(
                color: theme.ColorScheme.OnSurface,
                decorationColor: theme.ColorScheme.OnSurface),
            text.Style);
        Assert.Equal(MaterialConstants.ToolbarHeight, tester.GetSize(Find.ByType<AppBar>()).Height);
        Assert.Equal(800.0, tester.GetSize(Find.ByType<AppBar>()).Width);
    }

    [Fact(DisplayName = "AppBar uses values from AppBarTheme")]
    public void AppBarUsesValuesFromAppBarTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        AppBarThemeData appBarTheme = TestAppBarTheme();

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(appBarTheme: appBarTheme),
            home: new Scaffold(appBar: new AppBar(
                title: new Text("App Bar Title"),
                actions: [new IconButton(icon: new Icon(Icons.Share), onPressed: () => { })]))));

        Material.Material widget = GetAppBarMaterial(tester);
        IconTheme iconTheme = GetAppBarIconTheme(tester);
        IconTheme actionsIconTheme = GetAppBarActionsIconTheme(tester);
        RichText actionIconText = GetAppBarIconRichText(tester);
        DefaultTextStyle text = GetAppBarText(tester);

        Assert.Equal(Brightness.Light, SystemChrome.LatestStyle!.StatusBarBrightness);
        Assert.Equal(appBarTheme.BackgroundColor, widget.Color);
        Assert.Equal(appBarTheme.Elevation, widget.Elevation);
        Assert.Equal(appBarTheme.ShadowColor, widget.ShadowColor);
        Assert.Equal(appBarTheme.SurfaceTintColor, widget.SurfaceTintColor);
        Assert.Equal(new StadiumBorder(), widget.Shape);
        Assert.Equal(appBarTheme.IconTheme, iconTheme.Data);
        Assert.Equal(appBarTheme.ActionsIconTheme, actionsIconTheme.Data);
        Assert.Equal(appBarTheme.ActionsIconTheme!.Color, actionIconText.Text.Style!.Color);
        Assert.Equal(appBarTheme.ToolbarTextStyle, text.Style);
        Assert.Equal(appBarTheme.ToolbarHeight, tester.GetSize(Find.ByType<AppBar>()).Height);
        Assert.Equal(800.0, tester.GetSize(Find.ByType<AppBar>()).Width);
    }

    [Fact(DisplayName = "AppBar widget properties take priority over theme")]
    public void AppBarWidgetPropertiesTakePriorityOverTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        Brightness brightness = Brightness.Dark;
        SystemUiOverlayStyle systemOverlayStyle = SystemUiOverlayStyle.Light;
        Color color = MaterialColors.Orange;
        double elevation = 3.0;
        Color shadowColor = MaterialColors.Purple;
        Color surfaceTintColor = MaterialColors.Brown;
        ShapeBorder shape = new RoundedRectangleBorder();
        var iconThemeData = new IconThemeData(Color: MaterialColors.Green);
        var actionsIconThemeData = new IconThemeData(Color: MaterialColors.LightBlue);
        var toolbarTextStyle = new TextStyle(Color: MaterialColors.Pink);
        var titleTextStyle = new TextStyle(Color: MaterialColors.Orange);

        tester.PumpWidget(new MaterialApp(
            theme: (ThemeData.From(colorScheme: ColorScheme.Light()) with { AppBarTheme = TestAppBarTheme() }),
            home: new Scaffold(appBar: new AppBar(
                backgroundColor: color,
                systemOverlayStyle: systemOverlayStyle,
                elevation: elevation,
                shadowColor: shadowColor,
                surfaceTintColor: surfaceTintColor,
                shape: shape,
                iconTheme: iconThemeData,
                actionsIconTheme: actionsIconThemeData,
                toolbarTextStyle: toolbarTextStyle,
                titleTextStyle: titleTextStyle,
                actions: [new IconButton(icon: new Icon(Icons.Share), onPressed: () => { })]))));

        Material.Material widget = GetAppBarMaterial(tester);
        IconTheme iconTheme = GetAppBarIconTheme(tester);
        IconTheme actionsIconTheme = GetAppBarActionsIconTheme(tester);
        RichText actionIconText = GetAppBarIconRichText(tester);
        DefaultTextStyle text = GetAppBarText(tester);

        Assert.Equal(brightness, SystemChrome.LatestStyle!.StatusBarBrightness);
        Assert.Equal(color, widget.Color);
        Assert.Equal(elevation, widget.Elevation);
        Assert.Equal(shadowColor, widget.ShadowColor);
        Assert.Equal(surfaceTintColor, widget.SurfaceTintColor);
        Assert.Equal(shape, widget.Shape);
        Assert.Equal(iconThemeData, iconTheme.Data);
        Assert.Equal(actionsIconThemeData, actionsIconTheme.Data);
        Assert.Equal(actionsIconThemeData.Color, actionIconText.Text.Style!.Color);
        Assert.Equal(toolbarTextStyle, text.Style);
    }

    [Fact(DisplayName = "AppBar icon color takes priority over everything")]
    public void AppBarIconColorTakesPriorityOverEverything()
    {
        using FrameworkDartTester tester = CreateTester();
        Color color = MaterialColors.Lime;
        var iconThemeData = new IconThemeData(Color: MaterialColors.Green);
        var actionsIconThemeData = new IconThemeData(Color: MaterialColors.LightBlue);

        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: ColorScheme.Light()),
            home: new Scaffold(appBar: new AppBar(
                iconTheme: iconThemeData,
                actionsIconTheme: actionsIconThemeData,
                actions: [new IconButton(icon: new Icon(Icons.Share), color: color, onPressed: () => { })]))));

        RichText actionIconText = GetAppBarIconRichText(tester);
        Assert.Equal(color, actionIconText.Text.Style!.Color);
    }

    [Fact(DisplayName = "AppBarTheme properties take priority over ThemeData properties")]
    public void AppBarThemePropertiesTakePriorityOverThemeDataProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        AppBarThemeData appBarTheme = TestAppBarTheme();

        tester.PumpWidget(new MaterialApp(
            theme: (ThemeData.From(colorScheme: ColorScheme.Light()) with { AppBarTheme = TestAppBarTheme() }),
            home: new Scaffold(appBar: new AppBar(actions: [
                new IconButton(icon: new Icon(Icons.Share), onPressed: () => { })
            ]))));

        Material.Material widget = GetAppBarMaterial(tester);
        IconTheme iconTheme = GetAppBarIconTheme(tester);
        IconTheme actionsIconTheme = GetAppBarActionsIconTheme(tester);
        RichText actionIconText = GetAppBarIconRichText(tester);
        DefaultTextStyle text = GetAppBarText(tester);

        Assert.Equal(Brightness.Light, SystemChrome.LatestStyle!.StatusBarBrightness);
        Assert.Equal(appBarTheme.BackgroundColor, widget.Color);
        Assert.Equal(appBarTheme.Elevation, widget.Elevation);
        Assert.Equal(appBarTheme.ShadowColor, widget.ShadowColor);
        Assert.Equal(appBarTheme.SurfaceTintColor, widget.SurfaceTintColor);
        Assert.Equal(appBarTheme.IconTheme, iconTheme.Data);
        Assert.Equal(appBarTheme.ActionsIconTheme, actionsIconTheme.Data);
        Assert.Equal(appBarTheme.ActionsIconTheme!.Color, actionIconText.Text.Style!.Color);
        Assert.Equal(appBarTheme.ToolbarTextStyle, text.Style);
    }

    [Fact(DisplayName = "Material2 - ThemeData colorScheme is used when no AppBarTheme is set")]
    public void Material2ThemeDataColorSchemeIsUsedWhenNoAppBarThemeIsSet()
    {
        using FrameworkDartTester tester = CreateTester();
        var lightTheme = ThemeData.From(colorScheme: ColorScheme.Light(), useMaterial3: false);
        var darkTheme = ThemeData.From(colorScheme: ColorScheme.Dark(), useMaterial3: false);
        Widget BuildFrame(ThemeData appTheme)
        {
            return new MaterialApp(
                theme: appTheme,
                home: new Builder(builder: _ =>
                {
                    return new Scaffold(appBar: new AppBar(actions: [
                        new IconButton(icon: new Icon(Icons.Share), onPressed: () => { })
                    ]));
                }));
        }

        // AppBar M2 defaults for light themes:
        // - elevation: 4
        // - shadow color: black
        // - surface tint color: null
        // - background color: ColorScheme.primary
        // - foreground color: ColorScheme.onPrimary
        // - actions text: style bodyMedium, foreground color
        // - status bar brightness: light (based on color scheme brightness)
        tester.PumpWidget(BuildFrame(lightTheme));

        Material.Material widget = GetAppBarMaterial(tester);
        IconTheme iconTheme = GetAppBarIconTheme(tester);
        IconTheme actionsIconTheme = GetAppBarActionsIconTheme(tester);
        RichText actionIconText = GetAppBarIconRichText(tester);
        DefaultTextStyle text = GetAppBarText(tester);

        Assert.Equal(SystemUiOverlayStyle.Light.StatusBarBrightness, SystemChrome.LatestStyle!.StatusBarBrightness);
        Assert.Equal(lightTheme.ColorScheme.Primary, widget.Color);
        Assert.Equal(4.0, widget.Elevation);
        Assert.Equal(MaterialColors.Black, widget.ShadowColor);
        Assert.Null(widget.SurfaceTintColor);
        Assert.Equal(lightTheme.ColorScheme.OnPrimary, iconTheme.Data.Color);
        Assert.Equal(lightTheme.ColorScheme.OnPrimary, actionsIconTheme.Data.Color);
        Assert.Equal(lightTheme.ColorScheme.OnPrimary, actionIconText.Text.Style!.Color);
        Assert.Equal(
            Typography.Material2014().EnglishLike.BodyMedium!.Merge(
                Typography.Material2014().Black.BodyMedium).CopyWith(color: lightTheme.ColorScheme.OnPrimary),
            text.Style);

        // AppBar M2 defaults for dark themes:
        // - elevation: 4
        // - shadow color: black
        // - surface tint color: null
        // - background color: ColorScheme.surface
        // - foreground color: ColorScheme.onSurface
        // - actions text: style bodyMedium, foreground color
        // - status bar brightness: dark (based on background color)
        tester.PumpWidget(BuildFrame(darkTheme));
        tester.PumpAndSettle(); // Theme change animation

        widget = GetAppBarMaterial(tester);
        iconTheme = GetAppBarIconTheme(tester);
        actionsIconTheme = GetAppBarActionsIconTheme(tester);
        actionIconText = GetAppBarIconRichText(tester);
        text = GetAppBarText(tester);

        Assert.Equal(SystemUiOverlayStyle.Light.StatusBarBrightness, SystemChrome.LatestStyle!.StatusBarBrightness);
        Assert.Equal(darkTheme.ColorScheme.Surface, widget.Color);
        Assert.Equal(4.0, widget.Elevation);
        Assert.Equal(MaterialColors.Black, widget.ShadowColor);
        Assert.Null(widget.SurfaceTintColor);
        Assert.Equal(darkTheme.ColorScheme.OnSurface, iconTheme.Data.Color);
        Assert.Equal(darkTheme.ColorScheme.OnSurface, actionsIconTheme.Data.Color);
        Assert.Equal(darkTheme.ColorScheme.OnSurface, actionIconText.Text.Style!.Color);
        Assert.Equal(
            Typography.Material2014().EnglishLike.BodyMedium!.Merge(
                Typography.Material2014().Black.BodyMedium).CopyWith(color: darkTheme.ColorScheme.OnSurface),
            text.Style);
    }

    [Fact(DisplayName = "Material3 - ThemeData colorScheme is used when no AppBarTheme is set")]
    public void Material3ThemeDataColorSchemeIsUsedWhenNoAppBarThemeIsSet()
    {
        using FrameworkDartTester tester = CreateTester();
        var lightTheme = ThemeData.From(colorScheme: ColorScheme.Light());
        var darkTheme = ThemeData.From(colorScheme: ColorScheme.Dark());
        Widget BuildFrame(ThemeData appTheme)
        {
            return new MaterialApp(
                theme: appTheme,
                home: new Builder(builder: _ =>
                {
                    return new Scaffold(appBar: new AppBar(actions: [
                        new IconButton(icon: new Icon(Icons.Share), onPressed: () => { })
                    ]));
                }));
        }

        // M3 AppBar defaults for light themes:
        // - elevation: 0
        // - shadow color: Colors.transparent
        // - surface tint color: ColorScheme.surfaceTint
        // - background color: ColorScheme.surface
        // - foreground color: ColorScheme.onSurface
        // - actions text: style bodyMedium, foreground color
        // - status bar brightness: light (based on color scheme brightness)
        tester.PumpWidget(BuildFrame(lightTheme));

        Material.Material widget = GetAppBarMaterial(tester);
        IconTheme iconTheme = GetAppBarIconTheme(tester);
        IconTheme actionsIconTheme = GetAppBarActionsIconTheme(tester);
        RichText actionIconText = GetAppBarIconRichText(tester);
        DefaultTextStyle text = GetAppBarText(tester);

        Assert.Equal(Brightness.Light, SystemChrome.LatestStyle!.StatusBarBrightness);
        Assert.Equal(lightTheme.ColorScheme.Surface, widget.Color);
        Assert.Equal(0.0, widget.Elevation);
        Assert.Equal(MaterialColors.Transparent, widget.ShadowColor);
        Assert.Equal(lightTheme.ColorScheme.SurfaceTint, widget.SurfaceTintColor);
        Assert.Equal(lightTheme.ColorScheme.OnSurface, iconTheme.Data.Color);
        Assert.Equal(lightTheme.ColorScheme.OnSurface, actionsIconTheme.Data.Color);
        Assert.Equal(lightTheme.ColorScheme.OnSurface, actionIconText.Text.Style!.Color);
        Assert.Equal(
            Typography.Material2021().EnglishLike.BodyMedium!.Merge(
                Typography.Material2021().Black.BodyMedium).CopyWith(color: lightTheme.ColorScheme.OnSurface),
            text.Style);

        // M3 AppBar defaults for dark themes:
        // - elevation: 0
        // - shadow color: Colors.transparent
        // - surface tint color: ColorScheme.surfaceTint
        // - background color: ColorScheme.surface
        // - foreground color: ColorScheme.onSurface
        // - actions text: style bodyMedium, foreground color
        // - status bar brightness: dark (based on background color)
        tester.PumpWidget(BuildFrame(darkTheme));
        tester.PumpAndSettle(); // Theme change animation

        widget = GetAppBarMaterial(tester);
        iconTheme = GetAppBarIconTheme(tester);
        actionsIconTheme = GetAppBarActionsIconTheme(tester);
        actionIconText = GetAppBarIconRichText(tester);
        text = GetAppBarText(tester);

        Assert.Equal(Brightness.Dark, SystemChrome.LatestStyle!.StatusBarBrightness);
        Assert.Equal(darkTheme.ColorScheme.Surface, widget.Color);
        Assert.Equal(0.0, widget.Elevation);
        Assert.Equal(MaterialColors.Transparent, widget.ShadowColor);
        Assert.Equal(darkTheme.ColorScheme.SurfaceTint, widget.SurfaceTintColor);
        Assert.Equal(darkTheme.ColorScheme.OnSurface, iconTheme.Data.Color);
        Assert.Equal(darkTheme.ColorScheme.OnSurface, actionsIconTheme.Data.Color);
        Assert.Equal(darkTheme.ColorScheme.OnSurface, actionIconText.Text.Style!.Color);
        Assert.Equal(
            Typography.Material2021().EnglishLike.BodyMedium!.Merge(Typography.Material2021(
                ).Black.BodyMedium).CopyWith(
                color: darkTheme.ColorScheme.OnSurface,
                decorationColor: darkTheme.ColorScheme.OnSurface),
            text.Style);
    }

    [Fact(DisplayName = "AppBar iconTheme with color=null defers to outer IconTheme")]
    public void AppBarIconThemeWithColorNullDefersToOuterIconTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        // Verify claim made in https://github.com/flutter/flutter/pull/71184#issuecomment-737419215
        Widget BuildFrame(Color? appIconColor = null, Color? appBarIconColor = null)
        {
            return new MaterialApp(
                theme: ThemeData.From(colorScheme: ColorScheme.Light()),
                home: new IconTheme(
                    data: new IconThemeData(Color: appIconColor),
                    child: new Builder(builder: _ =>
                    {
                        return new Scaffold(appBar: new AppBar(
                            iconTheme: new IconThemeData(Color: appBarIconColor),
                            actions: [new IconButton(icon: new Icon(Icons.Share), onPressed: () => { })]));
                    })));
        }

        RichText GetIconText()
        {
            return tester.Widget<RichText>(Find.Descendant(
                of: Find.ByType<Icon>(),
                matching: Find.ByType<RichText>()));
        }

        tester.PumpWidget(BuildFrame(appIconColor: MaterialColors.Lime));
        tester.PumpAndSettle();
        Assert.Equal(MaterialColors.Lime, GetIconText().Text.Style!.Color);

        tester.PumpWidget(BuildFrame(appIconColor: MaterialColors.Lime, appBarIconColor: MaterialColors.Purple));
        tester.PumpAndSettle();
        Assert.Equal(MaterialColors.Purple, GetIconText().Text.Style!.Color);
    }

    [Fact(DisplayName = "AppBar uses AppBarTheme.centerTitle when centerTitle is null")]
    public void AppBarUsesAppBarThemeCenterTitleWhenCenterTitleIsNull()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(appBarTheme: new AppBarThemeData(CenterTitle: true)),
            home: new Scaffold(appBar: new AppBar(title: new Text("Title")))));

        NavigationToolbar navToolBar = tester.Widget<NavigationToolbar>(Find.ByType<NavigationToolbar>());
        Assert.True(navToolBar.CenterMiddle);
    }

    [Fact(DisplayName = "AppBar.centerTitle takes priority over AppBarTheme.centerTitle")]
    public void AppBarCenterTitleTakesPriorityOverAppBarThemeCenterTitle()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(appBarTheme: new AppBarThemeData(CenterTitle: true)),
            home: new Scaffold(appBar: new AppBar(title: new Text("Title"), centerTitle: false))));

        NavigationToolbar navToolBar = tester.Widget<NavigationToolbar>(Find.ByType<NavigationToolbar>());
        // The AppBar.centerTitle should be used instead of AppBarThemeData.centerTitle.
        Assert.False(navToolBar.CenterMiddle);
    }

    [Fact(DisplayName = "AppBar.centerTitle adapts to TargetPlatform when AppBarThemeData.centerTitle is null")]
    public void AppBarCenterTitleAdaptsToTargetPlatformWhenAppBarThemeDataCenterTitleIsNull()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(platform: TargetPlatform.IOS),
            home: new Scaffold(appBar: new AppBar(title: new Text("Title")))));

        NavigationToolbar navToolBar = tester.Widget<NavigationToolbar>(Find.ByType<NavigationToolbar>());
        // When ThemeData.platform is TargetPlatform.iOS, and AppBarThemeData is null,
        // the value of NavigationToolBar.centerMiddle should be true.
        Assert.True(navToolBar.CenterMiddle);
    }

    [Fact(DisplayName = "AppBar.shadowColor takes priority over AppBarThemeData.shadowColor")]
    public void AppBarShadowColorTakesPriorityOverAppBarThemeDataShadowColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(appBarTheme: new AppBarThemeData(ShadowColor: MaterialColors.Red)),
            home: new Scaffold(appBar: new AppBar(title: new Text("Title"), shadowColor: MaterialColors.Yellow))));

        AppBar appBar = tester.Widget<AppBar>(Find.ByType<AppBar>());
        // The AppBar.shadowColor should be used instead of AppBarThemeData.shadowColor.
        Assert.Equal(MaterialColors.Yellow, appBar.ShadowColor);
    }

    [Fact(DisplayName = "AppBar.surfaceTintColor takes priority over AppBarThemeData.surfaceTintColor")]
    public void AppBarSurfaceTintColorTakesPriorityOverAppBarThemeDataSurfaceTintColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(appBarTheme: new AppBarThemeData(SurfaceTintColor: MaterialColors.Red)),
            home: new Scaffold(appBar: new AppBar(
                title: new Text("Title"),
                surfaceTintColor: MaterialColors.Yellow))));

        AppBar appBar = tester.Widget<AppBar>(Find.ByType<AppBar>());
        // The AppBar.surfaceTintColor should be used instead of AppBarThemeData.surfaceTintColor.
        Assert.Equal(MaterialColors.Yellow, appBar.SurfaceTintColor);
    }

    [Fact(DisplayName =
        "Material3 - AppBarThemeData.iconTheme.color takes priority over IconButtonTheme.foregroundColor")]
    public void Material3AppBarThemeDataIconThemeColorTakesPriorityOverIconButtonThemeForegroundColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var overallIconTheme = new IconThemeData(Color: MaterialColors.Yellow);
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                iconButtonTheme: new IconButtonThemeData(
                    style: IconButton.StyleFrom(foregroundColor: MaterialColors.Red)),
                appBarTheme: new AppBarThemeData(IconTheme: overallIconTheme)),
            home: new Scaffold(appBar: new AppBar(
                leading: new IconButton(icon: new Icon(Icons.Menu), onPressed: () => { }),
                actions: [new IconButton(icon: new Icon(Icons.Add), onPressed: () => { })],
                title: new Text("Title")))));

        Color? leadingIconButtonColor = IconStyle(tester, Icons.Menu)?.Color;
        Color? actionIconButtonColor = IconStyle(tester, Icons.Add)?.Color;

        Assert.Equal(overallIconTheme.Color, leadingIconButtonColor);
        Assert.Equal(overallIconTheme.Color, actionIconButtonColor);
    }

    [Fact(DisplayName = "Material3 - AppBarThemeData.iconTheme.size takes priority over IconButtonTheme.iconSize")]
    public void Material3AppBarThemeDataIconThemeSizeTakesPriorityOverIconButtonThemeIconSize()
    {
        using FrameworkDartTester tester = CreateTester();
        var overallIconTheme = new IconThemeData(Size: 30.0);
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                iconButtonTheme: new IconButtonThemeData(style: IconButton.StyleFrom(iconSize: 32.0)),
                appBarTheme: new AppBarThemeData(IconTheme: overallIconTheme)),
            home: new Scaffold(appBar: new AppBar(
                leading: new IconButton(icon: new Icon(Icons.Menu), onPressed: () => { }),
                actions: [new IconButton(icon: new Icon(Icons.Add), onPressed: () => { })],
                title: new Text("Title")))));

        double? leadingIconButtonSize = IconStyle(tester, Icons.Menu)?.FontSize;
        double? actionIconButtonSize = IconStyle(tester, Icons.Add)?.FontSize;

        Assert.Equal(overallIconTheme.Size, leadingIconButtonSize);
        Assert.Equal(overallIconTheme.Size, actionIconButtonSize);
    }

    [Fact(DisplayName =
        "Material3 - AppBarThemeData.actionsIconTheme.color takes priority over IconButtonTheme.foregroundColor")]
    public void Material3AppBarThemeDataActionsIconThemeColorTakesPriorityOverIconButtonThemeForegroundCol()
    {
        using FrameworkDartTester tester = CreateTester();
        var actionsIconTheme = new IconThemeData(Color: MaterialColors.Yellow);
        var iconButtonTheme = new IconButtonThemeData(style: IconButton.StyleFrom(foregroundColor: MaterialColors.Red));

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                iconButtonTheme: iconButtonTheme,
                appBarTheme: new AppBarThemeData(ActionsIconTheme: actionsIconTheme)),
            home: new Scaffold(appBar: new AppBar(
                leading: new IconButton(icon: new Icon(Icons.Menu), onPressed: () => { }),
                actions: [new IconButton(icon: new Icon(Icons.Add), onPressed: () => { })],
                title: new Text("Title")))));

        Color? leadingIconButtonColor = IconStyle(tester, Icons.Menu)?.Color;
        Color? actionIconButtonColor = IconStyle(tester, Icons.Add)?.Color;

        Assert.Equal(MaterialColors.Red, leadingIconButtonColor); // leading color should come from iconButtonTheme
        Assert.Equal(actionsIconTheme.Color, actionIconButtonColor);
    }

    [Fact(DisplayName =
        "Material3 - AppBarThemeData.actionsIconTheme.size takes priority over IconButtonTheme.iconSize")]
    public void Material3AppBarThemeDataActionsIconThemeSizeTakesPriorityOverIconButtonThemeIconSize()
    {
        using FrameworkDartTester tester = CreateTester();
        var actionsIconTheme = new IconThemeData(Size: 30.0);
        var iconButtonTheme = new IconButtonThemeData(style: IconButton.StyleFrom(iconSize: 32.0));
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                iconButtonTheme: iconButtonTheme,
                appBarTheme: new AppBarThemeData(ActionsIconTheme: actionsIconTheme)),
            home: new Scaffold(appBar: new AppBar(
                leading: new IconButton(icon: new Icon(Icons.Menu), onPressed: () => { }),
                actions: [new IconButton(icon: new Icon(Icons.Add), onPressed: () => { })],
                title: new Text("Title")))));

        double? leadingIconButtonSize = IconStyle(tester, Icons.Menu)?.FontSize;
        double? actionIconButtonSize = IconStyle(tester, Icons.Add)?.FontSize;

        // The size of leading icon button should come from iconButtonTheme
        Assert.Equal(32.0, leadingIconButtonSize);
        Assert.Equal(actionsIconTheme.Size, actionIconButtonSize);
    }

    [Fact(DisplayName =
        "Material3 - AppBarThemeData.foregroundColor takes priority over IconButtonTheme.foregroundColor")]
    public void Material3AppBarThemeDataForegroundColorTakesPriorityOverIconButtonThemeForegroundColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var iconButtonTheme = new IconButtonThemeData(style: IconButton.StyleFrom(foregroundColor: MaterialColors.Red));
        var appBarTheme = new AppBarThemeData(ForegroundColor: MaterialColors.Green);
        var themeData = new ThemeData(iconButtonTheme: iconButtonTheme, appBarTheme: appBarTheme);

        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(appBar: new AppBar(
                title: new Text("title"),
                leading: new IconButton(icon: new Icon(Icons.Menu), onPressed: () => { }),
                actions: [new IconButton(icon: new Icon(Icons.Add), onPressed: () => { })]))));

        Color? leadingIconButtonColor = IconStyle(tester, Icons.Menu)?.Color;
        Color? actionIconButtonColor = IconStyle(tester, Icons.Add)?.Color;

        Assert.Equal(appBarTheme.ForegroundColor, leadingIconButtonColor);
        Assert.Equal(appBarTheme.ForegroundColor, actionIconButtonColor);
    }

    [Fact(DisplayName = "AppBar uses AppBarThemeData.titleSpacing")]
    public void AppBarUsesAppBarThemeDataTitleSpacing()
    {
        using FrameworkDartTester tester = CreateTester();
        double kTitleSpacing = 10;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(appBarTheme: new AppBarThemeData(TitleSpacing: kTitleSpacing)),
            home: new Scaffold(appBar: new AppBar(title: new Text("Title")))));

        NavigationToolbar navToolBar = tester.Widget<NavigationToolbar>(Find.ByType<NavigationToolbar>());
        Assert.Equal(kTitleSpacing, navToolBar.MiddleSpacing);
    }

    [Fact(DisplayName = "AppBar.titleSpacing takes priority over AppBarThemeData.titleSpacing")]
    public void AppBarTitleSpacingTakesPriorityOverAppBarThemeDataTitleSpacing()
    {
        using FrameworkDartTester tester = CreateTester();
        double kTitleSpacing = 10;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(appBarTheme: new AppBarThemeData(TitleSpacing: kTitleSpacing)),
            home: new Scaffold(appBar: new AppBar(title: new Text("Title"), titleSpacing: 40))));

        NavigationToolbar navToolBar = tester.Widget<NavigationToolbar>(Find.ByType<NavigationToolbar>());
        Assert.Equal(40.0, navToolBar.MiddleSpacing);
    }

    [Fact(DisplayName = "AppBar uses AppBarThemeData.leadingWidth")]
    public void AppBarUsesAppBarThemeDataLeadingWidth()
    {
        using FrameworkDartTester tester = CreateTester();
        double kLeadingWidth = 80;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(appBarTheme: new AppBarThemeData(LeadingWidth: kLeadingWidth)),
            home: new Scaffold(appBar: new AppBar(leading: new Icon(Icons.ChevronLeft)))));

        NavigationToolbar navToolBar = tester.Widget<NavigationToolbar>(Find.ByType<NavigationToolbar>());
        BoxConstraints leadingConstraints = (((ConstrainedBox)navToolBar.Leading!)).Constraints;
        Assert.Equal(kLeadingWidth, leadingConstraints.MaxWidth);
        Assert.Equal(kLeadingWidth, leadingConstraints.MinWidth);
    }

    [Fact(DisplayName = "AppBar.leadingWidth takes priority over AppBarThemeData.leadingWidth")]
    public void AppBarLeadingWidthTakesPriorityOverAppBarThemeDataLeadingWidth()
    {
        using FrameworkDartTester tester = CreateTester();
        double kLeadingWidth = 80;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(appBarTheme: new AppBarThemeData(LeadingWidth: kLeadingWidth)),
            home: new Scaffold(appBar: new AppBar(leading: new Icon(Icons.ChevronLeft), leadingWidth: 40))));

        NavigationToolbar navToolBar = tester.Widget<NavigationToolbar>(Find.ByType<NavigationToolbar>());
        BoxConstraints leadingConstraints = (((ConstrainedBox)navToolBar.Leading!)).Constraints;
        Assert.Equal(40.0, leadingConstraints.MaxWidth);
        Assert.Equal(40.0, leadingConstraints.MinWidth);
    }

    [Fact(DisplayName = "SliverAppBar uses AppBarThemeData.titleSpacing")]
    public void SliverAppBarUsesAppBarThemeDataTitleSpacing()
    {
        using FrameworkDartTester tester = CreateTester();
        double kTitleSpacing = 10;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(appBarTheme: new AppBarThemeData(TitleSpacing: kTitleSpacing)),
            home: new CustomScrollView(slivers: [new SliverAppBar(title: new Text("Title"))])));

        NavigationToolbar navToolBar = tester.Widget<NavigationToolbar>(Find.ByType<NavigationToolbar>());
        Assert.Equal(kTitleSpacing, navToolBar.MiddleSpacing);
    }

    [Fact(DisplayName = "SliverAppBar.titleSpacing takes priority over AppBarThemeData.titleSpacing ")]
    public void SliverAppBarTitleSpacingTakesPriorityOverAppBarThemeDataTitleSpacing()
    {
        using FrameworkDartTester tester = CreateTester();
        double kTitleSpacing = 10;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(appBarTheme: new AppBarThemeData(TitleSpacing: kTitleSpacing)),
            home: new CustomScrollView(slivers: [new SliverAppBar(title: new Text("Title"), titleSpacing: 40)])));

        NavigationToolbar navToolbar = tester.Widget<NavigationToolbar>(Find.ByType<NavigationToolbar>());
        Assert.Equal(40.0, navToolbar.MiddleSpacing);
    }

    [Fact(DisplayName = "SliverAppBar uses AppBarThemeData.leadingWidth")]
    public void SliverAppBarUsesAppBarThemeDataLeadingWidth()
    {
        using FrameworkDartTester tester = CreateTester();
        double kLeadingWidth = 80;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(appBarTheme: new AppBarThemeData(LeadingWidth: kLeadingWidth)),
            home: new CustomScrollView(slivers: [new SliverAppBar(leading: new Icon(Icons.ChevronLeft))])));

        NavigationToolbar navToolBar = tester.Widget<NavigationToolbar>(Find.ByType<NavigationToolbar>());
        BoxConstraints leadingConstraints = (((ConstrainedBox)navToolBar.Leading!)).Constraints;
        Assert.Equal(kLeadingWidth, leadingConstraints.MaxWidth);
        Assert.Equal(kLeadingWidth, leadingConstraints.MinWidth);
    }

    [Fact(DisplayName = "SliverAppBar.leadingWidth takes priority over AppBarThemeData.leadingWidth ")]
    public void SliverAppBarLeadingWidthTakesPriorityOverAppBarThemeDataLeadingWidth()
    {
        using FrameworkDartTester tester = CreateTester();
        double kLeadingWidth = 80;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(appBarTheme: new AppBarThemeData(LeadingWidth: kLeadingWidth)),
            home: new CustomScrollView(slivers: [
                new SliverAppBar(leading: new Icon(Icons.ChevronLeft), leadingWidth: 40)
            ])));

        NavigationToolbar navToolBar = tester.Widget<NavigationToolbar>(Find.ByType<NavigationToolbar>());
        BoxConstraints leadingConstraints = (((ConstrainedBox)navToolBar.Leading!)).Constraints;
        Assert.Equal(40.0, leadingConstraints.MaxWidth);
        Assert.Equal(40.0, leadingConstraints.MinWidth);
    }

    [Fact(DisplayName = "SliverAppBar.medium uses AppBarThemeData properties")]
    public void SliverAppBarMediumUsesAppBarThemeDataProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        string title = "Medium App Bar";

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(appBarTheme: AppBarTheme2),
            home: new CustomScrollView(
                primary: true,
                slivers: [
                    SliverAppBar.Medium(
                        leading: new IconButton(onPressed: () => { }, icon: new Icon(Icons.Menu)),
                        title: new Text(title),
                        actions: [new IconButton(onPressed: () => { }, icon: new Icon(Icons.Search))])
                ])));

        // Test title.
        RichText titleText = tester.FirstWidget<RichText>(Find.ByType<RichText>());
        Assert.Equal(AppBarTheme2.TitleTextStyle!.FontSize, titleText.Text.Style!.FontSize);
        Assert.Equal(AppBarTheme2.TitleTextStyle!.FontStyle, titleText.Text.Style!.FontStyle);

        // Test background color, shadow color, and shape.
        Material.Material material = tester.Widget<Material.Material>(Find.Descendant(
            of: Find.ByType<SliverAppBar>(),
            matching: Find.ByType<Material.Material>().First));
        Assert.Equal(AppBarTheme2.BackgroundColor, material.Color);
        Assert.Equal(AppBarTheme2.ShadowColor, material.ShadowColor);
        Assert.Equal(AppBarTheme2.Shape, material.Shape);

        RichText actionIcon = tester.Widget<RichText>(Find.ByType<RichText>().Last);
        Assert.Equal(AppBarTheme2.ActionsIconTheme!.Color, actionIcon.Text.Style!.Color);

        // Scroll to collapse the SliverAppBar.
        ScrollController controller = PrimaryController(tester);
        controller.JumpTo(120);
        tester.PumpAndSettle();

        // Test title spacing.
        Finder collapsedTitle = Find.Text(title).Last;
        Offset titleOffset = tester.GetTopLeft(collapsedTitle);
        Offset iconOffset = tester.GetTopRight(Find.Ancestor(
            of: Find.WidgetWithIcon<IconButton>(Icons.Menu),
            matching: Find.ByType<ConstrainedBox>()));
        Assert.Equal(iconOffset.Dx + AppBarTheme2.TitleSpacing!.Value, titleOffset.Dx);
    }

    [Fact(DisplayName = "SliverAppBar.medium properties take priority over AppBarThemeData properties")]
    public void SliverAppBarMediumPropertiesTakePriorityOverAppBarThemeDataProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        string title = "Medium App Bar";
        var backgroundColor = new Color(0xff000099);
        var foregroundColor = new Color(0xff00ff98);
        var shadowColor = new Color(0xff00ff97);
        ShapeBorder shape = new RoundedRectangleBorder(
            borderRadius: BorderRadiusDirectional.Only(bottomStart: Radius.Circular(12.0)));
        var iconTheme = new IconThemeData(Color: new Color(0xff00ff96));
        var actionsIconTheme = new IconThemeData(Color: new Color(0xff00ff95));
        double titleSpacing = 18.0;
        var titleTextStyle = new TextStyle(FontSize: 22.9, FontStyle: FontStyle.Italic);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(appBarTheme: AppBarTheme2),
            home: new CustomScrollView(
                primary: true,
                slivers: [
                    SliverAppBar.Medium(
                        centerTitle: false,
                        backgroundColor: backgroundColor,
                        foregroundColor: foregroundColor,
                        shadowColor: shadowColor,
                        shape: shape,
                        iconTheme: iconTheme,
                        actionsIconTheme: actionsIconTheme,
                        titleSpacing: titleSpacing,
                        titleTextStyle: titleTextStyle,
                        leading: new IconButton(onPressed: () => { }, icon: new Icon(Icons.Menu)),
                        title: new Text(title),
                        actions: [new IconButton(onPressed: () => { }, icon: new Icon(Icons.Search))])
                ])));

        // Test title.
        RichText titleText = tester.FirstWidget<RichText>(Find.ByType<RichText>());
        Assert.Equal(titleTextStyle, titleText.Text.Style);

        // Test background color, shadow color, and shape.
        Material.Material material = tester.Widget<Material.Material>(Find.Descendant(
            of: Find.ByType<SliverAppBar>(),
            matching: Find.ByType<Material.Material>().First));
        Assert.Equal(backgroundColor, material.Color);
        Assert.Equal(shadowColor, material.ShadowColor);
        Assert.Equal(shape, material.Shape);

        RichText actionIcon = tester.Widget<RichText>(Find.ByType<RichText>().Last);
        Assert.Equal(actionsIconTheme.Color, actionIcon.Text.Style!.Color);

        // Scroll to collapse the SliverAppBar.
        ScrollController controller = PrimaryController(tester);
        controller.JumpTo(120);
        tester.PumpAndSettle();

        // Test title spacing.
        Finder collapsedTitle = Find.Text(title).Last;
        Offset titleOffset = tester.GetTopLeft(collapsedTitle);
        Offset iconOffset = tester.GetTopRight(Find.Ancestor(
            of: Find.WidgetWithIcon<IconButton>(Icons.Menu),
            matching: Find.ByType<ConstrainedBox>()));
        Assert.Equal(iconOffset.Dx + titleSpacing, titleOffset.Dx);
    }

    [Fact(DisplayName = "SliverAppBar.large uses AppBarThemeData properties")]
    public void SliverAppBarLargeUsesAppBarThemeDataProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        string title = "Large App Bar";

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(appBarTheme: AppBarTheme2),
            home: new CustomScrollView(
                primary: true,
                slivers: [
                    SliverAppBar.Large(
                        leading: new IconButton(onPressed: () => { }, icon: new Icon(Icons.Menu)),
                        title: new Text(title),
                        actions: [new IconButton(onPressed: () => { }, icon: new Icon(Icons.Search))])
                ])));

        // Test title.
        RichText titleText = tester.FirstWidget<RichText>(Find.ByType<RichText>());
        Assert.Equal(AppBarTheme2.TitleTextStyle!.FontSize, titleText.Text.Style!.FontSize);
        Assert.Equal(AppBarTheme2.TitleTextStyle!.FontStyle, titleText.Text.Style!.FontStyle);

        // Test background color, shadow color, and shape.
        Material.Material material = tester.Widget<Material.Material>(Find.Descendant(
            of: Find.ByType<SliverAppBar>(),
            matching: Find.ByType<Material.Material>().First));
        Assert.Equal(AppBarTheme2.BackgroundColor, material.Color);
        Assert.Equal(AppBarTheme2.ShadowColor, material.ShadowColor);
        Assert.Equal(AppBarTheme2.Shape, material.Shape);

        RichText actionIcon = tester.Widget<RichText>(Find.ByType<RichText>().Last);
        Assert.Equal(AppBarTheme2.ActionsIconTheme!.Color, actionIcon.Text.Style!.Color);

        // Scroll to collapse the SliverAppBar.
        ScrollController controller = PrimaryController(tester);
        controller.JumpTo(120);
        tester.PumpAndSettle();

        // Test title spacing.
        Finder collapsedTitle = Find.Text(title).Last;
        Offset titleOffset = tester.GetTopLeft(collapsedTitle);
        Offset iconOffset = tester.GetTopRight(Find.Ancestor(
            of: Find.WidgetWithIcon<IconButton>(Icons.Menu),
            matching: Find.ByType<ConstrainedBox>()));
        Assert.Equal(iconOffset.Dx + AppBarTheme2.TitleSpacing!.Value, titleOffset.Dx);
    }

    [Fact(DisplayName = "SliverAppBar.large properties take priority over AppBarThemeData properties")]
    public void SliverAppBarLargePropertiesTakePriorityOverAppBarThemeDataProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        string title = "Large App Bar";
        var backgroundColor = new Color(0xff000099);
        var foregroundColor = new Color(0xff00ff98);
        var shadowColor = new Color(0xff00ff97);
        ShapeBorder shape = new RoundedRectangleBorder(
            borderRadius: BorderRadiusDirectional.Only(bottomStart: Radius.Circular(12.0)));
        var iconTheme = new IconThemeData(Color: new Color(0xff00ff96));
        var actionsIconTheme = new IconThemeData(Color: new Color(0xff00ff95));
        double titleSpacing = 18.0;
        var titleTextStyle = new TextStyle(FontSize: 22.9, FontStyle: FontStyle.Italic);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(appBarTheme: AppBarTheme2),
            home: new CustomScrollView(
                primary: true,
                slivers: [
                    SliverAppBar.Large(
                        centerTitle: false,
                        backgroundColor: backgroundColor,
                        foregroundColor: foregroundColor,
                        shadowColor: shadowColor,
                        shape: shape,
                        iconTheme: iconTheme,
                        actionsIconTheme: actionsIconTheme,
                        titleSpacing: titleSpacing,
                        titleTextStyle: titleTextStyle,
                        leading: new IconButton(onPressed: () => { }, icon: new Icon(Icons.Menu)),
                        title: new Text(title),
                        actions: [new IconButton(onPressed: () => { }, icon: new Icon(Icons.Search))])
                ])));

        // Test title.
        RichText titleText = tester.FirstWidget<RichText>(Find.ByType<RichText>());
        Assert.Equal(titleTextStyle, titleText.Text.Style);

        // Test background color, shadow color, and shape.
        Material.Material material = tester.Widget<Material.Material>(Find.Descendant(
            of: Find.ByType<SliverAppBar>(),
            matching: Find.ByType<Material.Material>().First));
        Assert.Equal(backgroundColor, material.Color);
        Assert.Equal(shadowColor, material.ShadowColor);
        Assert.Equal(shape, material.Shape);

        RichText actionIcon = tester.Widget<RichText>(Find.ByType<RichText>().Last);
        Assert.Equal(actionsIconTheme.Color, actionIcon.Text.Style!.Color);

        // Scroll to collapse the SliverAppBar.
        ScrollController controller = PrimaryController(tester);
        controller.JumpTo(120);
        tester.PumpAndSettle();

        // Test title spacing.
        Finder collapsedTitle = Find.Text(title).Last;
        Offset titleOffset = tester.GetTopLeft(collapsedTitle);
        Offset iconOffset = tester.GetTopRight(Find.Ancestor(
            of: Find.WidgetWithIcon<IconButton>(Icons.Menu),
            matching: Find.ByType<ConstrainedBox>()));
        Assert.Equal(iconOffset.Dx + titleSpacing, titleOffset.Dx);
    }

    [Fact(DisplayName = "SliverAppBar medium & large supports foregroundColor")]
    public void SliverAppBarMediumLargeSupportsForegroundColor()
    {
        using FrameworkDartTester tester = CreateTester();
        string title = "AppBar title";
        var appBarTheme = new AppBarThemeData(ForegroundColor: new Color(0xff00ff20));
        var foregroundColor = new Color(0xff001298);

        Widget BuildWidget(Color? color = null, AppBarThemeData? appBarTheme = null)
        {
            return new MaterialApp(
                theme: new ThemeData(appBarTheme: appBarTheme),
                home: new CustomScrollView(
                    primary: true,
                    slivers: [
                        SliverAppBar.Medium(foregroundColor: color, title: new Text(title)),
                        SliverAppBar.Large(foregroundColor: color, title: new Text(title))
                    ]));
        }

        tester.PumpWidget(BuildWidget(appBarTheme: appBarTheme));

        // Test AppBarThemeData.foregroundColor parameter.
        RichText mediumTitle = tester.Widget<RichText>(Find.ByType<RichText>().First);
        Assert.Equal(appBarTheme.ForegroundColor, mediumTitle.Text.Style!.Color);
        RichText largeTitle = tester.Widget<RichText>(Find.ByType<RichText>().First);
        Assert.Equal(appBarTheme.ForegroundColor, largeTitle.Text.Style!.Color);

        tester.PumpWidget(BuildWidget(color: foregroundColor, appBarTheme: appBarTheme));

        // Test foregroundColor parameter.
        mediumTitle = tester.Widget<RichText>(Find.ByType<RichText>().First);
        Assert.Equal(foregroundColor, mediumTitle.Text.Style!.Color);
        largeTitle = tester.Widget<RichText>(Find.ByType<RichText>().First);
        Assert.Equal(foregroundColor, largeTitle.Text.Style!.Color);
    }

    [DebugOnlyFact(DisplayName = "Default AppBarThemeData debugFillProperties")]
    public void DefaultAppBarThemeDataDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new AppBarThemeData().DebugFillProperties(builder);

        List<string> description = builder.Properties
            .Where(node => !node.IsFiltered(DiagnosticLevel.Info))
            .Select(node => node.ToString())
            .ToList();

        Assert.Equal(new List<string>(), description);
    }

    [DebugOnlyFact(DisplayName = "AppBarThemeData implements debugFillProperties")]
    public void AppBarThemeDataImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new AppBarThemeData(
            BackgroundColor: new Color(0xff000000),
            ForegroundColor: new Color(0xff000001),
            Elevation: 8.0,
            ScrolledUnderElevation: 3,
            ShadowColor: new Color(0xff000002),
            SurfaceTintColor: new Color(0xff000003),
            Shape: new StadiumBorder(),
            IconTheme: new IconThemeData(Color: new Color(0xff000004)),
            ActionsIconTheme: new IconThemeData(Color: new Color(0xff000004)),
            CenterTitle: true,
            TitleSpacing: 40.0,
            LeadingWidth: 96,
            ToolbarHeight: 96,
            ToolbarTextStyle: new TextStyle(Color: new Color(0xff000005)),
            TitleTextStyle: new TextStyle(Color: new Color(0xff000006)),
            SystemOverlayStyle: new SystemUiOverlayStyle(systemNavigationBarColor: new Color(0xff000007)),
            ActionsPadding: EdgeInsets.Symmetric(horizontal: 8.0)).DebugFillProperties(builder);

        List<string> description = builder.Properties
            .Where(node => !node.IsFiltered(DiagnosticLevel.Info))
            .Select(node => node.ToString())
            .ToList();

        Assert.Equal(
            [
                $"backgroundColor: {new Color(0xff000000)}",
                $"foregroundColor: {new Color(0xff000001)}",
                "elevation: 8.0",
                "scrolledUnderElevation: 3.0",
                $"shadowColor: {new Color(0xff000002)}",
                $"surfaceTintColor: {new Color(0xff000003)}",
                "shape: StadiumBorder(BorderSide(width: 0.0, style: none))",
                $"iconTheme: IconThemeData#00000(color: {new Color(0xff000004)})",
                $"actionsIconTheme: IconThemeData#00000(color: {new Color(0xff000004)})",
                "centerTitle: true",
                "titleSpacing: 40.0",
                "leadingWidth: 96.0",
                "toolbarHeight: 96.0",
                $"toolbarTextStyle: TextStyle(inherit: true, color: {new Color(0xff000005)})",
                $"titleTextStyle: TextStyle(inherit: true, color: {new Color(0xff000006)})",
                $"systemOverlayStyle: SystemUiOverlayStyle(systemNavigationBarColor: {new Color(0xff000007)})",
                "actionsPadding: EdgeInsets(8.0, 0.0, 8.0, 0.0)"
            ],
            description.Select(FrameworkDartTester.IgnoringHashCodes));
    }

    [Fact(DisplayName = "Local AppBarTheme overrides defaults")]
    public void LocalAppBarThemeOverridesDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        Color backgroundColor = MaterialColors.BlueAccent;
        Color foregroundColor = MaterialColors.White;
        double elevation = 1.0;
        double scrolledUnderElevation = 2.0;
        Color shadowColor = MaterialColors.Black87;
        Color surfaceTintColor = MaterialColors.Transparent;
        ShapeBorder shape = new RoundedRectangleBorder();
        var iconTheme = new IconThemeData(Color: MaterialColors.Red);
        var actionsIconTheme = new IconThemeData(Color: new Color(0xFF6750A4));
        bool centerTitle = true;
        double titleSpacing = 20.0;
        double leadingWidth = 80.0;
        double toolbarHeight = 100.0;
        var toolbarTextStyle = new TextStyle(Color: MaterialColors.Yellow);
        var titleTextStyle = new TextStyle(Color: MaterialColors.Orange);
        SystemUiOverlayStyle systemOverlayStyle = SystemUiOverlayStyle.Dark;
        EdgeInsetsGeometry actionsPadding = EdgeInsets.All(8);

        var appbarThemeData = new AppBarThemeData(
            BackgroundColor: backgroundColor,
            ForegroundColor: foregroundColor,
            Elevation: elevation,
            ScrolledUnderElevation: scrolledUnderElevation,
            ShadowColor: shadowColor,
            SurfaceTintColor: surfaceTintColor,
            Shape: shape,
            IconTheme: iconTheme,
            ActionsIconTheme: actionsIconTheme,
            CenterTitle: centerTitle,
            TitleSpacing: titleSpacing,
            LeadingWidth: leadingWidth,
            ToolbarHeight: toolbarHeight,
            ToolbarTextStyle: toolbarTextStyle,
            TitleTextStyle: titleTextStyle,
            SystemOverlayStyle: systemOverlayStyle,
            ActionsPadding: actionsPadding);

        tester.PumpWidget(new MaterialApp(home: new AppBarTheme(
            data: appbarThemeData,
            child: new Scaffold(appBar: new AppBar(
                title: new Text("Title"),
                leading: new IconButton(icon: new Icon(Icons.Menu), onPressed: () => { }),
                actions: [new IconButton(icon: new Icon(Icons.Add), onPressed: () => { })])))));

        Material.Material material = GetAppBarMaterial(tester);
        Assert.Equal(backgroundColor, material.Color);
        Assert.Equal(elevation, material.Elevation);
        Assert.Equal(shadowColor, material.ShadowColor);
        Assert.Equal(surfaceTintColor, material.SurfaceTintColor);
        Assert.Equal(shape, material.Shape);

        IconTheme leadingIconTheme = GetAppBarIconTheme(tester);
        Assert.Equal(iconTheme, leadingIconTheme.Data);

        IconTheme actionsIconThemeWidget = GetAppBarActionsIconTheme(tester);
        Assert.Equal(appbarThemeData.ActionsIconTheme!.Color, actionsIconThemeWidget.Data.Color);
        Assert.Equal(appbarThemeData.ActionsIconTheme!.Size, actionsIconThemeWidget.Data.Size);

        NavigationToolbar navToolbar = tester.Widget<NavigationToolbar>(Find.ByType<NavigationToolbar>());
        Assert.Equal(centerTitle, navToolbar.CenterMiddle);
        Assert.Equal(titleSpacing, navToolbar.MiddleSpacing);

        BoxConstraints leadingConstraints = (((ConstrainedBox)navToolbar.Leading!)).Constraints;
        Assert.Equal(leadingWidth, leadingConstraints.MaxWidth);
        Assert.Equal(leadingWidth, leadingConstraints.MinWidth);

        Assert.Equal(toolbarHeight, tester.GetSize(Find.ByType<AppBar>()).Height);

        DefaultTextStyle text = GetAppBarText(tester);
        Assert.Equal(toolbarTextStyle, text.Style);

        RichText titleText = tester.Widget<RichText>(Find.Descendant(
            of: Find.Text("Title"),
            matching: Find.ByType<RichText>()));
        Assert.Equal(titleTextStyle, titleText.Text.Style);

        Assert.Equal(systemOverlayStyle, SystemChrome.LatestStyle);

        Padding actionsPaddingWidget = tester.Widget<Padding>(Find.Descendant(
            of: Find.ByType<NavigationToolbar>(),
            matching: Find.ByType<Padding>().Last));
        Assert.Equal(actionsPadding, actionsPaddingWidget.Insets);

        Size appBarSize = tester.GetSize(Find.ByType<AppBar>());
        Assert.Equal(toolbarHeight, appBarSize.Height);
    }

    [Fact(DisplayName = "Local AppBarTheme can override global AppBarTheme")]
    public void LocalAppBarThemeCanOverrideGlobalAppBarTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        Color backgroundColor = MaterialColors.BlueAccent;
        Color foregroundColor = MaterialColors.White;
        double elevation = 1.0;
        double scrolledUnderElevation = 2.0;
        Color shadowColor = MaterialColors.Black87;
        Color surfaceTintColor = MaterialColors.Transparent;
        ShapeBorder shape = new RoundedRectangleBorder();
        var iconTheme = new IconThemeData(Color: MaterialColors.Red);
        var actionsIconTheme = new IconThemeData(Color: new Color(0xFF6750A4));
        bool centerTitle = true;
        double titleSpacing = 20.0;
        double leadingWidth = 80.0;
        double toolbarHeight = 100.0;
        var toolbarTextStyle = new TextStyle(Color: MaterialColors.Yellow);
        var titleTextStyle = new TextStyle(Color: MaterialColors.Orange);
        SystemUiOverlayStyle systemOverlayStyle = SystemUiOverlayStyle.Dark;
        EdgeInsetsGeometry actionsPadding = EdgeInsets.All(8);

        var appbarThemeData = new AppBarThemeData(
            BackgroundColor: backgroundColor,
            ForegroundColor: foregroundColor,
            Elevation: elevation,
            ScrolledUnderElevation: scrolledUnderElevation,
            ShadowColor: shadowColor,
            SurfaceTintColor: surfaceTintColor,
            Shape: shape,
            IconTheme: iconTheme,
            ActionsIconTheme: actionsIconTheme,
            CenterTitle: centerTitle,
            TitleSpacing: titleSpacing,
            LeadingWidth: leadingWidth,
            ToolbarHeight: toolbarHeight,
            ToolbarTextStyle: toolbarTextStyle,
            TitleTextStyle: titleTextStyle,
            SystemOverlayStyle: systemOverlayStyle,
            ActionsPadding: actionsPadding);
        var globalAppbarThemeData = new AppBarThemeData(
            BackgroundColor: MaterialColors.Red,
            ForegroundColor: MaterialColors.Green,
            Elevation: 0.0,
            ScrolledUnderElevation: 0.0,
            ShadowColor: MaterialColors.Blue,
            SurfaceTintColor: MaterialColors.Yellow,
            Shape: new RoundedRectangleBorder(),
            IconTheme: new IconThemeData(Color: MaterialColors.Black),
            ActionsIconTheme: new IconThemeData(Color: MaterialColors.Purple),
            CenterTitle: false,
            TitleSpacing: 10.0,
            LeadingWidth: 50.0,
            ToolbarHeight: 50.0,
            ToolbarTextStyle: new TextStyle(Color: MaterialColors.White),
            TitleTextStyle: new TextStyle(Color: MaterialColors.Black),
            SystemOverlayStyle: SystemUiOverlayStyle.Light,
            ActionsPadding: EdgeInsets.Zero);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(appBarTheme: globalAppbarThemeData),
            home: new AppBarTheme(
                data: appbarThemeData,
                child: new Scaffold(appBar: new AppBar(
                    title: new Text("Title"),
                    leading: new IconButton(icon: new Icon(Icons.Menu), onPressed: () => { }),
                    actions: [new IconButton(icon: new Icon(Icons.Add), onPressed: () => { })])))));

        Material.Material material = GetAppBarMaterial(tester);
        Assert.Equal(backgroundColor, material.Color);
        Assert.Equal(elevation, material.Elevation);
        Assert.Equal(shadowColor, material.ShadowColor);
        Assert.Equal(surfaceTintColor, material.SurfaceTintColor);
        Assert.Equal(shape, material.Shape);

        IconTheme leadingIconTheme = GetAppBarIconTheme(tester);
        Assert.Equal(iconTheme, leadingIconTheme.Data);

        IconTheme actionsIconThemeWidget = GetAppBarActionsIconTheme(tester);
        Assert.Equal(appbarThemeData.ActionsIconTheme!.Color, actionsIconThemeWidget.Data.Color);
        Assert.Equal(appbarThemeData.ActionsIconTheme!.Size, actionsIconThemeWidget.Data.Size);

        NavigationToolbar navToolbar = tester.Widget<NavigationToolbar>(Find.ByType<NavigationToolbar>());
        Assert.Equal(centerTitle, navToolbar.CenterMiddle);
        Assert.Equal(titleSpacing, navToolbar.MiddleSpacing);

        BoxConstraints leadingConstraints = (((ConstrainedBox)navToolbar.Leading!)).Constraints;
        Assert.Equal(leadingWidth, leadingConstraints.MaxWidth);
        Assert.Equal(leadingWidth, leadingConstraints.MinWidth);

        Assert.Equal(toolbarHeight, tester.GetSize(Find.ByType<AppBar>()).Height);

        DefaultTextStyle text = GetAppBarText(tester);
        Assert.Equal(toolbarTextStyle, text.Style);

        RichText titleText = tester.Widget<RichText>(Find.Descendant(
            of: Find.Text("Title"),
            matching: Find.ByType<RichText>()));
        Assert.Equal(titleTextStyle, titleText.Text.Style);

        Assert.Equal(systemOverlayStyle, SystemChrome.LatestStyle);

        Padding actionsPaddingWidget = tester.Widget<Padding>(Find.Descendant(
            of: Find.ByType<NavigationToolbar>(),
            matching: Find.ByType<Padding>().Last));
        Assert.Equal(actionsPadding, actionsPaddingWidget.Insets);

        Size appBarSize = tester.GetSize(Find.ByType<AppBar>());
        Assert.Equal(toolbarHeight, appBarSize.Height);
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/130485.
    [Fact(DisplayName = "Material3 - AppBarThemeData.iconTheme correctly applies custom white color in dark mode")]
    public void Material3AppBarThemeDataIconThemeCorrectlyAppliesCustomWhiteColorInDarkMode()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData(
            brightness: Brightness.Dark,
            appBarTheme: new AppBarThemeData(IconTheme: new IconThemeData(Color: MaterialColors.White)));
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(appBar: new AppBar(
                leading: new IconButton(icon: new Icon(Icons.Menu), onPressed: () => { }),
                actions: [new IconButton(icon: new Icon(Icons.Add), onPressed: () => { })]))));

        Color? LeadingIconButtonColor() => IconStyle(tester, Icons.Menu)?.Color;
        Color? ActionIconButtonColor() => IconStyle(tester, Icons.Add)?.Color;

        Assert.Equal(MaterialColors.White, LeadingIconButtonColor());
        Assert.Equal(MaterialColors.White, ActionIconButtonColor());
    }

    private static AppBarThemeData TestAppBarTheme()
    {
        SystemUiOverlayStyle systemOverlayStyle = SystemUiOverlayStyle.Dark;
        Color backgroundColor = MaterialColors.LightBlue;
        double elevation = 6.0;
        Color shadowColor = MaterialColors.Red;
        Color surfaceTintColor = MaterialColors.Green;
        var iconThemeData = new IconThemeData(Color: MaterialColors.Black);
        var actionsIconThemeData = new IconThemeData(Color: MaterialColors.Pink);
        return new AppBarThemeData(
            ActionsIconTheme: actionsIconThemeData,
            SystemOverlayStyle: systemOverlayStyle,
            BackgroundColor: backgroundColor,
            Elevation: elevation,
            ShadowColor: shadowColor,
            SurfaceTintColor: surfaceTintColor,
            Shape: new StadiumBorder(),
            IconTheme: iconThemeData,
            ToolbarHeight: 96,
            ToolbarTextStyle: new TextStyle(Color: MaterialColors.Yellow),
            TitleTextStyle: new TextStyle(Color: MaterialColors.Pink));
    }

    private static Material.Material GetAppBarMaterial(FrameworkDartTester tester)
    {
        return tester.Widget<Material.Material>(Find.Descendant(
            of: Find.ByType<AppBar>(),
            matching: Find.ByType<Material.Material>()).First);
    }

    private static IconTheme GetAppBarIconTheme(FrameworkDartTester tester)
    {
        return tester.Widget<IconTheme>(Find.Descendant(
            of: Find.ByType<AppBar>(),
            matching: Find.ByType<IconTheme>()).First);
    }

    private static IconTheme GetAppBarActionsIconTheme(FrameworkDartTester tester)
    {
        return tester.Widget<IconTheme>(Find.Descendant(
            of: Find.ByType<NavigationToolbar>(),
            matching: Find.ByType<IconTheme>()).First);
    }

    private static RichText GetAppBarIconRichText(FrameworkDartTester tester)
    {
        return tester.Widget<RichText>(Find.Descendant(
            of: Find.ByType<Icon>(),
            matching: Find.ByType<RichText>()).First);
    }

    private static DefaultTextStyle GetAppBarText(FrameworkDartTester tester)
    {
        return tester.Widget<DefaultTextStyle>(Find.Descendant(
            of: Find.ByType<CustomSingleChildLayout>(),
            matching: Find.ByType<DefaultTextStyle>()).First);
    }

    private static TextStyle? IconStyle(FrameworkDartTester tester, IconData icon)
    {
        RichText iconRichText = tester.Widget<RichText>(Find.Descendant(
            of: Find.ByIcon(icon).First,
            matching: Find.ByType<RichText>()));
        return iconRichText.Text.Style;
    }
}
