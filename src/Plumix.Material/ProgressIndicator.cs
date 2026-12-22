using System.Globalization;
using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/progress_indicator.dart

/// <summary>The library's private constants (<c>_kIndeterminateLinearDuration</c> and its neighbours).</summary>
internal static class ProgressIndicatorConstants
{
    public const int IndeterminateLinearDuration = 1800;
    public const int IndeterminateCircularDuration = 1333 * 2222;

    /// <summary>The progress value below which the track gap is scaled down, so it does not jump in.</summary>
    public const double TrackGapRampDownThreshold = 0.01;

    public const string ValueControllerAssertion =
        "A progress indicator cannot have both a value and a controller.\n"
        + "The \"value\" property is for a determinate indicator with a specific progress, "
        + "while the \"controller\" is for controlling the animation of an indeterminate indicator.\n"
        + "To resolve this, provide only one of the two properties.";
}

/// <summary>Dart's private <c>_ActivityIndicatorType</c>.</summary>
internal enum ActivityIndicatorType
{
    Material,
    Adaptive,
}

/// <summary>A base class for Material Design progress indicators.</summary>
public abstract class ProgressIndicator : StatefulWidget
{
    /// <summary>Creates a progress indicator; a null <paramref name="value"/> makes it indeterminate.</summary>
    protected ProgressIndicator(
        double? value = null,
        Color? backgroundColor = null,
        Color? color = null,
        Animation<Color?>? valueColor = null,
        string? semanticsLabel = null,
        string? semanticsValue = null,
        Key? key = null) : base(key)
    {
        Value = value;
        BackgroundColor = backgroundColor;
        Color = color;
        ValueColor = valueColor;
        SemanticsLabel = semanticsLabel;
        SemanticsValue = semanticsValue;
    }

    /// <summary>
    /// The value of this progress indicator, clamped to 0.0–1.0; null for an indeterminate indicator, which shows
    /// that progress is being made without saying how much remains.
    /// </summary>
    public double? Value { get; }

    /// <summary>Dart's private <c>_effectiveValue</c>.</summary>
    internal double? EffectiveValue => Value is { } value ? Math.Clamp(value, 0.0, 1.0) : null;

    /// <summary>The progress indicator's background color; how it is used depends on the subclass.</summary>
    public Color? BackgroundColor { get; }

    /// <summary>
    /// The progress indicator's color, used when <see cref="ValueColor"/> is null; falls back to the ambient
    /// <see cref="ProgressIndicatorThemeData.Color"/>, then to <see cref="ColorScheme.Primary"/>.
    /// </summary>
    public Color? Color { get; }

    /// <summary>The progress indicator's color as an animated value; it wins over <see cref="Color"/>.</summary>
    public Animation<Color?>? ValueColor { get; }

    /// <summary>The semantics label of this progress indicator, announced by screen readers.</summary>
    public string? SemanticsLabel { get; }

    /// <summary>
    /// The semantics value of this progress indicator; a determinate indicator reads its percentage by default.
    /// </summary>
    public string? SemanticsValue { get; }

    /// <summary>Dart's private <c>_getValueColor</c>.</summary>
    internal Color GetValueColor(BuildContext context, Color? defaultColor = null)
    {
        return ValueColor?.Value
               ?? Color
               ?? ProgressIndicatorTheme.Of(context).Color
               ?? defaultColor
               ?? Theme.Of(context).ColorScheme.Primary;
    }

    /// <inheritdoc />
    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new PercentProperty("value", Value, showName: false, ifNull: "<indeterminate>"));
    }

    /// <summary>Dart's private <c>_buildSemanticsWrapper</c>.</summary>
    internal Widget BuildSemanticsWrapper(BuildContext context, Widget child)
    {
        bool isProgressBar = false;
        string? expandedSemanticsValue = SemanticsValue;
        if (EffectiveValue is { } value)
        {
            expandedSemanticsValue ??= ((int)Math.Round(value * 100, MidpointRounding.AwayFromZero))
                .ToString(CultureInfo.InvariantCulture);
            isProgressBar = true;
        }

        return new Semantics(
            label: SemanticsLabel,
            role: isProgressBar ? SemanticsRole.ProgressBar : SemanticsRole.LoadingSpinner,
            minValue: isProgressBar ? "0" : null,
            maxValue: isProgressBar ? "100" : null,
            value: expandedSemanticsValue,
            child: child);
    }
}

