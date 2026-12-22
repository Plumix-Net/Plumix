using Plumix.Foundation;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using Path = Plumix.UI.Path;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/bottom_app_bar_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class BottomAppBarDartParityTests
{
    private static readonly Finder TheBar = Find.ByType<BottomAppBar>();
    private static readonly Finder TheFab = Find.ByType<FloatingActionButton>();

    private static FloatingActionButton DisabledFab() => new(onPressed: null, child: new Icon(Icons.Add));

    private static PhysicalShape FirstShape(FrameworkDartTester tester) =>
        tester.Widget<PhysicalShape>(Find.ByType<PhysicalShape>().At(0));

    private static PhysicalShape BarShape(FrameworkDartTester tester) =>
        tester.Widget<PhysicalShape>(Find.Descendant(of: TheBar, matching: Find.ByType<PhysicalShape>()));

    private static Path RectPath(Size size)
    {
        var path = new Path();
        path.AddRect(Offset.Zero & size);
        return path;
    }

    private static Path NotchedPath(Size bar, Size fab, double margin)
    {
        double fabLeft = (bar.Width / 2.0) - (fab.Width / 2.0) - margin;
        // Dart's expected path has `fabLeft + fabSize.width + margin` here, one margin short of the real notch; its
        // random sample points happen to miss the difference.
        double fabRight = fabLeft + fab.Width + (2.0 * margin);
        double fabBottom = margin + (fab.Height / 2.0);

        var path = new Path();
        path.MoveTo(0.0, 0.0);
        path.LineTo(fabLeft, 0.0);
        path.LineTo(fabLeft, fabBottom);
        path.LineTo(fabRight, fabBottom);
        path.LineTo(fabRight, 0.0);
        path.LineTo(bar.Width, 0.0);
        path.LineTo(bar.Width, bar.Height);
        path.LineTo(0.0, bar.Height);
        path.Close();
        return path;
    }

    private static void ExpectCachedPath(FrameworkDartTester tester, Path expected)
    {
        Path actual = tester.State<ShapeListenerState>(Find.ByType<ShapeListener>()).Cache.Value!;
        Rect area = (Offset.Zero & tester.GetSize(TheBar)).Inflate(5.0);
        Assert.Null(PathMatchers.CoversSameAreaAs(actual, expected, area));
    }

    [Fact]
    public void Material3_ShadowEffectIsNotDoubled()
    {
        using var tester = new FrameworkDartTester();
        RenderingDebug.DisableShadows = false;
        try
        {
            tester.PumpWidget(new MaterialApp(home: new Scaffold(
                bottomNavigationBar: new BottomAppBar(elevation: 1.0, shadowColor: MaterialColors.Black))));

            PaintAssert.Paints(TheBar, PaintPattern.Paints.Shadow(color: MaterialColors.Black, elevation: 1.0));
            Assert.Equal(1, tester.RecordPaint(TheBar).CountCalls("drawShadow"));
        }
        finally
        {
            RenderingDebug.DisableShadows = true;
        }
    }

    [Fact]
    public void Material3_OnlyOneLayerWithColorIsPainted()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            bottomNavigationBar: new BottomAppBar(color: MaterialColors.Black45, elevation: 0.0))));

        Finder finder = Find.Descendant(
            of: TheBar,
            matching: Find.ByWidgetPredicate(widget => widget is PhysicalShape or PhysicalModel));
        var shape = Assert.IsType<PhysicalShape>(Assert.Single(tester.WidgetList<Widget>(finder)));
        Assert.Equal(MaterialColors.Black45, shape.Color);
    }

    [Fact]
    public void NoOverlapWithFloatingActionButton()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            floatingActionButton: new FloatingActionButton(onPressed: null),
            bottomNavigationBar: new ShapeListener(new BottomAppBar(child: new SizedBox(height: 100.0))))));

        ExpectCachedPath(tester, RectPath(tester.GetSize(TheBar)));
    }

    [Fact]
    public void CustomPadding()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: ColorScheme.Light()),
            home: new Scaffold(body: new Align(
                alignment: Alignment.BottomCenter,
                child: new BottomAppBar(
                    padding: EdgeInsets.All(10.0),
                    child: new ColoredBox(
                        color: MaterialColors.Green,
                        child: new SizedBox(width: 300.0, height: 60.0)))))));

        Assert.Equal(EdgeInsets.All(10.0), tester.Widget<BottomAppBar>(TheBar).Padding);
        Assert.Equal(
            Rect.FromLTRB(250.0, 530.0, 550.0, 590.0),
            tester.GetRect(Find.Descendant(of: TheBar, matching: Find.ByType<ColoredBox>())));
        Assert.Equal(Rect.FromLTRB(240.0, 520.0, 560.0, 600.0), tester.GetRect(TheBar));
    }

    [Fact]
    public void Material2_ColorDefaultsToTheThemeAndTheWidgetOverridesIt()
    {
        using var tester = new FrameworkDartTester();
        Widget Build(BottomAppBar bar) => new MaterialApp(
            theme: new ThemeData(
                useMaterial3: false,
                bottomAppBarTheme: new BottomAppBarThemeData(Color: new Color(0xFFFFFF00))),
            home: new Scaffold(floatingActionButton: new FloatingActionButton(onPressed: null),
                bottomNavigationBar: bar));

        tester.PumpWidget(Build(new BottomAppBar()));
        Assert.Equal(new Color(0xFFFFFF00), FirstShape(tester).Color);

        tester.PumpWidget(Build(new BottomAppBar(color: new Color(0xFF0000FF))));
        Assert.Equal(new Color(0xFF0000FF), FirstShape(tester).Color);
        Assert.Null(tester.Widget<Material.Material>(Find.ByType<Material.Material>().At(1)).Color);
    }

    [Fact]
    public void Material3_ColorOverridesThemeColorAndTheShadowIsTransparent()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(bottomAppBarTheme: new BottomAppBarThemeData(Color: new Color(0xFFFFFF00))),
            home: new Scaffold(
                floatingActionButton: new FloatingActionButton(onPressed: null),
                bottomNavigationBar: new BottomAppBar(
                    color: new Color(0xFF0000FF),
                    surfaceTintColor: MaterialColors.Transparent))));

        Assert.Equal(new Color(0xFF0000FF), BarShape(tester).Color);
        Assert.Equal(MaterialColors.Transparent, BarShape(tester).ShadowColor);
    }

    [Fact]
    public void Material2_DarkThemeAppliesAnElevationOverlayColor()
    {
        using var tester = new FrameworkDartTester();
        ColorScheme scheme = ColorScheme.Dark();
        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(useMaterial3: false, colorScheme: scheme),
            home: new Scaffold(bottomNavigationBar: new BottomAppBar(color: scheme.Surface))));

        // For the default dark theme the overlay color for elevation 8 is 0xFF2D2D2D.
        ColorMatchers.AssertSameColorAs(new Color(0xFF2D2D2D), FirstShape(tester).Color);
    }

    [Fact]
    public void Material3_DarkThemeDoesNotApplyAnElevationOverlayColor()
    {
        using var tester = new FrameworkDartTester();
        ColorScheme scheme = ColorScheme.Dark();
        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: scheme),
            home: new Scaffold(bottomNavigationBar: new BottomAppBar(color: scheme.SurfaceContainer))));

        Color overlay = ElevationOverlay.ApplySurfaceTint(scheme.SurfaceContainer, scheme.SurfaceTint, 3.0);
        Assert.NotEqual(overlay, FirstShape(tester).Color);
        Assert.Equal(scheme.SurfaceContainer, FirstShape(tester).Color);
    }

    [Fact]
    public void DefaultsFollowTheMaterialVersion()
    {
        using var tester = new FrameworkDartTester();
        Widget Build(ThemeData theme) => new MaterialApp(
            theme: theme,
            home: new Scaffold(bottomNavigationBar: new BottomAppBar(child: new SizedBox(height: 20.0))));

        tester.PumpWidget(Build(new ThemeData()));
        Assert.Equal(3.0, BarShape(tester).Elevation);
        Assert.Equal(new ThemeData().ColorScheme.SurfaceContainer, BarShape(tester).Color);
        Assert.Equal(80.0, tester.GetSize(TheBar).Height);

        tester.PumpWidget(Build(new ThemeData(useMaterial3: false)));
        tester.PumpAndSettle();
        Assert.Equal(8.0, BarShape(tester).Elevation);
        Assert.Equal(MaterialColors.White, BarShape(tester).Color);
        Assert.Equal(new Color(0xFF000000), BarShape(tester).ShadowColor);
        Assert.Equal(20.0, tester.GetSize(TheBar).Height);

        tester.PumpWidget(Build(new ThemeData(useMaterial3: false, brightness: Brightness.Dark)));
        tester.PumpAndSettle();
        Assert.Equal(
            ElevationOverlay.ApplyOverlay(tester.Element(TheBar), new Color(0xFF424242), 8.0),
            BarShape(tester).Color);
    }

    // This is a regression test for a bug Flutter had where toggling the notch on/off would crash, as the shouldReclip
    // method of ShapeBorderClipper or _BottomAppBarClipper would try an illegal downcast.
    [Fact]
    public void ToggleShapeToNull()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            bottomNavigationBar: new BottomAppBar(shape: new RectangularNotch()))));
        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomNavigationBar: new BottomAppBar())));
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            bottomNavigationBar: new BottomAppBar(shape: new RectangularNotch()))));
        Assert.Null(tester.TakeException());
    }

    [Fact]
    public void NoNotchWhenNotchParamIsNull()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            bottomNavigationBar: new ShapeListener(new BottomAppBar()),
            floatingActionButton: DisabledFab(),
            floatingActionButtonLocation: FloatingActionButtonLocation.CenterDocked)));

        ExpectCachedPath(tester, RectPath(tester.GetSize(TheBar)));
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(6.0)]
    public void NotchWithAndWithoutMargin(double margin)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            bottomNavigationBar: new ShapeListener(new BottomAppBar(
                shape: new RectangularNotch(),
                notchMargin: margin,
                child: new SizedBox(height: 100.0))),
            floatingActionButton: DisabledFab(),
            floatingActionButtonLocation: FloatingActionButtonLocation.CenterDocked)));

        ExpectCachedPath(tester, NotchedPath(tester.GetSize(TheBar), tester.GetSize(TheFab), margin));
    }

    [Theory]
    [InlineData(false, 50.0, 550.0)]
    [InlineData(true, 66.0, 538.0)]
    public void ObservesSafeArea(bool useMaterial3, double x, double y)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: useMaterial3),
            home: new MediaQuery(
                data: new MediaQueryData(Padding: EdgeInsets.All(50.0)),
                child: new Scaffold(bottomNavigationBar: new BottomAppBar(
                    child: new Center(child: new Text("safe")))))));

        Assert.Equal(new Offset(x, y), tester.GetBottomLeft(Find.WidgetWithText<Center>("safe")));
    }

    [Fact]
    public void ClipBehaviorIsPropagated()
    {
        using var tester = new FrameworkDartTester();
        Widget Build(BottomAppBar bar) => new MaterialApp(home: new Scaffold(bottomNavigationBar: bar));

        tester.PumpWidget(Build(new BottomAppBar(
            shape: new RectangularNotch(), notchMargin: 0.0, child: new SizedBox(height: 100.0))));
        Assert.Equal(Clip.None, tester.Widget<PhysicalShape>(Find.ByType<PhysicalShape>()).ClipBehavior);

        tester.PumpWidget(Build(new BottomAppBar(
            shape: new RectangularNotch(),
            notchMargin: 0.0,
            clipBehavior: Clip.AntiAliasWithSaveLayer,
            child: new SizedBox(height: 100.0))));
        Assert.Equal(
            Clip.AntiAliasWithSaveLayer,
            tester.Widget<PhysicalShape>(Find.ByType<PhysicalShape>()).ClipBehavior);
    }

    // Regression test for https://github.com/flutter/flutter/issues/80878
    [Theory]
    [InlineData(false, 50.0)]
    [InlineData(true, 80.0)]
    public void WithShapeWhenScaffoldBottomNavigationBarIsNull(bool useMaterial3, double height)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: useMaterial3),
            home: new Scaffold(
                floatingActionButtonLocation: FloatingActionButtonLocation.CenterFloat,
                floatingActionButton: new FloatingActionButton(
                    backgroundColor: MaterialColors.Green,
                    child: new Icon(Icons.Home),
                    onPressed: () => { }),
                body: new Stack(children:
                [
                    new Container(color: MaterialColors.Amber),
                    new Container(
                        alignment: Alignment.BottomCenter,
                        child: new BottomAppBar(
                            color: MaterialColors.Green,
                            shape: new CircularNotchedRectangle(),
                            child: new Container(height: 50.0))),
                ]))));

        Assert.Equal(Rect.FromLTRB(372.0, 528.0, 428.0, 584.0), tester.GetRect(TheFab));
        Assert.Equal(new Size(800.0, height), tester.GetSize(TheBar));
    }

    // Regression test for https://github.com/flutter/flutter/issues/90024
    [Fact]
    public void NotchWithMarginAndTopPaddingHomeSafeArea()
    {
        using var tester = new FrameworkDartTester();
        tester.View.Padding = FakeViewPadding.Create(top: 128.0 * tester.View.DevicePixelRatio);
        tester.PumpWidget(new MaterialApp(home: new SafeArea(child: new Scaffold(
            bottomNavigationBar: new ShapeListener(new BottomAppBar(
                shape: new RectangularNotch(),
                notchMargin: 6.0,
                child: new SizedBox(height: 100.0))),
            floatingActionButton: DisabledFab(),
            floatingActionButtonLocation: FloatingActionButtonLocation.CenterDocked))));

        ExpectCachedPath(tester, NotchedPath(tester.GetSize(TheBar), tester.GetSize(TheFab), 6.0));
    }

    [Fact]
    public void DoesNotApplyCustomClipperWithoutFab()
    {
        using var tester = new FrameworkDartTester();
        Widget Build(Widget? fab = null) => new MaterialApp(home: new Scaffold(
            floatingActionButtonLocation: FloatingActionButtonLocation.CenterDocked,
            floatingActionButton: fab,
            bottomNavigationBar: new BottomAppBar(
                color: MaterialColors.Green,
                shape: new CircularNotchedRectangle(),
                child: new Container(height: 50.0))));

        tester.PumpWidget(Build(new FloatingActionButton(onPressed: () => { })));
        Assert.IsType<BottomAppBarClipper>(FirstShape(tester).Clipper);

        tester.PumpWidget(Build());
        Assert.IsType<ShapeBorderClipper>(FirstShape(tester).Clipper);
    }

    [Fact]
    public void Material3_AddsBottomPaddingToHeight()
    {
        const double bottomPadding = 35.0;
        using var tester = new FrameworkDartTester();
        double physical = bottomPadding * tester.View.DevicePixelRatio;
        tester.View.Padding = FakeViewPadding.Create(bottom: physical);
        tester.View.ViewPadding = FakeViewPadding.Create(bottom: physical);
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(),
            home: new Scaffold(
                floatingActionButtonLocation: FloatingActionButtonLocation.EndContained,
                floatingActionButton: new FloatingActionButton(onPressed: () => { }),
                bottomNavigationBar: new BottomAppBar(
                    child: new IconButton(icon: new Icon(Icons.Search), onPressed: () => { })))));

        Rect bar = tester.GetRect(TheBar);
        Assert.Equal(80.0 + bottomPadding, bar.Height);

        double barCenter = bar.Top + ((bar.Height - bottomPadding) / 2.0);
        Assert.Equal(barCenter, tester.GetRect(Find.WidgetWithIcon<IconButton>(Icons.Search)).Center.Dy);
        Assert.Equal(barCenter, tester.GetRect(TheFab).Center.Dy);
    }

    [Fact]
    public void RendersAtZeroSize()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            bottomNavigationBar: SizedBox.Shrink(child: new BottomAppBar(child: new Text("X"))))));
        Assert.True(tester.GetSize(Find.Text("X")).IsEmpty);
    }

    [Fact]
    public void RequiresAScaffoldAncestor()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new BottomAppBar()));
        var error = Assert.IsType<FlutterError>(tester.TakeException());
        Assert.StartsWith("Scaffold.geometryOf() called with a context that does not contain a Scaffold.",
            error.Message);
    }

    [Fact]
    public void TheNotchIsNotHitTestable()
    {
        using var tester = new FrameworkDartTester();
        int taps = 0;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            floatingActionButton: DisabledFab(),
            floatingActionButtonLocation: FloatingActionButtonLocation.CenterDocked,
            bottomNavigationBar: new BottomAppBar(
                shape: new CircularNotchedRectangle(),
                padding: EdgeInsets.Zero,
                child: new GestureDetector(
                    behavior: HitTestBehavior.Opaque,
                    onTap: () => taps++,
                    child: SizedBox.Expand())))));

        Rect fab = tester.GetRect(TheFab);
        tester.TapAt(new Offset(fab.Center.Dx, fab.Bottom + 2.0));
        Assert.Equal(0, taps);
        tester.TapAt(new Offset(20.0, 560.0));
        Assert.Equal(1, taps);
    }

    // The bottom app bar clip path computation is only available at paint time. In order to examine the notch path
    // this caching painter looks for a descendant PhysicalShape at paint time and caches the clip path it is using.
    private sealed class ClipCachePainter(BuildContext context) : CustomPainter
    {
        public Path? Value { get; private set; }

        public override void Paint(PaintingContext paintingContext, Size size) =>
            Value = FindPhysicalShapeChild(context)!.Clipper!.GetClip(size);

        private static RenderPhysicalShape? FindPhysicalShapeChild(BuildContext context)
        {
            RenderPhysicalShape? result = null;
            context.VisitChildElements(element =>
            {
                RenderObject renderObject = element.FindRenderObject()!;
                result = renderObject.GetType() == typeof(RenderPhysicalShape)
                    ? (RenderPhysicalShape)renderObject
                    : FindPhysicalShapeChild(element);
            });
            return result;
        }

        public override bool ShouldRepaint(CustomPainter oldDelegate) => true;
    }

    private sealed class ShapeListener(Widget child) : StatefulWidget
    {
        public Widget Child { get; } = child;

        public override State CreateState() => new ShapeListenerState();
    }

    private sealed class ShapeListenerState : State<ShapeListener>
    {
        public ClipCachePainter Cache { get; private set; } = null!;

        public override void DidChangeDependencies()
        {
            base.DidChangeDependencies();
            Cache = new ClipCachePainter(Context);
        }

        public override Widget Build(BuildContext context) =>
            new CustomPaint(painter: Cache, child: Widget.Child);
    }

    private sealed class RectangularNotch : NotchedShape
    {
        public override Path GetOuterPath(Rect host, Rect? guest)
        {
            var path = new Path();
            if (guest is not { } notch)
            {
                path.AddRect(host);
                return path;
            }

            path.MoveTo(host.Left, host.Top);
            path.LineTo(notch.Left, host.Top);
            path.LineTo(notch.Left, notch.Bottom);
            path.LineTo(notch.Right, notch.Bottom);
            path.LineTo(notch.Right, host.Top);
            path.LineTo(host.Right, host.Top);
            path.LineTo(host.Right, host.Bottom);
            path.LineTo(host.Left, host.Bottom);
            path.Close();
            return path;
        }
    }
}
