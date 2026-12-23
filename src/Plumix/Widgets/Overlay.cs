using System.Diagnostics;
using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;

namespace Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/overlay.dart

public delegate Widget OverlayChildLayoutBuilder(
    BuildContext context,
    OverlayChildLayoutInfo info);

public sealed record OverlayChildLayoutInfo(
    Size ChildSize,
    Matrix4 ChildPaintTransform,
    Size OverlaySize);

public enum OverlayChildLocation
{
    NearestOverlay,
    RootOverlay,
}

public class OverlayPortalController
{
    private static long _wallTime = long.MinValue;
    private OverlayPortalState? _attachTarget;
    private long? _zOrderIndex;

    public OverlayPortalController(string? debugLabel = null)
    {
        DebugLabel = debugLabel;
    }

    public string? DebugLabel { get; }

    public bool IsShowing => _attachTarget is { } state ? state.ZOrderIndex is not null : _zOrderIndex is not null;

    public void Show()
    {
        long zOrderIndex = Interlocked.Increment(ref _wallTime);
        if (_attachTarget is { } state)
        {
            state.Show(zOrderIndex);
        }
        else
        {
            _zOrderIndex = zOrderIndex;
        }
    }

    public void Hide()
    {
        if (_attachTarget is { } state)
        {
            state.Hide();
        }
        else
        {
            DebugAssertions.Assert(_zOrderIndex is not null);
            _zOrderIndex = null;
        }
    }

    public void Toggle()
    {
        if (IsShowing)
        {
            Hide();
        }
        else
        {
            Show();
        }
    }

    public override string ToString()
    {
        string label = DebugLabel is null ? string.Empty : $"({DebugLabel})";
        string detached = _attachTarget is null ? " DETACHED" : string.Empty;
        return $"{nameof(OverlayPortalController)}{label}{detached}";
    }

    internal long? TakeDetachedZOrder()
    {
        long? zOrderIndex = _zOrderIndex;
        _zOrderIndex = null;
        return zOrderIndex;
    }

    internal void Attach(OverlayPortalState state)
    {
        if (Constants.KDebugMode
            && !ReferenceEquals(_attachTarget, state)
            && _attachTarget is { Mounted: true, Context: Element { DebugIsActive: true } })
        {
            throw new AssertionError(
                $"Failed to attach {this} to {state}. It is already attached to {_attachTarget}.");
        }

        _attachTarget = state;
    }

    internal void Detach(OverlayPortalState state)
    {
        if (ReferenceEquals(_attachTarget, state))
        {
            _attachTarget = null;
        }
    }
}

public class OverlayPortal : StatefulWidget
{
    private readonly OverlayChildLayoutBuilder? _overlayChildLayoutBuilder;

    public OverlayPortal(
        OverlayPortalController controller,
        WidgetBuilder overlayChildBuilder,
        OverlayChildLocation overlayLocation = OverlayChildLocation.NearestOverlay,
        Widget? child = null,
        Key? key = null) : base(key)
    {
        Controller = controller ?? throw new ArgumentNullException(nameof(controller));
        OverlayChildBuilder = overlayChildBuilder ?? throw new ArgumentNullException(nameof(overlayChildBuilder));
        OverlayLocation = overlayLocation;
        Child = child;
    }

    private OverlayPortal(
        OverlayPortalController controller,
        OverlayChildLayoutBuilder overlayChildLayoutBuilder,
        OverlayChildLocation overlayLocation,
        Widget? child,
        Key? key) : base(key)
    {
        Controller = controller ?? throw new ArgumentNullException(nameof(controller));
        _overlayChildLayoutBuilder = overlayChildLayoutBuilder
                                     ?? throw new ArgumentNullException(nameof(overlayChildLayoutBuilder));
        OverlayChildBuilder = _ => throw new InvalidOperationException(
            "The layout-builder OverlayPortal uses OverlayChildLayoutBuilder.");
        OverlayLocation = overlayLocation;
        Child = child;
    }

    public OverlayPortalController Controller { get; }

    public WidgetBuilder OverlayChildBuilder { get; }

    public OverlayChildLocation OverlayLocation { get; }

    public Widget? Child { get; }

    public static OverlayPortal WithLayoutBuilder(
        OverlayPortalController controller,
        OverlayChildLayoutBuilder overlayChildBuilder,
        OverlayChildLocation overlayLocation = OverlayChildLocation.NearestOverlay,
        Widget? child = null,
        Key? key = null)
    {
        return new OverlayPortal(
            controller,
            overlayChildBuilder,
            overlayLocation,
            child,
            key);
    }

    [Obsolete("Use the OverlayLocation parameter with OverlayChildLocation.RootOverlay.")]
    public static OverlayPortal TargetsRootOverlay(
        OverlayPortalController controller,
        WidgetBuilder overlayChildBuilder,
        Widget? child = null,
        Key? key = null)
    {
        return new OverlayPortal(
            controller,
            overlayChildBuilder,
            OverlayChildLocation.RootOverlay,
            child,
            key);
    }

    public override State CreateState() => new OverlayPortalState();

    internal OverlayChildLayoutBuilder? LayoutBuilder => _overlayChildLayoutBuilder;
}

internal sealed class OverlayPortalState : State<OverlayPortal>
{
    private long? _zOrderIndex;

    /// <remarks>Flutter's <c>_OverlayPortalState._childModelMayHaveChanged</c>: set whenever an
    /// inherited dependency or the requested overlay changed, so the cached location is re-validated
    /// against a fresh <see cref="RenderTheaterMarker"/> lookup instead of being trusted.</remarks>
    private bool _childModelMayHaveChanged = true;

    private OverlayEntryLocation? _locationCache;

    private OverlayPortal CurrentWidget => (OverlayPortal)StateWidget;

    internal long? ZOrderIndex => _zOrderIndex;

    public override void InitState()
    {
        base.InitState();
        SetupController(CurrentWidget.Controller);
    }

    public override void DidChangeDependencies()
    {
        base.DidChangeDependencies();
        _childModelMayHaveChanged = true;
    }

    public override void DidUpdateWidget(OverlayPortal oldWidget)
    {
        base.DidUpdateWidget(oldWidget);
        var oldPortal = (OverlayPortal)oldWidget;
        _childModelMayHaveChanged = _childModelMayHaveChanged
                                    || oldPortal.OverlayLocation != CurrentWidget.OverlayLocation;
        if (!ReferenceEquals(oldPortal.Controller, CurrentWidget.Controller))
        {
            oldPortal.Controller.Detach(this);
            SetupController(CurrentWidget.Controller);
        }
    }

    public override void Dispose()
    {
        CurrentWidget.Controller.Detach(this);
        _locationCache?.DebugMarkLocationInvalid();
        _locationCache = null;
        base.Dispose();
    }

    public override Widget Build(BuildContext context)
    {
        // The portal's own subtree names this state as its traversal parent, and the overlay child's
        // deferred layout box names the same object as its traversal child identifier, so the semantics
        // owner grafts the overlay child under the portal wherever the theater paints it.
        var child = new Semantics(
            traversalParentIdentifier: this,
            child: CurrentWidget.Child);
        if (!_zOrderIndex.HasValue)
        {
            return new OverlayPortalRenderWidget(
                child: child,
                overlayChild: null,
                location: null);
        }

        OverlayEntryLocation location = GetLocation(_zOrderIndex.Value, CurrentWidget.OverlayLocation);
        Widget overlayChild = CurrentWidget.LayoutBuilder is { } layoutBuilder
            ? new OverlayPortalLayoutBuilderWidget(layoutBuilder)
            : new Builder(CurrentWidget.OverlayChildBuilder);
        overlayChild = WrapWithOverlayMediaQuery(
            context,
            location.ChildModel.Context,
            overlayChild);
        return new OverlayPortalRenderWidget(
            child: child,
            overlayChild: new DeferredLayout(overlayChild, childIdentifier: this),
            location: location);
    }

