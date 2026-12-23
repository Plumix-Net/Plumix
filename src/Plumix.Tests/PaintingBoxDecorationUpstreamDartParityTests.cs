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

// Dart parity source: flutter/packages/flutter/test/painting/box_decoration_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class PaintingBoxDecorationUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "BoxDecoration.lerp identical a,b")]
    public void BoxDecorationLerpIdenticalAB()
    {
        Assert.Null(BoxDecoration.Lerp(null, null, 0.0));
        var decoration = new BoxDecoration();
        Assert.True(ReferenceEquals(BoxDecoration.Lerp(decoration, decoration, 0.5), decoration));
    }
}
