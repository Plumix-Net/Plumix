using Plumix.Foundation;
using Plumix.Painting;
using Plumix.UI;

// Dart parity source: flutter/packages/flutter/lib/src/rendering/paragraph.dart

namespace Plumix.Rendering;

/// Parent data used by [RenderParagraph] to position its inline children.
public class TextParentData : ParentData, IContainerParentDataMixin<RenderBox>
{
    private readonly ContainerParentDataMixin<RenderBox> _container = new();

    /// The offset at which to paint the child in the parent's coordinate system.
    ///
    /// A `null` value indicates this inline widget is not laid out. For instance,
    /// when the inline widget has never been laid out, or the inline widget is
    /// ellipsized away.
    public Offset? Offset { get; internal set; }

    /// The [PlaceholderSpan] associated with this render child.
    ///
    /// This field is usually set by a [ParentDataWidget], and is typically not
    /// null when `PerformLayout` is called.
    public PlaceholderSpan? Span { get; set; }

    public RenderBox? previousSibling
    {
        get => _container.previousSibling;
        set => _container.previousSibling = value;
    }

    public RenderBox? nextSibling
    {
        get => _container.nextSibling;
        set => _container.nextSibling = value;
    }

    /// <inheritdoc />
    public override void Detach()
    {
        Span = null;
        Offset = null;
        _container.Detach();
        base.Detach();
    }

    public override string ToString()
    {
        return $"widget: {Span?.ToString() ?? "null"}, {(Offset is null ? "not laid out" : $"offset: {Offset}")}";
    }
}

/// Used by the [RenderParagraph] and [RenderEditable] to map its rendering children to their
/// corresponding semantics nodes.
///
/// The [RichText] and [EditableText] use this tag to mark the semantics nodes of their
/// [PlaceholderSpan]s' children.
public class PlaceholderSpanIndexSemanticsTag : SemanticsTag
{
    /// Creates a semantics tag with the input `index`.
    ///
    /// Different [PlaceholderSpanIndexSemanticsTag]s with the same `index` are consider the same.
    public PlaceholderSpanIndexSemanticsTag(int index)
        : base($"PlaceholderSpanIndexSemanticsTag({index})")
    {
        Index = index;
    }

    /// The index of this tag.
    public int Index { get; }

    public override bool Equals(object? obj) => obj is PlaceholderSpanIndexSemanticsTag other && other.Index == Index;

    public override int GetHashCode() => HashCode.Combine(typeof(PlaceholderSpanIndexSemanticsTag), Index);
}

/// Useful default behaviors for boxes whose children are inline placeholders
/// inside a paragraph.
///
/// Ported from Flutter's `RenderInlineChildrenContainerDefaults` mixin, which
/// C# expresses as static helpers over the child list.
public static class RenderInlineChildrenContainerDefaults
{
    /// Computes the [PlaceholderDimensions] for the given `child`.
    private static PlaceholderDimensions LayoutChild(
        RenderBox child,
        BoxConstraints childConstraints,
        Func<RenderBox, BoxConstraints, Size> layoutChild,
        Func<RenderBox, BoxConstraints, TextBaseline, double?> getBaseline)
    {
        PlaceholderSpan? span = (child.parentData as TextParentData)?.Span;
        if (span is null)
        {
            return PlaceholderDimensions.Empty;
        }

        return new PlaceholderDimensions(
            size: layoutChild(child, childConstraints),
            alignment: span.Alignment,
            baseline: span.Baseline,
            baselineOffset: span.Alignment == PlaceholderAlignment.Baseline
                ? getBaseline(child, childConstraints, span.Baseline ?? TextBaseline.Alphabetic)
                : null);
    }

