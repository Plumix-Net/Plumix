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

// Dart parity source: flutter/packages/flutter/test/widgets/stack_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class StackUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Can change position data")]
    public void CanChangePositionData()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new ValueKey<string>("container");

        tester.PumpWidget(new Stack(
            alignment: Alignment.TopLeft,
            children: [new Positioned(left: 10.0, child: new SizedBox(key: key, width: 10.0, height: 10.0))]));

        Element container = null!;
        StackParentData parentData = null!;

        container = tester.Element(Find.ByKey(key));
        parentData = (StackParentData)container.RenderObject!.parentData!;
        Assert.Null(parentData.Top);
        Assert.Null(parentData.Right);
        Assert.Null(parentData.Bottom);
        Assert.Equal(10.0, parentData.Left);
        Assert.Null(parentData.Width);
        Assert.Null(parentData.Height);

        tester.PumpWidget(new Stack(
            alignment: Alignment.TopLeft,
            children: [new Positioned(right: 10.0, child: new SizedBox(key: key, width: 10.0, height: 10.0))]));

        container = tester.Element(Find.ByKey(key));
        parentData = (StackParentData)container.RenderObject!.parentData!;
        Assert.Null(parentData.Top);
        Assert.Equal(10.0, parentData.Right);
        Assert.Null(parentData.Bottom);
        Assert.Null(parentData.Left);
        Assert.Null(parentData.Width);
        Assert.Null(parentData.Height);
    }

    [Fact(DisplayName = "Can align non-positioned children (LTR)")]
    public void CanAlignNonPositionedChildrenLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        var child0Key = new ValueKey<string>("child0");
        var child1Key = new ValueKey<string>("child1");

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new Stack(
                alignment: Alignment.Center,
                children:
                [
                    new SizedBox(key: child0Key, width: 20.0, height: 20.0),
                    new SizedBox(key: child1Key, width: 10.0, height: 10.0),
                ]))));

        Element child0 = tester.Element(Find.ByKey(child0Key));
        var child0RenderObjectParentData = (StackParentData)child0.RenderObject!.parentData!;
        Assert.Equal(Offset.Zero, child0RenderObjectParentData.offset);

        Element child1 = tester.Element(Find.ByKey(child1Key));
        var child1RenderObjectParentData = (StackParentData)child1.RenderObject!.parentData!;
        Assert.Equal(new Offset(5.0, 5.0), child1RenderObjectParentData.offset);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new Stack(
                alignment: AlignmentDirectional.BottomEnd,
                children:
                [
                    new SizedBox(key: child0Key, width: 20.0, height: 20.0),
                    new SizedBox(key: child1Key, width: 10.0, height: 10.0),
                ]))));

        Assert.Equal(Offset.Zero, child0RenderObjectParentData.offset);
        Assert.Equal(new Offset(10.0, 10.0), child1RenderObjectParentData.offset);
    }

    [Fact(DisplayName = "Can align non-positioned children (RTL)")]
    public void CanAlignNonPositionedChildrenRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        var child0Key = new ValueKey<string>("child0");
        var child1Key = new ValueKey<string>("child1");

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Center(child: new Stack(
                alignment: Alignment.Center,
                children:
                [
                    new SizedBox(key: child0Key, width: 20.0, height: 20.0),
                    new SizedBox(key: child1Key, width: 10.0, height: 10.0),
                ]))));

        Element child0 = tester.Element(Find.ByKey(child0Key));
        var child0RenderObjectParentData = (StackParentData)child0.RenderObject!.parentData!;
        Assert.Equal(Offset.Zero, child0RenderObjectParentData.offset);

        Element child1 = tester.Element(Find.ByKey(child1Key));
        var child1RenderObjectParentData = (StackParentData)child1.RenderObject!.parentData!;
        Assert.Equal(new Offset(5.0, 5.0), child1RenderObjectParentData.offset);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Center(child: new Stack(
                alignment: AlignmentDirectional.BottomEnd,
                children:
                [
                    new SizedBox(key: child0Key, width: 20.0, height: 20.0),
                    new SizedBox(key: child1Key, width: 10.0, height: 10.0),
                ]))));

        Assert.Equal(Offset.Zero, child0RenderObjectParentData.offset);
        Assert.Equal(new Offset(0.0, 10.0), child1RenderObjectParentData.offset);
    }

    [Fact(DisplayName = "Can set width and height")]
    public void CanSetWidthAndHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new ValueKey<string>("container");

        var kBoxDecoration = new BoxDecoration(Color: new Color(0xFF00FF00));

        tester.PumpWidget(new Stack(
            textDirection: TextDirection.Ltr,
            children:
            [
                new Positioned(
                    left: 10.0,
                    width: 11.0,
                    height: 12.0,
                    child: new DecoratedBox(key: key, decoration: kBoxDecoration)),
            ]));

        Element box = null!;
        RenderBox renderBox = null!;
        StackParentData parentData = null!;

        box = tester.Element(Find.ByKey(key));
        renderBox = (RenderBox)box.RenderObject!;
        parentData = (StackParentData)renderBox.parentData!;
        Assert.Null(parentData.Top);
        Assert.Null(parentData.Right);
        Assert.Null(parentData.Bottom);
        Assert.Equal(10.0, parentData.Left);
        Assert.Equal(11.0, parentData.Width);
        Assert.Equal(12.0, parentData.Height);
        Assert.Equal(10.0, parentData.offset.Dx);
        Assert.Equal(0.0, parentData.offset.Dy);
        Assert.Equal(11.0, renderBox.Size.Width);
        Assert.Equal(12.0, renderBox.Size.Height);

        tester.PumpWidget(new Stack(
            textDirection: TextDirection.Ltr,
            children:
            [
                new Positioned(
                    right: 10.0,
                    width: 11.0,
                    height: 12.0,
                    child: new DecoratedBox(key: key, decoration: kBoxDecoration)),
            ]));

        box = tester.Element(Find.ByKey(key));
        renderBox = (RenderBox)box.RenderObject!;
        parentData = (StackParentData)renderBox.parentData!;
        Assert.Null(parentData.Top);
        Assert.Equal(10.0, parentData.Right);
        Assert.Null(parentData.Bottom);
        Assert.Null(parentData.Left);
        Assert.Equal(11.0, parentData.Width);
        Assert.Equal(12.0, parentData.Height);
        Assert.Equal(779.0, parentData.offset.Dx);
        Assert.Equal(0.0, parentData.offset.Dy);
        Assert.Equal(11.0, renderBox.Size.Width);
        Assert.Equal(12.0, renderBox.Size.Height);
    }

    [Fact(DisplayName = "Clip.none is respected by describeApproximateClip")]
    public void ClipNoneIsRespectedByDescribeApproximateClip()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Stack(
            textDirection: TextDirection.Ltr,
            children:
            [
                new Positioned(left: 1000.0, right: 2000.0, child: new SizedBox(width: 2000.0, height: 2000.0)),
            ]));
        RenderStack renderObject = tester.AllRenderObjects.OfType<RenderStack>().First();
        Assert.Equal(Clip.HardEdge, renderObject.ClipBehavior);

        bool visited = false;
        renderObject.VisitChildren(child =>
        {
            visited = true;
            Assert.Equal(
                Rect.FromLTRB(0.0, 0.0, 800.0, 600.0),
                renderObject.InvokeDescribeApproximatePaintClip(child));
        });
        Assert.True(visited);
        visited = false;
        renderObject.ClipBehavior = Clip.None;
        renderObject.VisitChildren(child =>
        {
            visited = true;
            Assert.Null(renderObject.InvokeDescribeApproximatePaintClip(child));
        });
        Assert.True(visited);
    }

    [Fact(DisplayName = "Positioned.directional control test")]
    public void PositionedDirectionalControlTest()
    {
        using FrameworkDartTester tester = CreateTester();
        Key key = new UniqueKey();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Stack(
                children:
                [
                    Positioned.Directional(
                        textDirection: TextDirection.Rtl,
                        start: 50.0,
                        child: new SizedBox(key: key, width: 75.0, height: 175.0)),
                ])));

        Assert.Equal(new Offset(675.0, 0.0), tester.GetTopLeft(Find.ByKey(key)));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Stack(
                children:
                [
                    Positioned.Directional(
                        textDirection: TextDirection.Ltr,
                        start: 50.0,
                        child: new SizedBox(key: key, width: 75.0, height: 175.0)),
                ])));

        Assert.Equal(new Offset(50.0, 0.0), tester.GetTopLeft(Find.ByKey(key)));
    }

    [Fact(DisplayName = "PositionedDirectional control test")]
    public void PositionedDirectionalControlTest2()
    {
        using FrameworkDartTester tester = CreateTester();
        Key key = new UniqueKey();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Stack(
                children:
                [
                    new PositionedDirectional(start: 50.0, child: new SizedBox(key: key, width: 75.0, height: 175.0)),
                ])));

        Assert.Equal(new Offset(675.0, 0.0), tester.GetTopLeft(Find.ByKey(key)));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Stack(
                children:
                [
                    new PositionedDirectional(start: 50.0, child: new SizedBox(key: key, width: 75.0, height: 175.0)),
                ])));

        Assert.Equal(new Offset(50.0, 0.0), tester.GetTopLeft(Find.ByKey(key)));
    }

    [Fact(DisplayName = "Can change the text direction of a Stack")]
    public void CanChangeTheTextDirectionOfAStack()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Stack(alignment: Alignment.Center));
        tester.PumpWidget(new Stack(textDirection: TextDirection.Rtl));
        tester.PumpWidget(new Stack(alignment: Alignment.Center));
    }

    [Fact(DisplayName = "Alignment with partially-positioned children")]
    public void AlignmentWithPartiallyPositionedChildren()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Stack(
                alignment: Alignment.Center,
                children:
                [
                    new SizedBox(width: 100.0, height: 100.0),
                    new Positioned(left: 0.0, child: new SizedBox(width: 100.0, height: 100.0)),
                    new Positioned(right: 0.0, child: new SizedBox(width: 100.0, height: 100.0)),
                    new Positioned(top: 0.0, child: new SizedBox(width: 100.0, height: 100.0)),
                    new Positioned(bottom: 0.0, child: new SizedBox(width: 100.0, height: 100.0)),
                    new PositionedDirectional(start: 0.0, child: new SizedBox(width: 100.0, height: 100.0)),
                    new PositionedDirectional(end: 0.0, child: new SizedBox(width: 100.0, height: 100.0)),
                    new PositionedDirectional(top: 0.0, child: new SizedBox(width: 100.0, height: 100.0)),
                    new PositionedDirectional(bottom: 0.0, child: new SizedBox(width: 100.0, height: 100.0)),
                ])));
        Assert.Equal(Rect.FromLTWH(350.0, 250.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(0)));
        Assert.Equal(Rect.FromLTWH(0.0, 250.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(1)));
        Assert.Equal(Rect.FromLTWH(700.0, 250.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(2)));
        Assert.Equal(Rect.FromLTWH(350.0, 0.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(3)));
        Assert.Equal(Rect.FromLTWH(350.0, 500.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(4)));
        Assert.Equal(Rect.FromLTWH(700.0, 250.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(5)));
        Assert.Equal(Rect.FromLTWH(0.0, 250.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(6)));
        Assert.Equal(Rect.FromLTWH(350.0, 0.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(7)));
        Assert.Equal(Rect.FromLTWH(350.0, 500.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(8)));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Stack(
                alignment: Alignment.Center,
                children:
                [
                    new SizedBox(width: 100.0, height: 100.0),
                    new Positioned(left: 0.0, child: new SizedBox(width: 100.0, height: 100.0)),
                    new Positioned(right: 0.0, child: new SizedBox(width: 100.0, height: 100.0)),
                    new Positioned(top: 0.0, child: new SizedBox(width: 100.0, height: 100.0)),
                    new Positioned(bottom: 0.0, child: new SizedBox(width: 100.0, height: 100.0)),
                    new PositionedDirectional(start: 0.0, child: new SizedBox(width: 100.0, height: 100.0)),
                    new PositionedDirectional(end: 0.0, child: new SizedBox(width: 100.0, height: 100.0)),
                    new PositionedDirectional(top: 0.0, child: new SizedBox(width: 100.0, height: 100.0)),
                    new PositionedDirectional(bottom: 0.0, child: new SizedBox(width: 100.0, height: 100.0)),
                ])));
        Assert.Equal(Rect.FromLTWH(350.0, 250.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(0)));
        Assert.Equal(Rect.FromLTWH(0.0, 250.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(1)));
        Assert.Equal(Rect.FromLTWH(700.0, 250.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(2)));
        Assert.Equal(Rect.FromLTWH(350.0, 0.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(3)));
        Assert.Equal(Rect.FromLTWH(350.0, 500.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(4)));
        Assert.Equal(Rect.FromLTWH(0.0, 250.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(5)));
        Assert.Equal(Rect.FromLTWH(700.0, 250.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(6)));
        Assert.Equal(Rect.FromLTWH(350.0, 0.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(7)));
        Assert.Equal(Rect.FromLTWH(350.0, 500.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(8)));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Stack(
                alignment: Alignment.BottomRight,
                children:
                [
                    new SizedBox(width: 100.0, height: 100.0),
                    new Positioned(left: 0.0, child: new SizedBox(width: 100.0, height: 100.0)),
                    new Positioned(right: 0.0, child: new SizedBox(width: 100.0, height: 100.0)),
                    new Positioned(top: 0.0, child: new SizedBox(width: 100.0, height: 100.0)),
                    new Positioned(bottom: 0.0, child: new SizedBox(width: 100.0, height: 100.0)),
                    new PositionedDirectional(start: 0.0, child: new SizedBox(width: 100.0, height: 100.0)),
                    new PositionedDirectional(end: 0.0, child: new SizedBox(width: 100.0, height: 100.0)),
                    new PositionedDirectional(top: 0.0, child: new SizedBox(width: 100.0, height: 100.0)),
                    new PositionedDirectional(bottom: 0.0, child: new SizedBox(width: 100.0, height: 100.0)),
                ])));
        Assert.Equal(Rect.FromLTWH(700.0, 500.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(0)));
        Assert.Equal(Rect.FromLTWH(0.0, 500.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(1)));
        Assert.Equal(Rect.FromLTWH(700.0, 500.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(2)));
        Assert.Equal(Rect.FromLTWH(700.0, 0.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(3)));
        Assert.Equal(Rect.FromLTWH(700.0, 500.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(4)));
        Assert.Equal(Rect.FromLTWH(0.0, 500.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(5)));
        Assert.Equal(Rect.FromLTWH(700.0, 500.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(6)));
        Assert.Equal(Rect.FromLTWH(700.0, 0.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(7)));
        Assert.Equal(Rect.FromLTWH(700.0, 500.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(8)));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Stack(
                alignment: Alignment.TopLeft,
                children:
                [
                    new SizedBox(width: 100.0, height: 100.0),
                    new Positioned(left: 0.0, child: new SizedBox(width: 100.0, height: 100.0)),
                    new Positioned(right: 0.0, child: new SizedBox(width: 100.0, height: 100.0)),
                    new Positioned(top: 0.0, child: new SizedBox(width: 100.0, height: 100.0)),
                    new Positioned(bottom: 0.0, child: new SizedBox(width: 100.0, height: 100.0)),
                    new PositionedDirectional(start: 0.0, child: new SizedBox(width: 100.0, height: 100.0)),
                    new PositionedDirectional(end: 0.0, child: new SizedBox(width: 100.0, height: 100.0)),
                    new PositionedDirectional(top: 0.0, child: new SizedBox(width: 100.0, height: 100.0)),
                    new PositionedDirectional(bottom: 0.0, child: new SizedBox(width: 100.0, height: 100.0)),
                ])));
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(0)));
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(1)));
        Assert.Equal(Rect.FromLTWH(700.0, 0.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(2)));
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(3)));
        Assert.Equal(Rect.FromLTWH(0.0, 500.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(4)));
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(5)));
        Assert.Equal(Rect.FromLTWH(700.0, 0.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(6)));
        Assert.Equal(Rect.FromLTWH(0.0, 0.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(7)));
        Assert.Equal(Rect.FromLTWH(0.0, 500.0, 100.0, 100.0), tester.GetRect(Find.ByType<SizedBox>().At(8)));
    }

    [DebugOnlyFact(DisplayName = "Stack error messages")]
    public void StackErrorMessages()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Stack());
        string exception = tester.TakeException()!.ToString()!;

        Assert.StartsWith(
            "No Directionality widget found.\n"
                + "Stack widgets require a Directionality widget ancestor to resolve the 'alignment' argument.\n"
                + "The default value for 'alignment' is AlignmentDirectional.topStart, which requires a text "
                + "direction.\n"
                + "The specific widget that could not find a Directionality ancestor was:\n"
                + "  Stack\n"
                + "The ownership chain for the affected widget is: \"Stack ← ",
            exception);
        Assert.EndsWith(
            "ViewScope ← ⋯\"\n"
                + "Typically, the Directionality widget is introduced by the MaterialApp or WidgetsApp widget at the "
                + "top of your application widget tree. It determines the ambient reading direction and is used, for "
                + "example, to determine how to lay out text, how to interpret \"start\" and \"end\" values, and to "
                + "resolve "
                + "EdgeInsetsDirectional, AlignmentDirectional, and other *Directional objects.\n"
                + "Instead of providing a Directionality widget, another solution would be passing a non-directional "
                + "'alignment', or an explicit 'textDirection', to the Stack.",
            exception);
    }
}
