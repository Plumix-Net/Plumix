using System.Diagnostics;
using Plumix.Foundation;
using Plumix.UI;
using Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/lib/src/semantics/semantics.dart

namespace Plumix.Rendering;

/// <summary>
/// The node registry and the incremental dirty pipeline of <see cref="SemanticsOwner"/>.
/// </summary>
public partial class SemanticsOwner
{
    private readonly Dictionary<int, SemanticsNode> _nodes = [];
    private readonly List<SemanticsNode> _dirtyNodes = [];
    private readonly HashSet<SemanticsNode> _detachedNodes = [];
    private readonly Dictionary<object, SemanticsNode> _traversalParentNodes = [];
    private readonly Dictionary<object, List<SemanticsNode>> _traversalChildNodes = [];

    /// <summary>Creates a <see cref="SemanticsOwner"/> that manages zero or more nodes.</summary>
    /// <remarks>
    /// Flutter's <c>SemanticsOwner</c> constructor; <c>onSemanticsUpdate</c> is the settable
    /// <see cref="OnSemanticsUpdate"/>.
    /// </remarks>
    /// <param name="onSemanticsUpdate">Invoked with every batch of changed nodes, before the listeners.</param>
    public SemanticsOwner(Action<SemanticsUpdate> onSemanticsUpdate)
    {
        OnSemanticsUpdate = onSemanticsUpdate;
        DebugAssertions.Assert(FoundationDebug.DebugMaybeDispatchCreated("semantics", "SemanticsOwner", this));
    }

    /// <summary>Invoked with every batch of changed nodes, before listeners are notified.</summary>
    /// <remarks>Flutter's <c>SemanticsOwner.onSemanticsUpdate</c>.</remarks>
    public Action<SemanticsUpdate>? OnSemanticsUpdate { get; internal set; }

    /// <summary>The root of the semantics tree, which always carries id <c>0</c>.</summary>
    /// <remarks>Flutter's <c>SemanticsOwner.rootSemanticsNode</c>.</remarks>
    public SemanticsNode? RootNode => _nodes.GetValueOrDefault(0);

    /// <summary>The node with the given <paramref name="id"/>, or <c>null</c> when unknown.</summary>
    /// <remarks>Flutter's <c>SemanticsOwner.getSemanticsNode</c>.</remarks>
    public SemanticsNode? GetSemanticsNode(int id) => _nodes.GetValueOrDefault(id);

    internal IEnumerable<SemanticsNode> RegisteredNodes => _nodes.Values;

    internal bool ContainsNodeId(int id) => _nodes.ContainsKey(id);

    internal void RegisterNode(SemanticsNode node)
    {
        _nodes[node.Id] = node;
        _detachedNodes.Remove(node);
    }

    internal void UnregisterNode(SemanticsNode node)
    {
        DebugAssertions.Assert(_nodes.ContainsKey(node.Id));
        DebugAssertions.Assert(!_detachedNodes.Contains(node));
        if (_nodes.TryGetValue(node.Id, out SemanticsNode? registered) && ReferenceEquals(registered, node))
        {
            _nodes.Remove(node.Id);
        }

        _detachedNodes.Add(node);
    }

    internal bool DebugIsDetached(SemanticsNode node) => _detachedNodes.Contains(node);

    internal void AddDirtyNode(SemanticsNode node) => _dirtyNodes.Add(node);

    /// <summary>Whether <paramref name="node"/> is waiting in this owner's dirty list.</summary>
    /// <remarks>Dart's <c>owner._dirtyNodes.contains(node)</c>, read by the node's diagnostics.</remarks>
    internal bool IsDirtyNode(SemanticsNode node) => _dirtyNodes.Contains(node);

    internal SemanticsNode? GetTraversalParentNode(object identifier) =>
        _traversalParentNodes.GetValueOrDefault(identifier);

    internal IReadOnlyList<SemanticsNode>? GetTraversalChildNodes(object identifier) =>
        _traversalChildNodes.GetValueOrDefault(identifier);

    /// <summary>
    /// Dirties the hit-test parents of the nodes that were grafted onto <paramref name="node"/> under an
    /// identifier it no longer carries.
    /// </summary>
    private void MarkParentsOfFormerTraversalChildrenDirty(SemanticsNode node, List<SemanticsNode> visitedNodes)
    {
        if (PlatformDefaults.IsWeb)
        {
            return;
        }

        foreach ((object identifier, SemanticsNode oldNode) in _traversalParentNodes)
        {
            if (!ReferenceEquals(oldNode, node)
                || identifier.Equals(node.TraversalParentIdentifier)
                || GetTraversalChildNodes(identifier) is not { } childNodes)
            {
                continue;
            }

            foreach (SemanticsNode childNode in childNodes)
            {
                if (childNode.Parent is { } parent && !visitedNodes.Contains(parent))
                {
                    parent.MarkDirty();
                }
            }
        }
    }

