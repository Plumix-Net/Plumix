using System.Globalization;
using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Path = Plumix.UI.Path;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/loading_indicator.dart (and generated/loading_indicator_defaults_m3e.g.dart)

/// <summary>A Material Design loading indicator.</summary>
/// <remarks>
/// <para>
/// A loading indicator morphs between a sequence of shapes, provided by <see cref="Polygons"/>, while rotating. It
/// shows the progress of a short wait, while <see cref="CircularProgressIndicator"/> and
/// <see cref="LinearProgressIndicator"/> are better suited for longer processes. In Material 3 Expressive, it replaces
/// most uses of an indeterminate <see cref="CircularProgressIndicator"/>, including the one shown by a
/// <see cref="RefreshIndicator"/>.
/// </para>
/// <para>
/// The default loading indicator draws the morphing shape on its own; the <see cref="Contained"/> one draws it on top
/// of a container, which makes it stand out from busy content. Both can be indeterminate or determinate, depending on
/// <see cref="Value"/>: an indeterminate one keeps morphing between the polygons, looping back to the first one after
/// the last, for as long as it is shown, and a determinate one morphs from the first polygon to the last as the value
/// goes from 0.0 to 1.0, which can be used, for example, to show how far the user has pulled to refresh.
/// </para>
/// <para>
/// By default, a loading indicator is 48 by 48 logical pixels, of which the active indicator takes up 38 by 38. Its
/// size can be changed with <see cref="Constraints"/>. If the incoming constraints require a different size, it grows
/// or shrinks to fit them. At any size, the active indicator keeps the same ratio to the shortest side and is centered
/// in the middle. The default determinate and indeterminate shapes are drawn at the same size, so that a determinate
/// loading indicator can turn into an indeterminate one without a jump in size.
/// </para>
/// </remarks>
public class LoadingIndicator : StatefulWidget
{
    /// <summary>Creates a loading indicator that draws the morphing shape on its own.</summary>
    /// <remarks>
    /// The <paramref name="value"/> can either be null for an indeterminate loading indicator, or a non-null value
    /// between 0.0 and 1.0 for a determinate one. If non-null, <paramref name="polygons"/> must contain at least two
    /// shapes.
    /// </remarks>
    public LoadingIndicator(
        double? value = null,
        Color? color = null,
        IReadOnlyList<RoundedPolygon>? polygons = null,
        BoxConstraints? constraints = null,
        string? semanticsLabel = null,
        Key? key = null) : this(
            value: value,
            color: color,
            containerColor: null,
            containerShape: null,
            polygons: polygons,
            constraints: constraints,
            semanticsLabel: semanticsLabel,
            contained: false,
            key: key)
    {
    }

    private LoadingIndicator(
        double? value,
        Color? color,
        Color? containerColor,
        ShapeBorder? containerShape,
        IReadOnlyList<RoundedPolygon>? polygons,
        BoxConstraints? constraints,
        string? semanticsLabel,
        bool contained,
        Key? key) : base(key)
    {
        Value = value;
        Color = color;
        ContainerColor = containerColor;
        ContainerShape = containerShape;
        Polygons = polygons;
        Constraints = constraints;
        SemanticsLabel = semanticsLabel;
        IsContained = contained;
    }

    /// <summary>
    /// Creates a loading indicator that draws the morphing shape on top of a container. Dart's
    /// <c>LoadingIndicator.contained</c>.
    /// </summary>
    /// <remarks>
    /// The <paramref name="value"/> can either be null for an indeterminate loading indicator, or a non-null value
    /// between 0.0 and 1.0 for a determinate one. If non-null, <paramref name="polygons"/> must contain at least two
    /// shapes.
    /// </remarks>
    public static LoadingIndicator Contained(
        double? value = null,
        Color? color = null,
        Color? containerColor = null,
        ShapeBorder? containerShape = null,
        IReadOnlyList<RoundedPolygon>? polygons = null,
        BoxConstraints? constraints = null,
        string? semanticsLabel = null,
        Key? key = null) => new(
        value: value,
        color: color,
        containerColor: containerColor,
        containerShape: containerShape,
        polygons: polygons,
        constraints: constraints,
        semanticsLabel: semanticsLabel,
        contained: true,
        key: key);

