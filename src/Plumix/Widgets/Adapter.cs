// Dart parity source: flutter/packages/flutter/lib/src/widgets/adapter.dart

using Plumix.Foundation;
using Plumix.Rendering;

namespace Plumix.Widgets;

/// <summary>
/// A bridge from a <see cref="RenderObject"/> to an <see cref="Element"/> tree.
/// </summary>
/// <typeparam name="T">The kind of render object that <see cref="Container"/> expects as its child.</typeparam>
/// <remarks>
/// The given container is the <see cref="RenderObject"/> that the element tree should be inserted into. It must
/// implement <see cref="IRenderObjectSingleChildContainer"/> (Dart's <c>RenderObjectWithChildMixin</c>). Used to
/// bootstrap widget trees outside of the process root, for example offscreen ones.
/// </remarks>
public class RenderObjectToWidgetAdapter<T> : RenderObjectWidget
    where T : RenderObject
{
    /// <summary>
    /// Creates a bridge from a <see cref="RenderObject"/> to an <see cref="Element"/> tree.
    /// </summary>
    public RenderObjectToWidgetAdapter(
        IRenderObjectSingleChildContainer container,
        Widget? child = null,
        string? debugShortDescription = null)
        : base(new GlobalObjectKey<State>(container))
    {
        Child = child;
        Container = container;
        DebugShortDescription = debugShortDescription;
    }

    /// <summary>The widget below this widget in the tree.</summary>
    public Widget? Child { get; }

    /// <summary>The <see cref="RenderObject"/> that is the parent of the <see cref="Element"/> created here.</summary>
    public IRenderObjectSingleChildContainer Container { get; }

    /// <summary>A short description of this widget used by debugging aids.</summary>
    public string? DebugShortDescription { get; }

    /// <inheritdoc />
    public override RenderObjectToWidgetElement<T> CreateElement() => new(this);

    /// <inheritdoc />
    public override RenderObject CreateRenderObject(BuildContext context) => (RenderObject)Container;

    /// <inheritdoc />
    public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
    {
    }

    /// <summary>
    /// Inflates this widget and actually sets the resulting <see cref="RenderObject"/> as the child of
    /// <see cref="Container"/>.
    /// </summary>
    /// <remarks>
    /// If <paramref name="element"/> is null, this function creates a new element. Otherwise, the given element
    /// has an update scheduled to switch to this widget.
    /// </remarks>
    public RenderObjectToWidgetElement<T> AttachToRenderTree(
        BuildOwner owner,
        RenderObjectToWidgetElement<T>? element = null)
    {
        if (element is null)
        {
            RenderObjectToWidgetElement<T> created = null!;
            owner.LockState(() =>
            {
                created = CreateElement();
                created.AssignOwner(owner);
            });
            owner.BuildScope(created, () => created.Mount(null, null));
            return created;
        }

        element.NewWidget = this;
        element.MarkNeedsBuild();
        return element;
    }

    /// <inheritdoc />
    public override string ToStringShort() => DebugShortDescription ?? base.ToStringShort();
}

/// <summary>
/// The root of an element tree that is hosted by a <see cref="RenderObject"/>.
/// </summary>
/// <remarks>
/// This element class is the instantiation of a <see cref="RenderObjectToWidgetAdapter{T}"/> widget. It can be used
/// only as the root of an <see cref="Element"/> tree (it cannot be mounted into another <see cref="Element"/>; its
/// parent must be null). Dart mixes <c>RootElementMixin</c> in; <see cref="AssignOwner"/> is that mixin's member.
/// </remarks>
public class RenderObjectToWidgetElement<T> : RenderTreeRootElement
    where T : RenderObject
{
    private static readonly object RootChildSlot = new();

    private Element? _child;

    /// <summary>Creates an element that is hosted by a <see cref="RenderObject"/>.</summary>
    public RenderObjectToWidgetElement(RenderObjectToWidgetAdapter<T> widget)
        : base(widget)
    {
    }

    /// <summary>When a new widget is assigned, it is stored here until the element is ready to update to it.</summary>
    internal Widget? NewWidget { get; set; }

    private IRenderObjectSingleChildContainer Container => (IRenderObjectSingleChildContainer)RenderObject;

    /// <summary>Sets the owner of the element; the owner is propagated to all descendants on mount.</summary>
    /// <remarks>Dart's <c>RootElementMixin.assignOwner</c>.</remarks>
    public void AssignOwner(BuildOwner owner) => Attach(owner);

    /// <inheritdoc />
    public override void VisitChildren(Action<Element> visitor)
    {
        if (_child is not null)
        {
            visitor(_child);
        }
    }

    /// <inheritdoc />
    public override void ForgetChild(Element child)
    {
        DebugAssertions.Assert(ReferenceEquals(child, _child));
        _child = null;
        base.ForgetChild(child);
    }

    /// <inheritdoc />
    protected override void OnMount()
    {
        DebugAssertions.Assert(Parent is null);
        base.OnMount();
        RebuildChild();
        DebugAssertions.Assert(_child is not null);
    }

    /// <inheritdoc />
    public override void Update(Widget newWidget)
    {
        base.Update(newWidget);
        DebugAssertions.Assert(ReferenceEquals(Widget, newWidget));
        RebuildChild();
    }

    /// <inheritdoc />
    protected override void PerformRebuild()
    {
        if (NewWidget is { } newWidget)
        {
            // NewWidget can be null if, for instance, we were rebuilt due to a reassemble.
            NewWidget = null;
            Update(newWidget);
        }

        base.PerformRebuild();
        DebugAssertions.Assert(NewWidget is null);
    }

    private void RebuildChild()
    {
        try
        {
            _child = UpdateChild(_child, ((RenderObjectToWidgetAdapter<T>)Widget).Child, RootChildSlot);
        }
        catch (Exception exception)
        {
            var details = new FlutterErrorDetails(
                exception: exception,
                stack: exception.StackTrace,
                library: "widgets library",
                context: new ErrorDescription("attaching to the render tree"));
            FlutterError.ReportError(details);
            Widget error = ErrorWidget.Builder(details);
            _child = UpdateChild(null, error, RootChildSlot);
        }
    }

    /// <inheritdoc />
    public override void InsertRenderObjectChild(RenderObject child, object? slot)
    {
        DebugAssertions.Assert(ReferenceEquals(slot, RootChildSlot));
        DebugAssertions.Assert(Container.DebugValidateChild(child));
        Container.Child = (T)child;
    }

    /// <inheritdoc />
    public override void MoveRenderObjectChild(RenderObject child, object? oldSlot, object? newSlot)
    {
        DebugAssertions.Assert(false);
    }

    /// <inheritdoc />
    public override void RemoveRenderObjectChild(RenderObject child, object? slot)
    {
        DebugAssertions.Assert(ReferenceEquals(Container.Child, child));
        Container.Child = null;
    }
}
