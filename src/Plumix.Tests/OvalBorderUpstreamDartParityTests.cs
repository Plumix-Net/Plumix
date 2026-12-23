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

// Dart parity source: flutter/packages/flutter/test/painting/oval_border_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class OvalBorderUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "OvalBorder defaults")]
    public void OvalBorderDefaults()
    {
        var border = new OvalBorder();
        Assert.Equal(BorderSide.None, border.Side);
    }

    [Fact(DisplayName = "OvalBorder copyWith, ==, hashCode")]
    public void OvalBorderCopyWithHashCode()
    {
        Assert.Equal(new OvalBorder().CopyWith(), new OvalBorder());
        Assert.Equal(new OvalBorder().CopyWith().GetHashCode(), new OvalBorder().GetHashCode());
        var side = new BorderSide(width: 10.0, color: new Color(0xff123456));
        Assert.Equal(new OvalBorder(side: side), new OvalBorder().CopyWith(side: side));
    }

    [Fact(DisplayName = "OvalBorder")]
    public void OvalBorderTest()
    {
        var c10 = new OvalBorder(side: new BorderSide(width: 10.0));
        var c15 = new OvalBorder(side: new BorderSide(width: 15.0));
        var c20 = new OvalBorder(side: new BorderSide(width: 20.0));
        Assert.Equal(EdgeInsets.All(10.0), c10.Dimensions);
        Assert.Equal(c20, c10.Scale(2.0));
        Assert.Equal(c10, c20.Scale(0.5));
        Assert.Equal(c10, ShapeBorder.Lerp(c10, c20, 0.0));
        Assert.Equal(c15, ShapeBorder.Lerp(c10, c20, 0.5));
        Assert.Equal(c20, ShapeBorder.Lerp(c10, c20, 1.0));
        PaintAssert.PathThat(
            c10.GetInnerPath(Rect.FromLTWH(0.0, 0.0, 100.0, 40.0)),
            includes: (Offset[])
            [
                new Offset(12.0, 19.0),
                new Offset(50.0, 10.0),
                new Offset(88.0, 19.0),
                new Offset(50.0, 29.0),
            ],
            excludes: (Offset[])
            [
                new Offset(17.0, 26.0),
                new Offset(15.0, 15.0),
                new Offset(74.0, 10.0),
                new Offset(76.0, 28.0),
            ]);
        PaintAssert.PathThat(
            c10.GetOuterPath(Rect.FromLTWH(0.0, 0.0, 100.0, 20.0)),
            includes: (Offset[])
            [
                new Offset(2.0, 9.0),
                new Offset(50.0, 0.0),
                new Offset(98.0, 9.0),
                new Offset(50.0, 19.0),
            ],
            excludes: (Offset[])
            [
                new Offset(7.0, 16.0),
                new Offset(10.0, 2.0),
                new Offset(84.0, 1.0),
                new Offset(86.0, 18.0),
            ]);
    }
}
