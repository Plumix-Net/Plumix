using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/navigation_drawer.dart

/// <summary>Material Design Navigation Drawer component.</summary>
public sealed class NavigationDrawer : StatelessWidget
{
    public NavigationDrawer(
        IReadOnlyList<Widget> children,
        Widget? header = null,
        Widget? footer = null,
        Color? backgroundColor = null,
        Color? shadowColor = null,
        Color? surfaceTintColor = null,
        double? elevation = null,
        Color? indicatorColor = null,
        ShapeBorder? indicatorShape = null,
        Action<int>? onDestinationSelected = null,
        int? selectedIndex = 0,
        EdgeInsetsGeometry? tilePadding = null,
        Key? key = null) : base(key)
    {
        Children = children ?? throw new ArgumentNullException(nameof(children));
        Header = header;
        Footer = footer;
        BackgroundColor = backgroundColor;
        ShadowColor = shadowColor;
        SurfaceTintColor = surfaceTintColor;
        Elevation = elevation;
        IndicatorColor = indicatorColor;
        IndicatorShape = indicatorShape;
        OnDestinationSelected = onDestinationSelected;
        SelectedIndex = selectedIndex;
        TilePadding = tilePadding ?? EdgeInsets.Symmetric(horizontal: 12.0);
    }

    public Color? BackgroundColor { get; }

    public Color? ShadowColor { get; }

    public Color? SurfaceTintColor { get; }

    public double? Elevation { get; }

    public Color? IndicatorColor { get; }

    public ShapeBorder? IndicatorShape { get; }

    /// <summary>
    /// The items in the drawer: <see cref="NavigationDrawerDestination"/>s and, between them, any other widget
    /// (a headline, a divider).
    /// </summary>
    public IReadOnlyList<Widget> Children { get; }

    /// <summary>A widget shown above the scrolling <see cref="Children"/>.</summary>
    public Widget? Header { get; }

    /// <summary>A widget shown below the scrolling <see cref="Children"/>.</summary>
    public Widget? Footer { get; }

    /// <summary>The index of the selected <see cref="NavigationDrawerDestination"/>, or null when none is.</summary>
    public int? SelectedIndex { get; }

    public Action<int>? OnDestinationSelected { get; }

    /// <summary>The padding of each <see cref="NavigationDrawerDestination"/>.</summary>
    public EdgeInsetsGeometry TilePadding { get; }

    public override Widget Build(BuildContext context)
    {
        int totalNumberOfDestinations = Children.OfType<NavigationDrawerDestination>().Count();

        int destinationIndex = 0;
        Widget WrapChild(Widget child, int index) => new SelectableAnimatedBuilder(
            duration: TimeSpan.FromMilliseconds(500),
            isSelected: index == SelectedIndex,
            builder: (_, animation) => new NavigationDrawerDestinationInfo(
                index: index,
                totalNumberOfDestinations: totalNumberOfDestinations,
                selectedAnimation: animation,
                indicatorColor: IndicatorColor,
                indicatorShape: IndicatorShape,
                tilePadding: TilePadding,
                onTap: () => OnDestinationSelected?.Invoke(index),
                child: child));

        var wrappedChildren = new List<Widget>(Children.Count);
        foreach (Widget child in Children)
        {
            wrappedChildren.Add(child is NavigationDrawerDestination ? WrapChild(child, destinationIndex++) : child);
        }

        NavigationDrawerThemeData navigationDrawerTheme = NavigationDrawerTheme.Of(context);

        return new Drawer(
            backgroundColor: BackgroundColor ?? navigationDrawerTheme.BackgroundColor,
            shadowColor: ShadowColor ?? navigationDrawerTheme.ShadowColor,
            surfaceTintColor: SurfaceTintColor ?? navigationDrawerTheme.SurfaceTintColor,
            elevation: Elevation ?? navigationDrawerTheme.Elevation,
            child: new SafeArea(
                bottom: false,
                child: new Column(children:
                [
                    .. Header is not null ? (Widget[])[Header] : [],
                    new Expanded(child: new Material(
                        type: MaterialType.Transparency,
                        child: new ListView(children: wrappedChildren))),
                    .. Footer is not null ? (Widget[])[Footer] : [],
                ])));
    }
}

/// <summary>A Material Design <see cref="NavigationDrawer"/> destination: an icon and a label.</summary>
public sealed class NavigationDrawerDestination : StatelessWidget
{
    private static readonly HashSet<WidgetState> SelectedState = [WidgetState.Selected];
    private static readonly HashSet<WidgetState> UnselectedState = [];
    private static readonly HashSet<WidgetState> DisabledState = [WidgetState.Disabled];

