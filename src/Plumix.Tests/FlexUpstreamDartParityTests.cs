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

// Dart parity source: flutter/packages/flutter/test/widgets/flex_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class FlexUpstreamDartParityTests : UpstreamDartTestBase
{
    private static Widget ConstrainedFlex(Axis direction, MainAxisAlignment mainAxisAlignment, double spacing)
    {
        return new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: SizedBox.Square(
                dimension: 300.0,
                child: new Flex(
                    direction: direction,
                    mainAxisAlignment: mainAxisAlignment,
                    spacing: spacing,
                    children:
                    [
                        SizedBox.Square(dimension: 50.0),
                        SizedBox.Square(dimension: 50.0),
                        SizedBox.Square(dimension: 50.0),
                    ]))));
    }

    [Fact(DisplayName = "Can hit test flex children of stacks")]
    public void CanHitTestFlexChildrenOfStacks()
    {
        using FrameworkDartTester tester = CreateTester();
        bool didReceiveTap = false;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ColoredBox(
                color: new Color(0xFF00FF00),
                child: new Stack(
                    children:
                    [
                        new Positioned(
                            top: 10.0,
                            left: 10.0,
                            child: new Column(
                                children:
                                [
                                    new GestureDetector(
                                        onTap: () => didReceiveTap = true,
                                        child: new Container(
                                            color: new Color(0xFF0000FF),
                                            width: 100.0,
                                            height: 100.0,
                                            child: new Center(child: new Text("X", textDirection: TextDirection.Ltr)))),
                                ])),
                    ]))));

        tester.Tap(Find.Text("X"));
        Assert.True(didReceiveTap);
    }

    [Fact(DisplayName = "Doesn't overflow because of floating point accumulated error")]
    public void DoesntOverflowBecauseOfFloatingPointAccumulatedError()
    {
        using FrameworkDartTester tester = CreateTester();
        // both of these cases have failed in the past due to floating point issues
        tester.PumpWidget(new Center(child: new SizedBox(
            height: 400.0,
            child: new Column(
                children:
                [
                    new Expanded(child: new SizedBox()),
                    new Expanded(child: new SizedBox()),
                    new Expanded(child: new SizedBox()),
                    new Expanded(child: new SizedBox()),
                    new Expanded(child: new SizedBox()),
                    new Expanded(child: new SizedBox()),
                ]))));
        tester.PumpWidget(new Center(child: new SizedBox(
            height: 199.0,
            child: new Column(
                children:
                [
                    new Expanded(child: new SizedBox()),
                    new Expanded(child: new SizedBox()),
                    new Expanded(child: new SizedBox()),
                    new Expanded(child: new SizedBox()),
                    new Expanded(child: new SizedBox()),
                    new Expanded(child: new SizedBox()),
                ]))));
    }

    [DebugOnlyFact(DisplayName = "Error information is printed correctly")]
    public void ErrorInformationIsPrintedCorrectly()
    {
        using FrameworkDartTester tester = CreateTester();
        // We run this twice, the first time without an error, so that the second time
        // we only get a single exception. Otherwise we'd get two, the one we want and
        // an extra one when we discover we never computed a size.
        tester.PumpWidget(new Column(children: [new Column()]), duration: TimeSpan.Zero, phase: EnginePhase.Layout);

        // Turn off intrinsics checking, which also fails with the same exception.
        bool checkIntrinsicSizes = RenderingDebug.CheckIntrinsicSizes;
        RenderingDebug.CheckIntrinsicSizes = false;
        tester.PumpWidget(
            new Column(children: [new Column(children: [new Expanded(child: new Container())])]),
            duration: TimeSpan.Zero,
            phase: EnginePhase.Layout);
        RenderingDebug.CheckIntrinsicSizes = checkIntrinsicSizes;
        string message = tester.TakeException()!.ToString()!;
        Assert.Contains("\n" + "See also:", message);
    }

    [Fact(DisplayName = "Can set and update clipBehavior")]
    public void CanSetAndUpdateClipBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Flex(direction: Axis.Vertical));
        RenderFlex renderObject = tester.AllRenderObjects.OfType<RenderFlex>().First();
        Assert.Equal(Clip.None, renderObject.ClipBehavior);

        tester.PumpWidget(new Flex(direction: Axis.Vertical, clipBehavior: Clip.AntiAlias));
        Assert.Equal(Clip.AntiAlias, renderObject.ClipBehavior);
    }

    [Fact(DisplayName = "Flex/Column/Row can be const-constructed")]
    public void FlexColumnRowCanBeConstConstructed()
    {
        new Flex(direction: Axis.Vertical);
        new Column();
        new Row();
    }

    [Fact(DisplayName = "Default Flex.spacing value")]
    public void DefaultFlexSpacingValue()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Flex(direction: Axis.Vertical));

        Flex flex = tester.Widget<Flex>(Find.ByType<Flex>());
        Assert.Equal(0.0, flex.Spacing);
    }

    [Fact(DisplayName = "Can update Flex.spacing value")]
    public void CanUpdateFlexSpacingValue()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFlex(double spacing)
        {
            return new Center(child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Flex(
                    spacing: spacing,
                    direction: Axis.Vertical,
                    mainAxisSize: MainAxisSize.Min,
                    children:
                    [
                        new Container(height: 100.0, width: 100.0, color: new Color(0xFFFF0000)),
                        new Container(height: 100.0, width: 100.0, color: new Color(0xFF0000FF)),
                        new Container(height: 100.0, width: 100.0, color: new Color(0xff00FF00)),
                    ])));
        }

        tester.PumpWidget(BuildFlex(spacing: 8.0));

        RenderFlex renderObject = tester.AllRenderObjects.OfType<RenderFlex>().First();
        Assert.Equal(8.0, renderObject.Spacing);
        Assert.Equal(100.0, tester.GetSize(Find.ByType<Flex>()).Width);
        Assert.Equal(316.0, tester.GetSize(Find.ByType<Flex>()).Height);

        tester.PumpWidget(BuildFlex(spacing: 18.0));

        renderObject = tester.AllRenderObjects.OfType<RenderFlex>().First();
        Assert.Equal(18.0, renderObject.Spacing);
        Assert.Equal(100.0, tester.GetSize(Find.ByType<Flex>()).Width);
        Assert.Equal(336.0, tester.GetSize(Find.ByType<Flex>()).Height);
    }

    [DebugOnlyFact(DisplayName = "Overconstrained Flex with MainAxisAlignment.start and spacing")]
    public void OverconstrainedFlexWithMainAxisAlignmentStartAndSpacing()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(ConstrainedFlex(
            direction: Axis.Vertical,
            mainAxisAlignment: MainAxisAlignment.Start,
            spacing: 50.0));
        // 50.0 * 3 (children) + 50.0 * 2 (spacing) = 250.0 < 300.0 (constraints)
        Assert.Null(tester.TakeException());

        tester.PumpWidget(ConstrainedFlex(
            direction: Axis.Vertical,
            mainAxisAlignment: MainAxisAlignment.Start,
            spacing: 100.0));
        // 50.0 * 3 (children) + 100.0 * 2 (spacing) = 350.0 > 300.0 (constraints)
        Assert.IsAssignableFrom<AssertionError>(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "Overconstrained Flex with MainAxisAlignment.end and spacing")]
    public void OverconstrainedFlexWithMainAxisAlignmentEndAndSpacing()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(ConstrainedFlex(
            direction: Axis.Vertical,
            mainAxisAlignment: MainAxisAlignment.End,
            spacing: 50.0));
        // 50.0 * 3 (children) + 50.0 * 2 (spacing) = 250.0 < 300.0 (constraints)
        Assert.Null(tester.TakeException());

        tester.PumpWidget(ConstrainedFlex(
            direction: Axis.Vertical,
            mainAxisAlignment: MainAxisAlignment.End,
            spacing: 100.0));
        // 50.0 * 3 (children) + 100.0 * 2 (spacing) = 350.0 > 300.0 (constraints)
        Assert.IsAssignableFrom<AssertionError>(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "Overconstrained Flex with MainAxisAlignment.center and spacing")]
    public void OverconstrainedFlexWithMainAxisAlignmentCenterAndSpacing()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(ConstrainedFlex(
            direction: Axis.Vertical,
            mainAxisAlignment: MainAxisAlignment.Center,
            spacing: 50.0));
        // 50.0 * 3 (children) + 50.0 * 2 (spacing) = 250.0 < 300.0 (constraints)
        Assert.Null(tester.TakeException());

        tester.PumpWidget(ConstrainedFlex(
            direction: Axis.Vertical,
            mainAxisAlignment: MainAxisAlignment.Center,
            spacing: 100.0));
        // 50.0 * 3 (children) + 100.0 * 2 (spacing) = 350.0 > 300.0 (constraints)
        Assert.IsAssignableFrom<AssertionError>(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "Overconstrained Flex with MainAxisAlignment.spaceAround and spacing")]
    public void OverconstrainedFlexWithMainAxisAlignmentSpaceAroundAndSpacing()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(ConstrainedFlex(
            direction: Axis.Vertical,
            mainAxisAlignment: MainAxisAlignment.SpaceAround,
            spacing: 50.0));
        // 50.0 * 3 (children) + 50.0 * 2 (spacing) = 250.0 < 300.0 (constraints)
        Assert.Null(tester.TakeException());

        tester.PumpWidget(ConstrainedFlex(
            direction: Axis.Vertical,
            mainAxisAlignment: MainAxisAlignment.SpaceAround,
            spacing: 100.0));
        // 50.0 * 3 (children) + 100.0 * 2 (spacing) = 350.0 > 300.0 (constraints)
        Assert.IsAssignableFrom<AssertionError>(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "Overconstrained Flex with MainAxisAlignment.spaceEvenly and spacing")]
    public void OverconstrainedFlexWithMainAxisAlignmentSpaceEvenlyAndSpacing()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(ConstrainedFlex(
            direction: Axis.Vertical,
            mainAxisAlignment: MainAxisAlignment.SpaceEvenly,
            spacing: 50.0));
        // 50.0 * 3 (children) + 50.0 * 2 (spacing) = 250.0 < 300.0 (constraints)
        Assert.Null(tester.TakeException());

        tester.PumpWidget(ConstrainedFlex(
            direction: Axis.Vertical,
            mainAxisAlignment: MainAxisAlignment.SpaceEvenly,
            spacing: 100.0));
        // 50.0 * 3 (children) + 100.0 * 2 (spacing) = 350.0 > 300.0 (constraints)
        Assert.IsAssignableFrom<AssertionError>(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "Overconstrained Flex with MainAxisAlignment.spaceBetween and spacing")]
    public void OverconstrainedFlexWithMainAxisAlignmentSpaceBetweenAndSpacing()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(ConstrainedFlex(
            direction: Axis.Vertical,
            mainAxisAlignment: MainAxisAlignment.SpaceBetween,
            spacing: 50.0));
        // 50.0 * 3 (children) + 50.0 * 2 (spacing) = 250.0 < 300.0 (constraints)
        Assert.Null(tester.TakeException());

        tester.PumpWidget(ConstrainedFlex(
            direction: Axis.Vertical,
            mainAxisAlignment: MainAxisAlignment.SpaceBetween,
            spacing: 100.0));
        // 50.0 * 3 (children) + 100.0 * 2 (spacing) = 350.0 > 300.0 (constraints)
        Assert.IsAssignableFrom<AssertionError>(tester.TakeException());
    }
}