    /// <summary>If non-null, the value of this loading indicator.</summary>
    /// <remarks>
    /// <para>
    /// A value of 0.0 means no progress and 1.0 means that progress is complete. The value will be clamped to be in the
    /// range 0.0 - 1.0. If null, this loading indicator is indeterminate, which means it keeps morphing between its
    /// <see cref="Polygons"/> without indicating how much actual progress is being made.
    /// </para>
    /// <para>
    /// When the value changes to null, the indicator starts morphing from its first indeterminate shape at the rotation
    /// it was last drawn at. The default determinate shapes end on the first of the default indeterminate shapes, so a
    /// determinate indicator that reaches 1.0 can turn into an indeterminate one without a visible seam, for example
    /// when a pull to refresh is released.
    /// </para>
    /// </remarks>
    public double? Value { get; }

    /// <summary>The color of the active indicator, the morphing shape.</summary>
    /// <remarks>
    /// If null, then <see cref="LoadingIndicatorThemeData.Color"/> is used. If that is also null, then
    /// <see cref="ColorScheme.Primary"/> is used for the default loading indicator, and
    /// <see cref="ColorScheme.OnPrimaryContainer"/> for the contained one.
    /// </remarks>
    public Color? Color { get; }

    /// <summary>The color of the container that the active indicator is drawn on.</summary>
    /// <remarks>
    /// Only used by the contained loading indicator. If null, then
    /// <see cref="LoadingIndicatorThemeData.ContainerColor"/> is used. If that is also null, then
    /// <see cref="ColorScheme.PrimaryContainer"/> is used.
    /// </remarks>
    public Color? ContainerColor { get; }

    /// <summary>The shape of the container that the active indicator is drawn on.</summary>
    /// <remarks>
    /// Only used by the contained loading indicator. If null, then
    /// <see cref="LoadingIndicatorThemeData.ContainerShape"/> is used. If that is also null, then a
    /// <see cref="StadiumBorder"/> is used, which is a circle at the default size.
    /// </remarks>
    public ShapeBorder? ContainerShape { get; }

    /// <summary>The sequence of shapes that this loading indicator morphs between.</summary>
    /// <remarks>
    /// <para>
    /// The shapes don't need to be normalized, as the loading indicator normalizes them and scales them to fit its
    /// size, leaving enough room for them to rotate without being clipped. Must contain at least two shapes. When the
    /// shapes change, the indicator starts over from the first of the new shapes, at the rotation it was last drawn at.
    /// </para>
    /// <para>
    /// If null, then an indeterminate loading indicator morphs between <see cref="MaterialShapes.SoftBurst"/>,
    /// <see cref="MaterialShapes.Cookie9Sided"/>, <see cref="MaterialShapes.Pentagon"/>,
    /// <see cref="MaterialShapes.Pill"/>, <see cref="MaterialShapes.Sunny"/>, <see cref="MaterialShapes.Cookie4Sided"/>
    /// and <see cref="MaterialShapes.Oval"/>. A determinate one morphs from <see cref="MaterialShapes.Circle"/> to
    /// <see cref="MaterialShapes.SoftBurst"/>, so that it can turn into an indeterminate one without a jump in shape.
    /// These default shapes are scaled together, so they are drawn at the same size.
    /// </para>
    /// </remarks>
    public IReadOnlyList<RoundedPolygon>? Polygons { get; }

