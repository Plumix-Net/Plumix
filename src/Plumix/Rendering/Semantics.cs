using System.Diagnostics;
using System.Text;
using Plumix.Foundation;
using Plumix.UI;
using Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/lib/src/semantics/semantics.dart

namespace Plumix.Rendering;

public abstract record SemanticsSortKey(string? Name) : IComparable<SemanticsSortKey>, IDiagnosticable
{
    /// <summary>
    /// Compares the names first (keys without a name come before those with one), then defers to
    /// <see cref="DoCompare"/>. Only keys of the same type can be compared.
    /// </summary>
    public int CompareTo(SemanticsSortKey? other)
    {
        if (other is null)
        {
            return -1;
        }

        DebugAssertions.Assert(
            GetType() == other.GetType(),
            "Semantics sort keys can only be compared to other sort keys of the same type.");

        // Defer to the subclass implementation for ordering only if the names are identical (or both null).
        if (Name == other.Name)
        {
            return DoCompare(other);
        }

        // Keys that don't have a name are sorted together and come before those with a name.
        return Math.Sign(string.CompareOrdinal(Name, other.Name));
    }

    /// <summary>
    /// The implementation of the subclass's ordering: called when the names are the same.
    /// </summary>
    protected abstract int DoCompare(SemanticsSortKey other);

    /// <summary>
    /// Dart's <c>Diagnosticable.toString</c> for a sort key: the identity, then the properties that
    /// differ from their defaults, e.g. <c>OrdinalSortKey#19df5(order: 1.0)</c>.
    /// </summary>
    /// <remarks>
    /// Dart's <c>SemanticsSortKey</c> mixes in <c>Diagnosticable</c>; a C# record cannot derive from
    /// it, so the one string the diagnostics read is spelled out here.
    /// </remarks>
    public sealed override string ToString()
    {
        List<string> properties = [];
        DebugDescribeProperties(properties);
        string identity = Diagnostics.DescribeIdentity(this);
        return properties.Count == 0 ? identity : $"{identity}({string.Join(", ", properties)})";
    }

    /// <summary>Adds this key's non-default properties, as Dart's <c>debugFillProperties</c> does.</summary>
    /// <remarks>Flutter's <c>SemanticsSortKey.debugFillProperties</c>: <c>name</c>, default <c>null</c>.</remarks>
    protected virtual void DebugDescribeProperties(List<string> properties)
    {
        if (Name is not null)
        {
            properties.Add($"name: {Name}");
        }
    }

    public virtual void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        properties.Add(new StringProperty("name", Name, defaultValue: DiagnosticsDefaults.NullValue));
    }
}

public record OrdinalSortKey : SemanticsSortKey
{
    /// <summary>Creates a sort key that sorts by <paramref name="order"/> within its <paramref name="name"/>.</summary>
    public OrdinalSortKey(double order, string? name = null) : base(name)
    {
        DebugAssertions.Assert(order > double.NegativeInfinity);
        DebugAssertions.Assert(order < double.PositiveInfinity);
        Order = order;
    }

    /// <summary>
    /// Determines the placement of this key in a sequence of keys that defines the order in which this node is
    /// traversed by the platform's accessibility services.
    /// </summary>
    public double Order { get; }

    protected override int DoCompare(SemanticsSortKey other) => Order.CompareTo(((OrdinalSortKey)other).Order);

    /// <inheritdoc />
    /// <remarks>Flutter's <c>OrdinalSortKey.debugFillProperties</c>: <c>order</c>, default <c>null</c>.</remarks>
    protected override void DebugDescribeProperties(List<string> properties)
    {
        base.DebugDescribeProperties(properties);
        properties.Add($"order: {FoundationDebug.DebugFormatDouble(Order)}");
    }

    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new DoubleProperty("order", Order, defaultValue: DiagnosticsDefaults.NullValue));
    }
}

/// <summary>
/// How a semantics node participates in the platform's accessibility hit testing.
/// </summary>
public enum SemanticsHitTestBehavior
{
    /// <summary>Defer to the platform's default hit-test behavior inference.</summary>
    Defer,

    /// <summary>Consume pointer events within the node's bounds, blocking nodes behind it.</summary>
    Opaque,

    /// <summary>Let pointer events pass through to the elements behind the node.</summary>
    Transparent,
}

public enum SemanticsInputType
{
    None,
    Text,
    Url,
    Phone,
    Search,
    Email,
}

[Flags]
public enum SemanticsFlags : long
{
    None = 0,
    IsButton = 1 << 0,
    IsEnabled = 1 << 1,
    IsSelected = 1 << 2,
    IsChecked = 1 << 3,
    IsTextField = 1 << 4,
    IsFocused = 1 << 5,
    IsHeader = 1 << 6,
    IsLink = 1 << 7,
    IsImage = 1 << 8,
    IsSlider = 1 << 9,
    IsHidden = 1 << 10,
    HasExpandedState = 1 << 11,
    IsExpanded = 1 << 12,
    IsInMutuallyExclusiveGroup = 1 << 13,
    IsLiveRegion = 1 << 14,
    ScopesRoute = 1 << 17,
    NamesRoute = 1 << 18,
    HasCheckedState = 1 << 19,
    IsFocusable = 1 << 21,
    IsCheckStateMixed = 1 << 22,
    HasEnabledState = 1 << 23,
    HasSelectedState = 1 << 24,

    /// <summary>
    /// Whether the platform may scroll this node implicitly (for example when accessibility focus
    /// moves onto an offscreen descendant) instead of only through the explicit scroll actions.
    /// </summary>
    HasImplicitScrolling = 1 << 25,
    HasToggledState = 1 << 26,
    IsToggled = 1 << 27,

    /// <summary>
    /// Whether assistive technologies must not move accessibility focus onto this node.
    /// </summary>
    /// <remarks>
    /// Flutter's <c>SemanticsFlags.isAccessibilityFocusBlocked</c>, derived from
    /// <see cref="AccessibilityFocusBlockType"/>. Unlike every other flag it conflicts on
    /// <em>inequality</em>, so a blocked node never merges with an unblocked one.
    /// </remarks>
    IsAccessibilityFocusBlocked = 1 << 28,

    /// <summary>Whether the node's value is hidden from view, as in a password field.</summary>
    /// <remarks>Flutter's <c>SemanticsFlags.isObscured</c>.</remarks>
    IsObscured = 1L << 15,

    /// <summary>Whether the node's value spans several lines.</summary>
    /// <remarks>Flutter's <c>SemanticsFlags.isMultiline</c>.</remarks>
    IsMultiline = 1L << 16,

    /// <summary>Whether an editable node rejects edits.</summary>
    /// <remarks>Flutter's <c>SemanticsFlags.isReadOnly</c>.</remarks>
    IsReadOnly = 1L << 29,

    /// <summary>Whether the node represents a key on a keyboard.</summary>
    /// <remarks>Flutter's <c>SemanticsFlags.isKeyboardKey</c>.</remarks>
    IsKeyboardKey = 1L << 30,

    /// <summary>
    /// Whether the node must be filled in before its form can be submitted. Paired with
    /// <see cref="HasRequiredState"/> so the annotation can also say "this control has no required
    /// state", which is what Dart's tri-state <c>isRequired</c> encodes.
    /// </summary>
    /// <remarks>Flutter's <c>SemanticsFlags.isRequired</c>.</remarks>
    IsRequired = 1L << 31,

    /// <summary>Whether the node reports a required/optional state at all.</summary>
    /// <remarks>Flutter's <c>SemanticsFlags.hasRequiredState</c>.</remarks>
    HasRequiredState = 1L << 32,
}

/// <summary>
/// Controls how accessibility focus is blocked for a semantics node and its subtree.
/// </summary>
/// <remarks>
/// Flutter's <c>AccessibilityFocusBlockType</c>. Setting this also blocks the reporting of keyboard
/// focusability for the node, but it does not affect the actual keyboard focus handled by
/// <c>FocusNode</c>.
/// </remarks>
public enum AccessibilityFocusBlockType
{
    /// <summary>Accessibility focus is not blocked.</summary>
    None,

    /// <summary>Blocks accessibility focus for the entire subtree.</summary>
    BlockSubtree,

    /// <summary>Blocks accessibility focus for the current node only.</summary>
    BlockNode,
}

/// <remarks>Flutter's <c>AccessibilityFocusBlockType._merge</c>.</remarks>
internal static class AccessibilityFocusBlockTypeExtensions
{
    public static AccessibilityFocusBlockType Merge(
        this AccessibilityFocusBlockType self,
        AccessibilityFocusBlockType other)
    {
        if (self == AccessibilityFocusBlockType.BlockSubtree || other == AccessibilityFocusBlockType.BlockSubtree)
        {
            return AccessibilityFocusBlockType.BlockSubtree;
        }

        if (self == AccessibilityFocusBlockType.BlockNode || other == AccessibilityFocusBlockType.BlockNode)
        {
            return AccessibilityFocusBlockType.BlockNode;
        }

        return AccessibilityFocusBlockType.None;
    }
}

[Flags]
public enum SemanticsActions
{
    None = 0,
    Tap = 1 << 0,
    LongPress = 1 << 1,
    ScrollLeft = 1 << 2,
    ScrollRight = 1 << 3,
    ScrollUp = 1 << 4,
    ScrollDown = 1 << 5,
    Increase = 1 << 6,
    Decrease = 1 << 7,
    Focus = 1 << 8,
    Dismiss = 1 << 9,
    ShowOnScreen = 1 << 10,

    /// <summary>
    /// Move a scrollable to an absolute offset. The action argument carries the target offset.
    /// </summary>
    ScrollToOffset = 1 << 11,

    /// <summary>Expand a collapsed, expandable node (Flutter's <c>SemanticsAction.expand</c>).</summary>
    Expand = 1 << 12,

    /// <summary>Collapse an expanded node (Flutter's <c>SemanticsAction.collapse</c>).</summary>
    Collapse = 1 << 13,

    /// <summary>
    /// The node just gained accessibility focus. Together with
    /// <see cref="DidLoseAccessibilityFocus"/> this is the only pair of actions that survives
    /// <see cref="SemanticsConfiguration.IsBlockingUserActions"/>.
    /// </summary>
    /// <remarks>Flutter's <c>SemanticsAction.didGainAccessibilityFocus</c>.</remarks>
    DidGainAccessibilityFocus = 1 << 15,

    /// <summary>The node just lost accessibility focus.</summary>
    /// <remarks>Flutter's <c>SemanticsAction.didLoseAccessibilityFocus</c>.</remarks>
    DidLoseAccessibilityFocus = 1 << 16,

    /// <summary>
    /// Run one of the node's <see cref="CustomSemanticsAction"/>s. The action argument is the
    /// <see cref="CustomSemanticsAction.GetIdentifier"/> of the action to run.
    /// </summary>
    /// <remarks>Flutter's <c>SemanticsAction.customAction</c>.</remarks>
    CustomAction = 1 << 14,

    /// <summary>Move the text cursor one character forward. The argument is the extend-selection flag.</summary>
    /// <remarks>Flutter's <c>SemanticsAction.moveCursorForwardByCharacter</c>.</remarks>
    MoveCursorForwardByCharacter = 1 << 17,

    /// <summary>Move the text cursor one character backward.</summary>
    /// <remarks>Flutter's <c>SemanticsAction.moveCursorBackwardByCharacter</c>.</remarks>
    MoveCursorBackwardByCharacter = 1 << 18,

    /// <summary>Move the text cursor one word forward.</summary>
    /// <remarks>Flutter's <c>SemanticsAction.moveCursorForwardByWord</c>.</remarks>
    MoveCursorForwardByWord = 1 << 19,

    /// <summary>Move the text cursor one word backward.</summary>
    /// <remarks>Flutter's <c>SemanticsAction.moveCursorBackwardByWord</c>.</remarks>
    MoveCursorBackwardByWord = 1 << 20,

    /// <summary>
    /// Set the node's text selection. The argument is a <see cref="Widgets.TextSelection"/>, or a
    /// <c>base</c>/<c>extent</c> integer map coming off a platform channel.
    /// </summary>
    /// <remarks>Flutter's <c>SemanticsAction.setSelection</c>.</remarks>
    SetSelection = 1 << 21,

    /// <summary>Replace the node's text. The argument is the new <see cref="string"/>.</summary>
    /// <remarks>Flutter's <c>SemanticsAction.setText</c>.</remarks>
    SetText = 1 << 22,

    /// <summary>Copy the node's selected content to the clipboard.</summary>
    /// <remarks>Flutter's <c>SemanticsAction.copy</c>.</remarks>
    Copy = 1 << 23,

    /// <summary>Cut the node's selected content to the clipboard.</summary>
    /// <remarks>Flutter's <c>SemanticsAction.cut</c>.</remarks>
    Cut = 1 << 24,

    /// <summary>Paste the clipboard's content over the node's selection.</summary>
    /// <remarks>Flutter's <c>SemanticsAction.paste</c>.</remarks>
    Paste = 1 << 25,
}

/// <summary>
/// Signature for a semantics action handler. <paramref name="args"/> is <c>null</c> for the
/// argument-less actions and carries the action's payload otherwise.
/// </summary>
/// <remarks>Flutter's <c>SemanticsActionHandler</c>.</remarks>
public delegate void SemanticsActionHandler(object? args);

/// <summary>
/// One semantics action the platform asked the framework to perform.
/// </summary>
/// <remarks>
/// dart:ui's <c>SemanticsActionEvent</c>: the action, the view whose semantics tree the node belongs
/// to, the node, and the action's arguments.
/// </remarks>
public sealed record SemanticsActionEvent(
    SemanticsActions Type,
    int ViewId,
    int NodeId,
    object? Arguments = null);

/// <summary>
/// Signature for <see cref="SemanticsConfiguration.OnScrollToOffset"/>.
/// </summary>
/// <remarks>Flutter's <c>ScrollToOffsetHandler</c>.</remarks>
public delegate void ScrollToOffsetHandler(Offset targetOffset);