    public NavigationDrawerDestination(
        Widget icon,
        Widget label,
        Color? backgroundColor = null,
        Widget? selectedIcon = null,
        bool enabled = true,
        Key? key = null) : base(key)
    {
        Icon = icon ?? throw new ArgumentNullException(nameof(icon));
        Label = label ?? throw new ArgumentNullException(nameof(label));
        BackgroundColor = backgroundColor;
        SelectedIcon = selectedIcon;
        Enabled = enabled;
    }

    /// <summary>The color painted behind the destination.</summary>
    public Color? BackgroundColor { get; }

    public Widget Icon { get; }

    /// <summary>The optional widget displayed instead of <see cref="Icon"/> when the destination is selected.</summary>
    public Widget? SelectedIcon { get; }

    public Widget Label { get; }

    /// <summary>Indicates that this destination is selectable.</summary>
    public bool Enabled { get; }

    public override Widget Build(BuildContext context)
    {
        NavigationDrawerThemeData navigationDrawerTheme = NavigationDrawerTheme.Of(context);
        NavigationDrawerThemeData defaults = NavigationDrawerDefaults.M3(Theme.Of(context));

        Animation<double> animation = NavigationDrawerDestinationInfo.Of(context).SelectedAnimation;

        IconThemeData IconThemeFor(HashSet<WidgetState> states) =>
            navigationDrawerTheme.IconTheme?.Resolve(states) ?? defaults.IconTheme!.Resolve(states)!;

        TextStyle LabelStyleFor(HashSet<WidgetState> states) =>
            navigationDrawerTheme.LabelTextStyle?.Resolve(states) ?? defaults.LabelTextStyle!.Resolve(states)!;

        return new NavigationDrawerDestinationBuilder(
            buildIcon: _ =>
            {
                Widget selectedIconWidget = IconTheme.Merge(
                    data: IconThemeFor(Enabled ? SelectedState : DisabledState),
                    child: SelectedIcon ?? Icon);
                Widget unselectedIconWidget = IconTheme.Merge(
                    data: IconThemeFor(Enabled ? UnselectedState : DisabledState),
                    child: Icon);

                return animation.Status.IsForwardOrCompleted() ? selectedIconWidget : unselectedIconWidget;
            },
            buildLabel: _ => new DefaultTextStyle(
                style: animation.Status.IsForwardOrCompleted()
                    ? LabelStyleFor(Enabled ? SelectedState : DisabledState)
                    : LabelStyleFor(Enabled ? UnselectedState : DisabledState),
                child: Label),
            enabled: Enabled,
            backgroundColor: BackgroundColor);
    }
}

/// <summary>
/// Dart's private <c>_NavigationDestinationBuilder</c> of navigation_drawer.dart: builds the ink, the indicator and
/// the semantics around a destination's icon and label.
/// </summary>
internal sealed class NavigationDrawerDestinationBuilder : StatelessWidget
{
    public NavigationDrawerDestinationBuilder(
        WidgetBuilder buildIcon,
        WidgetBuilder buildLabel,
        bool enabled = true,
        Color? backgroundColor = null)
    {
        BuildIcon = buildIcon;
        BuildLabel = buildLabel;
        Enabled = enabled;
        BackgroundColor = backgroundColor;
    }

    public WidgetBuilder BuildIcon { get; }
    public WidgetBuilder BuildLabel { get; }
    public bool Enabled { get; }
    public Color? BackgroundColor { get; }

    public override Widget Build(BuildContext context)
    {
        NavigationDrawerDestinationInfo info = NavigationDrawerDestinationInfo.Of(context);
        NavigationDrawerThemeData navigationDrawerTheme = NavigationDrawerTheme.Of(context);
        NavigationDrawerThemeData defaults = NavigationDrawerDefaults.M3(Theme.Of(context));

        ShapeBorder indicatorShape =
            info.IndicatorShape ?? navigationDrawerTheme.IndicatorShape ?? defaults.IndicatorShape!;
        Size indicatorSize = navigationDrawerTheme.IndicatorSize ?? defaults.IndicatorSize!.Value;

        var inkWell = new InkWell(
            highlightColor: Colors.Transparent,
            onTap: Enabled ? info.OnTap : null,
            customBorder: indicatorShape,
            child: new Stack(
                alignment: Alignment.Center,
                children:
                [
                    new NavigationIndicator(
                        animation: info.SelectedAnimation,
                        color: info.IndicatorColor
                               ?? navigationDrawerTheme.IndicatorColor
                               ?? defaults.IndicatorColor!,
                        shape: indicatorShape,
                        width: indicatorSize.Width,
                        height: indicatorSize.Height),
                    new Row(children:
                    [
                        new SizedBox(width: 16),
                        BuildIcon(context),
                        new SizedBox(width: 12),
                        BuildLabel(context),
                    ]),
                ]));

        Widget destination = new Padding(
            info.TilePadding,
            child: new NavigationDrawerDestinationSemantics(
                child: new SizedBox(
                    height: navigationDrawerTheme.TileHeight ?? defaults.TileHeight,
                    child: inkWell)));

        return BackgroundColor is not null ? new Ink(color: BackgroundColor, child: destination) : destination;
    }
}

