using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.PageTransitionTestHelpers;
using static Plumix.Tests.SemanticsMatchers;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/bottom_navigation_bar_test.dart (material_ui 1.11.1): the scenarios
// MaterialBottomNavigationBarTests does not cover. Goldens are skipped; the shifting background transition they
// show is asserted on the canvas calls instead.

[Collection(SchedulerTestCollection.Name)]
public sealed class BottomNavigationBarDartParityTests
{
    private const double BarHeight = 56.0;

    private static BottomNavigationBarItem Item(string label, IconData? icon = null) =>
        new(icon: new Icon(icon ?? Icons.AcUnit), label: label);

    private static BottomNavigationBarItem[] TwoItems() => [Item("A"), Item("B", Icons.BatteryAlert)];

    private static Widget App(
        Widget bar,
        bool useMaterial3 = true,
        TextDirection textDirection = TextDirection.Ltr) => new MaterialApp(
        theme: new ThemeData(useMaterial3: useMaterial3),
        home: new Directionality(textDirection, new Scaffold(bottomNavigationBar: bar)));

    [Theory]
    [InlineData(BottomNavigationBarType.Fixed)]
    [InlineData(BottomNavigationBarType.Shifting)]
    public void DoesNotGrowWithTextScaleFactor(BottomNavigationBarType type)
    {
        using var tester = new FrameworkDartTester();
        double? defaultHeight = null;
        foreach (double scale in new[] { 1.0, 2.0 })
        {
            tester.PumpWidget(new MaterialApp(home: new MediaQuery(
                data: new MediaQueryData(TextScaler: TextScaler.Linear(scale)),
                child: new Scaffold(bottomNavigationBar: new BottomNavigationBar(type: type, items: TwoItems())))));
            double height = tester.GetSize(Find.ByType<BottomNavigationBar>()).Height;
            // kBottomNavigationBarHeight is a minimum dimension.
            Assert.True(height >= BarHeight);
            defaultHeight ??= height;
            Assert.Equal(defaultHeight.Value, height);
        }
    }

    [Fact]
    public void ActionSizeFollowsTheShiftingSelection()
    {
        using var tester = new FrameworkDartTester();
        Widget Bar(int currentIndex) => App(new BottomNavigationBar(
            currentIndex: currentIndex,
            type: BottomNavigationBarType.Shifting,
            items: TwoItems()));

        void Expect(double first, double second)
        {
            Finds.NWidgets(Find.ByType<InkResponse>(), 2);
            Assert.Equal(first, tester.GetSize(Find.ByType<InkResponse>().At(0)).Width);
            Assert.Equal(second, tester.GetSize(Find.ByType<InkResponse>().At(1)).Width);
        }

        tester.PumpWidget(Bar(0));
        Expect(480, 320);
        tester.PumpWidget(Bar(1));
        tester.Pump(Ms(200));
        Expect(320, 480);
    }

