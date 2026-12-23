namespace Plumix.UI;

// Dart parity source:
// flutter/bin/cache/pkg/sky_engine/lib/ui/platform_dispatcher.dart

public enum AppLifecycleState
{
    Detached,
    Resumed,
    Inactive,
    Hidden,
    Paused,
}

public enum AppExitResponse
{
    Exit,
    Cancel,
}

/// <summary>The type of application exit to perform when calling <see cref="ServicesBinding.ExitApplication"/>.
/// </summary>
public enum AppExitType
{
    /// <summary>
    /// Requests that the application start an orderly exit: the framework is asked first, and an
    /// <see cref="AppExitResponse.Cancel"/> answer cancels the exit.
    /// </summary>
    Cancelable,

    /// <summary>A non-cancelable orderly exit request.</summary>
    Required,
}