    internal void Show(long zOrderIndex)
    {
        DebugAssertions.Assert(
            SchedulerBinding.Instance.SchedulerPhase != SchedulerPhase.PersistentCallbacks,
            "OverlayPortalController.show() should not be called during build.");
        SetState(() => _zOrderIndex = zOrderIndex);
        _locationCache?.DebugMarkLocationInvalid();
        _locationCache = null;
    }

    internal void Hide()
    {
        DebugAssertions.Assert(SchedulerBinding.Instance.SchedulerPhase != SchedulerPhase.PersistentCallbacks);
        SetState(() => _zOrderIndex = null);
        _locationCache?.DebugMarkLocationInvalid();
        _locationCache = null;
    }

    /// <remarks>
    /// Flutter's <c>_OverlayPortalState._getLocation</c>. The marker lookup is deliberately deferred:
    /// when nothing can have changed the cache is returned without creating a new dependency, exactly
    /// as Dart's <c>late final marker</c> does.
    /// </remarks>
    private OverlayEntryLocation GetLocation(long zOrderIndex, OverlayChildLocation overlayLocation)
    {
        OverlayEntryLocation? cachedLocation = _locationCache;
        bool targetRootOverlay = overlayLocation == OverlayChildLocation.RootOverlay;
        RenderTheaterMarker? marker = null;
        bool isCacheValid = cachedLocation is not null;
        if (isCacheValid && _childModelMayHaveChanged)
        {
            marker = RenderTheaterMarker.Of(Context, targetRootOverlay);
            isCacheValid = IsTheSameLocation(cachedLocation!, marker);
        }

        _childModelMayHaveChanged = false;
        if (isCacheValid)
        {
            DebugAssertions.Assert(cachedLocation!.ZOrderIndex == zOrderIndex);
            DebugAssertions.Assert(cachedLocation.DebugIsLocationValid());
            return cachedLocation;
        }

        marker ??= RenderTheaterMarker.Of(Context, targetRootOverlay);
        cachedLocation?.DebugMarkLocationInvalid();
        var newLocation = new OverlayEntryLocation(zOrderIndex, marker.EntryState, marker.Theater);
        return _locationCache = newLocation;
    }

    private static bool IsTheSameLocation(OverlayEntryLocation locationCache, RenderTheaterMarker marker)
    {
        return ReferenceEquals(locationCache.ChildModel, marker.EntryState)
               && ReferenceEquals(locationCache.Theater, marker.Theater);
    }

    private void SetupController(OverlayPortalController controller)
    {
        long? controllerZOrderIndex = controller.TakeDetachedZOrder();
        if (!_zOrderIndex.HasValue
            || controllerZOrderIndex.HasValue && controllerZOrderIndex.Value > _zOrderIndex.Value)
        {
            _zOrderIndex = controllerZOrderIndex;
        }

        controller.Attach(this);
    }

    private static Widget WrapWithOverlayMediaQuery(
        BuildContext portalContext,
        BuildContext overlayContext,
        Widget child)
    {
        MediaQueryData? portalData = MediaQuery.MaybeOf(portalContext);
        MediaQueryData? overlayData = MediaQuery.MaybeOf(overlayContext);
        if (portalData is null || overlayData is null)
        {
            return child;
        }

        return new MediaQuery(
            data: portalData.CopyWith(
                padding: overlayData.Padding,
                viewInsets: overlayData.ViewInsets,
                viewPadding: overlayData.ViewPadding),
            child: child);
    }
}

/// <summary>
/// A cursor into one <see cref="OverlayEntry"/>'s child model: it names the overlay an
/// <see cref="OverlayPortal"/>'s overlay child goes into and, through its z-order index, the child's
/// paint order among the other overlay children hosted on the same entry.
/// </summary>
/// <remarks>
/// Flutter's <c>_OverlayEntryLocation</c>, a <c>LinkedListEntry</c> in the hosting entry's sorted
/// sibling list. It is deliberately mutable and identity-compared - it is used as an element slot, so
/// one instance must never stand for two locations.
/// </remarks>
internal sealed class OverlayEntryLocation
{
    private StackTrace? _debugMarkLocationInvalidStackTrace;

    internal OverlayEntryLocation(
        long zOrderIndex,
        OverlayEntryWidgetState childModel,
        RenderOverlayTheater theater)
    {
        ZOrderIndex = zOrderIndex;
        ChildModel = childModel;
        Theater = theater;
    }

    internal long ZOrderIndex { get; }

    internal OverlayEntryWidgetState ChildModel { get; }

    internal RenderOverlayTheater Theater { get; }

    /// <summary>The box occupying this location, or <see langword="null"/> while the location is
    /// unoccupied or its portal is detached from its layout surrogate.</summary>
    internal RenderDeferredLayoutBox? OverlayChildRenderBox { get; private set; }

    internal OverlayEntryLocation? Previous { get; set; }

    internal OverlayEntryLocation? Next { get; set; }

    internal OverlayEntryLocationList? List { get; set; }

    /// <remarks>Flutter's <c>_OverlayEntryLocation._addToChildModel</c>.</remarks>
    internal void AddToChildModel(RenderDeferredLayoutBox child)
    {
        DebugAssertions.Assert(
            OverlayChildRenderBox is null,
            $"Failed to add {child}. This location ({this}) is already occupied.");
        OverlayChildRenderBox = child;
        ChildModel.Add(this);
        Theater.MarkNeedsPaint();
        Theater.MarkNeedsCompositingBitsUpdate();
        Theater.MarkNeedsSemanticsUpdate();
    }

    /// <remarks>Flutter's <c>_OverlayEntryLocation._removeFromChildModel</c>.</remarks>
    internal void RemoveFromChildModel(RenderDeferredLayoutBox child)
    {
        DebugAssertions.Assert(ReferenceEquals(child, OverlayChildRenderBox));
        OverlayChildRenderBox = null;
        ChildModel.Remove(this);
        Theater.MarkNeedsPaint();
        Theater.MarkNeedsCompositingBitsUpdate();
        Theater.MarkNeedsSemanticsUpdate();
    }

    /// <remarks>Flutter's <c>_OverlayEntryLocation._addChild</c>.</remarks>
    internal void AddChild(RenderDeferredLayoutBox child)
    {
        DebugAssertions.Assert(DebugIsLocationValid());
        AddToChildModel(child);
        Theater.AddDeferredChild(child);
        DebugAssertions.Assert(ReferenceEquals(child.Parent, Theater));
    }

    /// <remarks>Flutter's <c>_OverlayEntryLocation._removeChild</c>. Legal even after the location has
    /// been invalidated: it runs while the portal is being torn down.</remarks>
    internal void RemoveChild(RenderDeferredLayoutBox child)
    {
        RemoveFromChildModel(child);
        Theater.RemoveDeferredChild(child);
        DebugAssertions.Assert(child.Parent is null);
    }

    /// <remarks>
    /// Flutter's <c>_OverlayEntryLocation._moveChild</c>. The theater move and the child-model move are
    /// independent: staying in the same theater but changing entry or z-order only relinks the sorted
    /// sibling list, and staying in the same location does nothing at all.
    /// </remarks>
    internal void MoveChild(RenderDeferredLayoutBox child, OverlayEntryLocation fromLocation)
    {
        DebugAssertions.Assert(!ReferenceEquals(fromLocation, this));
        DebugAssertions.Assert(DebugIsLocationValid());
        RenderOverlayTheater fromTheater = fromLocation.Theater;
        OverlayEntryWidgetState fromModel = fromLocation.ChildModel;

        if (!ReferenceEquals(fromTheater, Theater))
        {
            fromTheater.RemoveDeferredChild(child);
            Theater.AddDeferredChild(child);
        }

        if (!ReferenceEquals(fromModel, ChildModel) || fromLocation.ZOrderIndex != ZOrderIndex)
        {
            fromLocation.RemoveFromChildModel(child);
            AddToChildModel(child);
        }
    }

    /// <remarks>Flutter's <c>_OverlayEntryLocation._reattachFromLayoutSurrogate</c>: the location keeps
    /// its place in the sorted sibling list the whole time, so a reactivated portal lands back in the
    /// same paint order without re-inserting anything.</remarks>
    internal void ReattachFromLayoutSurrogate(RenderDeferredLayoutBox child)
    {
        DebugAssertions.Assert(
            OverlayChildRenderBox is null,
            $"{this} failed to reattach: DetachFromLayoutSurrogate must run first.");
        Theater.AddDeferredChild(child);
        OverlayChildRenderBox = child;
    }

