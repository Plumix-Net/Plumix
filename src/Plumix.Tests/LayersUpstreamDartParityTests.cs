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

// Dart parity source: flutter/packages/flutter/test/rendering/layers_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class LayersUpstreamDartParityTests : UpstreamDartTestBase
{
    [DebugOnlyFact(DisplayName = "PictureLayer does not let you call dispose unless refcount is 0")]
    public void PictureLayerDoesNotLetYouCallDisposeUnlessRefcountIs0()
    {
        var layer = new PictureLayer(Rect.Zero);
        Assert.Equal(0, layer.DebugHandleCount);
        layer.Dispose();
        Assert.True(layer.DebugDisposed);

        layer = new PictureLayer(Rect.Zero);
        var handle = new LayerHandle<PictureLayer>(layer);
        Assert.Equal(1, layer.DebugHandleCount);
        Assert.ThrowsAny<AssertionError>(() => layer.Dispose());
        handle.Layer = null;
        Assert.Equal(0, layer.DebugHandleCount);
        Assert.True(layer.DebugDisposed);
        Assert.ThrowsAny<AssertionError>(() => layer.Dispose());
    }

    [Fact(DisplayName = "Layer append/remove increases/decreases handle count")]
    public void LayerAppendRemoveIncreasesDecreasesHandleCount()
    {
        var layer = new PictureLayer(Rect.Zero);
        var parent = new ContainerLayer();
        Assert.Equal(0, layer.DebugHandleCount);
        Assert.False(layer.DebugDisposed);

        parent.Append(layer);
        Assert.Equal(1, layer.DebugHandleCount);
        Assert.False(layer.DebugDisposed);

        layer.Remove();
        Assert.Equal(0, layer.DebugHandleCount);
        Assert.True(layer.DebugDisposed);
    }

    [Fact(DisplayName = "Observe layer tree composition - not retained")]
    public void ObserveLayerTreeCompositionNotRetained()
    {
        var root = new ContainerLayer();

        var a1 = new ContainerLayer();
        var a2 = new ContainerLayer();
        var b1 = new ContainerLayer();
        root.Append(a1);
        root.Append(a2);
        a1.Append(b1);

        bool compositedB1 = false;

        b1.AddCompositionCallback(layer =>
        {
            Assert.Equal(b1, layer);
            compositedB1 = true;
        });

        Assert.False(compositedB1);

        root.BuildScene(new SceneBuilder()).Dispose();

        Assert.True(compositedB1);
    }

    [DebugOnlyFact(DisplayName = "Observe layer tree composition - retained")]
    public void ObserveLayerTreeCompositionRetained()
    {
        var root = new ContainerLayer();

        var a1 = new ContainerLayer();
        var a2 = new ContainerLayer();
        var b1 = new ContainerLayer();
        root.Append(a1);
        root.Append(a2);
        a1.Append(b1);

        // Actually build the retained layer so that the engine sees it as real and
        // reusable.
        var builder = new SceneBuilder();
        b1.EngineLayer = builder.PushOffset(0.0, 0.0);
        builder.Build().Dispose();
        builder = new SceneBuilder();

        // Force the layer to appear clean and have an engine layer for retained
        // rendering.
        Assert.NotNull(b1.EngineLayer);
        b1.DebugMarkClean();
        Assert.False(b1.DebugSubtreeNeedsAddToScene);

        bool compositedB1 = false;

        b1.AddCompositionCallback(layer =>
        {
            Assert.Equal(b1, layer);
            compositedB1 = true;
        });

        Assert.False(compositedB1);

        root.BuildScene(builder).Dispose();

        Assert.True(compositedB1);
    }
}
