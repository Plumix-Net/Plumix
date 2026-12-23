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

// Dart parity source: flutter/packages/flutter/test/widgets/flow_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class FlowUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Flow control test")]
    public void FlowControlTest()
    {
        using FrameworkDartTester tester = CreateTester();
        var startOffset = AnimationController.Unbounded(vsync: new TestVSync());
        List<int> log = [];

        Widget BuildBox(int i)
        {
            return new GestureDetector(
                onTap: () => log.Add(i),
                child: new Container(
                    width: 100.0,
                    height: 100.0,
                    color: new Color(0xFF0000FF),
                    child: new Text($"{i}", textDirection: TextDirection.Ltr)));
        }

        tester.PumpWidget(new Flow(
            @delegate: new TestFlowDelegate(startOffset: startOffset),
            children: [BuildBox(0), BuildBox(1), BuildBox(2), BuildBox(3), BuildBox(4), BuildBox(5), BuildBox(6)]));

        tester.Tap(Find.Text("0"));
        Assert.Equal((int[])[0], log);
        tester.Tap(Find.Text("1"));
        Assert.Equal((int[])[0, 1], log);
        tester.Tap(Find.Text("2"));
        Assert.Equal((int[])[0, 1, 2], log);

        log.Clear();
        tester.TapAt(new Offset(20.0, 90.0));
        Assert.Equal((int[])[1], log);

        startOffset.SetValue(50.0);
        tester.Pump();

        log.Clear();
        tester.TapAt(new Offset(20.0, 90.0));
        Assert.Equal((int[])[0], log);
    }

    [DebugOnlyFact(DisplayName = "paintChild gets called twice")]
    public void PaintChildGetsCalledTwice()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Flow(
            @delegate: new DuplicatePainterOpacityFlowDelegate(1.0),
            children: [new SizedBox(width: 100.0, height: 100.0), new SizedBox(width: 100.0, height: 100.0)]));
        var exception = (FlutterError)tester.TakeException()!;
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception;
        Assert.Equal(
            "FlutterError\n"
                + "   Cannot call paintChild twice for the same child.\n"
                + "   The flow delegate of type DuplicatePainterOpacityFlowDelegate\n"
                + "   attempted to paint child 0 multiple times, which is not\n"
                + "   permitted.\n",
            FrameworkDartTester.IgnoringHashCodes(error.ToStringDeep()));
    }

    [Fact(DisplayName = "Flow opacity layer")]
    public void FlowOpacityLayer()
    {
        using FrameworkDartTester tester = CreateTester();
        const double opacity = 0.2;
        tester.PumpWidget(new Flow(
            @delegate: new OpacityFlowDelegate(opacity),
            children: [new SizedBox(width: 100.0, height: 100.0)]));
        ContainerLayer? layer = (ContainerLayer?)tester.RenderView.DebugLayer;
        while (layer != null && layer is not OpacityLayer)
        {
            layer = (ContainerLayer?)layer.FirstChild;
        }
        Assert.IsAssignableFrom<OpacityLayer>(layer);
        var opacityLayer = (OpacityLayer?)layer;
        Assert.Equal(opacity * 255.0, (double)opacityLayer!.Alpha!.Value);
        Assert.IsAssignableFrom<TransformLayer>(((OpacityLayer)layer!)!.FirstChild);
    }

    [Fact(DisplayName = "Flow can set and update clipBehavior")]
    public void FlowCanSetAndUpdateClipBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        const double opacity = 0.2;
        tester.PumpWidget(new Flow(
            @delegate: new OpacityFlowDelegate(opacity),
            children: [new SizedBox(width: 100.0, height: 100.0)]));

        // By default, clipBehavior should be Clip.hardEdge
        RenderFlow renderObject = tester.RenderObject<RenderFlow>(Find.ByType<Flow>());
        Assert.Equal(Clip.HardEdge, renderObject.ClipBehavior);

        foreach (Clip clip in Enum.GetValues<Clip>())
        {
            tester.PumpWidget(new Flow(
                @delegate: new OpacityFlowDelegate(opacity),
                clipBehavior: clip,
                children: [new SizedBox(width: 100.0, height: 100.0)]));
            Assert.Equal(clip, renderObject.ClipBehavior);
        }
    }

    [Fact(DisplayName = "Flow.unwrapped can set and update clipBehavior")]
    public void FlowUnwrappedCanSetAndUpdateClipBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        const double opacity = 0.2;
        tester.PumpWidget(Flow.Unwrapped(
            @delegate: new OpacityFlowDelegate(opacity),
            children: [new SizedBox(width: 100.0, height: 100.0)]));

        // By default, clipBehavior should be Clip.hardEdge
        RenderFlow renderObject = tester.RenderObject<RenderFlow>(Find.ByType<Flow>());
        Assert.Equal(Clip.HardEdge, renderObject.ClipBehavior);

        foreach (Clip clip in Enum.GetValues<Clip>())
        {
            tester.PumpWidget(Flow.Unwrapped(
                @delegate: new OpacityFlowDelegate(opacity),
                clipBehavior: clip,
                children: [new SizedBox(width: 100.0, height: 100.0)]));
            Assert.Equal(clip, renderObject.ClipBehavior);
        }
    }

    private sealed class TestFlowDelegate : FlowDelegate
    {
        public Animation<double> StartOffset { get; }

        public TestFlowDelegate(Animation<double> startOffset) : base(repaint: startOffset)
        {
            StartOffset = startOffset;
        }

        public override BoxConstraints GetConstraintsForChild(int i, BoxConstraints constraints)
        {
            return constraints.Loosen();
        }

        public override void PaintChildren(FlowPaintingContext context)
        {
            double dy = StartOffset.Value;
            for (int i = 0; i < context.ChildCount; ++i)
            {
                context.PaintChild(i, transform: Matrix4.TranslationValues(0.0, dy, 0.0));
                dy += 0.75 * context.GetChildSize(i)!.Value.Height;
            }
        }

        public override bool ShouldRepaint(FlowDelegate oldDelegate) =>
            StartOffset == ((TestFlowDelegate)oldDelegate).StartOffset;
    }

    private class OpacityFlowDelegate : FlowDelegate
    {
        public double Opacity { get; set; }

        public OpacityFlowDelegate(double opacity)
        {
            Opacity = opacity;
        }

        public override void PaintChildren(FlowPaintingContext context)
        {
            for (int i = 0; i < context.ChildCount; ++i)
            {
                context.PaintChild(i, opacity: Opacity);
            }
        }

        public override bool ShouldRepaint(FlowDelegate oldDelegate) =>
            Opacity != ((OpacityFlowDelegate)oldDelegate).Opacity;
    }

    private sealed class DuplicatePainterOpacityFlowDelegate : OpacityFlowDelegate
    {
        public DuplicatePainterOpacityFlowDelegate(double opacity) : base(opacity: opacity)
        {
        }

        public override void PaintChildren(FlowPaintingContext context)
        {
            for (int i = 0; i < context.ChildCount; ++i)
            {
                context.PaintChild(i, opacity: Opacity);
            }
            if (context.ChildCount > 0)
            {
                context.PaintChild(0, opacity: Opacity);
            }
        }
    }
}
