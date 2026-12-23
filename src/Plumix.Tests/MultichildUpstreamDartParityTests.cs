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

// Dart parity source: flutter/packages/flutter/test/widgets/multichild_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class MultichildUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "MultiChildRenderObjectElement control test")]
    public void MultiChildRenderObjectElementControlTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Stack(
            textDirection: TextDirection.Ltr,
            children:
            [
                new DecoratedBox(decoration: KBoxDecorationA),
                new DecoratedBox(decoration: KBoxDecorationB),
                new DecoratedBox(decoration: KBoxDecorationC),
            ]));

        CheckTree(tester, [KBoxDecorationA, KBoxDecorationB, KBoxDecorationC]);

        tester.PumpWidget(new Stack(
            textDirection: TextDirection.Ltr,
            children: [new DecoratedBox(decoration: KBoxDecorationA), new DecoratedBox(decoration: KBoxDecorationC)]));

        CheckTree(tester, [KBoxDecorationA, KBoxDecorationC]);

        tester.PumpWidget(new Stack(
            textDirection: TextDirection.Ltr,
            children:
            [
                new DecoratedBox(decoration: KBoxDecorationA),
                new DecoratedBox(key: new ValueKey<string>("b"), decoration: KBoxDecorationB),
                new DecoratedBox(decoration: KBoxDecorationC),
            ]));

        CheckTree(tester, [KBoxDecorationA, KBoxDecorationB, KBoxDecorationC]);

        tester.PumpWidget(new Stack(
            textDirection: TextDirection.Ltr,
            children:
            [
                new DecoratedBox(key: new ValueKey<string>("b"), decoration: KBoxDecorationB),
                new DecoratedBox(decoration: KBoxDecorationC),
                new DecoratedBox(key: new ValueKey<string>("a"), decoration: KBoxDecorationA),
            ]));

        CheckTree(tester, [KBoxDecorationB, KBoxDecorationC, KBoxDecorationA]);

        tester.PumpWidget(new Stack(
            textDirection: TextDirection.Ltr,
            children:
            [
                new DecoratedBox(key: new ValueKey<string>("a"), decoration: KBoxDecorationA),
                new DecoratedBox(decoration: KBoxDecorationC),
                new DecoratedBox(key: new ValueKey<string>("b"), decoration: KBoxDecorationB),
            ]));

        CheckTree(tester, [KBoxDecorationA, KBoxDecorationC, KBoxDecorationB]);

        tester.PumpWidget(new Stack(
            textDirection: TextDirection.Ltr,
            children: [new DecoratedBox(decoration: KBoxDecorationC)]));

        CheckTree(tester, [KBoxDecorationC]);

        tester.PumpWidget(new Stack(textDirection: TextDirection.Ltr));

        CheckTree(tester, []);
    }

    [Fact(DisplayName = "MultiChildRenderObjectElement with stateless widgets")]
    public void MultiChildRenderObjectElementWithStatelessWidgets()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Stack(
            textDirection: TextDirection.Ltr,
            children:
            [
                new DecoratedBox(decoration: KBoxDecorationA),
                new DecoratedBox(decoration: KBoxDecorationB),
                new DecoratedBox(decoration: KBoxDecorationC),
            ]));

        CheckTree(tester, [KBoxDecorationA, KBoxDecorationB, KBoxDecorationC]);

        tester.PumpWidget(new Stack(
            textDirection: TextDirection.Ltr,
            children:
            [
                new DecoratedBox(decoration: KBoxDecorationA),
                new DummyWidget(child: new DecoratedBox(decoration: KBoxDecorationB)),
                new DecoratedBox(decoration: KBoxDecorationC),
            ]));

        CheckTree(tester, [KBoxDecorationA, KBoxDecorationB, KBoxDecorationC]);

        tester.PumpWidget(new Stack(
            textDirection: TextDirection.Ltr,
            children:
            [
                new DecoratedBox(decoration: KBoxDecorationA),
                new DummyWidget(child: new DummyWidget(child: new DecoratedBox(decoration: KBoxDecorationB))),
                new DecoratedBox(decoration: KBoxDecorationC),
            ]));

        CheckTree(tester, [KBoxDecorationA, KBoxDecorationB, KBoxDecorationC]);

        tester.PumpWidget(new Stack(
            textDirection: TextDirection.Ltr,
            children:
            [
                new DummyWidget(child: new DummyWidget(child: new DecoratedBox(decoration: KBoxDecorationB))),
                new DummyWidget(child: new DecoratedBox(decoration: KBoxDecorationA)),
                new DecoratedBox(decoration: KBoxDecorationC),
            ]));

        CheckTree(tester, [KBoxDecorationB, KBoxDecorationA, KBoxDecorationC]);

        tester.PumpWidget(new Stack(
            textDirection: TextDirection.Ltr,
            children:
            [
                new DummyWidget(child: new DecoratedBox(decoration: KBoxDecorationB)),
                new DummyWidget(child: new DecoratedBox(decoration: KBoxDecorationA)),
                new DecoratedBox(decoration: KBoxDecorationC),
            ]));

        CheckTree(tester, [KBoxDecorationB, KBoxDecorationA, KBoxDecorationC]);

        tester.PumpWidget(new Stack(
            textDirection: TextDirection.Ltr,
            children:
            [
                new DummyWidget(key: new ValueKey<string>("b"), child: new DecoratedBox(decoration: KBoxDecorationB)),
                new DummyWidget(key: new ValueKey<string>("a"), child: new DecoratedBox(decoration: KBoxDecorationA)),
            ]));

        CheckTree(tester, [KBoxDecorationB, KBoxDecorationA]);

        tester.PumpWidget(new Stack(
            textDirection: TextDirection.Ltr,
            children:
            [
                new DummyWidget(key: new ValueKey<string>("a"), child: new DecoratedBox(decoration: KBoxDecorationA)),
                new DummyWidget(key: new ValueKey<string>("b"), child: new DecoratedBox(decoration: KBoxDecorationB)),
            ]));

        CheckTree(tester, [KBoxDecorationA, KBoxDecorationB]);

        tester.PumpWidget(new Stack(textDirection: TextDirection.Ltr));

        CheckTree(tester, []);
    }

    [Fact(DisplayName = "MultiChildRenderObjectElement with stateful widgets")]
    public void MultiChildRenderObjectElementWithStatefulWidgets()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Stack(
            textDirection: TextDirection.Ltr,
            children: [new DecoratedBox(decoration: KBoxDecorationA), new DecoratedBox(decoration: KBoxDecorationB)]));

        CheckTree(tester, [KBoxDecorationA, KBoxDecorationB]);

        tester.PumpWidget(new Stack(
            textDirection: TextDirection.Ltr,
            children:
            [
                new FlipWidget(
                    left: new DecoratedBox(decoration: KBoxDecorationA),
                    right: new DecoratedBox(decoration: KBoxDecorationB)),
                new DecoratedBox(decoration: KBoxDecorationC),
            ]));

        CheckTree(tester, [KBoxDecorationA, KBoxDecorationC]);

        FlipStatefulWidget(tester);
        tester.Pump();

        CheckTree(tester, [KBoxDecorationB, KBoxDecorationC]);

        tester.PumpWidget(new Stack(
            textDirection: TextDirection.Ltr,
            children:
            [
                new FlipWidget(
                    left: new DecoratedBox(decoration: KBoxDecorationA),
                    right: new DecoratedBox(decoration: KBoxDecorationB)),
            ]));

        CheckTree(tester, [KBoxDecorationB]);

        FlipStatefulWidget(tester);
        tester.Pump();

        CheckTree(tester, [KBoxDecorationA]);

        tester.PumpWidget(new Stack(
            textDirection: TextDirection.Ltr,
            children:
            [
                new FlipWidget(
                    key: new ValueKey<string>("flip"),
                    left: new DecoratedBox(decoration: KBoxDecorationA),
                    right: new DecoratedBox(decoration: KBoxDecorationB)),
            ]));

        tester.PumpWidget(new Stack(
            textDirection: TextDirection.Ltr,
            children:
            [
                new DecoratedBox(key: new ValueKey<string>("c"), decoration: KBoxDecorationC),
                new FlipWidget(
                    key: new ValueKey<string>("flip"),
                    left: new DecoratedBox(decoration: KBoxDecorationA),
                    right: new DecoratedBox(decoration: KBoxDecorationB)),
            ]));

        CheckTree(tester, [KBoxDecorationC, KBoxDecorationA]);

        FlipStatefulWidget(tester);
        tester.Pump();

        CheckTree(tester, [KBoxDecorationC, KBoxDecorationB]);

        tester.PumpWidget(new Stack(
            textDirection: TextDirection.Ltr,
            children:
            [
                new FlipWidget(
                    key: new ValueKey<string>("flip"),
                    left: new DecoratedBox(decoration: KBoxDecorationA),
                    right: new DecoratedBox(decoration: KBoxDecorationB)),
                new DecoratedBox(key: new ValueKey<string>("c"), decoration: KBoxDecorationC),
            ]));

        CheckTree(tester, [KBoxDecorationB, KBoxDecorationC]);
    }

    private static void CheckTree(FrameworkDartTester tester, List<BoxDecoration> expectedDecorations)
    {
        MultiChildRenderObjectElement element = (MultiChildRenderObjectElement)tester.Element(Find.ByElementPredicate(
            element => element is MultiChildRenderObjectElement));
        Assert.NotNull(element);
        Assert.IsAssignableFrom<RenderStack>(element.RenderObject);
        var renderObject = (RenderStack)element.RenderObject;
        try
        {
            RenderObject? child = renderObject.FirstChild;
            foreach (var decoration in expectedDecorations)
            {
                Assert.IsAssignableFrom<RenderDecoratedBox>(child);
                var decoratedBox = (RenderDecoratedBox)child!;
                Assert.Equal(decoration, decoratedBox.Decoration);
                var decoratedBoxParentData = (StackParentData)decoratedBox.parentData!;
                child = decoratedBoxParentData.nextSibling;
            }
            Assert.Null(child);
        }
        catch (Exception e)
        {
            Print.DebugPrint(renderObject.ToStringDeep());
            throw;
        }
    }

    private sealed class DummyWidget : StatelessWidget
    {
        public Widget Child { get; }

        public DummyWidget(Widget child, Key? key = null) : base(key: key)
        {
            Child = child;
        }

        public override Widget Build(BuildContext context) => Child;
    }
}
