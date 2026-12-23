using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using RelativeRect = Plumix.Rendering.RelativeRect;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/popup_menu.dart

/// <summary>Creates the entries of a <see cref="PopupMenuButton{T}"/>'s menu when it is opened.</summary>
public delegate IReadOnlyList<PopupMenuEntry> PopupMenuItemBuilder<T>(BuildContext context);

/// <summary>Positions a popup menu; called with the constraints of the menu's overlay.</summary>
public delegate RelativeRect PopupMenuPositionBuilder(BuildContext context, BoxConstraints constraints);

/// <summary>popup_menu.dart's file-level constants.</summary>
internal static class PopupMenuConstants
{
    public static readonly TimeSpan MenuDuration = TimeSpan.FromMilliseconds(300);
    public const double MenuCloseIntervalEnd = 2.0 / 3.0;
    public const double MenuDividerHeight = 16.0;
    public const double MenuMaxWidth = 5.0 * MenuWidthStep;
    public const double MenuMinWidth = 2.0 * MenuWidthStep;
    public const double MenuWidthStep = 56.0;
    public const double MenuScreenPadding = 8.0;
}

/// <summary>
/// The non-generic part of <see cref="PopupMenuEntry{T}"/>. C#-only: Dart's <c>PopupMenuDivider</c> is a
/// <c>PopupMenuEntry&lt;Never&gt;</c>, which its covariant generics accept in every menu.
/// </summary>
public abstract class PopupMenuEntry : StatefulWidget
{
    protected PopupMenuEntry(Key? key = null) : base(key)
    {
    }

    /// <summary>The amount of vertical space occupied by this entry.</summary>
    public abstract double Height { get; }

    /// <summary>Whether this entry represents a particular value.</summary>
    public abstract bool Represents(object? value);
}

/// <summary>A base class for entries in a Material Design popup menu.</summary>
public abstract class PopupMenuEntry<T> : PopupMenuEntry
{
    protected PopupMenuEntry(Key? key = null) : base(key)
    {
    }

    /// <summary>Whether this entry represents a particular value.</summary>
    public abstract bool Represents(T? value);

    public sealed override bool Represents(object? value) =>
        value is null ? Represents(default) : value is T typed && Represents(typed);
}

/// <summary>A horizontal divider in a Material Design popup menu.</summary>
public class PopupMenuDivider : PopupMenuEntry
{
    public PopupMenuDivider(
        double height = PopupMenuConstants.MenuDividerHeight,
        double? thickness = null,
        double? indent = null,
        double? endIndent = null,
        BorderRadiusGeometry? radius = null,
        Color? color = null,
        Key? key = null) : base(key)
    {
        Height = height;
        Thickness = thickness;
        Indent = indent;
        EndIndent = endIndent;
        Radius = radius;
        Color = color;
    }

    public override double Height { get; }

    public double? Thickness { get; }

    public double? Indent { get; }

    public double? EndIndent { get; }

    public BorderRadiusGeometry? Radius { get; }

    public Color? Color { get; }

    public override bool Represents(object? value) => false;

    public override State CreateState() => new PopupMenuDividerState();
}

internal sealed class PopupMenuDividerState : State<PopupMenuDivider>
{
    public override Widget Build(BuildContext context) => new Divider(
        height: Widget.Height,
        thickness: Widget.Thickness,
        indent: Widget.Indent,
        color: Widget.Color,
        endIndent: Widget.EndIndent,
        radius: Widget.Radius);
}

// This widget only exists to enable PopupMenuRoute to save the sizes of each menu item. The sizes are used by
// PopupMenuRouteLayout to decide whether the menu must be laid out again.
internal sealed class PopupMenuSizedItem : SingleChildRenderObjectWidget
{
    public PopupMenuSizedItem(Action<Size> onLayout, Widget? child) : base(child)
    {
        OnLayout = onLayout;
    }

    public Action<Size> OnLayout { get; }

    public override RenderObject CreateRenderObject(BuildContext context) => new RenderPopupMenuSizedItem(OnLayout);

    public override void UpdateRenderObject(BuildContext context, RenderObject renderObject) =>
        ((RenderPopupMenuSizedItem)renderObject).OnLayout = OnLayout;
}

internal sealed class RenderPopupMenuSizedItem : RenderShiftedBox
{
    public RenderPopupMenuSizedItem(Action<Size> onLayout, RenderBox? child = null) : base(child)
    {
        OnLayout = onLayout;
    }

    public Action<Size> OnLayout { get; set; }

    protected override Size ComputeDryLayout(BoxConstraints constraints) =>
        Child?.GetDryLayout(constraints) ?? default;

    protected override double? ComputeDryBaseline(BoxConstraints constraints, TextBaseline baseline) =>
        Child?.GetDryBaseline(constraints, baseline);

    protected override void PerformLayout()
    {
        if (Child is null)
        {
            Size = default;
        }
        else
        {
            Child.Layout(Constraints, parentUsesSize: true);
            Size = Constraints.Constrain(Child.Size);
            ((BoxParentData)Child.parentData!).offset = default;
        }

        OnLayout(Size);
    }
}

/// <summary>An item in a Material Design popup menu.</summary>
public class PopupMenuItem<T> : PopupMenuEntry<T>
{
    public PopupMenuItem(
        Widget? child,
        T? value = default,
        Action? onTap = null,
        bool enabled = true,
        double height = WidgetConstants.MinInteractiveDimension,
        EdgeInsets? padding = null,
        TextStyle? textStyle = null,
        IWidgetStateProperty<TextStyle?>? labelTextStyle = null,
        MouseCursor? mouseCursor = null,
        Key? key = null) : base(key)
    {
        Child = child;
        Value = value;
        OnTap = onTap;
        Enabled = enabled;
        Height = height;
        Padding = padding;
        TextStyle = textStyle;
        LabelTextStyle = labelTextStyle;
        MouseCursor = mouseCursor;
    }

    public T? Value { get; }

    public Action? OnTap { get; }

    public bool Enabled { get; }

    public override double Height { get; }

    public EdgeInsets? Padding { get; }

    public TextStyle? TextStyle { get; }

