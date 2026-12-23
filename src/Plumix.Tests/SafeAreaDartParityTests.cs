using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/safe_area_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SafeAreaDartParityTests
{
    [Fact(DisplayName = "SafeArea SafeArea - basic")]
    public void SafeAreaBasic()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(Padding: EdgeInsets.All(20.0)),
            child: new SafeArea(left: false, child: new Placeholder())));
        Assert.Equal(new Offset(0.0, 20.0), tester.GetTopLeft(Find.ByType<Placeholder>()));
        Assert.Equal(new Offset(780.0, 580.0), tester.GetBottomRight(Find.ByType<Placeholder>()));
    }

    [Fact(DisplayName = "SafeArea SafeArea - with minimums")]
    public void SafeAreaWithMinimums()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(Padding: EdgeInsets.All(20.0)),
            child: new SafeArea(
                top: false,
                minimum: EdgeInsets.FromLTRB(0.0, 10.0, 20.0, 30.0),
                child: new Placeholder())));
        Assert.Equal(new Offset(20.0, 10.0), tester.GetTopLeft(Find.ByType<Placeholder>()));
        Assert.Equal(new Offset(780.0, 570.0), tester.GetBottomRight(Find.ByType<Placeholder>()));
    }

    [Fact(DisplayName = "SafeArea SafeArea - nested")]
    public void SafeAreaNested()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(Padding: EdgeInsets.All(20.0)),
            child: new SafeArea(top: false, child: new SafeArea(right: false, child: new Placeholder()))));
        Assert.Equal(new Offset(20.0, 20.0), tester.GetTopLeft(Find.ByType<Placeholder>()));
        Assert.Equal(new Offset(780.0, 580.0), tester.GetBottomRight(Find.ByType<Placeholder>()));
    }

    [Fact(DisplayName = "SafeArea SafeArea - changing")]
    public void SafeAreaChanging()
    {
        using var tester = new FrameworkDartTester();
        Widget child = new SafeArea(
            bottom: false,
            child: new SafeArea(left: false, bottom: false, child: new Placeholder()));
        tester.PumpWidget(new MediaQuery(data: new MediaQueryData(Padding: EdgeInsets.All(20.0)), child: child));
        Assert.Equal(new Offset(20.0, 20.0), tester.GetTopLeft(Find.ByType<Placeholder>()));
        Assert.Equal(new Offset(780.0, 600.0), tester.GetBottomRight(Find.ByType<Placeholder>()));
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(Padding: EdgeInsets.Only(left: 100.0, top: 30.0, bottom: 40.0)),
            child: child));
        Assert.Equal(new Offset(100.0, 30.0), tester.GetTopLeft(Find.ByType<Placeholder>()));
        Assert.Equal(new Offset(800.0, 600.0), tester.GetBottomRight(Find.ByType<Placeholder>()));
    }

    [DebugOnlyFact(DisplayName = "SafeArea SafeArea - properties")]
    public void SafeAreaProperties()
    {
        using var tester = new FrameworkDartTester();
        var child = new SafeArea(right: false, bottom: false, child: new Container());
        var properties = new DiagnosticPropertiesBuilder();
        child.DebugFillProperties(properties);

        Assert.True(properties.Properties.Any(n => n is FlagProperty && n.ToString() == "avoid left padding"));
        Assert.False(properties.Properties.Any(n => n is FlagProperty && n.ToString() == "avoid right padding"));
        Assert.True(properties.Properties.Any(n => n is FlagProperty && n.ToString() == "avoid top padding"));
        Assert.False(properties.Properties.Any(n => n is FlagProperty && n.ToString() == "avoid bottom padding"));
    }

    private static Widget Boilerplate(Widget child)
    {
        return new Localizations(
            locale: new Locale("en", "us"),
            delegates: [DefaultWidgetsLocalizations.Delegate],
            child: new Directionality(textDirection: TextDirection.Ltr, child: child));
    }

    [Fact(DisplayName =
        "SafeArea SafeArea maintains bottom viewPadding when specified for consumed bottom padding SafeArea alone.")]
    public void SafeAreaAlone()
    {
        using var tester = new FrameworkDartTester();
        Widget child = Boilerplate(new SafeArea(
            maintainBottomViewPadding: true,
            child: new Column(children: [new Expanded(child: new Placeholder())])));

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(
                Padding: EdgeInsets.Symmetric(vertical: 20.0),
                ViewPadding: EdgeInsets.Only(bottom: 20.0)),
            child: child));
        Offset initialPoint = tester.GetCenter(Find.ByType<Placeholder>());
        // Consume bottom padding - as if by the keyboard opening
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(
                Padding: EdgeInsets.Only(top: 20.0),
                ViewPadding: EdgeInsets.Only(bottom: 20.0),
                ViewInsets: EdgeInsets.Only(bottom: 300.0)),
            child: child));
        Offset finalPoint = tester.GetCenter(Find.ByType<Placeholder>());
        Assert.Equal(finalPoint, initialPoint);
    }

    [Fact(DisplayName =
        "SafeArea SafeArea maintains bottom viewPadding when specified for consumed bottom padding SafeArea "
        + "alone - partial ViewInsets consume Padding")]
    public void SafeAreaAlonePartialViewInsetsConsumePadding()
    {
        using var tester = new FrameworkDartTester();
        Widget child = Boilerplate(new SafeArea(
            maintainBottomViewPadding: true,
            child: new Column(children: [new Expanded(child: new Placeholder())])));

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(ViewPadding: EdgeInsets.Only(bottom: 20.0)),
            child: child));
        Offset initialPoint = tester.GetCenter(Find.ByType<Placeholder>());
        // Consume bottom padding - as if by the keyboard opening
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(
                ViewPadding: EdgeInsets.Only(bottom: 20.0),
                ViewInsets: EdgeInsets.Only(bottom: 10.0)),
            child: child));
        Offset finalPoint = tester.GetCenter(Find.ByType<Placeholder>());
        Assert.Equal(finalPoint, initialPoint);
    }

    [Fact(DisplayName =
        "SafeArea SafeArea maintains bottom viewPadding when specified for consumed bottom padding SafeArea "
        + "with nested fixed-size container")]
    public void SafeAreaWithNestedFixedSizeContainer()
    {
        using var tester = new FrameworkDartTester();
        Widget child = Boilerplate(new SafeArea(
            maintainBottomViewPadding: true,
            child: SizedBox.Expand(child: new Column(children: [new Expanded(child: new Placeholder())]))));

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(
                Padding: EdgeInsets.Symmetric(vertical: 20.0),
                ViewPadding: EdgeInsets.Only(bottom: 20.0)),
            child: child));
        Offset initialPoint = tester.GetCenter(Find.ByType<Placeholder>());
        // Consume bottom padding - as if by the keyboard opening
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(
                Padding: EdgeInsets.Only(top: 20.0),
                ViewPadding: EdgeInsets.Only(bottom: 20.0),
                ViewInsets: EdgeInsets.Only(bottom: 300.0)),
            child: child));
        Offset finalPoint = tester.GetCenter(Find.ByType<Placeholder>());
        Assert.Equal(finalPoint, initialPoint);
    }

    [Fact(DisplayName =
        "SafeArea SafeArea maintains bottom viewPadding when specified for consumed bottom padding SafeArea "
        + "with nested fixed-size container - partial ViewInsets consume Padding")]
    public void SafeAreaWithNestedFixedSizeContainerPartialViewInsetsConsumePadding()
    {
        using var tester = new FrameworkDartTester();
        Widget child = Boilerplate(new SafeArea(
            maintainBottomViewPadding: true,
            child: SizedBox.Expand(child: new Column(children: [new Expanded(child: new Placeholder())]))));

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(ViewPadding: EdgeInsets.Only(bottom: 20.0)),
            child: child));
        Offset initialPoint = tester.GetCenter(Find.ByType<Placeholder>());
        // Consume bottom padding - as if by the keyboard opening
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(
                ViewPadding: EdgeInsets.Only(bottom: 20.0),
                ViewInsets: EdgeInsets.Only(bottom: 10.0)),
            child: child));
        Offset finalPoint = tester.GetCenter(Find.ByType<Placeholder>());
        Assert.Equal(finalPoint, initialPoint);
    }

    private static Widget BuildWidget(EdgeInsets mediaPadding, Widget sliver)
    {
        ViewportOffset offset = null!;
        FrameworkDartTester.RequireCurrent().AddTearDown(() => offset.Dispose());

        return new MediaQuery(
            data: new MediaQueryData(Padding: mediaPadding),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Viewport(
                    offset: offset = ViewportOffset.Fixed(0.0),
                    slivers:
                    [
                        new SliverToBoxAdapter(child: new SizedBox(
                            width: 800.0,
                            height: 100.0,
                            child: new Text("before"))),
                        sliver,
                        new SliverToBoxAdapter(child: new SizedBox(
                            width: 800.0,
                            height: 100.0,
                            child: new Text("after"))),
                    ])));
    }

    private static void Verify(FrameworkDartTester tester, List<Rect> expectedRects)
    {
        List<Rect> testAnswers = tester.RenderObjectList<RenderBox>(Find.ByType<SizedBox>()).Select(target =>
        {
            Offset topLeft = target.LocalToGlobal(Offset.Zero);
            Offset bottomRight = target.LocalToGlobal(target.Size.BottomRight(Offset.Zero));
            return Rect.FromPoints(topLeft, bottomRight);
        }).ToList();
        Assert.Equal(expectedRects, testAnswers);
    }

    [Fact(DisplayName = "SliverSafeArea SliverSafeArea - basic")]
    public void SliverSafeAreaBasic()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildWidget(
            EdgeInsets.All(20.0),
            new SliverSafeArea(
                left: false,
                sliver: new SliverToBoxAdapter(child: new SizedBox(
                    width: 800.0,
                    height: 100.0,
                    child: new Text("padded"))))));
        Verify(
            tester,
            [
                Rect.FromLTWH(0.0, 0.0, 800.0, 100.0),
                Rect.FromLTWH(0.0, 120.0, 780.0, 100.0),
                Rect.FromLTWH(0.0, 240.0, 800.0, 100.0),
            ]);
    }

    [Fact(DisplayName = "SliverSafeArea SliverSafeArea - basic")]
    public void SliverSafeAreaSliverSafeAreaBasic()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildWidget(
            EdgeInsets.All(20.0),
            new SliverSafeArea(
                top: false,
                minimum: EdgeInsets.FromLTRB(0.0, 10.0, 20.0, 30.0),
                sliver: new SliverToBoxAdapter(child: new SizedBox(
                    width: 800.0,
                    height: 100.0,
                    child: new Text("padded"))))));
        Verify(
            tester,
            [
                Rect.FromLTWH(0.0, 0.0, 800.0, 100.0),
                Rect.FromLTWH(20.0, 110.0, 760.0, 100.0),
                Rect.FromLTWH(0.0, 240.0, 800.0, 100.0),
            ]);
    }

    [Fact(DisplayName = "SliverSafeArea SliverSafeArea - nested")]
    public void SliverSafeAreaNested()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildWidget(
            EdgeInsets.All(20.0),
            new SliverSafeArea(
                top: false,
                sliver: new SliverSafeArea(
                    right: false,
                    sliver: new SliverToBoxAdapter(child: new SizedBox(
                        width: 800.0,
                        height: 100.0,
                        child: new Text("padded")))))));
        Verify(
            tester,
            [
                Rect.FromLTWH(0.0, 0.0, 800.0, 100.0),
                Rect.FromLTWH(20.0, 120.0, 760.0, 100.0),
                Rect.FromLTWH(0.0, 240.0, 800.0, 100.0),
            ]);
    }

    [Fact(DisplayName = "SliverSafeArea SliverSafeArea - changing")]
    public void SliverSafeAreaChanging()
    {
        using var tester = new FrameworkDartTester();
        Widget sliver = new SliverSafeArea(
            bottom: false,
            sliver: new SliverSafeArea(
                left: false,
                bottom: false,
                sliver: new SliverToBoxAdapter(child: new SizedBox(
                    width: 800.0,
                    height: 100.0,
                    child: new Text("padded")))));
        tester.PumpWidget(BuildWidget(EdgeInsets.All(20.0), sliver));
        Verify(
            tester,
            [
                Rect.FromLTWH(0.0, 0.0, 800.0, 100.0),
                Rect.FromLTWH(20.0, 120.0, 760.0, 100.0),
                Rect.FromLTWH(0.0, 220.0, 800.0, 100.0),
            ]);

        tester.PumpWidget(BuildWidget(EdgeInsets.Only(left: 100.0, top: 30.0, bottom: 40.0), sliver));
        Verify(
            tester,
            [
                Rect.FromLTWH(0.0, 0.0, 800.0, 100.0),
                Rect.FromLTWH(100.0, 130.0, 700.0, 100.0),
                Rect.FromLTWH(0.0, 230.0, 800.0, 100.0),
            ]);
    }

    [DebugOnlyFact(DisplayName = "SliverSafeArea - properties")]
    public void SliverSafeAreaProperties()
    {
        using var tester = new FrameworkDartTester();
        var child = new SliverSafeArea(
            right: false,
            bottom: false,
            sliver: new SliverToBoxAdapter(child: new SizedBox(
                width: 800.0,
                height: 100.0,
                child: new Text("padded"))));
        var properties = new DiagnosticPropertiesBuilder();
        child.DebugFillProperties(properties);

        Assert.True(properties.Properties.Any(n => n is FlagProperty && n.ToString() == "avoid left padding"));
        Assert.False(properties.Properties.Any(n => n is FlagProperty && n.ToString() == "avoid right padding"));
        Assert.True(properties.Properties.Any(n => n is FlagProperty && n.ToString() == "avoid top padding"));
        Assert.False(properties.Properties.Any(n => n is FlagProperty && n.ToString() == "avoid bottom padding"));
    }
}
