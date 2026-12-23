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

// Dart parity source: flutter/packages/flutter/test/painting/edge_insets_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class EdgeInsetsUpstreamDartParityTests : UpstreamDartTestBase
{
    [DebugOnlyFact(DisplayName = "EdgeInsetsDirectional.resolve with null TextDirection asserts")]
    public void EdgeInsetsDirectionalResolveWithNullTextDirectionAsserts()
    {
        var edgeInsets = EdgeInsetsDirectional.All(10.0);

        FlutterError error1 = Assert.ThrowsAny<FlutterError>(() => edgeInsets.Resolve(null));
        Assert.Contains("No TextDirection found.", error1.Message);
        Assert.Contains("without a Directionality ancestor", error1.Message);
    }
}
