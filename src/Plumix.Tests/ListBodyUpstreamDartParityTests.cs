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

// Dart parity source: flutter/packages/flutter/test/widgets/list_body_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ListBodyUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly List<Widget> Children =
    [
        new SizedBox(width: 200.0, height: 150.0),
        new SizedBox(width: 200.0, height: 150.0),
        new SizedBox(width: 200.0, height: 150.0),
        new SizedBox(width: 200.0, height: 150.0),
    ];

    [Fact(DisplayName = "ListBody down")]
    public void ListBodyDown()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Flex(direction: Axis.Vertical, children: [new ListBody(children: Children)]));

        ExpectRects(
            tester,
            [
                Rect.FromLTWH(0.0, 0.0, 800.0, 150.0),
                Rect.FromLTWH(0.0, 150.0, 800.0, 150.0),
                Rect.FromLTWH(0.0, 300.0, 800.0, 150.0),
                Rect.FromLTWH(0.0, 450.0, 800.0, 150.0),
            ]);
    }

    [Fact(DisplayName = "ListBody up")]
    public void ListBodyUp()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Flex(
            direction: Axis.Vertical,
            children: [new ListBody(reverse: true, children: Children)]));

        ExpectRects(
            tester,
            [
                Rect.FromLTWH(0.0, 450.0, 800.0, 150.0),
                Rect.FromLTWH(0.0, 300.0, 800.0, 150.0),
                Rect.FromLTWH(0.0, 150.0, 800.0, 150.0),
                Rect.FromLTWH(0.0, 0.0, 800.0, 150.0),
            ]);
    }

    [Fact(DisplayName = "ListBody right")]
    public void ListBodyRight()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Flex(
            textDirection: TextDirection.Ltr,
            direction: Axis.Horizontal,
            children:
            [
                new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new ListBody(mainAxis: Axis.Horizontal, children: Children)),
            ]));

        ExpectRects(
            tester,
            [
                Rect.FromLTWH(0.0, 0.0, 200.0, 600.0),
                Rect.FromLTWH(200.0, 0.0, 200.0, 600.0),
                Rect.FromLTWH(400.0, 0.0, 200.0, 600.0),
                Rect.FromLTWH(600.0, 0.0, 200.0, 600.0),
            ]);
    }

    [Fact(DisplayName = "ListBody left")]
    public void ListBodyLeft()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Flex(
            textDirection: TextDirection.Ltr,
            direction: Axis.Horizontal,
            children:
            [
                new Directionality(
                    textDirection: TextDirection.Rtl,
                    child: new ListBody(mainAxis: Axis.Horizontal, children: Children)),
            ]));

        ExpectRects(
            tester,
            [
                Rect.FromLTWH(600.0, 0.0, 200.0, 600.0),
                Rect.FromLTWH(400.0, 0.0, 200.0, 600.0),
                Rect.FromLTWH(200.0, 0.0, 200.0, 600.0),
                Rect.FromLTWH(0.0, 0.0, 200.0, 600.0),
            ]);
    }

    [DebugOnlyFact(DisplayName = "Limited space along main axis error")]
    public void LimitedSpaceAlongMainAxisError()
    {
        using FrameworkDartTester tester = CreateTester();
        FlutterExceptionHandler oldHandler = FlutterError.OnError!;
        List<FlutterErrorDetails> errors = [];
        FlutterError.OnError = error => errors.Add(error);
        try
        {
            tester.PumpWidget(SizedBox.Square(
                dimension: 100.0,
                child: new Directionality(
                    textDirection: TextDirection.Rtl,
                    child: new ListBody(mainAxis: Axis.Horizontal, children: Children))));
        }
        finally
        {
            FlutterError.OnError = oldHandler;
        }
        Assert.NotEmpty(errors);
        Assert.IsAssignableFrom<FlutterError>(errors[0].Exception);
        Assert.Equal(
            "FlutterError\n"
                + "   RenderListBody must have unlimited space along its main axis.\n"
                + "   RenderListBody does not clip or resize its children, so it must\n"
                + "   be placed in a parent that does not constrain the main axis.\n"
                + "   You probably want to put the RenderListBody inside a\n"
                + "   RenderViewport with a matching main axis.\n",
            FrameworkDartTester.IgnoringHashCodes(((FlutterError)errors[0].Exception).ToStringDeep()));
    }

    [DebugOnlyFact(DisplayName = "Nested ListBody unbounded cross axis error")]
    public void NestedListBodyUnboundedCrossAxisError()
    {
        using FrameworkDartTester tester = CreateTester();
        FlutterExceptionHandler oldHandler = FlutterError.OnError!;
        List<FlutterErrorDetails> errors = [];
        FlutterError.OnError = error => errors.Add(error);
        try
        {
            tester.PumpWidget(new Flex(
                textDirection: TextDirection.Ltr,
                direction: Axis.Horizontal,
                children:
                [
                    new Directionality(
                        textDirection: TextDirection.Ltr,
                        child: new ListBody(
                            mainAxis: Axis.Horizontal,
                            children:
                            [
                                new Flex(
                                    textDirection: TextDirection.Ltr,
                                    direction: Axis.Vertical,
                                    children:
                                    [
                                        new Directionality(
                                            textDirection: TextDirection.Ltr,
                                            child: new ListBody(children: Children)),
                                    ]),
                            ])),
                ]));
        }
        finally
        {
            FlutterError.OnError = oldHandler;
        }
        Assert.NotEmpty(errors);
        Assert.IsAssignableFrom<FlutterError>(errors[0].Exception);
        Assert.Equal(
            "FlutterError\n"
                + "   RenderListBody must have a bounded constraint for its cross axis.\n"
                + "   RenderListBody forces its children to expand to fit the\n"
                + "   RenderListBody's container, so it must be placed in a parent that\n"
                + "   constrains the cross axis to a finite dimension.\n"
                + "   If you are attempting to nest a RenderListBody with one direction\n"
                + "   inside one of another direction, you will want to wrap the inner\n"
                + "   one inside a box that fixes the dimension in that direction, for\n"
                + "   example, a RenderIntrinsicWidth or RenderIntrinsicHeight object.\n"
                + "   This is relatively expensive, however.\n",
            FrameworkDartTester.IgnoringHashCodes(((FlutterError)errors[0].Exception).ToStringDeep()));
    }

    private static void ExpectRects(FrameworkDartTester tester, List<Rect> expected)
    {
        Finder finder = Find.ByType<SizedBox>();
        List<Rect> actual = [];
        {
            for (int i = 0; i < expected.Count; ++i)
            {
                Finder current = finder.At(i);
                Finds.OneWidget(current);
                actual.Add(tester.GetRect(finder.At(i)));
            }
        }
        Finds.Nothing(finder.At(expected.Count));
        Assert.Equal(expected, actual);
    }
}
