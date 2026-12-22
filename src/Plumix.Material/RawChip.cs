using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/chip.dart

/// <summary>Used to override the default curves and durations of a chip's animations.</summary>
/// <remarks>As in Flutter, only the durations are read.</remarks>
public sealed record ChipAnimationStyle(
    AnimationStyle? EnableAnimation = null,
    AnimationStyle? SelectAnimation = null,
    AnimationStyle? AvatarDrawerAnimation = null,
    AnimationStyle? DeleteDrawerAnimation = null);

/// <summary>A raw Material Design chip, which the other chip types are built on.</summary>
public sealed class RawChip : StatefulWidget,
    IChipAttributes,
    IDeletableChipAttributes,
    ICheckmarkableChipAttributes,
    ISelectableChipAttributes,
    IDisabledChipAttributes,
    ITappableChipAttributes
{
    private static readonly Icon DefaultDeleteIcon = new(Icons.Cancel);

    public RawChip(
        Widget label,
        Widget? avatar = null,
        TextStyle? labelStyle = null,
        EdgeInsetsGeometry? labelPadding = null,
        Action? onPressed = null,
        Action<bool>? onSelected = null,
        double? pressElevation = null,
        bool selected = false,
        bool? showCheckmark = null,
        Color? checkmarkColor = null,
        string? tooltip = null,
        WidgetStateBorderSide? side = null,
        OutlinedBorder? shape = null,
        Clip clipBehavior = Clip.None,
        FocusNode? focusNode = null,
        bool autofocus = false,
        Color? disabledColor = null,
        Color? selectedColor = null,
        IWidgetStateProperty<Color?>? color = null,
        Color? backgroundColor = null,
        EdgeInsetsGeometry? padding = null,
        VisualDensity? visualDensity = null,
        bool isEnabled = true,
        bool tapEnabled = true,
        MaterialTapTargetSize? materialTapTargetSize = null,
        double? elevation = null,
        Color? shadowColor = null,
        Color? surfaceTintColor = null,
        Color? selectedShadowColor = null,
        ShapeBorder? avatarBorder = null,
        IconThemeData? iconTheme = null,
        BoxConstraints? avatarBoxConstraints = null,
        ChipAnimationStyle? chipAnimationStyle = null,
        MouseCursor? mouseCursor = null,
        Widget? deleteIcon = null,
        Action? onDeleted = null,
        Color? deleteIconColor = null,
        string? deleteButtonTooltipMessage = null,
        BoxConstraints? deleteIconBoxConstraints = null,
        ChipThemeData? defaultProperties = null,
        Key? key = null) : base(key)
    {
        if (onPressed is not null && onSelected is not null)
        {
            throw new ArgumentException("RawChip accepts onPressed or onSelected, but not both.");
        }

        if (pressElevation.HasValue && (!double.IsFinite(pressElevation.Value) || pressElevation.Value < 0))
        {
            throw new ArgumentOutOfRangeException(nameof(pressElevation));
        }

        if (elevation.HasValue && (!double.IsFinite(elevation.Value) || elevation.Value < 0))
        {
            throw new ArgumentOutOfRangeException(nameof(elevation));
        }

        Label = label ?? throw new ArgumentNullException(nameof(label));
        Avatar = avatar;
        LabelStyle = labelStyle;
        LabelPadding = labelPadding;
        OnPressed = onPressed;
        OnSelected = onSelected;
        PressElevation = pressElevation;
        Selected = selected;
        ShowCheckmark = showCheckmark;
        CheckmarkColor = checkmarkColor;
        Tooltip = tooltip;
        Side = side;
        Shape = shape;
        ClipBehavior = clipBehavior;
        FocusNode = focusNode;
        Autofocus = autofocus;
        DisabledColor = disabledColor;
        SelectedColor = selectedColor;
        Color = color;
        BackgroundColor = backgroundColor;
        Padding = padding;
        VisualDensity = visualDensity;
        IsEnabled = isEnabled;
        TapEnabled = tapEnabled;
        MaterialTapTargetSize = materialTapTargetSize;
        Elevation = elevation;
        ShadowColor = shadowColor;
        SurfaceTintColor = surfaceTintColor;
        SelectedShadowColor = selectedShadowColor;
        AvatarBorder = avatarBorder ?? new CircleBorder();
        IconTheme = iconTheme;
        AvatarBoxConstraints = avatarBoxConstraints;
        ChipAnimationStyle = chipAnimationStyle;
        MouseCursor = mouseCursor;
        DeleteIcon = deleteIcon ?? DefaultDeleteIcon;
        OnDeleted = onDeleted;
        DeleteIconColor = deleteIconColor;
        DeleteButtonTooltipMessage = deleteButtonTooltipMessage;
        DeleteIconBoxConstraints = deleteIconBoxConstraints;
        DefaultProperties = defaultProperties;
    }

    public Widget? Avatar { get; }
    public Widget Label { get; }
    public TextStyle? LabelStyle { get; }
    public EdgeInsetsGeometry? LabelPadding { get; }
    public Action? OnPressed { get; }
    public Action<bool>? OnSelected { get; }
    public double? PressElevation { get; }
    public bool Selected { get; }
    public bool? ShowCheckmark { get; }
    public Color? CheckmarkColor { get; }
    public string? Tooltip { get; }
    public WidgetStateBorderSide? Side { get; }
    public OutlinedBorder? Shape { get; }
    public Clip ClipBehavior { get; }
    public FocusNode? FocusNode { get; }
    public bool Autofocus { get; }
    public Color? DisabledColor { get; }
    public Color? SelectedColor { get; }
    public IWidgetStateProperty<Color?>? Color { get; }
    public Color? BackgroundColor { get; }
    public EdgeInsetsGeometry? Padding { get; }
    public VisualDensity? VisualDensity { get; }
    public bool IsEnabled { get; }
    public MaterialTapTargetSize? MaterialTapTargetSize { get; }
    public double? Elevation { get; }
    public Color? ShadowColor { get; }
    public Color? SurfaceTintColor { get; }
    public Color? SelectedShadowColor { get; }
    public ShapeBorder AvatarBorder { get; }
    public IconThemeData? IconTheme { get; }
    public BoxConstraints? AvatarBoxConstraints { get; }
    public Widget DeleteIcon { get; }
    public Action? OnDeleted { get; }
    public Color? DeleteIconColor { get; }
    public string? DeleteButtonTooltipMessage { get; }
    public BoxConstraints? DeleteIconBoxConstraints { get; }
    public ChipAnimationStyle? ChipAnimationStyle { get; }
    public MouseCursor? MouseCursor { get; }
    public bool TapEnabled { get; }

    /// <summary>
    /// The defaults of the chip's properties, used for each one that neither the chip nor the ambient
    /// <see cref="ChipTheme"/> sets. If null, they come from the ambient <see cref="Theme"/>.
    /// </summary>
    public ChipThemeData? DefaultProperties { get; }

    public override State CreateState() => new RawChipState();
}