/// <summary>Dart's private <c>_LinearProgressIndicatorPainter</c>.</summary>
internal sealed class LinearProgressIndicatorPainter(
    Color trackColor,
    Color valueColor,
    double? value,
    double animationValue,
    TextDirection textDirection,
    BorderRadiusGeometry? indicatorBorderRadius,
    Color? stopIndicatorColor,
    double? stopIndicatorRadius,
    double? trackGap) : CustomPainter
{
    private const double Duration = ProgressIndicatorConstants.IndeterminateLinearDuration;

    // The indeterminate progress animation displays two lines whose leading (head) and trailing (tail) endpoints
    // are defined by the following four curves.
    public static readonly Curve Line1Head = new Interval(
        0.0,
        750.0 / Duration,
        curve: new Cubic(0.2, 0.0, 0.8, 1.0));

    public static readonly Curve Line1Tail = new Interval(
        333.0 / Duration,
        (333.0 + 750.0) / Duration,
        curve: new Cubic(0.4, 0.0, 1.0, 1.0));

    public static readonly Curve Line2Head = new Interval(
        1000.0 / Duration,
        (1000.0 + 567.0) / Duration,
        curve: new Cubic(0.0, 0.0, 0.65, 1.0));

    public static readonly Curve Line2Tail = new Interval(
        1267.0 / Duration,
        (1267.0 + 533.0) / Duration,
        curve: new Cubic(0.10, 0.0, 0.45, 1.0));

    public Color TrackColor { get; } = trackColor;

    public Color ValueColor { get; } = valueColor;

    public double? Value { get; } = value;

    public double AnimationValue { get; } = animationValue;

    public TextDirection TextDirection { get; } = textDirection;

    public BorderRadiusGeometry? IndicatorBorderRadius { get; } = indicatorBorderRadius;

    public Color? StopIndicatorColor { get; } = stopIndicatorColor;

    public double? StopIndicatorRadius { get; } = stopIndicatorRadius;

    public double? TrackGap { get; } = trackGap;

    public override void Paint(PaintingContext context, Size size)
    {
        Canvas canvas = context.Canvas;
        double effectiveTrackGap = TrackGap ?? 0.0;

        void DrawLinearIndicator(double startFraction, double endFraction, Color color)
        {
            if (endFraction - startFraction <= 0)
            {
                return;
            }

            bool isLtr = TextDirection == TextDirection.Ltr;
            double left = (isLtr ? startFraction : 1 - endFraction) * size.Width;
            double right = (isLtr ? endFraction : 1 - startFraction) * size.Width;

            Rect rect = Rect.FromLTRB(left, 0, right, size.Height);
            var paint = new Paint { Color = color };

            if (IndicatorBorderRadius is { } borderRadius)
            {
                RRect rrect = borderRadius.Resolve(TextDirection).ToRRect(rect);
                canvas.DrawRRect(rrect, paint);
            }
            else
            {
                canvas.DrawRect(rect, paint);
            }
        }

        void DrawStopIndicator()
        {
            // Limit the stop indicator radius to the height of the indicator.
            double maxRadius = size.Height / 2;
            double radius = Math.Min(StopIndicatorRadius!.Value, maxRadius);
            var indicatorPaint = new Paint { Color = StopIndicatorColor! };
            Offset position = TextDirection switch
            {
                TextDirection.Rtl => new Offset(maxRadius, maxRadius),
                _ => new Offset(size.Width - maxRadius, maxRadius),
            };
            canvas.DrawCircle(position, radius, indicatorPaint);
        }

        // Calculates a track gap fraction that is scaled proportionally to a given value, so that the gap grows
        // smoothly from 0 instead of appearing at once.
        static double GetEffectiveTrackGapFraction(double currentValue, double trackGapFraction)
        {
            return trackGapFraction
                   * Math.Clamp(currentValue, 0, ProgressIndicatorConstants.TrackGapRampDownThreshold)
                   / ProgressIndicatorConstants.TrackGapRampDownThreshold;
        }

        double trackGapFraction = effectiveTrackGap / size.Width;
        double? effectiveValue = Value is { } rawValue ? Math.Clamp(rawValue, 0.0, 1.0) : null;

        // Determinate progress indicator.
        if (effectiveValue is { } determinateValue)
        {
            double trackStartFraction = trackGapFraction > 0
                ? determinateValue + GetEffectiveTrackGapFraction(determinateValue, trackGapFraction)
                : 0;

            // Draw the track.
            if (trackStartFraction < 1)
            {
                DrawLinearIndicator(startFraction: trackStartFraction, endFraction: 1, color: TrackColor);
            }

            // Draw the stop indicator.
            if (StopIndicatorRadius is > 0)
            {
                DrawStopIndicator();
            }

            // Draw the active indicator.
            if (determinateValue > 0)
            {
                DrawLinearIndicator(startFraction: 0, endFraction: determinateValue, color: ValueColor);
            }

            return;
        }

        // Indeterminate progress indicator.
        double firstLineHead = Line1Head.Transform(AnimationValue);
        double firstLineTail = Line1Tail.Transform(AnimationValue);
        double secondLineHead = Line2Head.Transform(AnimationValue);
        double secondLineTail = Line2Tail.Transform(AnimationValue);

        // Draw the track before line 1.
        if (firstLineHead < 1 - trackGapFraction)
        {
            double trackStartFraction = firstLineHead > 0
                ? firstLineHead + GetEffectiveTrackGapFraction(firstLineHead, trackGapFraction)
                : 0;
            DrawLinearIndicator(startFraction: trackStartFraction, endFraction: 1, color: TrackColor);
        }

        // Draw the line 1.
        if (firstLineHead - firstLineTail > 0)
        {
            DrawLinearIndicator(startFraction: firstLineTail, endFraction: firstLineHead, color: ValueColor);
        }

        // Draw the track between line 1 and line 2.
        if (firstLineTail > trackGapFraction)
        {
            double trackStartFraction = secondLineHead > 0
                ? secondLineHead + GetEffectiveTrackGapFraction(secondLineHead, trackGapFraction)
                : 0;
            double trackEndFraction = firstLineTail < 1
                ? firstLineTail - GetEffectiveTrackGapFraction(1 - firstLineTail, trackGapFraction)
                : 1;
            DrawLinearIndicator(startFraction: trackStartFraction, endFraction: trackEndFraction, color: TrackColor);
        }

        // Draw the line 2.
        if (secondLineHead - secondLineTail > 0)
        {
            DrawLinearIndicator(startFraction: secondLineTail, endFraction: secondLineHead, color: ValueColor);
        }

        // Draw the track after line 2.
        if (secondLineTail > trackGapFraction)
        {
            double trackEndFraction = secondLineTail < 1
                ? secondLineTail - GetEffectiveTrackGapFraction(1 - secondLineTail, trackGapFraction)
                : 1;
            DrawLinearIndicator(startFraction: 0, endFraction: trackEndFraction, color: TrackColor);
        }
    }

    public override bool ShouldRepaint(CustomPainter oldDelegate)
    {
        var oldPainter = (LinearProgressIndicatorPainter)oldDelegate;
        return oldPainter.TrackColor != TrackColor
               || oldPainter.ValueColor != ValueColor
               || oldPainter.Value != Value
               || oldPainter.AnimationValue != AnimationValue
               || oldPainter.TextDirection != TextDirection
               || !Equals(oldPainter.IndicatorBorderRadius, IndicatorBorderRadius)
               || oldPainter.StopIndicatorColor != StopIndicatorColor
               || oldPainter.StopIndicatorRadius != StopIndicatorRadius
               || oldPainter.TrackGap != TrackGap;
    }
}

/// <summary>A Material Design linear progress indicator, also known as a progress bar.</summary>
public class LinearProgressIndicator : ProgressIndicator
{
    /// <summary>The default duration of the indeterminate animation.</summary>
    public static readonly TimeSpan DefaultAnimationDuration =
        TimeSpan.FromMilliseconds(ProgressIndicatorConstants.IndeterminateLinearDuration);

