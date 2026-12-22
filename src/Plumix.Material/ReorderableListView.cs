using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/reorderable_list.dart

#pragma warning disable CS0618

/// <summary>A Material scrolling list whose keyed items can be reordered by dragging.</summary>
public sealed class ReorderableListView : StatefulWidget
{
    public ReorderableListView(
        IReadOnlyList<Widget> children,
        ReorderCallback? onReorder = null,
        ReorderCallback? onReorderItem = null,
        Action<int>? onReorderStart = null,
        Action<int>? onReorderEnd = null,
        double? itemExtent = null,
        ItemExtentBuilder? itemExtentBuilder = null,
        Widget? prototypeItem = null,
        ReorderItemProxyDecorator? proxyDecorator = null,
        bool buildDefaultDragHandles = true,
        EdgeInsets? padding = null,
        Widget? header = null,
        Widget? footer = null,
        Axis scrollDirection = Axis.Vertical,
        bool reverse = false,
        ScrollController? scrollController = null,
        bool? primary = null,
        ScrollPhysics? physics = null,
        bool shrinkWrap = false,
        double anchor = 0.0,
        double? cacheExtent = null,
        ScrollCacheExtent? scrollCacheExtent = null,
        DragStartBehavior dragStartBehavior = DragStartBehavior.Start,
        ScrollViewKeyboardDismissBehavior? keyboardDismissBehavior = null,
        string? restorationId = null,
        Clip clipBehavior = Clip.HardEdge,
        double? autoScrollerVelocityScalar = null,
        ReorderDragBoundaryProvider? dragBoundaryProvider = null,
        MouseCursor? mouseCursor = null,
        Key? key = null) : this(
        itemBuilder: (_, index) => children[index],
        itemCount: children?.Count ?? throw new ArgumentNullException(nameof(children)),
        onReorder: onReorder,
        onReorderItem: onReorderItem,
        onReorderStart: onReorderStart,
        onReorderEnd: onReorderEnd,
        itemExtent: itemExtent,
        itemExtentBuilder: itemExtentBuilder,
        prototypeItem: prototypeItem,
        proxyDecorator: proxyDecorator,
        buildDefaultDragHandles: buildDefaultDragHandles,
        padding: padding,
        header: header,
        footer: footer,
        scrollDirection: scrollDirection,
        reverse: reverse,
        scrollController: scrollController,
        primary: primary,
        physics: physics,
        shrinkWrap: shrinkWrap,
        anchor: anchor,
        cacheExtent: cacheExtent,
        scrollCacheExtent: scrollCacheExtent,
        dragStartBehavior: dragStartBehavior,
        keyboardDismissBehavior: keyboardDismissBehavior,
        restorationId: restorationId,
        clipBehavior: clipBehavior,
        autoScrollerVelocityScalar: autoScrollerVelocityScalar,
        dragBoundaryProvider: dragBoundaryProvider,
        mouseCursor: mouseCursor,
        key: key)
    {
        DebugAssertions.Assert(
            children.All(child => child.Key is not null),
            "All children of this widget must have a key.");
    }

