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

// Dart parity source: cupertino_ui/test/colors_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoColorsUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "== works as expected")]
    public void WorksAsExpected()
    {
        Assert.Equal(
            new CupertinoDynamicColor(
                color: Color0,
                darkColor: Color1,
                elevatedColor: Color2,
                highContrastColor: Color3,
                darkElevatedColor: Color4,
                darkHighContrastColor: Color5,
                highContrastElevatedColor: Color6,
                darkHighContrastElevatedColor: Color7),
            DynamicColor);

        Assert.NotEqual(VibrancyDependentColor1, NotSoDynamicColor1);

        Assert.NotEqual(ContrastDependentColor1, NotSoDynamicColor1);

        Assert.NotEqual(
            new CupertinoDynamicColor(
                color: Color0,
                elevatedColor: Color0,
                highContrastColor: Color0,
                highContrastElevatedColor: Color0,
                darkColor: Color0,
                darkHighContrastColor: Color0,
                darkElevatedColor: Color0,
                darkHighContrastElevatedColor: Color0),
            VibrancyDependentColor1);
    }

    [Fact(DisplayName = "CupertinoDynamicColor.toString() works")]
    public void CupertinoDynamicColorToStringWorks()
    {
        Assert.Contains(
            $"CupertinoDynamicColor(*color = {new Color(0xff000000)}*, "
                + $"darkColor = {new Color(0xff000001)}, "
                + $"highContrastColor = {new Color(0xff000003)}, "
                + $"darkHighContrastColor = {new Color(0xff000005)}, "
                + $"elevatedColor = {new Color(0xff000002)}, "
                + $"darkElevatedColor = {new Color(0xff000004)}, "
                + $"highContrastElevatedColor = {new Color(0xff000006)}, "
                + $"darkHighContrastElevatedColor = {new Color(0xff000007)}",
            DynamicColor.ToString());
        Assert.Contains($"CupertinoDynamicColor(*color = {new Color(0xff000000)}*", NotSoDynamicColor1.ToString());
        Assert.Contains(
            $"CupertinoDynamicColor(*color = {new Color(0xff000001)}*, darkColor = {new Color(0xff000000)}",
            VibrancyDependentColor1.ToString());
        Assert.Contains(
            $"CupertinoDynamicColor(*color = {new Color(0xff000001)}*, highContrastColor = {new Color(0xff000000)}",
            ContrastDependentColor1.ToString());
        Assert.Contains(
            $"CupertinoDynamicColor(*color = {new Color(0xff000001)}*, elevatedColor = {new Color(0xff000000)}",
            ElevationDependentColor1.ToString());

        Assert.Contains(
            $"CupertinoDynamicColor(*color = {new Color(0xff000000)}*, "
                + $"darkColor = {new Color(0xff000001)}, "
                + $"highContrastColor = {new Color(0xff000002)}, "
                + $"darkHighContrastColor = {new Color(0xff000003)}",
            CupertinoDynamicColor.WithBrightnessAndContrast(
                color: Color0,
                darkColor: Color1,
                highContrastColor: Color2,
                darkHighContrastColor: Color3).ToString());
    }

    [Fact(DisplayName = "withVibrancy constructor creates colors that may depend on vibrancy")]
    public void WithVibrancyConstructorCreatesColorsThatMayDependOnVibrancy()
    {
        Assert.Equal(CupertinoDynamicColor.WithBrightness(color: Color1, darkColor: Color0), VibrancyDependentColor1);
    }

    [Fact(DisplayName = "withVibrancyAndContrast constructor creates colors that may depend on contrast and vibrancy")]
    public void WithVibrancyAndContrastConstructorCreatesColorsThatMayDependOnContrastAndVibrancy()
    {
        Assert.Equal(
            CupertinoDynamicColor.WithBrightnessAndContrast(
                color: Color1,
                darkColor: Color1,
                highContrastColor: Color0,
                darkHighContrastColor: Color0),
            ContrastDependentColor1);

        Assert.Equal(
            CupertinoDynamicColor.WithBrightnessAndContrast(
                color: Color0,
                darkColor: Color1,
                highContrastColor: Color2,
                darkHighContrastColor: Color3),
            new CupertinoDynamicColor(
                color: Color0,
                darkColor: Color1,
                highContrastColor: Color2,
                darkHighContrastColor: Color3,
                elevatedColor: Color0,
                darkElevatedColor: Color1,
                highContrastElevatedColor: Color2,
                darkHighContrastElevatedColor: Color3));
    }

    [Fact(DisplayName = "Dynamic colors that are not actually dynamic should not claim dependencies")]
    public void DynamicColorsThatAreNotActuallyDynamicShouldNotClaimDependencies()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new DependentWidget(color: NotSoDynamicColor1));

        Assert.Null(tester.TakeException());
        PaintAssert.Paints(Find.ByType<DependentWidget>(), PaintPattern.Paints.Rect(color: Color0));
    }

    [Fact(DisplayName =
        "Dynamic colors that are only dependent on vibrancy should not claim unnecessary dependencies, and its "
        + "resolved color should change when its dependency changes")]
    public void DynamicColorsThatAreOnlyDependentOnVibrancyShouldNotClaimUnnecessaryDependenciesAndItsReso()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new DependentWidget(color: VibrancyDependentColor1)));

        Assert.Null(tester.TakeException());
        PaintAssert.Paints(Find.ByType<DependentWidget>(), PaintPattern.Paints.Rect(color: Color1));
        PaintAssert.DoesNotPaint(Find.ByType<DependentWidget>(), PaintPattern.Paints.Rect(color: Color0));

        // Changing color vibrancy works.
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(PlatformBrightness: Brightness.Dark),
            child: new DependentWidget(color: VibrancyDependentColor1)));

        Assert.Null(tester.TakeException());
        PaintAssert.Paints(Find.ByType<DependentWidget>(), PaintPattern.Paints.Rect(color: Color0));
        PaintAssert.DoesNotPaint(Find.ByType<DependentWidget>(), PaintPattern.Paints.Rect(color: Color1));

        // CupertinoTheme should take precedence over MediaQuery.
        tester.PumpWidget(new CupertinoTheme(
            data: new CupertinoThemeData(brightness: Brightness.Light),
            child: new MediaQuery(
                data: new MediaQueryData(PlatformBrightness: Brightness.Dark),
                child: new DependentWidget(color: VibrancyDependentColor1))));

        Assert.Null(tester.TakeException());
        PaintAssert.Paints(Find.ByType<DependentWidget>(), PaintPattern.Paints.Rect(color: Color1));
        PaintAssert.DoesNotPaint(Find.ByType<DependentWidget>(), PaintPattern.Paints.Rect(color: Color0));
    }

    [Fact(DisplayName =
        "Dynamic colors that are only dependent on accessibility contrast should not claim unnecessary "
        + "dependencies, and its resolved color should change when its dependency changes")]
    public void DynamicColorsThatAreOnlyDependentOnAccessibilityContrastShouldNotClaimUnnecessaryDependenc()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new DependentWidget(color: ContrastDependentColor1)));

        Assert.Null(tester.TakeException());
        PaintAssert.Paints(Find.ByType<DependentWidget>(), PaintPattern.Paints.Rect(color: Color1));
        PaintAssert.DoesNotPaint(Find.ByType<DependentWidget>(), PaintPattern.Paints.Rect(color: Color0));

        // Changing accessibility contrast works.
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(HighContrast: true),
            child: new DependentWidget(color: ContrastDependentColor1)));

        Assert.Null(tester.TakeException());
        PaintAssert.Paints(Find.ByType<DependentWidget>(), PaintPattern.Paints.Rect(color: Color0));
        PaintAssert.DoesNotPaint(Find.ByType<DependentWidget>(), PaintPattern.Paints.Rect(color: Color1));
    }

    [Fact(DisplayName =
        "Dynamic colors that are only dependent on elevation level should not claim unnecessary dependencies, "
        + "and its resolved color should change when its dependency changes")]
    public void DynamicColorsThatAreOnlyDependentOnElevationLevelShouldNotClaimUnnecessaryDependenciesAndI()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoUserInterfaceLevel(
            data: CupertinoUserInterfaceLevelData.Base,
            child: new DependentWidget(color: ElevationDependentColor1)));

        Assert.Null(tester.TakeException());
        PaintAssert.Paints(Find.ByType<DependentWidget>(), PaintPattern.Paints.Rect(color: Color1));
        PaintAssert.DoesNotPaint(Find.ByType<DependentWidget>(), PaintPattern.Paints.Rect(color: Color0));

        // Changing UI elevation works.
        tester.PumpWidget(new CupertinoUserInterfaceLevel(
            data: CupertinoUserInterfaceLevelData.Elevated,
            child: new DependentWidget(color: ElevationDependentColor1)));

        Assert.Null(tester.TakeException());
        PaintAssert.Paints(Find.ByType<DependentWidget>(), PaintPattern.Paints.Rect(color: Color0));
        PaintAssert.DoesNotPaint(Find.ByType<DependentWidget>(), PaintPattern.Paints.Rect(color: Color1));
    }

    [Fact(DisplayName = "Dynamic color with all 3 dependencies works")]
    public void DynamicColorWithAll3DependenciesWorks()
    {
        using FrameworkDartTester tester = CreateTester();
        Color dynamicRainbowColor1 = new CupertinoDynamicColor(
            color: Color0,
            darkColor: Color1,
            highContrastColor: Color2,
            darkHighContrastColor: Color3,
            darkElevatedColor: Color4,
            highContrastElevatedColor: Color5,
            darkHighContrastElevatedColor: Color6,
            elevatedColor: Color7);

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new CupertinoUserInterfaceLevel(
                data: CupertinoUserInterfaceLevelData.Base,
                child: new DependentWidget(color: dynamicRainbowColor1))));
        PaintAssert.Paints(Find.ByType<DependentWidget>(), PaintPattern.Paints.Rect(color: Color0));

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(PlatformBrightness: Brightness.Dark),
            child: new CupertinoUserInterfaceLevel(
                data: CupertinoUserInterfaceLevelData.Base,
                child: new DependentWidget(color: dynamicRainbowColor1))));
        PaintAssert.Paints(Find.ByType<DependentWidget>(), PaintPattern.Paints.Rect(color: Color1));

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(HighContrast: true),
            child: new CupertinoUserInterfaceLevel(
                data: CupertinoUserInterfaceLevelData.Base,
                child: new DependentWidget(color: dynamicRainbowColor1))));
        PaintAssert.Paints(Find.ByType<DependentWidget>(), PaintPattern.Paints.Rect(color: Color2));

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(PlatformBrightness: Brightness.Dark, HighContrast: true),
            child: new CupertinoUserInterfaceLevel(
                data: CupertinoUserInterfaceLevelData.Base,
                child: new DependentWidget(color: dynamicRainbowColor1))));
        PaintAssert.Paints(Find.ByType<DependentWidget>(), PaintPattern.Paints.Rect(color: Color3));

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(PlatformBrightness: Brightness.Dark),
            child: new CupertinoUserInterfaceLevel(
                data: CupertinoUserInterfaceLevelData.Elevated,
                child: new DependentWidget(color: dynamicRainbowColor1))));
        PaintAssert.Paints(Find.ByType<DependentWidget>(), PaintPattern.Paints.Rect(color: Color4));

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(HighContrast: true),
            child: new CupertinoUserInterfaceLevel(
                data: CupertinoUserInterfaceLevelData.Elevated,
                child: new DependentWidget(color: dynamicRainbowColor1))));
        PaintAssert.Paints(Find.ByType<DependentWidget>(), PaintPattern.Paints.Rect(color: Color5));

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(PlatformBrightness: Brightness.Dark, HighContrast: true),
            child: new CupertinoUserInterfaceLevel(
                data: CupertinoUserInterfaceLevelData.Elevated,
                child: new DependentWidget(color: dynamicRainbowColor1))));
        PaintAssert.Paints(Find.ByType<DependentWidget>(), PaintPattern.Paints.Rect(color: Color6));

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new CupertinoUserInterfaceLevel(
                data: CupertinoUserInterfaceLevelData.Elevated,
                child: new DependentWidget(color: dynamicRainbowColor1))));
        PaintAssert.Paints(Find.ByType<DependentWidget>(), PaintPattern.Paints.Rect(color: Color7));
    }

    private sealed class DependentWidget : StatelessWidget
    {
        public DependentWidget(Color color, Key? key = null) : base(key: key)
        {
            Color = color;
        }

        public Color Color { get; }

        public override Widget Build(BuildContext context)
        {
            Color resolved = CupertinoDynamicColor.Resolve(Color, context);
            return new DecoratedBox(decoration: new BoxDecoration(Color: resolved), child: SizedBox.Expand());
        }
    }

    private static readonly Color Color0 = new(0xFF000000);

    private static readonly Color Color1 = new(0xFF000001);

    private static readonly Color Color2 = new(0xFF000002);

    private static readonly Color Color3 = new(0xFF000003);

    private static readonly Color Color4 = new(0xFF000004);

    private static readonly Color Color5 = new(0xFF000005);

    private static readonly Color Color6 = new(0xFF000006);

    private static readonly Color Color7 = new(0xFF000007);

    private static readonly CupertinoDynamicColor DynamicColor = new(
        color: Color0,
        darkColor: Color1,
        elevatedColor: Color2,
        highContrastColor: Color3,
        darkElevatedColor: Color4,
        darkHighContrastColor: Color5,
        highContrastElevatedColor: Color6,
        darkHighContrastElevatedColor: Color7);

    private static readonly Color NotSoDynamicColor1 = new CupertinoDynamicColor(
        color: Color0,
        darkColor: Color0,
        darkHighContrastColor: Color0,
        darkElevatedColor: Color0,
        darkHighContrastElevatedColor: Color0,
        highContrastColor: Color0,
        highContrastElevatedColor: Color0,
        elevatedColor: Color0);

    private static readonly Color VibrancyDependentColor1 = new CupertinoDynamicColor(
        color: Color1,
        elevatedColor: Color1,
        highContrastColor: Color1,
        highContrastElevatedColor: Color1,
        darkColor: Color0,
        darkHighContrastColor: Color0,
        darkElevatedColor: Color0,
        darkHighContrastElevatedColor: Color0);

    private static readonly Color ContrastDependentColor1 = new CupertinoDynamicColor(
        color: Color1,
        darkColor: Color1,
        elevatedColor: Color1,
        darkElevatedColor: Color1,
        highContrastColor: Color0,
        darkHighContrastColor: Color0,
        highContrastElevatedColor: Color0,
        darkHighContrastElevatedColor: Color0);

    private static readonly Color ElevationDependentColor1 = new CupertinoDynamicColor(
        color: Color1,
        darkColor: Color1,
        highContrastColor: Color1,
        darkHighContrastColor: Color1,
        elevatedColor: Color0,
        darkElevatedColor: Color0,
        highContrastElevatedColor: Color0,
        darkHighContrastElevatedColor: Color0);
}
