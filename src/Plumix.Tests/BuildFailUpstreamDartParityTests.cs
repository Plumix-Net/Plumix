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

// Dart parity source: flutter/packages/flutter/test/widgets/build_fail_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class BuildFailUpstreamDartParityTests : UpstreamDartTestBase
{
    [DebugOnlyFact(DisplayName = "Build method that returns context.widget throws FlutterError")]
    public void BuildMethodThatReturnsContextWidgetThrowsFlutterError()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for: https://github.com/flutter/flutter/issues/25041
        tester.PumpWidget(new Builder(builder: context => context.Widget));
        Assert.IsAssignableFrom<FlutterError>(tester.TakeException());
    }
}
