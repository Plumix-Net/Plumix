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

// Dart parity source: flutter/packages/flutter/test/widgets/widget_state_property_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class WidgetStatePropertyUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "toString formats correctly")]
    public void ToStringFormatsCorrectly()
    {
        WidgetStateProperty<Color?> colorProperty = new WidgetStatePropertyAll<Color?>(new Color(0xFFFFFFFF));
        Assert.Equal($"WidgetStatePropertyAll({new Color(0xffffffff)})", colorProperty.ToString());

        WidgetStateProperty<double?> doubleProperty = new WidgetStatePropertyAll<double?>(33.0 + (double)1 / 3);
        Assert.Equal("WidgetStatePropertyAll(33.3)", doubleProperty.ToString());
    }

    [Fact(DisplayName = "Can interpolate between two WidgetStateProperty's")]
    public void CanInterpolateBetweenTwoWidgetStatePropertys()
    {
        WidgetStateProperty<TextStyle?> textStyle1 = new WidgetStatePropertyAll<TextStyle?>(new TextStyle(
            FontSize: 14.0));
        WidgetStateProperty<TextStyle?> textStyle2 = new WidgetStatePropertyAll<TextStyle?>(new TextStyle(
            FontSize: 20.0));

        // Using `0.0` interpolation value.
        TextStyle textStyle =
            WidgetStateProperty<TextStyle?>.Lerp(textStyle1, textStyle2, 0.0, TextStyle.Lerp)!.Resolve(
            Enabled)!;
        Assert.Equal(14.0, textStyle.FontSize);

        // Using `0.5` interpolation value.
        textStyle = WidgetStateProperty<TextStyle?>.Lerp(textStyle1, textStyle2, 0.5, TextStyle.Lerp)!.Resolve(
            Enabled)!;
        Assert.Equal(17.0, textStyle.FontSize);

        // Using `1.0` interpolation value.
        textStyle = WidgetStateProperty<TextStyle?>.Lerp(textStyle1, textStyle2, 1.0, TextStyle.Lerp)!.Resolve(
            Enabled)!;
        Assert.Equal(20.0, textStyle.FontSize);
    }

    [Fact(DisplayName = "WidgetStateBorderSide.lerp()")]
    public void WidgetStateBorderSideLerpTest()
    {
        var borderSide1 = new WidgetStatePropertyAll<BorderSide?>(new BorderSide(
            color: new Color(0xffff0000),
            width: 4.0));
        var borderSide2 = new WidgetStatePropertyAll<BorderSide?>(new BorderSide(
            color: new Color(0xff0000ff),
            width: 12.0));

        // Using `0.0` interpolation value.
        BorderSide borderSide = WidgetStateBorderSide.Lerp(borderSide1, borderSide2, 0.0)!.Resolve(Enabled)!.Value;
        AssertSameColor(new Color(0xffff0000), borderSide.Color);
        Assert.Equal(4.0, borderSide.Width);

        // Using `0.5` interpolation value.
        borderSide = WidgetStateBorderSide.Lerp(borderSide1, borderSide2, 0.5)!.Resolve(Enabled)!.Value;
        AssertSameColor(new Color(0xff7f007f), borderSide.Color);
        Assert.Equal(8.0, borderSide.Width);

        // Using `1.0` interpolation value.
        borderSide = WidgetStateBorderSide.Lerp(borderSide1, borderSide2, 1.0)!.Resolve(Enabled)!.Value;
        AssertSameColor(new Color(0xff0000ff), borderSide.Color);
        Assert.Equal(12.0, borderSide.Width);
    }

    private static readonly HashSet<WidgetState> Enabled = [];
}