/// <summary>Dart's <c>_RawChipState</c>.</summary>
internal sealed class RawChipState : State<RawChip>
{
    private static readonly TimeSpan PressedAnimationDuration = TimeSpan.FromMilliseconds(75);
    private static readonly TimeSpan SelectDuration = TimeSpan.FromMilliseconds(195);
    private static readonly TimeSpan CheckmarkDuration = TimeSpan.FromMilliseconds(150);
    private static readonly TimeSpan CheckmarkReverseDuration = TimeSpan.FromMilliseconds(50);
    private static readonly TimeSpan DrawerDuration = TimeSpan.FromMilliseconds(150);
    private static readonly TimeSpan ReverseDrawerDuration = TimeSpan.FromMilliseconds(100);
    private static readonly TimeSpan DisableDuration = TimeSpan.FromMilliseconds(75);
    private static readonly IReadOnlySet<WidgetState> NoStates = new HashSet<WidgetState>();

    private readonly WidgetStatesController _statesController = new();
    private AnimationController _selectController = null!;
    private AnimationController _avatarDrawerController = null!;
    private AnimationController _deleteDrawerController = null!;
    private AnimationController _enableController = null!;
    private CurvedAnimation _checkmarkAnimation = null!;
    private CurvedAnimation _avatarDrawerAnimation = null!;
    private CurvedAnimation _deleteDrawerAnimation = null!;
    private CurvedAnimation _enableAnimation = null!;
    private CurvedAnimation _selectionFade = null!;
    private bool _isTapping;

