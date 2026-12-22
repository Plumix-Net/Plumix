using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/badge.dart (and generated/badge_defaults_m3.g.dart)

public class Badge : StatelessWidget
{
    public Badge(
        Color? backgroundColor = null,
        Color? textColor = null,
        double? smallSize = null,
        double? largeSize = null,
        TextStyle? textStyle = null,
        EdgeInsetsGeometry? padding = null,
        AlignmentGeometry? alignment = null,
        Offset? offset = null,
        Widget? label = null,
        bool isLabelVisible = true,
        Widget? child = null,
        Key? key = null) : base(key)
    {
        BackgroundColor = backgroundColor;
        TextColor = textColor;
        SmallSize = smallSize;
        LargeSize = largeSize;
        TextStyle = textStyle;
        Padding = padding;
        Alignment = alignment;
        Offset = offset;
        Label = label;
        IsLabelVisible = isLabelVisible;
        Child = child;
    }

    public static Badge Count(
        int count,
        int maxCount = 999,
        Color? backgroundColor = null,
        Color? textColor = null,
        double? smallSize = null,
        double? largeSize = null,
        TextStyle? textStyle = null,
        EdgeInsetsGeometry? padding = null,
        AlignmentGeometry? alignment = null,
        Offset? offset = null,
        bool isLabelVisible = true,
        Widget? child = null,
        Key? key = null)
    {
        DebugAssertions.Assert(count >= 0, "count must be non-negative");
        DebugAssertions.Assert(maxCount > 0, "maxCount must be positive");
        return new Badge(
            backgroundColor: backgroundColor,
            textColor: textColor,
            smallSize: smallSize,
            largeSize: largeSize,
            textStyle: textStyle,
            padding: padding,
            alignment: alignment,
            offset: offset,
            label: new Text(count > maxCount ? $"{maxCount}+" : $"{count}"),
            isLabelVisible: isLabelVisible,
            child: child,
            key: key);
    }

    public Color? BackgroundColor { get; }
    public Color? TextColor { get; }
    public double? SmallSize { get; }
    public double? LargeSize { get; }
    public TextStyle? TextStyle { get; }
    public EdgeInsetsGeometry? Padding { get; }
    public AlignmentGeometry? Alignment { get; }
    public Offset? Offset { get; }
    public Widget? Label { get; }
    public bool IsLabelVisible { get; }
    public Widget? Child { get; }

    public override Widget Build(BuildContext context)
    {
        if (!IsLabelVisible)
        {
            return Child ?? new SizedBox();
        }

        BadgeThemeData badgeTheme = BadgeTheme.Of(context);
        BadgeThemeData defaults = BadgeDefaults.M3(context);
        Decoration effectiveDecoration = new ShapeDecoration(
            Color: BackgroundColor ?? badgeTheme.BackgroundColor ?? defaults.BackgroundColor!,
            Shape: new StadiumBorder());
        double effectiveWidthOffset;
        Widget badge;
        bool hasLabel = Label is not null;
        if (hasLabel)
        {
            double minSize = effectiveWidthOffset = LargeSize ?? badgeTheme.LargeSize ?? defaults.LargeSize!.Value;
            badge = new DefaultTextStyle(
                style: (TextStyle ?? badgeTheme.TextStyle ?? defaults.TextStyle!).CopyWith(
                    color: TextColor ?? badgeTheme.TextColor ?? defaults.TextColor!),
                child: new IntrinsicHorizontalStadium(
                    minSize: minSize,
                    child: new Container(
                        clipBehavior: Clip.AntiAlias,
                        decoration: effectiveDecoration,
                        padding: Padding ?? badgeTheme.Padding ?? defaults.Padding!.Value,
                        alignment: Plumix.Rendering.Alignment.Center,
                        child: Label)));
        }
        else
        {
            double effectiveSmallSize = effectiveWidthOffset =
                SmallSize ?? badgeTheme.SmallSize ?? defaults.SmallSize!.Value;
            badge = new Container(
                width: effectiveSmallSize,
                height: effectiveSmallSize,
                clipBehavior: Clip.AntiAlias,
                decoration: effectiveDecoration);
        }

        if (Child is null)
        {
            return badge;
        }

        AlignmentGeometry effectiveAlignment = Alignment ?? badgeTheme.Alignment ?? defaults.Alignment!.Value;
        TextDirection textDirection = Directionality.Of(context);
        Offset defaultOffset = textDirection == TextDirection.Ltr ? new Offset(4, -4) : new Offset(-4, -4);
        Offset effectiveOffset = (Offset ?? badgeTheme.Offset ?? defaultOffset) + new Offset(0, 8);

        return new Stack(
            clipBehavior: Clip.None,
            children:
            [
                Child,
                Positioned.Fill(
                    child: new BadgeOverlay(
                        alignment: effectiveAlignment,
                        offset: hasLabel ? effectiveOffset : Plumix.UI.Offset.Zero,
                        hasLabel: hasLabel,
                        widthOffset: effectiveWidthOffset,
                        textDirection: textDirection,
                        child: badge)),
            ]);
    }
}

