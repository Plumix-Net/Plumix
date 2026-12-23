using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/app_bar.dart (and generated/app_bar_defaults_m3.g.dart)

/// <summary>Dart's private <c>_SliverAppVariant</c>.</summary>
internal enum SliverAppVariant
{
    Small,
    Medium,
    Large,
}

/// <summary>A Material Design app bar that integrates with a <see cref="CustomScrollView"/>.</summary>
public class SliverAppBar : StatefulWidget
{
    public SliverAppBar(
        Widget? leading = null,
        bool automaticallyImplyLeading = true,
        Widget? title = null,
        IReadOnlyList<Widget>? actions = null,
        bool automaticallyImplyActions = true,
        Widget? flexibleSpace = null,
        IPreferredSizeWidget? bottom = null,
        double? elevation = null,
        double? scrolledUnderElevation = null,
        Color? shadowColor = null,
        Color? surfaceTintColor = null,
        bool forceElevated = false,
        Color? backgroundColor = null,
        Color? foregroundColor = null,
        IconThemeData? iconTheme = null,
        IconThemeData? actionsIconTheme = null,
        bool primary = true,
        bool? centerTitle = null,
        bool excludeHeaderSemantics = false,
        double? titleSpacing = null,
        double? collapsedHeight = null,
        double? expandedHeight = null,
        bool floating = false,
        bool pinned = false,
        bool snap = false,
        bool stretch = false,
        double stretchTriggerOffset = 100,
        Func<Task>? onStretchTrigger = null,
        ShapeBorder? shape = null,
        double toolbarHeight = MaterialConstants.ToolbarHeight,
        double? leadingWidth = null,
        TextStyle? toolbarTextStyle = null,
        TextStyle? titleTextStyle = null,
        SystemUiOverlayStyle? systemOverlayStyle = null,
        bool forceMaterialTransparency = false,
        bool useDefaultSemanticsOrder = true,
        Clip? clipBehavior = null,
        EdgeInsetsGeometry? actionsPadding = null,
        Key? key = null) : this(
        SliverAppVariant.Small, leading, automaticallyImplyLeading, title, actions,
        automaticallyImplyActions, flexibleSpace, bottom, elevation, scrolledUnderElevation,
        shadowColor, surfaceTintColor, forceElevated, backgroundColor, foregroundColor, iconTheme,
        actionsIconTheme, primary, centerTitle, excludeHeaderSemantics, titleSpacing, collapsedHeight,
        expandedHeight, floating, pinned, snap, stretch, stretchTriggerOffset, onStretchTrigger,
        shape, toolbarHeight, leadingWidth, toolbarTextStyle, titleTextStyle, systemOverlayStyle,
        forceMaterialTransparency, useDefaultSemanticsOrder, clipBehavior, actionsPadding, key)
    {
    }

    private SliverAppBar(
        SliverAppVariant variant,
        Widget? leading,
        bool automaticallyImplyLeading,
        Widget? title,
        IReadOnlyList<Widget>? actions,
        bool automaticallyImplyActions,
        Widget? flexibleSpace,
        IPreferredSizeWidget? bottom,
        double? elevation,
        double? scrolledUnderElevation,
        Color? shadowColor,
        Color? surfaceTintColor,
        bool forceElevated,
        Color? backgroundColor,
        Color? foregroundColor,
        IconThemeData? iconTheme,
        IconThemeData? actionsIconTheme,
        bool primary,
        bool? centerTitle,
        bool excludeHeaderSemantics,
        double? titleSpacing,
        double? collapsedHeight,
        double? expandedHeight,
        bool floating,
        bool pinned,
        bool snap,
        bool stretch,
        double stretchTriggerOffset,
        Func<Task>? onStretchTrigger,
        ShapeBorder? shape,
        double toolbarHeight,
        double? leadingWidth,
        TextStyle? toolbarTextStyle,
        TextStyle? titleTextStyle,
        SystemUiOverlayStyle? systemOverlayStyle,
        bool forceMaterialTransparency,
        bool useDefaultSemanticsOrder,
        Clip? clipBehavior,
        EdgeInsetsGeometry? actionsPadding,
        Key? key) : base(key)
    {
        DebugAssertions.Assert(
            floating || !snap,
            "The \"snap\" argument only makes sense for floating app bars.");
        DebugAssertions.Assert(stretchTriggerOffset > 0.0);
        DebugAssertions.Assert(
            collapsedHeight is null || collapsedHeight >= toolbarHeight,
            "The \"collapsedHeight\" argument has to be larger than or equal to [toolbarHeight].");

        Variant = variant;
        Title = title;
        Leading = leading;
        AutomaticallyImplyLeading = automaticallyImplyLeading;
        Actions = actions;
        AutomaticallyImplyActions = automaticallyImplyActions;
        FlexibleSpace = flexibleSpace;
        Bottom = bottom;
        Elevation = elevation;
        ScrolledUnderElevation = scrolledUnderElevation;
        ShadowColor = shadowColor;
        SurfaceTintColor = surfaceTintColor;
        ForceElevated = forceElevated;
        BackgroundColor = backgroundColor;
        ForegroundColor = foregroundColor;
        IconTheme = iconTheme;
        ActionsIconTheme = actionsIconTheme;
        Primary = primary;
        CenterTitle = centerTitle;
        ExcludeHeaderSemantics = excludeHeaderSemantics;
        TitleSpacing = titleSpacing;
        CollapsedHeight = collapsedHeight;
        ExpandedHeight = expandedHeight;
        Floating = floating;
        Pinned = pinned;
        Snap = snap;
        Stretch = stretch;
        StretchTriggerOffset = stretchTriggerOffset;
        OnStretchTrigger = onStretchTrigger;
        Shape = shape;
        ToolbarHeight = toolbarHeight;
        LeadingWidth = leadingWidth;
        ToolbarTextStyle = toolbarTextStyle;
        TitleTextStyle = titleTextStyle;
        SystemOverlayStyle = systemOverlayStyle;
        ForceMaterialTransparency = forceMaterialTransparency;
        UseDefaultSemanticsOrder = useDefaultSemanticsOrder;
        ClipBehavior = clipBehavior;
        ActionsPadding = actionsPadding;
    }

