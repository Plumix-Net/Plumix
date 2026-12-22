using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Xunit;

// Dart parity sources:
// flutter/packages/flutter/test/painting/edge_insets_test.dart (directional and mixed insets)
// flutter/packages/flutter/test/painting/fractional_offset_test.dart
// flutter/packages/flutter/test/rendering/relative_rect_test.dart
// flutter/packages/flutter/test/physics/gravity_simulation_test.dart

namespace Plumix.Tests;

public sealed class GeometryDartParityTests
{
    [Fact]
    public void EdgeInsetsDirectionalConstructors()
    {
        EdgeInsetsDirectional steb = EdgeInsetsDirectional.FromSTEB(10, 20, 30, 40);
        Assert.Equal(EdgeInsets.FromLTRB(10, 20, 30, 40), steb.Resolve(TextDirection.Ltr));
        Assert.Equal(EdgeInsets.FromLTRB(30, 20, 10, 40), steb.Resolve(TextDirection.Rtl));

        EdgeInsetsDirectional all = EdgeInsetsDirectional.All(10);
        Assert.Equal(EdgeInsets.All(10), all.Resolve(TextDirection.Ltr));
        Assert.Equal(EdgeInsets.All(10), all.Resolve(TextDirection.Rtl));

        EdgeInsetsDirectional symmetric = EdgeInsetsDirectional.Symmetric(horizontal: 10, vertical: 20);
        Assert.Equal(EdgeInsets.FromLTRB(10, 20, 10, 20), symmetric.Resolve(TextDirection.Ltr));
        Assert.Equal(EdgeInsets.FromLTRB(10, 20, 10, 20), symmetric.Resolve(TextDirection.Rtl));
    }

    [Fact]
    public void EdgeInsetsDirectionalOperators()
    {
        EdgeInsetsDirectional a = EdgeInsetsDirectional.FromSTEB(1.0, 2.0, 3.0, 5.0);
        Assert.Equal(EdgeInsetsDirectional.FromSTEB(2.0, 4.0, 6.0, 10.0), a * 2.0);
        Assert.Equal(EdgeInsetsDirectional.FromSTEB(0.5, 1.0, 1.5, 2.5), a / 2.0);
        Assert.Equal(EdgeInsetsDirectional.FromSTEB(1.0, 0.0, 1.0, 1.0), a % 2.0);
        Assert.Equal(EdgeInsetsDirectional.FromSTEB(0.0, 1.0, 1.0, 2.0), a.TruncatingDivide(2.0));
        Assert.Equal(a * 2.0, a + a);
        Assert.Equal(EdgeInsetsDirectional.Zero, a - a);
        Assert.Equal((EdgeInsetsGeometry)(a * 2.0), a.Add(a));
        Assert.Equal((EdgeInsetsGeometry)EdgeInsetsDirectional.Zero, a.Subtract(a));
        Assert.Equal(EdgeInsetsDirectional.FromSTEB(-1.0, -2.0, -3.0, -5.0), -a);
        Assert.Equal(EdgeInsetsDirectional.FromSTEB(3.0, 5.0, 1.0, 2.0), a.Flipped);
        Assert.True(a.IsNonNegative);
        Assert.False((-a).IsNonNegative);
    }

    [Fact]
    public void EdgeInsetsGeometryOperators()
    {
        EdgeInsetsGeometry a = EdgeInsetsDirectional.FromSTEB(1.0, 2.0, 3.0, 5.0).Add(EdgeInsets.Zero);
        Assert.Equal(EdgeInsetsGeometry.FromSTEB(2.0, 4.0, 6.0, 10.0), a * 2.0);
        Assert.Equal(EdgeInsetsGeometry.FromSTEB(0.5, 1.0, 1.5, 2.5), a / 2.0);
        Assert.Equal(EdgeInsetsGeometry.FromSTEB(1.0, 0.0, 1.0, 1.0), a % 2.0);
        Assert.Equal(EdgeInsetsGeometry.FromSTEB(0.0, 1.0, 1.0, 2.0), a.TruncatingDivide(2.0));
        Assert.Equal(a * 2.0, a.Add(a));
        Assert.Equal((EdgeInsetsGeometry)EdgeInsets.Zero, a - a);
        Assert.Equal(EdgeInsetsGeometry.FromSTEB(-1.0, -2.0, -3.0, -5.0), -a);
    }

    [Fact]
    public void EdgeInsetsGeometrySizes()
    {
        EdgeInsetsGeometry a = EdgeInsets.FromLTRB(1, 2, 3, 4) + EdgeInsetsGeometry.FromSTEB(10, 20, 30, 40);
        Assert.Equal(44.0, a.Along(Axis.Horizontal));
        Assert.Equal(66.0, a.Along(Axis.Vertical));
        Assert.Equal(new Size(44, 66), a.CollapsedSize);
        Assert.Equal(new Size(144, 166), a.InflateSize(new Size(100, 100)));
        Assert.Equal(new Size(56, 34), a.DeflateSize(new Size(100, 100)));
        Assert.Equal(
            EdgeInsets.FromLTRB(3, 44, 1, 22) + EdgeInsetsGeometry.FromSTEB(30, 0, 10, 0),
            a.Flipped);
    }