/// <summary>Dart's private <c>_Badge</c>: positions the badge over the child.</summary>
internal sealed class BadgeOverlay : SingleChildRenderObjectWidget
{
    public BadgeOverlay(
        AlignmentGeometry alignment,
        Offset offset,
        double widthOffset,
        TextDirection textDirection,
        bool hasLabel,
        Widget? child = null) : base(child)
    {
        Alignment = alignment;
        Offset = offset;
        WidthOffset = widthOffset;
        TextDirection = textDirection;
        HasLabel = hasLabel;
    }

    public AlignmentGeometry Alignment { get; }

    public Offset Offset { get; }

    public double WidthOffset { get; }

    public TextDirection TextDirection { get; }

    public bool HasLabel { get; }

    public override RenderObject CreateRenderObject(BuildContext context) => new RenderBadge(
        alignment: Alignment,
        widthOffset: WidthOffset,
        hasLabel: HasLabel,
        offset: Offset,
        textDirection: Directionality.MaybeOf(context));

    public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
    {
        var badge = (RenderBadge)renderObject;
        badge.Alignment = Alignment;
        badge.Offset = Offset;
        badge.WidthOffset = WidthOffset;
        badge.HasLabel = HasLabel;
        badge.TextDirection = Directionality.MaybeOf(context);
    }

    /// <inheritdoc />
    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new DiagnosticsProperty<AlignmentGeometry>("alignment", Alignment));
        properties.Add(new DiagnosticsProperty<Offset>("offset", Offset));
    }
}

/// <summary>Dart's private <c>_RenderBadge</c>.</summary>
internal sealed class RenderBadge : RenderAligningShiftedBox
{
    private Offset _offset;
    private bool _hasLabel;
    private double _widthOffset;

    public RenderBadge(
        Offset offset,
        bool hasLabel,
        double widthOffset,
        TextDirection? textDirection = null,
        AlignmentGeometry alignment = default) : base(alignment, textDirection)
    {
        _offset = offset;
        _hasLabel = hasLabel;
        _widthOffset = widthOffset;
    }

    public Offset Offset
    {
        get => _offset;
        set
        {
            if (_offset == value)
            {
                return;
            }

            _offset = value;
            MarkNeedsLayout();
        }
    }

    public bool HasLabel
    {
        get => _hasLabel;
        set
        {
            if (_hasLabel == value)
            {
                return;
            }

            _hasLabel = value;
            MarkNeedsLayout();
        }
    }

    public double WidthOffset
    {
        get => _widthOffset;
        set
        {
            if (_widthOffset == value)
            {
                return;
            }

            _widthOffset = value;
            MarkNeedsLayout();
        }
    }

    protected override void PerformLayout()
    {
        BoxConstraints constraints = Constraints;
        DebugAssertions.Assert(constraints.HasBoundedWidth);
        DebugAssertions.Assert(constraints.HasBoundedHeight);
        Size = constraints.Biggest;

        Child!.Layout(BoxConstraints.Unbounded, parentUsesSize: true);
        ((BoxParentData)Child.parentData!).offset = BadgeLocation(Size, Child.Size.Height);
    }

    // The location Dart computes in both `performLayout` and `computeDryBaseline`.
    private Offset BadgeLocation(Size size, double badgeSize)
    {
        Offset badgeLocation =
            Offset + ResolvedAlignment.AlongOffset(new Offset(size.Width - WidthOffset, size.Height));
        return HasLabel ? badgeLocation - new Offset(0, badgeSize / 2) : badgeLocation;
    }

