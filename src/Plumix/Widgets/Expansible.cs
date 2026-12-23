using Plumix.Foundation;
using Plumix.Rendering;

#pragma warning disable CS0618

namespace Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/expansible.dart
public class ExpansibleController : ChangeNotifier
{
    private bool _isExpanded;

    public bool IsExpanded => _isExpanded;

    public void Expand() => SetExpansionState(true);

    public void Collapse() => SetExpansionState(false);

    public void Toggle()
    {
        if (IsExpanded)
        {
            Collapse();
        }
        else
        {
            Expand();
        }
    }

    public static ExpansibleController Of(BuildContext context)
    {
        ExpansibleController? result = MaybeOf(context);
        if (Constants.KDebugMode && result is null)
        {
            throw new FlutterError(
            [
                new ErrorSummary(
                    "ExpansibleController.of() called with a context that does not contain a Expansible."),
                new ErrorDescription(
                    "No Expansible ancestor could be found starting from the context that was passed to "
                    + "ExpansibleController.of(). "
                    + "This usually happens when the context provided is from the same StatefulWidget as that "
                    + "whose build function actually creates the Expansible widget being sought."),
                new ErrorHint(
                    "There are several ways to avoid this problem. The simplest is to use a Builder to get a "
                    + "context that is \"under\" the Expansible. "),
                new ErrorHint(
                    "A more efficient solution is to split your build function into several widgets. This "
                    + "introduces a new context from which you can obtain the Expansible. In this solution, "
                    + "you would have an outer widget that creates the Expansible populated by instances of "
                    + "your new inner widgets, and then in these inner widgets you would use "
                    + "ExpansibleController.of().\n"
                    + "An other solution is assign a GlobalKey to the Expansible, "
                    + "then use the key.currentState property to obtain the Expansible rather than "
                    + "using the ExpansibleController.of() function."),
                context.DescribeElement("The context used was"),
            ]);
        }

        return result!;
    }

    public static ExpansibleController? MaybeOf(BuildContext context) =>
        Expansible.ControllerOf(context);

    private void SetExpansionState(bool value)
    {
        if (_isExpanded == value)
        {
            return;
        }

        _isExpanded = value;
        NotifyListeners();
    }
}

[Obsolete("Use ExpansibleController instead.")]
public sealed class ExpansionTileController : ExpansibleController;

public delegate Widget ExpansibleComponentBuilder(BuildContext context, Animation<double> animation);

public delegate Widget ExpansibleBuilder(
    BuildContext context,
    Widget header,
    Widget body,
    Animation<double> animation);

public sealed class Expansible : StatefulWidget
{
    public Expansible(
        ExpansibleController controller,
        ExpansibleComponentBuilder headerBuilder,
        ExpansibleComponentBuilder bodyBuilder,
        ExpansibleBuilder? expansibleBuilder = null,
        AnimationStyle? animationStyle = null,
        TimeSpan? duration = null,
        Curve? curve = null,
        Curve? reverseCurve = null,
        bool maintainState = true,
        Key? key = null) : base(key)
    {
        Controller = controller ?? throw new ArgumentNullException(nameof(controller));
        HeaderBuilder = headerBuilder ?? throw new ArgumentNullException(nameof(headerBuilder));
        BodyBuilder = bodyBuilder ?? throw new ArgumentNullException(nameof(bodyBuilder));
        ExpansibleBuilder = expansibleBuilder ?? DefaultExpansibleBuilder;
        AnimationStyle = animationStyle;
        Duration = duration ?? TimeSpan.FromMilliseconds(200);
        Curve = curve ?? Curves.Ease;
        ReverseCurve = reverseCurve;
        MaintainState = maintainState;
    }

    public ExpansibleController Controller { get; }

    public ExpansibleComponentBuilder HeaderBuilder { get; }

    public ExpansibleComponentBuilder BodyBuilder { get; }

    public ExpansibleBuilder ExpansibleBuilder { get; }

    public AnimationStyle? AnimationStyle { get; }

    [Obsolete("Use AnimationStyle instead.")]
    public TimeSpan Duration { get; }

    [Obsolete("Use AnimationStyle instead.")]
    public Curve Curve { get; }

    [Obsolete("Use AnimationStyle instead.")]
    public Curve? ReverseCurve { get; }

    public bool MaintainState { get; }

    public override State CreateState() => new ExpansibleState();

    internal static ExpansibleController? ControllerOf(BuildContext context) =>
        context.FindAncestorStateOfType<ExpansibleState>()?.Widget.Controller;