    [Fact]
    public void EdgeInsetsDirectionalCopyWithAndLerp()
    {
        EdgeInsetsDirectional source = EdgeInsetsDirectional.Only(start: 1.0, top: 2.0, bottom: 3.0, end: 4.0);
        Assert.Equal(
            EdgeInsetsDirectional.Only(start: 5.0, top: 6.0, bottom: 3.0, end: 4.0),
            source.CopyWith(start: 5.0, top: 6.0));
        Assert.Null(EdgeInsetsDirectional.Lerp(null, null, 0.5));
        Assert.Equal(source, EdgeInsetsDirectional.Lerp(source, source, 0.5));
        Assert.Equal(source * 0.25, EdgeInsetsDirectional.Lerp(null, source, 0.25));
        Assert.Equal(source * 0.75, EdgeInsetsDirectional.Lerp(source, null, 0.25));
        Assert.Equal(source * 1.5, EdgeInsetsDirectional.Lerp(source, source * 2.0, 0.5));
    }

    [DebugOnlyFact]
    public void ResolveWithANullTextDirection_ThrowsADetailedError()
    {
        EdgeInsetsGeometry mixed = EdgeInsets.Only(top: 5.0, left: 5.0)
                                   + (EdgeInsetsGeometry)EdgeInsetsDirectional.Only(top: 15.0, start: 15.0);
        Action[] resolutions =
        [
            () => EdgeInsetsDirectional.All(10).Resolve(null),
            () => mixed.Resolve(null),
            () => AlignmentDirectional.TopStart.Resolve(null),
            () => BorderRadiusDirectional.Circular(3).Resolve(null),
        ];
        Assert.All(resolutions, resolve =>
        {
            string message = Assert.Throws<FlutterError>(resolve).ToString();
            Assert.Contains("No TextDirection found.", message);
            Assert.Contains("without a Directionality ancestor", message.ReplaceLineEndings(" "));
        });
    }

    [Fact]
    public void FractionalOffsetControlTest()
    {
        var a = new FractionalOffset(0.5, 0.25);
        var b = new FractionalOffset(1.25, 0.75);
        Assert.Equal("FractionalOffset(0.5, 0.3)", a.ToString());
        Assert.Equal(new FractionalOffset(-0.5, -0.25), -a);
        Assert.Equal(new FractionalOffset(-0.75, -0.5), a - b);
        Assert.Equal(new FractionalOffset(1.75, 1.0), a + b);
        Assert.Equal(FractionalOffset.CenterRight, a * 2.0);
        Assert.Equal(new FractionalOffset(0.25, 0.125), a / 2.0);
        Assert.Equal(FractionalOffset.TopLeft, a.TruncateDivide(2.0));
        Assert.Equal(new FractionalOffset(0.5, 0.25), a % 5.0);
        Assert.Equal(new Alignment(0.0, -0.5), (Alignment)a);
        Assert.Equal(Alignment.BottomRight, (Alignment)FractionalOffset.BottomRight);
    }

    [Fact]
    public void FractionalOffsetLerp()
    {
        FractionalOffset a = FractionalOffset.TopLeft;
        FractionalOffset b = FractionalOffset.TopCenter;
        Assert.Equal(new FractionalOffset(0.125, 0.0), FractionalOffset.Lerp(a, b, 0.25));
        Assert.Null(FractionalOffset.Lerp(null, null, 0.25));
        Assert.Equal(new FractionalOffset(0.5, 0.5 - 0.125), FractionalOffset.Lerp(null, b, 0.25));
        Assert.Equal(new FractionalOffset(0.125, 0.125), FractionalOffset.Lerp(a, null, 0.25));
        Assert.Equal(new FractionalOffset(0.125, 0.0), new FractionalOffsetTween(a, b).Transform(0.25));
    }

    [Fact]
    public void FractionalOffsetFromOffset()
    {
        Assert.Equal(
            new FractionalOffset(0.5, 0.25),
            FractionalOffset.FromOffsetAndSize(new Offset(100.0, 100.0), new Size(200.0, 400.0)));
        Assert.Equal(
            new FractionalOffset(0.5, 0.25),
            FractionalOffset.FromOffsetAndRect(
                new Offset(150.0, 120.0),
                Rect.FromLTWH(50.0, 20.0, 200.0, 400.0)));
    }

