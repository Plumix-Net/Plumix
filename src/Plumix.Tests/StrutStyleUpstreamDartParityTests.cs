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

// Dart parity source: flutter/packages/flutter/test/painting/strut_style_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class StrutStyleUpstreamDartParityTests : UpstreamDartTestBase
{
    [DebugOnlyFact(DisplayName = "StrutStyle diagnostics test")]
    public void StrutStyleDiagnosticsTest()
    {
        var s0 = new StrutStyle(FontFamily: "Serif", FontSize: 14.0);
        Assert.Equal("StrutStyle(family: Serif, size: 14.0)", s0.ToString());

        var s1 = new StrutStyle(FontFamily: "Serif", FontSize: 14.0, ForceStrutHeight: true);
        Assert.Equal("Serif", s1.FontFamily);
        Assert.Equal(14.0, s1.FontSize);
        Assert.Equal(s1, s1);
        Assert.Equal("StrutStyle(family: Serif, size: 14.0, <strut height forced>)", s1.ToString());

        var s2 = new StrutStyle(FontFamily: "Serif", FontSize: 14.0, ForceStrutHeight: false);
        Assert.Equal("StrutStyle(family: Serif, size: 14.0, <strut height normal>)", s2.ToString());

        var s3 = new StrutStyle();
        Assert.Equal("StrutStyle", s3.ToString());

        var s4 = new StrutStyle(ForceStrutHeight: false);
        Assert.Equal("StrutStyle(<strut height normal>)", s4.ToString());

        var s5 = new StrutStyle(ForceStrutHeight: true);
        Assert.Equal("StrutStyle(<strut height forced>)", s5.ToString());

        var s6 = new StrutStyle(Height: 14.0, LeadingDistribution: TextLeadingDistribution.Even);
        Assert.Equal("StrutStyle(height: 14.0x, leadingDistribution: even)", s6.ToString());

        var s7 = new StrutStyle(Height: 14.0, LeadingDistribution: TextLeadingDistribution.Proportional);
        Assert.Equal("StrutStyle(height: 14.0x, leadingDistribution: proportional)", s7.ToString());

        Assert.NotEqual(s7, s6);
    }
}
