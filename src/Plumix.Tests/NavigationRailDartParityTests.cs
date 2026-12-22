using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.NavigationTestHelpers;
using static Plumix.Tests.PageTransitionTestHelpers;
using static Plumix.Tests.SemanticsMatchers;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/navigation_rail_test.dart (material_ui 1.11.1). The Material 2 group's
// repeats of the Material 3 scenarios are theory rows.

[Collection(SchedulerTestCollection.Name)]
public sealed class NavigationRailDartParityTests
{
    private static readonly Color HoverColor = new(0x0a6750a4);
    private static readonly Color IndicatorColor = new(0xffe8def8);

    private static readonly (string Label, IconData Icon)[] ShownIcons =
    [
        ("Abc", Icons.Favorite),
        ("Def", Icons.BookmarkBorder),
        ("Ghi", Icons.StarBorder),
        ("Jkl", Icons.Hotel),
    ];

    private static NavigationRailDestination Abc(string label = "Abc", EdgeInsetsGeometry? padding = null) => new(
        icon: new Icon(Icons.FavoriteBorder),
        selectedIcon: new Icon(Icons.Favorite),
        label: new Text(label),
        padding: padding);

    private static NavigationRailDestination Def(
        string label = "Def",
        EdgeInsetsGeometry? padding = null,
        bool disabled = false) => new(
        icon: new Icon(Icons.BookmarkBorder),
        selectedIcon: new Icon(Icons.Bookmark),
        label: new Text(label),
        padding: padding,
        disabled: disabled);

    private static NavigationRailDestination Ghi(string label = "Ghi", EdgeInsetsGeometry? padding = null) => new(
        icon: new Icon(Icons.StarBorder),
        selectedIcon: new Icon(Icons.Star),
        label: new Text(label),
        padding: padding);

    private static NavigationRailDestination[] Destinations() =>
    [
        Abc(),
        Def(),
        Ghi(),
        new NavigationRailDestination(
            icon: new Icon(Icons.Hotel),
            selectedIcon: new Icon(Icons.Home),
            label: new Text("Jkl")),
    ];

    private static void PumpNavigationRail(
        FrameworkDartTester tester,
        NavigationRail navigationRail,
        double textScaleFactor = 1.0,
        bool useMaterial3 = true,
        NavigationRailThemeData? navigationRailTheme = null) => tester.PumpWidget(new MaterialApp(
        theme: new ThemeData(useMaterial3: useMaterial3, navigationRailTheme: navigationRailTheme),
        home: MediaQuery.WithClampedTextScaling(
            minScaleFactor: textScaleFactor,
            maxScaleFactor: textScaleFactor,
            child: RailScaffold(navigationRail))));

    private static Scaffold RailScaffold(Widget rail, TextDirection? textDirection = null) => new(body: new Row(
        textDirection: textDirection,
        children: [rail, new Expanded(child: new Text("body"))]));

    private static Widget BuildWidget(Widget child, bool useMaterial3 = true, bool isRtl = false) => new MaterialApp(
        theme: new ThemeData(useMaterial3: useMaterial3),
        home: new Directionality(isRtl ? TextDirection.Rtl : TextDirection.Ltr, RailScaffold(child)));