    /// <summary>
    /// Dirties the nodes grafted onto <paramref name="node"/> so they recompute their traversal transform.
    /// When it was newly registered, their hit-test parents and unmerged descendants are dirtied too, so
    /// nodes skipped until now are included in the update.
    /// </summary>
    private void MarkTraversalChildrenDirty(
        SemanticsNode node,
        bool newlyRegistered,
        List<SemanticsNode> visitedNodes)
    {
        if (GetTraversalChildNodes(node.TraversalParentIdentifier!) is not { } childNodes)
        {
            return;
        }

        foreach (SemanticsNode childNode in childNodes)
        {
            if (!childNode.Attached)
            {
                continue;
            }

            if (!visitedNodes.Contains(childNode))
            {
                childNode.MarkDirty();
            }

            if (!newlyRegistered)
            {
                continue;
            }

            if (childNode.Parent is { } parent && !visitedNodes.Contains(parent))
            {
                parent.MarkDirty();
            }

            childNode.VisitDescendants(descendant =>
            {
                if (!descendant.IsMergedIntoParent && !visitedNodes.Contains(descendant))
                {
                    descendant.MarkDirty();
                }

                return true;
            });
        }
    }

    /// <summary>Drops every traversal registration <paramref name="node"/> takes part in.</summary>
    internal void ForgetTraversalRegistrations(SemanticsNode node)
    {
        foreach (object identifier in _traversalParentNodes
                     .Where(entry => ReferenceEquals(entry.Value, node))
                     .Select(static entry => entry.Key)
                     .ToArray())
        {
            _traversalParentNodes.Remove(identifier);
        }

        foreach ((object identifier, List<SemanticsNode> children) in _traversalChildNodes.ToArray())
        {
            children.RemoveAll(child => ReferenceEquals(child, node));
            if (children.Count == 0)
            {
                _traversalChildNodes.Remove(identifier);
            }
        }
    }

    /// <summary>
    /// Sends every node that changed since the last call to <see cref="OnSemanticsUpdate"/>, then
    /// notifies listeners.
    /// </summary>
    /// <remarks>
    /// Flutter's <c>SemanticsOwner.sendSemanticsUpdate</c>. Calling it with nothing dirty is legal
    /// and produces no update at all.
    /// </remarks>
    public void SendSemanticsUpdate()
    {
        DebugVerifyNoInvisibleNodes();
        if (_dirtyNodes.Count == 0)
        {
            return;
        }

        var customSemanticsActionIds = new HashSet<int>();
        var visitedNodes = new List<SemanticsNode>();
        while (_dirtyNodes.Count > 0)
        {
            List<SemanticsNode> localDirtyNodes =
                [.. _dirtyNodes.Where(node => !_detachedNodes.Contains(node))];
            _dirtyNodes.Clear();
            _detachedNodes.Clear();
            localDirtyNodes.Sort(static (a, b) => a.Depth - b.Depth);
            visitedNodes.AddRange(localDirtyNodes);
            foreach (SemanticsNode node in localDirtyNodes)
            {
                DebugAssertions.Assert(node.IsDirty);
                DebugAssertions.Assert(node.Parent is null
                             || !node.Parent.IsPartOfNodeMerging
                             || node.IsMergedIntoParent);
                if (node.IsPartOfNodeMerging)
                {
                    DebugAssertions.Assert(node.MergeAllDescendantsIntoThisNode || node.Parent is not null);
                    if (node.Parent is { } parent && parent.IsPartOfNodeMerging)
                    {
                        // One level per iteration, until the walk reaches the merge root.
                        parent.MarkDirty();
                        node.ClearDirty();
                    }
                }

                bool hadSameTraversalParent = node.IsTraversalParent
                                              && ReferenceEquals(
                                                  GetTraversalParentNode(node.TraversalParentIdentifier!),
                                                  node);
                MarkParentsOfFormerTraversalChildrenDirty(node, visitedNodes);
                ForgetTraversalRegistrations(node);
                if (node.IsTraversalParent)
                {
                    DebugAssertTraversalParentIsUnique(node);
                    _traversalParentNodes[node.TraversalParentIdentifier!] = node;
                }
                else if (node.IsTraversalChild)
                {
                    if (!_traversalChildNodes.TryGetValue(
                            node.TraversalChildIdentifier!,
                            out List<SemanticsNode>? siblings))
                    {
                        siblings = [];
                        _traversalChildNodes[node.TraversalChildIdentifier!] = siblings;
                    }

                    siblings.Add(node);
                }

                if (!PlatformDefaults.IsWeb
                    && node.IsTraversalChild
                    && GetTraversalParentNode(node.TraversalChildIdentifier!) is { } traversalParent
                    && !visitedNodes.Contains(traversalParent))
                {
                    // The graft parent has to re-serialize its traversal children with this one in.
                    traversalParent.MarkDirty();
                }

                if (!PlatformDefaults.IsWeb && node.IsTraversalParent)
                {
                    MarkTraversalChildrenDirty(node, newlyRegistered: !hadSameTraversalParent, visitedNodes);
                }
            }
        }

        visitedNodes.Sort(static (a, b) => a.Depth - b.Depth);
        SemanticsUpdateBuilder builder = SemanticsBinding.Instance.CreateSemanticsUpdateBuilder();
        foreach (SemanticsNode node in visitedNodes)
        {
            DebugAssertions.Assert(node.Parent?.IsDirty != true);
            if (!node.IsDirty || !node.Attached)
            {
                continue;
            }

            if (node.IsSkippedInHitTestTree())
            {
                // Dropped from the tree because of a missing traversal parent: serialized, it would be an
                // orphan in the update.
                node.ClearDirty();
                if (node.IsTraversalParent)
                {
                    _traversalParentNodes.Remove(node.TraversalParentIdentifier!);
                }
            }
            else
            {
                node.AddToUpdate(builder, customSemanticsActionIds);
            }
        }

        _dirtyNodes.Clear();
        foreach (int actionId in customSemanticsActionIds.Order())
        {
            if (CustomSemanticsAction.GetAction(actionId) is not { } action)
            {
                continue;
            }

            builder.UpdateCustomAction(
                actionId,
                action.Label,
                action.Hint,
                action.Action is { } overridden ? (int)overridden : -1);
        }

        OnSemanticsUpdate?.Invoke(builder.Build());
        NotifyListeners();
    }

