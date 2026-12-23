using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/painting/border_radius_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class BorderRadiusDartParityTests
{
    [Fact(DisplayName = "BorderRadius control test")]
    public void BorderRadiusControlTest()
    {
        var rect = Rect.FromLTRB(19.0, 23.0, 29.0, 31.0);
        BorderRadius borderRadius = default;

        borderRadius = BorderRadius.All(Radius.Elliptical(5.0, 7.0));
        DartMatchers.HasOneLineDescription(borderRadius.ToString());
        Assert.Equal(Radius.Elliptical(5.0, 7.0), borderRadius.TopLeft);
        Assert.Equal(Radius.Elliptical(5.0, 7.0), borderRadius.TopRight);
        Assert.Equal(Radius.Elliptical(5.0, 7.0), borderRadius.BottomLeft);
        Assert.Equal(Radius.Elliptical(5.0, 7.0), borderRadius.BottomRight);
        Assert.Equal(RRect.FromRectXY(rect, 5.0, 7.0), borderRadius.ToRRect(rect));

        borderRadius = BorderRadius.Circular(3.0);
        DartMatchers.HasOneLineDescription(borderRadius.ToString());
        Assert.Equal(Radius.Elliptical(3.0, 3.0), borderRadius.TopLeft);
        Assert.Equal(Radius.Elliptical(3.0, 3.0), borderRadius.TopRight);
        Assert.Equal(Radius.Elliptical(3.0, 3.0), borderRadius.BottomLeft);
        Assert.Equal(Radius.Elliptical(3.0, 3.0), borderRadius.BottomRight);
        Assert.Equal(RRect.FromRectXY(rect, 3.0, 3.0), borderRadius.ToRRect(rect));

        var radius1 = Radius.Elliptical(89.0, 87.0);
        var radius2 = Radius.Elliptical(103.0, 107.0);

        borderRadius = BorderRadius.Vertical(top: radius1, bottom: radius2);
        DartMatchers.HasOneLineDescription(borderRadius.ToString());
        Assert.Equal(radius1, borderRadius.TopLeft);
        Assert.Equal(radius1, borderRadius.TopRight);
        Assert.Equal(radius2, borderRadius.BottomLeft);
        Assert.Equal(radius2, borderRadius.BottomRight);
        Assert.Equal(
            RRect.FromRectAndCorners(
                rect,
                topLeft: radius1,
                topRight: radius1,
                bottomLeft: radius2,
                bottomRight: radius2),
            borderRadius.ToRRect(rect));

        borderRadius = BorderRadius.Horizontal(left: radius1, right: radius2);
        DartMatchers.HasOneLineDescription(borderRadius.ToString());
        Assert.Equal(radius1, borderRadius.TopLeft);
        Assert.Equal(radius2, borderRadius.TopRight);
        Assert.Equal(radius1, borderRadius.BottomLeft);
        Assert.Equal(radius2, borderRadius.BottomRight);
        Assert.Equal(
            RRect.FromRectAndCorners(
                rect,
                topLeft: radius1,
                topRight: radius2,
                bottomLeft: radius1,
                bottomRight: radius2),
            borderRadius.ToRRect(rect));

        borderRadius = BorderRadius.Zero;
        DartMatchers.HasOneLineDescription(borderRadius.ToString());
        Assert.Equal(Radius.Zero, borderRadius.TopLeft);
        Assert.Equal(Radius.Zero, borderRadius.TopRight);
        Assert.Equal(Radius.Zero, borderRadius.BottomLeft);
        Assert.Equal(Radius.Zero, borderRadius.BottomRight);
        Assert.Equal(RRect.FromRectAndCorners(rect), borderRadius.ToRRect(rect));

        borderRadius = BorderRadius.Only(topRight: radius1, bottomRight: radius2);
        DartMatchers.HasOneLineDescription(borderRadius.ToString());
        Assert.Equal(Radius.Zero, borderRadius.TopLeft);
        Assert.Equal(radius1, borderRadius.TopRight);
        Assert.Equal(Radius.Zero, borderRadius.BottomLeft);
        Assert.Equal(radius2, borderRadius.BottomRight);
        Assert.Equal(
            RRect.FromRectAndCorners(rect, topRight: radius1, bottomRight: radius2),
            borderRadius.ToRRect(rect));

        Assert.Equal(
            BorderRadius.Only(topLeft: Radius.Elliptical(-2.0, -3.0)),
            BorderRadius.Only(topLeft: Radius.Elliptical(1.0, 2.0))
                .Subtract(BorderRadius.Only(topLeft: Radius.Elliptical(
                3.0,
                5.0))));
        Assert.Equal(
            BorderRadius.Only(topLeft: Radius.Elliptical(3.0, 5.0), topRight: Radius.Elliptical(1.0, 2.0)),
            BorderRadius.Only(topRight: Radius.Elliptical(1.0, 2.0)).Add(BorderRadius.Only(topLeft: Radius.Elliptical(
                3.0,
                5.0))));

        Assert.Equal(
            BorderRadius.Only(topLeft: Radius.Elliptical(-2.0, -3.0)),
            BorderRadius.Only(topLeft: Radius.Elliptical(1.0, 2.0)) - BorderRadius.Only(topLeft: Radius.Elliptical(
                3.0,
                5.0)));
        Assert.Equal(
            BorderRadius.Only(topLeft: Radius.Elliptical(3.0, 5.0), topRight: Radius.Elliptical(1.0, 2.0)),
            BorderRadius.Only(topRight: Radius.Elliptical(1.0, 2.0))
                + BorderRadius.Only(topLeft: Radius.Elliptical(3.0, 5.0)));

        Assert.Equal(
            BorderRadius.Only(topLeft: Radius.Elliptical(-1.0, -2.0)),
            -BorderRadius.Only(topLeft: Radius.Elliptical(1.0, 2.0)));

        Assert.Equal(
            BorderRadius.Zero,
            BorderRadius.Only(topLeft: radius1, topRight: radius2, bottomLeft: radius2, bottomRight: radius1) * 0.0);

        Assert.Equal(BorderRadius.All(Radius.Circular(1.5)), BorderRadius.All(Radius.Circular(15.0)) / 10.0);

        Assert.Equal(
            BorderRadius.All(Radius.Circular(1.0)),
            BorderRadius.All(Radius.Circular(15.0)).TruncateDivide(10.0));

        Assert.Equal(BorderRadius.All(Radius.Circular(5.0)), BorderRadius.All(Radius.Circular(15.0)) % 10.0);
    }

    [Fact(DisplayName = "BorderRadius.lerp() invariants")]
    public void BorderRadiusLerpInvariants()
    {
        var a = BorderRadius.All(Radius.Circular(10.0));
        var b = BorderRadius.All(Radius.Circular(20.0));
        Assert.Equal(a * 1.25, BorderRadius.Lerp(a, b, 0.25));
        Assert.Equal(b * 0.625, BorderRadius.Lerp(a, b, 0.25));
        Assert.Equal(a + BorderRadius.All(Radius.Circular(2.5)), BorderRadius.Lerp(a, b, 0.25));
        Assert.Equal(b - BorderRadius.All(Radius.Circular(7.5)), BorderRadius.Lerp(a, b, 0.25));

        Assert.Null(BorderRadius.Lerp(null, null, 0.25));
        Assert.Equal(b * 0.25, BorderRadius.Lerp(null, b, 0.25));
        Assert.Equal(a * 0.75, BorderRadius.Lerp(a, null, 0.25));
    }

    [Fact(DisplayName = "BorderRadius.lerp identical a,b")]
    public void BorderRadiusLerpIdenticalAB()
    {
        Assert.Null(BorderRadius.Lerp(null, null, 0.0));
        BorderRadius border = BorderRadius.Zero;
        Assert.Equal(border, BorderRadius.Lerp(border, border, 0.5));
    }

    [Fact(DisplayName = "BorderRadius.lerp() crazy")]
    public void BorderRadiusLerpCrazy()
    {
        var a = BorderRadius.Only(
            topLeft: Radius.Elliptical(10.0, 20.0),
            topRight: Radius.Elliptical(30.0, 40.0),
            bottomLeft: Radius.Elliptical(50.0, 60.0));
        var b = BorderRadius.Only(
            topRight: Radius.Elliptical(100.0, 110.0),
            bottomLeft: Radius.Elliptical(120.0, 130.0),
            bottomRight: Radius.Elliptical(140.0, 150.0));
        var c = BorderRadius.Only(
            topLeft: Radius.Elliptical(5.0, 10.0),
            topRight: Radius.Elliptical(65.0, 75.0),
            bottomLeft: Radius.Elliptical(85.0, 95.0),
            bottomRight: Radius.Elliptical(70.0, 75.0));
        Assert.Equal(c, BorderRadius.Lerp(a, b, 0.5));
    }

    [Fact(DisplayName = "BorderRadiusDirectional control test")]
    public void BorderRadiusDirectionalControlTest()
    {
        var rect = Rect.FromLTRB(19.0, 23.0, 29.0, 31.0);
        BorderRadiusDirectional borderRadius = default;

        borderRadius = BorderRadiusDirectional.All(Radius.Elliptical(5.0, 7.0));
        DartMatchers.HasOneLineDescription(borderRadius.ToString());
        Assert.Equal(Radius.Elliptical(5.0, 7.0), borderRadius.TopStart);
        Assert.Equal(Radius.Elliptical(5.0, 7.0), borderRadius.TopEnd);
        Assert.Equal(Radius.Elliptical(5.0, 7.0), borderRadius.BottomStart);
        Assert.Equal(Radius.Elliptical(5.0, 7.0), borderRadius.BottomEnd);
        Assert.Equal(RRect.FromRectXY(rect, 5.0, 7.0), borderRadius.Resolve(TextDirection.Ltr).ToRRect(rect));
        Assert.Equal(RRect.FromRectXY(rect, 5.0, 7.0), borderRadius.Resolve(TextDirection.Rtl).ToRRect(rect));

        borderRadius = BorderRadiusDirectional.All(Radius.Circular(3.0));
        DartMatchers.HasOneLineDescription(borderRadius.ToString());
        Assert.Equal(Radius.Elliptical(3.0, 3.0), borderRadius.TopStart);
        Assert.Equal(Radius.Elliptical(3.0, 3.0), borderRadius.TopEnd);
        Assert.Equal(Radius.Elliptical(3.0, 3.0), borderRadius.BottomStart);
        Assert.Equal(Radius.Elliptical(3.0, 3.0), borderRadius.BottomEnd);
        Assert.Equal(RRect.FromRectXY(rect, 3.0, 3.0), borderRadius.Resolve(TextDirection.Ltr).ToRRect(rect));
        Assert.Equal(RRect.FromRectXY(rect, 3.0, 3.0), borderRadius.Resolve(TextDirection.Rtl).ToRRect(rect));

        var radius1 = Radius.Elliptical(89.0, 87.0);
        var radius2 = Radius.Elliptical(103.0, 107.0);

        borderRadius = BorderRadiusDirectional.Vertical(top: radius1, bottom: radius2);
        DartMatchers.HasOneLineDescription(borderRadius.ToString());
        Assert.Equal(radius1, borderRadius.TopStart);
        Assert.Equal(radius1, borderRadius.TopEnd);
        Assert.Equal(radius2, borderRadius.BottomStart);
        Assert.Equal(radius2, borderRadius.BottomEnd);
        Assert.Equal(
            RRect.FromRectAndCorners(
                rect,
                topLeft: radius1,
                topRight: radius1,
                bottomLeft: radius2,
                bottomRight: radius2),
            borderRadius.Resolve(TextDirection.Ltr).ToRRect(rect));
        Assert.Equal(
            RRect.FromRectAndCorners(
                rect,
                topLeft: radius1,
                topRight: radius1,
                bottomLeft: radius2,
                bottomRight: radius2),
            borderRadius.Resolve(TextDirection.Rtl).ToRRect(rect));

        borderRadius = BorderRadiusDirectional.Horizontal(start: radius1, end: radius2);
        DartMatchers.HasOneLineDescription(borderRadius.ToString());
        Assert.Equal(radius1, borderRadius.TopStart);
        Assert.Equal(radius2, borderRadius.TopEnd);
        Assert.Equal(radius1, borderRadius.BottomStart);
        Assert.Equal(radius2, borderRadius.BottomEnd);
        Assert.Equal(
            RRect.FromRectAndCorners(
                rect,
                topLeft: radius1,
                topRight: radius2,
                bottomLeft: radius1,
                bottomRight: radius2),
            borderRadius.Resolve(TextDirection.Ltr).ToRRect(rect));
        Assert.Equal(
            RRect.FromRectAndCorners(
                rect,
                topLeft: radius2,
                topRight: radius1,
                bottomLeft: radius2,
                bottomRight: radius1),
            borderRadius.Resolve(TextDirection.Rtl).ToRRect(rect));

        borderRadius = BorderRadiusDirectional.Zero;
        DartMatchers.HasOneLineDescription(borderRadius.ToString());
        Assert.Equal(Radius.Zero, borderRadius.TopStart);
        Assert.Equal(Radius.Zero, borderRadius.TopEnd);
        Assert.Equal(Radius.Zero, borderRadius.BottomStart);
        Assert.Equal(Radius.Zero, borderRadius.BottomEnd);
        Assert.Equal(RRect.FromRectAndCorners(rect), borderRadius.Resolve(TextDirection.Ltr).ToRRect(rect));
        Assert.Equal(RRect.FromRectAndCorners(rect), borderRadius.Resolve(TextDirection.Rtl).ToRRect(rect));

        borderRadius = BorderRadiusDirectional.Only(topEnd: radius1, bottomEnd: radius2);
        DartMatchers.HasOneLineDescription(borderRadius.ToString());
        Assert.Equal(Radius.Zero, borderRadius.TopStart);
        Assert.Equal(radius1, borderRadius.TopEnd);
        Assert.Equal(Radius.Zero, borderRadius.BottomStart);
        Assert.Equal(radius2, borderRadius.BottomEnd);
        Assert.Equal(
            RRect.FromRectAndCorners(rect, topRight: radius1, bottomRight: radius2),
            borderRadius.Resolve(TextDirection.Ltr).ToRRect(rect));
        Assert.Equal(
            RRect.FromRectAndCorners(rect, topLeft: radius1, bottomLeft: radius2),
            borderRadius.Resolve(TextDirection.Rtl).ToRRect(rect));

        Assert.Equal(
            BorderRadiusDirectional.Only(topStart: Radius.Elliptical(-2.0, -3.0)),
            BorderRadiusDirectional.Only(topStart: Radius.Elliptical(1.0, 2.0))
                .Subtract(BorderRadiusDirectional.Only(topStart: Radius.Elliptical(
                3.0,
                5.0))));
        Assert.Equal(
            BorderRadiusDirectional.Only(topStart: Radius.Elliptical(3.0, 5.0), topEnd: Radius.Elliptical(1.0, 2.0)),
            BorderRadiusDirectional.Only(topEnd: Radius.Elliptical(1.0, 2.0))
                .Add(BorderRadiusDirectional.Only(topStart: Radius.Elliptical(
                3.0,
                5.0))));

        Assert.Equal(
            BorderRadiusDirectional.Only(topStart: Radius.Elliptical(-2.0, -3.0)),
            BorderRadiusDirectional.Only(topStart: Radius.Elliptical(1.0,
                2.0)) - BorderRadiusDirectional.Only(topStart: Radius.Elliptical(
                3.0,
                5.0)));
        Assert.Equal(
            BorderRadiusDirectional.Only(topStart: Radius.Elliptical(3.0, 5.0), topEnd: Radius.Elliptical(1.0, 2.0)),
            BorderRadiusDirectional.Only(topEnd: Radius.Elliptical(1.0, 2.0))
                + BorderRadiusDirectional.Only(topStart: Radius.Elliptical(3.0, 5.0)));

        Assert.Equal(
            BorderRadiusDirectional.Only(topStart: Radius.Elliptical(-1.0, -2.0)),
            -BorderRadiusDirectional.Only(topStart: Radius.Elliptical(1.0, 2.0)));

        Assert.Equal(
            BorderRadiusDirectional.Zero,
            BorderRadiusDirectional.Only(topStart: radius1, topEnd: radius2, bottomStart: radius2,
                bottomEnd: radius1) * 0.0);

        Assert.Equal(
            BorderRadiusDirectional.All(Radius.Circular(1.5)),
            BorderRadiusDirectional.All(Radius.Circular(15.0)) / 10.0);

        Assert.Equal(
            BorderRadiusDirectional.All(Radius.Circular(1.0)),
            BorderRadiusDirectional.All(Radius.Circular(15.0)).TruncateDivide(10.0));

        Assert.Equal(
            BorderRadiusDirectional.All(Radius.Circular(5.0)),
            BorderRadiusDirectional.All(Radius.Circular(15.0)) % 10.0);
    }

    [DebugOnlyFact(DisplayName = "BorderRadiusDirectional.resolve with null throws detailed error")]
    public void BorderRadiusDirectionalResolveWithNullThrowsDetailedError()
    {
        var borderRadius = BorderRadiusDirectional.All(Radius.Circular(1.0));
        Assert.ThrowsAny<FlutterError>(() => borderRadius.Resolve(null));
    }

    [DebugOnlyFact(DisplayName = "resolve method throws detailed error when TextDirection is null")]
    public void ResolveMethodThrowsDetailedErrorWhenTextDirectionIsNull()
    {
        var a = BorderRadius.Only(
            topLeft: Radius.Elliptical(10.0, 20.0),
            topRight: Radius.Elliptical(30.0, 40.0),
            bottomLeft: Radius.Elliptical(50.0, 60.0));
        var b = BorderRadiusDirectional.Only(
            topEnd: Radius.Elliptical(100.0, 110.0),
            bottomStart: Radius.Elliptical(120.0, 130.0),
            bottomEnd: Radius.Elliptical(140.0, 150.0));

        Assert.ThrowsAny<FlutterError>(() => a.Add(b).Resolve(null));

        Assert.ThrowsAny<FlutterError>(() => b.Subtract(a).Resolve(null));
    }

    [Fact(DisplayName = "BorderRadiusDirectional.lerp() invariants")]
    public void BorderRadiusDirectionalLerpInvariants()
    {
        var a = BorderRadiusDirectional.All(Radius.Circular(10.0));
        var b = BorderRadiusDirectional.All(Radius.Circular(20.0));
        Assert.Equal(a * 1.25, BorderRadiusDirectional.Lerp(a, b, 0.25));
        Assert.Equal(b * 0.625, BorderRadiusDirectional.Lerp(a, b, 0.25));
        Assert.Equal(a + BorderRadiusDirectional.All(Radius.Circular(2.5)), BorderRadiusDirectional.Lerp(a, b, 0.25));
        Assert.Equal(b - BorderRadiusDirectional.All(Radius.Circular(7.5)), BorderRadiusDirectional.Lerp(a, b, 0.25));

        Assert.Null(BorderRadiusDirectional.Lerp(null, null, 0.25));
        Assert.Equal(b * 0.25, BorderRadiusDirectional.Lerp(null, b, 0.25));
        Assert.Equal(a * 0.75, BorderRadiusDirectional.Lerp(a, null, 0.25));
    }

    [Fact(DisplayName = "BorderRadiusDirectional.lerp identical a,b")]
    public void BorderRadiusDirectionalLerpIdenticalAB()
    {
        Assert.Null(BorderRadiusDirectional.Lerp(null, null, 0.0));
        BorderRadiusDirectional border = BorderRadiusDirectional.Zero;
        Assert.Equal(border, BorderRadiusDirectional.Lerp(border, border, 0.5));
    }

    [Fact(DisplayName = "BorderRadiusDirectional.lerp() crazy")]
    public void BorderRadiusDirectionalLerpCrazy()
    {
        var a = BorderRadiusDirectional.Only(
            topStart: Radius.Elliptical(10.0, 20.0),
            topEnd: Radius.Elliptical(30.0, 40.0),
            bottomStart: Radius.Elliptical(50.0, 60.0));
        var b = BorderRadiusDirectional.Only(
            topEnd: Radius.Elliptical(100.0, 110.0),
            bottomStart: Radius.Elliptical(120.0, 130.0),
            bottomEnd: Radius.Elliptical(140.0, 150.0));
        var c = BorderRadiusDirectional.Only(
            topStart: Radius.Elliptical(5.0, 10.0),
            topEnd: Radius.Elliptical(65.0, 75.0),
            bottomStart: Radius.Elliptical(85.0, 95.0),
            bottomEnd: Radius.Elliptical(70.0, 75.0));
        Assert.Equal(c, BorderRadiusDirectional.Lerp(a, b, 0.5));
    }

    [Fact(DisplayName = "BorderRadiusGeometry.lerp()")]
    public void BorderRadiusGeometryLerp()
    {
        var a = BorderRadius.Only(
            topLeft: Radius.Elliptical(10.0, 20.0),
            topRight: Radius.Elliptical(30.0, 40.0),
            bottomLeft: Radius.Elliptical(50.0, 60.0));
        var b = BorderRadiusDirectional.Only(
            topEnd: Radius.Elliptical(100.0, 110.0),
            bottomStart: Radius.Elliptical(120.0, 130.0),
            bottomEnd: Radius.Elliptical(140.0, 150.0));
        var ltr = BorderRadius.Only(
            topLeft: Radius.Elliptical(5.0, 10.0),
            topRight: Radius.Elliptical(65.0, 75.0),
            bottomLeft: Radius.Elliptical(85.0, 95.0),
            bottomRight: Radius.Elliptical(70.0, 75.0));
        var rtl = BorderRadius.Only(
            topLeft: Radius.Elliptical(55.0, 65.0),
            topRight: Radius.Elliptical(15.0, 20.0),
            bottomLeft: Radius.Elliptical(95.0, 105.0),
            bottomRight: Radius.Elliptical(60.0, 65.0));
        Assert.Equal(ltr, BorderRadiusGeometry.Lerp(a, b, 0.5)!.Value.Resolve(TextDirection.Ltr));
        Assert.Equal(rtl, BorderRadiusGeometry.Lerp(a, b, 0.5)!.Value.Resolve(TextDirection.Rtl));
        Assert.Equal(a, BorderRadiusGeometry.Lerp(a, b, 0.0)!.Value.Resolve(TextDirection.Ltr));
        Assert.Equal(
            b.Resolve(TextDirection.Rtl),
            BorderRadiusGeometry.Lerp(a, b, 1.0)!.Value.Resolve(TextDirection.Rtl));
    }

    [Fact(DisplayName = "BorderRadiusGeometry.lerp identical a,b")]
    public void BorderRadiusGeometryLerpIdenticalAB()
    {
        Assert.Null(BorderRadiusDirectional.Lerp(null, null, 0.0));
        BorderRadiusGeometry border = BorderRadius.Zero;
        Assert.Equal(border, BorderRadiusGeometry.Lerp(border, border, 0.5));
    }

    [Fact(DisplayName = "BorderRadiusGeometry subtract")]
    public void BorderRadiusGeometrySubtract()
    {
        var a = BorderRadius.Only(
            topLeft: Radius.Elliptical(10.0, 20.0),
            topRight: Radius.Elliptical(30.0, 40.0),
            bottomLeft: Radius.Elliptical(50.0, 60.0));
        var b = BorderRadiusDirectional.Only(
            topEnd: Radius.Elliptical(100.0, 110.0),
            bottomStart: Radius.Elliptical(120.0, 130.0),
            bottomEnd: Radius.Elliptical(140.0, 150.0));
        Assert.Equal(
            BorderRadius.Only(
                topLeft: Radius.Elliptical(10.0, 20.0) - Radius.Zero,
                topRight: Radius.Elliptical(30.0, 40.0) - Radius.Elliptical(100.0, 110.0),
                bottomLeft: Radius.Elliptical(50.0, 60.0) - Radius.Elliptical(120.0, 130.0),
                bottomRight: Radius.Zero - Radius.Elliptical(140.0, 150.0)),
            a.Subtract(b).Resolve(TextDirection.Ltr));
        Assert.Equal(
            BorderRadius.Only(
                topLeft: Radius.Elliptical(10.0, 20.0) - Radius.Elliptical(100.0, 110.0),
                topRight: Radius.Elliptical(30.0, 40.0) - Radius.Zero,
                bottomLeft: Radius.Elliptical(50.0, 60.0) - Radius.Elliptical(140.0, 150.0),
                bottomRight: Radius.Zero - Radius.Elliptical(120.0, 130.0)),
            a.Subtract(b).Resolve(TextDirection.Rtl));
    }

    [Fact(DisplayName = "BorderRadiusGeometry add")]
    public void BorderRadiusGeometryAdd()
    {
        var a = BorderRadius.Only(
            topLeft: Radius.Elliptical(10.0, 20.0),
            topRight: Radius.Elliptical(30.0, 40.0),
            bottomLeft: Radius.Elliptical(50.0, 60.0));
        var b = BorderRadiusDirectional.Only(
            topEnd: Radius.Elliptical(100.0, 110.0),
            bottomStart: Radius.Elliptical(120.0, 130.0),
            bottomEnd: Radius.Elliptical(140.0, 150.0));
        Assert.Equal(
            BorderRadius.Only(
                topLeft: Radius.Elliptical(10.0, 20.0) + Radius.Zero,
                topRight: Radius.Elliptical(30.0, 40.0) + Radius.Elliptical(100.0, 110.0),
                bottomLeft: Radius.Elliptical(50.0, 60.0) + Radius.Elliptical(120.0, 130.0),
                bottomRight: Radius.Zero + Radius.Elliptical(140.0, 150.0)),
            a.Add(b).Resolve(TextDirection.Ltr));
        Assert.Equal(
            BorderRadius.Only(
                topLeft: Radius.Elliptical(10.0, 20.0) + Radius.Elliptical(100.0, 110.0),
                topRight: Radius.Elliptical(30.0, 40.0) + Radius.Zero,
                bottomLeft: Radius.Elliptical(50.0, 60.0) + Radius.Elliptical(140.0, 150.0),
                bottomRight: Radius.Zero + Radius.Elliptical(120.0, 130.0)),
            a.Add(b).Resolve(TextDirection.Rtl));
    }

    [Fact(DisplayName = "BorderRadiusGeometry add and multiply")]
    public void BorderRadiusGeometryAddAndMultiply()
    {
        var a = BorderRadius.Only(
            topLeft: Radius.Elliptical(10.0, 20.0),
            topRight: Radius.Elliptical(30.0, 40.0),
            bottomLeft: Radius.Elliptical(50.0, 60.0));
        var b = BorderRadiusDirectional.Only(
            topEnd: Radius.Elliptical(100.0, 110.0),
            bottomStart: Radius.Elliptical(120.0, 130.0),
            bottomEnd: Radius.Elliptical(140.0, 150.0));
        Assert.Equal(
            BorderRadius.Only(
                topLeft: (Radius.Elliptical(10.0, 20.0) + Radius.Zero) / 2.0,
                topRight: (Radius.Elliptical(30.0, 40.0) + Radius.Elliptical(100.0, 110.0)) / 2.0,
                bottomLeft: (Radius.Elliptical(50.0, 60.0) + Radius.Elliptical(120.0, 130.0)) / 2.0,
                bottomRight: (Radius.Zero + Radius.Elliptical(140.0, 150.0)) / 2.0),
            (a.Add(b) * 0.5).Resolve(TextDirection.Ltr));
        Assert.Equal(
            BorderRadius.Only(
                topLeft: (Radius.Elliptical(10.0, 20.0) + Radius.Elliptical(100.0, 110.0)) / 2.0,
                topRight: (Radius.Elliptical(30.0, 40.0) + Radius.Zero) / 2.0,
                bottomLeft: (Radius.Elliptical(50.0, 60.0) + Radius.Elliptical(140.0, 150.0)) / 2.0,
                bottomRight: (Radius.Zero + Radius.Elliptical(120.0, 130.0)) / 2.0),
            (a.Add(b) * 0.5).Resolve(TextDirection.Rtl));
    }

    [Fact(DisplayName = "BorderRadiusGeometry add and subtract")]
    public void BorderRadiusGeometryAddAndSubtract()
    {
        var a = BorderRadius.Only(topLeft: Radius.Elliptical(300.0, 500.0));
        var b = BorderRadiusDirectional.Only(topEnd: Radius.Elliptical(30.0, 50.0));
        var c = BorderRadius.Only(bottomLeft: Radius.Elliptical(3.0, 5.0));

        var ltr = BorderRadius.Only(
            topLeft: Radius.Elliptical(300.0, 500.0),
            topRight: Radius.Elliptical(30.0, 50.0),
            bottomLeft: Radius.Elliptical(-3.0, -5.0));
        var rtl = BorderRadius.Only(
            topLeft: Radius.Elliptical(330.0, 550.0),
            bottomLeft: Radius.Elliptical(-3.0, -5.0));
        Assert.Equal(ltr, a.Add(b.Subtract(c)).Resolve(TextDirection.Ltr));
        Assert.Equal(rtl, a.Add(b.Subtract(c)).Resolve(TextDirection.Rtl));
    }

    [Fact(DisplayName = "BorderRadiusGeometry add and subtract, more")]
    public void BorderRadiusGeometryAddAndSubtractMore()
    {
        var a = BorderRadius.Only(
            topLeft: Radius.Elliptical(300.0, 300.0),
            topRight: Radius.Elliptical(500.0, 500.0),
            bottomLeft: Radius.Elliptical(700.0, 700.0),
            bottomRight: Radius.Elliptical(900.0, 900.0));
        var b = BorderRadiusDirectional.Only(
            topStart: Radius.Elliptical(30.0, 30.0),
            topEnd: Radius.Elliptical(50.0, 50.0),
            bottomStart: Radius.Elliptical(70.0, 70.0),
            bottomEnd: Radius.Elliptical(90.0, 90.0));
        var c = BorderRadius.Only(
            topLeft: Radius.Elliptical(3.0, 3.0),
            topRight: Radius.Elliptical(5.0, 5.0),
            bottomLeft: Radius.Elliptical(7.0, 7.0),
            bottomRight: Radius.Elliptical(9.0, 9.0));

        var ltr = BorderRadius.Only(
            topLeft: Radius.Elliptical(327.0, 327.0),
            topRight: Radius.Elliptical(545.0, 545.0),
            bottomLeft: Radius.Elliptical(763.0, 763.0),
            bottomRight: Radius.Elliptical(981.0, 981.0));
        var rtl = BorderRadius.Only(
            topLeft: Radius.Elliptical(347.0, 347.0),
            topRight: Radius.Elliptical(525.0, 525.0),
            bottomLeft: Radius.Elliptical(783.0, 783.0),
            bottomRight: Radius.Elliptical(961.0, 961.0));
        Assert.Equal(ltr, a.Add(b.Subtract(c)).Resolve(TextDirection.Ltr));
        Assert.Equal(rtl, a.Add(b.Subtract(c)).Resolve(TextDirection.Rtl));
    }

    [Fact(DisplayName = "BorderRadiusGeometry operators")]
    public void BorderRadiusGeometryOperators()
    {
        var a = BorderRadius.Only(
            topLeft: Radius.Elliptical(10.0, 20.0),
            topRight: Radius.Elliptical(30.0, 40.0),
            bottomLeft: Radius.Elliptical(50.0, 60.0));
        var b = BorderRadiusDirectional.Only(
            topEnd: Radius.Elliptical(100.0, 110.0),
            bottomStart: Radius.Elliptical(120.0, 130.0),
            bottomEnd: Radius.Elliptical(140.0, 150.0));

        var ltr = BorderRadius.Only(
            topLeft: Radius.Elliptical(5.0, 10.0),
            topRight: Radius.Elliptical(65.0, 75.0),
            bottomLeft: Radius.Elliptical(85.0, 95.0),
            bottomRight: Radius.Elliptical(70.0, 75.0));
        var rtl = BorderRadius.Only(
            topLeft: Radius.Elliptical(55.0, 65.0),
            topRight: Radius.Elliptical(15.0, 20.0),
            bottomLeft: Radius.Elliptical(95.0, 105.0),
            bottomRight: Radius.Elliptical(60.0, 65.0));
        Assert.Equal(ltr, a.Add(b.Subtract(a) * 0.5).Resolve(TextDirection.Ltr));
        Assert.Equal(rtl, a.Add(b.Subtract(a) * 0.5).Resolve(TextDirection.Rtl));
        Assert.Equal(a, a.Add(b.Subtract(a) * 0.0).Resolve(TextDirection.Ltr));
        Assert.Equal(b.Resolve(TextDirection.Rtl), a.Add(b.Subtract(a) * 1.0).Resolve(TextDirection.Rtl));
    }

    [Fact(DisplayName = "BorderRadius copyWith, merge, ==, hashCode basics")]
    public void BorderRadiusCopyWithMergeHashCodeBasics()
    {
        var firstRadius = BorderRadius.All(Radius.Circular(5.0));
        BorderRadius secondRadius = firstRadius.CopyWith();
        Assert.Equal(secondRadius, firstRadius);
        Assert.Equal(secondRadius.GetHashCode(), firstRadius.GetHashCode());
    }

    [Fact(DisplayName = "BorderRadius copyWith parameters")]
    public void BorderRadiusCopyWithParameters()
    {
        var radius = Radius.Circular(10.0);
        var borderRadius = BorderRadius.All(radius);
        Assert.Equal(Radius.Zero, borderRadius.CopyWith(topLeft: Radius.Zero).TopLeft);
        Assert.Equal(borderRadius, borderRadius.CopyWith(topLeft: Radius.Zero).CopyWith(topLeft: radius));
        Assert.Equal(Radius.Zero, borderRadius.CopyWith(topRight: Radius.Zero).TopRight);
        Assert.Equal(borderRadius, borderRadius.CopyWith(topRight: Radius.Zero).CopyWith(topRight: radius));
        Assert.Equal(Radius.Zero, borderRadius.CopyWith(bottomLeft: Radius.Zero).BottomLeft);
        Assert.Equal(borderRadius, borderRadius.CopyWith(bottomLeft: Radius.Zero).CopyWith(bottomLeft: radius));
        Assert.Equal(Radius.Zero, borderRadius.CopyWith(bottomRight: Radius.Zero).BottomRight);
        Assert.Equal(borderRadius, borderRadius.CopyWith(bottomRight: Radius.Zero).CopyWith(bottomRight: radius));
    }

    [DebugOnlyFact(DisplayName = "BorderRadiusGeometry factories")]
    public void BorderRadiusGeometryFactories()
    {
        var radius5 = Radius.Circular(5.0);
        var radius10 = Radius.Circular(10.0);
        var radius15 = Radius.Circular(15.0);
        var radius20 = Radius.Circular(20.0);
        Assert.Equal(BorderRadius.All(radius10), BorderRadiusGeometry.All(radius10));
        Assert.Equal(BorderRadius.Circular(10.0), BorderRadiusGeometry.Circular(10.0));
        Assert.Equal(
            BorderRadius.Horizontal(left: radius5, right: radius10),
            BorderRadiusGeometry.Horizontal(left: radius5, right: radius10));
        Assert.Equal(
            BorderRadiusDirectional.Horizontal(start: radius5, end: radius10),
            BorderRadiusGeometry.Horizontal(start: radius5, end: radius10));
        Assert.ThrowsAny<AssertionError>(() => BorderRadiusGeometry.Horizontal(start: radius5, left: radius10));
        Assert.ThrowsAny<AssertionError>(() => BorderRadiusGeometry.Horizontal(end: radius5, right: radius10));
        Assert.ThrowsAny<AssertionError>(() => BorderRadiusGeometry.Horizontal(
            end: radius5,
            right: radius10,
            start: radius5,
            left: radius10));
        Assert.Equal(
            BorderRadius.Only(topLeft: radius5, topRight: radius10, bottomLeft: radius15, bottomRight: radius20),
            BorderRadiusGeometry.Only(
                topLeft: radius5,
                topRight: radius10,
                bottomLeft: radius15,
                bottomRight: radius20));
        Assert.Equal(
            BorderRadiusDirectional.Only(
                topStart: radius5,
                topEnd: radius10,
                bottomStart: radius15,
                bottomEnd: radius20),
            BorderRadiusGeometry.Directional(
                topStart: radius5,
                topEnd: radius10,
                bottomStart: radius15,
                bottomEnd: radius20));
        Assert.Equal(
            BorderRadius.Vertical(top: radius5, bottom: radius10),
            BorderRadiusGeometry.Vertical(top: radius5, bottom: radius10));
        Assert.Equal(BorderRadius.Zero, BorderRadiusGeometry.Zero);
    }
}