    private ReorderableListView(
        IndexedWidgetBuilder itemBuilder,
        int itemCount,
        ReorderCallback? onReorder,
        ReorderCallback? onReorderItem,
        Action<int>? onReorderStart,
        Action<int>? onReorderEnd,
        double? itemExtent,
        ItemExtentBuilder? itemExtentBuilder,
        Widget? prototypeItem,
        ReorderItemProxyDecorator? proxyDecorator,
        bool buildDefaultDragHandles,
        EdgeInsets? padding,
        Widget? header,
        Widget? footer,
        Axis scrollDirection,
        bool reverse,
        ScrollController? scrollController,
        bool? primary,
        ScrollPhysics? physics,
        bool shrinkWrap,
        double anchor,
        double? cacheExtent,
        ScrollCacheExtent? scrollCacheExtent,
        DragStartBehavior dragStartBehavior,
        ScrollViewKeyboardDismissBehavior? keyboardDismissBehavior,
        string? restorationId,
        Clip clipBehavior,
        double? autoScrollerVelocityScalar,
        ReorderDragBoundaryProvider? dragBoundaryProvider,
        MouseCursor? mouseCursor,
        Key? key) : base(key)
    {
        ReorderableList.DebugAssertArguments(
            itemCount, onReorder, onReorderItem, itemExtent, itemExtentBuilder, prototypeItem);
        ItemBuilder = itemBuilder;
        ItemCount = itemCount;
        OnReorder = onReorder;
        OnReorderItem = onReorderItem;
        OnReorderStart = onReorderStart;
        OnReorderEnd = onReorderEnd;
        ItemExtent = itemExtent;
        ItemExtentBuilder = itemExtentBuilder;
        PrototypeItem = prototypeItem;
        ProxyDecorator = proxyDecorator;
        BuildDefaultDragHandles = buildDefaultDragHandles;
        Padding = padding;
        Header = header;
        Footer = footer;
        ScrollDirection = scrollDirection;
        Reverse = reverse;
        ScrollController = scrollController;
        Primary = primary;
        Physics = physics;
        ShrinkWrap = shrinkWrap;
        Anchor = anchor;
        CacheExtent = cacheExtent;
        ScrollCacheExtent = scrollCacheExtent;
        DragStartBehavior = dragStartBehavior;
        KeyboardDismissBehavior = keyboardDismissBehavior;
        RestorationId = restorationId;
        ClipBehavior = clipBehavior;
        AutoScrollerVelocityScalar = autoScrollerVelocityScalar;
        DragBoundaryProvider = dragBoundaryProvider;
        MouseCursor = mouseCursor;
    }

    public IndexedWidgetBuilder ItemBuilder { get; }

    public int ItemCount { get; }

    [Obsolete("Use OnReorderItem, which receives an index adjusted for the removed item.")]
    public ReorderCallback? OnReorder { get; }

    public ReorderCallback? OnReorderItem { get; }

    public Action<int>? OnReorderStart { get; }

    public Action<int>? OnReorderEnd { get; }

    public double? ItemExtent { get; }

    public ItemExtentBuilder? ItemExtentBuilder { get; }

    public Widget? PrototypeItem { get; }

    public ReorderItemProxyDecorator? ProxyDecorator { get; }

    public bool BuildDefaultDragHandles { get; }

    public EdgeInsets? Padding { get; }

    public Widget? Header { get; }

    public Widget? Footer { get; }

    public Axis ScrollDirection { get; }

    public bool Reverse { get; }

    public ScrollController? ScrollController { get; }

    public bool? Primary { get; }

    public ScrollPhysics? Physics { get; }

    public bool ShrinkWrap { get; }

    public double Anchor { get; }

    [Obsolete("Use ScrollCacheExtent.")]
    public double? CacheExtent { get; }

    public ScrollCacheExtent? ScrollCacheExtent { get; }

    public DragStartBehavior DragStartBehavior { get; }

    public ScrollViewKeyboardDismissBehavior? KeyboardDismissBehavior { get; }

    public string? RestorationId { get; }

    public Clip ClipBehavior { get; }

    public double? AutoScrollerVelocityScalar { get; }

    public ReorderDragBoundaryProvider? DragBoundaryProvider { get; }

    public MouseCursor? MouseCursor { get; }

    public static ReorderableListView Builder(
        IndexedWidgetBuilder itemBuilder,
        int itemCount,
        ReorderCallback? onReorder = null,
        ReorderCallback? onReorderItem = null,
        Action<int>? onReorderStart = null,
        Action<int>? onReorderEnd = null,
        double? itemExtent = null,
        ItemExtentBuilder? itemExtentBuilder = null,
        Widget? prototypeItem = null,
        ReorderItemProxyDecorator? proxyDecorator = null,
        bool buildDefaultDragHandles = true,
        EdgeInsets? padding = null,
        Widget? header = null,
        Widget? footer = null,
        Axis scrollDirection = Axis.Vertical,
        bool reverse = false,
        ScrollController? scrollController = null,
        bool? primary = null,
        ScrollPhysics? physics = null,
        bool shrinkWrap = false,
        double anchor = 0.0,
        double? cacheExtent = null,
        ScrollCacheExtent? scrollCacheExtent = null,
        DragStartBehavior dragStartBehavior = DragStartBehavior.Start,
        ScrollViewKeyboardDismissBehavior? keyboardDismissBehavior = null,
        string? restorationId = null,
        Clip clipBehavior = Clip.HardEdge,
        double? autoScrollerVelocityScalar = null,
        ReorderDragBoundaryProvider? dragBoundaryProvider = null,
        MouseCursor? mouseCursor = null,
        Key? key = null)
    {
        return new ReorderableListView(
            itemBuilder,
            itemCount,
            onReorder,
            onReorderItem,
            onReorderStart,
            onReorderEnd,
            itemExtent,
            itemExtentBuilder,
            prototypeItem,
            proxyDecorator,
            buildDefaultDragHandles,
            padding,
            header,
            footer,
            scrollDirection,
            reverse,
            scrollController,
            primary,
            physics,
            shrinkWrap,
            anchor,
            cacheExtent,
            scrollCacheExtent,
            dragStartBehavior,
            keyboardDismissBehavior,
            restorationId,
            clipBehavior,
            autoScrollerVelocityScalar,
            dragBoundaryProvider,
            mouseCursor,
            key);
    }

