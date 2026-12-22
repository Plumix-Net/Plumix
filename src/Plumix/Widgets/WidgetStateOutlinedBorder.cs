using Plumix.Rendering;
using Plumix.UI;
using Path = Plumix.UI.Path;

namespace Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/widget_state.dart (WidgetStateOutlinedBorder)

/// <summary>
/// Defines an <see cref="OutlinedBorder"/> whose value depends on a set of <see cref="WidgetState"/>s which
/// represent the interactive state of a component.
/// </summary>
/// <remarks>
/// Used as a plain border it paints as a <see cref="RoundedRectangleBorder"/>, which Dart's resolver extends.
/// </remarks>
public abstract record WidgetStateOutlinedBorder : OutlinedBorder, IWidgetStateProperty<OutlinedBorder?>
{
    private static readonly RoundedRectangleBorder Fallback = new();

    /// <summary>Creates a border that resolves with the given callback.</summary>
    public static WidgetStateOutlinedBorder ResolveWith(
        Func<IReadOnlySet<WidgetState>, OutlinedBorder?> callback) => new ResolvingBorder(callback);

    /// <summary>Creates a border from an ordered map of state constraints; no match means no border.</summary>
    public static WidgetStateOutlinedBorder FromMap(
        IReadOnlyList<KeyValuePair<WidgetStatesConstraint, OutlinedBorder?>> map) =>
        new ResolvingBorder(new WidgetStateMapper<OutlinedBorder?>(map).Resolve);

    /// <summary>
    /// Returns an <see cref="OutlinedBorder"/> that's to be used when a component is in the specified state, or
    /// null for the component's default shape.
    /// </summary>
    public abstract OutlinedBorder? Resolve(IReadOnlySet<WidgetState> states);

    public override OutlinedBorder CopyWith(BorderSide? side = null) => Fallback.CopyWith(side);

    public override ShapeBorder Scale(double t) => Fallback.Scale(t);

    public override ShapeBorder? LerpFrom(ShapeBorder? a, double t) => Fallback.LerpFrom(a, t);

    public override ShapeBorder? LerpTo(ShapeBorder? b, double t) => Fallback.LerpTo(b, t);

    public override Path GetInnerPath(Rect rect, TextDirection? textDirection = null) =>
        Fallback.GetInnerPath(rect, textDirection);

    public override Path GetOuterPath(Rect rect, TextDirection? textDirection = null) =>
        Fallback.GetOuterPath(rect, textDirection);

    public override bool PreferPaintInterior => Fallback.PreferPaintInterior;

    public override void PaintInterior(
        PaintingContext context,
        Rect rect,
        Paint paint,
        TextDirection? textDirection = null) => Fallback.PaintInterior(context, rect, paint, textDirection);

    public override void Paint(PaintingContext context, Rect rect, TextDirection? textDirection = null) =>
        Fallback.Paint(context, rect, textDirection);

    /// <remarks>Dart's <c>_WidgetStateOutlinedBorder</c>.</remarks>
    private sealed record ResolvingBorder(
        Func<IReadOnlySet<WidgetState>, OutlinedBorder?> Resolver) : WidgetStateOutlinedBorder
    {
        public override OutlinedBorder? Resolve(IReadOnlySet<WidgetState> states) => Resolver(states);
    }
}