    /// <remarks>Flutter's <c>_OverlayEntryLocation._detachFromLayoutSurrogate</c>.</remarks>
    internal void DetachFromLayoutSurrogate(RenderDeferredLayoutBox child)
    {
        Theater.RemoveDeferredChild(child);
        OverlayChildRenderBox = null;
    }

    /// <remarks>Flutter's <c>_OverlayEntryLocation._debugIsLocationValid</c>.</remarks>
    internal bool DebugIsLocationValid()
    {
        if (_debugMarkLocationInvalidStackTrace is null)
        {
            return true;
        }

        throw new InvalidOperationException(
            $"{this} is already disposed. Stack trace: {_debugMarkLocationInvalidStackTrace}");
    }

    /// <remarks>Flutter's <c>_OverlayEntryLocation._debugMarkLocationInvalid</c>: irreversible, and
    /// called whenever the owning portal drops its cached location.</remarks>
    internal void DebugMarkLocationInvalid()
    {
        DebugAssertions.Assert(DebugIsLocationValid());
        if (Constants.KDebugMode)
        {
            _debugMarkLocationInvalidStackTrace = new StackTrace();
        }
    }

    public override string ToString()
    {
        string invalid = _debugMarkLocationInvalidStackTrace is null ? string.Empty : " (INVALID)";
        return $"{nameof(OverlayEntryLocation)}[z-order {ZOrderIndex}]{invalid}";
    }
}

/// <summary>
/// The sorted sibling list one <see cref="OverlayEntry"/> keeps of the overlay children hosted on it.
/// </summary>
/// <remarks>
/// Stands in for the <c>dart:collection</c> <c>LinkedList</c> Flutter uses: .NET's
/// <c>LinkedList&lt;T&gt;</c> wraps values in nodes, while Dart's entries carry their own links, which
/// is what lets a walk advance past an entry the consumer is about to unlink.
/// </remarks>
internal sealed class OverlayEntryLocationList
{
    internal OverlayEntryLocation? First { get; private set; }

    internal OverlayEntryLocation? Last { get; private set; }

    internal bool IsEmpty => First is null;

    internal void AddFirst(OverlayEntryLocation entry)
    {
        DebugAssertions.Assert(entry.List is null);
        entry.List = this;
        entry.Previous = null;
        entry.Next = First;
        if (First is null)
        {
            Last = entry;
        }
        else
        {
            First.Previous = entry;
        }

        First = entry;
    }

    internal void InsertAfter(OverlayEntryLocation position, OverlayEntryLocation entry)
    {
        DebugAssertions.Assert(ReferenceEquals(position.List, this));
        DebugAssertions.Assert(entry.List is null);
        entry.List = this;
        entry.Previous = position;
        entry.Next = position.Next;
        if (position.Next is null)
        {
            Last = entry;
        }
        else
        {
            position.Next.Previous = entry;
        }

        position.Next = entry;
    }

    internal bool Remove(OverlayEntryLocation entry)
    {
        if (!ReferenceEquals(entry.List, this))
        {
            return false;
        }

        if (entry.Previous is null)
        {
            First = entry.Next;
        }
        else
        {
            entry.Previous.Next = entry.Next;
        }

        if (entry.Next is null)
        {
            Last = entry.Previous;
        }
        else
        {
            entry.Next.Previous = entry.Previous;
        }

        entry.Previous = null;
        entry.Next = null;
        entry.List = null;
        return true;
    }

    internal bool Contains(OverlayEntryLocation entry) => ReferenceEquals(entry.List, this);
}

/// <summary>A place in an <see cref="Overlay"/> that can contain a widget.</summary>
public class OverlayEntry : IListenable, IDisposable
{
    private OverlayState? _overlay;
    private bool _disposedByOwner;
    private bool _opaque;
    private bool _maintainState;
    private ValueNotifier<OverlayEntryWidgetState?>? _overlayEntryStateNotifier = new(null);

    public OverlayEntry(
        WidgetBuilder builder,
        bool opaque = false,
        bool maintainState = false,
        bool canSizeOverlay = false)
    {
        Builder = builder ?? throw new ArgumentNullException(nameof(builder));
        _opaque = opaque;
        _maintainState = maintainState;
        CanSizeOverlay = canSizeOverlay;
        if (Constants.KDebugMode)
        {
            FoundationDebug.DebugMaybeDispatchCreated("widgets", "OverlayEntry", this);
        }
    }

    public WidgetBuilder Builder { get; }

    public bool Opaque
    {
        get => _opaque;
        set
        {
            DebugAssertions.Assert(!_disposedByOwner);
            if (_opaque == value)
            {
                return;
            }

            _opaque = value;
            _overlay?.DidChangeEntryOpacity();
        }
    }

    public bool MaintainState
    {
        get => _maintainState;
        set
        {
            DebugAssertions.Assert(!_disposedByOwner);
            if (_maintainState == value)
            {
                return;
            }

            _maintainState = value;
            DebugAssertions.Assert(_overlay is not null);
            _overlay!.DidChangeEntryOpacity();
        }
    }

    public bool CanSizeOverlay { get; }

    public bool Mounted => _overlayEntryStateNotifier?.Value is not null;

    /// <summary>The state of the widget built for this entry, and the owner of the sorted list of
    /// overlay children hosted on it.</summary>
    internal OverlayEntryWidgetState? WidgetState => _overlayEntryStateNotifier?.Value;

    /// <remarks>Flutter's <c>OverlayEntry._overlay</c>.</remarks>
    internal OverlayState? Owner
    {
        get => _overlay;
        set => _overlay = value;
    }

    /// <remarks>Flutter's <c>OverlayEntry._key</c>: it lets the entry's widget keep its state when the
    /// entry moves to another overlay.</remarks>
    internal LabeledGlobalKey<OverlayEntryWidgetState> Key { get; } = new(null);

    public void AddListener(Action listener)
    {
        DebugAssertions.Assert(!_disposedByOwner);
        _overlayEntryStateNotifier?.AddListener(listener);
    }

    public void RemoveListener(Action listener) => _overlayEntryStateNotifier?.RemoveListener(listener);

    public void Remove()
    {
        DebugAssertions.Assert(_overlay is not null, "An OverlayEntry should be removed only once.");
        DebugAssertions.Assert(!_disposedByOwner);
        OverlayState overlay = _overlay!;
        _overlay = null;
        if (!overlay.Mounted)
        {
            return;
        }

        overlay.Remove(this);
    }

    public void MarkNeedsBuild()
    {
        DebugAssertions.Assert(!_disposedByOwner);
        Key.CurrentState?.MarkNeedsBuild();
    }

    public void Dispose()
    {
        DebugAssertions.Assert(!_disposedByOwner);
        DebugAssertions.Assert(
            _overlay is null,
            "An OverlayEntry must first be removed from the Overlay before dispose is called.");
        if (Constants.KDebugMode)
        {
            FoundationDebug.DebugMaybeDispatchDisposed(this);
        }

        _disposedByOwner = true;
        if (!Mounted)
        {
            // If we're still mounted when disposed, then this will be disposed in
            // DidUnmount, to allow notifications to occur until the entry is
            // unmounted.
            DisposeNotifier();
        }
    }

    public override string ToString() =>
        $"{Diagnostics.DescribeIdentity(this)}(opaque: {Diagnostics.DescribeValue(Opaque)}; "
        + $"maintainState: {Diagnostics.DescribeValue(MaintainState)}){(_disposedByOwner ? "(DISPOSED)" : "")}";

    internal void SetWidgetState(OverlayEntryWidgetState? state)
    {
        if (_overlayEntryStateNotifier is { } notifier)
        {
            notifier.Value = state;
        }
    }

    internal void DidUnmount()
    {
        DebugAssertions.Assert(!Mounted);
        if (_disposedByOwner)
        {
            DisposeNotifier();
        }
    }

