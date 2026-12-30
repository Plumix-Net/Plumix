using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/engine/src/flutter/lib/web_ui/test/engine/browser_detect_test.dart
// (detectBrowserEngineByVendorAgent, detectOperatingSystem),
// flutter/packages/flutter/lib/src/foundation/_platform_web.dart (defaultTargetPlatform) and
// flutter/packages/flutter/lib/src/widgets/editable_text.dart (defaultSelectionWidthStyle).

namespace Plumix.Tests;

public sealed class BrowserDetectionTests : IDisposable
{
    private const string AndroidUserAgent =
        "Mozilla/5.0 (Linux; U; Android 2.2) AppleWebKit/533.1 (KHTML, like Gecko) Version/4.0 Mobile Safari/533.1";

    private readonly BrowserEngine? _previousEngineOverride = BrowserDetection.Instance.DebugBrowserEngineOverride;
    private readonly TargetPlatform? _previousDefaultPlatform = PlatformDefaults.DebugDefaultTargetPlatform;

    public void Dispose()
    {
        BrowserDetection.Instance.DebugBrowserEngineOverride = _previousEngineOverride;
        BrowserDetection.Instance.DebugUserAgentOverride = null;
        BrowserDetection.Instance.DebugOperatingSystemOverride = null;
        BrowserDetection.Instance.ReportNavigator("", "", "", 0);
        PlatformDefaults.DebugIsWebOverride = null;
        PlatformDefaults.DebugDefaultTargetPlatform = _previousDefaultPlatform;
        PlatformDefaults.DebugTargetPlatformOverride = null;
    }

    [Fact]
    public void DetectBrowserEngineByVendorAgent_DetectsBlink()
    {
        // Chrome Version 89.0.4389.90 (Official Build) (x86_64) / MacOS
        BrowserEngine engine = BrowserDetection.Instance.DetectBrowserEngineByVendorAgent(
            "Google Inc.",
            "mozilla/5.0 (macintosh; intel mac os x 11_2_3) applewebkit/537.36 "
            + "(khtml, like gecko) chrome/89.0.4389.90 safari/537.36");
        Assert.Equal(BrowserEngine.Blink, engine);
    }

    [Fact]
    public void DetectBrowserEngineByVendorAgent_DetectsFirefox()
    {
        // 85.0.2 (64-bit) / MacOS
        BrowserEngine engine = BrowserDetection.Instance.DetectBrowserEngineByVendorAgent(
            "",
            "mozilla/5.0 (macintosh; intel mac os x 10.16; rv:85.0) gecko/20100101 firefox/85.0");
        Assert.Equal(BrowserEngine.Firefox, engine);
    }

    [Fact]
    public void DetectBrowserEngineByVendorAgent_DetectsSafari()
    {
        BrowserEngine engine = BrowserDetection.Instance.DetectBrowserEngineByVendorAgent(
            "Apple Computer, Inc.",
            "mozilla/5.0 (macintosh; intel mac os x 10_15_6) applewebkit/605.1.15 "
            + "(khtml, like gecko) version/14.0.3 safari/605.1.15");
        Assert.Equal(BrowserEngine.Webkit, engine);
    }

