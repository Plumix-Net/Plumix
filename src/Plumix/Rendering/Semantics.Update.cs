using System.Diagnostics;
using Plumix.Foundation;
using Plumix.UI;

// Dart parity source: flutter/packages/flutter/lib/src/semantics/semantics.dart

namespace Plumix.Rendering;

/// <summary>One node of a <see cref="SemanticsUpdate"/>, as handed to the platform.</summary>
/// <param name="Node">The live node this entry was serialized from.</param>
/// <param name="Id">The node's stable accessibility id.</param>
/// <param name="Transform">
/// The transform assistive technologies sort with: <see cref="SemanticsNode.TraversalTransform"/>,
/// which differs from <paramref name="HitTestTransform"/> only for a grafted node.
/// </param>
/// <param name="HitTestTransform">The node's own paint-tree transform.</param>
/// <param name="TraversalParentId">The id this node is traversed under, or <c>-1</c>.</param>
/// <param name="ChildrenInTraversalOrder">Child ids in reading order, after grafting.</param>
/// <param name="ChildrenInHitTestOrder">Child ids in inverse paint order, orphans dropped.</param>
/// <param name="AdditionalActions">Ids of the custom actions this node handles, ascending.</param>
/// <param name="Data">
/// The node's flattened annotations, with every merged descendant folded in.
/// </param>
/// <remarks>
/// Flutter passes these as the ~40 named arguments of `SemanticsUpdateBuilder.updateNode`, which
/// spell out the fields of <paramref name="Data"/> one by one because the update crosses into the
/// engine. Plumix's consumers are in-process, so the record carries the
/// <see cref="SemanticsData"/> itself plus what only the drain loop can compute: the id, the two
/// transforms, the traversal parent and both child-id lists.
/// </remarks>
public sealed record SemanticsNodeUpdate(
    SemanticsNode Node,
    int Id,
    Matrix4? Transform,
    Matrix4? HitTestTransform,
    int TraversalParentId,
    IReadOnlyList<int> ChildrenInTraversalOrder,
    IReadOnlyList<int> ChildrenInHitTestOrder,
    IReadOnlyList<int> AdditionalActions,
    SemanticsData Data);

/// <summary>A custom action referenced by at least one node in a <see cref="SemanticsUpdate"/>.</summary>
/// <remarks>Flutter's <c>SemanticsUpdateBuilder.updateCustomAction</c> arguments.</remarks>
public sealed record CustomSemanticsActionUpdate(int Id, string? Label, string? Hint, int OverrideId);

/// <summary>The set of semantics nodes that changed since the last flush.</summary>
/// <remarks>
/// Flutter's <c>SemanticsUpdate</c> (an opaque `dart:ui` object). Only nodes that were actually
/// dirty are present: a node merged into an ancestor, or detached before the update was built, is
/// omitted.
/// </remarks>
public class SemanticsUpdate
{
    internal SemanticsUpdate(
        IReadOnlyList<SemanticsNodeUpdate> nodes,
        IReadOnlyList<CustomSemanticsActionUpdate> customActions)
    {
        Nodes = nodes;
        CustomActions = customActions;
    }

    /// <summary>The updated nodes, shallowest first.</summary>
    public IReadOnlyList<SemanticsNodeUpdate> Nodes { get; }

    /// <summary>The custom actions the updated nodes reference.</summary>
    public IReadOnlyList<CustomSemanticsActionUpdate> CustomActions { get; }
}

/// <summary>Accumulates the nodes and custom actions of one <see cref="SemanticsUpdate"/>.</summary>
/// <remarks>Flutter's <c>SemanticsUpdateBuilder</c>.</remarks>
public class SemanticsUpdateBuilder
{
    private readonly List<SemanticsNodeUpdate> _nodes = [];
    private readonly List<CustomSemanticsActionUpdate> _customActions = [];
    private readonly HashSet<int> _seenNodeIds = [];

    /// <remarks>Flutter's <c>SemanticsUpdateBuilder.updateNode</c>.</remarks>
    public void UpdateNode(SemanticsNodeUpdate node)
    {
        ArgumentNullException.ThrowIfNull(node);
        bool isFirstUpdateForNode = _seenNodeIds.Add(node.Id);
        DebugAssertions.Assert(isFirstUpdateForNode, $"Node {node.Id} was added to one semantics update twice.");
        _nodes.Add(node);
    }