    /// Computes the [PlaceholderDimensions] for every inline child.
    ///
    /// Sizes the given inline children with the maximum width of the paragraph;
    /// their height is left unconstrained, so an inline child may be taller than
    /// the paragraph.
    public static List<PlaceholderDimensions> LayoutInlineChildren(
        IReadOnlyList<RenderBox> children,
        double maxWidth,
        Func<RenderBox, BoxConstraints, Size> layoutChild,
        Func<RenderBox, BoxConstraints, TextBaseline, double?> getChildBaseline)
    {
        if (children.Count == 0)
        {
            return [];
        }

        var constraints = new BoxConstraints(MaxWidth: maxWidth);
        var dimensions = new List<PlaceholderDimensions>(children.Count);
        foreach (RenderBox child in children)
        {
            dimensions.Add(LayoutChild(child, constraints, layoutChild, getChildBaseline));
        }

        return dimensions;
    }

    /// Positions each inline child according to the corresponding laid-out box.
    ///
    /// Children that have no corresponding box, because they were truncated away,
    /// get a null offset.
    public static void PositionInlineChildren(
        RenderBox parent,
        IReadOnlyList<RenderBox> children,
        IReadOnlyList<TextBox> boxes)
    {
        if (boxes.Count > children.Count)
        {
            if (Constants.KDebugMode)
            {
                throw new FlutterError(
                [
                    new ErrorSummary("Invalid number of boxes provided to positionInlineChildren."),
                    new ErrorDescription(
                        $"The number of boxes ({boxes.Count}) exceeds the number of child render objects "
                        + $"({children.Count}). Each box corresponds to a child, but there are not enough children "
                        + "to position all boxes."),
                    new ErrorHint(
                        "This error typically occurs when a custom InlineSpan implementation returns a list of boxes "
                        + "that is longer than the number of inline children. Ensure that the number of boxes returned "
                        + "by `computeLineMetrics` or similar methods does not exceed the number of children."),
                    new DiagnosticsProperty<RenderObject>(
                        "The RenderParagraph receiving the boxes",
                        parent,
                        style: DiagnosticsTreeStyle.ErrorProperty),
                ]);
            }
        }

        for (int index = 0; index < children.Count; index += 1)
        {
            RequireParentData(children[index]).Offset = index < boxes.Count
                ? new Offset(boxes[index].Left, boxes[index].Top)
                : null;
        }
    }

    /// Paints the inline children in layout order, stopping at the first child
    /// that has no offset.
    public static void PaintInlineChildren(
        IReadOnlyList<RenderBox> children,
        PaintingContext context,
        Offset offset)
    {
        foreach (RenderBox child in children)
        {
            Offset? childOffset = RequireParentData(child).Offset;
            if (childOffset is null)
            {
                return;
            }

            context.PaintChild(child, childOffset.Value + offset);
        }
    }

    /// Hit tests the inline children in layout order, stopping at the first child
    /// that has no offset.
    public static bool HitTestInlineChildren(
        IReadOnlyList<RenderBox> children,
        BoxHitTestResult result,
        Offset position)
    {
        foreach (RenderBox child in children)
        {
            Offset? childOffset = RequireParentData(child).Offset;
            if (childOffset is null)
            {
                return false;
            }

            RenderBox localChild = child;
            bool isHit = result.AddWithPaintOffset(
                childOffset.Value,
                position,
                (hitResult, transformed) => localChild.HitTest(hitResult, transformed));
            if (isHit)
            {
                return true;
            }
        }

        return false;
    }

    /// Applies the transform that would be applied when painting the given child to the given
    /// matrix: the child's inline offset, or a zero matrix when the child was not laid out.
    ///
    /// Dart's `RenderInlineChildrenContainerDefaults.defaultApplyPaintTransform`.
    public static void DefaultApplyPaintTransform(RenderBox child, Matrix4 transform)
    {
        Offset? offset = RequireParentData(child).Offset;
        if (offset is null)
        {
            transform.SetZero();
        }
        else
        {
            transform.TranslateByDouble(offset.Value.Dx, offset.Value.Dy, 0.0, 1.0);
        }
    }

    private static TextParentData RequireParentData(RenderBox child)
    {
        return (TextParentData)child.parentData!;
    }
}