    /// <summary>Pumps a rail built from state <c>setState</c> changes.</summary>
    private static StateSetter PumpStateful(
        FrameworkDartTester tester,
        Func<Widget> rail,
        bool useMaterial3 = true,
        TextDirection textDirection = TextDirection.Ltr)
    {
        StateSetter stateSetter = null!;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: useMaterial3),
            home: new StatefulBuilder((_, setState) =>
            {
                stateSetter = setState;
                return new Directionality(textDirection, RailScaffold(rail(), textDirection));
            })));
        return stateSetter;
    }

    private static Finder IconText(IconData icon) =>
        Find.Descendant(of: Find.ByIcon(icon), matching: Find.ByType<RichText>()).First;

    private static Finder LabelText(string text) =>
        Find.Descendant(of: Find.Text(text), matching: Find.ByType<RichText>()).First;

    private static double RailWidth(FrameworkDartTester tester) =>
        tester.GetSize(Find.ByType<NavigationRail>()).Width;

    private static double LabelOpacity(FrameworkDartTester tester, string text)
    {
        Visibility[] visibility = [.. tester.WidgetList<Visibility>(
            Find.Ancestor(of: Find.Text(text), matching: Find.ByType<Visibility>()))];
        return visibility.Length > 0
            ? Assert.Single(visibility).Visible ? 1.0 : 0.0
            : tester.Widget<FadeTransition>(
                Find.Ancestor(of: Find.Text(text), matching: Find.ByType<FadeTransition>()).First).Opacity.Value;
    }

    private static Material.Material RailMaterial(FrameworkDartTester tester) =>
        tester.FirstWidget<Material.Material>(Find.Descendant(
            of: Find.ByType<NavigationRail>(),
            matching: Find.ByType<Material.Material>()));

    private static void ExpectOffset(double dx, double dy, Offset actual)
    {
        Assert.Equal(dx, actual.Dx, 1e-9);
        Assert.Equal(dy, actual.Dy, 1e-9);
    }

    /// <summary>The icon is centered in a <paramref name="width"/> x <paramref name="height"/> box.</summary>
    private static void ExpectIcon(FrameworkDartTester tester, IconData icon, double width, double y, double height)
    {
        Size size = tester.GetSize(IconText(icon));
        ExpectOffset(
            (width - size.Width) / 2.0,
            y + ((height - size.Height) / 2.0),
            tester.GetTopLeft(IconText(icon)));
    }

    private static void ExpectLabel(FrameworkDartTester tester, string label, double width, double y) => ExpectOffset(
        (width - tester.GetSize(LabelText(label)).Width) / 2.0,
        y,
        tester.GetTopLeft(LabelText(label)));

    [Fact]
    public void CustomSelectedAndUnselectedTextStylesAreHonored()
    {
        using var tester = new FrameworkDartTester();
        var selected = new TextStyle(FontWeight: FontWeight.W300, FontSize: 17.0);
        var unselected = new TextStyle(FontWeight: FontWeight.W800, FontSize: 11.0);
        PumpNavigationRail(tester, new NavigationRail(
            selectedIndex: 0,
            destinations: Destinations(),
            labelType: NavigationRailLabelType.All,
            selectedLabelTextStyle: selected,
            unselectedLabelTextStyle: unselected));
        Assert.Equal(selected.FontSize, LabelStyle(tester, "Abc").FontSize);
        Assert.Equal(selected.FontWeight, LabelStyle(tester, "Abc").FontWeight);
        Assert.Equal(unselected.FontSize, LabelStyle(tester, "Def").FontSize);
        Assert.Equal(unselected.FontWeight, LabelStyle(tester, "Def").FontWeight);
    }

    [Fact]
    public void CustomSelectedAndUnselectedIconThemesAreHonored()
    {
        using var tester = new FrameworkDartTester();
        var selected = new IconThemeData(Size: 36, Color: new Color(0x00000001));
        var unselected = new IconThemeData(Size: 18, Color: new Color(0x00000002));
        PumpNavigationRail(tester, new NavigationRail(
            selectedIndex: 0,
            destinations: Destinations(),
            labelType: NavigationRailLabelType.All,
            selectedIconTheme: selected,
            unselectedIconTheme: unselected));

        void Check(IconData icon, IconThemeData theme)
        {
            TextStyle style = ((TextSpan)tester.Widget<RichText>(IconText(icon)).Text).Style!;
            Assert.Equal(theme.Color, style.Color);
            Assert.Equal(theme.Size, style.FontSize);
        }

        Check(Icons.Favorite, selected);
        Check(Icons.BookmarkBorder, unselected);
    }

    [Fact]
    public void NoSelectedDestinationWhenSelectedIndexIsNull()
    {
        using var tester = new FrameworkDartTester();
        PumpNavigationRail(tester, new NavigationRail(selectedIndex: null, destinations: Destinations()));
        Assert.DoesNotContain(
            tester.WidgetList<Semantics>(Find.ByType<Semantics>()),
            semantics => semantics.Properties.Selected ?? false);
    }

    [Fact]
    public void BackgroundColorAndElevationCanBeChanged()
    {
        using var tester = new FrameworkDartTester();
        PumpNavigationRail(tester, new NavigationRail(
            selectedIndex: 0,
            destinations: Destinations(),
            labelType: NavigationRailLabelType.All));
        Assert.Equal(new Color(0xfffef7ff), RailMaterial(tester).Color);
        Assert.Equal(0, RailMaterial(tester).Elevation);

        PumpNavigationRail(tester, new NavigationRail(
            selectedIndex: 0,
            destinations: Destinations(),
            labelType: NavigationRailLabelType.All,
            backgroundColor: Colors.Green,
            elevation: 7));
        Assert.Equal(Colors.Green, RailMaterial(tester).Color);
        Assert.Equal(7, RailMaterial(tester).Elevation);
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    public void LeadingAndTrailingSpacingIsCorrectWithZeroToTwoDestinations(bool useMaterial3, bool leading)
    {
        using var tester = new FrameworkDartTester();
        double width = useMaterial3 ? 80 : 72;
        double height = useMaterial3 ? 32 : 72;
        double spacing = useMaterial3 ? 12 : 0;
        var key = new ValueKey<string>("extra");
        Widget extra = new FloatingActionButton(child: null, key: key, onPressed: () => { });
        NavigationRailDestination[] destinations = [];
        StateSetter setState = PumpStateful(tester, () => new NavigationRail(
            destinations: destinations,
            selectedIndex: null,
            leading: leading ? extra : null,
            trailing: leading ? null : extra), useMaterial3);
        ExpectOffset(0, 8, tester.GetTopLeft(Find.ByKey(key)));

        foreach (NavigationRailDestination[] next in new[] { [Abc()], new[] { Abc(), Def("Longer Label") } })
        {
            setState(() => destinations = next);
            tester.PumpAndSettle();
            double extraLeft = (width - 56) / 2.0;
            double y = 8;
            if (leading)
            {
                ExpectOffset(extraLeft, y, tester.GetTopLeft(Find.ByKey(key)));
                y += 56 + 8;
            }

            foreach (IconData icon in new[] { Icons.FavoriteBorder, Icons.BookmarkBorder }.Take(next.Length))
            {
                ExpectIcon(tester, icon, width, y + (spacing / 2), height);
                y += height + spacing;
            }

            if (!leading)
            {
                ExpectOffset(extraLeft, y, tester.GetTopLeft(Find.ByKey(key)));
            }
        }
    }

    [Fact]
    public void ChangeDestinationsAndSelectedIndex()
    {
        using var tester = new FrameworkDartTester();
        int? selectedIndex = null;
        NavigationRailDestination[] destinations = [];
        StateSetter setState = PumpStateful(
            tester,
            () => new NavigationRail(selectedIndex: selectedIndex, destinations: destinations));

        void Expect(int count, int? index)
        {
            tester.PumpAndSettle();
            var rail = tester.Widget<NavigationRail>(Find.ByType<NavigationRail>());
            Assert.Equal(count, rail.Destinations.Count);
            Assert.Equal(index, rail.SelectedIndex);
        }

        Expect(0, null);
        setState(() => destinations = [Abc(), Def("Longer Label")]);
        Expect(2, null);
        setState(() => selectedIndex = 0);
        Expect(2, 0);
        setState(() => destinations = [Abc()]);
        Expect(1, 0);
    }

    [Fact]
    public void RendersWiderForADestinationWithALongLabel()
    {
        using var tester = new FrameworkDartTester();
        PumpNavigationRail(tester, new NavigationRail(
            selectedIndex: 0,
            labelType: NavigationRailLabelType.All,
            destinations: [Abc(), Def("Longer Label")]));
        Assert.Equal(tester.GetSize(LabelText("Longer Label")).Width + 16.0, RailWidth(tester));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(NavigationRailLabelType.Selected)]
    [InlineData(NavigationRailLabelType.All)]
    public void RendersIconsAndLabels(NavigationRailLabelType? labelType)
    {
        using var tester = new FrameworkDartTester();
        PumpNavigationRail(tester, new NavigationRail(
            selectedIndex: 0,
            destinations: Destinations(),
            labelType: labelType));
        foreach ((string label, IconData icon) in ShownIcons)
        {
            Finds.OneWidget(Find.ByIcon(icon));
            Finds.OneWidget(Find.Text(label));
            if (labelType == NavigationRailLabelType.All)
            {
                Finds.Nothing(Find.Ancestor(of: Find.Text(label), matching: Find.ByType<Opacity>()));
            }
            else
            {
                Assert.Equal(
                    labelType == NavigationRailLabelType.Selected && label == "Abc" ? 1 : 0,
                    LabelOpacity(tester, label));
            }
        }
    }

    [Theory]
    [InlineData(1.0)]
    [InlineData(3.0)]
    [InlineData(0.75)]
    public void DestinationSpacingIsCorrectWithoutLabels(double textScaleFactor)
    {
        using var tester = new FrameworkDartTester();
        foreach ((bool useMaterial3, double? minWidth, double width, double height, double spacing) in new[]
                 {
                     (true, (double?)null, 80.0, 32.0, 12.0),
                     (true, 56.0, 56.0, 32.0, 12.0),
                     (false, null, 72.0, 72.0, 0.0),
                     (false, 56.0, 56.0, 56.0, 0.0),
                 })
        {
            PumpNavigationRail(
                tester,
                new NavigationRail(selectedIndex: 0, minWidth: minWidth, destinations: Destinations()),
                textScaleFactor,
                useMaterial3);
            tester.PumpAndSettle();
            Assert.Equal(width, RailWidth(tester));
            double y = 8.0 + (spacing / 2);
            foreach ((_, IconData icon) in ShownIcons)
            {
                ExpectIcon(tester, icon, width, y, height);
                y += height + spacing;
            }
        }
    }

    [Theory]
    [InlineData(1.0, 80.0, false)]
    [InlineData(3.0, 125.5, false)]
    [InlineData(0.75, 80.0, false)]
    [InlineData(1.0, 80.0, true)]
    [InlineData(3.0, 125.5, true)]
    [InlineData(0.75, 80.0, true)]
    public void Material3_DestinationSpacingIsCorrectWithLabels(double textScaleFactor, double width, bool all)
    {
        using var tester = new FrameworkDartTester();
        PumpNavigationRail(
            tester,
            new NavigationRail(
                selectedIndex: 0,
                destinations: Destinations(),
                labelType: all ? NavigationRailLabelType.All : NavigationRailLabelType.Selected),
            textScaleFactor);
        Assert.Equal(width, RailWidth(tester));
        double y = 8.0;
        foreach ((string label, IconData icon) in ShownIcons)
        {
            ExpectIcon(tester, icon, width, y, 32);
            y += 32;
            if (all || label == "Abc")
            {
                ExpectLabel(tester, label, width, y + 4);
                y += 4 + (16 * textScaleFactor);
            }

            y += 12;
        }
    }

    [Theory]
    [InlineData(1.0, 72.0, false)]
    [InlineData(3.0, 142.0, false)]
    [InlineData(0.75, 72.0, false)]
    [InlineData(1.0, 72.0, true)]
    [InlineData(3.0, 142.0, true)]
    [InlineData(0.75, 72.0, true)]
    public void Material2_DestinationSpacingIsCorrectWithLabels(double textScaleFactor, double width, bool all)
    {
        using var tester = new FrameworkDartTester();
        PumpNavigationRail(
            tester,
            new NavigationRail(
                selectedIndex: 0,
                destinations: Destinations(),
                labelType: all ? NavigationRailLabelType.All : NavigationRailLabelType.Selected),
            textScaleFactor,
            useMaterial3: false);
        Assert.Equal(width, RailWidth(tester));
        double y = 8.0;
        foreach ((string label, IconData icon) in ShownIcons)
        {
            if (all || label == "Abc")
            {
                double labelHeight = tester.GetSize(LabelText(label)).Height;
                double iconTop = all ? y + 16.0 : y + Math.Max(16.0, (72.0 - 24.0 - labelHeight) / 2.0);
                ExpectIcon(tester, icon, width, iconTop, 24);
                ExpectLabel(tester, label, width, iconTop + 24);
                y += Math.Max(72.0, 16.0 + 24.0 + labelHeight + 16.0);
            }
            else
            {
                ExpectIcon(tester, icon, width, y, 72);
                y += 72;
            }
        }
    }

    [Theory]
    [InlineData(true, null, 14.0)]
    [InlineData(true, 0.0, 222.0)]
    [InlineData(true, 1.0, 430.0)]
    [InlineData(false, null, 8.0)]
    [InlineData(false, 0.0, 160.0)]
    [InlineData(false, 1.0, 312.0)]
    public void GroupAlignmentWorks(bool useMaterial3, double? groupAlignment, double y)
    {
        using var tester = new FrameworkDartTester();
        PumpNavigationRail(
            tester,
            new NavigationRail(selectedIndex: 0, groupAlignment: groupAlignment, destinations: Destinations()),
            useMaterial3: useMaterial3);
        foreach ((_, IconData icon) in ShownIcons)
        {
            ExpectIcon(tester, icon, useMaterial3 ? 80 : 72, y, useMaterial3 ? 32 : 72);
            y += useMaterial3 ? 44 : 72;
        }
    }

    [Theory]
    [InlineData(true, 80, 248)]
    [InlineData(false, 72, 360)]
    public void LeadingAndTrailingAppearInTheCorrectPlaces(bool useMaterial3, double width, double trailingTop)
    {
        using var tester = new FrameworkDartTester();
        PumpNavigationRail(
            tester,
            new NavigationRail(
                selectedIndex: 0,
                leading: new FloatingActionButton(child: null, onPressed: () => { }),
                trailing: new FloatingActionButton(child: null, onPressed: () => { }),
                destinations: Destinations()),
            useMaterial3: useMaterial3);
        Finder buttons = Find.ByType<FloatingActionButton>();
        ExpectOffset((width - 56) / 2, 8, tester.GetTopLeft(buttons.At(0)));
        ExpectOffset((width - 56) / 2, trailingTop, tester.GetTopLeft(buttons.At(1)));
    }

    [Theory]
    [InlineData(true, TextDirection.Ltr)]
    [InlineData(true, TextDirection.Rtl)]
    [InlineData(false, TextDirection.Ltr)]
    [InlineData(false, TextDirection.Rtl)]
    public void ExtendedRailAnimatesTheWidthAndLabelsAppear(bool useMaterial3, TextDirection textDirection)
    {
        using var tester = new FrameworkDartTester();
        double width = useMaterial3 ? 80 : 72;
        double height = useMaterial3 ? 32 : 72;
        double spacing = useMaterial3 ? 12 : 0;
        bool rtl = textDirection == TextDirection.Rtl;
        bool extended = false;
        StateSetter setState = PumpStateful(
            tester,
            () => new NavigationRail(selectedIndex: 0, destinations: Destinations(), extended: extended),
            useMaterial3,
            textDirection);

        void ExpectRail(double railWidth)
        {
            Assert.Equal(railWidth, RailWidth(tester), 1e-9);
            ExpectOffset(rtl ? 800 - railWidth : 0, 0, tester.GetTopLeft(Find.ByType<NavigationRail>()));
        }

        ExpectRail(width);
        setState(() => extended = true);
        tester.Pump();
        tester.Pump(Ms(100));
        ExpectRail((width + 256) / 2);
        tester.PumpAndSettle();
        ExpectRail(256);

        double y = 8.0 + (spacing / 2);
        foreach ((string label, IconData icon) in ShownIcons)
        {
            Size iconSize = tester.GetSize(IconText(icon));
            Size labelSize = tester.GetSize(LabelText(label));
            ExpectOffset(
                rtl ? 800.0 - ((width + iconSize.Width) / 2.0) : (width - iconSize.Width) / 2.0,
                y + ((height - iconSize.Height) / 2.0),
                tester.GetTopLeft(IconText(icon)));
            ExpectOffset(
                rtl ? 800.0 - width - labelSize.Width : width,
                y + ((height - labelSize.Height) / 2.0),
                tester.GetTopLeft(LabelText(label)));
            y += height + spacing;
        }
    }

    [Theory]
    [InlineData(true, 80, 303, 526)]
    [InlineData(false, 72, 328, 584)]
    public void ExtendedRailGetsWiderWithLongerLabelsAndLargerTextScale(
        bool useMaterial3,
        double width,
        double halfway,
        double final)
    {
        using var tester = new FrameworkDartTester();
        bool extended = false;
        StateSetter setState = PumpStateful(tester, () => MediaQuery.WithClampedTextScaling(
            minScaleFactor: 3.0,
            maxScaleFactor: 3.0,
            child: new NavigationRail(
                selectedIndex: 0,
                destinations: [Abc(), Def("Longer Label")],
                extended: extended)), useMaterial3);
        Assert.Equal(width, RailWidth(tester));
        setState(() => extended = true);
        tester.Pump();
        tester.Pump(Ms(100));
        Assert.Equal(halfway, RailWidth(tester));
        tester.PumpAndSettle();
        Assert.Equal(final, RailWidth(tester));
    }

    [Theory]
    [InlineData(true, 80)]
    [InlineData(false, 72)]
    public void ExtendedRailFinalWidthCanBeChangedAndTheTransitionDoesNotJump(bool useMaterial3, double width)
    {
        using var tester = new FrameworkDartTester();
        bool extended = false;
        StateSetter setState = PumpStateful(tester, () => new NavigationRail(
            selectedIndex: 0,
            minExtendedWidth: 300,
            destinations: [Abc(), Def("Longer Label")],
            extended: extended), useMaterial3);
        Assert.Equal(width, RailWidth(tester));
        setState(() => extended = true);
        tester.Pump();
        tester.Pump(Ms(1));
        Assert.InRange(RailWidth(tester), width + 1e-6, width + 1.0);
        tester.PumpAndSettle();
        Assert.Equal(300, RailWidth(tester));
    }

    [Fact]
    public void ExtendedRailAnimationCanBeConsumed()
    {
        using var tester = new FrameworkDartTester();
        bool extended = false;
        Animation<double> animation = null!;
        StateSetter setState = PumpStateful(tester, () => new NavigationRail(
            selectedIndex: 0,
            leading: new Builder(context =>
            {
                animation = NavigationRail.ExtendedAnimation(context);
                return new FloatingActionButton(child: null, onPressed: () => { });
            }),
            destinations: Destinations(),
            extended: extended));
        Assert.True(animation.Status.IsDismissed());
        setState(() => extended = true);
        tester.PumpAndSettle();
        Assert.True(animation.Status.IsCompleted());
    }

    [Fact]
    public void OnDestinationSelectedIsCalledUnlessNullOrDisabled()
    {
        using var tester = new FrameworkDartTester();
        int selectedIndex = -1;
        NavigationRail Rail(Action<int>? onDestinationSelected) => new(
            selectedIndex: 0,
            destinations: [Abc(), Ghi("Bcd"), Def("Cde", disabled: true)],
            onDestinationSelected: onDestinationSelected,
            labelType: NavigationRailLabelType.All);

        PumpNavigationRail(tester, Rail(i => selectedIndex = i));
        tester.Tap(Find.Text("Abc"));
        Assert.Equal(0, selectedIndex);
        tester.Tap(Find.Text("Bcd"));
        Assert.Equal(1, selectedIndex);
        tester.Tap(Find.Text("Cde"));
        Assert.Equal(1, selectedIndex);

        PumpNavigationRail(tester, Rail(null));
        tester.Tap(Find.Text("Abc"));
        Assert.Equal(1, selectedIndex);
        tester.PumpAndSettle();
    }

    [Fact]
    public void ChangingDestinationsAnimatesTheSelectedLabel()
    {
        using var tester = new FrameworkDartTester();
        int selectedIndex = 0;
        StateSetter setState = null!;
        setState = PumpStateful(tester, () => new NavigationRail(
            destinations: Destinations(),
            selectedIndex: selectedIndex,
            labelType: NavigationRailLabelType.Selected,
            onDestinationSelected: index => setState(() => selectedIndex = index)));

        // Tap the second destination.
        tester.Tap(Find.ByIcon(Icons.BookmarkBorder));
        Assert.Equal(1, selectedIndex);
        Assert.Equal(0.0, LabelOpacity(tester, "Def"));
        tester.Pump();
        tester.Pump(Ms(100));
        Assert.Equal(0.5, LabelOpacity(tester, "Def"));
        tester.PumpAndSettle();
        Assert.Equal(1.0, LabelOpacity(tester, "Def"));

        // Tap the third destination.
        tester.Tap(Find.ByIcon(Icons.StarBorder));
        Assert.Equal(2, selectedIndex);
        Assert.Equal(0.0, LabelOpacity(tester, "Ghi"));
        tester.Pump();
        tester.Pump(Ms(25));
        Assert.Equal(0.5, LabelOpacity(tester, "Def"));
        Assert.Equal(0.0, LabelOpacity(tester, "Ghi"));
        tester.Pump();
        tester.Pump(Ms(25));
        Assert.Equal(0.0, LabelOpacity(tester, "Def"));
        Assert.Equal(0.0, LabelOpacity(tester, "Ghi"));
        tester.Pump();
        tester.Pump(Ms(50));
        Assert.Equal(0.5, LabelOpacity(tester, "Ghi"));
        tester.PumpAndSettle();
        Assert.Equal(1.0, LabelOpacity(tester, "Ghi"));
    }

    [Fact]
    public void ChangingDestinationsAnimatesForANullSelectedIndex()
    {
        using var tester = new FrameworkDartTester();
        int? selectedIndex = 0;
        StateSetter setState = PumpStateful(tester, () => new NavigationRail(
            destinations: Destinations(),
            selectedIndex: selectedIndex,
            labelType: NavigationRailLabelType.Selected));

        setState(() => selectedIndex = null);
        Assert.Equal(1.0, LabelOpacity(tester, "Abc"));
        tester.Pump();
        tester.Pump(Ms(25));
        Assert.Equal(0.5, LabelOpacity(tester, "Abc"));
        tester.PumpAndSettle();
        Assert.Equal(0.0, LabelOpacity(tester, "Abc"));

        setState(() => selectedIndex = 0);
        Assert.Equal(0.0, LabelOpacity(tester, "Abc"));
        tester.Pump();
        tester.Pump(Ms(100));
        Assert.Equal(0.5, LabelOpacity(tester, "Abc"));
        tester.PumpAndSettle();
        Assert.Equal(1.0, LabelOpacity(tester, "Abc"));

        // A null index during a transition reverses the label that was appearing.
        setState(() => selectedIndex = 1);
        tester.Pump();
        tester.Pump(Ms(175));
        setState(() => selectedIndex = null);
        Assert.Equal(0.0, LabelOpacity(tester, "Abc"));
        Assert.Equal(1.0, LabelOpacity(tester, "Def"));
        tester.Pump();
        tester.Pump(Ms(1));
        Assert.InRange(LabelOpacity(tester, "Def"), 0.47, 0.5 - 1e-9);
        tester.PumpAndSettle();
        Assert.Equal(0.0, LabelOpacity(tester, "Abc"));
        Assert.Equal(0.0, LabelOpacity(tester, "Def"));
    }

    [Theory]
    [InlineData(NavigationRailLabelType.None, false, false)]
    [InlineData(NavigationRailLabelType.Selected, false, false)]
    [InlineData(NavigationRailLabelType.All, false, false)]
    [InlineData(null, true, false)]
    [InlineData(null, false, true)]
    public void SemanticsOfEveryLabelType(NavigationRailLabelType? labelType, bool extended, bool scrollable)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: RailScaffold(new NavigationRail(
            selectedIndex: 0,
            extended: extended,
            destinations: Destinations(),
            labelType: labelType,
            scrollable: scrollable))));

        List<SemanticsNode> bars = [];
        void Visit(SemanticsNode node)
        {
            if (node.Role == SemanticsRole.TabBar)
            {
                bars.Add(node);
            }

            node.VisitChildren(child =>
            {
                Visit(child);
                return true;
            });
        }

        Visit(tester.SemanticsRootNode!);
        SemanticsNode bar = Assert.Single(bars);
        List<SemanticsNode> tabs = [];
        bar.VisitChildren(child =>
        {
            tabs.Add(child);
            return true;
        });
        Assert.Equal(4, tabs.Count);
        for (int i = 0; i < tabs.Count; i++)
        {
            ExpectSemantics(tabs[i], MatchesSemantics(
                label: $"{ShownIcons[i].Label}\nTab {i + 1} of 4",
                role: SemanticsRole.Tab,
                textDirection: TextDirection.Ltr,
                hasSelectedState: true,
                isSelected: i == 0,
                isFocusable: true,
                hasTapAction: true,
                hasFocusAction: true));
        }
    }

    [Theory]
    [InlineData(NavigationRailLabelType.All)]
    [InlineData(NavigationRailLabelType.Selected)]
    [InlineData(NavigationRailLabelType.None)]
    public void NavigationRailDestinationPaddingIsProperlyApplied(NavigationRailLabelType labelType)
    {
        using var tester = new FrameworkDartTester();
        EdgeInsets second = EdgeInsets.Symmetric(vertical: 30.0);
        EdgeInsets third = EdgeInsets.Symmetric(horizontal: 10.0);
        PumpNavigationRail(tester, new NavigationRail(
            labelType: labelType,
            selectedIndex: 0,
            destinations: [Abc(), Def(padding: second), Ghi(padding: third)]));

        EdgeInsetsGeometry PaddingOf(string label) => tester.Widget<Padding>(Find.Descendant(
            of: Find.WidgetWithText<NavigationRailIndicatorInkWell>(label),
            matching: Find.WidgetWithText<Padding>(label))).Insets;

        Assert.Equal(
            labelType == NavigationRailLabelType.None ? EdgeInsets.Zero : EdgeInsets.Symmetric(horizontal: 8.0),
            PaddingOf("Abc"));
        Assert.Equal(second, PaddingOf("Def"));
        Assert.Equal(third, PaddingOf("Ghi"));
    }

    [Theory]
    [InlineData(true, NavigationRailLabelType.None, 32)]
    [InlineData(true, NavigationRailLabelType.Selected, 32)]
    [InlineData(true, NavigationRailLabelType.All, 32)]
    [InlineData(false, NavigationRailLabelType.None, 56)]
    public void NavigationRailDestinationAddsIndicator(
        bool useMaterial3,
        NavigationRailLabelType labelType,
        double height)
    {
        using var tester = new FrameworkDartTester();
        NavigationRail Rail(bool? useIndicator) => new(
            useIndicator: useIndicator,
            labelType: labelType,
            selectedIndex: 0,
            destinations: [Abc(), Def(), Ghi()]);

        PumpNavigationRail(tester, Rail(true), useMaterial3: useMaterial3);
        var indicator = tester.FirstWidget<NavigationIndicator>(Find.ByType<NavigationIndicator>());
        Assert.Equal(56, indicator.Width);
        Assert.Equal(height, indicator.Height);

        PumpNavigationRail(tester, Rail(false), useMaterial3: useMaterial3);
        Finds.Nothing(Find.ByType<NavigationIndicator>());
        PumpNavigationRail(tester, Rail(null), useMaterial3: useMaterial3);
        Finds.NWidgets(Find.ByType<NavigationIndicator>(), useMaterial3 ? 3 : 0);
    }

    [Theory]
    [InlineData(true, 28)]
    [InlineData(false, 24)]
    public void NavigationRailDestinationHasCenterAlignedIndicator(bool useMaterial3, double dx)
    {
        using var tester = new FrameworkDartTester();
        PumpNavigationRail(tester, new NavigationRail(
            labelType: NavigationRailLabelType.None,
            selectedIndex: 0,
            destinations:
            [
                new NavigationRailDestination(
                    icon: new Stack(children:
                    [
                        new Icon(Icons.Umbrella),
                        new Positioned(
                            top: 0,
                            right: 0,
                            child: new Text("Text", style: new TextStyle(FontSize: 10, Color: Colors.Red))),
                    ]),
                    label: new Text("Abc")),
                new NavigationRailDestination(icon: new Icon(Icons.Umbrella), label: new Text("Def")),
                new NavigationRailDestination(icon: new Icon(Icons.BookmarkBorder), label: new Text("Ghi")),
            ]), useMaterial3: useMaterial3);
        Assert.Equal(dx, tester.GetTopLeft(Find.ByType<Icon>().First).Dx);
        Assert.Equal(dx, tester.GetTopLeft(Find.ByType<Icon>().Last).Dx);
    }

    [Theory]
    [InlineData(true, 80)]
    [InlineData(false, 72)]
    public void NavigationRailRespectsTheNotchInLandscapeMode(bool useMaterial3, double width)
    {
        using var tester = new FrameworkDartTester();
        NavigationRail Rail() => new(selectedIndex: 0, destinations: [Abc(), Def()]);

        tester.PumpWidget(BuildWidget(Rail(), useMaterial3));
        Assert.Equal(width, RailWidth(tester));
        tester.PumpWidget(BuildWidget(
            new MediaQuery(data: new MediaQueryData(Padding: EdgeInsets.Only(left: 40)), child: Rail()),
            useMaterial3));
        Assert.Equal(width + 40, RailWidth(tester));
        tester.PumpWidget(BuildWidget(
            new MediaQuery(data: new MediaQueryData(Padding: EdgeInsets.Only(right: 40)), child: Rail()),
            useMaterial3,
            isRtl: true));
        Assert.Equal(width + 40, RailWidth(tester));
    }

    private static void ExpectRipple(FrameworkDartTester tester, Rect indicatorRect, Rect selectedIndicator)
    {
        TestGesture gesture = tester.CreateGesture(PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByIcon(Icons.FavoriteBorder)));
        tester.PumpAndSettle();
        PaintAssert.Paints(InkFeatures(tester), PaintPattern.Paints
            .ClipsTo(
                indicatorRect.Center,
                new Size(indicatorRect.Width, indicatorRect.Height),
                new Size(indicatorRect.Width + 20, indicatorRect.Height + 20))
            .Rect(rect: indicatorRect, color: HoverColor)
            .RRect(rrect: RRect.FromRectAndRadius(selectedIndicator, Radius.Circular(16)), color: IndicatorColor));
    }

    [Fact]
    public void NavigationRailIndicatorRendersRipple()
    {
        using var tester = new FrameworkDartTester();
        PumpNavigationRail(tester, new NavigationRail(
            selectedIndex: 1,
            destinations: [Abc(), Def()],
            labelType: NavigationRailLabelType.All));
        ExpectRipple(tester, Rect.FromLTRB(12, 0, 68, 32), Rect.FromLTRB(12, 0, 68, 32));
    }

    [Theory]
    [InlineData(null, false, 12, 6, 12, 6, 68)]
    [InlineData(null, true, 22, 16, 30, 24, 86)]
    [InlineData(50.0, false, -3, 6, 0, 6, 50)]
    [InlineData(300.0, true, 132, 16, 140, 24, 196)]
    public void ExtendedNavigationRailIndicatorRendersRipple(
        double? minWidth,
        bool padded,
        double left,
        double top,
        double selectedLeft,
        double selectedTop,
        double selectedRight)
    {
        using var tester = new FrameworkDartTester();
        PumpNavigationRail(tester, new NavigationRail(
            minWidth: minWidth,
            selectedIndex: 1,
            extended: true,
            destinations:
            [
                Abc(padding: padded ? EdgeInsets.All(10) : null),
                Def(padding: padded ? EdgeInsets.All(18) : null),
            ],
            labelType: NavigationRailLabelType.None));
        ExpectRipple(
            tester,
            Rect.FromLTRB(left, top, left + 56, top + 32),
            Rect.FromLTRB(selectedLeft, selectedTop, selectedRight, selectedTop + 32));
    }

    [Fact]
    public void NavigationRailIndicatorRendersProperlyWithLongLabels()
    {
        using var tester = new FrameworkDartTester();
        PumpNavigationRail(tester, new NavigationRail(
            selectedIndex: 1,
            destinations: [Abc("ABCDEFGHIJKLMNOPQRSTUVWXYZ"), Def("ABC")],
            labelType: NavigationRailLabelType.All));
        double width = RailWidth(tester);
        ExpectRipple(
            tester,
            Rect.FromLTRB((width - 56) / 2, 0, (width + 56) / 2, 32),
            Rect.FromLTRB(12, 0, 68, 32));
    }

    [Fact]
    public void NavigationRailIndicatorRendersProperlyWithLargeIcon()
    {
        using var tester = new FrameworkDartTester();
        PumpNavigationRail(
            tester,
            new NavigationRail(
                selectedIndex: 1,
                destinations: [Abc("ABC"), Def("DEF")],
                labelType: NavigationRailLabelType.All),
            navigationRailTheme: new NavigationRailThemeData(
                SelectedIconTheme: new IconThemeData(Size: 50),
                UnselectedIconTheme: new IconThemeData(Size: 50)));
        Assert.Equal(80, RailWidth(tester));
        ExpectRipple(tester, Rect.FromLTRB(12, 9, 68, 41), Rect.FromLTRB(12, 9, 68, 41));
    }

    [Fact]
    public void NavigationRailIndicatorRendersProperlyWhenTextDirectionIsRtl()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildWidget(
            new NavigationRail(selectedIndex: 1, extended: true, destinations: [Abc("ABC"), Def("DEF")]),
            isRtl: true));
        Assert.Equal(256, RailWidth(tester));
        ExpectRipple(tester, Rect.FromLTRB(188, 6, 244, 38), Rect.FromLTRB(188, 6, 244, 38));
    }

    [Fact]
    public void NavigationRailIndicatorScaleTransform()
    {
        using var tester = new FrameworkDartTester();
        void Build(int selectedIndex) => PumpNavigationRail(tester, new NavigationRail(
            selectedIndex: selectedIndex,
            destinations: [Abc(), Def()],
            labelType: NavigationRailLabelType.All));

        double Scale() => tester.Widget<Transform>(Find.Descendant(
            of: Find.ByType<NavigationIndicator>(),
            matching: Find.ByType<Transform>()).Last).Matrix.Storage[0];

        Build(0);
        tester.PumpAndSettle();
        Assert.Equal(0.0, Scale());
        Build(1);
        tester.Pump(Ms(100));
        Assert.Equal(0.9705023956298828, Scale(), 1e-10);
        tester.Pump(Ms(100));
        Assert.Equal(1.0, Scale());
    }

    [Fact]
    public void NavigationDestinationUpdatesIndicatorColorAndShape()
    {
        using var tester = new FrameworkDartTester();
        var color = new Color(0xff0000ff);
        ShapeBorder shape = new RoundedRectangleBorder();
        Widget Rail(Color? indicatorColor = null, ShapeBorder? indicatorShape = null) => BuildWidget(
            new NavigationRail(
                useIndicator: true,
                indicatorColor: indicatorColor,
                indicatorShape: indicatorShape,
                selectedIndex: 0,
                destinations: Destinations()));

        tester.PumpWidget(Rail());
        Assert.Equal(new ThemeData().ColorScheme.SecondaryContainer, IndicatorDecoration(tester)?.Color);
        Assert.Equal(new StadiumBorder(), IndicatorDecoration(tester)?.Shape);
        tester.PumpWidget(Rail(color, shape));
        Assert.Equal(color, IndicatorDecoration(tester)?.Color);
        Assert.Equal(shape, IndicatorDecoration(tester)?.Shape);
    }

    [Fact]
    public void DestinationsLabelHasTheRightOpacityWhileDisabled()
    {
        using var tester = new FrameworkDartTester();
        PumpNavigationRail(tester, new NavigationRail(
            selectedIndex: 0,
            destinations: [Abc(), Def("Bcd", disabled: true)],
            onDestinationSelected: _ => { },
            labelType: NavigationRailLabelType.All));
        tester.PumpAndSettle();

        double Opacity(string text) => tester.FirstWidget<DefaultTextStyle>(Find.Ancestor(
            of: Find.Text(text),
            matching: Find.ByType<DefaultTextStyle>())).Style.Color!.Opacity;

        Assert.Equal(1.0, Opacity("Abc"));
        Assert.Equal(0.38, Opacity("Bcd"), 0.01);
    }

    [Fact]
    public void NavigationRailIndicatorInkWellCanBeTransparent()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                colorScheme: ColorScheme.Light().CopyWith(primary: MaterialColors.Transparent),
                splashFactory: InkSplash.SplashFactory),
            home: RailScaffold(new NavigationRail(
                selectedIndex: 1,
                destinations: [Abc("ABC"), Def("DEF")],
                labelType: NavigationRailLabelType.All))));
        TestGesture gesture = tester.CreateGesture(PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByIcon(Icons.FavoriteBorder)));
        tester.PumpAndSettle();
        PaintAssert.Paints(InkFeatures(tester), PaintPattern.Paints.Rect(color: MaterialColors.Transparent));

        gesture.Down(tester.GetCenter(Find.ByIcon(Icons.FavoriteBorder)));
        tester.Pump();
        tester.Pump(Ms(800));
        PaintAssert.Paints(InkFeatures(tester), PaintPattern.Paints.Circle(color: MaterialColors.Transparent));
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact]
    public void NavigationRailCanHaveExpandedWidgetsInside()
    {
        using var tester = new FrameworkDartTester();
        PumpNavigationRail(tester, new NavigationRail(
            selectedIndex: 0,
            destinations: [Abc(), Def()],
            trailing: new Expanded(child: new Icon(Icons.Search))));
        tester.PumpAndSettle();
        Assert.Null(tester.TakeException());
    }

    [Fact]
    public void ExtendedNavigationRailLabelsDoNotOverflow()
    {
        using var tester = new FrameworkDartTester();
        const string longLabel = "Very long bookmark text for navigation destination";
        tester.PumpWidget(new MaterialApp(home: RailScaffold(new SizedBox(
            width: 140.0,
            child: new NavigationRail(selectedIndex: 1, extended: true, destinations: [Abc(), Def(longLabel)])))));
        Finds.OneWidget(Find.ByType<NavigationRail>());
        Finds.OneWidget(Find.Text("Abc"));
        Finds.OneWidget(Find.Text(longLabel));
        Assert.Null(tester.TakeException());
    }

    [Fact]
    public void NavigationRailCanScrollInLowHeight()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: RailScaffold(new SizedBox(
            height: 100,
            child: new NavigationRail(selectedIndex: 0, scrollable: true, destinations: [Abc(), Def(), Ghi()])))));
        ScrollableState scrollable = tester.State<ScrollableState>(Find.ByType<Scrollable>());
        scrollable.Position.JumpTo(500.0);
        Assert.Equal(500.0, scrollable.Position.Pixels);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void LeadingAtTopAndTrailingAtBottom(bool leadingAtTop, bool trailingAtBottom)
    {
        using var tester = new FrameworkDartTester();
        var leadingKey = new ValueKey<string>("leading");
        var trailingKey = new ValueKey<string>("trailing");
        tester.PumpWidget(new MaterialApp(home: RailScaffold(new SizedBox(width: 140.0, child: new NavigationRail(
            selectedIndex: 0,
            extended: true,
            groupAlignment: 0.0,
            leadingAtTop: leadingAtTop,
            trailingAtBottom: trailingAtBottom,
            leading: new SizedBox(key: leadingKey, height: 50),
            trailing: new SizedBox(key: trailingKey, height: 50),
            destinations:
            [
                new NavigationRailDestination(icon: new Icon(Icons.Favorite), label: new Text("Abc")),
                new NavigationRailDestination(icon: new Icon(Icons.Bookmark), label: new Text("Def")),
                new NavigationRailDestination(icon: new Icon(Icons.Star), label: new Text("Ghi")),
            ])))));

        Rect DestinationRect(IconData icon) => tester.GetRect(
            Find.Ancestor(of: Find.ByIcon(icon), matching: Find.ByType<Semantics>()).First);

        Rect leading = tester.GetRect(Find.ByKey(leadingKey));
        Rect trailing = tester.GetRect(Find.ByKey(trailingKey));
        double leadingGap = DestinationRect(Icons.Favorite).Top - leading.Bottom;
        double trailingGap = trailing.Top - DestinationRect(Icons.Star).Bottom;
        if (leadingAtTop)
        {
            Assert.Equal(8, leading.Top);
            Assert.True(leadingGap > 100);
        }
        else
        {
            Assert.True(leading.Top > 100);
            Assert.Equal(8, leadingGap);
        }

        if (trailingAtBottom)
        {
            Assert.True(trailingGap > 100);
            Assert.Equal(600, trailing.Bottom);
        }
        else
        {
            Assert.Equal(0, trailingGap);
            Assert.True(trailing.Bottom < 500);
        }
    }

    [Fact]
    public void NavigationRailDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: SizedBox.Shrink(child: new NavigationRail(
            destinations: [new NavigationRailDestination(icon: new Icon(Icons.Abc), label: new Text("X"))],
            selectedIndex: 0)))));
        Assert.Equal(new Size(0, 0), tester.GetSize(Find.ByType<NavigationRail>()));
    }

    [Fact]
    public void NavigationRailRespectsMainAxisAlignment()
    {
        using var tester = new FrameworkDartTester();
        PumpNavigationRail(tester, new NavigationRail(
            mainAxisAlignment: MainAxisAlignment.SpaceEvenly,
            selectedIndex: 0,
            destinations: Destinations()));
        Finds.OneWidget(Find.ByWidgetPredicate(widget =>
            widget is Column { MainAxisAlignment: MainAxisAlignment.SpaceEvenly, MainAxisSize: MainAxisSize.Max }));
    }
}
