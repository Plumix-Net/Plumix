using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/button_style_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class ButtonStyleUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "ButtonStyle copyWith, merge, ==, hashCode basics")]
    public void ButtonStyleCopyWithMergeHashCodeBasics()
    {
        Assert.Equal(new ButtonStyle().CopyWith(), new ButtonStyle());
        Assert.Equal(new ButtonStyle(), new ButtonStyle().Merge(new ButtonStyle()));
        Assert.Equal(new ButtonStyle().CopyWith().GetHashCode(), new ButtonStyle().GetHashCode());
    }

    [Fact(DisplayName = "ButtonStyle lerp special cases")]
    public void ButtonStyleLerpSpecialCases()
    {
        Assert.Null(ButtonStyle.Lerp(null, null, 0));
        var data = new ButtonStyle();
        Assert.True(ReferenceEquals(ButtonStyle.Lerp(data, data, 0.5), data));
    }

    [Fact(DisplayName = "ButtonStyle.lerp BorderSide")]
    public void ButtonStyleLerpBorderSide()
    {
        // This is regression test for https://github.com/flutter/flutter/pull/78051
        Assert.Null(ButtonStyle.Lerp(null, null, 0));
        Assert.Null(ButtonStyle.Lerp(null, null, 0.5));
        Assert.Null(ButtonStyle.Lerp(null, null, 1));

        var blackSide = new BorderSide();
        var whiteSide = new BorderSide(color: new Color(0xFFFFFFFF));
        var emptyBlackSide = new BorderSide(width: 0, color: new Color(0x00000000));

        var blackStyle = new ButtonStyle(Side: new WidgetStatePropertyAll<BorderSide?>(blackSide));
        var whiteStyle = new ButtonStyle(Side: new WidgetStatePropertyAll<BorderSide?>(whiteSide));

        // WidgetState.all<Foo>(value) properties resolve to value
        // for any set of MaterialStates.
        var states = new HashSet<WidgetState>();

        Assert.Equal(blackSide, ButtonStyle.Lerp(blackStyle, blackStyle, 0)?.Side?.Resolve(states));
        Assert.Equal(blackSide, ButtonStyle.Lerp(blackStyle, blackStyle, 0.5)?.Side?.Resolve(states));
        Assert.Equal(blackSide, ButtonStyle.Lerp(blackStyle, blackStyle, 1)?.Side?.Resolve(states));

        Assert.Equal(blackSide, ButtonStyle.Lerp(blackStyle, null, 0)?.Side?.Resolve(states));
        Assert.Equal(
            BorderSide.Lerp(blackSide, emptyBlackSide, 0.5),
            ButtonStyle.Lerp(blackStyle, null, 0.5)?.Side?.Resolve(states));
        Assert.Equal(emptyBlackSide, ButtonStyle.Lerp(blackStyle, null, 1)?.Side?.Resolve(states));

        Assert.Equal(emptyBlackSide, ButtonStyle.Lerp(null, blackStyle, 0)?.Side?.Resolve(states));
        Assert.Equal(
            BorderSide.Lerp(emptyBlackSide, blackSide, 0.5),
            ButtonStyle.Lerp(null, blackStyle, 0.5)?.Side?.Resolve(states));
        Assert.Equal(blackSide, ButtonStyle.Lerp(null, blackStyle, 1)?.Side?.Resolve(states));

        Assert.Equal(blackSide, ButtonStyle.Lerp(blackStyle, whiteStyle, 0)?.Side?.Resolve(states));
        Assert.Equal(
            BorderSide.Lerp(blackSide, whiteSide, 0.5),
            ButtonStyle.Lerp(blackStyle, whiteStyle, 0.5)?.Side?.Resolve(states));
        Assert.Equal(whiteSide, ButtonStyle.Lerp(blackStyle, whiteStyle, 1)?.Side?.Resolve(states));
    }
}
