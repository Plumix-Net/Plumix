using System.Collections.Generic;
using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/grid_tile.dart

/// <summary>
/// A tile in a Material grid, with optional content overlaid at its top and bottom edges.
/// </summary>
public sealed class GridTile : StatelessWidget
{
    public GridTile(
        Widget child,
        Widget? header = null,
        Widget? footer = null,
        Key? key = null) : base(key)
    {
        Child = child ?? throw new ArgumentNullException(nameof(child));
        Header = header;
        Footer = footer;
    }

    public Widget? Header { get; }

    public Widget? Footer { get; }

    public Widget Child { get; }

    public override Widget Build(BuildContext context)
    {
        if (Header is null && Footer is null)
        {
            return Child;
        }

        // The child is not positioned so that the Stack can size itself to it along an unbounded axis (e.g.
        // in a horizontally scrolling ListView), where a Stack of only positioned children would try to be
        // infinitely large. Along bounded axes, the child still fills the available space.
        var children = new List<Widget>
        {
            new FillBoundedAxes(child: Child),
        };

        if (Header is not null)
        {
            children.Add(new Positioned(
                left: 0,
                top: 0,
                right: 0,
                child: Header));
        }

        if (Footer is not null)
        {
            children.Add(new Positioned(
                left: 0,
                right: 0,
                bottom: 0,
                child: Footer));
        }

        return new Stack(fit: StackFit.Passthrough, children: children);
    }
}

/// <summary>
/// Dart's <c>_FillBoundedAxes</c>: makes its child as big as the incoming constraints allow along every
/// bounded axis, and lets the child pick its own size along unbounded axes.
/// </summary>
internal sealed class FillBoundedAxes(Widget child) : SingleChildRenderObjectWidget(child)
{
    public override RenderObject CreateRenderObject(BuildContext context) => new RenderFillBoundedAxes();
}

/// <summary>Dart's <c>_RenderFillBoundedAxes</c>.</summary>
internal sealed class RenderFillBoundedAxes : RenderProxyBox
{
    private static BoxConstraints FillBoundedAxes(BoxConstraints constraints)
    {
        return constraints with
        {
            MinWidth = constraints.HasBoundedWidth ? constraints.MaxWidth : constraints.MinWidth,
            MinHeight = constraints.HasBoundedHeight ? constraints.MaxHeight : constraints.MinHeight,
        };
    }

    // The tile used to report zero intrinsic sizes because its child was positioned, which the Stack
    // ignores for intrinsics. Keep doing so.
    protected override double ComputeMinIntrinsicWidth(double height) => 0.0;

    protected override double ComputeMaxIntrinsicWidth(double height) => 0.0;

    protected override double ComputeMinIntrinsicHeight(double width) => 0.0;

    protected override double ComputeMaxIntrinsicHeight(double width) => 0.0;

    protected override Size ComputeDryLayout(BoxConstraints constraints)
    {
        BoxConstraints childConstraints = FillBoundedAxes(constraints);
        if (childConstraints.IsTight)
        {
            return childConstraints.Smallest;
        }

        return constraints.Constrain(Child?.GetDryLayout(childConstraints) ?? childConstraints.Smallest);
    }

    protected override double? ComputeDryBaseline(BoxConstraints constraints, TextBaseline baseline)
    {
        return Child?.GetDryBaseline(FillBoundedAxes(constraints), baseline);
    }

    protected override void PerformLayout()
    {
        BoxConstraints childConstraints = FillBoundedAxes(Constraints);
        if (Child is not { } child)
        {
            Size = Constraints.Constrain(childConstraints.Smallest);
            return;
        }

        child.Layout(childConstraints, parentUsesSize: true);
        Size = Constraints.Constrain(child.Size);
    }
}
