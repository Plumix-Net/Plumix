using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/spell_check_suggestions_toolbar.dart

/// <summary>
/// The default spell check suggestions toolbar for Android: it tries to position itself below <see cref="Anchor"/>, but
/// if it doesn't fit, then it readjusts to fit above the bottom view insets.
/// </summary>
public sealed class SpellCheckSuggestionsToolbar : StatelessWidget
{
    // The default height of the toolbar, which assumes there are the maximum number of spell check suggestions
    // available, 3. Size eyeballed on Pixel 4 emulator running Android API 31.
    internal const double DefaultToolbarHeight = 193.0;
    internal const int MaxSuggestions = 3;

    public SpellCheckSuggestionsToolbar(
        Offset anchor,
        IReadOnlyList<ContextMenuButtonItem> buttonItems,
        Key? key = null) : base(key)
    {
        ArgumentNullException.ThrowIfNull(buttonItems);
        if (buttonItems.Count > MaxSuggestions + 1)
        {
            throw new ArgumentException("A spell-check toolbar supports at most four items.", nameof(buttonItems));
        }

        Anchor = anchor;
        ButtonItems = buttonItems;
    }

    /// <summary>The focal point below which the toolbar attempts to position itself.</summary>
    public Offset Anchor { get; }

    /// <summary>
    /// The button items that will be turned into the correct button widgets and displayed in the toolbar.
    /// </summary>
    public IReadOnlyList<ContextMenuButtonItem> ButtonItems { get; }

    /// <summary>
    /// Constructs a toolbar with the default children for an editable text; if there are no suggestions, the toolbar
    /// has no children.
    /// </summary>
    public static SpellCheckSuggestionsToolbar EditableText(
        EditableText.EditableTextState editableTextState,
        Key? key = null)
    {
        return new SpellCheckSuggestionsToolbar(
            anchor: GetToolbarAnchor(editableTextState.ContextMenuAnchors),
            buttonItems: BuildButtonItems(editableTextState) ?? [],
            key: key);
    }

    /// <summary>
    /// Builds the button items for the toolbar based on the available spell check suggestions.
    /// </summary>
    public static IReadOnlyList<ContextMenuButtonItem>? BuildButtonItems(
        EditableText.EditableTextState editableTextState)
    {
        // Determine if composing region is misspelled.
        SuggestionSpan? spanAtCursorIndex = editableTextState.FindSuggestionSpanAtCursorIndex(
            editableTextState.CurrentTextEditingValue.Selection.BaseOffset);
        if (spanAtCursorIndex is null)
        {
            return null;
        }

        var buttonItems = new List<ContextMenuButtonItem>();

        // Build suggestion buttons.
        foreach (string suggestion in spanAtCursorIndex.Suggestions.Take(MaxSuggestions))
        {
            buttonItems.Add(new ContextMenuButtonItem(
                onPressed: () =>
                {
                    if (!editableTextState.Mounted)
                    {
                        return;
                    }

                    ReplaceText(editableTextState, suggestion, spanAtCursorIndex.Range);
                },
                label: suggestion));
        }

        // Build delete button.
        buttonItems.Add(new ContextMenuButtonItem(
            onPressed: () =>
            {
                if (!editableTextState.Mounted)
                {
                    return;
                }

                ReplaceText(editableTextState, string.Empty, editableTextState.CurrentTextEditingValue.Composing);
            },
            type: ContextMenuButtonType.Delete));

        return buttonItems;
    }

    private static void ReplaceText(
        EditableText.EditableTextState editableTextState,
        string text,
        TextRange replacementRange)
    {
        // Replacement cannot be performed if the text is read only or obscured.
        DebugAssertions.Assert(!editableTextState.Widget.ReadOnly && !editableTextState.Widget.ObscureText);

        TextEditingValue newValue = editableTextState.TextEditingValue.Replaced(replacementRange, text);
        editableTextState.UserUpdateTextEditingValue(newValue, SelectionChangedCause.Toolbar);

        // Schedule a call to BringIntoView() after renderEditable updates.
        SchedulerBinding.Instance.AddPostFrameCallback(
            _ =>
            {
                if (editableTextState.Mounted)
                {
                    editableTextState.BringIntoView(editableTextState.TextEditingValue.Selection.Extent);
                }
            },
            debugLabel: "SpellCheckerSuggestionsToolbar.bringIntoView");
        editableTextState.HideToolbar();
    }

