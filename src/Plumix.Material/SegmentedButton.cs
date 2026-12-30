using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/segmented_button.dart

public class ButtonSegment<T>
{
    public ButtonSegment(
        T value,
        Widget? icon = null,
        Widget? label = null,
        string? tooltip = null,
        bool enabled = true)
    {
        if (icon is null && label is null)
        {
            throw new ArgumentException("A button segment requires an icon or label.");
        }

        Value = value;
        Icon = icon;
        Label = label;
        Tooltip = tooltip;
        Enabled = enabled;
    }

    public T Value { get; }
    public Widget? Icon { get; }
    public Widget? Label { get; }
    public string? Tooltip { get; }
    public bool Enabled { get; }
}

public class SegmentedButton<T> : StatefulWidget
{
    public SegmentedButton(
        IReadOnlyList<ButtonSegment<T>> segments,
        IReadOnlySet<T> selected,
        Action<IReadOnlySet<T>>? onSelectionChanged = null,
        bool multiSelectionEnabled = false,
        bool emptySelectionAllowed = false,
        EdgeInsets? expandedInsets = null,
        ButtonStyle? style = null,
        bool showSelectedIcon = true,
        Widget? selectedIcon = null,
        Axis direction = Axis.Horizontal,
        Key? key = null) : base(key)
    {
        ArgumentNullException.ThrowIfNull(segments);
        ArgumentNullException.ThrowIfNull(selected);
        if (segments.Count == 0)
        {
            throw new ArgumentException("SegmentedButton requires at least one segment.", nameof(segments));
        }
        if (selected.Count == 0 && !emptySelectionAllowed)
        {
            throw new ArgumentException(
                "Selection cannot be empty unless emptySelectionAllowed is true.",
                nameof(selected));
        }
        if (selected.Count > 1 && !multiSelectionEnabled)
        {
            throw new ArgumentException("Multiple selected values require multiSelectionEnabled.", nameof(selected));
        }

        Segments = segments;
        Selected = selected;
        OnSelectionChanged = onSelectionChanged;
        MultiSelectionEnabled = multiSelectionEnabled;
        EmptySelectionAllowed = emptySelectionAllowed;
        ExpandedInsets = expandedInsets;
        Style = style;
        ShowSelectedIcon = showSelectedIcon;
        SelectedIcon = selectedIcon;
        Direction = direction;
    }

    public IReadOnlyList<ButtonSegment<T>> Segments { get; }
    public IReadOnlySet<T> Selected { get; }
    public Action<IReadOnlySet<T>>? OnSelectionChanged { get; }
    public bool MultiSelectionEnabled { get; }
    public bool EmptySelectionAllowed { get; }
    public EdgeInsets? ExpandedInsets { get; }
    public ButtonStyle? Style { get; }
    public bool ShowSelectedIcon { get; }
    public Widget? SelectedIcon { get; }
    public Axis Direction { get; }

    public static ButtonStyle StyleFrom(
        Color? foregroundColor = null,
        Color? backgroundColor = null,
        Color? selectedForegroundColor = null,
        Color? selectedBackgroundColor = null,
        Color? disabledForegroundColor = null,
        Color? disabledBackgroundColor = null,
        Color? shadowColor = null,
        Color? surfaceTintColor = null,
        Color? iconColor = null,
        double? iconSize = null,
        Color? disabledIconColor = null,
        Color? overlayColor = null,
        double? elevation = null,
        TextStyle? textStyle = null,
        EdgeInsetsGeometry? padding = null,
        Size? minimumSize = null,
        Size? fixedSize = null,
        Size? maximumSize = null,
        BorderSide? side = null,
        OutlinedBorder? shape = null,
        MouseCursor? enabledMouseCursor = null,
        MouseCursor? disabledMouseCursor = null,
        VisualDensity? visualDensity = null,
        MaterialTapTargetSize? tapTargetSize = null,
        TimeSpan? animationDuration = null,
        bool? enableFeedback = null,
        AlignmentGeometry? alignment = null,
        InteractiveInkFeatureFactory? splashFactory = null)
    {
        IWidgetStateProperty<Color?>? overlayColorProperty =
            foregroundColor is null && selectedForegroundColor is null && overlayColor is null
                ? null
                : overlayColor is { Value: 0 }
                    ? WidgetStateProperty<Color?>.All(Colors.Transparent)
                    : SegmentedButtonDefaultsM3.ResolveStateColor(
                        foregroundColor,
                        selectedForegroundColor,
                        overlayColor);
        return TextButton.StyleFrom(
            textStyle: textStyle,
            shadowColor: shadowColor,
            surfaceTintColor: surfaceTintColor,
            iconColor: iconColor,
            iconSize: iconSize,
            disabledIconColor: disabledIconColor,
            elevation: elevation,
            padding: padding,
            minimumSize: minimumSize,
            fixedSize: fixedSize,
            maximumSize: maximumSize,
            side: side,
            shape: shape,
            enabledMouseCursor: enabledMouseCursor,
            disabledMouseCursor: disabledMouseCursor,
            visualDensity: visualDensity,
            tapTargetSize: tapTargetSize,
            animationDuration: animationDuration,
            enableFeedback: enableFeedback,
            alignment: alignment,
            splashFactory: splashFactory).CopyWith(
            foregroundColor: DefaultColor(foregroundColor, disabledForegroundColor, selectedForegroundColor),
            backgroundColor: DefaultColor(backgroundColor, disabledBackgroundColor, selectedBackgroundColor),
            overlayColor: overlayColorProperty);
    }