    /// <summary>Defines minimum and maximum sizes for this loading indicator.</summary>
    /// <remarks>
    /// The loading indicator takes the smallest size that these constraints allow, so both a minimum width and a
    /// minimum height should usually be given. To keep a contained indicator from stretching inside a parent that
    /// forces its width or height, consider wrapping it in a <see cref="Center"/> or <see cref="Align"/> widget. If
    /// null, then <see cref="LoadingIndicatorThemeData.Constraints"/> is used. If that is also null,
    /// then a minimum width and height of 48.0 are used.
    /// </remarks>
    public BoxConstraints? Constraints { get; }

    /// <summary>The semantics label for this loading indicator.</summary>
    /// <remarks>
    /// This value indicates what is loading, such as "Loading news article" or "Refreshing page", and will be read out
    /// by screen readers.
    /// </remarks>
    public string? SemanticsLabel { get; }

    internal bool IsContained { get; }

    /// <summary>
    /// The default sequence of shapes that an indeterminate loading indicator morphs between.
    /// </summary>
    internal static IReadOnlyList<RoundedPolygon> IndeterminatePolygons => field ??= Array.AsReadOnly(
    [
        MaterialShapes.SoftBurst,
        MaterialShapes.Cookie9Sided,
        MaterialShapes.Pentagon,
        MaterialShapes.Pill,
        MaterialShapes.Sunny,
        MaterialShapes.Cookie4Sided,
        MaterialShapes.Oval,
    ]);

    /// <summary>
    /// The default sequence of shapes that a determinate loading indicator morphs between as its <see cref="Value"/>
    /// goes from 0.0 to 1.0.
    /// </summary>
    /// <remarks>
    /// It ends on <see cref="MaterialShapes.SoftBurst"/>, the first shape of <see cref="IndeterminatePolygons"/>, so a
    /// determinate loading indicator that completes can turn into an indeterminate one without a jump in shape.
    /// </remarks>
    internal static IReadOnlyList<RoundedPolygon> DeterminatePolygons => field ??= Array.AsReadOnly(
    [
        // Rotating the circle by half the angle between two of its vertices lines them up with the soft burst's, so it
        // morphs into the soft burst more smoothly.
        Rotate(MaterialShapes.Circle, 2 * Math.PI / 20),
        MaterialShapes.SoftBurst,
    ]);

    internal double? EffectiveValue => Value is double value ? Math.Clamp(value, 0.0, 1.0) : null;

    /// <summary>Rotates <paramref name="polygon"/> by <paramref name="angle"/> radians around its center.</summary>
    private static RoundedPolygon Rotate(RoundedPolygon polygon, double angle)
    {
        Offset center = polygon.CalculateBounds().Center;
        double cos = Math.Cos(angle);
        double sin = Math.Sin(angle);

        return polygon.Transformed((x, y) =>
        {
            double dx = x - center.Dx;
            double dy = y - center.Dy;
            return (center.Dx + dx * cos - dy * sin, center.Dy + dx * sin + dy * cos);
        });
    }

