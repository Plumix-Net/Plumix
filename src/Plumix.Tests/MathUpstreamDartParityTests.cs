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

// Dart parity source: flutter/packages/flutter/test/foundation/math_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class MathUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "clampDouble")]
    public void ClampDouble()
    {
        Assert.Equal(0.0, CurveFormat.ClampDouble(-1.0, 0.0, 1.0));
        Assert.Equal(1.0, CurveFormat.ClampDouble(2.0, 0.0, 1.0));
        Assert.Equal(1.0, CurveFormat.ClampDouble(double.PositiveInfinity, 0.0, 1.0));
        Assert.Equal(0.0, CurveFormat.ClampDouble(-double.PositiveInfinity, 0.0, 1.0));
        Assert.Equal(double.PositiveInfinity, CurveFormat.ClampDouble(double.NaN, 0.0, double.PositiveInfinity));
    }
}
