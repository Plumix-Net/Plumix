using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using Path = Plumix.UI.Path;

// Dart parity source: flutter/packages/flutter/test/painting/notched_shapes_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class NotchedShapesDartParityTests
{
    [Fact(DisplayName = "CircularNotchedRectangle guest and host don't overlap")]
    public void GuestAndHostDontOverlap()
    {
        var shape = new CircularNotchedRectangle();
        var host = Rect.FromLTRB(0.0, 100.0, 300.0, 300.0);
        var guest = Rect.FromLTWH(50.0, 50.0, 10.0, 10.0);

        Path actualPath = shape.GetOuterPath(host, guest);
        var expectedPath = new Path();
        expectedPath.AddRect(host);

        Assert.Null(PathMatchers.CoversSameAreaAs(
            actualPath,
            expectedPath,
            areaToCompare: host.Inflate(5.0),
            sampleSize: 40));
    }

    [Fact(DisplayName = "CircularNotchedRectangle guest center above host")]
    public void GuestCenterAboveHost()
    {
        var shape = new CircularNotchedRectangle();
        var host = Rect.FromLTRB(0.0, 100.0, 300.0, 300.0);
        var guest = Rect.FromLTRB(190.0, 85.0, 210.0, 105.0);

        Path actualPath = shape.GetOuterPath(host, guest);

        Assert.True(PathDoesNotContainCircle(actualPath, guest));
    }

    [Fact(DisplayName = "CircularNotchedRectangle guest center below host")]
    public void GuestCenterBelowHost()
    {
        var shape = new CircularNotchedRectangle();
        var host = Rect.FromLTRB(0.0, 100.0, 300.0, 300.0);
        var guest = Rect.FromLTRB(190.0, 95.0, 210.0, 115.0);

        Path actualPath = shape.GetOuterPath(host, guest);

        Assert.True(PathDoesNotContainCircle(actualPath, guest));
    }

    [Fact(DisplayName = "CircularNotchedRectangle inverted guest center above host")]
    public void InvertedGuestCenterAboveHost()
    {
        var shape = new CircularNotchedRectangle(inverted: true);
        var host = Rect.FromLTRB(0.0, 100.0, 300.0, 300.0);
        var guest = Rect.FromLTRB(190.0, 285.0, 210.0, 305.0);

        Path actualPath = shape.GetOuterPath(host, guest);

        Assert.True(PathDoesNotContainCircle(actualPath, guest));
    }

    [Fact(DisplayName = "CircularNotchedRectangle inverted guest center below host")]
    public void InvertedGuestCenterBelowHost()
    {
        var shape = new CircularNotchedRectangle(inverted: true);
        var host = Rect.FromLTRB(0.0, 100.0, 300.0, 300.0);
        var guest = Rect.FromLTRB(190.0, 295.0, 210.0, 315.0);

        Path actualPath = shape.GetOuterPath(host, guest);

        Assert.True(PathDoesNotContainCircle(actualPath, guest));
    }

    [Fact(DisplayName = "CircularNotchedRectangle no guest is ok")]
    public void NoGuestIsOk()
    {
        var host = Rect.FromLTRB(0.0, 100.0, 300.0, 300.0);
        Assert.Null(PathMatchers.CoversSameAreaAs(
            new CircularNotchedRectangle().GetOuterPath(host, null),
            DartMatchers.Also(
                new Path(),
                it =>
                {
                    it.AddRect(host);
                }),
            areaToCompare: host.Inflate(800.0),
            sampleSize: 100));
    }

    [Fact(DisplayName = "CircularNotchedRectangle AutomaticNotchedShape - with guest")]
    public void AutomaticNotchedShapeWithGuest()
    {
        Assert.Null(PathMatchers.CoversSameAreaAs(
            new AutomaticNotchedShape(new RoundedRectangleBorder(), new RoundedRectangleBorder()).GetOuterPath(
                Rect.FromLTWH(-200.0, -100.0, 50.0, 100.0),
                Rect.FromLTWH(-175.0, -110.0, 100.0, 100.0)),
            DartMatchers.Also(
                new Path(),
                it =>
                {
                    it.MoveTo(-200.0, -100.0);
                    it.LineTo(-150.0, -100.0);
                    it.LineTo(-150.0, -10.0);
                    it.LineTo(-175.0, -10.0);
                    it.LineTo(-175.0, 0.0);
                    it.LineTo(-200.0, 0.0);
                    it.Close();
                }),
            areaToCompare: Rect.FromLTWH(-300.0, -300.0, 600.0, 600.0),
            sampleSize: 100));
    }

    [Fact(DisplayName = "CircularNotchedRectangle AutomaticNotchedShape - no guest")]
    public void AutomaticNotchedShapeNoGuest()
    {
        Assert.Null(PathMatchers.CoversSameAreaAs(
            new AutomaticNotchedShape(new RoundedRectangleBorder(), new RoundedRectangleBorder()).GetOuterPath(
                Rect.FromLTWH(-200.0, -100.0, 50.0, 100.0),
                null),
            DartMatchers.Also(
                new Path(),
                it =>
                {
                    it.MoveTo(-200.0, -100.0);
                    it.LineTo(-150.0, -100.0);
                    it.LineTo(-150.0, 0.0);
                    it.LineTo(-200.0, 0.0);
                    it.Close();
                }),
            areaToCompare: Rect.FromLTWH(-300.0, -300.0, 600.0, 600.0),
            sampleSize: 100));
    }

    private static bool PathDoesNotContainCircle(Path path, Rect circleBounds)
    {
        Assert.True(circleBounds.Width == circleBounds.Height);
        double radius = circleBounds.Width / 2.0;

        for (double theta = 0.0; theta <= 2.0 * Math.PI; theta += Math.PI / 20.0)
        {
            for (double i = 0.0; i < 1.0; i += 0.01)
            {
                double x = i * radius * Math.Cos(theta);
                double y = i * radius * Math.Sin(theta);
                if (path.Contains(new Offset(x, y) + circleBounds.Center))
                {
                    return false;
                }
            }
        }
        return true;
    }
}
