using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Path = Plumix.UI.Path;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/material_shape_border.dart

/// A border that fits a material-shaped border within the rectangle of the widget it is applied to.
///
/// Typically used with a [ShapeDecoration] to draw a material-shaped border.
///
/// Lerping between two [MaterialShapeBorder]s morphs one shape into the other. Lerping to or from another kind of
/// [ShapeBorder], such as a [RoundedRectangleBorder], doesn't morph: the border switches from one to the other halfway
/// through.
public sealed record MaterialShapeBorder : OutlinedBorder
{
    // Large enough for the pairs of shapes a screen animates between at once, small enough that the cached morphs fit
    // comfortably in memory.
    private const int MorphCacheSize = 20;

    /// Caches the mapping between pairs of shapes to speed up [LerpFrom] and [LerpTo].
    private static readonly LruCache<MorphCacheKey, Morph> MorphCache = new(MorphCacheSize);

    /// Creates a [MaterialShapeBorder].
    public MaterialShapeBorder(RoundedPolygon shape, BorderSide? side = null, double squash = 0)
        : base(side)
    {
        ArgumentNullException.ThrowIfNull(shape);
        if (!(squash >= 0 && squash <= 1))
        {
            throw new ArgumentOutOfRangeException(nameof(squash), "squash has to be in range [0, 1]");
        }

        Shape = shape;
        Squash = squash;
    }

    /// The shape this border represents.
    ///
    /// The polygon is assumed to fit inside the (0, 0) -> (1, 1) unit square, as the border scales it to the bounding
    /// rectangle of the widget it is applied to. Shapes from [MaterialShapes] already satisfy this. For an arbitrary
    /// polygon, use [RoundedPolygon.Normalized].
    public RoundedPolygon Shape { get; }

    /// How much of the aspect ratio of the attached widget to take on.
    ///
    /// If [Squash] is non-zero, the border will match the aspect ratio of the bounding box of the widget that it is
    /// attached to, which can give a squashed appearance.
    ///
    /// The [Squash] parameter lets you control how much of that aspect ratio this border takes on.
    ///
    /// A value of zero means that the border will be drawn with a square aspect ratio at the size of the shortest side
    /// of the bounding rectangle, ignoring the aspect ratio of the widget, and a value of one means it will be drawn
    /// with the aspect ratio of the widget. The value of [Squash] has no effect if the widget is square to begin with.
    ///
    /// Defaults to zero, and must be between zero and one, inclusive.
    public double Squash { get; }

    /// Returns the [Morph] between [start] and [end], reusing a cached one when possible.
    ///
    /// Creating a [Morph] matches up the curves of both shapes, which is much more expensive than evaluating it at a
    /// progress value. A transition asks for the same pair of shapes on every frame, so the result is worth keeping.
    private static Morph MorphBetween(RoundedPolygon start, RoundedPolygon end) =>
        MorphCache.PutIfAbsent(new MorphCacheKey(start, end), static key => new Morph(key.Start, key.End));

    /// Whether [border] is a [MaterialShapeBorder] or the result of lerping between two of them.
    private static bool CanLerpWith(OutlinedBorder border) => border is MaterialShapeBorder or MorphingShapeBorder;

