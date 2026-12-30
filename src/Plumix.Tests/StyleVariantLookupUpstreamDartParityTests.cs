using Plumix.Material;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/style_variant_lookup_test.dart (material_ui 1.14.0)

[Collection(SchedulerTestCollection.Name)]
public sealed class StyleVariantLookupUpstreamDartParityTests : UpstreamDartTestBase
{
    private StyleVariant? _resolved;

    private static ThemeData ExpressiveTheme => new(
        iconButtonTheme: new IconButtonThemeData(variant: StyleVariant.Material3Expressive));

    [Fact(DisplayName = "defaults to material3")]
    public void DefaultsToMaterial3()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Theme(data: new ThemeData(), child: Probe()));
        Assert.Equal(StyleVariant.Material3, _resolved);
    }

    [Fact(DisplayName = "falls back to the ThemeData variant")]
    public void FallsBackToTheThemeDataVariant()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Theme(data: ExpressiveTheme, child: Probe()));
        Assert.Equal(StyleVariant.Material3Expressive, _resolved);
    }

    [Fact(DisplayName = "the closest non-null variant wins")]
    public void TheClosestNonNullVariantWins()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Theme(
            data: new ThemeData(),
            child: new TestTheme(StyleVariant.Material3Expressive, new TestTheme(null, Probe()))));
        Assert.Equal(StyleVariant.Material3Expressive, _resolved);

        tester.PumpWidget(new Theme(
            data: new ThemeData(),
            child: new TestTheme(StyleVariant.Material3Expressive, new TestTheme(StyleVariant.Material3, Probe()))));
        Assert.Equal(StyleVariant.Material3, _resolved);
    }

    [Fact(DisplayName = "an enclosing component theme takes precedence over a closer Theme")]
    public void AnEnclosingComponentThemeTakesPrecedenceOverACloserTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Theme(
            data: new ThemeData(),
            child: new TestTheme(StyleVariant.Material3, new Theme(data: ExpressiveTheme, child: Probe()))));
        Assert.Equal(StyleVariant.Material3, _resolved);
    }

    [Fact(DisplayName = "rebuilds when a closer theme without a variant gets one")]
    public void RebuildsWhenACloserThemeWithoutAVariantGetsOne()
    {
        using FrameworkDartTester tester = CreateTester();
        // One instance, so that it is only rebuilt when one of its dependencies changes.
        Widget probe = Probe();
        Widget Build(StyleVariant? innerVariant) => new Theme(
            data: new ThemeData(),
            child: new TestTheme(StyleVariant.Material3, new TestTheme(innerVariant, probe)));

        tester.PumpWidget(Build(null));
        Assert.Equal(StyleVariant.Material3, _resolved);

        // The inner theme didn't provide the variant, but the lookup visited it, so the probe must rebuild when it
        // changes.
        tester.PumpWidget(Build(StyleVariant.Material3Expressive));
        Assert.Equal(StyleVariant.Material3Expressive, _resolved);
    }

    [Fact(DisplayName = "rebuilds when an outer theme that provides the variant changes")]
    public void RebuildsWhenAnOuterThemeThatProvidesTheVariantChanges()
    {
        using FrameworkDartTester tester = CreateTester();
        // One instance, so that it is only rebuilt when one of its dependencies changes.
        Widget inner = new TestTheme(null, Probe());
        Widget Build(StyleVariant outerVariant) =>
            new Theme(data: new ThemeData(), child: new TestTheme(outerVariant, inner));

        tester.PumpWidget(Build(StyleVariant.Material3));
        Assert.Equal(StyleVariant.Material3, _resolved);

        tester.PumpWidget(Build(StyleVariant.Material3Expressive));
        Assert.Equal(StyleVariant.Material3Expressive, _resolved);
    }

    private Widget Probe() => new Builder(context =>
    {
        _resolved = StyleVariantLookup.Resolve<TestTheme>(
            context,
            inheritedComponentVariant: static theme => theme.Variant,
            themeDataComponentVariant: static theme => theme.IconButtonTheme.Variant);
        return new SizedBox();
    });

    private sealed class TestTheme(StyleVariant? variant, Widget child) : InheritedWidget(child)
    {
        public StyleVariant? Variant { get; } = variant;

        public override bool UpdateShouldNotify(InheritedWidget oldWidget) =>
            Variant != ((TestTheme)oldWidget).Variant;
    }
}