    private bool HasDeleteButton => Widget.OnDeleted is not null;

    private bool HasAvatar => Widget.Avatar is not null;

    private bool CanTap => Widget.IsEnabled
                           && Widget.TapEnabled
                           && (Widget.OnPressed is not null || Widget.OnSelected is not null);

    private bool IsTapping => CanTap && _isTapping;

    public override void InitState()
    {
        base.InitState();
        _statesController.Update(WidgetState.Disabled, !Widget.IsEnabled);
        _statesController.Update(WidgetState.Selected, Widget.Selected);
        _statesController.AddListener(() => SetState(() => { }));
        _selectController = new AnimationController(
            duration: Widget.ChipAnimationStyle?.SelectAnimation?.Duration ?? SelectDuration,
            reverseDuration: Widget.ChipAnimationStyle?.SelectAnimation?.ReverseDuration,
            value: Widget.Selected ? 1.0 : 0.0,
            vsync: this);
        _selectionFade = new CurvedAnimation(_selectController, Curves.FastOutSlowIn);
        _avatarDrawerController = new AnimationController(
            duration: Widget.ChipAnimationStyle?.AvatarDrawerAnimation?.Duration ?? DrawerDuration,
            reverseDuration: Widget.ChipAnimationStyle?.AvatarDrawerAnimation?.ReverseDuration,
            value: HasAvatar || Widget.Selected ? 1.0 : 0.0,
            vsync: this);
        _deleteDrawerController = new AnimationController(
            duration: Widget.ChipAnimationStyle?.DeleteDrawerAnimation?.Duration ?? DrawerDuration,
            reverseDuration: Widget.ChipAnimationStyle?.DeleteDrawerAnimation?.ReverseDuration,
            value: HasDeleteButton ? 1.0 : 0.0,
            vsync: this);
        _enableController = new AnimationController(
            duration: Widget.ChipAnimationStyle?.EnableAnimation?.Duration ?? DisableDuration,
            reverseDuration: Widget.ChipAnimationStyle?.EnableAnimation?.ReverseDuration,
            value: Widget.IsEnabled ? 1.0 : 0.0,
            vsync: this);

        // These will delay the start of some animations, and/or reduce their
        // length compared to the overall select animation, using Intervals.
        double checkmarkPercentage = CheckmarkDuration / SelectDuration;
        double checkmarkReversePercentage = CheckmarkReverseDuration / SelectDuration;
        double avatarDrawerReversePercentage = ReverseDrawerDuration / SelectDuration;
        _checkmarkAnimation = new CurvedAnimation(
            _selectController,
            new Interval(1.0 - checkmarkPercentage, 1.0, curve: Curves.FastOutSlowIn),
            reverseCurve: new Interval(1.0 - checkmarkReversePercentage, 1.0, curve: Curves.FastOutSlowIn));
        _deleteDrawerAnimation = new CurvedAnimation(_deleteDrawerController, Curves.FastOutSlowIn);
        _avatarDrawerAnimation = new CurvedAnimation(
            _avatarDrawerController,
            Curves.FastOutSlowIn,
            reverseCurve: new Interval(1.0 - avatarDrawerReversePercentage, 1.0, curve: Curves.FastOutSlowIn));
        _enableAnimation = new CurvedAnimation(_enableController, Curves.FastOutSlowIn);
    }

