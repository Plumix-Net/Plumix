using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Path = Plumix.UI.Path;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/toggle_buttons.dart

public class ToggleButtons : StatelessWidget
{
    private const double DefaultBorderWidth = 1.0;

    public ToggleButtons(
        IReadOnlyList<Widget> children,
        IReadOnlyList<bool> isSelected,
        Action<int>? onPressed = null,
        MouseCursor? mouseCursor = null,
        MaterialTapTargetSize? tapTargetSize = null,
        TextStyle? textStyle = null,
        BoxConstraints? constraints = null,
        Color? color = null,
        Color? selectedColor = null,
        Color? disabledColor = null,
        Color? fillColor = null,
        Color? focusColor = null,
        Color? highlightColor = null,
        Color? hoverColor = null,
        Color? splashColor = null,
        IReadOnlyList<FocusNode>? focusNodes = null,
        bool renderBorder = true,
        Color? borderColor = null,
        Color? selectedBorderColor = null,
        Color? disabledBorderColor = null,
        BorderRadius? borderRadius = null,
        double? borderWidth = null,
        Axis direction = Axis.Horizontal,
        VerticalDirection verticalDirection = VerticalDirection.Down,
        Key? key = null) : base(key)
    {
        ArgumentNullException.ThrowIfNull(children);
        ArgumentNullException.ThrowIfNull(isSelected);
        DebugAssertions.Assert(
            children.Count == isSelected.Count,
            "children.length == isSelected.length: "
            + $"there are {children.Count} children and {isSelected.Count} selection flags.");

        Children = children;
        IsSelected = isSelected;
        OnPressed = onPressed;
        MouseCursor = mouseCursor;
        TapTargetSize = tapTargetSize;
        TextStyle = textStyle;
        Constraints = constraints;
        Color = color;
        SelectedColor = selectedColor;
        DisabledColor = disabledColor;
        FillColor = fillColor;
        FocusColor = focusColor;
        HighlightColor = highlightColor;
        HoverColor = hoverColor;
        SplashColor = splashColor;
        FocusNodes = focusNodes;
        RenderBorder = renderBorder;
        BorderColor = borderColor;
        SelectedBorderColor = selectedBorderColor;
        DisabledBorderColor = disabledBorderColor;
        BorderRadius = borderRadius;
        BorderWidth = borderWidth;
        Direction = direction;
        VerticalDirection = verticalDirection;
    }

    public IReadOnlyList<Widget> Children { get; }
    public IReadOnlyList<bool> IsSelected { get; }
    public Action<int>? OnPressed { get; }
    public MouseCursor? MouseCursor { get; }
    public MaterialTapTargetSize? TapTargetSize { get; }
    public TextStyle? TextStyle { get; }
    public BoxConstraints? Constraints { get; }
    public Color? Color { get; }
    public Color? SelectedColor { get; }
    public Color? DisabledColor { get; }
    public Color? FillColor { get; }
    public Color? FocusColor { get; }
    public Color? HighlightColor { get; }
    public Color? HoverColor { get; }
    public Color? SplashColor { get; }
    public IReadOnlyList<FocusNode>? FocusNodes { get; }
    public bool RenderBorder { get; }
    public Color? BorderColor { get; }
    public Color? SelectedBorderColor { get; }
    public Color? DisabledBorderColor { get; }
    public BorderRadius? BorderRadius { get; }
    public double? BorderWidth { get; }
    public Axis Direction { get; }
    public VerticalDirection VerticalDirection { get; }

    // Determines if this is the first child that is being laid out by the render object, _not_ the order of the
    // children in its list.
    private bool IsFirstButton(int index, int length, TextDirection textDirection) => Direction switch
    {
        Axis.Horizontal => textDirection == TextDirection.Rtl ? index == length - 1 : index == 0,
        _ => VerticalDirection == VerticalDirection.Up ? index == length - 1 : index == 0,
    };

    // Determines if this is the last child that is being laid out by the render object, _not_ the order of the
    // children in its list.
    private bool IsLastButton(int index, int length, TextDirection textDirection) => Direction switch
    {
        Axis.Horizontal => textDirection == TextDirection.Rtl ? index == 0 : index == length - 1,
        _ => VerticalDirection == VerticalDirection.Up ? index == 0 : index == length - 1,
    };

    private BorderRadius GetEdgeBorderRadius(
        int index,
        int length,
        TextDirection textDirection,
        ToggleButtonsThemeData toggleButtonsTheme)
    {
        BorderRadius resultingBorderRadius =
            BorderRadius ?? toggleButtonsTheme.BorderRadius ?? Plumix.Rendering.BorderRadius.Zero;
        return PickOuterCorners(resultingBorderRadius, index, length, textDirection);
    }

    private BorderRadius GetClipBorderRadius(
        int index,
        int length,
        TextDirection textDirection,
        ToggleButtonsThemeData toggleButtonsTheme)
    {
        BorderRadius resultingBorderRadius =
            BorderRadius ?? toggleButtonsTheme.BorderRadius ?? Plumix.Rendering.BorderRadius.Zero;
        double resultingBorderWidth = BorderWidth ?? toggleButtonsTheme.BorderWidth ?? DefaultBorderWidth;
        Radius inset = Radius.Circular(resultingBorderWidth / 2.0);
        return PickOuterCorners(
            Plumix.Rendering.BorderRadius.Only(
                topLeft: resultingBorderRadius.TopLeftRadius - inset,
                topRight: resultingBorderRadius.TopRightRadius - inset,
                bottomRight: resultingBorderRadius.BottomRightRadius - inset,
                bottomLeft: resultingBorderRadius.BottomLeftRadius - inset),
            index,
            length,
            textDirection);
    }

