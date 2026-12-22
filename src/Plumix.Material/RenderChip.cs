using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Path = Plumix.UI.Path;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/chip.dart (the render widgets and render objects)

/// <summary>Dart's <c>_ChipRedirectingHitDetectionWidget</c>.</summary>
/// <remarks>
/// Redirects the <c>position.dy</c> passed to <see cref="RenderBox.HitTest"/> to the vertical center of
/// the widget. The primary purpose of this widget is to allow padding around the <see cref="RawChip"/>
/// to trigger the child ink feature without increasing the size of the material.
/// </remarks>
internal sealed class ChipRedirectingHitDetectionWidget : SingleChildRenderObjectWidget
{
    public ChipRedirectingHitDetectionWidget(BoxConstraints constraints, Widget? child = null) : base(child)
    {
        Constraints = constraints;
    }

    public BoxConstraints Constraints { get; }

    public override RenderObject CreateRenderObject(BuildContext context)
    {
        return new RenderChipRedirectingHitDetection(Constraints);
    }

    public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
    {
        ((RenderChipRedirectingHitDetection)renderObject).AdditionalConstraints = Constraints;
    }
}

/// <summary>Dart's <c>_RenderChipRedirectingHitDetection</c>.</summary>
internal sealed class RenderChipRedirectingHitDetection : RenderConstrainedBox
{
    public RenderChipRedirectingHitDetection(BoxConstraints additionalConstraints) : base(additionalConstraints)
    {
    }

    public override bool HitTest(BoxHitTestResult result, Offset position)
    {
        if (!Size.Contains(position))
        {
            return false;
        }

        // Only redirects hit detection which occurs above and below the render object. In order to
        // make this assumption true, the minimum width constraint is removed.
        var offset = new Offset(position.Dx, Size.Height / 2);
        return result.AddWithRawTransform(
            MatrixUtils.ForceToPoint(offset),
            position,
            (BoxHitTestResult nested, Offset nestedPosition) =>
            {
                DebugAssertions.Assert(nestedPosition == offset);
                return Child!.HitTest(nested, offset);
            });
    }
}

/// <summary>Dart's <c>_ChipRenderWidget</c>.</summary>
internal sealed class ChipRenderWidget : SlottedMultiChildRenderObjectWidget<ChipSlot>
{
    private static readonly IReadOnlyList<ChipSlot> AllSlots = Enum.GetValues<ChipSlot>();

    public ChipRenderWidget(
        ChipRenderTheme theme,
        Animation<double> checkmarkAnimation,
        Animation<double> avatarDrawerAnimation,
        Animation<double> deleteDrawerAnimation,
        Animation<double> enableAnimation,
        bool? value = null,
        bool? isEnabled = null,
        ShapeBorder? avatarBorder = null,
        BoxConstraints? avatarBoxConstraints = null,
        BoxConstraints? deleteIconBoxConstraints = null)
    {
        Theme = theme;
        Value = value;
        IsEnabled = isEnabled;
        CheckmarkAnimation = checkmarkAnimation;
        AvatarDrawerAnimation = avatarDrawerAnimation;
        DeleteDrawerAnimation = deleteDrawerAnimation;
        EnableAnimation = enableAnimation;
        AvatarBorder = avatarBorder;
        AvatarBoxConstraints = avatarBoxConstraints;
        DeleteIconBoxConstraints = deleteIconBoxConstraints;
    }

    public ChipRenderTheme Theme { get; }

    public bool? Value { get; }

    public bool? IsEnabled { get; }

    public Animation<double> CheckmarkAnimation { get; }

    public Animation<double> AvatarDrawerAnimation { get; }

    public Animation<double> DeleteDrawerAnimation { get; }

    public Animation<double> EnableAnimation { get; }

    public ShapeBorder? AvatarBorder { get; }

    public BoxConstraints? AvatarBoxConstraints { get; }

    public BoxConstraints? DeleteIconBoxConstraints { get; }

    public override IReadOnlyList<ChipSlot> Slots => AllSlots;

    public override Widget? ChildForSlot(ChipSlot slot)
    {
        return slot switch
        {
            ChipSlot.Label => Theme.Label,
            ChipSlot.Avatar => Theme.Avatar,
            ChipSlot.DeleteIcon => Theme.DeleteIcon,
            _ => throw new ArgumentOutOfRangeException(nameof(slot)),
        };
    }

    public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
    {
        var chip = (RenderChip)renderObject;
        chip.Theme = Theme;
        chip.TextDirection = Directionality.Of(context);
        chip.Value = Value;
        chip.IsEnabled = IsEnabled;
        chip.CheckmarkAnimation = CheckmarkAnimation;
        chip.AvatarDrawerAnimation = AvatarDrawerAnimation;
        chip.DeleteDrawerAnimation = DeleteDrawerAnimation;
        chip.EnableAnimation = EnableAnimation;
        chip.AvatarBorder = AvatarBorder;
        chip.AvatarBoxConstraints = AvatarBoxConstraints;
        chip.DeleteIconBoxConstraints = DeleteIconBoxConstraints;
    }