    /// Interpolates from [a] to [b] at [t], or returns `null` if the two borders have no morph in common.
    ///
    /// Both borders must satisfy [CanLerpWith].
    ///
    /// The [LerpFrom] and [LerpTo] of both border classes delegate here so that they always give the same answer.
    /// [ShapeBorder.Lerp] tries them in both directions, so a pair accepted by one but declined by another would
    /// animate backwards or never reach the snapping fallback.
    private static OutlinedBorder? LerpAlongMorph(OutlinedBorder a, OutlinedBorder b, double t)
    {
        BorderSide side = BorderSide.Lerp(a.Side, b.Side, t);
        double squash = Math.Clamp(LerpDouble(SquashOf(a), SquashOf(b), t), 0.0, 1.0);

        if (a is MaterialShapeBorder shapeA && b is MaterialShapeBorder shapeB)
        {
            if (shapeA.Shape == shapeB.Shape)
            {
                return new MaterialShapeBorder(shapeB.Shape, side, squash);
            }

            return new MorphingShapeBorder(MorphBetween(shapeA.Shape, shapeB.Shape), t, squash, side);
        }

        // One or both sides came from an earlier lerp, as happens when an implicit animation is interrupted. Such a
        // border can only be interpolated along the morph it came from, so both sides must sit on that same morph.
        MorphingShapeBorder morphing = a as MorphingShapeBorder ?? (MorphingShapeBorder)b;
        RoundedPolygon start = morphing.Start;
        RoundedPolygon end = morphing.End;

        if (ProgressAlong(a, start, end) is not { } from || ProgressAlong(b, start, end) is not { } to)
        {
            return null;
        }

        return new MorphingShapeBorder(morphing.Morph, LerpDouble(from, to, t), squash, side);
    }

    private static double SquashOf(OutlinedBorder border) => border switch
    {
        MaterialShapeBorder shape => shape.Squash,
        MorphingShapeBorder morphing => morphing.Squash,
        _ => throw new ArgumentException("Cannot be lerped as a material shape", nameof(border)),
    };

    /// How far along the morph from [start] to [end] [border] sits, or null if it is not on that morph.
    ///
    /// Shapes are compared by value, so a border rebuilt with an equal but newly constructed shape still resumes its
    /// morph instead of snapping.
    private static double? ProgressAlong(OutlinedBorder border, RoundedPolygon start, RoundedPolygon end)
    {
        if (border is MorphingShapeBorder morphing)
        {
            if (morphing.Start == start && morphing.End == end)
            {
                return morphing.Progress;
            }

            if (morphing.Start == end && morphing.End == start)
            {
                return 1.0 - morphing.Progress;
            }

            return null;
        }

        RoundedPolygon shape = ((MaterialShapeBorder)border).Shape;

        if (shape == start)
        {
            return 0;
        }

        if (shape == end)
        {
            return 1;
        }

        return null;
    }

    // dart:ui's `lerpDouble`.
    private static double LerpDouble(double a, double b, double t) => a == b ? a : a * (1.0 - t) + b * t;

    public override ShapeBorder Scale(double t) => new MaterialShapeBorder(Shape, Side.Scale(t), Squash);

    public override ShapeBorder? LerpFrom(ShapeBorder? a, double t)
    {
        if (a is OutlinedBorder outlined && CanLerpWith(outlined))
        {
            return LerpOrSnap(outlined, this, t);
        }

        return base.LerpFrom(a, t);
    }

    public override ShapeBorder? LerpTo(ShapeBorder? b, double t)
    {
        if (b is OutlinedBorder outlined && CanLerpWith(outlined))
        {
            return LerpOrSnap(this, outlined, t);
        }

        return base.LerpTo(b, t);
    }

    /// Like [LerpAlongMorph], but returns [a] or [b] themselves at the ends of the interpolation instead of an
    /// equivalent morphing border.
    private static OutlinedBorder? LerpOrSnap(OutlinedBorder a, OutlinedBorder b, double t)
    {
        if (t == 0)
        {
            return a;
        }

        if (t == 1.0)
        {
            return b;
        }

        return LerpAlongMorph(a, b, t);
    }

    public override OutlinedBorder CopyWith(BorderSide? side = null) => CopyWith(null, side);

    /// Returns a copy of this border with the given fields replaced with the new values.
    public MaterialShapeBorder CopyWith(
        RoundedPolygon? shape = null,
        BorderSide? side = null,
        double? squash = null) =>
        new(shape ?? Shape, side ?? Side, squash ?? Squash);

    public override Path GetInnerPath(Rect rect, TextDirection? textDirection = null) =>
        PathFromRect(Shape.Cubics, Squash, rect.Deflate(Side.StrokeInset));