    public IWidgetStateProperty<TextStyle?>? LabelTextStyle { get; }

    public MouseCursor? MouseCursor { get; }

    public Widget? Child { get; }

    public override bool Represents(T? value) => EqualityComparer<T?>.Default.Equals(value, Value);

    public override State CreateState() => new PopupMenuItemState<T, PopupMenuItem<T>>();
}

/// <summary>The <see cref="State"/> for <see cref="PopupMenuItem{T}"/> subclasses.</summary>
public class PopupMenuItemState<T, W> : State<W> where W : PopupMenuItem<T>
{
    /// <summary>The menu item contents.</summary>
    protected virtual Widget? BuildChild() => Widget.Child;

    /// <summary>The handler for when the user selects the menu item.</summary>
    protected virtual void HandleTap()
    {
        // Need to pop the navigator first in case onTap may push new route onto navigator.
        Navigator.Pop(Context, Widget.Value);

        Widget.OnTap?.Invoke();
    }

    public override Widget Build(BuildContext context)
    {
        ThemeData theme = Theme.Of(context);
        PopupMenuThemeData popupMenuTheme = PopupMenuTheme.Of(context);
        PopupMenuThemeData defaults = PopupMenuDefaults.For(theme);
        var states = new HashSet<WidgetState>();
        if (!Widget.Enabled)
        {
            states.Add(WidgetState.Disabled);
        }

        TextStyle style = theme.UseMaterial3
            ? Widget.LabelTextStyle?.Resolve(states)
              ?? popupMenuTheme.LabelTextStyle?.Resolve(states)
              ?? defaults.LabelTextStyle!.Resolve(states)!
            : Widget.TextStyle ?? popupMenuTheme.TextStyle ?? defaults.TextStyle!;

        if (!Widget.Enabled && !theme.UseMaterial3)
        {
            style = style.CopyWith(color: theme.DisabledColor);
        }

        EdgeInsetsGeometry padding = Widget.Padding
                                     ?? (theme.UseMaterial3
                                         ? PopupMenuDefaults.M3MenuItemPadding
                                         : PopupMenuDefaults.M2MenuItemPadding);

        Widget item = new AnimatedDefaultTextStyle(
            style: style,
            duration: MaterialConstants.ThemeAnimationDuration,
            child: new ConstrainedBox(
                constraints: new BoxConstraints(MinHeight: Widget.Height),
                child: new Padding(
                    padding,
                    child: new Align(alignment: AlignmentDirectional.CenterStart, child: BuildChild()))));

        if (!Widget.Enabled)
        {
            bool isDark = theme.Brightness == Brightness.Dark;
            item = IconTheme.Merge(data: new IconThemeData(Opacity: isDark ? 0.5 : 0.38), child: item);
        }

        return new MergeSemantics(child: BuildSemantics(
            child: new InkWell(
                onTap: Widget.Enabled ? HandleTap : null,
                canRequestFocus: Widget.Enabled,
                mouseCursor: new PopupMenuEffectiveMouseCursor(Widget.MouseCursor, popupMenuTheme.MouseCursor),
                child: ListTileTheme.Merge(
                    contentPadding: EdgeInsets.Zero,
                    titleTextStyle: style,
                    child: item))));
    }

    /// <summary>Builds the semantics wrapper of the menu item around <paramref name="child"/>.</summary>
    protected virtual Widget BuildSemantics(Widget child) => new Semantics(
        role: SemanticsRole.MenuItem,
        enabled: Widget.Enabled,
        button: true,
        child: child);
}

/// <summary>An item with a checkmark in a Material Design popup menu.</summary>
public class CheckedPopupMenuItem<T> : PopupMenuItem<T>
{
    public CheckedPopupMenuItem(
        Widget? child = null,
        T? value = default,
        bool @checked = false,
        Action? onTap = null,
        bool enabled = true,
        double height = WidgetConstants.MinInteractiveDimension,
        EdgeInsets? padding = null,
        IWidgetStateProperty<TextStyle?>? labelTextStyle = null,
        MouseCursor? mouseCursor = null,
        Key? key = null)
        : base(
            child: child,
            value: value,
            onTap: onTap,
            enabled: enabled,
            height: height,
            padding: padding,
            labelTextStyle: labelTextStyle,
            mouseCursor: mouseCursor,
            key: key)
    {
        Checked = @checked;
    }

    /// <summary>Whether to display a checkmark next to the menu item.</summary>
    public bool Checked { get; }

    public override State CreateState() => new CheckedPopupMenuItemState<T>();
}

internal sealed class CheckedPopupMenuItemState<T> : PopupMenuItemState<T, CheckedPopupMenuItem<T>>
{
    private static readonly TimeSpan FadeDuration = TimeSpan.FromMilliseconds(150);

    private AnimationController _controller = null!;

    private Animation<double> Opacity => _controller.View;

    public override void InitState()
    {
        base.InitState();
        _controller = new AnimationController(duration: FadeDuration, vsync: this);
        _controller.SetValue(Widget.Checked ? 1.0 : 0.0);
        _controller.AddListener(() => SetState(() =>
        {
            // animation changed
        }));
    }

    public override void Dispose()
    {
        _controller.Dispose();
        base.Dispose();
    }

    protected override void HandleTap()
    {
        // This fades the checkmark in or out when tapped.
        if (Widget.Checked)
        {
            _controller.Reverse();
        }
        else
        {
            _controller.Forward();
        }

        base.HandleTap();
    }

    protected override Widget BuildSemantics(Widget child) => new Semantics(
        role: SemanticsRole.MenuItemCheckbox,
        enabled: Widget.Enabled,
        @checked: Widget.Checked,
        button: true,
        child: child);