    public override RenderObject CreateRenderObject(BuildContext context)
    {
        return new RenderChip(
            theme: Theme,
            textDirection: Directionality.Of(context),
            value: Value,
            isEnabled: IsEnabled,
            checkmarkAnimation: CheckmarkAnimation,
            avatarDrawerAnimation: AvatarDrawerAnimation,
            deleteDrawerAnimation: DeleteDrawerAnimation,
            enableAnimation: EnableAnimation,
            avatarBorder: AvatarBorder,
            avatarBoxConstraints: AvatarBoxConstraints,
            deleteIconBoxConstraints: DeleteIconBoxConstraints);
    }
}

/// <summary>Dart's <c>_ChipSlot</c>.</summary>
internal enum ChipSlot
{
    Label,
    Avatar,
    DeleteIcon,
}

/// <summary>Dart's <c>_ChipRenderTheme</c>.</summary>
internal sealed class ChipRenderTheme : IEquatable<ChipRenderTheme>
{
    public ChipRenderTheme(
        Widget avatar,
        Widget label,
        Widget deleteIcon,
        Brightness brightness,
        EdgeInsets padding,
        VisualDensity visualDensity,
        EdgeInsets labelPadding,
        bool showAvatar,
        bool showCheckmark,
        Color? checkmarkColor,
        bool canTapBody)
    {
        Avatar = avatar;
        Label = label;
        DeleteIcon = deleteIcon;
        Brightness = brightness;
        Padding = padding;
        VisualDensity = visualDensity;
        LabelPadding = labelPadding;
        ShowAvatar = showAvatar;
        ShowCheckmark = showCheckmark;
        CheckmarkColor = checkmarkColor;
        CanTapBody = canTapBody;
    }

    public Widget Avatar { get; }

    public Widget Label { get; }

    public Widget DeleteIcon { get; }

    public Brightness Brightness { get; }

    public EdgeInsets Padding { get; }

    public VisualDensity VisualDensity { get; }

    public EdgeInsets LabelPadding { get; }

    public bool ShowAvatar { get; }

    public bool ShowCheckmark { get; }

    public Color? CheckmarkColor { get; }

    public bool CanTapBody { get; }

    // Like Dart's `operator ==`, the visual density is not compared.
    public bool Equals(ChipRenderTheme? other)
    {
        return other is not null
               && (ReferenceEquals(this, other)
                   || (Equals(other.Avatar, Avatar)
                       && Equals(other.Label, Label)
                       && Equals(other.DeleteIcon, DeleteIcon)
                       && other.Brightness == Brightness
                       && other.Padding == Padding
                       && other.LabelPadding == LabelPadding
                       && other.ShowAvatar == ShowAvatar
                       && other.ShowCheckmark == ShowCheckmark
                       && Equals(other.CheckmarkColor, CheckmarkColor)
                       && other.CanTapBody == CanTapBody));
    }

    public override bool Equals(object? obj) => Equals(obj as ChipRenderTheme);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Avatar);
        hash.Add(Label);
        hash.Add(DeleteIcon);
        hash.Add(Brightness);
        hash.Add(Padding);
        hash.Add(LabelPadding);
        hash.Add(ShowAvatar);
        hash.Add(ShowCheckmark);
        hash.Add(CheckmarkColor);
        hash.Add(CanTapBody);
        return hash.ToHashCode();
    }
}

/// <summary>Dart's <c>_RenderChip</c>.</summary>
internal sealed class RenderChip : RenderBox, ISlottedRenderObjectContainer
{
    internal const double ChipHeight = 32.0;
    private const int CheckmarkAlpha = 0xde; // 87%
    private const int DisabledAlpha = 0x61; // 38%
    private const double CheckmarkStrokeWidth = 2.0;

    // Set this to true to have outlines of the tap targets drawn over the chip.
    // This should never be checked in while set to 'true'.
    private const bool DebugShowTapTargetOutlines = false;

    private static readonly Color SelectScrimColor = new(0x60191919);

    private static readonly ColorTween SelectionScrimTween = new(begin: Colors.Transparent, end: SelectScrimColor);

    private readonly LayerHandle<OpacityLayer> _avatarOpacityLayerHandler = new();
    private readonly LayerHandle<OpacityLayer> _labelOpacityLayerHandler = new();
    private readonly LayerHandle<OpacityLayer> _deleteIconOpacityLayerHandler = new();
    private RenderBox? _avatar;
    private RenderBox? _label;
    private RenderBox? _deleteIcon;
    private Rect _deleteButtonRect;
    private Rect _pressRect;
    private ChipRenderTheme _theme;
    private TextDirection _textDirection;
    private BoxConstraints? _avatarBoxConstraints;
    private BoxConstraints? _deleteIconBoxConstraints;

