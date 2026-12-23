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

// Dart parity source: flutter/packages/flutter/test/rendering/stack_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RenderingStackUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "StackParentData basic test")]
    public void StackParentDataBasicTest()
    {
        var parentData = new StackParentData();
        var stackSize = new Size(800.0, 600.0);
        Assert.False(parentData.IsPositioned);

        parentData.Width = -100.0;
        Assert.True(parentData.IsPositioned);
        Assert.Equal(BoxConstraints.TightFor(width: 0.0), parentData.PositionedChildConstraints(stackSize));

        parentData.Width = 100.0;
        Assert.Equal(BoxConstraints.TightFor(width: 100.0), parentData.PositionedChildConstraints(stackSize));

        parentData.Left = 0.0;
        parentData.Right = 0.0;
        Assert.Equal(BoxConstraints.TightFor(width: 800.0), parentData.PositionedChildConstraints(stackSize));

        parentData.Height = -100.0;
        Assert.Equal(
            BoxConstraints.TightFor(width: 800.0, height: 0.0),
            parentData.PositionedChildConstraints(stackSize));

        parentData.Height = 100.0;
        Assert.Equal(
            BoxConstraints.TightFor(width: 800.0, height: 100.0),
            parentData.PositionedChildConstraints(stackSize));

        parentData.Top = 0.0;
        parentData.Bottom = 0.0;
        Assert.Equal(
            BoxConstraints.TightFor(width: 800.0, height: 600.0),
            parentData.PositionedChildConstraints(stackSize));

        parentData.Bottom = 1000.0;
        Assert.Equal(
            BoxConstraints.TightFor(width: 800.0, height: 0.0),
            parentData.PositionedChildConstraints(stackSize));
    }

    [Fact(DisplayName = "Stack can layout with top, right, bottom, left 0.0")]
    public void StackCanLayoutWithTopRightBottomLeft00()
    {
        RenderBox size = new RenderConstrainedBox(additionalConstraints: BoxConstraints.Tight(new Size(100.0, 100.0)));

        RenderBox red = new RenderDecoratedBox(
            decoration: new BoxDecoration(Color: new Color(0xFFFF0000)),
            child: size);

        RenderBox green = new RenderDecoratedBox(decoration: new BoxDecoration(Color: new Color(0xFFFF0000)));

        RenderBox stack = new RenderStack(textDirection: TextDirection.Ltr, children: [red, green]);
        var greenParentData = (StackParentData)green.parentData!;
        greenParentData.Top = 0.0;
        greenParentData.Right = 0.0;
        greenParentData.Bottom = 0.0;
        greenParentData.Left = 0.0;

        Layout(stack, constraints: BoxConstraints.Unbounded);

        Assert.Equal(100.0, stack.Size.Width);
        Assert.Equal(100.0, stack.Size.Height);

        Assert.Equal(100.0, red.Size.Width);
        Assert.Equal(100.0, red.Size.Height);

        Assert.Equal(100.0, green.Size.Width);
        Assert.Equal(100.0, green.Size.Height);
    }

    [Fact(DisplayName = "Stack can layout with no children")]
    public void StackCanLayoutWithNoChildren()
    {
        RenderBox stack = new RenderStack(textDirection: TextDirection.Ltr, children: []);

        Layout(stack, constraints: BoxConstraints.Tight(new Size(100.0, 100.0)));

        Assert.Equal(100.0, stack.Size.Width);
        Assert.Equal(100.0, stack.Size.Height);
    }

    [Fact(DisplayName = "RenderIndexedStack visitChildrenForSemantics only visits displayed child")]
    public void VisitChildrenForSemanticsOnlyVisitsDisplayedChild()
    {
        RenderBox child1 = new RenderConstrainedBox(additionalConstraints: BoxConstraints.Tight(new Size(
            100.0,
            100.0)));
        RenderBox child2 = new RenderConstrainedBox(additionalConstraints: BoxConstraints.Tight(new Size(
            100.0,
            100.0)));
        RenderBox child3 = new RenderConstrainedBox(additionalConstraints: BoxConstraints.Tight(new Size(
            100.0,
            100.0)));
        RenderBox stack = new RenderIndexedStack(
            index: 1,
            textDirection: TextDirection.Ltr,
            children: [child1, child2, child3]);

        List<RenderObject> visitedChildren = [];
        void Visitor(RenderObject child)
        {
            visitedChildren.Add(child);
        }

        Layout(stack);
        stack.VisitChildrenForSemantics(Visitor);

        Assert.Equal(1, visitedChildren.Count);
        Assert.Equal(child2, visitedChildren[0]);
    }

    [DebugOnlyFact(DisplayName = "Stack in Flex can layout with no children")]
    public void StackInFlexCanLayoutWithNoChildren()
    {
        // Render an empty Stack in a Flex
        var flex = new RenderFlex(
            textDirection: TextDirection.Ltr,
            mainAxisAlignment: MainAxisAlignment.SpaceEvenly,
            children: [new RenderStack(textDirection: TextDirection.Ltr, children: [])]);

        bool stackFlutterErrorThrown = false;
        Layout(
            flex,
            constraints: BoxConstraints.Tight(new Size(100.0, 100.0)),
            onErrors: () => stackFlutterErrorThrown = true);

        Assert.False(stackFlutterErrorThrown);
    }
}
