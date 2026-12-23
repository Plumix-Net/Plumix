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

// Dart parity source: flutter/packages/flutter/test/services/mouse_tracking_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class MouseTrackingUpstreamDartParityTests : UpstreamDartTestBase
{
    [DebugOnlyFact(DisplayName = "MouseTrackerAnnotation has correct toString")]
    public void MouseTrackerAnnotationHasCorrectToString()
    {
        var annotation1 = new MouseTrackerAnnotation(onEnter: _ => { }, onExit: _ => { });
        Assert.Equal(
            $"MouseTrackerAnnotation#{Diagnostics.ShortHash(annotation1)}(callbacks: [enter, exit])",
            annotation1.ToString());

        var annotation2 = new MouseTrackerAnnotation();
        Assert.Equal(
            $"MouseTrackerAnnotation#{Diagnostics.ShortHash(annotation2)}(callbacks: <none>)",
            annotation2.ToString());

        var annotation3 = new MouseTrackerAnnotation(onEnter: _ => { }, cursor: SystemMouseCursors.Grab);
        Assert.Equal(
            $"MouseTrackerAnnotation#{Diagnostics.ShortHash(annotation3)}(callbacks: [enter], cursor: "
                + $"SystemMouseCursor(grab))",
            annotation3.ToString());
    }
}
