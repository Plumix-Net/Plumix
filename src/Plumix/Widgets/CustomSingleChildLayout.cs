using Plumix.Foundation;
using Plumix.Rendering;

namespace Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/basic.dart

/// <summary>Uses a delegate to size and position one child.</summary>
public sealed class CustomSingleChildLayout : SingleChildRenderObjectWidget
{
    public CustomSingleChildLayout(
        SingleChildLayoutDelegate @delegate,
        Widget? child = null,
        Key? key = null) : base(child, key)
    {
        Delegate = @delegate ?? throw new ArgumentNullException(nameof(@delegate));
    }

    public SingleChildLayoutDelegate Delegate { get; }

    public override RenderObject CreateRenderObject(BuildContext context)
    {
        return new RenderCustomSingleChildLayoutBox(Delegate);
    }

    public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
    {
        ((RenderCustomSingleChildLayoutBox)renderObject).Delegate = Delegate;
    }
}
