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

// Dart parity source: cupertino_ui/test/app_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoAppUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Can use dynamic color")]
    public void CanUseDynamicColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var dynamicColor = CupertinoDynamicColor.WithBrightness(
            color: new Color(0xFF000000),
            darkColor: new Color(0xFF000001));
        tester.PumpWidget(new CupertinoApp(
            theme: new CupertinoThemeData(brightness: Brightness.Light),
            title: "",
            color: dynamicColor,
            home: new Placeholder()));

        Assert.Equal(0xFF000000, tester.Widget<Title>(Find.ByType<Title>()).Color.Value);

        tester.PumpWidget(new CupertinoApp(
            theme: new CupertinoThemeData(brightness: Brightness.Dark),
            color: dynamicColor,
            title: "",
            home: new Placeholder()));

        Assert.Equal(0xFF000001, tester.Widget<Title>(Find.ByType<Title>()).Color.Value);
    }
}
