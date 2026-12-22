using Plumix.Foundation;
using Plumix.Material;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Members of the Material library that no upstream test covers on their own: copyWith/lerp of the component themes,
// the FAB offset rules, the chip attribute interfaces and the state-dependent input border.
[Collection(SchedulerTestCollection.Name)]
public sealed class MaterialApiCompletenessTests
{
    private sealed class TopStartWithMargin : StandardFabLocation
    {
        public override double GetOffsetX(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
            FabStartOffsetX.GetOffsetX(scaffoldGeometry, adjustment) + 10.0;

        public override double GetOffsetY(ScaffoldPrelayoutGeometry scaffoldGeometry, double adjustment) =>
            FabTopOffsetY.GetOffsetY(scaffoldGeometry, adjustment);

        public override bool IsMini() => FabMiniOffsetAdjustment.IsMini();
    }

    [Theory]
    [InlineData(TextDirection.Ltr, 22.0)]
    [InlineData(TextDirection.Rtl, 342.0)]
    public void StandardFabLocation_CombinesOffsetRules(TextDirection direction, double expectedX)
    {
        var geometry = new ScaffoldPrelayoutGeometry(
            ScaffoldSize: new Size(400, 600),
            ContentTop: 56,
            ContentBottom: 600,
            FloatingActionButtonSize: new Size(56, 56),
            BottomSheetSize: default,
            SnackBarSize: default,
            MinInsets: default,
            MinViewPadding: default,
            TextDirection: direction,
            MaterialBannerSize: default);

        Assert.Equal(new Offset(expectedX, 28.0), new TopStartWithMargin().GetOffset(geometry));
    }

    [Fact]
    public void ComponentThemes_CopyWithKeepsUnsetValues()
    {
        var search = new SearchViewThemeData(Elevation: 3.0, HeaderHeight: 40.0).CopyWith(elevation: 5.0);
        Assert.Equal(new SearchViewThemeData(Elevation: 5.0, HeaderHeight: 40.0), search);

        var switchTheme = new SwitchThemeData(SplashRadius: 3.0).CopyWith(padding: EdgeInsets.All(4.0));
        Assert.Equal(new SwitchThemeData(SplashRadius: 3.0, Padding: EdgeInsets.All(4.0)), switchTheme);

        var timePicker = new TimePickerThemeData(Elevation: 3.0, DayPeriodColor: Colors.Red).CopyWith(elevation: 6.0);
        Assert.Equal(new TimePickerThemeData(Elevation: 6.0, DayPeriodColor: Colors.Red), timePicker);

        var dropdown = new DropdownMenuThemeData(DisabledColor: Colors.Red).CopyWith(textStyle: new TextStyle());
        Assert.Equal(Colors.Red, dropdown.DisabledColor);
        Assert.NotNull(dropdown.TextStyle);
    }

    [Fact]
    public void ButtonThemeData_CopyWithKeepsThePaddingOfTheNewTextTheme()
    {
        ButtonThemeData theme = new ButtonThemeData(Height: 40.0).CopyWith(textTheme: ButtonTextTheme.Primary);

        // The padding was never set, so it follows the text theme.
        Assert.Equal(EdgeInsetsGeometry.Symmetric(horizontal: 24.0), theme.Padding);
        Assert.Equal(40.0, theme.Height);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.Circular(4.0)),
            theme.EffectiveShape);
    }

    [Fact]
    public void BottomAppBarTheme_TakesDataOrSeparateValues()
    {
        var theme = new BottomAppBarTheme(elevation: 2.0, height: 60.0);
        Assert.Equal(new BottomAppBarThemeData(Elevation: 2.0, Height: 60.0), theme.Data);
        Assert.Equal(4.0, theme.CopyWith(elevation: 4.0).Elevation);
        Assert.Equal(60.0, theme.CopyWith(elevation: 4.0).Height);
        Assert.Equal(3.0, BottomAppBarTheme.Lerp(theme, new BottomAppBarTheme(elevation: 4.0), 0.5).Elevation);
        Assert.Throws<ArgumentException>(() =>
            new BottomAppBarTheme(data: new BottomAppBarThemeData(), elevation: 1.0));
    }

    [Fact]
    public void WidgetStateInputBorder_ResolvesByState()
    {
        var error = new UnderlineInputBorder(new BorderSide(Colors.Red));
        var normal = new OutlineInputBorder();
        WidgetStateInputBorder border = WidgetStateInputBorder.ResolveWith(states =>
            states.Contains(WidgetState.Error) ? error : normal);

        Assert.Same(error, border.Resolve(new HashSet<WidgetState> { WidgetState.Error }));
        Assert.Same(normal, border.Resolve(new HashSet<WidgetState>()));
    }

    [Fact]
    public void Chips_ShareTheirAttributeInterfaces()
    {
        Widget[] chips =
        [
            new Chip(new Text("a")),
            new RawChip(new Text("a")),
            new InputChip(new Text("a")),
            new ActionChip(new Text("a")),
            new ChoiceChip(new Text("a"), selected: true),
            new FilterChip(new Text("a"), onSelected: null),
        ];

        Assert.All(chips, chip => Assert.IsAssignableFrom<IChipAttributes>(chip));
        Assert.Equal(4, chips.OfType<IDeletableChipAttributes>().Count());
        Assert.Equal(4, chips.OfType<ISelectableChipAttributes>().Count());
        Assert.Equal(4, chips.OfType<ICheckmarkableChipAttributes>().Count());
        Assert.Equal(5, chips.OfType<IDisabledChipAttributes>().Count());
        Assert.Equal(3, chips.OfType<ITappableChipAttributes>().Count());
    }

    [Fact]
    public void RawChip_DefaultPropertiesAreUsedWhenTheThemeSetsNothing()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            home: new global::Plumix.Material.Material(
                child: new Center(
                    child: new RawChip(
                        label: new Text("a"),
                        defaultProperties: new ChipThemeData(
                            LabelStyle: new TextStyle(FontSize: 31.0),
                            ShowCheckmark: true,
                            Padding: EdgeInsets.All(4.0),
                            Shape: new StadiumBorder()))))));

        var paragraph = tester.RenderObject<RenderParagraph>(Find.Text("a"));
        Assert.Equal(31.0, paragraph.Text.Style?.FontSize);
    }

    [Fact]
    public void ThemeMode_Getters()
    {
        Assert.True(ThemeMode.System.IsSystem);
        Assert.True(ThemeMode.Light.IsLight);
        Assert.True(ThemeMode.Dark.IsDark);
        Assert.False(ThemeMode.Dark.IsLight);
    }

    [Fact]
    public void MenuButtons_StyleFromResolvesSimpleValues()
    {
        ButtonStyle style = MenuItemButton.StyleFrom(foregroundColor: Colors.Red, elevation: 3.0);
        Assert.Equal(Colors.Red, style.ForegroundColor!.Resolve(new HashSet<WidgetState>()));
        Assert.Equal(3.0, style.Elevation!.Resolve(new HashSet<WidgetState>()));
        Assert.Equal(
            Colors.Blue,
            SubmenuButton.StyleFrom(backgroundColor: Colors.Blue).BackgroundColor!
                .Resolve(new HashSet<WidgetState>()));
    }
}
