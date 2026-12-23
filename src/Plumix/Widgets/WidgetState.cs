using System.Collections.Generic;
using Plumix.Rendering;
using Plumix.UI;

namespace Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/widget_state.dart
//
// `WidgetState`, `WidgetStateProperty<T>`, `WidgetStateColor` and the resolver/all helpers live in
// `RawRadio.cs` next to the first widget that needed them; this file carries the remaining
// state-resolving value types.
//
/// A border side whose value can depend on the current widget states. Flutter declares
/// `WidgetStateBorderSide extends BorderSide`, so a state-resolving side can be stored in a plain
/// `BorderSide?` field; Plumix's `BorderSide` is a readonly record struct, so this wrapper stands in
/// for it. A plain side converts implicitly and keeps Flutter's backwards-compatible rule of only
/// rendering when the widget is not selected; <see cref="IsStateful"/> mirrors Dart's
/// `side is WidgetStateBorderSide` check.
public abstract class WidgetStateBorderSide : IWidgetStateProperty<BorderSide?>
{
    public abstract BorderSide? Resolve(IReadOnlySet<WidgetState> states);

    internal abstract bool IsStateful { get; }

    public static WidgetStateBorderSide All(BorderSide? side)
    {
        return new StatefulBorderSide(_ => side);
    }

    public static WidgetStateBorderSide ResolveWith(Func<IReadOnlySet<WidgetState>, BorderSide?> resolver)
    {
        ArgumentNullException.ThrowIfNull(resolver);
        return new StatefulBorderSide(resolver);
    }

    /// <summary>Creates a side from an ordered map of state constraints; no match means no side.</summary>
    public static WidgetStateBorderSide FromMap(
        IReadOnlyList<KeyValuePair<WidgetStatesConstraint, BorderSide?>> map) =>
        new StatefulBorderSide(new WidgetStateMapper<BorderSide?>(map).Resolve);

    public static implicit operator WidgetStateBorderSide(BorderSide side)
    {
        return new FixedBorderSide(side);
    }

    /// <summary>Linearly interpolates between two state properties of <see cref="BorderSide"/>.</summary>
    public static WidgetStateProperty<BorderSide?>? Lerp(
        WidgetStateProperty<BorderSide?>? a,
        WidgetStateProperty<BorderSide?>? b,
        double t)
    {
        // Avoid creating a resolver for a common case.
        if (a is null && b is null)
        {
            return null;
        }

        if (ReferenceEquals(a, b))
        {
            return a;
        }

        return WidgetStateProperty<BorderSide?>.ResolveWith(
            states => LerpResolved(a?.Resolve(states), b?.Resolve(states), t));
    }

    // Dart's `_LerpSides.resolve`: a missing side is a zero-width, transparent side of the other's color.
    private static BorderSide? LerpResolved(BorderSide? a, BorderSide? b, double t)
    {
        if (a is null && b is null)
        {
            return null;
        }

        if (a is null)
        {
            return BorderSide.Lerp(new BorderSide(b!.Value.Color.WithAlpha(0), 0.0), b.Value, t);
        }

        return b is null
            ? BorderSide.Lerp(a.Value, new BorderSide(a.Value.Color.WithAlpha(0), 0.0), t)
            : BorderSide.Lerp(a.Value, b.Value, t);
    }

    /// <summary>
    /// The <c>_lerpSides</c> of Material's checkbox, chip and radio themes: a resolver is lerped as the side
    /// it gives for no state.
    /// </summary>
    internal static WidgetStateBorderSide? LerpSides(
        WidgetStateBorderSide? a,
        WidgetStateBorderSide? b,
        double t)
    {
        if (a is null && b is null)
        {
            return null;
        }

        BorderSide? start = a?.Resolve(new HashSet<WidgetState>());
        BorderSide? end = b?.Resolve(new HashSet<WidgetState>());
        BorderSide? side = LerpNullable(start, end, t);
        return side.HasValue ? new FixedBorderSide(side.Value) : null;
    }

    // Dart's `BorderSide.lerp` treats a null endpoint as a zero-width transparent side of the
    // other endpoint's color, so a side can fade in or out.
    private static BorderSide? LerpNullable(BorderSide? a, BorderSide? b, double t)
    {
        if (!a.HasValue && !b.HasValue)
        {
            return null;
        }

        BorderSide from = a ?? new BorderSide(
            Color.FromARGB(0, b!.Value.Color.Red, b.Value.Color.Green, b.Value.Color.Blue),
            0.0,
            b.Value.Style);
        BorderSide to = b ?? new BorderSide(
            Color.FromARGB(0, a!.Value.Color.Red, a.Value.Color.Green, a.Value.Color.Blue),
            0.0,
            a.Value.Style);
        return BorderSide.Lerp(from, to, t);
    }

    private sealed class FixedBorderSide(BorderSide side) : WidgetStateBorderSide
    {
        public override BorderSide? Resolve(IReadOnlySet<WidgetState> states)
        {
            return states.Contains(WidgetState.Selected) ? null : Side;
        }

