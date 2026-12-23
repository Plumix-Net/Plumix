using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Rendering;
using Plumix.UI;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/focus_manager.dart

namespace Plumix.Widgets;

public enum KeyEventResult
{
    Ignored,
    Handled,
    SkipRemainingHandlers
}

public enum FocusHighlightMode
{
    Touch,
    Traditional,
}

public enum FocusHighlightStrategy
{
    Automatic,
    AlwaysTouch,
    AlwaysTraditional,
}

/// <summary>Dart parity source: <c>UnfocusDisposition</c>.</summary>
public enum UnfocusDisposition
{
    /// <summary>Focus falls back to the nearest enclosing scope, which forgets its focused children.</summary>
    Scope,

    /// <summary>Focus falls back to the scope's previously focused child, if there is one.</summary>
    PreviouslyFocusedChild,
}

public delegate KeyEventResult FocusOnKeyEventCallback(FocusNode node, KeyEvent @event);

/// <summary>
/// Signature of a callback used by <c>Focus.OnKey</c> and <c>FocusScope.OnKey</c> to receive key
/// events (focus_manager.dart's <c>FocusOnKeyCallback</c>).
/// </summary>
[Obsolete("Use FocusOnKeyEventCallback instead. Mirrors Flutter's deprecation after v3.18.0-2.0.pre.")]
public delegate KeyEventResult FocusOnKeyCallback(FocusNode node, RawKeyEvent @event);
public delegate KeyEventResult OnKeyEventCallback(KeyEvent @event);

/// <summary>Dart parity source: <c>combineKeyEventResults</c>.</summary>
public static class KeyEventResults
{
    public static KeyEventResult Combine(IEnumerable<KeyEventResult> results)
    {
        bool hasSkipRemainingHandlers = false;
        foreach (KeyEventResult result in results)
        {
            switch (result)
            {
                case KeyEventResult.Handled:
                    return KeyEventResult.Handled;
                case KeyEventResult.SkipRemainingHandlers:
                    hasSkipRemainingHandlers = true;
                    break;
                case KeyEventResult.Ignored:
                default:
                    break;
            }
        }

        return hasSkipRemainingHandlers ? KeyEventResult.SkipRemainingHandlers : KeyEventResult.Ignored;
    }
}

/// <summary>Dart parity source: <c>_Autofocus</c>.</summary>
internal readonly record struct PendingAutofocus(FocusScopeNode Scope, FocusNode AutofocusNode)
{
    internal void ApplyIfValid(FocusManager manager)
    {
        bool shouldApply =
            (Scope.Parent != null || ReferenceEquals(Scope, manager.RootScope))
            && ReferenceEquals(Scope.Manager, manager)
            && Scope.FocusedChild == null
            && AutofocusNode.Ancestors.Contains(Scope);
        if (shouldApply)
        {
            FocusNode autofocusNode = AutofocusNode;
            System.Diagnostics.Debug.Assert(FocusManager.FocusDebug(() => $"Applying autofocus: {autofocusNode}"));
            autofocusNode.DoRequestFocus(findFirstFocus: true);
        }
        else
        {
            FocusNode autofocusNode = AutofocusNode;
            System.Diagnostics.Debug.Assert(
                FocusManager.FocusDebug(() => $"Autofocus request discarded for node: {autofocusNode}."));
        }
    }
}

/// <summary>Dart parity source: <c>FocusAttachment</c>.</summary>
public class FocusAttachment
{
    private readonly FocusNode _node;

    internal FocusAttachment(FocusNode node)
    {
        _node = node;
    }

    public bool IsAttached => ReferenceEquals(_node.Attachment, this);

    public void Detach()
    {
        System.Diagnostics.Debug.Assert(
            FocusManager.FocusDebug(
                () => "Detaching node:",
                () => [_node, $"With enclosing scope {DartString.Of(_node.EnclosingScope)}"]));
        if (!IsAttached)
        {
            return;
        }

        if (_node.HasPrimaryFocus
            || (_node.Manager != null && ReferenceEquals(_node.Manager.MarkedForFocus, _node)))
        {
            _node.Unfocus(UnfocusDisposition.PreviouslyFocusedChild);
        }

        _node.Manager?.MarkDetached(_node);
        _node.Parent?.RemoveChild(_node);
        _node.Attachment = null;
    }

    public void Reparent(FocusNode? parent = null)
    {
        if (!IsAttached)
        {
            return;
        }

        if (_node.Context is not { } context)
        {
            return;
        }

        parent ??= Focus.MaybeOf(context, scopeOk: true);
        parent ??= context.Owner!.FocusManager.RootScope;
        parent.Reparent(_node);
    }
}

/// <summary>Dart parity source: <c>FocusNode</c>.</summary>
/// <remarks>Dart's <c>DiagnosticableTreeMixin</c> is the <see cref="IDiagnosticableTree"/> surface below
/// (C# has no mixins and <see cref="ChangeNotifier"/> is the base class).</remarks>
public class FocusNode : ChangeNotifier, IDiagnosticableTree
{
    private readonly List<FocusNode> _children = [];
    private List<FocusNode>? _ancestors;
    private List<FocusNode>? _descendants;
    private FocusScopeNode? _enclosingScope;
    private bool _skipTraversal;
    private bool _canRequestFocus;
    private bool _descendantsAreFocusable;
    private bool _descendantsAreTraversable;
    private bool _hasKeyboardToken;
    private bool _requestFocusWhenReparented;

    public FocusNode(
        string? debugLabel = null,
        FocusOnKeyEventCallback? onKeyEvent = null,
        bool skipTraversal = false,
        bool canRequestFocus = true,
        bool descendantsAreFocusable = true,
        bool descendantsAreTraversable = true,
#pragma warning disable CS0618
        FocusOnKeyCallback? onKey = null)
#pragma warning restore CS0618
    {
        _skipTraversal = skipTraversal;
        _canRequestFocus = canRequestFocus;
        _descendantsAreFocusable = descendantsAreFocusable;
        _descendantsAreTraversable = descendantsAreTraversable;
        OnKeyEvent = onKeyEvent;
#pragma warning disable CS0618
        OnKey = onKey;
#pragma warning restore CS0618
        DebugLabel = debugLabel;

        if (FlutterMemoryAllocations.KFlutterMemoryAllocationsEnabled)
        {
            MaybeDispatchObjectCreation(this);
        }
    }

    public string? DebugLabel { get; set; }

    /// <summary>
    /// Called if this focus node receives a key event while focused (i.e. when
    /// <see cref="HasFocus"/> returns true).
    /// </summary>
    /// <remarks>This property is deprecated and will be removed. Use <see cref="OnKeyEvent"/> instead.</remarks>
    [Obsolete("Use OnKeyEvent instead. Mirrors Flutter's deprecation after v3.18.0-2.0.pre.")]
    public FocusOnKeyCallback? OnKey { get; set; }

    public FocusOnKeyEventCallback? OnKeyEvent { get; set; }

    /// <summary>C#-only override of <see cref="Rect"/> for nodes whose render object is not the focus box.</summary>
    internal Rect? TraversalRect { get; set; }

    internal FocusManager? Manager { get; private set; }