    private void DisposeNotifier()
    {
        _overlayEntryStateNotifier?.Dispose();
        _overlayEntryStateNotifier = null;
    }
}

public class Overlay : StatefulWidget
{
    public Overlay(
        IReadOnlyList<OverlayEntry>? initialEntries = null,
        Clip clipBehavior = Clip.HardEdge,
        bool alwaysSizeToContent = false,
        Key? key = null) : base(key)
    {
        InitialEntries = initialEntries ?? [];
        ClipBehavior = clipBehavior;
        AlwaysSizeToContent = alwaysSizeToContent;
    }

    public IReadOnlyList<OverlayEntry> InitialEntries { get; }

    public Clip ClipBehavior { get; }

    public bool AlwaysSizeToContent { get; }

    public static Widget Wrap(
        Widget child,
        Clip clipBehavior = Clip.HardEdge,
        bool alwaysSizeToContent = false,
        Key? key = null)
    {
        ArgumentNullException.ThrowIfNull(child);
        return new WrappingOverlay(
            child,
            clipBehavior,
            alwaysSizeToContent,
            key);
    }

    public static OverlayState Of(
        BuildContext context,
        bool rootOverlay = false,
        Widget? debugRequiredFor = null)
    {
        OverlayState? result = MaybeOf(context, rootOverlay);
        if (Constants.KDebugMode && result is null)
        {
            bool hiddenByBoundary = LookupBoundary.DebugIsHidingAncestorStateOfType<OverlayState>(context);
            List<DiagnosticsNode> information =
            [
                new ErrorSummary(
                    $"No Overlay widget found{(hiddenByBoundary ? " within the closest LookupBoundary" : "")}."),
                .. hiddenByBoundary
                    ? (DiagnosticsNode[])
                    [
                        new ErrorDescription(
                            "There is an ancestor Overlay widget, but it is hidden by a LookupBoundary."),
                    ]
                    : [],
                new ErrorDescription(
                    $"{(debugRequiredFor is null ? "Some" : Diagnostics.DescribeType(debugRequiredFor.GetType()))} "
                    + "widgets require an Overlay widget ancestor for correct operation."),
                new ErrorHint(
                    "The most common way to add an Overlay to an application is to include a MaterialApp, "
                    + "CupertinoApp or Navigator widget in the runApp() call."),
            ];
            if (debugRequiredFor is not null)
            {
                information.Add(new DiagnosticsProperty<Widget>(
                    "The specific widget that failed to find an overlay was",
                    debugRequiredFor,
                    style: DiagnosticsTreeStyle.ErrorProperty));
            }
            if (!ReferenceEquals(context.Widget, debugRequiredFor))
            {
                information.Add(context.DescribeElement(
                    "The context from which that widget was searching for an overlay was"));
            }
            throw new FlutterError(information);
        }
        return result ?? throw new InvalidOperationException("No Overlay ancestor was found.");
    }

    public static OverlayState? MaybeOf(BuildContext context, bool rootOverlay = false) => RenderTheaterMarker.MaybeOf(
        context,
        targetRootOverlay: rootOverlay,
        createDependency: false)?.EntryState.Widget.OverlayState;

    public override State CreateState() => new OverlayState();
}

public class OverlayState : State<Overlay>
{
    private readonly List<OverlayEntry> _entries = [];

    public IReadOnlyList<OverlayEntry> Entries => _entries;

    public override void InitState()
    {
        base.InitState();
        InsertAll(Widget.InitialEntries);
    }

    private int InsertionIndex(OverlayEntry? below, OverlayEntry? above)
    {
        DebugAssertions.Assert(above is null || below is null);
        if (below is not null)
        {
            return _entries.IndexOf(below);
        }

        if (above is not null)
        {
            return _entries.IndexOf(above) + 1;
        }

        return _entries.Count;
    }

    private void DebugCheckCanInsertEntry(OverlayEntry entry)
    {
        if (!Constants.KDebugMode)
        {
            return;
        }

        DiagnosticsNode[] operandsInformation =
        [
            new DiagnosticsProperty<OverlayEntry>(
                "The OverlayEntry was",
                entry,
                style: DiagnosticsTreeStyle.ErrorProperty),
            new DiagnosticsProperty<OverlayState>(
                "The Overlay the OverlayEntry was trying to insert to was",
                this,
                style: DiagnosticsTreeStyle.ErrorProperty),
        ];

        if (!Mounted)
        {
            throw new FlutterError(
            [
                new ErrorSummary("Attempted to insert an OverlayEntry to an already disposed Overlay."),
                .. operandsInformation,
            ]);
        }

        OverlayState? currentOverlay = entry.Owner;
        var currentOverlayInformation = new DiagnosticsProperty<OverlayState>(
            "The OverlayEntry's current Overlay was",
            currentOverlay,
            style: DiagnosticsTreeStyle.ErrorProperty);
        var hint = new ErrorHint(
            "Consider calling remove on the OverlayEntry before inserting it to a different Overlay, "
            + "or switching to the OverlayPortal API to avoid manual OverlayEntry management.");
        if (_entries.Contains(entry))
        {
            bool inconsistentOverlayState = !ReferenceEquals(currentOverlay, this);
            throw new FlutterError(
            [
                new ErrorSummary("The specified entry is already present in the target Overlay."),
                .. operandsInformation,
                .. inconsistentOverlayState
                    ? (DiagnosticsNode[])
                    [
                        new ErrorHint("This could be an error in the Flutter framework."),
                        currentOverlayInformation,
                    ]
                    : [hint],
            ]);
        }

        if (currentOverlay is null)
        {
            return;
        }

        throw new FlutterError(
        [
            new ErrorSummary("The specified entry is already present in a different Overlay."),
            .. operandsInformation,
            currentOverlayInformation,
            hint,
        ]);
    }

    public void Insert(OverlayEntry entry, OverlayEntry? below = null, OverlayEntry? above = null)
    {
        DebugVerifyInsertPosition(above, below);
        DebugCheckCanInsertEntry(entry);
        entry.Owner = this;
        SetState(() => _entries.Insert(InsertionIndex(below, above), entry));
    }

    public void InsertAll(
        IReadOnlyList<OverlayEntry> entries,
        OverlayEntry? below = null,
        OverlayEntry? above = null)
    {
        DebugVerifyInsertPosition(above, below);
        foreach (OverlayEntry entry in entries)
        {
            DebugCheckCanInsertEntry(entry);
        }

        if (entries.Count == 0)
        {
            return;
        }

        foreach (OverlayEntry entry in entries)
        {
            DebugAssertions.Assert(entry.Owner is null);
            entry.Owner = this;
        }

        SetState(() => _entries.InsertRange(InsertionIndex(below, above), entries));
    }

    private void DebugVerifyInsertPosition(
        OverlayEntry? above,
        OverlayEntry? below,
        IReadOnlyList<OverlayEntry>? newEntries = null)
    {
        if (!Constants.KDebugMode)
        {
            return;
        }

        DebugAssertions.Assert(
            above is null || below is null,
            "Only one of `above` and `below` may be specified.");
        string scope = newEntries is null ? "" : " and in the `newEntriesList`";
        bool IsPresent(OverlayEntry entry) => ReferenceEquals(entry.Owner, this)
                                              && _entries.Contains(entry)
                                              && (newEntries?.Contains(entry) ?? true);
        DebugAssertions.Assert(
            above is null || IsPresent(above),
            $"The provided entry used for `above` must be present in the Overlay{scope}.");
        DebugAssertions.Assert(
            below is null || IsPresent(below),
            $"The provided entry used for `below` must be present in the Overlay{scope}.");
    }

