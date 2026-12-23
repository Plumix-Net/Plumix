// Dart parity source: flutter/packages/flutter/lib/src/foundation/debug.dart

using System.Globalization;
using Plumix.UI;

namespace Plumix.Foundation;

/// <summary>
/// The top-level members of Dart's <c>foundation/debug.dart</c>.
/// </summary>
public static class FoundationDebug
{
    /// <summary>
    /// Returns true if none of the foundation library debug variables have been changed.
    /// </summary>
    /// <remarks>
    /// Dart's <c>debugAssertAllFoundationVarsUnset</c>. <paramref name="debugPrintOverride"/> is the expected
    /// value of <see cref="Print.DebugPrint"/>, <see cref="Print.DebugPrintThrottled"/> when omitted.
    /// </remarks>
    public static bool DebugAssertAllFoundationVarsUnset(string reason, DebugPrintCallback? debugPrintOverride = null)
    {
        if (Constants.KDebugMode
            && (Print.DebugPrint != (debugPrintOverride ?? Print.DebugPrintThrottled)
                || PlatformDefaults.DebugTargetPlatformOverride != null
                || DebugDoublePrecision != null
                || DebugBrightnessOverride != null))
        {
            throw new FlutterError(reason);
        }

        return true;
    }

    /// <summary>
    /// Whether <see cref="DebugInstrumentAction{T}"/> times the actions it runs and prints the
    /// elapsed time.
    /// </summary>
    /// <remarks>Dart's <c>debugInstrumentationEnabled</c>; only read in debug builds.</remarks>
    public static bool DebugInstrumentationEnabled { get; set; }

    /// <summary>The address of the DevTools server the application is connected to, if any.</summary>
    /// <remarks>
    /// Dart's <c>activeDevToolsServerAddress</c>, which the <c>activeDevToolsServerAddress</c> service
    /// extension sets; the widget inspector builds deep links from it.
    /// </remarks>
    public static string? ActiveDevToolsServerAddress { get; set; }

    /// <summary>The URI of the connected VM service, if any.</summary>
    /// <remarks>
    /// Dart's <c>connectedVmServiceUri</c>, which the <c>connectedVmServiceUri</c> service extension sets.
    /// </remarks>
    public static string? ConnectedVmServiceUri { get; set; }

    /// <summary>
    /// A setting that can be used to override the platform brightness exposed from the platform
    /// dispatcher.
    /// </summary>
    /// <remarks>
    /// Dart's <c>debugBrightnessOverride</c> (<see cref="Brightness"/> is dart:ui's
    /// <c>Brightness</c>). <c>MediaQuery.FromView</c> reads it outside release builds, and the
    /// <c>brightnessOverride</c> service extension writes it.
    /// </remarks>
    public static Brightness? DebugBrightnessOverride { get; set; }

    /// <summary>
    /// Runs <paramref name="action"/>; while <see cref="DebugInstrumentationEnabled"/> is set, prints
    /// how long it took, labelled with <paramref name="description"/>.
    /// </summary>
    /// <remarks>Dart's <c>debugInstrumentAction</c>.</remarks>
    public static async Task<T> DebugInstrumentAction<T>(string description, Func<Task<T>> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        bool instrument = Constants.KDebugMode && DebugInstrumentationEnabled;
        if (!instrument)
        {
            return await action();
        }

        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            return await action();
        }
        finally
        {
            stopwatch.Stop();
            Print.DebugPrint($"Action \"{description}\" took {DartDuration(stopwatch.Elapsed)}");
        }
    }

    /// <summary>Dart's <c>Duration.toString</c>: <c>H:MM:SS.mmmmmm</c>.</summary>
    private static string DartDuration(TimeSpan elapsed)
    {
        long microseconds = elapsed.Ticks / 10;
        long hours = microseconds / 3_600_000_000;
        long minutes = microseconds / 60_000_000 % 60;
        long seconds = microseconds / 1_000_000 % 60;
        long fraction = microseconds % 1_000_000;
        return FormattableString.Invariant($"{hours}:{minutes:00}:{seconds:00}.{fraction:000000}");
    }

    /// <summary>
    /// Configures <see cref="DebugFormatDouble"/> to print this many significant digits. Defaults to null, which
    /// uses the default logic of <see cref="DebugFormatDouble"/>.
    /// </summary>
    /// <remarks>Dart's <c>debugDoublePrecision</c>.</remarks>
    public static int? DebugDoublePrecision { get; set; }

    /// <summary>
    /// Formats a double to have standard formatting; <see cref="DebugDoublePrecision"/> overrides it.
    /// </summary>
    /// <remarks>Dart's <c>debugFormatDouble</c>.</remarks>
    public static string DebugFormatDouble(double? value)
    {
        if (value is not double number)
        {
            return "null";
        }

        return DebugDoublePrecision is int precision
            ? ToStringAsPrecision(number, precision)
            : Diagnostics.ToStringAsFixed(number, 1);
    }

    /// <summary>Dart's <c>num.toStringAsPrecision</c>, which keeps trailing zeros unlike the "G" format.</summary>
    private static string ToStringAsPrecision(double value, int precision)
    {
        if (!double.IsFinite(value))
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        // "d.ddde+005": rounding to the significant digits first gives the exponent Dart picks the notation by.
        string scientific = value.ToString($"E{precision - 1}", CultureInfo.InvariantCulture);
        int exponentIndex = scientific.IndexOf('E', StringComparison.Ordinal);
        int exponent = int.Parse(scientific[(exponentIndex + 1)..], CultureInfo.InvariantCulture);
        return exponent < -6 || exponent >= precision
            ? $"{scientific[..exponentIndex]}e{(exponent < 0 ? '-' : '+')}{Math.Abs(exponent)}"
            : value.ToString($"F{precision - 1 - exponent}", CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Dispatches an <see cref="ObjectCreated"/> event for <paramref name="object"/> when memory
    /// allocation tracking is enabled. Returns <see langword="true"/> so it can sit in a debug check.
    /// </summary>
    /// <remarks>Dart's <c>debugMaybeDispatchCreated</c>.</remarks>
    public static bool DebugMaybeDispatchCreated(string flutterLibrary, string className, object @object)
    {
        if (FlutterMemoryAllocations.KFlutterMemoryAllocationsEnabled)
        {
            FlutterMemoryAllocations.Instance.DispatchObjectCreated(
                library: $"package:flutter/{flutterLibrary}.dart",
                className: className,
                @object: @object);
        }

        return true;
    }

    /// <summary>
    /// Dispatches an <see cref="ObjectDisposed"/> event for <paramref name="object"/> when memory
    /// allocation tracking is enabled.
    /// </summary>
    /// <remarks>Dart's <c>debugMaybeDispatchDisposed</c>.</remarks>
    public static bool DebugMaybeDispatchDisposed(object @object)
    {
        if (FlutterMemoryAllocations.KFlutterMemoryAllocationsEnabled)
        {
            FlutterMemoryAllocations.Instance.DispatchObjectDisposed(@object);
        }

        return true;
    }
}