    public RenderChip(
        ChipRenderTheme theme,
        TextDirection textDirection,
        Animation<double> checkmarkAnimation,
        Animation<double> avatarDrawerAnimation,
        Animation<double> deleteDrawerAnimation,
        Animation<double> enableAnimation,
        bool? value = null,
        bool? isEnabled = null,
        ShapeBorder? avatarBorder = null,
        BoxConstraints? avatarBoxConstraints = null,
        BoxConstraints? deleteIconBoxConstraints = null)
    {
        _theme = theme;
        _textDirection = textDirection;
        Value = value;
        IsEnabled = isEnabled;
        CheckmarkAnimation = checkmarkAnimation;
        AvatarDrawerAnimation = avatarDrawerAnimation;
        DeleteDrawerAnimation = deleteDrawerAnimation;
        EnableAnimation = enableAnimation;
        AvatarBorder = avatarBorder;
        _avatarBoxConstraints = avatarBoxConstraints;
        _deleteIconBoxConstraints = deleteIconBoxConstraints;
    }

    public bool? Value { get; set; }

    public bool? IsEnabled { get; set; }

    public Animation<double> CheckmarkAnimation { get; set; }

    public Animation<double> AvatarDrawerAnimation { get; set; }

    public Animation<double> DeleteDrawerAnimation { get; set; }

    public Animation<double> EnableAnimation { get; set; }

    public ShapeBorder? AvatarBorder { get; set; }

    public RenderBox Avatar => _avatar!;

    public RenderBox DeleteIcon => _deleteIcon!;

    public RenderBox Label => _label!;

    /// <summary>Dart's <c>_deleteButtonRect</c>, exposed for tests.</summary>
    public Rect DeleteButtonRect => _deleteButtonRect;

    /// <summary>Dart's <c>_pressRect</c>, exposed for tests.</summary>
    public Rect PressRect => _pressRect;

    public ChipRenderTheme Theme
    {
        get => _theme;
        set
        {
            if (_theme.Equals(value))
            {
                return;
            }

            _theme = value;
            MarkNeedsLayout();
        }
    }

    public TextDirection TextDirection
    {
        get => _textDirection;
        set
        {
            if (_textDirection == value)
            {
                return;
            }

            _textDirection = value;
            MarkNeedsLayout();
        }
    }

    public BoxConstraints? AvatarBoxConstraints
    {
        get => _avatarBoxConstraints;
        set
        {
            if (_avatarBoxConstraints == value)
            {
                return;
            }

            _avatarBoxConstraints = value;
            MarkNeedsLayout();
        }
    }

    public BoxConstraints? DeleteIconBoxConstraints
    {
        get => _deleteIconBoxConstraints;
        set
        {
            if (_deleteIconBoxConstraints == value)
            {
                return;
            }

            _deleteIconBoxConstraints = value;
            MarkNeedsLayout();
        }
    }

    // The slots of Dart's `SlottedContainerRenderObjectMixin`.
    public void SetChild(RenderObject? child, object slot)
    {
        var box = (RenderBox?)child;
        switch ((ChipSlot)slot)
        {
            case ChipSlot.Label:
                SetSlotChild(ref _label, box);
                break;
            case ChipSlot.Avatar:
                SetSlotChild(ref _avatar, box);
                break;
            case ChipSlot.DeleteIcon:
                SetSlotChild(ref _deleteIcon, box);
                break;
        }
    }

    private void SetSlotChild(ref RenderBox? field, RenderBox? value)
    {
        if (field is not null)
        {
            DropChild(field);
        }

        field = value;
        if (field is not null)
        {
            AdoptChild(field);
        }
    }

    // The returned list is ordered for hit testing.
    public override void VisitChildren(Action<RenderObject> visitor)
    {
        if (_avatar is not null)
        {
            visitor(_avatar);
        }

        if (_label is not null)
        {
            visitor(_label);
        }

        if (_deleteIcon is not null)
        {
            visitor(_deleteIcon);
        }
    }

    public bool IsDrawingCheckmark => Theme.ShowCheckmark && !CheckmarkAnimation.IsDismissed;

    public bool DeleteIconShowing => !DeleteDrawerAnimation.IsDismissed;

    private static Rect BoxRect(RenderBox box) => ParentDataOf(box).offset & box.Size;

    private static BoxParentData ParentDataOf(RenderBox box) => (BoxParentData)box.parentData!;

    protected override double ComputeMinIntrinsicWidth(double height)
    {
        // The overall padding isn't affected by missing avatar or delete icon
        // because we add the padding regardless to give extra padding for the label
        // when they're missing.
        double overallPadding = Theme.Padding.Horizontal + Theme.LabelPadding.Horizontal;
        return overallPadding
               + Avatar.GetMinIntrinsicWidth(height)
               + Label.GetMinIntrinsicWidth(height)
               + DeleteIcon.GetMinIntrinsicWidth(height);
    }

    protected override double ComputeMaxIntrinsicWidth(double height)
    {
        double overallPadding = Theme.Padding.Horizontal + Theme.LabelPadding.Horizontal;
        return overallPadding
               + Avatar.GetMaxIntrinsicWidth(height)
               + Label.GetMaxIntrinsicWidth(height)
               + DeleteIcon.GetMaxIntrinsicWidth(height);
    }