    /// <summary>Creates a linear progress indicator.</summary>
    /// <remarks><paramref name="value"/> and <paramref name="controller"/> cannot both be set.</remarks>
    public LinearProgressIndicator(
        double? value = null,
        Color? backgroundColor = null,
        Color? color = null,
        Animation<Color?>? valueColor = null,
        double? minHeight = null,
        BorderRadiusGeometry? borderRadius = null,
        Color? stopIndicatorColor = null,
        double? stopIndicatorRadius = null,
        double? trackGap = null,
        bool? year2023 = null,
        AnimationController? controller = null,
        string? semanticsLabel = null,
        string? semanticsValue = null,
        Key? key = null) : base(
            value: value,
            backgroundColor: backgroundColor,
            color: color,
            valueColor: valueColor,
            semanticsLabel: semanticsLabel,
            semanticsValue: semanticsValue,
            key: key)
    {
        DebugAssertions.Assert(minHeight is null or > 0);
        DebugAssertions.Assert(
            value is null || controller is null,
            ProgressIndicatorConstants.ValueControllerAssertion);
        MinHeight = minHeight;
        BorderRadius = borderRadius;
        StopIndicatorColor = stopIndicatorColor;
        StopIndicatorRadius = stopIndicatorRadius;
        TrackGap = trackGap;
        Year2023 = year2023;
        Controller = controller;
    }

    /// <summary>
    /// The minimum height of the line; <see cref="ProgressIndicatorThemeData.LinearMinHeight"/>, then 4 by default.
    /// </summary>
    public double? MinHeight { get; }

    /// <summary>The border radius of both the indicator and the track.</summary>
    public BorderRadiusGeometry? BorderRadius { get; }

    /// <summary>The color of the stop indicator; ignored when <see cref="Year2023"/> is true.</summary>
    public Color? StopIndicatorColor { get; }

    /// <summary>The radius of the stop indicator; ignored when <see cref="Year2023"/> is true.</summary>
    public double? StopIndicatorRadius { get; }

    /// <summary>The gap between the indicator and the track; ignored when <see cref="Year2023"/> is true.</summary>
    public double? TrackGap { get; }

    /// <summary>
    /// When true, the default, uses the 2023 Material Design 3 appearance; false opts into the 2024 one.
    /// </summary>
    public bool? Year2023 { get; }

    /// <summary>Drives the indeterminate animation instead of the indicator's own controller.</summary>
    public AnimationController? Controller { get; }

    public override State CreateState() => new LinearProgressIndicatorState();
}

/// <summary>Dart's private <c>_LinearProgressIndicatorState</c>.</summary>
internal sealed class LinearProgressIndicatorState : State<LinearProgressIndicator>
{
    private AnimationController _internalController = null!;

    public override void InitState()
    {
        base.InitState();
        _internalController = new AnimationController(
            duration: LinearProgressIndicator.DefaultAnimationDuration,
            vsync: this);
        UpdateControllerAnimatingStatus();
    }

    public override void DidUpdateWidget(LinearProgressIndicator oldWidget)
    {
        base.DidUpdateWidget(oldWidget);
        UpdateControllerAnimatingStatus();
    }

    public override void Dispose()
    {
        _internalController.Dispose();
        base.Dispose();
    }

    private AnimationController Controller =>
        Widget.Controller
        ?? Context.GetInheritedWidgetOfExactType<ProgressIndicatorTheme>()?.Data.Controller
        ?? Context.FindAncestorWidgetOfExactType<Theme>()?.Data.ProgressIndicatorTheme.Controller
        ?? _internalController;

    private void UpdateControllerAnimatingStatus()
    {
        if (Widget.EffectiveValue is null && !_internalController.IsAnimating)
        {
            _internalController.Repeat();
        }
        else if (Widget.EffectiveValue is not null && _internalController.IsAnimating)
        {
            _internalController.Stop();
        }
    }

    private Widget BuildIndicator(BuildContext context, double animationValue, TextDirection textDirection)
    {
        ProgressIndicatorThemeData indicatorTheme = ProgressIndicatorTheme.Of(context);
        bool year2023 = Widget.Year2023 ?? indicatorTheme.Year2023 ?? true;
        ThemeData theme = Theme.Of(context);
        ProgressIndicatorThemeData defaults = theme.UseMaterial3
            ? year2023
                ? LinearProgressIndicatorDefaults.M3Year2023(theme)
                : LinearProgressIndicatorDefaults.M3(theme)
            : LinearProgressIndicatorDefaults.M2(theme);
        Color trackColor =
            Widget.BackgroundColor ?? indicatorTheme.LinearTrackColor ?? defaults.LinearTrackColor!;
        double minHeight =
            Widget.MinHeight ?? indicatorTheme.LinearMinHeight ?? defaults.LinearMinHeight!.Value;
        BorderRadiusGeometry? borderRadius =
            Widget.BorderRadius ?? indicatorTheme.BorderRadius ?? defaults.BorderRadius;
        Color? stopIndicatorColor = !year2023
            ? Widget.StopIndicatorColor ?? indicatorTheme.StopIndicatorColor ?? defaults.StopIndicatorColor
            : null;
        double? stopIndicatorRadius = !year2023
            ? Widget.StopIndicatorRadius ?? indicatorTheme.StopIndicatorRadius ?? defaults.StopIndicatorRadius
            : null;
        double? trackGap = !year2023
            ? Widget.TrackGap ?? indicatorTheme.TrackGap ?? defaults.TrackGap
            : null;

        Widget result = new ConstrainedBox(
            constraints: new BoxConstraints(MinWidth: double.PositiveInfinity, MinHeight: minHeight),
            child: new CustomPaint(
                painter: new LinearProgressIndicatorPainter(
                    trackColor: trackColor,
                    valueColor: Widget.GetValueColor(context, defaultColor: defaults.Color),
                    value: Widget.EffectiveValue, // may be null
                    animationValue: animationValue, // ignored if EffectiveValue is not null
                    textDirection: textDirection,
                    indicatorBorderRadius: borderRadius,
                    stopIndicatorColor: stopIndicatorColor,
                    stopIndicatorRadius: stopIndicatorRadius,
                    trackGap: trackGap)));

        // Clip is only needed with indeterminate progress indicators.
        if (borderRadius is not null && Widget.EffectiveValue is null)
        {
            result = new ClipRRect(borderRadius: borderRadius, child: result);
        }

        return Widget.BuildSemanticsWrapper(context: context, child: result);
    }

