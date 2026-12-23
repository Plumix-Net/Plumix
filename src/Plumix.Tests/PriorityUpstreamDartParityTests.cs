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

// Dart parity source: flutter/packages/flutter/test/scheduler/priority_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class PriorityUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Priority operators control test")]
    public void PriorityOperatorsControlTest()
    {
        Priority priority = Priority.Idle + (Priority.KMaxOffset + 100);
        Assert.Equal(Priority.Idle.Value + Priority.KMaxOffset, priority.Value);

        priority = Priority.Animation - (Priority.KMaxOffset + 100);
        Assert.Equal(Priority.Animation.Value - Priority.KMaxOffset, priority.Value);
    }
}
