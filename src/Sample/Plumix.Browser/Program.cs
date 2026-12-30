// Dart parity source (reference): dart_sample/lib/main.dart (platform host bootstrap, adapted)

﻿using System;
using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Browser;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;
using Plumix;
using Plumix.UI;
using Plumix.Widgets;

internal sealed partial class Program
{
    private const string LifecycleModule = "plumix-lifecycle";
    private static readonly Action<string> LifecycleCallback = HandleLifecycleState;

    private static async Task Main(string[] args)
    {
        await BrowserTextSegmentation.InitializeAsync();
        await BrowserPlatformPlugin.ImportAsync();
        ReportNavigator();
        await BrowserTypographySettings.InitializeAsync();
        await BuildAvaloniaApp()
            .WithRobotoFont()
            .AfterSetup(static _ => BrowserPlatformPlugin.InitializeChannels())
            .StartBrowserAppAsync("out");
        BrowserPlatformPlugin.Initialize();
        await JSHost.ImportAsync(LifecycleModule, "../plumix-lifecycle.js");
        SubscribeToLifecycle(LifecycleCallback);
        if (Application.Current?.ApplicationLifetime is ISingleViewApplicationLifetime { MainView: PlumixHost host })
        {
            await BrowserAccessibilityBridge.AttachAsync(host, "out");
            await BrowserSelectionContextMenu.InitializeAsync(host, "out");
        }
    }

    // The web engine's BrowserDetection reads `window.navigator` itself; Plumix's core has no DOM access.
    private static void ReportNavigator()
    {
        using JSObject navigator = JSHost.GlobalThis.GetPropertyAsJSObject("navigator")!;
        BrowserDetection.Instance.ReportNavigator(
            navigator.GetPropertyAsString("vendor") ?? string.Empty,
            navigator.GetPropertyAsString("userAgent") ?? string.Empty,
            navigator.GetPropertyAsString("platform") ?? string.Empty,
            navigator.GetPropertyAsInt32("maxTouchPoints"));
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>();

    [JSImport("subscribe", LifecycleModule)]
    private static partial void SubscribeToLifecycle(
        [JSMarshalAs<JSType.Function<JSType.String>>] Action<string> callback);

    private static void HandleLifecycleState(string state)
    {
        AppLifecycleState lifecycleState = state switch
        {
            "resumed" => AppLifecycleState.Resumed,
            "inactive" => AppLifecycleState.Inactive,
            "hidden" => AppLifecycleState.Hidden,
            _ => throw new ArgumentOutOfRangeException(nameof(state), state, "Unknown browser lifecycle state."),
        };
        Dispatcher.UIThread.Post(
            () => WidgetsBinding.Instance.HandleAppLifecycleStateChanged(lifecycleState));
    }
}
