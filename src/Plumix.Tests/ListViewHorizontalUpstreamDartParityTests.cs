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

// Dart parity source: flutter/packages/flutter/test/widgets/list_view_horizontal_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ListViewHorizontalUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly List<int> Items = [0, 1, 2, 3, 4, 5];

    [Fact(DisplayName = "Drag horizontally with scroll anchor at start (LTR)")]
    public void DragHorizontallyWithScrollAnchorAtStartLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(textDirection: TextDirection.Ltr));

        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Drag(Find.Text("1"), new Offset(-300.0, 0.0), touchSlopX: 0.0);
        tester.Pump(TimeSpan.FromSeconds(1));
        // screen is 800px wide, and has the following items:
        //   -10..280 = 1
        //   280..570 = 2
        //   570..860 = 3
        Finds.Nothing(Find.Text("0"));
        Finds.OneWidget(Find.Text("1"));
        Finds.OneWidget(Find.Text("2"));
        Finds.OneWidget(Find.Text("3"));
        Finds.Nothing(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));

        // the center of item 3 is visible, so this works;
        // if item 3 was a bit wider, such that its center was past the 800px mark, this would fail,
        // because it wouldn't be hit tested when scrolling from its center, as drag() does.
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Drag(Find.Text("3"), new Offset(-290.0, 0.0), touchSlopX: 0.0);
        tester.Pump(TimeSpan.FromSeconds(1));
        // screen is 800px wide, and has the following items:
        //   -10..280 = 2
        //   280..570 = 3
        //   570..860 = 4
        Finds.Nothing(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));
        Finds.OneWidget(Find.Text("2"));
        Finds.OneWidget(Find.Text("3"));
        Finds.OneWidget(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));

        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Drag(Find.Text("3"), new Offset(0.0, -290.0), touchSlopX: 0.0);
        tester.Pump(TimeSpan.FromSeconds(1));
        // unchanged
        Finds.Nothing(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));
        Finds.OneWidget(Find.Text("2"));
        Finds.OneWidget(Find.Text("3"));
        Finds.OneWidget(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));

        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Drag(Find.Text("3"), new Offset(-290.0, 0.0), touchSlopX: 0.0);
        tester.Pump(TimeSpan.FromSeconds(1));
        // screen is 800px wide, and has the following items:
        //   -10..280 = 3
        //   280..570 = 4
        //   570..860 = 5
        Finds.Nothing(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));
        Finds.Nothing(Find.Text("2"));
        Finds.OneWidget(Find.Text("3"));
        Finds.OneWidget(Find.Text("4"));
        Finds.OneWidget(Find.Text("5"));

        tester.Pump(TimeSpan.FromSeconds(1));
        // at this point we can drag 60 pixels further before we hit the friction zone
        // then, every pixel we drag is equivalent to half a pixel of movement
        // to move item 3 entirely off screen therefore takes:
        //  60 + (290-60)*2 = 520 pixels
        // plus a couple more to be sure
        tester.Drag(Find.Text("3"), new Offset(-522.0, 0.0), touchSlopX: 0.0);
        tester.Pump();
        // just after release
        // screen is 800px wide, and has the following items:
        //   -11..279 = 4
        //   279..569 = 5
        Finds.Nothing(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));
        Finds.Nothing(Find.Text("2"));
        Finds.Nothing(Find.Text("3"));
        Finds.OneWidget(Find.Text("4"));
        Finds.OneWidget(Find.Text("5"));
        tester.Pump(TimeSpan.FromSeconds(1));
        // a second after release
        // screen is 800px wide, and has the following items:
        //   -70..220 = 3
        //   220..510 = 4
        //   510..800 = 5
        Finds.Nothing(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));
        Finds.Nothing(Find.Text("2"));
        Finds.OneWidget(Find.Text("3"));
        Finds.OneWidget(Find.Text("4"));
        Finds.OneWidget(Find.Text("5"));

        tester.PumpWidget(new Container());
        tester.PumpWidget(BuildFrame(textDirection: TextDirection.Ltr), duration: TimeSpan.FromSeconds(1));
        tester.Drag(Find.Text("2"), new Offset(-280.0, 0.0), touchSlopX: 0.0);
        tester.Pump(TimeSpan.FromSeconds(1));
        // screen is 800px wide, and has the following items:
        //  -280..10  = 0
        //    10..300 = 1
        //   300..590 = 2
        //   590..880 = 3
        Finds.OneWidget(Find.Text("0"));
        Finds.OneWidget(Find.Text("1"));
        Finds.OneWidget(Find.Text("2"));
        Finds.OneWidget(Find.Text("3"));
        Finds.Nothing(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Drag(Find.Text("2"), new Offset(-290.0, 0.0), touchSlopX: 0.0);
        tester.Pump(TimeSpan.FromSeconds(1));
        // screen is 800px wide, and has the following items:
        //  -280..10  = 1
        //    10..300 = 2
        //   300..590 = 3
        //   590..880 = 4
        Finds.Nothing(Find.Text("0"));
        Finds.OneWidget(Find.Text("1"));
        Finds.OneWidget(Find.Text("2"));
        Finds.OneWidget(Find.Text("3"));
        Finds.OneWidget(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));
    }

    [Fact(DisplayName = "Drag horizontally with scroll anchor at end (LTR)")]
    public void DragHorizontallyWithScrollAnchorAtEndLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(reverse: true, textDirection: TextDirection.Ltr));

        tester.Pump(TimeSpan.FromSeconds(1));
        // screen is 800px wide, and has the following items:
        //   -70..220 = 2
        //   220..510 = 1
        //   510..800 = 0
        Finds.OneWidget(Find.Text("0"));
        Finds.OneWidget(Find.Text("1"));
        Finds.OneWidget(Find.Text("2"));
        Finds.Nothing(Find.Text("3"));
        Finds.Nothing(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));

        tester.Drag(Find.Text("0"), new Offset(300.0, 0.0), touchSlopX: 0.0);
        tester.Pump(TimeSpan.FromSeconds(1));
        // screen is 800px wide, and has the following items:
        //   -80..210 = 3
        //   230..520 = 2
        //   520..810 = 1
        Finds.Nothing(Find.Text("0"));
        Finds.OneWidget(Find.Text("1"));
        Finds.OneWidget(Find.Text("2"));
        Finds.OneWidget(Find.Text("3"));
        Finds.Nothing(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));

        // the center of item 3 is visible, so this works;
        // if item 3 was a bit wider, such that its center was past the 800px mark, this would fail,
        // because it wouldn't be hit tested when scrolling from its center, as drag() does.
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Drag(Find.Text("2"), new Offset(290.0, 0.0), touchSlopX: 0.0);
        tester.Pump(TimeSpan.FromSeconds(1));
        // screen is 800px wide, and has the following items:
        //   -10..280 = 4
        //   280..570 = 3
        //   570..860 = 2
        Finds.Nothing(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));
        Finds.OneWidget(Find.Text("2"));
        Finds.OneWidget(Find.Text("3"));
        Finds.OneWidget(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));

        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Drag(Find.Text("2"), new Offset(0.0, 290.0), touchSlopY: 0.0);
        tester.Pump(TimeSpan.FromSeconds(1));
        // unchanged
        Finds.Nothing(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));
        Finds.OneWidget(Find.Text("2"));
        Finds.OneWidget(Find.Text("3"));
        Finds.OneWidget(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));

        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Drag(Find.Text("3"), new Offset(290.0, 0.0), touchSlopX: 0.0);
        tester.Pump(TimeSpan.FromSeconds(1));
        // screen is 800px wide, and has the following items:
        //   -10..280 = 5
        //   280..570 = 4
        //   570..860 = 3
        Finds.Nothing(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));
        Finds.Nothing(Find.Text("2"));
        Finds.OneWidget(Find.Text("3"));
        Finds.OneWidget(Find.Text("4"));
        Finds.OneWidget(Find.Text("5"));

        tester.Pump(TimeSpan.FromSeconds(1));
        // at this point we can drag 60 pixels further before we hit the friction zone
        // then, every pixel we drag is equivalent to half a pixel of movement
        // to move item 3 entirely off screen therefore takes:
        //  60 + (290-60)*2 = 520 pixels
        // plus a couple more to be sure
        tester.Drag(Find.Text("4"), new Offset(522.0, 0.0), touchSlopX: 0.0);
        tester.Pump();
        // just after release
        // screen is 800px wide, and has the following items:
        //   280..570 = 5
        //   570..860 = 4
        Finds.Nothing(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));
        Finds.Nothing(Find.Text("2"));
        Finds.Nothing(Find.Text("3"));
        Finds.OneWidget(Find.Text("4"));
        Finds.OneWidget(Find.Text("5"));
        tester.Pump(TimeSpan.FromSeconds(1));
        // a second after release
        // screen is 800px wide, and has the following items:
        //     0..290 = 5
        //   290..580 = 4
        //   580..870 = 3
        Finds.Nothing(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));
        Finds.Nothing(Find.Text("2"));
        Finds.OneWidget(Find.Text("3"));
        Finds.OneWidget(Find.Text("4"));
        Finds.OneWidget(Find.Text("5"));
    }

    [Fact(DisplayName = "Drag horizontally with scroll anchor at start (RTL)")]
    public void DragHorizontallyWithScrollAnchorAtStartRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(textDirection: TextDirection.Rtl));

        tester.Pump(TimeSpan.FromSeconds(1));
        // screen is 800px wide, and has the following items:
        //   -70..220 = 2
        //   220..510 = 1
        //   510..800 = 0
        Finds.OneWidget(Find.Text("0"));
        Finds.OneWidget(Find.Text("1"));
        Finds.OneWidget(Find.Text("2"));
        Finds.Nothing(Find.Text("3"));
        Finds.Nothing(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));

        tester.Drag(Find.Text("0"), new Offset(300.0, 0.0), touchSlopX: 0.0);
        tester.Pump(TimeSpan.FromSeconds(1));
        // screen is 800px wide, and has the following items:
        //   -80..210 = 3
        //   230..520 = 2
        //   520..810 = 1
        Finds.Nothing(Find.Text("0"));
        Finds.OneWidget(Find.Text("1"));
        Finds.OneWidget(Find.Text("2"));
        Finds.OneWidget(Find.Text("3"));
        Finds.Nothing(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));

        // the center of item 3 is visible, so this works;
        // if item 3 was a bit wider, such that its center was past the 800px mark, this would fail,
        // because it wouldn't be hit tested when scrolling from its center, as drag() does.
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Drag(Find.Text("2"), new Offset(290.0, 0.0), touchSlopX: 0.0);
        tester.Pump(TimeSpan.FromSeconds(1));
        // screen is 800px wide, and has the following items:
        //   -10..280 = 4
        //   280..570 = 3
        //   570..860 = 2
        Finds.Nothing(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));
        Finds.OneWidget(Find.Text("2"));
        Finds.OneWidget(Find.Text("3"));
        Finds.OneWidget(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));

        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Drag(Find.Text("2"), new Offset(0.0, 290.0), touchSlopY: 0.0);
        tester.Pump(TimeSpan.FromSeconds(1));
        // unchanged
        Finds.Nothing(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));
        Finds.OneWidget(Find.Text("2"));
        Finds.OneWidget(Find.Text("3"));
        Finds.OneWidget(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));

        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Drag(Find.Text("3"), new Offset(290.0, 0.0), touchSlopX: 0.0);
        tester.Pump(TimeSpan.FromSeconds(1));
        // screen is 800px wide, and has the following items:
        //   -10..280 = 5
        //   280..570 = 4
        //   570..860 = 3
        Finds.Nothing(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));
        Finds.Nothing(Find.Text("2"));
        Finds.OneWidget(Find.Text("3"));
        Finds.OneWidget(Find.Text("4"));
        Finds.OneWidget(Find.Text("5"));

        tester.Pump(TimeSpan.FromSeconds(1));
        // at this point we can drag 60 pixels further before we hit the friction zone
        // then, every pixel we drag is equivalent to half a pixel of movement
        // to move item 3 entirely off screen therefore takes:
        //  60 + (290-60)*2 = 520 pixels
        // plus a couple more to be sure
        tester.Drag(Find.Text("4"), new Offset(522.0, 0.0), touchSlopX: 0.0);
        tester.Pump();
        // just after release
        // screen is 800px wide, and has the following items:
        //   280..570 = 5
        //   570..860 = 4
        Finds.Nothing(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));
        Finds.Nothing(Find.Text("2"));
        Finds.Nothing(Find.Text("3"));
        Finds.OneWidget(Find.Text("4"));
        Finds.OneWidget(Find.Text("5"));
        tester.Pump(TimeSpan.FromSeconds(1));
        // a second after release
        // screen is 800px wide, and has the following items:
        //     0..290 = 5
        //   290..580 = 4
        //   580..870 = 3
        Finds.Nothing(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));
        Finds.Nothing(Find.Text("2"));
        Finds.OneWidget(Find.Text("3"));
        Finds.OneWidget(Find.Text("4"));
        Finds.OneWidget(Find.Text("5"));
    }

    [Fact(DisplayName = "Drag horizontally with scroll anchor at end (LTR)")]
    public void DragHorizontallyWithScrollAnchorAtEndLTR2()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(reverse: true, textDirection: TextDirection.Rtl));

        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Drag(Find.Text("1"), new Offset(-300.0, 0.0), touchSlopX: 0.0);
        tester.Pump(TimeSpan.FromSeconds(1));
        // screen is 800px wide, and has the following items:
        //   -10..280 = 1
        //   280..570 = 2
        //   570..860 = 3
        Finds.Nothing(Find.Text("0"));
        Finds.OneWidget(Find.Text("1"));
        Finds.OneWidget(Find.Text("2"));
        Finds.OneWidget(Find.Text("3"));
        Finds.Nothing(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));

        // the center of item 3 is visible, so this works;
        // if item 3 was a bit wider, such that its center was past the 800px mark, this would fail,
        // because it wouldn't be hit tested when scrolling from its center, as drag() does.
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Drag(Find.Text("3"), new Offset(-290.0, 0.0), touchSlopX: 0.0);
        tester.Pump(TimeSpan.FromSeconds(1));
        // screen is 800px wide, and has the following items:
        //   -10..280 = 2
        //   280..570 = 3
        //   570..860 = 4
        Finds.Nothing(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));
        Finds.OneWidget(Find.Text("2"));
        Finds.OneWidget(Find.Text("3"));
        Finds.OneWidget(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));

        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Drag(Find.Text("3"), new Offset(0.0, -290.0), touchSlopX: 0.0);
        tester.Pump(TimeSpan.FromSeconds(1));
        // unchanged
        Finds.Nothing(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));
        Finds.OneWidget(Find.Text("2"));
        Finds.OneWidget(Find.Text("3"));
        Finds.OneWidget(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));

        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Drag(Find.Text("3"), new Offset(-290.0, 0.0), touchSlopX: 0.0);
        tester.Pump(TimeSpan.FromSeconds(1));
        // screen is 800px wide, and has the following items:
        //   -10..280 = 3
        //   280..570 = 4
        //   570..860 = 5
        Finds.Nothing(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));
        Finds.Nothing(Find.Text("2"));
        Finds.OneWidget(Find.Text("3"));
        Finds.OneWidget(Find.Text("4"));
        Finds.OneWidget(Find.Text("5"));

        tester.Pump(TimeSpan.FromSeconds(1));
        // at this point we can drag 60 pixels further before we hit the friction zone
        // then, every pixel we drag is equivalent to half a pixel of movement
        // to move item 3 entirely off screen therefore takes:
        //  60 + (290-60)*2 = 520 pixels
        // plus a couple more to be sure
        tester.Drag(Find.Text("3"), new Offset(-522.0, 0.0), touchSlopX: 0.0);
        tester.Pump();
        // just after release
        // screen is 800px wide, and has the following items:
        //   -11..279 = 4
        //   279..569 = 5
        Finds.Nothing(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));
        Finds.Nothing(Find.Text("2"));
        Finds.Nothing(Find.Text("3"));
        Finds.OneWidget(Find.Text("4"));
        Finds.OneWidget(Find.Text("5"));
        tester.Pump(TimeSpan.FromSeconds(1));
        // a second after release
        // screen is 800px wide, and has the following items:
        //   -70..220 = 3
        //   220..510 = 4
        //   510..800 = 5
        Finds.Nothing(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));
        Finds.Nothing(Find.Text("2"));
        Finds.OneWidget(Find.Text("3"));
        Finds.OneWidget(Find.Text("4"));
        Finds.OneWidget(Find.Text("5"));

        tester.PumpWidget(new Container());
        tester.PumpWidget(
            BuildFrame(reverse: true, textDirection: TextDirection.Rtl),
            duration: TimeSpan.FromSeconds(1));
        tester.Drag(Find.Text("2"), new Offset(-280.0, 0.0), touchSlopX: 0.0);
        tester.Pump(TimeSpan.FromSeconds(1));
        // screen is 800px wide, and has the following items:
        //  -280..10  = 0
        //    10..300 = 1
        //   300..590 = 2
        //   590..880 = 3
        Finds.OneWidget(Find.Text("0"));
        Finds.OneWidget(Find.Text("1"));
        Finds.OneWidget(Find.Text("2"));
        Finds.OneWidget(Find.Text("3"));
        Finds.Nothing(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Drag(Find.Text("2"), new Offset(-290.0, 0.0), touchSlopX: 0.0);
        tester.Pump(TimeSpan.FromSeconds(1));
        // screen is 800px wide, and has the following items:
        //  -280..10  = 1
        //    10..300 = 2
        //   300..590 = 3
        //   590..880 = 4
        Finds.Nothing(Find.Text("0"));
        Finds.OneWidget(Find.Text("1"));
        Finds.OneWidget(Find.Text("2"));
        Finds.OneWidget(Find.Text("3"));
        Finds.OneWidget(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));
    }

    private static Widget BuildFrame(TextDirection textDirection, bool reverse = false)
    {
        return new Directionality(
            textDirection: textDirection,
            child: new Center(child: new SizedBox(
                height: 50.0,
                child: new ListView(
                    itemExtent: 290.0,
                    scrollDirection: Axis.Horizontal,
                    reverse: reverse,
                    physics: new BouncingScrollPhysics(),
                    children: Items.Select<int, Widget>(item => new Text($"{item}")).ToList()))));
    }
}
