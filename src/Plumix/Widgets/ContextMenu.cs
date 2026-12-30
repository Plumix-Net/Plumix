using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;

namespace Plumix.Widgets;

// Dart parity sources:
// flutter/packages/flutter/lib/src/widgets/context_menu_controller.dart
// flutter/packages/flutter/lib/src/widgets/context_menu_button_item.dart

public enum ContextMenuButtonType
{
    Cut,
    Copy,
    Paste,
    SelectAll,
    Delete,
    LookUp,
    SearchWeb,
    Share,
    LiveTextInput,
    Custom,
}

/// <summary>
/// The kind of a <see cref="ContextMenuButtonItem"/>: an open set of values that, unlike
/// <see cref="ContextMenuButtonType"/>, can grow without breaking an exhaustive switch.
/// </summary>
public sealed class ContextMenuButtonKind
{
    private ContextMenuButtonKind(string name, ContextMenuButtonType legacyType)
    {
        Name = name;
        LegacyType = legacyType;
    }

    public static ContextMenuButtonKind Cut { get; } = new("cut", ContextMenuButtonType.Cut);

    public static ContextMenuButtonKind Copy { get; } = new("copy", ContextMenuButtonType.Copy);

    public static ContextMenuButtonKind Paste { get; } = new("paste", ContextMenuButtonType.Paste);

    public static ContextMenuButtonKind SelectAll { get; } = new("selectAll", ContextMenuButtonType.SelectAll);

    public static ContextMenuButtonKind Delete { get; } = new("delete", ContextMenuButtonType.Delete);

    public static ContextMenuButtonKind LookUp { get; } = new("lookUp", ContextMenuButtonType.LookUp);

    public static ContextMenuButtonKind SearchWeb { get; } = new("searchWeb", ContextMenuButtonType.SearchWeb);

    public static ContextMenuButtonKind Share { get; } = new("share", ContextMenuButtonType.Share);

    public static ContextMenuButtonKind LiveTextInput { get; } =
        new("liveTextInput", ContextMenuButtonType.LiveTextInput);

    /// <summary>Translates the selected text. Its legacy type is <see cref="ContextMenuButtonType.Custom"/>.</summary>
    public static ContextMenuButtonKind Translate { get; } = new("translate", ContextMenuButtonType.Custom);

    public static ContextMenuButtonKind Custom { get; } = new("custom", ContextMenuButtonType.Custom);

    /// <summary>Every kind, in declaration order.</summary>
    public static IReadOnlyList<ContextMenuButtonKind> Values { get; } =
        [Cut, Copy, Paste, SelectAll, Delete, LookUp, SearchWeb, Share, LiveTextInput, Translate, Custom];

    public string Name { get; }

    internal ContextMenuButtonType LegacyType { get; }

    internal static ContextMenuButtonKind FromLegacyType(ContextMenuButtonType type) => type switch
    {
        ContextMenuButtonType.Cut => Cut,
        ContextMenuButtonType.Copy => Copy,
        ContextMenuButtonType.Paste => Paste,
        ContextMenuButtonType.SelectAll => SelectAll,
        ContextMenuButtonType.Delete => Delete,
        ContextMenuButtonType.LookUp => LookUp,
        ContextMenuButtonType.SearchWeb => SearchWeb,
        ContextMenuButtonType.Share => Share,
        ContextMenuButtonType.LiveTextInput => LiveTextInput,
        _ => Custom,
    };

    public override string ToString() => $"ContextMenuButtonKind.{Name}";
}

/// <summary>The kind, label and callback of a context menu button.</summary>
/// <remarks>At most one of <c>type</c> and <c>kind</c> may be given; new code uses <c>kind</c>.</remarks>
public class ContextMenuButtonItem : IEquatable<ContextMenuButtonItem>
{
    private readonly ContextMenuButtonType? _type;

    public ContextMenuButtonItem(
        Action? onPressed,
        ContextMenuButtonType? type = null,
        string? label = null,
        ContextMenuButtonKind? kind = null)
    {
        DebugAssertions.Assert(type is null || kind is null, "Only one of type and kind may be given.");
        OnPressed = onPressed;
        _type = type;
        Kind = kind ?? (type is { } value ? ContextMenuButtonKind.FromLegacyType(value) : ContextMenuButtonKind.Custom);
        Label = label;
    }

