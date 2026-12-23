using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: cupertino_ui/test/segmented_control_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoSegmentedControlUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName =
        "Background color of child should change on selection, and should not change when tapped again")]
    public void BackgroundColorOfChildShouldChangeOnSelectionAndShouldNotChangeWhenTappedAgain()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(SetupSimpleSegmentedControl());

        AssertSameColor(CupertinoColors.White, GetBackgroundColor(tester, 1));

        tester.Tap(Find.Text("Child 2"));
        tester.PumpAndSettle(Ms(200));

        Assert.Equal(CupertinoColors.ActiveBlue, GetBackgroundColor(tester, 1));

        tester.Tap(Find.Text("Child 2"));
        tester.Pump();

        Assert.Equal(CupertinoColors.ActiveBlue, GetBackgroundColor(tester, 1));
    }

    [Fact(DisplayName = "Directionality test - RTL should reverse order of widgets")]
    public void DirectionalityTestRTLShouldReverseOrderOfWidgets()
    {
        using FrameworkDartTester tester = CreateTester();
        var children = new Dictionary<int, Widget>();
        children[0] = new Text("Child 1");
        children[1] = new Text("Child 2");

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Center(child: new CupertinoSegmentedControl<int>(
                children: children,
                onValueChanged: _ => { }))));

        Assert.True(tester.GetTopRight(Find.Text("Child 1")).Dx > tester.GetTopRight(Find.Text("Child 2")).Dx);
    }

    [Fact(DisplayName = "Correct initial selection and toggling behavior - RTL")]
    public void CorrectInitialSelectionAndTogglingBehaviorRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        var children = new Dictionary<int, Widget>();
        children[0] = new Text("Child 1");
        children[1] = new Text("Child 2");

        int sharedValue = 0;

        tester.PumpWidget(new StatefulBuilder(builder: (_, setState) =>
        {
            return new Directionality(
                textDirection: TextDirection.Rtl,
                child: new Center(child: new CupertinoSegmentedControl<int>(
                    children: children,
                    onValueChanged: newValue =>
                    {
                        setState(() =>
                        {
                            sharedValue = newValue;
                        });
                    },
                    groupValue: sharedValue)));
        }));

        Assert.Equal(CupertinoColors.ActiveBlue, GetBackgroundColor(tester, 0));
        AssertSameColor(CupertinoColors.White, GetBackgroundColor(tester, 1));

        tester.Tap(Find.Text("Child 2"));
        tester.PumpAndSettle();

        AssertSameColor(CupertinoColors.White, GetBackgroundColor(tester, 0));
        Assert.Equal(CupertinoColors.ActiveBlue, GetBackgroundColor(tester, 1));

        tester.Tap(Find.Text("Child 2"));
        tester.Pump();

        Assert.Equal(CupertinoColors.ActiveBlue, GetBackgroundColor(tester, 1));
    }

    private static RenderBox GetRenderSegmentedControl(FrameworkDartTester tester)
    {
        return ((RenderBox)tester.AllRenderObjects.First(currentObject =>
        {
            return currentObject is RenderSegmentedControl<int>;
        }));
    }

    private static StatefulBuilder SetupSimpleSegmentedControl()
    {
        var children = new Dictionary<int, Widget>();
        children[0] = new Text("Child 1");
        children[1] = new Text("Child 2");
        int sharedValue = 0;

        return new StatefulBuilder(builder: (_, setState) =>
        {
            return Boilerplate(child: new CupertinoSegmentedControl<int>(
                children: children,
                onValueChanged: newValue =>
                {
                    setState(() =>
                    {
                        sharedValue = newValue;
                    });
                },
                groupValue: sharedValue));
        });
    }

    private static Widget Boilerplate(Widget child)
    {
        return new Directionality(textDirection: TextDirection.Ltr, child: new Center(child: child));
    }

    private static Color GetBackgroundColor(FrameworkDartTester tester, int childIndex)
    {
        // Using dynamic so the test can access a private class.
        return ((RenderSegmentedControl<int>)GetRenderSegmentedControl(tester)).BackgroundColors[childIndex];
    }
}
