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

// Dart parity source: material_ui/test/banner_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class BannerThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "MaterialBannerThemeData copyWith, ==, hashCode basics")]
    public void MaterialBannerThemeDataCopyWithHashCodeBasics()
    {
        Assert.Equal(new MaterialBannerThemeData().CopyWith(), new MaterialBannerThemeData());
        Assert.Equal(
            new MaterialBannerThemeData().CopyWith().GetHashCode(),
            new MaterialBannerThemeData().GetHashCode());
    }

    [Fact(DisplayName = "MaterialBannerThemeData null fields by default")]
    public void MaterialBannerThemeDataNullFieldsByDefault()
    {
        var bannerTheme = new MaterialBannerThemeData();
        Assert.Null(bannerTheme.BackgroundColor);
        Assert.Null(bannerTheme.SurfaceTintColor);
        Assert.Null(bannerTheme.ShadowColor);
        Assert.Null(bannerTheme.DividerColor);
        Assert.Null(bannerTheme.ContentTextStyle);
        Assert.Null(bannerTheme.Elevation);
        Assert.Null(bannerTheme.Padding);
        Assert.Null(bannerTheme.LeadingPadding);
    }

    [DebugOnlyFact(DisplayName = "Default MaterialBannerThemeData debugFillProperties")]
    public void DefaultMaterialBannerThemeDataDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new MaterialBannerThemeData().DebugFillProperties(builder);

        List<string> description = builder.Properties
            .Where(node => !node.IsFiltered(DiagnosticLevel.Info))
            .Select(node => node.ToString())
            .ToList();

        Assert.Equal(new List<string>(), description);
    }

    [DebugOnlyFact(DisplayName = "MaterialBannerThemeData implements debugFillProperties")]
    public void MaterialBannerThemeDataImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new MaterialBannerThemeData(
            BackgroundColor: new Color(0xfffffff0),
            SurfaceTintColor: new Color(0xfffffff1),
            ShadowColor: new Color(0xfffffff2),
            DividerColor: new Color(0xfffffff3),
            ContentTextStyle: new TextStyle(Color: new Color(0xfffffff4)),
            Elevation: 4.0,
            Padding: EdgeInsets.All(20.0),
            LeadingPadding: EdgeInsets.Only(left: 8.0)).DebugFillProperties(builder);

        List<string> description = builder.Properties
            .Where(node => !node.IsFiltered(DiagnosticLevel.Info))
            .Select(node => node.ToString())
            .ToList();

        Assert.Equal(
            new List<string> {
                $"backgroundColor: {new Color(0xfffffff0)}",
                $"surfaceTintColor: {new Color(0xfffffff1)}",
                $"shadowColor: {new Color(0xfffffff2)}",
                $"dividerColor: {new Color(0xfffffff3)}",
                $"contentTextStyle: TextStyle(inherit: true, color: {new Color(0xfffffff4)})",
                "elevation: 4.0",
                "padding: EdgeInsets.all(20.0)",
                "leadingPadding: EdgeInsets(8.0, 0.0, 0.0, 0.0)"
             },
            description);
    }

    [Fact(DisplayName = "Material3 - Passing no MaterialBannerThemeData returns defaults")]
    public void Material3PassingNoMaterialBannerThemeDataReturnsDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        string contentText = "Content";
        var theme = new ThemeData();
        ThemeData localizedTheme = null!;

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            builder: (context, child) =>
            {
                localizedTheme = Theme.Of(context);
                return child!;
            },
            home: new Scaffold(body: new MaterialBanner(
                content: new Text(contentText),
                leading: new Icon(Icons.Umbrella),
                actions: [new TextButton(child: new Text("Action"), onPressed: () => { })]))));

        Material.Material material = GetMaterialFromText(tester, contentText);
        Assert.Equal(theme.ColorScheme.SurfaceContainerLow, material.Color);
        Assert.Equal(MaterialColors.Transparent, material.SurfaceTintColor);
        Assert.Null(material.ShadowColor);
        Assert.Equal(0.0, material.Elevation);

        RenderParagraph content = GetTextRenderObjectFromDialog(tester, contentText);
        Assert.Equal(localizedTheme.TextTheme.BodyMedium, content.Text.Style);

        Offset rowTopLeft = tester.GetTopLeft(Find.ByType<Row>());
        Offset materialTopLeft = tester.GetTopLeft(MaterialFinder());
        Offset leadingTopLeft = tester.GetTopLeft(Find.ByIcon(Icons.Umbrella));
        Assert.Equal(2.0, rowTopLeft.Dy - materialTopLeft.Dy); // Default single line top padding.
        Assert.Equal(16.0, rowTopLeft.Dx - materialTopLeft.Dx); // Default single line start padding.
        Assert.Equal(16.0, leadingTopLeft.Dy - materialTopLeft.Dy); // Default leading padding.
        Assert.Equal(16.0, leadingTopLeft.Dx - materialTopLeft.Dx); // Default leading padding.

        Divider divider = tester.Widget<Divider>(Find.ByType<Divider>());
        Assert.Equal(theme.ColorScheme.OutlineVariant, divider.Color);
    }

    [Fact(DisplayName =
        "Material3 - Passing no MaterialBannerThemeData returns defaults when presented by ScaffoldMessenger")]
    public void Material3PassingNoMaterialBannerThemeDataReturnsDefaultsWhenPresentedByScaffoldMessenger()
    {
        using FrameworkDartTester tester = CreateTester();
        string contentText = "Content";
        var tapTarget = new ValueKey<string>("tap-target");
        var theme = new ThemeData();
        ThemeData localizedTheme = null!;

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new Builder(builder: context =>
            {
                localizedTheme = Theme.Of(context);
                return new GestureDetector(
                    key: tapTarget,
                    onTap: () =>
                    {
                        ScaffoldMessenger.Of(context).ShowMaterialBanner(new MaterialBanner(
                            content: new Text(contentText),
                            leading: new Icon(Icons.Umbrella),
                            actions: [new TextButton(child: new Text("Action"), onPressed: () => { })]));
                    },
                    behavior: HitTestBehavior.Opaque,
                    child: new SizedBox(height: 100.0, width: 100.0));
            }))));
        tester.Tap(Find.ByKey(tapTarget));
        tester.PumpAndSettle();

        Material.Material material = GetMaterialFromText(tester, contentText);
        Assert.Equal(theme.ColorScheme.SurfaceContainerLow, material.Color);
        Assert.Equal(MaterialColors.Transparent, material.SurfaceTintColor);
        Assert.Null(material.ShadowColor);
        Assert.Equal(0.0, material.Elevation);

        RenderParagraph content = GetTextRenderObjectFromDialog(tester, contentText);
        Assert.Equal(localizedTheme.TextTheme.BodyMedium, content.Text.Style);

        Offset rowTopLeft = tester.GetTopLeft(Find.ByType<Row>());
        Offset materialTopLeft = tester.GetTopLeft(MaterialFinder());
        Offset leadingTopLeft = tester.GetTopLeft(Find.ByIcon(Icons.Umbrella));
        Assert.Equal(2.0, rowTopLeft.Dy - materialTopLeft.Dy); // Default single line top padding.
        Assert.Equal(16.0, rowTopLeft.Dx - materialTopLeft.Dx); // Default single line start padding.
        Assert.Equal(16.0, leadingTopLeft.Dy - materialTopLeft.Dy); // Default leading padding.
        Assert.Equal(16.0, leadingTopLeft.Dx - materialTopLeft.Dx); // Default leading padding.

        Divider divider = tester.Widget<Divider>(Find.ByType<Divider>());
        Assert.Equal(theme.ColorScheme.OutlineVariant, divider.Color);
    }

    [Fact(DisplayName = "MaterialBanner uses values from MaterialBannerThemeData")]
    public void MaterialBannerUsesValuesFromMaterialBannerThemeData()
    {
        using FrameworkDartTester tester = CreateTester();
        MaterialBannerThemeData bannerTheme = BannerTheme();
        string contentText = "Content";
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(bannerTheme: bannerTheme),
            home: new Scaffold(body: new MaterialBanner(
                leading: new Icon(Icons.AcUnit),
                content: new Text(contentText),
                actions: [new TextButton(child: new Text("Action"), onPressed: () => { })]))));

        Material.Material material = GetMaterialFromText(tester, contentText);
        Assert.Equal(bannerTheme.BackgroundColor, material.Color);
        Assert.Equal(bannerTheme.SurfaceTintColor, material.SurfaceTintColor);
        Assert.Equal(bannerTheme.ShadowColor, material.ShadowColor);
        Assert.Equal(bannerTheme.Elevation, material.Elevation);

        RenderParagraph content = GetTextRenderObjectFromDialog(tester, contentText);
        Assert.Equal(bannerTheme.ContentTextStyle, content.Text.Style);

        Offset contentTopLeft = tester.GetTopLeft(TextFinder(contentText));
        Offset materialTopLeft = tester.GetTopLeft(MaterialFinder());
        Offset leadingTopLeft = tester.GetTopLeft(Find.ByIcon(Icons.AcUnit));
        Assert.Equal(24.0, contentTopLeft.Dy - materialTopLeft.Dy);
        Assert.Equal(41.0, contentTopLeft.Dx - materialTopLeft.Dx);
        Assert.Equal(19.0, leadingTopLeft.Dy - materialTopLeft.Dy);
        Assert.Equal(11.0, leadingTopLeft.Dx - materialTopLeft.Dx);

        Finds.Nothing(Find.ByType<Divider>());
    }

    [Fact(DisplayName = "MaterialBanner uses values from MaterialBannerThemeData when presented by ScaffoldMessenger")]
    public void MaterialBannerUsesValuesFromMaterialBannerThemeDataWhenPresentedByScaffoldMessenger()
    {
        using FrameworkDartTester tester = CreateTester();
        MaterialBannerThemeData bannerTheme = BannerTheme();
        string contentText = "Content";
        var tapTarget = new ValueKey<string>("tap-target");
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(bannerTheme: bannerTheme),
            home: new Scaffold(body: new Builder(builder: context =>
            {
                return new GestureDetector(
                    key: tapTarget,
                    onTap: () =>
                    {
                        ScaffoldMessenger.Of(context).ShowMaterialBanner(new MaterialBanner(
                            leading: new Icon(Icons.AcUnit),
                            content: new Text(contentText),
                            actions: [new TextButton(child: new Text("Action"), onPressed: () => { })]));
                    },
                    behavior: HitTestBehavior.Opaque,
                    child: new SizedBox(height: 100.0, width: 100.0));
            }))));
        tester.Tap(Find.ByKey(tapTarget));
        tester.PumpAndSettle();

        Material.Material material = GetMaterialFromText(tester, contentText);
        Assert.Equal(bannerTheme.BackgroundColor, material.Color);
        Assert.Equal(bannerTheme.SurfaceTintColor, material.SurfaceTintColor);
        Assert.Equal(bannerTheme.ShadowColor, material.ShadowColor);
        Assert.Equal(bannerTheme.Elevation, material.Elevation);

        RenderParagraph content = GetTextRenderObjectFromDialog(tester, contentText);
        Assert.Equal(bannerTheme.ContentTextStyle, content.Text.Style);

        Offset contentTopLeft = tester.GetTopLeft(TextFinder(contentText));
        Offset materialTopLeft = tester.GetTopLeft(MaterialFinder());
        Offset leadingTopLeft = tester.GetTopLeft(Find.ByIcon(Icons.AcUnit));
        Assert.Equal(24.0, contentTopLeft.Dy - materialTopLeft.Dy);
        Assert.Equal(41.0, contentTopLeft.Dx - materialTopLeft.Dx);
        Assert.Equal(19.0, leadingTopLeft.Dy - materialTopLeft.Dy);
        Assert.Equal(11.0, leadingTopLeft.Dx - materialTopLeft.Dx);

        Finds.Nothing(Find.ByType<Divider>());
    }

    [Fact(DisplayName = "MaterialBanner widget properties take priority over theme")]
    public void MaterialBannerWidgetPropertiesTakePriorityOverTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        Color backgroundColor = MaterialColors.Purple;
        Color surfaceTintColor = MaterialColors.Red;
        Color shadowColor = MaterialColors.Orange;
        var textStyle = new TextStyle(Color: MaterialColors.Green);
        MaterialBannerThemeData bannerTheme = BannerTheme();
        string contentText = "Content";

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(bannerTheme: bannerTheme),
            home: new Scaffold(body: new MaterialBanner(
                backgroundColor: backgroundColor,
                surfaceTintColor: surfaceTintColor,
                shadowColor: shadowColor,
                elevation: 6.0,
                leading: new Icon(Icons.AcUnit),
                contentTextStyle: textStyle,
                content: new Text(contentText),
                padding: EdgeInsets.All(10),
                leadingPadding: EdgeInsets.All(12),
                actions: [new TextButton(child: new Text("Action"), onPressed: () => { })]))));

        Material.Material material = GetMaterialFromText(tester, contentText);
        Assert.Equal(backgroundColor, material.Color);
        Assert.Equal(surfaceTintColor, material.SurfaceTintColor);
        Assert.Equal(shadowColor, material.ShadowColor);
        Assert.Equal(6.0, material.Elevation);

        RenderParagraph content = GetTextRenderObjectFromDialog(tester, contentText);
        Assert.Equal(textStyle, content.Text.Style);

        Offset contentTopLeft = tester.GetTopLeft(TextFinder(contentText));
        Offset materialTopLeft = tester.GetTopLeft(MaterialFinder());
        Offset leadingTopLeft = tester.GetTopLeft(Find.ByIcon(Icons.AcUnit));
        Assert.Equal(29.0, contentTopLeft.Dy - materialTopLeft.Dy);
        Assert.Equal(58.0, contentTopLeft.Dx - materialTopLeft.Dx);
        Assert.Equal(24.0, leadingTopLeft.Dy - materialTopLeft.Dy);
        Assert.Equal(22.0, leadingTopLeft.Dx - materialTopLeft.Dx);

        Finds.Nothing(Find.ByType<Divider>());
    }

    [Fact(DisplayName =
        "MaterialBanner widget properties take priority over theme when presented by ScaffoldMessenger")]
    public void MaterialBannerWidgetPropertiesTakePriorityOverThemeWhenPresentedByScaffoldMessenger()
    {
        using FrameworkDartTester tester = CreateTester();
        Color backgroundColor = MaterialColors.Purple;
        double elevation = 6.0;
        var textStyle = new TextStyle(Color: MaterialColors.Green);
        MaterialBannerThemeData bannerTheme = BannerTheme();
        string contentText = "Content";
        var tapTarget = new ValueKey<string>("tap-target");

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(bannerTheme: bannerTheme),
            home: new Scaffold(body: new Builder(builder: context =>
            {
                return new GestureDetector(
                    key: tapTarget,
                    onTap: () =>
                    {
                        ScaffoldMessenger.Of(context).ShowMaterialBanner(new MaterialBanner(
                            backgroundColor: backgroundColor,
                            elevation: elevation,
                            leading: new Icon(Icons.AcUnit),
                            contentTextStyle: textStyle,
                            content: new Text(contentText),
                            padding: EdgeInsets.All(10),
                            leadingPadding: EdgeInsets.All(12),
                            actions: [new TextButton(child: new Text("Action"), onPressed: () => { })]));
                    },
                    behavior: HitTestBehavior.Opaque,
                    child: new SizedBox(height: 100.0, width: 100.0));
            }))));
        tester.Tap(Find.ByKey(tapTarget));
        tester.PumpAndSettle();

        Material.Material material = GetMaterialFromText(tester, contentText);
        Assert.Equal(backgroundColor, material.Color);
        Assert.Equal(elevation, material.Elevation);

        RenderParagraph content = GetTextRenderObjectFromDialog(tester, contentText);
        Assert.Equal(textStyle, content.Text.Style);

        Offset contentTopLeft = tester.GetTopLeft(TextFinder(contentText));
        Offset materialTopLeft = tester.GetTopLeft(MaterialFinder());
        Offset leadingTopLeft = tester.GetTopLeft(Find.ByIcon(Icons.AcUnit));
        Assert.Equal(29.0, contentTopLeft.Dy - materialTopLeft.Dy);
        Assert.Equal(58.0, contentTopLeft.Dx - materialTopLeft.Dx);
        Assert.Equal(24.0, leadingTopLeft.Dy - materialTopLeft.Dy);
        Assert.Equal(22.0, leadingTopLeft.Dx - materialTopLeft.Dx);

        Finds.Nothing(Find.ByType<Divider>());
    }

    [Fact(DisplayName = "MaterialBanner uses color scheme when necessary")]
    public void MaterialBannerUsesColorSchemeWhenNecessary()
    {
        using FrameworkDartTester tester = CreateTester();
        ColorScheme colorScheme = ColorScheme.Light().CopyWith(surface: MaterialColors.Purple);
        string contentText = "Content";
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(colorScheme: colorScheme),
            home: new Scaffold(body: new MaterialBanner(
                content: new Text(contentText),
                actions: [new TextButton(child: new Text("Action"), onPressed: () => { })]))));

        Material.Material material = GetMaterialFromText(tester, contentText);
        Assert.Equal(colorScheme.SurfaceContainerLow, material.Color);
    }

    [Fact(DisplayName = "MaterialBanner uses color scheme when necessary when presented by ScaffoldMessenger")]
    public void MaterialBannerUsesColorSchemeWhenNecessaryWhenPresentedByScaffoldMessenger()
    {
        using FrameworkDartTester tester = CreateTester();
        ColorScheme colorScheme = ColorScheme.Light().CopyWith(surface: MaterialColors.Purple);
        string contentText = "Content";
        var tapTarget = new ValueKey<string>("tap-target");
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(colorScheme: colorScheme),
            home: new Scaffold(body: new Builder(builder: context =>
            {
                return new GestureDetector(
                    key: tapTarget,
                    onTap: () =>
                    {
                        ScaffoldMessenger.Of(context).ShowMaterialBanner(new MaterialBanner(
                            content: new Text(contentText),
                            actions: [new TextButton(child: new Text("Action"), onPressed: () => { })]));
                    },
                    behavior: HitTestBehavior.Opaque,
                    child: new SizedBox(height: 100.0, width: 100.0));
            }))));
        tester.Tap(Find.ByKey(tapTarget));
        tester.PumpAndSettle();

        Material.Material material = GetMaterialFromText(tester, contentText);
        Assert.Equal(colorScheme.SurfaceContainerLow, material.Color);
    }

    // These tests are only relevant for Material 2. Once Material 2
    // support is deprecated and the APIs are removed, these tests
    // can be deleted.
    [Fact(DisplayName = "Material2 - Passing no MaterialBannerThemeData returns defaults")]
    public void Material2PassingNoMaterialBannerThemeDataReturnsDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        string contentText = "Content";

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(body: new MaterialBanner(
                content: new Text(contentText),
                leading: new Icon(Icons.Umbrella),
                actions: [new TextButton(child: new Text("Action"), onPressed: () => { })]))));

        Material.Material material = GetMaterialFromText(tester, contentText);
        Assert.Equal(new Color(0xffffffff), material.Color);
        Assert.Null(material.SurfaceTintColor);
        Assert.Null(material.ShadowColor);
        Assert.Equal(0.0, material.Elevation);

        RenderParagraph content = GetTextRenderObjectFromDialog(tester, contentText);
        // Default value for ThemeData.typography is Typography.material2014()
        Assert.Equal(
            Typography.Material2014().EnglishLike.BodyMedium!.Merge(Typography.Material2014().Black.BodyMedium),
            content.Text.Style);

        Offset rowTopLeft = tester.GetTopLeft(Find.ByType<Row>());
        Offset materialTopLeft = tester.GetTopLeft(MaterialFinder());
        Offset leadingTopLeft = tester.GetTopLeft(Find.ByIcon(Icons.Umbrella));
        Assert.Equal(2.0, rowTopLeft.Dy - materialTopLeft.Dy); // Default single line top padding.
        Assert.Equal(16.0, rowTopLeft.Dx - materialTopLeft.Dx); // Default single line start padding.
        Assert.Equal(16.0, leadingTopLeft.Dy - materialTopLeft.Dy); // Default leading padding.
        Assert.Equal(16.0, leadingTopLeft.Dx - materialTopLeft.Dx); // Default leading padding.

        Divider divider = tester.Widget<Divider>(Find.ByType<Divider>());
        Assert.Null(divider.Color);
    }

    [Fact(DisplayName =
        "Material2 - Passing no MaterialBannerThemeData returns defaults when presented by ScaffoldMessenger")]
    public void Material2PassingNoMaterialBannerThemeDataReturnsDefaultsWhenPresentedByScaffoldMessenger()
    {
        using FrameworkDartTester tester = CreateTester();
        string contentText = "Content";
        var tapTarget = new ValueKey<string>("tap-target");

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(body: new Builder(builder: context =>
            {
                return new GestureDetector(
                    key: tapTarget,
                    onTap: () =>
                    {
                        ScaffoldMessenger.Of(context).ShowMaterialBanner(new MaterialBanner(
                            content: new Text(contentText),
                            leading: new Icon(Icons.Umbrella),
                            actions: [new TextButton(child: new Text("Action"), onPressed: () => { })]));
                    },
                    behavior: HitTestBehavior.Opaque,
                    child: new SizedBox(height: 100.0, width: 100.0));
            }))));
        tester.Tap(Find.ByKey(tapTarget));
        tester.PumpAndSettle();

        Material.Material material = GetMaterialFromText(tester, contentText);
        Assert.Equal(new Color(0xffffffff), material.Color);
        Assert.Null(material.SurfaceTintColor);
        Assert.Null(material.ShadowColor);
        Assert.Equal(0.0, material.Elevation);

        RenderParagraph content = GetTextRenderObjectFromDialog(tester, contentText);
        // Default value for ThemeData.typography is Typography.material2014()
        Assert.Equal(
            Typography.Material2014().EnglishLike.BodyMedium!.Merge(Typography.Material2014().Black.BodyMedium),
            content.Text.Style);

        Offset rowTopLeft = tester.GetTopLeft(Find.ByType<Row>());
        Offset materialTopLeft = tester.GetTopLeft(MaterialFinder());
        Offset leadingTopLeft = tester.GetTopLeft(Find.ByIcon(Icons.Umbrella));
        Assert.Equal(2.0, rowTopLeft.Dy - materialTopLeft.Dy); // Default single line top padding.
        Assert.Equal(16.0, rowTopLeft.Dx - materialTopLeft.Dx); // Default single line start padding.
        Assert.Equal(16.0, leadingTopLeft.Dy - materialTopLeft.Dy); // Default leading padding.
        Assert.Equal(16.0, leadingTopLeft.Dx - materialTopLeft.Dx); // Default leading padding.

        Divider divider = tester.Widget<Divider>(Find.ByType<Divider>());
        Assert.Null(divider.Color);
    }

    private static MaterialBannerThemeData BannerTheme()
    {
        return new MaterialBannerThemeData(
            BackgroundColor: MaterialColors.Orange,
            SurfaceTintColor: MaterialColors.Yellow,
            ShadowColor: MaterialColors.Red,
            DividerColor: MaterialColors.Green,
            ContentTextStyle: new TextStyle(Color: MaterialColors.Pink),
            Elevation: 4.0,
            Padding: EdgeInsets.All(5),
            LeadingPadding: EdgeInsets.All(6));
    }

    private static Material.Material GetMaterialFromText(FrameworkDartTester tester, string text)
    {
        return tester.Widget<Material.Material>(Find.WidgetWithText<Material.Material>(text).First);
    }

    private static Finder MaterialFinder()
    {
        return Find.Descendant(of: Find.ByType<MaterialBanner>(), matching: Find.ByType<Material.Material>()).First;
    }

    private static RenderParagraph GetTextRenderObjectFromDialog(FrameworkDartTester tester, string text)
    {
        return ((RenderParagraph)tester.Element(TextFinder(text)).RenderObject!);
    }

    private static Finder TextFinder(string text)
    {
        return Find.Descendant(of: Find.ByType<MaterialBanner>(), matching: Find.Text(text));
    }
}