    protected override Widget BuildChild()
    {
        PopupMenuThemeData popupMenuTheme = PopupMenuTheme.Of(Context);
        PopupMenuThemeData defaults = PopupMenuDefaults.For(Theme.Of(Context));
        var states = new HashSet<WidgetState>();
        if (Widget.Checked)
        {
            states.Add(WidgetState.Selected);
        }

        IWidgetStateProperty<TextStyle?>? effectiveLabelTextStyle =
            Widget.LabelTextStyle ?? popupMenuTheme.LabelTextStyle ?? defaults.LabelTextStyle;
        return new IgnorePointer(
            child: ListTileTheme.Merge(
                contentPadding: EdgeInsets.Zero,
                child: new ListTile(
                    enabled: Widget.Enabled,
                    titleTextStyle: effectiveLabelTextStyle?.Resolve(states),
                    leading: new FadeTransition(
                        opacity: Opacity,
                        child: new Icon(_controller.Status.IsDismissed() ? null : Icons.Done)),
                    title: Widget.Child)));
    }
}

internal sealed class PopupMenu<T> : StatefulWidget
{
    public PopupMenu(
        IReadOnlyList<GlobalKey> itemKeys,
        PopupMenuRoute<T> route,
        string? semanticLabel,
        Clip clipBehavior,
        BoxConstraints? constraints = null)
    {
        ItemKeys = itemKeys;
        Route = route;
        SemanticLabel = semanticLabel;
        ClipBehavior = clipBehavior;
        Constraints = constraints;
    }

    public IReadOnlyList<GlobalKey> ItemKeys { get; }

    public PopupMenuRoute<T> Route { get; }

    public string? SemanticLabel { get; }

    public BoxConstraints? Constraints { get; }

    public Clip ClipBehavior { get; }

    public override State CreateState() => new PopupMenuState<T>();
}

internal sealed class PopupMenuState<T> : State<PopupMenu<T>>
{
    private List<CurvedAnimation> _opacities = [];

    // 1.0 for the width and 0.5 for the last item's fade.
    private double Unit => 1.0 / (Widget.Route.Items.Count + 1.5);

    public override void InitState()
    {
        base.InitState();
        SetOpacities();
    }

    public override void DidUpdateWidget(PopupMenu<T> old)
    {
        base.DidUpdateWidget(old);
        if (old.Route.Items.Count != Widget.Route.Items.Count
            || !ReferenceEquals(old.Route.Animation, Widget.Route.Animation))
        {
            SetOpacities();
        }
    }

    private void SetOpacities()
    {
        DisposeOpacities();
        var newOpacities = new List<CurvedAnimation>();
        for (int i = 0; i < Widget.Route.Items.Count; i++)
        {
            double start = (i + 1) * Unit;
            double end = Math.Clamp(start + (1.5 * Unit), 0.0, 1.0);
            newOpacities.Add(new CurvedAnimation(parent: Widget.Route.Animation, curve: new Interval(start, end)));
        }

        _opacities = newOpacities;
    }

    private void DisposeOpacities()
    {
        foreach (CurvedAnimation opacity in _opacities)
        {
            opacity.Dispose();
        }
    }

    public override void Dispose()
    {
        DisposeOpacities();
        base.Dispose();
    }

    public override Widget Build(BuildContext context)
    {
        PopupMenuRoute<T> route = Widget.Route;
        var children = new List<Widget>();
        ThemeData theme = Theme.Of(context);
        PopupMenuThemeData popupMenuTheme = PopupMenuTheme.Of(context);
        PopupMenuThemeData defaults = PopupMenuDefaults.For(theme);

        for (int i = 0; i < route.Items.Count; i++)
        {
            int index = i;
            Widget item = route.Items[i];
            if (route.InitialValue is not null && route.Items[i].Represents(route.InitialValue))
            {
                item = new ColoredBox(color: theme.HighlightColor, child: item);
            }

            children.Add(new PopupMenuSizedItem(
                onLayout: size => route.ItemSizes[index] = size,
                child: new FadeTransition(key: Widget.ItemKeys[i], opacity: _opacities[i], child: item)));
        }

        var opacity = new CurveTween(curve: new Interval(0.0, 1.0 / 3.0));
        var width = new CurveTween(curve: new Interval(0.0, Unit));
        var height = new CurveTween(curve: new Interval(0.0, Unit * route.Items.Count));

        Widget child = new ConstrainedBox(
            constraints: Widget.Constraints ?? new BoxConstraints(
                MinWidth: PopupMenuConstants.MenuMinWidth,
                MaxWidth: PopupMenuConstants.MenuMaxWidth),
            child: new IntrinsicWidth(
                stepWidth: PopupMenuConstants.MenuWidthStep,
                child: new Semantics(
                    role: SemanticsRole.Menu,
                    scopesRoute: true,
                    namesRoute: true,
                    explicitChildNodes: true,
                    label: Widget.SemanticLabel,
                    child: new SingleChildScrollView(
                        padding: route.MenuPadding ?? popupMenuTheme.MenuPadding ?? defaults.MenuPadding,
                        child: new ListBody(children: children)))));

        return new AnimatedBuilder(
            animation: route.Animation,
            builder: (_, menu) => new FadeTransition(
                opacity: opacity.Animate(route.Animation),
                child: new Material(
                    shape: route.Shape ?? popupMenuTheme.Shape ?? defaults.Shape,
                    color: route.Color ?? popupMenuTheme.Color ?? defaults.Color,
                    clipBehavior: Widget.ClipBehavior,
                    type: MaterialType.Card,
                    elevation: route.Elevation ?? popupMenuTheme.Elevation ?? defaults.Elevation!.Value,
                    shadowColor: route.ShadowColor ?? popupMenuTheme.ShadowColor ?? defaults.ShadowColor,
                    surfaceTintColor: route.SurfaceTintColor
                                      ?? popupMenuTheme.SurfaceTintColor
                                      ?? defaults.SurfaceTintColor,
                    child: new Align(
                        alignment: AlignmentDirectional.TopEnd,
                        widthFactor: width.Transform(route.Animation.Value),
                        heightFactor: height.Transform(route.Animation.Value),
                        child: menu))),
            child: child);
    }
}

/// <summary>Positioning of the menu on the screen.</summary>
internal sealed class PopupMenuRouteLayout : SingleChildLayoutDelegate
{
    public PopupMenuRouteLayout(
        RelativeRect position,
        IReadOnlyList<Size?> itemSizes,
        int? selectedItemIndex,
        TextDirection textDirection,
        EdgeInsets padding,
        IReadOnlySet<Rect> avoidBounds)
    {
        Position = position;
        ItemSizes = itemSizes;
        SelectedItemIndex = selectedItemIndex;
        TextDirection = textDirection;
        Padding = padding;
        AvoidBounds = avoidBounds;
    }

