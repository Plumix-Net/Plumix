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

// Dart parity source: flutter/packages/flutter/test/rendering/size_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SizeUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Stack can layout with top, right, bottom, left 0.0")]
    public void StackCanLayoutWithTopRightBottomLeft00()
    {
        RenderBox box = new RenderConstrainedBox(additionalConstraints: BoxConstraints.Tight(new Size(100.0, 100.0)));

        Layout(box, constraints: BoxConstraints.Unbounded);

        Assert.Equal(100.0, box.Size.Width);
        Assert.Equal(100.0, box.Size.Height);
        Assert.Equal(new Size(100.0, 100.0), box.Size);
    }
}
