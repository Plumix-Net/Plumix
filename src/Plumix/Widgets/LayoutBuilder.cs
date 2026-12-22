using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;

namespace Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/layout_builder.dart

/// <summary>The signature of a <see cref="LayoutBuilder"/> builder callback.</summary>
public delegate Widget LayoutWidgetBuilder(BuildContext context, BoxConstraints constraints);

/// <summary>
/// An abstract superclass for widgets that defer their building until layout.
/// </summary>
/// <typeparam name="TLayoutInfo">
/// The information the <see cref="Builder"/> receives; the builder runs again when it changes.
/// </typeparam>
public abstract class AbstractLayoutBuilder<TLayoutInfo> : RenderObjectWidget
{
    protected AbstractLayoutBuilder(Key? key = null) : base(key)
    {
    }

    /// <summary>
    /// Called at layout time to construct the widget tree. The builder must not return null.
    /// </summary>
    public abstract Func<BuildContext, TLayoutInfo, Widget> Builder { get; }

    public override Element CreateElement() => new LayoutBuilderElement<TLayoutInfo>(this);

    /// <summary>
    /// Whether <see cref="Builder"/> needs to be called again even if the layout information is the same.
    /// </summary>
    protected internal virtual bool UpdateShouldRebuild(AbstractLayoutBuilder<TLayoutInfo> oldWidget) => true;

    /// <summary>
    /// Creates the render object, which must implement <see cref="IRenderAbstractLayoutBuilder{TLayoutInfo}"/>
    /// and <see cref="IRenderObjectSingleChildContainer"/>.
    /// </summary>
    public abstract override RenderObject CreateRenderObject(BuildContext context);
}

/// <summary>
/// A specialized <see cref="AbstractLayoutBuilder{TLayoutInfo}"/> whose widget subtree depends on the
/// incoming constraints that will be imposed on it.
/// </summary>
public abstract class ConstrainedLayoutBuilder<TConstraints> : AbstractLayoutBuilder<TConstraints>
    where TConstraints : IConstraints
{
    protected ConstrainedLayoutBuilder(Func<BuildContext, TConstraints, Widget> builder, Key? key = null)
        : base(key)
    {
        Builder = builder ?? throw new ArgumentNullException(nameof(builder));
    }

    public override Func<BuildContext, TConstraints, Widget> Builder { get; }
}

/// <summary>
/// The render object of an <see cref="AbstractLayoutBuilder{TLayoutInfo}"/>. Its <c>PerformLayout</c> must call
/// <c>RunLayoutCallback</c> before laying out the child.
/// </summary>
/// <remarks>Flutter's <c>RenderAbstractLayoutBuilderMixin</c>.</remarks>
public interface IRenderAbstractLayoutBuilder<TLayoutInfo> : IRenderObjectWithLayoutCallback
{
    /// <summary>The callback the element installs; it rebuilds the child. Null once unmounted.</summary>
    /// <remarks>Dart's private <c>_callback</c>: only the framework assigns it.</remarks>
    Action? LayoutBuilderCallback { get; set; }

    /// <summary>The information the builder receives, usually the constraints of this render object.</summary>
    TLayoutInfo LayoutInfo { get; }

    void IRenderObjectWithLayoutCallback.LayoutCallback() => LayoutBuilderCallback!();
}

/// <summary>Builds a widget subtree during layout with the incoming box constraints.</summary>
public class LayoutBuilder : ConstrainedLayoutBuilder<BoxConstraints>
{
    public LayoutBuilder(LayoutWidgetBuilder builder, Key? key = null)
        : base(builder is null ? null! : new Func<BuildContext, BoxConstraints, Widget>(builder), key)
    {
    }

    public override RenderObject CreateRenderObject(BuildContext context) => new RenderLayoutBuilder();
}

/// <remarks>Flutter's <c>_LayoutBuilderElement</c>.</remarks>
internal sealed class LayoutBuilderElement<TLayoutInfo> : RenderObjectElement
{
    // The element's own scope: descendants build during layout, so the ambient build pass must not
    // rebuild them; they are flushed from RebuildWithConstraints.
    private readonly BuildScope _buildScope;
    private readonly Action _rebuildWithConstraints;
    private Element? _child;

    // The layout information used by the last builder call; the builder runs again when it changes.
    private TLayoutInfo? _previousLayoutInfo;
    private bool _needsBuild = true;