    private static WidgetStateProperty<Color?>? DefaultColor(Color? enabled, Color? disabled, Color? selected)
    {
        if ((selected ?? enabled ?? disabled) is null)
        {
            return null;
        }

        return WidgetStateProperty<Color?>.FromMap(
        [
            new(WidgetState.Disabled, disabled),
            new(WidgetState.Selected, selected),
            new(WidgetStatesConstraint.Any, enabled),
        ]);
    }

    public override State CreateState() => new SegmentedButtonState<T>();
}

public class SegmentedButtonState<T> : State<SegmentedButton<T>>
{
    private static readonly IReadOnlySet<WidgetState> NoStates = new HashSet<WidgetState>();
    private static readonly IReadOnlySet<WidgetState> DisabledState =
        new HashSet<WidgetState> { WidgetState.Disabled };

    private bool _hovering;
    private bool _focused;

    private bool Enabled => Widget.OnSelectionChanged is not null;

    private bool Selected => Widget.Selected.Count > 0;

    private IReadOnlySet<WidgetState> States
    {
        get
        {
            var states = new HashSet<WidgetState>();
            if (!Enabled)
            {
                states.Add(WidgetState.Disabled);
            }

            if (_hovering)
            {
                states.Add(WidgetState.Hovered);
            }

            if (_focused)
            {
                states.Add(WidgetState.Focused);
            }

            if (Selected)
            {
                states.Add(WidgetState.Selected);
            }

            return states;
        }
    }

    /// <summary>Controllers for the <see cref="ButtonSegment{T}"/>s, visible for testing.</summary>
    public OrderedDictionary<ButtonSegment<T>, WidgetStatesController> StatesControllers { get; } = [];

    public override void DidUpdateWidget(SegmentedButton<T> oldWidget)
    {
        base.DidUpdateWidget(oldWidget);
        if (!ReferenceEquals(oldWidget, Widget))
        {
            foreach (ButtonSegment<T> segment in StatesControllers.Keys.ToArray())
            {
                if (!Widget.Segments.Contains(segment))
                {
                    StatesControllers[segment].Dispose();
                    StatesControllers.Remove(segment);
                }
            }
        }
    }

    private void HandleOnPressed(T segmentValue)
    {
        if (!Enabled)
        {
            return;
        }

        bool onlySelectedSegment = Widget.Selected.Count == 1 && Widget.Selected.Contains(segmentValue);
        bool validChange = Widget.EmptySelectionAllowed || !onlySelectedSegment;
        if (validChange)
        {
            bool toggle = Widget.MultiSelectionEnabled || (Widget.EmptySelectionAllowed && onlySelectedSegment);
            HashSet<T> updatedSelection;
            if (toggle)
            {
                updatedSelection = [.. Widget.Selected];
                if (!updatedSelection.Remove(segmentValue))
                {
                    updatedSelection.Add(segmentValue);
                }
            }
            else
            {
                updatedSelection = [segmentValue];
            }

            if (!updatedSelection.SetEquals(Widget.Selected))
            {
                Widget.OnSelectionChanged!(updatedSelection);
            }
        }
    }

