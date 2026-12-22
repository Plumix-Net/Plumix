using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/spell_check_suggestions_toolbar_layout_delegate.dart

/// <summary>
/// Positions the toolbar below <see cref="Anchor"/> or adjusts it higher to fit above the bottom view insets, if
/// applicable.
/// </summary>
public sealed class SpellCheckSuggestionsToolbarLayoutDelegate : SingleChildLayoutDelegate
{
    public SpellCheckSuggestionsToolbarLayoutDelegate(Offset anchor)
    {
        Anchor = anchor;
    }

    public Offset Anchor { get; }

    public override BoxConstraints GetConstraintsForChild(BoxConstraints constraints) => constraints.Loosen();

    public override Offset GetPositionForChild(Size size, Size childSize)
    {
        return new Offset(
            TextSelectionToolbarLayoutDelegate.CenterOn(Anchor.Dx, childSize.Width, size.Width),
            Anchor.Dy + childSize.Height > size.Height
                ? size.Height - childSize.Height
                : Anchor.Dy);
    }

    public override bool ShouldRelayout(SingleChildLayoutDelegate oldDelegate)
    {
        return oldDelegate is not SpellCheckSuggestionsToolbarLayoutDelegate oldToolbarDelegate
               || oldToolbarDelegate.Anchor != Anchor;
    }
}