    public override Path GetOuterPath(Rect rect, TextDirection? textDirection = null) =>
        PathFromRect(Shape.Cubics, Squash, rect.Inflate(Side.StrokeOutset));

    public override void Paint(PaintingContext context, Rect rect, TextDirection? textDirection = null) =>
        PaintSide(context.Canvas, rect, Side, Shape.Cubics, Squash);

    public bool Equals(MaterialShapeBorder? other)
    {
        if (ReferenceEquals(this, other))
        {
            return true;
        }

        return other is not null
               && other.Shape == Shape
               && other.Side == Side
               && other.Squash == Squash;
    }

    public override int GetHashCode() => HashCode.Combine(Shape, Side, Squash);

    public override string ToString() =>
        $"{Diagnostics.ObjectRuntimeType(this, "MaterialShapeBorder")}"
        + $"(shape: {Shape}, side: {Side}, squash: {BindingBase.DartDoubleToString(Squash)})";

    /// Returns the path of [cubics], which fit in the unit square, fitted to [rect] as described by
    /// [MaterialShapeBorder.Squash].
    private static Path PathFromRect(IReadOnlyList<CubicBezier> cubics, double squash, Rect rect)
    {
        // The rect can collapse to a negative size when it is deflated by a stroke width larger than the rect itself.
        // Scaling by the resulting negative dimensions would reflect the shape across the axes, so return an empty path
        // instead.
        if (rect.IsEmpty || rect.Width <= 0 || rect.Height <= 0)
        {
            return new Path();
        }

        double width = rect.Width;
        double height = rect.Height;

        if (rect.ShortestSide == rect.Width)
        {
            height = squash * height + (1 - squash) * width;
        }
        else
        {
            width = squash * width + (1 - squash) * height;
        }

        Matrix4 matrix = Matrix4.Identity();
        matrix.TranslateByDouble(
            rect.Left + (rect.Width - width) / 2,
            rect.Top + (rect.Height - height) / 2,
            0,
            1);
        matrix.ScaleByDouble(width, height, 1, 1);

        return CubicBezier.PathFromCubics(cubics).Transform(matrix.Storage);
    }

    /// Strokes [side] along the path of [cubics] fitted to [rect].
    private static void PaintSide(
        Canvas canvas,
        Rect rect,
        BorderSide side,
        IReadOnlyList<CubicBezier> cubics,
        double squash)
    {
        switch (side.Style)
        {
            case BorderStyle.None:
                return;

            case BorderStyle.Solid:
                Rect adjustedRect = rect.Inflate(side.StrokeOffset / 2);
                Path path = PathFromRect(cubics, squash, adjustedRect);
                canvas.DrawPath(path, side.ToPaint());
                break;
        }
    }

    /// Whether the [Morph] from [start] to [end] is currently cached by [MaterialShapeBorder] (Dart's top-level
    /// `debugIsMaterialShapeMorphCached`).
    ///
    /// Only meant for tests that check the caching of morphs.
    internal static bool DebugIsMorphCached(RoundedPolygon start, RoundedPolygon end) =>
        MorphCache.ContainsKey(new MorphCacheKey(start, end));

    /// A border partway along the [Morph] between two [MaterialShapeBorder]s.
    ///
    /// This is what lerping two [MaterialShapeBorder]s with different shapes returns. It keeps the morph it sits on,
    /// which is what lets an interrupted transition resume along the same morph instead of snapping.
    private sealed record MorphingShapeBorder : OutlinedBorder
    {
        private IReadOnlyList<CubicBezier>? _cubics;

        public MorphingShapeBorder(Morph morph, double progress, double squash, BorderSide? side = null)
            : base(side)
        {
            Morph = morph;
            Progress = progress;
            Squash = squash;
        }

        /// The morph this border sits on.
        ///
        /// Carrying it along saves every border produced while resuming an interrupted transition from looking the
        /// morph up again, and keeps the morph from being built during painting.
        public Morph Morph { get; }