    public override Widget Build(BuildContext context)
    {
        TextDirection textDirection = Directionality.Of(context);

        if (Widget.EffectiveValue is not null)
        {
            return BuildIndicator(context, Controller.Value, textDirection);
        }

        return new AnimatedBuilder(
            animation: Controller.View,
            builder: (builderContext, _) => BuildIndicator(builderContext, Controller.Value, textDirection));
    }
}

/// <summary>Dart's private <c>_CircularProgressIndicatorPainter</c>.</summary>
internal class CircularProgressIndicatorPainter : CustomPainter
{
    private const double TwoPi = Math.PI * 2.0;
    private const double Epsilon = .001;

    // Canvas.DrawArc(0, 2*PI) doesn't draw anything, so just get close.
    private const double Sweep = TwoPi - Epsilon;
    private const double StartAngle = -Math.PI / 2.0;

    public CircularProgressIndicatorPainter(
        Color valueColor,
        double? value,
        double headValue,
        double tailValue,
        double offsetValue,
        double rotationValue,
        double strokeWidth,
        double strokeAlign,
        Color? trackColor = null,
        StrokeCap? strokeCap = null,
        double? trackGap = null,
        bool year2023 = true)
    {
        TrackColor = trackColor;
        ValueColor = valueColor;
        Value = value;
        HeadValue = headValue;
        TailValue = tailValue;
        OffsetValue = offsetValue;
        RotationValue = rotationValue;
        StrokeWidth = strokeWidth;
        StrokeAlign = strokeAlign;
        StrokeCap = strokeCap;
        TrackGap = trackGap;
        Year2023 = year2023;
        ArcStart = value is not null
            ? StartAngle
            : StartAngle
              + tailValue * 3 / 2 * Math.PI
              + rotationValue * Math.PI * 2.0
              + offsetValue * 0.5 * Math.PI;
        ArcSweep = value is { } determinateValue
            ? Math.Clamp(determinateValue, 0.0, 1.0) * Sweep
            : Math.Max(headValue * 3 / 2 * Math.PI - tailValue * 3 / 2 * Math.PI, Epsilon);
    }

    public Color? TrackColor { get; }

    public Color ValueColor { get; }

    public double? Value { get; }

    public double HeadValue { get; }

    public double TailValue { get; }

    public double OffsetValue { get; }

    public double RotationValue { get; }

    public double StrokeWidth { get; }

    public double StrokeAlign { get; }

    public double ArcStart { get; }

    public double ArcSweep { get; }

    public StrokeCap? StrokeCap { get; }

    public double? TrackGap { get; }

    public bool Year2023 { get; }

    public override void Paint(PaintingContext context, Size size)
    {
        Canvas canvas = context.Canvas;
        var paint = new Paint
        {
            Color = ValueColor,
            StrokeWidth = StrokeWidth,
            Style = PaintingStyle.Stroke,
        };

        // Use the negative operator as intended to keep the exposed constant value as users are already familiar
        // with.
        double strokeOffset = StrokeWidth / 2 * -StrokeAlign;
        var arcBaseOffset = new Offset(strokeOffset, strokeOffset);
        var arcActualSize = new Size(size.Width - strokeOffset * 2, size.Height - strokeOffset * 2);
        bool hasGap = TrackGap is > 0;

        if (TrackColor is not null)
        {
            var backgroundPaint = new Paint
            {
                Color = TrackColor,
                StrokeWidth = StrokeWidth,
                StrokeCap = StrokeCap ?? UI.StrokeCap.Round,
                Style = PaintingStyle.Stroke,
            };

            // If hasGap is true, draw the background arc with a gap.
            if (hasGap && Value is > Epsilon)
            {
                double value = Value.Value;
                double arcRadius = arcActualSize.ShortestSide / 2;
                double strokeRadius = StrokeWidth / arcRadius;
                double gapRadius = TrackGap!.Value / arcRadius;
                double startGap = strokeRadius + gapRadius;
                double endGap = value < Epsilon ? startGap : startGap * 2;
                double startSweep = (-Math.PI / 2.0) + startGap;
                double endSweep = Math.Max(0.0, TwoPi - Math.Clamp(value, 0.0, 1.0) * TwoPi - endGap);

                // Flip the canvas for the background arc.
                canvas.Save();
                canvas.Scale(-1, 1);
                canvas.Translate(-size.Width, 0);
                canvas.DrawArc(arcBaseOffset & arcActualSize, startSweep, endSweep, false, backgroundPaint);

                // Restore the canvas to draw the foreground arc.
                canvas.Restore();
            }
            else
            {
                canvas.DrawArc(arcBaseOffset & arcActualSize, 0, Sweep, false, backgroundPaint);
            }
        }

        if (Year2023)
        {
            if (Value is null && StrokeCap is null)
            {
                // Indeterminate.
                paint.StrokeCap = UI.StrokeCap.Square;
            }
            else
            {
                // Butt when determinate (value is not null) and StrokeCap is null.
                paint.StrokeCap = StrokeCap ?? UI.StrokeCap.Butt;
            }
        }
        else
        {
            paint.StrokeCap = StrokeCap ?? UI.StrokeCap.Round;
        }

        canvas.DrawArc(arcBaseOffset & arcActualSize, ArcStart, ArcSweep, false, paint);
    }

