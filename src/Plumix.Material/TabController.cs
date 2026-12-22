using Plumix.Foundation;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/tab_controller.dart

/// <summary>
/// Coordinates tab selection between a <see cref="TabBar"/> and a <see cref="TabBarView"/>.
/// </summary>
public sealed class TabController : ChangeNotifier
{
    private readonly TimeSpan _animationDuration;
    private Plumix.AnimationController? _animationController;
    private int _index;
    private int _previousIndex;
    private int _indexIsChangingCount;

    public TabController(
        int length,
        int initialIndex = 0,
        TimeSpan? animationDuration = null,
        ITickerProvider? vsync = null)
    {
        DebugAssertions.Assert(length >= 0);
        DebugAssertions.Assert(initialIndex >= 0 && (length == 0 || initialIndex < length));

        Length = length;
        _index = initialIndex;
        _previousIndex = initialIndex;
        _animationDuration = animationDuration ?? MaterialConstants.TabScrollDuration;
        _animationController = Plumix.AnimationController.Unbounded(
            value: initialIndex,
            vsync: vsync);
        if (FlutterMemoryAllocations.KFlutterMemoryAllocationsEnabled)
        {
            MaybeDispatchObjectCreation(this);
        }
    }

    private TabController(
        int index,
        int previousIndex,
        Plumix.AnimationController? animationController,
        TimeSpan animationDuration,
        int length)
    {
        _index = index;
        _previousIndex = previousIndex;
        _animationController = animationController;
        _animationDuration = animationDuration;
        Length = length;
        if (FlutterMemoryAllocations.KFlutterMemoryAllocationsEnabled)
        {
            MaybeDispatchObjectCreation(this);
        }
    }

    /// <summary>
    /// An animation whose value represents the current position of the <see cref="TabBarView"/>'s
    /// selected tab. Null after <see cref="Dispose"/>.
    /// </summary>
    public Animation<double>? Animation => _animationController;

    /// <summary>The duration of the index-change animation started by <see cref="AnimateTo"/>.</summary>
    public TimeSpan AnimationDuration => _animationDuration;

    /// <summary>The total number of tabs.</summary>
    public int Length { get; }

    /// <summary>The index of the currently selected tab.</summary>
    public int Index
    {
        get => _index;
        set => ChangeIndex(value);
    }

    /// <summary>The index of the previously selected tab.</summary>
    public int PreviousIndex => _previousIndex;

    /// <summary>True while animating from <see cref="PreviousIndex"/> to <see cref="Index"/>.</summary>
    public bool IndexIsChanging => _indexIsChangingCount != 0;

    /// <summary>
    /// The difference between the <see cref="Animation"/> value and <see cref="Index"/>, in the
    /// range <c>[-1, 1]</c>.
    /// </summary>
    public double Offset
    {
        get => _animationController!.Value - _index;
        set
        {
            DebugAssertions.Assert(value is >= -1.0 and <= 1.0);
            DebugAssertions.Assert(!IndexIsChanging);
            if (value == Offset)
            {
                return;
            }

            _animationController!.SetValue(value + _index);
        }
    }

    /// <summary>Immediately sets <see cref="Index"/> and animates the selection to it.</summary>
    public void AnimateTo(int value, TimeSpan? duration = null, Curve? curve = null)
    {
        ChangeIndex(value, duration ?? _animationDuration, curve ?? Curves.Ease);
    }

    public override void Dispose()
    {
        _animationController?.Dispose();
        _animationController = null;
        base.Dispose();
    }

    /// <summary>
    /// Dart parity: <c>TabController._copyWithAndDispose</c>. Hands the live animation controller to
    /// a fresh controller and disposes this one, so listeners bound to the animation survive a
    /// <see cref="DefaultTabController"/> length or duration change.
    /// </summary>
    internal TabController CopyWithAndDispose(
        int? index,
        int? length,
        int? previousIndex,
        TimeSpan? animationDuration)
    {
        if (index is { } newIndex)
        {
            _animationController!.SetValue(newIndex);
        }

        var result = new TabController(
            index: index ?? _index,
            previousIndex: previousIndex ?? _previousIndex,
            animationController: _animationController,
            animationDuration: animationDuration ?? _animationDuration,
            length: length ?? Length);
        _animationController = null;
        Dispose();
        return result;
    }