    public override void Dispose()
    {
        _selectController.Dispose();
        _avatarDrawerController.Dispose();
        _deleteDrawerController.Dispose();
        _enableController.Dispose();
        _checkmarkAnimation.Dispose();
        _avatarDrawerAnimation.Dispose();
        _deleteDrawerAnimation.Dispose();
        _enableAnimation.Dispose();
        _selectionFade.Dispose();
        _statesController.Dispose();
        base.Dispose();
    }

    private void HandleTapDown(TapDownDetails details)
    {
        if (!CanTap)
        {
            return;
        }

        _statesController.Update(WidgetState.Pressed, true);
        SetState(() => _isTapping = true);
    }

    private void HandleTapCancel()
    {
        if (!CanTap)
        {
            return;
        }

        _statesController.Update(WidgetState.Pressed, false);
        SetState(() => _isTapping = false);
    }

    private void HandleTap()
    {
        if (!CanTap)
        {
            return;
        }

        _statesController.Update(WidgetState.Pressed, false);
        SetState(() => _isTapping = false);
        // Only one of these can be set, so only one will be called.
        Widget.OnSelected?.Invoke(!Widget.Selected);
        Widget.OnPressed?.Invoke();
    }

    // Dart's `WidgetStateProperty.resolveAs<BorderSide?>`: a plain side applies in every state.
    private BorderSide? ResolveSide(WidgetStateBorderSide? side) =>
        side?.Resolve(side.IsStateful ? _statesController.Value : NoStates);

    private OutlinedBorder? ResolveShape(OutlinedBorder? shape) =>
        WidgetStateProperty<OutlinedBorder?>.ResolveAs(shape, _statesController.Value);

    private OutlinedBorder GetShape(ChipThemeData chipTheme, ChipThemeData chipDefaults)
    {
        BorderSide? resolvedSide = ResolveSide(Widget.Side) ?? ResolveSide(chipTheme.Side);
        OutlinedBorder resolvedShape = ResolveShape(Widget.Shape)
                                       ?? ResolveShape(chipTheme.Shape)
                                       ?? ResolveShape(chipDefaults.Shape)
                                       // TODO(tahatesser): Remove this fallback when Material 2 is deprecated.
                                       ?? new StadiumBorder();
        // If the side is provided, shape uses the provided side.
        if (resolvedSide is not null)
        {
            return resolvedShape.CopyWith(side: resolvedSide);
        }

        // If the side is not provided and the shape's side is not [BorderSide.none],
        // then the shape's side is used. Otherwise, the default side is used.
        return resolvedShape.Side != BorderSide.None
            ? resolvedShape
            : resolvedShape.CopyWith(side: ResolveSide(chipDefaults.Side));
    }

    private Color? ResolveColor(
        IWidgetStateProperty<Color?>? color = null,
        Color? selectedColor = null,
        Color? backgroundColor = null,
        Color? disabledColor = null,
        IWidgetStateProperty<Color?>? defaultColor = null)
    {
        return new IndividualOverrides(
                   color: color,
                   selectedColor: selectedColor,
                   backgroundColor: backgroundColor,
                   disabledColor: disabledColor).Resolve(_statesController.Value)
               ?? defaultColor?.Resolve(_statesController.Value);
    }

