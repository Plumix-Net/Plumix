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

// Dart parity source: material_ui/test/carousel_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class CarouselThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "CarouselViewThemeData copyWith, ==, hashCode basics")]
    public void CarouselViewThemeDataCopyWithHashCodeBasics()
    {
        Assert.Equal(new CarouselViewThemeData().CopyWith(), new CarouselViewThemeData());
        Assert.Equal(new CarouselViewThemeData().CopyWith().GetHashCode(), new CarouselViewThemeData().GetHashCode());
    }

    [Fact(DisplayName = "CarouselViewThemeData null fields by default")]
    public void CarouselViewThemeDataNullFieldsByDefault()
    {
        var carouselViewTheme = new CarouselViewThemeData();
        Assert.Null(carouselViewTheme.BackgroundColor);
        Assert.Null(carouselViewTheme.Elevation);
        Assert.Null(carouselViewTheme.OverlayColor);
        Assert.Null(carouselViewTheme.Padding);
        Assert.Null(carouselViewTheme.Shape);
        Assert.Null(carouselViewTheme.ItemClipBehavior);
    }

    [DebugOnlyFact(DisplayName = "Default CarouselViewThemeData debugFillProperties")]
    public void DefaultCarouselViewThemeDataDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new CarouselViewThemeData().DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(
            node => !node.IsFiltered(DiagnosticLevel.Info)).Select<DiagnosticsNode, string>(
                node => node.ToString()).ToList();

        Assert.Equal(new List<string>(), description);
    }

    [DebugOnlyFact(DisplayName = "CarouselViewThemeData implements debugFillProperties")]
    public void CarouselViewThemeDataImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new CarouselViewThemeData(
            BackgroundColor: new Color(0xFFFFFFFF),
            Elevation: 5.0,
            Padding: EdgeInsets.Zero,
            Shape: new RoundedRectangleBorder(),
            OverlayColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Red),
            ItemClipBehavior: Clip.HardEdge).DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(
            node => !node.IsFiltered(DiagnosticLevel.Info)).Select<DiagnosticsNode, string>(
                node => node.ToString()).ToList();

        Assert.Equal(
            new List<string> {
                $"backgroundColor: {new Color(0xffffffff)}",
                "elevation: 5.0",
                "shape: RoundedRectangleBorder(BorderSide(width: 0.0, style: none), BorderRadius.zero)",
                $"overlayColor: WidgetStatePropertyAll({MaterialColors.Red})",
                "padding: EdgeInsets.zero",
                "itemClipBehavior: hardEdge"
             },
            description);
    }

    [Fact(DisplayName = "Uses value from CarouselViewThemeData")]
    public void UsesValueFromCarouselViewThemeData()
    {
        using FrameworkDartTester tester = CreateTester();
        CarouselViewThemeData carouselViewTheme = CarouselViewThemeData();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(carouselViewTheme: carouselViewTheme),
            home: new Scaffold(body: new Center(child: new CarouselView(
                itemExtent: 100,
                children: [new SizedBox(width: 100, height: 100)])))));
        Finds.OneWidget(Find.ByType<CarouselView>());

        Finder padding = Find.Descendant(
            of: Find.ByType<CarouselView>(),
            matching: Find.ByWidgetPredicate(widget => widget is Padding { Child: Material.Material }));

        Finds.OneWidget(padding);
        Padding paddingWidget = tester.Widget<Padding>(padding);
        var material = ((Material.Material)paddingWidget.Child!);

        InkWell inkWell = tester.Widget<InkWell>(Find.Descendant(
            of: Find.ByType<CarouselView>(),
            matching: Find.ByType<InkWell>()));

        Assert.Equal<EdgeInsetsGeometry?>(carouselViewTheme.Padding, paddingWidget.Insets);
        Assert.Equal(carouselViewTheme.BackgroundColor, material.Color);
        Assert.Equal(carouselViewTheme.Elevation, material.Elevation);
        Assert.Equal(carouselViewTheme.Shape, material.Shape);
        Assert.Null(material.BorderRadius);
        Assert.Equal(carouselViewTheme.OverlayColor, inkWell.OverlayColor);
        Assert.Equal(carouselViewTheme.ItemClipBehavior, material.ClipBehavior);
    }

    [Fact(DisplayName = "Widgets properties override theme")]
    public void WidgetsPropertiesOverrideTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        CarouselViewThemeData carouselViewTheme = CarouselViewThemeData();
        var backgroundColor = new Color(0xFFFF0000);
        double elevation = 10.0;
        var padding = EdgeInsets.All(15.0);
        OutlinedBorder shape = new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(10)));
        WidgetStateProperty<Color?> overlayColor = new WidgetStatePropertyAll<Color?>(MaterialColors.Green);
        Clip itemClipBehavior = Clip.HardEdge;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(carouselViewTheme: carouselViewTheme),
            home: new Scaffold(body: new Center(child: new CarouselView(
                backgroundColor: backgroundColor,
                elevation: elevation,
                padding: padding,
                shape: shape,
                overlayColor: overlayColor,
                itemExtent: 100,
                itemClipBehavior: itemClipBehavior,
                children: [new SizedBox(width: 100, height: 100)])))));
        Finds.OneWidget(Find.ByType<CarouselView>());

        Finder paddingFinder = Find.Descendant(
            of: Find.ByType<CarouselView>(),
            matching: Find.ByWidgetPredicate(widget => widget is Padding { Child: Material.Material }));

        Finds.OneWidget(paddingFinder);
        Padding paddingWidget = tester.Widget<Padding>(paddingFinder);
        var material = ((Material.Material)paddingWidget.Child!);

        InkWell inkWell = tester.Widget<InkWell>(Find.Descendant(
            of: Find.ByType<CarouselView>(),
            matching: Find.ByType<InkWell>()));

        Assert.Equal(padding, paddingWidget.Insets);
        Assert.Equal(backgroundColor, material.Color);
        Assert.Equal(elevation, material.Elevation);
        Assert.Equal(shape, material.Shape);
        Assert.Equal(overlayColor, inkWell.OverlayColor);
        Assert.Equal(Clip.HardEdge, material.ClipBehavior);
    }

    [Fact(DisplayName = "CarouselViewTheme can override Theme.carouselViewTheme")]
    public void CarouselViewThemeCanOverrideThemeCarouselViewTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var globalBackgroundColor = new Color(0xfffffff1);
        var globalOverlayColor = new Color(0xff000000);
        double globalElevation = 5.0;
        var globalPadding = EdgeInsets.All(10.0);
        OutlinedBorder globalShape = new RoundedRectangleBorder();
        Clip globalItemClipBehavior = Clip.HardEdge;

        var localBackgroundColor = new Color(0xffff0000);
        var localOverlayColor = new Color(0xffffffff);
        double localElevation = 10.0;
        var localPadding = EdgeInsets.All(15.0);
        OutlinedBorder localShape = new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(10)));
        Clip localItemClipBehavior = Clip.AntiAlias;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(carouselViewTheme: new CarouselViewThemeData(
                BackgroundColor: globalBackgroundColor,
                OverlayColor: new WidgetStatePropertyAll<Color?>(globalOverlayColor),
                Elevation: globalElevation,
                Padding: globalPadding,
                Shape: globalShape,
                ItemClipBehavior: globalItemClipBehavior)),
            home: new Scaffold(body: new Center(child: new CarouselViewTheme(
                data: new CarouselViewThemeData(
                    BackgroundColor: localBackgroundColor,
                    OverlayColor: new WidgetStatePropertyAll<Color?>(localOverlayColor),
                    Elevation: localElevation,
                    Padding: localPadding,
                    Shape: localShape,
                    ItemClipBehavior: localItemClipBehavior),
                child: new CarouselView(itemExtent: 100, children: [new SizedBox(width: 100, height: 100)]))))));

        Finder padding = Find.Descendant(
            of: Find.ByType<CarouselView>(),
            matching: Find.ByWidgetPredicate(widget => widget is Padding { Child: Material.Material }));

        Finds.OneWidget(padding);
        Padding paddingWidget = tester.Widget<Padding>(padding);
        var material = ((Material.Material)paddingWidget.Child!);

        InkWell inkWell = tester.Widget<InkWell>(Find.Descendant(
            of: Find.ByType<CarouselView>(),
            matching: Find.ByType<InkWell>()));

        Assert.Equal(localPadding, paddingWidget.Insets);
        Assert.Equal(localBackgroundColor, material.Color);
        Assert.Equal(localElevation, material.Elevation);
        Assert.Equal(localShape, material.Shape);
        Assert.Equal(localOverlayColor, inkWell.OverlayColor?.Resolve(new HashSet<WidgetState>()));
        Assert.Equal(localItemClipBehavior, material.ClipBehavior);
    }

    private static CarouselViewThemeData CarouselViewThemeData()
    {
        var backgroundColor = new Color(0xFF0000FF);
        double elevation = 5.0;
        var padding = EdgeInsets.All(10.0);
        OutlinedBorder shape = new RoundedRectangleBorder();
        WidgetStateProperty<Color?> overlayColor = new WidgetStatePropertyAll<Color?>(MaterialColors.Red);
        Clip itemClipBehavior = Clip.HardEdge;

        return new CarouselViewThemeData(
            BackgroundColor: backgroundColor,
            Elevation: elevation,
            Padding: padding,
            Shape: shape,
            OverlayColor: overlayColor,
            ItemClipBehavior: itemClipBehavior);
    }
}