    public static SliverAppBar Medium(
        Widget? leading = null,
        bool automaticallyImplyLeading = true,
        Widget? title = null,
        IReadOnlyList<Widget>? actions = null,
        bool automaticallyImplyActions = true,
        Widget? flexibleSpace = null,
        IPreferredSizeWidget? bottom = null,
        double? elevation = null,
        double? scrolledUnderElevation = null,
        Color? shadowColor = null,
        Color? surfaceTintColor = null,
        bool forceElevated = false,
        Color? backgroundColor = null,
        Color? foregroundColor = null,
        IconThemeData? iconTheme = null,
        IconThemeData? actionsIconTheme = null,
        bool primary = true,
        bool? centerTitle = null,
        bool excludeHeaderSemantics = false,
        double? titleSpacing = null,
        double? collapsedHeight = null,
        double? expandedHeight = null,
        bool floating = false,
        bool pinned = true,
        bool snap = false,
        bool stretch = false,
        double stretchTriggerOffset = 100,
        Func<Task>? onStretchTrigger = null,
        ShapeBorder? shape = null,
        double toolbarHeight = MediumScrollUnderFlexibleConfig.CollapsedHeight,
        double? leadingWidth = null,
        TextStyle? toolbarTextStyle = null,
        TextStyle? titleTextStyle = null,
        SystemUiOverlayStyle? systemOverlayStyle = null,
        bool forceMaterialTransparency = false,
        bool useDefaultSemanticsOrder = true,
        Clip? clipBehavior = null,
        EdgeInsetsGeometry? actionsPadding = null,
        Key? key = null) => new(
        SliverAppVariant.Medium, leading, automaticallyImplyLeading, title, actions,
        automaticallyImplyActions, flexibleSpace, bottom, elevation, scrolledUnderElevation,
        shadowColor, surfaceTintColor, forceElevated, backgroundColor, foregroundColor, iconTheme,
        actionsIconTheme, primary, centerTitle, excludeHeaderSemantics, titleSpacing, collapsedHeight,
        expandedHeight, floating, pinned, snap, stretch, stretchTriggerOffset, onStretchTrigger,
        shape, toolbarHeight, leadingWidth, toolbarTextStyle, titleTextStyle, systemOverlayStyle,
        forceMaterialTransparency, useDefaultSemanticsOrder, clipBehavior, actionsPadding, key);

    public static SliverAppBar Large(
        Widget? leading = null,
        bool automaticallyImplyLeading = true,
        Widget? title = null,
        IReadOnlyList<Widget>? actions = null,
        bool automaticallyImplyActions = true,
        Widget? flexibleSpace = null,
        IPreferredSizeWidget? bottom = null,
        double? elevation = null,
        double? scrolledUnderElevation = null,
        Color? shadowColor = null,
        Color? surfaceTintColor = null,
        bool forceElevated = false,
        Color? backgroundColor = null,
        Color? foregroundColor = null,
        IconThemeData? iconTheme = null,
        IconThemeData? actionsIconTheme = null,
        bool primary = true,
        bool? centerTitle = null,
        bool excludeHeaderSemantics = false,
        double? titleSpacing = null,
        double? collapsedHeight = null,
        double? expandedHeight = null,
        bool floating = false,
        bool pinned = true,
        bool snap = false,
        bool stretch = false,
        double stretchTriggerOffset = 100,
        Func<Task>? onStretchTrigger = null,
        ShapeBorder? shape = null,
        double toolbarHeight = LargeScrollUnderFlexibleConfig.CollapsedHeight,
        double? leadingWidth = null,
        TextStyle? toolbarTextStyle = null,
        TextStyle? titleTextStyle = null,
        SystemUiOverlayStyle? systemOverlayStyle = null,
        bool forceMaterialTransparency = false,
        bool useDefaultSemanticsOrder = true,
        Clip? clipBehavior = null,
        EdgeInsetsGeometry? actionsPadding = null,
        Key? key = null) => new(
        SliverAppVariant.Large, leading, automaticallyImplyLeading, title, actions,
        automaticallyImplyActions, flexibleSpace, bottom, elevation, scrolledUnderElevation,
        shadowColor, surfaceTintColor, forceElevated, backgroundColor, foregroundColor, iconTheme,
        actionsIconTheme, primary, centerTitle, excludeHeaderSemantics, titleSpacing, collapsedHeight,
        expandedHeight, floating, pinned, snap, stretch, stretchTriggerOffset, onStretchTrigger,
        shape, toolbarHeight, leadingWidth, toolbarTextStyle, titleTextStyle, systemOverlayStyle,
        forceMaterialTransparency, useDefaultSemanticsOrder, clipBehavior, actionsPadding, key);