    public override State CreateState() => new LoadingIndicatorState();

    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        object nullDefault = DiagnosticsDefaults.NullValue;
        base.DebugFillProperties(properties);
        properties.Add(new PercentProperty("value", Value, showName: false, ifNull: "<indeterminate>"));
        properties.Add(new ColorProperty("color", Color, defaultValue: nullDefault));
        properties.Add(new ColorProperty("containerColor", ContainerColor, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<ShapeBorder>(
            "containerShape",
            ContainerShape,
            defaultValue: nullDefault));
        properties.Add(new IterableProperty<RoundedPolygon>("polygons", Polygons, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<BoxConstraints?>("constraints", Constraints, defaultValue: nullDefault));
        properties.Add(new StringProperty("semanticsLabel", SemanticsLabel, defaultValue: nullDefault));
        properties.Add(new FlagProperty("contained", value: IsContained, ifTrue: "contained"));
    }
}

/// <summary>
/// Dart's private <c>_LoadingIndicatorPose</c>: the shape and rotation of a loading indicator at one point in time.
/// </summary>
internal readonly record struct LoadingIndicatorPose(int MorphIndex, double MorphProgress, double Rotation)
{
    /// <summary>How long the indeterminate indicator takes to morph from one shape to the next.</summary>
    private static readonly TimeSpan MorphInterval = TimeSpan.FromMilliseconds(650);

    /// <summary>
    /// How long the indeterminate indicator takes to complete one full turn of its constant rotation, on top of the
    /// rotation that comes with each morph.
    /// </summary>
    private static readonly TimeSpan GlobalRotationDuration = TimeSpan.FromMilliseconds(4666);

    /// <summary>The spring that drives each indeterminate morph.</summary>
    /// <remarks>
    /// Its overshoot carries the morph slightly past its end shape, which gives the indicator its bounce. Unlike
    /// Compose, which stops the spring early and snaps it back to the end shape, the spring runs for the whole
    /// <see cref="MorphInterval"/>.
    /// </remarks>
    private static readonly SpringSimulation MorphSpring = new(
        SpringDescription.WithDampingRatio(mass: 1, stiffness: 200, ratio: 0.6),
        0,
        1,
        0,
        snapToEnd: true);

    /// <summary>
    /// The rotation of a determinate loading indicator at <paramref name="value"/>, which turns counterclockwise by
    /// half a turn over the whole range.
    /// </summary>
    public static double DeterminateRotation(double value) => -value * Math.PI;

    /// <summary>
    /// The pose of a determinate loading indicator with <paramref name="morphCount"/> morphs at
    /// <paramref name="value"/>.
    /// </summary>
    public static LoadingIndicatorPose Determinate(double value, int morphCount)
    {
        // A determinate indicator spends an equal share of its value on each morph. Without the special case, a value
        // of 1.0 would land at the start of a morph past the last one.
        return new LoadingIndicatorPose(
            MorphIndex: Math.Min((int)Math.Floor(value * morphCount), morphCount - 1),
            MorphProgress: value == 1.0 ? 1.0 : value * morphCount % 1.0,
            Rotation: DeterminateRotation(value));
    }

    /// <summary>
    /// The pose of an indeterminate loading indicator with <paramref name="morphCount"/> morphs,
    /// <paramref name="elapsed"/> into an animation that started at <paramref name="startRotation"/>.
    /// </summary>
    public static LoadingIndicatorPose Indeterminate(TimeSpan elapsed, int morphCount, double startRotation)
    {
        long completedMorphs = elapsed.Ticks / MorphInterval.Ticks;
        double morphProgress = MorphSpring.X(
            (double)(elapsed.Ticks % MorphInterval.Ticks) / TimeSpan.TicksPerSecond);
        double globalTurns = (double)(elapsed.Ticks % GlobalRotationDuration.Ticks) / GlobalRotationDuration.Ticks;
        // Each morph adds a quarter turn on top of the constant rotation.
        double morphTurns = (completedMorphs % 4 + morphProgress) / 4;

        return new LoadingIndicatorPose(
            MorphIndex: (int)(completedMorphs % morphCount),
            MorphProgress: morphProgress,
            Rotation: startRotation + 2 * Math.PI * (globalTurns + morphTurns));
    }
}

/// <summary>Dart's private <c>_LoadingIndicatorState</c>.</summary>
/// <remarks>
/// Dart mixes in <c>SingleTickerProviderStateMixin</c>; every Plumix <see cref="State"/> is already a ticker provider.
/// </remarks>
internal sealed class LoadingIndicatorState : State<LoadingIndicator>
{
    /// <summary>How long the indeterminate animation has been running.</summary>
    /// <remarks>
    /// The whole indeterminate animation is derived from this single clock, so that each morph and the constant
    /// rotation stay in step with each other.
    /// </remarks>
    private readonly ValueNotifier<TimeSpan> _elapsed = new(TimeSpan.Zero);

    private Ticker _ticker = null!;

    /// <summary>
    /// The rotation that the indeterminate animation starts from, which carries over the rotation that the indicator
    /// was last drawn at.
    /// </summary>
    private double _indeterminateStartRotation;

