using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using Path = Plumix.UI.Path;

// Dart parity source: flutter/packages/flutter/test/painting/star_border_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class StarBorderDartParityTests
{
    [Fact(DisplayName = "StarBorder defaults")]
    public void StarBorderDefaults()
    {
        var star = new StarBorder();
        Assert.Equal(BorderSide.None, star.Side);
        Assert.Equal(5.0, star.Points);
        Assert.Equal(0.4, star.InnerRadiusRatio);
        Assert.Equal(0.0, star.Rotation);
        Assert.Equal(0.0, star.PointRounding);
        Assert.Equal(0.0, star.ValleyRounding);
        Assert.Equal(0.0, star.Squash);

        var polygon = StarBorder.Polygon();
        Assert.Equal(5.0, polygon.Points);
        Assert.Equal(0.0, polygon.PointRounding);
        Assert.Equal(0.0, polygon.Rotation);
        Assert.Equal(0.0, polygon.Squash);
    }

    [Fact(DisplayName = "StarBorder copyWith, ==, hashCode")]
    public void StarBorderCopyWithHashCode()
    {
        var side = new BorderSide(width: 10.0, color: new Color(0xff123456));
        StarBorder copy = new StarBorder().CopyWith(
            side: side,
            points: 3.0,
            innerRadiusRatio: 0.1,
            pointRounding: 0.2,
            valleyRounding: 0.3,
            rotation: 180.0,
            squash: 0.4);
        var expected = new StarBorder(
            side: side,
            points: 3.0,
            innerRadiusRatio: 0.1,
            pointRounding: 0.2,
            valleyRounding: 0.3,
            rotation: 180.0,
            squash: 0.4);
        Assert.Equal(new StarBorder().CopyWith(), new StarBorder());
        Assert.Equal(expected, copy);
        Assert.Equal(expected.GetHashCode(), copy.GetHashCode());

        // Test that all properties are checked in operator==
        Assert.NotEqual(new StarBorderSubclass(), new StarBorder());
        Assert.False(copy.Equals("Not a StarBorder"));

        // Test that two StarBorders where the only difference is polygon vs star
        // constructor compare as different (which they are, because
        // _innerRadiusRatio is null on the polygon).
        Assert.NotEqual(
            StarBorder.Polygon(sides: 3.0, pointRounding: 0.2, rotation: 180.0, squash: 0.4),
            new StarBorder(points: 3.0, innerRadiusRatio: 1.0, pointRounding: 0.2, rotation: 180.0, squash: 0.4));

        // Test that copies are unequal whenever any one of the properties changes.
        Assert.Equal(copy, copy);
        Assert.NotEqual(copy.CopyWith(side: new BorderSide()), copy);
        Assert.NotEqual(copy.CopyWith(points: 10.0), copy);
        Assert.NotEqual(copy.CopyWith(innerRadiusRatio: 0.5), copy);
        Assert.NotEqual(copy.CopyWith(pointRounding: 0.5), copy);
        Assert.NotEqual(copy.CopyWith(valleyRounding: 0.5), copy);
        Assert.NotEqual(copy.CopyWith(rotation: 10.0), copy);
        Assert.NotEqual(copy.CopyWith(squash: 0.0), copy);
    }

    [Fact(DisplayName = "StarBorder doesn't try to scale an infinite scale matrix")]
    public void StarBorderDoesntTryToScaleAnInfiniteScaleMatrix()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: SizedBox.Square(
                dimension: 100.0,
                child: new Stack(
                    children:
                    [
                        Positioned.FromRelativeRect(
                            rect: RelativeRect.FromLTRB(100.0, 100.0, 100.0, 100.0),
                            child: new Container(decoration: new ShapeDecoration(
                                Color: new Color(0xFF00FF00),
                                Shape: new StarBorder()))),
                    ])))));
        Assert.Null(tester.TakeException());
    }

    // Upstream compares goldens in one test per border type; the geometry is checked here instead.
    [Fact(DisplayName = "StarBorder lerped with StarBorder, CircleBorder, RoundedRectangleBorder, StadiumBorder")]
    public void StarBorderLerpedWithOtherBorders()
    {
        var star = new StarBorder();
        var rect = Rect.FromLTWH(0.0, 0.0, 200.0, 100.0);
        ShapeBorder[] others =
        [
            new StarBorder(
                points: 6.0,
                pointRounding: 0.5,
                valleyRounding: 0.5,
                innerRadiusRatio: 0.5,
                rotation: 90.0),
            new CircleBorder(),
            new CircleBorder(eccentricity: 0.6),
            new RoundedRectangleBorder(),
            new RoundedRectangleBorder(borderRadius: BorderRadius.Only(
                bottomLeft: Radius.Circular(10.0),
                bottomRight: Radius.Circular(10.0))),
            new StadiumBorder(),
        ];
        foreach (ShapeBorder other in others)
        {
            foreach (double t in (double[])[0.2, 0.7, 1.0])
            {
                foreach (ShapeBorder? lerped in (ShapeBorder?[])[star.LerpTo(other, t), star.LerpFrom(other, t)])
                {
                    Assert.NotNull(lerped);
                    Path path = lerped.GetOuterPath(rect);
                    Assert.True(path.Contains(rect.Center));
                    Assert.False(path.Contains(new Offset(-1.0, 50.0)));
                }
            }
        }
    }

    private sealed record StarBorderSubclass : StarBorder
    {
        public StarBorderSubclass()
        {
        }
    }
}
