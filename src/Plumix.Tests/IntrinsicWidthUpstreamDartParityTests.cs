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

// Dart parity source: flutter/packages/flutter/test/widgets/intrinsic_width_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class IntrinsicWidthUpstreamDartParityTests : UpstreamDartTestBase
{
    [DebugOnlyFact(DisplayName = "Intrinsic stepWidth, stepHeight")]
    public void IntrinsicStepWidthStepHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/25224
        Widget BuildFrame(double? stepWidth, double? stepHeight)
        {
            return new Center(child: new IntrinsicWidth(
                stepWidth: stepWidth,
                stepHeight: stepHeight,
                child: new SizedBox(width: 100.0, height: 50.0)));
        }

        tester.PumpWidget(BuildFrame(null, null));
        Assert.Equal(new Size(100.0, 50.0), tester.GetSize(Find.ByType<IntrinsicWidth>()));

        tester.PumpWidget(BuildFrame(0.0, 0.0));
        Assert.Equal(new Size(100.0, 50.0), tester.GetSize(Find.ByType<IntrinsicWidth>()));

        Assert.ThrowsAny<AssertionError>(() => BuildFrame(-1.0, 0.0));
        Assert.ThrowsAny<AssertionError>(() => BuildFrame(0.0, -1.0));
    }
}