    protected override double ComputeMinIntrinsicHeight(double width)
    {
        return Math.Max(
            ChipHeight,
            Theme.Padding.Vertical + Theme.LabelPadding.Vertical + Label.GetMinIntrinsicHeight(width));
    }

    protected override double ComputeMaxIntrinsicHeight(double width) => GetMinIntrinsicHeight(width);

    protected override double? ComputeDistanceToActualBaseline(TextBaseline baseline)
    {
        // The baseline of this widget is the baseline of the label.
        return (new BaselineOffset(Label.GetDistanceToActualBaseline(baseline)) + ParentDataOf(Label).offset.Dy)
            .Offset;
    }

    private BoxConstraints LabelConstraintsFrom(
        BoxConstraints contentConstraints,
        double iconWidth,
        double contentSize,
        Size rawLabelSize)
    {
        // Now that we know the label height and the width of the icons, we can
        // determine how much to shrink the width constraints for the "real" layout.
        double freeSpace = contentConstraints.MaxWidth
                           - iconWidth
                           - Theme.LabelPadding.Horizontal
                           - Theme.Padding.Horizontal;
        double maxLabelWidth = Math.Max(0.0, freeSpace);
        return new BoxConstraints(
            MinHeight: rawLabelSize.Height,
            MaxHeight: contentSize,
            MaxWidth: double.IsFinite(maxLabelWidth) ? maxLabelWidth : rawLabelSize.Width);
    }

    private Size LayoutAvatar(double contentSize, ChildLayouter layoutChild)
    {
        BoxConstraints avatarConstraints = AvatarBoxConstraints
                                           ?? BoxConstraints.TightFor(width: contentSize, height: contentSize);
        Size avatarBoxSize = layoutChild(Avatar, avatarConstraints);
        if (!Theme.ShowCheckmark && !Theme.ShowAvatar)
        {
            return new Size(0.0, contentSize);
        }

        double avatarFullWidth = Theme.ShowAvatar ? avatarBoxSize.Width : contentSize;
        return new Size(avatarFullWidth * AvatarDrawerAnimation.Value, avatarBoxSize.Height);
    }

    private Size LayoutDeleteIcon(double contentSize, ChildLayouter layoutChild)
    {
        BoxConstraints deleteIconConstraints = DeleteIconBoxConstraints
                                               ?? BoxConstraints.TightFor(width: contentSize, height: contentSize);
        Size boxSize = layoutChild(DeleteIcon, deleteIconConstraints);
        if (!DeleteIconShowing)
        {
            return new Size(0.0, contentSize);
        }

        return new Size(DeleteDrawerAnimation.Value * boxSize.Width, boxSize.Height);
    }

    public override bool HitTest(BoxHitTestResult result, Offset position)
    {
        if (!Size.Contains(position))
        {
            return false;
        }

        bool hitIsOnDeleteIcon = HitIsOnDeleteIcon(
            padding: Theme.Padding,
            labelPadding: Theme.LabelPadding,
            tapPosition: position,
            chipSize: Size,
            deleteButtonSize: DeleteIcon.Size,
            textDirection: TextDirection);
        RenderBox hitTestChild = hitIsOnDeleteIcon ? DeleteIcon : Label;

        Offset center = hitTestChild.Size.Center(Offset.Zero);
        return result.AddWithRawTransform(
            MatrixUtils.ForceToPoint(center),
            position,
            (BoxHitTestResult nested, Offset nestedPosition) =>
            {
                DebugAssertions.Assert(nestedPosition == center);
                return hitTestChild.HitTest(nested, center);
            });
    }

    protected override Size ComputeDryLayout(BoxConstraints constraints)
    {
        return ComputeSizes(constraints, ChildLayoutHelper.DryLayoutChild).Size;
    }

    protected override double? ComputeDryBaseline(BoxConstraints constraints, TextBaseline baseline)
    {
        ChipSizes sizes = ComputeSizes(constraints, ChildLayoutHelper.DryLayoutChild);
        BaselineOffset labelBaseline = new BaselineOffset(Label.GetDryBaseline(sizes.LabelConstraints, baseline))
                                       + ((sizes.Content - sizes.Label.Height + sizes.DensityAdjustment.Dy) / 2)
                                       + Theme.Padding.Top
                                       + Theme.LabelPadding.Top;
        return labelBaseline.Offset;
    }