    // The branches Dart repeats in `_getEdgeBorderRadius` and `_getClipBorderRadius`: only the corners at the ends
    // of the whole group are rounded.
    private BorderRadius PickOuterCorners(BorderRadius radius, int index, int length, TextDirection textDirection)
    {
        if (length == 1)
        {
            return radius;
        }

        bool isFirst = IsFirstButton(index, length, textDirection);
        bool isLast = IsLastButton(index, length, textDirection);
        return (Direction, isFirst, isLast) switch
        {
            (Axis.Horizontal, true, _) => Corners(topLeft: radius.TopLeftRadius, bottomLeft: radius.BottomLeftRadius),
            (Axis.Horizontal, _, true) =>
                Corners(topRight: radius.TopRightRadius, bottomRight: radius.BottomRightRadius),
            (Axis.Vertical, true, _) => Corners(topLeft: radius.TopLeftRadius, topRight: radius.TopRightRadius),
            (Axis.Vertical, _, true) =>
                Corners(bottomLeft: radius.BottomLeftRadius, bottomRight: radius.BottomRightRadius),
            _ => Plumix.Rendering.BorderRadius.Zero,
        };

        static BorderRadius Corners(
            Radius topLeft = default,
            Radius topRight = default,
            Radius bottomRight = default,
            Radius bottomLeft = default) => new(topLeft, topRight, bottomRight, bottomLeft);
    }

    // The leading border color is that of the selected button when this button or its neighbour is selected.
    private BorderSide GetLeadingBorderSide(int index, ThemeData theme, ToggleButtonsThemeData toggleButtonsTheme) =>
        ResolveBorderSide(
            IsSelected[index] || (index != 0 && IsSelected[index - 1]),
            theme,
            toggleButtonsTheme);

    private BorderSide GetBorderSide(int index, ThemeData theme, ToggleButtonsThemeData toggleButtonsTheme) =>
        ResolveBorderSide(IsSelected[index], theme, toggleButtonsTheme);

    private BorderSide GetTrailingBorderSide(int index, ThemeData theme, ToggleButtonsThemeData toggleButtonsTheme) =>
        index != Children.Count - 1
            ? BorderSide.None
            : ResolveBorderSide(IsSelected[index], theme, toggleButtonsTheme);

    // The color branches Dart repeats in the three border side getters.
    private BorderSide ResolveBorderSide(bool selected, ThemeData theme, ToggleButtonsThemeData toggleButtonsTheme)
    {
        if (!RenderBorder)
        {
            return BorderSide.None;
        }

        double resultingBorderWidth = BorderWidth ?? toggleButtonsTheme.BorderWidth ?? DefaultBorderWidth;
        Color? color = (OnPressed, selected) switch
        {
            (null, _) => DisabledBorderColor ?? toggleButtonsTheme.DisabledBorderColor,
            (_, true) => SelectedBorderColor ?? toggleButtonsTheme.SelectedBorderColor,
            _ => BorderColor ?? toggleButtonsTheme.BorderColor,
        };
        return new BorderSide(
            color: color ?? theme.ColorScheme.OnSurface.WithOpacity(0.12),
            width: resultingBorderWidth);
    }

    public override Widget Build(BuildContext context)
    {
        DebugAssertions.Assert(
            FocusNodes is null || FocusNodes.Count == Children.Count,
            "focusNodes.length must match children.length.\n"
            + $"There are {FocusNodes?.Count} focus nodes, while there are {Children.Count} children.");
        ThemeData theme = Theme.Of(context);
        ToggleButtonsThemeData toggleButtonsTheme = ToggleButtonsTheme.Of(context);
        TextDirection textDirection = Directionality.Of(context);

        List<Widget> buttons =
        [
            .. Enumerable.Range(0, Children.Count)
                .Select(index => BuildButton(index, theme, toggleButtonsTheme, textDirection)),
        ];

        if (Direction == Axis.Vertical)
        {
            return new IntrinsicWidth(
                child: new Column(
                    mainAxisSize: MainAxisSize.Min,
                    crossAxisAlignment: CrossAxisAlignment.Stretch,
                    verticalDirection: VerticalDirection,
                    children: buttons));
        }

        return new IntrinsicHeight(
            child: new Row(
                mainAxisSize: MainAxisSize.Min,
                crossAxisAlignment: CrossAxisAlignment.Stretch,
                children: buttons));
    }

