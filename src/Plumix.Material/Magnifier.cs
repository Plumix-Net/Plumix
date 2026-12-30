using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using BoxShadow = Plumix.Rendering.BoxShadow;

// Dart parity source: material_ui/lib/src/magnifier.dart

namespace Plumix.Material;

/// <summary>A <see cref="Magnifier"/> positioned by rules dictated by the native Android magnifier.</summary>
/// <remarks>
/// The loupe is hidden while the gesture's x coordinate is further from either end of the currently editing line than
/// half of the width of the magnified content, and shown again once the gesture comes back.
/// </remarks>
public class TextMagnifier : StatefulWidget
{
    public static readonly TimeSpan JumpBetweenLinesAnimationDuration = TimeSpan.FromMilliseconds(70);

    public TextMagnifier(
        ValueNotifier<MagnifierInfo> magnifierInfo,
        Key? key = null,
        MagnifierController? controller = null) : base(key)
    {
        Controller = controller;
        MagnifierInfo = magnifierInfo ?? throw new ArgumentNullException(nameof(magnifierInfo));
    }

    public ValueNotifier<MagnifierInfo> MagnifierInfo { get; }

    /// <summary>This magnifier's controller, if any.</summary>
    /// <remarks>
    /// When provided, the magnifier hides and shows itself through this controller without removing itself from the
    /// overlay, so that <see cref="MagnifierController.Shown"/> is false while the loupe is hidden because the gesture
    /// is too far from the currently editing line.
    /// </remarks>
    public MagnifierController? Controller { get; }

    public static TextMagnifierConfiguration AdaptiveMagnifierConfiguration { get; set; } =
        new(
            magnifierBuilder: BuildAdaptiveMagnifier,
            shouldDisplayHandlesInMagnifier: OperatingSystem.IsIOS());

    public override State CreateState() => new TextMagnifierState();

    private static Widget? BuildAdaptiveMagnifier(
        BuildContext context,
        MagnifierController controller,
        ValueNotifier<MagnifierInfo> magnifierInfo)
    {
        return Theme.Of(context).Platform switch
        {
            TargetPlatform.IOS => new CupertinoTextMagnifier(controller, magnifierInfo),
            TargetPlatform.Android => new TextMagnifier(magnifierInfo, controller: controller),
            _ => null,
        };
    }

    internal sealed class TextMagnifierState : State<TextMagnifier>
    {
        private Offset? _magnifierPosition;
        private Offset _extraFocalPointOffset;
        // A timer that unsets itself after an animation duration. If the timer exists, then the
        // magnifier animates its position; if not, it tracks the gesture directly.
        private Timer? _positionShouldBeAnimatedTimer;

        // Drives whether the magnifier is shown, so that a MagnifierController can tell when the magnifier is hidden
        // while still in the overlay. Like the native Android magnifier, it shows and hides without animating.
        private AnimationController _visibilityController = null!;

        private bool IsHidden => !_visibilityController.IsForwardOrCompleted;

        private TextMagnifier CurrentWidget => (TextMagnifier)StateWidget;

        internal Offset? MagnifierPosition => _magnifierPosition;

        internal Offset ExtraFocalPointOffset => _extraFocalPointOffset;

        internal bool PositionShouldBeAnimated => _positionShouldBeAnimatedTimer != null;

        public override void InitState()
        {
            base.InitState();
            _visibilityController = new AnimationController(vsync: this, duration: TimeSpan.Zero);
            _visibilityController.AddListener(HandleVisibilityChanged);
            AttachToController(CurrentWidget.Controller);
            CurrentWidget.MagnifierInfo.AddListener(DetermineMagnifierPositionAndFocalPoint);
        }

        public override void DidChangeDependencies()
        {
            DetermineMagnifierPositionAndFocalPoint();
            base.DidChangeDependencies();
        }

        public override void DidUpdateWidget(TextMagnifier oldWidget)
        {
            var oldMagnifier = (TextMagnifier)oldWidget;
            if (!ReferenceEquals(oldMagnifier.MagnifierInfo, CurrentWidget.MagnifierInfo))
            {
                oldMagnifier.MagnifierInfo.RemoveListener(DetermineMagnifierPositionAndFocalPoint);
                CurrentWidget.MagnifierInfo.AddListener(DetermineMagnifierPositionAndFocalPoint);
                DetermineMagnifierPositionAndFocalPoint();
            }

            if (!ReferenceEquals(oldMagnifier.Controller, CurrentWidget.Controller))
            {
                DetachFromController(oldMagnifier.Controller);
                AttachToController(CurrentWidget.Controller);
            }

            base.DidUpdateWidget(oldWidget);
        }