    public void Rearrange(
        IReadOnlyList<OverlayEntry> newEntries,
        OverlayEntry? below = null,
        OverlayEntry? above = null)
    {
        DebugVerifyInsertPosition(above, below, newEntries: newEntries);
        if (Constants.KDebugMode)
        {
            DebugAssertions.Assert(
                newEntries.All(entry => entry.Owner is null || ReferenceEquals(entry.Owner, this)),
                "One or more of the specified entries are already present in another Overlay.");
            DebugAssertions.Assert(
                newEntries.All(entry => _entries.IndexOf(entry) == _entries.LastIndexOf(entry)),
                "One or more of the specified entries are specified multiple times.");
        }

        if (newEntries.Count == 0 || _entries.SequenceEqual(newEntries))
        {
            return;
        }

        List<OverlayEntry> old = _entries.Except(newEntries).ToList();
        foreach (OverlayEntry entry in newEntries)
        {
            entry.Owner ??= this;
        }

        SetState(() =>
        {
            _entries.Clear();
            _entries.AddRange(newEntries);
            _entries.InsertRange(InsertionIndex(below, above), old);
        });
    }

    /// <summary>
    /// (DEBUG ONLY) Check whether a given entry is visible (i.e., not behind an opaque entry).
    /// </summary>
    public bool DebugIsVisible(OverlayEntry entry)
    {
        bool result = false;
        DebugAssertions.Assert(_entries.Contains(entry));
        if (Constants.KDebugMode)
        {
            for (int i = _entries.Count - 1; i > 0; i -= 1)
            {
                OverlayEntry candidate = _entries[i];
                if (ReferenceEquals(candidate, entry))
                {
                    result = true;
                    break;
                }

                if (candidate.Opaque)
                {
                    break;
                }
            }
        }

        return result;
    }

    internal void Remove(OverlayEntry entry)
    {
        _entries.Remove(entry);
        if (SchedulerBinding.Instance.SchedulerPhase == SchedulerPhase.PersistentCallbacks)
        {
            SchedulerBinding.Instance.AddPostFrameCallback(_ => MarkDirty());
        }
        else
        {
            MarkDirty();
        }
    }

    internal void MarkDirty()
    {
        if (Mounted)
        {
            SetState(static () => { });
        }
    }

    internal void DidChangeEntryOpacity()
    {
        // We use the opacity of the entry in our build function, which means
        // our state has changed.
        SetState(static () => { });
    }

    public override Widget Build(BuildContext context)
    {
        // This list is filled backwards and then reversed below before
        // it is added to the tree.
        var children = new List<Widget>();
        bool onstage = true;
        int onstageCount = 0;
        for (int index = _entries.Count - 1; index >= 0; index--)
        {
            OverlayEntry entry = _entries[index];
            if (onstage)
            {
                onstageCount += 1;
                children.Add(new OverlayEntryWidget(key: entry.Key, overlayState: this, entry: entry));
                if (entry.Opaque)
                {
                    onstage = false;
                }
            }
            else if (entry.MaintainState)
            {
                children.Add(new OverlayEntryWidget(
                    key: entry.Key,
                    overlayState: this,
                    entry: entry,
                    tickerEnabled: false));
            }
        }

        children.Reverse();
        return new OverlayTheater(
            skipCount: children.Count - onstageCount,
            clipBehavior: Widget.ClipBehavior,
            alwaysSizeToContent: Widget.AlwaysSizeToContent,
            children: children);
    }

    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new DiagnosticsProperty<IReadOnlyList<OverlayEntry>?>("entries", _entries));
    }
}

internal sealed class WrappingOverlay : StatefulWidget
{
    public WrappingOverlay(
        Widget child,
        Clip clipBehavior,
        bool alwaysSizeToContent,
        Key? key = null) : base(key)
    {
        Child = child;
        ClipBehavior = clipBehavior;
        AlwaysSizeToContent = alwaysSizeToContent;
    }

    public Widget Child { get; }

    public Clip ClipBehavior { get; }

    public bool AlwaysSizeToContent { get; }

    public override State CreateState() => new WrappingOverlayState();
}

internal sealed class WrappingOverlayState : State<WrappingOverlay>
{
    private OverlayEntry? _entry;

    private WrappingOverlay CurrentWidget => (WrappingOverlay)StateWidget;

    public override void InitState()
    {
        base.InitState();
        _entry = new OverlayEntry(
            _ => CurrentWidget.Child,
            opaque: true,
            canSizeOverlay: true);
    }

    public override void DidUpdateWidget(WrappingOverlay oldWidget)
    {
        base.DidUpdateWidget(oldWidget);
        _entry!.MarkNeedsBuild();
    }

    public override Widget Build(BuildContext context)
    {
        return new Overlay(
            initialEntries: [_entry!],
            clipBehavior: CurrentWidget.ClipBehavior,
            alwaysSizeToContent: CurrentWidget.AlwaysSizeToContent);
    }

    public override void Dispose()
    {
        _entry!.Remove();
        _entry.Dispose();
        _entry = null;
        base.Dispose();
    }
}

internal sealed class OverlayTheater : MultiChildRenderObjectWidget
{
    public OverlayTheater(
        IReadOnlyList<Widget> children,
        int skipCount,
        Clip clipBehavior,
        bool alwaysSizeToContent) : base(children)
    {
        DebugAssertions.Assert(skipCount >= 0);
        DebugAssertions.Assert(children.Count >= skipCount);
        SkipCount = skipCount;
        ClipBehavior = clipBehavior;
        AlwaysSizeToContent = alwaysSizeToContent;
    }

    public int SkipCount { get; }

    public Clip ClipBehavior { get; }

    public bool AlwaysSizeToContent { get; }

    public override Element CreateElement() => new OverlayTheaterElement(this);

    public override RenderObject CreateRenderObject(BuildContext context)
    {
        return new RenderOverlayTheater(
            Directionality.Of(context),
            SkipCount,
            ClipBehavior,
            AlwaysSizeToContent);
    }

    public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
    {
        var theater = (RenderOverlayTheater)renderObject;
        theater.TextDirection = Directionality.Of(context);
        theater.SkipCount = SkipCount;
        theater.ClipBehavior = ClipBehavior;
        theater.AlwaysSizeToContent = AlwaysSizeToContent;
    }
}

internal sealed class OverlayPortalLayoutBuilderWidget : RenderObjectWidget
{
    public OverlayPortalLayoutBuilderWidget(OverlayChildLayoutBuilder builder)
    {
        Builder = builder;
    }

    public OverlayChildLayoutBuilder Builder { get; }

    public override Element CreateElement() => new OverlayPortalLayoutBuilderElement(this);

    public override RenderObject CreateRenderObject(BuildContext context)
    {
        return new RenderOverlayPortalLayoutBuilder();
    }
}

/// <summary>
/// Wraps an <see cref="OverlayPortal"/>'s overlay child in the render object whose layout the target
/// overlay defers until both the overlay and the portal itself have been laid out.
/// </summary>
/// <remarks>Flutter's <c>_DeferredLayout</c>. This widget must never be given a key: reparenting
/// between the overlay child and the regular child is not supported.</remarks>
internal sealed class DeferredLayout : SingleChildRenderObjectWidget
{
    public DeferredLayout(Widget child, object? childIdentifier) : base(child)
    {
        ChildIdentifier = childIdentifier;
    }

    /// <summary>The object the overlay child's semantics are traversed under.</summary>
    /// <remarks>Flutter's <c>_DeferredLayout.childIdentifier</c>; the owning
    /// <c>OverlayPortalState</c>.</remarks>
    public object? ChildIdentifier { get; }

    public override RenderObject CreateRenderObject(BuildContext context)
    {
        RenderOverlayPortalSurrogate parent = GetLayoutParent(context);
        var renderObject = new RenderDeferredLayoutBox(parent, ChildIdentifier);
        parent.DeferredLayoutChild = renderObject;
        return renderObject;
    }

    public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
    {
        var deferredLayoutBox = (RenderDeferredLayoutBox)renderObject;
        DebugAssertions.Assert(ReferenceEquals(deferredLayoutBox.LayoutSurrogate, GetLayoutParent(context)));
        DebugAssertions.Assert(ReferenceEquals(GetLayoutParent(context).DeferredLayoutChild, deferredLayoutBox));
        deferredLayoutBox.ChildIdentifier = ChildIdentifier;
    }

