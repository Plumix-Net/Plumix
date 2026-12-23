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

// Dart parity source: flutter/packages/flutter/test/widgets/list_view_vertical_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ListViewVerticalUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly List<int> Items = [0, 1, 2, 3, 4, 5];

    [Fact(DisplayName = "Drag vertically")]
    public void DragVertically()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame());

        tester.Pump();
        tester.Drag(Find.Text("1"), new Offset(0.0, -300.0));
        tester.Pump();
        // screen is 600px high, and has the following items:
        //   -10..280 = 1
        //   280..570 = 2
        //   570..860 = 3
        Finds.Nothing(Find.Text("0"));
        Finds.OneWidget(Find.Text("1"));
        Finds.OneWidget(Find.Text("2"));
        Finds.OneWidget(Find.Text("3"));
        Finds.Nothing(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));

        tester.Pump();
        tester.Drag(Find.Text("2"), new Offset(0.0, -290.0));
        tester.Pump();
        // screen is 600px high, and has the following items:
        //   -10..280 = 2
        //   280..570 = 3
        //   570..860 = 4
        Finds.Nothing(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));
        Finds.OneWidget(Find.Text("2"));
        Finds.OneWidget(Find.Text("3"));
        Finds.OneWidget(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));

        tester.Pump();
        tester.Drag(Find.Text("3"), new Offset(-300.0, 0.0));
        tester.Pump();
        // nothing should have changed
        Finds.Nothing(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));
        Finds.OneWidget(Find.Text("2"));
        Finds.OneWidget(Find.Text("3"));
        Finds.OneWidget(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));
    }

    [Fact(DisplayName = "Drag vertically")]
    public void DragVertically2()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(
                itemExtent: 290.0,
                padding: EdgeInsets.Only(top: 250.0),
                children: Items.Select<int, Widget>(item => new Text($"{item}")).ToList())));

        tester.Pump();
        // screen is 600px high, and has the following items:
        //   250..540 = 0
        //   540..830 = 1
        Finds.OneWidget(Find.Text("0"));
        Finds.OneWidget(Find.Text("1"));
        Finds.Nothing(Find.Text("2"));
        Finds.Nothing(Find.Text("3"));
        Finds.Nothing(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));

        tester.Drag(Find.Text("0"), new Offset(0.0, -300.0));
        tester.Pump();
        // screen is 600px high, and has the following items:
        //   -50..240 = 0
        //   240..530 = 1
        //   530..820 = 2
        Finds.OneWidget(Find.Text("0"));
        Finds.OneWidget(Find.Text("1"));
        Finds.OneWidget(Find.Text("2"));
        Finds.Nothing(Find.Text("3"));
        Finds.Nothing(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));
    }

    private static Widget BuildFrame()
    {
        return new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(
                itemExtent: 290.0,
                children: Items.Select<int, Widget>(item => new Text($"{item}")).ToList()));
    }
}
