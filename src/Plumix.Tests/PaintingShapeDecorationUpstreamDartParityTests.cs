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

// Dart parity source: flutter/packages/flutter/test/painting/shape_decoration_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class PaintingShapeDecorationUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "ShapeDecoration.lerp identical a,b")]
    public void ShapeDecorationLerpIdenticalAB()
    {
        Assert.Null(ShapeDecoration.Lerp(null, null, 0.0));
        var shape = new ShapeDecoration(Shape: new CircleBorder());
        Assert.True(ReferenceEquals(ShapeDecoration.Lerp(shape, shape, 0.5), shape));
    }

    [Fact(DisplayName = "ShapeDecoration.lerp null a,b")]
    public void ShapeDecorationLerpNullAB()
    {
        Decoration a = new ShapeDecoration(Shape: new CircleBorder());
        Decoration b = new ShapeDecoration(Shape: new RoundedRectangleBorder());
        Assert.Equal(a, Decoration.Lerp(a, null, 0.0));
        Assert.Equal(b, Decoration.Lerp(null, b, 0.0));
        Assert.Null(Decoration.Lerp(null, null, 0.0));
    }
}