    private static RenderOverlayPortalSurrogate GetLayoutParent(BuildContext context)
    {
        return context.FindAncestorRenderObjectOfType<RenderOverlayPortalSurrogate>()
               ?? throw new InvalidOperationException(
                   "An OverlayPortal overlay child must be built below its OverlayPortal.");
    }
}

internal sealed class OverlayPortalLayoutBuilderElement : RenderObjectElement
{
    private Element? _child;
    private OverlayChildLayoutInfo? _previousLayoutInfo;
    private bool _needsBuild = true;

    public OverlayPortalLayoutBuilderElement(
        OverlayPortalLayoutBuilderWidget widget) : base(widget)
    {
    }

    private OverlayPortalLayoutBuilderWidget LayoutWidget =>
        (OverlayPortalLayoutBuilderWidget)Widget;

    private RenderOverlayPortalLayoutBuilder LayoutRenderObject =>
        (RenderOverlayPortalLayoutBuilder)RequireRenderObject();

    protected override void OnMount()
    {
        base.OnMount();
        LayoutRenderObject.UpdateCallback(RebuildDuringLayout);
    }

    public override void Update(Widget newWidget)
    {
        base.Update(newWidget);
        LayoutRenderObject.UpdateCallback(RebuildDuringLayout);
        _needsBuild = true;
        LayoutRenderObject.ScheduleLayoutCallback();
    }

    public override void MarkNeedsBuild()
    {
        if (!IsActive)
        {
            return;
        }

        base.PerformRebuild();
        _needsBuild = true;
        LayoutRenderObject.ScheduleLayoutCallback();
    }

    protected override void PerformRebuild()
    {
        base.PerformRebuild();
        _needsBuild = true;
        LayoutRenderObject.ScheduleLayoutCallback();
    }

    public override void VisitChildren(Action<Element> visitor)
    {
        if (_child is not null)
        {
            visitor(_child);
        }
    }

    public override void ForgetChild(Element child)
    {
        if (ReferenceEquals(child, _child))
        {
            _child = null;
        }
    }

    public override void InsertRenderObjectChild(RenderObject child, object? slot)
    {
        if (slot is not null)
        {
            throw new InvalidOperationException(
                "OverlayPortal layout builder expects a null child slot.");
        }

        LayoutRenderObject.Child = (RenderBox)child;
    }

    public override void MoveRenderObjectChild(
        RenderObject child,
        object? oldSlot,
        object? newSlot)
    {
        if (!Equals(oldSlot, newSlot))
        {
            throw new InvalidOperationException(
                "OverlayPortal layout builder cannot move its single child.");
        }
    }

    public override void RemoveRenderObjectChild(RenderObject child, object? slot)
    {
        if (ReferenceEquals(LayoutRenderObject.Child, child))
        {
            LayoutRenderObject.Child = null;
        }
    }

    public override void Unmount()
    {
        LayoutRenderObject.ClearCallback();
        base.Unmount();
    }

    private void RebuildDuringLayout(OverlayChildLayoutInfo info)
    {
        if (!_needsBuild && Equals(_previousLayoutInfo, info))
        {
            return;
        }

        // Dart's layout builder elements rebuild their child inside `owner.buildScope`.
        Owner!.BuildScope(this, () =>
        {
            Widget built = LayoutWidget.Builder(this, info)
                ?? throw new InvalidOperationException("OverlayPortal.WithLayoutBuilder must return a widget.");
            _child = UpdateChild(_child, built, null);
        });
        _needsBuild = false;
        _previousLayoutInfo = info;
    }
}

internal sealed class OverlayPortalRenderWidget : RenderObjectWidget
{
    public OverlayPortalRenderWidget(
        Widget? child,
        Widget? overlayChild,
        OverlayEntryLocation? location)
    {
        if (overlayChild is not null && location is null)
        {
            throw new ArgumentException("A visible overlay child requires an OverlayPortal location.");
        }

        DebugAssertions.Assert(location is null || location.DebugIsLocationValid());

        Child = child;
        OverlayChild = overlayChild;
        Location = location;
    }

    public Widget? Child { get; }

    public Widget? OverlayChild { get; }

    public OverlayEntryLocation? Location { get; }

    public override Element CreateElement() => new OverlayPortalElement(this);

    public override RenderObject CreateRenderObject(BuildContext context)
    {
        return new RenderOverlayPortalSurrogate(Location);
    }

    public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
    {
        ((RenderOverlayPortalSurrogate)renderObject).Location = Location;
    }
}

internal sealed class OverlayPortalElement : RenderObjectElement
{
    private static readonly object ChildSlot = new();
    private Element? _child;
    private Element? _overlayChild;

    public OverlayPortalElement(OverlayPortalRenderWidget widget) : base(widget)
    {
    }

    private OverlayPortalRenderWidget PortalWidget => (OverlayPortalRenderWidget)Widget;

    private RenderOverlayPortalSurrogate PortalRenderObject =>
        (RenderOverlayPortalSurrogate)RequireRenderObject();

    protected override void OnMount()
    {
        base.OnMount();
        _child = UpdateChild(_child, PortalWidget.Child, ChildSlot);
        _overlayChild = UpdateChild(_overlayChild, PortalWidget.OverlayChild, PortalWidget.Location);
    }

    public override void Update(Widget newWidget)
    {
        base.Update(newWidget);
        _child = UpdateChild(_child, PortalWidget.Child, ChildSlot);
        _overlayChild = UpdateChild(_overlayChild, PortalWidget.OverlayChild, PortalWidget.Location);
    }

    protected override void PerformRebuild()
    {
        base.PerformRebuild();
        _child = UpdateChild(_child, PortalWidget.Child, ChildSlot);
        _overlayChild = UpdateChild(_overlayChild, PortalWidget.OverlayChild, PortalWidget.Location);
    }

    public override void ForgetChild(Element child)
    {
        if (ReferenceEquals(child, _child))
        {
            _child = null;
        }
        else if (ReferenceEquals(child, _overlayChild))
        {
            _overlayChild = null;
        }
    }

    public override void VisitChildren(Action<Element> visitor)
    {
        if (_child is not null)
        {
            visitor(_child);
        }

        if (_overlayChild is not null)
        {
            visitor(_overlayChild);
        }
    }

    public override void InsertRenderObjectChild(RenderObject child, object? slot)
    {
        if (ReferenceEquals(slot, ChildSlot))
        {
            PortalRenderObject.Child = (RenderBox)child;
            return;
        }

        if (slot is not OverlayEntryLocation location)
        {
            throw new InvalidOperationException("OverlayPortal received an invalid overlay child slot.");
        }

        // `DeferredLayoutChild` was assigned by `DeferredLayout.CreateRenderObject`, before the element
        // got as far as inserting it here.
        var deferredChild = (RenderDeferredLayoutBox)child;
        DebugAssertions.Assert(ReferenceEquals(PortalRenderObject.DeferredLayoutChild, deferredChild));
        location.AddChild(deferredChild);
        PortalRenderObject.MarkNeedsSemanticsUpdate();
    }

    public override void MoveRenderObjectChild(
        RenderObject child,
        object? oldSlot,
        object? newSlot)
    {
        if (ReferenceEquals(oldSlot, ChildSlot) && ReferenceEquals(newSlot, ChildSlot))
        {
            return;
        }

        if (oldSlot is not OverlayEntryLocation oldLocation
            || newSlot is not OverlayEntryLocation newLocation)
        {
            throw new InvalidOperationException("OverlayPortal cannot move a child between regular and overlay slots.");
        }

        DebugAssertions.Assert(newLocation.DebugIsLocationValid());
        newLocation.MoveChild((RenderDeferredLayoutBox)child, oldLocation);
        PortalRenderObject.MarkNeedsSemanticsUpdate();
    }

    public override void RemoveRenderObjectChild(RenderObject child, object? slot)
    {
        if (ReferenceEquals(slot, ChildSlot))
        {
            if (ReferenceEquals(PortalRenderObject.Child, child))
            {
                PortalRenderObject.Child = null;
            }

            return;
        }

        if (slot is OverlayEntryLocation location)
        {
            var deferredChild = (RenderDeferredLayoutBox)child;
            DebugAssertions.Assert(ReferenceEquals(PortalRenderObject.DeferredLayoutChild, deferredChild));
            location.RemoveChild(deferredChild);
            PortalRenderObject.DeferredLayoutChild = null;
            PortalRenderObject.MarkNeedsSemanticsUpdate();
        }
    }
}