    public override bool ShouldRepaint(CustomPainter oldDelegate)
    {
        var oldPainter = (CircularProgressIndicatorPainter)oldDelegate;
        return oldPainter.TrackColor != TrackColor
               || oldPainter.ValueColor != ValueColor
               || oldPainter.Value != Value
               || oldPainter.HeadValue != HeadValue
               || oldPainter.TailValue != TailValue
               || oldPainter.OffsetValue != OffsetValue
               || oldPainter.RotationValue != RotationValue
               || oldPainter.StrokeWidth != StrokeWidth
               || oldPainter.StrokeAlign != StrokeAlign
               || oldPainter.StrokeCap != StrokeCap
               || oldPainter.TrackGap != TrackGap
               || oldPainter.Year2023 != Year2023;
    }
}

/// <summary>
/// A Material Design circular progress indicator, which spins to indicate that the application is busy.
/// </summary>
public class CircularProgressIndicator : ProgressIndicator
{
    /// <summary>The indicator stroke is drawn fully inside of the indicator path.</summary>
    public const double StrokeAlignInside = -1.0;

    /// <summary>The indicator stroke is drawn on the center of the indicator path.</summary>
    public const double StrokeAlignCenter = 0.0;

    /// <summary>The indicator stroke is drawn on the outside of the indicator path.</summary>
    public const double StrokeAlignOutside = 1.0;

    /// <summary>The default duration of the indeterminate animation.</summary>
    public static readonly TimeSpan DefaultAnimationDuration =
        TimeSpan.FromMilliseconds(ProgressIndicatorConstants.IndeterminateCircularDuration);

    /// <summary>Creates a circular progress indicator.</summary>
    /// <remarks><paramref name="value"/> and <paramref name="controller"/> cannot both be set.</remarks>
    public CircularProgressIndicator(
        double? value = null,
        Color? backgroundColor = null,
        Color? color = null,
        Animation<Color?>? valueColor = null,
        double? strokeWidth = null,
        double? strokeAlign = null,
        BoxConstraints? constraints = null,
        StrokeCap? strokeCap = null,
        double? trackGap = null,
        bool? year2023 = null,
        EdgeInsetsGeometry? padding = null,
        AnimationController? controller = null,
        string? semanticsLabel = null,
        string? semanticsValue = null,
        Key? key = null) : this(
            value: value,
            backgroundColor: backgroundColor,
            color: color,
            valueColor: valueColor,
            strokeWidth: strokeWidth,
            strokeAlign: strokeAlign,
            constraints: constraints,
            strokeCap: strokeCap,
            trackGap: trackGap,
            year2023: year2023,
            padding: padding,
            controller: controller,
            semanticsLabel: semanticsLabel,
            semanticsValue: semanticsValue,
            indicatorType: ActivityIndicatorType.Material,
            key: key)
    {
    }

    private CircularProgressIndicator(
        double? value,
        Color? backgroundColor,
        Color? color,
        Animation<Color?>? valueColor,
        double? strokeWidth,
        double? strokeAlign,
        BoxConstraints? constraints,
        StrokeCap? strokeCap,
        double? trackGap,
        bool? year2023,
        EdgeInsetsGeometry? padding,
        AnimationController? controller,
        string? semanticsLabel,
        string? semanticsValue,
        ActivityIndicatorType indicatorType,
        Key? key) : base(
            value: value,
            backgroundColor: backgroundColor,
            color: color,
            valueColor: valueColor,
            semanticsLabel: semanticsLabel,
            semanticsValue: semanticsValue,
            key: key)
    {
        DebugAssertions.Assert(
            value is null || controller is null,
            ProgressIndicatorConstants.ValueControllerAssertion);
        StrokeWidth = strokeWidth;
        StrokeAlign = strokeAlign;
        Constraints = constraints;
        StrokeCap = strokeCap;
        TrackGap = trackGap;
        Year2023 = year2023;
        Padding = padding;
        Controller = controller;
        IndicatorType = indicatorType;
    }

    /// <summary>
    /// Creates an adaptive progress indicator: a <see cref="CupertinoActivityIndicator"/> on iOS and macOS, where
    /// <paramref name="backgroundColor"/> is the tick color, and a Material one elsewhere.
    /// </summary>
    public static CircularProgressIndicator Adaptive(
        double? value = null,
        Color? backgroundColor = null,
        Animation<Color?>? valueColor = null,
        double? strokeWidth = null,
        double? strokeAlign = null,
        BoxConstraints? constraints = null,
        StrokeCap? strokeCap = null,
        double? trackGap = null,
        bool? year2023 = null,
        EdgeInsetsGeometry? padding = null,
        AnimationController? controller = null,
        string? semanticsLabel = null,
        string? semanticsValue = null,
        Key? key = null)
    {
        return new CircularProgressIndicator(
            value: value,
            backgroundColor: backgroundColor,
            color: null,
            valueColor: valueColor,
            strokeWidth: strokeWidth,
            strokeAlign: strokeAlign,
            constraints: constraints,
            strokeCap: strokeCap,
            trackGap: trackGap,
            year2023: year2023,
            padding: padding,
            controller: controller,
            semanticsLabel: semanticsLabel,
            semanticsValue: semanticsValue,
            indicatorType: ActivityIndicatorType.Adaptive,
            key: key);
    }

    internal ActivityIndicatorType IndicatorType { get; }

    /// <summary>The width of the line used to draw the circle.</summary>
    public double? StrokeWidth { get; }

    /// <summary>
    /// The relative position of the stroke, typically from <see cref="StrokeAlignInside"/> to
    /// <see cref="StrokeAlignOutside"/>; other values are allowed.
    /// </summary>
    public double? StrokeAlign { get; }

    /// <summary>The progress indicator's line ending.</summary>
    public StrokeCap? StrokeCap { get; }

    /// <summary>The minimum and maximum sizes the indicator will be painted at.</summary>
    public BoxConstraints? Constraints { get; }

    /// <summary>The gap between the active indicator and the track; ignored when year2023 is true.</summary>
    public double? TrackGap { get; }

    /// <summary>
    /// When true, the default, uses the 2023 Material Design 3 appearance; false opts into the 2024 one.
    /// </summary>
    public bool? Year2023 { get; }

    /// <summary>The padding around the indicator track.</summary>
    public EdgeInsetsGeometry? Padding { get; }

    /// <summary>Drives the indeterminate animation instead of the indicator's own controller.</summary>
    public AnimationController? Controller { get; }

