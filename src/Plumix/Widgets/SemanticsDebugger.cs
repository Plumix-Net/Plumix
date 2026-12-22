using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;

namespace Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/semantics_debugger.dart

/// <summary>A widget that visualizes the semantics for the child.</summary>
/// <remarks>
/// This widget is useful for understand how an app presents itself to accessibility technology.
/// </remarks>
public class SemanticsDebugger : StatefulWidget
{
    /// <summary>Creates a widget that visualizes the semantics for the child.</summary>
    public SemanticsDebugger(Widget child, TextStyle? labelStyle = null, Key? key = null) : base(key)
    {
        Child = child ?? throw new ArgumentNullException(nameof(child));
        LabelStyle = labelStyle ?? new TextStyle(Color: new Color(0xFF000000), FontSize: 10.0, Height: 0.8);
    }

    /// <summary>The widget below this widget in the tree.</summary>
    public Widget Child { get; }

    /// <summary>The <see cref="TextStyle"/> to use when rendering semantics labels.</summary>
    public TextStyle LabelStyle { get; }

    public override State CreateState() => new SemanticsDebuggerState();
}

/// <remarks>Dart's <c>_SemanticsDebuggerState</c>.</remarks>
internal sealed class SemanticsDebuggerState : State<SemanticsDebugger>, WidgetsBindingObserver
{
    private PipelineOwner? _pipelineOwner;
    private SemanticsHandle? _semanticsHandle;
    private int _generation;
    private Offset? _lastPointerDownLocation;

    public override void InitState()
    {
        base.InitState();
        _semanticsHandle = SemanticsBinding.Instance.EnsureSemantics();
        WidgetsBinding.Instance.AddObserver(this);
    }

    public override void DidChangeDependencies()
    {
        base.DidChangeDependencies();
        PipelineOwner newOwner = View.PipelineOwnerOf(Context);
        DebugAssertions.Assert(newOwner.SemanticsOwner is not null);
        if (newOwner != _pipelineOwner)
        {
            _pipelineOwner?.SemanticsOwner?.RemoveListener(Update);
            newOwner.SemanticsOwner!.AddListener(Update);
            _pipelineOwner = newOwner;
        }
    }

    public override void Dispose()
    {
        _pipelineOwner?.SemanticsOwner?.RemoveListener(Update);
        _semanticsHandle?.Dispose();
        WidgetsBinding.Instance.RemoveObserver(this);
        base.Dispose();
    }

    public void DidChangeMetrics()
    {
        SetState(() =>
        {
            // The root transform may have changed, we have to repaint.
        });
    }

    private void Update()
    {
        _generation++;
        SchedulerBinding.Instance.AddPostFrameCallback(_ =>
        {
            // Semantic information are only available at the end of a frame and our
            // only chance to paint them on the screen is the next frame. To achieve
            // this, we call SetState() in a post-frame callback.
            if (Mounted)
            {
                // If we got disposed this frame, we will still get an update,
                // because the inactive list is flushed after the semantics updates
                // are transmitted to the semantics clients.
                SetState(() =>
                {
                    // The generation of the semantics owner has changed.
                });
            }
        });
    }

    private void HandlePointerDown(PointerDownEvent @event)
    {
        SetState(() => _lastPointerDownLocation = @event.Position * View.Of(Context).DevicePixelRatio);
    }

    private void HandleTap()
    {
        DebugAssertions.Assert(_lastPointerDownLocation is not null);
        PerformAction(_lastPointerDownLocation!.Value, SemanticsActions.Tap);
        SetState(() => _lastPointerDownLocation = null);
    }

    private void HandleLongPress()
    {
        DebugAssertions.Assert(_lastPointerDownLocation is not null);
        PerformAction(_lastPointerDownLocation!.Value, SemanticsActions.LongPress);
        SetState(() => _lastPointerDownLocation = null);
    }

    private void HandlePanEnd(DragEndDetails details)
    {
        double vx = details.Velocity.PixelsPerSecond.Dx;
        double vy = details.Velocity.PixelsPerSecond.Dy;
        if (Math.Abs(vx) == Math.Abs(vy))
        {
            return;
        }

        Offset location = _lastPointerDownLocation!.Value;
        if (Math.Abs(vx) > Math.Abs(vy))
        {
            if (vx < 0)
            {
                PerformAction(location, SemanticsActions.Decrease);
                PerformAction(location, SemanticsActions.ScrollLeft);
            }
            else
            {
                PerformAction(location, SemanticsActions.Increase);
                PerformAction(location, SemanticsActions.ScrollRight);
            }
        }
        else
        {
            PerformAction(location, vy < 0 ? SemanticsActions.ScrollUp : SemanticsActions.ScrollDown);
        }

        SetState(() => _lastPointerDownLocation = null);
    }