/// <summary>
/// An action a widget exposes to assistive technologies in addition to the standard
/// <see cref="SemanticsActions"/>.
/// </summary>
/// <remarks>
/// Flutter's <c>CustomSemanticsAction</c>. Instances are compared by value, and
/// <see cref="GetIdentifier"/> hands out the process-global integer id the platform channel uses to
/// name one in a <see cref="SemanticsActions.CustomAction"/> payload.
/// </remarks>
public class CustomSemanticsAction
{
    /// <summary>Creates an action the platform announces with <paramref name="label"/>.</summary>
    public CustomSemanticsAction(string label)
    {
        DebugAssertions.Assert(label.Length != 0, "A custom semantics action label cannot be empty.");

        Label = label;
        Hint = null;
        Action = null;
    }

    private CustomSemanticsAction(string hint, SemanticsActions action)
    {
        DebugAssertions.Assert(hint.Length != 0, "A custom semantics action hint cannot be empty.");

        Label = null;
        Hint = hint;
        Action = action;
    }

    /// <summary>
    /// Creates an action that overrides the hint the platform reads for a standard
    /// <paramref name="action"/>, instead of adding a new action.
    /// </summary>
    /// <remarks>Flutter's <c>CustomSemanticsAction.overridingAction</c>.</remarks>
    public static CustomSemanticsAction OverridingAction(string hint, SemanticsActions action) =>
        new(hint, action);

    /// <summary>The label announced for a standalone custom action, <c>null</c> for an override.</summary>
    public string? Label { get; }

    /// <summary>The hint announced for the overridden action, <c>null</c> for a standalone action.</summary>
    public string? Hint { get; }

    /// <summary>The standard action whose hint this overrides, <c>null</c> for a standalone action.</summary>
    public SemanticsActions? Action { get; }

    public override int GetHashCode() => HashCode.Combine(Label, Hint, Action);

    public override bool Equals(object? obj) =>
        obj is CustomSemanticsAction other
        && other.Label == Label
        && other.Hint == Hint
        && other.Action == Action;

    public override string ToString()
    {
        int? id = _ids.TryGetValue(this, out int existing) ? existing : null;
        return $"CustomSemanticsAction({id?.ToString() ?? "null"}, label:{Label}, hint:{Hint}, action:{Action})";
    }

    private static int _nextId;
    private static readonly Dictionary<int, CustomSemanticsAction> Actions = [];
    private static readonly Dictionary<CustomSemanticsAction, int> _ids = [];

    /// <summary>
    /// The process-global id for <paramref name="action"/>, allocating one on first use.
    /// </summary>
    /// <remarks>Flutter's <c>CustomSemanticsAction.getIdentifier</c>.</remarks>
    public static int GetIdentifier(CustomSemanticsAction action)
    {
        ArgumentNullException.ThrowIfNull(action);
        if (_ids.TryGetValue(action, out int result))
        {
            return result;
        }

        result = _nextId++;
        _ids[action] = result;
        Actions[result] = action;
        return result;
    }

    /// <summary>The action a previously allocated id names, or <c>null</c> for an unknown id.</summary>
    /// <remarks>Flutter's <c>CustomSemanticsAction.getAction</c>.</remarks>
    public static CustomSemanticsAction? GetAction(int id) => Actions.GetValueOrDefault(id);

    /// <summary>Clears the id registry so ids restart at zero.</summary>
    /// <remarks>Flutter's <c>CustomSemanticsAction.resetForTests</c>.</remarks>
    public static void ResetForTests()
    {
        Actions.Clear();
        _ids.Clear();
        _nextId = 0;
    }
}

/// A tag for a [SemanticsNode].
///
/// Tags can be interpreted by the parent of a [SemanticsNode] and depending on the presence of a tag
/// the parent can for example decide how to add the tagged node as a child.
///
/// Tags are compared by identity, exactly as in Flutter: two tags with the same name are distinct.
public class SemanticsTag
{
    public SemanticsTag(string name)
    {
        Name = name;
    }

    /// A human-readable name for this tag used for debugging.
    public string Name { get; }

    public override string ToString() => $"{nameof(SemanticsTag)}({Name})";
}

public delegate ChildSemanticsConfigurationsResult ChildSemanticsConfigurationsDelegate(
    List<SemanticsConfiguration> childConfigurations);

public class ChildSemanticsConfigurationsResult
{
    internal ChildSemanticsConfigurationsResult(
        List<SemanticsConfiguration> mergeUp,
        List<List<SemanticsConfiguration>> siblingMergeGroups)
    {
        MergeUp = mergeUp;
        SiblingMergeGroups = siblingMergeGroups;
    }

    public List<SemanticsConfiguration> MergeUp { get; }

    public List<List<SemanticsConfiguration>> SiblingMergeGroups { get; }
}

/// The builder to build a [ChildSemanticsConfigurationsResult] based on its annotations.
public class ChildSemanticsConfigurationsResultBuilder
{
    private readonly List<SemanticsConfiguration> _mergeUp = [];
    private readonly List<List<SemanticsConfiguration>> _siblingMergeGroups = [];

    /// Marks the [SemanticsConfiguration] to be merged into the parent semantics node.
    public void MarkAsMergeUp(SemanticsConfiguration config)
    {
        _mergeUp.Add(config);
    }

    /// Marks a group of [SemanticsConfiguration]s to merge into the same sibling node.
    public void MarkAsSiblingMergeGroup(List<SemanticsConfiguration> configs)
    {
        _siblingMergeGroups.Add(configs);
    }

    /// Builds a [ChildSemanticsConfigurationsResult] that contains the annotations.
    public ChildSemanticsConfigurationsResult Build()
    {
        if (Constants.KDebugMode)
        {
            HashSet<SemanticsConfiguration> seenConfigs = new(ReferenceEqualityComparer.Instance);
            foreach (SemanticsConfiguration config in _mergeUp.Concat(_siblingMergeGroups.SelectMany(group => group)))
            {
                DebugAssertions.Assert(
                    seenConfigs.Add(config),
                    "Duplicated SemanticsConfigurations. This can happen if the same SemanticsConfiguration was "
                    + "marked twice in markAsMergeUp and/or markAsSiblingMergeGroup");
            }
        }

        return new ChildSemanticsConfigurationsResult([.. _mergeUp], [.. _siblingMergeGroups]);
    }
}

public class SemanticsConfiguration
{
    public bool IsSemanticBoundary { get; set; }
    public bool IsMergingSemanticsOfDescendants
    {
        get => _isMergingSemanticsOfDescendants;
        set
        {
            _isMergingSemanticsOfDescendants = value;
            _hasBeenAnnotated = true;
        }
    }

    private bool _isMergingSemanticsOfDescendants;
    public bool ExplicitChildNodes { get; set; }
    public bool IsBlockingSemanticsOfPreviouslyPaintedNodes { get; set; }
    public bool IsBlockingUserActions { get; set; }
    public ChildSemanticsConfigurationsDelegate? ChildConfigurationsDelegate { get; set; }
    /// <summary>
    /// The node's label, as plain text. Assigning it replaces <see cref="AttributedLabel"/> and
    /// therefore drops any string attributes, exactly as Dart's <c>label</c> setter does.
    /// </summary>
    public string Label
    {
        get => AttributedLabel.String;
        set => AttributedLabel = new AttributedString(value);
    }