    // Dart's `List<Widget>.generate` callback.
    private Widget BuildButton(
        int index,
        ThemeData theme,
        ToggleButtonsThemeData toggleButtonsTheme,
        TextDirection textDirection)
    {
        BorderRadius edgeBorderRadius = GetEdgeBorderRadius(index, Children.Count, textDirection, toggleButtonsTheme);
        BorderRadius clipBorderRadius = GetClipBorderRadius(index, Children.Count, textDirection, toggleButtonsTheme);

        BorderSide leadingBorderSide = GetLeadingBorderSide(index, theme, toggleButtonsTheme);
        BorderSide borderSide = GetBorderSide(index, theme, toggleButtonsTheme);
        BorderSide trailingBorderSide = GetTrailingBorderSide(index, theme, toggleButtonsTheme);

        var states = new HashSet<WidgetState>();
        if (IsSelected[index] && OnPressed is not null)
        {
            states.Add(WidgetState.Selected);
        }

        if (OnPressed is null)
        {
            states.Add(WidgetState.Disabled);
        }

        Color effectiveFillColor =
            new ResolveFillColor(FillColor ?? toggleButtonsTheme.FillColor).Resolve(states)
            ?? new DefaultFillColor(theme.ColorScheme).Resolve(states);
        Color currentColor = (OnPressed, IsSelected[index]) switch
        {
            (null, _) => DisabledColor
                         ?? toggleButtonsTheme.DisabledColor
                         ?? theme.ColorScheme.OnSurface.WithOpacity(0.38),
            (_, true) => SelectedColor ?? toggleButtonsTheme.SelectedColor ?? theme.ColorScheme.Primary,
            _ => Color ?? toggleButtonsTheme.Color ?? theme.ColorScheme.OnSurface.WithOpacity(0.87),
        };
        TextStyle currentTextStyle = TextStyle ?? toggleButtonsTheme.TextStyle ?? theme.TextTheme.BodyMedium;
        BoxConstraints? currentConstraints = Constraints ?? toggleButtonsTheme.Constraints;
        Size minimumSize = currentConstraints?.Smallest ?? Size.Square(WidgetConstants.MinInteractiveDimension);
        Size? maximumSize = currentConstraints?.Biggest;
        Size minPaddingSize = (TapTargetSize ?? theme.MaterialTapTargetSize, Direction) switch
        {
            (MaterialTapTargetSize.ShrinkWrap, _) => Size.Zero,
            (_, Axis.Horizontal) => new Size(0.0, WidgetConstants.MinInteractiveDimension),
            _ => new Size(WidgetConstants.MinInteractiveDimension, 0.0),
        };

        Widget button = new SelectToggleButton(
            leadingBorderSide: leadingBorderSide,
            borderSide: borderSide,
            trailingBorderSide: trailingBorderSide,
            borderRadius: edgeBorderRadius,
            isFirstButton: index == 0,
            isLastButton: index == Children.Count - 1,
            direction: Direction,
            verticalDirection: VerticalDirection,
            child: new ClipRRect(
                borderRadius: clipBorderRadius,
                child: new TextButton(
                    focusNode: FocusNodes?[index],
                    style: new ButtonStyle(
                        BackgroundColor: WidgetStateProperty<Color?>.All(effectiveFillColor),
                        ForegroundColor: WidgetStateProperty<Color?>.All(currentColor),
                        IconSize: WidgetStateProperty<double?>.All(24.0),
                        IconColor: WidgetStateProperty<Color?>.All(currentColor),
                        OverlayColor: new ToggleButtonDefaultOverlay(
                            selected: OnPressed is not null && IsSelected[index],
                            unselected: OnPressed is not null && !IsSelected[index],
                            colorScheme: theme.ColorScheme,
                            disabledColor: DisabledColor ?? toggleButtonsTheme.DisabledColor,
                            focusColor: FocusColor ?? toggleButtonsTheme.FocusColor,
                            highlightColor: HighlightColor ?? toggleButtonsTheme.HighlightColor,
                            hoverColor: HoverColor ?? toggleButtonsTheme.HoverColor,
                            splashColor: SplashColor ?? toggleButtonsTheme.SplashColor),
                        Elevation: WidgetStateProperty<double?>.All(0),
                        TextStyle: WidgetStateProperty<TextStyle?>.All(
                            currentTextStyle.CopyWith(color: currentColor)),
                        Padding: WidgetStateProperty<EdgeInsetsGeometry?>.All(EdgeInsets.Zero),
                        MinimumSize: WidgetStateProperty<Size?>.All(minimumSize),
                        MaximumSize: WidgetStateProperty<Size?>.All(maximumSize),
                        Shape: WidgetStateProperty<OutlinedBorder?>.All(new RoundedRectangleBorder()),
                        MouseCursor: WidgetStateProperty<MouseCursor?>.All(MouseCursor),
                        VisualDensity: VisualDensity.Standard,
                        TapTargetSize: MaterialTapTargetSize.ShrinkWrap,
                        AnimationDuration: ButtonStyleState.ThemeChangeDuration,
                        EnableFeedback: true,
                        Alignment: Alignment.Center,
                        SplashFactory: InkRipple.SplashFactory),
                    onPressed: OnPressed is { } onPressed ? () => onPressed(index) : null,
                    child: Children[index])));

        if (currentConstraints is not null)
        {
            button = new Center(child: button);
        }

        return new MergeSemantics(
            child: new Semantics(
                container: true,
                @checked: IsSelected[index],
                enabled: OnPressed is not null,
                child: new ToggleButtonInputPadding(
                    minSize: minPaddingSize,
                    direction: Direction,
                    child: button)));
    }

    /// <inheritdoc />
    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        object nullValue = DiagnosticsDefaults.NullValue;
        properties.Add(new FlagProperty(
            "disabled",
            value: OnPressed is null,
            ifTrue: "Buttons are disabled",
            ifFalse: "Buttons are enabled"));
        TextStyle?.DebugFillProperties(properties, prefix: "textStyle.");
        properties.Add(new ColorProperty("color", Color, defaultValue: nullValue));
        properties.Add(new ColorProperty("selectedColor", SelectedColor, defaultValue: nullValue));
        properties.Add(new ColorProperty("disabledColor", DisabledColor, defaultValue: nullValue));
        properties.Add(new ColorProperty("fillColor", FillColor, defaultValue: nullValue));
        properties.Add(new ColorProperty("focusColor", FocusColor, defaultValue: nullValue));
        properties.Add(new ColorProperty("highlightColor", HighlightColor, defaultValue: nullValue));
        properties.Add(new ColorProperty("hoverColor", HoverColor, defaultValue: nullValue));
        properties.Add(new ColorProperty("splashColor", SplashColor, defaultValue: nullValue));
        properties.Add(new ColorProperty("borderColor", BorderColor, defaultValue: nullValue));
        properties.Add(new ColorProperty("selectedBorderColor", SelectedBorderColor, defaultValue: nullValue));
        properties.Add(new ColorProperty("disabledBorderColor", DisabledBorderColor, defaultValue: nullValue));
        properties.Add(new DiagnosticsProperty<BorderRadius?>("borderRadius", BorderRadius, defaultValue: nullValue));
        properties.Add(new DoubleProperty("borderWidth", BorderWidth, defaultValue: nullValue));
        properties.Add(new DiagnosticsProperty<Axis>("direction", Direction, defaultValue: Axis.Horizontal));
        properties.Add(new DiagnosticsProperty<VerticalDirection>(
            "verticalDirection",
            VerticalDirection,
            defaultValue: VerticalDirection.Down));
    }
}

/// <summary>Dart's private <c>_ResolveFillColor</c>.</summary>
internal sealed class ResolveFillColor(Color? primary) : WidgetStateProperty<Color?>
{
    public override Color? Resolve(IReadOnlySet<WidgetState> states)
    {
        if (primary is IWidgetStateProperty<Color>)
        {
            return ResolveAs(primary, states);
        }

        return states.Contains(WidgetState.Selected) ? primary : null;
    }
}

/// <summary>Dart's private <c>_DefaultFillColor</c>.</summary>
internal sealed class DefaultFillColor(ColorScheme colorScheme) : WidgetStateProperty<Color>
{
    public override Color Resolve(IReadOnlySet<WidgetState> states) => states.Contains(WidgetState.Selected)
        ? colorScheme.Primary.WithOpacity(0.12)
        : colorScheme.Surface.WithOpacity(0.0);
}