    // To schedule a rebuild, MarkNeedsLayout needs to be called on this element's render object. However,
    // the render tree should typically be kept clean during the post-frame callbacks and the idle phase,
    // so the layout data can be safely read.
    private bool _deferredCallbackScheduled;

    public LayoutBuilderElement(AbstractLayoutBuilder<TLayoutInfo> widget) : base(widget)
    {
        _buildScope = new BuildScope(ScheduleRebuild);
        _rebuildWithConstraints = RebuildWithConstraints;
    }

    /// <inheritdoc />
    public override BuildScope BuildScope => _buildScope;

    private AbstractLayoutBuilder<TLayoutInfo> LayoutBuilderWidget => (AbstractLayoutBuilder<TLayoutInfo>)Widget;

    private IRenderAbstractLayoutBuilder<TLayoutInfo> LayoutBuilderRenderObject =>
        (IRenderAbstractLayoutBuilder<TLayoutInfo>)RequireRenderObject();

    private IRenderObjectSingleChildContainer ChildContainer =>
        (IRenderObjectSingleChildContainer)RequireRenderObject();

    private void ScheduleRebuild()
    {
        if (_deferredCallbackScheduled)
        {
            return;
        }

        bool deferMarkNeedsLayout = SchedulerBinding.Instance.SchedulerPhase
            is SchedulerPhase.Idle or SchedulerPhase.PostFrameCallbacks;
        if (!deferMarkNeedsLayout)
        {
            RequireRenderObject().ScheduleLayoutCallback();
            return;
        }

        _deferredCallbackScheduled = true;
        SchedulerBinding.Instance.ScheduleFrameCallback(FrameCallback);
    }

    private void FrameCallback(TimeSpan timestamp)
    {
        _deferredCallbackScheduled = false;
        // This method is only called when the render tree is stable, if the element
        // is deactivated it will never be reincorporated back to the tree.
        if (Mounted)
        {
            RequireRenderObject().ScheduleLayoutCallback();
        }
    }

    private void UpdateCallback(Action value)
    {
        IRenderAbstractLayoutBuilder<TLayoutInfo> renderObject = LayoutBuilderRenderObject;
        if (value == renderObject.LayoutBuilderCallback)
        {
            return;
        }

        renderObject.LayoutBuilderCallback = value;
        RequireRenderObject().ScheduleLayoutCallback();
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
        DebugAssertions.Assert(ReferenceEquals(child, _child));
        _child = null;
        base.ForgetChild(child);
    }

    protected override void OnMount()
    {
        base.OnMount();
        UpdateCallback(_rebuildWithConstraints);
    }

    public override void Update(Widget newWidget)
    {
        AbstractLayoutBuilder<TLayoutInfo> oldWidget = LayoutBuilderWidget;
        base.Update(newWidget);
        UpdateCallback(_rebuildWithConstraints);
        if (LayoutBuilderWidget.UpdateShouldRebuild(oldWidget))
        {
            _needsBuild = true;
            RequireRenderObject().ScheduleLayoutCallback();
        }
    }

    public override void MarkNeedsBuild()
    {
        if (!IsActive)
        {
            return;
        }

        // Calling base.MarkNeedsBuild is not needed. This element does not need to run PerformRebuild since
        // this call already does what PerformRebuild does, so the element is clean as soon as this method
        // returns and does not have to be added to the dirty list or marked as dirty.
        RequireRenderObject().ScheduleLayoutCallback();
        _needsBuild = true;
    }

    protected override void PerformRebuild()
    {
        // This gets called if MarkNeedsBuild() is called on us.
        // That might happen if, e.g., our builder uses inherited widgets.

        // Force the callback to be called, even if the layout constraints are the
        // same. This is because that callback may depend on the updated widget
        // configuration, or an inherited widget.
        RequireRenderObject().ScheduleLayoutCallback();
        _needsBuild = true;
        base.PerformRebuild();
    }

    public override void Unmount()
    {
        LayoutBuilderRenderObject.LayoutBuilderCallback = null;
        base.Unmount();
    }

