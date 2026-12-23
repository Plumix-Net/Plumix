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

// Dart parity source: flutter/packages/flutter/test/widgets/interactive_viewer_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class InteractiveViewerUpstreamDartParityTests : UpstreamDartTestBase
{
    private TransformationController _transformationController = null!;

    private void InteractiveViewerSetUp()
    {
        _transformationController = new TransformationController();
    }

    private void InteractiveViewerTearDown()
    {
        _transformationController.Dispose();
    }

    [Fact(DisplayName = "InteractiveViewer PanAxis.free allows panning in all directions for diagonal gesture")]
    public void PanAxisFreeAllowsPanningInAllDirectionsForDiagonalGesture()
    {
        using FrameworkDartTester tester = CreateTester();
        InteractiveViewerSetUp();
        AddTearDown(InteractiveViewerTearDown);
        tester.PumpWidget(new Center(child: new InteractiveViewer(
            boundaryMargin: EdgeInsets.All(double.PositiveInfinity),
            transformationController: _transformationController,
            child: new SizedBox(width: 200.0, height: 200.0))));

        Assert.Equal(Matrix4.Identity(), _transformationController.Value);

        // Perform a diagonal drag gesture.
        Offset childOffset = tester.GetTopLeft(Find.ByType<SizedBox>());
        var childInterior = new Offset(childOffset.Dx + 20.0, childOffset.Dy + 20.0);
        TestGesture gesture = tester.StartGesture(childInterior, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(childOffset);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        // Translation has only happened along the y axis (the default axis when
        // a gesture is perfectly at 45 degrees to the axes).
        Vector3 translation = _transformationController.Value.GetTranslation();
        Assert.Equal(childOffset.Dx - childInterior.Dx, translation.X);
        Assert.Equal(childOffset.Dy - childInterior.Dy, translation.Y);
    }

    [Fact(DisplayName = "InteractiveViewer PanAxis.aligned allows panning in one direction only for diagonal gesture")]
    public void PanAxisAlignedAllowsPanningInOneDirectionOnlyForDiagonalGesture()
    {
        using FrameworkDartTester tester = CreateTester();
        InteractiveViewerSetUp();
        AddTearDown(InteractiveViewerTearDown);
        tester.PumpWidget(new Center(child: new InteractiveViewer(
            panAxis: PanAxis.Aligned,
            boundaryMargin: EdgeInsets.All(double.PositiveInfinity),
            transformationController: _transformationController,
            child: new SizedBox(width: 200.0, height: 200.0))));

        Assert.Equal(Matrix4.Identity(), _transformationController.Value);

        // Perform a diagonal drag gesture.
        Offset childOffset = tester.GetTopLeft(Find.ByType<SizedBox>());
        var childInterior = new Offset(childOffset.Dx + 20.0, childOffset.Dy + 20.0);
        TestGesture gesture = tester.StartGesture(childInterior, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(childOffset);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        // Translation has only happened along the y axis (the default axis when
        // a gesture is perfectly at 45 degrees to the axes).
        Vector3 translation = _transformationController.Value.GetTranslation();
        Assert.Equal(0.0, translation.X);
        Assert.Equal(childOffset.Dy - childInterior.Dy, translation.Y);
    }

    [Fact(DisplayName =
        "InteractiveViewer PanAxis.aligned allows panning in one direction only for horizontal leaning gesture")]
    public void PanAxisAlignedAllowsPanningInOneDirectionOnlyForHorizontalLeaningGesture()
    {
        using FrameworkDartTester tester = CreateTester();
        InteractiveViewerSetUp();
        AddTearDown(InteractiveViewerTearDown);
        tester.PumpWidget(new Center(child: new InteractiveViewer(
            panAxis: PanAxis.Aligned,
            boundaryMargin: EdgeInsets.All(double.PositiveInfinity),
            transformationController: _transformationController,
            child: new SizedBox(width: 200.0, height: 200.0))));

        Assert.Equal(Matrix4.Identity(), _transformationController.Value);

        // Perform a horizontally leaning diagonal drag gesture.
        Offset childOffset = tester.GetTopLeft(Find.ByType<SizedBox>());
        var childInterior = new Offset(childOffset.Dx + 20.0, childOffset.Dy + 10.0);
        TestGesture gesture = tester.StartGesture(childInterior, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(childOffset);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        // Translation happened only along the x axis because that's the axis that
        // had the greatest movement.
        Vector3 translation = _transformationController.Value.GetTranslation();
        Assert.Equal(childOffset.Dx - childInterior.Dx, translation.X);
        Assert.Equal(0.0, translation.Y);
    }

    [Fact(DisplayName =
        "InteractiveViewer PanAxis.horizontal allows panning in the horizontal direction only for diagonal gesture")]
    public void PanAxisHorizontalAllowsPanningInTheHorizontalDirectionOnlyForDiagonalGesture()
    {
        using FrameworkDartTester tester = CreateTester();
        InteractiveViewerSetUp();
        AddTearDown(InteractiveViewerTearDown);
        tester.PumpWidget(new Center(child: new InteractiveViewer(
            panAxis: PanAxis.Horizontal,
            boundaryMargin: EdgeInsets.All(double.PositiveInfinity),
            transformationController: _transformationController,
            child: new SizedBox(width: 200.0, height: 200.0))));

        Assert.Equal(Matrix4.Identity(), _transformationController.Value);

        // Perform a diagonal drag gesture.
        Offset childOffset = tester.GetTopLeft(Find.ByType<SizedBox>());
        var childInterior = new Offset(childOffset.Dx + 20.0, childOffset.Dy + 20.0);
        TestGesture gesture = tester.StartGesture(childInterior, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(childOffset);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        // Translation has only happened along the x axis (the default axis when
        // a gesture is perfectly at 45 degrees to the axes).
        Vector3 translation = _transformationController.Value.GetTranslation();
        Assert.Equal(childOffset.Dx - childInterior.Dx, translation.X);
        Assert.Equal(0.0, translation.Y);
    }

    [Fact(DisplayName =
        "InteractiveViewer PanAxis.horizontal allows panning in the horizontal direction only for "
        + "horizontal leaning gesture")]
    public void PanAxisHorizontalAllowsPanningInTheHorizontalDirectionOnlyForHorizontalLeaningGe()
    {
        using FrameworkDartTester tester = CreateTester();
        InteractiveViewerSetUp();
        AddTearDown(InteractiveViewerTearDown);
        tester.PumpWidget(new Center(child: new InteractiveViewer(
            panAxis: PanAxis.Horizontal,
            boundaryMargin: EdgeInsets.All(double.PositiveInfinity),
            transformationController: _transformationController,
            child: new SizedBox(width: 200.0, height: 200.0))));

        Assert.Equal(Matrix4.Identity(), _transformationController.Value);

        // Perform a horizontally leaning diagonal drag gesture.
        Offset childOffset = tester.GetTopLeft(Find.ByType<SizedBox>());
        var childInterior = new Offset(childOffset.Dx + 20.0, childOffset.Dy + 10.0);
        TestGesture gesture = tester.StartGesture(childInterior, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(childOffset);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        // Translation happened only along the x axis because that's the axis that
        // had been set to the panningDirection parameter.
        Vector3 translation = _transformationController.Value.GetTranslation();
        Assert.Equal(childOffset.Dx - childInterior.Dx, translation.X);
        Assert.Equal(0.0, translation.Y);
    }

    [Fact(DisplayName =
        "InteractiveViewer PanAxis.horizontal does not allow panning in vertical direction on vertical gesture")]
    public void PanAxisHorizontalDoesNotAllowPanningInVerticalDirectionOnVerticalGesture()
    {
        using FrameworkDartTester tester = CreateTester();
        InteractiveViewerSetUp();
        AddTearDown(InteractiveViewerTearDown);
        tester.PumpWidget(new Center(child: new InteractiveViewer(
            panAxis: PanAxis.Horizontal,
            boundaryMargin: EdgeInsets.All(double.PositiveInfinity),
            transformationController: _transformationController,
            child: new SizedBox(width: 200.0, height: 200.0))));

        Assert.Equal(Matrix4.Identity(), _transformationController.Value);

        // Perform a horizontally leaning diagonal drag gesture.
        Offset childOffset = tester.GetTopLeft(Find.ByType<SizedBox>());
        var childInterior = new Offset(childOffset.Dx + 0.0, childOffset.Dy + 10.0);
        TestGesture gesture = tester.StartGesture(childInterior, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(childOffset);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        // Translation didn't happen because the only axis allowed to do panning
        // is the horizontal.
        Vector3 translation = _transformationController.Value.GetTranslation();
        Assert.Equal(0.0, translation.X);
        Assert.Equal(0.0, translation.Y);
    }

    [Fact(DisplayName =
        "InteractiveViewer PanAxis.vertical allows panning in the vertical direction only for diagonal gesture")]
    public void PanAxisVerticalAllowsPanningInTheVerticalDirectionOnlyForDiagonalGesture()
    {
        using FrameworkDartTester tester = CreateTester();
        InteractiveViewerSetUp();
        AddTearDown(InteractiveViewerTearDown);
        tester.PumpWidget(new Center(child: new InteractiveViewer(
            panAxis: PanAxis.Vertical,
            boundaryMargin: EdgeInsets.All(double.PositiveInfinity),
            transformationController: _transformationController,
            child: new SizedBox(width: 200.0, height: 200.0))));

        Assert.Equal(Matrix4.Identity(), _transformationController.Value);

        // Perform a diagonal drag gesture.
        Offset childOffset = tester.GetTopLeft(Find.ByType<SizedBox>());
        var childInterior = new Offset(childOffset.Dx + 20.0, childOffset.Dy + 20.0);
        TestGesture gesture = tester.StartGesture(childInterior, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(childOffset);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        // Translation has only happened along the x axis (the default axis when
        // a gesture is perfectly at 45 degrees to the axes).
        Vector3 translation = _transformationController.Value.GetTranslation();
        Assert.Equal(childOffset.Dy - childInterior.Dy, translation.Y);
        Assert.Equal(0.0, translation.X);
    }

    [Fact(DisplayName =
        "InteractiveViewer PanAxis.vertical allows panning in the vertical direction only for vertical "
        + "leaning gesture")]
    public void PanAxisVerticalAllowsPanningInTheVerticalDirectionOnlyForVerticalLeaningGesture()
    {
        using FrameworkDartTester tester = CreateTester();
        InteractiveViewerSetUp();
        AddTearDown(InteractiveViewerTearDown);
        tester.PumpWidget(new Center(child: new InteractiveViewer(
            panAxis: PanAxis.Vertical,
            boundaryMargin: EdgeInsets.All(double.PositiveInfinity),
            transformationController: _transformationController,
            child: new SizedBox(width: 200.0, height: 200.0))));

        Assert.Equal(Matrix4.Identity(), _transformationController.Value);

        // Perform a horizontally leaning diagonal drag gesture.
        Offset childOffset = tester.GetTopLeft(Find.ByType<SizedBox>());
        var childInterior = new Offset(childOffset.Dx + 20.0, childOffset.Dy + 10.0);
        TestGesture gesture = tester.StartGesture(childInterior, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(childOffset);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        // Translation happened only along the x axis because that's the axis that
        // had been set to the panningDirection parameter.
        Vector3 translation = _transformationController.Value.GetTranslation();
        Assert.Equal(childOffset.Dy - childInterior.Dy, translation.Y);
        Assert.Equal(0.0, translation.X);
    }

    [Fact(DisplayName =
        "InteractiveViewer PanAxis.vertical does not allow panning in horizontal direction on vertical gesture")]
    public void PanAxisVerticalDoesNotAllowPanningInHorizontalDirectionOnVerticalGesture()
    {
        using FrameworkDartTester tester = CreateTester();
        InteractiveViewerSetUp();
        AddTearDown(InteractiveViewerTearDown);
        tester.PumpWidget(new Center(child: new InteractiveViewer(
            panAxis: PanAxis.Vertical,
            boundaryMargin: EdgeInsets.All(double.PositiveInfinity),
            transformationController: _transformationController,
            child: new SizedBox(width: 200.0, height: 200.0))));

        Assert.Equal(Matrix4.Identity(), _transformationController.Value);

        // Perform a horizontally leaning diagonal drag gesture.
        Offset childOffset = tester.GetTopLeft(Find.ByType<SizedBox>());
        var childInterior = new Offset(childOffset.Dx + 10.0, childOffset.Dy + 0.0);
        TestGesture gesture = tester.StartGesture(childInterior, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveTo(childOffset);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        // Translation didn't happen because the only axis allowed to do panning
        // is the horizontal.
        Vector3 translation = _transformationController.Value.GetTranslation();
        Assert.Equal(0.0, translation.X);
        Assert.Equal(0.0, translation.Y);
    }

    [Fact(DisplayName = "getNearestPointOnLine simple example")]
    public void SimpleExample()
    {
        var point = new Vector3(0.0, 5.0, 0.0);
        var a = new Vector3(0.0, 0.0, 0.0);
        var b = new Vector3(5.0, 5.0, 0.0);

        Assert.Equal(new Vector3(2.5, 2.5, 0.0), InteractiveViewer.GetNearestPointOnLine(point, a, b));
    }

    [Fact(DisplayName = "getNearestPointOnLine closest to a")]
    public void ClosestToA()
    {
        var point = new Vector3(-1.0, -1.0, 0.0);
        var a = new Vector3(0.0, 0.0, 0.0);
        var b = new Vector3(5.0, 5.0, 0.0);

        Assert.Equal(a, InteractiveViewer.GetNearestPointOnLine(point, a, b));
    }

    [Fact(DisplayName = "getNearestPointOnLine closest to b")]
    public void ClosestToB()
    {
        var point = new Vector3(6.0, 6.0, 0.0);
        var a = new Vector3(0.0, 0.0, 0.0);
        var b = new Vector3(5.0, 5.0, 0.0);

        Assert.Equal(b, InteractiveViewer.GetNearestPointOnLine(point, a, b));
    }

    [Fact(DisplayName = "getNearestPointOnLine point already on the line returns the point")]
    public void PointAlreadyOnTheLineReturnsThePoint()
    {
        var point = new Vector3(2.0, 2.0, 0.0);
        var a = new Vector3(0.0, 0.0, 0.0);
        var b = new Vector3(5.0, 5.0, 0.0);

        Assert.Equal(point, InteractiveViewer.GetNearestPointOnLine(point, a, b));
    }

    [Fact(DisplayName = "getAxisAlignedBoundingBox rectangle rotated by 45 degrees")]
    public void RectangleRotatedBy45Degrees()
    {
        var quad = Quad.Points(
            new Vector3(0.0, 5.0, 0.0),
            new Vector3(5.0, 10.0, 0.0),
            new Vector3(10.0, 5.0, 0.0),
            new Vector3(5.0, 0.0, 0.0));

        Quad aabb = InteractiveViewer.GetAxisAlignedBoundingBox(quad);

        Assert.Equal(new Vector3(0.0, 0.0, 0.0), aabb.Point0);
        Assert.Equal(new Vector3(10.0, 0.0, 0.0), aabb.Point1);
        Assert.Equal(new Vector3(10.0, 10.0, 0.0), aabb.Point2);
        Assert.Equal(new Vector3(0.0, 10.0, 0.0), aabb.Point3);
    }

    [Fact(DisplayName = "getAxisAlignedBoundingBox rectangle rotated very slightly")]
    public void RectangleRotatedVerySlightly()
    {
        var quad = Quad.Points(
            new Vector3(0.0, 1.0, 0.0),
            new Vector3(1.0, 11.0, 0.0),
            new Vector3(11.0, 9.0, 0.0),
            new Vector3(9.0, -1.0, 0.0));

        Quad aabb = InteractiveViewer.GetAxisAlignedBoundingBox(quad);

        Assert.Equal(new Vector3(0.0, -1.0, 0.0), aabb.Point0);
        Assert.Equal(new Vector3(11.0, -1.0, 0.0), aabb.Point1);
        Assert.Equal(new Vector3(11.0, 11.0, 0.0), aabb.Point2);
        Assert.Equal(new Vector3(0.0, 11.0, 0.0), aabb.Point3);
    }

    [Fact(DisplayName = "getAxisAlignedBoundingBox example from hexagon board")]
    public void ExampleFromHexagonBoard()
    {
        var quad = Quad.Points(
            new Vector3(-462.7, 165.9, 0.0),
            new Vector3(690.6, -576.7, 0.0),
            new Vector3(1188.1, 196.0, 0.0),
            new Vector3(34.9, 938.6, 0.0));

        Quad aabb = InteractiveViewer.GetAxisAlignedBoundingBox(quad);

        Assert.Equal(new Vector3(-462.7, -576.7, 0.0), aabb.Point0);
        Assert.Equal(new Vector3(1188.1, -576.7, 0.0), aabb.Point1);
        Assert.Equal(new Vector3(1188.1, 938.6, 0.0), aabb.Point2);
        Assert.Equal(new Vector3(-462.7, 938.6, 0.0), aabb.Point3);
    }

    [Fact(DisplayName = "pointIsInside outside")]
    public void Outside()
    {
        var quad = Quad.Points(
            new Vector3(0.0, 0.0, 0.0),
            new Vector3(0.0, 10.0, 0.0),
            new Vector3(10.0, 10.0, 0.0),
            new Vector3(10.0, 0.0, 0.0));
        var point = new Vector3(12.0, 0.0, 0.0);

        Assert.False(InteractiveViewer.PointIsInside(point, quad));
    }

    [Fact(DisplayName = "pointIsInside on the edge")]
    public void OnTheEdge()
    {
        var quad = Quad.Points(
            new Vector3(0.0, 0.0, 0.0),
            new Vector3(0.0, 10.0, 0.0),
            new Vector3(10.0, 10.0, 0.0),
            new Vector3(10.0, 0.0, 0.0));
        var point = new Vector3(0.0, 0.0, 0.0);

        Assert.True(InteractiveViewer.PointIsInside(point, quad));
    }
}
