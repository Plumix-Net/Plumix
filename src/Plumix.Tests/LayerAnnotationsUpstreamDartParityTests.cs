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

// Dart parity source: flutter/packages/flutter/test/rendering/layer_annotations_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class LayerAnnotationsUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "ContainerLayer.findAllAnnotations returns all results from its children")]
    public void ContainerLayerFindAllAnnotationsReturnsAllResultsFromItsChildren()
    {
        Layer root = new Layers(
            new ContainerLayer(),
            children:
            [
                new TestAnnotatedLayer(1, opaque: false),
                new TestAnnotatedLayer(2, opaque: false),
                new TestAnnotatedLayer(3, opaque: false),
            ]).Build();

        ExpectEqualToAnnotationResult(
            [
                new AnnotationEntry<int>(Annotation: 3, LocalPosition: Offset.Zero),
                new AnnotationEntry<int>(Annotation: 2, LocalPosition: Offset.Zero),
                new AnnotationEntry<int>(Annotation: 1, LocalPosition: Offset.Zero),
            ],
            root.FindAllAnnotations<int>(Offset.Zero).Entries.ToList());
    }

    [Fact(DisplayName = "ContainerLayer.find returns the first result from its children")]
    public void ContainerLayerFindReturnsTheFirstResultFromItsChildren()
    {
        Layer root = new Layers(
            new ContainerLayer(),
            children:
            [
                new TestAnnotatedLayer(1, opaque: false),
                new TestAnnotatedLayer(2, opaque: false),
                new TestAnnotatedLayer(3, opaque: false),
            ]).Build();

        int result = root.Find<int>(Offset.Zero)!;
        Assert.Equal(3, result);
    }

    [Fact(DisplayName = "ContainerLayer.findAllAnnotations returns empty result when finding nothing")]
    public void ContainerLayerFindAllAnnotationsReturnsEmptyResultWhenFindingNothing()
    {
        Layer root = new Layers(
            new ContainerLayer(),
            children:
            [
                new TestAnnotatedLayer(1, opaque: false),
                new TestAnnotatedLayer(2, opaque: false),
                new TestAnnotatedLayer(3, opaque: false),
            ]).Build();

        Assert.True(root.FindAllAnnotations<double>(Offset.Zero).Entries.Count() == 0);
    }

    [Fact(DisplayName = "ContainerLayer.find returns null when finding nothing")]
    public void ContainerLayerFindReturnsNullWhenFindingNothing()
    {
        Layer root = new Layers(
            new ContainerLayer(),
            children:
            [
                new TestAnnotatedLayer(1, opaque: false),
                new TestAnnotatedLayer(2, opaque: false),
                new TestAnnotatedLayer(3, opaque: false),
            ]).Build();

        Assert.Equal(0, root.Find<double>(Offset.Zero)); // `default`: Dart\'s null
    }

    [Fact(DisplayName = "ContainerLayer.findAllAnnotations stops at the first opaque child")]
    public void ContainerLayerFindAllAnnotationsStopsAtTheFirstOpaqueChild()
    {
        Layer root = new Layers(
            new ContainerLayer(),
            children:
            [
                new TestAnnotatedLayer(1, opaque: false),
                new TestAnnotatedLayer(2, opaque: true),
                new TestAnnotatedLayer(3, opaque: false),
            ]).Build();

        ExpectEqualToAnnotationResult(
            [
                new AnnotationEntry<int>(Annotation: 3, LocalPosition: Offset.Zero),
                new AnnotationEntry<int>(Annotation: 2, LocalPosition: Offset.Zero),
            ],
            root.FindAllAnnotations<int>(Offset.Zero).Entries.ToList());
    }

    [Fact(DisplayName = "ContainerLayer.findAllAnnotations returns children's opacity (true)")]
    public void ContainerLayerFindAllAnnotationsReturnsChildrensOpacityTrue()
    {
        Layer root = WithBackgroundAnnotation(
            1000,
            new Layers(new ContainerLayer(), children: [new TestAnnotatedLayer(2, opaque: true)]).Build());

        ExpectEqualToAnnotationResult(
            [new AnnotationEntry<int>(Annotation: 2, LocalPosition: Offset.Zero)],
            root.FindAllAnnotations<int>(Offset.Zero).Entries.ToList());
    }

    [Fact(DisplayName = "ContainerLayer.findAllAnnotations returns children's opacity (false)")]
    public void ContainerLayerFindAllAnnotationsReturnsChildrensOpacityFalse()
    {
        Layer root = WithBackgroundAnnotation(
            1000,
            new Layers(new ContainerLayer(), children: [new TestAnnotatedLayer(2, opaque: false)]).Build());

        ExpectEqualToAnnotationResult(
            [
                new AnnotationEntry<int>(Annotation: 2, LocalPosition: Offset.Zero),
                new AnnotationEntry<int>(Annotation: 1000, LocalPosition: Offset.Zero),
            ],
            root.FindAllAnnotations<int>(Offset.Zero).Entries.ToList());
    }

    [Fact(DisplayName = "ContainerLayer.findAllAnnotations returns false as opacity when finding nothing")]
    public void ContainerLayerFindAllAnnotationsReturnsFalseAsOpacityWhenFindingNothing()
    {
        Layer root = WithBackgroundAnnotation(
            1000,
            new Layers(new ContainerLayer(), children: [new TestAnnotatedLayer(2, opaque: false, size: Size.Zero)])
                .Build());

        ExpectEqualToAnnotationResult(
            [new AnnotationEntry<int>(Annotation: 1000, LocalPosition: Offset.Zero)],
            root.FindAllAnnotations<int>(Offset.Zero).Entries.ToList());
    }

    [Fact(DisplayName =
        "AnnotatedRegionLayer.findAllAnnotations should append to the list and return the given opacity "
        + "(false) during a successful hit")]
    public void AnnotatedRegionLayerFindAllAnnotationsShouldAppendToTheListAndReturnTheGivenOpac()
    {
        var position = new Offset(5.0, 5.0);

        Layer root = WithBackgroundAnnotation(
            1000,
            new Layers(new AnnotatedRegionLayer<int>(1), children: [new TestAnnotatedLayer(2, opaque: false)]).Build());

        ExpectEqualToAnnotationResult(
            [
                new AnnotationEntry<int>(Annotation: 2, LocalPosition: position),
                new AnnotationEntry<int>(Annotation: 1, LocalPosition: position),
                new AnnotationEntry<int>(Annotation: 1000, LocalPosition: position),
            ],
            root.FindAllAnnotations<int>(position).Entries.ToList());
    }

    [Fact(DisplayName =
        "AnnotatedRegionLayer.findAllAnnotations should append to the list and return the given opacity "
        + "(true) during a successful hit")]
    public void AnnotatedRegionLayerFindAllAnnotationsShouldAppendToTheListAndReturnTheGivenOpac2()
    {
        var position = new Offset(5.0, 5.0);

        Layer root = WithBackgroundAnnotation(
            1000,
            new Layers(
                new AnnotatedRegionLayer<int>(1, opaque: true),
                children: [new TestAnnotatedLayer(2, opaque: false)]).Build());

        ExpectEqualToAnnotationResult(
            [
                new AnnotationEntry<int>(Annotation: 2, LocalPosition: position),
                new AnnotationEntry<int>(Annotation: 1, LocalPosition: position),
            ],
            root.FindAllAnnotations<int>(position).Entries.ToList());
    }

    [Fact(DisplayName = "AnnotatedRegionLayer.findAllAnnotations has default opacity as false")]
    public void AnnotatedRegionLayerFindAllAnnotationsHasDefaultOpacityAsFalse()
    {
        var position = new Offset(5.0, 5.0);

        Layer root = WithBackgroundAnnotation(
            1000,
            new Layers(new AnnotatedRegionLayer<int>(1), children: [new TestAnnotatedLayer(2, opaque: false)]).Build());

        ExpectEqualToAnnotationResult(
            [
                new AnnotationEntry<int>(Annotation: 2, LocalPosition: position),
                new AnnotationEntry<int>(Annotation: 1, LocalPosition: position),
                new AnnotationEntry<int>(Annotation: 1000, LocalPosition: position),
            ],
            root.FindAllAnnotations<int>(position).Entries.ToList());
    }

    [Fact(DisplayName =
        "AnnotatedRegionLayer.findAllAnnotations should still check children and return children's opacity "
        + "(false) during a failed hit")]
    public void AnnotatedRegionLayerFindAllAnnotationsShouldStillCheckChildrenAndReturnChildrens()
    {
        var position = new Offset(5.0, 5.0);

        Layer root = WithBackgroundAnnotation(
            1000,
            new Layers(
                new AnnotatedRegionLayer<int>(1, opaque: true, size: Size.Zero),
                children: [new TestAnnotatedLayer(2, opaque: false)]).Build());

        ExpectEqualToAnnotationResult(
            [
                new AnnotationEntry<int>(Annotation: 2, LocalPosition: position),
                new AnnotationEntry<int>(Annotation: 1000, LocalPosition: position),
            ],
            root.FindAllAnnotations<int>(position).Entries.ToList());
    }

    [Fact(DisplayName =
        "AnnotatedRegionLayer.findAllAnnotations should still check children and return children's opacity "
        + "(true) during a failed hit")]
    public void AnnotatedRegionLayerFindAllAnnotationsShouldStillCheckChildrenAndReturnChildrens2()
    {
        var position = new Offset(5.0, 5.0);

        Layer root = WithBackgroundAnnotation(
            1000,
            new Layers(
                new AnnotatedRegionLayer<int>(1, size: Size.Zero),
                children: [new TestAnnotatedLayer(2, opaque: true)]).Build());

        ExpectEqualToAnnotationResult(
            [new AnnotationEntry<int>(Annotation: 2, LocalPosition: position)],
            root.FindAllAnnotations<int>(position).Entries.ToList());
    }

    [Fact(DisplayName =
        "AnnotatedRegionLayer.findAllAnnotations should not add to children's opacity during a successful "
        + "hit if it is not opaque")]
    public void AnnotatedRegionLayerFindAllAnnotationsShouldNotAddToChildrensOpacityDuringASucce()
    {
        var position = new Offset(5.0, 5.0);

        Layer root = WithBackgroundAnnotation(
            1000,
            new Layers(new AnnotatedRegionLayer<int>(1), children: [new TestAnnotatedLayer(2, opaque: false)]).Build());

        ExpectEqualToAnnotationResult(
            [
                new AnnotationEntry<int>(Annotation: 2, LocalPosition: position),
                new AnnotationEntry<int>(Annotation: 1, LocalPosition: position),
                new AnnotationEntry<int>(Annotation: 1000, LocalPosition: position),
            ],
            root.FindAllAnnotations<int>(position).Entries.ToList());
    }

    [Fact(DisplayName =
        "AnnotatedRegionLayer.findAllAnnotations should add to children's opacity during a successful hit "
        + "if it is opaque")]
    public void AnnotatedRegionLayerFindAllAnnotationsShouldAddToChildrensOpacityDuringASuccessf()
    {
        var position = new Offset(5.0, 5.0);

        Layer root = WithBackgroundAnnotation(
            1000,
            new Layers(
                new AnnotatedRegionLayer<int>(1, opaque: true),
                children: [new TestAnnotatedLayer(2, opaque: false)]).Build());

        ExpectEqualToAnnotationResult(
            [
                new AnnotationEntry<int>(Annotation: 2, LocalPosition: position),
                new AnnotationEntry<int>(Annotation: 1, LocalPosition: position),
            ],
            root.FindAllAnnotations<int>(position).Entries.ToList());
    }

    [Fact(DisplayName =
        "AnnotatedRegionLayer.findAllAnnotations should clip its annotation using size and offset (positive)")]
    public void AnnotatedRegionLayerFindAllAnnotationsShouldClipItsAnnotationUsingSizeAndOffsetP()
    {
        // The target position would have fallen outside if not for the offset.
        var position = new Offset(100.0, 100.0);

        Layer root = WithBackgroundAnnotation(
            1000,
            new Layers(
                new AnnotatedRegionLayer<int>(1, size: new Size(20.0, 20.0), offset: new Offset(90.0, 90.0)),
                children:
                [
                    new TestAnnotatedLayer(
                        2,
                        opaque: false,
                        offset: new Offset(20.0, 20.0),
                        size: new Size(110.0, 110.0)),
                ]).Build());

        ExpectEqualToAnnotationResult(
            [
                new AnnotationEntry<int>(Annotation: 2, LocalPosition: position),
                new AnnotationEntry<int>(Annotation: 1, LocalPosition: new Offset(10.0, 10.0)),
                new AnnotationEntry<int>(Annotation: 1000, LocalPosition: position),
            ],
            root.FindAllAnnotations<int>(position).Entries.ToList());
    }

    [Fact(DisplayName =
        "AnnotatedRegionLayer.findAllAnnotations should clip its annotation using size and offset (negative)")]
    public void AnnotatedRegionLayerFindAllAnnotationsShouldClipItsAnnotationUsingSizeAndOffsetN()
    {
        // The target position would have fallen inside if not for the offset.
        var position = new Offset(10.0, 10.0);

        Layer root = WithBackgroundAnnotation(
            1000,
            new Layers(
                new AnnotatedRegionLayer<int>(1, size: new Size(20.0, 20.0), offset: new Offset(90.0, 90.0)),
                children: [new TestAnnotatedLayer(2, opaque: false, size: new Size(110.0, 110.0))]).Build());

        ExpectEqualToAnnotationResult(
            [
                new AnnotationEntry<int>(Annotation: 2, LocalPosition: position),
                new AnnotationEntry<int>(Annotation: 1000, LocalPosition: position),
            ],
            root.FindAllAnnotations<int>(position).Entries.ToList());
    }

    private static Layer WithBackgroundAnnotation(int value, Layer layer)
    {
        return new Layers(new ContainerLayer(), children: [new TestAnnotatedLayer(value, opaque: false), layer])
            .Build();
    }

    private sealed class Layers
    {
        public ContainerLayer Root { get; }

        public List<object>? Children { get; }

        private bool _assigned = false;

        public Layers(ContainerLayer root, List<object>? children = null)
        {
            Root = root;
            Children = children;
        }

        public Layer Build()
        {
            Assert.True(!_assigned);
            _assigned = true;
            if (Children != null)
            {
                foreach (object child in Children!)
                {
                    Layer layer = null!;
                    if (child is Layer)
                    {
                        layer = ((Layer)child);
                    }
                    else if (child is Layers)
                    {
                        layer = ((Layers)child).Build();
                    }
                    else
                    {
                        Assert.True(false);
                    }
                    Root.Append(layer);
                }
            }
            return Root;
        }
    }

    private sealed class TestAnnotatedLayer : Layer
    {
        public int Value { get; }

        public bool Opaque { get; }

        public Offset Offset { get; }

        public Size? Size { get; }

        public TestAnnotatedLayer(int value, bool opaque, Offset? offset = null, Size? size = null)
        {
            Offset effectiveOffset = offset ?? Offset.Zero;
            Value = value;
            Opaque = opaque;
            Offset = effectiveOffset;
            Size = size;
        }

        protected internal override void AddToScene(SceneBuilder builder)
        {
        }

        protected internal override bool FindAnnotations<S>(
            AnnotationResult<S> result, Offset localPosition, bool onlyFirst)
        {
            if (typeof(S) != typeof(int))
            {
                return false;
            }
            if (Size != null && !(Offset & Size!.Value).Contains(localPosition))
            {
                return false;
            }
            object untypedValue = Value;
            var typedValue = (S)untypedValue;
            result.Add(new AnnotationEntry<S>(Annotation: typedValue, LocalPosition: localPosition));
            return Opaque;
        }
    }
}
