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

// Dart parity source: flutter/packages/flutter/test/rendering/painting_context_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class PaintingContextUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "PaintingContext.setIsComplexHint")]
    public void PaintingContextSetIsComplexHint()
    {
        var layer = new ContainerLayer();
        var context = new PaintingContext(layer, Rect.Zero);
        Assert.False(layer.HasChildren);
        context.SetIsComplexHint();
        Assert.True(layer.HasChildren);
        Assert.IsAssignableFrom<PictureLayer>(layer.FirstChild);
        Assert.True(((PictureLayer)layer.FirstChild!).IsComplexHint);
    }

    [Fact(DisplayName = "PaintingContext.setWillChangeHint")]
    public void PaintingContextSetWillChangeHint()
    {
        var layer = new ContainerLayer();
        var context = new PaintingContext(layer, Rect.Zero);
        Assert.False(layer.HasChildren);
        context.SetWillChangeHint();
        Assert.True(layer.HasChildren);
        Assert.IsAssignableFrom<PictureLayer>(layer.FirstChild);
        Assert.True(((PictureLayer)layer.FirstChild!).WillChangeHint);
    }
}