    // Dart's private `_variant`.
    internal SliverAppVariant Variant { get; }

    public Widget? Title { get; }

    public Widget? Leading { get; }

    public bool AutomaticallyImplyLeading { get; }

    public IReadOnlyList<Widget>? Actions { get; }

    public bool AutomaticallyImplyActions { get; }

    public Widget? FlexibleSpace { get; }

    public IPreferredSizeWidget? Bottom { get; }

    public double? Elevation { get; }

    public double? ScrolledUnderElevation { get; }

    public Color? ShadowColor { get; }

    public Color? SurfaceTintColor { get; }

    public bool ForceElevated { get; }

    public Color? BackgroundColor { get; }

    public Color? ForegroundColor { get; }

    public IconThemeData? IconTheme { get; }

    public IconThemeData? ActionsIconTheme { get; }

    public bool Primary { get; }

    public bool? CenterTitle { get; }

    public bool ExcludeHeaderSemantics { get; }

    public double? TitleSpacing { get; }

    public double? CollapsedHeight { get; }

    public double? ExpandedHeight { get; }

    public bool Floating { get; }

    public bool Pinned { get; }

    public bool Snap { get; }

    public bool Stretch { get; }

    public double StretchTriggerOffset { get; }

    public Func<Task>? OnStretchTrigger { get; }

    public ShapeBorder? Shape { get; }

    public double ToolbarHeight { get; }

    public double? LeadingWidth { get; }

    public TextStyle? ToolbarTextStyle { get; }

    public TextStyle? TitleTextStyle { get; }

    public SystemUiOverlayStyle? SystemOverlayStyle { get; }

    public bool ForceMaterialTransparency { get; }

    public bool UseDefaultSemanticsOrder { get; }

    public Clip? ClipBehavior { get; }

    public EdgeInsetsGeometry? ActionsPadding { get; }

    public override State CreateState() => new SliverAppBarState();
}

/// <summary>
/// Dart's private <c>_SliverAppBarState</c>. It is only stateful because it owns the ticker provider used by the
/// floating app bar's snap animation (through <see cref="FloatingHeaderSnapConfiguration"/>).
/// </summary>
internal sealed class SliverAppBarState : State<SliverAppBar>
{
    private FloatingHeaderSnapConfiguration? _snapConfiguration;
    private OverScrollHeaderStretchConfiguration? _stretchConfiguration;
    private PersistentHeaderShowOnScreenConfiguration? _showOnScreenConfiguration;

    private void UpdateSnapConfiguration()
    {
        _snapConfiguration = Widget.Snap && Widget.Floating
            ? new FloatingHeaderSnapConfiguration(
                curve: Curves.EaseOut,
                duration: TimeSpan.FromMilliseconds(200))
            : null;
        _showOnScreenConfiguration = Widget.Floating && Widget.Snap
            ? new PersistentHeaderShowOnScreenConfiguration(minShowOnScreenExtent: double.PositiveInfinity)
            : null;
    }

    private void UpdateStretchConfiguration()
    {
        _stretchConfiguration = Widget.Stretch
            ? new OverScrollHeaderStretchConfiguration(
                stretchTriggerOffset: Widget.StretchTriggerOffset,
                onStretchTrigger: Widget.OnStretchTrigger)
            : null;
    }

    public override void InitState()
    {
        base.InitState();
        UpdateSnapConfiguration();
        UpdateStretchConfiguration();
    }

    public override void DidUpdateWidget(SliverAppBar oldWidget)
    {
        base.DidUpdateWidget(oldWidget);
        if (Widget.Snap != oldWidget.Snap || Widget.Floating != oldWidget.Floating)
        {
            UpdateSnapConfiguration();
        }

        if (Widget.Stretch != oldWidget.Stretch)
        {
            UpdateStretchConfiguration();
        }
    }

