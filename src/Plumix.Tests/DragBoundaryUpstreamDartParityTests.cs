using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/drag_boundary_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class DragBoundaryUpstreamDartParityTests
{
    [Fact(DisplayName = "test DragBoundary with useGlobalPosition")]
    public void TestDragBoundaryWithUseGlobalPosition()
    {
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new Container(
            margin: EdgeInsets.Only(top: 100.0, left: 100.0),
            alignment: Alignment.TopLeft,
            child: new DragBoundary(child: new SizedBox(key: key, width: 100.0, height: 100.0))));
        DragBoundaryDelegate<Rect> boundary = DragBoundary.ForRectOf(key.CurrentContext!);
        Assert.NotNull(boundary);
        Assert.False(boundary.IsWithinBoundary(Rect.FromLTWH(50.0, 50.0, 20.0, 20.0)));
        Assert.True(boundary.IsWithinBoundary(Rect.FromLTWH(100.0, 100.0, 20.0, 20.0)));
        Assert.Equal(
            Rect.FromLTWH(100.0, 100.0, 20.0, 20.0),
            boundary.NearestPositionWithinBoundary(Rect.FromLTWH(50.0, 50.0, 20.0, 20.0)));
        Assert.Equal(
            Rect.FromLTWH(150.0, 150.0, 20.0, 20.0),
            boundary.NearestPositionWithinBoundary(Rect.FromLTWH(150.0, 150.0, 20.0, 20.0)));
    }

    [Fact(DisplayName = "test DragBoundary without useGlobalPosition")]
    public void TestDragBoundaryWithoutUseGlobalPosition()
    {
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new Container(
            margin: EdgeInsets.Only(top: 100.0, left: 100.0),
            alignment: Alignment.TopLeft,
            child: new DragBoundary(child: new SizedBox(key: key, width: 100.0, height: 100.0))));
        DragBoundaryDelegate<Rect> boundary = DragBoundary.ForRectOf(key.CurrentContext!, useGlobalPosition: false);
        Assert.NotNull(boundary);
        Assert.True(boundary.IsWithinBoundary(Rect.FromLTWH(50.0, 50.0, 20.0, 20.0)));
        Assert.False(boundary.IsWithinBoundary(Rect.FromLTWH(90.0, 90.0, 20.0, 20.0)));
        Assert.Equal(
            Rect.FromLTWH(50.0, 50.0, 20.0, 20.0),
            boundary.NearestPositionWithinBoundary(Rect.FromLTWH(50.0, 50.0, 20.0, 20.0)));
        Assert.Equal(
            Rect.FromLTWH(80.0, 80.0, 20.0, 20.0),
            boundary.NearestPositionWithinBoundary(Rect.FromLTWH(90.0, 90.0, 20.0, 20.0)));
    }

    [Fact(DisplayName = "forRectOf should return a free boundary when no ancestor has a DragBoundary")]
    public void ForRectOfShouldReturnAFreeBoundaryWhenNoAncestorHasADragBoundary()
    {
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new Container(
            margin: EdgeInsets.Only(top: 100.0, left: 100.0),
            alignment: Alignment.TopLeft,
            child: new SizedBox(key: key, width: 100.0, height: 100.0)));
        DragBoundaryDelegate<Rect> boundary = DragBoundary.ForRectOf(key.CurrentContext!);
        Assert.NotNull(boundary);
        Assert.True(boundary.IsWithinBoundary(Rect.FromLTWH(50.0, 50.0, 20.0, 20.0)));
        Assert.True(boundary.IsWithinBoundary(Rect.FromLTWH(100.0, 100.0, 20.0, 20.0)));
        Assert.True(boundary.IsWithinBoundary(Rect.FromLTWH(300.0, 300.0, 300.0, 300.0)));
        Assert.Equal(
            Rect.FromLTWH(50.0, 50.0, 20.0, 20.0),
            boundary.NearestPositionWithinBoundary(Rect.FromLTWH(50.0, 50.0, 20.0, 20.0)));
        Assert.Equal(
            Rect.FromLTWH(150.0, 150.0, 20.0, 20.0),
            boundary.NearestPositionWithinBoundary(Rect.FromLTWH(150.0, 150.0, 20.0, 20.0)));
        Assert.Equal(
            Rect.FromLTWH(300.0, 300.0, 300.0, 300.0),
            boundary.NearestPositionWithinBoundary(Rect.FromLTWH(300.0, 300.0, 300.0, 300.0)));
    }
}