        // Rebuilds when the magnifier is hidden or shown, including when that is done through
        // TextMagnifier.Controller.
        private void HandleVisibilityChanged()
        {
            if (!Mounted)
            {
                return;
            }

            // The magnifier can be hidden in the middle of a frame, for example when the text field that owns it is
            // disposed. Rebuild once the frame is done.
            if (SchedulerBinding.Instance.SchedulerPhase == SchedulerPhase.PersistentCallbacks)
            {
                SchedulerBinding.Instance.AddPostFrameCallback(
                    _ =>
                    {
                        if (Mounted)
                        {
                            SetState(() => { });
                        }
                    },
                    debugLabel: "TextMagnifier.visibility");
                return;
            }

            SetState(() => { });
        }

        private void AttachToController(MagnifierController? controller)
        {
            if (controller is not null)
            {
                controller.AnimationController = _visibilityController;
            }
        }

        private void DetachFromController(MagnifierController? controller)
        {
            // Only detach if no other magnifier has attached to the controller since.
            if (controller is not null && ReferenceEquals(controller.AnimationController, _visibilityController))
            {
                controller.AnimationController = null;
            }
        }

        public override Widget Build(BuildContext context)
        {
            if (IsHidden)
            {
                return SizedBox.Shrink();
            }

            Offset position = _magnifierPosition ?? default;
            return new AnimatedPositioned(
                left: position.Dx,
                top: position.Dy,
                duration: PositionShouldBeAnimated
                    ? JumpBetweenLinesAnimationDuration
                    : TimeSpan.Zero,
                child: new Magnifier(additionalFocalPointOffset: _extraFocalPointOffset));
        }

        public override void Dispose()
        {
            DetachFromController(CurrentWidget.Controller);
            _visibilityController.Dispose();
            CurrentWidget.MagnifierInfo.RemoveListener(DetermineMagnifierPositionAndFocalPoint);
            _positionShouldBeAnimatedTimer?.Cancel();
            base.Dispose();
        }