    public override Widget Build(BuildContext context)
    {
        DebugAssertions.Assert(!Widget.Primary || WidgetsDebug.DebugCheckHasMediaQuery(context));
        double bottomHeight = Widget.Bottom?.PreferredSize.Height ?? 0.0;
        double topPadding = Widget.Primary ? MediaQuery.PaddingOf(context).Top : 0.0;
        double collapsedHeight = Widget is { Pinned: true, Floating: true, Bottom: not null }
            ? (Widget.CollapsedHeight ?? 0.0) + bottomHeight + topPadding
            : (Widget.CollapsedHeight ?? Widget.ToolbarHeight) + bottomHeight + topPadding;
        double? effectiveExpandedHeight;
        double effectiveCollapsedHeight;
        Widget? effectiveFlexibleSpace;
        switch (Widget.Variant)
        {
            case SliverAppVariant.Medium:
                effectiveExpandedHeight =
                    Widget.ExpandedHeight ?? MediumScrollUnderFlexibleConfig.ExpandedHeight + bottomHeight;
                effectiveCollapsedHeight =
                    Widget.CollapsedHeight
                    ?? topPadding + MediumScrollUnderFlexibleConfig.CollapsedHeight + bottomHeight;
                effectiveFlexibleSpace = Widget.FlexibleSpace ?? new ScrollUnderFlexibleSpace(
                    title: Widget.Title,
                    foregroundColor: Widget.ForegroundColor,
                    configBuilder: static configContext => new MediumScrollUnderFlexibleConfig(configContext),
                    titleTextStyle: Widget.TitleTextStyle,
                    bottomHeight: bottomHeight);
                break;
            case SliverAppVariant.Large:
                effectiveExpandedHeight =
                    Widget.ExpandedHeight ?? LargeScrollUnderFlexibleConfig.ExpandedHeight + bottomHeight;
                effectiveCollapsedHeight =
                    Widget.CollapsedHeight
                    ?? topPadding + LargeScrollUnderFlexibleConfig.CollapsedHeight + bottomHeight;
                effectiveFlexibleSpace = Widget.FlexibleSpace ?? new ScrollUnderFlexibleSpace(
                    title: Widget.Title,
                    foregroundColor: Widget.ForegroundColor,
                    configBuilder: static configContext => new LargeScrollUnderFlexibleConfig(configContext),
                    titleTextStyle: Widget.TitleTextStyle,
                    bottomHeight: bottomHeight);
                break;
            default:
                effectiveExpandedHeight = Widget.ExpandedHeight;
                effectiveCollapsedHeight = collapsedHeight;
                effectiveFlexibleSpace = Widget.FlexibleSpace;
                break;
        }

        return MediaQuery.RemovePadding(
            context: context,
            removeBottom: true,
            child: new SliverPersistentHeader(
                floating: Widget.Floating,
                pinned: Widget.Pinned,
                @delegate: new SliverAppBarDelegate(
                    vsync: this,
                    snapConfiguration: _snapConfiguration,
                    stretchConfiguration: _stretchConfiguration,
                    showOnScreenConfiguration: _showOnScreenConfiguration)
                {
                    Leading = Widget.Leading,
                    AutomaticallyImplyLeading = Widget.AutomaticallyImplyLeading,
                    Title = Widget.Title,
                    Actions = Widget.Actions,
                    AutomaticallyImplyActions = Widget.AutomaticallyImplyActions,
                    FlexibleSpace = effectiveFlexibleSpace,
                    Bottom = Widget.Bottom,
                    Elevation = Widget.Elevation,
                    ScrolledUnderElevation = Widget.ScrolledUnderElevation,
                    ShadowColor = Widget.ShadowColor,
                    SurfaceTintColor = Widget.SurfaceTintColor,
                    ForceElevated = Widget.ForceElevated,
                    BackgroundColor = Widget.BackgroundColor,
                    ForegroundColor = Widget.ForegroundColor,
                    IconTheme = Widget.IconTheme,
                    ActionsIconTheme = Widget.ActionsIconTheme,
                    Primary = Widget.Primary,
                    CenterTitle = Widget.CenterTitle,
                    ExcludeHeaderSemantics = Widget.ExcludeHeaderSemantics,
                    TitleSpacing = Widget.TitleSpacing,
                    ExpandedHeight = effectiveExpandedHeight,
                    CollapsedHeight = effectiveCollapsedHeight,
                    TopPadding = topPadding,
                    Floating = Widget.Floating,
                    Pinned = Widget.Pinned,
                    Shape = Widget.Shape,
                    ToolbarHeight = Widget.ToolbarHeight,
                    LeadingWidth = Widget.LeadingWidth,
                    ToolbarTextStyle = Widget.ToolbarTextStyle,
                    TitleTextStyle = Widget.TitleTextStyle,
                    SystemOverlayStyle = Widget.SystemOverlayStyle,
                    ForceMaterialTransparency = Widget.ForceMaterialTransparency,
                    UseDefaultSemanticsOrder = Widget.UseDefaultSemanticsOrder,
                    ClipBehavior = Widget.ClipBehavior,
                    Variant = Widget.Variant,
                    AccessibleNavigation = MediaQuery.Of(context).AccessibleNavigation,
                    ActionsPadding = Widget.ActionsPadding,
                }));
    }
}