    private IReadOnlyList<RoundedPolygon> _polygons = [];
    private IReadOnlyList<Morph> _morphs = [];

    /// <summary>
    /// The factor that scales the shapes so that they fit in the indicator's bounds in any rotation.
    /// </summary>
    private double _scaleFactor;

    /// <summary>
    /// The scale factor shared by the default determinate and indeterminate shapes, so that one can turn into the other
    /// without changing size.
    /// </summary>
    /// <remarks>
    /// Compose scales each sequence on its own instead, which draws its determinate shapes larger than its
    /// indeterminate ones.
    /// </remarks>
    private static readonly Lazy<double> DefaultScaleFactor = new(() => CalculateScaleFactor(
    [
        .. LoadingIndicator.DeterminatePolygons,
        .. LoadingIndicator.IndeterminatePolygons,
    ]));

    /// <summary>The morphs between the default indeterminate shapes.</summary>
    /// <remarks>
    /// Building morphs is the most expensive part of setting up an indicator, so the morphs between the default shapes
    /// are built once and shared.
    /// </remarks>
    private static readonly Lazy<IReadOnlyList<Morph>> DefaultIndeterminateMorphs =
        new(() => BuildMorphs(LoadingIndicator.IndeterminatePolygons, loops: true));

    /// <summary>
    /// The morphs between the default determinate shapes. See <see cref="DefaultIndeterminateMorphs"/> for why they are
    /// shared.
    /// </summary>
    private static readonly Lazy<IReadOnlyList<Morph>> DefaultDeterminateMorphs =
        new(() => BuildMorphs(LoadingIndicator.DeterminatePolygons, loops: false));

    public override void InitState()
    {
        base.InitState();
        _ticker = CreateTicker(elapsed => _elapsed.Value = elapsed);
        UpdateMorphs();
        UpdateTicker();
    }

    public override void DidUpdateWidget(LoadingIndicator oldWidget)
    {
        base.DidUpdateWidget(oldWidget);

        double? oldValue = oldWidget.EffectiveValue;
        if (oldValue is null != Widget.EffectiveValue is null || !_polygons.SequenceEqual(EffectivePolygons))
        {
            // The new shapes start from the first one, but keep the rotation that the indicator was last drawn at, so
            // that they don't jump.
            _indeterminateStartRotation = oldValue is double value
                ? LoadingIndicatorPose.DeterminateRotation(value)
                : LoadingIndicatorPose
                    .Indeterminate(_elapsed.Value, _morphs.Count, _indeterminateStartRotation)
                    .Rotation;
            UpdateMorphs();
            _ticker.Stop();
            _elapsed.Value = TimeSpan.Zero;
        }

        UpdateTicker();
    }

    public override void Dispose()
    {
        _ticker.Dispose();
        _elapsed.Dispose();
        base.Dispose();
    }

    private IReadOnlyList<RoundedPolygon> EffectivePolygons =>
        Widget.Polygons
        ?? (Widget.EffectiveValue is null
            ? LoadingIndicator.IndeterminatePolygons
            : LoadingIndicator.DeterminatePolygons);

    private void UpdateMorphs()
    {
        _polygons = Widget.Polygons is null ? EffectivePolygons : [.. Widget.Polygons];
        DebugAssertions.Assert(
            _polygons.Count >= 2,
            "A LoadingIndicator needs at least two polygons to morph between, "
            + $"but {_polygons.Count} were provided.");

        bool isIndeterminate = Widget.EffectiveValue is null;
        if (Widget.Polygons is null)
        {
            _morphs = isIndeterminate ? DefaultIndeterminateMorphs.Value : DefaultDeterminateMorphs.Value;
            _scaleFactor = DefaultScaleFactor.Value;
        }
        else
        {
            _morphs = BuildMorphs(_polygons, loops: isIndeterminate);
            _scaleFactor = CalculateScaleFactor(_polygons);
        }
    }