    public override Widget Build(BuildContext context)
    {
        SegmentedButtonThemeData theme = SegmentedButtonTheme.Of(context);
        SegmentedButtonThemeData defaults = SegmentedButtonDefaultsM3.Of(context);
        TextDirection textDirection = Directionality.Of(context);
        ButtonStyle?[] styles = [Widget.Style, theme.Style, defaults.Style];
        IReadOnlySet<WidgetState> states = States;

        ButtonStyle segmentStyle = SegmentStyleFor(Widget.Style);
        ButtonStyle segmentThemeStyle = SegmentStyleFor(theme.Style).Merge(SegmentStyleFor(defaults.Style));
        Widget? selectedIcon = Widget.ShowSelectedIcon
            ? Widget.SelectedIcon ?? theme.SelectedIcon ?? defaults.SelectedIcon
            : null;

        OutlinedBorder effectiveBorder =
            Resolve(static style => style.Shape, states, styles) ?? new RoundedRectangleBorder();
        OutlinedBorder resolvedDisabledBorder =
            Resolve(static style => style.Shape, DisabledState, styles) ?? new RoundedRectangleBorder();
        BorderSide effectiveSide = Resolve(static style => style.Side, states, styles) ?? BorderSide.None;
        BorderSide disabledSide = Resolve(static style => style.Side, DisabledState, styles) ?? BorderSide.None;

        OutlinedBorder enabledBorder = effectiveBorder.CopyWith(side: effectiveSide);
        OutlinedBorder disabledBorder = resolvedDisabledBorder.CopyWith(side: disabledSide);
        VisualDensity resolvedVisualDensity = segmentStyle.VisualDensity
            ?? segmentThemeStyle.VisualDensity
            ?? Theme.Of(context).VisualDensity;
        EdgeInsetsGeometry resolvedPadding =
            Resolve(static style => style.Padding, states, styles) ?? EdgeInsets.Zero;
        MaterialTapTargetSize resolvedTapTargetSize = segmentStyle.TapTargetSize
            ?? segmentThemeStyle.TapTargetSize
            ?? Theme.Of(context).MaterialTapTargetSize;
        double fontSize = Resolve(static style => style.TextStyle, states, styles)?.FontSize ?? 20.0;

        List<Widget> buttons =
            [.. Widget.Segments.Select(segment => ButtonFor(context, segment, segmentStyle, selectedIcon))];

        Offset densityAdjustment = resolvedVisualDensity.BaseSizeAdjustment;
        const double textButtonMinHeight = 40.0;

        double adjustButtonMinHeight = textButtonMinHeight + densityAdjustment.Dy;
        double effectiveVerticalPadding = resolvedPadding.Vertical + densityAdjustment.Dy * 2;
        double effectedButtonHeight = Math.Max(fontSize + effectiveVerticalPadding, adjustButtonMinHeight);
        double tapTargetVerticalPadding = resolvedTapTargetSize switch
        {
            MaterialTapTargetSize.ShrinkWrap => 0.0,
            _ => Math.Max(
                0.0,
                WidgetConstants.MinInteractiveDimension + densityAdjustment.Dy - effectedButtonHeight),
        };

        return new Material(
            type: MaterialType.Transparency,
            elevation: Resolve(static style => style.Elevation, states, styles)!.Value,
            shadowColor: Resolve(static style => style.ShadowColor, states, styles),
            surfaceTintColor: Resolve(static style => style.SurfaceTintColor, states, styles),
            child: new TextButtonTheme(
                // SegmentedButton doesn't have a Material 3 Expressive style, so its segments keep the Material 3
                // TextButton defaults even when an ancestor opts text buttons into Material 3 Expressive.
                data: new TextButtonThemeData(segmentThemeStyle, StyleVariant.Material3),
                child: new Padding(
                    Widget.ExpandedInsets ?? EdgeInsets.Zero,
                    child: new SegmentedButtonRenderWidget<T>(
                        tapTargetVerticalPadding: tapTargetVerticalPadding,
                        segments: Widget.Segments,
                        enabledBorder: Enabled ? enabledBorder : disabledBorder,
                        disabledBorder: disabledBorder,
                        direction: Widget.Direction,
                        textDirection: textDirection,
                        isExpanded: Widget.ExpandedInsets is not null,
                        children: buttons))));
    }