    public override void Dispose()
    {
        DebugAssertions.Assert(FoundationDebug.DebugMaybeDispatchDisposed(this));
        _dirtyNodes.Clear();
        _nodes.Clear();
        _detachedNodes.Clear();
        _traversalChildNodes.Clear();
        _traversalParentNodes.Clear();
        base.Dispose();
    }

    [Conditional("DEBUG")]
    private void DebugAssertTraversalParentIsUnique(SemanticsNode node)
    {
        bool isUnique = !_traversalParentNodes.TryGetValue(
                            node.TraversalParentIdentifier!,
                            out SemanticsNode? existing)
                        || ReferenceEquals(existing, node);
        DebugAssertions.Assert(
            isUnique,
            "The traversalParentIdentifier must be unique. No two semantics nodes can share the "
            + "same traversalParentIdentifier.");
    }

    /// <remarks>
    /// Flutter's debug block at the top of <c>sendSemanticsUpdate</c>: an invisible node must never
    /// reach the platform, except a childless root and anything under a merging ancestor.
    /// </remarks>
    [Conditional("DEBUG")]
    private void DebugVerifyNoInvisibleNodes()
    {
        if (RootNode is not { } root)
        {
            return;
        }

        var invisibleNodes = new List<SemanticsNode>();
        if (root.Children.Count > 0 && IsRectEmpty(root.Rect))
        {
            invisibleNodes.Add(root);
        }
        else if (!root.MergeAllDescendantsIntoThisNode)
        {
            FindInvisibleNodes(root, invisibleNodes);
        }

        if (invisibleNodes.Count == 0)
        {
            return;
        }

        throw new FlutterError([
            new ErrorSummary("Invisible SemanticsNodes should not be added to the tree."),
            new ErrorDescription("The following invisible SemanticsNodes were added to the tree:"),
            .. invisibleNodes.SelectMany(NodeToMessage),
            new ErrorHint(
                "An invisible SemanticsNode is one whose rect is not on screen hence not reachable for users, "
                + "and its semantic information is not merged into a visible parent."),
            new ErrorHint(
                "An invisible SemanticsNode makes the accessibility experience confusing, "
                + "as it does not provide any visual indication when the user selects it "
                + "via accessibility technologies."),
            new ErrorHint(
                "Consider removing the above invisible SemanticsNodes if they were added by your "
                + "RenderObject.assembleSemanticsNode implementation, or filing a bug on GitHub:\n"
                + "  https://github.com/flutter/flutter/issues/new?template=02_bug.yml"),
        ]);
    }

    private static IReadOnlyList<DiagnosticsNode> NodeToMessage(SemanticsNode invisibleNode) =>
    [
        invisibleNode.ToDiagnosticsNode(style: DiagnosticsTreeStyle.ErrorProperty),
        invisibleNode.Parent?.ToDiagnosticsNode(
            name: "which was added as a child of",
            style: DiagnosticsTreeStyle.ErrorProperty)
        ?? new ErrorDescription("which was added as the root SemanticsNode"),
    ];

    private static bool IsRectEmpty(Rect rect) => rect.Width <= 0.0 || rect.Height <= 0.0;

    private static void FindInvisibleNodes(SemanticsNode node, List<SemanticsNode> invisibleNodes)
    {
        foreach (SemanticsNode child in node.Children)
        {
            if (IsRectEmpty(child.Rect))
            {
                invisibleNodes.Add(child);
            }
            else if (!child.MergeAllDescendantsIntoThisNode)
            {
                FindInvisibleNodes(child, invisibleNodes);
            }
        }
    }
}
