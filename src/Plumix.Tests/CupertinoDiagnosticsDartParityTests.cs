using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: the debugFillProperties overrides of cupertino_ui/lib/src (cupertino_ui 1.1.7) that upstream
// does not test, and CupertinoUserInterfaceLevel.of's error.

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoDiagnosticsDartParityTests : CupertinoDartTestBase
{
    private static List<string> Describe(Action<DiagnosticPropertiesBuilder> debugFillProperties)
    {
        var builder = new DiagnosticPropertiesBuilder();
        debugFillProperties(builder);
        return builder.Properties.Where(node => !node.IsFiltered(DiagnosticLevel.Info))
            .Select(node => node.ToString())
            .ToList();
    }

    [DebugOnlyFact]
    public void Switch()
    {
        Assert.Equal(["value: on"], Describe(new CupertinoSwitch(true, _ => { }).DebugFillProperties));
        Assert.Equal(["value: off", "disabled"], Describe(new CupertinoSwitch(false, null).DebugFillProperties));
    }

    [DebugOnlyFact]
    public void InheritedWidgets()
    {
        Assert.Equal(
            ["user interface level: elevated"],
            Describe(new CupertinoUserInterfaceLevel(
                CupertinoUserInterfaceLevelData.Elevated,
                new SizedBox()).DebugFillProperties));
        Assert.StartsWith(
            "page scaffold background color: Color(",
            Assert.Single(Describe(new CupertinoPageScaffoldBackgroundColor(
                new Color(0xFF123456),
                new SizedBox()).DebugFillProperties)));
    }

    [DebugOnlyFact]
    public void ThemeHidesDefaults()
    {
        Assert.Empty(Describe(new CupertinoThemeData().DebugFillProperties));
        Assert.Equal(
            ["brightness: dark", "applyThemeToAll: true"],
            Describe(new CupertinoTheme(
                new CupertinoThemeData(brightness: Brightness.Dark, applyThemeToAll: true),
                new SizedBox()).DebugFillProperties));
        Assert.Contains("brightness: dark", new CupertinoThemeData(brightness: Brightness.Dark).ToString());
    }

    [Fact]
    public void UserInterfaceLevelOf_WithoutAnAncestor()
    {
        FlutterError? error = null;
        Tester.PumpWidget(new Builder(context =>
        {
            Assert.Null(CupertinoUserInterfaceLevel.MaybeOf(context));
            error = Assert.Throws<FlutterError>(() => CupertinoUserInterfaceLevel.Of(context));
            return new SizedBox();
        }));
        Assert.StartsWith(
            "CupertinoUserInterfaceLevel.of() called with a context that does not contain a "
            + "CupertinoUserInterfaceLevel.",
            error!.ToString());
    }
}