    [Fact]
    public void IsEdge_ReadsTheUserAgent()
    {
        BrowserDetection.Instance.DebugUserAgentOverride =
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) Chrome/120.0.0.0 Safari/537.36 Edg/120.0.0.0";
        Assert.True(BrowserDetection.Instance.IsEdge);
        BrowserDetection.Instance.DebugUserAgentOverride = "Mozilla/5.0 Chrome/120.0.0.0 Safari/537.36";
        Assert.False(BrowserDetection.Instance.IsEdge);
    }

    [Theory]
    // Determine unknown for weird values of platform/ua
    [InlineData("any", "any", 0, BrowserOperatingSystem.Unknown)]
    // Determine MacOS if platform starts by Mac
    [InlineData("MacIntel", "any", 0, BrowserOperatingSystem.MacOS)]
    [InlineData("MacAnythingElse", "any", 0, BrowserOperatingSystem.MacOS)]
    // Determine iOS if platform contains iPhone/iPad/iPod
    [InlineData("iPhone", "any", 0, BrowserOperatingSystem.IOS)]
    [InlineData("iPhone Simulator", "any", 0, BrowserOperatingSystem.IOS)]
    [InlineData("iPad", "any", 0, BrowserOperatingSystem.IOS)]
    [InlineData("iPad Simulator", "any", 0, BrowserOperatingSystem.IOS)]
    [InlineData("iPod", "any", 0, BrowserOperatingSystem.IOS)]
    [InlineData("iPod Simulator", "any", 0, BrowserOperatingSystem.IOS)]
    // Tell apart MacOS from iOS requesting a desktop site (https://github.com/flutter/flutter/issues/81918)
    [InlineData("MacARM", "any", 0, BrowserOperatingSystem.MacOS)]
    [InlineData("MacARM", "any", 2, BrowserOperatingSystem.MacOS)]
    [InlineData("MacARM", "any", 5, BrowserOperatingSystem.IOS)]
    // Determine Android if user agent contains Android
    [InlineData("any", AndroidUserAgent, 0, BrowserOperatingSystem.Android)]
    [InlineData("Linux armv8l", AndroidUserAgent, 5, BrowserOperatingSystem.Android)]
    // Determine Linux if the platform begins with Linux
    [InlineData("Linux", "any", 0, BrowserOperatingSystem.Linux)]
    [InlineData("Linux armv8l", "any", 0, BrowserOperatingSystem.Linux)]
    [InlineData("Linux x86_64", "any", 0, BrowserOperatingSystem.Linux)]
    // Determine Windows if the platform begins with Win
    [InlineData("Windows", "any", 0, BrowserOperatingSystem.Windows)]
    [InlineData("Win32", "any", 0, BrowserOperatingSystem.Windows)]
    [InlineData("Win16", "any", 0, BrowserOperatingSystem.Windows)]
    [InlineData("WinCE", "any", 0, BrowserOperatingSystem.Windows)]
    public void DetectOperatingSystem_ReadsPlatformUserAgentAndTouchPoints(
        string platform, string userAgent, int touchPoints, BrowserOperatingSystem expected)
    {
        BrowserDetection.Instance.DebugUserAgentOverride = userAgent;
        Assert.Equal(expected, BrowserDetection.Instance.DetectOperatingSystem(platform, touchPoints));

        // The same values reported by a host.
        BrowserDetection.Instance.DebugUserAgentOverride = null;
        BrowserDetection.Instance.ReportNavigator("", userAgent, platform, touchPoints);
        Assert.Equal(expected, BrowserDetection.Instance.OperatingSystem);
    }

    [Fact]
    public void OperatingSystem_IsDetectedAgainAfterANewReportAndYieldsToTheOverride()
    {
        BrowserDetection detection = BrowserDetection.Instance;
        detection.ReportNavigator("", "any", "Win32", 0);
        Assert.Equal(BrowserOperatingSystem.Windows, detection.OperatingSystem);
        Assert.True(detection.IsDesktop);
        Assert.False(detection.IsMobile);

        detection.ReportNavigator("", "any", "iPhone", 5);
        Assert.Equal(BrowserOperatingSystem.IOS, detection.OperatingSystem);
        Assert.False(detection.IsDesktop);
        Assert.True(detection.IsMobile);

        detection.DebugOperatingSystemOverride = BrowserOperatingSystem.Linux;
        Assert.Equal(BrowserOperatingSystem.Linux, detection.OperatingSystem);
        detection.DebugOperatingSystemOverride = null;
        Assert.Equal(BrowserOperatingSystem.IOS, detection.OperatingSystem);

        // A host that reports no platform.
        detection.ReportNavigator("", AndroidUserAgent);
        Assert.Equal(BrowserOperatingSystem.Android, detection.OperatingSystem);
        detection.ReportNavigator("", "any");
        Assert.Equal(BrowserOperatingSystem.Unknown, detection.OperatingSystem);
    }

    [Theory]
    [InlineData(BrowserOperatingSystem.Android, TargetPlatform.Android)]
    [InlineData(BrowserOperatingSystem.IOS, TargetPlatform.IOS)]
    [InlineData(BrowserOperatingSystem.Linux, TargetPlatform.Linux)]
    [InlineData(BrowserOperatingSystem.MacOS, TargetPlatform.MacOS)]
    [InlineData(BrowserOperatingSystem.Windows, TargetPlatform.Windows)]
    [InlineData(BrowserOperatingSystem.Unknown, TargetPlatform.Android)]
    public void TargetPlatform_OnTheWebIsTheBrowsersOperatingSystem(
        BrowserOperatingSystem os, TargetPlatform expected)
    {
        PlatformDefaults.DebugDefaultTargetPlatform = null;
        PlatformDefaults.DebugIsWebOverride = true;
        BrowserDetection.Instance.DebugOperatingSystemOverride = os;
        Assert.Equal(expected, PlatformDefaults.TargetPlatform);
    }

    [Fact]
    public void TargetPlatform_OverridesWinOverTheBrowserAndNativeHostsIgnoreIt()
    {
        PlatformDefaults.DebugDefaultTargetPlatform = null;
        PlatformDefaults.DebugIsWebOverride = false;
        TargetPlatform native = PlatformDefaults.TargetPlatform;
        BrowserDetection.Instance.DebugOperatingSystemOverride = native == TargetPlatform.Windows
            ? BrowserOperatingSystem.Linux
            : BrowserOperatingSystem.Windows;
        Assert.Equal(native, PlatformDefaults.TargetPlatform);

        PlatformDefaults.DebugIsWebOverride = true;
        Assert.NotEqual(native, PlatformDefaults.TargetPlatform);
        PlatformDefaults.DebugDefaultTargetPlatform = TargetPlatform.Fuchsia;
        Assert.Equal(TargetPlatform.Fuchsia, PlatformDefaults.TargetPlatform);
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.IOS;
        Assert.Equal(TargetPlatform.IOS, PlatformDefaults.TargetPlatform);
    }

    [Fact]
    public void WebBrowserDetectionIsSafari_IsFalseOffTheWeb()
    {
        BrowserDetection.Instance.DebugBrowserEngineOverride = BrowserEngine.Webkit;
        PlatformDefaults.DebugIsWebOverride = false;
        Assert.False(WebBrowserDetection.IsSafari);
        PlatformDefaults.DebugIsWebOverride = true;
        Assert.True(WebBrowserDetection.IsSafari);
    }

    [Theory]
    [InlineData(false, TargetPlatform.MacOS, BrowserEngine.Blink, BoxWidthStyle.Max)]
    [InlineData(false, TargetPlatform.Android, BrowserEngine.Webkit, BoxWidthStyle.Max)]
    [InlineData(true, TargetPlatform.IOS, BrowserEngine.Blink, BoxWidthStyle.Max)]
    [InlineData(true, TargetPlatform.MacOS, BrowserEngine.Webkit, BoxWidthStyle.Max)]
    [InlineData(true, TargetPlatform.MacOS, BrowserEngine.Blink, BoxWidthStyle.Tight)]
    [InlineData(true, TargetPlatform.Windows, BrowserEngine.Firefox, BoxWidthStyle.Tight)]
    public void DefaultSelectionWidthStyle_IsMaxForIOSAndSafariOnTheWeb(
        bool web, TargetPlatform platform, BrowserEngine engine, BoxWidthStyle expected)
    {
        PlatformDefaults.DebugIsWebOverride = web;
        PlatformDefaults.DebugTargetPlatformOverride = platform;
        BrowserDetection.Instance.DebugBrowserEngineOverride = engine;

        Assert.Equal(expected, EditableText.DefaultSelectionWidthStyle);
    }
}