    private ChipSizes ComputeSizes(BoxConstraints constraints, ChildLayouter layoutChild)
    {
        BoxConstraints contentConstraints = constraints.Loosen();
        // Find out the height of the label within the constraints.
        Size rawLabelSize = Label.GetDryLayout(contentConstraints);
        double contentSize = Math.Max(
            ChipHeight - Theme.Padding.Vertical + Theme.LabelPadding.Vertical,
            rawLabelSize.Height + Theme.LabelPadding.Vertical);
        DebugAssertions.Assert(contentSize >= rawLabelSize.Height);
        Size avatarSize = LayoutAvatar(contentSize, layoutChild);
        Size deleteIconSize = LayoutDeleteIcon(contentSize, layoutChild);

        BoxConstraints labelConstraints = LabelConstraintsFrom(
            contentConstraints,
            avatarSize.Width + deleteIconSize.Width,
            contentSize,
            rawLabelSize);

        Size labelSize = Theme.LabelPadding.InflateSize(layoutChild(Label, labelConstraints));
        var densityAdjustment = new Offset(0.0, Theme.VisualDensity.BaseSizeAdjustment.Dy / 2.0);
        // This is the overall size of the content: it doesn't include
        // theme.padding, that is added in at the end.
        Size overallSize = new Size(avatarSize.Width + labelSize.Width + deleteIconSize.Width, contentSize)
                           + densityAdjustment;
        var paddedSize = new Size(
            overallSize.Width + Theme.Padding.Horizontal,
            overallSize.Height + Theme.Padding.Vertical);

        return new ChipSizes(
            Size: constraints.Constrain(paddedSize),
            Overall: overallSize,
            Content: contentSize,
            DensityAdjustment: densityAdjustment,
            Avatar: avatarSize,
            LabelConstraints: labelConstraints,
            Label: labelSize,
            DeleteIcon: deleteIconSize);
    }

    protected override void PerformLayout()
    {
        ChipSizes sizes = ComputeSizes(Constraints, ChildLayoutHelper.LayoutChild);

        // Now we have all of the dimensions. Place the children where they belong.
        const double left = 0.0;
        double right = sizes.Overall.Width;

        Offset CenterLayout(Size boxSize, double x)
        {
            DebugAssertions.Assert(sizes.Content >= boxSize.Height);
            if (TextDirection == TextDirection.Rtl)
            {
                x -= boxSize.Width;
            }

            return new Offset(x, (sizes.Content - boxSize.Height + sizes.DensityAdjustment.Dy) / 2.0);
        }

        // These are the offsets to the upper left corners of the boxes (including
        // the child's padding) containing the children, for each child, but not
        // including the overall padding.
        Offset avatarOffset = Offset.Zero;
        Offset labelOffset = Offset.Zero;
        Offset deleteIconOffset = Offset.Zero;
        double start;
        switch (TextDirection)
        {
            case TextDirection.Rtl:
                start = right;
                if (Theme.ShowCheckmark || Theme.ShowAvatar)
                {
                    avatarOffset = CenterLayout(sizes.Avatar, start);
                    start -= sizes.Avatar.Width;
                }

                labelOffset = CenterLayout(sizes.Label, start);
                start -= sizes.Label.Width;
                if (DeleteIconShowing)
                {
                    _deleteButtonRect = Rect.FromLTWH(
                        0.0,
                        0.0,
                        sizes.DeleteIcon.Width + Theme.Padding.Right,
                        sizes.Overall.Height + Theme.Padding.Vertical);
                    deleteIconOffset = CenterLayout(sizes.DeleteIcon, start);
                }
                else
                {
                    _deleteButtonRect = Rect.Zero;
                }

                if (Theme.CanTapBody)
                {
                    _pressRect = Rect.FromLTWH(
                        _deleteButtonRect.Width,
                        0.0,
                        sizes.Overall.Width - _deleteButtonRect.Width + Theme.Padding.Horizontal,
                        sizes.Overall.Height + Theme.Padding.Vertical);
                }
                else
                {
                    _pressRect = Rect.Zero;
                }

                break;
            case TextDirection.Ltr:
                start = left;
                if (Theme.ShowCheckmark || Theme.ShowAvatar)
                {
                    avatarOffset = CenterLayout(sizes.Avatar, start - Avatar.Size.Width + sizes.Avatar.Width);
                    start += sizes.Avatar.Width;
                }

                labelOffset = CenterLayout(sizes.Label, start);
                start += sizes.Label.Width;
                if (Theme.CanTapBody)
                {
                    _pressRect = Rect.FromLTWH(
                        0.0,
                        0.0,
                        DeleteIconShowing
                            ? start + Theme.Padding.Left
                            : sizes.Overall.Width + Theme.Padding.Horizontal,
                        sizes.Overall.Height + Theme.Padding.Vertical);
                }
                else
                {
                    _pressRect = Rect.Zero;
                }

                start -= DeleteIcon.Size.Width - sizes.DeleteIcon.Width;
                if (DeleteIconShowing)
                {
                    deleteIconOffset = CenterLayout(sizes.DeleteIcon, start);
                    _deleteButtonRect = Rect.FromLTWH(
                        start + Theme.Padding.Left,
                        0.0,
                        sizes.DeleteIcon.Width + Theme.Padding.Right,
                        sizes.Overall.Height + Theme.Padding.Vertical);
                }
                else
                {
                    _deleteButtonRect = Rect.Zero;
                }

                break;
        }

        // Center the label vertically.
        labelOffset += new Offset(
            0.0,
            (sizes.Label.Height - Theme.LabelPadding.Vertical - Label.Size.Height) / 2.0);
        ParentDataOf(Avatar).offset = Theme.Padding.TopLeft + avatarOffset;
        ParentDataOf(Label).offset = Theme.Padding.TopLeft + labelOffset + Theme.LabelPadding.TopLeft;
        ParentDataOf(DeleteIcon).offset = Theme.Padding.TopLeft + deleteIconOffset;
        var paddedSize = new Size(
            sizes.Overall.Width + Theme.Padding.Horizontal,
            sizes.Overall.Height + Theme.Padding.Vertical);
        Size = Constraints.Constrain(paddedSize);
        DebugAssertions.Assert(
            Size.Height == Constraints.ConstrainHeight(paddedSize.Height),
            $"Constrained height {Size.Height} doesn't match expected height "
            + $"{Constraints.ConstrainWidth(paddedSize.Height)}");
        DebugAssertions.Assert(
            Size.Width == Constraints.ConstrainWidth(paddedSize.Width),
            $"Constrained width {Size.Width} doesn't match expected width "
            + $"{Constraints.ConstrainWidth(paddedSize.Width)}");
    }

