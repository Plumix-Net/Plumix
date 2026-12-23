using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

// C#-only test infrastructure: the tree matcher from widgets/semantics_tester.dart.
// Carries the properties exercised by the scroll and slider suites; geometry/id ignore options
// are explicit at each call site, as in Flutter's hasSemantics.

namespace Plumix.Tests;

internal sealed class TestSemantics(
    int? id = null,
    SemanticsFlags flags = SemanticsFlags.None,
    SemanticsActions actions = SemanticsActions.None,
    string label = "",
    string value = "",
    string increasedValue = "",
    string decreasedValue = "",
    string hint = "",
    string tooltip = "",
    TextDirection? textDirection = null,
    Rect? rect = null,
    Matrix4? transform = null,
    TextSelection? textSelection = null,
    int? scrollIndex = null,
    int? scrollChildren = null,
    int? headingLevel = null,
    SemanticsRole role = SemanticsRole.None,
    SemanticsValidationResult validationResult = SemanticsValidationResult.None,
    SemanticsInputType inputType = SemanticsInputType.None,
    int? maxValueLength = null,
    int? currentValueLength = null,
    Uri? linkUrl = null,
    IReadOnlyList<TestSemantics>? children = null,
    IReadOnlyCollection<SemanticsTag>? tags = null,
    SemanticsHintOverrides? hintOverrides = null,
    string identifier = "",
    object? traversalParentIdentifier = null,
    object? traversalChildIdentifier = null,
    Locale? locale = null)
{
    /// <summary>The tags upstream tests write down; as in Dart, <see cref="Match"/> does not compare them.</summary>
    public IReadOnlyCollection<SemanticsTag> Tags { get; } = tags ?? [];

    public static readonly Rect FullScreen = Rect.FromLTWH(0, 0, 800, 600);

    public static TestSemantics Root(
        IReadOnlyList<TestSemantics>? children = null,
        SemanticsFlags flags = SemanticsFlags.None,
        SemanticsActions actions = SemanticsActions.None,
        string label = "",
        TextDirection? textDirection = null) => new(
        id: 0,
        flags: flags,
        actions: actions,
        label: label,
        textDirection: textDirection,
        rect: Rect.FromLTWH(0, 0, 2400, 1800),
        children: children);

    public static TestSemantics RootChild(
        IReadOnlyList<TestSemantics>? children = null,
        int? id = null,
        SemanticsFlags flags = SemanticsFlags.None,
        SemanticsActions actions = SemanticsActions.None,
        string label = "",
        string value = "",
        string hint = "",
        TextDirection? textDirection = null,
        Rect? rect = null,
        Matrix4? transform = null,
        TextSelection? textSelection = null,
        SemanticsInputType inputType = SemanticsInputType.None,
        int? maxValueLength = null,
        int? currentValueLength = null,
        IReadOnlyCollection<SemanticsTag>? tags = null,
        string tooltip = "",
        string increasedValue = "",
        string decreasedValue = "",
        int? scrollIndex = null,
        int? scrollChildren = null,
        int? headingLevel = null,
        SemanticsRole role = SemanticsRole.None,
        SemanticsValidationResult validationResult = SemanticsValidationResult.None,
        Uri? linkUrl = null,
        string identifier = "",
        object? traversalParentIdentifier = null,
        object? traversalChildIdentifier = null,
        Locale? locale = null)
    {
        Matrix4 scale = Matrix4.Diagonal3Values(3, 3, 1);
        return new TestSemantics(
            id: id,
            flags: flags,
            actions: actions,
            label: label,
            value: value,
            increasedValue: increasedValue,
            decreasedValue: decreasedValue,
            hint: hint,
            tooltip: tooltip,
            textDirection: textDirection,
            rect: rect,
            transform: transform is null ? scale : scale.Multiplied(transform),
            textSelection: textSelection,
            scrollIndex: scrollIndex,
            scrollChildren: scrollChildren,
            headingLevel: headingLevel,
            role: role,
            validationResult: validationResult,
            inputType: inputType,
            maxValueLength: maxValueLength,
            currentValueLength: currentValueLength,
            linkUrl: linkUrl,
            children: children,
            tags: tags,
            identifier: identifier,
            traversalParentIdentifier: traversalParentIdentifier,
            traversalChildIdentifier: traversalChildIdentifier,
            locale: locale);
    }

    internal string? Match(
        SemanticsNode node,
        string path,
        bool ignoreRect,
        bool ignoreTransform,
        bool ignoreId,
        DebugSemanticsDumpOrder childOrder,
        bool ignoreTraversalIdentifier = true)
    {
        SemanticsData data = node.GetSemanticsData();
        string? Compare<T>(string name, T expected, T actual) => EqualityComparer<T>.Default.Equals(expected, actual)
            ? null
            : $"Node #{node.Id} at {path}: {name}: expected {expected}, found {actual}";

        string? failure = ignoreId ? null : Compare("id", id, (int?)node.Id);
        failure ??= Compare("flags", flags, data.Flags);
        failure ??= Compare("actions", actions, data.Actions);
        failure ??= Compare("label", label, data.Label);
        failure ??= Compare("value", value, data.Value);
        failure ??= Compare("increasedValue", increasedValue, data.IncreasedValue);
        failure ??= Compare("decreasedValue", decreasedValue, data.DecreasedValue);
        failure ??= Compare("hint", hint, data.Hint);
        failure ??= Compare("tooltip", tooltip, data.Tooltip);
        if (textDirection is not null)
        {
            failure ??= Compare("textDirection", textDirection, data.TextDirection);
        }

        if ((data.Label.Length > 0 || data.Value.Length > 0 || data.Hint.Length > 0
             || data.IncreasedValue.Length > 0 || data.DecreasedValue.Length > 0)
            && data.TextDirection is null)
        {
            failure ??= $"Node #{node.Id} at {path}: text with no textDirection";
        }

        if (!ignoreRect)
        {
            failure ??= Compare("rect", rect, (Rect?)node.Rect);
        }

        if (!ignoreTransform)
        {
            failure ??= Compare("transform", transform, node.Transform);
        }

        failure ??= Compare("selection base", textSelection?.BaseOffset, data.TextSelection?.BaseOffset);
        failure ??= Compare("selection extent", textSelection?.ExtentOffset, data.TextSelection?.ExtentOffset);
        if (scrollIndex is not null)
        {
            failure ??= Compare("scrollIndex", scrollIndex, data.ScrollIndex);
        }

        if (scrollChildren is not null)
        {
            failure ??= Compare("scrollChildren", scrollChildren, data.ScrollChildCount);
        }

        if (headingLevel is not null)
        {
            failure ??= Compare("headingLevel", headingLevel, (int?)data.HeadingLevel);
        }

        failure ??= Compare("role", role, data.Role);
        failure ??= Compare("validationResult", validationResult, data.ValidationResult);
        failure ??= Compare("inputType", inputType, data.InputType);
        if (hintOverrides is not null)
        {
            failure ??= new SemanticsMatcher { HintOverrides = hintOverrides }.DescribeData(data);
        }

        failure ??= Compare("linkUrl", linkUrl?.ToString(), data.LinkUrl?.ToString());
        failure ??= Compare("maxValueLength", maxValueLength, data.MaxValueLength);
        if (!ignoreTraversalIdentifier)
        {
            failure ??= Compare(
                "traversalChildIdentifier", traversalChildIdentifier, data.TraversalChildIdentifier);
            failure ??= Compare(
                "traversalParentIdentifier", traversalParentIdentifier, data.TraversalParentIdentifier);
        }

        if (locale is not null)
        {
            failure ??= Compare("locale", locale, data.Locale);
        }

        failure ??= Compare("currentValueLength", currentValueLength, data.CurrentValueLength);
        IReadOnlyList<TestSemantics> expectedChildren = children ?? [];
        IReadOnlyList<SemanticsNode> actualChildren = node.MergeAllDescendantsIntoThisNode
            ? []
            : node.DebugListChildrenInOrder(childOrder);
        failure ??= Compare("child count", expectedChildren.Count, actualChildren.Count);
        if (failure is not null)
        {
            return failure;
        }

        for (int i = 0; i < expectedChildren.Count; i++)
        {
            failure = expectedChildren[i].Match(
                actualChildren[i], $"{path}/{i}", ignoreRect, ignoreTransform, ignoreId, childOrder,
                ignoreTraversalIdentifier);
            if (failure is not null)
            {
                return failure;
            }
        }

        return null;
    }
}
