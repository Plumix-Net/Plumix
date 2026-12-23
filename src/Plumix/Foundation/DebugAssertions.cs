using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using Plumix.Foundation;

namespace Plumix;

/// <summary>
/// Dart's <c>assert</c>: a condition that must hold, checked in debug builds only. A failure throws an
/// <see cref="AssertionError"/>, as in Dart, instead of ending the process as
/// <c>System.Diagnostics.Debug.Assert</c> does.
/// </summary>
internal static class DebugAssertions
{
    [Conditional("DEBUG")]
    public static void Assert([DoesNotReturnIf(false)] bool condition, string? message = null)
    {
        if (!condition)
        {
            throw new AssertionError(message);
        }
    }
}