    private Color DisabledColor
    {
        get
        {
            if (EnableAnimation.IsCompleted)
            {
                return Colors.White;
            }

            Color color = Theme.Brightness switch
            {
                Brightness.Light => Colors.White,
                _ => Colors.Black,
            };
            return new ColorTween(begin: color.WithAlpha(DisabledAlpha), end: color).Evaluate(EnableAnimation)!;
        }
    }

    private void PaintCheck(Canvas canvas, Offset origin, double size)
    {
        Color? paintColor = Theme.CheckmarkColor
                            ?? (Theme.Brightness, Theme.ShowAvatar) switch
                            {
                                (Brightness.Light, true) => Colors.White,
                                (Brightness.Light, false) => Colors.Black.WithAlpha(CheckmarkAlpha),
                                (_, true) => Colors.Black,
                                (_, false) => Colors.White.WithAlpha(CheckmarkAlpha),
                            };

        var fadeTween = new ColorTween(begin: Colors.Transparent, end: paintColor);

        paintColor = CheckmarkAnimation.Status == AnimationStatus.Reverse
            ? fadeTween.Evaluate(CheckmarkAnimation)
            : paintColor;

        var paint = new Paint
        {
            Color = paintColor!,
            Style = PaintingStyle.Stroke,
            StrokeWidth = CheckmarkStrokeWidth * Avatar.Size.Height / 24.0,
        };
        double t = CheckmarkAnimation.Status == AnimationStatus.Reverse ? 1.0 : CheckmarkAnimation.Value;
        if (t == 0.0)
        {
            // Nothing to draw.
            return;
        }

        DebugAssertions.Assert(t is > 0.0 and <= 1.0);
        // As t goes from 0.0 to 1.0, animate the two check mark strokes from the
        // short side to the long side.
        var path = new Path();
        var start = new Offset(size * 0.15, size * 0.45);
        var mid = new Offset(size * 0.4, size * 0.7);
        var end = new Offset(size * 0.85, size * 0.25);
        if (t < 0.5)
        {
            double strokeT = t * 2.0;
            Offset drawMid = LerpOffset(start, mid, strokeT);
            path.MoveTo(origin.Dx + start.Dx, origin.Dy + start.Dy);
            path.LineTo(origin.Dx + drawMid.Dx, origin.Dy + drawMid.Dy);
        }
        else
        {
            double strokeT = (t - 0.5) * 2.0;
            Offset drawEnd = LerpOffset(mid, end, strokeT);
            path.MoveTo(origin.Dx + start.Dx, origin.Dy + start.Dy);
            path.LineTo(origin.Dx + mid.Dx, origin.Dy + mid.Dy);
            path.LineTo(origin.Dx + drawEnd.Dx, origin.Dy + drawEnd.Dy);
        }

        canvas.DrawPath(path, paint);
    }

    private static Offset LerpOffset(Offset a, Offset b, double t) => Offset.Lerp(a, b, t);

    private void PaintSelectionOverlay(PaintingContext context, Offset offset)
    {
        if (!IsDrawingCheckmark)
        {
            return;
        }

        if (Theme.ShowAvatar)
        {
            Rect avatarRect = BoxRect(Avatar).Shift(offset);
            var darkenPaint = new Paint
            {
                Color = SelectionScrimTween.Evaluate(CheckmarkAnimation)!,
                BlendMode = BlendMode.SrcATop,
            };
            if (AvatarBorder!.PreferPaintInterior)
            {
                AvatarBorder.PaintInterior(context.Canvas, avatarRect, darkenPaint);
            }
            else
            {
                context.Canvas.DrawPath(AvatarBorder.GetOuterPath(avatarRect), darkenPaint);
            }
        }

        // Need to make the check mark be a little smaller than the avatar.
        double checkSize = Avatar.Size.Height * 0.75;
        Offset checkOffset = ParentDataOf(Avatar).offset
                             + new Offset(Avatar.Size.Height * 0.125, Avatar.Size.Height * 0.125);
        PaintCheck(context.Canvas, offset + checkOffset, checkSize);
    }

