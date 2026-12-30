using Plumix.Foundation;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/loading_indicator_theme_test.dart (material_ui 1.14.0)

[Collection(SchedulerTestCollection.Name)]
public sealed class LoadingIndicatorThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    private static Finder IndicatorFinder => Find.ByType<LoadingIndicator>();

    [Fact(DisplayName = "LoadingIndicatorThemeData copyWith, ==, hashCode")]
    public void LoadingIndicatorThemeDataCopyWithHashCode()
    {
        Assert.Equal(new LoadingIndicatorThemeData().CopyWith(), new LoadingIndicatorThemeData());
        Assert.Equal(
            new LoadingIndicatorThemeData().CopyWith().GetHashCode(),
            new LoadingIndicatorThemeData().GetHashCode());

        var data = new LoadingIndicatorThemeData(
            Color: new Color(0xFFFFFFF0),
            ContainerColor: new Color(0xFFFFFFF1),
            ContainerShape: new CircleBorder(),
            Constraints: BoxConstraints.TightFor(width: 24, height: 24));
        Assert.Equal(data, data.CopyWith());
        Assert.Equal(data.GetHashCode(), data.CopyWith().GetHashCode());

        var otherData = new LoadingIndicatorThemeData(
            Color: new Color(0xFFFFFFF2),
            ContainerColor: new Color(0xFFFFFFF3),
            ContainerShape: new StadiumBorder(),
            Constraints: BoxConstraints.TightFor(width: 32, height: 32));
        Assert.Equal(otherData, data.CopyWith(
            color: otherData.Color,
            containerColor: otherData.ContainerColor,
            containerShape: otherData.ContainerShape,
            constraints: otherData.Constraints));
        Assert.NotEqual(data.CopyWith(color: otherData.Color), data);
        Assert.NotEqual(data.CopyWith(containerColor: otherData.ContainerColor), data);
        Assert.NotEqual(data.CopyWith(containerShape: otherData.ContainerShape), data);
        Assert.NotEqual(data.CopyWith(constraints: otherData.Constraints), data);
    }

    [Fact(DisplayName = "LoadingIndicatorThemeData lerp special cases")]
    public void LoadingIndicatorThemeDataLerpSpecialCases()
    {
        Assert.Null(LoadingIndicatorThemeData.Lerp(null, null, 0));
        var data = new LoadingIndicatorThemeData();
        Assert.Same(data, LoadingIndicatorThemeData.Lerp(data, data, 0.5));
    }

    [Fact(DisplayName = "LoadingIndicatorThemeData lerp")]
    public void LoadingIndicatorThemeDataLerp()
    {
        var a = new LoadingIndicatorThemeData(
            Color: new Color(0xFF000000),
            ContainerColor: new Color(0xFF000000),
            ContainerShape: new RoundedRectangleBorder(),
            Constraints: BoxConstraints.TightFor(width: 20, height: 20));
        var b = new LoadingIndicatorThemeData(
            Color: new Color(0xFFFFFFFF),
            ContainerColor: new Color(0xFFFFFFFF),
            ContainerShape: new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(10))),
            Constraints: BoxConstraints.TightFor(width: 40, height: 40));

        LoadingIndicatorThemeData lerped = LoadingIndicatorThemeData.Lerp(a, b, 0.5)!;
        AssertSameColor(new Color(0xFF7F7F7F), lerped.Color);
        AssertSameColor(new Color(0xFF7F7F7F), lerped.ContainerColor);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(5))),
            lerped.ContainerShape);
        Assert.Equal(BoxConstraints.TightFor(width: 30, height: 30), lerped.Constraints);
    }

    [Fact(DisplayName = "LoadingIndicatorThemeData defaults")]
    public void LoadingIndicatorThemeDataDefaults()
    {
        var themeData = new LoadingIndicatorThemeData();
        Assert.Null(themeData.Color);
        Assert.Null(themeData.ContainerColor);
        Assert.Null(themeData.ContainerShape);
        Assert.Null(themeData.Constraints);

        Assert.Equal(themeData, new ThemeData().LoadingIndicatorTheme);
    }

    [DebugOnlyFact(DisplayName = "Default LoadingIndicatorThemeData debugFillProperties")]
    public void DefaultLoadingIndicatorThemeDataDebugFillProperties()
    {
        var builder = new DiagnosticPropertiesBuilder();
        new LoadingIndicatorThemeData().DebugFillProperties(builder);
        Assert.Empty(DescriptionOf(builder));
    }

    [DebugOnlyFact(DisplayName = "LoadingIndicatorThemeData implements debugFillProperties")]
    public void LoadingIndicatorThemeDataImplementsDebugFillProperties()
    {
        var builder = new DiagnosticPropertiesBuilder();
        new LoadingIndicatorThemeData(
            Color: new Color(0xFFFFFFF0),
            ContainerColor: new Color(0xFFFFFFF1),
            ContainerShape: new CircleBorder(),
            Constraints: BoxConstraints.TightFor(width: 24, height: 24)).DebugFillProperties(builder);

        Assert.Equal(
            [
                $"color: {new Color(0xFFFFFFF0)}",
                $"containerColor: {new Color(0xFFFFFFF1)}",
                "containerShape: CircleBorder(BorderSide(width: 0.0, style: none))",
                "constraints: BoxConstraints(w=24.0, h=24.0)",
            ],
            DescriptionOf(builder));
    }

    [Fact(DisplayName = "LoadingIndicatorTheme.of falls back to ThemeData.loadingIndicatorTheme")]
    public void LoadingIndicatorThemeOfFallsBackToThemeDataLoadingIndicatorTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new LoadingIndicatorThemeData(Color: new Color(0xFFFFFFF0));
        var localThemeData = new LoadingIndicatorThemeData(Color: new Color(0xFFFFFFF1));

        LoadingIndicatorThemeData? globalTheme = null;
        LoadingIndicatorThemeData? localTheme = null;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(loadingIndicatorTheme: themeData),
            home: new Column(children:
            [
                new Builder(context =>
                {
                    globalTheme = LoadingIndicatorTheme.Of(context);
                    return new SizedBox();
                }),
                new LoadingIndicatorTheme(
                    data: localThemeData,
                    child: new Builder(context =>
                    {
                        localTheme = LoadingIndicatorTheme.Of(context);
                        return new SizedBox();
                    })),
            ])));

        Assert.Equal(themeData, globalTheme);
        Assert.Equal(localThemeData, localTheme);
    }

    [Fact(DisplayName = "LoadingIndicatorTheme.wrap")]
    public void LoadingIndicatorThemeWrap()
    {
        using FrameworkDartTester tester = CreateTester();
        var color = new Color(0xFFFFFFF0);
        Widget indicator = new Center(child: new LoadingIndicator(value: 0.5));
        BuildContext themedContext = null!;

        tester.PumpWidget(new MaterialApp(home: new LoadingIndicatorTheme(
            data: new LoadingIndicatorThemeData(Color: color),
            child: new Builder(context =>
            {
                themedContext = context;
                return new SizedBox();
            }))));

        // A route is built under the Navigator, outside of the LoadingIndicatorTheme, unless the theme is captured.
        _ = Navigator.Of(themedContext).Push(new MaterialPageRoute<object?>(
            builder: _ => InheritedTheme.CaptureAll(themedContext, indicator)));
        tester.PumpAndSettle();
        PaintAssert.Paints(IndicatorFinder, PaintPattern.Paints.Path(color: color));

        Navigator.Of(themedContext).Pop();
        tester.PumpAndSettle();

        _ = Navigator.Of(themedContext).Push(new MaterialPageRoute<object?>(builder: _ => indicator));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            IndicatorFinder,
            PaintPattern.Paints.Path(color: new ThemeData().ColorScheme.Primary));
    }

    [Fact(DisplayName = "LoadingIndicator repaints when the LoadingIndicatorTheme changes")]
    public void LoadingIndicatorRepaintsWhenTheLoadingIndicatorThemeChanges()
    {
        using FrameworkDartTester tester = CreateTester();
        var color = new Color(0xFFFFFFF0);
        var otherColor = new Color(0xFFFFFFF1);
        // The indicator is the same instance, so it is only rebuilt when the theme notifies it of the change.
        var indicator = new LoadingIndicator(value: 0.5);

        Widget BuildFrame(Color frameColor) => new MaterialApp(home: new Center(child: new LoadingIndicatorTheme(
            data: new LoadingIndicatorThemeData(Color: frameColor),
            child: indicator)));

        CustomPainter PainterOf() => tester
            .Widget<CustomPaint>(Find.Descendant(of: IndicatorFinder, matching: Find.ByType<CustomPaint>()))
            .Painter!;

        tester.PumpWidget(BuildFrame(color));
        CustomPainter painter = PainterOf();
        PaintAssert.Paints(IndicatorFinder, PaintPattern.Paints.Path(color: color));

        tester.PumpWidget(BuildFrame(otherColor));
        Assert.True(PainterOf().ShouldRepaint(painter));
        PaintAssert.Paints(IndicatorFinder, PaintPattern.Paints.Path(color: otherColor));
    }

    [Fact(DisplayName = "LoadingIndicatorTheme overrides the default colors and shape")]
    public void LoadingIndicatorThemeOverridesTheDefaultColorsAndShape()
    {
        using FrameworkDartTester tester = CreateTester();
        var color = new Color(0xFFFFFFF0);
        var containerColor = new Color(0xFFFFFFF1);
        var containerShape = new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(8)));

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(loadingIndicatorTheme: new LoadingIndicatorThemeData(
                Color: color,
                ContainerColor: containerColor,
                ContainerShape: containerShape)),
            home: new Center(child: new Row(
                mainAxisSize: MainAxisSize.Min,
                children: [new LoadingIndicator(value: 0.5), LoadingIndicator.Contained(value: 0.5)]))));

        AssertContainer(tester, containerColor, containerShape);
        PaintAssert.Paints(IndicatorFinder.First, PaintPattern.Paints.Path(color: color));
        PaintAssert.Paints(IndicatorFinder.Last, PaintPattern.Paints.Path(color: color));
    }

    [Fact(DisplayName = "LoadingIndicatorTheme overrides the default constraints")]
    public void LoadingIndicatorThemeOverridesTheDefaultConstraints()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(loadingIndicatorTheme: new LoadingIndicatorThemeData(
                Constraints: BoxConstraints.TightFor(width: 24, height: 24))),
            home: new Center(child: new Row(
                mainAxisSize: MainAxisSize.Min,
                children:
                [
                    new LoadingIndicator(),
                    LoadingIndicator.Contained(),
                    new LoadingIndicator(constraints: BoxConstraints.TightFor(width: 32, height: 32)),
                ]))));

        Assert.Equal(new Size(24, 24), tester.GetSize(IndicatorFinder.At(0)));
        Assert.Equal(new Size(24, 24), tester.GetSize(IndicatorFinder.At(1)));
        Assert.Equal(new Size(32, 32), tester.GetSize(IndicatorFinder.At(2)));
    }

    [Fact(DisplayName = "Local LoadingIndicatorTheme takes precedence over ThemeData")]
    public void LocalLoadingIndicatorThemeTakesPrecedenceOverThemeData()
    {
        using FrameworkDartTester tester = CreateTester();
        var localColor = new Color(0xFFFFFFF1);
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                loadingIndicatorTheme: new LoadingIndicatorThemeData(Color: new Color(0xFFFFFFF0))),
            home: new Center(child: new LoadingIndicatorTheme(
                data: new LoadingIndicatorThemeData(Color: localColor),
                child: new LoadingIndicator(value: 0.5)))));

        PaintAssert.Paints(IndicatorFinder, PaintPattern.Paints.Path(color: localColor));
    }

    [Fact(DisplayName = "LoadingIndicator properties take precedence over the theme")]
    public void LoadingIndicatorPropertiesTakePrecedenceOverTheTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var color = new Color(0xFFFFFFF2);
        var containerColor = new Color(0xFFFFFFF3);
        var containerShape = new CircleBorder();

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(loadingIndicatorTheme: new LoadingIndicatorThemeData(
                Color: new Color(0xFFFFFFF0),
                ContainerColor: new Color(0xFFFFFFF1),
                ContainerShape: new RoundedRectangleBorder())),
            home: new Center(child: LoadingIndicator.Contained(
                value: 0.5,
                color: color,
                containerColor: containerColor,
                containerShape: containerShape))));

        AssertContainer(tester, containerColor, containerShape);
        PaintAssert.Paints(IndicatorFinder, PaintPattern.Paints.Path(color: color));
    }

    private static void AssertContainer(FrameworkDartTester tester, Color color, ShapeBorder shape)
    {
        var decoration = (ShapeDecoration)tester.Widget<DecoratedBox>(Find.Descendant(
            of: IndicatorFinder,
            matching: Find.ByType<DecoratedBox>())).Decoration;
        Assert.Equal(color, decoration.Color);
        Assert.Equal(shape, decoration.Shape);
    }
}
