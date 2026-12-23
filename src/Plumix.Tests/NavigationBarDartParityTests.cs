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

// Dart parity source: material_ui/test/navigation_bar_test.dart (material_ui 1.11.1; goldens skipped).

[Collection(SchedulerTestCollection.Name)]
public sealed class NavigationBarDartParityTests
{
    private static readonly Color CustomColor = new(0xff0000ff);

    private static Widget BuildWidget(Widget child, bool? useMaterial3 = null) => new MaterialApp(
        theme: new ThemeData(useMaterial3: useMaterial3),
        home: new Scaffold(bottomNavigationBar: new Center(child: child)));

    private static NavigationDestination[] TwoDestinations() =>
    [
        new NavigationDestination(icon: new Icon(Icons.AcUnit), label: "AC"),
        new NavigationDestination(icon: new Icon(Icons.AccessAlarm), label: "Alarm"),
    ];

    private static Material.Material GetMaterial(FrameworkDartTester tester) =>
        tester.FirstWidget<Material.Material>(Find.Descendant(
            of: Find.ByType<NavigationBar>(),
            matching: Find.ByType<Material.Material>()));

    private static EdgeInsetsGeometry LabelPadding(FrameworkDartTester tester, string text) =>
        tester.Widget<Padding>(Find.Ancestor(of: Find.Text(text), matching: Find.ByType<Padding>()).First).Insets;

    [Fact]
    public void NavigationBarUpdatesDestinationsWhenTapped()
    {
        using var tester = new FrameworkDartTester();
        int mutatedIndex = -1;
        tester.PumpWidget(BuildWidget(new NavigationBar(
            destinations: TwoDestinations(),
            onDestinationSelected: i => mutatedIndex = i)));
        Finds.OneWidget(Find.Text("AC"));
        Finds.OneWidget(Find.Text("Alarm"));

        tester.Tap(Find.Text("Alarm"));
        Assert.Equal(1, mutatedIndex);
        tester.Tap(Find.Text("AC"));
        Assert.Equal(0, mutatedIndex);
    }