/// <summary>Dart's private <c>_NavigationDestinationSemantics</c> of navigation_drawer.dart.</summary>
internal sealed class NavigationDrawerDestinationSemantics : StatelessWidget
{
    public NavigationDrawerDestinationSemantics(Widget child)
    {
        Child = child;
    }

    public Widget Child { get; }

    public override Widget Build(BuildContext context)
    {
        MaterialLocalizations localizations = MaterialLocalizations.Of(context);
        NavigationDrawerDestinationInfo destinationInfo = NavigationDrawerDestinationInfo.Of(context);
        // The StatusTransitionWidgetBuilder makes sure that the semantics update to "selected" when the
        // animation status changes.
        return new StatusTransitionWidgetBuilder(
            animation: destinationInfo.SelectedAnimation,
            builder: (_, child) => new Semantics(
                selected: destinationInfo.SelectedAnimation.Status.IsForwardOrCompleted(),
                container: true,
                child: child),
            child: new Stack(
                alignment: Alignment.Center,
                children:
                [
                    Child,
                    new Semantics(label: localizations.TabLabel(
                        tabIndex: destinationInfo.Index + 1,
                        tabCount: destinationInfo.TotalNumberOfDestinations)),
                ]));
    }
}

/// <summary>
/// Dart's private <c>_NavigationDrawerDestinationInfo</c>: inherited widget for passing data from the
/// <see cref="NavigationDrawer"/> to the descendants.
/// </summary>
internal sealed class NavigationDrawerDestinationInfo : InheritedWidget
{
    public NavigationDrawerDestinationInfo(
        int index,
        int totalNumberOfDestinations,
        Animation<double> selectedAnimation,
        Color? indicatorColor,
        ShapeBorder? indicatorShape,
        Action onTap,
        Widget child,
        EdgeInsetsGeometry tilePadding) : base(child)
    {
        Index = index;
        TotalNumberOfDestinations = totalNumberOfDestinations;
        SelectedAnimation = selectedAnimation;
        IndicatorColor = indicatorColor;
        IndicatorShape = indicatorShape;
        OnTap = onTap;
        TilePadding = tilePadding;
    }

    public int Index { get; }
    public int TotalNumberOfDestinations { get; }
    public Animation<double> SelectedAnimation { get; }
    public Color? IndicatorColor { get; }
    public ShapeBorder? IndicatorShape { get; }
    public Action OnTap { get; }
    public EdgeInsetsGeometry TilePadding { get; }

    public static NavigationDrawerDestinationInfo Of(BuildContext context)
    {
        NavigationDrawerDestinationInfo? result =
            context.DependOnInheritedWidgetOfExactType<NavigationDrawerDestinationInfo>();
        DebugAssertions.Assert(
            result is not null,
            "Navigation destinations need a _NavigationDrawerDestinationInfo parent, "
            + "which is usually provided by NavigationDrawer.");
        return result!;
    }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget)
    {
        var old = (NavigationDrawerDestinationInfo)oldWidget;
        return Index != old.Index
               || TotalNumberOfDestinations != old.TotalNumberOfDestinations
               || !ReferenceEquals(SelectedAnimation, old.SelectedAnimation)
               || OnTap != old.OnTap;
    }
}

/// <summary>Dart's private <c>_NavigationDrawerDefaultsM3</c>.</summary>
internal static class NavigationDrawerDefaults
{
    public static NavigationDrawerThemeData M3(ThemeData theme)
    {
        ColorScheme colors = theme.ColorScheme;

        Color ContentColor(IReadOnlySet<WidgetState> states) => states.Contains(WidgetState.Disabled)
            ? colors.OnSurfaceVariant.WithOpacity(0.38)
            : states.Contains(WidgetState.Selected)
                ? colors.OnSecondaryContainer
                : colors.OnSurfaceVariant;

        return new NavigationDrawerThemeData(
            Elevation: 1.0,
            TileHeight: 56.0,
            IndicatorShape: new StadiumBorder(),
            IndicatorSize: new Size(336.0, 56.0),
            BackgroundColor: colors.SurfaceContainerLow,
            SurfaceTintColor: Colors.Transparent,
            ShadowColor: Colors.Transparent,
            IndicatorColor: colors.SecondaryContainer,
            IconTheme: WidgetStateProperty<IconThemeData?>.ResolveWith(states =>
                new IconThemeData(Size: 24.0, Color: ContentColor(states))),
            LabelTextStyle: WidgetStateProperty<TextStyle?>.ResolveWith(states =>
                theme.TextTheme.LabelLarge.Apply(color: ContentColor(states))));
    }
}
