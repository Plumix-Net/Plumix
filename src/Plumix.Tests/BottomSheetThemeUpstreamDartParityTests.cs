using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/bottom_sheet_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class BottomSheetThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "BottomSheetThemeData copyWith, ==, hashCode basics")]
    public void BottomSheetThemeDataCopyWithHashCodeBasics()
    {
        Assert.Equal(new BottomSheetThemeData().CopyWith(), new BottomSheetThemeData());
        Assert.Equal(new BottomSheetThemeData().CopyWith().GetHashCode(), new BottomSheetThemeData().GetHashCode());
    }

    [Fact(DisplayName = "BottomSheetThemeData lerp special cases")]
    public void BottomSheetThemeDataLerpSpecialCases()
    {
        Assert.Null(BottomSheetThemeData.Lerp(null, null, 0));
        var data = new BottomSheetThemeData();
        Assert.True(ReferenceEquals(BottomSheetThemeData.Lerp(data, data, 0.5), data));
    }

    [Fact(DisplayName = "BottomSheetThemeData lerp special cases")]
    public void BottomSheetThemeDataLerpSpecialCases2()
    {
        Assert.Null(BottomSheetThemeData.Lerp(null, null, 0));
        var data = new BottomSheetThemeData();
        Assert.True(ReferenceEquals(BottomSheetThemeData.Lerp(data, data, 0.5), data));
    }

    [Fact(DisplayName = "BottomSheetThemeData null fields by default")]
    public void BottomSheetThemeDataNullFieldsByDefault()
    {
        var bottomSheetTheme = new BottomSheetThemeData();
        Assert.Null(bottomSheetTheme.BackgroundColor);
        Assert.Null(bottomSheetTheme.ShadowColor);
        Assert.Null(bottomSheetTheme.Elevation);
        Assert.Null(bottomSheetTheme.Shape);
        Assert.Null(bottomSheetTheme.ClipBehavior);
        Assert.Null(bottomSheetTheme.Constraints);
        Assert.Null(bottomSheetTheme.DragHandleColor);
        Assert.Null(bottomSheetTheme.DragHandleSize);
    }

    [DebugOnlyFact(DisplayName = "Default BottomSheetThemeData debugFillProperties")]
    public void DefaultBottomSheetThemeDataDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new BottomSheetThemeData().DebugFillProperties(builder);

        List<string> description = DescriptionOf(builder);

        Assert.Equal(new List<string>(), description);
    }

    [DebugOnlyFact(DisplayName = "BottomSheetThemeData implements debugFillProperties")]
    public void BottomSheetThemeDataImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new BottomSheetThemeData(
            BackgroundColor: new Color(0xFFFFFFFF),
            Elevation: 2.0,
            ShadowColor: new Color(0xFF00FFFF),
            Shape: new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(2.0))),
            ClipBehavior: Clip.AntiAlias,
            Constraints: new BoxConstraints(MinWidth: 200, MaxWidth: 640),
            DragHandleColor: new Color(0xFFFFFFFF),
            DragHandleSize: new Size(20, 20)).DebugFillProperties(builder);

        List<string> description = DescriptionOf(builder);

        Assert.Equal(
            new List<string> {
                $"backgroundColor: {new Color(0xffffffff)}",
                "elevation: 2.0",
                $"shadowColor: {new Color(0xff00ffff)}",
                "shape: RoundedRectangleBorder(BorderSide(width: 0.0, style: none), BorderRadius.circular(2.0))",
                $"dragHandleColor: {new Color(0xffffffff)}",
                "dragHandleSize: Size(20.0, 20.0)",
                "clipBehavior: Clip.antiAlias",
                "constraints: BoxConstraints(200.0<=w<=640.0, 0.0<=h<=Infinity)"
             },
            description);
    }

    [Fact(DisplayName = "Material3 - Passing no BottomSheetThemeData returns defaults")]
    public void Material3PassingNoBottomSheetThemeDataReturnsDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new BottomSheet(
            onClosing: () => { },
            builder: _ =>
            {
                return new Container();
            }))));

        Material.Material material = tester.Widget<Material.Material>(Find.Descendant(
            of: Find.ByType<BottomSheet>(),
            matching: Find.ByType<Material.Material>()));

        ThemeData theme = Theme.Of(tester.Element(Find.ByType<Scaffold>()));
        Assert.Equal(theme.ColorScheme.SurfaceContainerLow, material.Color);
        Assert.Equal(1.0, material.Elevation);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.Vertical(top: Radius.Circular(28.0))),
            material.Shape);
        Assert.Equal(Clip.None, material.ClipBehavior);
    }

    [Fact(DisplayName = "Material2 - Passing no BottomSheetThemeData returns defaults")]
    public void Material2PassingNoBottomSheetThemeDataReturnsDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(body: new BottomSheet(
                onClosing: () => { },
                builder: _ =>
                {
                    return new Container();
                }))));

        Material.Material material = tester.Widget<Material.Material>(Find.Descendant(
            of: Find.ByType<BottomSheet>(),
            matching: Find.ByType<Material.Material>()));
        Assert.Null(material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Null(material.Shape);
        Assert.Equal(Clip.None, material.ClipBehavior);
    }

    [Fact(DisplayName = "BottomSheet uses values from BottomSheetThemeData")]
    public void BottomSheetUsesValuesFromBottomSheetThemeData()
    {
        using FrameworkDartTester tester = CreateTester();
        BottomSheetThemeData bottomSheetTheme = BottomSheetTheme();

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(bottomSheetTheme: bottomSheetTheme),
            home: new Scaffold(body: new BottomSheet(
                onClosing: () => { },
                builder: _ =>
                {
                    return new Container();
                }))));

        Material.Material material = tester.Widget<Material.Material>(Find.Descendant(
            of: Find.ByType<BottomSheet>(),
            matching: Find.ByType<Material.Material>()));
        Assert.Equal(bottomSheetTheme.BackgroundColor, material.Color);
        Assert.Equal(bottomSheetTheme.Elevation, material.Elevation);
        Assert.Equal(bottomSheetTheme.Shape, material.Shape);
        Assert.Equal(bottomSheetTheme.ClipBehavior, material.ClipBehavior);
    }

    [Fact(DisplayName = "BottomSheet widget properties take priority over theme")]
    public void BottomSheetWidgetPropertiesTakePriorityOverTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        Color backgroundColor = MaterialColors.Purple;
        Color shadowColor = MaterialColors.Blue;
        double elevation = 7.0;
        ShapeBorder shape = new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(9.0)));
        Clip clipBehavior = Clip.HardEdge;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(bottomSheetTheme: BottomSheetTheme()),
            home: new Scaffold(body: new BottomSheet(
                backgroundColor: backgroundColor,
                shadowColor: shadowColor,
                elevation: elevation,
                shape: shape,
                clipBehavior: Clip.HardEdge,
                onClosing: () => { },
                builder: _ =>
                {
                    return new Container();
                }))));

        Material.Material material = tester.Widget<Material.Material>(Find.Descendant(
            of: Find.ByType<BottomSheet>(),
            matching: Find.ByType<Material.Material>()));
        Assert.Equal(backgroundColor, material.Color);
        Assert.Equal(shadowColor, material.ShadowColor);
        Assert.Equal(elevation, material.Elevation);
        Assert.Equal(shape, material.Shape);
        Assert.Equal(clipBehavior, material.ClipBehavior);
    }

    [Fact(DisplayName = "Modal bottom sheet-specific parameters are used for modal bottom sheets")]
    public void ModalBottomSheetSpecificParametersAreUsedForModalBottomSheets()
    {
        using FrameworkDartTester tester = CreateTester();
        double modalElevation = 5.0;
        double persistentElevation = 7.0;
        Color modalBackgroundColor = MaterialColors.Yellow;
        Color modalBarrierColor = MaterialColors.Blue;
        Color persistentBackgroundColor = MaterialColors.Red;
        var bottomSheetTheme = new BottomSheetThemeData(
            Elevation: persistentElevation,
            ModalElevation: modalElevation,
            BackgroundColor: persistentBackgroundColor,
            ModalBackgroundColor: modalBackgroundColor,
            ModalBarrierColor: modalBarrierColor);

        tester.PumpWidget(BottomSheetWithElevations(bottomSheetTheme));
        tester.Tap(Find.Text("Show Modal"));
        tester.PumpAndSettle();

        Material.Material material = tester.Widget<Material.Material>(Find.Descendant(
            of: Find.ByType<BottomSheet>(),
            matching: Find.ByType<Material.Material>()));
        Assert.Equal(modalElevation, material.Elevation);
        Assert.Equal(modalBackgroundColor, material.Color);

        ModalBarrier modalBarrier = tester.Widget<ModalBarrier>(Find.ByType<ModalBarrier>().Last);
        Assert.Equal(modalBarrierColor, modalBarrier.Color);
    }

    [Fact(DisplayName =
        "General bottom sheet parameters take priority over modal bottom sheet-specific parameters for "
        + "persistent bottom sheets")]
    public void GeneralBottomSheetParametersTakePriorityOverModalBottomSheetSpecificParametersForPersisten()
    {
        using FrameworkDartTester tester = CreateTester();
        double modalElevation = 5.0;
        double persistentElevation = 7.0;
        Color modalBackgroundColor = MaterialColors.Yellow;
        Color persistentBackgroundColor = MaterialColors.Red;
        var bottomSheetTheme = new BottomSheetThemeData(
            Elevation: persistentElevation,
            ModalElevation: modalElevation,
            BackgroundColor: persistentBackgroundColor,
            ModalBackgroundColor: modalBackgroundColor);

        tester.PumpWidget(BottomSheetWithElevations(bottomSheetTheme));
        tester.Tap(Find.Text("Show Persistent"));
        tester.PumpAndSettle();

        Material.Material material = tester.Widget<Material.Material>(Find.Descendant(
            of: Find.ByType<BottomSheet>(),
            matching: Find.ByType<Material.Material>()));
        Assert.Equal(persistentElevation, material.Elevation);
        Assert.Equal(persistentBackgroundColor, material.Color);
    }

    [Fact(DisplayName = "Material3 - Modal bottom sheet-specific parameters don't apply to persistent bottom sheets")]
    public void Material3ModalBottomSheetSpecificParametersDonTApplyToPersistentBottomSheets()
    {
        using FrameworkDartTester tester = CreateTester();
        double modalElevation = 5.0;
        Color modalBackgroundColor = MaterialColors.Yellow;
        var bottomSheetTheme = new BottomSheetThemeData(
            ModalElevation: modalElevation,
            ModalBackgroundColor: modalBackgroundColor);

        tester.PumpWidget(BottomSheetWithElevations(bottomSheetTheme));
        tester.Tap(Find.Text("Show Persistent"));
        tester.PumpAndSettle();

        Material.Material material = tester.Widget<Material.Material>(Find.Descendant(
            of: Find.ByType<BottomSheet>(),
            matching: Find.ByType<Material.Material>()));
        Assert.Equal(1.0, material.Elevation);
        ThemeData theme = Theme.Of(tester.Element(Find.ByType<Scaffold>()));
        Assert.Equal(theme.ColorScheme.SurfaceContainerLow, material.Color);
    }

    [Fact(DisplayName = "Material2 - Modal bottom sheet-specific parameters don't apply to persistent bottom sheets")]
    public void Material2ModalBottomSheetSpecificParametersDonTApplyToPersistentBottomSheets()
    {
        using FrameworkDartTester tester = CreateTester();
        double modalElevation = 5.0;
        Color modalBackgroundColor = MaterialColors.Yellow;
        var bottomSheetTheme = new BottomSheetThemeData(
            ModalElevation: modalElevation,
            ModalBackgroundColor: modalBackgroundColor);

        tester.PumpWidget(BottomSheetWithElevations(bottomSheetTheme, useMaterial3: false));
        tester.Tap(Find.Text("Show Persistent"));
        tester.PumpAndSettle();

        Material.Material material = tester.Widget<Material.Material>(Find.Descendant(
            of: Find.ByType<BottomSheet>(),
            matching: Find.ByType<Material.Material>()));
        Assert.Equal(0.0, material.Elevation);
        Assert.Null(material.Color);
    }

    [Fact(DisplayName = "Modal bottom sheets respond to theme changes")]
    public void ModalBottomSheetsRespondToThemeChanges()
    {
        using FrameworkDartTester tester = CreateTester();
        double lightElevation = 5.0;
        double darkElevation = 3.0;
        Color lightBackgroundColor = MaterialColors.Green;
        Color darkBackgroundColor = MaterialColors.Grey;
        Color lightShadowColor = MaterialColors.Blue;
        Color darkShadowColor = MaterialColors.Purple;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(bottomSheetTheme: new BottomSheetThemeData(
                Elevation: lightElevation,
                BackgroundColor: lightBackgroundColor,
                ShadowColor: lightShadowColor)),
            darkTheme: (ThemeData.Dark with
            {
                BottomSheetTheme = new BottomSheetThemeData(
                    Elevation: darkElevation,
                    BackgroundColor: darkBackgroundColor,
                    ShadowColor: darkShadowColor)
            }),
            home: new Scaffold(body: new Builder(builder: context =>
            {
                return new Column(children: [
                    new RawMaterialButton(
                        child: new Text("Show Modal"),
                        onPressed: () =>
                        {
                            MaterialBottomSheets.ShowModalBottomSheet<object?>(
                                context: context,
                                builder: _ =>
                                {
                                    return new Text("This is a modal bottom sheet.");
                                });
                        })
                ]);
            }))));
        tester.Tap(Find.Text("Show Modal"));
        tester.PumpAndSettle();

        Material.Material lightMaterial = tester.Widget<Material.Material>(Find.Descendant(
            of: Find.ByType<BottomSheet>(),
            matching: Find.ByType<Material.Material>()));
        Assert.Equal(lightElevation, lightMaterial.Elevation);
        Assert.Equal(lightBackgroundColor, lightMaterial.Color);
        Assert.Equal(lightShadowColor, lightMaterial.ShadowColor);

        // Simulate the user changing to dark theme
        tester.Binding.PlatformDispatcher.PlatformBrightnessTestValue = Brightness.Dark;
        tester.PumpAndSettle();

        Material.Material darkMaterial = tester.Widget<Material.Material>(Find.Descendant(
            of: Find.ByType<BottomSheet>(),
            matching: Find.ByType<Material.Material>()));
        Assert.Equal(darkElevation, darkMaterial.Elevation);
        Assert.Equal(darkBackgroundColor, darkMaterial.Color);
        Assert.Equal(darkShadowColor, darkMaterial.ShadowColor);
    }

    private static Widget BottomSheetWithElevations(BottomSheetThemeData bottomSheetTheme, bool useMaterial3 = true)
    {
        return new MaterialApp(
            theme: new ThemeData(bottomSheetTheme: bottomSheetTheme, useMaterial3: useMaterial3),
            home: new Scaffold(body: new Builder(builder: context =>
            {
                return new Column(children: [
                    new RawMaterialButton(
                        child: new Text("Show Modal"),
                        onPressed: () =>
                        {
                            MaterialBottomSheets.ShowModalBottomSheet<object?>(
                                context: context,
                                builder: _ =>
                                {
                                    return new Text("This is a modal bottom sheet.");
                                });
                        }),
                    new RawMaterialButton(
                        child: new Text("Show Persistent"),
                        onPressed: () =>
                        {
                            MaterialBottomSheets.ShowBottomSheet(
                                context: context,
                                builder: _ =>
                                {
                                    return new Text("This is a persistent bottom sheet.");
                                });
                        })
                ]);
            })));
    }

    private static BottomSheetThemeData BottomSheetTheme()
    {
        return new BottomSheetThemeData(
            BackgroundColor: MaterialColors.Orange,
            Elevation: 12.0,
            Shape: new BeveledRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(12))),
            ClipBehavior: Clip.AntiAlias);
    }
}