    private Widget ButtonFor(
        BuildContext context,
        ButtonSegment<T> segment,
        ButtonStyle segmentStyle,
        Widget? selectedIcon)
    {
        Widget label = segment.Label ?? segment.Icon ?? SizedBox.Shrink();
        bool segmentSelected = Widget.Selected.Contains(segment.Value);
        Widget? icon = segmentSelected && Widget.ShowSelectedIcon
            ? selectedIcon
            : segment.Label is not null
                ? segment.Icon
                : null;
        if (!StatesControllers.TryGetValue(segment, out WidgetStatesController? controller))
        {
            controller = new WidgetStatesController();
            StatesControllers.Add(segment, controller);
        }

        controller.Update(WidgetState.Selected, segmentSelected);

        Widget content = label;
        ButtonStyle effectiveSegmentStyle = segmentStyle;
        if (icon is not null)
        {
            // This logic is needed to get the exact same rendering as using TextButton.Icon.
            // It is duplicated from TextButton and TextButtonWithIconChild.
            bool useMaterial3 = Theme.Of(context).UseMaterial3;
            double defaultFontSize = segmentStyle.TextStyle?.Resolve(NoStates)?.FontSize ?? 14.0;
            double effectiveTextScale = MediaQuery.TextScalerOf(context).Scale(defaultFontSize) / 14.0;
            EdgeInsetsGeometry scaledPadding = ButtonStyleButton.ScaledPadding(
                useMaterial3 ? EdgeInsetsDirectional.FromSTEB(12, 8, 16, 8) : EdgeInsets.All(8),
                EdgeInsets.Symmetric(horizontal: 4),
                EdgeInsets.Symmetric(horizontal: 4),
                effectiveTextScale);
            effectiveSegmentStyle = segmentStyle.CopyWith(
                padding: WidgetStateProperty<EdgeInsetsGeometry?>.All(scaledPadding));
            double scale = CurveFormat.ClampDouble(effectiveTextScale, 1.0, 2.0) - 1.0;
            IconAlignment effectiveIconAlignment = TextButtonTheme.Of(context).Style?.IconAlignment
                ?? segmentStyle.IconAlignment
                ?? IconAlignment.Start;
            content = new Row(
                mainAxisSize: MainAxisSize.Min,
                spacing: CurveFormat.LerpDouble(8, 4, scale),
                children: effectiveIconAlignment == IconAlignment.Start
                    ? [icon, new Flexible(child: label)]
                    : [new Flexible(child: label), icon]);
        }

        Widget button = new TextButton(
            style: effectiveSegmentStyle,
            statesController: controller,
            onHover: hovering => SetState(() => _hovering = hovering),
            onFocusChange: focused => SetState(() => _focused = focused),
            onPressed: Enabled && segment.Enabled ? () => HandleOnPressed(segment.Value) : null,
            child: content);

        Widget buttonWithTooltip = segment.Tooltip is not null
            ? new Tooltip(message: segment.Tooltip, child: button)
            : button;

        return new MergeSemantics(
            child: new Semantics(
                selected: segmentSelected,
                inMutuallyExclusiveGroup: Widget.MultiSelectionEnabled ? null : true,
                child: buttonWithTooltip));
    }

    public override void Dispose()
    {
        foreach (WidgetStatesController controller in StatesControllers.Values)
        {
            controller.Dispose();
        }

        base.Dispose();
    }

    private static ButtonStyle SegmentStyleFor(ButtonStyle? style) => new(
        TextStyle: style?.TextStyle,
        BackgroundColor: style?.BackgroundColor,
        ForegroundColor: style?.ForegroundColor,
        OverlayColor: style?.OverlayColor,
        SurfaceTintColor: style?.SurfaceTintColor,
        Elevation: style?.Elevation,
        Padding: style?.Padding,
        IconColor: style?.IconColor,
        IconSize: style?.IconSize,
        Shape: WidgetStateProperty<OutlinedBorder?>.All(new RoundedRectangleBorder()),
        MouseCursor: style?.MouseCursor,
        VisualDensity: style?.VisualDensity,
        TapTargetSize: style?.TapTargetSize,
        AnimationDuration: style?.AnimationDuration,
        EnableFeedback: style?.EnableFeedback,
        Alignment: style?.Alignment,
        SplashFactory: style?.SplashFactory);