    /// <summary>Determines the Offset that the toolbar will be anchored to.</summary>
    public static Offset GetToolbarAnchor(TextSelectionToolbarAnchors anchors)
    {
        // Since this will be positioned below the anchor point, use the secondary anchor by default.
        return anchors.SecondaryAnchor ?? anchors.PrimaryAnchor;
    }

    /// Builds the toolbar buttons based on the button items.
    private List<Widget> BuildToolbarButtons(BuildContext context)
    {
        return ButtonItems.Select(buttonItem =>
        {
            var button = new TextSelectionToolbarTextButton(
                padding: EdgeInsets.FromLTRB(20.0, 0.0, 0.0, 0.0),
                onPressed: buttonItem.OnPressed,
                alignment: Alignment.CenterLeft,
                child: new Text(
                    AdaptiveTextSelectionToolbar.GetButtonLabel(context, buttonItem),
                    style: buttonItem.Type == ContextMenuButtonType.Delete
                        ? new TextStyle(Color: Colors.Blue)
                        : null));

            if (buttonItem.Type != ContextMenuButtonType.Delete)
            {
                return (Widget)button;
            }

            return new DecoratedBox(
                decoration: new BoxDecoration(
                    Border: new Border(top: new BorderSide(color: Colors.Grey))),
                child: button);
        }).ToList();
    }

    public override Widget Build(BuildContext context)
    {
        if (ButtonItems.Count == 0)
        {
            return SizedBox.Shrink();
        }

        // Adjust toolbar height if needed.
        double spellCheckSuggestionsToolbarHeight = DefaultToolbarHeight - (48.0 * (4 - ButtonItems.Count));
        // Incorporate the padding distance between the content and toolbar.
        MediaQueryData mediaQueryData = MediaQuery.Of(context);
        double softKeyboardViewInsetsBottom = mediaQueryData.ViewInsets.Bottom;
        const double screenPadding = TextSelectionToolbar.ToolbarScreenPadding;
        double paddingAbove = mediaQueryData.Padding.Top + screenPadding;
        // Makes up for the Padding.
        var localAdjustment = new Offset(screenPadding, paddingAbove);

        return new Padding(
            EdgeInsets.FromLTRB(
                screenPadding,
                paddingAbove,
                screenPadding,
                screenPadding + softKeyboardViewInsetsBottom),
            new CustomSingleChildLayout(
                new SpellCheckSuggestionsToolbarLayoutDelegate(anchor: Anchor - localAdjustment),
                new AnimatedSize(
                    // This duration was eyeballed on a Pixel 2 emulator running Android API 28 for the Material
                    // TextSelectionToolbar.
                    duration: TimeSpan.FromMilliseconds(140),
                    child: new SpellCheckSuggestionsToolbarContainer(
                        height: spellCheckSuggestionsToolbarHeight,
                        children: BuildToolbarButtons(context)))));
    }
}

/// The Material-styled toolbar outline for the spell check suggestions toolbar.
internal sealed class SpellCheckSuggestionsToolbarContainer : StatelessWidget
{
    public SpellCheckSuggestionsToolbarContainer(double height, IReadOnlyList<Widget> children)
    {
        Height = height;
        Children = children;
    }

    public double Height { get; }

    public IReadOnlyList<Widget> Children { get; }

    public override Widget Build(BuildContext context)
    {
        return new Material(
            // This elevation was eyeballed on a Pixel 4 emulator running Android API 31 for the
            // SpellCheckSuggestionsToolbar.
            elevation: 2.0,
            type: MaterialType.Card,
            child: new SizedBox(
                // This width was eyeballed on a Pixel 4 emulator running Android API 31 for the
                // SpellCheckSuggestionsToolbar.
                width: 165.0,
                height: Height,
                child: new Column(
                    mainAxisSize: MainAxisSize.Min,
                    crossAxisAlignment: CrossAxisAlignment.Stretch,
                    children: Children)));
    }
}
