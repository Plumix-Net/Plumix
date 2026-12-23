using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/rendering/annotated_region_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RenderingAnnotatedRegionUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "X find finds the first value in a OffsetLayer when sized")]
    public void FindsTheFirstValueInAOffsetLayerWhenSized()
    {
        var containerLayer = new ContainerLayer();
        List<OffsetLayer> layers =
        [
            new OffsetLayer(),
            new OffsetLayer(offset: new Offset(0.0, 100.0)),
            new OffsetLayer(offset: new Offset(0.0, 200.0)),
        ];
        int i = 0;
        foreach (var layer in layers)
        {
            layer.Append(new AnnotatedRegionLayer<int>(i, size: new Size(200.0, 100.0)));
            containerLayer.Append(layer);
            i += 1;
        }

        Assert.Equal(0, containerLayer.Find<int>(new Offset(0.0, 1.0)));
        Assert.Equal(1, containerLayer.Find<int>(new Offset(0.0, 101.0)));
        Assert.Equal(2, containerLayer.Find<int>(new Offset(0.0, 201.0)));
    }

    [Fact(DisplayName = "X find finds a value within the clip in a ClipRectLayer")]
    public void FindsAValueWithinTheClipInAClipRectLayer()
    {
        var containerLayer = new ContainerLayer();
        List<ClipRectLayer> layers =
        [
            new ClipRectLayer(Rect.FromLTRB(0.0, 0.0, 100.0, 100.0)),
            new ClipRectLayer(Rect.FromLTRB(0.0, 100.0, 100.0, 200.0)),
            new ClipRectLayer(Rect.FromLTRB(0.0, 200.0, 100.0, 300.0)),
        ];
        int i = 0;
        foreach (var layer in layers)
        {
            layer.Append(new AnnotatedRegionLayer<int>(i));
            containerLayer.Append(layer);
            i += 1;
        }

        Assert.Equal(0, containerLayer.Find<int>(new Offset(0.0, 1.0)));
        Assert.Equal(1, containerLayer.Find<int>(new Offset(0.0, 101.0)));
        Assert.Equal(2, containerLayer.Find<int>(new Offset(0.0, 201.0)));
    }

    [Fact(DisplayName = "X find finds a value within the clip in a ClipRRectLayer")]
    public void FindsAValueWithinTheClipInAClipRRectLayer()
    {
        var containerLayer = new ContainerLayer();
        List<ClipRRectLayer> layers =
        [
            new ClipRRectLayer(RRect.FromLTRBR(0.0, 0.0, 100.0, 100.0, Radius.Circular(4.0))),
            new ClipRRectLayer(RRect.FromLTRBR(0.0, 100.0, 100.0, 200.0, Radius.Circular(4.0))),
            new ClipRRectLayer(RRect.FromLTRBR(0.0, 200.0, 100.0, 300.0, Radius.Circular(4.0))),
        ];
        int i = 0;
        foreach (var layer in layers)
        {
            layer.Append(new AnnotatedRegionLayer<int>(i));
            containerLayer.Append(layer);
            i += 1;
        }

        Assert.Equal(0, containerLayer.Find<int>(new Offset(5.0, 5.0)));
        Assert.Equal(1, containerLayer.Find<int>(new Offset(5.0, 105.0)));
        Assert.Equal(2, containerLayer.Find<int>(new Offset(5.0, 205.0)));
    }

    [Fact(DisplayName = "X find finds a value under a TransformLayer")]
    public void FindsAValueUnderATransformLayer()
    {
        var transform = new Matrix4(
            2.625,
            0.0,
            0.0,
            0.0,
            0.0,
            2.625,
            0.0,
            0.0,
            0.0,
            0.0,
            1.0,
            0.0,
            0.0,
            0.0,
            0.0,
            1.0);
        var transformLayer = new TransformLayer(transform: transform);
        List<OffsetLayer> layers =
        [
            new OffsetLayer(),
            new OffsetLayer(offset: new Offset(0.0, 100.0)),
            new OffsetLayer(offset: new Offset(0.0, 200.0)),
        ];
        int i = 0;
        foreach (var layer in layers)
        {
            var annotatedRegionLayer = new AnnotatedRegionLayer<int>(i, size: new Size(100.0, 100.0));
            layer.Append(annotatedRegionLayer);
            transformLayer.Append(layer);
            i += 1;
        }

        Assert.Equal(0, transformLayer.Find<int>(new Offset(0.0, 100.0)));
        Assert.Equal(0, transformLayer.Find<int>(new Offset(0.0, 200.0)));
        Assert.Equal(1, transformLayer.Find<int>(new Offset(0.0, 270.0)));
        Assert.Equal(1, transformLayer.Find<int>(new Offset(0.0, 400.0)));
        Assert.Equal(2, transformLayer.Find<int>(new Offset(0.0, 530.0)));
    }

    [Fact(DisplayName = "X find looks for child AnnotatedRegions before parents")]
    public void LooksForChildAnnotatedRegionsBeforeParents()
    {
        var parent = new AnnotatedRegionLayer<int>(1);
        var child = new AnnotatedRegionLayer<int>(2);
        var layer = new ContainerLayer();
        parent.Append(child);
        layer.Append(parent);

        Assert.Equal(2, parent.Find<int>(Offset.Zero));
    }

    [Fact(DisplayName = "X find looks for correct type")]
    public void LooksForCorrectType()
    {
        var child1 = new AnnotatedRegionLayer<int>(1);
        var child2 = new AnnotatedRegionLayer<string>("hello");
        var layer = new ContainerLayer();
        layer.Append(child2);
        layer.Append(child1);

        Assert.Equal("hello", layer.Find<string>(Offset.Zero));
    }

    [Fact(DisplayName = "X find does not clip Layer.find on an AnnotatedRegion with an unrelated type")]
    public void DoesNotClipLayerFindOnAnAnnotatedRegionWithAnUnrelatedType()
    {
        var child = new AnnotatedRegionLayer<int>(1);
        var parent = new AnnotatedRegionLayer<string>("hello", size: new Size(10.0, 10.0));
        var layer = new ContainerLayer();
        parent.Append(child);
        layer.Append(parent);

        Assert.Equal(1, layer.Find<int>(new Offset(100.0, 100.0)));
    }

    [Fact(DisplayName = "X find handles non-invertible transforms")]
    public void HandlesNonInvertibleTransforms()
    {
        var child = new AnnotatedRegionLayer<int>(1);
        var parent = new TransformLayer(transform: Matrix4.Diagonal3Values(0.0, 1.0, 1.0));
        parent.Append(child);

        Assert.Equal(0, parent.Find<int>(Offset.Zero)); // `default`: Dart\'s null

        parent.Transform = Matrix4.Diagonal3Values(1.0, 1.0, 1.0);

        Assert.Equal(1, parent.Find<int>(Offset.Zero));
    }

    [Fact(DisplayName = "X findAllAnnotations finds the first value in a OffsetLayer when sized")]
    public void XFindAllAnnotationsFindsTheFirstValueInAOffsetLayerWhenSized()
    {
        var containerLayer = new ContainerLayer();
        List<OffsetLayer> layers =
        [
            new OffsetLayer(),
            new OffsetLayer(offset: new Offset(0.0, 100.0)),
            new OffsetLayer(offset: new Offset(0.0, 200.0)),
        ];
        int i = 0;
        foreach (var layer in layers)
        {
            layer.Append(new AnnotatedRegionLayer<int>(i, size: new Size(200.0, 100.0)));
            containerLayer.Append(layer);
            i += 1;
        }

        Assert.Equal((int[])[0], containerLayer.FindAllAnnotations<int>(new Offset(0.0, 1.0)).Annotations.ToList());
        Assert.Equal((int[])[1], containerLayer.FindAllAnnotations<int>(new Offset(0.0, 101.0)).Annotations.ToList());
        Assert.Equal((int[])[2], containerLayer.FindAllAnnotations<int>(new Offset(0.0, 201.0)).Annotations.ToList());
    }

    [Fact(DisplayName = "X findAllAnnotations finds a value within the clip in a ClipRectLayer")]
    public void XFindAllAnnotationsFindsAValueWithinTheClipInAClipRectLayer()
    {
        var containerLayer = new ContainerLayer();
        List<ClipRectLayer> layers =
        [
            new ClipRectLayer(Rect.FromLTRB(0.0, 0.0, 100.0, 100.0)),
            new ClipRectLayer(Rect.FromLTRB(0.0, 100.0, 100.0, 200.0)),
            new ClipRectLayer(Rect.FromLTRB(0.0, 200.0, 100.0, 300.0)),
        ];
        int i = 0;
        foreach (var layer in layers)
        {
            layer.Append(new AnnotatedRegionLayer<int>(i));
            containerLayer.Append(layer);
            i += 1;
        }

        Assert.Equal((int[])[0], containerLayer.FindAllAnnotations<int>(new Offset(0.0, 1.0)).Annotations.ToList());
        Assert.Equal((int[])[1], containerLayer.FindAllAnnotations<int>(new Offset(0.0, 101.0)).Annotations.ToList());
        Assert.Equal((int[])[2], containerLayer.FindAllAnnotations<int>(new Offset(0.0, 201.0)).Annotations.ToList());
    }

    [Fact(DisplayName = "X findAllAnnotations finds a value within the clip in a ClipRRectLayer")]
    public void XFindAllAnnotationsFindsAValueWithinTheClipInAClipRRectLayer()
    {
        var containerLayer = new ContainerLayer();
        List<ClipRRectLayer> layers =
        [
            new ClipRRectLayer(RRect.FromLTRBR(0.0, 0.0, 100.0, 100.0, Radius.Circular(4.0))),
            new ClipRRectLayer(RRect.FromLTRBR(0.0, 100.0, 100.0, 200.0, Radius.Circular(4.0))),
            new ClipRRectLayer(RRect.FromLTRBR(0.0, 200.0, 100.0, 300.0, Radius.Circular(4.0))),
        ];
        int i = 0;
        foreach (var layer in layers)
        {
            layer.Append(new AnnotatedRegionLayer<int>(i));
            containerLayer.Append(layer);
            i += 1;
        }

        Assert.Equal((int[])[0], containerLayer.FindAllAnnotations<int>(new Offset(5.0, 5.0)).Annotations.ToList());
        Assert.Equal((int[])[1], containerLayer.FindAllAnnotations<int>(new Offset(5.0, 105.0)).Annotations.ToList());
        Assert.Equal((int[])[2], containerLayer.FindAllAnnotations<int>(new Offset(5.0, 205.0)).Annotations.ToList());
    }

    [Fact(DisplayName = "X findAllAnnotations finds a value under a TransformLayer")]
    public void XFindAllAnnotationsFindsAValueUnderATransformLayer()
    {
        var transform = new Matrix4(
            2.625,
            0.0,
            0.0,
            0.0,
            0.0,
            2.625,
            0.0,
            0.0,
            0.0,
            0.0,
            1.0,
            0.0,
            0.0,
            0.0,
            0.0,
            1.0);
        var transformLayer = new TransformLayer(transform: transform);
        List<OffsetLayer> layers =
        [
            new OffsetLayer(),
            new OffsetLayer(offset: new Offset(0.0, 100.0)),
            new OffsetLayer(offset: new Offset(0.0, 200.0)),
        ];
        int i = 0;
        foreach (var layer in layers)
        {
            var annotatedRegionLayer = new AnnotatedRegionLayer<int>(i, size: new Size(100.0, 100.0));
            layer.Append(annotatedRegionLayer);
            transformLayer.Append(layer);
            i += 1;
        }

        Assert.Equal((int[])[0], transformLayer.FindAllAnnotations<int>(new Offset(0.0, 100.0)).Annotations.ToList());
        Assert.Equal((int[])[0], transformLayer.FindAllAnnotations<int>(new Offset(0.0, 200.0)).Annotations.ToList());
        Assert.Equal((int[])[1], transformLayer.FindAllAnnotations<int>(new Offset(0.0, 270.0)).Annotations.ToList());
        Assert.Equal((int[])[1], transformLayer.FindAllAnnotations<int>(new Offset(0.0, 400.0)).Annotations.ToList());
        Assert.Equal((int[])[2], transformLayer.FindAllAnnotations<int>(new Offset(0.0, 530.0)).Annotations.ToList());
    }

    [Fact(DisplayName = "X findAllAnnotations finds multiple nested, overlapping regions")]
    public void FindsMultipleNestedOverlappingRegions()
    {
        var parent = new ContainerLayer();

        int index = 0;
        List<AnnotatedRegionLayer<int>> layers =
        [
            new AnnotatedRegionLayer<int>(index++, size: new Size(100.0, 100.0)),
            new AnnotatedRegionLayer<int>(index++, size: new Size(100.0, 100.0)),
        ];
        foreach (ContainerLayer layer in layers)
        {
            var annotatedRegionLayer = new AnnotatedRegionLayer<int>(index++, size: new Size(100.0, 100.0));
            layer.Append(annotatedRegionLayer);
            parent.Append(layer);
        }

        Assert.Equal((int[])[3, 1, 2, 0], parent.FindAllAnnotations<int>(Offset.Zero).Annotations.ToList());
    }

    [Fact(DisplayName = "X findAllAnnotations looks for child AnnotatedRegions before parents")]
    public void XFindAllAnnotationsLooksForChildAnnotatedRegionsBeforeParents()
    {
        var parent = new AnnotatedRegionLayer<int>(1);
        var child1 = new AnnotatedRegionLayer<int>(2);
        var child2 = new AnnotatedRegionLayer<int>(3);
        var child3 = new AnnotatedRegionLayer<int>(4);
        var layer = new ContainerLayer();
        parent.Append(child1);
        parent.Append(child2);
        parent.Append(child3);
        layer.Append(parent);

        Assert.Equal((int[])[4, 3, 2, 1], parent.FindAllAnnotations<int>(Offset.Zero).Annotations.ToList());
    }

    [Fact(DisplayName = "X findAllAnnotations looks for correct type")]
    public void XFindAllAnnotationsLooksForCorrectType()
    {
        var child1 = new AnnotatedRegionLayer<int>(1);
        var child2 = new AnnotatedRegionLayer<string>("hello");
        var layer = new ContainerLayer();
        layer.Append(child2);
        layer.Append(child1);

        Assert.Equal((string[])["hello"], layer.FindAllAnnotations<string>(Offset.Zero).Annotations.ToList());
    }

    [Fact(DisplayName = "X findAllAnnotations does not clip Layer.find on an AnnotatedRegion with an unrelated type")]
    public void XFindAllAnnotationsDoesNotClipLayerFindOnAnAnnotatedRegionWithAnUnrelatedType()
    {
        var child = new AnnotatedRegionLayer<int>(1);
        var parent = new AnnotatedRegionLayer<string>("hello", size: new Size(10.0, 10.0));
        var layer = new ContainerLayer();
        parent.Append(child);
        layer.Append(parent);

        Assert.Equal((int[])[1], layer.FindAllAnnotations<int>(new Offset(100.0, 100.0)).Annotations.ToList());
    }

    [Fact(DisplayName = "X findAllAnnotations handles non-invertible transforms")]
    public void XFindAllAnnotationsHandlesNonInvertibleTransforms()
    {
        var child = new AnnotatedRegionLayer<int>(1);
        var parent = new TransformLayer(transform: Matrix4.Diagonal3Values(0.0, 1.0, 1.0));
        parent.Append(child);

        Assert.Equal((int[])[], parent.FindAllAnnotations<int>(Offset.Zero).Annotations.ToList());

        parent.Transform = Matrix4.Diagonal3Values(1.0, 1.0, 1.0);

        Assert.Equal((int[])[1], parent.FindAllAnnotations<int>(Offset.Zero).Annotations.ToList());
    }
}