/// <summary>
/// The <see cref="OverlayPortal"/>'s own render object: a proxy box that keeps its deferred layout
/// child deeper than itself, lays that child out once its own layout is done, and keeps the child's
/// attached state in sync with its own.
/// </summary>
/// <remarks>Flutter's <c>_RenderLayoutSurrogateProxyBox</c>.</remarks>
internal sealed class RenderOverlayPortalSurrogate : RenderProxyBox
{
    private RenderDeferredLayoutBox? _deferredLayoutChild;
    private bool _didDetachDeferredChild;

    public RenderOverlayPortalSurrogate(OverlayEntryLocation? location)
    {
        Location = location;
    }

    internal OverlayEntryLocation? Location { get; set; }

    /// <remarks>
    /// Assigned as soon as <c>DeferredLayout</c> creates the box, and set back to null only when that
    /// widget leaves the tree - the surrogate needs it in <see cref="OnAttach"/>/<see cref="OnDetach"/>,
    /// where the element slot is not available.
    /// </remarks>
    internal RenderDeferredLayoutBox? DeferredLayoutChild
    {
        get => _deferredLayoutChild;
        set
        {
            if (ReferenceEquals(_deferredLayoutChild, value))
            {
                return;
            }

            _deferredLayoutChild = value;
            MarkNeedsSemanticsUpdate();
        }
    }

    /// <remarks>Flutter's <c>_RenderDeferredLayoutBox.redepthChildren</c> calls this when the box
    /// enters the theater before the surrogate has an owner.</remarks>
    internal void RedepthDeferredChild(RenderDeferredLayoutBox child) => RedepthChild(child);

    /// <remarks>Flutter's <c>_RenderLayoutSurrogateProxyBox.redepthChildren</c>. While the child is not
    /// attached this is done by its real parent - the theater - once it becomes attached.</remarks>
    protected override void RedepthChildren()
    {
        base.RedepthChildren();
        if (_deferredLayoutChild is { } child && ReferenceEquals(child.Owner, Owner))
        {
            RedepthChild(child);
        }
    }

    /// <remarks>
    /// Flutter's <c>_RenderLayoutSurrogateProxyBox.attach</c>. Reattaching after
    /// <see cref="OnDetach"/> detached the deferred child is always safe, because the theater must be
    /// an ancestor of both render objects.
    /// </remarks>
    protected override void OnAttach()
    {
        base.OnAttach();
        if (!_didDetachDeferredChild)
        {
            return;
        }

        _didDetachDeferredChild = false;
        OverlayEntryLocation location = Location
            ?? throw new InvalidOperationException("A visible overlay child requires a portal location.");
        RenderDeferredLayoutBox child = _deferredLayoutChild
            ?? throw new InvalidOperationException("A detached portal child cannot be reattached after removal.");
        location.ReattachFromLayoutSurrogate(child);
    }

    /// <remarks>
    /// Flutter's <c>_RenderLayoutSurrogateProxyBox.detach</c>: the deferred child is detached only when
    /// the theater is not already detached, in which case the theater detaches it.
    /// </remarks>
    protected override void OnDetach()
    {
        if (_deferredLayoutChild is { } child
            && Location is { } location
            && location.Theater.Attached)
        {
            location.DetachFromLayoutSurrogate(child);
            _didDetachDeferredChild = true;
        }

        base.OnDetach();
    }

    /// <remarks>Flutter's <c>_RenderLayoutSurrogateProxyBox.performLayout</c>.</remarks>
    protected override void PerformLayout()
    {
        base.PerformLayout();
        if (_deferredLayoutChild is not { } deferredChild)
        {
            return;
        }

        // Every ancestor's PerformLayout must have returned by the time the deferred child lays out, so
        // the child goes on the dirty list rather than being reached through the layout tree walk. It is
        // guaranteed to be a relayout boundary but may not be in the dirty list yet when it has never
        // been laid out - `DoLayoutFrom` covers that case.
        if (deferredChild.Parent is not RenderOverlayTheater theater)
        {
            return;
        }

        // While the theater is laying out its size-determining child its size is unknown. The theater
        // always lays that child out first and a deferred child can never be size-determining, so
        // nothing has to happen here: the theater updates the deferred child's constraints itself.
        if (theater.LayingOutSizeDeterminingChild)
        {
            return;
        }

        BoxConstraints theaterConstraints = theater.Constraints;
        Size boxSize = double.IsFinite(theaterConstraints.MaxWidth)
                       && double.IsFinite(theaterConstraints.MaxHeight)
            ? theaterConstraints.Biggest
            : theater.Size;
        deferredChild.DoLayoutFrom(this, BoxConstraints.Tight(boxSize));
    }
}

/// <summary>
/// Stamps each theater child with the <see cref="OverlayEntry"/> it was built for, which is how the
/// theater reaches that entry's sorted list of overlay children.
/// </summary>
/// <remarks>Flutter's <c>_TheaterElement</c>.</remarks>
internal sealed class OverlayTheaterElement : MultiChildRenderObjectElement
{
    public OverlayTheaterElement(OverlayTheater widget) : base(widget)
    {
    }

    public override void DebugVisitOnstageChildren(Action<Element> visitor)
    {
        var theater = (OverlayTheater)Widget;
        DebugAssertions.Assert(Children.Count() >= theater.SkipCount);
        foreach (Element child in Children.Skip(theater.SkipCount))
        {
            visitor(child);
        }
    }

    public override void InsertRenderObjectChild(RenderObject child, object? slot)
    {
        base.InsertRenderObjectChild(child, slot);
        var indexedSlot = (IndexedSlot<Element?>)slot!;
        var parentData = (OverlayTheaterParentData)child.parentData!;
        parentData.Entry = ((OverlayEntryWidget)((OverlayTheater)Widget).Children[indexedSlot.Index]).Entry;
    }

    public override void MoveRenderObjectChild(RenderObject child, object? oldSlot, object? newSlot)
    {
        base.MoveRenderObjectChild(child, oldSlot, newSlot);
        if (!Constants.KDebugMode)
        {
            return;
        }

        var indexedSlot = (IndexedSlot<Element?>)newSlot!;
        var parentData = (OverlayTheaterParentData)child.parentData!;
        OverlayEntry entryAtNewSlot =
            ((OverlayEntryWidget)((OverlayTheater)Widget).Children[indexedSlot.Index]).Entry;
        DebugAssertions.Assert(ReferenceEquals(parentData.Entry, entryAtNewSlot));
    }
}

internal sealed class OverlayEntryWidget : StatefulWidget
{
    public OverlayEntryWidget(
        Key key,
        OverlayEntry entry,
        OverlayState overlayState,
        bool tickerEnabled = true) : base(key)
    {
        Entry = entry;
        OverlayState = overlayState;
        TickerEnabled = tickerEnabled;
    }

    public OverlayEntry Entry { get; }

    public OverlayState OverlayState { get; }

    public bool TickerEnabled { get; }

    public override State CreateState() => new OverlayEntryWidgetState();
}

internal sealed class OverlayEntryWidgetState : State<OverlayEntryWidget>
{
    private RenderOverlayTheater? _theater;

    /// <remarks>Flutter's <c>_OverlayEntryWidgetState._sortedTheaterSiblings</c>, created lazily and
    /// dropped wholesale on dispose rather than unlinked entry by entry.</remarks>
    private OverlayEntryLocationList? _sortedTheaterSiblings;

    internal RenderOverlayTheater Theater => _theater
        ?? throw new InvalidOperationException("An OverlayEntry must be built inside an Overlay.");

    /// <summary>The overlay children hosted on this entry, farthest first.</summary>
    /// <remarks>Flutter's <c>_OverlayEntryWidgetState._paintOrderIterable</c>.</remarks>
    internal IEnumerable<RenderDeferredLayoutBox> PaintOrderChildren => EnumerateChildren(reversed: false);

