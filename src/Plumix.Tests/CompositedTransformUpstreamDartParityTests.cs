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

// Dart parity source: flutter/packages/flutter/test/widgets/composited_transform_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class CompositedTransformUpstreamDartParityTests : UpstreamDartTestBase
{
    private readonly LayerLink _link = new LayerLink();

    private readonly GlobalKey _key = new LabeledGlobalKey<State>(null);

    private Widget Build(Alignment targetAlignment, Alignment followerAlignment)
    {
        return new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Stack(
                children:
                [
                    new Positioned(
                        left: 123.0,
                        top: 456.0,
                        child: new CompositedTransformTarget(
                            link: _link,
                            child: new SizedBox(height: 10.0, width: 10.0))),
                    new Positioned(
                        left: 787.0,
                        top: 343.0,
                        child: new CompositedTransformFollower(
                            link: _link,
                            targetAnchor: targetAlignment,
                            followerAnchor: followerAlignment,
                            child: new SizedBox(key: _key, height: 20.0, width: 20.0))),
                ]));
    }

    [Fact(DisplayName = "Composited transforms - only offsets topLeft")]
    public void TopLeft()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(Build(targetAlignment: Alignment.TopLeft, followerAlignment: Alignment.TopLeft));
        var box = (RenderBox)_key.CurrentContext!.FindRenderObject()!;
        Assert.Equal(new Offset(123.0, 456.0), box.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "Composited transforms - only offsets center")]
    public void CenterTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(Build(targetAlignment: Alignment.Center, followerAlignment: Alignment.Center));
        var box = (RenderBox)_key.CurrentContext!.FindRenderObject()!;
        Assert.Equal(new Offset(118.0, 451.0), box.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "Composited transforms - only offsets bottomRight - topRight")]
    public void BottomRightTopRight()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(Build(targetAlignment: Alignment.BottomRight, followerAlignment: Alignment.TopRight));
        var box = (RenderBox)_key.CurrentContext!.FindRenderObject()!;
        Assert.Equal(new Offset(113.0, 466.0), box.LocalToGlobal(Offset.Zero));
    }

    private readonly GlobalKey _key1 = new LabeledGlobalKey<State>(null);

    private readonly GlobalKey _key2 = new LabeledGlobalKey<State>(null);

    private Widget CompositedTransformsWithRotationsBuild(Alignment targetAlignment, Alignment followerAlignment)
    {
        return new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Stack(
                children:
                [
                    new Positioned(
                        top: 123.0,
                        left: 456.0,
                        child: Transform.Rotate(
                            angle: 1.0,
                            child: new CompositedTransformTarget(
                                link: _link,
                                child: new SizedBox(key: _key1, width: 80.0, height: 10.0)))),
                    new Positioned(
                        top: 787.0,
                        left: 343.0,
                        child: Transform.Rotate(
                            angle: -0.3,
                            child: new CompositedTransformFollower(
                                link: _link,
                                targetAnchor: targetAlignment,
                                followerAnchor: followerAlignment,
                                child: new SizedBox(key: _key2, width: 40.0, height: 20.0)))),
                ]));
    }

    [Fact(DisplayName = "Composited transforms - with rotations topLeft")]
    public void CompositedTransformsWithRotationsTopLeft()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(CompositedTransformsWithRotationsBuild(
            targetAlignment: Alignment.TopLeft,
            followerAlignment: Alignment.TopLeft));
        var box1 = (RenderBox)_key1.CurrentContext!.FindRenderObject()!;
        var box2 = (RenderBox)_key2.CurrentContext!.FindRenderObject()!;
        Offset position1 = box1.LocalToGlobal(Offset.Zero);
        Offset position2 = box2.LocalToGlobal(Offset.Zero);
        DartMatchers.Near(position2, position1);
    }

    [Fact(DisplayName = "Composited transforms - with rotations center")]
    public void CenterTest2()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(CompositedTransformsWithRotationsBuild(
            targetAlignment: Alignment.Center,
            followerAlignment: Alignment.Center));
        var box1 = (RenderBox)_key1.CurrentContext!.FindRenderObject()!;
        var box2 = (RenderBox)_key2.CurrentContext!.FindRenderObject()!;
        Offset position1 = box1.LocalToGlobal(new Offset(40.0, 5.0));
        Offset position2 = box2.LocalToGlobal(new Offset(20.0, 10.0));
        DartMatchers.Near(position2, position1);
    }

    [Fact(DisplayName = "Composited transforms - with rotations bottomRight - topRight")]
    public void CompositedTransformsWithRotationsBottomRightTopRight()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(CompositedTransformsWithRotationsBuild(
            targetAlignment: Alignment.BottomRight,
            followerAlignment: Alignment.TopRight));
        var box1 = (RenderBox)_key1.CurrentContext!.FindRenderObject()!;
        var box2 = (RenderBox)_key2.CurrentContext!.FindRenderObject()!;
        Offset position1 = box1.LocalToGlobal(new Offset(80.0, 10.0));
        Offset position2 = box2.LocalToGlobal(new Offset(40.0, 0.0));
        DartMatchers.Near(position2, position1);
    }

    private readonly GlobalKey _compositedTransformsNestedKey1 = new LabeledGlobalKey<State>(null);

    private readonly GlobalKey _compositedTransformsNestedKey2 = new LabeledGlobalKey<State>(null);

    private Widget CompositedTransformsNestedBuild(Alignment targetAlignment, Alignment followerAlignment)
    {
        return new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Stack(
                children:
                [
                    new Positioned(
                        top: 123.0,
                        left: 456.0,
                        child: Transform.Rotate(
                            angle: 1.0,
                            child: new CompositedTransformTarget(
                                link: _link,
                                child: new SizedBox(key: _compositedTransformsNestedKey1, width: 80.0, height: 10.0)))),
                    new Positioned(
                        top: 787.0,
                        left: 343.0,
                        child: Transform.Rotate(
                            angle: -0.3,
                            child: new Padding(
                                insets: EdgeInsets.All(20.0),
                                child: new CompositedTransformFollower(
                                    link: new LayerLink(),
                                    child: new Transform(
                                        transform: Matrix4.Skew(0.9, 1.1),
                                        child: new Padding(
                                            insets: EdgeInsets.All(20.0),
                                            child: new CompositedTransformFollower(
                                                link: _link,
                                                targetAnchor: targetAlignment,
                                                followerAnchor: followerAlignment,
                                                child: new SizedBox(
                                                    key: _compositedTransformsNestedKey2,
                                                    width: 40.0,
                                                    height: 20.0)))))))),
                ]));
    }

    [Fact(DisplayName = "Composited transforms - nested topLeft")]
    public void CompositedTransformsNestedTopLeft()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(CompositedTransformsNestedBuild(
            targetAlignment: Alignment.TopLeft,
            followerAlignment: Alignment.TopLeft));
        var box1 = (RenderBox)_compositedTransformsNestedKey1.CurrentContext!.FindRenderObject()!;
        var box2 = (RenderBox)_compositedTransformsNestedKey2.CurrentContext!.FindRenderObject()!;
        Offset position1 = box1.LocalToGlobal(Offset.Zero);
        Offset position2 = box2.LocalToGlobal(Offset.Zero);
        DartMatchers.Near(position2, position1);
    }

    [Fact(DisplayName = "Composited transforms - nested center")]
    public void CenterTest3()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(CompositedTransformsNestedBuild(
            targetAlignment: Alignment.Center,
            followerAlignment: Alignment.Center));
        var box1 = (RenderBox)_compositedTransformsNestedKey1.CurrentContext!.FindRenderObject()!;
        var box2 = (RenderBox)_compositedTransformsNestedKey2.CurrentContext!.FindRenderObject()!;
        Offset position1 = box1.LocalToGlobal(Alignment.Center.AlongSize(new Size(80.0, 10.0)));
        Offset position2 = box2.LocalToGlobal(Alignment.Center.AlongSize(new Size(40.0, 20.0)));
        DartMatchers.Near(position2, position1);
    }

    [Fact(DisplayName = "Composited transforms - nested bottomRight - topRight")]
    public void CompositedTransformsNestedBottomRightTopRight()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(CompositedTransformsNestedBuild(
            targetAlignment: Alignment.BottomRight,
            followerAlignment: Alignment.TopRight));
        var box1 = (RenderBox)_compositedTransformsNestedKey1.CurrentContext!.FindRenderObject()!;
        var box2 = (RenderBox)_compositedTransformsNestedKey2.CurrentContext!.FindRenderObject()!;
        Offset position1 = box1.LocalToGlobal(Alignment.BottomRight.AlongSize(new Size(80.0, 10.0)));
        Offset position2 = box2.LocalToGlobal(Alignment.TopRight.AlongSize(new Size(40.0, 20.0)));
        DartMatchers.Near(position2, position1);
    }

    [Fact(DisplayName =
        "`FollowerLayer` (`CompositedTransformFollower`) has null pointer error when using with some kinds "
        + "of `Layer`s")]
    public void FollowerLayerCompositedTransformFollowerHasNullPointerErrorWhenUsingWithSomeKind()
    {
        using FrameworkDartTester tester = CreateTester();
        var link = new LayerLink();
        tester.PumpWidget(new CompositedTransformTarget(
            link: link,
            child: new CompositedTransformFollower(link: link, child: new CustomWidget())));
    }

    private sealed class CustomWidget : SingleChildRenderObjectWidget
    {
        public CustomWidget()
        {
        }

        public override CustomRenderObject CreateRenderObject(BuildContext context) => new CustomRenderObject();

        public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
        {
        }
    }

    private sealed class CustomRenderObject : RenderProxyBox
    {
        public CustomRenderObject(RenderBox? child = null) : base(child)
        {
        }

        public override void Paint(PaintingContext context, Offset offset)
        {
            if (Layer == null)
            {
                Layer = new CustomLayer(computeSomething: ComputeSomething);
            }
            else
            {
                ((CustomLayer?)Layer)?.ComputeSomething = ComputeSomething;
            }

            context.PushLayer((ContainerLayer)Layer!, base.Paint, Offset.Zero);
        }

        private void ComputeSomething()
        {
            // indeed, use `globalToLocal` to compute some useful data
            GlobalToLocal(Offset.Zero);
        }
    }

    private sealed class CustomLayer : ContainerLayer
    {
        public Action ComputeSomething { get; set; }

        public CustomLayer(Action computeSomething)
        {
            ComputeSomething = computeSomething;
        }

        protected internal override void AddToScene(SceneBuilder builder)
        {
            ComputeSomething();
            // indeed, need to use result of this function
            base.AddToScene(builder);
        }
    }
}