    // Rectangle of underlying button, relative to the overlay's dimensions.
    public RelativeRect Position { get; }

    // The sizes of each item are computed when the menu is laid out, and before the route is laid out.
    public IReadOnlyList<Size?> ItemSizes { get; }

    // The index of the selected item, or null if PopupMenuButton.InitialValue was not specified.
    public int? SelectedItemIndex { get; }

    // Whether to prefer going to the left or to the right.
    public TextDirection TextDirection { get; }

    // The padding of unsafe area.
    public EdgeInsets Padding { get; }

    // List of rectangles that we should avoid overlapping. Unusable screen area.
    public IReadOnlySet<Rect> AvoidBounds { get; }

    // We put the child wherever position specifies, so long as it will fit within the specified parent size padded
    // (inset) by 8. If necessary, we adjust the child's position so that it fits.

    public override BoxConstraints GetConstraintsForChild(BoxConstraints constraints) =>
        // The menu can be at most the size of the overlay minus 8.0 pixels in each direction.
        BoxConstraints.Loose(constraints.Biggest)
            .Deflate(EdgeInsets.All(PopupMenuConstants.MenuScreenPadding) + Padding);

    public override Offset GetPositionForChild(Size size, Size childSize)
    {
        double y = Position.Top;

        // Find the ideal horizontal position.
        // size: The size of the overlay.
        // childSize: The size of the menu, when fully open, as determined by GetConstraintsForChild.
        double x;
        if (Position.Left > Position.Right)
        {
            // Menu button is closer to the right edge, so grow to the left, aligned to the right edge.
            x = size.Width - Position.Right - childSize.Width;
        }
        else if (Position.Left < Position.Right)
        {
            // Menu button is closer to the left edge, so grow to the right, aligned to the left edge.
            x = Position.Left;
        }
        else
        {
            // Menu button is equidistant from both edges, so grow in reading direction.
            x = TextDirection == TextDirection.Rtl
                ? size.Width - Position.Right - childSize.Width
                : Position.Left;
        }

        var wantedPosition = new Offset(x, y);
        Offset originCenter = Position.ToRect(Offset.Zero & size).Center;
        List<Rect> subScreens = DisplayFeatureSubScreen.SubScreensInBounds(Offset.Zero & size, AvoidBounds);
        Rect subScreen = ClosestScreen(subScreens, originCenter);
        return FitInsideScreen(subScreen, childSize, wantedPosition);
    }

    private static Rect ClosestScreen(IReadOnlyList<Rect> screens, Offset point)
    {
        Rect closest = screens[0];
        foreach (Rect screen in screens)
        {
            if ((screen.Center - point).Distance < (closest.Center - point).Distance)
            {
                closest = screen;
            }
        }

        return closest;
    }

    private Offset FitInsideScreen(Rect screen, Size childSize, Offset wantedPosition)
    {
        const double screenPadding = PopupMenuConstants.MenuScreenPadding;
        double x = wantedPosition.Dx;
        double y = wantedPosition.Dy;

        // Avoid going outside an area defined as the rectangle 8.0 pixels from the edge of the screen in every
        // direction.
        if (x < screen.Left + screenPadding + Padding.Left)
        {
            x = screen.Left + screenPadding + Padding.Left;
        }
        else if (x + childSize.Width > screen.Right - screenPadding - Padding.Right)
        {
            x = screen.Right - childSize.Width - screenPadding - Padding.Right;
        }

        if (y < screen.Top + screenPadding + Padding.Top)
        {
            y = screenPadding + Padding.Top;
        }
        else if (y + childSize.Height > screen.Bottom - screenPadding - Padding.Bottom)
        {
            y = screen.Bottom - childSize.Height - screenPadding - Padding.Bottom;
        }

        return new Offset(x, y);
    }

    public override bool ShouldRelayout(SingleChildLayoutDelegate oldDelegate)
    {
        var old = (PopupMenuRouteLayout)oldDelegate;

        // If called when the old and new itemSizes have been initialized then we expect them to have the same length
        // because there's no practical way to change length of the items list once the menu has been shown.
        DebugAssertions.Assert(ItemSizes.Count == old.ItemSizes.Count);

        return Position != old.Position
               || SelectedItemIndex != old.SelectedItemIndex
               || TextDirection != old.TextDirection
               || !ItemSizes.SequenceEqual(old.ItemSizes)
               || Padding != old.Padding
               || !AvoidBounds.SetEquals(old.AvoidBounds);
    }
}

internal sealed class PopupMenuRoute<T> : PopupRoute
{
    internal override Type ResultType => typeof(T);

    private CurvedAnimation? _animation;

    public PopupMenuRoute(
        IReadOnlyList<PopupMenuEntry> items,
        IReadOnlyList<GlobalKey> itemKeys,
        string barrierLabel,
        CapturedThemes capturedThemes,
        Clip clipBehavior,
        RelativeRect? position = null,
        PopupMenuPositionBuilder? positionBuilder = null,
        T? initialValue = default,
        double? elevation = null,
        Color? surfaceTintColor = null,
        Color? shadowColor = null,
        string? semanticLabel = null,
        ShapeBorder? shape = null,
        EdgeInsetsGeometry? menuPadding = null,
        Color? color = null,
        BoxConstraints? constraints = null,
        RouteSettings? settings = null,
        bool? requestFocus = null,
        AnimationStyle? popUpAnimationStyle = null) : base(settings, requestFocus: requestFocus)
    {
        DebugAssertions.Assert(
            position is not null != (positionBuilder is not null),
            "Either position or positionBuilder must be provided.");
        Items = items;
        ItemKeys = itemKeys;
        ItemSizes = new Size?[items.Count];
        BarrierLabel = barrierLabel;
        CapturedThemes = capturedThemes;
        ClipBehavior = clipBehavior;
        Position = position;
        PositionBuilder = positionBuilder;
        InitialValue = initialValue;
        Elevation = elevation;
        SurfaceTintColor = surfaceTintColor;
        ShadowColor = shadowColor;
        SemanticLabel = semanticLabel;
        Shape = shape;
        MenuPadding = menuPadding;
        Color = color;
        Constraints = constraints;
        PopUpAnimationStyle = popUpAnimationStyle;

        // Menus always cycle focus through their items irrespective of the focus traversal edge behavior set in the
        // Navigator.
        TraversalEdgeBehavior = Plumix.Widgets.TraversalEdgeBehavior.ClosedLoop;
    }