/// <summary>Dart's private <c>_SliverAppBarDelegate</c>.</summary>
internal sealed class SliverAppBarDelegate(
    ITickerProvider vsync,
    FloatingHeaderSnapConfiguration? snapConfiguration,
    OverScrollHeaderStretchConfiguration? stretchConfiguration,
    PersistentHeaderShowOnScreenConfiguration? showOnScreenConfiguration) : SliverPersistentHeaderDelegate
{
    private readonly double _bottomHeight;

    public required Widget? Leading { get; init; }

    public required bool AutomaticallyImplyLeading { get; init; }

    public required Widget? Title { get; init; }

    public required IReadOnlyList<Widget>? Actions { get; init; }

    public required bool AutomaticallyImplyActions { get; init; }

    public required Widget? FlexibleSpace { get; init; }

    public required IPreferredSizeWidget? Bottom
    {
        get;
        init
        {
            field = value;
            _bottomHeight = value?.PreferredSize.Height ?? 0.0;
        }
    }

    public required double? Elevation { get; init; }

    public required double? ScrolledUnderElevation { get; init; }

    public required Color? ShadowColor { get; init; }

    public required Color? SurfaceTintColor { get; init; }

    public required bool ForceElevated { get; init; }

    public required Color? BackgroundColor { get; init; }

    public required Color? ForegroundColor { get; init; }

    public required IconThemeData? IconTheme { get; init; }

    public required IconThemeData? ActionsIconTheme { get; init; }

    public required bool Primary { get; init; }

    public required bool? CenterTitle { get; init; }

    public required bool ExcludeHeaderSemantics { get; init; }

    public required double? TitleSpacing { get; init; }

    public required double? ExpandedHeight { get; init; }

    public required double CollapsedHeight { get; init; }

    public required double TopPadding { get; init; }

    public required bool Floating { get; init; }

    public required bool Pinned { get; init; }

    public required ShapeBorder? Shape { get; init; }

    public required double? ToolbarHeight { get; init; }

    public required double? LeadingWidth { get; init; }

    public required TextStyle? ToolbarTextStyle { get; init; }

    public required TextStyle? TitleTextStyle { get; init; }

    public required SystemUiOverlayStyle? SystemOverlayStyle { get; init; }

    public required bool ForceMaterialTransparency { get; init; }

    public required bool UseDefaultSemanticsOrder { get; init; }

    public required Clip? ClipBehavior { get; init; }

    public required SliverAppVariant Variant { get; init; }

    public required bool AccessibleNavigation { get; init; }

    public required EdgeInsetsGeometry? ActionsPadding { get; init; }

    public override double MinExtent => CollapsedHeight;

    public override double MaxExtent => Math.Max(
        TopPadding + (ExpandedHeight ?? (ToolbarHeight ?? MaterialConstants.ToolbarHeight) + _bottomHeight),
        MinExtent);

    public override ITickerProvider? Vsync { get; } = vsync;

    public override FloatingHeaderSnapConfiguration? SnapConfiguration { get; } = snapConfiguration;

    public override OverScrollHeaderStretchConfiguration? StretchConfiguration { get; } = stretchConfiguration;

    public override PersistentHeaderShowOnScreenConfiguration? ShowOnScreenConfiguration { get; } =
        showOnScreenConfiguration;

    public override Widget Build(BuildContext context, double shrinkOffset, bool overlapsContent)
    {
        // Dart asserts this in the constructor.
        DebugAssertions.Assert(Primary || TopPadding == 0.0);
        double toolbarHeight = ToolbarHeight ?? MaterialConstants.ToolbarHeight;
        double visibleMainHeight = MaxExtent - shrinkOffset - TopPadding;
        double extraToolbarHeight = Math.Max(MinExtent - _bottomHeight - TopPadding - toolbarHeight, 0.0);
        double visibleToolbarHeight = visibleMainHeight - _bottomHeight - extraToolbarHeight;

        bool isScrolledUnder =
            overlapsContent || ForceElevated || (Pinned && shrinkOffset > MaxExtent - MinExtent);
        bool isPinnedWithOpacityFade = Pinned && Floating && Bottom is not null && extraToolbarHeight == 0.0;
        double toolbarOpacity = !AccessibleNavigation && (!Pinned || isPinnedWithOpacityFade)
            ? CurveFormat.ClampDouble(visibleToolbarHeight / toolbarHeight, 0.0, 1.0)
            : 1.0;
        Widget? effectiveTitle = Variant switch
        {
            SliverAppVariant.Small => Title,
            _ => new AnimatedOpacity(
                opacity: isScrolledUnder ? 1 : 0,
                duration: TimeSpan.FromMilliseconds(500),
                curve: new Cubic(0.2, 0.0, 0.0, 1.0),
                child: Title),
        };

        return FlexibleSpaceBar.CreateSettings(
            minExtent: MinExtent,
            maxExtent: MaxExtent,
            currentExtent: Math.Max(MinExtent, MaxExtent - shrinkOffset),
            toolbarOpacity: toolbarOpacity,
            isScrolledUnder: isScrolledUnder,
            hasLeading: Leading is not null || AutomaticallyImplyLeading,
            child: new AppBar(
                clipBehavior: ClipBehavior,
                leading: Leading,
                automaticallyImplyLeading: AutomaticallyImplyLeading,
                title: effectiveTitle,
                actions: Actions,
                automaticallyImplyActions: AutomaticallyImplyActions,
                flexibleSpace: Title is null && FlexibleSpace is not null && !ExcludeHeaderSemantics
                    ? new Semantics(header: true, child: FlexibleSpace)
                    : FlexibleSpace,
                bottom: Bottom,
                elevation: isScrolledUnder ? Elevation : 0.0,
                scrolledUnderElevation: ScrolledUnderElevation,
                shadowColor: ShadowColor,
                surfaceTintColor: SurfaceTintColor,
                backgroundColor: BackgroundColor,
                foregroundColor: ForegroundColor,
                iconTheme: IconTheme,
                actionsIconTheme: ActionsIconTheme,
                primary: Primary,
                centerTitle: CenterTitle,
                excludeHeaderSemantics: ExcludeHeaderSemantics,
                titleSpacing: TitleSpacing,
                shape: Shape,
                toolbarOpacity: toolbarOpacity,
                bottomOpacity: Pinned
                    ? 1.0
                    : CurveFormat.ClampDouble(visibleMainHeight / _bottomHeight, 0.0, 1.0),
                toolbarHeight: ToolbarHeight,
                leadingWidth: LeadingWidth,
                toolbarTextStyle: ToolbarTextStyle,
                titleTextStyle: TitleTextStyle,
                systemOverlayStyle: SystemOverlayStyle,
                forceMaterialTransparency: ForceMaterialTransparency,
                useDefaultSemanticsOrder: UseDefaultSemanticsOrder,
                actionsPadding: ActionsPadding));
    }

    public override bool ShouldRebuild(SliverPersistentHeaderDelegate oldDelegate)
    {
        var old = (SliverAppBarDelegate)oldDelegate;
        return !Equals(Leading, old.Leading)
            || AutomaticallyImplyLeading != old.AutomaticallyImplyLeading
            || !Equals(Title, old.Title)
            || !Equals(Actions, old.Actions)
            || AutomaticallyImplyActions != old.AutomaticallyImplyActions
            || !Equals(FlexibleSpace, old.FlexibleSpace)
            || !Equals(Bottom, old.Bottom)
            || _bottomHeight != old._bottomHeight
            || Elevation != old.Elevation
            || !Equals(ShadowColor, old.ShadowColor)
            || ForceElevated != old.ForceElevated
            || !Equals(BackgroundColor, old.BackgroundColor)
            || !Equals(ForegroundColor, old.ForegroundColor)
            || !Equals(IconTheme, old.IconTheme)
            || !Equals(ActionsIconTheme, old.ActionsIconTheme)
            || Primary != old.Primary
            || CenterTitle != old.CenterTitle
            || TitleSpacing != old.TitleSpacing
            || ExpandedHeight != old.ExpandedHeight
            || TopPadding != old.TopPadding
            || Floating != old.Floating
            || Pinned != old.Pinned
            || ToolbarHeight != old.ToolbarHeight
            || LeadingWidth != old.LeadingWidth
            || !Equals(ToolbarTextStyle, old.ToolbarTextStyle)
            || !Equals(TitleTextStyle, old.TitleTextStyle)
            || !Equals(SystemOverlayStyle, old.SystemOverlayStyle)
            || ForceMaterialTransparency != old.ForceMaterialTransparency
            || UseDefaultSemanticsOrder != old.UseDefaultSemanticsOrder
            || AccessibleNavigation != old.AccessibleNavigation
            || !Equals(ActionsPadding, old.ActionsPadding)
            || !Equals(Vsync, old.Vsync)
            || !Equals(SnapConfiguration, old.SnapConfiguration)
            || !Equals(StretchConfiguration, old.StretchConfiguration)
            || !Equals(ShowOnScreenConfiguration, old.ShowOnScreenConfiguration);
    }

    public override string ToString() => string.Create(
        System.Globalization.CultureInfo.InvariantCulture,
        $"{Diagnostics.DescribeIdentity(this)}(topPadding: {TopPadding:F1}, bottomHeight: {_bottomHeight:F1}, ...)");
}

