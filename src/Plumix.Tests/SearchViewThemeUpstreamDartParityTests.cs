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

// Dart parity source: material_ui/test/search_view_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class SearchViewThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "SearchViewThemeData copyWith, ==, hashCode basics")]
    public void SearchViewThemeDataCopyWithHashCodeBasics()
    {
        Assert.Equal(new SearchViewThemeData().CopyWith(), new SearchViewThemeData());
        Assert.Equal(new SearchViewThemeData().CopyWith().GetHashCode(), new SearchViewThemeData().GetHashCode());
    }

    [Fact(DisplayName = "SearchViewThemeData lerp special cases")]
    public void SearchViewThemeDataLerpSpecialCases()
    {
        Assert.Null(SearchViewThemeData.Lerp(null, null, 0));
        var data = new SearchViewThemeData();
        Assert.True(ReferenceEquals(SearchViewThemeData.Lerp(data, data, 0.5), data));
    }

    [Fact(DisplayName = "SearchViewThemeData defaults")]
    public void SearchViewThemeDataDefaults()
    {
        var themeData = new SearchViewThemeData();
        Assert.Null(themeData.BackgroundColor);
        Assert.Null(themeData.Elevation);
        Assert.Null(themeData.SurfaceTintColor);
        Assert.Null(themeData.Constraints);
        Assert.Null(themeData.Side);
        Assert.Null(themeData.Shape);
        Assert.Null(themeData.HeaderHeight);
        Assert.Null(themeData.HeaderTextStyle);
        Assert.Null(themeData.HeaderHintStyle);
        Assert.Null(themeData.Padding);
        Assert.Null(themeData.BarPadding);
        Assert.Null(themeData.ShrinkWrap);
        Assert.Null(themeData.DividerColor);

        var theme = new SearchViewTheme(data: new SearchViewThemeData(), child: new SizedBox());
        Assert.Null(theme.Data.BackgroundColor);
        Assert.Null(theme.Data.Elevation);
        Assert.Null(theme.Data.SurfaceTintColor);
        Assert.Null(theme.Data.Constraints);
        Assert.Null(theme.Data.Side);
        Assert.Null(theme.Data.Shape);
        Assert.Null(theme.Data.HeaderHeight);
        Assert.Null(theme.Data.HeaderTextStyle);
        Assert.Null(theme.Data.HeaderHintStyle);
        Assert.Null(themeData.Padding);
        Assert.Null(themeData.BarPadding);
        Assert.Null(themeData.ShrinkWrap);
        Assert.Null(theme.Data.DividerColor);
    }

    [DebugOnlyFact(DisplayName = "Default SearchViewThemeData debugFillProperties")]
    public void DefaultSearchViewThemeDataDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new SearchViewThemeData().DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(
            node => !node.IsFiltered(DiagnosticLevel.Info)).Select<DiagnosticsNode, string>(
                node => node.ToString()).ToList();

        Assert.Equal(new List<string>(), description);
    }

    [DebugOnlyFact(DisplayName = "SearchViewThemeData implements debugFillProperties")]
    public void SearchViewThemeDataImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new SearchViewThemeData(
            BackgroundColor: new Color(0xfffffff1),
            Elevation: 3.5,
            SurfaceTintColor: new Color(0xfffffff3),
            Side: new BorderSide(width: 2.5, color: new Color(0xfffffff5)),
            Shape: new RoundedRectangleBorder(),
            HeaderHeight: 35.5,
            HeaderTextStyle: new TextStyle(FontSize: 24.0),
            HeaderHintStyle: new TextStyle(FontSize: 16.0),
            Constraints: new BoxConstraints(MinWidth: 350, MinHeight: 240),
            Padding: EdgeInsets.Only(bottom: 32.0),
            BarPadding: EdgeInsets.Zero,
            ShrinkWrap: true).DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(
            node => !node.IsFiltered(DiagnosticLevel.Info)).Select<DiagnosticsNode, string>(
                node => node.ToString()).ToList();

        Assert.Equal($"backgroundColor: {new Color(0xfffffff1)}", description[0]);
        Assert.Equal("elevation: 3.5", description[1]);
        Assert.Equal($"surfaceTintColor: {new Color(0xfffffff3)}", description[2]);
        Assert.Equal($"side: BorderSide(color: {new Color(0xfffffff5)}, width: 2.5)", description[3]);
        Assert.Equal(
            "shape: RoundedRectangleBorder(BorderSide(width: 0.0, style: none), BorderRadius.zero)",
            description[4]);
        Assert.Equal("headerHeight: 35.5", description[5]);
        Assert.Equal("headerTextStyle: TextStyle(inherit: true, size: 24.0)", description[6]);
        Assert.Equal("headerHintStyle: TextStyle(inherit: true, size: 16.0)", description[7]);
        Assert.Equal("constraints: BoxConstraints(350.0<=w<=Infinity, 240.0<=h<=Infinity)", description[8]);
        Assert.Equal("padding: EdgeInsets(0.0, 0.0, 0.0, 32.0)", description[9]);
        Assert.Equal("barPadding: EdgeInsets.zero", description[10]);
        Assert.Equal("shrinkWrap: true", description[11]);
    }

    private static readonly Color BackgroundColor = new Color(0xff000001);

    private static readonly double Elevation = 5.0;

    private static readonly Color SurfaceTintColor = new Color(0xff000002);

    private static readonly BorderSide Side = new BorderSide(color: new Color(0xff000003), width: 2.0);

    private static readonly OutlinedBorder Shape = new RoundedRectangleBorder(
        side: Side,
        borderRadius: BorderRadius.All(Radius.Circular(20.0)));

    private static readonly double HeaderHeight = 45.0;

    private static readonly TextStyle HeaderTextStyle = new TextStyle(Color: new Color(0xff000004), FontSize: 20.0);

    private static readonly TextStyle HeaderHintStyle = new TextStyle(Color: new Color(0xff000005), FontSize: 18.0);

    private static readonly BoxConstraints Constraints = new BoxConstraints(
        MinWidth: 250.0,
        MaxWidth: 300.0,
        MinHeight: 450.0);

    private static readonly SearchViewThemeData SearchViewTheme = new SearchViewThemeData(
        BackgroundColor: BackgroundColor,
        Elevation: Elevation,
        SurfaceTintColor: SurfaceTintColor,
        Side: Side,
        Shape: Shape,
        HeaderHeight: HeaderHeight,
        HeaderTextStyle: HeaderTextStyle,
        HeaderHintStyle: HeaderHintStyle,
        Constraints: Constraints);

    private static Widget BuildFrame(
        bool useSearchViewProperties = false,
        SearchViewThemeData? searchViewThemeData = null,
        SearchViewThemeData? overallTheme = null)
    {
        Widget child = new Builder(builder: _ =>
        {
            if (!useSearchViewProperties)
            {
                return new SearchAnchor(
                    viewHintText: "hint text",
                    builder: (_, _) =>
                    {
                        return new Icon(Icons.Search);
                    },
                    suggestionsBuilder: (_, _) =>
                    {
                        return new([]);
                    },
                    isFullScreen: false);
            }
            return new SearchAnchor(
                viewHintText: "hint text",
                builder: (_, _) =>
                {
                    return new Icon(Icons.Search);
                },
                suggestionsBuilder: (_, _) =>
                {
                    return new([]);
                },
                isFullScreen: false,
                viewElevation: Elevation,
                viewBackgroundColor: BackgroundColor,
                viewSurfaceTintColor: SurfaceTintColor,
                viewSide: Side,
                viewShape: Shape,
                headerHeight: HeaderHeight,
                headerTextStyle: HeaderTextStyle,
                headerHintStyle: HeaderHintStyle,
                viewConstraints: Constraints);
        });
        return new MaterialApp(
            theme: (
                ThemeData.From(
                    colorScheme: ColorScheme.Light()) with { SearchViewTheme =
                        overallTheme ?? new SearchViewThemeData() }),
            home: new Scaffold(body: new Center(child: searchViewThemeData is null
                ? child
                : new SearchViewTheme(data: searchViewThemeData, child: child))));
    }

    private static Finder FindViewContent()
    {
        return Find.ByWidgetPredicate(widget =>
        {
            return widget is ViewContent;
        });
    }

    private static Material.Material GetSearchViewMaterial(FrameworkDartTester tester)
    {
        return tester.Widget<Material.Material>(Find.Descendant(
            of: FindViewContent(),
            matching: Find.ByType<Material.Material>()).First);
    }

    private static void CheckSearchView(FrameworkDartTester tester)
    {
        Material.Material material = GetSearchViewMaterial(tester);
        Assert.Equal(Elevation, material.Elevation);
        Assert.Equal(BackgroundColor, material.Color);
        Assert.Equal(SurfaceTintColor, material.SurfaceTintColor);
        Assert.Equal(Shape, material.Shape);

        Size size = tester.GetSize(Find.Descendant(
            of: FindViewContent(),
            matching: Find.ByType<ConstrainedBox>()).First);
        Assert.Equal(250.0, size.Width);
        Assert.Equal(450.0, size.Height);

        Text hintText = tester.Widget<Text>(Find.Text("hint text"));
        Assert.Equal(HeaderHintStyle.Color, hintText.Style?.Color);
        Assert.Equal(HeaderHintStyle.FontSize, hintText.Style?.FontSize);

        RenderBox box = tester.RenderObject<RenderBox>(Find.Descendant(
            of: FindViewContent(),
            matching: Find.ByType<SearchBar>()));
        Assert.Equal(HeaderHeight, box.Size.Height);
        tester.EnterText(Find.ByType<TextField>(), "input");
        EditableText inputText = tester.Widget<EditableText>(Find.Text("input"));
        Assert.Equal(HeaderTextStyle.Color, inputText.Style.Color);
        Assert.Equal(HeaderTextStyle.FontSize, inputText.Style.FontSize);
    }

    [Fact(DisplayName = "SearchView properties overrides defaults")]
    public void SearchViewPropertiesOverridesDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(useSearchViewProperties: true));
        tester.Tap(Find.ByIcon(Icons.Search));
        tester.PumpAndSettle(); // allow the animations to finish
        CheckSearchView(tester);
    }

    [Fact(DisplayName = "SearchView theme data overrides defaults")]
    public void SearchViewThemeDataOverridesDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(searchViewThemeData: SearchViewTheme));
        tester.Tap(Find.ByIcon(Icons.Search));
        tester.PumpAndSettle();
        CheckSearchView(tester);
    }

    [Fact(DisplayName = "Overall Theme SearchView theme overrides defaults")]
    public void OverallThemeSearchViewThemeOverridesDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(overallTheme: SearchViewTheme));
        tester.Tap(Find.ByIcon(Icons.Search));
        tester.PumpAndSettle();
        CheckSearchView(tester);
    }

    // Same as the previous tests with empty SearchViewThemeData's instead of null.
    [Fact(DisplayName = "SearchView properties overrides defaults, empty theme and overall theme")]
    public void SearchViewPropertiesOverridesDefaultsEmptyThemeAndOverallTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(
            useSearchViewProperties: true,
            searchViewThemeData: new SearchViewThemeData(),
            overallTheme: new SearchViewThemeData()));
        tester.Tap(Find.ByIcon(Icons.Search));
        tester.PumpAndSettle(); // allow the animations to finish
        CheckSearchView(tester);
    }

    [Fact(DisplayName = "SearchView theme overrides defaults and overall theme")]
    public void SearchViewThemeOverridesDefaultsAndOverallTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(searchViewThemeData: SearchViewTheme, overallTheme: new SearchViewThemeData()));
        tester.Tap(Find.ByIcon(Icons.Search));
        tester.PumpAndSettle(); // allow the animations to finish
        CheckSearchView(tester);
    }

    [Fact(DisplayName = "Overall Theme SearchView theme overrides defaults and null theme")]
    public void OverallThemeSearchViewThemeOverridesDefaultsAndNullTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(overallTheme: SearchViewTheme));
        tester.Tap(Find.ByIcon(Icons.Search));
        tester.PumpAndSettle(); // allow the animations to finish
        CheckSearchView(tester);
    }
}