    /// <remarks>Flutter's <c>SemanticsUpdateBuilder.updateCustomAction</c>.</remarks>
    public void UpdateCustomAction(int id, string? label, string? hint, int overrideId) =>
        _customActions.Add(new CustomSemanticsActionUpdate(id, label, hint, overrideId));

    /// <remarks>Flutter's <c>SemanticsUpdateBuilder.build</c>.</remarks>
    public SemanticsUpdate Build() => new(_nodes, _customActions);
}

public partial class SemanticsNode
{
    /// <summary>Sends a <see cref="SemanticsEvent"/> associated with this node; nothing if it is detached.</summary>
    /// <remarks>
    /// Semantics events should be sent to inform interested parties (like the accessibility system of the
    /// operating system) about changes to the UI.
    /// </remarks>
    public void SendEvent(SemanticsEvent semanticsEvent)
    {
        ArgumentNullException.ThrowIfNull(semanticsEvent);
        if (Attached)
        {
            _ = SendAsync(semanticsEvent with { NodeId = Id });
        }
    }

    private async Task SendAsync(SemanticsEvent semanticsEvent)
    {
        try
        {
            await SemanticsService.SendNodeEvent(semanticsEvent);
        }
        catch (Exception error)
        {
            FlutterError.ReportError(new FlutterErrorDetails(
                exception: error,
                stack: error.StackTrace,
                library: "semantics library",
                context: new ErrorDescription("while sending accessibility event"),
                informationCollector: () =>
                [
                    new DiagnosticsProperty<SemanticsEvent>("event", semanticsEvent),
                    new DiagnosticsProperty<SemanticsNode>("node", this),
                ]));
        }
    }

    private static readonly IReadOnlyList<int> EmptyChildList = [];

    /// <summary>Serializes this node into <paramref name="builder"/> and clears its dirty flag.</summary>
    /// <remarks>Flutter's private <c>SemanticsNode._addToUpdate</c>.</remarks>
    internal void AddToUpdate(SemanticsUpdateBuilder builder, HashSet<int> customSemanticsActionIdsUpdate)
    {
        DebugAssertions.Assert(_dirty);
        SemanticsData data = GetSemanticsData();
        DebugSemanticsRoleChecks.CheckSemanticsData(this);

        IReadOnlyList<int> childrenInTraversalOrder;
        IReadOnlyList<int> childrenInHitTestOrder;
        if (_children.Count == 0 || MergeAllDescendantsIntoThisNode)
        {
            // A childless traversal parent still reports the nodes grafted onto it.
            childrenInTraversalOrder = !PlatformDefaults.IsWeb
                                       && IsTraversalParent
                                       && _owner?.GetTraversalChildNodes(_traversalParentIdentifier!) is
                                           { } traversalChildren
                ? [.. traversalChildren.Select(static child => child.Attached ? child.Id : 0)]
                : EmptyChildList;
            childrenInHitTestOrder = EmptyChildList;
        }
        else
        {
            childrenInTraversalOrder = [.. ChildrenInTraversalOrder.Select(static child => child.Id)];
            childrenInHitTestOrder = [.. ChildrenInHitTestOrder.Reverse().Select(static child => child.Id)];
        }

        // Dart reads the ids off the flattened data, so a merge root also reports the custom actions
        // and the hint overrides of every descendant it absorbed.
        IReadOnlyList<int> additionalActions = data.CustomSemanticsActionIds ?? [];
        customSemanticsActionIdsUpdate.UnionWith(additionalActions);

        int traversalParentId = -1;
        if (_traversalChildIdentifier is { } identifier
            && _owner?.GetTraversalParentNode(identifier) is { } traversalParentNode)
        {
            traversalParentId = traversalParentNode.Id;
        }

        ResolveTraversalParent();

        builder.UpdateNode(new SemanticsNodeUpdate(
            this,
            Id,
            TraversalTransform,
            Transform,
            traversalParentId,
            childrenInTraversalOrder,
            childrenInHitTestOrder,
            additionalActions,
            data));
        _dirty = false;
    }
}