    /// <summary>Builds the morphs between each of <paramref name="polygons"/> and the next one.</summary>
    /// <remarks>
    /// If <paramref name="loops"/> is true, which it is for an indeterminate indicator, then an extra morph goes from
    /// the last shape back to the first one.
    /// </remarks>
    private static IReadOnlyList<Morph> BuildMorphs(IReadOnlyList<RoundedPolygon> polygons, bool loops)
    {
        RoundedPolygon[] normalized = [.. polygons.Select(polygon => polygon.Normalized())];
        var morphs = new Morph[normalized.Length - (loops ? 0 : 1)];
        for (int i = 0; i < morphs.Length; i++)
        {
            morphs[i] = new Morph(normalized[i], normalized[(i + 1) % normalized.Length]);
        }

        return morphs;
    }

    /// <summary>
    /// Calculates the factor that scales <paramref name="polygons"/> so that they fit in the indicator's bounds in any
    /// rotation.
    /// </summary>
    /// <remarks>
    /// The bounds of a shape only fit it in its current rotation, while its max bounds fit it in any rotation. The
    /// ratio between the two is how much the shape has to shrink to never get clipped as it rotates.
    /// </remarks>
    private static double CalculateScaleFactor(IReadOnlyList<RoundedPolygon> polygons)
    {
        double scaleFactor = 1.0;

        foreach (RoundedPolygon polygon in polygons)
        {
            // The approximate bounds are what each shape is normalized by.
            Rect bounds = polygon.CalculateApproximateBounds();
            Rect maxBounds = polygon.CalculateMaxBounds();
            // A shape collapsed into a point, such as the start of a shape that grows in, says nothing about how much
            // the others need to shrink.
            if (maxBounds.IsEmpty || (bounds.Width <= 0 && bounds.Height <= 0))
            {
                continue;
            }

            // Taking the larger of the two ratios keeps an elongated shape, like a pill, from shrinking all the others
            // too much.
            scaleFactor = Math.Min(
                scaleFactor,
                Math.Max(bounds.Width / maxBounds.Width, bounds.Height / maxBounds.Height));
        }

        return scaleFactor;
    }

    private void UpdateTicker()
    {
        if (Widget.EffectiveValue is null)
        {
            if (!_ticker.IsActive)
            {
                _ticker.Start();
            }
        }
        else if (_ticker.IsActive)
        {
            _ticker.Stop();
        }
    }