    [Fact]
    public void RelativeRectConstructors()
    {
        Assert.Equal(
            RelativeRect.FromLTRB(10.0, 20.0, 30.0, 40.0),
            RelativeRect.FromSize(Rect.FromLTWH(10.0, 20.0, 0.0, 0.0), new Size(40.0, 60.0)));
        Assert.Equal(
            RelativeRect.FromLTRB(10.0, 20.0, 30.0, 40.0),
            RelativeRect.FromDirectional(TextDirection.Ltr, start: 10.0, top: 20.0, end: 30.0, bottom: 40.0));
        Assert.Equal(
            RelativeRect.FromLTRB(30.0, 20.0, 10.0, 40.0),
            RelativeRect.FromDirectional(TextDirection.Rtl, start: 10.0, top: 20.0, end: 30.0, bottom: 40.0));
    }

    [Fact]
    public void RelativeRectOperations()
    {
        RelativeRect r = RelativeRect.FromLTRB(10.0, 20.0, 30.0, 40.0);
        Assert.Equal(RelativeRect.FromLTRB(15.0, 70.0, 25.0, -10.0), r.Shift(new Offset(5.0, 50.0)));
        Assert.Equal(RelativeRect.FromLTRB(5.0, 15.0, 25.0, 35.0), r.Inflate(5.0));
        Assert.Equal(RelativeRect.FromLTRB(15.0, 25.0, 35.0, 45.0), r.Deflate(5.0));
        RelativeRect other = RelativeRect.FromLTRB(0.0, 30.0, 60.0, 0.0);
        Assert.Equal(RelativeRect.FromLTRB(10.0, 30.0, 60.0, 40.0), r.Intersect(other));
        Assert.Equal(r.Intersect(other), other.Intersect(r));
        Assert.Equal(
            Rect.FromLTRB(10.0, 20.0, 50.0, 120.0),
            r.ToRect(Rect.FromLTRB(10.0, 20.0, 90.0, 180.0)));
        Assert.Equal(new Size(40.0, 100.0), r.ToSize(new Size(80.0, 160.0)));
        Assert.True(r.HasInsets);
        Assert.False(RelativeRect.Fill.HasInsets);
        Assert.Equal("RelativeRect.fromLTRB(10.0, 20.0, 30.0, 40.0)", r.ToString());
    }

    [Fact]
    public void RelativeRectLerp()
    {
        RelativeRect r = RelativeRect.FromLTRB(10.0, 20.0, 30.0, 40.0);
        Assert.Equal(
            RelativeRect.FromLTRB(5.0, 10.0, 15.0, 20.0),
            RelativeRect.Lerp(RelativeRect.Fill, r, 0.5));
        Assert.Null(RelativeRect.Lerp(null, null, 0.0));
        Assert.Equal(RelativeRect.FromLTRB(2.5, 5.0, 7.5, 10.0), RelativeRect.Lerp(null, r, 0.25));
        Assert.Equal(RelativeRect.FromLTRB(7.5, 15.0, 22.5, 30.0), RelativeRect.Lerp(r, null, 0.25));
    }

    [Fact]
    public void GravitySimulationMovesUnderAConstantForce()
    {
        var falling = new GravitySimulation(9.81, 10.0, 0.0, 0.0);
        Assert.Equal((50.0 * 9.81) + 10.0, falling.X(10.0), 6);
        Assert.Equal(
            "GravitySimulation(g: 9.8, x\u2080: 10.0, dx\u2080: 0.0, x\u2098\u2090\u2093: \u00B10.0)",
            falling.ToString());

        var gravity = new GravitySimulation(-10, 0.0, 6.0, 10.0);
        Assert.Equal((0.0, 10.0), (gravity.X(0.0), gravity.DX(0.0)));
        Assert.False(gravity.IsDone(0.0));
        Assert.Equal((5.0, 0.0), (gravity.X(1.0), gravity.DX(1.0)));
        Assert.False(gravity.IsDone(0.2));
        Assert.Equal((0.0, -10.0), (gravity.X(2.0), gravity.DX(2.0)));
        Assert.False(gravity.IsDone(2.0));
        Assert.Equal((-15.0, -20.0), (gravity.X(3.0), gravity.DX(3.0)));
        Assert.True(gravity.IsDone(3.0));
    }

    [Fact]
    public void AnimationFromValueListenable()
    {
        var listenable = new ValueNotifier<double>(0.0);
        Animation<double> animation = Animation<double>.FromValueListenable(listenable);
        Animation<double> transformed = Animation<double>.FromValueListenable(listenable, value => value / 10);
        int calls = 0;
        void Listener() => calls += 1;
        animation.AddListener(Listener);
        listenable.Value = 5.0;
        Assert.Equal((1, 5.0, 0.5), (calls, animation.Value, transformed.Value));
        animation.RemoveListener(Listener);
        listenable.Value = 6.0;
        Assert.Equal(1, calls);
        Assert.Equal(AnimationStatus.Forward, animation.Status);
        Assert.True(animation.IsAnimating && animation.IsForwardOrCompleted);
        Assert.False(animation.IsCompleted || animation.IsDismissed);
    }
}