    /// <summary>The node's label with its string attributes.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.attributedLabel</c>.</remarks>
    public AttributedString AttributedLabel
    {
        get => _attributedLabel;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            _attributedLabel = value;
            _hasBeenAnnotated = true;
        }
    }

    private AttributedString _attributedLabel = AttributedString.Empty;

    /// <summary>The node's hint, as plain text.</summary>
    public string Hint
    {
        get => AttributedHint.String;
        set => AttributedHint = new AttributedString(value);
    }

    /// <summary>The node's hint with its string attributes.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.attributedHint</c>.</remarks>
    public AttributedString AttributedHint
    {
        get => _attributedHint;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            _attributedHint = value;
            _hasBeenAnnotated = true;
        }
    }

    private AttributedString _attributedHint = AttributedString.Empty;

    /// <summary>
    /// Replacement wording an assistive technology announces for the tap and long-press actions.
    /// </summary>
    /// <remarks>
    /// Flutter's <c>SemanticsConfiguration.hintOverrides</c>. Dart's setter silently ignores a
    /// <c>null</c> assignment, so an override can be added but never cleared; Plumix matches that.
    /// </remarks>
    public SemanticsHintOverrides? HintOverrides
    {
        get => _hintOverrides;
        set
        {
            if (value is null)
            {
                return;
            }

            _hintOverrides = value;
            _hasBeenAnnotated = true;
        }
    }

    private SemanticsHintOverrides? _hintOverrides;

    /// <summary>The tap hint from <see cref="HintOverrides"/>, if any.</summary>
    internal string? OnTapHint => _hintOverrides?.OnTapHint;

    /// <summary>The long-press hint from <see cref="HintOverrides"/>, if any.</summary>
    internal string? OnLongPressHint => _hintOverrides?.OnLongPressHint;

    public string Tooltip
    {
        get => _tooltip;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            _tooltip = value;
            _hasBeenAnnotated = true;
        }
    }

    private string _tooltip = string.Empty;

    /// <summary>The node's value, as plain text.</summary>
    public string Value
    {
        get => AttributedValue.String;
        set => AttributedValue = new AttributedString(value);
    }

    /// <summary>The node's value with its string attributes.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.attributedValue</c>.</remarks>
    public AttributedString AttributedValue
    {
        get => _attributedValue;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            _attributedValue = value;
            _hasBeenAnnotated = true;
        }
    }

    private AttributedString _attributedValue = AttributedString.Empty;

    /// <summary>The value the node will read after <see cref="OnIncrease"/> runs.</summary>
    public string IncreasedValue
    {
        get => AttributedIncreasedValue.String;
        set => AttributedIncreasedValue = new AttributedString(value);
    }

    /// <summary>The increased value with its string attributes.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.attributedIncreasedValue</c>.</remarks>
    public AttributedString AttributedIncreasedValue
    {
        get => _attributedIncreasedValue;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            _attributedIncreasedValue = value;
            _hasBeenAnnotated = true;
        }
    }

    private AttributedString _attributedIncreasedValue = AttributedString.Empty;

    /// <summary>The value the node will read after <see cref="OnDecrease"/> runs.</summary>
    public string DecreasedValue
    {
        get => AttributedDecreasedValue.String;
        set => AttributedDecreasedValue = new AttributedString(value);
    }

    /// <summary>The decreased value with its string attributes.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.attributedDecreasedValue</c>.</remarks>
    public AttributedString AttributedDecreasedValue
    {
        get => _attributedDecreasedValue;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            _attributedDecreasedValue = value;
            _hasBeenAnnotated = true;
        }
    }

    private AttributedString _attributedDecreasedValue = AttributedString.Empty;

    public string? MinValue
    {
        get => _minValue;
        set
        {
            _minValue = value;
            _hasBeenAnnotated = true;
        }
    }

    private string? _minValue;
    public string? MaxValue
    {
        get => _maxValue;
        set
        {
            _maxValue = value;
            _hasBeenAnnotated = true;
        }
    }

    private string? _maxValue;

    /// <summary>
    /// A stable identifier UI testing frameworks address the node by. It is never announced to the
    /// user, and setting it makes the annotating render object introduce its own semantics node.
    /// </summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.identifier</c>.</remarks>
    public string Identifier
    {
        get => _identifier;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            _identifier = value;
            _hasBeenAnnotated = true;
        }
    }

    private string _identifier = string.Empty;
    private bool _hasBeenAnnotated;

    /// <summary>The heading level, 1 to 6, or <c>0</c> when the node is not a heading.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.headingLevel</c>.</remarks>
    public int HeadingLevel
    {
        get => _headingLevel;
        set
        {
            DebugAssertions.Assert(value >= 0 && value <= 6, "Heading level must be between 0 and 6");

            if (_headingLevel == value)
            {
                return;
            }

            _headingLevel = value;
            _hasBeenAnnotated = true;
        }
    }

    private int _headingLevel;

    /// <summary>The URL a link node navigates to.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.linkUrl</c>.</remarks>
    public Uri? LinkUrl
    {
        get => _linkUrl;
        set
        {
            if (Equals(_linkUrl, value))
            {
                return;
            }

            _linkUrl = value;
            _hasBeenAnnotated = true;
        }
    }

    private Uri? _linkUrl;

    /// <summary>The maximum number of characters the node's value accepts.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.maxValueLength</c>.</remarks>
    public int? MaxValueLength
    {
        get => _maxValueLength;
        set
        {
            if (Equals(_maxValueLength, value))
            {
                return;
            }

            _maxValueLength = value;
            _hasBeenAnnotated = true;
        }
    }

    private int? _maxValueLength;

    /// <summary>The number of characters the node's value currently holds.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.currentValueLength</c>.</remarks>
    public int? CurrentValueLength
    {
        get => _currentValueLength;
        set
        {
            if (Equals(_currentValueLength, value))
            {
                return;
            }

            _currentValueLength = value;
            _hasBeenAnnotated = true;
        }
    }

    private int? _currentValueLength;

    /// <summary>The <see cref="Identifier"/>s of the nodes whose visibility this node controls.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.controlsNodes</c>.</remarks>
    public IReadOnlySet<string>? ControlsNodes
    {
        get => _controlsNodes;
        set
        {
            _controlsNodes = value;
            _hasBeenAnnotated = true;
        }
    }

    private IReadOnlySet<string>? _controlsNodes;

    /// <summary>The node's form-validation outcome.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.validationResult</c>.</remarks>
    public SemanticsValidationResult ValidationResult
    {
        get => _validationResult;
        set
        {
            _validationResult = value;
            _hasBeenAnnotated = true;
        }
    }

    private SemanticsValidationResult _validationResult = SemanticsValidationResult.None;

    /// <summary>The node's current text selection, for editable nodes.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.textSelection</c>.</remarks>
    public TextSelection? TextSelection
    {
        get => _textSelection;
        set
        {
            _textSelection = value;
            _hasBeenAnnotated = true;
        }
    }

    private TextSelection? _textSelection;

    /// <summary>The id of the platform view this node stands for.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.platformViewId</c>.</remarks>
    public int? PlatformViewId
    {
        get => _platformViewId;
        set
        {
            if (Equals(_platformViewId, value))
            {
                return;
            }

            _platformViewId = value;
            _hasBeenAnnotated = true;
        }
    }

    private int? _platformViewId;
    public SemanticsRole Role
    {
        get => _role;
        set
        {
            _role = value;
            _hasBeenAnnotated = true;
        }
    }

    private SemanticsRole _role;
    public SemanticsInputType InputType
    {
        get => _inputType;
        set
        {
            _inputType = value;
            _hasBeenAnnotated = true;
        }
    }

    private SemanticsInputType _inputType;
    public SemanticsHitTestBehavior HitTestBehavior
    {
        get => _hitTestBehavior;
        set
        {
            _hitTestBehavior = value;
            _hasBeenAnnotated = true;
        }
    }

    private SemanticsHitTestBehavior _hitTestBehavior = SemanticsHitTestBehavior.Defer;
    public SemanticsFlags Flags
    {
        get => _flags;
        set
        {
            _flags = value;
            _hasBeenAnnotated |= value != SemanticsFlags.None;
        }
    }

    private SemanticsFlags _flags;
    public SemanticsActions Actions
    {
        get => _actions;
        set
        {
            _actions = value;
            _hasBeenAnnotated |= value != SemanticsActions.None;
        }
    }

    private SemanticsActions _actions;
    public int? IndexInParent
    {
        get => _indexInParent;
        set
        {
            _indexInParent = value;
            _hasBeenAnnotated = true;
        }
    }

    private int? _indexInParent;
    public SemanticsSortKey? SortKey
    {
        get => _sortKey;
        set
        {
            _sortKey = value;
            _hasBeenAnnotated = true;
        }
    }

    private SemanticsSortKey? _sortKey;

    /// <summary>
    /// Identifies this node as the traversal parent other nodes graft onto; must be unique across
    /// the whole semantics tree.
    /// </summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.traversalParentIdentifier</c>.</remarks>
    public object? TraversalParentIdentifier
    {
        get => _traversalParentIdentifier;
        set
        {
            if (Equals(_traversalParentIdentifier, value))
            {
                return;
            }

            _traversalParentIdentifier = value;
            _hasBeenAnnotated = true;
        }
    }

    private object? _traversalParentIdentifier;

    /// <summary>
    /// Names the <see cref="TraversalParentIdentifier"/> this node is traversed under, wherever it
    /// sits in paint order; many nodes may share one value.
    /// </summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.traversalChildIdentifier</c>.</remarks>
    public object? TraversalChildIdentifier
    {
        get => _traversalChildIdentifier;
        set
        {
            if (Equals(_traversalChildIdentifier, value))
            {
                return;
            }

            _traversalChildIdentifier = value;
            _hasBeenAnnotated = true;
        }
    }

    private object? _traversalChildIdentifier;

    /// <summary>
    /// The reading direction for the text in <see cref="Label"/>, <see cref="Value"/>,
    /// <see cref="Hint"/> and friends, and the direction the default traversal sort walks siblings in.
    /// </summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.textDirection</c>.</remarks>
    public TextDirection? TextDirection
    {
        get => _textDirection;
        set
        {
            _textDirection = value;
            _hasBeenAnnotated = true;
        }
    }

    private TextDirection? _textDirection;

    /// <summary>The locale every widget in this subtree is annotated with.</summary>
    /// <remarks>
    /// Flutter's <c>SemanticsConfiguration.localeForSubtree</c>. Setting it annotates the
    /// configuration, and two configurations that name different subtree locales never merge.
    /// </remarks>
    public Locale? LocaleForSubtree
    {
        get => _localeForSubtree;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            _localeForSubtree = value;
            _hasBeenAnnotated = true;
        }
    }

    private Locale? _localeForSubtree;

    /// <summary>The locale of the semantics node this configuration forms.</summary>
    /// <remarks>
    /// Flutter's <c>SemanticsConfiguration.locale</c>: the compiler writes the inherited locale here
    /// on the way down, so it does not annotate the configuration. Use
    /// <see cref="LocaleForSubtree"/> to give a render object a locale.
    /// </remarks>
    public Locale? Locale { get; set; }

    /// <summary>
    /// Whether the node is currently not visible on screen but still part of the semantics tree.
    /// </summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.isHidden</c>, backed by the same flag.</remarks>
    public bool IsHidden
    {
        get => Flags.HasFlag(SemanticsFlags.IsHidden);
        set => SetFlag(SemanticsFlags.IsHidden, value);
    }

    /// <summary>Whether the node represents a slider.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.isSlider</c>, backed by the same flag.</remarks>
    public bool IsSlider
    {
        get => Flags.HasFlag(SemanticsFlags.IsSlider);
        set => SetFlag(SemanticsFlags.IsSlider, value);
    }

    /// <summary>Whether the node is a button.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.isButton</c>.</remarks>
    public bool IsButton
    {
        get => Flags.HasFlag(SemanticsFlags.IsButton);
        set => SetFlag(SemanticsFlags.IsButton, value);
    }

    /// <summary>Whether the node is a link.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.isLink</c>.</remarks>
    public bool IsLink
    {
        get => Flags.HasFlag(SemanticsFlags.IsLink);
        set => SetFlag(SemanticsFlags.IsLink, value);
    }

    /// <summary>Whether the node is a header for the content that follows it.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.isHeader</c>.</remarks>
    public bool IsHeader
    {
        get => Flags.HasFlag(SemanticsFlags.IsHeader);
        set => SetFlag(SemanticsFlags.IsHeader, value);
    }

    /// <summary>Whether the node is an editable text field.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.isTextField</c>.</remarks>
    public bool IsTextField
    {
        get => Flags.HasFlag(SemanticsFlags.IsTextField);
        set => SetFlag(SemanticsFlags.IsTextField, value);
    }

    /// <summary>Whether an editable node rejects edits.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.isReadOnly</c>.</remarks>
    public bool IsReadOnly
    {
        get => Flags.HasFlag(SemanticsFlags.IsReadOnly);
        set => SetFlag(SemanticsFlags.IsReadOnly, value);
    }

    /// <summary>Whether the node's value is hidden from view, as in a password field.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.isObscured</c>.</remarks>
    public bool IsObscured
    {
        get => Flags.HasFlag(SemanticsFlags.IsObscured);
        set => SetFlag(SemanticsFlags.IsObscured, value);
    }

    /// <summary>Whether the node's value spans several lines.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.isMultiline</c>.</remarks>
    public bool IsMultiline
    {
        get => Flags.HasFlag(SemanticsFlags.IsMultiline);
        set => SetFlag(SemanticsFlags.IsMultiline, value);
    }

    /// <summary>Whether the node represents a key on a keyboard.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.isKeyboardKey</c>.</remarks>
    public bool IsKeyboardKey
    {
        get => Flags.HasFlag(SemanticsFlags.IsKeyboardKey);
        set => SetFlag(SemanticsFlags.IsKeyboardKey, value);
    }

    /// <summary>Whether the node is an image.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.isImage</c>.</remarks>
    public bool IsImage
    {
        get => Flags.HasFlag(SemanticsFlags.IsImage);
        set => SetFlag(SemanticsFlags.IsImage, value);
    }

    /// <summary>Whether the node belongs to a group where only one member may be selected.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.isInMutuallyExclusiveGroup</c>.</remarks>
    public bool IsInMutuallyExclusiveGroup
    {
        get => Flags.HasFlag(SemanticsFlags.IsInMutuallyExclusiveGroup);
        set => SetFlag(SemanticsFlags.IsInMutuallyExclusiveGroup, value);
    }

    /// <summary>Whether the node introduces a route scope.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.scopesRoute</c>.</remarks>
    public bool ScopesRoute
    {
        get => Flags.HasFlag(SemanticsFlags.ScopesRoute);
        set => SetFlag(SemanticsFlags.ScopesRoute, value);
    }

    /// <summary>Whether the node's label names the route it is inside.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.namesRoute</c>.</remarks>
    public bool NamesRoute
    {
        get => Flags.HasFlag(SemanticsFlags.NamesRoute);
        set => SetFlag(SemanticsFlags.NamesRoute, value);
    }

    /// <summary>Whether changes to the node's content should be announced as they happen.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.liveRegion</c>.</remarks>
    public bool LiveRegion
    {
        get => Flags.HasFlag(SemanticsFlags.IsLiveRegion);
        set => SetFlag(SemanticsFlags.IsLiveRegion, value);
    }

    /// <summary>Whether the node is selected; setting it gives the node a selected state.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.isSelected</c>.</remarks>
    public bool IsSelected
    {
        get => Flags.HasFlag(SemanticsFlags.IsSelected);
        set => SetTristate(SemanticsFlags.HasSelectedState, SemanticsFlags.IsSelected, value);
    }

    /// <summary>Whether an expandable node is expanded, or <c>null</c> when it has no such state.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.isExpanded</c>.</remarks>
    public bool? IsExpanded
    {
        get => Flags.HasFlag(SemanticsFlags.HasExpandedState)
            ? Flags.HasFlag(SemanticsFlags.IsExpanded)
            : null;
        set => SetTristate(SemanticsFlags.HasExpandedState, SemanticsFlags.IsExpanded, value);
    }

    /// <summary>Whether a switch-like node is on, or <c>null</c> when it has no toggled state.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.isToggled</c>.</remarks>
    public bool? IsToggled
    {
        get => Flags.HasFlag(SemanticsFlags.HasToggledState)
            ? Flags.HasFlag(SemanticsFlags.IsToggled)
            : null;
        set => SetTristate(SemanticsFlags.HasToggledState, SemanticsFlags.IsToggled, value);
    }

    /// <summary>Whether the node must be filled in before its form can be submitted.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.isRequired</c>.</remarks>
    public bool? IsRequired
    {
        get => Flags.HasFlag(SemanticsFlags.HasRequiredState)
            ? Flags.HasFlag(SemanticsFlags.IsRequired)
            : null;
        set => SetTristate(SemanticsFlags.HasRequiredState, SemanticsFlags.IsRequired, value);
    }

    /// <summary>
    /// Whether the node is checked, or <c>null</c> when it has no checked state. Dart's setter only
    /// writes the flags for a non-null value, so assigning <c>null</c> leaves them alone.
    /// </summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.isChecked</c>.</remarks>
    public bool? IsChecked
    {
        get => Flags.HasFlag(SemanticsFlags.HasCheckedState)
            ? Flags.HasFlag(SemanticsFlags.IsChecked)
            : null;
        set
        {
            _hasBeenAnnotated = true;
            if (value is null)
            {
                return;
            }

            Flags |= SemanticsFlags.HasCheckedState;
            SetFlag(SemanticsFlags.IsChecked, value.Value);
            Flags &= ~SemanticsFlags.IsCheckStateMixed;
        }
    }

    /// <summary>
    /// Whether a checkbox-like node is in its indeterminate state. Dart only writes the flag for a
    /// <c>true</c> value; <c>false</c> and <c>null</c> leave the current state alone.
    /// </summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.isCheckStateMixed</c>.</remarks>
    public bool? IsCheckStateMixed
    {
        get => Flags.HasFlag(SemanticsFlags.HasCheckedState)
            ? Flags.HasFlag(SemanticsFlags.IsCheckStateMixed)
            : null;
        set
        {
            _hasBeenAnnotated = true;
            if (value != true)
            {
                return;
            }

            Flags |= SemanticsFlags.HasCheckedState | SemanticsFlags.IsCheckStateMixed;
            Flags &= ~SemanticsFlags.IsChecked;
        }
    }

    private void SetFlag(SemanticsFlags flag, bool value)
    {
        Flags = value ? Flags | flag : Flags & ~flag;
        _hasBeenAnnotated = true;
    }

    private void SetTristate(SemanticsFlags stateFlag, SemanticsFlags valueFlag, bool? value)
    {
        _hasBeenAnnotated = true;
        if (value is null)
        {
            Flags &= ~(stateFlag | valueFlag);
            return;
        }

        Flags |= stateFlag;
        SetFlag(valueFlag, value.Value);
    }

    /// <summary>Whether the node is enabled, for controls that can be disabled.</summary>
    /// <remarks>
    /// Flutter's <c>SemanticsConfiguration.isEnabled</c> is a <c>bool?</c>: <c>null</c> means "this control
    /// has no enabled/disabled state", which Flutter encodes by clearing <c>hasEnabledState</c>. Plumix
    /// carries both flags, so the setter mirrors that pairing exactly.
    /// </remarks>
    public bool? IsEnabled
    {
        get => Flags.HasFlag(SemanticsFlags.HasEnabledState)
            ? Flags.HasFlag(SemanticsFlags.IsEnabled)
            : null;
        set
        {
            _hasBeenAnnotated = true;
            if (value is null)
            {
                Flags &= ~(SemanticsFlags.HasEnabledState | SemanticsFlags.IsEnabled);
                return;
            }

            Flags |= SemanticsFlags.HasEnabledState;
            Flags = value.Value
                ? Flags | SemanticsFlags.IsEnabled
                : Flags & ~SemanticsFlags.IsEnabled;
        }
    }

    /// <summary>Whether the node can hold input focus at all.</summary>
    /// <remarks>
    /// Flutter's deprecated <c>SemanticsConfiguration.isFocusable</c>: assigning <c>false</c> clears
    /// the focus state entirely, while <c>true</c> only introduces it when there is none, so it never
    /// overwrites an <see cref="IsFocused"/> that was set first.
    /// </remarks>
    public bool IsFocusable
    {
        get => Flags.HasFlag(SemanticsFlags.IsFocusable);
        set
        {
            // Dart's setter marks the configuration annotated whatever the value, so a
            // `Semantics(focusable: false)` (every non-focusable `Focus`) still contributes a node.
            _hasBeenAnnotated = true;
            if (!value)
            {
                Flags &= ~(SemanticsFlags.IsFocusable | SemanticsFlags.IsFocused);
                return;
            }

            if (!Flags.HasFlag(SemanticsFlags.IsFocusable))
            {
                Flags |= SemanticsFlags.IsFocusable;
                Flags &= ~SemanticsFlags.IsFocused;
            }
        }
    }

    /// <summary>Whether the node currently holds input focus, or <c>null</c> when it cannot be focused.</summary>
    /// <remarks>
    /// Flutter's <c>SemanticsConfiguration.isFocused</c> is a tri-state <c>bool?</c>, and assigning a
    /// non-null value implies <c>isFocusable</c> — which is why Flutter deprecated the separate
    /// <c>isFocusable</c> setter. Plumix models the pair through the two flags directly.
    /// </remarks>
    public bool? IsFocused
    {
        get => Flags.HasFlag(SemanticsFlags.IsFocusable)
            ? Flags.HasFlag(SemanticsFlags.IsFocused)
            : null;
        set
        {
            _hasBeenAnnotated = true;
            if (value is null)
            {
                Flags &= ~(SemanticsFlags.IsFocusable | SemanticsFlags.IsFocused);
                return;
            }

            Flags |= SemanticsFlags.IsFocusable;
            Flags = value.Value
                ? Flags | SemanticsFlags.IsFocused
                : Flags & ~SemanticsFlags.IsFocused;
        }
    }

    /// <summary>
    /// Whether assistive technologies may move accessibility focus onto this node, its subtree, or
    /// both.
    /// </summary>
    /// <remarks>
    /// Flutter's <c>SemanticsConfiguration.accessibilityFocusBlockType</c>. Assigning it keeps
    /// <see cref="SemanticsFlags.IsAccessibilityFocusBlocked"/> in sync; the enum itself never
    /// reaches the platform, only the derived flag does.
    /// </remarks>
    public AccessibilityFocusBlockType AccessibilityFocusBlockType
    {
        get => _accessibilityFocusBlockType;
        set
        {
            if (_accessibilityFocusBlockType == value)
            {
                return;
            }

            _hasBeenAnnotated = true;
            _accessibilityFocusBlockType = value;
            Flags = value != AccessibilityFocusBlockType.None
                ? Flags | SemanticsFlags.IsAccessibilityFocusBlocked
                : Flags & ~SemanticsFlags.IsAccessibilityFocusBlocked;
        }
    }

    private AccessibilityFocusBlockType _accessibilityFocusBlockType = AccessibilityFocusBlockType.None;

    private HashSet<SemanticsTag>? _tagsForChildren;

    /// The tags that this configuration attaches to the semantics nodes created below it.
    public IReadOnlyCollection<SemanticsTag>? TagsForChildren => _tagsForChildren;

    /// Whether the child semantics nodes of this configuration are tagged with `tag`.
    public bool TagsChildrenWith(SemanticsTag tag) => _tagsForChildren?.Contains(tag) ?? false;

    /// Tags all child semantics nodes with `tag`.
    public void AddTagForChildren(SemanticsTag tag)
    {
        ArgumentNullException.ThrowIfNull(tag);
        _tagsForChildren ??= [];
        _tagsForChildren.Add(tag);
    }

    private Dictionary<SemanticsActions, SemanticsActionHandler>? _actionHandlers;
    private Dictionary<CustomSemanticsAction, Action>? _customActionHandlers;
    internal bool HasActionHandlers => _actionHandlers is { Count: > 0 };
    internal bool HasCustomActionHandlers => _customActionHandlers is { Count: > 0 };
    internal IReadOnlyDictionary<SemanticsActions, SemanticsActionHandler> ActionHandlers =>
        _actionHandlers ?? EmptyHandlers;
    internal IReadOnlyDictionary<CustomSemanticsAction, Action> CustomActionHandlers =>
        _customActionHandlers ?? EmptyCustomHandlers;

    private static readonly IReadOnlyDictionary<SemanticsActions, SemanticsActionHandler> EmptyHandlers =
        new Dictionary<SemanticsActions, SemanticsActionHandler>();
    private static readonly IReadOnlyDictionary<CustomSemanticsAction, Action> EmptyCustomHandlers =
        new Dictionary<CustomSemanticsAction, Action>();

    /// <summary>
    /// The only actions that survive <see cref="IsBlockingUserActions"/>: a blocked subtree still
    /// reports accessibility focus changes.
    /// </summary>
    /// <remarks>Flutter's library-private <c>_kUnblockedUserActions</c>.</remarks>
    internal const SemanticsActions UnblockedUserActions =
        SemanticsActions.DidGainAccessibilityFocus | SemanticsActions.DidLoseAccessibilityFocus;

    /// <summary>
    /// <see cref="Actions"/> as the semantics tree sees it: masked down to
    /// <see cref="UnblockedUserActions"/> while <see cref="IsBlockingUserActions"/> is set.
    /// </summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration._effectiveActionsAsBits</c>.</remarks>
    internal SemanticsActions EffectiveActions =>
        IsBlockingUserActions ? Actions & UnblockedUserActions : Actions;

    /// <remarks>Flutter's <c>SemanticsConfiguration._addArgumentlessAction</c>.</remarks>
    internal void AddActionHandler(SemanticsActions action, Action handler)
    {
        ArgumentNullException.ThrowIfNull(handler);
        AddActionHandler(action, _ => handler());
    }

    /// <remarks>Flutter's <c>SemanticsConfiguration._addAction</c>.</remarks>
    internal void AddActionHandler(SemanticsActions action, SemanticsActionHandler handler)
    {
        DebugAssertions.Assert(
            action != SemanticsActions.None,
            "Action handler cannot be registered for SemanticsActions.None.");

        ArgumentNullException.ThrowIfNull(handler);
        _actionHandlers ??= [];
        _actionHandlers[action] = handler;
        Actions |= action;
    }

    /// <summary>
    /// The current scroll position in logical pixels, or <c>null</c> when this configuration does not
    /// describe a scrollable. <see cref="ScrollExtentMin"/> and <see cref="ScrollExtentMax"/> bound it.
    /// </summary>
    public double? ScrollPosition
    {
        get => _scrollPosition;
        set
        {
            _scrollPosition = value;
            _hasBeenAnnotated = true;
        }
    }

    private double? _scrollPosition;

    /// <summary>The maximum in-range value for <see cref="ScrollPosition"/>.</summary>
    public double? ScrollExtentMax
    {
        get => _scrollExtentMax;
        set
        {
            _scrollExtentMax = value;
            _hasBeenAnnotated = true;
        }
    }

    private double? _scrollExtentMax;

    /// <summary>The minimum in-range value for <see cref="ScrollPosition"/>.</summary>
    public double? ScrollExtentMin
    {
        get => _scrollExtentMin;
        set
        {
            _scrollExtentMin = value;
            _hasBeenAnnotated = true;
        }
    }

    private double? _scrollExtentMin;

    /// <summary>
    /// The total number of scrollable children, or <c>null</c> when the count is unknown or unbounded.
    /// </summary>
    public int? ScrollChildCount
    {
        get => _scrollChildCount;
        set
        {
            if (Equals(_scrollChildCount, value))
            {
                return;
            }

            _scrollChildCount = value;
            _hasBeenAnnotated = true;
        }
    }

    private int? _scrollChildCount;

    /// <summary>The index of the first visible scrollable child.</summary>
    public int? ScrollIndex
    {
        get => _scrollIndex;
        set
        {
            if (Equals(_scrollIndex, value))
            {
                return;
            }

            _scrollIndex = value;
            _hasBeenAnnotated = true;
        }
    }

    private int? _scrollIndex;

    /// <summary>
    /// Whether the platform may scroll this node without an explicit scroll action, for example to
    /// follow accessibility focus onto an offscreen child.
    /// </summary>
    public bool HasImplicitScrolling
    {
        get => Flags.HasFlag(SemanticsFlags.HasImplicitScrolling);
        set => SetFlag(SemanticsFlags.HasImplicitScrolling, value);
    }

    public Action? OnScrollLeft
    {
        get => _onScrollLeft;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            AddActionHandler(SemanticsActions.ScrollLeft, value);
            _onScrollLeft = value;
        }
    }

    public Action? OnScrollRight
    {
        get => _onScrollRight;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            AddActionHandler(SemanticsActions.ScrollRight, value);
            _onScrollRight = value;
        }
    }

    public Action? OnScrollUp
    {
        get => _onScrollUp;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            AddActionHandler(SemanticsActions.ScrollUp, value);
            _onScrollUp = value;
        }
    }

    public Action? OnScrollDown
    {
        get => _onScrollDown;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            AddActionHandler(SemanticsActions.ScrollDown, value);
            _onScrollDown = value;
        }
    }

    /// <summary>
    /// Bumps the value of a slider, scrollbar or stepper up by one step, and publishes
    /// <see cref="IncreasedValue"/> as the value the node will read after the bump.
    /// </summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.onIncrease</c>.</remarks>
    public Action? OnIncrease
    {
        get => _onIncrease;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            AddActionHandler(SemanticsActions.Increase, value);
            _onIncrease = value;
        }
    }

    /// <summary>
    /// Bumps the value of a slider, scrollbar or stepper down by one step, and publishes
    /// <see cref="DecreasedValue"/> as the value the node will read after the bump.
    /// </summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.onDecrease</c>.</remarks>
    public Action? OnDecrease
    {
        get => _onDecrease;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            AddActionHandler(SemanticsActions.Decrease, value);
            _onDecrease = value;
        }
    }

    /// <summary>Moves input focus onto the node, without otherwise activating it.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.onFocus</c>.</remarks>
    public Action? OnFocus
    {
        get => _onFocus;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            AddActionHandler(SemanticsActions.Focus, value);
            _onFocus = value;
        }
    }

    /// <summary>
    /// Moves the scrollable to an absolute offset. The action argument is the target
    /// <see cref="Point"/> (a host bridge may also pass a two-element <c>double</c> list).
    /// </summary>
    public ScrollToOffsetHandler? OnScrollToOffset
    {
        get => _onScrollToOffset;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            AddActionHandler(SemanticsActions.ScrollToOffset, args => value(ResolveOffsetArgument(args)));
            _onScrollToOffset = value;
        }
    }

    /// <summary>
    /// The node just gained accessibility focus (a screen reader moved its cursor onto it).
    /// </summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.onDidGainAccessibilityFocus</c>.</remarks>
    public Action? OnDidGainAccessibilityFocus
    {
        get => _onDidGainAccessibilityFocus;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            AddActionHandler(SemanticsActions.DidGainAccessibilityFocus, value);
            _onDidGainAccessibilityFocus = value;
        }
    }

    /// <summary>The node just lost accessibility focus.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.onDidLoseAccessibilityFocus</c>.</remarks>
    public Action? OnDidLoseAccessibilityFocus
    {
        get => _onDidLoseAccessibilityFocus;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            AddActionHandler(SemanticsActions.DidLoseAccessibilityFocus, value);
            _onDidLoseAccessibilityFocus = value;
        }
    }

    /// <summary>Activates the node, as a tap or a screen-reader double tap would.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.onTap</c>.</remarks>
    public Action? OnTap
    {
        get => _onTap;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            AddActionHandler(SemanticsActions.Tap, value);
            _onTap = value;
        }
    }

    /// <summary>Long-presses the node.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.onLongPress</c>.</remarks>
    public Action? OnLongPress
    {
        get => _onLongPress;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            AddActionHandler(SemanticsActions.LongPress, value);
            _onLongPress = value;
        }
    }

    /// <summary>Dismisses the node, as a swipe-away gesture would.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.onDismiss</c>.</remarks>
    public Action? OnDismiss
    {
        get => _onDismiss;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            AddActionHandler(SemanticsActions.Dismiss, value);
            _onDismiss = value;
        }
    }

    /// <summary>Expands a collapsed node.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.onExpand</c>.</remarks>
    public Action? OnExpand
    {
        get => _onExpand;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            AddActionHandler(SemanticsActions.Expand, value);
            _onExpand = value;
        }
    }

    /// <summary>Collapses an expanded node.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.onCollapse</c>.</remarks>
    public Action? OnCollapse
    {
        get => _onCollapse;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            AddActionHandler(SemanticsActions.Collapse, value);
            _onCollapse = value;
        }
    }

    /// <summary>Copies the node's selected content to the clipboard.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.onCopy</c>.</remarks>
    public Action? OnCopy
    {
        get => _onCopy;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            AddActionHandler(SemanticsActions.Copy, value);
            _onCopy = value;
        }
    }

    /// <summary>Cuts the node's selected content to the clipboard.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.onCut</c>.</remarks>
    public Action? OnCut
    {
        get => _onCut;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            AddActionHandler(SemanticsActions.Cut, value);
            _onCut = value;
        }
    }

    /// <summary>Pastes the clipboard's content over the node's selection.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.onPaste</c>.</remarks>
    public Action? OnPaste
    {
        get => _onPaste;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            AddActionHandler(SemanticsActions.Paste, value);
            _onPaste = value;
        }
    }

    /// <summary>Moves the text cursor one character forward.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.onMoveCursorForwardByCharacter</c>.</remarks>
    public MoveCursorHandler? OnMoveCursorForwardByCharacter
    {
        get => _onMoveCursorForwardByCharacter;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            AddActionHandler(
                SemanticsActions.MoveCursorForwardByCharacter,
                args => value(ResolveExtendSelectionArgument(args)));
            _onMoveCursorForwardByCharacter = value;
        }
    }

    /// <summary>Moves the text cursor one character backward.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.onMoveCursorBackwardByCharacter</c>.</remarks>
    public MoveCursorHandler? OnMoveCursorBackwardByCharacter
    {
        get => _onMoveCursorBackwardByCharacter;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            AddActionHandler(
                SemanticsActions.MoveCursorBackwardByCharacter,
                args => value(ResolveExtendSelectionArgument(args)));
            _onMoveCursorBackwardByCharacter = value;
        }
    }

    /// <summary>Moves the text cursor one word forward.</summary>
    /// <remarks>
    /// Flutter's <c>SemanticsConfiguration.onMoveCursorForwardByWord</c>. Dart's setter assigns the
    /// by-character backing field by mistake; Plumix stores the by-word handler, so reading the
    /// property back returns what was assigned.
    /// </remarks>
    public MoveCursorHandler? OnMoveCursorForwardByWord
    {
        get => _onMoveCursorForwardByWord;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            AddActionHandler(
                SemanticsActions.MoveCursorForwardByWord,
                args => value(ResolveExtendSelectionArgument(args)));
            _onMoveCursorForwardByWord = value;
        }
    }

    /// <summary>Moves the text cursor one word backward.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.onMoveCursorBackwardByWord</c>.</remarks>
    public MoveCursorHandler? OnMoveCursorBackwardByWord
    {
        get => _onMoveCursorBackwardByWord;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            AddActionHandler(
                SemanticsActions.MoveCursorBackwardByWord,
                args => value(ResolveExtendSelectionArgument(args)));
            _onMoveCursorBackwardByWord = value;
        }
    }

    /// <summary>Sets the node's text selection.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.onSetSelection</c>.</remarks>
    public SetSelectionHandler? OnSetSelection
    {
        get => _onSetSelection;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            AddActionHandler(SemanticsActions.SetSelection, args => value(ResolveSelectionArgument(args)));
            _onSetSelection = value;
        }
    }

    /// <summary>Replaces the node's text.</summary>
    /// <remarks>Flutter's <c>SemanticsConfiguration.onSetText</c>.</remarks>
    public SetTextHandler? OnSetText
    {
        get => _onSetText;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            AddActionHandler(SemanticsActions.SetText, args => value(ResolveTextArgument(args)));
            _onSetText = value;
        }
    }

    private static bool ResolveExtendSelectionArgument(object? args) => args is true;

    private static TextSelection ResolveSelectionArgument(object? args)
    {
        switch (args)
        {
            case TextSelection selection:
                return selection;
            case IReadOnlyDictionary<string, int> map
                when map.TryGetValue("base", out int baseOffset) && map.TryGetValue("extent", out int extent):
                return new TextSelection(baseOffset, extent);
            // Dart casts a dynamic map to `Map<String, int>`.
            case System.Collections.IDictionary map when map["base"] is int baseOffset && map["extent"] is int extent:
                return new TextSelection(baseOffset, extent);
            default:
                throw new ArgumentException(
                    "SemanticsActions.SetSelection requires a TextSelection or a base/extent map.",
                    nameof(args));
        }
    }

    private static string ResolveTextArgument(object? args) =>
        args as string
        ?? throw new ArgumentException("SemanticsActions.SetText requires a string.", nameof(args));

    private Action? _onTap;
    private Action? _onLongPress;
    private Action? _onDismiss;
    private Action? _onExpand;
    private Action? _onCollapse;
    private Action? _onCopy;
    private Action? _onCut;
    private Action? _onPaste;
    private MoveCursorHandler? _onMoveCursorForwardByCharacter;
    private MoveCursorHandler? _onMoveCursorBackwardByCharacter;
    private MoveCursorHandler? _onMoveCursorForwardByWord;
    private MoveCursorHandler? _onMoveCursorBackwardByWord;
    private SetSelectionHandler? _onSetSelection;
    private SetTextHandler? _onSetText;
    private Action? _onFocus;
    private Action? _onDidGainAccessibilityFocus;
    private Action? _onDidLoseAccessibilityFocus;
    private Action? _onIncrease;
    private Action? _onDecrease;
    private Action? _onScrollLeft;
    private Action? _onScrollRight;
    private Action? _onScrollUp;
    private Action? _onScrollDown;
    private ScrollToOffsetHandler? _onScrollToOffset;

    private static Offset ResolveOffsetArgument(object? args)
    {
        return args switch
        {
            Offset point => point,
            IReadOnlyList<double> { Count: >= 2 } list => new Offset(list[0], list[1]),
            _ => throw new ArgumentException(
                "SemanticsActions.ScrollToOffset requires a Point or a two-element double list.",
                nameof(args))
        };
    }

    /// <summary>
    /// An explicit handler for <see cref="SemanticsActions.ShowOnScreen"/>, which replaces the
    /// node's default "ask my render object to reveal itself" behavior.
    /// </summary>
    public Action? OnShowOnScreen
    {
        get => _onShowOnScreen;
        set
        {
            _onShowOnScreen = value;
            if (value is null)
            {
                _actionHandlers?.Remove(SemanticsActions.ShowOnScreen);
                Actions &= ~SemanticsActions.ShowOnScreen;
                return;
            }

            AddActionHandler(SemanticsActions.ShowOnScreen, value);
        }
    }

    private Action? _onShowOnScreen;

    /// <summary>The mutable map of custom accessibility action handlers.</summary>
    /// <remarks>Assigning even an empty map annotates the configuration; mutating the getter does not.</remarks>
    public Dictionary<CustomSemanticsAction, Action> CustomSemanticsActions
    {
        get => _customActionHandlers ??= [];
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            _hasBeenAnnotated = true;
            _customActionHandlers = value;
            AddActionHandler(SemanticsActions.CustomAction, OnCustomSemanticsAction);
        }
    }

    private void OnCustomSemanticsAction(object? args)
    {
        CustomSemanticsAction? action = CustomSemanticsAction.GetAction((int)args!);
        if (action is not null && _customActionHandlers?.GetValueOrDefault(action) is { } callback)
        {
            callback();
        }
    }

    internal void AddCustomActionHandler(CustomSemanticsAction action, Action handler)
    {
        ArgumentNullException.ThrowIfNull(action);
        ArgumentNullException.ThrowIfNull(handler);
        _customActionHandlers ??= [];
        _customActionHandlers[action] = handler;
        // Flutter's `customSemanticsActions` setter ORs the shared `customAction` bit into
        // `_actionsAsBits`, which is what makes two configurations that both carry any custom action
        // conflict in `IsCompatibleWith`.
        Actions |= SemanticsActions.CustomAction;
    }

    internal void ReplaceActionHandlers(Dictionary<SemanticsActions, SemanticsActionHandler> handlers)
    {
        _actionHandlers = handlers.Count == 0 ? null : handlers;
    }

    internal void ReplaceCustomActionHandlers(Dictionary<CustomSemanticsAction, Action> handlers)
    {
        _customActionHandlers = handlers.Count == 0 ? null : handlers;
    }

    /// <summary>Returns an exact copy of this configuration.</summary>
    public SemanticsConfiguration Copy()
    {
        var clone = new SemanticsConfiguration
        {
            IsSemanticBoundary = IsSemanticBoundary,
            _isMergingSemanticsOfDescendants = _isMergingSemanticsOfDescendants,
            ExplicitChildNodes = ExplicitChildNodes,
            IsBlockingSemanticsOfPreviouslyPaintedNodes = IsBlockingSemanticsOfPreviouslyPaintedNodes,
            IsBlockingUserActions = IsBlockingUserActions,
            _accessibilityFocusBlockType = _accessibilityFocusBlockType,
            ChildConfigurationsDelegate = ChildConfigurationsDelegate,
            _attributedLabel = _attributedLabel,
            _attributedHint = _attributedHint,
            _hintOverrides = _hintOverrides,
            _tooltip = _tooltip,
            _attributedValue = _attributedValue,
            _attributedIncreasedValue = _attributedIncreasedValue,
            _attributedDecreasedValue = _attributedDecreasedValue,
            _minValue = _minValue,
            _maxValue = _maxValue,
            _identifier = _identifier,
            _headingLevel = _headingLevel,
            _linkUrl = _linkUrl,
            _maxValueLength = _maxValueLength,
            _currentValueLength = _currentValueLength,
            _controlsNodes = _controlsNodes,
            _validationResult = _validationResult,
            _textSelection = _textSelection,
            _platformViewId = _platformViewId,
            _role = _role,
            _inputType = _inputType,
            _hitTestBehavior = _hitTestBehavior,
            _flags = _flags,
            _actions = _actions,
            _indexInParent = _indexInParent,
            _sortKey = _sortKey,
            _textDirection = _textDirection,
            _scrollPosition = _scrollPosition,
            _scrollExtentMax = _scrollExtentMax,
            _scrollExtentMin = _scrollExtentMin,
            _scrollChildCount = _scrollChildCount,
            _scrollIndex = _scrollIndex,
            _onScrollLeft = _onScrollLeft,
            _onScrollRight = _onScrollRight,
            _onScrollUp = _onScrollUp,
            _onScrollDown = _onScrollDown,
            _onScrollToOffset = _onScrollToOffset,
            _onShowOnScreen = _onShowOnScreen,
            _onDidGainAccessibilityFocus = _onDidGainAccessibilityFocus,
            _onDidLoseAccessibilityFocus = _onDidLoseAccessibilityFocus,
            _onFocus = _onFocus,
            _onTap = _onTap,
            _onLongPress = _onLongPress,
            _onDismiss = _onDismiss,
            _onExpand = _onExpand,
            _onCollapse = _onCollapse,
            _onCopy = _onCopy,
            _onCut = _onCut,
            _onPaste = _onPaste,
            _onMoveCursorForwardByCharacter = _onMoveCursorForwardByCharacter,
            _onMoveCursorBackwardByCharacter = _onMoveCursorBackwardByCharacter,
            _onMoveCursorForwardByWord = _onMoveCursorForwardByWord,
            _onMoveCursorBackwardByWord = _onMoveCursorBackwardByWord,
            _onSetSelection = _onSetSelection,
            _onSetText = _onSetText,
            _traversalParentIdentifier = _traversalParentIdentifier,
            _traversalChildIdentifier = _traversalChildIdentifier,

            // Dart's `copy()` drops both locales; nothing reads them off a copy there, and Plumix's
            // `Copy` is the writable copy `UpdateConfig` hands out, so it keeps them.
            _localeForSubtree = _localeForSubtree,
            Locale = Locale
        };

        if (_tagsForChildren is { Count: > 0 })
        {
            clone._tagsForChildren = [.. _tagsForChildren];
        }

        if (_actionHandlers is { Count: > 0 })
        {
            clone._actionHandlers = new Dictionary<SemanticsActions, SemanticsActionHandler>(_actionHandlers);
        }

        if (_customActionHandlers is { Count: > 0 })
        {
            clone._customActionHandlers = new Dictionary<CustomSemanticsAction, Action>(_customActionHandlers);
        }

        clone._hasBeenAnnotated = _hasBeenAnnotated;
        return clone;
    }

    internal void ClearActionHandlers()
    {
        Actions = SemanticsActions.None;
        _actionHandlers = null;
        _customActionHandlers = null;
        _onScrollLeft = null;
        _onScrollRight = null;
        _onScrollUp = null;
        _onScrollDown = null;
        _onScrollToOffset = null;
        _onShowOnScreen = null;
        _onDidGainAccessibilityFocus = null;
        _onDidLoseAccessibilityFocus = null;
        _onFocus = null;
        _onTap = null;
        _onLongPress = null;
        _onDismiss = null;
        _onExpand = null;
        _onCollapse = null;
        _onCopy = null;
        _onCut = null;
        _onPaste = null;
        _onMoveCursorForwardByCharacter = null;
        _onMoveCursorBackwardByCharacter = null;
        _onMoveCursorForwardByWord = null;
        _onMoveCursorBackwardByWord = null;
        _onSetSelection = null;
        _onSetText = null;
    }

    /// <summary>The shared empty configuration Flutter calls <c>_kEmptyConfig</c>.</summary>
    internal static SemanticsConfiguration Empty { get; } = new();

    internal bool HasBeenAnnotated => _hasBeenAnnotated;

    /// <summary>Dart's private <c>_hasExplicitRole</c>: a role of its own, or flags that name one.</summary>
    private bool HasExplicitRole => Role != SemanticsRole.None
        || (Flags & (SemanticsFlags.IsTextField
            | SemanticsFlags.IsSlider
            | SemanticsFlags.IsLink
            | SemanticsFlags.ScopesRoute
            | SemanticsFlags.IsImage
            | SemanticsFlags.IsKeyboardKey)) != SemanticsFlags.None
        // On platforms other than the web the header is a trait.
        || (Constants.KIsWeb && (Flags & SemanticsFlags.IsHeader) != SemanticsFlags.None);

    internal bool IsCompatibleWith(SemanticsConfiguration? other)
    {
        if (other == null || !other.HasBeenAnnotated)
        {
            return true;
        }

        // A parent rejects a child grafted elsewhere even when the parent itself is unannotated.
        if (!Equals(_traversalChildIdentifier, other._traversalChildIdentifier))
        {
            return false;
        }

        if (!HasBeenAnnotated)
        {
            return true;
        }

        if ((Actions & other.Actions) != SemanticsActions.None)
        {
            return false;
        }

        // Flutter's `hasConflictingFlags` conflicts on `&&` for every flag except
        // `isAccessibilityFocusBlocked`, which conflicts on inequality so that a blocked node never
        // merges with an unblocked one in either direction.
        if (((Flags & other.Flags) & ~SemanticsFlags.IsAccessibilityFocusBlocked) != SemanticsFlags.None)
        {
            return false;
        }

        if (Flags.HasFlag(SemanticsFlags.IsAccessibilityFocusBlocked)
            != other.Flags.HasFlag(SemanticsFlags.IsAccessibilityFocusBlocked))
        {
            return false;
        }

        if (HasExplicitRole && other.HasExplicitRole)
        {
            return false;
        }

        if (HitTestBehavior != SemanticsHitTestBehavior.Defer
            || other.HitTestBehavior != SemanticsHitTestBehavior.Defer)
        {
            return false;
        }

        if (PlatformViewId.HasValue && other.PlatformViewId.HasValue)
        {
            return false;
        }

        if (MaxValueLength.HasValue && other.MaxValueLength.HasValue)
        {
            return false;
        }

        if (CurrentValueLength.HasValue && other.CurrentValueLength.HasValue)
        {
            return false;
        }

        if (!string.IsNullOrEmpty(Value) && !string.IsNullOrEmpty(other.Value))
        {
            return false;
        }

        // Two subtrees that name different locales stay separate nodes, so each keeps its own.
        if (!Equals(_localeForSubtree, other._localeForSubtree))
        {
            return false;
        }

        if (MinValue is not null && other.MinValue is not null)
        {
            return false;
        }

        if (MaxValue is not null && other.MaxValue is not null)
        {
            return false;
        }

        return true;
    }

    /// <summary>
    /// Joins two labels or hints the way Flutter's private <c>_concatAttributedString</c> does:
    /// wrapping the child in an explicit bidi run when the two disagree on reading direction, then
    /// separating them with a newline.
    /// </summary>
    internal static AttributedString ConcatAttributedString(
        AttributedString thisString,
        TextDirection? thisDirection,
        AttributedString otherString,
        TextDirection? otherDirection)
    {
        if (otherString.String.Length == 0)
        {
            return thisString;
        }

        if (thisDirection != otherDirection && otherDirection is not null)
        {
            string embedding = otherDirection == UI.TextDirection.Rtl
                ? UnicodeMarks.RightToLeftEmbedding
                : UnicodeMarks.LeftToRightEmbedding;
            otherString = new AttributedString(embedding)
                .Concat(otherString)
                .Concat(new AttributedString(UnicodeMarks.PopDirectionalFormatting));
        }

        if (thisString.String.Length == 0)
        {
            return otherString;
        }

        return thisString.Concat(new AttributedString("\n")).Concat(otherString);
    }

    /// <summary>
    /// Merges two heading levels the way Flutter's private <c>_mergeHeadingLevels</c> does: the
    /// parent's level wins unless the parent is not a heading at all.
    /// </summary>
    internal static int MergeHeadingLevels(int sourceLevel, int targetLevel) =>
        targetLevel == 0 ? sourceLevel : targetLevel;

    internal void Absorb(SemanticsConfiguration child)
    {
        if (ExplicitChildNodes)
        {
            return;
        }

        if (!child.HasBeenAnnotated)
        {
            return;
        }

        _hasBeenAnnotated = true;
        Flags |= child.Flags;
        Actions |= child.EffectiveActions;
        AccessibilityFocusBlockType = _accessibilityFocusBlockType.Merge(child.AccessibilityFocusBlockType);
        if (_traversalChildIdentifier is null)
        {
            // A node can never end up carrying both identifiers.
            _traversalParentIdentifier ??= child._traversalParentIdentifier;
        }

        _traversalChildIdentifier ??= child._traversalChildIdentifier;
        TextDirection ??= child.TextDirection;
        IndexInParent ??= child.IndexInParent;
        SortKey ??= child.SortKey;
        ScrollPosition ??= child.ScrollPosition;
        ScrollExtentMax ??= child.ScrollExtentMax;
        ScrollExtentMin ??= child.ScrollExtentMin;
        ScrollChildCount ??= child.ScrollChildCount;
        ScrollIndex ??= child.ScrollIndex;
        _onScrollLeft ??= child._onScrollLeft;
        _onScrollRight ??= child._onScrollRight;
        _onScrollUp ??= child._onScrollUp;
        _onScrollDown ??= child._onScrollDown;
        _onScrollToOffset ??= child._onScrollToOffset;
        _onShowOnScreen ??= child._onShowOnScreen;
        if (Role == SemanticsRole.None)
        {
            Role = child.Role;
        }
        if (InputType == SemanticsInputType.None)
        {
            InputType = child.InputType;
        }

        if (HitTestBehavior == SemanticsHitTestBehavior.Defer
            && child.HitTestBehavior != SemanticsHitTestBehavior.Defer)
        {
            HitTestBehavior = child.HitTestBehavior;
        }

        LinkUrl ??= child.LinkUrl;
        TextSelection ??= child.TextSelection;
        PlatformViewId ??= child.PlatformViewId;
        MaxValueLength ??= child.MaxValueLength;
        CurrentValueLength ??= child.CurrentValueLength;
        _hintOverrides ??= child._hintOverrides;
        _headingLevel = MergeHeadingLevels(sourceLevel: child._headingLevel, targetLevel: _headingLevel);
        if (string.IsNullOrEmpty(Identifier))
        {
            Identifier = child.Identifier;
        }

        // Flutter's `_concatAttributedString` separates the two labels with a newline, wrapping the
        // child in a bidi embedding when the two disagree on reading direction.
        AttributedLabel = ConcatAttributedString(
            AttributedLabel,
            TextDirection,
            child.AttributedLabel,
            child.TextDirection);

        // Values are taken, never concatenated: two annotated values make the configurations
        // incompatible in the first place.
        if (Value.Length == 0)
        {
            _attributedValue = child.AttributedValue;
        }

        if (IncreasedValue.Length == 0)
        {
            _attributedIncreasedValue = child.AttributedIncreasedValue;
        }

        if (DecreasedValue.Length == 0)
        {
            _attributedDecreasedValue = child.AttributedDecreasedValue;
        }
        MinValue ??= child.MinValue;
        MaxValue ??= child.MaxValue;

        AttributedHint = ConcatAttributedString(
            AttributedHint,
            TextDirection,
            child.AttributedHint,
            child.TextDirection);

        if (ControlsNodes is null)
        {
            ControlsNodes = child.ControlsNodes;
        }
        else if (child.ControlsNodes is not null)
        {
            ControlsNodes = new HashSet<string>(ControlsNodes.Union(child.ControlsNodes));
        }

        if (child.ValidationResult == SemanticsValidationResult.Invalid
            || ValidationResult == SemanticsValidationResult.None)
        {
            ValidationResult = child.ValidationResult;
        }

        if (Tooltip.Length == 0)
        {
            _tooltip = child.Tooltip;
        }

        if (child.HasActionHandlers)
        {
            _actionHandlers ??= [];
            foreach (var pair in child.ActionHandlers)
            {
                // A blocked child only hands up its accessibility-focus handlers.
                if (child.IsBlockingUserActions && (UnblockedUserActions & pair.Key) == SemanticsActions.None)
                {
                    continue;
                }

                // Dart's `_actions.addAll(child._actions)` lets the absorbed child win.
                _actionHandlers[pair.Key] = pair.Value;
            }
        }


        if (child.HasCustomActionHandlers)
        {
            _customActionHandlers ??= [];
            foreach (var pair in child.CustomActionHandlers)
            {
                _customActionHandlers[pair.Key] = pair.Value;
            }
        }
    }
}

