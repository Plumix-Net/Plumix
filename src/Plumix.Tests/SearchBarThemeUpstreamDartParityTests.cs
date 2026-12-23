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

// Dart parity source: material_ui/test/search_bar_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class SearchBarThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "SearchBarThemeData copyWith, ==, hashCode basics")]
    public void SearchBarThemeDataCopyWithHashCodeBasics()
    {
        Assert.Equal(new SearchBarThemeData().CopyWith(), new SearchBarThemeData());
        Assert.Equal(new SearchBarThemeData().CopyWith().GetHashCode(), new SearchBarThemeData().GetHashCode());
    }

    [Fact(DisplayName = "SearchBarThemeData lerp special cases")]
    public void SearchBarThemeDataLerpSpecialCases()
    {
        Assert.Null(SearchBarThemeData.Lerp(null, null, 0));
        var data = new SearchBarThemeData();
        Assert.True(ReferenceEquals(SearchBarThemeData.Lerp(data, data, 0.5), data));
    }

    [Fact(DisplayName = "SearchBarThemeData defaults")]
    public void SearchBarThemeDataDefaults()
    {
        var themeData = new SearchBarThemeData();
        Assert.Null(themeData.Elevation);
        Assert.Null(themeData.BackgroundColor);
        Assert.Null(themeData.ShadowColor);
        Assert.Null(themeData.SurfaceTintColor);
        Assert.Null(themeData.OverlayColor);
        Assert.Null(themeData.Side);
        Assert.Null(themeData.Shape);
        Assert.Null(themeData.Padding);
        Assert.Null(themeData.TextStyle);
        Assert.Null(themeData.HintStyle);
        Assert.Null(themeData.Constraints);
        Assert.Null(themeData.TextCapitalization);

        var theme = new SearchBarTheme(data: new SearchBarThemeData(), child: new SizedBox());
        Assert.Null(theme.Data.Elevation);
        Assert.Null(theme.Data.BackgroundColor);
        Assert.Null(theme.Data.ShadowColor);
        Assert.Null(theme.Data.SurfaceTintColor);
        Assert.Null(theme.Data.OverlayColor);
        Assert.Null(theme.Data.Side);
        Assert.Null(theme.Data.Shape);
        Assert.Null(theme.Data.Padding);
        Assert.Null(theme.Data.TextStyle);
        Assert.Null(theme.Data.HintStyle);
        Assert.Null(theme.Data.Constraints);
        Assert.Null(theme.Data.TextCapitalization);
    }

    [DebugOnlyFact(DisplayName = "Default SearchBarThemeData debugFillProperties")]
    public void DefaultSearchBarThemeDataDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new SearchBarThemeData().DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(
            node => !node.IsFiltered(DiagnosticLevel.Info)).Select<DiagnosticsNode, string>(
                node => node.ToString()).ToList();

        Assert.Equal(new List<string>(), description);
    }

    [DebugOnlyFact(DisplayName = "SearchBarThemeData implements debugFillProperties")]
    public void SearchBarThemeDataImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new SearchBarThemeData(
            Elevation: new WidgetStatePropertyAll<double?>(3.0),
            BackgroundColor: new WidgetStatePropertyAll<Color?>(new Color(0xfffffff1)),
            ShadowColor: new WidgetStatePropertyAll<Color?>(new Color(0xfffffff2)),
            SurfaceTintColor: new WidgetStatePropertyAll<Color?>(new Color(0xfffffff3)),
            OverlayColor: new WidgetStatePropertyAll<Color?>(new Color(0xfffffff4)),
            Side: new WidgetStatePropertyAll<BorderSide?>(new BorderSide(width: 2.0, color: new Color(0xfffffff5))),
            Shape: new WidgetStatePropertyAll<OutlinedBorder?>(new StadiumBorder()),
            Padding: new WidgetStatePropertyAll<EdgeInsetsGeometry?>(EdgeInsets.All(16.0)),
            TextStyle: new WidgetStatePropertyAll<TextStyle?>(new TextStyle(FontSize: 24.0)),
            HintStyle: new WidgetStatePropertyAll<TextStyle?>(new TextStyle(FontSize: 16.0)),
            Constraints: new BoxConstraints(MinWidth: 350, MaxWidth: 850),
            TextCapitalization: TextCapitalization.Characters).DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(
            node => !node.IsFiltered(DiagnosticLevel.Info)).Select<DiagnosticsNode, string>(
                node => node.ToString()).ToList();

        Assert.Equal("elevation: WidgetStatePropertyAll(3.0)", description[0]);
        Assert.Equal($"backgroundColor: WidgetStatePropertyAll({new Color(0xfffffff1)})", description[1]);
        Assert.Equal($"shadowColor: WidgetStatePropertyAll({new Color(0xfffffff2)})", description[2]);
        Assert.Equal($"surfaceTintColor: WidgetStatePropertyAll({new Color(0xfffffff3)})", description[3]);
        Assert.Equal($"overlayColor: WidgetStatePropertyAll({new Color(0xfffffff4)})", description[4]);
        Assert.Equal(
            $"side: WidgetStatePropertyAll(BorderSide(color: {new Color(0xfffffff5)}, width: 2.0))",
            description[5]);
        Assert.Equal(
            "shape: WidgetStatePropertyAll(StadiumBorder(BorderSide(width: 0.0, style: none)))",
            description[6]);
        Assert.Equal("padding: WidgetStatePropertyAll(EdgeInsets.all(16.0))", description[7]);
        Assert.Equal("textStyle: WidgetStatePropertyAll(TextStyle(inherit: true, size: 24.0))", description[8]);
        Assert.Equal("hintStyle: WidgetStatePropertyAll(TextStyle(inherit: true, size: 16.0))", description[9]);
        Assert.Equal("constraints: BoxConstraints(350.0<=w<=850.0, 0.0<=h<=Infinity)", description[10]);
        Assert.Equal("textCapitalization: TextCapitalization.characters", description[11]);
    }

    private static readonly double ElevationValue = 5.0;

    private static readonly Color BackgroundColorValue = new Color(0xff000001);

    private static readonly Color ShadowColorValue = new Color(0xff000001);

    private static readonly Color SurfaceTintColorValue = new Color(0xff000001);

    private static readonly Color OverlayColorValue = new Color(0xff000001);

    private static readonly BorderSide SideValue = new BorderSide(color: new Color(0xff000004), width: 2.0);

    private static readonly OutlinedBorder ShapeValue = new RoundedRectangleBorder(
        side: SideValue,
        borderRadius: BorderRadius.All(Radius.Circular(2.0)));

    private static readonly EdgeInsets PaddingValue = EdgeInsets.Symmetric(horizontal: 16.0);

    private static readonly TextStyle TextStyleValue = new TextStyle(Color: new Color(0xff000005), FontSize: 20.0);

    private static readonly TextStyle HintStyleValue = new TextStyle(Color: new Color(0xff000006), FontSize: 18.0);

    private static readonly WidgetStateProperty<double?> Elevation = new WidgetStatePropertyAll<double?>(
        ElevationValue);

    private static readonly WidgetStateProperty<Color?> BackgroundColor = new WidgetStatePropertyAll<Color?>(
        BackgroundColorValue);

    private static readonly WidgetStateProperty<Color?> ShadowColor = new WidgetStatePropertyAll<Color?>(
        ShadowColorValue);

    private static readonly WidgetStateProperty<Color?> SurfaceTintColor = new WidgetStatePropertyAll<Color?>(
        SurfaceTintColorValue);

    private static readonly WidgetStateProperty<Color?> OverlayColor = new WidgetStatePropertyAll<Color?>(
        OverlayColorValue);

    private static readonly WidgetStateProperty<BorderSide?> Side = new WidgetStatePropertyAll<BorderSide?>(SideValue);

    private static readonly WidgetStateProperty<OutlinedBorder?> Shape =
        new WidgetStatePropertyAll<OutlinedBorder?>(ShapeValue);

    private static readonly WidgetStateProperty<EdgeInsetsGeometry?> Padding =
        new WidgetStatePropertyAll<EdgeInsetsGeometry?>(PaddingValue);

    private static readonly WidgetStateProperty<TextStyle?> TextStyle = new WidgetStatePropertyAll<TextStyle?>(
        TextStyleValue);

    private static readonly WidgetStateProperty<TextStyle?> HintStyle = new WidgetStatePropertyAll<TextStyle?>(
        HintStyleValue);

    private static readonly BoxConstraints Constraints = new BoxConstraints(
        MinWidth: 250.0,
        MaxWidth: 300.0,
        MinHeight: 80.0);

    private static readonly TextCapitalization TextCapitalization = TextCapitalization.Words;

    private static readonly SearchBarThemeData SearchBarTheme = new SearchBarThemeData(
        Elevation: Elevation,
        BackgroundColor: BackgroundColor,
        ShadowColor: ShadowColor,
        SurfaceTintColor: SurfaceTintColor,
        OverlayColor: OverlayColor,
        Side: Side,
        Shape: Shape,
        Padding: Padding,
        TextStyle: TextStyle,
        HintStyle: HintStyle,
        Constraints: Constraints,
        TextCapitalization: TextCapitalization);

    private static Widget BuildFrame(
        bool useSearchBarProperties = false,
        SearchBarThemeData? searchBarThemeData = null,
        SearchBarThemeData? overallTheme = null)
    {
        Widget child = new Builder(builder: _ =>
        {
            if (!useSearchBarProperties)
            {
                return new SearchBar(
                    hintText: "hint",
                    leading: new Icon(Icons.Search),
                    trailing: [new Icon(Icons.Menu)]);
            }
            return new SearchBar(
                hintText: "hint",
                leading: new Icon(Icons.Search),
                trailing: [new Icon(Icons.Menu)],
                elevation: Elevation,
                backgroundColor: BackgroundColor,
                shadowColor: ShadowColor,
                surfaceTintColor: SurfaceTintColor,
                overlayColor: OverlayColor,
                side: Side,
                shape: Shape,
                padding: Padding,
                textStyle: TextStyle,
                hintStyle: HintStyle,
                constraints: Constraints,
                textCapitalization: TextCapitalization);
        });
        return new MaterialApp(
            theme: (
                ThemeData.From(
                    colorScheme: ColorScheme.Light()) with { SearchBarTheme =
                        overallTheme ?? new SearchBarThemeData() }),
            home: new Scaffold(body: new Center(child: searchBarThemeData is null
                ? child
                : new SearchBarTheme(data: searchBarThemeData, child: child))));
    }

    private static readonly Finder FindMaterial = Find.Descendant(
        of: Find.ByType<SearchBar>(),
        matching: Find.ByType<Material.Material>());

    private static readonly Finder FindInkWell = Find.Descendant(
        of: Find.ByType<SearchBar>(),
        matching: Find.ByType<InkWell>());

    private static readonly IReadOnlySet<WidgetState> Hovered = new HashSet<WidgetState> { WidgetState.Hovered };

    private static readonly IReadOnlySet<WidgetState> Focused = new HashSet<WidgetState> { WidgetState.Focused };

    private static readonly IReadOnlySet<WidgetState> Pressed = new HashSet<WidgetState> { WidgetState.Pressed };

    private static void CheckSearchBar(FrameworkDartTester tester)
    {
        Material.Material material = tester.Widget<Material.Material>(FindMaterial);
        InkWell inkWell = tester.Widget<InkWell>(FindInkWell);
        Assert.Equal(ElevationValue, material.Elevation);
        Assert.Equal(BackgroundColorValue, material.Color);
        Assert.Equal(ShadowColorValue, material.ShadowColor);
        Assert.Equal(SurfaceTintColorValue, material.SurfaceTintColor);
        Assert.Equal(ShapeValue, material.Shape);
        Assert.Equal(OverlayColor.Resolve(Hovered), inkWell.OverlayColor!.Resolve(Hovered));
        Assert.Equal(OverlayColor.Resolve(Focused), inkWell.OverlayColor!.Resolve(Focused));
        Assert.Equal(OverlayColor.Resolve(Pressed), inkWell.OverlayColor!.Resolve(Pressed));
        Assert.Equal(ShapeValue, inkWell.CustomBorder);

        Assert.Equal(new Size(300.0, 80.0), tester.GetSize(Find.ByType<SearchBar>()));

        Text hintText = tester.Widget<Text>(Find.Text("hint"));
        Assert.Equal(HintStyleValue.Color, hintText.Style?.Color);
        Assert.Equal(HintStyleValue.FontSize, hintText.Style?.FontSize);

        tester.EnterText(Find.ByType<TextField>(), "input");
        EditableText inputText = tester.Widget<EditableText>(Find.Text("input"));
        Assert.Equal(TextStyleValue.Color, inputText.Style.Color);
        Assert.Equal(TextStyleValue.FontSize, inputText.Style.FontSize);
        Assert.Equal(TextCapitalization, inputText.TextCapitalization);

        Rect barRect = tester.GetRect(Find.ByType<SearchBar>());
        Rect leadingRect = tester.GetRect(Find.ByIcon(Icons.Search));
        Rect textFieldRect = tester.GetRect(Find.ByType<TextField>());
        Rect trailingRect = tester.GetRect(Find.ByIcon(Icons.Menu));

        Assert.Equal(leadingRect.Left - 16.0, barRect.Left);
        Assert.Equal(textFieldRect.Left - 16.0, leadingRect.Right);
        Assert.Equal(trailingRect.Left - 16.0, textFieldRect.Right);
        Assert.Equal(barRect.Right - 16.0, trailingRect.Right);
    }

    [Fact(DisplayName = "SearchBar properties overrides defaults")]
    public void SearchBarPropertiesOverridesDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(useSearchBarProperties: true));
        tester.PumpAndSettle(); // allow the animations to finish
        CheckSearchBar(tester);
    }

    [Fact(DisplayName = "SearchBar theme data overrides defaults")]
    public void SearchBarThemeDataOverridesDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(searchBarThemeData: SearchBarTheme));
        tester.PumpAndSettle();
        CheckSearchBar(tester);
    }

    [Fact(DisplayName = "Overall Theme SearchBar theme overrides defaults")]
    public void OverallThemeSearchBarThemeOverridesDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(overallTheme: SearchBarTheme));
        tester.PumpAndSettle();
        CheckSearchBar(tester);
    }

    // Same as the previous tests with empty SearchBarThemeData's instead of null.
    [Fact(DisplayName = "SearchBar properties overrides defaults, empty theme and overall theme")]
    public void SearchBarPropertiesOverridesDefaultsEmptyThemeAndOverallTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(
            useSearchBarProperties: true,
            searchBarThemeData: new SearchBarThemeData(),
            overallTheme: new SearchBarThemeData()));
        tester.PumpAndSettle(); // allow the animations to finish
        CheckSearchBar(tester);
    }

    [Fact(DisplayName = "SearchBar theme overrides defaults and overall theme")]
    public void SearchBarThemeOverridesDefaultsAndOverallTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(searchBarThemeData: SearchBarTheme, overallTheme: new SearchBarThemeData()));
        tester.PumpAndSettle(); // allow the animations to finish
        CheckSearchBar(tester);
    }

    [Fact(DisplayName = "Overall Theme SearchBar theme overrides defaults and null theme")]
    public void OverallThemeSearchBarThemeOverridesDefaultsAndNullTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(overallTheme: SearchBarTheme));
        tester.PumpAndSettle(); // allow the animations to finish
        CheckSearchBar(tester);
    }
}
