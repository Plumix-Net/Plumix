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

// Dart parity source: cupertino_ui/test/icon_theme_data_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoIconThemeDataUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "IconTheme.of works")]
    public void IconThemeOfWorks()
    {
        using FrameworkDartTester tester = CreateTester();
        var data = new IconThemeData(
            Size: 16.0,
            Fill: 0.0,
            Weight: 400.0,
            Grade: 0.0,
            OpticalSize: 48.0,
            Color: new Color(0xAAAAAAAA),
            Opacity: 0.5,
            ApplyTextScaling: true);

        IconThemeData retrieved = null!;
        tester.PumpWidget(new IconTheme(
            data: data,
            child: new Builder(builder: context =>
            {
                retrieved = IconTheme.Of(context);
                return new SizedBox();
            })));

        Assert.Equal(data, retrieved);

        tester.PumpWidget(new IconTheme(
            data: new CupertinoIconThemeData(Color: CupertinoColors.SystemBlue),
            child: new MediaQuery(
                data: new MediaQueryData(PlatformBrightness: Brightness.Dark),
                child: new Builder(builder: context =>
                {
                    retrieved = IconTheme.Of(context);
                    return new SizedBox();
                }))));

        AssertSameColor(CupertinoColors.SystemBlue.DarkColor, retrieved.Color);
    }
}
