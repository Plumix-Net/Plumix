// Dart parity source: flutter/packages/flutter/lib/src/widgets/navigator.dart

using System.Collections;
using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;

#pragma warning disable CS8714

namespace Plumix.Widgets;

public sealed partial class NavigatorState : RestorationState<Navigator>
{
    private readonly RouteHistory _history = new();
    private readonly HashSet<RouteEntry> _entriesWaitingForSubtreeDisposal = [];
    private readonly List<NavigatorObservation> _observedRouteAdditions = [];
    private readonly Queue<NavigatorObservation> _observedRouteDeletions = new();
    private readonly HistoryProperty _serializableHistory = new();
    private readonly RestorableInt _rawNextPagelessRestorationScopeId = new(0);
    private readonly List<NavigatorObserver> _observers = [];
    private readonly List<NavigatorObserver> _effectiveObservers = [];

    private GlobalKey<OverlayState> _overlayKey;
    private HeroController? _heroControllerFromScope;
    private int _userGestureCount;
    private RouteEntry? _lastTopmostRoute;
    private string? _lastAnnouncedRouteName;
    private bool _flushingHistory;
    private bool _updatingPage;
    private bool _debugLocked;
    private readonly HashSet<int> _activePointers = [];

    public NavigatorState()
    {
        // Identity-based key: a label-based GlobalKey is a record and would collide across navigators.
        _overlayKey = new GlobalObjectKey<OverlayState>(this);
    }

    /// <summary>The focus node the navigator installs above its overlay; routes focus its enclosing scope.</summary>
    public FocusNode FocusNode { get; } = new();

    internal Navigator NavigatorWidget => (Navigator)StateWidget;

    private Navigator CurrentWidget => NavigatorWidget;

    protected override string? RestorationId => CurrentWidget.RestorationScopeId;

    public bool CanPop
    {
        get
        {
            bool seenOne = false;
            foreach (RouteEntry entry in _history)
            {
                if (!entry.IsPresent)
                {
                    continue;
                }

                if (entry.Route.WillHandlePopInternally)
                {
                    return true;
                }

                if (seenOne)
                {
                    return true;
                }

                seenOne = true;
            }

            return false;
        }
    }

    internal Route? CurrentRoute => LastRouteEntryWhereOrNull(RouteEntry.IsPresentPredicate)?.Route;

    public bool UserGestureInProgress => _userGestureCount > 0;

    /// <summary>The overlay this navigator installs its routes into.</summary>
    public OverlayState? Overlay => _overlayKey.CurrentState;

    /// <summary>Notifies while a user-driven route gesture is in progress.</summary>
    public ValueNotifier<bool> UserGestureInProgressNotifier { get; } = new(false);

    internal IReadOnlyList<RouteEntry> HistoryEntries => _history;

    public override void InitState()
    {
        base.InitState();
        SyncObservers(Array.Empty<NavigatorObserver>(), CurrentWidget.Observers);
        // Dart reads the inherited widget directly here because the context is not fully initialized
        // yet; the dependency itself is registered from DidChangeDependencies.
        var scope = Context.GetElementForInheritedWidgetOfExactType<HeroControllerScope>()?.Widget
            as HeroControllerScope;
        UpdateHeroController(scope?.Controller);
        ValidatePagesApi();
        if (CurrentWidget.ReportsRouteUpdateToEngine)
        {
            _ = SystemNavigator.SelectSingleEntryHistory();
        }

        ServicesBinding.Instance.AccessibilityFocus.AddListener(RecordLastFocus);
        _history.AddListener(HandleHistoryChanged);
    }

    // Record the last focused node in route entry.
    private void RecordLastFocus()
    {
        RouteEntry? entry = LastRouteEntryWhereOrNull(RouteEntry.IsPresentPredicate);
        if (entry is not null)
        {
            entry.LastFocusNode = ServicesBinding.Instance.AccessibilityFocus.Value;
        }
    }

    public override void DidUpdateWidget(Navigator oldWidget)
    {
        base.DidUpdateWidget(oldWidget);
        var oldNavigator = (Navigator)oldWidget;
        SyncObservers(oldNavigator.Observers, CurrentWidget.Observers);
        ValidatePagesApi();

        if (CurrentWidget.UsingPagesApi && !ReferenceEquals(oldNavigator.Pages, CurrentWidget.Pages)
            && !RestorePending)
        {
            UpdatePages();
        }

        foreach (RouteEntry entry in _history.ToArray())
        {
            if (entry.Route.IsInstalledIn(this))
            {
                entry.Route.ChangedExternalState();
            }
        }

    }

    public override void DidChangeDependencies()
    {
        base.DidChangeDependencies();
        UpdateHeroController(HeroControllerScope.MaybeOf(Context));
        foreach (RouteEntry entry in _history)
        {
            entry.Route.ChangedExternalState();
        }
    }

    public override void Activate()
    {
        base.Activate();
        UpdateEffectiveObservers();
        foreach (NavigatorObserver observer in _effectiveObservers)
        {
            observer.Navigator = this;
        }
    }

    public override void Deactivate()
    {
        foreach (NavigatorObserver observer in _effectiveObservers)
        {
            if (ReferenceEquals(observer.Navigator, this))
            {
                observer.Navigator = null;
            }
        }

        _effectiveObservers.Clear();
        base.Deactivate();
    }

    public override void Dispose()
    {
        ServicesBinding.Instance.AccessibilityFocus.RemoveListener(RecordLastFocus);
        _history.RemoveListener(HandleHistoryChanged);
        DidStopUserGesture();
        UpdateHeroController(null);
        FocusNode.Dispose();

        ForcedDisposeAllRouteEntries();
        UserGestureInProgressNotifier.Dispose();
        _rawNextPagelessRestorationScopeId.Dispose();
        _serializableHistory.Dispose();
        foreach (var observer in _observers)
        {
            if (ReferenceEquals(observer.Navigator, this))
            {
                observer.Navigator = null;
            }
        }

        _observers.Clear();
        _effectiveObservers.Clear();
        base.Dispose();
    }

    public override Widget Build(BuildContext context)
    {
        // Hides the HeroControllerScope for the widget subtree so that a nested navigator underneath
        // does not pick up the hero controller above this level.
        return HeroControllerScope.None(new NotificationListener<NavigationNotification>(
            onNotification: HandleNavigationNotification,
            child: new NavigatorScope(
                this,
                new Listener(
                    onPointerDown: HandlePointerDown,
                    onPointerUp: HandlePointerUpOrCancel,
                    onPointerCancel: HandlePointerUpOrCancel,
                    child: new AbsorbPointer(
                        absorbing: false,
                        child: new FocusTraversalGroup(
                            policy: FocusTraversalGroup.MaybeOf(context),
                            child: new Focus(
                                focusNode: FocusNode,
                                autofocus: true,
                                skipTraversal: true,
                                includeSemantics: false,
                                child: new UnmanagedRestorationScope(
                                    bucket: Bucket,
                                    child: new Overlay(
                                        initialEntries: Overlay is null ? AllRouteOverlayEntries() : [],
                                        clipBehavior: CurrentWidget.ClipBehavior,
                                        key: _overlayKey)))))))));
    }

    private void HandlePointerDown(PointerDownEvent pointer) => _activePointers.Add(pointer.Pointer);

    private void HandlePointerUpOrCancel(PointerEvent pointer) => _activePointers.Remove(pointer.Pointer);