    public Action? OnPressed { get; }

    public ContextMenuButtonKind Kind { get; }

    /// <summary>
    /// The closest <see cref="ContextMenuButtonType"/> to <see cref="Kind"/>; kinds without one report
    /// <see cref="ContextMenuButtonType.Custom"/>.
    /// </summary>
    public ContextMenuButtonType Type => _type ?? Kind.LegacyType;

    public string? Label { get; }

    public ContextMenuButtonItem CopyWith(
        Action? onPressed = null,
        ContextMenuButtonType? type = null,
        string? label = null,
        ContextMenuButtonKind? kind = null)
    {
        DebugAssertions.Assert(type is null || kind is null, "Only one of type and kind may be given.");
        return new ContextMenuButtonItem(
            onPressed: onPressed ?? OnPressed,
            kind: kind ?? (type is { } value ? ContextMenuButtonKind.FromLegacyType(value) : Kind),
            label: label ?? Label);
    }

    public bool Equals(ContextMenuButtonItem? other) =>
        other is not null
        && (ReferenceEquals(this, other)
            || (other.GetType() == GetType()
                && string.Equals(other.Label, Label, StringComparison.Ordinal)
                && Equals(other.OnPressed, OnPressed)
                && ReferenceEquals(other.Kind, Kind)));

    public override bool Equals(object? obj) => Equals(obj as ContextMenuButtonItem);

    public override int GetHashCode() => HashCode.Combine(Label, OnPressed, Kind);

    public override string ToString() => $"ContextMenuButtonItem {Kind}, {Label}";
}

public delegate Widget EditableTextContextMenuBuilder(
    BuildContext context,
    EditableText.EditableTextState editableTextState);

public delegate Widget SelectableRegionContextMenuBuilder(
    BuildContext context,
    SelectableRegionState selectableRegionState);

/// <summary>Builds and manages the single application-wide context menu in the root overlay.</summary>
public class ContextMenuController
{
    public ContextMenuController(Action? onRemove = null)
    {
        OnRemove = onRemove;
    }

    public Action? OnRemove { get; }

    private static Func<BuildContext, Widget>? _contextMenuBuilder;
    private static ContextMenuController? _shownInstance;
    private static OverlayEntry? _menuOverlayEntry;

    public void Show(
        BuildContext context,
        Func<BuildContext, Widget> contextMenuBuilder,
        Widget? debugRequiredFor = null)
    {
        ArgumentNullException.ThrowIfNull(contextMenuBuilder);
        if (IsShown)
        {
            _contextMenuBuilder = contextMenuBuilder;
            _menuOverlayEntry?.MarkNeedsBuild();
            return;
        }

        RemoveAny();
        OverlayState overlayState = Overlay.Of(context, rootOverlay: true, debugRequiredFor: debugRequiredFor);
        _contextMenuBuilder = contextMenuBuilder;
        _menuOverlayEntry = new OverlayEntry(menuContext =>
        {
            CapturedThemes capturedThemes = InheritedTheme.Capture(
                from: menuContext,
                to: Navigator.MaybeOf(menuContext)?.Context);
            return capturedThemes.Wrap(_contextMenuBuilder!(menuContext));
        });
        _shownInstance = this;
        overlayState.Insert(_menuOverlayEntry);
    }

    public static void RemoveAny()
    {
        _menuOverlayEntry?.Remove();
        _menuOverlayEntry?.Dispose();
        _menuOverlayEntry = null;
        _contextMenuBuilder = null;
        if (_shownInstance is not null)
        {
            _shownInstance.OnRemove?.Invoke();
            _shownInstance = null;
        }
    }

    public bool IsShown => ReferenceEquals(_shownInstance, this);

    public void MarkNeedsBuild()
    {
        if (Constants.KDebugMode && !IsShown)
        {
            throw new AssertionError("The context menu must be shown before marking it dirty.");
        }
        _menuOverlayEntry?.MarkNeedsBuild();
    }

    public void Remove()
    {
        if (!IsShown)
        {
            return;
        }
        RemoveAny();
    }

    /// <summary>Alias for <see cref="Remove"/>.</summary>
    internal void Hide() => Remove();
}
