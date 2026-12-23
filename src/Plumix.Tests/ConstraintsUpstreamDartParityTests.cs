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

// Dart parity source: flutter/packages/flutter/test/rendering/constraints_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ConstraintsUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "RenderFractionallySizedBox constraints")]
    public void RenderFractionallySizedBoxConstraints()
    {
        RenderBox root = null!;
        RenderBox leaf = null!;
        RenderBox test = null!;
        root = new RenderPositionedBox(child: new RenderConstrainedBox(
            additionalConstraints: BoxConstraints.Tight(new Size(200.0, 200.0)),
            child: test = new RenderFractionallySizedOverflowBox(
                widthFactor: 2.0,
                heightFactor: 0.5,
                child: leaf = new RenderConstrainedBox(additionalConstraints: BoxConstraints.Expand()))));
        Layout(root);
        Assert.Equal(800.0, root.Size.Width);
        Assert.Equal(600.0, root.Size.Height);
        Assert.Equal(200.0, test.Size.Width);
        Assert.Equal(200.0, test.Size.Height);
        Assert.Equal(400.0, leaf.Size.Width);
        Assert.Equal(100.0, leaf.Size.Height);
    }
}
