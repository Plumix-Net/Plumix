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

// Dart parity source: material_ui/test/navigation_bar_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class NavigationBarThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "copyWith, ==, hashCode basics")]
    public void CopyWithHashCodeBasics()
    {
        Assert.Equal(new NavigationBarThemeData().CopyWith(), new NavigationBarThemeData());
        Assert.Equal(
            new NavigationBarThemeData().CopyWith().GetHashCode(),
            new NavigationBarThemeData().GetHashCode());
    }

    [Fact(DisplayName = "NavigationBarThemeData lerp special cases")]
    public void NavigationBarThemeDataLerpSpecialCases()
    {
        Assert.Null(NavigationBarThemeData.Lerp(null, null, 0));
        var data = new NavigationBarThemeData();
        Assert.True(ReferenceEquals(NavigationBarThemeData.Lerp(data, data, 0.5), data));
    }

    [DebugOnlyFact(DisplayName = "Default debugFillProperties")]
    public void DefaultDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new NavigationBarThemeData().DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(
            node => !node.IsFiltered(DiagnosticLevel.Info)).Select<DiagnosticsNode, string>(
                node => node.ToString()).ToList();

        Assert.Equal(new List<string>(), description);
    }

    [DebugOnlyFact(DisplayName = "NavigationBarThemeData implements debugFillProperties")]
    public void NavigationBarThemeDataImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new NavigationBarThemeData(
            Height: 200.0,
            BackgroundColor: new Color(0x00000099),
            Elevation: 20.0,
            ShadowColor: new Color(0x00000098),
            SurfaceTintColor: new Color(0x00000097),
            IndicatorColor: new Color(0x00000096),
            IndicatorShape: new CircleBorder(),
            LabelTextStyle: new WidgetStatePropertyAll<TextStyle?>(new TextStyle(FontSize: 7.0)),
            IconTheme: new WidgetStatePropertyAll<IconThemeData?>(new IconThemeData(Color: new Color(0x00000097))),
            LabelBehavior: NavigationDestinationLabelBehavior.AlwaysHide,
            OverlayColor: new WidgetStatePropertyAll<Color?>(new Color(0x00000095)),
            LabelPadding: EdgeInsets.All(8)).DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(
            node => !node.IsFiltered(DiagnosticLevel.Info)).Select<DiagnosticsNode, string>(
                node => node.ToString()).ToList();

        Assert.Equal(
            [
                "height: 200.0",
                "backgroundColor: Color(alpha: 0.0000, red: 0.0000, green: 0.0000, blue: 0.6000, colorSpace: "
                    + "ColorSpace.sRGB)",
                "elevation: 20.0",
                "shadowColor: Color(alpha: 0.0000, red: 0.0000, green: 0.0000, blue: 0.5961, colorSpace: "
                    + "ColorSpace.sRGB)",
                "surfaceTintColor: Color(alpha: 0.0000, red: 0.0000, green: 0.0000, blue: 0.5922, colorSpace: "
                    + "ColorSpace.sRGB)",
                "indicatorColor: Color(alpha: 0.0000, red: 0.0000, green: 0.0000, blue: 0.5882, colorSpace: "
                    + "ColorSpace.sRGB)",
                "indicatorShape: CircleBorder(BorderSide(width: 0.0, style: none))",
                "labelTextStyle: WidgetStatePropertyAll(TextStyle(inherit: true, size: 7.0))",
                "iconTheme: WidgetStatePropertyAll(IconThemeData#00000(color: Color(alpha: 0.0000, red: "
                    + "0.0000, green: 0.0000, blue: 0.5922, colorSpace: ColorSpace.sRGB)))",
                "labelBehavior: NavigationDestinationLabelBehavior.alwaysHide",
                "overlayColor: WidgetStatePropertyAll(Color(alpha: 0.0000, red: 0.0000, green: 0.0000, blue: "
                    + "0.5843, colorSpace: ColorSpace.sRGB))",
                "labelPadding: EdgeInsets.all(8.0)"
            ],
            description.Select(FrameworkDartTester.IgnoringHashCodes));
    }

    [Fact(DisplayName = "NavigationBarThemeData values are used when no NavigationBar properties are specified")]
    public void NavigationBarThemeDataValuesAreUsedWhenNoNavigationBarPropertiesAreSpecified()
    {
        using FrameworkDartTester tester = CreateTester();
        double height = 200.0;
        var backgroundColor = new Color(0x00000001);
        double elevation = 42.0;
        var indicatorColor = new Color(0x00000002);
        ShapeBorder indicatorShape = new CircleBorder();
        double selectedIconSize = 25.0;
        double unselectedIconSize = 23.0;
        var selectedIconColor = new Color(0x00000003);
        var unselectedIconColor = new Color(0x00000004);
        double selectedIconOpacity = 0.99;
        double unselectedIconOpacity = 0.98;
        double selectedLabelFontSize = 13.0;
        double unselectedLabelFontSize = 11.0;
        NavigationDestinationLabelBehavior labelBehavior = NavigationDestinationLabelBehavior.AlwaysShow;
        EdgeInsetsGeometry labelPadding = EdgeInsets.All(8);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomNavigationBar: new NavigationBarTheme(
            data: new NavigationBarThemeData(
                Height: height,
                BackgroundColor: backgroundColor,
                Elevation: elevation,
                IndicatorColor: indicatorColor,
                IndicatorShape: indicatorShape,
                IconTheme: WidgetStateProperty<IconThemeData?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Selected))
                    {
                        return new IconThemeData(
                            Size: selectedIconSize,
                            Color: selectedIconColor,
                            Opacity: selectedIconOpacity);
                    }
                    return new IconThemeData(
                        Size: unselectedIconSize,
                        Color: unselectedIconColor,
                        Opacity: unselectedIconOpacity);
                }),
                LabelTextStyle: WidgetStateProperty<TextStyle?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Selected))
                    {
                        return new TextStyle(FontSize: selectedLabelFontSize);
                    }
                    return new TextStyle(FontSize: unselectedLabelFontSize);
                }),
                LabelBehavior: labelBehavior,
                LabelPadding: labelPadding),
            child: new NavigationBar(destinations: Destinations())))));

        Assert.Equal(height, BarHeight(tester));
        Assert.Equal(backgroundColor, BarMaterial(tester).Color);
        Assert.Equal(elevation, BarMaterial(tester).Elevation);
        Assert.Equal(indicatorColor, Indicator(tester)?.Color);
        Assert.Equal(indicatorShape, Indicator(tester)?.Shape);
        Assert.Equal(selectedIconSize, SelectedIconTheme(tester).Size);
        Assert.Equal(selectedIconColor, SelectedIconTheme(tester).Color);
        Assert.Equal(selectedIconOpacity, SelectedIconTheme(tester).Opacity);
        Assert.Equal(unselectedIconSize, UnselectedIconTheme(tester).Size);
        Assert.Equal(unselectedIconColor, UnselectedIconTheme(tester).Color);
        Assert.Equal(unselectedIconOpacity, UnselectedIconTheme(tester).Opacity);
        Assert.Equal(selectedLabelFontSize, SelectedLabelStyle(tester).FontSize);
        Assert.Equal(unselectedLabelFontSize, UnselectedLabelStyle(tester).FontSize);
        Assert.Equal(labelBehavior, LabelBehavior(tester));
        Assert.Equal(labelPadding, GetLabelPadding(tester, "Abc"));
        Assert.Equal(labelPadding, GetLabelPadding(tester, "Def"));
    }

    [Fact(DisplayName =
        "NavigationBar values take priority over NavigationBarThemeData values when both properties are specified")]
    public void NavigationBarValuesTakePriorityOverNavigationBarThemeDataValuesWhenBothPropertiesAreSpecif()
    {
        using FrameworkDartTester tester = CreateTester();
        double height = 200.0;
        var backgroundColor = new Color(0x00000001);
        double elevation = 42.0;
        NavigationDestinationLabelBehavior labelBehavior = NavigationDestinationLabelBehavior.AlwaysShow;
        EdgeInsetsGeometry labelPadding = EdgeInsets.Symmetric(horizontal: 16.0);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomNavigationBar: new NavigationBarTheme(
            data: new NavigationBarThemeData(
                Height: 100.0,
                Elevation: 18.0,
                BackgroundColor: new Color(0x00000099),
                LabelBehavior: NavigationDestinationLabelBehavior.AlwaysHide,
                LabelPadding: EdgeInsets.All(8)),
            child: new NavigationBar(
                height: height,
                elevation: elevation,
                backgroundColor: backgroundColor,
                labelBehavior: labelBehavior,
                labelPadding: labelPadding,
                destinations: Destinations())))));

        Assert.Equal(height, BarHeight(tester));
        Assert.Equal(backgroundColor, BarMaterial(tester).Color);
        Assert.Equal(elevation, BarMaterial(tester).Elevation);
        Assert.Equal(labelBehavior, LabelBehavior(tester));
        Assert.Equal(labelPadding, GetLabelPadding(tester, "Abc"));
        Assert.Equal(labelPadding, GetLabelPadding(tester, "Def"));
    }

    [Fact(DisplayName = "Custom label style renders ink ripple properly")]
    public void CustomLabelStyleRendersInkRippleProperly()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildWidget(NavigationDestinationLabelBehavior? labelBehavior = null)
        {
            return new MaterialApp(
                theme: new ThemeData(navigationBarTheme: new NavigationBarThemeData(
                    LabelTextStyle: new WidgetStatePropertyAll<TextStyle?>(new TextStyle(
                    FontSize: 25,
                    Color: new Color(0xff0000ff))))),
                home: new Scaffold(bottomNavigationBar: new Center(child: new NavigationBar(
                    labelBehavior: labelBehavior,
                    destinations: [
                        new NavigationDestination(icon: new SizedBox(), label: "AC"),
                        new NavigationDestination(icon: new SizedBox(), label: "Alarm")
                    ],
                    onDestinationSelected: _ => { }))));
        }

        tester.PumpWidget(BuildWidget());

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<NavigationDestination>().Last));
        tester.PumpAndSettle();

        // golden: matchesGoldenFile('indicator_custom_label_style.png')
    }

    [Fact(DisplayName = "NavigationBar respects NavigationBarTheme.overlayColor in active/pressed/hovered states")]
    public void NavigationBarRespectsNavigationBarThemeOverlayColorInActivePressedHoveredStates()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var hoverColor = new Color(0xff0000ff);
        var focusColor = new Color(0xff00ffff);
        var pressedColor = new Color(0xffff00ff);
        WidgetStateProperty<Color?> overlayColor = WidgetStateProperty<Color?>.ResolveWith(states =>
        {
            if (states.Contains(WidgetState.Hovered))
            {
                return hoverColor;
            }
            if (states.Contains(WidgetState.Focused))
            {
                return focusColor;
            }
            if (states.Contains(WidgetState.Pressed))
            {
                return pressedColor;
            }
            return MaterialColors.Transparent;
        });

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(navigationBarTheme: new NavigationBarThemeData(OverlayColor: overlayColor)),
            home: new Scaffold(bottomNavigationBar: new RepaintBoundary(child: new NavigationBar(
                destinations: [
                    new NavigationDestination(icon: new Icon(Icons.AcUnit), label: "AC"),
                    new NavigationDestination(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
                ],
                onDestinationSelected: _ => { })))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<NavigationIndicator>().Last));
        tester.PumpAndSettle();

        RenderObject inkFeatures = tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);

        // Test hovered state.
        PaintAssert.Paints(inkFeatures, PaintPattern.Paints
                    .Circle(color: hoverColor));

        gesture.Down(tester.GetCenter(Find.ByType<NavigationIndicator>().Last));
        tester.PumpAndSettle();

        // Test pressed state.
        PaintAssert.Paints(inkFeatures, PaintPattern.Paints
                    .Circle()
                    .Circle(color: pressedColor));

        gesture.Up();
        tester.PumpAndSettle();

        // Press tab to focus the navigation bar.
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.PumpAndSettle();

        // Test focused state.
        PaintAssert.Paints(inkFeatures, PaintPattern.Paints
                    .Circle()
                    .Circle(color: focusColor));
    }

    private static List<NavigationDestination> Destinations()
    {
        return [
            new NavigationDestination(
                icon: new Icon(Icons.FavoriteBorder),
                selectedIcon: new Icon(Icons.Favorite),
                label: "Abc"),
            new NavigationDestination(
                icon: new Icon(Icons.StarBorder),
                selectedIcon: new Icon(Icons.Star),
                label: "Def")
        ];
    }

    private static double BarHeight(FrameworkDartTester tester)
    {
        return tester.GetRect(Find.ByType<NavigationBar>()).Height;
    }

    private static Material.Material BarMaterial(FrameworkDartTester tester)
    {
        return tester.FirstWidget<Material.Material>(Find.Descendant(
            of: Find.ByType<NavigationBar>(),
            matching: Find.ByType<Material.Material>()));
    }

    private static ShapeDecoration? Indicator(FrameworkDartTester tester)
    {
        return ((ShapeDecoration?)tester.FirstWidget<Ink>(Find.Descendant(
            of: Find.ByType<FadeTransition>(),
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

    private static NavigationDestinationLabelBehavior LabelBehavior(FrameworkDartTester tester)
    {
        if (OpacityAboveLabel("Abc").Evaluate().Count > 0 && OpacityAboveLabel("Def").Evaluate().Count > 0)
        {
            return LabelOpacity(tester, "Abc") == 1
                ? NavigationDestinationLabelBehavior.OnlyShowSelected
                : NavigationDestinationLabelBehavior.AlwaysHide;
        }
        else
        {
            return NavigationDestinationLabelBehavior.AlwaysShow;
        }
    }

    private static Finder OpacityAboveLabel(string text)
    {
        return Find.Ancestor(of: Find.Text(text), matching: Find.ByType<Opacity>());
    }

    private static double LabelOpacity(FrameworkDartTester tester, string text)
    {
        Opacity opacityWidget = tester.Widget<Opacity>(Find.Ancestor(
            of: Find.Text(text),
            matching: Find.ByType<Opacity>()));
        return opacityWidget.Value;
    }

    private static EdgeInsetsGeometry GetLabelPadding(FrameworkDartTester tester, string text)
    {
        return tester.Widget<Padding>(Find.Ancestor(
            of: Find.Text(text),
            matching: Find.ByType<Padding>()).First).Insets;
    }
}