    internal FocusAttachment? Attachment { get; set; }

    /// <summary>Dart parity source: <c>FocusNode.context</c>.</summary>
    public BuildContext? Context { get; private set; }

    /// <summary>The element <see cref="Context"/> belongs to.</summary>
    internal Element? AttachmentElement => Context as Element;

    /// <summary>Dart parity source: <c>FocusNode.parent</c>.</summary>
    public FocusNode? Parent { get; private set; }

    /// <summary>Dart parity source: <c>FocusNode.children</c>.</summary>
    public IReadOnlyList<FocusNode> Children => _children;

    /// <summary>Dart parity source: <c>FocusNode.skipTraversal</c>.</summary>
    public bool SkipTraversal
    {
        get
        {
            if (_skipTraversal)
            {
                return true;
            }

            foreach (FocusNode ancestor in Ancestors)
            {
                if (!ancestor.DescendantsAreTraversable)
                {
                    return true;
                }
            }

            return false;
        }
        set
        {
            if (value == _skipTraversal)
            {
                return;
            }

            _skipTraversal = value;
            Manager?.MarkPropertiesChanged(this);
        }
    }

    /// <summary>Dart parity source: <c>FocusNode.canRequestFocus</c>.</summary>
    public bool CanRequestFocus
    {
        get => RawCanRequestFocus && Ancestors.All(static ancestor => ancestor.DescendantsAreFocusable);
        set
        {
            if (value == _canRequestFocus)
            {
                return;
            }

            _canRequestFocus = value;
            if (HasFocus && !value)
            {
                Unfocus(UnfocusDisposition.PreviouslyFocusedChild);
            }

            Manager?.MarkPropertiesChanged(this);
        }
    }

    /// <summary>The node's own flag, before the ancestor chain is consulted.</summary>
    private protected bool RawCanRequestFocus => _canRequestFocus;

    /// <summary>Dart parity source: <c>FocusNode.descendantsAreFocusable</c>.</summary>
    public virtual bool DescendantsAreFocusable
    {
        get => _descendantsAreFocusable;
        set
        {
            if (value == _descendantsAreFocusable)
            {
                return;
            }

            _descendantsAreFocusable = value;
            if (!value && HasFocus)
            {
                Unfocus(UnfocusDisposition.PreviouslyFocusedChild);
            }

            Manager?.MarkPropertiesChanged(this);
        }
    }

    /// <summary>Dart parity source: <c>FocusNode.descendantsAreTraversable</c>.</summary>
    public bool DescendantsAreTraversable
    {
        get => _descendantsAreTraversable;
        set
        {
            if (value == _descendantsAreTraversable)
            {
                return;
            }

            _descendantsAreTraversable = value;
            Manager?.MarkPropertiesChanged(this);
        }
    }

    /// <summary>Dart parity source: <c>FocusNode.traversalChildren</c>.</summary>
    public virtual IEnumerable<FocusNode> TraversalChildren =>
        DescendantsAreFocusable
            ? Children.Where(static node => !node.SkipTraversal && node.CanRequestFocus)
            : [];

    /// <summary>Dart parity source: <c>FocusNode.descendants</c>.</summary>
    public IReadOnlyList<FocusNode> Descendants
    {
        get
        {
            if (_descendants == null)
            {
                var result = new List<FocusNode>();
                foreach (FocusNode child in _children)
                {
                    result.AddRange(child.Descendants);
                    result.Add(child);
                }

                _descendants = result;
            }

            return _descendants;
        }
    }

    /// <summary>Dart parity source: <c>FocusNode.traversalDescendants</c>.</summary>
    public virtual IEnumerable<FocusNode> TraversalDescendants =>
        DescendantsAreFocusable
            ? Descendants.Where(static node => !node.SkipTraversal && node.CanRequestFocus)
            : [];

    /// <summary>Dart parity source: <c>FocusNode.ancestors</c>.</summary>
    public IReadOnlyList<FocusNode> Ancestors
    {
        get
        {
            if (_ancestors == null)
            {
                var result = new List<FocusNode>();
                for (FocusNode? parent = Parent; parent != null; parent = parent.Parent)
                {
                    result.Add(parent);
                }

                _ancestors = result;
            }

            return _ancestors;
        }
    }

    /// <summary>Dart parity source: <c>FocusNode.hasFocus</c>.</summary>
    public bool HasFocus =>
        HasPrimaryFocus || (Manager?.PrimaryFocus?.Ancestors.Contains(this) ?? false);

    /// <summary>Dart parity source: <c>FocusNode.hasPrimaryFocus</c>.</summary>
    public bool HasPrimaryFocus => ReferenceEquals(Manager?.PrimaryFocus, this);

    public FocusHighlightMode HighlightMode => FocusManager.Instance.HighlightMode;

    /// <summary>Dart parity source: <c>FocusNode.nearestScope</c>.</summary>
    public virtual FocusScopeNode? NearestScope => EnclosingScope;

    /// <summary>Dart parity source: <c>FocusNode.enclosingScope</c>.</summary>
    public FocusScopeNode? EnclosingScope => _enclosingScope ??= Parent?.NearestScope;

    /// <summary>Alias kept for call sites written against the pre-tree model.</summary>
    internal FocusScopeNode? Scope => EnclosingScope;

    /// <summary>
    /// The rectangle of the attached widget in global coordinates, mostly used by the traversal policies.
    /// Dart parity source: <c>FocusNode.rect</c>.
    /// </summary>
    public Rect Rect
    {
        get
        {
            if (TraversalRect is { } traversalRect)
            {
                return traversalRect;
            }

            RenderObject @object = DebugCheckedRenderObject("bounds");
            Matrix4 transform = @object.GetTransformTo(null);
            Offset topLeft = MatrixUtils.TransformPoint(transform, @object.SemanticBoundsForSemantics.TopLeft);
            Offset bottomRight = MatrixUtils.TransformPoint(transform, @object.SemanticBoundsForSemantics.BottomRight);
            return Rect.FromLTRB(topLeft.Dx, topLeft.Dy, bottomRight.Dx, bottomRight.Dy);
        }
    }

    /// <summary>Dart parity source: <c>FocusNode.size</c>.</summary>
    public Size Size => Rect.Size;

    /// <summary>
    /// The global offset to the upper left corner of the attached widget.
    /// Dart parity source: <c>FocusNode.offset</c>.
    /// </summary>
    public Offset Offset
    {
        get
        {
            if (TraversalRect is { } traversalRect)
            {
                return traversalRect.TopLeft;
            }

            RenderObject @object = DebugCheckedRenderObject("offset");
            return MatrixUtils.TransformPoint(@object.GetTransformTo(null), @object.SemanticBoundsForSemantics.TopLeft);
        }
    }

    private RenderObject DebugCheckedRenderObject(string what)
    {
        DebugAssertions.Assert(
            Context is not null,
            $"Tried to get the {what} of a focus node that didn't have its context set yet.\n"
            + "The context needs to be set before trying to evaluate traversal policies. "
            + "Setting the context is typically done with the attach method.");
        return Context!.FindRenderObject()!;
    }

