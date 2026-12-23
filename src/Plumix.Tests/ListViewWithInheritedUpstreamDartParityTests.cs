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

// Dart parity source: flutter/packages/flutter/test/widgets/list_view_with_inherited_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ListViewWithInheritedUpstreamDartParityTests : UpstreamDartTestBase
{
    private static List<string> Items = ["one", "two", "three", "four", "five"];

    [Fact(DisplayName = "ListView is a build function (smoketest)")]
    public void ListViewIsABuildFunctionSmoketest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame());
        Finds.OneWidget(Find.Text("one"));
        Finds.OneWidget(Find.Text("two"));
        Finds.OneWidget(Find.Text("three"));
        Finds.OneWidget(Find.Text("four"));
        Items.RemoveAt(2);
        tester.PumpWidget(BuildFrame());
        Finds.OneWidget(Find.Text("one"));
        Finds.OneWidget(Find.Text("two"));
        Finds.Nothing(Find.Text("three"));
        Finds.OneWidget(Find.Text("four"));
    }

    private static Widget BuildCard(BuildContext context, int index)
    {
        // We still want to populate the list with items beyond the list
        // provided.
        if (index >= Items.Count)
        {
            return new SizedBox(height: 100.0);
        }

        return new SizedBox(
            key: new ValueKey<string>(Items[index]),
            height: 100.0,
            child: new DefaultTextStyle(
                style: new TextStyle(FontSize: 2.0 + (double)Items.Count),
                child: new Text(Items[index], textDirection: TextDirection.Ltr)));
    }

    private static Widget BuildFrame()
    {
        return new Directionality(textDirection: TextDirection.Ltr, child: ListView.Builder(itemBuilder: BuildCard));
    }
}