    public override Widget Build(BuildContext context)
    {
        LoadingIndicatorThemeData theme = LoadingIndicatorTheme.Of(context);
        LoadingIndicatorThemeData defaults = Widget.IsContained
            ? LoadingIndicatorDefaultsM3E.Contained(context)
            : LoadingIndicatorDefaultsM3E.Default(context);

        Widget result = new CustomPaint(painter: new LoadingIndicatorPainter(
            morphs: _morphs,
            value: Widget.EffectiveValue,
            elapsed: _elapsed,
            indeterminateStartRotation: _indeterminateStartRotation,
            color: Widget.Color ?? theme.Color ?? defaults.Color!,
            scaleFactor: _scaleFactor * LoadingIndicatorDefaultsM3E.ActiveIndicatorScale));

        if (Widget.IsContained)
        {
            result = new DecoratedBox(
                decoration: new ShapeDecoration(
                    Color: Widget.ContainerColor ?? theme.ContainerColor ?? defaults.ContainerColor,
                    Shape: Widget.ContainerShape ?? theme.ContainerShape ?? defaults.ContainerShape!),
                child: result);
        }

        double? value = Widget.EffectiveValue;
        bool isProgressBar = value is not null;

        return new Semantics(
            container: true,
            label: Widget.SemanticsLabel,
            role: isProgressBar ? SemanticsRole.ProgressBar : SemanticsRole.LoadingSpinner,
            minValue: isProgressBar ? "0" : null,
            maxValue: isProgressBar ? "100" : null,
            value: value is double progress
                ? Math.Round(progress * 100, MidpointRounding.AwayFromZero).ToString(CultureInfo.InvariantCulture)
                : null,
            child: new ConstrainedBox(
                constraints: Widget.Constraints ?? theme.Constraints ?? defaults.Constraints!.Value,
                child: result));
    }
}

/// <summary>Dart's private <c>_LoadingIndicatorPainter</c>.</summary>
internal sealed class LoadingIndicatorPainter(
    IReadOnlyList<Morph> morphs,
    double? value,
    IValueListenable<TimeSpan> elapsed,
    double indeterminateStartRotation,
    Color color,
    double scaleFactor) : CustomPainter(repaint: elapsed)
{
    public IReadOnlyList<Morph> Morphs { get; } = morphs;

    /// <summary>The value of a determinate indicator, or null for an indeterminate one.</summary>
    public double? Value { get; } = value;

    /// <summary>How long the indeterminate animation has been running.</summary>
    public IValueListenable<TimeSpan> Elapsed { get; } = elapsed;

    public double IndeterminateStartRotation { get; } = indeterminateStartRotation;

    public Color Color { get; } = color;

    /// <summary>The size of the shape relative to the shortest side of the indicator.</summary>
    public double ScaleFactor { get; } = scaleFactor;

    public override void Paint(Canvas canvas, Size size)
    {
        LoadingIndicatorPose pose = Value is double value
            ? LoadingIndicatorPose.Determinate(value, Morphs.Count)
            : LoadingIndicatorPose.Indeterminate(Elapsed.Value, Morphs.Count, IndeterminateStartRotation);
        double side = size.ShortestSide * ScaleFactor;
        Path path = Morphs[pose.MorphIndex].ToPath(pose.MorphProgress);
        // Centering the shape by its bounds, rather than its polygon's center, keeps lopsided shapes from wobbling as
        // they rotate.
        Offset pathCenter = path.GetBounds().Center;
        Offset center = size.Center(Offset.Zero);

        canvas.Save();
        canvas.Translate(center.Dx, center.Dy);
        canvas.Rotate(pose.Rotation);
        canvas.Scale(side);
        canvas.Translate(-pathCenter.Dx, -pathCenter.Dy);
        canvas.DrawPath(path, new Paint { Color = Color });
        canvas.Restore();
    }

    public override bool ShouldRepaint(CustomPainter oldDelegate)
    {
        var oldPainter = (LoadingIndicatorPainter)oldDelegate;
        return !ReferenceEquals(oldPainter.Morphs, Morphs)
               || oldPainter.Value != Value
               || !ReferenceEquals(oldPainter.Elapsed, Elapsed)
               || oldPainter.IndeterminateStartRotation != IndeterminateStartRotation
               || oldPainter.Color != Color
               || oldPainter.ScaleFactor != ScaleFactor;
    }
}

/// <summary>
/// Dart's generated <c>_LoadingIndicatorDefaultsM3E</c> and <c>_ContainedLoadingIndicatorDefaultsM3E</c>, materialized
/// as values. They are the Material Design token data; do not edit them by hand.
/// </summary>
internal static class LoadingIndicatorDefaultsM3E
{
    /// <summary>The size of the active indicator relative to the shortest side of the loading indicator.</summary>
    public const double ActiveIndicatorScale = 38.0 / 48.0;

    public static LoadingIndicatorThemeData Default(BuildContext context) => new(
        Color: Theme.Of(context).ColorScheme.Primary,
        Constraints: new BoxConstraints(MinWidth: 48.0, MinHeight: 48.0));

    public static LoadingIndicatorThemeData Contained(BuildContext context)
    {
        ColorScheme colors = Theme.Of(context).ColorScheme;
        return new LoadingIndicatorThemeData(
            Color: colors.OnPrimaryContainer,
            ContainerColor: colors.PrimaryContainer,
            ContainerShape: new StadiumBorder(),
            Constraints: new BoxConstraints(MinWidth: 48.0, MinHeight: 48.0));
    }
}