/// <summary>
/// Dart's private <c>_ScrollUnderFlexibleSpace</c>: the expanded title of the medium and large app bars.
/// </summary>
internal sealed class ScrollUnderFlexibleSpace(
    Func<BuildContext, ScrollUnderFlexibleConfig> configBuilder,
    double bottomHeight,
    Widget? title = null,
    Color? foregroundColor = null,
    TextStyle? titleTextStyle = null) : StatelessWidget
{
    public Widget? Title { get; } = title;

    public Color? ForegroundColor { get; } = foregroundColor;

    public Func<BuildContext, ScrollUnderFlexibleConfig> ConfigBuilder { get; } = configBuilder;

    public TextStyle? TitleTextStyle { get; } = titleTextStyle;

    public double BottomHeight { get; } = bottomHeight;

    public override Widget Build(BuildContext context)
    {
        AppBarThemeData appBarTheme = AppBarTheme.Of(context);
        AppBarThemeData defaults = AppBarDefaults.Of(context, Theme.Of(context));
        FlexibleSpaceBarSettings settings =
            context.DependOnInheritedWidgetOfExactType<FlexibleSpaceBarSettings>()!;
        ScrollUnderFlexibleConfig config = ConfigBuilder(context);
        DebugAssertions.Assert(
            config.ExpandedTitlePadding.IsNonNegative,
            "The _ExpandedTitleWithPadding widget assumes that the expanded title padding is non-negative. "
            + "Update its implementation to handle negative padding.");

        TextStyle? expandedTextStyle = TitleTextStyle
                                       ?? appBarTheme.TitleTextStyle
                                       ?? config.ExpandedTextStyle?.CopyWith(
                                           color: ForegroundColor
                                                  ?? appBarTheme.ForegroundColor
                                                  ?? defaults.ForegroundColor);

        Widget? expandedTitle = (Title, expandedTextStyle) switch
        {
            (null, _) => null,
            ({ } title, null) => title,
            ({ } title, { } textStyle) => new DefaultTextStyle(style: textStyle, child: title),
        };

        EdgeInsets resolvedTitlePadding = config.ExpandedTitlePadding.Resolve(Directionality.Of(context));
        EdgeInsets expandedTitlePadding = BottomHeight > 0
            ? resolvedTitlePadding.CopyWith(bottom: 0)
            : resolvedTitlePadding;

        // Set maximum text scale factor to [MaxTitleTextScaleFactor] for the title to keep the visual hierarchy the
        // same even with larger font sizes. To opt out, wrap the [Title] widget in a [MediaQuery] widget with a
        // different TextScaler.
        return MediaQuery.WithClampedTextScaling(
            maxScaleFactor: AppBar.MaxTitleTextScaleFactor,
            child: new Column(
                children:
                [
                    new Padding(EdgeInsets.Only(top: settings.MinExtent - BottomHeight)),
                    new Flexible(
                        child: new ClipRect(
                            child: new ExpandedTitleWithPadding(
                                padding: expandedTitlePadding,
                                maxExtent: settings.MaxExtent - settings.MinExtent,
                                child: expandedTitle))),

                    // Reserve space for AppBar.bottom, which is a sibling of this widget, on the parent Stack.
                    .. BottomHeight > 0
                        ? (Widget[])[new Padding(EdgeInsets.Only(bottom: BottomHeight))]
                        : [],
                ]));
    }
}