/// <summary>Dart's private <c>_ToggleButtonDefaultOverlay</c>.</summary>
internal sealed class ToggleButtonDefaultOverlay(
    bool selected,
    bool unselected,
    ColorScheme? colorScheme = null,
    Color? focusColor = null,
    Color? highlightColor = null,
    Color? hoverColor = null,
    Color? splashColor = null,
    Color? disabledColor = null) : WidgetStateProperty<Color?>
{
    public Color? DisabledColor { get; } = disabledColor;

    public override Color? Resolve(IReadOnlySet<WidgetState> states)
    {
        if (selected)
        {
            if (states.Contains(WidgetState.Pressed))
            {
                return splashColor ?? colorScheme?.Primary.WithOpacity(0.16);
            }

            if (states.Contains(WidgetState.Hovered))
            {
                return hoverColor ?? colorScheme?.Primary.WithOpacity(0.04);
            }

            if (states.Contains(WidgetState.Focused))
            {
                return focusColor ?? colorScheme?.Primary.WithOpacity(0.12);
            }
        }
        else if (unselected)
        {
            if (states.Contains(WidgetState.Pressed))
            {
                return splashColor ?? highlightColor ?? colorScheme?.OnSurface.WithOpacity(0.16);
            }

            if (states.Contains(WidgetState.Hovered))
            {
                return hoverColor ?? colorScheme?.OnSurface.WithOpacity(0.04);
            }

            if (states.Contains(WidgetState.Focused))
            {
                return focusColor ?? colorScheme?.OnSurface.WithOpacity(0.12);
            }
        }

        return null;
    }

    public override string ToString() =>
        $$"""
        {
          selected:
            hovered: {{hoverColor}}, otherwise: {{colorScheme?.Primary.WithOpacity(0.04)}},
            focused: {{focusColor}}, otherwise: {{colorScheme?.Primary.WithOpacity(0.12)}},
            pressed: {{splashColor}}, otherwise: {{colorScheme?.Primary.WithOpacity(0.16)}},
          unselected:
            hovered: {{hoverColor}}, otherwise: {{colorScheme?.OnSurface.WithOpacity(0.04)}},
            focused: {{focusColor}}, otherwise: {{colorScheme?.OnSurface.WithOpacity(0.12)}},
            pressed: {{splashColor}}, otherwise: {{colorScheme?.OnSurface.WithOpacity(0.16)}},
          otherwise: null,
        }
        """;
}

/// <summary>Dart's private <c>_SelectToggleButton</c>: paints the borders around a toggle button.</summary>
internal sealed class SelectToggleButton : SingleChildRenderObjectWidget
{
    public SelectToggleButton(
        BorderSide leadingBorderSide,
        BorderSide borderSide,
        BorderSide trailingBorderSide,
        BorderRadius borderRadius,
        bool isFirstButton,
        bool isLastButton,
        Axis direction,
        VerticalDirection verticalDirection,
        Widget child) : base(child)
    {
        LeadingBorderSide = leadingBorderSide;
        BorderSide = borderSide;
        TrailingBorderSide = trailingBorderSide;
        BorderRadius = borderRadius;
        IsFirstButton = isFirstButton;
        IsLastButton = isLastButton;
        Direction = direction;
        VerticalDirection = verticalDirection;
    }

    public BorderSide LeadingBorderSide { get; }
    public BorderSide BorderSide { get; }
    public BorderSide TrailingBorderSide { get; }
    public BorderRadius BorderRadius { get; }
    public bool IsFirstButton { get; }
    public bool IsLastButton { get; }
    public Axis Direction { get; }
    public VerticalDirection VerticalDirection { get; }

    public override RenderObject CreateRenderObject(BuildContext context)
    {
        return new SelectToggleButtonRenderObject(
            leadingBorderSide: LeadingBorderSide,
            borderSide: BorderSide,
            trailingBorderSide: TrailingBorderSide,
            borderRadius: BorderRadius,
            isFirstButton: IsFirstButton,
            isLastButton: IsLastButton,
            direction: Direction,
            verticalDirection: VerticalDirection,
            textDirection: Directionality.Of(context));
    }

    public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
    {
        var button = (SelectToggleButtonRenderObject)renderObject;
        button.LeadingBorderSide = LeadingBorderSide;
        button.BorderSide = BorderSide;
        button.TrailingBorderSide = TrailingBorderSide;
        button.BorderRadius = BorderRadius;
        button.IsFirstButton = IsFirstButton;
        button.IsLastButton = IsLastButton;
        button.Direction = Direction;
        button.VerticalDirection = VerticalDirection;
        button.TextDirection = Directionality.Of(context);
    }
}

/// <summary>Dart's private <c>_SelectToggleButtonRenderObject</c>.</summary>
internal sealed class SelectToggleButtonRenderObject : RenderShiftedBox
{
    private BorderSide _leadingBorderSide;
    private BorderSide _borderSide;
    private BorderSide _trailingBorderSide;
    private BorderRadius _borderRadius;
    private bool _isFirstButton;
    private bool _isLastButton;
    private Axis _direction;
    private VerticalDirection _verticalDirection;
    private TextDirection _textDirection;

    public SelectToggleButtonRenderObject(
        BorderSide leadingBorderSide,
        BorderSide borderSide,
        BorderSide trailingBorderSide,
        BorderRadius borderRadius,
        bool isFirstButton,
        bool isLastButton,
        Axis direction,
        VerticalDirection verticalDirection,
        TextDirection textDirection) : base(null)
    {
        _leadingBorderSide = leadingBorderSide;
        _borderSide = borderSide;
        _trailingBorderSide = trailingBorderSide;
        _borderRadius = borderRadius;
        _isFirstButton = isFirstButton;
        _isLastButton = isLastButton;
        _direction = direction;
        _verticalDirection = verticalDirection;
        _textDirection = textDirection;
    }

    public BorderSide LeadingBorderSide
    {
        get => _leadingBorderSide;
        set => SetLayoutProperty(ref _leadingBorderSide, value);
    }

    public BorderSide BorderSide
    {
        get => _borderSide;
        set => SetLayoutProperty(ref _borderSide, value);
    }

