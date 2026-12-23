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

// Dart parity source: material_ui/test/button_bar_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class ButtonBarThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "ButtonBarThemeData lerp special cases")]
    public void ButtonBarThemeDataLerpSpecialCases()
    {
        Assert.Null(ButtonBarThemeData.Lerp(null, null, 0));
        var data = new ButtonBarThemeData();
        Assert.True(ReferenceEquals(ButtonBarThemeData.Lerp(data, data, 0.5), data));
    }

    [Fact(DisplayName = "ButtonBarThemeData null fields by default")]
    public void ButtonBarThemeDataNullFieldsByDefault()
    {
        var buttonBarTheme = new ButtonBarThemeData();
        Assert.Null(buttonBarTheme.Alignment);
        Assert.Null(buttonBarTheme.MainAxisSize);
        Assert.Null(buttonBarTheme.ButtonTextTheme);
        Assert.Null(buttonBarTheme.ButtonMinWidth);
        Assert.Null(buttonBarTheme.ButtonHeight);
        Assert.Null(buttonBarTheme.ButtonPadding);
        Assert.Null(buttonBarTheme.ButtonAlignedDropdown);
        Assert.Null(buttonBarTheme.LayoutBehavior);
        Assert.Null(buttonBarTheme.OverflowDirection);
    }

    [Fact(DisplayName = "ThemeData uses default ButtonBarThemeData")]
    public void ThemeDataUsesDefaultButtonBarThemeData()
    {
        Assert.Equal(new ButtonBarThemeData(), new ThemeData().ButtonBarTheme);
    }

    [Fact(DisplayName = "ButtonBarThemeData copyWith, ==, hashCode basics")]
    public void ButtonBarThemeDataCopyWithHashCodeBasics()
    {
        Assert.Equal(new ButtonBarThemeData().CopyWith(), new ButtonBarThemeData());
        Assert.Equal(new ButtonBarThemeData().CopyWith().GetHashCode(), new ButtonBarThemeData().GetHashCode());
    }

    [Fact(DisplayName = "ButtonBarThemeData lerps correctly")]
    public void ButtonBarThemeDataLerpsCorrectly()
    {
        using FrameworkDartTester tester = CreateTester();
        var barThemePrimary = new ButtonBarThemeData(
            Alignment: MainAxisAlignment.End,
            MainAxisSize: MainAxisSize.Min,
            ButtonTextTheme: ButtonTextTheme.Primary,
            ButtonMinWidth: 20.0,
            ButtonHeight: 20.0,
            ButtonPadding: EdgeInsets.Symmetric(vertical: 5.0),
            ButtonAlignedDropdown: false,
            LayoutBehavior: ButtonBarLayoutBehavior.Padded,
            OverflowDirection: VerticalDirection.Down);
        var barThemeAccent = new ButtonBarThemeData(
            Alignment: MainAxisAlignment.Center,
            MainAxisSize: MainAxisSize.Max,
            ButtonTextTheme: ButtonTextTheme.Accent,
            ButtonMinWidth: 10.0,
            ButtonHeight: 40.0,
            ButtonPadding: EdgeInsets.Symmetric(horizontal: 10.0),
            ButtonAlignedDropdown: true,
            LayoutBehavior: ButtonBarLayoutBehavior.Constrained,
            OverflowDirection: VerticalDirection.Up);

        ButtonBarThemeData lerp = ButtonBarThemeData.Lerp(barThemePrimary, barThemeAccent, 0.5)!;
        Assert.Equal(MainAxisAlignment.Center, lerp.Alignment);
        Assert.Equal(MainAxisSize.Max, lerp.MainAxisSize);
        Assert.Equal(ButtonTextTheme.Accent, lerp.ButtonTextTheme);
        Assert.Equal(15.0, lerp.ButtonMinWidth);
        Assert.Equal(30.0, lerp.ButtonHeight);
        Assert.Equal(EdgeInsets.FromLTRB(5.0, 2.5, 5.0, 2.5), lerp.ButtonPadding);
        Assert.True(lerp.ButtonAlignedDropdown);
        Assert.Equal(ButtonBarLayoutBehavior.Constrained, lerp.LayoutBehavior);
        Assert.Equal(VerticalDirection.Up, lerp.OverflowDirection);
    }

    [DebugOnlyFact(DisplayName = "Default ButtonBarThemeData debugFillProperties")]
    public void DefaultButtonBarThemeDataDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new ButtonBarThemeData().DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(
            node => !node.IsFiltered(DiagnosticLevel.Info)).Select<DiagnosticsNode, string>(
                node => node.ToString()).ToList();

        Assert.Equal(new List<string>(), description);
    }

    [DebugOnlyFact(DisplayName = "ButtonBarThemeData implements debugFillProperties")]
    public void ButtonBarThemeDataImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new ButtonBarThemeData(
            Alignment: MainAxisAlignment.Center,
            MainAxisSize: MainAxisSize.Max,
            ButtonTextTheme: ButtonTextTheme.Accent,
            ButtonMinWidth: 10.0,
            ButtonHeight: 42.0,
            ButtonPadding: EdgeInsets.Symmetric(horizontal: 7.3),
            ButtonAlignedDropdown: true,
            LayoutBehavior: ButtonBarLayoutBehavior.Constrained,
            OverflowDirection: VerticalDirection.Up).DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(
            node => !node.IsFiltered(DiagnosticLevel.Info)).Select<DiagnosticsNode, string>(
                node => node.ToString()).ToList();

        Assert.Equal(
            new List<string> {
                "alignment: MainAxisAlignment.center",
                "mainAxisSize: MainAxisSize.max",
                "textTheme: ButtonTextTheme.accent",
                "minWidth: 10.0",
                "height: 42.0",
                "padding: EdgeInsets(7.3, 0.0, 7.3, 0.0)",
                "dropdown width matches button",
                "layoutBehavior: ButtonBarLayoutBehavior.constrained",
                "overflowDirection: VerticalDirection.up"
             },
            description);
    }

    [Fact(DisplayName = "ButtonBarTheme.of falls back to ThemeData.buttonBarTheme")]
    public void ButtonBarThemeOfFallsBackToThemeDataButtonBarTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var buttonBarTheme = new ButtonBarThemeData(ButtonMinWidth: 42.0);
        BuildContext capturedContext = null!;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(buttonBarTheme: buttonBarTheme),
            home: new Builder(builder: context =>
            {
                capturedContext = context;
                return new Container();
            })));
        Assert.Equal(buttonBarTheme, ButtonBarTheme.Of(capturedContext));
        Assert.Equal(42.0, ButtonBarTheme.Of(capturedContext).ButtonMinWidth);
    }

    [Fact(DisplayName = "ButtonBarTheme overrides ThemeData.buttonBarTheme")]
    public void ButtonBarThemeOverridesThemeDataButtonBarTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var defaultBarTheme = new ButtonBarThemeData(ButtonMinWidth: 42.0);
        var buttonBarTheme = new ButtonBarThemeData(ButtonMinWidth: 84.0);
        BuildContext capturedContext = null!;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(buttonBarTheme: defaultBarTheme),
            home: new Builder(builder: _ =>
            {
                return new ButtonBarTheme(
                    data: buttonBarTheme,
                    child: new Builder(builder: context =>
                    {
                        capturedContext = context;
                        return new Container();
                    }));
            })));
        Assert.Equal(buttonBarTheme, ButtonBarTheme.Of(capturedContext));
        Assert.Equal(84.0, ButtonBarTheme.Of(capturedContext).ButtonMinWidth);
    }
}
