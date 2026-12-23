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

// Dart parity source: flutter/packages/flutter/test/painting/box_painter_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class BoxPainterUpstreamDartParityTests : UpstreamDartTestBase
{
    private void TearDown()
    {
        RenderingDebug.DisableShadows = true;
    }

    [Fact(DisplayName = "BorderSide control test")]
    public void BorderSideControlTest()
    {
        try
        {
            var side1 = new BorderSide();
            BorderSide side2 = side1.CopyWith(color: new Color(0xFF00FFFF), width: 2.0, style: BorderStyle.Solid);

            DartMatchers.HasOneLineDescription(side1.ToString());
            Assert.NotEqual(side2.GetHashCode(), side1.GetHashCode());

            Assert.Equal(new Color(0xFF00FFFF), side2.Color);
            Assert.Equal(2.0, side2.Width);
            Assert.Equal(BorderStyle.Solid, side2.Style);

            Assert.Equal(side1, BorderSide.Lerp(side1, side2, 0.0));
            Assert.Equal(side2, BorderSide.Lerp(side1, side2, 1.0));
            Assert.Equal(
                new BorderSide(color: Color.Lerp(new Color(0xFF000000), new Color(0xFF00FFFF), 0.5)!, width: 1.5),
                BorderSide.Lerp(side1, side2, 0.5));

            BorderSide side3 = side2.CopyWith(style: BorderStyle.None);
            BorderSide interpolated = BorderSide.Lerp(side2, side3, 0.2);
            Assert.Equal(BorderStyle.Solid, interpolated.Style);
            Assert.Equal(side2.Color.WithOpacity(0.8), interpolated.Color);

            interpolated = BorderSide.Lerp(side3, side2, 0.2);
            Assert.Equal(BorderStyle.Solid, interpolated.Style);
            Assert.Equal(side2.Color.WithOpacity(0.2), interpolated.Color);
        }
        finally
        {
            TearDown();
        }
    }

    [DebugOnlyFact(DisplayName = "BorderSide toString test")]
    public void BorderSideToStringTest()
    {
        try
        {
            var side1 = new BorderSide();
            BorderSide side2 = side1.CopyWith(color: new Color(0xFF00FFFF), width: 2.0, style: BorderStyle.Solid);

            Assert.Equal("BorderSide", side1.ToString());
            Assert.Equal($"BorderSide(color: {new Color(0xff00ffff)}, width: 2.0)", side2.ToString());
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName = "Border control test")]
    public void BorderControlTest()
    {
        try
        {
            var border1 = Border.All(width: 4.0);
            Border border2 = Border.Lerp(null, border1, 0.25)!;
            Border border3 = Border.Lerp(border1, null, 0.25)!;

            DartMatchers.HasOneLineDescription(border1.ToString());
            Assert.NotEqual(border2.GetHashCode(), border1.GetHashCode());

            Assert.Equal(1.0, border2.Top.Width);
            Assert.Equal(3.0, border3.Bottom.Width);

            Border border4 = Border.Lerp(border2, border3, 0.5)!;
            Assert.Equal(2.0, border4.Left.Width);
        }
        finally
        {
            TearDown();
        }
    }

    [DebugOnlyFact(DisplayName = "Border toString test")]
    public void BorderToStringTest()
    {
        try
        {
            Assert.Equal("Border.all(BorderSide(width: 4.0))", Border.All(width: 4.0).ToString());
            Assert.Equal(
                "Border.all(BorderSide(width: 3.0))",
                new Border(
                    top: new BorderSide(width: 3.0),
                    right: new BorderSide(width: 3.0),
                    bottom: new BorderSide(width: 3.0),
                    left: new BorderSide(width: 3.0)).ToString());
        }
        finally
        {
            TearDown();
        }
    }
}