    public RelativeRect? Position { get; }

    public PopupMenuPositionBuilder? PositionBuilder { get; }

    public IReadOnlyList<PopupMenuEntry> Items { get; }

    public IReadOnlyList<GlobalKey> ItemKeys { get; }

    public Size?[] ItemSizes { get; }

    public T? InitialValue { get; }

    public double? Elevation { get; }

    public Color? SurfaceTintColor { get; }

    public Color? ShadowColor { get; }

    public string? SemanticLabel { get; }

    public ShapeBorder? Shape { get; }

    public EdgeInsetsGeometry? MenuPadding { get; }

    public Color? Color { get; }

    public CapturedThemes CapturedThemes { get; }

    public BoxConstraints? Constraints { get; }

    public Clip ClipBehavior { get; }

    public AnimationStyle? PopUpAnimationStyle { get; }

    /// <summary>The menu's result as a <typeparamref name="T"/>.</summary>
    public Task<T?> PoppedResult => PoppedAs<T>();

    protected override Animation<double> CreateAnimation()
    {
        if (PopUpAnimationStyle != AnimationStyle.NoAnimation)
        {
            return _animation ??= new CurvedAnimation(
                parent: base.CreateAnimation(),
                curve: PopUpAnimationStyle?.Curve ?? Curves.Linear,
                reverseCurve: PopUpAnimationStyle?.ReverseCurve
                              ?? new Interval(0.0, PopupMenuConstants.MenuCloseIntervalEnd));
        }

        return base.CreateAnimation();
    }

    private void ScrollTo(int selectedItemIndex) => SchedulerBinding.Instance.AddPostFrameCallback(timeStamp =>
    {
        if (ItemKeys[selectedItemIndex].CurrentContext is { } itemContext)
        {
            _ = Scrollable.EnsureVisible(itemContext);
        }
    });

    public override TimeSpan TransitionDuration =>
        PopUpAnimationStyle?.Duration ?? PopupMenuConstants.MenuDuration;

    public override bool BarrierDismissible => true;

    public override Color? BarrierColor => null;

    public override string? BarrierLabel { get; }

    public override Widget BuildPage(BuildContext context)
    {
        int? selectedItemIndex = null;
        if (InitialValue is not null)
        {
            for (int index = 0; selectedItemIndex is null && index < Items.Count; index++)
            {
                if (Items[index].Represents(InitialValue))
                {
                    selectedItemIndex = index;
                }
            }
        }

        if (selectedItemIndex is { } selected)
        {
            ScrollTo(selected);
        }

        Widget menu = new PopupMenu<T>(
            route: this,
            itemKeys: ItemKeys,
            semanticLabel: SemanticLabel,
            constraints: Constraints,
            clipBehavior: ClipBehavior);
        MediaQueryData mediaQuery = MediaQuery.Of(context);
        return MediaQuery.RemovePadding(
            context: context,
            removeTop: true,
            removeBottom: true,
            removeLeft: true,
            removeRight: true,
            child: new LayoutBuilder((layoutContext, constraints) => new CustomSingleChildLayout(
                @delegate: new PopupMenuRouteLayout(
                    PositionBuilder?.Invoke(layoutContext, constraints) ?? Position!.Value,
                    ItemSizes,
                    selectedItemIndex,
                    Directionality.Of(layoutContext),
                    mediaQuery.Padding,
                    AvoidBounds(mediaQuery)),
                child: CapturedThemes.Wrap(menu))));
    }

    private static HashSet<Rect> AvoidBounds(MediaQueryData mediaQuery) =>
        [.. DisplayFeatureSubScreen.AvoidBounds(mediaQuery)];

    public override void Dispose()
    {
        _animation?.Dispose();
        base.Dispose();
    }
}

/// <summary>Dart's top-level <c>showMenu</c>.</summary>
public static class PopupMenus
{
    /// <summary>
    /// Shows a popup menu that contains the <paramref name="items"/> at <paramref name="position"/> or at the
    /// position <paramref name="positionBuilder"/> returns, and completes with the selected value.
    /// </summary>
    /// <remarks>This overload infers <typeparamref name="T"/> from a list without dividers.</remarks>
    public static Task<T?> ShowMenu<T>(
        BuildContext context,
        IReadOnlyList<PopupMenuEntry<T>> items,
        RelativeRect? position = null,
        PopupMenuPositionBuilder? positionBuilder = null,
        T? initialValue = default,
        double? elevation = null,
        Color? shadowColor = null,
        Color? surfaceTintColor = null,
        string? semanticLabel = null,
        ShapeBorder? shape = null,
        EdgeInsetsGeometry? menuPadding = null,
        Color? color = null,
        bool useRootNavigator = false,
        BoxConstraints? constraints = null,
        Clip clipBehavior = Clip.None,
        RouteSettings? routeSettings = null,
        AnimationStyle? popUpAnimationStyle = null,
        bool? requestFocus = null) => ShowMenu(
        context,
        (IReadOnlyList<PopupMenuEntry>)items,
        position,
        positionBuilder,
        initialValue,
        elevation,
        shadowColor,
        surfaceTintColor,
        semanticLabel,
        shape,
        menuPadding,
        color,
        useRootNavigator,
        constraints,
        clipBehavior,
        routeSettings,
        popUpAnimationStyle,
        requestFocus);

