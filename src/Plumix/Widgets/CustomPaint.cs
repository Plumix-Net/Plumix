using Plumix.Foundation;
using Plumix.Rendering;

namespace Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/basic.dart (CustomPaint)

public sealed class CustomPaint : SingleChildRenderObjectWidget
{
    public CustomPaint(
        CustomPainter? painter = null,
        CustomPainter? foregroundPainter = null,
        Size size = default,
        Widget? child = null,
        bool isComplex = false,
        bool willChange = false,
        Key? key = null) : base(child, key)
    {
        System.Diagnostics.Debug.Assert(
            painter is not null || foregroundPainter is not null || (!isComplex && !willChange));
        Painter = painter;
        ForegroundPainter = foregroundPainter;
        Size = size;
        IsComplex = isComplex;
        WillChange = willChange;
    }

    public CustomPainter? Painter { get; }
    public CustomPainter? ForegroundPainter { get; }
    public Size Size { get; }

    /// <summary>Whether the painting is complex enough to benefit from caching.</summary>
    public bool IsComplex { get; }

    /// <summary>
    /// Whether the raster cache should be told that this painting is likely to change in the next frame.
    /// </summary>
    public bool WillChange { get; }

    public override RenderObject CreateRenderObject(BuildContext context) =>
        new RenderCustomPaint(Painter, ForegroundPainter, Size, IsComplex, WillChange);

    public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
    {
        var customPaint = (RenderCustomPaint)renderObject;
        customPaint.Painter = Painter;
        customPaint.ForegroundPainter = ForegroundPainter;
        customPaint.PreferredSize = Size;
        customPaint.IsComplex = IsComplex;
        customPaint.WillChange = WillChange;
    }

    public override void DidUnmountRenderObject(RenderObject renderObject)
    {
        var customPaint = (RenderCustomPaint)renderObject;
        customPaint.Painter = null;
        customPaint.ForegroundPainter = null;
    }
}