    /// <summary>
    /// Picks between three different colors, depending upon the state of two different animations.
    /// </summary>
    private Color? GetBackgroundColor(ThemeData theme, ChipThemeData chipTheme, ChipThemeData chipDefaults)
    {
        ColorTween backgroundTween;
        ColorTween selectTween;
        if (theme.UseMaterial3)
        {
            Color? disabledColor = ResolveColor(
                color: Widget.Color ?? chipTheme.Color,
                disabledColor: Widget.DisabledColor ?? chipTheme.DisabledColor,
                defaultColor: chipDefaults.Color);
            Color? backgroundColor = ResolveColor(
                color: Widget.Color ?? chipTheme.Color,
                backgroundColor: Widget.BackgroundColor ?? chipTheme.BackgroundColor,
                defaultColor: chipDefaults.Color);
            Color? selectedColor = ResolveColor(
                color: Widget.Color ?? chipTheme.Color,
                selectedColor: Widget.SelectedColor ?? chipTheme.SelectedColor,
                defaultColor: chipDefaults.Color);
            backgroundTween = new ColorTween(begin: disabledColor, end: backgroundColor);
            selectTween = new ColorTween(begin: backgroundTween.Evaluate(_enableController), end: selectedColor);
            return selectTween.Evaluate(_selectionFade);
        }

        backgroundTween = new ColorTween(
            begin: Widget.DisabledColor ?? chipTheme.DisabledColor ?? theme.DisabledColor,
            end: Widget.BackgroundColor
                 ?? chipTheme.BackgroundColor
                 ?? theme.ChipTheme.BackgroundColor
                 ?? chipDefaults.BackgroundColor);
        selectTween = new ColorTween(
            begin: backgroundTween.Evaluate(_enableController),
            end: Widget.SelectedColor
                 ?? chipTheme.SelectedColor
                 ?? theme.ChipTheme.SelectedColor
                 ?? chipDefaults.SelectedColor);
        return selectTween.Evaluate(_selectionFade);
    }

    public override void DidUpdateWidget(RawChip oldWidget)
    {
        base.DidUpdateWidget(oldWidget);
        if (oldWidget.IsEnabled != Widget.IsEnabled)
        {
            SetState(() =>
            {
                _statesController.Update(WidgetState.Disabled, !Widget.IsEnabled);
                Drive(_enableController, Widget.IsEnabled);
            });
        }

        if (!Equals(oldWidget.Avatar, Widget.Avatar) || oldWidget.Selected != Widget.Selected)
        {
            SetState(() => Drive(_avatarDrawerController, HasAvatar || Widget.Selected));
        }

        if (oldWidget.Selected != Widget.Selected)
        {
            SetState(() =>
            {
                _statesController.Update(WidgetState.Selected, Widget.Selected);
                Drive(_selectController, Widget.Selected);
            });
        }

        if (oldWidget.OnDeleted != Widget.OnDeleted)
        {
            SetState(() => Drive(_deleteDrawerController, HasDeleteButton));
        }
    }

    private static void Drive(AnimationController controller, bool forward)
    {
        if (forward)
        {
            controller.Forward();
        }
        else
        {
            controller.Reverse();
        }
    }

    private static Widget? WrapWithTooltip(string? tooltip, bool enabled, Widget? child)
    {
        if (child is null || !enabled || tooltip is null)
        {
            return child;
        }

        return new Tooltip(message: tooltip, child: child);
    }

