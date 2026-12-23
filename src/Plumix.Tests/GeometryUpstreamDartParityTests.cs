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

// Dart parity source: flutter/packages/flutter/test/painting/geometry_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class GeometryUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "positionDependentBox")]
    public void PositionDependentBox()
    {
        // For historical reasons, significantly more tests of this function
        // exist in: ../material/tooltip_test.dart
        Assert.Equal(
            new Offset(40.0, 40.0),
            PaintingGeometry.PositionDependentBox(
                size: new Size(100.0, 100.0),
                childSize: new Size(20.0, 10.0),
                target: new Offset(50.0, 50.0),
                preferBelow: false,
                margin: 0.0));
        Assert.Equal(
            new Offset(-50.0, 40.0),
            PaintingGeometry.PositionDependentBox(
                size: new Size(100.0, 100.0),
                childSize: new Size(200.0, 10.0),
                target: new Offset(50.0, 50.0),
                preferBelow: false,
                margin: 0.0));
        Assert.Equal(
            new Offset(-50.0, 40.0),
            PaintingGeometry.PositionDependentBox(
                size: new Size(100.0, 100.0),
                childSize: new Size(200.0, 10.0),
                target: new Offset(0.0, 50.0),
                preferBelow: false,
                margin: 0.0));
        Assert.Equal(
            new Offset(-50.0, 40.0),
            PaintingGeometry.PositionDependentBox(
                size: new Size(100.0, 100.0),
                childSize: new Size(200.0, 10.0),
                target: new Offset(100.0, 50.0),
                preferBelow: false,
                margin: 0.0));
        Assert.Equal(
            new Offset(25.0, 40.0),
            PaintingGeometry.PositionDependentBox(
                size: new Size(100.0, 100.0),
                childSize: new Size(50.0, 10.0),
                target: new Offset(50.0, 50.0),
                preferBelow: false,
                margin: 20.0));
        Assert.Equal(
            new Offset(25.0, 40.0),
            PaintingGeometry.PositionDependentBox(
                size: new Size(100.0, 100.0),
                childSize: new Size(50.0, 10.0),
                target: new Offset(50.0, 50.0),
                preferBelow: false,
                margin: 30.0));
        Assert.Equal(
            new Offset(20.0, 40.0),
            PaintingGeometry.PositionDependentBox(
                size: new Size(100.0, 100.0),
                childSize: new Size(50.0, 10.0),
                target: new Offset(0.0, 50.0),
                preferBelow: false,
                margin: 20.0));
        Assert.Equal(
            new Offset(25.0, 40.0),
            PaintingGeometry.PositionDependentBox(
                size: new Size(100.0, 100.0),
                childSize: new Size(50.0, 10.0),
                target: new Offset(0.0, 50.0),
                preferBelow: false,
                margin: 30.0));
        Assert.Equal(
            new Offset(30.0, 40.0),
            PaintingGeometry.PositionDependentBox(
                size: new Size(100.0, 100.0),
                childSize: new Size(50.0, 10.0),
                target: new Offset(100.0, 50.0),
                preferBelow: false,
                margin: 20.0));
        Assert.Equal(
            new Offset(25.0, 40.0),
            PaintingGeometry.PositionDependentBox(
                size: new Size(100.0, 100.0),
                childSize: new Size(50.0, 10.0),
                target: new Offset(100.0, 50.0),
                preferBelow: false,
                margin: 30.0));
    }
}