        internal override bool IsStateful => false;

        // A plain side compares by value, as Dart's `BorderSide` does.
        public override bool Equals(object? obj) => obj is FixedBorderSide other && other.Side == Side;

        public override int GetHashCode() => Side.GetHashCode();

        public override string ToString() => Side.ToString();

        private BorderSide Side { get; } = side;
    }

    private sealed class StatefulBorderSide(
        Func<IReadOnlySet<WidgetState>, BorderSide?> resolver) : WidgetStateBorderSide
    {
        public override BorderSide? Resolve(IReadOnlySet<WidgetState> states) => resolver(states);

        internal override bool IsStateful => true;
    }
}

/// A mouse cursor whose value can depend on the current widget states, as Flutter's
/// `WidgetStateMouseCursor` — a `MouseCursor` that also implements `WidgetStateProperty`.
///
/// Used as a plain cursor it resolves against the empty state set, the way Dart's
/// `createSession` does.
// Dart's `WidgetStateMouseCursor extends MouseCursor implements WidgetStateProperty<MouseCursor>`,
// so `WidgetStateProperty.resolveAs` resolves it.
public abstract class WidgetStateMouseCursor : MouseCursor, IWidgetStateProperty<MouseCursor>
{
    /// <summary>Creates a state-resolving cursor. Dart's `const WidgetStateMouseCursor()`.</summary>
    protected WidgetStateMouseCursor(string debugDescription)
    {
        DebugDescription = debugDescription;
    }

    /// <inheritdoc />
    public override string DebugDescription { get; }

    public abstract MouseCursor Resolve(IReadOnlySet<WidgetState> states);

    /// <inheritdoc />
    protected internal override MouseCursorSession CreateSession(int device)
    {
        return Resolve(EmptyWidgetStates).CreateSession(device);
    }

    public static WidgetStateMouseCursor ResolveWith(
        Func<IReadOnlySet<WidgetState>, MouseCursor> resolver,
        string debugDescription = "WidgetStateMouseCursor()")
    {
        ArgumentNullException.ThrowIfNull(resolver);
        return new ResolverWidgetStateMouseCursor(resolver, debugDescription);
    }

    /// <summary>
    /// Creates a cursor from an ordered map of state constraints. One of the keys has to match, so end the map
    /// with <see cref="WidgetStatesConstraint.Any"/>.
    /// </summary>
    public static WidgetStateMouseCursor FromMap(
        IReadOnlyList<KeyValuePair<WidgetStatesConstraint, MouseCursor>> map)
    {
        var mapper = new WidgetStateMapper<MouseCursor>(map);
        return new ResolverWidgetStateMouseCursor(
            states => mapper.Resolve(states) ?? throw new ArgumentException(
                $"The current set of widget states is {{{string.Join(", ", states)}}}.\n"
                + "None of the provided map keys matched this set, and the type \"MouseCursor\" is non-nullable.\n"
                + "Consider adding the \"WidgetState.any\" key to this map."),
            "WidgetStateMouseCursor(fromMap)");
    }

    /// <summary>
    /// Dart's `WidgetStateMouseCursor.clickable` (`widgets/widget_state.dart`): the click cursor
    /// unless the widget is disabled, in which case the basic cursor.
    /// </summary>
    public static WidgetStateMouseCursor Clickable { get; } = ResolveWith(
        states => states.Contains(WidgetState.Disabled) ? SystemMouseCursors.Basic : SystemMouseCursors.Click,
        "WidgetStateMouseCursor(clickable)");

    /// <summary>
    /// Dart's `WidgetStateMouseCursor.adaptiveClickable` (`widgets/widget_state.dart`): the click
    /// cursor on web only, and the basic cursor when disabled or on any other platform.
    /// </summary>
    public static WidgetStateMouseCursor AdaptiveClickable { get; } = ResolveWith(
        states => states.Contains(WidgetState.Disabled) || !PlatformDefaults.IsWeb
            ? SystemMouseCursors.Basic
            : SystemMouseCursors.Click,
        "WidgetStateMouseCursor(adaptiveClickable)");

    /// <summary>
    /// Dart's `WidgetStateMouseCursor.textable`: the text cursor unless the widget is disabled, in
    /// which case the basic cursor.
    /// </summary>
    public static WidgetStateMouseCursor Textable { get; } = ResolveWith(
        states => states.Contains(WidgetState.Disabled) ? SystemMouseCursors.Basic : SystemMouseCursors.Text,
        "WidgetStateMouseCursor(textable)");

    private static readonly IReadOnlySet<WidgetState> EmptyWidgetStates = new HashSet<WidgetState>();

    private sealed class ResolverWidgetStateMouseCursor(
        Func<IReadOnlySet<WidgetState>, MouseCursor> resolver,
        string debugDescription) : WidgetStateMouseCursor(debugDescription)
    {
        public override MouseCursor Resolve(IReadOnlySet<WidgetState> states) => resolver(states);
    }
}