    private static Widget DefaultExpansibleBuilder(
        BuildContext context,
        Widget header,
        Widget body,
        Animation<double> animation)
    {
        return new Column(
            mainAxisSize: MainAxisSize.Min,
            children: [header, body]);
    }

    private sealed class ExpansibleState : State<Expansible>
    {
        private AnimationController _animationController = null!;
        private CurvedAnimation _heightFactor = null!;

        private TimeSpan Duration => Widget.AnimationStyle?.Duration ?? Widget.Duration;

        private Curve Curve => Widget.AnimationStyle?.Curve ?? Widget.Curve;

        private Curve? ReverseCurve => Widget.AnimationStyle?.ReverseCurve ?? Widget.ReverseCurve;

        public override void InitState()
        {
            base.InitState();
            _animationController = new AnimationController(duration: Duration, vsync: this);
            bool initiallyExpanded = PageStorage.MaybeOf(Context)?.ReadState(Context) as bool?
                                     ?? Widget.Controller.IsExpanded;
            if (initiallyExpanded)
            {
                _animationController.SetValue(1.0);
                Widget.Controller.Expand();
            }
            else
            {
                Widget.Controller.Collapse();
            }

            var heightFactorTween = new Tween<double>(0.0, 1.0);
            _heightFactor = new CurvedAnimation(
                parent: _animationController.Drive(heightFactorTween),
                curve: Curve,
                reverseCurve: ReverseCurve);
            Widget.Controller.AddListener(ToggleExpansion);
        }

        public override void DidUpdateWidget(Expansible oldWidget)
        {
            base.DidUpdateWidget(oldWidget);
            TimeSpan oldDuration = oldWidget.AnimationStyle?.Duration ?? oldWidget.Duration;
            Curve oldCurve = oldWidget.AnimationStyle?.Curve ?? oldWidget.Curve;
            Curve? oldReverseCurve = oldWidget.AnimationStyle?.ReverseCurve ?? oldWidget.ReverseCurve;

            if (!Equals(Curve, oldCurve))
            {
                _heightFactor.Curve = Curve;
            }

            if (!Equals(ReverseCurve, oldReverseCurve))
            {
                _heightFactor.ReverseCurve = ReverseCurve;
            }

            if (Duration != oldDuration)
            {
                _animationController.Duration = Duration;
            }

            if (!ReferenceEquals(Widget.Controller, oldWidget.Controller))
            {
                oldWidget.Controller.RemoveListener(ToggleExpansion);
                Widget.Controller.AddListener(ToggleExpansion);
                if (oldWidget.Controller.IsExpanded != Widget.Controller.IsExpanded)
                {
                    ToggleExpansion();
                }
            }
        }

        public override void Dispose()
        {
            Widget.Controller.RemoveListener(ToggleExpansion);
            _animationController.Dispose();
            _heightFactor.Dispose();
            base.Dispose();
        }

        private void ToggleExpansion()
        {
            SetState(() =>
            {
                // Rebuild with the header and the animating body.
                if (Widget.Controller.IsExpanded)
                {
                    _animationController.Forward();
                }
                else
                {
                    EventLoop.RunAsync(async () =>
                    {
                        await _animationController.Reverse();
                        if (Mounted)
                        {
                            // Rebuild without the body.
                            SetState(() => { });
                        }
                    });
                }

                PageStorage.MaybeOf(Context)?.WriteState(Context, Widget.Controller.IsExpanded);
            });
        }

        public override Widget Build(BuildContext context)
        {
            DebugAssertions.Assert(!_animationController.IsDismissed || !Widget.Controller.IsExpanded);
            bool closed = !Widget.Controller.IsExpanded && _animationController.IsDismissed;
            bool shouldRemoveBody = closed && !Widget.MaintainState;

            Widget result = new Offstage(
                offstage: closed,
                child: new TickerMode(
                    enabled: !closed,
                    child: Widget.BodyBuilder(context, _animationController)));

            return new AnimatedBuilder(
                animation: _animationController.View,
                builder: (context, child) =>
                {
                    Widget header = Widget.HeaderBuilder(context, _animationController);
                    Widget body = new ClipRect(child: new Align(heightFactor: _heightFactor.Value, child: child));
                    return Widget.ExpansibleBuilder(context, header, body, _animationController);
                },
                child: shouldRemoveBody ? null : result);
        }
    }
}

#pragma warning restore CS0618
