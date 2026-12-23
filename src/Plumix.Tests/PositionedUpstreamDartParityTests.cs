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

// Dart parity source: flutter/packages/flutter/test/widgets/positioned_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class PositionedUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Positioned constructors")]
    public void PositionedConstructors()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget child = new Container();
        var a = new Positioned(left: 101.0, right: 201.0, top: 301.0, bottom: 401.0, child: child);
        Assert.Equal(101.0, a.Left);
        Assert.Equal(201.0, a.Right);
        Assert.Equal(301.0, a.Top);
        Assert.Equal(401.0, a.Bottom);
        Assert.Null(a.Width);
        Assert.Null(a.Height);
        var b = Positioned.FromRect(rect: Rect.FromLTRB(102.0, 302.0, 202.0, 502.0), child: child);
        Assert.Equal(102.0, b.Left);
        Assert.Null(b.Right);
        Assert.Equal(302.0, b.Top);
        Assert.Null(b.Bottom);
        Assert.Equal(100.0, b.Width);
        Assert.Equal(200.0, b.Height);
        var c = Positioned.FromRelativeRect(rect: RelativeRect.FromLTRB(103.0, 303.0, 203.0, 403.0), child: child);
        Assert.Equal(103.0, c.Left);
        Assert.Equal(203.0, c.Right);
        Assert.Equal(303.0, c.Top);
        Assert.Equal(403.0, c.Bottom);
        Assert.Null(c.Width);
        Assert.Null(c.Height);
    }

    [Fact(DisplayName = "Can animate position data")]
    public void CanAnimatePositionData()
    {
        using FrameworkDartTester tester = CreateTester();
        var rect = new RelativeRectTween(
            begin: RelativeRect.FromRect(Rect.FromLTRB(10.0, 20.0, 20.0, 30.0), Rect.FromLTRB(0.0, 10.0, 100.0, 110.0)),
            end: RelativeRect.FromRect(
                Rect.FromLTRB(80.0, 90.0, 90.0, 100.0),
                Rect.FromLTRB(0.0, 10.0, 100.0, 110.0)));
        var controller = new AnimationController(duration: TimeSpan.FromSeconds(10), vsync: new TestVSync());
        List<Size> sizes = [];
        List<Offset> positions = [];
        var key = new LabeledGlobalKey<State>(null);

        void RecordMetrics()
        {
            var box = (RenderBox)key.CurrentContext!.FindRenderObject()!;
            var boxParentData = (BoxParentData)box.parentData!;
            sizes.Add(box.Size);
            positions.Add(boxParentData.offset);
        }

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: SizedBox.Square(
                dimension: 100.0,
                child: new Stack(
                    children:
                    [
                        new PositionedTransition(rect: rect.Animate(controller), child: new Container(key: key)),
                    ])))));
        // t=0
        RecordMetrics();
        var completer = new TaskCompletionSource<object?>();
        controller.Forward().WhenComplete(() => completer.SetResult(null));
        Assert.False(completer.Task.IsCompleted);
        tester.Pump();
        // t=0 again
        Assert.False(completer.Task.IsCompleted);
        RecordMetrics();
        tester.Pump(TimeSpan.FromSeconds(1));
        // t=1
        Assert.False(completer.Task.IsCompleted);
        RecordMetrics();
        tester.Pump(TimeSpan.FromSeconds(1));
        // t=2
        Assert.False(completer.Task.IsCompleted);
        RecordMetrics();
        tester.Pump(TimeSpan.FromSeconds(3));
        // t=5
        Assert.False(completer.Task.IsCompleted);
        RecordMetrics();
        tester.Pump(TimeSpan.FromSeconds(5));
        // t=10
        Assert.False(completer.Task.IsCompleted);
        RecordMetrics();

        Assert.Equal(
            (Size[])
            [
                new Size(10.0, 10.0),
                new Size(10.0, 10.0),
                new Size(10.0, 10.0),
                new Size(10.0, 10.0),
                new Size(10.0, 10.0),
                new Size(10.0, 10.0),
            ],
            sizes);
        Assert.Equal(
            (Offset[])
            [
                new Offset(10.0, 10.0),
                new Offset(10.0, 10.0),
                new Offset(17.0, 17.0),
                new Offset(24.0, 24.0),
                new Offset(45.0, 45.0),
                new Offset(80.0, 80.0),
            ],
            positions);

        controller.Stop(canceled: false);
        tester.Pump();
        Assert.True(completer.Task.IsCompleted);
    }
}
