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

// Dart parity source: flutter/packages/flutter/test/widgets/slivers_block_global_key_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SliversBlockGlobalKeyUpstreamDartParityTests : UpstreamDartTestBase
{
    private static int GlobalGeneration = 0;

    [Fact(DisplayName = "Viewport+SliverBlock with GlobalKey reparenting")]
    public void ViewportSliverBlockWithGlobalKeyReparenting()
    {
        using FrameworkDartTester tester = CreateTester();
        Test(tester, 0.0, [1, 2, 3, 4, 5, 6, 7, 8, 9]);
        Verify(
            tester,
            [
                Offset.Zero,
                new Offset(0.0, 100.0),
                new Offset(0.0, 200.0),
                new Offset(0.0, 300.0),
                new Offset(0.0, 400.0),
                new Offset(0.0, 500.0),
            ],
            "1:1 2:1 3:1 4:1 5:1 6:1 ");
        // gen 2 - flipping the order:
        Test(tester, 0.0, [9, 8, 7, 6, 5, 4, 3, 2, 1]);
        Verify(
            tester,
            [
                Offset.Zero,
                new Offset(0.0, 100.0),
                new Offset(0.0, 200.0),
                new Offset(0.0, 300.0),
                new Offset(0.0, 400.0),
                new Offset(0.0, 500.0),
            ],
            "9:2 8:2 7:2 6:1 5:1 4:1 ");
        // gen 3 - flipping the order back:
        Test(tester, 0.0, [1, 2, 3, 4, 5, 6, 7, 8, 9]);
        Verify(
            tester,
            [
                Offset.Zero,
                new Offset(0.0, 100.0),
                new Offset(0.0, 200.0),
                new Offset(0.0, 300.0),
                new Offset(0.0, 400.0),
                new Offset(0.0, 500.0),
            ],
            "1:3 2:3 3:3 4:1 5:1 6:1 ");
        // gen 4 - removal:
        Test(tester, 0.0, [1, 2, 3, 5, 6, 7, 8, 9]);
        Verify(
            tester,
            [
                Offset.Zero,
                new Offset(0.0, 100.0),
                new Offset(0.0, 200.0),
                new Offset(0.0, 300.0),
                new Offset(0.0, 400.0),
                new Offset(0.0, 500.0),
            ],
            "1:3 2:3 3:3 5:1 6:1 7:4 ");
        // gen 5 - insertion:
        Test(tester, 0.0, [1, 2, 3, 4, 5, 6, 7, 8, 9]);
        Verify(
            tester,
            [
                Offset.Zero,
                new Offset(0.0, 100.0),
                new Offset(0.0, 200.0),
                new Offset(0.0, 300.0),
                new Offset(0.0, 400.0),
                new Offset(0.0, 500.0),
            ],
            "1:3 2:3 3:3 4:5 5:1 6:1 ");
        // gen 6 - adjacent reordering:
        Test(tester, 0.0, [1, 2, 3, 5, 4, 6, 7, 8, 9]);
        Verify(
            tester,
            [
                Offset.Zero,
                new Offset(0.0, 100.0),
                new Offset(0.0, 200.0),
                new Offset(0.0, 300.0),
                new Offset(0.0, 400.0),
                new Offset(0.0, 500.0),
            ],
            "1:3 2:3 3:3 5:1 4:5 6:1 ");
        // gen 7 - scrolling:
        Test(tester, 120.0, [1, 2, 3, 5, 4, 6, 7, 8, 9]);
        Verify(
            tester,
            [
                new Offset(0.0, -20.0),
                new Offset(0.0, 80.0),
                new Offset(0.0, 180.0),
                new Offset(0.0, 280.0),
                new Offset(0.0, 380.0),
                new Offset(0.0, 480.0),
                new Offset(0.0, 580.0),
            ],
            "2:3 3:3 5:1 4:5 6:1 7:7 8:7 ");
    }

    private sealed class GenerationText : StatefulWidget
    {
        public int Value { get; }

        public GenerationText(int value, Key? key = null) : base(key: key)
        {
            Value = value;
        }

        public override State CreateState() => new GenerationTextState();
    }

    private sealed class GenerationTextState : State<GenerationText>
    {
        public int Generation { get; }

        public GenerationTextState()
        {
            Generation = GlobalGeneration;
        }

        public override Widget Build(BuildContext context) => new Text(
            $"{Widget.Value}:{Generation} ",
            textDirection: TextDirection.Ltr);
    }

    private static void Test(FrameworkDartTester tester, double offset, List<int> keys)
    {
        var viewportOffset = ViewportOffset.Fixed(offset);
        GlobalGeneration += 1;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Viewport(
                scrollCacheExtent: ScrollCacheExtent.Pixels(0.0),
                offset: viewportOffset,
                slivers:
                [
                    SliverList.FromChildren(
                        children: keys.Select<int, Widget>(key => new SizedBox(
                            key: new GlobalObjectKey<State>(key),
                            height: 100.0,
                            child: new GenerationText(key))).ToList()),
                ])));
    }

    private static void Verify(FrameworkDartTester tester, List<Offset> answerKey, string text)
    {
        List<Offset> testAnswers =
            tester.RenderObjectList<RenderBox>(Find.ByType<SizedBox>()).Select(target => target.LocalToGlobal(
            Offset.Zero)).ToList();
        Assert.Equal(answerKey, testAnswers);
        string foundText = tester.WidgetList<Text>(Find.ByType<Text>()).Select(widget => widget.Data!).Aggregate(
            (value, element) => value + element);
        Assert.Equal(text, foundText);
    }
}
