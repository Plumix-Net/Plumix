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

// Dart parity source: material_ui/test/icons_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class IconsUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "IconData object test")]
    public void IconDataObjectTest()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.NotEqual(Icons.AccountBox, Icons.AccountBalance);
        Assert.NotEqual(Icons.AccountBox.GetHashCode(), Icons.AccountBalance.GetHashCode());
        Assert.DoesNotContain("\n", Icons.AccountBalance.ToString());
    }

    [Fact(DisplayName = "Icons specify the material font")]
    public void IconsSpecifyTheMaterialFont()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.Equal("MaterialIcons", Icons.Clear.FontFamily);
        Assert.Equal("MaterialIcons", Icons.Search.FontFamily);
    }

    [Fact(DisplayName = "Certain icons (and their variants) match text direction")]
    public void CertainIconsAndTheirVariantsMatchTextDirection()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.True(Icons.ArrowBack.MatchTextDirection);
        Assert.True(Icons.ArrowBackRounded.MatchTextDirection);
        Assert.True(Icons.ArrowBackOutlined.MatchTextDirection);
        Assert.True(Icons.ArrowBackSharp.MatchTextDirection);

        Assert.False(Icons.AccessTime.MatchTextDirection);
        Assert.False(Icons.AccessTimeRounded.MatchTextDirection);
        Assert.False(Icons.AccessTimeOutlined.MatchTextDirection);
        Assert.False(Icons.AccessTimeSharp.MatchTextDirection);
    }

    [Theory(DisplayName = "Adaptive icons are correct on cupertino platforms")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void AdaptiveIconsAreCorrectOnCupertinoPlatforms(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        Assert.Equal(Icons.ArrowBackIos, Icons.Adaptive.ArrowBack);
        Assert.Equal(Icons.ArrowBackIosOutlined, Icons.Adaptive.ArrowBackOutlined);
    }

    [Theory(DisplayName = "Adaptive icons are correct on non-cupertino platforms")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Windows)]
    [InlineData(TargetPlatform.Linux)]
    public void AdaptiveIconsAreCorrectOnNonCupertinoPlatforms(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        Assert.Equal(Icons.ArrowBack, Icons.Adaptive.ArrowBack);
        Assert.Equal(Icons.ArrowBackOutlined, Icons.Adaptive.ArrowBackOutlined);
    }
}