    private void PerformAction(Offset position, SemanticsActions action) =>
        _pipelineOwner?.SemanticsOwner?.PerformActionAt(position, action);

    public override Widget Build(BuildContext context)
    {
        return new CustomPaint(
            foregroundPainter: new SemanticsDebuggerPainter(
                _pipelineOwner!,
                _generation,
                _lastPointerDownLocation, // in physical pixels
                View.Of(context).DevicePixelRatio,
                Widget.LabelStyle),
            child: new GestureDetector(
                behavior: HitTestBehavior.Opaque,
                onTap: HandleTap,
                onLongPress: HandleLongPress,
                onPanEnd: HandlePanEnd,
                // otherwise if you don't hit anything, we end up receiving it, which causes an infinite loop...
                excludeFromSemantics: true,
                child: new Listener(
                    onPointerDown: HandlePointerDown,
                    behavior: HitTestBehavior.Opaque,
                    child: new IgnorePointerWithSemantics(child: Widget.Child))));
    }
}

/// <remarks>Dart's <c>_SemanticsDebuggerPainter</c>.</remarks>
internal sealed class SemanticsDebuggerPainter : CustomPainter
{
    private readonly PipelineOwner _owner;
    private readonly int _generation;
    private readonly Offset? _pointerPosition; // in physical pixels
    private readonly double _devicePixelRatio;
    public SemanticsDebuggerPainter(
        PipelineOwner owner,
        int generation,
        Offset? pointerPosition,
        double devicePixelRatio,
        TextStyle labelStyle)
    {
        _owner = owner;
        _generation = generation;
        _pointerPosition = pointerPosition;
        _devicePixelRatio = devicePixelRatio;
        LabelStyle = labelStyle;
    }

    /// <summary>The style of the labels.</summary>
    internal TextStyle LabelStyle { get; }

    public override void Paint(PaintingContext context, Size size)
    {
        Canvas canvas = context.Canvas;
        SemanticsNode? rootNode = _owner.SemanticsOwner?.RootNode;
        canvas.Save();
        canvas.Scale(1.0 / _devicePixelRatio, 1.0 / _devicePixelRatio);
        if (rootNode is not null)
        {
            PaintNode(canvas, rootNode, FindDepth(rootNode), 0, 0);
        }

        if (_pointerPosition is { } pointerPosition)
        {
            canvas.DrawCircle(
                pointerPosition,
                10.0 * _devicePixelRatio,
                new Paint { Color = new Color(0x7F0090FF) });
        }

        canvas.Restore();
    }

    public override bool ShouldRepaint(CustomPainter oldDelegate)
    {
        var old = (SemanticsDebuggerPainter)oldDelegate;
        return _owner != old._owner || _generation != old._generation || _pointerPosition != old._pointerPosition;
    }

    /// <summary>The text drawn over <paramref name="node"/>. Visible for testing.</summary>
    internal static string GetMessage(SemanticsNode node)
    {
        SemanticsData data = node.GetSemanticsData();
        var annotations = new List<string>();

        bool wantsTap = false;
        if (data.Flags.HasFlag(SemanticsFlags.HasCheckedState))
        {
            annotations.Add(data.Flags.HasFlag(SemanticsFlags.IsChecked) ? "checked" : "unchecked");
            wantsTap = true;
        }

        if (data.Flags.HasFlag(SemanticsFlags.IsTextField))
        {
            annotations.Add("textfield");
            wantsTap = true;
        }

        if (data.HasAction(SemanticsActions.Tap))
        {
            if (!wantsTap)
            {
                annotations.Add("button");
            }
        }
        else if (wantsTap)
        {
            annotations.Add("disabled");
        }

        if (data.HasAction(SemanticsActions.LongPress))
        {
            annotations.Add("long-pressable");
        }

        bool isScrollable =
            data.HasAction(SemanticsActions.ScrollLeft)
            || data.HasAction(SemanticsActions.ScrollRight)
            || data.HasAction(SemanticsActions.ScrollUp)
            || data.HasAction(SemanticsActions.ScrollDown);

        bool isAdjustable =
            data.HasAction(SemanticsActions.Increase) || data.HasAction(SemanticsActions.Decrease);

        if (isScrollable)
        {
            annotations.Add("scrollable");
        }

        if (isAdjustable)
        {
            annotations.Add("adjustable");
        }

        // Android will avoid pronouncing duplicating tooltip and label.
        // Therefore, having two identical strings is the same as having a single
        // string.
        bool shouldIgnoreDuplicatedLabel =
            PlatformDefaults.TargetPlatform == TargetPlatform.Android
            && data.AttributedLabel.String == data.Tooltip;
        var parts = new List<string>();
        if (data.Tooltip.Length > 0)
        {
            parts.Add(data.Tooltip);
        }

        if (data.AttributedLabel.String.Length > 0 && !shouldIgnoreDuplicatedLabel)
        {
            parts.Add(data.AttributedLabel.String);
        }

        string tooltipAndLabel = string.Join('\n', parts);
        if (tooltipAndLabel.Length == 0)
        {
            return string.Join("; ", annotations).Trim();
        }

        string effectiveLabel;
        if (data.TextDirection is null)
        {
            effectiveLabel = UnicodeMarks.FirstStrongIsolate + tooltipAndLabel + UnicodeMarks.PopDirectionalIsolate;
            annotations.Insert(0, "MISSING TEXT DIRECTION");
        }
        else
        {
            effectiveLabel = data.TextDirection == TextDirection.Rtl
                ? UnicodeMarks.RightToLeftIsolate + tooltipAndLabel + UnicodeMarks.PopDirectionalIsolate
                : tooltipAndLabel;
        }

        string message = annotations.Count == 0
            ? effectiveLabel
            : $"{effectiveLabel} ({string.Join("; ", annotations)})";
        return message.Trim();
    }