    private void AfterNavigation(Route? route)
    {
        if (!Constants.KReleaseMode)
        {
            Dictionary<string, object?>? routeData = null;
            if (route is not null)
            {
                var settings = new Dictionary<string, object?> { ["name"] = route.Settings.Name };
                if (route.Settings.Arguments is { } arguments)
                {
                    settings["arguments"] = Json.Encode(JsonArgument(arguments));
                }

                routeData = new Dictionary<string, object?>
                {
                    ["description"] = route is TransitionRoute transition ? transition.DebugLabel : route.ToString(),
                    ["settings"] = settings,
                };
            }

            BindingBase.PostEvent("Flutter.Navigation", new Dictionary<string, object?> { ["route"] = routeData });
        }

        // Explicit C# root teardown can remove routes at idle after the overlay was deactivated.
        if (SchedulerBinding.Instance.SchedulerPhase == SchedulerPhase.Idle
            && _overlayKey.CurrentContext is Element { LifecycleState: ElementLifecycleState.Active } overlayContext)
        {
            RenderAbsorbPointer? absorber = overlayContext.FindAncestorRenderObjectOfType<RenderAbsorbPointer>();
            SetState(() =>
            {
                if (absorber is not null)
                {
                    absorber.Absorbing = true;
                }
            });
        }

        foreach (int pointer in _activePointers.ToArray())
        {
            WidgetsBinding.Instance.CancelPointer(pointer);
        }
    }

    private static object? JsonArgument(object? value) => JsonArgument(value, new HashSet<object>(
        ReferenceEqualityComparer.Instance));

    private static object? JsonArgument(object? value, HashSet<object> ancestors)
    {
        if (value is null or string or bool or byte or sbyte or short or ushort
            or int or uint or long or ulong or float or double or decimal)
        {
            return value;
        }

        if (value is not IEnumerable)
        {
            return value.ToString();
        }

        if (!ancestors.Add(value))
        {
            throw new ArgumentException("Cyclic route arguments cannot be JSON encoded.");
        }

        try
        {
            if (value is IDictionary map)
            {
                var result = new Dictionary<string, object?>();
                foreach (DictionaryEntry entry in map)
                {
                    string key = entry.Key as string ?? throw new ArgumentException("JSON map keys must be strings.");
                    result[key] = JsonArgument(entry.Value, ancestors);
                }

                return result;
            }

            return ((IEnumerable)value).Cast<object?>().Select(item => JsonArgument(item, ancestors)).ToArray();
        }
        finally
        {
            ancestors.Remove(value);
        }
    }

    /// <summary>
    /// Dart's <c>NotificationListener&lt;NavigationNotification&gt;</c> in <c>NavigatorState.build</c>:
    /// a notification that already reports a handled pop, or a navigator that cannot handle one, passes
    /// through untouched; otherwise this navigator absorbs it and re-dispatches an upgraded one from its
    /// own context, which sits above this listener.
    /// </summary>
    private bool HandleNavigationNotification(NavigationNotification notification)
    {
        // If the state of this Navigator does not change whether or not the whole framework can pop,
        // propagate the Notification as-is.
        if (notification.CanHandlePop || !GetNavigatorCanHandlePop())
        {
            return false;
        }

        // Otherwise, dispatch a new Notification with the correct canPop and stop the propagation of
        // the old Notification.
        new NavigationNotification(canHandlePop: true).Dispatch(Context);
        return true;
    }

    /// <summary>Dart's <c>NavigatorState._getNavigatorCanHandlePop</c>.</summary>
    private bool GetNavigatorCanHandlePop()
    {
        if (CanPop)
        {
            return true;
        }

        RouteEntry? lastEntry = GetRouteBefore(_history.Count - 1, RouteEntry.IsPresentPredicate);
        return lastEntry is not null && lastEntry.Route.PopDisposition == RoutePopDisposition.DoNotPop;
    }

    /// <summary>
    /// Dart's <c>NavigatorState._handleHistoryChanged</c>: every structural change to the route stack
    /// dispatches a <see cref="NavigationNotification"/>, deferred to a post-frame callback unless the
    /// post-frame callbacks are already running, so nothing is dispatched in the middle of a build.
    /// </summary>
    private void HandleHistoryChanged()
    {
        // Avoid dispatching a notification in the middle of a build.
        if (SchedulerBinding.Instance.SchedulerPhase == SchedulerPhase.PostFrameCallbacks)
        {
            new NavigationNotification(GetNavigatorCanHandlePop()).Dispatch(Context);
            return;
        }

        SchedulerBinding.Instance.AddPostFrameCallback(_ =>
        {
            if (!Mounted)
            {
                return;
            }

            new NavigationNotification(GetNavigatorCanHandlePop()).Dispatch(Context);
        });
    }

    // -------------------------------------------------------------------------------------------------
    // Restoration
    // -------------------------------------------------------------------------------------------------

    protected override void RestoreState(RestorationBucket? oldBucket, bool initialRestore)
    {
        RegisterForRestoration(_rawNextPagelessRestorationScopeId, "id");
        RegisterForRestoration(_serializableHistory, "history");

        ForcedDisposeAllRouteEntries();
        _overlayKey = new GlobalObjectKey<OverlayState>(new object());

        _history.AddRange(_serializableHistory.RestoreEntriesForPage(null, this));

        foreach (Page page in CurrentWidget.Pages ?? [])
        {
            var entry = new RouteEntry(page.CreateRoute(Context), RouteLifecycle.Add, pageBased: true);
            if (!ReferenceEquals(entry.Route.Settings, page))
            {
                throw new InvalidOperationException(
                    "The Settings of a page-based Route must return the Page object. Please set the settings to "
                    + "the Page in the Page.CreateRoute method.");
            }

            _history.Add(entry);
            _history.AddRange(_serializableHistory.RestoreEntriesForPage(entry, this));
        }

        if (!_serializableHistory.HasData
            && (!CurrentWidget.UsingPagesApi || CurrentWidget.InitialRouteName is not null))
        {
            _history.AddRange(CreateInitialRouteEntries());
        }

        if (_history.Count == 0)
        {
            throw new InvalidOperationException("The Navigator could not generate any initial route.");
        }

        FlushWithLock();
    }

    protected override void DidToggleBucket(RestorationBucket? oldBucket)
    {
        base.DidToggleBucket(oldBucket);
        if (Bucket is not null)
        {
            _serializableHistory.Update(_history);
        }
        else
        {
            _serializableHistory.Clear();
        }
    }

    private int NextPagelessRestorationScopeId => _rawNextPagelessRestorationScopeId.Value++;

    /// <summary>Flutter's <c>NavigatorState._getRouteById</c>.</summary>
    public Route? GetRouteById(string id) =>
        FirstRouteEntryWhereOrNull(entry => string.Equals(entry.RestorationId, id, StringComparison.Ordinal))?.Route;

    public string RestorablePopAndPushNamed(string routeName, object? result = null, object? arguments = null)
    {
        Pop(result);
        return RestorablePushNamed(routeName, arguments);
    }

    public string RestorablePushNamed(string routeName, object? arguments = null)
    {
        var entry = RestorationInformation
            .Named(routeName, arguments, NextPagelessRestorationScopeId)
            .ToRouteEntry(this, RouteLifecycle.Push);
        PushEntry(entry);
        return entry.RestorationId!;
    }

    public string RestorablePushReplacementNamed(string routeName, object? arguments = null, object? result = null)
    {
        var entry = RestorationInformation
            .Named(routeName, arguments, NextPagelessRestorationScopeId)
            .ToRouteEntry(this, RouteLifecycle.PushReplace);
        PushReplacementEntry(entry, result);
        return entry.RestorationId!;
    }

