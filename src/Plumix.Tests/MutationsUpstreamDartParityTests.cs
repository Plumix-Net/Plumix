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

// Dart parity source: flutter/packages/flutter/test/rendering/mutations_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class MutationsUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "moving children")]
    public void MovingChildren()
    {
        RenderBox child1 = null!;
        RenderBox child2 = null!;
        bool movedChild1 = false;
        bool movedChild2 = false;
        var block = new RenderFlex(textDirection: TextDirection.Ltr);
        block.Add(child1 = new RenderLayoutTestBox(() => movedChild1 = true));
        block.Add(child2 = new RenderLayoutTestBox(() => movedChild2 = true));

        Assert.False(movedChild1);
        Assert.False(movedChild2);
        Layout(block);
        Assert.True(movedChild1);
        Assert.True(movedChild2);

        movedChild1 = false;
        movedChild2 = false;

        Assert.False(movedChild1);
        Assert.False(movedChild2);
        PumpFrame();
        Assert.False(movedChild1);
        Assert.False(movedChild2);

        block.Move(child1, after: child2);
        Assert.False(movedChild1);
        Assert.False(movedChild2);
        PumpFrame();
        Assert.True(movedChild1);
        Assert.True(movedChild2);

        movedChild1 = false;
        movedChild2 = false;

        Assert.False(movedChild1);
        Assert.False(movedChild2);
        PumpFrame();
        Assert.False(movedChild1);
        Assert.False(movedChild2);
    }

    private static FlutterError CatchLayoutError(RenderBox box)
    {
        object? error = null;
        Layout(box, onErrors: () => error = TestRenderingFlutterBinding.Instance.TakeFlutterErrorDetails()!.Exception);
        Assert.IsAssignableFrom<FlutterError>(error);
        return (FlutterError)error!;
    }

    [DebugOnlyFact(DisplayName = "Throws when illegal mutations are attempted:  marking itself dirty in performLayout")]
    public void MarkingItselfDirtyInPerformLayout()
    {
        RenderBox child1 = null!;
        var block = new RenderFlex(textDirection: TextDirection.Ltr);
        block.Add(child1 = new RenderLayoutTestBox(() => { }, onPerformLayout: () => child1.MarkNeedsLayout()));

        string message = CatchLayoutError(block).Message;
        DartMatchers.EqualsIgnoringWhitespace(
            "A RenderLayoutTestBox was mutated in its own performLayout implementation.\n"
                + "A RenderObject must not re-dirty itself while still being laid out.\n"
                + "The RenderObject being mutated was:\n"
                + $"{child1.ToStringShort()}\n"
                + "Consider using the LayoutBuilder widget to dynamically change a subtree during layout.",
            message);
    }

    [DebugOnlyFact(
        DisplayName = "Throws when illegal mutations are attempted:  marking a sibling dirty in performLayout")]
    public void MarkingASiblingDirtyInPerformLayout()
    {
        RenderBox child1 = null!;
        RenderBox child2 = null!;
        var block = new RenderFlex(textDirection: TextDirection.Ltr);
        block.Add(child1 = new RenderLayoutTestBox(() => { }));
        block.Add(child2 = new RenderLayoutTestBox(() => { }, onPerformLayout: () => child1.MarkNeedsLayout()));

        string message = CatchLayoutError(block).Message;
        DartMatchers.EqualsIgnoringWhitespace(
            "A RenderLayoutTestBox was mutated in RenderLayoutTestBox.performLayout.\n"
                + "A RenderObject must not mutate another RenderObject from a different render subtree in its "
                + "performLayout method.\n"
                + "The RenderObject being mutated was:\n"
                + $"{child1.ToStringShort()}\n"
                + "The RenderObject that was mutating the said RenderLayoutTestBox was:\n"
                + $"{child2.ToStringShort()}\n"
                + "Their common ancestor was:\n"
                + $"{block.ToStringShort()}\n"
                + "Mutating the layout of another RenderObject may cause some RenderObjects in its subtree to be "
                + "laid out more than once. Consider using the LayoutBuilder widget to dynamically mutate a subtree "
                + "during layout.",
            message);
    }

    [DebugOnlyFact(
        DisplayName = "Throws when illegal mutations are attempted:  marking a descendant dirty in performLayout")]
    public void MarkingADescendantDirtyInPerformLayout()
    {
        RenderBox child1 = null!;
        var block = new RenderFlex(textDirection: TextDirection.Ltr);
        block.Add(child1 = new RenderLayoutTestBox(() => { }));
        block.Add(new RenderLayoutTestBox(child1.MarkNeedsLayout));

        string message = CatchLayoutError(block).Message;
        DartMatchers.EqualsIgnoringWhitespace(
            "A RenderLayoutTestBox was mutated in RenderFlex.performLayout.\n"
                + "A RenderObject must not mutate its descendants in its performLayout method.\n"
                + "The RenderObject being mutated was:\n"
                + $"{child1.ToStringShort()}\n"
                + "The ancestor RenderObject that was mutating the said RenderLayoutTestBox was:\n"
                + $"{block.ToStringShort()}\n"
                + "Mutating the layout of another RenderObject may cause some RenderObjects in its subtree to be "
                + "laid out more than once. Consider using the LayoutBuilder widget to dynamically mutate a subtree "
                + "during layout.",
            message);
    }

    [DebugOnlyFact(DisplayName =
        "Throws when illegal mutations are attempted:  marking an out-of-band mutation in performLayout")]
    public void MarkingAnOutOfBandMutationInPerformLayout()
    {
        RenderProxyBox child1 = null!;
        RenderProxyBox child11 = null!;
        RenderProxyBox child2 = null!;
        RenderProxyBox child21 = null!;
        var block = new RenderFlex(textDirection: TextDirection.Ltr);
        block.Add(child1 = new RenderLayoutTestBox(() => { }));
        block.Add(child2 = new RenderLayoutTestBox(() => { }));
        child1.Child = child11 = new RenderLayoutTestBox(() => { });
        Layout(block);

        Assert.False(block.DebugNeedsLayout);
        Assert.False(child1.DebugNeedsLayout);
        Assert.False(child11.DebugNeedsLayout);
        Assert.False(child2.DebugNeedsLayout);

        // Add a new child to child2 which is a relayout boundary.
        child2.Child = child21 = new RenderLayoutTestBox(() => { }, onPerformLayout: child11.MarkNeedsLayout);

        FlutterError? error = null;
        PumpFrame(
            onErrors: () => error =
                (FlutterError)TestRenderingFlutterBinding.Instance.TakeFlutterErrorDetails()!.Exception);

        DartMatchers.EqualsIgnoringWhitespace(
            "A RenderLayoutTestBox was mutated in RenderLayoutTestBox.performLayout.\n"
                + "The RenderObject was mutated when none of its ancestors is actively performing layout.\n"
                + "The RenderObject being mutated was:\n"
                + $"{child11.ToStringShort()}\n"
                + "The RenderObject that was mutating the said RenderLayoutTestBox was:\n"
                + $"{child21.ToStringShort()}",
            error!.Message);
    }

    private sealed class RenderLayoutTestBox : RenderProxyBox
    {
        public Action OnLayout { get; }

        public Action? OnPerformLayout { get; }

        public RenderLayoutTestBox(Action onLayout, Action? onPerformLayout = null)
        {
            OnLayout = onLayout;
            OnPerformLayout = onPerformLayout;
        }

        public override void Layout(IConstraints constraints, bool parentUsesSize = false)
        {
            // Doing this in tests is ok, but if you're writing your own
            // render object, you want to override performLayout(), not
            // layout(). Overriding layout() would remove many critical
            // performance optimizations of the rendering system, as well as
            // many bypassing many checked-mode integrity checks.
            base.Layout(constraints, parentUsesSize: parentUsesSize);
            OnLayout();
        }

        protected override bool SizedByParent => true;

        protected override void PerformLayout()
        {
            Child?.Layout(Constraints, parentUsesSize: true);
            OnPerformLayout?.Invoke();
        }
    }
}