    [Theory]
    [InlineData(BottomNavigationBarType.Fixed)]
    [InlineData(BottomNavigationBarType.Shifting)]
    public void InheritsShadowedAppTheme(BottomNavigationBarType type)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(brightness: Brightness.Light),
            home: new Theme(
                data: new ThemeData(brightness: Brightness.Dark),
                child: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
                    type: type,
                    items: [.. TwoItems(), Item("Time"), Item("Add")])))));
        tester.Tap(Find.Text("B"));
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(Brightness.Dark, Theme.Of(tester.Element(Find.Text("B"))).Brightness);
    }

    [Theory]
    [InlineData(false, 14.0, 14.0, 56.0, 56.0)]
    [InlineData(true, 14.25, 20.0, 56.25, 80.0)]
    public void ShowsTooltipsWithTextScalingOnLongPress(
        bool useMaterial3,
        double width,
        double height,
        double scaledWidth,
        double scaledHeight)
    {
        using var tester = new FrameworkDartTester();
        Widget Build(TextScaler textScaler) => new MediaQuery(
            data: new MediaQueryData(TextScaler: textScaler),
            child: new MaterialApp(
                theme: new ThemeData(useMaterial3: useMaterial3),
                home: new Navigator(onGenerateRoute: _ => new MaterialPageRoute(_ => new Scaffold(
                    bottomNavigationBar: new BottomNavigationBar(items:
                    [
                        new BottomNavigationBarItem(label: "A", tooltip: "A", icon: new Icon(Icons.AcUnit)),
                        Item("B"),
                    ]))))));

        tester.PumpWidget(Build(TextScaler.NoScaling));
        tester.LongPress(Find.Text("A"));
        Finds.NWidgets(Find.Text("A"), 2);
        Assert.Equal(new Size(width, height), tester.GetSize(Find.Text("A").Last));
        tester.PumpAndSettle(TimeSpan.FromSeconds(2));

        tester.PumpWidget(Build(TextScaler.Linear(4.0)));
        tester.LongPress(Find.Text("A"));
        Assert.Equal(new Size(scaledWidth, scaledHeight), tester.GetSize(Find.Text("A").Last));
        tester.PumpAndSettle(TimeSpan.FromSeconds(2));
    }

    [Fact]
    public void LimitsWidthOfTilesWithLongLabels()
    {
        using var tester = new FrameworkDartTester();
        string longA = new('A', 300);
        string longB = new('B', 300);
        tester.PumpWidget(App(new BottomNavigationBar(items: [Item(longA), Item(longB)])));
        Assert.True(tester.GetSize(Find.ByType<BottomNavigationBar>()).Height >= BarHeight);
        Assert.Equal(400.0, tester.GetSize(Find.Text(longA)).Width);
        Assert.Equal(400.0, tester.GetSize(Find.Text(longB)).Width);
    }

    [Fact]
    public void Material2_PaintsCircles()
    {
        using var tester = new FrameworkDartTester();
        Widget Build(TextDirection textDirection) => App(
            new BottomNavigationBar(items: TwoItems()),
            useMaterial3: false,
            textDirection);

        tester.PumpWidget(Build(TextDirection.Ltr));
        RenderObject box = tester.RenderObject<RenderObject>(Find.ByType<BottomNavigationBar>());
        PaintAssert.DoesNotPaint(box, PaintPattern.Paints.Circle());

        tester.Tap(Find.Text("A"));
        tester.Pump();
        tester.Pump(Ms(20));
        PaintAssert.Paints(box, PaintPattern.Paints.Circle(x: 200.0));

        tester.Tap(Find.Text("B"));
        tester.Pump();
        tester.Pump(Ms(20));
        PaintAssert.Paints(box, PaintPattern.Paints.Circle(x: 200.0).Translate(x: 400.0).Circle(x: 200.0));

        // Now we flip the directionality and verify that the circles switch positions.
        tester.PumpWidget(Build(TextDirection.Rtl));
        PaintAssert.Paints(box, PaintPattern.Paints
            .Translate().Save().Translate(x: 400.0).Circle(x: 200.0).Restore().Circle(x: 200.0));

        tester.Tap(Find.Text("A"));
        tester.Pump();
        tester.Pump(Ms(20));
        PaintAssert.Paints(box, PaintPattern.Paints
            .Translate(x: 0.0, y: 0.0)
            .Save().Translate(x: 400.0).Circle(x: 200.0).Restore()
            .Circle(x: 200.0)
            .Translate(x: 400.0).Circle(x: 200.0));
        tester.PumpAndSettle();
    }

    [Theory]
    [InlineData(BottomNavigationBarType.Fixed, true)]
    [InlineData(BottomNavigationBarType.Shifting, true)]
    [InlineData(BottomNavigationBarType.Fixed, false)]
    [InlineData(BottomNavigationBarType.Shifting, false)]
    public void Semantics(BottomNavigationBarType type, bool showLabels)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(App(new BottomNavigationBar(
            type: type,
            showSelectedLabels: showLabels ? null : false,
            showUnselectedLabels: showLabels ? null : false,
            items: [Item("AC"), Item("Alarm"), Item("Hot Tub")])));
        string[] labels = ["AC", "Alarm", "Hot Tub"];
        for (int i = 0; i < labels.Length; i++)
        {
            ExpectSemantics(tester.GetSemantics(Find.Text(labels[i])), MatchesSemantics(
                label: $"{labels[i]}\nTab {i + 1} of 3",
                textDirection: TextDirection.Ltr,
                isButton: true,
                isFocusable: true,
                isSelected: i == 0,
                hasSelectedState: true,
                hasTapAction: true,
                hasFocusAction: true));
        }
    }

    [Fact]
    public void ChangingTheSelectedItemsBackgroundColorUpdatesTheBar()
    {
        using var tester = new FrameworkDartTester();
        foreach (Color color in new Color[] { Colors.Red, Colors.Green })
        {
            tester.PumpWidget(App(new BottomNavigationBar(
                type: BottomNavigationBarType.Shifting,
                items:
                [
                    new BottomNavigationBarItem(
                        label: "Page 1",
                        backgroundColor: color,
                        icon: new Icon(Icons.Dashboard)),
                    new BottomNavigationBarItem(
                        label: "Page 2",
                        backgroundColor: color,
                        icon: new Icon(Icons.Menu)),
                ])));
            tester.PumpAndSettle();
            Assert.Equal(color, tester.Widget<Material.Material>(Find.Descendant(
                of: Find.ByType<BottomNavigationBar>(),
                matching: Find.ByWidgetPredicate(widget =>
                    widget is Material.Material { Type: MaterialType.Canvas }))).Color);
        }
    }

    [Theory]
    [InlineData(TextDirection.Ltr)]
    [InlineData(TextDirection.Rtl)]
    public void ShiftingBackgroundColorTransitionPaintsAGrowingCircle(TextDirection textDirection)
    {
        using var tester = new FrameworkDartTester();
        BottomNavigationBarItem[] items =
        [
            new BottomNavigationBarItem(
                label: "Red",
                backgroundColor: Colors.Red,
                icon: new Icon(Icons.Dashboard)),
            new BottomNavigationBarItem(
                label: "Green",
                backgroundColor: Colors.Green,
                icon: new Icon(Icons.Menu)),
        ];
        Widget Bar(int currentIndex) => App(
            new BottomNavigationBar(type: BottomNavigationBarType.Shifting, currentIndex: currentIndex, items: items),
            textDirection: textDirection);

        tester.PumpWidget(Bar(0));
        tester.PumpWidget(Bar(1));
        RenderObject splashes = tester.RenderObject<RenderObject>(Find.ByWidgetPredicate(widget =>
            widget is CustomPaint { Painter: BottomNavigationBarRadialPainter }));
        double lastRadius = 0;
        for (int i = 0; i < 6; i++)
        {
            tester.Pump(Ms(30));
            CanvasCall circle = PaintRecording.Record(splashes).First(call => call.Method == "drawCircle");
            Assert.Equal(Colors.Green.Value, circle.Color!.Value);
            Assert.True(circle.Radius > lastRadius);
            Assert.Equal(
                tester.GetSize(Find.ByType<BottomNavigationBar>()).Height / 2,
                circle.Center!.Value.Dy);
            // The center follows the growing tile: 4/5 of the way at the start, 7/10 when it has 3/5 of the width.
            double leading = textDirection == TextDirection.Ltr
                ? circle.Center!.Value.Dx
                : 800 - circle.Center!.Value.Dx;
            Assert.InRange(leading, 560 - 1e-9, 640);
            lastRadius = circle.Radius!.Value;
        }

        tester.PumpAndSettle();
        PaintAssert.DoesNotPaint(splashes, PaintPattern.Paints.Circle(color: Colors.Green));
        Assert.Equal(Colors.Green, tester.FirstWidget<Material.Material>(Find.Descendant(
            of: Find.ByType<BottomNavigationBar>(),
            matching: Find.ByType<Material.Material>())).Color);
    }

    [DebugOnlyFact]
    public void ChangesMouseCursorWhenTheTileIsHoveredOver()
    {
        using var tester = new FrameworkDartTester();
        Widget Bar(MouseCursor? mouseCursor) => App(new MouseRegion(
            cursor: SystemMouseCursors.Forbidden,
            child: new BottomNavigationBar(mouseCursor: mouseCursor, items: TwoItems())));

        tester.PumpWidget(Bar(SystemMouseCursors.Text));
        TestGesture gesture = tester.CreateGesture(PointerDeviceKind.Mouse);
        gesture.AddPointer(tester.GetCenter(Find.Text("A")));
        tester.PumpAndSettle();
        Assert.Equal(
            SystemMouseCursors.Text,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));

        // Test default cursor.
        tester.PumpWidget(Bar(null));
        Assert.Equal(
            SystemMouseCursors.Click,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
    }

    [Theory]
    [InlineData(true, null)]
    [InlineData(false, null)]
    [InlineData(true, BottomNavigationBarLandscapeLayout.Centered)]
    [InlineData(false, BottomNavigationBarLandscapeLayout.Centered)]
    [InlineData(true, BottomNavigationBarLandscapeLayout.Linear)]
    [InlineData(false, BottomNavigationBarLandscapeLayout.Linear)]
    public void Layout(bool useMaterial3, BottomNavigationBarLandscapeLayout? layout)
    {
        using var tester = new FrameworkDartTester();
        bool linear = layout == BottomNavigationBarLandscapeLayout.Linear;
        double iconWidth = linear ? 100 : 200;
        double iconHeight = linear ? 20 : 10;
        var icon0 = new ValueKey<string>("icon0");
        var icon1 = new ValueKey<string>("icon1");
        tester.PumpWidget(App(
            new BottomNavigationBar(
                landscapeLayout: layout,
                items:
                [
                    new BottomNavigationBarItem(
                        icon: new SizedBox(key: icon0, width: iconWidth, height: iconHeight),
                        label: "Title0"),
                    new BottomNavigationBarItem(
                        icon: new SizedBox(key: icon1, width: iconWidth, height: iconHeight),
                        label: "Title1"),
                ]),
            useMaterial3));
        Assert.Equal(
            Rect.FromLTRB(0, 600 - BarHeight, 800, 600),
            tester.GetRect(Find.ByType<BottomNavigationBar>()));

        double labelHeight = useMaterial3 ? 20 : 14;
        double contentHeight = linear ? Math.Max(iconHeight, labelHeight) : iconHeight + labelHeight;
        double contentTop = 600 - BarHeight + ((BarHeight - contentHeight) / 2);
        Size label = tester.GetSize(Find.Text("Title0"));
        double itemWidth = layout == BottomNavigationBarLandscapeLayout.Centered ? 300 : 400;
        double left = layout == BottomNavigationBarLandscapeLayout.Centered ? 100 : 0;
        for (int i = 0; i < 2; i++)
        {
            double center = left + (itemWidth * (i + 0.5));
            double iconLeft = linear ? center - ((iconWidth + 8 + label.Width) / 2) : center - (iconWidth / 2);
            double labelLeft = linear ? iconLeft + iconWidth + 8 : center - (label.Width / 2);
            double labelTop = linear ? contentTop + ((contentHeight - labelHeight) / 2) : contentTop + iconHeight;
            Assert.Equal(
                Rect.FromLTWH(iconLeft, contentTop, iconWidth, iconHeight),
                tester.GetRect(Find.ByKey(i == 0 ? icon0 : icon1)));
            if (i == 0)
            {
                // The layout of the unselected item's label is slightly different; not checking that here.
                Assert.Equal(
                    Rect.FromLTWH(labelLeft, labelTop, label.Width, labelHeight),
                    tester.GetRect(Find.Text("Title0")));
            }
        }
    }

    [Fact]
    public void LinearLandscapeLayoutLabelsDoNotOverflow()
    {
        using var tester = new FrameworkDartTester(logicalSize: new Size(540, 340));
        tester.PumpWidget(App(new BottomNavigationBar(
            type: BottomNavigationBarType.Fixed,
            landscapeLayout: BottomNavigationBarLandscapeLayout.Linear,
            items:
            [
                Item("Home Challenges"),
                Item("Daily Challenges"),
                Item("Awards Challenges"),
                Item("Statistics Challenges"),
            ])));
        Assert.Null(tester.TakeException());
        Assert.True(tester.GetSize(Find.Text("Statistics Challenges")).Width <= 135 - 24 - 8);
    }

    [Fact]
    public void ItemKeysArePassedThrough()
    {
        using var tester = new FrameworkDartTester();
        var key1 = new ValueKey<string>("key1");
        var key2 = new ValueKey<string>("key2");
        tester.PumpWidget(App(new BottomNavigationBar(items:
        [
            new BottomNavigationBarItem(key: key1, icon: new Icon(Icons.FavoriteBorder), label: "Favorite"),
            new BottomNavigationBarItem(key: key2, icon: new Icon(Icons.AccessAlarm), label: "Alarm"),
        ])));
        Finds.OneWidget(Find.ByKey(key1));
        Finds.OneWidget(Find.ByKey(key2));
    }

    [Fact]
    public void RendersAtZeroSize()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: SizedBox.Shrink(
            child: new Scaffold(bottomNavigationBar: new BottomNavigationBar(items: [Item("X"), Item("Y")]))))));
        Assert.True(tester.GetSize(Find.Text("X")).IsEmpty);
    }
}