    /// <summary>Dart parity source: <c>FocusNode.unfocus</c>.</summary>
    public void Unfocus(UnfocusDisposition disposition = UnfocusDisposition.Scope)
    {
        if (!HasFocus && (Manager == null || !ReferenceEquals(Manager.MarkedForFocus, this)))
        {
            return;
        }

        FocusScopeNode? scope = EnclosingScope;
        if (scope == null)
        {
            return;
        }

        switch (disposition)
        {
            case UnfocusDisposition.Scope:
                if (scope.CanRequestFocus)
                {
                    scope.ClearFocusedChildren();
                }

                while (scope != null && !scope.CanRequestFocus)
                {
                    scope = scope.EnclosingScope ?? Manager?.RootScope;
                }

                scope?.DoRequestFocus(findFirstFocus: false);
                break;
            case UnfocusDisposition.PreviouslyFocusedChild:
                if (scope.CanRequestFocus)
                {
                    scope.RemoveFocusedChild(this);
                }

                while (scope != null && !scope.CanRequestFocus)
                {
                    scope.EnclosingScope?.RemoveFocusedChild(scope);
                    scope = scope.EnclosingScope ?? Manager?.RootScope;
                }

                scope?.DoRequestFocus(findFirstFocus: true);
                break;
        }

        System.Diagnostics.Debug.Assert(
            FocusManager.FocusDebug(
                () => "Unfocused node:",
                () =>
                [
                    $"primary focus was {this}",
                    $"next focus will be {DartString.Of(Manager?.MarkedForFocus)}",
                ]));
    }

    /// <summary>Dart parity source: <c>FocusNode.consumeKeyboardToken</c>.</summary>
    public bool ConsumeKeyboardToken()
    {
        if (!_hasKeyboardToken)
        {
            return false;
        }

        _hasKeyboardToken = false;
        return true;
    }

    /// <summary>
    /// Dart parity source: <c>FocusNode.requestFocus</c>. The primary focus changes on the next
    /// microtask.
    /// </summary>
    public void RequestFocus()
    {
        DoRequestFocus(findFirstFocus: true);
    }

    /// <summary>Dart parity source: <c>FocusNode.requestFocus(node)</c>.</summary>
    public void RequestFocus(FocusNode node)
    {
        ArgumentNullException.ThrowIfNull(node);
        if (node.Parent == null)
        {
            Reparent(node);
        }

        node.DoRequestFocus(findFirstFocus: true);
    }

    /// <summary>Dart parity source: <c>FocusNode.nextFocus</c>.</summary>
    public bool NextFocus() => FocusTraversalGroup.PolicyForNode(this).Next(this);

    /// <summary>Dart parity source: <c>FocusNode.previousFocus</c>.</summary>
    public bool PreviousFocus() => FocusTraversalGroup.PolicyForNode(this).Previous(this);

    /// <summary>Dart parity source: <c>FocusNode.focusInDirection</c>.</summary>
    public bool FocusInDirection(TraversalDirection direction) =>
        FocusTraversalGroup.PolicyForNode(this).InDirection(this, direction);

    /// <summary>Dart parity source: <c>FocusNode.attach</c>.</summary>
    public FocusAttachment Attach(
        BuildContext? context,
        FocusOnKeyEventCallback? onKeyEvent = null,
#pragma warning disable CS0618
        FocusOnKeyCallback? onKey = null)
    {
        Context = context;
        OnKey = onKey ?? OnKey;
#pragma warning restore CS0618
        OnKeyEvent = onKeyEvent ?? OnKeyEvent;
        Attachment = new FocusAttachment(this);
        return Attachment;
    }

    internal KeyEventResult HandleKeyEvent(KeyEvent @event)
    {
        return OnKeyEvent?.Invoke(this, @event) ?? KeyEventResult.Ignored;
    }

    /// <summary>Dart parity source: <c>FocusNode._reparent</c>.</summary>
    internal void Reparent(FocusNode child)
    {
        ArgumentNullException.ThrowIfNull(child);
        if (ReferenceEquals(child, this))
        {
            throw new ArgumentException("Tried to make a child into a parent of itself.", nameof(child));
        }

        if (ReferenceEquals(child.Parent, this))
        {
            return;
        }

        FocusScopeNode? oldScope = child.EnclosingScope;
        bool hadFocus = child.HasFocus;
        child.Parent?.RemoveChild(child, removeScopeFocus: !ReferenceEquals(oldScope, NearestScope));
        _children.Add(child);
        child.Parent = this;
        child.ResetAncestorCache();
        child.UpdateManager(Manager);
        foreach (FocusNode ancestor in child.Ancestors)
        {
            ancestor._descendants = null;
        }

        child.ClearEnclosingScopeCache();
        if (hadFocus)
        {
            Manager?.PrimaryFocus?.SetAsFocusedChildForScope();
        }

        if (oldScope != null && child.Context != null && !ReferenceEquals(child.EnclosingScope, oldScope))
        {
            FocusTraversalGroup.MaybeOf(child.Context)?.ChangedScope(child, oldScope);
        }

        if (child._requestFocusWhenReparented)
        {
            child._requestFocusWhenReparented = false;
            child.DoRequestFocus(findFirstFocus: true);
        }
    }

    /// <summary>Dart parity source: <c>FocusNode._removeChild</c>.</summary>
    internal void RemoveChild(FocusNode node, bool removeScopeFocus = true)
    {
        if (!_children.Contains(node))
        {
            return;
        }

        if (removeScopeFocus && node.EnclosingScope is { } nodeScope)
        {
            nodeScope.RemoveFocusedChild(node);
            foreach (FocusNode descendant in node.Descendants.ToArray())
            {
                if (ReferenceEquals(descendant.EnclosingScope, nodeScope))
                {
                    nodeScope.RemoveFocusedChild(descendant);
                }
            }
        }

        node.Parent = null;
        node.ClearEnclosingScopeCache();
        node.ResetAncestorCache();
        _children.Remove(node);
        foreach (FocusNode ancestor in Ancestors)
        {
            ancestor._descendants = null;
        }

        _descendants = null;
    }

    /// <summary>Dart parity source: <c>FocusNode._clearEnclosingScopeCache</c>.</summary>
    private void ClearEnclosingScopeCache()
    {
        FocusScopeNode? cachedScope = _enclosingScope;
        if (cachedScope == null)
        {
            return;
        }

        _enclosingScope = null;
        foreach (FocusNode child in _children)
        {
            if (ReferenceEquals(cachedScope, child._enclosingScope))
            {
                child.ClearEnclosingScopeCache();
            }
        }
    }

    /// <summary>Drops the cached ancestor list of this node and of everything below it.</summary>
    private void ResetAncestorCache()
    {
        _ancestors = null;
        foreach (FocusNode descendant in _children)
        {
            descendant.ResetAncestorCache();
        }
    }

    /// <summary>Dart parity source: <c>FocusNode._updateManager</c>.</summary>
    internal void UpdateManager(FocusManager? manager)
    {
        Manager = manager;
        foreach (FocusNode descendant in Descendants)
        {
            descendant.Manager = manager;
            descendant._ancestors = null;
        }
    }