public partial class SemanticsNode
{
    /// <remarks>Flutter's private <c>SemanticsNode._maxFrameworkAccessibilityIdentifier</c>.</remarks>
    private const int MaxFrameworkAccessibilityIdentifier = (1 << 16) - 1;

    private static int _lastIdentifier;

    private IReadOnlyList<SemanticsNode> _children = [];

    // A snapshot of the children passed to `ReplaceChildren`, for detecting list mutations in debug mode.
    private List<SemanticsNode> _debugPreviousSnapshot = [];
    private readonly Dictionary<SemanticsActions, SemanticsActionHandler> _actionHandlers = [];
    private readonly Dictionary<CustomSemanticsAction, Action> _customActionHandlers = [];

    /// <remarks>
    /// Flutter's <c>SemanticsNode</c> default constructor. The id is drawn from a process-global
    /// counter that wraps at 16 bits, because the engine reserves the upper bits for its own ids.
    /// </remarks>
    internal SemanticsNode(string? debugOwner = null, Action? showOnScreen = null, Key? key = null)
        : this(GenerateNewId(), debugOwner, showOnScreen)
    {
        Key = key;
    }

    private SemanticsNode(int id, string? debugOwner, Action? showOnScreen)
    {
        Id = id;
        DebugOwner = debugOwner;
        ShowOnScreenRequest = showOnScreen;
    }

