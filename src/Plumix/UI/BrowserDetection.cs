// Dart parity source: flutter/engine/src/flutter/lib/web_ui/lib/ui_web/src/ui_web/browser_detection.dart
// (without `isWasm`; the navigator is reported by the host)

namespace Plumix.UI;

/// <summary>The HTML engine used by the current browser.</summary>
/// <remarks>dart:ui_web's <c>BrowserEngine</c>.</remarks>
public enum BrowserEngine
{
    /// <summary>
    /// The engine that powers Chrome, Samsung Internet Browser, UC Browser, Microsoft Edge, Opera, and
    /// others. Blink is assumed when a more precise browser engine wasn't detected.
    /// </summary>
    Blink,

    /// <summary>The engine that powers Safari.</summary>
    Webkit,

    /// <summary>The engine that powers Firefox.</summary>
    Firefox,
}

/// <summary>Operating system where the current browser runs.</summary>
/// <remarks>
/// dart:ui_web's <c>OperatingSystem</c>, renamed because .NET has <see cref="System.OperatingSystem"/>. Taken from
/// the navigator platform: https://developer.mozilla.org/en-US/docs/Web/API/NavigatorID/platform
/// </remarks>
public enum BrowserOperatingSystem
{
    /// <summary>iOS: http://www.apple.com/ios/</summary>
    IOS,

    /// <summary>Android: https://www.android.com/</summary>
    Android,

    /// <summary>Linux: https://www.linux.org/</summary>
    Linux,

    /// <summary>Windows: https://www.microsoft.com/windows/</summary>
    Windows,

    /// <summary>MacOs: https://www.apple.com/macos/</summary>
    MacOS,

    /// <summary>We were unable to detect the current operating system.</summary>
    Unknown,
}

/// <summary>The core browser detection functionality of the Flutter web engine.</summary>
/// <remarks>
/// dart:ui_web's <c>BrowserDetection</c>. The web engine reads <c>window.navigator</c> itself; Plumix's
/// core has no DOM access, so a browser host reports the navigator's <c>vendor</c>, <c>userAgent</c>,
/// <c>platform</c> and <c>maxTouchPoints</c> through <see cref="ReportNavigator(string, string, string, int)"/>
/// before the app starts. Until it does, they read as empty strings and zero.
/// </remarks>
public sealed class BrowserDetection
{
    private string _vendor = string.Empty;
    private string _userAgent = string.Empty;
    private string _platform = string.Empty;
    private int _maxTouchPoints;
    private BrowserEngine? _browserEngine;
    private BrowserOperatingSystem? _operatingSystem;

    private BrowserDetection()
    {
    }

    /// <summary>The singleton instance of the <see cref="BrowserDetection"/> class.</summary>
    public static BrowserDetection Instance { get; } = new();

    /// <summary>The user agent of the current browser.</summary>
    public string UserAgent => DebugUserAgentOverride ?? _userAgent;

    /// <summary>Override value for <see cref="UserAgent"/>; <see langword="null"/> uses the reported one.</summary>
    public string? DebugUserAgentOverride { get; set; }

    /// <summary>The <see cref="UI.BrowserEngine"/> used by the current browser.</summary>
    /// <remarks>This is used to implement browser-specific behavior.</remarks>
    public BrowserEngine BrowserEngine => DebugBrowserEngineOverride ?? (_browserEngine ??= DetectBrowserEngine());

    /// <summary>
    /// Override the value of <see cref="BrowserEngine"/>; <see langword="null"/> lets it detect the browser
    /// that the app is running on.
    /// </summary>
    public BrowserEngine? DebugBrowserEngineOverride { get; set; }

    /// <summary>The <see cref="BrowserOperatingSystem"/> the current browser works on.</summary>
    /// <remarks>
    /// This is used to implement operating system specific behavior such as soft keyboards, and it is
    /// <see cref="PlatformDefaults.TargetPlatform"/> on the web.
    /// </remarks>
    public BrowserOperatingSystem OperatingSystem =>
        DebugOperatingSystemOverride ?? (_operatingSystem ??= DetectOperatingSystem());

    /// <summary>
    /// Override the value of <see cref="OperatingSystem"/>; <see langword="null"/> lets it detect the real
    /// operating system that the app is running on. Intended for testing and debugging only.
    /// </summary>
    public BrowserOperatingSystem? DebugOperatingSystemOverride { get; set; }

    /// <summary>Whether the current <see cref="OperatingSystem"/> is a laptop/desktop operating system.</summary>
    /// <remarks>
    /// These devices tend to behave differently on many core issues such as events, screen readers, input devices.
    /// </remarks>
    public bool IsDesktop => OperatingSystem
        is BrowserOperatingSystem.MacOS or BrowserOperatingSystem.Linux or BrowserOperatingSystem.Windows;

    /// <summary>Whether the current browser is running on a mobile device.</summary>
    /// <remarks>Flutter web considers "mobile" everything that is not <see cref="IsDesktop"/>.</remarks>
    public bool IsMobile => !IsDesktop;

    /// <summary>Whether the current <see cref="BrowserEngine"/> is <see cref="UI.BrowserEngine.Blink"/>.</summary>
    public bool IsChromium => BrowserEngine == BrowserEngine.Blink;