    /// <summary>
    /// Shows a popup menu that contains the <paramref name="items"/> at <paramref name="position"/> or at the
    /// position <paramref name="positionBuilder"/> returns, and completes with the selected value.
    /// </summary>
    public static Task<T?> ShowMenu<T>(
        BuildContext context,
        IReadOnlyList<PopupMenuEntry> items,
        RelativeRect? position = null,
        PopupMenuPositionBuilder? positionBuilder = null,
        T? initialValue = default,
        double? elevation = null,
        Color? shadowColor = null,
        Color? surfaceTintColor = null,
        string? semanticLabel = null,
        ShapeBorder? shape = null,
        EdgeInsetsGeometry? menuPadding = null,
        Color? color = null,
        bool useRootNavigator = false,
        BoxConstraints? constraints = null,
        Clip clipBehavior = Clip.None,
        RouteSettings? routeSettings = null,
        AnimationStyle? popUpAnimationStyle = null,
        bool? requestFocus = null) => PushMenu(
        context,
        items,
        position,
        positionBuilder,
        initialValue,
        elevation,
        shadowColor,
        surfaceTintColor,
        semanticLabel,
        shape,
        menuPadding,
        color,
        useRootNavigator,
        constraints,
        clipBehavior,
        routeSettings,
        popUpAnimationStyle,
        requestFocus).PoppedResult;

    /// <summary>
    /// The body of <c>showMenu</c>. It returns the route so that <see cref="PopupMenuButtonState{T}"/> can tell a
    /// dismissed menu from the zero value of a value type <typeparamref name="T"/>.
    /// </summary>
    internal static PopupMenuRoute<T> PushMenu<T>(
        BuildContext context,
        IReadOnlyList<PopupMenuEntry> items,
        RelativeRect? position,
        PopupMenuPositionBuilder? positionBuilder,
        T? initialValue,
        double? elevation,
        Color? shadowColor,
        Color? surfaceTintColor,
        string? semanticLabel,
        ShapeBorder? shape,
        EdgeInsetsGeometry? menuPadding,
        Color? color,
        bool useRootNavigator,
        BoxConstraints? constraints,
        Clip clipBehavior,
        RouteSettings? routeSettings,
        AnimationStyle? popUpAnimationStyle,
        bool? requestFocus)
    {
        ArgumentNullException.ThrowIfNull(items);
        DebugAssertions.Assert(items.Count > 0);
        DebugAssertions.Assert(MaterialDebug.DebugCheckHasMaterialLocalizations(context));
        DebugAssertions.Assert(
            position is not null != (positionBuilder is not null),
            "Either position or positionBuilder must be provided.");

        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
                break;
            default:
                semanticLabel ??= MaterialLocalizations.Of(context).PopupMenuLabel;
                break;
        }

        GlobalKey[] menuItemKeys = [.. items.Select(_ => new LabeledGlobalKey<State>(null))];
        NavigatorState navigator = Navigator.Of(context, rootNavigator: useRootNavigator);
        var route = new PopupMenuRoute<T>(
            position: position,
            positionBuilder: positionBuilder,
            items: items,
            itemKeys: menuItemKeys,
            initialValue: initialValue,
            elevation: elevation,
            shadowColor: shadowColor,
            surfaceTintColor: surfaceTintColor,
            semanticLabel: semanticLabel,
            barrierLabel: MaterialLocalizations.Of(context).MenuDismissLabel,
            shape: shape,
            menuPadding: menuPadding,
            color: color,
            capturedThemes: InheritedTheme.Capture(from: context, to: navigator.Context),
            constraints: constraints,
            clipBehavior: clipBehavior,
            settings: routeSettings,
            popUpAnimationStyle: popUpAnimationStyle,
            requestFocus: requestFocus);
        navigator.Push(route);
        return route;
    }
}

/// <summary>
/// Displays a menu when pressed and calls <c>onSelected</c> when the menu is dismissed because an item was selected.
/// </summary>
/// <remarks>
/// The menu's result is <see langword="null"/> when it is dismissed, so with a value type <typeparamref name="T"/> use
/// its nullable form (<c>PopupMenuButton&lt;MyEnum?&gt;</c>) to leave <see cref="InitialValue"/> unset: C#'s
/// <c>default</c> of an unconstrained <c>T?</c> is the zero value, not null.
/// </remarks>
public class PopupMenuButton<T> : StatefulWidget
{
    public PopupMenuButton(
        PopupMenuItemBuilder<T> itemBuilder,
        T? initialValue = default,
        Action? onOpened = null,
        Action<T>? onSelected = null,
        Action? onCanceled = null,
        string? tooltip = null,
        double? elevation = null,
        Color? shadowColor = null,
        Color? surfaceTintColor = null,
        EdgeInsetsGeometry? padding = null,
        EdgeInsetsGeometry? menuPadding = null,
        Widget? child = null,
        BorderRadius? borderRadius = null,
        double? splashRadius = null,
        Widget? icon = null,
        double? iconSize = null,
        Offset offset = default,
        bool enabled = true,
        ShapeBorder? shape = null,
        Color? color = null,
        Color? iconColor = null,
        bool? enableFeedback = null,
        BoxConstraints? constraints = null,
        PopupMenuPosition? position = null,
        Clip clipBehavior = Clip.None,
        bool useRootNavigator = false,
        AnimationStyle? popUpAnimationStyle = null,
        RouteSettings? routeSettings = null,
        ButtonStyle? style = null,
        bool? requestFocus = null,
        Key? key = null) : base(key)
    {
        DebugAssertions.Assert(
            !(child is not null && icon is not null),
            "You can only pass [child] or [icon], not both.");
        ItemBuilder = itemBuilder ?? throw new ArgumentNullException(nameof(itemBuilder));
        InitialValue = initialValue;
        OnOpened = onOpened;
        OnSelected = onSelected;
        OnCanceled = onCanceled;
        Tooltip = tooltip;
        Elevation = elevation;
        ShadowColor = shadowColor;
        SurfaceTintColor = surfaceTintColor;
        Padding = padding ?? EdgeInsets.All(8.0);
        MenuPadding = menuPadding;
        Child = child;
        BorderRadius = borderRadius;
        SplashRadius = splashRadius;
        Icon = icon;
        IconSize = iconSize;
        Offset = offset;
        Enabled = enabled;
        Shape = shape;
        Color = color;
        IconColor = iconColor;
        EnableFeedback = enableFeedback;
        Constraints = constraints;
        Position = position;
        ClipBehavior = clipBehavior;
        UseRootNavigator = useRootNavigator;
        PopUpAnimationStyle = popUpAnimationStyle;
        RouteSettings = routeSettings;
        Style = style;
        RequestFocus = requestFocus;
    }