    /// <summary>Creates the root node, which always carries id <c>0</c>, and attaches it.</summary>
    /// <remarks>Flutter's <c>SemanticsNode.root</c>.</remarks>
    internal static SemanticsNode Root(
        SemanticsOwner owner,
        string? debugOwner = null,
        Action? showOnScreen = null)
    {
        // Dart's `SemanticsNode.root` initializes `_id = 0` directly and never draws from the counter.
        var node = new SemanticsNode(0, debugOwner, showOnScreen);
        node.Attach(owner);
        return node;
    }

    /// <remarks>Flutter's private <c>SemanticsNode._generateNewId</c>.</remarks>
    private static int GenerateNewId()
    {
        _lastIdentifier = (_lastIdentifier + 1) % MaxFrameworkAccessibilityIdentifier;
        return _lastIdentifier;
    }

    /// <summary>Resets the process-global id counter so ids are reproducible across tests.</summary>
    /// <remarks>Flutter's top-level <c>debugResetSemanticsIdCounter</c>.</remarks>
    public static void DebugResetSemanticsIdCounter() => _lastIdentifier = 0;

    /// <summary>The name of the render object that produced this node, for diagnostics.</summary>
    /// <remarks>Flutter's <c>SemanticsNode.debugOwner</c>.</remarks>
    internal string? DebugOwner { get; }