    public override State CreateState() => new CircularProgressIndicatorState();
}

/// <summary>Dart's private <c>_CircularProgressIndicatorState</c>.</summary>
internal class CircularProgressIndicatorState : State<CircularProgressIndicator>
{
    private const int PathCount = ProgressIndicatorConstants.IndeterminateCircularDuration / 1333;
    private const int RotationCount = ProgressIndicatorConstants.IndeterminateCircularDuration / 2222;

    protected static readonly Animatable<double> StrokeHeadTween = new CurveTween(
        curve: new Interval(0.0, 0.5, curve: Curves.FastOutSlowIn)).Chain(new CurveTween(new SawTooth(PathCount)));

    protected static readonly Animatable<double> StrokeTailTween = new CurveTween(
        curve: new Interval(0.5, 1.0, curve: Curves.FastOutSlowIn)).Chain(new CurveTween(new SawTooth(PathCount)));

    protected static readonly Animatable<double> OffsetTween = new CurveTween(new SawTooth(PathCount));

    protected static readonly Animatable<double> RotationTween = new CurveTween(new SawTooth(RotationCount));

    private AnimationController _internalController = null!;

    public override void InitState()
    {
        base.InitState();
        _internalController = new AnimationController(
            duration: CircularProgressIndicator.DefaultAnimationDuration,
            vsync: this);
        UpdateControllerAnimatingStatus();
    }

    public override void DidUpdateWidget(CircularProgressIndicator oldWidget)
    {
        base.DidUpdateWidget(oldWidget);
        UpdateControllerAnimatingStatus();
    }

    public override void Dispose()
    {
        _internalController.Dispose();
        base.Dispose();
    }

    protected AnimationController Controller =>
        Widget.Controller
        ?? Context.GetInheritedWidgetOfExactType<ProgressIndicatorTheme>()?.Data.Controller
        ?? Context.FindAncestorWidgetOfExactType<Theme>()?.Data.ProgressIndicatorTheme.Controller
        ?? _internalController;

    private void UpdateControllerAnimatingStatus()
    {
        if (Widget.EffectiveValue is null && !_internalController.IsAnimating)
        {
            _internalController.Repeat();
        }
        else if (Widget.EffectiveValue is not null && _internalController.IsAnimating)
        {
            _internalController.Stop();
        }
    }

    private Widget BuildCupertinoIndicator(BuildContext context)
    {
        Color? tickColor = Widget.BackgroundColor;
        if (Widget.EffectiveValue is not { } value)
        {
            return new CupertinoActivityIndicator(key: Widget.Key, color: tickColor);
        }

        return CupertinoActivityIndicator.PartiallyRevealed(key: Widget.Key, color: tickColor, progress: value);
    }

    protected virtual Widget BuildMaterialIndicator(
        BuildContext context,
        double headValue,
        double tailValue,
        double offsetValue,
        double rotationValue)
    {
        ProgressIndicatorThemeData indicatorTheme = ProgressIndicatorTheme.Of(context);
        bool year2023 = Widget.Year2023 ?? indicatorTheme.Year2023 ?? true;
        ThemeData theme = Theme.Of(context);
        ProgressIndicatorThemeData defaults = theme.UseMaterial3
            ? year2023
                ? CircularProgressIndicatorDefaults.M3Year2023(theme)
                : CircularProgressIndicatorDefaults.M3(theme, indeterminate: Widget.EffectiveValue is null)
            : CircularProgressIndicatorDefaults.M2(theme);
        Color? trackColor =
            Widget.BackgroundColor ?? indicatorTheme.CircularTrackColor ?? defaults.CircularTrackColor;
        double strokeWidth = Widget.StrokeWidth ?? indicatorTheme.StrokeWidth ?? defaults.StrokeWidth!.Value;
        double strokeAlign = Widget.StrokeAlign ?? indicatorTheme.StrokeAlign ?? defaults.StrokeAlign!.Value;
        StrokeCap? strokeCap = Widget.StrokeCap ?? indicatorTheme.StrokeCap;
        BoxConstraints constraints =
            Widget.Constraints ?? indicatorTheme.Constraints ?? defaults.Constraints!.Value;
        double? trackGap = year2023 ? null : Widget.TrackGap ?? indicatorTheme.TrackGap ?? defaults.TrackGap;
        EdgeInsetsGeometry? trackPadding =
            Widget.Padding ?? indicatorTheme.CircularTrackPadding ?? defaults.CircularTrackPadding;

        Widget result = new ConstrainedBox(
            constraints: constraints,
            child: new CustomPaint(
                painter: new CircularProgressIndicatorPainter(
                    trackColor: trackColor,
                    valueColor: Widget.GetValueColor(context, defaultColor: defaults.Color),
                    value: Widget.EffectiveValue, // may be null
                    headValue: headValue, // remaining arguments are ignored if EffectiveValue is not null
                    tailValue: tailValue,
                    offsetValue: offsetValue,
                    rotationValue: rotationValue,
                    strokeWidth: strokeWidth,
                    strokeAlign: strokeAlign,
                    strokeCap: strokeCap,
                    trackGap: trackGap,
                    year2023: year2023)));

        if (trackPadding is { } effectivePadding)
        {
            result = new Padding(effectivePadding, child: result);
        }

        return Widget.BuildSemanticsWrapper(context: context, child: result);
    }

    protected virtual Widget BuildAnimation()
    {
        return new AnimatedBuilder(
            animation: Controller,
            builder: (context, _) => BuildMaterialIndicator(
                context,
                StrokeHeadTween.Evaluate(Controller),
                StrokeTailTween.Evaluate(Controller),
                OffsetTween.Evaluate(Controller),
                RotationTween.Evaluate(Controller)));
    }

    public override Widget Build(BuildContext context)
    {
        return new Builder(builder: builderContext =>
        {
            if (Widget.IndicatorType == ActivityIndicatorType.Adaptive
                && Theme.Of(builderContext).Platform is TargetPlatform.IOS or TargetPlatform.MacOS)
            {
                return BuildCupertinoIndicator(builderContext);
            }

            return Widget.EffectiveValue is not null
                ? BuildMaterialIndicator(builderContext, 0.0, 0.0, 0, 0.0)
                : BuildAnimation();
        });
    }
}

