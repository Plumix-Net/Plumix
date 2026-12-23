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

// Dart parity source: flutter/packages/flutter/test/widgets/semantics_9_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class Semantics9UpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "BlockSemantics hides semantic nodes of siblings")]
    public void HidesSemanticNodesOfSiblings()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new Stack(
            textDirection: TextDirection.Ltr,
            children:
            [
                new Semantics(label: "layer#1", textDirection: TextDirection.Ltr, child: new Container()),
                new BlockSemantics(),
                new Semantics(label: "layer#2", textDirection: TextDirection.Ltr, child: new Container()),
            ]));

        Assert.False(semantics.IncludesNodeWith(label: "layer#1"));

        tester.PumpWidget(new Stack(
            textDirection: TextDirection.Ltr,
            children: [new Semantics(label: "layer#1", textDirection: TextDirection.Ltr, child: new Container())]));

        semantics.ExpectIncludesNodeWith(label: "layer#1");

        semantics.Dispose();
    }

    [Fact(DisplayName =
        "BlockSemantics does not hides semantic nodes of siblings outside the current semantic boundary")]
    public void DoesNotHidesSemanticNodesOfSiblingsOutsideTheCurrentSemanticBoundary()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Stack(
                children:
                [
                    new Semantics(label: "#1", child: new Container()),
                    new Semantics(
                        label: "#2",
                        container: true,
                        explicitChildNodes: true,
                        child: new Stack(
                            children:
                            [
                                new Semantics(label: "NOT#2.1", child: new Container()),
                                new Semantics(
                                    label: "#2.2",
                                    child: new BlockSemantics(child: new Semantics(
                                        container: true,
                                        label: "#2.2.1",
                                        child: new Container()))),
                                new Semantics(label: "#2.3", child: new Container()),
                            ])),
                    new Semantics(label: "#3", child: new Container()),
                ])));

        semantics.ExpectIncludesNodeWith(label: "#1");
        semantics.ExpectIncludesNodeWith(label: "#2");
        Assert.False(semantics.IncludesNodeWith(label: "NOT#2.1"));
        semantics.ExpectIncludesNodeWith(label: "#2.2");
        semantics.ExpectIncludesNodeWith(label: "#2.2.1");
        semantics.ExpectIncludesNodeWith(label: "#2.3");
        semantics.ExpectIncludesNodeWith(label: "#3");

        semantics.Dispose();
    }

    [Fact(DisplayName = "BlockSemantics node is semantic boundary and blocking previously painted nodes")]
    public void NodeIsSemanticBoundaryAndBlockingPreviouslyPaintedNodes()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        var stackKey = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Stack(
                key: stackKey,
                children:
                [
                    new Semantics(label: "NOT#1", child: new Container()),
                    new BoundaryBlockSemantics(child: new Semantics(label: "#2.1", child: new Container())),
                    new Semantics(label: "#3", child: new Container()),
                ])));

        Assert.False(semantics.IncludesNodeWith(label: "NOT#1"));
        semantics.ExpectIncludesNodeWith(label: "#2.1");
        semantics.ExpectIncludesNodeWith(label: "#3");

        semantics.Dispose();
    }

    private sealed class BoundaryBlockSemantics : SingleChildRenderObjectWidget
    {
        public BoundaryBlockSemantics(Widget child, Key? key = null) : base(key: key, child: child)
        {
        }

        public override RenderBoundaryBlockSemantics CreateRenderObject(BuildContext context) =>
            new RenderBoundaryBlockSemantics();
    }

    private sealed class RenderBoundaryBlockSemantics : RenderProxyBox
    {
        public RenderBoundaryBlockSemantics()
        {
        }

        protected override void DescribeSemanticsConfiguration(SemanticsConfiguration config)
        {
            base.InvokeDescribeSemanticsConfiguration(config);

            config.IsBlockingSemanticsOfPreviouslyPaintedNodes = true;
            config.IsSemanticBoundary = true;
        }
    }
}