    /// <summary>Uniquely identifies this node in the list of sibling nodes.</summary>
    /// <remarks>Flutter's <c>SemanticsNode.key</c>: unused for nodes a render object owns itself.</remarks>
    public Key? Key { get; }

    public int Id { get; private set; }

    /// <summary>
    /// Scrolls this node into view when nothing registered an explicit
    /// <see cref="SemanticsActions.ShowOnScreen"/> handler.
    /// </summary>
    /// <remarks>Flutter's private <c>SemanticsNode._showOnScreen</c>.</remarks>
    internal Action? ShowOnScreenRequest { get; set; }

    /// <summary>The bounding box for this node in <em>its own</em> coordinate system.</summary>
    /// <remarks>
    /// Flutter's <c>SemanticsNode.rect</c>. Use <see cref="Transform"/> to map it into the parent
    /// node's coordinates, or <see cref="GlobalRect"/> to resolve it all the way to the root.
    /// </remarks>
    public Rect Rect
    {
        get => _rect;
        set
        {
            DebugAssertions.Assert(
                double.IsFinite(value.Left) && double.IsFinite(value.Top)
                && double.IsFinite(value.Width) && double.IsFinite(value.Height),
                $"{this} (with {Owner}) tried to set a non-finite rect.");
            if (_rect != value)
            {
                _rect = value;
                MarkDirty();
            }
        }
    }

    private Rect _rect;

    /// <summary>
    /// The transform from this node's coordinate system to its parent's, or <c>null</c> for the
    /// identity transform.
    /// </summary>
    /// <remarks>Flutter's <c>SemanticsNode.transform</c>.</remarks>
    public Matrix4? Transform
    {
        get => _transform;
        set
        {
            if (MatrixUtils.MatrixEquals(_transform, value))
            {
                return;
            }

            _transform = value is null || MatrixUtils.IsIdentity(value) ? null : value;
            MarkDirty();
        }
    }

    private Matrix4? _transform;

    /// <summary>The semantic clip an ancestor applied, in this node's coordinate system.</summary>
    public Rect? ParentSemanticsClipRect { get; internal set; }

    /// <summary>The paint clip an ancestor applied, in this node's coordinate system.</summary>
    public Rect? ParentPaintClipRect { get; internal set; }

    /// <summary>Whether this node merges its information into an ancestor node.</summary>
    /// <remarks>Flutter's <c>SemanticsNode.isMergedIntoParent</c>.</remarks>
    public bool IsMergedIntoParent
    {
        get => _isMergedIntoParent;
        internal set
        {
            if (_isMergedIntoParent == value)
            {
                return;
            }

            _isMergedIntoParent = value;
            // Flutter dirties the parent here, not this node: the parent is what serializes it.
            Parent?.MarkDirty();
        }
    }

    private bool _isMergedIntoParent;

    /// <summary>Whether every descendant of this node folds its information into this node.</summary>
    /// <remarks>Flutter's <c>SemanticsNode.mergeAllDescendantsIntoThisNode</c>.</remarks>
    public bool MergeAllDescendantsIntoThisNode { get; internal set; }

    /// <summary>Whether this node takes part in a merge, as the merge root or as a merged child.</summary>
    /// <remarks>Flutter's <c>SemanticsNode.isPartOfNodeMerging</c>.</remarks>
    public bool IsPartOfNodeMerging => MergeAllDescendantsIntoThisNode || IsMergedIntoParent;

    /// <summary>Visits the immediate children of this node.</summary>
    /// <remarks>
    /// Flutter's <c>SemanticsNode.visitChildren</c>: calls <paramref name="visitor"/> for each immediate
    /// child, in paint order, until it returns <c>false</c>.
    /// </remarks>
    public void VisitChildren(Func<SemanticsNode, bool> visitor)
    {
        ArgumentNullException.ThrowIfNull(visitor);
        foreach (SemanticsNode child in _children)
        {
            if (!visitor(child))
            {
                return;
            }
        }
    }

