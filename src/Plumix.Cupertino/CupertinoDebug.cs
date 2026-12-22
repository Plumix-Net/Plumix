using Plumix.Foundation;
using Plumix.Widgets;

namespace Plumix.Cupertino;

// Dart parity source: cupertino_ui/lib/src/debug.dart

/// <summary>Dart's top-level <c>debugCheck…</c> functions of the Cupertino library.</summary>
public static class CupertinoDebug
{
    /// <summary>
    /// Asserts that the given context has a <see cref="Localizations"/> ancestor that contains a
    /// <see cref="CupertinoLocalizations"/> delegate.
    /// </summary>
    /// <remarks>
    /// Call it from a debug assertion at the start of a widget's build, before any early return. It does nothing
    /// in release builds, and always returns true.
    /// </remarks>
    public static bool DebugCheckHasCupertinoLocalizations(BuildContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (Constants.KDebugMode && Localizations.MaybeOf<CupertinoLocalizations>(context) is null)
        {
            throw new FlutterError(
            [
                new ErrorSummary("No CupertinoLocalizations found."),
                new ErrorDescription(
                    $"{context.Widget.GetType().Name} widgets require CupertinoLocalizations "
                    + "to be provided by a Localizations widget ancestor."),
                new ErrorDescription(
                    "The cupertino library uses Localizations to generate messages, "
                    + "labels, and abbreviations."),
                new ErrorHint(
                    "To introduce a CupertinoLocalizations, either use a "
                    + "CupertinoApp at the root of your application to include them "
                    + "automatically, or add a Localization widget with a "
                    + "CupertinoLocalizations delegate."),
                .. context.DescribeMissingAncestor(expectedAncestorType: typeof(CupertinoLocalizations)),
            ]);
        }

        return true;
    }
}