    public BorderSide TrailingBorderSide
    {
        get => _trailingBorderSide;
        set => SetLayoutProperty(ref _trailingBorderSide, value);
    }

    public BorderRadius BorderRadius
    {
        get => _borderRadius;
        set => SetLayoutProperty(ref _borderRadius, value);
    }

    public bool IsFirstButton
    {
        get => _isFirstButton;
        set => SetLayoutProperty(ref _isFirstButton, value);
    }

    public bool IsLastButton
    {
        get => _isLastButton;
        set => SetLayoutProperty(ref _isLastButton, value);
    }

    public Axis Direction
    {
        get => _direction;
        set => SetLayoutProperty(ref _direction, value);
    }

    public VerticalDirection VerticalDirection
    {
        get => _verticalDirection;
        set => SetLayoutProperty(ref _verticalDirection, value);
    }

    public TextDirection TextDirection
    {
        get => _textDirection;
        set => SetLayoutProperty(ref _textDirection, value);
    }

    private static double MaxHeight(RenderBox? box, double width) => box?.GetMaxIntrinsicHeight(width) ?? 0.0;

    private static double MinHeight(RenderBox? box, double width) => box?.GetMinIntrinsicHeight(width) ?? 0.0;

    private static double MinWidth(RenderBox? box, double height) => box?.GetMinIntrinsicWidth(height) ?? 0.0;

    private static double MaxWidth(RenderBox? box, double height) => box?.GetMaxIntrinsicWidth(height) ?? 0.0;

    protected override double? ComputeDistanceToActualBaseline(TextBaseline baseline)
    {
        // The baseline of this widget is the baseline of its child.
        var childOffset = new BaselineOffset(Child?.GetDistanceToActualBaseline(baseline));
        return (childOffset + BaselineShift).Offset;
    }

    private double BaselineShift => Direction switch
    {
        Axis.Horizontal => BorderSide.Width,
        _ => VerticalDirection == VerticalDirection.Down ? LeadingBorderSide.Width : TrailingBorderSide.Width,
    };

    protected override double ComputeMaxIntrinsicHeight(double width) => Direction == Axis.Horizontal
        ? BorderSide.Width * 2.0 + MaxHeight(Child, width)
        : LeadingBorderSide.Width + MaxHeight(Child, width) + TrailingBorderSide.Width;

    protected override double ComputeMinIntrinsicHeight(double width) => Direction == Axis.Horizontal
        ? BorderSide.Width * 2.0 + MinHeight(Child, width)
        : LeadingBorderSide.Width + MaxHeight(Child, width) + TrailingBorderSide.Width;

    protected override double ComputeMaxIntrinsicWidth(double height) => Direction == Axis.Horizontal
        ? LeadingBorderSide.Width + MaxWidth(Child, height) + TrailingBorderSide.Width
        : BorderSide.Width * 2.0 + MaxWidth(Child, height);

    protected override double ComputeMinIntrinsicWidth(double height) => Direction == Axis.Horizontal
        ? LeadingBorderSide.Width + MinWidth(Child, height) + TrailingBorderSide.Width
        : BorderSide.Width * 2.0 + MinWidth(Child, height);

    protected override Size ComputeDryLayout(BoxConstraints constraints) =>
        ComputeSize(constraints, ChildLayoutHelper.DryLayoutChild);

    private EdgeInsetsDirectional ChildPadding
    {
        get
        {
            DebugAssertions.Assert(Child is not null);
            return Direction switch
            {
                Axis.Horizontal => EdgeInsetsDirectional.Only(
                    start: LeadingBorderSide.Width,
                    end: TrailingBorderSide.Width,
                    top: BorderSide.Width,
                    bottom: BorderSide.Width),
                _ => EdgeInsetsDirectional.Only(
                    start: BorderSide.Width,
                    end: BorderSide.Width,
                    top: LeadingBorderSide.Width,
                    bottom: TrailingBorderSide.Width),
            };
        }
    }

    protected override double? ComputeDryBaseline(BoxConstraints constraints, TextBaseline baseline) =>
        Child?.GetDryBaseline(constraints.Deflate(ChildPadding), baseline) is { } childBaseline
            ? childBaseline + BaselineShift
            : null;

    protected override void PerformLayout()
    {
        Size = ComputeSize(Constraints, ChildLayoutHelper.LayoutChild);
        if (Child is null)
        {
            return;
        }

        var childParentData = (BoxParentData)Child.parentData!;
        childParentData.offset = Direction == Axis.Horizontal
            ? TextDirection switch
            {
                TextDirection.Ltr => new Offset(LeadingBorderSide.Width, BorderSide.Width),
                _ => new Offset(TrailingBorderSide.Width, BorderSide.Width),
            }
            : VerticalDirection switch
            {
                VerticalDirection.Down => new Offset(BorderSide.Width, LeadingBorderSide.Width),
                _ => new Offset(BorderSide.Width, TrailingBorderSide.Width),
            };
    }

    private Size ComputeSize(BoxConstraints constraints, ChildLayouter layoutChild)
    {
        if (Child is not { } child)
        {
            var horizontalSize = new Size(
                LeadingBorderSide.Width + TrailingBorderSide.Width,
                BorderSide.Width * 2.0);
            return constraints.Constrain(Direction == Axis.Horizontal ? horizontalSize : horizontalSize.Flipped);
        }

        EdgeInsets childPadding = ChildPadding.Resolve(TextDirection);
        BoxConstraints innerConstraints = constraints.Deflate(childPadding);
        return constraints.Constrain(childPadding.InflateSize(layoutChild(child, innerConstraints)));
    }