        private void DetermineMagnifierPositionAndFocalPoint()
        {
            MagnifierInfo selectionInfo = CurrentWidget.MagnifierInfo.Value;

            // The insets, from either edge, that the focal point should not point past lest the magnifier displays
            // something out of bounds.
            double horizontalFocalInset =
                (Magnifier.DefaultMagnifierSize.Width / 2.0) / Magnifier.Magnification;

            // Like the native Android magnifier, hide the magnifier while the gesture is too far from the current line,
            // that is, further from either end of the line than half of the magnified content's width.
            double gestureX = selectionInfo.GlobalGesturePosition.Dx;
            if (gestureX < selectionInfo.CurrentLineBoundaries.Left - horizontalFocalInset
                || gestureX > selectionInfo.CurrentLineBoundaries.Right + horizontalFocalInset)
            {
                // Only signal a hide if we are currently showing.
                if (!IsHidden)
                {
                    // A hidden magnifier has no jump between lines to animate.
                    _positionShouldBeAnimatedTimer?.Cancel();
                    _positionShouldBeAnimatedTimer = null;
                    // Rebuilds through HandleVisibilityChanged.
                    _visibilityController.Reverse();
                }

                return;
            }

            // If we are hidden, but got to this point, we shouldn't be: show. The magnifier is rebuilt with its new
            // position below.
            bool wasHidden = IsHidden;
            if (wasHidden)
            {
                _visibilityController.Forward();
            }

            Size screenSize = MediaQuery.Of(Context).Size;
            var screenRect = Offset.Zero & screenSize;
            var basicMagnifierOffset = new Offset(
                Magnifier.DefaultMagnifierSize.Width / 2.0,
                Magnifier.DefaultMagnifierSize.Height + Magnifier.StandardVerticalFocalPointShift);

            double magnifierX = Math.Clamp(
                selectionInfo.GlobalGesturePosition.Dx,
                selectionInfo.CurrentLineBoundaries.Left,
                selectionInfo.CurrentLineBoundaries.Right);
            var unadjustedMagnifierRect = new Offset(
                magnifierX,
                selectionInfo.CaretRect.Center.Dy) - basicMagnifierOffset & Magnifier.DefaultMagnifierSize;
            Rect adjustedMagnifierRect = MagnifierController.ShiftWithinBounds(
                unadjustedMagnifierRect,
                screenRect);
            Offset finalMagnifierPosition = adjustedMagnifierRect.TopLeft;

            double globalFocalPointX = selectionInfo.FieldBounds.Width < horizontalFocalInset * 2.0
                ? selectionInfo.FieldBounds.Center.Dx
                : Math.Clamp(
                    adjustedMagnifierRect.Center.Dx,
                    selectionInfo.FieldBounds.Left + horizontalFocalInset,
                    selectionInfo.FieldBounds.Right - horizontalFocalInset);
            double relativeFocalPointX = globalFocalPointX - adjustedMagnifierRect.Center.Dx;
            var focalPointAdjustment = new Offset(
                relativeFocalPointX,
                unadjustedMagnifierRect.Top - adjustedMagnifierRect.Top);

            Timer? positionShouldBeAnimated = _positionShouldBeAnimatedTimer;
            // Don't animate the jump between lines if the magnifier was hidden, since it should reappear directly at
            // its new position.
            if (_magnifierPosition.HasValue
                && !wasHidden
                && finalMagnifierPosition.Dy != _magnifierPosition.Value.Dy)
            {
                if (_positionShouldBeAnimatedTimer is { IsActive: true })
                {
                    _positionShouldBeAnimatedTimer.Cancel();
                }

                // A timer that deletes itself when it completes; `Mounted`-safe, since the timer is
                // cancelled in `Dispose`.
                positionShouldBeAnimated = new Timer(
                    JumpBetweenLinesAnimationDuration,
                    () => SetState(() => _positionShouldBeAnimatedTimer = null));
            }

            SetState(() =>
            {
                _magnifierPosition = finalMagnifierPosition;
                _positionShouldBeAnimatedTimer = positionShouldBeAnimated;
                _extraFocalPointOffset = focalPointAdjustment;
            });
        }
    }
}

public class Magnifier : StatelessWidget
{
    internal const double Magnification = 1.25;
    public static readonly Size DefaultMagnifierSize = new(77.37, 37.9);
    public const double StandardVerticalFocalPointShift = 22.0;

    public Magnifier(
        Offset additionalFocalPointOffset = default,
        BorderRadius? borderRadius = null,
        Color? filmColor = null,
        IReadOnlyList<BoxShadow>? shadows = null,
        Clip clipBehavior = Clip.HardEdge,
        Size? size = null,
        Key? key = null) : base(key)
    {
        AdditionalFocalPointOffset = additionalFocalPointOffset;
        BorderRadius = borderRadius ?? Plumix.Rendering.BorderRadius.Circular(40);
        FilmColor = filmColor ?? Color.FromARGB(8, 158, 158, 158);
        Shadows = shadows ?? DefaultShadows;
        ClipBehavior = clipBehavior;
        Size = size ?? DefaultMagnifierSize;
    }

    public Offset AdditionalFocalPointOffset { get; }

    public BorderRadius BorderRadius { get; }

    public Color FilmColor { get; }

    public IReadOnlyList<BoxShadow> Shadows { get; }

    public Clip ClipBehavior { get; }

    public Size Size { get; }

    internal static IReadOnlyList<BoxShadow> DefaultShadows { get; } =
    [
        new BoxShadow(
            color: Color.FromARGB(25, 0, 0, 0),
            offset: new Offset(0, 2.0),
            blurRadius: 1.5,
            spreadRadius: 0.75),
    ];

    public override Widget Build(BuildContext context)
    {
        return new RawMagnifier(
            size: Size,
            decoration: new MagnifierDecoration(
                shape: new RoundedRectangleBorder(borderRadius:
                    BorderRadius),
                shadows: Shadows),
            clipBehavior: ClipBehavior,
            magnificationScale: Magnification,
            focalPointOffset: AdditionalFocalPointOffset + new Offset(
                0,
                StandardVerticalFocalPointShift + (DefaultMagnifierSize.Height / 2.0)),
            child: new ColoredBox(FilmColor));
    }
}
