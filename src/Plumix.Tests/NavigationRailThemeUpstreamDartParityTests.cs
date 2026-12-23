using System.Text.RegularExpressions;
using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.SemanticsMatchers;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/navigation_rail_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class NavigationRailThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "copyWith, ==, hashCode basics")]
    public void CopyWithHashCodeBasics()
    {
        Assert.Equal(new NavigationRailThemeData().CopyWith(), new NavigationRailThemeData());
        Assert.Equal(
            new NavigationRailThemeData().CopyWith().GetHashCode(),
            new NavigationRailThemeData().GetHashCode());
    }

    [Fact(DisplayName =
        "Material3 - Default values are used when no NavigationRail or NavigationRailThemeData properties are "
        + "specified")]
    public void Material3DefaultValuesAreUsedWhenNoNavigationRailOrNavigationRailThemeDataPropertiesAreSpe()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        // Material 3 defaults
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new NavigationRail(selectedIndex: 0, destinations: Destinations()))));

        Assert.Equal(theme.ColorScheme.Surface, RailMaterial(tester).Color);
        Assert.Equal(0.0, RailMaterial(tester).Elevation);
        Assert.Equal(80.0, DestinationSize(tester).Width);
        Assert.Equal(24.0, SelectedIconTheme(tester).Size);
        Assert.Equal(theme.ColorScheme.OnSecondaryContainer, SelectedIconTheme(tester).Color);
        Assert.Null(SelectedIconTheme(tester).Opacity);
        Assert.Equal(24.0, UnselectedIconTheme(tester).Size);
        Assert.Equal(theme.ColorScheme.OnSurfaceVariant, UnselectedIconTheme(tester).Color);
        Assert.Null(UnselectedIconTheme(tester).Opacity);
        Assert.Equal(14.0, SelectedLabelStyle(tester).FontSize);
        Assert.Equal(14.0, UnselectedLabelStyle(tester).FontSize);
        Assert.Equal(Alignment.TopCenter, DestinationsAlign(tester).Alignment);
        Assert.Equal(NavigationRailLabelType.None, LabelType(tester));
        Finds.Widgets(Find.ByType<NavigationIndicator>());
        Assert.Equal(theme.ColorScheme.SecondaryContainer, IndicatorDecoration(tester)?.Color);
        Assert.Equal(new StadiumBorder(), IndicatorDecoration(tester)?.Shape);
        var inkResponse = ((InkResponse)tester.AllWidgets.First(@object => @object is NavigationRailIndicatorInkWell));
        Assert.Equal(new StadiumBorder(), inkResponse.CustomBorder);
    }

    [Fact(DisplayName =
        "Material2 - Default values are used when no NavigationRail or NavigationRailThemeData properties are "
        + "specified")]
    public void Material2DefaultValuesAreUsedWhenNoNavigationRailOrNavigationRailThemeDataPropertiesAreSpe()
    {
        using FrameworkDartTester tester = CreateTester();
        // This test can be removed when `useMaterial3` is deprecated.
        tester.PumpWidget(new MaterialApp(
            theme: (ThemeData.Light with { UseMaterial3 = false }),
            home: new Scaffold(body: new NavigationRail(selectedIndex: 0, destinations: Destinations()))));

        Assert.Equal(new ThemeData().ColorScheme.Surface, RailMaterial(tester).Color);
        Assert.Equal(0.0, RailMaterial(tester).Elevation);
        Assert.Equal(72.0, DestinationSize(tester).Width);
        Assert.Equal(24.0, SelectedIconTheme(tester).Size);
        Assert.Equal(new ThemeData().ColorScheme.Primary, SelectedIconTheme(tester).Color);
        Assert.Equal(1.0, SelectedIconTheme(tester).Opacity);
        Assert.Equal(24.0, UnselectedIconTheme(tester).Size);
        Assert.Equal(new ThemeData().ColorScheme.OnSurface, UnselectedIconTheme(tester).Color);
        Assert.Equal(0.64, UnselectedIconTheme(tester).Opacity);
        Assert.Equal(14.0, SelectedLabelStyle(tester).FontSize);
        Assert.Equal(14.0, UnselectedLabelStyle(tester).FontSize);
        Assert.Equal(Alignment.TopCenter, DestinationsAlign(tester).Alignment);
        Assert.Equal(NavigationRailLabelType.None, LabelType(tester));
        Finds.Nothing(Find.ByType<NavigationIndicator>());
    }

    [Fact(DisplayName = "NavigationRailThemeData values are used when no NavigationRail properties are specified")]
    public void NavigationRailThemeDataValuesAreUsedWhenNoNavigationRailPropertiesAreSpecified()
    {
        using FrameworkDartTester tester = CreateTester();
        var backgroundColor = new Color(0x00000001);
        double elevation = 7.0;
        double selectedIconSize = 25.0;
        double unselectedIconSize = 23.0;
        var selectedIconColor = new Color(0x00000002);
        var unselectedIconColor = new Color(0x00000003);
        double selectedIconOpacity = 0.99;
        double unselectedIconOpacity = 0.98;
        double selectedLabelFontSize = 13.0;
        double unselectedLabelFontSize = 11.0;
        double groupAlignment = 0.0;
        NavigationRailLabelType labelType = NavigationRailLabelType.All;
        bool useIndicator = true;
        var indicatorColor = new Color(0x00000004);
        ShapeBorder indicatorShape = new RoundedRectangleBorder();

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new NavigationRailTheme(
            data: new NavigationRailThemeData(
                BackgroundColor: backgroundColor,
                Elevation: elevation,
                SelectedIconTheme: new IconThemeData(
                    Size: selectedIconSize,
                    Color: selectedIconColor,
                    Opacity: selectedIconOpacity),
                UnselectedIconTheme: new IconThemeData(
                    Size: unselectedIconSize,
                    Color: unselectedIconColor,
                    Opacity: unselectedIconOpacity),
                SelectedLabelTextStyle: new TextStyle(FontSize: selectedLabelFontSize),
                UnselectedLabelTextStyle: new TextStyle(FontSize: unselectedLabelFontSize),
                GroupAlignment: groupAlignment,
                LabelType: labelType,
                UseIndicator: useIndicator,
                IndicatorColor: indicatorColor,
                IndicatorShape: indicatorShape),
            child: new NavigationRail(selectedIndex: 0, destinations: Destinations())))));

        Assert.Equal(backgroundColor, RailMaterial(tester).Color);
        Assert.Equal(elevation, RailMaterial(tester).Elevation);
        Assert.Equal(selectedIconSize, SelectedIconTheme(tester).Size);
        Assert.Equal(selectedIconColor, SelectedIconTheme(tester).Color);
        Assert.Equal(selectedIconOpacity, SelectedIconTheme(tester).Opacity);
        Assert.Equal(unselectedIconSize, UnselectedIconTheme(tester).Size);
        Assert.Equal(unselectedIconColor, UnselectedIconTheme(tester).Color);
        Assert.Equal(unselectedIconOpacity, UnselectedIconTheme(tester).Opacity);
        Assert.Equal(selectedLabelFontSize, SelectedLabelStyle(tester).FontSize);
        Assert.Equal(unselectedLabelFontSize, UnselectedLabelStyle(tester).FontSize);
        Assert.Equal(Alignment.Center, DestinationsAlign(tester).Alignment);
        Assert.Equal(labelType, LabelType(tester));
        Finds.Widgets(Find.ByType<NavigationIndicator>());
        Assert.Equal(indicatorColor, IndicatorDecoration(tester)?.Color);
        Assert.Equal(indicatorShape, IndicatorDecoration(tester)?.Shape);
    }

    [Fact(DisplayName =
        "NavigationRail values take priority over NavigationRailThemeData values when both properties are specified")]
    public void NavigationRailValuesTakePriorityOverNavigationRailThemeDataValuesWhenBothPropertiesAreSpec()
    {
        using FrameworkDartTester tester = CreateTester();
        var backgroundColor = new Color(0x00000001);
        double elevation = 7.0;
        double selectedIconSize = 25.0;
        double unselectedIconSize = 23.0;
        var selectedIconColor = new Color(0x00000002);
        var unselectedIconColor = new Color(0x00000003);
        double selectedIconOpacity = 0.99;
        double unselectedIconOpacity = 0.98;
        double selectedLabelFontSize = 13.0;
        double unselectedLabelFontSize = 11.0;
        double groupAlignment = 0.0;
        NavigationRailLabelType labelType = NavigationRailLabelType.All;
        bool useIndicator = true;
        var indicatorColor = new Color(0x00000004);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new NavigationRailTheme(
            data: new NavigationRailThemeData(
                BackgroundColor: new Color(0x00000099),
                Elevation: 5,
                SelectedIconTheme: new IconThemeData(Size: 31.0, Color: new Color(0x00000098), Opacity: 0.81),
                UnselectedIconTheme: new IconThemeData(Size: 37.0, Color: new Color(0x00000097), Opacity: 0.82),
                SelectedLabelTextStyle: new TextStyle(FontSize: 9.0),
                UnselectedLabelTextStyle: new TextStyle(FontSize: 7.0),
                GroupAlignment: 1.0,
                LabelType: NavigationRailLabelType.Selected,
                UseIndicator: false,
                IndicatorColor: new Color(0x00000096)),
            child: new NavigationRail(
                selectedIndex: 0,
                destinations: Destinations(),
                backgroundColor: backgroundColor,
                elevation: elevation,
                selectedIconTheme: new IconThemeData(
                    Size: selectedIconSize,
                    Color: selectedIconColor,
                    Opacity: selectedIconOpacity),
                unselectedIconTheme: new IconThemeData(
                    Size: unselectedIconSize,
                    Color: unselectedIconColor,
                    Opacity: unselectedIconOpacity),
                selectedLabelTextStyle: new TextStyle(FontSize: selectedLabelFontSize),
                unselectedLabelTextStyle: new TextStyle(FontSize: unselectedLabelFontSize),
                groupAlignment: groupAlignment,
                labelType: labelType,
                useIndicator: useIndicator,
                indicatorColor: indicatorColor)))));

        Assert.Equal(backgroundColor, RailMaterial(tester).Color);
        Assert.Equal(elevation, RailMaterial(tester).Elevation);
        Assert.Equal(selectedIconSize, SelectedIconTheme(tester).Size);
        Assert.Equal(selectedIconColor, SelectedIconTheme(tester).Color);
        Assert.Equal(selectedIconOpacity, SelectedIconTheme(tester).Opacity);
        Assert.Equal(unselectedIconSize, UnselectedIconTheme(tester).Size);
        Assert.Equal(unselectedIconColor, UnselectedIconTheme(tester).Color);
        Assert.Equal(unselectedIconOpacity, UnselectedIconTheme(tester).Opacity);
        Assert.Equal(selectedLabelFontSize, SelectedLabelStyle(tester).FontSize);
        Assert.Equal(unselectedLabelFontSize, UnselectedLabelStyle(tester).FontSize);
        Assert.Equal(Alignment.Center, DestinationsAlign(tester).Alignment);
        Assert.Equal(labelType, LabelType(tester));
        Finds.Widgets(Find.ByType<NavigationIndicator>());
        Assert.Equal(indicatorColor, IndicatorDecoration(tester)?.Color);
    }

    // Regression test for https://github.com/flutter/flutter/issues/118618.
    [Fact(DisplayName = "NavigationRailThemeData lerps correctly with null iconThemes")]
    public void NavigationRailThemeDataLerpsCorrectlyWithNullIconThemes()
    {
        using FrameworkDartTester tester = CreateTester();
        NavigationRailThemeData lerp = NavigationRailThemeData.Lerp(
            new NavigationRailThemeData(),
            new NavigationRailThemeData(),
            0.5)!;

        Assert.Null(lerp.SelectedIconTheme);
        Assert.Null(lerp.UnselectedIconTheme);
    }

    [DebugOnlyFact(DisplayName = "Default debugFillProperties")]
    public void DefaultDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new NavigationRailThemeData().DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(
            node => !node.IsFiltered(DiagnosticLevel.Info)).Select<DiagnosticsNode, string>(
                node => node.ToString()).ToList();

        Assert.Equal(new List<string>(), description);
    }

    [DebugOnlyFact(DisplayName = "Custom debugFillProperties")]
    public void CustomDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new NavigationRailThemeData(
            BackgroundColor: new Color(0x00000099),
            Elevation: 5,
            SelectedIconTheme: new IconThemeData(Color: new Color(0x00000098)),
            UnselectedIconTheme: new IconThemeData(Color: new Color(0x00000097)),
            SelectedLabelTextStyle: new TextStyle(FontSize: 9.0),
            UnselectedLabelTextStyle: new TextStyle(FontSize: 7.0),
            GroupAlignment: 1.0,
            LabelType: NavigationRailLabelType.Selected,
            UseIndicator: true,
            IndicatorColor: new Color(0x00000096),
            IndicatorShape: new CircleBorder()).DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(
            node => !node.IsFiltered(DiagnosticLevel.Info)).Select<DiagnosticsNode, string>(
                node => node.ToString()).ToList();

        Assert.Equal($"backgroundColor: {new Color(0x00000099)}", description[0]);
        Assert.Equal("elevation: 5.0", description[1]);
        Assert.Equal("unselectedLabelTextStyle: TextStyle(inherit: true, size: 7.0)", description[2]);
        Assert.Equal("selectedLabelTextStyle: TextStyle(inherit: true, size: 9.0)", description[3]);

        // Ignore instance address for IconThemeData.
        Assert.True(description[4].Contains("unselectedIconTheme: IconThemeData"));
        Assert.True(description[4].Contains($"(color: {new Color(0x00000097)})"));
        Assert.True(description[5].Contains("selectedIconTheme: IconThemeData"));
        Assert.True(description[5].Contains($"(color: {new Color(0x00000098)})"));

        Assert.Equal("groupAlignment: 1.0", description[6]);
        Assert.Equal("labelType: NavigationRailLabelType.selected", description[7]);
        Assert.Equal("useIndicator: true", description[8]);
        Assert.Equal($"indicatorColor: {new Color(0x00000096)}", description[9]);
        Assert.Equal("indicatorShape: CircleBorder(BorderSide(width: 0.0, style: none))", description[10]);
    }

    private static List<NavigationRailDestination> Destinations()
    {
        return [
            new NavigationRailDestination(
                icon: new Icon(Icons.FavoriteBorder),
                selectedIcon: new Icon(Icons.Favorite),
                label: new Text("Abc")),
            new NavigationRailDestination(
                icon: new Icon(Icons.StarBorder),
                selectedIcon: new Icon(Icons.Star),
                label: new Text("Def"))
        ];
    }

    private static Material.Material RailMaterial(FrameworkDartTester tester)
    {
        // The first material is for the rail, and the rest are for the destinations.
        return tester.FirstWidget<Material.Material>(Find.Descendant(
            of: Find.ByType<NavigationRail>(),
            matching: Find.ByType<Material.Material>()));
    }

    private static ShapeDecoration? IndicatorDecoration(FrameworkDartTester tester)
    {
        return ((ShapeDecoration?)tester.FirstWidget<Ink>(Find.Descendant(
            of: Find.ByType<NavigationIndicator>(),
            matching: Find.ByType<Ink>())).Decoration);
    }

    private static IconThemeData SelectedIconTheme(FrameworkDartTester tester)
    {
        return IconTheme(tester, Icons.Favorite);
    }

    private static IconThemeData UnselectedIconTheme(FrameworkDartTester tester)
    {
        return IconTheme(tester, Icons.StarBorder);
    }

    private static IconThemeData IconTheme(FrameworkDartTester tester, IconData icon)
    {
        // The first IconTheme is the one added by the navigation rail.
        return tester.FirstWidget<IconTheme>(Find.Ancestor(
            of: Find.ByIcon(icon),
            matching: Find.ByType<IconTheme>())).Data;
    }

    private static TextStyle SelectedLabelStyle(FrameworkDartTester tester)
    {
        return tester.Widget<RichText>(Find.Descendant(
            of: Find.Text("Abc"),
            matching: Find.ByType<RichText>())).Text.Style!;
    }

    private static TextStyle UnselectedLabelStyle(FrameworkDartTester tester)
    {
        return tester.Widget<RichText>(Find.Descendant(
            of: Find.Text("Def"),
            matching: Find.ByType<RichText>())).Text.Style!;
    }

    private static Size DestinationSize(FrameworkDartTester tester)
    {
        return tester.GetSize(Find.Ancestor(
            of: Find.ByIcon(Icons.Favorite),
            matching: Find.ByType<Material.Material>()).First);
    }

    private static Align DestinationsAlign(FrameworkDartTester tester)
    {
        // The first Flexible widget is the one within the main Column for the rail
        // content.
        return tester.FirstWidget<Align>(Find.Descendant(
            of: Find.ByType<Flexible>(),
            matching: Find.ByType<Align>()));
    }

    private static NavigationRailLabelType LabelType(FrameworkDartTester tester)
    {
        if (VisibilityAboveLabel("Abc").Evaluate().Count > 0 && VisibilityAboveLabel("Def").Evaluate().Count > 0)
        {
            return LabelVisibility(tester, "Abc") ? NavigationRailLabelType.Selected : NavigationRailLabelType.None;
        }
        else
        {
            return NavigationRailLabelType.All;
        }
    }

    private static Finder VisibilityAboveLabel(string text)
    {
        return Find.Ancestor(of: Find.Text(text), matching: Find.ByType<Visibility>());
    }

    private static bool LabelVisibility(FrameworkDartTester tester, string text)
    {
        Visibility visibilityWidget = tester.Widget<Visibility>(Find.Ancestor(
            of: Find.Text(text),
            matching: Find.ByType<Visibility>()));
        return visibilityWidget.Visible;
    }
}
