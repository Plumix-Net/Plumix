using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/accessibility_inspector.dart

namespace Plumix.Widgets;

/// <summary>The keys of the maps that the <see cref="AccessibilityInspector"/> extensions return.</summary>
public static class AccessibilityInspectorKeys
{
    /// <summary>The semantics nodes, by id.</summary>
    public const string Data = "data";

    /// <summary>Why the request could not be answered.</summary>
    public const string Error = "error";

    /// <summary>The list of accessibility issues.</summary>
    public const string Issues = "issues";

    /// <summary>The id of the node an issue is about.</summary>
    public const string NodeId = "nodeId";

    /// <summary>The name of the evaluation that found an issue.</summary>
    public const string Rule = "rule";

    /// <summary>The description of an issue.</summary>
    public const string Description = "description";
}

/// <summary>Serves the semantics tree and its accessibility issues to developer tools.</summary>
public sealed class AccessibilityInspector
{
    private SemanticsHandle? _semanticsHandle;

    private AccessibilityInspector()
    {
    }

    public static AccessibilityInspector Instance { get; } = new();

    /// <summary>Registers every extension of <see cref="AccessibilityServiceExtensions"/>.</summary>
    public void InitServiceExtensions(RegisterServiceExtensionCallback registerServiceExtension)
    {
        ArgumentNullException.ThrowIfNull(registerServiceExtension);
        registerServiceExtension(
            AccessibilityServiceExtensions.GetSemanticsTree.ExtensionName(),
            _ => Task.FromResult(GetSemanticsTree()));
        registerServiceExtension(
            AccessibilityServiceExtensions.GetIssuesAndSemanticsTree.ExtensionName(),
            _ => GetIssuesAndSemanticsTree());
        registerServiceExtension(
            AccessibilityServiceExtensions.EnableSemantics.ExtensionName(),
            _ =>
            {
                _semanticsHandle ??= SemanticsBinding.Instance.EnsureSemantics();
                return Task.FromResult(new Dictionary<string, object?>());
            });
        registerServiceExtension(
            AccessibilityServiceExtensions.DisposeSemantics.ExtensionName(),
            _ =>
            {
                ResetAllState();
                return Task.FromResult(new Dictionary<string, object?>());
            });
    }

    /// <summary>Releases the semantics handle that the enableSemantics extension acquired.</summary>
    internal void ResetAllState()
    {
        _semanticsHandle?.Dispose();
        _semanticsHandle = null;
    }

    private static Dictionary<string, object?> GetSemanticsTree()
    {
        SemanticsNode? root = GetRoot(out string? error);
        return root is null
            ? new Dictionary<string, object?> { [AccessibilityInspectorKeys.Error] = error }
            : new Dictionary<string, object?> { [AccessibilityInspectorKeys.Data] = BuildSemanticsNodes(root) };
    }

    private static async Task<Dictionary<string, object?>> GetIssuesAndSemanticsTree()
    {
        SemanticsNode? root = GetRoot(out string? error);
        if (root is null)
        {
            return new Dictionary<string, object?> { [AccessibilityInspectorKeys.Error] = error };
        }

        SemanticsOwner? semanticsOwner = root.Owner;
        double minimumDimension =
            PlatformDefaults.TargetPlatform is TargetPlatform.IOS or TargetPlatform.MacOS ? 44.0 : 48.0;
        AccessibilityEvaluation[] evaluations =
        [
            new MinimumTapTargetEvaluation(new Size(minimumDimension, minimumDimension)),
            new LabeledTapTargetEvaluation(),
            new UnlabeledLeafNodeEvaluation(),
        ];
        var issues = new List<Dictionary<string, object?>>();
        foreach (AccessibilityEvaluation evaluation in evaluations)
        {
            EvaluationResult result = await evaluation.Evaluate(WidgetsBinding.Instance);
            issues.AddRange(result.Violations
                .Where(violation => ReferenceEquals(violation.Node.Owner, semanticsOwner))
                .Select(violation => new Dictionary<string, object?>
                {
                    [AccessibilityInspectorKeys.NodeId] = violation.Node.Id,
                    [AccessibilityInspectorKeys.Rule] = evaluation.Type.DartName(),
                    [AccessibilityInspectorKeys.Description] = violation.Reason,
                }));
        }

        return new Dictionary<string, object?>
        {
            [AccessibilityInspectorKeys.Data] = BuildSemanticsNodes(root),
            [AccessibilityInspectorKeys.Issues] = issues,
        };
    }

    // Developer tools inspect one view, so this is the root of the first view that has a semantics owner.
    private static SemanticsNode? GetRoot(out string? error)
    {
        error = null;
        if (!SemanticsBinding.Instance.SemanticsEnabled)
        {
            error = "Semantics not enabled.";
            return null;
        }

        SemanticsOwner? semanticsOwner = RendererBinding.Instance.RenderViews
            .Select(static view => view.Owner?.SemanticsOwner)
            .FirstOrDefault(static owner => owner is not null);
        if (semanticsOwner is null)
        {
            error = "No PipelineOwner with SemanticsOwner found";
            return null;
        }

        if (semanticsOwner.RootNode is null)
        {
            SchedulerBinding.Instance.EnsureVisualUpdate();
            error = "rootSemanticsNode is null, needs a frame.";
        }

        return semanticsOwner.RootNode;
    }

    private static Dictionary<string, object?> BuildSemanticsNodes(SemanticsNode root)
    {
        var nodes = new Dictionary<string, object?>();
        var visited = new HashSet<int>();
        var pending = new Stack<SemanticsNode>([root]);
        while (pending.TryPop(out SemanticsNode? node))
        {
            if (!visited.Add(node.Id))
            {
                continue;
            }

            nodes[node.Id.ToString(System.Globalization.CultureInfo.InvariantCulture)] = node.ToJson();
            foreach (SemanticsNode child in node.DebugListChildrenInOrder(DebugSemanticsDumpOrder.TraversalOrder)
                         .Concat(node.DebugListChildrenInOrder(DebugSemanticsDumpOrder.InverseHitTest)))
            {
                if (!visited.Contains(child.Id))
                {
                    pending.Push(child);
                }
            }
        }

        return nodes;
    }
}
