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

// Dart parity source: flutter/packages/flutter/test/painting/decoration_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class DecorationUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Decoration.lerp()")]
    public void DecorationLerp()
    {
        var a = new BoxDecoration(Color: new Color(0xFFFFFFFF));
        var b = new BoxDecoration(Color: new Color(0x00000000));

        var c = (BoxDecoration)Decoration.Lerp(a, b, 0.0)!;
        Assert.Equal(a.Color, c.Color);

        c = (BoxDecoration)Decoration.Lerp(a, b, 0.25)!;
        Assert.Equal(Color.Lerp(new Color(0xFFFFFFFF), new Color(0x00000000), 0.25), c.Color);

        c = (BoxDecoration)Decoration.Lerp(a, b, 1.0)!;
        Assert.Equal(b.Color, c.Color);
    }

    [Fact(DisplayName = "Decoration.lerp identical a,b")]
    public void DecorationLerpIdenticalAB()
    {
        Assert.Null(Decoration.Lerp(null, null, 0.0));
        Decoration decoration = new BoxDecoration();
        Assert.True(ReferenceEquals(Decoration.Lerp(decoration, decoration, 0.5), decoration));
    }

    [Fact(DisplayName = "Decoration equality")]
    public void DecorationEquality()
    {
        var a = new BoxDecoration(Color: new Color(0xFFFFFFFF), BoxShadow: [new BoxShadow()]);

        var b = new BoxDecoration(Color: new Color(0xFFFFFFFF), BoxShadow: [new BoxShadow()]);

        Assert.Equal(b.GetHashCode(), a.GetHashCode());
        Assert.Equal(b, a);
    }

    [Fact(DisplayName = "Decoration.lerp with unrelated decorations")]
    public void DecorationLerpWithUnrelatedDecorations()
    {
        Assert.IsAssignableFrom<FlutterLogoDecoration>(Decoration.Lerp(
            new FlutterLogoDecoration(),
            new BoxDecoration(),
            0.0));
        Assert.IsAssignableFrom<FlutterLogoDecoration>(Decoration.Lerp(
            new FlutterLogoDecoration(),
            new BoxDecoration(),
            0.25));
        Assert.IsAssignableFrom<BoxDecoration>(Decoration.Lerp(
            new FlutterLogoDecoration(),
            new BoxDecoration(),
            0.75));
        Assert.IsAssignableFrom<BoxDecoration>(Decoration.Lerp(new FlutterLogoDecoration(), new BoxDecoration(), 1.0));
    }
}