    /// <summary>The overlay children hosted on this entry, closest first.</summary>
    /// <remarks>Flutter's <c>_OverlayEntryWidgetState._hitTestOrderIterable</c>.</remarks>
    internal IEnumerable<RenderDeferredLayoutBox> HitTestOrderChildren => EnumerateChildren(reversed: true);

    public override void InitState()
    {
        base.InitState();
        Widget.Entry.SetWidgetState(this);
        _theater = Context.FindAncestorRenderObjectOfType<RenderOverlayTheater>()!;
        DebugAssertions.Assert(_sortedTheaterSiblings is null);
    }

    public override void DidUpdateWidget(OverlayEntryWidget oldWidget)
    {
        base.DidUpdateWidget(oldWidget);

        // OverlayState's build method always returns a RenderObjectWidget OverlayTheater,
        // so it's safe to assume that state equality implies render object equality.
        DebugAssertions.Assert(ReferenceEquals(oldWidget.Entry, Widget.Entry));
        if (!ReferenceEquals(oldWidget.OverlayState, Widget.OverlayState))
        {
            RenderOverlayTheater newTheater = Context.FindAncestorRenderObjectOfType<RenderOverlayTheater>()!;
            DebugAssertions.Assert(!ReferenceEquals(_theater, newTheater));
            _theater = newTheater;
        }
    }

    public override void Dispose()
    {
        Widget.Entry.SetWidgetState(null);
        Widget.Entry.DidUnmount();
        _sortedTheaterSiblings = null;
        base.Dispose();
    }

    public override Widget Build(BuildContext context) => new TickerMode(
        enabled: Widget.TickerEnabled,
        child: new RenderTheaterMarker(
            theater: Theater,
            entryState: this,
            // Use a Builder so that the entry's builder can have access to RenderTheaterMarker.Of.
            child: new Builder(Widget.Entry.Builder)));

    // The state that changed is in the builder.
    internal void MarkNeedsBuild() => SetState(static () => { });

    /// <remarks>
    /// Flutter's <c>_OverlayEntryWidgetState._add</c>: a backwards scan from the tail, inserting after
    /// the first location whose z-order index is not greater, so ties keep insertion order and the list
    /// stays sorted ascending. Worst case is linear in the number of children shown in one frame.
    /// </remarks>
    internal void Add(OverlayEntryLocation child)
    {
        DebugAssertions.Assert(Mounted);
        OverlayEntryLocationList children = _sortedTheaterSiblings ??= new OverlayEntryLocationList();
        DebugAssertions.Assert(!children.Contains(child));
        OverlayEntryLocation? insertPosition = children.IsEmpty ? null : children.Last;
        while (insertPosition is not null && insertPosition.ZOrderIndex > child.ZOrderIndex)
        {
            insertPosition = insertPosition.Previous;
        }

        if (insertPosition is null)
        {
            children.AddFirst(child);
        }
        else
        {
            children.InsertAfter(insertPosition, child);
        }

        DebugAssertions.Assert(children.Contains(child));
    }

    /// <remarks>Flutter's <c>_OverlayEntryWidgetState._remove</c>.</remarks>
    internal void Remove(OverlayEntryLocation child)
    {
        bool wasInCollection = _sortedTheaterSiblings?.Remove(child) ?? false;
        DebugAssertions.Assert(wasInCollection);
    }

    /// <remarks>
    /// Flutter's <c>_OverlayEntryWidgetState._createChildIterable</c>. The cursor advances before the
    /// element is yielded, so the consumer may unlink the location it is looking at - which is exactly
    /// what a hit test or a layout pass that removes an overlay child does. Locations whose portal is
    /// currently detached from its layout surrogate hold no box and are skipped.
    /// </remarks>
    private IEnumerable<RenderDeferredLayoutBox> EnumerateChildren(bool reversed)
    {
        OverlayEntryLocationList? children = _sortedTheaterSiblings;
        if (children is null || children.IsEmpty)
        {
            yield break;
        }

        OverlayEntryLocation? candidate = reversed ? children.Last : children.First;
        while (candidate is not null)
        {
            RenderDeferredLayoutBox? renderBox = candidate.OverlayChildRenderBox;
            candidate = reversed ? candidate.Previous : candidate.Next;
            if (renderBox is not null)
            {
                yield return renderBox;
            }
        }
    }
}

/// <summary>
/// Carries the target <see cref="RenderOverlayTheater"/> and the child model of the entry an
/// <see cref="OverlayPortal"/> sits in down to the portal.
/// </summary>
/// <remarks>Flutter's <c>_RenderTheaterMarker</c>.</remarks>
internal sealed class RenderTheaterMarker : InheritedWidget
{
    public RenderTheaterMarker(
        RenderOverlayTheater theater,
        OverlayEntryWidgetState entryState,
        Widget child,
        Key? key = null) : base(child, key)
    {
        Theater = theater;
        EntryState = entryState;
    }

    public RenderOverlayTheater Theater { get; }

    public OverlayEntryWidgetState EntryState { get; }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget)
    {
        var old = (RenderTheaterMarker)oldWidget;
        return !ReferenceEquals(old.Theater, Theater) || !ReferenceEquals(old.EntryState, EntryState);
    }

    /// <remarks>Flutter's <c>_RenderTheaterMarker.of</c>.</remarks>
    internal static RenderTheaterMarker Of(BuildContext context, bool targetRootOverlay = false)
    {
        if (MaybeOf(context, targetRootOverlay) is { } marker)
        {
            return marker;
        }

        throw new FlutterError(
        [
            new ErrorSummary("No Overlay widget found."),
            new ErrorDescription(
                $"{Diagnostics.DescribeType(context.Widget.GetType())} widgets require an Overlay "
                + "widget ancestor.\n"
                + "An overlay lets widgets float on top of other widget children."),
            new ErrorHint(
                "To introduce an Overlay widget, you can either directly include one, or use a "
                + "widget that contains an Overlay itself, such as a Navigator, WidgetApp, "
                + "MaterialApp, or CupertinoApp."),
            .. context.DescribeMissingAncestor(typeof(Overlay)),
        ]);
    }

    /// <remarks>Flutter's <c>_RenderTheaterMarker.maybeOf</c>.</remarks>
    internal static RenderTheaterMarker? MaybeOf(
        BuildContext context,
        bool targetRootOverlay = false,
        bool createDependency = true)
    {
        if (!targetRootOverlay)
        {
            return createDependency
                ? LookupBoundary.DependOnInheritedWidgetOfExactType<RenderTheaterMarker>(context)
                : LookupBoundary.GetInheritedWidgetOfExactType<RenderTheaterMarker>(context);
        }

        InheritedElement? ancestor = RootMarkerElementOf(
            LookupBoundary.GetElementForInheritedWidgetOfExactType<RenderTheaterMarker>(context));
        if (ancestor is null)
        {
            return null;
        }

        return createDependency
            ? (RenderTheaterMarker)context.DependOnInheritedElement(ancestor, aspect: null)
            : (RenderTheaterMarker)ancestor.Widget;
    }

    /// <remarks>Flutter's <c>_RenderTheaterMarker._rootRenderTheaterMarkerOf</c>: the outermost marker
    /// reachable without crossing a <see cref="LookupBoundary"/>, which is the root Overlay of this
    /// view rather than of the whole app.</remarks>
    private static InheritedElement? RootMarkerElementOf(InheritedElement? markerElement)
    {
        if (markerElement is null)
        {
            return null;
        }

        InheritedElement? ancestor = null;
        markerElement.VisitAncestorElements(element =>
        {
            // Dart's `getElementForInheritedWidgetOfExactType` reads the element's own inherited map,
            // which includes the element itself; Plumix's starts at the parent, so check it here.
            ancestor = element is InheritedElement { Widget: RenderTheaterMarker } self
                ? self
                : LookupBoundary.GetElementForInheritedWidgetOfExactType<RenderTheaterMarker>(
                    element);
            return false;
        });

        return ancestor is null ? markerElement : RootMarkerElementOf(ancestor);
    }
}