    private Widget? BuildDeleteIcon(
        BuildContext context,
        ThemeData theme,
        ChipThemeData chipTheme,
        ChipThemeData chipDefaults)
    {
        if (!HasDeleteButton)
        {
            return null;
        }

        IconThemeData iconTheme = Widget.IconTheme
                                  ?? chipTheme.IconTheme
                                  ?? theme.ChipTheme.IconTheme
                                  ?? ChipDefaultsM3.IconTheme(context, Widget.IsEnabled);
        Color? effectiveDeleteIconColor = WidgetStateProperty<Color?>.ResolveAs(
            Widget.DeleteIconColor
            ?? chipTheme.DeleteIconColor
            ?? theme.ChipTheme.DeleteIconColor
            ?? Widget.IconTheme?.Color
            ?? chipTheme.IconTheme?.Color
            ?? chipDefaults.DeleteIconColor,
            _statesController.Value);
        double effectiveIconSize = Widget.IconTheme?.Size
                                   ?? chipTheme.IconTheme?.Size
                                   ?? theme.ChipTheme.IconTheme?.Size
                                   ?? ChipDefaultsM3.IconTheme(context, Widget.IsEnabled).Size!.Value;
        MaterialTapTargetSize effectiveMaterialTapTargetSize =
            Widget.MaterialTapTargetSize ?? theme.MaterialTapTargetSize;
        Size semanticSize = effectiveMaterialTapTargetSize switch
        {
            MaterialTapTargetSize.Padded => Size.Square(WidgetConstants.MinInteractiveDimension),
            _ => Size.Square(WidgetConstants.MinInteractiveDimension - 8.0),
        };
        VisualDensity effectiveVisualDensity = Widget.VisualDensity ?? theme.VisualDensity;
        return new EnsureMinSemanticsSize(
            semanticSize: semanticSize + effectiveVisualDensity.BaseSizeAdjustment,
            child: WrapWithTooltip(
                tooltip: Widget.DeleteButtonTooltipMessage
                         ?? MaterialLocalizations.Of(context).DeleteButtonTooltip,
                enabled: Widget.IsEnabled && Widget.OnDeleted is not null,
                child: new InkWell(
                    // Radius should be slightly less than the full size of the chip.
                    radius: (RenderChip.ChipHeight + (Widget.Padding?.Vertical ?? 0.0)) * .45,
                    // Keeps the splash from being constrained to the icon alone.
                    splashFactory: new UnconstrainedInkSplashFactory(Theme.Of(context).SplashFactory),
                    customBorder: new CircleBorder(),
                    onTap: Widget.IsEnabled ? Widget.OnDeleted : null,
                    child: new IconTheme(
                        data: iconTheme.CopyWith(color: effectiveDeleteIconColor, size: effectiveIconSize),
                        child: Widget.DeleteIcon))));
    }