    private void PaintAvatar(PaintingContext context, Offset offset)
    {
        void PaintWithOverlay(PaintingContext context, Offset offset)
        {
            context.PaintChild(Avatar, ParentDataOf(Avatar).offset + offset);
            PaintSelectionOverlay(context, offset);
        }

        if (!Theme.ShowAvatar && AvatarDrawerAnimation.IsDismissed)
        {
            _avatarOpacityLayerHandler.Layer = null;
            return;
        }

        Color disabledColor = DisabledColor;
        int disabledColorAlpha = disabledColor.Alpha;
        if (NeedsCompositing)
        {
            _avatarOpacityLayerHandler.Layer = context.PushOpacity(
                offset,
                disabledColorAlpha,
                PaintWithOverlay,
                oldLayer: _avatarOpacityLayerHandler.Layer);
        }
        else
        {
            _avatarOpacityLayerHandler.Layer = null;
            if (disabledColorAlpha != 0xff)
            {
                context.Canvas.SaveLayer(
                    BoxRect(Avatar).Shift(offset).Inflate(20.0),
                    new Paint { Color = disabledColor });
            }

            PaintWithOverlay(context, offset);
            if (disabledColorAlpha != 0xff)
            {
                context.Canvas.Restore();
            }
        }
    }

    private void PaintChild(PaintingContext context, Offset offset, RenderBox? child, bool isDeleteIcon)
    {
        if (child is null)
        {
            _labelOpacityLayerHandler.Layer = null;
            _deleteIconOpacityLayerHandler.Layer = null;
            return;
        }

        void PaintOffsetChild(PaintingContext context, Offset offset)
        {
            context.PaintChild(child, ParentDataOf(child).offset + offset);
        }

        int disabledColorAlpha = DisabledColor.Alpha;
        if (!EnableAnimation.IsCompleted)
        {
            if (NeedsCompositing)
            {
                _labelOpacityLayerHandler.Layer = context.PushOpacity(
                    offset,
                    disabledColorAlpha,
                    PaintOffsetChild,
                    oldLayer: _labelOpacityLayerHandler.Layer);
                if (isDeleteIcon)
                {
                    _deleteIconOpacityLayerHandler.Layer = context.PushOpacity(
                        offset,
                        disabledColorAlpha,
                        PaintOffsetChild,
                        oldLayer: _deleteIconOpacityLayerHandler.Layer);
                }
            }
            else
            {
                _labelOpacityLayerHandler.Layer = null;
                _deleteIconOpacityLayerHandler.Layer = null;
                Rect childRect = BoxRect(child).Shift(offset);
                context.Canvas.SaveLayer(childRect.Inflate(20.0), new Paint { Color = DisabledColor });
                context.PaintChild(child, ParentDataOf(child).offset + offset);
                context.Canvas.Restore();
            }
        }
        else
        {
            context.PaintChild(child, ParentDataOf(child).offset + offset);
        }
    }

    protected override void OnAttach()
    {
        base.OnAttach();
        CheckmarkAnimation.AddListener(MarkNeedsPaint);
        AvatarDrawerAnimation.AddListener(MarkNeedsLayout);
        DeleteDrawerAnimation.AddListener(MarkNeedsLayout);
        EnableAnimation.AddListener(MarkNeedsPaint);
    }

    protected override void OnDetach()
    {
        CheckmarkAnimation.RemoveListener(MarkNeedsPaint);
        AvatarDrawerAnimation.RemoveListener(MarkNeedsLayout);
        DeleteDrawerAnimation.RemoveListener(MarkNeedsLayout);
        EnableAnimation.RemoveListener(MarkNeedsPaint);
        base.OnDetach();
    }

    public override void Dispose()
    {
        _labelOpacityLayerHandler.Layer = null;
        _deleteIconOpacityLayerHandler.Layer = null;
        _avatarOpacityLayerHandler.Layer = null;
        base.Dispose();
    }

    public override void Paint(PaintingContext context, Offset offset)
    {
        PaintAvatar(context, offset);
        if (DeleteIconShowing)
        {
            PaintChild(context, offset, DeleteIcon, isDeleteIcon: true);
        }

        PaintChild(context, offset, Label, isDeleteIcon: false);
    }

    protected override void DebugPaint(PaintingContext context, Offset offset)
    {
        if (!Constants.KDebugMode || !DebugShowTapTargetOutlines)
        {
            return;
        }

#pragma warning disable CS0162 // Unreachable while DebugShowTapTargetOutlines is false, as in Dart.
        // Draws a rect around the tap targets to help with visualizing where
        // they really are.
        var outlinePaint = new Paint
        {
            Color = new Color(0xff800000),
            StrokeWidth = 1.0,
            Style = PaintingStyle.Stroke,
        };
        if (DeleteIconShowing)
        {
            context.Canvas.DrawRect(_deleteButtonRect.Shift(offset), outlinePaint);
        }

        outlinePaint.Color = new Color(0xff008000);
        context.Canvas.DrawRect(_pressRect.Shift(offset), outlinePaint);
#pragma warning restore CS0162
    }