    private void RebuildWithConstraints()
    {
        TLayoutInfo layoutInfo = LayoutBuilderRenderObject.LayoutInfo;

        void UpdateChildCallback()
        {
            Widget built;
            try
            {
                built = LayoutBuilderWidget.Builder(this, layoutInfo);
                WidgetsDebug.DebugWidgetBuilderValue(Widget, built);
            }
            catch (Exception exception)
            {
                built = ErrorWidget.Builder(ReportBuildException(exception));
            }

            try
            {
                _child = UpdateChild(_child, built, null);
                DebugAssertions.Assert(_child is not null);
            }
            catch (Exception exception)
            {
                built = ErrorWidget.Builder(ReportBuildException(exception));
                _child = UpdateChild(null, built, Slot);
            }
            finally
            {
                _needsBuild = false;
                _previousLayoutInfo = layoutInfo;
            }
        }

        // The scope is entered even when nothing needs building: descendants dirtied since the last layout
        // live in its dirty list and nothing else flushes them.
        bool needsBuild = _needsBuild
            || !EqualityComparer<TLayoutInfo>.Default.Equals(layoutInfo, _previousLayoutInfo);
        Owner!.BuildScope(this, needsBuild ? UpdateChildCallback : null);
    }

    private FlutterErrorDetails ReportBuildException(Exception exception) => FrameworkErrors.ReportException(
        new ErrorDescription($"building {Widget}"),
        exception,
        informationCollector: () => Constants.KDebugMode
            ? [new DiagnosticsDebugCreator(new DebugCreator(this))]
            : []);

    public override void InsertRenderObjectChild(RenderObject child, object? slot)
    {
        DebugAssertions.Assert(slot is null);
        ChildContainer.Child = child;
    }

    public override void MoveRenderObjectChild(RenderObject child, object? oldSlot, object? newSlot) =>
        DebugAssertions.Assert(false);

    public override void RemoveRenderObjectChild(RenderObject child, object? slot)
    {
        DebugAssertions.Assert(ReferenceEquals(ChildContainer.Child, child));
        ChildContainer.Child = null;
    }
}

/// <remarks>Flutter's <c>_RenderLayoutBuilder</c>.</remarks>
internal sealed class RenderLayoutBuilder : RenderProxyBox, IRenderAbstractLayoutBuilder<BoxConstraints>
{
    Action? IRenderAbstractLayoutBuilder<BoxConstraints>.LayoutBuilderCallback { get; set; }

    BoxConstraints IRenderAbstractLayoutBuilder<BoxConstraints>.LayoutInfo => Constraints;

    protected override double ComputeMinIntrinsicWidth(double height)
    {
        DebugThrowIfNotCheckingIntrinsics();
        return 0.0;
    }

    protected override double ComputeMaxIntrinsicWidth(double height)
    {
        DebugThrowIfNotCheckingIntrinsics();
        return 0.0;
    }

    protected override double ComputeMinIntrinsicHeight(double width)
    {
        DebugThrowIfNotCheckingIntrinsics();
        return 0.0;
    }

    protected override double ComputeMaxIntrinsicHeight(double width)
    {
        DebugThrowIfNotCheckingIntrinsics();
        return 0.0;
    }

    protected override Size ComputeDryLayout(BoxConstraints constraints)
    {
        DebugAssertions.Assert(DebugCannotComputeDryLayout(
            reason: "Calculating the dry layout would require running the layout callback "
                + "speculatively, which might mutate the live render object tree."));
        return Size.Zero;
    }

    protected override double? ComputeDryBaseline(BoxConstraints constraints, TextBaseline baseline)
    {
        DebugAssertions.Assert(DebugCannotComputeDryLayout(
            reason: "Calculating the dry baseline would require running the layout callback "
                + "speculatively, which might mutate the live render object tree."));
        return null;
    }

    private static void DebugThrowIfNotCheckingIntrinsics()
    {
        if (Constants.KDebugMode && !DebugCheckingIntrinsics)
        {
            throw new FlutterError(
                "LayoutBuilder does not support returning intrinsic dimensions.\n"
                + "Calculating the intrinsic dimensions would require running the layout "
                + "callback speculatively, which might mutate the live render object tree.");
        }
    }

    protected override void PerformLayout()
    {
        BoxConstraints constraints = Constraints;
        RunLayoutCallback();
        if (Child is not null)
        {
            Child.Layout(constraints, parentUsesSize: true);
            Size = constraints.Constrain(Child.Size);
        }
        else
        {
            Size = constraints.Biggest;
        }
    }
}