    /// <summary>Dart parity source: <c>FocusNode._markNextFocus</c>.</summary>
    private protected void MarkNextFocus(FocusNode newFocus)
    {
        if (Manager != null)
        {
            Manager.MarkNextFocus(this);
            return;
        }

        newFocus.SetAsFocusedChildForScope();
        newFocus.Notify();
        if (!ReferenceEquals(newFocus, this))
        {
            Notify();
        }
    }

    /// <summary>Dart parity source: <c>FocusNode._notify</c>.</summary>
    internal void Notify()
    {
        if (Parent == null)
        {
            return;
        }

        if (HasPrimaryFocus)
        {
            SetAsFocusedChildForScope();
        }

        NotifyListeners();
    }

    /// <summary>Dart parity source: <c>FocusNode._doRequestFocus</c>.</summary>
    internal virtual void DoRequestFocus(bool findFirstFocus)
    {
        if (!CanRequestFocus)
        {
            System.Diagnostics.Debug.Assert(
                FocusManager.FocusDebug(
                    () => $"Node NOT requesting focus because canRequestFocus is false: {this}"));
            return;
        }

        if (Parent == null)
        {
            _requestFocusWhenReparented = true;
            return;
        }

        SetAsFocusedChildForScope();
        if (HasPrimaryFocus
            && (Manager!.MarkedForFocus == null || ReferenceEquals(Manager.MarkedForFocus, this)))
        {
            return;
        }

        _hasKeyboardToken = true;
        System.Diagnostics.Debug.Assert(FocusManager.FocusDebug(() => $"Node requesting focus: {this}"));
        MarkNextFocus(this);
    }

    /// <summary>Dart parity source: <c>FocusNode._setAsFocusedChildForScope</c>.</summary>
    internal void SetAsFocusedChildForScope()
    {
        FocusNode scopeFocus = this;
        foreach (FocusNode ancestor in Ancestors)
        {
            if (ancestor is not FocusScopeNode scopeAncestor)
            {
                continue;
            }

            System.Diagnostics.Debug.Assert(
                FocusManager.FocusDebug(
                    () => $"Setting {scopeFocus} as focused child for scope:",
                    () => [scopeAncestor]));
            scopeAncestor.RemoveFocusedChild(scopeFocus);
            scopeAncestor.AddFocusedChild(scopeFocus);
            scopeFocus = scopeAncestor;
        }
    }

    public override void Dispose()
    {
        Attachment?.Detach();
        base.Dispose();
    }

    // -- Diagnostics (Dart's DiagnosticableTreeMixin) -------------------------------------------------

    /// <summary>Dart parity source: <c>FocusNode.debugFillProperties</c>.</summary>
    public virtual void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        properties.Add(new DiagnosticsProperty<BuildContext>(
            "context", Context, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new FlagProperty(
            "descendantsAreFocusable",
            value: DescendantsAreFocusable,
            ifFalse: "DESCENDANTS UNFOCUSABLE",
            defaultValue: true));
        properties.Add(new FlagProperty(
            "descendantsAreTraversable",
            value: DescendantsAreTraversable,
            ifFalse: "DESCENDANTS UNTRAVERSABLE",
            defaultValue: true));
        properties.Add(new FlagProperty(
            "canRequestFocus",
            value: CanRequestFocus,
            ifFalse: "NOT FOCUSABLE",
            defaultValue: true));
        properties.Add(new FlagProperty(
            "hasFocus",
            value: HasFocus && !HasPrimaryFocus,
            ifTrue: "IN FOCUS PATH",
            defaultValue: false));
        properties.Add(new FlagProperty(
            "hasPrimaryFocus",
            value: HasPrimaryFocus,
            ifTrue: "PRIMARY FOCUS",
            defaultValue: false));
    }

    /// <summary>Dart parity source: <c>FocusNode.debugDescribeChildren</c>.</summary>
    public virtual List<DiagnosticsNode> DebugDescribeChildren()
    {
        int count = 1;
        return _children.Select(child => child.ToDiagnosticsNode(name: $"Child {count++}")).ToList();
    }

    /// <summary>Dart parity source: <c>FocusNode.toStringShort</c>.</summary>
    public virtual string ToStringShort()
    {
        bool hasDebugLabel = !string.IsNullOrEmpty(DebugLabel);
        string extraData = (hasDebugLabel ? DebugLabel : string.Empty)
            + (HasFocus && hasDebugLabel ? " " : string.Empty)
            + (HasFocus && !HasPrimaryFocus ? "[IN FOCUS PATH]" : string.Empty)
            + (HasPrimaryFocus ? "[PRIMARY FOCUS]" : string.Empty);
        return Diagnostics.DescribeIdentity(this) + (extraData.Length > 0 ? $"({extraData})" : string.Empty);
    }

    /// <summary>Dart's <c>DiagnosticableTreeMixin.toDiagnosticsNode</c>.</summary>
    public virtual DiagnosticsNode ToDiagnosticsNode(string? name = null, DiagnosticsTreeStyle? style = null) =>
        new DiagnosticableTreeNode(name, this, style);

    /// <inheritdoc />
    public override string ToString() => ToString(DiagnosticLevel.Info);

    /// <summary>Dart's <c>DiagnosticableTreeMixin.toString({minLevel})</c>.</summary>
    public virtual string ToString(DiagnosticLevel minLevel) => Constants.KDebugMode
        ? ToDiagnosticsNode(style: DiagnosticsTreeStyle.SingleLine).ToString(null, minLevel)
        : ToStringShort();

    /// <summary>Dart's <c>DiagnosticableTreeMixin.toStringShallow</c>.</summary>
    public virtual string ToStringShallow(string joiner = ", ", DiagnosticLevel minLevel = DiagnosticLevel.Debug) =>
        FocusDiagnostics.ToStringShallow(this, joiner, minLevel);

    /// <summary>Dart's <c>DiagnosticableTreeMixin.toStringDeep</c>.</summary>
    public virtual string ToStringDeep(
        string prefixLineOne = "",
        string? prefixOtherLines = null,
        DiagnosticLevel minLevel = DiagnosticLevel.Debug,
        int wrapWidth = 65) =>
        ToDiagnosticsNode().ToStringDeep(
            prefixLineOne: prefixLineOne,
            prefixOtherLines: prefixOtherLines,
            minLevel: minLevel,
            wrapWidth: wrapWidth);
}

/// <summary>Dart parity source: <c>FocusScopeNode</c>.</summary>
public class FocusScopeNode : FocusNode
{
    private readonly List<FocusNode> _focusedChildren = [];

    public FocusScopeNode(
        string? debugLabel = null,
        FocusOnKeyEventCallback? onKeyEvent = null,
        bool skipTraversal = false,
        bool canRequestFocus = true,
        TraversalEdgeBehavior traversalEdgeBehavior = TraversalEdgeBehavior.ClosedLoop,
        TraversalEdgeBehavior directionalTraversalEdgeBehavior = TraversalEdgeBehavior.Stop,
#pragma warning disable CS0618
        FocusOnKeyCallback? onKey = null)
#pragma warning restore CS0618
        : base(
            debugLabel: debugLabel,
            onKeyEvent: onKeyEvent,
            skipTraversal: skipTraversal,
            canRequestFocus: canRequestFocus,
            descendantsAreFocusable: true,
            onKey: onKey)
    {
        TraversalEdgeBehavior = traversalEdgeBehavior;
        DirectionalTraversalEdgeBehavior = directionalTraversalEdgeBehavior;
    }

