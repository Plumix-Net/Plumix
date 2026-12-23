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

// Dart parity source: flutter/packages/flutter/test/widgets/shared_app_data_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SharedAppDataUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "SharedAppData basics")]
    public void SharedAppDataBasics()
    {
        using FrameworkDartTester tester = CreateTester();
        int columnBuildCount = 0;
        int child1BuildCount = 0;
        int child2BuildCount = 0;
        Action<BuildContext> setSharedAppDataValue = null!;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new SharedAppData(child: new Builder(builder: context =>
            {
                columnBuildCount += 1;
                return new GestureDetector(
                    behavior: HitTestBehavior.Opaque,
                    onTap: () => setSharedAppDataValue.Invoke(context),
                    child: new Column(
                        children:
                        [
                            new Builder(builder: context =>
                            {
                                child1BuildCount += 1;
                                return new Text(SharedAppData.GetValue<string, string>(
                                    context,
                                    "child1Text",
                                    () => "null"));
                            }),
                            new Builder(builder: context =>
                            {
                                child2BuildCount += 1;
                                return new Text(SharedAppData.GetValue<string, string>(
                                    context,
                                    "child2Text",
                                    () => "null"));
                            }),
                        ]));
            }))));

        Assert.Equal(1, columnBuildCount);
        Assert.Equal(1, child1BuildCount);
        Assert.Equal(1, child2BuildCount);
        Assert.Equal(2, Find.Text("null").Evaluate().Count());

        // SharedAppData.setValue<String, String>(context, 'child1Text', 'child1')
        // causes the first Text widget to be rebuilt with its text to be
        // set to 'child1'. Nothing else is rebuilt.
        setSharedAppDataValue = context => SharedAppData.SetValue<string, string>(context, "child1Text", "child1");
        tester.Tap(Find.ByType<GestureDetector>());
        tester.Pump();
        Assert.Equal(1, columnBuildCount);
        Assert.Equal(2, child1BuildCount);
        Assert.Equal(1, child2BuildCount);
        Finds.OneWidget(Find.Text("child1"));
        Finds.OneWidget(Find.Text("null"));

        // SharedAppData.setValue<String, String>(context, 'child2Text', 'child1')
        // causes the second Text widget to be rebuilt with its text to be
        // set to 'child2'. Nothing else is rebuilt.
        setSharedAppDataValue = context => SharedAppData.SetValue<string, string>(context, "child2Text", "child2");
        tester.Tap(Find.ByType<GestureDetector>());
        tester.Pump();
        Assert.Equal(1, columnBuildCount);
        Assert.Equal(2, child1BuildCount);
        Assert.Equal(2, child2BuildCount);
        Finds.OneWidget(Find.Text("child1"));
        Finds.OneWidget(Find.Text("child2"));

        // Resetting a key's value to the same value does not
        // cause any widgets to be rebuilt.
        setSharedAppDataValue = context =>
        {
            SharedAppData.SetValue<string, string>(context, "child1Text", "child1");
            SharedAppData.SetValue<string, string>(context, "child2Text", "child2");
        };
        tester.Tap(Find.ByType<GestureDetector>());
        tester.Pump();
        Assert.Equal(1, columnBuildCount);
        Assert.Equal(2, child1BuildCount);
        Assert.Equal(2, child2BuildCount);

        // More of the same, resetting the values to null..
        setSharedAppDataValue = context => SharedAppData.SetValue<string, string>(context, "child1Text", "null");
        tester.Tap(Find.ByType<GestureDetector>());
        tester.Pump();
        Assert.Equal(1, columnBuildCount);
        Assert.Equal(3, child1BuildCount);
        Assert.Equal(2, child2BuildCount);
        Finds.OneWidget(Find.Text("null"));
        Finds.OneWidget(Find.Text("child2"));

        setSharedAppDataValue = context => SharedAppData.SetValue<string, string>(context, "child2Text", "null");
        tester.Tap(Find.ByType<GestureDetector>());
        tester.Pump();
        Assert.Equal(1, columnBuildCount);
        Assert.Equal(3, child1BuildCount);
        Assert.Equal(3, child2BuildCount);
        Assert.Equal(2, Find.Text("null").Evaluate().Count());
    }

    [Fact(DisplayName = "WidgetsApp SharedAppData ")]
    public void WidgetsAppSharedAppData()
    {
        using FrameworkDartTester tester = CreateTester();
        int parentBuildCount = 0;
        int childBuildCount = 0;

        tester.PumpWidget(new WidgetsApp(
            color: new Color(0xff00ff00),
            builder: (context, child) =>
            {
                parentBuildCount += 1;
                return new GestureDetector(
                    behavior: HitTestBehavior.Opaque,
                    onTap: () => SharedAppData.SetValue<string, string>(context, "childText", "child"),
                    child: new Center(child: new Builder(builder: context =>
                    {
                        childBuildCount += 1;
                        return new Text(SharedAppData.GetValue<string, string>(context, "childText", () => "null"));
                    })));
            }));

        Finds.OneWidget(Find.Text("null"));
        Assert.Equal(1, parentBuildCount);
        Assert.Equal(1, childBuildCount);

        tester.Tap(Find.ByType<GestureDetector>());
        tester.Pump();
        Assert.Equal(1, parentBuildCount);
        Assert.Equal(2, childBuildCount);
        Finds.OneWidget(Find.Text("child"));
    }

    [Fact(DisplayName = "WidgetsApp SharedAppData Shadowing")]
    public void WidgetsAppSharedAppDataShadowing()
    {
        using FrameworkDartTester tester = CreateTester();
        int innerTapCount = 0;
        int outerTapCount = 0;

        tester.PumpWidget(new WidgetsApp(
            color: new Color(0xff00ff00),
            builder: (context, child) => new GestureDetector(
                behavior: HitTestBehavior.Opaque,
                onTap: () =>
                {
                    outerTapCount += 1;
                    SharedAppData.SetValue<string, string>(context, "childText", "child");
                },
                child: new Center(child: new SharedAppData(child: new Builder(builder: context => new GestureDetector(
                    onTap: () =>
                    {
                        innerTapCount += 1;
                        SharedAppData.SetValue<string, string>(context, "childText", "child");
                    },
                    child: new Text(SharedAppData.GetValue<string, string>(context, "childText", () => "null")))))))));

        Finds.OneWidget(Find.Text("null"));

        tester.TapAt(new Offset(10.0, 10.0));
        tester.Pump();
        Assert.Equal(1, outerTapCount);
        Assert.Equal(0, innerTapCount);
        Finds.OneWidget(Find.Text("null"));

        tester.Tap(Find.Text("null"));
        tester.Pump();
        Assert.Equal(1, outerTapCount);
        Assert.Equal(1, innerTapCount);
        Finds.OneWidget(Find.Text("child"));
    }
}