    [Fact]
    public void NavigationBarCanUpdateBackgroundColorAndElevation()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildWidget(new NavigationBar(
            destinations: TwoDestinations(),
            backgroundColor: Colors.Yellow,
            elevation: 42.0)));
        Assert.Equal(Colors.Yellow, GetMaterial(tester).Color);
        Assert.Equal(42.0, GetMaterial(tester).Elevation);
    }

    [Fact]
    public void NavigationBarAddsBottomPaddingToHeight()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildWidget(new NavigationBar(destinations: TwoDestinations())));
        double defaultSize = tester.GetSize(Find.ByType<NavigationBar>()).Height;
        Assert.Equal(80, defaultSize);

        tester.PumpWidget(BuildWidget(new MediaQuery(
            data: new MediaQueryData(Padding: EdgeInsets.Only(bottom: 40.0)),
            child: new NavigationBar(destinations: TwoDestinations()))));
        Assert.Equal(defaultSize + 40.0, tester.GetSize(Find.ByType<NavigationBar>()).Height);
    }

    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(40, 0, 0)]
    [InlineData(0, 40, 0)]
    [InlineData(40, 40, 40)]
    public void NavigationBarRespectsTheNotchInLandscapeMode(double left, double right, double bottom)
    {
        using var tester = new FrameworkDartTester();
        var centerKey = new ValueKey<string>("Center");
        tester.PumpWidget(BuildWidget(new MediaQuery(
            data: new MediaQueryData(Padding: EdgeInsets.FromLTRB(left, 0, right, bottom)),
            child: new NavigationBar(destinations:
            [
                new NavigationDestination(icon: new Icon(Icons.AcUnit), label: "AC"),
                new NavigationDestination(
                    key: centerKey,
                    icon: new Icon(Icons.CenterFocusStrong),
                    label: "Center"),
                new NavigationDestination(icon: new Icon(Icons.AccessAlarm), label: "Alarm"),
            ]))));
        double width = tester.GetSize(Find.ByType<NavigationBar>()).Width;
        Assert.Equal((width + left - right) / 2.0, tester.GetCenter(Find.ByKey(centerKey)).Dx, 1e-10);
    }

    [Fact]
    public void Material2_NavigationBarUsesProperDefaults()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildWidget(new NavigationBar(destinations: TwoDestinations()), useMaterial3: false));
        ColorMatchers.AssertSameColorAs(new Color(0xffeaeaea), GetMaterial(tester).Color);
        Assert.Null(GetMaterial(tester).SurfaceTintColor);
        Assert.Equal(0, GetMaterial(tester).Elevation);
        Assert.Equal(80, tester.GetSize(Find.ByType<NavigationBar>()).Height);
        ColorMatchers.AssertSameColorAs(new Color(0x3d2196f3), IndicatorDecoration(tester)?.Color);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.Circular(16)),
            IndicatorDecoration(tester)?.Shape);
    }

    [Fact]
    public void Material3_NavigationBarUsesProperDefaults()
    {
        using var tester = new FrameworkDartTester();
        var theme = new ThemeData();
        tester.PumpWidget(BuildWidget(
            new NavigationBar(destinations: TwoDestinations()),
            useMaterial3: theme.UseMaterial3));
        Assert.Equal(theme.ColorScheme.SurfaceContainer, GetMaterial(tester).Color);
        Assert.Equal(MaterialColors.Transparent, GetMaterial(tester).SurfaceTintColor);
        Assert.Equal(3, GetMaterial(tester).Elevation);
        Assert.Equal(80, tester.GetSize(Find.ByType<NavigationBar>()).Height);
        Assert.Equal(theme.ColorScheme.SecondaryContainer, IndicatorDecoration(tester)?.Color);
        Assert.Equal(new StadiumBorder(), IndicatorDecoration(tester)?.Shape);
    }

    private static Widget TextScaledApp(TextScaler textScaler, bool useMaterial3 = true, string? tooltip = null) =>
        new MediaQuery(
            data: new MediaQueryData(TextScaler: textScaler),
            child: new MaterialApp(
                theme: new ThemeData(useMaterial3: useMaterial3),
                home: new Navigator(onGenerateRoute: _ => new MaterialPageRoute(_ => new Scaffold(
                    bottomNavigationBar: new NavigationBar(destinations:
                    [
                        new NavigationDestination(label: "A", icon: new Icon(Icons.AcUnit), tooltip: tooltip),
                        new NavigationDestination(label: "B", icon: new Icon(Icons.BatteryAlert)),
                    ]))))));

    [Theory]
    [InlineData(false, 14.0, 14.0, 56.0, 56.0)]
    [InlineData(true, 14.25, 20.0, 56.25, 80.0)]
    public void NavigationBarShowsTooltipsWithTextScaling(
        bool useMaterial3,
        double width,
        double height,
        double scaledWidth,
        double scaledHeight)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(TextScaledApp(TextScaler.NoScaling, useMaterial3, "A"));
        Finds.OneWidget(Find.Text("A"));
        tester.LongPress(Find.Text("A"));
        Finds.NWidgets(Find.Text("A"), 2);
        Assert.Equal(new Size(width, height), tester.GetSize(Find.Text("A").Last));
        // The duration is needed to ensure the tooltip disappears.
        tester.PumpAndSettle(TimeSpan.FromSeconds(2));

        tester.PumpWidget(TextScaledApp(TextScaler.Linear(4.0), useMaterial3, "A"));
        Finds.OneWidget(Find.Text("A"));
        tester.LongPress(Find.Text("A"));
        Assert.Equal(new Size(scaledWidth, scaledHeight), tester.GetSize(Find.Text("A").Last));
        tester.PumpAndSettle(TimeSpan.FromSeconds(2));
    }

    [Fact]
    public void Material3_NavigationBarLabelCanScaleAndHasMaxScaleFactor()
    {
        using var tester = new FrameworkDartTester();
        foreach ((double scale, Size size) in new[]
                 {
                     (1.0, new Size(12.5, 16.0)),
                     (1.1, new Size(13.7, 18.0)),
                     (1.3, new Size(16.1, 21.0)),
                     (4.0, new Size(16.1, 21.0)),
                 })
        {
            tester.PumpWidget(TextScaledApp(TextScaler.Linear(scale)));
            tester.PumpAndSettle();
            AssertSize(size, tester.GetSize(Find.Text("A")));
        }
    }

    [Fact]
    public void CustomTooltipsInNavigationBarDestination()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomNavigationBar: new NavigationBar(destinations:
        [
            new NavigationDestination(label: "A", tooltip: "A tooltip", icon: new Icon(Icons.AcUnit)),
            new NavigationDestination(label: "B", icon: new Icon(Icons.BatteryAlert)),
            new NavigationDestination(label: "C", icon: new Icon(Icons.Cake), tooltip: string.Empty),
        ]))));

        tester.LongPress(Find.Text("A"));
        Finds.OneWidget(Find.ByTooltip("A tooltip"));
        tester.LongPress(Find.Text("B"));
        Finds.OneWidget(Find.ByTooltip("B"));
        tester.LongPress(Find.Text("C"));
        Finds.Nothing(Find.ByTooltip("C"));
        tester.PumpAndSettle(TimeSpan.FromSeconds(2));
    }

    private static void ExpectTab(FrameworkDartTester tester, string text, string label, bool selected) =>
        ExpectSemantics(tester.GetSemantics(Find.Text(text)), MatchesSemantics(
            label: label,
            textDirection: TextDirection.Ltr,
            isFocusable: true,
            isSelected: selected,
            isButton: true,
            hasSelectedState: true,
            hasEnabledState: true,
            isEnabled: true,
            hasTapAction: true,
            hasFocusAction: true));

    [Theory]
    [InlineData(NavigationDestinationLabelBehavior.AlwaysShow)]
    [InlineData(NavigationDestinationLabelBehavior.OnlyShowSelected)]
    public void NavigationBarSemantics(NavigationDestinationLabelBehavior labelBehavior)
    {
        using var tester = new FrameworkDartTester();
        for (int selectedIndex = 0; selectedIndex < 2; selectedIndex++)
        {
            tester.PumpWidget(BuildWidget(new NavigationBar(
                selectedIndex: selectedIndex,
                labelBehavior: labelBehavior,
                destinations:
                [
                    .. TwoDestinations(),
                    new NavigationDestination(icon: new Icon(Icons.Abc), label: "ABC"),
                ])));
            ExpectTab(tester, "AC", "AC\nTab 1 of 3", selectedIndex == 0);
            ExpectTab(tester, "Alarm", "Alarm\nTab 2 of 3", selectedIndex == 1);
            ExpectTab(tester, "ABC", "ABC\nTab 3 of 3", selected: false);
        }
    }

    [Fact]
    public void NavigationBarDisabledSemantics()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildWidget(new NavigationBar(destinations:
        [
            new NavigationDestination(icon: new Icon(Icons.AcUnit), label: "AC", enabled: false),
            new NavigationDestination(icon: new Icon(Icons.AcUnit), label: "Another"),
        ])));
        ExpectSemantics(tester.GetSemantics(Find.Text("AC")), MatchesSemantics(
            label: "AC\nTab 1 of 2",
            textDirection: TextDirection.Ltr,
            isSelected: true,
            hasSelectedState: true,
            hasEnabledState: true,
            isButton: true));
    }

    [Fact]
    public void NavigationBarDoesNotGrowWithTextScaleFactor()
    {
        using var tester = new FrameworkDartTester();
        Widget Bar(TextScaler textScaler) => BuildWidget(new MediaQuery(
            data: new MediaQueryData(TextScaler: textScaler),
            child: new NavigationBar(animationDuration: Ms(800), destinations: TwoDestinations())));

        tester.PumpWidget(Bar(TextScaler.NoScaling));
        double initialHeight = tester.GetSize(Find.ByType<NavigationBar>()).Height;
        tester.PumpWidget(Bar(TextScaler.Linear(2)));
        Assert.Equal(initialHeight, tester.GetSize(Find.ByType<NavigationBar>()).Height);
    }

    // Regression test for https://github.com/flutter/flutter/issues/116751.
    [Theory]
    [InlineData(true, 30)]
    [InlineData(false, 33)]
    public void NavigationIndicatorRendersRipple(bool useMaterial3, double shownLabelCenter)
    {
        using var tester = new FrameworkDartTester();
        TestGesture gesture = tester.CreateGesture(PointerDeviceKind.Mouse);
        gesture.AddPointer();

        void Check(NavigationDestinationLabelBehavior? labelBehavior, int selectedIndex, double centerY)
        {
            tester.PumpWidget(new MaterialApp(
                theme: new ThemeData(useMaterial3: useMaterial3),
                home: new Scaffold(bottomNavigationBar: new Center(child: new NavigationBar(
                    selectedIndex: selectedIndex,
                    labelBehavior: labelBehavior,
                    destinations: TwoDestinations())))));
            tester.PumpAndSettle();
            gesture.MoveTo(tester.GetCenter(Find.ByIcon(Icons.AccessAlarm)));
            tester.PumpAndSettle();
            PaintAssert.Paints(InkFeatures(tester), PaintPattern.Paints
                .ClipsTo(new Offset(600, centerY))
                .Circle(x: 600, y: centerY, radius: 35.0, color: new Color(0x0a000000)));
        }

        Check(null, 0, shownLabelCenter);
        Check(NavigationDestinationLabelBehavior.AlwaysHide, 0, 40);
        Check(NavigationDestinationLabelBehavior.OnlyShowSelected, 0, 40);
        Check(NavigationDestinationLabelBehavior.OnlyShowSelected, 1, shownLabelCenter);
    }

    [Fact]
    public void NavigationIndicatorScaleTransform()
    {
        using var tester = new FrameworkDartTester();
        Widget Bar(int selectedIndex) => new MaterialApp(home: new Scaffold(bottomNavigationBar: new Center(
            child: new NavigationBar(selectedIndex: selectedIndex, destinations: TwoDestinations()))));

        double Scale() => tester.Widget<Transform>(Find.Descendant(
            of: Find.ByType<NavigationIndicator>(),
            matching: Find.ByType<Transform>()).Last).Matrix.Storage[0];

        tester.PumpWidget(Bar(0));
        tester.PumpAndSettle();
        // The scale is 0 when the animation is unselected.
        Assert.Equal(0.0, Scale());

        tester.PumpWidget(Bar(1));
        tester.Pump(Ms(100));
        Assert.Equal(0.7805849514007568, Scale(), 1e-10);
        tester.Pump(Ms(100));
        Assert.Equal(0.9473570239543915, Scale(), 1e-10);
        tester.PumpAndSettle();
        Assert.Equal(1.0, Scale());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void NavigationDestinationUpdatesIndicatorColorAndShape(bool useMaterial3)
    {
        using var tester = new FrameworkDartTester();
        var theme = new ThemeData(useMaterial3: useMaterial3);
        ShapeBorder shape = new RoundedRectangleBorder();
        Widget Bar(Color? indicatorColor = null, ShapeBorder? indicatorShape = null) => new MaterialApp(
            theme: theme,
            home: new Scaffold(bottomNavigationBar: new NavigationBar(
                indicatorColor: indicatorColor,
                indicatorShape: indicatorShape,
                destinations: TwoDestinations())));

        tester.PumpWidget(Bar());
        Assert.Equal(
            useMaterial3 ? theme.ColorScheme.SecondaryContainer : theme.ColorScheme.Secondary.WithOpacity(0.24),
            IndicatorDecoration(tester)?.Color);
        Assert.Equal(
            useMaterial3
                ? new StadiumBorder()
                : new RoundedRectangleBorder(borderRadius: BorderRadius.Circular(16)),
            IndicatorDecoration(tester)?.Shape);

        tester.PumpWidget(Bar(CustomColor, shape));
        Assert.Equal(CustomColor, IndicatorDecoration(tester)?.Color);
        Assert.Equal(shape, IndicatorDecoration(tester)?.Shape);
    }

    [Fact]
    public void DestinationsRespectTheirDisabledState()
    {
        using var tester = new FrameworkDartTester();
        int selectedIndex = 0;
        tester.PumpWidget(BuildWidget(new NavigationBar(
            destinations:
            [
                .. TwoDestinations(),
                new NavigationDestination(icon: new Icon(Icons.Bookmark), label: "Bookmark", enabled: false),
            ],
            onDestinationSelected: i => selectedIndex = i,
            selectedIndex: selectedIndex)));

        tester.Tap(Find.Text("AC"));
        Assert.Equal(0, selectedIndex);
        tester.Tap(Find.Text("Alarm"));
        Assert.Equal(1, selectedIndex);
        tester.Tap(Find.Text("Bookmark"));
        Assert.Equal(1, selectedIndex);
    }

    [Fact]
    public void NavigationBarRespectsOverlayColorInActivePressedHoveredStates()
    {
        using var strategy = new HighlightStrategyScope(FocusHighlightStrategy.AlwaysTraditional);
        using var tester = new FrameworkDartTester();
        var hoverColor = new Color(0xff0000ff);
        var focusColor = new Color(0xff00ffff);
        var pressedColor = new Color(0xffff00ff);
        var overlayColor = WidgetStateProperty<Color?>.ResolveWith(states =>
            states.Contains(WidgetState.Hovered) ? hoverColor
            : states.Contains(WidgetState.Focused) ? focusColor
            : states.Contains(WidgetState.Pressed) ? pressedColor
            : Colors.Transparent);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomNavigationBar: new RepaintBoundary(
            child: new NavigationBar(overlayColor: overlayColor, destinations: TwoDestinations())))));

        TestGesture gesture = tester.CreateGesture(PointerDeviceKind.Mouse);
        gesture.AddPointer();
        Offset target = tester.GetCenter(Find.ByType<NavigationIndicator>().Last);
        gesture.MoveTo(target);
        tester.PumpAndSettle();
        RenderObject inkFeatures = InkFeatures(tester);
        PaintAssert.Paints(inkFeatures, PaintPattern.Paints.Circle(color: hoverColor));

        gesture.Down(target);
        tester.PumpAndSettle();
        PaintAssert.Paints(inkFeatures, PaintPattern.Paints.Circle().Circle(color: pressedColor));
        gesture.Up();
        tester.PumpAndSettle();

        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.PumpAndSettle();
        PaintAssert.Paints(inkFeatures, PaintPattern.Paints.Circle().Circle(color: focusColor));
    }

    [Fact]
    public void LabelPaddingOverridesNavigationDestinationLabelPadding()
    {
        using var tester = new FrameworkDartTester();
        EdgeInsetsGeometry labelPadding = EdgeInsets.All(8);
        Widget Bar(EdgeInsetsGeometry? padding = null) => new MaterialApp(home: new Scaffold(
            bottomNavigationBar: new NavigationBar(labelPadding: padding, destinations: TwoDestinations())));

        tester.PumpWidget(Bar());
        Assert.Equal(EdgeInsets.Only(top: 4), LabelPadding(tester, "AC"));
        Assert.Equal(EdgeInsets.Only(top: 4), LabelPadding(tester, "Alarm"));

        tester.PumpWidget(Bar(labelPadding));
        Assert.Equal(labelPadding, LabelPadding(tester, "AC"));
        Assert.Equal(labelPadding, LabelPadding(tester, "Alarm"));
    }

    [Fact]
    public void DestinationIconDoesNotRebuildWhenTapped()
    {
        using var tester = new FrameworkDartTester();
        int builds = 0;
        StateSetter setState = null!;
        int selectedIndex = 0;
        NavigationDestination[] destinations =
        [
            new NavigationDestination(icon: new Icon(Icons.AcUnit), label: "AC"),
            new NavigationDestination(icon: new Builder(_ =>
            {
                builds += 1;
                return new Icon(Icons.AccessAlarm);
            }), label: "Alarm"),
        ];
        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomNavigationBar: new StatefulBuilder((_, setter) =>
        {
            setState = setter;
            return new NavigationBar(
                selectedIndex: selectedIndex,
                destinations: destinations,
                onDestinationSelected: i => setState(() => selectedIndex = i));
        }))));
        int initialBuilds = builds;

        tester.Tap(Find.Text("Alarm"));
        tester.PumpAndSettle();
        Assert.Equal(1, selectedIndex);
        Assert.Equal(initialBuilds, builds);
    }

    [Fact]
    public void LabelTextStyleOverridesNavigationDestinationLabelTextStyle()
    {
        using var tester = new FrameworkDartTester();
        var theme = new ThemeData();
        ColorScheme colors = theme.ColorScheme;
        Widget Bar(IWidgetStateProperty<TextStyle?>? labelTextStyle = null) => new MaterialApp(
            theme: theme,
            home: new Scaffold(bottomNavigationBar: new NavigationBar(
                labelTextStyle: labelTextStyle,
                destinations:
                [
                    new NavigationDestination(icon: new Icon(Icons.Home), label: "Home"),
                    new NavigationDestination(icon: new Icon(Icons.Settings), label: "Settings"),
                    new NavigationDestination(enabled: false, icon: new Icon(Icons.Bookmark), label: "Bookmark"),
                ])));

        void Expect(string text, double fontSize, Color color)
        {
            Assert.Equal(fontSize, LabelStyle(tester, text).FontSize);
            Assert.Equal(color, LabelStyle(tester, text).Color);
        }

        tester.PumpWidget(Bar());
        Expect("Home", 12.0, colors.OnSurface);
        Expect("Settings", 12.0, colors.OnSurfaceVariant);
        Expect("Bookmark", 12.0, colors.OnSurfaceVariant.WithOpacity(0.38));

        var selected = new TextStyle(FontSize: 15, Color: new Color(0xFF00FF00));
        var unselected = new TextStyle(FontSize: 15, Color: new Color(0xFF0000FF));
        var disabled = new TextStyle(FontSize: 16, Color: new Color(0xFFFF0000));
        tester.PumpWidget(Bar(WidgetStateProperty<TextStyle?>.ResolveWith(states =>
            states.Contains(WidgetState.Disabled) ? disabled
            : states.Contains(WidgetState.Selected) ? selected
            : unselected)));
        Expect("Home", 15, selected.Color!);
        Expect("Settings", 15, unselected.Color!);
        Expect("Bookmark", 16, disabled.Color!);
    }

    [Fact]
    public void MaintainBottomViewPaddingCanConsumeBottomMediaQueryPadding()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Directionality(TextDirection.Ltr, new MediaQuery(
            data: new MediaQueryData(Padding: EdgeInsets.Only(bottom: 40)),
            child: new Scaffold(bottomNavigationBar: new NavigationBar(
                maintainBottomViewPadding: true,
                destinations: TwoDestinations()))))));
        Assert.Equal(0, tester.FirstWidget<Padding>(Find.ByType<Padding>()).Insets.Resolve(TextDirection.Ltr).Bottom);
    }

    [Fact]
    public void NavigationBarDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: SizedBox.Shrink(
            child: new NavigationBar(destinations: TwoDestinations())))));
        Assert.Equal(new Size(0, 0), tester.GetSize(Find.ByType<NavigationBar>()));
    }

    // Regression test for https://github.com/flutter/flutter/issues/180359: the indicator's `Ink` paints on the
    // bar's material, which must repaint on every tick of an index changed without a pointer.
    [DebugOnlyFact]
    public void IndicatorRepaintsTheMaterialWhenTheIndexChangesProgrammatically()
    {
        using var tester = new FrameworkDartTester();
        Widget Bar(int selectedIndex) => BuildWidget(new NavigationBar(
            selectedIndex: selectedIndex,
            destinations: TwoDestinations()));

        tester.PumpWidget(Bar(0));
        RenderObject inkFeatures = tester.RenderObject<RenderObject>(Find.Descendant(
            of: Find.ByType<NavigationBar>(),
            matching: Find.ByTypeName("InkFeatures")).First);
        tester.PumpWidget(Bar(1));
        tester.Pump(Ms(50), EnginePhase.Build);
        Assert.True(inkFeatures.DebugNeedsPaint);
        tester.PumpAndSettle();
    }
}