    public override void Paint(PaintingContext context, Offset offset)
    {
        base.Paint(context, offset);
        Canvas canvas = context.Canvas;
        Offset bottomRight = Size.BottomRight(offset);
        Rect outer = Rect.FromLTRB(offset.Dx, offset.Dy, bottomRight.Dx, bottomRight.Dy);
        Rect center = outer.Deflate(BorderSide.Width / 2.0);
        const double sweepAngle = Math.PI / 2.0;
        RRect rrect = RRect.FromRectAndCorners(
            center,
            BorderRadius.Only(
                // Only have rounded corners if both radii of a corner are non-zero.
                topLeft: SquareIfFlat(BorderRadius.TopLeftRadius),
                topRight: SquareIfFlat(BorderRadius.TopRightRadius),
                bottomLeft: SquareIfFlat(BorderRadius.BottomLeftRadius),
                bottomRight: SquareIfFlat(BorderRadius.BottomRightRadius))).ScaleRadii();

        Rect tlCorner = Rect.FromLTWH(rrect.Left, rrect.Top, rrect.TlRadiusX * 2.0, rrect.TlRadiusY * 2.0);
        Rect blCorner = Rect.FromLTWH(
            rrect.Left,
            rrect.Bottom - (rrect.BlRadiusY * 2.0),
            rrect.BlRadiusX * 2.0,
            rrect.BlRadiusY * 2.0);
        Rect trCorner = Rect.FromLTWH(
            rrect.Right - (rrect.TrRadiusX * 2),
            rrect.Top,
            rrect.TrRadiusX * 2,
            rrect.TrRadiusY * 2);
        Rect brCorner = Rect.FromLTWH(
            rrect.Right - (rrect.BrRadiusX * 2),
            rrect.Bottom - (rrect.BrRadiusY * 2),
            rrect.BrRadiusX * 2,
            rrect.BrRadiusY * 2);

        Paint leadingPaint = LeadingBorderSide.ToPaint();

        // Only one button.
        if (IsFirstButton && IsLastButton)
        {
            var leadingPath = new Path();
            double startX = rrect.BrRadiusX == 0.0 ? outer.Right : rrect.Right - rrect.BrRadiusX;
            leadingPath.MoveTo(startX, rrect.Bottom);
            leadingPath.LineTo(rrect.Left + rrect.BlRadiusX, rrect.Bottom);
            leadingPath.AddArc(blCorner, Math.PI / 2.0, sweepAngle);
            leadingPath.LineTo(rrect.Left, rrect.Top + rrect.TlRadiusY);
            leadingPath.AddArc(tlCorner, Math.PI, sweepAngle);
            leadingPath.LineTo(rrect.Right - rrect.TrRadiusX, rrect.Top);
            leadingPath.AddArc(trCorner, Math.PI * 3.0 / 2.0, sweepAngle);
            leadingPath.LineTo(rrect.Right, rrect.Bottom - rrect.BrRadiusY);
            leadingPath.AddArc(brCorner, 0, sweepAngle);
            canvas.DrawPath(leadingPath, leadingPaint);
            return;
        }

        if (Direction == Axis.Horizontal)
        {
            switch (TextDirection)
            {
                case TextDirection.Ltr:
                    if (IsLastButton)
                    {
                        var leftPath = new Path();
                        leftPath.MoveTo(rrect.Left, rrect.Bottom + LeadingBorderSide.Width / 2);
                        leftPath.LineTo(rrect.Left, rrect.Top - LeadingBorderSide.Width / 2);
                        canvas.DrawPath(leftPath, leadingPaint);

                        Paint endingPaint = TrailingBorderSide.ToPaint();
                        var endingPath = new Path();
                        endingPath.MoveTo(rrect.Left + BorderSide.Width / 2.0, rrect.Top);
                        endingPath.LineTo(rrect.Right - rrect.TrRadiusX, rrect.Top);
                        endingPath.AddArc(trCorner, Math.PI * 3.0 / 2.0, sweepAngle);
                        endingPath.LineTo(rrect.Right, rrect.Bottom - rrect.BrRadiusY);
                        endingPath.AddArc(brCorner, 0, sweepAngle);
                        endingPath.LineTo(rrect.Left + BorderSide.Width / 2.0, rrect.Bottom);
                        canvas.DrawPath(endingPath, endingPaint);
                    }
                    else if (IsFirstButton)
                    {
                        var leadingPath = new Path();
                        leadingPath.MoveTo(outer.Right, rrect.Bottom);
                        leadingPath.LineTo(rrect.Left + rrect.BlRadiusX, rrect.Bottom);
                        leadingPath.AddArc(blCorner, Math.PI / 2.0, sweepAngle);
                        leadingPath.LineTo(rrect.Left, rrect.Top + rrect.TlRadiusY);
                        leadingPath.AddArc(tlCorner, Math.PI, sweepAngle);
                        leadingPath.LineTo(outer.Right, rrect.Top);
                        canvas.DrawPath(leadingPath, leadingPaint);
                    }
                    else
                    {
                        var leadingPath = new Path();
                        leadingPath.MoveTo(rrect.Left, rrect.Bottom + LeadingBorderSide.Width / 2);
                        leadingPath.LineTo(rrect.Left, rrect.Top - LeadingBorderSide.Width / 2);
                        canvas.DrawPath(leadingPath, leadingPaint);

                        Paint horizontalPaint = BorderSide.ToPaint();
                        var horizontalPaths = new Path();
                        horizontalPaths.MoveTo(rrect.Left + BorderSide.Width / 2.0, rrect.Top);
                        horizontalPaths.LineTo(outer.Right - rrect.TrRadiusX, rrect.Top);
                        horizontalPaths.MoveTo(rrect.Left + BorderSide.Width / 2.0 + rrect.TlRadiusX, rrect.Bottom);
                        horizontalPaths.LineTo(outer.Right - rrect.TrRadiusX, rrect.Bottom);
                        canvas.DrawPath(horizontalPaths, horizontalPaint);
                    }

                    break;
                case TextDirection.Rtl:
                    if (IsLastButton)
                    {
                        var leadingPath = new Path();
                        leadingPath.MoveTo(rrect.Right, rrect.Bottom + LeadingBorderSide.Width / 2);
                        leadingPath.LineTo(rrect.Right, rrect.Top - LeadingBorderSide.Width / 2);
                        canvas.DrawPath(leadingPath, leadingPaint);

                        Paint endingPaint = TrailingBorderSide.ToPaint();
                        var endingPath = new Path();
                        endingPath.MoveTo(rrect.Right - BorderSide.Width / 2.0, rrect.Top);
                        endingPath.LineTo(rrect.Left + rrect.TlRadiusX, rrect.Top);
                        endingPath.AddArc(tlCorner, Math.PI * 3.0 / 2.0, -sweepAngle);
                        endingPath.LineTo(rrect.Left, rrect.Bottom - rrect.BlRadiusY);
                        endingPath.AddArc(blCorner, Math.PI, -sweepAngle);
                        endingPath.LineTo(rrect.Right - BorderSide.Width / 2.0, rrect.Bottom);
                        canvas.DrawPath(endingPath, endingPaint);
                    }
                    else if (IsFirstButton)
                    {
                        var leadingPath = new Path();
                        leadingPath.MoveTo(outer.Left, rrect.Bottom);
                        leadingPath.LineTo(rrect.Right - rrect.BrRadiusX, rrect.Bottom);
                        leadingPath.AddArc(brCorner, Math.PI / 2.0, -sweepAngle);
                        leadingPath.LineTo(rrect.Right, rrect.Top + rrect.TrRadiusY);
                        leadingPath.AddArc(trCorner, 0, -sweepAngle);
                        leadingPath.LineTo(outer.Left, rrect.Top);
                        canvas.DrawPath(leadingPath, leadingPaint);
                    }
                    else
                    {
                        var leadingPath = new Path();
                        leadingPath.MoveTo(rrect.Right, rrect.Bottom + LeadingBorderSide.Width / 2);
                        leadingPath.LineTo(rrect.Right, rrect.Top - LeadingBorderSide.Width / 2);
                        canvas.DrawPath(leadingPath, leadingPaint);

                        Paint horizontalPaint = BorderSide.ToPaint();
                        var horizontalPaths = new Path();
                        horizontalPaths.MoveTo(rrect.Right - BorderSide.Width / 2.0, rrect.Top);
                        horizontalPaths.LineTo(outer.Left - rrect.TlRadiusX, rrect.Top);
                        horizontalPaths.MoveTo(rrect.Right - BorderSide.Width / 2.0 + rrect.TrRadiusX, rrect.Bottom);
                        horizontalPaths.LineTo(outer.Left - rrect.TlRadiusX, rrect.Bottom);
                        canvas.DrawPath(horizontalPaths, horizontalPaint);
                    }

                    break;
            }
        }
        else
        {
            switch (VerticalDirection)
            {
                case VerticalDirection.Down:
                    if (IsLastButton)
                    {
                        var topPath = new Path();
                        topPath.MoveTo(outer.Left, outer.Top + LeadingBorderSide.Width / 2);
                        topPath.LineTo(outer.Right, outer.Top + LeadingBorderSide.Width / 2);
                        canvas.DrawPath(topPath, leadingPaint);

                        Paint endingPaint = TrailingBorderSide.ToPaint();
                        var endingPath = new Path();
                        endingPath.MoveTo(rrect.Left, rrect.Top + LeadingBorderSide.Width / 2.0);
                        endingPath.LineTo(rrect.Left, rrect.Bottom - rrect.BlRadiusY);
                        endingPath.AddArc(blCorner, Math.PI * 3.0, -sweepAngle);
                        endingPath.LineTo(rrect.Right - rrect.BlRadiusX, rrect.Bottom);
                        endingPath.AddArc(brCorner, Math.PI / 2.0, -sweepAngle);
                        endingPath.LineTo(rrect.Right, rrect.Top + LeadingBorderSide.Width / 2.0);
                        canvas.DrawPath(endingPath, endingPaint);
                    }
                    else if (IsFirstButton)
                    {
                        var leadingPath = new Path();
                        leadingPath.MoveTo(rrect.Left, outer.Bottom);
                        leadingPath.LineTo(rrect.Left, rrect.Top + rrect.TlRadiusX);
                        leadingPath.AddArc(tlCorner, Math.PI, sweepAngle);
                        leadingPath.LineTo(rrect.Right - rrect.TrRadiusX, rrect.Top);
                        leadingPath.AddArc(trCorner, Math.PI * 3.0 / 2.0, sweepAngle);
                        leadingPath.LineTo(rrect.Right, outer.Bottom);
                        canvas.DrawPath(leadingPath, leadingPaint);
                    }
                    else
                    {
                        var topPath = new Path();
                        topPath.MoveTo(outer.Left, outer.Top + LeadingBorderSide.Width / 2);
                        topPath.LineTo(outer.Right, outer.Top + LeadingBorderSide.Width / 2);
                        canvas.DrawPath(topPath, leadingPaint);

                        Paint paint = BorderSide.ToPaint();
                        var paths = new Path(); // Left and right borders.
                        paths.MoveTo(rrect.Left, outer.Top + LeadingBorderSide.Width);
                        paths.LineTo(rrect.Left, outer.Bottom);
                        paths.MoveTo(rrect.Right, outer.Top + LeadingBorderSide.Width);
                        paths.LineTo(rrect.Right, outer.Bottom);
                        canvas.DrawPath(paths, paint);
                    }

                    break;
                case VerticalDirection.Up:
                    if (IsLastButton)
                    {
                        var bottomPath = new Path();
                        bottomPath.MoveTo(outer.Left, outer.Bottom - LeadingBorderSide.Width / 2.0);
                        bottomPath.LineTo(outer.Right, outer.Bottom - LeadingBorderSide.Width / 2.0);
                        canvas.DrawPath(bottomPath, leadingPaint);

                        Paint endingPaint = TrailingBorderSide.ToPaint();
                        var endingPath = new Path();
                        endingPath.MoveTo(rrect.Left, rrect.Bottom - LeadingBorderSide.Width / 2.0);
                        endingPath.LineTo(rrect.Left, rrect.Top + rrect.TlRadiusY);
                        endingPath.AddArc(tlCorner, Math.PI, sweepAngle);
                        endingPath.LineTo(rrect.Right - rrect.TrRadiusX, rrect.Top);
                        endingPath.AddArc(trCorner, Math.PI * 3.0 / 2.0, sweepAngle);
                        endingPath.LineTo(rrect.Right, rrect.Bottom - LeadingBorderSide.Width / 2.0);
                        canvas.DrawPath(endingPath, endingPaint);
                    }
                    else if (IsFirstButton)
                    {
                        var leadingPath = new Path();
                        leadingPath.MoveTo(rrect.Left, outer.Top);
                        leadingPath.LineTo(rrect.Left, rrect.Bottom - rrect.BlRadiusY);
                        leadingPath.AddArc(blCorner, Math.PI, -sweepAngle);
                        leadingPath.LineTo(rrect.Right - rrect.BrRadiusX, rrect.Bottom);
                        leadingPath.AddArc(brCorner, Math.PI / 2.0, -sweepAngle);
                        leadingPath.LineTo(rrect.Right, outer.Top);
                        canvas.DrawPath(leadingPath, leadingPaint);
                    }
                    else
                    {
                        var bottomPath = new Path();
                        bottomPath.MoveTo(outer.Left, outer.Bottom - LeadingBorderSide.Width / 2.0);
                        bottomPath.LineTo(outer.Right, outer.Bottom - LeadingBorderSide.Width / 2.0);
                        canvas.DrawPath(bottomPath, leadingPaint);

                        Paint paint = BorderSide.ToPaint();
                        var paths = new Path(); // Left and right borders.
                        paths.MoveTo(rrect.Left, outer.Top);
                        paths.LineTo(rrect.Left, outer.Bottom - LeadingBorderSide.Width);
                        paths.MoveTo(rrect.Right, outer.Top);
                        paths.LineTo(rrect.Right, outer.Bottom - LeadingBorderSide.Width);
                        canvas.DrawPath(paths, paint);
                    }

                    break;
            }
        }
    }