    public override Widget Build(BuildContext context)
    {
        DebugAssertions.Assert(MaterialDebug.DebugCheckHasMaterial(context));
        DebugAssertions.Assert(WidgetsDebug.DebugCheckHasMediaQuery(context));
        DebugAssertions.Assert(WidgetsDebug.DebugCheckHasDirectionality(context));
        DebugAssertions.Assert(MaterialDebug.DebugCheckHasMaterialLocalizations(context));

        ThemeData theme = Theme.Of(context);
        ChipThemeData chipTheme = ChipTheme.Of(context);
        Brightness brightness = chipTheme.Brightness ?? theme.Brightness;
        ChipThemeData chipDefaults = Widget.DefaultProperties
                                     ?? (theme.UseMaterial3
                                         ? ChipDefaultsM3.Of(context, Widget.IsEnabled)
                                         : ChipThemeData.FromDefaults(
                                             brightness: brightness,
                                             secondaryColor: brightness == Brightness.Dark
                                                 ? Colors.TealAccent.Shade200
                                                 : theme.PrimaryColor,
                                             labelStyle: theme.TextTheme.BodyLarge));
        TextDirection? textDirection = Directionality.MaybeOf(context);
        OutlinedBorder resolvedShape = GetShape(chipTheme, chipDefaults);

        double elevation = Widget.Elevation ?? chipTheme.Elevation ?? chipDefaults.Elevation ?? 0;
        double pressElevation = Widget.PressElevation
                                ?? chipTheme.PressElevation
                                ?? chipDefaults.PressElevation
                                ?? 0;
        Color? shadowColor = Widget.ShadowColor ?? chipTheme.ShadowColor ?? chipDefaults.ShadowColor;
        Color? surfaceTintColor = Widget.SurfaceTintColor
                                  ?? chipTheme.SurfaceTintColor
                                  ?? chipDefaults.SurfaceTintColor;
        Color? selectedShadowColor = Widget.SelectedShadowColor
                                     ?? chipTheme.SelectedShadowColor
                                     ?? chipDefaults.SelectedShadowColor;
        Color? checkmarkColor = Widget.CheckmarkColor ?? chipTheme.CheckmarkColor ?? chipDefaults.CheckmarkColor;
        bool showCheckmark = Widget.ShowCheckmark ?? chipTheme.ShowCheckmark ?? chipDefaults.ShowCheckmark!.Value;
        EdgeInsetsGeometry padding = Widget.Padding ?? chipTheme.Padding ?? chipDefaults.Padding!.Value;
        // Widget's label style is merged with this below.
        TextStyle labelStyle = chipTheme.LabelStyle ?? chipDefaults.LabelStyle!;
        IconThemeData? iconTheme = Widget.IconTheme ?? chipTheme.IconTheme ?? chipDefaults.IconTheme;
        BoxConstraints? avatarBoxConstraints = Widget.AvatarBoxConstraints ?? chipTheme.AvatarBoxConstraints;
        BoxConstraints? deleteIconBoxConstraints =
            Widget.DeleteIconBoxConstraints ?? chipTheme.DeleteIconBoxConstraints;

        TextStyle effectiveLabelStyle = labelStyle.Merge(Widget.LabelStyle);
        Color? resolvedLabelColor = WidgetStateProperty<Color?>.ResolveAs(
            effectiveLabelStyle.Color,
            _statesController.Value);
        TextStyle resolvedLabelStyle = effectiveLabelStyle.CopyWith(color: resolvedLabelColor);
        Widget? avatar = iconTheme is not null && HasAvatar
            ? IconTheme.Merge(data: chipDefaults.IconTheme!.Merge(iconTheme), child: Widget.Avatar!)
            : Widget.Avatar;

        // The chip at text scale 1 starts with 8px on each side and as text scaling
        // gets closer to 2 the label padding is linearly interpolated from 8px to 4px.
        // Once the widget has a text scaling of 2 or higher than the label padding
        // remains 4px.
        double defaultFontSize = effectiveLabelStyle.FontSize ?? 14.0;
        double effectiveTextScale = MediaQuery.TextScalerOf(context).Scale(defaultFontSize) / 14.0;
        EdgeInsetsGeometry defaultLabelPadding = EdgeInsets.Lerp(
            EdgeInsets.Symmetric(horizontal: 8.0),
            EdgeInsets.Symmetric(horizontal: 4.0),
            BoxConstraints.ClampDouble(effectiveTextScale - 1.0, 0.0, 1.0))!.Value;

        EdgeInsetsGeometry labelPadding = Widget.LabelPadding
                                          ?? chipTheme.LabelPadding
                                          ?? chipDefaults.LabelPadding
                                          ?? defaultLabelPadding;

        Widget result = new Material(
            elevation: IsTapping ? pressElevation : elevation,
            shadowColor: Widget.Selected ? selectedShadowColor : shadowColor,
            surfaceTintColor: surfaceTintColor,
            animationDuration: PressedAnimationDuration,
            shape: resolvedShape,
            clipBehavior: Widget.ClipBehavior,
            child: new InkWell(
                onFocusChange: value => _statesController.Update(WidgetState.Focused, value),
                focusNode: Widget.FocusNode,
                autofocus: Widget.Autofocus,
                canRequestFocus: Widget.IsEnabled,
                onTap: CanTap ? HandleTap : null,
                onTapDown: CanTap ? HandleTapDown : null,
                onTapCancel: CanTap ? HandleTapCancel : null,
                onHover: CanTap ? value => _statesController.Update(WidgetState.Hovered, value) : null,
                mouseCursor: Widget.MouseCursor,
                hoverColor: (Widget.Color ?? chipTheme.Color) is null ? null : Colors.Transparent,
                customBorder: resolvedShape,
                child: new AnimatedBuilder(
                    animation: Listenable.Merge(_selectController, _enableController),
                    builder: (_, child) => new Ink(
                        decoration: new ShapeDecoration(
                            Shape: resolvedShape,
                            Color: GetBackgroundColor(theme, chipTheme, chipDefaults)),
                        child: child),
                    child: WrapWithTooltip(
                        tooltip: Widget.Tooltip,
                        enabled: Widget.OnPressed is not null || Widget.OnSelected is not null,
                        child: new ChipRenderWidget(
                            theme: new ChipRenderTheme(
                                label: new DefaultTextStyle(
                                    overflow: TextOverflow.Fade,
                                    textAlign: TextAlign.Start,
                                    maxLines: 1,
                                    softWrap: false,
                                    style: resolvedLabelStyle,
                                    child: Widget.Label),
                                avatar: new AnimatedSwitcher(
                                    duration: DrawerDuration,
                                    switchInCurve: Curves.FastOutSlowIn,
                                    child: avatar),
                                deleteIcon: new AnimatedSwitcher(
                                    duration: DrawerDuration,
                                    switchInCurve: Curves.FastOutSlowIn,
                                    child: BuildDeleteIcon(context, theme, chipTheme, chipDefaults)),
                                brightness: brightness,
                                padding: padding.Resolve(textDirection),
                                visualDensity: Widget.VisualDensity ?? theme.VisualDensity,
                                labelPadding: labelPadding.Resolve(textDirection),
                                showAvatar: HasAvatar,
                                showCheckmark: showCheckmark,
                                checkmarkColor: checkmarkColor,
                                canTapBody: CanTap),
                            value: Widget.Selected,
                            checkmarkAnimation: _checkmarkAnimation,
                            enableAnimation: _enableAnimation,
                            avatarDrawerAnimation: _avatarDrawerAnimation,
                            deleteDrawerAnimation: _deleteDrawerAnimation,
                            isEnabled: Widget.IsEnabled,
                            avatarBorder: Widget.AvatarBorder,
                            avatarBoxConstraints: avatarBoxConstraints,
                            deleteIconBoxConstraints: deleteIconBoxConstraints)))));

        Offset densityAdjustment = (Widget.VisualDensity ?? theme.VisualDensity).BaseSizeAdjustment;
        BoxConstraints constraints = (Widget.MaterialTapTargetSize ?? theme.MaterialTapTargetSize) switch
        {
            MaterialTapTargetSize.Padded => new BoxConstraints(
                MinWidth: WidgetConstants.MinInteractiveDimension + densityAdjustment.Dx,
                MinHeight: WidgetConstants.MinInteractiveDimension + densityAdjustment.Dy),
            _ => BoxConstraints.Unbounded,
        };
        result = new ChipRedirectingHitDetectionWidget(
            constraints: constraints,
            child: new Center(widthFactor: 1.0, heightFactor: 1.0, child: result));
        return new Semantics(
            button: Widget.TapEnabled,
            container: true,
            selected: PlatformDefaults.IsWeb ? null : Widget.Selected,
            @checked: PlatformDefaults.IsWeb ? Widget.Selected : null,
            enabled: Widget.TapEnabled ? CanTap : null,
            child: result);
    }
}

/// <summary>Dart's <c>_IndividualOverrides</c>.</summary>
internal sealed class IndividualOverrides : WidgetStateProperty<Color?>
{
    private readonly IWidgetStateProperty<Color?>? _color;
    private readonly Color? _backgroundColor;
    private readonly Color? _selectedColor;
    private readonly Color? _disabledColor;

    public IndividualOverrides(
        IWidgetStateProperty<Color?>? color,
        Color? backgroundColor,
        Color? selectedColor,
        Color? disabledColor)
    {
        _color = color;
        _backgroundColor = backgroundColor;
        _selectedColor = selectedColor;
        _disabledColor = disabledColor;
    }

    public override Color? Resolve(IReadOnlySet<WidgetState> states)
    {
        if (_color is not null)
        {
            return _color.Resolve(states);
        }

        if (states.Contains(WidgetState.Selected) && states.Contains(WidgetState.Disabled))
        {
            return _selectedColor;
        }

        if (states.Contains(WidgetState.Disabled))
        {
            return _disabledColor;
        }

        return states.Contains(WidgetState.Selected) ? _selectedColor : _backgroundColor;
    }
}
