using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using Path = Plumix.UI.Path;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/rendering/debug_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RenderingDebugUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Describe transform control test")]
    public void DescribeTransformControlTest()
    {
        var identity = Matrix4.Identity();
        List<string> description = MatrixUtils.DebugDescribeTransform(identity).ToList();
        Assert.Equal(
            (string[])["[0] 1.0,0.0,0.0,0.0", "[1] 0.0,1.0,0.0,0.0", "[2] 0.0,0.0,1.0,0.0", "[3] 0.0,0.0,0.0,1.0"],
            description);
    }

    [DebugOnlyFact(DisplayName = "transform property test")]
    public void TransformPropertyTest()
    {
        var transform = Matrix4.Diagonal3(Vector3.All(2.0));
        var simple = new TransformProperty("transform", transform);
        Assert.Equal("transform", simple.Name);
        Assert.Same(transform, simple.Value);
        Assert.Equal(
            "transform:\n"
                + "  [0] 2.0,0.0,0.0,0.0\n"
                + "  [1] 0.0,2.0,0.0,0.0\n"
                + "  [2] 0.0,0.0,2.0,0.0\n"
                + "  [3] 0.0,0.0,0.0,1.0",
            simple.ToString(parentConfiguration: TextTreeConfigurations.Sparse));
        Assert.Equal(
            "transform: [2.0,0.0,0.0,0.0; 0.0,2.0,0.0,0.0; 0.0,0.0,2.0,0.0; 0.0,0.0,0.0,1.0]",
            simple.ToString(parentConfiguration: TextTreeConfigurations.SingleLine));

        var nullProperty = new TransformProperty("transform", null);
        Assert.Equal("transform", nullProperty.Name);
        Assert.Null(nullProperty.Value);
        Assert.Equal("transform: null", nullProperty.ToString());

        var hideNull = new TransformProperty("transform", null, defaultValue: null);
        Assert.Null(hideNull.Value);
        Assert.Equal("transform: null", hideNull.ToString());
    }

    [DebugOnlyFact(DisplayName = "debugPaintPadding")]
    public void DebugPaintPadding()
    {
        PaintAssert.Paints(
            (Canvas canvas) => RenderingDebug.PaintPadding(canvas, Rect.FromLTRB(10.0, 10.0, 20.0, 20.0), null),
            PaintPattern.Paints.Rect(color: new Color(0x90909090)));
        PaintAssert.Paints(
            (Canvas canvas) => RenderingDebug.PaintPadding(
                canvas,
                Rect.FromLTRB(10.0, 10.0, 20.0, 20.0),
                Rect.FromLTRB(11.0, 11.0, 19.0, 19.0)),
            PaintPattern.Paints.Path(color: new Color(0x900090FF)).Path(color: new Color(0xFF0090FF)));
        PaintAssert.Paints(
            (Canvas canvas) => RenderingDebug.PaintPadding(
                canvas,
                Rect.FromLTRB(10.0, 10.0, 20.0, 20.0),
                Rect.FromLTRB(15.0, 15.0, 15.0, 15.0)),
            PaintPattern.Paints.Rect(rect: Rect.FromLTRB(10.0, 10.0, 20.0, 20.0), color: new Color(0x90909090)));
    }

    [DebugOnlyFact(DisplayName = "debugPaintPadding from render objects")]
    public void DebugPaintPaddingFromRenderObjects()
    {
        RenderingDebug.PaintSizeEnabled = true;
        RenderSliver s = null!;
        RenderBox b = null!;
        var root = new RenderViewport(
            crossAxisDirection: AxisDirection.Right,
            offset: ViewportOffset.Zero(),
            children:
            [
                s = new RenderSliverPadding(
                    padding: EdgeInsets.All(10.0),
                    child: new RenderSliverToBoxAdapter(child: b = new RenderPadding(padding: EdgeInsets.All(10.0)))),
            ]);
        Layout(root);
        PaintAssert.Paints(
            (context, offset) => InvokeProtected(b, "DebugPaint", context, offset),
            PaintPattern.Paints.Rect(color: new Color(0xFF00FFFF)).Rect(color: new Color(0x90909090)));
        PaintAssert.DoesNotPaint(
            (context, offset) => InvokeProtected(b, "DebugPaint", context, offset), PaintPattern.Paints.Path());
        PaintAssert.Paints(
            (context, offset) => InvokeProtected(s, "DebugPaint", context, offset),
            PaintPattern.Paints
                .Circle(hasMaskFilter: true)
                .Line(hasMaskFilter: true)
                .Path(hasMaskFilter: true)
                .Path(hasMaskFilter: true)
                .Path(color: new Color(0x900090FF))
                .Path(color: new Color(0xFF0090FF)));
        PaintAssert.DoesNotPaint(
            (context, offset) => InvokeProtected(s, "DebugPaint", context, offset), PaintPattern.Paints.Rect());
        RenderingDebug.PaintSizeEnabled = false;
    }

    [DebugOnlyFact(DisplayName = "debugPaintPadding from render objects")]
    public void DebugPaintPaddingFromRenderObjects2()
    {
        RenderingDebug.PaintSizeEnabled = true;
        RenderSliver s = null!;
        RenderBox b = new RenderPadding(
            padding: EdgeInsets.All(10.0),
            child: new RenderViewport(
                crossAxisDirection: AxisDirection.Right,
                offset: ViewportOffset.Zero(),
                children: [s = new RenderSliverPadding(padding: EdgeInsets.All(10.0))]));
        Layout(b);
        PaintAssert.Paints((context, offset) =>
            InvokeProtected(s, "DebugPaint", context, offset), PaintPattern.Paints.Rect(color: new Color(0x90909090)));
        PaintAssert.DoesNotPaint(
            (context, offset) => InvokeProtected(s, "DebugPaint", context, offset),
            PaintPattern.Paints
                .Circle(hasMaskFilter: true)
                .Line(hasMaskFilter: true)
                .Path(hasMaskFilter: true)
                .Path(hasMaskFilter: true)
                .Path(color: new Color(0x900090FF))
                .Path(color: new Color(0xFF0090FF)));
        PaintAssert.Paints(
            (context, offset) => InvokeProtected(b, "DebugPaint", context, offset),
            PaintPattern.Paints
                .Rect(color: new Color(0xFF00FFFF))
                .Path(color: new Color(0x900090FF))
                .Path(color: new Color(0xFF0090FF)));
        PaintAssert.DoesNotPaint((context, offset) =>
            InvokeProtected(b, "DebugPaint", context, offset), PaintPattern.Paints.Rect(color: new Color(0x90909090)));
        RenderingDebug.PaintSizeEnabled = false;
    }

    [Fact(DisplayName = "debugPaintPadding from render objects with inverted direction vertical")]
    public void DebugPaintPaddingFromRenderObjectsWithInvertedDirectionVertical()
    {
        RenderingDebug.PaintSizeEnabled = true;
        RenderSliver s = null!;
        var root = new RenderViewport(
            axisDirection: AxisDirection.Up,
            crossAxisDirection: AxisDirection.Right,
            offset: ViewportOffset.Zero(),
            children:
            [
                s = new RenderSliverPadding(
                    padding: EdgeInsets.All(10.0),
                    child: new RenderSliverToBoxAdapter(child: new RenderPadding(padding: EdgeInsets.All(10.0)))),
            ]);
        Layout(root);
        var context = new PaintingContext(new ContainerLayer(), Rect.FromLTRB(0.0, 0.0, 800.0, 600.0));
        InvokeProtected(s, "DebugPaint", context, new Offset(0.0, 500.0));
        RenderingDebug.PaintSizeEnabled = false;
    }

    [Fact(DisplayName = "debugPaintPadding from render objects with inverted direction horizontal")]
    public void DebugPaintPaddingFromRenderObjectsWithInvertedDirectionHorizontal()
    {
        RenderingDebug.PaintSizeEnabled = true;
        RenderSliver s = null!;
        var root = new RenderViewport(
            axisDirection: AxisDirection.Left,
            crossAxisDirection: AxisDirection.Down,
            offset: ViewportOffset.Zero(),
            children:
            [
                s = new RenderSliverPadding(
                    padding: EdgeInsets.All(10.0),
                    child: new RenderSliverToBoxAdapter(child: new RenderPadding(padding: EdgeInsets.All(10.0)))),
            ]);
        Layout(root);
        var context = new PaintingContext(new ContainerLayer(), Rect.FromLTRB(0.0, 0.0, 800.0, 600.0));
        InvokeProtected(s, "DebugPaint", context, new Offset(0.0, 500.0));
        RenderingDebug.PaintSizeEnabled = false;
    }

    [Fact(DisplayName = "debugDisableOpacity keeps things in the right spot")]
    public void DebugDisableOpacityKeepsThingsInTheRightSpot()
    {
        RenderingDebug.DisableOpacityLayers = true;

        var blackBox = new RenderDecoratedBox(
            decoration: new BoxDecoration(Color: new Color(0xff000000)),
            child: new RenderConstrainedBox(additionalConstraints: BoxConstraints.Tight(Size.Square(20.0))));
        var root = new RenderOpacity(opacity: .5, child: new RenderRepaintBoundary(child: blackBox));
        Layout(root, phase: EnginePhase.CompositingBits);

        var rootLayer = new OffsetLayer();
        var context = new PaintingContext(rootLayer, Rect.FromLTWH(0.0, 0.0, 500.0, 500.0));
        context.PaintChild(root, new Offset(40.0, 40.0));

        var opacityLayer = (OpacityLayer)rootLayer.FirstChild!;
        Assert.Equal(new Offset(40.0, 40.0), opacityLayer.Offset);
        RenderingDebug.DisableOpacityLayers = false;
    }

    [DebugOnlyFact(DisplayName = "debugAssertAllRenderVarsUnset warns when debugProfileLayoutsEnabled set")]
    public void DebugAssertAllRenderVarsUnsetWarnsWhenDebugProfileLayoutsEnabledSet()
    {
        RenderingDebug.ProfileLayoutsEnabled = true;
        Assert.ThrowsAny<FlutterError>(() => RenderingDebug.AssertAllRenderVarsUnset("ERROR"));
        RenderingDebug.ProfileLayoutsEnabled = false;
    }

    [DebugOnlyFact(DisplayName = "debugAssertAllRenderVarsUnset warns when debugDisableClipLayers set")]
    public void DebugAssertAllRenderVarsUnsetWarnsWhenDebugDisableClipLayersSet()
    {
        RenderingDebug.DisableClipLayers = true;
        Assert.ThrowsAny<FlutterError>(() => RenderingDebug.AssertAllRenderVarsUnset("ERROR"));
        RenderingDebug.DisableClipLayers = false;
    }

    [DebugOnlyFact(DisplayName = "debugAssertAllRenderVarsUnset warns when debugDisablePhysicalShapeLayers set")]
    public void DebugAssertAllRenderVarsUnsetWarnsWhenDebugDisablePhysicalShapeLayersSet()
    {
        RenderingDebug.DisablePhysicalShapeLayers = true;
        Assert.ThrowsAny<FlutterError>(() => RenderingDebug.AssertAllRenderVarsUnset("ERROR"));
        RenderingDebug.DisablePhysicalShapeLayers = false;
    }

    [DebugOnlyFact(DisplayName = "debugAssertAllRenderVarsUnset warns when debugDisableOpacityLayers set")]
    public void DebugAssertAllRenderVarsUnsetWarnsWhenDebugDisableOpacityLayersSet()
    {
        RenderingDebug.DisableOpacityLayers = true;
        Assert.ThrowsAny<FlutterError>(() => RenderingDebug.AssertAllRenderVarsUnset("ERROR"));
        RenderingDebug.DisableOpacityLayers = false;
    }

    [DebugOnlyFact(DisplayName = "debugCheckHasBoundedAxis warns for vertical and horizontal axis")]
    public void DebugCheckHasBoundedAxisWarnsForVerticalAndHorizontalAxis()
    {
        Assert.ThrowsAny<FlutterError>(() => RenderingDebug.CheckHasBoundedAxis(
            Axis.Vertical,
            BoxConstraints.Unbounded));
        Assert.ThrowsAny<FlutterError>(() => RenderingDebug.CheckHasBoundedAxis(
            Axis.Horizontal,
            BoxConstraints.Unbounded));
    }
}