/// <summary>Dart's private <c>_RefreshProgressIndicatorPainter</c>.</summary>
internal sealed class RefreshProgressIndicatorPainter(
    Color valueColor,
    double? value,
    double headValue,
    double tailValue,
    double offsetValue,
    double rotationValue,
    double strokeWidth,
    double strokeAlign,
    double arrowheadScale,
    StrokeCap? strokeCap) : CircularProgressIndicatorPainter(
        valueColor: valueColor,
        value: value,
        headValue: headValue,
        tailValue: tailValue,
        offsetValue: offsetValue,
        rotationValue: rotationValue,
        strokeWidth: strokeWidth,
        strokeAlign: strokeAlign,
        strokeCap: strokeCap)
{
    public double ArrowheadScale { get; } = arrowheadScale;

    private void PaintArrowhead(Canvas canvas, Size size)
    {
        // ux, uy: a unit vector whose direction parallels the base of the arrowhead. (So ux, -uy points in the
        // direction the arrowhead points.)
        double arcEnd = ArcStart + ArcSweep;
        double ux = Math.Cos(arcEnd);
        double uy = Math.Sin(arcEnd);

        DebugAssertions.Assert(size.Width == size.Height);
        double radius = size.Width / 2.0;
        double arrowheadPointX = radius + ux * radius + -uy * StrokeWidth * 2.0 * ArrowheadScale;
        double arrowheadPointY = radius + uy * radius + ux * StrokeWidth * 2.0 * ArrowheadScale;
        double arrowheadRadius = StrokeWidth * 2.0 * ArrowheadScale;
        double innerRadius = radius - arrowheadRadius;
        double outerRadius = radius + arrowheadRadius;

        var path = new Plumix.UI.Path();
        path.MoveTo(radius + ux * innerRadius, radius + uy * innerRadius);
        path.LineTo(radius + ux * outerRadius, radius + uy * outerRadius);
        path.LineTo(arrowheadPointX, arrowheadPointY);
        path.Close();

        var paint = new Paint
        {
            Color = ValueColor,
            StrokeWidth = StrokeWidth,
            Style = PaintingStyle.Fill,
        };
        canvas.DrawPath(path, paint);
    }

    public override void Paint(PaintingContext context, Size size)
    {
        base.Paint(context, size);
        if (ArrowheadScale > 0.0)
        {
            PaintArrowhead(context.Canvas, size);
        }
    }
}

/// <summary>
/// An indicator for the progress of refreshing the contents of a widget, typically used for swipe-to-refresh
/// interactions; see <see cref="RefreshIndicator"/> for a complete implementation.
/// </summary>
public class RefreshProgressIndicator : CircularProgressIndicator
{
    /// <summary>The default stroke width.</summary>
    public const double DefaultStrokeWidth = 2.5;

    /// <summary>Creates a refresh progress indicator.</summary>
    public RefreshProgressIndicator(
        double? value = null,
        Color? backgroundColor = null,
        Color? color = null,
        Animation<Color?>? valueColor = null,
        double? strokeWidth = DefaultStrokeWidth, // Different default than CircularProgressIndicator.
        double? strokeAlign = null,
        string? semanticsLabel = null,
        string? semanticsValue = null,
        StrokeCap? strokeCap = null,
        double elevation = 2.0,
        EdgeInsetsGeometry? indicatorMargin = null,
        EdgeInsetsGeometry? indicatorPadding = null,
        Key? key = null) : base(
            value: value,
            backgroundColor: backgroundColor,
            color: color,
            valueColor: valueColor,
            strokeWidth: strokeWidth,
            strokeAlign: strokeAlign,
            strokeCap: strokeCap,
            semanticsLabel: semanticsLabel,
            semanticsValue: semanticsValue,
            key: key)
    {
        Elevation = elevation;
        IndicatorMargin = indicatorMargin ?? EdgeInsets.All(4.0);
        IndicatorPadding = indicatorPadding ?? EdgeInsets.All(12.0);
    }

    /// <summary>The elevation of the circular <see cref="Material"/> behind the indicator; 2 by default.</summary>
    public double Elevation { get; }

    /// <summary>The amount of space by which to inset the whole indicator; 4 on all sides by default.</summary>
    public EdgeInsetsGeometry IndicatorMargin { get; }

    /// <summary>The amount of space by which to inset the inner indicator; 12 on all sides by default.</summary>
    public EdgeInsetsGeometry IndicatorPadding { get; }

    public override State CreateState() => new RefreshProgressIndicatorState();
}

/// <summary>Dart's private <c>_RefreshProgressIndicatorState</c>.</summary>
internal sealed class RefreshProgressIndicatorState : CircularProgressIndicatorState
{
    private const double IndicatorSize = 41.0;

    // Interval for the arrow head to fully grow.
    private const double StrokeHeadInterval = 0.33;

    private readonly Animatable<double> _convertTween = new CurveTween(new Interval(0.1, StrokeHeadInterval));

    private readonly Animatable<double> _additionalRotationTween = new TweenSequence<double>(
    [
        // Makes arrow to expand a little bit earlier, to match the Android look.
        new TweenSequenceItem<double>(new DoubleTween(begin: -0.1, end: -0.2), weight: StrokeHeadInterval),

        // Additional rotation after the arrow expanded.
        new TweenSequenceItem<double>(new DoubleTween(begin: -0.2, end: 1.35), weight: 1 - StrokeHeadInterval),
    ]);

    // Last value received from the widget before null.
    private double? _lastValue;

    private new RefreshProgressIndicator Widget => (RefreshProgressIndicator)base.Widget;

    // Always show the indeterminate version of the circular progress indicator. When value is non-null the sweep of
    // the progress arrow arc varies from 0 to about 300 degrees; when it becomes null, the animation starts there.
    public override Widget Build(BuildContext context)
    {
        if (Widget.EffectiveValue is { } value)
        {
            _lastValue = value;
            Controller.SetValue(
                _convertTween.Transform(value)
                * (1333.0 / 2 / ProgressIndicatorConstants.IndeterminateCircularDuration));
        }

        return BuildAnimation();
    }

