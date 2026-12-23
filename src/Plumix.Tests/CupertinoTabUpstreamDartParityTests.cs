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

// Dart parity source: cupertino_ui/test/tab_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoTabUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Use home")]
    public void UseHome()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new CupertinoTabView(builder: _ => new Text("home"))));

        Finds.OneWidget(Find.Text("home"));
    }

    [Fact(DisplayName = "Use routes")]
    public void UseRoutes()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new CupertinoTabView(routes: new Dictionary<string, WidgetBuilder>
        {
            ["/"] = _ => new Text("first route")
        })));

        Finds.OneWidget(Find.Text("first route"));
    }

    [Fact(DisplayName = "Use home and named routes")]
    public void UseHomeAndNamedRoutes()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new CupertinoTabView(
            builder: context =>
            {
                return new CupertinoButton(
                    child: new Text("go to second page"),
                    onPressed: () =>
                    {
                        Navigator.Of(context).PushNamed("/2");
                    });
            },
            routes: new Dictionary<string, WidgetBuilder> { ["/2"] = _ => new Text("second named route") })));

        Finds.OneWidget(Find.Text("go to second page"));
        tester.Tap(Find.Text("go to second page"));
        tester.Pump();
        tester.Pump(Ms(300));
        Finds.OneWidget(Find.Text("second named route"));
    }

    [Fact(DisplayName = "Can use navigatorKey to navigate")]
    public void CanUseNavigatorKeyToNavigate()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new CupertinoApp(home: new CupertinoTabView(
            navigatorKey: key,
            builder: _ => new Text("first route"),
            routes: new Dictionary<string, WidgetBuilder> { ["/2"] = _ => new Text("second route") })));

        key.CurrentState!.PushNamed("/2");

        tester.Pump();
        tester.Pump(Ms(300));
        Finds.OneWidget(Find.Text("second route"));
    }
}