    public override FocusScopeNode? NearestScope => this;

    public override bool DescendantsAreFocusable
    {
        get => RawCanRequestFocus && base.DescendantsAreFocusable;
        set => base.DescendantsAreFocusable = value;
    }

    /// <summary>How Tab/Shift-Tab traversal behaves at the first/last node of this scope.</summary>
    public TraversalEdgeBehavior TraversalEdgeBehavior { get; set; }

    /// <summary>How arrow-key traversal behaves at the edge node of this scope.</summary>
    public TraversalEdgeBehavior DirectionalTraversalEdgeBehavior { get; set; }

    /// <summary>Dart parity source: <c>FocusScopeNode.isFirstFocus</c>.</summary>
    public bool IsFirstFocus => ReferenceEquals(EnclosingScope?.FocusedChild, this);

    /// <summary>Dart parity source: <c>FocusScopeNode.focusedChild</c>.</summary>
    public FocusNode? FocusedChild => _focusedChildren.Count == 0 ? null : _focusedChildren[^1];

    /// <summary>Alias kept for call sites written against the pre-tree model.</summary>
    internal bool HasFocusInScope => HasFocus;

    public override IEnumerable<FocusNode> TraversalChildren =>
        CanRequestFocus ? base.TraversalChildren : [];

    public override IEnumerable<FocusNode> TraversalDescendants =>
        CanRequestFocus ? base.TraversalDescendants : [];

    /// <summary>Dart parity source: <c>FocusScopeNode.setFirstFocus</c>.</summary>
    public void SetFirstFocus(FocusScopeNode scope)
    {
        ArgumentNullException.ThrowIfNull(scope);
        if (ReferenceEquals(scope, this))
        {
            throw new ArgumentException("Unexpected self-reference in SetFirstFocus.", nameof(scope));
        }

        System.Diagnostics.Debug.Assert(
            FocusManager.FocusDebug(() => $"Setting scope as first focus in {this} to node:", () => [scope]));
        if (scope.Parent == null)
        {
            Reparent(scope);
        }

        if (HasFocus)
        {
            scope.DoRequestFocus(findFirstFocus: true);
        }
        else
        {
            scope.SetAsFocusedChildForScope();
        }
    }

    /// <summary>Dart parity source: <c>FocusScopeNode.autofocus</c>.</summary>
    public void Autofocus(FocusNode node)
    {
        ArgumentNullException.ThrowIfNull(node);
        if (node.Parent == null)
        {
            Reparent(node);
        }

        System.Diagnostics.Debug.Assert(
            FocusManager.FocusDebug(() => $"Autofocus scheduled for {node}: scope {this}"));
        Manager?.AddPendingAutofocus(new PendingAutofocus(this, node));
        Manager?.MarkNeedsUpdate();
    }

    /// <summary>Dart parity source: <c>FocusScopeNode.requestScopeFocus</c>.</summary>
    public void RequestScopeFocus() => DoRequestFocus(findFirstFocus: false);

    /// <summary>Dart parity source: <c>FocusScopeNode._doRequestFocus(findFirstFocus: true)</c>.</summary>
    internal bool RequestFirstFocus()
    {
        DoRequestFocus(findFirstFocus: true);
        return HasFocus;
    }

    internal void AddFocusedChild(FocusNode node) => _focusedChildren.Add(node);

    internal void RemoveFocusedChild(FocusNode node) => _focusedChildren.Remove(node);

    internal void ClearFocusedChildren() => _focusedChildren.Clear();

    internal IReadOnlyList<FocusNode> FocusedChildren => _focusedChildren;

    /// <summary>Dart parity source: <c>FocusScopeNode.debugFillProperties</c>.</summary>
    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        if (_focusedChildren.Count == 0)
        {
            return;
        }

        List<string> childList = Enumerable.Reverse(_focusedChildren)
            .Select(static child => child.ToStringShort())
            .ToList();
        properties.Add(new IterableProperty<string>(
            "focusedChildren", childList, defaultValue: Enumerable.Empty<string>()));
        properties.Add(new DiagnosticsProperty<TraversalEdgeBehavior>(
            "traversalEdgeBehavior", TraversalEdgeBehavior, defaultValue: TraversalEdgeBehavior.ClosedLoop));
    }

    internal override void DoRequestFocus(bool findFirstFocus)
    {
        while (_focusedChildren.Count > 0
               && (!_focusedChildren[^1].CanRequestFocus || _focusedChildren[^1].EnclosingScope == null))
        {
            _focusedChildren.RemoveAt(_focusedChildren.Count - 1);
        }

        FocusNode? focusedChild = FocusedChild;
        if (!findFirstFocus || focusedChild == null)
        {
            if (CanRequestFocus)
            {
                SetAsFocusedChildForScope();
                MarkNextFocus(this);
            }

            return;
        }

        focusedChild.DoRequestFocus(findFirstFocus: true);
    }
}

/// <summary>Dart parity source: <c>_AppLifecycleListener</c>.</summary>
internal sealed class FocusAppLifecycleListener : WidgetsBindingObserver
{
    private readonly Action<AppLifecycleState> _onLifecycleStateChanged;

    internal FocusAppLifecycleListener(Action<AppLifecycleState> onLifecycleStateChanged)
    {
        _onLifecycleStateChanged = onLifecycleStateChanged;
    }

    public void DidChangeAppLifecycleState(AppLifecycleState state) => _onLifecycleStateChanged(state);
}

/// <summary>Dart parity source: <c>FocusManager</c>.</summary>
/// <remarks>Dart's <c>DiagnosticableTreeMixin</c> is the <see cref="IDiagnosticableTree"/> surface at the end
/// of the class.</remarks>
public class FocusManager : ChangeNotifier, IDiagnosticableTree
{
    /// <summary>
    /// Setting to true will cause extensive logging to occur when focus changes occur.
    /// </summary>
    /// <remarks>
    /// Dart's top-level <c>debugFocusChanges</c>. Can be used to debug focus issues: each time the focus
    /// changes, the focus tree will be printed and requests for focus and other focus operations will be
    /// logged. This has no effect in release builds.
    /// </remarks>
    public static bool DebugFocusChanges { get; set; }