    public string RestorablePushNamedAndRemoveUntil(
        string newRouteName,
        RoutePredicate predicate,
        object? arguments = null)
    {
        var entry = RestorationInformation
            .Named(newRouteName, arguments, NextPagelessRestorationScopeId)
            .ToRouteEntry(this, RouteLifecycle.Push);
        PushEntryAndRemoveUntil(entry, predicate);
        return entry.RestorationId!;
    }

    public string RestorablePush(RestorableRouteBuilder routeBuilder, object? arguments = null)
    {
        var entry = CreateAnonymousEntry(routeBuilder, arguments, RouteLifecycle.Push);
        PushEntry(entry);
        return entry.RestorationId!;
    }

    public string RestorablePushReplacement(
        RestorableRouteBuilder routeBuilder,
        object? arguments = null,
        object? result = null)
    {
        var entry = CreateAnonymousEntry(routeBuilder, arguments, RouteLifecycle.PushReplace);
        PushReplacementEntry(entry, result);
        return entry.RestorationId!;
    }

    public string RestorablePushAndRemoveUntil(
        RestorableRouteBuilder newRouteBuilder,
        RoutePredicate predicate,
        object? arguments = null)
    {
        var entry = CreateAnonymousEntry(newRouteBuilder, arguments, RouteLifecycle.Push);
        PushEntryAndRemoveUntil(entry, predicate);
        return entry.RestorationId!;
    }

    public string RestorableReplace(Route oldRoute, RestorableRouteBuilder newRouteBuilder, object? arguments = null)
    {
        var entry = CreateAnonymousEntry(newRouteBuilder, arguments, RouteLifecycle.Replace);
        ReplaceEntry(entry, oldRoute);
        return entry.RestorationId!;
    }

    public string RestorableReplaceRouteBelow(
        Route anchorRoute,
        RestorableRouteBuilder newRouteBuilder,
        object? arguments = null)
    {
        var entry = CreateAnonymousEntry(newRouteBuilder, arguments, RouteLifecycle.Replace);
        ReplaceEntryBelow(entry, anchorRoute);
        return entry.RestorationId!;
    }

    private RouteEntry CreateAnonymousEntry(
        RestorableRouteBuilder routeBuilder,
        object? arguments,
        RouteLifecycle initialState)
    {
        ArgumentNullException.ThrowIfNull(routeBuilder);
        return RestorationInformation
            .Anonymous(routeBuilder, arguments, NextPagelessRestorationScopeId)
            .ToRouteEntry(this, initialState);
    }

    // -------------------------------------------------------------------------------------------------
    // Imperative history operations
    // -------------------------------------------------------------------------------------------------

    public Task<object?> PopAndPushNamed(string routeName, object? result = null, object? arguments = null)
    {
        Pop(result);
        return PushNamed(routeName, arguments);
    }

    public Task<object?> Push(Route route)
    {
        ArgumentNullException.ThrowIfNull(route);
        PushEntry(new RouteEntry(route, RouteLifecycle.Push, pageBased: false));
        return route.Popped;
    }

    public Task<object?> PushAndRemoveUntil(Route newRoute, RoutePredicate predicate)
    {
        ArgumentNullException.ThrowIfNull(newRoute);
        ArgumentNullException.ThrowIfNull(predicate);
        PushEntryAndRemoveUntil(new RouteEntry(newRoute, RouteLifecycle.Push, pageBased: false), predicate);
        return newRoute.Popped;
    }

    public Task<object?> PushNamed(string routeName, object? arguments = null)
    {
        return Push(ResolveRouteLocation(routeName, arguments));
    }

    public Task<object?> PushNamed(RouteData routeData)
    {
        ArgumentNullException.ThrowIfNull(routeData);
        return Push(ResolveRouteData(routeData));
    }

    public Task<object?> PushNamedAndRemoveUntil(string routeName, RoutePredicate predicate, object? arguments = null)
    {
        return PushAndRemoveUntil(ResolveRouteLocation(routeName, arguments), predicate);
    }

    public Task<object?> PushNamedAndRemoveUntil(RouteData routeData, RoutePredicate predicate)
    {
        ArgumentNullException.ThrowIfNull(routeData);
        return PushAndRemoveUntil(ResolveRouteData(routeData), predicate);
    }

    public Task<object?> PushReplacement(Route newRoute, object? result = null)
    {
        ArgumentNullException.ThrowIfNull(newRoute);
        PushReplacementEntry(new RouteEntry(newRoute, RouteLifecycle.PushReplace, pageBased: false), result);
        return newRoute.Popped;
    }

    public Task<object?> PushReplacementNamed(string routeName, object? arguments = null, object? result = null)
    {
        return PushReplacement(ResolveRouteLocation(routeName, arguments), result);
    }

    public Task<object?> PushReplacementNamed(RouteData routeData, object? result = null)
    {
        ArgumentNullException.ThrowIfNull(routeData);
        return PushReplacement(ResolveRouteData(routeData), result);
    }

    /// <summary>Flutter's <c>Navigator.replace</c>: swaps <paramref name="oldRoute"/> without a transition.</summary>
    public void Replace(Route oldRoute, Route newRoute)
    {
        ArgumentNullException.ThrowIfNull(oldRoute);
        ArgumentNullException.ThrowIfNull(newRoute);
        if (ReferenceEquals(oldRoute, newRoute))
        {
            return;
        }

        ReplaceEntry(new RouteEntry(newRoute, RouteLifecycle.Replace, pageBased: false), oldRoute);
    }

    /// <summary>Flutter's <c>Navigator.replaceRouteBelow</c>.</summary>
    public void ReplaceRouteBelow(Route anchorRoute, Route newRoute)
    {
        ArgumentNullException.ThrowIfNull(anchorRoute);
        ArgumentNullException.ThrowIfNull(newRoute);
        ReplaceEntryBelow(new RouteEntry(newRoute, RouteLifecycle.Replace, pageBased: false), anchorRoute);
    }

    public Task<bool> MaybePop(object? result = null)
    {
        using EventLoop.FrameworkThreadScope scope = EventLoop.EnterFrameworkThread();
        return MaybePopCore(result);
    }