    public override State CreateState() => new ReorderableListViewState();
}

internal sealed class ReorderableListViewState : State<ReorderableListView>
{
    private static readonly WidgetStateMouseCursor DefaultMouseCursor = WidgetStateMouseCursor.ResolveWith(
        states => states.Contains(WidgetState.Dragged) ? SystemMouseCursors.Grabbing : SystemMouseCursors.Grab);

    private readonly ValueNotifier<bool> _dragging = new(false);

    private Widget ItemBuilder(BuildContext context, int index)
    {
        Widget item = Widget.ItemBuilder(context, index);
        if (Constants.KDebugMode && item.Key is null)
        {
            throw new FlutterError("Every item of ReorderableListView must have a key.");
        }

        Key itemGlobalKey = new ReorderableListViewChildGlobalKey(item.Key!, this);

        if (Widget.BuildDefaultDragHandles)
        {
            switch (Theme.Of(context).Platform)
            {
                case TargetPlatform.Linux:
                case TargetPlatform.Windows:
                case TargetPlatform.MacOS:
                    Widget dragHandle = new ListenableBuilder(
                        listenable: _dragging,
                        builder: (_, child) => new MouseRegion(cursor: EffectiveMouseCursor(), child: child),
                        child: new Icon(Icons.DragHandle));
                    return Widget.ScrollDirection switch
                    {
                        Axis.Horizontal => new Stack(
                            key: itemGlobalKey,
                            children:
                            [
                                item,
                                Positioned.Directional(
                                    textDirection: Directionality.Of(context),
                                    start: 0,
                                    end: 0,
                                    bottom: 8,
                                    child: new Align(
                                        alignment: AlignmentDirectional.BottomCenter,
                                        child: new ReorderableDragStartListener(index: index, child: dragHandle))),
                            ]),
                        _ => new Stack(
                            key: itemGlobalKey,
                            children:
                            [
                                item,
                                Positioned.Directional(
                                    textDirection: Directionality.Of(context),
                                    top: 0,
                                    bottom: 0,
                                    end: 8,
                                    child: new Align(
                                        alignment: AlignmentDirectional.CenterEnd,
                                        child: new ReorderableDragStartListener(index: index, child: dragHandle))),
                            ]),
                    };

                case TargetPlatform.IOS:
                case TargetPlatform.Android:
                case TargetPlatform.Fuchsia:
                    return new ReorderableDelayedDragStartListener(key: itemGlobalKey, index: index, child: item);
            }
        }

        return new KeyedSubtree(key: itemGlobalKey, child: item);
    }

    private MouseCursor EffectiveMouseCursor() =>
        WidgetStateProperty<MouseCursor>.ResolveAs(
            Widget.MouseCursor ?? DefaultMouseCursor,
            _dragging.Value ? new HashSet<WidgetState> { WidgetState.Dragged } : new HashSet<WidgetState>());

    private static Widget ProxyDecorator(Widget child, int index, Animation<double> animation) =>
        new AnimatedBuilder(
            animation: animation,
            builder: (_, animatedChild) =>
            {
                double animValue = Curves.EaseInOut.Transform(animation.Value);
                double elevation = CurveFormat.LerpDouble(0, 6, animValue);
                return new Material(elevation: elevation, child: animatedChild);
            },
            child: child);

    public override void Dispose()
    {
        _dragging.Dispose();
        base.Dispose();
    }

