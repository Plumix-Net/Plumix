using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.SemanticsMatchers;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/progress_indicator_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class ProgressIndicatorUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly ThemeData Theme = new();

    [Fact(DisplayName = "LinearProgressIndicator that is determinate gets default a11y value")]
    public void LinearProgressIndicatorThatIsDeterminateGetsDefaultA11yValue()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        var key = new LabeledGlobalKey<State<StatefulWidget>>(null);
        string label = "Label";
        tester.PumpWidget(new Theme(
            data: Theme,
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new LinearProgressIndicator(key: key, value: 0.25, semanticsLabel: label))));

        ExpectSemantics(
            tester.GetSemantics(Find.ByKey(key)),
            MatchesSemantics(textDirection: TextDirection.Ltr, label: label, value: "25"));

        handle.Dispose();
    }

    [Fact(DisplayName = "LinearProgressIndicator that is determinate does not default a11y value when label is null")]
    public void LinearProgressIndicatorThatIsDeterminateDoesNotDefaultA11yValueWhenLabelIsNull()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        var key = new LabeledGlobalKey<State<StatefulWidget>>(null);
        tester.PumpWidget(new Theme(
            data: Theme,
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new LinearProgressIndicator(key: key, value: 0.25))));

        ExpectSemantics(tester.GetSemantics(Find.ByKey(key)), MatchesSemantics());

        handle.Dispose();
    }

    [Theory(DisplayName = "Adaptive CircularProgressIndicator can use backgroundColor to change tick color for iOS")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void AdaptiveCircularProgressIndicatorCanUseBackgroundColorToChangeTickColorForIOS(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var color = new Color(0xFF5D3FD3);
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(),
            home: new Scaffold(
                body: new Material.Material(child: CircularProgressIndicator.Adaptive(backgroundColor: color)))));

        PaintAssert.Paints(
            Find.ByType<CupertinoActivityIndicator>(),
            PaintPattern.Paints
                .RRect(rrect: RRect.FromLTRBXY(-1.0, -10 / 3.0, 1, -10.0, 1, 1), color: color.WithAlpha(47)));
    }

    [Fact(DisplayName = "ProgressIndicatorTheme.wrap() always creates a new ProgressIndicatorTheme")]
    public void ProgressIndicatorThemeWrapAlwaysCreatesANewProgressIndicatorTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        BuildContext builderContext = null!;

        var themeData = new ProgressIndicatorThemeData(
            Color: new Color(0xFFFF0000),
            LinearTrackColor: new Color(0xFF00FF00));

        var progressTheme = new ProgressIndicatorTheme(
            data: themeData,
            child: new Builder(builder: context =>
            {
                builderContext = context;
                return new LinearProgressIndicator(value: 0.5);
            }));

        tester.PumpWidget(new MaterialApp(home: new Theme(data: Theme, child: progressTheme)));
        Widget wrappedTheme = progressTheme.Wrap(builderContext, new Container());

        // Make sure the returned widget is a new ProgressIndicatorTheme instance
        // with the same theme data as the original.
        Assert.NotEqual(progressTheme, wrappedTheme);
        Assert.IsAssignableFrom<ProgressIndicatorTheme>(wrappedTheme);
        Assert.Equal(themeData, (((ProgressIndicatorTheme)wrappedTheme)).Data);
    }

    [Fact(DisplayName = "Stop indicator size cannot be larger than the progress indicator")]
    public void StopIndicatorSizeCannotBeLargerThanTheProgressIndicator()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildIndicator(double? stopIndicatorRadius = null, double? minHeight = null)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new SizedBox(
                    width: 200.0,
                    child: new LinearProgressIndicator(
                        year2023: false,
                        stopIndicatorRadius: stopIndicatorRadius,
                        minHeight: minHeight,
                        value: 0.5))));
        }

        // Test stop indicator radius equals to minHeight.
        tester.PumpWidget(BuildIndicator(stopIndicatorRadius: 10.0, minHeight: 20.0));
        PaintAssert.Paints(
            Find.ByType<LinearProgressIndicator>(),
            PaintPattern.Paints
                .Circle(x: 190.0, y: 10.0, radius: 10.0, color: Theme.ColorScheme.Primary));

        // Test stop indicator radius larger than minHeight.
        tester.PumpWidget(BuildIndicator(stopIndicatorRadius: 30.0, minHeight: 20.0));
        PaintAssert.Paints(
            Find.ByType<LinearProgressIndicator>(),
            PaintPattern.Paints
                .Circle(x: 190.0, y: 10.0, radius: 10.0, color: Theme.ColorScheme.Primary));
    }

    [Fact(DisplayName = "CircularProgressIndicator with non-numeric semanticsValue does not crash")]
    public void CircularProgressIndicatorWithNonNumericSemanticsValueDoesNotCrash()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new CircularProgressIndicator(
            value: 0.5,
            semanticsValue: "50%"))));

        ExpectSemantics(
            tester.GetSemantics(Find.ByType<CircularProgressIndicator>()),
            MatchesSemantics(value: "50%", textDirection: TextDirection.Ltr));

        handle.Dispose();
    }

    [Fact(DisplayName = "LinearProgressIndicator with non-numeric semanticsValue does not crash")]
    public void LinearProgressIndicatorWithNonNumericSemanticsValueDoesNotCrash()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new LinearProgressIndicator(
            value: 0.5,
            semanticsValue: "50%"))));

        ExpectSemantics(
            tester.GetSemantics(Find.ByType<LinearProgressIndicator>()),
            MatchesSemantics(value: "50%", textDirection: TextDirection.Ltr));

        handle.Dispose();
    }
}