    /// <summary>
    /// Dart's private top-level <c>_focusDebug</c>: prints <paramref name="messageFunc"/> (and each of
    /// <paramref name="detailsFunc"/>'s details) through <see cref="Print.DebugPrint"/> when
    /// <see cref="DebugFocusChanges"/> is set.
    /// </summary>
    /// <remarks>
    /// Always call it inside an assert, so it is removed outside a debug build and the closures avoid
    /// the string interpolation while <see cref="DebugFocusChanges"/> is false:
    /// <c>System.Diagnostics.Debug.Assert(FocusManager.FocusDebug(() => $"Blah {foo}"));</c>.
    /// It throws an <see cref="InvalidOperationException"/> (Dart's <c>StateError</c>) when called in a
    /// release build.
    /// </remarks>
    internal static bool FocusDebug(Func<string> messageFunc, Func<IEnumerable<object>>? detailsFunc = null)
    {
        if (Constants.KReleaseMode)
        {
            throw new InvalidOperationException(
                "_focusDebug was called in Release mode. It should always be wrapped in "
                + "an assert. Always call _focusDebug like so:\n"
                + "  assert(_focusDebug(() => 'Blah $foo'));");
        }

        if (!DebugFocusChanges)
        {
            return true;
        }

        Print.DebugPrint($"FOCUS: {messageFunc()}");
        IEnumerable<object> details = detailsFunc?.Invoke() ?? [];
        foreach (object detail in details)
        {
            Print.DebugPrint($"    {detail}");
        }

        // Return true so that it can be used inside of an assert.
        return true;
    }

    private readonly HashSet<FocusNode> _dirtyNodes = [];
    private readonly List<PendingAutofocus> _pendingAutofocuses = [];
    private FocusScopeNode _rootScope = new(debugLabel: "Root Focus Scope");
    private readonly HighlightModeManager _highlightManager;
    private bool _haveScheduledUpdate;
    private FocusAppLifecycleListener? _appLifecycleListener;
    private FocusNode? _suspendedNode;

    public FocusManager()
    {
        // Dart's field initializer; it reads the primary focus of this manager (see HighlightModeManager).
        _highlightManager = new HighlightModeManager(this);
        if (FlutterMemoryAllocations.KFlutterMemoryAllocationsEnabled)
        {
            MaybeDispatchObjectCreation(this);
        }

        _rootScope.UpdateManager(this);
        if (RespondToLifecycleChange)
        {
            WidgetsBinding? binding = WidgetsBinding.MaybeInstance;
            if (binding is not null)
            {
                _appLifecycleListener = new FocusAppLifecycleListener(HandleAppLifecycleChange);
                binding.AddObserver(_appLifecycleListener);
            }
        }
    }

    /// <summary>Dart parity source: <c>FocusManager._respondToLifecycleChange</c>.</summary>
    private static bool RespondToLifecycleChange =>
        OperatingSystem.IsBrowser()
        || PlatformDefaults.TargetPlatform switch
        {
            TargetPlatform.Android or TargetPlatform.IOS => false,
            _ => true,
        };

    /// <summary>Dart parity source: <c>FocusManager._appLifecycleChange</c>.</summary>
    private void HandleAppLifecycleChange(AppLifecycleState state)
    {
        if (state == AppLifecycleState.Resumed)
        {
            if (!ReferenceEquals(PrimaryFocus, _rootScope))
            {
                System.Diagnostics.Debug.Assert(
                    FocusDebug(() => $"focus changed while app was paused, ignoring {DartString.Of(_suspendedNode)}"));
                _suspendedNode = null;
            }
            else if (_suspendedNode != null)
            {
                if (MarkedForFocus == null)
                {
                    System.Diagnostics.Debug.Assert(FocusDebug(() => $"requesting focus for {_suspendedNode}"));
                    _suspendedNode.RequestFocus();
                }

                _suspendedNode = null;
            }

            return;
        }

        if (!ReferenceEquals(PrimaryFocus, _rootScope))
        {
            System.Diagnostics.Debug.Assert(FocusDebug(() => $"suspending {DartString.Of(PrimaryFocus)}"));
            MarkedForFocus = _rootScope;
            _suspendedNode = PrimaryFocus;
            ApplyFocusChangesIfNeeded();
        }
    }

    /// <summary>Dart parity source: <c>FocusManager.listenToApplicationLifecycleChangesIfSupported</c>.</summary>
    internal void ListenToApplicationLifecycleChangesIfSupported()
    {
        if (_appLifecycleListener == null && RespondToLifecycleChange)
        {
            _appLifecycleListener = new FocusAppLifecycleListener(HandleAppLifecycleChange);
            WidgetsBinding.Instance.AddObserver(_appLifecycleListener);
        }
    }

    public static FocusManager Instance => WidgetsBinding.Instance.FocusManager;

    /// <summary>Registers this manager as the receiver of process-global pointer and key input.</summary>
    /// <remarks>Flutter's <c>FocusManager.registerGlobalHandlers</c>.</remarks>
    public void RegisterGlobalHandlers() => _highlightManager.RegisterGlobalHandlers();

    public FocusNode? PrimaryFocus { get; private set; }

    internal event Action? PrimaryFocusChanged;

    public FocusScopeNode RootScope => _rootScope;

    internal FocusNode? MarkedForFocus { get; private set; }

    public FocusHighlightMode HighlightMode => _highlightManager.HighlightMode;

    public FocusHighlightStrategy HighlightStrategy
    {
        get => _highlightManager.Strategy;
        set
        {
            if (_highlightManager.Strategy == value)
            {
                return;
            }

            _highlightManager.Strategy = value;
        }
    }

    public void AddHighlightModeListener(Action<FocusHighlightMode> listener) =>
        _highlightManager.AddListener(listener);

    public void RemoveHighlightModeListener(Action<FocusHighlightMode> listener) =>
        _highlightManager.RemoveListener(listener);

    /// <summary>Dart parity source: <c>FocusManager.addEarlyKeyEventHandler</c>.</summary>
    public void AddEarlyKeyEventHandler(OnKeyEventCallback handler) =>
        _highlightManager.AddEarlyKeyEventHandler(handler);

    public void RemoveEarlyKeyEventHandler(OnKeyEventCallback handler) =>
        _highlightManager.RemoveEarlyKeyEventHandler(handler);

    public void AddLateKeyEventHandler(OnKeyEventCallback handler) =>
        _highlightManager.AddLateKeyEventHandler(handler);

    public void RemoveLateKeyEventHandler(OnKeyEventCallback handler) =>
        _highlightManager.RemoveLateKeyEventHandler(handler);

    /// <summary>
    /// C#-only: attaches <paramref name="node"/> under <paramref name="scope"/> without going through a
    /// <see cref="FocusAttachment"/>, for nodes that have no widget of their own.
    /// </summary>
    internal void RegisterNode(FocusNode node, FocusScopeNode? scope = null)
    {
        ArgumentNullException.ThrowIfNull(node);
        FocusScopeNode effectiveScope = scope ?? _rootScope;
        if (!ReferenceEquals(effectiveScope, _rootScope) && effectiveScope.Parent == null)
        {
            _rootScope.Reparent(effectiveScope);
        }

        effectiveScope.Reparent(node);
    }

    /// <summary>C#-only counterpart of <see cref="RegisterNode"/>.</summary>
    internal void UnregisterNode(FocusNode node)
    {
        ArgumentNullException.ThrowIfNull(node);
        if (node.HasPrimaryFocus || ReferenceEquals(MarkedForFocus, node))
        {
            node.Unfocus(UnfocusDisposition.PreviouslyFocusedChild);
        }

        MarkDetached(node);
        node.Parent?.RemoveChild(node);
    }