        /// The shape the morph starts at, where [Progress] is zero.
        public RoundedPolygon Start => Morph.Start;

        /// The shape the morph ends at, where [Progress] is one.
        public RoundedPolygon End => Morph.End;

        /// How far along the morph from [Start] to [End] this border sits.
        public double Progress { get; }

        /// See [MaterialShapeBorder.Squash].
        public double Squash { get; }

        private IReadOnlyList<CubicBezier> Cubics => _cubics ??= Morph.ToCubics(Progress);

        public override ShapeBorder Scale(double t) => CopyWith(Side.Scale(t));

        public override ShapeBorder? LerpFrom(ShapeBorder? a, double t)
        {
            if (a is OutlinedBorder outlined && CanLerpWith(outlined))
            {
                return LerpOrSnap(outlined, this, t);
            }

            return base.LerpFrom(a, t);
        }

        public override ShapeBorder? LerpTo(ShapeBorder? b, double t)
        {
            if (b is OutlinedBorder outlined && CanLerpWith(outlined))
            {
                return LerpOrSnap(this, outlined, t);
            }

            return base.LerpTo(b, t);
        }

        public override OutlinedBorder CopyWith(BorderSide? side = null) =>
            new MorphingShapeBorder(Morph, Progress, Squash, side ?? Side);

        public override Path GetInnerPath(Rect rect, TextDirection? textDirection = null) =>
            PathFromRect(Cubics, Squash, rect.Deflate(Side.StrokeInset));

        public override Path GetOuterPath(Rect rect, TextDirection? textDirection = null) =>
            PathFromRect(Cubics, Squash, rect.Inflate(Side.StrokeOutset));

        public override void Paint(PaintingContext context, Rect rect, TextDirection? textDirection = null) =>
            PaintSide(context.Canvas, rect, Side, Cubics, Squash);

        public bool Equals(MorphingShapeBorder? other)
        {
            if (ReferenceEquals(this, other))
            {
                return true;
            }

            return other is not null
                   && other.Start == Start
                   && other.End == End
                   && other.Progress == Progress
                   && other.Side == Side
                   && other.Squash == Squash;
        }

        public override int GetHashCode() => HashCode.Combine(Start, End, Progress, Side, Squash);

        public override string ToString() =>
            $"MaterialShapeBorder(side: {Side}, squash: {BindingBase.DartDoubleToString(Squash)}, "
            + $"{Diagnostics.ToStringAsFixed(Progress * 100, 1)}% of the way from {Start} to {End})";
    }

    /// The pair of shapes a cached [Morph] was built from.
    ///
    /// Keys compare by value. This is cheap because the hash code of a [RoundedPolygon] is computed once and cached,
    /// and its equality short-circuits on identical instances.
    private readonly record struct MorphCacheKey(RoundedPolygon Start, RoundedPolygon End);

    /// Cache of objects of limited size that evicts the least recently used entry.
    ///
    /// Reading an entry counts as using it, so entries that are asked for on every frame stay cached while ones that
    /// are no longer needed drift out.
    private sealed class LruCache<TKey, TValue>(int maximumSize)
        where TKey : notnull
    {
        /// Entries in the order they were inserted. Re-inserting an entry on every use keeps that order the order of
        /// last use, with the least recently used entry first.
        private readonly OrderedDictionary<TKey, TValue> _cache = new(maximumSize);

        /// Whether there is a cached value for the given key.
        public bool ContainsKey(TKey key) => _cache.ContainsKey(key);

        /// Returns the previously cached value for the given key, if available; if not, calls the given callback to
        /// obtain it first.
        public TValue PutIfAbsent(TKey key, Func<TKey, TValue> loader)
        {
            if (_cache.Remove(key, out TValue? cached))
            {
                _cache.Add(key, cached);
                return cached;
            }

            if (_cache.Count == maximumSize)
            {
                _cache.RemoveAt(0);
            }

            TValue value = loader(key);
            _cache.Add(key, value);
            return value;
        }
    }
}