    public PopupMenuItemBuilder<T> ItemBuilder { get; }
    public T? InitialValue { get; }
    public Action? OnOpened { get; }
    public Action<T>? OnSelected { get; }
    public Action? OnCanceled { get; }
    public string? Tooltip { get; }
    public double? Elevation { get; }
    public Color? ShadowColor { get; }
    public Color? SurfaceTintColor { get; }
    public EdgeInsetsGeometry Padding { get; }
    public EdgeInsetsGeometry? MenuPadding { get; }
    public Widget? Child { get; }
    public BorderRadius? BorderRadius { get; }
    public double? SplashRadius { get; }
    public Widget? Icon { get; }
    public double? IconSize { get; }
    public Offset Offset { get; }
    public bool Enabled { get; }
    public ShapeBorder? Shape { get; }
    public Color? Color { get; }
    public Color? IconColor { get; }
    public bool? EnableFeedback { get; }
    public BoxConstraints? Constraints { get; }
    public PopupMenuPosition? Position { get; }
    public Clip ClipBehavior { get; }
    public bool UseRootNavigator { get; }
    public AnimationStyle? PopUpAnimationStyle { get; }
    public RouteSettings? RouteSettings { get; }
    public ButtonStyle? Style { get; }
    public bool? RequestFocus { get; }

    public override State CreateState() => new PopupMenuButtonState<T>();
}

/// <summary>The <see cref="State"/> for a <see cref="PopupMenuButton{T}"/>.</summary>
public class PopupMenuButtonState<T> : State<PopupMenuButton<T>>
{
    private bool _isMenuExpanded;

    // Cache the last known button position to handle cases when button is scrolled off-screen.
    private RelativeRect? _lastPosition;

    // Cache theme data and render objects.
    private PopupMenuThemeData _popupMenuTheme = null!;
    private RenderBox? _cachedButtonRenderBox;
    private RenderBox? _cachedOverlayRenderBox;

    public override void DidChangeDependencies()
    {
        base.DidChangeDependencies();
        UpdateCachedObjects();
    }

    private void UpdateCachedObjects()
    {
        if (!Mounted)
        {
            return;
        }

        _popupMenuTheme = PopupMenuTheme.Of(Context);
        if (Context.FindRenderObject() is RenderBox button)
        {
            _cachedButtonRenderBox = button;
        }

        try
        {
            NavigatorState navigator = Navigator.Of(Context, rootNavigator: Widget.UseRootNavigator);
            if (navigator.Overlay?.Context.FindRenderObject() is RenderBox overlay)
            {
                _cachedOverlayRenderBox = overlay;
            }
        }
        catch (Exception)
        {
            // Dart's `catch (e)`: Navigator.Of throws when no navigator encloses the button.
            _cachedButtonRenderBox = null;
            _cachedOverlayRenderBox = null;
        }
    }

    private RelativeRect GetDefaultPosition(BoxConstraints constraints) =>
        _lastPosition ?? RelativeRect.FromSize(Rect.Zero, constraints.Biggest);

    private RelativeRect PositionBuilder(BuildContext context, BoxConstraints constraints)
    {
        if (!Mounted)
        {
            // When the route is displayed, the `PositionBuilder` closure is stored. Even after the button has been
            // unmounted and the context becomes invalid, the route might keep displaying, and `PositionBuilder` must
            // continue to work in that case.
            return GetDefaultPosition(constraints);
        }

        // Use cached render objects if available.
        RenderBox? button = _cachedButtonRenderBox;
        RenderBox? overlay = _cachedOverlayRenderBox;

        // Check if cached render objects are available and still attached.
        if (button is null || overlay is null || !button.Attached || !overlay.Attached)
        {
            // Render objects are not available or detached, return cached position or default.
            return GetDefaultPosition(constraints);
        }

        PopupMenuPosition popupMenuPosition =
            Widget.Position ?? _popupMenuTheme.Position ?? PopupMenuPosition.Over;
        Offset offset = Widget.Offset;
        if (popupMenuPosition == PopupMenuPosition.Under)
        {
            offset = new Offset(0.0, button.Size.Height) + Widget.Offset;
            if (Widget.Child is null)
            {
                // Remove the padding of the icon button.
                offset -= new Offset(0.0, Widget.Padding.Vertical / 2);
            }
        }

        RelativeRect position = RelativeRect.FromRect(
            Rect.FromPoints(
                button.LocalToGlobal(offset, ancestor: overlay),
                button.LocalToGlobal(button.Size.BottomRight(Offset.Zero) + offset, ancestor: overlay)),
            Offset.Zero & overlay.Size);
        _lastPosition = position;
        return position;
    }

    /// <summary>
    /// Shows a popup menu with the items supplied to <see cref="PopupMenuButton{T}.ItemBuilder"/> at the position of
    /// the button.
    /// </summary>
    public void ShowButtonMenu()
    {
        // Ensure cached render objects are initialized
        UpdateCachedObjects();

        IReadOnlyList<PopupMenuEntry> items = Widget.ItemBuilder(Context);

        // Only show the menu if there is something to show
        if (items.Count == 0)
        {
            return;
        }

        Widget.OnOpened?.Invoke();
        SetState(() => _isMenuExpanded = true);
        PopupMenuRoute<T> route = PopupMenus.PushMenu(
            context: Context,
            items: items,
            position: null,
            positionBuilder: PositionBuilder,
            initialValue: Widget.InitialValue,
            elevation: Widget.Elevation,
            shadowColor: Widget.ShadowColor,
            surfaceTintColor: Widget.SurfaceTintColor,
            semanticLabel: null,
            shape: Widget.Shape,
            menuPadding: Widget.MenuPadding,
            color: Widget.Color,
            useRootNavigator: Widget.UseRootNavigator,
            constraints: Widget.Constraints,
            clipBehavior: Widget.ClipBehavior,
            routeSettings: Widget.RouteSettings,
            popUpAnimationStyle: Widget.PopUpAnimationStyle,
            requestFocus: Widget.RequestFocus);
        EventLoop.RunAsync(async () =>
        {
            object? newValue = await route.Popped;
            // Dart's `then` always runs as a microtask. This continuation may run inline, inside the pop itself, while
            // the navigator still refuses the new routes that the callbacks may push.
            EventLoop.ScheduleMicrotask(() => HandleMenuResult(newValue));
        });
    }