    protected override bool HitTestSelf(Offset position) =>
        _deleteButtonRect.Contains(position) || _pressRect.Contains(position);

    /// <summary>Dart's <c>_hitIsOnDeleteIcon</c>.</summary>
    private static bool HitIsOnDeleteIcon(
        EdgeInsets padding,
        EdgeInsets labelPadding,
        Offset tapPosition,
        Size chipSize,
        Size deleteButtonSize,
        TextDirection textDirection)
    {
        // The chipSize includes the padding, so we need to deflate the size and adjust the
        // tap position to account for the padding.
        Size deflatedSize = padding.DeflateSize(chipSize);
        Offset adjustedPosition = tapPosition - new Offset(padding.Left, padding.Top);
        // The delete button hit area should be at least the width of the delete
        // button and right label padding, but, if there's room, up to 24 pixels
        // from the center of the delete icon (corresponding to part of a 48x48
        // square that Material would prefer for touch targets), but no more than
        // approximately half of the overall size of the chip when the chip is
        // small.
        //
        // This isn't affected by materialTapTargetSize because it only applies to the
        // width of the tappable region within the chip, not outside of the chip,
        // which is handled elsewhere. Also because delete buttons aren't specified to
        // be used on touch devices, only desktop devices.

        // Max out at not quite half, so that tests that tap on the center of a small
        // chip will still hit the chip, not the delete button.
        double accessibleDeleteButtonWidth = Math.Min(
            deflatedSize.Width * 0.499,
            Math.Min(labelPadding.Right + deleteButtonSize.Width, 24.0 + (deleteButtonSize.Width / 2.0)));
        return textDirection switch
        {
            TextDirection.Ltr => adjustedPosition.Dx >= deflatedSize.Width - accessibleDeleteButtonWidth,
            _ => adjustedPosition.Dx <= accessibleDeleteButtonWidth,
        };
    }
}

/// <summary>Dart's <c>_ChipSizes</c>.</summary>
internal readonly record struct ChipSizes(
    Size Size,
    Size Overall,
    double Content,
    Size Avatar,
    BoxConstraints LabelConstraints,
    Size Label,
    Size DeleteIcon,
    Offset DensityAdjustment);

/// <summary>Dart's <c>_UnconstrainedInkSplashFactory</c>.</summary>
internal sealed class UnconstrainedInkSplashFactory : InteractiveInkFeatureFactory
{
    public UnconstrainedInkSplashFactory(InteractiveInkFeatureFactory parentFactory)
    {
        ParentFactory = parentFactory;
    }

    public InteractiveInkFeatureFactory ParentFactory { get; }

    // Dart does not forward `containedInkWell`, so the splash is never contained.
    public override InteractiveInkFeature Create(
        MaterialInkController controller,
        RenderBox referenceBox,
        Offset position,
        Color color,
        TextDirection textDirection,
        bool containedInkWell = false,
        RectCallback? rectCallback = null,
        BorderRadius? borderRadius = null,
        ShapeBorder? customBorder = null,
        double? radius = null,
        Action? onRemoved = null)
    {
        return ParentFactory.Create(
            controller: controller,
            referenceBox: referenceBox,
            position: position,
            color: color,
            rectCallback: rectCallback,
            borderRadius: borderRadius,
            customBorder: customBorder,
            radius: radius,
            onRemoved: onRemoved,
            textDirection: textDirection);
    }
}

/// <summary>Dart's <c>_EnsureMinSemanticsSize</c>.</summary>
internal sealed class EnsureMinSemanticsSize : SingleChildRenderObjectWidget
{
    public EnsureMinSemanticsSize(Size semanticSize, Widget? child = null) : base(child)
    {
        SemanticSize = semanticSize;
    }

    public Size SemanticSize { get; }

    public override RenderObject CreateRenderObject(BuildContext context)
    {
        return new RenderEnsureMinSemanticsSize(SemanticSize);
    }

    public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
    {
        ((RenderEnsureMinSemanticsSize)renderObject).SemanticSize = SemanticSize;
    }
}

/// <summary>Dart's <c>_RenderEnsureMinSemanticsSize</c>.</summary>
internal sealed class RenderEnsureMinSemanticsSize : RenderProxyBox
{
    private Size _semanticSize;

    public RenderEnsureMinSemanticsSize(Size semanticSize, RenderBox? child = null) : base(child)
    {
        _semanticSize = semanticSize;
    }

    public Size SemanticSize
    {
        get => _semanticSize;
        set
        {
            if (_semanticSize == value)
            {
                return;
            }

            _semanticSize = value;
            MarkNeedsSemanticsUpdate();
        }
    }

    protected override void DescribeSemanticsConfiguration(SemanticsConfiguration configuration)
    {
        base.DescribeSemanticsConfiguration(configuration);
        configuration.IsSemanticBoundary = true;
        configuration.IsButton = true;
    }

    protected override Rect SemanticBounds => Rect.FromCenter(
        center: PaintBounds.Center,
        width: Math.Max(_semanticSize.Width, Size.Width),
        height: Math.Max(_semanticSize.Height, Size.Height));
}