    protected override Widget BuildAnimation()
    {
        return new AnimatedBuilder(
            animation: Controller,
            builder: (context, _) => BuildMaterialIndicator(
                context,
                // Lengthen the arc a little.
                1.05 * StrokeHeadTween.Transform(Controller.Value),
                StrokeTailTween.Transform(Controller.Value),
                OffsetTween.Transform(Controller.Value),
                RotationTween.Transform(Controller.Value)));
    }

    protected override Widget BuildMaterialIndicator(
        BuildContext context,
        double headValue,
        double tailValue,
        double offsetValue,
        double rotationValue)
    {
        double? value = Widget.EffectiveValue;
        double arrowheadScale = value is { } determinateValue
            ? new Interval(0.1, StrokeHeadInterval).Transform(determinateValue)
            : 0.0;
        double rotation = (value ?? _lastValue) is { } rotationSource
            ? Math.PI * _additionalRotationTween.Transform(rotationSource)
            : 0.0;

        Color valueColor = Widget.GetValueColor(context);
        double opacity = valueColor.Opacity;
        valueColor = valueColor.WithOpacity(1.0);

        ThemeData theme = Theme.Of(context);
        ProgressIndicatorThemeData defaults = theme.UseMaterial3
            ? CircularProgressIndicatorDefaults.M3Year2023(theme)
            : CircularProgressIndicatorDefaults.M2(theme);
        ProgressIndicatorThemeData indicatorTheme = ProgressIndicatorTheme.Of(context);
        Color backgroundColor =
            Widget.BackgroundColor ?? indicatorTheme.RefreshBackgroundColor ?? theme.CanvasColor;
        double strokeWidth = Widget.StrokeWidth ?? indicatorTheme.StrokeWidth ?? defaults.StrokeWidth!.Value;
        double strokeAlign = Widget.StrokeAlign ?? indicatorTheme.StrokeAlign ?? defaults.StrokeAlign!.Value;
        StrokeCap? strokeCap = Widget.StrokeCap ?? indicatorTheme.StrokeCap;

        return Widget.BuildSemanticsWrapper(
            context: context,
            child: new Padding(
                Widget.IndicatorMargin,
                child: SizedBox.FromSize(
                    size: Size.Square(IndicatorSize),
                    child: new Material(
                        type: MaterialType.Circle,
                        color: backgroundColor,
                        elevation: Widget.Elevation,
                        child: new Padding(
                            Widget.IndicatorPadding,
                            child: new Opacity(
                                opacity: opacity,
                                child: Transform.Rotate(
                                    angle: rotation,
                                    child: new CustomPaint(
                                        painter: new RefreshProgressIndicatorPainter(
                                            valueColor: valueColor,
                                            value: null, // Draw the indeterminate progress indicator.
                                            headValue: headValue,
                                            tailValue: tailValue,
                                            offsetValue: offsetValue,
                                            rotationValue: rotationValue,
                                            strokeWidth: strokeWidth,
                                            strokeAlign: strokeAlign,
                                            arrowheadScale: arrowheadScale,
                                            strokeCap: strokeCap)))))))));
    }
}

/// <summary>Dart's <c>_CircularProgressIndicatorDefaultsM2</c>, <c>M3Year2023</c> and <c>M3</c>.</summary>
internal static class CircularProgressIndicatorDefaults
{
    // Hand coded defaults based on Material Design 2.
    public static ProgressIndicatorThemeData M2(ThemeData theme) => new(
        Color: theme.ColorScheme.Primary,
        StrokeWidth: 4.0,
        StrokeAlign: CircularProgressIndicator.StrokeAlignCenter,
        Constraints: new BoxConstraints(MinWidth: 36.0, MinHeight: 36.0));

    public static ProgressIndicatorThemeData M3Year2023(ThemeData theme) => new(
        Color: theme.ColorScheme.Primary,
        StrokeWidth: 4.0,
        StrokeAlign: CircularProgressIndicator.StrokeAlignCenter,
        Constraints: new BoxConstraints(MinWidth: 36.0, MinHeight: 36.0));

    // Dart: generated/progress_indicator_defaults_m3.g.dart.
    public static ProgressIndicatorThemeData M3(ThemeData theme, bool indeterminate) => new(
        Color: theme.ColorScheme.Primary,
        CircularTrackColor: indeterminate ? null : theme.ColorScheme.SecondaryContainer,
        StrokeWidth: 4.0,
        StrokeAlign: CircularProgressIndicator.StrokeAlignInside,
        Constraints: new BoxConstraints(MinWidth: 40.0, MinHeight: 40.0),
        TrackGap: 4.0,
        CircularTrackPadding: EdgeInsets.All(4.0));
}

/// <summary>Dart's <c>_LinearProgressIndicatorDefaultsM2</c>, <c>M3Year2023</c> and <c>M3</c>.</summary>
internal static class LinearProgressIndicatorDefaults
{
    // Hand coded defaults based on Material Design 2.
    public static ProgressIndicatorThemeData M2(ThemeData theme) => new(
        Color: theme.ColorScheme.Primary,
        LinearTrackColor: theme.ColorScheme.Background,
        LinearMinHeight: 4.0);

    public static ProgressIndicatorThemeData M3Year2023(ThemeData theme) => new(
        Color: theme.ColorScheme.Primary,
        LinearTrackColor: theme.ColorScheme.SecondaryContainer,
        LinearMinHeight: 4.0);

    // Dart: generated/progress_indicator_defaults_m3.g.dart.
    public static ProgressIndicatorThemeData M3(ThemeData theme) => new(
        Color: theme.ColorScheme.Primary,
        LinearTrackColor: theme.ColorScheme.SecondaryContainer,
        LinearMinHeight: 4.0,
        BorderRadius: BorderRadius.All(Radius.Circular(4.0 / 2)),
        StopIndicatorColor: theme.ColorScheme.Primary,
        StopIndicatorRadius: 4.0 / 2,
        TrackGap: 4.0);
}