/// <summary>
/// Dart's private <c>_ExpandedTitleWithPadding</c>: a widget that bottom-start aligns its child (the expanded title
/// widget), and insets the child according to the specified padding.
/// </summary>
/// <remarks>
/// This widget gives the child an infinite max height constraint, and will also attempt to vertically limit the
/// child's bounding box (not including the padding) to within the y range [0, <see cref="MaxExtent"/>], to make sure
/// the child is visible when the app bar is fully expanded.
/// </remarks>
internal sealed class ExpandedTitleWithPadding(
    EdgeInsetsGeometry padding,
    double maxExtent,
    Widget? child = null) : SingleChildRenderObjectWidget(child)
{
    public EdgeInsetsGeometry Padding { get; } = padding;

    public double MaxExtent { get; } = maxExtent;

    public override RenderObject CreateRenderObject(BuildContext context)
    {
        TextDirection textDirection = Directionality.Of(context);
        return new RenderExpandedTitleBox(
            Padding.Resolve(textDirection),
            AlignmentDirectional.BottomStart.Resolve(textDirection),
            MaxExtent,
            null);
    }

    public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
    {
        TextDirection textDirection = Directionality.Of(context);
        var box = (RenderExpandedTitleBox)renderObject;
        box.Padding = Padding.Resolve(textDirection);
        box.TitleAlignment = AlignmentDirectional.BottomStart.Resolve(textDirection);
        box.MaxExtent = MaxExtent;
    }
}

/// <summary>Dart's private <c>_RenderExpandedTitleBox</c>.</summary>
internal sealed class RenderExpandedTitleBox : RenderShiftedBox
{
    private EdgeInsets _padding;
    private Alignment _titleAlignment;
    private double _maxExtent;

    public RenderExpandedTitleBox(EdgeInsets padding, Alignment titleAlignment, double maxExtent, RenderBox? child)
        : base(child)
    {
        _padding = padding;
        _titleAlignment = titleAlignment;
        _maxExtent = maxExtent;
    }

    public EdgeInsets Padding
    {
        get => _padding;
        set
        {
            if (_padding == value)
            {
                return;
            }

            DebugAssertions.Assert(value.IsNonNegative);
            _padding = value;
            MarkNeedsLayout();
        }
    }

    public Alignment TitleAlignment
    {
        get => _titleAlignment;
        set
        {
            if (_titleAlignment == value)
            {
                return;
            }

            _titleAlignment = value;
            MarkNeedsLayout();
        }
    }

    public double MaxExtent
    {
        get => _maxExtent;
        set
        {
            if (_maxExtent == value)
            {
                return;
            }

            _maxExtent = value;
            MarkNeedsLayout();
        }
    }

