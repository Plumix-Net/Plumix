using Plumix.Foundation;
using Plumix.Rendering;

namespace Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/sliver_layout_builder.dart

/// <summary>The signature of a <see cref="SliverLayoutBuilder"/> builder callback.</summary>
public delegate Widget SliverLayoutWidgetBuilder(BuildContext context, SliverConstraints constraints);

/// <summary>Builds a sliver subtree during layout with the incoming sliver constraints.</summary>
public class SliverLayoutBuilder : ConstrainedLayoutBuilder<SliverConstraints>
{
    public SliverLayoutBuilder(SliverLayoutWidgetBuilder builder, Key? key = null)
        : base(builder is null ? null! : new Func<BuildContext, SliverConstraints, Widget>(builder), key)
    {
    }

    public override RenderObject CreateRenderObject(BuildContext context) => new RenderSliverLayoutBuilder();
}

/// <remarks>Flutter's <c>_RenderSliverLayoutBuilder</c>.</remarks>
internal sealed class RenderSliverLayoutBuilder : RenderProxySliver, IRenderAbstractLayoutBuilder<SliverConstraints>
{
    Action? IRenderAbstractLayoutBuilder<SliverConstraints>.LayoutBuilderCallback { get; set; }

    SliverConstraints IRenderAbstractLayoutBuilder<SliverConstraints>.LayoutInfo => Constraints;

    protected override void PerformLayout()
    {
        RunLayoutCallback();
        Child?.Layout(Constraints, parentUsesSize: true);
        Geometry = Child?.Geometry ?? SliverGeometry.Zero;
    }
}