    /// <summary>C#-only convenience wrapper around <see cref="FocusNode.RequestFocus()"/>.</summary>
    internal void RequestFocus(FocusNode node)
    {
        ArgumentNullException.ThrowIfNull(node);
        if (node.Parent == null && !ReferenceEquals(node, _rootScope))
        {
            _rootScope.Reparent(node);
        }

        node.DoRequestFocus(findFirstFocus: true);
    }

    /// <summary>C#-only convenience wrapper around <see cref="FocusNode.Unfocus"/>.</summary>
    internal void Unfocus(FocusNode node)
    {
        ArgumentNullException.ThrowIfNull(node);
        node.Unfocus();
    }

    internal bool FocusNext() => TraversalOrigin().NextFocus();

    internal bool FocusPrevious() => TraversalOrigin().PreviousFocus();

    internal bool FocusInDirection(TraversalDirection direction) =>
        TraversalOrigin().FocusInDirection(direction);

    /// <summary>
    /// The node traversal starts from. Dart's traversal actions read <c>primaryFocus!</c> and then
    /// <c>node.context!</c>, so they only ever run with a mounted node focused; when nothing is
    /// focused yet these C#-only helpers start from the first traversable descendant of the root
    /// scope, which is the node whose context carries the ambient
    /// <see cref="FocusTraversalGroup"/>.
    /// </summary>
    private FocusNode TraversalOrigin()
    {
        if (PrimaryFocus is { } primary && !ReferenceEquals(primary, _rootScope))
        {
            return primary;
        }

        return _rootScope.TraversalDescendants.FirstOrDefault() ?? _rootScope;
    }

    /// <summary>Dart parity source: <c>FocusManager._markDetached</c>.</summary>
    internal void MarkDetached(FocusNode node)
    {
        // The node has been removed from the tree, so it no longer needs to be
        // notified of changes.
        System.Diagnostics.Debug.Assert(FocusDebug(() => $"Node was detached: {node}"));
        if (ReferenceEquals(PrimaryFocus, node))
        {
            PrimaryFocus = null;
        }

        if (ReferenceEquals(MarkedForFocus, node))
        {
            MarkedForFocus = null;
        }

        if (ReferenceEquals(_suspendedNode, node))
        {
            _suspendedNode = null;
        }

        _dirtyNodes.Remove(node);
    }

    /// <summary>Dart parity source: <c>FocusManager._markPropertiesChanged</c>.</summary>
    internal void MarkPropertiesChanged(FocusNode node)
    {
        MarkNeedsUpdate();
        System.Diagnostics.Debug.Assert(FocusDebug(() => $"Properties changed for node {node}."));
        _dirtyNodes.Add(node);
    }

    /// <summary>Dart parity source: <c>FocusManager._markNextFocus</c>.</summary>
    internal void MarkNextFocus(FocusNode node)
    {
        if (ReferenceEquals(PrimaryFocus, node))
        {
            MarkedForFocus = null;
        }
        else
        {
            MarkedForFocus = node;
            MarkNeedsUpdate();
        }
    }

    internal void AddPendingAutofocus(PendingAutofocus autofocus) => _pendingAutofocuses.Add(autofocus);

    /// <summary>Dart parity source: <c>FocusManager._markNeedsUpdate</c>.</summary>
    internal void MarkNeedsUpdate()
    {
        System.Diagnostics.Debug.Assert(
            FocusDebug(
                () => $"Scheduling update, current focus is {DartString.Of(PrimaryFocus)}, "
                      + $"next focus will be {DartString.Of(MarkedForFocus)}"));
        if (_haveScheduledUpdate)
        {
            return;
        }

        _haveScheduledUpdate = true;
        EventLoop.ScheduleMicrotask(ApplyScheduledFocusChanges);
    }

    private void ApplyScheduledFocusChanges()
    {
        if (_haveScheduledUpdate)
        {
            ApplyFocusChangesIfNeeded();
        }
    }

    /// <summary>Dart parity source: <c>FocusManager.applyFocusChangesIfNeeded</c>.</summary>
    public void ApplyFocusChangesIfNeeded()
    {
        System.Diagnostics.Debug.Assert(
            SchedulerBinding.Instance.SchedulerPhase != SchedulerPhase.PersistentCallbacks,
            "Focus changes must not be applied during the build phase.");
        _haveScheduledUpdate = false;
        FocusNode? previousFocus = PrimaryFocus;

        foreach (PendingAutofocus autofocus in _pendingAutofocuses.ToArray())
        {
            autofocus.ApplyIfValid(this);
        }

        _pendingAutofocuses.Clear();

        if (PrimaryFocus == null && MarkedForFocus == null)
        {
            MarkedForFocus = _rootScope;
        }

        System.Diagnostics.Debug.Assert(
            FocusDebug(() => $"Refreshing focus state. Next focus will be {DartString.Of(MarkedForFocus)}"));
        // A node has requested to be the next focus, and isn't already the primary
        // focus.
        if (MarkedForFocus != null && !ReferenceEquals(MarkedForFocus, PrimaryFocus))
        {
            HashSet<FocusNode> previousPath = previousFocus?.Ancestors.ToHashSet() ?? [];
            HashSet<FocusNode> nextPath = MarkedForFocus.Ancestors.ToHashSet();
            _dirtyNodes.UnionWith(nextPath.Except(previousPath));
            _dirtyNodes.UnionWith(previousPath.Except(nextPath));

            PrimaryFocus = MarkedForFocus;
            MarkedForFocus = null;
        }

        if (!ReferenceEquals(previousFocus, PrimaryFocus))
        {
            System.Diagnostics.Debug.Assert(
                FocusDebug(
                    () => $"Updating focus from {DartString.Of(previousFocus)} to {DartString.Of(PrimaryFocus)}"));
            if (previousFocus != null)
            {
                _dirtyNodes.Add(previousFocus);
            }

            if (PrimaryFocus != null)
            {
                _dirtyNodes.Add(PrimaryFocus);
            }
        }

        foreach (FocusNode node in _dirtyNodes.ToArray())
        {
            node.Notify();
        }

        System.Diagnostics.Debug.Assert(
            FocusDebug(() => $"Notified {_dirtyNodes.Count} dirty nodes:", () => _dirtyNodes));
        _dirtyNodes.Clear();
        if (!ReferenceEquals(previousFocus, PrimaryFocus))
        {
            PrimaryFocusChanged?.Invoke();
            NotifyListeners();
        }

        System.Diagnostics.Debug.Assert(DebugDumpFocusTreeIfFocusChangesLogged());
    }

    // The `assert(() { if (debugFocusChanges) debugDumpFocusTree(); return true; }())` closure at the end of
    // Dart's `applyFocusChangesIfNeeded`.
    private static bool DebugDumpFocusTreeIfFocusChangesLogged()
    {
        if (DebugFocusChanges)
        {
            DebugDumpFocusTree();
        }

        return true;
    }