    protected override Size ComputeDryLayout(BoxConstraints constraints) => constraints.Biggest;

    protected override double? ComputeDryBaseline(BoxConstraints constraints, TextBaseline baseline)
    {
        if (Child is not { } child)
        {
            return null;
        }

        BoxConstraints childConstraints = BoxConstraints.Unbounded;
        return child.GetDryBaseline(childConstraints, baseline) is { } childBaseline
            ? childBaseline
              + BadgeLocation(GetDryLayout(constraints), child.GetDryLayout(childConstraints).Height).Dy
            : null;
    }
}

/// <summary>
/// Dart's private <c>_IntrinsicHorizontalStadium</c>: a box that is at least as wide as it is tall, so that the
/// stadium around it is a circle or stretches horizontally.
/// </summary>
internal sealed class IntrinsicHorizontalStadium : SingleChildRenderObjectWidget
{
    public IntrinsicHorizontalStadium(double minSize, Widget? child = null) : base(child)
    {
        MinSize = minSize;
    }

    public double MinSize { get; }

    public override RenderObject CreateRenderObject(BuildContext context) =>
        new RenderIntrinsicHorizontalStadium(MinSize);

    // Like in Dart there is no `updateRenderObject`: a changed `minSize` does not reach a mounted badge.
}

/// <summary>Dart's private <c>_RenderIntrinsicHorizontalStadium</c>.</summary>
internal sealed class RenderIntrinsicHorizontalStadium : RenderProxyBox
{
    private double _minSize;

    public RenderIntrinsicHorizontalStadium(double minSize, RenderBox? child = null) : base(child)
    {
        _minSize = minSize;
    }

    public double MinSize
    {
        get => _minSize;
        set
        {
            if (_minSize == value)
            {
                return;
            }

            _minSize = value;
            MarkNeedsLayout();
        }
    }

    protected override double ComputeMinIntrinsicWidth(double height) => GetMaxIntrinsicWidth(height);

    protected override double ComputeMaxIntrinsicWidth(double height) =>
        Math.Max(GetMaxIntrinsicHeight(double.PositiveInfinity), base.ComputeMaxIntrinsicWidth(height));

    protected override double ComputeMinIntrinsicHeight(double width) => GetMaxIntrinsicHeight(width);

    protected override double ComputeMaxIntrinsicHeight(double width) =>
        Math.Max(MinSize, base.ComputeMaxIntrinsicHeight(width));

    private BoxConstraints ChildConstraints(RenderBox child, BoxConstraints constraints)
    {
        double childHeight = Math.Max(MinSize, child.GetMaxIntrinsicHeight(constraints.MaxWidth));
        double childWidth = child.GetMaxIntrinsicWidth(constraints.MaxHeight);
        return constraints.Tighten(width: Math.Max(childWidth, childHeight), height: childHeight);
    }

    private Size ComputeSize(ChildLayouter layoutChild, BoxConstraints constraints)
    {
        RenderBox child = Child!;
        Size childSize = layoutChild(child, ChildConstraints(child, constraints));
        return childSize.Height > childSize.Width ? new Size(childSize.Height, childSize.Height) : childSize;
    }

    protected override Size ComputeDryLayout(BoxConstraints constraints) =>
        ComputeSize(ChildLayoutHelper.DryLayoutChild, constraints);

    protected override double? ComputeDryBaseline(BoxConstraints constraints, TextBaseline baseline) =>
        Child!.GetDryBaseline(ChildConstraints(Child, constraints), baseline);

    protected override void PerformLayout() => Size = ComputeSize(ChildLayoutHelper.LayoutChild, Constraints);
}

/// <summary>Dart's private <c>_BadgeDefaultsM3</c>.</summary>
internal static class BadgeDefaults
{
    public static BadgeThemeData M3(BuildContext context)
    {
        ThemeData theme = Theme.Of(context);
        return new BadgeThemeData(
            SmallSize: 6.0,
            LargeSize: 16.0,
            Padding: EdgeInsets.Symmetric(horizontal: 4),
            Alignment: AlignmentDirectional.TopEnd,
            BackgroundColor: theme.ColorScheme.Error,
            TextColor: theme.ColorScheme.OnError,
            TextStyle: theme.TextTheme.LabelSmall);
    }
}
