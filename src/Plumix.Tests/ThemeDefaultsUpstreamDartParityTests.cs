using System.Text.RegularExpressions;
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

// Dart parity source: material_ui/test/theme_defaults_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class ThemeDefaultsUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly BoxConstraints DefaultFABConstraints = BoxConstraints.TightFor(width: 56.0, height: 56.0);

    private static readonly ShapeBorder DefaultFABShape = new CircleBorder();

    private static readonly ShapeBorder DefaultFABShapeM3 = new RoundedRectangleBorder(
        borderRadius: BorderRadius.All(Radius.Circular(16.0)));

    private static readonly EdgeInsets DefaultFABPadding = EdgeInsets.Zero;

    [Fact(DisplayName = "Material2 - theme: ThemeData.light(), enabled: true")]
    public void Material2ThemeThemeDataLightEnabledTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(useMaterial3: false);
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: new FloatingActionButton(onPressed: () => { }, child: new Icon(Icons.Add)))));

        RawMaterialButton raw = tester.Widget<RawMaterialButton>(Find.ByType<RawMaterialButton>());
        Assert.True(raw.Enabled);
        Assert.Equal(new Color(0xffffffff), raw.TextStyle!.Color);
        Assert.Equal(new Color(0xff2196f3), raw.FillColor);
        Assert.Equal(6.0, raw.Elevation);
        Assert.Equal(12.0, raw.HighlightElevation);
        Assert.Equal(6.0, raw.DisabledElevation);
        Assert.Equal(DefaultFABConstraints, raw.Constraints);
        Assert.Equal(DefaultFABPadding, raw.Padding);
        Assert.Equal(DefaultFABShape, raw.Shape);
        Assert.Equal(DefaultButtonDuration, raw.AnimationDuration);
        Assert.Equal(MaterialTapTargetSize.Padded, raw.MaterialTapTargetSize);
    }

    [Fact(DisplayName = "Material3 - theme: ThemeData.light(), enabled: true")]
    public void Material3ThemeThemeDataLightEnabledTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = ThemeData.Light;
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: new FloatingActionButton(onPressed: () => { }, child: new Icon(Icons.Add)))));

        RawMaterialButton raw = tester.Widget<RawMaterialButton>(Find.ByType<RawMaterialButton>());
        Assert.True(raw.Enabled);
        Assert.Equal(theme.ColorScheme.OnPrimaryContainer, raw.TextStyle!.Color);
        Assert.Equal(theme.ColorScheme.PrimaryContainer, raw.FillColor);
        Assert.Equal(6.0, raw.Elevation);
        Assert.Equal(6.0, raw.HighlightElevation);
        Assert.Equal(6.0, raw.DisabledElevation);
        Assert.Equal(DefaultFABConstraints, raw.Constraints);
        Assert.Equal(DefaultFABPadding, raw.Padding);
        Assert.Equal(DefaultFABShapeM3, raw.Shape);
        Assert.Equal(DefaultButtonDuration, raw.AnimationDuration);
        Assert.Equal(MaterialTapTargetSize.Padded, raw.MaterialTapTargetSize);
    }

    [Fact(DisplayName = "Material2 - theme: ThemeData.light(), enabled: false")]
    public void Material2ThemeThemeDataLightEnabledFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(useMaterial3: false);
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: new FloatingActionButton(onPressed: null, child: new Icon(Icons.Add)))));

        RawMaterialButton raw = tester.Widget<RawMaterialButton>(Find.ByType<RawMaterialButton>());
        Assert.False(raw.Enabled);
        Assert.Equal(new Color(0xffffffff), raw.TextStyle!.Color);
        Assert.Equal(new Color(0xff2196f3), raw.FillColor);
        // highlightColor, disabled button can't be pressed
        // splashColor, disabled button doesn't splash
        Assert.Equal(6.0, raw.Elevation);
        Assert.Equal(12.0, raw.HighlightElevation);
        Assert.Equal(6.0, raw.DisabledElevation);
        Assert.Equal(DefaultFABConstraints, raw.Constraints);
        Assert.Equal(DefaultFABPadding, raw.Padding);
        Assert.Equal(DefaultFABShape, raw.Shape);
        Assert.Equal(DefaultButtonDuration, raw.AnimationDuration);
        Assert.Equal(MaterialTapTargetSize.Padded, raw.MaterialTapTargetSize);
    }

    [Fact(DisplayName = "Material3 - theme: ThemeData.light(), enabled: false")]
    public void Material3ThemeThemeDataLightEnabledFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = ThemeData.Light;
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: new FloatingActionButton(onPressed: null, child: new Icon(Icons.Add)))));

        RawMaterialButton raw = tester.Widget<RawMaterialButton>(Find.ByType<RawMaterialButton>());
        Assert.False(raw.Enabled);
        Assert.Equal(theme.ColorScheme.OnPrimaryContainer, raw.TextStyle!.Color);
        Assert.Equal(theme.ColorScheme.PrimaryContainer, raw.FillColor);
        // highlightColor, disabled button can't be pressed
        // splashColor, disabled button doesn't splash
        Assert.Equal(6.0, raw.Elevation);
        Assert.Equal(6.0, raw.HighlightElevation);
        Assert.Equal(6.0, raw.DisabledElevation);
        Assert.Equal(DefaultFABConstraints, raw.Constraints);
        Assert.Equal(DefaultFABPadding, raw.Padding);
        Assert.Equal(DefaultFABShapeM3, raw.Shape);
        Assert.Equal(DefaultButtonDuration, raw.AnimationDuration);
        Assert.Equal(MaterialTapTargetSize.Padded, raw.MaterialTapTargetSize);
    }

    private static readonly TimeSpan DefaultButtonDuration = Ms(200);
}