    /// <summary>
    /// Records the event in <see cref="HardwareKeyboard"/> and then routes it through the focus
    /// tree. The host goes through <see cref="KeyEventManager"/> instead, which records the event
    /// itself and then calls <see cref="RouteKeyEvent"/>.
    /// </summary>
    internal bool HandleKeyEvent(KeyEvent @event)
    {
        if (HardwareKeyboard.Instance.HandleKeyEvent(@event))
        {
            _highlightManager.UpdateModeForKeyEvent();
            return true;
        }

        return RouteKeyEvent(@event);
    }

    /// <summary>
    /// Routes a single regularized key event, as a <see cref="KeyMessage"/> without a raw event (the
    /// form Dart's key event manager dispatches a solitary synthesized event in).
    /// </summary>
#pragma warning disable CS0618
    internal bool RouteKeyEvent(KeyEvent @event) =>
        _highlightManager.HandleKeyMessage(new KeyMessage([@event], null));
#pragma warning restore CS0618

    /// <summary>
    /// flutter_test gives every test a new manager, whose primary focus is still null and which listens to the
    /// lifecycle only on the platforms that support it.
    /// </summary>
    internal void PrepareForTests()
    {
        if (_appLifecycleListener is not null)
        {
            _ = WidgetsBinding.Instance.RemoveObserver(_appLifecycleListener);
            _appLifecycleListener = null;
        }

        ListenToApplicationLifecycleChangesIfSupported();
        _suspendedNode = null;
        if (ReferenceEquals(PrimaryFocus, _rootScope))
        {
            PrimaryFocus = null;
        }
    }

    internal void ResetForTests()
    {
        PrimaryFocus = null;
        MarkedForFocus = null;
        _haveScheduledUpdate = false;
        _suspendedNode = null;
        _dirtyNodes.Clear();
        _pendingAutofocuses.Clear();
        foreach (FocusNode child in _rootScope.Children.ToArray())
        {
            _rootScope.RemoveChild(child);
        }

        _rootScope = new FocusScopeNode(debugLabel: "Root Focus Scope");
        _rootScope.UpdateManager(this);
        _highlightManager.ResetForTests();
        HardwareKeyboard.Instance.ClearState();
#pragma warning disable CS0618
        RawKeyboard.Instance.ClearKeysPressed();
        RawKeyboard.Instance.ClearListeners();
        KeyEventManager.Instance.ResetForTests();
#pragma warning restore CS0618
        _highlightManager.ReregisterKeyMessageHandler();
    }

    public override void Dispose()
    {
        // A queued focus-update microtask may outlive the owner that scheduled it. Dart's binding
        // keeps the manager for process lifetime; Plumix test/host roots replace managers, so make
        // that already-queued callback observe no pending work before the notifier is disposed.
        _haveScheduledUpdate = false;
        MarkedForFocus = null;
        _dirtyNodes.Clear();
        _pendingAutofocuses.Clear();

        if (_appLifecycleListener is not null)
        {
            _ = WidgetsBinding.Instance.RemoveObserver(_appLifecycleListener);
            _appLifecycleListener = null;
        }

        _highlightManager.Dispose();
        _rootScope.Dispose();
        base.Dispose();
    }

    // -- Diagnostics (Dart's DiagnosticableTreeMixin) -------------------------------------------------

    /// <summary>Dart parity source: <c>FocusManager.debugDescribeChildren</c>.</summary>
    public List<DiagnosticsNode> DebugDescribeChildren() => [_rootScope.ToDiagnosticsNode(name: "rootScope")];

    /// <summary>Dart parity source: <c>FocusManager.debugFillProperties</c>.</summary>
    public void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        properties.Add(new FlagProperty(
            "haveScheduledUpdate", value: _haveScheduledUpdate, ifTrue: "UPDATE SCHEDULED"));
        properties.Add(new DiagnosticsProperty<FocusNode>(
            "primaryFocus", PrimaryFocus, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<FocusNode>(
            "nextFocus", MarkedForFocus, defaultValue: DiagnosticsDefaults.NullValue));
        if (PrimaryFocus?.Context is Element element)
        {
            properties.Add(new DiagnosticsProperty<string>("primaryFocusCreator", element.DebugGetCreatorChain(20)));
        }
    }

    /// <summary>Dart's <c>DiagnosticableTreeMixin.toStringShort</c>.</summary>
    public string ToStringShort() => Diagnostics.DescribeIdentity(this);

    /// <summary>Dart's <c>DiagnosticableTreeMixin.toDiagnosticsNode</c>.</summary>
    public DiagnosticsNode ToDiagnosticsNode(string? name = null, DiagnosticsTreeStyle? style = null) =>
        new DiagnosticableTreeNode(name, this, style);

    /// <inheritdoc />
    public override string ToString() => ToString(DiagnosticLevel.Info);

    /// <summary>Dart's <c>DiagnosticableTreeMixin.toString({minLevel})</c>.</summary>
    public string ToString(DiagnosticLevel minLevel) => Constants.KDebugMode
        ? ToDiagnosticsNode(style: DiagnosticsTreeStyle.SingleLine).ToString(null, minLevel)
        : ToStringShort();

    /// <summary>Dart's <c>DiagnosticableTreeMixin.toStringShallow</c>.</summary>
    public string ToStringShallow(string joiner = ", ", DiagnosticLevel minLevel = DiagnosticLevel.Debug) =>
        FocusDiagnostics.ToStringShallow(this, joiner, minLevel);

    /// <summary>Dart's <c>DiagnosticableTreeMixin.toStringDeep</c>.</summary>
    public string ToStringDeep(
        string prefixLineOne = "",
        string? prefixOtherLines = null,
        DiagnosticLevel minLevel = DiagnosticLevel.Debug,
        int wrapWidth = 65) =>
        ToDiagnosticsNode().ToStringDeep(
            prefixLineOne: prefixLineOne,
            prefixOtherLines: prefixOtherLines,
            minLevel: minLevel,
            wrapWidth: wrapWidth);

    /// <summary>
    /// Returns a text representation of the current focus tree, along with the current attributes on
    /// each node; an empty string in release builds.
    /// </summary>
    /// <remarks>Dart's top-level <c>debugDescribeFocusTree</c>.</remarks>
    public static string DebugDescribeFocusTree() => Constants.KDebugMode ? Instance.ToStringDeep() : string.Empty;

    /// <summary>Prints <see cref="DebugDescribeFocusTree"/>; does nothing in release builds.</summary>
    /// <remarks>Dart's top-level <c>debugDumpFocusTree</c>.</remarks>
    public static void DebugDumpFocusTree()
    {
        if (Constants.KDebugMode)
        {
            Print.DebugPrint(DebugDescribeFocusTree());
        }
    }
}

/// <summary>The <c>DiagnosticableTreeMixin.toStringShallow</c> body shared by the focus classes.</summary>
internal static class FocusDiagnostics
{
    internal static string ToStringShallow(IDiagnosticableTree tree, string joiner, DiagnosticLevel minLevel)
    {
        if (!Constants.KDebugMode)
        {
            return tree.ToString() ?? string.Empty;
        }

        var builder = new DiagnosticPropertiesBuilder();
        tree.DebugFillProperties(builder);
        IEnumerable<DiagnosticsNode> properties = builder.Properties.Where(node => !node.IsFiltered(minLevel));
        return tree + joiner + string.Join(joiner, properties);
    }
}