    // Dart's local `resolve`: the first non-null value of the widget, theme and default styles.
    private static TValue? Resolve<TValue>(
        Func<ButtonStyle, IWidgetStateProperty<TValue?>?> getProperty,
        IReadOnlySet<WidgetState> states,
        ButtonStyle?[] styles) where TValue : struct
    {
        foreach (ButtonStyle? style in styles)
        {
            if (style is not null && getProperty(style)?.Resolve(states) is TValue value)
            {
                return value;
            }
        }

        return null;
    }

    private static TValue? Resolve<TValue>(
        Func<ButtonStyle, IWidgetStateProperty<TValue?>?> getProperty,
        IReadOnlySet<WidgetState> states,
        ButtonStyle?[] styles) where TValue : class
    {
        foreach (ButtonStyle? style in styles)
        {
            if (style is not null && getProperty(style)?.Resolve(states) is TValue value)
            {
                return value;
            }
        }

        return null;
    }
}

// Dart parity source: material_ui/lib/src/generated/segmented_button_defaults_m3.g.dart
internal static class SegmentedButtonDefaultsM3
{
    public static SegmentedButtonThemeData Of(BuildContext context)
    {
        ThemeData theme = Theme.Of(context);
        ColorScheme colors = theme.ColorScheme;
        return new SegmentedButtonThemeData(
            Style: new ButtonStyle(
                TextStyle: WidgetStateProperty<TextStyle?>.All(theme.TextTheme.LabelLarge),
                BackgroundColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                    states.Contains(WidgetState.Disabled)
                        ? null
                        : states.Contains(WidgetState.Selected)
                            ? colors.SecondaryContainer
                            : null),
                ForegroundColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                    states.Contains(WidgetState.Disabled)
                        ? colors.OnSurface.WithOpacity(0.38)
                        : states.Contains(WidgetState.Selected)
                            ? colors.OnSecondaryContainer
                            : colors.OnSurface),
                OverlayColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                {
                    Color color = states.Contains(WidgetState.Selected)
                        ? colors.OnSecondaryContainer
                        : colors.OnSurface;
                    if (states.Contains(WidgetState.Pressed))
                    {
                        return color.WithOpacity(0.1);
                    }

                    if (states.Contains(WidgetState.Hovered))
                    {
                        return color.WithOpacity(0.08);
                    }

                    return states.Contains(WidgetState.Focused) ? color.WithOpacity(0.1) : null;
                }),
                SurfaceTintColor: WidgetStateProperty<Color?>.All(Colors.Transparent),
                Elevation: WidgetStateProperty<double?>.All(0.0),
                IconSize: WidgetStateProperty<double?>.All(18.0),
                Side: WidgetStateProperty<BorderSide?>.ResolveWith(states =>
                    new BorderSide(states.Contains(WidgetState.Disabled)
                        ? colors.OnSurface.WithOpacity(0.12)
                        : colors.Outline)),
                Shape: WidgetStateProperty<OutlinedBorder?>.All(new StadiumBorder()),
                MinimumSize: WidgetStateProperty<Size?>.All(Size.FromHeight(40.0))),
            SelectedIcon: new Icon(Icons.Check));
    }

    public static WidgetStateProperty<Color?> ResolveStateColor(
        Color? unselectedColor,
        Color? selectedColor,
        Color? overlayColor)
    {
        Color? selected = overlayColor ?? selectedColor;
        Color? unselected = overlayColor ?? unselectedColor;
        WidgetStatesConstraint selectedState = WidgetState.Selected;
        return WidgetStateProperty<Color?>.FromMap(
        [
            new(selectedState & WidgetState.Pressed, selected?.WithOpacity(0.1)),
            new(selectedState & WidgetState.Hovered, selected?.WithOpacity(0.08)),
            new(selectedState & WidgetState.Focused, selected?.WithOpacity(0.1)),
            new(WidgetState.Pressed, unselected?.WithOpacity(0.1)),
            new(WidgetState.Hovered, unselected?.WithOpacity(0.08)),
            new(WidgetState.Focused, unselected?.WithOpacity(0.1)),
            new(WidgetStatesConstraint.Any, Colors.Transparent),
        ]);
    }
}