    protected override double ComputeMaxIntrinsicHeight(double width) => Child is { } child
        ? child.GetMaxIntrinsicHeight(Math.Max(0, width - Padding.Horizontal)) + Padding.Vertical
        : 0.0;

    protected override double ComputeMaxIntrinsicWidth(double height) => Child is { } child
        ? child.GetMaxIntrinsicWidth(double.PositiveInfinity) + Padding.Horizontal
        : 0.0;

    protected override double ComputeMinIntrinsicHeight(double width) => Child is { } child
        ? child.GetMinIntrinsicHeight(Math.Max(0, width - Padding.Horizontal)) + Padding.Vertical
        : 0.0;

    protected override double ComputeMinIntrinsicWidth(double height) => Child is { } child
        ? child.GetMinIntrinsicWidth(double.PositiveInfinity) + Padding.Horizontal
        : 0.0;

    protected override Size ComputeDryLayout(BoxConstraints constraints) =>
        Child is null ? Size.Zero : constraints.Biggest;

    private Offset ChildOffsetFromSize(Size childSize, Size size)
    {
        DebugAssertions.Assert(Child is not null);
        DebugAssertions.Assert(Padding.IsNonNegative);
        DebugAssertions.Assert(TitleAlignment.Y == 1.0);

        // yAdjustment is the minimum additional y offset to shift the child in the visible vertical space when the
        // app bar is fully expanded. The goal is to prevent the expanded title from being clipped when the expanded
        // title widget + the bottom padding is too tall to fit in the flexible space (the top padding is basically
        // ignored since the expanded title is bottom-aligned).
        double yAdjustment = CurveFormat.ClampDouble(
            childSize.Height + Padding.Bottom - MaxExtent,
            0,
            Padding.Bottom);
        double offsetX =
            (TitleAlignment.X + 1) / 2 * (size.Width - Padding.Horizontal - childSize.Width) + Padding.Left;
        double offsetY = size.Height - childSize.Height - Padding.Bottom + yAdjustment;
        return new Offset(offsetX, offsetY);
    }

    protected override double? ComputeDryBaseline(BoxConstraints constraints, TextBaseline baseline)
    {
        if (Child is not { } child)
        {
            return null;
        }

        BoxConstraints childConstraints = constraints.WidthConstraints().Deflate(Padding);
        BaselineOffset result = new BaselineOffset(child.GetDryBaseline(childConstraints, baseline))
                                + ChildOffsetFromSize(
                                    child.GetDryLayout(childConstraints),
                                    GetDryLayout(constraints)).Dy;
        return result.Offset;
    }

    protected override void PerformLayout()
    {
        BoxConstraints constraints = Constraints;
        if (Child is not { } child)
        {
            Size = constraints.Smallest;
            return;
        }

        Size = constraints.Biggest;
        child.Layout(constraints.WidthConstraints().Deflate(Padding), parentUsesSize: true);
        ((BoxParentData)child.parentData!).offset = ChildOffsetFromSize(child.Size, Size);
    }
}

/// <summary>Dart's private <c>_ScrollUnderFlexibleConfig</c>.</summary>
internal abstract class ScrollUnderFlexibleConfig
{
    public abstract TextStyle? CollapsedTextStyle { get; }

    public abstract TextStyle? ExpandedTextStyle { get; }

    public abstract EdgeInsetsGeometry ExpandedTitlePadding { get; }
}

/// <summary>Dart's private <c>_MediumScrollUnderFlexibleConfig</c>.</summary>
internal sealed class MediumScrollUnderFlexibleConfig(BuildContext context) : ScrollUnderFlexibleConfig
{
    public const double CollapsedHeight = 64.0;
    public const double ExpandedHeight = 112.0;

    private readonly ThemeData _theme = Theme.Of(context);

    public override TextStyle? CollapsedTextStyle =>
        _theme.TextTheme.TitleLarge!.Apply(color: _theme.ColorScheme.OnSurface);

    public override TextStyle? ExpandedTextStyle =>
        _theme.TextTheme.HeadlineSmall!.Apply(color: _theme.ColorScheme.OnSurface);

    public override EdgeInsetsGeometry ExpandedTitlePadding => EdgeInsets.FromLTRB(16, 0, 16, 20);
}

/// <summary>Dart's private <c>_LargeScrollUnderFlexibleConfig</c>.</summary>
internal sealed class LargeScrollUnderFlexibleConfig(BuildContext context) : ScrollUnderFlexibleConfig
{
    public const double CollapsedHeight = 64.0;
    public const double ExpandedHeight = 152.0;

    private readonly ThemeData _theme = Theme.Of(context);

    public override TextStyle? CollapsedTextStyle =>
        _theme.TextTheme.TitleLarge!.Apply(color: _theme.ColorScheme.OnSurface);

    public override TextStyle? ExpandedTextStyle =>
        _theme.TextTheme.HeadlineMedium!.Apply(color: _theme.ColorScheme.OnSurface);

    public override EdgeInsetsGeometry ExpandedTitlePadding => EdgeInsets.FromLTRB(16, 0, 16, 28);
}