    private async Task<bool> MaybePopCore(object? result)
    {
        RouteEntry? lastEntry = LastRouteEntryWhereOrNull(RouteEntry.IsPresentPredicate);
        if (lastEntry is null)
        {
            return false;
        }

        Route route = lastEntry.Route;
        Task<RoutePopDisposition> decision = route.WillPop();
        await Task.Yield();
        if (await decision == RoutePopDisposition.DoNotPop)
        {
            return true;
        }

        if (!Mounted || !ReferenceEquals(lastEntry, LastRouteEntryWhereOrNull(RouteEntry.IsPresentPredicate)))
        {
            return true;
        }

        switch (route.PopDisposition)
        {
            case RoutePopDisposition.Bubble:
                return false;
            case RoutePopDisposition.DoNotPop:
                route.OnPopInvokedWithResult(didPop: false, result);
                return true;
            case RoutePopDisposition.Pop:
                Pop(result);
                return true;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    public void Pop(object? result = null)
    {
        CheckNotLocked();
        RouteEntry entry = LastRouteEntryWhereOrNull(RouteEntry.IsPresentPredicate)
                           ?? throw new InvalidOperationException("Navigator cannot pop without a current route.");
        RunHistoryOperation(() =>
        {
#pragma warning disable CS0618 // Dart's deprecated `onPopPage` is still honored.
            if (entry.PageBased && CurrentWidget.OnPopPage is { } onPopPage)
#pragma warning restore CS0618
            {
                // The callback decides; a `false` answer leaves the route, even the only one, in place.
                if (onPopPage(entry.Route, result))
                {
                    if (entry.CurrentState <= RouteLifecycle.Idle)
                    {
                        // The entry may have been disposed if the pop finishes synchronously.
                        entry.CurrentState = RouteLifecycle.Pop;
                    }

                    entry.Route.OnPopInvokedWithResult(true, result);
                }
            }
            else
            {
                // A page-based route runs its own pop so the transition plays; `HandlePop` then asks the owner to
                // drop the page through `OnDidRemovePage`.
                entry.Pop(result, imperativeRemoval: true);
            }

            if (entry.CurrentState == RouteLifecycle.Pop)
            {
                FlushHistoryUpdates(rearrangeOverlay: false);
            }
        });
        AfterNavigation(entry.Route);
    }

    internal Task<bool> MaybePopFromUserGesture(object? result = null)
    {
        using EventLoop.FrameworkThreadScope scope = EventLoop.EnterFrameworkThread();
        return PopFromUserGestureCore(result);
    }

    private async Task<bool> PopFromUserGestureCore(object? result)
    {
        DidStartUserGesture();
        try
        {
            return await MaybePop(result);
        }
        finally
        {
            DidStopUserGesture();
        }
    }

    public void PopUntil(RoutePredicate predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        RouteEntry? candidate = LastRouteEntryWhereOrNull(RouteEntry.IsPresentPredicate);
        while (candidate is not null && !predicate(candidate.Route))
        {
            Pop();
            candidate = LastRouteEntryWhereOrNull(RouteEntry.IsPresentPredicate);
        }
    }

    public void PopUntilWithResult(RoutePredicate predicate, object? result)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        RouteEntry? candidate = LastRouteEntryWhereOrNull(RouteEntry.IsPresentPredicate);
        while (candidate is not null && !predicate(candidate.Route))
        {
            RouteEntry? next = LastRouteEntryWhereOrNull(entry => entry.IsPresent && entry != candidate);
            Pop(next is not null && !next.Route.WillHandlePopInternally && predicate(next.Route) ? result : null);
            candidate = LastRouteEntryWhereOrNull(RouteEntry.IsPresentPredicate);
        }
    }

    public void RemoveRoute(Route route, object? result = null)
    {
        bool wasCurrent = false;
        RunHistoryOperation(() =>
        {
            ArgumentNullException.ThrowIfNull(route);
            RouteEntry entry = _history.FirstOrDefault(candidate => ReferenceEquals(candidate.Route, route))
                               ?? throw new InvalidOperationException("Route is not present in Navigator history.");
            wasCurrent = entry.Route.IsCurrent;
            entry.Complete(result, isReplaced: false, imperativeRemoval: true);
            FlushHistoryUpdates(rearrangeOverlay: false);
        });
        if (wasCurrent)
        {
            AfterNavigation(CurrentRoute);
        }
    }

    public void RemoveRouteBelow(Route anchorRoute, object? result = null)
    {
        RunHistoryOperation(() =>
        {
            ArgumentNullException.ThrowIfNull(anchorRoute);
            int anchorIndex = _history.FindIndex(entry => ReferenceEquals(entry.Route, anchorRoute) && entry.IsPresent);
            if (anchorIndex < 0)
            {
                throw new InvalidOperationException("Anchor route is not present in Navigator history.");
            }

            int index = GetIndexBefore(anchorIndex - 1, RouteEntry.IsPresentPredicate);
            if (index < 0)
            {
                throw new InvalidOperationException("Anchor route does not have a route below it.");
            }

            _history[index].Complete(result, isReplaced: false, imperativeRemoval: true);
            FlushHistoryUpdates(rearrangeOverlay: false);
        });
    }

    public void DidStartUserGesture()
    {
        RouteEntry? entry = LastRouteEntryWhereOrNull(RouteEntry.WillBePresentPredicate);
        if (entry is null)
        {
            return;
        }

        _userGestureCount += 1;
        UserGestureInProgressNotifier.Value = true;
        if (_userGestureCount > 1)
        {
            return;
        }

        Route? previousRoute = entry.Route.WillHandlePopInternally
            ? null
            : GetRouteBefore(_history.IndexOf(entry) - 1, RouteEntry.WillBePresentPredicate)?.Route;
        NotifyObserversStartUserGesture(entry.Route, previousRoute);
    }

    public void DidStopUserGesture()
    {
        if (_userGestureCount == 0)
        {
            return;
        }

        _userGestureCount -= 1;
        UserGestureInProgressNotifier.Value = _userGestureCount > 0;
        if (_userGestureCount > 0)
        {
            return;
        }

        NotifyObserversStopUserGesture();
    }

    private void PushEntry(RouteEntry entry)
    {
        RunHistoryOperation(() =>
        {
            _history.Add(entry);
            FlushHistoryUpdates();
        });
        AfterNavigation(entry.Route);
    }

    private void PushReplacementEntry(RouteEntry entry, object? result)
    {
        RunHistoryOperation(() =>
        {
            RouteEntry? oldEntry = LastRouteEntryWhereOrNull(RouteEntry.IsPresentPredicate);
            oldEntry?.Complete(result, isReplaced: true, imperativeRemoval: true);
            _history.Add(entry);
            FlushHistoryUpdates();
        });
        AfterNavigation(entry.Route);
    }

    private void PushEntryAndRemoveUntil(RouteEntry entry, RoutePredicate predicate)
    {
        RunHistoryOperation(() =>
        {
            int index = _history.Count - 1;
            _history.Add(entry);
            while (index >= 0 && !predicate(_history[index].Route))
            {
                if (_history[index].IsPresent)
                {
                    _history[index].Complete(null, isReplaced: false, imperativeRemoval: true);
                }

                index -= 1;
            }

            FlushHistoryUpdates();
        });
        AfterNavigation(entry.Route);
    }

    private void ReplaceEntry(RouteEntry entry, Route oldRoute)
    {
        RunHistoryOperation(() =>
        {
            int index = _history.FindIndex(candidate =>
                ReferenceEquals(candidate.Route, oldRoute) && candidate.IsPresent);
            if (index < 0)
            {
                throw new InvalidOperationException("The old route is not present in Navigator history.");
            }

            _history.Insert(index + 1, entry);
            _history[index].Complete(null, isReplaced: true, imperativeRemoval: true);
            FlushHistoryUpdates();
        });
        if (entry.Route.IsCurrent)
        {
            AfterNavigation(entry.Route);
        }
    }

    private void ReplaceEntryBelow(RouteEntry entry, Route anchorRoute)
    {
        RunHistoryOperation(() =>
        {
            int anchorIndex = _history.FindIndex(candidate =>
                ReferenceEquals(candidate.Route, anchorRoute) && candidate.IsPresent);
            if (anchorIndex < 0)
            {
                throw new InvalidOperationException("The anchor route is not present in Navigator history.");
            }

            int index = GetIndexBefore(anchorIndex - 1, RouteEntry.IsPresentPredicate);
            if (index < 0)
            {
                throw new InvalidOperationException("Anchor route does not have a route below it.");
            }

            _history.Insert(index + 1, entry);
            _history[index].Complete(null, isReplaced: true, imperativeRemoval: true);
            FlushHistoryUpdates();
        });
    }

    // -------------------------------------------------------------------------------------------------
    // Declarative pages
    // -------------------------------------------------------------------------------------------------

    /// <summary>Flutter's <c>NavigatorState._updatePages</c>.</summary>
    private void UpdatePages()
    {
        CheckDuplicatedPageKeys();
        _updatingPage = true;

        IReadOnlyList<Page> pages = CurrentWidget.Pages!;
        bool needsExplicitDecision = false;
        int newPagesBottom = 0;
        int oldEntriesBottom = 0;
        int newPagesTop = pages.Count - 1;
        int oldEntriesTop = _history.Count - 1;

        var newHistory = new List<RouteEntry>();
        var pageRouteToPagelessRoutes = new RouteRecordMap<RouteEntry, List<RouteEntry>>();
        RouteEntry? previousOldPageRouteEntry = null;

        // Phase 1: sync from the bottom while the pages still match.
        while (oldEntriesBottom <= oldEntriesTop)
        {
            RouteEntry oldEntry = _history[oldEntriesBottom];
            if (!oldEntry.PageBased)
            {
                AddPagelessRoute(pageRouteToPagelessRoutes, previousOldPageRouteEntry, oldEntry);
                oldEntriesBottom += 1;
                continue;
            }

            if (newPagesBottom > newPagesTop)
            {
                break;
            }

            Page newPage = pages[newPagesBottom];
            if (!oldEntry.CanUpdateFrom(newPage))
            {
                break;
            }

            previousOldPageRouteEntry = oldEntry;
            oldEntry.Route.UpdateSettings(newPage);
            newHistory.Add(oldEntry);
            newPagesBottom += 1;
            oldEntriesBottom += 1;
        }

        // Phase 2: scan from the top without syncing, collecting the pageless routes above the last match.
        var unattachedPagelessRoutes = new List<RouteEntry>();
        while (oldEntriesBottom <= oldEntriesTop && newPagesBottom <= newPagesTop)
        {
            RouteEntry oldEntry = _history[oldEntriesTop];
            if (!oldEntry.PageBased)
            {
                unattachedPagelessRoutes.Add(oldEntry);
                oldEntriesTop -= 1;
                continue;
            }

            if (!oldEntry.CanUpdateFrom(pages[newPagesTop]))
            {
                break;
            }

            if (unattachedPagelessRoutes.Count > 0)
            {
                pageRouteToPagelessRoutes.TryAdd(oldEntry, [.. unattachedPagelessRoutes]);
                unattachedPagelessRoutes.Clear();
            }

            oldEntriesTop -= 1;
            newPagesTop -= 1;
        }

        oldEntriesTop += unattachedPagelessRoutes.Count;

        // Phase 3a: index the old middle by page key.
        int oldEntriesBottomToScan = oldEntriesBottom;
        var pageKeyToOldEntry = new Dictionary<Key, RouteEntry>();
        var phantomEntries = new HashSet<RouteEntry>();
        while (oldEntriesBottomToScan <= oldEntriesTop)
        {
            RouteEntry oldEntry = _history[oldEntriesBottomToScan];
            oldEntriesBottomToScan += 1;
            if (!oldEntry.PageBased)
            {
                continue;
            }

            var page = (Page)oldEntry.Route.Settings;
            if (page.Key is null)
            {
                continue;
            }

            if (!oldEntry.WillBePresent)
            {
                phantomEntries.Add(oldEntry);
                continue;
            }

            pageKeyToOldEntry[page.Key] = oldEntry;
        }

        // Phase 3b: walk the new middle, reusing keyed entries and creating the rest.
        while (newPagesBottom <= newPagesTop)
        {
            Page nextPage = pages[newPagesBottom];
            newPagesBottom += 1;
            if (nextPage.Key is null
                || !pageKeyToOldEntry.TryGetValue(nextPage.Key, out RouteEntry? matchingEntry)
                || !matchingEntry.CanUpdateFrom(nextPage))
            {
                var newEntry = new RouteEntry(
                    nextPage.CreateRoute(Context),
                    RouteLifecycle.Staging,
                    pageBased: true);
                needsExplicitDecision = true;
                if (!ReferenceEquals(newEntry.Route.Settings, nextPage))
                {
                    throw new InvalidOperationException(
                        "The Settings of a page-based Route must return the Page object. Please set the settings "
                        + "to the Page in the Page.CreateRoute method.");
                }

                newHistory.Add(newEntry);
                continue;
            }

            pageKeyToOldEntry.Remove(nextPage.Key);
            matchingEntry.Route.UpdateSettings(nextPage);
            newHistory.Add(matchingEntry);
        }

        // Phase 3c: everything left in the old middle is leaving.
        var locationToExitingPageRoute = new RouteRecordMap<RouteTransitionRecord, RouteTransitionRecord>();
        while (oldEntriesBottom <= oldEntriesTop)
        {
            RouteEntry potentialEntryToRemove = _history[oldEntriesBottom];
            oldEntriesBottom += 1;
            if (!potentialEntryToRemove.PageBased)
            {
                AddPagelessRoute(pageRouteToPagelessRoutes, previousOldPageRouteEntry, potentialEntryToRemove);
                if (previousOldPageRouteEntry!.IsWaitingForExitingDecision && potentialEntryToRemove.WillBePresent)
                {
                    potentialEntryToRemove.MarkNeedsExitingDecision();
                }

                continue;
            }

            var potentialPageToRemove = (Page)potentialEntryToRemove.Route.Settings;
            if (potentialPageToRemove.Key is null
                || pageKeyToOldEntry.ContainsKey(potentialPageToRemove.Key)
                || phantomEntries.Contains(potentialEntryToRemove))
            {
                locationToExitingPageRoute[previousOldPageRouteEntry] = potentialEntryToRemove;
                if (potentialEntryToRemove.WillBePresent)
                {
                    potentialEntryToRemove.MarkNeedsExitingDecision();
                }
            }

            previousOldPageRouteEntry = potentialEntryToRemove;
        }

        newPagesTop = pages.Count - 1;
        oldEntriesTop = _history.Count - 1;

        // Phase 4: sync the top region skipped by phase 2.
        while (oldEntriesBottom <= oldEntriesTop && newPagesBottom <= newPagesTop)
        {
            RouteEntry oldEntry = _history[oldEntriesBottom];
            if (!oldEntry.PageBased)
            {
                AddPagelessRoute(pageRouteToPagelessRoutes, previousOldPageRouteEntry, oldEntry);
                oldEntriesBottom += 1;
                continue;
            }

            previousOldPageRouteEntry = oldEntry;
            oldEntry.Route.UpdateSettings(pages[newPagesBottom]);
            newHistory.Add(oldEntry);
            oldEntriesBottom += 1;
            newPagesBottom += 1;
        }

        // Phase 5: let the transition delegate merge entering and exiting routes.
        needsExplicitDecision = needsExplicitDecision || locationToExitingPageRoute.Count > 0;
        IReadOnlyList<RouteEntry> results = newHistory;
        if (needsExplicitDecision)
        {
            results = CurrentWidget.TransitionDelegate
                .Transition(
                    newHistory,
                    locationToExitingPageRoute,
                    pageRouteToPagelessRoutes.Project<RouteTransitionRecord, IReadOnlyList<RouteTransitionRecord>>())
                .Cast<RouteEntry>()
                .ToList();
        }

        // Phase 6: rebuild the history, re-attaching each page route's pageless routes.
        _history.Clear();
        if (pageRouteToPagelessRoutes.TryGetValue(null, out List<RouteEntry>? bottomPageless))
        {
            _history.AddRange(bottomPageless);
        }

        foreach (RouteEntry result in results)
        {
            _history.Add(result);
            if (pageRouteToPagelessRoutes.TryGetValue(result, out List<RouteEntry>? pageless))
            {
                _history.AddRange(pageless);
            }
        }

        _updatingPage = false;
        FlushWithLock();
    }

    private static void AddPagelessRoute(
        RouteRecordMap<RouteEntry, List<RouteEntry>> pageRouteToPagelessRoutes,
        RouteEntry? page,
        RouteEntry entry)
    {
        if (!pageRouteToPagelessRoutes.TryGetValue(page, out List<RouteEntry>? routes))
        {
            routes = [];
            pageRouteToPagelessRoutes[page] = routes;
        }

        routes.Add(entry);
    }

    private void CheckDuplicatedPageKeys()
    {
        var keys = new HashSet<Key>();
        foreach (Page page in CurrentWidget.Pages!)
        {
            if (page.Key is not null && !keys.Add(page.Key))
            {
                throw new InvalidOperationException($"The Navigator.Pages list contains the duplicate key {page.Key}.");
            }
        }
    }

    private void ValidatePagesApi()
    {
        if (!CurrentWidget.UsingPagesApi)
        {
            return;
        }

        if (CurrentWidget.Pages!.Count == 0)
        {
            throw new InvalidOperationException(
                "The Navigator.Pages must not be empty to use the Navigator.Pages API.");
        }

#pragma warning disable CS0618 // Dart's deprecated `onPopPage` is still honored.
        if ((CurrentWidget.OnDidRemovePage is null) == (CurrentWidget.OnPopPage is null))
#pragma warning restore CS0618
        {
            throw new InvalidOperationException(
                "Either onDidRemovePage or onPopPage must be provided to use the "
                + "Navigator.pages API but not both.");
        }
    }

    // -------------------------------------------------------------------------------------------------
    // The flush
    // -------------------------------------------------------------------------------------------------

    private void CheckNotLocked() => DebugAssertions.Assert(
        !_debugLocked,
        "Navigator history is locked while a route operation is in progress.");

    internal void FlushWithLock(bool rearrangeOverlay = true) =>
        RunHistoryOperation(() => FlushHistoryUpdates(rearrangeOverlay));

    private void RunHistoryOperation(Action mutation)
    {
        CheckNotLocked();
        _debugLocked = true;
        try
        {
            mutation();
        }
        finally
        {
            _debugLocked = false;
        }
    }

    /// <summary>Flutter's <c>NavigatorState._flushHistoryUpdates</c>.</summary>
    internal void FlushHistoryUpdates(bool rearrangeOverlay = true)
    {
        if (_updatingPage)
        {
            return;
        }

        _flushingHistory = true;
        int index = _history.Count - 1;
        RouteEntry? next = null;
        RouteEntry? entry = index >= 0 ? _history[index] : null;
        RouteEntry? previous = index > 0 ? _history[index - 1] : null;
        bool canRemoveOrAdd = false;
        Route? poppedRoute = null;
        bool seenTopActiveRoute = false;
        var toBeDisposed = new List<RouteEntry>();

        while (index >= 0)
        {
            bool advance = true;
            switch (entry!.CurrentState)
            {
                case RouteLifecycle.Add:
                    entry.HandleAdd(this, GetRouteBefore(index - 1, RouteEntry.IsPresentPredicate)?.Route);
                    advance = false;
                    break;

                case RouteLifecycle.Adding:
                    if (canRemoveOrAdd || next is null)
                    {
                        entry.DidAdd(this, isNewFirst: next is null);
                        advance = false;
                    }

                    break;

                case RouteLifecycle.Push:
                case RouteLifecycle.PushReplace:
                case RouteLifecycle.Replace:
                    Route? previousPresentForPush = GetRouteBefore(index - 1, RouteEntry.IsPresentPredicate)?.Route;
                    entry.HandlePush(
                        this,
                        isNewFirst: next is null,
                        previous: previous?.Route,
                        previousPresent: previousPresentForPush);
                    if (entry.CurrentState == RouteLifecycle.Idle)
                    {
                        advance = false;
                    }

                    break;

                case RouteLifecycle.Pushing:
                    if (!seenTopActiveRoute && poppedRoute is not null)
                    {
                        entry.HandleDidPopNext(poppedRoute);
                    }

                    seenTopActiveRoute = true;
                    break;

                case RouteLifecycle.Idle:
                    if (!seenTopActiveRoute && poppedRoute is not null)
                    {
                        entry.HandleDidPopNext(poppedRoute);
                    }

                    seenTopActiveRoute = true;
                    canRemoveOrAdd = true;
                    break;

                case RouteLifecycle.Pop:
                    Route? previousPresentForPop = GetRouteBefore(index, RouteEntry.WillBePresentPredicate)?.Route;
                    if (!entry.HandlePop(this, previousPresentForPop))
                    {
                        advance = false;
                        break;
                    }

                    if (!seenTopActiveRoute)
                    {
                        if (poppedRoute is not null)
                        {
                            entry.HandleDidPopNext(poppedRoute);
                        }

                        poppedRoute = entry.Route;
                    }

                    _observedRouteDeletions.Enqueue(
                        new NavigatorPopObservation(entry.Route, previousPresentForPop));
                    if (entry.CurrentState == RouteLifecycle.Dispose)
                    {
                        advance = false;
                        break;
                    }

                    canRemoveOrAdd = true;
                    break;

                case RouteLifecycle.Popping:
                    break;

                case RouteLifecycle.Complete:
                    entry.HandleComplete();
                    advance = false;
                    break;

                case RouteLifecycle.Remove:
                    if (!seenTopActiveRoute && entry.Route.Installed)
                    {
                        if (poppedRoute is not null)
                        {
                            entry.HandleDidPopNext(poppedRoute);
                        }

                        poppedRoute = null;
                    }

                    entry.HandleRemoval(this, GetRouteBefore(index, RouteEntry.WillBePresentPredicate)?.Route);
                    advance = false;
                    break;

                case RouteLifecycle.Removing:
                    if (!canRemoveOrAdd && next is not null)
                    {
                        break;
                    }

                    entry.CurrentState = RouteLifecycle.Dispose;
                    advance = false;
                    break;

                case RouteLifecycle.Dispose:
                    toBeDisposed.Add(_history[index]);
                    _history.RemoveAt(index);
                    entry = next;
                    break;

                default:
                    throw new InvalidOperationException($"Unexpected route lifecycle {entry.CurrentState}.");
            }

            if (!advance)
            {
                continue;
            }

            index -= 1;
            next = entry;
            entry = previous;
            previous = index > 0 ? _history[index - 1] : null;
        }

        FlushObserverNotifications();
        FlushRouteAnnouncement();

        RouteEntry? lastEntry = LastRouteEntryWhereOrNull(RouteEntry.IsPresentPredicate);
        if (lastEntry is not null && !ReferenceEquals(_lastTopmostRoute, lastEntry))
        {
            foreach (var observer in _effectiveObservers.ToArray())
            {
                observer.DidChangeTop(lastEntry.Route, _lastTopmostRoute?.Route);
            }
        }

        _lastTopmostRoute = lastEntry;

        if (CurrentWidget.ReportsRouteUpdateToEngine)
        {
            string? routeName = lastEntry?.Route.Settings.Name;
            if (routeName is not null && !string.Equals(routeName, _lastAnnouncedRouteName, StringComparison.Ordinal))
            {
                _ = SystemNavigator.RouteInformationUpdated(new Uri(routeName, UriKind.RelativeOrAbsolute));
                _lastAnnouncedRouteName = routeName;
            }
        }

        foreach (RouteEntry disposed in toBeDisposed)
        {
            disposed.Dispose(this);
        }

        if (rearrangeOverlay)
        {
            Overlay?.Rearrange(AllRouteOverlayEntries());
        }

        if (Bucket is not null)
        {
            _serializableHistory.Update(_history);
        }

        _flushingHistory = false;
    }

    /// <summary>Flutter's <c>_flushObserverNotifications</c>: additions drain LIFO, deletions FIFO.</summary>
    private void FlushObserverNotifications()
    {
        if (_effectiveObservers.Count == 0)
        {
            _observedRouteDeletions.Clear();
            _observedRouteAdditions.Clear();
            return;
        }

        while (_observedRouteAdditions.Count > 0)
        {
            NavigatorObservation observation = _observedRouteAdditions[^1];
            _observedRouteAdditions.RemoveAt(_observedRouteAdditions.Count - 1);
            foreach (var observer in _effectiveObservers.ToArray())
            {
                observation.Notify(observer);
            }
        }

        while (_observedRouteDeletions.Count > 0)
        {
            NavigatorObservation observation = _observedRouteDeletions.Dequeue();
            foreach (var observer in _effectiveObservers.ToArray())
            {
                observation.Notify(observer);
            }
        }
    }

    /// <summary>Flutter's <c>_flushRouteAnnouncement</c>.</summary>
    private void FlushRouteAnnouncement()
    {
        int index = _history.Count - 1;
        while (index >= 0)
        {
            RouteEntry entry = _history[index];
            if (!entry.SuitableForAnnouncement)
            {
                index -= 1;
                continue;
            }

            RouteEntry? next = GetRouteAfter(index + 1, RouteEntry.SuitableForTransitionAnimationPredicate);
            if (!ReferenceEquals(next?.Route, entry.LastAnnouncedNextRoute))
            {
                if (entry.ShouldAnnounceChangeToNext(next?.Route))
                {
                    entry.Route.DidChangeNext(next?.Route);
                }

                entry.LastAnnouncedNextRoute = next?.Route;
            }

            RouteEntry? previous = GetRouteBefore(index - 1, RouteEntry.SuitableForTransitionAnimationPredicate);
            if (!ReferenceEquals(previous?.Route, entry.LastAnnouncedPreviousRoute))
            {
                entry.Route.DidChangePrevious(previous?.Route);
                entry.LastAnnouncedPreviousRoute = previous?.Route;
            }

            index -= 1;
        }
    }

    // -------------------------------------------------------------------------------------------------
    // Entry helpers used by RouteEntry and Route
    // -------------------------------------------------------------------------------------------------

    internal void EnqueueRouteAddition(NavigatorObservation observation) => _observedRouteAdditions.Add(observation);

    internal void EnqueueRouteDeletion(NavigatorObservation observation) => _observedRouteDeletions.Enqueue(observation);

    internal void NotifyDidRemovePage(Page page) => CurrentWidget.OnDidRemovePage?.Invoke(page);

    internal void AddEntryWaitingForSubtreeDisposal(RouteEntry entry) => _entriesWaitingForSubtreeDisposal.Add(entry);

    internal bool RemoveEntryWaitingForSubtreeDisposal(RouteEntry entry) =>
        _entriesWaitingForSubtreeDisposal.Remove(entry);

    internal RouteEntry? FirstRouteEntryWhereOrNull(Func<RouteEntry, bool> test)
    {
        foreach (RouteEntry entry in _history)
        {
            if (test(entry))
            {
                return entry;
            }
        }

        return null;
    }

    internal RouteEntry? LastRouteEntryWhereOrNull(Func<RouteEntry, bool> test)
    {
        RouteEntry? result = null;
        foreach (RouteEntry entry in _history)
        {
            if (test(entry))
            {
                result = entry;
            }
        }

        return result;
    }

    private int GetIndexBefore(int index, Func<RouteEntry, bool> test)
    {
        while (index >= 0 && !test(_history[index]))
        {
            index -= 1;
        }

        return index;
    }

    private RouteEntry? GetRouteBefore(int index, Func<RouteEntry, bool> test)
    {
        index = GetIndexBefore(index, test);
        return index >= 0 ? _history[index] : null;
    }

    private RouteEntry? GetRouteAfter(int index, Func<RouteEntry, bool> test)
    {
        while (index < _history.Count && !test(_history[index]))
        {
            index += 1;
        }

        return index < _history.Count ? _history[index] : null;
    }

    internal void FinalizeRoute(Route route)
    {
        RouteEntry? entry = _history.FirstOrDefault(candidate => ReferenceEquals(candidate.Route, route));
        if (entry is null || entry.CurrentState >= RouteLifecycle.Dispose)
        {
            return;
        }

        entry.Finalize();
        if (!_flushingHistory)
        {
            FlushWithLock(rearrangeOverlay: false);
        }
    }

    internal bool IsFirst(Route route) =>
        ReferenceEquals(FirstRouteEntryWhereOrNull(RouteEntry.IsPresentPredicate)?.Route, route);

    internal bool IsActive(Route route) =>
        FirstRouteEntryWhereOrNull(RouteEntry.IsRoutePredicate(route))?.IsPresent ?? false;

    internal bool HasActiveRouteBelow(Route route)
    {
        foreach (RouteEntry entry in _history)
        {
            if (ReferenceEquals(entry.Route, route))
            {
                return false;
            }

            if (entry.IsPresent)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// The overlay entries of every route this navigator owns, ordered bottom-most first, mirroring
    /// Flutter's <c>_allRouteOverlayEntries</c>.
    /// </summary>
    private List<OverlayEntry> AllRouteOverlayEntries()
    {
        var entries = new List<OverlayEntry>();
        foreach (RouteEntry entry in _history)
        {
            entries.AddRange(entry.Route.OverlayEntries);
        }

        return entries;
    }

    // Flutter's `_forcedDisposeAllRouteEntries`.
    private void ForcedDisposeAllRouteEntries()
    {
        foreach (RouteEntry entry in _entriesWaitingForSubtreeDisposal.ToArray())
        {
            entry.ForcedDispose();
        }

        _entriesWaitingForSubtreeDisposal.Clear();
        while (_history.Count > 0)
        {
            RouteEntry entry = _history[^1];
            _history.RemoveAt(_history.Count - 1);
            if (entry.CurrentState < RouteLifecycle.Disposed)
            {
                DisposeRouteEntry(entry);
            }
        }

        _observedRouteAdditions.Clear();
        _observedRouteDeletions.Clear();
        _lastTopmostRoute = null;
    }

    // Flutter's `_disposeRouteEntry(entry, graceful: false)`: the route's overlay entries leave the
    // overlay before the route disposes them.
    private static void DisposeRouteEntry(RouteEntry entry)
    {
        foreach (OverlayEntry overlayEntry in entry.Route.OverlayEntries.ToArray())
        {
            if (overlayEntry.Owner is not null)
            {
                overlayEntry.Remove();
            }
        }

        entry.ForcedDispose();
    }

    // -------------------------------------------------------------------------------------------------
    // Initial routes and named-route resolution
    // -------------------------------------------------------------------------------------------------

    /// <summary>
    /// Flutter's <c>onGenerateInitialRoutes</c> result, wrapped in entries that carry named restoration
    /// information so the initial stack survives a restoration.
    /// </summary>
    private List<RouteEntry> CreateInitialRouteEntries()
    {
        var entries = new List<RouteEntry>();
        foreach (Route initialRoute in ResolveInitialRoutes())
        {
            entries.Add(new RouteEntry(
                initialRoute,
                RouteLifecycle.Add,
                pageBased: false,
                restorationInformation: initialRoute.Settings.Name is { } name
                    ? RestorationInformation.Named(name, null, NextPagelessRestorationScopeId)
                    : null));
        }

        return entries;
    }

    private IReadOnlyList<Route> ResolveInitialRoutes()
    {
        if (CurrentWidget.InitialRoute != null)
        {
            return [CurrentWidget.InitialRoute];
        }

        if (CurrentWidget.InitialRouteData != null)
        {
            return [ResolveRouteData(CurrentWidget.InitialRouteData)];
        }

        string? routeName = CurrentWidget.InitialRouteName;
        if (string.IsNullOrWhiteSpace(routeName))
        {
            throw new InvalidOperationException("Navigator requires either InitialRoute or InitialRouteName.");
        }

        if (CurrentWidget.OnGenerateInitialRoutes != null)
        {
            IReadOnlyList<Route> generated = CurrentWidget.OnGenerateInitialRoutes(this, routeName);
            if (generated.Count == 0)
            {
                throw new InvalidOperationException("onGenerateInitialRoutes must return at least one route.");
            }

            return generated;
        }

        return Navigator.DefaultGenerateInitialRoutes(this, routeName);
    }

    /// <summary>Flutter's <c>NavigatorState._routeNamed</c>.</summary>
    internal Route? RouteNamed(string routeName, object? arguments, bool allowNull)
    {
        if (string.IsNullOrWhiteSpace(routeName))
        {
            throw new ArgumentException("routeName cannot be null or whitespace.", nameof(routeName));
        }

        if (CurrentWidget.OnGenerateRoute is null)
        {
            return allowNull
                ? null
                : throw new FlutterError(
                    $"Navigator.onGenerateRoute was null, but the route named \"{routeName}\" was referenced.\n"
                    + "To use the Navigator API with named routes (pushNamed, pushReplacementNamed, or "
                    + "pushNamedAndRemoveUntil), the Navigator must be provided with an "
                    + "onGenerateRoute handler.\n"
                    + "The Navigator was:\n"
                    + $"  {this}");
        }

        var settings = new RouteSettings(Name: routeName, Arguments: arguments);
        Route? route = CurrentWidget.OnGenerateRoute(settings);
        if (route is null && !allowNull)
        {
            if (CurrentWidget.OnUnknownRoute is null)
            {
                throw new FlutterError(
                [
                    new ErrorSummary(
                        "Navigator.onGenerateRoute returned null when requested to build route "
                        + $"\"{routeName}\"."),
                    new ErrorDescription(
                        "The onGenerateRoute callback must never return null, unless an onUnknownRoute "
                        + "callback is provided as well."),
                    new DiagnosticsProperty<NavigatorState>(
                        "The Navigator was",
                        this,
                        style: DiagnosticsTreeStyle.ErrorProperty),
                ]);
            }

            route = CurrentWidget.OnUnknownRoute(settings);
            if (route is null)
            {
                throw new FlutterError(
                [
                    new ErrorSummary(
                        "Navigator.onUnknownRoute returned null when requested to build route "
                        + $"\"{routeName}\"."),
                    new ErrorDescription("The onUnknownRoute callback must never return null."),
                    new DiagnosticsProperty<NavigatorState>(
                        "The Navigator was",
                        this,
                        style: DiagnosticsTreeStyle.ErrorProperty),
                ]);
            }
        }

        return route;
    }

    private Route ResolveRouteData(RouteData routeData) =>
        RouteNamed(routeData.Name, routeData, allowNull: false)!;

    private Route ResolveRouteLocation(string routeName, object? arguments)
    {
        if (routeName.IndexOf('?') >= 0 || routeName.Contains("://", StringComparison.Ordinal))
        {
            return ResolveRouteData(RouteData.FromLocation(routeName, arguments));
        }

        return RouteNamed(routeName, arguments, allowNull: false)!;
    }

    /// <summary>Dart's `NavigatorState._updateHeroController`.</summary>
    private void UpdateHeroController(HeroController? newHeroController)
    {
        if (ReferenceEquals(_heroControllerFromScope, newHeroController))
        {
            return;
        }

        if (newHeroController is not null)
        {
            if (Constants.KDebugMode && newHeroController.Navigator is { } previousOwner)
            {
                // A controller may move between navigators during this build. Check after both
                // owners have had the opportunity to update their inherited scope.
                SchedulerBinding.Instance.AddPostFrameCallback(_ =>
                {
                    if (!ReferenceEquals(_heroControllerFromScope, newHeroController))
                    {
                        return;
                    }

                    bool hasHeroControllerOwnership = ReferenceEquals(newHeroController.Navigator, this);
                    if (!hasHeroControllerOwnership
                        || ReferenceEquals(previousOwner._heroControllerFromScope, newHeroController))
                    {
                        NavigatorState? otherOwner = hasHeroControllerOwnership
                            ? previousOwner
                            : newHeroController.Navigator;
                        FlutterError.ReportError(new FlutterErrorDetails(
                            exception: new FlutterError(
                                "A HeroController can not be shared by multiple Navigators. "
                                + "The Navigators that share the same HeroController are:\n"
                                + $"- {this}\n- {otherOwner}\n"
                                + "Please create a HeroControllerScope for each Navigator or "
                                + "use a HeroControllerScope.none to prevent subtree from "
                                + "receiving a HeroController."),
                            library: "widget library",
                            stack: Environment.StackTrace));
                    }
                }, debugLabel: "Navigator.checkHeroControllerOwnership");
            }

            newHeroController.Navigator = this;
        }

        // Only unsubscribe the hero controller when it is currently subscribed to this navigator.
        if (ReferenceEquals(_heroControllerFromScope?.Navigator, this))
        {
            _heroControllerFromScope.Navigator = null;
        }

        _heroControllerFromScope = newHeroController;
        UpdateEffectiveObservers();
    }

    /// <summary>Dart's `NavigatorState._updateEffectiveObservers`.</summary>
    private void UpdateEffectiveObservers()
    {
        _effectiveObservers.Clear();
        _effectiveObservers.AddRange(_observers);
        if (_heroControllerFromScope is not null)
        {
            _effectiveObservers.Add(_heroControllerFromScope);
        }
    }

    private void SyncObservers(
        IReadOnlyList<NavigatorObserver> oldObservers,
        IReadOnlyList<NavigatorObserver> newObservers)
    {
        foreach (var oldObserver in oldObservers)
        {
            if (newObservers.Contains(oldObserver))
            {
                continue;
            }

            _observers.Remove(oldObserver);
            if (ReferenceEquals(oldObserver.Navigator, this))
            {
                oldObserver.Navigator = null;
            }
        }

        foreach (var observer in newObservers)
        {
            if (!_observers.Contains(observer))
            {
                _observers.Add(observer);
            }

            observer.Navigator = this;
        }

        UpdateEffectiveObservers();
    }

    private void NotifyObserversStartUserGesture(Route route, Route? previousRoute)
    {
        foreach (var observer in _effectiveObservers.ToArray())
        {
            observer.DidStartUserGesture(route, previousRoute);
        }
    }

    private void NotifyObserversStopUserGesture()
    {
        foreach (var observer in _effectiveObservers.ToArray())
        {
            observer.DidStopUserGesture();
        }
    }
}