    /// <summary>Whether the current <see cref="BrowserEngine"/> is <see cref="UI.BrowserEngine.Webkit"/>.</summary>
    public bool IsSafari => BrowserEngine == BrowserEngine.Webkit;

    /// <summary>Whether the current <see cref="BrowserEngine"/> is <see cref="UI.BrowserEngine.Firefox"/>.</summary>
    public bool IsFirefox => BrowserEngine == BrowserEngine.Firefox;

    /// <summary>Whether the current browser is Edge.</summary>
    public bool IsEdge => UserAgent.Contains("Edg/", StringComparison.Ordinal);

    /// <summary>
    /// Reports only the browser's <c>navigator.vendor</c> and <c>navigator.userAgent</c>. Without the navigator's
    /// platform <see cref="OperatingSystem"/> is Android or unknown; prefer
    /// <see cref="ReportNavigator(string, string, string, int)"/>.
    /// </summary>
    public void ReportNavigator(string vendor, string userAgent) =>
        ReportNavigator(vendor, userAgent, platform: string.Empty, maxTouchPoints: 0);

    /// <summary>
    /// Reports the browser's <c>navigator.vendor</c>, <c>navigator.userAgent</c>, <c>navigator.platform</c> and
    /// <c>navigator.maxTouchPoints</c>, which the web engine reads from the DOM. C#-only: the browser host
    /// calls it.
    /// </summary>
    public void ReportNavigator(string vendor, string userAgent, string platform, int maxTouchPoints)
    {
        ArgumentNullException.ThrowIfNull(vendor);
        ArgumentNullException.ThrowIfNull(userAgent);
        ArgumentNullException.ThrowIfNull(platform);
        _vendor = vendor;
        _userAgent = userAgent;
        _platform = platform;
        _maxTouchPoints = maxTouchPoints;
        _browserEngine = null;
        _operatingSystem = null;
    }

    /// <summary>Detects the browser engine for a given vendor and agent string.</summary>
    public BrowserEngine DetectBrowserEngineByVendorAgent(string vendor, string agent)
    {
        ArgumentNullException.ThrowIfNull(vendor);
        ArgumentNullException.ThrowIfNull(agent);
        if (vendor == "Google Inc.")
        {
            return BrowserEngine.Blink;
        }

        if (vendor == "Apple Computer, Inc.")
        {
            return BrowserEngine.Webkit;
        }

        if (agent.Contains("Edg/", StringComparison.Ordinal))
        {
            // Chromium based Microsoft Edge has `Edg` in the user-agent.
            // https://docs.microsoft.com/en-us/microsoft-edge/web-platform/user-agent-string
            return BrowserEngine.Blink;
        }

        if (vendor.Length == 0 && agent.Contains("firefox", StringComparison.Ordinal))
        {
            // An empty string means firefox:
            // https://developer.mozilla.org/en-US/docs/Web/API/Navigator/vendor
            return BrowserEngine.Firefox;
        }

        // Assume Blink otherwise, but issue a warning.
        Console.WriteLine(
            "WARNING: failed to detect current browser engine. Assuming this is a Chromium-compatible browser.");
        return BrowserEngine.Blink;
    }

    /// <summary>
    /// Detects the operating system from the navigator's platform and touch points, which the arguments replace
    /// in tests, and from <see cref="UserAgent"/>.
    /// </summary>
    public BrowserOperatingSystem DetectOperatingSystem(
        string? overridePlatform = null, int? overrideMaxTouchPoints = null)
    {
        string platform = overridePlatform ?? _platform;

        if (platform.StartsWith("Mac", StringComparison.Ordinal))
        {
            // iDevices requesting a "desktop site" spoof their UA so it looks like a Mac.
            // This checks if we're in a touch device, or on a real mac.
            int maxTouchPoints = overrideMaxTouchPoints ?? _maxTouchPoints;
            return maxTouchPoints > 2 ? BrowserOperatingSystem.IOS : BrowserOperatingSystem.MacOS;
        }

        if (platform.Contains("iphone", StringComparison.OrdinalIgnoreCase)
            || platform.Contains("ipad", StringComparison.OrdinalIgnoreCase)
            || platform.Contains("ipod", StringComparison.OrdinalIgnoreCase))
        {
            return BrowserOperatingSystem.IOS;
        }

        if (UserAgent.Contains("Android", StringComparison.Ordinal))
        {
            // The Android OS reports itself as "Linux armv8l" in the navigator's platform. So we have to check the
            // user-agent to determine if the OS is Android or not.
            return BrowserOperatingSystem.Android;
        }

        if (platform.StartsWith("Linux", StringComparison.Ordinal))
        {
            return BrowserOperatingSystem.Linux;
        }

        return platform.StartsWith("Win", StringComparison.Ordinal)
            ? BrowserOperatingSystem.Windows
            : BrowserOperatingSystem.Unknown;
    }

    // The engine lower-cases the user agent before matching, so its `Edg/` check never matches; kept 1:1.
    private BrowserEngine DetectBrowserEngine() =>
        DetectBrowserEngineByVendorAgent(_vendor, UserAgent.ToLowerInvariant());
}