    private static Radius SquareIfFlat(Radius radius) => radius.X * radius.Y != 0.0 ? radius : Radius.Zero;

    private void SetLayoutProperty<T>(ref T field, T value)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return;
        }

        field = value;
        MarkNeedsLayout();
    }
}

/// <summary>Dart's private <c>_InputPadding</c>: redirects taps around the button to it.</summary>
internal sealed class ToggleButtonInputPadding : SingleChildRenderObjectWidget
{
    public ToggleButtonInputPadding(Size minSize, Axis direction, Widget child) : base(child)
    {
        MinSize = minSize;
        Direction = direction;
    }

    public Size MinSize { get; }
    public Axis Direction { get; }

    public override RenderObject CreateRenderObject(BuildContext context)
    {
        return new RenderToggleButtonInputPadding(MinSize, Direction);
    }

    public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
    {
        var padding = (RenderToggleButtonInputPadding)renderObject;
        padding.MinSize = MinSize;
        padding.Direction = Direction;
    }
}

/// <summary>Dart's private <c>_RenderInputPadding</c>.</summary>
internal sealed class RenderToggleButtonInputPadding : RenderShiftedBox
{
    private Size _minSize;
    private Axis _direction;

    public RenderToggleButtonInputPadding(Size minSize, Axis direction) : base(null)
    {
        _minSize = minSize;
        _direction = direction;
    }