    public override Widget Build(BuildContext context)
    {
        DebugAssertions.Assert(MaterialDebug.DebugCheckHasMaterialLocalizations(context));
        DebugAssertions.Assert(WidgetsDebug.DebugCheckHasOverlay(context));

        // If there is a header or footer we can't just apply the padding to the list,
        // so we break it up into padding for the header, footer and padding for the list.
        EdgeInsets padding = Widget.Padding ?? EdgeInsets.Zero;
        double? start = Widget.Header is null ? null : 0.0;
        double? end = Widget.Footer is null ? null : 0.0;
        if (Widget.Reverse)
        {
            (start, end) = (end, start);
        }

        (EdgeInsets startPadding, EdgeInsets endPadding, EdgeInsets listPadding) = Widget.ScrollDirection switch
        {
            _ when (start ?? end) is null => (EdgeInsets.Zero, EdgeInsets.Zero, padding),
            Axis.Horizontal => (
                padding.CopyWith(left: 0),
                padding.CopyWith(right: 0),
                padding.CopyWith(left: start, right: end)),
            _ => (
                padding.CopyWith(top: 0),
                padding.CopyWith(bottom: 0),
                padding.CopyWith(top: start, bottom: end)),
        };
        (EdgeInsets headerPadding, EdgeInsets footerPadding) = Widget.Reverse
            ? (startPadding, endPadding)
            : (endPadding, startPadding);

        ScrollCacheExtent? scrollCacheExtent = Widget.ScrollCacheExtent
            ?? (Widget.CacheExtent is double cacheExtent ? ScrollCacheExtent.Pixels(cacheExtent) : null);

        var slivers = new List<Widget>();
        if (Widget.Header is not null)
        {
            slivers.Add(new SliverPadding(
                padding: headerPadding,
                sliver: new SliverToBoxAdapter(child: Widget.Header)));
        }

        slivers.Add(new SliverPadding(
            padding: listPadding,
            sliver: new SliverReorderableList(
                itemBuilder: ItemBuilder,
                itemExtent: Widget.ItemExtent,
                itemExtentBuilder: Widget.ItemExtentBuilder,
                prototypeItem: Widget.PrototypeItem,
                itemCount: Widget.ItemCount,
                onReorder: Widget.OnReorder,
                onReorderItem: Widget.OnReorderItem,
                onReorderStart: index =>
                {
                    _dragging.Value = true;
                    Widget.OnReorderStart?.Invoke(index);
                },
                onReorderEnd: index =>
                {
                    _dragging.Value = false;
                    Widget.OnReorderEnd?.Invoke(index);
                },
                proxyDecorator: Widget.ProxyDecorator ?? ProxyDecorator,
                autoScrollerVelocityScalar: Widget.AutoScrollerVelocityScalar,
                dragBoundaryProvider: Widget.DragBoundaryProvider)));

        if (Widget.Footer is not null)
        {
            slivers.Add(new SliverPadding(
                padding: footerPadding,
                sliver: new SliverToBoxAdapter(child: Widget.Footer)));
        }

        return new CustomScrollView(
            scrollDirection: Widget.ScrollDirection,
            reverse: Widget.Reverse,
            controller: Widget.ScrollController,
            primary: Widget.Primary,
            physics: Widget.Physics,
            shrinkWrap: Widget.ShrinkWrap,
            anchor: Widget.Anchor,
            scrollCacheExtent: scrollCacheExtent,
            dragStartBehavior: Widget.DragStartBehavior,
            keyboardDismissBehavior: Widget.KeyboardDismissBehavior,
            restorationId: Widget.RestorationId,
            clipBehavior: Widget.ClipBehavior,
            slivers: slivers);
    }
}

// A global key that takes its identity from the object and uses a value of a
// particular type to identify itself.
//
// The difference with GlobalObjectKey is that it uses [==] instead of [identical]
// of the objects used to generate widgets.
internal sealed class ReorderableListViewChildGlobalKey(Key subKey, State state) : GlobalObjectKey<State>(subKey)
{
    public Key SubKey { get; } = subKey;

    public State State { get; } = state;

    public override bool Equals(object? obj) =>
        obj is ReorderableListViewChildGlobalKey other
        && other.SubKey == SubKey
        && ReferenceEquals(other.State, State);

    public override int GetHashCode() => HashCode.Combine(SubKey, State);
}

#pragma warning restore CS0618
