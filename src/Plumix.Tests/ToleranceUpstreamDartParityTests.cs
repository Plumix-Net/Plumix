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

// Dart parity source: flutter/packages/flutter/test/physics/tolerance_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ToleranceUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Tolerance control test")]
    public void ToleranceControlTest()
    {
        DartMatchers.HasOneLineDescription(Tolerance.DefaultTolerance.ToString());
    }
}