    private void ChangeIndex(int value, TimeSpan? duration = null, Curve? curve = null)
    {
        DebugAssertions.Assert(value >= 0 && (value < Length || Length == 0));
        DebugAssertions.Assert(duration is not null || curve is null);
        DebugAssertions.Assert(_indexIsChangingCount >= 0);
        if (value == _index || Length < 2)
        {
            return;
        }

        _previousIndex = _index;
        _index = value;
        if (duration is { } effectiveDuration && effectiveDuration > TimeSpan.Zero)
        {
            _indexIsChangingCount += 1;
            NotifyListeners();
            _animationController!
                .AnimateTo(_index, effectiveDuration, curve)
                .WhenCompleteOrCancel(HandleIndexChangeSettled);
            return;
        }

        _indexIsChangingCount += 1;
        _animationController!.SetValue(_index);
        _indexIsChangingCount -= 1;
        NotifyListeners();
    }

    private void HandleIndexChangeSettled()
    {
        // Dart only skips the notification when the controller was disposed mid-animation.
        if (_animationController is null)
        {
            return;
        }

        _indexIsChangingCount -= 1;
        NotifyListeners();
    }
}

// Dart parity source: material_ui/lib/src/tab_controller.dart (_TabControllerScope)
internal sealed class TabControllerScope : InheritedWidget
{
    public TabControllerScope(TabController controller, bool enabled, Widget child, Key? key = null) : base(child, key)
    {
        Controller = controller;
        Enabled = enabled;
    }

    public TabController Controller { get; }

    public bool Enabled { get; }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget)
    {
        var old = (TabControllerScope)oldWidget;
        return Enabled != old.Enabled || !ReferenceEquals(old.Controller, Controller);
    }
}

/// <summary>
/// The <see cref="TabController"/> for descendant widgets that do not specify one explicitly.
/// </summary>
public sealed class DefaultTabController : StatefulWidget
{
    public DefaultTabController(
        int length,
        Widget child,
        int initialIndex = 0,
        TimeSpan? animationDuration = null,
        Key? key = null) : base(key)
    {
        DebugAssertions.Assert(length >= 0);
        DebugAssertions.Assert(length == 0 || (initialIndex >= 0 && initialIndex < length));

        Length = length;
        Child = child ?? throw new ArgumentNullException(nameof(child));
        InitialIndex = initialIndex;
        AnimationDuration = animationDuration;
    }

    public int Length { get; }

    public int InitialIndex { get; }

    public TimeSpan? AnimationDuration { get; }

    public Widget Child { get; }

    public static TabController? MaybeOf(BuildContext context) =>
        context.DependOnInheritedWidgetOfExactType<TabControllerScope>()?.Controller;

    public static TabController Of(BuildContext context)
    {
        TabController? controller = MaybeOf(context);
        if (Constants.KDebugMode && controller is null)
        {
            throw new FlutterError(
                "DefaultTabController.Of() was called with a context that does not contain a "
                + "DefaultTabController widget.\n"
                + "No DefaultTabController widget ancestor could be found starting from the context that was "
                + "passed to DefaultTabController.Of(). This can happen because you are using a widget that "
                + "looks for a DefaultTabController ancestor, but no such ancestor exists.\n"
                + "The context used was:\n"
                + $"  {context}");
        }

        return controller!;
    }

    public override State CreateState() => new DefaultTabControllerState();

    private sealed class DefaultTabControllerState : State<DefaultTabController>
    {
        private TabController? _controller;

        private DefaultTabController Current => (DefaultTabController)StateWidget;

        public override void InitState()
        {
            _controller = new TabController(
                length: Current.Length,
                initialIndex: Current.InitialIndex,
                animationDuration: Current.AnimationDuration,
                vsync: this);
        }

        public override void DidUpdateWidget(DefaultTabController oldWidget)
        {
            var old = (DefaultTabController)oldWidget;
            if (old.Length != Current.Length)
            {
                int? newIndex = null;
                int previousIndex = _controller!.PreviousIndex;
                if (_controller.Index >= Current.Length)
                {
                    newIndex = Math.Max(0, Current.Length - 1);
                    previousIndex = _controller.Index;
                }

                _controller = _controller.CopyWithAndDispose(
                    index: newIndex,
                    length: Current.Length,
                    previousIndex: previousIndex,
                    animationDuration: Current.AnimationDuration);
            }

            if (old.AnimationDuration != Current.AnimationDuration)
            {
                _controller = _controller!.CopyWithAndDispose(
                    index: _controller.Index,
                    length: Current.Length,
                    previousIndex: _controller.PreviousIndex,
                    animationDuration: Current.AnimationDuration);
            }
        }

        public override void Dispose()
        {
            _controller?.Dispose();
            _controller = null;

            base.Dispose();
        }

        public override Widget Build(BuildContext context) => new TabControllerScope(
            controller: _controller!,
            enabled: TickerMode.Of(context),
            child: Current.Child);
    }
}