    public Size MinSize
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

    public Axis Direction
    {
        get => _direction;
        set
        {
            if (_direction == value)
            {
                return;
            }

            _direction = value;
            MarkNeedsLayout();
        }
    }

    protected override void PerformLayout()
    {
        if (Child is null)
        {
            Size = new Size();
            return;
        }

        Child.Layout(Constraints, parentUsesSize: true);
        Size = Constraints.Constrain(new Size(
            Math.Max(Child.Size.Width, MinSize.Width),
            Math.Max(Child.Size.Height, MinSize.Height)));
        ((BoxParentData)Child.parentData!).offset = new Offset(
            (Size.Width - Child.Size.Width) / 2.0,
            (Size.Height - Child.Size.Height) / 2.0);
    }

    protected override Size ComputeDryLayout(BoxConstraints constraints)
    {
        if (Child is null)
        {
            return new Size();
        }

        Size childSize = Child.GetDryLayout(constraints);
        return constraints.Constrain(new Size(
            Math.Max(childSize.Width, MinSize.Width),
            Math.Max(childSize.Height, MinSize.Height)));
    }

    protected override double ComputeMinIntrinsicWidth(double height)
    {
        return Child is null ? 0.0 : Math.Max(Child.GetMinIntrinsicWidth(height), MinSize.Width);
    }

    protected override double ComputeMaxIntrinsicWidth(double height)
    {
        return Child is null ? 0.0 : Math.Max(Child.GetMaxIntrinsicWidth(height), MinSize.Width);
    }

    protected override double ComputeMinIntrinsicHeight(double width)
    {
        return Child is null ? 0.0 : Math.Max(Child.GetMinIntrinsicHeight(width), MinSize.Height);
    }

    protected override double ComputeMaxIntrinsicHeight(double width)
    {
        return Child is null ? 0.0 : Math.Max(Child.GetMaxIntrinsicHeight(width), MinSize.Height);
    }

    protected override double? ComputeDryBaseline(BoxConstraints constraints, TextBaseline baseline)
    {
        if (Child is null)
        {
            return null;
        }

        double? childBaseline = Child.GetDryBaseline(constraints, baseline);
        if (!childBaseline.HasValue)
        {
            return null;
        }

        Size outerSize = ComputeDryLayout(constraints);
        Size childSize = Child.GetDryLayout(constraints);
        return childBaseline.Value + ((outerSize.Height - childSize.Height) / 2.0);
    }

    public override bool HitTest(BoxHitTestResult result, Offset position)
    {
        // The base HitTest also checks HitTestChildren. We don't want that in this case because
        // we've padded around the children per tapTargetSize.
        if (position.Dx < 0.0 || position.Dy < 0.0 || position.Dx >= Size.Width || position.Dy >= Size.Height)
        {
            return false;
        }

        if (Child is null)
        {
            return false;
        }

        RenderBox child = Child;

        // Only adjust one axis to ensure the correct button is tapped.
        Offset center = Direction == Axis.Horizontal
            ? new Offset(position.Dx, child.Size.Height / 2.0)
            : new Offset(child.Size.Width / 2.0, position.Dy);
        return result.AddWithRawTransform(
            MatrixUtils.ForceToPoint(center),
            center,
            (hitResult, _) => child.HitTest(hitResult, center));
    }
}