    private void PaintMessage(Canvas canvas, SemanticsNode node)
    {
        string message = GetMessage(node);
        if (message.Length == 0)
        {
            return;
        }

        Rect rect = node.Rect;
        canvas.Save();
        canvas.ClipRect(rect);
        using var textPainter = new TextPainter(
            text: new TextSpan(style: LabelStyle, text: message),
            // GetMessage always returns LTR text, even if node.Label is RTL
            textDirection: TextDirection.Ltr,
            textAlign: TextAlign.Center);
        textPainter.Layout(maxWidth: rect.Width);
        textPainter.Paint(canvas, Alignment.Center.Inscribe(textPainter.Size, rect).TopLeft);
        canvas.Restore();
    }

    private static int FindDepth(SemanticsNode node)
    {
        if (node.Children.Count == 0 || node.MergeAllDescendantsIntoThisNode)
        {
            return 1;
        }

        int childrenDepth = 0;
        node.VisitChildren(child =>
        {
            childrenDepth = Math.Max(childrenDepth, FindDepth(child));
            return true;
        });
        return childrenDepth + 1;
    }

    private void PaintNode(Canvas canvas, SemanticsNode node, int rank, int indexInParent, int level)
    {
        if (node.TraversalChildIdentifier is not null)
        {
            return;
        }

        canvas.Save();
        if (node.Transform is not null)
        {
            canvas.Transform(node.Transform);
        }

        Rect rect = node.Rect;
        if (!rect.IsEmpty)
        {
            Color lineColor = ColorForNode(indexInParent, level);
            Rect innerRect = rect.Deflate(rank * 1.0);
            if (innerRect.IsEmpty)
            {
                canvas.DrawRect(rect, new Paint { Color = lineColor, Style = PaintingStyle.Fill });
            }
            else
            {
                canvas.DrawRect(rect, new Paint { Color = new Color(0xFFFFFFFF), Style = PaintingStyle.Fill });
                canvas.DrawRect(
                    innerRect,
                    new Paint { StrokeWidth = rank * 2.0, Color = lineColor, Style = PaintingStyle.Stroke });
            }

            PaintMessage(canvas, node);
        }

        if (!node.MergeAllDescendantsIntoThisNode)
        {
            int childRank = rank - 1;
            int childLevel = level + 1;
            int childIndex = 0;
            node.VisitChildren(child =>
            {
                PaintNode(canvas, child, childRank, childIndex, childLevel);
                childIndex += 1;
                return true;
            });
        }

        canvas.Restore();
    }

    private static Color ColorForNode(int index, int level)
    {
        // Should be no collision as long as children number < 10000. (Dart passes the two arguments of
        // _getColorSeed(level, index) in the opposite order; kept, so the colors are the same.)
        int seed = (index * 10000) + level;
        return HSLColor.FromAHSL(1.0, 360.0 * new DartRandom(seed).NextDouble(), 1.0, 0.7).ToColor();
    }
}

/// <summary>
/// A widget ignores pointer event but still keeps semantics actions.
/// </summary>
/// <remarks>Dart's <c>_IgnorePointerWithSemantics</c>.</remarks>
internal sealed class IgnorePointerWithSemantics : SingleChildRenderObjectWidget
{
    public IgnorePointerWithSemantics(Widget? child = null) : base(child)
    {
    }

    public override RenderObject CreateRenderObject(BuildContext context) => new RenderIgnorePointerWithSemantics();

    private sealed class RenderIgnorePointerWithSemantics : RenderProxyBox
    {
        public override bool HitTest(BoxHitTestResult result, Offset position) => false;
    }
}