    private void HandleMenuResult(object? newValue)
    {
        if (!Mounted)
        {
            return;
        }

        SetState(() => _isMenuExpanded = false);
        if (newValue is null)
        {
            Widget.OnCanceled?.Invoke();
            return;
        }

        Widget.OnSelected?.Invoke((T)newValue);
    }

    private bool CanRequestFocus =>
        (MediaQuery.MaybeNavigationModeOf(Context) ?? NavigationMode.Traditional) switch
        {
            NavigationMode.Directional => true,
            _ => Widget.Enabled,
        };

    public override Widget Build(BuildContext context)
    {
        IconThemeData iconTheme = IconTheme.Of(context);
        PopupMenuThemeData popupMenuTheme = PopupMenuTheme.Of(context);
        bool enableFeedback = Widget.EnableFeedback ?? popupMenuTheme.EnableFeedback ?? true;

        DebugAssertions.Assert(MaterialDebug.DebugCheckHasMaterialLocalizations(context));

        if (Widget.Child is not null)
        {
            Widget result = new Tooltip(
                message: Widget.Tooltip ?? MaterialLocalizations.Of(context).ShowMenuTooltip,
                child: new InkWell(
                    borderRadius: Widget.BorderRadius,
                    onTap: Widget.Enabled ? ShowButtonMenu : null,
                    canRequestFocus: CanRequestFocus,
                    radius: Widget.SplashRadius,
                    enableFeedback: enableFeedback,
                    child: Widget.Child));
            MaterialTapTargetSize tapTargetSize = Widget.Style?.TapTargetSize ?? MaterialTapTargetSize.ShrinkWrap;
            if (tapTargetSize == MaterialTapTargetSize.Padded)
            {
                result = new ConstrainedBox(
                    constraints: new BoxConstraints(
                        MinWidth: WidgetConstants.MinInteractiveDimension,
                        MinHeight: WidgetConstants.MinInteractiveDimension),
                    child: result);
            }

            // The button semantics are added here rather than by the InkWell so that assistive technologies describe
            // the popup menu button the same way regardless of whether it is built from Child or from Icon, in which
            // case the semantics come from the IconButton.
            return new Semantics(
                button: true,
                enabled: Widget.Enabled,
                expanded: _isMenuExpanded,
                child: result);
        }

        return new Semantics(
            child: new IconButton(
                key: StandardComponentType.MoreButton.Key(),
                icon: new Semantics(
                    expanded: _isMenuExpanded,
                    child: Widget.Icon ?? new Icon(Icons.Adaptive.More)),
                padding: Widget.Padding,
                splashRadius: Widget.SplashRadius,
                iconSize: Widget.IconSize ?? popupMenuTheme.IconSize ?? iconTheme.Size,
                color: Widget.IconColor ?? popupMenuTheme.IconColor ?? iconTheme.Color,
                tooltip: Widget.Tooltip ?? MaterialLocalizations.Of(context).ShowMenuTooltip,
                onPressed: Widget.Enabled ? ShowButtonMenu : null,
                enableFeedback: enableFeedback,
                style: Widget.Style));
    }
}

/// <summary>
/// The cursor of a menu item's <see cref="InkWell"/>, which resolves it against <see cref="WidgetState.Disabled"/>,
/// <see cref="WidgetState.Hovered"/> and <see cref="WidgetState.Focused"/>.
/// </summary>
internal sealed class PopupMenuEffectiveMouseCursor(
    MouseCursor? widgetCursor,
    IWidgetStateProperty<MouseCursor?>? themeCursor)
    : WidgetStateMouseCursor("WidgetStateMouseCursor(PopupMenuItemState)")
{
    public override MouseCursor Resolve(IReadOnlySet<WidgetState> states) =>
        WidgetStateProperty<MouseCursor?>.ResolveAs(widgetCursor, states)
        ?? themeCursor?.Resolve(states)
        ?? AdaptiveClickable.Resolve(states);
}

/// <summary>Dart's <c>_PopupMenuDefaultsM2</c> and the generated <c>_PopupMenuDefaultsM3</c>.</summary>
internal static class PopupMenuDefaults
{
    public static readonly EdgeInsets M2MenuItemPadding = EdgeInsets.Symmetric(horizontal: 16.0);

    public static readonly EdgeInsets M3MenuItemPadding = EdgeInsets.Symmetric(horizontal: 12.0);

    public static PopupMenuThemeData For(ThemeData theme) => theme.UseMaterial3 ? M3(theme) : M2(theme);

    public static PopupMenuThemeData M2(ThemeData theme) => new(
        Elevation: 8.0,
        TextStyle: theme.TextTheme.TitleMedium,
        MenuPadding: EdgeInsets.Symmetric(vertical: 8.0));

    public static PopupMenuThemeData M3(ThemeData theme)
    {
        ColorScheme colors = theme.ColorScheme;
        return new PopupMenuThemeData(
            Elevation: 3.0,
            LabelTextStyle: WidgetStateProperty<TextStyle?>.ResolveWith(states => theme.TextTheme.LabelLarge!.Apply(
                color: states.Contains(WidgetState.Disabled) ? colors.OnSurface.WithOpacity(0.38) : colors.OnSurface)),
            Color: colors.SurfaceContainer,
            ShadowColor: colors.Shadow,
            SurfaceTintColor: Colors.Transparent,
            Shape: new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(4.0))),
            MenuPadding: EdgeInsets.Symmetric(vertical: 8.0));
    }
}