    /// <summary>
    /// Walks the descendants in pre-order paint order, stopping as soon as
    /// <paramref name="visitor"/> returns <c>false</c>.
    /// </summary>
    /// <remarks>Flutter's private <c>SemanticsNode._visitDescendants</c>.</remarks>
    internal bool VisitDescendants(Func<SemanticsNode, bool> visitor)
    {
        foreach (SemanticsNode child in _children)
        {
            if (!visitor(child) || !child.VisitDescendants(visitor))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>The parent of this node in the semantics tree, or <c>null</c> for the root.</summary>
    public SemanticsNode? Parent { get; private set; }

    /// <summary>
    /// Whether this node has zero area or a degenerate transform, in which case it is dropped from
    /// the compiled tree.
    /// </summary>
    /// <remarks>Flutter's <c>SemanticsNode.isInvisible</c>.</remarks>
    public bool IsInvisible =>
        !IsMergedIntoParent && (Rect.Width <= 0 || Rect.Height <= 0 || IsZeroTransform(_transform));

    /// <summary>This node's <see cref="Rect"/> resolved into the root node's coordinate system.</summary>
    /// <remarks>
    /// Flutter has no such accessor — its consumers compose <see cref="Transform"/> themselves while
    /// walking down from the root. Plumix keeps it because callers and tests routinely want the
    /// absolute box of a single node.
    /// </remarks>
    internal Rect GlobalRect
    {
        get
        {
            Matrix4 transform = Matrix4.Identity();
            for (SemanticsNode? node = this; node != null; node = node.Parent)
            {
                if (node._transform is { } nodeTransform)
                {
                    // Ancestors sit to the left of descendants in Flutter's column-vector convention.
                    MatrixUtils.MultiplyInPlace(nodeTransform, transform);
                }
            }

            return TransformRect(transform, Rect);
        }
    }

    internal static Rect TransformRect(Matrix4 transform, Rect rect)
    {
        if (MatrixUtils.IsIdentity(transform))
        {
            return rect;
        }

        return MatrixUtils.TransformRect(transform, rect);
    }

    private static bool IsZeroTransform(Matrix4? transform) => transform is { } value && value.IsZero();

    /// <summary>The node's label, as plain text.</summary>
    public string Label => AttributedLabel.String;

    /// <summary>The node's label with its string attributes.</summary>
    /// <remarks>Flutter's <c>SemanticsNode.attributedLabel</c>.</remarks>
    public AttributedString AttributedLabel { get; internal set; } = AttributedString.Empty;

    /// <summary>The node's hint, as plain text.</summary>
    public string Hint => AttributedHint.String;

    /// <summary>The node's hint with its string attributes.</summary>
    /// <remarks>Flutter's <c>SemanticsNode.attributedHint</c>.</remarks>
    public AttributedString AttributedHint { get; internal set; } = AttributedString.Empty;

    /// <summary>Replacement wording for the standard tap and long-press hints.</summary>
    /// <remarks>Flutter's <c>SemanticsNode.hintOverrides</c>.</remarks>
    public SemanticsHintOverrides? HintOverrides { get; internal set; }

    /// <summary>The tap hint from <see cref="HintOverrides"/>, if any.</summary>
    internal string? OnTapHint => HintOverrides?.OnTapHint;

    /// <summary>The long-press hint from <see cref="HintOverrides"/>, if any.</summary>
    internal string? OnLongPressHint => HintOverrides?.OnLongPressHint;

    public string Tooltip { get; internal set; } = string.Empty;

    /// <summary>The node's value, as plain text.</summary>
    public string Value => AttributedValue.String;

    /// <summary>The node's value with its string attributes.</summary>
    /// <remarks>Flutter's <c>SemanticsNode.attributedValue</c>.</remarks>
    public AttributedString AttributedValue { get; internal set; } = AttributedString.Empty;

    /// <summary>The value the node will read after its increase action runs.</summary>
    public string IncreasedValue => AttributedIncreasedValue.String;

    /// <summary>The increased value with its string attributes.</summary>
    /// <remarks>Flutter's <c>SemanticsNode.attributedIncreasedValue</c>.</remarks>
    public AttributedString AttributedIncreasedValue { get; internal set; } = AttributedString.Empty;

    /// <summary>The value the node will read after its decrease action runs.</summary>
    public string DecreasedValue => AttributedDecreasedValue.String;

    /// <summary>The decreased value with its string attributes.</summary>
    /// <remarks>Flutter's <c>SemanticsNode.attributedDecreasedValue</c>.</remarks>
    public AttributedString AttributedDecreasedValue { get; internal set; } = AttributedString.Empty;

    public string? MinValue { get; internal set; }
    public string? MaxValue { get; internal set; }

    /// <summary>A stable identifier UI testing frameworks address the node by.</summary>
    /// <remarks>Flutter's <c>SemanticsNode.identifier</c>.</remarks>
    public string Identifier { get; internal set; } = string.Empty;

    /// <summary>The heading level, 1 to 6, or <c>0</c> when the node is not a heading.</summary>
    /// <remarks>Flutter's <c>SemanticsNode.headingLevel</c>.</remarks>
    public int HeadingLevel { get; internal set; }

    /// <summary>The URL a link node navigates to.</summary>
    /// <remarks>Flutter's <c>SemanticsNode.linkUrl</c>.</remarks>
    public Uri? LinkUrl { get; internal set; }

    /// <summary>The maximum number of characters the node's value accepts.</summary>
    /// <remarks>Flutter's <c>SemanticsNode.maxValueLength</c>.</remarks>
    public int? MaxValueLength { get; internal set; }

    /// <summary>The number of characters the node's value currently holds.</summary>
    /// <remarks>Flutter's <c>SemanticsNode.currentValueLength</c>.</remarks>
    public int? CurrentValueLength { get; internal set; }

    /// <summary>The <see cref="Identifier"/>s of the nodes whose visibility this node controls.</summary>
    /// <remarks>Flutter's <c>SemanticsNode.controlsNodes</c>.</remarks>
    public IReadOnlySet<string>? ControlsNodes { get; internal set; }

    /// <summary>The node's form-validation outcome.</summary>
    /// <remarks>Flutter's <c>SemanticsNode.validationResult</c>.</remarks>
    public SemanticsValidationResult ValidationResult { get; internal set; }

    /// <summary>The node's current text selection, for editable nodes.</summary>
    /// <remarks>Flutter's <c>SemanticsNode.textSelection</c>.</remarks>
    public TextSelection? TextSelection { get; internal set; }

    /// <summary>The id of the platform view this node stands for.</summary>
    /// <remarks>Flutter's <c>SemanticsNode.platformViewId</c>.</remarks>
    public int? PlatformViewId { get; internal set; }
    public SemanticsRole Role { get; internal set; }
    public SemanticsInputType InputType { get; internal set; }
    public SemanticsHitTestBehavior HitTestBehavior { get; internal set; } = SemanticsHitTestBehavior.Defer;
    public SemanticsFlags Flags { get; internal set; }
    public SemanticsActions Actions { get; internal set; }
    public int? IndexInParent { get; set; }
    public SemanticsSortKey? SortKey { get; internal set; }

    /// <summary>The current scroll position in logical pixels, or <c>null</c> when not scrollable.</summary>
    public double? ScrollPosition { get; internal set; }

    /// <summary>The maximum in-range value for <see cref="ScrollPosition"/>.</summary>
    public double? ScrollExtentMax { get; internal set; }

    /// <summary>The minimum in-range value for <see cref="ScrollPosition"/>.</summary>
    public double? ScrollExtentMin { get; internal set; }

    /// <summary>The total number of scrollable children, <c>null</c> when unknown or unbounded.</summary>
    public int? ScrollChildCount { get; internal set; }

    /// <summary>The index of the first visible scrollable child.</summary>
    public int? ScrollIndex { get; internal set; }

    /// The tags the render objects between this node and its parent node attached to it, through
    /// their configurations' `AddTagForChildren`.
    public IReadOnlyCollection<SemanticsTag>? Tags
    {
        get => _tags;
        set => _tags = value is null ? null : [.. value];
    }

    /// Whether this node carries `tag`.
    public bool IsTagged(SemanticsTag tag) => _tags is not null && _tags.Contains(tag);

    private HashSet<SemanticsTag>? _tags;

    internal void AddTags(IReadOnlyCollection<SemanticsTag> tags)
    {
        _tags ??= [];
        foreach (SemanticsTag tag in tags)
        {
            _tags.Add(tag);
        }
    }

    internal void ClearTags() => _tags = null;

    internal void ReplaceTags(IReadOnlyCollection<SemanticsTag>? tags)
    {
        _tags = tags is { Count: > 0 } ? [.. tags] : null;
    }

    /// <summary>Whether the node is not visible on screen but still part of the tree.</summary>
    /// <remarks>Flutter's <c>SemanticsFlag.isHidden</c>, exposed as a property for convenience.</remarks>
    public bool IsHidden => Flags.HasFlag(SemanticsFlags.IsHidden);
    public IReadOnlyList<SemanticsNode> Children => _children;
    public IReadOnlyDictionary<CustomSemanticsAction, Action> CustomSemanticsActions => _customActionHandlers;
    internal bool IsSemanticBoundary { get; set; }

    /// <summary>
    /// Reconfigures this node with <paramref name="config"/> and replaces its children.
    /// </summary>
    /// <remarks>
    /// Geometry (<see cref="Rect"/>, <see cref="IsHidden"/>) is owned by the semantics compiler and is not
    /// touched here, so a render object that synthesizes extra nodes from
    /// <c>RenderObject.AssembleSemanticsNode</c> assigns it explicitly.
    /// </remarks>
    public void UpdateWith(
        SemanticsConfiguration? config,
        IReadOnlyList<SemanticsNode>? childrenInInversePaintOrder = null)
    {
        // A null configuration resets the node to Flutter's shared `_kEmptyConfig`, which is how the
        // two-pane scroll split strips the outer node of everything it handed to the inner one.
        config ??= SemanticsConfiguration.Empty;
        if (IsDifferentFromCurrentSemanticAnnotation(config))
        {
            MarkDirty();
        }

        bool mergeAllDescendantsIntoThisNodeValueChanged =
            MergeAllDescendantsIntoThisNode != config.IsMergingSemanticsOfDescendants;
        // Changing whether this node is a traversal child affects whether its hit-test parent includes it
        // in its traversal and hit-test child lists.
        if (!Equals(TraversalChildIdentifierValue, config.TraversalChildIdentifier))
        {
            Parent?.MarkDirty();
        }

        AttributedLabel = config.AttributedLabel;
        AttributedHint = config.AttributedHint;
        HintOverrides = config.HintOverrides;
        Tooltip = config.Tooltip;
        AttributedValue = config.AttributedValue;
        AttributedIncreasedValue = config.AttributedIncreasedValue;
        AttributedDecreasedValue = config.AttributedDecreasedValue;
        MinValue = config.MinValue;
        MaxValue = config.MaxValue;
        Identifier = config.Identifier;
        HeadingLevel = config.HeadingLevel;
        LinkUrl = config.LinkUrl;
        MaxValueLength = config.MaxValueLength;
        CurrentValueLength = config.CurrentValueLength;
        ControlsNodes = config.ControlsNodes;
        ValidationResult = config.ValidationResult;
        TextSelection = config.TextSelection;
        PlatformViewId = config.PlatformViewId;
        Role = config.Role;
        InputType = config.InputType;
        HitTestBehavior = config.HitTestBehavior;
        Flags = config.Flags;
        AreUserActionsBlocked = config.IsBlockingUserActions;
        Actions = config.EffectiveActions;
        // Dart's `_actions` also holds the customAction handler that the custom actions install.
        _declaredActions = config.CustomActionHandlers.Count > 0
            ? [.. config.ActionHandlers.Keys.Append(SemanticsActions.CustomAction).Distinct()]
            : [.. config.ActionHandlers.Keys];
        IndexInParent = config.IndexInParent;
        SortKey = config.SortKey;
        ScrollPosition = config.ScrollPosition;
        ScrollExtentMax = config.ScrollExtentMax;
        ScrollExtentMin = config.ScrollExtentMin;
        ScrollChildCount = config.ScrollChildCount;
        ScrollIndex = config.ScrollIndex;
        TextDirection = config.TextDirection;
        Locale = config.Locale;
        IsSemanticBoundary = config.IsSemanticBoundary;
        MergeAllDescendantsIntoThisNode = config.IsMergingSemanticsOfDescendants;
        TraversalParentIdentifierValue = config.TraversalParentIdentifier;
        TraversalChildIdentifierValue = config.TraversalChildIdentifier;
        ReplaceChildren(childrenInInversePaintOrder ?? []);
        if (mergeAllDescendantsIntoThisNodeValueChanged)
        {
            UpdateChildrenMergeFlags();
        }

        SetActionHandlers(AreUserActionsBlocked ? EmptyActionHandlers : config.ActionHandlers);
        SetCustomActionHandlers(AreUserActionsBlocked ? EmptyCustomActionHandlers : config.CustomActionHandlers);
    }

    /// <remarks>Flutter's private <c>SemanticsNode._replaceChildren</c>.</remarks>
    internal void ReplaceChildren(IReadOnlyList<SemanticsNode> newChildren)
    {
        DebugAssertions.Assert(!newChildren.Any(child => ReferenceEquals(child, this)));
        DebugAssertions.Assert(
            newChildren.Distinct().Count() == newChildren.Count,
            "A SemanticsNode cannot appear twice in one child list.");

        foreach (SemanticsNode child in _children)
        {
            child._dead = true;
        }

        foreach (SemanticsNode child in newChildren)
        {
            child._dead = false;
        }

        bool sawChange = false;
        foreach (SemanticsNode child in _children)
        {
            if (!child._dead)
            {
                continue;
            }

            if (ReferenceEquals(child.Parent, this))
            {
                DropChild(child);
            }

            // Set even when the child was already stolen by its new parent.
            sawChange = true;
        }

        foreach (SemanticsNode child in newChildren)
        {
            if (ReferenceEquals(child.Parent, this))
            {
                continue;
            }

            // The tree is rebuilt bottom-up, so a child may still be parented to its old node.
            child.Parent?.DropChild(child);
            DebugAssertions.Assert(!child.Attached);
            AdoptChild(child);
            sawChange = true;
        }

        // Wait until the new children are adopted so IsMergedIntoParent becomes up-to-date.
        DebugCheckChildrenMutation(newChildren);

        if (!sawChange)
        {
            DebugAssertions.Assert(newChildren.Count == _children.Count);

            // Did the order change?
            for (int i = 0; i < _children.Count; i++)
            {
                if (_children[i].Id != newChildren[i].Id)
                {
                    sawChange = true;
                    break;
                }
            }
        }

        _children = newChildren;
        if (sawChange)
        {
            MarkDirty();
        }
    }

    [Conditional("DEBUG")]
    private void DebugCheckChildrenMutation(IReadOnlyList<SemanticsNode> newChildren)
    {
        if (ReferenceEquals(newChildren, _children))
        {
            var mutationErrors = new List<DiagnosticsNode>();
            if (newChildren.Count != _debugPreviousSnapshot.Count)
            {
                mutationErrors.Add(new ErrorDescription(
                    $"The list's length has changed from {_debugPreviousSnapshot.Count} to {newChildren.Count}."));
            }
            else
            {
                for (int i = 0; i < newChildren.Count; i++)
                {
                    if (ReferenceEquals(newChildren[i], _debugPreviousSnapshot[i]))
                    {
                        continue;
                    }

                    if (mutationErrors.Count > 0)
                    {
                        mutationErrors.Add(new ErrorSpacer());
                    }

                    mutationErrors.Add(new ErrorDescription($"Child node at position {i} was replaced:"));
                    mutationErrors.Add(_debugPreviousSnapshot[i].ToDiagnosticsNode(
                        name: "Previous child",
                        style: DiagnosticsTreeStyle.SingleLine));
                    mutationErrors.Add(newChildren[i].ToDiagnosticsNode(
                        name: "New child",
                        style: DiagnosticsTreeStyle.SingleLine));
                }
            }

            if (mutationErrors.Count > 0)
            {
                throw new FlutterError([
                    new ErrorSummary(
                        "Failed to replace child semantics nodes because the list of `SemanticsNode`s was mutated."),
                    new ErrorHint(
                        "Instead of mutating the existing list, create a new list containing the desired "
                        + "`SemanticsNode`s."),
                    new ErrorDescription("Error details:"),
                    .. mutationErrors,
                ]);
            }
        }

        _debugPreviousSnapshot = [.. newChildren];

        SemanticsNode ancestor = this;
        while (ancestor.Parent is { } parent)
        {
            ancestor = parent;
        }

        DebugAssertions.Assert(!newChildren.Any(child => ReferenceEquals(child, ancestor)));
    }

    /// <summary>
    /// This node's children in the order assistive technologies traverse them.
    /// </summary>
    /// <remarks>
    /// Flutter's <c>SemanticsNode._childrenInTraversalOrder</c>: children are first ordered by the
    /// geometry-driven default sort (when a text direction is inherited), then the sort keys are
    /// applied within groups of comparable keys.
    /// </remarks>
    public IReadOnlyList<SemanticsNode> ChildrenInTraversalOrder =>
        SemanticsTraversal.Sort(this, UpdateChildrenInTraversalOrder());

    /// <summary>The reading direction for this node's text, and the direction siblings are sorted in.</summary>
    public TextDirection? TextDirection { get; internal set; }

    /// <summary>The locale assistive technologies interpret this node's content in.</summary>
    /// <remarks>
    /// Flutter's private <c>SemanticsNode._locale</c>: it reaches consumers through
    /// <see cref="SemanticsData.Locale"/> only, never off the node itself.
    /// </remarks>
    internal Locale? Locale { get; set; }

    /// <summary>Whether an ancestor asked this node to stop exposing its user actions.</summary>
    /// <remarks>Flutter's <c>SemanticsNode.areUserActionsBlocked</c>.</remarks>
    public bool AreUserActionsBlocked
    {
        get => _areUserActionsBlocked;
        private set
        {
            if (_areUserActionsBlocked == value)
            {
                return;
            }

            _areUserActionsBlocked = value;
            MarkDirty();
        }
    }

    private bool _areUserActionsBlocked;

    private static readonly IReadOnlyDictionary<SemanticsActions, SemanticsActionHandler> EmptyActionHandlers =
        new Dictionary<SemanticsActions, SemanticsActionHandler>();

    private static readonly IReadOnlyDictionary<CustomSemanticsAction, Action> EmptyCustomActionHandlers =
        new Dictionary<CustomSemanticsAction, Action>();

    internal void SetActionHandlers(IReadOnlyDictionary<SemanticsActions, SemanticsActionHandler> handlers)
    {
        _actionHandlers.Clear();
        foreach (var pair in handlers)
        {
            _actionHandlers[pair.Key] = pair.Value;
        }
    }

    internal void CopyActionHandlersTo(Dictionary<SemanticsActions, SemanticsActionHandler> target)
    {
        foreach (var pair in _actionHandlers)
        {
            // Dart's `_actions.addAll(child._actions)` lets the later handler win.
            target[pair.Key] = pair.Value;
        }
    }

    internal void SetCustomActionHandlers(IReadOnlyDictionary<CustomSemanticsAction, Action> handlers)
    {
        _customActionHandlers.Clear();
        foreach (var pair in handlers)
        {
            _customActionHandlers[pair.Key] = pair.Value;
        }
    }

    internal void CopyCustomActionHandlersTo(Dictionary<CustomSemanticsAction, Action> target)
    {
        foreach (var pair in _customActionHandlers)
        {
            target.TryAdd(pair.Key, pair.Value);
        }
    }

    /// <summary>Whether this node can run <paramref name="action"/> with <paramref name="args"/>.</summary>
    /// <remarks>
    /// Flutter's private <c>SemanticsNode._canHandleAction</c>: for
    /// <see cref="SemanticsActions.CustomAction"/> the payload must be the integer id of a custom
    /// action this node registered, for everything else the node just needs a handler.
    /// </remarks>
    internal bool CanHandleAction(SemanticsActions action, object? args)
    {
        if (action == SemanticsActions.CustomAction)
        {
            return args is int actionId && CanPerformCustomAction(actionId);
        }

        return _actionHandlers.ContainsKey(action);
    }

    /// <remarks>Flutter's private <c>SemanticsNode._canPerformCustomAction</c>.</remarks>
    private bool CanPerformCustomAction(int actionId)
    {
        CustomSemanticsAction? customAction = CustomSemanticsAction.GetAction(actionId);
        return customAction is not null && _customActionHandlers.ContainsKey(customAction);
    }

    /// <summary>The handler this node runs for <paramref name="action"/>, if it registered one.</summary>
    /// <remarks>Flutter's <c>SemanticsNode._actions[action]</c>.</remarks>
    internal SemanticsActionHandler? GetActionHandler(SemanticsActions action)
    {
        if (action == SemanticsActions.CustomAction)
        {
            // Flutter installs `SemanticsConfiguration._onCustomSemanticsAction`, a closure over the
            // configuration's own map, and only when the map is non-empty. Plumix resolves against
            // the node's copy of that map instead, because a configuration is cloned as it travels
            // up the fragment tree.
            return _customActionHandlers.Count > 0 ? InvokeCustomAction : null;
        }

        return _actionHandlers.GetValueOrDefault(action);
    }

    /// <summary>
    /// Runs <paramref name="action"/> on this node alone, without the owner's merged-node lookup.
    /// </summary>
    /// <remarks>
    /// Flutter has no node-level entry point — everything goes through
    /// <c>SemanticsOwner.performAction</c>. Plumix keeps this one because hosts and tests routinely
    /// hold a node rather than an id; it applies the same <c>_canHandleAction</c> predicate and the
    /// same show-on-screen fallback.
    /// </remarks>
    internal bool PerformAction(SemanticsActions action, object? args = null)
    {
        if (CanHandleAction(action, args) && GetActionHandler(action) is { } handler)
        {
            handler(args);
            return true;
        }

        // Flutter falls back to the node's own show-on-screen closure, so a plain list item needs no
        // explicit handler to be scrolled into view.
        if (action == SemanticsActions.ShowOnScreen && ShowOnScreenRequest is { } showOnScreen)
        {
            showOnScreen();
            return true;
        }

        return false;
    }

    /// <summary>Runs <paramref name="action"/> on this node alone, if it registered a handler.</summary>
    internal bool PerformCustomAction(CustomSemanticsAction action) =>
        PerformAction(SemanticsActions.CustomAction, CustomSemanticsAction.GetIdentifier(action));

    private void InvokeCustomAction(object? args)
    {
        if (args is not int actionId)
        {
            return;
        }

        CustomSemanticsAction? customAction = CustomSemanticsAction.GetAction(actionId);
        if (customAction is null)
        {
            return;
        }

        if (_customActionHandlers.TryGetValue(customAction, out Action? handler))
        {
            handler();
        }
    }
}

public partial class SemanticsOwner : ChangeNotifier
{
    /// <summary>Creates the node a render object owns, attaching it when it is the tree root.</summary>
    /// <remarks>Flutter's private <c>_RenderObjectSemantics._createSemanticsNode</c>.</remarks>
    internal SemanticsNode CreateNodeFor(RenderObject renderObject, bool isRoot)
    {
        // Every node backed by a render object can be asked to scroll itself into view, even when
        // nothing registered an explicit handler.
        return isRoot
            ? SemanticsNode.Root(this, renderObject.GetType().Name, () => renderObject.ShowOnScreen())
            : new SemanticsNode(renderObject.GetType().Name, () => renderObject.ShowOnScreen());
    }

    /// <summary>
    /// Creates a node that no render object owns, for a sibling merge group or an inner node.
    /// </summary>
    internal SemanticsNode CreateDetachedNode(RenderObject? showOnScreenSource = null)
    {
        return new SemanticsNode(
            showOnScreenSource?.GetType().Name,
            showOnScreenSource is { } renderObject ? () => renderObject.ShowOnScreen() : null);
    }

    /// <summary>
    /// The box of the node with the given <paramref name="nodeId"/> in the root node's coordinate
    /// space, or <c>null</c> when the node is unknown.
    /// </summary>
    /// <remarks>
    /// The ancestor walk of Flutter's <c>RendererBinding.getRectOfSemanticsNodeInViewCoordinates</c>,
    /// so under a <c>RenderView</c> the result still carries its root device-pixel-ratio transform;
    /// the binding (and a host's own wrapper) undoes that.
    /// </remarks>
    internal Rect? GetRectOfSemanticsNode(int nodeId) => GetSemanticsNode(nodeId)?.GlobalRect;

    public bool PerformAction(int nodeId, SemanticsActions action, object? args = null)
    {
        if (action == SemanticsActions.None)
        {
            return false;
        }

        SemanticsActionHandler? handler = GetSemanticsActionHandlerForId(nodeId, action, args);
        if (handler is not null)
        {
            handler(args);
            return true;
        }

        // Flutter falls back to the node's own show-on-screen closure, so a plain list item needs no
        // explicit handler to be scrolled into view.
        if (action == SemanticsActions.ShowOnScreen
            && GetSemanticsNode(nodeId)?.ShowOnScreenRequest is { } showOnScreen)
        {
            showOnScreen();
            return true;
        }

        return false;
    }

    /// <summary>
    /// Runs <paramref name="action"/> on the deepest node under <paramref name="position"/> that can
    /// handle it, starting from <see cref="RootNode"/>.
    /// </summary>
    /// <remarks>Flutter's <c>SemanticsOwner.performActionAt</c>.</remarks>
    public bool PerformActionAt(Offset position, SemanticsActions action, object? args = null)
    {
        if (action == SemanticsActions.None || RootNode is not { } node)
        {
            return false;
        }

        SemanticsActionHandler? handler = GetSemanticsActionHandlerForPosition(node, position, action, args);
        if (handler is null)
        {
            return false;
        }

        handler(args);
        return true;
    }

    internal bool PerformCustomAction(int nodeId, CustomSemanticsAction action)
    {
        ArgumentNullException.ThrowIfNull(action);
        return PerformAction(nodeId, SemanticsActions.CustomAction, CustomSemanticsAction.GetIdentifier(action));
    }

    /// <remarks>Flutter's private <c>SemanticsOwner._getSemanticsActionHandlerForId</c>.</remarks>
    private SemanticsActionHandler? GetSemanticsActionHandlerForId(
        int id,
        SemanticsActions action,
        object? args)
    {
        SemanticsNode? result = GetSemanticsNode(id);
        if (result is null)
        {
            return null;
        }

        // For merged nodes, walk descendants whenever the merge root itself does not handle this
        // exact (action, args) pair: without the args check a merge root that owns *some* custom
        // action would short-circuit the walk and dispatch to the wrong handler.
        if (result.IsPartOfNodeMerging && !result.CanHandleAction(action, args))
        {
            SemanticsNode? found = null;
            result.VisitDescendants(node =>
            {
                if (!node.CanHandleAction(action, args))
                {
                    return true;
                }

                found = node;
                return false;
            });
            result = found;
        }

        if (result is null || !result.CanHandleAction(action, args))
        {
            return null;
        }

        return result.GetActionHandler(action);
    }

    /// <remarks>Flutter's private <c>SemanticsOwner._getSemanticsActionHandlerForPosition</c>.</remarks>
    private static SemanticsActionHandler? GetSemanticsActionHandlerForPosition(
        SemanticsNode node,
        Offset position,
        SemanticsActions action,
        object? args)
    {
        if (node.Transform is { } transform)
        {
            var inverse = Matrix4.Identity();
            if (inverse.CopyInverse(transform) == 0.0)
            {
                return null;
            }

            position = MatrixUtils.TransformPoint(inverse, position);
        }

        if (!node.Rect.Contains(position))
        {
            return null;
        }

        if (node.MergeAllDescendantsIntoThisNode)
        {
            if (node.CanHandleAction(action, args))
            {
                return node.GetActionHandler(action);
            }

            SemanticsNode? found = null;
            node.VisitDescendants(descendant =>
            {
                if (!descendant.CanHandleAction(action, args))
                {
                    return true;
                }

                found = descendant;
                return false;
            });
            return found?.GetActionHandler(action);
        }

        if (node.Children.Count > 0)
        {
            for (int index = node.Children.Count - 1; index >= 0; index--)
            {
                SemanticsActionHandler? handler =
                    GetSemanticsActionHandlerForPosition(node.Children[index], position, action, args);
                if (handler is not null)
                {
                    return handler;
                }
            }
        }

        return node.GetActionHandler(action);
    }

    internal string DebugDumpTree()
    {
        if (RootNode == null)
        {
            return "<empty>";
        }

        var builder = new StringBuilder();
        WriteNode(builder, RootNode, depth: 0);
        return builder.ToString().TrimEnd();
    }

    private static void WriteNode(StringBuilder builder, SemanticsNode node, int depth)
    {
        builder.Append(' ', depth * 2);
        builder.Append('#').Append(node.Id);
        if (node.DebugOwner is { } debugOwner)
        {
            builder.Append('(').Append(debugOwner).Append(')');
        }

        builder.Append(" rect=").Append(node.Rect);

        if (!string.IsNullOrEmpty(node.Label))
        {
            builder.Append(" label=\"").Append(node.Label).Append('"');
        }

        if (!string.IsNullOrEmpty(node.Value))
        {
            builder.Append(" value=\"").Append(node.Value).Append('"');
        }

        if (!string.IsNullOrEmpty(node.OnTapHint))
        {
            builder.Append(" onTapHint=\"").Append(node.OnTapHint).Append('"');
        }

        if (node.Flags != SemanticsFlags.None)
        {
            builder.Append(" flags=").Append(node.Flags);
        }

        if (node.InputType != SemanticsInputType.None)
        {
            builder.Append(" inputType=").Append(node.InputType);
        }

        if (node.HitTestBehavior != SemanticsHitTestBehavior.Defer)
        {
            builder.Append(" hitTestBehavior=").Append(node.HitTestBehavior);
        }

        if (node.Actions != SemanticsActions.None)
        {
            builder.Append(" actions=").Append(node.Actions);
        }

        if (node.IndexInParent.HasValue)
        {
            builder.Append(" indexInParent=").Append(node.IndexInParent.Value);
        }

        if (node.ScrollChildCount.HasValue)
        {
            builder.Append(" scrollChildren=").Append(node.ScrollChildCount.Value);
        }

        if (node.ScrollIndex.HasValue)
        {
            builder.Append(" scrollIndex=").Append(node.ScrollIndex.Value);
        }

        if (node.ScrollPosition.HasValue)
        {
            builder.Append(" scrollPosition=").Append(node.ScrollPosition.Value);
        }

        if (node.IsHidden)
        {
            builder.Append(" hidden");
        }

        if (node.Tags is { Count: > 0 } tags)
        {
            builder.Append(" tags=[").AppendJoin(',', tags.Select(static tag => tag.Name)).Append(']');
        }

        builder.AppendLine();

        foreach (var child in node.Children)
        {
            WriteNode(builder, child, depth + 1);
        }
    }


}
