using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.Widgets;

namespace Plumix.Cupertino;

// Dart parity source: cupertino_ui/lib/src/adaptive_text_selection_toolbar.dart

/// <summary>Selects the mobile or desktop Cupertino text-selection toolbar for the platform.</summary>
public sealed class CupertinoAdaptiveTextSelectionToolbar : StatelessWidget
{
    public CupertinoAdaptiveTextSelectionToolbar(
        IReadOnlyList<Widget> children,
        TextSelectionToolbarAnchors anchors,
        Key? key = null) : this(children, null, anchors, key)
    {
        ArgumentNullException.ThrowIfNull(children);
    }

    private CupertinoAdaptiveTextSelectionToolbar(
        IReadOnlyList<Widget>? children,
        IReadOnlyList<ContextMenuButtonItem>? buttonItems,
        TextSelectionToolbarAnchors anchors,
        Key? key) : base(key)
    {
        Children = children;
        ButtonItems = buttonItems;
        Anchors = anchors;
    }

    public TextSelectionToolbarAnchors Anchors { get; }

    public IReadOnlyList<Widget>? Children { get; }

    public IReadOnlyList<ContextMenuButtonItem>? ButtonItems { get; }

    public static CupertinoAdaptiveTextSelectionToolbar FromButtonItems(
        IReadOnlyList<ContextMenuButtonItem> buttonItems,
        TextSelectionToolbarAnchors anchors,
        Key? key = null)
    {
        ArgumentNullException.ThrowIfNull(buttonItems);
        return new CupertinoAdaptiveTextSelectionToolbar(null, buttonItems, anchors, key);
    }

    public static CupertinoAdaptiveTextSelectionToolbar EditableText(
        EditableText.EditableTextState editableTextState,
        Key? key = null)
    {
        ArgumentNullException.ThrowIfNull(editableTextState);
        return FromButtonItems(
            editableTextState.ContextMenuButtonItems,
            editableTextState.ContextMenuAnchors,
            key);
    }

    public static CupertinoAdaptiveTextSelectionToolbar SelectableRegion(
        SelectableRegionState selectableRegionState,
        Key? key = null)
    {
        ArgumentNullException.ThrowIfNull(selectableRegionState);
        return FromButtonItems(
            selectableRegionState.ContextMenuButtonItems,
            selectableRegionState.ContextMenuAnchors,
            key);
    }

    /// <summary>Dart's <c>CupertinoAdaptiveTextSelectionToolbar.editable</c>.</summary>
    /// <remarks>The default buttons for an editable field.</remarks>
    public static CupertinoAdaptiveTextSelectionToolbar Editable(
        ClipboardStatus? clipboardStatus,
        Action? onCopy,
        Action? onCut,
        Action? onPaste,
        Action? onSelectAll,
        Action? onLookUp,
        Action? onSearchWeb,
        Action? onShare,
        Action? onLiveTextInput,
        TextSelectionToolbarAnchors anchors,
        Key? key = null)
    {
        return new CupertinoAdaptiveTextSelectionToolbar(
            null,
            Widgets.EditableText.GetEditableButtonItems(
                clipboardStatus: clipboardStatus,
                onCopy: onCopy,
                onCut: onCut,
                onPaste: onPaste,
                onSelectAll: onSelectAll,
                onLookUp: onLookUp,
                onSearchWeb: onSearchWeb,
                onShare: onShare,
                onLiveTextInput: onLiveTextInput),
            anchors,
            key);
    }

    /// <summary>Dart's <c>CupertinoAdaptiveTextSelectionToolbar.selectable</c>.</summary>
    public static CupertinoAdaptiveTextSelectionToolbar Selectable(
        Action onCopy,
        Action onSelectAll,
        SelectionGeometry selectionGeometry,
        TextSelectionToolbarAnchors anchors,
        Key? key = null)
    {
        return new CupertinoAdaptiveTextSelectionToolbar(
            null,
            Widgets.SelectableRegion.GetSelectableButtonItems(
                selectionGeometry: selectionGeometry,
                onCopy: onCopy,
                onSelectAll: onSelectAll,
                onShare: null), // See https://github.com/flutter/flutter/issues/141775.
            anchors,
            key);
    }

    public static IReadOnlyList<Widget> GetAdaptiveButtons(
        BuildContext context,
        IReadOnlyList<ContextMenuButtonItem> buttonItems)
    {
        ArgumentNullException.ThrowIfNull(buttonItems);
        TargetPlatform platform = PlatformDefaults.TargetPlatform;
        return platform is TargetPlatform.Android or TargetPlatform.Fuchsia or TargetPlatform.IOS
            ? buttonItems.Select(item => (Widget)CupertinoTextSelectionToolbarButton.FromButtonItem(item)).ToList()
            : buttonItems
                .Select(item => (Widget)CupertinoDesktopTextSelectionToolbarButton.FromButtonItem(item))
                .ToList();
    }

    public override Widget Build(BuildContext context)
    {
        int count = Children?.Count ?? ButtonItems?.Count ?? 0;
        if (count == 0)
        {
            return new SizedBox(width: 0.0, height: 0.0);
        }

        IReadOnlyList<Widget> children = Children ?? GetAdaptiveButtons(context, ButtonItems!);
        TargetPlatform platform = PlatformDefaults.TargetPlatform;
        if (platform is TargetPlatform.Android or TargetPlatform.Fuchsia or TargetPlatform.IOS)
        {
            return new CupertinoTextSelectionToolbar(
                anchorAbove: Anchors.PrimaryAnchor,
                anchorBelow: Anchors.SecondaryAnchor ?? Anchors.PrimaryAnchor,
                children: children);
        }

        return new CupertinoDesktopTextSelectionToolbar(
            anchor: Anchors.PrimaryAnchor,
            children: children);
    }
}
